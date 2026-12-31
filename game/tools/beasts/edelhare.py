"""Edelhare: a mountain hare that stands up like a person who has heard something. It carries an edelweiss at its throat; asleep it folds its ears and is the flower, as wide as a table."""
from snowpip import *
Mat('edelfelt', ['#26282e', '#6c7074', '#a2a49c', '#ccccbc', '#eae8d6', '#fcfaee'], lo=.18, hi=1.06)
Mat('edelgold', ['#3a2012', '#8a5620', '#cc9434', '#f0cc64', '#fff2b4'], glow=False, gloss=.2, lo=.2, hi=1.0)
Mat('edeleye', ['#142030', '#3c7090', '#90c8d8', '#f0fcfc'], glow=True, n=4, lo=.2, hi=.8)
def bract(b, c, d, up_, ln, w, bias=0., group=None, sag=.6):
    """One felted leaf of an edelweiss."""
    c, d, u = V(*c), unit(V(*d)), unit(V(*up_)); b.loft([c, c + d * ln * .35 + u * sag, c + d * ln * .72 + u * sag * .7, c + d * ln], [w * .5, w, w * .78, .10], [w * .2, w * .30, w * .26, .08], 'edelfelt', n=16, m=14, up=tuple(u), bias=bias, group=group, tex=lambda q: q['L'] + .10 * smooth(-np.abs(q['v'] - .5), -.05, -.01) - .05 * np.sin(q['v'] * 60) * (np.abs(q['v'] - .5) < .2))
def flower(b, c, n_, size, open_=1., t=0.):
    """The edelweiss: two rounds of bracts and the little gold buttons in the middle. n_: where it faces."""
    c, n_ = V(*c), unit(V(*n_)); a0 = unit(np.cross([0, 1, .01], n_)); a1 = np.cross(n_, a0)
    for row, (m, ln, w) in enumerate(((7, 1.0, .30), (6, .70, .27))):
        for i in range(m): a = i / m * 2 * np.pi + row * .5; d = a0 * np.cos(a) + a1 * np.sin(a) + n_ * (.10 + .30 * row + 1.6 * (1 - open_)); bract(b, c + n_ * size * .05 * row, d, n_, size * ln * (1 + .10 * np.sin(i * 2.6)), size * w, bias=.04 * (-1) ** i, group=f'br{row}{i % 2}', sag=size * .06)
    for i in range(6): a = i * np.pi / 3; r = size * .21 * (i < 5); q = c + (a0 * np.cos(a * 1.2) + a1 * np.sin(a * 1.2)) * r + n_ * size * .15; b.ball(q, size * .19, 'edelgold')
def bloom(t, sleeping, k=3):
    """Asleep: a great edelweiss lying on the snow, the hare curled in the middle of it."""
    b = Body(); w = 2 * np.pi * t; g = .3 * np.sin(w); lift = 0 if sleeping else -.6
    for row, (m, ln, wd, y, el) in enumerate(((9, 21.0, 4.8, 1.2, .22), (8, 16.0, 4.4, 2.0, .62), (7, 11.5, 3.6, 2.8, 1.25))):
        for i in range(m): a = i / m * 2 * np.pi + row * .38; d = V(np.sin(a), el + .03 * np.sin(w + row) + lift * .1 * row, np.cos(a)); bract(b, [np.sin(a) * 2.5, y, np.cos(a) * 2.5], d, V(-np.sin(a) * el, 1, -np.cos(a) * el), ln * (1 + .08 * np.sin(i * 2.1)), wd, bias=.05 * (-1) ** i - .03 * (row == 0), group=f'pet{row}{i % 2}', sag=1.6)
    b.loft([[4.2, 9.4 + g, -4.0], [-3.0, 11.0 + g, -4.4], [-5.4, 10.6 + g, .4], [-1.6, 9.8 + g, 4.0]], [2.4, 5.0, 5.0, 3.6], [2.4, 4.6, 4.8, 3.6], 'pipfur', n=26, m=26, up=(0, 1, .01), tex=fur(18, 6, .04), group='hb'); c = V(3.0, 11.6 + g, 4.6)
    H = turned(c, .22, 1.05, -.12); h = lambda x, y, z: H(*(c + V(x, y, z))); b.loft([h(0, -.1, -3.4), h(0, .5, -1.4), h(0, .4, 1.0), h(0, -.4, 3.4), h(0, -1.0, 5.2)], [2.4, 3.7, 3.7, 2.6, 1.1], [2.2, 3.3, 3.2, 2.3, 1.0], 'pipfur', n=22, m=24, group='head'); b.ball(h(0, -.8, 5.2), [.6, .45, .4], 'pippit', bias=.3)
    for s in (-1, 1): eye(b, h(s * 2.4, .5, 1.9), 1.15, h(s * .9, .1, .5) - h(0, 0, 0), 'edeleye', 'pippit', lid='pipfur', shut=1.); b.loft([h(s * 1.4, 2.8, -1.6), h(s * 2.6, 3.4, -7.0), h(s * 2.2, 1.8, -13.0)], [1.0, 2.0, .15], [.6, .6, .12], 'pipleaf', n=18, m=14, up=(0, 1, 0), tex=lambda q: q['L'] - .14 * smooth(-np.abs(q['v'] - .5), -.05, -.012))
    for i in range(7): a = i * .9; b.ball([np.sin(a) * 8.2, 7.6 + .5 * np.cos(i * 1.7), np.cos(a) * 8.0], 2.0, 'edelgold', group=f'go{i % 2}')
    return b
def edelhare(pose='idle', t=0.):
    w = 2 * np.pi * t; k = int(t * 4 + .01)
    if pose == 'sleep': return bloom(t, True)
    if pose == 'faint' and k == 3: return bloom(0, False)
    b = Body(); s1 = np.sin(w); idle, walk = pose == 'idle', pose == 'walk'; br = s1 * idle; j = int(t * 6 + .01) % 6
    # up: 1 it stands on its hind legs, 0 it is stretched out in a leap
    up = {'idle': 1., 'walk': .16, 'attack': [.75, .35, 0, .5][k], 'hurt': .82, 'faint': [.7, .25, .05][min(k, 2)]}[pose]; hop = [0, 3.4, 7.4, 8.6, 5.0, .8][j] if walk else [0, 0, 9.0, 2.0][k] if pose == 'attack' else 0; reach = [-.7, .2, 1, 1, .2, -.9][j] if walk else [0, -.8, 1.1, 0][k] if pose == 'attack' else 0; Z = {'attack': [-2, -4.6, 8, 3.4][k], 'hurt': -3}.get(pose, 0); low = {'hurt': 1.6, 'faint': [2, 4.0, 5.4][min(k, 2)], 'attack': [2, 4, 0, 1][k]}.get(pose, 0)
    m = lambda a, c: V(*a) * up + V(*c) * (1 - up) + V(0, hop - low + br * .15, Z); C = [m((0, 5.0, -7.4), (0, 13.0, -12.0)), m((0, 8.4, -5.6), (0, 14.6, -8.4)), m((0, 15.0, -2.6), (0, 14.2, -1.0)), m((0, 22.6, -.4), (0, 14.4, 6.4)), m((0, 27.6, .8), (0, 16.4, 11.4))]
    b.loft(C, [2.2, 6.0, 5.2, 4.7 + br * .12, 3.2], [2.2, 6.0, 5.2, 5.0 + br * .12, 3.4], 'pipfur', n=38, m=32, up=(0, .3, -1) if up > .5 else (0, 1, -.2), tex=lambda q: (fur(20, 7, .04)(q), np.where(np.abs(q['v'] - .5) > .36, NAMES['edelfelt'], -1)), group='trunk'); b.ball(C[0] + V(0, .6, -2.2), [2.6, 2.6, 2.4], 'pipfur', group='scut', bias=.08)
    look = [0, .30, .52, .22][k % 4] if idle else 0; nod = {'attack': [.1, .1, -.1, 0][k], 'hurt': .3, 'faint': .4}.get(pose, -.04); q0 = m((0, 33.6, 2.6), (0, 20.6, 16.4)); H = turned(q0 - [0, 2, 1], nod, look, .06 * s1 * idle); h = lambda x, y, z: H(*(q0 + V(x, y, z) * 1.12)); fw = h(0, 0, 1) - h(0, 0, 0)
    b.loft([C[-1] - (C[-1] - C[-2]) * .4, C[-1] * .5 + h(0, -1.4, -1) * .5, h(0, -.4, -1.2)], [3.9, 3.2, 3.0], [4.0, 3.4, 3.0], 'pipfur', n=12, m=22, up=(0, .3, -1), group='trunk')
    b.loft([h(0, 0, -3.6), h(0, .7, -1.8), h(0, .6, .8), h(0, -.3, 3.6), h(0, -1.2, 5.8), h(0, -1.5, 6.7)], [2.0, 3.6, 3.7, 2.6, 1.7, .8], [2.0, 3.3, 3.3, 2.5, 1.6, .8], 'pipfur', n=30, m=28, group='head', tex=lambda q: (fur(14, 3, .03)(q) + .02, np.where((q['u'] > .88) | (np.abs(q['v'] - .5) > .37), SHADE, -1))); b.ball(h(0, -1.05, 6.7), [.68, .5, .42], 'pippit', bias=.3)
    for s in (-1, 1):
        b.ball(h(s * .7, -1.7, 5.7), [1.0, .85, 1.2], 'pipfur', group='head', bias=.04); eye(b, h(s * 2.6, .9, 2.4), 1.25, h(s * .92, .12, .45) - h(0, 0, 0), 'edeleye', 'pippit', pupil=.42, lid='pipfur', tilt=-s * .12, shut=.5 if pose == 'hurt' else 1. if pose == 'faint' and k > 0 else .08); b.loft([h(s * 1.3, 2.3, 3.2), h(s * 2.8, 2.5, 2.4), h(s * 3.4, 1.6, .7)], [.35, .55, .3], [.32, .45, .3], 'pipfur', n=9, m=10, group='head', bias=.06)
        for i in range(3): lock(b, h(s * 2.6, -1.2 - i * .4, .2), h(s * (4.8 - i * .7), -4.2 - i * 1.0, -.6 + i * .8), 1.1, 'edelfelt', group=f'ck{s}', out=h(s, 0, .4) - h(0, 0, 0), sag=.3)
        fl = .5 * np.sin(w + s * .8) * idle; bk = {'hurt': 5, 'faint': 7}.get(pose, 7.5 * (1 - up)); tw = 2.6 if idle and s < 0 and k % 4 == 2 else 0; E = [h(s * 1.4, 3.0, -1.4), h(s * (2.6 + fl), 8.6 - bk * .5, -2.6 - bk * .5), h(s * (4.0 + fl + tw * .5), 15.4 - bk * 1.3, -3.4 - bk * 1.1 + tw), h(s * (3.8 + fl + tw), 20.6 - bk * 1.9, -5.4 - bk * 1.5 + tw * 1.4)]
        b.loft(E, [1.0, 2.0, 2.2, .14], [.7, .7, .6, .12], 'pipleaf', n=28, m=18, up=tuple(fw * 1.0 + V(0, .15, 0)), group=f'ear{s}', tex=lambda q: (q['L'] - .16 * smooth(-np.abs(q['v'] - .5), -.05, -.012) - .06 * (np.abs(np.modf(q['u'] * 7 + np.abs(q['v'] - .5) * 3)[0] - .5) > .40), np.where(q['u'] < .16 + .05 * np.sin(q['v'] * 30), NAMES['pipfur'], -1)))
        # arms: folded on the chest when it stands; thrown forward in the leap
        sh = C[3] + V(s * 3.8, 1.0 * up, 1.2); f = m((s * 2.6, 17.4 + .3 * s1, 6.4), (s * 2.7, 2.0 - 2.0 * (hop < 1), 9.4 + 7.4 * reach)); f[1] = max(f[1], 0); el = (sh + f) / 2 + V(s * 1.0, -1.8 * up, -1.6); b.loft([sh, el, f + [0, .7, 0]], [2.3, 1.6, 1.15], None, 'pipfur', n=14, m=14, up=(0, 0, 1), group=f'ar{s}', bias=.03); paw(b, f, (0, -.6 * up, 1), 1.55, 'edelfelt', group=f'pw{s}', toes=3, bias=.04)
        hq = C[1] + V(s * 3.6, .4, .8); f = m((s * 4.4, 0, -1.0), (s * 3.6, 3.0 - 3.0 * (hop < 1), -9.6 - 7.5 * reach)); f[1] = max(f[1], 0); kn = (hq + f) / 2 + V(s * 1.6, 2.4 * up + .6, 5.0 * up + 2.4 * (1 - up)); b.loft([hq + [0, 1.4, -1], hq * .55 + kn * .45 + [s * .7, 0, 0], kn], [3.0, 3.8, 2.1], [4.4, 4.8, 2.5], 'pipfur', n=18, m=18, up=(0, 0, 1), group=f'hq{s}', bias=.02)
        an = f + V(0, 1.6, -3.4) if up > .5 or hop < 1 else f + V(0, 1.6, 3.0); b.loft([kn, (kn + an) / 2 + [0, 0, -.4], an], [2.0, 1.5, 1.1], None, 'pipfur', n=12, m=12, up=(0, 0, 1), group=f'sn{s}', bias=-.02); tip = f + (V(0, .9, 4.8) if up > .5 or hop < 1 else V(0, -.4, -4.0)); b.loft([an, f + [0, 1.1, .6], tip], [1.2, 1.7, 1.1], [1.1, 1.2, .8], 'edelfelt', n=14, m=12, up=(0, 1, .1), group=f'ft{s}', bias=.03)
    # the flower climbers want, and the ruff of the same felt round it
    c = h(0, -3.6, -.2) * .35 + (C[-1] + (C[-1] - C[-2]) * .1) * .65 + V(0, -1.6 * up - 2.2 * (1 - up), 2.9 * up + 2.4 * (1 - up) + .5)
    for i in range(9): a = (i - 4) * .42; d = V(np.sin(a) * 1.0, -.60 - .3 * np.cos(a), np.cos(a) * .55); bract(b, C[-1] + V(np.sin(a) * 2.6, .6, np.cos(a) * 2.6), d, (np.sin(a), .3, np.cos(a)), 7.6 - .8 * abs(i - 4) * .4, 1.9, bias=-.14 + .04 * (i % 2), group=f'ruff{i % 2}', sag=.8)
    flower(b, c + V(0, -1.2, .8), V(0, .30, 1), 6.0 * (1 + .03 * s1 * idle), {'hurt': .75, 'faint': .5}.get(pose, 1.), t)
    return b
