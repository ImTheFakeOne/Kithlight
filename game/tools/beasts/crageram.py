"""Crageram: a ram as old as the pass it stands in. Its horns are layered rock with the wind still blowing through them; when it lies down to sleep it is a small mountain, with its own cloud."""
from anatomy import *
from parts import pebble
Mat('cragwool', ['#17161c', '#33333c', '#565660', '#7f7f84', '#a8a6a2', '#cfcabd', '#f0ebda'], lo=.24, hi=1.16)
Mat('craghide', ['#130c0e', '#26181a', '#412a28', '#604137', '#835d49', '#aa8263'], lo=.22, hi=1.12)
Mat('cragrock', ['#14131a', '#2b2a34', '#46454e', '#66646a', '#8b8784', '#b2aca0', '#d8d0bc'], gloss=.10, lo=.24, hi=1.14)
Mat('cragseam', ['#0f0f16', '#1c1b24', '#302e38', '#454350'], n=4, lo=.3, hi=1.)
Mat('gale', ['#1c4a58', '#3f93a0', '#82d4d2', '#d2fbf0', '#ffffff'], glow=True, n=5, lo=.15, hi=.95)
Mat('craghoof', ['#0c0a0e', '#18141a', '#2b2429', '#463b3e', '#6e5f5a'], gloss=.25, lo=.2, hi=1.1)
Mat('crageye', ['#1a2c34', '#4aa0ac', '#b8f0e4', '#ffffff'], glow=True, n=4, lo=.2, hi=.8)
Mat('cragpit', ['#0a080c', '#100d12', '#1b161b', '#2b2428'], n=3, lo=.5, hi=.9)
Mat('cragsnow', ['#3a4658', '#8295a8', '#b4c6d0', '#dce8e8', '#fbfdf8'], n=6, lo=.15, hi=.95)
SEAM, GALE, SNOW = NAMES['cragseam'], NAMES['gale'], NAMES['cragsnow']
def wind(t, on): return lambda q: (np.where(np.abs(np.modf(q['u'] * 11)[0] - .5) > .40, .25 + .6 * on * (.5 + .5 * np.sin(q['u'] * 14 - 2 * np.pi * t * 1.0)), q['L'] - .10 * (np.modf(q['u'] * 11)[0] > .5) + .05 * np.sin(q['v'] * 25)), np.where((np.abs(np.modf(q['u'] * 11)[0] - .5) > .40) & (q['u'] < .93), np.where((np.sin(q['u'] * 14 - 2 * np.pi * t) > 1 - 1.5 * on), GALE, SEAM), -1))
def horns(b, h, off, t, on, big=1.):
    """Two turns of layered stone, out from the temple, back, down, forward and out."""
    for s in (-1, 1):
        A = np.linspace(0, 1, 26); P = []
        for a in A: f = 1.30 + a * 6.9; r = 6.6 * (1 - .50 * a) * big; P.append(h(s * (2.0 + 8.6 * a ** .85) * (.4 + .6 * big), 1.4 + np.sin(f) * r - 1.2 * a, -4.2 + np.cos(f) * r))
        P = [h(s * 1.2, .8, .4), h(s * 1.9, 3.0, -.6)] + P; A = np.r_[-.08, -.04, A]; R = np.interp(A, [-.08, 0, .12, .6, 1], [1.4, 2.5, 2.9, 2.1, .25]) * big; b.loft(P, R, R * .92, 'cragrock', n=60, m=18, sq=2.8, tex=wind(t + (.5 if s < 0 else 0), on), up=(1, .02, 0), group=f'horn{s}', bias=.04)
def crageram(pose='idle', t=0.):
    b = Body(); w = 2 * np.pi * t; k = int(t * 4 + .01); s1 = np.sin(w); idle, walk = pose == 'idle', pose == 'walk'; br = s1 * idle; at = k if pose == 'attack' else -1
    if pose == 'sleep' or (pose == 'faint' and k == 3): return mountain(t if pose == 'sleep' else 0, pose == 'sleep')
    sink = {'faint': [2, 8, 13, 13][k], 'hurt': 2.0}.get(pose, {0: 1.0, 1: -1.0, 2: 2.6, 3: 1.0}.get(at, 0)); lean = {0: -2.4, 1: -3.4, 2: 8.0, 3: 4.0}.get(at, -2.6 if pose == 'hurt' else 0); rear = {0: 1.0, 1: 8.0, 2: -3.0, 3: -1.0}.get(at, 0); Y = 23.0 - sink - np.cos(2 * w) * .6 * walk + br * .25; sw = .7 * s1 * walk; streak = 2.4 if at == 2 else 1.4 * walk
    C = [[0, Y - .4 - rear * .3, -13.6], [sw, Y + .8 - rear * .3, -9.6], [0, Y + .4, -2.0], [0, Y + .8 + rear * .5, 5.4 + lean * .4], [0, Y + 1.8 + rear, 10.6 + lean * .7]]; b.loft(C, [3.4, 7.4, 8.2, 8.8, 6.4], [4.0, 7.4, 8.0, 9.6, 7.4], 'cragwool', n=30, m=30, group='wool', bias=-.05)
    SP = spline([V(*c) for c in C], 30); rng = np.random.default_rng(4)
    for i in range(7):                                         # the fleece: heavy banks of cloud, blown back when it runs
        u = i / 6; q = SP[int(1 + u * 27)]; wd, hg = np.interp(u, [0, .2, .5, .8, 1], [4.6, 7.4, 8.2, 8.8, 7.2]), np.interp(u, [0, .2, .5, .8, 1], [4.6, 7.2, 7.8, 9.2, 8.0])
        for j in range(-3, 4):
            a = j * .62 + (i % 2) * .31
            if abs(a) > 2.1: continue
            r = rng.uniform(2.9, 4.0); c = q + V(np.sin(a) * wd, np.cos(a) * hg, 0); pebble_ = b.ball(c - [0, 0, streak * .4], [r, r * .92, r * (1.1 + .25 * streak)], 'cragwool', group=f'bank{i % 3}{j % 2}', bias=(rng.random() - .5) * .10)
    for i in range(9): a = (i - 4) * .30; q = SP[25] + V(np.sin(a) * 6.2, -4.6 - np.cos(a) * 1.0, np.cos(a) * 4.0); lock(b, q, q + V(np.sin(a) * 1.4 + .5 * np.sin(w + i) * (idle or walk), -7.6 + 1.4 * abs(a) , -streak * 1.2), 2.1, 'cragwool', group=f'beard{i % 2}', out=(np.sin(a), .1, np.cos(a)), sag=.8, thick=.5, bias=-.05)
    nod = {0: .10, 1: .55, 2: .95, 3: .55}.get(at, .25 if pose == 'hurt' else .3 * (pose == 'faint')) + .04 * br + .06 * np.sin(2 * w) * walk; q0 = V(0, Y + 7.6 + rear * 1.1 - (4.4 if at == 2 else 0), 15.6 + lean); H = turned(q0 - [0, 1, 3], nod, .10 * s1 * idle); h = lambda x, y, z: H(*(q0 + V(x, y, z) * 1.12)); off = lambda *o: h(*o) - h(0, 0, 0)
    b.loft([V(*C[-1]), (V(*C[-1]) + h(0, 0, -2)) / 2 + [0, 1, 0], h(0, 0, -1.5)], [6.4, 5.4, 4.2], [7.4, 6.0, 4.6], 'cragwool', n=12, m=24, up=(0, .7, -.7), group='wool')
    b.loft([h(0, .3, -2.8), h(0, .8, -.4), h(0, .3, 2.6), h(0, -1.4, 5.8), h(0, -2.6, 8.0), h(0, -3.0, 9.0)], [2.8, 3.9, 3.4, 2.6, 2.1, 1.2], [2.8, 3.8, 3.4, 2.6, 2.0, 1.1], 'craghide', n=28, m=26, sq=2.3, group='head'); b.loft([h(0, -2.4, 2.0), h(0, -4.0, 5.2), h(0, -4.5, 7.6)], [2.5, 1.8, 1.1], [1.5, 1.2, .8], 'craghide', n=10, m=14, bias=-.08)
    for i in range(5): a = (i - 2) * .62; b.ball(h(np.sin(a) * 2.7, 3.2 + np.cos(a) * .5, .2 + np.cos(a) * 1.1), [1.7, 1.5, 1.6], 'cragwool', group='poll', bias=.02 * (-1) ** i)
    for s in (-1, 1):
        eye(b, h(s * 2.85, .6, 3.0), 1.05, off(s * .85, .1, .55), 'crageye', 'cragpit', pupil=None, lid='craghide', tilt=-s * .30, shut=.55 if pose == 'hurt' else 1. if pose == 'faint' and k > 0 else .15); b.loft([h(s * 1.2, 2.4, 3.6), h(s * 3.2, 2.2, 3.2), h(s * 4.0, 1.0, 1.4)], [.6, .85, .4], [.5, .7, .4], 'craghide', n=9, m=10, bias=.06, group='head'); b.ball(h(s * .95, -2.4, 8.6), [.45, .4, .5], 'cragpit')
        fl = .4 * np.sin(w + 1) * idle; b.loft([h(s * 3.4, .4, -.6), h(s * 6.0, -1.0 + fl, -.4), h(s * 7.6, -2.8 + fl, .2)], [.9, 1.3, .2], [.5, .6, .15], 'craghide', n=10, m=12, up=(0, .4, 1), bias=.03)
        for front in (True, False):
            st, lf, fold = gait(t, PHASE[front, s], 5.0, 3.4) if walk else ({(True, 1): 1.5, (True, -1): -1.2, (False, 1): -1.4, (False, -1): 1.4}[front, s], 0., 0.)
            if at == 1 and front: st, lf, fold = 4.0 + s, 11.0 + s, .8
            if at == 2: st, lf, fold = (6.5 + s if front else -5.0 + s), (2.5 if front else 0), .3
            z0 = 8.2 if front else -9.4; foot = V(s * 4.6, lf, z0 + st + lean * .5 * front); hp = V(s * (4.8 if front else 4.6), Y - 1.0 + (rear * .6 if front else -rear * .3), z0 + lean * .6 * front)
            if pose == 'faint' and k > 0: foot = V(s * 6.8, 0, z0 + (4 if front else 3))
            (foreleg if front else hindleg)(b, hp, foot + [0, 2.2, 0], 2.0 if front else 1.9, 'cragwool', 'craghide', fold, group='wool'); f = foot
            for c in (-1, 1): b.loft([f + [c * .75, 3.0, -.4], f + [c * 1.0, 1.5, .5], f + [c * 1.15, .2, 1.5]], [1.15, 1.35, 1.1], [1.4, 1.7, 1.3], 'craghoof', n=9, m=12, up=(0, 1, .2))
            for i in range(5): a = i * 1.26; lock(b, f + [np.sin(a) * 1.3, 5.0, np.cos(a) * 1.3 - .3], f + [np.sin(a) * 2.2, 1.8, np.cos(a) * 2.2 - .4], 1.1, 'cragwool', out=(np.sin(a), 0, np.cos(a)), sag=.3, group=f'fet{s}{front}')
    horns(b, h, off, t, {'attack': [.5, .8, 1.0, .7][k], 'hurt': .15, 'faint': .1}.get(pose, .42 + .2 * s1), 1.18)
    tl = .8 * np.sin(2 * w) * idle; lock(b, [0, Y + 2, -14.4], [tl, Y - 5, -17.4], 2.3, 'cragwool', out=(0, .3, -1), sag=1.0, thick=.7)
    return b
def mountain(t, sleeping):
    """Asleep: the fleece has gone to rock, there is snow on the top, and a cloud goes round it."""
    b = Body(); w = 2 * np.pi * t; g = .25 * np.sin(w)
    def cliff(q): y = q['p'][:, 1]; line_ = 18.5 + 2.6 * np.sin(np.arctan2(q['p'][:, 0], q['p'][:, 2]) * 5) + 1.4 * np.sin(np.arctan2(q['p'][:, 0], q['p'][:, 2]) * 11 + 1); sn = (y > line_) & (q['n'][:, 1] > .10); return q['L'] - .05 * smooth(np.abs(np.modf(y * .24 + .15 * np.sin(q['p'][:, 0] * .5))[0] - .5), .38, .48) + .10 * sn, np.where(sn, SNOW, -1)
    def peak(c, r, h, seed, lean=(0, 0)):
        rng = np.random.default_rng(seed); nA = 49; A = np.linspace(0, 2 * np.pi, nA); rad = 1 + .16 * np.sin(A * 3 + rng.uniform(0, 6)) + .12 * np.sin(A * 5 + rng.uniform(0, 6)); prof = [(1.06, 0), (.92, .16), (.80, .24), (.62, .46), (.50, .54), (.30, .78), (.16, .90), (.01, 1.0)]; P = np.array([[[c[0] + np.sin(a) * r * p * (1 + (q - 1) * (1 - y * .4)) + lean[0] * y, y * h, c[1] + np.cos(a) * r * p * (1 + (q - 1) * (1 - y * .4)) + lean[1] * y] for a, q in zip(A, rad)] for p, y in [(np.interp(u, np.linspace(0, 1, 8), [x[0] for x in prof]), np.interp(u, np.linspace(0, 1, 8), [x[1] for x in prof])) for u in np.linspace(0, 1, 40)]]); b.grid(P[:, ::-1], 'cragrock', tex=cliff, group=f'pk{seed}')
    peak((0, -3), 14.5, 32 + g, 3, (0, -2)); peak((-8.4, -5), 9.6, 23 + g, 5, (-1, 0)); peak((8.8, -6), 9.0, 20 + g, 9, (1, 0)); peak((1, -13), 8.6, 16, 12)
    for i, (x, z, r) in enumerate(((-12, 4, 3.4), (12.4, 3, 3.8), (-9, 8.6, 2.6), (9.8, 8.4, 2.4), (-15, -4, 3.0), (15, -5, 2.8))): pebble(b, [x, r * .6, z], [r, r * .8, r], 'cragrock', seed=i + 20, flat=.22)
    q0 = V(0, 6.2 + g * .4, 11.0); H = turned(q0, .30); h = lambda x, y, z: H(*(q0 + V(x, y, z) * 1.05)); off = lambda *o: h(*o) - h(0, 0, 0)
    b.loft([h(0, .3, -3.2), h(0, .8, -.4), h(0, .3, 2.6), h(0, -1.4, 5.8), h(0, -2.6, 8.0), h(0, -3.0, 9.0)], [2.8, 3.9, 3.4, 2.6, 2.1, 1.2], [2.8, 3.8, 3.4, 2.6, 2.0, 1.1], 'craghide', n=28, m=26, sq=2.3, group='head')
    for i in range(5): a = (i - 2) * .62; b.ball(h(np.sin(a) * 2.7, 3.2 + np.cos(a) * .5, .2 + np.cos(a) * 1.1), [1.7, 1.5, 1.6], 'cragwool', group='poll')
    for s in (-1, 1): eye(b, h(s * 2.85, .6, 3.0), 1.05, off(s * .85, .1, .55), 'crageye', 'cragpit', lid='craghide', tilt=-s * .2, shut=1.); b.ball(h(s * .95, -2.4, 8.6), [.45, .4, .5], 'cragpit')
    horns(b, h, off, t, .14, 1.12)
    if sleeping:
        a0 = 2 * np.pi * t * .5 + .5
        for j, y in ((0, 22.5), (1, 15.5)):
            for i, r in enumerate((1.5, 2.3, 2.7, 2.1, 1.4)): a = a0 * (1 if j == 0 else -1) + (i - 2) * (.20 if j == 0 else .15) + j * 2.6; R = 11.0 + j * 5.0; b.ball([np.sin(a) * R, y + .5 * (r - 1.4), -3 + np.cos(a) * R], [r * 1.25, r * .85, r * 1.1], 'cragsnow', group=f'cloud{j}', bias=.05)
    return b
