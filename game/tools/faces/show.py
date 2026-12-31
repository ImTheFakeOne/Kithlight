"""python3 show.py [names]: the pictures for the director."""
import sys, os, subprocess
from PIL import Image, ImageDraw, ImageFont
O = '/home/claude/outputs/game/keeper/'; A = os.path.join(os.path.dirname(os.path.abspath(__file__)), '../../art/')
def go(out, s, c, *i): subprocess.run([sys.executable, 'look.py', out, str(s), str(c), *i], check=True)
want = sys.argv[1:] or ['faces', 'hair', 'beards', 'collars', 'moods', 'colours', 'folk']; N10 = range(1, 11)
if 'faces' in want:
    go('/tmp/a.png', 5, 2, 'Man, plain=m:plain:3:1:1', 'Man, glad=m:glad:3:1:1', 'Woman, plain=f:plain:5:0:1', 'Woman, glad=f:glad:5:0:1'); a = Image.open('/tmp/a.png')
    old = Image.open(A + 'portraits-keeper.png').convert('RGBA'); g = Image.new('RGB', (a.width + 340, a.height), (30, 28, 36)); g.paste(a, (0, 0)); d = ImageDraw.Draw(g); F = ImageFont.truetype('/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf', 14)
    for i, (row, t) in enumerate(((5, 'Before: cropped'), (9, 'Before: braid'))):
        c = Image.new('RGBA', (64, 64), (24, 26, 40, 255)); c.alpha_composite(old.crop((0, row * 64, 64, row * 64 + 64))); y = 8 + i * (a.height // 2); g.paste(c.convert('RGB').resize((320, 320), 0), (a.width + 8, y)); d.text((a.width + 10, y + 324), t, (240, 214, 150), F)
    g.save(O + 'faces.png')
H = 'Cropped,Swept back,Tousled,Long and loose,Long braid,Tied back,Curls,Locs,Shaved sides with a crest,Chin-length'.split(','); B = 'Stubble,Moustache,Handlebar,Goatee,Short beard,Full beard,Long beard,Braided beard,Side whiskers,Moustache and chin tuft'.split(',')
C = 'Road Warden,Forester,Border Guard,Courier,Quarryman,Riverman,Drover,Scholar,Duellist,Pilgrim'.split(',')
if 'moods' in want: go(O + 'faces-moods.png', 3, 4, *[f'{t}={w}:{t.lower()}:{r}' for w, r in (('m', '3:1:1'), ('f', '5:0:2')) for t in ('Plain', 'Glad', 'Sad', 'Cross')])
if 'folk' in want:
    from PIL import Image as I
    M = ['Plain', 'Glad', 'Sad', 'Cross']; S = 4; W = 128 * S; o = I.new('RGB', (8 + 4 * (W + 8) + 328, 8 + 2 * (W + 30)), (30, 28, 36)); d = ImageDraw.Draw(o); F = ImageFont.truetype('/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf', 14); import importlib
    for j, (n, row) in enumerate((('wenna', 13), ('corin', 14))):
        for i, m in enumerate(M): x, y = 8 + i * (W + 8), 8 + j * (W + 30); o.paste(importlib.import_module(n).draw(m.lower()).image().convert('RGB').resize((W, W), 0), (x, y)); d.text((x + 2, y + W + 4), f'{n.title()}, {m.lower()}', (240, 214, 150), F)
        c = I.new('RGBA', (64, 64), (24, 26, 40, 255)); c.alpha_composite(I.open(A + 'portraits-folk.png').convert('RGBA').crop((0, row * 64, 64, row * 64 + 64))); x = 8 + 4 * (W + 8); o.paste(c.convert('RGB').resize((320, 320), 0), (x, y)); d.text((x + 2, y + 324), 'Before', (240, 214, 150), F)
    o.save(O + 'faces-wenna-corin.png')
TOWN = dict(hodge=4, posy=5, tallow=0, etta=1, dot=9, olwen=7, silas=8, fitch=6, marsh=11, tam=10, cat=15, pip=12, maud=2, pace=3, dog=16, wenna=13, corin=14)
NAME = dict(hodge='Hodge Tolliver, carter', posy='Posy Dunnock, innkeeper', tallow='Tallow', etta='Etta Quick, your rival', dot='Dot Dunnock, Posy\'s granddaughter', olwen='Olwen Batch, baker', silas='Silas Ambler', fitch='Fitch Tansy, lantern seller', marsh='Mrs Marsh, beans', tam='Tam Weir, angler', cat='Tuppence, cat', pip='Pip Ottery', maud='Maud Quick, laundress', pace='Ambrose Pace, surveyor', dog='The dog', wenna='Wenna Marl, pedlar', corin='Corin, lamp-keeper')
if 'town' in want:   # new beside old, plain and glad, from the exported pictures
    S = 3; W = 128 * S; w = 64 * S; C = 2; have = [n for n in TOWN if os.path.exists(A + f'portrait-{n}.png')]; R = -(-len(have) // C); P = 10; T = 24; cw = 2 * W + w + 3 * P; o = Image.new('RGB', (P + C * cw, P + R * (W + T + P)), (30, 28, 36)); d = ImageDraw.Draw(o); F = ImageFont.truetype('/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf', 15); sheet = Image.open(A + 'portraits-folk.png').convert('RGBA')
    for i, n in enumerate(have):
        x, y = P + i % C * cw, P + i // C * (W + T + P); im = Image.open(A + f'portrait-{n}.png').convert('RGB'); c = Image.new('RGBA', (64, 64), (24, 26, 40, 255)); c.alpha_composite(sheet.crop((0, TOWN[n] * 64, 64, TOWN[n] * 64 + 64)))
        for k in (0, 1): o.paste(im.crop((k * 128, 0, k * 128 + 128, 128)).resize((W, W), 0), (x + k * (W + 4), y))
        o.paste(c.convert('RGB').resize((w, w), 0), (x + 2 * W + 10, y)); d.text((x + 2, y + W + 4), NAME[n], (240, 214, 150), F); d.text((x + 2 * W + 12, y + w + 4), 'before', (150, 140, 150), F)
    o.save(O + 'faces-town.png')
if 'hair' in want: go(O + 'faces-hair.png', 2, 5, *[f'{n} {H[n - 1]}={w}:plain:{n}:0:1' for w in 'mf' for n in N10])
if 'beards' in want: go(O + 'faces-beards.png', 2, 5, *[f'{n} {B[n - 1]}={w}:plain:{h}:{n}:1' for w, h in (('m', 1), ('f', 6)) for n in N10])
if 'collars' in want: go(O + 'faces-collars.png', 2, 5, *[f'{n} {C[n - 1]}={"mf"[n % 2]}:plain:{(3 * n) % 10 + 1}:{0 if n % 2 else (n * 7) % 10 + 1}:{n}' for n in N10])
if 'colours' in want:
    import look; from zones import ZONES
    import json; h = lambda c: tuple(int(c[i:i + 2], 16) for i in (1, 3, 5))
    J = json.load(open(next(p for p in (A + 'keeper.json', '/home/claude/w/creator/game/art/keeper.json') if 'main' in json.load(open(p))['base'])))['options']
    def pick(z, n): r = [h(c) for c in J[z][n]]; return [tuple(round(v * .56) for v in r[0])] + r
    class Z(dict):
        def __init__(s, z, **k): super().__init__({a: pick(z, b) for a, b in k.items()})
    SKIN = Z('skin', deep='deep', brown='brown', pale='porcelain', olive='olive'); HAIR = Z('hair', black='ink', red='copper', grey='silver', fair='straw'); MAIN = Z('main', green='pine', red='brick', ochre='mustard', plum='plum'); TRIM = Z('trim', rust='rust', sand='oat', slate='slate', moss='moss'); EYES = Z('eyes', brown='brown', green='green')
    S = 3; P = 8; items = [('m', 'cross', 8, 5, 2, SKIN['deep'], HAIR['black'], None, MAIN['green'], TRIM['sand'], EYES['brown']), ('f', 'plain', 7, 0, 7, SKIN['brown'], HAIR['black'], None, MAIN['red'], TRIM['sand'], EYES['brown']), ('f', 'glad', 5, 0, 3, SKIN['pale'], HAIR['red'], None, MAIN['plum'], TRIM['slate'], EYES['green']), ('m', 'plain', 6, 8, 6, SKIN['pale'], HAIR['fair'], HAIR['red'], MAIN['ochre'], TRIM['rust'], EYES['green']),
      ('m', 'sad', 2, 6, 10, SKIN['olive'], HAIR['grey'], HAIR['grey'], MAIN['ochre'], TRIM['moss'], EYES['brown']), ('f', 'cross', 9, 0, 9, SKIN['deep'], HAIR['fair'], None, MAIN['red'], TRIM['rust'], EYES['green']), ('f', 'sad', 10, 0, 4, SKIN['olive'], HAIR['black'], None, MAIN['green'], TRIM['rust'], None), ('m', 'glad', 1, 10, 8, SKIN['brown'], HAIR['black'], None, MAIN['plum'], TRIM['sand'], EYES['brown'])]
    o = Image.new('RGB', (P + 4 * (128 * S + P), P + 2 * (128 * S + P)), (30, 28, 36))
    for i, (w, m, hr, bd, cl, sk, ha, be, ma, tr, ey) in enumerate(items):
        im = look.face(w, m, hr, bd, cl); px = im.load(); to = {}
        for z, rp in (('skin', sk), ('hair', ha), ('beard', be or ha), ('main', ma), ('trim', tr), ('eyes', ey)):
            if rp: to.update(zip(map(h, ZONES[z]), rp))
        for y in range(128):
            for x in range(128): px[x, y] = to.get(px[x, y], px[x, y])
        o.paste(im.resize((128 * S,) * 2, 0), (P + i % 4 * (128 * S + P), P + i // 4 * (128 * S + P)))
    o.save(O + 'faces-colours.png')
