from px import *
SK=ramp('#66302a','#a45a3c','#d48c58','#f0b67c','#fcd9a4')
HAIR=ramp('#120e18','#1e1a2a','#322c44','#5a5270')
VEST=ramp('#28101e','#471a2a','#6e2a32','#93423a','#bb6c4c')
PANT=ramp('#141629','#20264a','#30396b','#4a5a92')
WHT=ramp('#5a607c','#98a0b4','#d4d8dc','#f8f4e8'); BLK=ramp('#14121e','#1f1c2c','#2e2a40','#443e5a')
RUB=ramp('#0f0d14','#1f1b26','#38323f','#5a525c')
BRZ=ramp('#3c2210','#7a4a18','#b57a26','#e2b045','#fbe48c')
WOOD=ramp('#32160f','#5c2c18','#8a4a25','#b87238','#dc9d58')
BAM=ramp('#27401c','#4a6a24','#7c9a34','#b2c652','#e4ec90')
BAMY=ramp('#4a3412','#86641e','#bf9a34','#e2c65c','#f8ec9c')
IRON=ramp('#14151f','#262a3a','#424a5e','#6d788c','#a9b6c2')
DIRON=ramp('#0f0d1a','#1f1b30','#342e4c','#524a70','#8379a2')
RUST=ramp('#2a1016','#4d1f20','#7c3a2a','#a85f3c')
STEEL=ramp('#30384a','#66758a','#a6b6c2','#e4eef0')
LEATH=ramp('#24120e','#48261a','#744028','#a0643c')
POM=ramp('#4a1026','#7c1c38','#b23450','#e0687a','#fbb0a8')
GRN=ramp('#10301e','#1d5230','#35803c','#6bb04a','#b0dc6a')
def rp(c,n=5):
    return ramp(mix(mix(c,'#1a1030',.68),c,.1),mix(c,'#241238',.42),mix(c,'#30184a',.16),mix(c,'#ffe9b0',.18),mix(c,'#fff6d0',.52))
def checker(sz=1.7,ang=.5,r2=BLK):
    def f(x,y):
        c,s=math.cos(ang),math.sin(ang); u,v=(x*c+y*s)/sz,(-x*s+y*c)/sz
        return ((np.floor(u)+np.floor(v))%2==0),r2
    return f
# ---------------- guns: origin at trigger grip
def bamboo(c,x0,y,x1,r,rmp=BAM,nodes=3):
    c.part(poly((x0,y-r),(x1,y-r),(x1,y+r),(x0,y+r)),rmp)
    for i in range(nodes):
        x=x0+(x1-x0)*(i+.5)/nodes; c.part(poly((x-.5,y-r-.35),(x+.5,y-r-.35),(x+.5,y+r+.35),(x-.5,y+r+.35)),rmp,bias=-.25,edge=False)
def drumface(c,x,y,r):
    c.part(ell(x,y,r),BRZ,R=r*.35)
    if r*c.s>5:
        for k,col in((.74,BRZ[1]),(.62,BRZ[3]),(.4,BRZ[1]),(.32,BRZ[4])): c.fill(ell(x,y,r*k),col)
        st=[]
        for i in range(16):
            a=i*math.pi/8; q=r*(.3 if i%2==0 else .12); st.append((x+q*math.cos(a),y+q*math.sin(a)))
        c.fill(poly(*st),BRZ[1])
        for i in range(12):
            a=i*math.pi/6; c.fill(ell(x+r*.5*math.cos(a),y+r*.5*math.sin(a),r*.05),BRZ[1])
def gun(c,k):
    grip=spl((-1.2,0),(1.4,0),(.8,4.6),(-2.4,4.8))
    if k=='basic':
        c.part(spl((-9,.2),(-8,-2.6),(-2,-2.8),(-1,.6),(-5,1.2),(-8.6,3.2)),WOOD)
        c.part(grip,WOOD,bias=-.15); bamboo(c,3,-1.6,14,1.5,BAMY,3)
        c.part(poly((-3,-3.4),(6,-3.4),(6,1),(-3,1)),BRZ); c.part(poly((-2,-4.6),(0,-4.6),(0,-3.2),(-2,-3.2)),BRZ)
        c.part(poly((13,-3.6),(16.2,-3.9),(16.2,.8),(13,.4)),BRZ)
        c.part(cap(4,1.6,10,1.6,1),WOOD)
        if c.s>2: drumface(c,1.5,-1.2,1.7); c.line(3,2,1.6,4,.5,BRZ[1])
        c.fill(ell(16.2,-1.6,.35,1.5),'#1a1016'); return 17,-1.6
    if k=='rapid':
        c.part(spl((-10,.8),(-9,-2.8),(-2,-3),(-1,.6),(-5,1.2),(-9.6,3.6)),WOOD); c.part(grip,WOOD,bias=-.15)
        for y in(-3.4,-1.4,.6): bamboo(c,4,y,17,1,BAMY,4)
        for x in(8,15.4): c.part(poly((x,-5),(x+1.8,-5),(x+1.8,2.2),(x,2.2)),BRZ)
        c.part(poly((-3,-4.6),(6,-4.6),(6,1.6),(-3,1.6)),BRZ)
        c.part(cap(-1,-5.6,4,-5.6,.6),IRON); drumface(c,4,4.4,4.1); return 18,-1.4
    if k=='shot':
        c.part(spl((-10,1.4),(-9,-2.4),(-2,-3),(-1,1),(-5,1.6),(-9.4,4.4)),WOOD); c.part(grip,WOOD,bias=-.15)
        for y in(.3,-2.6): c.part(poly((3,y-1.4),(12,y-1.4),(16.5,y-2.6),(16.5,y+2.4),(12,y+1.4),(3,y+1.4)),IRON)
        c.part(ell(16.4,-1.2,1.1,4.6),BRZ); c.fill(ell(16.8,-1.2,.6,3.6),'#1a1016')
        c.part(poly((-3,-4.2),(5,-4.2),(5,2),(-3,2)),BRZ); c.part(cap(6,2.8,11,2.6,1.5),WOOD)
        if c.s>2:
            c.part(spl((-1.6,-4),(-2.6,-6.4),(-.6,-6),(.6,-4)),IRON)
            for i in range(3): c.fill(ell(-1+i*2.4,-1.2,.5),BRZ[4])
        return 17.5,-1.2
    if k=='tube':
        bamboo(c,-10,-3.4,17,3.4,BAM,5); c.part(ell(17,-3.4,1.5,4.2),BRZ); c.fill(ell(17.4,-3.4,.9,3),'#1a1016')
        c.part(ell(-10,-3.4,1.2,3.8),BRZ); c.part(grip,WOOD); c.part(spl((7,0),(9,0),(8.6,3.6),(6.6,3.6)),WOOD)
        for x in(-3,5.4): c.part(poly((x,-7.2),(x+1.4,-7.2),(x+1.4,.4),(x,.4)),LEATH)
        c.part(poly((0,-9.4),(3,-9.4),(3,-6.6),(0,-6.6)),BRZ)
        c.part(spl((17.6,-5.8),(22,-3.4),(17.6,-1)),POM); return 22,-3.4
    if k=='bow':
        c.part(spl((-10,1.4),(-9,-2),(0,-2.6),(13,-2.4),(13,.2),(0,.8),(-5,1.4),(-9.4,3.8)),WOOD); c.part(grip,WOOD,bias=-.15)
        c.part(strip([(8,-9.5),(12,-7),(13.4,-1.2),(12,4.6),(8,7.4)],1.6,1.6),BAMY)
        c.line(8,-9.2,1,-2.6,.45,'#f8f4e8'); c.line(1,-2.6,8,7.2,.45,'#f8f4e8')
        c.part(poly((-1.5,-8.6),(6,-8.6),(6,-2.6),(-1.5,-2.6)),BRZ)
        if c.s>2:
            drumface(c,2.2,-5.6,2.3)
        c.line(4,-2.9,16,-2.9,.8,STEEL[2]); c.part(poly((15,-4.6),(19.5,-2.9),(15,-1.2)),STEEL); return 20,-2.9
    if k=='fire':
        c.part(cap(-6,-8,3,-8,3.6),RUST); c.part(ell(4,-8,1.2,3.8),BRZ); c.part(spl((-10,1),(-9,-3),(-2,-3.4),(-1,.6),(-5,1.4),(-9.4,3.8)),WOOD); c.part(grip,WOOD,bias=-.15)
        c.part(poly((-3,-4.2),(6,-4.2),(6,1.4),(-3,1.4)),BRZ); bamboo(c,6,-1.4,14,1.7,BAMY,2); c.part(poly((13,-3),(19,-5.4),(19,2.6),(13,.2)),BRZ); c.part(cap(19,-5,19,2.2,.9),BRZ,bias=.1)
        c.part(spl((20,-3.4),(23,-5.4),(24.4,-3.6),(29,-2.6),(25.6,-.8),(26,1.4),(20,.8)),ramp('#e8622a','#ff9a3c','#ffd45c')); c.fill(ell(22.4,-1.5,1.7,1.2),'#fff6c8'); return 20,-1.4
    if k=='phao':
        c.part(spl((-10,1.4),(-9,-2.4),(-2,-3),(-1,1),(-5,1.6),(-9.4,4.4)),WOOD); c.part(grip,WOOD,bias=-.15); c.part(poly((-3,-4.6),(4,-4.6),(4,1.8),(-3,1.8)),BRZ)
        for i,(y,q) in enumerate(((-5.6,'#e8588a'),(-1.4,'#2f7fd8'),(2.8,'#f0a030'))):
            c.part(poly((3,y-1.9),(15,y-1.9),(15,y+1.9),(3,y+1.9)),rp(q)); c.part(poly((15,y-2.7),(19.4,y),(15,y+2.7)),rp(q),bias=.2)
        c.part(poly((6,-8),(8,-8),(8,5.2),(6,5.2)),BRZ); return 19,-1.4
    if k=='sam':
        c.part(spl((-10,1),(-9,-3),(-2,-3.4),(-1,.6),(-5,1.4),(-9.4,3.8)),WOOD); c.part(grip,WOOD,bias=-.15); c.part(poly((-3,-4),(8,-4),(8,1),(-3,1)),BRZ); drumface(c,5,-3,6)
        for y in(-5,1): c.part(strip([(10,y*.6-1),(14,y-1),(20,y-.4)],2.2,1.2),BRZ)
        c.fill(poly((13,-2),(17,-4.4),(16.4,-2.2),(21,-3.6),(16,.6),(16.8,-1.4)),'#5cc8f4'); c.fill(poly((14.6,-2),(16.6,-3),(16,-1.6),(18.6,-2.4),(16.2,-.6),(16.4,-1.6)),'#f0fcff'); return 20,-2
def grenade(c,x,y,r):
    c.part(ell(x,y,r,r*.96),POM); c.part(poly((x-r*.42,y-r*.75),(x-r*.6,y-r*1.55),(x-r*.2,y-r*1.2),(x,y-r*1.65),(x+r*.25,y-r*1.2),(x+r*.6,y-r*1.5),(x+r*.42,y-r*.75)),POM,bias=.2)
    if r*c.s>5:
        c.part(poly((x-r*1.02,y-r*.14),(x+r*1.02,y-r*.14),(x+r*1.02,y+r*.16),(x-r*1.02,y+r*.16)),BRZ)
        drumface(c,x,y,r*.4)
        c.part(strip([(x+r*.3,y-r*1.2),(x+r*.9,y-r*1.5),(x+r*1.1,y-r*2)],r*.14),LEATH); c.fill(ell(x+r*1.1,y-r*2.1,r*.22),'#ffe070'); c.fill(ell(x+r*1.1,y-r*2.1,r*.11),'#fffbe0')
# ---------------- hero
P0=dict(hip=(0,-16),ch=(1.2,-26.5),hd=(3,-37.6),ff=(5,-1.2),fb=(-5,-1.2),gun='basic',gp=(8.4,-22.5),ga=0,face='set',tail=0,kb=(-1,-1),gear=())
ORG=ramp('#8a3414','#c4541c','#ee7f2c','#ffa04a','#ffc67c'); BEI=ramp('#7a5f48','#a98a68','#d4b68e','#ecd6b0','#fbeed2')
BLU=ramp('#12265c','#1c449c','#2f6fd8','#6aa6f2'); SOLE=ramp('#8c9cb4','#d4deea','#ffffff'); KH=ramp('#56627e','#8f9cb4','#cdd6de','#f4f2ea'); KD=ramp('#3a4460','#4d5a7a','#6b7a98')
def foot(c,x,y,a=0,wind=False):
    c.part(rot(spl((x-3.4,y-3.6),(x-.6,y-4.4),(x+1.6,y-3),(x+5,y-1.4),(x+5.2,y+.4),(x-3.4,y+.6)),a,x,y),BLU)
    c.part(rot(spl((x-3.7,y-.6),(x+.6,y+0),(x+5.4,y-.5),(x+5.6,y+1.3),(x-3.6,y+1.5)),a,x,y),SOLE)
    if c.s>1.2:
        for k in(0,1.5): c.fill(rot(cap(x+.6+k,y-3.1+k*.6,x+2+k,y-2.2+k*.55,.42),a,x,y),'#ffffff',th=100)
        c.fill(rot(cap(x-2.8,y-2.6,x-2.4,y-1,.55),a,x,y),'#e8485a')
    if wind:
        c.part(rot(spl((x-3,y-3.4),(x-8,y-7),(x-7,y-4),(x-9,y-3),(x-3.4,y-1)),a,x,y),SOLE)
def leg(c,h,f,b,dark=False,a=0,wind=False):
    k=ik(h,(f[0]-.3,f[1]-2),6.6,7,b); bi=-.28 if dark else 0
    c.part(cap(*k,f[0]-.4,f[1]-2,2.5,1.9),SK,bias=bi); c.part(cap(f[0]-.7,f[1]-4.4,f[0]-.5,f[1]-3.4,2.1),SOLE,bias=bi); foot(c,*f,a,wind)
    m=(k[0]+(f[0]-k[0])*.05,k[1]+(f[1]-2-k[1])*.05)
    c.part(cap(*h,*m,4.7,4.2),BEI,bias=bi)
    if c.s>1.2 and not dark:
        q=((h[0]+m[0])/2-.8,(h[1]+m[1])/2+.6); c.part(poly((q[0]-2,q[1]-1.8),(q[0]+1.8,q[1]-1.8),(q[0]+1.8,q[1]+2.2),(q[0]-2,q[1]+2.2)),BEI,bias=-.12); c.fill(cap(q[0]-2,q[1]-1.6,q[0]+1.8,q[1]-1.6,.35),BEI[0])
def arm(c,s,h,b,dark=False,sl=True,glove=False,watch=False):
    e=ik(s,h,6.6,6.4,b); bi=-.22 if dark else 0
    c.part(cap(*e,*h,2.4,2),SK,bias=bi); c.part(cap(*s,*e,2.9,2.5),SK,bias=bi)
    w=(e[0]+(h[0]-e[0])*.72,e[1]+(h[1]-e[1])*.72)
    if watch: c.part(ell(*w,2.3),RUB); c.fill(ell(w[0],w[1]-.4,1),'#7be0ea')
    if glove: c.part(cap(w[0],w[1],*h,2.6,2.7),BRZ,bias=bi)
    c.part(cap(*s,s[0]+(e[0]-s[0])*.62,s[1]+(e[1]-s[1])*.62,3.5,3.6),ORG,bias=bi)
    c.part(ell(*h,2.4),BRZ if glove else SK,bias=bi)
    return e
def head(c,x,y,face='set',hat=False):
    ink='#1c1420'
    c.part(spl((x-7.6,y-2),(x-6,y-7.4),(x,y-9.4),(x+6,y-7),(x+6.6,y-1),(x+2,y+3),(x-5,y+3.6)),HAIR)
    c.part(spl((x-5.6,y-3),(x+1,y-5.6),(x+7,y-3),(x+7.7,y+1.6),(x+6.8,y+5),(x+2.6,y+7.4),(x-2.6,y+6.6),(x-5.8,y+2.6)),SK,R=5,bias=.2)
    c.part(spl((x-7.4,y+1.4),(x-7.6,y-4),(x-4.6,y-5),(x-3.8,y-.6),(x-5.4,y+2.6)),HAIR)
    c.part(ell(x-4.2,y+1.4,1.7,2.1),SK,bias=.1); c.fill(ell(x-4.1,y+1.5,.7,1.1),SK[1],th=150)
    if not hat:
        c.part(poly((x-7.6,y-2),(x-8.4,y-5.4),(x-6.4,y-7.6),(x-6,y-9.6),(x-3.8,y-9.4),(x-2,y-11.4),(x-.2,y-10),(x+2.4,y-11.6),(x+3.6,y-9.8),(x+6.4,y-10),(x+6.6,y-7.8),(x+8.4,y-6),(x+7.4,y-3.4),(x+4.8,y-4.6),(x+1.6,y-3.8),(x-1.6,y-4.6),(x-4,y-3)),HAIR,bias=.08)
        if c.s>2:
            for a in((-5,-6,-3.6,-8.4),(-1.6,-6.6,-.4,-9),(2.2,-6.6,3.2,-9)): c.fill(cap(x+a[0],y+a[1],x+a[2],y+a[3],.32),HAIR[3])
    if c.s>2:
        for ex,w in((1.7,1.35),(5.5,1.1)):
            c.fill(ell(x+ex,y+.6,w,1.75),ink); c.fill(ell(x+ex+.45,y-.1,w*.42,.6),'#ffffff'); c.fill(ell(x+ex-.35,y+1.3,w*.3,.35),'#8a5a3c')
        c.fill(strip([(x-.2,y-2.2),(x+1.6,y-2.9),(x+3.1,y-2.3)],.75),HAIR[0]); c.fill(strip([(x+4.5,y-2.3),(x+5.7,y-2.8),(x+6.9,y-2.1)],.7),HAIR[0])
        c.fill(ell(x+.2,y+3.4,1.5,.8),'#f39a78'); c.fill(ell(x+6.4,y+3.2,.9,.7),'#f39a78'); c.fill(cap(x+3.8,y+2,x+4.3,y+2.3,.32),SK[1])
        if face=='yell': c.fill(spl((x+2,y+3.6),(x+5.6,y+3.4),(x+5,y+5.8),(x+2.8,y+5.8)),'#7a2028'); c.fill(poly((x+2.5,y+3.8),(x+5.2,y+3.6),(x+5,y+4.3),(x+2.7,y+4.4)),'#ffffff')
        else: c.fill(strip([(x+2,y+3.9),(x+3.8,y+5),(x+5.8,y+3.7)],.65),'#8a342c')
    else:
        for ex,w in((1.2,1.6),(5.2,1.2)): c.fill(poly((x+ex,y-1),(x+ex+w,y-1),(x+ex+w,y+2),(x+ex,y+2)),ink)
        if face=='yell': c.fill(poly((x+2.6,y+3.6),(x+5,y+3.6),(x+5,y+5.4),(x+2.6,y+5.4)),'#7a2028')
        else: c.fill(cap(x+2.6,y+4.5,x+4.6,y+4.3,.4),'#a8503c')
    if hat:
        c.part(poly((x-13.6,y-2.4),(x+.4,y-14.4),(x+14,y-3),(x+.4,y-.8)),STEEL,R=6); c.part(strip([(x-13,y-2.6),(x+.4,y-1),(x+13.4,y-3.2)],1.5),BRZ)
        c.part(poly((x-3.2,y-11.4),(x+.4,y-14.8),(x+4,y-11.5),(x+.4,y-10.6)),BRZ)
def tails(c,x,y,t):
    a=math.sin(t)*1.8
    c.part(strip([(x,y),(x-4,y-1.2+a*.4),(x-8,y+1.4-a),(x-11.5,y-1.4+a)],3.2,5),KH,tex=checker(2.5,.3,KD))
def shield(c,x,y,r): 
    c.part(ell(x,y,r*.62,r),BRZ,R=r*.3)
    if r*c.s>12:
        for k,q in((.78,1),(.68,3),(.42,1),(.33,4)): c.fill(ell(x,y,r*.62*k,r*k),BRZ[q])
        for i in range(12): a=i*math.pi/6; c.fill(ell(x+r*.34*math.cos(a),y+r*.55*math.sin(a),r*.045),BRZ[1])
def pack(c,x,y,s=1):
    R_=BAMY; c.part(spl((x-4.6*s,y-6*s),(x+3*s,y-7*s),(x+4*s,y+6*s),(x-4*s,y+7*s),(x-6*s,y)),R_)
    for k in(-3,0.5,4): c.fill(strip([(x-5*s,y+k*s),(x-1*s,y+(k+.8)*s),(x+3.4*s,y+k*s)],.7*s),R_[1])
    c.part(cap(x-4*s,y-6.6*s,x+2.6*s,y-7.4*s,1.6*s),LEATH)
def hero(c,**kw):
    p={**P0,**kw}; hx_,hy=p['hip']; cx,cy=p['ch']; X,Y=p['hd']; G_=p['gear']
    g=p['gp']; ga=p['ga']; ca,sa=math.cos(ga),math.sin(ga); G=lambda u,v:(g[0]+u*ca-v*sa,g[1]+u*sa+v*ca)
    gl='gang' in G_; wi='giay' in G_
    if 'balo' in G_: pack(c,cx-8.6,cy+4.4,1.1)
    tails(c,cx-3,cy-3.6,p['tail'])
    fore={'basic':7,'rapid':9,'shot':8.5,'tube':7.8,'bow':8}.get(p['gun'],7)
    if p['gun'] and not p.get('bh'): arm(c,(cx+2.6,cy-.2),G(fore,2.2),1,True,glove=gl)
    if p.get('bh'): arm(c,(cx+2.6,cy-.2),p['bh'],p.get('bb',1),True,glove=gl)
    leg(c,(hx_-1.6,hy),p['fb'],p['kb'][1],True,p.get('ab',0),wi); leg(c,(hx_+1.4,hy),p['ff'],p['kb'][0],False,p.get('af',0),wi)
    dx,dy=cx-hx_,cy-hy; T=lambda u,v:(hx_+dx*v+u,hy+dy*v)
    c.part(spl(T(-5.4,-.16),T(-6,.4),T(-5.8,.95),T(-2.4,1.3),T(2.8,1.3),T(5.6,.95),T(7,.4),T(6,-.16)),ORG)
    if c.s>1.2:      # sun motif from bronze drum
        q=T(2.6,.5); st=[(q[0]+(2.7 if i%2==0 else 1.2)*math.cos(i*math.pi/8),q[1]+(2.7 if i%2==0 else 1.2)*math.sin(i*math.pi/8)) for i in range(16)]; c.fill(poly(*st),'#2f7fe0'); c.fill(ell(*q,.8),'#ffffff')
    if 'giap' in G_:
        for k in range(6):
            u=-5.6+k*2.1; c.part(cap(*T(u,.02),*T(u*.92,1.02),1.15),BAM,bias=.1-.1*(k%2))
        for v in(.22,.8): c.part(strip([T(-6.4,v),T(0,v-.06),T(6.6,v)],1.2),LEATH)
        drumface(c,*T(1.4,.52),2.7)
    c.part(strip([T(-5.8,-.12),T(0,-.2),T(6.2,-.12)],2),BEI,bias=.05)
    grenade(c,*T(-2.8,-.22),2.1)
    c.part(spl((cx-4.8,cy-3),(cx-1,cy-4.8),(cx+4.8,cy-4),(cx+5.8,cy-1.8),(cx+2,cy+.6),(cx-3,cy-.4)),KH,tex=checker(2.5,.6,KD))
    head(c,X,Y,p['face'],'non' in G_)
    if p['gun']:
        c.at(*c.tr([g])[0],c.s*p.get('gs',1.0),c.fl<0,c.rt+ga); mz=gun(c,p['gun']); q=c.tr([mz])[0]; c.pop()
    else: q=None
    if p.get('fh'): arm(c,(cx-2.8,cy),p['fh'],p.get('fbn',1),glove=gl,watch=not gl)
    else: arm(c,(cx-2.8,cy),G(-.4,2),1,glove=gl,watch=not gl)
    if p.get('nade'): grenade(c,p['fh'][0]-1,p['fh'][1]-3.4,3.4); c.part(ell(*p['fh'],2.2),SK)
    if p.get('blade'):
        hxx,hyy=p['fh']; a=p['blade']; r=lambda u,v:(hxx+u*math.cos(a)-v*math.sin(a),hyy+u*math.sin(a)+v*math.cos(a))
        c.part(poly(r(2,-1.6),r(13,-2.4),r(16.5,0),r(13,2.2),r(2,1.5)),BAMY); c.part(cap(*r(-2.4,0),*r(2.4,0),1),WOOD); c.part(cap(*r(2.4,-2),*r(2.4,2),.8),BRZ); c.part(ell(hxx,hyy,2.2),SK)
    if 'khien' in G_: shield(c,cx-6.5,cy+7,8.6)
    return q
STAND=dict(hip=(0,-16),ff=(5.5,-1.5),fb=(-5.5,-1.5))
RUN=[dict(hip=(0,-16),ch=(2.6,-26.8),hd=(4.8,-37.8),ff=(9.5,-3.6),fb=(-10,-6.2),ab=.9,af=-.35,gp=(9.2,-22.8),tail=0),
     dict(hip=(0,-16.8),ch=(2.6,-27.6),hd=(4.8,-38.6),ff=(1,-1.5),fb=(-5.4,-9),ab=.8,gp=(9.2,-23.6),tail=1.6),
     dict(hip=(0,-16),ch=(2.6,-26.8),hd=(4.8,-37.8),ff=(-9.5,-6.4),fb=(9.5,-3.2),af=.9,ab=-.3,gp=(9.2,-22.8),tail=3),
     dict(hip=(0,-16.8),ch=(2.6,-27.6),hd=(4.8,-38.6),ff=(-4.4,-9),fb=(1.6,-1.5),af=.8,gp=(9.2,-23.6),tail=4.4)]
JUMP=dict(hip=(0,-19),ch=(2,-29.4),hd=(4.2,-40.4),ff=(7,-9.5),fb=(-6.5,-5),ab=.7,af=-.1,gp=(9,-25.4),tail=2.4)
DUCK=dict(hip=(-2,-9),ch=(1.4,-18.4),hd=(3.8,-29),ff=(7,-1.5),fb=(-7.5,-1.5),gp=(7.5,-15.6),tail=.5)
SLASH=dict(hip=(1,-16.5),ch=(3.4,-26.6),hd=(5.8,-37.4),ff=(9.5,-1.5),fb=(-8,-1.5),gun=None,fh=(15,-23),fbn=-1,blade=.25,bh=(-6,-22),bb=1,face='yell',tail=1)
THROW=dict(nade=1,hip=(0,-17),ch=(-.4,-27),hd=(1.6,-38),ff=(8,-1.5),fb=(-6,-1.5),gun=None,fh=(-10,-38),fbn=1,bh=(11,-30),face='yell',tail=0)
SKILL=dict(hip=(0,-16),ch=(.8,-26),hd=(2.4,-37),ff=(8,-1.5),fb=(-8,-1.5),gun='bow',gs=1.25,gp=(9.4,-21),ga=-.12,face='yell',tail=2)
def spr(w,h,ox,oy,f,s=1,ol=True,**k):
    c=Cv(w,h); c.at(ox,oy,s); r=f(c,**k); c.pop()
    if ol: c.outline()
    return c,r

# ---------------- enemies: face left natively drawn facing right, flip on paste
EYE='#c86bff'
def eye(c,x,y,r):
    c.fill(ell(x,y,r*1.5),'#2a1040'); c.fill(ell(x,y,r),EYE); c.fill(ell(x+r*.2,y-r*.25,r*.45),'#fbe6ff')
def rivets(c,pts,r=.45):
    for x,y in pts: c.fill(ell(x,y,r),IRON[4])
def mleg(c,h,f,b,dark=False,l1=6,l2=6):
    k=ik(h,(f[0],f[1]-1.5),l1,l2,b); bi=-.3 if dark else 0
    c.part(cap(*h,*k,1.8,1.4),DIRON,bias=bi); c.part(cap(*k,f[0],f[1]-1.5,1.5,1.9),IRON,bias=bi); c.part(ell(*k,1.7),BRZ,bias=bi-.1)
    c.part(spl((f[0]-3,f[1]),(f[0]-2.6,f[1]-3),(f[0]+1,f[1]-3.4),(f[0]+4.4,f[1]-1.4),(f[0]+4.6,f[1])),IRON,bias=bi)
def linh(c,ph=0,shield=False,bomb=False):
    L=[((6,0),(-5,-1)),((1,0),(-2,-3)),((-5,-1),(6,0))][ph%3]
    if not shield:
        c.part(cap(3,-24,11,-20.5,1.8,1.6),DIRON,bias=-.3)
    mleg(c,(-1.4,-11),L[1],-1,True); mleg(c,(1.4,-11),L[0],-1)
    # boiler backpack
    c.part(cap(-8,-26,-8,-17,3.4),RUST); c.part(cap(-9,-32,-9,-27,1.2),IRON); c.part(cap(-10,-32.4,-8,-32.4,.9),IRON)
    # body barrel
    c.part(spl((-6,-12),(-7.6,-19),(-6,-27),(0,-28.6),(6,-27),(7.4,-19),(6,-12),(0,-10.6)),DIRON)
    c.part(poly((-7.3,-17.6),(7.2,-17.6),(7,-15.4),(-7,-15.4)),BRZ); rivets(c,[(-4,-16.4),(0,-16.4),(4,-16.4)])
    c.part(ell(2.4,-22.4,2.6),IRON); c.fill(ell(2.4,-22.4,1.6),'#5a2a86'); c.fill(ell(2.8,-22.8,.8),EYE)
    # head: helmet w/ crest
    c.part(spl((-6,-29),(-6.8,-35),(-2,-39.6),(4,-39),(7.6,-34.6),(7.6,-29.6),(4,-27.6),(-3,-27.6)),IRON)
    c.part(poly((1,-35.6),(8.4,-35),(8.2,-31.2),(1,-31.4)),ramp('#0c0914','#151022','#201832')); eye(c,5.2,-33.4,1.25)
    c.part(spl((-7.4,-34.6),(-6,-39.4),(0,-42),(6,-39.8),(9.4,-35.4),(1,-36.6)),DIRON); c.part(poly((-1.4,-41),(.8,-45.6),(2.8,-41)),BRZ)
    c.part(poly((2,-30),(7.4,-30),(6.4,-27.6),(3,-27.4)),BRZ,bias=-.2)
    if shield:
        c.part(cap(-2,-24,7,-20,2,1.8),DIRON)
        sh=spl((9,-34),(13.5,-33),(15.4,-18),(13.6,-3),(9,-2),(10.6,-18)); c.part(sh,IRON); c.part(strip([(10.6,-30),(12.4,-18),(10.8,-6)],1.3),BRZ)
        c.part(ell(13,-18,1.6,4),BRZ); c.fill(ell(13.4,-18,.8,2),'#5a2a86'); rivets(c,[(12,-29),(12.4,-8)],.6)
    else:
        c.part(poly((8,-25),(20,-24.6),(20,-21.4),(8,-20)),IRON); c.part(poly((19,-26),(22.4,-26.4),(22.4,-19.8),(19,-20.4)),RUST); c.part(cap(-3,-24.4,2,-19,2.2,2),DIRON); c.part(cap(2,-19,10,-20.6,1.9,1.7),IRON); c.part(ell(2,-19,1.9),BRZ,bias=-.1)
def coc(c,air=False):
    d=1 if air else 0
    for sx,b in((-4,-.3),(0,0)):
        if air: c.part(cap(-6+sx,-9,-15+sx,-5,2.6,1.6),GRN,bias=b); c.part(cap(-15+sx,-5,-22+sx,-1,1.5,1.1),IRON,bias=b); c.part(cap(6-sx,-8,13-sx,-4,1.6,1.2),IRON,bias=b)
        else: c.part(spl((-12+sx,-2),(-13+sx,-10),(-5+sx,-13),(0+sx,-6),(-4+sx,-1)),GRN,bias=b); c.part(cap(-12+sx,-1,-2+sx,-.8,1.2),IRON,bias=b); c.part(cap(7-sx,-8,9-sx,-1.2,1.6,1.4),IRON,bias=b)
    c.part(spl((-12,-6),(-9,-15),(0,-19),(9,-18),(14,-13),(12,-7),(4,-3),(-6,-3)),GRN)
    c.part(spl((13.6,-12),(12,-7),(4,-3.4),(-3,-4),(4,-8)),BRZ,bias=.05); c.line(3,-10.4,14,-11.6,.9,'#10301e')
    c.part(ell(5.6,-19.4,3.6),GRN); c.part(ell(5.8,-19.4,2.8),BRZ); eye(c,6.4,-19.6,1.3)
    for x,y in((-6,-13),(-2,-15.6),(-8.6,-9)): c.part(ell(x,y,1.3),BRZ)
    c.part(poly((-10,-16),(-7.4,-18),(-5,-14.6),(-8,-12.6)),RUST); c.part(cap(-10.5,-19,-8.6,-16,1),IRON)
def chuon(c,ph=0):
    for i,(a,l,al) in enumerate([(-2.1,19,0),(-2.55,17,0),(-1.2,18,0),(-.75,15,0)]):
        a+= .16*math.sin(ph+i); q=[(1,-3),(1+l*.5*math.cos(a-.14),-3+l*.5*math.sin(a-.14)),(1+l*math.cos(a),-3+l*math.sin(a))]
        c.part(strip(q,1.4,4.6),ramp('#4e7f92','#86bccb','#c3e8ec','#f2ffff'))
        c.line(1,-3,1+l*.9*math.cos(a),-3+l*.9*math.sin(a),.6,'#4e7f92')
    for i in range(6): c.part(ell(-6-i*3.6,-.6+i*.35,2.3-i*.16,1.8-i*.1),BRZ if i%2 else DIRON)
    c.part(poly((-26,-1),(-30,-3.4),(-29,3.4)),IRON)
    c.part(spl((-6,-3),(0,-5.4),(6,-3),(6,2.4),(0,4),(-6,2)),DIRON); c.part(ell(8.4,-.6,3.7),IRON); eye(c,9.6,-1.2,1.7)
    c.part(cap(-1,4,-1,6,1),IRON); 
def bomb(c):
    c.part(ell(0,0,3.6,4.4),DIRON); c.part(poly((-3.4,-1),(3.4,-1),(3.4,.8),(-3.4,.8)),ramp('#7a1a10','#d43a14','#ff7a2a')); c.part(poly((-2.6,-6.6),(2.6,-6.6),(1.6,-3.6),(-1.6,-3.6)),IRON)
def trau(c,ph=0,s2=False):
    G=ramp('#17151f','#2c2a3a','#474559','#696a80','#9a9fb0')
    F=[((20,0),(13,-5),(-17,-3),(-27,0)),((14,-2),(22,-1),(-24,0),(-15,-4))][ph%2]
    for f,h,b,dk in((F[1],(14,-22),1,1),(F[3],(-18,-22),-1,1),(F[0],(17,-22),1,0),(F[2],(-21,-22),-1,0)):
        k=ik(h,(f[0],f[1]-3),11,11,-b if h[0]<0 else -1); bi=-.3 if dk else 0
        c.part(cap(*h,*k,5.6 if h[0]<0 else 4.8,3.2),G,bias=bi); c.part(cap(*k,f[0],f[1]-3,2.6,2.4),IRON,bias=bi); c.part(ell(*k,2.8),BRZ,bias=bi)
        c.part(poly((f[0]-3.6,f[1]),(f[0]-2.8,f[1]-4.4),(f[0]+3,f[1]-4.4),(f[0]+4.6,f[1])),BRZ if not dk else RUST,bias=bi)
    c.part(strip([(-30,-32),(-36,-27),(-35,-19),(-38,-13)],2,1.1),IRON); c.part(ell(-38.4,-11.6,2.2,3.2,.2),HAIR)
    c.part(spl((-31,-24),(-31,-36),(-20,-42),(-4,-41),(10,-43),(24,-39),(27,-28),(20,-18),(0,-15),(-20,-17)),G)
    # armour plates
    c.part(spl((-29,-34),(-20,-41.4),(-10,-40.6),(-11,-26),(-22,-23.6),(-29,-27)),BRZ); drumface(c,-19.6,-32,6.6)
    c.part(spl((8,-42.6),(20,-40.6),(25,-32),(20,-22),(9,-22.6),(6,-32)),BRZ,bias=-.08); rivets(c,[(10,-39),(19,-37),(22,-30),(18,-24.4),(10,-25)],.7)
    c.part(poly((-9,-21),(6,-21),(5,-16),(-8,-16.4)),RUST)
    for x in(-6,-2,2): c.fill(poly((x-.8,-20),(x+.8,-20),(x+.8,-17.4),(x-.8,-17.4)),'#ffc04a')
    # exhaust
    for x,y in((-27,-42),(-23,-44)): c.part(cap(x,y,x-3,y-7,1.6,1.9),IRON)
    # neck + head
    c.part(spl((18,-41),(28,-42),(34,-38),(32,-28),(24,-22),(18,-26)),G)
    c.part(strip([(33,-41),(25,-49),(14,-51.5),(6,-48)],4.6,.8),ramp('#2a2430','#5a4c50','#94826e','#d2c094','#f4eabc'),bias=-.25)
    c.part(spl((28,-42),(36,-43.6),(42,-38),(47,-30),(47.6,-25.6),(43,-23.6),(36,-25.4),(30,-31)),G)
    c.part(spl((30,-42.4),(36,-43.8),(41,-39),(45,-32),(41,-31),(35,-35),(30,-37)),BRZ)
    c.part(spl((43.6,-30),(47.8,-29),(48,-25),(43.6,-23.6),(41,-26)),IRON); c.fill(ell(46,-27.4,.8),'#14121e'); c.part([ell(45.4,-23.4,2.3)[0]],BRZ); c.fill(ell(45.4,-23.6,1.1),G[2])
    c.fill(ell(37.4,-34.4,2.5,1.9),'#14121e'); c.fill(ell(37.8,-34.4,1.6,1.2),'#66e0f0'); c.fill(ell(38.2,-34.8,.6),'#ffffff')
    c.part(spl((29,-38),(23,-36.4),(24,-32.8),(30,-34.6)),G)
    c.part(strip([(35,-43),(33,-51),(23,-56.5),(12,-55)],5.2,.8),ramp('#2a2430','#5a4c50','#94826e','#d2c094','#f4eabc')); c.part(poly((32.6,-45.6),(37.8,-45),(37.4,-42.4),(32.8,-42.8)),BRZ)
    # saddle + cannon
    c.part(spl((-12,-42),(-10,-45.6),(4,-46),(8,-43),(6,-36),(-10,-35)),rp('#3f7f78')); c.part(poly((-10.6,-37),(6.4,-37.6),(6,-35),(-10,-34.4)),BRZ)
    c.at(*c.tr([(15,-19.5)])[0],c.s*1.05,c.fl<0,c.rt); bamboo(c,-8,0,19,2.9,BAM,4); c.part(ell(19,0,1.3,3.8),BRZ); c.fill(ell(19.4,0,.8,2.7),'#1a1016'); c.part(ell(-5,0,4.2),BRZ); c.part(ell(-5,0,2),IRON); r=c.tr([(20,0)])[0]; c.pop()
    return r
def dan(c,kind='f',help=False):
    """villager"""
    top,bot=(rp('#8c5fa0'),ramp('#14121e','#1f1c2c','#2e2a40','#443e5a')) if kind=='f' else (rp('#8a5a3a'),PANT)
    c.part(cap(-1.8,-11,-2.4,-2,2.4,2.2),bot); c.part(cap(1.8,-11,2.2,-2,2.4,2.2),bot)
    for x in(-2.4,2.2): c.part(spl((x-1.6,-1.8),(x+1,-1.8),(x+2.8,0),(x-1.6,0)),SK)
    c.part(spl((-4.6,-9),(-4.4,-18),(-3,-23),(3,-23),(4.6,-18),(4.8,-9)),top)
    if help:
        c.part(cap(-3.4,-21.4,-8,-27,1.9,1.6),top); c.part(cap(-8,-27,-7,-33,1.4,1.2),SK); c.part(cap(3.4,-21.4,8.4,-27,1.9,1.6),top); c.part(cap(8.4,-27,8,-33.4,1.4,1.2),SK)
    else:
        c.part(cap(-3.6,-21,-4.4,-14,1.9,1.7),top); c.part(cap(3.6,-21,6,-15,1.9,1.7),top); c.part(ell(6,-14,1.5),SK)
    c.part(ell(.4,-27.6,4.8,5),SK,bias=.1)
    c.fill(poly((.8,-28.6),(1.9,-28.6),(1.9,-26.6),(.8,-26.6)),'#1c1018'); c.fill(poly((3.4,-28.6),(4.4,-28.6),(4.4,-26.6),(3.4,-26.6)),'#1c1018')
    if kind=='f':
        c.part(spl((-5,-31),(-5.6,-26),(-4,-21),(-2.4,-24),(-2,-29)),HAIR); c.part(poly((-10,-29.6),(.4,-37.4),(10.6,-29.6),(.4,-28.4)),ramp('#7a5a2a','#b48c44','#e0c070','#f8e6a4'),R=5)
    else: c.part(spl((-5,-26),(-5.4,-31),(0,-34),(5.4,-31),(5,-29.6),(-2,-30)),ramp('#7a7a8a','#b4b4c0','#e8e8ec')); c.fill(cap(1.6,-24.6,3.6,-24.6,.5),'#e8e8ec')
# ---------------- fx
def boom(c,r=16,seed=0):
    g=np.random.default_rng(seed)
    for cols,k,n in((ramp('#3a2c34','#5a4648','#7e6660'),1.05,11),(ramp('#a8341a','#e2601e','#f8942c'),.82,10),(ramp('#f8a02c','#fcd050','#fff0a0'),.56,8),(ramp('#fff0a0','#fffbe4'),.3,5)):
        for i in range(n):
            a=i*2*math.pi/n+g.random()*.6; q=r*k*.62; z=r*k*(.32+.14*g.random()); c.part(ell(q*math.cos(a),q*math.sin(a),z),cols,edge=False)
        c.part(ell(0,0,r*k*.62),cols,edge=False)
    for i in range(10):
        a=g.random()*6.28; q=r*(1.15+.5*g.random()); c.part(ell(q*math.cos(a),q*math.sin(a),max(.8,r*.06)),BRZ if i%2 else IRON)
def flash(c,l=9):
    c.fill(poly((0,-2),(l*.5,-l*.42),(l*.42,-1.2),(l*1.2,0),(l*.42,1.2),(l*.5,l*.42),(0,2)),'#ffd84a'); c.fill(poly((0,-1),(l*.7,0),(0,1)),'#fffbe0')
def shotp(c,l=8):  # player bullet
    c.fill(cap(-l,0,0,0,1.0,1.7),'#ffc928'); c.fill(cap(-l*.4,0,.2,0,.6,1),'#fffbe0')
def shote(c):
    c.fill(ell(0,0,3.3),'#6a1a9a'); c.fill(ell(0,0,2.5),'#d04aee'); c.fill(ell(-.4,-.5,1.1),'#fff0ff')
if __name__=='__main__':
    c,_=spr(330,290,150,275,hero,5.4); c.img(2,'#7fa7a0').save('/tmp/h1.png')
    S2=Cv(480,170,'#8fb58a'); S=Cv(480,150,'#8fb58a'); x=30
    for p in [STAND]+RUN+[JUMP,DUCK,SLASH,THROW,SKILL]:
        a,_=spr(80,70,34,62,hero,1,**p); S.paste(a,x-34+8,70-62); x+=47
    x=24
    for g in('basic','rapid','shot','tube','bow'):
        a,_=spr(90,60,34,34,gun,2.4,k=g); S.paste(a,x-14,85); x+=92
    
    x=30
    for f,k in((linh,{}),(linh,dict(ph=1)),(linh,dict(shield=True)),(coc,{}),(coc,dict(air=1)),(chuon,{}),(dan,{}),(dan,dict(kind='m',help=1)),(bomb,{})):
        a,_=spr(80,70,40,60,f,1,**k); S2.paste(a,x-36,0); x+=50
    a,_=spr(130,100,60,92,trau,1); S2.paste(a,0,60); a,_=spr(130,100,60,92,trau,1,ph=1); S2.paste(a,120,60)
    a,_=spr(80,80,40,40,boom,1,ol=False); S2.paste(a,260,70); a,_=spr(30,20,8,10,flash,1,ol=False); S2.paste(a,350,90); a,_=spr(30,20,18,10,shotp,1); S2.paste(a,380,90); a,_=spr(30,20,18,10,shote,1); S2.paste(a,400,90)
    S2.img(3).save('/tmp/h3.png'); S.img(3).save('/tmp/h2.png')
