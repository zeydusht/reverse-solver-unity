// PM_121: raw App Store shots from the real game (local build with &kaynak=live, so the levels and paintings are live/'s).
// A phone screen of 440 x 956 points at 3x = 1320 x 2868 pixels (6.9" iPhone); Tools/pm121_compose.js puts the title on.
// supabase.co is blocked: nothing is written. The player is "Oyuncu" with 5000 coins (debug flags, memory only; the
// page's debug timing panel is hidden).
// usage: node Tools/pm121_shots.js <out dir> <steps.json> [--local Builds/publish/br | --url https://…] [--port 9384]
//   steps.json: [{ "name": "tr_1", "q": "&lang=tr&lv=1", "wait": 6000, "taps": [[x, y, waitAfterMs], …],
//                  "drag": [x0, y0, x1, y1, ms], "shotAt": "end" }]
const fs = require('fs'), path = require('path'), http = require('http'), os = require('os'), { spawn } = require('child_process');
const args = process.argv.slice(2);
const opt = (n, d) => { const i = args.indexOf('--' + n); return i >= 0 ? args[i + 1] : d; };
const outDir = path.resolve(args[0]), steps = JSON.parse(fs.readFileSync(args[1], 'utf8'));
const ROOT = path.resolve(__dirname, '..'), W = +opt('w', 440), H = +opt('h', 956), PORT = +opt('port', 9384);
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
  let base = opt('url'), server;
  if (!base) { server = await serve(path.resolve(ROOT, opt('local', 'Builds/publish/br'))); base = `http://127.0.0.1:${server.address().port}`; }
  base = base.replace(/\/$/, '');
  const profile = fs.mkdtempSync(path.join(os.tmpdir(), 'rs-store-'));
  const chrome = spawn(CHROME, ['--headless=new', '--mute-audio', `--remote-debugging-port=${PORT}`, '--use-angle=d3d11', '--enable-gpu', '--ignore-gpu-blocklist',
    `--user-data-dir=${profile}`, '--no-first-run', '--autoplay-policy=no-user-gesture-required', 'about:blank'], { stdio: 'ignore' });
  let target;
  for (let i = 0; i < 60 && !target; i++) { await sleep(250); try { target = await (await fetch(`http://127.0.0.1:${PORT}/json/new?about:blank`, { method: 'PUT' })).json(); } catch { } }
  const ws = new WebSocket(target.webSocketDebuggerUrl);
  await new Promise(r => ws.addEventListener('open', r));
  let id = 0; const pend = new Map(), logs = [];
  const cdp = (method, params = {}) => new Promise(r => { const i = ++id; pend.set(i, r); ws.send(JSON.stringify({ id: i, method, params })); });
  ws.addEventListener('message', e => {
    const m = JSON.parse(e.data);
    if (m.id && pend.has(m.id)) { pend.get(m.id)(m); pend.delete(m.id); }
    if (m.method === 'Runtime.consoleAPICalled') logs.push(m.params.args.map(a => a.value).join(' '));
  });
  const ev = async x => (await cdp('Runtime.evaluate', { expression: x, returnByValue: true })).result?.result?.value;
  const shot = async f => fs.writeFileSync(path.join(outDir, f), Buffer.from((await cdp('Page.captureScreenshot', { format: 'png' })).result.data, 'base64'));
  await cdp('Runtime.enable'); await cdp('Page.enable'); await cdp('Network.enable');
  await cdp('Network.setBlockedURLs', { urls: ['*supabase.co*'].concat(args.includes('--nolive') ? ['*github.io/*live/*'] : []) });
  await cdp('Emulation.setDeviceMetricsOverride', { width: W, height: H, deviceScaleFactor: +opt('dpr', 3), mobile: true });
  await cdp('Emulation.setTouchEmulationEnabled', { enabled: true, maxTouchPoints: 5 });
  const mouse = async (type, x, y) => cdp('Input.dispatchMouseEvent', { type, x, y, button: 'left', buttons: type === 'mouseReleased' ? 0 : 1, clickCount: 1 });
  const tap = async (x, y) => { await mouse('mousePressed', x, y); await sleep(60); await mouse('mouseReleased', x, y); };
  for (const s of steps) {
    // --bare: the link as a player opens it (PM_122: magaza/'s own defaults), q only
    const url = args.includes('--bare') ? `${base}/?${s.q.replace(/^&/, '')}` : `${base}/?kaynak=live&debug=1&player=Oyuncu&coin=5000${s.q}`;
    await cdp('Page.navigate', { url });
    for (let i = 0; i < 180; i++) { await sleep(500); if (await ev(`!!(window.LT && LT.end)`)) break; }
    await ev(`(function(){ var t=document.getElementById('timing'); if(t) t.style.display='none'; var s=document.createElement('style'); s.textContent='#timing{display:none!important}'; document.head.appendChild(s); return 1; })()`);
    await sleep(s.wait ?? 6000);
    for (const [x, y, after] of s.taps || []) { await tap(x, y); await sleep(after ?? 1200); }
    if (s.drag) {
      const [x0, y0, x1, y1, ms] = s.drag, n = 12;
      const touch = (type, x, y) => cdp('Input.dispatchTouchEvent', { type, touchPoints: type === 'touchEnd' ? [] : [{ x, y }] });
      await touch('touchStart', x0, y0);
      for (let k = 1; k <= n; k++) { await touch('touchMove', x0 + (x1 - x0) * k / n, y0 + (y1 - y0) * k / n); await sleep((ms ?? 240) / n); }
      if (s.shotMidDrag) { await sleep(s.shotMidDrag); await shot(s.name + '.png'); }
      await touch('touchEnd', x1, y1);
      if (s.shotMidDrag) { console.log(`[shots] ${s.name} (mid drag)`); continue; }
    }
    if (s.after) await sleep(s.after);
    await shot(s.name + '.png');
    const live = logs.filter(l => /\[live\]/.test(l)).slice(-1)[0] || '';
    console.log(`[shots] ${s.name}: ${live.slice(0, 120)}`);
  }
  fs.writeFileSync(path.join(outDir, 'console.txt'), logs.join('\n'));
  ws.close(); try { chrome.kill(); } catch { } if (server) server.close(); await sleep(500); try { fs.rmSync(profile, { recursive: true, force: true }); } catch { }
  process.exit(0);
})().catch(e => { console.error(e); process.exit(1); });
