// PM_121: the App Store frames (1320 x 2868) from the raw game shots of pm121_shots.js: a short big title on top in the
// game's font (Baloo 2 ExtraBold, cream-yellow with a dark outline like the game's buttons) over the game's dark teal,
// the real screen below with rounded corners. Also a contact sheet of all ten (docs/art/pm121/onizleme.png).
// usage: node Tools/pm121_compose.js <raw dir> <out dir> <titles.json> <sheet.png>
//   titles.json: [{ "raw": "tr_1.png", "out": "tr_1.png", "title": "Parçaları kaydır!" }, …]
const fs = require('fs'), path = require('path'), os = require('os'), { spawn } = require('child_process');
const [rawDir, outDir, titlesFile, sheet] = process.argv.slice(2).map(p => path.resolve(p));
const items = JSON.parse(fs.readFileSync(titlesFile, 'utf8'));
const ROOT = path.resolve(__dirname, '..'), PORT = 9385, W = 1320, H = 2868;
const CHROME = 'C:/Program Files/Google/Chrome/Application/chrome.exe';
const sleep = ms => new Promise(r => setTimeout(r, ms));
const font = 'data:font/ttf;base64,' + fs.readFileSync(path.join(ROOT, 'Assets/_Game/Presentation/Resources/Fonts/Baloo2-ExtraBold.ttf')).toString('base64');
const b64 = f => 'data:image/png;base64,' + fs.readFileSync(f).toString('base64');
const frame = (img, title) => `<!doctype html><html><head><meta charset="utf-8"><style>
@font-face{font-family:B;src:url(${font})}
html,body{margin:0;width:${W}px;height:${H}px;overflow:hidden}
body{background:radial-gradient(ellipse at 50% 0%,#1d4a50 0%,#0E2A2E 55%,#0a1f22 100%);font-family:B}
h1{position:absolute;left:60px;right:60px;top:110px;height:330px;margin:0;display:flex;align-items:center;justify-content:center;
 text-align:center;font-size:132px;line-height:1.02;color:#FFE79A;letter-spacing:1px;
 -webkit-text-stroke:14px #3a1f0e;paint-order:stroke fill;text-shadow:0 12px 0 #2a1408}
.ph{position:absolute;left:${(W - 1080) / 2}px;top:520px;width:1080px;height:${Math.round(1080 * H / W)}px;border-radius:72px;overflow:hidden;
 box-shadow:0 30px 80px rgba(0,0,0,.55),0 0 0 10px rgba(255,231,154,.25)}
.ph img{width:100%;height:100%;display:block}
</style></head><body><h1>${title}</h1><div class="ph"><img src="${img}"></div></body></html>`;
(async () => {
  fs.mkdirSync(outDir, { recursive: true });
  const profile = fs.mkdtempSync(path.join(os.tmpdir(), 'rs-compose-'));
  const chrome = spawn(CHROME, ['--headless=new', '--mute-audio', `--remote-debugging-port=${PORT}`, `--user-data-dir=${profile}`, '--no-first-run', 'about:blank'], { stdio: 'ignore' });
  let target;
  for (let i = 0; i < 60 && !target; i++) { await sleep(250); try { target = await (await fetch(`http://127.0.0.1:${PORT}/json/new?about:blank`, { method: 'PUT' })).json(); } catch { } }
  const ws = new WebSocket(target.webSocketDebuggerUrl);
  await new Promise(r => ws.addEventListener('open', r));
  let id = 0; const pend = new Map();
  const cdp = (method, params = {}) => new Promise(r => { const i = ++id; pend.set(i, r); ws.send(JSON.stringify({ id: i, method, params })); });
  ws.addEventListener('message', e => { const m = JSON.parse(e.data); if (m.id && pend.has(m.id)) { pend.get(m.id)(m); pend.delete(m.id); } });
  await cdp('Page.enable');
  const render = async (html, w, h, out) => {
    await cdp('Emulation.setDeviceMetricsOverride', { width: w, height: h, deviceScaleFactor: 1, mobile: false });
    const f = path.join(profile, 'p.html'); fs.writeFileSync(f, html);
    await cdp('Page.navigate', { url: 'file:///' + f.replace(/\\/g, '/') }); await sleep(1500);
    const r = await cdp('Page.captureScreenshot', { format: 'png', clip: { x: 0, y: 0, width: w, height: h, scale: 1 } });
    fs.writeFileSync(out, Buffer.from(r.result.data, 'base64'));
  };
  for (const it of items) {
    await render(frame(b64(path.join(rawDir, it.raw)), it.title), W, H, path.join(outDir, it.out));
    console.log(`[compose] ${it.out}: ${it.title.replace(/<br>/g, ' ')}`);
  }
  // contact sheet: the ten frames side by side (two rows: TR, EN), each 264 x 574
  const tw = 264, th = 574, rows = [items.filter(i => i.out.startsWith('tr')), items.filter(i => i.out.startsWith('en'))];
  const cols = Math.max(...rows.map(r => r.length));
  const sw = cols * (tw + 20) + 20, sh = rows.length * (th + 70) + 20;
  const cells = rows.map((r, y) => r.map((it, x) => `<div style="position:absolute;left:${20 + x * (tw + 20)}px;top:${20 + y * (th + 70)}px;width:${tw}px">
    <img src="${b64(path.join(outDir, it.out))}" style="width:${tw}px;height:${th}px;border-radius:14px;display:block">
    <div style="color:#FFE79A;font:22px B;text-align:center;margin-top:6px">${it.out.replace('.png', '')}</div></div>`).join('')).join('');
  await render(`<!doctype html><html><head><meta charset="utf-8"><style>@font-face{font-family:B;src:url(${font})}body{margin:0;background:#0a1f22}</style></head><body>${cells}</body></html>`, sw, sh, sheet);
  console.log(`[compose] sheet ${sheet} (${sw} x ${sh})`);
  ws.close(); try { chrome.kill(); } catch { } await sleep(500); try { fs.rmSync(profile, { recursive: true, force: true }); } catch { }
  process.exit(0);
})().catch(e => { console.error(e); process.exit(1); });
