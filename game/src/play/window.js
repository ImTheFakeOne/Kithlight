// Windows without any drawing: what is in them, what is chosen, and how buttons, mouse and touch move through them. The pictures are in src/ui, by `view`.
export class Window {
  constructor(game, o) { this.game = game; this.items = []; this.index = 0; this.cols = 1; this.top = 0; this.age = 0; this.hits = []; this.asking = null; this.why = ""; Object.assign(this, o); }
  close() { const l = this.game.windows, i = l.indexOf(this); if (i >= 0) l.splice(i, 1); this.closed = true; }
  get item() { return this.items[this.index]; }
  /** Waits for a choice: { key, item, index }, or null for back. o.back false: there is no way back. o.keys: other buttons that end it. o.side(way): left and right, in a list of one column. o.on(index): when the mark moves. o.no(item): why it can't be chosen, or "". */
  *pick(o = {}) { this.asking = o; this.answer = undefined; if (this.items[this.index] === undefined) this.index = 0; o.on?.(this.index); yield () => this.answer !== undefined; const a = this.answer; this.asking = null; return a; }
  end(a) { this.answer = a; this.game.input.eat(); }
  choose(i) { const it = this.items[i], o = this.asking; if (it === undefined || it?.off || o.no?.(it, i)) { this.game.audio.play("Deny"); this.why = o.no?.(it, i) || it?.why || ""; return; } this.game.audio.play("Click"); this.end({ key: "ok", item: it, index: i }); }
  move(d) {
    const n = this.items.length, was = this.index, c = this.cols; if (!n) return; let i = was;
    if (d === "up" || d === "down") { const s = (d === "up" ? -1 : 1) * c; i += s; if (c === 1) i = (i + n) % n; else if (i < 0 || i >= n) i = was; } else if (c > 1) { const to = was + (d === "left" ? -1 : 1); if (to >= 0 && to < n && Math.floor(to / c) === Math.floor(was / c)) i = to; }
    if (i !== was) { this.index = i; this.why = ""; this.game.audio.play("Move"); this.asking.on?.(i); }
  }
  update(dt) {
    this.age += dt; const g = this.game.input, o = this.asking; if (!o || this.answer !== undefined) return; const under = p => this.hits.findLast(h => p.x >= h.x && p.y >= h.y && p.x < h.x + h.w && p.y < h.y + h.h);
    if (g.hover?.fresh) { g.hover.fresh = false; const h = under(g.hover); if (h && typeof h.i === "number" && h.i !== this.index && this.items[h.i] !== undefined) { this.index = h.i; this.why = ""; o.on?.(h.i); } }
    for (const t of g.taps) { const h = under(t); if (!h) continue; const i = h.i; if (typeof i === "function") i(); else if (typeof i === "number") { if (this.items[i] === undefined) return; this.index = i; o.on?.(i); this.choose(i); } else if (i === "back") { if (o.back !== false) { this.game.audio.play("Soft"); this.end(null); } } else if (i === "left" || i === "right") { o.side?.(i === "left" ? -1 : 1); this.game.audio.play("Move"); } else this.end({ key: i, item: this.item, index: this.index }); return; }
    for (const d of ["up", "down", "left", "right"]) if (g.repeat(d)) { if ((d === "left" || d === "right") && o.side && this.cols === 1) { o.side(d === "left" ? -1 : 1); this.game.audio.play("Move"); } else this.move(d); return; }
    for (const k of o.keys ?? []) if (g.pressed(k)) return this.end({ key: k, item: this.item, index: this.index });
    if (g.pressed("ok")) { if (this.items.length) this.choose(this.index); else this.end({ key: "ok", index: -1 }); } else if (g.pressed("back", "menu") && o.back !== false) { this.game.audio.play("Soft"); this.end(null); }
  }
}
