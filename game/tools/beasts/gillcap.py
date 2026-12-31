"""Gillcap: a squat toad with a toadstool grown out of its back, venom in the warts of both."""
from anatomy import *
Mat('cap', ['#150c1e', '#2b1836', '#472751', '#683a6e', '#8c5689', '#b57ea6', '#dcb2c6'], gloss=.26, lo=.24, hi=1.18, tight=.96)
Mat('toad', ['#14141d', '#2a2933', '#454649', '#66685c', '#8d8c72', '#b5b18d', '#dcd8b2'], gloss=.12, lo=.22, hi=1.14, tight=.96)
Mat('toadbelly', ['#1f1a24', '#4b4248', '#7a7068', '#aca28b', '#d6ceb0', '#f2ecd4'], lo=.20, hi=1.06)
Mat('gills', ['#1c1420', '#41313f', '#6d5660', '#9c8280', '#c8b29e', '#e8dabe'], lo=.10, hi=.80)
Mat('venom', ['#16260f', '#35591b', '#66932a', '#a0c840', '#d8ec78', '#f8fcc0'], gloss=.30, lo=.14, hi=1.0, tight=.95)
Mat('toadeye', ['#1c2a0c', '#7ea022', '#d0e050', '#f8ffb0'], glow=True, n=4, lo=.2, hi=.8)
Mat('toadpit', ['#0a0810', '#100d16', '#1b1620', '#2c2430'], n=3, lo=.5, hi=.9)
VEN, GILL, TB, TP = NAMES['venom'], NAMES['gills'], NAMES['toadbelly'], NAMES['toadpit']
def gillcap(pose='idle', t=0.):
    b = Body(); w = 2 * np.pi * t; k = int(t * 4 + .01); idle, walk = pose == 'idle', pose == 'walk'; br = np.sin(w) * (idle or pose == 'sleep'); at = k if pose == 'attack' else -1; out_ = pose in ('sleep', 'faint')
    sink = {'sleep': 1.5, 'faint': [.6, 1.6, 2.2, 2.4][k], 'hurt': .9}.get(pose, {0: .8, 1: 1.6, 2: -1.6, 3: 0}.get(at, 0)); lean = {0: -.8, 1: -1.8, 2: 4.0, 3: 1.6}.get(at, -1.6 if pose == 'hurt' else 0); lift = {2: 2.4}.get(at, 0)
    Y = 5.7 - sink * .8 + lift + abs(np.sin(w)) * .5 * walk + br * .12; sw = .5 * np.sin(w) * walk
    def skin(q): a = np.abs(q['v'] - .5); return q['L'], np.where(a > .33, TB, -1)
    b.loft([[0, Y - .9, -8.6], [-sw, Y + .2, -6.0], [0, Y + .9, -1.6], [sw, Y + .9, 2.6 + lean * .4], [sw, Y + .8, 6.0 + lean * .8]], [2.0, 5.6, 7.2 + br * .15, 6.6, 5.4], [1.8, 4.4, 5.3 + br * .1, 4.9, 4.0], 'toad', n=28, m=30, tex=skin, group='trunk', sq=2.2)
    # head: as wide as the body, a long mouth, the eyes on top of it
    nod = {0: -.1, 1: -.25, 2: -.1, 3: .1}.get(at, .18 if pose == 'hurt' or out_ else 0) - .12; q0 = V(sw, Y + 1.6 - sink * .2, 7.2 + lean); H = turned(q0 - [0, 1, 2], nod, .07 * np.sin(w) * idle); h = lambda x, y, z: H(*(q0 + V(x, y, z))); gape = {1: .4, 2: 1.8, 3: .7}.get(at, 0)
    def mouth(q): a = np.abs(q['v'] - .5); return q['L'] + .02 - .42 * smooth(-np.abs(a - .315), -.030, -.012) * (q['u'] > .22), np.where(a > .335, TB, -1)
    b.loft([h(0, 0, -2.4), h(0, .4, .2), h(0, .2, 2.6), h(0, -.4, 4.5), h(0, -.8, 5.3)], [5.4, 6.1, 5.4, 3.4, 1.2], [3.8, 3.8, 3.1, 2.2, 1.0], 'toad', n=26, m=32, tex=mouth, group='trunk', sq=2.3)
    if gape: b.loft([h(0, -1.2, 1.4), h(0, -1.6 - gape * .3, 3.6), h(0, -1.2 - gape * .2, 5.2)], [4.4, 3.6, 1.4], [gape * .5, gape * .6, gape * .3], 'toadpit', n=10, m=18); b.loft([h(0, -2.0 - gape, 0), h(0, -2.3 - gape * 1.2, 3.0), h(0, -1.7 - gape, 5.0)], [4.8, 3.8, 1.2], [1.1, .9, .5], 'toadbelly', n=12, m=20)
    puff = 1 + (.22 * max(0, br) if idle else 0) + (.5 if at in (0, 1) else 0); b.ball(h(0, -2.5, 1.5), [4.2 * puff, 2.1 * puff, 2.9 * puff], 'toadbelly', bias=-.02, group='throat')
    for s in (-1, 1):
        shut = 1. if out_ and (pose == 'sleep' or k > 0) else .5 if pose == 'hurt' else 0
        b.ball(h(s * 3.7, 3.0, 1.5), [1.9, 1.9, 1.9], 'toad', group=f'orb{s}', bias=.05); eye(b, h(s * 4.45, 3.15, 2.75), 1.30, (s * .72, .16, .75), 'toadeye', 'toadpit', lid='toad', shut=shut)
        if shut < .7: q, o = h(s * 4.45, 3.15, 2.75), unit(V(s * .72, .16, .75)); a = unit(np.cross([0, 1, 0], o)); b.loft([q + o * 1.0 + a * x for x in (-.85, 0, .85)], [.1, .36, .1], [.1, .34, .1], 'toadpit', n=7, m=8)      # the pupil lies flat
        b.loft([h(s * 2.4, 4.1, 3.2), h(s * 4.2, 4.65, 2.6), h(s * 5.6, 3.9, 1.2)], [.45, .65, .35], [.4, .5, .3], 'toad', n=9, m=10, bias=.12, group=f'orb{s}')
        b.ball(h(s * 1.0, .9, 4.9), [.32, .28, .3], 'toadpit'); b.ball(h(s * 4.9, 1.9, -1.8), [1.3, 1.5, 2.7], 'venom', bias=-.24)                                                                                    # nostril, venom gland
        for x, y, z, r in ((6.4, Y + 2.2, -1.4, .95), (6.0, Y + 1.0, 1.6, .75), (5.6, Y + 2.6, -4.4, .8)): b.ball([s * x, y, z], [r * .8, r, r], 'venom', bias=-.20)
        # hind leg folded like a jack knife, long toes; short bowed arm turned in
        st, lf, fold = gait(t, PHASE[False, s], 2.2, 1.5) if walk else (0, 0, 0); ex = {2: 3.4, 3: .8}.get(at, 0); f = V(s * 7.6, lf + max(0, ex - 2) * .4, -4.4 + st - ex * 1.4); kn = V(s * (8.6 - ex * .3), Y + 1.8 - ex * .8 + lf * .3, -1.2 + st * .4 - ex); hip = V(s * 4.4, Y - .4, -6.2)
        b.loft([hip, (hip + kn) / 2 + [s * .6, .6, 0], kn], [2.0, 2.9, 1.7], [2.2, 3.2, 1.9], 'toad', n=14, m=16, up=(0, 0, 1), group=f'th{s}', bias=.03); b.loft([kn, (kn + f) / 2 + [s * .5, 0, -1.6], f + [-s * .4, .9, -1.6]], [1.55, 1.35, .9], None, 'toad', n=12, m=12, up=(0, 0, 1), group=f'sh{s}', bias=-.03)
        for i in range(4): a = (i - 1.2) * .42; q = f + V(-s * .4, .7, -1.2); b.loft([q, q + V(s * np.sin(a) * 2.2, .35, np.cos(a) * 2.6), q + V(s * np.sin(a) * 4.0, -.35, np.cos(a) * 4.7)], [.75, .5, .42], [.6, .42, .34], 'toad', n=9, m=9, group=f'ft{s}', bias=.02, tex=lambda q_: (q_['L'], np.where(q_['u'] > .80, VEN, -1)))
        st, lf, fold = gait(t, PHASE[True, s], 2.2, 1.4) if walk else (.5 * s * .6, 0, 0); f = V(s * 5.6, lf + (1.6 if at == 2 else 0), 6.4 + st + lean * .8); sh = V(s * 5.0, Y - .6, 4.2 + lean * .5); el = V(s * 7.2, Y * .45 + 1.0 + lf * .4, 4.2 + st * .5 + lean * .5)
        b.loft([sh, el, f + [0, .8, -.2]], [1.8, 1.45, 1.05], None, 'toad', n=14, m=14, up=(0, 0, 1), group=f'arm{s}', bias=.03)
        for i in range(4): a = (i - 1.6) * .55 - .25; q = f + V(0, .6, 0); b.loft([q, q + V(s * np.sin(a) * 1.5, .3, np.cos(a) * 1.5), q + V(s * np.sin(a) * 2.6, -.25, np.cos(a) * 2.6)], [.7, .48, .42], [.55, .4, .32], 'toad', n=8, m=9, group=f'hd{s}', bias=.03, tex=lambda q_: (q_['L'], np.where(q_['u'] > .74, VEN, -1)))
    # the toadstool
    tip = {'faint': [.1, .35, .55, .6][k], 'sleep': .12 + .02 * np.sin(w), 'hurt': .28}.get(pose, {0: .10, 1: .20, 2: -.32, 3: -.12}.get(at, 0)) + .035 * br + .06 * np.sin(2 * w + .5) * walk; roll = .05 * np.sin(w) * walk + (.10 if pose == 'faint' else 0); base = V(0, Y + 4.4, -2.4); C = turned(base, -tip - .13, 0, roll); c = lambda x, y, z: C(*(base + V(x, y, z)))
    b.loft([c(0, -1.6, 0), c(0, 1.2, -.1), c(0, 4.2, -.2)], [3.9, 2.8, 2.6], None, 'gills', n=10, m=20, up=(0, 0, 1), bias=.12); sp = br * .12; R = 10.4
    SP = [(.0, -.4), (-1.6, .8), (-4.6, 1.2), (-9.3, .7), (-10.5, .9), (-10.6, 1.9), (-9.2, 4.0), (-5.9, 6.3), (-2.4, 7.5), (-.05, 7.8)]; WT = [(.55, .30, 2.0), (1.75, .55, 1.6), (2.9, .32, 1.8), (4.0, .62, 1.5), (5.2, .36, 1.9), (0, .05, 1.9), (.9, .80, 1.25), (2.35, .82, 1.2), (3.45, .85, 1.25), (4.65, .84, 1.2), (5.75, .74, 1.4)]
    prof = [(2.4, 4.0), (6.0, 3.9), (9.4, 3.3), (R + sp, 3.5), (R - .1 + sp, 4.6), (9.0, 6.6), (6.2, 8.5), (3.0, 9.6), (.05, 9.9)]
    def top(q):
        a = (q['v'] * 2 - .5) * np.pi; under = q['u'] < .345; rad = np.abs(np.modf(q['v'] * 26)[0] - .5) * 2; return np.where(under, q['L'] + .16 - .20 * smooth(rad, .55, .95), q['L'] - .10 * smooth(-q['u'], -.50, -.36)), np.where(under, GILL, -1)
    b.loft([c(0, y, -.2) for _, y in prof], [r for r, _ in prof], None, 'cap', n=44, m=46, up=(0, 0, 1), tex=top, group='cap')
    for a, u, r in WT:                                       # warts: raised, soft edged, brighter where the venom is fresh
        rr = np.interp(u, [0, .3, .62, .85, 1], [0, 5.0, 8.4, 9.8, R]); yy = np.interp(rr, [0, 3, 6.2, 9.0, R], [9.9, 9.55, 8.45, 6.55, 4.6]); n = unit(V(np.sin(a) * rr * .10, 1.0 - rr * .05, np.cos(a) * rr * .10)); q = c(np.sin(a) * rr, yy, np.cos(a) * rr - .2); o = C(*(base + n)) - C(*base); side = unit(np.cross(o, [0.02, 0, 1])); b.loft([q - o * .5, q + o * .2, q + o * .62, q + o * .78], [r * 1.0, r * .98, r * .62, .05], None, 'venom', n=10, m=16, up=tuple(side), bias=.02 + .05 * np.sin(w + a) * idle)
    return b
