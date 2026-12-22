using Keen.VRage.Core.Game.Systems;
using System.Runtime.CompilerServices;
using Keen.Game2.Simulation.WorldObjects.CubeBlocks;
using Keen.VRage.Core.Game.Components;
using Keen.VRage.Core.Game.Utils;
using Keen.VRage.DCS.Components;
using Keen.VRage.DCS.ObjectBuilders;
using Keen.VRage.Library.Extensions;
using SE2Core;
using Keen.VRage.DCS.Scenes;
using System.Collections.Concurrent;
using System.Text.Json;
using Keen.Game2.Game.SessionComponents;

namespace HaxHarvest.Game;

internal static class FarmProfiles
{
    // The same serializer is used by blueprints, editor previews and saves.
    // Only the world bundle carries gameplay state.
    abstract class Context(Session session):GameEntitySerializer(session)
    {
        internal static bool World=>CurrentSerialization?.ShouldSerializeCondition?.Target is WorldSessionComponent;
    }
    static readonly ConditionalWeakTable<string,object> fromWorld=new();
    const string Marker="|HaxHarvest2=",Previous="|HaxHarvest1=";
    const int MaxPayload=262144;
    internal sealed record Saved(string? Plant=null,WorkState? Work=null,CookState? Cook=null,Lot[]? Food=null,int Cold=0,int FoodVersion=0,LabState? Lab=null,Species[]? Archive=null);
    sealed class Cache
    {
        internal Saved State=new();
        internal Pantry? Pantry;
    }
    static readonly ConditionalWeakTable<Entity,Cache> profiles=new();
    sealed record LoadClock(long Seconds);
    static readonly ConditionalWeakTable<Scene,LoadClock> loadTimes=new();
    static long? LegacyClock(Entity entity,Saved state)=>state.FoodVersion==0&&
        loadTimes.TryGetValue(entity.Scene,out var time)?time.Seconds:null;
    static readonly ConditionalWeakTable<Scene,ConcurrentQueue<Entity>> pending=new();
    internal static Entity? Take(Scene scene)=>pending.TryGetValue(scene,out var q) && q.TryDequeue(out var e)?e:null;
    static bool Matches(EntityObjectBuilder ob)=>Content.Compositions.Contains(ob.Definition.Guid);
    static bool Complete(EntityObjectBuilder ob){
        foreach(var part in ob.ObjectBuilders.AsSpan())if(part is CubeBlockObjectBuilder block)return block.BuildProgress>=1;
        return false;
    }
    internal static void Define(Feature feature){
        feature.Postfix(typeof(WorldSessionComponentObjectBuilder),"RunDataMigrations",typeof(FarmProfiles),nameof(Loading));
        feature.Postfix(typeof(GameEntitySerializer),"SerializeComponents",typeof(FarmProfiles),nameof(Save));
        feature.Postfix(typeof(GameEntitySerializer),"BuildWithEntity",typeof(FarmProfiles),nameof(Load));
        feature.Postfix(typeof(CubeBlockComponent),"OnAddedToScene",typeof(FarmProfiles),nameof(Added),args:Type.EmptyTypes);
    }
    static void Added(CubeBlockComponent __instance)
    {
        try { AddedCore(__instance); }
        catch (Exception failure) { SE2Core.Feature.HookFailed(typeof(FarmProfiles), nameof(Added), failure); }
    }

    static void AddedCore(CubeBlockComponent __instance){
        if(Content.IsFarm(__instance.Definition.Guid)&&__instance.Entity.Scene==Sessions.Server?.Scene)
            pending.GetOrCreateValue(__instance.Entity.Scene).Enqueue(__instance.Entity);
    }
    internal static Saved State(Entity entity)=>profiles.GetOrCreateValue(entity).State;
    internal static Pantry Food(Entity entity){
        var cache=profiles.GetOrCreateValue(entity);
        if(cache.Pantry==null){
            cache.Pantry=new();
            if(cache.State.Food is {} lots)cache.Pantry.Restore(lots,LegacyClock(entity,cache.State),cache.State.Cold>0);
        }
        return cache.Pantry;
    }
    // Publish immutable snapshots from the simulation thread. Serialization
    // never enumerates a live inventory, crop, cook or in-flight command.
    internal static void Flush(Entity entity){
        var cache=profiles.GetOrCreateValue(entity);
        if(cache.Pantry is {} pantry)cache.State=cache.State with {Food=pantry.Capture(),FoodVersion=1};
    }
    internal static void Write(Entity entity,Planting planting){
        var cache=profiles.GetOrCreateValue(entity);
        cache.State=cache.State with{Plant=planting.Encode()};
    }
    internal static void StationState(Entity entity,Kitchen job,int cold){
        var cache=profiles.GetOrCreateValue(entity);
        cache.State=cache.State with{Work=job.Capture(),Cold=cold};
    }
    internal static void Lab(Entity entity,LabState lab){
        var cache=profiles.GetOrCreateValue(entity);
        cache.State=cache.State with{Lab=lab};
    }
    internal static void Player(Entity entity,CookState player,Species[]? archive=null){
        var cache=profiles.GetOrCreateValue(entity);
        cache.State=cache.State with{Cook=player,Archive=archive??cache.State.Archive};
    }
    internal static Planting Read(Entity entity,Site site,int count){
        var planting=new Planting(site,count);
        if(State(entity).Plant is {} text)planting.Restore(text);
        return planting;
    }
    static void Loading(WorldSessionComponentObjectBuilder __instance){
        try{
            // SE2 copies world bundles before spawning and on pruning retries.
            // Its StringCloner preserves reference identity, including on nested
            // children. Give every marked name a unique, non-interned identity.
            var stack=new Stack<EntityObjectBuilder>();
            var seen=new HashSet<EntityObjectBuilder>(ReferenceEqualityComparer.Instance);
            foreach(var bundle in __instance.EntityBundles)foreach(var root in bundle.Builders)if(root!=null)stack.Push(root);
            while(stack.TryPop(out var ob)){
                if(!seen.Add(ob))continue;
                if(ob.DebugName?.Contains("|HaxHarvest",StringComparison.Ordinal)==true){
                    ob.DebugName=new string(ob.DebugName.AsSpan());
                    fromWorld.GetOrCreateValue(ob.DebugName);
                }
                foreach(var part in ob.ObjectBuilders.AsSpan()){
                    if(part is not HierarchyComponentObjectBuilder tree)continue;
                    foreach(var child in tree.Children.AsSpan())if(child!=null)stack.Push(child);
                }
            }
        }catch(Exception ex){Feature.HookFailed(typeof(FarmProfiles),nameof(Loading),ex);}
    }
    static void Save(Entity entity,EntityObjectBuilder eob){
        try{
            string name=eob.DebugName??"";
            if(!profiles.TryGetValue(entity,out var cache)&&!name.Contains("|HaxHarvest",StringComparison.Ordinal))return;
            int split=name.LastIndexOf(Marker,StringComparison.Ordinal);
            if(split>=0)name=name[..split];
            if(Matches(eob)){
                split=name.LastIndexOf(Previous,StringComparison.Ordinal);
                if(split>=0)name=name[..split];
                if(!Complete(eob)){eob.DebugName=name;return;}
            }
            eob.DebugName=name;
            if(cache==null||!Context.World)return;
            var state=cache.State;
            if(state is {Plant:null,Work:null,Cook:null,Lab:null,Archive:null}&&state.Food is null or {Length:0}){eob.DebugName=name;return;}
            // Even untouched cargo must retain this world's migration time on
            // a second save. Serialize a converted copy, leaving live lots alone.
            if(state.Food is {Length:>0 and <=1024} lots&&LegacyClock(entity,state) is {} cutoff&&
               lots.All(l=>l is {Valid:true})){
                bool chilled=state.Cold>0;
                state=state with{Food=lots.Select(l=>l.Upgrade(cutoff,chilled)).ToArray(),FoodVersion=1};
            }
            var payload=JsonSerializer.SerializeToUtf8Bytes(state);
            if(payload.Length>MaxPayload*3/4&&state.Food!=null){
                Log.Write("Food metadata exceeded save budget. Preserving all crop, player and station data.");
                payload=JsonSerializer.SerializeToUtf8Bytes(state with{Food=null});
            }
            if(payload.Length<=MaxPayload*3/4)eob.DebugName=name+Marker+Convert.ToBase64String(payload);
            else {eob.DebugName=name;Log.Write("Harvest snapshot too large. Native inventory retained.");}
        }catch(Exception ex){Feature.HookFailed(typeof(FarmProfiles),nameof(Save),ex);}
    }
    static void Load(EntityObjectBuilder builder,Entity __result){
        try{
            bool farm=Matches(builder);
            if(farm)pending.GetOrCreateValue(__result.Scene).Enqueue(__result);
            string name=builder.DebugName??"";
            if(name.Length==0||farm&&!Complete(builder)||!fromWorld.TryGetValue(name,out _))return;
            int split=name.LastIndexOf(Marker,StringComparison.Ordinal);
            if(split>=0&&name.Length-split-Marker.Length<=MaxPayload){
                var bytes=Convert.FromBase64String(name[(split+Marker.Length)..]);
                if(JsonSerializer.Deserialize<Saved>(bytes) is {} state){
                    profiles.GetOrCreateValue(__result).State=state;
                    if(state.Cook is {Clock:>=0 and <=100000000000} cook)
                        loadTimes.AddOrUpdate(__result.Scene,new(cook.Clock));
                }
            }else if(farm){
                split=name.LastIndexOf(Previous,StringComparison.Ordinal);
                if(split>=0&&name.Length-split-Previous.Length<=64)
                    profiles.GetOrCreateValue(__result).State=new(Plant:name[(split+Previous.Length)..]);
            }
        }catch(Exception ex) when(ex is JsonException or FormatException){
            Log.Write("Invalid HaxHarvest profile ignored.");
        }catch(Exception ex){Feature.HookFailed(typeof(FarmProfiles),nameof(Load),ex);}
    }
}
