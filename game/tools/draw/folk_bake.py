"""Sheets for people and animals whose movements differ from the usual three (Dot runs, the cat sleeps). Same names, rows and speeds as the atlas has now.
python3 folk_bake.py show out.png dot anim=run [faces=s,e] [zoom=4]
python3 folk_bake.py bake <folder> tam,dot,pip,cat,dog"""
import json, os; from folk import *
import folk
MOVE = dict(tam="idle:4:3.5 walk:6:9 talk:2:5", pip="idle:4:3.5 walk:6:9 talk:2:5", dot="idle:4:3.5 walk:6:9 talk:2:5 run:6:12", cat="idle:4:2.5 walk:6:9 sleep:4:1.5 stand:4:3", dog="idle:4:5 walk:6:9 run:6:13")
moves = lambda n: {a: (int(k), float(v)) for a, k, v in (q.split(":") for q in MOVE[n].split())}
def bake(folder, name):
    M = moves(name); os.makedirs(folder, exist_ok=True); fr = {(a, f, i): picture(name, f, a, i) for a, (n, _) in M.items() for f in FACES for i in range(n)}
    bb = [i.getbbox() for i in fr.values()]; m = max(max(CX - q[0], q[2] - CX) for q in bb); y0, y1 = min(q[1] for q in bb), max(q[3] for q in bb); w, h = 2 * m, y1 - y0; im = Image.new("RGBA", (w * max(n for n, _ in M.values()), h * 5 * len(M))); anims = {}; row = 0
    assert m < W // 2 and y0 > 0 and y1 < H, (name, "cut off by the board", m, y0, y1)
    for a, (n, fps) in M.items():
        anims[a] = dict(row=row, frames=n, fps=int(fps) if fps == int(fps) else fps, loop=True)
        for f in FACES:
            for i in range(n): im.paste(fr[a, f, i].crop((CX - m, y0, CX + m, y1)), (i * w, row * h))
            row += 1
    keeper.picture_file(im, f"{folder}/folk-{name}.png"); e = {f"folk/{name}": dict(image=f"art/folk-{name}.png", w=w, h=h, foot=[m, GY - y0], dense=2, faces=5, anims=anims)}; open(f"{folder}/folk-{name}.json", "w").write(json.dumps(e)); return e
def show(path, names, anim="turn", faces="s,se,e,ne,n", zoom="4", box="8,2,128,150", k="0"):
    box = [int(v) for v in box.split(",")]; w, h = box[2] - box[0], box[3] - box[1]; names = names.split(","); rows = []
    for n in names: rows += [[(n, f, a, int(k)) for f in FACES] for a in (["idle"] if anim == "turn" else anim[5:].split("+"))] if anim.startswith("turn") else [[(n, f, anim, i) for i in range(moves(n)[anim][0])] for f in faces.split(",")]
    im = Image.new("RGBA", (w * max(map(len, rows)), h * len(rows)), (123, 151, 92, 255))
    for r, row in enumerate(rows):
        for i, c in enumerate(row): im.alpha_composite(picture(*c).crop(box), (i * w, r * h))
    im.resize((im.width * int(zoom), im.height * int(zoom)), 0).save(path)
if __name__ == "__main__":
    a = dict(x.split("=") for x in sys.argv[4:])
    if sys.argv[1] == "show": show(sys.argv[2], sys.argv[3], **a)
    if sys.argv[1] == "bake": [print(n, *[f"{v['w']}x{v['h']} foot {v['foot']}" for v in bake(sys.argv[2], n).values()]) for n in sys.argv[3].split(",")]
