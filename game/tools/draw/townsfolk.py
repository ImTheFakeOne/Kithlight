"""The people of the land, drawn with the Keeper's tool: one file each, folk_<name>.py, on a body, a face and a walk of their own. See folk_corin.py.
python3 townsfolk.py show out.png name=corin,wenna [cells=s,e,e:walk:0,e:walk:3] [zoom=4]      cells: face[:movement[:frame]]
python3 townsfolk.py bake folder name=corin                                                    the game sheet and its atlas entry
A person's file says: SEX, BODY (measures as in keeper.BODIES), INK (colour zones: outline and 8 tones, only for this person), pose(p, m) (p.face is the way they look), maybe FACE and DABS (their
own brows, eyes and mouth, as in heads.py), and the slots of an outfit. Also: `hand(b, g, side)` (else a hanging hand), `beard(b, g)`, `hair(b, g, layer)`, `hat(b, g)`, `last(b, g)`.
g.at(forward, to the left, up) gives the place on the page of a point in the round: carry things by it and they turn with the body."""
import sys, os, importlib, json
import keeper, heads
from keeper import *
from outfit_6 import WAIST, BACK, bell, bodice, inside
zone("brass", "2a1410", "42250f", "6f4517", "9c6a20", "c8932f", "e9bd52", "f4d070", "fbe08e", "fff8d4"); mat("brass", "brass", -.02, (.26, 1.0), .985)
PLAIN = dict(DABS=dict(heads.D), FACE=dict(heads.FACE), ZONES=dict(ZONES)); GEM = dict(a=("brass", 8), b=("brass", 6), c=("brass", 3))
def tones(text, n=9):
    """An outline and eight tones, evenly between a few hand-picked colours (the portraits' ramps are written so)."""
    r = np.array([[int(c[i:i + 2], 16) for i in (0, 2, 4)] for c in text.split()], float); t = np.linspace(0, len(r) - 1, n); i = np.minimum(t.astype(int), len(r) - 2); k = (t - i)[:, None]; return " ".join("%02x%02x%02x" % tuple(int(v) for v in c) for c in np.round(np.sqrt(r[i] ** 2 * (1 - k) + r[i + 1] ** 2 * k)))
def cloth(name, text, bias=-.05, **k): zone(name, *tones(text).split()); mat(name, name, bias, **k)
def wrap(t, w, face):
    """Where a point on the front of the body lands on the page: t from -1 (its right side) over 0 (the middle) to 1, on a body w wide to each side."""
    y = dict(s=0, se=.62, e=np.pi / 2)[face]; return dict(s=1, se=.95, e=.74)[face] * w * np.sin(min(np.pi / 2, np.arcsin(np.clip(t, -1, 1)) + y))
def panel(g, rows, full=1.6):
    """A flat piece on the front (an apron, a bib): rows of (y, half its width, half the body's width there), top to bottom -> the points of its outline."""
    P = lambda y, t, w: g.hips((wrap(t, w, g.face), y, 1))[0]; return [P(y, -a / w, w) for y, a, w in rows] + [P(y, a / w, w) for y, a, w in rows[::-1]]
def person_file(name): return importlib.import_module("folk_" + name)
def ink(zones):
    """Give the zones other colours. Every stuff made of them follows."""
    for z, s in zones.items():
        s = s.split(); assert len(s) == 9, z; r = np.array([[int(c[i:i + 2], 16) for i in (0, 2, 4)] for c in s], np.uint8)
        for m in MATS:
            if m["zone"] == z: m["ramp"] = r
def stride(p, m, long=1., lift=1., swing=1., wide=1.):
    """The same walk, longer or shorter, livelier or more tired."""
    for s, (f, a, h, r) in list(p.legs.items()): p.legs[s] = (f * long, a * wide, 2.6 + (h - 2.6) * lift, r * lift)
    for s, (f, a, h) in list(p.hands.items()): p.hands[s] = (1.3 + (f - 1.3) * swing, a, h)
    p.ph *= long; p.bob *= .6 + .4 * long
class Walker(Figure):
    def __init__(g, who, face, anim, k):
        name = f"{who.SEX}-{who.__name__}"; BODIES[name] = who.BODY; real = keeper.Pose
        def pose(a, i, m): p = real(a, i, m); p.lamp = None; p.face = face; who.pose(p, m); return p
        keeper.Pose = pose
        try: super().__init__(name, face, anim, k)
        finally: keeper.Pose = real
        g.who = who
FOLK_ORDER = {"s": "back under legs skirt behind_neck torso belt gear neck L R shoulder collar head top", "se": "back L under legs skirt behind_neck torso belt gear neck R shoulder collar head top",
 "e": "L under legs skirt torso belt back gear neck R shoulder collar head top", "ne": "L legs skirt torso belt gear neck back R shoulder head collar top", "n": "legs skirt torso belt gear L R neck back shoulder head collar top"}
def paint(g):
    """The whole person on one board, farthest first."""
    who = g.who; get = lambda n: getattr(who, n, None); ink({z: " ".join(c) for z, c in PLAIN["ZONES"].items()}); ink(who.INK)
    heads.D.update(PLAIN["DABS"]); heads.D.update(get("DABS") or {}); heads.FACE.update(PLAIN["FACE"]); heads.FACE.update(get("FACE") or {}); b = Board()
    if get("hair"): who.hair(b, g, "under")
    for w in {**FOLK_ORDER, **(get("ORDER") or {})}[g.face].split():
        if w == "legs":
            for s in ((1, -1) if g.face not in "sn" else sorted((1, -1), key=lambda s: g.leg[s]["f"] * (1 if g.face == "s" else -1))): (get("leg") or Plain.leg)(b, g, s)
        elif w in ("L", "R"): s = 1 if w == "L" else -1; (get("arm") or Plain.arm)(b, g, s); (get("hand") or keeper.hand)(b, g, s)
        elif w == "neck": heads.neck(b, g)
        elif w == "head":
            heads.head(b, g)
            if get("beard") and g.face != "n": who.beard(b, g)
        elif get(w): get(w)(b, g)
    if get("hair"): who.hair(b, g, "over")
    for w in ("hat", "last"):
        if get(w): get(w)(b, g)
    return b.done()
def grip(b, g, side, stuff="skin"):
    """A fist round a staff or a strap."""
    a = g.limb[side]; v, w = np.array(a["dir"]), np.array(a["wrist"]); k = .55 + .45 * a["r"]; e = w + v * 1.5; b.lay(Form(stuff, line=.42, shade=.14, bias=a["dim"] * .5).tube([tuple(w), tuple(e)], [1.15 * k, 1.5 * k]).tube([tuple(e + (0, -.5)), tuple(e + (0, .7))], [1.45 * k, 1.35 * k])); b.dab(e[0], e[1] - .7, "+.-.=\n-.-.=\n+.-.=\n-.-.#", {}, on=stuff)
def below(b, g, y, draw):
    """Legs under a long skirt: draw them, and keep only what shows below y."""
    old = [a.copy() for a in (b.mat, b.L, b.fix, b.part)]; draw(); k = YY < px(0, g.hips((0, y))[0][1])[1]
    for a, o in zip((b.mat, b.L, b.fix, b.part), old): a[k] = o[k]
def forearm(b, g, side, start=.12):
    a = g.limb[side]; b.lay(Form("skin", bias=a["dim"], line=.36).tube([a["mid"](start), a["mid"](.45), a["wrist"]], [1.6 * a["r"], 1.55 * a["r"], 1.1 * (.4 + .6 * a["r"])]))
def cells(name, want): who = person_file(name); return [paint(Walker(who, c[0], c[1] if len(c) > 1 else "idle", int(c[2]) if len(c) > 2 else 0)) for c in (w.split(":") for w in want.split(","))]
ROOT = os.path.join(os.path.dirname(os.path.abspath(__file__)), "../../")
def today(name): return json.load(open(ROOT + "art/atlas.json"))["folk/" + name]
def show(path, name="corin", cells_="s,se,e,e:walk:0,e:walk:3", zoom="4", old="1", cols="1"):
    """New beside old: today's figure first, at twice its size, then the new one."""
    z = int(zoom); box = (8, 14, 132, 150); w, h = box[2] - box[0], box[3] - box[1]; names = name.split(","); n = len(cells_.split(",")) + int(old); nc = int(cols); im = Image.new("RGBA", (w * n * nc, h * -(-len(names) // nc)), (123, 151, 92, 255))
    for i, q in enumerate(names):
        x0, y0 = i % nc * n * w, i // nc * h
        if old == "1":
            e = today(q); d = 2 // e.get("dense", 1); o = Image.open(ROOT + e["image"]).convert("RGBA").crop((0, 0, e["w"], e["h"])).resize((e["w"] * d, e["h"] * d), 0); im.alpha_composite(o, (x0 + w // 2 - e["foot"][0] * d, max(0, y0 + GY - box[1] - e["foot"][1] * d)))
        for j, c in enumerate(cells(q, cells_)): im.alpha_composite(c.crop(box), (x0 + (j + int(old)) * w, y0))
    im.resize((im.width * z, im.height * z), 0).save(path)
def bake_folk(folder, name):
    """The sheet the game wants, with the movements of today's: five rows each (s se e ne n), and its atlas entry."""
    at = today(name)["anims"]; who = person_file(name); os.makedirs(folder, exist_ok=True); fr = {(a, f, i): paint(Walker(who, f, a, i)) for a in at for f in FACES for i in range(at[a]["frames"])}
    bb = [i.getbbox() for i in fr.values()]; m = max(max(CX - q[0], q[2] - CX) for q in bb); y0, y1 = min(q[1] for q in bb), max(q[3] for q in bb); w, h = 2 * m, y1 - y0; im = Image.new("RGBA", (w * max(v["frames"] for v in at.values()), h * 5 * len(at))); row = 0; anims = {}
    for a, v in at.items():
        anims[a] = {**v, "row": row}
        for f in FACES:
            for i in range(v["frames"]): im.paste(fr[a, f, i].crop((CX - m, y0, CX + m, y1)), (i * w, row * h))
            row += 1
    picture_file(im, f"{folder}/folk-{name}.png"); e = {f"folk/{name}": dict(image=f"art/folk-{name}.png", w=w, h=h, foot=[m, GY - y0], dense=2, faces=5, anims=anims)}; open(f"{folder}/folk-{name}.json", "w").write(json.dumps(e)); print(name, w, h); return e
if __name__ == "__main__":
    a = dict(x.split("=") for x in sys.argv[3:])
    if "cells" in a: a["cells_"] = a.pop("cells")
    if sys.argv[1] == "show": show(sys.argv[2], **a)
    if sys.argv[1] == "bake": [bake_folk(sys.argv[2], n) for n in a["name"].split(",")]
