namespace HaxHarvest;

// Kitchen jobs use local inventory. Ingredients remain physical until a
// serving can be deposited. A cancellation never needs an item refund.
internal sealed record Dish(Recipe Recipe,Guid Item,int Work,(Species Id,int Count)[] Cost)
{
    internal string Ingredients=>string.Join(" + ",Cost.Select(x=>$"{x.Count} {x.Id}"));
    internal static readonly Dish[] Book=[
        new(Menu.Salad,new("6f64bae8-3159-54b2-be4f-b790c62bc055"),60,[(Species.Lettuce,2)]),
        new(new("Tomato salad",Benefit.Cook,26,12,15,40),new("0f2cd54d-bd8f-5d2a-b55f-bce98315de19"),60,
            [(Species.Lettuce,2),(Species.Tomato,1)]),
        new(new("Tomato flatbread",Benefit.Keeper,38,16,20,40),new("2173d47b-5685-537e-b780-a957d7d5c190"),120,
            [(Species.Wheat,2),(Species.Tomato,1)])
    ];
    internal string Effect=>Recipe.Role switch{
        Benefit.Grower=>"15% faster tending",Benefit.Cook=>"15% faster attended cooking",
        Benefit.Keeper=>"20% slower hunger loss",_=>""
    };
}
internal sealed class Kitchen
{
    const int Capacity=32;
    readonly Queue<int> orders=new();
    decimal progress;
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
        orders.Clear();progress=0;State="Ready";
    }
    internal void Second(decimal pace,Func<Species,int> stock,Func<int,bool> deliver)
    {
        if(Current<0)return;
        var dish=Dish.Book[Current];
        foreach(var (id,n) in dish.Cost){
            int missing=n-stock(id);
            if(missing>0){State=$"Needs {missing} {id}";return;}
        }
        progress=Math.Min(dish.Work,progress+pace);
        if(progress<dish.Work){
            State=$"Cooking · {(int)(progress*100/dish.Work)}%";
            return;
        }
        if(!deliver(Current)){State="Make room for one serving";return;}
        orders.Dequeue();
        progress=0;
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
