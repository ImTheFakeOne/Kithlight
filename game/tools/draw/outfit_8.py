"""Outfit 8, the Scholar: a narrow robe-coat buttoned from throat to knee and falling to the ankle, a long stole with worked ends, two strapped books hung from the belt."""
from keeper import *
from outfit_6 import WAIST, BACK, bell, bodice, inside, stud
FALL = [(.1, .7, .5), (.24, .75, -.85), (.4, .7, .45), (.64, .75, -.9), (.8, .7, .5), (.93, .6, -.5)]; FRONT = dict(s=0, se=3.4, e=3.9)
def leg(b, g, side): trousers(b, g, side); boot(b, g, side, "boot", .55, None)
def arm(b, g, side):
    l = g.limb[side]; r, dim = l["r"], l["dim"]; A, E, Q, d = (np.array(l[k]) for k in ("shoulder", "elbow", "wrist", "dir"))
    f = Form("main", bias=dim).tube([tuple(A), tuple((A + E) / 2), tuple(E), tuple(Q - d * .6)], [2.3 * r, 2.05 * r, 2.0 * r, 2.45 * r]); f.fold([(E[0] - 2.2, E[1] - 1.2), (E[0] + .8, E[1] - .6)], .5, -.5).fold([(A[0] - .6, A[1] + 2), (E[0] - .4, E[1] - 1)], .6, .35).fold([(E[0] - .6, E[1] + 1), tuple(Q - d + (-.4, 0))], .5, -.45); b.lay(f)
    b.lay(Form("linen", bias=dim, shade=.14).tube([tuple(Q - d * 1.7), tuple(Q - d * .4)], [2.35 * r, 2.7 * r], .8))
def under(b, g): inside(b, g, "main", 56.6, 1)
def skirt(b, g):
    f, at = bell("main", g, 57, 1.1, FALL, dict(s=.5, se=.74, n=.5).get(g.face), grow=.3 + .12 * abs(g.ph), step=3.9); b.lay(f)
def torso(b, g): b.lay(bodice("main", g, 5))
def _line(b, g):
    """The front edge and its row of small buttons."""
    if g.face not in FRONT: return
    x = FRONT[g.face]; X = round(g.hips((x, 32))[0][0] * S) / S; ys = [g.hips((x, y))[0][1] for y in (26, 46)]
    if g.face != "e": q = Form("main").tube([(X, ys[0]), (X, ys[1])], [.3] * 2); b.L[q.on & (b.mat == ID["main"])] -= .3
    for y in np.arange(28, 47, 2.3):
        if g.face != "e": stud(b, X, g.hips((x, y))[0][1])
def belt(b, g):
    P = g.hips; x0, x1 = WAIST[g.face]; m = (x0 + x1) / 2; s = .5 if g.face in ("s", "se") else .1; _line(b, g)
    b.lay(Form("leather", bias=-.04, shade=.2).shape(P((x0, 35.5, 1), (m, 35.6 + s), (x1, 35.5, 1), (x1, 37.2, 1), (m, 37.3 + s), (x0, 37.2, 1)), .9, .8).slope(-.05, 0))
    if g.face in ("s", "se"): X, Y = P((FRONT[g.face] * .92, 35.6))[0]; b.dab(X, Y, "dccb\nc..b\nc..a\nbbba", dict(a=("metal", 3), b=("metal", 5), c=("metal", 7), d=("metal", 8)))
def _band(b, g, x, k, top=23.6, w0=1.5):
    """One end of the stole: a long flat band, two worked bars and a fringe."""
    P, w = g.hips, g.sway; e = (x[3] + w * .9 - BACK[g.face] * g.air * .5, 50); f = Form("linen", bias=k, shade=.22).tube(P((x[0], top), (x[1], 28), (x[2], 36), (x[2] + (e[0] - x[2]) * .5, 44), e), [w0 * .95, w0, w0 * .95, w0, w0 * 1.1], .55); X, Y = P(e)[0]; f.on &= YY <= px(0, Y)[1]
    f.fold(P((x[1] + .4, 27), (x[2] + .3, 36), (e[0] + .2, 46)), .4, -.4); b.lay(f)
    for v in (-3.8, -2.0): b.lay(Form("main", line=.15, shade=0, bias=.04).tube([(X - 2, Y + v), (X + 2, Y + v)], [.42, .42]).inside(f))
    b.lay(Form("metal", line=0, shade=0).tube([(X - 2, Y - 2.9), (X + 2, Y - 2.9)], [.28, .28]).inside(f)); n = max(2, round(w0 * 2))
    for i in range(n): u = (i + .5) / n * 2 - 1; b.lay(Form("linen", bias=k - .02, line=0, shade=.06).tube([(X + u * w0, Y + .2), (X + u * w0 + w * .15, Y + 2)], [.36, .3]))
def _books(b, g):
    """Two books in a crossed strap: boards of leather and cloth, pale leaves between."""
    q = dict(s=(-7.2, 46.4, 1), se=(-5.2, 46, 1), e=(-1.4, 46.2, .96), ne=(4.8, 46, .96), n=(7, 46.2, 1))[g.face]; x, y = g.hips(q[:2])[0]; k = q[2]; t = .08 + g.sway * .05; R = lambda u, v: (x + (u * cos(t) - v * sin(t)) * k, y + u * sin(t) + v * cos(t)); B = lambda u0, v0, u1, v1: [(*R(u0, v0), 1), (*R(u1, v0), 1), (*R(u1, v1), 1), (*R(u0, v1), 1)]; X, Y = g.hips((q[0] * .72, 36.8))[0]
    for u in (-1.5, 1.7): b.lay(Form("leather", line=.24, shade=.1).tube([(X + u * .4, Y), R(u, -3)], [.36, .36]))
    b.lay(Form("main", bias=.02, shade=.22).shape(B(-4, -4, 2.6, 3.4), .7, .6))                              # the thin one behind, bound in cloth
    b.lay(Form("linen", bias=.16, shade=.2).shape(B(-2.8, -2.4, 3.9, 5), .4, .4)); q = Form("linen").tube([R(-2.6, 4.5), R(3.4, 4.5), R(3.4, -2)], [.2] * 3); b.L[q.on & (b.part == b.n)] -= .2      # its neighbour's leaves
    c = Form("leather", bias=.03, shade=0).shape(B(-3.1, -2.9, 3.1, 4.1), .7, .7); b.lay(c); q = Form("leather").shape(B(-2.3, -2.1, 2.3, 3.3), .5); b.L[q.on & ~nd.binary_erosion(q.on)] -= .13
    for p0, p1 in ((R(0, -3.4), R(0, 4.6)), (R(-3, .6), R(3.2, .6))): b.lay(Form("leather", line=.34, shade=.1, bias=-.16).tube([p0, p1], [.45, .45]))
    b.dab(*R(0, .1), "ab\nbc", dict(a=("metal", 8), b=("metal", 6), c=("metal", 3)))
def gear(b, g):
    f = g.face
    if f == "s": _band(b, g, (-3, -3.4, -2.9, -3.2), .06); _band(b, g, (3, 3.4, 2.9, 3.2), -.05)
    if f == "se": _band(b, g, (4.4, 5.6, 4.9, 5.4), -.08, w0=1.0); _band(b, g, (-.6, .6, .8, .4), .06)
    if f == "e": _band(b, g, (.6, 2, 1.9, 1.6), .05)
    _books(b, g)
def shoulder(b, g):
    if g.face in ("n", "ne"):                              # the stole's loop behind the neck, dipping between the shoulders
        k = 1 if g.face == "n" else .88; b.lay(Form("linen", shade=.22).shape(g.chest((-4.6 * k, 23.8, 1), (0, 24.6), (4.6 * k, 23.8, 1), (4.8 * k, 26), (2.6 * k, 28.6), (0, 30.2, 1), (-2.6 * k, 28.6), (-4.8 * k, 26)), 1.6).fold(g.chest((-4 * k, 25), (0, 27.6), (4 * k, 25)), .45, -.5, 0))
def behind_neck(b, g): b.lay(Form("main", bias=-.3).shape(g.chest((-3.4, 21.8), (3.4, 21.8), (3.6, 26, 1), (-3.6, 26, 1)), 2))
def top(b, g):
    P = g.chest; F = lambda k=0.: Form("main", bias=k, line=.32); L = lambda *q: b.lay(Form("linen", bias=.12, line=.2, shade=0).tube(P(*q), [.36] * len(q)))
    if g.face == "s": b.lay(F(.03).shape(P((-3.3, 22.4, 1), (-1.6, 24), (0, 24.9, 1), (0, 28.4, 1), (-2.8, 27.2), (-3.9, 24.8)), 1.1)); b.lay(F(-.06).shape(P((3.3, 22.4, 1), (1.6, 24), (0, 24.9, 1), (0, 28.4, 1), (2.8, 27.2), (3.9, 24.8)), 1.1)); L((-3.2, 22.5), (-1.6, 24), (0, 24.9), (1.6, 24), (3.2, 22.5)); stud(b, *P((.1, 25.6))[0])
    if g.face == "se": b.lay(F(-.06).shape(P((4.2, 23.4, 1), (2.9, 25, 1), (3, 28, 1), (4.6, 26.4)), 1)); b.lay(F(.03).shape(P((-3.4, 22, 1), (-.4, 23.6), (2.8, 25, 1), (3, 28.2, 1), (-1.4, 27.4), (-4, 25)), 1.2)); L((-3.3, 22.1), (-.4, 23.7), (2.8, 25)); stud(b, *P((2.6, 25.7))[0])
    if g.face == "e": b.lay(F(.02).shape(P((-3.4, 21.8, 1), (-.8, 23.2), (2.7, 24.6, 1), (2.8, 28, 1), (-1.4, 27.2), (-4, 25)), 1.3)); L((-3.3, 21.9), (-.8, 23.3), (2.7, 24.7))
    if g.face in ("ne", "n"): k = 1 if g.face == "n" else .9; b.lay(F(-.03).shape(P((-3.5 * k, 22.2, 1), (0, 22.8), (3.5 * k, 22.2, 1), (3.9 * k, 25.2), (0, 26.2), (-3.9 * k, 25.2)), 1.3)); L((-3.4 * k, 22.3), (0, 22.9), (3.4 * k, 22.3))
