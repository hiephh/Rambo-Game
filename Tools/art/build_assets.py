"""Draws every sprite, background and thumbnail and packs them for Unity.

Run:  python3 Tools/art/build_assets.py
Output: Assets/Resources/Art/*  and Assets/Resources/Fonts/*
atlas.txt lines
  s name x y w h pivotX pivotY muzzleX muzzleY   (pixels, y down; pivot and muzzle from the sprite's top left)
  f char advance                                  (font advance in em, used by the core to lay out text)
"""
import math
import os
import shutil
import numpy as np
from PIL import Image
import scenes2 as S
from scenes2 import *
from items import chung, crate, flag, star, nade, xu, nothan, g_non, g_giap, g_giay, g_gang, g_khien, g_gui, g_dh, g_dieu
from fontTools.ttLib import TTFont

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), '..', '..'))
ART = os.path.join(ROOT, 'Assets', 'Resources', 'Art')
FONTS = os.path.join(ROOT, 'Assets', 'Resources', 'Fonts')
SPR = {}   # name -> (rgba, pivot, muzzle)


def add(name, cv, ox, oy, muzzle=None):
    a = cv.a
    ys, xs = np.where(a[..., 3] > 0)
    x0, y0, x1, y1 = xs.min(), ys.min(), xs.max() + 1, ys.max() + 1
    mz = muzzle if muzzle is not None else (ox, oy)
    SPR[name] = (a[y0:y1, x0:x1].copy(), (ox - x0, oy - y0), (mz[0] - x0, mz[1] - y0))


def one(name, f, s=1, w=170, h=150, ox=80, oy=115, ol=True, **k):
    c, r = spr(w, h, ox, oy, f, s, ol, **k)
    m = r if r is not None and np.ndim(r) == 1 and len(r) == 2 and r[0] is not None else None
    add(name, c, ox, oy, m)


def raw(name, w, h, ox, oy, draw, ol=False):
    c = Cv(w, h)
    draw(c)
    if ol:
        c.outline()
    add(name, c, ox, oy)


# ---------------------------------------------------------------- characters
GUNS = ('basic', 'rapid', 'shot', 'tube', 'bow', 'fire', 'phao', 'sam')
ANG = {'u': -.6, 'f': 0, 'd': .5}
# lower than the storyboard's crouch so that high bullets visibly pass over the head
LOW = dict(hip=(-3, -6.5), ch=(-.6, -12), hd=(1.6, -19.4), ff=(8, -1.5), fb=(-9, -1.5), gp=(6.4, -10), tail=.5)
POSES = {'r0': RUN[0], 'r1': RUN[1], 'r2': RUN[2], 'r3': RUN[3], 'j': JUMP, 'd': LOW}
RIDE = dict(hip=(0, -16), ch=(1.4, -26.6), hd=(3.6, -37.4), ff=(8.6, -4.6), fb=(-5, -3.6), gp=(9, -24), tail=1)


def linh_aim(c, ph=0):
    """Iron trooper with the rifle at eye level: its shots fly over a crouching hero."""
    L = [((6, 0), (-5, -1)), ((1, 0), (-2, -3)), ((-5, -1), (6, 0))][ph % 3]
    up = -10.5
    mleg(c, (-1.4, -11), L[1], -1, True)
    mleg(c, (1.4, -11), L[0], -1)
    c.part(cap(-8, -26, -8, -17, 3.4), RUST)
    c.part(cap(-9, -32, -9, -27, 1.2), IRON)
    c.part(cap(-10, -32.4, -8, -32.4, .9), IRON)
    c.part(spl((-6, -12), (-7.6, -19), (-6, -27), (0, -28.6), (6, -27), (7.4, -19), (6, -12), (0, -10.6)), DIRON)
    c.part(poly((-7.3, -17.6), (7.2, -17.6), (7, -15.4), (-7, -15.4)), BRZ)
    rivets(c, [(-4, -16.4), (0, -16.4), (4, -16.4)])
    c.part(ell(2.4, -22.4, 2.6), IRON)
    c.fill(ell(2.4, -22.4, 1.6), '#5a2a86')
    c.fill(ell(2.8, -22.8, .8), EYE)
    c.part(spl((-6, -29), (-6.8, -35), (-2, -39.6), (4, -39), (7.6, -34.6), (7.6, -29.6), (4, -27.6), (-3, -27.6)), IRON)
    c.part(poly((1, -37), (8.4, -36.6), (8.2, -33), (1, -33.2)), ramp('#0c0914', '#151022', '#201832'))
    eye(c, 5.2, -35, 1.25)
    c.part(spl((-7.4, -36), (-6, -40.6), (0, -43), (6, -40.8), (9.4, -37), (1, -38)), DIRON)
    c.part(poly((-1.4, -42), (.8, -46.6), (2.8, -42)), BRZ)
    c.part(poly((6, -25 + up + 1.5), (20, -24.6 + up + 1.5), (20, -21.4 + up + 1.5), (6, -20 + up + 1.5)), IRON)
    c.part(poly((19, -26 + up + 1.5), (22.4, -26.4 + up + 1.5), (22.4, -19.8 + up + 1.5), (19, -20.4 + up + 1.5)), RUST)
    c.part(cap(-3, -24.4, 3, -21, 2.2, 2), DIRON)
    c.part(cap(3, -21, 10, -29.5, 1.9, 1.7), IRON)
    c.part(ell(3, -21, 1.9), BRZ, bias=-.1)
    return c.tr([(22.4, -31.9)])[0]


def characters():
    for g in GUNS:
        for a, v in ANG.items():
            for p, k in POSES.items():
                one(f'h_{p}_{g}_{a}', hero, **{**k, 'gun': g, 'ga': v})
            one(f'h_ride_{g}_{a}', hero, **{**RIDE, 'gun': g, 'ga': v})
    one('h_stand', hero, **STAND)
    one('h_slash', hero, **SLASH)
    one('h_throw', hero, **THROW)
    one('h_skill', hero, **SKILL)
    one('hero_big', hero, 4.2, 300, 290, 120, 250, ga=-.08)
    one('hero_full', hero, 3.4, 300, 290, 120, 250, ga=-.08, gear=('non', 'giap', 'giay', 'gang', 'balo', 'khien'))
    for i in range(3):
        one(f'linh{i}', linh_aim, ph=i)
        one(f'khien{i}', linh, ph=i, shield=True)
    one('coc0', coc)
    one('coc1', coc, air=True)
    for i in range(4):
        one(f'chuon{i}', chuon, ph=i * 1.57)
    one('bomb', bomb)
    for k in 'fm':
        one(f'dan_{k}0', dan, kind=k, help=True)
        one(f'dan_{k}1', dan, kind=k)
    for i in range(2):
        one(f'trau{i}', trau, 1.18, 190, 150, 80, 125, ph=i)

    def hat(c):
        c.at(40, 40)
        x = y = 0
        c.part(poly((x-13.6, y-2.4), (x+.4, y-14.4), (x+14, y-3), (x+.4, y-.8)), STEEL, R=6)
        c.part(strip([(x-13, y-2.6), (x+.4, y-1), (x+13.4, y-3.2)], 1.5), BRZ)
        c.part(poly((x-3.2, y-11.4), (x+.4, y-14.8), (x+4, y-11.5), (x+.4, y-10.6)), BRZ)
        c.pop()
    raw('hat', 80, 80, 40, 40, hat, True)
    one('shield', lambda c: shield(c, 0, 0, 8.6), 1, 60, 60, 30, 30)
    one('kite', g_dieu, 1, 80, 80, 40, 40)


# ---------------------------------------------------------------- effects, items, interface
def bolt_piece(c):
    c.fill(poly((0, 4), (9, 1), (8, 4), (18, 2), (9, 8), (10, 5), (0, 7)), '#5cc8f4')
    c.fill(poly((1, 4.6), (9, 2.4), (8.4, 4.8), (16, 3), (9.6, 6.6), (9.6, 4.6)), '#f0fcff')


def effects():
    for i, r in enumerate((7, 12, 17, 20)):
        one(f'boom{i}', boom, 1, 100, 100, 50, 50, False, r=r, seed=i)

    def puff_(k, r):
        def d(c):
            g = np.random.default_rng(k)
            for i in range(6):
                a = i * 1.05 + g.random()
                c.fill(ell(24 + r*.6*math.cos(a), 24 + r*.6*math.sin(a), r*.45), ('#c9c4cc', '#e3dfe4', '#f4f1f4')[i % 3])
        return d
    for i, r in enumerate((9, 12, 14)):
        raw(f'smoke{i}', 48, 48, 24, 24, puff_(i, r))
    one('flash', flash, 1, 40, 30, 10, 15, False)
    one('shot', shotp, 1, 40, 30, 20, 15)
    one('pellet', shotp, 1, 40, 30, 20, 15, l=3)
    one('eshot', shote, 1, 30, 30, 15, 15)
    one('arrow', lambda c: (c.line(-10, 0, 6, 0, 1.2, WOOD[3]), c.part(poly((5, -2.8), (11, 0), (5, 2.8)), STEEL),
                            c.part(poly((-12, -2.4), (-8, 0), (-12, 2.4)), WHT)), 1, 50, 30, 25, 15)
    one('spirit', lambda c: (c.fill(cap(-26, 0, 6, 0, .8, 2.6), '#3fb7e8'), c.fill(cap(-14, 0, 6, 0, .5, 1.5), '#a4ecff'),
                             c.part(poly((4, -5), (16, 0), (4, 5)), ramp('#1f5fae', '#3fb7e8', '#a4ecff', '#ffffff'))), 1, 70, 40, 40, 20)
    one('rocket', lambda c: (c.part(cap(-7, 0, 3, 0, 2.6), BAM), c.part(spl((3, -3), (9, 0), (3, 3)), POM),
                             c.part(poly((-10, -4), (-6, 0), (-10, 4)), BRZ), c.fill(cap(-15, 0, -10, 0, .8, 2), '#ffb03a')), 1, 50, 30, 25, 15)
    one('fwork', lambda c: (c.part(cap(-5, 0, 3, 0, 2.2), rp('#e8588a')), c.part(poly((3, -3), (8, 0), (3, 3)), rp('#f0a030')),
                            c.fill(cap(-13, 0, -6, 0, .6, 1.6), '#ffe27a')), 1, 50, 30, 25, 15)
    for i, (r, a, b) in enumerate(((3.4, '#fff6c8', '#ffd45c'), (5, '#ffd45c', '#ff9a3c'), (6.4, '#ff9a3c', '#e8622a'))):
        raw(f'flame{i}', 24, 24, 12, 12, lambda c: (c.fill(spl((12-r, 12), (12-r*.4, 12-r), (12+r*1.2, 12-r*.3), (12+r*.6, 12+r*.4), (12, 12+r)), b),
                                                    c.fill(ell(12, 12, r*.55), a)))
    for n, col in (('sparkp', '#ff8ab0'), ('sparkb', '#7cc4ff'), ('sparky', '#ffd24a')):
        raw(n, 10, 10, 5, 5, lambda c: (c.fill(ell(5, 5, 2.6), col), c.fill(ell(5, 5, 1.2), '#ffffff')))
    raw('bolt', 20, 12, 0, 5, bolt_piece)
    one('gearbit', lambda c: (c.part([p for i in range(6) for p in rot(poly((-1.2, -5), (1.2, -5), (1.2, 5), (-1.2, 5)), i*math.pi/6)] + ell(0, 0, 3.8), IRON),
                              c.fill(ell(0, 0, 1.4), '#14121e')), 1, 20, 20, 10, 10)
    one('nutbit', lambda c: c.part(poly((-2.6, -1.6), (0, -3), (2.6, -1.6), (2.6, 1.6), (0, 3), (-2.6, 1.6)), BRZ), 1, 20, 20, 10, 10)
    for i in range(3):
        c = Cv(20, 20)
        coin(c, 10, 10, 5.4, i)
        c.outline('#7a4a18')
        add(f'coin{i}', c, 10, 10)
    raw('shadow', 60, 10, 30, 5, lambda c: c.fill(ell(30, 5, 20, 2.2), '#000000'))
    raw('white', 8, 8, 0, 0, lambda c: c.rect(0, 0, 8, 8, '#ffffff'))
    raw('ring', 60, 60, 30, 30, lambda c: c.fill([p for i in range(24) for p in cap(30+24*math.cos(i*.2618), 30+24*math.sin(i*.2618), 30+24*math.cos(i*.2618+.27), 30+24*math.sin(i*.2618+.27), 1.4)], '#ffffff'))


def items():
    for n, f, s in (('nade', nade, .72), ('xu', xu, .72), ('chung', chung, .85), ('crate', crate, .8), ('star', star, .72), ('nothan', nothan, .72)):
        one('i_' + n, f, s, 80, 80, 40, 40)
    one('flag', flag, 1.5, 100, 110, 50, 75)
    one('star_big', star, 1.3, 100, 100, 50, 50)
    c = Cv(100, 100)
    c.at(50, 50, 1.3)
    star(c)
    c.pop()
    c.outline()
    m = c.a[..., 3] > 0
    c.a[m, :3] = hx('#40506e')
    add('star_off', c, 50, 50)
    for n, f, s in (('non', g_non, 1.1), ('giap', g_giap, 1.1), ('giay', g_giay, 1.05), ('gang', g_gang, 1.1), ('khien', g_khien, 1.1),
                    ('gui', g_gui, 1.0), ('dh', g_dh, 1.1), ('dieu', g_dieu, 1.0)):
        one('g_' + n, f, s, 100, 100, 50, 50)
    for g in GUNS:
        one('w_' + g, gun, .92, 70, 50, 32, 28, k=g)
        one('W_' + g, gun, 1.7, 110, 70, 50, 38, k=g)
    for n, full in (('heart1', True), ('heart0', False)):
        c = Cv(24, 24)
        heart(c, 12, 12, .95, full)
        c.outline()
        add(n, c, 12, 12)
    for n, hold in (('hand', False), ('handhold', True)):
        c = Cv(40, 40)
        hand(c, 16, 12, .8, hold)
        c.outline()
        add(n, c, 18, 18)

    def cog(s):
        gx = gy = 12
        s.part(ell(gx, gy, 5.2), BRZ)
        for i in range(8):
            s.part(rot(poly((gx-1.5, gy-7.5), (gx+1.5, gy-7.5), (gx+1.5, gy-4), (gx-1.5, gy-4)), i*math.pi/4, gx, gy), BRZ, edge=False)
        s.fill(ell(gx, gy, 2.2), INK)
    raw('cog', 24, 24, 12, 12, cog)

    def lock(s):
        s.part(strip([(8, 13), (8, 6), (12, 3), (16, 6), (16, 13)], 2.4), IRON)
        s.part(poly((5, 12), (19, 12), (19, 23), (5, 23)), BRZ)
        s.fill(ell(12, 17, 1.8), '#3c2210')
    raw('lock', 24, 28, 12, 14, lock, True)


# ---------------------------------------------------------------- scenery: ground, platforms, props
def strip_split(name, c, step):
    """cut a repeating strip into step wide chunks: name0, name1 ..."""
    for i in range(c.w // step):
        SPR[f'{name}{i}'] = (c.a[:, i*step:(i+1)*step].copy(), (0, 0), (0, 0))


def ground_strip(name, soil, dark, grass, hi, st1, st2):
    T, H_ = 480, 100
    c = Cv(T, H_, soil)
    pts = [(x, 42 + (5 if (x // 40) % 2 else -3)) for x in range(-80, T + 121, 40)]
    p = spl(*pts, closed=False)[0]
    c.fill([np.r_[p, [[T + 120, H_ + 5], [-80, H_ + 5]]]], dark)
    for i in range(6):
        c.fill(ell(26 + i*80, 26 + (i % 2)*28, 5, 3), st1 if i % 2 else st2)
    c.rect(0, 0, T, 8, grass)
    c.rect(0, 0, T, 2, hi)
    for x in range(-6, T + 8, 12):
        c.fill(ell(x, 8, 6, 4), grass)
    strip_split(name, c, 48)


def scenery():
    ground_strip('gnd', '#e2ab74', '#cf935f', '#7fd05c', '#b4ec80', '#f2c796', '#b97f52')
    ground_strip('gnb', '#c9b07c', '#b39a68', '#8fd878', '#c4f0a0', '#dcc898', '#9c8456')
    c = Cv(48, 14)
    c.fill([poly((0, 0), (48, 0), (48, 6.6), (0, 6.6))[0]], '#f0c878')
    c.rect(0, 0, 48, 2, '#ffe4a4')
    c.rect(0, 6, 48, 1, '#c89a54')
    for x in range(0, 48, 12):
        c.rect(x, 1, 1, 6, '#c89a54')
    SPR['plank'] = (c.a[:7].copy(), (0, 0), (0, 0))

    def post(c):
        c.rect(1, 0, 5, 130, '#c89a54')
        for k in range(16, 130, 20):
            c.rect(0, k, 7, 1, '#a87c40')
    raw('post', 7, 130, 3, 0, post)
    raw('sprig', 30, 24, 15, 20, lambda c: sprig(c, 15, 20))
    raw('flowerp', 20, 20, 10, 18, lambda c: flower(c, 10, 18))
    raw('flowerw', 20, 20, 10, 18, lambda c: flower(c, 10, 18, '#ffffff'))
    raw('scare', 90, 100, 45, 92, lambda c: scare(c, 45, 92))
    raw('gate_vi', 220, 190, 110, 170, lambda c: sgate(c, 110, 170, 'LÀNG  TRE'))
    raw('gate_en', 220, 190, 110, 170, lambda c: sgate(c, 110, 170, 'BAMBOO'))
    raw('bigtree', 200, 200, 100, 190, lambda c: tree(c, 100, 190, 170))
    raw('hay', 60, 50, 30, 45, lambda c: (c.fill(spl((8, 45), (10, 23), (30, 8), (50, 23), (52, 45)), '#f4bf58'), c.fill(spl((28, 12), (43, 23), (45, 38), (37, 28)), '#ffd984'), c.fill(cap(30, 4, 30, 12, 1.3), '#a8744c')))
    for i in range(3):
        raw(f'bam{i}', 100, 300, 50, 296, lambda c: bam(c, 50, 296, (170, 210, 250)[i], (.06, -.04, .03)[i], (4, 5, 6)[i], n=7, seed=i))
    raw('barrier', 20, 70, 10, 66, lambda c: (c.part(cap(6, 66, 6, 8, 2), BAM), c.part(cap(14, 66, 14, 8, 2), BAM), c.part(strip([(2, 24), (10, 26), (18, 24)], 2.4), LEATH), c.part(strip([(2, 48), (10, 50), (18, 48)], 2.4), LEATH)), True)


# ---------------------------------------------------------------- parallax backgrounds, 900 wide, y 0..360
TW = 900


def rep(f, *xs):
    """draw at x-TW, x and x+TW so that the layer repeats without a seam"""
    for d in (-TW, 0, TW):
        f(d)


def phill(c, pts, col, hi=None, base=360):
    P = [(x + d, y) for d in (-TW, 0, TW) for x, y in pts]
    hill(c, P, col, hi, base)


def layer(fn, bg=None):
    S.W = TW
    c = Cv(TW, 360, bg)
    fn(c)
    return c


def backgrounds():
    out = {}
    warm = ['#a8dcf6', '#c4e8f6', '#ffe9cc', '#ffdcb4', '#ffd0a4']
    mist = ['#c4f0e4', '#d2f5e4', '#e0f9e6', '#ecfce9']

    def sky(cols, y1, sunpos, low):
        def f(c):
            c.rect(0, 0, TW, 360, cols[-1])
            bands(c, cols, y1)
            if sunpos and low:
                c.fill(ell(*sunpos, 38), '#ffe6a4')
                c.fill(ell(*sunpos, 31), '#fff4c8')
            elif sunpos:
                sun(c, *sunpos)
        return f

    def cloudl(ps, a='#ffffff', b='#e4f3fa'):
        def f(c):
            for x, y, w in ps:
                rep(lambda d: puff(c, x + d, y, w, a, b))
        return f

    def far(rk, h1, col, hi, c1, c2):
        def f(c):
            for q in rk:
                rep(lambda d: rocks(c, [(q[0] + d, *q[1:])], col, hi))
            phill(c, h1, c1, c2)
        return f

    def near1(c):
        for x, s in ((214, 26), (292, 32), (640, 30)):
            hut(c, x, 224, s)
        for x, h in ((60, 48), (150, 40), (340, 44), (560, 40), (720, 48), (840, 42)):
            rep(lambda d: tree(c, x + d, 226, h))
        c.rect(0, 224, TW, 136, '#98dc7c')
        pond(c, 0, TW, 242, 274)
        for p in ((120, 258, 7), (250, 266, 8), (318, 254, 6), (520, 262, 8), (700, 256, 7), (820, 266, 8)):
            lily(c, *p)
        c.rect(0, 274, TW, 86, '#8cd468')

    def near2(c):
        for x, h in ((40, 40), (96, 34), (420, 42), (620, 38), (800, 44)):
            rep(lambda d: tree(c, x + d, 200, h))
        hut(c, 270, 200, 34)
        hut(c, 700, 200, 32)
        for y, h, a, b, st, off in ((200, 20, '#ffeb9a', '#fff6c4', 20, 0), (218, 24, '#ffe27c', '#fff1b0', 25, 8), (240, 120, '#fbd562', '#ffeaa0', 30, 0)):
            c.rect(0, y, TW, h, a)
            for x in range(off - st, TW + st, st):
                c.fill(ell(x, y+1, st*.56, 5), a)
            for x in range(off - st, TW + st, st):
                c.fill(rot(cap(x-2, y+7, x+3, y+4, 1), 0, x, y), b)

    def far3(c):
        for i in range(18):
            x, h = 20 + i*50 + (i % 3)*8, 250 + (i*37) % 60
            rep(lambda d: bam(c, x + d, 290, h, .02*((i % 3)-1), 4, '#c0ecc0', '#aee0b2', '#b4e6b8', '#c8f0c4', 5, i))
        phill(c, [(0, 262), (160, 246), (330, 262), (500, 244), (720, 260)], '#b4eaa4', '#c8f2b4')

    def near3(c):
        for i, (x, h, l) in enumerate(((22, 300, .03), (72, 270, -.03), (354, 300, .02), (600, 300, -.03), (646, 270, .02), (840, 290, .02))):
            rep(lambda d: bam(c, x + d, 300, h, l, 6, n=7, seed=20+i))

    def near4(c):
        for x, h in ((30, 42), (250, 38), (530, 40), (800, 44)):
            rep(lambda d: tree(c, x + d, 214, h, '#8ccc8c', '#74b880', '#b0e0a0'))
        hut(c, 300, 214, 32)
        hut(c, 690, 214, 28)
        pond(c, 0, TW, 212, 360, '#b4e4ec', '#dcf6f6')
        for y, st, s in ((232, 36, .7), (254, 45, .9), (278, 50, 1.1)):
            c.rect(0, y, TW, 2, '#dcb47c')
            for x in range(0, TW, st):
                sprig(c, x + (y % 17) + 2, y, s, '#6cc060', '#a8e47c')

    R1 = [(180, 226, 110, 74), (250, 226, 90, 50), (560, 226, 130, 62), (780, 226, 100, 54)]
    H1 = [(0, 214), (140, 196), (320, 214), (480, 198), (700, 212)]
    out['bg1_sky'] = layer(sky(SKY, 236, (700, 80), False), '#fff')
    out['bg1_cloud'] = layer(cloudl([(110, 90, 96), (330, 66, 70), (560, 112, 80), (780, 74, 60)]))
    out['bg1_far'] = layer(far(R1, H1, '#a9dcd6', '#c4eae2', '#a4e098', '#bcecaa'))
    out['bg1_near'] = layer(near1)

    def f2(c):
        phill(c, [(0, 176), (120, 146), (270, 176), (430, 152), (680, 178)], '#a9dcd6', '#c0e8e0')
        phill(c, [(0, 190), (160, 176), (330, 190), (520, 174), (730, 188)], '#a4e098', '#bcecaa')
    out['bg2_sky'] = layer(sky(SKY, 190, (90, 84), False), '#fff')
    out['bg2_far'] = layer(f2)
    out['bg2_near'] = layer(near2)
    out['bg3_sky'] = layer(sky(mist, 288, None, False), '#fff')
    out['bg3_cloud'] = layer(cloudl([(430, 96, 90), (80, 70, 80), (720, 120, 90)], '#ffffff', '#e4f8ee'))
    out['bg3_far'] = layer(far3)
    out['bg3_near'] = layer(near3)
    out['bg4_sky'] = layer(sky(warm, 214, (560, 172), True), '#fff')
    out['bg4_cloud'] = layer(cloudl([(100, 86, 110), (330, 66, 80), (600, 90, 110), (820, 60, 70)], '#fff8f0', '#ffe4d4'))
    out['bg4_far'] = layer(far([(90, 210, 130, 64), (170, 210, 90, 40), (620, 210, 120, 54)], [(0, 206), (200, 190), (380, 206), (560, 192), (720, 204)], '#e6b8c4', '#f2ccd0', '#b0dca0', '#c8eab0'))
    out['bg4_near'] = layer(near4)
    S.W = 640
    return out


def title_art(rows, name):
    c = Cv(640, 360)
    title(c, 320, rows)
    im = c.a.copy()
    im[..., 3] = np.where(im[..., :3].any(-1), 255, 0)
    c.a = im
    add(name, c, 320, 40)


def title_bg():
    """key art without text, 900 wide so that long phones have no bars"""
    S.W = TW
    c = Cv(TW, 360, '#fff')
    bands(c, SKY, 250)
    cx, cy, r = 300, 140, 106
    for k, col in ((1, '#fff0b4'), (.93, '#ffe08a'), (.9, '#fff3c4'), (.7, '#ffe08a'), (.67, '#fff7d6')):
        c.fill(ell(cx, cy, r*k, n=80), col)
    c.fill(poly(*[(cx+r*(.5 if i % 2 == 0 else .2)*math.cos(i*math.pi/14), cy+r*(.5 if i % 2 == 0 else .2)*math.sin(i*math.pi/14)) for i in range(28)]), '#ffd76c')
    for p in ((60, 96, 100), (480, 196, 90), (720, 176, 100), (860, 90, 80)):
        puff(c, *p)
    rocks(c, [(520, 248, 110, 56), (740, 248, 120, 48)])
    hill(c, [(-10, 240), (200, 226), (420, 240), (650, 226), (910, 238)], '#a4e098', '#bcecaa')
    for x, s in ((500, 34), (590, 30), (690, 34), (830, 30)):
        hut(c, x, 246, s)
    for x, h in ((450, 44), (545, 48), (640, 42), (760, 52), (880, 46)):
        tree(c, x, 248, h)
    pond(c, 0, TW, 248, 360)
    for p in ((450, 316, 9), (540, 340, 10), (720, 336, 10), (704, 270, 7), (440, 270, 6), (850, 300, 8)):
        lily(c, *p)
    hill(c, [(-20, 296), (100, 284), (260, 290), (360, 308), (420, 350), (435, 375)], '#7fd05c', '#b4ec80')
    for x, y in ((20, 312), (90, 330), (190, 318), (330, 336), (250, 346)):
        sprig(c, x, y, 1.3)
    for x, y, k in ((60, 336, '#ff9ec0'), (150, 346, '#fff'), (374, 346, '#ff9ec0')):
        flower(c, x, y, k)
    o, _ = spr(300, 250, 130, 226, trau, 1.8)
    c.paste(o, 174-130, 302-226)
    o, _ = spr(300, 270, 120, 250, hero, 3.7, **{**STAND, 'ga': -.18, 'tail': .8})
    c.paste(o, 304-120, 316-250)
    S.W = 640
    return c


def pack():
    W_ = 2048
    order = sorted(SPR, key=lambda n: (-SPR[n][0].shape[0], n))
    x = y = 1
    row = 0
    pos = {}
    for n in order:
        h, w = SPR[n][0].shape[:2]
        if x + w + 1 > W_:
            x, y, row = 1, y + row + 2, 0
        pos[n] = (x, y)
        x += w + 2
        row = max(row, h)
    H_ = y + row + 1
    H_ = 1024 if H_ <= 1024 else 2048
    assert y + row + 1 <= H_, 'atlas is full'
    at = np.zeros((H_, W_, 4), np.uint8)
    lines = [f'a {W_} {H_}']
    for n in sorted(SPR):
        a, pv, mz = SPR[n]
        h, w = a.shape[:2]
        px, py = pos[n]
        # repeat the border by one pixel so that scaled edges never pick up a neighbour
        at[py-1:py+h+1, px-1:px+w+1] = np.pad(a, ((1, 1), (1, 1), (0, 0)), mode='edge') if n[:3] in ('gnd', 'gnb') or n in ('white', 'plank') else at[py-1:py+h+1, px-1:px+w+1]
        at[py:py+h, px:px+w] = a
        lines.append(f's {n} {px} {py} {w} {h} {pv[0]:.0f} {pv[1]:.0f} {mz[0]:.1f} {mz[1]:.1f}')
    Image.fromarray(at, 'RGBA').save(os.path.join(ART, 'atlas.png'))
    return lines, H_, y + row


def font():
    src = os.path.join(os.path.dirname(os.path.abspath(__file__)), 'fonts', 'Baloo2.ttf')
    shutil.copy(src, os.path.join(FONTS, 'Baloo2.ttf'))
    f = TTFont(src)
    cm, hm, u = f.getBestCmap(), f['hmtx'], f['head'].unitsPerEm
    chars = [c for r in ((32, 127), (0xA0, 0x180), (0x1A0, 0x1B1), (0x1EA0, 0x1EFA), (0x2013, 0x2027)) for c in range(*r) if c in cm]
    return [f'f {c} {hm[cm[c]][0]/u:.4f}' for c in chars]


def icons():
    d = os.path.join(ROOT, 'Assets', 'Icons')
    os.makedirs(d, exist_ok=True)
    b = Cv(108, 108, '#8fd6f6')
    cx = cy = 54
    r = 46
    for k, col in ((1, '#fff0b4'), (.93, '#ffe08a'), (.88, '#fff3c4'), (.66, '#ffe08a'), (.62, '#fff7d6')):
        b.fill(ell(cx, cy, r*k, n=80), col)
    b.fill(poly(*[(cx+r*(.58 if i % 2 == 0 else .24)*math.cos(i*math.pi/14), cy+r*(.58 if i % 2 == 0 else .24)*math.sin(i*math.pi/14)) for i in range(28)]), '#ffd76c')
    f, _ = spr(108, 108, 47, 134, hero, 2.05, **{**STAND, 'ga': -.12, 'tail': .8})
    back = Image.fromarray(b.a, 'RGBA').resize((432, 432), Image.NEAREST)
    front = Image.fromarray(f.a, 'RGBA').resize((432, 432), Image.NEAREST)
    back.save(os.path.join(d, 'icon_back.png'))
    front.save(os.path.join(d, 'icon_front.png'))
    back.alpha_composite(front)
    back.crop((60, 60, 372, 372)).resize((512, 512), Image.NEAREST).save(os.path.join(d, 'icon.png'))


def main():
    icons()
    os.makedirs(ART, exist_ok=True)
    os.makedirs(FONTS, exist_ok=True)
    characters()
    effects()
    items()
    scenery()
    title_art((('ĐỘI', 28, 34), ('LẠC HỒNG', 66, 54)), 'title_vi')
    title_art((('LAC HONG', 28, 54), ('SQUAD', 92, 40)), 'title_en')
    S.prompt = S.hud = S.cry = lambda *a, **k: None   # thumbnails carry no text, so they fit both languages
    for i in range(1, 5):
        im = getattr(S, f'man{i}')().img(1).convert('RGB')
        im = im.crop((60, 60, 60 + 420, 60 + 236)).resize((116, 65), Image.LANCZOS).convert('RGBA')
        SPR[f'thumb{i}'] = (np.asarray(im).copy(), (0, 0), (0, 0))
    lines, h, used = pack()
    lines += font()
    open(os.path.join(ART, 'atlas.txt'), 'w', encoding='utf-8').write('\n'.join(lines) + '\n')
    for n, c in {**backgrounds(), 'bg_title': title_bg()}.items():
        Image.fromarray(c.a, 'RGBA').save(os.path.join(ART, n + '.png'))
    print(len(SPR), 'sprites, atlas', h, 'used', used)


main()
