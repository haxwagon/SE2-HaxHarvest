"""Procedural, repeatable 1 m garden mix. No dependencies beyond Blender's Python."""
import struct,zlib
import bpy
import numpy as np
import sdk

N=512
path=sdk.assets/'GardenBed/Geometry'
name='HaxHarvestSoil'
sdk.materials[name]=sdk.identity('GardenBed/Geometry/Soil.def')

def png(kind,channels):
    target=path/('Soil_'+kind+'.png')
    def chunk(tag,data):
        return struct.pack('>I',len(data))+tag+data+struct.pack('>I',zlib.crc32(tag+data))
    raw=np.uint8(np.clip(channels,0,255))
    payload=b''.join(b'\0'+row.tobytes() for row in raw)
    target.write_bytes(b'\x89PNG\r\n\x1a\n'+chunk(b'IHDR',struct.pack('>IIBBBBB',N,N,8,2,0,0,0))+
                       chunk(b'IDAT',zlib.compress(payload,8))+chunk(b'IEND',b''))
    return sdk.metadata(target)

def generate():
    rng=np.random.default_rng(14682)
    Y,X=np.mgrid[:N,:N]
    def noise(freq):
        tile=rng.standard_normal((freq,freq))
        def axis(a):
            q=a*(freq/N)
            i=q.astype(int)
            f=q-i
            return i,(i+1)%freq,f*f*(3-2*f)
        x,u,s=axis(X)
        y,v,t=axis(Y)
        return (1-t)*((1-s)*tile[y,x]+s*tile[y,u])+t*((1-s)*tile[v,x]+s*tile[v,u])
    patches=noise(6)*.5+noise(18)*.36+noise(41)*.29
    grains=noise(91)*.47+noise(192)*.44+noise(368)*.35+noise(N)*.33
    pebble=np.clip((noise(122)-1.04)*1.9,0,1)
    fiber=np.clip((noise(274)-1.46)*1.7,0,1)
    shade=1+patches*.25+grains*.36
    base=shade[:,:,None]*[106,68,43]+pebble[:,:,None]*[44,36,25]+fiber[:,:,None]*[78,69,45]
    albedo=png('albedo',base)
    height=patches*3+grains*.42+pebble*.64+fiber*.32
    dx,dy=[(np.roll(height,1,i)-np.roll(height,-1,i))*.52 for i in (1,0)]
    normal=np.stack([dx,dy,np.ones_like(dx)],axis=2)
    nr=png('normal',128+127*normal/np.linalg.norm(normal,axis=2)[:,:,None])
    bundles={'System.Runtime':'1.0.0.0','VRage':'4.1.1.97'}
    def composite(kind,preset,sources):
        p=path/('Soil_'+kind+'.comptex')
        cls='VRage:Keen.VRage.ContentPipeline.Textures.Composite.CompositeTexture'
        channels=[{'$Type':cls+'PresetModel+SourceConstantValue','ConstantValue':src}
                  if isinstance(src,float) else {'$Type':cls+'PresetModel+SourceTexture','Texture':src}
                  for src in sources]
        sdk.write(p,{'$Bundles':bundles,'$Type':cls+'Model','$Value':{
            'PresetReference':'{G}'+preset,'Rotation':'None','Flip':'None',
            'PresetModel':{'TextureSourceModels':channels}}})
        return sdk.metadata(p)
    cm=composite('cm','b8c12ad6-a10b-4fdb-bbc0-8f2d655380f0',[albedo]*3+[0.,None])
    nm=composite('nr','91156de7-286c-4574-8b47-7ef12981f5a6',[nr]*3+[.93])
    p=path/'Soil.def'
    sdk.write(p,{'$Bundles':bundles,'$Type':'VRage:Keen.VRage.Core.Render.Materials.Templates.PBRMaterialDefinitionObjectBuilder',
        '$Value':{'Guid':sdk.materials[name],'DefaultState':'28b46a4e-18ee-459f-a3b1-f268e7a20801','PinTextures':False,
        'ColorMetalTexture':cm,'NormalRoughnessTexture':nm,
        'ExtensionsTexture':'{G}81dac2ce-42b6-4ec1-826b-eee0e22ff825','EmissivityMultiplier':0}})
    sdk.metadata(p)

def shade(mat,mesh):
    uv=mesh.uv_layers.new()
    for loop in mesh.loops:
        x,y,z=mesh.vertices[loop.vertex_index].co
        uv.data[loop.index].uv=(.125-x,-.125-y)
    nodes=mat.node_tree.nodes
    link=mat.node_tree.links.new
    bsdf=nodes.get('Principled BSDF')
    def tex(kind):
        n=nodes.new('ShaderNodeTexImage')
        n.image=bpy.data.images.load(str(path/('Soil_'+kind+'.png')))
        if kind=='normal':n.image.colorspace_settings.name='Non-Color'
        n.image.pack()
        n.image.filepath='//../Mod/HaxHarvest/Assets/GardenBed/Geometry/Soil_'+kind+'.png'
        return n.outputs[0]
    link(tex('albedo'),bsdf.inputs['Base Color'])
    normal=nodes.new('ShaderNodeNormalMap')
    link(tex('normal'),normal.inputs[1])
    link(normal.outputs[0],bsdf.inputs['Normal'])
