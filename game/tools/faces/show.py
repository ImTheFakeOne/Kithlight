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
