// Saves: three slots, written by themselves, never lost. What was there before stays beside it, so a broken write never costs more than a minute.
import { newSave, openSave } from "../rules/save.js"; import { START } from "../world/index.js";
export const PLAY = 1, SLOTS = 3; const KEY = "kithlight.save.", LOOK = { body: 0, hair: "tousled", skin: "fair", hue: "chestnut", coat: null };
export function fresh(keeper = "", look) { return { ...newSave(keeper), play: PLAY, look: { ...LOOK, ...look }, flags: [], counts: {}, lines: {}, keepsakes: [], map: START.map, x: START.at[0], z: START.at[1], face: START.face, hour: START.hour, day: 1, rest: { map: "resthouse", x: 9.5, z: 5.5 }, seconds: 0, started: Date.now(), saved: Date.now() }; }
const isObject = x => x !== null && typeof x === "object" && !Array.isArray(x), words = x => Array.isArray(x) ? [...new Set(x.filter(s => typeof s === "string"))] : [];
/** Anything that was once a save, made whole again. Null if it never was one. */
export function mend(raw) {
  const d = openSave(raw); if (!d) return null; const f = fresh(d.keeper); for (const k of Object.keys(f)) if (d[k] === undefined || d[k] === null) d[k] = f[k]; d.flags = words(d.flags); d.keepsakes = words(d.keepsakes);
  for (const k of ["counts", "lines", "look", "rest"]) if (!isObject(d[k])) d[k] = f[k]; d.look = { ...LOOK, ...d.look }; if (typeof d.map !== "string") d.map = f.map; for (const k of ["x", "z", "hour", "day", "seconds"]) if (!Number.isFinite(d[k])) d[k] = f[k]; return d;
}
export const pack = d => "KITH1:" + btoa(Array.from(new TextEncoder().encode(JSON.stringify(d)), b => String.fromCharCode(b)).join(""));
export function unpack(text) { try { text = String(text).replace(/\s+/g, ""); return text.startsWith("KITH1:") ? mend(JSON.parse(new TextDecoder().decode(Uint8Array.from(atob(text.slice(6)), c => c.charCodeAt(0))))) : null; } catch { return null; } }
export class Saves {
  /** store: like localStorage. Without one, everything stays in memory, and `kept` is false. */
  constructor(store) { this.store = store; this.memory = new Map(); this.kept = !!store; }
  get(k) { try { const v = this.store?.getItem(k); if (v != null) return v; } catch { this.kept = false; } return this.memory.get(k) ?? null; }
  put(k, v) { this.memory.set(k, v); try { this.store.setItem(k, v); this.kept = true; } catch { this.kept = false; } return this.kept; }
  drop(k) { this.memory.delete(k); try { this.store?.removeItem(k); } catch { /* memory only */ } }
  read(slot) { const k = KEY + slot; for (const at of [k, k + ".before"]) { const t = this.get(at); if (!t) continue; try { const d = mend(JSON.parse(t)); if (d) return d; } catch { /* the one before, then */ } if (at === k) this.put(k + ".odd", t); } return null; }
  write(slot, d) { d.saved = Date.now(); const k = KEY + slot, t = JSON.stringify(d), old = this.get(k), now = Date.now(); if (old && now - (this.kept60 ?? 0) > 60000) { try { JSON.parse(old); this.put(k + ".before", old); this.kept60 = now; } catch { /* a broken one isn't worth keeping */ } } return this.put(k, t); }
  /** Emptying a slot keeps what was there under another name. */
  clear(slot) { const k = KEY + slot, old = this.get(k); if (old) this.put(k + ".thrown", old); this.drop(k); this.drop(k + ".before"); }
  list() { return Array.from({ length: SLOTS }, (_, i) => this.read(i)); }
  settings() { try { return JSON.parse(this.get("kithlight.settings") ?? "{}") ?? {}; } catch { return {}; } }
  keep(s) { this.put("kithlight.settings", JSON.stringify(s)); }
}
