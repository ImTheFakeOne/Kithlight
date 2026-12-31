// node tests/shot.mjs <page, e.g. tests/look.html?x=1> <out.png> [width height] [wait ms] [script to run in the page before the picture]
import { createRequire } from 'node:module'; import { serve } from './serve.mjs';
const require = createRequire(process.env.LIB_DIR || '/home/claude/lib/'); const puppeteer = require('puppeteer-core');
export async function open(page, w = 1920, h = 1080) {
  const s = await serve(), b = await puppeteer.launch({ executablePath: '/usr/bin/google-chrome', args: ['--no-sandbox', '--use-angle=swiftshader', '--enable-unsafe-swiftshader', '--ignore-gpu-blocklist', '--mute-audio'], defaultViewport: { width: w, height: h }, protocolTimeout: 900000 });
  const p = await b.newPage(), log = []; p.on('console', m => log.push(m.type() + ': ' + m.text())); p.on('pageerror', e => log.push('ERROR: ' + e.message)); p.on('requestfailed', r => log.push('FAILED: ' + r.url()));
  p.on('response', r => { if (r.status() >= 400) log.push(r.status() + ': ' + r.url()); }); await p.goto(`http://127.0.0.1:${s.port}/${page}`, { waitUntil: 'load' });
  return { page: p, log, close: async () => { await b.close(); s.close(); } };
}
if (process.argv[1].endsWith('shot.mjs')) { const [, , page, out, w, h, wait, js] = process.argv; const g = await open(page, +w || 1920, +h || 1080); await new Promise(r => setTimeout(r, +wait || 3000)); if (js) console.log(await g.page.evaluate(js)); await g.page.screenshot({ path: out }); if (g.log.length) console.log(g.log.slice(0, 20).join('\n')); await g.close(); }
