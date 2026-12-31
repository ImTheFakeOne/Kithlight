"""python3 look.py out.png scale columns item...: an item is <m|f>:<mood>:<hair or 0>:<beard or 0>:<collar or 0>. Names under each."""
import sys, os, importlib
from PIL import Image, ImageDraw, ImageFont
from heads import head
from ground import ground
HAIR = 'bald cropped swept-back tousled long-loose long-braid tied-back curls locs crest chin-length'.split(); BEARD = 'none stubble moustache handlebar goatee short-beard full-beard long-beard braided-beard side-whiskers moustache-chin-tuft'.split()
COLLAR = 'none road-warden forester border-guard courier quarryman riverman drover scholar duellist pilgrim'.split(); G = ground().image(); H = {}
def opt(mod, fn, *a):
    try: return getattr(importlib.import_module(mod), fn)(*a)
    except ModuleNotFoundError as e:
        if e.name != mod: raise
def face(who, mood='plain', hair=0, beard=0, collar=0):
    if (who, mood) not in H: H[who, mood] = head(who, mood)
    hd = H[who, mood]; im = G.copy(); hr = opt('hairs', 'hair', hair, who, hd) if hair else None; bd = opt('beards', 'beard', beard, who, hd) if beard else None; cl = opt('collars', 'collar', collar, who) if collar else None
    for l in (cl and cl[0], hr and hr[0], hd, cl and cl[1], bd, hr and hr[1]):
        if l: im.alpha_composite(l.image())
    return im.convert('RGB')
if __name__ == '__main__':
    out, S, cols, items = sys.argv[1], int(sys.argv[2]), int(sys.argv[3]), sys.argv[4:]; W = 128 * S; T = 22; P = 8; rows = -(-len(items) // cols)
    o = Image.new('RGB', (P + cols * (W + P), P + rows * (W + T + P)), (30, 28, 36)); d = ImageDraw.Draw(o); F = ImageFont.truetype('/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf', 14)
    for i, it in enumerate(items):
        lab, _, it = it.rpartition('='); w, m, h, b, c = it.split(':'); im = face(w, m, int(h), int(b), int(c)); x, y = P + i % cols * (W + P), P + i // cols * (W + T + P); o.paste(im.resize((W, W), 0), (x, y)); d.text((x + 2, y + W + 3), lab or f"{'man' if w == 'm' else 'woman'}  {HAIR[int(h)]}  {BEARD[int(b)]}  {COLLAR[int(c)]}  {m}", (240, 214, 150), F)
    o.save(out)
