"""Stand-in sheets for the Keeper, in the exact format of docs/KEEPER.md, so that the game runs before the real ones are there.
python3 game/tools/keeper/stand_in.py [look out.png]     Writes game/art/keeper/*.png and stand-in.json. A real sheet in art/atlas.json comes before the stand-in of the same name.
Every figure is a mannequin of round solids, turned, lit once and given one of a zone's eight steps for each pixel. One unit is one pixel; x to the Keeper's left, y up, z forwards."""
import json, os, sys
import numpy as np
from math import cos, sin, radians, pi
from PIL import Image
HERE = os.path.dirname(os.path.abspath(__file__)); ART = os.path.join(HERE, "../../art"); PAL = json.load(open(os.path.join(ART, "keeper.json")))["base"]; ZONES = list(PAL)
FIXED = dict(line="16101c", white="e9e2d4", glass="ffcf6a", glow="fff3c0", iron="2b2c38", ironlit="6a6f7e", lip="7e3f3c", mouth="4a2028"); COL = [None] + [c[1:] for z in ZONES for c in PAL[z]] + list(FIXED.values())
RGB = np.array([[0, 0, 0, 0]] + [[int(c[i:i + 2], 16) for i in (0, 2, 4)] + [255] for c in COL[1:]], np.uint8); FIX = {k: 65 + i for i, k in enumerate(FIXED)}; START = {z: 1 + 8 * i for i, z in enumerate(ZONES)}
W, H, FOOT = 96, 116, (48, 108); TURN = [0, 45, 90, 135, 180]; SUN = np.array([-.52, .62, .59])

class View:
    """A picture with depth. scale and origin make the same figure big, for the portraits."""
    def __init__(s, w, h, x0, y0, turn, k=1.): s.w, s.h, s.x0, s.y0, s.k = w, h, x0, y0, k; s.c, s.s = cos(radians(turn)), sin(radians(turn)); s.X, s.Y = np.meshgrid((np.arange(w) + .5 - x0) / k, (y0 - np.arange(h) - .5) / k); s.z = np.full((h, w), -1e9); s.ix = np.zeros((h, w), np.uint8)
    def turn(s, p): x, y, z = p; return x * s.c + z * s.s, y, z * s.c - x * s.s
    def lay(s, on, z, zone, n, bias=0.):
        on = on & (z > s.z); 
        if not on.any(): return
        if zone in FIX: v = np.full(s.z.shape, FIX[zone], np.uint8)
        else: l = .34 + .60 * np.maximum(0, n[0] * SUN[0] + n[1] * SUN[1] + n[2] * SUN[2]) + .08 * n[1] + bias; v = (START[zone] + np.clip((l * 8).astype(int), 0, 7)).astype(np.uint8)
        s.z[on] = z[on]; s.ix[on] = v[on]
    def tube(s, pts, r, zone, bias=0., lift=.22):
        """A limb, a strap, a lock of hair."""
        r = r if hasattr(r, "__len__") else [r] * len(pts); q = [s.turn(p) for p in pts]
        for (a, b, ra, rb) in zip(q, q[1:], r, r[1:]):
            m = max(ra, rb) + 1; lo, hi = min(a[0], b[0]) - m, max(a[0], b[0]) + m; ya, yb = a[1] - lift * a[2], b[1] - lift * b[2]; x0, x1 = max(0, int(lo * s.k + s.x0)), min(s.w, int(hi * s.k + s.x0) + 2); y0, y1 = max(0, int(s.y0 - (max(ya, yb) + m) * s.k)), min(s.h, int(s.y0 - (min(ya, yb) - m) * s.k) + 2)
            if x0 >= x1 or y0 >= y1: continue
            X, Y = s.X[y0:y1, x0:x1], s.Y[y0:y1, x0:x1]; dx, dy = b[0] - a[0], yb - ya; l = dx * dx + dy * dy; t = np.clip(((X - a[0]) * dx + (Y - ya) * dy) / l, 0, 1) if l > 1e-6 else np.zeros_like(X); R = ra + (rb - ra) * t; u, v = X - a[0] - t * dx, Y - ya - t * dy; d = R * R - u * u - v * v; on = d > 0; h = np.sqrt(np.maximum(d, 0)); z = a[2] + (b[2] - a[2]) * t + h
            s.part(y0, y1, x0, x1, on, z, zone, (u / R, v / R, h / R), bias)
    def part(s, y0, y1, x0, x1, on, z, zone, n, bias):
        o = View.__new__(View); o.z, o.ix = s.z[y0:y1, x0:x1], s.ix[y0:y1, x0:x1]; o.lay(on, z, zone, n, bias)
    def lathe(s, rows, zone, bias=0., arc=None, hem=None, fold=0., inside=-.3, at=(0, 0)):
        """Something round about the middle: a chest, a coat, a hood. rows: [y, half width, half depth, forward], top to bottom. arc(azimuth, y): where it is there at all; hem(azimuth): how far down it goes."""
        r = np.array(rows, float)[::-1]; y0, y1 = max(0, int(s.y0 - r[-1, 0] * s.k)), min(s.h, int(s.y0 - r[0, 0] * s.k) + 1)
        if y0 >= y1: return
        X, Y = s.X[y0:y1], s.Y[y0:y1]; g = lambda i: np.interp(Y, r[:, 0], r[:, i]); rx, rz, cz = g(1), g(2), g(3) + at[1]; slope = np.gradient(rx, axis=0) * s.k if len(rx) > 1 else 0 * rx
        A, B = rx * s.c, rz * s.s; R = np.hypot(A, B); p0 = np.arctan2(B, A); u = X - at[0] * s.c - cz * s.s; t = np.clip(u / np.maximum(R, 1e-6), -1, 1); on = np.abs(u) < R; w = np.arccos(t)
        for k in (0, 1):
            a, b = p0 + w, p0 - w; f = lambda p: -rx * np.cos(p) * s.s + rz * np.sin(p) * s.c; za, zb = f(a), f(b); front = za > zb; p = np.where(front, a, b) if k == 0 else np.where(front, b, a); z = np.where(front, za, zb) if k == 0 else np.where(front, zb, za)
            az = np.degrees(np.arctan2(rx * np.cos(p), rz * np.sin(p))); ok = on.copy()
            if arc is not None: ok &= arc(az, Y)
            if hem is not None: ok &= Y > hem(az)
            nx, nz = np.cos(p) / np.maximum(rx, .1), np.sin(p) / np.maximum(rz, .1); l = np.hypot(nx, nz); nx, nz = nx / l, nz / l; vx, vz = nx * s.c + nz * s.s, nz * s.c - nx * s.s; ny = np.clip(slope, -.8, .8); m = np.sqrt(1 + ny * ny)
            br = bias + (inside if k else 0) + (fold * np.sin(np.radians(az) * 9) * np.clip((r[-1, 0] - Y) / (r[-1, 0] - r[0, 0] + .01), .1, 1) if fold else 0); o = View.__new__(View); o.z, o.ix = s.z[y0:y1], s.ix[y0:y1]; o.lay(ok, z - at[0] * s.s + cz * s.c - (.4 if k else 0), zone, (vx / m, ny / m, np.abs(vz) / m), br)
            if arc is None and hem is None: break
    def dot(s, p, w, h, zone, step=0, near=2.):
        """A few pixels on a surface, if they face us: eyes, buckles."""
        x, y, z = s.turn(p); X, Y = int(round(x * s.k + s.x0 - w / 2)), int(round(s.y0 - y * s.k - h / 2)); v = FIX[zone] if zone in FIX else START[zone] + step
        for j in range(max(0, Y), min(s.h, Y + h)):
            for i in range(max(0, X), min(s.w, X + w)):
                if s.z[j, i] < z + near and z > s.z[j, i] - near - 1: s.ix[j, i] = v
    def lines(s, jump=2.6):
        """A darker step behind every edge, and the outline."""
        z, ix = s.z, s.ix; dark = np.zeros_like(ix, bool)
        for dy, dx in ((0, 1), (0, -1), (1, 0), (-1, 0)): o = np.roll(z, (dy, dx), (0, 1)); dark |= (o - z > jump) & (o > -1e8)
        k = dark & (ix > 0) & (ix < 65); step = (ix[k] - 1) % 8; ix[k] -= np.minimum(step, 3).astype(np.uint8); full = ix > 0; e = np.zeros_like(full)
        for dy, dx in ((0, 1), (0, -1), (1, 0), (-1, 0)): e |= np.roll(full, (dy, dx), (0, 1))
        e[0] = e[-1] = e[:, 0] = e[:, -1] = False; ix[e & ~full] = FIX["line"]; return s

# ---- the bodies: shoulders, chest, waist, hips, limbs, stance -------------------------------------------------------------
class Body:
    def __init__(b, sex, sh, chest, waist, hips, arm, leg, neck, deep, stand): b.sex, b.sh, b.chest, b.waist, b.hips, b.arm, b.leg, b.neck, b.deep, b.stand = sex, sh, chest, waist, hips, arm, leg, neck, deep, stand
    def torso(b, y, more=0.):
        """Half width, half depth and lean at a height."""
        f = b.sex == "f"; Y = [40, 45, 50, 55, 60, 64, 67, 70]; w = [b.hips * .9, b.hips, (b.hips + b.waist) / 2, b.waist, (b.chest + b.waist) / 2 + .6, b.chest, b.chest * .93, b.neck + 1.5]; d = [b.deep * .8, b.deep * .86, b.deep * .8, b.deep * .76, b.deep * .95, b.deep, b.deep * .85, b.neck + .4]; c = [0, -.4, 0, .4, .8 if f else .4, .9 if f else .5, 0, -.4]
        return [y, np.interp(y, Y, w) + more, np.interp(y, Y, d) + more, np.interp(y, Y, c)]
BODY = dict(m1=Body("m", 12.6, 10.0, 7.6, 7.4, 2.5, 3.3, 3.2, 6.0, 4.4), m2=Body("m", 14.8, 12.0, 8.8, 8.2, 3.1, 4.0, 3.9, 7.0, 5.2), m3=Body("m", 17.0, 14.2, 12.0, 10.4, 3.9, 4.8, 4.7, 8.6, 6.2),
            f1=Body("f", 10.8, 8.6, 6.0, 8.0, 2.1, 3.2, 2.7, 5.6, 4.0), f2=Body("f", 12.8, 10.2, 7.4, 9.0, 2.7, 3.9, 3.2, 6.4, 4.6), f3=Body("f", 14.8, 12.2, 10.2, 11.2, 3.4, 4.8, 3.8, 7.8, 5.6))
HEAD = dict(m=[[93, .8, 1, -.4], [91.6, 5, 5.8, -.4], [89, 7.2, 8.2, -.4], [85, 7.8, 9, -.3], [81, 7.5, 8.6, 0], [77, 6.8, 7.4, .6], [74, 5.8, 5.8, 1.6], [71.6, 3.6, 3.4, 2.8], [71, 2, 1.8, 3.2]], f=[[93, .8, 1, -.4], [91.6, 4.8, 5.6, -.4], [89, 6.9, 7.9, -.4], [85, 7.4, 8.6, -.3], [81, 7.0, 8.1, 0], [77, 6.0, 6.8, .7], [74.4, 4.4, 5, 1.8], [72.4, 2.4, 2.8, 2.9], [72, 1.4, 1.4, 3.2]])
STRIDE = [(9, 0, 0), (4.5, 0, 0), (-2, 0, 0), (-8.5, 2.2, 0), (-5, 7, 0), (4.5, 4.4, 0)]
class Pose:
    def __init__(p, walk, k, b):
        p.walk, p.k = walk, k; p.sway = sin(k / 6 * 2 * pi) if walk else 0; p.bob = [-1, 0, 1, -1, 0, 1][k] if walk else [0, 0, -1, -1][k]; p.leg = {}; p.arm = {}
        for side, q in ((1, k), (-1, (k + 3) % 6)):
            f, up, _ = STRIDE[q]; p.leg[side] = (side * b.stand * .8, f, up) if walk else (side * b.stand, 1.6 if side < 0 else -1, 0); s = -f * .62 if walk else .8; p.arm[side] = (s if side < 0 else s * .45, )
def limbs(v, b, p, sleeves="main", trousers="trim", boots="leather", boot=18, cuff=.72, gloves=None, bracer=None, wide=0.):
    o = p.bob
    for side in (1, -1):
        x, f, up = p.leg[side]; hip = (side * b.hips * .48, 45 + o, 0); foot = (x, 4 + up, f); knee = ((hip[0] + x) / 2 + side * .5, (hip[1] + foot[1]) / 2 + 2, f / 2 + 2.4 + up * .5); at = lambda t: tuple(knee[i] + (foot[i] - knee[i]) * t for i in range(3)); v.tube([hip, knee, foot], [b.leg + 1.2 + wide * .4, b.leg - .2 + wide * .5, b.leg - 1.1 + wide * .3], trousers, -.04)
        t = max(0, 1 - (boot - 4) / max(knee[1] - foot[1], 1)); v.tube([at(t), foot], [b.leg + .1, b.leg - .5], boots); v.tube([at(t), at(min(1, t + .14))], b.leg + .7, boots, .1); v.tube([(x, 2.6 + up, f - 1.5), (x + side * .8, 2 + up, f + 5.4)], [2.9, 2.3], boots)
        s = p.arm[side][0]; sh = (side * (b.sh - 1), 64.5 + o, 0); out = 1.6 if side < 0 else 2.6; el = (side * (b.sh + out), 52.5 + o, s * .5 - .6); ha = (side * (b.sh + out - .4), 41.5 + o + abs(s) * .25, s + 3); m = tuple(el[i] + (ha[i] - el[i]) * cuff for i in range(3))
        v.tube([sh, el], [b.arm + .9, b.arm + .1], sleeves); v.tube([el, m], [b.arm + .1 + wide * .4, b.arm - .5 + wide * .6], sleeves if cuff > .3 else "skin"); v.tube([m, ha], [b.arm - .8, b.arm - 1.1], gloves or "skin")
        if bracer: v.tube([tuple(el[i] + (ha[i] - el[i]) * .4 for i in range(3)), tuple(el[i] + (ha[i] - el[i]) * .82 for i in range(3))], [b.arm + .5, b.arm - .2], bracer)
        h = (ha[0], ha[1] - 1.6, ha[2] + .4); v.tube([ha, h], b.arm - .4 if not gloves else b.arm + .3, gloves or "skin")
        if side > 0: lantern(v, h, p)
def lantern(v, h, p):
    x, y, z = h; x += p.sway * .8; v.tube([(x, y - 1, z), (x, y - 4, z)], .8, "iron"); v.tube([(x, y - 5, z), (x, y - 6, z)], [1.6, 3.2], "ironlit"); v.tube([(x, y - 9, z), (x, y - 12.4, z)], 2.7, "glass"); v.tube([(x, y - 10.4, z + 1.6), (x, y - 11.2, z + 1.6)], 1.5, "glow"); v.tube([(x, y - 15, z), (x, y - 15.6, z)], 3, "iron")
def head(v, b, o):
    v.lathe([[75 + o, b.neck, b.neck, .2], [64 + o, b.neck + .8, b.neck + .6, -.4]], "skin", -.1); v.lathe([[y + o, *r] for y, *r in HEAD[b.sex]], "skin")
    for s in (1, -1): v.tube([(s * 7.4, 83 + o, -.6), (s * 7, 79.6 + o, 0)], [1.5, 1], "skin", -.05, 0)
    v.tube([(0, 83 + o, 7.8), (0, 79 + o, 9.2)], [.8, 1.3 if b.sex == "m" else 1], "skin", .06, 0)
def face(v, b, o, mood=0):
    big = v.k > 2; n = lambda a, big_: big_ if big else a
    for s in (1, -1):
        x = s * 3.4; up = {0: 0, 1: .2, 2: .6 if s else 0, 3: -.5}[mood]
        if big: v.dot((x, 82.6 + o, 7.2), 9, 5, "line"); v.dot((x, 82.5 + o, 7.2), 9, 3 if mood != 1 else 2, "white"); v.dot((x, 82.5 + o, 7.3), 4, 3, "eyes", 4); v.dot((x, 82.5 + o, 7.4), 2, 2, "line"); v.dot((x + s * .3, 85 + o + up * .4, 7), 12, 3, "hair", 2); v.dot((x - s * 1.2, 84.8 + o - up * .9, 7.4), 5, 3, "hair", 1)
        else: v.dot((x, 82.5 + o, 7.2), 3, 2, "line"); v.dot((x, 82.1 + o, 7.2), 1, 1, "eyes", 5); v.dot((x + s * 1.2, 82.1 + o, 7), 1, 1, "white"); v.dot((x, 85 + o, 7.4), 3, 1, "hair", 1)
    if big:
        v.dot((0, 76 + o, 7.2), 13, 2, "mouth"); v.dot((0, 75.2 + o, 7.2), 9, 3, "lip")
        if mood in (1, 2, 3): [v.dot((s * 2.6, 76 + o + (.7 if mood == 1 else -.6), 6.6), 3, 2, "mouth") for s in (1, -1)]
    else: v.dot((0, 76 + o, 7.2), 3, 1, "mouth")
# ---- ten outfits --------------------------------------------------------------------------------------------------------------
def outfit(v, b, p, n, only_top=False):
    o = p.bob; T = lambda y, m=0.: (lambda r: [r[0] + o, *r[1:]])(b.torso(y, m)); sw = p.sway; away = lambda lo: lambda a, y: np.abs(a) > lo
    top = lambda zone, m=.8, to=44, **k: v.lathe([T(y, m) for y in (69, 67, 64, 60, 55, 50, to)], zone, **k)
    def skirt(zone, y0, y1, flare, open_=0, m=1.2, fold=.09, bias=0., ragged=0.): r = T(y0, m); w = 6 * abs(sw) if p.walk else 0; v.lathe([r, [(y0 + y1) / 2 + o, r[1] + flare * .55, r[2] + flare * .5 + w * .3, r[3] - .4], [y1 + o - 3, r[1] + flare, r[2] + flare * .9 + w * .8, r[3] - 1]], zone, bias, arc=(lambda a, y: np.abs(a) > open_ * np.clip((y0 + o - y) / (y0 - y1), 0, 1) ** .5) if open_ else (lambda a, y: a < 999), hem=lambda a: y1 + o + ragged * np.sin(np.radians(a) * 7), fold=fold)
    def belt(zone="leather", y=47, h=3, buckle=True): r = T(y, 1.6); v.lathe([[r[0] + h / 2, *r[1:]], [r[0] - h / 2, *r[1:]]], zone, -.05); buckle and v.dot((0, y + o, r[2] + r[3]), 3 if v.k < 2 else 9, 3 if v.k < 2 else 9, "metal", 6)
    def cape(zone, y1, wide, open_=70, side=0, out=2.5, bias=0., ragged=1.): v.lathe([T(69, 1), [66 + o, b.sh * .92, b.deep * .95, -.4], [62 + o, b.sh + 2.6, b.deep + 1.4, -.8], [(62 + y1) / 2 + o, b.sh + wide * .6, b.deep + out, -2 - abs(sw)], [y1 + o - 2, b.sh + wide, b.deep + out * 1.4 + abs(sw) * 3, -3 - abs(sw) * 2]], zone, bias, arc=lambda a, y: (np.abs(a) > open_) if not side else ((a * side > 20) & (np.abs(a) < 178)) | (np.abs(a) > 150), hem=lambda a: y1 + o + ragged * np.sin(np.radians(a) * 5), fold=.08)
    def collar(zone, h, m=1.6, open_=25, bias=.04): v.lathe([[69 + h + o, b.neck + m + .8, b.neck + m + .6, -.6], [66 + o, b.neck + m + 1.6, b.neck + m + 1, -.4]], zone, bias, arc=away(open_))
    def ring(zone, y, r, w, d, bias=0.): v.tube([(w * sin(a), y + o + 1.2 * -cos(a), d * cos(a) - .4) for a in np.linspace(0, 2 * pi, 13)], r, zone, bias, 0)
    def strap(zone, a, c, r=1.1): ys = np.linspace(66, 47, 6); v.tube([(x, y + o, np.sqrt(max(0, 1 - min(1, (x / (T(y)[1] + .1))) ** 2)) * (T(y)[2] + 1.2) + T(y)[3]) for x, y in zip(np.linspace(a, c, 6), ys)], r, zone, .02, 0); v.tube([(x, y + o, -np.sqrt(max(0, 1 - min(1, (x / (T(y)[1] + .1))) ** 2)) * (T(y)[2] + 1.2) + T(y)[3]) for x, y in zip(np.linspace(a, c, 6), ys)], r, zone, .02, 0)
    def shoulder(side, zone, r, drop=0): x = side * (b.sh + .3); [v.tube([(x - side * 2, 66.4 + o - i * 3.2, 0), (x + side * (1.2 + i * .5), 64.4 + o - i * 3.2, .6)], [r - i * .5, r - .4 - i * .5], zone, .06 - i * .05, 0) for i in range(3 if drop else 1)]
    def pouch(x, y, z, r=2.4): v.tube([(x, y + o, z), (x, y - 3 + o, z)], [r, r * 1.05], "leather", .04, 0)
    if n == 1: limbs(v, b, p, gloves="leather", bracer="leather", boot=20); top("trim", .6); top("main", 1.2, arc=away(16)); skirt("main", 48, 17, 5.5, 32); belt(); cape("trim", 26, 1, 95, side=-1); collar("main", 3); shoulder(-1, "metal", 5.2, 1); pouch(b.hips * .8, 45, 4)
    elif n == 2: limbs(v, b, p, "trim", bracer="leather", boot=16); top("trim", .5); top("leather", 1.3, 42, arc=away(4)); belt(); skirt("leather", 46, 36, 1.5, 8); cape("main", 13, 4, 62); ring("main", 67, 3.6, b.neck + 5, b.neck + 4, .02); v.tube([(0, 69 + o, -7), (0, 62 + o, -9.4)], [5, 3], "main", 0, 0)
    elif n == 3: limbs(v, b, p, "trim", gloves="leather", bracer="metal", boot=17); top("main", 1.8, 46); [v.dot((x, y + o, b.deep + 1.6), 1 if v.k < 2 else 4, 1 if v.k < 2 else 4, "metal", 6) for y in (50, 54, 58, 62) for x in (-7, -3.6, 3.6, 7)]; skirt("trim", 47, 27, 4.5, 0, 1.6, .16); belt(h=4); v.lathe([[72.4 + o, b.neck + 1.8, b.neck + 1.8, 0], [68 + o, b.neck + 3.4, b.neck + 2.6, 0], [64.6 + o, b.chest * .8, b.deep * .98, .4]], "metal", .02); [shoulder(s, "metal", 4.6, 1) for s in (1, -1)]
    elif n == 4: limbs(v, b, p, "main", gloves="leather", boot=25); top("main", 1.2, 46); belt(buckle=False, y=46); strap("leather", b.chest * .7, -b.hips * .9); x = -b.hips - 1; v.tube([(x, 44 + o, -1), (x - .6, 36 + o, -1)], [4.4, 4.6], "leather", .06); v.tube([(x - 1, 43 + o, 1.6), (x - 1.4, 40 + o, 2.4)], 3.6, "leather", .14); ring("trim", 68, 2.8, b.neck + 2.6, b.neck + 2.4, .08); v.tube([(-3, 68 + o, -6), (-7, 58 + o - abs(sw), -9 - 2 * abs(sw)), (-8 - sw, 48 + o, -9 - 4 * abs(sw))], [2.4, 2.6, 3], "trim", .04, 0)
    elif n == 5: limbs(v, b, p, "trim", gloves="leather", boot=13, cuff=.05); top("trim", .5); f = lambda a, y: np.abs(a) < 62; v.lathe([T(y, 1.7) for y in (63, 60, 55, 50, 46)] + [[34 + o, b.hips + 2.6, b.deep + 2, .6], [20 + o, b.hips + 3.4, b.deep + 3.4 + abs(sw) * 3, .8]], "leather", .02, arc=f); [strap("leather", s * 6, -s * 8, 1.4) for s in (1, -1)]; belt("main", 48, 4); v.tube([(-b.hips - 1, 46 + o, 0), (-b.hips - 2.4, 33 + o, 0)], [1, 1], "leather"); v.tube([(-b.hips - 2.6, 33 + o, -2.6), (-b.hips - 2.6, 33 + o, 3)], 2.2, "metal")
    elif n == 6: limbs(v, b, p, "main", "trim", boot=22, wide=1.6); top("main", 2.4); skirt("main", 47, 25, 8.5, 0, 2.4, .05); [v.dot((1.4, y + o, b.deep + 2.8), 2 if v.k < 2 else 6, 1 if v.k < 2 else 4, "metal", 5) for y in (36, 41, 53, 58, 63)]; ring("leather", 47, 1.7, T(47, 2.8)[1], T(47, 2.8)[2], .16); v.tube([(4, 47 + o, b.deep + 2), (5 + sw, 36 + o, b.deep + 4)], [1.5, 1.2], "leather", .16); collar("main", 8, 2.6, 22, .08); cape("main", 54, .6, 0, out=1.6, bias=.05, ragged=0)
    elif n == 7: limbs(v, b, p, "main", "trim", boot=9, wide=1.2, bracer="trim"); [v.tube([(p.leg[s][0] - s * 2, y + p.leg[s][2], p.leg[s][1] * .7 + 2), (p.leg[s][0] + s * 3, y + 3 + p.leg[s][2], p.leg[s][1] * .7 + 2)], 1.3, "leather", .1, 0) for s in (1, -1) for y in (9, 14, 19)]; top("main", 2); skirt("main", 47, 30, 3.5, 18, 2, .1); belt(h=5); rng = np.random.default_rng(7); [v.tube([(x * (b.sh + 2), 67 + o - 3.4 * x * x + y, z), (x * (b.sh + 4.4), 60.5 + o - 4 * x * x + y, z * 1.25)], [4.2, 2.6], "trim", c, 0) for x, y, z, c in [(sin(a), rng.uniform(-1, 1.4), 6.4 * cos(a), rng.uniform(-.08, .16)) for a in np.linspace(0, 2 * pi, 19)]]
    elif n == 8: limbs(v, b, p, "main", "trim", boot=10, wide=1); top("main", 1.2); skirt("main", 48, 8, 4, 0, 1.2, .07); [v.dot((0, y + o, b.deep + 1.8 + (48 - y) * .07 if y < 48 else b.deep + 1.4), 1 if v.k < 2 else 5, 1 if v.k < 2 else 5, "metal", 6) for y in range(18, 64, 4)]; [v.lathe([[69 + o, b.neck + 3.4, b.neck + 2.6, 0], T(64, 2.2), T(50, 2.4), [24 + o, b.hips + 4, b.deep + 4.4, 0]], "trim", .06, arc=lambda a, y, s=s: (a * s > 14) & (a * s < 42)) for s in (1, -1)]; ring("trim", 68, 2, b.neck + 3, b.neck + 2.6, .06); strap("leather", -8, 8); x = b.hips + 1.6; v.tube([(x, 46 + o, 1), (x, 40 + o, 1)], 3.4, "leather", .06); v.tube([(x + .6, 45 + o, 2), (x + .6, 41 + o, 2)], 2.9, "trim", .2); collar("main", 4, 1.2, 12)
    elif n == 9: limbs(v, b, p, "main", "trim", gloves="leather", boot=27); top("main", .7, 45); [v.tube([(s * 5, 64 + o, b.deep + .8), (s * 2.4, 48 + o, b.deep + .3)], .7, "trim", .16, 0) for s in (1, -1)]; skirt("main", 47, 38, 2.6, 0, .8, .14); belt(h=2); cape("trim", 40, 3, side=1, ragged=0, bias=.02); collar("trim", 5, 1, 0, .16); shoulder(-1, "main", 4.6); v.tube([(-b.hips - 1, 47 + o, 3), (-b.hips - 4, 24 + o, -9)], [1.1, .7], "metal"); v.tube([(-b.hips - 1, 48 + o, 4), (-b.hips, 52 + o, 6)], [1.8, 1], "metal", .1)
    elif n == 10: limbs(v, b, p, "trim", "trim", boot=8, cuff=.5); top("main", 1.4, arc=lambda a, y: a < 999); skirt("main", 48, 24, 3.6, 14, 1.4, .13); v.lathe([T(53, 2), T(49, 2.4), T(43, 2.4)], "trim", .06, fold=.05); v.tube([(-5, 45 + o, b.deep + 2), (-6 - sw, 30 + o, b.deep + 4)], [2.2, 2.8], "trim", .06); [v.tube([(-s * 3 * (s > 0), 58 + o, b.deep + 1.4), (s * 7, 68 + o, 3)], 1, "trim", .18, 0) for s in (1, -1)]; ring("main", 67.5, 3.2, b.neck + 4.4, b.neck + 3.6, .08); v.tube([(0, 69 + o, -6.6), (0, 60 + o, -9)], [5.4, 3], "main", .05, 0); strap("leather", 9, -9, .8)
# ---- hair and beards, on the skull ------------------------------------------------------------------------------------------------
def cap(v, k=1.6, line=86, back=74, zone="hair", bias=0., side=None):
    """Hair that lies on the skull: line is where it begins over the brow, back how far down it goes behind."""
    g = lambda a: np.where(np.abs(a) < 48, line, np.where(np.abs(a) < 82, line - 4.6 * (np.abs(a) - 48) / 34 - 1, back)); v.lathe([[93 + k, 1, 1, -.4], [91.8 + k, 5.4, 6.4, -.6], [89 + k * .5, 7.6 + k * .8, 8.6 + k * .8, -.6], [85, 7.9 + k, 9.1 + k, -.6], [80, 7.5 + k, 8.7 + k, -.7], [75, 6.2 + k, 7.2 + k, -1], [72, 4.6 + k, 5.4 + k, -1.4]], zone, bias, arc=side or (lambda a, y: a < 999), hem=g, fold=.05, inside=-.2)
def ringlets(n, r0, y0, spread, seed): rng = np.random.default_rng(seed); return [(a + rng.uniform(-.1, .1), rng.uniform(-1, 1), rng.uniform(.8, 1.2)) for a in np.linspace(0, 2 * pi, n, endpoint=False)]
def hair(v, n, sex, sway=0.):
    L = lambda pts, r, bias=0.: v.tube(pts, r, "hair", bias, 0); round_ = lambda a, r, y, m=0: (sin(a) * r, y, cos(a) * (r + 1) - .6 + m)
    if n == 1: cap(v, .7, 87.4, 77)
    elif n == 2: cap(v, 1.4, 88, 74); [L([(x, 89.4, 7 - abs(x) * .3), (x * 1.15, 94.6 - abs(x) * .25, 1), (x * 1.1, 91 - abs(x) * .3, -7.6), (x * .9, 77, -9)], [1.4, 2.2, 2.2, 1], .04 * (x % 2)) for x in (-6, -3.6, -1.2, 1.2, 3.6, 6)]
    elif n == 3: cap(v, 1.4, 87, 75); [L([(sin(a) * 4, 93, cos(a) * 4), (sin(a) * 8.6, 92 + u * 2, cos(a) * 9), (sin(a) * (9.8 + u), 86.4 + u * 2 + (1.6 if abs(a - pi) > 2.4 else 0), cos(a) * (10 + u))], [2.8, 2.6, .8], .06 * u) for a, u, w in ringlets(13, 0, 0, 0, 3)]
    elif n == 4: cap(v, 1.8, 87.6, 72); [L([round_(a, 6, 92), round_(a, 9.4, 84), (sin(a) * 10, 72, cos(a) * 9.4 - 1.6), (sin(a) * 10.4 + sway, 58 - 2 * abs(sin(a * 3)), cos(a) * 9 - 3 - abs(sway) * 1.4)], [2, 2.6, 3, 1.2], .05 * (i % 2)) for i, a in enumerate(np.radians([72, 92, 112, 132, 152, 172, 192, 212, 232, 252, 272, 288]))]
    elif n == 5: cap(v, 1.4, 87.8, 74); s = np.linspace(0, 1, 7); [L([(sway * t * 2 + (1.2 if i % 2 else -1.2), 78 - 32 * t, -9.4 - 1.8 * sin(t * 3) - abs(sway) * t)] * 2, 3.2 - t * 1.1, .06 * (i % 2)) for i, t in enumerate(s)]; v.tube([(sway * 2, 44, -9.6), (sway * 2.2, 41, -9.6)], [1.8, 1], "hair")
    elif n == 6: cap(v, 1.3, 88, 75); L([(0, 86, -9.6), (0, 86, -11.6)], 2.6, .06); L([(0, 86, -12), (sway, 79, -14), (sway * 2.4, 68, -12.4 - abs(sway))], [3, 3.6, 1.2], .04); L([(5, 88, 7), (8, 82, 5.4), (8.4, 76, 5)], [1, .9, .5])
    elif n == 7: cap(v, 2, 87.4, 74); rng = np.random.default_rng(5); [L([(sin(a) * r, y, cos(a) * (r + 1) - .8)] * 2, rng.uniform(2.6, 3.5), rng.uniform(-.06, .08)) for y, r, k, lo in ((94, 4, 6, 0), (91, 7.6, 11, 0), (86.6, 9.6, 13, .75), (81, 10.2, 12, 1.15), (75.6, 9.6, 10, 1.3)) for a in np.linspace(lo, 2 * pi - lo, k, endpoint=lo > 0)]
    elif n == 8: cap(v, 1.4, 88, 74); [L([(sin(a) * 4, 93.6, cos(a) * 4), round_(a, 8.8, 88), (sin(a) * 10, 76, cos(a) * 9.6 - 1), (sin(a) * 10.4 + sway, 63 + 2 * cos(a * 5), cos(a) * 9.6 - 2 - abs(sway))], [1.5, 1.6, 1.5, 1.2], .1 * (i % 2)) for i, a in enumerate(np.linspace(.95, 2 * pi - .95, 15))]
    elif n == 9: cap(v, .5, 86.6, 77, bias=-.12); [L([(0, 91 + 1.5 * sin(t * 3), 8 - 17 * t), (0, 96.4 + 3.6 * sin(t * 2.6 + .3), 7 - 18 * t)], [2.6, 1.6], .06 * (i % 2)) for i, t in enumerate(np.linspace(0, 1, 9))]
    elif n == 10: cap(v, 1.8, 86.4, 73); [L([round_(a, 6.4, 91), round_(a, 9.6, 84), (sin(a) * 9.8, 73.6, cos(a) * 9.6 - .6), (sin(a) * 8.8, 71, cos(a) * 8.8 - .4)], [2, 2.4, 2.8, 1.4], .05 * (i % 2)) for i, a in enumerate(np.radians([58, 78, 100, 124, 148, 172, 196, 220, 244, 266, 286, 302]))]
def beard(v, n, sex, sway=0.):
    L = lambda pts, r, bias=0.: v.tube(pts, r, "beard", bias, 0); F = HEAD[sex]
    def on(lo, hi, wide, m=.7, bias=0., mouth=True): v.lathe([[y, a + m, c + m, d] for y, a, c, d in F if y < 86], "beard", bias, arc=lambda a, y: (np.abs(a) < wide) & (y < np.where(np.abs(a) > 40, hi + (np.abs(a) - 40) * .12, hi)) & (y > lo) & ~((np.abs(a) < 20) & (y > 74.6) & (y < 76.4) & mouth), hem=lambda a: lo + 0 * a, inside=-9); 
    tash = lambda out=5, y=77, r=1.1, end=.6, dy=-1.2: [L([(s * .5, 77.9, 8.4), (s * out * .55, y + .3, 7.8), (s * out, y + dy, 6)], [r, r, end], .04) for s in (1, -1)]
    if n == 1: v.lathe([[y, a + .15, c + .15, d] for y, a, c, d in F if y < 86], "beard", .02, arc=lambda a, y: (np.abs(a) < 88) & (y < 76.8 + np.maximum(0, np.abs(a) - 46) * .12) & ((np.floor(y * v.k) + np.floor(a * .3)) % 2 < 1), inside=-9)
    elif n == 2: tash()
    elif n == 3: tash(7.4, 76.6, 1.2, .5, .4); [L([(s * 7, 77, 6), (s * 8.2, 79.6, 5.6)], [.8, .5]) for s in (1, -1)]
    elif n == 4: tash(4, 76.8, .9); on(70, 75, 30, .9); L([(0, 73, 7), (0, 69.4, 7)], [2, 1])
    elif n == 5: on(70, 77.4, 92, .8); tash(4.4, 77, 1)
    elif n == 6: on(70, 78, 95, 1.6); tash(5, 77, 1.4); L([(-3, 72, 5.4), (0, 69, 6.6), (3, 72, 5.4)], [2.6, 3.2, 2.6])
    elif n == 7: on(70, 78, 95, 1.6); tash(5.4, 77, 1.5); [L([(x, 73, 6), (x * 1.1, 65, 8), (x * .5 + sway * .7, 55 + abs(x), 8.6)], [2.4, 2.8, .9], .05 * (i % 2)) for i, x in enumerate((-4, -2, 0, 2, 4))]
    elif n == 8: on(70, 78, 95, 1.4); tash(5.2, 77, 1.4); [L([(sway * i * .16 + (.7 if i % 2 else -.7), 70 - i * 2.8, 7.6)] * 2, 2.5 - i * .16, .07 * (i % 2)) for i in range(6)]; v.tube([(sway * .9, 55.6, 7.8), (sway, 54.6, 7.8)], 1.5, "metal")
    elif n == 9: v.lathe([[y, a + 1.1, c + 1.1, d] for y, a, c, d in F if y < 86], "beard", 0, arc=lambda a, y: (np.abs(a) > 42) & (np.abs(a) < 92) & (y > 73) & (y < 84), inside=-9)
    elif n == 10: tash(4.6, 76.9, 1); L([(0, 74.2, 7.4), (0, 70, 7.8)], [1.3, .7])
# ---- putting them on sheets ----------------------------------------------------------------------------------------------------------
def figure(body, n, turn, walk, k): b = BODY[body]; p = Pose(walk, k, b); v = View(W, H, *FOOT, turn); head(v, b, p.bob); outfit(v, b, p, n); v.lines(); face(v, b, p.bob); x, y, z = v.turn((0, 83 + p.bob, 0)); return v.ix, [int(FOOT[0] + x), int(FOOT[1] - y)]
def layers(draw, sex, w, h, x0, y0, turn, k, sway):
    """A part on the head: what is seen in front of the body, and what hangs behind it."""
    v = View(w, h, x0, y0, turn, k); skull = View(w, h, x0, y0, turn, k); head(skull, BODY["m2" if sex == "m" else "f2"], 0); draw(v, sway); v.lines(); behind = np.full_like(v.z, -1e9); t = v.Y < 71; z = np.where(v.z > -1e8, v.z, -1e9); d = v.Z = z
    grown = z.copy()
    for dy, dx in ((0, 1), (0, -1), (1, 0), (-1, 0)): grown = np.maximum(grown, np.roll(z, (dy, dx), (0, 1)))
    front = np.where(t, grown > (0 if abs(turn - 90) > 1 else -3), grown > np.where(skull.z > -1e8, skull.z - .2, -99)); over, under = v.ix.copy(), v.ix.copy(); over[~front] = 0; under[front] = 0; return over, under
def save(name, rows):
    im = np.vstack([np.hstack(r + [np.zeros_like(r[0])] * (max(map(len, rows)) - len(r))) for r in rows]); i = Image.fromarray(im, "P"); i.putpalette(RGB[:, :3].tobytes() + bytes(768 - 3 * len(RGB))); os.makedirs(os.path.join(ART, "keeper"), exist_ok=True); f = f"keeper/{name}.png"; i.save(os.path.join(ART, f), transparency=0, optimize=True); return f"art/{f}"
def anims(): return {k: dict(row=r, frames=n, fps=f, loop=l) for k, r, n, f, l in (("idle", 0, 4, 3.5, True), ("walk", 5, 6, 10, True), ("run", 5, 6, 13, True), ("hold", 0, 4, 4, True), ("throw", 0, 4, 9, False), ("sit", 0, 4, 3, True), ("talk", 0, 2, 5, True))}
def one(body, n): a = [[figure(body, n, t, w, k) for k in range(6 if w else 4)] for w in (0, 1) for t in TURN]; return f"keeper/{body}-{n}", dict(image=save(f"{body}-{n}", [[q[0] for q in r] for r in a]), w=W, h=H, foot=list(FOOT), faces=5, dense=2, head=dict(idle=[[q[1] for q in r] for r in a[:5]], walk=[[q[1] for q in r] for r in a[5:]]), anims=anims())
HB = (64, 80, 32, 113)                                                     # a frame of hair: its size, and where the ground under the head would be
def part(kind, n, sex):
    f = hair if kind == "hair" else beard; draw = lambda v, s: f(v, n, sex, s); moves = n in ((4, 5, 6, 8) if kind == "hair" else (7, 8)); ways = [[0]] + ([[sin(k / 6 * 2 * pi) * 1.8 for k in range(6)]] if moves else []); a = [[layers(draw, sex, *HB, t, 1, s) for s in w] for w in ways for t in TURN]; under = any(q[1].any() for r in a for q in r); rows = [[q[0] for q in r] for r in a] + ([[q[1] for q in r] for r in a] if under else [])
    d = dict(image=save(f"{kind}-{n}-{sex}", rows), w=HB[0], h=HB[1], foot=[HB[2], HB[3] - 83], head=[HB[2], HB[3] - 83], faces=5, dense=2, anims=dict(rest=dict(row=0, frames=1, fps=1, loop=True), **({"sway": dict(row=5, frames=6, fps=10, loop=True)} if moves else {}))); d.update({"under": len(a)} if under else {}); return f"keeper/{kind}-{n}-{sex}", d
PK, PT = 3.3, 24; PV = (128, 128, 64, 128 + 61 * PK)
def portrait(kind, n, sex):
    b = BODY["m2" if sex == "m" else "f2"]; d = dict(w=128, h=128, foot=[64, 128], faces=1, dense=2, anims=dict(idle=dict(row=0, frames=1, fps=1, loop=True))); name = f"keeper-{kind}-{n}-{sex}" if n else f"keeper-head-{sex}"
    if kind == "head":
        rows = [[]]
        for m in range(4): v = View(*PV, PT, PK); head(v, b, 0); v.lines(3); face(v, b, 0, m); v.ix[122:][v.ix[122:] == 0] = 0; rows[0].append(v.ix)
        d["anims"]["idle"]["frames"] = 4; d["moods"] = dict(plain=0, glad=1, sad=2, cross=3)
    elif kind == "collar":
        v = View(*PV, PT, PK); outfit(v, b, Pose(0, 0, b), n); v.lines(3); skull = View(*PV, PT, PK); head(skull, b, 0); front = v.z > skull.z; over, under = v.ix.copy(), v.ix.copy(); over[~front] = 0; under[front] = 0; rows = [[over], [under]]; d["under"] = 1
    else: f = hair if kind == "hair" else beard; over, under = layers(lambda v, s: f(v, n, sex, s), sex, *PV, PT, PK, 0); rows = [[over]] + ([[under]] if under.any() else []); d.update({"under": 1} if under.any() else {})
    d["image"] = save("face-" + name[7:], rows); return "portrait/" + name, d
def job(a): return a[0](*a[1:])
if __name__ == "__main__":
    if len(sys.argv) > 1:                                                     # a quick look at everything: python3 stand_in.py look out.png
        cells = [figure(b, n, 0, 0, 0)[0] for b in BODY for n in range(1, 11)] + [figure("m2", n, t, 1, 0)[0] for n in (1, 2) for t in TURN]
        im = np.zeros((H * 7, W * 10), np.uint8); [im.__setitem__((slice(i // 10 * H, i // 10 * H + H), slice(i % 10 * W, i % 10 * W + W)), c) for i, c in enumerate(cells)]; bg = Image.new("RGBA", (W * 10, H * 7), (104, 130, 84, 255)); bg.alpha_composite(Image.fromarray(RGB[im], "RGBA")); bg.resize((bg.width * 2, bg.height * 2), 0).save(sys.argv[2]); sys.exit()
    from multiprocessing import Pool
    jobs = [(one, b, n) for b in BODY for n in range(1, 11)] + [(part, k, n, s) for k in ("hair", "beard") for n in range(1, 11) for s in "mf"] + [(portrait, "head", 0, s) for s in "mf"] + [(portrait, k, n, s) for k in ("hair", "beard", "collar") for n in range(1, 11) for s in "mf"]
    with Pool() as p: out = dict(p.map(job, jobs, 1))
    json.dump(out, open(os.path.join(ART, "keeper/stand-in.json"), "w"), separators=(",", ":")); print(len(out), "sheets,", sum(os.path.getsize(os.path.join(ART, "keeper", f)) for f in os.listdir(os.path.join(ART, "keeper"))) // 1024, "KB")
