"""Hailfellow: a thunderhead that has made up its mind to be sociable. Heaped cloud over a black belly, an anvil for a hat, a beard of ice, one leg of lightning."""
import numpy as np
from pen import *; from parts import *; import quill, cricket  # for the spark
Mat('heap', ['#1f2740', '#323c5a', '#4c5878', '#6d7b98', '#96a4b5', '#c0cace', '#e2e8df', '#fbfbee'], lo=.18, hi=.98)
Mat('scud', ['#121729', '#1c243d', '#2a3554', '#3e4b6c', '#5a6885', '#7f8da3', '#a9b5bf'], lo=.20, hi=1.06)
Mat('gloom', ['#0b0e1c', '#121729', '#1b223a', '#28324f', '#3b4766', '#566480'], lo=.24, hi=1.2)
Mat('icicle', ['#23476e', '#3d7ba4', '#6db3cc', '#a9dce3', '#dcf6f4', '#ffffff'], gloss=.4, lo=.15, hi=.95)
Mat('bolt', ['#b06a1e', '#f0ac34', '#ffe07a', '#fffbdc'], n=4, lo=.2, hi=.7, glow=True)
for n_, c_ in (('b-red', '#b5524a'), ('b-org', '#d98a4a'), ('b-yel', '#e8c967'), ('b-grn', '#7fae72'), ('b-blu', '#5f95b5'), ('b-vio', '#7d6ca6')): Mat(n_, [c_, c_, c_], n=2, lo=.5, hi=.5, glow=True)
BOW = [NAMES[n_] for n_ in ('b-red', 'b-org', 'b-yel', 'b-grn', 'b-blu', 'b-vio')]
def heap(b, c, r, mat, n, seed, group, flat=.85, bump=.42, bias=0., low=-.2):
    """A cloud: a ball with smaller balls budding from its upper side."""
    c = np.asarray(c, float); r = np.broadcast_to(np.asarray(r, float), 3); b.ball(c, r, mat, group=group, bias=bias); g = np.pi * (3 - np.sqrt(5)); rng = np.random.default_rng(seed)
    for k in range(n): y = low + (1 - low) * (k + .5) / n; q = np.sqrt(max(0, 1 - y * y)); a = k * g + seed; d = np.array([np.sin(a) * q, y, np.cos(a) * q]); s = bump * (.75 + .5 * rng.random()) * r.mean(); b.ball(c + d * r * .82, [s, s * flat, s], mat, group=group, bias=bias)
def zigzag(b, p, q, w, seed, mat='bolt', n=5, amp=.16, group='bolt'):
    p, q = np.asarray(p, float), np.asarray(q, float); L = np.linalg.norm(q - p); s = np.cross(unit(q - p), [0, 0, 1.]); s = unit(s) if np.linalg.norm(s) > .1 else np.array([1., 0, 0]); rng = np.random.default_rng(seed); pts = [p] + [mix(p, q, (k + (.18 if k % 2 else -.12)) / n) + s * (1 if k % 2 else -1) * amp * L * (.7 + .6 * rng.random()) * (1 - k / n * .4) for k in range(1, n)] + [q]
    for k, (x, y) in enumerate(zip(pts[:-1], pts[1:])): a, c = w * (1 - k / n * .8), w * (1 - (k + 1) / n * .85); b.loft([x, y], [a, c], [a * .8, c * .8], mat, n=5, m=8, bias=.25, group=group, up=(0, .01, 1))
def hailfellow(pose='idle', t=0.):
    b = Body(); w2 = 2 * np.pi * t; i = int(t * {'attack': 4, 'faint': 4, 'hurt': 2, 'sleep': 2}.get(pose, 1) + .01); f4 = int(t * 4 + .01); idle, walk = pose == 'idle', pose == 'walk'; br = np.sin(w2) * (idle or walk)
    if pose == 'sleep' or (pose == 'faint' and i > 1): return bank(b, pose == 'sleep', i, w2)
    lean = {'attack': [-.16, -.26, .34, .10][i % 4], 'hurt': [-.26, -.10][i % 2], 'faint': [.10, .22][i % 2]}.get(pose, .05 + .06 * walk); Z = {'attack': [-3, -5, 8, 3][i % 4], 'hurt': [-5, -2][i % 2]}.get(pose, 0); fly = {'attack': [1, 4, -1, 0][i % 4], 'faint': [-3, -9][i % 2]}.get(pose, 0) + 1.2 * br; angry = pose == 'attack'
    C = lambda x, y, z: np.array([x, y + fly, z], float)
    # belly: black, drawn down into a point, where the lightning stands
    b.loft([C(0, 12.5, -.5), C(.6, 16, -.5), C(0, 21, -.3), C(0, 27, 0), C(0, 33, 0)], [2.4, 5.8, 9.4, 12.6, 13.0], [2.2, 5.0, 8.2, 10.6, 10.6], 'gloom', n=30, m=32, up=(0, 0, 1), group='belly', tex=lambda q: q['L'] + .09 * np.sin(q['p'][:, 1] * 1.05 + 1.2 * np.arctan2(q['p'][:, 0], q['p'][:, 2]) * 2 - w2 * (idle or walk)))
    for a in np.linspace(0, 2 * np.pi, 9)[:-1]: o = np.array([np.sin(a), 0, np.cos(a)]); b.ball(C(*(o * [11.2, 0, 9.2] + [0, 27.5 + 1.2 * np.sin(a * 3), 0])), [4.6, 4.0, 4.4], 'scud', group='skirt')
    foot = np.array([.6 * np.sin(w2 * 2) + lean * 0, .2, 1.0 + Z * .2]); zigzag(b, C(0, 13.2, -.5), foot, 2.5, 3 + f4 % 2 if not walk else int(t * 6 + .01) % 3, n=5, amp=.20)
    # chest and shoulders: heaped white
    heap(b, C(0, 35.5, -.6), (14.5, 10.5, 11.0), 'heap', 15, 1, 'chest', low=-.35)
    for sd in (-1, 1): heap(b, C(sd * 14.2, 39.5 + .4 * br, -1.0), (7.0, 6.2, 6.6), 'heap', 9, 2 + sd, f'sh{sd}', low=-.1)
    # head, low between the shoulders
    h = turned(C(0, 43.0 + .5 * br, 6.4), .06, .10 * np.sin(w2) * idle)
    b.loft([h(0, -.6, -6), h(0, .4, -2), h(0, .2, 3.2), h(0, -1.0, 5.8)], [6.8, 8.8, 7.4, 4.0], [5.6, 7.0, 6.4, 3.8], 'heap', n=22, m=28, group='head', bias=-.06)
    for sd in (-1, 1): b.ball(h(sd * 3.3, .0, 5.7), [2.7, 2.0, 2.1], 'gloom', bias=-.2, group='eyes')
    shut = pose == 'faint' or (idle and f4 == 3 and False)
    for sd in (-1, 1):
        if not shut: b.ball(h(sd * 3.4, -.1, 7.4), [1.45, 1.15 - .3 * angry, .9], 'spark', bias=.30)
        for k, (x, y, r) in enumerate(((1.6, 2.5, 1.7), (3.7, 2.9, 2.0), (5.9, 3.1, 1.7))): b.ball(h(sd * x, y + .3 - (.9 - .35 * k) * (.4 + .9 * angry), 6.2 - k * .9), [r * 1.1, r * .72, r], 'heap', group='brow', bias=.04)
        for k, (x, y, r) in enumerate(((1.7, -3.4, 2.3), (4.3, -3.2, 2.3), (6.7, -2.0, 1.9))): b.ball(h(sd * x, y, 6.6 - k * 1.2), [r * 1.1, r * .9, r], 'heap', group='tache', bias=.06)
    b.ball(h(0, -1.7, 7.7), [1.7, 1.35, 1.5], 'scud', bias=.12)
    for x in (-5.8, 5.8, -3.0, 3.0, 0): l = {0: 16, 3: 12.5, 6: 8}[int(round(abs(x)))] + (x > 0); z = 6.0 - abs(x) * .42; b.horn([h(x, -3.6, z), h(x * 1.02, -4.4 - l * .45, z + .7), h(x * .92, -4.4 - l, z + .2)], 2.3 - abs(x) * .08, 'icicle', n=14, m=8, tip=.05, group=f'ice{x}', bias=.04, tex=lambda q: q['L'] + .16 * (np.abs(q['v'] - .62) < .10))
    # the anvil: flat on top, spread by the high wind, curling at the rim
    tip_ = .05 * np.sin(w2) * idle + {'hurt': .18}.get(pose, 0); A = h(0, 6.6, -1.6); M = spin(-.03, 0, -.05 + tip_); f = lambda x, y, z: A + M @ np.array([x, y, z], float)
    b.loft([f(0, -1.5, 0), f(0, 1.2, 0), f(0, 3.4, 0), f(0, 5.4, 0), f(0, 6.6, 0)], [8.2, 11.5, 17.5, 16.0, 6.5], [6.6, 9.0, 12.5, 11.5, 4.5], 'heap', n=22, m=34, up=(0, 0, 1), group='anvil', sq=2.3)
    for k in range(15): a = 2 * np.pi * k / 15; r = 2.8 + .8 * np.sin(k * 4.7); b.ball(f(np.sin(a) * 16.4, 3.5 + .5 * np.sin(k * 2.2), np.cos(a) * 11.6), [r * 1.15, r * .82, r], 'heap', group='anvil')
    heap(b, f(-3.5, 6.0, -1), (8.5, 4.2, 6.4), 'heap', 8, 9, 'anvil', low=.0)
    # arms: one raised to wave (that is its habit), one to rest on
    for sd in (1, -1):
        sh = C(sd * 16.5, 37.5, 1.0); wv = np.sin(w2) * idle
        if pose == 'attack': el, ha = [(C(sd * 24, 44, -4), C(sd * 20, 57, -6)), (C(sd * 24, 48, -4), C(sd * 15, 63, -4)), (C(sd * 22, 32, 10), C(sd * 12, 24, 18)), (C(sd * 23, 30, 6), C(sd * 17, 20, 10))][i % 4]
        elif pose == 'hurt': el, ha = C(sd * 25, 36, 4), C(sd * 24, 47, 7)
        elif pose == 'faint': el, ha = C(sd * 23, 29, 2), C(sd * 23, 19, 4)
        elif sd > 0 and idle: el, ha = C(24.5, 37.5, 9), C(23.5 + 3.4 * wv, 49 - .5 * abs(wv), 17)
        else: s_ = np.sin(w2 + (0 if sd > 0 else np.pi)) * walk; el, ha = C(sd * 23, 29.5, -4 + 3 * s_), C(sd * 21.5, 19.5 + abs(s_), -9 * idle + 8.5 * s_)
        g = f'arm{sd}'; b.loft([sh, mix(sh, el, .55) + [0, .8, 0], el], [5.2, 5.0, 4.0], None, 'scud', n=12, m=18, up=(0, 0, 1), group=g); b.ball(el, [4.4, 4.2, 4.3], 'scud', group=g); b.loft([el, mix(el, ha, .5), ha], [4.1, 4.4, 4.6], None, 'scud', n=12, m=18, up=(0, 0, 1), group=g, bias=.05)
        d = unit(ha - el); side = unit(np.cross(d, [0, 0, 1.])); heap(b, ha + d * 1.0, (5.2, 5.0, 4.6), 'heap', 6, 4, g + 'h', low=.1, bump=.36)
        for k, (x, l) in enumerate(((-3.1, 4.4), (.1, 5.6), (3.3, 4.2))): q = ha + d * 3.6 + side * x; b.loft([q, q + d * l * .6 + side * x * .10 + [0, 0, 1.0], q + d * l + side * x * .12 + [0, 0, 1.6]], [2.4, 2.3, 1.5], None, 'heap', n=9, m=11, up=(0, 0, 1), group=f'{g}f{k}', bias=.03)
    # what it throws
    rng = np.random.default_rng(8)
    for k in range(9):
        a = 2 * np.pi * k / 9 + rng.random() * .5; R = 20 + 5 * rng.random(); fall_ = (t * (1 if idle or walk or pose == 'attack' else 0) + rng.random()) % 1; r = .9 + .7 * rng.random()
        if angry and i > 1: p = np.array([np.sin(a) * 13, 6 + 16 * rng.random(), 18 + 13 * rng.random()])
        else: p = np.array([np.sin(a) * R, 26 * (1 - fall_) + 2, np.cos(a) * R * .7])
        b.ball(p, [r, r, r], 'icicle', bias=.10)
    if angry or pose == 'hurt' or (idle and f4 == 2):
        for k in range(3 if angry else 1): a = -.8 + k * .8 + f4; zigzag(b, C(np.sin(a) * 9, 31, 9.5), C(np.sin(a + .5) * 8, 20, 9.5), .75, 20 + k + i, 'spark', n=4, amp=.18, group='crackle')
    whole(b, spin(lean, 0, 0), (0, 0, 0), (0, 0, Z))
    for v in b.v: v[:, 1] = np.maximum(v[:, 1], .1)
    return b
def bank(b, bow, i, w2):
    """Lying down it is a bank of cloud on the grass, with hail drifted against it; asleep, there is a rainbow."""
    up = .4 * i * bow
    heap(b, (0, 6.5 + up, -2), (21, 7.5 + up, 12), 'heap', 20, 3, 'bank', bump=.40, low=-.1); heap(b, (-15, 5, 1), (9, 5.4, 8), 'scud', 9, 5, 'bankl', low=0); heap(b, (16, 4.8, 0), (8.5, 5.0, 8), 'scud', 9, 6, 'bankr', low=0)
    h = turned((2, 8.6 + up, 9.0), .30 if bow else .5, .1, .0); b.loft([h(0, 0, -5), h(0, .6, -1), h(0, .2, 3.2), h(0, -1.0, 5.4)], [6.8, 8.4, 7.2, 4.0], [5.4, 6.6, 6.0, 3.6], 'heap', n=20, m=26, group='bank')
    for sd in (-1, 1):
        b.loft([h(sd * 1.7, -.1, 5.9), h(sd * 3.1, -.6, 5.9), h(sd * 4.6, -.1, 4.9)], [.3, .55, .3], None, 'gloom', n=9, m=8, bias=-.3)
        for k, (x, y, r) in enumerate(((1.7, 1.9, 1.5), (3.8, 2.3, 1.7), (5.8, 2.2, 1.4))): b.ball(h(sd * x, y, 5.6 - k * .8), [r * 1.1, r * .8, r], 'scud', group='brow', bias=.1)
        for k, (x, y, r) in enumerate(((1.7, -3.0, 2.1), (4.2, -2.8, 2.1), (6.4, -1.8, 1.7))): b.ball(h(sd * x, y, 5.8 - k * 1.0), [r * 1.1, r * .85, r], 'heap', group='tache', bias=.06)
    b.ball(h(0, -1.5, 6.7), [1.6, 1.25, 1.4], 'scud', bias=.12)
    for x in (-5, -2.6, 0, 2.6, 5): p = h(x, -3.6, 5.0 - abs(x) * .3); b.horn([p, p + [0, -2.2, 2.2], [p[0], .5, p[2] + 6.4 - abs(x) * .7]], 1.7, 'icicle', n=12, m=8, tip=.06, group=f'ice{x}')
    # the anvil pushed back, as a hat is
    A = np.array([-1.5, 17.5 + up * 1.6, -6.5]); M = spin(-.38, 0, .10); f = lambda x, y, z: A + M @ np.array([x, y, z], float); b.loft([f(0, -3, 0), f(0, 0, 0), f(0, 2.4, 0), f(0, 4.2, 0), f(0, 5.4, 0), f(0, 5.6, 0)], [9, 11, 16.0, 14.5, 6, .1], [7, 8.5, 11.0, 10, 4, .1], 'heap', n=20, m=32, up=(0, 0, 1), group='anvil', sq=2.3)
    for k in range(13): a = 2 * np.pi * k / 13; r = 2.6 + .7 * np.sin(k * 4.7); b.ball(f(np.sin(a) * 15, 2.4, np.cos(a) * 10.2), [r * 1.15, r * .8, r], 'heap', group='anvil')
    rng = np.random.default_rng(2)
    for k in range(26): a = rng.random() * 6.28; R = 1.02 + .22 * rng.random(); r = .9 + .8 * rng.random(); b.ball([np.sin(a) * 25 * R, r * .7, np.cos(a) * 14.5 * R - 1], [r, r, r], 'icicle', bias=.05)
    if bow:  # it faces the way the light goes, a little to the side, so that every view has some of it
        a = np.linspace(0, np.pi, 61); q = np.linspace(0, 1, 13)[:, None]; R = 33 - 8.5 * q; x = -np.cos(a) * R; y = np.sin(a) * R * 1.0; th = -.6; P = np.stack([x * np.cos(th), y + 1.0, -11 - x * np.sin(th)], 2); b.grid(P, 'b-red', group='bow', tex=lambda q_: (q_['L'] * 0 + .6, np.array(BOW)[np.minimum((q_['u'] * 6).astype(int), 5)]))
    for v in b.v: v[:, 1] = np.maximum(v[:, 1], .1)
    return b
KITH = {51: dict(make=hailfellow, size=(124, 116, 92), own=True, grow=1.0, face=((0, 42, 8), 1.15, 30))}
