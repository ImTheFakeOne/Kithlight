// Kithlight's sound: everything is made by code, nothing is loaded. MUSIC, SOUNDS and AIRS below list every name; tests/listen.html plays them all.
// Nothing here ever throws at the game, and without sound it does nothing.
import { compile, notes, PIECES } from "./score.js"; import { VOICES, sampleOf } from "./voices.js"; import { effect, EFFECTS, PEOPLE } from "./effects.js"; import { PLACES, callersOf } from "./ambience.js"; import { make } from "./make.js"; import { ECHO, LEVELS } from "./mix.js";
const RATE = 32000, AHEAD = 1.4, BEATS = 50;
const plain = s => String(s ?? "").replace(/([a-z])([A-Z0-9])/g, "$1-$2").toLowerCase().replace(/[^a-z0-9]+/g, "-").replace(/^-|-$/g, ""), squash = s => plain(s).replace(/-/g, "");
// Names other parts of the game may use for the same thing
const ALIAS = { click: "choose", soft: "back", select: "choose", cancel: "back", alert: "meet", weakspot: "hit-strong", bond: "lantern-lit", stay: "lantern-lit", breakfree: "lantern-out", evolve: "grow", kindle: "lamp-light", lanternbright: "lantern-bright", flicker1: "shiver-1", flicker2: "shiver-2", flicker3: "shiver-3", step: "step-grass", tonic: "cleanse", starbell: "heal", shield: "guard" };
const FEET = { grass: "grass", meadow: "meadow", field: "meadow", path: "path", dirt: "path", cobble: "cobble", "floor-stone": "cobble", stone: "cobble", stair: "cobble", rock: "cobble", sand: "sand", moss: "moss", woods: "moss", deck: "wood", "floor-wood": "wood", wood: "wood", jetty: "wood", thicket: "thicket", water: "water" };
const known = new Map(Object.keys(EFFECTS).map(n => [squash(n), n])); for (const [a, n] of Object.entries(ALIAS)) known.set(a, n);
const nameOf = n => { const s = squash(n); if (known.has(s)) return known.get(s); const p = plain(n), k = /^kith-?0*(\d+)$/.exec(p); return k ? "kith-" + k[1] : p.startsWith("talk") ? "talk-" + p.slice(4).replace(/^-/, "") : null; };
export const MUSIC = Object.keys(PIECES), SOUNDS = [...Object.keys(EFFECTS), ...PEOPLE.map(p => "talk-" + p)], AIRS = PLACES;
const clamp = (v, a, b, d) => Number.isFinite(+v) ? Math.min(b, Math.max(a, +v)) : d;

export function createAudio({ context = null, worker = true } = {}) {
  let ctx = null, sr = RATE, out, music, ducker, effects, air, hidden = false, dead = false, woke = -1e9, timer = 0, helper = null, ready = false, seed = 0; const offline = !!context;
  const vol = { music: 1, effects: 1, ambience: 1 }, raw = new Map(), buffers = new Map(), asked = new Set(), queue = [], active = [], last = new Map(), warmed = new Set();
  const doc = globalThis.document, guard = f => (...a) => { try { return f(...a); } catch (e) { if (!dead) { dead = true; console.warn("Kithlight sound:", e); setTimeout(() => dead = false, 2000); } } };

  // ---- Samples: made ahead by a worker, or in small slices where there is none, or on the spot if one is needed right now
  const want = (keys, first) => { for (const k of keys) { if (raw.has(k) || buffers.has(k)) continue; if (asked.has(k)) { if (!first) continue; const i = queue.indexOf(k); if (i < 0) continue; queue.splice(i, 1); } asked.add(k); first ? queue.unshift(k) : queue.push(k); } };
  const keep = (key, s) => { if (!raw.has(key) && !buffers.has(key)) raw.set(key, s); };
  let busy = 0; const away = new Set(); function feed() {
    if (helper) { while (ready && busy < 3 && queue.length) { busy++; const key = queue.shift(); away.add(key); helper.postMessage({ key, sr }); } return; }
    if (!worker || worker === "failed") { const t = performance.now(); while (queue.length && performance.now() - t < 3) { const k = queue.shift(); keep(k, make(k, sr)); } }
  }
  function hire() { if (helper || offline || worker !== true || !globalThis.Worker) { if (worker === true && !helper) worker = "failed"; return; } try { helper = new Worker(new URL("./worker.js", import.meta.url), { type: "module" }); const give = () => { helper?.terminate(); helper = null; worker = "failed"; queue.unshift(...away); away.clear(); }; helper.onerror = give; helper.onmessage = e => { const m = e.data; if (m.ready) { ready = true; return feed(); } busy--; away.delete(m.key); if (!m.error && m.sr === sr) keep(m.key, m); feed(); }; setTimeout(() => { if (!ready) give(); }, 6000); } catch { helper = null; worker = "failed"; } }
  function buffer(key) { let b = buffers.get(key); if (b) return b; let s = raw.get(key); if (!s) { s = make(key, sr); const i = queue.indexOf(key); if (i >= 0) queue.splice(i, 1); } b = ctx.createBuffer(1, s.data.length, sr); b.copyToChannel(s.data, 0); b.loop = s.loop; buffers.set(key, b); raw.delete(key); return b; }
  const effectKeys = n => Array.from({ length: effect(n)?.kinds || 1 }, (_, k) => `e:${n}:${k}`), pieceKeys = (n, from = 0, to = 1e9) => { const s = new Set(); for (const p of compile(n).passes) for (const e of p) if (e.t >= from && e.t < to) s.add("s:" + sampleOf(e.voice, e.midi)); return s; };
  function warm() { want(["choose", "move", "back", "open", ...["grass", "path", "cobble", "wood"].map(g => "step-" + g)].flatMap(effectKeys)); for (const n of ["title", "town", "road", "inside", "battle"]) want(pieceKeys(n)); want(Object.keys(EFFECTS).flatMap(effectKeys)); for (const n of MUSIC) want(pieceKeys(n)); }

  // ---- The desk
  function build() {
    if (ctx) return true; if (context) ctx = context; else { const C = globalThis.AudioContext || globalThis.webkitAudioContext; if (!C) return false; try { ctx = new C({ sampleRate: RATE, latencyHint: "interactive" }); } catch { try { ctx = new C(); } catch { return false; } } }
    if (ctx.sampleRate !== sr) { sr = ctx.sampleRate; raw.clear(); asked.clear(); queue.length = 0; warm(); }
    const gain = (v, to) => { const g = ctx.createGain(); g.gain.value = v; g.connect(to); return g; }, curve = new Float32Array(2049); for (let i = 0; i < 2049; i++) { const x = i / 1024 - 1, a = Math.abs(x); curve[i] = Math.sign(x) * (a < .7 ? a : .7 + .28 * Math.tanh((a - .7) / .28)); }
    const soft = ctx.createWaveShaper(); soft.curve = curve; soft.connect(ctx.destination); out = gain(1, soft); music = gain(vol.music ** 1.5 * LEVELS.music, out); ducker = gain(1, music); effects = gain(vol.effects ** 1.5 * LEVELS.effects, out); air = gain(vol.ambience ** 1.5 * LEVELS.ambience, out); return true;
  }
  const alive = () => ctx && !hidden && (offline || ctx.state === "running");

  // ---- Music. A deck plays one piece; when the music changes the old deck fades as the new one begins, on a bar line of the old
  let deck = null, fading = [], wish = null, after = null; const memory = {};
  function start(name, when, resume) {
    const c = compile(name), g = ctx.createGain(), D = ctx.createDelay(1), D2 = ctx.createDelay(1), lp = ctx.createBiquadFilter(), back = ctx.createGain(), wet = ctx.createGain(), pans = new Map(), L = ctx.createStereoPanner(), Rr = ctx.createStereoPanner(), wl = ctx.createGain(), wr = ctx.createGain();
    g.connect(ducker); D.delayTime.value = D2.delayTime.value = c.echo[0]; lp.type = "lowpass"; lp.Q.value = -3; lp.frequency.value = ECHO.cut; back.gain.value = ECHO.back; wl.gain.value = wr.gain.value = c.echo[1] * .85; L.pan.value = -.5; Rr.pan.value = .5; wet.connect(D); D.connect(lp); lp.connect(wl); wl.connect(L); L.connect(g); lp.connect(D2); D2.connect(wr); wr.connect(Rr); Rr.connect(g); D2.connect(back); back.connect(D);
    const d = { name, c, g, wet, pans, it: null, next: null, zero: when, start: when, until: Infinity, end: c.once ? when + c.seconds : Infinity }; let skip = 0;
    if (resume > 0 && !c.once) { skip = resume; d.zero = when - skip; g.gain.setValueAtTime(0, when); g.gain.linearRampToValueAtTime(1, when + .25); }
    d.it = notes(c); do d.next = d.it.next().value; while (d.next && d.next.t < skip - 1e-4); return d;
  }
  function pump(d, now) {
    while (d.next && d.zero + d.next.t < now + (offline ? 3 : AHEAD) && d.zero + d.next.t < d.until) {
      const e = d.next; d.next = d.it.next().value; const t = d.zero + e.t; if (t < now - .03) continue; const key = sampleOf(e.voice, e.midi), b = buffer("s:" + key), v = VOICES[e.voice], s = ctx.createBufferSource(), g = ctx.createGain(); s.buffer = b;
      const spot = e.pan + "|" + e.wet; let p = d.pans.get(spot); if (!p) { p = e.pan ? ctx.createStereoPanner() : ctx.createGain(); if (e.pan) p.pan.value = e.pan; else p.gain.value = Math.SQRT1_2; p.connect(d.g); if (e.wet) { const w = ctx.createGain(); w.gain.value = e.wet; p.send = w; w.connect(d.wet); } d.pans.set(spot, p); }
      let end = 0; const at = Math.ceil(Math.max(t, now) * sr) / sr; g.gain.setValueAtTime(e.vel, at); if (v) { const hold = v.hold ? e.len : e.len * v.after; if (v.hold) { s.loop = true; s.loopStart = b.loop[0]; s.loopEnd = b.loop[1]; } if (v.hold || hold < b.duration) { g.gain.setValueAtTime(e.vel, at + hold); g.gain.linearRampToValueAtTime(0, at + hold + v.rel); end = at + hold + v.rel + .01; } }
      s.connect(g); g.connect(p); if (e.wet) g.connect(p.send); s.start(at); if (end) s.stop(end);
    }
  }
  // The place in a piece's own time, from its beginning
  const placeIn = (d, t) => { const x = Math.max(0, t - d.zero); return x < d.c.seconds ? x : d.c.loopFrom + (x - d.c.loopFrom) % d.c.loopLen; }, partOf = (c, x) => { let s = 0; for (const y of c.starts) if (y <= x + .01) s = y; return s; };
  function change(name, fade, now) {
    let when = now + .08; const old = deck; if (old) {
      if (old.start > now + .05) { when = old.start; old.g.disconnect(); }
      else {
        const urgent = !name || compile(name).urgent, grid = urgent ? old.c.beat : old.c.bar; when = old.zero + Math.ceil((now + .08 - old.zero) / grid) * grid; if (fade === 0) when = now + .05; when = Math.min(when, Math.max(now + .05, old.end));
        const from = Math.max(now, when - fade * .5), to = when + Math.max(.04, fade * .5); old.g.gain.cancelScheduledValues(from); old.g.gain.setValueAtTime(1, from); old.g.gain.linearRampToValueAtTime(0, to); old.until = to; old.gone = to + 1.5; memory[old.c.kin] = { at: placeIn(old, when), name: old.name }; fading.push(old);
      }
    } deck = null; if (!name) return; const c = compile(name), m = memory[c.kin]; let resume = 0;
    // Day to night, or back from a battle: the tune goes on from where it was
    if (m && !c.urgent && !c.once && m.name !== undefined) { const o = compile(m.name), bar = Math.round(m.at / o.bar) % Math.round(o.seconds / o.bar); resume = old && old.c.kin === c.kin ? bar * c.bar : partOf(c, bar * c.bar); }
    want(pieceKeys(name, resume, resume + 8), true); deck = start(name, when, resume);
  }
  const night = (name, o) => { const n = squash(name).replace(/night$/, "-night"), full = o?.night && PIECES[n + "-night"] ? n + "-night" : n === "dawdle" ? "road" : n === "bidewell" ? "town" : n; return PIECES[full] ? full : null; };
  function doMusic(name, fade = .8, o) {
    const n = name ? night(name, o) : null; if (name && !n) return; fade = clamp(fade, 0, 8, .8); if (!ctx) { wish = n; return; } const now = ctx.currentTime, c = n && compile(n);
    if (deck?.c.once && c && !c.once && !c.urgent && now < deck.end) { after = n; wish = deck.name; return; } if (n === wish && (deck || !n)) return;
    if (c?.once) { if (deck && !deck.c.once) after = deck.c.urgent ? after : deck.name; } else after = !n || c.urgent ? (c?.urgent && deck && !deck.c.once && !deck.c.urgent ? deck.name : after) : null; wish = n; if (!n) after = null; change(n, fade, now);
  }
  // ---- Effects
  function doPlay(name, { volume = 1, pan = 0, pitch = 1 } = {}, gap = .035) {
    const n = nameOf(name); if (!n || !ctx || hidden || !alive() && performance.now() - woke > 700) return; const f = effect(n); if (!f) return; const now = ctx.currentTime; if (now - (last.get(n) ?? -9) < gap) return; last.set(n, now); while (active.length > 14) { const a = active.shift(); try { a.g.gain.setTargetAtTime(0, now, .01); a.s.stop(now + .06); } catch { } }
    const kinds = f.kinds || 1, s = ctx.createBufferSource(), g = ctx.createGain(), p = ctx.createStereoPanner(); s.buffer = buffer(`e:${n}:${kinds > 1 ? Math.floor(Math.random() * kinds) : 0}`); s.playbackRate.value = clamp(pitch, .25, 4, 1) * (n.startsWith("step-") || n.startsWith("hit") ? .95 + Math.random() * .1 : 1); g.gain.value = clamp(volume, 0, 2, 1); p.pan.value = clamp(pan, -1, 1, 0); s.connect(g); g.connect(p); p.connect(effects); const a = { s, g }; active.push(a); s.onended = () => { const i = active.indexOf(a); if (i >= 0) active.splice(i, 1); p.disconnect(); }; s.start(now);
  }
  // ---- Ambience
  const airs = new Map(); let mix = {};
  function doAir(a) { mix = {}; if (a) for (const [k, v] of Object.entries(typeof a === "string" ? { [a]: 1 } : Array.isArray(a) ? Object.fromEntries(a.map(x => [x, 1])) : a)) { const n = plain(k) === "night" ? "evening" : plain(k); if (PLACES.includes(n)) mix[n] = clamp(v, 0, 1.5, 0); } want(Object.keys(mix).map(n => "b:" + n), true); }
  function blow(now) {
    for (const [n, v] of Object.entries(mix)) {
      let l = airs.get(n); if (!l) { if (v < .005) continue; if (!offline && !raw.has("b:" + n) && !buffers.has("b:" + n)) { want(["b:" + n], true); continue; } l = { v: 0, g: ctx.createGain(), src: [], call: now + 1 + Math.random() * 2 }; l.g.gain.value = 0; l.g.connect(air); const b = buffer("b:" + n); for (const side of [-.7, .7]) { const s = ctx.createBufferSource(), p = ctx.createStereoPanner(); s.buffer = b; s.loop = true; p.pan.value = side; s.connect(p); p.connect(l.g); s.start(now, side > 0 ? b.duration * .43 : 0); l.src.push(s); } airs.set(n, l); }
    }
    for (const [n, l] of airs) {
      const v = mix[n] || 0; if (Math.abs(v - l.v) > .01 || (!v && l.v)) { l.g.gain.setTargetAtTime(v * .7, now, .5); l.v = v; l.since = now; } if (!v && now - l.since > 4) { l.src.forEach(s => s.stop()); l.g.disconnect(); airs.delete(n); continue; }
      const c = callersOf(n); if (c && v > .05 && l.call < now + .3) { const t = Math.max(now, l.call), k = Math.floor(Math.random() * c.count); l.call = t + c.gap[0] + Math.random() * (c.gap[1] - c.gap[0]); const key = `c:${n}:${k}`; if (!offline && !raw.has(key) && !buffers.has(key)) { want([key], true); continue; } const s = ctx.createBufferSource(), g = ctx.createGain(), p = ctx.createStereoPanner(); s.buffer = buffer(key); s.playbackRate.value = .94 + Math.random() * .12; g.gain.value = .5 + Math.random() * .5; p.pan.value = Math.random() * 1.6 - .8; s.connect(g); g.connect(p); p.connect(l.g); s.start(t); s.onended = () => p.disconnect(); }
    }
  }
  // ---- Time. Notes are booked well ahead on the sound card's own clock, so a slow frame changes nothing
  const tick = guard(() => {
    feed(); if (!alive()) return; const now = ctx.currentTime; if (wish && !deck) change(wish, 0, now); for (const d of fading) { pump(d, now); if (now > d.gone) d.g.disconnect(); } fading = fading.filter(d => now <= d.gone);
    if (deck) { pump(deck, now); if (deck.c.once && now > deck.end - .6) { const old = deck; old.gone = old.end + 5; old.until = old.end; fading.push(old); deck = null; wish = after; after = null; if (wish) { const c = compile(wish), m = memory[c.kin], bar = m ? Math.round(m.at / compile(m.name).bar) : 0; want(pieceKeys(wish), true); deck = start(wish, old.end, c.urgent || !m ? 0 : partOf(c, bar * c.bar)); } } } blow(now);
  });
  const setHidden = guard(h => { if (h === hidden) return; hidden = h; if (!ctx || offline) return; const t = ctx.currentTime; out.gain.cancelScheduledValues(t); out.gain.setTargetAtTime(h ? 0 : 1, t, h ? .015 : .08); if (h) setTimeout(() => { if (hidden) ctx.suspend().catch(() => { }); }, 90); else ctx.resume().catch(() => { }); });
  if (!offline) { guard(hire)(); guard(warm)(); if (globalThis.setInterval && doc) timer = setInterval(tick, BEATS); doc?.addEventListener("visibilitychange", () => setHidden(doc.hidden)); globalThis.addEventListener?.("pagehide", () => setHidden(true)); globalThis.addEventListener?.("pageshow", () => setHidden(!!doc?.hidden)); }

  const play = guard((name, o) => doPlay(name, o));
  return {
    /** Call from the first key press or click (and any later one: a phone may have put the sound to sleep). */
    unlock: guard(() => { if (!build()) return; hidden = !offline && !!doc?.hidden; if (!offline && ctx.state !== "running" && !hidden) { woke = performance.now(); ctx.resume()?.catch?.(() => { }); } tick(); }),
    play, kith: (no, o) => play("kith-" + no, o),
    /** The sound of a move from moves.json; what it does to whom decides for the ones without a blow. */
    move: guard((m, o) => { if (!m) return; if (m.power > 0) return doPlay(`${m.element}-${m.power >= 80 ? "heavy" : "light"}`, o); const kinds = (m.effects || []).map(e => e.kind), up = (m.effects || []).find(e => e.kind === "Shift"); doPlay(kinds.includes("Heal") ? "heal" : kinds.includes("Cleanse") ? "cleanse" : kinds.includes("Stamina") ? "stamina" : up ? (up.on === "Target" ? "drop" : "boost") : "cast", o); }),
    step: guard((ground, o) => { const g = FEET[plain(ground)]; if (g) doPlay("step-" + g, o, .09); }), voice: guard((who, o) => doPlay("talk-" + plain(who), { pitch: .97 + Math.random() * .06, ...o }, .05)),
    music: guard(doMusic), ambience: guard(doAir),
    volume: guard(v => { for (const k of ["music", "effects", "ambience"]) if (v?.[k] !== undefined) { vol[k] = clamp(v[k], 0, 1, 1); const b = { music, effects, ambience: air }[k]; b?.gain.setTargetAtTime(vol[k] ** 1.5 * LEVELS[k], ctx.currentTime, .03); } }),
    /** Lowers the music by `amount` (0 to 1) for some seconds. */
    duck: guard((amount = .5, seconds = 1) => { if (!ctx) return; const t = ctx.currentTime, g = ducker.gain; g.cancelScheduledValues(t); g.setTargetAtTime(1 - clamp(amount, 0, 1, .5), t, .06); g.setTargetAtTime(1, t + clamp(seconds, 0, 60, 1), .35); }),
    /** For the listening page and the tests. */
    get state() { const d = deck, t = ctx?.currentTime ?? 0; return { on: !!alive(), rate: sr, time: t, playing: d?.name ?? null, bar: d ? Math.floor(placeIn(d, t) / d.c.bar + 1e-6) + 1 : 0, bars: d ? Math.round(d.c.seconds / d.c.bar) : 0, starts: d?.start, after, fading: fading.length, waiting: queue.length, made: raw.size + buffers.size, by: helper ? "worker" : "slices", airs: [...airs.keys()] }; },
    tick, close: guard(() => { clearInterval(timer); helper?.terminate(); helper = null; if (!offline) ctx?.close(); }), get context() { return ctx; }, get output() { return out; },
  };
}
