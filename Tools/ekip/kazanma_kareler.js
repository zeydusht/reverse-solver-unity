// PM_130 §3, §4: the win screen's frames on a local web build (390 x 844 pt, 3x, touch, iPhone's user agent).
//   jigo/kural1..6.png   level 12's preview with &jigotest=N (the rule's line with "(example)")
//   jigo/balonsuz.png    level 14's preview: no balloon
//   kazanma/12_t*.png    level 12 (the hammer's unlock line under the chest bar), at 1.5 / 2.1 / 3.4 s
//   kazanma/12_jigo.png  level 12 with Jigo's line too (the fullest screen)
//   kazanma/13.png       level 13 (no unlock)
//   kazanma.json         the rectangles (QA, layout points) and the checks: the line 8 pt under the bar, over Next
// usage: node Tools/ekip/kazanma_kareler.js --out docs/art/pm130 [--local Builds/publish/br] [--port 9395]
const fs = require('fs'), path = require('path'), http = require('http'), os = require('os'), { spawn } = require('child_process');
const args = process.argv.slice(2);
const opt = (n, d) => { const i = args.indexOf('--' + n); return i >= 0 ? args[i + 1] : d; };
const ROOT = path.resolve(__dirname, '..', '..');
const OUT = path.resolve(ROOT, opt('out', 'docs/art/pm130'));
const W = 390, H = 844, DPR = 3, PORT = +opt('port', 9395);
const CHROME = 'C:/Program Files/Google/Chrome/Application/chrome.exe';
const UA = 'Mozilla/5.0 (iPhone; CPU iPhone OS 18_1 like Mac OS X) AppleWebKit/605.1.15 (KHTML, like Gecko) Version/18.1 Mobile/15E148 Safari/604.1';
const sleep = ms => new Promise(r => setTimeout(r, ms));

function serve(root) {
  const types = { '.html': 'text/html', '.js': 'application/javascript', '.json': 'application/json', '.wasm': 'application/wasm', '.png': 'image/png', '.jpg': 'image/jpeg', '.css': 'text/css' };
  const server = http.createServer((req, res) => {
    let f = path.resolve(root, '.' + decodeURIComponent(new URL(req.url, 'http://x').pathname));
    if (!f.startsWith(root)) { res.writeHead(403); return res.end(); }
    if (fs.existsSync(f) && fs.statSync(f).isDirectory()) f = path.join(f, 'index.html');
    fs.stat(f, (err, s) => {
      if (err) { res.writeHead(404); return res.end(); }
      res.writeHead(200, { 'Content-Type': types[path.extname(f)] || 'application/octet-stream', 'Content-Length': s.size });
      fs.createReadStream(f).pipe(res);
    });
  });
  return new Promise(r => server.listen(0, '127.0.0.1', () => r(server)));
}

async function page(port) {
  const target = await (await fetch(`http://127.0.0.1:${port}/json/new?about:blank`, { method: 'PUT' })).json();
  const ws = new WebSocket(target.webSocketDebuggerUrl);
  await new Promise(r => ws.addEventListener('open', r));
  let id = 0; const pend = new Map();
  const p = { state: null };
  p.cdp = (method, params = {}) => new Promise(r => { const i = ++id; pend.set(i, r); ws.send(JSON.stringify({ id: i, method, params })); setTimeout(() => { if (pend.has(i)) { pend.delete(i); r({}); } }, 15000); });
  ws.addEventListener('message', e => {
    const m = JSON.parse(e.data);
    if (m.id && pend.has(m.id)) { pend.get(m.id)(m); pend.delete(m.id); }
    if (m.method === 'Runtime.consoleAPICalled') {
      const line = (m.params.args || []).map(a => a.value ?? '').join(' ');
      if (line.startsWith('[qa] ')) { try { p.state = JSON.parse(line.slice(5)); } catch { } }
    }
  });
  await p.cdp('Runtime.enable'); await p.cdp('Page.enable');
  await p.cdp('Network.setBlockedURLs', { urls: ['*supabase.co*', '*googlesyndication*', '*doubleclick*'] });
  await p.cdp('Emulation.setUserAgentOverride', { userAgent: UA, platform: 'iPhone' });
  await p.cdp('Emulation.setDeviceMetricsOverride', { width: W, height: H, deviceScaleFactor: DPR, mobile: true });
  await p.cdp('Emulation.setTouchEmulationEnabled', { enabled: true, maxTouchPoints: 5 });
  p.ev = async x => (await p.cdp('Runtime.evaluate', { expression: x, returnByValue: true })).result?.result?.value;
  p.shot = async file => { const r = await p.cdp('Page.captureScreenshot', { format: 'png', clip: { x: 0, y: 0, width: W, height: H, scale: 1 } }); if (r.result?.data) fs.writeFileSync(file, Buffer.from(r.result.data, 'base64')); };
  p.close = async () => { try { await p.cdp('Page.close'); } catch { } try { ws.close(); } catch { } };
  return p;
}

async function win(port, base, query, shots) {
  const p = await page(port);
  await p.cdp('Page.navigate', { url: `${base}?c=qa&test=1&intro=0&qa=1&set=sl100&lang=tr${query}` });
  let t0 = 0;
  for (let i = 0; i < 240; i++) {
    await sleep(250);
    if (await p.ev(`!!document.getElementById('rs-name')`)) await p.ev(`(function(){var i=document.getElementById('rs-name-in');i.value='Test';document.getElementById('rs-name-go').click();return 1})()`);
    if (p.state && p.state.mode === 'win') { t0 = Date.now(); break; }
  }
  await p.ev(`(function(){var s=document.createElement('style');s.textContent='#timing{display:none!important}';document.head.appendChild(s);return 1})()`);
  const got = [];
  if (!t0) { await p.close(); return { query, error: 'kazanma ekranı açılmadı' }; }
  for (const [at, file] of shots) {
    const wait = at * 1000 - (Date.now() - t0); if (wait > 0) await sleep(wait);
    await p.shot(file); got.push({ t: at, file: path.relative(OUT, file).replace(/\\/g, '/'), win: p.state && p.state.win ? p.state.win : null });
  }
  await p.close();
  return { query, shots: got };
}

(async () => {
  fs.mkdirSync(path.join(OUT, 'jigo'), { recursive: true }); fs.mkdirSync(path.join(OUT, 'kazanma'), { recursive: true });
  const site = path.resolve(ROOT, opt('local', 'Builds/publish/br'));
  const server = await serve(site);
  const base = `http://127.0.0.1:${server.address().port}/`;
  const profile = fs.mkdtempSync(path.join(os.tmpdir(), 'rs-kazan-'));
  const chrome = spawn(CHROME, ['--headless=new', '--mute-audio', `--remote-debugging-port=${PORT}`, '--use-angle=d3d11', '--enable-gpu', '--ignore-gpu-blocklist', `--user-data-dir=${profile}`, '--no-first-run', 'about:blank'], { stdio: 'ignore' });
  for (let i = 0; i < 80; i++) { await sleep(250); try { await fetch(`http://127.0.0.1:${PORT}/json/version`); break; } catch { } }
  const runs = [];
  try {
    for (let n = 1; n <= 6; n++) runs.push(await win(PORT, base, `&lv=12&kazan=1&jigotest=${n}`, [[3.4, path.join(OUT, 'jigo', `kural${n}.png`)]]));
    runs.push(await win(PORT, base, `&lv=14&kazan=1`, [[3.4, path.join(OUT, 'jigo', 'balonsuz.png')]]));
    runs.push(await win(PORT, base, `&lv=12&kazan=1`, [[1.5, path.join(OUT, 'kazanma', '12_t1.5.png')], [2.1, path.join(OUT, 'kazanma', '12_t2.1.png')], [3.4, path.join(OUT, 'kazanma', '12_t3.4.png')]]));
    runs.push(await win(PORT, base, `&lv=12&kazan=1&jigotest=1`, [[1.6, path.join(OUT, 'kazanma', '12_jigo_t1.6.png')], [3.4, path.join(OUT, 'kazanma', '12_jigo.png')]]));
    runs.push(await win(PORT, base, `&lv=13&kazan=1`, [[3.4, path.join(OUT, 'kazanma', '13.png')]]));
  } finally {
    try { chrome.kill(); } catch { } await sleep(600); try { fs.rmSync(profile, { recursive: true, force: true }); } catch { }
    server.close();
  }
  // the checks: the unlock line's top 8 pt under the chest bar, its foot over Next
  const checks = [];
  for (const r of runs) for (const s of r.shots || []) {
    const w = s.win; if (!w || !w.u) continue;
    const gap = +(w.u[1] - (w.bar[1] + w.bar[3])).toFixed(1), room = +(w.next[1] - (w.u[1] + w.u[3])).toFixed(1);
    checks.push({ query: r.query, t: s.t, bar_alti_bosluk: gap, next_ustu_bosluk: room, ok: Math.abs(gap - 8) <= 1.5 && room >= 0 });
  }
  fs.writeFileSync(path.join(OUT, 'kazanma.json'), JSON.stringify({ runs, checks }, null, 1));
  for (const r of runs) console.log(`[kazanma] ${r.query}: ${r.error || r.shots.map(s => `${s.t}s ${s.win ? (s.win.rule ? 'kural ' + s.win.rule : 'balon yok') + (s.win.u ? ' +açılış' : '') : '-'}`).join(', ')}`);
  for (const c of checks) console.log(`[kazanma] ${c.query} ${c.t}s: bar altı ${c.bar_alti_bosluk} pt, Next üstü ${c.next_ustu_bosluk} pt ${c.ok ? 'OK' : 'KALDI'}`);
})().catch(e => { console.error('[kazanma] HATA', e); process.exit(1); });
