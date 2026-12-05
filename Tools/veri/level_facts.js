// PM_130 §B3.3: live/level_facts.json, the real players' facts per level for Jigo's rules 1 and 5 (Core/Live/LevelFacts.cs).
// Reads the v_level_facts view (docs/sql/022_v_level_facts.sql) with the service role key, which only the environment
// holds (SUPABASE_SERVICE_ROLE_KEY; never printed, never written). Per level id the newest version with data is kept.
// Nothing goes to live/ by itself: the file is written to --out; putting it in live/ is a separate step, Zeyd's call.
//
//   SUPABASE_SERVICE_ROLE_KEY=... node Tools/veri/level_facts.js --out Builds/level_facts/level_facts.json
//   node Tools/veri/level_facts.js --yerel --out <file>    preview without the view: the same sums from the plays rows,
//                                                           read with the game's publishable key (plays is open to it);
//                                                           the excluded_* lists are not readable that way (an example)
const fs = require('fs'), path = require('path');
const SUPA = 'https://vwneqdhzfevgbuwoadod.supabase.co', PUBLISHABLE = 'sb_publishable_S-DzN5GrUyMR2izo8vHc3Q_0kaGiVDK';
const args = process.argv.slice(2);
const opt = (n, d) => { const i = args.indexOf('--' + n); return i >= 0 ? args[i + 1] : d; };
const OUT = path.resolve(opt('out', path.join(__dirname, '..', '..', 'Builds', 'level_facts', 'level_facts.json')));
const MIN = 30;

async function pages(url, key) {
  const rows = [];
  for (let from = 0; ; from += 1000) {
    const r = await fetch(url, { headers: { apikey: key, Authorization: 'Bearer ' + key, Range: `${from}-${from + 999}` } });
    if (!r.ok) throw new Error(`${r.status} ${(await r.text()).slice(0, 200)}`);
    const page = await r.json(); rows.push(...page);
    if (page.length < 1000) return rows;
  }
}

const pct = (a, q) => { if (!a.length) return null; const s = [...a].sort((x, y) => x - y); const i = (s.length - 1) * q, lo = Math.floor(i), hi = Math.ceil(i); return +(s[lo] + (s[hi] - s[lo]) * (i - lo)).toFixed(1); };

/* The view's sums from plays rows (the --yerel preview): the same filters as 022 except the excluded_* lists. */
function fromPlays(plays) {
  const groups = new Map();
  for (const p of plays) {
    if (p.cohort !== 'sl1' || !p.level_id || !p.player) continue;
    if (/^(test|ic_)/i.test(p.player) || /zeyd/i.test(p.player)) continue;
    const k = p.level_id + '|' + (p.level_version || 0);
    if (!groups.has(k)) groups.set(k, { level_id: p.level_id, level_version: p.level_version || 0, keys: new Set(), first: 0, firstWins: 0, wins: [] });
    const g = groups.get(k);
    g.keys.add(p.device_id || p.player);
    if (p.attempt === 1) { g.first++; if (p.result === 'win') g.firstWins++; }
    if (p.result === 'win' && p.dur > 0) g.wins.push(p.dur);
  }
  return [...groups.values()].map(g => ({ level_id: g.level_id, level_version: g.level_version, players: g.keys.size, first_tries: g.first, first_wins: g.firstWins,
    first_win_rate: g.first ? +(g.firstWins / g.first).toFixed(4) : null, win_p10_s: pct(g.wins, .1), win_p50_s: pct(g.wins, .5) }));
}

(async () => {
  let rows, source;
  if (args.includes('--yerel')) {
    const plays = await pages(`${SUPA}/rest/v1/plays?select=level_id,level_version,cohort,player,device_id,attempt,result,dur&cohort=eq.sl1&order=id`, PUBLISHABLE);
    rows = fromPlays(plays); source = `plays (publishable key, ${plays.length} rows; excluded_* lists not applied)`;
  } else {
    const key = process.env.SUPABASE_SERVICE_ROLE_KEY;
    if (!key) { console.error('[facts] SUPABASE_SERVICE_ROLE_KEY yok (yalnız ortam değişkeninden okunur). Önizleme için --yerel.'); process.exit(2); }
    rows = await pages(`${SUPA}/rest/v1/v_level_facts?select=*`, key); source = 'v_level_facts';
  }
  // per level id the newest version that has rows
  const best = new Map();
  for (const r of rows) { const b = best.get(r.level_id); if (!b || (r.level_version || 0) > (b.level_version || 0)) best.set(r.level_id, r); }
  const levels = {};
  for (const r of [...best.values()].sort((a, b) => a.level_id.localeCompare(b.level_id)))
    levels[r.level_id] = { v: r.level_version || 0, players: +r.players, first: +r.first_tries, first_win: r.first_win_rate == null ? -1 : +(+r.first_win_rate).toFixed(4),
      p10: r.win_p10_s == null ? -1 : +(+r.win_p10_s).toFixed(1), p50: r.win_p50_s == null ? -1 : +(+r.win_p50_s).toFixed(1) };
  const out = { format: 1, generated: new Date().toISOString(), source, min_players: MIN, levels };
  fs.mkdirSync(path.dirname(OUT), { recursive: true });
  fs.writeFileSync(OUT, JSON.stringify(out, null, 1) + '\n');
  const enough = Object.values(levels).filter(l => l.players >= MIN).length;
  console.log(`[facts] ${Object.keys(levels).length} bölüm, ${enough} tanesi >= ${MIN} oyuncu -> ${OUT}`);
})().catch(e => { console.error('[facts] HATA ' + e.message); process.exit(1); });
