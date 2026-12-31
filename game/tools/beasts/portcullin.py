"""Portcullin: the lock has grown into the gate. A long low beast in riveted plate; the rim of its shell is a row of iron points, and it lets them down to the ground when it sleeps."""
from latchling import *
Mat('rust', ['#120c12', '#251a20', '#3e2c30', '#5c4442', '#7e6258', '#a48a7a'], lo=.22, hi=1.12)
def spike(b, base, d, ln, r, mat='iron', bias=0., group=None):
    """A bar of the gate: square iron with a forged point."""
    q, d = V(*base), unit(V(*d)); b.loft([q - d * r, q + d * ln * .30, q + d * ln * .58, q + d * ln * .63, q + d * ln * .80, q + d * ln], [r, r * .92, r * .84, r * 1.34, r * .72, .06], None, mat, n=22, m=10, sq=2.6, up=(0, .02, 1) if abs(d[1]) > .5 else (0, 1, 0), bias=bias, group=group)
def gate(b, up_, w):
    """Asleep: the body stands as an arch, plated and shut; the bars are down, and the lock is in the middle."""
    A = [[-12.2, .2, 0], [-12.8, 9, 0], [-9.6, 18.4, 0], [0, 23.4 + .25 * np.sin(w), 0], [9.6, 18.4, 0], [12.8, 9, 0], [12.2, .2, 0]]; pat = scaled(9, 15, wide=.17); b.loft(A, [4.6, 4.7, 5.0, 5.6, 5.0, 4.7, 4.6], [3.9, 3.9, 4.3, 4.7, 4.3, 3.9, 3.9], 'iron', n=70, m=36, up=(0, 0, 1), tex=pat, group='arch')
    S = spline([V(*a) for a in A], 41); T = unit(np.gradient(S, axis=0)); N = np.cross([0, 0, 1], T); N = N * np.sign((N * (S - V(0, 6, 0))).sum(1))[:, None]
    for j, (i, ln) in enumerate(((6, 4.0), (10, 5.6), (14, 6.8), (18, 7.6), (22, 7.6), (26, 6.8), (30, 5.6), (34, 4.0))): spike(b, S[i] + N[i] * 3.6, N[i] + [0, .15, -.1], ln, .95, group=f'top{j}', bias=.02)
    for j, x in enumerate((-6.4, -3.2, 0, 3.2, 6.4)): top = 17.6 - abs(x) * .55; spike(b, (x, top, .6), (0, -1, 0), top - .2 - up_, .86, bias=.06, group=f'bar{j}')
    for y in (13.2, 7.2): b.loft([[-9.4, y + up_, 1.3], [0, y + up_, 1.5], [9.4, y + up_, 1.3]], [.95] * 3, [.62] * 3, 'rust', n=18, m=12, sq=3, up=(0, 0, 1), bias=.12, group=f'cr{y}'); [b.ball([x, y + up_, 2.3], [.55, .55, .4], 'iron', bias=.2) for x in (-6.4, -3.2, 3.2, 6.4)]
    lockplate(b, (0, 10.4 + up_, 2.7), (0, .12, 1), (0, 1, 0), 3.7)
    for s in (-1, 1):                                          # claws at the foot of each pillar
        for i in (-1, 0, 1): b.horn([[s * 12.2 + i * 2.2, 1.6, 3.0], [s * 12.2 + i * 2.4, 2.0, 5.2], [s * 12.2 + i * 2.5, .4, 7.0]], [1.1, .85, .10], 'brass', n=10, m=10)
def portcullin(pose='idle', t=0.):
    b = Body(); w = 2 * np.pi * t; k = int(t * 4 + .01)
    if pose == 'sleep' or (pose == 'faint' and k > 1): gate(b, 0 if pose == 'sleep' or k == 3 else 4.5, w if pose == 'sleep' else 0); return b
    idle, walk = pose == 'idle', pose == 'walk'; br = np.sin(w) * (idle or pose == 'sleep'); at = k if pose == 'attack' else -1; lie = pose == 'sleep' or (pose == 'faint' and k > 0)
    sink = {'sleep': 8.4, 'faint': [2.5, 6.0, 8.6, 9.2][k], 'hurt': 2.4}.get(pose, {0: 2.0, 1: 3.4, 2: -.6, 3: .8}.get(at, 0)); lean = {0: -2.0, 1: -3.8, 2: 5.0, 3: 2.4}.get(at, -2.6 if pose == 'hurt' else 0); Y = 16.4 - sink - abs(np.sin(w)) * .7 * walk + br * .25; sw = np.sin(w) * .8 * walk; hunch = 1.6 if pose == 'hurt' or at in (0, 1) or lie else 0
    C = [[0, Y - .4, 13.0 + lean], [sw * .5, Y + 1.8 + hunch * .5, 7.6 + lean * .7], [0, Y + 3.0 + hunch, 0], [-sw * .5, Y + 1.6 + hunch * .5, -8.0], [0, Y - 1.8, -14.6]]; b.loft(C, [5.2, 7.4, 8.4, 7.2, 4.2], [5.6, 6.6, 7.4, 6.6, 4.4], 'ironhide', n=28, m=28, group='trunk', bias=-.10)
    S = [V(*C[0]) + [0, .6, 1.6]] + C[1:] + [V(*C[-1]) + [0, -1.2, -2.4]]; WS, HS_ = [5.8, 8.8, 10.0, 8.8, 5.8, 4.0], [5.8, 7.6, 8.8, 8.0, 5.6, 3.8]; pat = scaled(13, 7.2, wide=.17)
    def shell(q):                                              # scales, and over them two straps of rusted iron with their rivets
        L, m = pat(q); u, v = q['u'], q['v']; st = np.min([np.abs(u - c) for c in (.30, .62)], 0); band = st < .030; riv = band & (np.hypot((np.modf(v * 15)[0] - .5) * .9, st / .030 * .5) < .26); return np.where(band, q['L'] - .05 + .30 * riv, np.where(st < .042, q['L'] - .25, L)), np.where(riv, BRASS, np.where(band, NAMES['rust'], np.where(st < .042, SEAM, m)))
    b.loft(S, WS, HS_, 'iron', arc=(.12, .88), n=44, m=50, tex=shell, group='back', bias=.02)
    # the gate: points hanging all along the rim, longest by the shoulder; let down when it lies
    SP, SW, SH_ = spline([V(*c) for c in S], 40), spline(WS, 40)[:, 0], spline(HS_, 40)[:, 0]; drop = 2.6 if lie else 0
    for s in (-1, 1):
        rim = lambda i: SP[i] + V(s * SW[i] * np.cos(-.80) * 1.02, SH_[i] * np.sin(-.80) + .8, 0)
        b.loft([rim(i) + [s * .15, .2, 0] for i in range(3, 36, 4)], [.62] * 9, [.95] * 9, 'rust', n=30, m=12, sq=3, bias=.02, group=f'rim{s}')
        for j, i in enumerate(range(5, 35, 4)): q = rim(i); ln = (4.2, 5.4, 6.0, 5.8, 5.2, 4.6, 4.0, 3.4)[j] + drop; ln = min(ln, q[1] - .1) if q[1] > 1.2 else 1.2; spike(b, q + V(s * .35, 0, 0), (s * .12, -1, 0), ln, .74, bias=.04, group=f'sp{s}{j}')
    # and bars standing up the back
    for j, (i, ln) in enumerate(((6, 4.6), (12, 6.8), (18, 7.8), (24, 6.8), (30, 5.0))):
        for s in (-1, 1): a = .34; q = SP[i] + V(s * np.sin(a) * SW[i], np.cos(a) * SH_[i] - .3, 0); spike(b, q, (s * .30, 1, -.42), ln * 1.12, .92, bias=.02, group=f'up{s}{j}')
    c1, c2 = 1.4 * np.sin(w - .6) * (idle * .6 + walk), 2.6 * np.sin(w - 1.4) * (idle * .6 + walk); T = [[0, Y - 1.4, -13.2], [c1 * .3, Y - 5.4, -19.2], [c1, max(3.4, Y - 10.6), -25.2], [c2, 2.8, -31.6], [c2 * 1.3, 2.9 + .5 * br, -36.0]]
    if at in (0, 1) or pose == 'hurt': T = [[0, Y - 1, -13.2], [2, Y - 1.4, -19.6], [5, Y + .6, -25.0], [7.4, Y + 4.2, -28.4], [8.4, Y + 8, -29.6]]
    if at in (2, 3): T = [[0, Y - 1, -13.2], [-1, Y - 3.4, -19.8], [-2, Y - 5, -26.4], [-2, Y - 4, -32.4], [-2, Y - 2.6, -36.6]]
    b.loft([V(*T[0]) + [0, .3, 2.0]] + T[1:], [4.6, 3.9, 3.2, 2.5, 1.7], [4.3, 3.5, 2.8, 2.1, 1.5], 'iron', arc=(.02, .98), n=40, m=28, tex=scaled(7, 8.4, wide=.17), group='tail'); e, d = V(*T[-1]), unit(V(*T[-1]) - V(*T[-2])); side = unit(np.cross([0, 1, 0], d))
    b.ball(e + d * 1.2, [3.0, 2.6, 3.0], 'rust', bias=.04, group='knob')                                                       # the bolt of the gate
    for a in (0, 1.25, -1.25): spike(b, e + d * 1.2, d * np.cos(a) + side * np.sin(a) + V(0, .15, 0), 5.4 if a == 0 else 4.6, .85, group=f'kn{a}')
    # head: longer, heavier, the brow plate drawn down in three points like a gate half shut
    nod = -.06 + {0: .4, 1: .62, 2: -.18, 3: .02}.get(at, .5 if pose == 'hurt' else .34 if lie else 0) + .04 * br + .05 * np.sin(2 * w) * walk; q0 = V(0, Y - .4 - hunch * .4 - (1.2 if lie else 0), 17.0 + lean); H = turned(q0 - [0, 1, 3], nod, .10 * np.sin(w) * idle + .06 * np.sin(w) * walk); h = lambda x, y, z: H(*(q0 + V(x, y, z) * 1.42)); fw, upv = h(0, 0, 1) - h(0, 0, 0), h(0, 1, 0) - h(0, 0, 0)
    b.loft([V(0, Y - .6, 10.4 + lean), h(0, 0, -.8)], [5.0, 4.6], [5.4, 4.4], 'ironhide', n=8, m=22, group='trunk'); gape = {1: .5, 2: 1.4, 3: .6}.get(at, 0)
    b.loft([h(0, .1, -1.8), h(0, .5, .6), h(0, .1, 3.2), h(0, -.9, 6.0), h(0, -1.7, 8.4), h(0, -2.0, 9.6)], [2.7 * 1.35, 3.3 * 1.35, 2.9 * 1.35, 2.0 * 1.35, 1.35 * 1.35, 1.0], [3.4, 4.0, 3.5, 2.5, 1.6, .9], 'ironhide', n=28, m=26, group='head', bias=.05); b.ball(h(0, -1.5, 9.5), [1.15, .9, .8], 'latchpit', bias=.2)
    b.loft([h(0, -2.0, 3.4), h(0, -2.6 - gape * .6, 6.0), h(0, -2.6 - gape, 8.2)], [2.5, 1.8, .9], [1.3, .9, .6], 'ironhide', n=10, m=14, bias=-.12)
    for r, (z, y, n) in enumerate(((.6, 3.1, 2), (-1.6, 3.0, 2))):
        for j in range(-n, n + 1): a = j * .58; plate(b, h(np.sin(a) * 3.0, .4 + np.cos(a) * (y - .5), z), -fw, h(np.sin(a), np.cos(a), 0) - h(0, 0, 0), 2.1, 4.8, .8, group=f'h{r}.{j}', bias=.05 * (-1) ** j)
    b.loft([h(-3.5, .9, 3.0), h(-2.2, 2.5, 3.9), h(0, 3.0, 4.3), h(2.2, 2.5, 3.9), h(3.5, .9, 3.0)], [1.0, 1.7, 1.9, 1.7, 1.0], [.55, .8, .9, .8, .55], 'rust', n=26, m=14, up=tuple(upv * .8 + fw * .6), group='visor', bias=.03)
    for x, y, z, l in ((0, 2.3, 5.6, 4.0), (-1.35, 2.0, 5.2, 4.4), (1.35, 2.0, 5.2, 4.4), (-4.0, .9, 3.2, 4.4), (4.0, .9, 3.2, 4.4)): spike(b, h(x, y, z), -upv * .95 + fw * (.75 if abs(x) < 2 else .15) + V(np.sign(x) * .12, 0, 0), l, .50, bias=.05, group=f'vz{x}')
    lockplate(b, h(0, 3.35, 4.7), h(0, .62, .80) - h(0, 0, 0), h(0, .80, -.62) - h(0, 0, 0), 2.9)
    for s in (-1, 1):
        eye(b, h(s * 2.35, .55, 4.5), 1.12, h(s * 2.35 + s * .8, .72, 5.2) - h(s * 2.35, .55, 4.5), 'latcheye', 'latchpit', pupil=.36, lid='ironhide', tilt=-s * .30, shut=1. if lie else .5 if pose == 'hurt' else .15)
        for front in (True, False):
            st, lf, fold = gait(t, PHASE[front, s], 4.4, 2.6) if walk else ({(True, 1): 1.4, (True, -1): -1.4, (False, 1): -1.2, (False, -1): 1.4}[front, s], 0., 0.)
            if at in (2, 3) and front: st, lf, fold = 5.4, 4.4 - (at == 3) * 3.6, .5
            z0 = 9.8 if front else -9.0; foot = V(s * (6.8 if front else 6.4), lf, z0 + st + lean * .5 * front); hp = V(s * (5.6 if front else 5.2), Y + .2, z0 - (.3 if front else 0) + lean * .7 * front)
            if lie: foot = V(s * (7.4 if front else 7.6), 0, 13.6 if front else -6.0); hp[1] = max(hp[1], 9)
            (foreleg if front else hindleg)(b, hp, foot, 2.5 if front else 2.25, 'ironhide', 'ironhide', fold, bias=-.03); paw(b, foot, (s * .22, 0, 1), 2.7, 'ironhide', None, group=f'p{s}{front}', toes=3, bias=-.06)
            for i in (-1, 0, 1): q = foot + V(s * .3 + i * 1.5, 1.2, 2.1 - abs(i) * .4); L_ = 4.4 if front else 2.8; b.horn([q, q + V(i * .3, .7, L_ * .6), q + V(i * .4, -1.0, L_)], [1.0, .8, .10], 'brass', n=10, m=10, bias=-.02)
            if front: plate(b, hp + V(s * 2.8, 1.4, 0), (s * .08, -1, -.1), (s, .2, 0), 3.0, 7.4, 1.2, group=f'sh{s}', bias=.03)
    return b
