"""Genetic analysis benches. Distances are millimetres in the shared block frame.
The glass sample chambers and optics are static components of the SDK mesh.
"""
from math import pi,sin,cos
import compact

specs={'GeneticsLab':(1500,1500,2000,0),'CompactGeneticsLab':(500,500,1500,0)}

def bind(blocks):
    global b,near,far,mini,white,grey,dark,seal,trim,gold,glow,glass
    global plate,drum,profile,ring,circle,stripe,label,screw,fins,hazard
    b=blocks
    near=b.lod==0
    far=b.lod==2
    mini=b.key=='CompactGeneticsLab'
    white,grey,dark,seal,trim,gold,glow,glass=b.white,b.grey,b.dark,b.seal,b.trim,b.gold,b.glow,b.glass
    plate,drum,profile,ring,circle,stripe,label,screw=b.plate,b.drum,b.profile,b.ring,b.circle,b.stripe,b.label,b.screw
    compact.bind(b)
    fins,hazard=compact.fins,compact.warning

def helix(x,z,w,h,d):
    """Double helix printed into the front readout. Stagger the emissive tracks
    and the interleaved gold base pairs so the lines stay separate at crossings.
    """
    if not near:return
    def line(m,x0,z0,x1,z1,width,offset):
        length=((x1-x0)**2+(z1-z0)**2)**.5
        dx,dz=(z1-z0)*.5*width/length,(x0-x1)*.5*width/length
        points=[(x0+dx,z0+dz),(x1+dx,z1+dz),(x1-dx,z1-dz),(x0-dx,z0-dz)]
        b.part('Base pair',m,[b.pos(u,v,offset) for u,v in points],[(0,1,2,3)])
    for j in range(32):
        u=x-w/2+j*w/32
        y=cos(j*pi/8)*h/2
        y1=cos((j+1)*pi/8)*h/2
        if j%2 and abs(y)>h*.18:line(gold,u,z-y,u,z+y,w*.016,d)
        for s in (-1,1):line(glow if s==1 else trim,u,z+s*y,u+w/32,z+s*y1,w*.023,d+1+s*.5)

def terminal():
    # Align the eight pads with the full-size equipment readout. This fascia
    # sits a further .25 m forward to accommodate the two extra depth cells.
    b.side='F'
    plate(white,0,247,481,429,684,732,39,9)
    plate(dark,0,252,442,235,718,743,21,5)
    if far:return
    plate(seal,-54,252,294,187,738,747,14,2)
    plate(dark,0,407,383,69,727,738,14,4)
    label('GENETICS',0,408,739,6.3,white)
    if not near:return
    helix(-56,262,241,83,748)
    for i in range(9):stripe(grey,-155+i*25,192,16,9,748)
    for j in range(3):plate(white if j else gold,149,309-59*j,73,47,739,748,8,3)
    stripe(dark,0,94,284,33,737)
    for i in range(8):stripe(gold if not i else trim,(i-3.5)*30,94,17,16,738,4)
    for a in (-1,1):screw(a*184,94,732)

def lower():
    b.side='T'
    plate(dark,0,0,1406,1406,47,459,49,6)
    plate(trim,0,0,1469,1469,438,515,57,11)
    if not far:
        for s in (-1,1):
            for t in (-1,1):
                x,y=s*664,t*664
                plate(grey,x,y,158,158,0,507,22)
                if near:plate(gold,x,y,161,161,101,136,25)
    for f,d,z in [('L',750,250),('R',750,250),('B',750,250),('D',0,0)]:
        b.side=f
        if far:
            plate(gold,0,z,419,419,d-53,d-6)
            plate(dark,0,z,344,344,d-12,d-2)
        else:
            b.port(z,d)
            if f=='D':
                for s in (-1,1):plate(grey,428*s,0,311,1113,-72,-7,24)
                continue
            for s in (-1,1):
                x=s*414
                plate(white,x,251,325,393,686,731,27)
                if near:
                    fins(x,281,238,142,732,7)
                    hazard(x,121,732,52)
    terminal()
    if not far:
        b.side='F'
        for s in (-1,1):
            x=s*414
            plate(grey,x,239,313,412,658,719,23)
            for j in range(2):
                z=145+j*186
                plate(white,x,z,301,173,717,739,17,5)
                if near:
                    plate(seal,x,z,235,83,734,744,9)
                    plate(trim,x,z+7,168,28,738,749,0,3)

def vessel(x,y,z,r,h,sample=0,open_frame=False):
    """Quartz tube with a seed tray, gold lock collar and illuminated carrier."""
    b.side='T'
    if far:
        plate(grey,x,y,2*r,2*r,z,z+h)
        return
    n=(14 if mini else 12) if near else 7
    drum(glass if not open_frame else dark,x,y,r*.83,z+h*.08,z+h*.91,n)
    for t in (z,z+.86*h):
        drum(trim,x,y,r,t,t+h*.14,n,4 if near and mini else 0)
        if near:drum(gold,x,y,r*1.02,t+.038*h,t+.077*h,n)
    if not near:return
    if open_frame:return
    # White light guides and an amber split cotyledon held between two caps.
    for a in (-1,1):
        drum(glow,x+a*r*.70,y+r*.28,r*.072,z+h*.12,z+h*.90,5)
    drum(grey,x,y,r*.38,z+h*.12,z+h*(.25+sample*.018),10)
    drum(trim,x,y,r*.09,z+h*.21,z+h*.54,5)
    b.side='F' if sample<2 else 'R'
    u,d=(x,-y) if sample<2 else (y,x)
    for s in (-1,1):
        base=z+h*(.41+s*.064+sample*.017)
        leaf=[(0,0),(.32,.021),(.53,.095),(.52,.198),(.18,.117),(.02,.056)]
        points=[(u+a*s*r,base+c*h) for a,c in leaf]
        if s<0:points.reverse()
        profile(gold,0,0,[(d-r*.17,points),(d+r*.17,points)],name='Specimen')
    if sample<2:
        drum(dark,u,z+.92*h,r*.33,d+r*.80,d+r*1.08,10)
        if not mini:label('0'+str(sample+1),u,z+.92*h,d+r*1.09,4,gold)

def optics(x,y,z,scale,open_frame=False):
    """Motorised microscope rail, moving stage, objective turret and sample slide."""
    b.side='T'
    def slab(m,u,v,w,h,start,end,c=8):
        plate(m,x+u*scale,y+v*scale,w*scale,h*scale,z+start*scale,z+end*scale,
              c*scale,4*scale if (end-start)>6 else 0)
    def boss(m,u,v,r,start,end,n=16):
        drum(m,x+u*scale,y+v*scale,r*scale,z+start*scale,z+end*scale,min(12,n) if near else 7)
    slab(grey,0,83,444,512,0,69,37)
    slab(trim,0,257,151,123,45,705,18)
    slab(white,0,86,197,424,570,712,26)
    slab(dark,0,32,391,346,162,199,19)
    if far:return
    boss(grey,0,0,114,496,589)
    boss(trim,0,0,85,414,512)
    boss(dark,0,0,59,317,430)
    if not near:return
    boss(gold,0,0,64,338,374)
    boss(glow,0,0,45,306,332)
    boss(grey,0,0,92,68,165)
    if not open_frame:
        slab(glass,0,0,264,147,198,216)
        boss(glow,0,0,45,196,221)
        for t in (-1,1):
            slab(trim,120*t,0,33,174,190,237)
            slab(gold,120*t,-34,38,45,224,245)
        b.side='F'
        plate(dark,x,z+640*scale,148*scale,81*scale,119*scale-y,141*scale-y,9*scale,3*scale)
        stripe(glow,x,z+644*scale,98*scale,14*scale,143*scale-y)
    b.side='R'
    for a in (-1,1):
        u=x+a*117*scale
        drum(dark,y+254*scale,z+382*scale,74*scale,u-58*scale,u+58*scale,10)
        drum(trim,y+254*scale,z+382*scale,44*scale,u-66*scale,u+66*scale,10)
    b.side='T'
    for u in (-166,166):
        boss(trim,u,150,23,64,180,8)
        boss(seal,u,150,26,132,156,8)
    slab(dark,0,94,137,295,703,730,12)
    if not open_frame:fins(x,y+94*scale,90*scale,233*scale,z+731*scale,6)
def bench():
    lower()
    b.side='T'
    # Rear access spine. The front and the right side have separate glazed bays.
    plate(grey,0,494,1410,437,498,1834)
    plate(white,0,0,1468,1467,493,679,41,9)
    plate(dark,0,0,1439,1439,660,741,33)
    plate(trim,0,0,1378,1390,724,749,21,3)
    plate(dark,0,0,1437,1441,1659,1931,29)
    plate(white,0,0,1488,1488,1862,1996,47,11)
    plate(grey,0,0,1353,1282,1986,1999,47,4)
    for x in (-673,673):
        plate(white,x,-665,135,133,523,1917,23,6)
        if near:plate(gold,x,-665,137,138,1520,1556,24)
    if not far:
        b.side='L'
        plate(white,0,1178,1362,1035,593,737,42,9)
        b.side='R'
        plate(white,509,1192,413,1064,652,739,31,7)
        b.side='B'
        plate(white,0,1175,1418,978,697,737,31,8)
        if near:
            for face,d in [('L',740),('B',741)]:
                b.side=face
                for s in (-1,1):
                    plate(grey,313*s,1188,564,839,d-73,d,33)
                    fins(313*s,1421,441,202,d+1,8)
                    hazard(313*s,909,d+1,52)
            b.side='R'
            fins(508,1311,268,248,740,8)
            b.side='T'
            for x in (-429,429):
                fins(x,0,358,938,2000,18)
            b.side='F'
            for x in (-673,673):
                plate(grey,x,1072,95,765,714,742,14,5)
                stripe(glow,x,1093,18,613,743)
            plate(glow,-236,1619,713,26,576,670,8,4)
    b.side='F'
    # Sequencer display and chilled input drawers.
    plate(grey,-212,1160,856,911,-320,-23,28,7)
    plate(white,0,1745,1456,208,582,713,24,7)
    plate(dark,0,1745,914,132,698,730,23,6)
    if not far:
        plate(seal,-229,1453,667,233,-66,7,24)
        helix(-229,1455,508,124,9)
        label('GENETICS',0,1745,731,12)
        if near:
            for x in (-322,322):hazard(x,1745,731,71)
            for i in range(19):stripe(grey,-478+28*i,1370,18,8,10)
            for x in (-385,0,385):
                plate(grey,x,574,337,107,710,736,19)
                plate(trim,x,576,221,33,731,747,0,4)
    optics(-230,-407,740,1.05)
    # Inside the two transparent windows, four individual illuminated sample pods.
    for i,(x,y) in enumerate(((261,-491),(510,-491),(494,-167),(494,131))):
        vessel(x,y,737,114,920,i)
    if far:return
    b.side='F'
    plate(glass,0,1196,1261,930,674,687,16)
    if near:
        plate(grey,105,1199,43,937,662,691,8,3)
        stripe(trim,105,1159,12,684,692)
    b.side='R'
    plate(glass,-152,1196,902,930,673,685,17)
    if near:
        for z in (794,1591):stripe(trim,-155,z,848,12,687)
        b.side='T'
        plate(grey,352,-51,32,660,743,1664,9,4)
        plate(glow,381,-60,24,598,774,1633,8,4)
        plate(glow,402,-314,425,20,781,1582,6,3)

def column():
    compact.base()
    b.side='T'
    plate(grey,0,0,455,458,435,910,21,6)
    plate(white,0,0,487,486,465,621,25,8)
    plate(white,0,0,488,486,861,908,21,6)
    plate(dark,0,149,440,165,901,1457,17,4)
    plate(white,0,0,483,481,1345,1495,31,7)
    b.side='F'
    plate(white,0,249,445,418,170,233,31,6)
    plate(grey,0,246,392,324,222,237,22,4)
    plate(dark,0,283,345,152,231,243,12,3)
    helix(0,285,289,78,244)
    compact.terminal(750)
    if not far:
        plate(seal,0,149,281,67,225,241,12,3)
        plate(trim,0,154,203,28,239,248,6,2)
        plate(dark,0,544,356,69,230,245,9,3)
        label('DNA / 01',0,544,246,6)
        plate(seal,0,1429,338,72,226,246,16,4)
        label('GENETICS',0,1429,247,6.5)
        if near:
            stripe(glow,0,1375,352,12,242)
            for x in (-174,174):screw(x,89,233)
        for side in ('R','L','B'):
            b.side=side
            plate(white,0,739,431,218,201,241,23,4)
            fins(0,731,332,145,242)
        plate(white,0,1127,433,423,196,246,27,4)
        if near:
            fins(0,1171,308,194,247,10)
            b.side='T'
            plate(grey,0,0,389,367,1488,1499,17,5)
            fins(0,0,307,257,1500,13)
    b.side='T'
    for a in (-1,1):
        for s in (-1,1):
            plate(grey,a*212,s*210,65,65,906,1403,9,4)
            if near:
                plate(gold,a*212,s*210,66,66,1226,1252,9,3)
                plate(trim,a*212,s*210,49,68,917,1196,9,3)
    optics(-102,-64,899,.375)
    vessel(113,-88,897,78,456)
    if far:return
    b.side='F'
    plate(glass,0,1126,382,465,221,229,14)
    if near:
        plate(grey,-89,1284,190,85,-97,-44,13,5)
        fins(-89,1283,132,49,-43,4)
        plate(glow,106,1127,105,355,-81,-59,12,4)
        plate(glow,-104,1290,171,18,85,144,5,2)
    for side in ('L','R'):
        b.side=side
        plate(glass,0,1126,390,448,222,228,12)

def complete(blocks):
    bind(blocks)
    if mini:column()
    else:bench()

def building(blocks,assembled):
    bind(blocks)
    b.side='T'
    w=409 if mini else 1307
    z=874 if mini else 710
    for v in (-w*.37,w*.37):
        plate(trim,0,v,w,48,z-33,z+19,9,4)
    if not far:
        ring(grey,0,0,[(z-27,w,w),(z+29,w,w),(z+29,w-83,w-83),(z-27,w-83,w-83)],16)
        for a in (-1,1):
            plate(trim,a*w*.33,w*.32,49,61,417,b.H-81,7,4)
    if not assembled:
        if near:
            for x in ((105,) if mini else (261,510)):
                y=-69 if mini else -491
                r=78 if mini else 118
                profile(trim,x,y,[(d,circle(radius,16)) for d,radius in
                    [(z,r),(z+44,r),(z+44,r-19),(z,r-19)]],True)
        return
    plate(dark,0,0,w-33,w-19,z-41,z+35,21,7)
    plate(grey,0,w*.21,w-67,w*.45,z+17,b.H-182,19,9)
    if mini:
        optics(-102,-64,899,.375,True)
        vessel(113,-88,897,78,456,open_frame=True)
    else:
        optics(-230,-407,740,1.05,True)
        for x in (261,510):vessel(x,-491,737,114,920,open_frame=True)
        if near:
            b.side='T'
            for y in (-164,131):
                drum(grey,494,y,95,725,1697,16)
                for t in (810,1558):drum(gold,494,y,107,t,t+21,12)
