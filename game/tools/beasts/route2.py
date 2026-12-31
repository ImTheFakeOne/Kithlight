"""The barber's kith: twelve of the first roads are listed here, the later ones in their own files (KITH, as look.py wants it).
python3 route2.py look out.png 4 14,15 40,76 idle:0,walk:.5     cut to what is drawn        | face out.png 14     portrait and icon enlarged
python3 route2.py bake 14 15                                    bake.py, with our own lights (eyes, moons, pearls) kept at night        | glow      notes the lights of sheets already baked"""
import sys, time, importlib, numpy as np
from pen import *
def drawn(name):
    """A creature's function, found when it is needed; nothing of it goes under the ground."""
    def make(pose='idle', t=0.):
        b = getattr(importlib.import_module(name), name)(pose, t)
        for v in b.v: v[:, 1] = np.maximum(v[:, 1], 0)
        return b
    return make
#         file, size of the board (w, h, foot from the top) in units, grow, the portrait: (yaw, scale, x and y of its middle)
WHO = {14: ('rimekit', (84, 62, 44), 1.0, (32, 2.5, 5, 18.5)), 16: ('dimmoth', (92, 74, 56), .84, (30, 2.5, .5, 17.5)), 18: ('glintlet', (84, 70, 52), 1.0, (32, 2.35, 0, 14.6)),
       15: ('rimelynx', (120, 92, 66), .92, (30, 2.05, 10.5, 20.5)), 17: ('umbrimoth', (124, 104, 82), .84, (28, 1.75, .5, 25)), 19: ('halorbit', (112, 104, 80), .88, (32, 1.75, 0, 22.5)),
       32: ('portcullin', (124, 92, 64), 1.0, (34, 1.7, 9.5, 15)), 34: ('mirecap', (112, 92, 68), .92, (32, 1.8, 3, 17.5)), 36: ('reverowl', (124, 112, 84), .88, (32, 2.15, .5, 27)),
       31: ('latchling', (100, 72, 50), 1.16, (34, 2.33, 7.5, 11)), 33: ('gillcap', (76, 60, 44), 1.0, (32, 2.45, 1, 11.8)), 35: ('musette', (84, 72, 54), .92, (32, 2.75, .5, 18))}
def spot(yaw, x, y): a = np.radians(yaw); return (x * np.cos(a), y / UP, x * np.sin(a)) if 0 else (x / max(np.cos(a), .1), y / UP, 0.)
KITH = {n: dict(make=drawn(f), size=z, grow=g, own=True, face=(tuple(c / g for c in spot(p[0], p[2], p[3])), p[1], p[0])) for n, (f, z, g, p) in WHO.items()}
def later(f, size, grow, face): return dict(make=drawn(f), size=size, grow=grow, own=True, face=face)
KITH.update({
    20: later('bitterush', (100, 100, 74), .92, ((0, 33, 8), 1.95, 34)),
    21: later('crageram', (104, 92, 66), .95, ((0, 30, 14), 1.55, 34)),
    22: later('ashwyrm', (104, 96, 70), .92, ((0, 32, 4), 1.7, 32)),
    23: later('auroreel', (112, 104, 70), .95, ((1, 21, 19), 1.55, 34)),
    24: later('vesperine', (132, 150, 120), .90, ((0, 60, 12), 1.35, 30)),
    37: later('snowpip', (64, 60, 44), 1.0, ((0, 14, 7), 2.35, 34)),
    38: later('edelhare', (92, 100, 76), .92, ((0, 34, 4), 1.75, 32)),
    39: later('orielight', (112, 92, 68), .95, ((0, 28, 2), 1.6, 32)),
    40: later('tussle', (72, 64, 46), 1.0, ((0, 11, 6), 2.4, 30)),
    41: later('haybellow', (128, 108, 78), .92, ((5, 27, 24), 1.4, 32)),
    42: later('bathyscamp', (112, 92, 62), .92, ((0, 26, 8), 1.75, 32)),
    43: later('peerling', (92, 66, 48), 1.24, ((0, 11, 5), 1.94, 34)),
    44: later('parallizard', (120, 100, 70), .95, ((1.5, 31, 4), 1.75, 32)),
    45: later('verdigrove', (124, 112, 80), .88, ((2.6, 25, 14), 1.45, 32)),
    46: later('footnote', (88, 66, 46), 1.12, ((-1.6, 11, 2), 1.97, 34)),
})
FILE = {**{n: w[0] for n, w in WHO.items()}, 20: 'bitterush', 21: 'crageram', 22: 'ashwyrm', 23: 'auroreel', 24: 'vesperine', 37: 'snowpip', 38: 'edelhare', 39: 'orielight', 40: 'tussle', 41: 'haybellow', 42: 'bathyscamp', 43: 'peerling', 44: 'parallizard', 45: 'verdigrove', 46: 'footnote'}
def alone(n):
    """Only this creature's materials: a creature is only made when it is asked for."""
    MATS.clear(); NAMES.clear(); [sys.modules.pop(f, None) for f in set(FILE.values())]
if __name__ == '__main__':
    import look, bake; from PIL import Image
    what, a, c, GROUND = sys.argv[1], sys.argv[2:], time.time(), (122, 150, 90, 255); lights = lambda: tuple(m.name for m in MATS if m.glow and m.name not in ('eye', 'glint'))
    if what == 'look':
        rows = []
        for n in map(int, a[2].split(',')):
            w, h, f = look.SIZE[n]; alone(n)
            for q in (a[4] if len(a) > 4 else 'idle:0').split(','): p, t = q.split(':'); rows.append([frame(look.make(n, p, float(t)), float(y), w + 40, h + 40, (w // 2 + 20, f + 20)) for y in a[3].split(',')])
        for r in rows: bx = [i.getbbox() for i in r]; y0, y1 = min(q[1] for q in bx) - 3, max(q[3] for q in bx) + 3; r[:] = [i.crop((q[0] - 4, y0, q[2] + 4, y1)) for i, q in zip(r, bx)]
        S = Image.new('RGBA', (max(sum(i.width for i in r) for r in rows), sum(r[0].height for r in rows)), GROUND); y = 0
        for r in rows:
            x = 0
            for i in r: S.alpha_composite(i, (x, y)); x += i.width
            y += r[0].height
        z = int(a[1]); S.resize((S.width * z, S.height * z), 0).convert('RGB').save(a[0])
    if what == 'face':
        from pathlib import Path; import tempfile; real = bake.ART; bake.ART = Path(tempfile.mkdtemp()); n = int(a[1]); alone(n); bake.faces(n, {}); S = Image.new('RGBA', (190, 128), (60, 58, 70, 255)); S.alpha_composite(Image.open(bake.ART / f'portrait-kith-{n:03}.png').convert('RGBA')); S.alpha_composite(Image.open(bake.ART / f'icon-kith-{n:03}.png').convert('RGBA'), (136, 40)); S.resize((950, 640), 0).convert('RGB').save(a[0])
    if what == 'bake':
        for n in map(int, a):
            alone(n); look.make(n); bake.SHINES = lights(); new = {}; e = new[f'kith/{n}'] = bake.sheet(n, map); bake.faces(n, new); bake.note(new); print(n, e['w'], e['h'], e['foot'], len(e.get('glow', [])), f'{time.time() - c:.0f}s', flush=True)
    if what == 'glow':
        import json; at = json.loads((bake.ART / 'atlas.json').read_text())
        for n in map(int, a): alone(n); look.make(n); bake.SHINES = lights(); g = bake.shining(np.array(Image.open(bake.ART / f'kith-{n:03}.png').convert('RGBA'))); e = at[f'kith/{n}']; bake.note({f'kith/{n}': {**{k: v for k, v in e.items() if k != 'glow'}, **(dict(glow=g) if g else {})}}); print(n, len(g))
