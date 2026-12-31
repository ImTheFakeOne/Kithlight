"""Cindrick: a field cricket with embers in its joints."""
import numpy as np
from pen import *; from parts import *
import kiln
Mat('char', ['#130b10', '#24131a', '#3d1d20', '#532725', '#6f382c', '#925036', '#bd7c52', '#e8b283'], gloss=.24, lo=.24, hi=1.26, tight=.962)
Mat('rust', ['#210d12', '#451619', '#6f241f', '#9b3a26', '#c45a30', '#e4843f', '#f8b66a', '#ffe0a8'], gloss=.26, lo=.24, hi=1.14, tight=.965)
Mat('wing', ['#160d12', '#2a171b', '#3d2222', '#58332b', '#774a35', '#9c6b46', '#c99a68'], gloss=.12, lo=.26, hi=1.22)
Mat('jet', ['#0f090e', '#1c1016', '#2e181d', '#472524', '#66382e', '#8e5640', '#bf8662', '#eebf96'], gloss=.26, lo=.24, hi=1.24, tight=.962)
Mat('forge', ['#1b0a10', '#381016', '#5c1a1b', '#872a20', '#b14428', '#d86c35', '#f3a357', '#ffd899'], gloss=.28, lo=.26, hi=1.22, tight=.965)
Mat('cinder', ['#120a10', '#21131a', '#371f21', '#54302a', '#784834', '#a26b48', '#cf9c6c'], gloss=.14, lo=.26, hi=1.2)
Mat('flame', ['#8a2318', '#d8481c', '#ff8a28', '#ffc24a', '#fff0a0'], n=5, lo=.2, hi=.8, glow=True)
EM = NAMES['ember']
def flame(b, at, h, w, t, seed=0):
    """A small flame of three tongues."""
    at = np.asarray(at, float)
    for k, (x, s, m) in enumerate(((0, 1., .30), (-.55, .62, .22), (.55, .70, .25))): f = .5 + .5 * np.sin(2 * np.pi * (t + k * .37 + seed)); q = at + [x * w, 0, 0]; b.loft([q, q + [.2 * w * np.sin(6.28 * t + k), h * s * .35, 0], q + [-.3 * w * np.sin(6.28 * t + k + 1), h * s * (.7 + .3 * f), 0]], [w * .55, w * .75, .1], None, 'flame', n=10, m=10, up=(0, 0, 1), group='flame', tex=lambda q_: .80 - .75 * q_['u'] + .18 * (q_['n'][:, 2] - .5))
VEINS = [[(1, 2.6), (8, 3.4), (18, 4.4)], [(5, 3.0), (9, 5.2), (17, 6.0)], [(1, 7.4), (8, 7.0), (18, 6.2)]]
def cindrick(pose='idle', t=0., old=False):
    """old: Emberjack, all leg, armoured and quick to burn."""
    b = Body(); O_ = 1. if old else 0.; CHAR, RUST, WING = ('jet', 'forge', 'cinder') if old else ('char', 'rust', 'wing'); w2 = 2 * np.pi * t; i = int(t * {'attack': 4, 'faint': 4, 'hurt': 2, 'sleep': 2}.get(pose, 1) + .01); idle, walk = pose == 'idle', pose == 'walk'; br = np.sin(w2) * idle
    jump = {'attack': [0, 8.5, 6.5, 0][i % 4]}.get(pose, 0) + (max(0, np.sin(w2)) * 3.6 if walk else 0); kick = {'attack': [0, 1, .7, .1][i % 4]}.get(pose, 0) + (max(0, np.sin(w2 + .5)) * .7 if walk else 0); pitch = {'attack': [.18, -.38, .20, .05][i % 4], 'hurt': [-.25, -.1][i % 2], 'sleep': .08}.get(pose, 0) - .20 * O_ * (pose not in ('sleep', 'faint', 'attack')) + (-.16 * np.sin(w2 + .9) if walk else 0); Z = {'attack': [-3.5, 0, 8, 3][i % 4], 'hurt': [-3, -1.5][i % 2]}.get(pose, 0); low = {'sleep': 3.4, 'attack': [2.2, 0, 0, 1.6][i % 4], 'faint': [1, 3, 0, 0][i % 4]}.get(pose, 0); over = {'faint': [.2, 1.3, 2.7, 3.0][i % 4]}.get(pose, 0); hot = .5 + .3 * np.sin(w2) * idle - .35 * (pose in ('faint', 'sleep'))
    c, s = np.cos(pitch), np.sin(pitch); co, so = np.cos(over), np.sin(over); Yc = 9.6; UP_ = 4.2 * O_ * (over == 0) * (1 - .75 * (pose == 'sleep'))
    def B(x, y, z):
        y, z = (y - Yc) * c - z * s, z * c + (y - Yc) * s; x, y = x * co - y * so, x * so + y * co; return np.array([x, y + Yc + UP_ - low + jump + br * .2 - (3.6 if over > 1.5 else 0), z + Z])
    # hind body in rings, the fire showing between them
    def rings(q): f = np.modf(q['u'] * 6)[0]; h_ = (f < .17) & (np.abs(q['v'] - .5) > .20); return np.where(h_, .25 + .5 * hot, q['L'] - .10 * smooth(f, .7, 1)), np.where(h_, EM, -1)
    b.loft([B(0, 8.6, -14.5 - 4 * O_), B(0, 9.0, -11 - 2.5 * O_), B(0, 9.4, -5), B(0, 9.8, 1.5), B(0, 10.2, 5)], np.array([1.2, 3.4, 4.5, 4.7, 3.6]) * (1 - .14 * O_), np.array([1.2, 3.1, 4.2, 4.4, 3.6]) * (1 - .10 * O_), RUST, n=36, m=28, up=B(0, 1, 0) - B(0, 0, 0), tex=rings, group='body')
    for sd in (-1, 1): b.horn([B(sd * .9, 9.0, -13.4), B(sd * 2.4, 9.8, -16.8), B(sd * 3.6, 11.4 + .4 * np.sin(w2 + sd), -20.2)], .52, CHAR, tip=.3, n=10, m=8)
    # wing cases, folded like a coat, with a bright vein along the edge
    U = B(0, 1, 0) - B(0, 0, 0); lift = {'attack': [0, 1, 1, .2][i % 4]}.get(pose, 0) + (.5 if walk and jump > 1 else 0)
    def vein(q):
        if old: d = np.max([near(q['u'] * 20, q['v'] * 10, l, .24, .08) for l in VEINS], 0); return np.where(d > 0, .15 + .45 * hot, q['L']), np.where(d > 0, EM, -1)
        v = q['v'] * 6 + q['u'] * 1.4; g = np.abs(np.modf(v)[0] - .5) * 2; return q['L'] + .10 * smooth(g, .72, .95), -np.ones(len(v))
    for sd in (-1, 1):
        r = B(sd * 1.6, 13.0, 3.0); e = B(sd * (2.0 + 5.5 * lift), 12.2 + 3.2 * lift, -12.8 - 5.5 * O_); b.loft([r, mix(r, e, .35) + U * .9 + (B(sd, 0, 0) - B(0, 0, 0)) * .8, mix(r, e, .75) + U * .35 + (B(sd, 0, 0) - B(0, 0, 0)) * .8, e], [2.2, 3.4, 3.0, .7], [1.5, 1.9, 1.3, .3], WING, n=24, m=22, up=U, tex=vein, group=f'wing{sd}', bias=.04 * (sd < 0))
    # saddle
    b.loft([B(0, 10.6, 1.6), B(0, 10.8, 3.4), B(0, 10.8, 7.0), B(0, 10.4, 8.4)], np.array([4.7, 5.4, 5.0, 4.2]) * (1 + .04 * O_), np.array([4.5, 5.2, 4.9, 4.0]) * (1 + .10 * O_), CHAR, n=20, m=30, up=U, sq=2.3, group='saddle', tex=lambda q: q['L'] + .10 * smooth(-np.abs(q['u'] - .12), -.08, -.03) - .08 * smooth(-np.abs(q['v'] - .5), -.03, -.01))
    if old:  # plates of the saddle drawn out into spines
        for z, l_ in ((3.0, 4.6), (6.6, 3.8)): b.horn([B(0, 15.0, z + .8), B(0, 17.4, z - .6), B(0, 15.6 + l_, z - 3.4)], 1.35, CHAR, n=12, m=10, bias=.08, tip=.08)
        for sd in (-1, 1): b.horn([B(sd * 4.6, 12.4, 3.4), B(sd * 7.0, 13.6, 2.2), B(sd * 8.8, 15.6, -.6)], 1.25, CHAR, n=12, m=10, bias=.08, tip=.08)
    # head: a smooth round helmet, face straight down
    nod = pitch + .06 * br + .16 * O_ * (over == 0) + {'sleep': .30, 'attack': [.1, -.1, .35, 0][i % 4]}.get(pose, 0); h = turned(B(0, 10.8, 11.0), nod, .14 * np.sin(w2) * idle, over, size=1 - .08 * O_)
    b.loft([h(0, .2, -3.6), h(0, .7, -1.6), h(0, .3, 1.0), h(0, -.7, 2.9), h(0, -2.2, 3.5)], [3.9, 4.6, 4.5, 3.4, 1.7], [4.0, 4.9, 4.8, 3.6, 1.8], RUST, n=28, m=32, sq=2.2, up=h.d(0, 1, 0), group='head', tex=lambda q: q['L'] - .16 * smooth(-np.abs(np.abs(q['v'] - .5) - .10), -.035, -.012) * (q['u'] < .72))
    b.loft([h(-1.6, -3.0, 2.6), h(0, -3.4, 3.7), h(1.6, -3.0, 2.6)], [.8, 1.2, .8], [1.0, 1.3, 1.0], CHAR, n=12, m=12, bias=.05)
    for sd in (-1, 1):
        (b.loft([h(sd * 2.5, 3.0, -.4), h(sd * 4.2, 2.4, 1.2), h(sd * 3.6, 1.0, 3.2)], [.5, .8, .2], [.4, .5, .15], RUST, n=12, m=10, bias=.14, group='head') if old else None); eye(b, h(sd * 3.55, .5, 1.35), h.d(sd * .86, .16, .48), 1.42 - .1 * O_, 'amber', look=h.d(0, 0, 1), shut=1 if pose in ('sleep', 'faint') else 0); (b.horn([h(sd * 1.6, -3.0, 3.0), h(sd * 2.7, -3.9, 4.6), h(sd * 1.6, -4.4, 6.3)], .95, CHAR, tip=.1, n=12, m=9, bias=.12) if old else None); b.horn([h(sd * 1.5, -3.2, 2.9), h(sd * 2.2, -4.6, 4.0), h(sd * 1.6, -5.8 + .3 * np.sin(w2 * 2 + sd), 4.6)], .5, CHAR, tip=.7, n=8, m=8, bias=.1)
        sw = 1.4 * np.sin(w2 + sd * .9) * (idle or walk); dr = -3.0 * O_ * (pose not in ('sleep', 'faint')) + 7 * (pose == 'sleep') + 3 * (pose == 'hurt') + 5 * lift; a = [h(sd * 1.3, 2.7, 3.0), h(sd * 2.6, 6.2 - dr * .3, 6.0), h(sd * (4.6 + sw * .3), 10.4 - dr * .8 + sw * .3, 6.4 - dr * .2), h(sd * (6.8 + sw * .6), 13.6 - dr * 1.3 + sw, 3.0 - dr * .6)]
        b.loft(a, [.75, .5 + .05 * O_, .42 + .04 * O_, .42], None, CHAR, n=26, m=8, up=(0, 0, 1), bias=.1); b.ball(a[-1], [.95, 1.05, .95], 'ember', bias=-.25 + .30 * hot)
    # legs: four thin ones, and the pair that sings
    for sd in (-1, 1):
        for j, (hz, fz, out) in enumerate(((6.2, 11.0 + 2.5 * O_, 7.4 + 1.4 * O_), (2.2, .5 - 1.0 * O_, 9.4 + 1.6 * O_))):
            ph = (t + (.5 if (j + (sd > 0)) % 2 else 0)) % 1; st = 2.2 * np.cos(2 * np.pi * ph) * walk; lf = max(0, np.sin(2 * np.pi * ph)) * walk * 2
            hp = B(sd * 2.8, 8.0, hz)
            if over > 1: ft = B(sd * out * .55, 1.0 - 2.4 * (j == 0), hz + 1.5); kn = B(sd * out * .75, 4.4, hz + .5)
            else: air = min(1, jump / 5); ft = mix([sd * out, .4 + lf, fz + st + Z * .5], B(sd * out * .8, 4.0, fz - 3), air); kn = mix(hp, ft, .52) + [sd * .8, 3.6 + 1.2 * O_ - low * .3, .4]
            b.loft([hp, mix(hp, kn, .5) + [0, .3, 0], kn], [.95, 1.05, .7], None, CHAR, n=10, m=10, up=(0, 0, 1), bias=.04); b.loft([kn, mix(kn, ft, .6), ft], [.68, .55, .4], None, CHAR, n=10, m=10, up=(0, 0, 1), bias=.02); b.ball(kn, .80, 'ember', bias=-.50 + .3 * hot); d = unit((ft - kn) * [1, 0, 1]); b.horn([ft, ft + d * 1.6 + [0, -.1, 0]], .42, CHAR, n=5, m=8, tip=.4)
        rub = .9 * np.sin(2 * w2 + sd * 1.5) * idle; hp = B(sd * 4.0, 8.8, -3.0)
        if over > 1: kn, ft = B(sd * 6.0, 14.5, -9.5) * [1, 1, 1], B(sd * 6.8, 3.4, -12.0); kn = B(sd * 6.6, 3.0, -8.6)
        else: kn = mix(np.array(B(sd * 7.2, 18.4 + 2.6 * O_ + low * .9 + rub, -9.4 - 2.6 * O_ + rub * .3)), B(sd * 6.2, 6.4, -13.5), kick); ft = mix([sd * (7.6 + 1.0 * O_), .5, -13.0 - 3.5 * O_ + 1.2 * rub + Z * .4 + 2 * (idle == 0)], B(sd * 6.6, 3.0, -25.0 - 6 * O_), kick)
        L = unit(kn - hp); b.loft([hp - L * .8, mix(hp, kn, .28), mix(hp, kn, .62), kn], [1.4, 2.0, 1.45, .8], [1.9, 3.3, 2.1, 1.0], RUST, n=26, m=20, up=(0, .3, 1), group=f'hind{sd}', bias=.03, tex=lambda q: q['L'] - .13 * smooth(np.sin(q['u'] * 34 + 3 * np.abs(q['v'] - .5)), .35, .95) * (q['u'] > .14) * (q['u'] < .72))
        b.ball(kn, [1.2, 1.2, 1.3], 'ember', bias=-.38 + .4 * hot); b.loft([kn, mix(kn, ft, .5), ft], [.72, .66, .5], None, CHAR, n=16, m=10, up=(0, 0, 1), bias=.08)
        D = unit(ft - kn); bk = unit(np.cross(D, [1, 0, 0])); bk = bk if bk[2] < 0 else -bk
        for f in (.36, .54, .72, .88): q = mix(kn, ft, f); b.horn([q, q + bk * 1.5 * (1 + .7 * O_) + D * .9 * (1 + .5 * O_)], .36 + .14 * O_, CHAR, n=5, m=7, tip=.1, bias=.14)
        d = unit((ft - kn) * [1, 0, -1] + [0, 0, .5]) if kick < .3 else D; b.loft([ft, ft + d * 2.6], [.5, .35], None, CHAR, n=6, m=8, up=(0, 1, .01), bias=.05)
        if old and pose not in ('sleep', 'faint'): flame(b, kn + [0, .8, 0], 7.0 if pose == 'attack' else 5.6, 1.55, t, .2 + .3 * (sd > 0))
        elif old: pass
        elif sd < 0 and (idle or pose == 'attack') : flame(b, kn + [0, .8, 0], 4.6, 1.15, t, .2)
        elif sd > 0 and pose == 'attack': flame(b, kn + [0, .8, 0], 5.0, 1.2, t, .6)
        elif sd > 0 and walk: flame(b, kn + [0, .8, 0], 3.8, 1.0, t, .4)
    for v in b.v: v[:, 1] = np.maximum(v[:, 1], .1)
    return b
KITH = {27: dict(make=cindrick, size=(74, 66, 48), own=True, face=((0, 12.5, 8.5), 2.0, 36)), 28: dict(make=lambda p, t: cindrick(p, t, True), size=(120, 104, 74), own=True, grow=1.5, face=((0, 19.5, 11), 1.35, 36))}
