using Keen.Game2.Simulation.WorldObjects.CubeBlocks;
using Keen.Game2.Simulation.WorldObjects.Items;
using Keen.VRage.Core.Game.Components;
using Keen.VRage.Core.Game.Systems;
using Keen.VRage.DCS.Components;
using Keen.VRage.DCS.Accessors;
using Keen.VRage.Multiplayer.SecureIds;

namespace HaxHarvest.Game;

internal sealed partial class FarmServer
{
    readonly Dictionary<CubeBlockComponent,Kitchen> kitchens=new();
    readonly Queue<CubeBlockComponent> stationQueue=new();
    int pendingStations;
    static readonly Dictionary<Guid,Dish> outputs=Dish.Book.ToDictionary(d=>d.Item);
    LampSignal Stored(InventoryComponent bag,Station station){
        bool stale=false;
        foreach(var stack in bag.Items){
            var def=stack.Definition;
            if(!outputs.TryGetValue(def.Guid,out var dish)||
               !(station==Station.Dispenser?dish.Meal:dish.CanMake(station)))continue;
            if(Fresh(bag,def)>0)return new(Lamp.Ready);
            stale=true;
        }
        return new(stale?Lamp.Blocked:Lamp.Idle);
    }
    void RunKitchens(Channel link,Items d,Selection? panel,bool second)
    {
        var server=link.Server;
        if(second)pendingStations=stationQueue.Count;
        if(pendingStations==0)return;
        long started=System.Diagnostics.Stopwatch.GetTimestamp();
        var ids=server.SessionComponents.Components.OfType<SinglePlayerSecureEntityIdsSessionComponent>().SingleOrDefault();
        var attending=panel==null?null:ids?.TryGetEntity(panel.Id,null);
        for(int n=0;n<12&&pendingStations>0;n++){
            if(n>0&&System.Diagnostics.Stopwatch.GetElapsedTime(started).TotalMilliseconds>=1.5)break;
            pendingStations--;
            var block=stationQueue.Dequeue();
            var job=kitchens[block];
            if(!Valid(server,block)){kitchens.Remove(block);cooling.Remove(block);labs.Remove(block);continue;}
            stationQueue.Enqueue(block);
            void Show(LampSignal signal){
                // Spoiled stock can light the warning lamp without a blocked recipe.
                bool queued=job.Count!=0||labs.TryGetValue(block,out var pending)&&pending.Jobs.Count!=0;
                BlockEvents.Publish(block.Entity,queued,signal.Mode);
                Indicator.Publish(link,block,new([],Signal:signal));
            }
            var station=Content.Stations[block.Definition.Guid];
            var fault=Check(server,block,out var bag);
            if(cooling.TryGetValue(block,out int hold)){
                if(fault!=null&&fault!=PowerOut&&fault!=ConveyorOut){Show(default);continue;}
                int remaining=fault==PowerOut?Math.Max(0,hold-1):Kitchen.Backup(Content.Compact.Contains(block.Definition.Guid));
                cooling[block]=remaining;
                Show(LampSignal.Cooling(remaining,Kitchen.Backup(Content.Compact.Contains(block.Definition.Guid)),fault!=PowerOut));
                var locker=block.Entity.Components.OfType<InventoryComponent>().FirstOrDefault();
                if(locker!=null){
                    var store=FarmProfiles.Food(block.Entity);
                    store.Age(locker.Definition.Guid,hunger.Elapsed,remaining>0);
                    FarmProfiles.Flush(block.Entity);
                    if(remaining!=hold)FarmProfiles.StationState(block.Entity,job,remaining);
                }
                continue;
            }
            if(fault!=null||Player==null){
                Show(fault==ConveyorOut?new(Lamp.Blocked):default);
                continue;
            }
            if(labs.TryGetValue(block,out var lab)){
                Show(RunLab(block,bag,lab,d));
                continue;
            }
            if(job.Target>=0)job.Refill(Fresh(bag,d.Meals[job.Target]));
            if(job.Count==0){Show(Stored(bag,station));continue;}
            bool attended=attending==block.Entity;
            var pace=attended?hunger.CookRate:1m;
            if(attended&&Dish.Book[job.Current].Machine==Station.Dryer)pace*=hunger.Effect.Speed(Benefit.Quartermaster);
            job.Second(pace*Kitchen.Rate(Content.Compact.Contains(block.Definition.Guid)),id=>Fresh(bag,d.Produce[id]),
                index=>Finish(block,bag,job,index,d,attended),Count(bag,d.Ice),hunger.Credits);
            Show(job.Count==0?new(Lamp.Ready):job.Signal);
            FarmProfiles.StationState(block.Entity,job,0);
        }
    }

    bool Finish(CubeBlockComponent block,InventoryComponent bag,Kitchen job,int index,Items d,bool attending)
    {
        var recipe=Dish.Book[index];
        var points=new Quality();
        foreach(var (id,n) in recipe.Cost){
            if(id==Species.DeadMatter)continue;
            int remaining=n;
            foreach(var lot in Lots(bag,d.Produce[id]).Where(l=>!l.Spoiled)){
                int used=Math.Min(lot.Units,remaining);
                points=points.Add(lot.Quality,used);
                remaining-=used;
                if(remaining==0)break;
            }
            if(remaining>0)return false;
        }
        decimal ice=recipe.IceGrams/1000m;
        if(ice>0&&!Take(bag,d.Ice,ice))return false;
        int units=1;
        if(recipe.Machine==Station.Recycler&&attending&&job.Recovered+hunger.Effect.Bonus(Benefit.Recycler)>=1)units++;
        bool delivered=Kitchen.TryDeliver(recipe,()=>Give(bag,d.Meals[index],units),()=>Take(bag,d.Meals[index],units),
            (id,n)=>Take(bag,d.Produce[id],n),(id,n)=>Give(bag,d.Produce[id],n));
        if(!delivered){
            if(ice>0&&!ReturnIce(bag,d.Ice,ice))throw new InvalidOperationException("Unable to refund process ice.");
            return false;
        }
        foreach(var (id,n) in recipe.Cost)Forget(bag,d.Produce[id],n);
        if(recipe.Machine==Station.Recycler&&attending)
            job.Recovered+=hunger.Effect.Bonus(Benefit.Recycler)-(units-1);
        Record(bag,recipe.Item,units,points,job.Automatic?0:job.StartedWith);
        if(!job.Automatic&&recipe.Meal){hunger.Award(index);if(Player!=null)FarmProfiles.Player(Player,hunger.Capture());}
        return true;
    }
    static bool ReturnIce(InventoryComponent bag,ItemDefinition ice,decimal kg)=>
        (decimal)bag.AddItemByDef(ice,null,(Keen.VRage.Library.Mathematics.FixedPoint)kg,false)==kg;

    string Eat(InventoryComponent? bag,Items d,int i){
        if(bag==null||(uint)i>=Dish.Book.Length||!Dish.Book[i].Meal)return "Choose a prepared meal.";
        var def=d.Meals[i];
        var first=Lots(bag,def).Where(l=>!l.Spoiled).MinBy(l=>l.Left);
        if(first==null)return "No fresh serving left.";
        var recipe=Dish.Book[i].Recipe;
        var plate=recipe.Prepare(first.Credits,first.Quality.Grade);
        if(!Take(bag,def,1))return "Serving moved. Choose another.";
        FarmProfiles.Food(bag.Entity).UseServing(first);
        FarmProfiles.Flush(bag.Entity);
        hunger.Consume(plate);
        return $"Ate {recipe.Name} · {Dish.Effects[plate.Role]} {plate.Strength:0.##%}.";
    }

    string Propagate(InventoryComponent bag,Items d,int key){
        var id=(Species)key;
        if(!Crops.ById.TryGetValue(id,out var spec))return "Select a variety.";
        var item=d.Produce[id];
        var stock=Lots(bag,item).Where(l=>!l.Spoiled).ToArray();
        if(stock.Sum(l=>l.Units)<2)return $"Load two fresh {spec.Name}.";
        var line=stock[0].Seed;
        if(!line.Stable||stock[0].Units<2 && stock[1].Seed!=line)return "Use two matching stable samples or choose parents in a genetics lab.";
        if(!Give(bag,d.Seeds[id],1))return "Make room for a cartridge.";
        if(!Take(bag,item,2)){
            Take(bag,d.Seeds[id],1);return "Produce moved.";
        }
        Forget(bag,item,2);
        Record(bag,spec.Seed,1,default,seed:line);
        return $"{spec.Name} · {line.Name} cartridge ready.";
    }

    void ShowKitchen(CubeBlockComponent block,InventoryComponent bag,Selection panel,CommandTicket? request,Items d,bool group=false)
    {
        var job=kitchens[block];
        var station=Content.Stations[block.Definition.Guid];
        bool compact=Content.Compact.Contains(block.Definition.Guid);
        var suit=SuitBag();
        if(request!=null){
            revision++;
            int i=request.Slot;
            if(request.Action==ActionId.Cancel){
                job.Clear();notice="Orders and target cleared. Unused ingredients stay here.";
            }else if(request.Action==ActionId.Mode){
                if(request.Choice==(int)Difficulty.Creative&&creativeWorld)hunger.Mode=Difficulty.Creative;
                else if(request.Choice==(int)Difficulty.Standard)hunger.Mode=Difficulty.Standard;
                else if(request.Choice==(int)Difficulty.Expedition)hunger.Mode=Difficulty.Expedition;
                notice=hunger.Mode==Difficulty.Creative?"Hunger paused.":"Hunger enabled.";
            }else if(request.Action==ActionId.Reclaim){
                notice=Compost(bag,d.Produce[Species.DeadMatter])??"No expired food here.";
            }else if(station==Station.Prep&&request.Action==ActionId.Propagate){
                notice=Propagate(bag,d,i);
            }else if((uint)i<Dish.Book.Length){
                var dish=Dish.Book[i];
                if(request.Action is ActionId.Eat or ActionId.EatSuit)
                    notice=Eat(request.Action==ActionId.Eat?bag:suit,d,i);
                else if(dish.CanMake(station)){
                    if(request.Action==ActionId.Stock){
                        if((job.Target==i)!=(request.Choice==1))job.SetTarget(i);
                        notice=job.Target==i?"Restock to five here · novice quality, no XP.":
                            job.Target<0?"Auto production off.":"Still restocking "+Dish.Book[job.Target].Recipe.Name;
                    }else if(request.Action is ActionId.Prep or ActionId.Batch)
                        notice=job.Add(i,request.Action==ActionId.Batch?5:1)?$"Queued {dish.Recipe.Name}.":"Queue limit reached.";
                }
            }
            FarmProfiles.StationState(block.Entity,job,cooling.GetValueOrDefault(block));
        }
        if(group)return;
        string status=job.Count>0?$"{job.Count} queued · {Dish.Book[job.Current].Recipe.Name} · {job.State}":"Ready";
        if(job.Target>=0)status+=$"\nKeep 5 · {Dish.Book[job.Target].Recipe.Name}";
        if(station==Station.Locker)status=$"Chilled · {bag.Definition.MaxStacks} stacks · ¼ speed except rations · {Kitchen.Backup(compact)/60} min backup";
        else if(station==Station.Dispenser)status=$"Load prepared meals · {bag.Definition.MaxStacks} stacks. Soonest expiry first.";
        else if(compact)status=$"{bag.Definition.MaxStacks} stacks · "+status;
        var rows=new List<RecipeRow>();
        var expiration=new Dictionary<int,int>();
        var counts=new Dictionary<Species,int>();
        int Available(Species key){
            if(!counts.TryGetValue(key,out int n))counts[key]=n=Fresh(bag,d.Produce[key]);
            return n;
        }
        string[]? seeds=null;
        if(station==Station.Prep)seeds=Crops.All.Select(s=>$"{s.Name} · {Available(s.Id)}").ToArray();
        var present=new HashSet<Guid>();
        foreach(var stack in bag.Items)present.Add(stack.Definition.Guid);
        if(suit!=null)foreach(var stack in suit.Items)present.Add(stack.Definition.Guid);
        decimal ice=Count(bag,d.Ice);
        for(int i=0;i<Dish.Book.Length;i++){
            var dish=Dish.Book[i];
            bool cook=dish.CanMake(station);
            if(!cook&&!present.Contains(dish.Item))continue;
            var def=d.Meals[i];
            var here=present.Contains(dish.Item)?Lots(bag,def).ToArray():[];
            var carried=suit!=null&&dish.Meal&&present.Contains(dish.Item)?Lots(suit,def).ToArray():[];
            var fresh=here.Where(l=>!l.Spoiled).OrderBy(l=>l.Left).ToArray();
            if(fresh.Length>0)expiration[i]=fresh[0].Left;
            int portions=fresh.Sum(l=>l.Units),onSuit=carried.Where(l=>!l.Spoiled).Sum(l=>l.Units);
            if(!cook&&here.Length==0&&onSuit==0)continue;
            var missing=new List<string>();
            if(cook){
                foreach(var (key,n) in dish.Cost)
                    if(Available(key)<n)missing.Add($"{n-Available(key)} {Dish.Name(key)}");
                if(dish.IceGrams>ice*1000)missing.Add($"{dish.IceGrams/1000m-ice:0.###} kg ice");
            }
            int seconds=(int)(dish.Work/Kitchen.Rate(compact));
            string time=seconds%60==0?$"{seconds/60} min":$"{seconds/60}:{seconds%60:00}";
            string details=cook?$"Processing time · {time}":"";
            int xp=hunger.Credits(i);
            if(dish.Meal){
                var bonus=dish.Recipe.Prepare(xp,3);
                details=dish.Recipe.Summary+"\n"+details;
                if(cook)details+=$"\n{Appetite.Rank(xp)} · {xp}/70 XP · {dish.Effect} {bonus.Strength:0.##%} at grade 3";
                details+=$"\n{Dish.Help[dish.Recipe.Role]}";
                details+=$"\n+{dish.Recipe.Food} food · {Math.Max(0,hunger.Remaining+dish.Recipe.Food-100)} excess";
            }
            foreach(var (lot,label) in new[]{(fresh.FirstOrDefault(),"Here"),(carried.Where(l=>!l.Spoiled).MinBy(l=>l.Left),"Suit")}){
                if(lot==null)continue;
                int minutes=(int)Math.Ceiling(lot.Left/240m);
                string age=lot.Left<0?"Keeps":$"{lot.TimeLeft()} ambient"+(minutes<=Shelf[dish.Item]/4?" · Use soon":"");
                details+=$"\n{label} · grade {lot.Quality.Grade} · {age}";
                if(dish.Meal){
                    var meal=dish.Recipe.Prepare(lot.Credits,lot.Quality.Grade);
                    details+=$"\n{dish.Effect} {meal.Strength:0.##%} · {meal.Seconds/60m:0.#} min";
                }
            }
            if(here.Any(l=>l.Spoiled))details+="\nExpired portions · reclaim as compost";
            rows.Add(new(i,dish.Recipe.Name,details.Trim(),cook,missing.Count==0,portions,onSuit,string.Join(", ",missing)));
        }
        if(station is Station.Dispenser or Station.Locker)rows=rows.OrderBy(r=>expiration.GetValueOrDefault(r.Index,int.MaxValue)).ToList();
        var raw=bag.Items.ToArray().Where(s=>Crops.All.Any(c=>c.Produce==s.Definition.Guid)).Select(s=>s.Definition).Distinct().ToArray();
        if(raw.Length>0){
            var lots=raw.SelectMany(x=>Lots(bag,x)).OrderBy(l=>l.Left).ToArray();
            if(lots.FirstOrDefault() is {} first){
                var crop=Crops.All.First(c=>c.Produce==first.Key);
                status+=$"\n{crop.Name} · grade {first.Quality.Grade} · "+(first.Spoiled?"expired":$"{Math.Ceiling(first.Left/240m)} min ambient");
            }
        }
        FarmProfiles.Flush(bag.Entity);
        panel.Snapshot=new($"{hunger.Summary}\n{status}\n{notice}",revision,Enabled:true,Cooking:job.Count>0||job.Target>=0,
            Machine:station,Recipes:rows.ToArray(),Seeds:seeds,CanChangeMode:true,Compact:compact,Target:job.Target,Hunger:hunger.Mode,Creative:creativeWorld);
    }
}
