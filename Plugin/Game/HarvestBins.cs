using System.Runtime.CompilerServices;
using Keen.Game2.Simulation.WorldObjects.Items;
using Keen.VRage.DCS.Scenes;
using Keen.VRage.Library.Mathematics;
using SE2Core;

namespace HaxHarvest.Game;

// Only observe inventory instances registered by the owned single-player farm.
// Native inventory is authoritative. A failed or same-bin transfer releases nothing.
internal sealed class HarvestBins(Planting bed,Dictionary<Species,ItemDefinition> items)
{
    static readonly ConditionalWeakTable<InventoryComponent,HarvestBins> Outputs=new();

    internal static void Define(Feature feature){
        feature.Postfix(typeof(InventoryComponent),nameof(InventoryComponent.TransferByIdx),typeof(HarvestBins),nameof(Transferred));
        feature.Postfix(typeof(InventoryComponent),nameof(InventoryComponent.RemoveItemByIndex),typeof(HarvestBins),nameof(Removed));
    }

    internal static bool Append(InventoryComponent output,ItemDefinition item,int amount){
        // Supplying the index immediately after the last stack prevents SE2
        // from merging this plot's crop with a neighbor's identical produce.
        return output.AddItemByDef(item,output.Items.Length,(FixedPoint)amount,allowPartial:false)==amount;
    }

    internal static void Sync(InventoryComponent output,Planting plot,Dictionary<Species,ItemDefinition> definitions){
        if(!Outputs.TryGetValue(output,out var bins)){
            bins=new(plot,definitions);
            Outputs.Add(output,bins);
        }
        bins.Update(output,-1);
    }
    void Update(InventoryComponent output,int index){
        if(!bed.HasBatches)return;
        if(bed.Reconcile(item=>(int)(decimal)output.CountItem(items[item]),index))
            FarmProfiles.Write(output.Entity,bed);
    }
    static void Observe(InventoryComponent output,int index,bool internalMove=false,int? target=null,int units=0){
        if(!Outputs.TryGetValue(output,out var bins)||Hooks.Current is not {Closed:false} link||
            output.Entity.Scene!=link.Server.Scene||!link.Server.Scene.IsCurrentThreadDCS()||link.Server.IsUnloading)return;
        if(internalMove&&bins.Plots.MoveStack(index,target,units))FarmProfiles.Write(output.Entity,bins.Plots);
        bins.Update(output,internalMove?-1:index);
    }
    Planting Plots=>bed;
    static void Transferred(InventoryComponent __instance,InventoryComponent to,int itemIdx,int? itemIdxTarget,FixedPoint __result){
        try{if(__result>0)Observe(__instance,itemIdx,__instance==to,itemIdxTarget,(int)__result);}
        catch(Exception e){Feature.HookFailed(typeof(HarvestBins),nameof(Transferred),e);}
    }
    static void Removed(InventoryComponent __instance,int itemIndex){
        try{Observe(__instance,itemIndex);}
        catch(Exception e){Feature.HookFailed(typeof(HarvestBins),nameof(Removed),e);}
    }
}
