using HaxHarvest;

static void Require(bool pass,string label)
{
    if(!pass)throw new Exception(label);
}
foreach(var (g,length) in new[]{(0d,720),(.10,720),(.11,840),(.60,840),(1d,960)}){
    var crop=new Plot();
    Require(crop.Stage==-1&&crop.Need(g)==0,"unsown");
    crop.Sow();
    var stages=new HashSet<int>();
    int consumed=0;
    for(int second=1;second<=length;second++){
        int debit=crop.Demand(crop.Need(g));
        crop.Meter(debit);
        consumed+=debit;
        stages.Add(crop.Stage);
        Require(crop.Ripe==(second==length),"timing "+g+" g, second "+second);
    }
    Require(consumed==750&&stages.SetEquals([0,1,2,3,4]),"stage or water total");
    Require(!crop.Pick(()=>false)&&crop.Ripe,"full output");
    int leaves=0;
    Require(crop.Pick(()=>{leaves+=6;return true;})&&!crop.Pick(()=>true)&&leaves==6,"harvest exactly once");
    Console.WriteLine($"{g} g  {length} seconds  {consumed} grams  {leaves} leaves");
}
var interrupted=new Plot();
interrupted.Sow();
for(int i=0;i<100;i++)interrupted.Meter(interrupted.Demand(interrupted.Need(0)));
int progress=interrupted.Paid;
for(int i=0;i<3000;i++)interrupted.Blocked();
Require(interrupted.Paid==progress,"no offline growth or loss");
Require(interrupted.Demand(interrupted.Need(0))==1,"no catch-up");
Require(Circulation.Scale(1,0,500)==0&&Circulation.Scale(1,1,0)==0,"offline supply");
Require(Circulation.Scale(50,2,500)==1&&Circulation.Scale(50,2,25)==.5m,"split load");
var group=Enumerable.Range(0,48).Select(_=>new Plot()).ToList();
group.ForEach(x=>x.Sow());
for(int i=0;i<60;i++){
    decimal ratio=Circulation.Scale(group.Sum(x=>x.Need(0)),1,9999);
    foreach(var x in group)x.Meter(x.Demand(x.Need(0)*ratio));
}
Require(group.Sum(x=>x.Paid)<=2000&&group.All(x=>x.Paid==41),"fair pump throttling");
var appetite=new Appetite();
for(int i=0;i<1200;i++)appetite.Second();
Require(appetite.Remaining==80&&!appetite.Eat(()=>false)&&appetite.Remaining==80,"failed meal");
Require(appetite.Eat(()=>true)&&appetite.Remaining==100&&appetite.Buff==1320,"salad");
for(int i=0;i<1320;i++)appetite.Second();
Require(appetite.Buff==0&&appetite.Remaining==78,"expiry");
Console.WriteLine("Flow, pause, delivery and hunger checks passed.");
var drip=Enumerable.Range(0,3).Select(_=>new Plot()).ToList();
drip.ForEach(x=>x.Sow());
for(int second=0;second<300;second++)
    Circulation.Feed(drip.Select(x=>(x,x.Need(0))).ToList(),1,1,grams=>grams);
Require(drip.Max(x=>x.Paid)-drip.Min(x=>x.Paid)<=1&&drip.Sum(x=>x.Paid)>=297,"slow trickle starvation");
foreach(bool fed in new[]{false,true}){
    var cook=new Appetite();
    if(fed)cook.Eat(()=>true);
    var cut=new Tending();
    Require(cut.Yield==6,"base harvest");
    cut.Start();
    int t=0;
    while(!cut.Complete&&t<60){cut.Advance(cook);t++;}
    Require(t==(fed?44:50)&&cut.Yield==7,"Grower speed");
}
Console.WriteLine("Slow feed fairness and Grower tending passed.");
var examples=File.ReadAllLines("bin/meal-checks.txt");
Require(examples.Length==4000,"recipe coverage");
foreach(string line in examples){
    string[] v=line.Split('|');
    var plate=Menu.Dishes[int.Parse(v[0])].Prepare(int.Parse(v[1]),int.Parse(v[2]));
    Require(plate.Strength*100==decimal.Parse(v[3],System.Globalization.CultureInfo.InvariantCulture)&&
            plate.Seconds==int.Parse(v[4]),line);
}
Plate Master(Benefit role)=>Menu.Dishes.Where(d=>d.Role==role).Select(d=>d.Prepare(70,5)).MaxBy(p=>p.Strength);
var effect=new MealEffect();
effect.Replace(Master(Benefit.Boarder));
Require(effect.ReloadTime(3)==2&&effect.RecoilTime(3)==3,"reload affects reload only");
effect.Replace(Master(Benefit.Sentinel));
Require(effect.ReloadTime(3)==3&&effect.RecoilTime(3)==2,"replace");
effect.Replace(Master(Benefit.Skirmisher));
Require(effect.DrawTime(2.8m)==2,"switch weapon");
effect.Replace(Master(Benefit.Vanguard));
Require(effect.Damage(100,Impact.SmallArms)==80&&effect.Damage(100,Impact.Blast)==100,"projectiles");
effect.Replace(Master(Benefit.Bulwark));
Require(effect.Damage(100,Impact.Blast)==75&&effect.Damage(100,Impact.ShipWeapon)==100,"ship weapons");
effect.Replace(Master(Benefit.Evacuee));
effect.Hit(false,.2m);
Require(effect.SprintSpeed==1,"no environmental trigger");
effect.Hit(true,.35m);
Require(effect.SprintSpeed==1,"threshold");
effect.Hit(true,.34m);
Require(effect.SprintSpeed==1.2m,"escape");
for(int i=0;i<6;i++)effect.Second();
effect.Replace(Master(Benefit.Builder));
effect.Replace(Master(Benefit.Evacuee));
effect.Hit(true,.25m);
Require(effect.SprintSpeed==1,"no cooldown refresh");
for(int i=0;i<54;i++)effect.Second();
effect.Hit(true,.25m);
Require(effect.SprintSpeed==1.2m,"re-arm");
Console.WriteLine("4,000 cookbook checks and six combat rule tests passed.");
// Both hydroponic blocks must accept the same cartridges and produce the
// same items. Compare the game definitions to the actual playable crops.
foreach(var (site,block,slots) in new[]{(Site.Pod,"HydroponicPod",1),(Site.Rack,"HydroponicRack",4),(Site.Bed,"GardenBed",4),(Site.Culture,"CultureCabinet",4)}){
    foreach(var filter in Enumerable.Range(1,slots).Select(i=>i==1?"Seeds":"Seeds"+i).Append("Harvest")){
        string path=Path.Combine(AppContext.BaseDirectory,"Filters",$"{block}_{filter}.def");
        using var file=System.Text.Json.JsonDocument.Parse(File.ReadAllText(path));
        var inv=file.RootElement.GetProperty("$Value");
        var allowed=inv.GetProperty("WhitelistedItems").EnumerateArray().Select(x=>x.GetGuid()).ToHashSet();
        Require(inv.GetProperty("MaxStacks").GetInt32()==(filter=="Harvest"?slots:1),block+" stack count");
        if(filter=="Harvest")Require(allowed.Remove(new Guid("855719ab-5bab-56a1-816d-ae53a9c26ab6")),block+" waste filter");
        Require(allowed.SetEquals(Crops.All.Where(c=>c.Fits(site)).Select(c=>filter=="Harvest"?c.Produce:c.Seed)),block+" "+filter);
    }
}
foreach(var crop in Crops.All){
    bool hydro=crop.Fits(Site.Rack);
    Require(crop.Fits(Site.Pod)==hydro,crop.Name+" hydroponic eligibility");
    var pod=new Planting(Site.Pod);
    Require(pod.Slots.Length==1,"pod slot count");
    pod.Allocate([crop.Id]);
    Require(pod.Slots[0].Supplied==hydro,crop.Name+" cartridge");
    if(!hydro)continue;
    var automatic=new Planting(Site.Pod);
    automatic.Allocate([crop.Id]);
    Require(automatic.Slots.Single().Current==crop.Id,"automatic pod planting");
    Require(crop.Cost(Site.Pod)==crop.Cost(Site.Rack),"ice parity");
    foreach(double g in new[]{0d,.1,.3,.6,1,2})
        Require(crop.Seconds(Site.Pod,g)==crop.Seconds(Site.Rack,g),"hydroponic growth time");
    var plot=pod.Slots[0].Growth;
    int period=crop.Seconds(Site.Pod,0);
    for(int i=0;i<period;i++)plot.Meter(plot.Demand(plot.Rate(period)));
    Require(pod.Slots[0].Pick((id,n)=>id==crop.Id&&n==crop.Yield),"pod harvest");
}
Console.WriteLine("Pod and rack filters, cartridge selection, growth and yield passed.");
var rack=new Planting(Site.Rack);
Require(rack.Restore("2.2,2.1,1.1,3.0"),"legacy planner settings readable");
rack.Allocate([Species.Empty,Species.Tomato,Species.Wheat,Species.Lettuce]);
Require(rack.Slots.Select(s=>s.Current).SequenceEqual(new[]{Species.Empty,Species.Tomato,Species.Empty,Species.Lettuce}),"only physical feed can set the crop");
var secondPlot=rack.Slots[1];
secondPlot.Growth.Meter(secondPlot.Growth.Demand(50));
rack.Allocate([Species.Tomato,Species.Empty,Species.Tomato,Species.Empty]);
Require(!secondPlot.Supplied&&secondPlot.Growth.Paid==50&&!rack.Slots[3].Supplied,"no borrowing between plots");
rack.Allocate([Species.Empty,Species.Tomato,Species.Empty,Species.Lettuce]);
Require(secondPlot.Supplied&&secondPlot.Growth.Paid==50,"same seed resumes");
rack.Allocate([Species.Empty,Species.Lettuce,Species.Empty,Species.Lettuce]);
Require(rack.Slots[1].Current==Species.Lettuce&&rack.Slots[1].Growth.Paid==0,"different variety starts from zero");
var bed=new Planting(Site.Bed);
bed.Allocate([Species.Lettuce,Species.Wheat,Species.Empty,Species.Tomato]);
Require(bed.Slots.Select(s=>s.Supplied).SequenceEqual(new[]{false,true,false,true}),"individual garden feeds");
foreach(var spec in Crops.All)foreach(Site site in Enum.GetValues<Site>().Where(spec.Fits))foreach(double g in new[]{0d,.4,1}){
    int period=spec.Seconds(site,g);
    var p=new Plot(spec.Cost(site));p.Sow();
    for(int i=0;i<period;i++)p.Meter(p.Demand(p.Rate(period)));
    Require(p.Ripe&&p.Paid==spec.Cost(site),spec.Name+" cycle");
}
Console.WriteLine("Per-plot cartridges, empty feeds, legacy overrides, swap and crop cycles passed.");
// Harvest batches share one native inventory. Removing the second stack
// of the same crop must release the second plot even after a save/reload.
var plots=new Planting(Site.Rack);
var stockpile=new[]{Species.Lettuce,Species.Lettuce,Species.Tomato,Species.Empty};
plots.Allocate(stockpile);
foreach(var cell in plots.Slots.Take(3))cell.Growth.Meter(cell.Growth.Demand(cell.Growth.Cycle));
plots.Slots[1].Care.Start();
for(int tick=0;tick<50;tick++)plots.Slots[1].Care.Advance(new Appetite());
int deposited=0;
Require(!plots.DeliverWaste((_,_)=>throw new Exception("automatic harvest")),"ripe produce stays on plant");
Require(!plots.Harvest(-1,(_,_)=>false)&&plots.Slots[0].CanHarvest,"jam holds ripe crop");
Require(plots.Harvest(0,(id,n)=>{deposited+=n;return true;})&&deposited==6&&plots.Slots[1].CanHarvest,"individual pick");
Require(plots.Harvest(-1,(id,n)=>{deposited+=n;return true;})&&deposited==21,"harvest remaining and tending");
Require(!plots.Harvest(-1,(_,_)=>throw new Exception("duplicate")),"harvest once");
string saved=plots.Encode();
var moved=new Planting(Site.Rack);
Require(moved.Restore(saved)&&moved.MoveStack(0,2,6),"move lettuce to end");
Require(moved.Waiting(0)&&moved.Waiting(1),"no pickup from same-bin move");
Require(moved.Reconcile(id=>id==Species.Lettuce?6:8,0)&&moved.Waiting(0)&&!moved.Waiting(1),"reordered stacks release the matching plot");
var bulk=new Planting(Site.Rack);
Require(bulk.Restore(saved)&&bulk.Reconcile(id=>id==Species.Lettuce?7:8),"partial conveyor transfer");
Require(bulk.Waiting(0)&&bulk.Waiting(1),"partial extraction leaves both plots occupied");
Require(bulk.Reconcile(id=>id==Species.Lettuce?6:8)&&bulk.Waiting(0)&&!bulk.Waiting(1)&&bulk.Waiting(2),"bulk extraction consumes last matching stack");
plots=new Planting(Site.Rack);
Require(plots.Restore(saved)&&plots.Encode()==saved,"remember waiting plots");
plots.Allocate(stockpile);
Require(plots.Slots.All(s=>s.Current==Species.Empty),"no replant while occupied");
Require(plots.Reconcile(id=>id==Species.Lettuce?9:8,1)&&plots.Waiting(1),"partial second pickup");
plots.Allocate(stockpile);
Require(plots.Waiting(0)&&plots.Waiting(1)&&!plots.Slots[1].Supplied,"partial pickup keeps both locked");
Require(plots.Reconcile(id=>id==Species.Lettuce?6:8,1),"finish second pickup");
plots.Allocate(stockpile);
Require(plots.Waiting(0)&&plots.Slots[1].Current==Species.Lettuce&&!plots.Slots[1].Care.Complete,"only second replanted");
Require(plots.Reconcile(_=>0),"conveyor collected remainder");
plots.Allocate(stockpile);
Require(plots.Slots[0].Supplied&&plots.Slots[2].Current==Species.Tomato,"loaded feeds restart only after pickup");
var overdue=new Planting(Site.Pod);
overdue.Allocate([Species.Lettuce]);
var ripe=overdue.Slots[0];
ripe.Growth.Meter(ripe.Growth.Demand(750));
ripe.Outage("Grid offline",overdue.Sample(1));
ripe.Outage("Grid offline",overdue.Sample(Slot.Grace));
Require(ripe.Dead&&!overdue.Harvest(0,(_,_)=>true),"unpicked plants still need irrigation");
Require(overdue.DeliverWaste((id,n)=>id==Species.DeadMatter&&n==1),"waste from dead mature plant");
var stress=new Planting(Site.Pod);
stress.Allocate([Species.Lettuce]);
var plant=stress.Slots[0];
for(int t=0;t<Slot.Grace-1;t++)plant.Outage("No ice");
Require(!plant.Dead&&!plant.CanHarvest&&plant.Status.Contains("00:00:01"),"four hours of grace");
plant.Recover();
plant.Outage("No power");
Require(plant.Dry==1,"water and power restored reset grace");
for(int t=1;t<Slot.Grace;t++)plant.Outage("No power");
Require(plant.Dead&&!stress.DeliverWaste((_,_)=>false),"dead matter waits for room");
Require(stress.DeliverWaste((id,n)=>id==Species.DeadMatter&&n==1),"dead matter instead of food");
stress.Allocate([Species.Lettuce]);
Require(stress.Waiting(0)&&plant.Current==Species.Empty,"waste locks plot");
Require(stress.Reconcile(_=>0),"collect waste");
stress.Allocate([Species.Lettuce]);
Require(plant.Supplied&&!plant.Dead&&plant.Current==Species.Lettuce,"fresh growth after clearing waste");
Require(new Planting(Site.Pod).Restore("0.0"),"older planting settings");
Console.WriteLine("Manual harvest, partial pickup, plot locks, four-hour grace and dead matter passed.");
var kitchen=new Kitchen();
int served=0;
Require(!kitchen.Add(-1,1)&&!kitchen.Add(0,32),"orders are bounded");
Require(kitchen.Add(2,5)&&kitchen.Add(1,1),"batch queue");
for(int i=0;i<150;i++)kitchen.Second(1,id=>id==Species.Wheat?0:100,_=>throw new Exception("cooked with missing wheat"));
Require(kitchen.State.Contains("Wheat")&&kitchen.Count==6,"missing stock");
for(int i=0;i<120;i++)kitchen.Second(1,_=>100,_=>false);
Require(kitchen.State.StartsWith("Make room")&&kitchen.Count==6,"blocked output");
kitchen.Second(1,_=>100,index=>{served++;return index==2;});
Require(kitchen.Count==5&&served==1,"cook once after unblocking");
kitchen.Clear();
Require(kitchen.Count==0&&kitchen.Current==-1,"cancel");
var pantry=new Dictionary<Species,int>{{Species.Wheat,2},{Species.Tomato,0}};
bool rejected=Kitchen.TryDeliver(Dish.Book[2],()=>{served++;return true;},()=>{served--;return true;},
    (s,n)=>{if(pantry[s]<n)return false;pantry[s]-=n;return true;},(s,n)=>{pantry[s]+=n;return true;});
Require(!rejected&&served==1&&pantry[Species.Wheat]==2,"rollback a changed input");
var diner=new Appetite();
Require(diner.Eat(()=>true,Dish.Book[1].Recipe)&&diner.CookRate==1.15m,"cook meal effect");
Require(diner.Eat(()=>true,Dish.Book[2].Recipe)&&diner.CookRate==1,"replace cook buff");
for(int i=0;i<300;i++)diner.Second();
Require(diner.Seconds==5760,"Keeper slower hunger");
Console.WriteLine("Kitchen batches, stock, blocked output, cancellation, rollback and three effects passed.");
GeneticsChecks.Run();
Expansion.Run();
var simple=Dish.Book.Where(d=>d.CanMake(Station.Galley)).ToArray();
using var galleyBin=System.Text.Json.JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"Filters","CompactGalley_Inventory.def")));
var itemsAllowed=galleyBin.RootElement.GetProperty("$Value").GetProperty("WhitelistedItems")
    .EnumerateArray().Select(v=>v.GetGuid()).ToHashSet();
Require(Dish.Book.Where(d=>d.Meal&&itemsAllowed.Contains(d.Item)).SequenceEqual(simple),"galley native filter matches playable recipes");
Require(simple.Length==33 && simple.Contains(Dish.Book[0]) && simple.Contains(Dish.Book[2]),"galley menu");
Require(simple.All(d=>d.Meal&&d.Recipe.Type!=MealType.Gourmet&&d.Cost.All(c=>Crops.ById.ContainsKey(c.Id))),"raw galley ingredients");
foreach(var station in new[]{Station.Galley,Station.Mill,Station.Fermenter,Station.Dryer,Station.Recycler}){
    int index=Array.FindIndex(Dish.Book,d=>d.CanMake(station));
    var machine=new Kitchen();
    Require(machine.Add(index,1),"compact order");
    int completed=0;
    void Tick()=>machine.Second(Kitchen.Rate(true),_=>100,i=>{completed++;return i==index;},100);
    for(int t=1;t<2*Dish.Book[index].Work;t++)Tick();
    var snapshot=machine.Capture();
    machine=new Kitchen();
    Require(completed==0&&machine.Restore(snapshot,station),"half-speed work survives save");
    Tick();
    Require(completed==1&&machine.Count==0,"half-speed work completes once");
}
Require(Kitchen.Backup(true)==120&&Kitchen.Backup(false)==600,"cooling reserve");
foreach(var medium in new[]{Site.Bed,Site.Culture}){
    var plot=new Planting(medium,1);
    var compatible=Crops.All.First(c=>c.Fits(medium));
    plot.Allocate([compatible.Id]);
    var restored=new Planting(medium,1);
    Require(restored.Restore(plot.Encode())&&restored.Slots.Single().Current==compatible.Id,"one-cell save");
}
Console.WriteLine("Compact stations, 33 galley meals and single-plot saves passed.");
var litJob=new Kitchen();
Require(litJob.Signal.Mode==Lamp.Idle&&litJob.Add(0,1),"standby lamp");
litJob.Second(1,_=>0,_=>false);
Require(litJob.Signal.Mode==Lamp.Blocked,"missing input lamp");
litJob.Second(Dish.Book[0].Work/2m,_=>99,_=>false);
Require(litJob.Signal==new LampSignal(Lamp.Working,4),"working strip");
litJob.Second(Dish.Book[0].Work/2m,_=>99,_=>false);
Require(litJob.Signal.Mode==Lamp.Blocked,"full output lamp");
litJob.Clear();
Require(litJob.Signal.Mode==Lamp.Idle,"cancel clears error");
Require(LampSignal.Cooling(120,120,true).Mode==Lamp.Ready&&LampSignal.Cooling(40,120,false)==new LampSignal(Lamp.Reserve,3)&&
        LampSignal.Cooling(0,120,false).Mode==Lamp.Off,"backup drains to dark");
var litBed=new Planting(Site.Pod);
litBed.Allocate([Species.Lettuce]);
var growing=litBed.Slots[0];
growing.Flowing=true;
Require(LampSignal.Grower(litBed).Mode==Lamp.Working,"growth strip");
growing.Outage("dry");
Require(LampSignal.Grower(litBed).Mode==Lamp.Blocked,"dry warning");
growing.Recover();
for(int i=0;i<growing.Growth.Cycle;i++)growing.Growth.Meter(growing.Growth.Demand(1));
Require(LampSignal.Grower(litBed).Mode==Lamp.Ready,"harvest lamp");
Console.WriteLine("PASS processing, blocked input/output, idle, refrigeration and crop status transitions");
var groups=HaxHarvest.Game.Content.ToolbarGroups;
var ids=groups.SelectMany(g=>g.SelectMany(p=>p)).ToArray();
Require(groups.Length==4&&ids.Length==25&&ids.Distinct().Count()==25&&HaxHarvest.Game.Content.Compositions.SetEquals(ids),"all toolbar blocks");
foreach(var tileGroup in groups)
for(int i=0;i<tileGroup.Length;i++){
    var type=tileGroup[i];
    var following=tileGroup[(i+1)%tileGroup.Length];
    foreach(var id in type){
        var sizes=ToolbarOrder.Candidates(tileGroup,id,true).ToArray();
        Require(sizes.SequenceEqual(type.Where(item=>item!=id)),"only paired sizes");
        var cycle=ToolbarOrder.Candidates(tileGroup,id,false).ToArray();
        Require(cycle.First()==following[Math.Min(following.Length-1,Array.IndexOf(type,id))],"type and size");
        Require(cycle.ToHashSet().SetEquals(tileGroup.SelectMany(pair=>pair).Except(type)),"skip locked machines");
    }
}
Require(EquipmentGuide.Cookbook.Length==162,"complete meal list");
foreach(var station in Enum.GetValues<Station>()){
    var index=EquipmentGuide.Products[station];
    Require(index.Distinct().Count()==index.Length,"duplicate products");
    Require(EquipmentGuide.FinishesMeals(station)==(station is Station.Cooker or Station.Galley or Station.Dryer or Station.Prep),"meal station");
    foreach(var dish in Dish.Book){
        Require(index.Contains(Array.IndexOf(Dish.Book,dish))==dish.CanMake(station),"local recipes");
        if(!dish.CanMake(station))continue;
        Require(dish.Ingredients.Length>0&&EquipmentGuide.Sources(dish).Length>0&&EquipmentGuide.Makers(dish).Contains(EquipmentGuide.Name(station)),"equipment guide");
    }
}
foreach(var site in Enum.GetValues<Site>()){
    var eligible=EquipmentGuide.CropsFor(site);
    Require(eligible.Length>0&&eligible.All(c=>c.Fits(site)&&EquipmentGuide.Inputs(c,site).Contains(c.Name)),"seed guide");
}
Console.WriteLine("PASS four toolbar groups, 25 size/type transitions, 191 process inputs, all meal stations and cartridge lists");
