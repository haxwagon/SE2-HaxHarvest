"""Assemble a construction review sheet directly from the exported near FBXs."""
from pathlib import Path
from mathutils import Vector, Matrix
import bpy,sys
sys.path.insert(0,str(Path(__file__).resolve().parent))
import blocks as b
import sdk

rows=[('HydroponicPod','Hydroponic Pod'),('HydroponicRack','Hydroponic Rack'),
      ('GardenBed','Garden Bed'),('IceProcessor','Ice Processor  /  Small'),
      ('IceProcessorLarge','Ice Processor  /  Large'),('Kitchen','Kitchen')]
sheet='Construction'
if '--labs' in sys.argv:
    sheet='Labs'
    rows=[('GeneticsLab','Genetics Lab'),('CompactGeneticsLab','Compact Genetics Lab')]
if '--compact' in sys.argv:
    sheet='Compact'
    rows=[('CompactGardenBed','Garden Bed'),('CulturePod','Culture Pod'),
          ('CompactIngredientMill','Ingredient Mill'),('CompactGalley','Galley'),
          ('CompactFermenter','Fermenter'),('CompactVacuumDryer','Vacuum Dryer'),
          ('CompactColdLocker','Cold Locker'),('CompactNutrientRecycler','Nutrient Recycler'),
          ('CompactMealDispenser','Meal Dispenser')]
if '--equipment' in sys.argv:
    sheet='Equipment'
    rows=[('CultureCabinet','Culture Cabinet'),('IngredientMill','Ingredient Mill'),
          ('PrepCounter','Prep Counter'),('Fermenter','Fermenter'),('VacuumDryer','Vacuum Dryer'),
          ('ColdLocker','Cold Locker'),('NutrientRecycler','Nutrient Recycler'),('MealDispenser','Meal Dispenser')]
stages=[('_Foundation','01    FOUNDATION'),('_Assembly','02    ASSEMBLY'),('','03    COMPLETE')]
b.setup()
scene=b.scene
scene.render.engine='CYCLES'
scene.cycles.samples=4 if sheet=='Compact' else 5 if sheet in ('Equipment','Labs') else 9
scene.cycles.min_transparent_bounces=8
scene.cycles.use_denoising=True
scene.render.image_settings.file_format='PNG'
scene.render.resolution_percentage=100
scene.render.resolution_x=1450 if sheet=='Compact' else 1800
height=20+(len(rows)-5)*3.53
scene.render.resolution_y=round(height*117*scene.render.resolution_x/1800)
scene.view_settings.look='AgX - Medium High Contrast'
scene.world=bpy.data.worlds.new('Studio')
scene.world.color=(.39,.44,.53)

def ink(name,rgb):
    m=b.mat(name,rgb)
    shader=m.node_tree.nodes.new('ShaderNodeEmission')
    shader.inputs[0].default_value=(*rgb,1)
    output=m.node_tree.nodes.get('Material Output')
    m.node_tree.links.new(shader.outputs[0],output.inputs[0])
    return m

bg=ink('Background',(.013,.022,.033))
line=ink('Hairline',(.097,.15,.194))
light=ink('Lettering',(.99,1.15,1.2))
accent=ink('Gold',(1.95,1.04,.028))
dim=ink('Callout',(.4,.62,.74))

def heading(string,x,y,size,material,alignment='LEFT'):
    data=bpy.data.curves.new('Legend','FONT')
    data.align_x=alignment
    data.align_y='CENTER'
    data.body=string
    data.size=size
    obj=bpy.data.objects.new(string,data)
    obj.location=(x,y,3)
    scene.collection.objects.link(obj)
    obj.visible_shadow=False
    data.materials.append(material)
    return obj

def bar(x,y,w,h,material,depth=2.5):
    points=[(x+i*w/2,y+j*h/2,depth) for i,j in [(-1,-1),(1,-1),(1,1),(-1,1)]]
    data=bpy.data.meshes.new('Line')
    data.from_pydata(points,[],[(0,1,2,3)])
    obj=bpy.data.objects.new('Trim',data)
    scene.collection.objects.link(obj)
    obj.visible_shadow=False
    obj.visible_diffuse=False
    obj.visible_glossy=False
    data.materials.append(material)

bar(0,10-height/2,20,height+5,bg,-4)
bar(-6.99,9.16,.068,.58,accent)
heading('HaxHarvest',-6.82,9.18,.61,light)
heading('SPACE ENGINEERS 2    /    '+('COMPACT MACHINES' if sheet=='Compact' else 'CONSTRUCTION STAGES'),6.95,9.13,.231,dim,'RIGHT')
bar(0,8.73,13.98,.015,line)
for col,(_,title) in enumerate(stages):heading(title,(col-1)*4.74,8.37,.243,accent,'CENTER')

def place(key,stage,x,y):
    width,depth,height,_=b.specs[key]
    file=sdk.assets/key/'Geometry'/(key+stage+'.fbx')
    bpy.ops.import_scene.fbx(filepath=str(file),use_image_search=False)
    ob,=bpy.context.selected_objects
    ob.name=key+stage
    for slot in ob.material_slots:
        name=slot.material.name.split('.')[0]
        slot.material=bpy.data.materials[name]
        if name==b.earth.name:
            node=b.earth.node_tree.nodes
            link=b.earth.node_tree.links.new
            def sample(kind):
                n=node.new('ShaderNodeTexImage')
                n.image=bpy.data.images.load(str(sdk.assets/'GardenBed'/'Geometry'/('Soil_'+kind+'.png')))
                if kind=='normal':n.image.colorspace_settings.name='Non-Color'
                n.image.pack()
                n.image.filepath='//../Mod/HaxHarvest/Assets/GardenBed/Geometry/Soil_'+kind+'.png'
                return n.outputs[0]
            normal=node.new('ShaderNodeNormalMap')
            link(sample('albedo'),node.get('Principled BSDF').inputs['Base Color'])
            link(sample('normal'),normal.inputs[1])
            link(normal.outputs[0],node.get('Principled BSDF').inputs['Normal'])
    offset=Vector([.125,0 if depth%500 else -.125,0 if height%500 else .125])
    axis=Vector((.74,-1.63,1.05 if height==1000 and depth==1000 else .92 if height==500 else .65)).normalized()
    u=Vector((0,0,1)).cross(axis).normalized()
    v=axis.cross(u)
    m=Matrix((u,v,axis))
    fit=Vector((width*.001,depth*.001,height*.001))
    factor=min(4.16/sum(abs(a)*s for a,s in zip(u,fit)),2.91/sum(abs(a)*s for a,s in zip(v,fit)))
    for pt in ob.data.vertices:
        p=ob.matrix_world@pt.co-offset
        pt.co=m@Vector((-p.x,-p.y,p.z))*factor
    ob.data.update()
    ob.matrix_world=Matrix.Translation((x,y,0))

for i,(key,title) in enumerate(rows):
    y=6.15-i*3.53
    w,d,h,_=b.specs[key]
    heading(title,-6.96,y+1.71,.266,light)
    heading(f'{w/1000:g} x {d/1000:g} x {h/1000:g} m',6.96,y+1.71,.208,dim,'RIGHT')
    bar(0,y-1.54,13.95,.009,line)
    for j,(stage,_) in enumerate(stages):place(key,stage,(j-1)*4.74,y)
heading('WIDTH  x  DEPTH  x  HEIGHT      /      SCALE IS CONSISTENT WITHIN EACH ROW',-6.96,10.35-height,.144,dim)
heading('BLENDER    /    SDK GEOMETRY',6.96,10.35-height,.144,dim,'RIGHT')

for axis,energy,color in [((-.65,.97,1.45),4,(1,.92,.82)),((1,.53,.86),3,(.78,.9,1)),((0,-.8,-.73),1.2,(.95,.98,1))]:
    bpy.ops.object.light_add(type='SUN')
    ob=bpy.context.object
    ob.rotation_euler=(-Vector(axis)).to_track_quat('-Z','Y').to_euler()
    ob.data.energy=energy
    ob.data.color=color
    ob.data.angle=.26
bpy.ops.object.camera_add(location=(0,10-height/2,16))
scene.camera=cam=bpy.context.object
cam.data.type='ORTHO'
cam.data.ortho_scale=max(height,1800/117)
scene.render.use_stamp_filename=False
scene.render.filepath='//'+sheet+'.png'
bpy.context.preferences.filepaths.save_version=0
bpy.ops.wm.save_as_mainfile(filepath=str(b.source/(sheet+'.blend')),compress=True)
bpy.ops.render.render(write_still=True)
