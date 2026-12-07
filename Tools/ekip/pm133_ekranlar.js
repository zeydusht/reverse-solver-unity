// PM_133 §5.1, §6.4, §6.2-6.3: close-ups at 3x on a local build (390 x 844 pt, touch, iPhone's user agent):
//   zincir/<tag>_<lv>_<n>.png   each chained pair of levels 7, 30, 12 (no lesson: &ders=0), cropped at 3x
//   cubuk/<icon>.png            the win screen's chest bar (level 3: 3 of 5), &sandikikon=firca|yildiz, at 3x
//   sandik/f*.jpg + times.json  level 5's chest (&kazan=1... &sandik=1): three taps, the reward moment, a tap
//   olcum.json                  the rectangles seen
// usage: node Tools/ekip/pm133_ekranlar.js --local Builds/publish/br --out docs/qa/ekip/PM_133/ekran --tag sonra [--only zincir]
const fs = require('fs'), path = require('path'), http = require('http'), os = require('os'), { spawn } = require('child_process');
const args = process.argv.slice(2);
const opt = (n, d) => { const i = args.indexOf('--' + n); return i >= 0 ? args[i + 1] : d; };
const ROOT = path.resolve(__dirname, '..', '..');
const OUT = path.resolve(ROOT, opt('out', 'docs/qa/ekip/PM_133/ekran'));
const TAG = opt('tag', 'sonra'), ONLY = opt('only', '');
const W = 390, H = 844, DPR = 3, PORT = +opt('port', 9533);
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

async function page() {
  const target = await (await fetch(`http://127.0.0.1:${PORT}/json/new?about:blank`, { method: 'PUT' })).json();
  const ws = new WebSocket(target.webSocketDebuggerUrl);
  await new Promise(r => ws.addEventListener('open', r));
  let id = 0; const pend = new Map();
  const p = { state: null, sink: null };
  p.cdp = (method, params = {}) => new Promise(r => { const i = ++id; pend.set(i, r); ws.send(JSON.stringify({ id: i, method, params })); setTimeout(() => { if (pend.has(i)) { pend.delete(i); r({}); } }, 15000); });
  ws.addEventListener('message', e => {
    const m = JSON.parse(e.data);
    if (m.id && pend.has(m.id)) { pend.get(m.id)(m); pend.delete(m.id); }
    if (m.method === 'Runtime.consoleAPICalled') {
      const line = (m.params.args || []).map(a => a.value ?? '').join(' ');
      if (line.startsWith('[qa] ')) { try { p.state = JSON.parse(line.slice(5)); } catch { } }
    }
    if (m.method === 'Page.screencastFrame') {
      p.cdp('Page.screencastFrameAck', { sessionId: m.params.sessionId });
      if (p.sink) p.sink(m.params.data, m.params.metadata.timestamp);
    }
  });
  await p.cdp('Runtime.enable'); await p.cdp('Page.enable');
  await p.cdp('Network.setBlockedURLs', { urls: ['*supabase.co*'] });
  await p.cdp('Emulation.setUserAgentOverride', { userAgent: UA, platform: 'iPhone' });
  await p.cdp('Emulation.setDeviceMetricsOverride', { width: W, height: H, deviceScaleFactor: DPR, mobile: true });
  await p.cdp('Emulation.setTouchEmulationEnabled', { enabled: true, maxTouchPoints: 5 });
  p.ev = async x => (await p.cdp('Runtime.evaluate', { expression: x, returnByValue: true })).result?.result?.value;
  p.tap = async (x, y) => { await p.cdp('Input.dispatchTouchEvent', { type: 'touchStart', touchPoints: [{ x, y, id: 1 }] }); await sleep(60); await p.cdp('Input.dispatchTouchEvent', { type: 'touchEnd', touchPoints: [] }); };
  p.clip = async (file, x, y, w, h) => {
    x = Math.max(0, x); y = Math.max(0, y); w = Math.min(W - x, w); h = Math.min(H - y, h);
    const r = await p.cdp('Page.captureScreenshot', { format: 'png', clip: { x, y, width: w, height: h, scale: 1 } });
    if (r.result?.data) fs.writeFileSync(file, Buffer.from(r.result.data, 'base64'));
  };
  p.open = async url => {
    p.state = null;
    await p.cdp('Page.navigate', { url });
    for (let i = 0; i < 240; i++) {
      await sleep(500);
      if (await p.ev(`!!document.getElementById('rs-name')`)) await p.ev(`(function(){var i=document.getElementById('rs-name-in');i.value='Test';document.getElementById('rs-name-go').click();return 1})()`);
      if (p.state && (p.state.mode === 'win' || (p.state.mode === 'play' && p.state.board))) break;
    }
    await p.ev(`(function(){var s=document.createElement('style');s.textContent='#timing{display:none!important}';document.head.appendChild(s);return 1})()`);
  };
  p.wait = async (f, ms = 8000) => { const t = Date.now(); while (Date.now() - t < ms) { if (p.state && f(p.state)) return true; await sleep(100); } return false; };
  p.close = async () => { try { await p.cdp('Page.close'); } catch { } try { ws.close(); } catch { } };
  return p;
}

(async () => {
  const site = path.resolve(ROOT, opt('local', 'Builds/publish/br'));
  const server = await serve(site);
  const base = `http://127.0.0.1:${server.address().port}/${opt('path', '')}`;
  const profile = fs.mkdtempSync(path.join(os.tmpdir(), 'rs-133-'));
  const chrome = spawn(CHROME, ['--headless=new', '--mute-audio', `--remote-debugging-port=${PORT}`, '--use-angle=d3d11', '--enable-gpu', '--ignore-gpu-blocklist', `--user-data-dir=${profile}`, '--no-first-run', 'about:blank'], { stdio: 'ignore' });
  for (let i = 0; i < 80; i++) { await sleep(250); try { await fetch(`http://127.0.0.1:${PORT}/json/version`); break; } catch { } }
  const out = { tag: TAG, zincir: [], cubuk: [], sandik: null };
  const q = `?c=qa&test=1&intro=0&qa=1&set=sl100&lang=tr` + opt('ek', '');   // PM_133 EK: --ek "&zincirust=1" (the old chain, for the before frames)
  try {
    // §5.1: each chained pair (a piece of more than one cell), the board with no lesson
    if (!ONLY || ONLY === 'zincir') {
      fs.mkdirSync(path.join(OUT, 'zincir'), { recursive: true });
      for (const lv of [7, 30, 12]) {
        const p = await page();
        await p.open(`${base}${q}&lv=${lv}&ders=0`);
        await p.wait(s => s.mode === 'play' && s.board && s.pc, 15000);
        await sleep(1800);
        const s = p.state; const [bx, by, cell] = s.board;
        let n = 0;
        for (const pc of (s.pc || []).filter(x => x.c && x.c.length > 2)) {
          const xs = [], ys = [];
          for (let k = 0; k < pc.c.length; k += 2) { xs.push(pc.c[k]); ys.push(pc.c[k + 1]); }
          const x0 = bx + (Math.min(...xs) - .15) * cell, y0 = by + (Math.min(...ys) - .15) * cell;
          const x1 = bx + (Math.max(...xs) + 1.15) * cell, y1 = by + (Math.max(...ys) + 1.15) * cell;
          const f = path.join(OUT, 'zincir', `${TAG}_${lv}_${++n}.png`);
          await p.clip(f, x0, y0, x1 - x0, y1 - y0);
          out.zincir.push({ lv, piece: pc.i, cells: pc.c, file: path.relative(ROOT, f), cell });
          if (n >= 2) break;
        }
        await p.close();
      }
    }
    // §6.4: the chest bar, both icons, 3 of 5 (level 3's win screen)
    if (!ONLY || ONLY === 'cubuk') {
      fs.mkdirSync(path.join(OUT, 'cubuk'), { recursive: true });
      for (const icon of ['firca', 'yildiz']) {
        const p = await page();
        await p.open(`${base}${q}&lv=3&kazan=1&sandikikon=${icon}`);
        await p.wait(s => s.win && s.win.bar, 15000);
        await sleep(3200);
        const b = p.state.win && p.state.win.bar;
        if (b) { const f = path.join(OUT, 'cubuk', `${TAG}_${icon}.png`); await p.clip(f, b[0] - 6, b[1] - 6, b[2] + 12, b[3] + 12); out.cubuk.push({ icon, bar: b, file: path.relative(ROOT, f) }); }
        else out.cubuk.push({ icon, hata: 'çubuk yok', state: p.state && p.state.mode });
        await p.close();
      }
    }
    // §6.2-6.3: the chest's three taps and the reward moment, recorded (8-10 fps)
    if (!ONLY || ONLY === 'sandik') {
      const dir = path.join(OUT, 'sandik'); fs.mkdirSync(dir, { recursive: true });
      for (const f of fs.readdirSync(dir)) fs.unlinkSync(path.join(dir, f));
      const p = await page();
      await p.open(`${base}${q}&lv=5&sandik=1`);
      await p.wait(s => s.win, 15000);
      const times = []; let fn = 0;
      p.sink = (data, t) => { fs.writeFileSync(path.join(dir, `f${String(fn++).padStart(5, '0')}.jpg`), Buffer.from(data, 'base64')); times.push(t); };
      await p.cdp('Page.startScreencast', { format: 'jpeg', quality: 80, maxWidth: W * 2, maxHeight: H * 2, everyNthFrame: 1 });
      await sleep(2600);
      const ch = p.state.win && p.state.win.chest;
      const cx = ch ? ch.r[0] + ch.r[2] / 2 : W / 2, cy = ch ? ch.r[1] + ch.r[3] / 2 : H * .46;
      const seen = [];
      for (let i = 0; i < 3; i++) { await p.tap(cx, cy); await sleep(450); seen.push(p.state.win && p.state.win.chest); }
      await sleep(1600); seen.push(p.state.win && p.state.win.chest);
      await p.tap(W / 2, H * .55); await sleep(400); seen.push(p.state.win && p.state.win.chest);
      await sleep(2200); seen.push(p.state.win && p.state.win.chest);
      await p.cdp('Page.stopScreencast'); p.sink = null;
      fs.writeFileSync(path.join(dir, 'times.json'), JSON.stringify(times));
      out.sandik = { chest: ch, seen, frames: fn };
      await p.close();
    }
    // §4: a real blast (level 11 with no lesson): the free pieces leave, the bomb never, until it goes off; recorded
    if (!ONLY || ONLY === 'patlama') {
      const dir = path.join(OUT, 'patlama'); fs.mkdirSync(dir, { recursive: true });
      for (const f of fs.readdirSync(dir)) fs.unlinkSync(path.join(dir, f));
      const p = await page();
      await p.open(`${base}${q}&lv=${opt('bombalv', '11')}&ders=0`);
      await p.wait(s => s.mode === 'play' && s.board && s.pc, 15000);
      await sleep(1500);
      const times = []; let fn = 0, rec = false;
      p.sink = (data, t) => { if (!rec) return; fs.writeFileSync(path.join(dir, `f${String(fn++).padStart(5, '0')}.jpg`), Buffer.from(data, 'base64')); times.push(t); };
      await p.cdp('Page.startScreencast', { format: 'jpeg', quality: 80, maxWidth: W * 2, maxHeight: H * 2, everyNthFrame: 1 });
      const DV = { L: [-1, 0], R: [1, 0], U: [0, -1], D: [0, 1] };
      const drag = async (x, y, d) => {
        const [ux, uy] = DV[d]; const tp = (type, a, b) => p.cdp('Input.dispatchTouchEvent', { type, touchPoints: type === 'touchEnd' ? [] : [{ x: a, y: b, id: 1 }] });
        await tp('touchStart', x, y); for (let i = 1; i <= 6; i++) { await sleep(25); await tp('touchMove', x + ux * 22 * i, y + uy * 22 * i); } await tp('touchEnd');
      };
      let moves = 0;
      for (let k = 0; k < 40 && p.state.mode === 'play'; k++) {
        const s = p.state; const [bx, by, cell] = s.board;
        const fuses = (s.pc || []).filter(x => x.f).map(x => x.f);
        if (fuses.length && Math.min(...fuses) <= 2) rec = true;
        const pc = (s.pc || []).find(x => !x.f && !x.n && x.e && x.e.length);
        if (!pc) break;
        await drag(bx + (pc.c[0] + .5) * cell, by + (pc.c[1] + .5) * cell, pc.e[0]); moves++;
        await sleep(1100);
      }
      rec = true; await sleep(3500);
      await p.cdp('Page.stopScreencast'); p.sink = null;
      fs.writeFileSync(path.join(dir, 'times.json'), JSON.stringify(times));
      out.patlama = { moves, mode: p.state && p.state.mode, frames: fn, blast: p.state && p.state.t133 && p.state.t133.blast };
      await p.close();
    }
  } finally {
    try { chrome.kill(); } catch { }
    server.close();
    await sleep(600); try { fs.rmSync(profile, { recursive: true, force: true }); } catch { }
  }
  fs.mkdirSync(OUT, { recursive: true });
  fs.writeFileSync(path.join(OUT, `olcum_${TAG}.json`), JSON.stringify(out, null, 1));
  console.log('[133]', JSON.stringify({ zincir: out.zincir.length, cubuk: out.cubuk.map(c => c.icon + (c.hata ? ':' + c.hata : '')), patlama: out.patlama, sandik: out.sandik && out.sandik.seen.map(c => c ? `${c.taps}/${c.reward ? 'R' : '-'}/${c.open ? 'O' : '-'}` : '–') }));
})().catch(e => { console.error('[133] HATA', e); process.exit(1); });
