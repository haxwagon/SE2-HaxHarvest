using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;

namespace HaxHarvest.Game;

internal sealed partial class BlockSection
{
    sealed class RecipeBrowser
    {
        enum Page { Make, Eat, Cookbook }
        const int PageSize=4;
        readonly Station station;
        readonly Action<ActionId,int,int> send;
        readonly bool storage;
        internal readonly StackPanel Panel=new(){Spacing=6};
        readonly ComboBox filter=new(){HorizontalAlignment=HorizontalAlignment.Stretch};
        readonly ComboBox ingredient=new(){HorizontalAlignment=HorizontalAlignment.Stretch};
        readonly TextBlock count=Label("",14),heading=Label("",17),description=Label("",15);
        readonly StackPanel cards=new(){Spacing=5},more=new(){Spacing=5,IsVisible=false},seeds=new(){Spacing=5,IsVisible=false};
        readonly WrapPanel tabs=new(),actions=new(),navigation=new();
        readonly ComboBox variety=new(){HorizontalAlignment=HorizontalAlignment.Stretch};
        readonly Button make,eat,book,prev,next,clear,reclaim,trial,options;
        readonly Choice ready;
        readonly Action<View> hunger;
        readonly StackPanel hungerHost=new(),restock=new();
        readonly RecipeRow[] local;
        static RecipeRow ReadOnly(int i){
            var dish=Dish.Book[i];
            string details=dish.Meal?$"{dish.Recipe.Summary}\n+{dish.Recipe.Food} food · {dish.Effect} · {Dish.Help[dish.Recipe.Role]}":"";
            return new(i,dish.Recipe.Name,details,false,false,0,0);
        }
        static readonly RecipeRow[] all=EquipmentGuide.Cookbook.Select(ReadOnly).ToArray();
        View? state;
        Page page;
        int selected=-1,offset,confirm=-1;
        bool binding,onlyReady,sources,details;
        RecipeRow[] visible=[];
        (Page Page,int Key,int Pending,bool Cook,bool Here,bool Suit,bool Target,bool Sources,bool Details)? previous;
        Page? lastPage;
        internal RecipeBrowser(Station machine,Action<ActionId,int,int> submit){
            station=machine;send=submit;
            local=EquipmentGuide.Products[station].Select(ReadOnly).ToArray();
            storage=local.Length==0;
            make=Command(EquipmentGuide.FinishesMeals(station)?"This station":"Products",()=>Switch(Page.Make));
            eat=Command("Eat",()=>Switch(Page.Eat));
            book=Command("All meals",()=>Switch(Page.Cookbook));
            book.IsVisible=EquipmentGuide.FinishesMeals(station);
            make.IsVisible=!storage;
            tabs.Children.Add(make);tabs.Children.Add(eat);tabs.Children.Add(book);
            var title=Label(book.IsVisible?"Cookbook":storage?"Stored meals":"Processing",17);
            title.Foreground=Brushes.LightSkyBlue;
            Panel.Children.Add(title);Panel.Children.Add(tabs);
            Panel.Children.Add(filter);Panel.Children.Add(ingredient);
            ready=new Choice(Panel,"Products",["All","Ready only"],i=>{onlyReady=i==1;Reset();});
            Panel.Children.Add(count);Panel.Children.Add(cards);
            prev=Command("Previous",()=>Move(-1));next=Command("Next",()=>Move(1));
            navigation.Children.Add(prev);navigation.Children.Add(next);
            Panel.Children.Add(navigation);
            heading.Foreground=Brushes.LightSkyBlue;
            Panel.Children.Add(heading);Panel.Children.Add(actions);Panel.Children.Add(restock);Panel.Children.Add(description);
            clear=Command("Clear queue & target",()=>send(ActionId.Cancel,-1,0));
            Panel.Children.Add(clear);
            trial=Command("Propagation",()=>seeds.IsVisible=!seeds.IsVisible);
            Panel.Children.Add(trial);
            seeds.Children.Add(Label("Copy two fresh samples of a stable line. Use the genetics lab to compare parents or choose a new trait.",14));
            seeds.Children.Add(variety);
            seeds.Children.Add(Command("Copy cartridge",()=>Breed()));
            Panel.Children.Add(seeds);
            hunger=HungerRow(hungerHost,i=>send(ActionId.Mode,-1,i));
            reclaim=Command("Reclaim expired",()=>send(ActionId.Reclaim,-1,0));
            options=Command("More",()=>more.IsVisible=!more.IsVisible);
            more.Children.Add(reclaim);more.Children.Add(hungerHost);
            Panel.Children.Add(options);Panel.Children.Add(more);
            filter.SelectionChanged+=(_,_)=>Guard(Reset);
            ingredient.SelectionChanged+=(_,_)=>Guard(Reset);
            Switch(storage?Page.Eat:Page.Make);
        }
        void Breed(){
            int index=variety.SelectedIndex;
            if((uint)index<Crops.All.Length)send(ActionId.Propagate,(int)Crops.All[index].Id,0);
        }
        void Switch(Page target){
            page=target;onlyReady=false;
            binding=true;
            try{
                var dishes=(target==Page.Cookbook?all:local).Select(r=>Dish.Book[r.Index]).ToArray();
                var categories=new[]{target==Page.Cookbook?"All meal types":"All products"}
                    .Concat(dishes.Where(d=>d.Meal).Select(d=>d.Recipe.TypeName).Distinct())
                    .Concat(dishes.Select(d=>d.Group).Distinct().Order())
                    .Concat(dishes.Where(d=>d.Meal).Select(d=>"Benefit · "+d.Effect).Distinct().Order()).ToArray();
                filter.ItemsSource=categories;filter.SelectedIndex=0;
                var inputs=dishes.SelectMany(d=>d.Cost.Select(x=>Dish.Name(x.Id)).Concat(d.IceGrams>0?["Ice"]:Array.Empty<string>())).Distinct().Order().ToArray();
                ingredient.ItemsSource=new[]{"Any ingredient"}.Concat(inputs).ToArray();ingredient.SelectedIndex=0;
                filter.IsVisible=target!=Page.Eat&&dishes.Length>PageSize&&categories.Length>2;
                ingredient.IsVisible=target!=Page.Eat&&dishes.Length>PageSize;
            }finally{binding=false;}
            Reset();
        }
        void Reset(){if(!binding){offset=0;Move(0);}}
        void Move(int step){
            offset=Math.Max(0,offset+step);
            selected=confirm=-1;sources=details=false;
            Draw();
        }
        internal void Refresh(View v){
            state=v;
            binding=true;
            try{
                if(v.Seeds is {} seedsHere&&!variety.IsDropDownOpen&&
                    (variety.ItemsSource is not string[] old||!old.SequenceEqual(seedsHere))){
                    int id=variety.SelectedIndex;
                    variety.ItemsSource=seedsHere;variety.SelectedIndex=Math.Max(0,id);
                }
            }finally{binding=false;}
            Draw();
        }
        void Draw(){
            var live=state is {Enabled:true,Machine:not null};
            var rows=live?state!.Recipes??[]:[];
            bool hasFood=rows.Any(r=>Dish.Book[r.Index].Meal&&(r.Count+r.Suit)>0);
            eat.IsVisible=hasFood||page==Page.Eat;
            tabs.IsVisible=!storage&&(book.IsVisible||hasFood||page==Page.Eat);
            make.IsEnabled=page!=Page.Make;eat.IsEnabled=page!=Page.Eat;book.IsEnabled=page!=Page.Cookbook;
            ready.Row.IsVisible=live&&page==Page.Make;
            ready.Show(onlyReady?1:0);
            clear.IsVisible=live&&state!.Cooking;
            trial.IsVisible=live&&state!.Seeds!=null;
            if(!trial.IsVisible)seeds.IsVisible=false;
            options.IsVisible=live;
            if(!live)more.IsVisible=false;
            hungerHost.IsVisible=live&&state!.CanChangeMode;
            if(live)hunger(state!);
            var byId=rows.ToDictionary(r=>r.Index);
            var choice=filter.SelectedItem as string;
            var input=ingredient.SelectedItem as string;
            IEnumerable<RecipeRow> list;
            if(page==Page.Eat)list=rows.Where(r=>Dish.Book[r.Index].Meal&&(r.Suit>0||r.Count>0));
            else{
                list=(page==Page.Make?local:all).Select(r=>byId.TryGetValue(r.Index,out var current)&&current.Cook?current:r)
                    .Where(r=>{
                        var d=Dish.Book[r.Index];
                        return (!live||!onlyReady||r.Cook&&r.Available)&&
                            (filter.SelectedIndex<=0||d.Group==choice||d.Recipe.TypeName==choice||"Benefit · "+d.Effect==choice)&&
                            (ingredient.SelectedIndex<=0||input=="Ice"&&d.IceGrams>0||d.Cost.Any(c=>Dish.Name(c.Id)==input));
                    }).OrderByDescending(r=>r.Cook&&r.Available).ThenBy(r=>r.Label);
            }
            var result=list.ToArray();
            int pages=Math.Max(1,(result.Length+PageSize-1)/PageSize);
            offset=Math.Clamp(offset,0,pages-1);
            prev.IsEnabled=offset>0;next.IsEnabled=offset+1<pages;navigation.IsVisible=pages>1;
            count.Text=result.Length==0
                ?page==Page.Eat?"No fresh meals here or in your suit.":onlyReady?"Load ingredients or show all products.":"Choose another filter."
                :$"{(page==Page.Make?"Makes here":page==Page.Eat?"Available servings":"All stations")} · {result.Length} choices"+(pages>1?$" · {offset+1}/{pages}":"");
            var shown=result.Skip(offset*PageSize).Take(PageSize).ToArray();
            if(lastPage!=page||!shown.Select(Key).SequenceEqual(visible.Select(Key))){
                cards.Children.Clear();
                foreach(var row in shown){
                    int id=row.Index;
                    var dish=Dish.Book[id];
                    string note=page==Page.Eat?$"Here ×{row.Count} · Suit ×{row.Suit}":
                        !row.Cook&&page==Page.Cookbook?EquipmentGuide.Makers(dish):
                        row.Cook&&row.Available?"Ready to make":row.Cook?"Missing · "+row.Need:"";
                    var card=new StackPanel{Spacing=3};
                    var title=Label(row.Label,16);
                    title.Foreground=Brushes.LightSkyBlue;
                    card.Children.Add(title);
                    if(page!=Page.Eat)card.Children.Add(Label(dish.Ingredients,14));
                    if(note!=""){
                        var hint=Label(note,14);
                        if(row.Cook&&page!=Page.Eat)hint.Foreground=row.Available?Brushes.LimeGreen:Brushes.Gold;
                        card.Children.Add(hint);
                    }
                    var button=Command("",()=>{selected=id;confirm=-1;sources=details=false;Details();});
                    button.Content=card;
                    button.HorizontalAlignment=HorizontalAlignment.Stretch;
                    button.HorizontalContentAlignment=HorizontalAlignment.Stretch;
                    cards.Children.Add(button);
                }
            }
            visible=shown;lastPage=page;
            if(!visible.Any(x=>x.Index==selected)){selected=visible.FirstOrDefault()?.Index??-1;confirm=-1;sources=details=false;}
            Details();
        }
        static (int,bool,bool,int,int,string) Key(RecipeRow r)=>(r.Index,r.Cook,r.Available,r.Count,r.Suit,r.Need);
        void Details(){
            var row=visible.FirstOrDefault(r=>r.Index==selected);
            bool cook=row?.Cook==true&&page!=Page.Eat;
            bool target=state?.Target==selected;
            heading.IsVisible=description.IsVisible=actions.IsVisible=row!=null;
            heading.Text=row?.Label??"";
            description.Text=row==null?"":(details||page==Page.Eat?row.Details:
                Dish.Book[row.Index].Meal?Dish.Book[row.Index].Recipe.Summary:"")+
                (sources?"\n"+EquipmentGuide.Sources(Dish.Book[row.Index]):"");
            description.IsVisible=description.Text.Length>0;
            var key=(page,selected,confirm,cook,row?.Count>0,row?.Suit>0,target,sources,details);
            if(previous==key)return;
            previous=key;
            actions.Children.Clear();restock.Children.Clear();
            if(row==null)return;
            int id=row.Index;
            var dish=Dish.Book[id];
            if(cook){
                actions.Children.Add(Command("Queue 1",()=>send(ActionId.Prep,id,0)));
                actions.Children.Add(Command("Queue 5",()=>send(ActionId.Batch,id,0)));
                new Choice(restock,"Restock",["Keep 5","Off"],i=>send(ActionId.Stock,id,1-i)).Show(target?0:1);
            }
            void Eat(ActionId source){
                if(confirm!=(int)source){confirm=(int)source;Details();return;}
                confirm=-1;send(source,id,0);Details();
            }
            if(dish.Meal&&row.Count>0)actions.Children.Add(Command(confirm==(int)ActionId.Eat?"Confirm meal":"Eat here",()=>Eat(ActionId.Eat)));
            if(dish.Meal&&row.Suit>0)actions.Children.Add(Command(confirm==(int)ActionId.EatSuit?"Confirm suit meal":"Eat from suit",()=>Eat(ActionId.EatSuit)));
            if(page!=Page.Eat){
                actions.Children.Add(Command(sources?"Hide sources":"Ingredient sources",()=>{sources=!sources;Details();}));
                if(row.Details!="")actions.Children.Add(Command(details?"Less detail":"Details",()=>{details=!details;Details();}));
            }
        }
    }
}
