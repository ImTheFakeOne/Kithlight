"""Vesperine: it walks the line between day and night. One side of it is morning and the other is evening; it sets every foot on the seam. When it sleeps it closes both wings over itself, and there is an eclipse."""
from anatomy import *
Mat('dawn', ['#2c1a18', '#5e4030', '#94704c', '#c6a472', '#e8d0a0', '#f8ecc8', '#fffbea'], gloss=.10, lo=.20, hi=1.12)
Mat('dawngold', ['#2c1414', '#6c3a1c', '#ac6c24', '#dea43c', '#f8d472', '#fff4bc'], gloss=.42, lo=.20, hi=1.08, tight=.95)
Mat('evening', ['#0a0818', '#15122e', '#241f4a', '#383066', '#544a86', '#7c70aa', '#aca0cc'], gloss=.16, lo=.22, hi=1.14)
Mat('eveningdark', ['#070612', '#0e0c20', '#191634', '#28234c', '#403a6c', '#645c94'], gloss=.45, lo=.22, hi=1.10, tight=.95)
Mat('sunfire', ['#7a2a14', '#d8701c', '#f8b03c', '#ffe080', '#fffbe0'], glow=True, n=6, lo=.1, hi=.95)
Mat('moonfire', ['#2a2c58', '#7c86c4', '#bcc8ec', '#e8f0ff', '#ffffff'], glow=True, n=6, lo=.1, hi=.95)
Mat('vespit', ['#07060e', '#0b0914', '#151122', '#231d34'], n=3, lo=.5, hi=.9)
DAWN, EVE, SUN_, MOON_, GOLD = (NAMES[n] for n in ('dawn', 'evening', 'sunfire', 'moonfire', 'dawngold'))
def seam(tex=None, w=.30, bright=.8, frame_=None):
    """Morning to its left, evening to its right, and the thread of light where they meet."""
    def f(q):
        L = tex(q) if tex else q['L']; x = q['p'][:, 0] if frame_ is None else frame_(q['p']); edge = np.abs(x) < w; return np.where(edge, bright, L), np.where(edge, np.where(x > 0, SUN_, MOON_), np.where(x > 0, DAWN, EVE))
    return f
side = lambda s: ('dawn', 'dawngold', 'sunfire') if s > 0 else ('evening', 'eveningdark', 'moonfire')
def wing(b, s, root, fold, lift, back, ln=1., t=0.):
    """Two rows of long feathers from one arm. fold 0 open .. 1 shut along the flank."""
    c, sn = np.cos(lift), np.sin(lift); f = fold; m1, m2, _ = side(s); r = V(*root); X = lambda x, y, z: r + V(s * (x * c - y * sn), x * sn + y * c, z - back * x * .12) * ln
    el, wr, tp = X(6.5 * (1 - .60 * f), 3.4 * (1 - f) + 1.0 * f, -4.0 - 2.5 * f), X(14.0 * (1 - .72 * f), 5.5 * (1 - f) - 4.0 * f, 1.0 - 9.5 * f), X(20.0 * (1 - .84 * f), 4.4 * (1 - f) - 13.0 * f, -1.0 - 15.0 * f); b.loft([r, el, wr, tp], [2.4, 2.2, 1.6, .5], [2.0, 1.7, 1.2, .4], m1, n=26, m=14, up=(0, 1, .1), group=f'arm{s}')
    L = spline([r, el, wr, tp], 31)
    for row, (n, ln_, wd, mt) in enumerate(((13, 17.5, 1.75, m2), (11, 10.5, 1.9, m1))):
        for i in range(n):
            u = i / (n - 1); q = L[int(2 + u * 27)]; a = np.interp(u, [0, .5, 1], [-1.62, -1.25, -.42]) * (1 - f) + f * np.interp(u, [0, 1], [-1.75, -1.62]); d = unit(V(s * np.cos(a) * c * (1 - .7 * f), np.cos(a) * sn - .20 - .55 * f, np.sin(a))); l = ln_ * np.interp(u, [0, .5, .85, 1], [.62, .85, 1.0, .82]) * ln * (1 + .16 * f); up = unit(V(-s * sn, c, 0)) if f < .6 else V(s, .3, 0)
            lock(b, q - d * .4 + up * row * .5, q + d * l + up * row * .35, wd * ln, mt, group=f'q{row}{s}{i}', sag=.35, thick=.18, out=up, bias=-.03 + .04 * (i % 2) + .02 * row, n=11)
def antler(b, h, s, light, shift):
    """Its left antler is a tree at sunrise, its right one bare branches at night; each has its lamp."""
    m1, m2, gl = side(s); T = lambda x, y, z: h(s * x, y, z); r = 1.0
    if s > 0:
        beam = [T(1.6, 3.2, -1.2), T(3.4, 8.0, -3.6), T(7.4, 13.6, -4.6), T(10.0, 20.0, -3.4), T(8.8, 26.4, -1.6)]; tines = (((2.9, 7, -3.2), (4.4, 10.5, .8), (4.0, 14.2, 3.6), 1.0), ((5.4, 11, -4.4), (3.2, 15.8, -5.6), (3.6, 21.0, -6.0), .95), ((8.4, 16, -4.4), (12.4, 18.2, -5.2), (15.2, 22.6, -5.0), .95), ((9.8, 20.6, -3.2), (13.0, 24.4, -2.4), (13.6, 29.0, -1.6), .8), ((9.4, 23.4, -2.4), (6.6, 26.4, -2.0), (5.4, 30.0, -1.6), .7))
    else:
        beam = [T(1.6, 3.2, -1.2), T(4.2, 7.6, -4.2), T(8.6, 12.6, -6.4), T(10.6, 19.4, -6.0), T(7.2, 25.8, -3.6), T(3.4, 29.0, -1.6)]; tines = (((3.4, 6.4, -3.4), (5.0, 9.0, .6), (4.6, 12.0, 4.0), .9), ((7.0, 10.8, -5.8), (10.8, 11.8, -8.2), (14.4, 15.6, -9.4), .9), ((10.0, 15.6, -6.4), (13.8, 18.4, -7.0), (16.0, 23.4, -6.6), .85), ((10.4, 20.6, -5.6), (11.8, 25.4, -5.0), (10.6, 30.4, -4.0), .7))
    b.loft(beam, [1.55, 1.35, 1.2, .95, .55][:len(beam)] + [.10] * (len(beam) - 5) if s < 0 else [1.55, 1.4, 1.25, .95, .10], None, m2, n=34, m=12, bias=.04)
    for a0, a1, a2, r in tines: b.horn([T(*a0), T(*a1), T(*a2)], [r, r * .8, .10], m2, n=14, m=9, bias=.06)
    c = T(6.6 if s > 0 else 6.4, 17.6 + shift, -1.6 if s > 0 else -2.6)
    if s > 0:
        b.ball(c, [2.9, 2.9, 2.0], gl, bias=-.35 + .6 * light)
        for i in range(8): a = i * np.pi / 4 + .2; d = V(np.cos(a), np.sin(a), 0); b.horn([c + d * 3.2, c + d * 4.1, c + d * (5.0 + .7 * (i % 2))], .55, gl, n=6, m=7, bias=-.25 + .6 * light)
    else: A = np.linspace(-1.95, 1.95, 13) + .55; b.loft([c + V(np.cos(a) * 2.7, np.sin(a) * 2.7, 0) for a in A], np.maximum(.08, np.cos((A - .55) / 1.95 * np.pi / 2)) * 1.35, np.maximum(.08, np.cos((A - .55) / 1.95 * np.pi / 2)) * 1.1, gl, n=24, m=12, up=(0, 0, 1), bias=-.35 + .6 * light)
def eclipse(t, shut=True):
    """Asleep: a closed bud of two wings, morning and evening, and over it the moon laid on the sun."""
    b = Body(); w = 2 * np.pi * t; g = .3 * np.sin(w); b.loft([[0, 1, -1], [0, 8, -1], [0, 18 + g, -1], [0, 26 + g, -1]], [7.6, 11, 8, 2.4], [6.8, 9.4, 7, 2.2], 'vespit', n=20, m=26, up=(0, 0, 1))
    for s in (-1, 1):
        m1, m2, _ = side(s)
        for row, (n, y0, ln, wd, mt, out_) in enumerate(((9, 25, 25.0, 2.9, m2, 0), (8, 29.5, 22.5, 2.9, m1, .5), (6, 34, 15.5, 2.9, m2 if s > 0 else m1, 1.4))):
            for i in range(n):
                a = (i + .5) / n * np.pi * .99 + .012; R = np.interp(row, [0, 2], [3.2, 1.4]); q = V(s * np.sin(a) * R, y0 + g - .8 * (i % 2), np.cos(a) * R * .92 - 1); y1 = max(.3, y0 - ln + 1.4 * (i % 2)); w1 = np.interp(y1, [0, 7, 14, 21, 32], [12.6, 14.0, 12.4, 9.0, 3]) + out_ * .5; e = V(s * np.sin(a) * w1, y1, np.cos(a) * w1 * .84 - 1); mid = (q + e) / 2 + V(s * np.sin(a), .5, np.cos(a)) * (2.7 + row * .2); lock_ = lambda q_: q_['L'] - .12 * smooth(-np.abs(q_['v'] - .5), -.03, -.008); b.loft([q, mid, e * .85 + mid * .15, e], [wd * .7, wd * 1.05, wd * .62, .08], [.5, .75, .5, .08], mt, n=16, m=12, up=(s * np.sin(a), .2, np.cos(a)), tex=lock_, group=f'b{row}{s}{i}', bias=.03 * (-1) ** i)
    T = [[.0, 35 + g, 2.4], [0, 22 + g, 9.6], [0, 9, 13.0], [0, .6, 9.0]]; b.loft(T, [.45, .7, .7, .3], [.4, .5, .5, .3], 'sunfire', n=26, m=8, bias=-.1 + .2 * np.sin(w), up=(0, 0, 1))      # the seam
    if shut: c = V(0, 44 + 1.4 * np.sin(w), 0); A = np.linspace(0, 2 * np.pi, 49); b.loft([c + V(np.sin(a), np.cos(a), 0) * 6.6 for a in A], [1.3 + .9 * max(0, np.cos(a - .6 - w * .5)) ** 6 for a in A], np.full(49, .9), 'sunfire', n=60, m=10, up=(0, 0, 1), bias=.12); b.ball(c + [0, 0, .6], [6.0, 6.0, 1.6], 'eveningdark', bias=-.25); [b.horn([c + V(np.cos(a), np.sin(a), 0) * 7.8, c + V(np.cos(a), np.sin(a), 0) * 9.4, c + V(np.cos(a), np.sin(a), 0) * (10.6 + 1.5 * (i % 2))], .5, 'sunfire', n=6, m=7) for i, a in enumerate(np.linspace(0, 2 * np.pi, 13)[:-1])]
    return b
def vesperine(pose='idle', t=0.):
    w = 2 * np.pi * t; k = int(t * 4 + .01)
    if pose == 'sleep': return eclipse(t)
    if pose == 'faint' and k == 3: return eclipse(0, False)
    b = Body(); s1 = np.sin(w); idle, walk = pose == 'idle', pose == 'walk'; br = s1 * idle; at = k if pose == 'attack' else -1; sink = {'faint': [3, 10, 18][min(k, 2)], 'hurt': 2.4}.get(pose, {0: 2, 1: -3.0, 2: -1.0, 3: 0}.get(at, 0)); lean = {0: -2, 1: -3, 2: 5, 3: 2.4}.get(at, -3 if pose == 'hurt' else 0); rear = {0: 1, 1: 8.5, 2: 4.0, 3: 1}.get(at, 0)
    Y = 33.5 - sink - np.cos(2 * w) * .6 * walk + br * .25; fz = lean * .5
    b.loft([[0, Y - .4 - rear * .4, -12.8], [0, Y + .8 - rear * .4, -10], [0, Y - .6, -3.0], [0, Y - .3 + rear * .4, 3.6 + fz], [0, Y + 1.0 + rear, 9.4 + fz]], [2.0, 5.2, 4.5, 5.9 + br * .12, 3.8], [2.4, 6.0, 4.9, 7.4 + br * .12, 5.4], 'dawn', n=40, m=36, tex=seam(fur(20, 6, .03)), group='trunk')
    nod = {0: -.1, 1: -.3, 2: .30, 3: .12}.get(at, .3 if pose == 'hurt' else [.05, .4, .6][min(k, 2)] if pose == 'faint' else .04 * br); drop = {'faint': [2, 9, 16][min(k, 2)], 'hurt': 3}.get(pose, {2: 6, 3: 2}.get(at, 0)); q0 = V(0, Y + 22.5 + rear * 1.2 - drop, 14.6 + lean + drop * .5); look = .16 * s1 * idle; H = turned(q0 - [0, 2, 2], nod, look, .03 * s1 * idle); h = lambda x, y, z: H(*(q0 + V(x, y, z) * 1.10)); ux = unit(h(1, 0, 0) - h(0, 0, 0)); hx = lambda p: (p - q0) @ ux
    N = [V(0, Y + 1.0 + rear * .8, 6.4 + fz), V(0, Y + 8.6 + rear, 12.0 + lean * .7), (V(0, Y + 15.5 + rear * 1.1 - drop * .6, 13.0 + lean * .9)), h(0, -.6, -1.6)]; b.loft(N, [4.4, 3.4, 2.7, 2.5], [7.2, 4.6, 3.4, 3.0], 'dawn', n=30, m=30, up=(0, .7, -.7), tex=seam(fur(16, 5, .03)), group='trunk')
    b.loft([h(0, .1, -2.8), h(0, .7, -.6), h(0, .4, 2.2), h(0, -.9, 5.6), h(0, -2.0, 8.4), h(0, -2.3, 9.4)], [2.1, 3.0, 2.6, 1.8, 1.4, .8], [2.1, 2.9, 2.6, 1.9, 1.4, .8], 'dawn', n=30, m=30, group='head', tex=seam(w=.26, frame_=hx)); b.loft([h(0, -1.7, 1.2), h(0, -2.7, 4.8), h(0, -3.2, 7.8)], [1.7, 1.2, .8], [1.2, .9, .6], 'dawn', n=10, m=20, bias=-.05, tex=seam(w=0, frame_=hx)); b.ball(h(0, -1.75, 9.2), [.95, .75, .65], 'vespit', bias=.2)
    lit = .5 + .5 * np.sin(w) if idle else .7
    for s in (-1, 1):
        m1, m2, gl = side(s); eye(b, h(s * 2.25, .9, 2.8), 1.15, h(s * .85, .1, .55) - h(0, 0, 0), 'moonfire' if s > 0 else 'sunfire', 'vespit', lid=m1, tilt=-s * .28, shut=.5 if pose == 'hurt' else 1. if pose == 'faint' and k > 0 else .12); b.loft([h(s * 1.0, 2.1, 3.0), h(s * 2.4, 2.2, 2.4), h(s * 3.0, 1.3, .6)], [.4, .55, .3], [.35, .45, .3], m2, n=9, m=10, bias=.05)
        fl = .4 * np.sin(w + s) * idle; e0 = [h(s * 2.2, 2.0, -1.6), h(s * 5.0, 2.8 + fl, -3.0), h(s * 8.0, 2.4 + fl, -4.6)]; b.loft(e0, [.8, 1.5, .12], [.5, .55, .1], m1, n=12, m=12, up=(0, .5, .8)); antler(b, h, s, (lit if s > 0 else 1 - lit) if idle else lit, ((lit if s > 0 else 1 - lit) - .5) * 3.0 if idle else 0)
        for i in range(6): u = i / 5; q = N[0] * (1 - u) + N[2] * u + V(s * (3.6 - 1.4 * u), 1.0 * (1 - u), 2.6 * (1 - u) + 1.6 * u); lock(b, q, q + V(s * 1.2, -6.8 + 2.4 * u, 1.2 - 1.0 * walk) + V(.3 * np.sin(w + i), 0, 0), 1.7 - .5 * u, m1 if i % 2 else m2, group=f'man{s}{i % 2}', out=(s * .6, .1, .8), sag=.6)
        op, lf_ = {'idle': (.94 - .03 * s1, -.20), 'walk': (.55, .28 + .16 * np.sin(2 * w)), 'attack': ([.6, 0, .05, .4][k], [.3, 1.05, -.20, .1][k]), 'hurt': (.5, .4), 'faint': ([.7, .5, .7][min(k, 2)], -.1)}[pose]; wing(b, s, (s * 4.6, Y + 5.4 + rear * .5, 3.0 + fz), op, lf_, .4, 1.12)
        for front in (True, False):
            st, lf, fold = gait(t, PHASE[front, s], 6.6, 5.0) if walk else ({(True, 1): 2.6, (True, -1): -1.0, (False, 1): -2.4, (False, -1): 1.6}[front, s], 0., 0.)
            if idle and front and s > 0: st, lf, fold = 4.6, 5.0 + .5 * s1, .75                                                         # one foot held over the line
            if at == 1 and front: st, lf, fold = 5.0 + s, 15 + 2 * s, .8
            if at == 2 and front: st, lf, fold = 8.5, 6.0, .4
            z0 = 7.4 if front else -10.4; foot = V(s * (.75 if pose != 'faint' and pose != 'hurt' else 3.6), lf, z0 + st + fz * front); hp = V(s * (3.2 if front else 3.0), Y - .4 + (rear * .6 if front else -rear * .4), z0 - .2 + fz * front)
            if pose == 'faint' and k > 0: foot = V(s * 6.0, 0, z0 + (6 if front else 5))
            (foreleg if front else hindleg)(b, hp, foot + [0, 1.8, 0], 1.42 if front else 1.38, m1, m1, fold, group='trunk' if False else f'tr{s}', tex=fur(9, 3, .02)); b.loft([foot + [0, 3.4, -.5], foot + [0, 1.6, .3], foot + [0, .1, 1.3]], [1.15, 1.35, 1.0], [1.3, 1.6, 1.0], m2, n=9, m=12, up=(0, 1, .2))
            for i in range(3): a = (i - 1) * 1.1 + np.pi; q = foot + [0, 6.4, -.6]; lock(b, q, q + [np.sin(a) * 1.8, -4.4, np.cos(a) * 1.8 - .4], .85, m1, out=(np.sin(a), 0, np.cos(a)), sag=.3)
    # a long tail in two halves, like cloth
    for s in (-1, 1):
        m1, m2, _ = side(s)
        for i in range(4): sw = 1.4 * np.sin(w - .8 - i * .3) * (idle or walk); x = s * (.5 + i * .75); lock(b, [x * .5, Y + 2.2 - rear * .4, -12.6], [x * 1.8 + sw, max(1.0, Y - 24 + i * 3.4 + 9 * walk - rear), -19.5 + i * .6 - 7 * walk], 1.8, m2 if i % 2 else m1, group=f'ta{s}{i}', out=(s * .5, .2, -1), sag=-1.6 if not walk else 2.0, thick=.3, n=14)
    b.loft([[0, .12, z] for z in np.linspace(-20, 22, 6)], [.05, .38, .5, .5, .38, .05], [.12] * 6, 'sunfire', n=20, m=8, bias=-.12 + .12 * s1)                                                    # the line
    return b
