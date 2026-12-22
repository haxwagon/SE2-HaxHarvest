using HaxInventory.Core;
using HaxHarvest;
using HaxHarvest.Game;

static void Check(bool pass,string what){if(!pass)throw new Exception(what);}
static Store Bin(string id,string rules,params StackItem[] stacks)=>new(id,rules,1000,1000,stacks);
static StackItem Item(Guid id,string name,int units)=>new(id.ToString(),name,"Component",units,1);
static LogisticsPort Read(Guid id,Guid? inventory=null)=>LogisticsPort.Read(id,inventory??Guid.NewGuid(),inventory==null,out _)
    ??throw new Exception("Missing offer "+id);
static Move[] Plan(params Store[] bins)=>Sorter.Plan(bins,(_,_,_)=>true).ToArray();
static LogisticsPort StationPort(Station type)=>Read(Content.Stations.First(p=>p.Value==type).Key);

LogisticsOffers.Open();
var rack=Content.Bins[Content.Rack];
var tomato=Crops.ById[Species.Tomato];
var wheat=Crops.ById[Species.Wheat];
var seed=Item(tomato.Seed,"Orbit tomato cartridge",5);
var slot=Read(Content.Rack,rack.Feeds[1]) with {SingleStack=true};
var tags=BlockRules.Read("Rack [#2 Orbit tomato cartridge=1M]",2,5);
Check(Plan(Bin("cargo","",seed),slot.Bind(Bin("feed",tags))).Single().Quantity==1,"seed minimum");
Check(!slot.Accepts(wheat.Seed.ToString()) && !slot.Supplies(tomato.Seed.ToString()),"variety and direction");
var grain=Item(wheat.Produce,"Sun wheat",8);
var flour=Item(Dish.Book.Single(d=>d.Product==Species.Flour).Item,"Flour",3);
var picked=Read(Content.Bed,Content.Bins[Content.Bed].Harvest).Bind(Bin("picked","",grain));
var mill=StationPort(Station.Mill).Bind(Bin("mill","[Sun wheat=4M] [Flour=0L]",flour));
var locker=StationPort(Station.Locker).Bind(Bin("cold","[Collect]"));
var moves=Plan(picked,mill,locker);
Check(moves.Any(m=>m.From=="picked" && m.To=="mill" && m.Quantity==4),"feed mill first");
Check(moves.Any(m=>m.From=="picked" && m.To=="cold" && m.Quantity==4),"store remaining wheat");
Check(moves.Any(m=>m.From=="mill" && m.To=="cold" && m.Quantity==3),"export flour");
var salad=Item(Content.Salad,"Salad",7);
var stocked=StationPort(Station.Locker).Bind(Bin("cold","[Collect]",salad));
var dispenser=StationPort(Station.Dispenser).Bind(Bin("serve","[Salad=2M]"));
Check(Plan(stocked,dispenser).Single().Quantity==2,"cold storage supplies dispenser");
Check(Read(Content.Large).Accepts(Content.Ice.ToString()) && !Read(Content.Large).Accepts(grain.ItemId),"ice only");
LogisticsOffers.Close();
Check(LogisticsPort.Read(Content.Rack,rack.Feeds[1],false,out _)==null,"session cleanup");
Console.WriteLine("PASS separate logistics consumer and provider, named slot, mill, cold storage, dispenser, ice and session cleanup");
