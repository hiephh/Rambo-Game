"""Synthesises every sound effect and music loop (no samples, nothing licensed from outside).

Run:  python3 Tools/art/build_audio.py      (needs ffmpeg with libvorbis for the music)
"""
import os
import subprocess
import tempfile
import wave
import numpy as np
from scipy.signal import butter, lfilter

OUT = os.path.abspath(os.path.join(os.path.dirname(__file__), '..', '..', 'Assets', 'Resources', 'Audio'))
SR = 32000
rnd = np.random.default_rng(7)


def t(d):
    return np.arange(int(d * SR)) / SR


def env(n, a=.004, k=5.0):
    x = np.arange(n) / SR
    return np.minimum(x / a, 1) * np.exp(-k * x)


def sweep(f0, f1, d, k=5.0, shape='sin'):
    x = t(d)
    ph = 2 * np.pi * np.cumsum(f0 * (f1 / f0) ** (x / d)) / SR
    w = np.sin(ph) if shape == 'sin' else np.sign(np.sin(ph)) * .5 if shape == 'sq' else 2 / np.pi * np.arcsin(np.sin(ph))
    return w * env(len(x), k=k)


def noise(d, k=8.0, lo=None, hi=None):
    w = rnd.uniform(-1, 1, int(d * SR))
    if lo:
        w = lfilter(*butter(2, lo / (SR / 2), 'high'), w)
    if hi:
        w = lfilter(*butter(2, hi / (SR / 2), 'low'), w)
    return w * env(len(w), a=.001, k=k)


def mixd(*parts):
    n = max(int(o * SR) + len(w) for o, w, _ in parts)
    r = np.zeros(n)
    for o, w, g in parts:
        i = int(o * SR)
        r[i:i+len(w)] += w * g
    return r


def pluck(f, d, bright=.5):
    """Karplus-Strong string: the dan tranh of the soundtrack"""
    n = max(2, int(SR / f))
    # an extra linear blend keeps the pitch exact although the delay is a whole number of samples
    buf = rnd.uniform(-1, 1, n)
    buf = bright * buf + (1 - bright) * np.convolve(buf, np.ones(5) / 5, 'same')
    out = np.zeros(int(d * SR))
    for i in range(0, len(out), n):
        m = min(n, len(out) - i)
        out[i:i+m] = buf[:m]
        buf = .498 * (buf + np.roll(buf, 1))
    x = np.arange(len(out)) * (f * n / SR)
    out = np.interp(x, np.arange(len(out)), out, right=0)
    return out * np.minimum(1, np.arange(len(out))[::-1] / (SR * .03))


def flute(f, d):
    x = t(d)
    vib = 1 + .006 * np.sin(2 * np.pi * 5.2 * x) * np.clip(x * 4 - .6, 0, 1)
    ph = 2 * np.pi * np.cumsum(f * vib) / SR
    w = np.sin(ph) + .28 * np.sin(2 * ph) + .08 * np.sin(3 * ph)
    b = lfilter(*butter(2, [min(.9, f / (SR / 2)), min(.95, 2.4 * f / (SR / 2))], 'band'), rnd.uniform(-1, 1, len(x)))
    a = np.minimum(1, x / .045) * np.minimum(1, (d - x) / .07)
    return (w + .25 * b) * a * .5


def bass(f, d):
    x = t(d)
    return 2 / np.pi * np.arcsin(np.sin(2 * np.pi * f * x)) * np.minimum(1, x / .006) * np.exp(-2.6 * x) * np.minimum(1, (d - x) / .02)


def drum(f=78, d=.4):
    return mixd((0, sweep(f * 1.7, f, d, 9), 1), (0, noise(.03, 90, hi=2500), .4))


def tick():
    return noise(.05, 70, lo=5000) * .5


def clack():
    return mixd((0, sweep(1500, 1250, .06, 60), 1), (0, sweep(2300, 2100, .05, 70), .5))


def hz(m):
    return 440 * 2 ** ((m - 69) / 12)


def song(bpm, root, melody, chords, drums, lead, bars):
    """melody: per bar list of (sixteenth, scale step, length); steps of a five note scale"""
    s16 = 60 / bpm / 4
    N = int(bars * 16 * s16 * SR)
    L = np.zeros(N + SR * 2)
    R = np.zeros(N + SR * 2)
    sc = [0, 2, 5, 7, 9]

    def note(k):
        return root + 12 * (k // 5) + sc[k % 5]

    def put(w, at, g, pan=0.0):
        i = int(at * SR)
        L[i:i+len(w)] += w * g * (1 - max(0, pan))
        R[i:i+len(w)] += w * g * (1 + min(0, pan))
    for b in range(bars):
        o = b * 16 * s16
        for st, k, ln in melody[b % len(melody)]:
            put(lead(hz(note(k) + 12), ln * s16 * 1.05), o + st * s16, .30, .15)
        ch = chords[b % len(chords)]
        for i in range(8):
            k = ch + (0, 2, 4, 5, 7, 5, 4, 2)[i]
            put(pluck(hz(note(k)), .7), o + i * 2 * s16, .20 if i % 2 else .26, -.35)
        for st, ln in ((0, 3), (3, 3), (6, 2), (8, 4), (12, 2), (14, 2)):
            put(bass(hz(note(ch) - 24), ln * s16), o + st * s16, .34)
        for st, c in enumerate(drums[b % len(drums)]):
            if c == 'D':
                put(drum(), o + st * s16, .55)
            if c == 'd':
                put(drum(120, .2), o + st * s16, .34)
            if c in 'x':
                put(tick(), o + st * s16, .20, .4)
            if c == 'k':
                put(clack(), o + st * s16, .22, -.2)
    # fold the tail back on the start so that the loop has no gap
    out = np.stack([L[:N], R[:N]], 1)
    out[:SR * 2, 0] += L[N:N + SR * 2]
    out[:SR * 2, 1] += R[N:N + SR * 2]
    return np.tanh(out / np.abs(out).max() * 1.25) * .72


def save(name, w, peak=.8):
    w = np.asarray(w)
    if w.ndim == 1:
        w = w / np.abs(w).max() * peak
        w[-200:] *= np.linspace(1, 0, 200)
    with wave.open(name, 'wb') as f:
        f.setnchannels(1 if w.ndim == 1 else 2)
        f.setsampwidth(2)
        f.setframerate(SR)
        f.writeframes((np.clip(w, -1, 1) * 32767).astype('<i2').tobytes())


def main():
    os.makedirs(OUT, exist_ok=True)
    bell = lambda f, d: sweep(f, f, d, 7) + .4 * sweep(f * 2.01, f * 2.01, d, 10) + .2 * sweep(f * 3.02, f * 3.02, d, 14)
    sfx = {
        'shoot': mixd((0, sweep(900, 260, .09, 34, 'tri'), .8), (0, noise(.05, 70, lo=1500), .5)),
        'heavy': mixd((0, sweep(300, 70, .2, 18), 1), (0, noise(.18, 24, hi=3500), .8)),
        'arrow': mixd((0, noise(.12, 26, lo=2500), .6), (0, sweep(500, 900, .09, 26), .5)),
        'flame': noise(.16, 14, lo=300, hi=2600),
        'thunder': mixd((0, sweep(1800, 180, .2, 14, 'sq'), .5), (0, noise(.24, 14, lo=800), .8)),
        'launch': mixd((0, sweep(240, 620, .26, 9, 'tri'), .7), (0, noise(.24, 12, hi=2500), .6)),
        'boom': mixd((0, noise(.6, 7, hi=900), 1.4), (0, sweep(150, 38, .5, 7), 1.1), (0, noise(.1, 30, lo=1200), .4)),
        'jump': sweep(300, 640, .16, 11, 'tri'),
        'jump2': sweep(430, 900, .17, 11, 'tri'),
        'coin': mixd((0, bell(1319, .1), .7), (.06, bell(1760, .3), .8)),
        'hit': mixd((0, sweep(420, 190, .06, 40, 'sq'), .5), (0, noise(.05, 60, lo=2000), .5)),
        'clink': bell(2300, .14),
        'hurt': mixd((0, sweep(420, 130, .28, 9, 'tri'), 1), (0, noise(.1, 30, hi=2000), .5)),
        'slash': mixd((0, noise(.16, 18, lo=2200), .9), (.02, sweep(1200, 500, .1, 25), .3)),
        'pick': mixd(*[(i * .055, bell(hz(72 + n), .22), .7) for i, n in enumerate((0, 5, 9))]),
        'rescue': mixd(*[(i * .08, bell(hz(74 + n), .32), .7) for i, n in enumerate((0, 5, 7, 12))]),
        'skill': mixd((0, drum(60, .7), 1), (0, sweep(300, 1500, .4, 5, 'tri'), .5), (.05, noise(.5, 8, lo=2500), .5)),
        'flag': mixd((0, drum(90, .4), .9), (.12, drum(90, .4), .9), (.24, bell(hz(81), .6), .7)),
        'click': clack(),
        'deny': mixd((0, sweep(220, 200, .1, 14, 'sq'), .6), (.1, sweep(170, 160, .14, 14, 'sq'), .6)),
        'drums': mixd(*[(o, drum(f, .5), g) for o, f, g in ((0, 70, 1), (.22, 70, .8), (.33, 90, .7), (.44, 70, 1), (.66, 60, 1.1))]),
        'win': mixd(*[(o, mixd((0, pluck(hz(m), 1.1), .8), (0, flute(hz(m), d), 1)), .8) for o, m, d in ((0, 67, .16), (.16, 72, .16), (.32, 74, .16), (.48, 79, .7))], (0, drum(80), .7), (.48, drum(60, .6), 1)),
        'lose': mixd(*[(o, flute(hz(m), d), .8) for o, m, d in ((0, 72, .25), (.25, 69, .25), (.5, 67, .3), (.8, 62, .8))]),
    }
    for n, w in sfx.items():
        save(os.path.join(OUT, n + '.wav'), w)

    m1 = [[(0, 5, 4), (4, 7, 2), (6, 8, 2), (8, 9, 6)], [(0, 8, 3), (3, 7, 3), (6, 5, 2), (8, 7, 8)],
          [(0, 5, 4), (4, 7, 2), (6, 8, 2), (8, 10, 6)], [(0, 9, 3), (3, 8, 3), (6, 7, 2), (8, 5, 8)],
          [(0, 10, 4), (4, 9, 2), (6, 8, 2), (8, 9, 6), (14, 8, 2)], [(0, 7, 4), (4, 8, 4), (8, 5, 8)],
          [(0, 8, 2), (2, 9, 2), (4, 8, 2), (6, 7, 2), (8, 5, 4), (12, 4, 4)], [(0, 5, 14)]]
    m2 = [[(0, 9, 3), (3, 10, 3), (6, 9, 2), (8, 7, 4), (12, 8, 4)], [(0, 9, 6), (6, 7, 2), (8, 5, 8)],
          [(0, 7, 3), (3, 8, 3), (6, 9, 2), (8, 10, 4), (12, 12, 4)], [(0, 10, 14)],
          [(0, 12, 3), (3, 10, 3), (6, 9, 2), (8, 10, 8)], [(0, 9, 3), (3, 8, 3), (6, 7, 2), (8, 8, 8)],
          [(0, 5, 2), (2, 7, 2), (4, 8, 2), (6, 9, 2), (8, 8, 2), (10, 7, 2), (12, 5, 4)], [(0, 7, 14)]]
    m0 = [[(0, 5, 8), (8, 7, 8)], [(0, 9, 12)], [(0, 8, 6), (6, 7, 2), (8, 5, 8)], [(0, 4, 14)],
          [(0, 5, 8), (8, 9, 8)], [(0, 10, 12)], [(0, 9, 4), (4, 8, 4), (8, 7, 8)], [(0, 5, 15)]]
    rock = ['D.x.d.x.D.D.d.xk', 'D.x.d.x.D.k.d.dd']
    gall = ['D.kxd.kxD.kxd.kk', 'D.kxd.kxDDkxd.dd']
    soft = ['D...k...d...k.k.', 'D...k...d..k..k.']
    music = {
        'music_title': song(84, 55, m0, (0, 0, 3, 2, 0, 1, 3, 0), soft, flute, 8),
        'music_a': song(126, 55, m1, (0, 3, 0, 2, 1, 3, 2, 0), rock, flute, 16),
        'music_b': song(138, 57, m2, (0, 0, 2, 3, 1, 3, 2, 0), gall, lambda f, d: mixd((0, flute(f, d), .7), (0, pluck(f, d), .8)), 16),
    }
    for n, w in music.items():
        with tempfile.TemporaryDirectory() as d:
            p = os.path.join(d, 'm.wav')
            save(p, w)
            subprocess.run(['ffmpeg', '-y', '-loglevel', 'error', '-i', p, '-c:a', 'libvorbis', '-q:a', '3', os.path.join(OUT, n + '.ogg')], check=True)


main()
