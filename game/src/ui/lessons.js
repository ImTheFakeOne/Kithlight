// Learning by doing: one short hint the first time something matters, and never again once it has been done. A lesson that is over is a flag in the save, "learnt:<id>".
//   ui.teach(game, dt)   once a frame while walking. It only looks: at the player, what's in front of them, the team, thickets and open pages.
const near = (g, r) => { const p = g.player; let best = null, bd = r; for (const t of g.map.thickets ?? []) for (const [x, z] of t.cells) { const d = Math.hypot(x + .5 - p.x, z + .5 - p.z); if (d < bd) { bd = d; best = { x: x + .5, z: z + .5 }; } } return best; };
const spot = (g, q, up = .8) => { const e = g.engine, o = e.project(q.x, e.heightAt(q.x, q.z) + up, q.z); return { x: Math.round(o.x), y: Math.round(o.y) }; }, open = (g, page) => !!g.pages?.has?.(page), tired = g => g.save.team.some(k => k.hp <= 0);
export const LESSONS = [
  { id: 'walk', when: (g, m) => m.free > .8, done: (g, m) => m.walked > 2.5, text: 'Walk with {up}{left}{down}{right}.', touch: 'Put your left thumb down, and push the way you want to go.' },
  { id: 'talk', when: g => !!g.facing?.a, done: g => open(g, 'talk'), text: 'Press {ok} to talk.', touch: 'Tap the big button to talk.' },
  { id: 'run', when: (g, m) => m.walked > 26 && m.moving, done: g => g.player.anim === 'run', text: 'In a hurry? Hold {run} to run.', touch: 'In a hurry? Push further to run.' },
  { id: 'thicket', when: g => g.save.team.length > 0 && !!near(g, 4.5), at: g => { const t = near(g, 7); return t && spot(g, t); }, done: g => !!g.wild?.thicketAt?.(g.player.x, g.player.z), text: 'Somebody lives in there. Step in, and see who.' },
  { id: 'satchel', when: g => g.save.team.length > 0, done: g => open(g, 'menu'), text: 'Everything you carry is in your satchel. {menu} opens it.', touch: 'Everything you carry is in your satchel, up in the corner.' },
  { id: 'tired', when: g => tired(g), done: g => !tired(g), text: 'Somebody is worn out. A fire, a bed or a starbell puts them right.' },
];
const wordsOf = (ui, l) => ui.kit.kind === 'touch' && l.touch || l.text;
export function createTeacher(ui) {
  const m = { walked: 0, free: 0, moving: false, rest: 0, x: null, z: null }, shown = {}; let now = null;
  return (g, dt) => {
    const p = g.player; if (!p || g.battle) { if (now) { ui.unhint(now.id); now = null; } return; } const free = !g.busy && !g.pages?.size, step = m.x === null ? 0 : Math.hypot(p.x - m.x, p.z - m.z); m.x = p.x; m.z = p.z; m.moving = step > 0; if (step < 1.5) m.walked += step; m.free = free ? m.free + dt : 0; m.rest -= dt;
    // Done already, with or without a hint. Nobody can have learnt about worn-out kith before there is one.
    for (const l of LESSONS) if (!g.has('learnt:' + l.id) && l.done(g, m) && (l.id !== 'tired' || now === l)) { g.set('learnt:' + l.id); if (now === l) { ui.unhint(l.id); now = null; m.rest = 5; } }
    if (now) { const l = now; if (!free) return; if (ui.hinting !== l.id) { now = null; m.rest = 20; if ((shown[l.id] = (shown[l.id] ?? 0) + 1) > 1) g.set('learnt:' + l.id); return; } if (l.at) { const q = l.at(g); if (q) ui.hint(l.id, wordsOf(ui, l), q); else { ui.unhint(l.id); now = null; m.rest = 3; } } return; }
    if (!free || m.rest > 0) return; const l = LESSONS.find(l => !g.has('learnt:' + l.id) && l.when(g, m)); if (l) { now = l; ui.hint(l.id, wordsOf(ui, l), l.at?.(g) ?? null); }
  };
}
