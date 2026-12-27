from px import *
from chars import *
class D:
    def __init__(s,c): s.c=c
    def __enter__(s): s.im=Image.fromarray(s.c.a,'RGBA'); return ImageDraw.Draw(s.im)
    def __exit__(s,*a): s.c.a=np.array(s.im)
def rng(s): return np.random.default_rng(s)
def ridge(c,y,amp,cell,seed,r,base=None,nz=.5,haze=None):
    """mountain layer; r ramp dark->light"""
    n=noise(c.w+4,1,cell,seed,4)[0,:c.w]; top=(y-(n-.5)*2*amp).astype(int); base=base or c.h
    sl=np.gradient(nd.gaussian_filter1d(top.astype(float),2)); yy,xx=np.mgrid[0:c.h,0:c.w]; m=(yy>=top)&(yy<base)
    t=noise(c.w,c.h,14,seed+1,4); by=np.tile(BAYER,(c.h//4+1,c.w//4+1))[:c.h,:c.w]
    v=.55+sl[None]*.35+(t-.5)*nz*2-(yy-top)/(base-top.min()+1)*.25; k=len(r); idx=np.clip((v*k+by-.5).astype(int),0,k-1)
    col=r[idx]
    if haze:
        z=np.clip((yy-top)/max(1,(base-top.min())),0,1); z=np.floor(z*5+by)/5; col=(col*(1-z[...,None]*.8)+np.array(hx(haze))*z[...,None]*.8).astype(np.uint8)
    c.a[m,:3]=col[m]; return top
def karst(c,cx,y,w,h,seed,r,haze=None):
    g=rng(seed); n=7; L=[(cx-w/2*(1-(i/n)**2.2)+g.uniform(-2,2),y-h*i/n) for i in range(n)]; R=[(cx+w/2*(1-(i/n)**2.2)+g.uniform(-2,2),y-h*i/n) for i in range(n)]
    c.part(spl(*(L+[(cx,y-h)]+R[::-1])),r,R=w*.35,nz=1.5,seed=seed,edge=False)
def clouds(c,items,cols,seed=3):
    g=rng(seed)
    for x,y,w in items:
        P=[]
        for i in range(int(w/5)):
            u=g.uniform(-1,1); P+=ell(x+u*w/2,y-g.random()*w*.13*(1-abs(u)),w*.09*(1.25-abs(u)),w*.06*(1.3-abs(u)))
        P+=ell(x,y+1,w*.55,w*.035); c.part(P,cols,edge=False,nz=.2,bias=.1)
def leaves(c,pts,r,ln=(3,6),ang=(.6,2.5),w=1,seed=0,tone=None):
    g=rng(seed); k=len(r)
    with D(c) as d:
        for i,(x,y) in enumerate(pts):
            a=g.uniform(*ang); l=g.uniform(*ln); t=tone[i] if tone is not None else g.random(); col=tuple(int(v) for v in r[min(k-1,max(0,int(t*k)))])
            x2,y2=x+l*math.cos(a),y+l*math.sin(a); d.line([x,y,x2,y2],fill=col,width=w)
            if w>1 or l>5: d.line([x,y,(x+x2)/2,(y+y2)/2],fill=col,width=w+1)
def bamboos(c,x,y,h,n,seed,stalk,leaf,spread=30,th=2.2,dens=26,lean=.18):
    g=rng(seed)
    S=[]
    for i in range(n):
        x0=x+g.uniform(-1,1)*spread*.5; ln=g.uniform(-1,1)*lean+(x0-x)/spread*.35; H=h*g.uniform(.72,1.05); S.append((x0,ln,H,g.random()))
    S.sort(key=lambda s:s[3]); pts=[];ton=[]
    for x0,ln,H,z in S:
        P=[(x0+ln*H*(t**2)*.9,y-H*t*(1-.12*t*t*abs(ln)*4)) for t in np.linspace(0,1,7)]
        c.part(strip(P,th*(1.1+z*.3),th*.45),stalk,edge=th>2,bias=-.3+.5*z)
        Q=np.array(P); seg=max(5,H/13)
        for k in range(1,int(H/seg)):
            t=k*seg/H; px=np.interp(t,np.linspace(0,1,7),Q[:,0]); py=np.interp(t,np.linspace(0,1,7),Q[:,1])
            if th>1.4: c.rect(px-th*.6,py,max(2,th*1.3),1,stalk[0]); c.rect(px-th*.6,py+1,max(1,th*1.0),1,stalk[-1])
        for k in range(dens):
            t=.38+.64*g.random()**.8; px=np.interp(t,np.linspace(0,1,7),Q[:,0]); py=np.interp(t,np.linspace(0,1,7),Q[:,1]); bx=g.normal(0,1)*h*.085; by=g.normal(0,1)*h*.03+abs(bx)*.25
            for j in range(5): pts.append((px+bx+g.normal(0,2.4),py+by+g.normal(0,2))); ton.append(np.clip(.25+z*.35+g.uniform(-.2,.3)-by/h*2+(.1 if bx>0 else -.1),0,.99))
    o=np.argsort(ton); leaves(c,[pts[i] for i in o],leaf,(h*.035,h*.065),(.5,2.64),1,seed,[ton[i] for i in o])
def canopy(c,blobs,leaf,seed=0,dens=.16,ln=(2,4)):
    g=rng(seed); pts=[];ton=[]
    for bx,by,r in sorted(blobs,key=lambda b:b[1]):
        c.part(ell(bx,by,r,r*.78),leaf[:-1],edge=False,nz=.9,bias=-.25,seed=seed+int(bx)%97)
        n=int(r*r*2.4*dens*4)
        q=[]
        for i in range(n):
            a=g.random()*6.283; z=math.sqrt(g.random()); X,Y=bx+r*z*math.cos(a)*1.04,by+r*.8*z*math.sin(a); l=.5+.42*(math.cos(a)*.45-math.sin(a)*.75)*z+g.uniform(-.2,.16); q.append((l,X,Y))
        q.sort(); leaves(c,[(a[1],a[2]) for a in q],leaf,ln,(0,3.14),1,seed+int(bx+by),[min(.99,max(0,a[0])) for a in q])
def soil(c,x0,x1,y,r=None,grass=None,seed=1,y1=None,brick=False,tuft=True):
    y1=y1 or c.h; x0,x1=int(x0),int(x1); r=r if r is not None else ramp('#2a1620','#43232a','#633634','#85503c','#a86f4a'); g=rng(seed)
    grass=grass if grass is not None else ramp('#173a28','#27602f','#43883a','#77b048','#bcd862')
    H,W=y1-y,x1-x0; n=noise(W,H,18,seed,4); yy,xx=np.mgrid[0:H,0:W]; by=np.tile(BAYER,(H//4+1,W//4+1))[:H,:W]
    lay=np.sin((yy+n*26)*.33)*.1; v=.78-yy/H*.62+(n-.5)*.9+lay; v-=.35*np.exp(-np.minimum(xx,W-1-xx)/3.) if x0>0 or x1<c.w else 0
    idx=np.clip((v*len(r)+(by-.5)*.7).astype(int),0,len(r)-1); a0,a1=max(0,x0),min(c.w,x1); c.a[y:y1,a0:a1,:3]=r[idx][:,a0-x0:a1-x0]
    for i in range(int(W/16)):
        X,Y=x0+4+g.random()*(W-8),y+13+g.random()*(H-14); s=g.uniform(1.4,5); c.part(ell(X,Y,s*1.3,s*.85,g.uniform(-.4,.4)),tint(r[1:],'#8a8494',.3))
    if brick:
        for i,X in enumerate(range(x0-4,x1,11)):
            c.part(poly((X,y),(X+10.4,y),(X+10.4,y+4.4),(X,y+4.4)),ramp('#4a2028','#7a3a34','#a85a42','#cc8258'),bias=g.uniform(-.25,.2)); c.part(poly((X-5,y+4.6),(X+5.4,y+4.6),(X+5.4,y+8.6),(X-5,y+8.6)),ramp('#3a1a24','#5e2c2e','#84443a'),bias=g.uniform(-.3,.1))
    else:
        c.a[y:y+3,a0:a1,:3]=grass[3]; c.a[y+3:y+6,a0:a1,:3]=grass[2]
        with D(c) as d:
            for X in range(a0,a1):
                l=int(g.integers(2,8)); d.line([X,y+3,X+int(g.integers(-1,2)),y+3+l],fill=tuple(int(q) for q in grass[1+(l<5)]))
                if g.random()<.5: d.point((X,y),fill=tuple(int(q) for q in grass[4]))
                if tuft and g.random()<.4: d.line([X,y,X+int(g.integers(-2,3)),y-int(g.integers(1,5))],fill=tuple(int(q) for q in grass[int(g.integers(2,5))]))
def tuft(c,x,y,r,h=10,n=12,seed=0,w=1):
    g=rng(seed)
    with D(c) as d:
        for i in range(n):
            a=g.uniform(-.9,.9); l=h*g.uniform(.5,1); x0=x+g.uniform(-h*.3,h*.3); q=[(x0+math.sin(a*t)*l*t,y-l*t*math.cos(a*t*.8)) for t in(0,.35,.7,1)]
            d.line(q,fill=tuple(int(v) for v in r[int(g.integers(0,len(r)))]),width=w)
def tiles(sz=4,row=4,r2=None):
    def f(x,y): return ((np.floor(y)%row==0)|((np.floor(x)+(np.floor(y/row)%2)*sz/2)%sz==0)),r2
    return f
ROOF=ramp('#3c1c26','#6a2f30','#99503c','#c47a50','#e4a870'); ROOFD=ramp('#28121e','#4a2028','#6e3832','#96583e')
def roof(c,x0,x1,ye,yr,up=6,inset=10,r=ROOF,rd=ROOFD):
    w=x1-x0
    p=[(x0-6,ye-up),(x0+w*.12,ye-1),(x0+w*.3,ye+1),(x1-w*.3,ye+1),(x1-w*.12,ye-1),(x1+6,ye-up),(x1-inset*.55,(ye+yr)/2+1),(x1-inset,yr),(x0+inset,yr),(x0+inset*.55,(ye+yr)/2+1)]
    c.part(poly(*p),r,R=6,tex=tiles(4,4,rd),bias=.05)
    c.part(strip([(x0-7,ye-up-1.5),(x0+w*.12,ye),(x0+w*.3,ye+2),(x1-w*.3,ye+2),(x1-w*.12,ye),(x1+7,ye-up-1.5)],2.6),rd); c.part(cap(x0+inset-1,yr-1,x1-inset+1,yr-1,1.8),r)
    for x,s in((x0+inset-1,-1),(x1-inset+1,1)): c.part(spl((x-2,yr),(x+s*1,yr-6),(x+s*5,yr-8),(x+s*3,yr-3),(x+2,yr)),r)
    for x,s in((x0-6,-1),(x1+6,1)): c.part(spl((x,ye-up+1),(x+s*3,ye-up-2),(x+s*3.4,ye-up-6),(x+s*1,ye-up-3.4),(x-s*3,ye-up)),r)
PLA=ramp('#4e3840','#86685a','#bc9a72','#e2c692','#f8e6b8'); BRK=ramp('#3c1a24','#662e30','#8e4a3c','#b46c4c')
def brickwall(c,x0,y0,x1,y1,seed=0,cover=.55,pl=PLA,bk=BRK):
    x0,y0,x1,y1=map(int,(x0,y0,x1,y1)); H,W=y1-y0,x1-x0; g=rng(seed); yy,xx=np.mgrid[0:H,0:W]
    row=yy//4; o=(row%2)*4; mort=(yy%4==3)|((xx+o)%8==7); bid=(row*131+(xx+o)//8*17)%97; tone=.4+((bid*37)%100)/220+(.18*(xx/W-.5)); bi=np.clip((tone*4).astype(int),0,3); col=bk[bi]; col[mort]=bk[0]
    n=noise(W,H,16,seed+3,4); p=n+.12*np.minimum(1,(H-yy)/H)<cover; by=np.tile(BAYER,(H//4+1,W//4+1))[:H,:W]
    sh=.66+.22*(xx/W-.5)+(noise(W,H,10,seed+5,3)-.5)*.6-.25*np.exp(-(H-yy)/8.); pi=np.clip((sh*5+(by-.5)*.6).astype(int),0,4); P=pl[pi]; ed=p&~nd.binary_erosion(p); P[ed]=pl[1]; col[p]=P[p]
    c.a[y0:y1,x0:x1,:3]=col; c.a[y0:y1,x0:x1,3]=255; c.a[y0:y1,x0,:3]=pl[0]; c.a[y0:y1,x1-1,:3]=mix(tuple(int(v) for v in pl[3]),'#ffffff',.2)
def gate(c,cx,y,txt=None,font=None):
    # side walls
    for s in(-1,1):
        a,b=sorted((cx+s*48,cx+s*92)); brickwall(c,a,y-46,b,y,seed=5+s); c.part(poly((a-2,y-50),(b+2,y-50),(b+2,y-45),(a-2,y-45)),ROOF,tex=tiles(4,9,ROOFD))
        c.fill(poly((cx+s*70-8,y),(cx+s*70-8,y-24),(cx+s*70-5,y-31),(cx+s*70,y-33),(cx+s*70+5,y-31),(cx+s*70+8,y-24),(cx+s*70+8,y)),'#2c2130')
        e=cx+s*92; brickwall(c,e-5,y-62,e+5,y,seed=9); c.part(ell(e,y-66,5,5.4),PLA); c.part(poly((e-7,y-63),(e+7,y-63),(e+7,y-60),(e-7,y-60)),PLA)
    brickwall(c,cx-48,y-94,cx+48,y,seed=2,cover=.58)
    # arch
    ar=[(cx-23,y),(cx-23,y-46)]+[(cx-23*math.cos(t),y-46-22*math.sin(t)) for t in np.linspace(0,math.pi,16)]+[(cx+23,y-46),(cx+23,y)]
    big=[(cx+(p[0]-cx)*1.2,y+(p[1]-y)*1.07) for p in ar]; c.part(poly(*big),PLA,bias=.1,R=3)
    m,x0,y0=c.mask(poly(*ar)); return_m=(m,x0,y0)
    for s in(-1,1):
        X=cx+s*38; c.part(poly((X-7,y),(X-7,y-92),(X+7,y-92),(X+7,y)),PLA,bias=.05,nz=.5)
        c.fill(poly((X-3.5,y-22),(X-3.5,y-80),(X+3.5,y-80),(X+3.5,y-22)),PLA[1])
        for k in range(6): c.part(ell(X,y-74+k*9.4,1.8,2.2),ramp('#2e2638','#4a3a4c'),edge=False)
        c.part(poly((X-9,y),(X-9,y-8),(X+9,y-8),(X+9,y)),PLA,bias=-.1)
    c.part(poly((cx-51,y-98),(cx+51,y-98),(cx+51,y-92),(cx-51,y-92)),PLA)
    roof(c,cx-54,cx+54,y-97,y-112,7,14)
    brickwall(c,cx-28,y-136,cx+28,y-111,seed=4,cover=.62)
    for s in(-1,1): c.part(poly((cx+s*25-3,y-111),(cx+s*25-3,y-136),(cx+s*25+3,y-136),(cx+s*25+3,y-111)),PLA)
    c.part(ell(cx,y-124,8.4),PLA); c.fill(ell(cx,y-124,6.4),'#2c2130'); 
    for k in range(4): a=k*math.pi/4; c.line(cx-6*math.cos(a),y-124-6*math.sin(a),cx+6*math.cos(a),y-124+6*math.sin(a),.9,PLA[2])
    roof(c,cx-35,cx+35,y-137,y-156,8,13)
    c.part(poly((cx-30,y-90),(cx+30,y-90),(cx+30,y-75),(cx-30,y-75)),rp('#4c5f52'))
    if txt: c.text(cx,y-82,txt,font,'#f8e6a4','mm')
    return return_m
def house(c,x,y,w,h,thatch=True,seed=0,hz=0,hc='#cfd8b0'):
    W=tint(PLA,hc,hz); R=tint(ramp('#4a3420','#7e5a30','#b08a48','#d8b86c') if thatch else ROOF,hc,hz); dk=mix('#2c2130',hc,hz)
    c.part(poly((x-w/2,y),(x-w/2,y-h),(x+w/2,y-h),(x+w/2,y)),W,nz=.4); 
    for k in(-.28,.05,.32): c.fill(poly((x+k*w-w*.07,y),(x+k*w-w*.07,y-h*.75),(x+k*w+w*.07,y-h*.75),(x+k*w+w*.07,y)),dk)
    c.part(poly((x-w*.62,y-h*.85),(x-w*.42,y-h*1.8),(x+w*.42,y-h*1.8),(x+w*.62,y-h*.85)),R,nz=.9,R=5,tex=None if thatch else tiles(3,3,tint(ROOFD,hc,hz)))
def banyan(c,x,y,h,seed=0,leaf=GRN,sc=1):
    T=ramp('#241820','#43303a','#6a5048','#92745a','#bc9e78'); g=rng(seed)
    for i in range(6): a=g.uniform(-1,1); c.part(strip([(x+a*10*sc,y-h*.55),(x+a*16*sc,y-h*.25),(x+a*30*sc,y+2)],7*sc,3*sc),T,nz=.6,seed=i,bias=-.1-.15*(i%2))
    c.part(spl((x-19*sc,y+2),(x-11*sc,y-h*.3),(x-12*sc,y-h*.62),(x+10*sc,y-h*.62),(x+12*sc,y-h*.3),(x+22*sc,y+2),(x+6*sc,y-3),(x-4*sc,y)),T,nz=.9)
    for a,l in((-2.6,.55),(-2.1,.5),(-1.2,.5),(-.6,.6)): c.part(strip([(x,y-h*.5),(x+math.cos(a)*h*l*.5,y-h*.55+math.sin(a)*h*l*.4),(x+math.cos(a)*h*l,y-h*.6+math.sin(a)*h*l*.6)],10*sc,3*sc),T,nz=.5)
    for i in range(22):
        X=x+g.uniform(-1,1)*h*.55; c.line(X,y-h*.62,X+g.uniform(-2,2),y-h*g.uniform(.38,.54),1,T[1+i%2])
    B=[(x+g.uniform(-1,1)*h*.62,y-h*.78+g.uniform(-1,1)*h*.17,h*g.uniform(.15,.24)) for i in range(15)]
    canopy(c,B,leaf,seed)
def water(c,y0,y1,cols,seed=0,ref=.55,x0=0,x1=None):
    """reflect what is above y0"""
    x1=x1 or c.w; H=y1-y0; g=rng(seed)
    for i in range(H):
        sy=y0-1-int(i*1.25); src=c.a[max(sy,0),x0:x1,:3].astype(float); sh=int(round(math.sin(i*.9)*1.4+math.sin(i*.37)*1.2)); src=np.roll(src,sh,0); t=i/H
        w=np.array(mix(cols[1],cols[0],t),float); c.a[y0+i,x0:x1,:3]=(src*ref*(1-t*.5)+w*(1-ref*(1-t*.5))).astype(np.uint8)
    with D(c) as d:
        for i in range(int(H*(x1-x0)/170)):
            Y=y0+int(H*g.random()**1.2); l=int(3+14*(Y-y0)/H*g.random()+g.integers(0,5)); X=int(g.integers(x0,x1)); d.line([X,Y,min(X+l,x1-1),Y],fill=hx(cols[2]))
def lotus(c,x,y,s,seed=0,fl=True):
    G=ramp('#1e4a38','#2f7048','#58a05a','#9cd07a'); c.part(ell(x,y,s*1.5,s*.45),G)
    if fl:
        k=ramp('#a84a78','#dc7ea4','#f8b4cc','#fff0f2'); c.line(x+s*.4,y,x+s*.4,y-s,1,G[1])
        for a in(-.9,-.45,.9,.45,0): c.part(rot(spl((x+s*.4,y-s*.7),(x+s*.15,y-s*1.2),(x+s*.4,y-s*1.75),(x+s*.65,y-s*1.2)),a,x+s*.4,y-s*.75),k,bias=.2-.2*abs(a),edge=False)
def rice(c,x0,x1,y,h,r,seed=0,dens=1.0,ear=True):
    g=rng(seed)
    with D(c) as d:
        for i in range(int((x1-x0)*dens)):
            x=g.uniform(x0,x1); l=h*g.uniform(.7,1.05); b=g.uniform(-.25,.35); yy=y+g.uniform(-1,1)*h*.08; t=g.random(); col=tuple(int(v) for v in r[int(t*3)]); p=[(x,yy),(x+b*l*.3,yy-l*.5),(x+b*l*.8,yy-l*.88)]; d.line(p,fill=col)
            if ear and h>5:
                e=[(p[2][0],p[2][1]),(p[2][0]+l*.14,p[2][1]-l*.06),(p[2][0]+l*.28,p[2][1]+l*.08),(p[2][0]+l*.33,p[2][1]+l*.24)]; d.line(e,fill=tuple(int(v) for v in r[2+int(g.integers(0,len(r)-2))]),width=2 if h>16 else 1)
def egret(c,x,y,s,ph=0):
    W=ramp('#8fa4b4','#c8d4da','#ffffff'); u=-1 if ph%2==0 else .55
    c.part(ell(x,y,4*s,1.4*s),W); c.part(strip([(x+3*s,y),(x+5.4*s,y-1.6*s),(x+7*s,y-.8*s)],1.6*s,1.1*s),W); c.line(x+7*s,y-.8*s,x+9*s,y-.4*s,1,'#d8a030'); c.line(x-4*s,y,x-7*s,y+.5*s,1,'#4a4650')
    c.part(poly((x-1.6*s,y),(x-3*s,y+u*7*s),(x-6*s,y+u*8.6*s),(x+1.8*s,y)),W)
def haystack(c,x,y,s):
    r=ramp('#5a3c18','#946a24','#caa03a','#ecca62','#fbe9a0'); c.part(spl((x-s,y+1),(x-s*1.02,y-s*.6),(x-s*.5,y-s*1.35),(x,y-s*1.7),(x+s*.5,y-s*1.35),(x+s*1.02,y-s*.6),(x+s,y+1)),r,nz=1.0,R=s*.8)
    c.part(cap(x,y-s*1.95,x,y-s*1.5,1.3),WOOD); g=rng(int(x))
    leaves(c,[(x+g.uniform(-.85,.85)*s*(1-.55*q),y-s*1.4*q) for q in g.random(int(s*5))],r[1:],(2,5),(.9,2.2),1,3)
def coin(c,x,y,r,ph=0):
    w=[1,.75,.3,.75][ph%4]; c.part(ell(x,y,r*w,r),BRZ)
    if ph%4!=2:
        c.fill(ell(x,y,r*w*.74,r*.74),BRZ[2]); q=r*.3; c.fill(poly((x-q*w,y-q),(x+q*w,y-q),(x+q*w,y+q),(x-q*w,y+q)),'#3c2210')
