# PM_137: gerçek deneme kaydı, uçtan uca (son build)

**Sonuç: 2/3 deneme aynı.**

**Kazanılan iki denemede** (Z03, S42) `v_moves` ile sunucudaki `moves` olay olay aynı. `sl_events` 11/11 ve `perf` 2/2 sunucuda.

**Üçüncüsü (S42 bırakma, M5'in sayfa yenilemesi):**
- Sunucudaki `moves`'ta 5 satır var: start, jam, touch, hide 5445 ms, **hide 7461 ms**.
- Deneme kaydının sunucuya giden hâli 5 olay içeriyor: start, jam, cancel, touch, hide 5445. Görünüm `cancel`'ı saymaz, yani 4 satır.
- Eksik olan, sayfa yenilenirken gelen ikinci "gizlendi".

**Neden:**
- Gizlenince `moves` satırı hemen gönderiliyor. Açık denemenin kaydı ise yalnız cihaza yazılıyor (PM_135 kararı: deneme sürebilir, gönderim dönüşte ya da sonraki açılışta).
- Web'de bu yazma IndexedDB'ye eşzamansız gidiyor. Sayfa kapanırken yetişemeyebiliyor.
- Sonraki açılışta ilk gizlenmenin kaydı gönderildi.
- §1'deki düzeltme (ikinci gizlenme ilk kaydın yerini alır) bellekte çalışıyor. Yazmanın kendisi tarayıcıya bağlı.
- **iPhone uygulamasında** kayıt diske eşzamanlı yazılıyor (`PlayerPrefs.Save`), bu yüzden bu açık orada beklenmez. Bunu ancak TestFlight verisi kesinleştirir.
- **Etkisi:** yalnız web'de, sayfa kapanırken deneme kaydının son "gizlendi" anı eksik kalabiliyor. Hamleler ve sonuç tam.

**Kontrol (PM, Supabase SQL düzenleyicisi, yalnız SELECT):** aşağıdaki sorgu 0 satır döndürürse sunucudaki görünüm de aynı demektir.

---

Kaynak: verify_build --send --player TEST_P137B --ek c=sl1 (yerel build 12, p137) kaydı · sayfanın Supabase'e gönderdiği 77 istek (gerçekten gitti). 2026-12-08T14:24

- attempt_logs olaylarını yayın anahtarıyla okuma: HTTP 401 (023: anon yalnız row_id görür; beklenen ret)

## ed627d08 · TEST_P137B Z03 win deneme 1 web-p23-2026-11-16j · olay 40, v_moves 39, sunucuda moves 39, attempt_logs satırı sunucuda: var

- **v_moves = moves:** 39 satır, 10 sütun, olay olay aynı (start, touch, hide, show, exit)

## c2cda4b6 · TEST_P137B S42 win deneme 1 web-p23-2026-11-16j · olay 17, v_moves 17, sunucuda moves 17, attempt_logs satırı sunucuda: var

- **v_moves = moves:** 17 satır, 10 sütun, olay olay aynı (start, exit)

## e28385f4 · TEST_P137B S42 quit deneme 1 web-p23-2026-11-16j · olay 5, v_moves 4, sunucuda moves 5, attempt_logs satırı sunucuda: var

- satır sayısı: v_moves 4, sunucudaki moves 5

## sl_events (mağaza kohortu sl1)

- Gönderilen: 11 satır (first_open 2, session_start 5, session_end 2, perf 2); sunucuda: 11/11
- perf: 2 satır, sunucuda 2 · ilk: `{"fps_avg":59.7,"pct_over20ms":2.4,"max_ms":101,"low_power":false,"thermal":-1,"model":"Chrome 158.0.0.0"}`
- Sunucu cevapları: sl_events 200×1 201×7 · moves 200×1 201×22 · plays 200×4 201×3 · attempt_logs 200×1 201×3

**Sonuç:** 2/3 deneme aynı.

Not: v_moves sunucuda yayın anahtarına kapalı; buradaki v_moves, docs/sql/023'teki görünümün JS kopyasıyla gönderilen attempt_logs satırından hesaplandı. Sunucudaki görünümle karşılaştırma için (Supabase SQL düzenleyicisi, yalnız SELECT):

```sql
select v.move_no, v.kind, v.piece, v.dir, v.t_ms, m.kind as m_kind, m.t_ms as m_t_ms from v_moves v full join moves m using (row_id, move_no) where row_id in ('ed627d084ef14964bfe74d51d8b274ba', 'c2cda4b6c77549578b793f889cbd4a2c', 'e28385f44e8c444799627b88d4cf3f86') and (v.kind is distinct from m.kind or v.t_ms is distinct from m.t_ms) order by move_no;
```
(0 satır = aynı.)
