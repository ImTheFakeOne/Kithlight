"""The Keeper's six bodies, the way they stand and move, and the tool that joins body, outfit, hair and beard. See README.md.
python3 keeper.py show out.png [body=m2,f1|all] [outfit=1] [hair=1] [beard=0] [face=s,se,e,ne,n|all] [anim=idle|walk] [zoom=4] [black=1]
python3 keeper.py bake folder body=f2 outfit=1               the sheet, and its atlas entry on the screen
python3 keeper.py body out.png body=f2 outfit=1 face=s        one transparent picture at 1x, bald (add hair=1 beard=2 for more)"""
import sys, importlib
from math import sqrt, cos, sin
from form import *
FACES = ["s", "se", "e", "ne", "n"]; FRAMES = dict(idle=4, walk=6)
FWD = dict(s=(0, .42), se=(.72, .3), e=(1, 0), ne=(.72, -.3), n=(0, -.42)); LEFT = dict(s=(1, 0), se=(.72, -.22), e=(.10, -.26), ne=(-.72, -.22), n=(-1, 0))
# How each body differs from m2, for which clothes are drawn: widths at shoulder, chest, waist, hip and hem; depth from front to back; arm and leg thickness;
# up = legs longer by (units), feet = how far apart they stand, neck, bust.
BODIES = {
 "m1": dict(sh=.86, ch=.82, wa=.80, hi=.86, he=.88, dep=.84, arm=.78, leg=.80, up=1.9, feet=.86, neck=.84, bust=0),
 "m2": dict(sh=1., ch=1., wa=1., hi=1., he=1., dep=1., arm=1., leg=1., up=1.2, feet=1., neck=1., bust=0),
 "m3": dict(sh=1.20, ch=1.26, wa=1.36, hi=1.22, he=1.16, dep=1.32, arm=1.34, leg=1.26, up=.6, feet=1.28, neck=1.32, bust=0),
 "f1": dict(sh=.74, ch=.72, wa=.66, hi=.86, he=.90, dep=.76, arm=.64, leg=.74, up=.7, feet=.74, neck=.66, bust=.7),
 "f2": dict(sh=.85, ch=.86, wa=.76, hi=1.0, he=1.04, dep=.88, arm=.80, leg=.92, up=.7, feet=.88, neck=.74, bust=.9),
 "f3": dict(sh=1.0, ch=1.08, wa=1.10, hi=1.26, he=1.22, dep=1.18, arm=1.08, leg=1.20, up=0., feet=1.1, neck=.9, bust=1.2)}
def joint(a, b, l0, l1, way):
    dx, dy = b[0] - a[0], b[1] - a[1]; D = sqrt(dx * dx + dy * dy) or 1; d = min(D, l0 + l1 - .02); k = (l0 * l0 - l1 * l1 + d * d) / (2 * d); u = sqrt(max(0, l0 * l0 - k * k)); return a[0] + dx / D * k - way * dy / D * u, a[1] + dy / D * k + way * dx / D * u
#          ankle f, height, pitch of the foot (+ toe up)
STRIDE = [(7.6, 3.4, .45), (4.8, 2.6, 0), (0, 2.6, 0), (-6, 4.4, -.75), (-5, 7.6, -.8), (3, 5.4, -.05)]
SWING = [-5.5, -3.6, 0, 5.5, 3.6, 0]
class Pose:
    """Where the feet and hands are, in (forward, to its own left, up). side 1 is its own left (the lantern), -1 its right."""
    def __init__(p, anim, k, m):
        p.anim, p.k, p.walk = anim, k, anim == "walk"; w = max(m["sh"], m["hi"] * .97); ft = m["feet"]
        if p.walk:
            p.bob = [.5, 1, 0, .5, 1, 0][k]; p.breath = 0; p.ph = [1, .7, 0, -1, -.7, 0][k]; p.air = [1, 1.3, 1.1, 1, 1.3, 1.1][k]; p.sway = [-1, -.6, .4, 1, .6, -.4][k]; p.lean = 0; p.legs = {}; p.hands = {}
            for side, q in ((1, k), (-1, (k + 3) % 6)): f, h, r = STRIDE[q]; p.legs[side] = (f, side * 2.2 * ft, h, r); p.hands[side] = (SWING[q] * (.8 if side == -1 else 1) + 1.3, side * 7.6 * w, 19.8 + m["up"] + abs(SWING[q]) * .3)
        else:
            t = [0, .5, 1, .5][k]; p.bob = 0; p.breath = t * .5; p.ph = 0; p.air = [.1, .25, .4, .3][k]; p.sway = [0, .15, .3, .2][k]; p.lean = -.7
            p.legs = {1: (3.4, 4.1 * ft, 2.6, 0), -1: (-1, -2.7 * ft, 2.6, 0)}; p.hands = {1: (3.2, 8 * w, 19.4 + m["up"] + t * .3), -1: (.9, -7.6 * w, 20.1 + m["up"] + t * .4)}
HS = .83                                                   # heads and hair are drawn at 1; this is their size on the body
class Figure:
    """Everything a part needs to know: g.face, g.p (pose), g.m (measures), g.sex, g.limb[side], g.leg[side], and the frames that place your drawing:
    g.chest(points) for clothes above the belt, g.hips(points) below it, g.head(points) for hair and beards. You draw for m2; the frames fit it to the others."""
    def __init__(g, body, face, anim, k):
        g.body, g.face, g.sex, g.m = body, face, body[0], BODIES[body]; m = g.m; g.p = p = Pose(anim, k, m); g.air, g.sway, g.ph = p.air, p.sway, p.ph; g.turn = {"s": 1, "se": .6, "e": 0, "ne": -.6, "n": -1}[face]; g.limb, g.leg = {}, {}
        mix = {"s": 0, "n": 0, "se": .35, "ne": .35, "e": 1}[face]; g._k = [(24, (m["neck"] + m["sh"]) / 2), (28, m["sh"]), (31.5, m["ch"]), (36.3, m["wa"]), (40.5, m["hi"]), (51, m["he"])]; g._k = [(y, k_ * (1 - mix) + (1 + (m["dep"] - 1) * (1 if y < 38 else .7)) * mix) for y, k_ in g._k]
        for side in (1, -1): g._arm(side); g._leg(side)
        ox, oy = p.lean * g.turn * .2, p.bob - p.breath - m["up"] - .9; g.head_at = (round(ox * S) / S, round(oy * S) / S)     # whole pixels, so hair fits in every frame
    def wide(g, y): return float(np.interp(y, [a for a, _ in g._k], [b for _, b in g._k]))
    def _y(g, y, br=0.): u = g.m["up"]; return (60 - (60 - y) * (24 + u) / 24 if y > 36 else y - u) + (g.p.bob if y < 48 else g.p.bob * .6) - br
    def hips(g, *q): return [(a[0] * g.wide(a[1]) + g.p.lean * g.turn, g._y(a[1]), *a[2:]) for a in q]
    def chest(g, *q): return [(a[0] * g.wide(a[1]) + g.p.lean * g.turn * .6, g._y(a[1], g.p.breath * .5), *a[2:]) for a in q]
    def head(g, *q): return [(a[0] * HS + g.head_at[0], 24.8 + (a[1] - 24.8) * HS + g.head_at[1], *a[2:]) for a in q]
    def at(g, f, s, h): a, b = FWD[g.face], LEFT[g.face]; return f * a[0] + s * b[0], 60 - h + f * a[1] + s * b[1]
    def far(g, side): return side == 1 and g.face in ("se", "e", "ne")
    def _arm(g, side):
        p, m = g.p, g.m; f, s, h = p.hands[side]; sh = (0, 32.4 + m["up"] - p.bob + p.breath * .5); ef, eh = joint(sh, (f, h + 1.2), 7.6, 6.6, -1); w = 6.5 * m["sh"]; L = p.lean * g.turn * .6
        A, E, Q = g.at(0, side * w, sh[1]), g.at(ef, (side * w + s) / 2 + side * 1.0, eh), g.at(f, s, h + 1.2); A = (A[0] + L, A[1]); d = np.array([Q[0] - E[0], Q[1] - E[1]]); d = d / max(np.hypot(*d), .1)
        g.limb[side] = dict(shoulder=A, elbow=E, wrist=Q, dir=tuple(d), r=m["arm"], dim=-.12 if g.far(side) else 0., far=g.far(side), mid=lambda t: (E[0] + (Q[0] - E[0]) * t, E[1] + (Q[1] - E[1]) * t))
    def _leg(g, side):
        p, m = g.p, g.m; f, s, h, pitch = p.legs[side]; hip = (0, 23.2 + m["up"] - p.bob); l = 10.5 + m["up"] / 2; kf, kh = joint(hip, (f, h), l, l, 1); w = side * 2.3 * m["hi"]
        H_, K, A = g.at(0, w, hip[1]), g.at(kf, (s + w) / 2 + side * .3, kh), g.at(f, s, h); H_ = (H_[0] + p.lean * g.turn, H_[1])
        g.leg[side] = dict(hip=H_, knee=K, ankle=A, r=m["leg"], dim=-.13 if g.far(side) else 0., f=f, s=s, h=h, pitch=pitch, shin=lambda t: (K[0] + (A[0] - K[0]) * t, K[1] + (A[1] - K[1]) * t))
# ---- things every outfit may use ----------------------------------------------------------------------------------------------
def trousers(b, g, side, stuff="trousers"):
    l = g.leg[side]; K = l["knee"]; b.lay(Form(stuff, bias=l["dim"]).tube([l["hip"], K, l["shin"](.45)], [2.9 * l["r"], 2.2 * l["r"], 1.9 * l["r"]]).fold([(K[0] - 2, K[1] - 2), (K[0] + 2, K[1] - 1)], .5, -.2))
def boot(b, g, side, stuff="boot", top=.3, cuff="leather"):
    """A boot from `top` (0 the knee, 1 the ankle) down, with a turned cuff (or cuff=None)."""
    l = g.leg[side]; A, K, r, dim, face = l["ankle"], l["knee"], l["r"], l["dim"], g.face; mid = l["shin"]; m0, m1 = mid(top), mid((top + 1) / 2 * .92); pitch = l["pitch"]; c, q = cos(pitch), sin(pitch); foot = Form(stuff, bias=dim); z = .55 + .45 * r
    if face in "sn":                                   # seen from the front: a broad toe cap; from behind: the heel
        n = face == "n"; drop = max(0, -pitch) * 1.4; x, y = A[0] + side * (.5 if not n else .2), A[1] + (.2 if n else 0); t = 3.9 - drop * .8 if not n else 2.5 - drop * .2; w = (1.95 if not n else 1.7) * z
        foot.shape([(x - 1.35 * z, y - 1.2), (x + 1.35 * z, y - 1.2), (x + w, y + t - 1.4), (x + w - .25, y + t, 1), (x - w + .25, y + t, 1), (x - w, y + t - 1.4)], 1.9, .95)
        if not n: foot.fold([(x - 1.6, y + t - 1.9), (x, y + t - 2.4), (x + 1.6, y + t - 1.9)], .3, -.3, 0)
    else:                                              # in profile: heel, instep and a round toe on a flat sole
        F = lambda u, v: g.at(l["f"] + z * (u * c - v * q), l["s"], l["h"] + u * q + v * c); e = face == "e"
        foot.tube([F(-.7, 1.2), F(-.4, -.8), F(1.2, -1.0), F(3.4 if e else 3.0, -1.35 if e else -.9)], [1.5 * z, 1.75 * z, 1.6 * z, 1.25 * z if e else 1.5 * z]); foot.tube([F(.1, .6), F(1.8, -.6)], [1.5 * z, 1.4 * z])
        if e: foot.shape([(*F(-2.0, -1.6), 1), (*F(-1.9, -2.6), 1), (*F(.2, -2.6), 1), (*F(.7, -2.3), 1), (*F(1.6, -2.6), 1), (*F(4.3, -2.55), 1), F(4.6, -1.8), (*F(3.6, -1.2), 1)], 1, .6)
    shaft = Form(stuff, bias=dim, line=0, shade=0).tube([m0, m1, A], [2.25 * r, 2.1 * r, 1.5 * r]).fold([(A[0] - 2, A[1] - 1.9), (A[0] + 1.6, A[1] - 1.2)], .5, -.3)
    if face in ("n", "ne"): b.lay(foot); b.lay(shaft)
    else: b.lay(shaft); foot.line = .12; foot.shade = 0; b.lay(foot)
    k = foot.on & ~np.roll(foot.on, -1, 0); b.L[k & (b.part == b.n)] = .1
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
    if side == 1: f.tube([tuple(e), tuple(e + (0, .8))], [1.5 * k, 1.3 * k]); b.lay(f); b.dab(e[0], e[1] - .3, "+.-..=\n.-.-.-\n-+-+-=\n=-=-=#", {})
    else:                                              # the fingers hang, whatever the forearm does
        d = v * .35 + (.1, .75); d = d / np.hypot(*d); e = w + v * .9 + d * .4; f = Form(stuff, line=.4, shade=.12).tube([tuple(w), tuple(e)], [1.15 * k, 1.4 * k]).tube([tuple(e), tuple(e + d * 1.5), tuple(e + d * 2.3 - v * .3)], [1.4 * k, 1.25 * k, .7 * k]); b.lay(f)
        b.dab(e[0] + d[0] * 1.3, e[1] + d[1] * 1.1, "+.-.-\n+-.-=\n.-.-=\n.=.=.", {}, on=stuff)
def lantern(b, g):
    """Wrought iron: a ring, a vented cap, a caged flame, a heavy foot. Always in the left hand."""
    a = g.limb[1]; dim = -.04 if a["far"] else 0; v = a["dir"]; x = round((a["wrist"][0] + v[0] * 1.5 + (0 if g.face in "sn" or not g.p.walk else [.6, .3, -.3, -.6, -.3, .3][g.p.k])) * 2) / 2; y = round((a["wrist"][1] + v[1] * 1.5 + .3) * 2) / 2; F = lambda **k: Form("iron", bias=dim, **k)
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
class Plain:                                               # what an outfit gets when it leaves a slot out
    @staticmethod
    def leg(b, g, side): trousers(b, g, side); boot(b, g, side)
    @staticmethod
    def arm(b, g, side): sleeve(b, g, side); bracer(b, g, side)
def outfit(n): return importlib.import_module(f"outfit_{n}")
def body(g, out):
    from heads import head, neck
    b = Board(); get = lambda n: getattr(out, n, None) or getattr(Plain, n, None); glove = getattr(out, "GLOVES", "skin")
    for w in ORDER[g.face].split():
        if w == "legs":
            for s in ((1, -1) if g.face not in "sn" else sorted((1, -1), key=lambda s: g.leg[s]["f"] * (1 if g.face == "s" else -1))): get("leg")(b, g, s)
        elif w == "L": get("arm")(b, g, 1); lantern(b, g); hand(b, g, 1, glove)
        elif w == "R": get("arm")(b, g, -1); hand(b, g, -1, glove)
        elif w == "neck": neck(b, g)
        elif w == "head": head(b, g)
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
def bake(folder, body="m2", outfit="1"):
    """One sheet as the game wants it: idle then walk, five rows each. Prints its atlas entry, with the pixel on the skull (crown, middle) for every frame."""
    name = f"{body}-{outfit}"; fr, head = {}, {}
    for a, n in FRAMES.items():
        for f in FACES:
            for i in range(n): g = Figure(body, f, a, i); fr[a, f, i] = body_picture(g, outfit); head[a, f, i] = g.head_at
    bb = [i.getbbox() for i in fr.values()]; m = max(max(CX - q[0], q[2] - CX) for q in bb); y0, y1 = min(q[1] for q in bb), max(q[3] for q in bb); w, h = 2 * m, y1 - y0; row = 0; im = Image.new("RGBA", (w * 6, h * 10)); anims, pts = {}, {}
    for a, n in FRAMES.items():
        anims[a] = dict(row=row, frames=n, fps=3.5 if a == "idle" else 9, loop=True); pts[a] = []
        for f in FACES:
            for i in range(n): im.paste(fr[a, f, i].crop((CX - m, y0, CX + m, y1)), (i * w, row * h)); ox, oy = head[a, f, i]; pts[a].append([int(m + ox * S), int(GY - 94 + oy * S - y0)])
            row += 1
    im.save(f"{folder}/keeper-{name}.png", optimize=True); import json; print(json.dumps({f"keeper/{name}": dict(image=f"art/keeper-{name}.png", w=w, h=h, foot=[m, GY - y0], dense=2, faces=5, anims=anims, head=pts)}))
def body_picture(g, o): return body(g, outfit(o)).done()
if __name__ == "__main__":
    a = dict(x.split("=") for x in sys.argv[3:])
    if sys.argv[1] == "show": show(sys.argv[2], **a)
    if sys.argv[1] == "body": person(a.get("body", "m2"), a.get("outfit", "1"), a.get("face", "s"), a.get("anim", "idle"), int(a.get("frame", 0)), int(a.get("hair", 0)), int(a.get("beard", 0))).save(sys.argv[2])
    if sys.argv[1] == "bake": bake(sys.argv[2], **a)
