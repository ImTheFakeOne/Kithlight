"""Olwen Batch, the baker: forty-five, strong arms, not one wasted step. Orange headwrap knotted on top, oat dress, a long pale apron, sleeves pushed up, flour to the elbows,
the morning's loaves in a basket on her left hip."""
from townsfolk import *
SEX = "f"; BODY = dict(sh=1.0, ch=1.04, wa=1.0, hi=1.16, he=1.12, dep=1.16, arm=1.06, leg=1.08, up=1.5, feet=1.05, neck=.98, bust=1.15)
INK = dict(skin=tones("200e14 4a2420 80452e b5723f e0a45c fbd68e"), hair=tones("0c080c 1e1418 38262a 5a4244 8a7070"), eyes=tones("0a0708 201310 402618 6e4828 a47c48"), main=tones("1a1214 44302a 7a5a40 ab8658 d6b57e f2dcae"))
cloth("orange", "240e10 5c2416 a04a1c d87e2c f4b456 fde4a0"); cloth("apron", "241e26 5a4c4c 97836e cbb48c f0dfb4 fef6da", -.02); cloth("bread", "241010 5e3018 9e5c26 cf8f3e efc674 fdeab4"); mat("dress", "main", -.12); mat("wicker", "leather", .02)
DABS = dict(h=("hair", 1), H=("hair", 2), i=("eyes", 5))
FACE = dict(fs="""
..hhh.....hhh..
.hhhhh...hhhhh.
...-=-.+.-=-...
.kkkkk...kkkkk.
..kigW.+.Wigk..
...ig-.+.-ig...
...--..+..--...
.......+*......
......-*n-.....
...............
....nmmmmmn....
.....-lll-.....
......-n-......
.......+.......""")
def pose(p, m):
    """Planted and even; the basket stays level, the free arm barely moves."""
    w = m["sh"]; u = m["up"]; hip = (2.6, 9.4, 25.6 + u)
    if p.anim == "walk": stride(p, m, .74, .75, .5, 1.1); p.sway *= .6; p.hands[1] = (hip[0], hip[1], hip[2] - p.bob * .7)
    else:
        p.lean = -.5; p.legs = {1: (2.2, 4.0, 2.6, 0), -1: (-.8, -3.4, 2.6, 0)}; p.hands[1] = (hip[0], hip[1], hip[2] + p.breath * .4)
        if p.anim == "talk": p.hands[-1] = [(5, -8.8 * w, 24 + u), (6.4, -9.6 * w, 26 + u)][p.k]
def leg(b, g, side): below(b, g, 51, lambda: (trousers(b, g, side, "trousers"), boot(b, g, side, "boot", .5, None)))
def under(b, g): inside(b, g, "dress", 53, 2)
def skirt(b, g): b.lay(bell("dress", g, 53.4, 2.9, [(.08, .9, .55), (.24, .85, -.8), (.4, .8, .45), (.66, .85, -.8), (.88, .9, .5)], step=2.8, bias=.03, full=3)[0])
def torso(b, g): b.lay(bodice("dress", g))
def belt(b, g):
    """The apron: bib, skirt, strings tied behind."""
    P = g.hips; w = g.sway * .4; F = g.face; x0, x1 = WAIST[F]
    if F in ("s", "se", "e"):
        f = Form("apron", shade=.2).shape(panel(g, [(28.4, 3.4, 6.4), (32, 3.7, 6.2), (36, 4.9, 5.7), (43, 5.8, 7.0), (51.4, 6.3, 8.2)]), 2.2, .7).slope(-.03, -.02, (0, 40))
        for t, d in ((-.5, -.55), (-.1, .5), (.35, -.6)): f.fold([P((wrap(t, 5.5, F), 38))[0], P((wrap(t * 1.05, 8, F) + w, 51.4))[0]], .7, d, 0)
        b.lay(f); b.lay(Form("apron", bias=-.10, line=.26, shade=.12).tube(P((x0, 36.4), ((x0 + x1) / 2, 36.9), (x1, 36.4)), [.62] * 3, .8)); q = P((wrap(.32, 6.6, F), 41.6), (wrap(.85, 7, F), 41.4)); b.lay(Form("apron", bias=-.06, line=.24, shade=0).tube(q, [.3, .3]))
        for t in (-.52, .52):                              # the straps over the shoulders
            if F == "e" and t < 0: continue
            b.lay(Form("apron", bias=-.03 - .08 * (t > 0), line=.3, shade=.14).tube(P((wrap(t, 6.4, F), 29), (wrap(t * 1.02, 6, F) - .3 * (F != "s"), 25.4)), [.62, .6], .7))
    else:
        k = 1 if F == "n" else .9
        for s in (-1, 1): b.lay(Form("apron", bias=-.05, line=.3, shade=.14).tube(P((s * 3.8 * k, 25.4), (s * .6, 31), (-s * 2.4 * k, 36)), [.6] * 3, .7))
        b.lay(Form("apron", bias=-.06, line=.28, shade=.14).tube(P((x0, 36.4), (0, 36.7), (x1, 36.4)), [.65] * 3, .8))
        for s, l in ((-1, 44.5), (1, 43)): b.lay(Form("apron", line=.3, shade=.14).tube(P((0, 36.8), (s * 1.6, 40), (s * 2 + w, l)), [.6, .75, .8], .6)); b.lay(Form("apron", bias=.05, line=.34, shade=.1).tube(P((0, 36.6), (s * 2.2, 35.6), (s * 2.4, 37.4), (0, 36.9)), [.5, .6, .6, .5], .7))
def arm(b, g, side):
    forearm(b, g, side, 0); l = g.limb[side]; r = l["r"]; k = b.mat == ID["skin"]; A, E = l["shoulder"], l["elbow"]; f = Form("dress", bias=l["dim"] + .03).tube([A, ((A[0] + E[0]) / 2, (A[1] + E[1]) / 2), (E[0], E[1] - .2)], [2.55 * r, 2.6 * r, 2.4 * r]).fold([(A[0] - 1, A[1] + 1.6), (E[0] - .4, E[1] - 1.6)], .6, .4); b.lay(f)
    v = np.array([E[0] - A[0], E[1] - A[1]]); v = v / max(np.hypot(*v), .1); n = np.array([-v[1], v[0]]); b.lay(Form("dress", bias=l["dim"] + .10, shade=.18).tube([tuple(np.array(E) - n * 1.5 * r), tuple(np.array(E) + n * 1.5 * r)], [.95, .95]))
def _basket(b, g):
    u = g.m["up"]; x, y = g.at(1.2, 11.2 * max(g.m["sh"], 1), 24.6 + u - g.p.bob + g.p.breath * .4); k = dict(s=1, se=.95, e=1, ne=.95, n=1)[g.face]
    for dx, dy, r in ((-1.9, -2.2, 1.7), (1.9, -2.1, 1.6), (.1, -2.9, 1.9)): b.lay(Form("bread", line=.4, shade=.16).shape([(x + dx * k - r * 1.1, y + dy + .3), (x + dx * k - r * .5, y + dy - r * .7), (x + dx * k + r * .6, y + dy - r * .7), (x + dx * k + r * 1.1, y + dy + .3), (x + dx * k, y + dy + r)], 1.6, .95)); b.dab(x + dx * k, y + dy - .5, "=.=\n.=.", {}, on="bread")
    f = Form("wicker", line=.42, shade=.22).shape([(x - 4.4 * k, y - 1.8, 1), (x + 4.4 * k, y - 1.8, 1), (x + 3.7 * k, y + 2.6), (x + 2.6 * k, y + 3.4, 1), (x - 2.6 * k, y + 3.4, 1), (x - 3.7 * k, y + 2.6)], 2.2, .9); b.lay(f); q = f.on & (((XX // 2 + YY // 2) % 2) == 0) & (b.part == b.n); b.L[q] -= .13
    b.lay(Form("wicker", bias=.08, line=.3, shade=.1).tube([(x - 4.5 * k, y - 1.7), (x, y - 1.3), (x + 4.5 * k, y - 1.7)], [.6] * 3))
def hand(b, g, side):
    if side == 1:
        if g.face in ("s", "se"): _basket(b, g); arm(b, g, 1) if g.face == "s" else None
        elif g.face in ("ne", "n"): _basket(b, g)
        else: _basket(b, g); return
        keeper.hand(b, g, 1)
    else: keeper.hand(b, g, side)
def shoulder(b, g):
    """Flour, to the elbows."""
    for s in (1, -1):
        l = g.limb[s]; d = l["dir"]; x, y = px(*l["mid"](.55)); u_ = (XX - x) * d[0] + (YY - y) * d[1]; k = (b.mat == ID["skin"]) & (np.hypot(XX - x, YY - y) < 9) & (u_ > -1) & (b.part > 3); b.L[k] += .13
def top(b, g):
    P = g.chest; q = dict(s=((-4, 25.2), (-2, 26.8), (0, 27.3), (2, 26.8), (4, 25.2)), se=((-3, 25), (0, 26.8), (2.4, 27.2), (4.6, 25.6)), e=((-3, 24.8), (0, 26.2), (3.4, 26.6)), ne=((-3.6, 25), (0, 25.5), (3.6, 25)), n=((-3.8, 25), (0, 25.6), (3.8, 25)))[g.face]; b.lay(Form("dress", bias=.10, line=.3, shade=.12).tube(P(*q), [.6] * len(q)))
def hair(b, g, layer):
    """Only what the wrap leaves: a little at the temple and the nape."""
    if layer == "under": return
    P = g.head
    for x, y, r in dict(s=((-4.6, 17, .7), (4.6, 17, .7)), se=((-2.7, 17, .9), (-4.6, 19, 1.2)), e=((-1.2, 17, .9), (-3.6, 19.4, 1.5)), ne=((1.6, 17, .8), (-1.6, 20, 1.6)), n=((-2, 20, 1.4), (2, 20, 1.4)))[g.face]: b.lay(Form("hair", line=.2, shade=.08).tube(P((x, y - 1.6), (x, y + 1)), [r, r * .7]))
def hat(b, g):
    """The headwrap: bands crossing over the brow, two ends knotted upright."""
    P, F = g.head, g.face; m = dict(s=0, se=1.8, e=3.4, ne=-9, n=-9)[F]
    b.lay(Form("orange", line=.42, shade=.22).shape(P(*dict(s=[(-5.3, 15.6, 1), (-5.9, 12.6), (-4.4, 9.4), (0, 8.2), (4.4, 9.4), (5.9, 12.6), (5.3, 15.6, 1), (2.8, 14.2), (0, 13.9), (-2.8, 14.2)], se=[(-5.6, 18, 1), (-6.4, 13.6), (-4.8, 9.8), (-.6, 8.2), (3.8, 9.2), (5.5, 12), (5, 14, 1), (1.8, 14.2), (-1.8, 15.6), (-3.6, 17.4)],
        e=[(-4.8, 18.6, 1), (-6.6, 15.6), (-6, 11), (-2.4, 8.4), (2.2, 8.8), (4.6, 11.6), (4.5, 13.8, 1), (1.4, 14.6), (-1.4, 16.4), (-2.8, 18.2)], ne=[(-4.6, 18.8, 1), (-6.2, 15), (-5.4, 10.6), (-1.4, 8.3), (3, 9.2), (5, 12.2), (4.8, 14.8, 1), (2, 16.2), (-1, 18.4)], n=[(-4.2, 18.6), (-5.8, 15), (-5.2, 10.8), (0, 8.2), (5.2, 10.8), (5.8, 15), (4.2, 18.6), (0, 19.8)])[F]), 3.6, .95).fold(P((-5, 11.6), (0, 11.2 if F != "n" else 13), (5, 11.6)), .5, -.6).fold(P((-4.6, 10.2), (0, 9.6), (4.6, 10.2)), .4, -.4))
    if F in ("s", "se", "e"):
        c = dict(s=((-5.4, 14.8), (-1, 12.6), (3, 10.2)), se=((-5.6, 16), (0, 12.8), (3.8, 10.2)), e=((-4.6, 16.4), (0, 13), (3.6, 10.8)))[F]; d = dict(s=((5.4, 14.8), (1, 12.6), (-3, 10.2)), se=((5, 13.2), (3.2, 11.6), (.6, 9.8)), e=((4.4, 13), (3.6, 11.6), (2, 10)))[F]
        for q, k in ((d, -.08), (c, .03)): b.lay(Form("orange", bias=k, line=.4, shade=.16).tube(P(*q), [1.15, 1.35, 1.0], .85))
        for s, k in ((1, -.08), (-1, .04)): b.lay(Form("orange", bias=k, line=.42, shade=.14).shape(P((m, 11), (m + s * .8, 8.6), (m + s * 3, 5.8), (m + s * 3.4, 6.8, 1), (m + s * 2.4, 9.4), (m + s * .9, 11.4)), 1.2, .95))
        X, Y = P((m, 10.4))[0]; b.lay(Form("orange", bias=.06, line=.42, shade=.14).tube([(X - .5, Y), (X + .5, Y)], [1.3, 1.3]))
    else:
        for q, k in ((((-5.4, 13), (0, 15.4), (5.2, 17)), .02), (((5.2, 12.6), (0, 12.6), (-5, 17)), -.06)): b.lay(Form("orange", bias=k, line=.4, shade=.16).tube(P(*q), [1.1, 1.3, 1.0], .85))
    for x, y in dict(s=((-4.9, 21.4), (4.9, 21.4)), se=((-3, 21.6),), e=((-1.1, 21.6),), ne=((1.2, 21.6),), n=())[F]: b.dab(*P((x, y))[0], "a\nb\nb", GEM)
