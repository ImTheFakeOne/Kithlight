"""Burrling: a roe fawn that everything sticks to."""
import numpy as np
from pen import *; from parts import *
Mat('fawn', ['#1f1213', '#38211d', '#573426', '#7a4a30', '#9d653d', '#bf8450', '#dca970', '#f0cd98'], lo=.22, hi=1.14)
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
def burrling(pose='idle', t=0.):
    b = Body(); w2 = 2 * np.pi * t; idle, walk = pose == 'idle', pose == 'walk'; i = int(t * {'attack': 4, 'faint': 4, 'hurt': 2, 'sleep': 2}.get(pose, 1) + .01); br = np.sin(w2) * idle
    lie = {'sleep': 1., 'faint': [.12, .55, .92, 1.][i % 4]}.get(pose, 0.); dead = pose == 'faint'; at = pose == 'attack'; push = [-1.5, -2.5, 5, 2][i % 4] if at else [-2.6, -1.2][i % 2] if pose == 'hurt' else 0
    Y = 22.5 * (1 - lie) + 5.4 * lie + br * .22 - (np.cos(2 * w2) * .55 if walk else 0) + ([-.8, 1.5, -1, 0][i % 4] if at else 0); sway = .4 * np.sin(w2) * walk; dy = [-.4, 2.0, -2.6, -.6][i % 4] if at else 0  # chest up or down
    G = lambda z: Y + dy * (z + 9) / 18
    # trunk: narrow, a little higher behind, belly tucked up
    zs = [-11.5, -9.2, -4.5, 1.5, 6.5, 9.8]; spots = [(.20, .27), (.29, .345), (.39, .29), (.50, .35), (.60, .30)]
    def hide(q):
        a = np.abs(q['v'] - .5); L = q['L'] - .12 * smooth(-a, -.09, -.02); m = np.full(len(a), -1)
        for u, v in spots: m = np.where(np.hypot((q['u'] - u) * 24, (a - (.5 - v)) * 25) < .92, CREAM, m)
        return L, np.where(a > .405 + .02 * np.sin(q['u'] * 15), CREAM, m)
    b.loft([[sway * (k in (1, 2, 3)), G(z) + o, z + push] for k, (z, o) in enumerate(zip(zs, (.6, .9, .1, -.2, .1, .3)))], [1.6, 3.7, 3.5, 4.15 + br * .1, 3.7, 2.0], [2.2, 4.4, 4.0, 4.9, 4.7, 3.0], 'fawn', n=36, m=36, sq=2.15, tex=hide, group='trunk')
    # neck and head, ears turning
    nod = .10 + .04 * br + .05 * np.sin(2 * w2) * walk + ([-.25, -.35, .75, .2][i % 4] if at else 0) + ([-.3, -.1][i % 2] if pose == 'hurt' else 0); yaw = .10 * np.sin(w2) * idle
    base = np.array([0, G(8) + 1.4, 8.2 + push]); up = np.array([0, G(8) + 13.2 + (([1, 1, -7, -2][i % 4]) if at else 0), 13.6 + push + (([-1.5, -2.5, 4, 1][i % 4]) if at else 0)]) + [0, .5 * np.sin(2 * w2) * walk, 0]
    rest = np.array([4.2 if not dead else 1.5, 6.8 if not dead else 3.2, 11.5 if not dead else 17.]) ; up = mix(up, rest, lie); nod = nod * (1 - lie) + (.30 if not dead else .05) * lie; yaw = yaw * (1 - lie) + (.9 if not dead else -.25) * lie; h = turned(up, nod, yaw, (.0 if not dead else .5) * lie, size=1.13)
    b.loft([base + [0, -.6, -1.6], base + [0, .2, .8], mix(base, up, .55) + [0, -.2 + 1.2 * lie, .9], h(0, -.6, -1.4)], [3.0, 2.9, 2.2, 2.0], [4.4, 3.9, 2.7, 2.3], 'fawn', n=22, m=28, up=(0, .7, -.7), group='trunk', tex=lambda q: (q['L'], np.where((np.abs(q['v'] - .5) > .40) & (q['u'] > .25), CREAM, -1)))
    def face(q): a = np.abs(q['v'] - .5); return q['L'] - .10 * smooth(-a, -.10, -.02) * (q['u'] < .75), np.where((q['u'] > .955) & (a < .36), NOSE, np.where((a > .30 - .05 * (q['u'] > .82)) & (q['u'] > .30), CREAM, -1))
    b.loft([h(0, 0, -3.2), h(0, .6, -.8), h(0, .3, 1.8), h(0, -.75, 4.6), h(0, -1.35, 6.9), h(0, -1.4, 7.7)], [1.7, 3.3, 3.1, 1.85, 1.45, .8], [1.8, 3.1, 2.95, 1.9, 1.45, .8], 'fawn', n=32, m=30, sq=2.2, tex=face, group='head')
    for sd in (-1, 1):
        eye(b, h(sd * 2.32, .55, 1.75), h.d(sd * .90, .12, .42), 1.25, 'leaf-eye', look=h.d(0, 0, 1), shut=1 if lie > .5 or (idle and i == 3 and False) else 0)
        b.loft([h(sd * 1.7, 1.75, .5), h(sd * 2.62, 1.85, 1.6), h(sd * 2.35, 1.0, 3.1)], [.4, .52, .2], [.3, .36, .15], 'fawn', n=10, m=10, bias=.14, group='head')
        tw = (.9 * np.sin(w2 + sd) if idle else .8 * np.sin(2 * w2) if walk else -1.6 if at or pose == 'hurt' else 0) ; dr = 2.6 * lie; E = [h(sd * 1.7, 2.0, -1.5), h(sd * 4.2, 4.2 - dr * .4, -2.2 - abs(tw) * .3), h(sd * 6.4, 5.9 + tw * .3 - dr, -3.0 - abs(tw) * .6), h(sd * 8.6, 7.3 + tw * .5 - dr * 1.8, -3.6 - abs(tw))]
        b.loft(E, [.9, 1.95, 2.0, .15], [.7, .7, .55, .1], 'fawn', n=18, m=16, up=h.d(0, .45, .9), bias=.02, group=f'ear{sd}', tex=lambda q: (q['L'], np.where((np.abs(q['v'] - .5) < .17) & (q['u'] > .18) & (q['u'] < .88), CREAM, -1)))
        b.horn([h(sd * 1.05, 2.5, -.6), h(sd * 1.3, 4.0, -.9), h(sd * 1.7, 5.1, -.9)], [.62, .5, .3], 'burr', n=8, m=9)
        leaf(b, h(sd * 1.65, 4.9, -.9), h(sd * (2.6 + .4 * sd), 8.2, -1.0 + sd), 1.05, 'sprig', up=h.d(0, 0, 1), bias=.06)
    # what has stuck to it
    X = lambda z, a, r=1.: np.array([np.sin(a) * np.interp(z, zs, [1.6, 3.7, 3.5, 4.15, 3.7, 2.0]) * r, G(z) + np.cos(a) * np.interp(z, zs, [2.2, 4.4, 4.0, 4.9, 4.7, 3.0]) * r + .2, z + push]); O = lambda a: np.array([np.sin(a), np.cos(a), 0])
    for k, (z, a, r) in enumerate(((-7.6, .80, 1.65), (5.6, 1.05, 1.75), (-1.6, -.95, 1.6), (6.6, -.8, 1.4))): burr(b, X(z, a), r, O(a), k + 1)
    for z, a, ln, w, da, dz, bi in ((3.0, .1, 0, 2.3, 1.05, -3.2, .03), (1.0, -.1, 0, 2.2, -1.05, -3.6, .03), (-3.0, .0, 0, 2.3, 1.0, -3.4, .08), (-5.0, -.1, 0, 2.0, -.95, -3.6, .06)): leaf(b, X(z, a, .98), X(max(z + dz, -11), a + da, 1.16) + [0, .3, 0], w, 'sprig', up=O(a + da * .5), bias=bi)
    q = X(-9.6, 0); b.ball(q + [0, .5, 0], [1.0, .75, 1.2], 'bug'); b.ball(q + [0, .45, 1.15], [.55, .5, .5], 'nose')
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
            bone(b, [j[0] + [0, 1.6, 0], mix(j[0], j[1], .45), j[1]], [r[0][0] * .8, r[0][0], r[1][0]], [r[0][1] * .8, r[0][1], r[1][1]], 'fawn', group='trunk' if lie < .5 else g, m=18, bias=.02); bone(b, [j[1] + [0, .5, 0], mix(j[1], j[2], .5), j[2]], [r[1][0], r[1][0] * .82, r[2][0]], [r[1][1], r[1][1] * .8, r[2][1]], 'fawn', group=g)
            b.ball(j[2], [r[2][0] * 1.08, r[2][0] * 1.15, r[2][1] * 1.05], 'fawn', group=g, bias=.04); bone(b, [j[2], mix(j[2], j[3], .5), j[3]], [r[2][0], .82, r[3][0]], [r[2][1], .9, r[3][1]], 'fawn', group=g, bias=-.04, tex=lambda q: (q['L'], np.where(q['u'] > .82, CREAM, -1)))
            bone(b, [j[3], mix(j[3], j[4], .7)], [.95, .85], [1.05, .95], 'cream', group=g, n=6, bias=-.08)
            for k in (-1, 1): b.loft([mix(j[3], j[4], .55) + [k * .32, 0, 0], j[4] + [k * .5, -.1, .2], j[4] + [k * .5, -.65, 1.2]], [.7, .75, .35], [.8, .85, .3], 'hoofy', n=8, m=10, up=(0, 1, .3), group=g + 'h')
    return b
KITH = {7: dict(make=burrling, size=(60, 72, 56), own=True, face=((0, 32.5, 11.5), 2.35, 34))}
