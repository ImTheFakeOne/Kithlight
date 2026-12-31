// node tests/ui-check.mjs [page ...]   Opens every page of the interface at every size and looks for words that are cut off, that leave their box or lie over each other, and for buttons too small for a finger.
import { open } from './shot.mjs';
const only = process.argv.slice(2), SIZES = [['1920x1080', 1920, 1080, 'keys'], ['3440x1440', 3440, 1440, 'keys'], ['1280x720', 1280, 720, 'mouse'], ['1366x768', 1366, 768, 'pad'], ['844x390 phone', 844, 390, 'touch'], ['667x375 phone', 667, 375, 'touch'], ['1920x1080 bigger text', 1920, 1080, 'keys', '&big=1'], ['844x390 bigger text', 844, 390, 'touch', '&big=1']];
let bad = 0; for (const [name, w, h, kind, more = ''] of SIZES) {
  const g = await open(`tests/ui.html?hold=1&kind=${kind}${more}`, w, h); await g.page.waitForFunction('window.UI?.ready', { timeout: 60000 }); const found = await g.page.evaluate(async only => {
    const { ui, show, pages, step } = UI, kit = ui.kit, out = []; step(3); await new Promise(r => setTimeout(r, 400)); const hit = (a, b, m = 0) => a.x + m < b.x + b.w && b.x + m < a.x + a.w && a.y + m < b.y + b.h && b.y + m < a.y + a.h;
    for (const p of pages) {
      if (only.length && !only.includes(p)) continue; show(p); step(40); await new Promise(r => setTimeout(r, 30)); step(60); kit.watch = []; step(1); const seen = kit.watch; kit.watch = null; const say = t => { if (!out.some(o => o[0] === p && o[1] === t)) out.push([p, t]); }, texts = seen.filter(e => e.kind === 'text' && e.s.trim() && e.w), screen = { x: 0, y: 0, w: kit.W, h: kit.H }, long = /long|lost/.test(p);
      const inSight = e => !e.clip || hit(e, e.clip); seen.forEach((e, i) => { e.i = i; });
      for (const t of texts) {
        if (!inSight(t)) continue; if (t.x < 0 || t.y < 0 || t.x + t.w > screen.w || t.y + t.h > screen.h) say(`leaves the screen: "${t.s}"`); if (t.clip && (t.x < t.clip.x - 1 || t.x + t.w > t.clip.x + t.clip.w + 1)) say(`cut at the side: "${t.s}"`); if (t.cut && !long) say(`shortened: "${t.s}"`); else if (t.cut && /^.{0,5}…$/.test(t.s)) say(`nearly nothing left: "${t.s}"`);
        const box = seen.filter(e => e.kind === 'panel' && e.i < t.i && e.layer === t.layer && (!e.clip || hit(t, e.clip)) && t.x + 1 >= e.x && t.x < e.x + e.w && t.y + t.h / 2 > e.y && t.y + t.h / 2 < e.y + e.h).at(-1); if (box && (t.x + t.w > box.x + box.w - 1 || t.y < box.y || t.y + t.h > box.y + box.h)) say(`leaves its ${box.style}: "${t.s}" by ${Math.max(t.x + t.w - box.x - box.w + 1, box.y - t.y, t.y + t.h - box.y - box.h)}`);
      }
      for (let i = 0; i < texts.length; i++) for (let j = i + 1; j < texts.length; j++) { const a = texts[i], b = texts[j]; if (a.layer !== b.layer || !inSight(a) || !inSight(b) || !hit(a, b, 1) || a.s === b.s && a.x === b.x) continue; if (seen.some(e => e.kind === 'panel' && e.i > a.i && e.i < b.i && hit(e, a) && hit(e, b) && !(a.clip && !b.clip))) continue; say(`"${a.s}" lies over "${b.s}"`); }
      const layer = ui.open.size ? seen.at(-1)?.layer : null, areas = seen.filter(e => e.kind === 'area' && e.nav && inSight(e)); if (kit.kind === 'touch') for (const a of areas) { if (a.w < kit.touch - 4 || a.h < kit.touch - 4) { const near = areas.filter(b => b !== a && b.layer === a.layer && Math.hypot((b.x + b.w / 2) - (a.x + a.w / 2), (b.y + b.h / 2) - (a.y + a.h / 2)) < kit.touch - 12); if (near.length || a.h < 20) say(`small for a finger: ${a.id} ${Math.round(a.w)}x${Math.round(a.h)}`); } }
      for (const a of areas) if (a.x < -1 || a.x + a.w > kit.W + 1 || !a.clip && (a.y < -1 || a.y + a.h > kit.H + 1)) say(`button leaves the screen: ${a.id}`);
      if (ui.open.size && areas.filter(a => a.layer === ui.open.keys().next().value).length && kit.focused === null) say('nothing has the focus');
    } return out;
  }, only); const errors = g.log.filter(l => /ERROR|error:/.test(l) && !/404/.test(l)); console.log(`${name}: ${found.length ? '' : 'nothing wrong'}`); for (const [p, t] of found) console.log(`   ${p}: ${t}`); for (const e of errors) console.log('   ' + e); bad += found.length + errors.length; await g.close();
}
console.log(bad ? `${bad} to look at` : 'all well'); process.exit(bad ? 1 : 0);
