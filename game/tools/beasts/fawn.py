"""Burrling: a roe fawn that everything sticks to."""
import numpy as np
from pen import *; from parts import *
Mat('fawn', ['#1f1213', '#38211d', '#573426', '#7a4a30', '#9d653d', '#bf8450', '#dca970', '#f0cd98'], lo=.22, hi=1.14)
Mat('roe', ['#1a1013', '#2f1c1c', '#4a2c26', '#69402e', '#895636', '#a97146', '#c99560', '#e6bf8a'], lo=.22, hi=1.16)
Mat('frond', ['#0d1c1c', '#18342e', '#25503a', '#3b6b3e', '#5f8a44', '#93ab54', '#c6cb78'], lo=.22, hi=1.1)
Mat('bramble', ['#1a1218', '#36242a', '#5a3c38', '#82594a', '#ab8062', '#d3b088'], lo=.22, hi=1.08)
Mat('blossom', ['#6a4a5c', '#b48a9c', '#e3bfc6', '#f8e6e2', '#ffffff'], n=5, lo=.2, hi=.85)
Mat('cream', ['#3a231f', '#6f4a3a', '#a27a5c', '#cba985', '#e8d1ac', '#f8ecd0'], hi=1.0)
Mat('hoofy', ['#100c10', '#1f171b', '#36282a', '#55413e', '#83695d'], gloss=.2, hi=1.05)
Mat('sprig', ['#10211d', '#1d3f2c', '#2f6034', '#52843a', '#86a944', '#c3d069'], hi=1.05)
Mat('burr', ['#1a1710', '#332d1c', '#5a5129', '#857a3a', '#b5a852', '#dbd183'], hi=1.0)
Mat('bug', ['#2a0c14', '#6e1620', '#b32f2a', '#e2603c', '#ffab7a'], gloss=.5)
Mat('nose', ['#0d0a0e', '#19131a', '#2d232a', '#4f4046', '#8c7a7c'], gloss=.5, hi=1.0)
CREAM, NOSE = NAMES['cream'], NAMES['nose']
def burr(b, c, r, out, seed=0):
    rng = np.random.default_rng(seed); c = np.asarray(c, float) + unit(np.asarray(out, float)) * r * .75; b.ball(c, r * .95, 'burr', group=f'burr{seed}')
    for _ in range(30): d = unit(rng.normal(size=3)); b.horn([c + d * r * .7, c + d * r * 1.55], r * .20, 'burr', n=4, m=6, tip=.1, group=f'burr{seed}', bias=.05)
def frond(b, root, tip, w, up, bias=0, group=None, sag=1.5):
    """A fern leaf: teeth down both sides, a pale rib."""
    root, tip, up = (np.asarray(x, float) for x in (root, tip, up)); mid = (root + tip) / 2 + up * sag; f = np.linspace(0, 1, 19); W = w * (np.sin(np.pi * np.clip(f * .92 + .06, 0, 1)) ** .7) * np.where(np.arange(19) % 2, 1., .52); W[-1] = .1
    b.loft([root, mix(root, mid, .55) + up * .2, mid, mix(mid, tip, .6), tip], W, np.full(19, .22), 'frond', n=46, m=9, up=up + [.01, 0, .01], bias=bias, group=group, tex=lambda q: q['L'] + .12 * smooth(-np.abs(q['v'] - .5), -.07, -.02) - .10 * (np.modf(q['u'] * 9)[0] < .3))
def blossom(b, c, out, r):
    out = unit(np.asarray(out, float)); a = unit(np.cross(out, [.3, 1, .2])); e = np.cross(out, a)
    for j in range(5): d = a * np.cos(j * 1.2566) + e * np.sin(j * 1.2566); b.loft([c, c + d * r * .55 + out * r * .25, c + d * r * 1.15 + out * r * .2], [r * .2, r * .48, r * .2], [r * .15, r * .16, r * .08], 'blossom', n=7, m=8, up=out, group='flower')
    b.ball(c + out * r * .3, r * .34, 'burr', bias=.25)
def brow(b, h, sd, w2, idle):
    """Bramble stems in place of antlers: thorned, leaved, just come into flower."""
    k = 1. if sd > 0 else .92; P = lambda x, y, z: h(sd * x * k, 2.4 + y * k, z); st = lambda pts, r: b.horn([P(*p) for p in pts], r, 'bramble', n=22, m=10, tip=.3, bias=.05)
    st(((1.2, 0, -.6), (2.6, 3.4, -2.2), (5.6, 6.6, -3.4), (7.4, 10.6, -2.4), (6.9, 14.6, -.4)), 1.0); st(((2.2, 2.6, -1.8), (3.4, 4.6, 1.2), (4.2, 7.6, 3.0)), .72); st(((5.3, 6.3, -3.3), (8.4, 7.2, -4.0), (11.2, 10.0, -4.0)), .75); st(((7.2, 9.8, -2.7), (5.0, 11.4, -4.6), (4.4, 14.2, -5.4)), .62)
    for p, d in (((1.9, 1.8, -1.5), (1.5, -.4, .5)), ((4.2, 5.4, -3.0), (-1.2, 1.2, .4)), ((6.8, 8.6, -3.0), (1.6, -.6, .6)), ((7.4, 12.0, -1.8), (1.5, .4, 0)), ((3.6, 5.3, 1.7), (1.3, -.3, .5)), ((9.2, 7.8, -4.1), (.3, -1.5, .3))): b.horn([P(*p), P(*(np.add(p, d)))], .42, 'bramble', n=5, m=6, tip=.08, bias=.16)
    for p, q, w in (((6.9, 14.4, -.4), (5.2, 17.6, .8), 1.25), ((11.2, 9.9, -4), (14.2, 11.4, -4.2), 1.2), ((4.2, 7.5, 3.0), (6.2, 9.0, 4.8), 1.15), ((5.0, 6.2, -3.2), (3.0, 8.4, -5.6), 1.2), ((7.3, 9.4, -2.6), (10.0, 11.6, -1.2), 1.1)): leaf(b, P(*p), P(*q), w, 'sprig', up=h.d(sd * .2, .4, 1), bias=.02)
    for p, o, r in ((((7.6, 11.2, -1.9), (sd * .4, .3, .9), 1.9), ((4.6, 8.0, 3.2), (sd * .5, .3, .8), 1.55)) if sd > 0 else (((5.9, 7.2, -2.8), (sd * .6, .2, .8), 1.75),)): blossom(b, P(*p), h.d(*o), r)
    b.ball(P(9.6, 8.6, -3.6), .8, 'bug', bias=.05)
def bracken(b, X, O, base, up, w2, live, lie):
    """A cape of ferns from the nape over the shoulders."""
    for k, (z, a, da, dz, w) in enumerate(((7.6, .15, 1.45, -1.0, 2.3), (7.6, -.15, -1.45, -1.0, 2.3), (4.6, .1, 1.50, -3.4, 2.5), (4.6, -.1, -1.50, -3.4, 2.5), (1.4, .1, 1.30, -4.8, 2.4), (1.4, -.1, -1.30, -4.8, 2.4), (-2.6, .05, .95, -5.4, 2.0), (-2.6, -.05, -.95, -5.4, 2.0))): sw = .35 * np.sin(w2 + k) * live; q = X(z, a, 1.0); e = X(max(z + dz, -11), a + da, 1.22) + [0, sw, sw]; frond(b, q, e, w, O(a + da * .5), bias=(-.02, .04)[k // 2 % 2], group=f'fern{k // 2}{k % 2}', sag=1.9)
    for k, a in enumerate((-2.2, -1.25, 0.001, 1.25, 2.2)): o = np.array([np.sin(a), 0, np.cos(a)]); p = mix(base, up, .30 + .12 * (k % 2)) + o * [2.6, 1, 3.0]; frond(b, p + [0, 1.0, 0], p + o * [2.2, 1, 1.8] + [0, -7.6 + 2.6 * lie + .3 * np.sin(w2 + k) * live, 0], 2.0, o + [0, .25, 0], bias=.02 * (k % 2), group=f'bib{k}', sag=1.2)
def burrling(pose='idle', t=0., old=False):
    """old: Brackenbuck, a yearling: longer in the leg and neck, deep in the chest, brambles on its brow and bracken on its shoulders."""
    b = Body(); q_ = 1. if old else 0.; HIDE = 'roe' if old else 'fawn'; w2 = 2 * np.pi * t; idle, walk = pose == 'idle', pose == 'walk'; i = int(t * {'attack': 4, 'faint': 4, 'hurt': 2, 'sleep': 2}.get(pose, 1) + .01); br = np.sin(w2) * idle
    lie = {'sleep': 1., 'faint': [.12, .55, .92, 1.][i % 4]}.get(pose, 0.); dead = pose == 'faint'; at = pose == 'attack'; push = [-1.5, -2.5, 5, 2][i % 4] if at else [-2.6, -1.2][i % 2] if pose == 'hurt' else 0
    Y = 22.5 * (1 - lie) + 5.4 * lie + br * .22 - (np.cos(2 * w2) * .55 if walk else 0) + ([-.8, 1.5, -1, 0][i % 4] if at else 0); sway = .4 * np.sin(w2) * walk; dy = [-.4, 2.0, -2.6, -.6][i % 4] if at else 0  # chest up or down
    G = lambda z: Y + dy * (z + 9) / 18
    # trunk: narrow, a little higher behind, belly tucked up
    zs = [-11.5, -9.2, -4.5, 1.5, 6.5, 9.8]; spots = [(.20, .27), (.29, .345), (.39, .29), (.50, .35), (.60, .30)]
    def hide(q):
        a = np.abs(q['v'] - .5); L = q['L'] - .12 * smooth(-a, -.09, -.02); m = np.full(len(a), -1)
        for u, v in (spots if not old else spots[:3]): m = np.where(np.hypot((q['u'] - u) * 24, (a - (.5 - v)) * 25) < (.92 if not old else .6), CREAM, m)
        return L, np.where(a > .405 + .02 * np.sin(q['u'] * 15), CREAM, m)
    b.loft([[sway * (k in (1, 2, 3)), G(z) + o, z + push] for k, (z, o) in enumerate(zip(zs, (.6, .9, .1, -.2, .1, .3)))], np.array([1.6, 3.7, 3.5, 4.15 + br * .1, 3.7, 2.0]) + q_ * np.array([0, .1, -.3, .1, .3, .3]), np.array([2.2, 4.4, 4.0, 4.9, 4.7, 3.0]) + q_ * np.array([0, .1, -.3, .5, 1.0, .8]), HIDE, n=36, m=36, sq=2.15, tex=hide, group='trunk')
    # neck and head, ears turning
    nod = .10 + .04 * br + .05 * np.sin(2 * w2) * walk + ([-.25, -.35, .75, .2][i % 4] if at else 0) + ([-.3, -.1][i % 2] if pose == 'hurt' else 0); yaw = .10 * np.sin(w2) * idle
    base = np.array([0, G(8) + 1.4, 8.2 + push]); up = np.array([0, G(8) + 13.2 + 1.8 * q_ + (([1, 1, -7, -2][i % 4]) if at else 0), 13.6 + 1.2 * q_ + push + (([-1.5, -2.5, 4, 1][i % 4]) if at else 0)]) + [0, .5 * np.sin(2 * w2) * walk, 0]
    rest = np.array([4.2 if not dead else 1.5, 6.8 if not dead else 3.2, 11.5 if not dead else 17.]) ; up = mix(up, rest, lie); nod = nod * (1 - lie) + (.30 if not dead else .05) * lie; yaw = yaw * (1 - lie) + (.9 if not dead else -.25) * lie; h = turned(up, nod, yaw, (.0 if not dead else .5) * lie, size=1.13 - .10 * q_)
    b.loft([base + [0, -.6, -1.6], base + [0, .2, .8], mix(base, up, .55) + [0, -.2 + 1.2 * lie, .9], h(0, -.6, -1.4)], np.array([3.0, 2.9, 2.2, 2.0]) * (1 + .12 * q_), np.array([4.4, 3.9, 2.7, 2.3]) * (1 + .18 * q_), HIDE, n=22, m=28, up=(0, .7, -.7), group='trunk', tex=lambda q: (q['L'], np.where((np.abs(q['v'] - .5) > .40) & (q['u'] > .25), CREAM, -1)))
    def face(q): a = np.abs(q['v'] - .5); return q['L'] - .10 * smooth(-a, -.10, -.02) * (q['u'] < .75), np.where((q['u'] > .955) & (a < .36), NOSE, np.where((a > .30 - .05 * (q['u'] > .82)) & (q['u'] > .30), CREAM, -1))
    b.loft([h(0, 0, -3.2), h(0, .6, -.8), h(0, .3, 1.8), h(0, -.75, 4.6 + .5 * q_), h(0, -1.35 - .1 * q_, 6.9 + 1.0 * q_), h(0, -1.4 - .1 * q_, 7.7 + 1.1 * q_)], [1.7, 3.3, 3.1, 1.85, 1.45, .8], [1.8, 3.1, 2.95, 1.9, 1.45, .8], HIDE, n=32, m=30, sq=2.2, tex=face, group='head')
    for sd in (-1, 1):
        eye(b, h(sd * 2.32, .55, 1.75), h.d(sd * .90, .12, .42), 1.25 - .15 * q_, 'leaf-eye', look=h.d(0, 0, 1), shut=1 if lie > .5 or (idle and i == 3 and False) else 0)
        b.loft([h(sd * 1.7, 1.75, .5), h(sd * 2.62, 1.85, 1.6), h(sd * 2.35, 1.0, 3.1)], [.4, .52, .2], [.3, .36, .15], HIDE, n=10, m=10, bias=.14 + .04 * q_, group='head')
        tw = (.9 * np.sin(w2 + sd) if idle else .8 * np.sin(2 * w2) if walk else -1.6 if at or pose == 'hurt' else 0) ; dr = 2.6 * lie; E = [h(sd * 1.7, 2.0, -1.5), h(sd * 4.2, 4.2 - dr * .4, -2.2 - abs(tw) * .3), h(sd * 6.4, 5.9 + tw * .3 - dr, -3.0 - abs(tw) * .6), h(sd * 8.6, 7.3 + tw * .5 - dr * 1.8, -3.6 - abs(tw))]
        b.loft(E, [.9, 1.95, 2.0, .15], [.7, .7, .55, .1], HIDE, n=18, m=16, up=h.d(0, .45, .9), bias=.02, group=f'ear{sd}', tex=lambda q: (q['L'], np.where((np.abs(q['v'] - .5) < .17) & (q['u'] > .18) & (q['u'] < .88), CREAM, -1)))
        if old: brow(b, h, sd, w2, idle); continue
        b.horn([h(sd * 1.05, 2.5, -.6), h(sd * 1.3, 4.0, -.9), h(sd * 1.7, 5.1, -.9)], [.62, .5, .3], 'burr', n=8, m=9)
        leaf(b, h(sd * 1.65, 4.9, -.9), h(sd * (2.6 + .4 * sd), 8.2, -1.0 + sd), 1.05, 'sprig', up=h.d(0, 0, 1), bias=.06)
    # what has stuck to it
    X = lambda z, a, r=1.: np.array([np.sin(a) * np.interp(z, zs, [1.6, 3.7, 3.5, 4.15, 3.7, 2.0]) * r, G(z) + np.cos(a) * np.interp(z, zs, [2.2, 4.4, 4.0, 4.9, 4.7, 3.0]) * r + .2, z + push]); O = lambda a: np.array([np.sin(a), np.cos(a), 0])
    if old: bracken(b, X, O, base, up, w2, idle or walk, lie)
    for k, (z, a, r) in enumerate(() if old else ((-7.6, .80, 1.65), (5.6, 1.05, 1.75), (-1.6, -.95, 1.6), (6.6, -.8, 1.4))): burr(b, X(z, a), r, O(a), k + 1)
    for z, a, ln, w, da, dz, bi in () if old else ((3.0, .1, 0, 2.3, 1.05, -3.2, .03), (1.0, -.1, 0, 2.2, -1.05, -3.6, .03), (-3.0, .0, 0, 2.3, 1.0, -3.4, .08), (-5.0, -.1, 0, 2.0, -.95, -3.6, .06)): leaf(b, X(z, a, .98), X(max(z + dz, -11), a + da, 1.16) + [0, .3, 0], w, 'sprig', up=O(a + da * .5), bias=bi)
    if not old: q = X(-9.6, 0); b.ball(q + [0, .5, 0], [1.0, .75, 1.2], 'bug'); b.ball(q + [0, .45, 1.15], [.55, .5, .5], 'nose')
    fl = (.8 * np.sin(2 * w2) if idle else .5 * np.sin(w2)); b.loft([[0, G(-11) + 2.0, -10.8 + push], [fl * .4, G(-11) + 2.3 - lie, -13 + push], [fl, G(-11) + .4 - lie, -14.4 + push]], [1.0, 1.45, .3], [.8, 1.0, .2], 'cream', n=12, m=12)
    # legs: long and thin with big joints, as a young one has them
    for sd in (-1, 1):
        for front in (True, False):
            ph = (t + {(True, 1): 0, (False, -1): .25, (True, -1): .5, (False, 1): .75}[(front, sd)]) % 1; st = lf = 0
            if walk: st = np.interp(ph, [0, .62, 1], [1, -1, 1]) * 5.2; lf = np.sin((ph - .62) / .38 * np.pi) * 4.2 if ph > .62 else 0
            elif lie < .3: st = {(True, 1): 1.0, (True, -1): -1.1, (False, 1): -1.3, (False, -1): 1.2}[(front, sd)]
            if at: st = [[-1, -2.5], [2, -2], [6, -4], [2, -1]][i % 4][0 if front else 1]; lf = [0, 3.0, 0, 0][i % 4] * front
            if pose == 'hurt': st = [2.5, 1.5][i % 2]
            fo = lf / 4.2; g = f'leg{sd}{front}'
            if front:
                x = sd * 2.7; hip = np.array([x, G(6.6) - .5, 6.6 + push]); S = [hip, [x * 1.05, G(6.6) - 6.2, 5.6 + push * .8 + st * .2], [x * 1.0, 9.6 + lf * .9, 7.3 + push * .5 + st * .62 + fo * 2.4], [x, 3.3 + lf, 6.4 + st - fo * 1.2], [x * 1.02, .8 + lf, 7.8 + st]]; R = [hip, [x * 1.5, 3.6, 4.4], [x * 1.55, 1.7, 10.0], [x * 1.3, 1.4, 5.4], [x * 1.3, 1.0, 4.0]]; r = [(2.0, 3.0), (1.35, 1.7), (1.18, 1.3), (.95, 1.05)]
            else:
                x = sd * 2.6; hip = np.array([x, G(-8.2) + .6, -8.2 + push]); S = [hip, [x * 1.3, G(-8.2) - 6.4, -6.0 + push * .8 + st * .3], [x * 1.05, 10.4 + lf * .8, -11.6 + push * .4 + st * .7], [x * 1.05, 3.5 + lf, -10.0 + st - fo * 1.2], [x * 1.08, .8 + lf, -8.8 + st]]; R = [hip, [x * 1.7, 3.9, -4.2], [x * 1.8, 1.7, -10.2], [x * 1.7, 1.4, -4.0], [x * 1.7, 1.0, -2.6]]; r = [(2.1, 3.5), (1.4, 2.0), (1.12, 1.35), (.95, 1.05)]
            j = [mix(p, q, lie) for p, q in zip(S, R)]
            bone(b, [j[0] + [0, 1.6, 0], mix(j[0], j[1], .45), j[1]], [r[0][0] * .8, r[0][0], r[1][0]], [r[0][1] * .8, r[0][1], r[1][1]], HIDE, group='trunk' if lie < .5 else g, m=18, bias=.02); bone(b, [j[1] + [0, .5, 0], mix(j[1], j[2], .5), j[2]], [r[1][0], r[1][0] * .82, r[2][0]], [r[1][1], r[1][1] * .8, r[2][1]], HIDE, group=g)
            b.ball(j[2], [r[2][0] * 1.08, r[2][0] * 1.15, r[2][1] * 1.05], HIDE, group=g, bias=.04); bone(b, [j[2], mix(j[2], j[3], .5), j[3]], [r[2][0], .82, r[3][0]], [r[2][1], .9, r[3][1]], HIDE, group=g, bias=-.04, tex=lambda q: (q['L'], np.where(q['u'] > .82, CREAM, -1)))
            bone(b, [j[3], mix(j[3], j[4], .7)], [.95, .85], [1.05, .95], 'cream', group=g, n=6, bias=-.08)
            for k in (-1, 1): b.loft([mix(j[3], j[4], .55) + [k * .32, 0, 0], j[4] + [k * .5, -.1, .2], j[4] + [k * .5, -.65, 1.2]], [.7, .75, .35], [.8, .85, .3], 'hoofy', n=8, m=10, up=(0, 1, .3), group=g + 'h')
    return b
KITH = {7: dict(make=burrling, size=(60, 72, 56), own=True, face=((0, 32.5, 11.5), 2.35, 34)), 8: dict(make=lambda p, t: burrling(p, t, True), size=(104, 100, 78), own=True, grow=1.2, face=((0, 40, 13), 1.35, 34))}
