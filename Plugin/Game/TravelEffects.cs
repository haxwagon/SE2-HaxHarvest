using System.Reflection;
using Keen.Game2.Simulation.GameSystems.ProjectileSystems;
using System.Runtime.CompilerServices;
using Keen.Game2.Simulation.WorldObjects.Characters;
using Keen.Game2.Simulation.WorldObjects.Shared.Movement;
using Keen.Game2.Simulation.WorldObjects.Tools;
using Keen.VRage.Core.Game.Systems;
using Keen.VRage.Core.Game.Components;
using Keen.VRage.Core.Game.Data;
using Keen.VRage.Core.Game.GameSystems.GameTimes;
using Keen.VRage.Core.Game.GameSystems.Gravity;
using Keen.VRage.Core.Game.Utils;
using Keen.VRage.DCS.Accessors;
using Keen.VRage.DCS.Components;
using Keen.VRage.DCS.CoreData;
using Keen.VRage.DCS.Internal;
using Keen.VRage.DCS.Scenes;
using Keen.VRage.Library.Mathematics;
using Keen.VRage.Physics;
using Keen.VRage.Physics.Character;
using Keen.VRage.Physics.Data;
using SE2Core;
using ITimer=Keen.VRage.Core.Game.GameSystems.GameTimes.ITimer;
using Task=Keen.VRage.Library.Threading.Task;

namespace HaxHarvest.Game;

[FeatureDeclarations]
internal static class TravelEffects
{
    static MethodBase? resetThrust;
    static FieldInfo? boots,timer,equipping;
    static Feature active=null!;
    public static void Declare()=>active=Feature.Define("HaxHarvest personal movement",f=>{
        var type=typeof(TravelEffects);
        boots=f.NeedField(typeof(CharacterMovementComponent),"_magneticBootsState");
        f.Prefix(typeof(ContactDamageReceiverComponent),"OnContactHit",type,nameof(Landing));
        f.Postfix(typeof(ContactDamageReceiverComponent),"OnContactHit",type,nameof(Landed));
        f.Prefix(typeof(CharacterLifeComponent),"DoDamage",type,nameof(Cushion));
        f.Postfix(typeof(CharacterMovementComponent),"UpdatePhysicsActivity",type,nameof(Walk));
        resetThrust=f.NeedMethod(typeof(JetpackMovementComponent),"UpdateJetpackThrust",args:Type.EmptyTypes);
        f.Postfix(typeof(JetpackMovementComponent),"UpdateJetpackThrust",type,nameof(Thrust));
        timer=f.NeedField(typeof(ToolsComponent),"_timer");
        equipping=f.NeedField(typeof(ToolsComponent),"_equippingTool");
        f.Prefix(typeof(ToolsComponent),"EquipTool",type,nameof(Equip));
        f.Postfix(typeof(ToolsComponent),"EquipTool",type,nameof(Restore));
    });
    [ThreadStatic] static Entity? landing;
    static readonly Guid ImpactDamage=new("c28c6d5f-44a0-4543-ba28-a7f1b2233e10");
    static void Landing(ContactDamageReceiverComponent __instance,ContactImpulseData contactPoint){
        landing=null;
        try{
            var actor=__instance.Entity;
            if(ActionEffects.Local(actor) is not {Active:Benefit.Acrobat}||Hooks.Current?.Farm.Falling!=actor)return;
            var transform=(MatrixD)actor.Data.GetWorldTransform();
            foreach(var hit in contactPoint.ImpulsesFromLastFrame){
                if(hit.ImpulseMagnitude<=0)continue;
                if(Vector3D.Dot(hit.Position-transform.Translation,transform.Up)>.2||
                    !hit.OtherBody.IsEmpty&&new DEntityContext(actor.Scene,hit.OtherBody).TryGet<RigidBodyData>(out var body)&&body.LinearVelocity.LengthSquared()>.25f){
                    landing=null;return;
                }
                landing=actor;
            }
        }catch(Exception e){landing=null;Feature.HookFailed(typeof(TravelEffects),nameof(Landing),e);}
    }
    static void Landed()=>landing=null;
    static void Cushion(CharacterLifeComponent __instance,DamageSourceDefinition source,ref float damage){
        try{
            if(landing==__instance.Entity&&source.Guid==ImpactDamage&&damage>0&&
               ActionEffects.Local(landing) is {} user)damage*=(float)(1-user.Effect.Bonus(Benefit.Acrobat));
        }catch(Exception e){Feature.HookFailed(typeof(TravelEffects),nameof(Cushion),e);}
    }
    static void Walk(IPhysics physics,DEntity entity,ref CharacterPhysicsData physicsData,ref AdvancedCharacterControlData movementInputs){
        try{
            if(Hooks.Current is not {Closed:false} link||link.Farm.Player is not {} p||p.DEntity!=entity||
               ActionEffects.Local(p) is not {} user||link.Farm.WorldPhysics!=physics||
               physicsData.DesiredActivity!=CharacterPhysicsData.Activity.Walking)return;
            float rate=movementInputs.IsSprinting?(user.Stamina<=0?.6f:(float)user.Effect.SprintSpeed):
                link.Farm.LoadedSuit?(float)user.Effect.Speed(Benefit.Hauler):1;
            if(rate==1)return;
            float max=movementInputs.IsSprinting?1.2f:1f;
            physicsData.InputFB=Math.Clamp(physicsData.InputFB*rate,-max,max);
            physicsData.InputLR=Math.Clamp(physicsData.InputLR*rate,-max,max);
        }catch(Exception e){Feature.HookFailed(typeof(TravelEffects),nameof(Walk),e);}
    }
    static void Thrust(JetpackMovementComponent __instance){
        try{
            if(ActionEffects.Local(__instance.Entity) is not {Active:Benefit.Drifter} user||
               !__instance.Entity.Data.TryGet<MaxThrustData>(out var thrust))return;
            // The native method recalculated both fields from the base definition.
            thrust.Braking*=(float)user.Effect.Speed(Benefit.Drifter);
            __instance.Entity.Data.Set(thrust);
        }catch(Exception e){Feature.HookFailed(typeof(TravelEffects),nameof(Thrust),e);}
    }
    internal static void Refresh(Entity pilot){
        if(active?.On!=true||pilot.TryGet<CharacterMovementComponent>()?.CurrentMovementState!=CharacterMovementState.Jetpack)return;
        if(pilot.TryGet<JetpackMovementComponent>() is {} jetpack)
            active.Run(()=>resetThrust?.Invoke(jetpack,null));
    }
    internal static void Jump(Entity pilot,decimal strength,ref bool jumping){
        if(active?.On!=true||strength<=0||!pilot.Data.TryGet<CharacterPhysicsState>(out var motion)||
           motion.State!=CharacterState.Jumping){jumping=false;return;}
        if(jumping)return;
        jumping=true;
        try{
            var data=pilot.Data;
            if(pilot.TryGet<CharacterMovementComponent>() is not {CurrentMovementState:CharacterMovementState.Ground} body||
               boots?.GetValue(body) is not MagneticBootsState.Disabled||
               !data.TryGet<GravityEffectData>(out var g)||!data.TryGet<RigidBodyMassProperties>(out var mass)||
               !data.TryGet<RigidBodyData>(out var rb)||!(mass.Mass>0&&float.IsFinite(mass.Mass)))return;
            var up=-(Vector3)g.GravitySum;
            if(!(up.Normalize()>.1f))return;
            float launch=Vector3.Dot(rb.LinearVelocity-motion.GroundVelocity,up);
            if(!float.IsFinite(launch)||launch<=0)return;
            var impulse=up*(Math.Min(launch,6f)*(float)strength*mass.Mass);
            ref var writable=ref data.TryGetWritePtr<RigidBodyData>();
            if(!Unsafe.IsNullRef(ref writable)&&float.IsFinite(impulse.LengthSquared()))writable.ApplyLinearImpulse(in mass,in impulse);
        }catch(Exception e){Feature.HookFailed(typeof(TravelEffects),nameof(Jump),e);}
    }

    // ToolsComponent creates the new tool before scheduling its equip delay.
    // Scope a forwarding timer to this instance and this one invocation. The
    // stock cancellation handle, ammo, holster and all other timers stay native.
    sealed class EquipTimer(ITimer original,ToolsComponent tools,decimal speed):ITimer
    {
        public IDisposable StartTimer(TimeSpan interval,Action tick,TimeSource timeSource=TimeSource.GameTime)=>
            original.StartTimer(interval,tick,timeSource);
        public IDisposable InvokeOnce(TimeSpan interval,Action tick,TimeSource timeSource=TimeSource.GameTime)=>
            original.InvokeOnce(interval,tick,timeSource);
        public Task Delay(TimeSpan interval,out IDisposable cancellation,TimeSource timeSource=TimeSource.GameTime){
            try{
                if(ReferenceEquals(timer?.GetValue(tools),this))timer.SetValue(tools,original);
                if(equipping?.GetValue(tools) is WeakEntityReference next&&next.Entity?.TryGet<GunToolComponent>()!=null)
                    interval=TimeSpan.FromTicks((long)(interval.Ticks/speed));
            }catch(Exception e){Feature.HookFailed(typeof(TravelEffects),nameof(Equip),e);}
            return original.Delay(interval,out cancellation,timeSource);
        }
    }
    static void Equip(ToolsComponent __instance,out ITimer? __state){
        __state=null;
        try{
            if(ActionEffects.Local(__instance.Entity) is not {Active:Benefit.Skirmisher} user||
               timer?.GetValue(__instance) is not ITimer previous||previous is EquipTimer)return;
            __state=previous;
            timer.SetValue(__instance,new EquipTimer(previous,__instance,user.Effect.Speed(Benefit.Skirmisher)));
        }catch(Exception e){Feature.HookFailed(typeof(TravelEffects),nameof(Equip),e);}
    }
    static void Restore(ToolsComponent __instance,ITimer? __state){
        try{if(__state!=null&&timer?.GetValue(__instance) is EquipTimer)timer.SetValue(__instance,__state);}
        catch(Exception e){Feature.HookFailed(typeof(TravelEffects),nameof(Restore),e);}
    }
}

internal sealed partial class FarmServer
{
    internal IPhysics? WorldPhysics;
    internal bool LoadedSuit;
    bool braking,jumping;
    internal Entity? Falling;
    void Movement(Session server){
        if(Player is not {} pilot||pilot.Scene!=server.Scene||!server.Scene.IsEntityAlive(pilot.DEntity)){
            Falling=Player=null;
            braking=jumping=LoadedSuit=false;
            RecoilScale=1;
            return;
        }
        Falling=hunger.Active==Benefit.Acrobat&&pilot.Data.TryGet<CharacterPhysicsState>(out var motion)&&
            motion.State==CharacterState.Falling?pilot:null;
        bool boost=hunger.Active==Benefit.Drifter;
        if(braking!=boost){braking=boost;TravelEffects.Refresh(pilot);}
        if(jumping||hunger.Active==Benefit.Climber)TravelEffects.Jump(pilot,hunger.Effect.Bonus(Benefit.Climber),ref jumping);
    }
}
