using System.Numerics;

namespace HaxHarvest.Botany;

internal enum Planter { Pod, Rack, Bed, Culture }

// Assemble slots into indexed streams per tint. Overflow to a second batch
// for dense monocultures instead of duplicating every draw call.
// The game only needs to upload these streams when a stage or LOD changes.
internal sealed class PlantLayout(Planter planter, bool compact=false)
{
    internal sealed class Batch
    {
        internal readonly List<(Vector3 Point, Vector3 Normal)> Vertices = new();
        internal readonly List<int> Indices = new();
        internal Vector3 Min, Max;
        internal void Clear()
        {
            Vertices.Clear();
            Indices.Clear();
            Min = new(float.PositiveInfinity);
            Max = new(float.NegativeInfinity);
        }
    }

    internal const int Colors = PlantMesh.ColorCount;
    // All dimensions use pairs of 250 mm cells. The block origin is half a
    // cell from the centre on each axis. Keep deck heights measured from
    // the floor, independent of the amount of headroom above the plants.
    const int CenterMm = 125;
    const float Center = CenterMm / 1000f;
    const float HydroY = (CenterMm + 600 - 1500 / 2) / 1000f;
    const float BedY = (CenterMm + 470 - 500 / 2) / 1000f;
    internal const float RenderMargin = .002f;
    static readonly Vector3 CanopyScale = new(1f, 1f, .78f);
    // The compact pod has the same pane clearance along both horizontal axes.
    static readonly Vector3 PodScale = new(.78f, 1f, .78f);
    static readonly Vector3 ClumpScale = new(.50f, .95f, .50f);
    internal readonly Batch[] Batches = Enumerable.Range(0, Colors * (compact || planter == Planter.Pod ? 1 : 2))
        .Select(_ => new Batch()).ToArray();
    int[] remap = [];

    internal void Clear()
    {
        foreach (var batch in Batches) batch.Clear();
    }

    internal void Plant(int slot, PlantKind crop, int stage, bool far)
    {
        if (stage is <0 or >4 || slot < 0 || slot >= (compact || planter == Planter.Pod ? 1 : 4) ||
            !PlantMesh.Fits(crop, planter)) return;
        if (planter == Planter.Culture)
        {
            if (compact)
            {
                Add(crop,stage,far,new(Center,Center,Center),0,0,new(.8f,1,1));
                return;
            }
            // Lower shelf first. Decks sit 750 and 1400 mm above the floor,
            // with their centres 250 mm forward of the pivot.
            Add(crop,stage,far,new(Center + ((slot & 1)==0 ? .330f : -.330f),
                slot<2 ? -.125f : .525f, -.125f),0,0,Vector3.One);
            return;
        }
        bool bed = planter == Planter.Bed;
        if (planter == Planter.Pod)
        {
            Add(crop, stage, far, new(Center, HydroY, Center), 0, 0, PodScale);
            return;
        }
        float x = compact ? Center : Center - (slot - 1.5f) * (bed ? .56f : .5675f);
        int offset = bed && slot >= 2 ? Colors : 0;
        if (crop == PlantKind.Wheat)
        {
            for (int clump = 0; clump < 4; clump++)
            {
                var root = new Vector3(x + (clump < 2 ? .1f : -.1f), BedY,
                    Center + ((clump & 1) == 0 ? -.094f : .094f));
                Add(crop, stage, far, root, slot*1.83f + clump*2.4f, offset, ClumpScale);
            }
        }
        else Add(crop, stage, far, new(x, bed ? BedY : HydroY, Center),
            bed ? (slot & 1) * MathF.PI : 0, offset, compact ? PodScale : CanopyScale);
    }

    void Add(PlantKind crop, int stage, bool far, Vector3 anchor, float yaw, int offset, Vector3 scale)
    {
        var (p, n, colors, triangles) = PlantMesh.Get(stage, far, crop);
        Span<int> counts=stackalloc int[Colors];
        counts.Clear();
        foreach(var tint in colors) counts[tint]+=3;
        for(int tint=0;tint<Colors;tint++){
            int index=offset+tint;
            if(Batches[index].Indices.Count+counts[tint]>ushort.MaxValue)index+=Colors;
            if(index>=Batches.Length || Batches[index].Indices.Count+counts[tint]>ushort.MaxValue)
                throw new InvalidDataException("Plant exceeds the per-material draw limit.");
            counts[tint]=index;
        }
        int length = p.Length / 3 * Colors;
        if (remap.Length < length) remap = new int[length];
        Array.Fill(remap, -1, 0, length);
        var (s, c) = MathF.SinCos(yaw);

        // Rotate in the planting plane and map Blender (+X right, +Z up, +Y rear)
        // to the SDK block frame. This rotation preserves handedness.
        Vector3 Rotate(float[] a, int i) => new(s*a[i+1]-c*a[i], a[i+2], s*a[i]+c*a[i+1]);

        for (int t = 0; t < colors.Length; t++)
        {
            int color = colors[t];
            var batch = Batches[counts[color]];
            // Runtime meshes expect clockwise indices, opposite the authoring order.
            for (int k = 0; k < 3; k++)
            {
                int src = triangles[t*3 + (k == 0 ? 0 : 3-k)];
                ref int dst = ref remap[src*Colors + color];
                if (dst < 0)
                {
                    dst = batch.Vertices.Count;
                    var point = anchor + Rotate(p, src * 3) * scale;
                    var normal = Vector3.Normalize(Rotate(n, src * 3) / scale);
                    batch.Vertices.Add((point, normal));
                    batch.Min = Vector3.Min(point, batch.Min);
                    batch.Max = Vector3.Max(point, batch.Max);
                }
                batch.Indices.Add(dst);
            }
        }
    }
}
