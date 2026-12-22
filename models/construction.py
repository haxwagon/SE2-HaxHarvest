"""Construction phases for HaxHarvest machines, in millimetres."""
from pathlib import Path
import sys
from math import pi,cos,sin
import bpy
from mathutils import Vector
sys.path.insert(0,str(Path(__file__).resolve().parent))
import sdk,blocks as b,equipment,compact,lab
from blocks import plate,ring,profile,drum,circle,stripe,screw,label,outline

def brace(x0,z0,x1,z1,w,d):
    """A flat steel strap welded across the open side of the frame."""
    a,basis=Vector((x0,z0)),Vector((x1,z1))
    v=(basis-a).normalized()
    normal=Vector((-v.y,v.x))*w*.5
    pts=[tuple(p) for p in [a-normal,basis-normal,basis+normal,a+normal]]
    profile(steel,0,0,[(d-24,pts),(d,pts)],name='Strut')

def hoop(z,w,d,t,h,m):
    ring(m,0,0,[(z,w,d),(z+h,w,d),(z+h,w-2*t,d-2*t),(z,w-2*t,d-2*t)],
         18 if detail else 0)

def flange(x,y,r,t,z,h,m):
    n=(14 if cells==4 or ice else 20) if detail else 10
    profile(m,x,y,[(a,circle(radius,n)) for a,radius in
        [(z,r),(z+h,r),(z+h,r-t),(z,r-t)]],True,'Flange')

def structure():
    # Sill, waist and crown remain in the same positions through both phases.
    b.side='T'
    if b.lod==2:
        plate(grey,0,0,W-40,D-40,4,92)
        plate(steel,0,0,W-76,D-76,402,455)
        if not bed:plate(grey,0,0,W-68,D-68,H-109,H-11)
    else:
        hoop(19,W-66,D-66,73,69,grey)
        hoop(394,W-57,D-57,72,59,grey)
        if not bed:hoop(H-105,W-86,D-86,70,80,grey)
        for sign in (-1,1):
            plate(steel,sign*202,0,67,D-168,37,103,7 if detail else 0,4)
            if detail:
                plate(dark,sign*202,0,33,D-201,96,108,3)
                plate(grey,0,sign*207,W-187,66,24,66,7,3)
    for a in (-1,1):
        for c in (-1,1):
            x,y=a*(W/2-72),c*(D/2-72)
            plate(steel,x,y,77,77,13,H-18,8 if detail else 0,4)
            if b.lod==2:continue
            plate(dark,x,y,137,137,0,105,20 if detail else 0,6)
            plate(grey,x,y,113,113,H-110,H-5,17 if detail else 0,6)
            if detail:
                plate(gold,x,y,122,122,107,135,20,3)
                plate(dark,x,y,89,89,H-16,H-3,9,3)
                screw(x,y,H-3)
                if not bed:
                    plate(grey,x,y,109,109,382,478,16,6)
                    plate(gold,x,y,104,104,H-152,H-127,18,3)
                    plate(dark,x+a*35,y,14,39,459,H-139,4,2)
    if b.lod==2:return
    for face,width,edge in [('F',W,D/2),('B',W,D/2),('R',D,W/2),('L',D,W/2)]:
        b.side=face
        if detail:
            for a in (-1,1):
                x=a*(width/2-72)
                for z in [61,H-54]:
                    plate(grey,x,z,91,73,edge-41,edge-1,12,4)
                    for j in (-1,1):drum(dark,x+j*25,z,10,edge-4,edge-.4,6)
                if width>1100 or not assembled:
                    brace(a*(width/2-103),100,a*min(269,width/2-202),412,49,edge-54)
                if not bed and not ice:
                    brace(a*(width/2-69),H-288,a*(width/2-246),H-67,46,edge-60)
        if face in ['F','B']:
            for a in (-1,1):
                plate(grey,a*204,251,43,362,edge-101,edge-42,7 if detail else 0)
    b.side='F'
    plate(dark,0,246,456,238,D/2-106,D/2-41,22 if detail else 0,6)
    if detail:
        plate(grey,0,246,428,205,D/2-51,D/2-34,18,4)
        plate(dark,0,246,391,141,D/2-41,D/2-27,11,4)
        for a in (-1,1):
            for j in range(3):stripe(gold,a*(117+26*j),246,17,96,D/2-25,10)
        label('02' if assembled else '01',0,246,D/2-24,12,b.white)

def plumbing():
    # Exposed common intake, side couplings and the unpowered port shutters.
    b.side='T'
    plate(dark,0,0,364,348,39,422,38 if detail else 0,7)
    b.side='R'
    rear=kitchen or b.key in equipment.specs
    drum(grey,250 if rear else 0,247,141,-W/2+86,W/2-86,16 if detail else 6)
    faces=['L','R','D']
    if ice:faces+=['T','B']
    if rear or b.key in compact.machines or b.key=='CompactGalley' or b.key in lab.specs:faces+=['B']
    for f in faces:
        b.side=f
        edge,z={'D':(0,0),'T':(H,0),'B':(D/2,250)}.get(f,(W/2,250))
        start=set(b.scene.objects)
        shift=rear and f!='B'
        x=-250 if b.key=='CompactGalley' and f in ('D','B') else 0
        if b.lod==2:
            p=250 if shift else 0
            plate(gold,p if f=='R' else -p if f=='L' else x,z-p if f=='D' else z,402,402,edge-115,edge-9)
            continue
        plate(dark,0,z,418,418,edge-130,edge-32,37 if detail else 0,9)
        ring(gold,0,z,[(edge-69,422,422),(edge-8,422,422),(edge-8,377,377),
                        (edge-69,377,377)],32 if detail else 0)
        if detail:
            plate(grey,0,z,357,357,edge-63,edge-29,32,6)
            for sign in [-1,1]:
                plate(dark,0,z+sign*79,292,145,edge-34,edge-22,23,4)
                plate(steel,0,z+sign*41,245,35,edge-27,edge-14,7,3)
                for j in [-1,1]:
                    drum(steel,j*113,z+sign*113,14,edge-26,edge-16,8)
            if f in ('L','R'):
                drum(steel,0,z,172,edge-179,edge-125,16,5)
                drum(gold,0,z,161,edge-212,edge-184,16)
        if x:
            for ob in set(b.scene.objects)-start:
                for v in ob.data.vertices:v.co.x+=.250
                ob.data.update()
        if shift:
            for ob in set(b.scene.objects)-start:
                for v in ob.data.vertices:v.co.y+=.25
                ob.data.update()
    if not detail or W==500:return
    b.side='R'
    for sign in (-1,1):
        for j in range(2):
            y=sign*(D/2-176)
            z=155+j*91
            drum(steel if j else dark,y,z,32,-W/2+131,W/2-131,10)
            for a in (-1,1):
                p=a*(W/2-210)
                drum(gold,y,z,39,p-13,p+13,10)
        b.side='T'
        for a in (-1,1):
            x=a*(W/2-154)
            plate(grey,x,y,83,99,63,425,14,3)
            if W>1200:
                plate(dark,a*509,y,70,106,68,414,10,5)
        b.side='R'

def farm():
    b.side='T'
    pitch=425 if W==500 else (W-230)/cells
    if b.lod==2:
        if assembled:plate(dark,0,0,W-157,D-180,172,480)
        return
    for s in (-1,1):
        plate(grey,0,s*162,W-136,46,401,458,7 if detail else 0)
        if not bed:plate(steel,0,s*179,W-171,65,H-87,H-41,9 if detail else 0)
    for i in range(cells):
        x=(i-(cells-1)/2)*pitch
        if not assembled:
            if detail or cells==1:flange(x,0,213,37,432,47,steel)
            if detail:
                for s in (-1,1):
                    plate(grey,x+s*182,0,53,D-170,392,438,8,4)
                    if not bed:plate(grey,x+s*168,0,58,D-196,H-93,H-33,7,3)
            continue
        if bed:
            plate(dark,x,0,pitch-25,D-56,332,422,23 if detail else 0,9)
            plate(grey,x,0,pitch-71,D-80,414,433,14 if detail else 0,5)
            if not detail:continue
            for j in range(-2,3):
                for s in (-1,1):stripe(dark,x+s*89,j*83,118,41,434,9)
            for s in (-1,1):
                xx=x+s*207
                b.side='B'
                drum(steel,-xx,454,21,-D/2+63,D/2-63,10)
                b.side='T'
                for j in (-1,0,1):
                    plate(gold,xx,j*186,61,47,428,482,7,3)
                    drum(dark,xx,j*186,15,476,487,8)
        else:
            drum(dark,x,0,225,281,461,14 if detail else 8)
            drum(steel,x,0,212,442,506,14 if detail else 8,5 if detail else 0)
            plate(grey,x,0,pitch-45,D-213,H-122,H-38,28 if detail else 0,7)
            if not detail:continue
            flange(x,0,211,30,498,50,grey)
            flange(x,0,172,20,504,23,gold)
            drum(dark,x,0,113,492,521,16)
            for j in [-1,0,1]:stripe(grey,x,j*46,124,23,522)
            for s in (-1,1):
                plate(steel,x+s*133,0,48,D-289,H-137,H-114,9,3)
                plate(dark,x,s*164,pitch-127,72,H-47,H-31,11,3)
                for j in range(-3,4):
                    stripe(steel,x+j*49,s*164,19,53,H-30,6)
            for j in range(1 if cells==4 else 2):
                xx=x if cells==4 else x-106+j*212
                y=D/2-78
                drum(steel,xx,y,24,245,H-105,10)
                for z in (453,H-180):
                    drum(gold,xx,y,32,z-18,z+18,10)
                plate(grey,xx,y,69,151,202,457,9,4)

def processor():
    b.side='T'
    if b.lod==2:
        if assembled:plate(grey,0,0,707,707,275,1381)
        return
    if not assembled:
        flange(0,0,412,66,432,71,steel)
        flange(0,0,393,65,1386,62,grey)
        if detail:
            for i in range(8):
                a=pi*i/4+pi/8
                drum(dark,382*cos(a),382*sin(a),16,465,494,8)
        return
    drum(dark,0,0,348,378,1366,28 if detail else 12)
    drum(grey,0,0,300,1320,1403,20 if detail else 12)
    for z in (452,1236):drum(steel,0,0,385,z,z+75,24 if detail else 10,6 if detail else 0)
    if not detail:return
    flange(0,0,277,43,1395,41,steel)
    for i in range(12):
        a=pi*i/6+pi/12
        x,y=374*cos(a),374*sin(a)
        drum(steel,x,y,23,472,1277,10)
        for z in (544,1190):drum(gold,x,y,31,z,z+35,10)
    for j in range(8):flange(0,0,394,67,607+j*71,24,grey)

def galley():
    b.side='T'
    if b.lod==2:
        plate(grey,0,12,2320,609,805,913)
        plate(steel,0,33,2343,582,1890,2010)
        if assembled:plate(dark,821,0,639,522,930,1967)
        return
    for z in (833,1863):
        hoop(z,W-119,D-104,64,78,grey)
        for x in (-922,-176,544):
            plate(steel,x,0,67,D-163,z-4,z+68,8 if detail else 0)
    for y in (-397,397):
        plate(steel,511,y,61,62,415,H-52,9 if detail else 0)
    for x in (-822,-279,259,797):
        plate(grey,x,374,83,59,461,H-45,9 if detail else 0)
    if not assembled:
        # Front-to-back cooker mounts bridge the open frame until the hob seats.
        for x in (-753,-482):
            plate(steel,x,0,49,D-158,862,907,6 if detail else 0,2)
        if detail:
            b.side='B'
            for sign in (-1,1):
                brace(sign*1093,865,sign*157,1903,63,438)
        return
    plate(dark,-269,384,1542,81,455,2311,16,7)
    plate(grey,838,0,614,783,898,2035,21,5)
    plate(steel,-411,0,1150,756,812,915,19,5)
    for x in (-753,-220):
        drum(dark,x,-146,182,914,944,16 if detail else 8)
        if detail:
            for r in (151,112,74):flange(x,-146,r,16,939,15,steel)
    if not detail:return
    for i in range(7):
        x=-931+i*201
        drum(steel,x,292,24,472,1898,10)
        for z in (954,1759):drum(gold,x,292,31,z,z+33,10)
    b.side='F'
    plate(dark,842,1459,502,623,378,422,25,7)
    for i in range(5):
        plate(steel,842,1248+i*97,438,23,414,440,6,2)
    for x in (-796,-243,302,840):
        plate(grey,x,2170,453,379,109,254,21,3)
        plate(dark,x,2170,364,256,240,273,14,4)
        for i in range(5):stripe(steel,x,2090+39*i,291,14,275,3)

def configure(key,lod):
    global W,D,H,cells,bed,ice,detail,grey,steel,dark,gold,kitchen
    W,D,H,cells=b.specs[key]
    b.W,b.D,b.H,b.cells=W,D,H,cells
    b.key=key
    b.pivot=[.125,0 if H%500 else .125,0 if D%500 else .125]
    bed=b.gardenbed=key in ('GardenBed','CompactGardenBed')
    ice=b.ice=key.startswith('IceProcessor')
    kitchen=key=='Kitchen'
    b.lod=lod
    detail=lod==0
    b.setup()
    grey,steel,dark,gold=b.grey,b.trim,b.dark,b.gold

def model(key,stage,lod):
    global assembled,W,D
    configure(key,lod)
    assembled=stage=='Assembly'
    if lod>=3:
        b.side='T'
        m=grey if assembled else dark
        c=110 if lod==3 and (key in ('IceProcessorLarge','GeneticsLab') or (kitchen and assembled)) else 0
        profile(m,0,0,[(0,outline(W,D,c)),(H,outline(W,D,c))])
    else:
        if W==500:
            W=D=1000
            structure()
            W=D=500
            for ob in b.scene.objects:
                for pt in ob.data.vertices:
                    pt.co.x*=.5
                    pt.co.y*=.5
                ob.data.update()
        else:structure()
        if assembled:plumbing()
        if key in lab.specs:
            lab.building(b,assembled)
        elif key in compact.specs:
            compact.building(b,assembled)
        elif key in equipment.specs:
            equipment.building(b,assembled)
        elif ice:
            start=set(b.scene.objects)
            processor()
            for ob in set(b.scene.objects)-start:
                for pt in ob.data.vertices:
                    pt.co.x*=W/1000
                    pt.co.y*=D/1000
                    pt.co.z=.5+(pt.co.z-.5)*(H-500)/1000
                ob.data.update()
        elif kitchen:galley()
        else:farm()
    return b.export_mesh(construction=True)

def generate(key):
    folder=sdk.assets/key/'Geometry'
    for stage in ('Foundation','Assembly'):
        # SDK surface threshold is based on the actual frame's bounds.
        distant=key in ('IceProcessorLarge','GeneticsLab') or (key=='Kitchen' and stage=='Assembly')
        budgets=[10000,1999,399,32]+([12] if distant else [])
        print(key,stage,flush=True)
        variants=[model(key,stage,i) for i in range(len(budgets))]
        counts=[len(v[1]) for v in variants]
        if '--dry-run' in b.args:continue
        assert all(n<=budget for n,budget in zip(counts,budgets)),(key,stage,counts)
        assert all(x>y for x,y in zip(counts,counts[1:])),(key,stage,counts)
        sdk.build(folder,key+'_'+stage,variants,None,shared_collider=folder/(key+'_collision.gltf'))

if __name__=='__main__':
    for key in [arg for arg in b.args if not arg.startswith('-')] or list(b.specs):generate(key)
