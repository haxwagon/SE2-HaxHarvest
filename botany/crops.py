"""Deterministic HaxHarvest botanical mesh library. Local metres, Z up, origin on the growing surface."""
import math
from math import pi, sin, cos, sqrt
from random import Random

COLORS = {
    "Coir": "754425", "Pith": "CCD967", "Forest": "397927", "Leaf": "71AF34",
    "Heart": "B4D942", "Fruit": "DF3518", "Straw": "E5AE41", "Grain": "F9D883",
    "Bark":"563729", "Pearl":"F6EACC", "Plum":"643983", "Ruby":"B6244C", "Indigo":"39396A",
    "Amber":"B16526", "Sun":"F9C519", "Ember":"F37519", "Wine":"6E223F", "Tea":"165741",
    "Mint":"4EAE79", "Aqua":"5EDFC5", "Lagoon":"15788C", "Cornflower":"3076CA", "Lilac":"AF83E5",
    "Soft":"F8A6AF", "Moon":"BDEDED", "Bronze":"997253"
}
STAGES = ("Seed", "Sprout", "Growth", "Set", "Harvest")


def add(a,b): return tuple(i+j for i,j in zip(a,b))
def sub(a,b): return tuple(i-j for i,j in zip(a,b))
def mul(a,c): return tuple(i*c for i in a)
def dot(a,b): return sum(i*j for i,j in zip(a,b))
def cross(a,b):
    x,y,z=a; u,v,w=b
    return y*w-z*v, z*u-x*w, x*v-y*u

def unit(a):
    n=sqrt(dot(a,a))
    if n<1e-14: raise ValueError(f'Zero normal {a}')
    return mul(a,1/n)


def normals(verts,faces):
    ns=[(0.,0.,0.)]*len(verts)
    for i,j,k in faces:
        a,b,c=verts[i],verts[j],verts[k]
        n=cross(sub(b,a),sub(c,a))
        for h in (i,j,k): ns[h]=add(ns[h],n)
    return list(map(unit,ns))


class Mesh:
    def __init__(self,lod):
        self.v=[]; self.f=[]; self.c=[]; self.lod=lod

    def solid(self,rings,start,end,material):
        """Closed, consistently wound sweeps. One shared vertex at each true tip."""
        first=len(self.v)
        width=len(rings[0])
        self.v.append(start)
        for ring in rings:
            assert len(ring)==width
            self.v.extend(ring)
        last=len(self.v)
        self.v.append(end)
        faces=[]; colors=[]
        def tri(a,b,c,col):
            faces.append((a,b,c)); colors.append(col)
        for j in range(width):
            k=(j+1)%width
            shade=material[j] if isinstance(material,list) else material
            tri(first,first+1+k,first+1+j,shade)
            for t in range(len(rings)-1):
                base=first+1+t*width
                a,b=base+j,base+k
                tri(a,b,b+width,shade)
                tri(a,b+width,a+width,shade)
            tri(last,last-width+j,last-width+k,shade)
        volume=sum(dot(self.v[i],cross(self.v[j],self.v[k])) for i,j,k in faces)
        if volume<0: faces=[(a,c,b) for a,b,c in faces]
        self.f.extend(faces); self.c.extend(colors)

    def berry(self,p,r,material,n=10,tilt=0):
        def pos(t,a):
            x,y,z=r[0]*cos(t)*cos(a),r[1]*cos(t)*sin(a),r[2]*sin(t)
            return add(p,(cos(tilt)*x-sin(tilt)*y,sin(tilt)*x+cos(tilt)*y,z))
        slices=max(3,n//2)
        self.solid([[pos(pi*(t/slices-.5),2*pi*j/n) for j in range(n)] for t in range(1,slices)],
                   pos(-pi/2,0),pos(pi/2,0),material)

    def stem(self,points,radii,material,n=6):
        tangent=unit(sub(points[-1],points[0]))
        left=unit(cross(tangent,(1,0,0) if abs(tangent[0])<.9 else (0,1,0)))
        back=cross(tangent,left)
        rings=[[add(p,add(mul(left,r*cos(2*pi*i/n)),mul(back,r*sin(2*pi*i/n)))) for i in range(n)] for p,r in zip(points,radii)]
        self.solid(rings,sub(points[0],mul(tangent,radii[0]*.5)),add(points[-1],mul(tangent,radii[-1]*.5)),material)

    def leaf(self,root,yaw,length,reach,width,bow,pitch,color,seed,serrated=1.):
        # The centreline is an arc from an upright petiole to a flared blade.
        # A double curvature, asymmetrical margin and midrib are actual geometry.
        rng=Random(seed)
        skew=rng.uniform(-.12,.12)
        phase=rng.uniform(-pi,pi)
        rows,cols=((18,8),(10,4),(6,2),(4,2))[self.lod]
        if (serrated==1.25 or serrated==.2 or serrated==0) and length<.195: rows,cols=((9,4),(6,2),(4,2),(3,2))[self.lod]
        along=(cos(yaw),sin(yaw),0); across=(-sin(yaw),cos(yaw),0)
        def at(t,u,side):
            theta=pitch-bow*t
            arc=length/bow
            f=arc*(sin(pitch)-sin(theta))+reach
            z=arc*(cos(theta)-cos(pitch))
            ripple=sin(t*31+phase+u*.9)+.48*sin(t*56+u*3)
            half=width*(sin(pi*t)**.56)*(.29+1.36*t)
            edge=abs(u)
            y=half*u*(1+serrated*.065*ripple*edge**3)+skew*t*t*length
            rib=(1-edge)**5*half*.072
            camber=half*(.37*edge**2+.12*u*sin(t*7+phase)+serrated*.085*ripple*edge**3)
            thickness=length*.004+rib
            out=camber+side*thickness
            return add(root,add(mul(along,f-out*sin(theta)),add(mul(across,y),(0,0,z+out*cos(theta)))))
        coords=[-1+2*i/cols for i in range(cols+1)]
        if cols>=4:
            coords[cols//2-1]=-0.072; coords[cols//2+1]=.072
        rings=[]
        for i in range(1,rows+1):
            t=.5-.5*cos(pi*i/(rows+1))
            rings.append([at(t,u,1) for u in coords]+[at(t,u,-1) for u in reversed(coords)])
        shades=[color]*len(rings[0])
        if self.lod<=1 and cols>=4:
            shades[cols//2-1]=shades[cols//2]="Heart" if color!="Heart" else "Pith"
        self.solid(rings,at(0,0,0),at(1,0,0),shades)


def lettuce(m,stage):
    rng=Random(41)
    # A small plug and visible split seed make an occupied cell identifiable.
    m.berry((0,0,.012),(.037,.037,.012),"Coir",[16,11,8,6][m.lod])
    if stage==0:
        m.berry((0,-.003,.026),(.015,.005,.005),"Pith",[14,10,7,5][m.lod],.6)
        return
    if stage==1:
        m.stem([(0,0,.015),(-.003,0,.041),(.002,0,.066)],[.004,.003,.0028],"Pith")
        for i in range(2):
            m.leaf((.002,0,.065),.35+pi*i,.06,.0,.017,1.18,.87,"Leaf",21+i,.24)
        m.leaf((.002,0,.064),2.32,.033,.001,.009,.55,1.38,"Heart",84,.35)
        return
    scale=(0,0,.50,.78,1)[stage]
    m.stem([(0,0,.01),(0,0,.066*scale)],[.009*scale,.014*scale],"Pith",9)
    # Outer blades spread, middle blades cup, pale young leaves fold into the heart.
    count=[(10,10,8,6),(17,17,12,8),(26,22,16,11)][stage-2][m.lod]
    for i in range(count):
        age=i/(count-1)
        angle=2.39996323*i+rng.uniform(-.09,.09)
        length=scale*(.270+.008*age+.052*sin(age*pi)-.112*age**4)*rng.uniform(.95,1.04)
        width=length*(.287-.074*age)*rng.uniform(.94,1.08)
        reach=scale*(.003+.009*(1-age))
        # A broad skirt and arching middle leaves fill the gaps below the crown.
        # Keep the youngest leaves upright so the lighter heart stays visible.
        flare=sin(pi*age)**2
        pitch=1.07+.57*age-.032*flare+rng.uniform(-.07,.07)
        bow=1.64-1.52*age+.036*flare+rng.uniform(-.05,.05)
        origin=(0,0,.017+scale*(.024+.023*age))
        color="Forest" if age<.24 else "Leaf" if age<.67 else "Heart"
        m.leaf(origin,angle,length,reach,width,bow,pitch,color,10+i)


def tomato(m,stage):
    m.berry((0,0,.012),(.037,.037,.012),"Coir",[16,11,8,6][m.lod])
    if stage==0:
        m.berry((.002,-.002,.026),(.010,.008,.003),"Grain",[14,10,7,5][m.lod],.4)
        return
    if stage==1:
        m.stem([(0,0,.015),(.006,.002,.054),(.002,.003,.097)],[.0039,.0035,.0023],"Forest")
        for j in range(2):
            m.leaf((.002,.003,.092),.29+j*pi,.074,.0,.012,.92,.66,"Leaf",26+j,.12)
        for j in range(2):
            m.leaf((.002,.003,.097),1.98+j*pi,.042-j*.009,.0,.009,.8,1.38,"Heart",32+j,1.25)
        return
    rng=Random(182)
    scale=(.0,.0,.54,.81,1.)[stage]
    step=(8,6,5,4)[m.lod]
    height=.675*scale
    def trunk(t):
        return (.019*sin(6*t)*scale,.012*cos(4*t)*t*scale,.017+height*t)
    m.stem([trunk(i/9) for i in range(10)],[scale*(.013-.009*i/9) for i in range(10)],"Forest",step)
    levels=(7 if stage==2 else 10)-max(0,m.lod-1)
    for i in range(levels):
        t=.17+i*.78/levels
        p=trunk(t)
        a=i*2.39996+.27
        l=(.123-.027*t)*scale
        dz=(.086+.02*rng.random())*scale
        def branch(u):
            return add(p,(u*l*cos(a),u*l*sin(a),dz*(u+.19*sin(pi*u))))
        m.stem([branch(0),branch(.5),branch(1)],[.005*scale,.0037*scale,.0022*scale],"Leaf",step)
        shade="Heart" if i>=levels-2 else ("Forest" if i%3==0 else "Leaf")
        n=(5,5,3,2)[m.lod]
        for k in range(n):
            side=(-1)**k
            base=branch(.39+k*(.58/(n-1)))
            pitch=(.64+.46*t)*rng.uniform(.9,1.1)
            if k==n-1:yaw=a
            else:yaw=a+side*(1.41-.63*k/n)
            length=(.091 if k<n-1 else .134)*scale
            # The compound leaves remain legible through larger LOD changes.
            m.leaf(base,yaw,length,.0002,length*.23,.93,pitch,shade,i*10+k,1.25)
    if stage<3:return
    for i in range(5 if m.lod<3 else 4):
        a=-1.45+i*2.31
        root=trunk(.31+.132*i)
        radius=.133*scale
        q=add(root,(radius*cos(a),radius*sin(a),.016*scale))
        m.stem([root,q],[.004,.0023],"Forest",step)
        for side in (-1,1):
            flower=i>=3 and stage==3
            r=rng.uniform(.044,.059)*(.50 if stage==3 else .94)
            p=add(q,(-.049*scale*sin(a)*side,.049*scale*cos(a)*side,-.034*scale))
            m.stem([q,p],[.0028,.0018],"Forest",step)
            if flower:
                if m.lod<3:
                    for j in range(5):
                        m.leaf(p,j*1.257,.028,.0,.006,.7,.25,"Grain",j,.0)
                m.berry(p,(.007,.007,.008),"Straw",step)
            else:
                color="Fruit" if stage==4 else "Heart"
                m.berry(add(p,(0,0,-r*.78)),(r,r,r*.95),color,[16,12,9,6][m.lod])
                if m.lod<3:
                    for j in range(5):
                        m.leaf(add(p,(0,0,r*.18)),j*1.257+.3,r*.72,.0,r*.11,.32,-.17,"Forest",j,.0)


def wheat(m,stage):
    rng=Random(147)
    m.berry((0,0,.012),(.037,.037,.012),"Coir",[16,11,8,6][m.lod])
    if stage==0:
        m.berry((0,0,.025),(.017,.007,.007),"Straw",[14,10,7,5][m.lod],-.55)
        return
    if stage==1:
        for j in range((5,4,3,2)[m.lod]):
            m.leaf((0,0,.018),j*2.4,.135-.013*j,.0,.009,.92,1.46,"Heart",j,.0)
        return
    n=(11,9,7,5)[m.lod]
    metallic="Straw" if stage==4 else "Leaf"
    for i in range(n):
        yaw=i*2.4+.8
        spread=rng.uniform(.055,.166)
        length=rng.uniform(.545,.71)*(.58 if stage==2 else 1)
        def point(t):
            d=.012+spread*(.29*t+.71*t*t)
            return (d*cos(yaw),d*sin(yaw),.018+length*t)
        points=[point(t/4) for t in range(5)]
        m.stem(points,[.0048,.004,.0036,.003,.0029],metallic,[7,6,5,4][m.lod])
        for k in range((4,3,3,2)[m.lod]):
            a=yaw+pi*(k%2)+pi*.47
            m.leaf(point(.16+.20*k),a,.185-k*.011,.0002,.012,1.6,1.49,
                   "Straw" if stage==4 and k<2 else "Leaf",k,.20)
        if stage<3:continue
        axis=unit(sub(point(1),point(.8)))
        def ear(t):return add(point(1),mul(axis,t))
        size=.117 if stage==4 else .081
        mature="Grain" if stage==4 else "Heart"
        m.stem([ear(0),ear(.034),ear(size)],[.0065,.008,.003],metallic,5)
        pairs=(8,7,5,3)[m.lod]
        for j in range(2*pairs):
            a=j*pi+.08*j+yaw
            branch=ear(j*size/(pairs*2))
            sizefactor=1.0-j*.34/(2*pairs)
            out=(.013*sizefactor*cos(a),.013*sizefactor*sin(a),.024)
            mid=add(branch,mul(out,.64))
            tip=add(branch,out)
            m.stem([branch,mid,tip],[.003,.0095*sizefactor,.0023],mature,[7,5,4,4][m.lod])
            if m.lod==0 and j%2==0:
                m.stem([tip,add(tip,mul(out,1.56))],[.0011,.00043],metallic,4)


def make(crop,stage,lod):
    if stage not in range(5) or lod not in range(4):
        raise ValueError("Only growth stages 0..4 and LOD 0..3 are available")
    if crop not in ('lettuce','tomato','wheat'):
        import flora
        return flora.make(crop,stage,lod)
    m=Mesh(lod)
    {"lettuce":lettuce,"tomato":tomato,"wheat":wheat}[crop](m,stage)
    return m.v,m.f,m.c
