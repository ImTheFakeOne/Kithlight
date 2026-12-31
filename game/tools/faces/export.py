"""python3 export.py: every layer as its own small picture in game/art/face/, and face.json with the draw order and the base ramps.
Checks that the zones stay apart: each colour of a layer is a zone tone or a fixed one."""
import os, json
from PIL import Image
from zones import ZONES, FIXED
from heads import head
from ground import ground
import hairs, beards, collars
D = os.path.join(os.path.dirname(os.path.abspath(__file__)), '../../art/face/'); os.makedirs(D, exist_ok=True); MOODS = ['plain', 'glad', 'sad', 'cross']
seen = {}
for z, r in {**ZONES, **FIXED}.items():
    if z == 'none': continue
    for c in r: assert c not in seen or z in FIXED and seen[c] in FIXED, (c, z, seen[c]); seen[c] = z
def save(name, *layers):
    im = Image.new('RGBA', (128 * len(layers), 128))
    for i, l in enumerate(layers): im.paste(l.image(), (i * 128, 0))
    for n, (r, g, b, a) in im.getcolors(9999): assert a == 0 or a == 255 and '#%02x%02x%02x' % (r, g, b) in seen, (name, r, g, b, a)
    im.save(D + name + '.png', optimize=True)
save('ground', ground())
for w in 'mf':
    hs = [head(w, m) for m in MOODS]; save(f'head-{w}', *hs)
    for n in range(1, 11):
        u, o = hairs.hair(n, w, hs[0]); save(f'hair-{n}-{w}', u, o); save(f'beard-{n}-{w}', *[beards.beard(n, w, h) for h in hs])
for n in range(1, 11): save(f'collar-{n}', *collars.collar(n, 'm'))
json.dump({'about': 'Keeper portrait, 128x128 cells side by side. Draw: ground, collar[0], hair[0], head[mood], collar[1], beard[mood], hair[1]. Swap each exact colour of base for the chosen ramp.', 'cell': 128, 'moods': MOODS, 'base': ZONES,
  'order': ['ground', 'collar 0', 'hair 0', 'head mood', 'collar 1', 'beard mood', 'hair 1']}, open(D + 'face.json', 'w'), indent=1)
print(len(os.listdir(D)), 'files', sum(os.path.getsize(D + f) for f in os.listdir(D)) // 1024, 'KB')
