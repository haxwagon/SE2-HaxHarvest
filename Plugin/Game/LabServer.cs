using Keen.Game2.Simulation.WorldObjects.CubeBlocks;
using Keen.Game2.Simulation.WorldObjects.Items;
using Keen.VRage.Library.Definitions;

namespace HaxHarvest.Game;

internal sealed record LabSample(Species Id,Parent Parent,int Count,bool Cartridge);
internal sealed record LabView(LabState State,LabSample[] Samples,int Blanks,int Nutrients,bool Compact,string Status)
{
    internal int Available(Reagent cost)=>cost.Id==Species.Nutrient?Nutrients:
        Samples.Where(s=>!s.Cartridge&&s.Id==cost.Id&&s.Parent.Grade>=cost.Grade&&
            (cost.Parent==null||cost.Parent==s.Parent)).Sum(s=>s.Count);
    internal bool Ready(Design plan)=>Blanks>=plan.Blanks&&plan.Costs.All(c=>Available(c)>=c.Units);
}
internal sealed partial class FarmServer
{
    readonly Dictionary<CubeBlockComponent,Laboratory> labs=new();
    readonly HashSet<Species> known=Genetics.Book.Keys.Where(Genetics.Starter).ToHashSet();
    static readonly Dictionary<Guid,Species> raw=Crops.All.ToDictionary(c=>c.Produce,c=>c.Id);
    static Parent ParentOf(Lot lot)=>new(lot.Source,lot.Seed,lot.Quality.Grade);

    LabView Inspect(InventoryComponent bag,Laboratory lab,Items d,ItemDefinition blank){
        var samples=new List<LabSample>();
        var seen=new HashSet<Guid>();
        foreach(var stack in bag.Items){
            var item=stack.Definition;
            if(!seen.Add(item.Guid))continue;
            bool cartridge=Crops.BySeed.TryGetValue(item.Guid,out var id);
            if(!cartridge&&!raw.TryGetValue(item.Guid,out id))continue;
            foreach(var group in Lots(bag,item).Where(l=>!l.Spoiled).GroupBy(ParentOf))
                samples.Add(new(id,group.Key,group.Sum(l=>l.Units),cartridge));
        }
        return new(lab.Capture(known),samples.ToArray(),(int)Count(bag,blank),
            Fresh(bag,d.Produce[Species.Nutrient]),lab.Capacity==1,lab.Last);
    }

    // Jobs consume the selected lots once on admission. A blocked output retries
    // delivery without repeating the debit or granting a second cartridge.
    bool SupplyLab(InventoryComponent bag,Items d,ItemDefinition blank,Design plan){
        var charges=plan.Costs.GroupBy(c=>c.Id).Select(g=>(Item:d.Produce[g.Key],Units:g.Sum(c=>c.Units))).ToList();
        if(plan.Blanks>0)charges.Add((blank,plan.Blanks));
        var paid=new List<(ItemDefinition Item,int Units)>();
        foreach(var charge in charges){
            if(Take(bag,charge.Item,charge.Units)){paid.Add(charge);continue;}
            foreach(var refund in paid)if(!Give(bag,refund.Item,refund.Units))
                throw new InvalidOperationException("Lab input rollback failed");
            return false;
        }
        var pantry=FarmProfiles.Food(bag.Entity);
        foreach(var cost in plan.Costs)
            pantry.DebitSamples(bag.Definition.Guid,d.Produce[cost.Id].Guid,cost.Units,
                l=>!l.Spoiled&&l.Quality.Grade>=cost.Grade&&(cost.Parent==null||ParentOf(l)==cost.Parent));
        FarmProfiles.Flush(bag.Entity);
        return true;
    }
    void ShowLaboratory(CubeBlockComponent block,InventoryComponent bag,Laboratory lab,Selection panel,CommandTicket? ticket,Items d){
        if(!DefinitionManager.Instance.TryGetDefinition<ItemDefinition>(Content.EmptyCartridge,out var blank)){
            panel.Snapshot=new("Load the updated genetic cartridge definitions.");return;
        }
        var view=Inspect(bag,lab,d,blank);
        if(ticket!=null){
            revision++;
            if(ticket.Action==ActionId.Reclaim)lab.Last=Compost(bag,d.Produce[Species.DeadMatter])??"No expired samples.";
            else if(ticket.Action==ActionId.Study&&ticket.Research is {} e){
                var plan=Genetics.Plan(e,known.Contains(e.Crop));
                if(plan==null)lab.Last="Review the archive and select valid, stable parents.";
                else if(e.Mode is Study.Sequence or Study.Discover && PendingStudy(e.Crop))lab.Last="Already being studied in another bay.";
                else if(lab.Jobs.Count>=lab.Capacity)lab.Last="All research bays occupied.";
                else if(!view.Ready(plan))lab.Last="Samples moved, expired or below grade. Check the requirements.";
                else if(!lab.Start(e,plan,()=>SupplyLab(bag,d,blank,plan)))lab.Last="Inputs changed. Check the laboratory inventory.";
                else FarmProfiles.Lab(block.Entity,lab.Capture(known));
            }
            view=Inspect(bag,lab,d,blank);
        }
        string text=$"{known.Count}/{Crops.All.Length} genomes   ·   {lab.Jobs.Count}/{lab.Capacity} bays   ·   {view.Blanks} blanks   ·   {view.Nutrients} nutrients\n"+
            lab.Last+string.Concat(lab.Jobs.Select(p=>"\n"+p.Label));
        panel.Snapshot=new(text,revision,Enabled:true,Machine:Station.Genetics,Compact:view.Compact,Lab:view);
    }
    bool PendingStudy(Species id)=>labs.Values.Any(l=>l.Jobs.Any(j=>j.Crop==id&&j.Mode is Study.Discover or Study.Sequence));
    LampSignal RunLab(CubeBlockComponent block,InventoryComponent bag,Laboratory lab,Items d){
        bool active=lab.Jobs.Count!=0;
        if(active){
            int before=known.Count;
            lab.Step(known,p=>{
                if(p.Mode==Study.Trim)return Give(bag,d.Produce[Species.DeadMatter],1);
                var seed=d.Seeds[p.Crop];
                if(!Give(bag,seed,1))return false;
                Record(bag,seed.Guid,1,default,seed:p.Result);
                return true;
            });
            if(known.Count!=before&&Player!=null)FarmProfiles.Player(Player,hunger.Capture(),known.Order().ToArray());
        }
        if(active||FarmProfiles.State(block.Entity).Lab?.Known?.Length!=known.Count)
            FarmProfiles.Lab(block.Entity,lab.Capture(known));
        if(lab.Jobs.Any(j=>j.Left==0))return new(Lamp.Blocked);
        if(lab.Jobs.Count!=0)return LampSignal.Progress(lab.Jobs.Max(j=>1m-(decimal)j.Left/j.Seconds));
        foreach(var stack in bag.Items)if(Crops.BySeed.ContainsKey(stack.Definition.Guid))return new(Lamp.Ready);
        return new(Lamp.Idle);
    }
}
