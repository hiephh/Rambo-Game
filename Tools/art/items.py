from scenes2 import *
def save(c,n,k=1):
    im=c.img(1); b=im.getbbox(); im=im.crop(b); im=im.resize((im.width*k,im.height*k),Image.NEAREST); im.save(n+'.png'); return im.size
def chung(c):
    L=ramp('#143420','#1f5a30','#37803a','#5ea64a','#94cc66'); c.part(poly((-13,-11),(9,-13),(13,-9),(13,11),(-9,13),(-13,10)),L,R=5)
    c.part(poly((-13,-11),(9,-13),(13,-9),(-9,-7)),L,bias=.25); 
    for a in((-13,-1,-9,2.6),(-9,2.6,13,.6),(-2,-12,2,-8),(2,-8,2,12)): c.line(*a,1.5,'#f4dc9a')
    c.fill(ell(2,1.8,1.9),'#f4dc9a')
    c.at(*c.tr([(15,-15)])[0],c.s*.8); heart(c,0,0,.9); c.pop()
def crate(c):
    c.part(poly((-17,-10),(17,-10),(17,14),(-17,14)),WOOD,R=3)
    for y in(-4,2,8): c.line(-16,y,16,y,.8,WOOD[0])
    for x in(-17,12.4): c.part(poly((x,-10),(x+4.6,-10),(x+4.6,14),(x,14)),BRZ)
    c.part(poly((-19,-14),(19,-14),(18,-8.6),(-18,-8.6)),WOOD,bias=.2); drumface(c,0,2,7.4)
    c.part(cap(-5,-17,5,-17,1.2),LEATH); c.part(cap(-5,-17,-6,-14,1.1),LEATH); c.part(cap(5,-17,6,-14,1.1),LEATH)
def flag(c):
    c.part(cap(-12,20,-12,-20,1.5),BAM); c.part(ell(-12,-21.5,2.6),BRZ)
    for k,col in((1,'#2f6f9e'),(.8,'#4f9a4a'),(.6,'#e8c84a'),(.4,'#d8d4c8'),(.2,'#a8407c')):
        c.part(poly((4-15*k,-3-14*k),(4+17*k,-3-12*k),(4+15*k,-3+15*k),(4-15*k,-3+13*k)),rp(col),R=2,edge=False)
    for i in range(6): t=i/5; c.part(poly((19+2*(i%2),-15+t*27),(25,-13+t*27),(19,-11+t*27)),rp('#2f6f9e'))
def star(c):
    p=[(17*(1 if i%2==0 else .46)*math.sin(i*math.pi/5),-17*(1 if i%2==0 else .46)*math.cos(i*math.pi/5)) for i in range(10)]; c.part(poly(*p),BRZ,R=6); c.part(poly(*[(x*.62,y*.62) for x,y in p]),BRZ,bias=.25,edge=False)
def nade(c): grenade(c,0,3,12)
def xu(c):
    c.part(ell(0,0,15),BRZ,R=3)
    for k,i in((.8,1),(.72,3)): c.fill(ell(0,0,15*k),BRZ[i])
    c.fill(poly((-5,-5),(5,-5),(5,5),(-5,5)),BRZ[1]); c.fill(poly((-3.8,-3.8),(3.8,-3.8),(3.8,3.8),(-3.8,3.8)),INK)
    for a in range(4): c.at(*c.tr([(0,0)])[0],c.s,rt=a*math.pi/2); c.fill(cap(-2.6,-8,2.6,-8,.7),BRZ[1]); c.fill(cap(0,-9.6,0,-6.6,.6),BRZ[1]); c.pop()
def nothan(c):
    for i in(-1,0,1):
        y=i*8; c.part(cap(-20,y,12,y,.9),WOOD); c.part(poly((11,y-3.4),(20,y),(11,y+3.4)),ramp('#1f5fae','#3fb7e8','#a4ecff','#ffffff')); c.part(poly((-22,y-3),(-16,y-.6),(-16,y+.6),(-22,y+3)),WHT)
        c.fill(cap(-12,y-2.4,4,y-2.4,.4),'#a4ecff')

def g_non(c):
    c.part(poly((-19,5),(0,-13),(19,5),(0,8)),STEEL,R=6); c.part(strip([(-18.4,5),(0,8),(18.4,5)],2),BRZ); c.part(poly((-5,-8.6),(0,-13.6),(5,-8.6),(0,-7.4)),BRZ); c.part(strip([(-7,8),(0,16),(7,8)],1.3),rp('#ee7f2c'))
def g_giap(c):
    for k in range(7): u=-12+k*4; c.part(cap(u,-10+abs(u)*.1,u*.94,12-abs(u)*.16,2),BAM,bias=.1-.12*(k%2))
    for x in(-9,9): c.part(strip([(x,-9),(x*.8,-15),(x*.35,-16)],3),LEATH)
    for y in(-5,7): c.part(strip([(-14,y),(0,y+1.4),(14,y)],2.2),LEATH)
    drumface(c,0,1,5.6)
def g_giay(c):
    c.at(*c.tr([(1,4)])[0],c.s*2.9); foot(c,-1,0,0,True); c.pop()
def g_gang(c):
    c.part(spl((-9,14),(-10,4),(9,4),(8,14)),LEATH); c.part(spl((-10,5),(-12,-6),(-8,-14),(7,-14),(12,-6),(9,5)),BRZ,R=6)
    for x in(-7,-2,3,8): c.part(ell(x-.5,-11,2.7,3.4),BRZ,bias=.1)
    c.part(spl((-12,-2),(-15,-6),(-12,-9),(-6,-4),(-5,1)),BRZ,bias=.15); drumface(c,1,-2,4.6)
def g_khien(c): 
    c.part(ell(0,0,17),BRZ,R=4)
    for k,i in((.82,1),(.75,3),(.5,1),(.44,4)): c.fill(ell(0,0,17*k),BRZ[i])
    c.fill(poly(*[(17*(.4 if i%2==0 else .16)*math.cos(i*math.pi/10),17*(.4 if i%2==0 else .16)*math.sin(i*math.pi/10)) for i in range(20)]),BRZ[1])
    for i in range(14): a=i*math.pi/7; c.fill(ell(17*.63*math.cos(a),17*.63*math.sin(a),.9),BRZ[1])
def g_gui(c): pack(c,0,1,2.2); c.at(*c.tr([(2,-15)])[0],c.s); grenade(c,-5,0,4.4); grenade(c,4,1,4.4); c.pop(); c.part(spl((-10,-7),(8,-9),(8.6,-3),(-10.4,-1)),BAMY); c.part(cap(-9,-12+3,7,-10.6,1.8),LEATH)
def g_dh(c):
    for y in(-15,9): c.part(poly((-5,y),(5,y),(4.4,y+8),(-4.4,y+8)),RUB)
    c.part(ell(0,0,10.6),BLU); c.part(ell(0,0,8.4),STEEL); c.fill(ell(0,0,7),'#dff6fa')
    c.part([strip([(-3.6,-3.6),(-3.8,1.6),(0,4),(3.8,1.6),(3.6,-3.6)],2.6)[0]],rp('#e8485a'),edge=False); 
    for x in(-3.6,3.6): c.fill(ell(x,-3.6,1.4),'#ffffff')
def g_dieu(c):
    c.part(strip([(-2,8),(-8,14),(0,16),(-5,21)],1.4),rp('#2f7fd8')); c.part(spl((0,-13),(9,-8),(21,-7),(13,2),(4,5),(0,11),(-4,5),(-13,2),(-21,-7),(-9,-8)),rp('#ff9ab8'),R=4)
    c.part(spl((0,-9),(6,-5),(13,-5),(7,0),(0,6),(-7,0),(-13,-5),(-6,-5)),rp('#ffe08a'),R=4); drumface(c,0,-1.6,3.8); c.fill(cap(-20,-6.4,20,-6.4,.4),'#a8744c')
