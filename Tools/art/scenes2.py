from bg import *
VT=lambda z=14:F('Baloo2',z); BU=lambda z:F('PaytoneOne',z)
W,H=640,360
INK='#2c3350'; PAP='#f6e7bf'; BRO='#8a4a25'
def panel(c,x,y,w,h,bg=INK,bd=BRZ,al=.82):
    c.rect(x+2,y,w-4,h,bg,al); c.rect(x,y+2,2,h-4,bg,al); c.rect(x+w-2,y+2,2,h-4,bg,al)
    c.rect(x+3,y,w-6,1,bd[3]); c.rect(x+3,y+h-1,w-6,1,bd[1]); c.rect(x,y+3,1,h-6,bd[3]); c.rect(x+w-1,y+3,1,h-6,bd[1])
    for a,b in((x+1,y+1),(x+w-3,y+1),(x+1,y+h-3),(x+w-3,y+h-3)): c.rect(a,b,2,2,bd[2])
def heart(c,x,y,s=1,full=True):
    r=ramp('#6a1030','#a81e44','#dc3c5c','#f88a94') if full else ramp('#2c1c2a','#44303e','#544050')
    c.part([ell(x-3*s,y-2*s,3.6*s)[0],ell(x+3*s,y-2*s,3.6*s)[0],np.array([(x-6.4*s,y-.6*s),(x+6.4*s,y-.6*s),(x,y+6.8*s)])],r)
    if full: c.fill(ell(x-3.4*s,y-3.4*s,1.3*s),'#ffe0e0')
def hud(c,hp=5,gun_='basic',ammo='VÔ  HẠN',nade=3,skill=.7,xu='0128',vill=(0,3),boss=None):
    f=VT()
    # left: hearts
    s=Cv(W,40)
    panel(c,10,7,84,20)
    for i in range(5): heart(s,20+i*16,16,.95,i<hp)
    # weapon
    panel(c,99,7,104,20); s.at(118,19,.92); gun(s,gun_); s.pop()
    # skill
    panel(c,208,7,82,20); s.at(219,17.5,.52,rt=-.1); gun(s,'bow'); s.pop()
    c.rect(233,13,51,8,'#0e1830')
    for i in range(int(49*skill)): c.rect(234+i,14,1,6,'#3fb7e8' if i%7 else '#1f6fae'); c.rect(234+i,14,1,2,'#a4ecff')
    panel(c,295,7,38,20); grenade(s,306,19,5)
    panel(c,484,7,52,20); s.at(495,25,.44); dan(s); s.pop(); panel(c,541,7,60,20); coin(s,552,17,6)
    panel(c,W-34,5,24,24); 
    s.outline(); c.paste(s,0,0)
    c.text(141,18,ammo,f,'#ffe9a4','lm'); c.text(315,18,'×'+str(nade),f,'#fff4d8','lm'); c.text(506,18,f'{vill[0]}/{vill[1]}',f,'#fff4d8','lm'); c.text(563,18,xu,f,'#ffe08a','lm')
    c.rect(W-27,11,4,12,'#fff4d8'); c.rect(W-20,11,4,12,'#fff4d8')
def prompt(c,cx,y,t,hold=False):
    f=VT(17); t=t.replace(' ','  '); w=int(f.getlength(t))+46; panel(c,cx-w//2,y,w,26); s=Cv(W,H); hand(s,cx-w//2+15,y+(9 if hold else 6),.72,hold); s.outline(); c.paste(s,0,0); c.text(cx+11,y+14,t,f,'#ffe9a4','mm')
def hand(c,x,y,s=1,hold=False):
    if hold:
        for k in(8.5,5.5): c.fill(ell(x,y,k*s*1.1,k*s*.8),'#a4ecff'); c.fill(ell(x,y,(k-1.4)*s*1.1,(k-1.4)*s*.8),'#1f4f7e')
    c.part([cap(x,y,x,y+10*s,2.3*s)[0],spl((x-5*s,y+11*s),(x-2*s,y+7*s),(x+7*s,y+7.4*s),(x+8.4*s,y+11*s),(x+6*s,y+18*s),(x-2*s,y+18*s))[0]],ramp('#b48a68','#ecd0a8','#fff2dc'))
def P(c,f,x,y,flip=False,s=1,w=130,h=120,ox=60,oy=95,ol=True,**k):
    o,r=spr(w,h,ox,oy,f,s,ol,**k); c.paste(o,int(x-(w-1-ox if flip else ox)),int(y-oy),flip)
    if r is not None and np.ndim(r)==1 and len(r)==2: X=(w-1-r[0]) if flip else r[0]; return x-(w-1-ox if flip else ox)+X,y-oy+r[1]
def shadow(c,x,y,w):
    yy,xx=np.mgrid[0:c.h,0:c.w]; m=((xx-x)/w)**2+((yy-y)/2.2)**2<1; c.a[m,:3]=(c.a[m,:3]*.55).astype(np.uint8)
def shafts(c,items,col,a=.16):
    yy,xx=np.mgrid[0:c.h,0:c.w]; by=np.tile(BAYER,(c.h//4+1,c.w//4+1))[:c.h,:c.w]
    for x,w,k,y1 in items:
        u=(xx-(x+yy*k))/w; v=np.clip(1-abs(u),0,1)*np.clip(1-yy/y1,0,1); v=np.floor(v*4+by)/4*a; c.a[...,:3]=(c.a[...,:3]*(1-v[...,None])+np.array(hx(col))*v[...,None]).astype(np.uint8)
def fire(c,x,y,n,dx,dy=0,start=22):
    P(c,flash,x+1,y,ol=False,w=30,h=24,ox=8,oy=12)
    for i in range(n): P(c,shotp,x+start+i*dx,y+i*dy,w=30,h=16,ox=18,oy=8)
def eb(c,*pts):
    for x,y in pts: P(c,shote,x,y,w=20,h=20,ox=10,oy=10)

# ---------- simple, bright scenery: flat shapes, no noise, no dithering
def bands(c,cols,y1=H):
    n=len(cols); e=[int(y1*(i/n)**.9) for i in range(n+1)]
    for i in range(n): c.rect(0,e[i],W,e[i+1]-e[i],cols[i])
def puff(c,x,y,w,a='#ffffff',b='#e4f3fa'):
    h=w*.2
    for col,dy in((b,h*.22),(a,0)):
        sh=[ell(x+u*w,y-v*h+dy,r*w,r*w*.8)[0] for u,v,r in((-.3,0,.14),(-.08,.55,.2),(.16,.4,.17),(.34,0,.12))]+[cap(x-.36*w,y+.08*w+dy,x+.38*w,y+.08*w+dy,.075*w)[0]]
        c.fill(sh,col)
    c.fill([cap(x-.42*w,y+.12*w,x+.44*w,y+.12*w,.035*w)[0]],b)
def hill(c,pts,col,hi=None,base=H):
    p=spl(*pts,closed=False)[0]
    if hi: c.fill([np.r_[p,[[pts[-1][0],base],[pts[0][0],base]]]],hi); p=p+[0,5]
    c.fill([np.r_[p,[[pts[-1][0],base],[pts[0][0],base]]]],col)
def tree(c,x,y,h,a='#6cc46a',b='#4fae62',d='#94dc7c',t='#a8744c'):
    c.fill(poly((x-h*.05,y),(x-h*.035,y-h*.5),(x+h*.035,y-h*.5),(x+h*.05,y)),t)
    B=[(-.2,.55,.2),(.2,.55,.2),(0,.76,.24),(0,.56,.22)]
    c.fill([ell(x+u*h,y-v*h+h*.04,r*h)[0] for u,v,r in B],b); c.fill([ell(x+u*h+h*.02,y-v*h-h*.02,r*h*.88)[0] for u,v,r in B],a); c.fill(ell(x+h*.08,y-h*.84,h*.1,h*.07),d)
def bam(c,x,y,h,lean=0,w=3,a='#8ccf5c',b='#64ac4c',lf='#6fc060',lf2='#a4e07c',n=6,seed=0):
    g=rng(seed); f=lambda t:(x+lean*h*t*t,y-h*t)
    c.fill(strip([f(t) for t in(0,.33,.66,1)],w,w*.55),a)
    for k in range(1,int(h/16)): X,Y=f(k*16/h); c.fill(poly((X-w*.6,Y),(X+w*.6,Y),(X+w*.6,Y+1.2),(X-w*.6,Y+1.2)),b)
    for i in range(n):
        t=.45+.55*(i+.5)/n; X,Y=f(t); s=1 if i%2 else -1; L=h*.05+7
        for j,an in enumerate((.15,.6,1.05)):
            q=rot(spl((X,Y),(X+L*.5,Y-L*.16),(X+L*1.15,Y),(X+L*.5,Y+L*.16)),an+g.uniform(-.1,.1),X,Y)
            if s<0: q=[np.c_[2*X-p[:,0],p[:,1]] for p in q]
            c.fill(q,lf2 if j==0 else lf)
def ground(c,x0,x1,y,soil_='#e2ab74',dark='#cf935f',grass='#7fd05c',gd='#5db450',hi='#b4ec80'):
    c.rect(x0,y,x1-x0,H-y,soil_); g=rng(int(y+x0))
    c.fill([np.r_[spl(*[(x,y+42+(5 if i%2 else -3)) for i,x in enumerate(range(int(x0),int(x1)+40,40))],closed=False)[0],[[x1+30,H+5],[x0,H+5]]]],dark)
    for i in range(int((x1-x0)/70)): X=x0+30+i*70+g.uniform(-14,14); Y=y+26+(i%2)*26; c.fill(ell(X,Y,5,3),'#f2c796' if i%2 else '#b97f52')
    c.rect(x0,y,x1-x0,8,grass); c.rect(x0,y,x1-x0,2,hi)
    for X in np.arange(x0+5,x1-2,12): c.fill(ell(X,y+8,6,4),grass)
    if x0>0: c.rect(x0,y+8,2,H,'#b97f52')
    if x1<W: c.rect(x1-2,y+8,2,H,'#b97f52')
def sprig(c,x,y,s=1,col='#5db450',hi='#b4ec80'):
    for a,l,k in((-.6,7,col),(0,10,hi),(.6,7,col)): c.fill(rot(spl((x-1.3*s,y),(x,y-l*s),(x+1.3*s,y)),a,x,y),k)
def flower(c,x,y,col='#ff9ec0'):
    c.fill(cap(x,y,x,y-7,.6),'#5db450'); c.fill([ell(x+2.2*math.cos(a),y-9+2.2*math.sin(a),1.7)[0] for a in np.arange(5)*1.257],col); c.fill(ell(x,y-9,1.2),'#ffe27a')
def hut(c,x,y,w,wall='#fff0cc',rf='#f0a860',rd='#dc8c48'):
    h=w*.34; c.rect(x-w/2,y-h,w,h,wall); c.rect(x-w*.08,y-h*.72,w*.17,h*.72,'#b07a54'); c.rect(x-w*.36,y-h*.68,w*.16,h*.34,'#8ec8d8'); c.rect(x+w*.22,y-h*.68,w*.16,h*.34,'#8ec8d8')
    c.fill(poly((x-w*.62,y-h*.9),(x-w*.4,y-h*1.9),(x+w*.4,y-h*1.9),(x+w*.62,y-h*.9)),rf); c.fill(poly((x-w*.62,y-h*.9),(x-w*.59,y-h*1.08),(x+w*.59,y-h*1.08),(x+w*.62,y-h*.9)),rd)
def pond(c,x0,x1,y0,y1,a='#8edcea',b='#b8eef4'):
    c.rect(x0,y0,x1-x0,y1-y0,a); g=rng(int(y0))
    for i in range(int((x1-x0)*(y1-y0)/900)): X=g.uniform(x0,x1-26); Y=int(g.uniform(y0+3,y1-3)); c.rect(X,Y,g.integers(10,26),1,b)
def lily(c,x,y,s,fl=True):
    c.fill(ell(x,y,s*1.6,s*.5),'#4fae7a'); c.fill(ell(x-.4,y-.8,s*1.4,s*.38),'#7fd49a')
    if fl:
        for a,k in((-.8,'#f58cb4'),(.8,'#f58cb4'),(0,'#ffc4da')): c.fill(rot(spl((x,y-1),(x-s*.36,y-s*.6),(x,y-s*1.3),(x+s*.36,y-s*.6)),a,x,y-1),k)
RF='#f28c5c'; RD='#d8704a'; RL='#ffb07c'
def sroof(c,x0,x1,ye,yr,up,ins):
    w=x1-x0; p=[(x0-7,ye-up),(x0+w*.14,ye),(x1-w*.14,ye),(x1+7,ye-up),(x1-ins*.5,(ye+yr)/2+1),(x1-ins,yr),(x0+ins,yr),(x0+ins*.5,(ye+yr)/2+1)]
    c.fill(poly(*p),RF)
    for X in np.arange(x0+ins,x1-ins+1,9): c.fill(cap(X,yr+1,x0+(X-x0-ins)*w/(w-2*ins),ye-2,.6),RD)
    c.fill(strip([(x0-8,ye-up-1),(x0+w*.14,ye+1),(x1-w*.14,ye+1),(x1+8,ye-up-1)],3),RD); c.fill(cap(x0+ins-3,yr,x1-ins+3,yr,2.2),RL)
def sgate(c,cx,y,txt):
    W1,W2,W3='#fff2d2','#f4dcb0','#e0bf90'
    for s in(-1,1):
        a,b=sorted((cx+s*46,cx+s*90)); c.rect(a,y-44,b-a,44,W2); c.rect(a-2,y-49,b-a+4,6,RF); c.rect(a-2,y-44,b-a+4,2,RD); e=cx+s*90; c.rect(e-6,y-58,12,58,W1); c.rect(e-8,y-61,16,4,W3); c.fill(ell(e,y-66,5),RF)
    c.rect(cx-48,y-92,96,92,W1); c.rect(cx+30,y-92,18,92,W2)
    ar=lambda r,h:[(cx-r,y),(cx-r,y-h)]+[(cx-r*math.cos(t),y-h-r*.95*math.sin(t)) for t in np.linspace(0,math.pi,20)]+[(cx+r,y-h),(cx+r,y)]
    c.fill(poly(*ar(29,42)),W3); m,x0,y0=c.mask(poly(*ar(24,42)))
    ins=Cv(W,H,'#d8f4f8'); hill(ins,[(cx-40,y-26),(cx,y-34),(cx+40,y-26)],'#a8e08c'); hut(ins,cx+3,y-20,26); ins.rect(0,y-20,W,30,'#8cd468'); ins.fill(poly((cx-6,y-20),(cx+4,y-20),(cx+18,y),(cx-20,y)),'#f4d49c'); q=ins.a[y0:y0+m.shape[0],x0:x0+m.shape[1]]; c.a[y0:y0+m.shape[0],x0:x0+m.shape[1]][m]=q[m]
    c.rect(cx-52,y-96,104,5,W3); sroof(c,cx-54,cx+54,y-96,y-112,7,14)
    c.rect(cx-26,y-134,52,23,W1); c.rect(cx+14,y-134,12,23,W2); c.fill(ell(cx,y-122,8),RF); c.fill(ell(cx,y-122,5.6),'#ffe08a'); sroof(c,cx-34,cx+34,y-134,y-151,8,12)
    c.rect(cx-34,y-88,68,15,'#3f9a94'); c.text(cx,y-80,txt,VT(13),'#fff6da','mm')
SKY=['#8fd6f6','#a6e0f8','#bdeafa','#d4f3fb','#e9faf9']
def sun(c,x,y,r=20): c.fill(ell(x,y,r*1.5),'#eefbe8'); c.fill(ell(x,y,r),'#fff3b0'); c.fill(ell(x,y,r*.82),'#fffbdc')
def rocks(c,ps,col='#a9dcd6',hi='#c4eae2'):
    for x,y,w,h in ps:
        c.fill(spl((x-w/2,y),(x-w*.42,y-h*.55),(x-w*.12,y-h),(x+w*.16,y-h*.94),(x+w*.42,y-h*.5),(x+w/2,y)),col); c.fill(spl((x-w*.02,y-h*.9),(x+w*.14,y-h*.86),(x+w*.3,y-h*.5),(x+w*.12,y-h*.55)),hi)
def coins(c,pts):
    s=Cv(W,H); [coin(s,x,y,5.4,0) for x,y in pts]; s.outline('#7a4a18'); c.paste(s,0,0)
def cry(c,x,y): b=Cv(W,H); b.text(x,y,'CỨU  VỚI',VT(),'#ffffff','mm',ol=INK); c.paste(b,0,0)
def sh_(c,x,y,w):
    c.fill(ell(x,y+1,w,2.2),'#5aa84c')
def tshot(c,x,y,a,n,d):
    for i in range(n):
        k=Cv(34,34); k.at(20,17,1,rt=a); shotp(k); k.pop(); k.outline(); c.paste(k,int(x+(16+i*d)*math.cos(a)-20),int(y+(16+i*d)*math.sin(a)-17))
def scare(c,x,y):
    o=Cv(80,90); o.at(40,86); o.line(0,0,0,-56,2.4,WOOD[2]); o.line(-22,-44,22,-44,2.2,WOOD[2]); o.part(spl((-20,-47),(20,-47),(21,-39),(11,-38),(12,-18),(-12,-18),(-11,-38),(-21,-39)),rp('#5f7f9a')); o.part(ell(0,-54,6),PLA); o.part(poly((-14,-56),(0,-69),(14,-56),(0,-54)),ramp('#7a5a2a','#b48c44','#e0c070','#f8e6a4')); o.fill(ell(2,-52,.9),INK); o.fill(ell(5,-52,.9),INK)
    for s_ in(-1,1): o.fill(cap(s_*22,-44,s_*26,-41,.8),'#e0c070'); o.fill(cap(s_*22,-44,s_*26,-46,.8),'#e0c070')
    o.outline(); c.paste(o,x-40,y-86)
def man1():
    c=Cv(W,H,'#fff'); bands(c,SKY,236); sun(c,556,92); [puff(c,*p) for p in((110,84,96),(300,70,70),(440,112,60))]
    rocks(c,[(180,222,110,74),(250,222,90,50),(560,222,130,62)]); hill(c,[(-10,214),(140,196),(320,214),(480,198),(650,212)],'#a4e098','#bcecaa')
    for x,s in((214,24),(282,30)): hut(c,x,220,s)
    for x,h in((150,40),(330,44),(600,46)): tree(c,x,222,h)
    c.rect(0,220,W,64,'#98dc7c'); pond(c,0,W,240,272); [lily(c,*p) for p in((120,258,7),(250,264,8),(318,252,6))]; c.rect(0,272,W,14,'#8cd468')
    tree(c,56,286,170); sgate(c,434,284,'LÀNG  TRE')
    for i,(x,h,l) in enumerate(((566,150,-.06),(584,178,.02),(606,160,.1),(628,186,.06))): bam(c,x,286,h,l,4,seed=i)
    ground(c,0,286,284); c.rect(286,284,46,38,'#b8e6ea'); pond(c,286,332,322,H,'#6cc8de','#a8e8f0'); ground(c,332,W,284); [sprig(c,x,284) for x in(96,232,352,528)]; [flower(c,x,284,k) for x,k in((120,'#ff9ec0'),(262,'#fff'),(370,'#ff9ec0'))]
    coins(c,[(268+t*16.8,240-math.sin(t/5*math.pi)*34) for t in range(6)])
    sh_(c,190,284,14); q=P(c,hero,188,284,**RUN[0]); fire(c,*q,3,40)
    for x,p in((424,0),(500,1)): sh_(c,x,284,13); P(c,linh,x,284,True,ph=p)
    eb(c,(372,262)); sh_(c,600,284,9); P(c,dan,600,284,True,help=True,kind='m'); cry(c,600,232)
    prompt(c,262,132,'CHẠM ĐỂ NHẢY QUA HỐ'); hud(c); return c
def ricef(c,y,h,a,b,st,off=0):
    c.rect(0,y,W,h,a)
    for X in range(off,W+st,st): c.fill(ell(X,y+1,st*.56,5),a)
    for X in range(off,W+st,st): c.fill(rot(cap(X-2,y+7,X+3,y+4,1),0,X,y),b)
def man2():
    c=Cv(W,H,'#fff'); bands(c,SKY,190); sun(c,70,84); [puff(c,*p) for p in((190,92,110),(400,66,80),(570,104,100))]
    hill(c,[(-10,176),(120,146),(270,176),(430,152),(650,178)],'#a9dcd6','#c0e8e0'); hill(c,[(-10,190),(160,176),(330,190),(520,174),(650,186)],'#a4e098','#bcecaa')
    for x,h in((40,40),(96,34),(500,42),(620,38)): tree(c,x,196,h)
    hut(c,270,196,34); hut(c,560,196,32)
    ricef(c,198,20,'#ffeb9a','#fff6c4',20); ricef(c,216,24,'#ffe27c','#fff1b0',24,8); ricef(c,238,50,'#fbd562','#ffeaa0',30)
    for x,s in((590,22),(628,16)): c.fill(spl((x-s,284),(x-s*.9,284-s),(x,284-s*1.7),(x+s*.9,284-s),(x+s,284)),'#f4bf58'); c.fill(spl((x-s*.1,284-s*1.5),(x+s*.6,284-s),(x+s*.7,284-s*.3),(x+s*.3,284-s*.8)),'#ffd984'); c.fill(cap(x,284-s*1.9,x,284-s*1.5,1.3),'#a8744c')
    for i,(x,y) in enumerate(((270,130),(300,120),(326,134))): egret(c,x,y,1.3,i)
    scare(c,392,286); ground(c,0,W,284); [sprig(c,x,284) for x in(60,120,340,560)]; [flower(c,x,284,'#fff') for x in(84,440)]
    c.part(spl((194,286),(197,268),(212,260),(228,263),(236,286)),ramp('#a8744c','#c89060','#e2ab74','#f2c796')); sprig(c,214,261,.8)
    sh_(c,172,284,15); q=P(c,hero,170,284,**{**DUCK,'gun':'rapid','gp':(10,-16),'ga':-.3}); tshot(c,*q,-.3,2,38)
    P(c,chuon,430,140,True,w=90,h=70,ox=50,oy=40); P(c,bomb,418,176,w=20,h=24,ox=10,oy=12)
    sh_(c,500,284,13); P(c,linh,500,284,True); P(c,flash,476,261,True,ol=False,w=30,h=24,ox=8,oy=12); eb(c,(440,244),(356,239),(120,232))
    sh_(c,300,284,10); P(c,dan,300,284,help=True); cry(c,300,230); coins(c,[(332+i*16,268) for i in range(3)])
    prompt(c,170,186,'GIỮ ĐỂ NÚP ĐẠN',True); hud(c,hp=4,gun_='rapid',ammo='112',nade=4,skill=.4,xu='0346',vill=(1,3)); return c
def splat(c,x0,x1,y):
    for x in(x0+8,x1-8): c.fill(poly((x-2.5,y),(x+2.5,y),(x+2.5,290),(x-2.5,290)),'#c89a54'); [c.rect(x-3,k,6,1,'#a87c40') for k in range(int(y)+20,284,20)]
    c.fill(cap(x0-3,y+3,x1+3,y+3,3.4),'#f0c878'); c.fill(cap(x0-3,y+1.2,x1+3,y+1.2,1.2),'#ffe4a4'); [c.rect(x,y,1,6,'#c89a54') for x in range(int(x0)+4,int(x1),12)]
def man3():
    c=Cv(W,H,'#fff'); bands(c,['#c4f0e4','#d2f5e4','#e0f9e6','#ecfce9'],288); puff(c,430,96,90,'#ffffff','#e4f8ee')
    for i in range(12): bam(c,20+i*55+(i%3)*8,290,250+(i*37)%60,.02*((i%3)-1),4,'#c0ecc0','#aee0b2','#b4e6b8','#c8f0c4',5,i)
    hill(c,[(-10,262),(160,246),(330,262),(500,244),(650,260)],'#b4eaa4','#c8f2b4')
    for i,(x,h,l) in enumerate(((22,300,.03),(52,270,-.03),(334,300,.02),(600,300,-.03),(626,270,.02))): bam(c,x,290,h,l,6,n=7,seed=20+i)
    ground(c,0,W,288); [sprig(c,x,288) for x in(100,170,300,580)]; [flower(c,x,288) for x in(130,560)]
    splat(c,190,300,214); splat(c,380,560,184); coins(c,[(276+t*18,160-math.sin(t/4*math.pi)*26) for t in range(5)])
    q=P(c,hero,220,182,**{**JUMP,'gun':'shot'}); fire(c,*q,2,44)
    for r,yy in((13,190),(9,196)): c.fill(ell(220,yy,r,2.2),'#ffffff')
    sh_(c,470,288,15); P(c,linh,470,288,True,shield=True); P(c,linh,452,184,True,ph=2); eb(c,(400,163))
    P(c,dan,530,184,True,help=True); cry(c,526,132); sh_(c,350,288,14); P(c,coc,350,288,True); P(c,boom,424,268,ol=False,s=.95,w=80,h=80,ox=40,oy=44,seed=3)
    prompt(c,214,92,'CHẠM 2 LẦN: NHẢY ĐÔI'); hud(c,hp=4,gun_='shot',ammo='21',nade=2,skill=.86,xu='0592',vill=(2,3)); return c
def rider(c,x,y,s=1.18,**k):
    o,_=spr(150,130,64,112,trau,s); c.paste(o,x-64,y-112)
    h_,_=spr(90,90,38,66,hero,1,hip=(0,-16),ch=(1.4,-26.6),hd=(3.6,-37.4),ff=(8.6,-4.6),fb=(-5,-3.6),gp=(9,-24),ga=-.3,tail=1,**k); X,Y=int(x-4),int(y-50*s+17); c.paste(h_,X-38,Y-66); return X+25,Y-30
def man4():
    c=Cv(W,H,'#fff'); bands(c,['#a8dcf6','#c4e8f6','#ffe9cc','#ffdcb4','#ffd0a4'],214); c.fill(ell(440,176,38),'#ffe6a4'); c.fill(ell(440,176,31),'#fff4c8')
    [puff(c,*p,'#fff8f0','#ffe4d4') for p in((100,86,110),(300,66,80),(570,90,110))]
    rocks(c,[(90,206,130,64),(170,206,90,40),(590,206,120,54)],'#e6b8c4','#f2ccd0'); hill(c,[(-10,206),(200,190),(380,206),(560,192),(650,204)],'#b0dca0','#c8eab0')
    for x,h in((30,42),(250,38),(530,40)): tree(c,x,212,h,'#8ccc8c','#74b880','#b0e0a0')
    hut(c,300,212,32); pond(c,0,W,212,300,'#b4e4ec','#dcf6f6')
    for y,st,s in((232,34,.7),(254,42,.9),(278,52,1.1)):
        c.rect(0,y,W,2,'#dcb47c'); [sprig(c,x+(y%17),y,s,'#6cc060','#a8e47c') for x in range(0,W,st)]
    ground(c,0,W,298); sh_(c,190,298,42); a=rider(c,190,298); P(c,flash,a[0]+1,a[1],ol=False,w=30,h=24,ox=8,oy=12); tshot(c,*a,-.3,3,42)
    mz=(190+36*1.18+4,298-19.5*1.18); P(c,flash,mz[0],mz[1],ol=False,s=1.5,w=60,h=40,ox=10,oy=20)
    k=Cv(40,24); k.at(26,12,2); shotp(k); k.pop(); k.outline(); c.paste(k,int(mz[0]+34),int(mz[1]-12))
    P(c,coc,380,256,True,air=True); P(c,boom,456,276,ol=False,s=1.2,w=110,h=110,ox=55,oy=55,seed=5); sh_(c,560,298,13); P(c,linh,560,298,True); eb(c,(520,277))
    P(c,chuon,400,112,True,w=90,h=70,ox=50,oy=40); P(c,chuon,540,136,True,ph=2,w=90,h=70,ox=50,oy=40); P(c,bomb,388,150,w=20,h=24,ox=10,oy=12)
    prompt(c,480,176,'CHẠM: TRÂU NHẢY'); hud(c,nade=5,skill=1,xu='0815'); return c
def title(c,cx,rows,cols=('#ffffff','#fff0a8','#ffd24a','#ffb02e')):
    m=np.zeros((H,W),bool)
    for t,y,z in rows:
        f=BU(z); o=Image.new('L',(W,H)); ImageDraw.Draw(o).text((cx-int(f.getlength(t))//2,y),t,font=f,fill=255); a=np.asarray(o)>=128; m|=a
        ys=np.where(a.any(1))[0]
    k=nd.binary_dilation(m,np.ones((3,3)),iterations=3); d=k.copy()
    for i in range(5): d|=np.roll(k,i,0)
    c.a[d,:3]=hx('#1f5fae'); c.a[k,:3]=hx('#2f7fd8')
    yy=np.mgrid[0:H,0:W][0]
    for t,y,z in rows:
        f=BU(z); o=Image.new('L',(W,H)); ImageDraw.Draw(o).text((cx-int(f.getlength(t))//2,y),t,font=f,fill=255); a=np.asarray(o)>=128; ys=np.where(a.any(1))[0]; i=np.clip(((yy-ys[0])/(ys[-1]-ys[0])*4).astype(int),0,3); c.a[a,:3]=ramp(*cols)[i][a]
def man0():
    c=Cv(W,H,'#fff'); bands(c,SKY,250); cx,cy=214,140; r=106
    for k,col in((1,'#fff0b4'),(.93,'#ffe08a'),(.9,'#fff3c4'),(.7,'#ffe08a'),(.67,'#fff7d6')): c.fill(ell(cx,cy,r*k,n=80),col)
    c.fill(poly(*[(cx+r*(.5 if i%2==0 else .2)*math.cos(i*math.pi/14),cy+r*(.5 if i%2==0 else .2)*math.sin(i*math.pi/14)) for i in range(28)]),'#ffd76c')
    for i in range(8):
        a=i*math.pi/4+.2; c.at(cx+r*.8*math.cos(a),cy+r*.8*math.sin(a),1.1,rt=a+math.pi/2)
        for q in(((-11,0),(-4,-2.2),(3,-1.6),(8,-3.4),(13,-2.4),(8,-1.2),(4,1.6),(-4,1.6)),((-3,-1),(-8,-7),(2,-1)),((-1,1),(-6,6),(3,1))): c.fill(poly(*q),'#f4bf58')
        c.pop()
    [puff(c,*p) for p in((60,96,100),(380,196,90),(590,176,100))]
    rocks(c,[(400,248,110,56),(600,248,120,48)]); hill(c,[(-10,240),(200,226),(420,240),(650,226)],'#a4e098','#bcecaa')
    for x,s in((400,34),(470,30),(560,34)): hut(c,x,246,s)
    for x,h in((360,44),(436,48),(518,42),(616,52)): tree(c,x,248,h)
    pond(c,0,W,248,H); [lily(c,*p) for p in((350,316,9),(420,336,10),(600,334,10),(604,270,7),(340,270,6))]
    hill(c,[(-20,296),(70,284),(180,290),(270,308),(330,350),(345,375)],'#7fd05c','#b4ec80'); [sprig(c,x,y,1.3) for x,y in((20,312),(90,330),(150,318),(250,336),(200,346))]; [flower(c,x,y,k) for x,y,k in((50,336,'#ff9ec0'),(120,346,'#fff'),(284,346,'#ff9ec0'))]
    o,_=spr(300,250,130,226,trau,1.8); c.paste(o,88-130,302-226); o,_=spr(300,270,120,250,hero,3.7,**{**STAND,'ga':-.18,'tail':.8}); c.paste(o,218-120,316-250)
    for i,(x,h,l) in enumerate(((4,300,.05),(636,280,-.05))): bam(c,x,H,h,l,7,n=7,seed=50+i)
    title(c,466,(('ĐỘI',28,34),('LẠC HỒNG',66,54)))
    panel(c,368,266,196,30); s=Cv(W,H); hand(s,388,273,.9); s.outline(); c.paste(s,0,0); c.text(478,282,'CHẠM  ĐỂ  BẮT  ĐẦU',VT(17),'#ffe9a4','mm')
    panel(c,W-74,8,30,22); c.text(W-59,20,'12+',VT(),'#ffffff','mm'); panel(c,W-38,8,26,22); s=Cv(W,H); gx,gy=W-25,19
    s.part(ell(gx,gy,5.2),BRZ); [s.part(rot(poly((gx-1.5,gy-7.5),(gx+1.5,gy-7.5),(gx+1.5,gy-4),(gx-1.5,gy-4)),i*math.pi/4,gx,gy),BRZ,edge=False) for i in range(8)]; s.fill(ell(gx,gy,2.2),INK); c.paste(s,0,0); return c
if __name__=='__main__':
    import sys
    for n in sys.argv[1:] or '01234': globals()['man'+n]().img(2).convert('RGB').save(f'/tmp/s{n}.png')
