"""python3 look.py out.png 3 4,7 0,40,76 [idle:0,walk:.5]: some kith in some facings, enlarged.
Any file here with KITH = {number: dict(make, size (w, h, foot from the top), grow, own (it poses itself when hurt, fainting or asleep))} joins in."""
import sys, time, importlib, numpy as np; from pathlib import Path; from PIL import Image; from pen import *
KITH = {}
for f in sorted(Path(__file__).parent.glob('*.py')):
    if f.stem not in ('pen', 'parts', 'look', 'bake', 'show') and '\nKITH =' in f.read_text(): KITH.update(importlib.import_module(f.stem).KITH)
SIZE = {n: k['size'] for n, k in KITH.items()}
def make(no, pose='idle', t=0):
    b = KITH[no]['make'](pose, t)
    for v in b.v: v[:, :3] *= KITH[no].get('grow', 1)
    return b
if __name__ == '__main__':
    out, z = sys.argv[1], int(sys.argv[2]); nos = [int(x) for x in sys.argv[3].split(',')]; yaws = [float(x) for x in sys.argv[4].split(',')]; poses = [(p.split(':')[0], float(p.split(':')[1])) for p in (sys.argv[5] if len(sys.argv) > 5 else 'idle:0').split(',')]; c = time.time(); rows = []; BG = (112, 158, 84, 255)
    for n in nos:
        for p, t in poses:
            w, h, f = SIZE[n]; r = [frame(make(n, p, t), y, w, h, (w // 2, f)) for y in yaws]; w, h = w * 2, h * 2; s = Image.new('RGBA', (w * len(r), h), BG)
            for i, im in enumerate(r): s.alpha_composite(im, (i * w, 0))
            rows.append(s)
    S = Image.new('RGBA', (max(r.width for r in rows), sum(r.height for r in rows)), BG); y = 0
    for r in rows: S.paste(r, (0, y)); y += r.height
    S.resize((S.width * z, S.height * z), 0).convert('RGB').save(out); print(S.size, f'{time.time() - c:.1f}s')
