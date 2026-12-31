// Starts Kithlight on a real page: loads with honest progress, then steps the game 60 times a second and draws it as often as the screen likes.
const $ = id => document.getElementById(id), first = $("first"), bar = first.querySelector("i"), say = t => { $("say").textContent = t; }, hot = globalThis.claude?.hot, query = new URLSearchParams(location.search);
let whole = 1, done = 0; const step = (n = 1) => { done += n; bar.style.setProperty("--done", Math.min(1, done / whole).toFixed(3)); };
/** Something went wrong: say so, keep the game safe, and offer a way on. */
function sorry(e, game) {
  console.error(e); try { game?.saves.write(game.slot, game.save); } catch { /* it was written less than half a minute ago */ } first.hidden = false; bar.hidden = true; const webgl = /webgl|context/i.test(String(e?.message)); say(webgl ? "This browser can't draw Kithlight. It needs WebGL 2: try a newer browser, or turn on hardware acceleration." : "Something tripped over. Your game is saved.");
  let b = first.querySelector("button"); if (!b) { b = document.createElement("button"); first.append(b); } b.textContent = "Start again"; b.onclick = () => { try { location.reload(); } catch { start(); } };
}
const maybe = (path, name, or) => import(path).then(m => m[name] ?? or, e => { console.info(`${path} isn't here yet: ${e.message}`); return or; });
const hexes = c => [1, 3, 5].map(i => parseInt(c.slice(i, i + 2), 16));
/** Swaps the Keeper's exact colours on a copy of a sheet. */
function dye(im, pal, look) {
  const c = document.createElement("canvas"); c.width = im.width; c.height = im.height; const g = c.getContext("2d", { willReadFrequently: true }); g.drawImage(im, 0, 0); const d = g.getImageData(0, 0, c.width, c.height), a = d.data, to = new Map();
  for (const [part, choice] of [["skin", look.skin], ["hair", look.hue], ["coat", look.coat]]) { const set = pal.options[part][choice]; if (set) pal.base[part].forEach((k, i) => { const [r, h, b] = hexes(k); to.set(r << 16 | h << 8 | b, hexes(set[i])); }); } for (let i = 0; i < a.length; i += 4) { const t = a[i + 3] && to.get(a[i] << 16 | a[i + 1] << 8 | a[i + 2]); if (t) { a[i] = t[0]; a[i + 1] = t[1]; a[i + 2] = t[2]; } } g.putImageData(d, 0, 0); return c;
}
async function start(kept = {}) {
  first.hidden = false; bar.hidden = false; say("Lighting the lamps"); done = 0; whole = 10; step(0); let game;
  try {
    const canvas = $("game"), json = async f => { const r = await fetch(f); if (!r.ok) throw new Error(`${f} (${r.status})`); const j = await r.json(); step(); return j; }, picture = src => new Promise((y, n) => { const i = new Image(); i.onload = () => { step(); y(i); }; i.onerror = () => n(new Error(src)); i.src = src; });
    const [{ Game, STEP }, { Input }, { plainUi, loadFont }, { createEngine }, atlas, pal, { MAPS }] = await Promise.all([import("./play/game.js").then(m => (step(2), m)), import("./play/input.js"), import("./play/plain.js"), import("./engine/engine.js").then(m => (step(2), m)), json("art/atlas.json"), json("art/keeper.json"), import("./world/index.js")]);
    const [fight, createAudio, createUi] = await Promise.all([maybe("./battle/index.js", "fight", null).then(async f => f ?? (await import("./play/fight-later.js")).fight), maybe("./audio/audio.js", "createAudio", null).then(async f => f ?? (await import("./play/pretend.js")).pretendAudio), maybe("./ui/index.js", "createUi", null), json("art/font.json")]).then(a => (step(), a)); say("Waking Bidewell up");
    const engine = createEngine(canvas, { base: "", atlas, quality: query.get("quality") ?? undefined }); const near = new Set(Object.values(MAPS).filter(m => m.id !== "dawdle").flatMap(m => m.people.map(p => atlas[p.sheet]?.image))); near.delete(undefined); whole += near.size + 1; const [font] = await Promise.all([loadFont(""), engine.ready.then(() => step()), ...[...near].map(s => picture(s).catch(() => step()))]);
    const input = new Input(), audio = createAudio(); let store = null; try { store = window.localStorage; store.getItem("kithlight"); } catch { store = null; }
    const plain = plainUi(engine, font, atlas); let ui = plain; if (createUi) { try { ui = await createUi({ engine, atlas, font, input, base: "", plain, keeper: pal }); } catch (e) { console.warn("ui: " + e.message); } }
    game = new Game({ engine, input, audio, store, fight, ui }); game.keeperColours = Object.fromEntries(Object.entries(pal.options).map(([k, v]) => [k, Object.keys(v)]));
    // The Keeper you made: a sheet and a face in your colours.
    const sheets = new Map(); game.dress = async look => { const name = `keeper/${look.body}-${look.hair}`, id = `me:${JSON.stringify(look)}`; if (!atlas[name]) return; game.dressed = id; if (sheets.has(id)) return; sheets.set(id, 1); for (const [from, to] of [[name, id], [`portrait/${name.replace("/", "-")}`, `portrait/${id}`]]) { const d = atlas[from]; if (!d) continue; const im = new Image(); im.src = d.image; await im.decode(); const c = dye(im, pal, look); atlas[to] = { ...d, canvas: c }; engine.setSheet(to, c, d); } };
    const begin = game.begin.bind(game); game.begin = (d, i) => { d.look.coat ??= "lake"; begin(d, i); };
    const toSmall = (x, y) => { const r = canvas.getBoundingClientRect(), k = (window.devicePixelRatio || 1) / engine.size.scale; return [(x - r.left) * k, (y - r.top) * k]; }; input.any = () => audio.unlock(); input.listen(window, canvas, toSmall, () => game.mode === "walk" && !game.windows.length && !game.battle ? ui.buttons() : []);
    // Text in and out of the page, for saves. The box lies over the window that asks for it.
    const paper = $("paper"); let shown = null; const box = () => { const b = game.windows.at(-1)?.box; if (b === shown) return; if (shown && !b) { paper.hidden = true; paper.blur(); canvas.focus(); input.typed = null; } shown = b; if (!b) return; paper.hidden = false; paper.value = b.value; paper.readOnly = !!b.copy; paper.oninput = () => { b.value = paper.value; }; paper.focus(); paper.select(); input.typed = e => { if (e.key === "Escape") { e.preventDefault(); input.down("back"); } else if (e.key === "Enter") { e.preventDefault(); input.down("ok"); } }; if (b.copy) navigator.clipboard?.writeText(b.value).catch(() => {}); };
    globalThis.game = query.has("debug") ? game : undefined; if (query.has("hour")) game.fixedHour = +query.get("hour");
    let kill = false, last = performance.now(), left = 0; const { title } = await import("./play/menus.js"); const again = kept.save && (await import("./play/save.js")).mend(kept.save); game.run(again ? game.play(again, kept.slot ?? 0) : title(game));
    hot?.snapshot?.(() => { game.keep(true); return game.mode === "walk" ? { save: game.save, slot: game.slot } : {}; }); const hide = () => { if (document.hidden) { game.keep(true); input.release(); audio.pause?.(true); } else { last = performance.now(); audio.pause?.(false); } }; document.addEventListener("visibilitychange", hide); window.addEventListener("pagehide", () => game.keep(true));
    const loop = now => {
      if (kill) return; requestAnimationFrame(loop); if (document.hidden) { last = now; return; }
      try { const dt = Math.min(.1, Math.max(0, (now - last) / 1000)); last = now; left += dt; let n = 0; while (left >= STEP && n++ < 7) { game.tick(); left -= STEP; } if (left > STEP) left = 0; box(); game.draw(left / STEP, dt); if (!first.hidden) first.hidden = true; } catch (e) { kill = true; sorry(e, game); }
    }; canvas.focus(); requestAnimationFrame(loop);
  } catch (e) { sorry(e, game); }
}
if (hot?.ready) hot.ready(d => start(d ?? {})); else start(hot?.data ?? {});
