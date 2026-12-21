namespace HaxHarvest;

internal enum Species { Empty, Lettuce, Tomato, Wheat, DeadMatter }
internal enum Site { Pod=1,Rack=2,Bed=4 }
[Flags] internal enum Medium { Hydroponics=1, Soil=2 }
internal sealed record CropSpec(Species Id,string Name,string Family,Medium Media,int Minutes,int BaseGrams,int Yield,Guid Seed,Guid Produce)
{
    internal bool Fits(Site site)=>site switch {
        Site.Pod or Site.Rack => (Media & Medium.Hydroponics)!=0,
        Site.Bed => (Media & Medium.Soil)!=0,
        _ => false
    };
    internal int Cost(Site site)=>site==Site.Bed?BaseGrams:BaseGrams*3/4;
    internal int Seconds(Site site,double g){
        decimal rate=site==Site.Bed?(g is >=.7 and <=1.3?1.15m:.85m):g<=.1?1.2m:g<=.6?1m:.9m;
        return 60*(int)Math.Ceiling(Minutes/rate);
    }
}
internal static class Crops
{
    internal static readonly CropSpec[] All=[
        new(Species.Lettuce,"Drift lettuce","Leaf",Medium.Hydroponics,14,1000,6,
            new("93044a9e-8675-5424-99e5-3ce707d418f7"),new("6b78763c-7b6d-5568-9ae7-edbbb388ff46")),
        new(Species.Tomato,"Orbit tomato","Fruit",Medium.Hydroponics|Medium.Soil,28,2400,8,
            new("eea5ea53-7e56-5f09-a17c-f100d3ec7806"),new("79ca9354-6145-5640-b4e1-59b11ad9402e")),
        new(Species.Wheat,"Sun wheat","Grain",Medium.Soil,32,2400,8,
            new("3926634d-bab5-5b32-ab0d-5db2cc7bcfe2"),new("df82a43f-7e4e-53bb-9e1e-bca0c2369e24"))
    ];
    internal static readonly Dictionary<Species,CropSpec> ById=All.ToDictionary(x=>x.Id);
}
internal sealed class Slot(Site site)
{
    internal Species Current;
    internal Plot Growth=new();
    internal Tending Care=new();
    internal bool Supplied;
    internal string Status="Waiting for seeds";
    internal const int Grace=4*60*60;
    internal int Dry;
    internal bool Dead=>Dry>=Grace;
    internal bool CanHarvest=>Current!=Species.Empty&&(Growth.Ripe||Dead);
    internal int Output=>Dead?1:Crops.ById[Current].Yield+(Care.Complete?1:0);
    internal Species Product=>Dead?Species.DeadMatter:Current;
    internal void Recover(){if(!Dead)Dry=0;}
    internal void Outage(string reason,int elapsed=1){
        Growth.Blocked();
        if(Current==Species.Empty||Dead)return;
        Dry=Dry==0?1:Math.Min(Grace,Dry+elapsed);
        Status=Dead?"Dead plant matter":$"{reason} · {TimeSpan.FromSeconds(Grace-Dry):hh\\:mm\\:ss} until loss";
    }
    internal void Start(Species id){
        if(Current!=Species.Empty||!Crops.ById[id].Fits(site))throw new InvalidOperationException();
        Current=id;Dry=0;
        Growth=new Plot(Crops.ById[id].Cost(site));
        Growth.Sow();
        Care=new Tending();
        Supplied=true;
        Status="Checking supply";
    }
    internal bool Pick(Func<Species,int,bool> deliver){
        if(!CanHarvest)return false;
        if(!deliver(Product,Output)){Status=Dead?"Make space for dead plant matter · retrying":"Make space in Harvest and pick again";return false;}
        Growth.Reset();Care=new Tending();Dry=0;
        Supplied=false;
        Current=Species.Empty;
        Status="Next planting";
        return true;
    }
}
internal sealed partial class Planting(Site site)
{
    internal readonly Site Site=site;
    long sampledAt;
    internal int Sample(long second){
        int elapsed=(int)Math.Clamp(second-sampledAt,1,Slot.Grace);
        sampledAt=second;
        return elapsed;
    }
    internal readonly Slot[] Slots=Enumerable.Range(0,site==Site.Pod?1:4).Select(_=>new Slot(site)).ToArray();
    // Old trial saves may contain picker settings. Ignore those instructions
    // while keeping any outstanding physical harvest assignments.
    string Settings()=>string.Join(',',Slots.Select(_=>"0.0"));
    internal bool Restore(string text){
        var parts=text.Split(';');
        if(parts.Length>2)return false;
        var entries=parts[0].Split(',');
        if(entries.Length!=Slots.Length)return false;
        foreach(var entry in entries){
            var fields=entry.Split('.');
            if(fields.Length!=2||!int.TryParse(fields[0],out int mode)||mode is <0 or >3||
               !int.TryParse(fields[1],out int crop)||crop!=0&&!Crops.ById.ContainsKey((Species)crop))return false;
        }
        var check=new Planting(Site);
        if(!check.ReadBatches(parts.Length==2?parts[1]:""))return false;
        batches.Clear();batches.AddRange(check.batches);
        return true;
    }

    // One physical stack per plot. Inventory order, reserve quantity and
    // neighboring plots are irrelevant. A different cartridge starts fresh.
    internal void Allocate(ReadOnlySpan<Species> feeds){
        if(feeds.Length!=Slots.Length)throw new ArgumentException("Wrong seed feed count.");
        for(int i=0;i<Slots.Length;i++){
            var slot=Slots[i];
            var batch=batches.Find(x=>x.Index==i);
            if(batch!=null){
                slot.Status=$"Collect {batch.Count} {batch.Label} from Harvest";
                continue;
            }
            var seed=feeds[i];
            bool compatible=Crops.ById.TryGetValue(seed,out var spec)&&spec.Fits(Site);
            slot.Supplied=compatible&&slot.Current==seed;
            if(slot.CanHarvest||slot.Supplied)continue;
            if(!compatible){
                slot.Growth.Blocked();
                if(slot.Dry==0)slot.Status=slot.Current!=Species.Empty?$"Return cartridge to feed {i+1}":$"Load seed feed {i+1}";
                continue;
            }
            if(slot.Current!=Species.Empty)slot=Slots[i]=new Slot(Site);
            slot.Start(seed);
        }
    }
}
