"""Moonlumber: a moss piglet that has been everywhere. Folded hide, craters, the phases of the moon along its back. Asleep it is a full moon."""
import numpy as np
from pen import *; from parts import *
Mat('moonhide', ['#17182a', '#282b45', '#41476a', '#666c8b', '#9294a4', '#bcb6ac', '#dfd5b8', '#f7f0d6'], lo=.20, hi=1.12)
Mat('moonlight', ['#6f7ba8', '#aebbd6', '#e6e6c8', '#fff7d2', '#ffffff'], n=5, lo=.15, hi=.9, glow=True)
Mat('dimside', ['#20243c', '#2d3352', '#3f4769'], n=3, lo=.4, hi=.9)
Mat('fullmoon', ['#5c6690', '#7f88a6', '#a7aab4', '#cfcab8', '#eee6c6', '#fffbe4'], n=7, lo=.12, hi=1.05, glow=True)
Mat('claw-ice', ['#1f3f63', '#35709a', '#62aac6', '#a2dbe4', '#e4faf6'], n=6, gloss=.3, hi=1.05)
Mat('gullet', ['#0f0d18', '#1a1626', '#322842', '#54406a'], n=4, lo=.4, hi=1.0)
ML, DIM = NAMES['moonlight'], NAMES['dimside']
CRATERS = [(.17, .30, 2.3), (.36, .69, 2.9), (.60, .27, 2.6), (.80, .66, 2.2), (.50, .80, 1.7), (.27, .83, 1.6), (.72, .14, 1.7)]
def phases(q, L, m, U, A):
    """New to full along the back, on both sides of the spine."""
    for k in range(5):
        u0 = .14 + .17 * k; r = 2.15; x, y = (q['u'] - u0) * U, (np.abs(q['v'] - .5) - .115) * A; d = np.hypot(x, y); lim = (.62, .15, -.35, -.75, -2)[k]; lit = (d < r) & (x > lim * np.sqrt(np.maximum(r * r - y * y, 0))); m = np.where(d < r + .55, DIM, m); m = np.where(lit, ML, m); L = np.where(lit, .75, L)
    return L, m
def moonlumber(pose='idle', t=0.):
    b = Body(); w2 = 2 * np.pi * t; i = int(t * {'attack': 4, 'faint': 4, 'hurt': 2, 'sleep': 2}.get(pose, 1) + .01); idle, walk = pose == 'idle', pose == 'walk'; br = np.sin(w2) * idle
    if pose == 'sleep':  # drawn in, dried out, perfectly round
        r = 14.5; spots = [((-.35, .45, .82), .34), ((.45, .10, .88), .24), ((-.75, -.15, .6), .22), ((.1, -.5, .85), .20), ((.75, .5, .42), .26), ((.2, .85, .45), .18), ((-.1, .35, -.9), .36), ((.6, .1, -.75), .26), ((-.65, .55, -.5), .24), ((-.95, .25, .05), .25), ((.98, -.05, .1), .26), ((-.5, -.2, -.8), .2)]
        def moon(q):
            n = unit(q['p'] - [0, r, 0]); L = q['L'] * .55 + .42 + .05 * i; c, e = cells(n[:, 0] * 1.6 + n[:, 2] * .5 + 7, n[:, 1] * 1.6 - n[:, 2] * .4 + 3, 5); L = L - .16 * (c > .62)
            for d, s in spots: a = np.arccos(np.clip(n @ unit(np.array(d)), -1, 1)); L = L - .20 * (a < s) + .17 * ((a > s) & (a < s + .075))
            return L
        b.ball([0, r, 0], r, 'fullmoon', tex=moon)
        for k in range(9): a = 2 * np.pi * k / 9 + .3; o = np.array([np.sin(a), 0, np.cos(a)]); b.horn([o * 8.0 + [0, 2.4, 0], o * 10.3 + [0, 1.8, 0], o * 11.2 + [0, .2, 0]], 1.0, 'claw-ice', n=8, m=8, tip=.1)
        return b
    sq = {'hurt': [.80, .92][i % 2], 'attack': [.88, .82, 1.14, 1.04][i % 4], 'faint': [.9, .84, .80, .78][i % 4]}.get(pose, 1 + .02 * br + (.03 * np.sin(2 * w2) if walk else 0)); fat = 1 / np.sqrt(sq); curl = [.2, .6, 1, 1][i % 4] if pose == 'faint' else 0; rear = {'attack': [.10, .30, -.12, 0][i % 4], 'hurt': [.16, .05][i % 2]}.get(pose, 0); Z = {'attack': [-3, -4, 7, 3][i % 4], 'hurt': [-4, -2][i % 2]}.get(pose, 0)
    s = np.linspace(0, 1, 41); z = (-22 + 38 * s) * sq; Yb = 17.2 + .3 * br + (.35 * np.sin(2 * w2) if walk else 0); W = np.interp(s, [0, .05, .16, .36, .6, .82, 1], [2.5, 7.0, 11.2, 13.4, 13.2, 10.8, 8.2]) * fat; f = 1 - .13 * sum(np.exp(-((s - c) / .020)**2) for c in (.21, .46, .70, .93)) + .02 * np.sin(s * np.pi * 8); H = W * .93 * f; W = W * f; y = Yb + 1.4 * np.sin(s * np.pi) - 1.0 * (1 - s)
    def hide(q):
        L, m = q['L'], np.full(len(q['L']), -1)
        for u, v, r in CRATERS: d = np.hypot((q['u'] - u) * 40, (q['v'] - v) * 74); L = L - .20 * smooth(-d, -r, -r + .7) + .15 * smooth(-np.abs(d - r - .55), -.65, -.25)
        return phases(q, L, m, 40, 74)
    b.loft(np.column_stack([0 * s, y, z]), W, H, 'moonhide', n=56, m=40, tex=hide, group='body')
    # head: a last soft ring, then a snout that slides in and out like a spyglass
    out = {'attack': [-.5, -1, 1.0, .4][i % 4], 'hurt': -.8, 'faint': -.6}.get(pose, .25 * np.sin(w2) * (idle or walk)); h = turned([0, Yb - .6, 15.5 * sq], .08 + .04 * br + .5 * (rear > .2), .22 * np.sin(w2) * idle)
    b.loft([h(0, .6, -3.5), h(0, .8, .5), h(0, .3, 4.5), h(0, -.5, 7.2)], [7.4, 7.7, 6.4, 3.8], [7.0, 7.3, 6.0, 3.8], 'moonhide', n=24, m=32, group='head', tex=lambda q: q['L'] - .10 * smooth(-np.abs(q['u'] - .40), -.05, -.015) * (np.abs(q['v'] - .5) < .4))
    b.loft([h(0, -.6, 6.0), h(0, -.9, 8.4 + out), h(0, -1.1, 10.2 + 1.7 * out)], [3.7, 3.5, 3.1], None, 'moonhide', n=12, m=22, group='snout', bias=.02); e = 10.0 + 1.7 * out
    b.loft([h(0, -1.1, e - .6), h(0, -1.12, e + .5), h(0, -1.14, e + 1.1)], [3.3, 3.7, 3.0], None, 'claw-ice', n=10, m=22, group='lip'); b.ball(h(0, -1.14, e + .75), [2.5, 2.5, .6], 'gullet', bias=-.2)
    for k in range(6): a = 2 * np.pi * k / 6 + .5; b.horn([h(np.sin(a) * 2.5, -1.14 + np.cos(a) * 2.5, e + 1.0), h(np.sin(a) * 1.0, -1.14 + np.cos(a) * 1.0, e + 1.7)], .55, 'moonlight', n=5, m=6, tip=.1)
    for sd in (-1, 1):
        eye(b, h(sd * 5.6, 2.1, 4.4), h.d(sd * .78, .18, .60), 1.35, 'ice-eye', look=h.d(0, 0, 1), shut=1 if pose == 'faint' else 0); b.loft([h(sd * 3.9, 5.0, 2.6), h(sd * 5.9, 4.0, 4.5), h(sd * 5.2, 2.4, 6.4)], [.9, 1.35, .4], [.7, .9, .3], 'moonhide', n=12, m=12, group='head', bias=.12)
    # eight legs, the last pair turned back; long claws of ice
    for j, (lz, fz, lx) in enumerate(((11.5, 3.2, 8.6), (2.5, 1.0, 10.2), (-7.0, -.6, 10.4), (-16.0, -4.2, 8.0))):
        for sd in (-1, 1):
            ph = (t + j * .25 + (.5 if sd > 0 else 0)) % 1; st = np.interp(ph, [0, .6, 1], [1, -1, 1]) * 3.4 * walk; lf = np.sin((ph - .6) / .4 * np.pi) * 2.8 * walk if ph > .6 else 0; ahead = -1 if j == 3 else 1
            hip = np.array([sd * lx * .74, Yb - 6.0, lz * sq]); ft = np.array([sd * (lx + 1.6), 3.0 + lf, (lz + fz) * sq + st]); ft = mix(ft, [sd * (lx * .55), Yb - 13.5 + 1.5 * np.sin(j * 2 + sd), lz * sq * .8], curl); r = (4.3, 4.6, 4.5, 4.1)[j]; g = f'leg{j}{sd}'
            b.loft([hip + [0, 3, 0], hip, mix(hip, ft, .5), mix(hip, ft, .56), ft + [0, .6, 0], ft - [0, 1.6, 0]], [r * .9, r * 1.1, r, r * .88, r * .86, r * .55], None, 'moonhide', n=22, m=18, up=(0, 0, 1), group='body' if False else g, bias=-.02)
            for c in (-1.5, -.5, .5, 1.5):
                o = np.array([c * .36 + sd * .15, 0, ahead * 1.]); o = unit(o); q = ft + [c * 1.15, -1.0, ahead * 1.9]; b.horn([q, q + o * 2.5 + [0, .4, 0], q + o * 4.4 + [0, -1.8 + .6 * abs(c) * 0, 0]], [1.0, .8, .1], 'claw-ice', n=10, m=8, bias=.02, group=g + 'c')
    whole(b, spin(-rear, 0, 0), (0, 4, -12), (0, 0, Z))
    if pose == 'faint': whole(b, spin(0, 0, [.12, .95, 2.35, 2.95][i % 4]), (0, 14, 0), ground=True)
    for v in b.v: v[:, 1] = np.maximum(v[:, 1], .1)
    return b
KITH = {48: dict(make=moonlumber, size=(104, 76, 54), own=True, face=((0, 17.5, 12), 1.45, 34))}
