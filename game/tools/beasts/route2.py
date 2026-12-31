"""The smaller kith of the first roads. python3 route2.py look out.png 4 14 40,76 [idle:0,walk:.5]   |   sheet 14 16   |   face 14 16   |   compare out.png 14 16 ...
A creature's file gives one function (pose, t): it draws every movement itself (idle walk attack hurt faint sleep), with its feet on y = 0."""
import sys, time, json, importlib, numpy as np
from PIL import Image
from pen import *
import look, bake
#          file, size of the board (w, h, foot from the top) in units, grow, the portrait: (yaw, scale, x and y of its middle)
WHO = {14: ('rimekit', (84, 62, 44), 1.0, (32, 2.5, 5, 18.5)), 16: ('dimmoth', (92, 74, 56), .84, (30, 2.5, .5, 17.5)), 18: ('glintlet', (84, 70, 52), 1.0, (32, 2.35, 0, 14.6)),
       15: ('rimelynx', (120, 92, 66), .92, (30, 2.05, 10.5, 20.5)), 17: ('umbrimoth', (124, 104, 82), .84, (28, 1.75, .5, 25)), 19: ('halorbit', (112, 104, 80), .88, (32, 1.75, 0, 22.5)),
       32: ('portcullin', (124, 92, 64), 1.0, (34, 1.7, 9.5, 15)), 34: ('mirecap', (112, 92, 68), .92, (32, 1.8, 3, 17.5)), 36: ('reverowl', (124, 112, 84), .88, (32, 2.15, .5, 27)),
       31: ('latchling', (100, 72, 50), 1.16, (34, 2.33, 7.5, 11)), 33: ('gillcap', (76, 60, 44), 1.0, (32, 2.45, 1, 11.8)), 35: ('musette', (84, 72, 54), .92, (32, 2.75, .5, 18))}
GROUND = (122, 150, 90, 255)
def make(no, pose='idle', t=0.):
    f, _, g, _ = WHO[no]; b = getattr(importlib.import_module(f), f)(pose, t)
    for v in b.v: v[:, :3] *= g; v[:, 1] = np.maximum(v[:, 1], 0)
    return b
look.make = bake.make = make; look.SIZE.update({n: w[1] for n, w in WHO.items()}); bake.posed = lambda no, move, i, n: make(no, move, i / n)
class Alone:                                               # one process: the machine is short
    def map(s, f, jobs, chunksize=1): return map(f, jobs)
def note(new):
    p = bake.ART / 'atlas.json'; a = json.loads(p.read_text()); a.update(new); p.write_text('{\n' + ',\n'.join(f' {json.dumps(k)}: {json.dumps(v, separators=(",", ":"))}' for k, v in a.items()) + '\n}\n')
def fold(no, e):
    """A sheet higher than 4096 is put in two halves side by side; the movements of the second begin at column 6."""
    if e['h'] * 30 <= 4096: return e
    f = bake.ART / f'kith-{no:03}.png'; S = np.array(Image.open(f).convert('RGBA')); w, h = e['w'], e['h']; O = np.zeros((h * 15, w * 10, 4), np.uint8); O[:, :w * 6] = S[:h * 15]; O[:, w * 6:] = S[h * 15:, :w * 4]; bake.few(O).save(f, optimize=True)
    for m in ('hurt', 'faint', 'sleep'): e['anims'][m] = dict(row=e['anims'][m]['row'] - 15, col=6, **{k: v for k, v in e['anims'][m].items() if k != 'row'})
    return e
def bust(no, px, zoom=None):
    """The portrait, and with a zoom of its own the little icon: the same creature in the same light, nearer."""
    yaw, z, x, y = WHO[no][3]; z = z if zoom is None else zoom; b = make(no); u = px // 2
    for v in b.v: v[:, :3] *= z
    return draw(b, yaw, u, u, (int(u / 2 - x * z), int(u / 2 + y * z)), 2)
def icon(no):
    """The whole creature in 48x48."""
    b = make(no); a = draw(b, 40, 160, 120, (80, 90), 2); ys, xs = np.where(a[..., 3] > 0); s = 45 / max(np.ptp(ys) + 1, np.ptp(xs) + 1); b = make(no)
    for v in b.v: v[:, :3] *= s
    a = draw(b, 40, 60, 60, (30, 45), 2); ys, xs = np.where(a[..., 3] > 0); a = a[ys.min():ys.max() + 1, xs.min():xs.max() + 1][:48, :48]; o = np.zeros((48, 48, 4), np.uint8); y, x = 48 - a.shape[0] - (48 - a.shape[0]) // 3, (48 - a.shape[1]) // 2; o[y:y + a.shape[0], x:x + a.shape[1]] = a; return o
one = lambda f, w, h, foot: dict(image=f, w=w, h=h, foot=foot, dense=2, faces=1, anims=dict(idle=dict(row=0, frames=1, fps=1, loop=True)))
if __name__ == '__main__':
    what, a, c = sys.argv[1], sys.argv[2:], time.time()
    if what == 'look':
        poses = [(p.split(':')[0], float(p.split(':')[1])) for p in (a[4] if len(a) > 4 else 'idle:0').split(',')]; rows = []
        for n in map(int, a[2].split(',')):
            w, h, f = WHO[n][1]
            for p, t in poses: rows.append([frame(make(n, p, t), float(y), w, h, (w // 2, f)) for y in a[3].split(',')])
        if len(poses) > 1 and len(rows[0]) == 1: rows = [sum(rows[i:i + 5], []) for i in range(0, len(rows), 5)]
        for r in rows:                                     # only what is drawn, with a little room
            bx = [i.getbbox() for i in r]; y0, y1 = min(q[1] for q in bx) - 3, max(q[3] for q in bx) + 3; r[:] = [i.crop((q[0] - 4, y0, q[2] + 4, y1)) for i, q in zip(r, bx)]
        S = Image.new('RGBA', (max(sum(i.width for i in r) for r in rows), sum(r[0].height for r in rows)), GROUND); y = 0
        for r in rows:
            x = 0
            for i in r: S.alpha_composite(i, (x, y)); x += i.width
            y += r[0].height
        z = int(a[1]); S.resize((S.width * z, S.height * z), 0).convert('RGB').save(a[0])
    if what == 'sheet':
        for n in map(int, a): e = fold(n, bake.sheet(n, Alone())); note({f'kith/{n}': e}); print(n, e['w'], e['h'], e['foot'], f'{time.time() - c:.0f}s', flush=True)
    if what == 'face':
        for n in map(int, a):
            bake.few(bust(n, 128)).save(bake.ART / f'portrait-kith-{n:03}.png', optimize=True); bake.few(icon(n)).save(bake.ART / f'icon-kith-{n:03}.png', optimize=True); note({f'portrait/kith-{n}': one(f'art/portrait-kith-{n:03}.png', 128, 128, [64, 128]), f'icon/kith-{n}': one(f'art/icon-kith-{n:03}.png', 48, 48, [24, 48])})
    print(f'{time.time() - c:.1f}s')
