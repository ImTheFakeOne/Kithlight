"""Bitterush: a bittern that has stood in one marsh so long that reeds have rooted in its back. Every so often it stretches up its bill and is a reed; asleep it is nothing but a clump of them."""
from anatomy import *
Mat('reedfur', ['#1a1210', '#33221c', '#573a28', '#805a38', '#a98250', '#cfae76', '#eed9a6'], lo=.22, hi=1.14)
Mat('reedpale', ['#221814', '#54402e', '#8a6c4c', '#bd9f72', '#e2cb9c', '#f8ecc8'], lo=.20, hi=1.06)
Mat('reeddark', ['#120c0e', '#22161a', '#3a2522', '#58392c', '#7a5238'], lo=.22, hi=1.12)
Mat('marsh', ['#0e1a20', '#17323a', '#235056', '#357372', '#589a8c', '#92c2a8'], gloss=.2, lo=.22, hi=1.12)
Mat('stem', ['#10180f', '#1f3320', '#35522c', '#54763a', '#7e9c4c', '#b2c06a'], lo=.20, hi=1.08)
Mat('mace', ['#170c0c', '#331a16', '#57301f', '#7e4a2a', '#a86c3c', '#cf985c'], lo=.22, hi=1.12)
Mat('shank', ['#141a10', '#36431f', '#5f7030', '#8d9a44', '#bcc266'], gloss=.2, lo=.20, hi=1.1)
Mat('dagger', ['#17150f', '#4b4324', '#8b7a38', '#c6ae58', '#ecdc92'], gloss=.4, lo=.2, hi=1.05, tight=.95)
Mat('bitterneye', ['#3a1410', '#c0641c', '#f8b43c', '#fff0a8'], glow=True, n=4, lo=.2, hi=.8)
Mat('bitternpit', ['#0c080a', '#130c0e', '#1f1416', '#302022'], n=3, lo=.5, hi=.9)
Mat('pool', ['#16343c', '#3a7078', '#78acA8', '#c0e0d4'], n=4, lo=.2, hi=.9)
RP, RD, MA = NAMES['reedpale'], NAMES['reeddark'], NAMES['marsh']
def cattail(b, base, d, ln, lean, mace=True, w=.62):
    """A reed: stem, brown mace, dry point."""
    q, d = V(*base), unit(V(*d)); T = [q, q + d * ln * .45 + V(*lean) * .25, q + d * ln * .80 + V(*lean) * .65, q + d * ln + V(*lean)]; b.loft(T, [w, w * .85, w * .7, w * .5], None, 'stem', n=18, m=9)
    if mace: u = unit(T[3] - T[2]); b.loft([T[2] - u * .6, T[2] + u * .3, T[2] + u * 3.6, T[2] + u * 4.6], [w * 1.2, w * 2.4, w * 2.4, w * .9], None, 'mace', n=14, m=14); b.horn([T[2] + u * 4.2, T[2] + u * 6.2, T[2] + u * 8.0], w * .55, 'reedpale', n=6, m=7)
def blade(b, base, tip, w, bias=0.): q, e = V(*base), V(*tip); lock(b, q, e, w, 'stem', out=(0, 0, 1), sag=1.2, thick=.25, bias=bias, n=14)
def bitterush(pose='idle', t=0.):
    b = Body(); w = 2 * np.pi * t; k = int(t * 4 + .01); s1 = np.sin(w); idle, walk = pose == 'idle', pose == 'walk'
    up = {'idle': [.08, .50, 1.0, .62][k % 4], 'walk': .12, 'attack': [.55, .75, -.55, -.1][k], 'hurt': .35, 'faint': [.2, -.1, -.35, -.4][k], 'sleep': 1.12}[pose]; low = {'faint': [2, 7, 11, 11.6][k], 'hurt': 1.2, 'attack': [1.6, 2.4, 2, .6][k]}.get(pose, 0) + abs(s1) * .7 * walk; Z = {'attack': [-1, -2, 3, 1.4][k], 'hurt': -2}.get(pose, 0); u = max(0, up); bow = max(0, -up)
    mixp = lambda a, c, d: V(*a) * (1 - u - bow) + V(*c) * u + V(*d) * bow; m = lambda a, c, d=None: mixp(a, c, a if d is None else d) + V(0, -low, Z)
    S = [m((0, 13.0, -13.5), (0, 8.5, -7.0), (0, 18, -13)), m((0, 15.0, -9), (0, 12.5, -5.0), (0, 18.6, -8.6)), m((0, 17.0, -2), (0, 19.0, -2.0), (0, 18.4, -1.6)), m((0, 20.0, 4.4), (0, 25.5, .4), (0, 17.6, 5.4)), m((0, 23.4, 7.4), (0, 30.4, 1.2), (0, 17.4, 9.4))]
    def plume(q):                                              # long dark streaks down a pale breast; the belly is the colour of the water
        a = np.abs(q['v'] - .5); st = np.abs(np.modf(q['v'] * 15 + .25 * np.sin(q['u'] * 8))[0] - .5) < .17; front = a > .22; lowb = (q['u'] < .56 + .05 * np.sin(q['v'] * 40)) & (a > .30); return fur(18, 6, .04)(q), np.where(lowb, MA, np.where(front & ~st, RP, np.where(front & st, RD, -1)))
    thin = 1 - .24 * u; b.loft(S, np.array([1.2, 4.4, 6.0, 4.9, 3.1]) * thin, np.array([1.0, 4.2, 6.2, 5.4, 3.4]) * thin, 'reedfur', n=38, m=36, tex=plume, group='trunk')
    N = [S[-1] - (S[-1] - S[-2]) * .3, m((0, 29.0, 9.2), (0, 35.4, 1.8), (0, 18.4, 15.0)), m((0, 33.4, 5.6), (0, 40.0, 1.5), (0, 19.8, 20.4)), m((0, 37.0, 7.0), (0, 44.0, 1.8), (0, 21.2, 25.0))]
    if pose == 'attack' and k == 2: N = [S[-1] - (S[-1] - S[-2]) * .3, V(0, 17, 15.6), V(0, 15.4, 22), V(0, 14.6, 27.6)]
    if pose == 'faint' and k > 0: h_ = [0, 9, 3.4, 2.6][k]; N = [S[-1] - (S[-1] - S[-2]) * .3, V(1.5, h_ + 5, 13), V(4.4, h_ + 1, 17.4), V(7.6, h_ - .4, 20)]
    def neck(q): st = np.abs(np.modf(q['v'] * 10)[0] - .5) < .20; a = np.abs(q['v'] - .5); return fur(12, 5, .03)(q), np.where((a > .16) & ~st, RP, np.where((a > .16) & st, RD, -1))
    b.loft(N, [3.4, 2.7, 2.3, 2.2], [3.8, 3.0, 2.5, 2.3], 'reedfur', n=34, m=26, up=(0, .3, -1), tex=neck, group='trunk')
    for i in range(5): a = (i - 2) * .5; q = N[0] * .4 + N[1] * .6; lock(b, q + V(np.sin(a) * 2.2, 1.2, np.cos(a) * 2.2), q + V(np.sin(a) * 3.4, -5.4 + abs(a), np.cos(a) * 3.4 + .6), 1.15, 'reedpale' if i % 2 == 0 else 'reedfur', group=f'bib{i % 2}', out=(np.sin(a), .1, np.cos(a)), sag=.5)
    # the head follows the neck: level when it hunts, straight at the sky when it is a reed
    pitch = -np.clip(u, 0, 1.05) * 1.42 + {'attack': [0, 0, .12, .1][k], 'faint': .1}.get(pose, .10 * (1 - u)); H = turned((0, 0, 0), pitch, .10 * s1 * idle * (1 - u)); c = N[-1]; h = lambda x, y, z: c + H(x, y, z)
    b.loft([h(0, -.1, -2.6), h(0, .5, -.6), h(0, .4, 1.6), h(0, 0, 3.6)], [1.7, 2.5, 2.2, 1.2], [1.7, 2.3, 2.0, 1.1], 'reedfur', n=16, m=20, group='head', up=tuple(h(0, 1, 0) - c), tex=lambda q: (q['L'], np.where(np.abs(q['v'] - .5) < .17, RD, np.where(np.abs(q['v'] - .5) > .36, RP, -1))))
    gape = 1.5 if pose == 'attack' and k in (1, 2) else 0; b.loft([h(0, .3, 2.6), h(0, .25, 6.0), h(0, -.1, 12.6)], [1.15, .72, .06], [.8, .55, .06], 'dagger', n=14, m=12, up=tuple(h(0, 1, 0) - c)); b.loft([h(0, -.6, 2.6), h(0, -.7 - gape * .4, 6.0), h(0, -.6 - gape, 11.4)], [1.0, .6, .05], [.55, .40, .05], 'dagger', n=12, m=10, bias=-.12, up=tuple(h(0, 1, 0) - c))
    shut = 1. if pose == 'sleep' or (pose == 'faint' and k > 0) else .4 if pose == 'hurt' else 0
    for s in (-1, 1):
        eye(b, h(s * 1.55, .35, 2.2), .95, H(s * .75, -.15, .60), 'bitterneye', 'bitternpit', pupil=.42, lid='reedfur', shut=shut); b.loft([h(s * 1.2, -.7, 2.8), h(s * 1.75, -1.2, .8), h(s * 1.5, -2.4, -1.6)], [.35, .5, .2], None, 'reeddark', n=9, m=8)
        lock(b, h(s * .7, 1.9, -.4), h(s * 1.6, 1.4, -6.0 - 1.2 * u), .85, 'reeddark', out=(0, 1, 0), sag=.4, group='nape')
        # wing, folded: long buff feathers barred with dark
        op = {'hurt': 1.6, 'attack': [.4, 1.2, 1.8, .6][k], 'faint': .5 * k}.get(pose, 0); A = [S[3] + V(s * 3.6 * thin, .4, -.6), S[2] + V(s * (5.6 * thin + op), 1.6, 0), S[1] + V(s * (5.0 * thin + op), .6, -.6), S[0] + V(s * (2.2 + op), -.8, -.4)]; bar = lambda q: (q['L'], np.where((np.abs(np.modf(q['u'] * 9 + .1 * np.sin(q['v'] * 20))[0] - .5) < .15) & (q['u'] > .25), RD, -1)); b.loft(A, [1.4, 2.7, 2.3, .4], [1.0, 1.4, 1.1, .3], 'reedfur', n=26, m=18, up=(s, .25, 0), tex=bar, group=f'w{s}', bias=.03)
        for i in range(4): q = S[2] * (.75 - i * .2) + S[1] * (.25 + i * .2) + V(s * (5.6 * thin + op), 1.0 - i * .5, 0); lock(b, q, S[0] + V(s * (2.6 + op * 1.3 - i * .3), -1.4 - i * .4, -2.6 + i * .8), 1.3, 'reeddark' if i % 2 else 'marsh', out=(s, .1, 0), sag=.4, thick=.3, group=f'f{s}{i}')
        # legs: long, green, the knee behind
        st, lf, fold = gait(t, 0 if s > 0 else .5, 5.0, 5.0) if walk else ((.9 if s > 0 else -.9), 0, 0); down = pose == 'faint' and k > 0; f = V(s * 2.3, .3 + lf, -.4 + st + Z * .3); hip = S[2] + V(s * 2.4, -3.6 * thin, -1.0); kn = V(s * 2.5, max(1.2, (hip[1] + f[1]) * .52), (hip[2] + f[2]) * .5 - 2.2 - fold * 1.2) if not down else V(s * 3.4, 1.4, -7)
        if down: f = V(s * 3.6, .4, 1.0)
        b.loft([hip, hip * .5 + kn * .5, kn], [1.9, 1.2, .72], [2.2, 1.4, .8], 'marsh', n=12, m=12, up=(0, 0, 1), group=f'th{s}'); b.loft([kn, kn * .5 + f * .5, f + [0, .4, 0]], [.80, .62, .70], None, 'shank', n=12, m=10, group=f'sk{s}')
        for a, ln in ((-.55, 4.0), (0, 4.8), (.55, 4.0), (3.0, 2.6)): e = f + V(np.sin(a + s * .1) * ln, 0, np.cos(a) * ln); b.loft([f + [0, .5, 0], (f + e) / 2 + [0, .75, 0], e + [0, .05, 0]], [.55, .44, .12], None, 'shank', n=9, m=8, group=f'tq{s}{a}')
    # what has grown on it
    sway = lambda i, g=1.: V(g * (1.1 * np.sin(w - i * .7) if not walk else 1.6 * np.sin(2 * w - i)), 0, -1.6 * walk - .4 * np.sin(w + i)); tilt = V(0, 0, -.62 * (1 - u) + .30 * bow); root = lambda f_, x: S[1] * (1 - f_) + S[2] * f_ + V(x, 4.4 * thin, 0)
    for i, (f_, x, ln, dx) in enumerate(((.05, -1.4, 15, -.20), (.45, 1.6, 19, .14), (.75, -.8, 22, -.05), (.25, .4, 12.5, .05), (.95, 2.0, 15.5, .26))): cattail(b, root(f_, x * thin), unit(V(dx * (1 - .5 * u), 1, 0) + tilt), ln * (1 + .12 * u), sway(i), w=.66)
    for i, (f_, x, ln, dx) in enumerate(((-.1, 1.4, 13, .45), (.2, -2.2, 15, -.42), (.6, 2.6, 14, .40), (.9, -2.4, 13, -.34), (.4, 0, 17, .04))): q = root(f_, x * thin); blade(b, q, q + unit(V(dx, 1, 0) + tilt * 1.3) * ln + sway(i + 2, 1.5), 1.05, bias=.04 * (-1) ** i)
    if pose == 'sleep':                                        # the reeds it hides among, and the ring of water round its feet
        for i, (x, z, ln) in enumerate(((-7.5, 2.0, 30), (6.8, 3.4, 33), (-5.0, -5.5, 36), (7.6, -3.8, 28), (3.4, 6.4, 24), (-4.2, 6.2, 27))): cattail(b, (x, 0, z), (x * .010, 1, -.02), ln, sway(i, .9), mace=i % 3 != 2, w=.7)
        for i in range(12): a = i * 2.4; r = 5 + (i % 4) * 1.6; q = V(np.sin(a) * r, 0, np.cos(a) * r); blade(b, q, q + V(np.sin(a) * 3.5, 13 + 7 * (i % 3), np.cos(a) * 2) + sway(i, 1.2), 1.1, bias=.05 * (-1) ** i)
        for j in range(2): R = 7.0 + 3.6 * ((j + t * 2) % 2); A = np.linspace(0, 2 * np.pi, 41); b.loft([[np.sin(a) * R, .25, np.cos(a) * R] for a in A], np.full(41, .42), np.full(41, .2), 'pool', n=50, m=7, bias=.2)
    return b
