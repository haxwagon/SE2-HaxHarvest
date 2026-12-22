using System.Reflection;
using Keen.Game2.Client.GameSystems.BlockPlacement.BlockPlacer;
using Keen.Game2.Client.GameSystems.PlayerControl;
using Keen.Game2.Client.GameSystems.Toolbars;
using Keen.Game2.Client.UI.HUD.Toolbar;
using Keen.Game2.Client.UI.HUD.Toolbar.ToolbarTiles;
using Keen.Game2.Simulation.GameSystems.Player;
using Keen.Game2.Simulation.GameSystems.Progression;
using Keen.Game2.Simulation.GameSystems.Toolbars;
using Keen.Game2.Simulation.WorldObjects.Tools;
using Keen.VRage.Core.Game.Systems;
using SE2Core;

namespace HaxHarvest.Game;

// Let the game handle key bindings, scroll, placement, unlocks and preview.
// Only the two native cycle actions on a complete HaxHarvest group differ.
[FeatureDeclarations]
internal static class HarvestToolbar
{
    static FieldInfo? selection,toolbar;
    sealed class Services(Type type,Feature feature)
    {
        internal readonly FieldInfo? Sizes=feature.NeedField(type,"_sizeGroups");
        internal readonly FieldInfo? Players=feature.NeedField(type,"_players");
        internal readonly FieldInfo? Progress=feature.NeedField(type,"_progression");
        internal readonly FieldInfo? Mode=feature.NeedField(type,"_gameMode");
    }
    static Services placer=null!,tile=null!;

    public static void Declare()=>Feature.Define("HaxHarvest toolbar",f=>{
        var world=typeof(BlockPlacerEntityComponent);
        var screen=typeof(ToolbarScreenViewModel);
        placer=new(world,f);
        tile=new(typeof(BlockToolbarTileViewModel),f);
        selection=f.NeedField(screen,"_variantData");
        toolbar=f.NeedField(world,"_toolbarData");
        f.Prefix(world,"CycleSizeGroup",typeof(HarvestToolbar),nameof(Size),args:[typeof(BlockToolbarTile),typeof(int)]);
        f.Prefix(screen,"HandleSizeStackKeyPress",typeof(HarvestToolbar),nameof(Kind),args:[typeof(BlockToolbarTileViewModel)]);
    });
    static bool Size(BlockPlacerEntityComponent __instance,BlockToolbarTile __0,ref bool __result){
        try{
            if(__0 is BlockGroupToolbarTile group&&toolbar?.GetValue(__instance) is ToolbarPerPlayerData data&&
               Cycle(group,data.Selection,__instance,placer,true)){
                __result=true;
                return false;
            }
        }catch(Exception e){Feature.HookFailed(typeof(HarvestToolbar),nameof(Size),e);}
        return true;
    }
    static bool Kind(ToolbarScreenViewModel __instance,BlockToolbarTileViewModel __0){
        try{
            if(__0.BlockTile is BlockGroupToolbarTile group&&selection?.GetValue(__instance) is PlayerToolbarData data)
                return !Cycle(group,data,__0,tile,false);
        }catch(Exception e){Feature.HookFailed(typeof(HarvestToolbar),nameof(Kind),e);}
        return true;
    }
    static bool Cycle(BlockGroupToolbarTile group,PlayerToolbarData data,object source,Services services,bool size){
        if(Hooks.Current is not {Closed:false,LocalOnly:true})return false;
        var blocks=group.GetAllBlocks();
        if(blocks.Length==0||!Content.Compositions.Contains(blocks[0].Guid)||
           services.Sizes?.GetValue(source) is not SizeGroupDefinitionPostProcessor sizes||
           services.Progress?.GetValue(source) is not ProgressionSessionComponent progress||
           services.Players?.GetValue(source) is not ClientPlayersSessionComponent players||
           services.Mode?.GetValue(source) is not IGameMode mode||
           !group.TryResolveCurrent(sizes,data,out _,out var list,out int slot)||(uint)slot>=list.Count)return false;
        var current=list[slot].Guid;
        var family=Content.ToolbarGroups.FirstOrDefault(g=>g.Any(pair=>pair.Contains(current)));
        if(family==null||!family.SelectMany(p=>p).ToHashSet().SetEquals(blocks.Select(b=>b.Guid)))return false;
        bool creative=mode.IsCreative(players.LocalPlayerIdentity);
        foreach(var choice in ToolbarOrder.Candidates(family,current,size)){
            var block=blocks.FirstOrDefault(b=>b.Guid==choice);
            if(block==null||!BlockEquipHelper.CanEquip(block,progress,players,creative)||
               !group.TryLocateBlock(sizes,block,out int key,out int variant))continue;
            // The HUD closes its size popup on BlockVariant and opens it
            // on SizeVariant. Leave the completed size selection visible on R.
            if(size)data.BlockVariant=variant;
            data.SizeVariant=key;
            if(!size)data.BlockVariant=variant;
            group.LastSelectedBlock=block;
            break;
        }
        // When no matching size is unlocked, keep the selected machine.
        return true;
    }
}
