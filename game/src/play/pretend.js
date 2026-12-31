// An engine with no picture, for tests: it knows the same words as src/engine/engine.js and remembers what was asked of it.
export function pretendEngine() {
  const sprites = new Set(), log = []; let map = null, h = () => 0; const now = { then(f) { f?.(); } }, note = name => (...a) => { log.push([name, ...a]); if (log.length > 400) log.shift(); };
  const api = { size: { w: 640, h: 360, scale: 3 }, overlay: null, stats: { calls: 0 }, sprites, log, ready: now, setMap(m) { map = m; log.push(["setMap", m.id]); return now; }, setGround(g) { h = (x, z) => g.y(x, z); }, setTime() {}, follow(x, z) { api.at = [x, z]; }, lookAt: note("lookAt"), lookBack: note("lookBack"), zoom: note("zoom"),
    addSprite(o) { if (!o.sheet) throw new Error("a sprite with no sheet"); const s = { ...o, alpha: 1, flash: 0, play(a, then) { s.played = a; if (typeof then === "function") then(s); return s; }, setSheet(n) { s.sheet = n; }, length: .4, remove() { sprites.delete(s); s.gone = true; } }; sprites.add(s); return s; },
    setSheet() {}, setAtlas() {}, walkers() {}, stir: note("stir"), burst: note("burst"), addLight: o => ({ ...o, remove() {} }), shake() {}, flash() {}, fade() {}, openGate: note("openGate"), project: (x, y, z, o = {}) => { const [a, b] = api.at ?? [0, 0]; o.x = (x - a) * 24 + 320; o.y = (z - y - b) * 24 + 180; return o; }, heightAt: (x, z) => map ? h(x, z) : 0, solid: () => false, render() {}, dispose() {} };
  return api;
}
export const pretendAudio = () => { const played = []; return { played, unlock() {}, play(n) { played.push(n); if (played.length > 200) played.shift(); }, step() {}, voice() {}, music(n) { this.now = n; }, ambience() {}, volume() {}, pause() {} }; };
/** An interface that shows nothing. A test answers through game.pages. */
export const pretendUi = () => ({ notes: [], shown: [], show(page) { this.shown.push(page); if (this.shown.length > 200) this.shown.shift(); }, hide() {}, hud(h) { this.last = h; }, note(n) { this.notes.push(n); }, press() {}, hint(id) { this.hinted = [...(this.hinted ?? []), id]; }, unhint() {}, point() {}, device() {}, draw() {}, buttons: () => [] });
