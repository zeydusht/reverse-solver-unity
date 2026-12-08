// PM_136 §4.4: one real attempt end to end. verify_build.js --send --player TEST_... --kayit <cap.jsonl> records what
// the page sent (the requests still reached Supabase); this reads the attempt_logs rows it sent, works out v_moves from
// their events (docs/sql/023's view, in JS as in e2e_135.js) and compares them with the moves rows the server holds
// for the same row_id (read with the game's publishable key: moves is readable, attempt_logs and v_moves are not).
//   node Tools/veri/e2e_136.js <cap.jsonl> [out.md]
const fs = require('fs'), path = require('path');
const ROOT = path.resolve(__dirname, '../..');
const [cap, outFile] = process.argv.slice(2);
const settings = fs.readFileSync(path.join(ROOT, 'Assets/_Game/Platform/Web/TelemetrySettings.cs'), 'utf8');
const SUPA = /SupabaseUrl\s*=\s*"([^"]+)"/.exec(settings)[1].replace(/\/rest\/v1\/?$/, '').replace(/\/$/, '');
const KEY = /AnonKey\s*=\s*"([^"]+)"/.exec(settings)[1];
const LEGACY = new Set(['start', 'touch', 'exit', 'jam', 'tut', 'hammer', 'scissors', 'wand', 'clock', 'pause', 'resume', 'hide', 'show', 'quit']);
const COLS = ['move_no', 'kind', 'piece', 'dir', 't_ms', 'think_ms', 'time_left', 'fuses', 'hold_ms', 'input'];
const vmoves = a => {
  let no = 0; const out = [];
  for (const e of a.events || []) {
    if (!LEGACY.has(e[1])) continue;
    const at = i => e.length > i ? e[i] : null;
    out.push({ move_no: no++, kind: e[1], piece: e[2], dir: at(3), t_ms: e[0], think_ms: at(9), time_left: at(10), fuses: at(11) ?? '', hold_ms: at(12), input: at(13) });
  }
  return out;
};
const get = async q => { const r = await fetch(`${SUPA}/rest/v1/${q}`, { headers: { apikey: KEY, Authorization: 'Bearer ' + KEY } }); return { status: r.status, body: await r.json().catch(() => null) }; };

(async () => {
  const reqs = fs.readFileSync(cap, 'utf8').split('\n').filter(Boolean).map(l => JSON.parse(l));
  const table = u => u.replace(/^\/rest\/v1\//, '').replace(/\?.*$/, '');
  const att = new Map();
  for (const r of reqs) if (table(r.url) === 'attempt_logs' && r.body) for (const row of JSON.parse(r.body)) if (!att.has(row.row_id)) att.set(row.row_id, row);
  const L = ['# PM_136 §4.4: gerçek deneme kaydı, uçtan uca', '', `Kaynak: \`${path.relative(ROOT, path.resolve(cap)).split(path.sep).join('/')}\` · sayfanın Supabase'e gönderdiği ${reqs.length} istek (gerçekten gitti). ${new Date().toISOString().slice(0, 16)}`, ''];
  const probe = await get('attempt_logs?select=row_id,events&limit=1');   // anon: row_id only (023), the events closed
  L.push(`- attempt_logs olaylarını yayın anahtarıyla okuma: HTTP ${probe.status} (023: anon yalnız row_id görür; beklenen ret)`);
  let same = 0, n = 0;
  for (const a of att.values()) {
    const v = vmoves(a);
    const mv = await get(`moves?row_id=eq.${a.row_id}&select=${COLS.join(',')}&order=move_no`);
    const m = Array.isArray(mv.body) ? mv.body : [];
    const pl = await get(`plays?row_id=eq.${a.row_id}&select=player,level_id,result,attempt,app_version`);
    const there = await get(`attempt_logs?row_id=eq.${a.row_id}&select=row_id`);
    const arrived = Array.isArray(there.body) && there.body.length === 1;
    const p = Array.isArray(pl.body) && pl.body[0];
    const diffs = [];
    if (m.length !== v.length) diffs.push(`satır sayısı: v_moves ${v.length}, sunucudaki moves ${m.length}`);
    for (let i = 0; i < Math.min(m.length, v.length); i++) for (const c of COLS) {
      const x = v[i][c] ?? null, y = m[i][c] ?? null;
      if (String(x) !== String(y) && diffs.length < 20) diffs.push(`#${i} ${c}: olay ${JSON.stringify(x)} / moves ${JSON.stringify(y)}`);
    }
    n++; if (!arrived) diffs.push('attempt_logs satırı sunucuda yok'); if (!diffs.length) same++;
    L.push('', `## ${a.row_id.slice(0, 8)} · ${p ? `${p.player} ${p.level_id} ${p.result} deneme ${p.attempt} ${p.app_version}` : 'plays satırı yok'} · olay ${(a.events || []).length}, v_moves ${v.length}, sunucuda moves ${m.length}, attempt_logs satırı sunucuda: ${arrived ? 'var' : 'YOK'}`, '',
      diffs.length ? diffs.map(d => '- ' + d).join('\n') : `- **v_moves = moves:** ${v.length} satır, ${COLS.length} sütun, olay olay aynı (${[...new Set(v.map(r => r.kind))].join(', ')})`);
  }
  // PM_137 §1: the store cohort's sl_events (verify_build --ek c=sl1): every row sent, the perf rows on the server
  // (anon reads row_id only, 020b) and the server's answers per table (verify_build writes them with --kayit)
  const sl = [];
  for (const r of reqs) if (r.body && table(r.url) === 'sl_events') for (const row of JSON.parse(r.body)) if (!sl.some(x => x.row_id === row.row_id)) sl.push(row);
  const answers = {};
  for (const r of reqs) if (r.resp) { const k = table(r.url); (answers[k] = answers[k] || {})[r.resp] = (answers[k][r.resp] || 0) + 1; }
  let slThere = 0; const perf = sl.filter(x => x.event === 'perf');
  for (const x of sl) { const q = await get(`sl_events?row_id=eq.${x.row_id}&select=row_id`); if (Array.isArray(q.body) && q.body.length === 1) { slThere++; x.there = true; } }
  L.push('', '## sl_events (mağaza kohortu sl1)', '',
    `- Gönderilen: ${sl.length} satır (${[...new Set(sl.map(x => x.event))].map(e => `${e} ${sl.filter(x => x.event === e).length}`).join(', ') || 'yok'}); sunucuda: ${slThere}/${sl.length}`,
    `- perf: ${perf.length} satır, sunucuda ${perf.filter(x => x.there).length}` + (perf.length ? ` · ilk: \`${perf[0].value}\`` : ''),
    `- Sunucu cevapları: ${Object.entries(answers).map(([k, v]) => `${k} ${Object.entries(v).map(([s, c]) => `${s}×${c}`).join(' ')}`).join(' · ') || 'kayıt yok'}`);
  L.push('', `**Sonuç:** ${same}/${n} deneme aynı.` + (n ? '' : ' Gönderimde attempt_logs isteği yok.'),
    '', 'Not: v_moves sunucuda yayın anahtarına kapalı; buradaki v_moves, docs/sql/023\'teki görünümün JS kopyasıyla gönderilen attempt_logs satırından hesaplandı. Sunucudaki görünümle karşılaştırma için (Supabase SQL düzenleyicisi, yalnız SELECT):',
    '', '```sql', `select v.move_no, v.kind, v.piece, v.dir, v.t_ms, m.kind as m_kind, m.t_ms as m_t_ms from v_moves v full join moves m using (row_id, move_no) where row_id in (${[...att.keys()].map(k => `'${k}'`).join(', ') || "''"}) and (v.kind is distinct from m.kind or v.t_ms is distinct from m.t_ms) order by move_no;`, '```', '(0 satır = aynı.)');
  const text = L.join('\n') + '\n';
  if (outFile) fs.writeFileSync(outFile, text);
  console.log(`[e2e136] ${same}/${n} deneme v_moves = moves; attempt_logs okuma HTTP ${probe.status}; sl_events ${slThere}/${sl.length} sunucuda, perf ${perf.filter(x => x.there).length}/${perf.length}`);
})().catch(e => { console.error(e); process.exit(1); });
