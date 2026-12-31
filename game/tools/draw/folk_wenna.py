"""Wenna Marl, who sells pans and keeps kith and walks everywhere: about forty, sun-dark, broad and strong, a little bent under her load. Teal coat, a thick yellow scarf,
sleeves rolled, a red rug rolled across her pack, pans that knock as she goes; a dark plait over the left shoulder, a beaded band on the brow."""
from townsfolk import *
import hair as hairs
from strands import lay
SEX = "f"; BODY = dict(sh=.95, ch=.98, wa=.94, hi=1.12, he=1.08, dep=1.08, arm=.98, leg=1.06, up=.2, feet=1.05, neck=.85, bust=.9)
zone("wool", *"2a1718 45281b 66411f 8a5e24 ad7b2c c99738 deb351 eece78 fae8ae".split()); zone("rug", *"1c0a12 33111a 501a21 702729 8f3a32 ab5240 c57054 db9270 efb996".split()); mat("wool-y", "wool", -.05); mat("rug", "rug", -.06); mat("breeches", "trim", -.20)
INK = dict(skin="26141a 3d2022 583029 744333 935a40 b0724e c78d62 dcaa7c f0ca9c", hair="0c0810 140f18 1d1620 281f2a 342935 423541 52434d 68575e 86737a", main="0a1618 0f2226 163236 1e4547 295a57 3a716a 548a7d 78a592 a3c4aa",
 eyes="0b0709 1a0f10 2e1b15 48291a 643c23 825430 a27042 c08f5c dcb486")
DABS = dict(h=("hair", 1), H=("hair", 2), i=("eyes", 5))
FACE = dict(fs="""
..hhh.....hhh..
.hhhhh...hh.hh.
...=-=.+.=-=...
.kkkkk...kkkkk.
..WigW.+.WigW..
...ig-.+.-ig...
.+.--..+..--...
.++....+*-.....
......-*n-.....
.....-.........
....nnmmmm-....
.....-lll-.....
......-n-......
.......+.......""", fse="""
..hhhh...hhh..
..h.hhh.-..hh.
..-=-=..+.=-..
...kkkk..kkk..
...wigW+.wig..
...-ig-+.+ig..
..+.--..+.....
..++....+*....
.......-+n....
......-.......
......nmmmm...
.-.....Lll-...
........--....
.......++.....""", fe="""
.....hhhh....
....hhh.hh...
......-=-....
....kkkkk....
......Wig....
......-ig....
....+.--..+..
....++...-+..
.........n...
.......-.....
.......nmm...
........ll...
........--...
.............""")
def pose(p, m):
    """Short, sure steps under a load; one hand always on the strap."""
    w = m["sh"]; u = m["up"]; p.tilt = 1.1; strap = (4.4, -5.6 * w, 28.8 + u)
    if p.anim == "walk": stride(p, m, .84, .85, .8, 1.15); p.hands[-1] = (strap[0], strap[1], strap[2] - p.bob * .8)
    else:
        p.legs = {1: (2.6, 4.3, 2.6, 0), -1: (-1, -3.2, 2.6, 0)}; p.hands[-1] = (*strap[:2], strap[2] + p.breath * .4)
        if p.anim == "talk": p.hands[1] = [(5.5, 9 * w, 24 + u), (7, 10.2 * w, 25.6 + u)][p.k]
def hand(b, g, side): grip(b, g, -1) if side == -1 else keeper.hand(b, g, 1)
def leg(b, g, side): trousers(b, g, side, "breeches"); boot(b, g, side, "boot", .46, "leather")
def arm(b, g, side):
    forearm(b, g, side); sleeve(b, g, side, "main", 1.1, .10); l = g.limb[side]; q = np.array(l["mid"](.16)); d = np.array(l["dir"]); r = l["r"]; n = np.array([-d[1], d[0]]); b.lay(Form("main", bias=l["dim"] + .08, shade=.16).tube([tuple(q - n * 1.4 * r), tuple(q + n * 1.4 * r)], [.95, .95]))       # the roll of the sleeve
def _pan(b, x, y, r, turn, wide=1.):
    """A frying pan hung by its handle: seen flat, or on edge as it turns."""
    b.lay(Form("iron", line=.4, bias=.06).tube([(x - turn * 2.2, y - r - 3.6), (x - turn * .4, y - r + .4)], [.5, .62])); O = lambda k: [(x + r * wide * k * np.cos(a), y + r * k * np.sin(a)) for a in np.linspace(0, 2 * np.pi, 10, endpoint=False)]; b.lay(Form("metal", line=.42, bias=-.06, shade=.2).shape(O(1), 1.1, .9))
    if wide > .5: b.lay(Form("iron", bias=-.04, line=.2, shade=0).shape(O(.72), 2, .3))
def back(b, g):
    """What she carries, placed in the round: pack, rug and pans."""
    u = g.m["up"]; at = lambda f, s, h: g.at(f + g.p.tilt * .8 * (h > 25), s, h + u - g.p.bob); t = g.sway * .5; F = g.face; dim = dict(s=-.12, se=-.06).get(F, 0); pans = [(-6, -8.6, 21.5, 3.1), (-6, 8.8, 23, 2.5)][:2 if F in "sn" else 1]
    def hang():
        for f, s, h, r in pans: x, y = at(f, s, h); _pan(b, x + t, y, r, t, dict(s=1, n=1, se=.8, ne=.8, e=.42)[F])
    if F not in ("n", "ne"): hang()
    pts = [at(-3, 0, 34), at(-8, 0, 33.6), at(-9.2, 0, 27), at(-8.6, 0, 20.4), at(-3.4, 0, 20)] if F == "e" else [at(-6, s * 5.4, h) for s, h in ((-1, 34), (1, 34), (1.16, 27), (1.05, 20.2), (-1.05, 20.2), (-1.16, 27))]
    b.lay(Form("leather", bias=dim - .04).shape(pts, 3.4, .95).slope(-.03, -.03, at(-6, 0, 27)))                                        # the pack: hide over a frame
    if F in ("n", "ne"): b.lay(Form("leather", bias=.04, shade=.2).shape([at(-7, s * 5.4, h) for s, h in ((-1, 34), (1, 34), (1.1, 28.4), (0, 26.2), (-1.1, 28.4))], 1.8, .9)); x, y = at(-7, 0, 27); b.lay(Form("jerkin", line=.3).tube([(x, y - 3), (x, y + 2.4)], [.55, .55])); b.dab(x, y + .4, "bab\na.b\ncbc", GEM)
    if F == "e": b.lay(Form("jerkin", line=.3).tube([at(-3.4, 0, 28.4), at(-9.2, 0, 28)], [.5, .5]))
    e0, e1 = at(-6.4, -10.8 if F != "e" else -5, 33.4), at(-6.4, 10.8 if F != "e" else 0, 33.4); r = 3.0; f = Form("rug", bias=dim * .6, shade=.24).tube([e0, ((e0[0] + e1[0]) / 2, (e0[1] + e1[1]) / 2), e1], [r, r, r], .9); b.lay(f); v = np.array(e1) - np.array(e0); l = np.hypot(*v); v = v / max(l, .1); n = np.array([-v[1], v[0]])
    if F != "e":
        for k in (.17, .30, .70, .83): c = np.array(e0) + v * l * k; b.lay(Form("wool-y" if k in (.17, .83) else "jerkin", line=.3, shade=.08, bias=dim).tube([tuple(c - n * 3 - v * .2), tuple(c + v * .5), tuple(c + n * 3 - v * .2)], [.5] * 3).inside(f))
    if F in ("se", "e", "ne"):                             # the near end: its spiral
        c = np.array(e0); w = dict(se=.62, ne=.62, e=1.)[F]; b.lay(Form("rug", bias=.08, line=.4, shade=0).shape([(c[0] + r * w * np.cos(a), c[1] + r * np.sin(a)) for a in np.linspace(0, 2 * np.pi, 10, endpoint=False)], .8, .7)); s = Form("rug").tube([(c[0] + w * r * .78 * (1 - a / 15) * np.cos(a), c[1] + r * .78 * (1 - a / 15) * np.sin(a)) for a in np.linspace(.3, 3.4 * np.pi, 26)], [.24] * 26); b.L[s.on] -= .26
    if F in ("n", "ne"): hang()
def under(b, g): inside(b, g, "main", 46.6, 1.6)
def skirt(b, g):
    f, at = bell("main", g, 47.4, 2.0, [(.1, .8, .5), (.27, .8, -.8), (.44, .8, .5), (.7, .8, -.8), (.9, .7, .45)], dict(s=.5, n=.5).get(g.face), step=2.0); b.lay(f)
    for a, c in ((0, .48), (.53, 1)): b.lay(Form("wool-y", line=.22, shade=0, bias=-.12).tube([at(a, .8), at((a + c) / 2, 1.1), at(c, .8)], [.45] * 3).inside(f))
def torso(b, g): b.lay(bodice("main", g))
def belt(b, g):
    P = g.hips; x0, x1 = WAIST[g.face]; m = (x0 + x1) / 2; s = .5 if g.face in ("s", "se") else .1; b.lay(Form("leather", bias=-.04, shade=.2).shape(P((x0 - .2, 35.2, 1), (m, 35.3 + s), (x1 + .2, 35.2, 1), (x1 + .2, 37.6, 1), (m, 37.7 + s), (x0 - .2, 37.6, 1)), 1, .8).slope(-.05, 0))
    if g.face in ("s", "se"): X, Y = P((dict(s=0, se=2.8)[g.face], 35.6))[0]; b.dab(X, Y, "abbb\nb..b\nb..c\nbbcc", GEM)
def gear(b, g):
    """The straps of the pack, a buckle on the right one."""
    P = g.chest; q = dict(s=(((-4.4, 25), (-4.9, 30), (-5.6, 34.4)), ((4.4, 25), (4.9, 30), (5.6, 34.4))), se=(((-1.4, 25), (-2.4, 30), (-4.2, 34.4)), ((5, 25.8), (5.6, 30), (5.6, 34))), e=(((-.4, 25), (.8, 29.6), (-1.4, 34.6)),))
    for i, a in enumerate(q.get(g.face, ())): b.lay(Form("leather", line=.38, shade=.18, bias=-.10 * i).tube(P(*a), [.95, .95, .9], .75))
    if g.face in ("s", "se"): X, Y = P(dict(s=(-5.2, 33), se=(-3.4, 33))[g.face])[0]; b.dab(X, Y - 1, "abbb\nb..c\nb.bc\nbbcc", GEM)
def top(b, g):
    """The scarf: a long one, wound three times."""
    P = g.chest; F = g.face; k = 1 if F in "sn" else .92
    if F == "s": S_ = [(-3.8, 21.8, 1), (-2.4, 23.6), (0, 24.8), (2.4, 23.6), (3.8, 21.8, 1), (5.6, 23), (6, 25.6), (4.2, 28), (0, 29.4), (-4.2, 28), (-6, 25.6), (-5.6, 23)]; fo = [((-5, 23.2), (-2.6, 25.6), (0, 26.4), (2.6, 25.6), (5, 23.2)), ((-5.6, 25.2), (-2.8, 27.2), (0, 28), (2.8, 27.2), (5.6, 25.2))]
    elif F == "se": S_ = [(-3.6, 21.4, 1), (-1.2, 23.4), (1.8, 24.8), (4, 23.4, 1), (5.2, 24), (5.4, 26.4), (3, 28.8), (0, 29), (-3.6, 27.8), (-5.8, 25.4), (-5.4, 22.6)]; fo = [((-4.6, 22.8), (-1.6, 25.4), (1.6, 26.4), (4.8, 25)), ((-5.4, 24.8), (-2.4, 27), (1.4, 27.8), (4.8, 26.6))]
    elif F == "e": S_ = [(-3.6, 21.2, 1), (-.8, 23), (2.4, 24.4, 1), (3.8, 25.4), (3.2, 27.8), (.4, 28.6), (-3.4, 28), (-5.6, 25.8), (-5.2, 22.4)]; fo = [((-4.6, 22.8), (-1.4, 25), (3.2, 26)), ((-5.2, 24.8), (-2, 26.8), (3, 27.2))]
    else: S_ = [(-4.4 * k, 21.2, 1), (0, 21.8), (4.4 * k, 21.2, 1), (5.8 * k, 23.6), (5.2 * k, 26.6), (0, 28), (-5.2 * k, 26.6), (-5.8 * k, 23.6)]; fo = [((-5 * k, 22.8), (0, 24.2), (5 * k, 22.8)), ((-5.4 * k, 24.8), (0, 26.2), (5.4 * k, 24.8))]
    f = Form("wool-y", shade=.26, line=.4).shape(P(*S_), 2, 1.)
    for q in fo: f.fold(P(*q), .42, -.75, 0)
    b.lay(f)
def _plait(sway):
    q = hairs.braid(hairs.HEADS["f"], True, sway); q.P = [p * [-1, 1, 1] for p in q.P]; q.shine = .24; return q            # the barber's long braid, on the other side
def hair(b, g, layer):
    w = (round(g.sway * 2) / 2 * dict(s=1, se=1, e=0, ne=-1, n=-1)[g.face], round(g.air * 2) / 2 if g.p.walk else 0.); lay(b, g, lambda: _plait(w), ("hair", "wenna", w), "hair", layer)
def hat(b, g):
    """The beaded band; a ring in the ear."""
    P = g.head; q = dict(s=((-5, 15), (-2.6, 13.9), (0, 13.5), (2.6, 13.9), (5, 15)), se=((-5.6, 15.9), (-2, 15), (1.6, 13.9), (4.8, 13.4)), e=((-5.6, 16), (-1.6, 15.2), (2, 14.2), (4.2, 13.5)), ne=((-5.6, 15.6), (-1, 15.4), (2.6, 14.4), (4.6, 13.6)), n=((-5.2, 15), (0, 15.8), (5.2, 15)))[g.face]
    f = Form("wool-y", line=.4, shade=.16, bias=.08).tube(P(*q), [.62] * len(q)); b.lay(f); m = f.on & ((XX.astype(int) + 1) % 4 < 2) & np.roll(f.on, 1, 0) & np.roll(f.on, -1, 0); b.mat[m] = ID["rug"]; b.fix[m] = 4
    if g.face == "s": x, y = P((5.0, 36.0))[0]; b.lay(Form("wool-y", line=.4, shade=.1, bias=.06).tube([(x - 1.0, y), (x + 1.0, y + .1)], [.62, .62]))                                     # the plait is tied in yellow
    for x, y in dict(s=((-4.9, 21.4), (4.9, 21.4)), se=((-3, 21.6),), e=((-1.1, 21.6),), ne=((1.2, 21.6),), n=())[g.face]: b.dab(*P((x, y))[0], ".b.\na.b\n.b.", GEM)
