"""python3 export.py: every layer as its own small picture in game/art/face/, and face.json with the draw order and the base ramps.
Checks that the zones stay apart: each colour of a layer is a zone tone or a fixed one."""
import os, json
from PIL import Image
from zones import ZONES, FIXED
from heads import head
from ground import ground
import hairs, beards, collars
D = os.path.join(os.path.dirname(os.path.abspath(__file__)), '../../art/face/'); os.makedirs(D, exist_ok=True); PEOPLE = 'wenna corin hodge posy tallow etta dot olwen silas fitch marsh tam cat pip maud pace dog'.split(); MOODS = ['plain', 'glad', 'sad', 'cross']
seen = {}
for z, r in {**ZONES, **FIXED}.items():
    if z == 'none': continue
    for c in r: assert c not in seen or z in FIXED and seen[c] in FIXED, (c, z, seen[c]); seen[c] = z
# a fixed colour that is nearly, but not quite, a zone's would look like a mistake in the drawing
rgb = lambda c: [int(c[i:i + 2], 16) for i in (1, 3, 5)]
for z, q in FIXED.items():
    for c in q if z != 'none' else (): assert all(sum(abs(a - b) for a, b in zip(rgb(c), rgb(d))) > 3 for p in ZONES.values() for d in p), (z, c)
def save(name, *layers):
    im = Image.new('RGBA', (128 * len(layers), 128))
    for i, l in enumerate(layers): im.paste(l.image(), (i * 128, 0))
    for n, (r, g, b, a) in im.getcolors(9999): assert a == 0 or a == 255 and '#%02x%02x%02x' % (r, g, b) in seen, (name, r, g, b, a)
    im.save(D + name + '.png', optimize=True)
save('ground', ground())
ONLY = [a for a in __import__('sys').argv[1:] if a in PEOPLE]   # python3 export.py hodge posy: only these
for w in 'mf' if not ONLY else '':
    hs = [head(w, m) for m in MOODS]; save(f'head-{w}', *hs)
    for n in range(1, 11):
        u, o = hairs.hair(n, w, hs[0]); save(f'hair-{n}-{w}', u, o); save(f'beard-{n}-{w}', *[beards.beard(n, w, h) for h in hs])
for n in range(1, 11) if not ONLY else (): save(f'collar-{n}', *collars.collar(n, 'm'))
# people of the land: one picture each, their own colours, four moods in a row
import importlib
for w in ONLY or PEOPLE:
    im = Image.new('RGB', (512, 128))
    for i, m in enumerate(MOODS): im.paste(importlib.import_module(w).draw(m).image().convert('RGB'), (i * 128, 0))
    im.save(D + f'../portrait-{w}.png', optimize=True)
json.dump({'about': 'Keeper portrait, 128x128 cells side by side. Draw: ground, collar[0], hair[0], head[mood], collar[1], beard[mood], hair[1]. base: for each zone its outline and then its eight colours, those of game/tools/draw/form.py.', 'cell': 128, 'moods': MOODS, 'base': ZONES,
  'order': ['ground', 'collar 0', 'hair 0', 'head mood', 'collar 1', 'beard mood', 'hair 1']}, open(D + 'face.json', 'w'), indent=1)
print(len(os.listdir(D)), 'files', sum(os.path.getsize(D + f) for f in os.listdir(D)) // 1024, 'KB')
if 'atlas' in __import__('sys').argv:   # once the game draws "dense" portraits: python3 export.py atlas
    p = D + '../atlas.json'; l = open(p).read().split('\n')
    for w in PEOPLE:
        i = next(i for i, t in enumerate(l) if t.startswith(f' "portrait/{w}"')); l[i] = f' "portrait/{w}": ' + json.dumps(dict(image=f'art/portrait-{w}.png', w=128, h=128, foot=[64, 128], faces=1, dense=2, anims=dict(idle=dict(row=0, frames=4, fps=1, loop=True)), moods={m: i for i, m in enumerate(MOODS)}), separators=(',', ':')) + ','
    open(p, 'w').write('\n'.join(l))
