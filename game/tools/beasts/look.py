import sys, numpy as np, time, importlib; from PIL import Image; from pen import *
import kiln
try: import stag
except ImportError: stag = None
GROW = {1: 1, 2: 1, 3: .88, 9: .94}
def make(no, pose='idle', t=0):
    b = stag.thornwold(pose, t) if no == 9 else kiln.beetle(no, pose, t)
    for v in b.v: v[:, :3] *= GROW[no]
    return b
SIZE = {1: (64, 52, 40), 2: (110, 84, 62), 3: (170, 136, 100), 9: (150, 150, 122)}
if __name__ == '__main__':
    out, z = sys.argv[1], int(sys.argv[2]); nos = [int(x) for x in sys.argv[3].split(',')]; yaws = [float(x) for x in sys.argv[4].split(',')]; poses = [(p.split(':')[0], float(p.split(':')[1])) for p in (sys.argv[5] if len(sys.argv) > 5 else 'idle:0').split(',')]; c = time.time()
    rows = []
    for n in nos:
        w, h, f = SIZE[n]; r = [frame(make(n, p, t), y, w, h, (w // 2, f)) for p, t in poses for y in yaws]; w, h = w * 2, h * 2; s = Image.new('RGBA', (w * len(r), h), (122, 150, 90, 255))
        for i, im in enumerate(r): s.alpha_composite(im, (i * w, 0))
        rows.append(s)
    S = Image.new('RGBA', (max(r.width for r in rows), sum(r.height for r in rows)), (122, 150, 90, 255)); y = 0
    for r in rows: S.paste(r, (0, y)); y += r.height
    S.resize((S.width * z, S.height * z), 0).convert('RGB').save(out); print(S.size, f'{time.time() - c:.1f}s')
