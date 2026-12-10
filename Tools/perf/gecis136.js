// PM_136 §1.1: the transitions measured on a web build (headless Chrome, the real GPU, 390×844, touch).
//   Each transition: the page's own frames (requestAnimationFrame gaps, what the player sees) from the tap to the
//   game's "[gecis]" line (its window ends 1 s after the transition is over), and the game's own frame list with
//   what ran in the frames over 20 ms (Cost136). CPU 1× or 4× (CDP Emulation.setCPUThrottlingRate).
//   The link is a test link with &perfkayit=1 (the device's real save: PlayerPrefs.Save really writes) and
//   &yakala=1 (the sends run; every Supabase request is caught here and answered 201 after 120 ms: nothing leaves).
// sessions (each in a fresh browser profile, so the first transition is the first after the app opens):
//   S0 the first launch (5 fresh profiles): the menu, a (its first level) | c | a | b
//   S1 lv 2:  c (pause > quit) | a (menu > level) | b (win > win screen > menu) | g (tabs, settings) | a     × reps
//   S2 lv 2 (&perfsure=3): d (a move, the time runs out > loss > menu) | a                                     × reps
//   S3 lv 7 (lesson): f (quit in the lesson > menu) | a                                                       × reps
//   S4 lv 5, 10, 15, 20, 30 (chest): e (win > chest taps > reward > menu), one page each
// usage: node Tools/perf/gecis136.js <out dir> [--local Builds/publish/br] [--cpu 1] [--reps 5] [--sessions S1,S2,S3,S4]
//        [--h 844] [--port 9391] [--query "&..."]
const fs = require('fs'), path = require('path'), http = require('http'), os = require('os'), { spawn } = require('child_process');
const args = process.argv.slice(2);
const opt = (n, d) => { const i = args.indexOf('--' + n); return i >= 0 ? args[i + 1] : d; };
const outDir = path.resolve(args[0]);
const ROOT = path.resolve(__dirname, '..', '..');
const W = 390, H = +opt('h', 844), PORT = +opt('port', 9391), CPU = +opt('cpu', 1), REPS = +opt('reps', 5);
const SESSIONS = opt('sessions', 'S0,S1,S2,S3,S4').split(',');
const CHROME = 'C:/Program Files/Google/Chrome/Application/chrome.exe';
const sleep = ms => new Promise(r => setTimeout(r, ms));
const LEVELS = JSON.parse(fs.readFileSync(path.join(ROOT, 'Assets/_Game/Levels/sl100.json'), 'utf8')).levels;
const T = ms => ms * (CPU > 1 ? 1.8 : 1);   // waits stretch on the slow CPU

function serve(root) {
  const types = { '.html': 'text/html', '.js': 'application/javascript', '.css': 'text/css', '.json': 'application/json', '.wasm': 'application/wasm', '.png': 'image/png', '.mp4': 'video/mp4', '.mp3': 'audio/mpeg' };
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

const results = [];   // {session, flow, rep, cpu, game:{...}, raf:{...}, note}
const caught = { n: 0, tables: {} };
const log = (...a) => console.log('[gecis136]', ...a);

async function page(base, query, session) {
  const profile = fs.mkdtempSync(path.join(os.tmpdir(), 'rs-g136-'));
  const chrome = spawn(CHROME, ['--headless=new', '--mute-audio', `--remote-debugging-port=${PORT}`, '--use-angle=d3d11', '--enable-gpu', '--ignore-gpu-blocklist',
    '--autoplay-policy=no-user-gesture-required', `--user-data-dir=${profile}`, '--no-first-run', 'about:blank'], { stdio: 'ignore' });
  let target;
  for (let i = 0; i < 80 && !target; i++) { await sleep(250); try { target = await (await fetch(`http://127.0.0.1:${PORT}/json/new?about:blank`, { method: 'PUT' })).json(); } catch { } }
  const ws = new WebSocket(target.webSocketDebuggerUrl);
  await new Promise(r => ws.addEventListener('open', r));
  let id = 0; const pend = new Map();
  const p = { ui: null, uiAt: 0, gecis: [], logs: [], exceptions: 0, trace: [] };
  const cdp = (method, params = {}) => new Promise(r => { const i = ++id; pend.set(i, r); ws.send(JSON.stringify({ id: i, method, params })); });
  ws.addEventListener('message', e => {
    const m = JSON.parse(e.data);
    if (m.id && pend.has(m.id)) { pend.get(m.id)(m); pend.delete(m.id); return; }
    if (m.method === 'Runtime.consoleAPICalled') {
      const line = (m.params.args || []).map(a => a.value ?? '').join(' ');
      if (line.startsWith('[ui] ')) { try { p.ui = JSON.parse(line.slice(5)); p.uiAt = Date.now(); } catch { } }
      else if (line.startsWith('[gecis] ')) {
        const j = line.indexOf('}');
        try { p.gecis.push({ at: Date.now(), r: JSON.parse(line.slice(8, j + 1)), frames: line.slice(j + 1).trim() }); } catch { }
      }
      if (/^\[(gecis|perf|ui|boot|log135|fps|sekme|warm136|art|keep137|warm138|warm139|qa-ev)]/.test(line) || /xception/.test(line)) p.logs.push(line.slice(0, 600));
    }
    if (m.method === 'Runtime.exceptionThrown') p.exceptions++;
    if (m.method === 'Tracing.dataCollected') p.trace.push(...m.params.value);
    if (m.method === 'Tracing.tracingComplete' && p.traceDone) p.traceDone();
    if (m.method === 'Fetch.requestPaused') {
      const u = m.params.request.url; const t = (u.split('/rest/v1/')[1] || u).split('?')[0];
      caught.n++; caught.tables[t] = (caught.tables[t] || 0) + 1;
      setTimeout(() => cdp('Fetch.fulfillRequest', { requestId: m.params.requestId, responseCode: 201,
        responseHeaders: [{ name: 'Content-Type', value: 'application/json' }, { name: 'Access-Control-Allow-Origin', value: '*' }], body: '' }), 120);
    }
  });
  // PM_137 --iz <flows>: a Chrome trace of those flows' windows (what the browser did in a frame the game did not spend)
  p.traceOn = () => { p.trace = []; return cdp('Tracing.start', { transferMode: 'ReportEvents', traceConfig: { includedCategories:
    ['toplevel', 'devtools.timeline', 'disabled-by-default-devtools.timeline', 'gpu', 'gpu.service', 'v8', 'blink', 'cc', 'viz', 'disabled-by-default-gpu.service', '__metadata'] } }); };
  p.traceOff = async file => { const done = new Promise(r => p.traceDone = r); await cdp('Tracing.end'); await Promise.race([done, sleep(20000)]);
    fs.writeFileSync(file, JSON.stringify({ traceEvents: p.trace })); return p.trace.length; };
  p.ev = async x => (await cdp('Runtime.evaluate', { expression: x, returnByValue: true })).result?.result?.value;
  const touch = (type, x, y) => cdp('Input.dispatchTouchEvent', { type, touchPoints: type === 'touchEnd' ? [] : [{ x, y, id: 1, radiusX: 6, radiusY: 6, force: 1 }] });
  p.tap = async (x, y) => { await touch('touchStart', x, y); await sleep(60); await touch('touchEnd'); };
  p.tapRect = r => p.tap(r[0] + r[2] / 2, r[1] + r[3] / 2);
  // a key's press: the page's first user gesture without touching the game (its audio starts on the first gesture)
  p.key = async () => { for (const type of ['keyDown', 'keyUp']) await cdp('Input.dispatchKeyEvent', { type, key: 'a', code: 'KeyA', text: type === 'keyDown' ? 'a' : undefined, windowsVirtualKeyCode: 65 }); };
  p.drag = async (x, y, dx, dy, ms = 150) => {
    await touch('touchStart', x, y); await sleep(30);
    const k = 9; for (let i = 1; i <= k; i++) { await touch('touchMove', x + dx * i / k, y + dy * i / k); await sleep(ms / k); }
    await touch('touchEnd');
  };
  p.close = async () => { try { ws.close(); } catch { } try { chrome.kill(); } catch { } for (let i = 0; i < 8 && fs.existsSync(profile); i++) { await sleep(600); try { fs.rmSync(profile, { recursive: true, force: true }); } catch { } } };
  await cdp('Runtime.enable'); await cdp('Page.enable');
  await cdp('Fetch.enable', { patterns: [{ urlPattern: '*supabase.co*', requestStage: 'Request' }] });
  await cdp('Emulation.setDeviceMetricsOverride', { width: W, height: H, deviceScaleFactor: 2, mobile: true });
  await cdp('Emulation.setTouchEmulationEnabled', { enabled: true, maxTouchPoints: 5 });
  await cdp('Page.addScriptToEvaluateOnNewDocument', { source: "window.__rf=[];window.__cb=[];(function f(t){__rf.push(t);__cb.push(performance.now());if(__rf.length>40000){__rf.splice(0,20000);__cb.splice(0,20000)}requestAnimationFrame(f)})(0);" });
  const url = `${base}/?c=qa&test=1&perfkayit=1&yakala=1&perf=1&intro=0&lang=tr&icerik=gomulu${query}${opt('query', '')}`;
  log(session, 'opens', url.replace(base, ''));
  await cdp('Page.navigate', { url });
  for (let i = 0; i < 240; i++) { await sleep(500); if (p.ui && p.ui.mode) break; }
  await p.ev(`(function(){var s=document.createElement('style');s.textContent='#timing{display:none!important}';document.head.appendChild(s);return 1})()`);
  if (CPU > 1) await cdp('Emulation.setCPUThrottlingRate', { rate: CPU });
  return p;
}

const until = async (p, f, ms, what) => {
  const t0 = Date.now();
  while (Date.now() - t0 < ms) { try { if (f(p.ui)) return true; } catch { } await sleep(80); }
  log('  timeout:', what, JSON.stringify(p.ui).slice(0, 300));
  return false;
};

/* An action, then the game's [gecis] for one of `flows`: the page's frames between the action and that line. */
const IZ = opt('iz', '').split(',').filter(Boolean);
async function measure(p, session, rep, flows, action, note = '') {
  const n0 = p.gecis.length;
  const iz = flows.some(f => IZ.includes(f));
  if (iz) await p.traceOn();
  const t0 = await p.ev('performance.now()');
  await action();
  const ms = T(25000), s = Date.now();
  let got = null;
  while (Date.now() - s < ms && !got) { await sleep(100); got = p.gecis.slice(n0).find(g => flows.includes(g.r.flow)); }
  if (!got && iz) await p.traceOff(path.join(outDir, `trace_${session}_${rep}_yok.json`));
  if (!got) { log(`  ${session} rep ${rep}: no [gecis] ${flows.join('|')}`); results.push({ session, rep, cpu: CPU, flow: flows[0], fail: true, note }); return null; }
  const t1 = await p.ev('performance.now()');
  if (iz) { const f = path.join(outDir, `trace_${session}_${rep}_${got.r.flow}.json`); log(`  trace ${await p.traceOff(f)} events -> ${path.basename(f)}`); }
  // a flow that starts with no tap (the level's end) has its window inside the action (the winning moves): the page's
  // window is the game's own (its length "s", read back from now) plus the line's latency, never before the action
  const t0w = Math.max(t0, t1 - (got.r.s || 0) * 1000 - 250);
  const pre = t0w > t0 ? await pageStats(p, t0, t0w) : null;   // the winning moves (not the transition): kept, shown apart
  if (pre) note = (note ? note + '; ' : '') + `pencere ${((t1 - t0w) / 1000).toFixed(1)} sn; hamle: max ${pre.cb.max_ms} ms, >20 ${pre.cb.over20}, >33 ${pre.cb.over33}`;
  return measured(p, session, rep, got, t0w, t1, note, pre);
}

/* The page's frames between t0 and t1: rAF timestamps and the frame callbacks' own clock (a late-then-early pair folded
   as in TransitionMeter136.Fold: the frames a player sees late). */
async function pageStats(p, t0, t1) {
  const rf = await p.ev(`__rf.filter(function(t){return t>=${t0}&&t<=${t1}})`);
  const gaps = []; for (let i = 1; i < rf.length; i++) gaps.push(rf[i] - rf[i - 1]);
  const raf = { frames: gaps.length, max_ms: +Math.max(0, ...gaps).toFixed(1), over20: gaps.filter(g => g > 20).length, over33: gaps.filter(g => g > 33).length };
  const cbt = await p.ev(`__cb.filter(function(t){return t>=${t0}&&t<=${t1}})`);
  const cg = []; for (let i = 1; i < cbt.length; i++) cg.push(cbt[i] - cbt[i - 1]);
  for (let i = 0; i + 1 < cg.length; i++) if (cg[i] > 20 && cg[i + 1] < 13 && cg[i] + cg[i + 1] < 38) { const m = (cg[i] + cg[i + 1]) / 2; cg[i] = cg[i + 1] = m; i++; }
  const cb = { frames: cg.length, max_ms: +Math.max(0, ...cg).toFixed(1), over20: cg.filter(g => g > 20).length, over33: cg.filter(g => g > 33).length };
  return { raf, cb };
}

async function measured(p, session, rep, got, t0, t1, note, pre = null) {
  const { raf, cb } = await pageStats(p, t0, t1);
  const r = { session, rep, cpu: CPU, flow: got.r.flow, game: got.r, slow: got.frames, raf, cb, pre, note };
  results.push(r);
  log(`  ${session} ${rep} ${got.r.flow}: oyun max ${got.r.max_ms} ms (>20: ${got.r.over20}, >33: ${got.r.over33}) | sayfa max ${cb.max_ms} ms (>20: ${cb.over20}, >33: ${cb.over33}; rAF ${raf.max_ms}/${raf.over20}/${raf.over33}) | ${got.r.top || ''}${pre ? ' | ' + note : ''}`);
  return r;
}

/* No transition of the game's own (a drag right after a dive): the page's frames from the action for `ms`. */
async function rawMeasure(p, session, rep, name, action, ms) {
  const t0 = await p.ev('performance.now()');
  await action();
  await sleep(T(ms));
  const t1 = await p.ev('performance.now()');
  const { raf, cb } = await pageStats(p, t0, t1);
  const game = { flow: name, max_ms: 0, over20: 0, over33: 0, top: '(sayfa ölçüsü)' };
  const r = { session, rep, cpu: CPU, flow: name, game, slow: [], raf, cb, note: `${ms} ms` };
  results.push(r);
  log(`  ${session} ${rep} ${name}: sayfa max ${cb.max_ms} ms (>20: ${cb.over20}, >33: ${cb.over33}; rAF ${raf.max_ms}/${raf.over20}/${raf.over33})`);
  return r;
}

const settle = (p, ms = 1200) => until(p, u => u && !u.busy, T(15000), 'settle').then(() => sleep(T(ms)));
const centre = r => [r[0] + r[2] / 2, r[1] + r[3] / 2];

async function closeCards(p) {
  // an intro card, the profile question, a hard ribbon card: its first button
  for (let i = 0; i < 4; i++) {
    const u = p.ui;
    if (!u || !u.card || u.card === 'pause' || u.card === 'quit126') return;
    const b = (u.cbtn || []).find(b => /^exp_/.test(b[0])) || (u.cbtn || [])[0];
    if (!b) return;
    log('  card', u.card, '->', b[0]);
    await p.tap(b[1] + b[3] / 2, b[2] + b[4] / 2); await sleep(T(900));
  }
}

async function quitToMenu(p, session, rep) {
  await until(p, u => u.mode === 'play' && u.pause, T(15000), 'pause');
  await sleep(T(600)); await closeCards(p);
  await p.tapRect(p.ui.pause);
  await until(p, u => u.card === 'pause', T(5000), 'pause card'); await sleep(T(500));
  let b = p.ui.cbtn.find(b => b[0] === 'menu'); await p.tap(b[1] + b[3] / 2, b[2] + b[4] / 2);
  await until(p, u => u.card === 'quit126', T(5000), 'quit card'); await sleep(T(500));
  b = p.ui.cbtn.find(b => b[0] === 'quit');
  return measure(p, session, rep, ['c_cik_menu', 'f_ders_menu'], () => p.tap(b[1] + b[3] / 2, b[2] + b[4] / 2));
}

async function menuToLevel(p, session, rep) {
  await until(p, u => u.mode === 'menu' && u.play && !u.busy, T(15000), 'menu');
  await sleep(T(1500)); await closeCards(p);
  const r = await measure(p, session, rep, ['a_menu_bolum'], () => p.tapRect(p.ui.play));
  await until(p, u => u.mode === 'play' && u.board, T(15000), 'level');
  return r;
}

const DIRV = { L: [-1, 0], R: [1, 0], U: [0, -1], D: [0, 1] };
async function playOut(p, lvNo, upTo = 999) {
  const l = LEVELS.find(x => x.lv === lvNo);
  await until(p, u => u.mode === 'play' && u.board && u.lv === lvNo, T(15000), 'board');
  await sleep(T(900)); await closeCards(p);
  let k = 0, last = 0;
  for (const m of l.solution) {
    if (k++ >= upTo) break;
    const [ox, oy, cell] = p.ui.board; const c = l.pieces[m.piece][0]; const [ux, uy] = DIRV[m.dir];
    const x0 = ox + (c[0] + .5) * cell, y0 = oy + (c[1] + .5) * cell;
    last = await p.ev('performance.now()');
    await p.drag(x0, y0, ux * cell * 2, uy * cell * 2);
    await sleep(T(520));
  }
  return last;
}

async function winToMenu(p, session, rep, lvNo, chest) {
  // the level's end (the last piece's release) is the transition's start: measured from the last drag
  const n0 = p.gecis.length;
  const end = await measure(p, session, rep, ['b_kazanma', 'e_kazanma_sandik'], () => playOut(p, lvNo));
  await until(p, u => u.mode === 'win' && u.menuBtn && u.menuBtn[2] > 0, T(15000), 'win screen');
  await sleep(T(1500));
  if (chest) {
    if (!p.ui.chest) { await p.tap(W / 2, H * .1); await sleep(T(600)); }
    for (let i = 0; i < 3 && p.ui.chest; i++) {
      const [x, y] = centre(p.ui.chest);
      if (i === 0) await measure(p, session, rep, ['e_sandik_odul'], () => p.tap(x, y), 'sandık 1. dokunuş');
      else { await p.tap(x, y); await sleep(T(700)); }
    }
    await sleep(T(3000));
    for (let i = 0; i < 4 && p.ui.reward; i++) { await p.tap(W / 2, H * .5); await sleep(T(1200)); }
    await until(p, u => u.mode === 'win' && !u.reward, T(10000), 'reward over'); await sleep(T(1200));
  }
  return measure(p, session, rep, ['b_kazan_menu', 'e_sandik_menu'], () => p.tapRect(p.ui.menuBtn));
}

async function tabs(p, session, rep) {
  await until(p, u => u.mode === 'menu' && u.tabs && !u.busy, T(15000), 'menu tabs'); await sleep(T(1200));
  const s = p.ui.tabs, y = s[1] + s[3] / 2 + 4;
  for (const i of [1, 2, 0]) {
    await measure(p, session, rep, ['g_sekme'], () => p.tap((i + .5) * W / 4, y), `sekme ${i}`);
    await settle(p, 500);
  }
  if (p.ui.set) {
    await measure(p, session, rep, ['g_pencere'], () => p.tapRect(p.ui.set), 'ayarlar aç');
    await until(p, u => u.panel, T(5000), 'settings panel'); await sleep(T(600));
    const c = p.ui.panel.find(b => b[0] === 'close');
    if (c) await measure(p, session, rep, ['g_pencere_kapat'], () => p.tap(c[1] + c[3] / 2, c[2] + c[4] / 2), 'ayarlar kapat');
    await settle(p, 600);
  }
}

async function lose(p, session, rep) {
  await playOut(p, 2, 1);   // one move: the clock runs (3 s with &perfsure=3)
  await until(p, u => u.mode === 'loss' || u.mode === 'continue', T(20000), 'loss');
  await sleep(T(1200));
  if (p.ui.mode === 'continue') {
    // the continue offer (LossView74.Continue): its close on the title row, at the right (390-pt layout)
    const k = Math.min(W / 390, H / 844), top = (H - 844 * k) / 2;
    await p.tap(Math.min(W - 28, W / 2 + (354 - 195) * k), top + 150 * k);
    await until(p, u => u.mode === 'loss', T(10000), 'loss after the offer'); await sleep(T(1500));
  }
  if (p.ui.mode === 'loss' && p.ui.lossOffer) {
    const c = p.ui.close && p.ui.close[2] > 0 ? p.ui.close : p.ui.secondary;
    await measure(p, session, rep, ['d_kaybetme'], () => p.tapRect(c), 'teklif reddi');
    await until(p, u => u.mode === 'loss' && !u.lossOffer, T(10000), 'loss screen'); await sleep(T(1500));
  } else {
    // the loss committed at the time-out (no offer): its own window is already logged
    const g = p.gecis.slice(-3).find(g => g.r.flow === 'd_kaybetme');
    if (g) results.push({ session, rep, cpu: CPU, flow: 'd_kaybetme', game: g.r, slow: g.frames, raf: null, note: 'sayfa ölçümü yok (süre doldu)' });
  }
  return measure(p, session, rep, ['d_kaybet_menu'], () => p.tapRect(p.ui.secondary));
}

(async () => {
  fs.mkdirSync(outDir, { recursive: true });
  const server = await serve(path.resolve(ROOT, opt('local', 'Builds/publish/br')));
  const base = `http://127.0.0.1:${server.address().port}`;
  const started = Date.now();
  for (const S of SESSIONS) {
    try {
      if (S === 'S0') {
        // the first launch: the app opens on its menu (no &lv), then its first level, back, the level again and won
        for (let rep = 1; rep <= REPS; rep++) {
          const p = await page(base, '&sonraki=2', S);
          if (args.includes('--isit')) { await p.key(); await sleep(T(4000)); }   // --isit: the first gesture before the first tap
          await menuToLevel(p, S, rep);
          await quitToMenu(p, S, rep);
          await menuToLevel(p, S, rep);
          await winToMenu(p, S, rep, 2, false);
          fs.writeFileSync(path.join(outDir, `log_${S}_${rep}_cpu${CPU}.txt`), p.logs.join('\n'));
          await p.close();
        }
      } else if (S === 'S1') {
        const p = await page(base, '&lv=2&sonraki=2', S);
        for (let rep = 1; rep <= REPS; rep++) {
          await quitToMenu(p, S, rep);
          await menuToLevel(p, S, rep);
          await winToMenu(p, S, rep, 2, false);
          await tabs(p, S, rep);
          await menuToLevel(p, S, rep);
        }
        fs.writeFileSync(path.join(outDir, `log_${S}_cpu${CPU}.txt`), p.logs.join('\n'));
        await p.close();
      } else if (S === 'S2') {
        const p = await page(base, '&lv=2&sonraki=2&perfsure=3', S);
        for (let rep = 1; rep <= REPS; rep++) { await lose(p, S, rep); await menuToLevel(p, S, rep); }
        fs.writeFileSync(path.join(outDir, `log_${S}_cpu${CPU}.txt`), p.logs.join('\n'));
        await p.close();
      } else if (S === 'S3') {
        // f: a lesson level (level 1's guide: its Pause is off while the guide runs, as in every lesson) played to
        // its end, then the win screen's Menu (a fresh profile each time: the level is new each time)
        const lv = +opt('ders', '1');
        for (let rep = 1; rep <= REPS; rep++) {
          const p = await page(base, `&lv=${lv}&sonraki=${lv}`, S);
          const n0 = results.length;
          await winToMenu(p, S, rep, lv, false);
          for (const r of results.slice(n0)) if (r.flow === 'b_kazan_menu') r.flow = 'f_ders_menu'; else if (r.flow === 'b_kazanma') r.flow = 'f_ders_kazanma';
          fs.writeFileSync(path.join(outDir, `log_${S}_${rep}_cpu${CPU}.txt`), p.logs.join('\n'));
          await p.close();
        }
      } else if (S === 'S4') {
        const lvs = opt('sandik', '5,15,20,25,30').split(',').map(Number).slice(0, REPS);
        for (let rep = 1; rep <= lvs.length; rep++) {
          const p = await page(base, `&lv=${lvs[rep - 1]}&sonraki=${lvs[rep - 1]}`, S);
          await winToMenu(p, S, rep, lvs[rep - 1], true);
          fs.writeFileSync(path.join(outDir, `log_${S}_${rep}_cpu${CPU}.txt`), p.logs.join('\n'));
          await p.close();
        }
      } else if (S === 'S5') {
        // the way a player goes: level N won, the menu, then level N+1 (a new painting for N+2 comes after its dive)
        const lvs = opt('ilerle', '2,4,8,9,12').split(',').map(Number).slice(0, REPS);
        for (let rep = 1; rep <= lvs.length; rep++) {
          const n = lvs[rep - 1];
          const p = await page(base, `&lv=${n}&sonraki=${n + 1}`, S);
          await winToMenu(p, S, rep, n, false);
          const n0 = results.length;
          await menuToLevel(p, S, rep);
          for (const r of results.slice(n0)) if (r.flow === 'a_menu_bolum') r.flow = 'a_menu_yeni_bolum';
          await sleep(T(2500));
          fs.writeFileSync(path.join(outDir, `log_${S}_${rep}_cpu${CPU}.txt`), p.logs.join('\n'));
          await p.close();
        }
      } else if (S === 'S6') {
        // the most common way on: level N won, "Next": the corridor and the dive into N+1 (PM_136, not in the PM's list)
        const lvs = opt('sonrakilv', '2,4,6,8,9').split(',').map(Number).slice(0, REPS);
        for (let rep = 1; rep <= lvs.length; rep++) {
          const n = lvs[rep - 1];
          const p = await page(base, `&lv=${n}&sonraki=${n}`, S);
          await measure(p, S, rep, ['b_kazanma', 'e_kazanma_sandik'], () => playOut(p, n));
          await until(p, u => u.mode === 'win' && u.next && u.next[2] > 0, T(15000), 'win screen');
          await sleep(T(1500));
          await measure(p, S, rep, ['b_kazan_sonraki', 'e_sandik_sonraki'], () => p.tapRect(p.ui.next));
          await sleep(T(2500));
          fs.writeFileSync(path.join(outDir, `log_${S}_${rep}_cpu${CPU}.txt`), p.logs.join('\n'));
          await p.close();
        }
      } else if (S === 'S8') {
        // PM_139 §4 (TestFlight 14: the session's first tab switch 43 ms, the next 17-22): a fresh launch on its menu, the
        // menu's own frames (page) for --bekle8's wait, then the Collection, the next tab, the next and home; odd reps
        // tap 0.3 s after the menu shows, even reps after 2 s (--bekle8 "0.3,2")
        const waits = opt('bekle8', '0.3,2').split(',').map(Number);
        for (let rep = 1; rep <= REPS; rep++) {
          const wait = waits[(rep - 1) % waits.length];
          const p = await page(base, '&sonraki=2', S);
          await until(p, u => u.mode === 'menu' && u.tabs, T(20000), 'menu tabs');
          await closeCards(p);
          const r0 = await rawMeasure(p, S, rep, 'menu_acilis', async () => { }, wait * 1000);
          r0.note = `menü göründükten ${wait} sn`;
          const s = p.ui.tabs, y = s[1] + s[3] / 2 + 4;
          await measure(p, S, rep, ['g_sekme'], () => p.tap(1.5 * W / 4, y), `ilk sekme (koleksiyon), menüden ${wait} sn sonra`);
          await settle(p, 600);
          await measure(p, S, rep, ['g_sekme'], () => p.tap(2.5 * W / 4, y), 'ikinci sekme');
          await settle(p, 600);
          await measure(p, S, rep, ['g_sekme'], () => p.tap(3.5 * W / 4, y), 'üçüncü sekme');
          await settle(p, 600);
          await measure(p, S, rep, ['g_sekme'], () => p.tap(.5 * W / 4, y), 'ana sayfa');
          await sleep(T(800));
          fs.writeFileSync(path.join(outDir, `log_${S}_${rep}_cpu${CPU}.txt`), p.logs.join('\n'));
          await p.close();
        }
      } else if (S === 'S7') {
        // an impatient player (PM_136, Codex plan 1): the Collection tab 0.3 s after the menu shows (the menu's slices may
        // still be running), then the next level and its first move as soon as the dive ends (no game transition: page frames)
        const lvs = opt('sabirsiz', '2,4,8').split(',').map(Number).slice(0, REPS);
        for (let rep = 1; rep <= lvs.length; rep++) {
          const n = lvs[rep - 1];
          const p = await page(base, `&lv=${n}&sonraki=${n + 1}`, S);
          await measure(p, S, rep, ['b_kazanma', 'e_kazanma_sandik'], () => playOut(p, n));
          await until(p, u => u.mode === 'win' && u.menuBtn && u.menuBtn[2] > 0, T(15000), 'win screen');
          await sleep(T(1500));
          await p.tapRect(p.ui.menuBtn);
          await until(p, u => u.mode === 'menu' && u.tabs, T(15000), 'menu tabs');
          await sleep(T(300));
          const s = p.ui.tabs, y = s[1] + s[3] / 2 + 4;
          await measure(p, S, rep, ['g_sekme'], () => p.tap(1.5 * W / 4, y), 'koleksiyon, menüden 0.3 sn sonra');
          await settle(p, 600);
          await measure(p, S, rep, ['g_sekme'], () => p.tap(.5 * W / 4, y), 'ana sayfaya dönüş');
          await until(p, u => u.mode === 'menu' && u.play && !u.busy, T(15000), 'menu');
          await sleep(T(400)); await closeCards(p);
          await p.tapRect(p.ui.play);
          await until(p, u => u.mode === 'play' && u.board && u.lv === n + 1 && !u.busy, T(15000), 'dive over');
          await closeCards(p);
          const l = LEVELS.find(x => x.lv === n + 1), m = l.solution[0];
          const [ox, oy, cell] = p.ui.board; const c = l.pieces[m.piece][0]; const [ux, uy] = DIRV[m.dir];
          await rawMeasure(p, S, rep, 'h_dalis_ilk_hamle', () => p.drag(ox + (c[0] + .5) * cell, oy + (c[1] + .5) * cell, ux * cell * 2, uy * cell * 2), 1500);
          await sleep(T(1500));
          fs.writeFileSync(path.join(outDir, `log_${S}_${rep}_cpu${CPU}.txt`), p.logs.join('\n'));
          await p.close();
        }
      }
    } catch (e) { log(S, 'error', e && e.stack || e); }
  }
  server.close();
  const file = path.join(outDir, `gecis_cpu${CPU}.json`);
  fs.writeFileSync(file, JSON.stringify({ cpu: CPU, h: H, reps: REPS, seconds: Math.round((Date.now() - started) / 1000), caught, results }, null, 1));
  // the summary per flow: the longest frame (game / page), frames over 20 and 33 ms (all reps)
  const by = {};
  for (const r of results) { (by[r.flow] = by[r.flow] || []).push(r); }
  const lines = [`| akış | koşu | sayfa en uzun (ms) | sayfa >20 / >33 | oyun en uzun (ms) | oyun >20 / >33 | rAF en uzun | hamleler (pencere öncesi) en uzun, >20 / >33 | en uzun karede (oyun) |`, "|---|---|---|---|---|---|---|---|---|"];
  for (const [f, rs] of Object.entries(by).sort()) {
    const ok = rs.filter(r => !r.fail);
    const gm = Math.max(0, ...ok.map(r => r.game.max_ms)), g20 = ok.reduce((a, r) => a + r.game.over20, 0), g33 = ok.reduce((a, r) => a + r.game.over33, 0);
    const pr = ok.filter(r => r.cb), ra = ok.filter(r => r.raf);
    const pm = Math.max(0, ...pr.map(r => r.cb.max_ms)), p20 = pr.reduce((a, r) => a + r.cb.over20, 0), p33 = pr.reduce((a, r) => a + r.cb.over33, 0), rm = Math.max(0, ...ra.map(r => r.raf.max_ms));
    const worst = ok.slice().sort((a, b) => b.game.max_ms - a.game.max_ms)[0];
    const pre = ok.filter(r => r.pre), hm = pre.length ? `${Math.max(...pre.map(r => r.pre.cb.max_ms)).toFixed(0)}, ${pre.reduce((a, r) => a + r.pre.cb.over20, 0)} / ${pre.reduce((a, r) => a + r.pre.cb.over33, 0)}` : '';
    lines.push(`| ${f} | ${ok.length}/${rs.length} | ${pm.toFixed(0)} | ${p20} / ${p33} | ${gm} | ${g20} / ${g33} | ${rm.toFixed(0)} | ${hm} | ${(worst && worst.game.top || "").split("|").join("/")} |`);
  }
  fs.writeFileSync(path.join(outDir, `ozet_cpu${CPU}.md`), lines.join('\n') + '\n');
  console.log(lines.join('\n'));
  log(`bitti: ${results.length} ölçüm, ${Math.round((Date.now() - started) / 1000)} s, yakalanan istek ${caught.n} ${JSON.stringify(caught.tables)}`);
  process.exit(0);
})().catch(e => { console.error(e); process.exit(1); });
