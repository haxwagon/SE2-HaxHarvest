using HaxHarvest;
using HaxHarvest.Botany;
using System.Numerics;
using System.Text.Json;
static void Require(bool pass) { if (!pass) throw new InvalidDataException(); }
static Vector3 Vec(float[] data, int i) => new(data[i*3], data[i*3+1], data[i*3+2]);
foreach (var kind in Enum.GetValues<PlantKind>())
for (var s=0; s<5; ++s)
{
    foreach (bool far in new[]{false,true})
    {
        var (p,n,c,f)=PlantMesh.Get(s,far,kind);
        Require(p.Length==n.Length && p.Length%3==0 && c.Length*3==f.Length);
        Require(p.Length<65536*3 && f.Length>0 && f.Length<=65535);
        Require(c.All(material=>material<=7));
        if(s==4)Require(c.Contains((byte)(kind==PlantKind.Wheat?7:kind==PlantKind.Tomato?5:4)));
        for(int i=0;i<p.Length/3;++i)
        {
            var v=Vec(p,i);
            Require(v.Z>=0 && v.Z<=(kind==PlantKind.Lettuce?.46:1) && v.X*v.X+v.Y*v.Y<=.275*.275);
            Require(MathF.Abs(Vec(n,i).Length()-1f)<.00005f);
        }
        var edges=new HashSet<(int,int)>();
        double volume=0;
        for(int i=0;i<f.Length;i+=3)
        {
            int a=f[i],b=f[i+1],d=f[i+2];
            Require(Vector3.Cross(Vec(p,b)-Vec(p,a),Vec(p,d)-Vec(p,a)).LengthSquared()>1e-20f);
            volume+=Vector3.Dot(Vec(p,a),Vector3.Cross(Vec(p,b),Vec(p,d)));
            Require(edges.Add((a,b)) && edges.Add((b,d)) && edges.Add((d,a)));
        }
        Require(edges.All(t=>edges.Contains((t.Item2,t.Item1))));
        Require(volume>0);
        Require(ReferenceEquals(p,PlantMesh.Get(s,far,kind).Positions));
        Console.WriteLine($"{kind} stage {s} {(far?"far":"near")} · {p.Length/3} vertices · {f.Length/3} triangles");
    }
}
Console.WriteLine("All thirty packed meshes passed.");

int largest=0, cases=0;
foreach(var planter in Enum.GetValues<Planter>())
{
    var layout=new PlantLayout(planter);
    int slots=planter==Planter.Pod?1:4;
    float soil=planter==Planter.Bed?.345f:-.025f;
    var primary=planter==Planter.Bed?PlantKind.Wheat:PlantKind.Lettuce;
    for(int mask=0;mask<(1<<slots);mask++)
    foreach(bool far in new[]{false,true})
    for (int stage=0;stage<5;stage++)
    {
        layout.Clear();
        int expected=0;
        for(int i=0;i<slots;i++)
        {
            var kind=(mask&(1<<i))==0?primary:PlantKind.Tomato;
            layout.Plant(i,kind,stage,far);
            expected+=PlantMesh.Get(stage,far,kind).Indices.Length*(kind==PlantKind.Wheat?4:1);
        }
        double volume=0;
        foreach(var b in layout.Batches)
        {
            largest=Math.Max(largest,b.Indices.Count);
            Require(b.Indices.Count<=ushort.MaxValue&&b.Vertices.Count<=ushort.MaxValue);
            expected-=b.Indices.Count;
            foreach(var (v,n) in b.Vertices)
            {
                Require(Math.Abs(v.X-.125f)<=(slots==1?.218f:1.25f)&&Math.Abs(v.Z-.125f)<.218f);
                Require(v.Y>=soil&&v.Y<=soil+1f);
                Require(Vector3.Min(b.Min,v)==b.Min&&Vector3.Max(b.Max,v)==b.Max);
                Require(Math.Abs(n.Length()-1f)<.0001f);
            }
            for(int i=0;i<b.Indices.Count;i+=3)
            {
                var a=b.Vertices[b.Indices[i]].Point;
                var d=b.Vertices[b.Indices[i+1]].Point;
                var e=b.Vertices[b.Indices[i+2]].Point;
                Require(Vector3.Cross(d-a,e-a).LengthSquared()>1e-22f);
                volume+=Vector3.Dot(a,Vector3.Cross(d,e));
            }
        }
        Require(expected==0&&volume<0);
        cases++;
    }
    layout.Clear();
    layout.Plant(0,primary,-1,false);
    layout.Plant(slots,primary,4,false);
    layout.Plant(0,planter==Planter.Bed?PlantKind.Lettuce:PlantKind.Wheat,4,false);
    Require(layout.Batches.All(b=>b.Indices.Count==0&&b.Vertices.Count==0));
}
Console.WriteLine($"{cases} block layouts passed. Largest batch {largest} indices.");

// Test each socket alone. A full bed can hide a misplaced individual clump.
// Use absolute SDK pivots and cell pitch here, independent of the renderer.
const float depth=.500f, center=.125f, inner=.218f, margin=PlantLayout.RenderMargin;
var decks = new Dictionary<Planter,(float Soil, float Clearance)>();
foreach(var (type,name,size,deck) in new (Planter,string,Vector3,float)[]{
    (Planter.Pod,"HydroponicPod",new(.5f,1.5f,depth),.600f),
    (Planter.Rack,"HydroponicRack",new(2.5f,1.5f,depth),.600f),
    (Planter.Bed,"GardenBed",new(2.5f,.5f,depth),.470f)
}){
    using var doc=JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"Geometry",name+"_collision.gltf")));
    static Vector3 V(JsonElement xyz)=>new(xyz[0].GetSingle(),xyz[1].GetSingle(),xyz[2].GetSingle());
    var pivot=V(doc.RootElement.GetProperty("nodes")[0].GetProperty("translation"));
    var bounds=doc.RootElement.GetProperty("accessors")[0];
    var min=V(bounds.GetProperty("min"));
    var max=V(bounds.GetProperty("max"));
    Require(pivot==new Vector3(center) && min==-size/2 && max==size/2);
    decks.Add(type,(pivot.Y+min.Y+deck,type==Planter.Bed?1f:max.Y-min.Y-deck-.060f));
    Console.WriteLine($"{name} · SDK dimensions {size} m · planting deck {deck*1000:F0} mm");
}
int placements=0;
float worst=0;
foreach(var planter in Enum.GetValues<Planter>())
foreach(var kind in Enum.GetValues<PlantKind>())
{
    if(planter!=Planter.Bed&&kind==PlantKind.Wheat ||
       planter==Planter.Bed&&kind==PlantKind.Lettuce)continue;
    var layout=new PlantLayout(planter);
    int count=planter==Planter.Pod?1:4;
    float pitch=planter switch { Planter.Pod=>.5f, Planter.Bed=>.56f, _=>.5675f };
    float halfWidth=planter==Planter.Pod?inner:pitch/2;
    var (baseY, above)=decks[planter];
    foreach(bool far in new[]{false,true})
    {
        float extent=0,height=0,width=0;
        for(int slot=0;slot<count;slot++)
        for(int stage=0;stage<5;stage++)
        {
            layout.Clear();
            layout.Plant(slot,kind,stage,far);
            float slotX=.125f-(slot-(count-1)*.5f)*pitch;
            var occupied=layout.Batches.Where(b=>b.Indices.Count>0).ToArray();
            Require(occupied.Length>0);
            Require(Math.Abs(occupied.Min(b=>b.Min.Y)-baseY)<.00001f);
            foreach(var batch in occupied)
            {
                Require(batch.Min.X-margin>slotX-halfWidth && batch.Max.X+margin<slotX+halfWidth);
                Require(batch.Min.Z-margin>center-inner && batch.Max.Z+margin<center+inner);
                Require(batch.Max.Y+margin+(planter==Planter.Bed?0:.05f)<baseY+above);
                width=Math.Max(width,Math.Max(slotX-batch.Min.X,batch.Max.X-slotX));
                if(planter==Planter.Pod)
                    foreach(var (v,_) in batch.Vertices)
                        Require(new Vector2(v.X-slotX,v.Z-center).Length()+margin<inner);
                height=Math.Max(height,batch.Max.Y-baseY);
                extent=Math.Max(extent,Math.Max(center-batch.Min.Z,batch.Max.Z-center));
                if(planter==Planter.Bed&&batch.Min.Y<baseY+.03f)
                    foreach(var (v,_) in batch.Vertices)
                        if(v.Y<baseY+.03f)Require(Math.Abs(v.Z-center)<.14f);
            }
            placements++;
        }
        worst=Math.Max(worst,extent);
        Console.WriteLine($"{planter} {kind} {(far?"far":"near")} · half width {width*1000:F1} mm · half depth {extent*1000:F1} mm · height {height*1000:F1} mm");
    }
}
float clearance=depth-2*(worst+margin);
Require(clearance>.064f);
Console.WriteLine($"{placements} single-slot placements passed. Adjacent rows have at least {clearance*1000:F1} mm between padded bounds.");

foreach (int units in new[]{1,4})
{
    int rate = 2*units;
    var batch = new PlantLayout.Batch();
    foreach (int bars in Enumerable.Range(0,11))
    {
        var gauge = new WaterGauge(bars*rate,units);
        Require(gauge.Bars == bars && gauge.Flow == rate);
        Require(new WaterGauge(bars*rate+.001m,units).Bars == Math.Min(10,bars+1));
        Require(gauge.Report().Contains(bars==0?"Empty":bars<=2?"Very low":bars<=4?"Low":"Supply OK"));
        WaterGauge.Draw(batch,units==4,bars);
        Require(batch.Indices.Count==(bars==0?2:bars)*6);
        Require(batch.Min.Y>= (units==1?.09f:-.04f) && batch.Max.Y<.55f);
        Require(Math.Abs(batch.Min.Z-(units==1?-.091f:-.523f))<.00001f);
        for(int i=0;i<batch.Indices.Count;i+=3){
            var a=batch.Vertices[batch.Indices[i]];
            var b=batch.Vertices[batch.Indices[i+1]];
            var c=batch.Vertices[batch.Indices[i+2]];
            Require(Vector3.Dot(Vector3.Cross(b.Point-a.Point,c.Point-a.Point),a.Normal)<0);
        }
    }
    Require(new WaterGauge(.0009m,units).Bars==0 && new WaterGauge(4200,units).Bars==10);
}
Console.WriteLine("PASS both water gauges, flow, thresholds, bounds and winding");
