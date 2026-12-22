using System.Numerics;
using HaxHarvest.Botany;

namespace HaxHarvest;

// Ice is consumed on demand. The scale is ten minutes of rated output,
// independent of the physical cargo bay and the world's inventory multiplier.
internal readonly record struct WaterGauge(decimal IceKg, int Units)
{
    internal int Flow => 2 * Units;
    internal int Bars => IceKg < .001m ? 0 : (int)Math.Min(10, decimal.Ceiling(IceKg / Flow));
    internal string Message => Bars switch {
        0 => "Empty · load ice",
        <= 2 => "Very low · refill now",
        <= 4 => "Low · refill soon",
        _ => "Supply OK"
    };

    internal string Report()
    {
        decimal minutes = IceKg / Flow;
        string duration = Bars == 0 ? "0 min" : minutes < .1m ? "<0.1 min" : $"{minutes:0.0} min";
        return $"Water reserve   ·   {Message}\nIce {IceKg:0.000} kg   ·   {duration} at {Flow} kg/min\n"
             + $"Each bar covers up to 1 min at full flow. Full scale {10 * Flow} kg.";
    }

    // Match the ten recessed slots on the processor's front (-Z) face.
    internal static void Draw(PlantLayout.Batch batch, bool large, int bars)
    {
        batch.Clear();
        float width = large ? 1.5f : .5f, height = large ? 2f : 1.5f;
        float span = height - .5f;
        float z = .125f - .432f * width;
        void Rect(float mid, float halfWidth, float halfHeight)
        {
            float x = .125f, y = .125f - height / 2 + .5f + mid * span;
            var lo = new Vector3(x - halfWidth, y - halfHeight, z);
            var hi = new Vector3(x + halfWidth, y + halfHeight, z);
            batch.Min = Vector3.Min(batch.Min, lo);
            batch.Max = Vector3.Max(batch.Max, hi);
            int start = batch.Vertices.Count;
            var normal = -Vector3.UnitZ;
            batch.Vertices.Add((lo, normal));
            batch.Vertices.Add((new(hi.X, lo.Y, z), normal));
            batch.Vertices.Add((hi, normal));
            batch.Vertices.Add((new(lo.X, hi.Y, z), normal));
            batch.Indices.AddRange([start, start+1, start+2, start, start+2, start+3]);
        }
        if (bars == 0)
        {
            // A lit exclamation mark distinguishes empty from an unpowered gauge.
            Rect(.458f, .027f * width, .092f * span);
            Rect(.312f, .027f * width, .019f * span);
        }
        for (int i = 0; i < bars; i++)
            Rect(.238f + i * .040f, .066f * width, .013f * span);
    }
}

// Positions are the lamp pad centers on the exported front panels, in block
// space. The light sits just clear of the decal and inside the block envelope.
internal readonly record struct PanelStrip(int Count,float Start,float Pitch,float Y,float Z,float Width,float Height)
{
    internal static PanelStrip Compact(float y)=>new(7,.272f,.032f,y,-.123f,.0295f,.021f);
    internal static PanelStrip Equipment(float h)=>new(8,.230f,.030f,.219f-h/2,-.367f,.026f,.017f);
    internal static PanelStrip Kitchen=>new(12,.187f,.019f,-.404f,-.365f,.013f,.040f);
    internal static PanelStrip Grower(float h)=>new(13,.170f,.017f,.350f-h/2,-.1245f,.013f,.045f);

    internal void Draw(PlantLayout.Batch batch,int lit,bool ends){
        batch.Clear();
        for(int i=0;i<Count;i++){
            if(ends ? i!=0&&i!=Count-1 : i>=lit)continue;
            float x=Start-Pitch*i;
            var lo=new Vector3(x-Width/2,Y-Height/2,Z);
            var hi=new Vector3(x+Width/2,Y+Height/2,Z);
            batch.Min=Vector3.Min(batch.Min,lo);
            batch.Max=Vector3.Max(batch.Max,hi);
            int first=batch.Vertices.Count;
            var normal=-Vector3.UnitZ;
            batch.Vertices.Add((lo,normal));
            batch.Vertices.Add((new(hi.X,lo.Y,Z),normal));
            batch.Vertices.Add((hi,normal));
            batch.Vertices.Add((new(lo.X,hi.Y,Z),normal));
            batch.Indices.AddRange([first,first+1,first+2,first,first+2,first+3]);
        }
    }
}
