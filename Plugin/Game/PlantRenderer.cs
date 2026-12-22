using HaxHarvest.Botany;
using Keen.VRage.Core;
using Keen.VRage.Core.Render;
using Keen.VRage.Core.Render.Data;
using Keen.VRage.Core.Render.Materials;
using Keen.VRage.Library.Definitions;
using Keen.VRage.Library.Mathematics;
using Keen.VRage.Library.Utils;
using Keen.VRage.Render.Contracts;
using Keen.VRage.Render.Data;
using Keen.VRage.Render.Data.VertexFormat;
using Keen.VRage.Render.EngineComponents;
using Keen.VRage.Render.Materials.Templates;

namespace HaxHarvest.Game;

internal sealed class PlantRenderer : IDisposable
{
    internal RootEntity Root { get; }
    internal bool Used;

    // Match the temporary grid children used by HaxInventory. Keep the vertices
    // block-local so camera and grid motion never trigger geometry uploads.
    const RenderFlags Flags = RenderFlags.Visible | RenderFlags.IsBlockGrid | RenderFlags.ThirdPersonCharacter;
    // Vanilla BlockMaterials/Fabric/FabricColorable, emissivity multiplier 0.
    static readonly Guid Fabric = new("91cd03c6-0468-4497-854c-7f3d49e3ee40");
    static readonly ColorHSV[] Palette = Array.ConvertAll(PlantMesh.Palette,
        c => new ColorHSV(c.Hue,c.Saturation,c.Value,1));

    // Stock self-lit display materials also used by HaxInventory.
    static readonly Guid Green = new("78f2cbaa-112e-4068-99e7-c146d4da58f2");
    static readonly Guid Red = new("a68b9acc-bcaa-4023-9a26-10df67be55ca");
    static readonly Guid Colorable = new("5ca7a862-77ab-45eb-982c-16c384abe801");
    readonly PlantLayout? layout;
    readonly PlantLayout.Batch? gauge;
    readonly bool large;
    readonly PanelStrip strip;
    readonly Layer[] indicators=[new(null), new(new ColorHSV(.105f,.94f,1,1)), new(null), new(new ColorHSV(.52f,.85f,1,1))];
    Layer? lamp;
    readonly PlantLayout.Batch lamps=new();
    LampSignal shown;

    static PanelStrip Face(Guid id){
        if(Content.Stations.GetValueOrDefault(id)==Station.Genetics)
            return Content.Compact.Contains(id)?PanelStrip.Compact(.099f):new PanelStrip(8,.230f,.030f,-.781f,-.617f,.026f,.017f);
        if(id==Content.CulturePod)return PanelStrip.Compact(-.401f);
        if(id==Content.CompactBed)return PanelStrip.Compact(.099f);
        if(Content.Compact.Contains(id))return PanelStrip.Compact(.349f);
        if(id==Content.KitchenId)return PanelStrip.Kitchen;
        if(id==Content.Culture)return PanelStrip.Equipment(2);
        if(Content.IsGrower(id))return PanelStrip.Grower(id==Content.Bed?.5f:1.5f);
        return PanelStrip.Equipment(Content.Stations[id] switch{
            Station.Locker=>2, Station.Fermenter or Station.Recycler or Station.Dispenser=>1.5f, _=>1
        });
    }
    readonly Layer[] layers;
    RelativeTransform lastPose;
    LightState? current;
    bool far;

    internal PlantRenderer(RootEntity root, Guid definition)
    {
        Root = root;
        if (Content.IsPump(definition))
        {
            large = definition == Content.Large;
            gauge = new PlantLayout.Batch();
            layers = [new Layer(null), new Layer(new ColorHSV(.105f,.94f,1,1)), new Layer(null)];
            return;
        }
        strip=Face(definition);
        if(!Content.IsGrower(definition)){layers=[];return;}
        layout = new PlantLayout(definition == Content.Culture || definition == Content.CulturePod ? Planter.Culture :
                                 definition == Content.Bed || definition == Content.CompactBed ? Planter.Bed :
                                 definition == Content.Rack ? Planter.Rack : Planter.Pod,
                                 definition == Content.CulturePod || definition == Content.CompactBed);
        layers = Enumerable.Range(0, layout.Batches.Length)
            .Select(i => new Layer(Palette[i % PlantLayout.Colors])).ToArray();
    }

    public void Dispose()
    {
        lamp?.Dispose();
        foreach (var layer in layers) layer.Dispose();
        current = null;
    }

    internal bool Update(RelativeTransform pose, LightState state, double distance, bool canUpload)
    {
        if (!lastPose.Equals(in pose))
        {
            lastPose = pose;
            if(lamp!=null&&lamp.Part.IsValid)lamp.Part.UpdateTransform(pose);
            foreach (var layer in layers)
                if (layer.Part.IsValid) layer.Part.UpdateTransform(pose);
        }
        // A strip changes only at a visible milestone. Moving the ship never
        // rebuilds the light, and advancing a strip never re-uploads a crop.
        var signal=distance<=12?state.Signal:default;
        if(signal!=shown&&signal.Mode==Lamp.Off){lamp?.Dispose();shown=default;}
        if(canUpload&&signal!=shown){
            var lightId=signal.Mode switch {Lamp.Ready=>Green,Lamp.Blocked=>Red,_=>Colorable};
            if(!DefinitionManager.Instance.TryGetDefinition<MaterialDefinition>(lightId,out var led))
                throw new InvalidOperationException("Missing HaxHarvest lamp material");
            int count=signal.Mode switch{
                Lamp.Idle=>1,Lamp.Ready=>strip.Count,
                _=>Math.Max(1,(signal.Segments*strip.Count+6)/7)
            };
            strip.Draw(lamps,count,signal.Mode==Lamp.Blocked);
            var renderer=RenderEngineComponent.Instance.RenderContracts;
            var next=indicators[signal.Mode switch{Lamp.Blocked=>0,Lamp.Ready=>2,Lamp.Idle=>3,_=>1}];
            next.Replace(Root,pose,renderer,Create(renderer,led,lamps));
            if(lamp!=next)lamp?.Dispose();
            lamp=next;
            shown=signal;
            return true;
        }
        if(gauge==null&&layout==null)return false;
        bool nextFar = gauge == null && distance >= (current == null ? 7 : far ? 6.5 : 7.5);
        // Indicator reuses the same immutable snapshot until a crop or stage changes.
        if (!canUpload || (far==nextFar && (ReferenceEquals(current,state) ||
            current!=null && current.Bars==state.Bars && current.Slots.AsSpan().SequenceEqual(state.Slots)))) return false;

        var contracts = RenderEngineComponent.Instance.RenderContracts;
        if (gauge != null)
        {
            var id = state.Bars <= 2 ? Red : state.Bars <= 4 ? Colorable : Green;
            if (!DefinitionManager.Instance.TryGetDefinition<MaterialDefinition>(id, out var light))
                throw new InvalidOperationException("Missing HaxHarvest gauge material");
            WaterGauge.Draw(gauge, large, state.Bars);
            // Only the amber material is colorable. The red and green lamps
            // carry their own color and must not inherit a previous tint.
            int active = id == Red ? 0 : id == Colorable ? 1 : 2;
            layers[active].Replace(Root, pose, contracts, Create(contracts, light, gauge));
            for (int i = 0; i < layers.Length; i++)
                if (i != active) layers[i].Dispose();
            current = state;
            return true;
        }
        if (layout == null) return false;
        if (!DefinitionManager.Instance.TryGetDefinition<MaterialDefinition>(Fabric, out var material))
            throw new InvalidOperationException("Missing FabricColorable for HaxHarvest");
        layout.Clear();
        for (int slot = 0; slot < state.Slots.Length; slot++)
        {
            var (crop, stage) = state.Slots[slot];
            // Species also includes food, ingredients and empty slots. Resolve
            // by catalog key so their numeric IDs never select a different mesh.
            if (crop != Species.Empty && Enum.TryParse<PlantKind>(crop.ToString(),out var kind))
                layout.Plant(slot, kind, stage, nextFar);
        }
        for (int i = 0; i < layers.Length; i++)
        {
            var batch = layout.Batches[i];
            if (batch.Indices.Count == 0) layers[i].Dispose();
            else layers[i].Replace(Root, pose, contracts, Create(contracts, material, batch));
        }
        current = state;
        far = nextFar;
        return true;
    }

    sealed class Layer(ColorHSV? tint) : IDisposable
    {
        internal ModelEntity Part;
        RuntimeModel model;

        public void Dispose()
        {
            if (Part.IsValid) Part.Dispose();
            Part = default;
            if (model.IsValid) model.Dispose(immediate: false);
            model = default;
        }

        internal void Replace(RootEntity parent, RelativeTransform pose, RenderContracts contracts, RuntimeModel next)
        {
            try
            {
                if (Part.IsValid) Part.UpdateModel(next);
                else
                {
                    Part = contracts.CreateModelEntity("HaxHarvest display", next, pose, parent, Flags);
                    if (tint is {} color) Part.SetEntityCustomData(new ColoringCustomData { PrimaryColoringHSV = color });
                }
            }
            catch
            {
                Dispose();
                next.Dispose(immediate: false);
                throw;
            }
            if (model.IsValid) model.Dispose(immediate: false);
            model = next;
        }
    }

    static Vector3 ToGame(System.Numerics.Vector3 p) => new(p.X, p.Y, p.Z);

    static RuntimeModel Create(RenderContracts contracts, MaterialDefinition material,
        PlantLayout.Batch batch)
    {
        int vertices = batch.Vertices.Count, indices = batch.Indices.Count;
        if (vertices > ushort.MaxValue || indices > ushort.MaxValue)
            throw new InvalidOperationException("Crop batch exceeds index budget");
        var mesh = new RuntimeMeshData<VertexFormatPositionUV0Packed, VertexFormatNormalTangentPacked, VertexFormatNull>(
            "HaxHarvest display", vertices, indices, vertices);
        try
        {
            mesh.VertexStream0.SetCount(vertices);
            mesh.VertexStream1.SetCount(vertices);
            mesh.Indices.SetCount(indices);
            mesh.SubParts.SetCount(1);
            const float pad = PlantLayout.RenderMargin;
            var margin = new Vector3(pad,pad,pad);
            mesh.AABB = new BoundingBox(ToGame(batch.Min) - margin, ToGame(batch.Max) + margin);
            for (int i = 0; i < vertices; i++)
            {
                var (point, normal) = batch.Vertices[i];
                var p = ToGame(point);
                var n = ToGame(normal);
                var axis = MathF.Abs(n.Y) < .95f ? new Vector3(0,1,0) : new Vector3(0,0,1);
                var tangent = Vector3.Normalize(Vector3.Cross(axis, n));
                mesh.VertexStream0[i] = new(p, new Vector2(p.X + .5f, p.Z + .5f - p.Y));
                mesh.VertexStream1[i] = new(n, new Vector4(tangent.X,tangent.Y,tangent.Z,1));
            }
            for (int i = 0; i < indices; i++) mesh.Indices[i] = batch.Indices[i];
            mesh.SubParts[0] = new IRuntimeMeshData.SubPart {
                Name = StringId.Get("Crop"), IndexStart = 0, IndicesCount = indices,
                Material = material, CullingCone = BackfaceCullingCone.CullNone
            };
            return contracts.CreateRuntimeModel(mesh, RenderRuntimeDataType.Unknown);
        }
        catch { mesh.Dispose(); throw; }
    }
}
