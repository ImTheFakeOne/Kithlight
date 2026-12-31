"""Latchling: a pangolin cub in plates of dark iron. Startled or asleep it rolls into a padlock, its tail the bow."""
from anatomy import *
Mat('iron', ['#0c0e18', '#1b1f2d', '#2d3343', '#454c5b', '#636b76', '#8b9293', '#bcc0b6'], gloss=.34, lo=.22, hi=1.16, tight=.96)
Mat('ironseam', ['#0c0e18', '#121521', '#1b1f2d', '#262b3a', '#353c4b', '#454c5b'], n=6, lo=.25, hi=1.1)
Mat('ironhide', ['#17111b', '#33262f', '#54414a', '#7a6262', '#a28a7e', '#c9b5a0', '#e8dac2'], lo=.22, hi=1.12)
Mat('brass', ['#1e1118', '#47281f', '#7c4c25', '#b27c34', '#dcb058', '#f6e2a0'], gloss=.42, lo=.20, hi=1.10, tight=.95)
Mat('latcheye', ['#2a1410', '#a8561c', '#f0a43a', '#ffe39a'], glow=True, n=4, lo=.2, hi=.8)
Mat('latchpit', ['#08080f', '#0d0c14', '#18151e', '#272029'], n=3, lo=.5, hi=.9)
SEAM, PIT, BRASS = NAMES['ironseam'], NAMES['latchpit'], NAMES['brass']
def plate(b, base, back, out, w, ln, lift=1.15, group=None, bias=0.):
    """One scale: broad, bevelled, a blunt point, standing a little off the one behind it."""
    base, back, out = V(*base), unit(V(*back)), unit(V(*out)); keel = lambda q: q['L'] - .20 * smooth(-q['u'], -.52, -.20) + .12 * smooth(q['u'], .66, .82)
    b.loft([base - back * ln * .25 - out * .3, base + back * ln * .25 + out * lift * .7, base + back * ln * .68 + out * lift * 1.15, base + back * ln + out * lift * .9], [w * .80, w, w * .84, w * .16], [.40, .62, .56, .20], 'iron', n=11, m=16, sq=2.3, up=out + [.01, .01, .01], group=group, bias=bias)
def scaled(across, rows, wide=.20, ln=1.62, flip=False):
    """Overlapping scales as light on a smooth shell: each row lies over the one behind it, brighter to its lip, a dark line under it. across: scales round the whole shell."""
    def f(q):
        x0, y0 = (q['v'] - .5) * across, (1 - q['u'] if flip else q['u']) * rows; n = len(x0); L = q['L'].copy(); done = np.zeros(n, bool); base = np.floor(y0).astype(int); tone = np.zeros(n); lip = np.zeros(n); dark = np.zeros(n)
        for d in (2, 1, 0, -1):
            r = base - d; x = x0 + .5 * (r % 2); c = np.round(x); y = y0 - r; e = np.abs(x - c); tip = np.where(y < ln - .72, .5, .5 * np.sqrt(np.maximum(0, 1 - ((y - ln + .72) / .72)**2))); g = tip - e; hit = (g > 0) & (y > 0) & (y < ln) & ~done; edge = np.minimum(g * 1.6, ln - y)
            near_ = ~done & ~hit & (y > 0) & (y < ln + wide) & (np.where(y < ln - .72, .5, .5 * np.sqrt(np.maximum(0, 1 - ((y - ln - wide + .74) / .72)**2))) + .04 > e); dark[near_] = 1; tone[hit] = (np.modf(np.abs(np.sin(c * 12.9898 + r * 78.233)) * 43758.5453)[0] - .5)[hit]; lip[hit] = (smooth(-edge, -.26, -.05) * (y > .55))[hit]; L[hit] += (-.10 + .13 * y / ln)[hit]; done |= hit
        return L + tone * .10 + lip * .16 - dark * .05, np.where(dark > 0, SEAM, -1)
    return f
def lockplate(b, c, out, up, r):
    """A brass escutcheon with its keyhole."""
    c, o = V(*c), unit(V(*out)); s = unit(np.cross(V(*up), o)); u = np.cross(o, s); hole = lambda q: (lambda x, y: (q['L'] - .20 * ((np.hypot(x, y * .9) > .80)), np.where((np.hypot(x, y - .20) < .30) | ((np.abs(x) < .15 - .10 * y) & (y < .1) & (y > -.58)), PIT, -1)))(((q['p'] - c) @ s) / r, ((q['p'] - c) @ u) / r)
    b.loft([c - u * r * x for x in (-1.05, -.8, -.3, .3, .85, 1.18)], np.array([.35, .78, 1.0, .92, .55, .10]) * r, np.array([.10, .22, .28, .28, .2, .08]) * r, 'brass', n=22, m=24, up=tuple(o), tex=hole, bias=.03)
def rolled(b, y, squash, open_):
    """The padlock: a ball of plates, the tail bent over it from side to side, the keyhole in front."""
    R = 7.4; c = V(0, R * squash + y, 0); b.ball(c, [R * .93, R * .86 * squash, R * .86], 'iron', bias=-.18)
    th = np.linspace(.02, np.pi - .02, 15); b.loft([c + V(0, np.cos(a) * R * .96 * squash, 0) for a in th], np.sin(th) * R * 1.06, np.sin(th) * R * 1.0, 'iron', n=36, m=46, up=(0, 0, 1), tex=scaled(10, 5.2), group='ball')
    T = [c + V(-5.2, 3.4 * squash, -.6), c + V(-5.6, 9.2 * squash + open_, -.4), c + V(0, 14.0 * squash + open_ * 1.4, 0), c + V(5.6, 9.2 * squash + open_, .4), c + V(5.2, 3.6 * squash + open_ * 1.6, .6)]; b.loft(T, [2.0, 1.75, 1.6, 1.45, 1.05], None, 'iron', n=40, m=16, up=(0, 0, 1), bias=-.05, tex=scaled(5, 10), group='bow')
    lockplate(b, c + V(0, .3 * squash, R * 1.10), (0, .18, 1), (0, 1, 0), 3.6)
def latchling(pose='idle', t=0.):
    b = Body(); w = 2 * np.pi * t; idle, walk = pose == 'idle', pose == 'walk'; br = np.sin(w) * idle; k = int(t * 4 + .01)
    if pose == 'sleep': rolled(b, 0, .93 + .02 * np.sin(w), .3); return b
    if pose == 'faint' and k > 1: rolled(b, 0, [0, 0, .90, .84][k], [0, 0, 2.2, 1.0][k]); return b
    at = k if pose == 'attack' else -1; hurt = pose == 'hurt' or pose == 'faint'; sink = {0: 1.4, 1: 2.2, 2: -.4, 3: .6}.get(at, 1.6 + k * .7 if hurt else 0); lean = {0: -1.2, 1: -2.2, 2: 3.0, 3: 1.4}.get(at, -1.8 if hurt else 0)
    Y = 8.6 - sink - abs(np.sin(w)) * .4 * walk + br * .15; sw = np.sin(w) * .5 * walk; hunch = 1.2 if hurt or at in (0, 1) else 0
    C = [[0, Y + .6, 7.0 + lean], [sw * .5, Y + 1.5 + hunch * .5, 3.4 + lean * .7], [0, Y + 2.2 + hunch, -1.0], [-sw * .5, Y + 1.3 + hunch * .5, -5.4], [0, Y - .8, -9.0]]; b.loft(C, [3.4, 4.7, 5.4, 4.8, 3.0], [3.4, 4.4, 5.0, 4.6, 3.0], 'ironhide', n=26, m=28, group='trunk', bias=-.06)
    c1, c2 = 1.0 * np.sin(w - .6) * (idle * .6 + walk), 1.8 * np.sin(w - 1.4) * (idle * .6 + walk); T = [[0, Y - .4, -8.0], [c1 * .3, Y - 2.6, -12.0], [c1, max(2.2, Y - 5.6), -16.2], [c2, 1.7, -20.4], [c2 * 1.3, 1.6 + .4 * br, -23.6]]
    if at in (0, 1) or hurt: T = [[0, Y - .2, -8.0], [1.4, Y - .6, -12.2], [3.4, Y + .2, -15.6], [5.0, Y + 2.0, -18.0], [5.6, Y + 4.2, -19.0]]
    b.loft(T, [2.9, 2.5, 2.0, 1.4, .3], [2.7, 2.2, 1.6, 1.0, .3], 'ironhide', n=26, m=18, group='trunk', bias=-.1)
    S = [V(*C[0]) + [0, .3, 1.0]] + C[1:] + [V(*C[-1]) + [0, -.6, -1.6]]; b.loft(S, [3.6, 5.6, 6.3, 5.7, 3.9, 2.9], [3.6, 5.0, 5.7, 5.3, 3.8, 2.7], 'iron', arc=(.10, .90), n=34, m=40, tex=scaled(11, 6.4), group='back', bias=.02)
    b.loft([V(*T[0]) + [0, .3, 1.5]] + T[1:], [3.5, 3.0, 2.5, 1.9, .5], [3.3, 2.7, 2.1, 1.5, .4], 'iron', arc=(.06, .94), n=34, m=26, tex=scaled(7, 7.6), group='tail', bias=.02)
    # head: a long wedge, plated to the brow, bare in the face
    nod = -.10 + {0: .5, 1: .75, 2: -.15, 3: .05}.get(at, .7 if hurt else 0) + .05 * br + .06 * np.sin(2 * w) * walk; q0 = V(0, Y + 1.4 - hunch * .4, 9.4 + lean); H = turned(q0 - [0, 1, 2], nod, .10 * np.sin(w) * idle + .06 * np.sin(w) * walk); h = lambda x, y, z: H(*(q0 + V(x, y, z)))
    b.loft([V(0, Y + .6, 6.0 + lean), h(0, 0, -.6)], [3.3, 3.1], [3.3, 2.9], 'ironhide', n=8, m=20, group='trunk')
    b.loft([h(0, .1, -1.6), h(0, .5, .6), h(0, .1, 3.0), h(0, -1.0, 5.6), h(0, -1.9, 7.8), h(0, -2.2, 8.8)], [2.6, 3.2, 2.9, 2.0, 1.25, .7], [2.5, 2.9, 2.6, 1.7, 1.05, .6], 'ironhide', n=26, m=24, group='head', bias=.06, tex=lambda q: q['L'] - .05 * (q['u'] < .4))
    b.ball(h(0, -1.75, 8.6), [.85, .65, .6], 'latchpit', bias=.2); b.loft([h(0, -2.3, 3.6), h(0, -2.9, 5.8), h(0, -2.9, 7.6)], [1.7, 1.2, .6], [.9, .6, .4], 'ironhide', n=9, m=12, bias=-.10)
    fw, upv = h(0, 0, 1) - h(0, 0, 0), h(0, 1, 0) - h(0, 0, 0)
    for r, (z, y, n) in enumerate(((3.0, 2.5, 1), (1.0, 3.2, 1), (-.9, 2.9, 2))):
        for j in range(-n, n + 1):
            if r == 0 and j == 0: continue
            a = j * (.85 if r < 2 else .62); plate(b, h(np.sin(a) * 2.9, .4 + np.cos(a) * (y - .5), z), -fw, h(np.sin(a), np.cos(a), 0) - h(0, 0, 0), 1.6, 3.2, .7, group=f'h{r}.{j}', bias=.04 * (-1) ** j)
    lockplate(b, h(0, 2.55, 3.1), h(0, .86, .55) - h(0, 0, 0), h(0, .5, -.86) - h(0, 0, 0), 2.35)
    for s in (-1, 1):
        eye(b, h(s * 2.15, .35, 4.0), .84, h(s * 2.15 + s * .8, .6, 4.75) - h(s * 2.15, .35, 4.0), 'latcheye', 'latchpit', pupil=.42, tilt=-s * .12, shut=.5 if hurt else .2 if at >= 0 else 0)
        b.loft([h(s * 1.5, 1.5, 4.8), h(s * 2.65, 1.75, 3.7), h(s * 3.1, 1.0, 2.2)], [.4, .55, .3], [.4, .5, .3], 'iron', n=9, m=10, bias=.05); b.loft([h(s * 2.7, 1.0, .4), h(s * 3.9, 1.5, -.2), h(s * 4.5, 1.1, -1.0)], [.9, 1.05, .25], [.4, .4, .2], 'ironhide', n=9, m=12, up=(0, .3, 1), bias=.04)
        for front in (True, False):
            st, lf, fold = gait(t, PHASE[front, s], 2.6, 1.8) if walk else ({(True, 1): .8, (True, -1): -.8, (False, 1): -.7, (False, -1): .8}[front, s], 0., 0.)
            if at in (2, 3) and front: st, lf, fold = 3.4, 2.8 - (at == 3) * 2.2, .5
            z0 = 5.2 if front else -5.6; foot = V(s * (4.2 if front else 4.0), lf, z0 + st + lean * .5 * front); hp = V(s * (3.4 if front else 3.2), Y + .2, z0 - (.2 if front else 0) + lean * .7 * front)
            (foreleg if front else hindleg)(b, hp, foot, 1.55 if front else 1.4, 'ironhide', 'ironhide', fold, bias=-.02); paw(b, foot, (s * .22, 0, 1), 1.7, 'ironhide', None, group=f'p{s}{front}', toes=3, bias=-.05)
            for i in (-1, 0, 1): q = foot + V(s * .22 + i * .95, .75, 1.3 - abs(i) * .25); L_ = 2.5 if front else 1.6; b.horn([q, q + V(i * .2, .35, L_ * .6), q + V(i * .25, -.65, L_)], [.62, .48, .08], 'brass', n=9, m=9, bias=.02)
            if front: plate(b, hp + V(s * 1.9, .6, -.2), (s * .1, -1, -.25), (s, .25, 0), 1.9, 4.0, group=f'sh{s}', bias=.04)
    return b
