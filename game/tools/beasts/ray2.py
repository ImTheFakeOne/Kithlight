"""Skerray and Thalassar: Skatelet grown up. The second long, dark and wary; the third as wide as a sail, crowned, with ribbons streaming from its wings."""
import numpy as np
from pen import *; from parts import *; import ray
Mat('deep', ['#090f22', '#0f1c3a', '#152b52', '#1d3f6e', '#2a5a8a', '#4180a6', '#6fafc0', '#b4dcd8'], gloss=.22, lo=.22, hi=1.22, tight=.97)
Mat('abyss', ['#070b1a', '#0c152e', '#132244', '#1b335d', '#25476f', '#36668c', '#5c93aa', '#a6cfd0'], gloss=.20, lo=.24, hi=1.32, tight=.968)
Mat('isobar', ['#24406a', '#3f6f96', '#6ba4b8', '#a5d0d0', '#dcf0e4'], hi=1.1)
Mat('storm-eye', ['#7a3a14', '#d9801f', '#ffc64a', '#fff2b0'], n=4, lo=.2, hi=.6, glow=True)
RIM, PALE, ISO = NAMES['rayrim'], NAMES['raypale'], NAMES['isobar']
K = {5: dict(Sp=37., F=19., B=-13., sweep=9., hump=5.6, fly=13., lift=6.5, tail=46., eye=1.25, mat='deep', head=1.12), 6: dict(Sp=56., F=31., B=-25., sweep=15., hump=10.5, fly=15., lift=13., tail=62., eye=1.75, mat='abyss', head=1.95)}
def bigray(no, pose='idle', t=0.):
    k = K[no]; b = Body(); w2 = 2 * np.pi * t; i = int(t * {'attack': 4, 'faint': 4, 'hurt': 2, 'sleep': 2}.get(pose, 1) + .01); big = no == 6; g = k['head']; M = k['mat']
    fly = k['fly'] * {'idle': 1 + .09 * np.sin(w2), 'walk': 1 + .07 * np.sin(w2 + 1), 'attack': [1.1, 1.3, 1.15 if big else .8, .95][i % 4], 'hurt': [.85, .95][i % 2], 'faint': [.75, .42, .17, .10][i % 4], 'sleep': .12 + .02 * i}[pose]; f_ = k['Sp'] / 27.5
    amp = f_ * {'idle': 3.0, 'walk': 6.2, 'attack': [7.5, 9, -5, 1][i % 4], 'hurt': [7, 3.5][i % 2], 'faint': [3, 1, 0, 0][i % 4], 'sleep': 0}[pose]; beat = w2 if pose in ('idle', 'walk') else np.pi / 2; lift = {'faint': [k['lift'] * .7, 2, -.8, -1.2][i % 4], 'sleep': -1.2, 'walk': k['lift'] * .7, 'attack': k['lift'] * [1, 1.1, .5, .8][i % 4]}.get(pose, k['lift']); pitch = {'attack': [.14, .26, -.30, -.1][i % 4], 'hurt': [.26, .1][i % 2]}.get(pose, .04); asleep = pose in ('sleep', 'faint')
    Sp, n, m = k['Sp'], 46, 121; a = np.linspace(-1, 1, m); A = np.abs(a); front = k['F'] * (1 - 1.02 * A**1.15) - k['sweep'] * A**2.2 + 5.0 * g * np.exp(-(A / (.10 if big else .11))**2) + 2.4 * f_ * np.sin(np.pi * np.minimum(A * 1.1, 1))**2; back = k['B'] * (1 - A**1.35) - k['sweep'] * 1.05 * A**2.0 - 4.4 * f_ * np.sin(np.pi * np.minimum(A * 1.22, 1))**2; back = np.minimum(back, front - .15)
    wave = lambda A, z: lift * A**1.9 + amp * A**1.5 * np.sin(beat - 2.1 * A + z * .045 / f_)
    def skin(top):
        c = np.linspace(0, 1, n)[:, None]; z = front * (1 - c) + back * c; prof = (np.maximum(c**1.25 * (1 - c)**1.35, 0) / .1555)**.82; hump = k['hump'] * np.exp(-(A / .155)**2) + 2.7 * f_ * np.exp(-(A / .36)**2) + 1.0 * (1 - A**3) + .12
        return np.stack([np.broadcast_to(a * Sp * (1 - .05 * abs(amp) / 8 * A), z.shape), wave(A, z) + prof * hump * (1 if top else -.42), z], 2)
    def hide(q):
        A_, c = np.abs(q['v'] * 2 - 1), q['u']; L = q['L'] - .13 * smooth(-np.abs(A_ - .25 - .05 * np.sin(c * 4)), -.04, -.008) * (c > .16) * (c < .9); m_ = np.full(len(L), -1); X, Z = A_ * Sp, (c - .5) * 24 * f_ * (1 - .55 * A_)
        if not big:
            d = np.hypot(X - 19, Z); L = L - .30 * smooth(-np.abs(d - 5.2), -1.4, -.6); m_ = np.where(((d < 3.4) & (d > 1.7)) | (np.hypot(X - 13.5, Z + 6) < 1.1) | (np.hypot(X - 26.5, Z + 1.5) < 1.2) | (np.hypot(X - 25, Z - 5) < .9), RIM, m_)
        else:  # lines of pressure round two still points, as on a chart of the weather
            d = np.hypot(X - 30, (Z - 1) * 1.05); r = d + .7 * np.sin(np.arctan2(Z, X - 30) * 3); m_ = np.where((np.abs(r - 7.4) < .62) | (np.abs(r - 11.8) < .52), ISO, m_); m_ = np.where((d < 3.8) & (d > 1.8), RIM, m_); L = L - .22 * smooth(-d, -5.2, -3.6)
        m_ = np.where((A_ > .925 - .05 * np.sin(c * 3.1)) | ((c > .962 - .08 * smooth(A_, .4, .9)) & (A_ > .16)) | ((c < .030 + .05 * smooth(A_, .55, .95)) & (A_ > .42)), RIM, m_); return L, m_
    stiff = {}  # parts that move whole when the neck lifts, and where they sit
    def rig(z, f): n0 = len(b.v); f(); stiff.update({j: z for j in range(n0, len(b.v))})
    b.grid(skin(True), M, tex=hide, group='disc'); b.grid(skin(False), 'raypale', group='under', bias=-.10)
    for sd in (-1, 1): b.loft([[sd * 3.2 * g, .6, k['B'] * .75], [sd * 6.8 * g, .5 + .4 * np.sin(beat), k['B'] - 5.5 * g], [sd * 7.6 * g, .3, k['B'] - 12 * g]], [2.0 * g, 3.2 * g, .3], [1.0 * g, .7 * g, .15], M, n=16, m=14, bias=.02)
    # tail: ringed, longer, with a sail at its root and a barbed fork
    up = 0 if asleep else 1; TL = k['tail']; sw = lambda s: np.sin(w2 - s * 2.4) * s * (5.0 if pose == 'walk' else 3.4 if pose == 'idle' else 1.2) * (1.4 if big else 1); tail = np.array([[sw(s), 1.8 * g + up * (1.5 * s + (9.5 if not big else 17) * s * s), k['B'] * .62 - TL * s * (1 - .10 * s * up)] for s in np.linspace(0, 1, 7)])
    ring = lambda q: (q['L'] - .10 * smooth(-np.abs(q['v'] - .5), -.05, -.015), np.where((np.modf(q['u'] * 7.5)[0] < .24) & (q['u'] > .24) & (q['u'] < .95), ISO, -1)); b.loft(tail, np.array([3.0, 2.0, 1.5, 1.25, 1.05, .9, .7]) * g, np.array([2.8, 1.9, 1.45, 1.2, 1.05, .9, .7]) * g, M, n=48, m=14, group='disc', bias=.02, tex=ring)
    for j, s in ((3, 1.0), (4, .85)) if not big else ((2, 1.1), (3, 1.0), (4, .85), (5, .7)): p = tail[j]; s *= g; b.loft([p + [0, .4, 2.0 * s], p + [0, 3.2 * s, .2], p + [0, 5.8 * s, -3.6 * s]], [.4, .35, .1], [1.9 * s, 1.7 * s, .3], 'rayrim', n=12, m=12, up=(0, 0, 1))
    e = tail[-1]
    for sd in (-1, 1): b.loft([e + [0, 0, .8], e + [sd * 3.4 * g, 1.0 * up, -2.4 * g], e + [sd * 6.6 * g, 2.6 * g * up, -8.0 * g]], [.9 * g, 1.6 * g, .1], [.55 * g, .5 * g, .1], 'rayrim', n=16, m=12, up=(0, 1, .01), bias=.03)
    hy = lambda z: np.interp(z, [k['B'], k['B'] * .3, 0, k['F'] * .35, k['F'] * .8], [1.2, k['hump'] * .74, k['hump'] * 1.22, k['hump'] * 1.16, k['hump'] * .45])
    # a sail on the back, folded low when resting
    n_sail = len(b.v)
    s0 = 1.0 if not asleep else .45; h0, l0 = ((9.5, 11.) if not big else (10., 13.)); z0 = -.5 if not big else -3.; y0 = hy(z0) - 1.2; lean = .8 * np.sin(w2) * (0 if asleep else 1)
    b.loft([[0, y0, z0], [lean * .3, y0 + h0 * .5 * s0, z0 - l0 * .28], [lean, y0 + h0 * s0, z0 - l0 * .85]], [.8 * g, .5 * g, .12], [l0 * .52, l0 * .36, .4], M, n=22, m=18, up=(0, .25, 1), group='sail', bias=.05, tex=lambda q: (q['L'] - .10 * smooth(np.sin(q['u'] * 5 + np.abs(q['v'] - .5) * 40), .5, .95), np.where(q['u'] > .80, RIM, -1)))
    for z, r in ((k['F'] * .20, .8), (k['F'] * .02 - 13 * big, .8), (k['B'] * (.5 if not big else .95), .7)) if not big else ((-15, .9), (-18.5, .75)): y = hy(z); b.horn([[0, y - .6, z + .5], [0, y + 1.1 * g, z - .5], [0, y + 2.3 * g, z - 2.6 * g]], r * g, 'rayrim', n=8, m=9)
    for j in range(n_sail, len(b.v)): stiff[j] = -3.
    # face: eyes under a hard ridge
    n_face = len(b.v)
    for sd in (-1, 1):
        q = np.array([sd * 4.4 * g, k['hump'] * .84, k['F'] * .46]); G = lambda *v: q + np.array(v) * [sd * g, g, g]
        b.loft([G(-.6, -1.8, -3.0), G(0, .3, -.2), G(.1, -1.5, 3.0)], np.array([1.4, 1.9, .9]) * g, np.array([1.0, 1.5, .7]) * g, M, n=14, m=16, group='disc', bias=.05); 
        if big and not asleep: b.ball(G(1.45, -.05, .95), np.array([1.0, .95, 1.35]) * k['eye'] * 1.18, 'eye', bias=-.4); b.ball(G(2.10, -.05, 1.25), np.array([.70, .74, 1.05]) * k['eye'], 'storm-eye', bias=.02); b.ball(G(2.72, -.05, 1.45), np.array([.34, .74, .24]) * k['eye'], 'eye', bias=-.5)
        else: eye(b, G(1.55, -.15, .9), (sd * .85, .22, .55), k['eye'] * 1.12, 'amber', shut=1 if asleep else 0)
        b.loft([G(-.3, 1.45, -2.4), G(1.35, 1.62, .3), G(1.75, .85, 2.9)], np.array([.6, 1.0, .35]) * g, np.array([.45, .62, .25]) * g, M, n=14, m=12, bias=.17); b.ball(G(-.1, -.6, -4.4), np.array([1.1, .5, .8]) * g, 'eye')
        # horn-like fins at the mouth, that steer the water in
        cl = .5 * np.sin(w2 + .6) if not asleep else 0; L_ = 1.0 if big else .55; r0 = np.array([sd * 3.0 * g, 1.2 * g, k['F'] + 1.0]); b.horn([r0 + [0, .2, -3.0 * g], r0 + [sd * 1.5 * g, -.2, 2.0 * g * L_], r0 + np.array([sd * (1.0 + .3 * cl), -.9, 6.8 * L_]) * [g, g, g], r0 + np.array([-sd * .2, -1.9 + .3 * cl, 9.6 * L_]) * g], np.array([1.5, 1.25, .85, .15]) * g, M, n=18, m=14, bias=.08, tex=lambda q_: (q_['L'], np.where(q_['u'] > .74, RIM, -1)))
    if big:
        for x, h_, w_ in ((0, 17, 1.5), (-4.6, 14, 1.4), (4.6, 14, 1.4), (-8.6, 9.5, 1.15), (8.6, 9.5, 1.15)): z = k['F'] * .40 - abs(x) * .45; y = hy(z) - abs(x) * .42 - 1.0; b.horn([[x, y, z], [x * 1.25, y + h_ * .45, z - h_ * .10], [x * 1.45, y + h_ * .82, z - h_ * .42], [x * 1.45, y + h_, z - h_ * .85]], w_ * g, 'rayrim', n=16, m=12, tip=.08, bias=.02, tex=lambda q: q['L'] - .10 * smooth(np.sin(q['u'] * 26), .4, .95) * (q['u'] < .6))
        # the mouth under the brow, wide and dark, with a row of small teeth
        op = 1.7 if pose == 'attack' else 1.; zf = float(front[60]); xs = np.linspace(-1, 1, 7); lip = lambda x, dy, dz=0: np.array([x * 4.4 * g, (-.15 - .45 * (1 - x * x) * op + dy) * g, zf - .4 - 7.5 * abs(x)**2.2 + dz]); b.loft([lip(x, 0) for x in xs], np.array([.2, .8, 1.15, 1.3, 1.15, .8, .2]) * g * op * .8, None, 'eye', n=30, m=12, up=(0, 1, .01), bias=-.4)
        for x in (-.72, -.48, -.24, 0, .24, .48, .72): b.horn([lip(x, .62, .9), lip(x, -.05, 1.6), lip(x, -.85 * op, 1.2)], .36 * g, 'raypale', n=6, m=7, tip=.1, bias=.15)
        for j in range(n_face, len(b.v)): stiff.setdefault(j, k['F'] * .62)
        # ribbons: they lie on the wind, always a little late
        for sd in (-1, 1):
            tip = np.array([sd * Sp * .985 * (1 - .05 * abs(amp) / 8), float(wave(np.array(.985), np.array(front[-2]))), front[-2] - .5]); fl = 1 if not asleep else .12; P = [tip + [0, 0, 2]] + [tip + np.array([sd * (4.5 * s - 5 * s * s) + sd * 1.6 * np.sin(w2 - s * 4.2) * s * fl, fl * (7.0 * s * (1.2 - s) + 3.0 * np.sin(w2 - s * 5.0 + .6) * s) - (1 - fl) * tip[1] * min(1, s * 2.2), -34 * s]) for s in (.18, .38, .58, .8, 1.0)]
            b.loft(P, [1.6, 2.2, 2.5, 2.7, 2.4, .2], [.5, .45, .4, .4, .35, .1], 'rayrim', n=44, m=12, up=(sd * .5 * np.sin(w2) * fl, 1, .1), bias=.04, group=f'ribbon{sd}', tex=lambda q: q['L'] - .12 * smooth(-np.abs(q['v'] - .5), -.06, -.02))
    if big:  # it carries its head high, the neck drawn up like a wave about to break
        h1 = {'faint': [.7, .3, 0, 0][i % 4], 'sleep': 0, 'attack': [1.1, 1.25, .35, .8][i % 4], 'walk': .8}.get(pose, 1. + .05 * np.sin(w2 + .5)); zz = np.linspace(-140, 60, 801); th = h1 * (.62 * smooth(zz, -14, 4) - .80 * smooth(zz, 8, 24)); dz = zz[1] - zz[0]; Yc = np.concatenate([[0], np.cumsum(np.sin(th[:-1]) * dz)]); Zc = -140 + np.concatenate([[0], np.cumsum(np.cos(th[:-1]) * dz)])
        for j, v in enumerate(b.v):
            if j in stiff: z0 = stiff[j]; a_ = np.interp(z0, zz, th); co, si = np.cos(a_), np.sin(a_); y, z = v[:, 1].copy(), v[:, 2] - z0; v[:, 1] = y * co + z * si + np.interp(z0, zz, Yc); v[:, 2] = z * co - y * si + np.interp(z0, zz, Zc); ny, nz = v[:, 4].copy(), v[:, 5].copy(); v[:, 4] = ny * co + nz * si; v[:, 5] = nz * co - ny * si; continue
            x, y, z = v[:, 0].copy(), v[:, 1].copy(), v[:, 2].copy(); w_ = np.exp(-(np.abs(x) / 21)**2.6); a_ = np.interp(z, zz, th) * w_; v[:, 1] = y * np.cos(a_) + w_ * np.interp(z, zz, Yc) + 0; v[:, 2] = z * (1 - w_) + w_ * np.interp(z, zz, Zc) - y * np.sin(a_); ny, nz = v[:, 4].copy(), v[:, 5].copy(); v[:, 4] = ny * np.cos(a_) + nz * np.sin(a_); v[:, 5] = nz * np.cos(a_) - ny * np.sin(a_)
    c, s = np.cos(-pitch), np.sin(-pitch); R = np.array([[1, 0, 0], [0, c, s], [0, -s, c]]); push = {'attack': [-3, -5, 8, 3][i % 4], 'hurt': [-4, -2][i % 2]}.get(pose, 0) * g
    for v in b.v: v[:, :3] = v[:, :3] @ R + [0, fly, push]; v[:, 3:6] = v[:, 3:6] @ R; v[:, 1] = np.maximum(v[:, 1], .1)
    return b
KITH = {5: dict(make=lambda p, t: bigray(5, p, t), size=(116, 96, 62), own=True, face=((0, 17, 7), 1.6, 34)), 6: dict(make=lambda p, t: bigray(6, p, t), size=(180, 170, 118), own=True, face=((0, 41, 13), 1.0, 34))}
