"""python3 check.py   Joins hair to baked bodies the way the game does it, by the head points alone, and compares with the drawing tool. Says every frame that differs."""
import sys, json, tempfile; from keeper import *; import heads
def main():
    bad = n = 0
    for who in ("m1", "m3", "f2"):
        d = tempfile.mkdtemp(); e = bake(d, who, "1")[f"keeper/{who}-1"]; sheet = Image.open(f"{d}/keeper-{who}-1.png").convert("RGBA"); w, h = e["w"], e["h"]
        for fi, f in enumerate(FACES):
            g0 = Figure(who, f, "idle", 0); hair = style("hair", 1); rest = {q: on_head(g0, hair, q) for q in ("under", "over")}; at = (CX + int(g0.head_at[0] * S), GY + CROWN + int(g0.head_at[1] * S))
            for a, m in FRAMES.items():
                for k in range(m):
                    n += 1; r = e["anims"][a]["row"] + fi; cell = sheet.crop((k * w, r * h, (k + 1) * w, (r + 1) * h)); p = e["head"][a][fi][k]; im = Image.new("RGBA", (W, H)); dx, dy = CX - e["foot"][0], GY - e["foot"][1]
                    put = lambda q: im.alpha_composite(rest[q].transform((W, H), Image.AFFINE, (1, 0, at[0] - p[0] - dx, 0, 1, at[1] - p[1] - dy), Image.NEAREST))
                    put("under"); full = Image.new("RGBA", (W, H)); full.paste(cell, (dx, dy)); im.alpha_composite(full); put("over"); want = person(who, "1", f, a, k, hair=1); d_ = int((np.array(im) != np.array(want)).any(-1).sum())
                    if d_ > 0: bad += 1; print(who, f, a, k, d_, "pixels")
    print(f"{n} frames joined, {bad} differ")
main()
