"""The people of the road, drawn whole: body, clothes, head, hair and hat in one file each, folk_<name>.py, in their own fixed colours.
python3 folk.py show out.png hodge,etta [anim=idle|walk|talk|turn] [zoom=4]     turn: five facings standing; idle, walk, talk: every frame of three facings
python3 folk.py bake <folder> hodge,etta                                        the game's sheets, folk-<name>.png, and their atlas entries

A person's file has: BODY (measures as in BODIES, and sex, size, stride, jaw, face, edge, pose), COLOURS (zone -> six colours dark to light, as in tools/faces),
and the same slots as an outfit, with two more: on_head(b, g) for hair, beard and hat, held(b, g, side) for what is in a hand.
Somebody who isn't built like a person has figure(face, anim, k) instead, and returns a finished picture."""
from keeper import *
import keeper
MOVES = dict(idle=(4, 3.5), walk=(6, 9), talk=(2, 5))
_mix = lambda a, b, t: "".join(f"{round((int(a[i:i+2], 16) ** 2 * (1 - t) + int(b[i:i+2], 16) ** 2 * t) ** .5):02x}" for i in (0, 2, 4))
def tones(s):
    """Six colours, dark to light, into an outline and eight steps."""
    c = s.split(); q = [_mix(c[0], c[1], .55)] + c[1:]; n = len(q) - 1; at = lambda t: _mix(q[min(int(t), n - 1)], q[min(int(t), n - 1) + 1], t - min(int(t), n - 1)); return [c[0]] + [at(t) for t in np.linspace(0, n, 8)]
def stuff(name, colours, bias=-.05, **k): zone(name, *tones(colours)); mat(name, name, bias, **k)
def person_of(name):
    m = importlib.import_module(f"folk_{name}")
    if hasattr(m, "BODY"): BODIES[name] = dict(dict(sex="m", sh=1., ch=1., wa=1., hi=1., he=1., dep=1., arm=1., leg=1., up=1.2, feet=1., neck=1., bust=0), **m.BODY)
    if getattr(m, "on_head", None) and m.on_head.__module__ == m.__name__: m.crown = m.on_head     # not keeper.on_head, which comes along with the import
    return m
def recolour(im, colours):
    """Every zone's exact colours into this person's own."""
    a = np.array(im); v = a[..., 0].astype(int) << 16 | a[..., 1].astype(int) << 8 | a[..., 2]; o = a.copy()
    for z, s in colours.items():
        for c, d in zip(ZONES[z], tones(s)): o[(v == int(c, 16)) & (a[..., 3] > 0), :3] = [int(d[i:i + 2], 16) for i in (0, 2, 4)]
    return Image.fromarray(o, "RGBA")
def picture(name, face, anim="idle", k=0):
    m = person_of(name)
    if hasattr(m, "figure"): return m.figure(face, anim, k)
    return recolour(body(Figure(name, face, anim, k), m).done(), m.COLOURS)
def bake(folder, name):
    import json, os; os.makedirs(folder, exist_ok=True); fr = {(a, f, i): picture(name, f, a, i) for a, (n, _) in MOVES.items() for f in FACES for i in range(n)}
    bb = [i.getbbox() for i in fr.values()]; m = max(max(CX - q[0], q[2] - CX) for q in bb); y0, y1 = min(q[1] for q in bb), max(q[3] for q in bb); w, h = 2 * m, y1 - y0; im = Image.new("RGBA", (w * 6, h * 15)); anims = {}; row = 0
    for a, (n, fps) in MOVES.items():
        anims[a] = dict(row=row, frames=n, fps=fps, loop=True)
        for f in FACES:
            for i in range(n): im.paste(fr[a, f, i].crop((CX - m, y0, CX + m, y1)), (i * w, row * h))
            row += 1
    keeper.picture_file(im, f"{folder}/folk-{name}.png"); e = {f"folk/{name}": dict(image=f"art/folk-{name}.png", w=w, h=h, foot=[m, GY - y0], dense=2, faces=5, anims=anims)}; open(f"{folder}/folk-{name}.json", "w").write(json.dumps(e)); return e
def show(path, names, anim="turn", zoom="4"):
    names = names.split(","); box = (8, 14, 128, 150); w, h = box[2] - box[0], box[3] - box[1]; rows = [[(n, f, "idle", 0) for f in FACES] for n in names] if anim == "turn" else [[(n, f, anim, i) for i in range(MOVES[anim][0])] for n in names for f in ("s", "e", "ne")]
    im = Image.new("RGBA", (w * max(map(len, rows)), h * len(rows)), (123, 151, 92, 255))
    for r, row in enumerate(rows):
        for i, c in enumerate(row): im.alpha_composite(picture(*c).crop(box), (i * w, r * h))
    im.resize((im.width * int(zoom), im.height * int(zoom)), 0).save(path)
# ---- clothes that more than one of them wears ------------------------------------------------------------------------------------
def bodice(b, g, stuff="main", bust=True, line=.34):
    """A plain upper body from collar to belt, for all five facings. Returns the form, for whoever wants its outline."""
    P, face = g.chest, g.face; c = Form(stuff, line=line)
    if face == "s": c.shape(P((-2.8, 24.6), (2.8, 24.6), (5.6, 25.8), (7.3, 28), (6.8, 31.5), (5.4, 37.4, 1), (-5.4, 37.4, 1), (-6.8, 31.5), (-7.3, 28), (-5.6, 25.8)), 6, .8)
    elif face == "se": c.shape(P((-3.4, 24.6), (3, 24.8), (5.4, 26.6), (6.3, 29), (6, 32), (5, 37.4, 1), (-4.6, 37.4, 1), (-5.8, 32), (-6.4, 28.4), (-5.4, 25.8)), 5.6, .85)
    elif face == "e": c.shape(P((-2.4, 24.6), (1.8, 24.8), (3.8, 27), (4.7, 30.2), (4.2, 33.5), (3.8, 37.4, 1), (-3.6, 37.4, 1), (-4.6, 33), (-5, 28.6), (-4, 25.8)), 4.6, .9)
    else: w = 7.3 if face == "n" else 6.4; c.shape(P((-3, 24.6), (3, 24.6), (w - 2, 25.8), (w, 28.2), (w - .8, 32), (5.2, 37.4, 1), (-5.1, 37.4, 1), (.8 - w, 32), (-w, 28.2), (2 - w, 25.8)), 6, .8)
    c.slope(-.05, -.04, (0, 30)); k = g.m["bust"] if bust else 0
    if face in ("s", "se"): c.fold(P((-5, 29.5), (-3.8, 33), (-3.6, 37)), .7, .4)
    if k and face in ("s", "se"):
        for x in ((-3.4, 3.4) if face == "s" else (-1.4, 3.8)): c.fold(P((x - 2.4, 31.6), (x, 32.8), (x + 2.4, 31.6)), .8, -.55 * k).fold(P((x - 1.6, 30), (x, 30.6), (x + 1.6, 29.8)), 1.2, .6 * k)
    b.lay(c); return c
def gown(b, g, stuff="main", hem=57, flare=3., folds=.8, waist=36):
    """A long skirt to the ankle, moved by the knees and the air. Returns the form."""
    P, face = g.hips, g.face; a, w, ph = g.air, g.sway, g.ph; z = abs(ph); W0 = dict(s=5.6, n=5.6, se=5, ne=5, e=4)[face]; R = W0 + flare; back = 0 if face in "sn" else .5 * a + .7 * z; front = 0 if face in "sn" else .9 * z; sw = w * .6 if face in "sn" else 0
    c = Form(stuff).shape(P((-W0, waist, 1), (W0, waist, 1), (W0 + flare * .55, 43), (R + front + sw, hem - 1, 1), (R * .5 + front * .5 + sw, hem + .5), (sw, hem + .9), (-R * .5 - back * .6 + sw, hem + .5), (-R - back + sw, hem - 1, 1), (-W0 - flare * .55, 43)), W0 * .95, .9).slope(-.04, -.035, (0, 45))
    for x, d, t in ((-.62, folds * .8, 1), (-.32, -folds, 0), (.02, folds * .7, 1), (.34, -folds * .9, 0), (.66, folds * .5, 1)): e = x * R + (front * .6 if x > .2 else -back * .6 if x < -.2 else 0) + sw; c.fold(P((x * W0, waist + 1), (x * (W0 + flare * .5), 44), (e, hem + .6)), .85, d, t)
    b.lay(c); return c
def shoes(b, g, side, stuff="boot"): boot(b, g, side, stuff, top=.55, cuff=None)
def own_hair(b, g, key, make, zone="hair", layer="over"):
    """Hair or a beard of one's own, made of the barber's locks: make() returns strands.Hair on HEADS[g.sex]."""
    from strands import lay; from hair import HEADS
    lay(b, g, lambda: make(HEADS[g.sex]), (zone, key), zone, layer)
if __name__ == "__main__":
    a = dict(x.split("=") for x in sys.argv[4:])
    if sys.argv[1] == "show": show(sys.argv[2], sys.argv[3], **a)
    if sys.argv[1] == "bake": [print(n, *[f"{v['w']}x{v['h']}" for v in bake(sys.argv[2], n).values()]) for n in sys.argv[3].split(",")]
