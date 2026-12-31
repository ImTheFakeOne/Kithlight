// Serves game/ on this computer for looking at it. three.js comes from the local copy, so no network is needed.
import http from 'node:http'; import fs from 'node:fs'; import path from 'node:path'; import { fileURLToPath } from 'node:url';
const root = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '..'), three = process.env.THREE_DIR || '/home/claude/lib/node_modules/three';
const types = { '.html': 'text/html', '.js': 'text/javascript', '.mjs': 'text/javascript', '.json': 'application/json', '.png': 'image/png', '.css': 'text/css' };
export function serve(port = 0) {
  return new Promise(done => { const s = http.createServer((q, r) => {
    const u = decodeURIComponent(new URL(q.url, 'http://x').pathname); let f = u.startsWith('/three/') ? path.join(three, u.slice(7)) : path.join(root, u === '/' ? 'index.html' : u);
    if (!f.startsWith(root) && !f.startsWith(three)) { r.writeHead(403).end(); return; }
    fs.readFile(f, (e, b) => { if (e) { r.writeHead(404).end(); return; } if (f.endsWith('.html')) b = Buffer.from(b.toString().replace(/https:\/\/cdn\.jsdelivr\.net\/npm\/three@[\d.]+\//g, '/three/')); r.writeHead(200, { 'content-type': types[path.extname(f)] || 'application/octet-stream', 'cache-control': 'no-store' }); r.end(b); });
  }).listen(port, '127.0.0.1', () => done({ port: s.address().port, close: () => s.close() })); });
}
if (process.argv[1] === fileURLToPath(import.meta.url)) serve(+process.argv[2] || 8080).then(s => console.log('http://127.0.0.1:' + s.port));
