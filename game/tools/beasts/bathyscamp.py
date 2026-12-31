"""Bathyscamp: an octopus that traded for a diver's helmet. Awake it is brick red and all arms; asleep it shuts its window, winds its arms round and turns them the colour of old rope."""
from anatomy import *
Mat('divebrass', ['#1c1016', '#43271f', '#754a26', '#a87634', '#d2a24c', '#edcb80', '#fbecb8'], gloss=.45, lo=.20, hi=1.14, tight=.95)
Mat('divegreen', ['#10201f', '#1f4440', '#346a5e', '#549080', '#84b8a0'], lo=.20, hi=1.05)
Mat('divedark', ['#06080f', '#0a0f18', '#101a24', '#1a2a34'], n=4, lo=.35, hi=1.0)
Mat('diveglass', ['#0a1420', '#14303c', '#235460', '#40848a', '#80c0ba', '#d8f4e8'], gloss=.5, lo=.18, hi=1.05)
Mat('devilskin', ['#1f0912', '#48131c', '#782322', '#a63e2a', '#cc633a', '#e69058', '#f6bd88'], lo=.18, hi=1.18)
Mat('devilcup', ['#3a1a1c', '#8c5040', '#c48a68', '#e8bc94', '#f8dfbe'], lo=.16, hi=1.0)
Mat('oldrope', ['#1e1512', '#46352a', '#6e573c', '#98805a', '#c0a87c', '#e0cda0'], lo=.18, hi=1.10)
Mat('ropelay', ['#1a120f', '#30231b', '#463426', '#604b34'], n=4, lo=.25, hi=1.0)
Mat('devileye', ['#3a200c', '#b87818', '#f0b838', '#ffec9c'], n=4, lo=.2, hi=.8, glow=True)
Mat('devilpit', ['#07060c', '#0c0a12', '#16101a', '#241822'], n=3, lo=.5, hi=.95)
Mat('tangleweed', ['#0b1a1a', '#16332c', '#24523c', '#3d7848', '#6aa058'], lo=.2, hi=1.08)
Mat('devilring', ['#34161a', '#5e2c28', '#7e4236', '#a05c48'], n=4, lo=.2, hi=1.0)
Mat('shellgrey', ['#1f1c22', '#5a5454', '#908a80', '#c4bca8', '#ece4cc'], lo=.2, hi=1.05)
GREEN, CUP, LAY, RING = (NAMES[n] for n in ('divegreen', 'devilcup', 'ropelay', 'devilring'))
def arm(b, P, r, name, side, bias=0., pale=0.):
    """An arm along P; side: the level direction across its bend, so that the cups stay on the inner face through every curl."""
    n = len(P); u = np.linspace(0, 1, n); R = r * (1 - u)**.72 * .93 + r * .07
    def skin(q):
        v = q['v']; d = np.abs(v - .75); c = np.modf(q['u'] * 17 + .5 * (v > .75))[0]; cup = (d < .165) & (q['u'] > .16); hole = cup & (np.abs(d - .082) < .046) & (np.abs(c - .5) < .23) & (q['u'] < .88); L = q['L'] + pale + .07 * np.sin(q['u'] * 31 + 5 * np.sin(v * 6)) * np.sin(v * 12.6 + q['u'] * 9); return L, np.where(hole, RING, np.where(cup, CUP, -1))
    b.loft(P, R, R * .94, 'devilskin', n=46, m=16, up=side, tex=skin, group=name, bias=bias)
def helmet(b, H, door=1., lit=0.):
    """H places a point of the helmet, whose middle is 0. door 1 wide open, 0 shut."""
    o = H(0, 0, 0); ax = lambda v: H(*v) - o; I = np.stack([ax((1, 0, 0)), ax((0, 1, 0)), ax((0, 0, 1))], 1)
    def old(q):
        l = (q['p'] - o) @ I; x, y, z = l[..., 0], l[..., 1], l[..., 2]; g = np.sin(x * .55 + 1.3) * np.sin(y * .5 + .7 * np.sin(z * .4)) + .55 * np.sin(z * .62 + x * .3 + 2) - .035 * (y + 3); seam = np.abs(np.abs(x) - .45 - .0 * y) < .0
        return q['L'] - .06 * (g > .55), np.where((g > .84), GREEN, -1)
    y = np.array([-10.2, -8.6, -6.2, -2.4, 1.8, 5.6, 8.2, 9.5, 9.8]); r = np.array([7.4, 7.2, 8.3, 9.5, 9.7, 8.2, 5.4, 2.4, .1]); b.loft([H(0, a, 0) for a in y], r, r, 'divebrass', n=36, m=34, up=tuple(ax((0, 0, 1))), tex=old, group='pot')
    ring = lambda c, n_, R, w_, mat='divebrass', m=33, **k: (lambda c, n_, s: b.loft([c + (s * np.cos(a) + np.cross(n_, s) * np.sin(a)) * R for a in np.linspace(0, 2 * np.pi, m)], [w_] * m, [w_ * 1.25] * m, mat, n=44, m=10, up=tuple(n_), **k))(V(*c), unit(V(*n_)), unit(np.cross([.02, 1, .01], unit(V(*n_)))))
    disc = lambda c, n_, R, d, mat, **k: (lambda c, n_: b.loft([c - n_ * d, c, c + n_ * d * .7, c + n_ * d], [R, R, R * .8, .05], None, mat, n=10, m=22, **k))(V(*c), unit(V(*n_)))
    # the corselet: a broad collar plate with its bolts
    b.loft([H(0, -9.4, 0), H(0, -10.4, 0), H(0, -12.6, .2), H(0, -14.4, .3), H(0, -14.7, .3)], [7.2, 8.8, 11.0, 11.7, 11.2], [6.8, 8.2, 9.8, 10.4, 10.0], 'divebrass', n=20, m=34, up=tuple(ax((0, 0, 1))), tex=old, group='collar'); A = np.linspace(0, 2 * np.pi, 41)
    b.loft([H(np.sin(a) * 11.5, -14.3, .3 + np.cos(a) * 10.2) for a in A], [.85] * 41, None, 'divebrass', n=50, m=10, group='rim', bias=.05); b.loft([H(np.sin(a) * 7.5, -9.0, np.cos(a) * 7.4) for a in A], [.95] * 41, None, 'divebrass', n=50, m=10, group='neck', bias=.03)
    for i in range(10): a = (i + .5) * np.pi / 5; b.ball(H(np.sin(a) * 9.9, -11.9, .2 + np.cos(a) * 8.9), [.85, .8, .85], 'divebrass', bias=.14)
    # the side lights, barred, and a small one in the brow
    for s in (-1, 1):
        n_ = (s * .97, .05, -.22); c = V(*n_) * 9.4; disc(H(*c), ax(n_), 3.3, .35, 'diveglass', bias=.0); ring(H(*(c * 1.04)), ax(n_), 3.5, .72, group=f'sl{s}', bias=.04)
        for d in (-1.2, 1.2): b.loft([H(*(c * 1.08 + V(0, -3.2, d))), H(*(c * 1.12 + V(0, 0, d))), H(*(c * 1.08 + V(0, 3.2, d)))], [.36] * 3, None, 'divebrass', n=8, m=8, bias=.05)
    b.loft([H(0, 9.3, -.4), H(0, 10.8, -.4), H(0, 11.6, -.4)], [1.5, 1.2, .3], None, 'divebrass', n=8, m=14, group='knob', bias=.05)
    # the window: a stout ring, the dark, and the little door on its hinge
    N = V(0, .02, 1); c = V(0, .4, 9.0); disc(H(*c), ax(N), 5.9, .7, 'divedark'); ring(H(*(c + V(0, 0, .8))), ax(N), 6.1, 1.0, group='win', bias=.05)
    for i in range(6): a = i * np.pi / 3 + .52; b.ball(H(np.cos(a) * 6.2, .4 + np.sin(a) * 6.2, 10.9), [.6, .6, .5], 'divebrass', bias=.14)
    th = 2.05 * door; h0 = V(6.6, .4, 10.0); d = V(-np.cos(th), 0, np.sin(th)); nn = V(np.sin(th), 0, np.cos(th)); C = h0 + d * 6.2; disc(H(*C), ax(nn), 4.9, .45, 'diveglass', tex=lambda q: q['L'] * .8 + .10 + .5 * lit, group='pane'); ring(H(*C), ax(nn), 5.0, .85, group='door', bias=.08)
    for a in (-1.6, 1.6): b.loft([H(*(C + nn * .9 + V(0, y_, 0) + d * a)) for y_ in (-4.6, 0, 4.6)], [.40] * 3, None, 'divebrass', n=8, m=8, bias=.08)
    b.ball(H(*h0), [.9, 1.9, .9], 'divebrass', bias=.0); b.ball(H(*(C + d * 5.9)), [.9, .9, .9], 'divebrass', bias=.1)
def wreck(b, H, sw):
    # the cut air line at the back, and the weed that caught in it
    b.loft([H(0, 1.2, -9.0), H(0, 1.6, -11.0), H(.4, 0, -13.0), H(.8 + sw * .3, -4.5, -13.8), H(1.0 + sw, -8.2, -13.4)], [1.5, 1.35, 1.25, 1.25, 1.35], None, 'divedark', n=22, m=12, tex=lambda q: q['L'] + .25 * (np.modf(q['u'] * 11)[0] < .5), group='hose'); b.ball(H(0, 1.2, -9.4), [2.0, 2.0, 1.2], 'divebrass', bias=.04)
    for x0, x1, l in ((-.5, -5.8, 1.1), (.4, -2.2, 1.3), (-.2, -8.6, .70)):          # it hangs from the knob, down behind
        K = [H(x0, 10.6, -.6), H(x0 * .4 + x1 * .25, 10.7, -4.2), H(x1 * .7, 7.6, -7.8), H(x1, 2.0 + 5.0 * (1 - l), -10.6 - .4 * abs(sw)), H(x1 * 1.15 + sw * .6, -4.6 + 9.0 * (1 - l), -12.0 - .5 * sw), H(x1 * 1.0 + sw * 1.3, -8.0 + 13 * (1 - l), -12.6 - sw)]; b.loft(K, [.5, .8, 1.15, 1.25, .95, .1], [.3, .4, .4, .4, .3, .1], 'tangleweed', n=30, m=12, up=(0, .5, -1), tex=lambda q: q['L'] + .16 * (np.abs(q['v'] - .5) < .06) - .08 * np.sin(q['u'] * 34), group=f'weed{x1}')
    for x, y, z, r_ in ((4.4, 7.6, 3.6, 1.15), (6.0, 6.6, 2.0, .85), (4.6, 8.0, 1.2, .8), (-8.0, -11.6, 4.2, 1.0), (-6.6, -11.9, 5.9, .8)): n_ = unit(V(x, y if y > 0 else 2.0, z)); b.loft([H(*(V(x, y, z))), H(*(V(x, y, z) + n_ * r_ * 1.0)), H(*(V(x, y, z) + n_ * r_ * 1.25))], [r_ * 1.15, r_ * .8, r_ * .35], None, 'shellgrey', n=8, m=12)
def bathyscamp(pose='idle', t=0.):
    b = Body(); w = 2 * np.pi * t; k = int(t * 4 + .01); idle, walk = pose == 'idle', pose == 'walk'; at = k if pose == 'attack' else -1; fa = k if pose == 'faint' else -1; s1 = np.sin(w)
    if pose == 'sleep':
        H = turned((0, 0, 0), -.03, .0, .05); br = .15 * s1; helmet(b, lambda x, y, z: V(0, 17.6 + br, 0) + H(x, y, z), 0., .35 + .25 * s1)
        wreck(b, lambda x, y, z: V(0, 17.6 + br, 0) + H(x, y, z), 0.)
        lay = lambda q: (q['L'], np.where(np.modf(q['u'] * 34 + np.abs(q['v'] - .5) * 2.4)[0] < .24, LAY, -1))
        for j, (R, y, a0, tn) in enumerate(((14.4, 1.9, .3, 1.04), (12.9, 5.0, 1.6, 1.04), (17.9, 1.75, 2.2, .82))):
            A = np.linspace(a0, a0 + 2 * np.pi * tn, 41); b.loft([V(np.sin(a) * (R + .5 * i / 40), y + .12 * np.sin(a * 3 + j), np.cos(a) * (R * .94 + .5 * i / 40)) for i, a in enumerate(A)], np.interp(np.linspace(0, 1, 41), [0, .85, 1], [2.05, 1.95, .8 if j < 2 else 1.1]), None, 'oldrope', n=80, m=14, tex=lay, group=f'coil{j}', bias=.02)
        e = 2.2 + 2 * np.pi * .82; p = lambda a, R, y: V(np.sin(a) * R, y, np.cos(a) * R * .94); arm(b, [p(e - .06, 18.3, 1.7), p(e + .16, 18.9, 1.5), p(e + .36, 20.4, 1.2), p(e + .48, 22.2, 1.4 + .3 * s1), p(e + .44, 23.4, 2.6 + .5 * s1), p(e + .36, 22.8, 3.4 + .5 * s1)], 1.2, 'tip', (0, 1, 0))                 # the tip forgets to be rope
        return b
    Y = {'idle': 24.6 + .5 * s1, 'walk': 25.2 + .7 * np.sin(2 * w), 'attack': [22.0, 27.4, 23.6, 24.2][k], 'hurt': 20.6, 'faint': [22.5, 18.6, 16.0, 15.4][k]}[pose]; Z = {'attack': [-2.4, -3.0, 4.4, 1.8][k], 'hurt': -2.8}.get(pose, 0.)
    nod = {'walk': .07, 'attack': [.05, -.22, .20, .08][k], 'hurt': -.20, 'faint': [.05, .16, .30, .34][k]}.get(pose, .02 * s1); roll = {'walk': .07 * s1, 'faint': [0, .08, .20, .24][k]}.get(pose, .03 * np.sin(w + .8)); T = turned((0, -12, 0), nod, .06 * np.sin(w + .5) * idle, roll); H = lambda x, y, z: V(0, Y, Z) + T(x, y, z); door = {'hurt': .45, 'faint': [.9, .7, .4, .25][k], 'attack': [.8, 1.1, 1.15, 1.0][k]}.get(pose, 1 + .04 * s1 + .05 * np.sin(2 * w) * walk); helmet(b, H, door)
    pale = .22 if pose == 'hurt' else 0                                                                            # it blanches when it is struck
    # the face in the window: a wet brow, two warts for eyes
    sh = {'hurt': .5}.get(pose, [0, .5, 1, 1][fa] if fa >= 0 else 0); out = {'hurt': -1.4, 'faint': [-.2, -.6, -1.0, -1.2][k]}.get(pose, {1: .7, 2: 1.2}.get(at, .15 * s1)); f = lambda x, y, z: H(x, y, z + out); wart = lambda q: q['L'] + pale + .07 * np.sin(q['p'][..., 0] * 2.6 + 1) * np.sin(q['p'][..., 1] * 2.4)
    b.ball(f(0, .2, 7.4), [4.7, 4.6, 3.6], 'devilskin', tex=wart, group='face'); b.loft([f(-2.6, -2.6, 9.6), f(0, -3.3, 10.6), f(2.6, -2.6, 9.6)], [.9, 1.5, .9], [1.0, 1.5, 1.0], 'devilskin', tex=wart, group='face', n=10, m=12)
    for s in (-1, 1):
        b.ball(f(s * 2.5, 1.35, 10.0), [1.95, 1.9, 1.7], 'devilskin', tex=wart, group='face', bias=.05); c = f(s * 2.62, 1.2, 11.35); eye(b, c, 1.12, f(s * 3.0, 1.2, 12.6) - c, 'devileye', 'devilpit', lid='devilskin', tilt=s * .18, shut=sh)
        if sh < .7: b.loft([c + (f(s * 3.0, 1.2, 12.6) - c) * .75 + (f(1, 0, 0) - f(0, 0, 0)) * x for x in (-.8, 0, .8)], [.30, .36, .30], [.26, .30, .26], 'devilpit', n=6, m=8)                      # the level slit of its pupil
        b.horn([f(s * 2.9, 2.9, 10.2), f(s * 3.3, 4.2, 10.6), f(s * 3.9, 4.9, 10.3)], .75, 'devilskin', n=8, m=8, tip=.15, bias=.08); lock(b, f(s * .7, 2.35, 11.5), f(s * 3.8, 3.1, 11.0), .55, 'devilskin', out=(0, .3, 1), thick=.8, sag=.3, bias=.03, group=f'lid_{s}')
    # the web between the arms, under the collar
    lo = H(0, -14.2, .2); b.loft([lo + V(0, .6, 0), lo + V(0, -1.6, 0), V(lo[0] * .6, lo[1] * .55, lo[2] * .7), V(lo[0] * .4, max(lo[1] * .22, 1.0), lo[2] * .5)], [8.6, 9.2, 9.0, 7.2], [7.8, 8.4, 8.4, 6.8], 'devilskin', n=16, m=28, up=(0, 0, 1), tex=lambda q: q['L'] + pale - .16 * smooth(q['u'], .4, 1), group='web', bias=-.06)
    # eight arms
    B0 = V(lo[0], lo[1] - .6, lo[2])
    for i in range(8):
        a = (i + .5) * np.pi / 4; s = 1 if a < np.pi else -1; fr = i in (0, 7); ph = (0, .5, .25, .75, .1, .6, .35, .85)[i]; f_, l_, fo = gait(t, ph, 3.0, 2.6) if walk else (0, 0, 0); sw = .10 * np.sin(w + i * 2.1) * (idle or walk); aa = a + (.16 * np.sin(i * 2.7)); d, e = V(np.sin(aa), 0, np.cos(aa)), V(np.cos(aa), 0, -np.sin(aa)); ln = (1.05, .92, 1.0, 1.08, .92, 1.06, .90, 1.0)[i]; q = B0 * [1, 0, 1]
        P = lambda r_, y_, x_=0.: q + d * r_ * ln + e * (x_ + sw * r_ * .25) + V(0, y_, 0) + V(0, 0, f_ * smooth(r_, 6, 14)); y0 = B0[1]; c = .5 + .5 * np.sin(w * (1 if idle else 2) + i * 1.7); flat = (1, .55, .15, 0)[fa] if fa >= 0 else 1
        path = [P(6.2, y0 + 1), P(8.8, y0 * .92), P(12.4, y0 * .52 + l_ * .7), P(15.0, 2.0 + l_, .5), P(18.6, 1.4 + l_ * .8, 1.2), P(21.6, 1.7 + 1.4 * flat + l_ * .5, 1.6), P(23.0, 1.5 + (3.6 + c) * flat, 1.7), P(21.4, 1.2 + (5.0 + c) * flat, 1.5), P(20.2, 1.0 + (3.6 + c) * flat, 1.3)] if flat > .3 else [P(6.2, y0 + 1), P(8.8, y0 * .8), P(12.4, 2.6), P(15, 1.9, .6), P(18.6, 1.4, 2.2 * (-1)**i), P(21.8, 1.1, 1.0), P(24.2, .9, -2.4 * (-1)**i), P(25.0, .7, -4.6 * (-1)**i), P(24, .6, -6.0 * (-1)**i)]
        if pose == 'hurt': path = [q + (p - q) * [.84, 1, .84] for p in path]
        if i == 7 and (idle or walk): wv = 1.0 * np.sin(w * (1 if idle else 2)); d = unit(V(-1, 0, .32)); e = V(d[2], 0, -d[0]); G = lambda r_, y_, x_=0.: q + d * r_ + e * x_ + V(0, y_, 0); path = [G(6.2, y0 + .6), G(11.0, y0 - 1.6), G(16.4, y0 + .2), G(19.6, y0 + 5.0, wv * .4), G(20.2, y0 + 10.6, wv), G(18.6, y0 + 15.0, wv * 1.5), G(15.8, y0 + 16.2, wv * 1.8), G(14.6, y0 + 14.0, wv * 1.8), G(16.2, y0 + 12.8, wv * 1.7)]      # one arm is always up: come on, then
        if at >= 0 and fr:
            L_ = [(6, 0), (9, -1), (11, 3), (10, 8), (8, 12), (8, 16), (10.5, 17), (11.5, 15), (10, 14)], [(6, 1), (9, 4), (11.5, 9), (13, 15), (13, 21), (15, 26), (18.5, 27), (20, 24.6), (18, 23.4)], [(6, 0), (10, 1), (15, 1), (20, -1), (25, -3), (29.5, -5), (33, -6.6), (35.4, -5.6), (35, -3.6)], [(6, 0), (10, 0), (14, -3), (18, -6), (22, -8.4), (25, -8.6), (27, -6.6), (25.4, -5), (24, -6.2)]; d2 = unit(V(np.sin(a) * (.62 if at == 2 else .9), 0, np.cos(a))); e = V(d2[2], 0, -d2[0]); path = [q + d2 * r_ + V(0, max(y0 + y_, 1.0), 0) for r_, y_ in L_[at]]
        arm(b, path, 2.75 if fr else 2.6, f'arm{i}', tuple(-e), pale=pale)
    wreck(b, H, np.sin(w) * .8 * (idle or walk))
    return b
