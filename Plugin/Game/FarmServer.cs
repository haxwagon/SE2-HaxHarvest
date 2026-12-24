using Keen.Game2.Simulation.WorldObjects.CubeBlocks.Production.ItemConverters;
using System.Diagnostics;
using Keen.VRage.Voxels.Components;
using Keen.Game2.Simulation.GameSystems.Sun;
using Keen.VRage.Physics;
using Keen.VRage.Physics.Components;
using Keen.VRage.Physics.Queries;
using Keen.VRage.Physics.Data;
using Keen.VRage.Core.Game.GameSystems.Queries;
using Keen.VRage.Core.Game.Data;
using Keen.Game2.Simulation;
using Keen.Game2.Simulation.GameSystems.Ownership;
using Keen.Game2.Simulation.GameSystems.Identities;
using Keen.VRage.Multiplayer;
using Keen.Game2.Simulation.GameSystems.Permissions;
using Keen.Game2.Simulation.WorldObjects.CubeBlocks;
using Keen.Game2.Simulation.WorldObjects.CubeGrids;
using Keen.Game2.Simulation.WorldObjects.CubeGrids.ResourceDistribution.Conveyors;
using Keen.Game2.Simulation.WorldObjects.Items;
using Keen.Game2.Simulation.Utils;
using Keen.VRage.Core;
using Keen.VRage.Core.Game.Components;
using Keen.Game2.Simulation.WorldObjects.CubeGrids.ResourceDistribution.Resources;
using Keen.VRage.Library.Utils;
using Keen.VRage.Core.Game.Systems;
using Keen.VRage.Core.Game.Utils;
using Keen.VRage.DCS.Accessors;
using Keen.VRage.DCS.Components;
using Keen.VRage.Library.Mathematics;
using Keen.VRage.Multiplayer.SecureIds;

using SE2Core;

using Keen.Game2.Simulation.GameSystems.Player;
using Keen.VRage.Core.Game.GameSystems.GameTimes;
using Keen.VRage.Core.Game.GameSystems.Gravity;
using Keen.Game2.Simulation.GameSystems.RangedAffectGenerators.Gravity;
using Keen.VRage.Library.Definitions;

namespace HaxHarvest.Game;

// Session-local trial. Reserve cartridges only in the block which holds them.
// Never trust a client selection as an inventory or an authorization.
internal sealed partial class FarmServer
{
    static bool Alive(Session session,Component? component) => component?.Entity is { } entity &&
        ReferenceEquals(entity.Scene,session.Scene) && session.Scene.IsEntityAlive(entity.DEntity);
    internal static bool Valid(Session session,CubeBlockComponent? block) => block!=null &&
        Alive(session,block) && !block.IsDestroyed && Alive(session,block.Grid) && !block.Grid.GridClosing;
    internal static bool Authorized(Session server,CubeGridComponent grid)
    {
        if(!server.SessionComponents.Components.OfType<SinglePlayerSecureEntityIdsSessionComponent>().Any())
            return false;
        var ids=server.SessionComponents.Components.OfType<IdentitiesSessionComponent>().SingleOrDefault();
        var local=server.TryGet<IInProcessClientProvider>();
        if(ids==null || local==null || ids.TryGetClientFromIdentity(ids.LocalIdentity)!=local.LocalClientId ||
            ids.GetClientIds().Any(id=>id!=local.LocalClientId))return false;
        var actor=ids.LocalIdentity;
        var permissions=server.SessionComponents.Components.OfType<PermissionsSessionComponent>().FirstOrDefault();
        return actor.IsValid() && permissions?.IsOwner(grid.Entity,actor)==true;
    }


    const string PowerOut="Power offline.",ConveyorOut="Conveyor offline.";
    static string? Check(Session server,CubeBlockComponent b,out InventoryComponent inv)
    {
        inv=null!;
        if(!Valid(server,b)||!Content.IsFarm(b.Definition.Guid))return "Block unavailable.";
        if(b.BuildProgress<1||b is not FunctionalBlockComponent {Functional:true})return "Finish or repair this block.";
        var ids=server.SessionComponents.Components.OfType<IdentitiesSessionComponent>().FirstOrDefault();
        var permissions=server.SessionComponents.Components.OfType<PermissionsSessionComponent>().FirstOrDefault();
        if(!Authorized(server,b.Grid)||ids==null||!b.Entity.Components.OfType<BlockPermissionsComponent>().Any()||
           permissions?.CanUseBlockAction(b.Entity,b.Grid.Entity,ids.LocalIdentity,StringId.Get("Unrestricted"))!=true)
            return "Use an owned block in single player.";
        var distributor=b.Grid.Entity.TryGet<ResourceDistributorComponent>();
        if(!b.Grid.GridIsTurnedOn|| distributor?.TryGetResourceStats(StringId.Get("ResourceElectricity")) is not {} stats ||
           stats.AvailableResources<=0||b is PowerableBlockComponent {Enabled:false} or PowerableBlockComponent {Supplied:false})
            return PowerOut;
        var inventories=b.Entity.Components.OfType<InventoryComponent>();
        InventoryComponent? bag;
        if(Content.Bins.TryGetValue(b.Definition.Guid,out var idsForBlock)){
            bag=inventories.FirstOrDefault(i=>i.Definition.Guid==idsForBlock.Feeds[0]);
            if(bag==null||idsForBlock.Feeds.Any(id=>!inventories.Any(i=>i.Definition.Guid==id))||!inventories.Any(i=>i.Definition.Guid==idsForBlock.Harvest))
                return "Missing seed or harvest storage. Place a new grower from the updated build.";
        }else bag=inventories.FirstOrDefault();
        if(bag?.ConveyorSystem is not {} system||!Alive(server,system)||system.Entity!=b.Grid.Entity||
           !system.IsInventoryRegistered(bag))return ConveyorOut;
        inv=bag;
        return null;
    }

    // Match both directions. Forward-only sorters and adjacent disconnected
    // cargo containers must never supply water.
    static Group Pumps(Session server,InventoryComponent start,Dictionary<InventoryComponent,Group> cache,Stopwatch clock)
    {
        var incoming=new HashSet<InventoryComponent>();
        var results=new HashSet<InventoryComponent>();
        var mutual=new HashSet<InventoryComponent>{start};
        foreach(bool forward in new[]{false,true}){
            int count=0;
            foreach(var i in ConveyorSystemComponent.IterateReachableInventories(start,null,forward,false)){
                if(++count>1024)return new([],"Network exceeds 1,024 route visits");
                if(count%16==0&&clock.ElapsedMilliseconds>=5)return new([],"Route scan timed out · retrying");
                if(i.ConveyorSystem!=start.ConveyorSystem||!Alive(server,i))continue;
                if(!forward){incoming.Add(i);continue;}
                if(!incoming.Contains(i))continue;
                mutual.Add(i);
                if(i.Entity.TryGet<CubeBlockComponent>() is {} b&&Content.IsPump(b.Definition.Guid)&&
                   Check(server,b,out var verified)==null&&verified==i)results.Add(i);
            }
        }
        var group=new Group(results.ToList());
        foreach(var i in mutual)cache[i]=group;
        return group;
    }

    static decimal Count(InventoryComponent i,ItemDefinition d)=>(decimal)i.CountItem(d);
    static bool Give(InventoryComponent i,ItemDefinition d,int amount){
        decimal before=Count(i,d);
        i.AddItemByDef(d,null,(FixedPoint)amount,allowPartial:false);
        return Count(i,d)==before+amount;
    }
    static bool Take(InventoryComponent i,ItemDefinition d,decimal amount){
        decimal before=Count(i,d);
        if(amount<=0||before<amount)return false;
        i.RemoveItemByDef(d,(FixedPoint)amount);
        return Count(i,d)==before-amount;
    }

    sealed record Items(ItemDefinition Ice,ItemDefinition[] Meals,Dictionary<Species,ItemDefinition> Seeds,Dictionary<Species,ItemDefinition> Produce);
    static Items? ContentItems(){
        var defs=DefinitionManager.Instance;
        if(!defs.TryGetDefinition<ItemDefinition>(Content.Ice,out var ice))return null;
        var meals=new List<ItemDefinition>();
        foreach(var dish in Dish.Book){
            if(!defs.TryGetDefinition<ItemDefinition>(dish.Item,out var item))return null;
            meals.Add(item);
        }
        var result=new Items(ice,meals.ToArray(),new(),new());
        for(int i=0;i<meals.Count;i++)if(!Dish.Book[i].Meal)result.Produce.Add(Dish.Book[i].Product,meals[i]);
        foreach(var c in Crops.All){
            if(!defs.TryGetDefinition<ItemDefinition>(c.Seed,out var seed)||
               !defs.TryGetDefinition<ItemDefinition>(c.Produce,out var produce))return null;
            result.Seeds.Add(c.Id,seed);result.Produce.Add(c.Id,produce);
        }
        if(!defs.TryGetDefinition<ItemDefinition>(Content.DeadPlantMatter,out var waste))return null;
        result.Produce.Add(Species.DeadMatter,waste);
        return result;
    }
    void Allocate(Planting bed,CubeBlockComponent block){
        var feeds=Content.Bins[block.Definition.Guid].Feeds;
        Span<Species> inputs=stackalloc Species[feeds.Length];
        inputs.Clear();
        int mixed=0;
        var lines=new Lineage[feeds.Length];
        foreach(var inv in block.Entity.Components.OfType<InventoryComponent>()){
            int index=Array.IndexOf(feeds,inv.Definition.Guid);
            if(index<0||inv.Items.Length==0)continue;
            // Legacy racks can have several stacks in the original input.
            // Never silently move those items or pick a variety for the player.
            if(inv.Items.Length!=1){mixed|=1<<index;continue;}
            var stack=inv.Items[0];
            if(stack.Amount<1)continue;
            if(Crops.BySeed.TryGetValue(stack.Definition.Guid,out var seed)){
                inputs[index]=seed;
                lines[index]=Lots(inv,stack.Definition).FirstOrDefault()?.Seed??default;
            }
        }
        var attended=tending!=null&&bed.Slots.Contains(tending);
        bed.Allocate(inputs,lines);
        if(attended&&(!bed.Slots.Contains(tending!)||!tending!.Supplied)){
            tending=null;
            notice="Tending stopped. Check the seed feed.";
            revision++;
        }
        for(int i=0;i<feeds.Length;i++)
            if((mixed&(1<<i))!=0&&!bed.Waiting(i))
                bed.Slots[i].Status=$"Feed {i+1} has several stacks. Move each variety to its own feed.";
    }
    static void Publish(Channel link,CubeBlockComponent b,Planting bed,bool powered=true)=>
        Indicator.Publish(link,b,new(bed.Slots.Select(s=>(s.Current,s.Growth.Stage)).ToArray(),
            Signal:powered?LampSignal.Grower(bed):default));
    readonly Dictionary<CubeBlockComponent,Planting> beds=new();
    readonly Appetite hunger=new();
    Items? items;
    Selection? shown;
    Slot? tending;
    long revision,previous=long.MinValue;
    int ticks,cursor;
    long simulationSeconds;
    string notice="";
    readonly HashSet<CubeBlockComponent> processors=new();
    readonly Queue<CubeBlockComponent> pendingGauges=new();

    void RefreshGauges(Channel link,Items d){
        // Sample after irrigation. Never touch inventories on the rendering thread.
        int count=Math.Min(32,pendingGauges.Count);
        for(int i=0;i<count;i++){
            var b=pendingGauges.Dequeue();
            if(!Valid(link.Server,b)){processors.Remove(b);continue;}
            pendingGauges.Enqueue(b);
            int bars=Check(link.Server,b,out var bag)==null
                ? new WaterGauge(Count(bag,d.Ice),Content.PumpUnits(b.Definition.Guid)).Bars : -1;
            Indicator.Publish(link,b,new LightState([],bars));
        }
    }

    Planting? Register(CubeBlockComponent b){
        if(Content.IsPump(b.Definition.Guid)&&processors.Add(b))pendingGauges.Enqueue(b);
        if(Content.Stations.TryGetValue(b.Definition.Guid,out var station)&&!kitchens.ContainsKey(b)){
            var state=FarmProfiles.State(b.Entity);
            if(station==Station.Genetics){
                var lab=new Laboratory(Content.Compact.Contains(b.Definition.Guid));
                lab.Restore(state.Lab,known);
                labs.Add(b,lab);
            }
            var job=new Kitchen();
            if(state.Work is {} work)job.Restore(work,station);
            kitchens.Add(b,job);
            stationQueue.Enqueue(b);
            if(station==Station.Locker)cooling[b]=Math.Clamp(state.Cold,0,Kitchen.Backup(Content.Compact.Contains(b.Definition.Guid)));
        }
        if(!Content.IsGrower(b.Definition.Guid))return null;
        if(!beds.TryGetValue(b,out var bed)){
            if(beds.Count>=128)return null;
            bed=FarmProfiles.Read(b.Entity,Content.SiteOf(b.Definition.Guid),Content.Bins[b.Definition.Guid].Feeds.Length);
            beds.Add(b,bed);
        }
        return bed;
    }
    internal void Tick(Channel link)
    {
        var server=link.Server;
        var time=server.Get<IGameTime>();
        if(server.TryGet<ILoadingPhase>()?.SyncLoading==true||time.DeltaTime!=UpdateTime.TIME_PER_FRAME||
           time.FrameTime.Ticks==previous)return;
        previous=time.FrameTime.Ticks;
        Movement(server);
        for(int i=0;i<12&&FarmProfiles.Take(server.Scene) is {} entity;i++)
            if(server.Scene.IsEntityAlive(entity.DEntity)&&entity.TryGet<CubeBlockComponent>() is {} b&&Valid(server,b))
                Register(b);
        var panel=Volatile.Read(ref link.Active);
        long now=Environment.TickCount64;
        if(panel!=null&&now-Interlocked.Read(ref panel.Seen)>500)panel=null;
        bool changed=!ReferenceEquals(shown,panel);
        if(changed){tending=null;shown=panel;notice="";revision++;}
        bool second=++ticks>=60;
        if(second)ticks=0;
        var ticket=panel==null?null:Interlocked.Exchange(ref panel.Pending,null);
        var suit=Volatile.Read(ref link.Suit);
        if(suit!=null&&now-Interlocked.Read(ref suit.Seen)>700)suit=null;
        var suitRequest=suit==null?null:Interlocked.Exchange(ref suit.Pending,null);
        if(ticks==30&&beds.Count>0&&Solo(server))SampleEnvironment(server,simulationSeconds*2+1);
        if(!second&&pendingStations==0&&ticket==null&&suitRequest==null&&!changed&&!(tending!=null&&ticks%6==0))return;
        link.LocalOnly=Solo(server);
        if(!link.LocalOnly){if(panel!=null)panel.Snapshot=new("Single-player only.");Player=null;return;}
        if((items??=ContentItems()) is not {} d){
            if(panel!=null)panel.Snapshot=new("Enable the latest HaxHarvest content mod.");
            return;
        }
        if(second){
            simulationSeconds++;
            UpdatePlayer(server);
            SaveCook(server);
            link.Sensors.Publish(link);
            if(beds.Count>0){SampleEnvironment(server,simulationSeconds*2);Irrigate(link,d);}
            RefreshGauges(link,d);
        }
        RunKitchens(link,d,panel,second);
        if(!second&&ticket==null&&suitRequest==null&&!changed&&!(tending!=null&&ticks%6==0))return;
        if(suit!=null&&(second||suitRequest!=null))ShowSuit(link,suit,suitRequest,d,now);
        if(panel==null)return;
        var ids=server.SessionComponents.Components.OfType<SinglePlayerSecureEntityIdsSessionComponent>().SingleOrDefault();
        if(panel.Members.Length>1){
            var command=ticket!=null&&ticket.Revision==revision&&now-ticket.At is >=0 and <=750?ticket:null;
            int ready=0,ripe=0;
            var targets=new List<int>();
            bool changedMode=false;
            var reports=new List<string>();
            foreach(var member in panel.Members){
                if(link.Closed||Volatile.Read(ref link.Active)!=panel)return;
                if(ids?.TryGetEntity(member.Id,null)?.TryGet<CubeBlockComponent>() is not {} targetBlock){
                    reports.Add("Block unavailable");continue;
                }
                if(Check(server,targetBlock,out var input) is {} failure){reports.Add(failure);continue;}
                var planting=Register(targetBlock);
                if(planting!=null){
                    var bin=targetBlock.Entity.Components.OfType<InventoryComponent>().First(i=>i.Definition.Guid==Content.Bins[targetBlock.Definition.Guid].Harvest);
                    HarvestBins.Sync(bin,planting,d.Produce);
                    planting.Picked=(i,s)=>Picked(targetBlock,bin,i,s,d);
                    if(command?.Action==ActionId.Harvest){
                        reports.Add(Act(command,planting,bin,d));
                        Allocate(planting,targetBlock);
                        FarmProfiles.Write(targetBlock.Entity,planting);
                        Publish(link,targetBlock,planting);
                    }
                    ripe+=planting.Slots.Count(s=>s.CanHarvest&&!s.Dead);
                }else if(Content.Stations.ContainsKey(targetBlock.Definition.Guid)&&command!=null){
                    if(Player==null&&!FindPlayer(server)){reports.Add("Engineer unavailable");continue;}
                    if(command.Action==ActionId.Reclaim){
                        reports.Add(Compost(input,d.Produce[Species.DeadMatter])??"No expired food here.");
                    }else if(command.Action is ActionId.Prep or ActionId.Batch or ActionId.Cancel or ActionId.Stock or ActionId.Propagate or ActionId.Mode &&
                             !labs.ContainsKey(targetBlock)&&kitchens.TryGetValue(targetBlock,out var job)){
                        if(command.Action!=ActionId.Mode||!changedMode){
                            ShowKitchen(targetBlock,input,member,command,d,group:true);
                            if(command.Action==ActionId.Mode)changedMode=true;
                            reports.Add(notice);
                        }
                    }
                }
                if(kitchens.TryGetValue(targetBlock,out var kitchen))targets.Add(kitchen.Target);
                ready++;
            }
            if(command!=null){
                revision++;
                notice=string.Join("\n",reports.GroupBy(r=>r).Take(4).Select(g=>$"{g.Count()} × {g.Key}"));
                SaveCook(server);
            }
            panel.Snapshot=new($"{ready}/{panel.Members.Length} ready"+(ripe>0?$" · {ripe} ripe":"")+"\n"+notice,
                revision,Enabled:ready>0,Hunger:hunger.Mode,Creative:creativeWorld,Targets:targets.ToArray());
            return;
        }
        if(ids?.TryGetEntity(panel.Id,null)?.TryGet<CubeBlockComponent>() is not {} block){
            panel.Snapshot=new("Select a completed block.");revision++;return;
        }
        if(Check(server,block,out var bag) is {} fault){
            if((fault==PowerOut||fault==ConveyorOut)&&beds.TryGetValue(block,out var offline)){
                var affected=offline.Slots.Where(s=>s.Dry>0).OrderByDescending(s=>s.Dry).FirstOrDefault();
                if(affected!=null)fault+="\n"+affected.Status;
            }
            panel.Snapshot=new(fault);revision++;return;
        }
        Register(block);
        if(Content.Stations.ContainsKey(block.Definition.Guid)){
            if(Player==null&&!FindPlayer(server)){panel.Snapshot=new("Waiting for local engineer.");return;}
            var current=ticket!=null&&ticket.Revision==revision&&now-ticket.At is >=0 and <=750&&
                panel==Volatile.Read(ref link.Active)&&!link.Closed?ticket:null;
            if(labs.TryGetValue(block,out var lab))ShowLaboratory(block,bag,lab,panel,current,d);
            else ShowKitchen(block,bag,panel,current,d);
            if(current!=null)SaveCook(server);
            return;
        }
        var bed=Register(block);
        if(bed==null&&Content.IsGrower(block.Definition.Guid)){panel.Snapshot=new("128 growing blocks already active.");return;}
        var output=bed==null?bag:block.Entity.Components.OfType<InventoryComponent>().First(i=>i.Definition.Guid==Content.Bins[block.Definition.Guid].Harvest);
        if(bed!=null){
            HarvestBins.Sync(output,bed,d.Produce);
            bed.Picked=(i,s)=>Picked(block,output,i,s,d);
            Allocate(bed,block);
            if(changed){Publish(link,block,bed);FarmProfiles.Write(block.Entity,bed);}
        }
        if(ticket!=null&&ticket.Revision==revision&&now-ticket.At is >=0 and <=750&&
           panel==Volatile.Read(ref link.Active)&&!link.Closed){
            revision++;
            notice=Act(ticket,bed,output,d);
            if(bed!=null){
                Allocate(bed,block);
                FarmProfiles.Write(block.Entity,bed);
                Publish(link,block,bed);
            }
        }
        if(bed==null){
            var gauge=new WaterGauge(Count(bag,d.Ice),Content.PumpUnits(block.Definition.Guid));
            panel.Snapshot=new(gauge.Report()+"\nConnect a two-way conveyor route to the growers.",revision,Enabled:true,Bars:gauge.Bars);
            return;
        }
        if(tending is {} target&&ticks%6==0&&ticket==null&&panel==Volatile.Read(ref link.Active)&&
           !link.Closed&&bed.Slots.Contains(target)&&target.Supplied){
            target.Care.Advance(hunger);
            notice=$"Tending {target.Care.Percent}% · keep this block selected.";
            FarmProfiles.Write(block.Entity,bed);
            if(target.Care.Complete){tending=null;notice="Tended · one extra at harvest.";revision++;}
        }
        var rows=bed.Slots.Select(s=>{
            var id=s.Current;
            string name=id==Species.Empty?"Empty":Crops.ById[id].Name;
            string growth=s.Growth.Planted?$"   {s.Growth.Paid*100/s.Growth.Cycle}%":"";
            return new SlotRow($"{name}{growth}"+(id==Species.Empty?"":$"   ·   {s.Line.Name}   ·   grade {s.Grade}")+$"\n{s.Status}"+(s.Care.Complete?"   +1":""),
                s.CanHarvest&&!s.Dead&&s!=tending,s.Supplied&&!s.Dead&&!s.Care.Complete&&tending==null);
        }).ToArray();
        string info=hunger.Summary+"\n"+(bed.Site==Site.Culture?"":bed.Weight.Status+"\n");
        var held=Crops.All.Where(c=>c.Fits(bed.Site)&&Count(output,d.Produce[c.Id])>0).Select(c=>$"{c.Name} {Count(output,d.Produce[c.Id]):0}").ToArray();
        if(held.Length!=0)info+="Harvest · "+string.Join("   ",held)+"\n";
        decimal waste=Count(output,d.Produce[Species.DeadMatter]);
        if(waste>0)info+=$"Dead plant matter   {waste:0} · empty Harvest to replant\n";
        panel.Snapshot=new(info+notice,revision,bed.Site,rows,true);
    }
    string Act(CommandTicket req,Planting? bed,InventoryComponent output,Items d){
        if(bed==null||req.Slot< -1||req.Slot>=bed.Slots.Length)return "Select a growing slot.";
        var selected=req.Slot==-1?null:bed.Slots[req.Slot];

        switch(req.Action){
            case ActionId.Harvest:
                if(!bed.Slots.Any(s=>s.CanHarvest&&!s.Dead&&(selected==null||selected==s)))return "No ripe crops.";
                if(tending is {CanHarvest:true}&&(selected==null||selected==tending))return "Finish tending before picking.";
                if(!bed.Harvest(req.Slot,(id,n)=>HarvestBins.Append(output,d.Produce[id],n)))
                    return "Make space in Harvest and pick again.";
                return bed.Slots.Any(s=>s.Growth.Ripe&&(selected==null||selected==s))
                    ?"Some crops still ripe. Make space and pick again.":"Picked. Empty each stack to free its plot.";
            case ActionId.Tend:
                if(selected==null||selected.Dead||!selected.Supplied||selected.Care.Complete||tending!=null)return "Check the cartridge and planting.";
                selected.Care.Start();tending=selected;
                return "Tending · keep this block selected.";
            default:return "Unknown action.";
        }
    }
    sealed class Group(List<InventoryComponent> sources,string? error=null)
    {
        internal readonly List<InventoryComponent> Sources=sources;
        internal readonly string? Error=error;
        internal readonly List<(Slot Slot,decimal Need,int Elapsed)> Requests=new();
    }

    // A short ray per row is enough for construction shadows. The local
    // gravity normal also prevents inverted beds and below-horizon growth.
    static string? BedLight(Session server,MatrixD pose,double row){
        var sun=server.SessionComponents.Components.OfType<SunSessionComponent>().FirstOrDefault();
        var space=server.SessionComponents.Components.OfType<IPhysics>().FirstOrDefault();
        if(sun==null||space==null)return "Waiting for sunlight data";
        var (az,el)=sun.GetSunDirection();
        var dir=-(Vector3D)Vector3.CreateFromAzimuthAndElevation(MathHelper.ToRadians(az),MathHelper.ToRadians(el));
        if(!(Vector3D.Dot(dir,pose.Up)>.01))return "Waiting for daylight";
        var start=Vector3D.Transform(new Vector3D(.125-(row-1.5)*.56,.39,.125),pose);
        using var hits=Keen.VRage.Library.Memory.Buffer.Inline1<SweepQueryHit>("HaxHarvest sunlight");
        using var ray=RayCastArgs.CreateFromTo(start,start+dir*200);
        space.CastRay(hits,in ray,CollisionPreset.Closest);
        return hits.Count>0?"Row in shade":null;
    }
    void Irrigate(Channel link,Items d)
    {
        var groups=new Dictionary<InventoryComponent,Group>();
        var server=link.Server;
        var work=beds.ToArray();
        var refreshed=new List<(CubeBlockComponent Block,Planting Bed,InventoryComponent Output,bool Powered)>();
        var budget=Stopwatch.StartNew();
        for(int n=0;n<work.Length;n++){
            if(n>0&&budget.ElapsedMilliseconds>=5)break;
            cursor%=work.Length;
            var (block,bed)=work[cursor++];
            if(!Valid(server,block)){beds.Remove(block);lastPositions.Remove(block);continue;}
            int elapsed=bed.Sample(simulationSeconds);
            var fault=Check(server,block,out var bag);
            foreach(var slot in bed.Slots)slot.Flowing=false;
            bool outage=fault is PowerOut or ConveyorOut;
            if(fault!=null&&!outage){
                foreach(var slot in bed.Slots){slot.Growth.Blocked();slot.Status=fault;}
                Publish(link,block,bed,false);
                continue;
            }
            var output=block.Entity.Components.OfType<InventoryComponent>().FirstOrDefault(i=>i.Definition.Guid==Content.Bins[block.Definition.Guid].Harvest);
            if(output==null)continue;
            HarvestBins.Sync(output,bed,d.Produce);
            if(outage){
                foreach(var slot in bed.Slots)slot.Outage(fault==PowerOut?"No power":"No water",elapsed);
                refreshed.Add((block,bed,output,fault!=PowerOut));
                continue;
            }
            Allocate(bed,block);
            if(bed.Slots.All(s=>s.Current==Species.Empty)){FarmProfiles.Write(block.Entity,bed);Publish(link,block,bed);continue;}
            var pose=(MatrixD)block.Data.GetWorldTransform();
            var weight=bed.Weight;
            double gravity=bed.Site==Site.Culture?0:weight.RateGravity;
            Group? group=null;
            for(int index=0;index<bed.Slots.Length;index++){
                var slot=bed.Slots[index];
                if(slot.Current==Species.Empty||slot.Dead)continue;
                void Pause(string reason){slot.Growth.Blocked();slot.Status=reason;}
                if(group==null&&!groups.TryGetValue(bag,out group))group=Pumps(server,bag,groups,budget);
                if(group.Error!=null){Pause(group.Error);continue;}
                if(group.Sources.Count==0){slot.Outage("Connect ice processor",elapsed);continue;}
                if(!slot.Supplied||slot.Growth.Ripe||bed.Site==Site.Bed){
                    if(!group.Sources.Any(p=>Count(p,d.Ice)>=.001m)){slot.Outage("Load ice in processor",elapsed);continue;}
                    slot.Recover();
                    if(slot.Growth.Ripe)continue;
                    if(!slot.Supplied){slot.Growth.Blocked();continue;}
                    if(!weight.Settled){Pause(weight.Status);continue;}
                    if(!weight.BedOk){Pause("Needs ≥0.30 g into soil and ≤30° tilt");continue;}
                    if(BedLight(server,pose,bed.Slots.Length==1?1.5:index) is {} issue){Pause(issue);continue;}
                }
                var spec=Crops.ById[slot.Current];
                if(bed.Site!=Site.Culture&&!weight.Ready){Pause("Measuring gravity");continue;}
                if(spec.Orbit&&!weight.OrbitOk){Pause("Needs 0.10 g or less");continue;}
                slot.Evaluate(gravity);
                int seconds=slot.Period(spec,gravity);
                double left=(1-slot.Growth.Paid/(double)slot.Growth.Cycle)*seconds;
                slot.Status=left<=60?$"Growing · {Math.Ceiling(left)} s left":$"Growing · {Math.Ceiling(left/60)} min left";
                decimal need=slot.Growth.Rate(seconds);
                group.Requests.Add((slot,need,elapsed));
            }
            refreshed.Add((block,bed,output,fault!=PowerOut));
        }
        foreach(var group in groups.Values.Distinct()){
            var pumps=group.Sources.Where(p=>Count(p,d.Ice)>=.001m).ToList();
            int stock=pumps.Sum(p=>(int)Math.Min(65536,Count(p,d.Ice)*1000));
            int capacity=pumps.Sum(p=>Content.PumpUnits(p.Entity.TryGet<CubeBlockComponent>()!.Definition.Guid));
            int Charge(int grams){
                int paid=0;
                foreach(var pump in pumps){
                    if(paid==grams)break;
                    int debit=(int)Math.Min(grams-paid,Count(pump,d.Ice)*1000);
                    if(debit>0&&Take(pump,d.Ice,debit/1000m))paid+=debit;
                }
                return paid;
            }
            decimal ratio=Circulation.Feed(group.Requests.Select(x=>(x.Slot.Growth,x.Need)).ToList(),capacity,stock,Charge);
            foreach(var (slot,_,elapsed) in group.Requests){
                if(ratio==0){slot.Outage("Load ice in processor",elapsed);continue;}
                slot.Recover();
                slot.Flowing=true;
                if(ratio<1)slot.Status="Limited water flow";
            }
        }
        foreach(var (block,bed,output,powered) in refreshed){
            if(bed.Slots.Any(s=>s.CanHarvest)){
                if(tending is {Dead:true}&&bed.Slots.Contains(tending)){
                    tending=null;revision++;notice="Crop finished.";
                }
                foreach(var slot in bed.Slots)
                    if(slot.Growth.Ripe&&slot.Dry==0)slot.Status=$"Ripe · {slot.Output} units · waiting for Harvest";
                if(bed.DeliverWaste((id,n)=>HarvestBins.Append(output,d.Produce[id],n)))
                    FarmProfiles.Write(block.Entity,bed);
            }
            FarmProfiles.Write(block.Entity,bed);
            Publish(link,block,bed,powered);
        }
    }
}
