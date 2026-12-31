"""7 Drover: a shaggy fleece mantle broad as a yoke, thick wool to the knee, a wide plated belt, a herding horn on its strap, legs bound in cloth and thong."""
from keeper import *
def _tuft(b, x, y, l, r, dx=0., k=0., mat="trim"):
    """One lock of fleece: broad at the root, drawn to a point."""
    b.lay(Form(mat, bias=k, line=.2, shade=.1).shape([(x - r, y - l * .5), (x, y - l * .75), (x + r, y - l * .5), (x + r * .85 + dx * .4, y + l * .1), (x + dx, y + l * .55, 1), (x - r * .75 + dx * .4, y + l * .15)], 1.5, .75))
def arm(b, g, side):
    l = g.limb[side]; r, dim = l["r"], l["dim"]
    S0, E, Q = l["shoulder"], l["elbow"], l["wrist"]; f = Form("main", bias=dim).tube([S0, ((S0[0] + E[0]) / 2, (S0[1] + E[1]) / 2), E, Q], [2.8 * r, 2.9 * r, 2.7 * r, 2.1 * r])
    f.fold([(E[0] - 2.6, E[1] - 1.2), (E[0] + 1, E[1] - .4)], .55, -.6).fold([(E[0] - 2.2, E[1] + 1), (E[0] + 1.8, E[1] + 1)], .5, -.5); b.lay(f); _cuff(b, g, side)
def _tunic(b, g, P, under=False):
    a, w, ph = g.air, g.sway * .6, g.ph; z = abs(ph); l, r = max(0, -ph), max(0, ph); H = 48.6
    if under:
        if g.face in ("s", "se", "e"): x0, x1 = dict(s=(-6.4, 6.4), se=(-5.6, 5.4), e=(-4.2, 4))[g.face]; b.lay(Form("main", shade=0, bias=-.34).shape(P((x0 * .9, 37, 1), (x1 * .9, 37, 1), (x1, H - .6, 1), (x0, H - .6, 1)), 3, .4))
        return
    F = lambda k=0.: Form("main", bias=k)
    if g.face == "s":
        q = F().shape(P((-6, 25.4), (6, 25.4), (7.4, 29), (6.9, 36), (7.6, 42), (8.2 + w, H - .8 + r, 1), (4.4 + w, H + .5 + r), (.6 + w, H + .3 + r, 1), (.2, 45), (-.4 + w, H + .3 + l, 1), (-4.4 + w, H + .5 + l), (-8.2 + w, H - .8 + l, 1), (-7.6, 42), (-6.9, 36), (-7.4, 29)), 4.6, .9).slope(-.035, -.03, (0, 40))
        q.fold(P((-4.4, 38), (-4.8, 43), (-5.2 + w, H)), .9, -.8, 2).fold(P((-2, 38), (-2.2, 43), (-2.4 + w, H)), .8, .6).fold(P((3.4, 38), (3.9, 43), (4.4 + w, H)), .9, -.9, 2).fold(P((5.8, 39), (6.3, 44), (6.8 + w, H)), .7, .5); b.lay(q); hem = [((-8 + w, H - 1.6 + l), (-4.4 + w, H - .4 + l), (-.4 + w, H - .6 + l)), ((.7 + w, H - .6 + r), (4.4 + w, H - .4 + r), (8 + w, H - 1.6 + r))]
    for h in hem: b.lay(Form("trim", line=.22, shade=0, bias=-.04).tube(P(*h), [.62, .62, .62], .7).inside(q))
def _belt(b, g, P):
    x0, x1 = dict(s=(-7, 7), se=(-6, 6), e=(-4.8, 4.4), ne=(-6, 6), n=(-6.8, 6.8))[g.face]; c = (x0 + x1) / 2
    b.lay(Form("leather", bias=-.04, shade=.22).shape(P((x0, 34, 1), (c, 34.7), (x1, 34, 1), (x1, 37.8, 1), (c, 38.6), (x0, 37.8, 1)), 1.4, .8).slope(-.05, 0))
    for y in (34.8, 37.6): q = Form("leather").tube(P((x0, y - .3), (c, y + .4), (x1, y - .3)), [.22] * 3); b.L[q.on & (b.part == b.n)] -= .16
    if g.face == "s": X, Y = P((0, 36.6))[0]; b.lay(Form("metal", shade=.2).shape([(X - 2.4, Y - 1.5), (X, Y - 2.2), (X + 2.4, Y - 1.5), (X + 2.7, Y), (X + 2.4, Y + 1.5), (X, Y + 2.2), (X - 2.4, Y + 1.5), (X - 2.7, Y)], 1.6, .8)); b.lay(Form("metal", bias=-.05, line=.3, shade=.12).shape([(X - 1, Y), (X, Y - 1), (X + 1, Y), (X, Y + 1)], .8))
def _horn(b, g, P):
    """A herder's horn on the right hip: pale tip, rim and mouth of metal."""
    x, y = P(dict(s=(-6, 40.4))[g.face])[0]
    b.lay(Form("leather", line=.2, shade=.1).tube([(x + 3.4, y - 2.6), (x + 1.6, y - .4)], [.36, .36])); b.lay(Form("leather", line=.2, shade=.1).tube([(x - 1.6, y - 4), (x - 2.2, y)], [.36, .36]))
    b.lay(Form("trim", bias=.2).tube([(x + 3.8, y - .6), (x + 2.2, y + 1.7), (x - .4, y + 2.3), (x - 2.8, y + 1), (x - 3.9, y - .8)], [.5, .95, 1.4, 1.8, 2.1])); b.lay(Form("metal", line=.25).tube([(x - 5.2, y - .1), (x - 2.6, y - 1.8)], [.75, .75])); b.lay(Form("metal", line=.2, shade=.05).tube([(x + 1.4, y + .9), (x + 2.2, y + 2.4)], [.42, .42]))
def _mantle(b, g, P):
    """Whole fleece: rows of locks, the lowest first, each a little under the next."""
    M = lambda x, y, l, r, dx, k: _tuft(b, *P((x, y))[0], l, r, dx, k)
    if g.face == "s":
        b.lay(Form("trim", bias=-.12, shade=.26).shape(P((-4, 24), (4, 24), (9.6, 26), (11.6, 30), (9.6, 32.6), (4, 33), (0, 33.6), (-4, 33), (-9.6, 32.6), (-11.6, 30), (-9.6, 26)), 4, .7))
        for i, x in enumerate(np.linspace(-11, 11, 10)): M(x, 32.1 - abs(x) * .11 + (i % 2) * .7, 5, 1.75, x * .10, -.05 - .008 * x)
        for i, x in enumerate(np.linspace(-9.6, 9.6, 8)): M(x, 29.3 - abs(x) * .12 + (i % 2) * .6, 4.6, 1.8, x * .09, .0 - .008 * x)
        for i, x in enumerate(np.linspace(-7, 7, 6)): M(x, 26.9 - abs(x) * .1 + (i % 2) * .5, 4, 1.7, x * .08, .04 - .008 * x)
def _collar(b, g, P, back):
    F = lambda k=0.: Form("trim", bias=k, line=.3)
    if back: b.lay(F(-.3).shape(P((-4.6, 21), (0, 20.4), (4.6, 21), (5, 26, 1), (-5, 26, 1)), 2)); return
    if g.face == "s":
        for x, y, dx, k in ((-5, 24.2, -.8, .05), (5, 24.2, .8, -.08), (-3.4, 25.6, -.3, .08), (3.4, 25.6, .3, -.04), (-1.4, 26.8, .1, .06), (1.3, 26.8, 0, 0)): _tuft(b, *P((x, y))[0], 4, 1.5, dx, k)
        X, Y = P((0, 28.6))[0]; b.lay(Form("metal", shade=.2).shape([(X - 1.3, Y), (X, Y - 1.3), (X + 1.3, Y), (X, Y + 1.3)], 1.2))
def leg(b, g, side):
    l = g.leg[side]; r, dim, mid = l["r"], l["dim"], lambda t: np.array(l["shin"](t)); K, A = np.array(l["knee"]), np.array(l["ankle"]); v = (A - K) / max(np.hypot(*(A - K)), .01); n = np.array([-v[1], v[0]])
    trousers(b, g, side, "lining"); boot(b, g, side, "boot", .6, None)
    s = Form("trim", bias=dim + .04, line=.3, shade=.12).tube([tuple(mid(.1)), tuple(mid(.5)), tuple(mid(.96))], [2.3 * r, 2.2 * r, 1.7 * r]); b.lay(s)
    for i, t in enumerate((.2, .5, .8)):                                        # thongs crossed over the cloth
        c = mid(t)
        for z in (-1, 1): b.lay(Form("leather", line=.14, shade=0, bias=dim - .04).tube([tuple(c - n * 2.6 - v * 1.3 * z), tuple(c + n * 2.6 + v * 1.3 * z)], [.33, .33]).inside(s))
def _cuff(b, g, side):
    l = g.limb[side]; d = np.array(l["dir"]); n = np.array([-d[1], d[0]]); q = np.array(l["wrist"]) - d * .6; r = l["r"]
    b.lay(Form("trim", bias=l["dim"] + .04).tube([tuple(q - n * 1.35 * r), tuple(q + n * 1.35 * r)], [1.3, 1.3]).fold([tuple(q - d), tuple(q + d)], .3, -.4))
def under(b, g):
    if g.face in ("s", "se", "e"): _tunic(b, g, g.hips, True)
def skirt(b, g): _tunic(b, g, g.hips)
def behind_neck(b, g): _collar(b, g, g.chest, True)
def belt(b, g): _belt(b, g, g.hips)
def gear(b, g): _horn(b, g, g.hips)
def shoulder(b, g): _mantle(b, g, g.chest)
def top(b, g): _collar(b, g, g.chest, False)
