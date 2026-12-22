using Keen.Game2.Simulation.WorldObjects.CubeBlocks;
using Keen.VRage.DCS.Accessors;
using Keen.Game2.Simulation.WorldObjects.Items;
using Keen.VRage.Core.Game.Components;
using Keen.VRage.DCS.Components;
using Keen.VRage.DCS.Scenes;
using Keen.VRage.Library.Mathematics;
using SE2Core;

namespace HaxHarvest.Game;

// A conveyor may merge identical native definitions. Keep the breakdown
// first-in, first-out and transfer it only after a successful native move.
internal static class FoodTransfers
{
    internal static void Define(Feature feature){
        var t=typeof(InventoryComponent);
        feature.Prefix(t,nameof(InventoryComponent.TransferByIdx),typeof(FoodTransfers),nameof(FromStack));
        feature.Prefix(t,nameof(InventoryComponent.TransferByDef),typeof(FoodTransfers),nameof(FromDefinition));
        feature.Postfix(t,nameof(InventoryComponent.TransferByIdx),typeof(FoodTransfers),nameof(Complete));
        feature.Postfix(t,nameof(InventoryComponent.TransferByDef),typeof(FoodTransfers),nameof(Complete));
    }
    sealed record Move(InventoryComponent From,InventoryComponent To,Guid Key,int Offset,int? Target);
    static Move? Before(InventoryComponent from,InventoryComponent to,ItemDefinition item,int index,int? target){
        if(!FarmServer.Shelf.ContainsKey(item.Guid)||Hooks.Current is not {Closed:false} link||
            from.Entity.Scene!=link.Server.Scene||to.Entity.Scene!=link.Server.Scene||link.Server.IsUnloading||
            !link.Server.Scene.IsCurrentThreadDCS()||!FarmServer.Solo(link.Server))return null;
        link.Farm.SyncFood(from,item);
        link.Farm.SyncFood(to,item);
        bool byDefinition=index<0;
        int offset=0;
        foreach(var stack in from.Items){
            if(index--==0)break;
            if(stack.Definition==item)offset+=(int)stack.Amount;
        }
        return new(from,to,item.Guid,byDefinition?-offset-1:offset,target);
    }
    static void FromStack(InventoryComponent __instance,InventoryComponent to,int itemIdx,int? itemIdxTarget,out Move? __state){
        __state=null;
        try{
            if((uint)itemIdx<__instance.Items.Length)
                __state=Before(__instance,to,__instance.Items[itemIdx].Definition,itemIdx,itemIdxTarget);
        }catch(Exception ex){Feature.HookFailed(typeof(FoodTransfers),nameof(FromStack),ex);}
    }
    static void FromDefinition(InventoryComponent __instance,InventoryComponent to,ItemDefinition itemDef,int? itemIdxTarget,out Move? __state){
        __state=null;
        try{__state=Before(__instance,to,itemDef,-1,itemIdxTarget);}
        catch(Exception ex){Feature.HookFailed(typeof(FoodTransfers),nameof(FromDefinition),ex);}
    }
    static void Complete(Move? __state,FixedPoint __result){
        try{
            if(__state is not {} move||__result<1)return;
            var (a,b,key,offset,target)=move;
            int units=(int)__result;
            if(offset<0)offset=Math.Max(0,-offset-1-units);
            // After native insertion the matching target includes the moved amount.
            int destination=0;
            for(int i=0;i<b.Items.Length;i++){
                var stack=b.Items[i];
                if(stack.Definition.Guid!=key)continue;
                destination+=(int)stack.Amount;
                if(target==null||i>=target)break;
            }
            destination=Math.Max(0,destination-units);
            FarmProfiles.Food(a.Entity).Transfer(a.Definition.Guid,key,units,FarmProfiles.Food(b.Entity),b.Definition.Guid,offset,destination);
            FarmProfiles.Flush(a.Entity);FarmProfiles.Flush(b.Entity);
        }catch(Exception ex){Feature.HookFailed(typeof(FoodTransfers),nameof(Complete),ex);}
    }
}

internal sealed partial class FarmServer
{
    // Minutes of shelf life. Cartridges and recycled nutrients keep indefinitely.
    internal static readonly Dictionary<Guid,int> Shelf=Crops.All.Select(c=>(c.Produce,90))
        .Concat(Crops.All.Select(c=>(c.Seed,-1)))
        .Concat(Dish.Book.Select(d=>(d.Item,d.Product==Species.Nutrient?-1:d.Meal?d.Recipe.ShelfMinutes:d.Machine==Station.Dryer?480:120)))
        .ToDictionary(pair=>pair.Item1,pair=>pair.Item2);
    readonly Dictionary<CubeBlockComponent,int> cooling=new();

    internal Pantry SyncFood(InventoryComponent inv,ItemDefinition def){
        var p=FarmProfiles.Food(inv.Entity);
        var bin=inv.Definition.Guid;
        if(!Shelf.TryGetValue(def.Guid,out int lifetime))return p;
        var machine=inv.Entity.TryGet<CubeBlockComponent>();
        bool cold=machine!=null&&cooling.GetValueOrDefault(machine)>0;
        p.Age(bin,hunger.Elapsed,cold);
        int count=(int)Math.Min(10000000,Count(inv,def));
        p.Sync(bin,def.Guid,count,new Lot(bin,def.Guid,count,new Quality(3,1),0,hunger.Elapsed,lifetime<0?-1:lifetime*240));
        return p;
    }
    IEnumerable<Lot> Lots(InventoryComponent bag,ItemDefinition item)=>
        SyncFood(bag,item).Find(bag.Definition.Guid,item.Guid);
    int Fresh(InventoryComponent bag,ItemDefinition item){
        if(!Shelf.ContainsKey(item.Guid))return (int)Math.Min(10000000,Count(bag,item));
        return Lots(bag,item).Where(l=>!l.Spoiled).Sum(l=>l.Units);
    }
    void Record(InventoryComponent bag,Guid key,int n,Quality q,int credits=0,Guid origin=default,Lineage seed=default){
        int life=Shelf[key];
        int ticks=life<0?-1:(int)(life*240*(origin!=Guid.Empty?hunger.Effect.Speed(Benefit.Preserver)*(seed.Has(Strain.Keeping)?1.5m:1m):1));
        FarmProfiles.Food(bag.Entity).Add(new Lot(bag.Definition.Guid,key,n,q,credits,hunger.Elapsed,ticks,origin,seed));
        FarmProfiles.Flush(bag.Entity);
    }
    internal static void Forget(InventoryComponent bag,ItemDefinition item,int count,bool spoiled=false){
        FarmProfiles.Food(bag.Entity).Remove(bag.Definition.Guid,item.Guid,count,spoiled,!spoiled);
        FarmProfiles.Flush(bag.Entity);
    }
    void Picked(CubeBlockComponent b,InventoryComponent output,int index,Slot slot,Items d){
        var crop=Crops.ById[slot.Current];
        var next=slot.Supplied?slot.Line.Advance(hunger.Effect.Bonus(Benefit.Botanist)):slot.Line;
        int grade=slot.Supplied&&slot.Line.Trials==2&&next.Credit>=350?Math.Min(5,slot.Grade+1):slot.Grade;
        Record(output,crop.Produce,slot.Output,new Quality(grade,1),origin:slot.Origin,seed:next);
        if(slot.Line.Trait==Strain.Stock||!slot.Supplied)return;
        Guid bin=Content.Bins[b.Definition.Guid].Feeds[index];
        FarmProfiles.Food(b.Entity).ProgressTrial(bin,crop.Seed,slot.Line,next);
        FarmProfiles.Flush(b.Entity);
    }
    string? Compost(InventoryComponent bag,ItemDefinition waste){
        foreach(var stack in bag.Items){
            var def=stack.Definition;
            if(!Shelf.ContainsKey(def.Guid))continue;
            var spoiled=Lots(bag,def).FirstOrDefault(l=>l.Spoiled);
            if(spoiled==null)continue;
            int amount=spoiled.Units;
            if(!Take(bag,def,amount))return "Could not retrieve expired food.";
            if(!Give(bag,waste,amount)){
                if(!Give(bag,def,amount))throw new InvalidOperationException("Could not return expired food");
                return "Move expired food to a Kitchen to reclaim it.";
            }
            Forget(bag,def,amount,true);
            return $"Reclaimed {amount} units of dead plant matter.";
        }
        return null;
    }
}
