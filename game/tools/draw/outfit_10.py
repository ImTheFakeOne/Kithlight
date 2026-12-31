"""10 Pilgrim: a tunic wrapped over itself, wide sleeves to the elbow, bound forearms and shins, a broad sash with long ends, loose trousers, the hood down, a bedroll slung across the back."""
from keeper import *
def _bind(b, on, k=.2, slant=1):
    """Turns of cloth: a dark edge every few pixels, slanting."""
    q = on & (b.part == b.n); b.L[q & ((2 * YY + slant * XX) % 8 < 2)] -= k
def arm(b, g, side):
    l = g.limb[side]; r, dim = l["r"], l["dim"]
    S0, E, Q = np.array(l["shoulder"]), np.array(l["elbow"]), np.array(l["wrist"]); d = np.array(l["dir"]) / max(np.hypot(*l["dir"]), .1)
    s = Form("trim", bias=dim + .1).tube([l["elbow"], l["wrist"]], [1.75 * r, 1.45 * r]); b.lay(s); _bind(b, s.on, slant=side)
    f = Form("main", bias=dim).tube([l["shoulder"], tuple((S0 + E) / 2), tuple(E + d * 1.3)], [2.6 * r, 2.95 * r, 3.5 * r]); f.fold([(S0[0] - .4, S0[1] + 1.4), tuple((S0 + E) / 2 + (-.7, 0)), (E[0] - 1.3, E[1] + 2)], .6, -.6, 0).fold([(S0[0] + .8, S0[1] + 2), (E[0] + 1, E[1] + 1.6)], .6, .5); b.lay(f)
    n = np.array([-d[1], d[0]]); c = E + d * 3.7; q = Form("trim", line=.2, shade=0, bias=dim).tube([tuple(c - n * 3.4), tuple(c + d * .8), tuple(c + n * 3.4)], [.6] * 3).inside(f); b.lay(q)
def _tunic(b, g, P, under=False):
    a, w, ph = g.air, g.sway * .8, g.ph; l, r = max(0, -ph), max(0, ph); H = 48.4
    if under: b.lay(Form("main", shade=0, bias=-.36).shape(P((-5, 38, 1), (5, 38, 1), (6 + w, H - 1.6, 1), (-6 + w, H - 1.6, 1)), 3, .4)); return
    q = Form("main", bias=-.04).shape(P((-2, 37, 1), (6.4, 37, 1), (7.1, 42), (7.8 + w, H - 1.8 + r, 1), (4, H - .6 + r), (0, H - 1 + r, 1)), 3.4, .9).slope(-.03, -.035, (3, 42)).fold(P((3.6, 38), (4.2, 43), (4.8 + w, H)), .7, -.9, 0).fold(P((5.4, 38), (6.2, 43), (6.8 + w, H)), .6, .45); b.lay(q); b.lay(Form("trim", line=.2, shade=0, bias=-.05).tube(P((0, H - 1.7 + r), (4, H - 1.3 + r), (7.6 + w, H - 2.6 + r)), [.55] * 3).inside(q))
    q = Form("main").shape(P((-6.4, 37, 1), (3.4, 37, 1), (3, 41), (1.4 + w * .5, H - 1 + l, 1), (-1 + w * .6, H + 1 + l * .8), (-4.4 + w, H + 1.2 + l), (-7.8 + w, H - .8 + l, 1), (-7.1, 42)), 3.6, .95).slope(-.03, -.035, (-3, 42)); q.fold(P((-4.2, 38), (-4.9, 43), (-5.6 + w, H + 1)), .75, -.95, 0).fold(P((-2.6, 38), (-3, 43), (-3.4 + w, H + 1)), .7, .6).fold(P((-.4, 38), (-1, 43), (-1.6 + w * .6, H + 1)), .7, -.8, 0); b.lay(q)
    b.lay(Form("trim", line=.2, shade=0, bias=-.02).tube(P((3, 38), (2.6, 42), (1.1 + w * .5, H - 1 + l), (-1 + w * .6, H + .4 + l * .8), (-4.4 + w, H + .5 + l), (-7.6 + w, H - 1.6 + l)), [.5, .5, .55, .55, .55, .55]).inside(q))
    q = Form("main").shape(P((-3, 24.8), (3, 24.8), (6, 25.8), (7.4, 28.4), (6.8, 32), (6.2, 36.8, 1), (-6.2, 36.8, 1), (-6.8, 32), (-7.4, 28.4), (-6, 25.8)), 5.6, .85).slope(-.05, -.035, (0, 30)); b.lay(q)
    q = Form("main", bias=.02, line=.36, shade=.2).shape(P((-3.6, 24.4), (-1.6, 25.4), (1.6, 29.6), (5.2, 34.6, 1), (4, 37, 1), (-6, 37, 1), (-6.7, 31), (-7.2, 28), (-5.8, 25.4)), 4.2, .85).slope(-.05, -.035, (-2, 30)).fold(P((-3.4, 27), (-1, 31), (2.4, 35.4)), .55, -.6).fold(P((-5.2, 28.6), (-3.4, 32), (-.6, 35.4)), .55, -.55).fold(P((-4.4, 27.6), (-2.2, 31.4), (.8, 35.4)), .5, .4); b.lay(q)
    b.lay(Form("trim", line=.25, shade=.1, bias=.02).tube(P((-2.6, 24.6), (-.6, 27), (1.7, 30), (5.2, 34.8)), [.85, .8, .75, .7], .7))
def _sash(b, g, P):
    w = g.sway; f = Form("trim", bias=.04, shade=.24).shape(P((-6.4, 32.6, 1), (0, 33.4), (6.3, 32.4, 1), (6.6, 38, 1), (0, 39), (-6.6, 38.4, 1)), 2, .9).slope(-.04, 0, (0, 35)).fold(P((-6.6, 34.4), (0, 35), (6.4, 33.8)), .32, -.5, 0).fold(P((-6.6, 36), (-1, 37), (6.4, 36)), .32, -.5, 0); b.lay(f)
    for (x, y), e, k in (((-3.6, 38), (-5.2 + w, 51), -.02), ((-2.6, 38), (-1.8 + w * .8, 48.6), .05)):
        t = Form("trim", bias=k, shade=.2).tube(P((x, y), (x + (e[0] - x) * .4 + .3, 43), e), [1, 1.35, 1.75], .6).fold(P((x, y), (e[0] - .2, e[1])), .35, -.5, 0); X, Y = P(e)[0]; t.on &= YY - (XX - px(X, 0)[0]) * .35 <= px(0, Y)[1]; b.lay(t)
    X, Y = P((-3.2, 36.4))[0]; b.lay(Form("trim", bias=.08).shape([(X - 1.9, Y - 1.4), (X + 1.6, Y - 1.7), (X + 2, Y + 1.2), (X - 1.4, Y + 1.7)], 1.4, .95).fold([(X - .6, Y - 1.4), (X + .4, Y + 1.4)], .3, -.5))
def _roll(b, g, P):
    """A blanket roll across the back from the right shoulder to the left hip; both ends show."""
    q = [P(a)[0] for a in ((-9.4, 21.4), (0, 29), (9, 36.6))]; f = Form("main", bias=-.12).tube(q, [2.9] * 3); b.lay(f)
    v = np.array(q[0]) - np.array(q[1]); v = v / np.hypot(*v); n = np.array([-v[1], v[0]]); e = np.array(q[0]) + v * 1.7
    for r, k in ((2.75, -.02), (1.9, -.2), (1.2, .02)): b.lay(Form("trim", bias=k, line=.3, shade=0).tube([tuple(e - n * r * .35), tuple(e + n * r * .35)], [r * .72, r * .72]))
    for t in (-1.6,): c = np.array(q[0]) + v * t; b.lay(Form("leather", line=.25, shade=.1).tube([tuple(c - n * 2.9), tuple(c + v * .5), tuple(c + n * 2.9)], [.5] * 3))
def _strap(b, g, P): b.lay(Form("leather", line=.34, shade=.16).tube(P((-6.4, 25.4), (-1, 29.4), (6.2, 34.6)), [.75] * 3, .8)); X, Y = P((-1.6, 28.4))[0]; b.dab(X, Y, "cdb.\nd..b\nc..a\n.bba", dict(a=("metal", 3), b=("metal", 5), c=("metal", 7), d=("metal", 8)))
def _hood(b, g, P, back):
    if back: b.lay(Form("main", bias=-.26).shape(P((-6, 22.4), (0, 20.4), (6, 22.4), (6.4, 26.4), (-6.4, 26.4)), 3)); return
    f = Form("main", bias=.04, shade=.24).shape(P((-4, 22.2, 1), (-2.8, 24.4), (0, 26.4), (2.8, 24.4), (4, 22.2, 1), (6.6, 23.8), (7.6, 26.4), (5.6, 28.4), (2.4, 29.6), (0, 30), (-2.4, 29.6), (-5.6, 28.4), (-7.6, 26.4), (-6.6, 23.8)), 1.9, 1.0).fold(P((-5.8, 24), (-3.4, 27), (0, 28.4), (3.4, 27), (5.8, 24)), .45, -.75, 0); b.lay(f)
def leg(b, g, side):
    l = g.leg[side]; r, dim, mid = l["r"], l["dim"], l["shin"]; H, K = np.array(l["hip"]), np.array(l["knee"]); boot(b, g, side, "boot", .7, None)
    s = Form("trim", bias=dim + .1).tube([mid(.25), mid(.6), mid(.94)], [2.0 * r, 1.85 * r, 1.5 * r]); b.lay(s); _bind(b, s.on, slant=side)
    b.lay(Form("trousers", bias=dim + .04).tube([l["hip"], tuple((H + K) / 2), l["knee"], mid(.32)], [3.1 * r, 3.3 * r, 3.2 * r, 2.2 * r]).fold([(K[0] - 1.4, K[1] - 3), (K[0] - .6, K[1] + 1.4)], .5, -.55).fold([(K[0] + 1.4, K[1] - 2.4), (K[0] + .6, K[1] + 1.6)], .5, -.55))
    q = np.array(mid(.4)); b.lay(Form("leather", line=.25, shade=.1).tube([tuple(q - (1.9 * r, 0)), tuple(q + (1.9 * r, .1))], [.42, .42]))
def _palms(b, g):
    """The cloth goes on over the palm; the fingers stay bare."""
    for side in (1, -1): l = g.limb[side]; x, y = px(l["wrist"][0] + l["dir"][0] * .8, l["wrist"][1] + l["dir"][1] * .8); k = (b.mat == ID["skin"]) & (np.hypot(XX - x, YY - y) < 3.1); b.mat[k] = ID["trim"]; b.L[k] += .06
def back(b, g): _roll(b, g, g.chest)
def under(b, g):
    if g.face in ("s", "se", "e"): _tunic(b, g, g.hips, True)
def skirt(b, g): _tunic(b, g, g.hips)
def behind_neck(b, g): _hood(b, g, g.chest, True)
def torso(b, g): _strap(b, g, g.chest)
def belt(b, g): _sash(b, g, g.hips)
def shoulder(b, g): _palms(b, g)
def top(b, g): _hood(b, g, g.chest, False)
