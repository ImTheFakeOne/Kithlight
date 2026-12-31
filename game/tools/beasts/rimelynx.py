"""Rimelynx: the cub grown lean and wary. A tall ice lynx that carries its head below its shoulders; a mane of ice blades, and snow that falls upward round its paws."""
from rimekit import *
def pelt(q):
    """Grey blue, a pale belly, long broken stripes that run to rosettes on the flank."""
    p = q['p']; L = fur(26, 7, .04)(q); a, z = np.arctan2(np.abs(p[:, 0]), p[:, 1] - 23.0) * 6.2, p[:, 2]; low = np.abs(q['v'] - .5) > .345 + .02 * np.sin(z * .9); d = np.full(len(z), -9.)
    for x, y, r in ((3.4, -13.0, 1.5), (7.4, -10.6, 1.6), (3.6, -8.0, 1.5), (7.8, -5.4, 1.45), (3.6, -3.0, 1.5), (7.6, -.6, 1.4), (3.8, 2.2, 1.35), (7.4, 4.4, 1.3)): d = np.maximum(d, r - np.hypot(a - x, (z - y) * .72))
    return L - .40 * smooth(d, -.4, .3) + .26 * smooth(d, .55, 1.0), np.where(low, BELLY, -1)
def rimelynx(pose='idle', t=0.):
    b = Body(); w = 2 * np.pi * t; idle, walk = pose == 'idle', pose == 'walk'; br = np.sin(w) * idle; k = int(t * 4 + .01); at = k if pose == 'attack' else -1; lie = pose == 'sleep' or (pose == 'faint' and k > 0)
    low = {'sleep': 14.6, 'faint': [3, 9, 13.8, 15][k], 'hurt': 3.0}.get(pose, {0: 5.5, 1: 7.0, 2: -1.0, 3: 1.6}.get(at, 0)); lean = {0: -2.4, 1: -4.4, 2: 7.0, 3: 3.4}.get(at, -3.0 if pose == 'hurt' else 0); dip = -np.cos(2 * w) * .7 * walk; Y = 23.4 + dip - low + br * .2 + (.35 * np.sin(w) if lie else 0); sw = np.sin(w) * .6 * walk; fz = lean * .5; pit = {2: 3.0, 3: 1.2}.get(at, 0)
    b.loft([[0, Y - .6 - pit * .5, -16.5], [sw, Y + .9 - pit * .5, -13.4], [sw * .6, Y - .2, -6.0], [0, Y - .8, 1.0 + fz], [0, Y - .2 + pit * .5, 7.2 + fz], [0, Y + 1.0 + pit, 12.2 + fz]], [2.2, 5.0, 4.3, 5.2 + br * .15, 5.3, 3.4], [2.8, 6.4, 5.2, 7.4 + br * .1, 7.8, 5.0], 'rime', n=40, m=34, tex=pelt, group='trunk')
    nod = -.16 + {0: .06, 1: .1, 2: -.18, 3: 0.}.get(at, .28 if pose == 'hurt' else 0) + .03 * br + .05 * np.sin(2 * w) * walk; look = .13 * np.sin(w) * idle + (.6 if lie else 0); hy = (-3.2 if lie else 0) + pit; H0 = V(0, Y + 5.0 + hy, 20.0 + fz * 1.7); R0 = turned(H0 - [0, 2.5, 3], nod, look, .05 * idle); h = lambda x, y, z: R0(*(H0 + V(x, y, z) * 1.24)); fw = h(0, 0, 1) - h(0, 0, 0)
    b.loft([[0, Y + .8 + pit * .6, 9.0 + fz], (V(0, Y + 1.6 + pit, 11.0 + fz) + h(0, -.6, -3.4)) / 2 + [0, 1.2, 0], h(0, -.2, -1.6)], [4.8, 4.6, 4.3], [6.8, 5.6, 4.7], 'rime', n=18, m=26, up=(0, .75, -.6), tex=fur(18, 5, .05), group='trunk')
    # a longer skull than the cub's: flat brow, deep jaw, teeth
    gape = {1: .6, 2: 1.7, 3: .8}.get(at, .5 if pose == 'hurt' else 0)
    def mask(q): a = np.abs(q['v'] - .5); st = np.maximum(near(a * 30, q['u'] * 12, [(1.0, 1.2), (1.6, 3.6), (.8, 6.2)], .6, .15), near(a * 30, q['u'] * 12, [(4.0, 1.6), (4.8, 3.8), (5.6, 5.0)], .55, .15)); return q['L'] + .02 - .34 * smooth(st, -.2, .3), np.where((q['u'] > .72) | (a > .31), BELLY, -1)
    b.loft([h(0, .2, -4.2), h(0, .8, -2.2), h(0, .7, .6), h(0, .1, 2.8), h(0, -.7, 4.5), h(0, -1.1, 5.6)], [2.4, 4.1, 4.5, 3.4, 2.2, 1.2], [2.2, 3.5, 3.5, 2.9, 1.8, 1.0], 'rime', n=30, m=30, tex=mask, group='head')
    for s in (-1, 1): b.ball(h(s * 1.0, -1.55, 4.6), [1.45, 1.10, 1.6], 'rimebelly', group='head', bias=.02)
    if gape: b.ball(h(0, -2.4, 3.8), [1.6, .5 + gape * .45, 2.2], 'rimepit')
    b.loft([h(0, -2.2, .8), h(0, -2.8 - gape, 3.2), h(0, -2.6 - gape * 1.2, 4.7)], [2.4, 1.7, .8], [1.2, .85, .5], 'rimebelly', n=12, m=14, bias=-.08); b.loft([h(0, -.25, 5.2), h(0, -.50, 5.9), h(0, -1.15, 6.0)], [1.0, .9, .2], [.5, .55, .2], 'rimepit', n=8, m=10, bias=.2)
    for s in (-1, 1):
        b.horn([h(s * .95, -1.9, 4.9), h(s * 1.0, -2.9, 5.15), h(s * .9, -4.0, 4.7)], .42, 'ice', n=8, m=7, bias=.1)
        shut = 1. if lie else .45 if pose == 'hurt' else .1; eye(b, h(s * 2.25, .75, 3.25), 1.35, h(s * 2.25 + s * .45, .85, 4.2) - h(s * 2.25, .75, 3.25), 'rimeeye', 'rimepit', pupil=.26, lid='rime', tilt=-s * .34, shut=shut)
        b.loft([h(s * .6, 1.35, 4.2), h(s * 2.4, 2.35, 3.1), h(s * 4.3, 2.5, .9)], [.45, .75, .35], [.42, .62, .35], 'rime', n=11, m=10, group='head', bias=.02); b.loft([h(s * 1.55, .3, 4.1), h(s * 1.4, -.8, 5.0)], [.26, .12], None, 'rimedeep', n=5, m=7, bias=-.1)
        for y0, x1, y1, z1, wd in ((.4, 6.6, .2, -2.8, 1.5), (-.6, 6.8, -2.4, -2.2, 1.7), (-1.6, 5.6, -5.0, -1.2, 1.7), (-2.4, 3.4, -6.6, .2, 1.5)): lock(b, h(s * 2.9, y0 + .6, .2), h(s * x1, y1, z1), wd * 1.15, 'rimebelly', group=f'ruff{s}', out=h(s * .8, 0, .7) - h(0, 0, 0), sag=.4, bias=-.05)
        fl = .3 * np.sin(w + 1.2) * idle; back = 2.0 if pose in ('hurt', 'attack') else 1.8 if lie else .5; ear = [h(s * 2.7, 2.7, -1.0), h(s * 3.7, 5.2 - back * .5, -1.6 - back), h(s * (4.3 + fl + back * .4), 7.8 - back, -2.3 - back * 1.4)]
        b.loft(ear, [2.3, 1.7, .25], [1.1, .8, .2], 'rime', n=14, m=16, up=(0, .2, 1), bias=-.06); b.loft([ear[0] + fw * .75 + [0, .6, 0], ear[1] + fw * .62, ear[2] + fw * .1 - [0, 1, 0]], [1.4, 1.0, .12], [.4, .3, .1], 'rimedeep', n=10, m=10, bias=-.05); b.horn([ear[2] - [0, 1.6, 0], ear[2] + [s * .4, 1.2, -.6], ear[2] + [s * (1.4 + fl), 4.2, -2.2]], [.75, .6, .08], 'rimedeep', n=10, m=9, bias=.02)
        for front in (True, False):
            st, lf, fold = gait(t, PHASE[front, s], 6.4, 3.8) if walk else ({(True, 1): 2.2, (True, -1): -1.4, (False, 1): -1.8, (False, -1): 1.8}[front, s], 0., 0.)
            if at in (2, 3) and front: st, lf, fold = 7.4 + 1.2 * (s > 0), 6.4 - (at == 3) * 5, .5
            if at in (0, 1): st += -1.0 if front else 2.0
            if at in (2, 3) and not front: st -= 3.0
            z0 = 10.4 if front else -12.4; foot = V(s * (3.4 if front else 3.6), lf, z0 + st + fz * front)
            if lie: foot = V(s * (4.8 if front else 5.6), 0, (16.5 + s if front else -7.0) + lean)
            hp = V(s * (3.4 if front else 3.0), Y + (1.6 + pit * .6 if front else .8 - pit * .4), z0 - (.4 if front else .2) + fz * front); (foreleg if front else hindleg)(b, hp, foot, 1.95 if front else 1.75, 'rime', 'rime', fold, tex=fur(9, 3, .03)); paw(b, foot, (s * .10, 0, 1), 2.7 if front else 2.5, 'rimedeep', 'ice', group=f'p{s}{front}', wide=1.05, bias=.05)
            if front: b.loft([hp + [-s * .4, 6.0 - lie * 1.5, -1.6], hp + [s * .6, 4.2, -.4], hp + [s * 1.0, .4, .2]], [1.2, 2.3, 2.0], [1.4, 2.6, 2.4], 'rime', n=12, m=14, up=(0, 0, 1), group='trunk', bias=.05)                   # the blade stands over the back
            if lie and not front: b.loft([hp + [s * 1.2, 2.2, -1.5], V(s * 5.6, 5.6, -10.4 + lean), V(s * 5.8, 3.4, -5.6 + lean)], [2.6, 3.6, 2.2], [4.6, 5.4, 3.0], 'rime', n=16, m=18, up=(0, 0, 1), group=f'hn{s}', bias=.02)
            for i in range(3):                                # snow, going up
                if lie or pose == 'hurt': continue
                u = (t + i / 3 + .17 * s + .4 * front) % 1; a = i * 2.1 + s + front; b.ball(foot + V(np.sin(a) * 3.6, 1.0 + u * 7.5, np.cos(a) * 2.6 - .5), (.62 - .42 * u) * (1.0 if walk or at >= 0 else .8), 'ice', bias=.25)
    # tail: long, low, a sickle of ice at the end
    c1, c2 = 1.3 * np.sin(w) * (idle or walk), 2.4 * np.sin(w - .9) * (idle or walk); T = [[0, Y + 1.6, -15.0], [c1 * .3, Y - 1.0, -20.0], [c1, Y - 5.2, -23.4], [c2, Y - 6.4, -27.8], [c2 * 1.3, Y - 3.4, -31.4]]
    if lie: T = [[0, Y + .6, -14.6], [4.0, 3.6, -18.4], [9.6, 2.8, -16.4], [13.0, 2.6, -9.0], [12.6, 2.6, -1.0]]
    if at in (0, 1, 2, 3) or pose == 'hurt': T = [[0, Y + 1.6, -15.0], [0, Y + 1.6, -20.6], [c1, Y + .6, -25.4], [1, Y + 2.0, -29.6], [2, Y + 5.0, -32.4]]
    def rings(q): r = np.modf(q['u'] * 7.2)[0]; return q['L'] - .26 * smooth(np.abs(r - .5) * -1, -.22, -.12) * (q['u'] < .80) * (q['u'] > .10) + .02, np.where(q['u'] > .82, DEEP, -1)
    b.loft(T, [2.0, 2.1, 2.2, 2.4, 1.2], None, 'rime', n=40, m=18, up=(1, 0, 0), tex=rings, bias=.02); e, d = V(*T[-1]), unit(V(*T[-1]) - V(*T[-2]))
    for a, l in ((0, 5.2), (.55, 3.8), (-.55, 3.6)): u = unit(d + V(a, .35, 0)); b.horn([e - d * .8, e + u * l * .5, e + u * l + V(0, l * .22, 0)], [.95, .7, .06], 'ice', n=10, m=7)
    # the mane: blades of ice, longest over the shoulders
    for i, (u, ln, x) in enumerate(((.0, 4.4, .9), (.14, 6.0, -.9), (.28, 7.4, 1.0), (.42, 8.0, -1.0), (.56, 6.8, .9), (.70, 5.2, -.8), (.84, 3.8, .7), (1.0, 2.8, -.6))):
        z = 15.5 - u * 25.0 + fz * (1 - u); y = np.interp(z - fz * (1 - u), [-13.4, -6, 1, 7.2, 12.2, 16], [Y + 7.2, Y + 4.9, Y + 6.5, Y + 7.6 + pit * .5, Y + 6.8 + pit, Y + 7.4 + pit]) - lie * .4; b.horn([[x * .5, y - 1.2, z + .6], [x, y + ln * .42, z - ln * .22], [x * 1.7, y + ln * .84, z - ln * .72]], [1.05, .72, .06], 'ice', n=10, m=6, bias=-.02)
        if u < .5:
            for s in (-1, 1): b.horn([[s * 2.6, y - 2.4, z - .4], [s * 4.4, y + ln * .18, z - ln * .36], [s * 5.6, y + ln * .38, z - ln * .84]], [.9, .6, .06], 'ice', n=9, m=6, bias=-.06)
    return b
