using System.Reflection;
using Keen.Game2.Simulation.WorldObjects.Characters;
using Keen.Game2.Client.GameSystems.GPS;
using Keen.Game2.Client.GameSystems.PlayerControl;
using Keen.Game2.Client.WorldObjects.Tools.Voxels;
using Keen.Game2.Simulation.GameSystems.Antennas;
using Keen.Game2.Simulation.WorldObjects.Tools;
using Keen.Game2.Simulation.WorldObjects.Tools.Voxels;
using Keen.VRage.Core.Game.Components;
using Keen.VRage.DCS.Accessors;
using Keen.VRage.DCS.Components;
using Keen.VRage.DCS.Scenes;
using Keen.VRage.Library.Mathematics;
using Keen.VRage.Multiplayer.Replications.InProcess;
using Keen.VRage.Voxels.Components;
using SE2Core;

namespace HaxHarvest.Game;

// Only an immutable message crosses scenes. Never edit a shared definition,
// a transmitter, a grid detector or the server-side saved detector radius.
[FeatureDeclarations]
internal sealed class Exploration
{
    sealed record Reading(Entity? Drill,float Scale,float Survey);
    static FieldInfo? radius,markers,controller;
    static MethodBase? refresh;
    volatile Reading request=new(null,1,0);
    OreDetectorComponent? changed;
    float original,applied;
    internal volatile string Signal="";
    long next;
    public static void Declare()=>Feature.Define("HaxHarvest personal exploration",f=>{
        var t=typeof(Exploration);
        radius=f.NeedField(typeof(OreDetectorComponent),"_range");
        refresh=f.NeedMethod(typeof(OreDetectorComponent),"OnRangeChanged",args:[typeof(float)]);
        markers=f.NeedField(typeof(GPSMarkerRenderSessionComponent),"_antennas");
        controller=f.NeedField(typeof(GPSMarkerRenderSessionComponent),"_playerControllerComponent");
        f.Postfix(typeof(Scene),"Tick",t,nameof(Apply),args:[typeof(bool)]);
        f.Postfix(typeof(GPSMarkerRenderSessionComponent),"DrawHUDMarkers",t,nameof(Survey));
    });
    internal void Publish(Channel link){
        var farm=link.Farm;
        Entity? peer=null;
        if(farm.Player is {} player&&farm.Diet.Active==Benefit.Prospector&&
            player.TryGet<ToolsComponent>()?.CurrentTool is {} tool&&tool.TryGet<DrillToolComponent>()!=null){
            try{
                peer=link.Server.SessionComponents.Components.OfType<IInProcessReplicationPairingProvider>().FirstOrDefault()?.GetPairedObject(tool);
            }catch(NoMatchingLocalPairingException){}
        }
        request=new(peer,(float)farm.Diet.Effect.Speed(Benefit.Prospector),
            farm.Player==null?0:(float)farm.Diet.Effect.Bonus(Benefit.Surveyor));
    }
    static void Apply(Scene __instance){
        try{
            if(Hooks.Current is not {Closed:false} link||link.Client.Scene!=__instance||link.Client.IsUnloading||
                !__instance.IsCurrentThreadDCS())return;
            link.Sensors.Update(__instance);
        }catch(Exception e){Feature.HookFailed(typeof(Exploration),nameof(Apply),e);}
    }
    void Set(OreDetectorComponent detector,float value){
        radius!.SetValue(detector,value);
        refresh!.Invoke(detector,[value]);
    }
    void Update(Scene scene){
        var r=request;
        if(changed==null&&r.Drill==null)return;
        var detector=r.Drill is {} tool&&tool.Scene==scene&&scene.IsEntityAlive(tool.DEntity)&&
            tool.TryGet<OreDetectorToolClientComponent>()!=null?tool.TryGet<OreDetectorComponent>():null;
        if(changed!=null){
            if(scene.IsEntityAlive(changed.Entity.DEntity)&&changed.Range==applied){
                if(changed==detector&&applied==original*r.Scale)return;
                Set(changed,original);
            }
            changed=null;
        }
        if(detector==null||!detector.Enabled||detector.Range<=0||!float.IsFinite(detector.Range)||r.Scale<=1)return;
        original=detector.Range;
        applied=original*r.Scale;
        changed=detector;
        Set(detector,applied);
    }
    static void Survey(GPSMarkerRenderSessionComponent __instance){
        try{
            if(Hooks.Current is not {Closed:false} link||link.Client.SessionComponents!=__instance.Entity)return;
            var sensors=link.Sensors;
            float margin=sensors.request.Survey;
            if(margin<=0){sensors.Signal="";return;}
            long now=Environment.TickCount64;
            if(now<sensors.next)return;
            sensors.next=now+500;
            sensors.Signal="\nSurvey · no antenna in range";
            if(markers?.GetValue(__instance) is not AntennaMarkersSessionComponent.AntennaMarkers list||
               controller?.GetValue(__instance) is not PlayerControllerComponent pilot)return;
            var anchor=GPSMarkerHelpers.GetAnchorPosition(pilot);
            int count=0,weak=0;
            double nearest=double.MaxValue;
            foreach(var marker in list.ActiveMarkers){
                double distance=Vector3D.Distance(anchor,marker.Position);
                if(!(distance<marker.BroadcastRange))continue;
                if(distance>marker.BroadcastRange*(1-margin))weak++;
                nearest=Math.Min(nearest,distance);
                count++;
            }
            if(count>0)sensors.Signal=$"\nSurvey · {count} signals · nearest {nearest:N0} m · {weak} near range limit";
        }catch(Exception e){Feature.HookFailed(typeof(Exploration),nameof(Survey),e);}
    }
}
