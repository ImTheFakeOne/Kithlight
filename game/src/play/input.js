// Keyboard, gamepad and touch, all turned into the same few words: up down left right ok back menu run fast map team bag.
// tick() is called once every fixed step, so a quick press between two steps is never lost.
const KEYS = { KeyW: "up", ArrowUp: "up", KeyS: "down", ArrowDown: "down", KeyA: "left", ArrowLeft: "left", KeyD: "right", ArrowRight: "right", KeyE: "ok", Space: "ok", Enter: "ok", NumpadEnter: "ok", Escape: "back", Backspace: "back", KeyX: "back", Tab: "menu", ShiftLeft: "run", ShiftRight: "run", KeyF: "fast", KeyQ: "prev", KeyR: "next", PageUp: "prev", PageDown: "next", KeyM: "map", KeyT: "team", KeyI: "bag" };
const PAD = { 0: "ok", 1: "back", 2: "run", 3: "team", 4: "prev", 5: "next", 6: "fast", 7: "run", 8: "map", 9: "menu", 12: "up", 13: "down", 14: "left", 15: "right" };
export class Input {
  constructor() { this.keys = new Map(); this.downs = []; this.fresh = new Set(); this.held = new Map(); this.x = this.z = 0; this.push = 1; this.dt = 1 / 60; this.taps = []; this.tapsNew = []; this.points = []; this.pads = new Set(); this.touch = { on: false, stick: null, holds: new Map() }; this.device = "keys"; this.hover = null; this.any = null; this.typed = null; this.wantStick = 0; }
  // --- what the game asks ---
  pressed(...names) { return names.some(n => this.fresh.has(n)); }
  holding(n) { return this.held.has(n); }
  /** Forget what was pressed in this step, once something has used it. */
  /** Hands everything of this step to the interface. */
  feed(ui) { ui.device?.(this.device); for (const p of this.points) ui.point(p.kind, p.x, p.y, p.dy ?? 0); this.points = []; for (const n of ["up", "down", "left", "right", "prev", "next"]) if (this.repeat(n)) ui.press(n); for (const n of ["ok", "back"]) if (this.fresh.has(n)) ui.press(n); if (this.fresh.has("menu")) ui.press("back"); if (this.holding("fast") && this.repeat("fast")) ui.press("ok"); this.eat(); }
  eat() { this.fresh.clear(); this.taps = []; }
  /** A press, and again and again while it's held. For moving through lists. */
  repeat(n) { if (this.fresh.has(n)) return true; const t = this.held.get(n); return t !== undefined && t > .36 && Math.floor((t - .36) / .085) !== Math.floor((t - .36 - this.dt) / .085); }
  // --- once a step ---
  tick(dt) {
    this.dt = dt; this.fresh = new Set(this.downs); this.downs = []; this.taps = this.tapsNew; this.tapsNew = []; this.readPad();
    const on = new Set(this.keys.values()); for (const n of this.pads) on.add(n); for (const n of this.touch.holds.values()) on.add(n);
    if (this.points.length > 60) this.points = []; for (const n of on) this.held.set(n, (this.held.get(n) ?? -dt) + dt); for (const n of [...this.held.keys()]) if (!on.has(n)) this.held.delete(n);
    let x = (on.has("right") ? 1 : 0) - (on.has("left") ? 1 : 0), z = (on.has("down") ? 1 : 0) - (on.has("up") ? 1 : 0); const s = this.touch.stick, a = this.axes;
    this.push = 1; if (s) { x = z = 0; if (Math.hypot(s.dx, s.dy) > 6) { x = s.dx; z = s.dy; this.push = Math.hypot(x, z) > 30 ? 2 : 1; } } else if (a) { x = a[0]; z = a[1]; } const l = Math.hypot(x, z); this.x = l > .01 ? x / l : 0; this.z = l > .01 ? z / l : 0;
  }
  down(n) { this.downs.push(n); this.any?.(); }
  readPad() {
    const pads = globalThis.navigator?.getGamepads?.() ?? []; this.axes = null; const now = new Set();
    for (const p of pads) { if (!p?.connected) continue; p.buttons.forEach((b, i) => { if (b.pressed && PAD[i]) now.add(PAD[i]); }); const [x, y] = p.axes; if (Math.hypot(x, y) > .35) { this.axes = [x, y]; if (Math.abs(x) > .6) now.add(x > 0 ? "right" : "left"); if (Math.abs(y) > .6) now.add(y > 0 ? "down" : "up"); } }
    for (const n of now) if (!this.pads.has(n)) { this.fresh.add(n); this.any?.(); this.device = "pad"; } this.pads = now;
  }
  release() { this.keys.clear(); this.pads.clear(); this.touch.holds.clear(); this.touch.stick = null; }
  // --- a real page ---
  /** toSmall turns a place in the window into small-picture pixels. buttons() gives the touch buttons, {name,x,y,r}. */
  listen(win, canvas, toSmall, buttons = () => []) {
    win.addEventListener("keydown", e => { if (e.ctrlKey || e.metaKey || e.altKey) return; if (this.typed) { this.typed(e); return; } const n = KEYS[e.code]; if (!n) return; e.preventDefault(); this.device = "keys"; if (!e.repeat) { this.keys.set(e.code, n); this.down(n); } });
    win.addEventListener("keyup", e => this.keys.delete(e.code)); win.addEventListener("blur", () => this.release());
    const at = e => { const [x, y] = toSmall(e.clientX, e.clientY); return { x, y }; }, point = (kind, p, dy) => { this.points.push({ kind, ...p, dy }); if (this.points.length > 60) this.points.shift(); };
    canvas.addEventListener("wheel", e => { e.preventDefault(); point("wheel", at(e), e.deltaY); }, { passive: false }); canvas.addEventListener("pointerleave", e => point("leave", at(e)));
    canvas.addEventListener("pointerdown", e => {
      e.preventDefault(); this.any?.(); const p = at(e), t = e.pointerType === "touch" || e.pointerType === "pen"; try { canvas.setPointerCapture(e.pointerId); } catch { /* gone already */ }
      if (!t) { if (e.button === 2) { this.down("back"); return; } this.device = "mouse"; this.tapsNew.push(p); point("down", p); return; }
      this.device = "touch"; this.touch.on = true; const b = buttons().find(b => Math.hypot(b.x - p.x, b.y - p.y) < b.r + 8); if (b) { this.touch.holds.set(e.pointerId, b.name); this.down(b.name); return; }
      if (this.wantStick && p.x < this.wantStick) this.touch.stick = { id: e.pointerId, x: p.x, y: p.y, dx: 0, dy: 0 }; else { this.tapsNew.push(p); point("down", p); }
    });
    canvas.addEventListener("pointermove", e => { const p = at(e), s = this.touch.stick; point("move", p); if (s && s.id === e.pointerId) { s.dx = p.x - s.x; s.dy = p.y - s.y; } else if (e.pointerType === "mouse") { this.device = "mouse"; this.hover = { ...p, fresh: true }; } });
    const up = e => { point("up", at(e)); this.touch.holds.delete(e.pointerId); if (this.touch.stick?.id === e.pointerId) this.touch.stick = null; }; canvas.addEventListener("pointerup", up); canvas.addEventListener("pointercancel", up); canvas.addEventListener("contextmenu", e => e.preventDefault());
  }
}
/** The word for a button, as the player sees it. */
export function nameOf(input, n) { const k = { ok: "E", back: "Esc", menu: "Tab", run: "Shift", fast: "F", map: "M", team: "T", bag: "I", prev: "Q", next: "R", up: "W", left: "A", down: "S", right: "D" }, p = { prev: "LB", next: "RB", ok: "A", back: "B", menu: "Start", run: "X", fast: "LT", map: "Back", team: "Y" }; return input.device === "pad" ? p[n] : input.device === "touch" ? (n === "ok" ? "A" : n === "back" || n === "menu" ? "B" : undefined) : k[n]; }
