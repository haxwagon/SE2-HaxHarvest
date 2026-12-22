using Keen.Game2.Simulation.WorldObjects.CubeBlocks;
using Keen.Game2.Simulation.WorldObjects.CubeGrids;
using Keen.Game2.Simulation;
using Keen.Game2.Simulation.GameSystems.RangedAffectGenerators.Gravity;
using Keen.Game2.Simulation.Utils;
using Keen.VRage.Core.Game.Data;
using Keen.VRage.Core.Game.GameSystems.Gravity;
using Keen.VRage.Core.Game.Systems;
using Keen.VRage.Core.Game.Utils;
using Keen.VRage.DCS.Accessors;
using Keen.VRage.DCS.Components;
using Keen.VRage.Library.Mathematics;
using Keen.VRage.Physics;
using Keen.VRage.Physics.Components;
using Keen.VRage.Physics.Data;
using Keen.VRage.Voxels.Components;
using Numerics=System.Numerics.Vector3;

namespace HaxHarvest.Game;

internal sealed partial class FarmServer
{
    readonly Dictionary<CubeBlockComponent,Vector3D> lastPositions=new();
    static Numerics SampleVector(Vector3D v)=>new((float)v.X,(float)v.Y,(float)v.Z);
    void SampleEnvironment(Session server,long halfSecond){
        var physics=server.SessionComponents.Components.OfType<IPhysics>().FirstOrDefault();
        var tracker=server.SessionComponents.Components.OfType<PlanetTrackerSessionComponent>().FirstOrDefault();
        foreach(var (block,bed) in beds){
            if(!Valid(server,block)||bed.Site==Site.Culture)continue;
            var pose=(MatrixD)block.Data.GetWorldTransform();
            var position=pose.Translation;
            bool known=block.Grid.Data.TryGet<GravityEffectData>(out var effect);
            Vector3D field=known?(Vector3D)effect.GravitySum:default;
            // Static terrain grids can lack a rigid-body gravity component.
            if(!known&&tracker!=null){
                foreach(var world in tracker.Planets){
                    if(world.Lifetime.IsInvalidOrExpired)continue;
                    if(world.Component.Entity.TryGet<GravityGeneratorComponent>() is {GravityShape:GravityShapeType.Spherical} gravity&&
                       (world.Transform.Position-position).Length()<=gravity.AffectDistance)
                        field+=(Vector3D)gravity.GetGravityAtPoint(position).GravitySum;
                }
                known=true;
            }
            var speed=Vector3D.Zero;
            if(block.Grid.Data.TryGet<RigidBodyData>(out var body)){
                speed=body.LinearVelocity;
                if(block.Grid.Data.TryGet<RigidBodyMassProperties>(out var mass)){
                    var frame=(MatrixD)block.Grid.Data.GetWorldTransform();
                    var center=Vector3D.Transform((Vector3D)mass.CenterOfMass,frame);
                    speed+=Vector3D.Cross((Vector3D)body.AngularVelocity,position-center);
                }
            }
            bool jump=lastPositions.TryGetValue(block,out var before)&&
                (position-before-speed*.5).LengthSquared()>100*100;
            lastPositions[block]=position;
            if(physics==null||!known&&bed.Site==Site.Bed){bed.Weight.Reset();continue;}
            if(physics.GlobalGravity!=Vector3.Zero)field+=(Vector3D)physics.GlobalGravity;
            bed.Weight.Sample(halfSecond,SampleVector(field),SampleVector(speed),SampleVector(pose.Up),bed.Site==Site.Bed,jump,physics.GravityMultiplier);
        }
    }
}
