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
    Action? closeLab;
    void Disconnect()
    {
        closeLab?.Invoke();closeLab=null;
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
    static Control CropList(Site site){
        var crops=EquipmentGuide.CropsFor(site);
        var items=new StackPanel{Spacing=5,IsVisible=false};
        var open=Command($"Compatible crops ({crops.Length})",()=>items.IsVisible=!items.IsVisible);
        var family=new ComboBox{HorizontalAlignment=HorizontalAlignment.Stretch,
            ItemsSource=new[]{"All crops"}.Concat(crops.Select(c=>c.Family).Distinct().Order()).ToArray(),SelectedIndex=0};
        var list=new StackPanel{Spacing=5};
        int page=0;
        void Draw(){
            var rows=crops.Where(c=>family.SelectedIndex<=0||c.Family==family.SelectedItem as string).ToArray();
            list.Children.Clear();
            foreach(var crop in rows.Skip(page*4).Take(4)){
                var title=Label($"{crop.Name} · {crop.Yield} per harvest",15);
                title.Foreground=Brushes.LightSkyBlue;
                list.Children.Add(title);
                list.Children.Add(Label(EquipmentGuide.Inputs(crop,site),14));
            }
            if(rows.Length<=4)return;
            var back=Command("Previous",()=>{if(page>0)page--;Draw();});
            var next=Command("Next",()=>{if((page+1)*4<rows.Length)page++;Draw();});
            back.IsEnabled=page>0;next.IsEnabled=(page+1)*4<rows.Length;
            list.Children.Add(new WrapPanel{Children={back,next,Label($"{page+1} / {(rows.Length+3)/4}",14)}});
        }
        items.Children.Add(Label("The Assembler makes six starter varieties and blanks. Research other varieties at a genetics laboratory. Load a cartridge and connect an ice processor.",14));
        items.Children.Add(family);items.Children.Add(list);
        family.SelectionChanged+=(_,_)=>Guard(()=>{page=0;Draw();});
        Draw();
        return new StackPanel{Children={open,items}};
    }
    static Action<View> HungerRow(Panel parent,Action<int> set){
        var normal=new Choice(parent,"Hunger",["Standard","Expedition"],i=>set(i==0?0:2));
        var creative=new Choice(parent,"Hunger",["Standard","Expedition","Creative"],i=>set(i==0?0:i==1?2:1));
        normal.Row.IsVisible=creative.Row.IsVisible=false;
        return v=>{
            normal.Row.IsVisible=!v.Creative;creative.Row.IsVisible=v.Creative;
            var row=v.Creative?creative:normal;
            row.Row.IsEnabled=v.Enabled;
            row.Show(v.Hunger==Difficulty.Standard?0:v.Hunger==Difficulty.Expedition?1:2);
        };
    }
    Control CreateGroup(){
        var blocks=selected!.Select(b=>b.VisualsDetailModel!.BlockDefinition!.Guid).ToArray();
        var members=selected!.Select(b=>new Selection(b.Model.EntityId)).ToArray();
        var item=selection=members[0];
        item.Members=members;
        var info=Label("Reading selected blocks…");
        var body=new StackPanel{Spacing=6,Children={Label($"Harvest · {members.Length} blocks",19),info}};
        var buttons=new WrapPanel();
        Action<View>? refreshModes=null;
        void Send(ActionId action,int index=-1,int choice=0){
            if(!Matches()||bound==null||bound!=Hooks.Current||bound.Closed||Volatile.Read(ref bound.Active)!=item)return;
            var state=item.Snapshot;
            if(!state.Enabled)return;
            Interlocked.CompareExchange(ref item.Pending,new CommandTicket(action,state.Revision,Environment.TickCount64,index,choice),null);
        }
        if(blocks.All(Content.IsGrower)){
            buttons.Children.Add(Command("Harvest ripe",()=>Send(ActionId.Harvest)));
        }else if(blocks.All(Content.Stations.ContainsKey)){
            var stations=blocks.Select(b=>Content.Stations[b]).Distinct().ToArray();
            if(!stations.Contains(Station.Genetics)){
                var recipes=EquipmentGuide.Products[stations[0]].Where(i=>stations.All(m=>EquipmentGuide.Products[m].Contains(i))).ToArray();
                if(recipes.Length>0){
                    var pick=new ComboBox{ItemsSource=recipes.Select(i=>Dish.Book[i].Recipe.Name).ToArray(),SelectedIndex=0,
                        HorizontalAlignment=HorizontalAlignment.Stretch};
                    body.Children.Add(Label("Recipes shared by every station · quantities per station",14));
                    body.Children.Add(pick);
                    void Recipe(string name,ActionId op)=>buttons.Children.Add(Command(name,()=>{
                        if((uint)pick.SelectedIndex<recipes.Length)Send(op,recipes[pick.SelectedIndex]);
                    }));
                    Recipe("Queue 1",ActionId.Prep);Recipe("Queue 5",ActionId.Batch);
                    var keep=new Choice(body,"Restock",["Keep 5","Off"],i=>{
                        if((uint)pick.SelectedIndex<recipes.Length)Send(ActionId.Stock,recipes[pick.SelectedIndex],1-i);
                    });
                    void RefreshTarget(View v){
                        keep.Row.IsEnabled=v.Enabled;
                        keep.Show((uint)pick.SelectedIndex<recipes.Length?Common(v.Targets??[],id=>id==recipes[pick.SelectedIndex]?0:1):-1);
                    }
                    pick.SelectionChanged+=(_,_)=>Guard(()=>RefreshTarget(item.Snapshot));
                    refreshModes+=RefreshTarget;
                }
                if(stations.All(m=>EquipmentGuide.Products[m].Length>0))
                    buttons.Children.Add(Command("Clear queue & target",()=>Send(ActionId.Cancel)));
                if(stations.All(m=>m==Station.Prep)){
                    var crop=new ComboBox{ItemsSource=Crops.All.Select(c=>c.Name).ToArray(),SelectedIndex=0,
                        HorizontalAlignment=HorizontalAlignment.Stretch};
                    body.Children.Add(Label("Propagation · one copy per counter",14));
                    body.Children.Add(crop);
                    buttons.Children.Add(Command("Copy cartridge",()=>{
                        if((uint)crop.SelectedIndex<Crops.All.Length)Send(ActionId.Propagate,(int)Crops.All[crop.SelectedIndex].Id);
                    }));
                }
                refreshModes+=HungerRow(body,i=>Send(ActionId.Mode,-1,i));
            }
            buttons.Children.Add(Command("Reclaim expired",()=>Send(ActionId.Reclaim)));
        }
        body.Children.Add(buttons);
        if(buttons.Children.Count==0)body.Children.Add(Label("No shared production controls. Select a block to see its details.",14));
        update=()=>{info.Text=item.Snapshot.Text;buttons.IsEnabled=item.Snapshot.Enabled;refreshModes?.Invoke(item.Snapshot);};
        return body;
    }
    Control Create(EntityId id,Guid definition)
    {
        var item=selection=new(id);
        bool grower=Content.IsGrower(definition), pump=Content.IsPump(definition);
        var site=Content.SiteOf(definition);
        var station=Content.Stations.GetValueOrDefault(definition);
        bool compact=Content.Compact.Contains(definition);
        string name=grower?site switch{
            Site.Bed=>definition==Content.CompactBed?"Compact garden bed":"Garden bed",
            Site.Culture=>definition==Content.CulturePod?"Culture pod":"Culture cabinet",
            Site.Rack=>"Hydroponic rack",_=>"Hydroponic pod"
        }:pump?definition==Content.Large?"Large ice processor":"Ice processor":EquipmentGuide.Name(station,compact);
        var title=Label("HaxHarvest   /   "+name,19);
        string purpose=grower?site switch{
            Site.Bed=>"Grow crops in sunlight with ≥0.30 g into the soil. Keep the bed upright.",
            Site.Culture=>"Grow cultures without sunlight at any gravity.",
            _=>"Grow plants in any orientation. Some crops require low gravity."
        }:pump?$"Melt ice and circulate water to growers. Supply up to {2*Content.PumpUnits(definition)} kg/min. Put ice here and connect the yellow ports both ways.":EquipmentGuide.Purpose(station,compact);
        var info=Label("",15);
        var help=Label("Each numbered seed feed supplies only its matching plot. Pick ripe crops with Harvest. Empty each harvest stack to free its plot.",14);
        var gauge=new StackPanel{Orientation=Orientation.Horizontal,Spacing=3,IsVisible=false};
        var bars=Enumerable.Range(0,10).Select(_=>new Border{Width=18,Height=10}).ToArray();
        foreach(var bar in bars)gauge.Children.Add(bar);
        var rows=new StackPanel{Spacing=5};
        var controls=new WrapPanel();
        var root=new StackPanel{Spacing=7,Children={title,Label(purpose,15),info,gauge,controls,rows,help}};
        if(grower)root.Children.Insert(3,CropList(site));
        View? displayed=null;
        Site configured=0;
        void Send(ActionId action,int index=-1,int choice=0){
            if(!Matches()||bound==null||bound!=Hooks.Current||bound.Closed||
               Volatile.Read(ref bound.Active)!=item||displayed is not {Enabled:true})return;
            Interlocked.CompareExchange(ref item.Pending,new CommandTicket(action,displayed.Revision,Environment.TickCount64,index,choice),null);
        }
        var harvest=Command("Harvest ripe",()=>Send(ActionId.Harvest));
        controls.Children.Add(harvest);
        LabBrowser? browser=null;
        if(!grower&&!pump&&station==Station.Genetics){
            browser=new LabBrowser(screen,e=>{
                if(!Matches()||bound==null||bound!=Hooks.Current||bound.Closed||Volatile.Read(ref bound.Active)!=item||
                    displayed is not {Enabled:true,Lab:not null})return;
                Interlocked.CompareExchange(ref item.Pending,new CommandTicket(ActionId.Study,displayed.Revision,
                    Environment.TickCount64,Research:e),null);
            },()=>Send(ActionId.Reclaim));
            closeLab=browser.Close;
            root.Children.Insert(3,browser.Launch);
        }
        var galley=grower||pump||browser!=null?null:new RecipeBrowser(station,Send);
        if(galley!=null)root.Children.Insert(3,galley.Panel);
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
            browser?.Refresh(v);
            galley?.Refresh(v);
            if(!v.Enabled)return;
            if(!built||v.Site!=configured){
                built=true;configured=v.Site;
                rows.Children.Clear();lines.Clear();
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
