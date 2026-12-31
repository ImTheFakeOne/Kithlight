"""8 Scholar: a narrow robe-coat buttoned from throat to knee and falling to the ankle, a long stole with worked ends, two strapped books hung from the belt."""
from keeper import *
def arm(b, g, side):
    l = g.limb[side]; r, dim = l["r"], l["dim"]
    S0, E, Q = l["shoulder"], l["elbow"], l["wrist"]; d = np.array(l["dir"]); d = d / max(np.hypot(*d), .1); q = np.array(Q)
    f = Form("main", bias=dim).tube([S0, ((S0[0] + E[0]) / 2, (S0[1] + E[1]) / 2), E, tuple(q - d * .6)], [2.5 * r, 2.35 * r, 2.3 * r, 2.7 * r])
    f.fold([(E[0] - 2.2, E[1] - 1.2), (E[0] + .8, E[1] - .6)], .5, -.5).fold([(S0[0] - .6, S0[1] + 2), (E[0] - .4, E[1] - 1)], .6, .35).fold([(E[0] - 1, E[1] + 1), tuple(q - d + (-.6, 0))], .5, -.4); b.lay(f)
    b.lay(Form("trim", bias=dim, shade=.1).tube([tuple(q - d * 1.6), tuple(q - d * .3)], [2.6 * r, 3 * r], .8))
def _robe(b, g, P, under=False):
    a, w, ph = g.air, g.sway, g.ph; l, r = max(0, -ph), max(0, ph); H = 56.8
    if under: b.lay(Form("main", shade=0, bias=-.36).shape(P((-4.6, 40, 1), (4.6, 40, 1), (6.4 + w * .5, H - 1.4, 1), (-6.4 + w * .5, H - 1.4, 1)), 3, .4)); return
    q = Form("main").shape(P((-5.6, 25.4), (5.6, 25.4), (6.6, 28.6), (5.6, 33), (5.1, 36.4), (5.9, 41), (6.9 + r * .4, 49), (7.9 + w, H - .8 - r * .6, 1), (4.6 + w, H + .3 - r * .6), (1.3 + w, H + .4 - r, 1), (.7 + w * .4, 50), (0, 45.6, 1), (-.7 + w * .4, 50), (-1.1 + w, H + .4 - l, 1), (-4.6 + w, H + .3 - l * .6), (-7.9 + w, H - .8 - l * .6, 1), (-6.9 - l * .4, 49), (-5.9, 41), (-5.1, 36.4), (-5.6, 33), (-6.6, 28.6)), 4.2, .9).slope(-.04, -.022, (0, 41))
    q.fold(P((-4.4, 37), (-5.2, 46), (-6 + w, H)), .8, .7, 0).fold(P((-2.6, 38), (-3.2, 47), (-3.8 + w, H + .4)), .7, -.95, 2 if 0 else 0).fold(P((3.6, 37), (4.2, 46), (5 + w, H)), .7, -.95, 0).fold(P((2, 40), (2.4, 48), (2.9 + w, H)), .7, .55).fold(P((5, 38), (5.8, 47), (6.6 + w, H - .4)), .5, .5).fold(P((-5, 32.4), (-2.6, 34.6)), .5, -.4).fold(P((5, 32), (2.8, 34.4)), .5, -.4); b.lay(q)
    s = Form("main").tube(P((0, 26), (0, 36), (0, 45.6)), [.3] * 3); b.L[s.on & (b.part == b.n)] -= .3
    for y in np.arange(27.6, 46, 2.1): X, Y = P((.1, y))[0]; b.dab(X, Y, "ab\nbc", dict(a=("metal", 8), b=("metal", 6), c=("metal", 3)))
def _stole(b, g, P):
    w = g.sway
    for s, k in ((-1, .06), (1, -.06)):
        f = Form("trim", bias=k, shade=.2).tube(P((s * 3, 23.6), (s * 3.3, 28), (s * 2.9, 36), (s * 3.1 + w * .4, 44), (s * 3.3 + w * .9, 50.4)), [1.45, 1.55, 1.45, 1.5, 1.65], .55); (x, y), = P((s * 3.3 + w * .9, 50.4)); y1 = y
        f.on &= YY <= px(0, y1)[1]; f.fold(P((s * 3.6, 27), (s * 3.2, 36), (s * 3.4, 44)), .4, -.35); b.lay(f)
        for v in (-3.4, -1.7): b.lay(Form("metal", line=.15, shade=0, bias=k - .06).tube([(x - 1.6 - w * .1, y1 + v), (x + 1.6 - w * .1, y1 + v)], [.34, .34]).inside(f))
        X, Y = px(x, y1)                                                     # the fringe
        for i in range(-3, 4, 2): b.lay(Form("trim", bias=k - .04, line=0, shade=.05).tube([(x + i * .5, y1 + .2), (x + i * .5 + w * .15, y1 + 1.9)], [.36, .3]))
def _belt(b, g, P): b.lay(Form("leather", bias=-.04, shade=.2).shape(P((-5.3, 35.6, 1), (0, 36.2), (5.3, 35.6, 1), (5.3, 37.2, 1), (0, 37.9), (-5.3, 37.2, 1)), .9, .8).slope(-.05, 0)); X, Y = P((0, 35.8))[0]; b.dab(X, Y, "dccb\nc..b\nc..a\nbbba", dict(a=("metal", 3), b=("metal", 5), c=("metal", 7), d=("metal", 8)))
def _books(b, g, P):
    """Two books in a crossed strap: boards of leather, pale leaves between."""
    x, y = P((-7.4, 46.6))[0]; t = .10; R = lambda u, v: (x + u * cos(t) - v * sin(t), y + u * sin(t) + v * cos(t)); B = lambda u0, v0, u1, v1: [(*R(u0, v0), 1), (*R(u1, v0), 1), (*R(u1, v1), 1), (*R(u0, v1), 1)]
    for u in (-1.6, 1.6): b.lay(Form("leather", line=.2, shade=.1).tube([(P((-4.6, 36.8))[0]), R(u, 0)], [.36, .36]))
    b.lay(Form("trim", bias=.0, shade=.2).shape(B(-3.4, .5, 3.1, 5.1), .8, .8))
    b.lay(Form("trim", bias=.26, line=.2, shade=0).shape(B(-3.2, 2.9, 3, 4.4), .4, .5)); b.lay(Form("trim", line=.2, shade=0).shape(B(-3.6, 4.4, 3.2, 5.3), .5))
    b.lay(Form("leather", bias=-.02, shade=.16).shape(B(-3.1, -2.7, 3.5, .7), .8, .8)); b.lay(Form("trim", bias=.26, line=.2, shade=0).shape(B(-2.9, -1.9, 3.3, -.1), .4, .5)); b.lay(Form("leather", bias=.04, line=.3, shade=0).shape(B(-3.2, -2.9, 3.5, -1.9), .5)); b.lay(Form("leather", line=.2, shade=0).shape(B(-3.2, -.1, 3.5, .8), .5))
    for u in (-1.6, 1.7): b.lay(Form("leather", line=.25, shade=.08, bias=-.1).tube([R(u, -2.9), R(u, 5.2)], [.42, .42]))
    X, Y = R(1.7, 1.2); b.dab(X, Y, "ab\nbc", dict(a=("metal", 8), b=("metal", 6), c=("metal", 3)))
def _collar(b, g, P, back):
    if back: b.lay(Form("main", bias=-.3).shape(P((-3.4, 21.8), (3.4, 21.8), (3.6, 26, 1), (-3.6, 26, 1)), 2)); return
    b.lay(Form("main", bias=.03, line=.32).shape(P((-3.3, 22.4, 1), (-1.6, 24), (0, 24.9, 1), (0, 27, 1), (-2.8, 26.2), (-3.9, 24.8)), 1.1)); b.lay(Form("main", bias=-.06, line=.32).shape(P((3.3, 22.4, 1), (1.6, 24), (0, 24.9, 1), (0, 27, 1), (2.8, 26.2), (3.9, 24.8)), 1.1))
    b.lay(Form("trim", bias=.12, line=.2, shade=0).tube(P((-3.2, 22.5), (-1.6, 24), (0, 24.9), (1.6, 24), (3.2, 22.5)), [.35] * 5)); X, Y = P((.1, 25.6))[0]; b.dab(X, Y, "ab\nbc", dict(a=("metal", 8), b=("metal", 6), c=("metal", 3)))
def leg(b, g, side): trousers(b, g, side); boot(b, g, side, "boot", .55, None)
def under(b, g):
    if g.face in ("s", "se", "e"): _robe(b, g, g.hips, True)
def skirt(b, g): _robe(b, g, g.hips)
def behind_neck(b, g): _collar(b, g, g.chest, True)
def belt(b, g): _belt(b, g, g.hips); _stole(b, g, g.hips); _books(b, g, g.hips)
def top(b, g): _collar(b, g, g.chest, False)
