"""One-metre-deep HaxHarvest machines. Dimensions are in millimetres.
The front faces -Y in Blender. Z in SE2 increases toward the rear.
"""
from math import cos, sin, pi

specs={'CultureCabinet':(1500,1000,2000,4),'IngredientMill':(1000,1000,1000,0),
       'PrepCounter':(2000,1000,1000,0),'Fermenter':(1000,1000,1500,0),
       'VacuumDryer':(1500,1000,1000,0),'ColdLocker':(1000,1000,2000,0),
       'NutrientRecycler':(1000,1000,1500,0),'MealDispenser':(1000,1000,1500,0)}
titles=dict(zip(specs,('CULTURE','MILL','PREP','CULTURE VAT','DRYER','COLD','RECYCLE','MEALS')))

def bind(blocks):
    # The generator resets the Blender scene and material objects per level.
    global b,W,H,detail,far,white,grey,dark,seal,trim,gold,glow,glass
    global plate,ring,drum,circle,profile,stripe,screw,label
    b=blocks
    W,H=b.W,b.H
    detail=b.lod==0
    far=b.lod==2
    white,grey,dark,seal,trim,gold,glow,glass=b.white,b.grey,b.dark,b.seal,b.trim,b.gold,b.glow,b.glass
    plate,ring,drum,circle,profile,stripe,screw,label=b.plate,b.ring,b.drum,b.circle,b.profile,b.stripe,b.screw,b.label

def louvers(x,z,w,count,d,pitch=21,m=None):
    if not detail:return
    for i in range(count):
        t=z+(i-(count-1)/2)*pitch
        stripe(m or dark,x,t,w,pitch*.56,d,4)
        stripe(trim,x,t-pitch*.36,w-12,2,d,1)

def markings(x,z,d):
    if not detail:return
    for j in range(-1,2):
        stripe(gold,x+j*28,z,18,49,d,12)

def base():
    b.side='T'
    plate(dark,0,0,W-91,908,45,488,49,8)
    plate(grey,0,-239,W-58,481,0,110,34,11)
    plate(trim,0,0,W-18,980,484,511,35,8)
    if not far:
        for a in (-1,1):
            plate(white,a*(W/2-68),-429,130,133,0,476,20,9)
            if detail:
                plate(seal,a*(W/2-68),-429,132,135,66,94,19)
                plate(gold,a*(W/2-68),-429,134,137,94.5,125,21,3)
                plate(grey,a*(W/2-75),284,122,331,0,64,18,8)
        b.side='D'
        plate(dark,0,225,W-235,299,-9,-1,34,4)
        for a in (-1,1):
            if detail:louvers(a*(W/2-274),220,178,7,0)
    for face,x,z,d in [('L',-250,250,W/2),('R',250,250,W/2),('D',0,-250,0),('B',0,250,500)]:
        b.side=face
        if far:
            plate(gold,x,z,405,405,d-57,d-4)
            plate(dark,x,z,327,327,d-12,d-2)
        else:
            b.port(z,d,x)
            if face in ('L','R'):
                u=185 if face=='L' else -185
                plate(white,u,251,342,435,d-86,d-9,21,8)
                if detail:
                    plate(grey,u,245,287,260,d-26,d-6,31,6)
                    louvers(u,243,216,8,d-5)
                    markings(u,409,d-8)
                    for a in (-1,1):screw(u+a*135,75,d-9)
            if face=='B':
                for a in (-1,1):
                    u=a*(W/4+114)
                    plate(white,u,250,W/2-269,434,441,491,27,7)
                    louvers(u,258,W/2-333,8,492)
    b.side='F'
    sidepanels=W/2-394
    for a in (-1,1):
        u=a*(sidepanels/2+252)
        plate(white,u,250,sidepanels,426,447,489,16,6)
        if detail:
            louvers(u,339,sidepanels-40,5,490)
            stripe(grey,u,146,sidepanels-38,23,490)
            markings(u,221,490)
    plate(grey,0,249,483,440,433,486,33,10)
    plate(seal,0,250,448,222,475,491,20,5)
    if not detail:return
    plate(dark,0,250,426,201,485,494,17,3)
    plate(seal,0,403,406,61,480,491,10,4)
    label(titles[b.key],0,403,492,5.8)
    plate(grey,-51,250,289,153,492,496,10,1)
    stripe(seal,-52,250,272,135,497)
    # Framed touchscreen, list glyph, three tactile selectors and a key switch.
    for i in range(4):
        stripe(glow if not i else white,-161,288-i*24,13,13,498)
        stripe(grey,-65,288-i*24,149-i*17,10,498)
    for j in range(3):
        plate(gold if j==0 else trim,155,300-50*j,67,35,491,499,6,2)
    for a in (-1,1):screw(a*192,94,486)
    stripe(dark,0,94,284,33,487)
    for i in range(8):stripe(gold if not i else trim,(i-3.5)*30,94,17,16,488,4)

def case(depth=244):
    """Armoured ventilated spine and two side access doors. Front remains open."""
    b.side='T'
    plate(dark,0,(469-depth)/2,W-78,469+depth,496,H-37,23,8)
    plate(white,0,0,W-23,973,H-91,H-3,47,10)
    if detail:
        plate(grey,0,258,W-197,282,H-22,H-1,28,7)
        for a in (-1,1):
            louvers(a*(W/4-47),257,W/2-174,8,H)
            plate(trim,a*(W/2-98),-129,89,400,H-24,H-1,14,4)
    if far:return
    for face in ['L','R','B']:
        b.side=face
        width=W-121 if face=='B' else 832
        edge=500 if face=='B' else W/2
        h=H-627
        centre=511+h/2
        plate(white,0,centre,width,h,edge-81,edge-11,37,11)
        if not detail:continue
        stripe(grey,0,centre-h/2+100,width-34,31,edge-10)
        for a in (-1,1):
            plate(dark,a*(width/2-43),centre,40,h-128,edge-20,edge-6,11,4)
            for j in (-1,1):
                drum(trim,a*(width/2-43),centre+j*(h/2-90),10,edge-8,edge-4,6)
        plate(grey,0,centre+h/2-126,width-204,176,edge-19,edge-6,18,5)
        louvers(0,centre+h/2-126,width-280,6,edge-5)
        markings(width/2-165,centre-h/2+165,edge-9)

def cultures():
    # Inspection windows, partly deployed shutters and four separate substrate
    # carriers. The sealed dishes contain no baked-in crop or static fungus.
    case(15)
    b.side='F'
    for a in (-1,0,1):
        plate(grey,a*665,1212,76,1414,6,468,12,5)
        if detail:plate(trim,a*665,1212,49,1348,450,475,8,3)
    for j in range(2):
        z=750+650*j
        for a in (-1,1):
            x=a*330
            b.side='T'
            plate(grey,x,-245,601,480,z-211,z-15,26,7)
            plate(dark,x,-250,565,443,z-31,z,13,4)
            if far:continue
            b.side='F'
            plate(glass,x,z+212,592,464,459,467,18)
            plate(white,x,z-108,619,191,457,494,19,6)
            plate(grey,x,z+362,601,152,450,477,12,4)
            if not detail:continue
            plate(trim,x,z+287,590,24,473,482,5,2)
            for k in range(5):stripe(dark,x,z+310+k*26,555,8,478)
            plate(seal,x,z-90,350,78,486,497,14,3)
            plate(trim,x,z-90,288,28,492,499,6,2)
            label('0'+str(j*2+(a+3)//2),x-233,z-98,495,7,grey)
            markings(x+224,z-98,495)
            plate(glow,x,z+420,532,17,29,394,4,2)
            plate(grey,x,z+136,555,201,11,29,16,5)
            louvers(x,z+130,328,7,30)
            stripe(white,x,z+265,485,7,468)
    if not far:
        b.side='F'
        plate(dark,0,1947,641,78,471,492,15,4)
        label('CULTURE',0,1947,493,7,gold)

def counter(cap=925):
    b.side='T'
    plate(dark,0,0,W-92,913,496,cap-35,37,6)
    plate(white,0,0,W-17,984,cap-72,cap,54,9)
    if far:return
    for side in ('L','R','B'):
        b.side=side
        edge=500 if side=='B' else W/2
        w=W-84 if side=='B' else 905
        plate(white,0,679,w,317,edge-75,edge-12,27,9)
        if detail:
            plate(grey,0,703,w-185,172,edge-26,edge-7,26,5)
            for k in (-1,1):louvers(k*(w/4-60),701,w/2-170,5,edge-6)
            for a in (-1,1):screw(a*(w/2-58),569,edge-12)

def drawer(x,z,w,h,paint=None):
    plate(paint or white,x,z,w,h,433,487,19,7)
    if far:return
    plate(seal,x,z+16,w*.68,77,470,492,13,3)
    plate(trim,x,z+24,w*.55,31,484,499,8,3)
    if detail:
        for a in (-1,1):
            stripe(grey,x+a*(w/2-38),z,15,h-75,488)
        stripe(gold,x,z-47,w*.22,14,488)

def mill():
    # Two metering chutes converge at a conical throat above a reduction drive.
    b.side='T'
    plate(dark,0,92,930,724,489,691,54,8)
    plate(white,0,114,971,743,622,701,49,9)
    plate(dark,0,-376,886,208,488,547,21,4)
    if far:
        plate(grey,0,23,722,735,682,986)
        plate(trim,0,-360,557,170,519,681)
        return
    for a in (-1,1):
        plate(white,a*381,-314,198,321,508,726,26,5)
        if detail:
            plate(grey,a*381,-333,143,176,719,730,17,4)
            louvers(a*381,-336,96,6,731)
            b.side='F'
            stripe(grey,a*378,626,87,117,475,20)
            markings(a*378,625,476)
            b.side='T'
    plate(grey,0,-335,539,262,537,635,23,5)
    plate(trim,0,-345,562,268,621,653,19,4)
    if detail:
        b.side='F'
        label('OUTPUT',0,587,467,6,white)
        b.side='B'
        plate(white,0,595,898,149,434,486,32,4)
        louvers(0,594,644,5,487)
        b.side='T'
    n=32 if detail else 12
    drum(grey,0,31,265,648,775,n)
    profile(trim,0,31,[(716,circle(205,n)),(778,circle(236,n)),(935,circle(379,n)),
                       (971,circle(379,n)),(977,circle(371,n)),(977,circle(346,n)),
                       (945,circle(340,n)),(772,circle(165,n)),(716,circle(165,n))],
            True,'Hopper')
    drum(dark,0,31,181,732,771,n)
    profile(gold,0,31,
        [(927,circle(384,n)),(955,circle(384,n)),(955,circle(376,n)),(927,circle(376,n))],True)
    plate(grey,0,31,23,739,776,988,6,4)
    if detail:
        for a in (-1,1):
            drum(seal,a*81,31,72,768,778,16)
            drum(trim,a*81,31,33,776,806,12,4)
            for i in range(7):
                plate(grey,a*84,31+(i-3)*17,72,8,781,792,2)
        for i in range(12):
            ang=i*pi/6
            drum(dark,357*cos(ang),31+357*sin(ang),7,974,980,6)
        for a in (-1,1):
            plate(gold,0,31+a*329,49,77,971,995,7,3)
            drum(dark,0,31+a*329,11,990,999,6)
        b.side='F'
        plate(grey,0,731,529,128,210,403,20,6)
        plate(dark,0,731,372,86,396,411,13,4)
        label('MILL / 02',0,731,412,7)
        for a in (-1,1):
            drum(white,a*223,730,29,398,417,12,4)
            drum(gold,a*223,730,17,414,424,10)

def prep():
    counter()
    b.side='F'
    for x in (-639,0,639):drawer(x,681,624,316)
    b.side='T'
    # Magnetic board with juice groove and a clamped santoku in a recessed strip.
    plate(dark,-318,-115,1198,617,911,945,46,7)
    plate(grey,-318,-115,1157,578,934,957,37,6)
    if not far:
        ring(trim,-318,-115,[(951,1089,525),(959,1089,525),(959,1072,508),(951,1072,508)],31)
        plate(white,-318,-115,1058,492,952,963,26,3)
        if detail:
            blade=[(-721,-54),(-562,-192),(-249,-192),(-242,-112),(-201,-100),(-201,-55)]
            profile(trim,0,0,[(961,blade),(982,blade)],name='Knife')
            stripe(grey,-416,-78,304,8,983)
            for i in range(8):stripe(grey,-498+31*i,-157,12,37,983,7)
            plate(dark,-79,-83,254,67,960,995,13,6)
            for x in (-157,-10):drum(trim,x,-83,8,992,997,10)
            plate(gold,-203,-83,25,74,961,999,7,3)
            for a in (-1,1):
                for t in (-1,1):
                    x=-318+a*552
                    y=-115+t*135
                    plate(dark,x,y,82,54,939,979,8,3)
                    stripe(gold,x,y,46,12,980)
    # Three removable lidded ingredient cassettes with locking tabs.
    for j in range(3):
        x=-713+395*j
        plate(dark,x,320,382,240,911,958,24,4)
        if not far:
            plate(trim,x,320,347,211,951,975,24,5)
            plate(grey,x,320,157,66,969,990,9,4)
            if detail:
                label('0'+str(j+1),x,320,991,6)
                for a in (-1,1):plate(gold,x+a*171,320,31,89,953,982,8,2)
    plate(grey,611,0,576,875,902,948,37,9)
    if far:return
    drum(dark,611,126,261,932,971,32 if detail else 12)
    drum(trim,611,126,249,959,994,32 if detail else 12,8 if detail else 0)
    plate(seal,610,-284,491,176,933,959,22,5)
    if detail:
        for a in (-1,1):plate(gold,611+a*196,-285,69,98,952,970,7,3)
        label('MASS',612,-287,961,10,glow)
        for j in range(12):stripe(grey,452+29*j,-202,13,8,960)
        for a in (-1,1):stripe(grey,611+a*155,126,18,154,995)

def dryer():
    counter(961)
    b.side='F'
    for a in (-1,1):
        plate(white,a*628,693,164,349,434,494,22,4)
        louvers(a*628,730,103,6,495)
        markings(a*628,577,495)
    # Four stacked trays feed the horizontal sealing jaws.
    for j in range(4):
        z=563+j*79
        plate(grey,0,z,1053,66,447,476,10,5)
        if not far:
            plate(trim,0,z,702,32,465,485,8,4)
            label('0'+str(j+1),-445,z,477,5)
            stripe(gold,452,z,68,19,477)
    b.side='T'
    plate(grey,0,136,1311,566,941,971,29,5)
    if far:return
    for j in range(4):
        x=(j-1.5)*313
        plate(dark,x,136,299,524,964,978,18,4)
        if detail:
            for n in range(-7,8):
                stripe(grey,x,136+n*29,243,17,979,6)
                for t in (-1,1):stripe(trim,x+t*81,136+n*29,12,18,980)
            for t in (-1,1):plate(trim,x+t*129,136,12,467,968,982,4)
    plate(seal,0,-302,1372,248,949,971,34,5)
    plate(trim,0,-288,1258,84,969,988,12,4)
    if detail:
        stripe(dark,0,-289,1134,32,989)
        for i in range(32):stripe(gold,(i-15.5)*34,-289,16,22,990,6)
        for t in (-1,1):
            plate(grey,t*632,-289,76,191,958,998,11,4)
            for a in (-1,1):drum(dark,t*632,-289+a*57,9,995,1000,6)
            markings(t*600,-49,972)
        label('HEAT SEAL',0,-377,972,6)

def build_counter(assembled):
    b.side='T'
    if b.key=='IngredientMill':
        if far:
            plate(grey,0,2,580,588,481,845)
            return
        n=20 if detail else 8
        profile(trim,0,31,[(540,circle(196,n)),(833,circle(311,n)),
                           (833,circle(264,n)),(540,circle(151,n))],True)
        for a in (-1,1):plate(grey,a*221,0,73,754,453,589,8,3)
        if assembled:
            drum(dark,0,31,182,419,561,n)
            plate(grey,0,-249,536,299,469,541,29,4)
            if detail:
                for a in (-1,1):
                    drum(trim,a*85,20,71,526,618,14)
                    drum(gold,a*85,20,32,608,646,10)
                b.side='R'
                drum(grey,34,575,106,-289,330,12)
                drum(gold,34,575,115,277,301,12)
        return
    count=3 if b.key=='PrepCounter' else 4
    step=(W-261)/count
    for j in range(count):
        x=(j-(count-1)/2)*step
        if not assembled or not far:plate(trim,x,0,53,816,464,533,6,3)
        if not assembled:continue
        plate(grey,x,0,step-15,738,526,793,21,6)
        if far:continue
        plate(dark,x,0,step-55,694,773,835,17,5)
        if detail:
            plate(trim,x,0,step-92,634,814,844,12,4)
            for i in range(-6,7):stripe(grey,x,i*43,step-131,27,845,7)
    if assembled and not far:
        if b.key=='PrepCounter':drum(trim,597,77,214,840,922,20 if detail else 8)
        else:
            plate(gold,0,-314,1176,73,827,931,8,5)
            for a in (-1,1):plate(grey,a*567,-314,77,107,499,951,14,5)

def jar(x,installed):
    b.side='T'
    if far:
        plate(grey,x,-252,387,385,552,1360)
        return
    n=20 if detail else 10
    if installed:
        drum(glass,x,-250,183,691,1259,n)
        drum(dark,x,-250,77,619,1287,12)
    else:drum(grey,x,-250,170,689,1268,n)
    for z in (652,1232):
        drum(trim,x,-250,199,z,z+77,n,6 if detail else 0)
        drum(gold,x,-250,201,z+19,z+41,n)
    if not detail:return
    drum(grey,x,-250,115,1302,1417,12)
    for a in (-1,1):
        drum(trim,x+a*185,-215,16,621,1277,10)
    if not installed:return
    # Sample cock with brass lever and stainless elbow, visible through the frame.
    b.side='F'
    drum(dark,x,672,51,398,451,12,4)
    drum(trim,x,672,31,442,484,10,3)
    plate(gold,x+42,672,137,34,480,497,7,3)
    b.side='T'
    drum(trim,x,-465,18,597,674,10)
    drum(dark,x,-465,23,581,612,10)
    b.side='F'
    plate(grey,x,959,71,483,419,444,11,2)
    plate(seal,x,958,46,458,441,447,8,1)
    for i in range(14):
        stripe(gold if i%3==0 else white,x,765+i*30,32 if i%3==0 else 17,8,448)

def fermenter():
    case(38)
    for a in (-1,1):
        x=a*223
        jar(x,True)
        if not far:
            b.side='F'
            plate(dark,x,564,416,116,39,385,17,6)
            plate(white,x,1361,429,120,28,460,29,5)
            if detail:
                plate(glow,x,979,93,416,37,55,12)
                plate(dark,x,1356,319,71,448,468,11,3)
                label('VAT 0'+str(1+(a+1)//2),x,1355,469,6)
                for j in range(-4,5):stripe(trim,x+j*43,559,21,57,387,12)
    if far:return
    b.side='T'
    for a in (-1,1):
        plate(grey,460*a,-232,64,468,509,1431,16,6)
        plate(trim,460*a,-447,67,82,514,1421,11,3)

def locker():
    case(402)
    b.side='F'
    for j in range(6):
        z=634+j*194
        drawer(-32,z,806,185,white if j<4 else grey)
        if detail:
            label('0'+str(j+1),-357,z+15,488,5,dark if j<4 else white)
    plate(white,0,1774,896,255,393,488,21,6)
    if far:return
    plate(grey,422,1114,82,1157,367,488,13,6)
    plate(seal,422,1114,46,1013,480,494,7,2)
    plate(dark,-146,1774,545,172,478,494,17,4)
    plate(seal,270,1774,253,181,478,494,17,4)
    if not detail:return
    # A snow crystal embossed on the evaporator grille.
    for j in range(3):
        u,v=cos(pi*j/3),sin(pi*j/3)
        stroke=[(u*a-v*c,v*a+u*c) for a,c in [(-78,-7),(78,-7),(78,7),(-78,7)]]
        profile(glow,270,1774,[(487,stroke),(496+j,stroke)])
        for sign in (-1,1):
            for mirror in (-1,1):
                branch=[(u*a*sign-v*c*mirror,v*a*sign+u*c*mirror)
                        for a,c in [(28,5),(44,5),(65,29),(48,29)]]
                if mirror*sign<0:branch.reverse()
                profile(glow,270,1774,[(488,branch),(497+j,branch)])
    for j in range(12):
        plate(trim,-381+j*43,1774,22,143,490,498,5)
    for j in range(6):
        stripe(glow,422,635+j*194,18,89,495)
    label('COLD',0,1945,487,7,dark)

def digester(machine):
    b.side='F'
    if far:
        plate(grey,0,969,740,725,144,452)
        return
    n=32 if detail else 12
    drum(grey,0,957,392,-311,366,n,9 if detail else 0)
    drum(dark,0,957,373,330,421,n,6 if detail else 0)
    if not machine:
        if detail:
            for j in range(12):
                t=j*pi/6
                drum(trim,359*cos(t),957+359*sin(t),16,-283,406,8)
            drum(trim,0,957,207,405,441,24,9)
            drum(gold,0,957,101,435,461,16)
        return
    profile(trim,0,957,[(362,circle(369,n)),(444,circle(369,n)),(460,circle(348,n)),
                        (460,circle(298,n)),(429,circle(286,n)),(371,circle(286,n))],True)
    drum(grey,0,957,268,401,448,n,9 if detail else 0)
    plate(white,0,1375,874,101,233,477,25,6)
    if not detail:return
    for sign in (-1,1):
        x=sign*396
        plate(grey,x,957,92,236,398,468,13,6)
        plate(trim,x,957,48,168,451,481,11,4)
        for j in (-1,1):screw(x,957+j*72,481)
    for j in range(12):
        t=(j+.5)*pi/6
        drum(dark,323*cos(t),957+323*sin(t),14,452,464,8)
        drum(trim,323*cos(t),957+323*sin(t),8,459,466,6)
    # Three arrows stamped into a heavy sealed compost lock.
    for j in range(3):
        u,v=cos(j*2*pi/3),sin(j*2*pi/3)
        def arrow(pts,d):
            profile(gold,0,957,[(h,[(u*x-v*y,v*x+u*y) for x,y in pts]) for h in (442,d)])
        arrow([(-87,117),(97,117),(97,158),(-64,158)],456)
        arrow([(71,92),(139,137),(71,182)],458)
    drum(dark,0,957,102,433,459,20,5)
    drum(trim,0,957,79,450,477,16,5)
    plate(seal,0,957,63,214,469,496,10,3)
    stripe(gold,0,957,15,164,497)
    plate(seal,0,1376,507,65,465,486,8,3)
    label('SUBSTRATE',0,1376,487,6)

def recycler():
    case(315)
    b.side='F'
    plate(white,0,962,931,883,262,412,85,13)
    digester(True)

def dispenser():
    case(47)
    b.side='F'
    plate(white,0,1254,939,319,39,480,46,8)
    plate(dark,0,1256,863,186,463,492,26,6)
    label('MESS  /  PICKUP',0,1263,493,9,white)
    for j in (-1,0,1):
        plate(grey,j*429,819,76,574,44,472,11,5)
        if not far:
            plate(white,j*429,819,60,507,462,486,11,4)
            if detail:
                for a in (-1,1):screw(j*429,819+a*222,486)
    for j in (-1,1):
        x=j*215
        plate(grey,x,826,370,510,41,125,29,5)
        plate(trim,x,611,373,115,74,486,17,7)
        if far:continue
        plate(dark,x,833,337,361,108,149,21,4)
        plate(glow,x,1076,310,39,54,415,8,2)
        plate(dark,x,605,239,63,472,493,8,3)
        label('0'+str(1+(j+1)//2),x,604,494,6)
        if not detail:continue
        plate(glass,x,841,352,353,439,449,14)
        plate(trim,x,792,313,43,443,469,8,3)
        plate(gold,x,792,129,22,458,478,5,2)
        for k in range(10):stripe(grey,x,673+k*35,286,13,150)
        for p in (-1,1):markings(x+p*99,704,450)
        b.side='T'
        plate(dark,x,-321,340,278,642,679,18,4)
        for k in range(6):stripe(trim,x,-416+37*k,298,14,680)
        b.side='F'
    if detail:
        stripe(glow,0,1116,804,16,481)
        for j in (-1,1):
            for p in range(3):stripe(gold,j*(324+p*29),1260,18,75,493,14)
            louvers(j*309,1453,207,3,487,14)

def build_tall(assembled):
    b.side='T'
    if b.key=='ColdLocker':
        for j in range(6):
            z=559+194*j
            if assembled:plate(grey,0,0,777,782,z,z+121,21,5)
            if detail or not assembled:
                for a in (-1,1):plate(trim,a*371,0,65,760,z-29,z+11,8,3)
            if assembled and detail:
                b.side='F'
                plate(dark,0,z+63,629,71,381,412,11,3)
                for k in range(12):stripe(grey,(k-5.5)*44,z+63,25,45,413,8)
                b.side='T'
        if assembled and not far:
            b.side='F'
            for x in (-196,196):
                drum(dark,x,1788,117,-276,327,16 if detail else 8)
                drum(trim,x,1788,83,299,367,12 if detail else 8)
    elif b.key=='NutrientRecycler':
        if assembled:digester(False)
        elif not far:
            b.side='F'
            for d in (-289,251):
                profile(grey,0,957,[(z,circle(r,24 if detail else 10)) for z,r in
                    [(d,392),(d+66,392),(d+66,328),(d,328)]],True)
                for a in (-1,1):plate(trim,a*358,701,56,479,d+8,d+59,9,4)
    elif b.key=='Fermenter':
        for x in (-223,223):
            if assembled:jar(x,False)
            elif not far:
                for z in (657,1261):
                    profile(grey,x,-212,[(h,circle(r,14 if detail else 8)) for h,r in
                        [(z,187),(z+64,187),(z+64,148),(z,148)]],True)
            plate(trim,x,0,77,799,550,664,8,3)
            plate(grey,x,168,72,75,439,1415,11,3)
            if detail:
                for z in (614,1291):plate(trim,x,-17,70,367,z,z+72,7,4)
    elif b.key=='MealDispenser':
        plate(trim,0,0,83,789,614,731,6,4)
        for x in (-212,212):
            plate(trim,x,0,115,783,1015,1083,8,3)
            if assembled:
                plate(grey,x,107,343,338,643,1346,16,4)
                plate(dark,x,-207,344,349,556,644,19,6)
                if detail:
                    b.side='R'
                    for k in range(6):
                        drum(trim,-329+k*49,646,22,x-143,x+143,10)
                    b.side='T'
                    plate(gold,x,-277,301,76,1204,1303,14,7)
                    for k in (-1,1):drum(trim,x+k*108,-256,23,643,1219,10)

def complete(blocks):
    bind(blocks)
    base()
    {'CultureCabinet':cultures,'IngredientMill':mill,'PrepCounter':prep,'VacuumDryer':dryer,
     'ColdLocker':locker,'Fermenter':fermenter,'MealDispenser':dispenser,
     'NutrientRecycler':recycler}[b.key]()

def building(blocks,assembled):
    bind(blocks)
    b.side='T'
    if H==1000:
        build_counter(assembled)
    elif b.key!='CultureCabinet':
        build_tall(assembled)
    else:
        for z in (750,1400):
            plate(grey,0,-209,W-202,93,z-118,z-39,15,5)
            if assembled:
                for a in (-1,1):
                    plate(dark,a*330,-196,580,498,z-142,z-7,18,4)
                    if detail:
                        plate(trim,a*330,-196,502,453,z-28,z+8,23,4)
                        for j in range(5):stripe(grey,a*330,-330+58*j,406,28,z+9,8)
            elif detail:
                for x in (-556,0,556):plate(trim,x,0,51,801,z-74,z-19,6,4)
        if not far:
            plate(trim,0,-395,64,68,420,H-41,6)
            for a in (-1,1):drum(gold if assembled else dark,a*500,283,37,423,H-47,12)
