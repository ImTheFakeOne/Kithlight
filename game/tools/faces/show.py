"""python3 show.py [names]: the pictures for the director."""
import sys, os, subprocess
from PIL import Image, ImageDraw, ImageFont
O = '/home/claude/outputs/game/keeper/'; A = os.path.join(os.path.dirname(os.path.abspath(__file__)), '../../art/')
def go(out, s, c, *i): subprocess.run([sys.executable, 'look.py', out, str(s), str(c), *i], check=True)
want = sys.argv[1:] or ['faces', 'hair', 'beards', 'collars']; N10 = range(1, 11)
if 'faces' in want:
    go('/tmp/a.png', 5, 2, 'Man, plain=m:plain:3:1:1', 'Man, glad=m:glad:3:1:1', 'Woman, plain=f:plain:5:0:1', 'Woman, glad=f:glad:5:0:1'); a = Image.open('/tmp/a.png')
    old = Image.open(A + 'portraits-keeper.png').convert('RGBA'); g = Image.new('RGB', (a.width + 340, a.height), (30, 28, 36)); g.paste(a, (0, 0)); d = ImageDraw.Draw(g); F = ImageFont.truetype('/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf', 14)
    for i, (row, t) in enumerate(((5, 'Before: cropped'), (9, 'Before: braid'))):
        c = Image.new('RGBA', (64, 64), (24, 26, 40, 255)); c.alpha_composite(old.crop((0, row * 64, 64, row * 64 + 64))); y = 8 + i * (a.height // 2); g.paste(c.convert('RGB').resize((320, 320), 0), (a.width + 8, y)); d.text((a.width + 10, y + 324), t, (240, 214, 150), F)
    g.save(O + 'faces.png')
H = 'Cropped,Swept back,Tousled,Long and loose,Long braid,Tied back,Curls,Locs,Shaved sides with a crest,Chin-length'.split(','); B = 'Stubble,Moustache,Handlebar,Goatee,Short beard,Full beard,Long beard,Braided beard,Side whiskers,Moustache and chin tuft'.split(',')
C = 'Road Warden,Forester,Border Guard,Courier,Quarryman,Riverman,Drover,Scholar,Duellist,Pilgrim'.split(',')
if 'hair' in want: go(O + 'faces-hair.png', 2, 5, *[f'{n} {H[n - 1]}={w}:plain:{n}:0:1' for w in 'mf' for n in N10])
if 'beards' in want: go(O + 'faces-beards.png', 2, 5, *[f'{n} {B[n - 1]}=m:plain:1:{n}:1' for n in N10])
if 'collars' in want: go(O + 'faces-collars.png', 2, 5, *[f'{n} {C[n - 1]}={"mf"[n % 2]}:plain:{(3 * n) % 10 + 1}:{0 if n % 2 else (n * 7) % 10 + 1}:{n}' for n in N10])
if 'colours' in want:
    import look; from zones import ZONES
    h = lambda c: tuple(int(c[i:i + 2], 16) for i in (1, 3, 5))
    def ramp(*a):  # dark, middle, light: eight steps, straight between
        a = [h(x) for x in a]; return [tuple(round(a[k][i] + (a[k + 1][i] - a[k][i]) * f) for i in range(3)) for k, f in ((0, 0), (0, .33), (0, .67), (1, 0), (1, .25), (1, .5), (1, .75), (1, 1))]
    SKIN = dict(deep=ramp('#120a14', '#4a2a28', '#c08a62'), brown=ramp('#180c18', '#6e3e30', '#dca878'), pale=ramp('#2a1622', '#b87662', '#fff0dc'), olive=ramp('#1a1018', '#8a5a3c', '#f0cc98')); HAIR = dict(black=ramp('#07070c', '#1e1c28', '#8890a4'), red=ramp('#180a0c', '#74301c', '#f0a060'), grey=ramp('#14141c', '#5c5c68', '#e8e8e4'), fair=ramp('#1c120e', '#8c6434', '#fbe6a4'))
    MAIN = dict(green=ramp('#080e0c', '#24483a', '#a8c89c'), red=ramp('#140810', '#6a2230', '#e09c88'), ochre=ramp('#160e0a', '#7c5422', '#f0d088'), plum=ramp('#0e0814', '#44305c', '#b8a0cc')); TRIM = dict(rust=ramp('#180c0c', '#7a3c24', '#eab084'), sand=ramp('#1a1414', '#8a7452', '#f6e8c0'), slate=ramp('#0c1018', '#3c4a5c', '#b8c8d0'), moss=ramp('#0c100a', '#465034', '#c8cc98')); EYES = dict(brown=ramp('#0a0608', '#4a2c1c', '#c08c54'), green=ramp('#080e0c', '#38583c', '#b0cc90'))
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
