namespace HaxHarvest;

// Kitchen jobs use local inventory. Ingredients remain physical until a
// serving can be deposited. A cancellation never needs an item refund.
internal enum Station { Cooker, Prep, Mill, Fermenter, Dryer, Locker, Dispenser, Recycler, Galley, Genetics }
internal sealed partial record Dish(Recipe Recipe,Guid Item,int Work,(Species Id,int Count)[] Cost,
    Station Machine,string Group,Species Product,int IceGrams)
{
    internal bool Meal=>Product==Species.Empty;
    internal bool CanMake(Station station)=>station==Station.Galley
        ? Meal && Machine is Station.Prep or Station.Cooker && Recipe.Type!=MealType.Gourmet
          && Cost.Length+(IceGrams>0?1:0)<=3 && Cost.All(c=>Crops.ById.ContainsKey(c.Id))
        : Machine==station || station==Station.Cooker && Array.IndexOf(Book,this) is >=0 and <3;
    internal static string Name(Species key)=>Crops.ById.TryGetValue(key,out var crop)?crop.Name:Labels.GetValueOrDefault(key,key.ToString());
    internal string Ingredients=>string.Join(" + ",Cost.Select(x=>$"{x.Count} {Name(x.Id)}")
        .Concat(IceGrams>0?[$"{IceGrams/1000m:0.###} kg ice"]:Array.Empty<string>()));
    internal string Effect=>Effects.GetValueOrDefault(Recipe.Role,"");
}
internal sealed partial class Kitchen
{
    const int Capacity=32;
    internal static int Backup(bool compact)=>compact?120:600;
    internal static decimal Rate(bool compact)=>compact?.5m:1m;
    readonly Queue<int> orders=new();
    decimal progress;
    bool blocked;
    internal LampSignal Signal=>blocked?new(Lamp.Blocked):Current<0?new(Lamp.Idle):LampSignal.Progress(progress/Dish.Book[Current].Work);
    internal int Count=>orders.Count;
    internal int Current=>orders.TryPeek(out int id)?id:-1;
    internal string State {get;private set;}="Ready";
    internal bool Add(int recipe,int servings)
    {
        if((uint)recipe>=Dish.Book.Length||servings is not (1 or 5)||orders.Count+servings>Capacity)return false;
        if(orders.Count==0)State="Queued";
        for(int i=0;i<servings;i++)orders.Enqueue(recipe);
        return true;
    }
    internal void Clear(){
        orders.Clear();progress=0;blocked=false;Target=-1;Automatic=false;StartedWith=-1;State="Ready";
    }
    internal void Second(decimal pace,Func<Species,int> stock,Func<int,bool> deliver,decimal ice=0,Func<int,int>? proficiency=null)
    {
        if(Current<0)return;
        blocked=false;
        var dish=Dish.Book[Current];
        foreach(var (id,n) in dish.Cost){
            int missing=n-stock(id);
            if(missing>0){blocked=true;State=$"Needs {missing} {id}";return;}
        }
        if(ice*1000<dish.IceGrams){blocked=true;State=$"Needs {dish.IceGrams/1000m:0.###} kg ice";return;}
        if(StartedWith<0)StartedWith=Automatic?0:proficiency?.Invoke(Current)??0;
        progress=Math.Min(dish.Work,progress+pace);
        if(progress<dish.Work){
            State=$"Cooking · {(int)(progress*100/dish.Work)}%";
            return;
        }
        if(!deliver(Current)){blocked=true;State="Make room for one serving";return;}
        orders.Dequeue();Automatic=false;
        progress=0;StartedWith=-1;
        State=orders.Count==0?"Ready":"Queued";
    }
    internal static bool TryDeliver(Dish dish,Func<bool> add,Func<bool> undo,Func<Species,int,bool> spend,Func<Species,int,bool> refund){
        if(!add())return false;
        for(int index=0;index<dish.Cost.Length;index++){
            var (id,n)=dish.Cost[index];
            if(spend(id,n))continue;
            if(!undo())throw new InvalidOperationException("Kitchen output rollback failed.");
            while(index>0){
                var (key,amount)=dish.Cost[--index];
                if(!refund(key,amount))throw new InvalidOperationException("Kitchen input rollback failed.");
            }
            return false;
        }
        return true;
    }
}
