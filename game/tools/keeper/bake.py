"""Turns the drawings into what the game loads: game/art/keeper/*.png and atlas.json, in the format of docs/KEEPER.md.
python3 game/tools/keeper/bake.py                       everything: 60 figures, 40 heads of hair and beards, the portraits (many minutes)
python3 game/tools/keeper/bake.py quick                 everything, but only standing, walking and running
python3 game/tools/keeper/bake.py missing               what the atlas hasn't got yet, after a bake that was stopped or quick
python3 game/tools/keeper/bake.py m2-1 hair-5-f face    only these ('face' is every portrait part); the rest of the atlas stays
Figures, hair and beards are drawn by game/tools/draw, portraits by game/tools/faces (run its export.py first: this reads game/art/face)."""
import json, os, sys, glob, re
os.environ.setdefault('OPENBLAS_NUM_THREADS', '1')                    # one process a core is enough
import numpy as np
from PIL import Image
HERE = os.path.dirname(os.path.abspath(__file__)); ART = os.path.join(HERE, "../../art"); OUT = os.path.join(ART, "keeper"); sys.path.insert(0, os.path.join(HERE, "../draw")); sys.path.insert(0, HERE)
import colours
def loop(row, frames, fps, go=True): return dict(row=row, frames=frames, fps=fps, loop=go)
GLOW = colours.DRAWN["glow"]                                                 # the lantern's flame: these exact colours stay lit at night
MOVING = ("walk", "run", "throw")                                          # as in game/src/play/keeper-look.js: hair shows `sway` for these, `rest` for the others
QUICK = ("idle", "walk", "run")                                            # drawn first; until the rest is there it shows the rows of idle
def movements(K, quick):
    """Which movements get rows, and the atlas's list of all of them."""
    drawn = [a for a in K.FRAMES if not quick or a in QUICK]; row = {a: i * 5 for i, a in enumerate(drawn)}; return drawn, {a: loop(row.get(a, 0), min(m, K.FRAMES["idle"]) if a not in row else m, K.FPS[a], a != "throw") for a, m in K.FRAMES.items()}
def save(name, rows):
    """Rows of frames as one picture with a palette: exact colours, small files."""
    h, w = rows[0][0].shape[:2]; n = max(map(len, rows)); a = np.zeros((h * len(rows), w * n, 4), np.uint8)
    for j, r in enumerate(rows):
        for i, c in enumerate(r): a[j * h:(j + 1) * h, i * w:(i + 1) * w] = c
    assert set(np.unique(a[..., 3])) <= {0, 255}, f"{name}: half-transparent pixels"; a[a[..., 3] == 0] = 0; v = a[..., 0].astype(int) << 16 | a[..., 1].astype(int) << 8 | a[..., 2]; v[a[..., 3] == 0] = -1; u, ix = np.unique(np.append(v, -1), return_inverse=True); ix = ix[:-1].reshape(v.shape); im = None
    if len(u) <= 256: im = Image.fromarray(ix.astype(np.uint8), "P"); im.putpalette(b"".join(bytes([c >> 16 & 255, c >> 8 & 255, c & 255]) if c >= 0 else b"\0\0\0" for c in u.tolist())); im.save(f"{OUT}/{name}.png", transparency=0, optimize=True)
    else: Image.fromarray(a, "RGBA").save(f"{OUT}/{name}.png", optimize=True)
    return f"art/keeper/{name}.png"
def trim(frames, foot, even=True):
    """The smallest frame that holds them all: left, top, right, bottom. The middle stays the middle."""
    on = np.any([f[..., 3] > 0 for f in frames], 0); ys, xs = np.where(on.any(1))[0], np.where(on.any(0))[0]
    if not len(ys): return foot[0] - 1, foot[1] - 1, foot[0] + 1, foot[1] + 1
    m = max(foot[0] - xs[0], xs[-1] + 1 - foot[0]); return foot[0] - m, ys[0], foot[0] + m, ys[-1] + 1
def spot(K, g): ox, oy = g.head_at; return int(K.CX + ox * K.S), int(K.GY + K.CROWN + oy * K.S)            # the crown, on the drawing board
def figure(body, n, quick=False):
    import keeper as K
    fr, at = {}, {}; drawn, anims = movements(K, quick)
    for a in drawn:
        for f in K.FACES:
            for i in range(K.FRAMES[a]): g = K.Figure(body, f, a, i); fr[a, f, i] = np.array(K.body(g, K.outfit(n)).done()); at[a, f, i] = spot(K, g)
    x0, y0, x1, y1 = trim(list(fr.values()), (K.CX, K.GY)); rows = [[fr[a, f, i][y0:y1, x0:x1] for i in range(K.FRAMES[a])] for a in drawn for f in K.FACES]
    return f"keeper/{body}-{n}", dict(image=save(f"{body}-{n}", rows), w=int(x1 - x0), h=int(y1 - y0), foot=[int(K.CX - x0), int(K.GY - y0)], faces=5, dense=2, anims=anims, head={a: [[[int(at[a, f, i][0] - x0), int(at[a, f, i][1] - y0)] for i in range(K.FRAMES[a])] for f in K.FACES] for a in drawn}, glow=GLOW, **({"quick": True} if quick else {}))
def on_head(kind, n, sex):
    """Hair or a beard, moved so that the head point is always the same pixel. What never moves is kept once, and a movement gets rows of its own only where it differs from resting or walking."""
    import keeper as K
    draw, home, sets, L = K.style(kind, n), (K.CX, K.GY + K.CROWN), {}, ("over", "under")
    poses = {}
    def get(layer, a, f, i):
        """Each pose of the head is drawn once: a head is moved, never changed, and long hair follows the same half steps of sway and air as in hair.py."""
        g = K.Figure(sex + "2", f, a, i); k = layer, f, round(g.sway * 2), round(g.air * 2) if g.p.walk else 0
        if k not in poses: x, y = spot(K, g); poses[k] = np.roll(np.array(K.on_head(g, draw, layer)), (home[1] - y, home[0] - x), (0, 1))
        return poses[k]
    probe = [("idle", 0), ("idle", 2), ("walk", 0), ("walk", 3)]; seen = {(l, f): [get(l, a, f, i) for a, i in probe] for l in L for f in ("s", "e")}; still = all(np.array_equal(v[0], q) for v in seen.values() for q in v); blank = not any(q[..., 3].any() for f in ("s", "e") for q in seen["under", f])
    for layer in L:
        for a, m in K.FRAMES.items():
            for f in K.FACES:
                for i in range(m): sets[layer, a, f, i] = seen["under", "s"][0] if layer == "under" and blank else get(layer, "idle", f, 0) if still else get(layer, a, f, i)
    under = any(v[..., 3].any() for k, v in sets.items() if k[0] == "under"); layers = L[:1 + under]
    many = lambda a: 1 if all(np.array_equal(sets[l, a, f, 0], sets[l, a, f, i]) for l in layers for f in K.FACES for i in range(K.FRAMES[a])) else K.FRAMES[a]
    like = lambda a, b, c: all(np.array_equal(sets[l, a, f, i], sets[l, b, f, i * c // K.FRAMES[a] % c]) for l in layers for f in K.FACES for i in range(K.FRAMES[a]))
    how = [("rest", "idle", many("idle"))]
    if not like("walk", "idle", how[0][2]): how.append(("sway", "walk", many("walk")))
    for a in K.FRAMES:
        q = how[1] if a in MOVING and len(how) > 1 and how[1][0] == "sway" else how[0]
        if a not in ("idle", "walk") and not like(a, q[1], q[2]): how.append((a, a, many(a)))
    x0, y0, x1, y1 = trim(list(sets.values()), home); rows = [[sets[l, a, f, i][y0:y1, x0:x1] for i in range(c)] for l in layers for _, a, c in how for f in K.FACES]; p = [int(home[0] - x0), int(home[1] - y0)]
    return f"keeper/{kind}-{n}-{sex}", dict(image=save(f"{kind}-{n}-{sex}", rows), w=int(x1 - x0), h=int(y1 - y0), foot=p, head=p, faces=5, dense=2, anims={k: loop(j * 5, c, K.FPS[a], a != "throw") for j, (k, a, c) in enumerate(how)}, **({"under": 5 * len(how)} if under else {}))
def shades():
    """The portraits have ramps of their own, from nearly black: each of their steps goes to the step of ours (outline first) that is nearest, never two to the same."""
    base = json.load(open(os.path.join(ART, "face/face.json")))["base"]; rgb = lambda c: np.array([int(c[i:i + 2], 16) for i in (1, 3, 5)], float); out = {}
    for z in colours.ZONES:
        a, b = [rgb(c) for c in base[z]], [rgb(c) for c in [colours.LINE[z], *colours.BASE[z]]]; best = {(-1, -1): (0, [])}
        for i, c in enumerate(a): best = {(i, j): min((s + float(((c - b[j]) ** 2).sum()), l + [j]) for (_, k), (s, l) in best.items() if k < j) for j in range(i, len(b)) if any(k < j for _, k in best)}
        for c, j in zip(base[z], min(best.values())[1]): out[c.lower()] = [colours.LINE[z], *colours.BASE[z]][j]
    return out
def portrait(name, to):
    a = np.array(Image.open(os.path.join(ART, "face", name + ".png")).convert("RGBA")); v = a[..., 0].astype(int) << 16 | a[..., 1].astype(int) << 8 | a[..., 2]; b = a.copy()
    for c, d in to.items(): b[(v == int(c[1:], 16)) & (a[..., 3] > 0), :3] = [int(d[i:i + 2], 16) for i in (1, 3, 5)]
    cells = [b[:, x:x + 128] for x in range(0, b.shape[1], 128)]; d = dict(w=128, h=128, foot=[64, 128], faces=1, dense=2); kind = name.split("-")[0]; moods = dict(plain=0, glad=1, sad=2, cross=3)
    if kind in ("hair", "collar"): under, over = cells; k = under[..., 3].any(); rows = [[over]] + [[under]] * bool(k); d.update({"under": 1} if k else {})
    else: rows = [cells]; d.update(moods=moods) if len(cells) == 4 else None
    return "portrait/keeper-" + name, dict(image=save("face-" + name, rows), anims=dict(idle=loop(0, len(rows[0]), 1)), **d)
def job(a):
    f, *x = a
    try: return f(*x)
    except Exception as e: return "-".join(map(str, x[:3])), f"{type(e).__name__}: {e}"
if __name__ == "__main__":
    only = sys.argv[1:]; quick = "quick" in only; only = [k for k in only if k != "quick"]; os.makedirs(OUT, exist_ok=True); to = shades(); path = os.path.join(OUT, "atlas.json"); old = json.load(open(path)) if os.path.exists(path) else {}; rest = only == ["missing"]
    jobs = {f"{k}-{n}-{s}": (on_head, k, n, s) for k in ("hair", "beard") for n in range(1, 11) for s in "mf"}; jobs.update({f"{b}-{n}": (figure, b, n, quick) for pair in (("m2", "f2"), ("m1", "f1", "m3", "f3")) for n in range(1, 11) for b in pair})
    lacks = lambda k: f"keeper/{k}" not in old or not quick and old[f"keeper/{k}"].get("quick"); want = [j for k, j in jobs.items() if not only or k in only or rest and lacks(k)]
    if not only or "face" in only or rest and "portrait/keeper-head-m" not in old: want += [(portrait, os.path.basename(f)[:-4], to) for f in sorted(glob.glob(os.path.join(ART, "face/*.png")))]
    from multiprocessing import Pool
    key = lambda k: [int(t) if t.isdigit() else t for t in re.split(r"(\d+)", k)]; bad = []
    def write(): open(path, "w").write("{\n" + ",\n".join(f'"{k}": {json.dumps(old[k], separators=(",", ":"))}' for k in sorted(old, key=key)) + "\n}\n")
    with Pool(int(os.environ.get('JOBS', os.cpu_count()))) as p:
        for name, d in p.imap_unordered(job, want):
            if isinstance(d, str): bad.append(name); print(f"  not baked, {name}: {d}", flush=True); continue        # the old one stays, or it isn't offered
            old[name] = d; write()
    print(len(want) - len(bad), "baked,", len(bad), "not,", len(old), "in the atlas,", sum(os.path.getsize(f) for f in glob.glob(OUT + "/*.png")) // 1024, "KB"); sys.exit(1 if bad else 0)
