// Small things that make a place: what you hear nearby, and a word of help the first time something matters.
export function makeAround(game) {
  let again = 0;
  /** How near the closest of something is: 1 beside it, 0 from `far` on. */
  const near = (l, far) => { const p = game.player; let d = far; for (const q of l) d = Math.min(d, Math.hypot(q.x - p.x, q.z - p.z)); return 1 - d / far; };
  function water() { const m = game.map, p = game.player, X = Math.floor(p.x), Z = Math.floor(p.z); let d = 9; for (let z = Math.max(0, Z - 8); z <= Math.min(m.h - 1, Z + 8); z++) for (let x = Math.max(0, X - 8); x <= Math.min(m.w - 1, X + 8); x++) if (m.legend[m.ground[z][x]] === "water") d = Math.min(d, Math.hypot(x + .5 - p.x, z + .5 - p.z)); return Math.max(0, 1 - d / 9); }
  function hear() { const m = game.map, fire = near([...(m.lamps ?? []).filter(l => l.flicker), ...m.props.filter(p => p.kind === "oven" || p.kind === "firepit" || p.kind === "stove")], 6), falls = near(m.props.filter(p => p.kind === "waterfall"), 14); game.audio.ambience?.(m.inside ? { hearth: Math.max(.25, fire) } : { [game.night ? "evening" : "day"]: 1, stream: Math.max(water() * .7, falls), wind: m.id === "dawdle" && game.player.z < 14 ? .6 : .2, hearth: fire * .8 }); }
  // --- hints: once each, and only when nothing else is going on ---
  const HINTS = [
    ["walk", g => g.input.device === "touch" ? "Slide your thumb on the left to walk, and further to run." : g.input.device === "pad" ? "Walk with the stick, and hold {run} to run." : "Walk with {up}{left}{down}{right}, and hold {run} to run.", g => g.has("on:one-night"), g => (g.walkedFar ?? 0) > 6],
    ["talk", "Somebody to talk to. Press {ok}.", g => g.has("hint:walk") && !!g.facing?.a && !g.facing.a.stand, g => !g.facing?.a],
    ["team", "Your satchel holds everybody. Press {menu}.", g => g.has("stowaways.choose") && !!g.follower, g => g.has("used:menu")],
    ["thicket", "Somebody lives in there. Step inside and see who.", g => g.has("on:first-light") && !g.has("met:thicket") && !g.wild.thicketAt(g.player.x, g.player.z), g => !!g.wild.thicketAt(g.player.x, g.player.z), g => { const c = g.map.thickets?.find(t => t.id === "first")?.cells[2]; return c ? g.spot({ x: c[0] + .5, z: c[1] + .5, stand: true }) : null; }],
    ["tired", "Somebody is worn out. A fire, a bed or a starbell puts them right.", g => g.save.team.length > 1 && g.save.team.some(k => k.hp <= 0), g => g.save.team.every(k => k.hp > 0)],
  ];
  let on = null, since = 0;
  function help(dt) { const g = game, ui = g.ui; if (!ui.hint) return; if (on) { since += dt; const [id, text, , over, at] = on; if (since > 1.2 && over(g) || since > 14) { ui.unhint(id); on = null; } else if (at) ui.hint(id, text, at(g)); return; } for (const h of HINTS) if (!g.has(`hint:${h[0]}`) && h[2](g)) { on = h; since = 0; g.set(`hint:${h[0]}`); ui.hint(h[0], typeof h[1] === "function" ? h[1](g) : h[1], h[4]?.(g) ?? null); return; } }
  return { tick(dt, free) { if ((again -= dt) <= 0) { again = .4; hear(); } if (free) help(dt); }, stop() { if (on) game.ui.unhint?.(on[0]); on = null; } };
}
