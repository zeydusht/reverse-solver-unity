// PM_142: the permanent share link oyna/ (https://zeydusht.github.io/reverse-solver-unity/oyna/): a copy of a web
// build whose page says window.rsApp = { mode: 'oyna', surum: '<surum>' }. With it the game is the iOS store app on
// the web (Platform.WebHost): cohort sl1w, no link flags, no story film, the phone's language, the app's own levels
// with live/'s settings, app_version web-oyna-<surum>. Everything else in the folder is the build as it is.
// The film (intro/) is left out: oyna/ never plays it.
// usage: node Tools/oyna_yayin.js --surum p142 [--kaynak Builds/publish/br] [--hedef Builds/publish/oyna]
//        then copy --hedef into gh-pages' oyna/ (only after the PM's approval; root, br/, live/, magaza/ untouched)
const fs = require('fs'), path = require('path');
const args = process.argv.slice(2);
const opt = (n, d) => { const i = args.indexOf('--' + n); return i >= 0 ? args[i + 1] : d; };
const ROOT = path.resolve(__dirname, '..');
const SRC = path.resolve(ROOT, opt('kaynak', 'Builds/publish/br'));
const DST = path.resolve(ROOT, opt('hedef', 'Builds/publish/oyna'));
const SURUM = opt('surum', '');
if (!/^[A-Za-z0-9._-]{1,24}$/.test(SURUM)) { console.error('[oyna] --surum gerekli (harf, rakam, . _ -; en çok 24), ör. p142'); process.exit(2); }
if (!fs.existsSync(path.join(SRC, 'index.html'))) { console.error('[oyna] kaynakta index.html yok: ' + SRC); process.exit(2); }

const SKIP = new Set(['intro']);
function copy(from, to) {
  fs.mkdirSync(to, { recursive: true });
  for (const e of fs.readdirSync(from, { withFileTypes: true })) {
    if (from === SRC && SKIP.has(e.name)) continue;
    const a = path.join(from, e.name), b = path.join(to, e.name);
    if (e.isDirectory()) copy(a, b); else fs.copyFileSync(a, b);
  }
}
fs.rmSync(DST, { recursive: true, force: true });
copy(SRC, DST);

// the mark goes before the page's first script: the loader's language and pm88-film.js read it
const file = path.join(DST, 'index.html');
let html = fs.readFileSync(file, 'utf8');
const mark = `<script>window.rsApp = { mode: 'oyna', surum: '${SURUM}' };</script>`;
const at = html.indexOf('<script');
if (at < 0 || html.includes('window.rsApp =')) { console.error('[oyna] index.html beklenmedik biçimde (script yok ya da işaret zaten var)'); process.exit(1); }
html = html.slice(0, at) + mark + '\n' + html.slice(at);
fs.writeFileSync(file, html);
const size = d => fs.readdirSync(d, { withFileTypes: true }).reduce((s, e) => s + (e.isDirectory() ? size(path.join(d, e.name)) : fs.statSync(path.join(d, e.name)).size), 0);
console.log(`[oyna] ${path.relative(ROOT, DST)} hazır: sürüm ${SURUM}, ${(size(DST) / 1048576).toFixed(1)} MB (intro/ yok)`);
