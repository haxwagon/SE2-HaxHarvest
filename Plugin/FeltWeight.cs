using System.Numerics;

namespace HaxHarvest;

// Measurements are in the grower's coordinate system. Smoothing in world
// coordinates would cancel the apparent weight inside a rotating habitat.
internal sealed class FeltWeight
{
    const int Window=20,Required=40;
    readonly (double Magnitude,double Down)[] recent=new (double,double)[Window];
    int head,count,stable=-1,candidate=-1,samples;
    double total,normal;
    Vector3 velocity,previousUp,previousField;
    long last=-1;
    internal double G=>count==0?0:total/count;
    internal double Down=>count==0?0:normal/count;
    internal double Slope=>G<.001?0:Math.Acos(Math.Clamp(Down/G,-1,1))*180/Math.PI;
    internal bool Ready=>count>0;
    internal bool Settled=>Ready&&candidate==stable;
    internal bool BedOk=>Settled&&Down>=.30&&Down>=G*.8660254037844386;
    internal bool OrbitOk=>Settled&&G<=.10;
    internal double RateGravity {get;private set;}
    internal string Status=>!Ready?"Measuring gravity":$"{G:0.00} g felt"+(G>=.01?$" · tilt {Slope:0}°":"")+
        (Settled?"":$" · stabilizing {Math.Ceiling((Required-samples)/2d)} s");
    internal void Reset(){
        head=count=samples=0;stable=candidate=-1;total=normal=0;last=-1;RateGravity=0;
    }
    internal void Sample(long halfSecond,Vector3 field,Vector3 speed,Vector3 up,bool garden,bool jumped=false,float scale=1f){
        if(!(scale>0)||!float.IsFinite(scale)||!float.IsFinite(field.LengthSquared())||!float.IsFinite(speed.LengthSquared())||
            !float.IsFinite(up.LengthSquared())||Math.Abs(up.LengthSquared()-1)>.01f){Reset();return;}
        if(jumped||halfSecond!=last+1)Reset();
        var prior=velocity;
        var axis=previousUp+up;
        var midpointField=(previousField+field)*.5f;
        previousField=field;
        previousUp=up;
        velocity=speed;
        bool first=last<0;
        last=halfSecond;
        if(first)return;
        // SE2 accelerates physical bodies at the world's multiplier. Convert
        // measured motion back to the same units as the cockpit gravity readout.
        // A finite velocity difference measures acceleration halfway between
        // samples. Use that same instant for both gravity and the tray normal.
        if(axis.LengthSquared()<.0001f){Reset();return;}
        var apparent=(midpointField-(speed-prior)*(2f/scale))/9.81f;
        double g=apparent.Length(),down=-Vector3.Dot(apparent,Vector3.Normalize(axis));
        if(!double.IsFinite(g)||g>50){Reset();return;}
        if(count==Window){total-=recent[head].Magnitude;normal-=recent[head].Down;}
        else count++;
        total+=g;normal+=down;
        recent[head]=(g,down);
        head=(head+1)%Window;
        double value=garden?Down:G;
        int band=garden?(value<.30||value<G*.8660254037844386?0:value<.7?1:value<=1.3?2:3):
            value<=.10?0:value<=.60?1:2;
        if(candidate!=band){candidate=band;samples=0;}
        if(stable<0||band==stable||++samples>=Required){
            stable=band;
            RateGravity=Math.Max(0,value);
        }
    }
}
internal sealed partial class Planting
{
    internal readonly FeltWeight Weight=new();
}
