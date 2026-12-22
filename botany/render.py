"""Build source-quality geometry plates. Run with blender -b --factory-startup --python render.py -- lettuce"""
import bpy
import sys
import math
from pathlib import Path
from mathutils import Vector
ROOT=Path(__file__).resolve().parent
sys.path.insert(0,str(ROOT))
import crops

def material(name,rgb,metal=.0,rough=.35,organic=False):
    mat=bpy.data.materials.new(name)
    mat.diffuse_color=(*rgb,1)
    mat.use_nodes=True
    nodes=mat.node_tree.nodes
    links=mat.node_tree.links
    shader=nodes.get('Principled BSDF')
    shader.inputs['Base Color'].default_value=(*rgb,1)
    shader.inputs['Metallic'].default_value=metal
    shader.inputs['Roughness'].default_value=rough
    if organic:
        shader.inputs['Sheen Weight'].default_value=.1
        shader.inputs['Subsurface Weight'].default_value=.055
        shader.inputs['Subsurface Scale'].default_value=.005
        tex=nodes.new('ShaderNodeTexCoord')
        noise=nodes.new('ShaderNodeTexNoise')
        noise.inputs['Scale'].default_value=86 if name!='Coir' else 300
        noise.inputs['Detail'].default_value=4
        bump=nodes.new('ShaderNodeBump')
        bump.inputs['Strength'].default_value=.31
        bump.inputs['Distance'].default_value=.00053
        links.new(tex.outputs['Object'],noise.inputs['Vector'])
        links.new(noise.outputs['Fac'],bump.inputs['Height'])
        links.new(bump.outputs['Normal'],shader.inputs['Normal'])
        ramp=nodes.new('ShaderNodeValToRGB')
        for stop,t in zip(ramp.color_ramp.elements,(.45,1.32)):
            stop.color=(*[min(c*t,1) for c in rgb],1)
        links.new(noise.outputs['Fac'],ramp.inputs['Fac'])
        links.new(ramp.outputs['Color'],shader.inputs['Base Color'])
    return mat

def linear(hex):
    return [((int(hex[i:i+2],16)/255+.055)/1.055)**2.4 for i in (0,2,4)]

def crop_object(crop,stage,lod):
    v,f,c=crops.make(crop,stage,lod)
    mesh=bpy.data.meshes.new('Fracture_01')
    # Generate the tangent basis in millimetres so polygon area thresholds
    # cannot flatten sub-millimetre petal edges during normal calculation.
    mesh.from_pydata([(x*1000,y*1000,z*1000) for x,y,z in v],[],f)
    mesh.update()
    assert not mesh.validate()
    used=sorted(set(c))
    for m in used:mesh.materials.append(palette[m])
    uv=mesh.uv_layers.new(name='UVMap')
    for face,name in zip(mesh.polygons,c):
        face.material_index=used.index(name)
        face.use_smooth=True
        axis=max(range(3),key=lambda j:abs(face.normal[j]))
        for j in face.loop_indices:
            q=mesh.vertices[mesh.loops[j].vertex_index].co
            uv.data[j].uv=(q[(axis+1)%3]/1000+.5,q[(axis+2)%3]/1000+.5)
    mesh.calc_tangents()
    # On tightly folded tips an interpolated smooth normal may run exactly
    # along the UV axis. Isolate these triangles with a local planar chart.
    for iteration in range(8):
        bad={loop.index//3 for loop in mesh.loops if loop.tangent.length<.99}
        if not bad:break
        mesh.free_tangents()
        for j in bad:
            face=mesh.polygons[j]
            face.use_smooth=False
            for idx,coord in zip(face.loop_indices,((0,0),(1,0),(0,1))):
                uv.data[idx].uv=coord
        mesh.update()
        mesh.calc_tangents()
    assert all(loop.tangent.length>.99 for loop in mesh.loops),(crop,stage,lod,min(loop.tangent.length for loop in mesh.loops))
    mesh.free_tangents()
    for point in mesh.vertices: point.co*=.001
    mesh.update()
    ob=bpy.data.objects.new('Fracture_01',mesh)
    bpy.context.scene.collection.objects.link(ob)
    return ob

def export(crop):
    folder=ROOT/'bin'/crop
    folder.mkdir(parents=True,exist_ok=True)
    for stage in range(5):
        for lod in range(4):
            ob=crop_object(crop,stage,lod)
            bpy.context.view_layer.objects.active=ob
            ob.select_set(True)
            key=crop+'_'+crops.STAGES[stage]+('_LOD'+str(lod) if lod else '')
            result=bpy.ops.export_scene.fbx(filepath=str(folder/(key+'.fbx')),use_selection=True,
                object_types={'MESH'},use_mesh_modifiers=False,bake_anim=False,axis_forward='-Z',axis_up='Y',
                apply_unit_scale=True,apply_scale_options='FBX_SCALE_UNITS',use_tspace=True)
            assert 'FINISHED' in result
            bpy.data.objects.remove(ob,do_unlink=True)

def cylinder(x,z,r,h,mat):
    bpy.ops.mesh.primitive_cylinder_add(vertices=96,radius=r,depth=h,location=(x,0,z))
    ob=bpy.context.object
    ob.data.materials.append(mat)
    b=ob.modifiers.new('soft bevel','BEVEL'); b.width=.0017; b.segments=3
    ob.modifiers.new('weighted normals','WEIGHTED_NORMAL')

def tray(x):
    cylinder(x,-.056,.166,.030,gunmetal)
    cylinder(x,-.039,.167,.008,amber)
    cylinder(x,-.025,.173,.028,ceramic)
    cylinder(x,-.014,.156,.014,gunmetal)
    cylinder(x,-.008,.143,.008,liner)
    cylinder(x,-.007,.066,.014,ceramic)
    cylinder(x,-.005,.048,.012,gunmetal)
    for j in range(20):
        theta=math.pi*j/10
        bpy.ops.mesh.primitive_cube_add(size=1,location=(x+.104*math.cos(theta),.104*math.sin(theta),-.004))
        ob=bpy.context.object
        ob.rotation_euler.z=theta
        ob.dimensions=(.051,.006,.005)
        ob.data.materials.append(gunmetal)

def label(text,pos,size,mat):
    font=bpy.data.curves.new('Label','FONT')
    font.body=text
    font.align_x='CENTER'; font.align_y='CENTER'
    font.size=size
    font.materials.append(mat)
    ob=bpy.data.objects.new('Label',font)
    bpy.context.scene.collection.objects.link(ob)
    ob.location=pos
    ob.rotation_euler=cam.rotation_euler

def render(crop):
    global palette,gunmetal,amber,ceramic,liner,cam
    bpy.ops.wm.read_factory_settings(use_empty=True)
    sc=bpy.context.scene
    palette={name:material(name,linear(hex),rough=.40,organic=True) for name,hex in crops.COLORS.items()}
    if '--export' in sys.argv:export(crop)
    if '--no-render' in sys.argv:return
    gunmetal=material('Carbon',(.037,.053,.061),.5)
    liner=material('Collar',(.117,.132,.142),.32)
    ceramic=material('Ceramic',(.73,.77,.76),.16)
    amber=material('Amber',(.9,.39,.009),.3)
    bg=material('Backdrop',(.014,.039,.040),0,.81)
    lighttext=material('Type',(.73,.9,.84))
    bpy.ops.mesh.primitive_plane_add(size=22,location=(0,0,-.071))
    bpy.context.object.data.materials.append(bg)
    sc.world=bpy.data.worlds.new('Studio'); sc.world.color=(.24,.32,.27)
    cam=bpy.data.objects.new('Camera',bpy.data.cameras.new('Camera'))
    sc.collection.objects.link(cam); sc.camera=cam
    cam.data.type='ORTHO'
    target=Vector((0,0,.076))
    cam.location=target+Vector((0,-3,1.72))
    cam.rotation_euler=(target-cam.location).to_track_quat('-Z','Y').to_euler()
    cam.data.ortho_scale=2.65
    for xyz,en,color in [((-1.5,-1.6,2.4),120,(1,.95,.8)),((1.6,-.8,1.6),60,(.75,.92,1)),((0,1,2),135,(.93,1,.82))]:
        light=bpy.data.lights.new("Softbox","AREA")
        light.energy=en;light.shape='DISK';light.size=1.35;light.color=color
        ob=bpy.data.objects.new("Softbox",light)
        sc.collection.objects.link(ob);ob.location=xyz
        ob.rotation_euler=(target-ob.location).to_track_quat('-Z','Y').to_euler()
    scale=min(1.,.443/max(v[2] for v in crops.make(crop,4,0)[0]))
    at=[-1.,-.56,-.1,.395,.97]
    stems=[]
    for i,x in enumerate(at):
        tray(x)
        ob=crop_object(crop,i,0)
        ob.location.x=x
        ob.scale=(scale,)*3
        stems.append(ob)
        label(str(i+1).zfill(2)+'   /   '+crops.STAGES[i].upper(),(x,-.47,.021),.033,lighttext)
    sc.render.engine='CYCLES';sc.cycles.samples=12;sc.cycles.use_denoising=True
    sc.cycles.max_bounces=5
    sc.render.resolution_percentage=100
    sc.render.image_settings.file_format='PNG'
    sc.render.resolution_x=1920;sc.render.resolution_y=670 if crop!='lettuce' else 590
    sc.render.filepath=str(ROOT/(crop+'.png'))
    bpy.ops.render.render(write_still=True)
    if '--close' in sys.argv:
        sc.render.resolution_x=940;sc.render.resolution_y=820
        cam.location.x=at[4]
        cam.location.z+=.063 if crop=='lettuce' else .085
        cam.data.ortho_scale=.739
        sc.render.filepath=str(ROOT/(crop+'-close.png'))
        bpy.ops.render.render(write_still=True)

def atlas():
    """Orthographic studio contact sheet built directly from the 3D library."""
    import flora
    global palette, cam
    bpy.ops.wm.read_factory_settings(use_empty=True)
    sc=bpy.context.scene
    sc.world=bpy.data.worlds.new('Studio')
    sc.world.color=(.17,.19,.23)
    cam=bpy.data.objects.new('Camera',bpy.data.cameras.new('Camera'))
    sc.collection.objects.link(cam)
    sc.camera=cam
    cam.location=Vector((0,-15,6))
    cam.rotation_euler=(-cam.location).to_track_quat('-Z','Y').to_euler()
    cam.data.type='ORTHO'
    cam.data.ortho_scale=8.26
    view=cam.rotation_euler.to_matrix()
    def at(x,y,z=0):
        return view@Vector((x,y,z))
    palette={name:material(name,linear(hexc),rough=.47,organic=True) for name,hexc in crops.COLORS.items()}
    def ink(name,hexcode):
        mat=bpy.data.materials.new(name)
        mat.use_nodes=True
        nodes=mat.node_tree.nodes
        emit=nodes.new('ShaderNodeEmission')
        emit.inputs[0].default_value=(*linear(hexcode),1)
        mat.node_tree.links.new(emit.outputs[0],nodes.get('Material Output').inputs[0])
        return mat
    def panel(x,y,w,h,mat,z=-1):
        bpy.ops.mesh.primitive_plane_add(size=1,location=at(x,y,z))
        ob=bpy.context.object
        ob.rotation_euler=cam.rotation_euler
        ob.scale=(w,h,1)
        ob.data.materials.append(mat)
        ob.visible_shadow=False
        ob.visible_diffuse=False
    paper=ink('Frame','081919')
    slate=ink('Tile','142D30')
    white=ink('White','F3F7EE')
    grey=ink('Grey','B0CCCF')
    tints={s:ink(s,c) for s,c in [('Bed','EFBC73'),('Hybrid','B2E07C'),('Flow','55D4DB'),('Orbit','9BAAFA'),('Dark','E6B7EA')]}
    panel(0,0,9,9,paper,-1.2)
    label('HAXHARVEST    /    CROP LIBRARY',at(0,3.83,.3),.158,white)
    label('56 species      /      harvest stage      /      individual scale',at(0,3.666,.3),.083,grey)
    for i,medium in enumerate(tints):
        label({'Bed':'Garden bed','Hybrid':'Hybrid','Flow':'Hydroponics','Orbit':'Low gravity','Dark':'Culture cabinet'}[medium],
              at((i-2)*1.36,3.48,.3),.092,tints[medium])
    keys=sorted(flora.MEDIA,key=lambda k:list(tints).index(flora.MEDIA[k]))
    for i,key in enumerate(keys):
        x,y=(i%8-3.5)*1.008,2.874-i//8*1.032
        panel(x,y,.986,1.004,slate)
        panel(x,y-.491,.986,.014,tints[flora.MEDIA[key]])
        plant=crop_object(key,4,1)
        pts=[view.transposed()@v.co for v in plant.data.vertices]
        lo=Vector(tuple(min(p[a] for p in pts) for a in range(3)))
        hi=Vector(tuple(max(p[a] for p in pts) for a in range(3)))
        size=min(.82/(hi.x-lo.x),.732/(hi.y-lo.y))
        plant.scale=(size,)*3
        plant.location=at(x-size*(hi.x+lo.x)*.5,y-.297-size*lo.y)
        label(flora.NAMES[key],at(x,y-.397,.65),.076,white)
    for xyz,en,color in [((-3.5,-6,7),1080,(1,.96,.80)),((4,-4,3),680,(.8,.94,1)),((0,3,4),1220,(.7,1,.93))]:
        light=bpy.data.lights.new('Softbox','AREA')
        light.energy=en;light.shape='DISK';light.size=6;light.color=color
        ob=bpy.data.objects.new('Softbox',light);ob.location=xyz
        sc.collection.objects.link(ob)
        ob.rotation_euler=(-Vector(xyz)).to_track_quat('-Z','Y').to_euler()
    sc.render.engine='CYCLES'
    sc.cycles.samples=8;sc.cycles.use_denoising=True;sc.cycles.max_bounces=3
    sc.render.resolution_percentage=100
    sc.render.resolution_x=2720;sc.render.resolution_y=2720
    sc.render.image_settings.file_format='PNG'
    sc.render.filepath=str(ROOT/'crop-atlas.png')
    bpy.ops.render.render(write_still=True)

args=sys.argv[sys.argv.index('--')+1:]
if '--atlas' in args:atlas()
for item in args:
    if not item.startswith('--'):render(item)
