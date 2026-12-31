"""Mirecap: the toad has got up on its elbows. Long wet limbs, a torn hood of a cap with a veil hanging from it, and the look that weeds a marsh."""
from gillcap import *
Mat('veil', ['#170f1c', '#33243a', '#5b4560', '#8a6f88', '#b9a0ae', '#e2d2cc'], lo=.14, hi=.98)
VEIL = NAMES['veil']
def toadstool(b, base, d, h_, r, w=0.):
    """A small one, growing where it likes."""
    q, d = V(*base), unit(V(*d)); s = unit(np.cross(d, [.03, 0, 1])); b.loft([q - d * .6, q + d * h_], [r * .42, r * .34], None, 'gills', n=8, m=10, up=tuple(s), bias=.1); b.loft([q + d * (h_ + x * r) for x in (-.30, -.34, .02, .40, .62)], [r * .4, r * .95, r * 1.0, r * .6, .05], None, 'cap', n=14, m=18, up=tuple(s)); b.ball(q + d * (h_ + r * .45) + s * r * .2, r * .26, 'venom')
def mirecap(pose='idle', t=0.):
    b = Body(); w = 2 * np.pi * t; k = int(t * 4 + .01); idle, walk = pose == 'idle', pose == 'walk'; br = np.sin(w) * (idle or pose == 'sleep'); at = k if pose == 'attack' else -1; lie = pose == 'sleep' or (pose == 'faint' and k > 0)
    sink = {'sleep': 6.4, 'faint': [2, 5.2, 7.2, 7.8][k], 'hurt': 2.4}.get(pose, {0: 2.4, 1: 4.6, 2: -2.4, 3: .4}.get(at, 0)); lean = {0: -1.6, 1: -3.4, 2: 7.5, 3: 3.4}.get(at, -3 if pose == 'hurt' else 0); rise = {'sleep': .06, 'faint': [.3, .1, .02, 0][k], 'hurt': .5}.get(pose, {0: .28, 1: .14, 2: .10, 3: .30}.get(at, .44)); air = {2: 3.6}.get(at, 0)
    Y = 13.2 - sink + air + abs(np.sin(w)) * .7 * walk + br * .2; sw = .8 * np.sin(w) * walk; B = turned((0, Y - 1, -9), -rise); p = lambda x, y, z: B(x, Y + y, z + lean * .6)
    skin = lambda q: (q['L'], np.where(np.abs(q['v'] - .5) > .325, TB, -1))
    b.loft([p(0, -.6, -12.4), p(-sw, .2, -9.4), p(0, .8, -3.0), p(sw, 1.0, 3.4), p(sw, 1.0, 8.6)], [2.4, 6.0, 7.2 + br * .15, 7.4, 6.0], [2.2, 4.8, 5.6 + br * .15, 5.7, 4.6], 'toad', n=32, m=30, tex=skin, group='trunk', sq=2.2)
    # the head: broad, flat, jowled; eyes that stand up out of it
    nod = {0: -.05, 1: -.12, 2: -.10, 3: .05}.get(at, .14 if pose == 'hurt' or lie else 0) + .02; q0 = p(sw, 1.8, 11.0) + V(0, 0, 0); H = turned(q0 - [0, 1, 3], nod, .09 * np.sin(w) * idle); h = lambda x, y, z: H(*(q0 + V(x, y, z) * 1.28)); gape = {1: .4, 2: 2.2, 3: .8}.get(at, 0); off = lambda *o: h(*o) - h(0, 0, 0)
    def mouth(q): a = np.abs(q['v'] - .5); return q['L'] + .01 - .5 * smooth(-np.abs(a - .312 + .012 * np.sin(q['u'] * 9)), -.030, -.012) * (q['u'] > .16), np.where(a > .335, TB, -1)
    b.loft([h(0, 0, -3.0), h(0, .5, 0), h(0, .3, 2.6), h(0, -.4, 4.7), h(0, -.9, 5.7)], [5.2, 6.5, 5.9, 3.9, 1.3], [3.8, 3.7, 3.0, 2.1, .9], 'toad', n=28, m=34, tex=mouth, group='trunk', sq=2.4, up=tuple(off(0, 1, 0)))
    if gape:
        b.loft([h(0, -1.3, 1.0), h(0, -1.8 - gape * .3, 3.6), h(0, -1.4 - gape * .2, 5.6)], [4.9, 4.2, 1.7], [gape * .5, gape * .65, gape * .35], 'toadpit', n=10, m=18); b.loft([h(0, -2.2 - gape, 0), h(0, -2.6 - gape * 1.2, 3.2), h(0, -2.0 - gape, 5.4)], [5.4, 4.4, 1.5], [1.3, 1.0, .6], 'toadbelly', n=12, m=20)
        if at == 2: T = [h(0, -2.0 - gape * .5, 3), h(0, -1.8, 8.5), h(.6, -.4, 13.5), h(.8, -.9, 16.5)]; b.loft(T, [1.2, .9, .8, 1.3], [.8, .6, .6, .9], 'venom', n=20, m=12, bias=-.12)
    puff = 1 + (.20 * max(0, br) if idle else 0) + (.45 if at in (0, 1) else 0); b.ball(h(0, -2.7, .9), np.array([4.9, 2.4, 3.3]) * 1.15 * puff, 'toadbelly', bias=-.06, group='throat')
    for s in (-1, 1):
        shut = 1. if lie else .5 if pose == 'hurt' else .16; b.ball(h(s * 3.8, 3.1, 1.2), [2.5, 2.4, 2.6], 'toad', group=f'orb{s}', bias=.03); o = unit(off(s * .66, .10, .80)); eye(b, h(s * 4.45, 3.1, 2.7), 1.70, o, 'toadeye', 'toadpit', lid='toad', tilt=-s * .16, shut=shut)
        if shut < .7: q = h(s * 4.45, 3.05, 2.7); a = unit(np.cross([0, 1, 0], o)); b.loft([q + o * 1.35 + a * x for x in (-1.25, 0, 1.25)], [.1, .36, .1], [.1, .36, .1], 'toadpit', n=8, m=8)
        b.loft([h(s * 1.7, 3.5, 3.7), h(s * 3.9, 4.75, 3.1), h(s * 6.0, 4.6, .8)], [.7, 1.05, .5], [.55, .75, .4], 'toad', n=11, m=12, bias=.05, group=f'brow{s}'); b.ball(h(s * 1.1, 1.0, 5.1), [.42, .34, .4], 'toadpit')
        b.loft([h(s * 5.0, 2.0, .2), h(s * 5.8, 1.6, -2.4), h(s * 5.4, .6, -5.2)], [1.2, 2.0, .8], [1.0, 1.4, .6], 'venom', n=14, m=14, bias=-.28, group=f'gl{s}')
        for x, y, z, r in ((6.7, 2.6, 2.0, 1.1), (6.9, .8, -2.6, 1.3), (5.8, 3.0, -7.0, 1.0)): b.ball(p(s * x, y, z), [r * .8, r, r], 'venom', bias=-.24)
        # hind legs: long, folded high beside the back
        st, lf, fold = gait(t, PHASE[False, s], 4.4, 2.6) if walk else (0, 0, 0); ex = {2: 1., 3: .25}.get(at, 0); f = V(s * 9.4, lf + air * .6 * (ex == 1), -7.6 + st - ex * 8.5); kn = V(s * (11.4 - ex * 2.4), max(4, Y + 3.4 - ex * 4.6 + lf * .4 - lie * .6), -.8 + st * .4 - ex * 6.5); hip = p(s * 5.0, -.6, -9.0)
        b.loft([hip, (hip + kn) / 2 + [s * .7, .6, 0], kn], [2.5, 3.2, 1.9], [2.8, 3.7, 2.1], 'toad', n=16, m=16, up=(0, 0, 1), group=f'th{s}', bias=.03); an = f + [-s * .3, 1.3, -2.4]; b.loft([kn, (kn + an) / 2 + [s * .6, 0, -1.4], an], [1.8, 1.7, 1.0], None, 'toad', n=14, m=12, up=(0, 0, 1), group=f'sh{s}', bias=-.03)
        for i in range(4): a = (i - 1.2) * .36; q = f + V(-s * .3, 1.0, -2.0); b.loft([q, q + V(s * np.sin(a) * 3.6, .4, np.cos(a) * 4.2), q + V(s * np.sin(a) * 6.6, -.55, np.cos(a) * 7.6)], [1.0, .62, .50], [.8, .5, .42], 'toad', n=10, m=9, group=f'ft{s}', bias=.01, tex=lambda q_: (q_['L'], np.where(q_['u'] > .84, VEN, -1)))
        # arms: up on the knuckles, elbows out
        st, lf, fold = gait(t, PHASE[True, s], 4.4, 2.6) if walk else (.8 * s, 0, 0); reach = {2: 6.0, 3: 3.0}.get(at, 0); f = V(s * (7.4 - reach * .2), lf + air * .8 + (2.4 if at == 2 else 0), 11.6 + st + lean * .7 + reach); sh = p(s * 6.0, -.4, 5.4); el = V(s * 11.2, max(3.2, (sh[1] + f[1]) * .5 + 1.0), (sh[2] + f[2]) * .5 - 2.4)
        b.loft([sh, (sh + el) / 2 + [s * .3, .6, 0], el, (el + f) / 2 + [s * .4, 0, .2], f + [0, 1.2, -.3]], [2.4, 2.0, 1.6, 1.7, 1.15], None, 'toad', n=22, m=14, up=(0, 0, 1), group=f'arm{s}', bias=.03)
        for i in range(4): a = (i - 1.6) * .50 - .15; q = f + V(0, .9, 0); b.loft([q, q + V(s * np.sin(a) * 2.6, .55, np.cos(a) * 2.6), q + V(s * np.sin(a) * 4.6, -.45, np.cos(a) * 4.6)], [.95, .62, .52], [.75, .5, .44], 'toad', n=10, m=9, group=f'hd{s}', bias=.02, tex=lambda q_: (q_['L'], np.where(q_['u'] > .76, VEN, -1)))
        toadstool(b, p(s * 5.0, 5.2, 4.4), (s * .7, 1, .25), 2.2, 2.2); toadstool(b, p(s * 5.8, 3.4, -5.6), (s * .9, .9, -.3), 1.8, 1.8)
    # the great cap: peaked, its rim drooping and torn, a veil of gills hanging in rags
    tip = {'faint': [.1, .3, .46, .5][k], 'sleep': -.10 + .02 * np.sin(w), 'hurt': .24}.get(pose, {0: .10, 1: .22, 2: -.30, 3: -.10}.get(at, 0)) + .03 * br + .05 * np.sin(2 * w + .5) * walk; base = p(0, 5.6, -2.8); C = turned(base, -tip - .10, 0, .04 * np.sin(w) * walk); c = lambda x, y, z: C(*(base + V(x, y, z))); R = 14.2
    b.loft([c(0, -2.0, 0), c(0, 2.2, -.2), c(0, 6.0, -.4)], [4.6, 3.3, 3.0], None, 'gills', n=12, m=20, up=(0, 0, 1), bias=.06)
    A = np.linspace(0, 2 * np.pi, 73); sag = lambda a: 1.1 * np.sin(a * 3 + .8) + .7 * np.sin(a * 5 + 2) ; prof = [(3.0, 5.8, 0), (7.5, 5.4, .1), (11.6, 3.7, .5), (R, 1.8, 1), (R + .3, 2.6, 1), (12.6, 6.0, .7), (9.4, 9.2, .3), (5.6, 12.4, .1), (2.4, 15.4, 0), (.05, 16.8, 0)]; PR = spline(prof, 40); P = np.array([[c(np.sin(a) * r, y - sag(a) * s_, np.cos(a) * r - .4 - (max(0, y - 9) * .22)) for a in A] for r, y, s_ in PR])
    def top(q):
        u = q['u']; under = u < .335; rad = np.abs(np.modf(q['v'] * 34)[0] - .5) * 2; streak = .05 * np.sin(q['v'] * 2 * np.pi * 9) * np.sin(q['v'] * 2 * np.pi * 4 + 1); return np.where(under, q['L'] + .12 - .20 * smooth(rad, .55, .95), q['L'] + streak - .16 * smooth(-u, -.52, -.36)), np.where(under, GILL, -1)
    b.grid(P[:, ::-1], 'cap', tex=lambda q: top({**q, 'v': 1 - q['v']}), group='cap')
    rim = lambda a, r=R - .5: c(np.sin(a) * r, 2.0 - sag(a), np.cos(a) * r - .4)
    for i in range(26):                                        # the veil: longest behind, parted in front of the face
        a = i / 26 * 2 * np.pi + .12; fr = abs((a + np.pi) % (2 * np.pi) - np.pi); ln = np.interp(fr, [0, .55, .9, 1.6, 3.14], [1.2, 1.8, 4.6, 7.4, 9.4]) * (.72 + .5 * abs(np.sin(i * 2.7))); q = rim(a); fl = .8 * np.sin(w + i * .8) * (idle or walk); e = q + V(np.sin(a) * -.8 + fl * .5, -ln, np.cos(a) * -.8 + fl * .4 - 1.4 * walk); e[1] = max(e[1], .3); lock(b, q + [0, .5, 0], e, 1.75, 'veil', group=f'veil{i % 3}', out=(np.sin(a), .1, np.cos(a)), sag=.4, thick=.22, bias=-.08 + .05 * (i % 2))
    for a, u, r in ((.5, .66, 2.3), (1.7, .74, 1.8), (2.8, .62, 2.2), (4.0, .72, 2.0), (5.3, .64, 2.4), (6.1, .84, 1.5), (.95, .50, 1.7), (2.2, .50, 1.8), (3.4, .49, 1.6), (4.65, .50, 1.9), (5.75, .47, 1.5), (3.5, .86, 1.4)):
        i = int(u * 39); j = int(a / (2 * np.pi) * 72); q = P[i, j]; n = unit(np.cross(P[i, (j + 1) % 72] - P[i, j - 1], P[i + 1, j] - P[i - 1, j])); n = n if n[1] > 0 else -n; side = unit(np.cross(n, [.02, 0, 1])); b.loft([q - n * .6, q + n * .2, q + n * .75, q + n * .95], [r, r * .98, r * .6, .05], None, 'venom', n=10, m=16, up=tuple(side), bias=.0 + .05 * np.sin(w + a) * idle)
    return b
