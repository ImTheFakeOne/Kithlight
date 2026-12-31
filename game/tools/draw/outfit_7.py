"""Outfit 7, the Drover: a shaggy fleece mantle broad as a yoke, thick wool to the knee, a wide plated belt, a herding horn, legs bound in cloth and thong."""
from keeper import *
from outfit_6 import WAIST, BACK, bell, bodice, inside, stud
HEM = [(.12, .8, .5), (.3, .9, -.75), (.46, .8, .5), (.68, .9, -.85), (.88, .7, .5)]
def _tuft(b, x, y, l, r, dx=0., k=0.):
    """One lock of fleece: broad at the root, drawn to a point."""
    b.lay(Form("linen", bias=k, line=.22, shade=.12).shape([(x - r, y - l * .5), (x, y - l * .75), (x + r, y - l * .5), (x + r * .85 + dx * .4, y + l * .1), (x + dx, y + l * .55, 1), (x - r * .75 + dx * .4, y + l * .15)], 1.5, .75))
def leg(b, g, side):
    l = g.leg[side]; r, dim, mid = l["r"], l["dim"], lambda t: np.array(l["shin"](t)); K, A = np.array(l["knee"]), np.array(l["ankle"]); v = (A - K) / max(np.hypot(*(A - K)), .01); n = np.array([-v[1], v[0]])
    trousers(b, g, side, "lining"); boot(b, g, side, "boot", .6, None)
    s = Form("linen", bias=dim - .02, line=.3, shade=.12).tube([tuple(mid(.1)), tuple(mid(.5)), tuple(mid(.94))], [2.3 * r, 2.2 * r, 1.7 * r]); b.lay(s)
    for z, t0, t1 in ((-1, .16, .5), (1, .16, .5), (-1, .54, .9), (1, .54, .9)):                                # thongs crossed over the cloth
        a, c = mid(t0), mid(t1); b.lay(Form("leather", line=.16, shade=0, bias=dim - .06).tube([tuple(a - n * 2.2 * r * z), tuple(c + n * 2 * r * z)], [.34, .34]).inside(s))
def arm(b, g, side):
    l = g.limb[side]; r, dim = l["r"], l["dim"]; A, E, Q = l["shoulder"], l["elbow"], l["wrist"]; f = Form("wool", bias=dim).tube([A, ((A[0] + E[0]) / 2, (A[1] + E[1]) / 2), E, Q], [2.7 * r, 2.8 * r, 2.6 * r, 2.1 * r])
    b.lay(f.fold([(E[0] - 2.6, E[1] - 1), (E[0] + 1, E[1] - .2)], .55, -.6).fold([(E[0] - 2.2, E[1] + 1.4), (E[0] + 1.8, E[1] + 1.4)], .5, -.5)); d = np.array(l["dir"]); n = np.array([-d[1], d[0]]); q = np.array(Q) - d * .7
    b.lay(Form("linen", bias=dim + .02).tube([tuple(q - n * 1.4 * r), tuple(q + n * 1.4 * r)], [1.35, 1.35]).fold([tuple(q - d + n * .5), tuple(q + d + n * .5)], .3, -.5).fold([tuple(q - d - n * .8), tuple(q + d - n * .8)], .3, -.4))
def under(b, g): inside(b, g, "wool", 48.4, 2)
def skirt(b, g):
    f, at = bell("wool", g, 48.6, 2.1, HEM, dict(s=.52, n=.5).get(g.face)); b.lay(f)
    for a, c in ((0, .5), (.55, 1)): b.lay(Form("linen", line=.24, shade=0, bias=-.12).tube([at(a, .5), at((a + c) / 2, .8), at(c, .5)], [.6] * 3, .7).inside(f))
def torso(b, g): b.lay(bodice("wool", g))
def belt(b, g):
    P = g.hips; x0, x1 = WAIST[g.face]; x0 -= .5; x1 += .5; c = (x0 + x1) / 2; s = .7 if g.face in ("s", "se") else .2
    b.lay(Form("leather", bias=-.04, shade=.22).shape(P((x0, 34.4, 1), (c, 34.4 + s), (x1, 34.4, 1), (x1, 38, 1), (c, 38.2 + s), (x0, 38, 1)), 1.4, .8).slope(-.05, 0))
    for y in (35.1, 37.5): q = Form("leather").tube(P((x0, y), (c, y + s), (x1, y)), [.24] * 3); b.L[q.on & (b.part == b.n)] -= .18
    if g.face in ("s", "se", "e"):
        X, Y = P((dict(s=0, se=2.7, e=3.4)[g.face], 36.8))[0]; w = dict(s=1, se=.86, e=.4)[g.face]; O = lambda k: [(X + x * k * w, Y + y * k) for x, y in ((-2.2, -1.6), (0, -2.2), (2.2, -1.6), (2.7, 0), (2.2, 1.6), (0, 2.2), (-2.2, 1.6), (-2.7, 0))]
        b.lay(Form("metal", shade=.22).shape(O(1), 1.1, .9)); q = Form("metal").shape(O(.62), .6); k = q.on & ~nd.binary_erosion(q.on); b.L[k] -= .22
        if g.face != "e": b.dab(X, Y - .5, "ab\nbc", dict(a=("metal", 8), b=("metal", 6), c=("metal", 3)))
def gear(b, g):
    """The horn hangs under the belt on two thongs: pale, bent, rim and mouth of metal."""
    q = dict(s=(-.4, 42.3, 1), se=(.6, 42.2, .95), e=(-.4, 41.8, .9))
    if g.face not in q: return
    x, y, k = q[g.face]; x, y = g.hips((x, y))[0]; x += g.sway * .3
    for u, v in ((-2.6, -.6), (2.5, -.4)): b.lay(Form("leather", line=.22, shade=.12).tube([(x + u * .5, y - 3.8), (x + u * k, y + v)], [.36, .36]))
    b.lay(Form("linen", bias=.10, shade=.22).tube([(x + 4.0 * k, y - 1.7), (x + 2.7 * k, y + .3), (x + .4, y + 1.1), (x - 2 * k, y + .5), (x - 3.6 * k, y - .9)], [.5, .85, 1.25, 1.65, 1.95]))
    b.lay(Form("metal", line=.3, shade=.05).tube([(x - 5 * k, y - .3), (x - 2.9 * k, y - 2.5)], [.62, .62])); b.lay(Form("metal", line=.2, shade=.05).tube([(x + 1.7 * k, y + .1), (x + 2.2 * k, y + 1.6)], [.4, .4]))
def shoulder(b, g):
    """The whole fleece: a dark under-shape, then rows of locks, the lowest first."""
    face, P = g.face, g.chest; x0, x1, dip = dict(s=(-11, 11, 0), se=(-10, 8.8, .5), e=(-7, 6.4, .8), ne=(-8.8, 10, .5), n=(-11, 11, 1.4))[face]; c, h = (x0 + x1) / 2, (x1 - x0) / 2
    b.lay(Form("linen", bias=-.26, shade=.28).shape(P((c - 4, 24), (c + 4, 24), (c + h * .85, 26), (c + h * 1.02, 30), (c + h * .8, 32.4), (c, 33.4 + dip), (c - h * .8, 32.4), (c - h * 1.02, 30), (c - h * .85, 26)), 4, .7))
    for w, y, n, l, k in ((1, 32.2, 10, 5.2, -.08), (.88, 29.4, 8, 4.8, -.02), (.66, 26.9, 6, 4.2, .04)):
        n = max(4, round(n * h / 11 + .4))
        for i, t in enumerate(np.linspace(-1, 1, n)): X, Y = P((c + h * w * t, y - abs(t) * 1.5 * w + (i % 2) * .7 + dip * (1 - abs(t)) * .8))[0]; _tuft(b, X, Y, l, 1.15 * h * w / n + .75, t * 1.0 + g.sway * .15, k - .07 * t)
def behind_neck(b, g): b.lay(Form("linen", bias=-.3).shape(g.chest((-4.6, 21.6), (0, 21), (4.6, 21.6), (5, 26, 1), (-5, 26, 1)), 2))
def top(b, g):
    P = g.chest; q = dict(s=((-5, 24.4, -.8, .02), (5, 24.4, .8, -.1), (-3.4, 25.8, -.3, .05), (3.4, 25.8, .3, -.06), (-1.4, 27, .1, .04), (1.3, 27, 0, -.02)), se=((-5, 24.2, -.8, .03), (5, 25, .6, -.1), (-3.2, 25.4, -.5, .06), (-1, 26.4, -.2, .05), (1.2, 27, .1, .02), (3.4, 26.8, .3, -.04)),
        e=((-4.4, 23.6, -.8, .04), (-2.6, 25, -.5, .06), (-.6, 25.8, -.2, .05), (1.4, 26.6, .2, .02), (3, 26.4, .5, -.03)), ne=((-3.6, 24.4, -.5, .02), (3.6, 24.4, .5, -.05), (-1.8, 25.2, -.2, .04), (0, 25.6, 0, .02), (1.8, 25.2, .2, -.02)), n=((-4.4, 24.2, -.6, .04), (4.4, 24.2, .6, -.06), (-2.6, 25, -.3, .05), (2.6, 25, .3, -.02), (-.8, 25.6, 0, .03), (.9, 25.6, 0, 0)))[g.face]
    for x, y, dx, k in q: _tuft(b, *P((x, y))[0], 4, 1.45, dx, k)
    if g.face in ("s", "se"): X, Y = P((dict(s=0, se=2.8)[g.face], 29))[0]; b.lay(Form("metal", shade=.22, line=.45).shape([(X - 1.5, Y), (X, Y - 1.5), (X + 1.5, Y), (X, Y + 1.5)], 1)); b.dab(X, Y - .5, "ab\nbc", dict(a=("metal", 8), b=("metal", 6), c=("metal", 3)))
