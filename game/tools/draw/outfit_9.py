"""9 Duellist: a close doublet with a skirt of tabs, slashed upper sleeves, gauntlets, boots over the knee, a short cape from the left shoulder, a slim sword at the right hip."""
from keeper import *
mat("o9-boot", "leather", -.12)
def arm(b, g, side):
    l = g.limb[side]; r, dim = l["r"], l["dim"]
    S0, E, Q = np.array(l["shoulder"]), np.array(l["elbow"]), np.array(l["wrist"]); m = lambda t: tuple(S0 + (E - S0) * t)
    b.lay(Form("main", bias=dim).tube([m(.6), l["elbow"], l["wrist"]], [1.9 * r, 1.8 * r, 1.5 * r]).fold([(E[0] - 2, E[1] - .6), (E[0] + .8, E[1] - .2)], .45, -.5)); d = np.array(l["dir"]); b.lay(Form("leather", bias=dim).tube([tuple(Q + d * .4), tuple(Q - d * 2.9)], [1.3 * r, 2.3 * r], .85))
    f = Form("trim", bias=dim + .1, shade=.16).tube([m(-.05), m(.35), m(.74)], [2.3 * r, 3.05 * r, 2.2 * r]); b.lay(f)               # the lining shows between the panes
    v = (E - S0) / np.hypot(*(E - S0)); n = np.array([-v[1], v[0]])
    for t in (-2.1, -.15, 1.8): b.lay(Form("main", bias=dim + .02, line=.3, shade=.05).tube([tuple(S0 + n * t * .55 - v * .8), tuple(S0 + (E - S0) * .35 + n * t * 1.12 * r), tuple(S0 + (E - S0) * .76 + n * t * .7)], [.75, .78, .7]).inside(f))
    b.lay(Form("main", bias=dim, shade=.1).tube([tuple(S0 + (E - S0) * .74 - n * 1.7 * r), tuple(S0 + (E - S0) * .74 + n * 1.7 * r)], [.6, .6]))
def _doublet(b, g, P):
    w = g.sway * .4
    for i, (x0, x1, y) in enumerate(((-6.6, -4.2, 41), (6.6, 4.2, 41), (-4.6, -1.7, 41.8), (4.6, 1.7, 41.8), (-2, .5, 42.4), (2, -.2, 42.4))):
        k = 1 if x1 > x0 else -1; b.lay(Form("main", bias=-.02 if x0 < 0 else -.1, shade=.14).shape(P((x0 * .8, 36, 1), (x1 * .8, 36, 1), (x1 + w, y, 1), ((x0 + x1) / 2 + w, y + .5), (x0 + w, y - .3, 1)), 1.4, .8)); b.lay(Form("trim", line=.2, shade=0, bias=.04).tube(P((x0 + w, y - .5), ((x0 + x1) / 2 + w, y + .2), (x1 + w, y - .3)), [.34] * 3).inside(Form("main").shape(P((x0 * .8, 36, 1), (x1 * .8, 36, 1), (x1 + w, y, 1), ((x0 + x1) / 2 + w, y + .5), (x0 + w, y - .3, 1)), 1)))
    q = Form("main").shape(P((-2.8, 24.6), (2.8, 24.6), (6, 25.8), (7.3, 28), (6.6, 31.5), (5, 36), (2.4, 37.4), (0, 38.2, 1), (-2.4, 37.4), (-5, 36), (-6.6, 31.5), (-7.3, 28), (-6, 25.8)), 5.6, .9).slope(-.05, -.035, (0, 31)).fold(P((-5.6, 33), (-3.4, 34.6)), .45, -.45).fold(P((5.4, 33), (3.4, 34.8)), .45, -.45); b.lay(q)
    for s in (-1, 1): b.lay(Form("trim", line=.2, shade=0, bias=.02 - s * .05).tube(P((s * 5.2, 26.4), (s * 3.2, 31), (s * 1.5, 37)), [.4, .4, .4]))
    t = Form("main").tube(P((0, 26), (0, 38)), [.3, .3]); b.L[t.on & (b.part <= b.n) & (b.mat == ID["main"])] -= .28
    for y in np.arange(27.8, 36, 1.9): X, Y = P((.1, y))[0]; b.dab(X, Y, "ab\nbc", dict(a=("metal", 8), b=("metal", 6), c=("metal", 3)))
def _belt(b, g, P): b.lay(Form("leather", shade=.18).tube(P((-5.4, 37), (-1, 38.4), (5.2, 36.4)), [.72] * 3, .8)); X, Y = P((.4, 37.2))[0]; b.dab(X, Y, "cddb\nd..b\nc..a\nbbaa", dict(a=("metal", 3), b=("metal", 5), c=("metal", 7), d=("metal", 8)))
def _sword(b, g, P):
    x, y = P((-3.6, 37.4))[0]; d = np.array([-.56, .83]); d /= np.hypot(*d); n = np.array([-d[1], d[0]]); q = lambda t, s=0: tuple(np.array([x, y]) + d * t + n * s)
    b.lay(Form("leather", bias=-.08).tube([q(0), q(9), q(18)], [.95, .85, .6])); b.lay(Form("metal", line=.25).tube([q(16.4), q(18.6)], [.75, .45])); b.lay(Form("metal", line=.25).tube([q(-.2), q(1.4)], [1.05, 1.0]))
def _hilt(b, g, P):
    x, y = P((-3.6, 37.4))[0]; d = np.array([-.56, .83]); d /= np.hypot(*d); n = np.array([-d[1], d[0]]); q = lambda t, s=0: tuple(np.array([x, y]) + d * t + n * s)
    b.lay(Form("leather", bias=-.1).tube([q(-.5), q(-4.2)], [.6, .55])); b.lay(Form("metal").tube([q(-4.4), q(-4.9)], [.85, .8])); b.lay(Form("metal", line=.3).tube([q(-.6, -2.4), q(-.2, 0), q(-.6, 2.4)], [.5, .55, .5])); b.lay(Form("metal", line=.2, shade=.08).tube([q(-.6, 2.2), q(-2.4, 2.6), q(-4.3, .6)], [.36, .36, .36]))
def _cape(b, g, P, back):
    a, w = g.air, g.sway
    if back:
        f = Form("trim", bias=-.02).shape(P((1, 25), (6, 25.4), (9.6, 28), (11.8, 35), (13.6 + w * .5 + a, 42.4, 1), (11.4 + w * .6, 43.8), (9 + w * .6, 44.8, 1), (6 + w * .4, 45), (3.4, 44.6, 1), (3, 34)), 4, .9).slope(-.03, -.02, (8, 35)).fold(P((8, 28), (9.4, 36), (10.8 + w * .6, 44)), .7, -.9, 0).fold(P((9.4, 29), (11, 36), (12.4 + w * .6, 43)), .6, .5).fold(P((6, 30), (6.6, 38), (7 + w * .5, 45)), .7, -.7, 0); b.lay(f)
        e = Form("main", line=.2, shade=0).tube(P((13.2 + w * .5 + a, 42), (11.4 + w * .6, 43.4), (9 + w * .6, 44.2), (6 + w * .4, 44.4), (3.4, 44)), [.45] * 5).inside(f); b.lay(e); return
    f = Form("trim", bias=.05, shade=.24).shape(P((1.8, 25.2, 1), (4.4, 24.6), (7.6, 25.6), (9.9, 28.4), (11.2, 32.6), (11.4, 34.6, 1), (9.4, 32.8), (7, 31), (4, 28.6)), 2.8, .9).fold(P((3.6, 26.4), (7, 28.4), (10, 32.6)), .5, -.6).fold(P((5, 25.6), (8.4, 28), (10.8, 32.4)), .5, .4); b.lay(f)
    b.lay(Form("metal", line=.2, shade=.12, bias=-.05).tube(P((2.6, 26.6), (-.8, 28.4), (-4.4, 26.6)), [.34] * 3)); X, Y = P((2.8, 26.5))[0]; b.lay(Form("metal", shade=.16).tube([(X, Y), (X + .1, Y)], [1.1, 1.1])); X, Y = P((-4.4, 26.4))[0]; b.lay(Form("metal", shade=.16).tube([(X, Y), (X + .1, Y)], [.8, .8]))
def _collar(b, g, P, back):
    if back: b.lay(Form("main", bias=-.3).shape(P((-3.4, 21.4), (3.4, 21.4), (3.6, 26, 1), (-3.6, 26, 1)), 2)); return
    for s, k in ((-1, .04), (1, -.06)): b.lay(Form("main", bias=k, line=.32).shape(P((s * 3.6, 21.8, 1), (s * 1.9, 23.8), (s * .5, 25.4, 1), (s * .4, 27, 1), (s * 2.8, 26.4), (s * 4, 24.8)), 1.1)); b.lay(Form("trim", bias=.16 + k, line=.2, shade=0).tube(P((s * 3.6, 21.7), (s * 1.9, 23.7), (s * .5, 25.3)), [.42] * 3))
GLOVES = "leather"
def leg(b, g, side):
    l = g.leg[side]; r, dim = l["r"], l["dim"]; K, A = np.array(l["knee"]), np.array(l["ankle"]); v = (A - K) / max(np.hypot(*(A - K)), .01)
    trousers(b, g, side, "trim"); boot(b, g, side, "o9-boot", .02, None); c = K - v * .5
    b.lay(Form("o9-boot", bias=dim + .08, shade=.22).tube([tuple(c + v * 1.4), tuple(c - v * 1.4)], [2.2 * r, 2.95 * r], .8))                # the cuff over the knee, wider at the top
def back(b, g): _cape(b, g, g.chest, True)
def skirt(b, g): _sword(b, g, g.hips)
def behind_neck(b, g): _collar(b, g, g.chest, True)
def torso(b, g): _doublet(b, g, g.chest)
def belt(b, g): _belt(b, g, g.hips); _hilt(b, g, g.hips)
def shoulder(b, g): _cape(b, g, g.chest, False)
def top(b, g): _collar(b, g, g.chest, False)
