// What you hear in a place: birds or crickets, the water, the wind on the hill, a fire.
export function makeAround(game) {
  let again = 0;
  /** How near the closest of something is: 1 beside it, 0 from `far` on. */
  const near = (l, far) => { const p = game.player; let d = far; for (const q of l) d = Math.min(d, Math.hypot(q.x - p.x, q.z - p.z)); return 1 - d / far; };
  function water() { const m = game.map, p = game.player, X = Math.floor(p.x), Z = Math.floor(p.z); let d = 9; for (let z = Math.max(0, Z - 8); z <= Math.min(m.h - 1, Z + 8); z++) for (let x = Math.max(0, X - 8); x <= Math.min(m.w - 1, X + 8); x++) if (m.legend[m.ground[z][x]] === "water") d = Math.min(d, Math.hypot(x + .5 - p.x, z + .5 - p.z)); return Math.max(0, 1 - d / 9); }
  function hear() { const m = game.map, fire = near([...(m.lamps ?? []).filter(l => l.flicker), ...m.props.filter(p => p.kind === "oven" || p.kind === "firepit" || p.kind === "stove")], 6), falls = near(m.props.filter(p => p.kind === "waterfall"), 14); game.audio.ambience?.(m.inside ? { hearth: Math.max(.25, fire) } : { [game.night ? "evening" : "day"]: 1, stream: Math.max(water() * .7, falls), wind: m.id === "dawdle" && game.player.z < 14 ? .6 : .2, hearth: fire * .8 }); }
  return { tick(dt) { if ((again -= dt) <= 0) { again = .4; hear(); } } };
}
