namespace HaxHarvest;

internal enum Lamp { Off, Idle, Working, Ready, Blocked, Reserve }

internal readonly record struct LampSignal(Lamp Mode, int Segments=0)
{
    internal static LampSignal Progress(decimal fraction)=>new(Lamp.Working,
        1+(int)(Math.Clamp(fraction,0m,1m)*6));
    internal static LampSignal Cooling(int seconds,int capacity,bool powered)=>powered
        ? new(Lamp.Ready) : seconds<=0 ? default
        : new(Lamp.Reserve,(int)Math.Ceiling(7m*seconds/capacity));
    internal static LampSignal Grower(Planting bed){
        bool ready=bed.HasBatches;
        decimal best=-1;
        foreach(var slot in bed.Slots){
            if(slot.Current==Species.Empty)continue;
            if(slot.Dry>0||!slot.Supplied&&!slot.CanHarvest)return new(Lamp.Blocked);
            if(slot.CanHarvest)ready=true;
            else if(slot.Flowing)best=Math.Max(best,(decimal)slot.Growth.Paid/slot.Growth.Cycle);
        }
        return ready?new(Lamp.Ready):best<0?new(Lamp.Idle):Progress(best);
    }
}
