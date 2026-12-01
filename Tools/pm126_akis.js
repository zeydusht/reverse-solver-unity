// PM_126: before/after measurements on a web build (headless Chrome with the real GPU, muted), from pm124_dalis.js.
//   --win N          level N played out with its stored solution (sl100.json), pieces dragged off as a player would
//   --frames ms      after the last piece: screencast frames for ms (f*.jpg + times.json: the page clock, s)
//   --tap x,y        a tap (e.g. the chest) at --tapat ms after the last piece
//   --next x,y       then a tap on Next and --nextrec ms of frames (n*.jpg + ntimes.json): the empty board check
//   --ses            the slide's latency: on level --lv (default 2) every solution move dragged and released; for each,
//                    the release (the touch's end, node's clock) to the "[ses] Exit" console line (the page's clock,
//                    the same epoch ms) -> ses.json
//   --query "&..."   added to the link (c=qa&kaynak=live&lang=en&intro=0&seslog=1&test=1 by default)
// usage: node Tools/pm126_akis.js <out dir> [--local Builds/publish/br] [--port 9381] [options above]
const fs = require('fs'), path = require('path'), http = require('http'), os = require('os'), { spawn } = require('child_process');
const args = process.argv.slice(2);
const opt = (n, d) => { const i = args.indexOf('--' + n); return i >= 0 ? args[i + 1] : d; };
const has = n => args.includes('--' + n);
const outDir = path.resolve(args[0]);
const ROOT = path.resolve(__dirname, '..');
const W = 390, H = 844, PORT = +opt('port', 9381);
const CHROME = 'C:/Program Files/Google/Chrome/Application/chrome.exe';
const sleep = ms => new Promise(r => setTimeout(r, ms));

function serve(root) {
  const types = { '.html': 'text/html', '.js': 'application/javascript', '.css': 'text/css', '.json': 'application/json', '.wasm': 'application/wasm', '.png': 'image/png' };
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

(async () => {
  fs.mkdirSync(outDir, { recursive: true });
  for (const f of fs.readdirSync(outDir)) if (/^[fn]\d+\.jpg$/.test(f)) fs.unlinkSync(path.join(outDir, f));
  const server = await serve(path.resolve(ROOT, opt('local', 'Builds/publish/br')));
  const base = `http://127.0.0.1:${server.address().port}`;
  const profile = fs.mkdtempSync(path.join(os.tmpdir(), 'rs-akis-'));
  const chrome = spawn(CHROME, ['--headless=new', '--mute-audio', `--remote-debugging-port=${PORT}`, '--use-angle=d3d11', '--enable-gpu', '--ignore-gpu-blocklist',
    '--autoplay-policy=no-user-gesture-required', `--user-data-dir=${profile}`, '--no-first-run', 'about:blank'], { stdio: 'ignore' });
  const done = async code => { try { chrome.kill(); } catch { } server.close(); await sleep(500); try { fs.rmSync(profile, { recursive: true, force: true }); } catch { } process.exit(code); };
  let target;
  for (let i = 0; i < 60 && !target; i++) { await sleep(250); try { target = await (await fetch(`http://127.0.0.1:${PORT}/json/new?about:blank`, { method: 'PUT' })).json(); } catch { } }
  const ws = new WebSocket(target.webSocketDebuggerUrl);
  await new Promise(r => ws.addEventListener('open', r));
  let id = 0, rec = null, n = 0; const pend = new Map(), logs = [], times = [];
  const cdp = (method, params = {}) => new Promise(r => { const i = ++id; pend.set(i, r); ws.send(JSON.stringify({ id: i, method, params })); });
  ws.addEventListener('message', e => {
    const m = JSON.parse(e.data);
    if (m.id && pend.has(m.id)) { pend.get(m.id)(m); pend.delete(m.id); }
    if (m.method === 'Runtime.consoleAPICalled') {
      const line = (m.params.args || []).map(a => a.value ?? '').join(' ');
      logs.push({ t: m.params.timestamp, line: line.slice(0, 400) });
    }
    if (m.method === 'Page.screencastFrame') {
      cdp('Page.screencastFrameAck', { sessionId: m.params.sessionId });
      if (!rec) return;
      fs.writeFileSync(path.join(outDir, `${rec}${String(n++).padStart(4, '0')}.jpg`), Buffer.from(m.params.data, 'base64'));
      times.push([rec, m.params.metadata.timestamp]);
    }
  });
  const ev = async x => (await cdp('Runtime.evaluate', { expression: x, returnByValue: true })).result?.result?.value;
  const touch = (type, x, y) => cdp('Input.dispatchTouchEvent', { type, touchPoints: type === 'touchEnd' ? [] : [{ x, y, id: 1 }] });
  const tap = async (x, y) => { await touch('touchStart', x, y); await sleep(50); await touch('touchEnd'); };
  await cdp('Runtime.enable'); await cdp('Page.enable'); await cdp('Network.enable');
  await cdp('Network.setBlockedURLs', { urls: ['*supabase.co*'].concat(args.includes('--nolive') ? ['*github.io/*live/*'] : []) });
  await cdp('Emulation.setDeviceMetricsOverride', { width: W, height: H, deviceScaleFactor: 2, mobile: true });
  await cdp('Emulation.setTouchEmulationEnabled', { enabled: true, maxTouchPoints: 5 });
  // the touch's end on the page's own clock (the console's): the latency is measured on one clock
  await cdp('Page.addScriptToEvaluateOnNewDocument', { source: "addEventListener('touchend', () => console.log('[dokunma] bitti'), true);" });
  const lvNo = +(opt('win', opt('lv', 2)));
  const q = `c=qa&kaynak=live&lang=en&intro=0&seslog=1&test=1&lv=${lvNo}${opt('query', '')}`;
  await cdp('Page.navigate', { url: `${base}/?${q}` });
  for (let i = 0; i < 120; i++) { await sleep(500); if (await ev(`!!(window.LT && LT.end)`)) break; }
  await ev(`(function(){var s=document.createElement('style');s.textContent='#timing{display:none!important}';document.head.appendChild(s);return 1})()`);
  await sleep(+opt('wait', 5000));
  const l = JSON.parse(fs.readFileSync(path.join(ROOT, 'Assets/_Game/Levels/sl100.json'), 'utf8')).levels.find(x => x.lv === lvNo);
  const DIR = { L: [-1, 0], R: [1, 0], U: [0, -1], D: [0, 1] };
  const band = 18.2, air = 12;
  let cell = Math.floor(Math.min((W - 2 * Math.min(34, Math.max(24, (W - 44 * l.w) / 2))) / l.w, (H - 262) / l.h, 78));
  cell = Math.min(cell, Math.floor((W - 2 * (band + air)) / l.w));
  const top = Math.max(H * .19 + 9, 168), bottom = H - H * .086 - 15.5, margin = Math.max(band, cell * .25) + air;
  if (l.h * cell + 2 * margin > bottom - top) cell = Math.floor(Math.min(cell, (bottom - top - 2 * margin) / l.h));
  const px = (W - l.w * cell) / 2, py = (top + bottom - l.h * cell) / 2;
  const releases = [];
  const drag = async (x, y, dx, dy, ms) => {
    await touch('touchStart', x, y); await sleep(40);
    const k = Math.max(3, Math.round(ms / 16));
    for (let i = 1; i <= k; i++) { await touch('touchMove', x + dx * i / k, y + dy * i / k); await sleep(16); }
    await touch('touchEnd'); releases.push(Date.now()); await sleep(+opt('gap', 900));
  };
  // a slide that leaves: the finger moves a cell and a half towards the edge, quick (a flick), and lets go
  for (const m of has('nowin') ? [] : l.solution) {
    const c = l.pieces[m.piece][0], [ux, uy] = DIR[m.dir];
    const x0 = px + (c[0] + .5) * cell, y0 = py + (c[1] + .5) * cell;
    const room = has('ses') ? cell * 1.5 : (ux < 0 ? x0 - 1 : ux > 0 ? W - 1 - x0 : uy < 0 ? y0 - 1 : H - 1 - y0);
    await drag(x0, y0, ux * room, uy * room, has('ses') ? 90 : 160);
  }
  const won = Date.now();
  if (has('ses'))
  {
    const exits = logs.filter(x => /^\[ses\] Exit /.test(x.line)).map(x => x.t);
    const ends = logs.filter(x => /^\[dokunma\] bitti/.test(x.line)).map(x => x.t);
    const pairs = ends.map(r => { const e = exits.find(t => t >= r - 5 && t < r + 1500); return e ? +(e - r).toFixed(1) : null; });
    const ok = pairs.filter(x => x != null);
    const avg = ok.reduce((a, b) => a + b, 0) / Math.max(1, ok.length);
    fs.writeFileSync(path.join(outDir, 'ses.json'), JSON.stringify({ query: q, releases: releases.length, exits: exits.length, latencies_ms: pairs, avg_ms: +avg.toFixed(1),
      min_ms: Math.min(...ok), max_ms: Math.max(...ok) }, null, 1));
    fs.writeFileSync(path.join(outDir, 'log.txt'), logs.filter(x => /^\[(ses|dokunma)\]/.test(x.line)).map(x => x.t.toFixed(1) + ' ' + x.line).join(String.fromCharCode(10)) + String.fromCharCode(10));
    console.log(`[akis126] ses: ${ok.length}/${releases.length} kaydırma, bırakma -> çıkış sesi ort ${avg.toFixed(0)} ms (en az ${Math.min(...ok).toFixed(0)}, en çok ${Math.max(...ok).toFixed(0)})`);
    ws.close(); await done(0); return;
  }
  if (has('frames') || has('tap')) {
    await cdp('Page.startScreencast', { format: 'jpeg', quality: 80, maxWidth: W, maxHeight: H, everyNthFrame: 1 });
    rec = 'f';
    if (has('tap')) { await sleep(+opt('tapat', 1500)); const [x, y] = opt('tap').split(',').map(Number); await tap(x, y); }
    await sleep(Math.max(0, +opt('frames', 6000) - (has('tap') ? +opt('tapat', 1500) : 0)));
    rec = null;
    await cdp('Page.stopScreencast');
  } else await sleep(4500);
  if (has('next')) {
    n = 0;
    await cdp('Page.startScreencast', { format: 'jpeg', quality: 80, maxWidth: W, maxHeight: H, everyNthFrame: 1 });
    rec = 'n'; await sleep(300);
    const [x, y] = opt('next').split(',').map(Number);
    times.push(['tapNext', Date.now() / 1000]);
    await tap(x, y);
    await sleep(+opt('nextrec', 1500));
    rec = null;
    await cdp('Page.stopScreencast');
  }
  fs.writeFileSync(path.join(outDir, 'times.json'), JSON.stringify({ won: won / 1000, times }));
  fs.writeFileSync(path.join(outDir, 'log.txt'), logs.map(x => x.t.toFixed(1) + ' ' + x.line).join('\n') + '\n');
  console.log(`[akis126] level ${lvNo} won; ${times.length} frames`);
  ws.close(); await done(0);
})().catch(e => { console.error(e); process.exit(1); });
