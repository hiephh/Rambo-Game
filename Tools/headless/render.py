"""Paints the frames written by `dotnet run -- shots DIR` as PNG files, the way Unity shows them.

python3 Tools/headless/render.py DIR [scale]
"""
import glob
import math
import os
import sys
from PIL import Image, ImageDraw, ImageFont

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), '..', '..', 'Assets', 'Resources'))
K = int(sys.argv[2]) if len(sys.argv) > 2 else 2
atlas = Image.open(os.path.join(ROOT, 'Art', 'atlas.png'))
SPR = {}
for ln in open(os.path.join(ROOT, 'Art', 'atlas.txt'), encoding='utf-8'):
    p = ln.split()
    if p[0] == 's':
        x, y, w, h = map(int, p[2:6])
        SPR[p[1]] = (atlas.crop((x, y, x+w, y+h)), float(p[6]), float(p[7]))
IMG, FONT = {}, {}


def tint(im, c):
    if c == 0xFFFFFFFF:
        return im
    m = [c >> 24, c >> 16 & 255, c >> 8 & 255, c & 255]
    return Image.merge('RGBA', [b.point([v * k // 255 for v in range(256)]) for b, k in zip(im.split(), m)])


def paint(path):
    L = open(path, encoding='utf-8').read().split('\n')
    W = int(float(L[0].split()[1]) * K)
    out = Image.new('RGBA', (W, 360 * K), (0, 0, 0, 255))
    for ln in L[1:]:
        if not ln:
            continue
        kind, x, y, sx, sy, rot, size, anc, col, name = ln.split('\t')
        x, y, sx, sy, rot, size, col = float(x), float(y), float(sx), float(sy), float(rot), float(size), int(col)
        if kind == 'Image':
            if name not in IMG:
                im = Image.open(os.path.join(ROOT, 'Art', name + '.png')).convert('RGBA')
                IMG[name] = im.resize((im.width * K, im.height * K), Image.NEAREST)
            im = IMG[name]
            X = round(x * K)
            out.alpha_composite(im.crop((max(0, -X), 0, min(im.width, W - X), im.height)), (max(0, X), 0)) if W > X > -im.width else None
            continue
        if kind == 'Text':
            z = max(1, round(size * K))
            f = FONT.setdefault(z, ImageFont.truetype(os.path.join(ROOT, 'Fonts', 'Baloo2.ttf'), z))
            ov = Image.new('RGBA', out.size)
            ImageDraw.Draw(ov).text((x * K, y * K), name, font=f, fill=(col >> 24, col >> 16 & 255, col >> 8 & 255, col & 255), anchor='lmr'[int(anc)] + 'm')
            out.alpha_composite(ov)
            continue
        im, px, py = SPR[name]
        w, h = max(1, round(im.width * abs(sx) * K)), max(1, round(im.height * abs(sy) * K))
        px, py = px * abs(sx) * K, py * abs(sy) * K
        im = im.resize((w, h), Image.NEAREST)
        if sx < 0:
            im, px = im.transpose(Image.FLIP_LEFT_RIGHT), w - px
        if rot:
            r = int(math.hypot(max(px, w-px), max(py, h-py))) + 2
            b = Image.new('RGBA', (2*r, 2*r))
            b.paste(im, (round(r-px), round(r-py)))
            im, px, py = b.rotate(-math.degrees(rot), Image.NEAREST), r, r
        im = tint(im, col)
        X, Y = round(x * K - px), round(y * K - py)
        c = (max(0, -X), max(0, -Y), min(im.width, W - X), min(im.height, 360 * K - Y))
        if c[2] > c[0] and c[3] > c[1]:
            out.alpha_composite(im.crop(c), (max(0, X), max(0, Y)))
    out.convert('RGB').save(path[:-4] + '.png')


for q in sorted(glob.glob(os.path.join(sys.argv[1], '*.txt'))):
    paint(q)
