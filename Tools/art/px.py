import os, colorsys, math
import numpy as np
from PIL import Image, ImageDraw, ImageFont
from scipy import ndimage as nd
BAYER=np.array([[0,8,2,10],[12,4,14,6],[3,11,1,9],[15,7,13,5]])/16.0
def hx(c):
    if isinstance(c,str): c=c.lstrip('#'); c=c if len(c)==6 else ''.join(a*2 for a in c); return tuple(int(c[i:i+2],16) for i in (0,2,4))
    return tuple(c)
def mix(a,b,t): a,b=hx(a),hx(b); return tuple(int(round(a[i]+(b[i]-a[i])*t)) for i in range(3))
def ramp(*cs): return np.array([hx(c) for c in cs],dtype=np.uint8)
def tint(r,c,t): return np.array([mix(tuple(int(v) for v in x),c,t) for x in r],dtype=np.uint8)
# ---- shapes (lists of polygons in units)
def ell(cx,cy,rx,ry=None,rot=0,n=40):
    ry=rx if ry is None else ry; a=np.linspace(0,2*np.pi,n,endpoint=False); c,s=math.cos(rot),math.sin(rot)
    x,y=rx*np.cos(a),ry*np.sin(a); return [np.c_[cx+x*c-y*s,cy+x*s+y*c]]
def cap(x1,y1,x2,y2,r1,r2=None):
    r2=r1 if r2 is None else r2; a=math.atan2(y2-y1,x2-x1)
    t=np.linspace(a+np.pi/2,a+3*np.pi/2,14); u=np.linspace(a-np.pi/2,a+np.pi/2,14)
    return [np.r_[np.c_[x1+r1*np.cos(t),y1+r1*np.sin(t)],np.c_[x2+r2*np.cos(u),y2+r2*np.sin(u)]]]
def poly(*p): return [np.array(p,float)]
def spl(*p,closed=True,n=8):
    p=np.array(p,float); N=len(p); out=[]
    rng=range(N) if closed else range(N-1)
    for i in rng:
        g=lambda k: p[k%N] if closed else p[min(max(k,0),N-1)]
        a,b,c,d=g(i-1),g(i),g(i+1),g(i+2)
        for t in np.linspace(0,1,n,endpoint=False):
            out.append(.5*((2*b)+(c-a)*t+(2*a-5*b+4*c-d)*t*t+(3*b-a-3*c+d)*t**3))
    if not closed: out.append(p[-1])
    return [np.array(out)]
def strip(pts,w0,w1=None,n=8):
    """ribbon along open spline"""
    c=spl(*pts,closed=False,n=n)[0]; w1=w0 if w1 is None else w1
    d=np.gradient(c,axis=0); d/=np.linalg.norm(d,axis=1)[:,None]+1e-6; nrm=np.c_[-d[:,1],d[:,0]]
    w=np.linspace(w0,w1,len(c))[:,None]/2
    return [np.r_[c+nrm*w,(c-nrm*w)[::-1]]]
def rot(sh,a,cx=0,cy=0):
    c,s=math.cos(a),math.sin(a); o=[]
    for p in sh:
        q=np.asarray(p)-[cx,cy]; o.append(np.c_[q[:,0]*c-q[:,1]*s+cx,q[:,0]*s+q[:,1]*c+cy])
    return o
def mov(sh,dx,dy): return [np.asarray(p)+[dx,dy] for p in sh]
def ik(a,b,l1,l2,bend):
    ax,ay=a; bx,by=b; dx,dy=bx-ax,by-ay; d=min(math.hypot(dx,dy),l1+l2-.01); d=max(d,abs(l1-l2)+.01)
    base=math.atan2(dy,dx); c=(l1*l1+d*d-l2*l2)/(2*l1*d); an=base+bend*math.acos(max(-1,min(1,c)))
    return ax+l1*math.cos(an),ay+l1*math.sin(an)
def noise(w,h,cell,seed,oct=3):
    r=np.random.default_rng(seed); o=np.zeros((h,w)); amp=1; tot=0
    for k in range(oct):
        c=max(1,cell/2**k); g=r.random((int(h/c)+3,int(w/c)+3)).astype(np.float32)
        im=Image.fromarray(g).resize((int((g.shape[1])*c)+1,int((g.shape[0])*c)+1),Image.BICUBIC)
        o+=amp*np.asarray(im)[:h,:w]; tot+=amp; amp*=.5
    return o/tot
class Cv:
    def __init__(s,w,h,bg=None):
        s.w,s.h=w,h; s.a=np.zeros((h,w,4),np.uint8); s.ox=s.oy=0; s.s=1; s.fl=1; s.rt=0; s.L=(.45,-.75,.5)
        if bg is not None: s.a[...,:3]=hx(bg); s.a[...,3]=255
        s.st=[]
    def at(s,x,y,sc=1,flip=False,rt=0): s.st.append((s.ox,s.oy,s.s,s.fl,s.rt)); s.ox,s.oy,s.s,s.fl,s.rt=x,y,sc,(-1 if flip else 1),rt; return s
    def pop(s): s.ox,s.oy,s.s,s.fl,s.rt=s.st.pop()
    def tr(s,p):
        p=np.asarray(p,float); c,q=math.cos(s.rt),math.sin(s.rt)
        x=p[:,0]*c-p[:,1]*q; y=p[:,0]*q+p[:,1]*c
        return np.c_[s.ox+x*s.s*s.fl,s.oy+y*s.s]
    def mask(s,sh,th=118):
        P=[s.tr(p) for p in sh]; A=np.concatenate(P); x0,y0=np.floor(A.min(0)).astype(int)-2; x1,y1=np.ceil(A.max(0)).astype(int)+2
        x0,y0=max(x0,-60),max(y0,-60); x1,y1=min(x1,s.w+60),min(y1,s.h+60)
        if x1<=x0 or y1<=y0: return None
        im=Image.new('L',((x1-x0)*4,(y1-y0)*4)); d=ImageDraw.Draw(im)
        for p in P: d.polygon([((x-x0)*4,(y-y0)*4) for x,y in p],fill=255)
        m=np.asarray(im.resize((x1-x0,y1-y0),Image.BOX))>=th
        return m,x0,y0
    def blit(s,m,x0,y0,col):
        h,w=m.shape; X0,Y0=max(x0,0),max(y0,0); X1,Y1=min(x0+w,s.w),min(y0+h,s.h)
        if X1<=X0 or Y1<=Y0: return
        sl=(slice(Y0-y0,Y1-y0),slice(X0-x0,X1-x0)); mm=m[sl]; T=s.a[Y0:Y1,X0:X1]
        c=col[sl] if getattr(col,'ndim',1)==3 else np.array(hx(col),np.uint8)
        T[mm,:3]=c[mm] if getattr(c,'ndim',1)==3 else c; T[mm,3]=255
    def part(s,sh,rp,R=None,tex=None,nz=0,edge=True,bias=0,seed=1,flat=None,th=118):
        r=s.mask(sh,th)
        if r is None: return
        m,x0,y0=r
        if not m.any(): return
        if flat is not None: s.blit(m,x0,y0,flat); return
        d=nd.distance_transform_edt(m); Rm=max(1.2,min(d.max(),(R*s.s if R else 1e9)))
        t=np.clip(d/Rm,0,1); H=np.sqrt(1-(1-t)**2)*Rm
        H=nd.gaussian_filter(H,.6 if Rm<5 else 1.2); gy,gx=np.gradient(H)
        n=np.sqrt(gx**2+gy**2+1); lam=(-gx*s.L[0]-gy*s.L[1]+s.L[2]*1)/n
        lam=(lam-.12)*1.05+bias
        if nz: lam=lam+(noise(m.shape[1],m.shape[0],3,seed,2)-.5)*nz
        k=len(rp); idx=np.clip(((lam*.55+.5)*k).astype(int),0,k-1)
        if edge: idx=np.where((d<=1.01)&(lam<.2),0,idx)
        col=np.asarray(rp)[idx]
        if tex is not None:
            yy,xx=np.mgrid[0:m.shape[0],0:m.shape[1]]; q=((xx+x0+.5-s.ox)/s.s*s.fl,(yy+y0+.5-s.oy)/s.s)
            c,z=math.cos(-s.rt),math.sin(-s.rt); q=(q[0]*c-q[1]*z,q[0]*z+q[1]*c)
            tm,rp2=tex(*q); col=np.where(tm[...,None],np.asarray(rp2)[np.clip((idx*len(rp2)/k).astype(int),0,len(rp2)-1)],col)
        s.blit(m,x0,y0,col)
    def fill(s,sh,c,th=118): s.part(sh,None,flat=c,th=th)
    def line(s,x1,y1,x2,y2,w,c): s.fill(cap(x1,y1,x2,y2,w/2),c,th=90)
    def outline(s,c='#1a1016'):
        m=s.a[...,3]>0; o=nd.binary_dilation(m)&~m; s.a[o]=(*hx(c),255); return s
    def paste(s,o,x,y,flip=False,k=1,alpha=1):
        a=o.a[:,::-1] if flip else o.a
        if k!=1: a=a.repeat(k,0).repeat(k,1)
        h,w=a.shape[:2]; X0,Y0=max(x,0),max(y,0); X1,Y1=min(x+w,s.w),min(y+h,s.h)
        if X1<=X0 or Y1<=Y0: return
        b=a[Y0-y:Y1-y,X0-x:X1-x]; m=b[...,3]>0; T=s.a[Y0:Y1,X0:X1]
        if alpha<1: T[m,:3]=(T[m,:3]*(1-alpha)+b[m,:3]*alpha).astype(np.uint8); T[m,3]=255
        else: T[m]=b[m]
    def rect(s,x,y,w,h,c,alpha=1):
        x,y,w,h=int(x),int(y),int(w),int(h); T=s.a[max(y,0):max(y+h,0),max(x,0):max(x+w,0)]
        T[...,:3]=(T[...,:3]*(1-alpha)+np.array(hx(c))*alpha).astype(np.uint8); T[...,3]=255
    def glow(s,cx,cy,r,c,a=.6,steps=5):
        """banded additive-ish glow"""
        yy,xx=np.mgrid[0:s.h,0:s.w]; d=np.hypot(xx-cx,yy-cy)/r; v=np.clip(1-d,0,1)**1.5
        by=np.tile(BAYER,(s.h//4+1,s.w//4+1))[:s.h,:s.w]; v=np.floor(v*steps+by*.9)/steps
        v=np.clip(v*a,0,1)[...,None]; s.a[...,:3]=np.clip(s.a[...,:3]+(np.array(hx(c))-s.a[...,:3].astype(float))*v,0,255).astype(np.uint8)
    def sky(s,stops,y0=0,y1=None,lv=5):
        y1=y1 or s.h; pos=[p for p,_ in stops]; cs=np.array([hx(c) for _,c in stops],float)
        t=(np.arange(y0,y1)-y0)/(y1-y0); n=len(stops); by=np.tile(BAYER,((y1-y0)//4+1,s.w//4+1))[:y1-y0,:s.w]
        f=np.interp(t,pos,np.arange(n))[:,None]*lv; q=np.floor(f+by)/lv; q=np.clip(q,0,n-1)
        i=np.minimum(q.astype(int),n-2); w=(q-i)[...,None]; s.a[y0:y1,:,:3]=(cs[i]*(1-w)+cs[i+1]*w).astype(np.uint8); s.a[y0:y1,:,3]=255
    def text(s,x,y,t,font,c,anchor='la',ol=None,sh=None,th=112):
        l,tt,r,b=font.getbbox(t,anchor=anchor); W,Hh=int(r-l)+10,int(b-tt)+8
        im=Image.new('L',(W,Hh)); ImageDraw.Draw(im).text((2-l,2-tt),t,font=font,fill=255,anchor=anchor); m=np.asarray(im)>=th
        X,Y=x+l-2,y+tt-2
        if ol is not None:
            o=nd.binary_dilation(np.pad(m,3),np.ones((3,3)),iterations=1)
            if sh: s.blit(o,X-3,Y-3+sh,ol); o2=nd.binary_dilation(np.pad(m,3),np.ones((3,3)))
            s.blit(o,X-3,Y-3,ol)
        elif sh: s.blit(m,X+1,Y+1,'#1a1016')
        s.blit(m,X,Y,c); return m,X,Y
    def img(s,k=1,bg=None):
        a=s.a.repeat(k,0).repeat(k,1); im=Image.fromarray(a,'RGBA')
        if bg: b=Image.new('RGBA',im.size,hx(bg)+(255,)); b.alpha_composite(im); im=b
        return im
def F(n,z): return ImageFont.truetype(os.path.join(os.path.dirname(os.path.abspath(__file__)),'fonts',n+'.ttf'),z)
