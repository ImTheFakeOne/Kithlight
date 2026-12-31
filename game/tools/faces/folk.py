"""What the people of the land share: moods, light and the order of work. Each has their own bones, not a Keeper's face with another hat."""
from heads import *
import hairs
def eyes(f, mood, near, far, lash=1.1, narrow=0., iris=2.6, brows=None, bw=1.7):
    """Two eyes from a few points: near and far are (outer x, inner x, middle y). `narrow` brings the lids together."""
    s = 'skin'; up = .6 if mood == 'glad' else 0
    for (a, b, y), n in ((near, True), (far, False)):
        w = b - a; k = 1 if n else .85; X = lambda t: a + w * t; top = 3.3 * k - narrow; low = 1.3 * k - up
        f.shape('white', 3 if n else 2.2, [(X(.06), y), (X(.3), y - top * .72), (X(.58), y - top * .8), (X(.86), y - top * .46), (X(1), y + .5), (X(.64), y + low), (X(.28), y + low * .9)])
        c = X(.62 if n else .5); q = 2.4 * k; f.shape('eyes', iris, disc(c, y - .9, q, q * 1.35), on='white'); f.spot(2.4, c - .8, y + .9, q, q * .8, 0, 'eyes'); f.spot(-4, c + .2, y - .8, 1.6 * k, 1.6 * k, 0, 'eyes', 2)
        f.lock(s, [(X(-.02), y + .3), (X(.24), y - top * .82), (X(.58), y - top), (X(.86), y - top * .62), (X(1.05), y + .8)], (.5, lash * .9, lash, .7), 0, .3)
        f.line(-1.5, [(X(-.02), y - top * .9), (X(.3), y - top - 1.6), (X(.62), y - top - 1.9), (X(1.02), y - top * .8)], (.4, .75, .5), s); f.line(-1.2, [(X(.2), y + 2.3 - up), (X(.6), y + 2.6 - up), (X(1.02), y + 1.6)], (.4, .7, .4), s); f.line(.8, [(X(.2), y + 4 - up), (X(.6), y + 4.3 - up), (X(.98), y + 3.2)], (.4, .7, .4), s)
        f.pixel('white', 5 if n else 4, [(int(c - 1.4), int(y - 1.8))]); 
        if n: f.pixel('white', 4, [(int(X(.24)), int(y)), (int(X(.24)) + 1, int(y))])
        if mood == 'sad':
            L = [(X(-.02), y + .5), (X(.24), y - top * .82), (X(.58), y - top), (X(.86), y - top * .62), (X(1.05), y + .9)]; M = [(x, v + (1.5 - .8 * narrow) * j) for (x, v), j in zip(L, (.7, 1, 1.1, .9, .3))]; h = (f.mask([(x, v - 1.2) for x, v in L] + M[::-1])[0] >= .5) & f.on('white eyes skin'); f.m[h] = f.id(s); f.v[h] = 3.4 if n else 2.2; f.lock(s, M, (.5, 1, 1.05, .6), 0, .3)
        p = brows[0 if n else 1]; g = [(x, v - 1.4 * (1 - .4 * i / (len(p) - 1))) for i, (x, v) in enumerate(p)]; f.lock('brow', brow(mood, n, p, g), (.5, bw * .85, bw, bw * .9, .6) if n else (.8, bw * .9, bw * .8, .4), 1.2 if n else .5, 1.3, .3, ((.4, .25, .9 if n else 0),))
    furrow(f, mood)
def begin(own, soft): return Face({**ALL, **own}, SOFT + soft)
def finish(f): f.keep = np.isin(f.m, [f.id(k) for k in ('white', 'eyes', 'metal', 'glow', 'brass')]); return f.tidy()
