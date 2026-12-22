using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.VisualTree;
using Keen.Game2.Client.UI.TerminalScreen.ControlPanel;
using Keen.Game2.Client.UI.TerminalScreen.ControlPanel.Views;

namespace HaxHarvest.Game;

internal sealed partial class BlockSection
{
    // The workspace belongs to the open terminal and the selection that opened
    // it. No independent window, mouse capture or live server components.
    sealed class LabBrowser
    {
        readonly BlockControlsScreen screen;
        readonly Action<Experiment> submit;
        readonly Action reclaim;
        internal readonly Button Launch;
        readonly Border workspace=new(){Background=Brush.Parse("#0C1922"),Padding=new Thickness(18),ZIndex=100};
        enum Page { Goals, Crops, Parents, Trait, Review, Jobs }
        Page page;
        readonly StackPanel body=new(){Spacing=10,MaxWidth=820,HorizontalAlignment=HorizontalAlignment.Stretch,Margin=new Thickness(10)};
        readonly TextBlock status=Label("",15),progress=Label("",15);
        readonly ScrollViewer scroll=new(){HorizontalScrollBarVisibility=Avalonia.Controls.Primitives.ScrollBarVisibility.Disabled,
            VerticalScrollBarVisibility=Avalonia.Controls.Primitives.ScrollBarVisibility.Auto};
        readonly Button back,home;
        Grid? host;
        LabView? view;
        Species id=Species.Tomato;
        Study mode;
        Parent? a,b;
        Strain trait=Strain.Yield;
        string family="All families";
        bool local;
        static readonly IBrush Mint=Brush.Parse("#6DE2CA"),Gold=Brush.Parse("#FFCA72"),Blue=Brush.Parse("#90CBF5");
        void Note(string text,int size=16,IBrush? color=null){
            var label=Label(text,size);
            if(color!=null)label.Foreground=color;
            body.Children.Add(label);
        }
        // The stock MethodButton template constrains height and clips long labels.
        static Button Choice(string text,Action click,bool active=false){
            var button=new Button{
                Content=Label(text,16),HorizontalAlignment=HorizontalAlignment.Stretch,
                HorizontalContentAlignment=HorizontalAlignment.Stretch,
                Padding=new Thickness(12,9),MinHeight=42,Height=double.NaN,MaxHeight=double.PositiveInfinity,
                Background=Brush.Parse(active?"#136359":"#203B4C"),Foreground=Brushes.White
            };
            button.Click+=(_,_)=>Guard(click);
            return button;
        }
        Button Add(string text,Action click,bool active=false){
            var button=Choice(text,click,active);body.Children.Add(button);return button;
        }
        static string Goal(Study s)=>s switch{
            Study.Cross=>"Breed a strain",Study.Discover=>"Research a new crop",Study.Synthesize=>"Make a seed cartridge",
            Study.Clone=>"Copy a strain",Study.Sequence=>"Archive a sample",_=>"Make trimmings"
        };
        internal LabBrowser(BlockControlsScreen screen,Action<Experiment> submit,Action reclaim){
            this.screen=screen;this.submit=submit;this.reclaim=reclaim;
            Launch=Choice("Open laboratory",Open,true);
            var grid=new Grid{RowDefinitions=new RowDefinitions("*,Auto")};
            scroll.Content=body;
            grid.Children.Add(scroll);
            var nav=new Grid{ColumnDefinitions=new ColumnDefinitions("*,*,2*"),Margin=new Thickness(0,8,0,0)};
            back=Choice("Back",Back);
            home=Choice("Lab home",()=>Go(Page.Goals));
            var close=Choice("Control Panel",Close);
            int col=0;
            foreach(var control in new[]{back,home,close}){
                control.Margin=new Thickness(3,0);Grid.SetColumn(control,col++);nav.Children.Add(control);
            }
            Grid.SetRow(nav,1);grid.Children.Add(nav);
            workspace.Child=grid;
        }
        void Open(){
            if(view==null||host!=null)return;
            var panel=screen.GetVisualAncestors().OfType<ControlPanelScreen>().FirstOrDefault();
            host=panel?.Content as Grid??screen.Content as Grid;
            if(host==null)return;
            Grid.SetRowSpan(workspace,Math.Max(1,host.RowDefinitions.Count));
            Grid.SetColumnSpan(workspace,Math.Max(1,host.ColumnDefinitions.Count));
            host.Children.Add(workspace);
            Go(Page.Goals);
        }
        internal void Close(){
            host?.Children.Remove(workspace);host=null;
        }
        internal void Refresh(View snapshot){
            var old=view;
            view=snapshot.Lab;
            Launch.IsEnabled=view!=null;
            if(view==null){Close();return;}
            status.Text=$"{view.State.Known.Length} / {Crops.All.Length} archived    ·    {view.State.Jobs.Length} / {(view.Compact?1:3)} bays busy    ·    {view.Status}";
            progress.Text=view.State.Jobs.Length==0?"No active projects.":string.Join("\n",view.State.Jobs.Select((j,n)=>$"Bay {n+1}    {j.Label}"));
            if(host!=null&&(old==null||!view.Samples.SequenceEqual(old.Samples)||view.Blanks!=old.Blanks||
                view.Nutrients!=old.Nutrients||!view.State.Known.SequenceEqual(old.State.Known)||
                view.State.Jobs.Length!=old.State.Jobs.Length))Draw();
        }
        void Go(Page next){page=next;Draw();scroll.Offset=default;}
        void Back()=>Go(page switch{
            Page.Review when mode==Study.Cross=>Page.Trait,
            Page.Review when mode==Study.Clone=>Page.Parents,
            Page.Trait=>Page.Parents,Page.Review or Page.Parents=>Page.Crops,_=>Page.Goals
        });
        bool Known(Species crop)=>view!.State.Known.Contains(crop);
        void Start(Study s){
            mode=s;family="All families";local=false;
            Go(Page.Crops);
        }
        void Choose(Species crop){
            id=crop;a=b=null;trait=Strain.Yield;
            Go(mode is Study.Cross or Study.Clone?Page.Parents:Page.Review);
        }
        void Draw(){
            if(view==null||host==null)return;
            body.Children.Clear();
            back.IsEnabled=home.IsEnabled=page!=Page.Goals;
            body.Children.Add(status);
            if(page==Page.Goals){
                Note("Genetics laboratory",24,Mint);
                Note("First crop? Make starter cartridges in the Assembler and grow them in separate plots. Move fresh produce into this lab to begin.");
                void Task(Study s,string help)=>Add(Goal(s)+"\n"+help,()=>Start(s));
                Task(Study.Discover,"Combine donor crops to unlock a variety.");
                Task(Study.Cross,"Choose two harvests and test a new trait over three harvests.");
                Task(Study.Synthesize,"Write an archived variety to a blank cartridge.");
                Task(Study.Clone,"Preserve the traits of a stable strain.");
                Task(Study.Sequence,"Unlock a variety from produce you already have.");
                Task(Study.Trim,"Turn spare crops into material for a nutrient recycler.");
                Add("Research bays and inventory",()=>Go(Page.Jobs),true);
                return;
            }
            if(page==Page.Jobs){
                Note("Research bays",22,Mint);
                body.Children.Add(progress);
                Note("Leave the lab powered. Completed cartridges wait here if the output is full.");
                Note($"In storage   ·   {view.Blanks} blanks   ·   {view.Nutrients} nutrients",18,Blue);
                Add("Reclaim expired samples",reclaim);
                foreach(var s in view.Samples)
                    Note($"{Dish.Name(s.Id)} × {s.Count}   ·   "+(s.Cartridge?"Cartridge · "+s.Parent.Line.Name:"Plot "+s.Parent.Label));
                return;
            }
            bool breed=mode==Study.Cross;
            int steps=breed?4:mode==Study.Clone?3:2;
            int step=page switch{Page.Crops=>1,Page.Parents=>2,Page.Trait=>3,_=>steps};
            Note($"{Goal(mode)}    ·    {step} / {steps}",22,Mint);
            if(page==Page.Crops){
                Note(mode switch{
                    Study.Discover=>"Pick a variety to see its donors. Foundation crops are the easiest to unlock.",
                    Study.Sequence=>"Choose an unarchived variety. You need two fresh units of it.",
                    Study.Cross=>"Pick a crop with at least two fresh units from each of two different plots.",
                    Study.Clone=>"Choose a crop with a stable harvest in this lab.",
                    Study.Trim=>"Choose spare produce. Two batches of trimmings can supply one nutrient.",
                    _=>"Choose an archived crop. You need one blank from the Assembler."
                });
                var families=new[]{"All families"}.Concat(Crops.All.Select(c=>c.Family).Distinct().Order()).ToArray();
                var combo=new ComboBox{ItemsSource=families,SelectedIndex=Array.IndexOf(families,family),HorizontalAlignment=HorizontalAlignment.Stretch};
                combo.SelectionChanged+=(_,_)=>{
                    if(combo.SelectedItem is string key&&key!=family)
                        Avalonia.Threading.Dispatcher.UIThread.Post(()=>Guard(()=>{if(body.Children.Contains(combo)){family=key;Draw();}}));
                };
                body.Children.Add(combo);
                Add(local?"Showing lab produce   ·   Show all":"Show only produce in this lab",()=>{local=!local;Draw();},local);
                int Count(Species crop)=>view.Samples.Where(s=>s.Id==crop&&!s.Cartridge).Sum(s=>s.Count);
                var options=Genetics.Book.Values.Where(g=>(family==families[0]||Crops.ById[g.Crop].Family==family)&&
                    (!local||Count(g.Crop)>0)&&(mode switch{
                        Study.Discover or Study.Sequence=>!Known(g.Crop),Study.Synthesize=>Known(g.Crop),_=>true
                    })).OrderBy(g=>g.Tier).ThenByDescending(g=>Count(g.Crop)>0).ThenBy(g=>Dish.Name(g.Crop)).ToArray();
                if(options.Length==0)Note("No matches. Change the filter or try a different project.",16,Gold);
                foreach(var group in options.GroupBy(g=>g.Class)){
                    Note(group.Key,18,Blue);
                    foreach(var g in group){
                        var crop=g.Crop;
                        Add($"{Dish.Name(crop)}    ·    {Count(crop)} fresh",()=>Choose(crop));
                    }
                }
                return;
            }
            var spec=Crops.ById[id];
            Note($"{spec.Name}    ·    {EquipmentGuide.Source(spec)}",18,Blue);
            var samples=view.Samples.Where(s=>s.Id==id&&!s.Cartridge).ToArray();
            if(page==Page.Parents){
                Note(breed?"Choose parent A, then B from a different plot. Shared traits pass down first, followed by A’s traits.":"Pick a stable harvest. Its traits and vigor will be preserved.");
                var choices=samples.Where(s=>s.Parent.Line.Stable&&s.Count>=2&&(!breed||s.Parent.Plot!=Guid.Empty)).ToArray();
                if(!choices.Any(s=>s.Parent==a))a=b=null;
                if(!choices.Any(s=>s.Parent==b))b=null;
                if(choices.Length==0||breed&&choices.Select(s=>s.Parent.Plot).Distinct().Count()<2)
                    Note(breed?"Bring two fresh units per plot from two different plots. Finish any three-harvest trials first.":"Bring two fresh units from the same stable harvest.",16,Gold);
                foreach(var sample in samples){
                    var p=sample.Parent;
                    var label=$"Plot {p.Label}   ·   {sample.Count} fresh";
                    if(!choices.Contains(sample)){Note(label+"   ·   "+(!p.Line.Stable?"Trial unfinished":sample.Count<2?"Need two units":"Unknown plot"),15,Gold);continue;}
                    bool chosen=a==p||b==p;
                    string action=!breed?"Copy":a==p?"A   ·   Reset":b==p?"B   ·   Remove":a==null?"Use as A":"Use as B";
                    Add(action+"   ·   "+label,()=>{
                        if(!breed){a=p;Go(Page.Review);return;}
                        if(a==p)a=b=null;
                        else if(a==null)a=p;
                        else b=b==p?null:p;
                        Draw();
                    },chosen).IsEnabled=!breed||a==p||a?.Plot!=p.Plot;
                }
                if(breed)Add("Choose a trait",()=>Go(Page.Trait),true).IsEnabled=a!=null&&b!=null;
                return;
            }
            if(page==Page.Trait){
                Note("Select a trial trait to preview the harvest. Up to two other traits can be inherited immediately.");
                foreach(var t in Genetics.Traits)
                    Add($"{t}   ·   {Genetics.Effect(t)}",()=>{trait=t;Go(Page.Review);},trait==t);
                return;
            }
            var experiment=new Experiment(mode,id,trait,a,b);
            var plan=Genetics.Plan(experiment,Known(id));
            if(plan==null){Note("This selection has changed. Go back and choose again.",16,Gold);return;}
            Note($"Supplies in this lab   ·   {plan.Seconds*(view.Compact?2:1)/60m:0.#} min",18,Mint);
            void Need(string label,int have,int need)=>Note($"{label}    {have} / {need}"+(have<need?$"   ·   Need {need-have} more":"   ·   Ready"),16,have>=need?Mint:Gold);
            if(plan.Blanks>0)Need("Empty cartridge",view.Blanks,plan.Blanks);
            foreach(var cost in plan.Costs)Need(Dish.Name(cost.Id)+(cost.Grade>1?$" · grade ≥{cost.Grade}":"")+
                (cost.Parent==null?"":cost.Parent==a?" · Parent A":" · Parent B"),view.Available(cost),cost.Units);
            if(mode==Study.Discover){
                foreach(var cost in plan.Costs.Where(c=>Crops.ById.ContainsKey(c.Id)&&view.Available(c)<c.Units)){
                    var donor=Crops.ById[cost.Id];
                    Note($"{donor.Name}   ·   {EquipmentGuide.Source(donor)}");
                    if(!Known(donor.Id))Add("Research "+donor.Name,()=>Choose(donor.Id));
                }
                if(Genetics.Book[id].Grade>1)Note("Tend the crop and grow it in its preferred gravity for better grades.");
                Note("Unlocks the variety and produces one seed cartridge.");
            }else if(mode==Study.Cross||mode==Study.Clone){
                var result=plan.Result;
                Note(result.Name,18,Blue);
                var stable=result with{Trials=3,Credit=300};
                var site=spec.Fits(Site.Bed)?Site.Bed:spec.Fits(Site.Culture)?Site.Culture:Site.Rack;
                var preview=new Slot(site);
                preview.Start(id,stable);preview.Evaluate(site==Site.Bed?1:0);
                Note($"Stable forecast · {site}\n{preview.Output} produce   ·   grade {preview.Grade}/5   ·   {preview.Period(spec,site==Site.Bed?1:0)/60} min   ·   {preview.Growth.Cycle/1000m:0.###} kg ice");
                if(breed)Note($"Plant the trial cartridge. Harvest three times to activate {trait}. Then copy the stable strain to preserve it.",16,Gold);
            }else Note(mode switch{
                Study.Trim=>"Put the resulting dead plant matter into a nutrient recycler.",
                Study.Sequence=>"Archives the base genome. Use Copy to preserve a particular strain.",
                _=>"Makes a base seed cartridge. Plant it in a compatible seed feed."
            });
            if(view.Blanks<plan.Blanks)Note("Make empty cartridges in the Assembler.",15,Gold);
            if(plan.Costs.Any(c=>c.Id==Species.Nutrient&&view.Nutrients<c.Units))Note("Recycle two batches of trimmings for one nutrient.",15,Gold);
            bool open=view.State.Jobs.Length<(view.Compact?1:3);
            Note("Starting uses the listed supplies. Work continues with the terminal closed.",15);
            Add(open?view.Ready(plan)?"Start project":"Waiting for supplies":"All bays busy",()=>{submit(experiment);Go(Page.Jobs);},true).IsEnabled=open&&view.Ready(plan);
        }
    }
}
