"""Arachnotate: Footnote with a library behind it. The fan is nine loose leaves, all written over; one feeler holds the red pen. Asleep it is a pile of books with green markers in them."""
from anatomy import *
from parts import turned, mix, spin, whole
import footnote as fn
Mat('quarto', ['#0b0717', '#160e2c', '#251746', '#382462', '#503684', '#7050a6', '#9a7cc6', '#c9b2e2'], lo=.20, hi=1.16)
Mat('quartolow', ['#0a0614', '#130c24', '#20143a', '#322054', '#493272', '#684c94'], lo=.20, hi=1.12)
Mat('foolscap', ['#4a3830', '#947c60', '#c0a980', '#e0cda4', '#f3e8c8', '#fcf7e6'], lo=.10, hi=.90)
Mat('foxed', ['#46321f', '#8a6a42', '#b4925c', '#d4b67e', '#e9d3a2', '#f6e9c6'], lo=.10, hi=.90)
Mat('calfskin', ['#1f120d', '#40251a', '#6a3e26', '#935d36', '#ba864f', '#dcb47c'], gloss=.2, lo=.2, hi=1.1)
Mat('bluecloth', ['#0f1730', '#1b2b52', '#2b4676', '#436a98', '#6b95b6', '#a3c3d0'], gloss=.1, lo=.2, hi=1.1)
Mat('greencloth', ['#0d1f1c', '#183a30', '#275846', '#3f7a5a', '#6a9f74', '#a2c59a'], gloss=.1, lo=.2, hi=1.1)
Mat('redpen', ['#3c0c18', '#7c1a2c', '#b8303c', '#e0605a', '#f7a48e'], n=6, lo=.2, hi=1.0)
INK, RED, GRN, TOOL = NAMES['inkline'], NAMES['rednote'], NAMES['limefoot'], NAMES['tooling']
def leafpage(b, c, d, s, n, L, W, k, curl=0.):
    """One leaf of the fan: from c along d, s across, n towards the reader; k picks what is written on it."""
    u, v = np.meshgrid(np.linspace(0, 1, 26), np.linspace(-1, 1, 17), indexing='ij'); w = W * (.16 + .84 * smooth(u, -.05, .55)) * (1 - .10 * smooth(np.abs(v), .5, 1) * (u > .9)); r = L * u - .8 * (np.abs(v) ** 3) * (u > .85)
    P = c + d * r[..., None] + s * (w * v)[..., None] + n * ((1.1 * (1 - v * v) * u + curl * u ** 2.2) * 1.0)[..., None]
    def write(q):
        y, x = q['u'] * L, (q['v'] * 2 - 1) * W; m = np.full(y.shape, -1); wd = W * (.16 + .84 * smooth(q['u'], -.05, .55)); row = np.floor(y / 2.2); f = np.modf(y / 2.2)[0]; lim = wd * .70; end = lim * (1 - .55 * np.modf(np.sin(row * 12.9 + k * 3.7) * 43.7)[0] * (np.modf(row * .37 + k * .5)[0] > .4)); line = (f > .50) & (y > L * .40) & (y < L * .93) & (x > -lim) & (x < end); m[line] = INK
        if k % 3 == 0: m[(np.abs(np.hypot(x + .2, (y - L * .66)) - W * .52) < .42) & (y > L * .4)] = RED                       # somebody has put a ring round it
        if k % 3 == 1: m[(np.abs(x - W * .78) < .34) & (y > L * .52) & (y < L * .84)] = RED; m[(np.abs(y - L * .62) < .34) & (x > 0) & (x < W * .78)] = RED
        if k % 3 == 2: m[(np.abs(y - L * .74 - .5 * np.sin(x * 2.2)) < .40) & (np.abs(x) < W * .66)] = GRN; m[(np.hypot(x - W * .5, y - L * .90) < .62)] = RED
        return q['L'] * .9 + .12 - .18 * smooth(-q['u'], -.34, -.12) + .06 * smooth(np.abs(q['v'] - .5), .40, .5), m
    b.grid(P, 'foolscap' if k % 2 else 'foxed', tex=write, group=f'page{k}'); b.grid(P - n * .5, 'foxed', group=f'page{k}', bias=-.06)
def bound(b, y, yaw, W, L, T, mat, x=0., z=0.):
    """A shut book lying at height y; returns the height of its top."""
    M = spin(0, yaw, 0); P = lambda *v: V(x, y, z) + M @ V(*v); slab = lambda y_, h, w, l, m, **k: b.loft([P(0, y_, q) for q in (-l, -l + .1, -l * .4, l * .4, l - .1, l)], [.1, w, w, w, w, .1], [.05, h, h, h, h, .05], m, n=26, m=28, sq=8, up=(0, 1, 0), **k); g = f'bd{y:.1f}'
    band = lambda q: (q['L'], np.where(np.abs(np.abs(((q['p'] - V(x, y, z)) @ M)[..., 2]) - L * .55) < .45, TOOL, -1))
    slab(.5, .5, W, L, mat, group=g + 'a'); b.loft([P(0, y_, 0) for y_ in (.9, 1 + T, 1.1 + 2 * T)], [W - .8] * 3, [L - .8] * 3, 'leafedge', n=14, m=36, sq=9, up=tuple(M @ V(0, 0, 1)), tex=lambda q: q['L'] - .13 * (np.modf(q['p'][..., 1] / .85 + 9)[0] < .42), group=g + 'p'); slab(1.4 + 2 * T, .5, W, L, mat, group=g + 'b', tex=band)
    b.loft([P(-W + .1, .95 + T, q) for q in (-L, 0, L)], [1.0] * 3, [T + .95] * 3, mat, n=18, m=16, sq=3, up=(0, 1, 0), tex=band, group=g + 's'); return y + 1.9 + 2 * T
def pen(b, tip, d, L=9.5, sway=0.):
    tip, d = V(*tip), unit(V(*d)); s = unit(np.cross(d, [0, .2, 1])); f = tip + d * L * .62; b.loft([tip, tip + d * L * .4, f], [.14, .34, .36], None, 'milkfang', n=8, m=7, up=(0, .1, 1)); b.loft([tip + d * L * .30, f, tip + d * L + s * (1.2 + sway)], [.5, 1.9, .2], [.25, .35, .1], 'redpen', n=16, m=10, up=(0, .1, 1), tex=lambda q: q['L'] - .14 * (np.modf(q['u'] * 6)[0] < .25)); b.ball(tip, [.34, .4, .34], 'rednote')
def pile(b, breath, w):
    """What a visitor finds: books, green ribbons left in them, the red pen for a marker."""
    y = 0; tops = []
    for mat, yaw, W, L, T, x, z in (('calfskin', .15, 11.5, 13.5, 1.9, 0, 0), ('bluecloth', -.22, 10.2, 12.0, 1.4, .6, -.4), ('greencloth', .42, 9.2, 11.0, 2.1, -.5, .3), ('calfskin', .02, 8.6, 10.2, 1.2, .5, .2)): tops.append((y, yaw, W, L, T, x, z)); y = bound(b, y, yaw, W, L, T, mat, x, z)
    n0 = len(b.v); fn.shutbook(b, 0, .12 * breath)
    for v in b.v[n0:]: v[:, 1] += y
    for i, (j, sx, off) in enumerate(((0, -4, .6), (0, 5, .3), (1, 0, .8), (2, -3.5, .4), (2, 3.5, .9), (3, 1.5, .5))):
        y0, yaw, W, L, T, x, z = tops[j]; M = spin(0, yaw, 0); P = lambda *v: V(x, y0, z) + M @ V(*v); h = 1 + T * (.6 + off); front = i % 2 == 0; e = [P(sx, h, L - 1), P(sx + .1, h, L + .9), P(sx + .3, max(h - 2.2, .4 - y0), L + 2.4)] if front else [P(W - 1, h, sx), P(W + .9, h, sx), P(W + 2.3, max(h - 2.2, .4 - y0), sx + .2)]; b.loft(e, [.95, 1.05, .5], [.75, .85, .45], 'limefoot', n=12, m=12, group=f'mk{i}x')
    top = y + 8.0; pen(b, (-3.0, top - 2.4, -2.0), (-.35, 1, -.1), 10, .4 * breath)
def arachnotate(pose='idle', t=0.):
    b = Body(); w = 2 * np.pi * t; k = int(t * {'hurt': 2, 'sleep': 2}.get(pose, 4) + .01); idle, walk = pose == 'idle', pose == 'walk'; s1 = np.sin(w); at = k if pose == 'attack' else -1; fa = k if pose == 'faint' else -1
    if pose == 'sleep': pile(b, k, w); return b
    if fa == 3: pile(b, 0, w); return b
    Y = {'idle': 12.4 + .45 * s1, 'walk': 12.6 + .5 * np.sin(2 * w), 'attack': [10.5, 15.0, 11.5, 12][k % 4], 'hurt': [9.6, 11.4][k % 2], 'faint': [9.5, 6.0, 4.6, 0][k % 4]}[pose]; Z = {'attack': [-3, -4, 7, 2.5][k % 4], 'hurt': [-3.5, -1.5][k % 2]}.get(pose, 0.); nod = {'attack': [.10, -.42, .16, .05][k % 4], 'hurt': [-.2, -.06][k % 2], 'faint': [.05, .10, .12, 0][k % 4]}.get(pose, .02 * s1)
    T = turned((0, Y, Z), nod, 0, .03 * np.sin(w) * walk); B = lambda x, y, z: T(x, y, z); H = turned(B(0, .4, 4.2), nod + .06 * np.cos(w) * idle, .20 * s1 * idle, .16 * s1 * idle); F = lambda x, y, z: H(x, y, z); vel = fur(10, 7, .05)
    # a high hind body, a waist like a comma, a broad fore body
    chev = lambda q: vel(q) + .15 * (np.abs(np.modf(q['u'] * 5 + np.abs(q['v'] - .5) * 2.2)[0] - .5) < .15) * (np.abs(q['v'] - .5) < .22)
    b.loft([B(0, .8, -3.6), B(0, 2.6, -6.0), B(0, 4.2, -10.5), B(0, 3.6, -15.5), B(0, 1.6, -18.6)], [1.7, 5.2, 7.2, 5.2, .7], [1.6, 4.8, 6.6, 4.8, .6], 'quarto', n=30, m=30, tex=chev, group='hind'); b.horn([B(0, 1.8, -18), B(0, .4, -20), B(0, -.8, -20.8)], 1.1, 'quartolow', n=8, m=9)
    b.loft([B(0, .2, -4.0), B(0, 1.2, -1.4), F(0, 1.0, -1.6), F(0, 1.1, 1.6), F(0, .5, 3.4)], [2.6, 5.4, 6.2, 5.4, 4.0], [2.2, 3.8, 4.5, 4.2, 2.9], 'quarto', n=26, m=28, tex=vel, group='fore')
    # the leaves
    op = {'attack': [.9, 1.22, 1.28, 1.05][k % 4], 'hurt': [.62, .85][k % 2], 'faint': [.8, .45, .2, 0][k % 4]}.get(pose, 1 + .03 * s1 + .04 * np.sin(2 * w + .6) * walk); tip = {'attack': [-.10, -.25, .30, .1][k % 4], 'hurt': -.35, 'faint': [-.2, -.7, -1.1, 0][k % 4]}.get(pose, .03 * np.sin(w - .7)) - .16 + nod * .5; R0 = B(0, 6.6, -9.0); Mx = spin(tip, 0, 0)
    for i in (0, 8, 2, 6, 4, 1, 7, 3, 5):
        a = (i - 4) * .375 * op; odd = i % 2; fl = .05 * np.sin(w + i * .9) * (idle or walk); d = Mx @ V(np.sin(a + fl), np.cos(a + fl), 0); s = Mx @ V(np.cos(a + fl), -np.sin(a + fl), 0); n = Mx @ V(0, 0, 1); leafpage(b, R0 + n * (1.5 * odd - .28 * abs(i - 4)), d, s, n, (27.5, 25.0)[odd] - .5 * abs(i - 4), 5.6, i, curl=1.6 + 1.2 * np.sin(w + i) * (idle or walk) * .5)
    b.loft([R0 + Mx @ V(x, -.6 + .5 * (1 - abs(x) / 5), .6) for x in (-5, -2.5, 0, 2.5, 5)], [1.3, 2.2, 2.5, 2.2, 1.3], [1.2, 2.0, 2.3, 2.0, 1.2], 'binding', n=16, m=16, up=(0, 0, 1), group='clasp', tex=lambda q: (q['L'], np.where(np.abs(np.abs(q['u'] - .5) - .28) < .05, TOOL, -1))); b.loft([B(0, 5.0, -10), R0], [3.4, 2.4], None, 'quartolow', n=6, m=14, up=(0, 0, 1))
    # face: jaws, long fangs, eight eyes, two of them for reading
    gape = {0: .2, 1: 1.2, 2: .7, 3: .3}.get(at, .08)
    for sd in (-1, 1):
        b.loft([F(sd * 1.7, -.6, 2.6), F(sd * 2.0, -2.2, 4.0), F(sd * (2.0 + gape * .4), -4.4, 4.0 + gape)], [1.7, 1.8, 1.25], [1.6, 1.75, 1.2], 'quartolow', n=12, m=14, group=f'jaw{sd}'); b.horn([F(sd * (2.0 + gape * .4), -4.2, 4.3 + gape), F(sd * (1.8 + gape * .3), -6.0, 5.0 + gape * 1.4), F(sd * 1.0, -7.4, 4.0 + gape)], .85, 'milkfang', n=10, m=9, tip=.1)
        sh = [0, .8, 1, 1][fa % 4] if fa >= 0 else .5 if pose == 'hurt' and k == 0 else 0
        eye(b, F(sd * 2.25, 1.75, 4.15), 1.95, F(sd * 2.7, 2.1, 6.2) - F(sd * 2.25, 1.75, 4.15), 'limeeye', 'inkpit', pupil=.30, lid='quartolow', tilt=-sd * .16, shut=sh)
        if sh < .7:
            b.ball(F(sd * 2.25 - .6, 2.5, 5.5), [.32, .32, .26], 'milkfang', bias=.4)
            for x, y, z, r in ((4.7, 1.9, 2.4, .92), (4.1, 3.6, .6, .72), (2.0, 4.4, 1.6, .62)): b.ball(F(sd * x, y, z), [r, r, r * .85], 'limeeye', bias=.02)
        lock(b, F(sd * .3, 4.0, 3.9), F(sd * 5.0, 3.4, 2.7), 1.15, 'quarto', out=(0, .5, 1), thick=.55, sag=.5, group=f'brow{sd}', bias=.08)
        for j in range(4): lock(b, F(sd * (.9 + j * 1.35), 4.4 - j * .35, -.8), F(sd * (1.3 + j * 1.9), 6.9 - j * .7, -3.6), .8, 'quarto', out=(0, 1, .6), sag=.6, group=f'ruff{j}', bias=.07)
        q = .7 * np.sin(w * 2 + sd) * (idle or walk); wr = .8 * np.sin(w) * idle
        if sd > 0: h1 = F(4.4 + wr, -2.6, 9.0) if at < 0 else F(4.6, .5, 8.5); b.loft([F(3.4, -.8, 2.4), F(5.2, .8, 5.6), F(5.2, .2, 7.6), h1], [1.0, .95, .95, .7], None, 'quartolow', n=16, m=11, group='palp1'); b.ball(h1, [1.05, 1.1, 1.05], 'limefoot'); pen(b, h1 + V(-1.3, -2.6, 1.3), (.42, .86, -.18), 11.5, .5 * s1)
        else: b.loft([F(-3.4, -.8, 2.4), F(-4.8, .2, 5.6), F(-4.2, -2.6 + q, 7.8), F(-3.6, -4.4 + q, 7.6)], [1.0, .95, 1.05, .6], None, 'quartolow', n=16, m=11, group='palp0'); b.ball(F(-3.7, -4.1 + q, 7.7), [1.1, 1.25, 1.1], 'limefoot')
    # legs: long, the knees higher than the back
    for sd in (-1, 1):
        for i, (az, R, kn, hz) in enumerate(((.55, 23.5, 12.0, 3.0), (1.15, 22.5, 12.8, 1.0), (1.90, 22.0, 13.0, -1.2), (2.58, 24.5, 13.0, -3.2))):
            ph = .5 * ((i + (sd > 0)) % 2) + i * .06; f, l_, fo = gait(t, ph, 4.6, 4.4) if walk else (0, 0, 0); base = B(sd * 4.2, -.8, hz); g = V(sd * np.sin(az) * R, .45 + l_, np.cos(az) * R - 1.5 + f + Z * .35 * (pose != 'attack'))
            if idle and i == 0 and sd < 0: tap = max(0, np.sin(w)); g = g + V(1.4 * tap, 5.5 * tap, 2.0 * tap)
            if at >= 0 and i == 0: g = [V(sd * 12, .4, 13), V(sd * 13, 32, 12), V(sd * 6, 4.5, 29), V(sd * 9, .4, 22)][at]
            if at >= 0 and i == 1: g = [V(sd * 19, .4, 5), V(sd * 19, 14, 13), V(sd * 14, .4, 18), V(sd * 19, .4, 9)][at]
            if pose == 'hurt': g = g * V(.84, 1, .84)
            if fa > 0: g = g * V(*[(1, 1, 1), (.94, 1, .94), (.72, 1, .72)][fa])
            up_ = kn * ({'hurt': .7}.get(pose, [1, .8, .7][fa] if fa >= 0 else 1)); K_ = base * .52 + g * .48; K_ = V(K_[0], max(base[1], g[1] * .8) + up_ * .60 + fo * 1.2, K_[2]); sh_ = K_ * .40 + g * .60 + V(sd * np.sin(az) * 1.9, .5, np.cos(az) * 1.9); r = (1.45, 1.3, 1.3, 1.45)[i]
            b.loft([base, base * .5 + K_ * .5 + V(0, 1.1, 0), K_], [r * 1.05, r * 1.18, r * .80], None, 'quarto', n=16, m=13, group=f'th{sd}{i}', tex=vel); b.ball(K_, r * .92, 'quarto', group=f'th{sd}{i}', bias=.04); b.loft([K_, K_ * .5 + sh_ * .5, sh_], [r * .80, r * .74, r * .60], None, 'quartolow', n=14, m=12, group=f'sh{sd}{i}', bias=.05, tex=lambda q: q['L'] + .16 * (np.abs(q['u'] - .45) < .06)); b.loft([K_ * .10 + sh_ * .90, sh_ * .45 + g * .55, g], [r * .72, r * .70, r * .28], None, 'limefoot', n=14, m=12, group=f'ft{sd}{i}')
    for v in b.v: v[:, 1] = np.maximum(v[:, 1], .1)
    return b
KITH = {47: dict(make=arachnotate, size=(116, 104, 76), own=True, face=((0, 13.5, 7), 1.45, 32))}
