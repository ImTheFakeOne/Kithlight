"""Fitch, properly Fitchwilliam Tansy-Ambler, forty, who sells lanterns nobody lights: long and narrow, quick on his feet, a bottle-green tailcoat, plum silk at the throat,
two pencils in the pocket, the lens he is looking for on his own forehead, and an unlit paper lantern on a string."""
from townsfolk import *
import hair as hairs
from strands import lay
SEX = "m"; BODY = dict(sh=.88, ch=.84, wa=.80, hi=.86, he=.9, dep=.84, arm=.74, leg=.76, up=2.4, feet=.84, neck=.78, bust=0)
INK = dict(skin=tones("26141a 5a3030 98604e cc9270 ecc096 fce2c0"), hair=tones("100c10 2a1c1e 4c3430 785648 a8846c"), beard=tones("100c11 2a1c1f 4c3431 785649 a8846d"), eyes=tones("0c0a08 2a2010 5a4820 948040 d0c07c"), main=tones("08120f 152c26 285044 437a62 78a886 b0d2ae"))
cloth("shirt", "22222e 565a66 929498 ccccc4 f2f0e2"); cloth("silk", "1c0c1a 4a1e3a 80385a b0607c dc9aa4"); cloth("paper", "2a2024 5c4a44 978070 cbb598 efe0c0 fdf6e0"); mat("grey", "trim", -.14)
DABS = dict(h=("hair", 1), H=("hair", 2), i=("eyes", 5))
FACE = dict(ms="""
..hhh.....hhh..
.hh.hh.-.hh.hh.
...-=-.+.-=-...
..kkkk...kkkk..
..WigW.+-WigW..
...ig-.+-.ig...
...--..+-.--...
.......+*-.....
......-*=n.....
......-n=......
.....nmmmm.....
......lLl......
......---......
.......+.......""")
def pose(p, m):
    """Light and quick, up on the toes."""
    w = m["sh"]; u = m["up"]
    if p.anim == "walk": stride(p, m, .94, 1.15, .9, .8); p.hands[-1] = (3.2 + p.hands[-1][0] * .25, -8.4 * w, 24.6 + u); p.tilt = .6
    else:
        p.lean = -.5; p.legs = {1: (2.8, 2.6, 2.6, 0), -1: (-.8, -2.3, 2.6, 0)}; p.hands[-1] = (3.4, -8.6 * w, 24.6 + u + p.breath * .5); p.hands[1] = (1.6, 7.4 * w, 20.4 + u + p.breath * .4)
        if p.anim == "talk": p.hands[1] = [(5.6, 8.8 * w, 28 + u), (7.2, 9.8 * w, 30.6 + u)][p.k]
def leg(b, g, side): trousers(b, g, side, "grey"); trousers_low(b, g, side); boot(b, g, side, "boot", .84, None)
def trousers_low(b, g, side):
    l = g.leg[side]; r = l["r"]; b.lay(Form("grey", bias=l["dim"], line=0, shade=0).tube([l["shin"](.1), l["shin"](.5), l["shin"](.92)], [2.2 * r, 1.95 * r, 1.8 * r]).fold([l["shin"](.1), l["shin"](.9)], .35, .3))
def arm(b, g, side):
    sleeve(b, g, side, "main", .98, .84); l = g.limb[side]; q = np.array(l["mid"](.82)); d = np.array(l["dir"]); n = np.array([-d[1], d[0]]); r = l["r"]; b.lay(Form("shirt", bias=l["dim"], shade=.1, line=.3).tube([tuple(q + d * .9 - n * 1.1 * r), tuple(q + d * .9 + n * 1.1 * r)], [.6, .6])); b.lay(Form("main", bias=l["dim"] + .06, shade=.12).tube([tuple(q - n * 1.2 * r), tuple(q + n * 1.2 * r)], [.8, .8]))
def back(b, g):
    """The tails of the coat, seen behind the legs."""
    if g.face == "s": P, w, a = g.hips, g.sway, g.air; [b.lay(Form("main", bias=-.2, shade=0).shape(P((s * .6, 38, 1), (s * 5.6, 38, 1), (s * 6 + w, 49.6, 1), (s * 1.8 + w, 51, 1)), 2, .6)) for s in (-1, 1)]
    if g.face == "se": P, w, a = g.hips, g.sway, g.air; b.lay(Form("main", bias=-.12, shade=0).shape(P((-5, 37, 1), (.6, 38, 1), (-3.4 - a, 51, 1), (-7 - a * 1.4 - abs(g.ph), 49.4, 1)), 2, .8))
def torso(b, g):
    P, F = g.chest, g.face; f = bodice("main", g, 5); b.lay(f)
    if F in ("s", "se", "e"):                              # shirt front and waistcoat between the lapels
        b.lay(Form("shirt", line=.36, shade=.1).shape(panel(g, [(25, 1.9, 6), (28, 1.8, 6.4), (31, 1.2, 6.2), (32.4, .5, 6)]), 1.6, .7)); b.lay(Form("silk", bias=-.14, line=.36, shade=.1).shape(panel(g, [(30, 1.8, 6.3), (33, 2.2, 6), (37.6, 2.4, 5.6)]), 1.6, .7))
        for y in (32.4, 34.4, 36.2): b.dab(g.chest((wrap(0, 6, F), y))[0][0], P((0, y))[0][1], "ab", GEM)
        for s in (-1, 1):
            if F == "e" and s < 0 or F == "se" and s > 0 and 0: continue
            q = [P((wrap(t * s, 6.4, F), y))[0] for t, y in ((.42, 25), (.62, 28.4), (.34, 32), (.36, 37))]; b.lay(Form("main", bias=.05 if s < 0 else -.08, line=.36, shade=.16).tube(q, [1.0, 1.3, .8, .6], .6))
        if F in ("s", "se"): X, Y = P((wrap(-.72, 6.4, F), 29.4))[0]; b.dab(X, Y, "a.a\nb.b\nb.b\n...", GEM); b.lay(Form("main", line=.34, shade=.1, bias=.04).tube([(X - 1.2, Y + 1.8), (X + 1.4, Y + 1.7)], [.42, .42]))
def skirt(b, g):
    """The coat: cut away in front, long behind."""
    P, F, a, w, z = g.hips, g.face, g.air, g.sway * .7, abs(g.ph); F_ = lambda q, k=0.: b.lay(Form("main", bias=k).shape(P(*q), 2.6, .92))
    if F == "s":
        for s in (-1, 1): F_([(s * 1.8, 36.6, 1), (s * 5.6, 36.6, 1), (s * 6.4, 41), (s * 6.2 + w, 45.6, 1), (s * 4.6 + w, 43.6), (s * 2.8, 40)], .02 if s < 0 else -.07)
    elif F == "se": F_([(4.4, 36.6, 1), (5.2, 36.6, 1), (5.8, 41), (5.2, 42, 1)], -.12); F_([(-4.8, 36.6, 1), (1.6, 36.6, 1), (.8, 40), (-1.6, 44.4), (-3.4 - a, 49.6, 1), (-7 - a * 1.4 - z, 49, 1), (-6, 42)])
    elif F == "e": F_([(-3.7, 36.6, 1), (2.4, 36.6, 1), (1.6, 40), (-.8, 44), (-2.6 - a, 50.4, 1), (-6.6 - a * 1.6 - z * 1.4, 49.4, 1), (-5.2 - a * .5, 42)])
    else:
        k = 1 if F == "n" else .9; e = 0 if F == "n" else a + z * .7
        for s in (1, -1): f = Form("main", bias=-.03 * s).shape(P((0, 36.6, 1), (s * 5.6 * k, 36.6, 1), (s * 6.3 * k, 42), (s * 5.4 * k + w - e, 49.6, 1), (s * .7 + w - e, 51, 1), (s * .1, 43)), 2.6, .92).fold(P((s * 2.8 * k, 38), (s * 3 * k + w - e, 50)), .7, -.7, 0); b.lay(f)
        for s in (-1, 1): b.dab(*P((s * 1.7, 36.4))[0], "ab\nbc", GEM)
def behind_neck(b, g): b.lay(Form("shirt", bias=-.2).shape(g.chest((-3.4, 21), (0, 20.6), (3.4, 21), (3.8, 26, 1), (-3.8, 26, 1)), 2))
def top(b, g):
    P, F = g.chest, g.face; k = 1 if F in "sn" else .9
    if F == "s":
        for s, d in ((-1, .03), (1, -.08)): b.lay(Form("shirt", bias=d, line=.36, shade=.14).shape(P((s * 3.6, 20.8, 1), (s * 1.9, 23.6), (s * .5, 25.4, 1), (s * .6, 26.8, 1), (s * 3.4, 26), (s * 4.2, 24)), 1.1))
    if F == "se": b.lay(Form("shirt", bias=-.08, line=.36, shade=.1).shape(P((4.2, 22.4, 1), (3, 25.2, 1), (3.2, 26.8, 1), (4.6, 25.8)), 1)); b.lay(Form("shirt", bias=.03, line=.36, shade=.14).shape(P((-3.5, 20.6, 1), (-.6, 23.2), (2.6, 25.2, 1), (2.6, 26.8, 1), (-1.4, 26), (-4, 24.6)), 1.1))
    if F == "e": b.lay(Form("shirt", line=.36, shade=.14).shape(P((-3.5, 20.4, 1), (-.8, 22.8), (2.7, 24.6, 1), (2.6, 26.4, 1), (-1.4, 26), (-4, 24.6)), 1.2))
    if F in ("ne", "n"): b.lay(Form("shirt", bias=-.04, line=.36).shape(P((-3.6 * k, 20.8, 1), (0, 21.4), (3.6 * k, 20.8, 1), (3.9 * k, 23.6), (0, 24.4), (-3.9 * k, 23.6)), 1)); b.lay(Form("main", bias=.05, line=.36).shape(P((-4 * k, 23, 1), (0, 24), (4 * k, 23, 1), (4.6 * k, 26), (0, 27), (-4.6 * k, 26)), 1.2))
    if F in ("s", "se", "e"):                              # the silk, tied in a bow
        X, Y = P((wrap(0, 4.6, F), 26.8))[0]; w = g.sway * .4; k = dict(s=1, se=.85, e=.55)[F]
        for s in (1, -1): b.lay(Form("silk", bias=.02 - .06 * s, line=.4, shade=.16).tube([(X, Y), (X + s * 1.2 * k, Y + 2.4), (X + s * 1.7 * k + w, Y + 4.6)], [.6, .85, .95], .6))
        for s in (1, -1): b.lay(Form("silk", bias=.05 - .05 * s, line=.4, shade=.12).shape([(X, Y), (X + s * 1.6 * k, Y - 1.4), (X + s * 3 * k, Y - 1), (X + s * 2.9 * k, Y + .8), (X + s * 1.4 * k, Y + .8)], 1, .9))
        b.lay(Form("silk", bias=.08, line=.42, shade=.1).tube([(X, Y - .2), (X, Y + .3)], [.75, .75]))
def _lantern(b, g):
    """Round, ribbed, pale; it has never been lit."""
    l = g.limb[-1]; x = round((l["wrist"][0] + l["dir"][0] * 2) * 2) / 2 + g.sway * .4; y = l["wrist"][1] + l["dir"][1] * 2 + 7.6; r = 3.3
    b.lay(Form("jerkin", line=.3, shade=.05).tube([(l["wrist"][0] + l["dir"][0] * 2, y - 7), (x, y - r)], [.24, .24])); f = Form("paper", line=.42, shade=.2).shape([(x + r * np.cos(a), y + r * .95 * np.sin(a)) for a in np.linspace(0, 2 * np.pi, 12, endpoint=False)], 3, .9); b.lay(f)
    for u in (-.62, -.2, .22, .62): q = Form("paper").tube([(x - r * (1 - u * u) ** .5, y + r * u - .1), (x, y + r * u + .45), (x + r * (1 - u * u) ** .5, y + r * u - .1)], [.2] * 3); b.L[q.on & f.on] -= .13
    for v in (-r + .1, r - .2): b.lay(Form("jerkin", line=.4, shade=.1).tube([(x - 1.2, y + v), (x + 1.2, y + v)], [.55, .55]))
def hand(b, g, side):
    if side == -1: _lantern(b, g); grip(b, g, -1)
    else: keeper.hand(b, g, 1)
def beard(b, g):
    """A thin moustache, waxed."""
    P = g.head; q = dict(s=(((-.3, 21.6), (-1.4, 21.7), (-2.6, 22.2)), ((.3, 21.6), (1.4, 21.7), (2.6, 22.2))), se=(((2.4, 21.6), (1.2, 21.7), (0, 22.3)), ((2.9, 21.6), (3.7, 21.7), (4.3, 22.2))), e=(((4.2, 21.6), (3.2, 21.8), (2.2, 22.5)),)).get(g.face, ())
    for a in q: b.lay(Form("beard", line=.1, shade=0, bias=-.1).tube(P(*a), [.32, .32, .22]))
def _receding():
    """The barber's swept-back hair, in retreat from the forehead."""
    q = hairs.swept(hairs.HEADS["m"], False)
    for i, p in enumerate(q.P):
        k = ~((p[:, 2] > -.2) & (p[:, 1] < 13.9) & (np.abs(p[:, 0]) < 4.0))
        for a in (q.P, q.R, q.K, q.I, q.G, q.F, q.V): a[i] = np.asarray(a[i])[k]
    return q
def hair(b, g, layer): lay(b, g, _receding, ("hair", "fitch"), "hair", layer)
def hat(b, g):
    """The lens, pushed up on its strap."""
    P, F = g.head, g.face; q = dict(s=((-5.1, 15.6), (0, 14.5), (5.1, 15.6)), se=((-5.6, 16.4), (-1, 15.6), (4.9, 14.2)), e=((-5.8, 16.4), (0, 15.4), (4.2, 14.2)), ne=((-5.4, 15.8), (0, 15.2), (4.7, 13.8)), n=((-5.2, 15), (0, 15.8), (5.2, 15)))[F]; b.lay(Form("leather", line=.4, shade=.16, bias=-.05).tube(P(*q), [.5] * 3)); c = dict(s=(-1.5, 14.2, 1), se=(1.5, 14.2, .9), e=(3.7, 13.8, .5)).get(F)
    if c:
        X, Y = P(c[:2])[0]; k = c[2]; O = lambda r: [(X + r * k * np.cos(a), Y + r * np.sin(a)) for a in np.linspace(0, 2 * np.pi, 10, endpoint=False)]; b.lay(Form("brass", line=.46, shade=.22).shape(O(1.95), .8, .9)); b.lay(Form("iron", line=.3, shade=0, bias=.02).shape(O(1.2), 1.2, .5)); b.dab(X - .4 * k, Y - .8, "a.\n.b" if F != "e" else "a", dict(a=("metal", 8), b=("metal", 6)))
