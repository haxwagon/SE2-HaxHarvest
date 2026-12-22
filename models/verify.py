"""Validate shipped FBX files read back into a clean Blender scene.
Run with blender -b --factory-startup --python-exit-code 1 --python models/verify.py
"""
import bpy,sys,math,json,struct
from pathlib import Path
from mathutils import Vector
sys.path.insert(0,str(Path(__file__).resolve().parent))
import sdk
import soil

args=sys.argv[sys.argv.index('--')+1:] if '--' in sys.argv else []
expected={'Kitchen':(2.5,2.5,1),'HydroponicPod':(.5,1.5,.5),'IceProcessor':(.5,1.5,.5),'IceProcessorLarge':(1.5,2,1.5),
          'GardenBed':(2.5,.5,.5),'HydroponicRack':(2.5,1.5,.5)}
machinery={'CultureCabinet':(1.5,2,1),'IngredientMill':(1,1,1),'PrepCounter':(2,1,1),
           'Fermenter':(1,1.5,1),'VacuumDryer':(1.5,1,1),'ColdLocker':(1,2,1),
           'NutrientRecycler':(1,1.5,1),'MealDispenser':(1,1.5,1)}
expected.update(machinery)
small={'Compact'+s for s in ('IngredientMill','VacuumDryer','Fermenter','ColdLocker','MealDispenser','NutrientRecycler')}
expected.update({k:(.5,1,.5) for k in small})
expected.update({'CompactGalley':(1,1.5,.5),'CompactGardenBed':(.5,.5,.5),'CulturePod':(.5,1.5,.5)})
labs={'GeneticsLab':(1.5,2,1.5),'CompactGeneticsLab':(.5,1.5,.5)}
expected.update(labs)
def verify(key,stage):
    folder=sdk.assets/key/'Geometry'
    meshname=key+stage
    model=json.loads((folder/(meshname+'.model')).read_text())['$Value']
    def check_id(path,ref):
        code=sdk.identity(path.relative_to(sdk.assets).as_posix())
        assert json.loads(Path(str(path)+'.meta').read_text())['$Value']['AssetID']==code
        assert ref=='{G}'+code
    c=folder/(key+'_collision.gltf')
    check_id(c,model['CollisionShapesAsset']['AssetReference'])
    body=json.loads(c.read_text())
    assert len(body['nodes'])==1
    xyz=expected[key]
    pivot=tuple(.125 if n%.5==0 else 0 for n in xyz)
    assert tuple(body['nodes'][0]['translation'])==pivot
    assert body['accessors'][0]['max']==[n*.5 for n in xyz]
    assert body['accessors'][0]['min']==[-n*.5 for n in xyz]
    data=(folder/body['buffers'][0]['uri']).read_bytes()
    assert len(data)==168
    points=[Vector(p) for p in struct.iter_unpack('<3f',data[:96])]
    assert len({tuple(p) for p in points})==8
    for point in points:
        assert all(abs(abs(c)-n*.5)<1e-6 for c,n in zip(point,xyz))
    for a,b,c in struct.iter_unpack('<3H',data[96:]):
        origin=points[a]
        assert (points[b]-origin).cross(points[c]-origin).dot(origin)>0
    for material in model['MaterialAssignments']:
        assert sdk.assignment(meshname,material['MaterialName'])==material['MaterialReference']
    assembly=json.loads((folder.parent/(key+'_Model.partialdef')).read_text())['$Value']['Manipulator']
    check_id(folder/(key+'.model'),assembly['Model'])
    progress={v['Value']['BuildRatioLowerBound']:v['Value']['Model'] for v in assembly['BuildProgressModels']}
    check_id(folder/(meshname+'.model'),progress[{'_Foundation':0,'_Assembly':.5333,'':1}[stage]])
    ports={}
    terminal=None
    for d in assembly['Dummies']['Changed']:
        du=d['Value']
        if du['Name']=='TerminalFront':
            pos=du['Transform']['Transform']['Position']
            terminal=Vector(tuple(pos[k] for k in 'XYZ'))-Vector(pivot)
        if du['Name'].startswith('Conveyor'):
            pos=du['Transform']['Transform']['Position']
            ports[du['Name']]=Vector(tuple(pos[k] for k in 'XYZ'))-Vector(pivot)
    required={'ConveyorLeft','ConveyorRight','ConveyorBottom'}
    if key.startswith('IceProcessor'):required.update(('ConveyorTop','ConveyorBack'))
    if key in ('Kitchen','CompactGalley') or key in machinery or key in small or key in labs:required.add('ConveyorBack')
    assert set(ports)==required,(key,set(ports))
    distant=key in ('IceProcessorLarge','GeneticsLab') or (key=='Kitchen' and stage!='_Foundation')
    assert len(model['GeometryAssets'])==(5 if distant else 4)
    counts=[]
    for i,ref in enumerate(model['GeometryAssets']):
        if key=='CompactGardenBed':
            assert len(ref['UsedMaterials'])<=[4,3,1,1][i]
        f=folder/(meshname+(f'_LOD{i}' if i else '')+'.fbx')
        check_id(f,ref['AssetReference'])
        bpy.ops.wm.read_factory_settings(use_empty=True)
        bpy.ops.import_scene.fbx(filepath=str(f))
        ob,=bpy.context.scene.objects
        assert ob.name=='Fracture_01'
        mesh=ob.data
        assert not mesh.validate(verbose=True)
        assert sorted(m.name for m in mesh.materials)==sorted(ref['UsedMaterials'])
        assert len(mesh.uv_layers)==1
        mesh.calc_tangents()
        uvs=mesh.uv_layers.active.data
        pts=[]
        for v in mesh.vertices:
            x,y,z=ob.matrix_world@v.co
            pt=Vector((x,z,-y))-Vector(pivot)
            assert all(math.isfinite(q) and abs(q)<=n*.5+1e-5 for q,n in zip(pt,xyz)),(key,i,pt)
            pts.append(pt)
        for axis,n in enumerate(xyz):
            assert max(pt[axis] for pt in pts)-min(pt[axis] for pt in pts)>n*.86,(key,i,axis)
        if (key in machinery or key in small or key in labs or key in ('CompactGalley','CompactGardenBed','CulturePod')) and not stage and not i:
            from mathutils.bvhtree import BVHTree
            geometry=BVHTree.FromPolygons(pts,[tuple(p.vertices) for p in mesh.polygons],all_triangles=True)
            control_height=.75 if key in small or key=='CompactGeneticsLab' else 1.0 if key=='CompactGalley' else .25
            assert terminal and (terminal-Vector((0,control_height-xyz[1]/2,.018-xyz[2]/2))).length<1e-5,(key,terminal)
            for dx in (-.18,0,.18):
                for dy in (-.075,0,.075):
                    hit,_,_,_=geometry.ray_cast(terminal+Vector((dx,dy,-.1)),Vector((0,0,1)))
                    assert hit and abs(hit.z-terminal.z)<.0275,(key,hit)
            if key=='CulturePod':
                for dx in (-.204,0,.204):
                    for dz in (-.19,0,.19):
                        p=Vector((dx,.13,dz))
                        _,_,_,down=geometry.ray_cast(p,Vector((0,-1,0)))
                        _,_,_,up=geometry.ray_cast(p,Vector((0,1,0)))
                        assert abs(down-.13)<1e-5 and up+down>.410,(p,down,up)
            if key=='CompactGardenBed':
                for x in (-.10,0,.10):
                    for z in (-.094,0,.094):
                        hit,_,face,_=geometry.ray_cast(Vector((x,.30,z)),Vector((0,-1,0)))
                        assert .201<hit.y<.239 and mesh.materials[mesh.polygons[face].material_index].name==soil.name
            if key=='CultureCabinet':
                # Coordinates below are relative to the block centre, not the
                # quarter-cell-offset SDK pivot. Probe the usable growing box.
                for x in (-.33,.33):
                    for y in (-.25,.40):
                        for dx in (-.25,0,.25):
                            for dz in (-.19,0,.19):
                                p=Vector((x+dx,y+.13,-.25+dz))
                                _,_,_,down=geometry.ray_cast(p,Vector((0,-1,0)))
                                _,_,_,up=geometry.ray_cast(p,Vector((0,1,0)))
                                assert abs(down-.13)<1e-5 and up+down>.410,(p,down,up)
                        _,_,face,d=geometry.ray_cast(Vector((x,y+.13,-.25)),Vector((0,0,-1)))
                        assert abs(d-.209)<1e-5
                        assert mesh.materials[mesh.polygons[face].material_index].name=='ClearGlass'
        if key.startswith('IceProcessor') and not stage and i<3:
            from mathutils.bvhtree import BVHTree
            geometry=BVHTree.FromPolygons(pts,[tuple(p.vertices) for p in mesh.polygons],all_triangles=True)
            width,height,_=xyz
            assert 'ClearGlass' not in ref['UsedMaterials']
            # Cast from outside the housing through the centre and all four
            # corners of every planned runtime segment on the front panel.
            for segment in range(10):
                centre=.5-height/2+(.238+segment*.04)*(height-.5)
                for u,v in [(0,0),(-1,-1),(-1,1),(1,-1),(1,1)]:
                    eye=Vector((u*.066*width,centre+v*.013*(height-.5),-width))
                    hit,_,face,_=geometry.ray_cast(eye,Vector((0,0,1)))
                    assert hit and abs(hit.z+.427*width)<1e-5,(meshname,i,segment,u,v,hit)
                    assert hit.z>-.432*width
                    assert mesh.materials[mesh.polygons[face].material_index].name in ('PaintedMetalDarker','PaintedMetalGrey')
        if key in ('HydroponicPod','HydroponicRack') and not stage and not i:
            # Probe the exported chamber in game axes. Keep the plant pivot on the
            # socket and the mature leaf span within the four actual panes.
            from mathutils.bvhtree import BVHTree
            collision=BVHTree.FromPolygons(pts,[tuple(p.vertices) for p in mesh.polygons],all_triangles=True)
            bay_centres=[0] if key=='HydroponicPod' else [(j-1.5)*.5675 for j in range(4)]
            for x in bay_centres:
                probe=Vector((x,0,0))
                rays=[(0,0,1),(0,0,-1)]
                if key=='HydroponicPod':rays.extend([(1,0,0),(-1,0,0)])
                for direction in rays:
                    _,_,face,distance=collision.ray_cast(probe,Vector(direction))
                    assert abs(distance-.229)<1e-5,(direction,distance)
                    assert mesh.materials[mesh.polygons[face].material_index].name=='ClearGlass'
                _,_,_,down=collision.ray_cast(probe,Vector((0,-1,0)))
                _,_,_,up=collision.ray_cast(probe,Vector((0,1,0)))
                assert abs(down-.15)<1e-5 and abs(up-.70)<1e-5,(down,up)
                for z in (-.125,.125):
                    _,_,face,lamp=collision.ray_cast(Vector((x,0,z)),Vector((0,1,0)))
                    assert mesh.materials[mesh.polygons[face].material_index].name=='EmissiveWhite'
                    assert abs(lamp-.69)<1e-5 and lamp+down>.832
        if i<2 and stage!='_Foundation':
            # Match the actual yellow ring on each imported FBX to the SDK dummy.
            yellow={k for p in mesh.polygons if mesh.materials[p.material_index].name=='PaintedMetalYellow' for k in p.vertices}
            for name,centre in ports.items():
                axis=1 if name in ('ConveyorBottom','ConveyorTop') else 2 if name=='ConveyorBack' else 0
                dist,radius=(.008,.211) if stage else (.0005,.204)
                offsets=[pts[k]-centre for k in yellow if abs(abs(pts[k][axis]-centre[axis])-dist)<1e-5]
                for d in set(range(3))-{axis}:
                    for sign in (-1,1):
                        assert sum(abs(v[d]-radius*sign)<1e-5 for v in offsets)==2,(meshname,i,name,d,sign)
        for p in mesh.polygons:
            assert p.area>1e-10 and len(p.vertices)==3
            a,b,c=(uvs[k].uv.to_3d() for k in p.loop_indices)
            assert (b-a).cross(c-a).length>1e-10
        for loop in mesh.loops:
            assert abs(loop.normal.length-1)<1e-3 and abs(loop.tangent.length-1)<1e-3
            assert abs(loop.normal.dot(loop.tangent))<1e-3
        counts.append(len(mesh.polygons))
    assert all(a>b for a,b in zip(counts,counts[1:]))
    assert all(a<=b for a,b in zip(counts,[10000,1999,399,32,12]))
    print('PASS',meshname,counts,'triangles, bounds, metadata, collision, normals, UVs and tangents',flush=True)
for k in args or expected:
    for stage in ('','_Foundation','_Assembly'):verify(k,stage)
