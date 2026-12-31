"""Cobblet: a cairn that got up and walked. Rough stones, one on another, held by moss and habit."""
import numpy as np
from pen import *; from parts import *
Mat('granite', ['#17141c', '#292630', '#433e47', '#625a5c', '#837970', '#a89d8a', '#cfc5aa', '#ece4c9'], lo=.15, hi=1.0)
Mat('dusk', ['#13121b', '#211f2b', '#35323e', '#4d484f', '#696260', '#8b8275', '#b0a78f'], lo=.13, hi=.96)
Mat('lichen', ['#2c2418', '#5a4a24', '#8d7433', '#b99a48', '#dcc473', '#f1e3a6'], hi=1.05)
Mat('mossy', ['#101d1a', '#1b3528', '#2c5232', '#47733a', '#719648', '#a6bd61'], hi=1.05)
Mat('petal', ['#6d6a72', '#b9b4b8', '#e8e4de', '#ffffff'], n=5, hi=.95)
LICH = NAMES['lichen']
def rock(seed, spots=(), split=None):
    def f(q):
        c, e = cells(q['u'] * 4 + seed, q['v'] * 5 + seed * .37, seed); L = q['L'] + (c - .5) * .09; m = np.full(len(L), -1)
        for u, v, r in spots: d = np.hypot((q['u'] - u) * 1.0, ((q['v'] - v + .5) % 1 - .5) * 1.6 * np.sin(np.clip(q['u'], .1, .9) * np.pi)) + .012 * np.sin(q['v'] * 60) * np.cos(q['u'] * 47); m = np.where(d < r, LICH, m)
        if split: d = near(q['u'] * 10, q['v'] * 20, split, .22, .05); L = L - .5 * smooth(d, -.08, .02) + .08 * smooth(-np.abs(d + .22), -.1, 0)
        return L, m
    return f
def cobblet(pose='idle', t=0.):
    b = Body(); w2 = 2 * np.pi * t; i = int(t * {'attack': 4, 'faint': 4, 'hurt': 2, 'sleep': 2}.get(pose, 1) + .01); idle, walk = pose == 'idle', pose == 'walk'; br = np.sin(w2) * idle
    fall = [.12, .55, 1., 1.][i % 4] if pose == 'faint' else 0; sit = 1. if pose == 'sleep' else 0; roll = .11 * np.sin(w2) * walk; sink = -.5 * np.cos(2 * w2) * walk; lean = {'attack': [-.22, -.30, .42, .15][i % 4], 'hurt': [-.26, -.1][i % 2]}.get(pose, .05); Z = {'attack': [-2, -3, 6, 2][i % 4], 'hurt': [-3, -1.4][i % 2]}.get(pose, 0); lift = {'attack': [0, 2.5, 0, 0][i % 4]}.get(pose, 0)
    def at(x, y, z, k=1.):  # the stack sways more the higher it is
        a = lean * (y / 22) * k; r = roll * (y / 14); return np.array([x + np.sin(r) * y + .0, y * np.cos(a) + sink + lift - sit * 3.2, z * np.cos(a) + np.sin(a) * y + Z])
    st = [  # place, size, colour, turn, where it rolls to
        ('hips', (0, 8.6 + br * .1, -.4), (8.0, 4.5, 6.6), 'dusk', (0, .3, .04), (-2.5, 4.0, -4.0), (.3, .8, .2), 3), ('chest', (.7, 15.2 + br * .3, .3), (8.8, 4.3, 7.0), 'granite', (-.05, -.35, -.07), (4.0, 4.2, 5.0), (.5, 1.2, -.5), 8), ('head', (-.4, 22.2 + br * .5, 1.8), (6.5, 4.2, 5.9), 'granite', (.02, .15, .05), (-8.5, 4.0, 7.5), (.2, -.5, .35), 5), ('cap', (.5, 27.6 + br * .6, .6), (4.0, 2.1, 3.6), 'dusk', (.05, .8, -.10), (9.5, 2.0, 11.0), (.4, .4, .2), 14)]
    spots = {'hips': [(.45, .20, .07)], 'chest': [(.40, .36, .085), (.52, .70, .06)], 'head': [(.32, .55, .06)], 'cap': []}; P, R = {}, {}
    for name, p, r, m, a, q, a2, seed in st:
        c = mix(at(*p), q, fall) + [0, 9 * fall * (1 - fall), 0]; rot = spin(*(np.array(a) * (1 - fall) + np.array(a2) * fall)) @ spin(lean * (1 - fall) * (p[1] / 22), 0, -roll * (p[1] / 14)); P[name], R[name] = c, rot
        pebble(b, c, r, m, seed=seed, flat=.36, rot=rot, tex=rock(seed, spots[name], split=[(3.4, 3.2), (4.4, 3.8), (5.0, 3.4), (6.2, 4.1)] if name == 'chest' else None))
    H = lambda x, y, z: P['head'] + R['head'] @ np.array([x, y, z], float); d_ = lambda x, y, z: R['head'] @ np.array([x, y, z], float)
    # the face: a deep crack under a brow of stone, two sparks far in
    asleep = pose in ('sleep', 'faint')
    b.loft([H(-5.2, .1, 2.2), H(-2.5, .0, 4.9), H(0, -.1, 5.4), H(2.5, .0, 4.9), H(5.2, .1, 2.2)], [.6, 1.3, .9, 1.3, .6], [.6, 1.5, 1.0, 1.5, .6], 'eye', n=24, m=12, up=d_(0, 1, 0), bias=-.4)
    b.loft([H(-5.4, 1.5, 2.2), H(-2.6, 1.95, 4.9), H(0, 1.35, 5.7), H(2.6, 2.05, 4.9), H(5.4, 1.6, 2.2)], [.8, 1.15, 1.0, 1.15, .8], [.6, .8, .7, .8, .6], 'granite', n=26, m=14, up=d_(0, 1, 0), sq=2.6, bias=.02)
    if not asleep:
        for sd in (-1, 1): e = H(sd * 2.5, -.05, 5.55); b.ball(e, [1.15, 1.0, .75], 'amber', bias=.05); b.ball(e + d_(sd * .05, .02, .50), [.55, .72, .45], 'eye', bias=-.5); b.ball(e + d_(-.40, .42, .70), .28, 'glint')
    b.loft([H(-1.9, -2.6, 4.6), H(0, -2.85, 5.1), H(1.9, -2.5, 4.6)], [.2, .42, .2], [.2, .32, .2], 'eye', n=10, m=8, up=d_(0, 1, 0), bias=-.3)
    # moss in the joints and on top, a flower that never asked
    hang = .5 * np.sin(w2) * (idle or walk)
    def moss(c, r, n, ln, wd, seed, a0, a1):
        for j in range(n): a = a0 + (a1 - a0) * j / (n - 1); rot = np.eye(3); o = rot @ np.array([np.sin(a), 0, np.cos(a)]); p = c + o * np.array(r) * [.72, 1, .72]; l = ln * (.7 + .5 * np.modf(np.sin(j * 7.3 + seed) * 43.7)[0] ** 2); b.loft([p + [0, .9, 0], p + o * r[0] * .30 + [0, .1, 0], p + o * r[0] * .36 + [hang * .3, -l, 0]], [wd * .8, wd, .25], [.8, .7, .15], 'mossy', n=10, m=12, up=o + [.01, .3, .01], group=f'moss{seed}', bias=.04 * (j % 2))
    top = P['cap'] + R['cap'] @ np.array([0, 1.75, 0]); b.loft([top + [-2.6, -.5, -1.6], top + [-.6, .35, -.3], top + [1.8, -.1, .6]], [1.2, 2.5, .7], [.6, .85, .4], 'mossy', n=14, m=16, group='moss1'); moss(top + [-.5, -.3, -.3], (3.1, 1, 3.0), 5, 1.5, 1.35, 1, 2.6, 5.6)
    if fall < .5: moss(mix(P['chest'], P['head'], .5) + [0, -.4, -.4], (6.4, 1, 6.0), 8, 2.1, 1.6, 2, 1.2, 5.0)
    s = top + [1.4, 1.2, .4]; f = s + [.9 + hang * .8, 3.6 - 2.4 * fall, .4]; b.loft([s, mix(s, f, .5) + [-.3, .2, 0], f], [.3, .26, .24], None, 'mossy', n=8, m=8, bias=.1)
    for j in range(5): a = 2 * np.pi * j / 5; b.loft([f, f + [np.sin(a) * .9, .35, np.cos(a) * .9], f + [np.sin(a) * 1.9, .5, np.cos(a) * 1.9]], [.2, .72, .25], [.2, .3, .1], 'petal', n=8, m=8, up=(0, 1, .01), group='flower', bias=.1)
    b.ball(f + [0, .5, .1], .62, 'lichen', bias=.2)
    leaf(b, s, s + [-3.0, 1.6 - fall, 1.2], 1.0, 'mossy', bias=.12)
    # arms: hung from the chest, heavy fists; legs: two squat blocks
    for sd in (-1, 1):
        ph = w2 + (0 if sd > 0 else np.pi); sw = np.sin(ph) * walk; up_ = max(0, np.cos(ph)) * walk; hit = {'attack': [(1, -3), (9, -2), (-1.5, 4.5), (0, 2)][i % 4]}.get(pose, (0, 0))
        sh = at(sd * 9.0, 15.8 + br * .3, .6); el = at(sd * 11.4, 10.8 + hit[0] * .6, 1.0 - sw * 2.0 + hit[1] * .6) ; fi = at(sd * 11.2, 4.7 + hit[0] + .5 * max(0, -np.sin(ph)) * walk + sit * 1.2, 2.6 - sw * 4.6 + hit[1], .3)
        if sit: el, fi = at(sd * 9.6, 10.6, 4.0), at(sd * 5.8, 7.8, 7.6)
        L = [((sd * 13, 2.4, -2), (2.7, 2.9, 2.7)), ((sd * 12, 2.4, 2 + sd * 4), (2.5, 2.8, 2.5)), ((sd * 5 + 8, 3, -9 + sd * 2), (3.6, 3.5, 3.8))]
        for k, (c, sz, m, a) in enumerate(((sh, (3.0, 2.9, 3.0), 'dusk', .4), (el, (2.5, 3.2, 2.6), 'granite', 1.0), (fi, (3.7, 3.6, 4.1), 'granite', .2))): c = mix(c, L[k][0], fall); pebble(b, c, sz, m, seed=20 + k + (5 if sd > 0 else 0), flat=.36, rot=spin(.2 * sw + fall * sd, a * sd, .15 * sd), tex=rock(20 + k + sd, [(.35, .3, .10)] if (k, sd) == (2, 1) else ()), bias=-.02)
        g = mix(np.array([sd * 4.4, 3.0 + up_ * 1.8 + lift, .6 - sd * .8 * idle + sw * 3.4 + Z * .3]), [sd * 6, 2.6, -8 + sd * 3], fall) + ([sd * 1.2, -.4, 3.6] if sit else [0, 0, 0]); pebble(b, g, (3.8, 3.5, 4.5), 'dusk', seed=31 + sd, flat=.36, rot=spin(-.25 * up_, .25 * sd, 0), tex=rock(31 + sd))
        for k in (-1, 0, 1): pebble(b, g + [k * 1.9 + sd * .3, -2.0, 3.7 - abs(k) * .5], (1.15, 1.05, 1.35), 'granite', seed=40 + k, flat=.15, bias=-.05)
    for v in b.v: v[:, 1] = np.maximum(v[:, 1], .1)
    return b
Mat('rune', ['#6a3010', '#c2701c', '#f2ac3c', '#ffe08a', '#fff6cc'], n=4, lo=.25, hi=.85, glow=True)
Mat('menhir', ['#121119', '#23212c', '#383540', '#535056', '#75706d', '#9a9285', '#c2b8a0', '#e6dcc0'], lo=.16, hi=1.02)
RUNE = NAMES['rune']
# three lines of cut marks on the chest: a tick, then a long stroke with notches over and under it. x and y over the face of the stone
def _line(y, x1, marks): return [[(-.52, y - .01), (-.46, y - .10), (-.35, y + .09)], [(-.24, y), (x1, y)]] + [[(x, y), (x + .02 * s, y + .115 * s)] for x, s in marks]
LIST = _line(.40, .46, ((-.14, 1), (-.02, 1), (.16, -1), (.34, 1))) + _line(.10, .50, ((-.14, -1), (.06, 1), (.18, 1), (.30, 1), (.44, -1))) + _line(-.20, .30, ((-.10, 1), (.04, -1), (.18, -1)))
def menhirn(pose='idle', t=0.):
    """What Cobblet becomes when it stops walking for a century and then starts again."""
    b = Body(); w2 = 2 * np.pi * t; i = int(t * {'attack': 4, 'faint': 4, 'hurt': 2, 'sleep': 2}.get(pose, 1) + .01); idle, walk = pose == 'idle', pose == 'walk'; br = np.sin(w2) * idle; fall = [.10, .55, 1., 1.][i % 4] if pose == 'faint' else 0; sit = 1. if pose == 'sleep' else 0; asleep = pose in ('sleep', 'faint'); roll = .075 * np.sin(w2) * walk; sink = -1.0 * np.cos(2 * w2) * walk
    lean = {'attack': [-.12, -.24, .42, .16][i % 4], 'hurt': [-.22, -.08][i % 2], 'sleep': .22}.get(pose, .10); Z = {'attack': [-3, -4, 8, 3][i % 4], 'hurt': [-5, -2][i % 2]}.get(pose, 0); glow_ = (.55 + .30 * np.sin(w2)) if idle else .15 if pose == 'sleep' else .1 if fall > .5 else .9 if pose == 'attack' else .6
    def at(x, y, z): a = lean * max(0, y - 14) / 30; r = roll * y / 26; return np.array([x + np.sin(r) * y, y * np.cos(a) + sink - sit * 8.5, z + np.sin(a) * y + Z])
    P, R = {}, {}
    def stone(name, p, r, m, a, q, a2, seed, flat=.34, tex=None, spots=(), bias=0.):
        c = mix(p, q, fall) + [0, 16 * fall * (1 - fall), 0]; M = spin(*(np.array(a) * (1 - fall) + np.array(a2) * fall)) @ spin(lean * (1 - fall) * (p[1] / 44), 0, -roll * (p[1] / 26)); P[name], R[name] = c, M; pebble(b, c, r, m, seed=seed, flat=flat, rot=M, tex=tex or rock(seed, spots), bias=bias); return c
    base = rock(41, [(.30, .60, .05), (.62, .93, .06)])
    def carved(q):
        L, m = base(q); u, v = q['u'] * np.pi, q['v'] * 2 * np.pi; X, Y, F = np.sin(u) * np.cos(v), np.cos(u), np.sin(u) * np.sin(v); d = np.full(len(L), -9.)
        ok = F > .25
        for l in LIST:
            for p0, p1 in zip(l[:-1], l[1:]): d = np.maximum(d, near(X * 10, Y * 10, [(p0[0] * 10, p0[1] * 10), (p1[0] * 10, p1[1] * 10)], .34, .30))
        d = np.where(ok, d, -9); return np.where(d > 0, .15 + .75 * glow_, L - .20 * smooth(d, -.55, 0)), np.where(d > 0, RUNE, m)
    stone('hips', at(0, 18, -2.5), (10.5, 7.0, 9.0), 'dusk', (.0, .3, .04), (-5, 6.0, -11), (.3, .8, .2), 3); stone('belly', at(.6, 25.5, -1.2), (12.0, 6.6, 9.6), 'menhir', (.05, -.2, .05), (12, 6.0, -4), (.4, .2, .3), 6)
    stone('chest', at(0, 38.5 + br * .4, -.6), (17.0, 13.8, 11.4), 'menhir', (.08, .0, -.03), (-1, 10.2, 5), (-1.25, .15, .1), 9, flat=.24, tex=carved, bias=.06)
    H0 = stone('head', at(-.3, 53.5 + br * .7, 5.6), (9.0, 6.2, 8.2), 'granite', (.10, .10, .03), (-19, 6.0, 13), (.3, -.7, .4), 5, spots=[(.32, .55, .05)]); H = lambda x, y, z: P['head'] + R['head'] @ np.array([x, y, z], float); d_ = lambda *v: R['head'] @ np.array(v, float)
    stone('cap', at(.9, 60.8 + br * .8, 3.0), (6.2, 3.0, 5.6), 'dusk', (.05, .8, -.12), (17, 2.8, 17), (.4, .4, .2), 14)
    # face: the same crack, deeper; the brow a lintel
    b.loft([H(-7.4, .7, 3.0), H(-3.7, .5, 7.0), H(0, .2, 7.9), H(3.7, .5, 7.0), H(7.4, .7, 3.0)], np.array([.8, 1.9, 1.3, 1.9, .8]), np.array([.8, 1.9, 1.3, 1.9, .8]), 'eye', n=26, m=12, up=d_(0, 1, 0), bias=-.4)
    b.loft([H(-7.8, 3.2, 2.6), H(-3.9, 3.1, 6.7), H(0, 2.1, 7.9), H(3.9, 3.3, 6.7), H(7.8, 3.4, 2.6)], [1.2, 1.7, 1.6, 1.7, 1.2], [.9, 1.15, 1.1, 1.15, .9], 'granite', n=28, m=14, up=d_(0, 1, 0), sq=2.8, bias=.02)
    if not asleep:
        for sd in (-1, 1): e = H(sd * 3.6, .55, 8.35); b.ball(e, [1.35, .95, .9], 'rune', bias=-.18 + .25 * glow_)
    b.loft([H(-4.6, -3.6, 5.0), H(0, -4.0, 6.8), H(4.6, -3.5, 5.0)], [1.6, 2.6, 1.6], [1.3, 1.9, 1.3], 'menhir', n=14, m=14, up=d_(0, 1, 0), sq=2.6, bias=.0)
    # moss: a mane down its back and shoulders; the flower came along
    live = idle or walk; hang = .7 * np.sin(w2) * live
    def hank(p, o, ln, w, g, bi): p = np.asarray(p, float); o = np.asarray(o, float); b.loft([p + [0, 1.0, 0], p + o * w * .8 + [0, -ln * .15, 0], p + o * w * .7 + [hang * .3, -ln, 0]], [w * .8, w, .25], [w * .55, w * .45, .15], 'mossy', n=11, m=12, up=o + [.01, .35, .01], group=g, bias=bi)
    top = P['cap'] + R['cap'] @ np.array([0, 2.5, 0]); b.loft([top + [-4.2, -1.1, -3.0], top + [-1.4, .15, -1.4], top + [1.6, -.3, -.6]], [1.4, 2.9, .8], [.6, .8, .35], 'mossy', n=16, m=18, group='moss1')
    for j in range(4): a = 2.7 + j * .62; o = np.array([np.sin(a), 0, np.cos(a)]); hank(top + o * [4.6, 0, 4.2] + [-.6, -1.2, -.3], o, 2.2 + 1.0 * (j % 2), 1.7, 'moss1', .04 * (j % 2))
    if fall < .5:
        for r, (y, rad, ln, n) in enumerate(((50, (9.5, 7.0), 6.5, 9), (46, (13.5, 9.0), 7.5, 11))):
            for j in range(n): a = 1.35 + (2 * np.pi - 2.7) * j / (n - 1); o = np.array([np.sin(a), 0, np.cos(a)]); hank(at(o[0] * rad[0], y - 1.2 * r, o[2] * rad[1] - 1.2), o, ln * (.75 + .5 * np.modf(np.sin(j * 7.3 + r) * 43.7)[0] ** 2), 3.1, f'mane{r}', .04 * (j % 2) - .02 * r)
    s = top + [1.0, -.3, -.5]; f = s + [1.0 + hang * .8, 4.4 - 2.6 * fall, .6]; b.loft([s, mix(s, f, .5) + [-.3, .2, 0], f], [.36, .3, .28], None, 'mossy', n=8, m=8, bias=.1)
    for j in range(6): a = 2 * np.pi * j / 6; b.loft([f, f + [np.sin(a) * 1.1, .4, np.cos(a) * 1.1], f + [np.sin(a) * 2.2, .6, np.cos(a) * 2.2]], [.25, .8, .25], [.2, .32, .1], 'petal', n=8, m=8, up=(0, 1, .01), group='flower', bias=.1)
    b.ball(f + [0, .6, .1], .75, 'lichen', bias=.2)
    # arms of standing stones, fists on the ground; short thick legs
    for sd in (-1, 1):
        ph = w2 + (0 if sd > 0 else np.pi); sw = np.sin(ph) * walk; up_ = max(0, np.cos(ph)) * walk; hx, hz, hy = {'attack': [(0, -5, 8), (-1, -3, 30), (-3, 12, 2), (0, 5, 0)][i % 4], 'hurt': [(-3, -12, 9), (-1, -5, 3)][i % 2]}.get(pose, (0, 0, 0)); k = 5 if sd > 0 else 0
        sh = at(sd * 18.6, 45.5 + br * .5 + hy * .15, 0); fi = np.array([sd * (22.0 + hx), 6.4 + hy + 2.2 * max(0, -np.sin(ph)) * walk, 7.5 - sw * 8.0 + hz + Z * .5]); el = mix(sh, fi, .50) + [sd * 2.6, 0, -2.0 - hy * .12]
        if sit: el, fi = at(sd * 19.5, 30, 6), np.array([sd * 11.5, 7.0, 16.0])
        fd = lambda x, y, z: np.array([sd * x, y, z], float)
        stone(f'sh{sd}', sh, (7.6, 7.2, 7.4), 'granite', (.2, .4 * sd, .2 * sd), fd(24, 6.4, -6), (.5, .3, .8), 20 + k, spots=[(.25, .3, .06)] if sd > 0 else ()); stone(f'up{sd}', mix(sh, el, .72), (5.4, 6.2, 5.4), 'dusk', (.1, 1.0 * sd, .1), fd(17, 4.8, -15), (.9, .3, .2), 21 + k)
        ax = unit(fi - el); tilt_ = np.arctan2(ax[2], -ax[1]); stone(f'lo{sd}', mix(el, fi, .46), (6.3, 8.4, 6.2), 'menhir', (-tilt_, .3 * sd, .10 * sd), fd(26, 5.6, 6), (1.4, .4, .3), 22 + k, flat=.26, spots=[(.4, .3, .06)] if sd < 0 else ()); g = stone(f'fi{sd}', fi, (7.4, 6.4, 8.0), 'granite', (.1 * sw, .2 * sd, 0), fd(20, 6.0, 15 + sd * 2), (.3, .6 * sd, .2), 23 + k)
        for j in (-1, 0, 1): pebble(b, g + R[f'fi{sd}'] @ np.array([j * 3.9, -2.6, 6.2 - abs(j) * .9]), (2.4, 2.7, 3.0), 'dusk', seed=60 + j, flat=.28, bias=.06)
        ft = np.array([sd * 8.6, 4.8 + up_ * 3.2, -2.0 - sd * 1.4 * idle + sw * 6.0 + Z * .3]) + ([sd * 2.5, 0, 7.0] if sit else [0, 0, 0]); stone(f'th{sd}', mix(P['hips'] if fall < .5 else ft, ft, .52) + [sd * 2.6, 0, .8], (6.0, 6.6, 6.4), 'menhir', (0, .5 * sd, 0), fd(9, 5.0, -17), (.6, .3, .5), 31 + k); g = stone(f'ft{sd}', ft, (6.8, 5.0, 8.4), 'dusk', (-.22 * up_, .18 * sd, 0), fd(11, 4.4, 19 - sd * 3), (0, .7 * sd, .1), 32 + k)
        for j in (-1, 0, 1): pebble(b, g + np.array([j * 3.6 + sd * .4, -2.4, 7.0 - abs(j) * .8]), (2.1, 1.9, 2.4), 'granite', seed=40 + j, flat=.2, bias=-.04)
    for v in b.v: v[:, 1] = np.maximum(v[:, 1], .1)
    return b
KITH = {12: dict(make=cobblet, size=(72, 70, 54), own=True, face=((0, 20.5, 2), 1.85, 30)), 13: dict(make=menhirn, size=(130, 120, 92), own=True, grow=1.0, face=((0, 47, 4), .92, 30))}
