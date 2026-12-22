namespace HaxHarvest.Game;

internal static partial class Content
{
    internal static readonly Guid DeadPlantMatter=new("855719ab-5bab-56a1-816d-ae53a9c26ab6");
    internal static readonly Guid Pod=new("e4247cde-01de-58cb-917d-cdeaf6962031");
    internal static readonly Guid Processor=new("5cd43820-146f-550d-9658-3ff8f05fccf6");
    internal static readonly Guid Ice=new("6ae64849-8c10-4341-88da-dbe385cbb3bb");
    internal static readonly Guid Seed=new("93044a9e-8675-5424-99e5-3ce707d418f7");
    internal static readonly Guid Leaves=new("6b78763c-7b6d-5568-9ae7-edbbb388ff46");
    internal static readonly Guid Salad=new("6f64bae8-3159-54b2-be4f-b790c62bc055");
    internal static readonly Guid Rack=new("b0d359ad-6e94-51ca-a389-f1cae589575e");
    internal static readonly Guid Bed=new("60ca35f8-c1f4-5900-8bf7-0067226389e6");
    internal static readonly Guid Large=new("7f1cd00e-629c-5e3b-8377-4e9f45bc49f4");
    internal static readonly Guid KitchenId=new("71edf1d8-9416-58dc-bac6-c23c9d2c5cb1");
    internal static bool IsGrower(Guid id)=>Bins.ContainsKey(id);
    internal static Site SiteOf(Guid id)=>id==Pod?Site.Pod:id==Rack?Site.Rack:id==Culture||id==CulturePod?Site.Culture:Site.Bed;
    internal static bool IsPump(Guid id)=>id==Processor||id==Large;
    internal static int PumpUnits(Guid id)=>id==Large?4:1;
    internal static bool IsFarm(Guid id)=>IsGrower(id)||IsPump(id)||Stations.ContainsKey(id);
}
// Optional metadata only. No dependency on any particular logistics plugin.
// Use runtime-owned value types across assembly load contexts. No delegates,
// entity handles, inventory contents, or transfers cross this boundary.
internal static class LogisticsOffers
{
    static readonly Dictionary<string,object> active=new();
    static void Offer(Guid block,Guid inventory,IEnumerable<Guid> inputs,IEnumerable<Guid> outputs,
        string slot="",bool storage=false)
    {
        var key=$"SE2.Logistics.v1/{block:N}/{inventory:N}";
        object data=(inputs.Distinct().ToArray(),outputs.Distinct().ToArray(),slot,storage);
        active.Add(key,data);
        AppContext.SetData(key,data);
    }
    internal static void Close(){
        foreach(var (key,value) in active)
            if(ReferenceEquals(AppContext.GetData(key),value))AppContext.SetData(key,null);
        active.Clear();
    }
    internal static void Open(){
        if(active.Count!=0)return;
        foreach(var (id,bins) in Content.Bins){
            var varieties=Crops.All.Where(c=>c.Fits(Content.SiteOf(id))).ToArray();
            for(int i=0;i<bins.Feeds.Length;i++)
                Offer(id,bins.Feeds[i],varieties.Select(c=>c.Seed),[],i==0?"":"Seed"+(i+1));
            Offer(id,bins.Harvest,[],varieties.Select(c=>c.Produce).Append(Content.DeadPlantMatter),"Harvest");
        }
        foreach(var pump in new[]{Content.Large,Content.Processor})Offer(pump,Guid.Empty,[Content.Ice],[]);
        var items=Crops.All.ToDictionary(c=>c.Id,c=>c.Produce);
        items[Species.DeadMatter]=Content.DeadPlantMatter;
        items[Species.Ice]=Content.Ice;
        foreach(var d in Dish.Book.Where(d=>!d.Meal))items[d.Product]=d.Item;
        foreach(var (id,station) in Content.Stations){
            var recipes=Dish.Book.Where(d=>d.CanMake(station)).ToArray();
            var inputs=recipes.SelectMany(r=>r.Cost.Select(c=>items[c.Id])).ToHashSet();
            var outputs=recipes.Select(r=>r.Item).ToHashSet();
            if(recipes.Any(r=>r.IceGrams>0))inputs.Add(Content.Ice);
            // Compost produced by the player may leave a mixed inventory.
            if(!inputs.Contains(Content.DeadPlantMatter))outputs.Add(Content.DeadPlantMatter);
            if(station==Station.Genetics){
                inputs.UnionWith(Crops.All.Select(c=>c.Produce));
                inputs.UnionWith(Crops.All.Select(c=>c.Seed));
                inputs.Add(Content.EmptyCartridge);
                inputs.Add(items[Species.Nutrient]);
                outputs.UnionWith(Crops.All.Select(c=>c.Seed));
            }
            if(station==Station.Prep){
                inputs.UnionWith(Crops.All.Select(c=>c.Produce));
                outputs.UnionWith(Crops.All.Select(c=>c.Seed));
            }
            if(station==Station.Dispenser)inputs.UnionWith(Dish.Book.Where(d=>d.Meal).Select(d=>d.Item));
            if(station==Station.Locker){
                inputs.UnionWith(Crops.All.Select(c=>c.Produce));
                inputs.UnionWith(Dish.Book.Where(d=>d.Product!=Species.Nutrient).Select(d=>d.Item));
                outputs.UnionWith(inputs);
            }
            Offer(id,Guid.Empty,inputs,outputs,storage:station==Station.Locker);
        }
    }
}
