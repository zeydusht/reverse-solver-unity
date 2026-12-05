// PM_130 §A: the frames for the critic (Codex, at most 40 pictures): from a tester run's per-level ozet/ folders,
// up to N frames a level (the first ones, the win frame always), copied as L03_k01.jpg … into one folder with one
// KARELER.md that says, per frame, what the tester did (from the level's own KARELER.md).
//   node Tools/ekip/kareler_sec.js --run docs/qa/ekip/PM_130/tur1 --out docs/qa/ekip/PM_130/tur1/elestiri --lv 2:4,3:8,11:10 [--max 40]
const fs = require('fs'), path = require('path');
const args = process.argv.slice(2);
const opt = (n, d) => { const i = args.indexOf('--' + n); return i >= 0 ? args[i + 1] : d; };
const RUN = path.resolve(opt('run')), OUT = path.resolve(opt('out')), MAX = +opt('max', 40);
const plan = opt('lv').split(',').map(x => { const [lv, n] = x.split(':'); return { lv, n: +(n || 6) }; });
fs.mkdirSync(OUT, { recursive: true });
for (const f of fs.readdirSync(OUT)) if (/\.(jpe?g|png)$/.test(f)) fs.unlinkSync(path.join(OUT, f));
const lines = ['# Eleştiri kareleri (yeni oyuncu testi)', ''];
let total = 0;
for (const { lv, n } of plan) {
  const oz = path.join(RUN, lv, 'ozet');
  if (!fs.existsSync(oz)) { lines.push(`- ${lv}. bölüm: kare yok`); continue; }
  const notes = fs.readFileSync(path.join(oz, 'KARELER.md'), 'utf8').split('\n').filter(l => /^- k\d+\.jpg:/.test(l));
  let pick = notes.slice(0, n);
  const win = notes.find(l => /Bölüm bitti/.test(l));
  if (win && !pick.includes(win)) pick = pick.slice(0, Math.max(0, n - 1)).concat([win]);
  lines.push(`## ${lv}. bölüm`, '');
  for (const l of pick) {
    if (total >= MAX) break;
    const k = l.match(/^- (k\d+\.jpg):/)[1];
    const name = `L${String(lv).padStart(2, '0')}_${k}`;
    fs.copyFileSync(path.join(oz, k), path.join(OUT, name));
    lines.push(l.replace(k, name)); total++;
  }
  lines.push('');
}
fs.writeFileSync(path.join(OUT, 'KARELER.md'), lines.join('\n') + '\n');
console.log(`[kareler] ${total} kare -> ${path.relative(process.cwd(), OUT)}`);
