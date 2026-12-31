"""Haybellow: a great long-haired bull whose coat is a season's hay and whose horns are where the lightning goes. Lying down it is a haystack, and people have leaned ladders on it."""
from anatomy import *
Mat('hay', ['#20140e', '#4a3018', '#7a5426', '#aa7e38', '#d0a654', '#ecce84', '#fbeec0'], lo=.24, hi=1.14)
Mat('haydark', ['#160e0c', '#301d14', '#533420', '#7a5230', '#a27644', '#c89e60'], lo=.24, hi=1.12)
Mat('haypale', ['#2c1e14', '#6c5030', '#a88850', '#d8bc7c', '#f4e2ae', '#fff8dc'], lo=.20, hi=1.08)
Mat('bullhide', ['#0a0c18', '#161c32', '#263050', '#3c4a70', '#5c6c90', '#8896b0'], gloss=.12, lo=.22, hi=1.12)
Mat('bullnose', ['#160f16', '#3a2c34', '#665058', '#96787a', '#c4a49c', '#e4ccc0'], gloss=.3, lo=.20, hi=1.08)
Mat('bolt', ['#8a5a14', '#e8ac2c', '#ffe46c', '#fffbd0', '#ffffff'], glow=True, n=5, lo=.12, hi=.9)
Mat('bullhoof', ['#08070c', '#14131c', '#25232e', '#3e3a46', '#64606a'], gloss=.25, lo=.2, hi=1.1)
Mat('bulleye', ['#4a2a0c', '#e09a20', '#ffe066', '#fffce0'], glow=True, n=4, lo=.2, hi=.8)
Mat('bullpit', ['#05060c', '#0a0c16', '#131726', '#1f253a'], n=3, lo=.5, hi=.9)
Mat('poppy', ['#30080c', '#80181c', '#cc3428', '#f4704c', '#ffc49c'], n=6, lo=.2, hi=1.0)
straw = lambda q: q['L'] - .12 * smooth(-np.abs(np.abs(q['v'] - .5) - .13), -.030, -.010) + .05 * np.sin(q['v'] * 50)
def hank(b, base, tip, w, mat, group=None, bias=0., out=(0, 0, 1), sag=1.2, thick=.34):
    """A hank of hay: broad where it hangs from, split to straws at the end."""
    q, e, o = V(*base), V(*tip), unit(V(*out)); d = e - q; b.loft([q, q + d * .42 + o * sag, q + d * .80 + o * sag * .7, e], [w * .75, w, w * .70, .10], [w * thick, w * thick, w * thick * .8, .08], mat, n=12, m=14, up=o + [.01, .02, 0], group=group, bias=bias, tex=straw)
def zigzag(b, P, r, power, seed=0):
    """A horn that is a bolt: straight runs and hard corners, the heart of it white."""
    P = [V(*p) for p in P]
    for i in range(len(P) - 1): a, c = P[i], P[i + 1]; d = unit(c - a); r0, r1 = r * (1 - .78 * i / (len(P) - 1)), r * (1 - .78 * (i + 1) / (len(P) - 1)); b.loft([a - d * r0 * .35, (a + c) / 2, c + d * r1 * .35 * (i < len(P) - 2)], [r0, (r0 + r1) / 2, r1 if i < len(P) - 2 else .06], None, 'bolt', n=9, m=10, sq=2.6, group=f'bolt{seed}', bias=-.42 + .62 * power, up=(.01, .02, 1))
def bull_head(b, h, off, s1, w, idle, k, pose, power, lie):
    b.loft([h(0, .4, -3.4), h(0, 1.0, -.6), h(0, .4, 3.0), h(0, -1.6, 6.6), h(0, -3.2, 9.4), h(0, -3.6, 10.8)], [3.6, 4.8, 4.2, 3.4, 3.5, 2.0], [3.4, 4.6, 4.2, 3.3, 3.0, 1.8], 'bullhide', n=30, m=28, sq=2.4, group='head', up=tuple(off(0, 1, 0))); b.loft([h(0, -2.2, 7.4), h(0, -3.3, 9.6), h(0, -3.8, 11.2)], [3.3, 3.8, 2.4], [2.5, 2.8, 1.9], 'bullnose', n=14, m=20, up=tuple(off(0, 1, 0))); b.loft([h(0, -3.0, 2.0), h(0, -5.2, 6.4), h(0, -6.0, 9.4)], [3.0, 2.3, 1.6], [1.8, 1.4, 1.0], 'bullhide', n=12, m=14, bias=-.08, up=tuple(off(0, 1, 0)))
    for s in (-1, 1):
        b.ball(h(s * 1.7, -3.1, 11.6), [.80, .62, .6], 'bullpit'); eye(b, h(s * 3.75, .1, 4.7), 1.55, off(s * .74, .06, .66), 'bulleye', 'bullpit', lid='bullhide', tilt=-s * .2, shut=1. if lie else .5 if pose == 'hurt' else .1)
        fl = .5 * np.sin(w + s) * idle; b.loft([h(s * 4.0, 1.6, -.8), h(s * 7.6, .6 + fl, -1.0), h(s * 10.6, -1.4 + fl, -.4)], [1.2, 2.0, .3], [.6, .8, .2], 'bullhide', n=12, m=12, up=(0, .4, 1)); [hank(b, h(s * (6.0 + i * 1.6), 1.0 - i * .5 + fl, -.6), h(s * (6.6 + i * 1.7), -4.6 - .4 * i + fl, -.2), 1.3, 'hay', group=f'er{s}', out=tuple(off(s * .3, 0, 1)), sag=.3) for i in range(3)]
        J = [(3.0, 3.6, -1.0), (8.6, 4.4, -1.2), (8.0, 8.0, -.8), (14.2, 9.4, -.6), (12.8, 14.0, .4), (17.4, 17.6, 1.0), (16.6, 23.4, 1.6)]; j_ = .5 * np.sin(2 * w) * (power > .4); zigzag(b, [h(s * x, y + j_ * (-1) ** i * (i > 1), z) for i, (x, y, z) in enumerate(J)], 1.75, power, seed=s)
    for i in range(9):                                          # the forelock, nearly down to the nose
        a = (i - 4) * .30; q = h(np.sin(a) * 4.2, 5.2 - abs(a) * .9, -.4 + np.cos(a) * 1.0); hank(b, q, h(np.sin(a) * 5.6 + .3 * s1 * idle, 2.9 - 1.0 * abs(a) - .5 * (i % 2), 5.4 + 1.4 * (i % 2) - abs(a) * 1.9), 1.75, 'haypale' if i % 3 == 1 else 'hay', group=f'fr{i % 3}', out=tuple(off(np.sin(a) * .7, .5, .9)), sag=1.5, bias=.03)
def rick(t, sleeping):
    """Asleep: the rick itself. Its nose is at the bottom of it."""
    b = Body(); w = 2 * np.pi * t; g = .35 * np.sin(w); power = .30 + .30 * max(0, np.sin(w)) if sleeping else .05; rng = np.random.default_rng(7); Hh = 37.
    rad = lambda y: np.interp(y, [0, 6, 16, 26, 33, Hh], [18.0, 19.4, 16.6, 10.6, 5.2, .4]); b.loft([[0, y, -3] for y in (0, 6, 16, 26, 33, 36)], [rad(y) - 1.6 if y < 34 else 1 for y in (0, 6, 16, 26, 33, 36)], [(rad(y) - 1.6) * .92 if y < 34 else 1 for y in (0, 6, 16, 26, 33, 36)], 'haydark', n=30, m=36, up=(0, 0, 1), bias=-.05)
    for row, (y0, y1) in enumerate(((37.6, 25), (31, 17.5), (24, 10), (16.5, 3.8), (9.5, .5))):
        n = [9, 15, 20, 23, 24][row]
        for i in range(n): a = (i + .5 * (row % 2)) / n * 2 * np.pi + rng.uniform(-.05, .05); r0, r1 = rad(y0 + g) * .86, rad(y1) + 1.3; o = V(np.sin(a), .35, np.cos(a) * .92); hank(b, V(np.sin(a) * r0, y0 + g + rng.uniform(-.8, .8), np.cos(a) * r0 * .92 - 3), V(np.sin(a + .06) * r1, max(.3, y1 + rng.uniform(-1.6, 1.6)), np.cos(a + .06) * r1 * .92 - 3), rng.uniform(2.6, 3.3), ('hay', 'hay', 'haypale', 'haydark')[rng.integers(0, 4)], group=f'r{row}{i % 2}', out=tuple(o), sag=1.1, bias=rng.uniform(-.07, .07))
    q0 = V(0, 7.2, 13.6); H = turned(q0, .16, 0, .02 * np.sin(w)); h = lambda x, y, z: H(*(q0 + V(x, y, z) * 1.0)); off = lambda *o: h(*o) - h(0, 0, 0); bull_head(b, h, off, 0, w, 0, 0, 'sleep', power, True)
    for x, y, a in ((-3.2, 36.6, .4), (2.6, 34.2, 2.0), (6.6, 28.0, 3.2)): poppy(b, V(x, y + g, 1.2 + (36 - y) * .75), w + a)
    return b
def poppy(b, q, a): b.loft([q - V(0, 2.4, .2), q + V(.2 * np.sin(a), 2.0, .2)], [.24, .22], None, 'haydark', n=6, m=6); c = q + V(.2 * np.sin(a), 2.4, .3); [b.ball(c + V(np.cos(i * 1.57) * .95, .1, np.sin(i * 1.57) * .95), [1.05, .62, 1.05], 'poppy', group='pop') for i in range(4)]; b.ball(c + [0, .30, .75], [.55, .5, .5], 'bullpit', bias=.2)
def haybellow(pose='idle', t=0.):
    w = 2 * np.pi * t; k = int(t * 4 + .01)
    if pose == 'sleep': return rick(t, True)
    if pose == 'faint' and k == 3: return rick(0, False)
    b = Body(); s1 = np.sin(w); idle, walk = pose == 'idle', pose == 'walk'; br = s1 * idle; at = k if pose == 'attack' else -1; power = {'idle': [.35, .45, .95, .5][k % 4], 'walk': .55, 'attack': [.7, 1.0, 1.25, .8][k], 'hurt': .2, 'faint': [.25, .15, .1][min(k, 2)]}[pose]
    sink = {'faint': [2.6, 9, 14][min(k, 2)], 'hurt': 2}.get(pose, {0: 1.4, 1: 2.6, 2: -.6, 3: .6}.get(at, 0)); lean = {0: -2.4, 1: -4.6, 2: 6.5, 3: 3}.get(at, -3 if pose == 'hurt' else 0); Y = 26.5 - sink - np.cos(2 * w) * .6 * walk + br * .3; sw = .9 * s1 * walk; fz = lean * .5; blow = 1.6 * walk + (2.6 if at == 2 else 0)
    C = [[0, Y - 1.0, -18.0], [sw, Y + .6, -14], [0, Y + .4, -4.0], [0, Y + 3.0, 6.0 + fz], [0, Y + 2.2, 12.6 + fz]]; W_, H_ = [4.6, 9.4, 11.0 + br * .2, 11.6, 7.6], [6.0, 9.4, 11.0 + br * .2, 13.2, 10.0]; b.loft(C, W_, H_, 'haydark', n=34, m=32, group='trunk', bias=-.06); SP, SW, SH = spline(C, 40), spline(W_, 40)[:, 0], spline(H_, 40)[:, 0]; rng = np.random.default_rng(3)
    # the coat, thatched on in courses from the belly up
    for row, (a0, ln, w0) in enumerate(((1.90, 13.5, 3.2), (1.42, 15.5, 3.4), (.92, 15.0, 3.4), (.44, 12.5, 3.2))):
        for s in (-1, 1):
            for i in range(9):
                j = int(np.clip(3 + (i + .5 * (row % 2)) * 4.1, 1, 38)); o = V(s * np.sin(a0), np.cos(a0) + .1, 0); q = SP[j] + V(s * np.sin(a0) * SW[j] * .96, np.cos(a0) * SH[j] * .96, 0); l = ln * rng.uniform(.82, 1.16); sway = .7 * np.sin(w - j * .16 + row) * (idle or walk); e = q + V(s * (1.4 + 3.2 * (row > 1) + sway), -l * (1. if row < 2 else .72), rng.uniform(-1.4, .4) - blow); 
                if row > 1: e[0] = s * max(abs(e[0]), SW[j] + 1.0)
                e[1] = max(e[1], 3.0 + rng.uniform(0, 1.5)) if not (pose == 'faint') else max(e[1], .4); hank(b, q, e, w0 * rng.uniform(.9, 1.1), ('hay', 'haydark', 'hay', 'haypale')[(i + row * 3) % 4] if row else ('haydark', 'hay')[i % 2], group=f'c{row}{s}{i % 2}', out=tuple(o), sag=1.3, bias=rng.uniform(-.06, .06) - .04 * (row == 0))
    for i in range(9): j = 37 - i * 4; [hank(b, SP[j] + V(s * .6, SH[j] * .98 + .4, .8), SP[j] + V(s * 6.4, SH[j] * .80 + .6, -4.2 - blow * .4), 3.0, 'haypale' if i % 2 else 'hay', group=f'rg{s}{i % 2}', out=(s * .5, 1, 0), sag=1.0, bias=rng.uniform(-.04, .06)) for s in (-1, 1)]
    for x, z, a in ((-2.0, 4.0, .3), (2.8, -1.0, 1.7), (-1.2, -7.6, 2.9)): j = int(np.interp(z, [-18, 12.6], [0, 39])); poppy(b, SP[j] + V(x, SH[j] + 2.2, 0), w + a)
    nod = {0: .15, 1: .42, 2: .05, 3: .1}.get(at, .3 if pose == 'hurt' else .4 if pose == 'faint' else .06) + .04 * br + .05 * np.sin(2 * w) * walk; q0 = V(0, Y + 3.0 - (3.6 if at in (0, 1) else 0) + (1.6 if at == 2 else 0), 20.6 + lean); H = turned(q0 - [0, 0, 4], nod, .10 * s1 * idle); h = lambda x, y, z: H(*(q0 + V(x, y, z) * 1.10)); off = lambda *o: h(*o) - h(0, 0, 0); b.loft([SP[36], h(0, .6, -2.6)], [7.6, 5.4], [9.6, 5.8], 'haydark', n=9, m=24, group='trunk')
    for i in range(11): a = (i - 5) * .42; q = SP[36] * .55 + h(0, 0, -3) * .45 + V(np.sin(a) * 6.4, np.cos(a) * 6.6 - 1.0, 0); hank(b, q, q + V(np.sin(a) * 4.0, -11.5 - 3.0 * np.cos(a * .5), 2.0 - blow), 2.7, ('hay', 'haypale', 'haydark')[i % 3], group=f'nk{i % 2}', out=(np.sin(a), .3, .5), sag=1.5, bias=.02)
    bull_head(b, h, off, s1, w, idle, k, pose, power, pose == 'faint' and k > 0)
    for i in range(5): a = (i - 2) * .5; hank(b, h(np.sin(a) * 2.6, -4.6, 5.0 - abs(i - 2)), h(np.sin(a) * 3.0, -10.4 + abs(i - 2) * .8, 4.4 - blow * .5), 1.5, 'haydark' if i % 2 else 'hay', group='brd', out=(np.sin(a), 0, .8), sag=.6)
    for s in (-1, 1):
        for front in (True, False):
            st, lf, fold = gait(t, PHASE[front, s], 4.8, 3.0) if walk else ({(True, 1): 1.4, (True, -1): -1.2, (False, 1): -1.2, (False, -1): 1.4}[front, s], 0., 0.)
            if at == 1 and front and s > 0: st, lf, fold = -3.0, 1.6, .4
            z0 = 9.6 if front else -12.6; f = V(s * 6.4, lf, z0 + st + fz * front); hp = V(s * 6.4, Y - 4.0, z0 + fz * front)
            if pose == 'faint' and k > 0: f = V(s * 8.4, 0, z0 + 3)
            b.loft([hp, hp * .5 + f * .5 + [0, .6, -.8 - fold * 1.5], f + [0, 3.4, 0]], [4.0, 3.0, 2.4], [4.6, 3.4, 2.6], 'bullhide', n=14, m=16, up=(0, 0, 1))
            for c in (-1, 1): b.loft([f + [c * 1.1, 3.6, -.4], f + [c * 1.35, 1.9, .5], f + [c * 1.5, .3, 1.6]], [1.6, 1.8, 1.5], [1.9, 2.2, 1.7], 'bullhoof', n=9, m=12, up=(0, 1, .2))
            for i in range(6): a = i * 1.05; hank(b, f + [np.sin(a) * 2.0, 6.6, np.cos(a) * 2.0 - .3], f + [np.sin(a) * 3.2, 1.4 + (i % 2), np.cos(a) * 3.2 - .3], 1.5, 'hay' if i % 2 else 'haydark', group=f'ft{s}{front}', out=(np.sin(a), 0, np.cos(a)), sag=.4)
    tl = 2.0 * np.sin(w) * idle; T = [[0, Y + 3, -18.0], [tl * .4, Y - 2, -21.6], [tl, Y - 10, -22.4]]; b.loft(T, [1.2, .9, .8], None, 'haydark', n=12, m=9); [hank(b, V(*T[-1]) + [0, .8, 0], V(*T[-1]) + [(i - 1) * 1.4 + tl * .3, -8.4, -.8], 1.5, ('hay', 'haypale', 'haydark')[i], group='tail', out=(0, 0, -1), sag=.6) for i in range(3)]
    if at in (1, 2) or (idle and k % 4 == 2):                  # and now and then one gets away
        for s in ((-1, 1) if at == 2 else (1,)): q = h(s * 16.6, 23.4, 1.6); D = V(s * .6, .5, .25) if at != 2 else V(-s * .2, -.2, 1.); P = [q]; [P.append(P[-1] + D * 4.2 + V((-1) ** i * 2.0, (-1) ** i * 1.2, 0)) for i in range(3 if at == 2 else 2)]; zigzag(b, P, .85, 1.1, seed=f'x{s}')
    return b
