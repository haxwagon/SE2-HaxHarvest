using Keen.Game2.Simulation.WorldObjects.CubeBlocks;
using Keen.Game2.Simulation.WorldObjects.Items;
using Keen.VRage.Core.Game.Systems;
using Keen.VRage.DCS.Components;
using Keen.VRage.Multiplayer.SecureIds;

namespace HaxHarvest.Game;

internal sealed partial class FarmServer
{
    readonly Dictionary<CubeBlockComponent,Kitchen> kitchens=new();
    void RunKitchens(Session server,Items d,Selection? panel)
    {
        if(kitchens.Count==0)return;
        var ids=server.SessionComponents.Components.OfType<SinglePlayerSecureEntityIdsSessionComponent>().SingleOrDefault();
        var attending=panel==null?null:ids?.TryGetEntity(panel.Id,null);
        foreach(var (block,job) in kitchens){
            if(!Valid(server,block)||job.Count==0){kitchens.Remove(block);continue;}
            if(Check(server,block,out var bag)!=null)continue;
            job.Second(attending==block.Entity?hunger.CookRate:1,
                id=>(int)Math.Min(100,Count(bag,d.Produce[id])),
                index=>Kitchen.TryDeliver(Dish.Book[index],
                    ()=>Give(bag,d.Meals[index],1),()=>Take(bag,d.Meals[index],1),
                    (id,n)=>Take(bag,d.Produce[id],n),(id,n)=>Give(bag,d.Produce[id],n)));
        }
    }

    void ShowKitchen(CubeBlockComponent block,InventoryComponent bag,Selection panel,CommandTicket? request,Items d)
    {
        var job=kitchens.GetValueOrDefault(block);
        if(request!=null){
            revision++;
            if(request.Action==ActionId.Cancel){
                job?.Clear();
                notice="Queue cleared. Unused ingredients remain here.";
            }else if((uint)request.Slot<Dish.Book.Length){
                int i=request.Slot;
                var recipe=Dish.Book[i].Recipe;
                if(request.Action==ActionId.Eat)
                    notice=hunger.Eat(()=>Take(bag,d.Meals[i],1),recipe)?$"Ate {recipe.Name}.":"No portion left.";
                if(request.Action is ActionId.Prep or ActionId.Batch){
                    if(job==null&&kitchens.Count<32)kitchens.Add(block,job=new Kitchen());
                    notice=job?.Add(i,request.Action==ActionId.Batch?5:1)==true?
                        $"Queued {recipe.Name}.":"Queue limit reached.";
                }
            }
        }
        string status=job is {Count:>0}?$"{job.Count} queued · {Dish.Book[job.Current].Recipe.Name} · {job.State}":"Ready to cook";
        string stock=string.Join("   ",Crops.All.Select(c=>$"{c.Id} {Count(bag,d.Produce[c.Id]):0}"));
        string buff=hunger.Buff>0?$"   {hunger.Active} {hunger.Buff/60}:{hunger.Buff%60:00}":"";
        int[] servings=d.Meals.Select(m=>(int)Math.Min(9999,Count(bag,m))).ToArray();
        panel.Snapshot=new($"{stock}\n{status}\nHunger {hunger.Remaining}/100{buff}\n{notice}",
            revision,Enabled:true,Servings:servings,Cooking:job is {Count:>0});
    }
}
