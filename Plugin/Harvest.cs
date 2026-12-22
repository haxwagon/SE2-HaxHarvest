namespace HaxHarvest;

internal sealed partial class Planting
{
    // This is an index of outstanding deliveries, never a source of inventory.
    // Newly delivered stacks are appended in the same order as these records.
    sealed record Batch(int Index,Species Item,int Count)
    {
        internal string Label=>Item==Species.DeadMatter?"dead plant matter":Crops.ById[Item].Name;
    }
    readonly List<Batch> batches=new();
    internal bool Waiting(int index)=>batches.Exists(b=>b.Index==index);
    internal bool HasBatches=>batches.Count!=0;
    string Locks()=>Settings()+(HasBatches?";"+string.Join(',',batches.Select(b=>$"{b.Index}.{(int)b.Item}.{b.Count}")):"");
    bool ReadBatches(string payload){
        if(payload.Length==0)return true;
        foreach(var row in payload.Split(',')){
            var fields=row.Split('.');
            if(fields.Length!=3||!int.TryParse(fields[0],out var index)||(uint)index>=Slots.Length||
                Waiting(index)||!int.TryParse(fields[1],out var kind)||!int.TryParse(fields[2],out var count)||
                count is <1 or >99)return false;
            var id=(Species)kind;
            if(id!=Species.DeadMatter&&(!Crops.ById.TryGetValue(id,out var crop)||!crop.Fits(Site)))return false;
            batches.Add(new(index,id,count));
        }
        return true;
    }
    internal Action<int,Slot>? Picked {get;set;}
    internal bool DeliverWaste(Func<Species,int,bool> put)=>Deliver(put,true,-1);
    internal bool Harvest(int index,Func<Species,int,bool> put)=>Deliver(put,false,index);
    bool Deliver(Func<Species,int,bool> put,bool waste,int index){
        bool changed=false;
        for(int i=0;i<Slots.Length;i++){
            var slot=Slots[i];
            if(!slot.CanHarvest||slot.Dead!=waste||Waiting(i)||(index!=-1&&i!=index))continue;
            var delivery=new Batch(i,slot.Product,slot.Output);
            if(!slot.Pick((id,n)=>{
                if(!put(id,n))return false;
                if(!waste)Picked?.Invoke(i,slot);
                return true;
            }))continue;
            batches.Add(delivery);
            slot.Status=$"Collect {delivery.Count} {delivery.Label} from Harvest";
            changed=true;
        }
        return changed;
    }
    // A drag within Harvest removes the source first, then inserts at the
    // requested index. This is not collection, even if SE2 combines stacks.
    internal bool MoveStack(int source,int? target,int units){
        if((uint)source>=batches.Count||batches[source].Count!=units)return false;
        var batch=batches[source];
        batches.RemoveAt(source);
        int index=target.HasValue?Math.Clamp(target.Value,0,batches.Count):
            batches.FindIndex(b=>b.Item==batch.Item);
        if(index<0)index=batches.Count;
        batches.Insert(index,batch);
        return index!=source;
    }
    // SE2 compacts the array on removal. A partial pickup keeps its position.
    internal bool Withdraw(int stack,int amount){
        if((uint)stack>=batches.Count||amount<=0)return false;
        var b=batches[stack];
        if(amount>=b.Count)batches.RemoveAt(stack);
        else batches[stack]=b with { Count=b.Count-amount };
        return true;
    }
    // Reconcile with the real inventory after load or bulk automation. A
    // matching total survives consolidation. SE2 removes matching stacks
    // from the end on transfers by definition.
    internal bool Reconcile(Func<Species,int> remaining,int preferred=-1){
        bool changed=false;
        if((uint)preferred<batches.Count){
            var item=batches[preferred].Item;
            changed=Withdraw(preferred,batches.Where(x=>x.Item==item).Sum(x=>x.Count)-remaining(item));
        }
        foreach(var category in batches.GroupBy(b=>b.Item).ToArray()){
            int removed=category.Sum(b=>b.Count)-remaining(category.Key);
            foreach(var batch in category.Reverse()){
                if(removed<=0)break;
                changed|=Withdraw(batches.IndexOf(batch),removed);
                removed-=batch.Count;
            }
        }
        return changed;
    }
}
