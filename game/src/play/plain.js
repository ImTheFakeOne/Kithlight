// A plain interface, enough to play and to test with: the game's own font, one kind of window. The finished one is in src/ui.
import { put } from "../ui/fine.js";
const INK = "#fff7d6", DIM = "#b9b09f", BACK = "#2e2238", EDGE = "#dda277", MARK = "#ffbd4a";
export async function loadFont(base = "") { const get = async n => { const f = await (await fetch(`${base}art/${n}.json`)).json(), im = new Image(); im.src = `${base}art/${n}.png`; await im.decode(); return { ...f, im, tints: new Map() }; }; const [big, small] = await Promise.all([get("font"), get("font-small")]); return { big, small }; }
export function plainUi(engine, font, atlas = {}, base = "") {
  const c = engine.overlay, g = c.getContext("2d"), pics = new Map(), q = {};
  const tinted = (f, col) => { let t = f.tints.get(col); if (!t) { t = document.createElement("canvas"); t.width = f.im.width; t.height = f.im.height; const k = t.getContext("2d"); k.drawImage(f.im, 0, 0); k.globalCompositeOperation = "source-in"; k.fillStyle = col; k.fillRect(0, 0, t.width, t.height); f.tints.set(col, t); } return t; };
  const wide = (s, f = font.big) => { let w = 0; for (const ch of s) w += (ch === " " ? f.space : f.glyphs[ch]?.[2] ?? f.space) + (f.gap ?? 1); return w; };
  const text = (s, x, y, col = INK, f = font.big) => { const t = tinted(f, col); x = Math.round(x); y = Math.round(y); for (const ch of String(s)) { const a = f.glyphs[ch]; if (a && ch !== " ") g.drawImage(t, a[0], a[1], a[2], f.height, x, y, a[2], f.height); x += (ch === " " ? f.space : a?.[2] ?? f.space) + (f.gap ?? 1); } return x; };
  const wrap = (s, w, f = font.big) => { const l = []; let line = ""; for (const word of String(s).split(" ")) { const t = line ? line + " " + word : word; if (wide(t, f) > w && line) { l.push(line); line = word; } else line = t; } l.push(line); return l; };
  const panel = (x, y, w, h) => { x = Math.round(x); y = Math.round(y); g.fillStyle = BACK; g.fillRect(x + 1, y, w - 2, h); g.fillRect(x, y + 1, w, h - 2); g.fillStyle = EDGE; g.fillRect(x + 2, y + 1, w - 4, 1); g.fillRect(x + 2, y + h - 2, w - 4, 1); g.fillRect(x + 1, y + 2, 1, h - 4); g.fillRect(x + w - 2, y + 2, 1, h - 4); };
  const pic = (key, x, y, frame = 0) => { const a = atlas[key]; if (!a) return false; let im = pics.get(a.image); if (!im) { im = new Image(); im.src = base + a.image; pics.set(a.image, im); } if (im.complete && im.naturalWidth) put(g, im, a, ((a.anims.idle.col ?? 0) + frame) * a.w, a.anims.idle.row * a.h, Math.round(x), Math.round(y), engine.size.ink); return true; };
  // One list for every page: what can be chosen, and what is done then.
  const open = new Map(); let hud = {}, notes = []; const top = () => [...open.values()].at(-1);
  function rows(page, d) {
    const x = d.saves ?? [], s = d.save; switch (page) {
      case "talk": return (d.choices ?? []).map((c, index) => [c.text, { do: "choice", index }]); case "card": return [];
      case "title": return [...(d.last >= 0 ? [["Go on: " + x[d.last].keeper, { do: "load", slot: d.last }]] : []), ["A new journey", { do: "new" }], ...x.flatMap((q, i) => q && i !== d.last ? [["Go on: " + q.keeper, { do: "load", slot: i }]] : [])];
      case "maker": return [["Set off", { do: "done", name: "Keeper" }], ...["body", "hair", "hue", "skin", "coat"].map(k => [`${k}: ${d.look[k]}`, { do: "look" }]), ["Back", { do: "back" }]];
      case "menu": return [...s.team.map((k, i) => [`${k.nickname || "Kith " + k.species}  level ${k.level}  ${k.hp}`, { do: "use", item: "salve", team: i }]), ["Save", { do: "save" }], ["To the title", { do: "title" }], ["Close", { do: "close" }]];
      case "shop": return [...d.stock.map(i => [`${i.name}  ${i.price}`, { do: "buy", key: i.key, n: 1 }]), ["Leave", { do: "close" }]]; case "learn": return [...d.kith.moves.map((m, index) => ["Forget " + m, { do: "forget", index }]), ["Keep them", { do: "keep" }]]; default: return [["Close", { do: "close" }]];
    }
  }
  const buttons = () => { const { w, h } = engine.size; return [{ name: "ok", label: "A", x: w - 34, y: h - 62, r: 20 }, { name: "back", label: "B", x: w - 78, y: h - 32, r: 16 }]; };
  const act = w => { if (w.page === "talk" && w.shown < w.data.text.length) { w.shown = 1e9; return; } const r = w.rows[w.i]; w.act(r ? r[1] : { do: "next" }); };
  return {
    ready: Promise.resolve(), buttons, text, wide, panel, pic, font, device() {}, note(n) { notes.push({ ...n, age: 0 }); }, hint() {}, unhint() {},
    show(page, data, f) { const was = open.get(page), w = { page, data, act: f, rows: rows(page, data), i: 0, shown: 0, age: 0, hits: [] }; if (was && page !== "talk") w.i = Math.min(was.i, Math.max(0, w.rows.length - 1)); open.delete(page); open.set(page, w); }, hide(page) { open.delete(page); },
    press(n) { const w = top(); if (!w) return; const l = w.rows.length; if (n === "up" && l) w.i = (w.i + l - 1) % l; else if (n === "down" && l) w.i = (w.i + 1) % l; else if (n === "ok") act(w); else if (n === "back") { if (w.page === "talk") { if (!l || w.shown < w.data.text.length) act(w); } else if (w.page === "card") act(w); else if (w.page !== "title") w.act({ do: "close" }); } },
    point(kind, x, y) { const w = top(); if (!w) return; const h = w.hits.find(h => x >= h.x && x < h.x + h.w && y >= h.y && y < h.y + h.h); if (h) w.i = h.i; if (kind === "down" && (h || !w.rows.length || w.page === "talk" && w.shown < w.data.text.length)) act(w); }, hud(h) { hud = h ?? {}; },
    draw(dt) {
      const W = engine.size.w, H = engine.size.h; g.clearRect(0, 0, W, H); g.imageSmoothingEnabled = false; const h = hud;
      if (!hud.dark && !hud.tracker && !hud.area) { /* the title */ } if (h.watch) { g.fillStyle = BACK; g.fillRect(h.watch.x - 12, h.watch.y, 24, 4); g.fillStyle = MARK; g.fillRect(h.watch.x - 11, h.watch.y + 1, 22 * h.watch.part, 2); } if (h.prompt) { const s = h.prompt.key; panel(h.prompt.x - wide(s) / 2 - 5, h.prompt.y - 14, wide(s) + 10, 16); text(s, h.prompt.x - wide(s) / 2, h.prompt.y - 12, MARK); }
      if (h.tracker) { text(h.tracker.quest, 9, 7, MARK, font.small); text(h.tracker.text, 9, 17, INK, font.small); h.tracker.hints?.forEach((l, i) => text("- " + l, 9, 29 + i * 11, DIM, font.small)); } if (h.glimmer !== undefined) { const s = `${Math.floor(h.hour)}:00   ${h.glimmer}`; text(s, W - wide(s, font.small) - 9, 7, INK, font.small); }
      if (h.touch) { for (const b of buttons()) { g.globalAlpha = .7; g.fillStyle = BACK; g.beginPath(); g.arc(b.x, b.y, b.r, 0, 7); g.fill(); g.globalAlpha = 1; text(b.label, b.x - 3, b.y - 6); } if (h.stick) { g.globalAlpha = .5; g.fillStyle = INK; g.beginPath(); g.arc(h.stick.x + h.stick.dx / 2, h.stick.y + h.stick.dy / 2, 14, 0, 7); g.fill(); g.globalAlpha = 1; } }
      for (const n of notes) n.age += dt; notes = notes.filter(n => n.age < 4); if (notes.length) { const n = notes.at(-1), l = wrap(n.title + (n.text ? ": " + n.text : ""), W - 60), wd = Math.max(...l.map(x => wide(x))) + 20; panel((W - wd) / 2, 60, wd, l.length * 14 + 8); l.forEach((x, i) => text(x, (W - wd) / 2 + 10, 64 + i * 14)); }
      if (h.dark > 0) { g.globalAlpha = Math.min(1, Math.ceil(h.dark * 8) / 8); g.fillStyle = "#1d1626"; g.fillRect(0, 0, W, H); g.globalAlpha = 1; } for (const w of open.values()) { w.age += dt; w.hits = []; if (w.page === "talk") talk(w, W, H, dt); else other(w, W, H); }
    },
  };
  function list(w, x, y, wd) { w.rows.forEach(([s], i) => { w.hits.push({ x, y: y + i * 15, w: wd, h: 15, i }); if (i === w.i) text(">", x, y + i * 15, MARK); text(s, x + 9, y + i * 15); }); }
  function talk(w, W, H, dt) {
    const d = w.data, big = Math.min(W - 16, 420), x = (W - big) / 2, y = H - 84, face = d.portrait && atlas[d.portrait] ? 70 : 8; w.shown += dt * [38, 70, 1e9][d.speed ?? 1]; panel(x, y, big, 76); if (face > 8) pic(d.portrait, x + 5, y + 6, atlas[d.portrait].moods?.[d.mood] ?? 0); if (d.name) { panel(x + 6, y - 14, wide(d.name) + 14, 18); text(d.name, x + 13, y - 11, MARK); }
    let left = Math.floor(w.shown), Y = y + 9; for (const l of wrap(d.text, big - face - 14)) { text(l.slice(0, Math.max(0, left)), x + face + 4, Y); left -= l.length + 1; Y += 15; } if (left < 0) return; const n = w.rows.length; if (!n) { if (w.age % .8 < .5) text(">", x + big - 14, y + 58, MARK); return; } const ow = Math.max(...w.rows.map(o => wide(o[0]))) + 26, oy = y - 18 - n * 15; panel(x + big - ow, oy, ow, n * 15 + 10); list(w, x + big - ow + 7, oy + 5, ow - 14);
  }
  function other(w, W, H) { const d = w.data; if (w.page === "card" || w.page === "hour") { text(d.title, (W - wide(d.title)) / 2, H / 2 - 14, MARK); text(d.text ?? "", (W - wide(d.text ?? "")) / 2, H / 2 + 6); return; } const wd = Math.min(W - 16, 300), h = 40 + w.rows.length * 15, x = (W - wd) / 2, y = (H - h) / 2; panel(x, y, wd, h); text(w.page === "title" ? "KITHLIGHT" : d.say || d.name || "", x + 10, y + 7, MARK); list(w, x + 8, y + 28, wd - 16); }
}
