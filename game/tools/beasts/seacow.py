"""Wellsprig and Lilypaddle: a sea cow's calf under its lily pad, and the great cow with a pond on her back, a chain of marigolds and a parish of frogs."""
import numpy as np
from pen import *; from parts import *; import snail, cairn  # for the water, the moss and the stone
Mat('calf', ['#101a2c', '#1b2c44', '#2a4460', '#3e617c', '#5a8194', '#82a5aa', '#b1c8bd', '#e0ead4'], gloss=.20, lo=.22, hi=1.18, tight=.968)
Mat('cow', ['#0c1522', '#162537', '#21384d', '#304f64', '#46697a', '#668a91', '#94afa9', '#cbd6c1'], gloss=.18, lo=.22, hi=1.2, tight=.968)
Mat('belly', ['#232a38', '#4a5560', '#7c8782', '#adb09c', '#d8d2b2', '#f4ecce'], hi=1.1)
Mat('lily', ['#0e211e', '#1a3d2c', '#2a5e36', '#44813e', '#6ea34a', '#a5c45f', '#d6dd8c'], lo=.2, hi=1.08)
Mat('padrim', ['#3a1720', '#6d2b30', '#a34a3a', '#cf7c50'], n=5, hi=1.0)
Mat('lotus', ['#4a1836', '#7e2c52', '#b34a72', '#d97c96', '#f0b2b8', '#fde4da'], lo=.18, hi=1.0)
Mat('coin', ['#3a200f', '#7a4818', '#bd7f26', '#e8b444', '#ffdf82', '#fff6cc'], gloss=.4, lo=.2, hi=.95)
Mat('coinrim', ['#2c170b', '#56300f', '#8a5818', '#bb8228', '#dba844'], n=6, lo=.2, hi=1.0)
Mat('frog', ['#231608', '#5a3a10', '#93681a', '#c99a2c', '#ecc956', '#fbeea0'], gloss=.2, hi=1.0)
Mat('tusk', ['#2a2024', '#6d5a50', '#ab9678', '#dccba2', '#f8efd2'], n=6, hi=1.0)
RIMM, BELLY = NAMES['padrim'], NAMES['belly']
def lilypad(b, c, r, M=np.eye(3), notch=0., cup=.18, seed=0):
    """A leaf on the water, with its notch and a red rim."""
    a = notch + np.linspace(.20, 2 * np.pi - .20, 45); s = np.linspace(0, 1, 14)[:, None]; w = 1 + .03 * np.sin(5 * a + seed); P = np.stack([np.sin(a) * s * r * w, np.broadcast_to(cup * r * s**3, (14, 45)), np.cos(a) * s * r * w], 2) @ M.T + c
    b.grid(P, 'lily', group=f'pad{seed}', tex=lambda q: (q['L'] + .10 * smooth(-np.abs(np.modf(q['v'] * 9)[0] - .5), -.10, -.03) * (q['u'] > .12), np.where(q['u'] > .90, RIMM, -1)))
def lily(b, c, r, M=np.eye(3), open_=1., seed=0):
    """Three rings of petals round a gold heart; open_ 0 is a bud."""
    c = np.asarray(c, float)
    for ring, (n, l, up) in enumerate(((8, 1.0, .25), (7, .84, .62), (5, .60, 1.0))):
        for k in range(n):
            a = 2 * np.pi * (k + ring * .5) / n; o = np.array([np.sin(a), 0, np.cos(a)]); e = (up * open_ + 1.35 * (1 - open_)); d = unit(o * np.cos(e) + [0, np.sin(e), 0]); m = c + (d * .55 * l + o * .12 * open_) * r @ np.eye(3); t = c + (d * l + np.array([0, .10, 0])) * r
            M_ = lambda p: c + M @ (p - c); b.loft([M_(c + o * r * .08), M_(m), M_(t)], [r * .10, r * .25, .1], [r * .06, r * .09, .06], 'lotus', n=11, m=9, up=M @ (np.array([0, 1, 0]) - o * .6), group=f'lily{ring}{seed}', bias=.05 * ring)
    if open_ > .5: b.ball(c + M @ np.array([0, r * .28, 0]), [r * .22, r * .16, r * .22], 'coin', bias=.1)
def frog(b, c, a, s=1., arm=False, puff=0., M=np.eye(3)):
    """A frog no bigger than a thumb, looking along a."""
    Q = spin(0, a, 0); f = lambda *v: np.asarray(c, float) + M @ (Q @ (np.array(v, float) * s)); g = f'frog{c[0]:.1f}{c[2]:.1f}'
    b.loft([f(0, .7, -1.5), f(0, 1.3, -.3), f(0, 1.75, 1.1), f(0, 1.6, 2.0)], np.array([.7, 1.3, 1.15, .6]) * s, np.array([.6, 1.05, .8, .45]) * s, 'frog', n=14, m=14, group=g); b.ball(f(0, 1.1, 1.3), np.array([.8, .55 + .3 * puff, .7]) * s, 'belly', group=g)
    for sd in (-1, 1):
        b.ball(f(sd * .75, 2.45, 1.25), .50 * s, 'frog', group=g, bias=.06); b.ball(f(sd * .95, 2.5, 1.55), .32 * s, 'eye', bias=-.5); b.loft([f(sd * 1.0, .8, -.8), f(sd * 1.9, 1.1, .1), f(sd * 1.5, .15, -.6)], np.array([.7, .6, .35]) * s, None, 'frog', n=9, m=9, group=g + 'l')
        hand = f(sd * 1.6, 3.5, 1.4) if arm and sd > 0 else f(sd * 1.05, .1, 1.7); b.loft([f(sd * .9, 1.3, .9), hand], np.array([.4, .3]) * s, None, 'frog', n=6, m=8, group=g + 'l', up=(0, .1, 1))
K = {49: dict(L=12.5, W=6.3, H=5.9, head=5.3, fly=8.5, mat='calf', eye=1.3), 50: dict(L=25, W=14.5, H=13., head=9.4, fly=15., mat='cow', eye=1.35)}
def well(b, w2, i):
    """Wellsprig asleep: down in its own well, only the pad, the flower and the coin to be seen."""
    R = 11.5
    for row in range(2):
        for k in range(11): a = 2 * np.pi * (k + row * .5) / 11; o = np.array([np.sin(a), 0, np.cos(a)]); pebble(b, o * R + [0, 2.6 + row * 4.3, 0], (3.7, 2.7, 2.7), ('granite', 'dusk')[(k + row) % 3 == 0], seed=70 + k + row * 13, flat=.30, rot=spin(0, a, 0))
    for k in (1, 4, 5, 8): a = 2 * np.pi * k / 11; o = np.array([np.sin(a), 0, np.cos(a)]); b.loft([o * 12.4 + [0, 9.4, 0], o * 14.6 + [0, 7.4, 0], o * 14.2 + [0, 3.4 - k % 3, 0]], [1.4, 1.7, .3], [.7, .6, .2], 'mossy', n=10, m=10, up=o + [.01, .4, .01], group=f'm{k}')
    a = np.linspace(0, 2 * np.pi, 49); r = np.linspace(0, 1, 16)[:, None]; P = np.stack([np.sin(a) * r * 10, np.full((16, 49), 7.4), np.cos(a) * r * 10], 2); b.grid(P, 'puddle', wrap=True, tex=lambda q: .34 + .24 * smooth(-np.abs(np.modf(q['u'] * 2.6 - .5 * i)[0] - .5), -.14, -.05) + .2 * (q['u'] > .93))
    b.ball([3.4, 7.2, 6.6], [2.1, 1.3, 1.5], 'calf'); 
    for sd in (-1, 1): b.ball([3.4 + sd * .8, 8.2, 7.4], [.36, .3, .42], 'eye', bias=-.4)
    M = spin(.05, .3, -.04 + .03 * i); lilypad(b, np.array([-.8, 8.3 + .25 * i, -1.0]), 7.4, M, notch=.9, cup=.10); lily(b, [-1.0, 8.9 + .25 * i, -1.2], 5.0, open_=1., seed=1); b.ball([-1.0, 11.0 + .25 * i, -1.2], [1.9, 1.9, .45], 'coin', bias=.12, tex=lambda q: q['L'] - .16 * (np.hypot(q['p'][:, 0] + 1.0, q['p'][:, 1] - 11.0 - .25 * i) < 1.0))
    return b
def seacow(no, pose='idle', t=0.):
    b = Body(); k = K[no]; big = no == 50; L, W, H, hd, mt = k['L'], k['W'], k['H'], k['head'], k['mat']; g = W / 6.3; w2 = 2 * np.pi * t; i = int(t * {'attack': 4, 'faint': 4, 'hurt': 2, 'sleep': 2}.get(pose, 1) + .01); idle, walk = pose == 'idle', pose == 'walk'; asleep = pose in ('sleep', 'faint')
    if pose == 'sleep' and not big: return well(b, w2, i)
    down = {'sleep': 1., 'faint': [.35, .8, 1., 1.][i % 4]}.get(pose, 0.); st = np.sin(w2) * ({'walk': 1.}.get(pose, .35 if idle else 0)); bob = np.sin(w2 + (.8 if walk else 0)) * (idle or walk) * .9; fly = k['fly'] * (1 - down) + (H * .82 + .15 * i) * down + bob; pitch = {'attack': [.16, .30, -.30, -.08][i % 4], 'hurt': [.24, .09][i % 2]}.get(pose, -.05 * np.sin(w2) * walk) * (1 if not big else .8); Z = {'attack': [-3, -5, 9, 4][i % 4], 'hurt': [-4, -2][i % 2]}.get(pose, 0) * (1 if not big else 1.3)
    tl = lambda z: st * 2.6 * g * np.clip((-z - L * .5) / L, 0, 2)**1.4 + (-H * .45 * down * np.clip((-z - L * .6) / L, 0, 1)); zs = np.array([-1.42, -1.08, -.66, -.10, .42, .86]) * L
    def hide(q):
        a = np.abs(q['v'] - .5); L_ = q['L'] - .10 * smooth(np.sin(q['u'] * 66), .55, .95) * smooth(q['u'], .80, .86) - .07 * smooth(np.sin(q['u'] * 60), .6, .95) * (q['u'] < .26); m = np.where(a > .385 + .02 * np.sin(q['u'] * 14), BELLY, -1)
        if big:
            for u0, v0, u1, v1 in ((.44, .30, .56, .245), (.47, .335, .58, .29), (.50, .72, .60, .76)): d = near(q['u'] * 50, q['v'] * 80, [(u0 * 50, v0 * 80), (u1 * 50, v1 * 80)], .30, .1); L_ = L_ + .26 * smooth(d, -.5, 0)
        return L_, m
    b.loft([[0, fly + tl(z), z] for z in zs], np.array([.24, .42, .80, 1.0, .93, .66]) * W, np.array([.20, .36, .76, 1.0, .95, .74]) * H, mt, n=40, m=38, sq=2.15, tex=hide, group='body')
    y = lambda z: fly + tl(z); T = [[0, y(z * L), z * L] for z in (-1.26, -1.50, -1.76, -2.02, -2.18)]; T[3][1] += st * 1.4 * g; T[4][1] += st * 2.4 * g; b.loft(T, np.array([.24, .62, .84, .66, .12]) * W, np.array([.16, .10, .08, .06, .03]) * W, mt, n=26, m=22, group='tail', bias=.03, tex=lambda q: q['L'] - .07 * smooth(np.sin(q['v'] * 60), .5, .95) * (q['u'] > .4))
    # head: small eyes far apart, a heavy bristled muzzle
    nod = .06 * np.sin(w2 - .6) * (idle or walk) + .10 + .16 * down; h = turned([0, fly + H * (.16 if not big else .10) - H * .20 * down, L * .92], nod, .16 * np.sin(w2) * idle, size=hd / 5)
    b.loft([h(0, -.2, -4.2), h(0, .6, -1.0), h(0, .4, 2.0), h(0, -.9, 4.8), h(0, -1.8, 6.6), h(0, -2.0, 7.4)], np.array([4.6, 4.7, 4.3, 3.5, 2.9, 1.7]) * hd / 5, np.array([4.4, 4.5, 4.1, 3.2, 2.5, 1.5]) * hd / 5, mt, n=32, m=32, sq=2.25, group='head', tex=lambda q: (q['L'] - .10 * smooth(np.sin(q['u'] * 60), .5, .95) * (q['u'] < .22), np.where(np.abs(q['v'] - .5) > .40, BELLY, -1)))
    for sd in (-1, 1):
        b.ball(h(sd * 1.9, -2.5, 6.0), np.array([2.15, 1.9, 1.75]) * hd / 5, 'belly', group='muzzle', tex=lambda q: q['L'] - .30 * (cells(q['p'][:, 0] / (hd * .17), q['p'][:, 1] / (hd * .17), 3)[1] > .82)); b.ball(h(sd * .95, -.05, 6.75), np.array([.52, .40, .5]) * hd / 5, 'eye', bias=-.4)
        eye(b, h(sd * 3.75, .75, 2.7), h.d(sd * .84, .16, .46), k['eye'] * (1 if not big else 1.05), 'leaf-eye', look=h.d(0, 0, 1), shut=1 if asleep else 0); b.loft([h(sd * 2.7, 2.5, 1.2), h(sd * 3.95, 2.1, 2.6), h(sd * 3.2, 1.0, 4.4)], np.array([.6, .95, .3]) * hd / 5, np.array([.45, .6, .2]) * hd / 5, mt, n=12, m=12, group='head', bias=.12 if big else .08)
        if big: b.horn([h(sd * 1.5, -3.4, 5.4), h(sd * 2.0, -5.2, 6.0), h(sd * 2.3, -6.6, 7.4)], 1.4, 'tusk', n=12, m=10, tip=.12)
        # flippers with nails
        fl = {'attack': [.3, 1.0, -.8, -.2][i % 4], 'hurt': .7}.get(pose, .55 * np.sin(w2 + 1.2) * (1 if walk else .4)) * (1 - down); r0 = np.array([sd * W * .72, fly - H * .38, L * .50]); r1 = r0 + np.array([sd * W * .52, -H * (.34 - .30 * fl) * (1 - down * .4), -L * .10]); r2 = r0 + np.array([sd * W * (.98 + .1 * fl), -H * (.78 - .85 * fl) * (1 - down * .35), -L * (.34 + .10 * fl)])
        b.loft([r0, r1, mix(r1, r2, .6), r2], np.array([2.3, 2.7, 2.5, 1.0]) * g * .95, np.array([1.6, 1.0, .75, .4]) * g, mt, n=22, m=18, up=(sd * .3, 1, .1), group=f'flip{sd}', bias=.03)
        for j in (-1, 0, 1): d = unit(r2 - r1); q = r2 + np.array([0, 0, 1.]) * j * .85 * g - d * abs(j) * .4 * g; b.ball(q + d * .1 * g, np.array([.42, .36, .42]) * g, 'tusk', bias=-.05)
    if not big: hat(b, h, w2, idle or walk, down, i, fly, L, W, H)
    else: pond(b, fly, L, W, H, w2, idle, walk, pose, i, h, hd)
    if pose != 'sleep': whole(b, spin(-pitch, 0, [.05, .2, .42, .5][i % 4] * (1 if not big else .7) if pose == 'faint' else 0), (0, fly, 0), (0, {'attack': [2, 5, 2, 0][i % 4]}.get(pose, 0) * g, Z), ground=pose == 'faint' and i > 0)
    for v in b.v: v[:, 1] = np.maximum(v[:, 1], .1)
    return b
def hat(b, h, w2, live, down, i, fly, L, W, H):
    """The pad, the bud, and the coin on a string of duckweed."""
    M = spin(-.10, .0, .10 + .05 * np.sin(w2) * live); c = h(.2, 5.0, -1.2); lilypad(b, c, 6.6, M, notch=3.6, cup=.16); s = c + [0, .4, 0]; e = s + np.array([.5 + .5 * np.sin(w2) * live, 5.6 - 2.5 * down, -.6]); b.loft([s, mix(s, e, .5) + [-.6, 0, 0], e], [.62, .5, .55], None, 'lily', n=10, m=9, bias=.08); lily(b, e - [0, .4, 0], 3.9, open_=.22, seed=1)
    ring = [h(np.sin(a) * 4.75, 2.9 + .5 * np.cos(a), .4 + np.cos(a) * 3.9) for a in np.linspace(-2.6, 2.6, 15)]; b.loft(ring, [.5] * 15, None, 'weed', n=34, m=9)
    p = h(0, 3.7, 4.7); o = h.d(0, .74, .68); disc = lambda r, d0, d1, **k: b.loft([p + o * d0, p + o * (d1 - .15), p + o * d1, p + o * (d1 + .04)], [r, r, r * .86, .02], None, 'coin', n=14, m=24, up=(0, 1, .01), **k); disc(2.6, -.4, .55, group='coin', bias=-.14); ox, oy = h.d(1, 0, 0), h.d(0, .68, -.74); rim = lambda q: np.hypot((q['p'] - p) @ ox, (q['p'] - p) @ oy); mark = lambda q: (q['L'], np.where(rim(q) > 1.75, NAMES['coinrim'], -1))
    b.parts[-1]['tex'] = mark
def pond(b, fly, L, W, H, w2, idle, walk, pose, i, h, hd):
    live = idle or walk; yw = fly + H * .97; cz = -L * .12; RX, RZ = W * .74, L * .56; a = np.linspace(0, 2 * np.pi, 61); r = np.linspace(0, 1, 20)[:, None]; P = np.stack([np.sin(a) * r * RX, np.full((20, 61), yw), np.cos(a) * r * RZ + cz], 2)
    b.grid(P, 'puddle', wrap=True, tex=lambda q: .30 + .22 * smooth(-np.abs(np.modf(q['u'] * 2.8 - w2 / 6.283 * live)[0] - .5), -.13, -.05) + .16 * smooth(-q['p'][:, 0], 0, 8))
    for k in range(17): a_ = 2 * np.pi * k / 17; o = np.array([np.sin(a_) * RX * 1.02, 0, np.cos(a_) * RZ * 1.02]); s = 2.5 + .7 * np.sin(k * 5.3); b.ball([o[0], yw - .9 + .3 * np.sin(k * 3), cz + o[2]], [s, s * .85, s], 'mossy', group=f'bank{k % 2}', bias=.04 * (k % 3) - .04)
    for sd in (-1, 1):
        for k in range(7):
            z = cz + RZ * (.86 - k * .29); x = sd * RX * np.sqrt(max(.12, 1 - ((z - cz) / RZ)**2)) * 1.04; ln = H * (.34, 1.02, .52, .80, .30, 1.10, .46)[k] * (1 if sd > 0 else .85 + .2 * (k % 2)); sw = .8 * np.sin(w2 + k * .8) * live; xs = sd * W * 1.05; o = (sd, .12, 0); b.loft([[x, yw - .6, z], [mix([x], [xs], .75)[0], yw - ln * .28, z - .2], [xs + sd * .3, yw - ln * .66, z - .5 + sw * .4], [xs + sw * .3, yw - ln * 1.05, z - .8 + sw]], [1.2, 1.7, 1.5, .2], [.5, .5, .4, .1], ('weed', 'mossy')[k % 2], n=18, m=10, up=o, group=f'weed{k % 2}{sd}', bias=.03 * (k % 2))
    lilypad(b, np.array([-RX * .42, yw + .35, cz + RZ * .42]), 5.6, notch=1.0, cup=.10, seed=3); lilypad(b, np.array([RX * .40, yw + .3, cz - RZ * .50]), 5.2, notch=4.0, cup=.10, seed=4); lilypad(b, np.array([RX * .52, yw + .35, cz + RZ * .30]), 4.0, notch=2.6, cup=.10, seed=5); F = np.array([-.6, yw + .3, cz - RZ * .12]); lily(b, F, 8.2, open_=1., seed=6)
    # frogs: one always keeps watch; when she sleeps, the parish meets, and the one on the flower has the floor
    if pose == 'sleep':
        frog(b, F + [0, 3.2, 0], .5, 1.75, arm=i == 0)
        for x, z, a_ in ((-RX * .45, RZ * .50, 2.6), (RX * .50, RZ * .34, -2.6), (RX * .42, -RZ * .52, -.7), (-RX * .55, -RZ * .45, .9), (0, RZ * .80, 3.14)): frog(b, [x, yw + .9, cz + z], a_, 1.55, arm=i == 1 and x > 0)
    elif pose != 'faint' or i == 0: up = {'attack': 1.4, 'hurt': 2.4}.get(pose, 0); frog(b, [-RX * .40, yw + .9 + up, cz + RZ * .50], .35, 1.8, puff=.5 + .5 * np.sin(w2) if idle else 0, arm=pose in ('attack', 'hurt'))
    # a chain of office
    for a_ in np.linspace(-2.1, 2.1, 13): c = np.array([np.sin(a_) * W * .80, fly - np.cos(a_) * H * .88 + .4, L * .78 + 2.4 * np.cos(a_)]); o = unit(np.array([np.sin(a_), -np.cos(a_), .55])); fawn_flower(b, c + o * .6, o, 1.75)
def fawn_flower(b, c, o, r):
    a = unit(np.cross(o, [.3, 1, .2])); e = np.cross(o, a)
    for j in range(5): d = a * np.cos(j * 1.2566) + e * np.sin(j * 1.2566); b.ball(c + d * r * .55, [r * .42] * 3, 'coin', group='chain', bias=.06)
    b.ball(c + o * r * .35, r * .30, 'padrim', bias=.2)
KITH = {49: dict(make=lambda p, t: seacow(49, p, t), size=(80, 66, 48), own=True, face=((0, 16, 10), 1.75, 34)), 50: dict(make=lambda p, t: seacow(50, p, t), size=(140, 104, 72), own=True, face=((0, 20, 17), 1.05, 34))}
