"""Verdigrove: a garden cage of green copper that its garden has got up and walked off with. The gate stands open for the head; asleep it draws the head in, shuts the gate, and the flowers that only open at night come out along the bars."""
from anatomy import *
Mat('patina', ['#0c1f20', '#1b423f', '#2c675f', '#45907f', '#6fb7a0', '#a8dcc4', '#e0f6e4'], gloss=.25, lo=.20, hi=1.14)
Mat('oldcopper', ['#20100f', '#4a241a', '#7a3f27', '#a9623a', '#d18c58', '#efbf90'], gloss=.35, lo=.20, hi=1.12)
Mat('growth', ['#0b1a12', '#17351d', '#275527', '#417a30', '#69a23e', '#9cc856', '#d2e88c'], lo=.18, hi=1.18)
Mat('undergrowth', ['#081410', '#0f241a', '#183624', '#254d2e', '#386a38'], lo=.20, hi=1.15)
Mat('sprout', ['#142412', '#33591f', '#5a8a2a', '#8cb83c', '#c0dc68', '#ecf6b0'], lo=.18, hi=1.10)
Mat('rootwood', ['#170f10', '#33231d', '#533a2b', '#785a3e', '#a08058', '#c8ac7e', '#e8d6ac'], lo=.18, hi=1.18)
Mat('rootgap', ['#140c0e', '#22161a', '#36251f', '#4c362a'], n=4, lo=.25, hi=1.0)
Mat('grovemoss', ['#101c10', '#26401c', '#436426', '#6b8a34', '#9aae50', '#c8d080'], lo=.18, hi=1.12)
Mat('daybloom', ['#4a1030', '#9c2c54', '#d8587c', '#f49aa8', '#ffdcd4'], lo=.15, hi=1.0)
Mat('nightbloom', ['#5a5a90', '#8c98cc', '#c4d4ee', '#f0f8fc', '#ffffff'], n=4, lo=.15, hi=.95, glow=True)
Mat('bloomheart', ['#6a3c14', '#d89428', '#f8d060', '#fff4b8'], n=4, lo=.2, hi=.8, glow=True)
Mat('groveeye', ['#3a2008', '#b06c14', '#eaa830', '#ffe48c'], n=4, lo=.2, hi=.8, glow=True)
Mat('grovepit', ['#070a08', '#0c120e', '#172019', '#25322a'], n=3, lo=.5, hi=.95)
COP, UND, SPR, GAP, MOSS = (NAMES[n] for n in ('oldcopper', 'undergrowth', 'sprout', 'rootgap', 'grovemoss'))
H1 = lambda a, b=0.: np.modf(np.abs(np.sin(a * 12.9898 + b * 78.233)) * 43758.5453)[0]
YS = np.array([0., 7, 13, 18, 22, 24.6, 26.4]); RS = np.array([12.6, 13.4, 12.8, 10.4, 6.6, 3.2, 1.2])                          # the bell of the cage: height over the basin's lip, and how wide
wide = lambda y: np.interp(y, YS, RS)
def leaf(b, root, tip, w, mat='growth', out=(0, 1, 0), group=None, bias=0., sag=.5):
    r, e, o = V(*root), V(*tip), unit(V(*out)); L_ = np.linalg.norm(e - r); b.loft([r, r * .66 + e * .34 + o * sag * .8, r * .34 + e * .66 + o * sag, e - o * sag * .2], [w * .25, w, w * .86, .05], [w * .16, w * .22, w * .18, .05], mat, n=12, m=12, up=tuple(o + V(.01, .02, 0)), group=group, bias=bias, tex=lambda q: q['L'] + .16 * (np.abs(q['v'] - .5) < .045) - .08 * (q['v'] > .5))
def bloom(b, c, n_, r, open_, mat, group):
    """Five petals round a heart; shut it is a bud."""
    c, n_ = V(*c), unit(V(*n_)); s = unit(np.cross([.01, 1, .02], n_)); u = np.cross(n_, s)
    for i in range(5): a = i * 2 * np.pi / 5 + .3; d = s * np.cos(a) + u * np.sin(a); e = c + (d * open_ + n_ * (1.15 - open_ * .85)) * r; b.loft([c, c * .5 + e * .5 + n_ * r * .12, e], [r * .20, r * (.26 + .20 * open_), r * .10], [r * .15, r * .16, r * .06], mat, n=7, m=9, up=tuple(n_ + d * .02), group=group, bias=.10 + .06 * np.cos(a))
    if open_ > .4: b.ball(c + n_ * r * .28, r * .27, 'bloomheart', group=f'{group}h')
def wood(tw=5., gaps=.10, mossy=0.):
    """Roots grown together: strands that wind round, with dark between them."""
    def f(q): s = np.modf(q['v'] * 5 + q['u'] * tw * .4 + .12 * np.sin(q['u'] * 9))[0]; g = np.minimum(s, 1 - s); m = np.where(g < gaps, GAP, -1); m = np.where((np.abs(q['v'] - .5) < .20 * mossy) & (np.sin(q['u'] * 13 + q['v'] * 17) > -.5), MOSS, m); return q['L'] + .16 * (g - .25), m
    return f
def cage(b, C, gate, open_, night, sway, w, droop=0.):
    """All that is copper, and what is growing in it. C places a point of the cage, 0 is the middle of the basin's lip."""
    o = C(0, 0, 0); up_ = C(0, 1, 0) - o; pt = lambda a, y, r=0.: C(np.sin(a) * (wide(y) + r), y, np.cos(a) * (wide(y) + r))
    stripe = lambda q: (q['L'], np.where((np.sin(q['v'] * 2 * np.pi * 8) * .5 + np.sin(q['v'] * 31 + 2) * .5 > .72) & (q['u'] > .30), COP, -1))
    b.loft([C(0, y, 0) for y in (-8.6, -7.6, -4.6, -1.8, -.4, .4)], [5.0, 8.6, 11.8, 12.6, 13.4, 13.2], None, 'patina', n=24, m=40, up=tuple(C(0, 0, 1) - o), tex=stripe, group='basin')
    ring = lambda y, r, th, mat, g, a0=0., a1=2 * np.pi, n=49: b.loft([pt(a, y, r) for a in np.linspace(a0, a1, n)], [th] * n, None, mat, n=60, m=10, group=g, up=tuple(up_))
    ring(0, .6, 1.15, 'oldcopper', 'lip'); b.loft([C(0, -.6, 0), C(0, .9, 0), C(0, 1.6, 0)], [12.4, 11.8, .1], None, 'undergrowth', n=8, m=30, up=tuple(C(0, 0, 1) - o))
    # the green mass, and leaves by the armful pressed against the bars
    mass = lambda q: (lambda c, e: (q['L'] + .30 * (c - .5) - .1 * (e < .10), np.where(e < .13, UND, np.where(c > .80, SPR, -1))))(*cells(q['v'] * 17, q['u'] * 11, 3)); sq = 1 - .10 * droop
    b.loft([C(0, y * sq, 0) for y in (.4, 4, 9, 14, 18.4, 21.6, 23.4)], [10.2, 11.4, 11.6, 10.8, 8.2, 4.8, .3], None, 'growth', n=34, m=40, up=tuple(C(0, 0, 1) - o), tex=mass, group='mass', bias=-.12)
    for i in range(54):
        a, y = i * 2.39996, 2.0 + 19.5 * ((i + .5) / 54)**.85; aa = (a + np.pi) % (2 * np.pi) - np.pi
        if abs(aa) < .52 and y < 13: continue
        r = wide(y); d = V(np.sin(a), 0, np.cos(a)); l = 2.6 + 2.4 * H1(i, 1); fl = .25 * np.sin(w + i * 1.3) * (sway != 0); root = C(*(d * (r - 2.6) + V(0, y, 0))); tip = C(*(d * (r + .2 + 1.8 * H1(i, 3)) + V(np.cos(a) * (H1(i, 2) - .5) * 5 + fl, y + l * (.5 - 1.2 * H1(i, 5) - 1.2 * droop), -np.sin(a) * (H1(i, 2) - .5) * 5))); leaf(b, root, tip, 1.25 + .7 * H1(i, 4), 'sprout' if H1(i, 6) > .72 else 'growth', out=C(*(d * .8 + V(0, .6, 0))) - o, bias=.06 * (H1(i, 7) - .3))
    # ribs, hoops, the gate's arch, the finial
    for i in range(12):
        a = i * np.pi / 6
        ys = np.linspace(0, 26.4, 12) if i else np.linspace(13.6, 26.4, 7); b.loft([pt(a, y, .5) for y in ys], [.62] * len(ys), [.72] * len(ys), 'patina', n=38, m=10, up=tuple(C(np.sin(a), 0, np.cos(a)) - o), group=f'rib{i}', bias=.05); b.ball(pt(a, .1, 1.7), .85, 'oldcopper', bias=.08)
        if i % 2 and i not in (1, 11): b.loft([pt(a + .02 + x * .20, 13 + y, .8) for x, y in ((0, -4.6), (.75, -3.2), (1.15, -1.4), (.7, -.2), (.25, -.9), (.45, -1.9))], [.40, .42, .40, .38, .34, .2], None, 'patina', n=20, m=8, group=f'scr{i}'); b.loft([pt(a - .02 - x * .20, 13 + y, .8) for x, y in ((0, -4.6), (.75, -3.2), (1.15, -1.4), (.7, -.2), (.25, -.9), (.45, -1.9))], [.40, .42, .40, .38, .34, .2], None, 'patina', n=20, m=8, group=f'scl{i}')
    ring(13, .7, .74, 'oldcopper', 'hoop'); ring(20.4, .6, .62, 'oldcopper', 'hoop2')
    A = .50; arch = [pt(-A, 0, 1.0), pt(-A, 5, 1.0), pt(-A * .94, 9.4, 1.0), pt(-A * .55, 12.6, 1.0), pt(0, 13.9, 1.0), pt(A * .55, 12.6, 1.0), pt(A * .94, 9.4, 1.0), pt(A, 5, 1.0), pt(A, 0, 1.0)]; b.loft(arch, [.95] * 9, [1.05] * 9, 'patina', n=46, m=12, sq=2.6, group='arch', up=tuple(C(0, 0, 1) - o), bias=.08)
    b.loft([C(0, 25.6, 0), C(0, 27.2, 0), C(0, 28.4, 0), C(0, 30.0, 0), C(0, 31.4, 0), C(0, 34.4, 0)], [2.7, 2.2, 1.0, 1.7, 1.1, .08], None, 'oldcopper', n=24, m=18, group='finial', up=tuple(C(0, 0, 1) - o))
    # the gate itself, on its hinge; gate 1 wide open, 0 shut
    h0 = V(np.sin(A) * (wide(4) + 1.2), 0, np.cos(A) * (wide(4) + 1.2)); th = 2.25 * gate; W_ = 2 * h0[0]; d = V(-np.cos(th), 0, np.sin(th)); g = lambda x, y: C(*(h0 + d * x * W_ + V(0, y, 0) + V(np.sin(th), 0, np.cos(th)) * 1.0 * np.sin(np.pi * x)))
    ed = [g(0, .9), g(0, 9), g(.25, 11.8), g(.5, 12.8), g(.75, 11.8), g(1, 9), g(1, .9), g(.5, .9), g(0, .9)]; nn = tuple(C(np.sin(th), 0, np.cos(th)) - o); b.loft(ed, [.52] * 9, None, 'oldcopper', n=60, m=9, group='gate', up=nn)
    for x in (.25, .5, .75): b.loft([g(x, .9), g(x, 6), g(x, 11.8 + (x == .5))], [.42] * 3, None, 'patina', n=14, m=8, group='gateb', up=nn, bias=.05)
    b.loft([g(0, 6), g(.5, 6.0), g(1, 6)], [.5] * 3, None, 'oldcopper', n=14, m=8, group='gate', up=nn); b.ball(g(.94, 6), [1.1, 1.2, 1.1], 'oldcopper', bias=.12)
    # the garden's own way out: a crown of leaves about the finial, vines down the ribs
    for i in range(9): a = i * 2 * np.pi / 9 + .3; q = .2 * np.sin(w + i) * (sway != 0); d_ = V(np.sin(a), 0, np.cos(a)); leaf(b, C(*(d_ * 1.4 + V(0, 25.2, 0))), C(*(d_ * (6.4 + 1.6 * (i % 3)) + V(q, 27.4 - 1.6 * (i % 2) - 5 * droop - (i % 3), q))), 1.7, 'sprout' if i % 3 == 0 else 'growth', out=C(0, 1, 0) - o, sag=1.5)
    for j, (a, y0, y1) in enumerate(((.98, 20, -3), (2.35, 23, 3), (3.9, 22, -4), (5.25, 21, 1))):
        ys = np.linspace(y0, y1, 11); P = [pt(a + .16 * np.sin(i * 1.1 + j) + .03 * np.sin(w + i * .7) * (sway != 0) * (i > 7), max(y, 0), 1.3 + .25 * np.cos(i * 1.7) + (.7 if y < 2 else 0)) + (C(0, min(y, 0), 0) - o) for i, y in enumerate(ys)]; b.loft(P, np.linspace(.62, .30, 11), None, 'sprout', n=40, m=9, group=f'vine{j}', bias=-.05)
        for i in range(1, 11): p = P[i]; n_ = unit(p - C(0, ys[i], 0)); s_ = unit(np.cross(n_, up_)) * (-1)**i; leaf(b, p, p + s_ * 2.7 + n_ * 1.0 - up_ * (.5 + droop), 1.05, 'growth' if i % 3 else 'sprout', out=n_, bias=.05)
        for i in (2, 5, 8): p = P[i]; n_ = unit(p - C(0, ys[i], 0)); bloom(b, p + n_ * .9 + up_ * .5, n_ + up_ * .3, 2.3 if night else 1.75, open_, 'nightbloom' if night else 'daybloom', f'bl{j}{i}')
def verdigrove(pose='idle', t=0.):
    b = Body(); w = 2 * np.pi * t; k = int(t * 4 + .01); idle, walk, sleep = pose == 'idle', pose == 'walk', pose == 'sleep'; at = k if pose == 'attack' else -1; fa = k if pose == 'faint' else -1; s1 = np.sin(w)
    Y = {'idle': 18.6 + .3 * s1, 'walk': 18.6 + .45 * np.sin(2 * w), 'attack': [17.4, 20.0, 18.0, 18.4][k], 'hurt': 16.6, 'faint': [17, 13, 9.4, 9.0][k], 'sleep': 9.0 + .12 * s1}[pose]; Z = {'attack': [-1.6, -2.6, 3.0, 1.0][k], 'hurt': -2.0}.get(pose, 0.); dn = (18.6 - Y) / 9.6
    nod = {'attack': [-.05, -.13, .11, .04][k], 'hurt': -.08, 'faint': [.02, .06, .08, .09][k]}.get(pose, 0.); roll = {'walk': .05 * s1, 'faint': [0, .03, .07, .08][k]}.get(pose, .010 * s1); T = turned((0, -8, 0), nod, 0, roll); C = lambda x, y, z: V(0, Y, Z) + T(x, y, z)
    gate = {'sleep': 0., 'hurt': .75, 'faint': [1., .95, .88, .85][k], 'attack': [1., 1.1, 1.15, 1.05][k]}.get(pose, 1 + .03 * s1); drp = {'hurt': .25, 'faint': [.2, .5, .9, 1][k]}.get(pose, 0.); cage(b, C, gate, {'sleep': .95 + .05 * s1, 'faint': [.7, .5, .2, .1][k], 'hurt': .6}.get(pose, .85), sleep, 1 if (idle or walk) else 0, w, drp)
    # four legs of root, bound at the ankle with the copper feet the cage once stood on
    for s in (-1, 1):
        for fr in (True, False):
            f_, l_, fo = gait(t, PHASE[(fr, s)], 3.0, 2.6, .72) if walk else (0, 0, 0); sz = 1 if fr else -1; sp = 1 + .32 * dn; hip = C(s * 7.4, -5.4, sz * 6.6); foot = V(s * 9.6 * sp, l_, sz * 8.6 * sp + f_ + Z * .15); kn = hip * .5 + foot * .5 + V(s * (2.6 + 1.6 * dn), .8 + 2.2 * dn + fo * 1.2, sz * 1.2 + fo * 1.4)
            if at in (1, 2) and fr: foot = foot + V(0, [0, 2.2, 0][at], [0, 1, 3.0][at])
            kn[1] = max(kn[1], 3.6); an = foot + V(0, 3.0, 0); gname = f'leg{s}{sz}'
            b.loft([hip + V(0, 1.6, 0), hip, kn, an, foot + V(0, .6, 0)], [4.2, 4.2, 3.3, 2.7, 3.2], None, 'rootwood', n=30, m=24, up=(0, .1, 1), tex=wood(4, .09, .9), group=gname); b.loft([an + V(np.cos(a) * 2.8, .1 * np.sin(a * 2), np.sin(a) * 2.8) for a in np.linspace(0, 2 * np.pi, 21)], [.62] * 21, [.95] * 21, 'oldcopper', n=26, m=9, group=f'{gname}r')
            for i, a in enumerate((-.95, -.3, .35, 1.0)): a2 = a + s * .35 + (0 if fr else 0); d = V(np.sin(a2), 0, np.cos(a2)); b.loft([foot + V(0, 1.7, 0) + d * 1.2, foot + V(0, 1.3, 0) + d * 3.6, foot + V(0, .35, 0) + d * 5.4], [1.25, .95, .25], None, 'rootwood', n=10, m=11, group=f'{gname}t{i}', bias=.04)
            leaf(b, kn + V(s * 2.6, 1.0, 0), kn + V(s * 5.6, 1.6 - 2 * dn, .8), 1.2, 'sprout', out=(0, 1, 0))
    if sleep: b.ball(C(0, 4.4, 9.8), [3.6, 3.4, 3.4], 'undergrowth', bias=-.1); return b
    # the head, out through its gate: root and moss, and as old as the garden
    ex = {'idle': .4 * np.sin(w - .6), 'walk': .5 * np.sin(2 * w), 'attack': [-2.4, -3.4, 6.6, 2.4][k], 'hurt': -4.2, 'faint': [0, .6, 1.2, 1.4][k]}[pose]; low = {'faint': [-.6, -3.4, -6.4, -7.0][k], 'attack': [.6, 2.4, -1.2, -.4][k], 'hurt': .6}.get(pose, .35 * np.sin(w - .6)); N = turned((0, 0, 0), {'attack': [-.1, -.35, .12, .05][k], 'hurt': -.22, 'faint': [.1, .2, .25, .25][k]}.get(pose, -.12 + .04 * np.sin(w - 1)), .10 * np.sin(w) * idle, {'faint': [0, .05, .16, .2][k]}.get(pose, 0)); hc = C(0, 5.6, 16.0) + V(0, low, ex); hc[1] = max(hc[1], 4.0); F = lambda x, y, z: hc + N(x, y, z)
    b.loft([C(0, 3.0, 5), C(0, 4.6, 10.5), hc * .62 + C(0, 4.6, 10.5) * .38 + V(0, .9, 0), F(0, .2, .6)], [4.4, 4.0, 3.5, 3.5], [4.6, 4.2, 3.7, 3.6], 'rootwood', n=26, m=26, tex=wood(5, .09, .9), group='neck')
    skull = lambda q: (lambda m: (q['L'] + .05 * np.sin(q['u'] * 26) * np.sin(q['v'] * 21), m))(np.where((np.abs(q['v'] - .5) < .17 - .16 * q['u']) & (q['u'] < .8), MOSS, np.where((np.abs(np.modf(q['v'] * 7 + .2 * np.sin(q['u'] * 8))[0] - .5) < .07) & (q['u'] < .62), GAP, -1)))
    gp = {1: .5, 2: 1., 3: .4}.get(at, .3 if pose == 'hurt' else 0.)
    b.loft([F(0, .4, -1.6), F(0, 1.0, 1.4), F(0, .9, 4.4), F(0, -.1, 7.6), F(0, -1.1, 9.6), F(0, -1.5, 10.2)], [3.4, 4.3, 4.1, 3.1, 2.3, .3], [3.3, 3.6, 3.2, 2.5, 1.9, .3], 'rootwood', n=30, m=28, tex=skull, group='skull'); b.loft([F(0, -2.2, -.4), F(0, -2.9 - gp * .6, 3.2), F(0, -3.1 - gp * 1.9, 6.8), F(0, -2.9 - gp * 2.6, 8.9)], [2.8, 3.3, 2.5, .9], [1.3, 1.4, 1.1, .5], 'rootwood', n=18, m=20, group='jaw', tex=wood(2, .06), bias=-.04)
    if gp: b.ball(F(0, -1.9 - gp * .7, 5.4), [2.6, .8 + gp * .7, 3.0], 'grovepit')
    b.horn([F(0, -1.6, 9.2), F(0, -2.4, 10.3), F(0, -3.5, 10.2)], 1.05, 'oldcopper', n=9, m=10, tip=.12, bias=.05)                                      # a beak shod in copper
    sh = {'hurt': .5}.get(pose, [.2, .6, 1, 1][fa] if fa >= 0 else 0)
    for s in (-1, 1):
        c = F(s * 3.3, 1.35, 5.1); eye(b, c, 1.40, F(s * 4.3, 1.5, 6.9) - c, 'groveeye', 'grovepit', pupil=.32, lid='rootwood', tilt=s * .12, shut=sh); lock(b, F(s * 1.5, 3.2, 6.6), F(s * 5.0, 3.7, 2.8), .80, 'grovemoss', out=(s * .2, .7, .6), thick=.8, sag=.5, group=f'gbrow{s}'); b.loft([F(s * 3.5, -1.6 - gp * .4, 1.4), F(s * 3.5, -1.85 - gp * .5, 4.2), F(s * 2.2, -2.1 - gp * .5, 7.6)], [.20, .26, .16], None, 'grovepit', n=12, m=8)
        q = .3 * np.sin(w + s); b.loft([F(s * 2.6, 2.6, 0), F(s * 5.0, 4.4, -.4), F(s * 7.0, 7.4 + q, .4), F(s * 6.6, 9.8 + q, 1.6), F(s * 5.0, 9.8 + q, 2.4), F(s * 5.0, 8.5 + q, 2.4)], [1.15, 1.0, .8, .6, .48, .25], None, 'rootwood', n=26, m=11, tex=lambda q_: (q_['L'], np.where(q_['u'] > .62, SPR, -1)), group=f'horn{s}')           # horns that are still growing
        leaf(b, F(s * 6.4, 5.9 + q, 0), F(s * 9.2, 6.9 + q - 3 * drp, -.8), 1.25, 'sprout', out=(0, 1, .2)); leaf(b, F(s * 3.2, .8, -.6), F(s * 7.0, -.4 - 1.5 * drp, -1.4), 1.6, 'growth', out=(0, .8, .5), sag=.8)                                              # and a leaf for an ear
    for i, (x, l, z) in enumerate(((-1.6, 3.4, 4.6), (0, 4.8, 5.6), (1.5, 3.8, 4.4), (-.7, 4.2, 3.2), (.8, 4.4, 2.6))): sw = .4 * np.sin(w - i) * (idle or walk); p = F(x, -3.4 - gp * 1.6, z); e = V(p[0] + sw, max(p[1] - l, .3), p[2] - .8 - walk); b.loft([p, p * .5 + e * .5, e], [1.0, .85, .1], [.6, .55, .1], 'grovemoss', n=10, m=10, up=(0, .1, 1), group=f'beard{i}', bias=.03 * (i % 2))
    # two vines it uses for hands: rolled up at the gate, and flung out when it means it
    for s in (-1, 1):
        r0 = C(s * 9.6, 1.6, 10.6); sw = .5 * np.sin(w + s)
        if at in (1, 2): P = [r0, r0 + V(s * 4, 5, 2), r0 + V(s * 6, 11, 0), r0 + V(s * 4.4, 15, -4), r0 + V(s * 2, 14.4, -7)] if at == 1 else [r0, r0 + V(s * 3.4, 4, 6), r0 + V(s * 1.6, 3.4, 13), r0 + V(-s * 2.4, -2, 19), r0 + V(-s * 5.0, -7, 22.5)]
        else: g_ = -8.0 * min(dn, 1); P = [r0, r0 + V(s * 3.0, 1.2, 2.2), r0 + V(s * 4.6 + sw * .3, -3.2, 3.0), r0 + V(s * 4.4 + sw, -8.0, 3.2), r0 + V(s * 2.6 + sw, -10.0, 3.8), r0 + V(s * 1.8 + sw, -8.2, 4.0), r0 + V(s * 3.0 + sw, -7.2, 3.8)]; P = [V(p[0], max(p[1], .7), p[2]) for p in P]
        b.loft(P, np.interp(np.linspace(0, 1, len(P)), [0, .5, 1], [1.05, .85, .25]), None, 'sprout', n=36, m=11, group=f'arm{s}', bias=-.04); PP = spline(np.array(P), 9)
        for i in range(1, 9): d = V(s * (1 if i % 2 else -.7), .3 - drp, .5 if i % 2 else 1); leaf(b, PP[i], PP[i] + unit(d) * 2.7, 1.05, 'growth' if i % 3 else 'sprout', out=(0, .8, .6))
    return b
