"""Blender 5 concept renders for the review page. No game assets or exports."""
import bpy, math, sys, random
from math import pi, cos, sin
from mathutils import Vector
from pathlib import Path
out=Path(__file__).parent/'plates'
out.mkdir(exist_ok=True)
def obj(name,mesh,xyz):
    o=bpy.data.objects.new(name,mesh)
    scene.collection.objects.link(o)
    o.location=xyz
    return o

def mat(rgb,m=.32,rough=.34,e=0):
    a=bpy.data.materials.new("finish")
    a.use_nodes=True
    s=a.node_tree.nodes.get("Principled BSDF").inputs
    for k,v in [('Base Color',(*rgb,1)),('Roughness',rough),('Metallic',m),('Emission Color',(*rgb,1)),('Emission Strength',e)]:s[k].default_value=v
    return a

def setup():
    global scene,white,grey,dark,black,metal,yellow,blue,red,lime,glow,green,leaves,soil,fruit,glass
    bpy.ops.wm.read_factory_settings(use_empty=True)
    scene=bpy.context.scene
    scene.world=bpy.data.worlds.new("studio")
    scene.world.color=(.37,.42,.51)
    white=mat((.71,.74,.75))
    grey=mat((.24,.28,.31))
    dark=mat((.056,.073,.09))
    black=mat((.009,.014,.018),.1,.55)
    metal=mat((.49,.54,.56),.85,.24)
    yellow=mat((1,.51,.008))
    blue=mat((.018,.48,.71),.15,.2,.6)
    red=mat((1,.11,.014),0,.28,.35)
    lime=mat((.44,1,.04),0,.2,1)
    glow=mat((.57,.95,1),0,.14,3.5)
    green=mat((.03,.69,.47),.12,.3,.3)
    leaves=[mat(c,0,.41) for c in ((.06,.26,.026),(.17,.5,.033),(.02,.19,.039),(.28,.6,.03),(.023,.34,.09))]
    soil=mat((.065,.027,.012),0,.7)
    fruit=mat((.8,.026,.002),0,.32)
    glass=mat((.19,.65,.75),.7,.15)
    nodes=glass.node_tree.nodes
    mix=nodes.new('ShaderNodeMixShader')
    mix.inputs[0].default_value=.095
    links=glass.node_tree.links
    links.new(nodes.new('ShaderNodeBsdfTransparent').outputs[0],mix.inputs[1])
    links.new(nodes.get('Principled BSDF').outputs[0],mix.inputs[2])
    links.new(mix.outputs[0],nodes.get('Material Output').inputs[0])

def geo(v,f,c,p=(0,0,0)):
    b=bpy.data.meshes.new("part")
    b.from_pydata(v,[],f)
    b.materials.append(c)
    return obj("part",b,p)

def box(p,size,c,b=.012,r=(0,0,0)):
    x,y,z=[u*.5 for u in size]
    o=geo([(i*x,j*y,k*z) for k in (-1,1) for i,j in [(-1,-1),(1,-1),(1,1),(-1,1)]],
        [(3,2,1,0),(4,5,6,7)]+[(i,(i+1)%4,(i+1)%4+4,i+4) for i in range(4)],c,p)
    o.rotation_euler=r
    if b:
        mod=o.modifiers.new('chamfer','BEVEL')
        mod.width=min(min(x,y,z)*.95,b)
        mod.segments=2
        mod.harden_normals=True
        o.modifiers.new('normals','WEIGHTED_NORMAL')
    return o

def cyl(p,r,h,c,axis='z',n=32):
    v=[(r*cos(2*pi*i/n),r*sin(2*pi*i/n),k*h/2) for k in (-1,1) for i in range(n)]
    o=geo(v,[tuple(reversed(range(n))),tuple(range(n,n*2))]+[(i,(i+1)%n,(i+1)%n+n,i+n) for i in range(n)],c,p)
    o.rotation_euler={'x':(0,pi/2,0),'y':(pi/2,0,0),'z':(0,0,0)}[axis]
    for f in list(o.data.polygons)[2:]:f.use_smooth=True
    return o

def tube(points,r,c):
    b=bpy.data.curves.new('line','CURVE')
    b.dimensions='3D'
    b.bevel_depth=r
    b.bevel_resolution=2
    spline=b.splines.new('BEZIER')
    spline.bezier_points.add(len(points)-1)
    for k,p in zip(spline.bezier_points,points):
        k.co=p
        k.handle_left_type=k.handle_right_type='AUTO'
    b.materials.append(c)
    obj('line',b,(0,0,0))

def label(x,y,z,s,size,c):
    b=bpy.data.curves.new('tag','FONT')
    b.body=s
    b.size=size
    b.align_x='CENTER'
    b.align_y='CENTER'
    b.materials.append(c)
    obj('tag',b,(x,y,z)).rotation_euler.x=pi/2

def port(x,z):
    for depth,w,c in [(0,.45,black),(.018,.402,grey),(.033,.36,yellow),(.047,.289,black),(.061,.24,metal),(.069,.218,dark)]:
        box((x+depth,0,z),(.032,w,w),c,.015)
    for s in [-1,1]:
        box((x+.089,s*.053,z),(.018,.086,.187),grey,.007)
        box((x+.096,s*.053,z),(.013,.061,.153),dark,.005)
        for j in [-1,1]:cyl((x+.038,s*.173,z+.173*j),.012,.025,black,'x',8)

def lcd(x,y,z,k=1):
    for i,c in enumerate((grey,black,dark)):
        box((x,y-i*.014,z),((.43-.034*i)*k,.024,(.23-.032*i)*k),c,.012)
    label(x,y-.044,z+.042*k,"SYS   /   ACTIVE",.032*k,glow)
    for i in range(11):
        box((x+(i-5)*.028*k,y-.044,z-.029*k),(.019*k,.006,.048*k),blue if i>7 else lime,0)

def grill(x,y,z,count):
    for i in range(count):box((x+.034*(i-(count-1)/2),y,z),(.019,.016,.079),black,.006,(0,.21,0))

def console(w,d,z,s):
    y=-d/2
    box((0,0,z),(w-.05,d,.31),dark,.04)
    k=min(1,w/1.55)
    for i in [-1,1]:
        x=i*w*.34
        box((x,y,z),(w*.284,.07,.276),white,.027)
        grill(x,y-.037,z-.045,max(3,int(w*2.9)))
        if i<0:label(x,y-.037,z+.06,s,.064*k,dark)
        else:
            box((x,y-.041,z+.061),(w*.20,.02,.052),dark,.005)
            for j in range(6):box((x+(j-2.5)*.027*k,y-.054,z+.061),(.019*k,.008,.026),lime if j<4 else metal,.001)
        for j in [-1,1]:
            for l in [-1,1]:cyl((x+j*(w*.14-.024),y-.036,z+l*.098),.009,.012,dark,'y',8)
    lcd(0,y-.026,z,k)

def leaf(p,a,l,up,w,c):
    v=[]
    for i in range(8):
        t=i/7
        for j in [-1,0,1]:
            y=j*w*(sin(pi*t)**.69)
            v.append((l*t*cos(a)-y*sin(a),l*t*sin(a)+y*cos(a),l*(up*t-.63*t*t)+abs(y)*.41))
    geo(v,[(i,i+3,i+4,i+1) for i in range(21) if i%3!=2],c,p)

def bush(x,y,z,s,tomato=False,wheat=False):
    for i in range(7):
        a=i*2.4
        h=s*random.uniform(.48,1)
        dx,dy=cos(a)*s*.17,sin(a)*s*.17
        tube([(x,y,z),(x+dx*.5,y+dy*.5,z+h*.55),(x+dx,y+dy,z+h)],.008,leaves[0])
        for j in range(7):
            t=.29+j*.115
            p=x+dx*t,y+dy*t,z+h*t
            leaf(p,a+j*2.2,s*random.uniform(.16,.36),random.uniform(.35,1.24),s*(.03 if wheat else .083),random.choice(leaves))
        if wheat:
            for j in range(7):
                cyl((x+dx+.013*(-1)**j,y+dy,z+h+.019*j),.023,.028,yellow,n=7)
        if tomato and i%2:
            p=x+dx*1.15,y+dy*1.55,z+h*.68
            bpy.ops.mesh.primitive_uv_sphere_add(segments=16,ring_count=10,radius=s*.084,location=p)
            bpy.context.object.data.materials.append(fruit)

def garden():
    # One continuous raised bed. The only structural geometry above grade is the rim.
    w,d=2.5,1.5
    box((0,0,.23),(2.37,1.39,.44),dark,.065)
    box((0,0,.405),(2.38,1.39,.106),soil,.025)
    for i in [-1,1]:
        box((i*1.173,0,.274),(.085,1.38,.407),grey,.017)
        box((i*1.175,0,.456),(.107,1.41,.075),white)
        box((0,i*.683,.265),(2.42,.078,.4),grey,.028)
        box((0,i*.685,.454),(2.41,.11,.087),white,.014)
        for j in [-1,1]:
            box((i*1.138,j*.651,.248),(.172,.16,.486),white,.027)
            box((i*1.138,j*.651,.378),(.179,.17,.046),yellow,.006)
            box((i*1.138,j*.651,.075),(.185,.166,.1),dark,.012)
        for y in [-.443,.443]:
            box((i*1.2,y,.253),(.061,.323,.294),white,.019)
            for a in range(5):box((i*1.234,y,.181+a*.037),(.01,.2,.016),black,.004)
        for x in [-.792,-.28,.28,.792]:
            box((x,i*.715,.231),(.478,.045,.279),white,.021)
            for a in [-1,1]:
                for b in [-1,1]:cyl((x+a*.204,i*.739,.228+b*.097),.01,.011,dark,'y',8)
    port(1.158,.25)
    lcd(-.28,-.745,.235,.8)
    label(.28,-.742,.242,'SOIL  / 04',.066,dark)
    for i in [-1,1]:grill(.792*i,-.741,.226,8)
    # Uneven earth with shallow furrows and scattered grit.
    earth=[soil,mat((.12,.048,.016),0,.83),mat((.092,.034,.014),0,.74),mat((.17,.077,.036),0,.78)]
    v=[];f=[]
    for i in range(131):
        for j in range(75):
            x=(i/130-.5)*2.28
            v.append((x,(j/74-.5)*1.31,.458-.015*cos(x*8*pi/2.24)+random.uniform(-.012,.014)))
            k=len(v)-1
            if i and j:f.extend([(k-76,k-1,k),(k-76,k,k-75)])
    ground=geo(v,f,earth[0])
    for m in earth[1:]:ground.data.materials.append(m)
    for p in ground.data.polygons:p.material_index=random.choice([0,0,0,1,2,2,2,3])
    straw=mat((.81,.455,.083),0,.48)
    seed=mat((.97,.652,.19),0,.55)
    beet=mat((.45,.013,.084),0,.4)
    for i,x in enumerate([-.84,-.28,.28,.84]):
        # Drip tube and row markers terminate at the lip.
        cyl((x+.195,0,.476),.009,1.26,black,'y',10)
        box((x,-.595,.507),(.014,.015,.134),metal,.003)
        box((x,-.595,.565),(.166,.023,.074),white,.006)
        label(x,-.608,.563,['WHEAT','TOMATO','POTATO','BEET'][i],.032,dark)
        if i==0:
            for j in range(44):
                a=x+random.uniform(-.195,.175)
                b=random.uniform(-.47,.5)
                h=random.uniform(.48,.84)
                dx=random.uniform(-.075,.075)
                tube([(a,b,.452),(a+dx*.21,b,.5+h*.56),(a+dx,b,.46+h)],.004,straw)
                for m in range(3):
                    leaf((a+dx*.2,b,.515+m*.127),random.random()*6.28,.149,.94,.017,random.choice([straw,leaves[1],leaves[3]]))
                for m in range(7):
                    box((a+dx+(-1)**m*.012,b,.46+h+.014*m),(.016,.023,.043),seed if m%3 else straw,0,(0,(-1)**m*.58,0))
        elif i==1:
            for y in [-.28,.22]:
                bush(x,y,.453,.81,True)
                for j in range(4):
                    p=x+.16*cos(j*2.3),y-.165,.78+j*.086
                    bpy.ops.mesh.primitive_uv_sphere_add(segments=16,ring_count=10,radius=.061,location=p)
                    bpy.context.object.data.materials.append(fruit)
                    for k in range(5):leaf((p[0],p[1],p[2]+.06),k*1.26,.048,.04,.012,leaves[0])
        elif i==2:
            for y in [-.32,0,.32]:bush(x,y,.456,.52)
        else:
            for j in range(8):
                a,b=x+.117*(-1)**j,-.427+j*.137
                bpy.ops.mesh.primitive_uv_sphere_add(segments=12,ring_count=8,radius=.068,location=(a,b,.475))
                bpy.context.object.data.materials.append(beet)
                for m in range(12):
                    leaf((a,b,.528),m*2.4+j,.17,random.uniform(.88,2.42),.052,random.choice(leaves))
    return w,d,1.5

def planter(t):
    if t=='bed':return garden()
    tile=t=='tile'
    w,d,h=(1,.75,1.25) if tile else (2.5,1.5,2)
    n=1 if tile else 4
    box((0,0,.19),(w-.09,d-.06,.35),grey,.055)
    base=.44 if tile else .61
    box((0,0,base-.2),(w-.12,d-.12,.38),dark,.044)
    console(w,d,base-.21,{'tile':'HYD-1','hydro':'HYDRO  / 04'}[t])
    port(w/2-.04,.28)
    for i in [-1,1]:
        for j in [-1,1]:
            x=(w/2-.114)*i
            y=(d/2-.104)*j
            box((x,y,h/2),(.175,.155,h-.12),dark,.035)
            box((x,y,h*.55),(.12,.179,h*.61),grey,.02)
            box((x,y,h*.56),(.081,.19,h*.38),metal,.02)
            box((x,y,h*.59),(.034,.204,h*.34),glow,.01)
            for z in [.12,h-.16]:
                box((x,y,z),(.226,.2,.226),white,.034)
                box((x,y,z),(.23,.212,.055),yellow,.01)
        if not tile:
            for y in [-.44,.44]:
                box((i*(w/2-.058),y,.305),(.1,.263,.467),white,.024)
                for j in range(4):box((i*(w/2-.008),y,.32+j*.043),(.012,.185,.016),black,.005)
            tube([(i*(w/2-.06),.36,.52),(i*(w/2-.05),.48,.77),(i*(w/2-.05),.5,h-.42),(i*(w/2-.07),.36,h-.18)],.043,black)
    box((0,0,h-.135),(w-.12,d-.12,.23),dark,.055)
    for i in range(n):
        pitch=(w-.33)/n
        x=pitch*(i-(n-1)/2)
        box((x,0,h-.06),(pitch-.017,d-.16,.126),white,.028)
        box((x,0,h+.002),(pitch*.72,d*.47,.018),grey,.008)
        for j in range(6):box((x,(j-2.5)*d*.06,h+.011),(pitch*.51,d*.026,.009),black,.004)
        box((x,-d/2+.064,h-.167),(pitch-.025,.04,.074),grey,.01)
        box((x,-d/2+.037,h-.17),(pitch*.78,.025,.023),glow,.006)
        box((x,0,h-.25),(pitch-.05,d-.27,.031),glow,.013)
        box((x,0,base),(pitch-.019,d-.19,.121),white,.025)
        box((x,0,base+.065),(pitch-.05,d-.25,.068),black,.025)
        for j in ([0] if tile else [-1,1]):
            y=j*d*.185
            cyl((x,y,base+.1),pitch*.42,.07,metal)
            cyl((x,y,base+.138),pitch*.365,.045,black)
            bush(x,y,base+.15,(h-base-.47)*(.96 if i%2 else .79),tile or i==1)
        box((x,-d/2+.074,base),(.18,.08,.047),yellow,.01)
        box((x,-d/2+.083,(h+base-.17)/2),(pitch-.02,.01,h-base-.338),glass,0)
        box((x+pitch/2-.016,-d/2+.076,(h+base-.16)/2),(.022,.031,h-base-.32),metal,.005)
    box((0,d/2-.068,(h+base-.16)/2),(w-.3,.038,h-base-.29),dark)
    for i in range(n):
        box(((w-.33)/n*(i-(n-1)/2),d/2-.091,(h+base-.16)/2),(.19,.014,h-base-.39),grey)
    box((w/2-.09,0,(h+base-.17)/2),(.009,d-.33,h-base-.338),glass,0)
    return w,d,h

def appliance(t):
    w,d,h,s={
        'culture':(1.5,1,2,'BIO  / 04'),'ice':(1,1,1.5,'ICE'),
        'mill':(1,1,1,'MILL'),'prep':(2,1,1,'PREP'),
        'cook':(1.5,1,1.5,'HEAT'),'ferment':(1,1,1.5,'FERM'),
        'dryer':(1.5,1,1,'DRY'),'fridge':(1,1,2,'COLD'),
        'bank':(1,.75,1.25,'SEED'),'recycler':(1,1,1.25,'BIO'),
        'serve':(1,.75,1.5,'FOOD')
    }[t]
    case={'cook':.85,'mill':.54,'prep':.77,'recycler':.77}.get(t,h)
    y=-d/2
    box((0,.04,case/2),(w-.05,d-.15,case-.04),dark,.065)
    console(w,d-.04,.22,s)
    port(w/2-.042,case*.5)
    for sign in [-1,1]:
        x=sign*(w/2-.087)
        for j in [-1,1]:
            box((x,j*(d/2-.09),case/2),(.152,.154,case-.05),grey,.024)
            for z in [.088,case-.088]:
                box((x,j*(d/2-.09),z),(.176,.18,.164),white,.029)
                box((x,j*(d/2-.09),z),(.185,.189,.048),yellow,.007)
        if case>1:
            box((x,y+.01,(case+.24)*.5),(.126,.041,case-.58),white,.018)
            box((x,y-.012,(case+.24)*.5),(.058,.026,case-.7),grey,.009)
            box((x,y-.03,case-.33),(.028,.014,.16),blue if t=='ice' else lime,.004)
        if case>.93:
            for side in [-1,1]:
                z=case*.5+side*(case*.25+.09)
                box((sign*(w/2-.012),0,z),(.05,d-.4,case*.5-.29),white,.023)
                if case>1.1:
                    for n in range(4):box((sign*(w/2+.014),0,z+n*.031-.048),(.015,.22,.016),black,.003)
    box((0,.02,case-.03),(w-.18,d-.04,.086),white,.023)
    for j in [-1,1]:
        box((w*.26*j,.21,case+.014),(.19,.24,.008),grey,.003)
        for i in range(6):box((w*.26*j,.125+i*.034,case+.02),(.14,.018,.006),black,.002)
    if t in ('culture','fridge','dryer','bank','serve','prep'):
        count={'culture':4,'fridge':4,'dryer':4,'prep':2,'serve':1,'bank':3}[t]
        pitch=(case-.485)/count
        for i in range(count):
            z=.397+pitch*(i+.5)
            box((0,y+.012,z),(w-.37,.08,pitch-.012),black,.02)
            if t=='culture':
                box((0,y+.01,z),(w-.413,.12,pitch-.054),grey)
                box((0,y-.066,z),(w-.48,.05,pitch*.62),black)
                for j in range(9):
                    x=(j-4)*.1
                    cyl((x,y-.11,z-.02),.013,.07,white)
                    cyl((x,y-.11,z+.022),.036,.026,yellow)
                box((0,y-.142,z),(w-.49,.007,pitch*.62),glass,0)
                box((0,y-.071,z-pitch*.42),(.29,.07,.04),metal)
            elif t=='bank':
                for j in range(5):
                    x=(j-2)*.105
                    box((x,y-.03,z),(.091,.14,pitch*.83),grey,.009)
                    box((x,y-.105,z),(.08,.024,.087),white)
                    box((x,y-.122,z+.015),(.058,.017,.034),[lime,yellow,green][i])
                    label(x,y-.12,z-.02,str(i*5+j+1).zfill(2),.026,black)
            elif t=='serve':
                lcd(0,y-.065,z+.28,1.25)
                label(0,y-.06,z+.085,"COLLECT",.061,white)
                box((0,y-.056,z-.335),(.57,.26,.058),grey)
                for a in range(2):
                    box((0,y-.08,z-.269+a*.073),(.31,.17,.069),white)
                    box((0,y-.17,z-.269+a*.073),(.105,.021,.062),yellow)
                box((0,y-.085,z+.018),(.52,.054,.026),glow)
            else:
                box((0,y-.01,z),(w-.397,.086,pitch-.025),white if t!='dryer' else grey,.018)
                box((0,y-.062,z),(min(.49,(w-.43)*.85),.04,min(.108,pitch*.52)),dark)
                box((0,y-.102,z),(.268,.063,.037),metal,.009)
                box((w*.242,y-.065,z),(.036,.022,.033),blue if t=='fridge' else lime)
        if t=='prep':
            box((-.32,-.027,.803),(1.08,.69,.045),dark)
            box((-.32,-.027,.83),(.97,.57,.029),green)
            for j in [-1,1]:
                box((.55,.199*j,.844),(.52,.34,.14),metal,.03)
                box((.55,.199*j,.911),(.48,.3,.021),black)
                box((.55,.199*j,.929),(.437,.28,.022),white)
                box((.55,.199*j,.96),(.19,.057,.042),grey)
            box((-.52,-.16,.859),(.32,.081,.022),metal,.01,(0,0,.22))
            box((-.265,-.109,.859),(.18,.04,.03),black,.01,(0,0,.22))
    if t in ('ice','ferment'):
        for x in ([0] if t=='ice' else [-.15,.15]):
            r=.25 if t=='ice' else .126
            cyl((x,y+.059,.875),r,.87,metal)
            cyl((x,y+.055,.875),r+.004,.64,blue if t=='ice' else mat((.79,.22,.014),.14,.23))
            for z in [.478,.565,1.185,1.272]:
                cyl((x,y+.059,z),r+.016,.05,dark)
                cyl((x,y+.059,z),r+.019,.015,yellow if z<.5 else metal)
            box((x,y+.04-r,.878),(.081,.04,.575),black)
            for j in range(12):
                box((x,y+.015-r,.639+j*.043),(.047,.012,.028),glow if j<8 else grey)
    if t=='cook':
        for x in [-.347,.347]:
            for z,r,height,c in [(.89,.31,.11,black),(.946,.29,.035,red),(1.12,.272,.308,metal),
                    (1.2,.28,.074,grey),(1.32,.305,.077,dark),(1.375,.284,.047,white),(1.403,.21,.024,grey)]:
                cyl((x,0,z),r,height,c)
            box((x,0,1.46),(.291,.105,.073),dark)
            box((x,0,1.491),(.245,.08,.023),yellow)
            box((x,-.298,1.3),(.132,.09,.138),yellow)
            box((x,-.343,1.31),(.094,.027,.079),black)
            lcd(x,y-.014,.603)
    if t in ('mill','recycler'):
        if t=='mill':
            cyl((0,0,.614),.24,.18,metal)
            bpy.ops.mesh.primitive_cone_add(vertices=40,radius1=.238,radius2=.393,depth=.25,location=(0,0,.793))
            bpy.context.object.data.materials.append(white)
            for z,r,c in [(.91,.415,dark),(.94,.403,yellow),(.963,.375,grey),(.977,.325,black)]:
                cyl((0,0,z),r,.023,c)
            for i in range(9):
                x=(i-4)*.067
                box((x,0,.995),(.023,2*math.sqrt(.31**2-x*x),.015),metal,.003)
        else:
            cyl((0,0,.973),.379,.37,green)
            for z in [.82,1.11,1.19]:
                cyl((0,0,z),.403,.069,dark)
                cyl((0,0,z+.022),.41,.018,metal)
            cyl((0,0,1.225),.321,.05,white)
            box((0,-.39,.984),(.263,.045,.131),black)
            label(0,-.415,.984,"RECLAIM",.05,lime)
            grill(0,y+.025,.55,12)
    return w,d,h

def render(t,size):
    w,d,h=size
    target=Vector((0,0,h*.5))
    cam=obj('review',bpy.data.cameras.new('review'),target+Vector((4.5,-8,5 if t=='bed' else 3.2)))
    cam.rotation_euler=(target-cam.location).to_track_quat('-Z','Y').to_euler()
    cam.data.type='ORTHO'
    cam.data.ortho_scale=max((w*.88+d*.49)*1.1,(h*.95+(d*.88+w*.49)*.326)*1.38)
    scene.camera=cam
    for p,en,tint in [((-3,-4,5),530,(1,.93,.84)),((3,-3,3),300,(.75,.87,1)),((1,3,4),750,(.69,.9,1))]:
        light=obj('light',bpy.data.lights.new('light','AREA'),target+Vector(p))
        light.rotation_euler=(target-light.location).to_track_quat('-Z','Y').to_euler()
        light.data.energy=en
        light.data.size=3
        light.data.color=tint
    scene.render.engine='CYCLES'
    scene.cycles.samples=10
    scene.cycles.max_bounces=4
    scene.cycles.use_denoising=True
    scene.render.film_transparent=True
    scene.render.resolution_x=1120 if t=='hydro' else 800
    scene.render.resolution_y=int(scene.render.resolution_x*.8)
    scene.render.resolution_percentage=100
    scene.render.image_settings.file_format='WEBP'
    scene.render.image_settings.color_mode='RGBA'
    scene.render.image_settings.quality=91
    scene.render.filepath=str(out/(t+'.webp'))
    bpy.ops.render.render(write_still=True)

for t in sys.argv[sys.argv.index('--')+1:]:
    random.seed(319)
    setup()
    render(t,planter(t) if t in ('hydro','tile','bed') else appliance(t))
