"""6 Riverman: a stiff oilskin coat that runs the rain off, a caped shoulder, a collar up to the ears, a doubled rope for a belt, a hank of line on the hip, sea boots."""
from keeper import *
mat("o6-oil", "main", -.05, (.27, .90), .992); mat("o6-boot", "leather", -.10)
mat("linen", "trim", .06); mat("wool", "main", -.10, (.26, .98))
WAIST = dict(s=(-5.7, 5.7), se=(-4.8, 5.2), e=(-3.7, 3.8), ne=(-5, 5.4), n=(-5.6, 5.6)); BACK = dict(s=0, se=.7, e=1, ne=.7, n=0)
STUD = dict(a=("metal", 7), b=("metal", 5), c=("metal", 2))
def stud(b, x, y): b.dab(x, y, "ab\nbc", STUD)
def bodice(stuff, g, full=5.6):
    """The chest from neck to belt, close to the body, with her build under the cloth."""
    P = g.chest; f = Form(stuff); k = g.m["bust"]
    f.shape(P(*dict(s=[(-2.8, 24.6), (2.8, 24.6), (5.7, 25.8), (7.2, 28), (6.6, 31.5), (5.4, 37, 1), (-5.4, 37, 1), (-6.6, 31.5), (-7.2, 28), (-5.7, 25.8)], se=[(-3.4, 24.6), (3, 24.8), (5.5, 26.6), (6.4, 29), (6, 32), (5, 37, 1), (-4.6, 37, 1), (-5.8, 32), (-6.5, 28.4), (-5.4, 25.8)], e=[(-2.4, 24.6), (1.8, 24.8), (3.8, 27), (4.6, 30.2), (4.1, 33.5), (3.7, 37, 1), (-3.5, 37, 1), (-4.5, 33), (-4.9, 28.6), (-4, 25.8)],
        ne=[(-3, 24.6), (3, 24.6), (4.6, 25.8), (6.3, 28.2), (5.7, 32), (5.2, 37, 1), (-4.8, 37, 1), (-5.6, 32), (-6.4, 28.2), (-4.6, 25.8)], n=[(-3, 24.6), (3, 24.6), (5.5, 25.8), (7.2, 28.2), (6.4, 32), (5.4, 37, 1), (-5.4, 37, 1), (-6.4, 32), (-7.2, 28.2), (-5.5, 25.8)])[g.face]), full, .85).slope(-.05, -.035, (0, 30))
    if k and g.face in ("s", "se"):
        for x in ((-3.4, 3.4) if g.face == "s" else (-1.4, 4)): f.fold(P((x - 2, 31.3), (x, 32.2), (x + 2, 31.3)), .75, -.55 * k).fold(P((x - 1.5, 29.8), (x, 30.2), (x + 1.5, 29.6)), 1.1, .65 * k)
    return f
def bell(stuff, g, hem, flare, folds, split=None, top=36.8, grow=.35, bias=0., full=4.4):
    """A skirt from the belt to `hem`: it widens by `flare`, trails behind and opens with the stride. folds: (place 0..1, width, height), hanging from the belt. Gives the form and a way along its hem."""
    P, a, w, z = g.hips, g.air, g.sway * .8, abs(g.ph); x0, x1 = WAIST[g.face]; q = BACK[g.face]; r, l = max(0, g.ph), max(0, -g.ph); u = lambda t: a_ + (b_ - a_) * t
    a_ = x0 - flare - q * (a * 1.1 + z * 1.3) + w * (1 - q * .6); b_ = x1 + flare * (1 - q * .35) + z * q * 1.5 + w * (1 - q * .6); y = lambda t: hem + .7 - 5.2 * (t - .5) ** 2 + (r if t > .5 else l) * (.7 if q == 0 else 0); m = top + (hem - top) * .42
    pts = [(x0, top, 1), (x1, top, 1), (x1 + (b_ - x1) * grow, m), (b_, y(1), 1), (u(.76), y(.76))]
    if split is not None: s = split; c = x0 + (x1 - x0) * s; pts += [(u(s) + .5, y(s + .05), 1), ((c + u(s)) / 2 + .1, hem - (hem - top) * .42, 1), (u(s) - .6, y(s - .05), 1)]
    else: pts += [(u(.5), y(.5))]
    f = Form(stuff, bias=bias).shape(P(*pts, (u(.24), y(.24)), (a_, y(0), 1), (x0 + (a_ - x0) * grow, m)), full, .92).slope(-.03, -.03, (0, (top + hem) / 2))
    for t, wide, high in folds: x = x0 + (x1 - x0) * t; f.fold(P((x, top + .6), (x + (u(t) - x) * grow, m), (u(t), y(t) + .6)), wide, high, 0)
    return f, lambda t, up=0.: P((u(t), y(t) - up))[0]
def inside(b, g, stuff, hem, flare):
    """The dark back of a skirt, seen between the legs."""
    x0, x1 = WAIST[g.face]; q = BACK[g.face]; b.lay(Form(stuff, shade=0, bias=-.34).shape(g.hips((x0 * .8, 38, 1), (x1 * .8, 38, 1), (x1 + flare * .7, hem - .8, 1), (x0 - flare * .7 - q * g.air, hem - .8, 1)), 3, .4))
def rope(b, pts, r=.75, line=.36):
    """Laid rope: a lit round line, its strands slanting across it, pixel by pixel."""
    f = Form("linen", bias=.06, line=line, shade=.16).tube(pts, [r] * len(pts)); b.lay(f); k = f.on & (b.part == b.n); up = k & ~np.roll(k, 1, 0); q = (XX - YY) % 4
    b.fix[k] = np.where(q[k] < 1, 2, np.where(q[k] < 2, 5, 6)); b.fix[up & (q >= 2)] = 8
def arm(b, g, side):
    l = g.limb[side]; r, dim = l["r"], l["dim"]
    S0, E, Q = l["shoulder"], l["elbow"], l["wrist"]; f = Form("o6-oil", bias=dim).tube([S0, ((S0[0] + E[0]) / 2, (S0[1] + E[1]) / 2), E, Q], [2.7 * r, 2.8 * r, 2.7 * r, 2.6 * r])
    f.fold([(E[0] - 2.4, E[1] - 1.4), (E[0] + .8, E[1] - .8)], .5, -.55).fold([(E[0] - 2, E[1] + .7), (E[0] + 1.8, E[1] + .2)], .45, -.4); b.lay(f)
    d = np.array(l["dir"]); d = d / max(np.hypot(*d), .1); q = np.array(Q)
    b.lay(Form("o6-oil", bias=dim + .05, shade=.1).tube([tuple(q - d * 2.2), tuple(q + d * .1)], [2.75 * r, 2.95 * r], .8))
def _coat(b, g, P, under=False):
    a, w, ph = g.air, g.sway * .7, g.ph; z = abs(ph); l, r = max(0, -ph), max(0, ph); H = 51.4
    if under:
        if g.face != "ne" and g.face != "n": x0, x1 = dict(s=(-7.6, 7.6), se=(-7, 6), e=(-5, 4.4))[g.face]; b.lay(Form("o6-oil", shade=0, bias=-.34).shape(P((x0 * .7, 38, 1), (x1 * .7, 38, 1), (x1, H - 1.6, 1), (x0, H - 1, 1)), 3, .4))
        return
    F = lambda k=0.: Form("o6-oil", bias=k)
    if g.face == "s":
        q = F().shape(P((-6, 25.4), (6, 25.4), (7.2, 29), (6.4, 36), (7.6, 42), (9.6 + w + .3 * a, H - 1.4 + r, 1), (5.4 + w, H + .2 + r), (1.9 + w, H + .5 + r, 1), (1.2, 47), (.4 + w, H + .7 + l, 1), (-4.8 + w, H + .4 + l), (-9.6 + w - .3 * a, H - 1.4 + l, 1), (-7.6, 42), (-6.4, 36), (-7.2, 29)), 5, .85).slope(-.035, -.03, (0, 40))
        q.fold(P((-5.2, 37.4), (-6.2, 44), (-7.4 + w, H)), .8, .9, 0).fold(P((-3.2, 38), (-3.9, 45), (-4.6 + w, H + .6)), .7, -1.0, 0).fold(P((4.4, 38), (5, 45), (5.6 + w, H)), .8, -1.0, 0).fold(P((5.8, 38), (7, 45), (8 + w, H - 1)), .5, .6)
        b.lay(q); b.lay(Form("o6-oil", line=.36, shade=.12, bias=.02).tube(P((1.7, 26), (1.7, 36), (1.6 + .2 * w, 44), (1.6 + w * .8, H + .1 + r * .5)), [.9, .9, .95, 1.0], .6))
        for y in (45.4,): X, Y = P((1.6, y))[0]; _clasp(b, X, Y)
    elif g.face == "se":
        q = F().shape(P((-4.6, 25.4), (4.4, 25.4), (6, 29), (5.4, 36), (6.4, 42), (7.8 + r * 1.2, H - 2, 1), (5 + r, H - .6), (3.4 + l, H, 1), (3, 47), (1.9 + l * 1.2, H + .7, 1), (-3 + w * .3, H + .8), (-8.6 - a - z * .8, H - .8, 1), (-7 - z * .4, 43), (-5.2, 36), (-6.2, 29)), 5, .9).slope(-.035, -.03, (0, 40))
        q.fold(P((-3.6, 38), (-5, 45), (-6.6 - a - z * .5, H)), .8, .9, 0).fold(P((-1.8, 38), (-2.8, 45), (-3.8 - a * .3, H + .6)), .7, -1.0, 0).fold(P((.6, 39), (.2, 45), (-.6 + l * .6, H)), .7, .5).fold(P((5, 38), (5.8, 45), (6.4 + r, H)), .6, -.8, 0); b.lay(q)
        b.lay(Form("o6-oil", line=.36, shade=.12, bias=.02).tube(P((3.6, 26), (4, 36), (3.6, 44), (3 + l * .9, H - .1)), [.8, .85, .85, .9], .6))
        for y in (45.4,): X, Y = P((3.7, y))[0]; _clasp(b, X, Y)
    elif g.face == "e":
        q = F().shape(P((-3.4, 25.4), (2.6, 25.4), (4.5, 30), (3.8, 36), (4.6, 42), (5.4 + z * 1.6, H - .6, 1), (0, H + .8), (-7.4 - a * 1.2 - z * 1.4, H - .8, 1), (-6 - z * .7, 43), (-4.2, 36), (-4.6, 29)), 4.4, .95).slope(-.035, -.03, (0, 40))
        q.fold(P((-2.6, 38), (-3.9, 45), (-5.2 - a - z, H)), .8, .8, 0).fold(P((-.8, 38), (-1.4, 45), (-2 - z * .4, H + .8)), .7, -1.0, 0).fold(P((1.4, 38), (1.8, 45), (2 + z, H)), .8, .7, 0); b.lay(q)
        b.lay(Form("o6-oil", line=.3, shade=.1).tube(P((3.4, 28), (3, 36), (3.6, 44), (4.2 + z * 1.4, H - .6)), [.6, .6, .65, .7], .6))
    else:
        s = 1 if g.face == "n" else .86; e = 0 if g.face == "n" else a + z
        q = F().shape(P((-6 * s, 25.4), (6 * s, 25.4), (7.2 * s, 29), (6.2 * s, 36), (7.6 * s, 42), (9.6 * s + w, H - 1.2, 1), (4.6 * s + w, H + .4), (.7 + w, H + .6, 1), (0, 46), (-.6 + w, H + .6, 1), (-4.6 * s + w, H + .4), (-9.6 * s + w - e * .7, H - 1.2, 1), (-7.6 * s - e * .3, 42), (-6.2 * s, 36), (-7.2 * s, 29)), 5, .85).slope(-.035, -.03, (0, 40))
        for x, d in ((-5.2, .8), (-3, -1), (3, -.9), (5.2, .5)): q.fold(P((x * s, 38), (x * 1.2 * s, 45), (x * 1.45 * s + w - e * .3, H + .3)), .75, d, 0)
        q.fold(P((0, 38), (0, 46)), .4, -.8, 0); b.lay(q)
def _clasp(b, X, Y): b.lay(Form("leather", line=.25, shade=.12).tube([(X - 1.9, Y), (X + 1.6, Y)], [.55, .55])); b.dab(X + .2, Y - .6, ".ab\nabc\n.c.", STUD)
def _belt(b, g, P):
    x0, x1 = WAIST[g.face]; x0 -= .7; x1 += .7; c = (x0 + x1) / 2; sag = .8 if g.face in ("s", "se") else .3
    for y in (37.4, 35.8): rope(b, P((x0, y), (c, y + sag), (x1, y - .2)))
    if g.face in ("s", "se", "e"):
        x = dict(s=-1.9, se=1.4, e=2.6)[g.face]; X, Y = P((x, 37.3))[0]; w = g.sway
        for dx, l in ((-1, 8.2), (.9, 5.6)):
            rope(b, [(X, Y), (X + dx * .9, Y + l * .5), (X + dx * .9 + w * .3, Y + l)], .5); b.lay(Form("linen", bias=.1, line=.3, shade=.1).shape([(X + dx * .9 + w * .3 - .5, Y + l - .2), (X + dx * .9 + w * .3 + .5, Y + l - .2), (X + dx * .9 + w * .3 + .95, Y + l + 1.7, 1), (X + dx * .9 + w * .3 - .95, Y + l + 1.7, 1)], .8))
        b.lay(Form("linen", bias=.12, line=.42).shape([(X - 1.5, Y - 1.5), (X + 1.2, Y - 1.7), (X + 1.6, Y + .7), (X - 1.1, Y + 1.1)], 1.3)); b.dab(X, Y - .9, "..-\n.=.\n-..", {})
def _hank(b, g, P):
    """A coil of line on the right hip, below the hand."""
    q = dict(s=(-7.3, 46.2, 1), se=(-5, 45.8, 1.05), e=(-1, 45.8, 1.1), ne=(4.4, 45.6, 1), n=(7.2, 45.8, .95))[g.face]; x, y = P(q[:2])[0]; s = q[2]; X, Y = P((q[0] * .8, 38))[0]
    b.lay(Form("leather", shade=.1).tube([(X, Y), (x, y - 3)], [.5, .5])); t = np.linspace(-np.pi / 2, 1.5 * np.pi, 15)
    for r in (1, .56): rope(b, [(x + 2.6 * s * r * np.cos(a), y + 3.7 * r * np.sin(a)) for a in t], .72 if r == 1 else .6, .5)
    b.lay(Form("leather", line=.4, shade=.1).tube([(x - .1, y - 4.5), (x, y - 1.6)], [.75, .75]))
def _cape(b, g, P):
    """The second layer over the shoulders: one stiff bell of oilskin with a stitched edge."""
    f = Form("o6-oil", shade=.28, bias=.04); face = g.face
    if face == "s": f.shape(P((-3, 24.4), (3, 24.4), (7.4, 25.8), (9.8, 29), (10.6, 32.4, 1), (5.4, 33.8), (0, 34.2), (-5.4, 33.8), (-10.6, 32.4, 1), (-9.8, 29), (-7.4, 25.8)), 5, .8).fold(P((-3.4, 26), (-4.6, 34)), .7, -.55, 2 if 0 else 0).fold(P((4, 26), (5.6, 34)), .7, -.6, 0).fold(P((-6, 26.4), (-7.6, 33)), .8, .5, 0)
    elif face == "se": f.shape(P((-3, 24.4), (3.4, 24.6), (6.2, 26.4), (7.6, 29.6), (7.8, 32, 1), (3.6, 33.8), (-3, 34.6), (-9.4, 32.8, 1), (-8.8, 29), (-6.6, 25.8)), 4.6, .85).fold(P((-1.8, 26), (-2.4, 34.4)), .7, -.6, 0).fold(P((-5, 26.4), (-6.4, 33.6)), .8, .5, 0).fold(P((5, 27), (5.8, 33)), .5, -.45, 0)
    elif face == "e": f.shape(P((-3, 24.4), (2, 24.6), (4.4, 27), (5.4, 30.4), (5.4, 32.2, 1), (0, 34.2), (-6.2, 33, 1), (-5.6, 28.6), (-4.2, 25.6)), 4.2, .95).fold(P((-1.4, 26), (-2.4, 33.8)), .7, -.6, 0).fold(P((1.8, 27), (2.2, 33.4)), .7, .4, 0)
    else: k = 1 if face == "n" else .86; f.shape(P(*[(x * k, *r) for x, *r in ((-3, 24.4), (3, 24.4), (7.4, 25.8), (9.8, 29.4), (10.6, 32.6, 1), (5.4, 34.4), (0, 35), (-5.4, 34.4), (-10.6, 32.6, 1), (-9.8, 29.4), (-7.4, 25.8))]), 5, .8).fold(P((-3.4, 26), (-4.4, 34.4)), .7, -.6, 0).fold(P((3.4, 26), (4.4, 34.4)), .7, -.6, 0).fold(P((-6 * k, 26.6), (-7.6 * k, 33.6)), .8, .45, 0)
    b.lay(f); on = f.on; e = on & ~nd.shift(on, (-1, 0), order=0); b.L[nd.shift(e, (-3, 0), order=0) & on] -= .22; b.L[nd.shift(e, (-1, 0), order=0) & on] += .12; b.L[e] += .12
    if face in ("s", "se"): x = dict(s=.7, se=3.8)[face]; q = Form("o6-oil").tube(P((x, 26), (x + .3, 34)), [.32, .32]); b.L[q.on & on] -= .3; X, Y = P((x, 30.6))[0]; _clasp(b, X, Y)
def _collar(b, g, P, back):
    F = lambda k=0.: Form("o6-oil", bias=k, line=.36)
    if back:
        if g.face in ("s", "se"): b.lay(F(-.26).shape(P((-4.6, 18.6), (0, 17.8), (4.6, 18.6), (4.8, 26, 1), (-4.8, 26, 1)), 2))
        if g.face == "e": b.lay(F(-.26).shape(P((-4, 18.4), (1.4, 19.4), (2.4, 26, 1), (-4, 26, 1)), 2))
        return
    if g.face == "s": b.lay(F(.05).shape(P((-5.5, 19.6, 1), (-4.1, 21), (-2.6, 23.4), (-.6, 26.4, 1), (-2.4, 28, 1), (-5.8, 26.8), (-6.4, 22.4)), 1.6)); b.lay(F(-.06).shape(P((5.5, 19.6, 1), (4.1, 21), (2.8, 23.4), (1.4, 26.2, 1), (2.8, 28, 1), (5.8, 26.8), (6.4, 22.4)), 1.6)); X, Y = P((.6, 26.8))[0]; _clasp(b, X, Y)
    if g.face == "se": b.lay(F(-.08).shape(P((5, 20.6, 1), (4, 23.4), (3.4, 26.4, 1), (4.4, 27.6), (5.6, 26.4)), 1)); b.lay(F(.04).shape(P((-4.6, 18, 1), (-2.4, 19.6), (.6, 22.8), (3.2, 26, 1), (2, 28, 1), (-3, 27.6), (-5.6, 25.8), (-5.8, 21.6)), 2)); X, Y = P((2.9, 27))[0]; _clasp(b, X, Y)
    if g.face == "e": b.lay(F(.04).shape(P((-4.8, 17.8, 1), (-1.8, 19.2), (1.6, 22.4), (3.2, 25.6, 1), (2.6, 27.6, 1), (-1.6, 27.4), (-4.8, 26.6), (-5.4, 21.6)), 2.2))
    if g.face == "ne": b.lay(F().shape(P((-4.8, 18.6), (0, 18.2), (3.2, 19.8, 1), (3.8, 25.4), (0, 27), (-4.6, 26.4), (-5.4, 22)), 2.4))
    if g.face == "n": b.lay(F().shape(P((-5.4, 18.8, 1), (0, 18), (5.4, 18.8, 1), (5.8, 23), (5, 26.4), (0, 27.2), (-5, 26.4), (-5.8, 23)), 2.6))
def leg(b, g, side):
    l = g.leg[side]; r, dim = l["r"], l["dim"]; trousers(b, g, side); boot(b, g, side, "o6-boot", .16, None); K, A = np.array(l["knee"]), np.array(l["ankle"]); v = (A - K) / max(np.hypot(*(A - K)), .01); c = K + v * 3.4
    b.lay(Form("leather", bias=dim + .02, shade=.22).tube([tuple(c), tuple(c + v * 2.0)], [2.45 * r, 2.95 * r], .8))                      # the top turned down
def under(b, g):
    if g.face in ("s", "se", "e"): _coat(b, g, g.hips, True)
def skirt(b, g): _coat(b, g, g.hips)
def behind_neck(b, g): _collar(b, g, g.chest, True)
def belt(b, g): _belt(b, g, g.hips); _hank(b, g, g.hips)
def shoulder(b, g): _cape(b, g, g.chest)
def top(b, g): _collar(b, g, g.chest, False)
