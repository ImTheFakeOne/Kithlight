"""Statling: a young porcupine that carries a small storm in its quills."""
import numpy as np
from pen import *; from parts import *
Mat('slatefur', ['#10121f', '#1c2036', '#2b324f', '#3e4a6b', '#576888', '#7b8fa8', '#a9bcc6', '#d5e2de'], lo=.22, hi=1.14)
Mat('paleface', ['#2a2d3f', '#5b6377', '#8e9aa8', '#bcc7c8', '#dfe6dc', '#f8f8ea'], lo=.24, hi=1.02)
Mat('quill', ['#0e101c', '#1a1e33', '#29304c', '#3d4866', '#5a6886', '#8494a8'], lo=.24, hi=1.12)
Mat('quilltip', ['#2e2a34', '#6f6458', '#b09a68', '#e2ca86', '#f8ebb4', '#fffbe2'], lo=.22, hi=.95)
Mat('snout', ['#0d0b11', '#1b171f', '#312a34', '#51474f', '#8a7e82'], gloss=.5, hi=1.0)
Mat('pads', ['#17161f', '#2e2c38', '#4c4a56', '#706d74', '#9b9690'], hi=1.0)
Mat('spark', ['#3f6fb0', '#7cc4ee', '#d4f6ff', '#ffffff'], n=3, lo=.3, hi=.6, glow=True)
TIP, PALEF = NAMES['quilltip'], NAMES['paleface']
def arc(b, p, q, seed, w=.34):
    """A thin spark that jumps from one point to another."""
    rng = np.random.default_rng(seed); p, q = np.asarray(p, float), np.asarray(q, float); n = 5; pts = [p] + [mix(p, q, k / n) + rng.normal(size=3) * [1, 1, .4] * .13 * np.linalg.norm(q - p) + [0, 1.4 * np.sin(np.pi * k / n), 0] for k in range(1, n)] + [q]
    for a, c in zip(pts[:-1], pts[1:]): b.loft([a, c], [w, w], None, 'spark', n=4, m=6, bias=.5, group='spark', up=(0, .01, 1))
def statling(pose='idle', t=0.):
    b = Body(); w2 = 2 * np.pi * t; i = int(t * {'attack': 4, 'faint': 4, 'hurt': 2, 'sleep': 2}.get(pose, 1) + .01); idle, walk = pose == 'idle', pose == 'walk'; f4 = int(t * 4 + .01) if idle else 0; br = np.sin(w2) * idle
    down = {'sleep': 1., 'faint': [.3, .8, 1, 1][i % 4]}.get(pose, 0.); dead = pose == 'faint'; bris = {'attack': [.55, 1., .85, .4][i % 4], 'hurt': [1., .6][i % 2], 'sleep': -.02, 'faint': [.5, .2, .0, -.05][i % 4]}.get(pose, .10 + .10 * br); Z = {'attack': [-2, -3, 6.5, 2][i % 4], 'hurt': [-3, -1.4][i % 2]}.get(pose, 0); Y = -4.6 * down + br * .2 + (-.45 * np.cos(2 * w2) if walk else 0); duck = {'attack': [0, 1.5, 2.6, .5][i % 4], 'hurt': 1.2}.get(pose, 0); sway = .5 * np.sin(w2) * walk; roll = [0, .15, .45, .5][i % 4] if dead else 0
    B = lambda x, y, z: np.array([x * np.cos(roll) - (y - 4) * np.sin(roll) + sway * (z < 4), (y - 4) * np.cos(roll) + x * np.sin(roll) + 4 + Y, z + Z])
    # body: arched and heavy behind, low in front
    b.loft([B(0, 8.0, -12.0), B(0, 9.6, -8.6), B(0, 10.8, -3.0), B(0, 9.8, 3.0), B(0, 8.6, 7.6)], [2.4, 5.8, 7.0 + br * .12, 6.0, 4.4], [2.4, 5.2, 6.4, 5.4, 4.2], 'slatefur', n=32, m=32, group='trunk', tex=lambda q: q['L'] - .05 * np.sin(q['v'] * 70 + 4 * np.sin(q['u'] * 9)) * (np.abs(q['v'] - .5) > .3))
    nod = .10 + .05 * br + {'attack': [-.05, .2, .45, .1][i % 4], 'hurt': .3}.get(pose, 0) + .10 * down; h = turned(B(0, 9.6 - duck + .2 * np.sin(2 * w2 + 1) * walk + (1.0 if down else 0), 11.0 - 1.5 * down), nod, .20 * np.sin(w2) * idle + (.5 if pose == 'sleep' else 0), roll * .6)
    def face(q): a = np.abs(q['v'] - .5); return q['L'], np.where((a > .155 - .04 * np.sin(q['u'] * 5)) & (q['u'] > .26) & (a < .46), PALEF, -1)
    b.loft([h(0, -.2, -4.6), h(0, .5, -2.4), h(0, .5, .6), h(0, -.5, 3.6), h(0, -1.2, 5.8), h(0, -1.3, 6.9)], [3.8, 4.6, 4.3, 3.0, 2.3, 1.5], [3.8, 4.5, 4.2, 3.0, 2.3, 1.5], 'slatefur', n=32, m=32, sq=2.2, group='trunk', tex=face)
    b.ball(h(0, -.55, 6.9), [1.7, 1.25, 1.05], 'snout'); b.loft([h(-1.3, -2.7, 5.9), h(0, -3.0, 6.4), h(1.3, -2.7, 5.9)], [.15, .32, .15], [.15, .2, .15], 'eye', n=8, m=8, bias=-.2)
    for sd in (-1, 1):
        eye(b, h(sd * 3.35, .75, 2.15), h.d(sd * .82, .15, .55), 1.25, 'ice-eye', look=h.d(0, 0, 1), shut=1 if down > .5 else 0); b.loft([h(sd * 2.2, 2.5, .9), h(sd * 3.3, 2.35, 2.2), h(sd * 2.6, 1.6, 3.8)], [.4, .5, .15], [.3, .35, .1], 'slatefur', n=9, m=9, bias=.10, group='trunk')
        b.loft([h(sd * 3.0, 2.6, -1.4), h(sd * 4.3, 4.0, -1.6), h(sd * 4.8, 4.8, -1.8)], [1.4, 1.55, .5], [.7, .7, .3], 'slatefur', n=10, m=14, up=h.d(0, .2, 1), bias=.06, tex=lambda q: (q['L'], np.where((np.abs(q['v'] - .5) < .2) & (q['u'] > .2) & (q['u'] < .85), PALEF, -1)))
    # quills in three overlapping skirts and a crest between the ears
    rng = np.random.default_rng(3); ends = []
    def banded(lim): return lambda q: (q['L'] + .06 + .10 * smooth(q['u'], .3, .8), np.where(q['u'] > lim, TIP, -1))
    def quill(root, d, ln, w, group, bias=0, lim=.62): e = root + d * ln; m = root + d * ln * .5 + np.array([0, .10 * ln, 0]); b.loft([root, m, e], [w * .8, w, .10], None, 'quill', n=15, m=9, up=(0, .3, 1), tex=banded(lim), group=group, bias=bias); return e
    for row, (z, n, spread, ln, rise, w) in enumerate(((-9.5, 5, 1.20, 10.5, .10, 1.2), (-6.0, 6, 1.35, 13.0, .30, 1.3), (-2.0, 6, 1.30, 13.5, .52, 1.3), (2.2, 5, 1.15, 12.0, .70, 1.25), (6.0, 4, .85, 8.0, .80, 1.1))):
        for j in range(n):
            a = (j / (n - 1) * 2 - 1) * spread * (1 + .03 * (row % 2)); jit = (rng.random() - .5) * .10; rx, ry = np.interp(z, [-12, -8.6, -3, 3, 7.6], [2.4, 5.8, 7.0, 6.0, 4.4]) * .88, np.interp(z, [-12, -8.6, -3, 3, 7.6], [2.4, 5.2, 6.4, 5.4, 4.2]) * .88; cy = np.interp(z, [-12, -8.6, -3, 3, 7.6], [8, 9.6, 10.8, 9.8, 8.6]); r = np.array([np.sin(a + jit) * rx, cy + np.cos(a + jit) * ry, z])
            up = rise * .55 + bris * .75; d = unit(np.array([np.sin(a) * (.50 + .45 * max(bris, 0)), np.cos(a) * up + .06, -1.0 + .45 * max(bris, 0)])); shake = .035 * np.sin(w2 * (2 if walk else 1) + j * 1.7 + row) * (idle or walk); d = unit(d + [shake, shake, 0]); rr = B(*r); e0 = B(*(r + d * ln * (1 - .10 * abs(a)))); D = unit(e0 - rr); e = quill(rr, D, ln * (1 - .12 * abs(a)), w, f'q{row}{j % 2}', bias=.05 * (j % 2) - .02, lim=(.60, .66, 2, .80, 2)[row] if j % 2 == row % 2 or row < 2 else 2)
            if abs(a) < .9 and 0 < row < 4: ends.append(e)
    for x, ln in ((-1.6, 4.6), (0, 6.0), (1.6, 4.6)): d = unit(h.d(x * .22, .55 + .5 * bris, -1)); quill(h(x, 4.2, -.4 - abs(x) * .3), d, ln, .72, 'crest', bias=.05)
    # stub of a tail with a few short hollow quills
    for k in (-1, 0, 1): quill(B(k * .8, 8.0, -11.2), unit(np.array([k * .28 + .1 * np.sin(w2) * idle, -.18 + .3 * bris, -1])), 6.2, .85, 'tail')
    # short bowed legs with digging claws
    for sd in (-1, 1):
        for front in (True, False):
            ph = (t + {(True, 1): 0, (False, -1): .25, (True, -1): .5, (False, 1): .75}[(front, sd)]) % 1; st = lf = 0
            if walk: st = np.interp(ph, [0, .6, 1], [1, -1, 1]) * 2.8; lf = np.sin((ph - .6) / .4 * np.pi) * 1.9 if ph > .6 else 0
            z = 5.6 if front else -6.2; x = sd * (4.2 if front else 5.0); st += {(True, 1): .8, (True, -1): -.6}.get((front, sd), 0) * idle; k = down
            hip = B(sd * (3.4 if front else 4.2), 7.6, z); foot = mix([x, 1.3 + lf, z + 1.0 + st + Z * .6], B(sd * (4.6 if front else 5.6), 3.6 if roll < .3 else 3.0, z + 2.6), k); knee = mix(hip, foot, .52) + [sd * .8, 0, -.8 if front else 1.0]
            b.loft([hip, knee, foot + [0, .4, -.5]], [2.5, 2.1, 1.55] if front else [3.2, 2.7, 1.75], None, 'slatefur', n=14, m=16, up=(0, 0, 1), group=f'leg{sd}{front}', bias=-.03); b.loft([foot + [0, .1, -1.5], foot + [0, .15, .4], foot + [0, -.4, 1.9]], [1.5, 1.85, 1.2], [1.1, 1.25, .7], 'pads', n=12, m=14, group=f'leg{sd}{front}', bias=.02)
            for c in (-1, 0, 1): b.horn([foot + [c * .95, -.3, 1.6], foot + [c * 1.1, -.35, 2.7], foot + [c * 1.15, -1.0, 3.6]], .42, 'quilltip', n=7, m=7, tip=.15, bias=-.12)
    # the charge: a spark or two jumping from tip to tip
    n = {'idle': (1, 0, 1, 0)[f4], 'walk': 1 if i == 0 and int(t * 6 + .01) % 3 == 0 else 0, 'attack': [1, 3, 4, 1][i % 4], 'hurt': [2, 1][i % 2]}.get(pose, 0); rng = np.random.default_rng(int(t * 24) + 5)
    if ends and n:
        for k in range(n): j = int(rng.integers(0, len(ends) - 3)); arc(b, ends[j], ends[j + 2 + int(rng.integers(0, 2)) if j + 3 < len(ends) else j + 1], 11 + k + int(t * 12))
    for v in b.v: v[:, 1] = np.maximum(v[:, 1], .1)
    return b
KITH = {29: dict(make=statling, size=(70, 60, 44), own=True, face=((0, 10, 9.5), 2.0, 36))}
