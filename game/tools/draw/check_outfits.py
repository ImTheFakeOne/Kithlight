"""python3 check_outfits.py <folder> [outfits=2,3,4,5] [anim=sit,run]: draws outfits on every body, facing, movement and frame. Looks for colours outside the zones, half-clear pixels,
anything cut off by the board, crumbs that hang loose, and base colours left behind after recolouring; saves sheets to look at."""
import sys, os; from multiprocessing import Pool; from keeper import *
hx = lambda c: tuple(int(c[i:i+2], 16) for i in (0, 2, 4)); ALL = {hx(c) for z in ZONES.values() for c in z}; DYE = ["main", "trim", "leather", "metal", "skin", "eyes"]
def tint(z, k):
    """Three far-apart sets of eight: red, green, violet; dark to light like the base."""
    hue = [(1, .28, .2), (.35, .95, .3), (.75, .4, 1)][k]; return [tuple(int(min(255, (22 + 27 * i) * h + (i > 5) * 30 + 6)) for h in hue) for i in range(8)]
def work(a):
    o, q, f, m, k = a; im = person(q, str(o), f, m, k, 0, 0); A = np.array(im); on = A[..., 3] > 0; bad = []
    if set(np.unique(A[..., 3])) - {0, 255}: bad.append("half-clear pixels")
    if {tuple(c) for c in A[on][:, :3].tolist()} - ALL: bad.append("colour outside the zones")
    if on[0].any() or on[-1].any() or on[:, 0].any() or on[:, -1].any(): bad.append("cut off by the board")
    lab, n = nd.label(on, np.ones((3, 3))); s = np.bincount(lab.ravel())[1:]; crumbs = [int(x) for x in s if x < 12]
    if crumbs: bad.append(f"loose crumbs {crumbs}")
    return a, bad, A
if __name__ == "__main__":
    out = sys.argv[1]; os.makedirs(out, exist_ok=True); O = dict(a.split("=") for a in sys.argv[2:]); L = [int(x) for x in O.get("outfits", "2,3,4,5").split(",")]; MOVES = O["anim"].split(",") if "anim" in O else list(FRAMES); jobs = [(o, q, f, m, k) for o in L for q in BODIES for f in FACES for m in MOVES for k in range(FRAMES[m])]
    with Pool(2) as p: res = {a: (bad, A) for a, bad, A in p.imap_unordered(work, jobs, 8)}
    print(len(res), "pictures;", "movements", {m: FRAMES[m] for m in MOVES}); faults = [(a, b) for a, (b, _) in sorted(res.items()) if b]; print(len(faults), "with faults"); [print(*a, *b) for a, b in faults[:24]]
    base = {z: [hx(c) for c in ZONES[z][1:]] for z in ZONES}; left = 0; missing = []
    for a, (_, A) in res.items():
        rgb = A[..., :3].astype(int) @ [65536, 256, 1]; on = A[..., 3] > 0
        for z in DYE:
            olds = [r * 65536 + g * 256 + b for r, g, b in base[z]]; hit = np.isin(rgb, olds) & on
            if not hit.any() and z in ("main", "trim", "leather", "metal") : missing.append((a[0], z))
            for t in range(3):
                n = rgb.copy()
                for u, v in zip(olds, tint(z, t)): n[rgb == u] = v[0] * 65536 + v[1] * 256 + v[2]
                left += int((np.isin(n, olds) & on).sum())
    print("old colour left behind after dyeing each zone three ways:", left, "pixels; outfits lacking a zone somewhere:", sorted(set(missing)))
    if not {"idle", "walk"} <= set(MOVES): sys.exit()
    B = (4, 8, 132, 152); w, h = B[2] - B[0], B[3] - B[1]
    for o in L:
        S = Image.new("RGBA", (w * 6, h * 5), (123, 151, 92, 255)); W_ = Image.new("RGBA", (w * 6, h * 5), (123, 151, 92, 255)); D = Image.new("RGBA", (w * 12, h * 1), (123, 151, 92, 255))
        for i, q in enumerate(BODIES):
            for j, f in enumerate(FACES): S.alpha_composite(Image.fromarray(res[o, q, f, "idle", 0][1]).crop(B), (i * w, j * h))
        for k in range(6):
            for j, f in enumerate(FACES): W_.alpha_composite(Image.fromarray(res[o, "m2" if k % 2 == 0 else "f2", f, "walk", k][1]).crop(B), (k * w, j * h))
        for i, (z, t) in enumerate((z, t) for z in ("main", "trim", "leather", "metal") for t in range(3)):
            A = res[o, "m2", "s", "idle", 0][1].copy(); old = A[..., :3].copy()
            for u, v in zip(base[z], tint(z, t)): A[(old == u).all(-1), :3] = v
            D.alpha_composite(Image.fromarray(A).crop(B), (i * w, 0))
        for n, i in (("bodies", S), ("walk", W_), ("dyes", D)): i.convert("RGB").resize((i.width * 2, i.height * 2), 0).save(f"{out}/{o}-{n}.png")
