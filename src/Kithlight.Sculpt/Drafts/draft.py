"""python3 draft.py <folder of the pen's beasts> <out folder> 2 8 15: writes a first C# sculpt of a kith from our own concept sculpt (branch game, game/tools/beasts).
Proportions, groups and colours come over; joints, blends, faces, fur and paint are the sculptor's work. A draft is a start, never a finished kith."""
import sys, os, inspect, numpy as np
src, out, nos = sys.argv[1], sys.argv[2], [int(x) for x in sys.argv[3:]]; sys.path.insert(0, src); os.environ.setdefault('NUMBA_CACHE_DIR', '/tmp/numba')
import route2, look, pen
STUFF = [('Ember', 'ember flame fire lava hot'), ('Chitin', 'shell carapace case chitin wing'), ('Horn', 'horn claw beak bone hoof tusk tooth fang ivory antler quill spike'), ('Bark', 'bark wood branch twig bough trunk thorn beam'), ('Moss', 'moss'), ('Leaf', 'leaf fern frond grass reed lily'), ('Petal', 'petal blossom flower bloom rose poppy snowdrop'),
         ('Crystal', 'ice crystal rime frost glass pane gem'), ('Stone', 'stone rock slag slate granite'), ('Clay', 'pot clay soot plaster brick'), ('Metal', 'gold iron metal brass steel silver copper'), ('Cloth', 'cloth book page paper ribbon rope thatch'), ('Fungus', 'cap gill fungus spore stem'), ('Feather', 'feather down plume'), ('WetSkin', 'skin wet belly slug foot'), ('Scale', 'scale'), ('LongFur', 'mane ruff wool'), ('ShortFur', 'fur coat pelt hide')]
def stuff(n, glow):
    if glow: return 'Ember'
    for s, k in STUFF:
        if any(w in n.lower() for w in k.split()): return s
    return 'Skin'
rec = []; loft0, ball0, grid0 = pen.Body.loft, pen.Body.ball, pen.Body.grid; busy = []
def where():
    for f in inspect.stack()[2:]:
        if os.path.basename(f.filename) != 'pen.py' and not f.filename.endswith('draft.py'): return f'{os.path.basename(f.filename)}:{f.lineno} {f.function}'.replace('<lambda>', 'lambda')
def loft(s, spine, w, h=None, mat='x', n=26, m=24, sq=2., up=(0, 1, 0), arc=(0, 1), **k):
    if not busy: rec.append(dict(kind='loft', p=np.array(spine, float), w=np.atleast_1d(np.array(w, float)), h=None if h is None else np.atleast_1d(np.array(h, float)), mat=mat, sq=sq, up=tuple(np.array(up, float)), arc=(min(arc), max(arc)), tex=k.get('tex') is not None, group=k.get('group'), bias=k.get('bias', 0.), at=where(), part=len(s.parts)))
    busy.append(1)
    try: return loft0(s, spine, w, h, mat, n, m, sq, up, arc, **k)
    finally: busy.pop()
def ball(s, c, r, mat, **k):
    rec.append(dict(kind='ball', p=np.array([c], float), w=np.broadcast_to(np.array(r, float), 3).copy(), h=None, mat=mat, sq=2, up=(0, 1, 0), arc=(0, 1), tex=k.get('tex') is not None, group=k.get('group'), bias=k.get('bias', 0.), at=where(), part=len(s.parts))); busy.append(1)
    try: return ball0(s, c, r, mat, **k)
    finally: busy.pop()
def grid(s, P, mat, wrap=False, tex=None, group=None, bias=0.):
    if not busy: rec.append(dict(kind='net', p=np.array(P, float), w=np.zeros(1), h=None, mat=mat, sq=2, up=(0, 1, 0), arc=(0, 1), tex=tex is not None, group=group, bias=bias, at=where(), part=len(s.parts)))
    return grid0(s, P, mat, wrap, tex, group, bias)
pen.Body.loft, pen.Body.ball, pen.Body.grid = loft, ball, grid
def f(x):
    s = f'{x:.2f}'.rstrip('0').rstrip('.'); s = '0' if s in ('-0', '') else s; s = s.replace('0.', '.', 1) if s.startswith('0.') else s.replace('-0.', '-.', 1) if s.startswith('-0.') else s; return s + ('f' if '.' in s else '')
V = lambda p: f'V({f(p[0])}, {f(p[1])}, {f(p[2])})'; L = lambda a: '[' + ', '.join(f(x) for x in a) + ']'; hexa = lambda c: '0x%02X%02X%02X' % tuple(int(v) for v in c[:3])
ident = lambda m: (lambda c: c + '_' if c in 'char base case in out lock float int is as do if else for new null true false this fixed params ref string object event s p'.split() else c)(m.replace('-', '_').replace(' ', '_'))
NAMES = dict(enumerate('- Kilnit Kilnox Kilnarch Skatelet Skerray Thalassar Burrling Brackenbuck Thornwold Puffinch Squallard Cobblet Menhirn Rimekit Rimelynx Dimmoth Umbrimoth Glintlet Halorbit Bitterush Crageram Ashwyrm Auroreel Vesperine Puddlop Harbourne Cindrick Emberjack Statling Thunderquill Latchling Portcullin Gillcap Mirecap Musette Reverowl Snowpip Edelhare Orielight Tussle Haybellow Bathyscamp Peerling Parallizard Verdigrove Footnote Arachnotate Moonlumber Wellsprig Lilypaddle Hailfellow'.split()))
def same(a, b):
    """b is a seen in a mirror."""
    M = np.array([-1, 1, 1]); return a['kind'] == b['kind'] != 'net' and a['mat'] == b['mat'] and a['p'].shape == b['p'].shape and a['w'].shape == b['w'].shape and np.abs(a['p'] * M - b['p']).max() < .35 and np.abs(a['w'] - b['w']).max() < .2 and a['arc'] == (b['arc'] if a['arc'] == (0, 1) else (1 - b['arc'][1], 1 - b['arc'][0]))
def line(r, pair):
    c = ident(r['mat']); tail = (f'.Light({f(r["bias"])})' if abs(r['bias']) > .004 else '') + ('.Pair()' if pair else '')
    up = '' if np.allclose(r['up'], (0, 1, 0)) else f', up: {V(r["up"])}'; sq = '' if abs(r['sq'] - 2) < .05 else f', sq: {f(r["sq"])}'; h = 'null' if r['h'] is None else L(r['h']); note = ' // ' + r['at'] + (', painted there' if r['tex'] else '')
    if r['kind'] == 'ball': return f's.Ball({V(r["p"][0])}, {V(r["w"])}, {c}){tail};{note}'
    if r['kind'] == 'net':
        P = r['p']; a = P[np.linspace(0, P.shape[0] - 1, min(P.shape[0], 9)).round().astype(int)][:, np.linspace(0, P.shape[1] - 1, min(P.shape[1], 9)).round().astype(int)]; return f's.Net({a.shape[1]}, {L(a.ravel())}, {c}){tail};{note}'
    pts = '[' + ', '.join(V(p) for p in r['p']) + ']'
    if r['arc'] != (0, 1): return f's.Plate({pts}, {L(r["w"])}, {h}, {c}, {f(r["arc"][0])}, {f(r["arc"][1])}, {f(max(.5, r["w"].max() * .07))}{up}{sq}){tail};{note}'
    return f's.Loft({pts}, {L(r["w"])}, {h}, {c}{up}{sq}){tail};{note}'
if len(nos) > 1:
    import subprocess; [subprocess.run([sys.executable, __file__, src, out, str(n)]) for n in nos]; sys.exit()
for no in nos:
    if hasattr(route2, 'alone') and no in getattr(route2, 'FILE', {}): route2.alone(no)
    rec.clear(); b = look.make(no, 'idle', 0); cls = NAMES[no]; fit = []
    for r in rec:   # whatever was done to the finished body (grow, a turn of the whole) is done to the curves too
        v = b.v[r['part'] - 1][:, :3]; a = b.v[r['part'] - 1][:, 8:11]; fit.append((a, v))
    A = np.vstack([a for a, _ in fit]); B = np.vstack([v for _, v in fit]); X, *_ = np.linalg.lstsq(np.column_stack([A, np.ones(len(A))]), B, rcond=None); k = np.cbrt(abs(np.linalg.det(X[:3]))); err = np.abs(np.column_stack([A, np.ones(len(A))]) @ X - B).max()
    for r in rec: r['p'] = r['p'] @ X[:3] + X[3]; r['w'] = r['w'] * k; r['h'] = None if r['h'] is None else r['h'] * k
    used = []; [used.append(r['mat']) for r in rec if r['mat'] not in used]; o = ['using Kithlight.Core.Models; using static Kithlight.Sculpting.Sculpt;', 'namespace Kithlight.Sculpting;', '', f'public static class {cls}', '{', f'    // Drafted from our concept sculpt by Drafts/draft.py{"" if err < .6 else f" (places may be off by {err:.1f})"}. Units: 24 to a yalm of the concept.', f'    [Kith({no})] public static void Make(Sculpt s)', '    {']
    for m in used:
        q = pen.MATS[pen.NAMES[m]]; n = len(q.ramp); glow = bool(q.glow); c = q.ramp[max(1, round((n - 1) * (.78 if glow else .62)))]; d = q.ramp[max(1, round((n - 1) * .42))]; cn = ident(m)
        o.append(f'        var {cn} = new Coat(Stuff.{stuff(m, glow)}, {hexa(c)}{"" if glow else ", " + hexa(d)}, Gloss: {f(min(1, q.gloss))}{", Glow: .9f" if glow else ""}); // {" ".join(hexa(x)[2:] for x in q.ramp)}')
    o += ['', '        // Joints: see docs/SCULPT.md. Everything hangs on "root" until you say otherwise.', '']; done = set(); groups = []
    for i, r in enumerate(rec):
        g = r['group'] if isinstance(r['group'], str) else None
        if g not in groups and g: groups.append(g)
    def emit(g, name):
        o.append(f'        s.Use("{name}");')
        for i, r in enumerate(rec):
            if i in done or (r['group'] if isinstance(r['group'], str) else None) != g: continue
            done.add(i); pair = False
            if abs(r['p'][..., 0]).max() > .3:
                for j in range(i + 1, len(rec)):
                    if j not in done and (rec[j]['group'] == r['group'] or g is None or isinstance(rec[j]['group'], str)) and same(r, rec[j]): done.add(j); pair = True; r = r if r['p'][..., 0].mean() > 0 else rec[j]; break
            t = line(r, pair); o.append('        ' + (f's.Alone({t[:t.index(";")]});{t[t.index(";") + 1:]}' if g is None and r['kind'] != 'net' else t))
    for g in groups: emit(g, g.replace('"', ''))
    emit(None, 'rest'); o += ['    }', '}', '']; open(os.path.join(out, f'K{no:03}_{cls}.cs'), 'w').write('\n'.join(o)); print(no, cls, len(rec), 'shapes', f'off by {err:.2f}')
