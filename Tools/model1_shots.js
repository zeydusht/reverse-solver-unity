// PM_MODEL_1 (from PM_120's pm120_shots.js): the kor and gen3 previews, any set and cohort (--set kor --cohort kor --levels K049A,K052B).
// PM_120 (from PM_117A's pm117a_shots.js): the gen2 preview on a phone screen (390 x 844 at 3x, real GPU): the menu, then
// the chosen levels opened with the real link (?set=gen2&c=gen2&lang=tr&lv=N), each as it opens (the level's card) and
// after Başla (the board: bombs, locks, walls). supabase.co is blocked, so nothing is written; the rows the game tries
// to send are caught and their cohort printed (a lost level: the timer of --lose N runs out).
// usage: node Tools/pm120_shots.js <out dir> [--local Builds/publish/br | --url https://…/gen2] [--levels 41,50,64,79,99] [--lose 41] [--port 9383]
const fs = require('fs'), path = require('path'), http = require('http'), os = require('os'), { spawn } = require('child_process');
const args = process.argv.slice(2);
const opt = (n, d) => { const i = args.indexOf('--' + n); return i >= 0 ? args[i + 1] : d; };
const outDir = path.resolve(args[0]);
const ROOT = path.resolve(__dirname, '..'), W = 390, H = 844, PORT = +opt('port', 9383);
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
  const profile = fs.mkdtempSync(path.join(os.tmpdir(), 'rs-gen2-'));
  const chrome = spawn(CHROME, ['--headless=new', `--remote-debugging-port=${PORT}`, '--use-angle=d3d11', '--enable-gpu', '--ignore-gpu-blocklist',
    `--user-data-dir=${profile}`, '--no-first-run', '--autoplay-policy=no-user-gesture-required', 'about:blank'], { stdio: 'ignore' });
  let target;
  for (let i = 0; i < 60 && !target; i++) { await sleep(250); try { target = await (await fetch(`http://127.0.0.1:${PORT}/json/new?about:blank`, { method: 'PUT' })).json(); } catch { } }
  const ws = new WebSocket(target.webSocketDebuggerUrl);
  await new Promise(r => ws.addEventListener('open', r));
  let id = 0; const pend = new Map(), logs = [], rows = [];
  const cdp = (method, params = {}) => new Promise(r => { const i = ++id; pend.set(i, r); ws.send(JSON.stringify({ id: i, method, params })); });
  ws.addEventListener('message', e => {
    const m = JSON.parse(e.data);
    if (m.id && pend.has(m.id)) { pend.get(m.id)(m); pend.delete(m.id); }
    if (m.method === 'Runtime.consoleAPICalled') logs.push(m.params.args.map(a => a.value).join(' '));
    if (m.method === 'Network.requestWillBeSent' && /supabase\.co/.test(m.params.request.url))
      rows.push({ url: m.params.request.url.replace(/^.*\/rest\/v1\//, ''), body: m.params.request.postData || '', rid: m.params.requestId, has: m.params.request.hasPostData });
  });
  const ev = async x => (await cdp('Runtime.evaluate', { expression: x, returnByValue: true })).result?.result?.value;
  const shot = async f => fs.writeFileSync(path.join(outDir, f), Buffer.from((await cdp('Page.captureScreenshot', { format: 'png' })).result.data, 'base64'));
  await cdp('Runtime.enable'); await cdp('Page.enable'); await cdp('Network.enable');
  await cdp('Network.setBlockedURLs', { urls: ['*supabase.co*'] });
  await cdp('Emulation.setDeviceMetricsOverride', { width: W, height: H, deviceScaleFactor: +opt('dpr', 3), mobile: true });
  await cdp('Emulation.setTouchEmulationEnabled', { enabled: true, maxTouchPoints: 5 });
  const SET = opt('set', 'gen2'), COH = opt('cohort', SET);
  const link = q => `${base}/?set=${SET}&c=${COH}&lang=tr${q}`;
  const open = async q => {
    await cdp('Page.navigate', { url: link(q) });
    for (let i = 0; i < 180; i++) { await sleep(500); if (await ev(`!!(window.LT && LT.end) || !!document.getElementById('rs-name')`)) break; }
    for (let i = 0; i < 20; i++) {   // the name gate (first visit): a TEST_ name, left out of the analysis
      if (await ev(`(function(){ var i=document.getElementById('rs-name-in'); if(!i) return false; i.value='TEST_${SET.toUpperCase()}'; document.getElementById('rs-name-go').click(); return true; })()`)) { await sleep(1500); break; }
      await sleep(500);
    }
  };
  await open(''); await sleep(6000); await shot('menu.png'); console.log('[gen2] menu');
  const lose = opt('lose', '');
  const set = JSON.parse(fs.readFileSync(path.join(ROOT, 'Assets/_Game/Levels/' + SET + '.json'), 'utf8')).levels;
  const tap = async (x, y) => { for (const type of ['mousePressed', 'mouseReleased']) await cdp('Input.dispatchMouseEvent', { type, x, y, button: 'left', clickCount: 1 }); };
  for (const lv of opt('levels', '41,50').split(',')) {
    await open(`&lv=${lv}`); await sleep(7000);
    await shot(`${SET}_${lv}.png`);
    const live = logs.filter(l => /\[live\] set|\[gen2\]/.test(l)).slice(-1)[0] || '';
    console.log(`[gen2] lv ${lv}: ${live}`);
    await tap(W / 2, 587); await sleep(1500); await tap(W / 2, 587);   // the intro card's Başla
    await sleep(2500); await shot(`${SET}_${lv}_tahta.png`);
    if (String(lv) === lose) {   // let the clock run out: the lost level's row (the clock starts on the first move)
      const l = set.find(x => x.id === lv || String(x.lv) === lv), timer = l.timer;
      const DIR = { L: [-1, 0], R: [1, 0], U: [0, -1], D: [0, 1] };
      let cell = Math.floor(Math.min((W - 2 * Math.min(34, Math.max(24, (W - 44 * l.w) / 2))) / l.w, (H - 262) / l.h, 78));
      cell = Math.min(cell, Math.floor((W - 2 * (18.2 + 12)) / l.w));
      const top = Math.max(H * .19 + 9, 168), bottom = H - H * .086 - 15.5, margin = Math.max(18.2, cell * .25) + 12;
      if (l.h * cell + 2 * margin > bottom - top) cell = Math.floor(Math.min(cell, (bottom - top - 2 * margin) / l.h));
      const px = (W - l.w * cell) / 2, py = (top + bottom - l.h * cell) / 2;
      const m = l.solution[0], c = l.pieces[m.piece][0], [ux, uy] = DIR[m.dir];
      const x0 = px + (c[0] + .5) * cell, y0 = py + (c[1] + .5) * cell;
      const touch = (type, x, y) => cdp('Input.dispatchTouchEvent', { type, touchPoints: type === 'touchEnd' ? [] : [{ x, y, id: 1 }] });
      await touch('touchStart', x0, y0); await sleep(40);
      for (let i = 1; i <= 10; i++) { await touch('touchMove', x0 + ux * cell * 1.5 * i / 10, y0 + uy * cell * 1.5 * i / 10); await sleep(16); }
      await touch('touchEnd'); await sleep(1500); await shot(`${SET}_${lv}_hamle.png`);
      await sleep((timer + 8) * 1000); await shot(`${SET}_${lv}_lost.png`);
    }
  }
  await sleep(2000);
  for (const r of rows) if (!r.body && r.has) { const d = await cdp('Network.getRequestPostData', { requestId: r.rid }); r.body = d.result?.postData || ''; }
  const plays = rows.filter(r => /^plays/.test(r.url) && r.body);
  console.log(`[gen2] rows tried ${rows.length}, plays ${plays.length}`);
  for (const r of plays) {
    const m = r.body.match(/"cohort":"([^"]*)"/), o = r.body.match(/"result":"([^"]*)"/), l = r.body.match(/"level_id":"([^"]*)"/);
    console.log(`[gen2] plays row: level ${l ? l[1] : '?'} result ${o ? o[1] : '?'} cohort ${m ? m[1] : '?'}`);
  }
  const cohorts = [...new Set(rows.map(r => (r.body.match(/"cohort":"([^"]*)"/) || [])[1]).filter(Boolean))];
  console.log(`[gen2] cohorts in all rows: ${cohorts.join(',') || 'none'}`);
  fs.writeFileSync(path.join(outDir, 'rows.json'), JSON.stringify(rows, null, 1));
  ws.close(); try { chrome.kill(); } catch { } if (server) server.close(); await sleep(500); try { fs.rmSync(profile, { recursive: true, force: true }); } catch { }
  process.exit(0);
})().catch(e => { console.error(e); process.exit(1); });
