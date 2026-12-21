using Keen.VRage.Core.Game.Systems;
using Keen.VRage.DCS.Scenes;
using Keen.VRage.Multiplayer.SecureIds;
using Keen.VRage.DCS.Components;
using SE2Core;
using System.Runtime.CompilerServices;

namespace HaxHarvest.Game;

internal static class Content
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
    internal static readonly Dictionary<Guid,(Guid[] Feeds,Guid Harvest)> Bins=new(){
        [Pod]=([new("8ef9ee18-cddf-5d5c-8d02-c2278da81a9a")],new("8a593521-a241-5aac-b260-c40d8004bdb4")),
        [Rack]=([new("89484f23-be65-5214-92da-d507910e4aff"),new("c9c2d5a0-68e7-5deb-9d56-9e6bea481cfc"),new("32960fbf-ca4e-5216-b594-094338ae05d2"),new("1b341a51-5f2b-566e-8bc9-09a51c331bf9")],new("6ae4f37a-f06b-52d7-a9a2-67114bee682a")),
        [Bed]=([new("2ac31cf1-1d1d-5d54-8522-c2be9047cc6f"),new("faece8b4-6c9c-5100-984b-1b27aa05dab2"),new("afe90369-c160-5090-903b-bb83d9aaaddd"),new("358e9e5b-31a1-5762-828a-cb44150a0f84")],new("790a54a7-96cc-5f45-940d-51252060682b"))
    };
    internal static bool IsGrower(Guid id)=>id==Pod||id==Rack||id==Bed;
    internal static Site SiteOf(Guid id)=>id==Pod?Site.Pod:id==Rack?Site.Rack:Site.Bed;
    internal static bool IsPump(Guid id)=>id==Processor||id==Large;
    internal static int PumpUnits(Guid id)=>id==Large?4:1;
    internal static bool IsFarm(Guid id)=>IsGrower(id)||IsPump(id)||id==KitchenId;
}
internal enum ActionId { Harvest, Prep, Batch, Cancel, Eat, Tend }
internal sealed record CommandTicket(ActionId Action,long Revision,long At,int Slot=-1);
internal sealed record SlotRow(string Text,bool Ready,bool CanTend);
internal sealed record View(string Text,long Revision=0,Site Site=0,SlotRow[]? Rows=null,bool Enabled=false,int[]? Servings=null,bool Cooking=false,int Bars=-1);
internal sealed record LightState((Species Crop,int Stage)[] Slots,int Bars=-1);
internal sealed class Selection(EntityId id)
{
    internal readonly EntityId Id=id;
    internal CommandTicket? Pending;
    internal volatile View Snapshot=new("Reading block…");
    internal long Seen;
}
internal sealed class Channel(Session client,Session server)
{
    internal readonly Session Client=client,Server=server;
    internal Selection? Active;
    internal readonly ConditionalWeakTable<Entity,LightState> Lights=new();
    internal readonly FarmServer Farm=new();
    internal volatile bool Closed;
}
[FeatureDeclarations]
internal static class Hooks
{
    static Feature farming=null!;
    internal static volatile Channel? Current;
    public static void Declare()=>farming=Feature.Define("HaxHarvest simulation",f=>{
        f.Postfix(typeof(Scene),"Tick",typeof(Hooks),nameof(Simulation),args:[typeof(bool)]);
        FarmProfiles.Define(f);
        HarvestBins.Define(f);
    });
    public static void Tick()
    {
        var client=Sessions.Client;
        var server=Sessions.Server;
        if(Current is {} old && (old.Client!=client||old.Server!=server||farming?.On!=true||!BlockSection.Available)){
            old.Closed=true;
            Current=null;
        }
        if(Current==null && client!=null && server!=null && farming?.On==true && BlockSection.Available)
            Current=new Channel(client,server);
    }
    static void Simulation(Scene __instance)
    {
        try{
            if(farming?.On==true && Current is {} c && !c.Closed && c.Server.Scene==__instance && __instance.IsCurrentThreadDCS() &&
               !c.Server.IsUnloading)c.Farm.Tick(c);
        }catch(Exception failure){Feature.HookFailed(typeof(Hooks),nameof(Simulation),failure);}
    }
}
