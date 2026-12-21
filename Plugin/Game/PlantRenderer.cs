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
    static readonly ColorHSV[] Palette = [
        new(.0646f, .6838f, .4588f, 1), // coir
        new(.1857f, .5253f, .8510f, 1), // pith
        new(.2967f, .6777f, .4745f, 1), // forest
        new(.2507f, .7029f, .6863f, 1), // leaf
        new(.2075f, .6959f, .8510f, 1), // heart
        new(.0243f, .8924f, .8745f, 1), // fruit
        new(.1108f, .7162f, .8980f, 1), // straw
        new(.1201f, .4739f, .9765f, 1), // grain
    ];

    // Stock self-lit display materials also used by HaxInventory.
    static readonly Guid Green = new("78f2cbaa-112e-4068-99e7-c146d4da58f2");
    static readonly Guid Red = new("a68b9acc-bcaa-4023-9a26-10df67be55ca");
    static readonly Guid Colorable = new("5ca7a862-77ab-45eb-982c-16c384abe801");
    readonly PlantLayout? layout;
    readonly PlantLayout.Batch? gauge;
    readonly bool large;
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
        layout = new PlantLayout(definition == Content.Bed ? Planter.Bed :
                                 definition == Content.Rack ? Planter.Rack : Planter.Pod);
        layers = Enumerable.Range(0, layout.Batches.Length)
            .Select(i => new Layer(Palette[i % PlantLayout.Colors])).ToArray();
    }

    public void Dispose()
    {
        foreach (var layer in layers) layer.Dispose();
        current = null;
    }

    internal bool Update(RelativeTransform pose, LightState state, double distance, bool canUpload)
    {
        if (!lastPose.Equals(in pose))
        {
            lastPose = pose;
            foreach (var layer in layers)
                if (layer.Part.IsValid) layer.Part.UpdateTransform(pose);
        }
        bool nextFar = gauge == null && distance >= (current == null ? 7 : far ? 6.5 : 7.5);
        // Indicator reuses the same immutable snapshot until a crop or stage changes.
        if (!canUpload || (ReferenceEquals(current, state) && far == nextFar)) return false;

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
            switch (crop)
            {
                case Species.Lettuce: layout.Plant(slot, PlantKind.Lettuce, stage, nextFar); break;
                case Species.Tomato: layout.Plant(slot, PlantKind.Tomato, stage, nextFar); break;
                case Species.Wheat: layout.Plant(slot, PlantKind.Wheat, stage, nextFar); break;
            }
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
