using Keen.Game2.Simulation;
using Keen.Game2.Simulation.WorldObjects.Characters.Consumables;
using Keen.Game2.Simulation.WorldObjects.Characters.Stats;
using Keen.VRage.Library.Definitions;
using Keen.Game2.Simulation.GameSystems.Identities;
using Keen.Game2.Simulation.GameSystems.Ownership;
using Keen.Game2.Simulation.GameSystems.Player;
using Keen.Game2.Simulation.Utils;
using Keen.Game2.Simulation.WorldObjects.Characters;
using Keen.Game2.Simulation.WorldObjects.Items;
using Keen.Game2.Simulation.WorldObjects.Shared;
using Keen.Game2.Simulation.WorldObjects.Tools;
using Keen.VRage.Core;
using Keen.VRage.Core.Game.Components;
using Keen.VRage.Core.Game.Systems;
using Keen.VRage.Core.Game.Utils;
using Keen.VRage.DCS.Accessors;
using Keen.VRage.DCS.Components;
using Keen.VRage.Multiplayer;
using Keen.VRage.Multiplayer.SecureIds;

namespace HaxHarvest.Game;

internal sealed partial class FarmServer
{
    readonly List<Entity> pilots=[];
    internal Entity? Player {get;private set;}
    internal Appetite Diet=>hunger;
    internal volatile float RecoilScale=1;
    bool restored;
    bool creativeWorld;
    internal static bool Solo(Session server){
        var ids=server.SessionComponents.Components.OfType<IdentitiesSessionComponent>().FirstOrDefault();
        var local=server.TryGet<IInProcessClientProvider>();
        return ids!=null&&local!=null&&ids.LocalIdentity.IsValid()&&
            server.SessionComponents.Components.OfType<SinglePlayerSecureEntityIdsSessionComponent>().Any()&&
            ids.TryGetClientFromIdentity(ids.LocalIdentity)==local.LocalClientId&&
            !ids.GetClientIds().Any(id=>id!=local.LocalClientId);
    }
    bool FindPlayer(Session server){
        if(!Solo(server)){Player=null;return false;}
        var ids=server.SessionComponents.Components.OfType<IdentitiesSessionComponent>().First();
        pilots.Clear();
        server.TryFillAliveCharacters(pilots);
        var current=pilots.FirstOrDefault(e=>e.AsInterface<IOwnerProvider>()?.Owner==ids.LocalIdentity);
        if(current==null){Player=null;return false;}
        var mode=server.SessionComponents.Components.OfType<GameModeSessionComponent>().FirstOrDefault();
        creativeWorld=mode?.CreativeGlobal==true;
        if(!restored){
            if(FarmProfiles.State(current).Archive is {Length:<=256} archive)
                foreach(var crop in archive)if(Genetics.Book.ContainsKey(crop))known.Add(crop);
            var saved=FarmProfiles.State(current).Cook;
            if(saved==null||!hunger.Restore(saved))
                hunger.Mode=creativeWorld?Difficulty.Creative:Difficulty.Standard;
            restored=true;
        }
        if(!creativeWorld&&hunger.Mode==Difficulty.Creative)hunger.Mode=Difficulty.Standard;
        Player=current;
        WorldPhysics=server.SessionComponents.Components.OfType<Keen.VRage.Physics.IPhysics>().FirstOrDefault();
        LoadedSuit=SuitBag() is {} storage&&storage.Mass.Max>0&&(decimal)storage.Mass.Current>.75m*(decimal)storage.Mass.Max;
        return true;
    }
    void UpdatePlayer(Session server){
        RecoilScale=1;
        if(!FindPlayer(server))return;
        var e=Player!;
        bool sprint=e.Data.TryGet<AdvancedCharacterControlData>(out var controls)&&controls.IsSprinting&&
            e.TryGet<CharacterMovementComponent>()?.CurrentMovementState==CharacterMovementState.Ground;
        hunger.Exert(sprint);
        bool busy=e.TryGet<ToolsComponent>()?.CurrentTool?.TryGet<ToolComponent>() is {IsWorking:true}||sprint;
        hunger.Second(busy?Activity.Working:e.TryGet<SeatableComponent>()?.CurrentSeat!=null?Activity.Seated:Activity.Normal);
        if(e.TryGet<CharacterLifeComponent>() is {IsAlive:true,MaxHealth:>0} life){
            float pulse=(float)hunger.Effect.EmergencyHeal((decimal)life.Health,(decimal)life.MaxHealth);
            if(pulse>0)life.Heal(pulse);
        }
        RecoilScale=(float)hunger.Effect.RecoilTime(1);
        if(hunger.Active==Benefit.Diver&&!hunger.Effect.UsedBottle&&!creativeWorld)OxygenReserve(e);
    }
    static readonly Guid RechargeOxygen=new("3a8f0ff6-2c90-47d8-8915-752dbde5dbd5"),
        OxygenStat=new("c162f32f-75ab-4d17-8a49-696dc6caf1ff");
    void OxygenReserve(Entity pilot){
        // Vanilla oxygen charges are indivisible. Advance the emergency trigger,
        // leaving consumption, cooldown and delivery to the game's own method.
        var defs=DefinitionManager.Instance;
        if(pilot.TryGet<CharacterConsumablesComponent>() is not {} items||
           !defs.TryGetDefinition<StatDefinition>(OxygenStat,out var oxygen)||
           pilot.TryGet<StatCollectionComponent>()?.TryGetStat(oxygen) is not {} data||
           data.Ratio>0.05f+(float)hunger.Effect.Bonus(Benefit.Diver)||
           !defs.TryGetDefinition<ConsumableDefinition>(RechargeOxygen,out var bottle))return;
        if(items.TryUseConsumableByDefinition(bottle)==ConsumableStatus.Ready)hunger.Effect.UsedBottle=true;
    }
    void SaveCook(Session server){
        if(Player==null)return;
        var snapshot=hunger.Capture();
        FarmProfiles.Player(Player,snapshot,known.Order().ToArray());
    }
    // Characters also own quest, datapad, blueprint and consumable inventories.
    static readonly Guid Backpack=new("fe9df47f-5673-4253-b797-54635d4f3f42");
    InventoryComponent? SuitBag()=>Player?.Components.OfType<InventoryComponent>().FirstOrDefault(i=>i.Definition.Guid==Backpack);
}
