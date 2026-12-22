using System.Text.Json;
using V=System.Numerics.Vector3;
using HaxHarvest;
using HaxHarvest.Game;

static class Expansion
{
    static void Check(bool pass,string message){
        if(!pass)throw new InvalidOperationException(message);
    }
    static T Reload<T>(T data)=>JsonSerializer.Deserialize<T>(JsonSerializer.Serialize(data))!;
    public static void Run(){
        LogisticsOffers.Open();
        var keys=new HashSet<string>();
        (Guid[] In,Guid[] Out,string Slot,bool Storage) Offer(Guid block,Guid inventory=default){
            string key=$"SE2.Logistics.v1/{block:N}/{inventory:N}";
            keys.Add(key);
            return ((Guid[],Guid[],string,bool))AppContext.GetData(key)!;
        }
        foreach(var (id,bins) in Content.Bins){
            var valid=Crops.All.Where(c=>c.Fits(Content.SiteOf(id))).ToArray();
            var names=new HashSet<string>();
            foreach(var feed in bins.Feeds){
                var offerData=Offer(id,feed);
                Check(names.Add(offerData.Slot) && offerData.In.ToHashSet().SetEquals(valid.Select(c=>c.Seed)) && offerData.Out.Length==0,"seed offer");
            }
            var output=Offer(id,bins.Harvest);
            Check(names.Add(output.Slot) && output.In.Length==0 && output.Out.ToHashSet().SetEquals(valid.Select(c=>c.Produce).Append(Content.DeadPlantMatter)),"output offer");
        }
        foreach(var id in new[]{Content.Processor,Content.Large})
            Check(Offer(id).In.SequenceEqual([Content.Ice]) && Offer(id).Out.Length==0,"pump directions");
        foreach(var (id,station) in Content.Stations){
            var offerData=Offer(id);
            Check(offerData.In.Length>0 && offerData.Storage==(station==Station.Locker),"station logistics "+station);
            foreach(var recipe in Dish.Book.Where(d=>d.CanMake(station)))
                Check(offerData.Out.Contains(recipe.Item) && (recipe.IceGrams==0 || offerData.In.Contains(Content.Ice)),"recipe offer");
            if(station==Station.Dispenser)Check(offerData.In.ToHashSet().SetEquals(Dish.Book.Where(d=>d.Meal).Select(d=>d.Item)),"dispenser meals");
        }
        LogisticsOffers.Close();
        Check(keys.Count==40 && keys.All(k=>AppContext.GetData(k)==null),"session logistics cleanup");
        Console.WriteLine("PASS optional logistics offers · 25 blocks / 40 inventories");
        Check(Crops.All.Count()==56&&Dish.Book.Length==191,"catalog size");
        foreach(var crop in Crops.All)
        foreach(var site in Enum.GetValues<Site>().Where(crop.Fits))
        foreach(var trait in Enum.GetValues<Strain>()){
            var line=new Lineage(trait,3,300);
            var bed=new Planting(site);
            var cell=bed.Slots[0];
            cell.Start(crop.Id,line);
            cell.Evaluate(.8);
            cell.Care.Resume(1225.5m);
            cell.Growth.Meter(cell.Growth.Demand(13.25m));
            cell.Dry=901;
            var copy=new Planting(site);
            var saved=bed.Encode();
            Check(copy.Restore(saved)&&copy.Encode()==saved,$"round trip {crop.Name} {site} {trait}");
            var after=copy.Slots[0];
            Check(!after.Supplied&&after.Growth.Paid==13&&after.Growth.Credit==.25m&&after.Line.Active==trait&&
                after.Origin==cell.Origin&&after.Grade==cell.Grade&&after.Dry==901&&after.Care.Done==1225.5m,"plot recovery");
            Check(!copy.Restore(saved[..^3])&&copy.Encode()==saved,"corrupt profile was accepted or damaged state");
            after.Growth.Meter(after.Growth.Demand(after.Growth.Cycle));
            Check(!copy.Harvest(0,(_,_)=>false)&&after.Growth.Ripe,"blocked harvest");
            Check(copy.Harvest(0,(id,n)=>id==crop.Id&&n>0)&&copy.Waiting(0),"harvest gate");
            Check(bed.Restore(copy.Encode())&&bed.Waiting(0)&&bed.Slots[0].Current==Species.Empty,"delivery lock");
        }
        var trial=new Lineage(Strain.Saver);
        for(int i=1;i<=3;i++){
            trial=trial.Advance(.4m);
            Check(trial.Active==(i<3?Strain.Stock:Strain.Saver),"trial minimum");
        }
        Console.WriteLine("All eligible crop, strain, interrupted growth and manual collection cases passed.");

        var a=new Pantry();var b=new Pantry();
        Guid raw=Guid.NewGuid(),src=Guid.NewGuid(),dst=Guid.NewGuid();
        Lot first=new(src,raw,5,new(2,1),0,100,240);
        var second=first with{Quality=new(5,1),Credits=70,Source=Guid.NewGuid(),Units=3};
        a.Add(first);a.Add(second);
        b.Add(first with{Bin=dst,Units=2});
        a.Transfer(src,raw,2,b,dst,5,1);
        Check(a.Capture().SequenceEqual([first,second with{Units=1}]),"selected second stack");
        var moved=b.Capture();
        Check(moved.Length==3&&moved[1]==second with{Bin=dst,Units=2}&&moved[0].Units==1&&moved[2].Units==1,"insert between lots");
        Check(a.Restore(Reload(moved))&&!a.Restore([first with{Left= -2}]),"reject damaged pantry");
        a.Age(dst,160,true);a.Age(dst,100,false);
        Check(a.Capture().All(l=>l.Left==180),"refrigeration and clock rewind");
        a.Age(dst,205,false);
        Check(a.Capture().All(l=>l.Spoiled)&&!a.Remove(dst,raw,2,freshOnly:true).Any(),"expiry");
        Check(a.Remove(dst,raw,3,spoiledOnly:true).Sum(l=>l.Units)==3,"compost amount");
        var portions=new Pantry();
        portions.Add(first);
        portions.Add(second with{Left=30});
        portions.UseServing(portions.Find(src,raw).MinBy(p=>p.Left)!);
        Check(portions.Capture().SequenceEqual([first,second with{Units=2,Left=30}]),"soonest expiry first");
        var bulk=new Pantry();
        for(int i=0;i<1200;i++)bulk.Add(first with{Units=1,Left=i,Credits=i%71});
        var data=bulk.Capture();
        Check(data.Length<=448&&data.Sum(x=>x.Units)==1200&&data[0].Spoiled&&
              JsonSerializer.SerializeToUtf8Bytes(data).Length<160000&&bulk.Restore(Reload(data)),"bounded food save");
        Console.WriteLine("Stack identity, partial moves, freshness, chilling, expiry and recovery passed.");

        foreach(var (dish,id) in Dish.Book.Select((d,i)=>(d,i))){
            var machine=new Kitchen();
            Check(machine.Add(id,1),"enqueue "+id);
            int stock(Species s)=>dish.Cost.Where(c=>c.Id==s).Sum(c=>c.Count);
            if(dish.IceGrams>0)machine.Second(dish.Work,stock,_=>throw new Exception("missing ice"),0);
            machine.Second(1,stock,_=>false,100,_=>45);
            var job=Reload(machine.Capture());
            Check(machine.Restore(job,dish.Machine)&&machine.StartedWith==45&&machine.Current==id,"queue recovery "+id);
            machine.Second(dish.Work,stock,_=>false,100,_=>70);
            Check(machine.Count==1&&machine.StartedWith==45,"full output lost order");
            machine.Second(1,stock,i=>i==id,100);
            Check(machine.Count==0,"delivery "+id);
            machine.SetTarget(id);machine.Refill(5);
            Check(machine.Count==0,"overproduction");
            machine.Refill(4);
            machine.Second(1,stock,_=>false,100,_=>70);
            Check(machine.Automatic&&machine.StartedWith==0&&machine.Count==1,"automation XP");
            if(!dish.Meal)continue;
            var best=dish.Recipe.Prepare(70,5);
            var effect=new MealEffect();
            effect.Replace(best);
            Check(new MealEffect().Restore(Reload(effect.Capture())),"master meal "+id);
        }
        Console.WriteLine("All 191 recipes, ice, queue restore, full outputs, automatic refill and plating passed.");
        var special=Dish.Book.Single(d=>d.Recipe.Name=="Space-ghetti and Meepballs");
        var master=special.Recipe.Prepare(70,5);
        Check(master is {Strength:.50m,Seconds:2700,Role:Benefit.Builder},"master strength and duration");
        var effects=new MealEffect();
        effects.Replace(master with{Seconds=35,Strength=.08m});
        effects.Replace(master with{Seconds=5});
        Check(effects.Seconds==5,"stronger buff cannot inherit weaker duration");
        foreach(var dish in Dish.Book.Where(d=>d.Meal)){
            var r=dish.Recipe;
            int full=checked(r.ShelfMinutes*240);
            var lot=first with{Key=dish.Item,Left=full,Last=0};
            var storage=new Pantry();
            Check(storage.Restore(Reload(new[]{lot})),r.Name+" long shelf restore");
            var reloaded=storage.Capture().Single();
            Check(!reloaded.Age(full/4-1).Spoiled&&reloaded.Age(full/4).Spoiled,"ambient expiry "+r.Name);
            int cold=r.Type==MealType.Ration?full/4:full;
            Check(!reloaded.Age(cold-1,true).Spoiled&&reloaded.Age(cold,true).Spoiled,"chilled expiry "+r.Name);
            var legacy=lot with{Left=(dish.Machine==Station.Dryer?480:60)*120};
            Check(storage.Restore([legacy],legacyCutoff:0)&&storage.Capture().Single().Left==full/2,"legacy half-used meal");
            Check(storage.Restore(storage.Capture())&&storage.Capture().Single().Left==full/2,"no double upgrade");
            Check((lot with{Left=0}).Upgrade(0).Spoiled,"no spoiled revival");
            int oldLife=(dish.Machine==Station.Dryer?480:60)*60;
            var stale=legacy with{Left=oldLife*4};
            Check(storage.Restore([stale],legacyCutoff:oldLife+1800)&&storage.Capture().Single().Spoiled,"unobserved expiry");
            var half=stale.Upgrade(oldLife/2);
            Check(half.Left==full/2&&half.Age(oldLife/2+60).Left==full/2-240,"separate old and new aging");
            Check(stale.Upgrade(oldLife*2,true).Left==full/2,"previously chilled ration");
        }
        Console.WriteLine("Fixed meal storage, 24-month rations, refrigeration and save migration passed.");
        var chef=new Appetite();
        for(int round=0;round<14;round++){
            for(int i=0;i<8;i++)chef.Award(0);
            var saved=Reload(chef.Capture());
            chef=new Appetite();
            Check(chef.Restore(saved),"save chef");
            chef.Award(0);
            Check(chef.Credits(0)==5*(round+1)&&chef.Credits(1)==0,"credit cap across reload");
            for(int i=0;i<600;i++)chef.Second();
        }
        Check(chef.WorkRate<1&&chef.Seconds==0&&Appetite.Rank(chef.Credits(0))=="Master","master and hungry");
        chef.Respawn();
        Check(chef.Credits(0)==70&&chef.Buff==0,"respawn retains skill");
        foreach(var (mode,activity,loss) in new[]{(Difficulty.Creative,Activity.Working,0),(Difficulty.Standard,Activity.Seated,60),
            (Difficulty.Standard,Activity.Working,150),(Difficulty.Expedition,Activity.Normal,125)}){
            chef=new Appetite{Mode=mode};
            for(int i=0;i<100;i++)chef.Second(activity);
            Check(chef.Seconds==6000-loss,"activity "+mode);
        }
        var probe=new FeltWeight();
        var pull=new V(0,-9.81f,0);
        for(int i=0;i<22;i++)probe.Sample(i,pull,i*.5f*pull,V.UnitY,false);
        Check(probe.OrbitOk&&probe.G<.001&&!probe.BedOk,"orbit cancels gravity");
        probe.Reset();
        for(int i=0;i<22;i++)probe.Sample(i,pull,i*pull,V.UnitY,false,scale:2);
        Check(probe.OrbitOk&&probe.G<.001,"scaled SE2 free fall");
        probe.Sample(22,pull,V.Zero,V.UnitY,false,scale:float.NaN);
        Check(!probe.Ready,"invalid physics multiplier");
        probe.Reset();
        for(int i=0;i<22;i++)probe.Sample(i,pull,V.Zero,V.UnitY,true);
        Check(probe.BedOk&&!probe.OrbitOk,"stationary surface");
        for(int i=22;i<44;i++)probe.Sample(i,pull,V.Zero,V.Normalize(V.UnitX+V.UnitY),true);
        Check(!probe.BedOk&&Math.Abs(probe.Slope-45)<.01,"tilted garden");
        for(int i=44;i<87;i++)probe.Sample(i,pull,V.Zero,-V.UnitY,true);
        Check(!probe.BedOk,"upside down garden");
        probe.Reset();
        for(int i=0;i<20;i++)probe.Sample(i,V.Zero,-pull*i*.5f,V.UnitY,true);
        Check(probe.BedOk,"sustained acceleration");
        probe.Reset();
        for(int i=0;i<30;i++){
            float theta=.15f*i;
            V outward=new(MathF.Cos(theta),MathF.Sin(theta),0);
            probe.Sample(i,V.Zero,30*V.Cross(V.UnitZ,outward),-outward,true);
        }
        Check(probe.BedOk&&probe.G>.9&&probe.Slope<5,"rotating garden");
        probe.Reset();
        for(int i=0;i<30;i++){
            float theta=1.1f*i;
            V outward=new(MathF.Cos(theta),MathF.Sin(theta),0);
            probe.Sample(i,V.Zero,4.4f*V.Cross(V.UnitZ,outward),-outward,true);
        }
        Check(probe.BedOk&&probe.Slope<.1,"fast spin uses midpoint normal");
        probe.Sample(30,V.Zero,V.Zero,V.UnitY,true,true);
        Check(!probe.Ready,"teleport");
        probe.Sample(31,V.Zero,new V(float.NaN),V.UnitY,false);
        Check(!probe.Ready,"bad measurement");
        probe.Reset();
        for(int i=0;i<=9;i++)probe.Sample(i,V.Zero,V.Zero,V.UnitY,false);
        for(int i=10;i<39;i++)probe.Sample(i,pull,V.Zero,V.UnitY,false);
        Check(!probe.Settled&&!probe.OrbitOk&&probe.RateGravity<=.1,"brief transition");
        for(int i=39;i<=72;i++)probe.Sample(i,pull,V.Zero,V.UnitY,false);
        Check(probe.Settled&&probe.RateGravity>.95,"stable transition");
        Console.WriteLine("Free fall, stationary ground, slope, thrust, rotation, teleport and band stability passed.");
        var farm=Enumerable.Range(0,500).Select(_=>new Plot(1000)).ToArray();
        foreach(var plant in farm)plant.Sow();
        var requests=farm.Select(p=>(p,1m)).ToList();
        int grams=0;
        for(int t=0;t<60;t++)Circulation.Feed(requests,5,50000,n=>{grams+=n;return n;});
        Check(grams==farm.Sum(p=>p.Paid)&&grams<=10000&&farm.All(p=>p.Paid>=19),"500 plots under load");
        Console.WriteLine("Mastery, rolling cap, hunger modes, respawn and 500-plot circulation passed.");
    }
}
