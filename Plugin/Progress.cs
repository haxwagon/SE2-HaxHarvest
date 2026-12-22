using System.Text.Json;

namespace HaxHarvest;

internal enum Difficulty { Standard, Creative, Expedition }
internal enum Activity { Normal, Seated, Working }
internal enum Strain { Stock, Yield, Early, Saver, Nutrition, Hardy, Keeping, Adapted }
internal readonly record struct Lineage(Strain Trait,int Trials=0,int Credit=0,int Inherited=0,int Generation=0,int Vigor=0)
{
    internal const int Mask=254;
    internal bool Valid=>Enum.IsDefined(Trait)&&Trials is >=0 and <=3&&Credit is >=0 and <=400&&
        (Inherited&~Mask)==0&&(Inherited&(1<<(int)Trait))==0&&System.Numerics.BitOperations.PopCount((uint)Inherited)<=2&&
        Generation is >=0 and <=999&&Vigor is >=0 and <=5;
    internal Strain Active=>Trials>=3&&Credit>=300?Trait:Strain.Stock;
    internal bool Stable=>Active==Trait;
    internal int Rating=>Vigor==0?3:Vigor;
    internal int Genes=>Inherited|(Active==Strain.Stock?0:1<<(int)Active);
    internal bool Has(Strain trait)=>(Genes&(1<<(int)trait))!=0;
    internal Lineage Advance(decimal bonus)=>Stable?this:
        this with { Trials=Math.Min(3,Trials+1),Credit=Math.Min(400,Credit+100+(int)(100*bonus)) };
    internal string Name{
        get{
            int mask=Genes;
            var traits=string.Join(" + ",Genetics.Traits.Where(t=>(mask&(1<<(int)t))!=0));
            if(!Stable)traits+=(traits.Length==0?"":" + ")+$"{Trait} trial {Trials}/3";
            return (Generation>0?$"G{Generation} · ":"")+(traits.Length>0?traits:"Stock")+$" · vigor {Rating}/5";
        }
    }
}

internal sealed partial class Slot
{
    internal Lineage Line;
    internal int Grade=3;
    internal Guid Origin=Guid.NewGuid();
    internal int Tolerance=>Line.Has(Strain.Hardy)?Grace*2:Grace;
    internal int IceCost(int grams)=>(int)Math.Round(grams*(Line.Has(Strain.Saver)?.75m:1m)*(Line.Has(Strain.Yield)?1.2m:1m),MidpointRounding.AwayFromZero);
    internal int Period(CropSpec spec,double gravity){
        int minutes=spec.Seconds(site,gravity)/60;
        if(Line.Has(Strain.Adapted)&&site!=Site.Culture)minutes=Math.Min(minutes,spec.Minutes);
        decimal factor=(Line.Has(Strain.Early)?.8m:1m)*(Line.Has(Strain.Saver)?1.15m:1m)*(Line.Has(Strain.Hardy)?1.1m:1m);
        return (int)Math.Ceiling(minutes*factor*(1m-(Line.Rating-3)*.05m))*60;
    }
    internal void Evaluate(double gravity){
        bool upland=Current is Species.Oats or Species.Barley or Species.Radish or Species.Garlic;
        bool ideal=upland?gravity is >=.3 and <.7:gravity is >=.7 and <=1.3;
        int grade=site==Site.Bed?(ideal?4:2):site==Site.Culture||gravity<=.1?4:3;
        if(Line.Has(Strain.Adapted))grade=Math.Max(grade,3);
        Grade=Math.Clamp(grade-(Line.Has(Strain.Early)?1:0)+(Line.Has(Strain.Nutrition)?1:0)+
            (Line.Rating==5?1:Line.Rating<=2?-1:0)+(Care.Complete?1:0),1,5);
    }
}

internal sealed partial class Planting
{
    readonly record struct Cell(Species Seed,int Paid,decimal Fraction,int Dry,decimal Care,int Grade,Lineage Line,Guid Origin);
    internal string Encode(){
        // No pending clicks, live component references or inventory grants survive a load.
        var cells=Slots.Select(s=>new Cell(s.Current,s.Growth.Paid,s.Growth.Credit,s.Dry,s.Care.Done,s.Grade,s.Line,s.Origin));
        return "2|"+Locks()+"|"+JsonSerializer.Serialize(cells);
    }
    bool RestoreV2(string text){
        if(text.Length>4096)return false;
        var parts=text.Split('|',3);
        if(parts.Length!=3||parts[1].Contains('|'))return false;
        var restored=new Planting(Site,Slots.Length);
        if(!restored.Restore(parts[1]))return false;
        try{
            var cells=JsonSerializer.Deserialize<Cell[]>(parts[2]);
            if(cells?.Length!=Slots.Length)return false;
            for(int i=0;i<cells.Length;i++){
                var c=cells[i];
                var s=restored.Slots[i];
                if(c.Grade is <1 or >5||!c.Line.Valid||c.Origin==Guid.Empty||c.Dry<0||c.Dry>Slot.Grace*(c.Line.Has(Strain.Hardy)?2:1))return false;
                s.Origin=c.Origin;s.Grade=c.Grade;s.Line=c.Line;
                if(c.Seed==Species.Empty)continue;
                if(restored.Waiting(i)||!Crops.ById.TryGetValue(c.Seed,out var spec)||!spec.Fits(Site))return false;
                s.Start(c.Seed,c.Line);
                s.Growth.Restore(c.Paid,c.Fraction);
                s.Care.Resume(c.Care);
                s.Grade=c.Grade;s.Dry=c.Dry;s.Supplied=false;
            }
        }catch(Exception e) when(e is JsonException or ArgumentOutOfRangeException){return false;}
        restored.Slots.CopyTo(Slots,0);
        batches.Clear();batches.AddRange(restored.batches);
        return true;
    }
}

internal readonly record struct EffectState(Plate Active,int Left,int Escape,int Cooldown,int Healing=0,int Rest=0,decimal Pulse=0,bool UsedBottle=false);
internal sealed partial class MealEffect
{
    int healing,rest;
    decimal pulse;
    internal bool UsedBottle;
    internal void Damaged(){healing=0;pulse=0;}
    internal decimal EmergencyHeal(decimal current,decimal max){
        if(Current!=Benefit.Secondwind||current<=0||current>max){Damaged();return 0;}
        if(rest==0&&current<.25m*max){
            healing=12;rest=600;
            pulse=(max-current)*Bonus(Benefit.Secondwind)/12;
        }
        if(healing==0)return 0;
        healing--;
        return Math.Min(pulse,max-current);
    }
    internal EffectState Capture()=>new(active,Seconds,escape,cooldown,healing,rest,pulse,UsedBottle);
    internal bool Restore(EffectState state){
        if(state.Healing is <0 or >12||state.Rest is <0 or >600||state.Pulse is <0 or >100||state.Left is <0 or >86400||state.Escape is <0 or >6||state.Cooldown is <0 or >60||
           !Enum.IsDefined(state.Active.Role)||state.Active.Strength is <0 or >.50m||
           (state.Left>0&&state.Active.Role==Benefit.None))return false;
        healing=state.Healing;rest=state.Rest;pulse=state.Pulse;UsedBottle=state.UsedBottle;
        active=state.Left>0?state.Active:default;Seconds=state.Left;escape=state.Escape;cooldown=state.Cooldown;
        return true;
    }
}
internal sealed record Skill(decimal Credits,long[] Recent);
internal sealed record CookState(long Clock,int Reserve,decimal Fraction,Difficulty Mode,EffectState Effect,Dictionary<int,Skill> Mastery,decimal Stamina=60);
internal sealed partial class Appetite
{
    internal long Elapsed;
    internal decimal Stamina=60;
    internal void Exert(bool sprint){
        if(Mode==Difficulty.Creative){Stamina=60;return;}
        Stamina=Math.Clamp(Stamina+(sprint?-1/meal.Speed(Benefit.Runner):3*RecoveryRate),0,60);
    }
    internal Difficulty Mode;
    internal MealEffect Effect=>meal;
    readonly Dictionary<int,Skill> skills=new();
    internal decimal WorkRate=>Mode!=Difficulty.Creative&&Seconds==0?.85m:1;
    internal decimal RecoveryRate=>Mode==Difficulty.Creative?1:Seconds==0?.7m:Remaining<=15?.85m:1;
    internal int Credits(int index)=>(int)(skills.GetValueOrDefault(index)?.Credits??0);
    internal static string Rank(int credits)=>credits switch{<5=>"Novice",<15=>"Apprentice",<35=>"Line cook",<70=>"Chef",_=>"Master"};
    internal void Award(int index){
        if((uint)index>=Dish.Book.Length||!Dish.Book[index].Meal||Credits(index)>=70)return;
        var skill=skills.GetValueOrDefault(index)??new Skill(0,[]);
        var recent=skill.Recent.Where(t=>Elapsed-t<600).ToArray();
        if(recent.Length>=5)return;
        skills[index]=new(Math.Min(70,skill.Credits+meal.Speed(Benefit.Mentor)),[..recent,Elapsed]);
    }
    internal void Respawn(){Seconds=3000;Stamina=60;debit=0;meal.Restore(default);}
    internal CookState Capture()=>new(Elapsed,Seconds,debit,Mode,meal.Capture(),new(skills),Stamina);
    internal bool Restore(CookState state){
        if(state.Stamina is <0 or >60||state.Clock is <0 or >100000000000||state.Reserve is <0 or >6000||state.Fraction is <0 or >=1||
           !Enum.IsDefined(state.Mode)||state.Mastery==null||state.Mastery.Count>Dish.Book.Length||
           state.Mastery.Any(p=>(uint)p.Key>=Dish.Book.Length||p.Value is not { Credits:>=0 and <=70,Recent.Length:<=5 }||
               p.Value.Recent.Any(t=>t<0||t>state.Clock))||!meal.Restore(state.Effect))return false;
        Stamina=state.Stamina;Elapsed=state.Clock;Seconds=state.Reserve;debit=state.Fraction;Mode=state.Mode;
        skills.Clear();foreach(var entry in state.Mastery)skills.Add(entry.Key,entry.Value);
        return true;
    }
    internal string Summary=>$"{Mode} · Food {Remaining}/100"+(Stamina<60?$" · Stamina {Stamina*100/60:0}%":"")+(Mode!=Difficulty.Creative&&Remaining<=35?" · Eat soon":"")+
        (Buff>0?$"\n{Active} · {meal.Bonus(Active):0.##%} · {Buff/60}:{Buff%60:00}":"");
}

internal sealed record WorkState(int[] Orders,decimal Work,int Credits,int Target=-1,bool Auto=false,decimal Recovery=0);
internal sealed partial class Kitchen
{
    internal int StartedWith=-1;
    internal int Target=-1;
    internal decimal Recovered;
    internal bool Automatic;
    internal void SetTarget(int id)=>Target=id==Target?-1:id;
    internal void Refill(int count){
        if(count<5&&Target>=0&&orders.Count==0&&Add(Target,1))Automatic=true;
    }
    internal WorkState Capture()=>new(orders.ToArray(),progress,StartedWith,Target,Automatic,Recovered);
    internal bool Restore(WorkState state,Station station){
        if(state.Orders is not {Length:<=Capacity}||state.Orders.Any(i=>(uint)i>=Dish.Book.Length||!Dish.Book[i].CanMake(station))||
           state.Work<0||state.Work>(state.Orders.Length==0?0:Dish.Book[state.Orders[0]].Work)||
           state.Target!= -1&&((uint)state.Target>=Dish.Book.Length||!Dish.Book[state.Target].CanMake(station))||
           state.Recovery is <0 or >=1||state.Credits is <-1 or >70)return false;
        Clear();
        foreach(int i in state.Orders)orders.Enqueue(i);
        progress=state.Work;StartedWith=state.Credits;Target=state.Target;Automatic=state.Auto;Recovered=state.Recovery;
        return true;
    }
}
