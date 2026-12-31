"""The Keeper's six bodies, the way they stand and move, and the tool that joins body, outfit, hair and beard. See README.md.
python3 keeper.py show out.png [body=m2,f1|all] [outfit=1] [hair=1] [beard=0] [face=s,se,e,ne,n|all] [anim=idle|walk] [zoom=4] [black=1]
python3 keeper.py bake folder body=f2 outfit=1               the game sheet and its atlas entry (body=all outfit=all for every one)
python3 keeper.py body out.png body=f2 outfit=1 face=s        one transparent picture at 1x, bald (add hair=1 beard=2 for more)"""
import sys, importlib
from math import sqrt, cos, sin
from form import *
FACES = ["s", "se", "e", "ne", "n"]; FRAMES = dict(idle=4, walk=6, run=6, hold=4, throw=4, sit=4, talk=2); FPS = dict(idle=3.5, walk=9, run=13, hold=4, throw=9, sit=3, talk=5)
FWD = dict(s=(0, .42), se=(.72, .3), e=(1, 0), ne=(.72, -.3), n=(0, -.42)); LEFT = dict(s=(1, 0), se=(.72, -.22), e=(.10, -.26), ne=(-.72, -.22), n=(-1, 0))
# How each body differs from m2, for which clothes are drawn: widths at shoulder, chest, waist, hip and hem; depth from front to back; arm and leg thickness;
# up = legs longer by (units), feet = how far apart they stand, neck, bust.
BODIES = {
 "m1": dict(sh=.86, ch=.82, wa=.80, hi=.86, he=.88, dep=.84, arm=.78, leg=.80, up=2.5, feet=.86, neck=.84, bust=0),
 "m2": dict(sh=1., ch=1., wa=1., hi=1., he=1., dep=1., arm=1., leg=1., up=1.9, feet=1., neck=1., bust=0),
 "m3": dict(sh=1.20, ch=1.26, wa=1.36, hi=1.22, he=1.16, dep=1.32, arm=1.34, leg=1.26, up=1.3, feet=1.28, neck=1.32, bust=0),
 "f1": dict(sh=.74, ch=.72, wa=.66, hi=.86, he=.90, dep=.76, arm=.64, leg=.74, up=1.4, feet=.74, neck=.66, bust=.7),
 "f2": dict(sh=.85, ch=.86, wa=.76, hi=1.0, he=1.04, dep=.88, arm=.80, leg=.92, up=1.4, feet=.88, neck=.74, bust=.9),
 "f3": dict(sh=1.0, ch=1.08, wa=1.10, hi=1.26, he=1.22, dep=1.18, arm=1.08, leg=1.20, up=.7, feet=1.1, neck=.9, bust=1.2)}
def joint(a, b, l0, l1, way):
    dx, dy = b[0] - a[0], b[1] - a[1]; D = sqrt(dx * dx + dy * dy) or 1; d = min(D, l0 + l1 - .02); k = (l0 * l0 - l1 * l1 + d * d) / (2 * d); u = sqrt(max(0, l0 * l0 - k * k)); return a[0] + dx / D * k - way * dy / D * u, a[1] + dy / D * k + way * dx / D * u
#          ankle f, height, pitch of the foot (+ toe up)
STRIDE = [(7.6, 3.4, .45), (4.8, 2.6, 0), (0, 2.6, 0), (-6, 4.4, -.75), (-5, 7.6, -.8), (3, 5.4, -.05)]
SWING = [-5.5, -3.6, 0, 5.5, 3.6, 0]
RUN = [(8, 5, .35), (3, 2.7, 0), (-4.5, 3.8, -.45), (-9, 9, -1.05), (-4, 12.5, -1.1), (5, 9.5, -.15)]
class Pose:
    """Where the feet and hands are, in (forward, to its own left, up). side 1 is its own left (the lantern), -1 its right.
    bob: body lower by; tilt: shoulders forward by; lamp: "hand", None (thrown) or a place on the ground; knees: only where the knee can't be worked out."""
    def __init__(p, anim, k, m):
        p.anim, p.k, p.walk, p.sit = anim, k, anim in ("walk", "run"), anim == "sit"; w = max(m["sh"], m["hi"] * .97); ft = m["feet"]; u = m["up"]; p.back = p.tilt = p.breath = p.bob = p.ph = p.lean = 0.; p.lamp, p.knees, p.open = "hand", {}, False; p.legs, p.hands = {}, {}
        if anim == "walk":
            p.bob = [.5, 1, 0, .5, 1, 0][k]; p.ph = [1, .7, 0, -1, -.7, 0][k]; p.air = [1, 1.3, 1.1, 1, 1.3, 1.1][k]; p.sway = [-1, -.6, .4, 1, .6, -.4][k]
            for side, q in ((1, k), (-1, (k + 3) % 6)): f, h, r = STRIDE[q]; f *= m.get("stride", 1); p.legs[side] = (f, side * 2.2 * ft, h, r); p.hands[side] = (SWING[q] * (.8 if side == -1 else 1) + 1.3, side * 7.6 * w, 19.8 + u + abs(SWING[q]) * .3)
            return
        if anim == "run":                                  # long, low and leaning; the lantern arm is kept quiet
            p.bob = [.2, 1.6, .8, .2, 1.6, .8][k]; p.ph = [1.2, .5, -.6, -1.2, -.5, .6][k]; p.air = [1.9, 2.2, 2., 1.9, 2.2, 2.][k]; p.sway = [-1, -.5, .5, 1, .5, -.5][k]; p.tilt = 2.6
            for side, q in ((1, k), (-1, (k + 3) % 6)): f, h, r = RUN[q]; p.legs[side] = (f, side * 1.9 * ft, h, r)
            z = [-1, -.5, .5, 1, .5, -.5][k]; p.hands = {1: (4.5 + 2.2 * z, 7.8 * w, 22 + u + .6 * abs(z)), -1: (3.2 - 6 * z, -7.2 * w, 23.6 + u - 1.6 * z)}; return
        t = [0, .5, 1, .5][k % 4]; p.breath = t * .5; p.air = [.1, .25, .4, .3][k % 4]; p.sway = [0, .15, .3, .2][k % 4]; p.lean = -.7
        p.legs = {1: (3.4, 4.1 * ft, 2.6, 0), -1: (-1, -2.7 * ft, 2.6, 0)}; p.hands = {1: (3.2, 8 * w, 19.4 + u + t * .3), -1: (.9, -7.6 * w, 20.1 + u + t * .4)}
        if anim == "talk": p.breath = 0; p.open = k == 1; p.hands[-1] = [(5, -9.2 * w, 25.6 + u), (6, -10.2 * w, 27.6 + u)][k]
        if anim == "hold": p.hands[1] = (9.2, 9.4 * w, 41 + u + t * .5)
        if anim == "throw":                                # drawn back, further, away, and after it
            p.breath = 0; p.lean = 0; p.legs = {1: (-4.5, 3 * ft, [2.8, 2.8, 4, 4.4][k], [0, 0, -.6, -.7][k]), -1: (5, -2.6 * ft, 2.6, 0)}; p.ph = -.6; p.tilt = [-.8, -1.6, 2.2, 2.6][k]; p.air = [.4, .2, 1.4, 1][k]; p.bob = [.6, .8, 1, 1.3][k]; p.lamp = "hand" if k < 2 else None
            p.hands = {1: [(-5, 9.6 * w, 38 + u), (-7, 9.4 * w, 39.4 + u), (12.5, 7 * w, 34 + u), (10.5, 5 * w, 24.5 + u)][k], -1: [(8, -7 * w, 28 + u), (9.5, -6.6 * w, 30 + u), (-1.5, -8.4 * w, 22 + u), (-3, -8.4 * w, 22 + u)][k]}
        if p.sit:                                          # on the ground: left leg folded, right knee up with the arm across it, the lantern set down
            p.lean = 0; p.back = -4; p.bob = 18.6 + u; p.air = p.sway = 0.; p.knees = {1: (6.6, 7 * m["hi"], 3.9), -1: (6.2, -4.6 * m["hi"], 11.4)}; p.legs = {1: (9.4, .4, 2.4, 0), -1: (9.2, -4.4 * m["hi"], 2.6, 0)}
            p.hands = {1: (5.6, 6.6 * w, 5.4 + t * .2), -1: (8.6, -4.4 * m["hi"], 10.6 + t * .2)}; p.lamp = (10.5, 10.5 * m["hi"], 0)
HS = .83                                                   # heads and hair are drawn at 1; this is their size on the body
class Figure:
    """Everything a part needs to know: g.face, g.p (pose), g.m (measures), g.sex, g.limb[side], g.leg[side], and the frames that place your drawing:
    g.chest(points) for clothes above the belt, g.hips(points) below it, g.head(points) for hair and beards. You draw for m2; the frames fit it to the others."""
    def __init__(g, body, face, anim, k):
        g.body, g.face, g.m = body, face, BODIES[body]; m = g.m; g.sex = m.get("sex", body[0]); g.size = m.get("size", 1); g.p = p = Pose(anim, k, m); m.get("pose", lambda p: None)(p); g.air, g.sway, g.ph = p.air, p.sway, p.ph; g.turn = {"s": 1, "se": .6, "e": 0, "ne": -.6, "n": -1}[face]; g.limb, g.leg = {}, {}
        if anim == "hold" and face == "ne": p.hands[1] = (3, 13 * max(m["sh"], .85), p.hands[1][2])   # out to the side, or the back would hide the light
        mix = {"s": 0, "n": 0, "se": .35, "ne": .35, "e": 1}[face]; g._k = [(24, (m["neck"] + m["sh"]) / 2), (28, m["sh"]), (31.5, m["ch"]), (36.3, m["wa"]), (40.5, m["hi"]), (51, m["he"])]; g._k = [(y, k_ * (1 - mix) + (1 + (m["dep"] - 1) * (1 if y < 38 else .7)) * mix) for y, k_ in g._k]
        for side in (1, -1): g._arm(side); g._leg(side)
        ox, oy = p.lean * g.turn * .2 + (p.tilt * 1.35 + p.back) * FWD[face][0], p.bob - p.breath - m["up"] - .9 + (p.tilt * 1.35 + p.back) * FWD[face][1]; 
        if g.size != 1: ox *= g.size; oy = 60 - (60 - 24.8 - oy) * g.size - 24.8
        g.head_at = (round(ox * S) / S, round(oy * S) / S)     # whole pixels, so hair fits in every frame
    def wide(g, y): return float(np.interp(y, [a for a, _ in g._k], [b for _, b in g._k]))
    def _tip(g, y, i): return (g.p.tilt * max(0, 38 - y) / 10 + g.p.back) * FWD[g.face][i]
    def _y(g, y, br=0.):
        u = g.m["up"]
        if g.p.sit and y > 36: return 36 - u + g.p.bob + (y - 36) * .38
        return (60 - (60 - y) * (24 + u) / 24 if y > 36 else y - u) + (g.p.bob if y < 48 else g.p.bob * .6) - br
    def _fit(g, q): z = g.size; return q if z == 1 else [(a[0] * z, 60 - (60 - a[1]) * z, *a[2:]) for a in q]
    def hips(g, *q): return g._fit([(a[0] * g.wide(a[1]) + g.p.lean * g.turn + g._tip(a[1], 0), g._y(a[1]) + g._tip(a[1], 1), *a[2:]) for a in q])
    def chest(g, *q): return g._fit([(a[0] * g.wide(a[1]) + g.p.lean * g.turn * .6 + g._tip(a[1], 0), g._y(a[1], g.p.breath * .5) + g._tip(a[1], 1), *a[2:]) for a in q])
    def head(g, *q): return [(a[0] * HS + g.head_at[0], 24.8 + (a[1] - 24.8) * HS + g.head_at[1], *a[2:]) for a in q]
    def at(g, f, s, h): a, b = FWD[g.face], LEFT[g.face]; f += g.p.back; z = g.size; return (f * a[0] + s * b[0]) * z, 60 - (h - f * a[1] - s * b[1]) * z
    def far(g, side): return side == 1 and g.face in ("se", "e", "ne")
    def _arm(g, side):
        p, m = g.p, g.m; f, s, h = p.hands[side]; sh = (p.tilt, 32.4 + m["up"] - p.bob + p.breath * .5); ef, eh = joint(sh, (f, h + 1.2), 7.6, 6.6, -1); w = 6.5 * m["sh"]; L = p.lean * g.turn * .6
        A, E, Q = g.at(p.tilt, side * w, sh[1]), g.at(ef, (side * w + s) / 2 + side * 1.0, eh), g.at(f, s, h + 1.2); A = (A[0] + L, A[1]); d = np.array([Q[0] - E[0], Q[1] - E[1]]); d = d / max(np.hypot(*d), .1)
        g.limb[side] = dict(shoulder=A, elbow=E, wrist=Q, dir=tuple(d), r=m["arm"] * g.size, dim=-.12 if g.far(side) else 0., far=g.far(side), mid=lambda t: (E[0] + (Q[0] - E[0]) * t, E[1] + (Q[1] - E[1]) * t))
    def _leg(g, side):
        p, m = g.p, g.m; f, s, h, pitch = p.legs[side]; hip = (0, 23.2 + m["up"] - p.bob); l = 10.5 + m["up"] / 2; kf, kh = joint(hip, (f, h), l, l, 1); w = side * 2.3 * m["hi"]
        H_, K, A = g.at(0, w, hip[1]), g.at(*p.knees[side]) if side in p.knees else g.at(kf, (s + w) / 2 + side * .3, kh), g.at(f, s, h); H_ = (H_[0] + p.lean * g.turn, H_[1])
        g.leg[side] = dict(hip=H_, knee=K, ankle=A, r=m["leg"] * g.size, dim=-.13 if g.far(side) else 0., f=f, s=s, h=h, pitch=pitch, shin=lambda t: (K[0] + (A[0] - K[0]) * t, K[1] + (A[1] - K[1]) * t))
# ---- things every outfit may use ----------------------------------------------------------------------------------------------
def trousers(b, g, side, stuff="trousers"):
    l = g.leg[side]; K = l["knee"]; b.lay(Form(stuff, bias=l["dim"]).tube([l["hip"], K, l["shin"](.45)], [2.9 * l["r"], 2.2 * l["r"], 1.9 * l["r"]]).fold([(K[0] - 2, K[1] - 2), (K[0] + 2, K[1] - 1)], .5, -.2))
def boot(b, g, side, stuff="boot", top=.3, cuff="leather"):
    """A boot from `top` (0 the knee, 1 the ankle) down, with a turned cuff (or cuff=None)."""
    l = g.leg[side]; A, K, r, dim, face = l["ankle"], l["knee"], l["r"], l["dim"], g.face; mid = l["shin"]; m0, m1 = mid(top), mid((top + 1) / 2 * .92); pitch = l["pitch"]; c, q = cos(pitch), sin(pitch); foot = Form(stuff, bias=dim); z = (.55 + .45 * r) * .88
    if face in "sn":                                   # seen from the front: a broad toe cap; from behind: the heel
        n = face == "n"; drop = max(0, -pitch) * 1.4; x, y = A[0] + side * (.5 if not n else .2), A[1] + (.2 if n else 0); t = 3.9 - drop * .8 if not n else 2.5 - drop * .2; w = (1.95 if not n else 1.7) * z
        foot.shape([(x - 1.35 * z, y - 1.2), (x + 1.35 * z, y - 1.2), (x + w, y + t - 1.4), (x + w - .25, y + t, 1), (x - w + .25, y + t, 1), (x - w, y + t - 1.4)], 1.9, .95)
        if not n: foot.fold([(x - 1.6, y + t - 1.9), (x, y + t - 2.4), (x + 1.6, y + t - 1.9)], .3, -.3, 0)
    else:                                              # in profile: heel, instep and a round toe on a flat sole
        F = lambda u, v: g.at(l["f"] + z * (u * c - v * q), l["s"], l["h"] + u * q + v * c); e = face == "e"
        foot.tube([F(-.7, 1.2), F(-.4, -.8), F(1.2, -1.0), F(3.4 if e else 3.0, -1.35 if e else -.9)], [1.5 * z, 1.75 * z, 1.6 * z, 1.25 * z if e else 1.5 * z]); foot.tube([F(.1, .6), F(1.8, -.6)], [1.5 * z, 1.4 * z])
        if e: foot.shape([(*F(-2.0, -1.6), 1), (*F(-1.9, -2.6), 1), (*F(.2, -2.6), 1), (*F(.7, -2.3), 1), (*F(1.6, -2.6), 1), (*F(4.3, -2.55), 1), F(4.6, -1.8), (*F(3.6, -1.2), 1)], 1, .6)
    shaft = Form(stuff, bias=dim, line=0, shade=0).tube([m0, m1, A], [2.2 * r, 2.05 * r, 1.45 * r]).fold([(A[0] - 2, A[1] - 1.9), (A[0] + 1.6, A[1] - 1.2)], .5, -.3)
    if face in ("n", "ne"): b.lay(foot); b.lay(shaft)
    else: b.lay(shaft); foot.line = .26; foot.shade = .08; b.lay(foot)
    k = foot.on & ~np.roll(foot.on, -2, 0); w = foot.on & ~np.roll(foot.on, -3, 0) & ~k; n = b.n if face not in ("n", "ne") else b.n - 1; own = b.part == n; b.L[w & own] += .16; b.L[k & own] = .12   # a light welt over a dark sole
    if cuff: v = np.array([A[0] - K[0], A[1] - K[1]]); v = v / max(np.hypot(*v), .01); c0 = np.array(m0) + v * .4; b.lay(Form(cuff, bias=dim - .02, shade=.12).tube([tuple(c0), tuple(c0 + v * 1.4)], [2.5 * r, 2.4 * r]))
def sleeve(b, g, side, stuff="main", full=1., to=.28):
    """Shoulder to elbow and on to `to` of the forearm (1 = the wrist), with its folds."""
    a = g.limb[side]; A, E, r = a["shoulder"], a["elbow"], a["r"] * full; M = a["mid"](to)
    b.lay(Form(stuff, bias=a["dim"]).tube([A, ((A[0] + E[0]) / 2, (A[1] + E[1]) / 2 - .1), E, M], [2.55 * r, 2.45 * r, 2.15 * r, 2.0 * r]).fold([(E[0] - 2.4, E[1] - 1.6), (E[0] + .5, E[1] - 1)], .5, -.5).fold([(E[0] - 2, E[1] + .2), (E[0] + 1.6, E[1] - .3)], .45, -.45).fold([(A[0] - 1, A[1] + 1), (E[0] - .6, E[1] - 2.4)], .7, .35))
def bracer(b, g, side, stuff="leather", straps="jerkin", start=.4):
    a = g.limb[side]; br = Form(stuff, bias=a["dim"]).tube([a["mid"](start), a["wrist"]], [2.0 * a["r"], 1.45 * (.4 + .6 * a["r"])]); b.lay(br); n = np.array([-a["dir"][1], a["dir"][0]])
    if straps:
        for t in (.55, .8): c = np.array(a["mid"](t)); b.lay(Form(straps, line=.16, shade=0, bias=a["dim"] - .08).tube([tuple(c - n * 2.6), tuple(c + n * 2.6)], [.42, .42]).inside(br))
def hand(b, g, side, stuff="skin"):
    """Thumb and fingers: the left closed round the lantern's ring, the right half open. stuff="leather" for a glove."""
    a = g.limb[side]; v, w = np.array(a["dir"]), np.array(a["wrist"]); f = Form(stuff, line=.4, shade=.12); e = w + v * 1.5; k = .55 + .45 * a["r"]; f.tube([tuple(w), tuple(e)], [1.15 * k, 1.45 * k])
    if side == 1 and g.p.lamp == "hand": f.tube([tuple(e), tuple(e + (0, .8))], [1.5 * k, 1.3 * k]); b.lay(f); b.dab(e[0], e[1] - .3, "+.-..=\n.-.-.-\n-+-+-=\n=-=-=#", {})
    else:                                              # the fingers hang, whatever the forearm does
        d = v * .35 + (.1, .75); d = d / np.hypot(*d); e = w + v * .9 + d * .4; f = Form(stuff, line=.4, shade=.12).tube([tuple(w), tuple(e)], [1.15 * k, 1.4 * k]).tube([tuple(e), tuple(e + d * 1.5), tuple(e + d * 2.3 - v * .3)], [1.4 * k, 1.25 * k, .7 * k]); b.lay(f)
        b.dab(e[0] + d[0] * 1.3, e[1] + d[1] * 1.1, "+.-.-\n+-.-=\n.-.-=\n.=.=.", {}, on=stuff)
def lantern(b, g):
    """Wrought iron: a ring, a vented cap, a caged flame, a heavy foot. Always in the left hand."""
    if g.p.lamp is None: return
    a = g.limb[1]; dim = -.04 if a["far"] else 0; v = a["dir"]; x = round((a["wrist"][0] + v[0] * 1.5 + (0 if g.face in "sn" or g.p.anim != "walk" else [.6, .3, -.3, -.6, -.3, .3][g.p.k])) * 2) / 2; y = round((a["wrist"][1] + v[1] * 1.5 + .3) * 2) / 2
    if g.p.lamp != "hand": x, y = g.at(*g.p.lamp); x, y = round(x * 2) / 2, round(y * 2) / 2 - 12
    F = lambda **k: Form("iron", bias=dim, **k)
    b.lay(F(shade=0).tube([(x - 1.1, y + 2.2), (x - 1.3, y + .9), (x, y - .1), (x + 1.3, y + .9), (x + 1.1, y + 2.2)], [.42] * 5))
    b.lay(Form("glow", shade=0, line=0).shape([(x - 2.1, y + 5, 1), (x + 2.1, y + 5, 1), (x + 2.2, y + 10, 1), (x - 2.2, y + 10, 1)], 1))
    b.dab(x, y + 5, "aabbbbbaa\nabbcccbba\nabccdccba\nbbcdddcbb\nbccdddccb\nbccdddccb\nbbcdddcbb\nabccdccba\naabbcbbaa\naaaabaaaa", dict(a=("glow", 3), b=("glow", 5), c=("glow", 6), d=("glow", 8)))
    b.lay(F().shape([(x - .9, y + 2, 1), (x + .9, y + 2, 1), (x + 1.4, y + 3.2), (x + 3.2, y + 4.4), (x + 3.3, y + 5.2, 1), (x - 3.3, y + 5.2, 1), (x - 3.2, y + 4.4), (x - 1.4, y + 3.2)], 2))
    for k in (-2.35, 0, 2.35): b.lay(F(line=.1, shade=0).tube([(x + k * .93, y + 5.1), (x + k * 1.08, y + 10)], [.36, .36]))
    b.lay(F(line=.1, shade=0).tube([(x - 2.7, y + 7.6), (x + 2.7, y + 7.6)], [.3, .3]))
    b.lay(F().shape([(x - 3.1, y + 9.9, 1), (x + 3.1, y + 9.9, 1), (x + 3.4, y + 11.3), (x + 2.4, y + 12, 1), (x - 2.4, y + 12, 1), (x - 3.4, y + 11.3)], 1.4))
# ---- joining --------------------------------------------------------------------------------------------------------------------
SLOTS = ["back", "under", "leg", "skirt", "behind_neck", "torso", "belt", "gear", "arm", "shoulder", "collar", "top"]
ORDER = {  # which slot is drawn when, farthest first; L and R are its left and right arm
 "s":  "back under legs skirt behind_neck torso belt gear neck L R shoulder collar head top", "se": "back L under legs skirt behind_neck torso belt gear neck R shoulder collar head top",
 "e":  "L under legs skirt torso belt back gear neck R shoulder collar head top", "ne": "L legs skirt torso belt R gear neck back shoulder head collar top", "n": "legs skirt torso belt L R gear neck back shoulder head collar top"}
SIT = {"s": "back skirt behind_neck torso belt gear neck legs L R shoulder collar head top lamp", "se": "back L skirt behind_neck torso belt gear neck legs lamp R shoulder collar head top",
 "e": "L lamp skirt torso belt back gear neck legs R shoulder collar head top", "ne": "lamp L legs skirt torso belt R gear neck back shoulder head collar top", "n": "lamp legs skirt torso belt L R gear neck back shoulder head collar top"}
class Plain:                                               # what an outfit gets when it leaves a slot out
    @staticmethod
    def leg(b, g, side): trousers(b, g, side); boot(b, g, side)
    @staticmethod
    def arm(b, g, side): sleeve(b, g, side); bracer(b, g, side)
def outfit(n): return importlib.import_module(f"outfit_{n}")
def body(g, out):
    from heads import head, neck
    b = Board(); get = lambda n: getattr(out, n, None) or getattr(Plain, n, None); glove = getattr(out, "GLOVES", "skin")
    for w in (SIT if g.p.sit else ORDER)[g.face].split():
        if w == "legs":
            for s in ((1, -1) if g.face not in "sn" else sorted((1, -1), key=lambda s: g.leg[s]["f"] * (1 if g.face == "s" else -1))): get("leg")(b, g, s)
        elif w == "lamp": lantern(b, g)
        elif w == "L":
            get("arm")(b, g, 1)
            if not g.p.sit: lantern(b, g)
            if get("held"): get("held")(b, g, 1)
            hand(b, g, 1, glove)
        elif w == "R":
            get("arm")(b, g, -1)
            if get("held"): get("held")(b, g, -1)                # what a hand holds, under the fingers
            hand(b, g, -1, glove)
        elif w == "neck": neck(b, g)
        elif w == "head":
            head(b, g)
            if hasattr(out, "crown"): out.crown(b, g)          # hair, beard and hat of the people who are drawn whole (folk.py)
        elif get(w): get(w)(b, g)
    return b
def style(kind, n):
    """hair.py or beard.py if the style is there, else the plain example."""
    for f in (kind, kind + "_example"):
        try: return getattr(importlib.import_module(f), f"{kind}_{n}")
        except (ModuleNotFoundError, AttributeError): pass
    raise SystemExit(f"no {kind}_{n} yet")
def on_head(g, draw, layer):
    """Hair or a beard as its own picture. `over` is laid on the bare head and only what changed is kept, so its shadow and its line on the skin come along."""
    from heads import head
    b = Board()
    if layer == "under": draw(b, g, layer); return b.done()
    head(b, g); bare = np.array(b.done()); draw(b, g, layer); full = np.array(b.done()); full[(full == bare).all(-1)] = 0; return Image.fromarray(full, "RGBA")
def person(who, out, face, anim="idle", k=0, hair=1, beard=0):
    g = Figure(who, face, anim, k); im = Image.new("RGBA", (W, H)); parts = [body(g, outfit(out)).done()]
    if hair: f = style("hair", hair); parts = [on_head(g, f, "under")] + parts
    if beard: parts.append(on_head(g, style("beard", beard), "over"))
    if hair: parts.append(on_head(g, f, "over"))
    for q in parts: im.alpha_composite(q)
    return im
def show(path, body="m2", outfit="1", hair="1", beard="0", face="all", anim="idle", zoom="4", black="0"):
    L = lambda v, all_: all_ if v == "all" else v.split(","); box = (14, 16, 122, 148); w, h = box[2] - box[0], box[3] - box[1]; ten = [str(i) for i in range(1, 11)]
    rows = [(q, o, hr, br) for q in L(body, list(BODIES)) for o in L(outfit, ten) for hr in L(hair, ten) for br in L(beard, ten)]; cols = [(f, k) for f in L(face, FACES) for k in (range(FRAMES[anim]) if anim != "idle" else [0])]
    cells = [(r, c) for r in rows for c in cols]; nc = min(6, len(rows)) if len(cols) == 1 else len(cols) if len(cols) <= 6 else FRAMES[anim]; im = Image.new("RGBA", (w * nc, h * -(-len(cells) // nc)), (123, 151, 92, 255))
    for i, ((q, o, hr, br), (f, k)) in enumerate(cells):
        c = person(q, o, f, anim, k, int(hr), int(br)).crop(box)
        if black == "1": a = np.array(c); a[a[..., 3] > 0, :3] = 12; c = Image.fromarray(a)
        im.alpha_composite(c, (i % nc * w, i // nc * h))
    im.resize((im.width * int(zoom), im.height * int(zoom)), 0).save(path)
def picture_file(im, path):
    """A small PNG with exactly the colours that are in it."""
    a = np.array(im); a[a[..., 3] == 0] = 0; v = a.view(np.uint32)[..., 0]; u, ix = np.unique(v, return_inverse=True); c = u.view(np.uint8).reshape(-1, 4); assert len(u) < 256 and set(c[:, 3]) <= {0, 255}
    p = Image.fromarray(ix.reshape(v.shape).astype(np.uint8), "P"); p.putpalette(c[:, :3].tobytes(), "RGB"); p.save(path, optimize=True, transparency=0)
CROWN = -94                                                # the head point: the crown of the bare skull, this many pixels above the ground when the head is at rest
def bake(folder, body="m2", outfit="1"):
    """The sheet the game wants: every movement, five rows each (s se e ne n), and its atlas entry with the head point, by face and frame. Returns the entry."""
    import json, os; os.makedirs(folder, exist_ok=True); name = f"{body}-{outfit}"; fr, hp = {}, {}
    for a, n in FRAMES.items():
        for f in FACES:
            for i in range(n): g = Figure(body, f, a, i); fr[a, f, i] = body_picture(g, outfit); hp[a, f, i] = g.head_at
    bb = [i.getbbox() for i in fr.values()]; m = max(max(CX - q[0], q[2] - CX) for q in bb); y0, y1 = min(q[1] for q in bb), max(q[3] for q in bb); w, h = 2 * m, y1 - y0; row = 0; im = Image.new("RGBA", (w * max(FRAMES.values()), h * 5 * len(FRAMES))); anims, pts = {}, {}
    for a, n in FRAMES.items():
        anims[a] = dict(row=row, frames=n, fps=FPS[a], loop=a != "throw"); pts[a] = []
        for f in FACES:
            for i in range(n): im.paste(fr[a, f, i].crop((CX - m, y0, CX + m, y1)), (i * w, row * h))
            pts[a].append([[int(m + hp[a, f, i][0] * S), int(GY + CROWN + hp[a, f, i][1] * S - y0)] for i in range(n)]); row += 1
    if h > 116: print(f"{name}: frames are {h} high, the game wants 116 at most", file=sys.stderr)
    picture_file(im, f"{folder}/keeper-{name}.png"); e = {f"keeper/{name}": dict(image=f"art/keeper-{name}.png", w=w, h=h, foot=[m, GY - y0], dense=2, faces=5, anims=anims, head=pts)}; open(f"{folder}/keeper-{name}.json", "w").write(json.dumps(e)); return e
def body_picture(g, o): return body(g, outfit(o)).done()
if __name__ == "__main__":
    a = dict(x.split("=") for x in sys.argv[3:])
    if sys.argv[1] == "show": show(sys.argv[2], **a)
    if sys.argv[1] == "body": person(a.get("body", "m2"), a.get("outfit", "1"), a.get("face", "s"), a.get("anim", "idle"), int(a.get("frame", 0)), int(a.get("hair", 0)), int(a.get("beard", 0))).save(sys.argv[2])
    if sys.argv[1] == "bake":                              # body=all outfit=all: every sheet there is, one process a core
        from multiprocessing import Pool; import glob, re
        have = sorted((re.search(r"outfit_(\d+)", f)[1] for f in glob.glob(__file__.replace("keeper.py", "outfit_*.py"))), key=int); jobs = [(sys.argv[2], q, o) for q in (list(BODIES) if a.get("body") == "all" else [a.get("body", "m2")]) for o in (have if a.get("outfit") == "all" else a.get("outfit", "1").split(","))]
        with Pool() as p: print(*[f"{n}: {v['w']}x{v['h']}" for e in p.starmap(bake, jobs, 1) for n, v in e.items()], sep="\n")
