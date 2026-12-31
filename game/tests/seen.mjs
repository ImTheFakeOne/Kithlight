// node game/tests/seen.mjs   Opens the real game, makes a Keeper, starts, walks and looks: is there a picture? Rules can all be right while the world is black, so this one only looks.
import { open } from './shot.mjs';
const z = ms => new Promise(r => setTimeout(r, ms)), g = await open('index.html?debug=1', 1280, 720), p = g.page; let bad = 0;
const look = async what => { const r = await p.evaluate(`(async () => { const c = document.createElement('canvas'), w = c.width = 160, h = c.height = 90, x = c.getContext('2d'), e = KITH.engine; e.render(0); x.drawImage(e.renderer.domElement, 0, 0, w, h); const d = x.getImageData(0, 0, w, h).data, s = new Set(); let sum = 0; for (let i = 0; i < d.length; i += 4) { sum += d[i] + d[i + 1] + d[i + 2]; s.add(d[i] >> 4 << 8 | d[i + 1] >> 4 << 4 | d[i + 2] >> 4); } return { light: Math.round(sum / (w * h * 3)), colours: s.size }; })()`), ok = r.light > 18 && r.colours > 30; if (!ok) bad++; console.log(ok ? 'ok   ' : 'BLACK', what, JSON.stringify(r)); };
const on = () => p.evaluate(`!!document.querySelector('input') && document.querySelector('input').offsetParent !== null`);
try {
  await p.waitForFunction('window.KITH?.mode === "title" && document.getElementById("first").hidden', { timeout: 90000 }); await z(4000); await look('the title');
  for (let i = 0; i < 8 && !(await on()); i++) { await p.keyboard.press('KeyE', { delay: 100 }); await z(5000); }
  await p.evaluate(`document.querySelector('input').focus()`); await p.keyboard.type('Robin', { delay: 200 }); await z(800);
  await p.mouse.move(1140, 650, { steps: 3 }); await z(1000); await p.mouse.down(); await z(400); await p.mouse.up(); for (let i = 0; i < 40 && (await p.evaluate('KITH.mode')) === 'title'; i++) await z(1000);
  await z(4000); if ((await p.evaluate('KITH.mode')) !== 'walk') { bad++; console.log('WRONG the game did not start'); } await look('the first talk');
  for (let i = 0; i < 40 && (await p.evaluate('KITH.busy')); i++) { await p.keyboard.press('KeyE', { delay: 100 }); await z(700); }
  await p.keyboard.down('KeyW'); await z(5000); await p.keyboard.up('KeyW'); await look('a walk'); await p.evaluate('KITH.save.hour = 22; KITH.engine.setTime(22)'); await z(2500); await look('the night'); await p.screenshot({ path: '/tmp/seen.png' });
} catch (e) { bad++; console.log('WRONG', e.message.slice(0, 200)); } finally { await g.close(); }
console.log(bad ? `${bad} wrong` : 'all seen'); process.exit(bad ? 1 : 0);
