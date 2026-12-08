# PM_136 §4.4: gerçek deneme kaydı, uçtan uca

Kaynak: verify_build --send --player TEST_P137 --ek c=sl1 (yerel build 5) kaydı · sayfanın Supabase'e gönderdiği 42 istek (gerçekten gitti). 2026-12-08T05:12

- attempt_logs olaylarını yayın anahtarıyla okuma: HTTP 401 (023: anon yalnız row_id görür; beklenen ret)

## 0259a9ef · TEST_P137 S42 win deneme 1 web-p23-2026-11-16j · olay 17, v_moves 17, sunucuda moves 17, attempt_logs satırı sunucuda: var

- **v_moves = moves:** 17 satır, 10 sütun, olay olay aynı (start, exit)

## 93a5b1c9 · TEST_P137 S42 quit deneme 1 web-p23-2026-11-16j · olay 5, v_moves 4, sunucuda moves 5, attempt_logs satırı sunucuda: var

- satır sayısı: v_moves 4, sunucudaki moves 5

## sl_events (mağaza kohortu sl1)

- Gönderilen: 8 satır (first_open 1, session_start 4, perf 2, session_end 1); sunucuda: 8/8
- perf: 2 satır, sunucuda 2 · ilk: `{"fps_avg":59.7,"pct_over20ms":2.4,"max_ms":100,"low_power":false,"thermal":-1,"model":"Chrome 158.0.0.0"}`
- Sunucu cevapları: sl_events 200×1 201×5 · plays 200×3 201×2 · moves 200×1 201×9 · attempt_logs 200×1 201×2

**Sonuç:** 1/2 deneme aynı.

Not: v_moves sunucuda yayın anahtarına kapalı; buradaki v_moves, docs/sql/023'teki görünümün JS kopyasıyla gönderilen attempt_logs satırından hesaplandı. Sunucudaki görünümle karşılaştırma için (Supabase SQL düzenleyicisi, yalnız SELECT):

```sql
select v.move_no, v.kind, v.piece, v.dir, v.t_ms, m.kind as m_kind, m.t_ms as m_t_ms from v_moves v full join moves m using (row_id, move_no) where row_id in ('0259a9ef7ec043b789676aaa39c740bc', '93a5b1c9ee35488296141ace31bc853f') and (v.kind is distinct from m.kind or v.t_ms is distinct from m.t_ms) order by move_no;
```
(0 satır = aynı.)
