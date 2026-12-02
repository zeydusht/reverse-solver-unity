// GOREV_DEMO (docs/GOREV_DEMO.md): the CV demo played from the first screen to the closing card in headless Chrome on
// the real GPU, with screenshots: the menu, Play, level 1 (the guided lesson), its win screen, Next, level 2, level 3,
// the closing card, LinkedIn (a new tab), Menu, Play again (the card again). supabase.co is blocked; the rows the game
// tries to send are caught and their cohort printed (every one must be "demo").
// The game writes where its buttons and boards are ("[demo] tap …", "[demo] board …", DemoTaps / GameRoot.Demo).
// usage: node Tools/demo_shots.js <out dir> --dir <served folder> [--path demo] [--query ?demo=1]
//        [--device phone|desktop] [--port 9391] [--url https://…/demo/ instead of --dir]
const fs = require('fs'), path = require('path'), http = require('http'), os = require('os'), { spawn } = require('child_process');
const args = process.argv.slice(2);
const opt = (n, d) => { const i = args.indexOf('--' + n); return i >= 0 ? args[i + 1] : d; };
const outDir = path.resolve(args[0]);
const ROOT = path.resolve(__dirname, '..'), PORT = +opt('port', 9391);
const DEVICE = opt('device', 'phone'), PHONE = DEVICE === 'phone';
const W = PHONE ? 390 : 1280, H = PHONE ? 844 : 800, DPR = PHONE ? 3 : 1;
const CHROME = 'C:/Program Files/Google/Chrome/Application/chrome.exe';
const sleep = ms => new Promise(r => setTimeout(r, ms));
const DIR = { L: [-1, 0], R: [1, 0], U: [0, -1], D: [0, 1] };
const say = m => console.log(`[demo-${DEVICE}] ${m}`);

function serve(root) {
  const types = { '.html': 'text/html', '.js': 'application/javascript', '.css': 'text/css', '.json': 'application/json', '.wasm': 'application/wasm', '.png': 'image/png', '.webmanifest': 'application/manifest+json' };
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
  if (!base) { server = await serve(path.resolve(ROOT, opt('dir'))); base = `http://127.0.0.1:${server.address().port}/${opt('path', '').replace(/^.*[/]/, '')}${opt('path', '') ? '/' : ''}`; }
  const url = base + opt('query', '');
  const levels = JSON.parse(fs.readFileSync(path.join(ROOT, 'Assets/Resources/Live/levels.json'), 'utf8')).levels.slice(0, 3);
  const profile = fs.mkdtempSync(path.join(os.tmpdir(), 'rs-demo-'));
  const chrome = spawn(CHROME, ['--headless=new', '--mute-audio', `--remote-debugging-port=${PORT}`, '--use-angle=d3d11', '--enable-gpu', '--ignore-gpu-blocklist',
    `--user-data-dir=${profile}`, '--no-first-run', `--window-size=${W},${H}`, 'about:blank'], { stdio: 'ignore' });
  let target;
  for (let i = 0; i < 60 && !target; i++) { await sleep(250); try { target = await (await fetch(`http://127.0.0.1:${PORT}/json/new?about:blank`, { method: 'PUT' })).json(); } catch { } }
  const ws = new WebSocket(target.webSocketDebuggerUrl);
  await new Promise(r => ws.addEventListener('open', r));
  let id = 0; const pend = new Map(), logs = [], rows = [], errors = [];
  const cdp = (method, params = {}) => new Promise(r => { const i = ++id; pend.set(i, r); ws.send(JSON.stringify({ id: i, method, params })); });
  ws.addEventListener('message', e => {
    const m = JSON.parse(e.data);
    if (m.id && pend.has(m.id)) { pend.get(m.id)(m); pend.delete(m.id); }
    if (m.method === 'Runtime.consoleAPICalled') logs.push(m.params.args.map(a => a.value).join(' '));
    if (m.method === 'Runtime.exceptionThrown') errors.push(m.params.exceptionDetails.text + ' ' + (m.params.exceptionDetails.exception?.description || ''));
    if (m.method === 'Network.requestWillBeSent' && /supabase\.co/.test(m.params.request.url))
      rows.push({ url: m.params.request.url.replace(/^.*\/rest\/v1\//, ''), body: m.params.request.postData || '', rid: m.params.requestId, has: m.params.request.hasPostData });
  });
  // a second socket on the browser for new tabs (LinkedIn)
  const version = await (await fetch(`http://127.0.0.1:${PORT}/json/version`)).json();
  const bws = new WebSocket(version.webSocketDebuggerUrl); await new Promise(r => bws.addEventListener('open', r));
  const opened = [];
  bws.addEventListener('message', e => { const m = JSON.parse(e.data); if (m.method === 'Target.targetCreated' && m.params.targetInfo.type === 'page') opened.push(m.params.targetInfo); if (m.method === 'Target.targetInfoChanged' && m.params.targetInfo.type === 'page') opened.push(m.params.targetInfo); });
  bws.send(JSON.stringify({ id: 1, method: 'Target.setDiscoverTargets', params: { discover: true } }));

  const ev = async x => (await cdp('Runtime.evaluate', { expression: x, returnByValue: true })).result?.result?.value;
  let n = 0;
  const shot = async name => { const f = `${String(++n).padStart(2, '0')}_${name}.png`; fs.writeFileSync(path.join(outDir, f), Buffer.from((await cdp('Page.captureScreenshot', { format: 'png' })).result.data, 'base64')); say('shot ' + f); };
  await cdp('Runtime.enable'); await cdp('Page.enable'); await cdp('Network.enable');
  await cdp('Network.setBlockedURLs', { urls: ['*supabase.co*'] });
  await cdp('Emulation.setDeviceMetricsOverride', { width: W, height: H, deviceScaleFactor: DPR, mobile: PHONE });
  if (PHONE) await cdp('Emulation.setTouchEmulationEnabled', { enabled: true, maxTouchPoints: 5 });

  // points (the game's, top left) to CSS pixels on the page
  let scale = 1, ox = 0, oy = 0;
  const canvasBox = async screenW => {
    const r = await ev(`(function(){var r=document.getElementById('unity-canvas').getBoundingClientRect();return [r.left,r.top,r.width,r.height]})()`);
    ox = r[0]; oy = r[1]; if (screenW) scale = r[2] / screenW;
    return r;
  };
  const P = (x, y) => [ox + x * scale, oy + y * scale];
  const press = async (x, y) => {
    const [cx, cy] = P(x, y);
    if (PHONE) {
      await cdp('Input.dispatchTouchEvent', { type: 'touchStart', touchPoints: [{ x: cx, y: cy, id: 1 }] }); await sleep(80);
      await cdp('Input.dispatchTouchEvent', { type: 'touchEnd', touchPoints: [] });
    } else {
      await cdp('Input.dispatchMouseEvent', { type: 'mouseMoved', x: cx, y: cy });
      await cdp('Input.dispatchMouseEvent', { type: 'mousePressed', x: cx, y: cy, button: 'left', buttons: 1, clickCount: 1 }); await sleep(80);
      await cdp('Input.dispatchMouseEvent', { type: 'mouseReleased', x: cx, y: cy, button: 'left', buttons: 0, clickCount: 1 });
    }
  };
  const drag = async (x, y, dx, dy) => {
    const [cx, cy] = P(x, y), steps = 10;
    if (PHONE) {
      const t = (type, px, py) => cdp('Input.dispatchTouchEvent', { type, touchPoints: type === 'touchEnd' ? [] : [{ x: px, y: py, id: 1 }] });
      await t('touchStart', cx, cy); await sleep(40);
      for (let i = 1; i <= steps; i++) { await t('touchMove', cx + dx * scale * i / steps, cy + dy * scale * i / steps); await sleep(16); }
      await t('touchEnd');
    } else {
      await cdp('Input.dispatchMouseEvent', { type: 'mouseMoved', x: cx, y: cy });
      await cdp('Input.dispatchMouseEvent', { type: 'mousePressed', x: cx, y: cy, button: 'left', buttons: 1, clickCount: 1 }); await sleep(40);
      for (let i = 1; i <= steps; i++) { await cdp('Input.dispatchMouseEvent', { type: 'mouseMoved', x: cx + dx * scale * i / steps, y: cy + dy * scale * i / steps, button: 'left', buttons: 1 }); await sleep(16); }
      await cdp('Input.dispatchMouseEvent', { type: 'mouseReleased', x: cx + dx * scale, y: cy + dy * scale, button: 'left', buttons: 0, clickCount: 1 });
    }
  };
  // the first "[demo] …" console line matching re after index `from`
  const waitLog = async (re, from, ms) => {
    for (let t = 0; t < ms; t += 200) { for (let i = from; i < logs.length; i++) { const m = re.exec(logs[i]); if (m) return { m, at: i }; } await sleep(200); }
    return null;
  };
  const tapRect = m => press(+m[2] + +m[4] / 2, +m[3] + +m[5] / 2);
  const tapRe = name => new RegExp(`\\[demo\\] tap (${name}) ([\\d.-]+) ([\\d.-]+) ([\\d.]+) ([\\d.]+)`);
  const result = { device: DEVICE, url, checks: [] };
  const check = (name, pass, detail) => { result.checks.push({ name, pass, detail }); say(`${pass ? 'GEÇTİ' : 'KALDI'} ${name}: ${detail}`); };

  // 1. the opening: no film, no name box, the menu
  const t0 = Date.now();
  const nav = await cdp('Page.navigate', { url });
  say(`açılıyor ${url}${nav.error ? ' HATA ' + nav.error.message : ''}`);
  let play = await waitLog(tapRe('play'), 0, 120000);
  check('açılış', !!play, play ? `menü ${((Date.now() - t0) / 1000).toFixed(1)} s` : 'menü gelmedi');
  if (!play) { await shot('acilis_hata'); fs.writeFileSync(path.join(outDir, 'logs.txt'), logs.join('\n') + '\n' + errors.join('\n')); throw new Error('no menu'); }
  await sleep(2500);
  const film = await ev(`!!window.rsFilm`), nameBox = await ev(`!!document.getElementById('rs-name')`);
  check('film ve isim yok', !film && !nameBox, `film ${film}, isim kutusu ${nameBox}`);
  const box = await canvasBox();
  say(`canvas ${box.map(v => Math.round(v)).join(' ')}`);
  await shot('menu');

  // 2. the three levels
  let from = play.at + 1;
  await press(+play.m[2] + +play.m[4] / 2, +play.m[3] + +play.m[5] / 2);
  for (let li = 0; li < 3; li++) {
    const l = levels[li];
    const b = await waitLog(new RegExp(`\\[demo\\] board ${l.id} ([\\d.-]+) ([\\d.-]+) ([\\d.]+) ([\\d.]+) ([\\d.]+)`), from, 30000);
    check(`bölüm ${li + 1} açıldı`, !!b, b ? `${l.id}` : `${l.id} gelmedi`);
    if (!b) break;
    from = b.at + 1;
    await canvasBox(+b.m[4]);
    const bx = +b.m[1], by = +b.m[2], cell = +b.m[3], sw = +b.m[4], sh = +b.m[5];
    await sleep(3500);
    await shot(`bolum${li + 1}`);
    let taps = 0;
    const lessons = async () => {   // any lesson box's Continue shown so far
      for (let k = 0; k < 6; k++) {
        const c = await waitLog(tapRe('continue'), from, 1200);
        if (!c) return;
        from = c.at + 1;
        if (taps++ < 2) await shot(`bolum${li + 1}_ders${taps}`);
        await tapRect(c.m); await sleep(1200);
      }
    };
    await lessons();
    // the guided steps first (the game says which piece and way: "[demo] guide surukle|hata <piece> <dir>"; a "hata"
    // step is the wrong way on purpose, the piece stays), then the stored solution for the pieces still there
    const removed = new Set(); let guideFrom = from, lastGuide = '', moves = 0;
    const move = async (piece, dir) => {
      const c = l.pieces[piece][0], [ux, uy] = DIR[dir];
      const x0 = bx + (c[0] + .5) * cell, y0 = by + (c[1] + .5) * cell;
      const room = ux < 0 ? x0 - 2 : ux > 0 ? sw - 2 - x0 : uy < 0 ? y0 - 2 : sh - 2 - y0;
      await drag(x0, y0, ux * room, uy * room);
      await sleep(900);
      if (li === 0 && ++moves === 1) await shot('bolum1_ilk_hamle');
    };
    for (let guard = 0; guard < 80; guard++) {
      await lessons();
      const g = await waitLog(/\[demo\] guide (surukle|hata) (\d+) ([UDLR])/, guideFrom, 1300);
      if (g) {
        guideFrom = g.at + 1;
        const key = g.m.slice(1).join(' ');
        if (key === lastGuide || removed.has(+g.m[2])) continue;
        lastGuide = key;
        await move(+g.m[2], g.m[3]);
        if (g.m[1] === 'surukle') removed.add(+g.m[2]); else await sleep(1200);
        continue;
      }
      // level 1's guide (GameRoot.Guide82: 6 down, 8 right into the wall on purpose, 8 down) before the solution
      if (li === 0 && !removed.has(6)) {
        await press(sw / 2, by - 40); await sleep(1500);   // "Hi, I'm Jigo!" goes with a tap
        await move(6, 'D'); removed.add(6);
        await sleep(2500); await shot('bolum1_ikinci_adim');
        await move(8, 'R'); await sleep(2500); await shot('bolum1_ucuncu_adim');
        await move(8, 'D'); removed.add(8); await sleep(1500);
        continue;
      }
      const mv = l.solution.find(m => !removed.has(m.piece));
      if (!mv) break;
      await move(mv.piece, mv.dir);
      removed.add(mv.piece);
    }
    // a move the game swallowed (a box closing, a step still on): the stored solution once more
    if (!(await waitLog(tapRe('next'), from, 2500))) for (const m of l.solution) await move(m.piece, m.dir);
    const nx = await waitLog(tapRe('next'), from, 15000);
    check(`bölüm ${li + 1} kazanıldı`, !!nx, nx ? 'kazanma ekranı, Next' : 'kazanma ekranı gelmedi');
    await sleep(1500);
    await shot(`bolum${li + 1}_kazandi`);
    if (!nx) break;
    from = nx.at + 1;
    await tapRect(nx.m);
  }

  // 3. the closing card
  const end = await waitLog(/\[demo\] end card/, from, 20000);
  check('kapanış kartı', !!end, end ? 'Thanks for playing!' : 'gelmedi');
  if (end) {
    await sleep(1200); await shot('kapanis');
    const li = await waitLog(tapRe('linkedin'), from, 2000), em = await waitLog(tapRe('endmenu'), from, 2000);
    from = end.at + 1;
    await tapRect(li.m); await sleep(2500);
    const urls = [...new Set(opened.map(t => t.url).filter(u => /linkedin/.test(u)))];
    const said = logs.filter(x => /\[demo\] linkedin/.test(x)).slice(-1)[0] || '';
    check('LinkedIn yeni sekme', urls.length > 0, `${said} | sekme: ${urls.join(', ') || 'yok'}`);
    // the new tab goes and the game's comes to the front again (a page in the back takes no input)
    for (const t of opened.filter(t => /linkedin/.test(t.url))) bws.send(JSON.stringify({ id: 2, method: 'Target.closeTarget', params: { targetId: t.targetId } }));
    await sleep(500); await cdp('Page.bringToFront'); await sleep(1000);
    await shot('kapanis_linkedin_sonrasi');
    await tapRect(em.m);
    const p2 = await waitLog(tapRe('play'), from, 10000);
    await sleep(2000); await shot('menu_sonra');
    if (p2) {
      from = p2.at + 1;
      await tapRect(p2.m);
      const again = await waitLog(/\[demo\] end card/, from, 8000);
      const b4 = await waitLog(/\[demo\] board /, from, 1000);
      check('4. bölüm açılmıyor', !!again && !b4, again ? 'Play yine kapanış kartı' : 'kart gelmedi');
      await sleep(1000); await shot('play_tekrar_kart');
    }
  }

  // 4. the rows the game tried to send (blocked)
  await sleep(3000);
  for (const r of rows) if (!r.body && r.has) { const d = await cdp('Network.getRequestPostData', { requestId: r.rid }); r.body = d.result?.postData || ''; }
  const cohorts = [...new Set(rows.flatMap(r => [...r.body.matchAll(/"cohort":"([^"]*)"/g)].map(m => m[1])))];
  const plays = rows.filter(r => /^plays/.test(r.url) && r.body);
  const wins = plays.flatMap(r => [...r.body.matchAll(/"level_id":"([^"]*)"[^}]*?"result":"([^"]*)"/g)].map(m => `${m[1]}:${m[2]}`));
  check('telemetri demo', rows.length > 0 && cohorts.length === 1 && cohorts[0] === 'demo', `istek ${rows.length} (${[...new Set(rows.map(r => r.url.split('?')[0]))].join(', ')}), kohort ${cohorts.join(',') || 'yok'}, plays ${wins.join(' ')}`);
  const ads = logs.filter(x => /\[live\] set/.test(x)).slice(-1)[0] || '';
  check('reklam yok, 3 bölüm', /set 3 levels/.test(ads) && /ads none/.test(ads) && /cohort demo/.test(ads), ads);
  check('hata yok', errors.length === 0, errors.length ? errors.slice(0, 3).join(' | ') : 'sayfada istisna yok');
  result.rows = rows; result.logs = logs.filter(x => /\[demo\]|\[live\]|Exception|error/i.test(x)).slice(0, 400);
  fs.writeFileSync(path.join(outDir, 'sonuc.json'), JSON.stringify(result, null, 1));
  const failed = result.checks.filter(c => !c.pass).length;
  say(`${result.checks.length - failed}/${result.checks.length} geçti`);
  ws.close(); bws.close(); try { chrome.kill(); } catch { } if (server) server.close(); await sleep(500); try { fs.rmSync(profile, { recursive: true, force: true }); } catch { }
  process.exit(failed ? 1 : 0);
})().catch(e => { console.error(e); process.exit(1); });
