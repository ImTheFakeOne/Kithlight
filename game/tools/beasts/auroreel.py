"""Auroreel: an eel of the frozen lakes that swims a hand above the ground, with a strip of the northern lights for a back fin. Asleep it curls up small, and the lights go on standing over it."""
from anatomy import *
Mat('eelice', ['#131a30', '#2a3a5a', '#44608a', '#6c8fb4', '#9fbfd4', '#cfe4ea', '#f4fcf8'], gloss=.36, lo=.22, hi=1.12, tight=.95)
Mat('eelbelly', ['#1c2440', '#5a7296', '#94b2c8', '#c8dee4', '#eef8f2'], lo=.16, hi=1.0)
Mat('eelback', ['#0e1226', '#1b2446', '#2b3a68', '#40568a', '#6480ac'], gloss=.4, lo=.22, hi=1.1, tight=.95)
Mat('auroragreen', ['#123c3c', '#1c7a62', '#38b87e', '#84e6a0', '#d0fcd0', '#ffffff'], glow=True, n=7, lo=.08, hi=.98)
Mat('aurorablue', ['#1a2c50', '#2c6090', '#4aa0b8', '#8cdcd4', '#d4fcf0'], glow=True, n=7, lo=.08, hi=.98)
Mat('auroraviolet', ['#28204c', '#54408c', '#8a68b8', '#c09cd8', '#ecd8f8'], glow=True, n=7, lo=.08, hi=.98)
Mat('eeleye', ['#103038', '#38b090', '#b8ffd8', '#ffffff'], glow=True, n=4, lo=.2, hi=.8)
Mat('eelpit', ['#080a16', '#0c1020', '#161c32', '#222c48'], n=3, lo=.5, hi=.9)
GR, BL, VI, BA, BE = (NAMES[n] for n in ('auroragreen', 'aurorablue', 'auroraviolet', 'eelback', 'eelbelly'))
def lights(t, bright, long_=1.):
    """The curtain: folds that run along it, green at the foot, violet where it ends in the air."""
    def f(q):
        u, v, w = q['u'], q['v'], 2 * np.pi * t; y = u; ray = .5 + .5 * np.sin(v * 44 * long_ + 1.6 * np.sin(v * 13 - w) + .5); slow = .5 + .5 * np.sin(v * 9 - w); L = (.92 - .66 * y) * (.55 + .5 * bright) * (.62 + .46 * ray) + .16 * slow * (1 - y); e = y + .10 * np.sin(v * 21 + w) + .06 * ray; return L, np.where(e < .46, GR, np.where(e < .72, BL, VI))
    return f
def curtain(b, S, U, hts, t, bright, group='sail', lean=None):
    """A sheet standing on the line S along the directions U, hts high; both its sides are lit."""
    n = len(S); v = np.linspace(0, 1, 14)[:, None, None]; H = np.asarray(hts)[None, :, None]; w = 2 * np.pi * t; P = S[None] + U[None] * H * v; sideways = np.cross(np.gradient(S, axis=0), U); sideways = unit(sideways); P = P + sideways[None] * (np.sin(np.linspace(0, 1, n) * 13 - w)[None, :, None] * v**1.4 * 1.5) + (0 if lean is None else np.asarray(lean, float) * v**1.6 * H * .1)
    x = lights(t, bright, n / 60); b.grid(P, 'auroragreen', tex=x, group=group); b.grid(P[:, ::-1] - sideways[None, ::-1] * .22, 'auroragreen', tex=lambda q: x({**q, 'v': 1 - q['v']}), group=group)
def auroreel(pose='idle', t=0.):
    b = Body(); w = 2 * np.pi * t; k = int(t * 4 + .01); s1 = np.sin(w); idle, walk = pose == 'idle', pose == 'walk'; bright = {'idle': .75 + .2 * s1, 'walk': .85, 'attack': [.9, 1.15, 1.25, .9][k], 'hurt': .45, 'faint': [.6, .4, .25, .15][k], 'sleep': .95 + .1 * s1}[pose]; n = 60; a = np.linspace(0, 1, n)
    if pose == 'sleep' or (pose == 'faint' and k > 1):          # a ring on the ground, chin on its own tail
        an = -.9 + a * 2 * np.pi * 1.42; r = np.interp(a, [0, .7, 1], [12.0, 9.6, 6.2]); S = np.stack([np.sin(an) * r, 2.8 + 1.8 * smooth(a, .72, .95) + .1 * s1, np.cos(an) * r], 1)
    else:
        sp = 2 if walk else 1; amp = {'attack': [1.4, 1.8, .4, .8][k], 'hurt': 1.4, 'faint': .8}.get(pose, 1.); Z = {'attack': [-3, -7, 11, 5][k], 'hurt': -4}.get(pose, 0); up = {'idle': 9.0 + .8 * s1, 'walk': 9.0, 'attack': [10, 13, 9, 9][k], 'hurt': 8, 'faint': [7, 4][min(k, 1)]}[pose]; ph = 9.4 * a + w * sp
        z = -25 + 45 * a + Z * smooth(a, .2, 1); x = 6.4 * np.sin(-ph + 2.2) * np.interp(a, [0, .3, .8, 1], [1.05, 1, .5, .10]) * amp; y = up + 1.7 * np.sin(-ph + .8) * np.interp(a, [0, .5, 1], [1.3, 1, .2]) + np.interp(a, [0, .6, .85, 1], [2.0, 0, 3.6, 5.2]) * (1 if pose != 'attack' or k != 2 else .2); S = np.stack([x, y, z], 1)
    rad = np.interp(a, [0, .10, .45, .80, .93, 1], [.35, 1.5, 3.2, 3.9, 3.3, 3.0]); C = S[::3]
    def skin(q): c = np.abs(q['v'] - .5); spots = (np.abs(np.modf(q['u'] * 15)[0] - .5) < .16) & (np.abs(c - .215) < .030) & (q['u'] > .08); return np.where(spots, .3 + .55 * bright, q['L']), np.where(spots, GR, np.where(c > .34, BE, np.where(c < .115 + .02 * np.sin(q['u'] * 60), BA, -1)))
    b.loft(C, rad[::3] * .88, rad[::3] * 1.08, 'eelice', n=58, m=30, tex=skin, group='body')
    # the head: blunt, wide-mouthed, with whiskers of ice
    c0 = S[-1]; d = unit(S[-1] - S[-5]); yaw = np.arctan2(d[0], d[2]); H = turned((0, 0, 0), {'attack': [-.15, -.35, .1, 0][k]}.get(pose, .10 if pose == 'sleep' else .04 * s1), yaw * (1 if pose == 'sleep' else .8) + .10 * s1 * idle); h = lambda x, y, z: c0 + H(x, y, z); off = lambda *o: H(*o); gape = [.3, .8, 2.4, .6][k] if pose == 'attack' else 0
    b.loft([h(0, 0, -2.2), h(0, .4, .6), h(0, .3, 3.6), h(0, -.2, 6.4), h(0, -.6, 8.0)], [3.0, 3.9, 4.0, 3.0, 1.4], [3.2, 3.3, 2.8, 1.8, .8], 'eelice', n=26, m=28, sq=2.3, group='body', up=tuple(off(0, 1, 0)), tex=lambda q: (q['L'] - .4 * smooth(-np.abs(np.abs(q['v'] - .5) - .30), -.026, -.010) * (q['u'] > .3), np.where(np.abs(q['v'] - .5) < .15, BA, np.where(np.abs(q['v'] - .5) > .33, BE, -1))))
    b.loft([h(0, -1.5, .4), h(0, -2.0 - gape * .4, 3.8), h(0, -1.6 - gape, 6.9)], [3.3, 2.9, 1.4], [1.3, 1.0, .6], 'eelbelly', n=14, m=16, up=tuple(off(0, 1, 0)), bias=-.04)
    if gape: b.loft([h(0, -1.0, 1.4), h(0, -1.2 - gape * .3, 4.4), h(0, -.9 - gape * .5, 6.8)], [2.9, 2.5, 1.2], [gape * .3, gape * .4, gape * .3], 'eelpit', n=10, m=14); [b.horn([h(x, -.8, z), h(x, -1.7, z + .1), h(x * .95, -2.5, z - .2)], .34, 'eelbelly', n=6, m=6) for x, z in ((-2.0, 5.8), (2.0, 5.8), (-1.0, 7.0), (1.0, 7.0))]
    for s in (-1, 1):
        eye(b, h(s * 2.95, 1.05, 3.9), 1.6, off(s * .80, .34, .50), 'eeleye', 'eelpit', pupil=.30, lid='eelice', tilt=-s * .2, shut=1. if pose == 'sleep' or (pose == 'faint' and k > 0) else .45 if pose == 'hurt' else 0); b.loft([h(s * 1.5, 2.2, 5.2), h(s * 3.0, 2.6, 4.0), h(s * 3.9, 1.8, 1.8)], [.4, .7, .3], [.35, .5, .3], 'eelback', n=9, m=10, up=tuple(off(0, 1, 0)))
        f1 = .9 * np.sin(w + s); T = [h(s * 2.2, -.8, 6.6), h(s * 4.8, -2.2 + f1 * .3, 7.6), h(s * 7.0, -3.4 + f1, 5.0), h(s * 8.4, -3.0 + f1 * 1.5, 1.6)]; b.loft([V(p[0], max(p[1], .3), p[2]) for p in T], [.42, .34, .26, .05], None, 'eelice', n=16, m=7, bias=.08)
        # breast fins: two small sheets of the same light
        i = int(n * .80); q = S[i]; dd = unit(S[i + 1] - S[i - 1]); sd = unit(np.cross([0, 1, 0], dd)) * s; fl = .5 * np.sin(w * (2 if walk else 1) + 1); R0 = np.stack([q + sd * 3.0 + dd * z_ - [0, 1.2, 0] for z_ in np.linspace(1.6, -2.4, 14)]); U = np.stack([unit(sd * 1.0 + V(0, -.25 + fl, 0) - dd * (.35 + .9 * j / 13)) for j in range(14)]); curtain(b, R0, U, np.interp(np.linspace(0, 1, 14), [0, .4, 1], [4.0, 8.4, 4.0]) * (.6 if pose == 'sleep' else 1), t, bright * .8, group=f'fin{s}')
    # the lights: a low fin along most of it, that stands up into a curtain
    I = np.arange(7, 53); K_ = S[I]; T = np.gradient(S, axis=0)[I]; U = V(0, 1, 0) - unit(T) * unit(T)[:, 1:2]; U = unit(U); tall = {'sleep': 1.75, 'hurt': .55, 'faint': [.7, .5, .55, .4][k], 'attack': [1.1, 1.4, 1.2, 1][k]}.get(pose, 1.0); e = np.linspace(0, 1, len(I)); hts = np.interp(e, [0, .12, .35, .62, .88, 1], [2, 8.5, 15.5, 17.5, 9, 2]) * tall * (1 + .10 * np.sin(e * 17 - w)) * (1 + .07 * np.sin(e * 41))
    curtain(b, K_ + U * (rad[I] * .92)[:, None], U, hts, t, bright, lean=(0, 0, -2.2 if walk or pose == 'attack' else -.8 if pose != 'sleep' else 0))
    if pose not in ('hurt', 'faint'):
        for i in range(5): u = (t + i / 5) % 1; q = S[(6 + i * 11) % n]; b.ball(q + V(2 * np.sin(i * 2.2 + u * 3), -3 + u * 5 if pose != 'sleep' else 8 + u * 14, 2 * np.cos(i * 1.6 + u * 2)), .5 - .28 * u, 'aurorablue', bias=.2)
    return b
