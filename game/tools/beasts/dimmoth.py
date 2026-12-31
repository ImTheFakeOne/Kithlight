"""Dimmoth: a hawk moth cub of the lamplit hour, furred like a mole, with a dark flame's shape on every wing."""
from anatomy import *
Mat('dusk', ['#120c1f', '#221836', '#372750', '#523a6e', '#73558d', '#9b7dac', '#c6aecb'], lo=.22, hi=1.14)
Mat('duskpale', ['#1c1530', '#41365a', '#6d5e83', '#9b8ba8', '#c8bcc6', '#eee4e0'], lo=.20, hi=1.06)
Mat('duskdark', ['#0b0815', '#140f22', '#221a35', '#352a4c', '#54466d'], lo=.22, hi=1.10)
Mat('wing', ['#120c1f', '#241a3a', '#3b2c58', '#574277', '#7a6097', '#a389b5'], lo=.16, hi=1.02)
Mat('hindwing', ['#210d1f', '#451a34', '#6f2c45', '#9c4658', '#c66f74', '#e8a498'], lo=.16, hi=1.02)
Mat('lampspot', ['#3a1d1c', '#8a4a26', '#d18a36', '#f4c766', '#fff0b4'], glow=True, n=5, lo=.2, hi=.9)
Mat('mothfoot', ['#0b0815', '#1b1426', '#33263c', '#564358', '#8a7280'], lo=.2, hi=1.1)
Mat('motheye', ['#0a0614', '#160d26', '#341d52', '#7a4fa8', '#d9b8f0'], gloss=.8, lo=.30, hi=1.1, tight=.93)
SPOT, DARKM, PALE = NAMES['lampspot'], NAMES['duskdark'], NAMES['duskpale']
def sail(b, root, tips, cols, mat, tex, up, thick=.28, group=None, n=26, m=30):
    """A wing as a thin bowed sheet, both sides drawn: tips runs round its edge from the leading to the trailing side, seen from the root."""
    root = V(*root); E = spline([V(*p) for p in tips], m); u = np.linspace(0, 1, n)[:, None, None]; bow = np.sin(u * np.pi) * V(*up); P = root + (E - root)[None] * u + bow; b.grid(P, mat, tex=tex, group=group); b.grid((P - unit(V(*up)) * thick)[:, ::-1], mat, tex=lambda q: tex({**q, 'v': 1 - q['v'], 'L': q['L'] + .19}), group=group)
def dimmoth(pose='idle', t=0.):
    b = Body(); w = 2 * np.pi * t; k = int(t * 4 + .01); fly = pose in ('idle', 'walk', 'attack', 'hurt'); down = pose in ('sleep', 'faint')
    beat = {'idle': .40 * np.sin(w) + .38, 'walk': .75 * np.sin(2 * w), 'attack': [.7, .95, -.75, -.2][k], 'hurt': [.7, .4][k % 2 if t < .5 else 1], 'faint': [.5, .1, -.35, -.42][k], 'sleep': -.42 + .03 * np.sin(w)}[pose]
    Y = {'idle': 15 - .9 * np.sin(w - .5), 'walk': 15.5 - 1.1 * np.sin(2 * w - .5), 'attack': [16, 17.5, 13, 14][k], 'hurt': 13.5, 'faint': [12, 8, 4.4, 3.8][k], 'sleep': 4.6 + .15 * np.sin(w)}[pose]; Z = {'attack': [-2, -3.5, 6, 3][k], 'hurt': -3}.get(pose, 0)
    tilt = {'idle': 1.12, 'walk': .92, 'attack': [1.2, 1.35, .45, .7][k], 'hurt': 1.3, 'faint': [.5, .25, .05, .02][k], 'sleep': .05}[pose]; B = turned((0, Y, Z), -tilt); p = lambda x, y, z: B(x, Y + y, Z + z)
    # abdomen: a furred spindle, dark rings, pointed at the end
    curl = .8 * np.sin(w - 1) * fly
    def rings(q): r = np.abs(np.modf(q['u'] * 6)[0] - .5) * 2; return fur(14, 5, .04)(q) - .02 + .16 * smooth(r, .62, .9), np.where(r > .72, -1, DARKM)
    b.loft([p(0, .2, -1.5), p(0, -.2, -4.5), p(0, -.8, -8.2), p(0, -1.2 + curl * .4, -11.6), p(0, -.8 + curl, -14.2)], [3.2, 3.6, 3.0, 1.9, .3], [3.0, 3.3, 2.8, 1.7, .3], 'dusk', n=28, m=22, tex=rings, bias=.09)
    for i in range(3): lock(b, p(0, -.9 + curl * .6, -12.6), p((i - 1) * 1.5, -.9 + curl, -16.4 - (i == 1)), .75, 'dusk', sag=0, out=(0, 1, 0), bias=.03)
    # thorax: a thick mane of fur
    b.loft([p(0, .1, -3.4), p(0, .8, -.6), p(0, .7, 2.6), p(0, .6, 4.6)], [3.0, 4.5, 4.3, 2.8], [2.9, 4.3, 4.1, 2.7], 'dusk', n=20, m=26, tex=lambda q: (fur(18, 4, .05)(q) + .04, np.where(np.abs(q['v'] - .5) > .30, PALE, -1)), group='mane')
    for row, (z, r, ln, n) in enumerate(((-1.6, 4.0, 3.4, 7), (1.2, 4.3, 3.2, 7), (3.4, 3.7, 3.0, 7))):
        for i in range(n):
            a = (i - (n - 1) / 2) / ((n - 1) / 2) * 2.5 + .1 * row; c, s = np.cos(a), np.sin(a); lock(b, p(s * r * .82, .6 + c * r * .80, z + 1.2), p(s * r * 1.16, .6 + c * r * 1.06 - .5, z - ln), 1.55, 'duskpale' if row == 2 else 'dusk', group=f'm{row}', out=p(s, c, 0) - p(0, 0, 0), sag=.35, bias=.03 * np.sin(i * 5) + (.02 if row == 2 else 0))
    # head: low and broad, feathered horns, a coiled tongue
    H = turned(p(0, 1.4, 4.2), -.12 + (.05 * np.sin(w) if fly else 0) + (.30 if down else 0)); q0 = p(0, 1.7, 5.4) + V(0, 0, 1.6 * np.sin(tilt)); h = lambda x, y, z: H(*(q0 + V(x, y, z)))
    b.loft([h(0, .1, -2.4), h(0, .5, -.6), h(0, .3, 1.4), h(0, -.7, 2.9)], [2.4, 3.4, 3.0, 1.2], [2.3, 3.1, 2.7, 1.1], 'dusk', n=18, m=22, tex=lambda q: (fur(14, 3, .04)(q) + .02, np.where((q['u'] > .62) & (q['v'] > .3) & (q['v'] < .7), PALE, -1)), group='head')
    for s in (-1, 1):
        b.ball(h(s * 2.35, .25, 1.25), [1.25, 1.55, 1.45], 'motheye', bias=.02); lock(b, h(s * 1.2, 2.2, 1.6), h(s * 3.8, 1.9, .2), .62, 'duskpale', sag=.4, out=(0, 1, .4), bias=.05)      # eye, and the brow over it
        b.loft([h(s * .8, -.9, 2.5), h(s * .85, -1.9, 3.5), h(s * .75, -1.6, 4.4)], [.55, .7, .15], None, 'duskpale', n=9, m=9, bias=-.02)                                                              # palps
        fl = .35 * np.sin(w + 1 + s * .2) * fly; root = h(s * 1.1, 2.6, .9); A = [root, h(s * (2.6 + fl), 5.2, 2.0), h(s * (5.2 + fl * 2), 7.2, 1.6), h(s * (8.0 + fl * 2.5), 7.4, -.2)] if not down else [root, h(s * 3.2, 3.8, .4), h(s * 5.4, 3.4, -2.4), h(s * 6.4, 2.2, -5.4)]
        b.loft(A, [.42, .40, .32, .12], None, 'mothfoot', n=16, m=8, bias=.2); S = spline(A, 11)
        for i in range(2, 11):                                    # the combs of a moth's horn
            d = unit(S[i] - S[i - 1]); o = np.cross(d, [0, 0, 1]); o = unit(o); ln = 1.9 * np.sin(i / 10 * np.pi * .9 + .15)
            for e in (-1, 1): b.horn([S[i], S[i] + o * e * ln * .6 + d * .5, S[i] + o * e * ln + d * 1.1], [.30, .26, .06], 'duskpale', n=5, m=6, bias=-.02)
        # six thin legs held under the mane
        for i, (z, ln) in enumerate(((3.2, 1.), (1.0, 1.05), (-1.0, 1.15))):
            a = p(s * 1.9, -2.6, z); dn = 1. if fly else .55; sw = .5 * np.sin(w + i) * fly; m1 = a + V(s * 2.2 * (1.5 if down else 1), (-1.0 if fly else .6) * ln, .8 - i * .8); m2 = m1 + V(s * (.3 if fly else 1.6), -3.0 * dn * ln, -.6 - i * .4 + sw); m2[1] = max(m2[1], .3); e = m2 + V(s * -.3 if fly else s * .8, -1.0 * dn, -.9); e[1] = max(e[1], .2); b.loft([a, m1, m2, e], [.62, .50, .32, .14], None, 'mothfoot', n=16, m=8, bias=.08)
        # wings: fore wings long and hooked, hind wings rose and round; both carry the eye spot, a lamp seen through dusk
        c, sn = np.cos(beat), np.sin(beat); back = {True: 0, False: .75}[fly]
        def wp(x, z, y=0.):                                       # a point of the opened wing: x outwards, z forward; it beats about the body's side
            x, z = x * np.cos(back) + z * np.sin(back) * .2, z - x * np.sin(back) * .75; return p(s * (2.6 + x * c - y * sn), 1.8 + x * sn + y * c, z)
        def pattern(cx, cz, rr, L0, edge, bars):
            def f(q):
                X, Zz = q['u'], q['v']; e = np.hypot((X - cx) * 1.25, (Zz - cz) * (.35 + .75 * X)); L = q['L'] - .03; vein = np.abs(np.modf(Zz * 7 + .2)[0] - .5) * 2; L = L - .07 * smooth(vein, .86, 1) * (X > .15); wave = .03 * np.sin(Zz * 24)
                for x0, wd, a in bars: L = L + a * smooth(-np.abs(X + wave - x0), -wd, -wd * .5)
                L = np.where(X + wave > edge, L - .16, L); L = np.where(X < .22, L - .10, L); m = np.full(len(X), -1); L = np.where(e < rr * 1.35, .30, L); m = np.where((e < rr * 1.35), DARKM, m); ring = (e < rr) & (e > rr * .52); drop = (e < rr * .30); m = np.where(ring | drop, SPOT, m); L = np.where(ring, .34 + .30 * (Zz < cz), np.where(drop, .85, L)); return L, m
            return f
        root = wp(0, 1.6); sail(b, root, [wp(3.5, 6.4, .3), wp(9, 9.8, .5), wp(15.2, 10.6, .2), wp(18.6, 8.8, -.4), wp(17.0, 4.6, -.2), wp(13.2, 1.0), wp(8.0, -1.4), wp(2.5, -2.0)], 0, 'wing', pattern(.62, .40, .15, 0, .90, ((.40, .035, .16), (.80, .03, .20))), wp(0, 0, 1.3) - wp(0, 0, 0), group=f'fw{s}')
        L_ = [wp(0, 1.8), wp(4, 6.6, .3), wp(9, 9.9, .5), wp(15.2, 10.7, .2), wp(18.6, 8.8, -.4)]; b.loft(L_, [.62, .55, .45, .32, .1], None, 'duskpale', n=22, m=8, bias=-.12, group=f'fv{s}')
        root2 = wp(-.2, -1.2, -.7); lag = .25 * c; sail(b, root2, [wp(6.5, .8, -.9 - lag), wp(11.6, -1.4, -1.2 - lag), wp(12.4, -5.6, -1.4 - lag), wp(9.4, -9.4, -1.4 - lag), wp(5.6, -10.6, -1.2), wp(2.0, -7.0, -.9)], 0, 'hindwing', pattern(.66, .52, .13, 0, .90, ((.42, .035, -.16),)), wp(0, 0, 1.0) - wp(0, 0, 0), group=f'hw{s}')
    return b
