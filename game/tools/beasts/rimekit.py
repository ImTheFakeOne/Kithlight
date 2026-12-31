"""Rimekit: a lynx cub of the high ice, with hoar frost standing in its coat."""
from anatomy import *
Mat('rime', ['#141a2c', '#28364e', '#3d5470', '#587794', '#7e9db3', '#a9c3cf', '#d3e4e6', '#f2f9f4'], lo=.24, hi=1.22)
Mat('rimebelly', ['#1b2236', '#3c4c66', '#64809a', '#93aebd', '#c0d5da', '#e2eeec', '#fafcf6'], lo=.22, hi=1.10)
Mat('rimedeep', ['#0d1326', '#16243f', '#1f3a5c', '#2c577c', '#4a7f9f', '#7fb0c0'], lo=.22, hi=1.06)
Mat('ice', ['#17304c', '#2f6488', '#56a0bd', '#92d0dc', '#cdf0f0', '#ffffff'], gloss=.45, lo=.18, hi=.95, tight=.94)
Mat('rimeeye', ['#0d1c30', '#2f8fae', '#79dbe6', '#d8fff8'], glow=True, n=4, lo=.2, hi=.8)
Mat('rimepit', ['#090d1a', '#0c1222', '#141c30', '#1e2a42'], n=3, lo=.5, hi=.9)
BELLY, DEEP = NAMES['rimebelly'], NAMES['rimedeep']
def coat(q):
    """Grey blue above, white below, a few soft rosettes on flank and rump."""
    p = q['p']; L = fur(20, 6, .035)(q); a, z = np.arctan2(np.abs(p[:, 0]), p[:, 1] - 11.5) * 5, p[:, 2]; low = (np.abs(q['v'] - .5) > .325 + .02 * np.sin(z * 1.3)); d = np.full(len(z), -9.)
    for x, y, r in ((3.2, -7.2, 1.35), (6.2, -5.0, 1.3), (3.0, -2.8, 1.35), (6.4, -.6, 1.25), (3.0, 1.6, 1.2), (6.2, 3.6, 1.1)): d = np.maximum(d, r - np.hypot(a - x, (z - y) * .9))
    return L - .36 * smooth(d, -.35, .25) + .26 * smooth(d, .45, .9), np.where(low, BELLY, -1)
def rimekit(pose='idle', t=0.):
    b = Body(); w = 2 * np.pi * t; idle, walk = pose == 'idle', pose == 'walk'; br = np.sin(w) * idle; k = int(t * 4 + .01); lie = pose == 'sleep'; at = k if pose == 'attack' else -1
    low = {'sleep': 7.8, 'faint': [1, 4, 6.6, 7.2][k]}.get(pose, 0) if pose in ('sleep', 'faint') else {0: 2.2, 1: 3.2, 2: .4, 3: .8}.get(at, 0) + (1.4 if pose == 'hurt' else 0); dip = -np.cos(2 * w) * .45 * walk; Y = 12.6 + dip - low + br * .15 + (.25 * np.sin(w) if lie else 0); sway = np.sin(w) * .35 * walk
    lean = {0: -.9, 1: -1.6, 2: 2.2, 3: 1.0}.get(at, -1.4 if pose == 'hurt' else 0); fz = lean * .5
    b.loft([[0, Y - .4, -10.4], [sway, Y + .4, -8], [sway, Y + .2, -3.5], [0, Y + .1, 1.5 + fz], [0, Y + .6, 5.6 + fz], [0, Y + 1.0, 8.4 + fz]], [1.8, 4.3, 4.2, 4.5 + br * .12, 4.2, 2.6], [2.2, 5.0, 4.5, 5.2, 5.2, 3.6], 'rime', n=34, m=32, tex=coat, group='trunk')
    nod = -.30 + {0: .16, 1: .3, 2: -.22, 3: -.05}.get(at, .34 if pose == 'hurt' else 0) + .03 * br + .04 * np.sin(2 * w) * walk; hy = {'sleep': -4.6, 'faint': [-.6, -2.2, -4, -4.4][k]}.get(pose, 0) if pose in ('sleep', 'faint') else 0; look = .10 * np.sin(w) * idle + (.55 if lie else 0)
    H0 = V(0, Y + 7.0 + hy, 11.4 + fz * 1.6); R0 = turned(H0 - [0, 2.5, 2], nod, look, .10 if idle else 0); h = lambda x, y, z: R0(*(H0 + V(x, y, z) * 1.12))
    b.loft([[0, Y + 1.4, 5.4 + fz], (V(0, Y + 1.4, 5.4 + fz) + h(0, -.8, -2)) / 2 + [0, .6, .4], h(0, -.4, -1.2)], [4.0, 3.9, 3.9], [5.0, 4.5, 4.0], 'rime', n=14, m=24, up=(0, .7, -.7), tex=fur(16, 4, .04), group='trunk')
    # skull, muzzle, chin
    def mask(q): a = np.abs(q['v'] - .5); st = np.maximum(near(a * 30, q['u'] * 12, [(1.2, 1.5), (1.5, 3.6), (.9, 5.6)], .55, .15), near(a * 30, q['u'] * 12, [(4.2, 1.8), (4.6, 3.6)], .5, .15)); return q['L'] + .03 - .24 * smooth(st, -.2, .3), np.where((q['u'] > .64) | (a > .30), BELLY, -1)
    b.loft([h(0, .3, -4.3), h(0, .9, -2.4), h(0, 1.0, .2), h(0, .2, 2.5), h(0, -.9, 3.9), h(0, -1.3, 4.8)], [2.6, 4.6, 5.0, 3.9, 2.1, 1.1], [2.2, 3.9, 4.0, 3.1, 1.7, 1.0], 'rime', n=30, m=30, tex=mask, group='head')
    for s in (-1, 1): b.ball(h(s * .98, -1.7, 3.9), [1.22, 1.02, 1.25], 'rimebelly', group='head', bias=.04)
    b.ball(h(0, -2.5, 3.2), [1.25, .85, 1.35], 'rimebelly', bias=-.06); b.loft([h(0, -.45, 4.5), h(0, -.70, 5.1), h(0, -1.3, 5.2)], [.95, .85, .2], [.45, .5, .2], 'rimepit', n=8, m=10, bias=.25)
    for s in (-1, 1):
        shut = 1. if lie or (pose == 'faint' and k > 0) else .45 if pose == 'hurt' else .15 if at >= 0 else 0
        eye(b, h(s * 2.3, .70, 3.05), 1.34, h(s * 2.3 + s * .40, .80, 4.05) - h(s * 2.3, .70, 3.05), 'rimeeye', 'rimepit', pupil=.30, lid='rime', tilt=-s * .18, shut=shut)
        b.loft([h(s * .9, 1.75, 2.9), h(s * 2.6, 2.15, 2.3), h(s * 4.2, 1.6, .7)], [.35, .5, .3], [.32, .42, .3], 'rime', n=10, m=10, group='head', bias=.10)     # brow
        b.loft([h(s * 1.45, .35, 3.55), h(s * 1.35, -.6, 4.05)], [.22, .12], None, 'rimedeep', n=5, m=7, bias=-.05)                                                                          # the dark line from eye to nose
        for y0, x1, y1, z1, wd in ((-.2, 7.0, -1.2, -1.2, 1.5), (-1.2, 6.4, -3.4, -.8, 1.7), (-2.0, 4.6, -4.9, .2, 1.6)): lock(b, h(s * 3.0, y0 + .8, .4), h(s * x1, y1, z1), wd, 'rimebelly', group=f'ruff{s}', out=h(s * .8, 0, .7) - h(0, 0, 0), sag=.35, bias=-.02)   # whiskered cheeks
        fl = .25 * np.sin(w + 1.2) * idle; back = .9 if pose in ('hurt', 'attack') else 1.6 if lie else 0
        ear = [h(s * 3.0, 2.8, -.7), h(s * 4.1, 4.9 - back * .5, -.9 - back), h(s * (4.9 + fl + back * .4), 7.0 - back, -1.3 - back * 1.4)]; b.loft(ear, [2.3, 1.75, .25], [1.0, .75, .2], 'rime', n=14, m=16, up=(0, .2, 1), bias=-.04)
        fw = h(0, 0, 1) - h(0, 0, 0); b.loft([ear[0] + fw * .75 + [0, .5, 0], ear[1] + fw * .62, ear[2] + fw * .1 - [0, .9, 0]], [1.5, 1.15, .12], [.35, .3, .1], 'rimedeep', n=10, m=10, bias=-.03)
        b.horn([ear[2] - [0, 1.2, 0], ear[2] + [s * .25, .6, -.2], ear[2] + [s * (.9 + fl), 2.0, -.7]], [.55, .42, .08], 'rimedeep', n=9, m=9, bias=.02)
    # legs: long hind legs, broad snow paws
    for s in (-1, 1):
        for front in (True, False):
            st, lf, fold = gait(t, PHASE[front, s], 3.6, 2.4) if walk else ({(True, 1): .9, (True, -1): -.7, (False, 1): -.9, (False, -1): 1.0}[front, s], 0., 0.)
            if at in (2, 3) and front: st, lf, fold = 3.6 + (s > 0), 3.4 - (at == 3) * 2.6, .6
            if at in (0, 1): st += -.6 if front else .8
            z0 = 6.2 if front else -7.2; x = 3.1 if front else 3.3; foot = V(s * x, lf, z0 + st + (fz if front else 0))
            if lie or (pose == 'faint' and k > 0): foot = V(s * (x + .6), 0, (8.6 if front else -3.4) + s * .6)
            hp = V(s * (3.0 if front else 2.7), Y + (.4 if front else 1.0), z0 - (.4 if front else 0) + (fz if front else 0)); (foreleg if front else hindleg)(b, hp, foot, 1.62 if front else 1.45, 'rime', 'rime', fold, tex=fur(9, 3, .03))
            paw(b, foot, (s * .12, 0, 1), 2.15 if front else 2.0, 'rimedeep', 'ice', group=f'p{s}{front}', wide=1.05, bias=.06)
            if lie and not front: b.loft([hp + [s * .8, 1.4, -.8], V(s * 4.4, 3.6, -5.8), V(s * 4.5, 2.2, -2.6)], [1.8, 2.6, 1.6], [3.0, 3.5, 2.0], 'rime', n=16, m=18, up=(0, 0, 1), group=f'hn{s}', bias=.02)
    # tail: thick as a cat's of the snows, frost at the end
    c1, c2 = .8 * np.sin(w) * (idle or walk), 1.3 * np.sin(w - .9) * (idle or walk); up = 0 if not lie else -1
    T = [[0, Y + 1.6, -9.2], [c1 * .4, Y + 2.2, -13.0], [c1, Y + 5.2, -15.8], [c2, Y + 9.4, -16.2], [c2 * 1.2, Y + 12.4, -14.4]] if not (lie or pose == 'faint') else [[0, Y + .6, -9.2], [2.6, 2.8, -12.2], [6.8, 2.2, -10.0], [9.2, 2.2, -4.4], [9.0, 2.2, 1.4]]
    if pose == 'hurt' or at in (0, 1): T = [[0, Y + 1.2, -9.2], [0, Y - .6, -13], [c1, Y - 3, -16], [0, Y - 3.4, -19.4], [0, Y - 1.8, -21.8]]
    def rings(q): r = np.modf(q['u'] * 5.2)[0]; return q['L'] - .20 * smooth(np.abs(r - .5) * -1, -.20, -.10) * (q['u'] < .72) * (q['u'] > .12) + .03, np.where(q['u'] > .76, BELLY, -1)
    b.loft(T, [1.7, 1.9, 2.15, 2.45, .9], None, 'rime', n=34, m=18, up=(1, 0, 0), tex=rings, bias=.02)
    # hoar: the guard hairs along the back stand up as needles of ice
    for i, (z, ln, x) in enumerate(((7.0, 3.0, .7), (5.0, 3.9, -.6), (2.8, 3.4, .6), (.6, 2.9, -.5), (-1.8, 2.5, .5), (-4.2, 2.0, -.4))):
        y = Y + np.interp(z, [-8, -3.5, 1.5, 5.6, 8.4], [5.2, 4.6, 5.2, 5.7, 5.6]); b.horn([[x * .6, y - .8, z + fz * .5], [x, y + ln * .45, z - .7], [x * 1.5, y + ln, z - 2.0]], [.80, .55, .06], 'ice', n=8, m=6, bias=.02)
    for s, x, y, z, l in ((-1, 1.5, 4.0, .6, 2.2), (1, .5, 4.5, .9, 2.7), (1, 1.9, 3.9, .2, 1.8)): q = h(s * x, y, z); b.horn([q - [0, .5, 0], q + [s * .25, l * .5, -.3], q + [s * .5, l, -1.0]], [.55, .4, .06], 'ice', n=7, m=6)
    return b
