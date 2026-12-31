"""Ashwyrm: a serpent of charred bark with the fire kept under its scales. It rears out of its own coils to look at you; asleep it lies in a ring round a small flame, and is a campfire."""
from anatomy import *
from latchling import scaled
import latchling
Mat('char', ['#0d090c', '#1c1418', '#302328', '#4a383a', '#69524e', '#8e7568', '#b8a08a'], gloss=.16, lo=.24, hi=1.14, tight=.96)
Mat('ironseam', ['#0a0709', '#120c0f', '#1c1317', '#291c20', '#382829'], n=5, lo=.3, hi=1.1)      # the line under a scale
Mat('ashbelly', ['#1c1216', '#46302c', '#745044', '#a4785e', '#d0a480', '#eccfa6'], lo=.20, hi=1.08)
Mat('ember2', ['#4a1118', '#8f2219', '#d2481b', '#f77f26', '#ffb244', '#ffdc7c', '#fff3b8'], glow=True, lo=.1, hi=.95)
Mat('dread', ['#140d22', '#2a1c42', '#443064', '#664a88', '#9072ae', '#c0a6d2'], gloss=.25, lo=.2, hi=1.1)
Mat('wyrmeye', ['#3a1010', '#d0501c', '#ffb43c', '#fff6c0'], glow=True, n=4, lo=.2, hi=.8)
Mat('wyrmpit', ['#080508', '#0e080b', '#191015', '#291a1e'], n=3, lo=.5, hi=.9)
EMB, BEL, PIT = NAMES['ember2'], NAMES['ashbelly'], NAMES['wyrmpit']
latchling.SEAM = NAMES['ironseam']
def hide(heat, rows, across=13, belly=True):
    """Bark scales; every so often a ring where the fire shows through."""
    f = scaled(across, rows, wide=.18)
    def g(q):
        L, m = f(q); r = np.modf(q['u'] * rows / 7.0 + .3)[0]; wob = .030 * np.sin(q['v'] * 2 * np.pi * 5 + 3 * np.sin(q['u'] * 40)); ring_ = np.abs(r + wob - .5) < .085; core = np.abs(r + wob - .5) < .045; low = (np.abs(q['v'] - .5) > .37) & belly; plate = np.abs(np.modf(q['u'] * rows * 1.1)[0] - .5) > .42
        return np.where(ring_ & ~low, .10 + .34 * core + .46 * heat, np.where(low, q['L'] - .22 * plate, L)), np.where(ring_ & ~low, EMB, np.where(low, BEL, m))
    return g
def ashwyrm(pose='idle', t=0.):
    b = Body(); w = 2 * np.pi * t; k = int(t * 4 + .01); s1 = np.sin(w); idle, walk = pose == 'idle', pose == 'walk'; heat = {'idle': .5 + .2 * s1, 'walk': .6, 'attack': [.6, .9, 1.1, .7][k], 'hurt': .25, 'faint': [.4, .25, .1, .05][k], 'sleep': .35 + .1 * s1}[pose]
    fire = pose == 'sleep'; flat = pose == 'faint' and k > 0
    # the body as one line: coils on the ground, then the neck
    if walk:                                                    # it goes in long bends, head carried low
        zz = np.linspace(-26, 12, 12); G = [V(5.2 * np.sin(z * .24 + w) * np.interp(z, [-26, -20, 6, 12], [1.2, 1, .7, .2]), 3.0 + .6 * np.cos(z * .24 + w) * 0, z) for z in zz]; rad = [.4, 1.6, 2.6, 3.3, 3.9, 4.2, 4.3, 4.3, 4.1, 3.8, 3.5, 3.2]; N = [G[-1], V(.6 * np.sin(w), 7.0, 16.0), V(.9 * np.sin(w - .5), 13.0, 16.6), V(.7 * np.sin(w - 1), 18.0, 18.4)]
    elif flat: G = [V(np.sin(a) * r, 2.6, np.cos(a) * r - 2) for a, r in zip(np.linspace(-1, 5.2, 14), np.linspace(15, 9.5, 14))]; rad = np.interp(np.linspace(0, 1, 14), [0, .2, .6, 1], [.4, 2.4, 4.0, 3.6]); hh = [0, 12, 4.4, 3.2][k]; N = [G[-1], V(-6, hh * .7 + 1, 8.6), V(-1.5, hh, 12.6), V(4.0, hh * .92, 15.4)]
    elif fire: n = 20; A = np.linspace(-.4, 2 * np.pi * 1.12, n); G = [V(np.sin(a) * r, 3.4 + (.0 if i < 15 else (i - 14) * .5), np.cos(a) * r) for i, (a, r) in enumerate(zip(A, np.linspace(14.4, 12.2, n)))]; rad = np.interp(np.linspace(0, 1, n), [0, .15, .5, 1], [.4, 2.4, 4.1, 3.8]); N = [G[-1], G[-1] + V(3.4, 1.4, -1.0), G[-1] + V(7.2, 1.6, -3.4), G[-1] + V(10.2, .6, -7.0)]
    else:
        n = 26; A = np.linspace(-1.2, 2 * np.pi * 2.15, n); u = np.linspace(0, 1, n); br = .25 * s1 * idle; G = [V(np.sin(a) * r, y + br * q, np.cos(a) * r - 1.5) for a, r, y, q in zip(A, np.interp(u, [0, .5, 1], [16.5, 11.6, 5.6]), np.interp(u, [0, .42, .60, 1], [2.6, 3.6, 8.0, 12.6]), u)]; rad = np.interp(u, [0, .12, .5, 1], [.4, 2.2, 4.3, 4.3])
        lz = {'attack': [-3.0, -6.5, 14, 6][k], 'hurt': -5}.get(pose, 0); ly = {'attack': [1, 2.6, -8, -2][k], 'hurt': -2.6, 'faint': -4}.get(pose, 0); sway = 1.3 * s1 * idle; N = [G[-1], G[-1] * [.3, 0, .3] + V(0, G[-1][1] + 6.5, 1.5 + lz * .15), V(sway * .5, 26.5 + ly * .5 + br, -1.8 + lz * .45), V(sway, 32.5 + ly + br, 2.6 + lz)]
    line_ = G + N[1:]; r2 = list(rad) + ([3.4, 3.0, 2.8] if not fire else [3.4, 3.1, 2.8]); n_ = len(line_); LN = np.sum(np.linalg.norm(np.diff(np.array(line_), axis=0), axis=1)); b.loft(line_, r2, np.array(r2) * .94, 'char', n=int(LN * .75), m=26, tex=hide(heat, LN / 3.0), group='body')
    # spines of burnt wood along it
    S = spline(line_, 90)
    for i in range(8, 86, 6 if not fire else 7):
        d = unit(S[i + 1] - S[i - 1]); u_ = V(0, 1, 0) - d * d[1]; u_ = unit(u_) if np.linalg.norm(u_) > .2 else unit(-d * 0 + V(0, .1, -1)); u_ = u_ if i < 74 or fire or flat or walk else unit(V(0, .35, -1)); r = np.interp(i / 89, np.linspace(0, 1, n_), r2); ln = r * (.95 + .35 * ((i // 6) % 2)); q = S[i] + u_ * r * .86; b.horn([q, q + u_ * ln * .6 - d * ln * .15, q + u_ * ln - d * ln * .6], r * .34, 'dread', n=8, m=8)
    # head: a long flat wedge, hooded brow, four horns like the ends of logs
    c0 = N[-1]; pitch = {'attack': [-.1, -.35, .25, .1][k], 'hurt': .2, 'walk': .02, 'sleep': .12, 'faint': [.1, .1, .05, .1][k]}.get(pose, .06 + .04 * s1); yaw = {'sleep': 1.95}.get(pose, .14 * s1 * idle + (.5 if flat else 0)); H = turned((0, 0, 0), pitch, yaw, .35 if flat else 0); h = lambda x, y, z: c0 + H(*(V(x, y, z) * 1.12)); off = lambda *o: H(*o); gape = {'attack': [.4, 1.0, 3.0, .8]}.get(pose, [0] * 4)[k if pose == 'attack' else 0]
    b.loft([h(0, -.2, -2.6), h(0, .6, 0), h(0, .7, 2.6), h(0, 0, 5.8), h(0, -.7, 8.8), h(0, -.9, 9.8)], [2.4, 4.0, 4.3, 3.2, 2.2, 1.2], [2.4, 2.8, 2.7, 2.0, 1.3, .8], 'char', n=30, m=28, sq=2.4, group='head', up=tuple(off(0, 1, 0)), bias=.05, tex=lambda q: (q['L'] - .12 * smooth(-np.abs(np.abs(q['v'] - .5) - .13), -.02, -.006) * (q['u'] > .3), np.where((np.abs(np.abs(q['v'] - .5) - .245) < .016) & (q['u'] > .42) & (q['u'] < .95), EMB, -1)))
    b.loft([h(0, -1.6, .2), h(0, -2.2 - gape * .5, 4.4), h(0, -1.9 - gape, 8.4)], [3.4, 2.7, 1.2], [1.5, 1.0, .6], 'ashbelly', n=14, m=16, up=tuple(off(0, 1, 0)), bias=-.08)
    if gape: b.loft([h(0, -.9, 1.4), h(0, -1.2 - gape * .25, 4.8), h(0, -1.1 - gape * .5, 8.0)], [2.8, 2.2, 1.0], [gape * .3, gape * .42, gape * .25], 'ember2', n=10, m=14, bias=-.2 + .3 * heat); [b.horn([h(s * 1.5, -1.2, 7.6), h(s * 1.5, -2.6, 7.9), h(s * 1.4, -3.8, 7.3)], .42, 'ashbelly', n=7, m=7) for s in (-1, 1)]
    for s in (-1, 1):
        eye(b, h(s * 3.0, 1.2, 3.6), 1.25, off(s * .82, .28, .50), 'wyrmeye', 'wyrmpit', pupil=.26, lid='char', tilt=-s * .42, shut=1. if fire or flat else .5 if pose == 'hurt' else .1); b.loft([h(s * 1.6, 2.6, 5.0), h(s * 3.5, 3.0, 3.4), h(s * 4.6, 1.9, .6)], [.6, 1.0, .5], [.5, .75, .4], 'char', n=10, m=11, group='head', bias=.08, up=tuple(off(0, 1, 0))); b.ball(h(s * .8, .1, 9.2), [.32, .3, .36], 'wyrmpit')
        for (x, y, z), d, ln, r in (((2.4, 2.4, -.6), (.42, .95, -.75), 9.5, 1.35), ((3.9, .9, -.4), (1.0, .30, -.80), 6.6, 1.05)):
            q = h(s * x, y, z); D = unit(off(s * d[0], d[1], d[2])); e = q + D * ln + off(0, ln * .16, 0); b.loft([q - D * .6, q + D * ln * .5, e], [r, r * .8, r * .42], None, 'char', n=16, m=12, sq=2.6, tex=lambda q_: (np.where(q_['u'] > .93, .2 + .6 * heat, q_['L'] - .1 * (np.modf(q_['v'] * 6)[0] > .8)), np.where(q_['u'] > .93, EMB, np.where(q_['u'] > .60, NAMES['dread'], -1))), up=(.01, 0, 1))
    if fire:                                                    # logs of its own shed skin, and the flame it keeps
        for i, (a, ln) in enumerate(((.3, 8.4), (2.3, 8.0), (4.3, 8.6))): q = V(np.sin(a) * ln * .8, 1.2, np.cos(a) * ln * .8); b.loft([q, q * [-.1, 1, -.1] + V(0, 3.6, 0)], [1.5, 1.2], None, 'char', n=12, m=12, sq=2.6, up=(0, .02, 1), tex=lambda q_: (np.where(q_['u'] > .7, .2 + .5 * heat, q_['L']), np.where(q_['u'] > .7, EMB, -1)))
        for i in range(7): a = i * .9; r = 2.6 if i else 0; ln = (15, 8.6, 11, 7.4, 10.4, 8.0, 9.4)[i] * (1 + .14 * np.sin(2 * w + i * 2)); q = V(np.sin(a) * r, 2.0, np.cos(a) * r); x = 1.1 * np.sin(2 * w + i); b.loft([q, q + V(x * .3 + np.sin(a) * .8, ln * .35, np.cos(a) * .8), q * [.6, 1, .6] + V(x, ln * .72, 0), q * [.3, 1, .3] + V(x * .5, ln, 0)], [1.3, 2.5 if i == 0 else 1.9, 1.2, .08], None, 'ember2', n=18, m=12, up=(0, 0, 1), group=f'fl{i}', tex=lambda q_: 1.02 - .85 * q_['u'] - .12 * (np.abs(q_['v'] - .5) < .25))
        for i in range(4): u = (t * .5 + i / 4) % 1; b.ball([2.6 * np.sin(i * 2.4 + u * 3), 14 + u * 16, 2.2 * np.cos(i * 1.7 + u * 2)], .55 - .3 * u, 'ember2', bias=.1)
    else:
        for i in range(5):                                      # sparks off its back
            if flat or pose == 'hurt': break
            u = (t + i / 5) % 1; q = S[(20 + i * 13) % 88]; b.ball(q + V(1.6 * np.sin(i * 2 + u * 4), 4 + u * 11, 1.2 * np.cos(i + u * 3)), .55 - .32 * u, 'ember2', bias=.05)
    return b
