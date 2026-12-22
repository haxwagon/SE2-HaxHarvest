using HaxHarvest;
using HaxHarvest.Botany;
using System.Numerics;
using System.Text.Json;
string context="catalog";
void Require(bool pass,[System.Runtime.CompilerServices.CallerArgumentExpression("pass")]string detail="") {
    if (!pass) throw new InvalidDataException($"{context}: {detail}");
}
static Vector3 Vec(float[] data, int i) => new(data[i*3], data[i*3+1], data[i*3+2]);
var crops=File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"catalog.js")).Split("const plants=\u0060")[1].Split('\u0060')[0]
    .Split('\n').Select(line=>line.Split('|')).ToDictionary(x=>Enum.Parse<PlantKind>(x[0],true),x=>x[3]);
var species=File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"Catalog.txt"));
Require(crops.Count==Enum.GetValues<PlantKind>().Length && PlantMesh.Palette.Length==PlantMesh.ColorCount);
foreach(var (kind,medium) in crops){
    Require(species.Contains($"new(Species.{kind},"));
    foreach(var planter in Enum.GetValues<Planter>())
        Require(PlantMesh.Fits(kind,planter)==(planter switch {
            Planter.Culture=>medium=="Dark", Planter.Bed=>medium is "Bed" or "Hybrid",
            _=>medium is "Hybrid" or "Flow" or "Orbit"
        }));
}
var signatures=new HashSet<string>();
foreach (var kind in Enum.GetValues<PlantKind>())
for (var s=0; s<5; ++s)
{
    foreach (bool far in new[]{false,true})
    {
        context=$"{kind}, stage {s}, far {far}";
        var (p,n,c,f)=PlantMesh.Get(s,far,kind);
        Require(p.Length==n.Length && p.Length%3==0 && c.Length*3==f.Length);
        Require(p.Length<65536*3 && f.Length>0 && f.Length<=65535);
        Require(c.All(material=>material<PlantMesh.ColorCount));
        if(s==4)Require(c.Distinct().Count()>=3);
        // A distinct shape at every stage prevents palette-only substitutes.
        if(!far&&s>0)
            Require(signatures.Add(Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(
                System.Runtime.InteropServices.MemoryMarshal.AsBytes(p.AsSpan())))));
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
    }
}
Console.WriteLine($"{crops.Count*10} packed meshes passed.");

int compactCases=0;
foreach(var planter in new[]{Planter.Culture,Planter.Bed}){
    var layout=new PlantLayout(planter,true);
    foreach(var kind in crops.Keys.Where(k=>PlantMesh.Fits(k,planter)))
    foreach(bool far in new[]{false,true})
    for(int stage=0;stage<5;stage++){
        context=$"Compact {planter} {kind} stage {stage} far {far}";
        layout.Clear();
        layout.Plant(1,kind,stage,far);
        Require(layout.Batches.All(b=>b.Vertices.Count==0));
        layout.Plant(0,kind,stage,far);
        var points=layout.Batches.SelectMany(b=>b.Vertices).Select(v=>v.Point).ToArray();
        Require(points.Length>0);
        foreach(var v in points){
            Require(Math.Abs(v.X-.125f)<(planter==Planter.Culture?.210f:.217f));
            Require(Math.Abs(v.Z-.125f)<(planter==Planter.Culture?.200f:.217f));
            if(planter==Planter.Culture)Require(v.Y>=.125f&&v.Y<.535f);
            else Require(v.Y>=.345f);
        }
        compactCases++;
    }
}
Console.WriteLine($"{compactCases} compact grower layouts passed.");
int largest=0, cases=0;
foreach(var planter in Enum.GetValues<Planter>())
{
    var layout=new PlantLayout(planter);
    int slots=planter==Planter.Pod?1:4;
    float soil=planter switch {Planter.Bed=>.345f,Planter.Culture=>-.125f,_=>-.025f};
    var choices=crops.Keys.Where(k=>PlantMesh.Fits(k,planter)).ToArray();
    var primary=choices[0];
    for(int mask=0;mask<choices.Length*2;mask++)
    foreach(bool far in new[]{false,true})
    for (int stage=0;stage<5;stage++)
    {
        layout.Clear();
        int expected=0;
        for(int i=0;i<slots;i++)
        {
            var kind=choices[(mask/2+(mask%2)*i)%choices.Length];
            context=$"{planter}, {kind}, stage {stage}, far {far}";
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
                Require(Math.Abs(v.X-.125f)<=(slots==1?.218f:1.25f)&&Math.Abs(v.Z-(planter==Planter.Culture?-.125f:.125f))<.218f);
                Require(v.Y>=soil&&v.Y<=soil+1.1f);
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
    foreach(var kind in crops.Keys.Where(k=>!PlantMesh.Fits(k,planter)))layout.Plant(0,kind,4,false);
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
    (Planter.Bed,"GardenBed",new(2.5f,.5f,depth),.470f),
    (Planter.Culture,"CultureCabinet",new(1.5f,2f,1f),.750f)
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
    if(!PlantMesh.Fits(kind,planter))continue;
    bool cabinet=planter==Planter.Culture;
    var layout=new PlantLayout(planter);
    int count=planter==Planter.Pod?1:4;
    float pitch=planter switch { Planter.Pod=>.5f, Planter.Bed=>.56f, _=>.5675f };
    float halfWidth=cabinet?.260f:planter==Planter.Pod?inner:pitch/2;
    float zMid=cabinet?-.125f:center, halfDepth=cabinet?.2f:inner;
    foreach(bool far in new[]{false,true})
    {
        float extent=0,height=0,width=0;
        for(int slot=0;slot<count;slot++)
        for(int stage=0;stage<5;stage++)
        {
            context=$"{planter}, {kind}, slot {slot}, stage {stage}, far {far}";
            var (baseY, above)=decks[planter];
            if(cabinet){baseY+=.650f*(slot/2);above=.410f;}
            layout.Clear();
            layout.Plant(slot,kind,stage,far);
            float slotX=cabinet?.125f+((slot&1)==0?.330f:-.330f):.125f-(slot-(count-1)*.5f)*pitch;
            var occupied=layout.Batches.Where(b=>b.Indices.Count>0).ToArray();
            Require(occupied.Length>0);
            Require(Math.Abs(occupied.Min(b=>b.Min.Y)-baseY)<.00001f);
            foreach(var batch in occupied)
            {
                Require(batch.Min.X-margin>slotX-halfWidth && batch.Max.X+margin<slotX+halfWidth);
                Require(batch.Min.Z-margin>zMid-halfDepth && batch.Max.Z+margin<zMid+halfDepth);
                Require(batch.Max.Y+margin+(planter is Planter.Pod or Planter.Rack?.05f:0)<baseY+above);
                width=Math.Max(width,Math.Max(slotX-batch.Min.X,batch.Max.X-slotX));
                if(planter==Planter.Pod)
                    foreach(var (v,_) in batch.Vertices)
                        Require(new Vector2(v.X-slotX,v.Z-center).Length()+margin<inner);
                height=Math.Max(height,batch.Max.Y-baseY);
                extent=Math.Max(extent,Math.Max(zMid-batch.Min.Z,batch.Max.Z-zMid));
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

int lampFaces=0;
foreach(var strip in new[]{PanelStrip.Compact(.349f),PanelStrip.Compact(.099f),PanelStrip.Compact(-.401f),
    PanelStrip.Kitchen,PanelStrip.Grower(.5f),PanelStrip.Grower(1.5f),
    PanelStrip.Equipment(1),PanelStrip.Equipment(1.5f),PanelStrip.Equipment(2)}){
    context=$"Panel light {strip}";
    var lit=new PlantLayout.Batch();
    foreach(int n in Enumerable.Range(1,strip.Count+1)){
        bool fault=n>strip.Count;
        strip.Draw(lit,n,fault);
        Require(lit.Indices.Count==6*(fault?2:n));
        Require(lit.Min.X>-.125f && lit.Max.X<.375f && lit.Min.Z==strip.Z && lit.Max.Z==strip.Z);
        Require(strip.Pitch>strip.Width);
        for(int i=0;i<lit.Indices.Count;i+=3){
            var a=lit.Vertices[lit.Indices[i]];
            var b=lit.Vertices[lit.Indices[i+1]];
            var c=lit.Vertices[lit.Indices[i+2]];
            Require(Vector3.Dot(Vector3.Cross(b.Point-a.Point,c.Point-a.Point),a.Normal)<0);
        }
        lampFaces++;
    }
}
Console.WriteLine($"PASS {lampFaces} processing, storage and grower light patterns, bounds and winding");
