namespace HaxHarvest;

// A complete lettuce cycle is exactly 750 grams, independent of gravity.
// One second per valid server sample. Only metered water advances progress.
internal sealed class Plot(int cycle=750)
{
    internal readonly int Cycle=cycle;
    internal int Paid {get;private set;}
    internal bool Planted {get;private set;}
    internal bool Ripe=>Paid==Cycle;
    internal bool Active=>Planted&&!Ripe;
    internal int Stage=>!Planted?-1:(Paid*100/Cycle) switch {<10=>0,<35=>1,<65=>2,<100=>3,_=>4};
    internal static int Duration(double gravity)=>gravity<=.10?720:gravity<=.60?840:960;
    internal void Sow(){if(!Planted)Planted=true;}
    internal void Reset(){Planted=false;Paid=0;carry=0;}
    decimal carry;
    internal decimal Credit=>carry;
    internal decimal Need(double gravity)=>Rate(Duration(gravity));
    internal decimal Rate(int seconds)=>Active?Math.Min(Cycle-Paid,Cycle/(decimal)seconds):0;
    internal int Demand(decimal allocation)
    {
        if(!Active||allocation<=0)return 0;
        // At most one gram of fractional rounding debt. No catch-up after an outage.
        carry=Math.Min(Cycle-Paid,Math.Min(1m+Math.Ceiling(allocation),carry+allocation));
        return Math.Min(Cycle-Paid,(int)(carry+.000000001m));
    }
    internal void Meter(int grams)
    {
        if(!Active||grams<0||grams>(int)(carry+.000000001m)||Paid+grams>Cycle)
            throw new InvalidOperationException("Irrigation amount exceeds authorization.");
        carry=Math.Max(0,carry-grams);
        Paid+=grams;
    }
    internal void Restore(int paid,decimal debt){
        if(!Planted || paid<0 || paid>Cycle || debt is <0 or >100 || debt>Cycle-paid)throw new ArgumentOutOfRangeException();
        Paid=paid;carry=debt;
    }
    internal void Blocked()=>carry=0;
    internal bool Pick(Func<bool> output)
    {
        if(!Ripe||!output())return false;
        Reset();
        return true;
    }
}

internal sealed class Circulation
{
    // A fraction is never food. Charge whole grams to the pump before applying them.
    // When several pods cross a gram together, keep the unpaid credit and put
    // the most overdue first on the next sample.
    internal static decimal Feed(List<(Plot Crop,decimal Need)> requests,int pumps,int stock,Func<int,int> charge)
    {
        decimal ratio=Scale(requests.Sum(x=>x.Need),pumps,stock);
        if(ratio==0)return 0;
        var pending=requests.Select(x=>(x.Crop,Due:x.Crop.Demand(x.Need*ratio))).ToArray();
        foreach(var (crop,due) in pending.OrderByDescending(x=>x.Crop.Credit)){
            if(stock<=0)break;
            if(due<=0)continue;
            int paid=charge(Math.Min(due,stock));
            if(paid<0||paid>Math.Min(due,stock))throw new InvalidOperationException("Unexpected pump debit.");
            if(paid>0)crop.Meter(paid);
            stock-=paid;
        }
        return ratio;
    }
    internal static decimal Scale(decimal requested,int processors,int gramsAvailable)
    {
        if(requested<=0||processors<1||gramsAvailable<=0)return 0;
        return Math.Min(1m,Math.Min(gramsAvailable,processors*2000m/60m)/requested);
    }
}

// Food and active effects advance in simulation time only.
// Starvation slows manual work and stamina recovery without inflicting damage.
internal sealed partial class Appetite
{
    internal int Seconds {get;private set;}=6000;
    readonly MealEffect meal=new();
    internal int Buff=>meal.Seconds;
    internal decimal TendingRate=>100m*meal.Speed(Benefit.Grower)*WorkRate;
    internal int Remaining=> (Seconds+59)/60;
    decimal debit;
    internal decimal CookRate=>meal.Speed(Benefit.Cook)*WorkRate;
    internal Benefit Active=>meal.Current;
    internal void Second(Activity activity=Activity.Normal){
        Elapsed++;
        decimal load=activity switch {Activity.Seated=>.6m,Activity.Working=>1.5m,_=>1m};
        if(Mode!=Difficulty.Creative)debit+=load*(Mode==Difficulty.Expedition?1.25m:1m)*(2m-meal.Speed(Benefit.Keeper));
        int whole=(int)debit;
        debit-=whole;
        Seconds=Math.Max(0,Seconds-whole);
        meal.Second();
    }
    internal bool Eat(Func<bool> consume,Recipe? dish=null)
    {
        if(!consume())return false;
        return Consume((dish??Menu.Salad).Prepare(0,3));
    }
    internal bool Consume(Plate serving){
        Seconds=Math.Min(6000,Seconds+serving.Food*60);
        meal.Replace(serving);
        return true;
    }
}

// Five seconds of optional work, checked in tenths of a simulation second.
internal sealed class Tending
{
    const int Total=5000;
    decimal done;
    internal bool Started {get;private set;}
    internal bool Complete=>done>=Total;
    internal int Yield=>Complete?7:6;
    internal int Percent=>(int)(done*100/Total);
    internal decimal Done=>done;
    internal void Resume(decimal value){
        if(value<0||value>Total)throw new ArgumentOutOfRangeException();
        done=value;
    }
    internal void Start()=>Started=true;
    internal void Advance(Appetite player){
        if(Started&&!Complete)done=Math.Min(Total,done+player.TendingRate);
    }
}
