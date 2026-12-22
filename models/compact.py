"""Small HaxHarvest machines, using 500 mm conveyor mounting faces.
The terminal and port face frames are in millimetres relative to the floor.
"""
from math import cos, sin, pi

machines={'CompactIngredientMill':'MILL','CompactFermenter':'FERMENT',
          'CompactVacuumDryer':'DRYER','CompactNutrientRecycler':'RECYCLE',
          'CompactColdLocker':'COLD','CompactMealDispenser':'PICKUP'}
specs={k:(500,500,1000,0) for k in machines}
specs.update({'CompactGalley':(1000,500,1500,0),'CulturePod':(500,500,1500,1),
              'CompactGardenBed':(500,500,500,1)})
titles={**machines,'CompactGalley':'GALLEY','CulturePod':'CULTURE','CompactGardenBed':'GARDEN',
        'CompactGeneticsLab':'GENETICS'}

def bind(blocks):
    global b,key,W,H,near,far,white,grey,dark,seal,trim,gold,glow,glass
    global plate,ring,drum,circle,profile,stripe,screw,label
    b=blocks
    key,W,H=b.key,b.W,b.H
    near=b.lod==0
    far=b.lod==2
    white,grey,dark,seal,trim,gold,glow,glass=b.white,b.grey,b.dark,b.seal,b.trim,b.gold,b.glow,b.glass
    plate,ring,drum,circle,profile,stripe,screw,label=b.plate,b.ring,b.drum,b.circle,b.profile,b.stripe,b.screw,b.label

def fins(x,z,w,h,d,n=7):
    if near:
        for i in range(n):
            y=z+h*((i+.5)/n-.5)
            stripe(seal,x,y,w,.58*h/n,d,5)
            stripe(trim,x,y-h*.35/n,w-8,1.5,d,1)

def warning(x,z,d,h=32):
    if near:
        for i in (-1,0,1):stripe(gold,x+i*19,z,12,h,d,h*.21)

def terminal(z):
    b.side='F'
    plate(grey,0,z,454,212,177,233,23,7)
    plate(dark,0,z,417,181,225,239,17,4)
    if far:return
    plate(seal,-51,z,279,130,230,243,10,4)
    if not near:return
    label(titles[key],-51,z+24,244,4.5,glow)
    for i in range(7):stripe(trim,-147+i*32,z-26,21,20,244,4)
    for a in (-1,1):
        plate(white if a<0 else gold,145,z+a*33,71,48,232,249,6,3)
        stripe(dark,145,z+a*33,34,7,250)
        for s in (-1,1):screw(a*198,z+64*s,239)
    stripe(dark,0,z-92,283,12,234)

def base():
    b.side='T'
    # Four identical conveyor faces share a sealed chassis. All shutter panels
    # remain clear of the appliance fascia and fully behind the yellow collar.
    if key=='CompactMealDispenser':
        plate(dark,0,70,W-87,275,47,442,26,5)
    else:
        plate(dark,0,0,W-87,415,47,442 if key!='CompactGardenBed' else 431,26,5)
    if W==1000:
        plate(grey,-238,0,476,419,0,458,24,7)
    for face,x,z,edge in [('L',0,250,W/2),('R',0,250,W/2),('D',250 if W==1000 else 0,0,0),
                            ('B',-250 if W==1000 else 0,250,250)]:
        if face=='B' and key in ('CulturePod','CompactGardenBed'):
            b.side='B'
            plate(white,0,236,451,426,178,235,39,6)
            if not far:
                plate(grey,0,253,360,254,223,241,29,5)
                fins(0,251,287,183,242,9)
                warning(0,77,236)
            continue
        b.side=face
        if far:
            plate(gold,x,z,420,420,edge-58,edge-4)
            plate(dark,x,z,342,342,edge-10,edge-2)
        else:b.port(z,edge,x)
    b.side='F'
    if key in ('CulturePod','CompactGardenBed'):
        plate(white,0,231,445,418,177,220,36,8)
        terminal(250)
        if near:
            fins(0,95,294,63,221,4)
            warning(0,398,221)

def control_case():
    b.side='T'
    plate(trim,0,0,467,466,431,492,31,5)
    plate(dark,0,0,449,449,482,848,32,7)
    plate(white,0,0,484,484,489,539,32,7)
    plate(grey,0,0,471,470,818,861,37,7)
    if far:
        if key!='CompactIngredientMill':plate(white,0,0,473,476,850,994)
        terminal(750)
        return
    # Each upper service hatch opens onto the feed or cooling manifold.
    for face in ('B','L','R'):
        b.side=face
        plate(white,0,689,449,295,185,238,24,7)
        if near:
            plate(grey,0,715,350,145,225,242,16,5)
            fins(0,712,294,103,243,6)
            warning(117,599,239)
            stripe(grey,-78,599,217,12,239)
            for a in (-1,1):drum(dark,a*193,572,8,232,241,8)
            for a in (-1,1):
                plate(trim,194*a,700,26,191,233,243,7,3)
                stripe(grey,194*a,699,10,135,244)
    if key!='CompactIngredientMill':
        b.side='T'
        plate(white,0,0,488,491,849,992,38,8)
        plate(dark,0,10,385,361,977,995,27,5)
        if near:
            plate(grey,0,10,363,331,990,999,21,3)
            fins(0,7,294,260,1000,12)
            for a in (-1,1):
                for c in (-1,1):screw(a*203,c*188,992)
        b.side='F'
        plate(grey,0,917,359,85,233,248,11,4)
        if near:
            label(titles[key],0,917,249,5.4)
            if key!='CompactColdLocker':
                for a in (-1,1):warning(a*132,916,249)
    b.side='F'
    plate(white,0,583,456,112,184,236,20,6)
    if near:
        plate(dark,0,584,319,59,229,241,8,3)
        stripe(glow,0,582,223,9,242)
        for a in (-1,1):screw(a*191,583,236)
    terminal(750)

def face_frame():
    b.side='F'
    plate(white,0,246,466,435,173,228,36,8)
    if not far:plate(seal,0,244,414,395,221,233,27,4)

def mill(installed=True):
    b.side='T'
    if far:
        plate(grey,0,0,390,389,830,998)
        return
    n=28 if near else 12
    # Open conical hopper, six anti-bridging vanes and two feed rolls.
    profile(trim,0,0,[(831,circle(116,n)),(893,circle(130,n)),(963,circle(224,n)),
                       (990,circle(224,n)),(998,circle(213,n)),(998,circle(200,n)),
                       (974,circle(196,n)),(892,circle(97,n)),(831,circle(97,n))],True,'Feed funnel')
    if near:
        profile(gold,0,0,[(951,circle(225,n)),(974,circle(225,n)),
                          (974,circle(219,n)),(951,circle(218,n))],True)
    drum(dark,0,0,102,824,877,n)
    plate(grey,0,0,22,418,882,999,5,3)
    if near:
        for a in (-1,1):
            drum(grey,48*a,0,39,852,895,12)
            drum(trim,48*a,0,27,892,909,10,3)
            for i in (-1,0,1):plate(seal,48*a,i*12,42,6,908,912,1)
        for j in range(6):
            ang=j*pi/3
            drum(dark,206*cos(ang),206*sin(ang),5,996,1000,6)
    if not installed:return
    face_frame()
    plate(grey,0,163,377,207,211,238,22,6)
    plate(trim,0,187,295,49,231,248,9,4)
    plate(dark,0,350,343,111,217,239,21,4)
    if near:
        label('FLOUR',0,118,239,5,white)
        plate(seal,0,339,272,47,234,244,8,3)
        for i in range(12):stripe(gold,(i-5.5)*20,341,12,26,245,6)

def fermenter(installed=True):
    b.side='T'
    if far:
        plate(grey,0,0,391,384,428,963)
        return
    n=24 if near else 10
    # Single cylindrical culture vessel, pressure cap, fill scale and tap.
    drum(glass if installed else dark,0,0,178,401,888,n)
    drum(grey,0,0,82,381,923,12)
    for z in (437,785):
        drum(trim,0,0,190,z,z+57,n)
        if near:drum(gold,0,0,196,z+12,z+32,n)
    if not installed:return
    b.side='F'
    plate(dark,0,245,444,436,190,219,31,5)
    plate(glass,0,282,374,308,220,225,17)
    if near:
        for a in (-1,1):
            plate(grey,a*197,244,54,404,207,239,9,4)
            stripe(gold,a*197,223,16,178,240)
        # Reflective inner jar with a recessed readout lens.
        for j in range(9):
            stripe(grey,0,166+28*j,273,9,219.6)
            stripe(white,-91,166+28*j,58 if j%2==0 else 26,8,226)
        plate(grey,30,272,93,247,206,222,13,3)
        stripe(seal,30,272,73,216,223)
        stripe(gold,30,298,25,138,224)
        for j in range(7):stripe(trim,10,197+25*j,18,6,224)
        plate(trim,0,430,389,41,218,244,11,4)
        plate(white,0,95,370,98,212,235,11,5)
        drum(grey,0,96,39,220,242,16)
        drum(trim,0,96,25,240,246,12)
        plate(gold,43,96,123,30,242,249,6,2)

def dryer(installed=True):
    b.side='T'
    for j in range(3):
        z=512+j*138
        plate(grey,0,0,389,390,z,z+76,22,4)
        if near and not installed:
            plate(trim,0,0,357,356,z+73,z+93,17,4)
            fins(0,0,303,275,z+94,11)
    if not installed:return
    face_frame()
    if far:return
    for j in range(3):
        z=126+j*99
        plate(grey,0,z,385,86,216,238,12,4)
        plate(trim,0,z,249,27,232,246,6,2)
        if near:
            stripe(gold,154,z,29,19,239)
            label(str(j+1),-153,z,239,4)
    if near:
        plate(gold,0,402,346,42,218,243,7,2)
        for j in range(14):stripe(dark,(j-6.5)*22,402,11,32,244,7)

def recycler(installed=True):
    b.side='F'
    if far:
        plate(grey,0,274,381,348,-178,243)
        return
    n=28 if near else 12
    z=247 if installed else 682
    drum(grey,0,z,207,-137,214,n)
    drum(dark,0,z,194,182,227,n)
    profile(trim,0,z,[(199,circle(188,n)),(235,circle(188,n)),
                      (241,circle(180,n)),(241,circle(154,n)),
                      (227,circle(141,n)),(199,circle(141,n))],True)
    drum(grey,0,z,132,218,232,n)
    if not near:return
    for i in range(10):
        a=i*2*pi/10
        drum(seal,166*cos(a),z+166*sin(a),7,237,244,8)
    for i in range(3):
        u,v=cos(i*2*pi/3),sin(i*2*pi/3)
        arrow=[(-45,56),(29,56),(29,43),(77,66),(29,93),(29,80),(-32,80)]
        profile(gold,0,z,[(d,[(u*x-v*y,v*x+u*y) for x,y in arrow]) for d in (229,239)])
    drum(seal,0,z,46,222,242,18)
    plate(trim,0,z,21,103,238,249,5,2)

def chiller(installed=True):
    b.side='F'
    for j in range(3):
        z=109+137*j if installed else 536+137*j
        plate(white if installed else grey,0,z,436,126,-153,230,15,6)
        if far:continue
        plate(dark,0,z+2,347,71,215,239,12,4)
        plate(trim,0,z+9,238,33,232,249,6,3)
        if near:
            label(str(j+1),-149,z+3,240,5)
            stripe(glow,148,z+1,16,33,240)
    if not installed or not near:return
    # Crystal badge on the insulated upper cabinet.
    b.side='F'
    for a in (-1,1):
        x=133*a
        plate(grey,x,917,77,62,243,249,9,3)
        for j in range(3):
            u,v=cos(j*pi/3),sin(j*pi/3)
            verts=[b.pos(x+u*dx-v*dy,917+v*dx+u*dy,249.7)
                   for dx,dy in [(-24,-3),(24,-3),(24,3),(-24,3)]]
            b.part('Frost',glow,verts,[(0,1,2,3)])

def pickup(installed=True):
    b.side='F'
    z=236 if installed else 666
    plate(grey,0,z,430,409,-181,94,23,4)
    plate(dark,0,z,384,350,81,126,13,4)
    for a in (-1,1):
        plate(white,a*200,z,40,407,88,239,12,4)
        plate(white,0,z+a*186,439,53,79,242,14,4)
    if far:return
    plate(trim,0,z-119,364,83,114,239,12,3)
    plate(glass if installed else dark,0,z+32,363,218,211,217,15)
    if not near:return
    fins(0,z+29,298,211,127,10)
    plate(dark,0,z-117,246,53,227,244,9,2)
    label('MEAL',0,z-117,245,4.8)
    plate(gold,0,z-53,278,33,211,236,7,4)
    stripe(glow,0,z+169,308,9,243)

jobs=dict(zip(machines,(mill,fermenter,dryer,recycler,chiller,pickup)))

def galley():
    b.side='T'
    plate(grey,0,0,934,432,414,527,32,5)
    plate(white,0,0,991,485,495,557,25,8)
    plate(seal,-86,-59,664,308,547,571,17,4)
    # Independent compact cooktop, steel sauté pan with lid and locking grip.
    for x in (-244,58):
        if not far:drum(grey,x,-57,129,569,576,28 if near else 12)
    if far:plate(trim,-244,-57,236,236,568,782)
    else:
        drum(trim,-244,-57,116,571,717,28 if near else 10,5 if near else 0)
        drum(grey,-244,-57,121,710,737,24 if near else 10)
        drum(trim,-244,-57,113,734,756,24 if near else 10,17 if near else 0)
        drum(seal,-244,-57,31,753,791,14 if near else 8)
        if near:
            b.side='R'
            drum(trim,-57,685,16,-140,-86,10)
            plate(dark,-57,685,55,38,-99,78,8,4)
            plate(gold,-57,685,57,40,-73,-51,7,3)
            b.side='T'
            drum(dark,58,-57,115,574,582,26)
            for r in (60,103):
                profile(trim,58,-57,[(d,circle(rad,24)) for d,rad in
                    [(581,r),(584,r),(584,r-4),(581,r-4)]],True)
    # Full-depth combination oven on the left and supply drawer on the right.
    b.side='F'
    plate(white,-150,255,649,434,132,237,36,8)
    plate(dark,-150,234,573,306,225,241,28,4)
    plate(grey,330,251,278,421,154,236,26,5)
    if not far:
        plate(glass,-150,222,489,217,242,246,22)
        plate(trim,-150,384,391,28,235,249,6,3)
        plate(white,331,211,249,308,217,241,18,5)
        plate(grey,331,285,192,55,236,247,8,3)
        if near:
            for j in range(3):stripe(grey,-150,157+56*j,432,18,241.5)
            label('OVEN',-150,432,238,5,grey)
            warning(331,157,242)
            fins(330,411,212,62,237,4)
            for x in (-403,103):
                drum(grey,x,420,25,227,244,12,2)
                stripe(gold,x,426,8,19,245)
    b.side='B'
    plate(white,249,251,455,442,151,237,29,6)
    fins(250,256,295,157,238,9)
    b.side='T'
    plate(grey,0,163,959,156,503,1441,19,4)
    plate(dark,0,0,929,427,874,1447,34,5)
    plate(white,0,0,980,469,851,896,28,8)
    plate(white,0,0,982,479,1418,1498,23,6)
    for a in (-1,1):
        plate(grey,454*a,-6,73,455,532,925,14,4)
        b.side='R' if a==1 else 'L'
        plate(white,0,1146,428,508,446,487,22,7)
        if near:
            plate(grey,0,1247,338,179,481,492,16,4)
            fins(0,1241,246,123,493)
            warning(109,978,488)
        b.side='T'
    b.side='F'
    terminal(1000)
    for a in (-1,1):
        plate(white,a*225,1264,432,291,186,236,23,6)
        if not far:
            plate(dark,a*225,1210,281,67,226,242,11,3)
            plate(trim,a*225,1213,215,32,238,248,7,3)
            plate(grey,a*338,999,173,157,189,236,19,4)
        if near:
            fins(a*338,995,129,101,237)
            label('0'+str((a+3)//2),a*225,1314,237,6,grey)
    if near:
        plate(white,0,703,796,282,-120,-59,17,4)
        for j in range(4):stripe(grey,0,613+j*57,751,6,-58)
        stripe(glow,0,868,754,12,236)
        b.side='B'
        plate(white,0,991,901,870,231,246,31,5)
        fins(0,1198,719,218,247,9)
        b.side='T'
        for x in (-239,239):
            plate(grey,x,0,396,323,1470,1499,18,4)
            fins(x,0,305,234,1500,11)

def pod():
    # One full-height grow chamber, a low perforated tray and a real clear pane.
    b.side='T'
    plate(grey,0,0,446,439,411,710,22,4)
    plate(white,0,0,479,477,466,542,31,7)
    plate(dark,0,0,458,457,679,749,17,4)
    plate(grey,0,0,442,427,725,750,13,2)
    plate(dark,0,0,468,478,1178,1482,33,7)
    plate(white,0,0,490,488,1386,1498,37,6)
    for side in ('R','L','B'):
        b.side=side
        plate(white,0,936,454,838,211,239,27,8)
        if near:
            plate(grey,0,1228,378,171,226,245,17,5)
            fins(0,1230,295,113,246)
            plate(grey,0,656,360,152,226,243,17,5)
            warning(108,656,244)
            for a in (-1,1):plate(grey,a*187,925,27,367,234,244,8,4)
    b.side='F'
    plate(white,0,640,466,175,178,242,22,6)
    plate(grey,0,1317,467,269,209,243,22,7)
    if far:return
    plate(glass,0,952,433,461,219,226,17)
    for a in (-1,1):plate(trim,a*222,964,24,512,187,242,9,3)
    plate(dark,0,652,325,68,238,246,13,3)
    plate(trim,0,654,264,23,241,249,6,3)
    plate(dark,0,1413,336,52,239,248,9,2)
    label('CULTURE',0,1414,249,5)
    if near:
        fins(0,1310,335,113,244,5)
        b.side='T'
        for a in (-1,1):
            plate(glow,0,a*119,352,56,1167,1188,8,2)
            plate(grey,a*209,0,32,320,1480,1496,8,3)
            for t in (-1,1):screw(a*209,t*113,1497)
        plate(grey,0,0,316,364,1488,1499,19,4)
        fins(0,0,247,293,1500,14)
        # Frosted lower shutter track exposes the full central inspection area.
        b.side='F'
        for j in range(5):
            stripe(trim,0,1158-j*18,391,4,227)
        stripe(gold,0,1073,368,7,227)

def planter():
    import random
    b.side='T'
    ring(white,0,0,[(427,488,488),(491,488,488),(498,478,478),(498,445,445),
                    (489,434,434),(427,434,434)],21)
    if not near:
        plate(b.earth,0,0,457,457,430,473,17)
        return
    rng=random.Random(176)
    pts=[]
    faces=[]
    n=22
    for i in range(n+1):
        for j in range(n+1):
            x,y=454*(i/n-.5),454*(j/n-.5)
            if i not in (0,n):x+=rng.uniform(-6,6)
            if j not in (0,n):y+=rng.uniform(-6,6)
            z=467+cos(x*.039+sin(y*.021))*9+rng.uniform(-6,6)
            pts.append((x,y,z))
            k=len(pts)-1
            if i and j:faces.extend([(k-n-2,k-1,k),(k-n-2,k,k-n-1)])
    b.part('Substrate',b.earth,pts,faces)
    for a in (-1,1):
        for j in range(-2,3):
            plate(trim,a*213,72*j,24,40,452,487,6,3)
            stripe(seal,a*213,72*j,12,23,488)
    plate(dark,0,-227,177,39,473,499,8,4)
    label('01',0,-227,500,3.5,white)
    for a in (-1,1):warning(a*53,-227,500,17)

def build_grower(assembled):
    b.side='T'
    bed=key=='CompactGardenBed'
    top=447 if bed else 742
    for x in (-119,119):
        plate(trim,x,0,57,419,top-99,top-64,6,3)
        if not bed:plate(grey,x,149,41,56,406,1414,9,3)
    if not far:
        ring(grey,0,0,[(top-63,431,439),(top,431,439),(top,378,373),(top-63,378,373)],16)
    if not assembled:return
    plate(dark,0,0,385,395,top-84,top-19,17,3)
    if not bed:plate(grey,0,0,399,390,1177,1344,29,5)
    if not near:return
    for x in (-149,149):
        for j in (-133,0,133):
            plate(gold,x,j,49,43,top-25,top-8,8,3)
        if not bed:
            drum(trim,x,94,21,top-70,1272,12)
            for z in (799,1089):drum(gold,x,94,29,z,z+39,12)
    for j in range(-4,5):stripe(grey,0,36*j,218,21,top-18,9)

def build_galley(assembled):
    b.side='T'
    for z in (500,867):
        plate(grey,0,0,899,411,z-12,z+28,32,4)
    for x in (-279,0,279):plate(trim,x,139,57,63,447,1427,11,4)
    if not assembled:return
    plate(grey,0,7,788,313,1022,1311,24,4)
    plate(dark,0,46,617,394,899,1028,13,4)
    if far:return
    for x in (-244,58):
        drum(trim,x,-56,125,524,588,16)
        if near:drum(dark,x,-56,98,571,596,14)
    b.side='F'
    plate(dark,-122,233,524,299,-61,211,29,7)
    if near:
        plate(grey,-122,233,480,235,187,223,27,7)
        fins(-122,233,329,157,224,9)

def complete(blocks):
    bind(blocks)
    base()
    if key in machines:
        control_case()
        jobs[key]()
    elif key=='CompactGalley':galley()
    elif key=='CulturePod':pod()
    else:planter()

def building(blocks,assembled):
    bind(blocks)
    b.side='T'
    if key in machines:
        if assembled:
            jobs[key](False)
        elif key in ('CompactFermenter','CompactIngredientMill','CompactNutrientRecycler') and not far:
            for z in (486,839):
                profile(trim,0,0,[(d,circle(r,16 if near else 8)) for d,r in
                    [(z,197),(z+42,197),(z+42,162),(z,162)]],True)
        else:
            for x in (-148,148):
                plate(trim,x,0,48,416,586,633,7,4)
                plate(grey,x,0,49,357,789,842,8,3)
    elif key=='CompactGalley':build_galley(assembled)
    else:build_grower(assembled)
