// The interface: which pages are open, what is on screen while walking, notices and hints. No game rules in here: pages get plain data and send back what was chosen.
//   const ui = createUI(engine, { base: '', atlas, keeper: from play/keeper-look.js, or none to open its own, key: n => 'E', sound: (name, who) => {} }); await ui.ready
//   ui.show(page, data, act)   opens a page, or gives an open one new data; it keeps its place. act({ do: ... })
//   ui.hide(page)   ui.hud(data|null)   ui.note({ kind, title, text })   ui.hint(id, text, { x, y }?)   ui.unhint(id)
//   ui.teach(game, dt)   hints at the first time something matters, see lessons.js
//   ui.press(name)   ui.point(kind, x, y, dy)   ui.device(kind)   ui.key(event) while ui.typing   ui.buttons()   ui.draw(dt)
import { createKit } from './kit.js';
import { createField } from './field.js';
import { createWardrobe } from './wardrobe.js';
import { openKeeper } from '../play/keeper-look.js';
import { hud, touchButtons } from './hud.js';
import { talk, ask, card, hour } from './talk.js';
import { title } from './title.js';
import { maker } from './maker.js';
import { menu } from './satchel.js';
import { shop, den, learn } from './trade.js';
import { createTeacher } from './lessons.js';

const PAGES = { talk, ask, card, hour, title, maker, menu, shop, den, learn };
export function createUI(engine, { base = '', atlas = null, keeper = null, key = n => n, sound = () => {}, kit = null } = {}) {
  kit ??= createKit(engine, { base, key, sound }); const open = new Map(), notes = []; let onScreen = null, hint = null;
  const ui = {
    kit, engine, base, sound, open, notes, state: {}, field: createField(engine, kit), wardrobe: null, settings: {},
    ready: kit.ready.then(async () => { if (atlas) kit.setAtlas(atlas); ui.wardrobe = createWardrobe(kit, keeper ?? await openKeeper(kit.atlas, base)); return ui; }),
    /** Opens a page, or gives an open one new data. Its place, its focus and its scrolling stay. */
    show(page, data, act = () => {}) { if (!PAGES[page]) throw new Error('no page called ' + page); const w = open.get(page); if (w) { w.fresh = true; w.data = data; w.act = act; if (data?.say) ui.say(data.say); } else open.set(page, { page, data, act, state: {}, age: 0, fresh: true }); if (data?.settings) ui.settings = data.settings; },
    hide(page) { if (open.delete(page)) { kit.forget(page); ui.field.close(); } },
    hud(d) { onScreen = d; }, get hudData() { return onScreen; },
    note(n) { notes.push({ ...n, age: 0 }); if (notes.length > 5) notes.shift(); },
    /** Portraits and icons before they are needed, and whether one is here. */
    want: names => kit.want(names), has: name => kit.here(name),
    /** One learning hint. It stays until unhint(id), or about twelve seconds. at: the thing it's about, in small-picture pixels, or none. */
    hint(id, text, at = null) { if (hint?.id === id) { hint.at = at; hint.text = text; return; } hint = { id, text, at, age: 0 }; sound('Hint'); }, unhint(id) { if (hint && (!id || hint.id === id)) hint = null; }, get hinting() { return hint?.id ?? null; },
    /** A few words at the foot of the open page. */
    say(text) { ui.state.said = { text, age: 0 }; },
    press(n) { if (!ui.typing) kit.press(n); }, point(kind, x, y, dy) { kit.point(kind, x, y, dy); }, device(d) { kit.device(d); }, get typing() { return ui.field.typing; }, key(e) { ui.field.key(e); }, buttons: () => touchButtons(kit),
    draw(dt = 1 / 60) {
      const e = engine.size, px = e.scale / (globalThis.devicePixelRatio || 1); kit.level = ui.settings.big ? 2 : px < 1.5 ? 1 : 0; kit.begin(dt); ui.field.begin(); const pages = [...open.values()], quiet = pages.some(w => w.page !== 'talk'); if (hint && !quiet) { hint.age += kit.dt; if (hint.age > 12) hint = null; } if (ui.state.said && (ui.state.said.age += kit.dt) > 5) ui.state.said = null;
      hud(kit, ui, quiet ? { dark: onScreen?.dark } : onScreen ?? {}, quiet || pages.length ? null : hint); const full = pages.findLastIndex(w => ['maker', 'card', 'hour'].includes(w.page)); for (const [i, w] of pages.entries()) { w.age += kit.dt; if (i < full) continue; kit.layer(w.page); PAGES[w.page](kit, w, ui); w.fresh = false; } ui.field.end(); kit.end();
    },
  };
  ui.teach = createTeacher(ui); return ui;
}
