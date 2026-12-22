namespace HaxHarvest;

// Quality is the sum of raw grade points divided by raw count. Process ice has
// zero weight. A portion is rounded only when the cook plates it.
internal readonly record struct Quality(int Points,int Raw)
{
    internal int Grade=>Raw<=0?3:Math.Clamp((int)Math.Round((decimal)Points/Raw,MidpointRounding.AwayFromZero),1,5);
    internal Quality Add(Quality q,int units)=>new(Points+q.Points*units,Raw+q.Raw*units);
}

// Lifetime measured in quarter-seconds to let a powered cold locker use one
// tick instead of four. Lot information never implies ownership of an item.
internal sealed record Lot(Guid Bin,Guid Key,int Units,Quality Quality,int Credits,long Last,int Left,
    Guid Source=default,Lineage Seed=default)
{
    internal bool Valid=>Bin!=Guid.Empty&&Key!=Guid.Empty&&Units is >0 and <=10000000&&
        Quality.Raw is >=0 and <=256&&Quality.Points>=Quality.Raw&&Quality.Points<=5*Quality.Raw&&
        Credits is >=0 and <=70&&Last is >=0 and <=100000000000&&Left is >=-1 and <=248832000&&Seed.Valid;
    // 720 days at four ticks per simulation second fits in Int32. Use Int64
    // for products during migration so a two-year ration cannot wrap.
    static readonly Dictionary<Guid,Dish> Meals=Dish.Book.Where(d=>d.Meal).ToDictionary(d=>d.Item);
    internal bool Spoiled=>Left==0;
    internal bool Sealed=>Meals.TryGetValue(Key,out var d)&&d.Recipe.Type==MealType.Ration;
    internal Lot Upgrade(long cutoff,bool chilled=false){
        if(Left<=0||!Meals.TryGetValue(Key,out var dish))return this;
        int oldMinutes=dish.Machine==Station.Dryer?480:60;
        // Apply previously unobserved storage time under the old rules. All
        // meals could be chilled in the old version, including today's rations.
        long last=Math.Max(Last,Math.Clamp(cutoff,0,100000000000L));
        long oldLeft=Math.Max(0,Left-(last-Last)*(chilled?1:4));
        long remaining=oldLeft*dish.Recipe.ShelfMinutes/oldMinutes;
        return this with{Left=(int)Math.Min(remaining,dish.Recipe.ShelfMinutes*240L),Last=last};
    }
    internal string TimeLeft(){
        if(Left<0)return "Keeps";
        if(Left==0)return "Expired";
        if(Left<240)return "<1 min";
        int minutes=Left/240,days=minutes/1440;
        if(days>=60)return $"{days/30} mo"+(days%30==0?"":$" {days%30} d");
        if(days>=1)return $"{days} d"+(minutes/60%24==0?"":$" {minutes/60%24} h");
        return minutes>=60?$"{minutes/60} h {minutes%60} min":$"{minutes} min";
    }
    internal Lot Age(long clock,bool chilled=false){
        if(Last>=clock||Left<=0)return this;
        return this with {Last=clock,Left=(int)Math.Max(0,Left-(clock-Last)*(chilled&&!Sealed?1:4))};
    }
}

internal sealed class Pantry
{
    readonly List<Lot> lots=[];
    const int Limit=448;
    readonly Dictionary<Guid,long> aged=new();
    internal Lot[] Capture(){Compact();return lots.ToArray();}
    // Keep exact FIFO order for every physical stack. Only consolidate
    // non-identical vintages when the save budget would otherwise be exceeded.
    // Such a merge never increases shelf life, grade or cook experience.
    void Compact(){
        if(lots.Count<2)return;
        int write=0;
        for(int read=0;read<lots.Count;read++){
            var next=lots[read];
            if(write>0&&lots[write-1] is {} last&&last with{Units=next.Units}==next&&last.Units+next.Units<=10000000)
                lots[write-1]=last with{Units=last.Units+next.Units};
            else lots[write++]=next;
        }
        if(write<lots.Count)lots.RemoveRange(write,lots.Count-write);
        if(write<=Limit)return;
        var reduced=new List<Lot>(Limit);
        int excess=write-Limit;
        foreach(var group in lots.GroupBy(l=>(l.Bin,l.Key))){
            int start=reduced.Count;
            foreach(var entry in group){
                if(excess<=0||reduced.Count==start||reduced[^1].Units+entry.Units>10000000){
                    reduced.Add(entry);continue;
                }
                var old=reduced[^1];
                reduced[^1]=old with{
                    Units=old.Units+entry.Units,Credits=Math.Min(old.Credits,entry.Credits),
                    Last=Math.Min(old.Last,entry.Last),Left=Math.Min(old.Left,entry.Left),
                    Quality=entry.Quality.Grade<old.Quality.Grade?entry.Quality:old.Quality,
                    Source=entry.Source==old.Source?old.Source:default,Seed=entry.Seed==old.Seed?old.Seed:default
                };
                excess--;
            }
        }
        lots.Clear();
        lots.AddRange(reduced.Take(Limit));
    }
    internal bool Restore(Lot[] saved,long? legacyCutoff=null,bool chilled=false){
        if(saved.Length>1024||saved.Any(l=>l==null||!l.Valid))return false;
        lots.Clear();aged.Clear();lots.AddRange(legacyCutoff is {} clock?saved.Select(l=>l.Upgrade(clock,chilled)):saved);Compact();return true;
    }
    internal void Add(Lot lot){
        if(!lot.Valid)throw new InvalidOperationException("Invalid harvest lot");
        int index=lots.FindLastIndex(l=>l.Key==lot.Key&&l.Bin==lot.Bin);
        if(index>=0&&lots[index] with {Units=lot.Units}==lot&&lots[index].Units+lot.Units<=10000000)
            lots[index]=lot with{Units=lots[index].Units+lot.Units};
        else lots.Add(lot);
        if(lots.Count>Limit)Compact();
    }
    internal void Age(Guid bin,long clock,bool chilled){
        if(aged.TryGetValue(bin,out var previous)&&clock<=previous)return;
        aged[bin]=clock;
        for(int i=0;i<lots.Count;i++)if(lots[i].Bin==bin)lots[i]=lots[i].Age(clock,chilled);
    }
    internal IEnumerable<Lot> Find(Guid bin,Guid key)=>lots.Where(l=>l.Bin==bin&&l.Key==key);
    // On reload and after changes outside the mod the native count always wins.
    internal void Sync(Guid bin,Guid key,int native,Lot fallback){
        long delta=native-Find(bin,key).Sum(l=>(long)l.Units);
        if(delta>0)Add(fallback with{Units=(int)delta});
        else if(delta<0)Remove(bin,key,(int)Math.Min(int.MaxValue,-delta));
    }
    internal List<Lot> Remove(Guid bin,Guid key,int count,bool spoiledOnly=false,bool freshOnly=false){
        var moved=new List<Lot>();
        for(int i=0;i<lots.Count&&count>0;i++){
            var l=lots[i];
            if(l.Key!=key||l.Bin!=bin||spoiledOnly&&!l.Spoiled||freshOnly&&l.Spoiled)continue;
            int n=Math.Min(count,l.Units);
            moved.Add(l with{Units=n});
            count-=n;
            if(n==l.Units)lots.RemoveAt(i--);
            else lots[i]=l with{Units=l.Units-n};
        }
        return moved;
    }
    // A slot can contain multiple vintages of the same definition. Split only
    // at the moved range's ends so transferring a second plot preserves grade.
    int Boundary(Guid bin,Guid key,int offset){
        int last=lots.Count;
        for(int i=0;i<lots.Count;i++){
            var lot=lots[i];
            if(lot.Bin!=bin||lot.Key!=key)continue;
            if(offset<=0)return i;
            if(offset<lot.Units){
                lots[i]=lot with{Units=offset};
                lots.Insert(i+1,lot with{Units=lot.Units-offset});
                return i+1;
            }
            offset-=lot.Units;
            last=i+1;
        }
        return last;
    }
    internal void Transfer(Guid bin,Guid key,int amount,Pantry other,Guid to,int offset=0,int destination=int.MaxValue){
        if(amount<=0)return;
        int start=Boundary(bin,key,offset);
        int end=Boundary(bin,key,offset+amount);
        var moved=new List<Lot>();
        for(int i=end-1;i>=start;i--){
            var lot=lots[i];
            if(lot.Bin!=bin||lot.Key!=key)continue;
            moved.Add(lot with{Bin=to});
            lots.RemoveAt(i);
        }
        moved.Reverse();
        int insert=other.Boundary(to,key,destination);
        other.lots.InsertRange(insert,moved);
        if(other.lots.Count>Limit)other.Compact();
    }
    internal void UseServing(Lot portion){
        int index=lots.IndexOf(portion);
        if(index<0||portion.Spoiled)throw new InvalidOperationException("Missing serving");
        if(portion.Units==1)lots.RemoveAt(index);
        else lots[index]=portion with{Units=portion.Units-1};
    }
    internal void DebitSamples(Guid bin,Guid key,int units,Func<Lot,bool> eligible){
        for(int i=0;i<lots.Count&&units>0;i++){
            var lot=lots[i];
            if(lot.Bin!=bin||lot.Key!=key||!eligible(lot))continue;
            int take=Math.Min(units,lot.Units);
            if(take==lot.Units)lots.RemoveAt(i--);else lots[i]=lot with{Units=lot.Units-take};
            units-=take;
        }
        if(units!=0)throw new InvalidOperationException("Missing genetic samples");
    }
    internal void UseParent(Guid bin,Guid key,Guid source,int count){
        for(int i=0;i<lots.Count&&count>0;i++){
            var l=lots[i];
            if(l.Bin!=bin||l.Key!=key||l.Source!=source||l.Spoiled)continue;
            int n=Math.Min(count,l.Units);count-=n;
            if(n==l.Units)lots.RemoveAt(i--);
            else lots[i]=l with{Units=l.Units-n};
        }
    }
    internal void ProgressTrial(Guid bin,Guid key,Lineage before,Lineage after){
        int i=lots.FindIndex(l=>l.Key==key&&l.Bin==bin&&l.Seed==before);
        if(i<0)return;
        var parent=lots[i];
        if(parent.Units>1)lots.Insert(i+1,parent with{Units=parent.Units-1});
        lots[i]=parent with{Units=1,Seed=after};
    }
}
