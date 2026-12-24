using Keen.VRage.Core.Game.Systems;
using Keen.VRage.DCS.Scenes;
using Keen.VRage.Multiplayer.SecureIds;
using Keen.VRage.DCS.Components;
using SE2Core;
using System.Runtime.CompilerServices;

namespace HaxHarvest.Game;

internal enum ActionId { Harvest, Prep, Batch, Cancel, Eat, Tend, Propagate, Study, Reclaim, Mode, EatSuit, Stock }
internal sealed record CommandTicket(ActionId Action,long Revision,long At,int Slot=-1,int Choice=0,Experiment? Research=null);
internal sealed record SlotRow(string Text,bool Ready,bool CanTend);
internal sealed record View(string Text,long Revision=0,Site Site=0,SlotRow[]? Rows=null,bool Enabled=false,bool Cooking=false,int Bars=-1,Station? Machine=null,RecipeRow[]? Recipes=null,string[]? Seeds=null,bool CanChangeMode=false,bool Compact=false,int Target=-1,LabView? Lab=null,Difficulty Hunger=Difficulty.Standard,bool Creative=false,int[]? Targets=null);
internal sealed record RecipeRow(int Index,string Label,string Details,bool Cook,bool Available,int Count,int Suit,string Need="");
internal sealed record LightState((Species Crop,int Stage)[] Slots,int Bars=-1,LampSignal Signal=default);
internal sealed class Selection(EntityId id)
{
    internal Selection[] Members=[];
    internal readonly EntityId Id=id;
    internal CommandTicket? Pending;
    internal volatile View Snapshot=new("Reading block…");
    internal long Seen;
}
internal sealed class Channel(Session client,Session server)
{
    internal readonly Session Client=client,Server=server;
    internal Selection? Active;
    internal Selection? Suit;
    internal readonly ConditionalWeakTable<Entity,LightState> Lights=new();
    internal readonly FarmServer Farm=new();
    internal readonly Exploration Sensors=new();
    internal volatile bool Closed,LocalOnly;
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
        FoodTransfers.Define(f);
    });
    public static void Tick()
    {
        var client=Sessions.Client;
        var server=Sessions.Server;
        if(Current is {} old && (old.Client!=client||old.Server!=server||farming?.On!=true||!BlockSection.Available)){
            old.Closed=true;
            LogisticsOffers.Close();
            Current=null;
        }
        if(Current==null && client!=null && server!=null && farming?.On==true && BlockSection.Available)
        {
            LogisticsOffers.Open();
            Current=new Channel(client,server);
        }
    }
    static void Simulation(Scene __instance)
    {
        try{
            if(farming?.On==true && Current is {} c && !c.Closed && c.Server.Scene==__instance && __instance.IsCurrentThreadDCS() &&
               !c.Server.IsUnloading)c.Farm.Tick(c);
        }catch(Exception failure){Feature.HookFailed(typeof(Hooks),nameof(Simulation),failure);}
    }
}
