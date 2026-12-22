using System.Runtime.CompilerServices;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using Keen.Game2.Client.UI.TerminalScreen.Character;
using SE2Core;

namespace HaxHarvest.Game;

// Put the food controls below the normal suit inventory. No input overrides.
[FeatureDeclarations]
internal sealed class SuitMenu
{
    static readonly ConditionalWeakTable<CharacterScreen,SuitMenu> Attached=new();
    static Feature feature=null!;
    public static void Declare()=>feature=Feature.Define("HaxHarvest suit meals",f=>
        f.Postfix(typeof(CharacterScreen),"OnLoaded",typeof(SuitMenu),nameof(Loaded)));
    static void Loaded(CharacterScreen __instance){
        try{
            if(__instance.FindControl<Border>("PART_InventoryBorder")?.Parent is Grid grid)
                Attached.GetValue(__instance,s=>new SuitMenu(s,grid)).timer.Start();
        }catch(Exception ex){Feature.HookFailed(typeof(SuitMenu),nameof(Loaded),ex);}
    }
    readonly DispatcherTimer timer=new(){Interval=TimeSpan.FromMilliseconds(200)};
    readonly CharacterScreen host;
    readonly TextBlock status=new(){Foreground=Brushes.White,FontSize=16,TextWrapping=TextWrapping.Wrap};
    readonly TextBlock detail=new(){Foreground=Brushes.LightSkyBlue,FontSize=15,TextWrapping=TextWrapping.Wrap};
    readonly ComboBox food=new(){Width=285};
    readonly Button eat=new(){Name="MethodButton",Content="Eat",MinWidth=112,MinHeight=36};
    readonly StackPanel area=new(){Margin=new Thickness(24,4,16,8),Spacing=5,IsVisible=false};
    Channel? owner;
    Selection item=new(default);
    View? view;
    int confirm=-1;
    SuitMenu(CharacterScreen host,Grid grid){
        this.host=host;
        Grid.SetRow(area,grid.RowDefinitions.Count);
        grid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        grid.Children.Add(area);
        area.Children.Add(status);
        area.Children.Add(new StackPanel{Orientation=Orientation.Horizontal,Spacing=8,Children={food,eat}});
        area.Children.Add(detail);
        food.SelectionChanged+=(_,_)=>feature.Run(Selected);
        eat.Click+=(_,_)=>feature.Run(Submit);
        timer.Tick+=(_,_)=>feature.Run(Update);
        host.DetachedFromVisualTree+=(_,_)=>{timer.Stop();Unbind();};
    }
    void Unbind(){
        if(owner!=null)Interlocked.CompareExchange(ref owner.Suit,null,item);
        owner=null;item=new(default);view=null;area.IsVisible=false;confirm=-1;
    }
    RecipeRow? Row()=>view?.Recipes is {} choices&&(uint)food.SelectedIndex<choices.Length?choices[food.SelectedIndex]:null;
    void Selected(){
        confirm=-1;eat.Content="Eat";
        detail.Text=Row()?.Details??"";
    }
    void Submit(){
        if(!host.IsEffectivelyVisible||owner==null||owner!=Hooks.Current||owner.Closed||
           Volatile.Read(ref owner.Suit)!=item||Row() is not {} row||view==null)return;
        if(confirm!=row.Index){confirm=row.Index;eat.Content="Confirm";return;}
        Interlocked.CompareExchange(ref item.Pending,new CommandTicket(ActionId.EatSuit,view.Revision,Environment.TickCount64,row.Index),null);
        Selected();
    }
    void Update(){
        var link=Hooks.Current;
        if(owner!=link||!host.IsEffectivelyVisible||link?.Closed==true){
            if(owner!=null)Unbind();
            if(!host.IsEffectivelyVisible||link?.Closed==true)return;
        }
        if(link==null)return;
        owner=link;
        Interlocked.Exchange(ref item.Seen,Environment.TickCount64);
        Interlocked.Exchange(ref link.Suit,item);
        var next=item.Snapshot;
        if(view==next||food.IsDropDownOpen)return;
        var old=Row()?.Index;
        view=next;
        area.IsVisible=next.Enabled;
        status.Text=next.Text;
        var meals=next.Recipes??[];
        food.IsVisible=eat.IsVisible=meals.Length>0;
        var options=meals.Select(r=>$"{r.Label} ×{r.Suit}").ToArray();
        if(food.ItemsSource is not string[] previous||!previous.SequenceEqual(options)){
            food.ItemsSource=options;
            food.SelectedIndex=meals.Length>0?Math.Max(0,Array.FindIndex(meals,r=>r.Index==old)):-1;
            Selected();
        }
        detail.Text=Row()?.Details??"Carry a prepared meal to eat from your suit.";
    }
}

internal sealed partial class FarmServer
{
    long suitRevision;
    void ShowSuit(Channel link,Selection menu,CommandTicket? ticket,Items d,long now){
        if(!FindPlayer(link.Server)||SuitBag() is not {} bag){menu.Snapshot=new("Waiting for engineer.");return;}
        string answer="";
        if(ticket is {Action:ActionId.EatSuit}&&ticket.Revision==suitRevision&&now-ticket.At is >=0 and <=750&&
            Volatile.Read(ref link.Suit)==menu&&!link.Closed){
            suitRevision++;answer=" · "+Eat(bag,d,ticket.Slot);SaveCook(link.Server);
        }
        var rows=new List<RecipeRow>();
        foreach(var def in bag.Items.ToArray().Select(s=>s.Definition).Distinct()){
            int i=Array.IndexOf(d.Meals,def);
            if(i<0||!Dish.Book[i].Meal)continue;
            var fresh=Lots(bag,def).Where(l=>!l.Spoiled).OrderBy(l=>l.Left).ToArray();
            if(fresh.FirstOrDefault() is not {} first)continue;
            var dish=Dish.Book[i];
            var plate=dish.Recipe.Prepare(first.Credits,first.Quality.Grade);
            string replaces=hunger.Buff>0&&hunger.Active!=plate.Role?$" · Replaces {hunger.Active}":"";
            string info=$"{dish.Recipe.TypeName} · Food {hunger.Remaining} → {Math.Min(100,hunger.Remaining+plate.Food)} · {dish.Effect} {plate.Strength:0.##%} for {plate.Seconds/60m:0.#} min · Best within {first.TimeLeft()}{replaces}";
            rows.Add(new(i,dish.Recipe.Name,info,false,false,0,fresh.Sum(l=>l.Units)));
        }
        FarmProfiles.Flush(bag.Entity);
        menu.Snapshot=new(hunger.Summary+(hunger.Active==Benefit.Surveyor?link.Sensors.Signal:"")+answer,suitRevision,Enabled:true,Recipes:rows.ToArray());
    }
}
