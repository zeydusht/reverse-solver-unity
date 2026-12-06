// PM_134 A: "before" frames of today's menu tabs, from the published build (read only).
// usage: node docs/art/pm134/maket/once_ekranlar.js [url]
// out: docs/art/pm134/maket/once_menu.png, once_basarilar.png (390x844 @2x)
const fs = require('fs'), path = require('path'), os = require('os'), { spawn } = require('child_process');
const URL0 = process.argv[2] || 'https://zeydusht.github.io/reverse-solver-unity/live/?lang=tr&qa=1';
const OUT = __dirname, PORT = 9483, W = 390, H = 844;
const CHROME = 'C:/Program Files/Google/Chrome/Application/chrome.exe';
const UA = 'Mozilla/5.0 (iPhone; CPU iPhone OS 18_1 like Mac OS X) AppleWebKit/605.1.15 (KHTML, like Gecko) Version/18.1 Mobile/15E148 Safari/604.1';
const sleep = ms => new Promise(r => setTimeout(r, ms));

(async () => {
  const prof = fs.mkdtempSync(path.join(os.tmpdir(), 'rs-134-'));
  const chrome = spawn(CHROME, ['--headless=new', `--remote-debugging-port=${PORT}`, `--user-data-dir=${prof}`, '--use-angle=d3d11',
    '--enable-gpu', '--ignore-gpu-blocklist', '--no-first-run', 'about:blank'], { stdio: 'ignore' });
  try {
    for (let i = 0; i < 40; i++) { try { await fetch(`http://127.0.0.1:${PORT}/json/version`); break; } catch { await sleep(250); } }
    const target = await (await fetch(`http://127.0.0.1:${PORT}/json/new?about:blank`, { method: 'PUT' })).json();
    const ws = new WebSocket(target.webSocketDebuggerUrl);
    await new Promise(r => ws.addEventListener('open', r));
    let id = 0; const pend = new Map(); let state = null;
    const cdp = (method, params = {}) => new Promise(r => { const i = ++id; pend.set(i, r); ws.send(JSON.stringify({ id: i, method, params })); setTimeout(() => { if (pend.has(i)) { pend.delete(i); r({}); } }, 20000); });
    ws.addEventListener('message', e => {
      const m = JSON.parse(e.data);
      if (m.id && pend.has(m.id)) { pend.get(m.id)(m); pend.delete(m.id); }
      if (m.method === 'Runtime.consoleAPICalled') {
        const line = (m.params.args || []).map(a => a.value ?? '').join(' ');
        if (line.startsWith('[qa] ')) { try { state = JSON.parse(line.slice(5)); } catch { } }
      }
    });
    await cdp('Runtime.enable'); await cdp('Page.enable');
    await cdp('Network.setBlockedURLs', { urls: ['*supabase.co*'] });
    await cdp('Emulation.setUserAgentOverride', { userAgent: UA, platform: 'iPhone' });
    await cdp('Emulation.setDeviceMetricsOverride', { width: W, height: H, deviceScaleFactor: 2, mobile: true });
    await cdp('Emulation.setTouchEmulationEnabled', { enabled: true, maxTouchPoints: 5 });
    const ev = async x => (await cdp('Runtime.evaluate', { expression: x, returnByValue: true })).result?.result?.value;
    const tap = async (x, y) => { await cdp('Input.dispatchTouchEvent', { type: 'touchStart', touchPoints: [{ x, y, id: 1 }] }); await sleep(80); await cdp('Input.dispatchTouchEvent', { type: 'touchEnd', touchPoints: [] }); };
    const shot = async name => { const r = await cdp('Page.captureScreenshot', { format: 'png' }); if (r.result?.data) fs.writeFileSync(path.join(OUT, name), Buffer.from(r.result.data, 'base64')); console.log('shot', name, !!r.result?.data); };
    await cdp('Page.navigate', { url: URL0 });
    let menu = false;
    for (let i = 0; i < 240 && !menu; i++) {
      await sleep(500);
      if (await ev(`!!document.getElementById('rs-name')`)) await ev(`(function(){var i=document.getElementById('rs-name-in');i.value='Oyuncu';document.getElementById('rs-name-go').click();return 1})()`);
      menu = !!(state && state.mode === 'menu');
    }
    console.log('menu', menu);
    await ev(`(function(){var s=document.createElement('style');s.textContent='#timing{display:none!important}';document.head.appendChild(s);return 1})()`);
    await sleep(2500); await shot('once_menu.png');
    await tap(348, 792); await sleep(2500); await shot('once_basarilar.png');
    ws.close();
  } finally { chrome.kill(); }
})();
