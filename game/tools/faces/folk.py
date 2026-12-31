"""What the people of the land share: how a face is built, moods, light and the order of work. The bones are each person's own:
`bones` only knows the order in which a face is modelled, and takes every measure from them."""
from heads import *
import hairs

def ramp(text, n=9):
    """Hand-picked colours, dark to light, and even steps between them."""
    r = np.array([[int(c[i:i + 2], 16) for i in (0, 2, 4)] for c in text.split()], float); t = np.linspace(0, len(r) - 1, n); i = np.minimum(t.astype(int), len(r) - 2); k = (t - i)[:, None]
    return ['#%02x%02x%02x' % tuple(int(v) for v in c) for c in np.round(np.sqrt(r[i] ** 2 * (1 - k) + r[i + 1] ** 2 * k))]

def eyes(f, mood, near, far, lash=1.1, narrow=0., iris=2.6, brows=None, bw=1.7, r=2.4, skin='skin'):
    """Two eyes from a few points: near and far are (outer x, inner x, middle y). `narrow` brings the lids together, below 0 it opens them."""
    s = skin; up = .6 if mood == 'glad' else 0
    for (a, b, y), n in ((near, True), (far, False)):
        w = b - a; k = 1 if n else .85; X = lambda t: a + w * t; top = 3.3 * k - narrow; low = 1.3 * k - up - narrow * .3
        f.shape('white', 3 if n else 2.2, [(X(.06), y), (X(.3), y - top * .72), (X(.58), y - top * .8), (X(.86), y - top * .46), (X(1), y + .5), (X(.64), y + low), (X(.28), y + low * .9)])
        c = X(.62 if n else .5); q = r * k; f.shape('eyes', iris, disc(c, y - .9, q, q * 1.35), on='white'); f.spot(2.4, c - .8, y + .9, q, q * .8, 0, 'eyes'); f.spot(-4, c + .2, y - .8, q * .67, q * .67, 0, 'eyes', 2)
        f.lock(s, [(X(-.02), y + .3), (X(.24), y - top * .82), (X(.58), y - top), (X(.86), y - top * .62), (X(1.05), y + .8)], (.5, lash * .9, lash, .7), 0, .3)
        f.line(-1.5, [(X(-.02), y - top * .9), (X(.3), y - top - 1.6), (X(.62), y - top - 1.9), (X(1.02), y - top * .8)], (.4, .75, .5), s); f.line(-1.2, [(X(.2), y + 1 + low), (X(.6), y + 1.3 + low), (X(1.02), y + 1.6)], (.4, .7, .4), s); f.line(.8, [(X(.2), y + 2.7 + low), (X(.6), y + 3 + low), (X(.98), y + 3.2)], (.4, .7, .4), s)
        f.pixel('white', 5 if n else 4, [(int(c - 1.4), int(y - 1.8))])
        if n: f.pixel('white', 4, [(int(X(.24)), int(y)), (int(X(.24)) + 1, int(y))])
        if mood == 'sad':
            L = [(X(-.02), y + .5), (X(.24), y - top * .82), (X(.58), y - top), (X(.86), y - top * .62), (X(1.05), y + .9)]; M = [(x, v + (1.5 - .8 * narrow) * j) for (x, v), j in zip(L, (.7, 1, 1.1, .9, .3))]; h = (f.mask([(x, v - 1.2) for x, v in L] + M[::-1])[0] >= .5) & f.on('white eyes ' + s); f.m[h] = f.id(s); f.v[h] = 3.4 if n else 2.2; f.lock(s, M, (.5, 1, 1.05, .6), 0, .3)
        if brows:
            p = brows[0 if n else 1]; x0, x1 = p[0][0], p[-1][0]; T = lambda x: (x - x0) / (x1 - x0) if n else (x1 - x) / (x1 - x0)
            p = [(x, v - 1.4 * (.5 + .5 * (1 - T(x)))) for x, v in p] if mood == 'glad' else [(x, v + 1.6 - 4.6 * T(x)) for x, v in p] if mood == 'sad' else [(x, v - 1.3 + 3.9 * T(x)) for x, v in p] if mood == 'cross' else p
            f.lock('brow', p, (.5, bw * .85, bw, bw * .9, .6) if n else (.8, bw * .9, bw * .8, .4), 1.2 if n else .5, 1.3, .3, ((.4, .25, .9 if n else 0),))
    if mood == 'cross':
        x, y = (near[1] + far[0]) / 2, near[2] - 7; f.line(-1.6, [(x - 1.8, y - 2), (x - 1.4, y + 2)], (.4, .8), s); f.line(-1.6, [(x + 2.2, y - 1.6), (x + 2.2, y + 2)], (.4, .8), s); f.add(-.8, [(near[0] - 3, y + 1), (near[1] + 3, y + 2), (near[1] + 2, y + 6), (near[0], y + 5)], 2, s)

def bones(f, mood, face, nose, mouth, cheek, near, far, jaw=(), ear=(40.6, 56, 1.), hollow=1.4, age=0, base=4.8, shade=2.1, skin='skin', lip='lip', teeth=True):
    """The planes of a face, big ones first. nose: root, bend, tip, y of the base, x of the near wing, size of the ball.
    mouth: near corner x, far corner x, y, fullness above, fullness below. cheek: x, y, rx, ry of the bone where the light sits."""
    s = skin; glad = mood == 'glad'; (rx, ry), (bx, by), (tx, ty), by2, wx, q = nose; xl, xr, my, lu, ll = mouth; mx = (xl + xr) / 2 + .6; cx, cy, crx, cry = cheek; x0 = min(x for x, y in face); chin = max(y for x, y in face)
    f.shape(s, base, face)
    f.add(-shade, [(rx + 4, ry - 30), (rx + 26, ry - 26), (rx + 26, chin + 6), (mx + 7, chin + 6), (mx + 8.4, my + 2), (tx + 3.6, by2 - 4), (rx + 6, ry + 6), (rx + 5, ry - 6)], 5, s)
    f.add(-.7, [(x0 - 2, ry - 12), (x0 + 6, ry - 16), (x0 + 8, ry), (x0 + 5, ry + 10), (x0 - 2, ry + 8)], 6, s)
    f.add(1.8, disc(cx, cy + .6, crx * 1.15, cry * 1.5), 5, s); f.spot(1.4, cx, cy - .6, crx, cry, 13, s); f.spot(1.4, tx + 6, cy - 2, 3, 4.6, 0, s)
    f.add(-hollow, [(cx - 10, cy + 3), (cx - 3, cy + 6.4), (cx + 4, cy + 10), (xl - 1, my + 3), (xl - 6, my + 4), (cx - 6, cy + 13)], 5, s)
    if len(jaw): f.line(1.1, jaw, (.6, 1.7, 1.7, .6), s)
    f.add(-1.2, [(mx - 8, chin - 3.6), (mx + .6, chin - 2.6), (mx + 8, chin - 6.6), (mx + 6, chin + 3), (mx - 6, chin + 3)], 3, s)
    for (a, b, y), k in ((near, 1.6), (far, 1.)): f.add(-k, [(a - 3, y - 6.6), ((a + b) / 2, y - 8.2), (b + 1.4, y - 5.8), (b + 2.4, y - .6), (b - 2, y + 2.4), (a, y + 1.6)], 4.5, s)
    f.add(-1.8, [(rx + 3, ry), (bx + 2.6, by), (tx + 2, ty - 4), (tx + 5.4, by2), (tx + 2.6, by2 + 2.6), (tx - 2, by2 + 1.4), (tx - 1.6, ty - 2)], 1.6, s)
    f.add(2.1, [(rx - 1.4, ry - .4), (rx + 1.8, ry), (bx + .6, by), (bx + 1, by + 4), (tx, ty), (tx - 1, ty + 3.4), (tx - 5, ty + 1), (rx + .2, ry + 9)], 1.8, s)
    f.line(-2.7, [(rx + 3, ry + .8), (bx + 1.8, by), (bx + 2.2, by + 4), (tx + 1, ty - 1.6), (tx + q * .6, ty + 1), (tx, by2 + .4)], (.6, .75, .7, .8, .7), s)
    f.spot(1.5, tx - 1.6, ty + .6, q, q * .95, 0, s); f.spot(1.1, wx + 1.4, ty + 1.2, q, q * .9, 0, s); f.line(-1.8, [(wx - 1, by2 - 6), (wx - 2.2, by2 - 2.8), (wx - .8, by2 - .2)], (.5, .9, .5), s); f.line(-1.1, [(rx - 2, ry + 1), (rx - 1.6, ry + 7), (wx + 1, by2 - 7)], (1, .5), s)
    f.line(-3.2, [(wx + 1, by2 + .3), (wx + 1 + q * 1.1, by2)], (.7, .7), s); f.line(-2.3, [(tx - 2.2, by2 + .6), (tx + .4, by2 - .2)], (.6, .6), s); f.line(-1.3, [(wx - .4, by2 + .8), ((wx + tx) / 2, by2 + 1.5), (tx - .2, by2 + .7)], (.7, .8), s)
    y = {'glad': -.9, 'sad': 1.4, 'cross': .4}.get(mood, 0); m0 = my + .2
    f.shape(lip, 2.6, [(xl + 1.4, my - .4 + y), (mx - 3, my - lu), (mx, my - lu + .7), (mx + 2.8, my - lu), (xr - .6, my - .8 + y), (xr - 5, my + .6), (xl + 6, my + .6)]); f.shape(lip, 3.8, [(xl + 2.6, my + y), (xl + 6.4, my), (mx, my + .4), (xr - 4.4, my), (xr - 1.2, my - .6 + y), (xr - 4.6, my + ll * .8), (mx - .6, my + ll), (xl + 5.4, my + ll * .8)])
    f.spot(1.7, mx - 2.4, my + ll * .55, 3.6, max(ll * .34, .9), 0, lip); f.slope(-1, mx, my, xr, my, lip)
    if glad and teeth: f.line(0, [(xl - 1, my - 2.8), (xl + 3.8, my - .4), (mx, my + .5), (xr - 4, my - .5), (xr + .2, my - 3)], (.5, 1.5, .5), s + ' ' + lip, to=.6); f.lock('white', [(xl + 4.4, my - .7), (mx, my + .1), (xr - 4, my - 1)], (.4, .85, .4), 3.6, .8)
    else: f.line(0, [(xl - .8, my - 1.6 + y * 1.8 + (.8 if mood == 'cross' else 0)), (xl + 3.6, m0), (mx, m0 + .4), (xr - 4, m0 - .1), (xr, my - 1 + y)], (.5, .7, .45), s + ' ' + lip, to=.5)
    if glad: f.spot(.9, cx + 1, cy + 2, crx * .8, cry, 14, s); f.line(-1.2, [(wx - 3, by2 - 1), (xl - 2, my - 5.6), (xl - 3.4, my - 1.8)], (.4, .8, .4), s)
    f.line(-1.5, [(mx - 4.6, my + ll + 1.6), (mx - .4, my + ll + 2.4), (mx + 3.6, my + ll + 1.5)], (.5, 1, .5), s); f.spot(1, mx - .8, (my + ll + chin) / 2 + 1, 4.6, 2.2, 0, s)
    if age:
        a = min(age, 1.6); f.line(-1.1 * a, [(wx - 2.6, by2 - .6), (xl - 1.4, my - 5), (xl - 2.6, my - .4)], (.4, .9, .4), s); f.line(-.9 * a, [(near[0] + 2, near[2] + 5), ((near[0] + near[1]) / 2, near[2] + 6.6), (near[1], near[2] + 5)], (.4, .7, .4), s)
        for d, e in ((1.4, 3), (-.8, -.8), (-3, -4.6)): f.line(-.85 * a, [(near[0] - 1.4, near[2] + d), (near[0] - 4.6, near[2] + e)], (.5, .35), s)
        if age > 1: f.line(-.9, [(xl - .6, my + 1.6), (xl - 1.4, my + 5)], (.6, .4), s); [f.line(-.8, [(near[0] + 1, near[2] - d), (rx - 6, near[2] - d - 1.4), (rx + 1, near[2] - d)], (.3, .6, .3), s) for d in (14.6, 18.6)]
    if ear:
        ex, ey, k = ear; E = lambda *p: [(ex + a * k, ey + b * k) for a, b in p]; f.shape(s, base + .1, E((-4.4, -7), (-1.6, -9.6), (2.4, -8), (4.4, -1), (3.4, 5.6), (1, 9), (-2, 5), (-4.2, -1)), edge=-1)
        f.line(-2.2, E((-1.4, -5.6), (1, -4.2), (1.4, .2), (0, 3.4)), (.55, .9, .55), s); f.line(1.2, E((-3.2, -6.6), (-3.2, -1), (-1.6, 4.6)), (.5, .5), s); f.line(-1.5, E((3.8, -6), (4.6, 0), (3.2, 6.6)), (.6, .8, .5), s)
    f.earmask = f.mask([(ex + a * k, ey + b * k) for a, b in ((-4.4, -7), (-1.6, -9.6), (2.4, -8), (4.4, -1), (3.4, 5.6), (1, 9), (-2, 5), (-4.2, -1))])[0] >= .5 if ear else np.zeros((N, N), bool)

class over:
    """`with over(f, mask)`: whatever is painted inside, the masked pixels keep what they had: an ear in front of the hair."""
    def __init__(s, f, k): s.f, s.k = f, k
    def __enter__(s): s.m, s.v = s.f.m.copy(), s.f.v.copy()
    def __exit__(s, *a): s.f.m[s.k], s.f.v[s.k] = s.m[s.k], s.v[s.k]

def L(f, mat, p, w, v, r=1.7, sh=(), sd=.4, e=-1.1, on=None): f.lock(mat, p, w, v, r, sd, sh, e, on)
def neck(f, x0=48, x1=74, top=62, v=4, skin='skin', cords=False):
    s = skin; f.shape(s, v, [(x0 + 1, top), (x1, top + 14), (x1, top + 30), (x1 + 5, 116), (x0, 116), (x0 + 1, top + 28)]); f.slope(-2.6, x0 + 11, top + 24, x1 - 1, top + 28, s); f.slope(.7, x0 + 12, 94, x0, 100, s)
    f.add(-2.2, [(x0 - 2, top + 5), (x0 + 11, top + 17), (x1 - 2, top + 25), (x1 + 2, top + 23), (x1 + 1, top + 32), (x0 + 13, top + 29), (x0 + 2, top + 19)], 5, s)
    for a in ((0, 6) if cords else ()): f.line(.9, [(x0 + 5 + a, top + 20), (x0 + 9 + a, top + 34), (x0 + 15 + a, top + 46)], (1, .8), s); f.line(-1.1, [(x0 + 7.4 + a, top + 21), (x0 + 11.4 + a, top + 34), (x0 + 17 + a, top + 46)], (.8, .7), s)
def shoulders(f, mat, v, drop=0, wide=0, far=1.4):
    """The mass of the upper body in one cloth: far side, then the near side and the chest."""
    d, w = drop, wide; f.shape(mat, v - far, [(60, 106), (80, 99 + d), (95, 98 + d), (110 + w, 104 + d), (120 + w, 114 + d), (126 + w, 136), (56, 136)], edge=-1); f.add(1.2, [(95, 100 + d), (109 + w, 106 + d), (117 + w, 116 + d), (110, 117 + d), (99, 108 + d)], 5, mat)
    f.shape(mat, v, [(-4 - w, 136), (1 - w, 114 + d), (15 - w * .6, 101 + d), (35, 95 + d), (54, 102 + d), (68, 113), (74, 136)], edge=-1); f.add(1.7, [(4 - w, 115 + d), (17 - w * .6, 103 + d), (36, 97 + d), (43, 102 + d), (26, 110 + d), (10, 125 + d)], 7, mat); f.add(-1.2, [(46, 113), (62, 118), (74, 136), (42, 136)], 7, mat)
def folds(f, mat, *p):
    for q in p: f.line(-1.5, q, (.5, 1.2), mat); f.line(.9, [(x - 2.2, y) for x, y in q], (.4, .9), mat)
def begin(own, soft): return Face({**ALL, **own}, SOFT + soft)
def dusk_edge(f, own, *runs, air='bg glow'):
    """The light behind each of them, laid only where the figure meets open air."""
    a = f.on(air); g = begin(own, []); g.m = np.where(a, 0, f.m); g.v = f.v
    for r in runs: edge(g, *r)
    h = g.on('rim'); f.m[h] = g.m[h]; f.v[h] = g.v[h]
def finish(f): f.turn(); f.keep = np.isin(f.m, [f.id(k) for k in ('white', 'eyes', 'metal', 'glow', 'brass')]); return f.tidy()
