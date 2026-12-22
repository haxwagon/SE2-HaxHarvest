namespace HaxHarvest;

internal enum Site { Pod=1,Rack=2,Bed=4,Culture=8 }
[Flags] internal enum Medium { Hydroponics=1, Soil=2, Culture=4 }
internal sealed record CropSpec(Species Id,string Name,string Family,Medium Media,int Minutes,int BaseGrams,int Yield,Guid Seed,Guid Produce,bool Orbit=false)
{
    internal bool Fits(Site site)=>site switch {
        Site.Pod or Site.Rack => (Media & Medium.Hydroponics)!=0,
        Site.Bed => (Media & Medium.Soil)!=0,
        Site.Culture => (Media & Medium.Culture)!=0,
        _ => false
    };
    internal int Cost(Site site)=>site is Site.Pod or Site.Rack?BaseGrams*3/4:BaseGrams;
    internal int Seconds(Site site,double g){
        decimal rate=site==Site.Culture?1m:site==Site.Bed?(g is >=.7 and <=1.3?1.15m:.85m):g<=.1?1.2m:g<=.6?1m:.9m;
        return 60*(int)Math.Ceiling(Minutes/rate);
    }
}
internal sealed partial class Slot(Site site)
{
    internal Species Current;
    internal Plot Growth=new();
    internal Tending Care=new();
    internal bool Supplied,Flowing;
    internal string Status="Waiting for seeds";
    internal const int Grace=4*60*60;
    internal int Dry;
    internal bool Dead=>Dry>=Tolerance;
    internal bool CanHarvest=>Current!=Species.Empty&&(Growth.Ripe||Dead);
    internal int Output=>Dead?1:Math.Max(1,Crops.ById[Current].Yield+(Care.Complete?1:0)+(Line.Has(Strain.Yield)?2:0)-(Line.Has(Strain.Nutrition)?1:0)-(Line.Has(Strain.Keeping)?1:0));
    internal Species Product=>Dead?Species.DeadMatter:Current;
    internal void Recover(){if(!Dead)Dry=0;}
    internal void Outage(string reason,int elapsed=1){
        Growth.Blocked();
        if(Current==Species.Empty||Dead)return;
        Dry=Dry==0?1:Math.Min(Tolerance,Dry+elapsed);
        Status=Dead?"Dead plant matter":$"{reason} · {TimeSpan.FromSeconds(Tolerance-Dry):hh\\:mm\\:ss} until loss";
    }
    internal void Start(Species id,Lineage line=default){
        if(Current!=Species.Empty||!Crops.ById[id].Fits(site))throw new InvalidOperationException();
        Current=id;Dry=0;Line=line;
        Growth=new Plot(IceCost(Crops.ById[id].Cost(site)));
        Grade=3;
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
internal sealed partial class Planting(Site site,int? feedCount=null)
{
    internal readonly Site Site=site;
    long sampledAt;
    internal int Sample(long second){
        int elapsed=(int)Math.Clamp(second-sampledAt,1,Slot.Grace);
        sampledAt=second;
        return elapsed;
    }
    internal readonly Slot[] Slots=Enumerable.Range(0,feedCount??(site==Site.Pod?1:4)).Select(_=>new Slot(site)).ToArray();
    // Old trial saves may contain picker settings. Ignore those instructions
    // while keeping any outstanding physical harvest assignments.
    string Settings()=>string.Join(',',Slots.Select(_=>"0.0"));
    internal bool Restore(string text){
        if(text.StartsWith("2|",StringComparison.Ordinal))return RestoreV2(text);
        var parts=text.Split(';');
        if(parts.Length>2)return false;
        var entries=parts[0].Split(',');
        if(entries.Length!=Slots.Length)return false;
        foreach(var entry in entries){
            var fields=entry.Split('.');
            if(fields.Length!=2||!int.TryParse(fields[0],out int mode)||mode is <0 or >3||
               !int.TryParse(fields[1],out int crop)||crop!=0&&!Crops.ById.ContainsKey((Species)crop))return false;
        }
        var check=new Planting(Site,Slots.Length);
        if(!check.ReadBatches(parts.Length==2?parts[1]:""))return false;
        batches.Clear();batches.AddRange(check.batches);
        return true;
    }

    // One physical stack per plot. Inventory order, reserve quantity and
    // neighboring plots are irrelevant. A different cartridge starts fresh.
    internal void Allocate(ReadOnlySpan<Species> feeds,Lineage[]? lines=null){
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
            var line=lines?[i]??default;
            slot.Supplied=compatible&&slot.Current==seed&&slot.Line==line;
            if(slot.CanHarvest||slot.Supplied)continue;
            if(!compatible){
                slot.Growth.Blocked();
                if(slot.Dry==0)slot.Status=slot.Current!=Species.Empty?$"Return cartridge to feed {i+1}":$"Load seed feed {i+1}";
                continue;
            }
            if(slot.Current!=Species.Empty)slot=Slots[i]=new Slot(Site){Origin=slot.Origin};
            slot.Start(seed,line);
        }
    }
}
