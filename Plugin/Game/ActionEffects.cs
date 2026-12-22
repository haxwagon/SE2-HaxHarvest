using System.Reflection;
using Keen.Game2.Simulation.WorldObjects.Shared;
using Keen.VRage.Library.Definitions;
using Keen.Game2.Client.WorldObjects.Character;
using Keen.Game2.Simulation.GameSystems.ProjectileSystems;
using Keen.Game2.Simulation.WorldObjects.Characters;
using Keen.Game2.Simulation.WorldObjects.Characters.Damage;
using Keen.Game2.Simulation.WorldObjects.Characters.Stats;
using Keen.Game2.Simulation.WorldObjects.Tools;
using Keen.Game2.Simulation.WorldObjects.Tools.Voxels;
using Keen.Game2.Simulation.WorldObjects.Weapons;
using Keen.VRage.Core.Game.Components;
using Keen.VRage.DCS.Accessors;
using Keen.VRage.DCS.Components;
using Keen.VRage.DCS.Scenes;
using Keen.VRage.Library.Mathematics;
using SE2Core;

namespace HaxHarvest.Game;

// Per-user work and resource deltas. Shared definitions are never changed.
[FeatureDeclarations]
internal static class ActionEffects
{
    internal static Appetite? Local(Entity? actor){
        var link=Hooks.Current;
        return actor!=null&&link is {Closed:false}&&link.Farm.Player==actor&&
            actor.Scene==link.Server.Scene&&!link.Server.IsUnloading&&link.Server.Scene.IsCurrentThreadDCS()
            ?link.Farm.Diet:null;
    }
    internal static Appetite? Held(Entity tool)=>Local(tool.TryGet<ToolComponent>()?.Holder);

    static readonly Guid Energy=new("675206d7-7a7a-445c-946c-e0a74bbcd862"),
        Hydrogen=new("fec470a5-43de-4c0d-a712-1bcffd731373"),
        Oxygen=new("c162f32f-75ab-4d17-8a49-696dc6caf1ff");
    static readonly Guid Light=new("b4de981d-1ed7-4603-95c8-e76f6281a928"),
        Health=new("3a40976e-7f57-46ea-a1a3-4d8124722e04"),MedicalRoom=new("1e6bbef1-1d67-4fa8-9d83-522554c8ce59");
    enum Source { None, Suit, Pack, Tool, Medical }
    [ThreadStatic]static Source source;
    static FieldInfo? timer,charge,modifier;
    [ThreadStatic]static long expires;
    static void Begin(Source kind){
        // Do not put a Harmony finalizer on a game method. A skipped postfix
        // after a native fault must not leave a modifier active next frame.
        expires=System.Diagnostics.Stopwatch.GetTimestamp()+System.Diagnostics.Stopwatch.Frequency/500;
        source=kind;
    }
    static void Suit()=>Begin(Source.Suit);
    static void Pack()=>Begin(Source.Pack);
    static void Tool()=>Begin(Source.Tool);
    static void Clear()=>source=Source.None;
    static void Treatment(InteractionStatModifierComponent __instance){
        source=Source.None;
        try{
            if(modifier?.GetValue(__instance) is InteractionStatModifierDefinition def&&def.Guid==MedicalRoom)Begin(Source.Medical);
        }catch(Exception e){Feature.HookFailed(typeof(ActionEffects),nameof(Treatment),e);}
    }
    public static void Declare()=>Feature.Define("HaxHarvest work and suit",f=>{
        var t=typeof(ActionEffects);
        f.Prefix(typeof(IntegrityToolComponent),"GetIntegrityChange",t,nameof(Integrity));
        timer=f.NeedField(typeof(DrillComponent),"_timeToNextDrillChange");
        f.Prefix(typeof(DrillComponent),"Drill",t,nameof(Drill));
        f.Prefix(typeof(StatCollectionComponent),"TryUpdateValue",t,nameof(Consume),args:[typeof(StatDefinition),typeof(float)]);
        modifier=f.NeedField(typeof(InteractionStatModifierComponent),"_definition");
        foreach(var (type,method,begin) in new[]{
            (typeof(InteractionStatModifierComponent),"ModifyNonResourceStats",nameof(Treatment)),
            (typeof(CharacterLifeSupportComponent),"ConsumeLifeSupport",nameof(Suit)),
            (typeof(JetpackFuelComponent),"ConsumeJetpackFuel",nameof(Pack)),
            (typeof(ToolConsumesStatsComponent),"ConsumeStats",nameof(Tool))}){
            f.Prefix(type,method,t,begin);
            f.Postfix(type,method,t,nameof(Clear));
        }
        charge=f.NeedField(typeof(CharacterChargeStatFromSeatResourceComponent),"_definition");
        f.Postfix(typeof(CharacterChargeStatFromSeatResourceComponent),"GetSinkRate",t,nameof(Recharge));
        f.Postfix(typeof(CharacterLifeComponent),"OnDamage",t,nameof(Damage));
        f.Postfix(typeof(CharacterLifeComponent),"OnDeath",t,nameof(Died));
    });
    static void Integrity(IntegrityToolComponent __instance,ref float buildDeltaTime){
        try{
            if(__instance is not IntegrityHandToolComponent||Held(__instance.Entity) is not {} user)return;
            var effect=buildDeltaTime<0?Benefit.Salvager:Benefit.Builder;
            buildDeltaTime*=(float)(user.WorkRate*user.Effect.Speed(effect));
        }catch(Exception e){Feature.HookFailed(typeof(ActionEffects),nameof(Integrity),e);}
    }
    static void Drill(DrillComponent __instance){
        try{
            if(__instance is not DrillToolComponent||Held(__instance.Entity) is not {} user)return;
            decimal rate=user.Effect.Speed(Benefit.Miner)*user.WorkRate;
            // Leave the zero crossing to the native drill. Its finish event
            // must run exactly once, including on a shortened last frame.
            if(rate!=1&&timer?.GetValue(__instance) is float left&&left>0)
                timer.SetValue(__instance,Math.Max(.000001f,left-(float)(rate-1)/60));
        }catch(Exception e){Feature.HookFailed(typeof(ActionEffects),nameof(Drill),e);}
    }
    static void Consume(StatCollectionComponent __instance,StatDefinition stat,ref float valueDiff){
        try{
            if(source==Source.None||System.Diagnostics.Stopwatch.GetTimestamp()>expires||Local(__instance.Entity) is not {Buff:>0} user)return;
            var role=user.Active;
            if(valueDiff>=0){
                if(source==Source.Medical&&stat.Guid==Health)valueDiff*=(float)user.Effect.Speed(Benefit.Medic);
                return;
            }
            bool active=role switch{
                Benefit.Breather=>source==Source.Suit&&stat.Guid==Oxygen,
                Benefit.Pilot=>source==Source.Pack&&(stat.Guid==Hydrogen||stat.Guid==Energy),
                Benefit.Technician=>source==Source.Tool&&stat.Guid==Energy,
                Benefit.Lamplighter=>source==Source.Suit&&stat.Guid==Energy&&
                    DefinitionManager.Instance.TryGetDefinition<StatDefinition>(Light,out var lamp)&&__instance.TryGetStat(lamp)?.Value>0,
                _=>false
            };
            if(active)valueDiff*=(float)(1-user.Effect.Bonus(role));
        }catch(Exception e){Feature.HookFailed(typeof(ActionEffects),nameof(Consume),e);}
    }
    static void Recharge(CharacterChargeStatFromSeatResourceComponent __instance,ref FixedPoint __result){
        try{
            if(__result<=0||Local(__instance.Entity) is not {Active:Benefit.Restorer} user||
                charge?.GetValue(__instance) is not CharacterChargeStatFromSeatResourceDefinition def||
                def.ChargingStat.Guid!=Energy)return;
            // Request additional grid flow. Only the stock update credits the
            // supplied amount and caps it at the suit's missing energy.
            var missing=__instance.Entity.TryGet<StatCollectionComponent>()?.GetStat(def.ChargingStat).MissingAmount??0;
            if(missing>0)__result=FixedPoint.Min((FixedPoint)(missing*60),(FixedPoint)((decimal)__result*user.Effect.Speed(Benefit.Restorer)));
        }catch(Exception e){Feature.HookFailed(typeof(ActionEffects),nameof(Recharge),e);}
    }
    static void Damage(CharacterLifeComponent __instance){
        try{Local(__instance.Entity)?.Effect.Damaged();}
        catch(Exception e){Feature.HookFailed(typeof(ActionEffects),nameof(Damage),e);}
    }
    static void Died(CharacterLifeComponent __instance){
        try{if(Local(__instance.Entity) is {} user)user.Respawn();}
        catch(Exception e){Feature.HookFailed(typeof(ActionEffects),nameof(Died),e);}
    }
}

[FeatureDeclarations]
internal static class CombatEffects
{
    static FieldInfo? started,definition;
    static MethodBase? refresh;
    static readonly Guid Pistol=new("5aff4bea-667c-478f-81ab-e72bbb38c97b"),Rifle=new("12953d5b-2c87-4f9b-8375-edbe4b25fbdb"),
        Blast=new("c786264d-41b4-4d21-9d1e-2fd96c6b2466");
    public static void Declare()=>Feature.Define("HaxHarvest personal combat",f=>{
        var t=typeof(CombatEffects);
        var weapon=typeof(ProjectileWeaponBaseComponent);
        started=f.NeedField(weapon,"_reloadStartTime");
        definition=f.NeedField(weapon,"_definition");
        refresh=f.NeedMethod(weapon,"RefreshDataModel",args:Type.EmptyTypes);
        f.Prefix(typeof(GunToolComponent),"ReloadMagazine",t,nameof(BeforeReload));
        f.Postfix(typeof(GunToolComponent),"ReloadMagazine",t,nameof(AfterReload));
        f.Prefix(typeof(CharacterMovementControlComponent),"AddRecoilKick",t,nameof(Kick));
        f.Prefix(typeof(CharacterHitReceiverComponent),"DamageCharacter",t,nameof(Explosion),pick:m=>m.GetParameters()[0].ParameterType==typeof(float));
        f.Postfix(typeof(CharacterHitReceiverComponent),"GetDamageFromDamageType",t,nameof(SmallArms));
        f.Prefix(typeof(CharacterHitReceiverComponent),"TryReceiveProjectileHit",t,nameof(Enter));
        f.Postfix(typeof(CharacterHitReceiverComponent),"TryReceiveProjectileHit",t,nameof(Leave));
        f.Postfix(typeof(CharacterHitReceiverComponent),"ReportDamageFromSource",t,nameof(Report));
    });
    static void BeforeReload(GunToolComponent __instance,out DateTime? __state){
        __state=null;
        try{if(ActionEffects.Held(__instance.Entity) is {Active:Benefit.Boarder})__state=started?.GetValue(__instance) as DateTime?;}
        catch(Exception e){Feature.HookFailed(typeof(CombatEffects),nameof(BeforeReload),e);}
    }
    static void AfterReload(GunToolComponent __instance,DateTime? __state){
        try{
            if(__state==null||!__instance.IsReloading||ActionEffects.Held(__instance.Entity) is not {Active:Benefit.Boarder} user||
                started?.GetValue(__instance) is not DateTime current||current==__state||
                definition?.GetValue(__instance) is not ProjectileWeaponBaseDefinition def)return;
            long ticks=def.ReloadTime.Ticks;
            long saved=ticks-(long)user.Effect.ReloadTime(ticks);
            if(saved<=0||current.Ticks<saved)return;
            started.SetValue(__instance,current.AddTicks(-saved));
            refresh?.Invoke(__instance,null);
        }catch(Exception e){Feature.HookFailed(typeof(CombatEffects),nameof(AfterReload),e);}
    }
    static void Kick(CharacterMovementControlComponent __instance,ref RecoilKick kick){
        try{
            if(Hooks.Current is not {Closed:false} link||link.Client.Scene!=__instance.Entity.Scene||
               link.Farm.RecoilScale is not (>0 and <1))return;
            float scale=link.Farm.RecoilScale;
            kick=new(kick.PitchRadians*scale,kick.YawRadians*scale);
        }catch(Exception e){Feature.HookFailed(typeof(CombatEffects),nameof(Kick),e);}
    }
    static void Explosion(CharacterHitReceiverComponent __instance,DamageSourceDefinition source,ref float damage){
        try{
            if(source.Guid==Blast&&damage>0&&ActionEffects.Local(__instance.Entity) is {} user)
                damage*=(float)(1-user.Effect.Bonus(Benefit.Bulwark));
        }catch(Exception e){Feature.HookFailed(typeof(CombatEffects),nameof(Explosion),e);}
    }
    [ThreadStatic] static ProjectileDefinition? incoming;
    static void Enter(CharacterHitReceiverComponent __instance,ProjectileDefinition projectileDefinition){
        incoming=null;
        try{
            if((projectileDefinition.Guid==Pistol||projectileDefinition.Guid==Rifle)&&
                ActionEffects.Local(__instance.Entity) is {Active:Benefit.Vanguard})incoming=projectileDefinition;
        }catch(Exception e){Feature.HookFailed(typeof(CombatEffects),nameof(Enter),e);}
    }
    static void Leave()=>incoming=null;
    static void SmallArms(Keen.VRage.Library.Definitions.Definition damageSourceDefinition,ref float __result){
        try{
            if(incoming==null||incoming!=damageSourceDefinition||Hooks.Current is not {Closed:false} link)return;
            __result*=(float)(1-link.Farm.Diet.Effect.Bonus(Benefit.Vanguard));
        }catch(Exception e){Feature.HookFailed(typeof(CombatEffects),nameof(SmallArms),e);}
    }
    static void Report(CharacterHitReceiverComponent __instance,float damageDealt,Entity? attacker){
        try{
            if(attacker==null||attacker==__instance.Entity||damageDealt<=0||
                ActionEffects.Local(__instance.Entity) is not {Active:Benefit.Evacuee} user||
                __instance.Entity.TryGet<CharacterLifeComponent>() is not {MaxHealth:>0} life)return;
            user.Effect.Hit(true,(decimal)(life.Health/life.MaxHealth));
        }catch(Exception e){Feature.HookFailed(typeof(CombatEffects),nameof(Report),e);}
    }
}
