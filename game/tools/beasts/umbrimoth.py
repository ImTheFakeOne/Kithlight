"""Umbrimoth: grown thin and long out of the dusk. Four wings with four phases of the moon on them, tails like smoke, eyes that keep a lamp's last light."""
from dimmoth import *
Mat('moonlit', ['#2a2430', '#8b7a6a', '#cdbd95', '#f3e8c2', '#fffdf0'], glow=True, n=5, lo=.2, hi=.9)
Mat('umbraeye', ['#2a0a18', '#8a1f34', '#e0563c', '#ffc46a'], glow=True, n=4, lo=.2, hi=.8)
MOON = NAMES['moonlit']
def umbrimoth(pose='idle', t=0.):
    b = Body(); w = 2 * np.pi * t; k = int(t * 4 + .01); fly = pose in ('idle', 'walk', 'attack', 'hurt')
    beat = {'idle': .36 * np.sin(w) + .26, 'walk': .72 * np.sin(2 * w), 'attack': [.6, .95, -.75, -.2][k], 'hurt': [.7, .4][k % 2 if t < .5 else 1], 'faint': [.5, .1, -.30, -.36][k], 'sleep': -.36 + .03 * np.sin(w)}[pose]
    Y = {'idle': 25 - 1.2 * np.sin(w - .5), 'walk': 25.5 - 1.5 * np.sin(2 * w - .5), 'attack': [27, 29.5, 21, 23][k], 'hurt': 22, 'faint': [19, 11, 5.4, 4.6][k], 'sleep': 5.4 + .2 * np.sin(w)}[pose]; Z = {'attack': [-3, -5.5, 9, 4][k], 'hurt': -4}.get(pose, 0); tilt = {'idle': 1.16, 'walk': .95, 'attack': [1.2, 1.4, .40, .7][k], 'hurt': 1.32, 'faint': [.6, .25, .05, .02][k], 'sleep': .04}[pose]; B = turned((0, Y, Z), -tilt); p = lambda x, y, z: B(x, Y + y, Z + z); curl = 1.4 * np.sin(w - 1) * fly
    def rings(q): r = np.abs(np.modf(q['u'] * 8)[0] - .5) * 2; return fur(14, 5, .04)(q) + .04 + .14 * smooth(r, .66, .9), np.where(r > .76, -1, DARKM)
    b.loft([p(0, .2, -2), p(0, -.2, -6.5), p(0, -.9, -12), p(0, -1.6 + curl * .4, -17.5), p(0, -1.0 + curl, -22.5)], [3.0, 3.5, 2.9, 1.9, .25], [2.8, 3.2, 2.7, 1.7, .25], 'dusk', n=36, m=22, tex=rings, bias=.08)
    # thorax, its back marked like a face nobody should see twice
    def back(q):
        x, z = q['p'] @ (p(1, 0, 0) - p(0, 0, 0)), (q['p'] - p(0, 0, 0)) @ (p(0, 0, 1) - p(0, 0, 0)); up = (q['n'] @ (p(0, 1, 0) - p(0, 0, 0))) > .2; ax = np.abs(x); m = up & (np.hypot(ax / 3.0, (z - .2) / 3.6) < 1); hole = up & ((np.hypot(ax - 1.35, (z - 1.0) * .8) < .85) | ((ax < .45) & (z < -.6) & (z > -1.9)) | ((np.abs(ax - .8) < .28) & (z < -2.2) & (z > -3.2))); return fur(18, 4, .05)(q) + .03, np.where(hole, DARKM, np.where(m | (np.abs(q['v'] - .5) > .33), PALE, -1))
    b.loft([p(0, .1, -4.6), p(0, .8, -1.0), p(0, .8, 3.4), p(0, .7, 6.4)], [3.0, 5.0, 4.8, 3.0], [2.9, 4.6, 4.4, 2.8], 'dusk', n=24, m=32, tex=back, group='mane')
    for row, (z, r, ln, n) in enumerate(((3.6, 4.7, 4.6, 7), (5.8, 3.9, 4.2, 7))):
        for i in range(n): a = (i - (n - 1) / 2) / ((n - 1) / 2) * 2.7; c, s = np.cos(a), np.sin(a); lock(b, p(s * r * .80, .6 + c * r * .78, z + 1.0), p(s * r * 1.32, .6 + c * r * 1.18 - .4, z - ln * (.7 + .3 * abs(s))), 1.55, 'duskpale' if row else 'dusk', group=f'm{row}', out=p(s, c, 0) - p(0, 0, 0), sag=.35, bias=.03 * np.sin(i * 5))
    H = turned(p(0, 1.4, 6), -.10 + (.05 * np.sin(w) if fly else 0) + (.3 if not fly else 0), .10 * np.sin(w) * (pose == 'idle')); q0 = p(0, 1.8, 7.4) + V(0, 0, 2.0 * np.sin(tilt)); h = lambda x, y, z: H(*(q0 + V(x, y, z)))
    b.loft([h(0, .1, -2.6), h(0, .5, -.6), h(0, .1, 1.7), h(0, -1.4, 3.4), h(0, -2.4, 3.9)], [2.4, 3.4, 2.9, 1.5, .7], [2.3, 3.0, 2.6, 1.4, .7], 'dusk', n=20, m=22, tex=lambda q: (fur(14, 3, .04)(q) + .02, np.where((q['u'] > .55) & (q['v'] > .28) & (q['v'] < .72), PALE, -1)), group='head')
    for s in (-1, 1):
        b.ball(h(s * 2.3, .2, 1.4), [1.5, 1.6, 1.6], 'duskdark', bias=-.1); eye(b, h(s * 2.7, .15, 2.35), 1.15, (s * .55, .05, .85), 'umbraeye', 'duskdark', tilt=-s * .45, shut=0 if fly else .8); lock(b, h(s * .7, 1.2, 2.9), h(s * 4.6, 2.9, .4), .75, 'duskpale', sag=.5, out=(0, .8, .7), bias=.02)
        b.loft([h(s * .9, -1.6, 2.9), h(s * 1.1, -3.4, 3.8), h(s * .5, -4.6, 3.4)], [.6, .62, .10], None, 'duskpale', n=9, m=9, bias=-.06)
        fl = .5 * np.sin(w + 1 + s * .2) * fly; root = h(s * 1.1, 2.6, .8); A = [root, h(s * (3.4 + fl), 6.4, 1.6), h(s * (7.6 + fl * 2), 9.6, .6), h(s * (12.4 + fl * 2.5), 10.6, -2.0)] if fly else [root, h(s * 4.2, 4.4, -.4), h(s * 7.6, 3.6, -4.8), h(s * 9.4, 2.0, -9.6)]; b.loft(A, [.50, .46, .36, .10], None, 'mothfoot', n=20, m=8, bias=.2); S = spline(A, 15)
        for i in range(2, 15):
            d = unit(S[i] - S[i - 1]); o = unit(np.cross(d, [0, 0, 1])); ln = 2.7 * np.sin(i / 14 * np.pi * .9 + .15)
            for e in (-1, 1): b.horn([S[i], S[i] + o * e * ln * .6 + d * .6, S[i] + o * e * ln + d * 1.4], [.32, .28, .06], 'duskpale', n=5, m=6, bias=-.05)
        for i, (z, ln) in enumerate(((4.6, 1.15), (1.6, 1.3), (-1.4, 1.55))):
            a = p(s * 2.2, -2.8, z); dn = 1. if fly else .5; m1 = a + V(s * 3.2 * (1.5 if not fly else 1), (-1.2 if fly else 1.0) * ln, 1.0 - i * 1.0); m2 = m1 + V(s * (.2 if fly else 2.2), -4.6 * dn * ln, -.8 - i * .5 + .6 * np.sin(w + i) * fly); m2[1] = max(m2[1], .3); e = m2 + V(s * -.5 if fly else s * 1.0, -1.8 * dn, -1.4); e[1] = max(e[1], .2); b.loft([a, m1, m2, e], [.72, .58, .36, .10], None, 'mothfoot', n=18, m=8, bias=.05)
        c, sn = np.cos(beat), np.sin(beat); back_ = 0 if fly else .62
        def wp(x, z, y=0.): x, z = x * np.cos(back_) + z * np.sin(back_) * .2, z - x * np.sin(back_) * .75; return p(s * (2.8 + x * c - y * sn), 2.0 + x * sn + y * c, z)
        O_, ex, ez = wp(0, 0), unit(wp(1, 0) - wp(0, 0)), unit(wp(0, 1) - wp(0, 0))
        def pattern(cx, cz, rr, phase, edge, bars):
            """A wing's bands and its moon, truly round: phase -1..1 slides the shadow over the disc (0 is new, 1 is full)."""
            def f(q, O_=O_, ex=ex, ez=ez):
                X, Zz = q['u'], q['v']; dx, dz = (q['p'] - O_) @ ex - cx, (q['p'] - O_) @ ez - cz; e = np.hypot(dx, dz); L = q['L'] - .02; vein = np.abs(np.modf(Zz * 8 + .2)[0] - .5) * 2; L = L - .09 * smooth(vein, .86, 1) * (X > .15); wave = .035 * np.sin(Zz * 26) + .02 * np.sin(Zz * 61)
                for x0, wd, a in bars: L = L + a * smooth(-np.abs(X + wave - x0), -wd, -wd * .5)
                L = np.where(X + wave > edge, L - .20, L); L = np.where(X < .20, L - .12, L); m = np.full(len(X), -1); disc = e < rr; halo = e < rr * 1.28; lit = np.hypot(dx - rr * 2.05 * phase, dz) > rr if abs(phase) < 1 else np.ones(len(X), bool); m = np.where(halo, DARKM, m); L = np.where(halo, .24, L); m = np.where(disc & lit, MOON, m); return np.where(disc & lit, .66 + .22 * (dz < 0) - .25 * (np.hypot(dx + rr * .3, dz - rr * .25) < rr * .28), L), m
            return f
        ph1, ph2 = (.34, 1.) if s > 0 else (-.62, .16)
        fo = [(3.0, 8.4, .4), (9, 14.2, .7), (17.0, 17.4, .5), (24.6, 16.2, -.2), (26.2, 13.4, -.6), (22.0, 8.6, -.2), (19.6, 4.4), (14.6, 1.2), (9.0, -2.2), (2.6, -3.0)]; sail(b, wp(0, 2.2), [wp(*q) for q in fo], 0, 'wing', pattern(15.6, 10.2, 3.7, ph1, .90, ((.36, .03, .18), (.44, .015, -.16), (.82, .025, .20))), wp(0, 0, 1.6) - wp(0, 0, 0), group=f'fw{s}', n=30, m=36)
        b.loft([wp(0, 2.4), wp(4, 9.2, .4), wp(9, 14.3, .7), wp(17, 17.5, .5), wp(25.2, 15.6, -.4)], [.75, .66, .52, .38, .1], None, 'duskpale', n=24, m=8, bias=-.14, group=f'fv{s}')
        lag = .4 * c; tw = 1.4 * np.sin(w - 1.2 + s) * fly; hi = [(7.5, 1.2, -1), (14.0, -2.0, -1.4 - lag), (15.6, -7.4, -1.6 - lag), (13.4, -12.0, -1.6 - lag), (13.8 + tw * .5, -18.0, -1.8 - lag), (14.6 + tw, -24.5, -2.0 - lag * 2), (12.2 + tw, -24.0, -2.0 - lag * 2), (9.8 + tw * .5, -17.0, -1.7), (6.4, -13.0, -1.3), (2.0, -9.0, -1.0)]; sail(b, wp(-.2, -1.8, -.8), [wp(*q) for q in hi], 0, 'hindwing', pattern(9.6, -6.4, 3.1, ph2, .93, ((.40, .03, -.18),)), wp(0, 0, 1.0) - wp(0, 0, 0), group=f'hw{s}', n=30, m=40)
    return b
