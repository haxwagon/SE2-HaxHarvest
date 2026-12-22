namespace HaxHarvest;

internal static class ToolbarOrder
{
    internal static IEnumerable<Guid> Candidates(Guid[][] types,Guid current,bool changeSize){
        int index=Array.FindIndex(types,p=>p.Contains(current));
        if(index<0)yield break;
        int size=Array.IndexOf(types[index],current);
        if(changeSize){
            foreach(var id in types[index])if(id!=current)yield return id;
            yield break;
        }
        for(int offset=1;offset<types.Length;offset++){
            var next=types[(index+offset)%types.Length];
            if(size<next.Length)yield return next[size];
            for(int j=0;j<next.Length;j++)if(j!=size)yield return next[j];
        }
    }
}
