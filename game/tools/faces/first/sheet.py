"""python3 sheet.py put: writes these faces into the game's own sheets (their cells only). python3 sheet.py show <out> <old folk> <old keeper>: new beside old."""
import sys, os, importlib
from PIL import Image, ImageDraw
ART = os.path.join(os.path.dirname(os.path.abspath(__file__)), '../../art/')
WHERE = dict(keeper=('portraits-keeper.png', 5), corin=('portraits-folk.png', 14), wenna=('portraits-folk.png', 13), hodge=('portraits-folk.png', 4), tallow=('portraits-folk.png', 0))
face = lambda n, m: importlib.import_module(n).draw(m).image()
if sys.argv[1] == 'put':
    for f in {v[0] for v in WHERE.values()}:
        im = Image.open(ART + f).convert('RGBA')
        for n, (g, row) in WHERE.items():
            if g == f:
                for i, m in enumerate(('plain', 'glad', 'plain', 'plain')): im.paste(face(n, m), (i * 64, row * 64))
        im.save(ART + f, optimize=True)
else:
    S, G = 6, 18; W = 64 * S; o = Image.new('RGB', (G + 3 * (W + G), G + 5 * (W + G)), (52, 50, 58))
    for j, (n, (f, row)) in enumerate(WHERE.items()):
        old = Image.open(sys.argv[3] if 'folk' in f else sys.argv[4]).convert('RGBA').crop((0, row * 64, 64, row * 64 + 64)); g = Image.new('RGBA', (64, 64), (36, 32, 44, 255)); g.alpha_composite(old)
        for i, im in enumerate((g, face(n, 'plain'), face(n, 'glad'))): o.paste(im.convert('RGB').resize((W, W), 0), (G + i * (W + G), G + j * (W + G)))
    o.save(sys.argv[2])
