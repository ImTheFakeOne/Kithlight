"""Outfit 9, the Duellist: a close doublet with a skirt of tabs, slashed upper sleeves, gauntlets, high turned boots, a short cape from the left shoulder, a slim sword at the right hip."""
from keeper import *
from outfit_6 import WAIST, BACK, bell, bodice, inside, stud
mat("o9-boot", "leather", -.13); GLOVES = "leather"
def leg(b, g, side):
    l = g.leg[side]; r, dim = l["r"], l["dim"]; K, A = np.array(l["knee"]), np.array(l["ankle"]); v = (A - K) / max(np.hypot(*(A - K)), .01)
    trousers(b, g, side, "trim"); boot(b, g, side, "o9-boot", .3, None); c = K + v * 2.6
    b.lay(Form("leather", bias=dim + .02, shade=.24).tube([tuple(c + v * 1.5), tuple(c - v * 1.1)], [2.15 * r, 2.85 * r], .8)); q = np.array(l["shin"](.95)); n = np.array([-v[1], v[0]]); b.lay(Form("leather", line=.24, shade=.08, bias=dim).tube([tuple(q - n * 2 * r - v * .4), tuple(q + n * 2 * r)], [.42, .42]))
def arm(b, g, side):
    l = g.limb[side]; r, dim = l["r"], l["dim"]; A, E, Q, d = (np.array(l[k]) for k in ("shoulder", "elbow", "wrist", "dir")); m = lambda t: tuple(A + (E - A) * t); v = (E - A) / max(np.hypot(*(E - A)), .1); n = np.array([-v[1], v[0]])
    b.lay(Form("main", bias=dim).tube([m(.6), tuple(E), tuple(Q)], [1.9 * r, 1.8 * r, 1.5 * r]).fold([(E[0] - 2, E[1] - .6), (E[0] + .8, E[1] - .2)], .45, -.5))
    f = Form("linen", bias=dim + .1, shade=.18).tube([m(-.05), m(.35), m(.72)], [2.2 * r, 2.95 * r, 2.1 * r]); b.lay(f)                      # the lining shows between the panes
    for t in (-1.95, 0, 1.95): b.lay(Form("main", bias=dim + .02, line=.34, shade=.06).tube([tuple(A + n * t * .6 * r - v * .8), tuple(A + (E - A) * .35 + n * t * 1.1 * r), tuple(A + (E - A) * .74 + n * t * .75 * r)], [.8 * r, .85 * r, .75 * r]).inside(f))
    b.lay(Form("main", bias=dim, shade=.1).tube([tuple(A + (E - A) * .74 - n * 1.6 * r), tuple(A + (E - A) * .74 + n * 1.6 * r)], [.6, .6]))
    c = Q - d * 3; b.lay(Form("leather", bias=dim).tube([tuple(Q + d * .4), tuple(Q - d * 1), tuple(c)], [1.35 * r, 1.6 * r, 2.35 * r], .9)); w = np.array([-d[1], d[0]]); b.lay(Form("leather", bias=dim + .1, line=.25, shade=.08).tube([tuple(c - w * 2 * r), tuple(c + w * 2 * r)], [.42, .42]))
def _sword(g):
    """Where it hangs: the mouth of the sheath, and which way it points."""
    x, y, dx, dy = dict(s=(-4.4, 38.6, -.46, .89), se=(-2.2, 38.8, -.62, .78), e=(.6, 38.4, -.74, .67), ne=(3.6, 38.2, -.42, .91), n=(5.6, 38.4, .30, .95))[g.face]; X, Y = g.hips((x, y))[0]
    if g.p.sit: dx, dy = dict(s=(-.98, .17), se=(-.96, .28), e=(-.99, .13), ne=(-.93, .36), n=(.98, .20))[g.face]             # laid flat behind when sitting
    d = np.array([dx, dy]) + (g.sway * .04, 0); d /= np.hypot(*d); n = np.array([-d[1], d[0]]); return lambda t, s=0.: tuple(np.array([X, Y]) + d * t + n * s)
def skirt(b, g):
    q = _sword(g); sheath = lambda: (b.lay(Form("leather", bias=-.12).tube([q(0), q(9), q(17.4)], [.95, .85, .62]).fold([q(1), q(16)], .3, .4, 0)), b.lay(Form("metal", line=.3).tube([q(15.4), q(17.9)], [.85, .5])), b.lay(Form("metal", line=.3).tube([q(.2), q(1.6)], [1.1, 1.05])))
    if g.face in ("s", "se"): sheath()
    x0, x1 = WAIST[g.face]; n = dict(s=6, se=5, e=4, ne=5, n=6)[g.face]; k = BACK[g.face]; w = g.sway * .4; X = lambda t, y: (x0 + (x1 - x0) * t) * (1 + (y - 37) * .035) + (w - k * g.air * .6 * (1 - t)) * (y - 37) / 5
    for i in sorted(range(n), key=lambda i: -abs(i + .5 - n / 2)):                                          # overlapping tabs below the waist
        a, c = i / n - .03, (i + 1) / n + .03; y = 42.4 - abs(i + .5 - n / 2) * .35; pts = g.hips((X(a, 36), 36, 1), (X(c, 36), 36, 1), (X(c, y), y, 1), (X((a + c) / 2, y), y + .5), (X(a, y), y, 1)); f = Form("main", bias=.02 - .12 * i / n, shade=.16).shape(pts, 1.5, .85); b.lay(f)
        b.lay(Form("linen", line=.2, shade=0, bias=-.06).tube(g.hips((X(a, y), y - .45), (X((a + c) / 2, y), y), (X(c, y), y - .45)), [.34] * 3).inside(f))
    if g.face in ("e", "ne", "n"): sheath()
def torso(b, g):
    f = bodice("main", g, 5.2); P = g.chest; face = g.face
    for s in (-1, 1): f.fold(P((s * 5.6, 33), (s * 3.2, 34.8)), .45, -.4)
    b.lay(f)
    if face in ("s", "se"):
        x = dict(s=0, se=3.4)[face]; X = round(P((x, 32))[0][0] * S) / S; q = Form("main").tube([(X, P((x, 26))[0][1]), (X, P((x, 37))[0][1])], [.3] * 2); b.L[q.on & f.on] -= .3
        for y in np.arange(27.8, 36, 1.9): stud(b, X, P((x, y))[0][1])
        for s in ((-1, 1) if face == "s" else (-1,)): q = Form("main").tube(P((x + s * 4.9, 26), (x * .98 + s * 2.9, 31), (x * .92 + s * 1.9, 36.6)), [.3] * 3); b.L[q.on & f.on] -= .2; b.L[nd.shift(q.on, (0, -1), order=0) & f.on] += .10   # a shaped seam
    if face in ("n", "ne"): q = Form("main").tube(P((0, 25), (0, 37)), [.3, .3]); b.L[q.on & f.on] -= .26
def belt(b, g):
    P = g.hips; x0, x1 = WAIST[g.face]; b.lay(Form("leather", shade=.2).tube(P((x0 - .1, 37.3), ((x0 + x1) / 2, 37.6), (x1 + .1, 36.3)), [.75] * 3, .8))
    if g.face in ("s", "se"): X, Y = P((dict(s=1, se=3.8)[g.face], 36.2))[0]; b.dab(X, Y, "cddb\nd..b\nc..a\nbbaa", dict(a=("metal", 3), b=("metal", 5), c=("metal", 7), d=("metal", 8)))
def _hilt(b, g):
    """Dark grip, round pommel, a plain cross guard: drawn last, clear of belt and cuff."""
    q = _sword(g)
    if g.face in ("n", "ne"): return
    b.lay(Form("jerkin", bias=-.05, line=.6, shade=.2).tube([q(-.6), q(-4)], [.72, .7]))
    for pts, r, hi in (([q(-1.1, -2.6), q(-.6, 0), q(-1.1, 2.6)], [.6, .7, .6], 7), ([q(-4.4), q(-4.7)], [1.05, 1.0], 8)):
        f = Form("metal", line=.6, shade=.2).tube(pts, r); b.lay(f); on = f.on; b.fix[on] = 6; b.fix[on & ~nd.shift(on, (1, 0), order=0)] = hi; b.fix[on & ~nd.shift(on, (-1, 0), order=0)] = 3
def _over(b, g):
    """The cape's yoke, drawn over the shoulder and the arm."""
    P = g.chest; f = Form("trim", bias=.06, shade=.26)
    if g.face == "s": f.shape(P((1.8, 25.2, 1), (4.4, 24.4), (7.6, 25.4), (10, 28.4), (11.6, 32.8), (11.9, 35.6, 1), (9.4, 33.4), (7, 31.2), (4, 28.6)), 2.8, .9).fold(P((3.6, 26.4), (7, 28.4), (10.2, 33)), .5, -.6).fold(P((5, 25.6), (8.4, 28), (11, 33)), .5, .4)
    elif g.face == "se": f.shape(P((3.4, 24.8, 1), (5, 24.6), (7.2, 26.4), (8.6, 30), (8.6, 33, 1), (6.8, 30.6), (4.4, 28.2)), 2, .9).fold(P((4.4, 26), (7, 28.4), (8.2, 32)), .45, -.5)
    else: return
    b.lay(f); a = P((2.6, 26.6), (-.8, 28.2), (-4.4, 26.6)) if g.face == "s" else P((3.8, 26.2), (1.4, 27.8), (-1.8, 26.4)); b.lay(Form("leather", line=.3, shade=.14, bias=.04).tube(a, [.42] * 3))
    for (X, Y), r in ((a[0], 1.1), (a[2], .8)): b.lay(Form("metal", shade=.18, line=.42).tube([(X, Y), (X + .1, Y)], [r, r])); 
def back(b, g):
    """The cape itself: short, heavy, lined with the main cloth, swinging from one shoulder."""
    P, a, w = g.chest, g.air, g.sway; f = Form("trim", bias=.02, shade=.24); face = g.face
    if face == "s": pts = [(1, 25), (6, 25.2), (9.8, 27.8), (12.4, 35), (15 + w * .5 + a, 44.6, 1), (12.6 + w * .6, 46.4), (9.4 + w * .6, 47.2, 1), (6 + w * .4, 47.6), (3, 47, 1), (2.6, 34)]; fo = [((8, 28), (9.8, 37), (11.6 + w * .6, 46.6), .75, -.9), ((9.6, 29), (11.6, 37), (13.6 + w * .6, 45.6), .7, .55), ((6, 30), (6.8, 38), (7.4 + w * .5, 47.4), .7, -.7)]
    elif face == "se": pts = [(1, 25), (5.4, 25), (8, 28), (9.6, 35), (10.6 + w * .4 + a * .4, 43.6, 1), (8 + w * .4, 45, 1), (4, 45.4), (0, 45, 1), (0, 34)]; fo = [((6.6, 28), (7.8, 36), (8.6 + w * .4, 44.6), .7, -.8), ((7.8, 30), (9, 37), (9.8 + w * .4, 43.6), .5, .5)]
    elif face == "e": pts = [(-3.4, 25), (.2, 25.4), (.2, 31), (-2, 38), (-3.6 - a * .8, 46.4, 1), (-6 - a * 1.2, 47), (-9.6 - a * 1.8, 45.2, 1), (-7.6 - a, 37), (-5.6, 29.6)]; fo = [((-2.4, 27), (-4, 37), (-5.8 - a * 1.2, 47), .75, -.9), ((-4, 28), (-6, 37), (-8 - a * 1.5, 46), .7, .6), ((-.8, 29), (-2.4, 37), (-4.2 - a, 46.4), .6, .45)]
    elif face == "ne": pts = [(-5, 25), (1.4, 24.8), (2.4, 28), (.8, 37), (.2 - a * .5, 46.6, 1), (-4 - a * .8, 47.6), (-9.4 - a * 1.4, 45.4, 1), (-8.8 - a * .6, 36), (-7.6, 28.6)]; fo = [((-1, 26), (-1.6, 37), (-2.4 - a * .7, 47.4), .8, -.9), ((-4, 26), (-5.2, 37), (-6.2 - a, 47), .8, -.8), ((-2.8, 26.4), (-3.4, 37), (-4.4 - a, 47.4), .7, .5), ((-6, 27.6), (-7.2, 37), (-8 - a * 1.2, 46), .7, .5)]
    else: pts = [(2.2, 24.6), (-4, 24.6), (-8, 26.8), (-9, 32.4), (-9.6 + w * .4 - a * .6, 39, 1), (-7.8 + w * .6, 42.6), (-4.8 + w * .6, 46), (-1 + w * .5, 47, 1), (1.2, 37), (3, 28)]; fo = [((-6.4, 27), (-8.4, 36), (-9.8 + w * .6, 46.6), .8, .6), ((-4.4, 26.4), (-6, 36), (-7 + w * .6, 47.4), .8, -.95), ((-1.8, 26), (-2.8, 36), (-3.6 + w * .5, 47.4), .8, -.85), ((.2, 26), (-.8, 36), (-1.8 + w * .5, 47), .7, .5)]
    f.shape(P(*pts), 4.4, .88).slope(-.03, -.022, (0, 35))
    for p0, p1, p2, wide, high in fo: f.fold(P(p0, p1, p2), wide, high, 0)
    b.lay(f); on = f.on; e = on & ~nd.shift(on, (-1, 0), order=0) & (YY > px(0, P((0, 43))[0][1])[1]); h = e | (nd.shift(e, (-1, 0), order=0) & on); b.mat[h & (b.part == b.n)] = ID["main"]; b.L[h & (b.part == b.n)] += .12        # the lining turned over at the hem
    if face in ("n", "ne"): b.lay(Form("trim", bias=.08, shade=.2).shape(P((-7.6 if face == "n" else -6.6, 26.6), (-3, 24), (3 if face == "n" else 1.6, 24.4), (2.6 if face == "n" else 1.8, 27), (-2, 28), (-7 if face == "n" else -6.4, 29)), 1.6).fold(P((-6, 27.4), (-2, 26), (2, 25.8)), .4, -.5))
def shoulder(b, g): _hilt(b, g); _over(b, g)
def behind_neck(b, g): b.lay(Form("main", bias=-.3).shape(g.chest((-3.4, 21.6), (3.4, 21.6), (3.6, 26, 1), (-3.6, 26, 1)), 2))
def top(b, g):
    P = g.chest; x = dict(s=0, se=2.9).get(g.face)
    if x is not None: b.lay(Form("linen", bias=.04, line=.3, shade=.1).shape(P((x - 1.6, 24.4), (x + 1.2, 24.4), (x + .9, 27), (x, 28.2, 1), (x - 1, 27)), 1))      # the shirt at the throat
    F = lambda k: Form("main", bias=k, line=.32); L = lambda k, *q: b.lay(Form("linen", bias=.14 + k, line=.2, shade=0).tube(P(*q), [.45] * len(q)))
    if g.face == "s":
        for s, k in ((-1, .04), (1, -.06)): b.lay(F(k).shape(P((s * 3.6, 22, 1), (s * 1.9, 24), (s * .5, 25.6, 1), (s * .4, 27.2, 1), (s * 2.8, 26.4), (s * 4, 24.8)), 1.1)); L(k, (s * 3.6, 21.9), (s * 1.9, 23.9), (s * .5, 25.5))
    if g.face == "se": b.lay(F(-.06).shape(P((4.2, 23.2, 1), (3.2, 25.4, 1), (3.2, 27, 1), (4.5, 26)), 1)); L(-.06, (4.2, 23.1), (3.3, 25.3)); b.lay(F(.03).shape(P((-3.5, 21.8, 1), (-.4, 23.4), (2.6, 25.6, 1), (2.4, 27.2, 1), (-1.4, 26.6), (-4, 25)), 1.2)); L(.03, (-3.4, 21.7), (-.4, 23.3), (2.6, 25.5))
    if g.face == "e": b.lay(F(.02).shape(P((-3.5, 21.6, 1), (-.8, 23), (2.6, 24.8, 1), (2.4, 26.8, 1), (-1.4, 26.4), (-4, 25)), 1.3)); L(0, (-3.4, 21.5), (-.8, 22.9), (2.6, 24.7))
    if g.face in ("ne", "n"): k = 1 if g.face == "n" else .9; b.lay(F(-.03).shape(P((-3.6 * k, 21.9, 1), (0, 22.6), (3.6 * k, 21.9, 1), (4 * k, 25), (0, 26), (-4 * k, 25)), 1.3)); L(-.04, (-3.5 * k, 21.9), (0, 22.6), (3.5 * k, 21.9))
