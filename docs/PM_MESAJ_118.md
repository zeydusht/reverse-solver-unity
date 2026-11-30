# PM_MESAJ_118: Soft launch için oyuncu modeli ölçümü (oyun davranışı değişmez)

**Push yok, yayın yok.** PM_116 / PM_117A bitince, ayrı dal `olcum-oyuncu`.

## Neden
Arka plan için `docs/model/OYUNCU_MODELI.md`'yi oku. pt1 analizine göre:
- Oyuncu takıldığı bölümde bırakıyor: hiç geçemediği bölümde %61, geçince %4.
- Beceri ilk 5 bölümden ölçülebiliyor, ama ömrü söylemiyor.
- Reklam geliri oynanan bölümle neredeyse birebir gidiyor: rho 0,96.

Soft launch'ta bunları gerçek oyuncularla ölçmek için üç eksik var. Bunlar olmadan LTV hesaplanamaz:
1. Ödüllü reklamın **teklif** edildiği an kaydedilmiyor. Kabul oranı = izledi / teklif ölçülemiyor.
2. AdMob gelir alanının doğru doldurulduğu doğrulanmadı.
3. Oyuncu ve kohort düzeyinde hazır görünüm yok.

## 1. `ad_offer` olayı
- Ödüllü düğme **ekranda göründüğünde** bir satır: `event = 'ad_offer'`, `placement` (r1_sure, r2_altin, r3_booster, r4_hediye), `lv`, `level_id`.
- Aynı ekran yeniden çizilince tekrar yazma. Görünme başına bir kez.
- Reklam hazır değilken düğme gizli kalıyor (mevcut kural). O zaman `ad_offer` yazılmaz, `ad_skipped_not_ready` aynen kalır.
- `SlEventRow` + test: her yerleşim için bir teklif satırı; izleyince `ad_shown`, `ad_reward` sırası.
- 019, 020 ve 020b canlıda kurulu (27-28 Kasım). 020b, oyunun gönderme yöntemi (`on_conflict=row_id`) için gereken izni ekledi; canlıda denendi. Oyunda bir şey değiştirme.

## 2. AdMob geliri
- `ad_shown.revenue`: `OnAdPaid` → `AdValue.Value / 1.000.000`. Birim USD; AdMob gösterim düzeyi gelirde yalnız USD veriyor.
- `value` alanına kesinlik türünü yaz: `Precise`, `Estimated`, `PublisherProvided` ya da `Unknown`. Test reklamlarında `Unknown` gelir; bu normal.
- `OnAdPaid` geç gelebilir ya da `ad_shown`'dan sonra düşebilir. Aynı gösterimi tek satırda topla ya da `ad_paid` diye ayrı satır yaz; hangisi temizse onu seç, raporda nedenini yaz.
- Test: sahte sağlayıcıyla 5.000 mikro → 0,005.

## 3. SQL 020: PM YAZDI, sen SQL yazma
- `docs/sql/020_oyuncu_modeli.sql` canlıda kurulu (27 Kasım, 019'la birlikte). Yerel PostgreSQL'de sahte sl1 verisiyle sınanmıştı.
- `docs/sql/020b_sl_events_yetki.sql`: oyunun "aynı row_id varsa atla" gönderimi için izin düzeltmesi (`sl_events` ve `continue_events`). Canlıda kurulu (28 Kasım).
- **Neler var:**
  - `sl_events.event` kontrolüne `ad_offer` ve `ad_paid` eklendi;
  - `v_sl_oyuncu` (cihaz başına bir satır) ve `v_sl_kohort_ltv`;
  - `player_predictions` (değişmez, yalnız servis rolü) ve `v_sl_tahmin_karsilastir`;
  - cihaz düzeyinde dışlama `v_sl_dislanan_cihaz`: Zeyd'in cihazları ve bir kez bile Zeyd / test adıyla oynamış cihazlar. "a", "aa" gibi kısa adlı yabancı oyuncular artık dışarıda kalmıyor.
  - bütün `v_sl_*` görünümleri dışarıya (anon anahtarına) kapalı. Oyun bunları **okumasın**; yalnız `sl_events`'e ve `plays`'e yazsın.
- **Oyunun göndermesi gerekenler** (görünümler bunlara göre yazıldı):
  - `ad_offer` satırında `placement` ve `lv` dolu olsun.
  - Gelir **ya** `ad_shown.revenue`'da **ya** ayrı `ad_paid` satırında olsun, ikisinde birden değil. `ad_paid` satırında da `placement` ve `lv` olsun.
  - Olay adları yalnız şunlar: `first_open, session_start, session_end, att_status, ad_offer, ad_shown, ad_paid, ad_reward, ad_failed, ad_skipped_not_ready, crash, audio_decode_fail`. Başka ad yazılırsa satır reddedilir.

## 4. Rapor ve tahmin betikleri: PM YAZDI, sen yazma
- Hazır ve sahte sl1 CSV'siyle uçtan uca çalışıyor (27 Kasım gecesi):
  - `Tools/model/oyuncu/tahmin/rapor_sl1.py`: huni, bölüm başına bırakma, segment payları + D1/D7 + gelir, reklam kabul oranı ve eCPM, kohort LTV eğrisi, pt1 ile yan yana.
  - `Tools/model/oyuncu/tahmin/calistir.py`: oyuncu başı tahmin CSV'si (beceri Elo, beklenen bölüm, beklenen gelir, segment, risk).
  - Arka plan: `docs/model/TAHMIN_MODELI.md`.
- **Senden istenen:**
  - 020'deki `player_predictions` sütunları `calistir.py` çıktısıyla aynı olsun: `device_id, model_version, made_at, horizon_days, pred_levels, pred_revenue_usd, segment, risk, detail jsonb`. `horizon_days` boş olabilir (ömür = içerik sonuna kadar).
  - Betikler `v_sl_attempts` ve `v_sl_events`'i olduğu gibi okur (`tahmin/sql/cekim.sql`). Bu görünümlerin sütun adlarını değiştirme.
  - `ad_offer` satırında `placement` ve `lv` dolu olsun; kabul oranı yerleşime göre hesaplanıyor.
  - Testlerden sonra bir kez çalıştır, hatasız bittiğini rapora yaz (eksik paket varsa önce `pip install -r Tools/model/requirements.txt`):
    `cd Tools/model/oyuncu && python -m tahmin.rapor_sl1 --sahte --cikti ../out/tahmin/sl1_sahte`

## 5. Canlı yazma sınaması (020b kurulu)
- Projedeki Supabase adresi ve anon anahtarıyla, oyunun kullandığı başlıklarla iki istek gönder:
  - `POST /rest/v1/sl_events?on_conflict=row_id`, `Prefer: resolution=ignore-duplicates,return=minimal`, gövde `[{"row_id":"pm118-test-1","event":"ad_offer","cohort":"test","placement":"r1_sure","lv":1}]`;
  - `POST /rest/v1/continue_events?on_conflict=row_id`, aynı başlıklar, gövde `[{"row_id":"pm118-test-c1","attempt_row_id":"pm118-test-a1","level_id":"test","level_version":1,"attempt":1,"continue_no":1,"kind":"time","price":0,"seconds":30,"coins_before":0,"result":"accepted","cohort":"test","continue_type":"ad"}]` (canlı tabloda bu sütunlar zorunlu).
- Her birini **iki kez** gönder. Dört istekte de 201 beklenir (ikinci gönderim atlanır). Başka kod gelirse dur, kodu ve cevabı rapora yaz.
- Anahtarı hiçbir dosyaya ve rapora yazma. `cohort = 'test'` satırları görünümlere girmez (yalnız sl1 okunur).

## Bitiş
- Testler yeşil. Oyun davranışı değişmedi; yalnız telemetri eklendi.
- Rapor: `docs/model/PM118_RAPOR.md`.
- Mesajının en altında çok kısa özet. Önizleme linki varsa ekle.
