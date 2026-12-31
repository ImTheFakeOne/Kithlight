"""python3 look.py <name> [mood...]: one face big, for judging. Writes /tmp/<name>.png"""
import sys, importlib
from PIL import Image
n = sys.argv[1]; m = importlib.import_module(n); moods = sys.argv[2:] or ['plain', 'glad']; S = 12
o = Image.new('RGB', (64 * S * len(moods) + 140, 64 * S), (90, 90, 90))
for i, k in enumerate(moods):
    c = m.draw(k); im = c.image().convert('RGB'); o.paste(im.resize((64 * S, 64 * S), 0), (i * 64 * S, 0)); o.paste(im, (len(moods) * 64 * S + 6, 8 + i * 72)); o.paste(im.resize((128, 128), 0), (len(moods) * 64 * S + 6, 200 + i * 140))
    print(k, 'lone', len(c.lone()), 'colours', len(set(c.p.values())))
o.save(f'/tmp/{n}.png')
