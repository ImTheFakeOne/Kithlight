"""Puddlop: a pond snail with its own puddle under it."""
import numpy as np
from pen import *; from parts import *
Mat('snail', ['#14202c', '#24394a', '#3a586a', '#587c88', '#7da2a4', '#a7c5ba', '#d3e2cd', '#f4f6e4'], gloss=.22, lo=.22, hi=1.12, tight=.965)
Mat('sole', ['#2a2c38', '#565a66', '#8d9291', '#c0c1b2', '#e6e2cb', '#faf6e2'], hi=1.0)
Mat('whorl', ['#0e1226', '#171f41', '#21325f', '#2f4c80', '#456f9f', '#6f9dbb', '#abcdd0', '#e2f0e2'], gloss=.34, lo=.22, hi=1.14, tight=.962)
Mat('ochre', ['#35180f', '#6a3519', '#a35f26', '#d39238', '#efc268', '#ffeab0'], gloss=.2, hi=1.08)
Mat('puddle', ['#1b3a5a', '#28597f', '#3a7ea3', '#5ba6bd', '#93cfd0', '#dff5ea'], n=6, lo=.2, hi=.95, glow=True)
OCH, WH = NAMES['ochre'], NAMES['whorl']
def puddlop(pose='idle', t=0.):
    b = Body(); w2 = 2 * np.pi * t; i = int(t * {'attack': 4, 'faint': 4, 'hurt': 2, 'sleep': 2}.get(pose, 1) + .01); idle, walk = pose == 'idle', pose == 'walk'
    hide = {'faint': [.35, .75, 1., 1.][i % 4], 'sleep': .92, 'hurt': [.5, .22][i % 2]}.get(pose, 0.); long_ = (.5 + .5 * np.sin(w2)) * walk * 2.6 + {'attack': [-2.5, -3.5, 5.5, 1.5][i % 4]}.get(pose, 0) + .3 * np.sin(w2) * idle; rear = {'attack': [2.5, 5, -.5, 0][i % 4]}.get(pose, 0); tilt = {'attack': [-.12, -.20, .22, .05][i % 4], 'hurt': [-.16, -.05][i % 2], 'faint': [0, .15, .25, .28][i % 4]}.get(pose, 0) + .05 * np.sin(w2) * (idle or walk)
    # the puddle: a flat lens of water, ringed
    a = np.linspace(0, 2 * np.pi, 61); r = np.linspace(0, 1, 26)[:, None]; rim = 1 + .05 * np.sin(3 * a + .6) + .035 * np.sin(5 * a + w2 * 0); PX_, PZ = 12.5, 17.5
    P = np.stack([np.sin(a) * r * rim * PX_, np.broadcast_to(.16 * (1 - r**4), (26, 61)) + .0, np.cos(a) * r * rim * PZ - .5], 2)
    def water(q): d = np.hypot(q['p'][:, 0] / PX_, (q['p'][:, 2] + .5) / PZ); w = (d * 3.1 - t * (1 if idle or walk else 0)) % 1; return .38 + .20 * smooth(-np.abs(w - .5), -.13, -.05) * (d < .95) + .34 * (d > .93) + .12 * smooth(-q['p'][:, 0] - q['p'][:, 2] * .3, 0, 9)
    b.grid(P, 'puddle', tex=water, wrap=True)
    # foot and body: one long muscle, frilled along the edge
    fz, bz = 11.5 * (1 - .55 * hide) + long_, -14.0 * (1 - .25 * hide) + long_ * .25; zz = np.linspace(bz, fz, 7); wave = lambda z: .35 * np.sin(z * .55 - w2 * 2) * walk
    b.loft([[0, .9 + wave(z) * .5, z] for z in zz], [.6, 3.4, 5.3, 6.2, 6.0, 5.2, 2.6], [.4, .7, .85, .9, .9, .85, .6], 'sole', n=34, m=24, sq=2.6, group='foot', tex=lambda q: q['L'] - .12 * smooth(np.sin(q['u'] * 62), .3, .9) * (np.abs(q['v'] - .5) < .33))
    HX = lambda k: mix((0, 9.4 + rear, 12.6 + long_), (0, 5.0, 6.0), hide)
    top = np.array(HX(0)); b.loft([[0, 1.5, bz + 1.5], [0, 2.6, -7], [0, 4.0, 0], [0, 4.4 + rear * .3, 6.0 + long_ * .5], mix((0, 6.6 + rear * .7, 10.2 + long_ * .9), (0, 4.4, 5.0), hide), top + [0, -.6, .4], top + [0, -1.4, 2.6 * (1 - hide * .5)]], [.8, 3.2, 4.4, 4.5, 3.9, 3.5, 2.2], [.6, 1.9, 3.0, 3.6, 3.8, 3.6, 2.2], 'snail', n=40, m=30, group='body', tex=lambda q: q['L'] + .05 * np.sin(q['u'] * 44 + 3 * np.sin(q['v'] * 22)) * (np.abs(q['v'] - .5) < .4))
    # head: eyes on two stalks, two short feelers, a small mouth
    look = .16 * np.sin(w2) * idle; h = turned(top, -.05 + .1 * rear / 5 + .25 * hide, look)
    for sd in (-1, 1):
        sw = .5 * np.sin(w2 + sd * .8) * (idle or walk); k = 1 - .97 * hide; e = h(sd * (3.6 + .3 * sw) * (1 - .35 * hide), 2.0 + 6.6 * k, 1.6 + .9 * k + sw * .7); b.loft([h(sd * 1.7, 1.4, .4), mix(h(sd * 2.6, 2.6 + 3.0 * k, .5), e, .25), e], [1.5, .95, .9], None, 'snail', n=16, m=14, up=(0, 0, 1), group='body', bias=.04); b.ball(e, 1.45, 'snail', group='body', bias=.05)
        eye(b, e + [sd * .35, .25, .45], h.d(sd * .62, .18, .72), 1.22, 'amber', look=h.d(0, 0, 1), shut=1 if hide > .7 else 0)
        f = h(sd * 2.3, -2.6 + .4 * sw, 2.2 + 2.6 * k); b.horn([h(sd * 1.3, -.4, 1.6), h(sd * 2.0, -1.0, 2.3 + 1.6 * k), f], .75, 'snail', tip=.6, n=9, m=10, group='body', bias=.03)
    b.loft([h(-1.1, -2.0, 2.3), h(0, -2.25, 2.75), h(1.1, -2.0, 2.3)], [.15, .3, .15], [.15, .22, .15], 'eye', n=8, m=8, bias=-.2)
    # shell: a real coil, each turn resting on the one below, leaning back
    drop = -1.6 * hide; c, s = np.cos(tilt - .30), np.sin(tilt - .30); base = np.array([0, 4.6 + drop + .25 * np.sin(w2) * idle, -3.6 + long_ * .22]); T = lambda v: base + np.array([v[0], v[1] * c - v[2] * s, v[2] * c + v[1] * s]); turns = 3.6; pts, rad = [], []
    for u in np.linspace(0, 1, 46): g = (1 - u)**1.18; th = u * turns * 2 * np.pi + .9; R = 4.9 * g + .1; pts.append(T(np.array([np.sin(th) * R, 4.4 + 17.5 * (1 - (1 - u)**1.35) , np.cos(th) * R]))); rad.append(5.3 * g + .35)
    def coil(q): v = q['v']; band = np.abs((v - .60 + .5) % 1 - .5) < .068; band2 = np.abs((v - .84 + .5) % 1 - .5) < .03; grow = np.modf(q['u'] * 23)[0]; return q['L'] - .10 * smooth(-np.abs(grow - .5), -.12, -.03), np.where(band | band2, OCH, -1)
    n0 = len(b.parts); b.loft(pts, rad, np.array(rad) * .96, 'whorl', n=150, m=24, tex=coil, group='shell', up=(0, 1, 0))
    b.loft([T(np.array([0, 2 + 17 * x, 0])) for x in (0, .3, .7, 1)], [5.6, 5.6, 2.2, .3], None, 'whorl', n=14, m=20, up=(0, 0, 1), group='shell', bias=-.1); m = T(np.array([np.sin(.9) * 4.9, 4.2, np.cos(.9) * 4.9])); b.loft([m + [-1.4, -.4, .9], m + [0, 0, 1.4], m + [1.2, -.2, .9]], [2.0, 5.0, 2.0], [2.2, 5.0, 2.2], 'ochre', n=8, m=20, bias=-.05, group='lip') if False else None
    # drops that come along
    if walk or idle:
        for k in range(2): f = (t + k * .5) % 1; b.ball([(-8.6, 8.8)[k], .5 + 3.4 * np.sin(f * np.pi) * (1 if walk else .4), (-9, 3)[k] - 2 * f], [.62, .72, .62], 'puddle', bias=.2)
    return b
KITH = {25: dict(make=puddlop, size=(66, 62, 44), own=True, face=((0, 13.5, 9), 1.9, 36))}
