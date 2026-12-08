// PM_137: reads a trace from gecis136.js --iz: the long tasks (> --min ms, default 40) on every thread, each with its
// longest inner events, so a frame the game's own clock cannot explain (no update cost, no GC) gets a name.
// usage: node Tools/perf/iz_oku.js <trace.json> [--min 40]
const fs = require('fs');
const args = process.argv.slice(2);
const file = args[0];
const MIN = +(args[args.indexOf('--min') + 1] || 40) || 40;
const ev = JSON.parse(fs.readFileSync(file, 'utf8')).traceEvents;
const names = {};
for (const e of ev) if (e.ph === 'M' && e.name === 'thread_name') names[e.pid + ':' + e.tid] = e.args.name;
const proc = {};
for (const e of ev) if (e.ph === 'M' && e.name === 'process_name') proc[e.pid] = e.args.name;
const X = ev.filter(e => e.ph === 'X' && e.dur != null);
let t0 = Infinity; for (const e of X) if (e.ts < t0) t0 = e.ts;
const byThread = {};
for (const e of X) if (e.dur >= 2000) (byThread[e.pid + ':' + e.tid] = byThread[e.pid + ':' + e.tid] || []).push(e);
const long = X.filter(e => e.dur / 1000 >= MIN).sort((a, b) => a.ts - b.ts);
const seen = new Set();
for (const e of long) {
  const key = e.pid + ':' + e.tid;
  // the outermost long event of a thread at a time (its children are listed under it)
  if ([...seen].some(s => { const [k, a, b] = s.split('|'); return k === key && e.ts >= +a && e.ts + e.dur <= +b; })) continue;
  seen.add(key + '|' + e.ts + '|' + (e.ts + e.dur));
  console.log(`${((e.ts - t0) / 1000).toFixed(0).padStart(6)} ms  ${(e.dur / 1000).toFixed(1).padStart(6)} ms  ${proc[e.pid] || e.pid}/${names[key] || e.tid}  ${e.name}${e.args && e.args.data && e.args.data.type ? ' ' + e.args.data.type : ''}`);
  const inner = (byThread[key] || []).filter(c => c !== e && c.ts >= e.ts && c.ts + c.dur <= e.ts + e.dur && c.dur >= 2000)
    .sort((a, b) => b.dur - a.dur).slice(0, 8);
  for (const c of inner) console.log(`                 ${(c.dur / 1000).toFixed(1).padStart(6)} ms  ${c.name}${c.args && c.args.data && c.args.data.functionName ? ' ' + c.args.data.functionName : ''}`);
}
