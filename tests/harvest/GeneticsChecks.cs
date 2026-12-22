using HaxHarvest;
using System.Text.Json;

static class GeneticsChecks
{
    static void Expect(bool ok,string label){if(!ok)throw new Exception("Genetics: "+label);}
    public static void Run(){
        var known=Genetics.Book.Keys.Where(Genetics.Starter).ToHashSet();
        Expect(known.SetEquals([Species.Lettuce,Species.Tomato,Species.Soy,Species.Fungus,Species.Potato,Species.Wheat]),"starter crops");
        Expect(Genetics.Book.Keys.ToHashSet().SetEquals(Crops.All.Select(c=>c.Id)),"research completeness");
        var start=new HashSet<Species>(known);
        for(int round=0;round<56;round++){
            var next=Genetics.Book.Values.Where(g=>!known.Contains(g.Crop)&&g.Samples.All(s=>s.Id==Species.Nutrient||known.Contains(s.Id))).ToArray();
            if(next.Length==0)break;
            foreach(var g in next){
                var plan=Genetics.Plan(new(Study.Discover,g.Crop),false)!;
                Expect(plan.Blanks==1&&plan.Costs.Length>=2&&plan.Costs.All(c=>c.Units>0&&c.Grade<=4),"reachable requirements");
                known.Add(g.Crop);
            }
        }
        Expect(known.Count==56,"all branches reachable without POIs");
        foreach(var species in known){
            Expect(Genetics.Plan(new(Study.Synthesize,species),true)?.Result==default(Lineage),"base genome only");
            Expect(Genetics.Plan(new(Study.Synthesize,species),false)==null,"no free unlocks");
        }
        var a=new Parent(Guid.NewGuid(),default,5);
        var b=new Parent(Guid.NewGuid(),default,5);
        var c=new Parent(Guid.NewGuid(),default,4);
        Expect(Genetics.Cross(a,a,Strain.Yield)==null&&Genetics.Cross(a,a with{Plot=Guid.Empty},Strain.Yield)==null,"independent plots");
        var first=Genetics.Cross(a,b,Strain.Yield)!.Value;
        Expect(first.Rating==4&&!first.Stable&&Genetics.Cross(a with{Line=first},b,Strain.Saver)==null,"unfinished trial");
        static Lineage Mature(Lineage line)=>line.Advance(0).Advance(0).Advance(0);
        var g1=Mature(first);
        var g2=Mature(Genetics.Cross(a with{Line=g1},b with{Line=g1},Strain.Saver)!.Value);
        var g3=Mature(Genetics.Cross(a with{Line=g2},b with{Line=g2},Strain.Nutrition)!.Value);
        Expect(g3.Generation==3&&g3.Rating==5&&g3.Has(Strain.Yield)&&g3.Has(Strain.Saver)&&g3.Has(Strain.Nutrition),"three useful traits");
        Expect(Genetics.Plan(new(Study.Clone,Species.Soy,A:a with{Line=g3}),true)?.Result==g3,"faithful copy");
        var a4=Genetics.Cross(a with{Line=g3},b with{Line=Mature(new(Strain.Hardy))},Strain.Early)!.Value;
        var b4=Genetics.Cross(b with{Line=Mature(new(Strain.Hardy))},a with{Line=g3},Strain.Early)!.Value;
        Expect(!a4.Has(Strain.Hardy)&&b4.Has(Strain.Hardy),"parent priority");
        var plant=new Slot(Site.Rack);
        plant.Start(Species.Lettuce,g3);
        plant.Evaluate(0);
        Expect(plant.Output==Crops.ById[Species.Lettuce].Yield+1&&plant.Grade==5,"combined traits");
        var hardy=new Planting(Site.Pod);
        hardy.Slots[0].Start(Species.Lettuce,Mature(new(Strain.Hardy)));
        hardy.Slots[0].Outage("power");
        hardy.Slots[0].Outage("power",Slot.Grace);
        var loaded=new Planting(Site.Pod);
        Expect(!hardy.Slots[0].Dead&&loaded.Restore(hardy.Encode())&&!loaded.Slots[0].Dead,"hardy survives save");
        var pantry=new Pantry();var bin=Guid.NewGuid();var key=Guid.NewGuid();
        foreach(var p in new[]{a,b,c})pantry.Add(new(bin,key,3,new(p.Grade,1),0,0,300,p.Plot));
        pantry.DebitSamples(bin,key,2,l=>l.Source==b.Plot);
        Expect(pantry.Find(bin,key).Select(l=>l.Units).SequenceEqual([3,1,3]),"selected parent only");
        var knownCopy=new HashSet<Species>(start);
        foreach(bool compact in new[]{false,true}){
            var lab=new Laboratory(compact);
            int paid=0,delivered=0;
            var project=new Experiment(Study.Discover,Species.Carrot);
            var design=Genetics.Plan(project,false)!;
            Expect(!lab.Start(project,design,()=>false)&&lab.Jobs.Count==0,"no progress on failed debit");
            for(int i=0;i<lab.Capacity;i++)Expect(lab.Start(project,design,()=>{paid++;return true;}),"available bay");
            Expect(!lab.Start(project,design,()=>{paid++;return true;})&&paid==lab.Capacity,"no debit at capacity");
            lab.Step(knownCopy,_=>false);
            var save=JsonSerializer.Serialize(lab.Capture(knownCopy));
            var resumed=new Laboratory(compact);
            resumed.Restore(JsonSerializer.Deserialize<LabState>(save),knownCopy);
            Expect(resumed.Jobs[0].Left==(compact?600:300)-1,"time persists");
            for(int i=0;i<610;i++)resumed.Step(knownCopy,_=>false);
            Expect(resumed.Jobs.Count==lab.Capacity&&resumed.Jobs[0].Left==0,"blocked output");
            for(int i=0;i<3;i++)resumed.Step(knownCopy,_=>{delivered++;return true;});
            Expect(knownCopy.Contains(project.Crop)&&delivered==paid&&resumed.Jobs.Count==0,"exactly once");
        }
        Console.WriteLine("PASS 56 accessible genomes, grade and vigor, selective crosses, inherited traits, parent provenance, saved laboratories and blocked delivery");
    }
}
