"""Thornwold: an old stag the forest has grown over."""
import numpy as np
from pen import *; from parts import mix, spin
Mat('coat', ['#110d16', '#21161f', '#362529', '#503530', '#6f4a3a', '#926a4a', '#b8905f'], hi=1.12)
Mat('moss', ['#0a131a', '#112631', '#18383d', '#235048', '#36684f', '#5b8558', '#94a668'], hi=1.12)
Mat('bark', ['#17121a', '#30262b', '#514140', '#78644f', '#a08a68', '#c6b088', '#e6d8ae'], hi=1.0)
Mat('hoof', ['#0e0b12', '#1a141d', '#2e232b', '#4c3b3f', '#7d655a', '#a98f79'], gloss=.2, hi=1.1)
Mat('wisp', ['#16302a', '#4f9a4a', '#a8dc58', '#e6fb9a', '#fbffe0'], glow=True, n=4, lo=.25, hi=.8)
Mat('pit', ['#0b0910', '#120d14', '#1d151b', '#2b1f22'], n=3, lo=.5, hi=.9)
Mat('haw', ['#2a0c18', '#5e1524', '#a02a2c', '#d8563c', '#f39a72'], n=6, gloss=.3)
H = lambda *a: np.modf(np.abs(np.sin(sum(x * k for x, k in zip(a, (12.9898, 78.233, 37.719)))) * 43758.5453))[0]
def fur(across, along, a=.05):
    """Hair laid in long soft hanks, only just seen."""
    return lambda q: q['L'] + a * np.sin(q['v'] * across * 1.9 + 2.2 * np.sin(q['u'] * along * .7)) * np.sin(q['u'] * along * 1.3 + q['v'] * 5)
far = lambda q: .20 * np.clip(-q['z'] * 2.2, 0, 1) - .05 * np.clip(q['z'], 0, 1)
grain = lambda n, a=.09: (lambda q: q['L'] - far(q) - a * smooth(np.abs(np.modf(q['v'] * n + .15 * np.sin(q['u'] * 9))[0] - .5) * 2, .6, .95))
def tuft(b, base, tip, w, mat, group=None, bias=0, sag=1.6, thick=.42, out=(0, 0, 1)):
    base, tip = np.asarray(base, float), np.asarray(tip, float); o = np.asarray(out, float); mid = (base + tip) / 2 + o * sag
    b.loft([base, mid, tip], [w * .8, w, .15], [w * thick, w * thick, .1], mat, n=9, m=10, up=o + [.01, .02, 0], bias=bias, group=group)
def limb(b, j, r, mats, **k):
    """Thick meat above, bone and sinew below."""
    j = [np.asarray(x, float) for x in j]; n = len(j)
    b.loft(j[:n-2] , r[0][0], r[0][1], mats[0], n=20, m=16, up=(0, 0, 1), **k)
def thornwold(pose='idle', t=0.):
    b = Body(); w2 = 2 * np.pi * t; idle, walk = pose == 'idle', pose == 'walk'; br = np.sin(w2) * idle; i = int(t * {'faint': 4, 'sleep': 2}.get(pose, 1) + .01); lie = {'sleep': 1., 'faint': [.12, .5, .9, 1.][i % 4]}.get(pose, 0.); dead = pose == 'faint'; dip = -np.cos(2 * w2) * .7 * walk; Y = 41 - 29.5 * lie + dip + br * .25; sway = np.sin(w2) * .5 * walk
    nod = {'attack': [-.2, .1, .75, .35]}.get(pose, [0])[int(t * 4) if pose == 'attack' else 0] + .03 * br + .05 * np.sin(2 * w2) * walk + (.62 if dead else .16) * lie
    # trunk: deep in the chest, tucked at the loin
    P = [[0, Y - 1, -25], [sway, Y + .5, -20], [sway, Y - .5, -10], [0, Y - .8, 2], [0, Y - .3, 12], [0, Y - .5, 20]]
    b.loft(P, [3.0, 7.8, 7.2, 9.4 + br * .2, 8.6, 4.5], [4.0, 9.2, 8.0, 12.6, 13.2, 8.0], 'coat', n=36, m=32, sq=2.2, tex=fur(34, 9), group='trunk')
    # neck and head
    c, s = np.cos(nod), np.sin(nod); piv = np.array([0, Y + 3, 14.]); R = lambda v: piv + 0 * piv + np.array([v[0], (v[1] - 3) * c - (v[2] - 14) * s, (v[2] - 14) * c + (v[1] - 3) * s])
    N = [R(v) for v in ([0, -1, 11], [0, 5, 19], [0, 11, 26], [0, 16.5, 30])]; b.loft(N, [7.6, 6.4, 4.8, 3.9], [12.8, 9.8, 7.0, 4.8], 'coat', n=22, m=26, up=(0, .7, -.7), tex=fur(26, 7), group='trunk')
    R0 = R; R = lambda v: R0(np.asarray(v, float) + [0, -3.5, 3.5])
    hd = [R(v) for v in ([0, 21.5, 23], [0, 22, 27], [0, 19.6, 32.5], [0, 16.2, 38.5], [0, 14.6, 41.3])]
    def face(q): m = np.where((np.abs(q['v'] - .5) < .13 + .03 * np.sin(q['u'] * 20)) & (q['u'] > .22) & (q['u'] < .88), NAMES['bark'], -1); return q['L'] + .04, np.where(q['u'] > .93, NAMES['hoof'], m)
    b.loft(hd, [3.4, 4.7, 3.7, 2.6, 1.9], [3.6, 4.9, 3.9, 2.7, 1.8], 'coat', n=26, m=24, sq=2.4, tex=face, group='head')
    b.loft([R([0, 17.8, 27]), R([0, 14.8, 33]), R([0, 12.9, 38.8])], [2.9, 2.0, 1.2], [2.8, 1.8, 1.0], 'coat', n=12, m=14, group='jaw', bias=-.06)
    for sd in (-1, 1):
        b.ball(R([sd * 3.9, 21.4, 30.0]), [1.4, 1.9, 2.6], 'pit'); (None if lie > .5 else b.ball(R([sd * 4.6, 21.1, 30.4]), [.95, .95, 1.5], 'wisp', bias=-.12))
        b.loft([R([sd * 2.6, 24.6, 27.5]), R([sd * 4.5, 23.8, 29.6]), R([sd * 3.8, 21.6, 33.2])], [.9, 1.15, .5], [.8, .9, .4], 'bark', n=10, m=10, bias=.05)
        fl = .6 * np.sin(w2 + 1) * idle; b.loft([R([sd * 3.4, 23.6, 23.8]), R([sd * 7.6, 24.6 + fl, 21.6]), R([sd * 11.4, 23.2 + fl * 1.6, 20.0])], [.9, 2.3, .2], [.7, .8, .15], 'coat', n=12, m=12, up=(0, .5, .8), bias=.04)
        # antlers: heavy, thorned, never the same on both sides
        k = 1.0 if sd > 0 else .94; A = lambda x, y, z: R([sd * x * k, 25 + (y - 25) * k, z])
        beam = [A(2.0, 24.5, 25.5), A(5.4, 29.5, 22.5), A(12.5, 36, 18.5), A(19.0, 44.0, 18.5), A(20.6, 53, 21.0), A(18.5, 61, 24.5)]; b.loft(beam, [2.0, 1.75, 1.6, 1.45, 1.15, .25], None, 'bark', n=36, m=12, tex=grain(3), bias=.03)
        tines = [((2, 24.6, 25), (4.5, 27.5, 31), (6.0, 33, 36.5), 1.25), ((8.6, 33, 20.8), (12, 34.5, 27), (13.6, 40, 31.5), 1.15), ((16.2, 40.2, 18.4), (22.5, 42.5, 16.5), (27.5, 49, 16), 1.2), ((19.9, 47.5, 19.2), (25.4, 52.5, 20), (27, 60, 20.5), 1.05), ((20.3, 54.5, 21.8), (15.2, 57, 19.5), (12.4, 63, 18), .95), ((10.5, 35, 19.8), (9.5, 41, 15), (11, 47.5, 12), 1.05)]
        for a0, a1, a2, r in (tines[:5] if sd > 0 else tines[:4]): b.horn([A(*a0), A(*a1), A(*a2)], [r, r * .85, .15], 'bark', n=14, m=9, bias=.05, tex=lambda q: q['L'] - far(q))
        for a0, d in (((7, 31.5, 21.4), (-2.6, 2.6, -.8)), ((14, 38, 18.5), (2.9, -2.0, 1)), ((20.4, 50.5, 20.2), (-3.0, .8, 1.5)), ((23.6, 50.8, 19.7), (2.7, -.6, 0))): a0 = np.array(a0); b.horn([A(*a0), A(*(a0 + d))], .75, 'bark', n=5, m=7, bias=.1)
        # hanging moss and a few haws
        for j, (a0, ln) in enumerate((((9.5, 33.6, 20.2), 8), ((13.8, 37.4, 18.4), 10), ((21.0, 42, 17.0), 7), ((19.3, 45, 18.7), 6))):
            if (j + (sd > 0)) % 4 == 3: continue
            q = A(*a0); sw = (.7 * np.sin(w2 + j) if idle else 1.2 * np.sin(2 * w2 + j)); tuft(b, q + [0, .6, 0], q + [sw, -ln, -.4 + sw * .5], 1.7, 'moss', bias=.05 - .06 * (j % 2), sag=.3)
        for a0 in ((16, 39.4, 19.6),)[:sd > 0]: b.ball(A(*a0), 1.15, 'haw', bias=.1)
    # ruff and mantle: hanks of moss, longest at the throat
    rng = np.random.default_rng(5)
    for row, (u, ln, nn) in enumerate(((.0, 15, 6), (.27, 14, 6), (.52, 11, 4), (.76, 8, 3))):
        cen = N[0] * (1 - u) + N[-1] * u + [0, -np.sin(u * np.pi) * 1.0, np.sin(u * np.pi) * 1.0]; wd, hg = np.interp(u, [0, .33, .66, 1], [8.0, 6.8, 5.2, 4.2]), np.interp(u, [0, .33, .66, 1], [11.8, 9.2, 6.8, 5])
        for i in range(-nn, nn + 1):
            a = i / nn * 2.75 + (row % 2) * .16; o = np.array([np.sin(a), -np.cos(a) * .7 * -1 * -1, np.cos(a) * .7]); base = cen + [np.sin(a) * wd, -np.cos(a) * hg * .55, np.cos(a) * hg * .60]; fl = .7 * np.sin(w2 + i * .7 + row) * (idle or walk)
            tuft(b, base + [0, 2.0, 0], base + [np.sin(a) * 1.6 + fl * .5, -ln * (.8 + .4 * rng.random()), np.cos(a) * 1.0 - 1.4 + fl * .4], 3.6 - row * .3, 'moss', group=f'ruff{row}', bias=(rng.random() - .5) * .18 + .04 * row - .05, sag=1.2, out=unit(o))
    for sd in (-1, 1):  # and over the shoulder
        for y, z, ln in ((8, 9, 11), (5, 13, 13), (1, 10, 11), (-1, 14, 13), (7, 5, 10)): tuft(b, [sd * (9.4 - max(y, 0) * .25), Y + y, z], [sd * 9.8, Y + y - ln, z - 3], 3.4, 'moss', group='ruff0', sag=1.4, out=(sd, .1, 0), bias=.05 * np.sin(z * 3))
    for i, z in enumerate(np.linspace(12, -20, 8)):  # mantle over the back, thin toward the rump
        for sd in (-1, 1):
            w = np.interp(z, [-25, -20, -10, 2, 12], [3, 7.8, 7.4, 10.4, 10.2]); ht = np.interp(z, [-25, -20, -10, 2, 12], [4, 9.6, 8.6, 13.2, 13.8]); a = .55 + .25 * (i % 2); ln = np.interp(z, [-20, 12], [6, 13]) * (.75 + .5 * rng.random()); base = np.array([sd * np.sin(a) * w, Y + np.cos(a) * ht, z])
            tuft(b, [sd * .8, Y + ht + .4, z + 1], base + [sd * 1.0, -ln * .55, -2.2], 3.3, 'moss', group='mantle', bias=(rng.random() - .5) * .16 - .05, sag=1.5, out=(sd * .7, .7, 0))
    for z, r, ln in ((14, 1.3, 7), (8, 1.5, 9), (2, 1.4, 8), (-4, 1.2, 6.5), (-10, 1.1, 5), (-16, .9, 3.8)): ht = np.interp(z, [-20, -10, 2, 14], [8.5, 7.5, 11, 11]); b.horn([[0, Y + ht - 1, z], [0, Y + ht + ln * .5, z - 1.5], [0, Y + ht + ln, z - 4.5]], [r, r * .7, .1], 'bark', n=10, m=9, bias=.05)
    tl = .8 * np.sin(w2) * idle; tuft(b, [0, Y + 4, -23.5], [tl, Y - 6, -27.5], 2.6, 'coat', sag=-1.5, bias=.04); tuft(b, [0, Y + 5, -23], [tl, Y - 2, -28], 1.9, 'moss', sag=-1.5)
    # legs
    for sd in (-1, 1):
        for front in (True, False):
            ph = (t + {(True, 1): 0, (False, -1): .25, (True, -1): .5, (False, 1): .75}[(front, sd)]) % 1; st = lf = 0
            if walk: st = np.interp(ph, [0, .62, 1], [1, -1, 1]) * 7.5; lf = np.sin((ph - .62) / .38 * np.pi) * 5.5 if ph > .62 else 0
            else: st = {(True, 1): 1.8, (True, -1): -1.6, (False, 1): -2.6, (False, -1): 2.0}[(front, sd)]
            fold = lf / 5.5
            if front:
                x = sd * 6.0; foot = np.array([sd * 5.8, 1.6 + lf, 13 + st]); hip = np.array([x, Y - 2, 12.5]); elb = np.array([x * 1.08, Y - 12.5, 10.5 + st * .18]); knee = np.array([x * 1.03, 18 + lf * .9 + dip * .4, 13.5 + st * .62 + fold * 3]); fet = foot + [0, 3.4, -1.2 - fold * 1.5]
                x_ = sd * 8.2; elb, knee, fet, foot = (mix(p, q, lie) for p, q in ((elb, [x_, 5.6, 7.5]), (knee, [x_ * 1.05, 2.6, 19.5]), (fet, [x_ * .92, 2.2, 10.5]), (foot, [x_ * .9, 1.6, 8.0])))
                b.loft([hip + [0, 5, -1], hip, elb], [3.4, 4.5, 2.7], [4.5, 6.2, 3.4], 'coat', n=16, m=18, up=(0, 0, 1), tex=fur(18, 5), group='trunk', bias=.03)
                b.loft([elb + [0, 1, 0], elb * .6 + knee * .4, knee], [2.6, 2.1, 1.7], [3.1, 2.4, 1.9], 'coat', n=12, m=14, up=(0, 0, 1), group=f'leg{sd}{front}')
            else:
                x = sd * 5.6; foot = np.array([sd * 5.8, 1.6 + lf, -20.5 + st]); hip = np.array([x, Y + 1, -17.5]); stf = np.array([x * 1.25, Y - 11, -13.5 + st * .3]); hock = np.array([x * 1.08, 19 + lf * .8, -24.5 + st * .7]); fet = foot + [0, 3.6, -1.4 - fold * 1.5]; knee = hock
                x_ = sd * 9.4; stf, hock, fet, foot = (mix(p, q, lie) for p, q in ((stf, [x_, 7.0, -7.0]), (hock, [x_ * 1.08, 2.8, -20.5]), (fet, [x_ * 1.0, 2.2, -8.5]), (foot, [x_ * 1.0, 1.6, -5.6]))); knee = hock
                b.loft([hip + [0, 4, 0], hip + [sd * .8, -3, .8], stf], [3.0, 4.6, 2.9], [5.5, 7.6, 4.0], 'coat', n=16, m=18, up=(0, 0, 1), tex=fur(18, 5), group='trunk', bias=.03)
                b.loft([stf + [0, 2, 0], stf * .5 + hock * .5 + [0, 0, -.6], hock], [2.8, 2.2, 1.6], [3.9, 2.7, 1.9], 'coat', n=14, m=14, up=(0, 0, 1), group=f'leg{sd}{front}')
            b.ball(knee, [1.75, 1.9, 2.0], 'coat', group=f'leg{sd}{front}', bias=.05)
            b.loft([knee, knee * .5 + fet * .5, fet], [1.55, 1.25, 1.45], [1.7, 1.35, 1.6], 'coat', n=12, m=12, up=(0, 0, 1), group=f'leg{sd}{front}', bias=-.10)
            for k in range(3): a = (k - 1) * 1.1; tuft(b, fet + [np.sin(a) * 1.2, 1.4, np.cos(a) * -1], fet + [np.sin(a) * 2.4, -2.6, -np.cos(a) * 1.6 - .4], 1.3, 'moss' if front else 'coat', sag=.4, bias=.02)
            for k in (-1, 1): b.loft([fet + [k * .7, -.6, .4], (fet + foot) / 2 + [k * .95, -.4, 1.0], foot + [k * 1.05, -1.0, 2.0]], [1.1, 1.35, .9], [1.2, 1.5, .8], 'hoof', n=9, m=10, up=(0, 1, .3))
    # the whole of it leans into a charge, back from a blow, and over when it is spent
    k = int(t * {'attack': 4, 'hurt': 2}.get(pose, 1) + .01); ang, push, roll = {'attack': ([-.07, -.12, .10, .03][k % 4], [-4, -6, 10, 4][k % 4], 0), 'hurt': ([-.14, -.05][k % 2], [-5, -2][k % 2], 0), 'faint': (0, 0, [.02, .06, .12, .15][i % 4])}.get(pose, (0, 0, 0)); M = spin(ang, 0, roll)
    for v in b.v: v[:, :3] = v[:, :3] @ M.T + [0, 0, push]; v[:, 3:6] = v[:, 3:6] @ M.T; v[:, 1] = np.maximum(v[:, 1], .1)
    return b
KITH = {9: dict(make=thornwold, size=(150, 150, 122), grow=.94, own=True, face=((0, 55, 24), .98, 34))}
