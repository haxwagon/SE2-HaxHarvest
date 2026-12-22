namespace HaxHarvest;

// One menu for every machine, built from the same rules used to accept jobs.
internal static class EquipmentGuide
{
    internal static readonly Dictionary<Station,int[]> Products=Enum.GetValues<Station>().ToDictionary(
        station=>station, station=>Enumerable.Range(0,Dish.Book.Length).Where(i=>Dish.Book[i].CanMake(station)).ToArray());
    internal static readonly int[] Cookbook=Enumerable.Range(0,Dish.Book.Length).Where(i=>Dish.Book[i].Meal).ToArray();
    internal static bool FinishesMeals(Station station)=>Products[station].Any(i=>Dish.Book[i].Meal);
    internal static string Name(Station station,bool compact=false)=>compact&&station!=Station.Galley
        ? "Compact "+Name(station).ToLowerInvariant() : station switch{
        Station.Galley=>"Compact galley",Station.Prep=>"Prep counter",Station.Mill=>"Ingredient mill",Station.Cooker=>"Kitchen",
        Station.Dryer=>"Vacuum dryer",Station.Locker=>"Cold locker",Station.Dispenser=>"Meal dispenser",
        Station.Genetics=>"Genetics laboratory",Station.Recycler=>"Nutrient recycler",_=>station.ToString()
    };
    internal static string Makers(Dish dish)=>string.Join(" or ",Products.Keys.Where(dish.CanMake).Select(s=>Name(s)));
    internal static string Purpose(Station station,bool compact){
        string purpose=station switch{
            Station.Genetics=>"Sequence fresh samples, reconstruct genomes and breed traits. Load samples and empty cartridges locally.",
            Station.Galley=>"Make simple hot and cold meals from raw crops and ice.",
            Station.Cooker=>"Cook hot meals, sauces, bread and starter salads.",
            Station.Prep=>"Prepare cold meals and ingredients. Copy stable strains from fresh produce. Breed new traits in a genetics lab.",
            Station.Mill=>"Grind grain, press seeds and process beans into cooking ingredients.",
            Station.Fermenter=>"Combine crops with cultures to make curds, pastes and pickles.",
            Station.Dryer=>"Dry ingredients and seal long-life meals for travel.",
            Station.Recycler=>"Turn dead plant matter into nutrients for seed trials.",
            Station.Locker=>$"Store crops, ingredients and meals. Perishables keep four times as long. Backup cooling lasts {Kitchen.Backup(compact)/60} min.",
            Station.Dispenser=>"Load finished meals. Choose a serving below to eat it. The shortest remaining shelf life comes first.",
            _=>""
        };
        return Products[station].Length==0?purpose:purpose+" Load the listed inputs here."+(compact?" Runs at half speed.":"");
    }
    internal static CropSpec[] CropsFor(Site site)=>Crops.All.Where(c=>c.Fits(site)).OrderBy(c=>c.Name).ToArray();
    internal static string Source(CropSpec crop)=>crop.Orbit?"Hydroponics at ≤0.10 g":crop.Fits(Site.Culture)?"Culture cabinet or pod":
        crop.Fits(Site.Bed)?crop.Fits(Site.Rack)?"Garden or hydroponics":"Sunlit garden bed":"Hydroponics";
    internal static string Inputs(CropSpec crop,Site site)=>
        $"{crop.Name} cartridge · {crop.Cost(site)/1000m:0.###} kg ice per crop · "+(Genetics.Starter(crop.Id)?"Assembler":"Genetics laboratory")+(crop.Orbit?" · ≤0.10 g":"");
    internal static string Sources(Dish dish){
        var hints=new List<string>();
        var seen=new HashSet<Species>();
        void Visit(Dish step){
            foreach(var (id,_) in step.Cost){
                if(!seen.Add(id))continue;
                if(Crops.ById.TryGetValue(id,out var crop))hints.Add($"{crop.Name} · {Source(crop)}");
                else if(Dish.Book.FirstOrDefault(x=>x.Product==id) is {} ingredient){
                    hints.Add($"{Dish.Name(id)} · {Name(ingredient.Machine)} · {ingredient.Ingredients}");
                    Visit(ingredient);
                }else if(id==Species.DeadMatter)hints.Add("Collect dead plants or reclaim expired food.");
            }
        }
        Visit(dish);
        if(dish.IceGrams>0)hints.Add("Put recipe ice directly into this machine.");
        return string.Join("\n",hints);
    }
}
