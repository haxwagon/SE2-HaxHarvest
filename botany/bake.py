"""Validate original crop meshes and generate the shared compact C# runtime stages."""
from base64 import b64encode
from collections import Counter
from math import hypot, isfinite
from pathlib import Path
from struct import pack
from textwrap import wrap
import json
import colorsys, gzip, sys
import crops, flora

HERE=Path(__file__).resolve().parent

def validate(vertices,faces,colors,radius=.275,height=.46):
    assert colors and len(faces)==len(colors)
    assert all(c in crops.COLORS for c in colors)
    assert len(vertices)<65536 and len(faces)*3<65536
    assert all(isfinite(u) for p in vertices for u in p)
    r=max(hypot(x,y) for x,y,z in vertices)
    lo=min(p[2] for p in vertices)
    hi=max(p[2] for p in vertices)
    assert lo>=-1e-6 and hi<=height and r<=radius,(r,lo,hi)
    edges=Counter()
    unique=set()
    for i,j,k in faces:
        assert 0<=min(i,j,k) and max(i,j,k)<len(vertices)
        a,b,c=vertices[i],vertices[j],vertices[k]
        d=crops.cross(crops.sub(b,a),crops.sub(c,a))
        assert crops.dot(d,d)>1e-20,(a,b,c)
        geom=tuple(sorted((a,b,c)))
        assert geom not in unique
        unique.add(geom)
        edges.update([(i,j),(j,k),(k,i)])
    assert all(n==1 and edges[b,a]==1 for (a,b),n in edges.items())
    assert all(abs(hypot(*n)-1)<.00001 for n in crops.normals(vertices,faces))
    return dict(radius=round(r,6),height=round(hi,6),vertices=len(vertices),triangles=len(faces))

def encoded(data):
    return ' +\n        '.join('"'+s+'"' for s in wrap(b64encode(gzip.compress(data,compresslevel=7,mtime=0)).decode(),144))

def pack_mesh(mesh,original):
    vertices,faces,colors=mesh
    palette=list(crops.COLORS) if original else ['A','B']
    data=bytearray(pack('<HH',len(vertices),len(faces)))
    factor=65535 if original else 24576
    for p,n in zip(vertices,crops.normals(vertices,faces)):
        data.extend(pack('<hhH3h' if original else '<hhh3h',*(round(a*factor) for a in p),*(round(a*32767) for a in n)))
    for face,material in zip(faces,colors):
        data.extend(pack('<3HB',*face,palette.index(material)))
    return encoded(data)

def recipe(key,stage):
    palette=list(crops.COLORS)
    parts=flora.assembly(key,stage)
    data=bytearray(pack('<H',len(parts)))
    for shape,body,trim,detail,frame in parts:
        data.extend(pack('<BBB12h',flora.SHAPES.index(shape)+(128 if detail else 0),palette.index(body),palette.index(trim),
                         *(round(x*32767) for p in frame for x in p)))
    return encoded(data)

def generate():
    kinds=[*flora.ORIGINAL,*flora.NEW]
    masks={'Bed':2,'Hybrid':3,'Flow':1,'Orbit':1,'Dark':4}
    assert len(set(kinds))==len(kinds)==len(flora.MEDIA)
    palette=[]
    for name,hexcode in crops.COLORS.items():
        hsv=colorsys.rgb_to_hsv(*(int(hexcode[i:i+2],16)/255 for i in (0,2,4)))
        palette.append('('+','.join(f'{v:.5f}f' for v in hsv)+'), // '+name)
    replacements={
        'KINDS':', '.join(k.capitalize() for k in kinds),
        'COUNT':str(len(palette)), 'COLORS':'\n        '.join(palette),
        'SIZE':str(10*len(kinds)), 'SHAPES':str(2*len(flora.SHAPES)),
        'MEDIA':', '.join(str(masks[flora.MEDIA[k]]) for k in kinds),
        'ORIGINALS':',\n        '.join(pack_mesh(crops.make(key,stage,lod),True)
                      for key in flora.ORIGINAL for stage in range(5) for lod in ((1 if key=='lettuce' else 2),3)),
        'TEMPLATES':',\n        '.join(pack_mesh(flora.solid(shape,lod),False) for shape in flora.SHAPES for lod in (2,3)),
        'RECIPES':',\n        '.join(recipe(key,stage) for key in flora.NEW for stage in range(5))
    }
    source=(HERE/'PlantMesh.template').read_text('utf8')
    for key,value in replacements.items():source=source.replace('/*'+key+'*/',value)
    dest=HERE/'runtime'/'PlantMesh.cs'
    dest.parent.mkdir(exist_ok=True)
    dest.write_text(source,encoding='utf8')
    print(f'{len(kinds)} crops, {len(kinds)*10} runtime models, {dest.stat().st_size:,} bytes of C#.')

def check():
    report={}
    for key in flora.MEDIA:
        report[key]=[]
        for stage in range(5):
            levels=[]
            for lod in range(4):
                try:
                    radius,height=(.194,.40) if flora.MEDIA[key]=='Dark' else (.275,1. if flora.MEDIA[key]=='Bed' else .785)
                    stats=validate(*crops.make(key,stage,lod),radius,height)
                    if lod:assert stats['triangles']<levels[-1]['triangles']
                    levels.append(stats)
                except Exception:
                    print(f'Error in {key}, stage {stage}, LOD {lod}',flush=True)
                    raise
            report[key].append(levels)
        print('Validated',key,flush=True)
    (HERE/'report.json').write_text('{\n'+',\n'.join(f'  "{key}": {json.dumps(value,separators=(",",":"))}' for key,value in report.items())+'\n}\n',encoding='utf8')

if __name__=='__main__':
    if '--validate-only' not in sys.argv:generate()
    if '--pack-only' not in sys.argv:check()
