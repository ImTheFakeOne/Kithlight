// Starts Kithlight on a real page: loads with honest progress, then steps the game 60 times a second and draws it as often as the screen likes.
const $ = id => document.getElementById(id), first = $("first"), bar = first.querySelector("i"), say = t => { $("say").textContent = t; }, hot = globalThis.claude?.hot, query = new URLSearchParams(location.search);
let whole = 1, done = 0; const step = (n = 1) => { done += n; bar.style.setProperty("--done", Math.min(1, done / whole).toFixed(3)); };
/** Something went wrong: say so, keep the game safe, and offer a way on. */
function sorry(e, game) {
  console.error(e); try { game?.saves.write(game.slot, game.save); } catch { /* it was written less than half a minute ago */ } first.hidden = false; bar.hidden = true; const webgl = /webgl|context/i.test(String(e?.message)); say(webgl ? "This browser can't draw Kithlight. It needs WebGL 2: try a newer browser, or turn on hardware acceleration." : "Something tripped over. Your game is saved.");
  let b = first.querySelector("button"); if (!b) { b = document.createElement("button"); first.append(b); } b.textContent = "Start again"; b.onclick = () => { try { location.reload(); } catch { start(); } };
}
const maybe = (path, name, or) => import(path).then(m => m[name] ?? or, e => { console.info(`${path} isn't here yet: ${e.message}`); return or; });
async function start(kept = {}) {
  first.hidden = false; bar.hidden = false; say("Lighting the lamps"); done = 0; whole = 10; step(0); let game;
  try {
    const canvas = $("game"), json = async f => { const r = await fetch(f); if (!r.ok) throw new Error(`${f} (${r.status})`); const j = await r.json(); step(); return j; }, picture = src => new Promise((y, n) => { const i = new Image(); i.onload = () => { step(); y(i); }; i.onerror = () => n(new Error(src)); i.src = src; });
    const [{ Game, STEP }, { Input }, { plainUi, loadFont }, { createEngine }, atlas, pal, { MAPS }] = await Promise.all([import("./play/game.js").then(m => (step(2), m)), import("./play/input.js"), import("./play/plain.js"), import("./engine/engine.js").then(m => (step(2), m)), json("art/atlas.json"), json("art/keeper.json"), import("./world/index.js")]), { openKeeper } = await import("./play/keeper-look.js"), keeper = await openKeeper(atlas, "", pal);
    const [fight, createAudio, createUi] = await Promise.all([import("./battle/index.js").then(m => { m.loadArt?.(""); return m.fight; }, () => null).then(async f => f ?? (await import("./play/fight-later.js")).fight), maybe("./audio/audio.js", "createAudio", null).then(async f => f ?? (await import("./play/pretend.js")).pretendAudio), maybe("./ui/ui.js", "createUI", null), json("art/font.json")]).then(a => (step(), a)); say("Waking Bidewell up");
    const engine = createEngine(canvas, { base: "", atlas, quality: query.get("quality") ?? undefined }); const near = new Set(Object.values(MAPS).filter(m => m.id !== "dawdle").flatMap(m => m.people.map(p => atlas[p.sheet]?.image))); near.delete(undefined); whole += near.size + 1; const [font] = await Promise.all([loadFont(""), engine.ready.then(() => step()), ...[...near].map(s => picture(s).catch(() => step()))]);
    const input = new Input(), audio = createAudio(); if (globalThis.matchMedia?.("(pointer: coarse)").matches) input.device = "touch"; let store = null; try { store = window.localStorage; store.getItem("kithlight"); } catch { store = null; }
    const plain = plainUi(engine, font, atlas); let ui = plain; if (createUi) { try { ui = createUi(engine, { base: "", atlas, keeper, key: n => game?.key(n) ?? n, sound: (n, who) => n === "Voice" ? audio.voice(who) : audio.play(n) }); await ui.ready; } catch (e) { console.warn("ui: " + e.message); ui = plain; } }
    game = new Game({ engine, input, audio, store, fight, ui }); ui.settings = game.settings; game.keeperChoices = keeper.have;
    // The Keeper you made: one finished sheet and a face, always called "me". Dressing again, in the middle of a journey too, changes the picture where it stands.
    const most = (() => { try { const g = document.createElement("canvas").getContext("webgl2"), n = g.getParameter(g.MAX_TEXTURE_SIZE); g.getExtension("WEBGL_lose_context")?.loseContext(); return n; } catch { return 4096; } })(); let asked = 0; game.dress = look => game.dressing = (async () => { const mine = ++asked, [s, f] = await Promise.all([keeper.sheet(look, most), keeper.portrait(look)]); if (mine !== asked) return; if (s) { atlas.me = { ...s.def, canvas: s.canvas }; engine.setSheet("me", s.canvas, s.def); game.dressed = "me"; } if (f) { atlas["portrait/me"] = { ...f.def, canvas: f.canvas }; engine.setSheet("portrait/me", f.canvas, f.def); } })().catch(e => console.warn("dressing: " + e.message));
    const toSmall = (x, y) => { const r = canvas.getBoundingClientRect(), k = (window.devicePixelRatio || 1) / engine.size.scale; return [(x - r.left) * k, (y - r.top) * k]; }; input.any = () => audio.unlock(); input.listen(window, canvas, toSmall, () => game.mode === "walk" && !game.pages.size && !game.battle ? ui.buttons() : []);
    // While a name or a save is being typed, the keys belong to the interface.
    const typing = () => { input.typed = ui.typing ? e => ui.key(e) : null; };
    if (query.has("debug")) globalThis.KITH = game; if (query.has("hour")) game.fixedHour = +query.get("hour");
    let kill = false, last = performance.now(), left = 0; const { title } = await import("./play/menus.js"); const again = kept.save && (await import("./play/save.js")).mend(kept.save); game.run(again ? game.play(again, kept.slot ?? 0) : title(game));
    hot?.snapshot?.(() => { game.keep(true); return game.mode === "walk" ? { save: game.save, slot: game.slot } : {}; }); const hide = () => { if (document.hidden) { game.keep(true); input.release(); audio.pause?.(true); } else { last = performance.now(); audio.pause?.(false); } }; document.addEventListener("visibilitychange", hide); window.addEventListener("pagehide", () => game.keep(true));
    const loop = now => {
      if (kill) return; requestAnimationFrame(loop); if (document.hidden || game.halt) { last = now; return; }
      try { const dt = Math.min(.1, Math.max(0, (now - last) / 1000)); last = now; left += dt; let n = 0; while (left >= STEP && n++ < 7) { game.tick(); left -= STEP; } if (left > STEP) left = 0; typing(); game.draw(left / STEP, dt); if (!first.hidden) first.hidden = true; } catch (e) { kill = true; sorry(e, game); }
    }; canvas.focus(); requestAnimationFrame(loop);
  } catch (e) { sorry(e, game); }
}
if (hot?.ready) hot.ready(d => start(d ?? {})); else start(hot?.data ?? {});
