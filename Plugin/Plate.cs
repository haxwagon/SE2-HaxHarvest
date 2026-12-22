namespace HaxHarvest;

// Calculate at preparation time. The consumer's rank cannot change a traded plate.
internal readonly record struct Plate(Benefit Role,int Food,decimal Strength,int Seconds);
internal enum MealType { None, Ration, Fresh, Gourmet }
internal enum FarmOrigin { Either, Surface, Space, Both }
internal readonly record struct Recipe(string Name,Benefit Role,int Food,int Minutes,int Base,int Master,
    MealType Type=MealType.None,int Days=0,FarmOrigin Origin=FarmOrigin.Either)
{
    internal int ShelfMinutes=>checked(Days*24*60);
    internal string TypeName=>Type switch{MealType.Ration=>"Space ration",MealType.Fresh=>"Fresh meal",MealType.Gourmet=>"Gourmet meal",_=>"Ingredient"};
    internal string Supply=>Origin switch{FarmOrigin.Both=>"Both farms",FarmOrigin.Space=>"Space farm",FarmOrigin.Surface=>"Surface farm",_=>"Either farm"};
    internal string Storage=>Type==MealType.Ration?$"{Days/30} months":Days==1?"1 day":$"{Days} days";
    internal string Summary=>$"{TypeName} · {Supply} · {Storage} ambient";
    internal int MaxMinutes=>Type switch{MealType.Ration=>20,MealType.Fresh=>30,MealType.Gourmet=>45,_=>0};
    static readonly decimal[] Power=[0,3m/16,7m/16,11m/16,1];
    static readonly decimal[] Quality=[.8m,.9m,1,1.1m,1.25m];
    static readonly decimal[] Duration=[1,1.1m,1.2m,1.35m,1.5m];

    internal Plate Prepare(int credits,int grade)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(credits);
        if(grade is <1 or >5)throw new ArgumentOutOfRangeException(nameof(grade));
        int rank=credits switch { <5=>0,<15=>1,<35=>2,<70=>3,_=>4 };
        decimal pct=Math.Round((Base+(Master-Base)*Power[rank])*Quality[grade-1],2,MidpointRounding.AwayFromZero);
        decimal span=(Duration[rank]-1)*1.6m+(grade-3)*.1m;
        int tenths=(int)Math.Round((Minutes+(MaxMinutes-Minutes)*span)*10,MidpointRounding.AwayFromZero);
        return new Plate(Role,Food,pct/100,tenths*6);
    }
}

// Personal effects never change shared game definitions.
internal enum Impact { Other,SmallArms,Blast,ShipWeapon,Fall }
internal sealed partial class MealEffect
{
    internal int Seconds {get;private set;}
    int escape,cooldown;
    Plate active;
    internal Benefit Current=>active.Role;
    internal void Replace(Plate next)
    {
        if(next.Seconds<=0||next.Strength is <0 or >.50m||next.Role==Benefit.None)
            throw new ArgumentOutOfRangeException(nameof(next));
        if(next.Role!=active.Role){escape=0;Damaged();}
        UsedBottle=false;
        Seconds=next.Role==active.Role&&next.Strength==active.Strength?Math.Max(Seconds,next.Seconds):next.Seconds;
        active=next;
    }
    internal void Second()
    {
        if(Seconds>0&&--Seconds==0)active=default;
        if(cooldown>0)cooldown--;
        if(rest>0)rest--;
        if(escape>0)escape--;
    }
    internal decimal Bonus(Benefit role)=>active.Role==role?active.Strength:0;
    internal decimal Speed(Benefit role)=>1+Bonus(role);
    internal decimal ReloadTime(decimal seconds)=>seconds/Speed(Benefit.Boarder);
    internal decimal RecoilTime(decimal seconds)=>seconds/Speed(Benefit.Sentinel);
    internal decimal DrawTime(decimal seconds)=>seconds/Speed(Benefit.Skirmisher);
    internal decimal Damage(decimal incoming,Impact source)=>incoming*(1-(source switch {
        Impact.SmallArms=>Bonus(Benefit.Vanguard),
        Impact.Blast=>Bonus(Benefit.Bulwark),
        Impact.Fall=>Bonus(Benefit.Acrobat),
        _=>0
    }));
    internal void Hit(bool hostile,decimal healthFraction){
        if(hostile&&healthFraction is >0 and <.35m&&cooldown==0&&active.Role==Benefit.Evacuee){
            escape=6;
            cooldown=60;
        }
    }
    internal decimal SprintSpeed=>escape>0?Speed(Benefit.Evacuee):1;
}
