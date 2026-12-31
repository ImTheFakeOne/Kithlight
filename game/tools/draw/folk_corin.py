"""Corin, the lamp-keeper: past sixty, tall and upright, slow of step, in the dark blue of a service that hardly exists any more. White beard cut square, cap with
a brass band, short cape over a long buttoned coat; in the right hand his pole, a wick burning in the iron ring."""
from townsfolk import *
import hair as hairs, beard as beards
from strands import lay
SEX = "m"; BODY = dict(sh=.98, ch=.94, wa=.94, hi=.95, he=1., dep=1.02, arm=.88, leg=.86, up=2.5, feet=.9, neck=.95, bust=0)
INK = dict(skin="1e1018 341b1d 4c2a25 683b2e 844f39 a06646 ba8159 d09b6f e8be92", hair="15131a 2d2b34 494750 68666c 88868a a7a5a4 c3c0ba dcd8cf f5f1e6", beard="15131b 2d2b35 494751 68666d 88868b a7a5a5 c3c0bb dcd8d0 f5f1e7",
 main="0b0d18 121623 1b2234 263049 334262 455778 5c7192 7b92ac a2b6c8", eyes="0b0709 180d0e 291812 402618 5a3720 76502f 94703f b08c58 ceae80")
mat("night", "main", -.16); mat("peak", "main", -.24, (.24, .96), .975)
DABS = dict(h=("hair", 6), H=("hair", 4), i=("eyes", 4))
FACE = dict(ms="""
.hhhh.....hhhh.
hhhhhh.-.hhhhhH
..====.+.====..
..kkkk-+-kkkk..
.-WigW.+-WigW-.
..-ig-.+-.ig-..
..=--..+-.--=..
...-...+*-..-..
......-n=n.....
....-.....-....
....-nmmmmn....
.....-lLl-.....
......---......
...............""", mse="""
..hhhh....hh..
.hhhhhh.-hhh..
...====.+-==..
...kkkk-+kkk..
...wigw.+.wig.
...-ig-.+.ig..
...=--..+.-...
-...-..+*-....
.-.....-n+n...
.-....-.......
......-mmmn...
.-.....lLl....
..-.....--....
..............""", me="""
......hhhh...
....hhhhhh...
.......==....
.....kkkk....
......Wig....
......-ig-...
......=--.+..
.......-..-+.
.-.......n-..
-......-.-...
-.......mmm..
.-......l+...
..-.....--...
.............""")
def pose(p, m):
    """Upright and in no hurry; the pole goes with him, the other arm hardly swings."""
    w = m["sh"]; u = m["up"]
    if p.anim == "walk":
        stride(p, m, .68, .7, .45); z = [1.4, .9, 0, -1.4, -.7, .4][p.k]; up = 28 + u + .3 * abs(z); p.tilt = -.3; p.sway *= .7; f0, s0 = 4.4 - z, -8.8
    else:
        p.lean = -.3; p.legs = {1: (2.4, 3.2, 2.6, 0), -1: (-.6, -2.6, 2.6, 0)}; f0, s0, up = 4.2, -8.8, 28 + u + p.breath * .5; p.hands[1] = (.8, 7.7 * w, 19.6 + u + p.breath * .4)
        if p.anim == "talk": p.hands[1] = [(5, 8.6 * w, 26 + u), (6.4, 9.4 * w, 28.4 + u)][p.k]
    df, ds = dict(s=(0, -1.4), se=(-3, -2.6), e=(3.4, 2.4), ne=(0, 0), n=(0, -1.2))[p.face]; p.hands[-1] = (f0 + df, (s0 + ds) * w, up)            # where the pole stands clear of the face
def leg(b, g, side): below(b, g, 50, lambda: (trousers(b, g, side, "night"), boot(b, g, side, "peak", .3, None)))
def arm(b, g, side):
    sleeve(b, g, side, "main", 1., .9); _cuff(b, g, side)
def _cuff(b, g, side):
    l = g.limb[side]; q = np.array(l["wrist"]); d = np.array(l["dir"]); r = l["r"]; b.lay(Form("main", bias=l["dim"] + .04, shade=.12).tube([tuple(q - d * 2.6), tuple(q - d * .2)], [2.15 * r, 2.05 * r], .85)); n = np.array([-d[1], d[0]]); c = q - d * 2.6
    b.lay(Form("brass", line=.2, shade=.06, bias=l["dim"] - .1).tube([tuple(c - n * 2 * r), tuple(c + n * 2 * r)], [.36, .36]))
def under(b, g): inside(b, g, "main", 52, 1.8)
def skirt(b, g):
    f, at = bell("main", g, 52.6, 2.2, [(.08, .8, .5), (.22, .75, -.8), (.36, .8, .5), (.68, .75, -.8), (.9, .8, .45)], dict(s=.56, n=.5).get(g.face), top=36, step=2.4); b.lay(f)
    for a, c in ((0, .54), (.6, 1)): b.lay(Form("brass", line=.2, shade=0, bias=-.12).tube([at(a, 1.3), at((a + c) / 2, 1.5), at(c, 1.3)], [.34] * 3).inside(f))
def torso(b, g):
    P = g.chest; f = bodice("main", g, 5.2); b.lay(f)
    if g.face in ("s", "se", "e"):                         # double-breasted, both edges piped in brass
        x = dict(s=0, se=3.2, e=5)[g.face]; b.lay(Form("night", line=.3, shade=.1).shape(P((x - 2.3, 25, 1), (x + 2.2, 25, 1), (x + 1.8, 37, 1), (x - 1.8, 37, 1)), 2.4, .6).inside(f))
        for s in (-1, 1): b.lay(Form("brass", line=.2, shade=0, bias=-.02 - .08 * s).tube(P((x + s * 2.4, 25), (x + s * 2.3, 30), (x + s * 1.9, 37)), [.34] * 3).inside(f))
        for y in (28.4, 31, 33.6):
            for s in (-1, 1):
                if g.face == "s" or s < 0: b.dab(*P((x + s * 1.15, y))[0], "ab\nbc", GEM)
def belt(b, g): x0, x1 = WAIST[g.face]; b.lay(Form("night", shade=.2, bias=.02).tube(g.hips((x0 - .1, 36.2), ((x0 + x1) / 2, 36.7), (x1 + .1, 36.2)), [.8] * 3, .8))
def shoulder(b, g):
    """The short cape, open in front, its edge piped."""
    P, a, w = g.chest, g.air, g.sway * .3; face = g.face
    S_ = dict(s=[[(-2.6, 24.2), (-7.2, 25.6), (-9.4, 29), (-10 + w, 35.4, 1), (-6.6 + w, 36.6), (-3.4 + w, 36.2, 1), (-2.9, 30), (-2.2, 26)], [(2.6, 24.2), (7.2, 25.6), (9.4, 29), (10 + w, 35.4, 1), (6.6 + w, 36.6), (3.6 + w, 36.2, 1), (2.9, 30), (2.2, 26)]],
        se=[[(5, 24.6), (6.6, 27), (7.6, 31), (7.9 + w, 34.8, 1), (6 + w, 35, 1), (5.4, 30), (4.4, 26)], [(1.6, 24.4), (-3, 24.2), (-6.6, 25.8), (-8.6, 29.4), (-9.4 - a * .5, 35.6, 1), (-4, 37.2), (.6, 36.6, 1), (1.2, 30), (1.8, 26)]],
        e=[[(2.2, 24.6), (-3, 24.2), (-4.8, 26), (-5.8, 30), (-6.6 - a * .7, 36, 1), (-1.6, 37.2), (3, 36, 1), (3, 30), (2.8, 26.4)]], ne=[[(-3, 24.4), (3, 24.4), (6, 25.8), (8, 29.4), (8.6, 35.4, 1), (2, 37), (-4, 37.2), (-9 - a * .5, 35.4, 1), (-8, 29.4), (-6, 25.8)]], n=[[(-3, 24.4), (3, 24.4), (7.2, 25.6), (9.4, 29.2), (10 + w, 35.4, 1), (4 + w, 37.2), (-4 + w, 37.2), (-10 + w, 35.4, 1), (-9.4, 29.2), (-7.2, 25.6)]])[face]
    for i, q in enumerate(S_):
        f = Form("main", shade=.26, bias=.03 - .06 * (face == "s" and i == 1 or face == "se" and i == 0)).shape(P(*q), 4, .85); x = np.mean([a_[0] for a_ in q])
        for dx, h in ((-1.6, -.5), (1.4, .4)) if face in ("s", "se", "e") else ((-4.6, .4), (-2.4, -.55), (2.4, -.55), (4.6, .4)): f.fold(P((x * .7 + dx * .7, 26), (x + dx, 36.6)), .7, h, 0)
        b.lay(f); on = f.on; e = on & ~np.roll(on, -1, 0); e |= np.roll(e, -1, 0) & on; k = e & (YY > px(0, P((0, 33.4))[0][1])[1]); b.mat[k] = ID["brass"]; b.L[k & np.roll(k, -1, 0)] += .14; b.L[k] -= .10
def behind_neck(b, g): b.lay(Form("night").shape(g.chest((-4, 21.4), (0, 20.8), (4, 21.4), (4.4, 26, 1), (-4.4, 26, 1)), 2))
def top(b, g):
    P, f = g.chest, g.face; F = lambda k, *q: b.lay(Form("main", bias=k, line=.36).shape(P(*q), 1.5)); L = lambda k, *q: b.lay(Form("brass", bias=k, line=.2, shade=0).tube(P(*q), [.36] * len(q)))
    if f == "s":
        for s, k in ((-1, .04), (1, -.07)): F(k, (s * 4.9, 20.8, 1), (s * 3.6, 23.6), (s * 1, 26.2, 1), (s * 1.4, 28, 1), (s * 4.6, 27), (s * 5.4, 24)); L(k - .02, (s * 4.8, 20.8), (s * 3.5, 23.5), (s * 1, 26.1))
    if f == "se": F(-.07, (4.8, 22.4, 1), (3.8, 25.4, 1), (4.2, 27.4), (5.4, 26.4)); L(-.08, (4.7, 22.4), (3.8, 25.3)); F(.03, (-4.4, 20.2, 1), (-1, 23.4), (3, 26, 1), (2.6, 28, 1), (-2.6, 27.4), (-5, 25.4)); L(0, (-4.3, 20.2), (-1, 23.4), (3, 25.9))
    if f == "e": F(.03, (-4.4, 20, 1), (-1, 22.8), (3, 25.2, 1), (2.8, 27.6, 1), (-1.4, 27.2), (-4.8, 25.8)); L(0, (-4.3, 20), (-1, 22.7), (3, 25.1))
    if f in ("ne", "n"): k = 1 if f == "n" else .9; F(0, (-4.8 * k, 20.6, 1), (0, 20.2), (4.8 * k, 20.6, 1), (5 * k, 25.6), (0, 26.8), (-5 * k, 25.6)); L(-.04, (-4.7 * k, 20.6), (0, 20.2), (4.7 * k, 20.6))
def _square(sex, face):
    """The beard is the barber's full one, cut off straight."""
    q = beards.Beard(sex, mass=.30, shine=.14, dark=.30); beards.bulk(q, lambda a: np.interp(a, [0, 34, 60, 84], [2.7, 2.7, 1.0, -1.4]), 1.06); q.P = [p + [0, 0, .55 * (face == "e")] for p in q.P]; return q
def beard(b, g): lay(b, g, lambda: _square("m", g.face), ("beard", "corin"), "beard", "over", thr=-9, shade=.12, line=.22, solid=beards.Face("m").solid())
def hair(b, g, layer): hairs.hair_1(b, g, layer)
def hat(b, g):
    """The service cap: a soft crown over a stiff band, a brass line, a polished peak."""
    P, f = g.head, g.face
    C, B, V = dict(s=([(-5.4, 13), (-6.7, 11.2), (-5.4, 8.9), (0, 7.9), (5.4, 8.7), (6.8, 11), (5.4, 13)], [(-5.1, 12.4, 1), (0, 13.2), (5.1, 12.4, 1), (5.2, 14.8, 1), (0, 15.7), (-5.2, 14.8, 1)], [(-4.8, 14.8, 1), (0, 15.6), (4.8, 14.8, 1), (4.2, 16.1), (0, 16.9), (-4.2, 16.1)]),
        se=([(-5.8, 13.2), (-7, 11), (-5.2, 8.7), (.4, 7.9), (5.6, 9.2), (6.4, 11.4), (5, 13)], [(-5.6, 12.6, 1), (0, 13.4), (5, 12.2, 1), (5.1, 14.4, 1), (1.4, 15.7), (-5.4, 15.2, 1)], [(-2.2, 15.4, 1), (1.6, 15.7), (5, 14.2, 1), (6.4, 15.8), (3.4, 16.9), (-.6, 16.6)]),
        e=([(-5.6, 13.6), (-7, 11.4), (-5.4, 8.8), (.6, 8), (5.4, 9.6), (6, 11.8), (4.4, 13)], [(-5.6, 13, 1), (0, 13.2), (4.3, 12.4, 1), (4.5, 14.4, 1), (0, 15.4), (-5.4, 15.4, 1)], [(2.4, 14.7, 1), (4.5, 14.2, 1), (7.8, 16), (7.2, 16.7), (3.6, 16.2, 1)]),
        ne=([(-5.4, 13.6), (-6.8, 11.4), (-5.2, 8.8), (0, 7.9), (5.2, 9), (6.4, 11.2), (5, 13)], [(-5.4, 13, 1), (0, 13.6), (4.8, 12.6, 1), (4.8, 14.6, 1), (0, 15.8), (-5.4, 15.2, 1)], None), n=([(-5.4, 13), (-6.8, 11), (-5.4, 8.7), (0, 7.8), (5.4, 8.7), (6.8, 11), (5.4, 13)], [(-5.2, 12.6, 1), (0, 13.4), (5.2, 12.6, 1), (5.2, 14.8, 1), (0, 15.8), (-5.2, 14.8, 1)], None))[f]
    if V: b.lay(Form("peak", line=.5, shade=.3).shape(P(*V), .9, .8))
    b.lay(Form("main", bias=-.05, line=.4).shape(P(*B), 2.4, .6)); b.lay(Form("main", bias=.02, line=.42).shape(P(*C), 3, .95).fold(P((-4.6, 12), (-3.4, 10), (-1.6, 9)), .5, -.3).fold(P((4.4, 12), (3.4, 10), (2, 9.2)), .5, -.3))
    q = P(*B); b.lay(Form("brass", line=.26, shade=.06).tube([(q[-1][0] + .1, q[-1][1] - .5), (q[-2][0], q[-2][1] - .6), (q[-3][0] - .1, q[-3][1] - .5)], [.5, .5, .5]))
def _pole(b, g):
    f, s, h = g.p.hands[-1]; x = g.limb[-1]["wrist"][0] + g.limb[-1]["dir"][0] * 1.5; x = round(x * 2) / 2; foot = g.at(f + 1.5, s, 1)[1]; top = 9.4 + g.p.bob * .5
    b.lay(Form("leather", line=.42, shade=.18).tube([(x, foot), (x, top)], [.68, .6])); b.lay(Form("metal", line=.4).tube([(x, foot - .2), (x, foot - 2.2)], [.6, .8]))
    for y in (top + 6, top + 13.5): b.lay(Form("brass", line=.3, shade=.1).tube([(x - .7, y), (x + .7, y)], [.5, .5]))
    b.lay(Form("metal", line=.4).tube([(x, top + 3), (x, top - 1)], [.85, .65])); t = np.linspace(.62 * np.pi, 2.38 * np.pi, 11); c = top - 4.0; r = 2.9
    b.lay(Form("iron", bias=.1, line=.3, shade=.1).tube([(x + r * np.cos(a), c + r * np.sin(a)) for a in t], [.62] * 11)); w = [0, .5, 0, -.5][g.p.k % 4] * .5
    b.lay(Form("glow", line=0, shade=0).shape([(x + w, c - 2.6, 1), (x + 1.3, c - .4), (x + 1.2, c + 1.3), (x, c + 2.1), (x - 1.2, c + 1.3), (x - 1.2, c - .2)], 1)); b.dab(x + w * .5, c - 1.9, ".a.\n.b.\nabb\nbcb\nbcc\nccb\nbcb\n.b.", dict(a=("glow", 3), b=("glow", 5), c=("glow", 8)))
def hand(b, g, side):
    if side == 1: keeper.hand(b, g, 1)
    elif g.face == "n": _pole(b, g); grip(b, g, -1)
def collar(b, g):
    """The pole hand comes out from under the cape."""
    if g.face != "n": _cuff(b, g, -1); _pole(b, g); grip(b, g, -1)
