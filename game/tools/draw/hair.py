"""The ten hairs. Each is a set of locks on the skull (strands.py), so one drawing holds from every side."""
import numpy as np
from math import sin, cos, radians
from strands import Head, Hair, lay
NAMES = ["cropped", "swept back", "tousled", "long and loose", "long braid", "tied back", "curls", "locs", "shaved sides, crest", "chin-length"]
LONG = (4, 5, 6, 8, 10)
def line(front=.66, temple=.72, burn=1.25, ear=.96, back=1.35):
    """A hairline: brow, temple corner, sideburn, over the ear, behind it, nape."""
    a = [0, 22, 40, 56, 68, 80, 90, 112, 124, 180]; t = [front, front, temple - .06, temple + .02, .92, burn, ear, ear, back - .02, back]
    return lambda az: np.interp(abs((az + 180) % 360 - 180), a, t)
drift = lambda sway, k: np.array([sway[0], 0, -1.3 * sway[1]]) * k      # sideways, and trailing behind
rnd = lambda seed: np.random.default_rng(seed)
def cropped(h, w):
    g = Hair(h, mass=.45, shine=.16); g.scalp(line(.52, .60, 1.26, back=1.32), k=-.15, lift=1.0, r=.36, gloss=.2); r = rnd(3)     # clipped sides, short tufts on top brushed up and over
    for i, (a, t0, b, t1, up) in enumerate(((-46, .60, -70, .30, 1.20), (-30, .56, -40, .30, 1.27), (-12, .55, -8, .30, 1.30), (8, .55, 24, .28, 1.31), (26, .56, 50, .30, 1.27), (44, .60, 78, .34, 1.20),
            (-70, .46, -110, .30, 1.20), (-20, .30, 200, .10, 1.27), (30, .28, 120, .20, 1.28), (78, .46, 112, .36, 1.20), (-130, .24, -150, .56, 1.18), (180, .20, 184, .56, 1.20), (130, .24, 154, .58, 1.18), (-100, .4, -120, .70, 1.13), (100, .4, 124, .70, 1.13), (-160, .4, -164, .70, 1.12), (160, .4, 170, .70, 1.12))):
        g.lock([(a, t0, 1.02), (a * .6 + b * .4 if abs(a - b) < 180 else a, t0 * .7 + t1 * .3, up - .02), (b, t1, up)], [.62, .90, .26], k=.05 * (-1) ** i, root=.04)
    return g
def swept(h, w):
    g = Hair(h, mass=.36, shine=.22, seam=.20); g.scalp(line(.56, .52, 1.2, back=1.60), k=-.14, lift=1.05, r=.5); r = rnd(5)
    for i, x in enumerate((-3.7, -2.5, -1.2, .2, 1.5, 2.7, 3.8)):      # up from the brow, over the crown, down to the collar
        u = abs(x) / 3.8; up = 1.36 - .12 * u; d = .10 * (i % 2)
        g.lock([h.over(x * .92, -.58 + .16 * u * u, 1.02), h.over(x, -.44 + .12 * u * u, up - .03), h.over(x * 1.02, -.12, up + .02), h.over(x, .40, 1.25), h.over(x * .98, .92, 1.17), h.over(x * .92, 1.46, 1.08), h.over(x * .94, 1.86 + d, 1.10), h.over(x * (.98 + .1 * u), 2.24 + d * 1.6, 1.32)], [.5, .92, 1.0, 1.0, .92, .84, .74, .2], k=(.03, -.04, .05, -.02, .06, -.05, .02)[i], polar=False)
    for s in (1, -1):
        for j, (a0, t0, t1) in enumerate(((56, .60, 1.10), (66, .84, 1.30), (78, 1.0, 1.46))): g.lock([(s * a0, t0, 1.02), (s * (a0 + 22), t0 - .04, 1.15), (s * (a0 + 54), t1 - .20, 1.17), (s * (a0 + 80), t1 + .10, 1.22)], [.4, .82, .85, .2], k=(.02, .08, -.05)[j])
    return g
def tousled(h, w):
    g = Hair(h, shine=.24); g.scalp(line(0.63, 0.71, 1.25, back=1.45), k=-.18, lift=1.08)
    #        root az, t; over az, t, lift; tip az, t, lift
    for i, (a0, t0, a1, t1, l1, a2, t2, l2) in enumerate(((-150, .3, -50, .50, 1.30, -66, .98, 1.32), (-170, .2, -26, .46, 1.32, -44, .82, 1.22), (150, .2, 2, .42, 1.34, -20, .78, 1.18), (140, .2, 26, .46, 1.32, 10, .74, 1.20), (130, .3, 50, .50, 1.30, 66, .90, 1.36),
            (-60, .1, -84, .62, 1.26, -92, 1.20, 1.30), (60, .1, 84, .62, 1.26, 94, 1.16, 1.34), (-90, .1, -114, .70, 1.26, -128, 1.34, 1.36), (90, .1, 114, .70, 1.26, 126, 1.36, 1.30), (-120, .1, -146, .74, 1.25, -138, 1.52, 1.30), (120, .1, 146, .74, 1.25, 156, 1.56, 1.26), (0, .1, 178, .72, 1.26, 186, 1.60, 1.24),
            (-20, .5, -40, .16, 1.36, -120, .34, 1.62), (30, .5, 20, .14, 1.38, 100, .30, 1.60), (0, .5, 60, .10, 1.36, 170, .42, 1.58), (-60, .5, -80, .30, 1.32, -106, .66, 1.52), (70, .5, 90, .30, 1.32, 116, .62, 1.50))):
        g.lock([(a0, t0, 1.10), (a1, t1, l1), (a2, t2, l2)] if i < 12 else [(a0, t0 * .8, 1.12), (a1, t1, l1), (a2, t2, l2)], [.85, 1.12, .18], k=.05 * (-1) ** i)
    return g
def loose(h, w, sway=(0., 0.)):
    g = Hair(h, mass=.42, shine=.34); g.scalp(line(0.57, 0.77, back=1.4), k=-.2); part = 22; s_ = drift(sway, .5)
    def fall(az, end, r=1.05, l=1.18, dx=0., k=0.):
        a = radians(az); e = h.at(az, 1.0, l); s_ = drift(sway, .5)
        p = [h.at(part + (az - part) * .25, .16, 1.09), h.at(az, .55, l + .02), e + [0, -1.2, 0], e + [np.sign(e[0]) * .5, -5.5, .1] + s_ * .4, e + [np.sign(e[0]) * (.7 + dx), end * .6, .2 * cos(a)] + s_, e + [np.sign(e[0]) * (.2 + dx), end, .3 * cos(a)] + s_ * 1.8]
        g.lock(p, [.75, r, r * 1.02, r * 1.05, r * .95, .22], k=k, polar=False)
    for i, (az, end) in enumerate(((90, -13.5), (96, -15), (106, -13.6), (114, -15.6), (120, -14.4), (142, -16.6), (158, -15), (174, -16.8), (190, -15.8), (-156, -15.2), (-140, -16.4), (-120, -14.6), (-100, -15.6), (-97, -13.4), (-90, -14.8))): fall(az, end, k=.055 * (-1) ** i)
    for s, end in ((1, -12.4), (1, -10.6), (-1, -12.8), (-1, -11.0)):                                  # and in front of the shoulders
        z = 1.2 if end < -12 else 2.4; g.lock([h.at(s * 84, .8, 1.2), h.at(s * 86, 1.0, 1.22) + [0, -1.6, 0], np.array([s * 5.3, .6, z]) + s_ * .4, np.array([s * (5.6 if z < 2 else 4.6), -3.0, z + 1.4]) + s_, np.array([s * (4.9 if z < 2 else 4.0), 7.9 + end, z + 1.6]) + s_ * 1.7], [.6, .95, 1.0, .95, .2], k=.05 if z < 2 else -.04, polar=False)
    g.lock([(part, .14, 1.10), (-14, .30, 1.20), (-46, .46, 1.20), (-72, .80, 1.19), (-88, 1.4, 1.20)], [.6, .95, 1.0, .85, .25], k=.05)
    g.lock([(part, .16, 1.10), (40, .36, 1.18), (62, .60, 1.18), (84, 1.12, 1.17)], [.6, .9, .85, .25], k=.04)
    return g
def plait(g, pts, r, k=0., tuft=2.2, step=2.3):
    """A three-strand plait, narrowing to a tie and a tuft."""
    from strands import spline
    c = spline(pts, 14); L = np.r_[0, np.cumsum(np.linalg.norm(np.diff(c, axis=0), axis=1))]; n = int(L[-1] / .15); at = lambda d: np.array([np.interp(d, L, c[:, i]) for i in range(3)]); d = np.linspace(0, L[-1], n)
    g.lock([at(x) for x in np.linspace(0, L[-1], 9)], [r * .82 if not i else r * (1 - .30 * i / 40) * (1 + .09 * np.cos(2 * np.pi * i / 40 * L[-1] / step * 2)) for i in range(41)], k=k, polar=False, free=1., root=0, tip=0, weave=step)
    e = at(L[-1]); t = at(L[-1]) - at(L[-1] - .5); t /= np.linalg.norm(t); q = r * .55
    g.lock([e - t * .1, e + t * .5], [q * 1.05, q * 1.0], k=-.42, polar=False, gloss=0)
    for s in (-1, 1, 0): g.lock([e + t * .5, e + t * tuft * .55 + [s * q * .9, 0, 0], e + t * (tuft - .4 * abs(s)) + [s * q * .6, 0, 0]], [q * .7, q * .8, .2], k=.10 + .05 * s, polar=False, free=1.)
def braid(h, w, sway=(0., 0.)):
    g = Hair(h, mass=.42, shine=.32); g.scalp(line(0.59, 0.77, back=1.4), k=-.2); part = 20
    for i, x in enumerate(np.linspace(-1, 1, 7)):
        az = x * 58; b = 210
        g.lock([(part + (az - part) * .4, .30, 1.10), (az, .54, 1.10), (az + (24 if x > 0 else -20), .70, 1.10), (100 if x > 0 else -100, 1.0, 1.08), (190 if x > 0 else -160, 1.35, 1.02)], [.5, .75, .8, .8, .55], k=.05 * (-1) ** i)
    for i, az in enumerate(range(90, 271, 26)): g.lock([(part, .08, 1.09), (az, .4, 1.09), (az * .75 + 52, .92, 1.08), (208, 1.36, 1.04)], [.7, .9, .9, .6], k=.05 * (-1) ** i)
    g.lock([(24, .52, 1.12), (46, .72, 1.17), (62, 1.1, 1.13), (64, 1.45, 1.08)], [.4, .6, .5, .18], k=.05)          # a strand that has worked loose
    s_ = drift(sway, .6); plait(g, [[-3.0, 3.2, -4.0], [-5.4, .8, -3.2], [-7.0, -1.6, -1.0], [-6.9, -4.2, 1.8], np.array([-5.9, -8.0, 3.2]) + s_ * .4, np.array([-4.7, -13.0, 3.4]) + s_], 1.9); return g
def tied(h, w, sway=(0., 0.)):
    g = Hair(h, mass=.42, shine=.25); g.scalp(line(0.61, 0.77, back=1.3), k=-.2); K = h.at(180, .34, 1.22)
    for i, az in enumerate((0, 20, -20, 42, -42, 64, -64, 86, -86, 112, -112, 140, -140, 166, -166)):
        t0 = line(.56, .72, back=1.3)(az) - .04; m = h.at(az + (180 - abs(az)) * (.28 if az >= 0 else -.28), t0 * (.55 if abs(az) < 100 else .72), 1.12); g.lock([h.at(az, t0, 1.02), h.at(az, t0 * .8, 1.10), m, K + [0, -.1, .3]], [.42, .82, .9, .5], k=.03 * (-1) ** i, polar=False)
    g.lock([K + [0, -.1, .1], K + [0, .75, -.75]], [.98, .95], k=-.40, polar=False, gloss=0); s_ = drift(sway, .7)
    for i, (x, e, z) in enumerate(((-1.5, -9.8, -2.4), (1.5, -10.6, -2.5), (0, -12.6, -3.1), (-.8, -11.6, -3.8), (.9, -9.8, -3.7), (0, -8.4, -1.7))):
        g.lock([K + [0, .6, -.6], K + [x * .7, 2.2, -1.9], K + [x * 1.25, .4, z - .6] + s_ * .3, K + [x * 1.2, e * .6, z - .3] + s_ * .8, K + [x * .5, e, z + .3] + s_ * 1.6], [.7, .95, 1.1, .9, .2], k=.04 * (-1) ** i, polar=False)
    for s in (1, -1): g.lock([(s * 46, .64, 1.08), (s * 60, .9, 1.17), (s * 64, 1.25, 1.10)], [.3, .45, .15], k=.03)
    return g
def curls(h, w):
    g = Hair(h, mass=.34, shine=.16, dark=.30, seam=.24); g.scalp(line(.57, .64, 1.15, back=1.36), k=-.26, lift=1.10, r=.6, gloss=0); r = rnd(23)
    for t, n, l in ((.0, 1, 1.28), (.38, 5, 1.30), (.72, 8, 1.27), (1.05, 8, 1.25), (1.38, 6, 1.13)):                      # rings of tight bunches: each round, light on top, dark where they meet
        for i in range(n):
            az = 360 * (i + .5 * (n % 2)) / n + r.uniform(-5, 5); az = (az + 180) % 360 - 180; tt = t + r.uniform(-.03, .03); a = abs(az)
            if t > .8 and a < (52 if t < 1.2 else 116): continue
            if a < 50: tt = min(tt, .60)
            c = h.at(az, tt, l * r.uniform(.98, 1.05)); R = r.uniform(1.58, 1.80); g.ball(c, R, k=.08, gloss=0.); g.F[-1] = [.55]
            o = c - h.c; o /= np.linalg.norm(o); u = np.cross(o, [0, 1, 0]); u = u / max(np.linalg.norm(u), .1) if abs(o[1]) < .98 else np.array([1., 0, 0]); v = np.cross(u, o); s = 1 if az > 0 else -1; q = (o * .5 + u * s * .75 - v * .55); q /= np.linalg.norm(q)
            g.ball(c + q * R * .72, R * .52, k=.05, gloss=0.); g.F[-1] = [.55]                                             # the end of the spring, tucked out at the side
    return g
def locs(h, w, sway=(0., 0.)):
    g = Hair(h, mass=.34, shine=.12, dark=.34, seam=.22); g.scalp(line(.57, .67, 1.1, back=1.36), k=-.24, lift=1.02); r = rnd(8); s_ = drift(sway, .45); K = h.at(180, .20, 1.24)
    for i, az in enumerate((-66, -44, -24, -5, 14, 33, 52, 72)):        # the front and crown drawn back and knotted, the roots in neat rows
        t0 = line(.57, .67)(az) - .03; q = r.uniform(.66, .74); g.lock([h.at(az, t0, 1.02), h.at(az, t0 * .72, 1.14), h.at(az * 1.25, t0 * .36, 1.17), K + [az * -.004, -.2, .3]], [q * .8, q, q, q * .8], k=(-.06, .05)[i % 2] + r.uniform(-.02, .02), polar=False, root=.10, tip=0)
    for i, (a, b, c) in enumerate((([-1.5, -.2, .5], [-1.1, 1.7, 0], [.7, 1.5, .1]), ([1.5, -.3, .2], [1.2, 1.4, -.5], [-.6, 1.9, -.6]), ([-1.2, .1, -1.0], [0, 1.0, -1.7], [1.3, .1, -1.0]), ([-.9, .6, .9], [.2, 1.2, 1.1], [1.2, .5, .8]))): g.lock([K + a, K + b, K + c], [.72, .82, .72], k=.07 * (-1) ** i, polar=False, root=0, tip=.03)
    for x, e in ((-.9, -7.8), (.8, -9.0), (0, -6.6)): g.lock([K + [x * .4, .5, -.9], K + [x, -.6, -2.2], K + [x * 1.3, -3.6, -2.6] + s_ * .5, K + [x * 1.5, e, -2.0] + s_ * 1.5], [.7, .72, .74, .66], k=.06 * (1 if x else -1), polar=False)
    for ring, (t0, n, l) in enumerate(((.55, 13, 1.17), (.92, 14, 1.12))):   # the rest hang to the shoulders, each its own rope with a blunt end
        for i in range(n):
            az = 360 * (i + .5 * ring) / n + r.uniform(-4, 4); az = (az + 180) % 360 - 180; a = abs(az)
            if a < 84: continue
            e = h.at(az, 1.0, l + .06); end = (-6.0, -8.2, -7.0, -9.0)[(i + ring) % 4] - (.9 if a > 120 else 0); o = np.sign(e[0]) * (.8 if a < 150 else .25)
            p = [h.at(az, t0, 1.03), h.at(az, t0 + .16, l + .05), h.at(az, max(.90, t0 + .1), l + .07), e + [o, -2.6, 0], e + [o * 1.9, end * .7, .15] + s_ * .8, e + [o * 2.1, end, .3] + s_ * 1.6]
            q = r.uniform(.74, .84); wob = r.uniform(.88, 1.1, 6); g.lock(p, [q * .85, q * wob[1], q * wob[2], q * wob[3], q * wob[4], q * .92], k=(-.07, .07)[i % 2] + r.uniform(-.03, .03), polar=False, root=.12, tip=.08)
    return g
def crest(h, w):
    g = Hair(h, mass=.32, shine=.26, seam=.20); g.scalp(line(.58, .64, 1.2, back=1.30), k=-.30, lift=1.05, r=.4, gloss=0)
    for i in range(12):                                                # a mane down the middle, thrown up and back
        u = i / 11; q = -.60 + 1.95 * u; top = 1.74 - .30 * max(0, .25 - u) * 2 - .38 * max(0, u - .25)
        for s in ((-1, 1) if i % 2 else (0,)): g.lock([h.over(s * .85, q, 1.0), h.over(s * 1.05, q + .05, 1 + (top - 1) * .5), h.over(s * .9, q + .20, 1 + (top - 1) * .85), h.over(s * .7, q + .40, top + .05 * (i % 3))], [.95, 1.0, .72, .18], k=.06 * (-1) ** (i // 2 + (s > 0)), polar=False, root=.14)
    for x, a, t in ((.5, 10, .80), (-.7, -14, .72)): g.lock([h.over(x, -.50, 1.1), h.at(a * .5, .50, 1.36) + [x, 0, 0], h.at(a, t, 1.26)], [.7, .85, .18], k=.05 * np.sign(x), polar=False)
    return g
def chin(h, w, sway=(0., 0.)):
    g = Hair(h, mass=.42, shine=.25); g.scalp(line(0.57, 0.77, back=1.36), k=-.2); part = 26
    for i, az in enumerate((86, 96, 108, 122, 138, 154, 172, -168, -150, -134, -118, -102, -88)):
        e = h.at(az, 1.0, 1.22); s_ = drift(sway, .35); end = -6.3 + .75 * (i % 2) + (.5 if abs(az) > 130 else 0); c = h.at(az, 1.0, 1.0) - h.c
        g.lock([h.at(part + (az - part) * .25, .18, 1.05), h.at(az, .52, 1.20), e + [0, -.6, 0], e + [np.sign(e[0]) * .25, -3.8, 0] + s_ * .5, e - c * .22 + [0, end, 0] + s_], [.75, 1.0, 1.08, 1.10, .34], k=.05 * (-1) ** i, polar=False)
    g.lock([(part, .16, 1.06), (-12, .30, 1.22), (-46, .46, 1.22), (-72, .80, 1.23), (-84, 1.5, 1.20)], [.6, .95, 1.05, .9, .25], k=.05)
    g.lock([(part, .18, 1.06), (42, .36, 1.18), (62, .62, 1.20), (82, 1.2, 1.18)], [.6, .9, .85, .25], k=.03); return g
MAKE = [cropped, swept, tousled, loose, braid, tied, curls, locs, crest, chin]
HEADS = dict(m=Head(), f=Head(.96, 1., .98, .88))
def _style(n):
    def draw(b, g, layer):
        """layer "under": all of it, behind the body. "over": what lies in front, on the bare head."""
        w = (round(g.sway * 2) / 2 * dict(s=1, se=1, e=0, ne=-1, n=-1)[g.face], round(g.air * 2) / 2 if g.p.walk else 0.) if n in LONG else ()
        if n not in LONG and layer == "under": return
        lay(b, g, (lambda: MAKE[n - 1](HEADS[g.sex], g.sex == "f", *([w] if w else []))), ("hair", n, w), "hair", layer, bare={1: 2, 9: 99}.get(n))
    return draw
for _n in range(1, 11): globals()[f"hair_{_n}"] = _style(_n)
