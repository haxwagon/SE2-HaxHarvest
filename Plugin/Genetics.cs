namespace HaxHarvest;

internal enum Study { Discover, Sequence, Synthesize, Clone, Cross, Trim }
internal sealed record Parent(Guid Plot,Lineage Line,int Grade)
{
    internal string Label=>$"{(Plot==Guid.Empty?"Unknown":Plot.ToString("N")[..6])}   ·   grade {Grade}   ·   {Line.Name}";
}
internal sealed record Experiment(Study Mode,Species Crop,Strain Trait=Strain.Stock,Parent? A=null,Parent? B=null);
internal sealed record Reagent(Species Id,int Units,int Grade=1,Parent? Parent=null);
internal sealed record Design(int Seconds,int Blanks,Reagent[] Costs,Lineage Result);
internal sealed record Genome(Species Crop,int Tier,Species First,Species Second=Species.Empty)
{
    internal string Class=>Tier switch{0=>"Starter",1=>"Foundation",2=>"Specialist",_=>"Exotic"};
    internal int Grade=>Tier switch{3=>4,2=>3,_=>1};
    internal Reagent[] Samples=>Tier==0?[]:[
        new(First,Tier==1?3:4,Grade),new(Second,2,Grade),
        ..(Tier>=2?new Reagent[]{new(Species.Nutrient,Tier-1)}:[])];
}
internal static class Genetics
{
    internal static readonly Strain[] Traits=Enum.GetValues<Strain>().Where(s=>s!=Strain.Stock).ToArray();
    internal static string Effect(Strain gene)=>gene switch{
        Strain.Yield=>"+2 produce · 20% more ice", Strain.Early=>"20% faster cycle · −1 grade",
        Strain.Saver=>"25% less ice · 15% longer cycle", Strain.Nutrition=>"+1 grade · −1 produce",
        Strain.Hardy=>"8 h outage tolerance · 10% longer cycle", Strain.Keeping=>"50% longer fresh life · −1 produce",
        Strain.Adapted=>"Reduce gravity penalties · original site and gravity requirements still apply",
        _=>"Baseline"
    };
    // Named donor pairs let the lab explain every branch, including the path
    // to the orbit-only crops. No world encounters or external unlocks.
    internal static readonly Dictionary<Species,Genome> Book=Build();
    static Dictionary<Species,Genome> Build(){
        var book=new Dictionary<Species,Genome>();
        foreach(var id in new[]{Species.Wheat,Species.Potato,Species.Tomato,Species.Lettuce,Species.Soy,Species.Fungus})
            book.Add(id,new(id,0,Species.Empty));
        void Branch(int tier,Species a,Species b,params Species[] unlocks){
            foreach(var id in unlocks)book.Add(id,new(id,tier,a,b));
        }
        Branch(1,Species.Potato,Species.Tomato,Species.Carrot,Species.Onion,Species.Beet);
        Branch(1,Species.Wheat,Species.Soy,Species.Corn,Species.Oats,Species.Barley);
        Branch(1,Species.Soy,Species.Tomato,Species.Pepper,Species.Rice,Species.Squash);
        Branch(1,Species.Lettuce,Species.Tomato,Species.Basil,Species.Berry,Species.Cucumber);
        Branch(1,Species.Lettuce,Species.Soy,Species.Pea,Species.Kelp,Species.Spinach);
        Branch(1,Species.Fungus,Species.Soy,Species.Miso,Species.Yeast,Species.Oyster);
        Branch(2,Species.Carrot,Species.Onion,Species.Garlic,Species.Ginger,Species.Radish);
        Branch(2,Species.Beet,Species.Potato,Species.Yam,Species.Peanut);
        Branch(2,Species.Barley,Species.Oats,Species.Rye,Species.Sesame);
        Branch(2,Species.Corn,Species.Soy,Species.Chickpea,Species.Lentil,Species.Sunflower);
        Branch(2,Species.Berry,Species.Soy,Species.Cocoa,Species.Strawberry,Species.Coffee);
        Branch(2,Species.Squash,Species.Berry,Species.Apple,Species.Lemon,Species.Sky);
        Branch(2,Species.Basil,Species.Spinach,Species.Cilantro,Species.Mint,Species.Tea,Species.Chive);
        Branch(2,Species.Cucumber,Species.Lettuce,Species.Cabbage);
        Branch(2,Species.Miso,Species.Kelp,Species.Spirulina,Species.Cloud);
        Branch(2,Species.Oyster,Species.Yeast,Species.Veil);
        Branch(3,Species.Sky,Species.Strawberry,Species.Comet,Species.Pear);
        Branch(3,Species.Tea,Species.Pepper,Species.Saffron,Species.Star);
        Branch(3,Species.Spirulina,Species.Cloud,Species.Lace,Species.Pearl);
        Branch(3,Species.Cocoa,Species.Mint,Species.Vanilla);
        Branch(3,Species.Veil,Species.Lace,Species.Azure);
        return book;
    }
    internal static bool Starter(Species id)=>Book[id].Tier==0;
    internal static Lineage? Cross(Parent? a,Parent? b,Strain trait){
        if(a==null||b==null||a.Plot==Guid.Empty||b.Plot==Guid.Empty||a.Plot==b.Plot||
           !a.Line.Valid||!b.Line.Valid||!a.Line.Stable||!b.Line.Stable||
           a.Grade is <1 or >5||b.Grade is <1 or >5||trait==Strain.Stock||!Enum.IsDefined(trait))return null;
        // Prefer the first parent's established line. Reversing two advanced
        // parents lets the breeder choose which traits to preserve.
        int pool=a.Line.Genes|b.Line.Genes,keep=0;
        foreach(int genes in new[]{a.Line.Genes&b.Line.Genes,a.Line.Genes,pool})
        foreach(var t in Traits){
            if(System.Numerics.BitOperations.PopCount((uint)keep)>=2)break;
            if(t!=trait&&(genes&(1<<(int)t))!=0)keep|=1<<(int)t;
        }
        int vigor=Math.Clamp((a.Line.Rating+b.Line.Rating+a.Grade+b.Grade+2)/4,1,5);
        return new(trait,Inherited:keep,Generation:Math.Min(999,1+Math.Max(a.Line.Generation,b.Line.Generation)),Vigor:vigor);
    }
    internal static Design? Plan(Experiment e,bool known){
        if(!Book.TryGetValue(e.Crop,out var g))return null;
        switch(e.Mode){
            case Study.Discover when !known && g.Tier>0:
                return new(g.Tier switch{1=>300,2=>900,_=>1800},1,g.Samples,default);
            case Study.Sequence when !known:return new(120,0,[new(e.Crop,2)],default);
            case Study.Synthesize when known:return new(60,1,[],default);
            case Study.Clone when e.A is {Line.Stable:true} a:
                return new(90,1,[new(e.Crop,2,Parent:a)],a.Line);
            case Study.Cross when Cross(e.A,e.B,e.Trait) is {} child:
                return new(300,1,[new(e.Crop,2,Parent:e.A),new(e.Crop,2,Parent:e.B),new(Species.Nutrient,1)],child);
            case Study.Trim:return new(30,0,[new(e.Crop,2)],default);
            default:return null;
        }
    }
}
internal sealed record Project(Study Mode,Species Crop,Lineage Result,int Seconds,int Left)
{
    internal bool Valid=>Enum.IsDefined(Mode)&&Genetics.Book.ContainsKey(Crop)&&Result.Valid&&Seconds is >=1 and <=3600&&Left>=0&&Left<=Seconds;
    internal string Label=>$"{Mode} · {Dish.Name(Crop)} · "+(Left==0?"Clear space for output":$"{Left/60}:{Left%60:00} left");
}
internal sealed record LabState(Project[] Jobs,Species[] Known);
internal sealed class Laboratory(bool compact)
{
    internal readonly int Capacity=compact?1:3;
    internal readonly List<Project> Jobs=[];
    internal string Last="Ready";
    internal void Restore(LabState? saved,HashSet<Species> known){
        if(saved==null)return;
        if(saved.Known is {Length:<=256})foreach(var id in saved.Known)if(Genetics.Book.ContainsKey(id))known.Add(id);
        if(saved.Jobs is {Length:<=3} && saved.Jobs.Length<=Capacity && saved.Jobs.All(p=>p is {Valid:true}))Jobs.AddRange(saved.Jobs);
    }
    internal LabState Capture(HashSet<Species> known)=>new(Jobs.ToArray(),known.Order().ToArray());
    internal bool Start(Experiment e,Design design,Func<bool> pay){
        if(Jobs.Count>=Capacity||!pay())return false;
        int seconds=design.Seconds*(compact?2:1);
        Jobs.Add(new(e.Mode,e.Crop,design.Result,seconds,seconds));Last="Started "+Dish.Name(e.Crop);
        return true;
    }
    internal void Step(HashSet<Species> known,Func<Project,bool> deliver){
        for(int i=0;i<Jobs.Count;i++){
            var job=Jobs[i];
            if(job.Left>0)Jobs[i]=job=job with {Left=job.Left-1};
            if(job.Left>0||job.Mode!=Study.Sequence&&!deliver(job))continue;
            if(job.Mode is Study.Sequence or Study.Discover)known.Add(job.Crop);
            Last=$"{Dish.Name(job.Crop)} · "+(job.Mode switch{
                Study.Sequence=>"genome archived",Study.Discover=>"genome archived and cartridge ready",
                Study.Trim=>"trimmings ready for the recycler",_=>job.Result.Name+" cartridge ready"});
            Jobs.RemoveAt(i--);
        }
    }
}
