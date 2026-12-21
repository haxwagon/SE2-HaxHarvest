using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Keen.VRage.Multiplayer.SecureIds;

namespace HaxHarvest.Game;
internal sealed partial class BlockSection
{
    Channel? bound;
    Selection? selection;
    Action? update;
    void Disconnect()
    {
        if(bound!=null && selection!=null)Interlocked.CompareExchange(ref bound.Active,null,selection);
        bound=null;selection=null;update=null;
    }
    void Refresh()
    {
        if(selection is not {} item)return;
        if(Hooks.Current!=bound){
            if(bound!=null){Clear();return;}
            bound=Hooks.Current;
        }
        if(bound!=null){
            Interlocked.Exchange(ref item.Seen,Environment.TickCount64);
            Interlocked.Exchange(ref bound.Active,item);
        }
        update?.Invoke();
    }
    Control Create(EntityId id)
    {
        var item=selection=new(id);
        var title=Label("HaxHarvest",19);
        var info=Label("",15);
        var help=Label("Each numbered seed feed supplies only its matching plot. Pick ripe crops with Harvest. Empty each harvest stack to free its plot.",14);
        var gauge=new StackPanel{Orientation=Orientation.Horizontal,Spacing=3,IsVisible=false};
        var bars=Enumerable.Range(0,10).Select(_=>new Border{Width=18,Height=10}).ToArray();
        foreach(var bar in bars)gauge.Children.Add(bar);
        var rows=new StackPanel{Spacing=5};
        var controls=new WrapPanel();
        var root=new StackPanel{Spacing=7,Children={title,info,gauge,controls,rows,help}};
        View? displayed=null;
        Site configured=0;
        void Send(ActionId action,int index=-1){
            if(!Matches()||bound==null||bound!=Hooks.Current||bound.Closed||
               Volatile.Read(ref bound.Active)!=item||displayed is not {Enabled:true})return;
            Interlocked.CompareExchange(ref item.Pending,new CommandTicket(action,displayed.Revision,Environment.TickCount64,index),null);
        }
        var harvest=Command("Harvest ripe",()=>Send(ActionId.Harvest));
        controls.Children.Add(harvest);
        var galley=new StackPanel{Spacing=6,IsVisible=false};
        root.Children.Insert(2,galley);
        var meals=new List<Button>();
        for(int n=0;n<Dish.Book.Length;n++){
            int i=n;
            var dish=Dish.Book[i];
            var eat=Command("Eat",()=>Send(ActionId.Eat,i));
            meals.Add(eat);
            galley.Children.Add(Label($"{dish.Recipe.Name}   ·   {dish.Work/60} min   ·   +{dish.Recipe.Food} food"));
            galley.Children.Add(Label($"{dish.Ingredients}   ·   {dish.Effect} for {dish.Recipe.Minutes} min",14));
            galley.Children.Add(new WrapPanel{Children={Command("Cook 1",()=>Send(ActionId.Prep,i)),
                Command("Cook 5",()=>Send(ActionId.Batch,i)),eat}});
        }
        var cancel=Command("Clear queue",()=>Send(ActionId.Cancel));
        galley.Children.Add(cancel);
        galley.Children.Add(Label("Uses ingredients in this kitchen. Eating a portion replaces the active meal effect.",14));
        var lines=new List<(TextBlock Label,Button Tend,Button Pick)>();
        bool built=false;
        update=()=>{
            var v=item.Snapshot;
            if(v==displayed)return;
            displayed=v;
            info.Text=v.Text;
            gauge.IsVisible=v.Bars>=0;
            if(gauge.IsVisible){
                var ink=v.Bars<=2?Brushes.Tomato:v.Bars<=4?Brushes.Gold:Brushes.LimeGreen;
                for(int i=0;i<bars.Length;i++)bars[i].Background=i<v.Bars?ink:Brushes.DimGray;
            }
            rows.IsVisible=controls.IsVisible=help.IsVisible=v.Enabled&&v.Rows!=null;
            galley.IsVisible=v.Enabled&&v.Servings!=null;
            if(v.Servings is {} counts){
                cancel.IsVisible=v.Cooking;
                for(int i=0;i<meals.Count;i++){
                    meals[i].Content=$"Eat ({counts[i]})";
                    meals[i].IsEnabled=counts[i]>0;
                }
            }
            if(!v.Enabled)return;
            if(!built||v.Site!=configured){
                built=true;configured=v.Site;
                rows.Children.Clear();lines.Clear();
                title.Text="HaxHarvest   /   "+(v.Servings!=null?"Kitchen":v.Rows==null?"Ice processor":v.Site+" · "+v.Rows.Length+(v.Rows.Length==1?" spot":" spots"));
                for(int i=0;i<(v.Rows?.Length??0);i++){
                    int idx=i;
                    var label=Label("",15);
                    var tend=Command("Tend +1",()=>Send(ActionId.Tend,idx));
                    var pick=Command("Harvest",()=>Send(ActionId.Harvest,idx));
                    lines.Add((label,tend,pick));
                    rows.Children.Add(label);
                    rows.Children.Add(new WrapPanel{Children={tend,pick}});
                }
            }
            if(v.Rows==null)return;
            harvest.IsVisible=v.Rows.Length>1&&v.Rows.Any(r=>r.Ready);
            for(int i=0;i<lines.Count;i++){
                var line=lines[i];var row=v.Rows[i];
                line.Label.Text=$"Plot {i+1}    {row.Text}";
                line.Tend.IsVisible=row.CanTend;
                line.Pick.IsVisible=row.Ready;
            }
        };
        update();
        return root;
    }
}
