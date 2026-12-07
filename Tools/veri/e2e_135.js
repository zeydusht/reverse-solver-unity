// PM_135 §6: the local end-to-end check of the attempt log, from what the game tried to send.
//   node Tools/ekip/yeni_oyuncu.js --lv 1,7,13,25 --tarz duz,sabirsiz --yakala <cap.jsonl> [--cevrimdisi 1] ...
//   node Tools/veri/e2e_135.js <cap.jsonl> [out.md]
// Reads the caught Supabase requests (nothing reached the server) and writes: the attempts with their events, the
// guide flag (g) by kind and level, v_moves (docs/sql/023, in JS) against the moves rows event by event, the offline
// queue, the sessions, and bytes per attempt against moves.
const fs = require('fs'), zlib = require('zlib');
const [cap, outFile] = process.argv.slice(2);
const reqs = fs.readFileSync(cap, 'utf8').split('\n').filter(Boolean).map(l => JSON.parse(l));
const LEGACY = new Set(['start', 'touch', 'exit', 'jam', 'tut', 'hammer', 'scissors', 'wand', 'clock', 'pause', 'resume', 'hide', 'show', 'quit']);
const table = u => u.replace(/^\/rest\/v1\//, '').replace(/\?.*$/, '');
const rows = { attempt_logs: [], moves: [], plays: [] };
const sent = { attempt_logs: new Set(), moves: new Set(), plays: new Set() };
for (const r of reqs) {
  const t = table(r.url); if (!rows[t] || !r.body) continue;
  for (const row of JSON.parse(r.body)) {
    rows[t].push({ ...row, _run: r.run, _offline: r.offline, _t: r.t });
    if (!r.offline) sent[t].add(t === 'moves' ? row.row_id + '-' + row.move_no : row.row_id);
  }
}
// the server keeps the first row per key (ignore-duplicates): the first one that went through
const first = (list, key) => { const m = new Map(); for (const r of list) if (!r._offline && !m.has(key(r))) m.set(key(r), r); return m; };
const att = first(rows.attempt_logs, r => r.row_id), mv = first(rows.moves, r => r.row_id + '-' + r.move_no), pl = first(rows.plays, r => r.row_id);
const L = ['# PM_135 uçtan uca: yakalanan gönderimler', '', `Kaynak: \`${cap}\` · ${reqs.length} istek (${reqs.filter(r => r.offline).length} çevrimdışı reddedildi)`, ''];

// v_moves in JS
const vmoves = a => {
  let no = 0; const out = [];
  for (const e of a.events || []) {
    if (!LEGACY.has(e[1])) continue;
    const at = i => e.length > i ? e[i] : null;
    out.push({ move_no: no++, kind: e[1], piece: e[2], dir: at(3), t_ms: e[0], think_ms: at(9), time_left: at(10), fuses: at(11) ?? '', hold_ms: at(12), input: at(13) });
  }
  return out;
};
const COLS = ['move_no', 'kind', 'piece', 'dir', 't_ms', 'think_ms', 'time_left', 'fuses', 'hold_ms', 'input'];
let same = 0, compared = 0, partial = 0; const diffs = [];
const perAttempt = [];
for (const a of att.values()) {
  const v = vmoves(a);
  const m = [...mv.values()].filter(r => r.row_id === a.row_id).sort((x, y) => x.move_no - y.move_no);
  const evBytes = JSON.stringify(a).length - 2 - (a._run + '').length;   // (the _ fields are ours)
  const row = Object.fromEntries(Object.entries(a).filter(([k]) => !k.startsWith('_')));
  const mvRows = m.map(r => Object.fromEntries(Object.entries(r).filter(([k]) => !k.startsWith('_'))));
  const aBytes = JSON.stringify(row).length, mBytes = mvRows.reduce((s, r) => s + JSON.stringify(r).length, 0);
  const aGz = zlib.gzipSync(JSON.stringify(row)).length;
  perAttempt.push({ a, n: (a.events || []).length, legacy: v.length, moves: m.length, aBytes, mBytes, aGz });
  if (!a.events) continue;
  if (m.length !== v.length) { partial++; diffs.push(`${a.row_id.slice(0, 8)} lv ${a.lv}: v_moves ${v.length} satır, moves ${m.length} (gönderilmemiş kuyruk ya da eksik)`); if (m.length > v.length || m.length === 0) continue; }
  compared++;
  let ok = true;
  for (let i = 0; i < m.length; i++) for (const c of COLS) {
    const x = v[i][c] ?? null, y = m[i][c] ?? null;
    if (String(x) !== String(y)) { ok = false; if (diffs.length < 40) diffs.push(`${a.row_id.slice(0, 8)} lv ${a.lv} #${i} ${c}: olay ${JSON.stringify(x)} / moves ${JSON.stringify(y)}`); }
  }
  if (ok && m.length === v.length) same++;
}
L.push('## Denemeler', '', '| row_id | lv | sonuç | open | olay | eski tür | moves satırı | attempt_logs B | gzip B | moves B (toplam) | oturum = plays.session |', '|---|---|---|---|---|---|---|---|---|---|---|');
for (const p of perAttempt.sort((x, y) => x.a._t - y.a._t)) {
  const pr = pl.get(p.a.row_id);
  L.push(`| ${p.a.row_id.slice(0, 8)} | ${p.a.lv} | ${p.a.result} | ${p.a.open} | ${p.n} | ${p.legacy} | ${p.moves} | ${p.aBytes} | ${p.aGz} | ${p.mBytes} | ${pr ? (pr.session === p.a.session_id ? 'evet' : 'HAYIR') : '-'} |`);
}
const tot = perAttempt.filter(p => p.a.events);
const sum = f => tot.reduce((s, p) => s + f(p), 0);
L.push('', `**v_moves = moves:** ${same}/${compared} deneme olay olay aynı` + (partial ? ` (${partial} denemede moves satırları eksik geldi; aşağıda)` : '') + '.', '');
if (diffs.length) L.push('Farklar:', '', ...diffs.map(d => '- ' + d), '');
L.push(`**Boyut:** ${tot.length} deneme, ${sum(p => p.n)} olay. attempt_logs ${sum(p => p.aBytes)} B (deneme başı ${Math.round(sum(p => p.aBytes) / Math.max(1, tot.length))} B, gzip ${Math.round(sum(p => p.aGz) / Math.max(1, tot.length))} B); aynı denemelerin moves satırları ${sum(p => p.mBytes)} B (deneme başı ${Math.round(sum(p => p.mBytes) / Math.max(1, tot.length))} B).`, '');

// g by level and kind
const g = new Map();
for (const a of att.values()) for (const e of a.events || []) {
  const k = `${a.lv}|${e[1]}`; if (!g.has(k)) g.set(k, [0, 0, 0, 0, 0]); g.get(k)[e[8]]++;
}
L.push('## Rehber bayrağı (g) bölüm ve türe göre', '', '| lv | tür | 0 serbest | 1 ders | 2 ipucu | 3 destek | 4 uygulama |', '|---|---|---|---|---|---|---|');
for (const [k, c] of [...g].sort((x, y) => { const [la, ka] = x[0].split('|'), [lb, kb] = y[0].split('|'); return la - lb || ka.localeCompare(kb); }))
  L.push(`| ${k.split('|')[0]} | ${k.split('|')[1]} | ${c.join(' | ')} |`);
L.push('');

// the new kinds seen
const kinds = new Map();
for (const a of att.values()) for (const e of a.events || []) if (!LEGACY.has(e[1])) kinds.set(e[1], (kinds.get(e[1]) || 0) + 1);
L.push('## Yeni türler', '', [...kinds].map(([k, n]) => `${k} ${n}`).join(' · ') || 'yok', '');
// examples: one of each new kind
L.push('Örnekler:', '');
const seen = new Set();
for (const a of att.values()) for (const e of a.events || []) if (!LEGACY.has(e[1]) && !seen.has(e[1])) { seen.add(e[1]); L.push(`- lv ${a.lv}: \`${JSON.stringify(e)}\``); }
for (const k of ['exit', 'jam', 'touch']) for (const a of att.values()) { const e = (a.events || []).find(x => x[1] === k && x[4] != null); if (e && !seen.has(k)) { seen.add(k); L.push(`- lv ${a.lv}: \`${JSON.stringify(e)}\``); } }
L.push('');

// offline queue
const off = rows.attempt_logs.filter(r => r._offline), offIds = new Set(off.map(r => r.row_id));
const later = [...offIds].filter(id => att.has(id));
L.push('## Çevrimdışı kuyruk', '', offIds.size
  ? `${offIds.size} deneme satırı çevrimdışıyken gönderilemedi; ${later.length}/${offIds.size} tanesi sonra (ağ gelince, sonraki açılışta) gitti. moves: ${new Set(rows.moves.filter(r => r._offline).map(r => r.row_id + '-' + r.move_no)).size} satır reddedildi, ${[...new Set(rows.moves.filter(r => r._offline).map(r => r.row_id + '-' + r.move_no))].filter(k => mv.has(k)).length} tanesi sonra gitti.`
  : 'çevrimdışı koşu yok', '');
// sessions
const sess = new Set([...att.values()].map(a => a.session_id));
L.push('## Oturum', '', `attempt_logs'ta ${sess.size} oturum kimliği (her sayfa açılışı yeni oturum). plays.session ile eşleşmeyen: ${[...att.values()].filter(a => pl.has(a.row_id) && pl.get(a.row_id).session !== a.session_id).length}.`, '');
const out = L.join('\n');
if (outFile) fs.writeFileSync(outFile, out); else console.log(out);
console.log(`[e2e135] ${att.size} deneme, v_moves=moves ${same}/${compared}, yeni türler: ${[...kinds.keys()].join(',')}`);
