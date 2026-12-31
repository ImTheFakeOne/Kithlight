"""Outfit 10, the Pilgrim: a tunic wrapped over itself, wide sleeves to the elbow, bound forearms and shins, a broad sash with long ends, loose trousers, the hood down, a bedroll slung across the back."""
from keeper import *
from outfit_6 import WAIST, BACK, bell, bodice, inside, stud
HANG = [(.1, .7, .5), (.26, .8, -.85), (.44, .75, .5), (.62, .75, -.8), (.84, .7, .45)]
def _bind(b, on, slant=1):
    """Turns of cloth: a dark edge every few pixels, slanting."""
    k = on & (b.part == b.n); q = (2 * YY + slant * XX) % 10; b.L[k & (q < 2)] -= .26; b.L[k & (q >= 2) & (q < 4)] += .05
def leg(b, g, side):
    l = g.leg[side]; r, dim, mid = l["r"], l["dim"], l["shin"]; H, K = np.array(l["hip"]), np.array(l["knee"]); boot(b, g, side, "boot", .7, None)
    s = Form("linen", bias=dim + .04).tube([mid(.25), mid(.6), mid(.92)], [2.0 * r, 1.85 * r, 1.5 * r]); b.lay(s); _bind(b, s.on, side)
    b.lay(Form("trousers", bias=dim + .02).tube([l["hip"], tuple((H + K) / 2), l["knee"], mid(.32)], [3.0 * r, 3.2 * r, 3.1 * r, 2.2 * r]).fold([(K[0] - 1.4, K[1] - 3), (K[0] - .6, K[1] + 1.4)], .5, -.55).fold([(K[0] + 1.4, K[1] - 2.4), (K[0] + .6, K[1] + 1.6)], .5, -.55))
    q = np.array(mid(.4)); b.lay(Form("leather", line=.28, shade=.12).tube([tuple(q - (1.9 * r, 0)), tuple(q + (1.9 * r, .1))], [.42, .42]))
def arm(b, g, side):
    l = g.limb[side]; r, dim = l["r"], l["dim"]; A, E, Q, d = (np.array(l[k]) for k in ("shoulder", "elbow", "wrist", "dir"))
    s = Form("linen", bias=dim + .06).tube([tuple(E), tuple(Q)], [1.7 * r, 1.4 * r]); b.lay(s); _bind(b, s.on, side)
    f = Form("main", bias=dim).tube([tuple(A), tuple((A + E) / 2), tuple(E + d * 1.4)], [2.5 * r, 2.85 * r, 3.4 * r]); f.fold([(A[0] - .4, A[1] + 1.4), tuple((A + E) / 2 + (-.7, 0)), (E[0] - 1.3, E[1] + 2)], .6, -.6, 0).fold([(A[0] + .8, A[1] + 2), (E[0] + 1, E[1] + 1.6)], .6, .5); b.lay(f); on = f.on
    e = on & ~nd.shift(on, tuple(np.round(-d * 2).astype(int)[::-1]), order=0) & (((XX - px(E[0], 0)[0]) * d[0] + (YY - px(0, E[1])[1]) * d[1]) > 2); q = Form("linen", line=.2, shade=0, bias=dim - .04); q.on = e; q.h = f.h * .5; b.lay(q)          # the sleeve's bound edge
def under(b, g): inside(b, g, "main", 47.6, 1.6)
def skirt(b, g):
    f, at = bell("main", g, 48.2, 1.7, HANG, bias=-.02); b.lay(f); b.lay(Form("linen", line=.24, shade=0, bias=-.08).tube([at(t, .55) for t in (0, .25, .5, .75, 1)], [.55] * 5).inside(f))
    if g.face in ("s", "se"):                              # the upper flap ends in a slanting edge
        t = dict(s=.66, se=.8)[g.face]; x = WAIST[g.face]; q = g.hips((x[0] + (x[1] - x[0]) * (t + .08), 38))[0]; e = Form("main", line=.32, shade=.2, bias=-.02).tube([q, at(t, .4)], [.6, .7]).inside(f); b.lay(e)
def torso(b, g):
    P, face = g.chest, g.face; f = bodice("main", g)
    if face in ("n", "ne"): f.fold(P((-3.4, 27), (-2.4, 36.6)), .7, -.5).fold(P((3, 27), (2.4, 36.6)), .7, -.5)
    b.lay(f)
    if face == "s": q = Form("main", bias=.02, line=.36, shade=.2).shape(P((-3.6, 24.4), (-1.6, 25.4), (1.6, 29.6), (5, 34.6, 1), (4, 37, 1), (-5.4, 37, 1), (-6.4, 31), (-7, 28), (-5.6, 25.4)), 4.2, .85).slope(-.05, -.035, (-2, 30)).fold(P((-3.4, 27), (-1, 31), (2.4, 35.4)), .55, -.6).fold(P((-5.2, 28.6), (-3.4, 32), (-.6, 35.4)), .55, -.55).fold(P((-4.4, 27.6), (-2.2, 31.4), (.8, 35.4)), .5, .4); e = ((-2.6, 24.6), (-.6, 27), (1.7, 30), (5, 34.8))
    elif face == "se": q = Form("main", bias=.02, line=.36, shade=.2).shape(P((-3.6, 24.4), (.8, 25), (3.6, 28.6), (5.4, 33.6, 1), (4.6, 37, 1), (-4.6, 37, 1), (-5.7, 31), (-6.4, 28), (-5.2, 25.4)), 4, .85).slope(-.05, -.035, (-2, 30)).fold(P((-1.6, 27), (.6, 31), (3.4, 35)), .55, -.6).fold(P((-4, 28.6), (-2, 32), (.8, 35.4)), .55, -.55).fold(P((-2.8, 27.6), (-.6, 31.4), (2, 35.4)), .5, .4); e = ((.2, 24.6), (2, 27), (3.8, 30), (5.4, 33.8))
    else: q = None
    if q: b.lay(q); b.lay(Form("linen", line=.28, shade=.12).tube(P(*e), [.9, .85, .8, .75], .7))
    c = dict(s=((-6, 25.6), (-.6, 29.8), (5.6, 34)), se=((-4.6, 25.4), (1, 29.4), (5.4, 33)), e=((-1.6, 24.8), (1.8, 28), (4, 32)))
    if face in c: b.lay(Form("leather", line=.4, shade=.18).tube(P(*c[face]), [.75] * 3, .8))                       # the bedroll's strap
def belt(b, g):
    """The sash: a broad cloth wound three times, knotted on the right, two ends left long."""
    P, w = g.hips, g.sway; x0, x1 = WAIST[g.face]; x0 -= .6; x1 += .6; m = (x0 + x1) / 2; s = .7 if g.face in ("s", "se") else .2
    b.lay(Form("linen", bias=0, shade=.26).shape(P((x0, 32.8, 1), (m, 32.8 + s), (x1, 32.6, 1), (x1 + .2, 37.8, 1), (m, 38.2 + s), (x0 - .2, 38.2, 1)), 2, .9).slope(-.05, 0, (0, 35)).fold(P((x0, 34.6), (m, 34.6 + s), (x1, 34)), .34, -.55, 0).fold(P((x0, 36.4), (m, 36.6 + s), (x1, 35.8)), .34, -.55, 0))
    k = dict(s=-3.4, se=-1.6, e=1.2)
    if g.face not in k: return
    x = k[g.face]; t = BACK[g.face] * g.air
    for dx, e, z in ((-.4, (x - 1.7 + w - t, 51.4), -.04), (.6, (x + 1.3 + w * .8 - t * .6, 48.6), .06)):
        f = Form("linen", bias=z, shade=.24, line=.4).tube(P((x + dx, 37.6), (x + dx + (e[0] - x) * .45, 43), e), [.9, 1.2, 1.5], .6).fold(P((x + dx, 38), (e[0] - .1, e[1])), .35, -.5, 0); X, Y = P(e)[0]; f.on &= YY - (XX - px(X, 0)[0]) * .4 <= px(0, Y)[1]; b.lay(f)
    X, Y = P((x, 36.4))[0]; b.lay(Form("linen", bias=.10, line=.42).shape([(X - 1.8, Y - 1.5), (X + 1.5, Y - 1.8), (X + 1.9, Y + 1.2), (X - 1.3, Y + 1.7)], 1.4, .95).fold([(X - .6, Y - 1.4), (X + .4, Y + 1.4)], .3, -.6))
def back(b, g):
    """A blanket roll from the right shoulder to the left hip, the end of its spiral showing over the shoulder."""
    q = [np.array(a) for a in g.chest(*dict(s=((-9, 21.6), (0, 29), (8.4, 36)), se=((-7.6, 21.2), (0, 28.6), (6.6, 34)), e=((-3.8, 21.4), (-6, 28), (-7.4, 34.6)), ne=((6.6, 21.4), (0, 28.6), (-6.4, 35)), n=((8.8, 21.4), (0, 29), (-8.2, 36)))[g.face])]; r = 2.7
    f = Form("trim", bias=-.03, shade=.24).tube([tuple(a) for a in q], [r] * 3); v = q[0] - q[1]; v = v / np.hypot(*v); n = np.array([-v[1], v[0]]); u = q[1] - q[2]; u = u / np.hypot(*u); m = np.array([-u[1], u[0]]); f.fold([tuple(q[0] + n * .8), tuple(q[1] + n * .8), tuple(q[2] + m * .8)], .3, -.5, 0); b.lay(f)
    for c, d_, e in ((q[0] - v * 1.8, n, v), (q[2] + u * 1.6, m, u)): b.lay(Form("leather", line=.34, shade=.14).tube([tuple(c - d_ * r), tuple(c + e * .5), tuple(c + d_ * r)], [.55] * 3))
    c = q[0] + v * 1.5                                      # the rolled end: rings of cloth
    for k, z, s in ((1, .02, .4), (.62, -.24, 0), (.36, .08, 0)): b.lay(Form("linen", bias=z, line=s, shade=0).tube([tuple(c - n * r * .5 * k), tuple(c + n * r * .5 * k)], [r * .62 * k + .1] * 2, .5))
def behind_neck(b, g): b.lay(Form("main", bias=-.28).shape(g.chest((-5.6, 22.6), (0, 21), (5.6, 22.6), (6, 26.4), (-6, 26.4)), 3))
def _palms(b, g):
    """The cloth goes on over the palm; the fingers stay bare."""
    for side in (1, -1):
        l = g.limb[side]; d = l["dir"]; x, y = px(*l["wrist"]); u = (XX - x) * d[0] + (YY - y) * d[1]; k = (b.mat == ID["skin"]) & (np.hypot(XX - x, YY - y) < 6) & (u < 3); b.mat[k] = ID["linen"]; b.L[k] += .06 + l["dim"]
def shoulder(b, g): _palms(b, g)
def top(b, g):
    P = g.chest; f = Form("main", bias=.04, shade=.26)
    if g.face == "s": f.shape(P((-3.9, 22.6, 1), (-2.8, 24.6), (0, 26.6), (2.8, 24.6), (3.9, 22.6, 1), (6.4, 24), (7.4, 26.4), (5.6, 28.4), (2.4, 29.6), (0, 30), (-2.4, 29.6), (-5.6, 28.4), (-7.4, 26.4), (-6.4, 24)), 1.9, 1.0).fold(P((-5.8, 24.4), (-3.4, 27), (0, 28.4), (3.4, 27), (5.8, 24.4)), .45, -.75, 0)
    elif g.face == "se": f.shape(P((-3.8, 22.2, 1), (-1.4, 24.6), (2, 26.4), (4.2, 24.8, 1), (5.8, 25.6), (6, 27.4), (3.4, 29.4), (.4, 29.8), (-3.4, 29), (-7, 27.2), (-7.4, 24.4), (-5.8, 22.6)), 1.9, 1.0).fold(P((-6, 23.8), (-3, 26.8), (1, 28.2), (4.8, 27)), .45, -.75, 0)
    elif g.face == "e": f.shape(P((-3.4, 21.8, 1), (-.8, 24.2), (2.4, 25.6, 1), (4, 26.8), (3, 28.8), (0, 29.4), (-4, 29.8), (-7.2, 28.4), (-8, 25.4), (-6.2, 22.8)), 2.2, 1.0).fold(P((-6.4, 24.4), (-3.4, 27), (0, 27.8), (3, 27.2)), .5, -.75, 0).fold(P((-7.4, 26.4), (-4.6, 28.4), (-1, 28.8)), .4, -.45)
    else:                                                  # from behind it hangs open, a deep pocket of cloth
        k = 1 if g.face == "n" else .9; f.shape(P(*[(x * k, *r) for x, *r in ((-4.4, 22.4, 1), (0, 23.6), (4.4, 22.4, 1), (6.8, 24.4), (7, 27), (4.8, 30.4), (1.6, 33.6), (0, 34.4), (-1.6, 33.6), (-4.8, 30.4), (-7, 27), (-6.8, 24.4))]), 3, 1.0).fold(P((-5.4 * k, 25), (-2.6 * k, 28.4), (0, 29.6), (2.6 * k, 28.4), (5.4 * k, 25)), .55, -.9, 0).fold(P((-3.6 * k, 29), (0, 32), (3.6 * k, 29)), .5, -.5)
    b.lay(f)
