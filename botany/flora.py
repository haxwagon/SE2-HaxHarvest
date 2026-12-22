"""Plant sculpture library. Each part is a closed sweep, shaped in its own local frame.
A recipe records its pivot and three basis vectors in metres instead of thousands of triangles.
"""
from functools import lru_cache
from math import cos, sin, pi, sqrt, hypot, tau
from pathlib import Path
import crops
from crops import add, sub, mul, cross, dot, unit

ROWS=[row.split('|') for row in (Path(__file__).resolve().parent.parent/'catalog.js').read_text('utf8').split('const plants=\x60',1)[1].split('\x60',1)[0].splitlines()]
MEDIA={r[0]:r[3] for r in ROWS}
NAMES={r[0]:r[1] for r in ROWS}
ORIGINAL=('lettuce','tomato','wheat')
NEW=[key for key in MEDIA if key not in ORIGINAL]
GOLDEN=2.39996323
def polar(a,r,z): return (r*cos(a),r*sin(a),z)
def lerp(a,b,t):return add(a,mul(sub(b,a),t))
def spin(i):return i*GOLDEN+.54

# Round fruit, berries, tapered seed pods, roots, fluted bulbs, mushroom caps and blades.
LEAVES=('leaf','tooth','sail','strap','fern','petal','heart','curl','blade','fan')
SHAPES=LEAVES+('twig','sphere','pip','squash','pod','cap','shoe','bell','pear','berry','ring','cob','nut','rhizome','reed','vein')
@lru_cache(None)
def solid(shape,lod):
    assert shape in SHAPES
    m=crops.Mesh(lod)
    simple=shape in ('twig','pip','reed','vein')
    leaf=shape in LEAVES
    fancy=shape in ('cap','squash','ring','bell','cob','rhizome','shoe')
    n,rows=(((8,3),(6,2),(5,2),(4,2)) if simple else
            ((12,13),(8,9),(6,6),(4,4)) if leaf else
            ((24,12),(16,9),(12,6),(8,4)) if fancy else
            ((16,9),(12,7),(8,5),(6,3)))[lod]
    if shape=='pip':rows=(6,5,3,2)[lod]
    # Leaf sections run along the chord with a raised rib and a rolled rim.
    # Closed lenticular sections retain thickness under a grazing camera.
    def at(t,a):
        b=sin(pi*t)
        c,s=cos(a),sin(a)
        if leaf:
            wid=b**.66
            skew=.11*t*t
            bow=.14*b
            curl=.25
            twist=.25*t
            if shape=='tooth':
                wid*=.86+.18*sin(t*10*pi)
                twist=.36*t
            if shape=='heart':
                wid=b**.58*(1.32-.78*t)
                bow=.19*b
            if shape=='sail':
                wid=b**.48*(.62+.77*t)
                skew=.16*sin(t*5)
                curl=.46
            if shape=='strap':
                wid=b**.44
                bow=.12*sin(2*pi*t)
                twist=1.3*t
            if shape=='fern':
                wid=b**.52*(.62+.34*cos(8*pi*t))
                twist=.52*t
            if shape=='petal':
                wid=b**.55*(.5+t)
                bow=-.083*b
                curl=.28
                skew=.03*t*t
            if shape=='fan':
                wid=b**.37*(.18+1.24*t)
                bow=.072*b
                skew=.046*t*t
                curl=.12
            if shape=='curl':
                wid=b**.47*(.62+.69*t)
                bow=.28*b
                curl=.39
                twist=-.48*t
            if shape=='blade':
                wid=b**.69*(1.22-.68*t)
                bow=.19*b
                twist=.72*t
            x=wid*c
            y=wid*(.073*s+.055*s**9+curl*c*c+.10*c*sin(t*9)+.04*sin(18*t+a)*c*c)
            return (.79*(x*cos(twist)-y*sin(twist)+skew),.79*(y*cos(twist)+x*sin(twist))+bow,t)
        rad=(max(0.,4*t*(1-t)))**.5
        z=t
        if shape in ('twig','vein','reed'):
            rad=1-.42*t
            z=.03+.94*t
            if shape=='reed':rad=.78+.17*b
            if shape=='vein':rad=1-.82*t
        if shape=='pod':rad*=.72+.18*cos(t*6*pi)+.23*t
        if shape=='nut':rad*=1.04-.28*b**7
        if shape=='rhizome':rad*=1-.19*cos(t*5*pi)+.06*cos(a*4)
        if shape=='berry':rad*=(.48+.86*t)
        if shape=='pear':rad*=.98+.28*sin(t*2*pi)
        if shape=='bell':rad=rad**1.4*(.32+t*1.15)*(.93+.07*cos(a*4))
        if shape=='squash':rad=rad**.8*(1+.09*cos(6*a))
        if shape=='ring':rad*=.94+.07*cos(7*a);z=t**1.42
        if shape=='cap':
            # High, gently rolled lip over a radially fluted underside.
            rad=(sin(pi*t**.71)**.83)*(.965+.038*cos(a*5))
            z=.30*t+.70*t*t+.048*cos(a*4)*rad
        if shape=='shoe':
            rad=(sin(pi*t**.82)**.61)*(.95+.055*cos(a*6))
            z=.26*t+.74*t*t+.067*sin(a*4)*rad
        if shape=='cob':
            rad=rad**.7*(.94+.075*cos(6*a))
        return (rad*c,rad*s,z)
    rings=[]
    for j in range(rows):
        t=(j+.5)/rows if simple and shape!='pip' else (1-cos(pi*(j+1)/(rows+1)))*.5
        if shape in ('twig','vein','reed'): t=j/(rows-1)
        rings.append([at(t,tau*i/n) for i in range(n)])
    start=(0,0,0)
    end=at(1,0) if leaf else (0,0,1)
    # Each template may have a second color on ribs, stripes, or the gills.
    shades=['A']*n
    if leaf and n>=6:
        shades[n//4]='B'
    if shape in ('squash','ring','pod','cob','rhizome'):
        for i in range(0,n,max(2,n//4)):shades[i]='B'
    m.solid(rings,start,end,shades)
    if shape in ('cap','shoe'):
        for j,f in enumerate(m.f):
            if sum(m.v[k][2] for k in f)<.91:m.c[j]='B'
    return m.v,m.f,m.c

class Plant:
    def __init__(self,key,stage):
        self.key=key
        self.stage=stage
        self.parts=[]
        self.mature=stage==4
        self.phase=list(MEDIA).index(key)*1.098
    def draw(self,shape,p,q,rx,ry,color,trim=None,angle=None,detail=False,arc=0):
        z=sub(q,p)
        t=unit(z)
        # Across X runs tangential to the stem. +Y projects upwards on horizontal blades.
        x=unit(cross((0,0,1),t)) if abs(t[2])<.9999 else (1,0,0)
        y=cross(t,x)
        if angle is not None:
            x=add(mul(x,cos(angle)),mul(y,sin(angle)))
            y=cross(t,x)
        y=add(mul(y,ry),mul(z,arc))
        self.parts.append((shape,color,trim or color,detail,(p,mul(x,rx),y,z)))
    def orb(self,p,r,color,shape='sphere',trim=None,roll=0,detail=False):
        x,y,h=(r,r,r) if isinstance(r,(int,float)) else r
        self.draw(shape,add(p,(0,0,-h)),add(p,(0,0,h)),x,y,color,trim,roll,detail)
    def stem(self,p,q,r,color='Forest',detail=False,shape='twig'):
        self.draw(shape,p,q,r,r,color,None,None,detail)
        return q
    def leaf(self,p,a,reach,rise,w,shade,shape='leaf',vein=None,detail=False,roll=0):
        q=add(p,polar(a,reach,rise))
        self.draw(shape,p,q,w,w+.18*hypot(reach,rise),shade,vein or shade,roll,detail,arc=0)
        return q
    def flower(self,p,a,r,pigment,count=6,lift=.4,hub='Sun',back=False):
        # Head normal points up or outward. Petals share an angled receptacle.
        normal=unit(polar(a,1 if back else .19,.38 if back else 1))
        right=unit(cross((0,0,1),normal))
        up=cross(normal,right)
        for i in range(count):
            angle=tau*i/count+.05*sin(i*3.8)
            ray=add(mul(right,cos(angle)),mul(up,sin(angle)))
            end=add(p,add(mul(ray,r),mul(normal,lift*r*(.96+.1*sin(i)))))
            self.draw('petal',p,end,r*(.35 if count<=7 else .19),r*.38,pigment,None,None,i%2==1 and count>9)
        self.orb(add(p,mul(normal,r*.134)),r*.26,hub,'pip')

def specimen(key,stage):
    m=Plant(key,stage)
    m.orb((0,0,.012),(.037,.037,.012),'Coir')
    if stage==0:
        seed(m)
    elif MEDIA[key]=='Dark': cultures(m)
    elif stage==1: sprout(m)
    elif key in GRAINS: grains(m)
    elif key in ROOTS: roots(m)
    elif key in ROSETTES: foliage(m)
    elif key in PULSES: legumes(m)
    elif key in ORCHARD: orchard(m)
    elif key in VINES: vines(m)
    elif key in BLOOMS: blooms(m)
    elif key in PEARLS: pearls(m)
    else:raise ValueError(key)
    return m

def seed(m):
    key=m.key
    i=list(MEDIA).index(key)
    if MEDIA[key]=='Dark':
        # A small inoculated cake with recessed pellets is visible before the bloom.
        m.orb((0,0,.024),(.068,.059,.018),'Bronze','ring','Coir')
        for j in range(3+i%3):
            m.orb(polar(m.phase+spin(j),.023,.041),(.008,.012,.006),
                  ('Pearl','Grain','Lilac','Amber')[i%4],'pip',roll=j*2)
    else:
        count=1+i%3
        for j in range(count):
            p=polar(m.phase+tau*j/count,.012 if count>1 else 0,.027)
            m.orb(p,(.008+i%5*.001,.006,.004+i%4*.001),
                ('Pith','Grain','Amber','Pearl','Straw')[i%5],('pip','nut','berry')[i%3],roll=m.phase+j)

def sprout(m):
    i=list(MEDIA).index(m.key)
    hue='Mint' if MEDIA[m.key]=='Orbit' else 'Leaf'
    tip='Aqua' if MEDIA[m.key]=='Orbit' else 'Heart'
    a=m.phase
    q=m.stem((0,0,.014),polar(a,.005,.056+.006*(i%5)),.004,hue)
    if m.key in GRAINS or m.key in ('onion','garlic','chive','ginger'):
        for j in range(3+i%3):
            m.leaf((0,0,.02),a+spin(j),.034+j*.008,.128-.017*j,.009+.002*(i%3),tip if j==0 else hue,'blade')
    else:
        for j in range(2):
            m.leaf(q,a+j*pi,.045+.004*(i%4),.012+j*.01,.018+.003*(i%3),hue,'leaf',tip)
        m.leaf(q,a+1.75,.022,.042+.004*(i%3),.013,tip,('strap','tooth','curl')[i%3])

def cultures(m):
    kind=m.key
    s=(0,.19,.49,.76,1.)[m.stage]
    m.orb((0,0,.027),(.078+.036*s,.075+.029*s,.022),'Bronze','ring','Coir')
    if kind in ('fungus','oyster'):
        oyster=kind=='oyster'
        for j in range(3+2*m.stage):
            a=spin(j)+m.phase
            reach=(.038+.074*(j/11)**.5)*s
            h=(.28 if oyster else .237)*s*(1-j*.045)+.033
            foot=polar(a,.036,.038)
            neck=m.stem(foot,polar(a,reach*.72,h*.64+.021),.020*s+.006,'Pearl')
            p=m.stem(neck,polar(a,reach,h),.015*s+.004,'Pearl')
            r=(.077 if oyster else .064)*(.84+.15*cos(j*3))*(.15+.85*s)
            q=add(p,polar(a,(.037 if oyster else .012)*s,r*(.7 if oyster else 1.2)))
            shade=('Moon' if j%3 else 'Pearl') if oyster else ('Amber' if m.mature else 'Bronze')
            m.draw('shoe' if oyster else 'cap',add(p,(0,0,-r*.28)),q,
                r,r*(.75 if oyster else 1),shade,'Pearl')
            if not oyster and m.stage>2:
                for k in range(3):
                    m.orb(add(q,polar(spin(k),r*.27,-r*.066)),r*.066,'Grain','pip',detail=True)
    else:
        amber=kind=='miso'
        # Koji grows in tessellated amber rosettes. Starter develops a
        # pale rising dome with a visible network of fermentation bubbles.
        if not amber:
            m.orb((0,0,.043+.067*s),(.069+.081*s,.061+.075*s,.028+.075*s),'Pearl','ring','Grain')
        for i in range(4+m.stage*6):
            a=spin(i)+m.phase
            t=sqrt((i+.2)/(4+m.stage*6))
            h=(.036+.148*s*(1-t*t)) if not amber else (.039+.045*s*(1-t*t))
            p=polar(a,t*(.076+.068*s),h)
            r=(.016+.020*s)*(.82+.17*sin(i*5))
            if amber:
                m.orb(p,(r,r*.83,r*1.29),'Straw' if i%3 else 'Amber','nut',roll=a)
                for k in range(3 if m.stage>=3 else 1):
                    m.orb(add(p,polar(spin(k),r*.35,r*1.17)),r*.29,'Pearl','pip',detail=k>0)
            else:
                m.orb(p,r*1.18,('Grain' if i%4==0 else 'Pearl'),'sphere')
                m.orb(add(p,(0,0,r*1.04)),(r*.4,r*.4,r*.17),'Bronze','pip',detail=True)

def world(frame,p):
    origin,x,y,z=frame
    return add(add(origin,mul(x,p[0])),add(mul(y,p[1]),mul(z,p[2])))

@lru_cache(None)
def assembly(key,stage):
    # Consistent fit at all LODs. Fit a species once from the detailed mesh,
    # leaving a small allowance for recording matrix elements as signed shorts.
    plant=specimen(key,stage)
    rmax,zmax=(.185,.388) if MEDIA[key]=='Dark' else (.268,.768)
    radius=0
    top=0
    low=0
    for shape,_,_,_,frame in plant.parts:
        for v in solid(shape,1)[0]:
            x,y,z=world(frame,v)
            radius=max(radius,hypot(x,y))
            top=max(top,z)
            low=min(low,z)
    scale=min(1.,rmax/radius, zmax/(top-low))
    def convert(frame):
        basis=[mul(v,scale) for v in frame]
        basis[0]=add(basis[0],(0,0,-low*scale))
        return tuple(basis)
    return [(shape,body,trim,detail,convert(frame)) for shape,body,trim,detail,frame in plant.parts]

def make(key,stage,lod):
    v=[];f=[];c=[]
    parts=assembly(key,stage)
    # On the densest studio models, budget finer tessellation first to
    # the largest forms. The two runtime LODs use fixed shared templates.
    fine=set()
    if lod==0:
        budget=21500-sum(len(solid(shape,1)[1]) for shape,*_ in parts)
        for i in sorted(range(len(parts)),key=lambda i: -sum(hypot(*axis)**2 for axis in parts[i][-1][1:])):
            shape=parts[i][0]
            cost=len(solid(shape,0)[1])-len(solid(shape,1)[1])
            if cost<=budget:
                fine.add(i)
                budget-=cost
    for i,(shape,body,trim,detail,frame) in enumerate(parts):
        if lod>=3 and detail:continue
        vs,fs,cs=solid(shape,1 if lod==0 and i not in fine else lod)
        offset=len(v)
        v.extend(world(frame,p) for p in vs)
        f.extend((i+offset,j+offset,k+offset) for i,j,k in fs)
        c.extend(body if t=='A' else trim for t in cs)
    return v,f,c

GRAINS=('rice','corn','barley','rye','oats','sesame')
ROOTS=('potato','carrot','onion','beet','garlic','ginger','yam','radish','peanut')
ROSETTES=('basil','mint','spinach','cabbage','kelp','cilantro','tea','chive','lace')
PULSES=('soy','pea','chickpea','lentil','vanilla')
ORCHARD=('apple','coffee','berry','lemon','cocoa','comet')
VINES=('pepper','squash','cucumber','sky','pear','star','strawberry')
BLOOMS=('sunflower','saffron','azure')
PEARLS=('spirulina','cloud','pearl','veil')

def grains(m):
    key=m.key
    count,high,shade={
        'corn':(1,.595,'Sun'), 'rice':(6,.431,'Pearl'),
        'rye':(5,.564,'Amber'),'oats':(5,.502,'Grain'),
        'barley':(4,.452,'Straw'),'sesame':(3,.551,'Bronze')}[key]
    s=(0,0,.55,.86,1)[m.stage]
    if not m.mature:shade='Heart'
    for i in range(count):
        a=m.phase+spin(i)
        reach=(.038 if key=='corn' else .066+.061*sin(i*3.62)**2)*s
        top=high*s*(.89+.11*cos(i*2))
        def q(t):return polar(a,reach*t**1.55,.018+t*top)
        hue='Straw' if m.mature and key not in ('corn','sesame') else 'Leaf'
        m.stem(q(0),q(.52),(.020 if key=='corn' else .006)*s,hue)
        m.stem(q(.52),q(1),(.016 if key=='corn' else .004)*s,hue)
        if key=='corn':
            for k in range(11):
                t=.17+.077*k
                side=k*pi+.7+.21*cos(k)
                anchor=q(t)
                mid=add(anchor,polar(side,.111*s,(.144+.033*t)*s))
                tip=add(mid,polar(side+.16,.113*s,(t*.16-.103)*s))
                m.draw('blade',anchor,tip,.063*s,.133*s,'Leaf' if k%2 else 'Forest','Heart')
            if m.stage>2:
                for j in range(2):
                    b=.95+pi*j
                    root=q(.37+j*.16)
                    cap=add(root,polar(b,.091,.147))
                    m.draw('cob',root,cap,.044,.044,shade,'Grain' if m.mature else 'Leaf')
                    m.leaf(root,b+.35,.124,.075,.049,'Heart','curl')
                    m.leaf(root,b-.45,.12,.11,.04,'Leaf','curl')
                    for k in range(4):
                        m.stem(cap,add(cap,polar(spin(k),.021,.043+.01*cos(k))),.0016,'Amber',True)
                for j in range(9):
                    m.stem(q(1),add(q(1),polar(spin(j),j*.009,.114-.009*j)),.004,hue)
            continue
        for k in range(4 if key=='sesame' else 3):
            p=q(.18+k*.20)
            b=a+k*pi+.92
            m.leaf(p,b,(.104+.018*k)*s,(.08+.032*k)*s,(.046 if key=='sesame' else .013)*s,hue,
                   'tooth' if key=='sesame' else 'blade','Pith')
        if m.stage==2:continue
        if key in ('rye','barley'):
            spike=add(q(1),polar(a,.056 if key=='rye' else .103,.139 if key=='rye' else .081))
            m.stem(q(1),spike,.006,hue)
            for j in range(12):
                t=j/13
                p=lerp(q(1),spike,t)
                tip=add(p,polar(a+j*2.84,.012,.033))
                m.draw('pip',p,tip,.009,.007,'Grain' if key=='barley' and m.mature and j%2 else shade)
                if key=='barley' or j%2==0:
                    m.stem(tip,add(tip,polar(a,.064 if key=='barley' else .025,.047)),.0018,'Grain',True,'vein')
        elif key=='sesame':
            for j in range(6):
                p=q(.54+.066*j)
                tip=add(p,polar(a+spin(j),.031,.068))
                m.draw('pod',p,tip,.014,.015,shade,'Grain')
            m.flower(q(1),a,.035,'Soft',5,1.18)
        else:
            # Oat spikelets hang from separate pedicels. Rice has a curved drooping panicle.
            rice=key=='rice'
            branch=add(q(1),polar(a,.031,.085))
            ridge=add(branch,polar(a,.076,.018 if rice else .048))
            m.stem(q(1),branch,.004,hue)
            m.stem(branch,ridge,.003,hue)
            for j in range(6):
                u=lerp(branch,ridge,j/5)
                tip=add(u,polar(a+j*2.53,.031 if rice else .058,-.034-.016*sin(j)))
                m.stem(u,tip,.0023,hue)
                m.draw('pip',tip,add(tip,(0,0,-.033)),.008 if rice else .013,.009,shade)
                if rice:m.orb(lerp(u,tip,.55),(.006,.007,.016),'Grain','pip',detail=True)

def roots(m):
    key=m.key
    skin,root,profile,tint,leaf,stems,h={
        'potato':('Bronze','nut','leaf','Leaf','Forest',7,.356),
        'carrot':('Ember','bell','fern','Leaf','Heart',7,.292),
        'onion':('Amber','ring','reed','Mint','Tea',10,.366),
        'beet':('Wine','ring','sail','Forest','Ruby',9,.29),
        'garlic':('Pearl','ring','blade','Mint','Tea',8,.338),
        'ginger':('Straw','rhizome','blade','Forest','Leaf',5,.468),
        'yam':('Amber','pear','heart','Tea','Leaf',9,.236),
        'radish':('Ruby','sphere','tooth','Leaf','Pearl',8,.212),
        'peanut':('Bronze','nut','leaf','Mint','Leaf',6,.236)
    }[key]
    scale=(0,0,.52,.79,1)[m.stage]
    bulb=(0,0,.22,.60,1)[m.stage]
    count={'garlic':7,'onion':3,'ginger':6,'peanut':6,'potato':4,'yam':3}.get(key,1)
    collar=0
    for i in range(count):
        a=spin(i)+m.phase
        radius={'garlic':.031,'onion':.061,'peanut':.032,'ginger':.035,'potato':.057,'yam':.064}.get(key,.074)
        radius*=bulb*(1-.04*i)
        d=0 if count==1 else bulb*(.041 if key=='garlic' else .073)
        height=radius*({'carrot':.81,'yam':.74,'ginger':.65}.get(key,.93))
        bottom=polar(a,d,.006)
        top=polar(a,d*.82,.026+height)
        m.draw(root,bottom,top,radius,radius*(.78 if count>1 else 1),skin,
               'Grain' if key in ('ginger','garlic','onion') else 'Bronze')
        collar=max(collar,top[2]-.019)
        if count>1:
            m.stem((0,0,.026),top,.008*scale,skin)
    for i in range(stems):
        a=spin(i)+m.phase
        origin=(0,0,max(.021,collar))
        height=h*scale*(.68+.32*cos(i*2.47)**2)
        reach=scale*(.078+.099*sin(i*1.67)**2)
        q=add(origin,polar(a,reach,height))
        if key=='onion':
            m.stem(origin,q,.014*scale,tint if i%2 else leaf,shape='reed')
            if m.mature and i==0:m.orb(q,(.027,.027,.045),'Pearl','berry')
            continue
        if key=='garlic':
            m.leaf(origin,a,reach,height,.024*scale,tint,'blade',leaf)
            if i==2 and m.stage==4:
                p=m.stem(origin,add(q,(0,0,.097)),.006,leaf)
                m.flower(p,a,.047,'Pearl',8,.65,'Lilac')
            continue
        branch=lerp(origin,q,.6 if key in ('beet','yam','radish') else 1)
        m.stem(origin,branch,.007 if key!='ginger' else .011,leaf)
        if key in ('potato','peanut','carrot','ginger'):
            for k in range(6 if key=='carrot' else 4):
                p=lerp(origin,branch,.24+k*(.124 if key=='carrot' else .179))
                angle=a+(-1)**k*1.35
                m.leaf(p,angle,(.118 if key=='ginger' else .076)*scale,.064*scale,
                       (.029 if key=='carrot' else .038)*scale,tint,profile,leaf)
            if key in ('peanut','potato') and m.stage==3 and i%2==0:
                m.flower(q,a,.034,'Sun' if key=='peanut' else 'Lilac',5)
        m.leaf(branch,a,.093*scale,.116*scale,(.104 if key in ('beet','yam','radish') else .046)*scale,
               tint if i%3 else 'Leaf',profile,leaf)

def foliage(m):
    key=m.key
    profile,n,green,young,reach,height,w={
      'basil':('heart',13,'Leaf','Heart',.126,.39,.065),
      'mint':('tooth',16,'Tea','Mint',.095,.327,.065),
      'spinach':('sail',18,'Tea','Leaf',.229,.274,.099),
      'cabbage':('curl',25,'Mint','Pith',.241,.284,.146),
      'kelp':('strap',13,'Lagoon','Mint',.168,.581,.053),
      'cilantro':('fern',12,'Forest','Heart',.151,.267,.053),
      'tea':('tooth',14,'Tea','Leaf',.132,.503,.044),
      'chive':('reed',23,'Forest','Mint',.140,.375,.008),
      'lace':('fern',14,'Aqua','Moon',.203,.448,.066)
    }[key]
    scale=(0,0,.42,.72,1)[m.stage]
    count=round(n*(.53+.47*scale))
    origin=(0,0,.023)
    if key=='cabbage':
        # A compact layered core cupped by broader outer leaves.
        m.orb((0,0,.027+.107*scale),(.132*scale,.132*scale,.117*scale),young,'ring','Leaf')
    for i in range(count):
        a=spin(i)+m.phase
        age=1-i/count
        shade=green if age>.34 else young
        if key in ('tea','mint','basil'):
            j=i%3
            d=i//3
            angle=m.phase+j*tau/3
            p=polar(angle,(.031+.059*j)*scale,.023+(1-j*.144)*height*scale)
            if d==0:m.stem(origin,p,.011*scale,green)
            node=lerp(origin,p,min(1,.31+.165*d))
            for k in range(2):
                m.leaf(node,angle+d*1.57+k*pi,reach*scale*(1-.066*d),(.065+.006*d)*scale,
                       w*scale,shade,profile,young)
            if d==0 and m.stage>2:
                if key=='tea':m.flower(p,angle,.034,'Pearl',6)
                else:
                    tip=m.stem(p,add(p,(0,0,.089)),.003,young)
                    for k in range(6):
                        m.orb(add(lerp(p,tip,k/5),polar(spin(k),.009,0)),.012,
                            'Lilac' if key=='mint' else 'Pearl','pip')
            continue
        radial=reach*scale*(.29+.73*age)
        rise=height*scale*(1-.48*age+.074*cos(i*6.7))
        if key=='chive':
            p=m.stem(origin,polar(a,radial,rise+.031),w*scale,shade,shape='reed')
            if i in (2,6,19) and m.stage>2:
                for j in range(9):
                    tip=add(p,polar(spin(j),.032,.023+.016*sin(j)))
                    m.draw('pip',p,tip,.011,.011,'Lilac' if j%2 else 'Soft')
        elif key=='cilantro':
            p=m.stem(origin,polar(a,radial,rise),.004,green)
            for k in range(3):
                m.leaf(p,a+(k-1)*1.13,.082*scale,.057*scale,w*scale,shade,profile,young)
        elif key=='lace':
            p=m.leaf(origin,a,radial,rise,w*scale,shade,'strap',young)
            for k in range(4):
                m.leaf(lerp(origin,p,.29+k*.18),a+(-1)**k*1.39,.083*scale,.07*scale,
                       w*.49*scale,young,profile,green,detail=k%2==1)
        else:
            p=m.leaf(origin,a,radial,rise,w*scale,shade,profile,young,roll=.29*sin(i))
            if key=='kelp' and m.stage>=3:
                m.orb(lerp(origin,p,.77),(.016,.016,.029),'Heart','berry')
            if key=='cabbage' and age<.5:
                m.leaf((0,0,.15*scale),a,.055*scale,.137*scale,.097*scale,young,profile,'Pearl')

def legumes(m):
    key=m.key
    n,h,ry,bean,profile,green,flower={
        'soy':(4,.401,.068,'Heart','leaf','Forest','Lilac'),
        'pea':(3,.598,.101,'Leaf','heart','Mint','Pearl'),
        'chickpea':(5,.339,.054,'Straw','tooth','Leaf','Soft'),
        'lentil':(4,.288,.046,'Ember','fern','Tea','Pearl'),
        'vanilla':(3,.673,.126,'Bark','sail','Mint','Grain')
    }[key]
    s=(0,0,.49,.81,1.)[m.stage]
    for i in range(n):
        a=m.phase+spin(i)
        pts=[(0,0,.018)]
        for j in range(1,5):
            q=polar(a+.31*sin(j*2),(.044+.084*j/4)*s,.023+h*(1-.091*i)*s*j/4)
            pts.append(q)
            m.stem(pts[-2],q,.007*s,green)
            for sign in (-1,1):
                m.leaf(q,a+sign*1.4,.103*s,(.083-.009*j)*s,
                       (.032 if key in ('lentil','chickpea') else .051)*s,
                       green if j<4 else 'Heart',profile,'Leaf',detail=sign<0 and j==2)
            if j==4 and key in ('pea','vanilla'):
                # A spiral tendril anchored at the top node.
                last=q
                for k in range(9):
                    point=add(q,polar(a+k*.83,.024-.0013*k,.006*k))
                    m.stem(last,point,.0026,'Heart',detail=True)
                    last=point
            if m.stage<3 or j<2: continue
            if m.stage==3 and j==4:
                m.flower(q,a,.048,flower,5,.51,'Sun',True)
                continue
            ped=add(q,polar(a,.043,.018))
            m.stem(q,ped,.004,green)
            for k in range(2 if key in ('lentil','soy') else 1):
                r=ry*(.68 if m.stage==3 else 1)
                down=add(ped,polar(a+k*2,.039,-r))
                width=.012 if key=='vanilla' else .023
                m.draw('pod' if key!='chickpea' else 'pear',ped,down,width,width*.76,
                       bean if m.mature else 'Heart','Pith' if key!='vanilla' else 'Bronze')
                if key=='pea' and m.mature:
                    for j2 in range(4):
                        m.orb(lerp(ped,down,.15+j2*.225),.017,'Heart','pip',detail=True)

def orchard(m):
    key=m.key
    high,n,profile,hue,skin,shape,radius={
        'apple':(.566,7,'heart','Forest','Ruby','ring',.057),
        'lemon':(.494,8,'leaf','Tea','Sun','nut',.045),
        'coffee':(.46,9,'sail','Tea','Fruit','berry',.019),
        'berry':(.334,8,'tooth','Forest','Plum','sphere',.029),
        'cocoa':(.579,7,'sail','Tea','Amber','cob',.056),
        'comet':(.577,6,'strap','Lagoon','Plum','pear',.042),
    }[key]
    s=(0,0,.53,.83,1.)[m.stage]
    bark='Mint' if key=='comet' else 'Bark'
    origin=(0,0,.016)
    trunk=m.stem(origin,polar(m.phase,.018,.023+high*s),.019*s,bark)
    for i in range(n):
        a=spin(i)+m.phase
        root=lerp(origin,trunk,.345+.52*i/n if key=='cocoa' else .18+.7*i/n)
        tip=add(root,polar(a,(.178-.057*i/n)*s,(.111+.037*sin(i))*s))
        node=add(lerp(root,tip,.53),(0,0,-.024*s))
        m.stem(root,node,.009*s,bark)
        m.stem(node,tip,.007*s,bark)
        for j in range(5):
            along=j*.25
            p=lerp(node,tip,along)
            m.leaf(p,a+(1.37*(-1)**j if j<4 else 0),(.086 if j<4 else .104)*s,
                   (.049+.061*along)*s,(.061 if key in ('cocoa','apple') else .041)*s,hue if j<4 else 'Leaf',
                   profile,'Mint' if key=='comet' else 'Leaf',detail=j==1)
        if m.stage<3:continue
        if m.stage==3 and i%2:
            m.flower(tip,a,.036,'Soft' if key=='apple' else 'Pearl',5,.34,'Sun',True)
            continue
        for j in range(5 if key in ('coffee','berry') else 1):
            r=radius*(1 if m.mature else .57)*(.94+.085*cos(i+j))
            anchor=lerp(node,tip,.6+.33*sin(j*2)) if key!='cocoa' else lerp(root,node,.4)
            down=(.066 if key=='comet' else .018)+.039*(j%2)
            end=add(anchor,polar(a+spin(j),.031,-down))
            m.stem(anchor,end,.0037,bark)
            tall=r*({'lemon':1.34,'cocoa':1.87,'comet':1.29}.get(key,1.0))
            fruit=add(end,(0,0,-tall*.79))
            m.orb(fruit,(r,r,tall),skin if m.mature else 'Heart',shape,
                  'Ember' if key=='cocoa' else skin,roll=a)
            if key in ('apple','lemon','comet'):
                m.leaf(end,a,.049,.005,.02,'Leaf')
            if key=='berry':
                m.orb(add(fruit,(0,0,-tall*.95)),(.009,.009,.004),'Indigo','pip',detail=True)

def vines(m):
    key=m.key
    height,shape,shade,profile,leaf,radius,aspect={
        'pepper':(.403,'bell','Fruit','leaf','Forest',.032,2.08),
        'squash':(.25,'squash','Ember','heart','Leaf',.093,.77),
        'cucumber':(.554,'cob','Forest','tooth','Leaf',.041,2.17),
        'sky':(.494,'sphere','Aqua','strap','Lagoon',.097,.97),
        'pear':(.575,'pear','Heart','leaf','Mint',.069,1.42),
        'star':(.352,'bell','Plum','tooth','Tea',.032,1.59),
        'strawberry':(.208,'berry','Ruby','tooth','Forest',.044,1.17),
    }[key]
    s=(0,0,.49,.84,1.)[m.stage]
    for i in range(4 if key in ('squash','sky','pear') else 7):
        a=spin(i)+m.phase
        root=(0,0,.026)
        prev=root
        h=(.83+.17*cos(i*3))*height*s
        for j in range(4):
            q=polar(a+.25*sin(j*(1+i)),(.022+.044*j)*s,.026+h*((j+1)*.25)**.7)
            m.stem(prev,q,.009*s,leaf)
            for k in range(2 if j==3 or key=='strawberry' else 1):
                m.leaf(q,a+1.25*(-1)**(j+k),(.102 if j==3 else .126)*s,(.039+.016*j)*s,
                       (.081 if key in ('squash','sky') else .055)*s,leaf if j<3 else 'Leaf',profile,
                       'Mint' if key in ('star','pear','sky') else 'Heart',detail=k>0)
            prev=q
        if m.stage<3:continue
        if (m.stage==3 and i%2==0) or (key=='strawberry' and i==5):
            m.flower(q,a,.042,'Sun' if key in ('cucumber','squash') else 'Pearl',5,.6,'Straw',True)
            continue
        r=radius*(1 if m.mature else .58)
        top=m.stem(q,add(q,polar(a,.048,-.024)),.006,leaf)
        centre=add(top,(0,0,-r*aspect*.91))
        m.orb(centre,(r,r,r*aspect),shade if m.mature else 'Heart',shape,
              'Straw' if key=='squash' else 'Leaf',roll=a)
        for j in range(5):
            m.leaf(top,a+1.257*j,r*.57,-.021,.012,leaf,'blade',detail=j%2>0)
        if key=='strawberry':
            for k in range(10):
                d=(k%3-1)*.43
                p=add(centre,polar(spin(k),r*sqrt(1-d*d)*(.92+.39*d),r*aspect*d))
                m.orb(p,.0037,'Grain','pip',detail=True)
        elif key=='star':
            m.flower(add(centre,(0,0,-r*aspect*.93)),a,.024,'Sun',5,.03,'Ember')
        elif key in ('pear','sky'):
            # Tension strands cradle the fragile orbital fruit.
            for j in range(5):
                apex=add(centre,(0,0,-r*aspect))
                side=add(centre,polar(a+j*tau/5,r*1.21,-r*.19))
                m.stem(top,side,.002,'Moon',detail=True)
                m.stem(side,apex,.002,'Moon',detail=True)

def blooms(m):
    key=m.key
    sunflower=key=='sunflower'
    count,high,size,hue,floret,n={
        'sunflower':(2,.561,.117,'Leaf','Sun',19),
        'saffron':(8,.255,.062,'Tea','Lilac',6),
        'azure':(6,.386,.078,'Lagoon','Cornflower',8)
    }[key]
    s=(0,0,.46,.81,1.)[m.stage]
    for j in range(count):
        a=spin(j)+m.phase
        h=(.85+.15*cos(j*2.632))*high*s
        foot=(0,0,.018)
        apex=polar(a,(.084 if sunflower else .156)*s,.018+h)
        m.stem(foot,apex,(.015 if sunflower else .006)*s,hue)
        for i in range(8 if sunflower else 3):
            p=lerp(foot,apex,.12+.57*i/(8 if sunflower else 3))
            angle=a+spin(i)
            m.leaf(p,angle,(.16 if sunflower else .102)*s,.102*s,
                   (.093 if sunflower else .022)*s,hue,'heart' if sunflower else 'blade','Leaf')
        if m.stage==2:continue
        if m.stage==3:
            m.orb(apex,(size*.38,size*.38,size*.51),floret,'ring',hue)
            for k in range(4):m.leaf(apex,spin(k),.031,.04,.019,hue)
            continue
        m.flower(apex,a,size,floret,n,.06 if sunflower else .93,'Bronze' if sunflower else 'Sun',sunflower)
        if sunflower:
            normal=unit(polar(a,1,.38))
            pivot=add(apex,mul(normal,.014))
            m.draw('sphere',apex,add(pivot,mul(normal,.025)),.061,.061,'Bark')
            for i in range(27):
                angle=spin(i)
                r=.054*sqrt((i+1)/27)
                p=add(add(apex,mul(normal,.037-.012*r/.054)),polar(a+pi/2,r*cos(angle),r*sin(angle)))
                m.orb(p,.006,'Bronze' if i%2 else 'Amber','pip',detail=True)
        if key=='saffron':
            for k in range(3):
                t=m.stem(apex,add(apex,polar(spin(k),.026,.083)),.0037,'Ember',shape='reed')
                m.orb(t,(.005,.005,.011),'Sun','pip')
        if key=='azure':
            for k in range(5):
                p=add(apex,polar(spin(k),.031,.034))
                m.orb(p,(.011,.011,.02),'Moon','pip',detail=k%2==0)

def pearls(m):
    key=m.key
    bead,skin,accent,n={
        'spirulina':(.036,'Mint','Aqua',5),
        'cloud':(.048,'Moon','Pearl',7),
        'pearl':(.037,'Pearl','Lilac',8),
        'veil':(.073,'Soft','Moon',6)
    }[key]
    s=(0,0,.47,.77,1)[m.stage]
    for i in range(n):
        a=spin(i)+m.phase
        h=(.29+.191*cos(i*2.9)**2)*s
        prev=(0,0,.017)
        for j in range(5):
            b=a+.38*j
            q=polar(b,(.069+.025*j)*s,.023+h*(j+1)*.2)
            m.stem(prev,q,.004*s+.001,'Aqua' if key!='veil' else 'Pearl')
            if key=='spirulina':
                m.orb(q,bead*s*(.79+.21*cos(j)),skin if j%2 else accent)
                if j>1:m.leaf(q,b,.059*s,.093*s,.026*s,'Lagoon','strap','Mint')
            elif j==1:
                m.leaf(q,a,.089*s,.135*s,.052*s,'Mint','strap',accent)
            prev=q
        if key=='veil':
            r=bead*s
            m.draw('cap',add(q,(0,0,-.011)),add(q,(0,0,r)),r,r,'Lilac' if m.stage<4 else skin,accent)
            for j in range(6):
                p=add(q,polar(spin(j),r*.76,.008))
                m.leaf(p,spin(j),.011,-.136*s,.016,accent,'strap','Lilac',detail=j%2>0)
        else:
            for j in range(2+m.stage):
                d=bead*s
                p=add(q,polar(spin(j),d,.71*d*sin(j*2)))
                if key=='pearl':
                    m.stem(q,p,.002,'Lilac')
                    m.orb(p,d*.65,skin if m.mature else 'Moon')
                elif key=='cloud':
                    m.orb(p,(d*.84,d*.75,d),skin if j%2 else accent,'nut')
                else:
                    m.orb(p,d*.48,'Heart' if m.mature else accent,'pip')
