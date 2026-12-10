// PM_139 §2: the first frame of every chained level of sl100 (390 x 844, as the player sees it), one board crop a level,
// and a pano of them all with the level's number under each.
//   node Tools/ekip/zincir_pano139.js --local Builds/publish/br --out docs/art/pm139/zincir [--lv 10,39] [--ek "&x=1"] [--pano docs/art/pm139/zincir_panosu.png] [--tam 1]
// Files: <out>/lvNN.png (the board and its frame, 2x), with --tam 1 also <out>/lvNN_tam.jpg (the whole screen).
const fs = require('fs'), path = require('path'), http = require('http'), os = require('os'), { spawn, spawnSync } = require('child_process');
const args = process.argv.slice(2);
const opt = (n, d) => { const i = args.indexOf('--' + n); return i >= 0 ? args[i + 1] : d; };
const ROOT = path.resolve(__dirname, '..', '..');
const OUT = path.resolve(ROOT, opt('out', 'docs/art/pm139/zincir'));
const W = 390, H = +opt('boy', 844), DPR = 2, PORT = +opt('port', 9539), PAR = +opt('paralel', 2);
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
  const p = { state: null };
  p.cdp = (method, params = {}) => new Promise(r => { const i = ++id; pend.set(i, r); ws.send(JSON.stringify({ id: i, method, params })); setTimeout(() => { if (pend.has(i)) { pend.delete(i); r({}); } }, 20000); });
  ws.addEventListener('message', e => {
    const m = JSON.parse(e.data);
    if (m.id && pend.has(m.id)) { pend.get(m.id)(m); pend.delete(m.id); }
    if (m.method === 'Runtime.consoleAPICalled') {
      const line = (m.params.args || []).map(a => a.value ?? '').join(' ');
      if (line.startsWith('[qa] ')) { try { p.state = JSON.parse(line.slice(5)); } catch { } }
    }
  });
  await p.cdp('Runtime.enable'); await p.cdp('Page.enable');
  await p.cdp('Network.setBlockedURLs', { urls: ['*supabase.co*'] });
  await p.cdp('Emulation.setUserAgentOverride', { userAgent: UA, platform: 'iPhone' });
  await p.cdp('Emulation.setDeviceMetricsOverride', { width: W, height: H, deviceScaleFactor: DPR, mobile: true });
  await p.cdp('Emulation.setTouchEmulationEnabled', { enabled: true, maxTouchPoints: 5 });
  p.ev = async x => (await p.cdp('Runtime.evaluate', { expression: x, returnByValue: true })).result?.result?.value;
  p.shot = async (file, clip, fmt = 'png') => {
    const params = { format: fmt };
    if (fmt === 'jpeg') params.quality = 85;
    if (clip) {
      const x = Math.max(0, clip.x), y = Math.max(0, clip.y);
      params.clip = { x, y, width: Math.min(W - x, clip.w), height: Math.min(H - y, clip.h), scale: 1 };
    }
    const r = await p.cdp('Page.captureScreenshot', params);
    if (r.result?.data) fs.writeFileSync(file, Buffer.from(r.result.data, 'base64'));
    return !!r.result?.data;
  };
  p.open = async url => {
    p.state = null;
    await p.cdp('Page.navigate', { url });
    for (let i = 0; i < 240; i++) {
      await sleep(500);
      if (await p.ev(`!!document.getElementById('rs-name')`)) await p.ev(`(function(){var i=document.getElementById('rs-name-in');i.value='Test';document.getElementById('rs-name-go').click();return 1})()`);
      if (p.state && p.state.mode === 'play' && p.state.board) break;
    }
    await p.ev(`(function(){var s=document.createElement('style');s.textContent='#timing{display:none!important}';document.head.appendChild(s);return 1})()`);
  };
  p.close = async () => { try { await p.cdp('Page.close'); } catch { } try { ws.close(); } catch { } };
  return p;
}

(async () => {
  const set = JSON.parse(fs.readFileSync(path.join(ROOT, 'Assets/_Game/Levels/sl100.json'), 'utf8')).levels;
  const chained = set.filter(l => l.pieces.some(p => p.length > 1)).map(l => l.lv);
  const want = opt('lv') ? opt('lv').split(',').map(Number) : chained;
  fs.mkdirSync(OUT, { recursive: true });
  const site = path.resolve(ROOT, opt('local', 'Builds/publish/br'));
  const server = await serve(site);
  const base = `http://127.0.0.1:${server.address().port}/`;
  const profile = fs.mkdtempSync(path.join(os.tmpdir(), 'rs-139-'));
  const chrome = spawn(CHROME, ['--headless=new', '--mute-audio', `--remote-debugging-port=${PORT}`, '--use-angle=d3d11', '--enable-gpu', '--ignore-gpu-blocklist', `--user-data-dir=${profile}`, '--no-first-run', 'about:blank'], { stdio: 'ignore' });
  for (let i = 0; i < 80; i++) { await sleep(250); try { await fetch(`http://127.0.0.1:${PORT}/json/version`); break; } catch { } }
  const q = `?c=qa&test=1&intro=0&qa=1&set=sl100&lang=tr` + opt('ek', '');
  const done = [];
  const queue = want.slice();
  async function worker() {
    while (queue.length) {
      const lv = queue.shift();
      const p = await page();
      try {
        await p.open(`${base}${q}&lv=${lv}`);
        await sleep(+opt('bekle', 2200));
        let s = p.state;
        for (let k = 0; k < 4 && (!s || !s.board); k++) { await sleep(1500); s = p.state; }   // a slow first load (67 once)
        if (!s || !s.board) { done.push({ lv, hata: 'tahta yok' }); continue; }
        const [bx, by, cell] = s.board;
        const l = set.find(x => x.lv === lv);
        const bw = l.w * cell, bh = l.h * cell, pad = cell * .45;
        const file = path.join(OUT, `lv${String(lv).padStart(2, '0')}.png`);
        await p.shot(file, { x: bx - pad, y: by - pad, w: bw + 2 * pad, h: bh + 2 * pad });
        if (opt('tam')) await p.shot(path.join(OUT, `lv${String(lv).padStart(2, '0')}_tam.jpg`), null, 'jpeg');
        done.push({ lv, file: path.relative(ROOT, file), cell, board: s.board });
        process.stdout.write(`${lv} `);
      } catch (e) { done.push({ lv, hata: String(e) }); }
      finally { await p.close(); }
    }
  }
  try { await Promise.all(Array.from({ length: PAR }, worker)); }
  finally { try { chrome.kill(); } catch { } server.close(); }
  // --ekle 1: the frames already in --out stay (a redo of one level)
  const old = path.join(OUT, 'kareler.json');
  if (opt('ekle') && fs.existsSync(old)) for (const d of JSON.parse(fs.readFileSync(old, 'utf8'))) if (d.file && !done.some(x => x.lv === d.lv)) done.push(d);
  done.sort((a, b) => a.lv - b.lv);
  fs.writeFileSync(path.join(OUT, 'kareler.json'), JSON.stringify(done, null, 1));
  console.log(`\n${done.filter(d => d.file).length}/${want.length} kare, hata: ${done.filter(d => d.hata).map(d => d.lv).join(',') || 'yok'}`);
  const pano = opt('pano');
  if (pano) {
    const r = spawnSync('py', ['-I', path.join(ROOT, 'Tools/ekip/zincir_pano139.py'), OUT, path.resolve(ROOT, pano), opt('baslik', '')], { encoding: 'utf8' });
    console.log((r.stdout || '').trim(), (r.stderr || '').trim().slice(-400));
  }
})();
