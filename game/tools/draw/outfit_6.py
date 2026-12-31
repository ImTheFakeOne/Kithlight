"""6 Riverman: a stiff oilskin coat that runs the rain off, a caped shoulder, a collar up to the ears, a doubled rope for a belt, a hank of line on the hip, sea boots."""
from keeper import *
mat("o6-boot", "leather", -.10)
def _rope(b, pts, r=.62, mat="trim", bias=.05, line=.34):
    """Laid rope: a round line with its strands slanting across it."""
    f = Form(mat, bias=bias, line=line, shade=.14).tube(pts, [r] * len(pts)); b.lay(f); k = f.on & (b.part == b.n); b.L[k & ((XX + YY) % 4 < 1)] -= .26; b.L[k & ((XX + YY) % 4 == 2)] += .07
def arm(b, g, side):
    l = g.limb[side]; r, dim = l["r"], l["dim"]
    S0, E, Q = l["shoulder"], l["elbow"], l["wrist"]; f = Form("main", bias=dim).tube([S0, ((S0[0] + E[0]) / 2, (S0[1] + E[1]) / 2), E, Q], [2.7 * r, 2.8 * r, 2.7 * r, 2.6 * r])
    f.fold([(E[0] - 2.4, E[1] - 1.4), (E[0] + .8, E[1] - .8)], .5, -.55).fold([(E[0] - 2, E[1] + .7), (E[0] + 1.8, E[1] + .2)], .45, -.4); b.lay(f)
    d = np.array(l["dir"]); d = d / max(np.hypot(*d), .1); q = np.array(Q)
    b.lay(Form("main", bias=dim + .05, shade=.1).tube([tuple(q - d * 2.2), tuple(q + d * .1)], [2.75 * r, 2.95 * r], .8))
def _coat(b, g, P, under=False):
    a, w, ph = g.air, g.sway * .7, g.ph; z = abs(ph); l, r = max(0, -ph), max(0, ph); H = 51.4
    if under:
        if g.face != "ne" and g.face != "n": x0, x1 = dict(s=(-7.6, 7.6), se=(-7, 6), e=(-5, 4.4))[g.face]; b.lay(Form("main", shade=0, bias=-.34).shape(P((x0 * .7, 38, 1), (x1 * .7, 38, 1), (x1, H - 1.6, 1), (x0, H - 1, 1)), 3, .4))
        return
    F = lambda k=0.: Form("main", bias=k)
    if g.face == "s":
        q = F().shape(P((-6, 25.4), (6, 25.4), (7.2, 29), (6.4, 36), (7.6, 42), (9.6 + w + .3 * a, H - 1.4 + r, 1), (5.4 + w, H + .2 + r), (1.9 + w, H + .5 + r, 1), (1.2, 47), (.4 + w, H + .7 + l, 1), (-4.8 + w, H + .4 + l), (-9.6 + w - .3 * a, H - 1.4 + l, 1), (-7.6, 42), (-6.4, 36), (-7.2, 29)), 5, .85).slope(-.035, -.03, (0, 40))
        q.fold(P((-5.2, 37.4), (-6.2, 44), (-7.4 + w, H)), .8, .9, 0).fold(P((-3.2, 38), (-3.9, 45), (-4.6 + w, H + .6)), .7, -1.0, 0).fold(P((4.4, 38), (5, 45), (5.6 + w, H)), .8, -1.0, 0).fold(P((5.8, 38), (7, 45), (8 + w, H - 1)), .5, .6)
        b.lay(q); b.lay(Form("main", line=.36, shade=.12, bias=.02).tube(P((1.7, 26), (1.7, 36), (1.6 + .2 * w, 44), (1.6 + w * .8, H + .1 + r * .5)), [.9, .9, .95, 1.0], .6))
        for y in (32.6, 40.6, 43.8): X, Y = P((1.6, y))[0]; _clasp(b, X, Y)
    elif g.face == "se":
        q = F().shape(P((-4.6, 25.4), (4.4, 25.4), (6, 29), (5.4, 36), (6.4, 42), (7.8 + r * 1.2, H - 2, 1), (5 + r, H - .6), (3.4 + l, H, 1), (3, 47), (1.9 + l * 1.2, H + .7, 1), (-3 + w * .3, H + .8), (-8.6 - a - z * .8, H - .8, 1), (-7 - z * .4, 43), (-5.2, 36), (-6.2, 29)), 5, .9).slope(-.035, -.03, (0, 40))
        q.fold(P((-3.6, 38), (-5, 45), (-6.6 - a - z * .5, H)), .8, .9, 0).fold(P((-1.8, 38), (-2.8, 45), (-3.8 - a * .3, H + .6)), .7, -1.0, 0).fold(P((.6, 39), (.2, 45), (-.6 + l * .6, H)), .7, .5).fold(P((5, 38), (5.8, 45), (6.4 + r, H)), .6, -.8, 0); b.lay(q)
        b.lay(Form("main", line=.36, shade=.12, bias=.02).tube(P((3.6, 26), (4, 36), (3.6, 44), (3 + l * .9, H - .1)), [.8, .85, .85, .9], .6))
        for y in (32.6, 40.6, 43.8): X, Y = P((3.7, y))[0]; _clasp(b, X, Y)
    elif g.face == "e":
        q = F().shape(P((-3.4, 25.4), (2.6, 25.4), (4.5, 30), (3.8, 36), (4.6, 42), (5.4 + z * 1.6, H - .6, 1), (0, H + .8), (-7.4 - a * 1.2 - z * 1.4, H - .8, 1), (-6 - z * .7, 43), (-4.2, 36), (-4.6, 29)), 4.4, .95).slope(-.035, -.03, (0, 40))
        q.fold(P((-2.6, 38), (-3.9, 45), (-5.2 - a - z, H)), .8, .8, 0).fold(P((-.8, 38), (-1.4, 45), (-2 - z * .4, H + .8)), .7, -1.0, 0).fold(P((1.4, 38), (1.8, 45), (2 + z, H)), .8, .7, 0); b.lay(q)
        b.lay(Form("main", line=.3, shade=.1).tube(P((3.4, 28), (3, 36), (3.6, 44), (4.2 + z * 1.4, H - .6)), [.6, .6, .65, .7], .6))
    else:
        s = 1 if g.face == "n" else .86; e = 0 if g.face == "n" else a + z
        q = F().shape(P((-6 * s, 25.4), (6 * s, 25.4), (7.2 * s, 29), (6.2 * s, 36), (7.6 * s, 42), (9.6 * s + w, H - 1.2, 1), (4.6 * s + w, H + .4), (.7 + w, H + .6, 1), (0, 46), (-.6 + w, H + .6, 1), (-4.6 * s + w, H + .4), (-9.6 * s + w - e * .7, H - 1.2, 1), (-7.6 * s - e * .3, 42), (-6.2 * s, 36), (-7.2 * s, 29)), 5, .85).slope(-.035, -.03, (0, 40))
        for x, d in ((-5.2, .8), (-3, -1), (3, -.9), (5.2, .5)): q.fold(P((x * s, 38), (x * 1.2 * s, 45), (x * 1.45 * s + w - e * .3, H + .3)), .75, d, 0)
        q.fold(P((0, 38), (0, 46)), .4, -.8, 0); b.lay(q)
def _clasp(b, X, Y): b.lay(Form("leather", line=.25, shade=.12).tube([(X - 1.7, Y), (X + 1.5, Y)], [.55, .55])); b.dab(X, Y - .5, "ab\nbc", dict(a=("metal", 8), b=("metal", 6), c=("metal", 3)))
def _belt(b, g, P):
    x0, x1 = dict(s=(-6.6, 6.6), se=(-5.5, 5.7), e=(-4.4, 4.1), ne=(-5.6, 5.6), n=(-6.4, 6.4))[g.face]; c = (x0 + x1) / 2; sag = .7 if g.face in ("s", "se") else .2
    _rope(b, P((x0, 37), (c, 37.3 + sag), (x1, 36.8)), .72); _rope(b, P((x0, 35.4), (c, 35.8 + sag), (x1, 35.3)), .72)
    if g.face in ("s", "se", "e"):
        x = dict(s=-2.2, se=1.2, e=2.6)[g.face]; _rope(b, P((x, 36.6), (x - .9, 40), (x - .6, 44.4)), .55); _rope(b, P((x + .4, 36.6), (x + 1, 39.4), (x + .8, 42)), .55); X, Y = P((x + .1, 36.6))[0]
        b.lay(Form("trim", bias=.1).tube([(X - .9, Y - .6), (X + .9, Y + .5)], [1.15, 1.15])); b.lay(Form("trim", bias=.08, shade=.05).tube([(X + .9, Y - .7), (X - .6, Y + .6)], [.6, .6]))
        for q in ((x - .6, 44.6), (x + .8, 42.2)): X, Y = P(q)[0]; b.lay(Form("trim", bias=.12, shade=.05).tube([(X, Y), (X - .1, Y + 1.3)], [.55, .95]))
def _hank(b, g, P):
    """A coil of line hung on the right hip."""
    q = dict(s=(-7, 41.4, 1), se=(-3.8, 41.6, 1.05), e=(-.6, 41.6, 1.1), ne=(3.6, 41.4, 1), n=(7, 41.4, .9))[g.face]; x, y = P(q[:2])[0]; s = q[2]
    for r, k in ((1, 0), (.62, -.02)): t = np.linspace(-np.pi / 2, 1.5 * np.pi, 13); _rope(b, [(x + 2.5 * s * r * np.cos(a), y + 3.4 * r * np.sin(a)) for a in t], .62, bias=k)
    b.lay(Form("leather", shade=.1).tube([(x - .2, y - 5), (x, y - 2.4)], [.6, .8]))
def _cape(b, g, P):
    """The second layer over the shoulders, stiff and short."""
    f = Form("main", shade=.24, bias=.03)
    if g.face == "s": f.shape(P((-3, 24.4), (3, 24.4), (7.6, 25.8), (10, 29.4), (10.2, 32.2, 1), (6.4, 33.2), (1.9, 32.2, 1), (1.2, 27.4, 1), (.4, 32.2, 1), (-5.4, 33.6), (-10.2, 32.4, 1), (-10, 29.4), (-7.6, 25.8)), 4.6, .8).fold(P((-4.2, 26), (-6.4, 33)), .6, -.55).fold(P((4.2, 26), (6.8, 33)), .6, -.6).fold(P((-6.2, 26.4), (-8.6, 32)), .6, .4)
    elif g.face == "se": f.shape(P((-3, 24.4), (3.4, 24.6), (6.2, 26.4), (7.4, 29.6), (7.2, 31.8, 1), (4.2, 31.6, 1), (3.7, 27.4, 1), (2.8, 32.4, 1), (-3.4, 33.8), (-9, 32.4, 1), (-8.8, 29), (-6.6, 25.8)), 4.4, .85).fold(P((-2.6, 26), (-3.6, 33.6)), .6, -.55).fold(P((-5, 26.4), (-7, 32.6)), .6, .45).fold(P((1.6, 27), (1, 32.6)), .5, .35)
    elif g.face == "e": f.shape(P((-3, 24.4), (2, 24.6), (4.4, 27), (5, 30.4), (4.6, 32, 1), (0, 33.6), (-5.6, 32.6, 1), (-5.4, 28.6), (-4.2, 25.6)), 4, .95).fold(P((-1.4, 26), (-2.6, 33)), .6, -.55).fold(P((1.4, 27), (1.6, 32.8)), .6, .4)
    else: k = 1 if g.face == "n" else .86; f.shape(P(*[(x * k, *r) for x, *r in ((-3, 24.4), (3, 24.4), (7.6, 25.8), (10, 29.4), (10.2, 32.4, 1), (5.4, 34), (0, 34.6), (-5.4, 34), (-10.2, 32.4, 1), (-10, 29.4), (-7.6, 25.8))]), 4.8, .8).fold(P((-3, 26), (-4, 34)), .7, -.6).fold(P((3, 26), (4, 34)), .7, -.6).fold(P((0, 26), (0, 34)), .7, .35)
    b.lay(f); k = nd.shift(f.on & ~np.roll(f.on, -1, 0), (-3, 0), order=0) & f.on; b.L[k & (b.part == b.n)] -= .2
def _collar(b, g, P, back):
    F = lambda k=0.: Form("main", bias=k, line=.36)
    if back:
        if g.face in ("s", "se"): b.lay(F(-.26).shape(P((-4.6, 18.6), (0, 17.8), (4.6, 18.6), (4.8, 26, 1), (-4.8, 26, 1)), 2))
        if g.face == "e": b.lay(F(-.26).shape(P((-4, 18.4), (1.4, 19.4), (2.4, 26, 1), (-4, 26, 1)), 2))
        return
    if g.face == "s": b.lay(F(.05).shape(P((-5.8, 18.6, 1), (-4.2, 20.4), (-2.6, 23.4), (-.6, 26.4, 1), (-2.4, 28, 1), (-5.8, 26.8), (-6.4, 22.4)), 1.6)); b.lay(F(-.06).shape(P((5.8, 18.6, 1), (4.2, 20.4), (2.8, 23.4), (1.4, 26.2, 1), (2.8, 28, 1), (5.8, 26.8), (6.4, 22.4)), 1.6)); X, Y = P((.6, 26.8))[0]; _clasp(b, X, Y)
    if g.face == "se": b.lay(F(-.08).shape(P((5, 20.6, 1), (4, 23.4), (3.4, 26.4, 1), (4.4, 27.6), (5.6, 26.4)), 1)); b.lay(F(.04).shape(P((-4.6, 18, 1), (-2.4, 19.6), (.6, 22.8), (3.2, 26, 1), (2, 28, 1), (-3, 27.6), (-5.6, 25.8), (-5.8, 21.6)), 2)); X, Y = P((2.9, 27))[0]; _clasp(b, X, Y)
    if g.face == "e": b.lay(F(.04).shape(P((-4.8, 17.8, 1), (-1.8, 19.2), (1.6, 22.4), (3.2, 25.6, 1), (2.6, 27.6, 1), (-1.6, 27.4), (-4.8, 26.6), (-5.4, 21.6)), 2.2))
    if g.face == "ne": b.lay(F().shape(P((-4.8, 18.6), (0, 18.2), (3.2, 19.8, 1), (3.8, 25.4), (0, 27), (-4.6, 26.4), (-5.4, 22)), 2.4))
    if g.face == "n": b.lay(F().shape(P((-5.4, 18.8, 1), (0, 18), (5.4, 18.8, 1), (5.8, 23), (5, 26.4), (0, 27.2), (-5, 26.4), (-5.8, 23)), 2.6))
def leg(b, g, side):
    l = g.leg[side]; r, dim = l["r"], l["dim"]; trousers(b, g, side); boot(b, g, side, "o6-boot", .16, None); K, A = np.array(l["knee"]), np.array(l["ankle"]); v = (A - K) / max(np.hypot(*(A - K)), .01); c = K + v * 2.6
    b.lay(Form("leather", bias=dim + .02, shade=.22).tube([tuple(c), tuple(c + v * 2.0)], [2.45 * r, 2.95 * r], .8))                      # the top turned down
def under(b, g):
    if g.face in ("s", "se", "e"): _coat(b, g, g.hips, True)
def skirt(b, g): _coat(b, g, g.hips)
def behind_neck(b, g): _collar(b, g, g.chest, True)
def belt(b, g): _belt(b, g, g.hips); _hank(b, g, g.hips)
def shoulder(b, g): _cape(b, g, g.chest)
def top(b, g): _collar(b, g, g.chest, False)
