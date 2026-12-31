"""python3 pair.py out.png scale name...: folk portraits, plain and the rest, for judging."""
import sys, importlib
from PIL import Image
S = int(sys.argv[2]); N = sys.argv[3:]; M = ['plain', 'glad', 'sad', 'cross']; o = Image.new('RGB', (4 * (128 * S + 6), len(N) * (128 * S + 6)), (30, 28, 36))
for j, n in enumerate(N):
    for i, m in enumerate(M): o.paste(importlib.import_module(n).draw(m).image().convert('RGB').resize((128 * S,) * 2, 0), (i * (128 * S + 6), j * (128 * S + 6)))
o.save(sys.argv[1])
