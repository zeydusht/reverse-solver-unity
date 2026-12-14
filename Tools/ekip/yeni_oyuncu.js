// PM_130 §A1.3a, the new player's tester: plays changed levels of a local web build the way people do, in four styles,
// on an iPhone-sized touch screen (390 x 844 pt, 3x, touch, iPhone Safari's user agent), and keeps what a player saw.
//   hizli     a quick flick: the finger travels ~1.2 cells in 60 ms and lets go (< 0.08 s)
//   duz       a straight push: ~2 cells in 150 ms, no hold
//   yavas     a slow pull: 1.5 cells in 700 ms, held 400 ms, then let go
//   sabirsiz  impatient: taps the lesson's box at once and random spots now and then; pushes like "duz"
// The game tells where things are with &qa=1 ("[qa] {json}" console lines, GameRoot.Qa130): the board, the pieces, the
// lesson's step (its move, hand, slot, whether a tap goes on), the strips showing, the win screen's line. The tester
// follows the lesson's step like a player who does what the hand shows; free play takes the careful player's move.
// Out (per level, per style) under <out>/<lv>/<style>/: k*.jpg key frames (780 px wide) + KARELER.md (what *I* did at
// each, never what the game did), a GIF of the whole run (<out>/gif/<lv>_<style>.gif, 260 px, 8 fps), run.json (the
// steps seen, the gestures, the strip timings, the outcome). <out>/<lv>/ozet/: <= 18 frames over all four styles for
// the blind watcher, with KARELER.md. <out>/olcum.md: the tables.
// usage: node Tools/ekip/yeni_oyuncu.js --out docs/qa/ekip/PM_130/tur1 --lv 3,7,11 [--tarz hizli,duz,yavas,sabirsiz]
//        [--local Builds/publish/br | --site <folder> --path magaza/] [--query "&lang=tr"] [--port 9391] [--paralel 3] [--gif 0 | --gifw 390 --fps 10]
//        [--ekle: the other levels already in --out stay in olcum.md/json] [--tablo: only rebuild olcum from --out]
const fs = require('fs'), path = require('path'), http = require('http'), os = require('os'), { spawn, execFile } = require('child_process');
/* (tur1) not execFileSync: with --paralel the other Chrome's run is mid-gesture while a GIF is encoded; a blocked event
   loop held its finger down for 50-250 s, ran its clock out and looked like a hung page. */
const run$ = (cmd, args) => new Promise((ok, no) => execFile(cmd, args, { windowsHide: true }, e => e ? no(e) : ok()));
const args = process.argv.slice(2);
const opt = (n, d) => { const i = args.indexOf('--' + n); return i >= 0 ? args[i + 1] : d; };
const ROOT = path.resolve(__dirname, '..', '..');
const OUT = path.resolve(ROOT, opt('out', 'docs/qa/ekip/deneme'));
const LEVELS = opt('lv', '2').split(',').map(Number);
const STYLES = opt('tarz', 'hizli,duz,yavas,sabirsiz').split(',');
// PM_131 §1: --boy 664 plays on Safari's real height (390 x 664 with its bars)
const W = 390, H = +opt('boy', 844), DPR = 3, PORT = +opt('port', 9391);
const NAME = String(opt('isim', 'Test')).replace(/[^\w ]/g, '');   // PM_142: --isim TEST_… for a run that sends (--gonder)
const CHROME = 'C:/Program Files/Google/Chrome/Application/chrome.exe';
const UA = 'Mozilla/5.0 (iPhone; CPU iPhone OS 18_1 like Mac OS X) AppleWebKit/605.1.15 (KHTML, like Gecko) Version/18.1 Mobile/15E148 Safari/604.1';
const QUERY = opt('query', '&lang=tr');
// PM_142 --akis: one clean page through the levels the way a new player goes (--lv 1,2,3 in order, one --tarz): the
// link has no flags (oyna/ reads none: --site Builds/publish --path oyna/), the name, level 1, its win screen's Next,
// level 2 … The read-only qa=1 comes from window.rsTest (set before the page loads); Supabase is blocked (nothing sent).
const AKIS = args.includes('--akis'), AK = { page: null };
const MAXRUN = +opt('sure', 150) * 1000;
const sleep = ms => new Promise(r => setTimeout(r, ms));
// (tur1, blind watcher on 1: "yarım kalmış cümle") level 1's boxes are typed at 40 letters a second: a two-line box
// is written in ~1.6 s, so the reader's frame waits for it
const GUIDE_READ = 1700;
const DIRV = { L: [-1, 0], R: [1, 0], U: [0, -1], D: [0, 1] };
// a fixed seed: the impatient taps and the pauses are the same every run (Mulberry32)
let seed = 130; const rnd = () => { seed |= 0; seed = seed + 0x6D2B79F5 | 0; let t = Math.imul(seed ^ seed >>> 15, 1 | seed); t = t + Math.imul(t ^ t >>> 7, 61 | t) ^ t; return ((t ^ t >>> 14) >>> 0) / 4294967296; };

function serve(root) {
  const types = { '.html': 'text/html', '.js': 'application/javascript', '.css': 'text/css', '.json': 'application/json', '.wasm': 'application/wasm', '.png': 'image/png', '.jpg': 'image/jpeg', '.mp4': 'video/mp4', '.webmanifest': 'application/json' };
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

async function openChrome(port = PORT) {
  const profile = fs.mkdtempSync(path.join(os.tmpdir(), 'rs-yeni-'));
  const chrome = spawn(CHROME, ['--headless=new', '--mute-audio', `--remote-debugging-port=${port}`, '--use-angle=d3d11', '--enable-gpu', '--ignore-gpu-blocklist',
    '--autoplay-policy=no-user-gesture-required', `--user-data-dir=${profile}`, '--no-first-run', 'about:blank'], { stdio: 'ignore' });
  for (let i = 0; i < 80; i++) { await sleep(250); try { await fetch(`http://127.0.0.1:${port}/json/version`); break; } catch { } }
  return { chrome, profile, port, close: async () => { try { chrome.kill(); } catch { } await sleep(600); try { fs.rmSync(profile, { recursive: true, force: true }); } catch { } } };
}

async function newPage(port = PORT) {
  const target = await (await fetch(`http://127.0.0.1:${port}/json/new?about:blank`, { method: 'PUT' })).json();
  const ws = new WebSocket(target.webSocketDebuggerUrl);
  await new Promise(r => ws.addEventListener('open', r));
  let id = 0; const pend = new Map();
  const p = { ws, logs: [], state: null, stateT: 0, events: [], frameSink: null, exceptions: [] };
  // a call the closed page never answers must not hang the run: every call gives up after 15 s, and all at once on close
  p.cdp = (method, params = {}) => new Promise(r => {
    const i = ++id; const to = setTimeout(() => { if (pend.has(i)) { pend.delete(i); r({ error: 'timeout ' + method }); } }, 15000);
    pend.set(i, m => { clearTimeout(to); r(m); });
    try { ws.send(JSON.stringify({ id: i, method, params })); } catch { pend.delete(i); clearTimeout(to); r({ error: 'closed' }); }
  });
  ws.addEventListener('close', () => { for (const [, f] of pend) f({ error: 'closed' }); pend.clear(); });
  p.post = (method, params = {}) => { const i = ++id; ws.send(JSON.stringify({ id: i, method, params })); };
  p.touches = []; p.dokun = []; p.grabs = []; p.fonts = []; p.audits = new Map(); p.layout = {};
  ws.addEventListener('message', e => {
    const m = JSON.parse(e.data);
    if (m.id && pend.has(m.id)) { pend.get(m.id)(m); pend.delete(m.id); }
    if (m.method === 'Runtime.consoleAPICalled') {
      const line = (m.params.args || []).map(a => a.value ?? '').join(' ');
      const t = m.params.timestamp;
      if (line.startsWith('[qa] ')) {
        try {
          p.state = JSON.parse(line.slice(5)); p.stateT = t;
          // PM_131 §1: the zero-tolerance layout audit, as the game measures it (each overlap once per step)
          const st = p.state.lesson ? p.state.lesson.key : p.state.part === 'practice' ? 'uygulama' : p.state.guide ? 'rehber' : null;
          for (const a of [...(p.state.aud || []), ...(p.state.taud || []), ...(p.state.paud || []), ...(p.state.baud || [])]) { const k = (st || '-') + ' · ' + a.replace(/ \d+x\d+$| \d+$/, ''); if (!p.audits.has(k)) p.audits.set(k, { step: st, item: a }); }
          if (st && p.state.mine) p.layout[st] = { where: p.state.where, mine: p.state.mine };   // the step's own rectangles (last seen)
          // YO_LAYOUT=1: every state's placement (where, rectangles, audit), not only the last per step
          if (process.env.YO_LAYOUT && st && p.state.mine) (p.layoutAll ||= []).push({ t: Math.round(t), st, where: p.state.where, mine: p.state.mine, aud: p.state.aud });
        } catch { }
      }
      else if (line.startsWith('[qa-dokun] ')) { try { p.dokun.push({ t, ...JSON.parse(line.slice(11)) }); } catch { } }
      else if (line.startsWith('[qa-dokun-grab] ')) p.grabs.push({ t, piece: +line.slice(16) });
      else if (line.startsWith('[qa-font] ')) { if (!p.fonts.includes(line.slice(0, 200))) p.fonts.push(line.slice(0, 200)); }
      else if (line.startsWith('[qa-ev] ')) p.events.push({ t, ev: line.slice(8) });
      else if (line.startsWith('[qa-touch] ')) p.touches.push({ t, ev: line.slice(11) });
      else if (/^\[(level-ready|live|attempt|kazan138|qa-box138)\]/.test(line)) p.logs.push({ t, line: line.slice(0, 300) });   // PM_138: the win screen's fit, the slim line
      else if (process.env.YO_LAYOUT && line.startsWith('[qa-box137]')) (p.boxLog ||= []).push(line.slice(0, 400));
    }
    if (m.method === 'Runtime.exceptionThrown') p.exceptions.push((m.params.exceptionDetails?.exception?.description || m.params.exceptionDetails?.text || '').slice(0, 200));
    if (m.method === 'Page.screencastFrame') {
      p.cdp('Page.screencastFrameAck', { sessionId: m.params.sessionId });
      if (p.frameSink) p.frameSink(m.params.data, m.params.metadata.timestamp * 1000);
    }
  });
  await p.cdp('Runtime.enable'); await p.cdp('Page.enable'); await p.cdp('Network.enable');
  await p.cdp('Page.addScriptToEvaluateOnNewDocument', { source: "addEventListener('touchstart', () => console.log('[qa-touch] start'), true); addEventListener('touchend', () => console.log('[qa-touch] end'), true);" });
  // PM_135 --yakala <file.jsonl>: Supabase's requests are caught here and answered 201 (nothing reaches the server);
  // each one is written down. --cevrimdisi N: the first N runs get no network for them (the device queue keeps them).
  if (opt('yakala')) {
    await p.cdp('Network.setBlockedURLs', { urls: ['*googlesyndication*', '*doubleclick*'] });
    await p.cdp('Fetch.enable', { patterns: [{ urlPattern: '*supabase.co*' }] });
    // offline for the run's first --cevrimdisi_sn seconds (default 25), then online: the test link's store is memory
    // only, so the queue is checked within the run (the game retries its flush)
    // (and in any case until the first attempt row has been refused once: the queue must hold one)
    let offUntil = RUNNO < +opt('cevrimdisi', 0) + 1 ? Date.now() + 1000 * +opt('cevrimdisi_sn', 25) : 0, refusedRow = !offUntil;
    Object.defineProperty(p, 'offline', { get: () => Date.now() < offUntil || !refusedRow });
    ws.addEventListener('message', e => {
      const m = JSON.parse(e.data);
      if (m.method !== 'Fetch.requestPaused') return;
      const r = m.params.request, cors = [{ name: 'Access-Control-Allow-Origin', value: '*' }, { name: 'Access-Control-Allow-Headers', value: '*' }, { name: 'Access-Control-Allow-Methods', value: 'POST, GET, OPTIONS' }];
      if (r.method === 'OPTIONS') { p.post('Fetch.fulfillRequest', { requestId: m.params.requestId, responseCode: 204, responseHeaders: cors }); return; }
      fs.appendFileSync(path.resolve(ROOT, opt('yakala')), JSON.stringify({ t: Date.now(), run: RUNNO, offline: p.offline, method: r.method, url: r.url.replace(/^https:\/\/[^/]+/, ''), body: r.postData || null }) + '\n');
      if (p.offline) { if (/attempt_logs/.test(r.url)) refusedRow = true; p.post('Fetch.failRequest', { requestId: m.params.requestId, errorReason: 'InternetDisconnected' }); }
      else p.post('Fetch.fulfillRequest', { requestId: m.params.requestId, responseCode: 201, responseHeaders: cors, body: '' });
    });
  } else   // PM_142 --gonder: Supabase gets the rows (a live check, with --isim TEST_…); the ad hosts stay blocked
  await p.cdp('Network.setBlockedURLs', { urls: opt('gonder') ? ['*googlesyndication*', '*doubleclick*'] : ['*supabase.co*', '*googlesyndication*', '*doubleclick*'] });
  // PM_142 --sahnegec N: the menu's scene pictures (StreamingAssets/MenuArt/t20-scene-*) answer N s late, as on a slow
  // phone line: the tabs are built before their picture is in memory (the late path of MenuUi.SceneRegion)
  if (opt('sahnegec') && !opt('yakala')) {
    const late = 1000 * +opt('sahnegec');
    await p.cdp('Fetch.enable', { patterns: [{ urlPattern: '*t20-scene-*' }] });
    ws.addEventListener('message', e => {
      const m = JSON.parse(e.data); if (m.method !== 'Fetch.requestPaused') return;
      p.slowScenes = (p.slowScenes || 0) + 1;
      setTimeout(() => p.post('Fetch.continueRequest', { requestId: m.params.requestId }), late);
    });
  }
  await p.cdp('Emulation.setUserAgentOverride', { userAgent: UA, platform: 'iPhone' });
  await p.cdp('Emulation.setDeviceMetricsOverride', { width: W, height: H, deviceScaleFactor: DPR, mobile: true });
  await p.cdp('Emulation.setTouchEmulationEnabled', { enabled: true, maxTouchPoints: 5 });
  p.ev = async x => (await p.cdp('Runtime.evaluate', { expression: x, returnByValue: true })).result?.result?.value;
  p.touch = (type, x, y) => p.cdp('Input.dispatchTouchEvent', { type, touchPoints: type === 'touchEnd' ? [] : [{ x, y, id: 1, radiusX: 6, radiusY: 6, force: 1 }] });
  p.tap = async (x, y) => { await p.touch('touchStart', x, y); await sleep(60); await p.touch('touchEnd'); };
  p.shot = async file => {
    const r = await p.cdp('Page.captureScreenshot', { format: 'jpeg', quality: 82, clip: { x: 0, y: 0, width: W, height: H, scale: 2 / DPR } });
    if (r.result?.data) { fs.writeFileSync(file, Buffer.from(r.result.data, 'base64')); return true; }
    p.shotFails = (p.shotFails || 0) + 1; return false;   // (tur1: a hung page times the capture out; the note says so)
  };
  p.close = async () => { try { await Promise.race([p.cdp('Page.close'), sleep(2000)]); } catch { } try { ws.close(); } catch { } };
  return p;
}

/* PM_142 --akis --menu: after the last level, the menu as a player reaches it (Next, the next level, pause, Quit, Evet)
   and its four tabs, each 0.7 s after the tap (what shows at once) and 6 s after (the pictures in): <out>/menu/. */
async function menuShots(p, dir) {
  fs.mkdirSync(dir, { recursive: true });
  const wait = async (ok, ms) => { for (let t = 0; t < ms; t += 250) { if (p.state && ok(p.state)) return true; await sleep(250); } return false; };
  const mid = r => [r[0] + r[2] / 2, r[1] + r[3] / 2];
  const got = { steps: [] };
  const n = p.state.win && p.state.win.next;
  if (n) await p.tap(...mid(n));
  for (let i = 0; i < 12 && !(p.state.mode === 'play' && p.state.pause); i++) {
    await sleep(1500);
    if (p.state.mode === 'win' && p.state.win && p.state.win.next) await p.tap(...mid(p.state.win.next));
    const ok = p.state.mode === 'card' && (p.state.cbtn || []).find(b => b[0] === 'ok');   // a card before the level: OK
    if (ok) await p.tap(ok[1] + ok[3] / 2, ok[2] + ok[4] / 2);
  }
  got.steps.push('sonraki bölüm ' + (p.state.lv || '?'));
  await sleep(2500);
  if (p.state.pause) {
    await p.tap(...mid(p.state.pause)); await wait(st => st.card === 'pause', 6000); await sleep(500);
    const quit = (p.state.cbtn || []).find(b => b[0] === 'menu');
    if (quit) { await p.tap(quit[1] + quit[3] / 2, quit[2] + quit[4] / 2); await wait(st => st.card === 'quit126', 6000); await sleep(500); }
    const yes = (p.state.cbtn || []).find(b => b[0] === 'quit');
    if (yes) await p.tap(yes[1] + yes[3] / 2, yes[2] + yes[4] / 2);
  }
  got.menu = await wait(st => st.mode === 'menu' && st.strip, 20000);
  if (!got.menu) {
    got.steps.push('menü açılmadı: ' + JSON.stringify(p.state).slice(0, 200));
    console.log('[yeni] menü: ' + JSON.stringify(got)); fs.writeFileSync(path.join(dir, 'menu.json'), JSON.stringify(got, null, 1));
    return got;
  }
  const late = +opt('sahnegec', 0);
  await sleep(late ? 300 : 3500); await p.shot(path.join(dir, '0_ev.jpg'));
  const strip = p.state.strip, y = strip[1] + strip[3] * .62;
  // --sahnegec: Jiggles first, at once (its picture not yet in), and a frame once the picture has come
  const tabs = late ? [[2, 'jiggles'], [1, 'koleksiyon'], [3, 'basarilar']] : [[1, 'koleksiyon'], [2, 'jiggles'], [3, 'basarilar']];
  // the middle of tab i while tab sel is chosen, as MenuTabs.Arrange lays them out (the chosen one 1.45 quarters wide,
  // on its own quarter's middle, kept on the screen; the others share the rest): a fixed x missed Koleksiyon from Ev
  const tabMid = (sel, i) => {
    const q = .25, fw = 1.45 * q, c = Math.min(Math.max(q * (sel + .5), fw / 2), 1 - fw / 2), L = c - fw / 2, R = c + fw / 2;
    const e = [0, 0, 0, 0, 1];
    for (let k = 1; k <= sel; k++) e[k] = L * k / sel;
    for (let k = sel + 1; k < 4; k++) e[k] = R + (1 - R) * (k - sel - 1) / (3 - sel);
    e[sel] = L; e[sel + 1] = R;
    return (e[i] + e[i + 1]) / 2;
  };
  let sel = 0;
  for (const [i, name] of tabs) {
    await p.tap(2 * (strip[0] + strip[2] / 2) * tabMid(sel, i), y); sel = i;   // the strip is centred and bleeds past the screen
    await sleep(700); await p.shot(path.join(dir, `${i}_${name}_erken.jpg`));
    await sleep(5300); await p.shot(path.join(dir, `${i}_${name}.jpg`));
    if (late) { await sleep(1000 * late + 2000); await p.shot(path.join(dir, `${i}_${name}_gec.jpg`)); }
    got.steps.push(name);
  }
  got.slowScenes = p.slowScenes || 0;
  console.log('[yeni] menü: ' + JSON.stringify(got));
  fs.writeFileSync(path.join(dir, 'menu.json'), JSON.stringify(got, null, 1));
  return got;
}

const centreOf = (s, piece) => {
  const pc = s.pc.find(q => q.i === piece); if (!pc) return null;
  const [ox, oy, cell] = s.board; const xs = [], ys = [];
  for (let k = 0; k < pc.c.length; k += 2) { xs.push(pc.c[k]); ys.push(pc.c[k + 1]); }
  return { x: ox + (xs.reduce((a, b) => a + b, 0) / xs.length + .5) * cell, y: oy + (ys.reduce((a, b) => a + b, 0) / ys.length + .5) * cell, cell, cells: pc.c };
};
// the cell of the piece a player would put the finger on: the one nearest its middle, or for a pair the lesson's hand
const grabPoint = (s, piece, hand) => {
  const c = centreOf(s, piece); if (!c) return null;
  if (hand) {
    const [ox, oy, cell] = s.board;
    for (let k = 0; k < c.cells.length; k += 2) { const x0 = ox + c.cells[k] * cell, y0 = oy + c.cells[k + 1] * cell; if (hand[0] >= x0 && hand[0] <= x0 + cell && hand[1] >= y0 && hand[1] <= y0 + cell) return { x: hand[0], y: hand[1], cell }; }
  }
  if (c.cells.length > 2) { const [ox, oy, cell] = s.board; return { x: ox + (c.cells[0] + .5) * cell, y: oy + (c.cells[1] + .5) * cell, cell }; }
  return c;
};

async function gesture(p, style, at, dir, log) {
  const [ux, uy] = DIRV[dir]; const cell = at.cell;
  const g = { style, dir, down: Date.now(), touchAt: p.touches.length };
  const tp = (type, x, y) => p.post('Input.dispatchTouchEvent', { type, touchPoints: type === 'touchEnd' ? [] : [{ x, y, id: 1, radiusX: 6, radiusY: 6, force: 1 }] });
  // the moves go out on the clock (no waiting for each answer): a flick is a flick
  const path = (d, ms, k) => { const out = []; for (let i = 1; i <= k; i++) out.push([at.x + ux * d * i / k, at.y + uy * d * i / k, ms * i / k]); return out; };
  tp('touchStart', at.x, at.y);
  const t0 = Date.now();
  const run = async pts => { for (const [x, y, t] of pts) { const wait = t - (Date.now() - t0); if (wait > 0) await sleep(wait); tp('touchMove', x, y); } };
  if (style === 'hizli') await run(path(cell * 1.2, 60, 4));
  else if (style === 'yavas') {
    await sleep(120); const t1 = Date.now() - t0;
    await run(path(cell * 1.5, 700, 28).map(([x, y, t]) => [x, y, t + t1]));
    await p.cdp('Runtime.evaluate', { expression: '1' });
    g.hold = Date.now(); log.mid = p.midShot ? await p.midShot() : null; await sleep(400);
  } else await run(path(cell * 2, 150, 9));
  tp('touchEnd'); g.up = Date.now();
  await p.cdp('Runtime.evaluate', { expression: '1' });   // the queue is through
  await sleep(30);
  // the page's own times of the finger going down and up (its console clock)
  const ts = p.touches.slice(g.touchAt);
  const s0 = ts.find(x => x.ev === 'start'), e0 = ts.find(x => x.ev === 'end');
  if (s0 && e0) { g.down = s0.t; g.up = e0.t; }
  g.ms = Math.round(g.up - g.down);
  return g;
}

/* One level in one style: the run's frames, key frames and notes. */
let RUNNO = 0;
async function playRun(base, lv, style, dir, port = PORT) {
  RUNNO++;
  fs.mkdirSync(dir, { recursive: true });
  for (const f of fs.readdirSync(dir)) if (/^k\d+\.jpg$/.test(f)) fs.unlinkSync(path.join(dir, f));
  const framesDir = fs.mkdtempSync(path.join(os.tmpdir(), 'rs-yeni-f-'));
  // PM_132 §1: the same level with no lesson (&ders=0): where its board stands. Measured first, in its own
  // page, closed before the lesson page opens (a second tab left the lesson page in the background: tur1 stalled)
  const url = AKIS ? base : `${base}?c=qa&test=1&intro=0&qa=1&set=sl100&lv=${lv}${QUERY}${opt('yakala') ? '&yakala=1' : ''}`;
  let base0 = null;
  if (!AKIS && opt('kiyas', '1') !== '0') {
    const q = await newPage(port);
    await q.cdp('Page.navigate', { url: url + '&ders=0' });
    for (let i = 0; i < 240; i++) {
      await sleep(500);
      if (await q.ev(`!!document.getElementById('rs-name')`)) await q.ev(`(function(){var i=document.getElementById('rs-name-in');i.value='${NAME}';document.getElementById('rs-name-go').click();return 1})()`);
      if (q.state && q.state.mode === 'play' && q.state.board) { await sleep(900); base0 = q.state.board.slice(0, 3); break; }
    }
    await q.close();
  }
  const fresh = !(AKIS && AK.page);
  const p = fresh ? await newPage(port) : AK.page;
  if (AKIS && fresh) {
    await p.cdp('Page.addScriptToEvaluateOnNewDocument', { source: "window.rsTest = { qa: '1' };" });
    if (!opt('yakala') && !opt('gonder')) await p.cdp('Network.setBlockedURLs', { urls: ['*supabase.co*'] });   // --yakala catches them, --gonder sends
  }
  if (!fresh) { p.audits = new Map(); p.layout = {}; p.fonts = []; p.logs.length = 0; }   // this level's own
  const run = { lv, style, steps: [], gestures: [], taps: [], outcome: null, notes: [], seconds: 0, exceptions: p.exceptions, earlyAdvance: 0, rewinds: 0, showSec: null, levelSec: null, h: H };
  let kn = 0, fn = 0; const ftimes = [];
  const key = async (note, file) => { const name = `k${String(++kn).padStart(2, '0')}.jpg`; const ok = await p.shot(path.join(dir, name)); run.notes.push({ k: name, t: +((Date.now() - t0) / 1000).toFixed(1), note, step: p.state?.lesson ? p.state.lesson.key : null, ...(ok ? {} : { noShot: true }) }); return name; };
  // (tur1: was one global; with --paralel the other run's pushes took frames of this page under this label)
  p.midShot = async () => key(style === 'yavas' ? 'Parçayı parmağımla yavaşça çektim ve basılı tutuyorum.' : 'Parçayı itiyorum.');
  p.frameSink = (data, t) => { if (!fs.existsSync(framesDir)) return; fs.writeFileSync(path.join(framesDir, `f${String(fn++).padStart(5, '0')}.jpg`), Buffer.from(data, 'base64')); ftimes.push(t / 1000); };
  if (fresh) await p.cdp('Page.navigate', { url });
  let t0 = Date.now(), nameAt = Date.now();   // --akis: the menu's play button only 4 s after the name (not during the dive)
  // the page up and the level on screen
  for (let i = 0; i < 240; i++) {
    await sleep(500);
    if (await p.ev(`!!document.getElementById('rs-name')`)) { await p.ev(`(function(){var i=document.getElementById('rs-name-in');i.value='${NAME}';document.getElementById('rs-name-go').click();return 1})()`); nameAt = Date.now(); }
    if (p.state && p.state.mode === 'play' && p.state.board && (!AKIS || p.state.lv === lv)) break;
    // --akis: the menu (p140's flagless path: the name, then the menu) and no level after 4 s: its play button, above
    // the tab strip; noted, since the app's path (oyna/) goes on to level 1 by itself
    if (AKIS && i % 8 === 7 && Date.now() - nameAt > 4000 && p.state && p.state.mode === 'menu' && p.state.strip) { run.menuTaps = (run.menuTaps || 0) + 1; await p.tap(W / 2, p.state.strip[1] - 80); }
    // --akis: the win screen still up (its Next not yet taking taps): Next again every 3 s
    if (!fresh && i % 6 === 5 && p.state && p.state.mode === 'win' && p.state.win && p.state.win.next) { const n = p.state.win.next; await p.tap(n[0] + n[2] / 2, n[1] + n[3] / 2); }
    // --akis: a card before the level (p140's S43 opens with an intro card): its OK, as a player would, every 3 s
    const ok = AKIS && i % 6 === 5 && p.state && p.state.mode === 'card' && (p.state.cbtn || []).find(b => b[0] === 'ok');
    if (ok) { run.cardTaps = (run.cardTaps || 0) + 1; await p.tap(ok[1] + ok[3] / 2, ok[2] + ok[4] / 2); }
  }
  if (AKIS) run.akisLv = p.state ? p.state.lv + ' ' + p.state.id : null;   // the level the game itself opened
  await p.ev(`(function(){var s=document.createElement('style');s.textContent='#timing{display:none!important}';document.head.appendChild(s);return 1})()`);
  if (!p.state || p.state.mode !== 'play' || AKIS && p.state.lv !== lv) {
    run.outcome = 'acilmadi'; await p.shot(path.join(dir, 'acilmadi.jpg'));
    fs.writeFileSync(path.join(dir, 'acilmadi.json'), JSON.stringify({ url, state: p.state, logs: p.logs.slice(-20), exceptions: p.exceptions }, null, 1));
    AK.page = null; await p.close(); return run;
  }
  run.board0 = base0;
  await p.cdp('Page.startScreencast', { format: 'jpeg', quality: 70, maxWidth: W, maxHeight: H, everyNthFrame: 1 });
  t0 = Date.now();
  await sleep(1200);
  await key('Bölüm açıldı; bekledim.');
  let lastStep = '', stepSince = Date.now(), tappedStep = '', winAt = 0, randomTaps = 0, guard = 0;
  let resSeen = 0, resKeyAt = 0;
  while (Date.now() - t0 < MAXRUN) {
    const s = p.state; guard++;
    if (!s) { await sleep(100); continue; }
    if (s.dead) run.dead = s.dead;   // PM_140 §1a: the game's own meter (the last snapshot is the whole show)
    if (s.mode === 'play' && typeof s.time === 'number') run.timeLeft = s.time;
    if (s.part === 'practice' && s.hint != null) run.practiceHint = (run.practiceHint || 0) + 1;
    // PM_133 tur 2: a result in a lesson (a booster's effect, an exit, the red) gets its own frame 1.5 s in, so the
    // blind viewer sees what happened (tur 2: the wand's result had none, the viewer could not say its rule)
    if (!['win', 'loss', 'over', 'continue', 'menu'].includes(s.mode)) {
      const nRes = p.events.reduce((n, e) => n + (e.ev.startsWith('res+') ? 1 : 0), 0);
      if (nRes > resSeen) { resSeen = nRes; if ((s.lesson && !s.lesson.done) || (s.guide && !s.guide.free)) resKeyAt = Date.now() + 1500; }
      if (resKeyAt && Date.now() >= resKeyAt) { resKeyAt = 0; await key('Bir şey oldu; baktım.'); continue; }
    }
    if (['win', 'loss', 'over', 'continue'].includes(s.mode) || s.mode === 'menu') {
      if (s.mode === 'win' && opt('sandik', '0') === '1') {
        // PM_133 §6.2-6.3: the chest: three taps (tick, tick, the lid; the impatient: three at once, queued), then
        // the reward moment (the rewards one by one), a tap sends the gold up, then the buttons
        run.levelSec = +((Date.now() - t0) / 1000).toFixed(1);
        await sleep(300); await key('Bölüm bitti; ilk an.');
        await p.tap(W / 2, H * .1); run.taps.push({ t: Date.now() - t0, why: 'girişi geçmek için üstte dokunuş' });
        await sleep(500); await key('Girişi geçmek için ekranın üstüne bir kez dokundum.');
        await sleep(2500); await key('Dokunmadan 3 sn bekledim.');
        const ch = (p.state.win && p.state.win.chest) || null;
        const cx = ch ? ch.r[0] + ch.r[2] / 2 : W / 2, cy = ch ? ch.r[1] + ch.r[3] / 2 : H * .46;
        run.chest = { taps: [], reward: [], before: ch };
        const look = () => { const c = p.state.win && p.state.win.chest; run.chest.taps.push(c ? c.taps : null); run.chest.reward.push(c ? c.reward : null); };
        if (style === 'sabirsiz') {
          for (let i = 0; i < 3; i++) { await p.tap(cx, cy); run.taps.push({ t: Date.now() - t0, why: 'sandığa hızlı dokunuş' }); await sleep(60); }
          await sleep(150); look(); await key('Sandığa çok hızlı üç kez dokundum.');
          await sleep(500); look(); await key('Bekledim.');
        } else {
          for (let i = 1; i <= 3; i++) {
            await p.tap(cx, cy); run.taps.push({ t: Date.now() - t0, why: `sandığa ${i}. dokunuş` });
            await sleep(i < 3 ? 220 : 450); look(); await key(`Sandığa ${i}. kez dokundum.`); await sleep(i < 3 ? 200 : 0);
          }
        }
        await sleep(700); look(); await key('Ödüller çıkıyor; baktım.');
        await sleep(800); look(); await key('Bekledim.');
        await p.tap(W / 2, H * .55); run.taps.push({ t: Date.now() - t0, why: 'ödülleri toplamak için dokunuş' });
        await sleep(350); look(); await key('Ekrana dokundum.');
        await sleep(900); look(); await key('Bekledim.');
        await sleep(900); look(); await key('Bekledim.');
        run.chest.after = p.state.win ? p.state.win.chest : null;
        run.outcome = 'kazandi'; break;
      }
      if (s.mode === 'win') {
        if (!winAt) { winAt = Date.now(); run.levelSec = +((winAt - t0) / 1000).toFixed(1); await sleep(2200); await key('Bölüm bitti; ekrana baktım.'); run.win = p.state.win || null; await sleep(1800); }
        run.outcome = 'kazandi'; break;
      }
      if (s.mode === 'over') { await sleep(150); if (p.state.mode === 'over') { await sleep(1500); continue; } continue; }
      run.outcome = s.mode === 'menu' ? 'menu' : 'kaybetti:' + s.mode;
      await key('Bölüm bitti; ekrana baktım.');
      break;
    }
    if (s.mode !== 'play' || !s.board) { await sleep(120); continue; }
    // PM_130: the lesson's parts (show, then the practice) and a practice going back ("Try again!")
    if (s.part === 'practice' && run.showSec == null) {
      run.showSec = +((Date.now() - t0) / 1000).toFixed(1);
      await sleep(1100); await key('Ekran değişti; bir an bekleyip baktım.'); run.practiceKey = run.notes[run.notes.length - 1].k;
      continue;
    }
    if (s.rewinds > run.rewinds) { run.rewinds = s.rewinds; await key('“Tekrar dene!” çıktı, tahta başa döndü.'); }
    if (base0 && s.board && s.mode === 'play') {
      const d = Math.max(Math.abs(s.board[0] - base0[0]), Math.abs(s.board[1] - base0[1]), Math.abs(s.board[2] - base0[2]) * 4);
      if (d > (run.boardShift || 0)) { run.boardShift = +d.toFixed(1); run.boardShiftAt = s.lesson ? s.lesson.key : (s.part || 'oyun'); }
    }
    if (s.hammerNo != null) run.hammerNo = s.hammerNo;
    if (s.rewinding) { await sleep(150); continue; }
    // the impatient: now and then a tap somewhere (on the dark, the HUD, the board)
    if (style === 'sabirsiz' && randomTaps < 6 && rnd() < .12) {
      const x = 20 + rnd() * (W - 40), y = 120 + rnd() * (H - 260);
      await p.tap(x, y); run.taps.push({ t: Date.now() - t0, x: Math.round(x), y: Math.round(y), why: 'rastgele' }); randomTaps++;
      await sleep(150); continue;
    }
    const L = s.lesson;
    // a booster chosen (a lesson's or not): the wand's zone, then its tick; the scissors' joint; the hammer's piece
    // (a lesson step that shows its own hand for it goes first)
    // (tur1: the wand's lesson keeps its "booster" step while the hand shows its area, then its OK: the hand first)
    if (s.sel && !(L && L.shown && !L.done && L.hand && (L.tur === 'booster_hedef' || L.tur === 'booster_ret' || L.tur === 'booster'))) {
      if (s.sel.b === 'wand' && s.sel.zones && s.sel.zones.length) {
        if (s.sel.confirm) { await sleep(500); await p.tap(s.sel.confirm[0], s.sel.confirm[1]); await sleep(400); await key('Onay düğmesine dokundum.'); }
        else { const z = s.sel.zones[0]; await sleep(500); await p.tap(z[1], z[2]); await sleep(400); await key('Bir bölgeye dokundum.'); }
        await sleep(900); continue;
      }
      if (s.sel.b === 'scissors' && s.sel.joints && s.sel.joints.length) {
        const j = s.sel.joints[0]; await sleep(700); await p.tap(j[0], j[1]); run.taps.push({ t: Date.now() - t0, why: 'eklem' });
        await sleep(400); await key('Turuncu noktalardan birine dokundum.'); await sleep(900); continue;
      }
      if (s.sel.b === 'hammer') {
        const target = s.sel.target != null ? s.sel.target : s.ppiece != null ? s.ppiece : (s.best ? s.best[0] : (s.pc[0] && s.pc[0].i));
        const c = target != null ? centreOf(s, target) : null;
        if (c) { await sleep(700); await p.tap(c.x, c.y); run.taps.push({ t: Date.now() - t0, why: 'çekiç hedefi' }); await sleep(400); await key('Bir parçaya dokundum.'); await sleep(900); continue; }
      }
      await sleep(200); continue;
    }
    // level 1's guide: its intro goes on with a tap, its guided slide with the gesture, then free play
    const G = s.guide;
    if (G && !G.free) {
      if (G.intro || G.stuck) {
        // PM_131 §4.1: the stuck step ("Takıldı!") goes on with a tap, like the intro; a push there is not a guided push
        const sig = G.intro ? 'guide-intro' : 'guide-stuck';
        if (lastStep !== sig) { lastStep = sig; stepSince = Date.now(); run.steps.push({ t: +((Date.now() - t0) / 1000).toFixed(2), tur: 'rehber', key: G.intro ? 'intro' : 'stuck', text: '' }); await sleep(GUIDE_READ); await key('Yeni bir şey çıktı; okudum, bekledim.'); continue; }
        if (Date.now() - stepSince > (style === 'sabirsiz' ? 100 : 1200)) { await p.tap(W / 2, H * .62); run.taps.push({ t: Date.now() - t0, why: 'açıklamayı geçmek için dokunuş' }); stepSince = Date.now() + 2000; }
        await sleep(200); continue;
      }
      if (G.wait || G.piece == null) { await sleep(150); continue; }
      const sig = `guide-${G.piece}-${G.dir}`;
      if (lastStep !== sig) { lastStep = sig; stepSince = Date.now(); run.steps.push({ t: +((Date.now() - t0) / 1000).toFixed(2), tur: 'rehber', key: sig, text: '' }); await sleep(GUIDE_READ); await key('Yeni bir şey çıktı; okudum, bekledim.'); continue; }
      const at = grabPoint(s, G.piece);
      if (!at) { await sleep(150); continue; }
      await sleep(style === 'yavas' ? 900 : 450);
      const g = await gesture(p, style, at, G.dir, {});
      g.piece = G.piece; g.lesson = sig; g.guide = s.strips ? s.strips[1] : 0; run.gestures.push(g);
      await sleep(220); await key(`Parmağı kaldırdım (${styleName(style)}, işaretli parça, ${dirName(G.dir)}).`);
      await sleep(900); continue;
    }
    if (L) {
      // PM_133 (tur 2): a step held by the tempo gate shows later than it starts; its frame once it shows
      const sig = `${L.at}:${L.key}:${L.done}:${L.shown ? 1 : 0}`;
      if (sig !== lastStep) {
        lastStep = sig; stepSince = Date.now();
        if (!L.done && L.shown) run.steps.push({ t: +((Date.now() - t0) / 1000).toFixed(2), at: L.at, of: L.of, tur: L.tur, key: L.key, text: L.text || '', button: !!L.button, tap: !!L.tap, gate: L.gate != null ? L.gate : null, scene: L.scene || null });
        if (!L.done && L.shown) {
          if (style === 'sabirsiz') {   // taps the box at once, twice
            const b = L.box || [40, 300, 300, 120];
            const gateAtTap = +((p.state && p.state.lesson && p.state.lesson.gate) || 0);   // the game's own "taps count in … s"
            await p.tap(b[0] + b[2] / 2, b[1] + b[3] / 2); await sleep(90); await p.tap(W / 2, H * .55);
            run.taps.push({ t: Date.now() - t0, why: 'kutu çıkar çıkmaz iki dokunuş' });
            await sleep(250);
            // PM_130 §2.1: a tap in the first 0.6 s does not go on (a step with a move never goes on from a tap)
            const now = p.state && p.state.lesson;
            // (tur1: was the tester's own clock from when it first saw the step, late by a frame or two: 0.63 s steps counted as early;
            // now the game's gate: both taps (~0.21 s) fell before it opened and the step still went on)
            if (now && (now.at !== L.at || now.done) && L.tur !== 'surukle' && L.tur !== 'hata' && gateAtTap > .25) run.earlyAdvance++;
            await key('Kutu çıkar çıkmaz iki kez ekrana dokundum.');
            // PM_140 §3: then another piece (not the one the step shows): taken or refused, and how long until one was taken
            const sNow = p.state, Lnow = sNow && sNow.lesson;
            if (Lnow && !Lnow.done && sNow.pc) {
              const own = L.move ? L.move[0] : -1;
              const other = sNow.pc.find(q => q.e && q.e.length && !q.n && q.i !== own);
              if (other) {
                const lockAt = sNow.dead ? sNow.dead.lock : '';
                const at2 = grabPoint(sNow, other.i);
                if (at2) {
                  const tTry = Date.now() - t0;
                  const g2 = await gesture(p, 'duz', at2, other.e[0], {});
                  g2.piece = other.i; g2.lesson = L.key + ':baska'; g2.guide = 0; run.gestures.push(g2);
                  await sleep(500);
                  const gone = !(p.state.pc || []).find(q => q.i === other.i);
                  (run.tries = run.tries || []).push({ t: +(tTry / 1000).toFixed(2), key: L.key, tur: L.tur, piece: other.i, lock: lockAt, left: gone, since: +((tTry - (stepSince - t0)) / 1000).toFixed(2) });
                  await key(gone ? 'Başka bir parçayı ittim; çıktı.' : 'Başka bir parçayı ittim; olmadı.');
                }
              }
            }
          } else { await sleep(650); await key('Yeni bir şey çıktı; okudum, bekledim.'); }
          continue;
        }
      }
      if (!L.shown || L.done) { await sleep(120); continue; }
      const waited = Date.now() - stepSince;
      // tur1: "serbest" is the player's own move (the lock's last move; the clock's "take a piece out now"), not a
      // box to tap away: read it, then play the board like free play (no hand, so any piece that gets out)
      if (L.tur === 'serbest' && !s.sel && !s.fx) {
        if (waited < (style === 'sabirsiz' ? 300 : 900)) { await sleep(120); continue; }
        let mv = L.move || s.best;
        if (!mv) { const pc = s.pc.find(q => q.e && q.e.length && !q.n); if (pc) mv = [pc.i, pc.e[0]]; }
        const at = mv ? grabPoint(s, mv[0]) : null;
        if (!at) { await sleep(150); continue; }
        await sleep(style === 'yavas' ? 700 : 300);
        const g = await gesture(p, style, at, mv[1], {});
        g.piece = mv[0]; g.lesson = L.key; g.guide = s.strips ? s.strips[1] : 0; run.gestures.push(g);
        await sleep(220); await key(`Parmağı kaldırdım (${styleName(style)}, kendi seçtiğim parça, ${dirName(mv[1])}).`);
        await sleep(570); continue;
      }
      if (L.tur === 'surukle' || L.tur === 'hata') {
        const at = grabPoint(s, L.move[0], L.hand);
        if (!at) { await sleep(150); continue; }
        await sleep(style === 'yavas' ? 900 : 450);
        const g = await gesture(p, style, at, L.move[1], {});
        g.piece = L.move[0]; g.lesson = L.key; g.guide = s.strips ? s.strips[1] : 0; run.gestures.push(g);
        await sleep(220); await key(`Parmağı kaldırdım (${styleName(style)}, işaretli parça, ${dirName(L.move[1])}).`);
        // PM_136: a jam's red comes after the bump; the frame 0.22 s after the release missed it
        if (L.tur === 'hata') { await sleep(600); await key('Bir an sonra parçaya baktım.'); }
        else await sleep(570);
        continue;
      }
      if (L.tur === 'booster' && L.slot) { await sleep(600); await p.tap(L.slot[0], L.slot[1]); run.taps.push({ t: Date.now() - t0, why: 'yuva' }); await sleep(500); await key('Işıklı düğmeye dokundum.'); await sleep(400); continue; }
      if ((L.tur === 'booster_hedef' || L.tur === 'booster_ret' || (L.tur === 'booster' && s.sel)) && L.hand) { await sleep(600); await p.tap(L.hand[0], L.hand[1]); run.taps.push({ t: Date.now() - t0, why: 'hedef' }); await sleep(600); await key('Elin gösterdiği yere dokundum.'); await sleep(1000); await key('Bir an sonra tahtaya baktım.'); await sleep(700); await key('Biraz daha baktım.'); continue; }
      // an explanation: its button if it has one, else a tap anywhere once it takes taps (or it goes on by itself)
      if (L.button) { if (waited > 900) { await p.tap(L.button[0], L.button[1]); run.taps.push({ t: Date.now() - t0, why: 'düğme' }); await sleep(500); } else await sleep(150); continue; }
      // PM_130: no button; a tap anywhere once the player has read it (the impatient: at once and again)
      const read = style === 'sabirsiz' ? 300 : 1200;   // the plan's critique 7: read 1.2 s, the impatient at once
      if (tappedStep !== sig && waited > read) {
        tappedStep = sig; await p.tap(W / 2, H * .62); run.taps.push({ t: Date.now() - t0, why: 'açıklamayı geçmek için dokunuş' });
        await sleep(450); continue;
      }
      if (waited > read + 1000 && tappedStep === sig) { tappedStep = ''; stepSince = Date.now() - read; }
      await sleep(150); continue;
    }
    if (s.fx) { await sleep(200); continue; }
    // PM_132 §3: the booster lesson's practice: once, by the player's own choice (the clock once time runs low)
    if (s.pb && s.pslot && !run.ownUse && s.pstock > 0 && !s.sel && (s.pb !== 'clock' || s.time <= 9)) {
      await sleep(style === 'sabirsiz' ? 200 : 700);
      await p.tap(s.pslot[0], s.pslot[1]); run.ownUse = { b: s.pb, t: +((Date.now() - t0) / 1000).toFixed(1), time: s.time };
      run.taps.push({ t: Date.now() - t0, why: 'kendi booster kullanımı' });
      await sleep(500); await key('Uygulamada güçlendiriciyi kendim seçtim.'); await sleep(300); continue;
    }
    // PM_132 §2 (--cekic 1, a normal level such as 30): the hammer on a bomb, a lock (both refused) and one end of
    // a chain (that end breaks, "Zincir koptu!"), a frame after each
    if (opt('cekic', '0') === '1' && !run.hammerDone && !s.lesson && s.bar && s.bar.hammer) {
      run.hammerDone = true; run.hammerHits = [];
      await sleep(900);
      const cellPt = (q, k = 0) => ({ x: s.board[0] + (q.c[k] + .5) * s.board[2], y: s.board[1] + (q.c[k + 1] + .5) * s.board[2] });
      await p.tap(s.bar.hammer[0], s.bar.hammer[1]); run.taps.push({ t: Date.now() - t0, why: 'çekiç' });
      await sleep(700); await key('Çekici seçtim.');
      for (const [pick, note] of [[q => q.f, 'Bombaya vurdum.'], [q => q.n, 'Kilitli parçaya vurdum.'], [q => q.c.length > 2 && !q.n && !q.f, 'Zincirli parçanın bir ucuna vurdum.']]) {
        const q = p.state.pc.find(pick); if (!q) { run.hammerHits.push({ note, missing: true }); continue; }
        const pt = cellPt(q); const left = p.state.left, no = p.state.hammerNo;
        await p.tap(pt.x, pt.y); run.taps.push({ t: Date.now() - t0, x: Math.round(pt.x), y: Math.round(pt.y), why: note });
        await sleep(450); await key(note); await sleep(1300);
        run.hammerHits.push({ note, piece: q.i, refused: (p.state.hammerNo || 0) > (no || 0), left: [left, p.state.left], still: !!p.state.pc.find(x => x.i === q.i) });
        await key('Bekledim.');
      }
      continue;
    }
    // free play: the careful player's move (a player who reads the board and the strips)
    let move = s.best;
    if (!move) { const pc = s.pc.find(q => q.e && q.e.length && !q.n); if (pc) move = [pc.i, pc.e[0]]; }
    if (!move) { await sleep(200); continue; }
    const at = grabPoint(s, move[0]);
    if (!at) { await sleep(150); continue; }
    await sleep(style === 'yavas' ? 700 : style === 'hizli' ? 250 : 420);
    const before = p.state.moves;
    const g = await gesture(p, style, at, move[1], {});
    g.piece = move[0]; g.lesson = null; g.guide = s.strips ? s.strips[1] : 0; run.gestures.push(g);
    if (run.gestures.filter(x => !x.lesson).length <= 2) { await sleep(220); await key(`Parmağı kaldırdım (${styleName(style)}, ${dirName(move[1])}).`); await sleep(280); }
    else await sleep(500);
    if (p.state.moves === before) { await sleep(300); }
  }
  if (!run.outcome) run.outcome = 'sure_doldu';
  if (p.state && p.state.t133) run.t133 = p.state.t133;
  if (p.state && p.state.stock) run.stock = p.state.stock;
  await p.cdp('Page.stopScreencast'); p.frameSink = null;
  run.seconds = +((Date.now() - t0) / 1000).toFixed(1);
  // the strips: for each gesture, when the first showed (after the finger went down) and when the last was gone
  const evs = p.events;
  for (const g of run.gestures) {
    const born = evs.find(e => e.ev.startsWith('strip+') && e.t >= g.down - 5 && e.t <= g.up + 250);
    const gone = evs.find(e => e.ev.startsWith('strip-') && e.t >= g.up - 5);
    g.strip = !!born;
    g.bornMs = born ? Math.round(born.t - g.down) : null;
    g.afterMs = born && gone ? Math.round(gone.t - g.up) : null;
    g.shownMs = born && gone ? Math.round(gone.t - born.t) : null;
    // the strip's own: full after the release (ms), down to half (ms), white or red (the first strip released after the finger went up)
    const hold = evs.find(e => e.ev.startsWith('strip-hold ') && e.t >= g.up - 5 && e.t <= g.up + 1500);
    if (hold) { const [, full, half, kind] = hold.ev.split(' '); g.holdMs = +full; g.halfMs = +half; g.holdKind = kind; }
  }
  // PM_131 §1, the touch test: every guided push pressed the piece's middle; the game's own log says what lay over
  // that point and whether a drag began. Over something and no drag of the wanted piece: the lesson swallowed it.
  run.touch = [];
  run.evTap = evs.filter(e => /^(tapq|tapgo|res\+|txt)/.test(e.ev)).map(e => [Math.round(e.t), e.ev]);
  // PM_137 §3: seconds from a move's result ending to its "Great!" (the game logs it; >= 0 = after the piece stopped)
  run.praiseGap = evs.filter(e => e.ev.startsWith('praise gap=')).map(e => +e.ev.slice(11));
  for (const [gi, g] of run.gestures.entries()) {
    if (!g.lesson || /:baska$/.test(g.lesson)) continue;   // PM_140: the impatient player's other piece is its own column (tries)
    // PM_140: the game's log may come late under load (once 13 düz: no line in 400 ms, the piece still left): until 1 s
    // or the next press, whichever first
    const end = Math.min(g.down + 1000, run.gestures[gi + 1] ? run.gestures[gi + 1].down - 30 : Infinity);
    const d = p.dokun.find(x => x.t >= g.down - 30 && x.t <= end);
    const grab = p.grabs.find(x => x.t >= g.down - 30 && x.t <= end);
    // PM_133 tur 2: a tap step's card over the piece (level 1's stuck card) takes the touch as its tap (now, or kept
    // until its scene has played): the touch did the step's job, not swallowed
    const took = evs.find(e => (e.ev.startsWith('tapq') || e.ev.startsWith('tapgo')) && e.t >= g.down - 30 && e.t <= g.up + 400);
    const swallowed = !took && (!grab || (d && d.want >= 0 && grab.piece !== d.want));
    run.touch.push({ step: g.lesson, piece: g.piece, over: d ? d.over : null, want: d ? d.want : null, grab: grab ? grab.piece : null, took: took ? took.ev : null, swallowed });
  }
  // PM_133 §1: "show first, then tell": every new text after a result waits >= 1.0 s from its end ("txt key gap=s":
  // -1 = during a result, n = no result since the last text); a non-praise line showing during a result (boxres)
  run.tempo = []; run.reds = []; run.results = [];
  let lastRes = '', resAt = null;
  for (const e of evs) {
    const at = +((e.t - t0) / 1000).toFixed(2);
    if (e.ev.startsWith('res+ ')) { if (resAt == null) resAt = at; }
    else if (e.ev.startsWith('res- ')) { const [, k, d] = e.ev.split(' '); lastRes = k; if (k === 'red') run.reds.push(+d); run.results.push([resAt != null ? resAt : +(at - +d).toFixed(2), at, k]); resAt = null; }
    else if (e.ev.startsWith('txt ')) {
      const m = e.ev.match(/^txt (\S+) gap=(\S+)/); if (!m) continue;
      const gap = m[2] === 'n' ? null : +m[2];
      run.tempo.push({ t: at, key: m[1], gap, after: gap == null ? '' : lastRes, crit: gap != null && (gap < 0 || gap > .3 + 1e-6) });   // PM_140 §1b.1: <= 0.3 s after the result (PM_133's >= 1.0 s is gone)
    }
    else if (e.ev.startsWith('boxres ')) run.tempo.push({ t: at, key: 'kutu sonuç sırasında', gap: -1, after: e.ev.slice(7), crit: true });
  }
  run.audit = [...p.audits.values()];
  run.pm138 = p.logs.filter(l => /^\[(kazan138|qa-box138)\]/.test(l.line)).map(l => l.line);   // PM_138: the win screen's fit, the slim line
  if (p.layoutAll) run.layoutAll = p.layoutAll;
  if (p.boxLog) run.boxLog = p.boxLog;
  run.layout = p.layout;
  run.fonts = p.fonts;
  // the run's GIF (260 px, 8 fps), by the frames' own times
  const gifDir = path.join(path.dirname(path.dirname(dir)), 'gif');
  if (opt('gif', '1') !== '0' && ftimes.length > 2) {
    fs.mkdirSync(gifDir, { recursive: true });
    fs.writeFileSync(path.join(framesDir, 'times.json'), JSON.stringify(ftimes));
    try { await run$('python', ['-I', path.join(ROOT, 'Tools/gif_encode.py'), framesDir, path.join(gifDir, `${lv}_${style}.gif`), opt('fps', '8'), opt('gifw', '260')]); run.gif = `gif/${lv}_${style}.gif`; } catch (e) { run.gif = 'hata: ' + e.message.slice(0, 80); }
  }
  run.frames = ftimes.length;
  try { fs.rmSync(framesDir, { recursive: true, force: true }); } catch { }
  fs.writeFileSync(path.join(dir, 'run.json'), JSON.stringify(run, null, 1));
  fs.writeFileSync(path.join(dir, 'KARELER.md'), `# ${lv}. bölüm, ${styleName(style)}\n\n` + run.notes.map(n => `- ${n.k} (${n.t} sn): ${n.note}`).join('\n') + '\n');
  // PM_142 --akis: a won level goes on with its win screen's Next (the next level in the same page)
  const nx = AKIS && run.outcome === 'kazandi' && lv !== LEVELS[LEVELS.length - 1] && p.state && p.state.win && p.state.win.next;
  if (nx) { await sleep(600); await p.tap(nx[0] + nx[2] / 2, nx[1] + nx[3] / 2); AK.page = p; }
  else {
    if (AKIS && run.outcome === 'kazandi' && args.includes('--menu')) run.menu = await menuShots(p, path.join(OUT, 'menu'));
    AK.page = null; await p.close();
  }
  return run;
}
const styleName = s => ({ hizli: 'hızlı fiske', duz: 'düz itiş', yavas: 'yavaş çekme', sabirsiz: 'sabırsız' })[s] || s;
const dirName = d => ({ L: 'sola', R: 'sağa', U: 'yukarı', D: 'aşağı' })[d] || d;

/* The blind watcher's set for a level: <= 18 frames over the four runs, renamed k01.., with what I did. */
function summary(lv, runs, lvDir) {
  const oz = path.join(lvDir, 'ozet');
  fs.rmSync(oz, { recursive: true, force: true }); fs.mkdirSync(oz, { recursive: true });
  const pick = [];
  // a frame "while pushing" is real only with its own release right after it (tur1: with the old global hook the
  // other run's pushes took frames of this page under that label)
  const real = r => r.notes.filter((n, i) => {
    if (n.noShot) return false;
    if (!/itiyorum|basılı tutuyorum/.test(n.note)) return true;
    const nx = r.notes[i + 1];
    return !!nx && /kaldırdım/.test(nx.note) && nx.t - n.t < 2;
  });
  const main = runs.find(r => r.style === 'duz') || runs[0];
  // (tur1, Codex 6: the cap cut the unaided practice off) the lesson's frames (<= 10), then the practice's first three
  // and its last two (the win), then one frame from each other style (<= 3): <= 18
  const mainNotes = real(main);
  const firstFree = mainNotes.findIndex((n, i) => n.step == null && mainNotes.slice(0, i).some(m => m.step != null));
  let lessonN = firstFree < 0 ? mainNotes : mainNotes.slice(0, firstFree);
  let practiceN = firstFree < 0 ? [] : mainNotes.slice(firstFree);
  if (practiceN.length > 5) practiceN = [...practiceN.slice(0, 3), ...practiceN.slice(-2)];
  const others = [];
  for (const r of runs) {
    if (r === main) continue;
    const firstRelease = real(r).find(n => /kaldırdım|basılı|dokundum/.test(n.note));
    if (firstRelease) others.push({ style: r.style, ...firstRelease });
  }
  if (firstFree < 0 && lessonN.length > 15) lessonN = [...lessonN.slice(0, 12), ...lessonN.slice(-3)];
  else if (firstFree >= 0 && lessonN.length > 10) lessonN = lessonN.slice(0, 10);
  for (const n of [...lessonN, ...practiceN]) pick.push({ style: main.style, ...n });
  pick.push(...others.slice(0, 3));
  const chosen = pick.slice(0, 18);
  const lines = [`# ${lv}. bölüm: kareler (ne yaptığım)`, ''];
  chosen.forEach((c, i) => {
    const name = `k${String(i + 1).padStart(2, '0')}.jpg`;
    fs.copyFileSync(path.join(lvDir, c.style, c.k), path.join(oz, name));
    lines.push(`- ${name}: [${styleName(c.style)} oynayışı, ${c.t} sn] ${c.note}`);
  });
  fs.writeFileSync(path.join(oz, 'KARELER.md'), lines.join('\n') + '\n');
}

function tempo140(all) {
  const L = ['', '## Ders temposu (PM_140, oyunun ölçeri, &qa=1)', '',
    '| Bölüm | Tarz | Ölü sn | Neden (sn) | Tepki sn | Ölü + tepki | Açılış donması sn | Zorunlu sn | Dokun sn | Serbest sn | En uzun aralık sn | Başka parça: çıktı / olmadı | Gösterim sn | Kalan süre | Uygulamada ipucu |',
    '|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|'];
  for (const r of all) {
    const d = r.dead; let zor = 0, tap = 0, open = 0, gap = 0, res = 0;
    if (d) for (const st of d.steps) { zor += st.zorunlu || 0; tap += (st.tap || 0) + (st.kapi_tahta || 0); open += st.open || 0; res += st.sonuc || 0; if (st.gap != null) gap = Math.max(gap, st.gap); }
    // (a build before PM_140's meter counted "sonuc" as dead; the last one counts a frame over 0.25 s as "donma": all of it
    // in the first step, the fresh page's first draw, the same with the lessons off: shown apart)
    const frozen = d ? (d.by.donma || 0) : 0;
    const deadOnly = d ? d.t - (d.by.sonuc || 0) - frozen : 0, resAll = res;
    const by = d ? Object.entries(d.by).filter(([k, v]) => v >= .05 && k !== 'sonuc' && k !== 'donma').map(([k, v]) => `${k} ${v.toFixed(2)}`).join(', ') : '–';
    const tries = r.tries || []; const ok = tries.filter(x => x.left).length;
    L.push(`| ${r.lv} | ${styleName(r.style)} | ${d ? deadOnly.toFixed(2) : '–'} | ${by || '–'} | ${d ? resAll.toFixed(2) : '–'} | ${d ? (deadOnly + resAll).toFixed(2) : '–'} | ${d ? frozen.toFixed(2) : '–'} | ${zor.toFixed(1)} | ${tap.toFixed(1)} | ${open.toFixed(1)} | ${d ? gap.toFixed(2) : '–'} | ${tries.length ? `${ok} / ${tries.length - ok}` : '–'} | ${r.showSec ?? '–'} | ${r.timeLeft ?? '–'} | ${r.practiceHint ? 'evet' : 'yok'} |`);
  }
  L.push('', '- **Ölü:** dokunuşların hiçbiri işe yaramıyor ve oyuncunun hamlesi oynamıyor.',
    '- **Açılış donması:** 0,25 sn’den uzun kareler. Hepsi ilk adımda, sayfa yeni açılmışken: taze sayfada doğrudan bağlantıyla açılan bölümün ilk çizimi (ders kapalıyken de aynı, oyunun kendi işi 15 ms) ve testçinin ilk ekran görüntüleri. Ders ölüsüne katılmaz.',
    '- **Tepki:** engelin hamleye cevabı (kilidin kırılması, çıkıntının erimesi, patlama, reddin sarsılması). Hamle animasyonunun parçası sayılır (plan, Codex 2), ölüye katılmaz; "Ölü + tepki" ikisinin toplamı.',
    '- **Zorunlu:** yalnız adımın parçası.',
    '- **Dokun:** dokunuş geçiriyor.',
    '- **Aralık:** hamlenin animasyonu bittikten sonra yeni yazıya kadar.',
    '- **Başka parça:** sabırsız tarz her ders adımında önce başka bir parçayı itti.');
  for (const r of all) for (const x of (r.tries || [])) if (!x.left) L.push(`  - ${r.lv} ${styleName(r.style)}: ${x.key} (${x.tur}), adımın ${x.since} sn'sinde, durum ${x.lock || '?'}: olmadı`);
  return L;
}

function table(all) {
  const L = ['# Yeni oyuncu testi: ölçümler', '', `Build: ${opt('site', opt('local', 'Builds/publish/br'))} ${opt('path', '')} · ${new Date().toISOString().slice(0, 16)} · ${W}×${H}, 3x, dokunmatik, iPhone ajanı`, '',
    '| Bölüm | Tarz | Sonuç | Gösterme sn | Bölüm sn | Ders adımı | Erken geçen | Tekrar dene | Hareket | Şerit çıkan | Şerit HİÇ çıkmayan | Şerit doğuş ms (ort.) | Bırakınca kalma ms (ort. / en az) | Bırakınca tam opak ms (en az) | En uzun hareket sn | Hata | Yutulan dokunuş | Yerleşim çakışması | Font | Tahta kayması pt (ders=0 ile) | Kendi booster | Çekiç reddi | Metin aralığı en az sn | Tempo KRİTİK | İpucu | Kırmızı sn | Stok |', '|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|'];
  for (const r of all) {
    const g = r.gestures.filter(x => !x.guide);
    const shown = g.filter(x => x.strip);
    const avg = a => a.length ? Math.round(a.reduce((s, v) => s + v, 0) / a.length) : '–';
    const after = shown.filter(x => x.afterMs != null).map(x => x.afterMs);
    L.push(`| ${r.lv} | ${styleName(r.style)} | ${r.outcome} | ${r.showSec ?? '–'} | ${r.levelSec ?? r.seconds} | ${r.steps.length} | ${r.earlyAdvance ?? 0} | ${r.rewinds ?? 0} | ${r.gestures.length} | ${shown.length}/${g.length} | ${g.length - shown.length} (%${g.length ? Math.round(100 * (g.length - shown.length) / g.length) : 0}) | ${avg(shown.map(x => x.bornMs))} | ${avg(after)} / ${after.length ? Math.min(...after) : '–'} | ${(h => h.length ? Math.min(...h) : '–')(g.filter(x => x.holdMs != null).map(x => x.holdMs))} | ${r.gestures.length ? (Math.max(...r.gestures.map(x => x.up - x.down)) / 1000).toFixed(1) : '–'} | ${r.exceptions.length} | ${(r.touch || []).filter(x => x.swallowed).length}/${(r.touch || []).length} | ${(r.audit || []).length} | ${(r.fonts || []).length} | ${r.board0 ? (r.boardShift ? `**${r.boardShift}** (${r.boardShiftAt})` : '0') : '–'} | ${r.ownUse ? `${r.ownUse.b} @${r.ownUse.t} sn` : '–'} | ${r.hammerNo ?? 0} | ${(t => t.length ? Math.min(...t).toFixed(2) : '–')((r.tempo || []).filter(x => x.gap != null && x.gap >= 0).map(x => x.gap))} | ${((r.dead && r.dead.steps) || []).filter(x => x.gap != null && x.gap > .3 + 1e-6).length + (r.tempo || []).filter(x => x.gap != null && x.gap < 0).length} | ${r.t133 ? r.t133.soft : '–'} | ${(r.reds || []).map(x => x.toFixed(1)).join(' ') || '–'} | ${r.stock ? Object.entries(r.stock).map(([k, v]) => k[0] + v).join(' ') : '–'} |`);
  }
  L.push('', '"Şerit çıkan": önceden çizili şerit olmayan hareketlerde, parmak inip kalktıktan 250 ms sonrasına kadar ekranda bir şerit (opaklık > %2) çizildi mi. Çizilmesi gözle görüldüğü anlamına gelmez (kısa, soluk olabilir); "HİÇ çıkmayan" o hareketlerde hiç şerit yok demek.',
    'Kalma: parmak kalktıktan ekrandaki son şerit kaybolana kadar; sıradaki hareket 1 sn içinde başlarsa onun şeridiyle birleşir (üst sınır, şeridin kendi süresi değil).',
    'Gösterme: bölüm açılışından uygulamanın başına (karartma kalktı); bölüm: açılıştan kazanmaya, oyuncunun okuma beklemeleri dahil. Erken geçen: 0,6 sn dolmadan bir dokunuşla geçen açıklama adımı (0 olmalı). Tekrar dene: uygulamada kaybedip başa dönme. En uzun hareket: parmak inişinden kalkışına (yavaş çekme ~1,3 sn; 3 sn üstü takılma).', '');
  L.push('## Ders adımları ve yazılar', '');
  for (const r of all) if (r.style === 'duz' && r.steps.length) {
    L.push(`**${r.lv}. bölüm:**`);
    for (const s of r.steps) L.push(`- ${s.t} sn · ${s.tur}${s.button ? ' (düğmeli)' : ''}${s.tap ? ' (dokun, ' + s.gate + ' sn sınır)' : ''}${s.scene ? ' · sahne ' + s.scene : ''}: "${s.text}"`);
    L.push('');
  }
  // PM_131 §1: the three zero-tolerance checks, every finding listed (KRİTİK: a swallowed touch, a missing letter;
  // a layout overlap of the lesson's own things is KRİTİK on a lit piece, its way, the hand or a box, else ÖNEMLİ)
  L.push('## PM_131 sıfır tolerans: dokunma, yerleşim, font', '');
  let any = false;
  for (const r of all) {
    for (const t of (r.touch || []).filter(x => x.swallowed && !/:baska$/.test(x.step))) { any = true; L.push(`- KRİTİK dokunma: ${r.lv}. bölüm ${styleName(r.style)}, adım ${t.step}: parça ${t.piece} basıldı, sürükleme başlamadı (üstte: ${(t.over || []).join(', ') || '–'}; tutulan ${t.grab ?? 'yok'})`); }
    for (const f of (r.fonts || [])) { any = true; L.push(`- KRİTİK font: ${r.lv}. bölüm ${styleName(r.style)}: ${f}`); }
  }
  const seen = new Set();
  for (const r of all) for (const a of (r.audit || [])) {
    const k = r.lv + '|' + a.step + '|' + a.item.replace(/ \d+x\d+$| \d+$/, '');
    if (seen.has(k)) continue; seen.add(k); any = true;
    const crit = /x(lit|path|hand|box|task|bomb)\d*\b|^hand/.test(a.item);   // PM_140: the praise over a box or the task box, the bomb scene over a bomb
    L.push(`- ${crit ? 'KRİTİK' : 'ÖNEMLİ'} yerleşim: ${r.lv}. bölüm, adım ${a.step || '–'}: ${a.item}`);
  }
  if (!any) L.push('- Bulgu yok (yutulan dokunuş 0, yerleşim çakışması 0, eksik harf 0).');
  L.push('');
  // PM_133 §1: the tempo, every text in order with its gap after the last result
  L.push('## PM_140 tempo: sonuç bitti → yeni metin (≤ 0,3 sn; üstü ya da sonuç sırasında KRİTİK)', '');
  let anyT = false;
  // a line during a result (the game's own log), and the meter's gap: from the end of the move and its answer to the
  // next line, only while the player could do nothing (a free board in between is no wait: the clock lesson's freeze)
  for (const r of all) for (const st of ((r.dead && r.dead.steps) || []).filter(x => x.gap != null && x.gap > .3 + 1e-6)) { anyT = true; L.push(`- KRİTİK tempo: ${r.lv}. bölüm ${styleName(r.style)}: "${st.k}" hamleden ${st.gap.toFixed(2)} sn sonra (ölçer)`); }
  for (const r of all) for (const t of (r.tempo || []).filter(x => x.gap != null && x.gap < 0)) { anyT = true; L.push(`- KRİTİK tempo: ${r.lv}. bölüm ${styleName(r.style)}, ${t.t} sn: "${t.key}" sonuçtan (${t.after}) ${t.gap < 0 ? 'bitmeden' : t.gap.toFixed(2) + ' sn sonra'} çıktı`); }
  if (!anyT) L.push('- Bulgu yok: her yeni metin sonuç bittikten sonra, ≤ 0,3 sn içinde.');
  // PM_140 tur 1 (Codex 3 read 18's "0.33" as a late line): the list's number counts from the last result, also for a
  // line no move brought (the clock lesson's freeze ending, the wand's refusal after a tap); the check is the meter's
  L.push('- Listedeki sayı son sonucun bitişinden bu yana. Hamlenin getirmediği yazılarda (saat dersinde donmanın bitişi, değneğin reddi) yalnız bilgi; ölçüt oyunun ölçerindeki aralık (Ders temposu tablosu).');
  for (const r of all) if (r.style === 'duz' && (r.tempo || []).length) L.push(`- ${r.lv}. bölüm (düz): ` + r.tempo.map(t => `${t.t} ${t.key}${t.gap == null ? '' : ' (' + (t.gap < 0 ? 'sonuç sırasında' : t.gap.toFixed(2) + ' sn') + ')'}`).join(' · '));
  for (const r of all) for (const g of r.gestures.filter(x => !x.guide && x.holdMs != null && (r.style === 'hizli' || r.style === 'duz') && x.holdMs < 300))
    L.push(`- ÖNEMLİ şerit: ${r.lv}. bölüm ${styleName(r.style)}: bırakınca ${g.holdMs} ms tam opak (≥ 300 olmalı)`);
  L.push('');
  L.push('## PM_133 sandık (3 dokunuş, ödül anı)', '');
  for (const r of all) if (r.chest) L.push(`- ${r.lv}. bölüm ${styleName(r.style)}: dokunuş sayısı ${r.chest.taps.join('→')}, ödül anı ${r.chest.reward.map(x => x ? 'açık' : '–').join('→')}, sonda ${r.chest.after ? (r.chest.after.open ? 'açıldı' : 'AÇILMADI') : '–'}`);
  L.push('');
  L.push('## Kazanma ekranı (Jigo\'nun sözü)', '');
  for (const r of all) if (r.style === 'duz') L.push(`- ${r.lv}. bölüm: ${r.win ? (r.win.say ? `"${r.win.say}" (kural ${r.win.rule})` : 'balon yok') : r.outcome}`);
  L.push(...tempo140(all));   // PM_140
  return L.join('\n') + '\n';
}

(async () => {
  fs.mkdirSync(OUT, { recursive: true });
  // --tablo: no play; olcum.md/json again from the run.json files already in <out>
  if (args.includes('--tablo')) {
    const all = [];
    for (const d of fs.readdirSync(OUT)) if (/^\d+$/.test(d))
      for (const style of STYLES) { const f = path.join(OUT, d, style, 'run.json'); if (fs.existsSync(f)) all.push(JSON.parse(fs.readFileSync(f, 'utf8'))); }
    all.sort((a, b) => a.lv - b.lv || STYLES.indexOf(a.style) - STYLES.indexOf(b.style));
    fs.writeFileSync(path.join(OUT, 'olcum.md'), table(all));
    fs.writeFileSync(path.join(OUT, 'olcum.json'), JSON.stringify(all.map(r => ({ ...r, notes: undefined })), null, 1));
    // and the blind watcher's frames again (the same pick from the same runs)
    for (const lv of [...new Set(all.map(r => r.lv))]) summary(lv, all.filter(r => r.lv === lv), path.join(OUT, String(lv)));
    console.log(`[yeni] tablo: ${all.length} koşu -> ${path.relative(ROOT, OUT)}`);
    return;
  }
  const site = path.resolve(ROOT, opt('site', opt('local', 'Builds/publish/br')));
  // PM_142 --canli <https://…/oyna/>: the published page itself (no local server)
  const server = opt('canli') ? { close: () => { } } : await serve(site);
  const base = opt('canli') || `http://127.0.0.1:${server.address().port}/${opt('path', '')}`;
  // --paralel N: the levels split over N headless Chromes (ports PORT, PORT+1 …), each playing its own in turn
  const groups = Array.from({ length: Math.max(1, Math.min(+opt('paralel', 1), LEVELS.length)) }, () => []);
  LEVELS.forEach((lv, i) => groups[i % groups.length].push(lv));
  const all = [];
  try {
    await Promise.all(groups.map(async (lvs, gi) => {
      const ch = await openChrome(PORT + gi);
      try {
        for (const lv of lvs) {
          const lvDir = path.join(OUT, String(lv)); const runs = [];
          for (const style of STYLES) {
            const r = await playRun(base, lv, style, path.join(lvDir, style), ch.port);
            runs.push(r); all.push(r);
            const g = r.gestures.filter(x => !x.guide);
            console.log(`[yeni] ${lv} ${style}: ${r.outcome} ${r.seconds} sn, ${r.steps.length} adım, ${r.gestures.length} hareket, şerit ${g.filter(x => x.strip).length}/${g.length}${r.exceptions.length ? ', HATA ' + r.exceptions.length : ''}`);
          }
          summary(lv, runs, lvDir);
        }
      } finally { await ch.close(); }
    }));
  } finally {
    // --ekle: the other levels already in <out> (their run.json files) join the table, so a rerun of some levels keeps one olcum
    if (args.includes('--ekle'))
      for (const d of fs.readdirSync(OUT)) {
        if (!/^\d+$/.test(d) || LEVELS.map(String).includes(d)) continue;
        for (const style of STYLES) {
          const f = path.join(OUT, d, style, 'run.json');
          if (fs.existsSync(f)) all.push(JSON.parse(fs.readFileSync(f, 'utf8')));
        }
      }
    all.sort((a, b) => a.lv - b.lv || STYLES.indexOf(a.style) - STYLES.indexOf(b.style));
    fs.writeFileSync(path.join(OUT, 'olcum.md'), table(all));
    fs.writeFileSync(path.join(OUT, 'olcum.json'), JSON.stringify(all.map(r => ({ ...r, notes: undefined })), null, 1));
    server.close();
  }
  console.log(`[yeni] ${all.length} koşu -> ${path.relative(ROOT, OUT)}`);
})().catch(e => { console.error('[yeni] HATA', e); process.exit(1); });
