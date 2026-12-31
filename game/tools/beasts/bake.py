"""python3 bake.py 4 7: draws whole sheets, portraits and icons into game/art and notes them in atlas.json. The rows are the engine's: five faces for each movement.
w, h and foot count the sheet's own pixels; "dense": 2 says two of them make one pixel of the world. Movements stand side by side (`col`) so that no side is over 4096.
python3 bake.py faces 4 7: only portraits and icons.   One process only; WORKERS=2 for two, ART=folder for another place (it needs an atlas.json), PLAIN=1 for no `col`."""
import os, sys, json, time, numpy as np; from pathlib import Path; from concurrent.futures import ProcessPoolExecutor; from pen import *; from look import make, SIZE, KITH
ART = Path(os.environ.get('ART') or Path(__file__).resolve().parents[2] / 'art'); DENSE = 2; SHINES = ('ember', 'wisp', 'spark', 'flame', 'storm-eye', 'rune', 'lamp', 'moonlight', 'fullmoon', 'bolt', 'windowlight')  # materials that keep their own light at night
#        name, frames, fps, loops, place when side by side (first row, first column)
MOVES = [('idle', 4, 4, True, 0, 0), ('walk', 6, 9, True, 0, 4), ('attack', 4, 10, False, 5, 0), ('hurt', 2, 7, False, 5, 4), ('faint', 4, 7, False, 5, 6), ('sleep', 2, 1.2, True, 0, 10)]
def posed(no, move, i, n):
    if KITH[no].get('own'): return make(no, move, i / n)
    b = make(no, move if move in ('idle', 'walk', 'attack') else 'still' if move != 'hurt' else 'stand', i / n); tall = {1: 9, 2: 14, 3: 23, 9: 34}.get(no, 15)
    for V in b.v:
        P, N = V[:, :3], V[:, 3:6]; ang, ax, off = 0, 0, np.zeros(3)
        if move == 'attack': off[2] = [-3, -4, 7, 3][i] * (1 + tall / 40); ang = [-.06, -.10, .10, .03][i]
        if move == 'hurt': off[2] = [-4, -2][i]; ang = [-.13, -.05][i]
        if move == 'faint': ang, ax = [.10, .24, .38, .44][i], 2; off[1] = -tall * [.10, .34, .54, .58][i]
        if move == 'sleep': off[1] = -(tall * .52) - i * .6
        c, s = np.cos(ang), np.sin(ang); R = np.array([[1, 0, 0], [0, c, s], [0, -s, c]]) if ax == 0 else np.array([[c, s, 0], [-s, c, 0], [0, 0, 1]]); P[:] = P @ R + off; N[:] = N @ R
        if move == 'faint': P[:, 1] += np.sin(ang) * tall * .12
        P[:, 1] = np.maximum(P[:, 1], 0)
    return b
def one(a): no, move, i, n, f = a; w, h, y = SIZE[no]; pad = 20; return draw(posed(no, move, i, n), YAW[f], w + pad * 2, h + pad * 2, (w // 2 + pad, y + pad), DENSE)
def few(S):
    """The same picture with a small table of colours; nothing is changed."""
    flat = S.copy(); flat[flat[..., 3] == 0] = 0; u, i = np.unique(flat.reshape(-1, 4), axis=0, return_inverse=True)
    if len(u) > 256: return Image.fromarray(flat)
    im = Image.fromarray(i.reshape(S.shape[:2]).astype(np.uint8)); im.putpalette(u[:, :3].astype(np.uint8).tobytes()); im.info['transparency'] = bytes(u[:, 3].astype(np.uint8)); assert np.array_equal(np.array(im.convert('RGBA')), flat); return im
def shining(S):
    """The exact colours in the picture that shine and that nothing dull has too."""
    hx = lambda c: '#%02x%02x%02x' % tuple(int(v) for v in c[:3]); here = {hx(c) for c in np.unique(S[S[..., 3] > 0].reshape(-1, 4), axis=0)}; tell = lambda want: {hx(c) for m in MATS if (m.name in SHINES) == want for c in m.ramp[1 if want else 0:]}; return sorted(here & (tell(True) - tell(False)))
def sheet(no, run):
    jobs = [(no, m[0], i, m[1], f) for m in MOVES for f in range(5) for i in range(m[1])]; pics = list(run(one, jobs)); w, h, y = SIZE[no]; cx, cy = (w // 2 + 20) * DENSE, (y + 20) * DENSE; ys, xs = np.where(np.any([p[..., 3] > 0 for p in pics], 0))
    for p, j in zip(pics, jobs): assert not (p[0, :, 3].any() or p[-1, :, 3].any() or p[:, 0, 3].any() or p[:, -1, 3].any()), f'{j} does not fit its frame'
    lo, hi = lambda v: int(v) // DENSE * DENSE, lambda v: -(-(int(v) + 1) // DENSE) * DENSE; l, r, top, low = lo(xs.min()), hi(xs.max()), lo(ys.min()), hi(ys.max()); W, H = r - l, low - top; side = os.environ.get('PLAIN') is None
    S = np.zeros((H * (10 if side else 30), W * (12 if side else 6), 4), np.uint8); spot = {m[0]: (m[4], m[5]) if side else (k * 5, 0) for k, m in enumerate(MOVES)}
    for (_, m, i, n, f), p in zip(jobs, pics): a, c = spot[m]; a += f; c += i; S[a*H:(a+1)*H, c*W:(c+1)*W] = p[top:low, l:r]
    assert max(S.shape) <= 4096, S.shape; few(S).save(ART / f'kith-{no:03}.png', optimize=True); print(f'  sheet {S.shape[1]}x{S.shape[0]}, {S.shape[0] * S.shape[1] * 4 / 1e6:.0f} MB on the graphics card')
    g = shining(S); return dict(image=f'art/kith-{no:03}.png', **(dict(glow=g) if g else {}), w=W, h=H, foot=[cx - l, cy - top], dense=DENSE, faces=5, anims={m[0]: {**dict(row=spot[m[0]][0], frames=m[1], fps=m[2], loop=m[3]), **(dict(col=spot[m[0]][1]) if spot[m[0]][1] else {})} for m in MOVES})
def faces(no, atlas):
    at, size, yaw = KITH[no]['face']
    for name, units in (('portrait', 64), ('icon', 24)):
        b = make(no, 'idle', 0); pad = 60; c = turn(np.array([at], float) * KITH[no].get('grow', 1), yaw)[0]; s = size
        if name == 'icon':  # all of it, as large as the square allows
            P = np.vstack([turn(v[:, :3], yaw) for v in b.v]); x, y = P[:, 0], P[:, 1] * UP - P[:, 2] * LEAN; s = (units - 1.6) / max(np.ptp(x), np.ptp(y)); cx, cy = (x.max() + x.min()) / 2 * s, (y.max() + y.min()) / 2 * s
        else: cx, cy = c[0] * s, (c[1] * UP - c[2] * LEAN) * s
        for v in b.v: v[:, :3] *= s
        im = draw(b, yaw, units + pad * 2, units + pad * 2, (units / 2 + pad - cx, units / 2 + pad + cy), DENSE); im = im[pad*DENSE:-pad*DENSE, pad*DENSE:-pad*DENSE]; f = f'{name}-kith-{no:03}.png'; few(im).save(ART / f, optimize=True)
        atlas[f'{name}/kith-{no}'] = dict(image='art/' + f, w=units * DENSE, h=units * DENSE, foot=[units, units * DENSE], dense=DENSE, faces=1, anims=dict(idle=dict(row=0, frames=1, fps=1, loop=True)))
def note(new):
    """Read again just before writing: others write here too."""
    f = ART / 'atlas.json'; atlas = json.loads(f.read_text()); atlas.update(new); f.write_text('{\n' + ',\n'.join(f' {json.dumps(k)}: {json.dumps(v, separators=(",", ":"))}' for k, v in atlas.items()) + '\n}\n')
if __name__ == '__main__':
    what = sys.argv[1:]; only = 'faces' in what; pool = ProcessPoolExecutor(int(os.environ['WORKERS'])) if 'WORKERS' in os.environ else None; run = pool.map if pool else map
    for no in [int(x) for x in what if x.isdigit()]:
        c = time.time(); new = {}
        if not only: e = new[f'kith/{no}'] = sheet(no, run); print(no, e['w'], e['h'], e['foot'])
        if 'face' in KITH[no]: faces(no, new)
        note(new); print(f'{no} {time.time() - c:.0f}s', flush=True)
