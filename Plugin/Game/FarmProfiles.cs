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

namespace HaxHarvest.Game;

internal static class FarmProfiles
{
    static readonly Guid[] Growers=[
        new("04947069-4b01-53fe-b9ea-1467aee4526b"),new("4cd8bf4a-b4e6-5207-83ed-f1b3e82e5528"),
        new("a0de1af4-8034-5317-9ad7-26e03ea0994b")];
    // Load can precede the first session poll, so register saved processors
    // from their server compositions as well as newly placed blocks.
    static readonly Guid[] Processors=[
        new("f45c2b86-04b1-5bf3-8888-f96c43dd00e1"),new("5acf413a-f11c-5542-b26c-3131fa70f5f4")];
    const string Marker="|HaxHarvest1=";
    sealed record Saved(string Payload);
    static readonly ConditionalWeakTable<Entity,Saved> profiles=new();
    static readonly ConditionalWeakTable<Scene,ConcurrentQueue<Entity>> pending=new();
    internal static Entity? Take(Scene scene)=>pending.TryGetValue(scene,out var q) && q.TryDequeue(out var e)?e:null;
    static bool Matches(EntityObjectBuilder ob)=>Growers.Contains(ob.Definition.Guid);
    static bool Complete(EntityObjectBuilder ob){
        foreach(var part in ob.ObjectBuilders.AsSpan())if(part is CubeBlockObjectBuilder block)return block.BuildProgress>=1;
        return false;
    }
    internal static void Define(Feature feature){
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
        if((Content.IsGrower(__instance.Definition.Guid)||Content.IsPump(__instance.Definition.Guid))&&__instance.Entity.Scene==Sessions.Server?.Scene)
            pending.GetOrCreateValue(__instance.Entity.Scene).Enqueue(__instance.Entity);
    }
    internal static void Write(Entity entity,Planting planting){
        string payload=planting.Encode();
        if(!profiles.TryGetValue(entity,out var prev)||prev.Payload!=payload)
            profiles.AddOrUpdate(entity,new Saved(payload));
    }
    internal static Planting Read(Entity entity,Site site){
        var planting=new Planting(site);
        if(profiles.TryGetValue(entity,out var s))planting.Restore(s.Payload);
        return planting;
    }
    // Batch counts only block planting while the physical goods still exist.
    // Loading a profile can never issue items or trigger a pending action.
    static void Save(Entity entity,EntityObjectBuilder eob){
        try{
            if(!profiles.TryGetValue(entity,out var saved)||!Matches(eob))return;
            var name=eob.DebugName??"";
            int split=name.LastIndexOf(Marker,StringComparison.Ordinal);
            if(split>=0)name=name[..split];
            eob.DebugName=Complete(eob)?name+Marker+saved.Payload:name;
        }catch(Exception ex){Feature.HookFailed(typeof(FarmProfiles),nameof(Save),ex);}
    }
    static void Load(EntityObjectBuilder builder,Entity __result){
        try{
            if(Processors.Contains(builder.Definition.Guid)){
                pending.GetOrCreateValue(__result.Scene).Enqueue(__result);
                return;
            }
            if(!Matches(builder)||!Complete(builder))return;
            string name=builder.DebugName??"";
            int split=name.LastIndexOf(Marker,StringComparison.Ordinal);
            if(split>=0&&name.Length-split-Marker.Length<=64)
                profiles.AddOrUpdate(__result,new Saved(name[(split+Marker.Length)..]));
            pending.GetOrCreateValue(__result.Scene).Enqueue(__result);
        }catch(Exception ex){Feature.HookFailed(typeof(FarmProfiles),nameof(Load),ex);}
    }
}
