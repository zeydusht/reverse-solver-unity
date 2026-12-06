# PM_MESAJ_135: Veri v3: hamle kaydını tamamla ve sıkıştır, oturum düzelt, soft launch panosu

**Ne zaman:** PM_133 bittikten sonra (PM_134'ten önce). Aynı dal: `magaza-1.0`.
- **iOS build yok:** Değişiklikler bir sonraki toplu TestFlight build'ine girecek.
- **`live/`'a yayın yok:** `live/config.json`'a yalnız §3'teki yeni anahtar eklenecek, PM onayıyla.
- **Akış:** PM_132 §6 düzeni.

## 0. Neden
**Zeyd (6 Aralık):**
- "İşimize yarayacak her türlü veriyi toplayalım."
- "Her oyuncunun bir bölümde hangi parçaya önce dokunduğu, sonra hangisine; sağdakine mi soldakine mi gittiği, art arda mı kaydırdığı, iki parça arası kaç saniye…"
- "Bunlarla standart oyuncuyu taklit eden çözen modeli eğitelim. Üreten model onunla çalışsın."
- Ayrıca D1/D7/D30 ve bölüm bölüm bırakma (churn) panosu istiyor.

**PM'in kontrolü:**
- **Mevcut kayıt:** `moves` tablosu zaten bunu büyük ölçüde tutuyor (99.652 satır):
  - olaylar: `start`, `touch` (`hold_ms` ile), `exit`/`jam` (`dir`, `input` = flick/drag), booster'lar, `pause`/`resume`, `hide`/`show`, `quit`;
  - her olayda `think_ms`, `time_left` ve bomba sayaçları (`fuses`).
- **Model v3:** Bu veriyle eğitildi (`docs/model/README.md`: pt1'in 29.989 hamlesi, "seçim beyni", süre modeli, simülatör, üretici).
- **Mağaza build'i de gönderiyor:** sl1'de 1.345 satır var.

**Eksikler:**
1. **Rehberli hamle ayrılmıyor.** Ders, ipucu ve "mesela bunu kaydır" desteği (PM_133) altında yapılan hamleler serbest hamlelerle karışıyor; model bunları "insanın kendi seçimi" sanar. **En kritik eksik.**
2. **Dokunma noktası yok.** Parçanın neresine, ekranın neresine dokunulduğu, sürükleme mesafesi ve süresi, başlayıp vazgeçilen sürükleme bilinmiyor.
3. **Bağlam olayları yok:** ipucu gösterildi/kayboldu, ders adımı, çekiç reddi, değnek bölgesi.
4. **Oturum numarası bozuk.** `plays.session` her oyuncuda tek değer. Oturum sayısı ve uzunluğu hesaplanamıyor.
5. **Boyut:** Bir satır ~290 bayt; pt1'de oyuncu başına ~1.900 satır. Birkaç bin kurulumla `moves` yüzlerce MB olur, veritabanı sınırına dayanır. Bugün toplam 43 MB.

## 1. Deneme başına sıkıştırılmış kayıt: `attempt_logs`
- **Yeni tablo:** Her deneme bir satır. Olaylar tek bir kompakt dizi.
  - **Satır alanları:** `row_id` (benzersiz, tekrar gönderimde çift kayıt olmasın), `player`, `device_id`, `session_id`, `cohort`, `platform`, `app_version`, `content_version`, `level_id`, `level_version`, `lv`, `attempt`, `result`, `dur`, `screen_w`, `screen_h`, `cell_pt` (tahtadaki hücrenin pt boyu), `events` (jsonb).
  - **Olay biçimi:** `events` dizisinin her elemanı kısa bir dizi `[t_ms, tür, parça, yön, x, y, a, b, g]`.
    - `x`, `y`: tahtaya göre 0–1, iki ondalık.
    - `a`, `b`: türe göre ek sayılar.
    - `g`: rehber bayrağı (aşağıda).
    - Alan anlamları `docs/veri/OLAY_SOZLUGU.md`'de yazılı olsun.
- **Olay türleri.** Mevcutlar aynen korunur: `start`, `touch`, `exit`, `jam`, `scissors`, `wand`, `hammer`, `clock`, `pause`, `resume`, `hide`, `show`, `quit`. Mevcut alanlar da (`think_ms`, `hold_ms`, `input`, `time_left`, `fuses`) bir yerde korunur. Yeni türler:
  - `cancel`: parçaya dokunup sürükledi ama hamle olmadan bıraktı. `a` = sürükleme mesafesi (hücre), `b` = süre (ms).
  - `exit`/`jam` için `a` = sürükleme mesafesi, `b` = sürükleme süresi.
  - `hint_on` / `hint_off`: ipucunun gösterildiği parça.
  - `assist_on` / `assist_off`: PM_133'teki "mesela bunu kaydır" desteği.
  - `lesson_step`: ders adım kimliği; başlangıç ve bitiş.
  - `hammer_reject`: bomba ya da kilit reddi.
  - `wand_region`: seçilen bölge.
  - `chain_break`: çekiçle kopan zincir.
- **Rehber bayrağı `g`:**
  - 0 = serbest;
  - 1 = ders rehberi altında;
  - 2 = ipucu ekrandayken;
  - 3 = destek ekrandayken;
  - 4 = ders uygulama kısmı (serbest ama dersin içinde).
- **Gönderim:**
  - Deneme bitince ve uygulama arka plana geçince.
  - Gönderilemeyenler cihazda kuyruğa yazılır (en fazla 2 MB), sonraki açılışta tekrar denenir.
  - Aynı `row_id` ikinci kez gelirse yok sayılır.
- **Güvenlik:**
  - Anon yalnız ekleyebilir (insert), okuyamaz.
  - RLS açık. Mevcut tablolarla aynı düzen (`docs/sql/` sıradaki numara).
- **Uyumluluk:**
  - `v_moves` adlı bir görünüm `attempt_logs`'u **`moves` tablosunun sütunlarıyla** açsın. `Tools/model/build_dataset.py` gibi mevcut analizler hiçbir değişiklik olmadan ya da yalnız tablo adını değiştirerek çalışsın. Bunu `build_dataset.py` ile dene.
  - `docs/model/README.md`'ye tek satır ekle.
- **Geçiş:**
  - İlk aşamada oyun **ikisine birden** yazsın (`moves` + `attempt_logs`).
  - 20 denemede iki kaydın olay olay aynı olduğunu doğrula.
  - Sonra `moves` yazımını kapatan bir bayrak koy (`live/config.json`: `"log_moves_legacy": true`, varsayılan açık). Kapatma kararı PM'de.

## 2. Oturum ve kurulum
- **`session_id`:** Her uygulama açılışında yeni bir UUID. Uygulama 30 dk'dan uzun arka planda kalırsa da yeni.
  - `plays`, `attempt_logs` ve `sl_events`'e yazılsın.
  - `plays.session`'daki eski davranışı düzelt.
- **Kurulum:**
  - `first_open` her kurulumda **bir kez** gönderilsin, `device_id` ile.
  - Kurulum tarihi bundan alınır. Web'de karşılığı ilk ziyaret.
  - Mevcut davranışı kontrol et, raporla.

## 3. Örnekleme anahtarı
- **Ayar:** `live/config.json` → `"log_detail_rate": 1.0`. Oyuncu başına bir kez çekilen rastgele sayıya göre, oyuncu ya hep detaylı kayıt verir ya hiç vermez.
- **Etki:** `plays` ve `sl_events` her zaman tam kalır; örnekleme yalnız `events` dizisini etkiler.
- **Yayın:** `live/`'a bu anahtarı ekleyen yayın PM onayıyla.

## 4. Pano: SQL görünümleri + okuma rehberi
**Yer:** Görünümler `docs/sql/` sıradaki numarada.
- **Erişim:** Yalnız service role okuyabilir. Anon ve authenticated için `revoke all`, `security_invoker = on` (021'deki ders).
- **Veri kapsamı:** Hepsi `excluded_players` ve `excluded_devices`'ı dışarıda bırakır, ve `cohort` ile filtrelenebilir.

| Görünüm | Ne gösterir |
|---|---|
| `v_installs` | cihaz başına kurulum günü (İstanbul saati), cohort, platform, sürüm |
| `v_retention` | kurulum günü grupları: kurulum sayısı, D1, D3, D7, D14, D30 (klasik: tam o gün geri gelen) ve "D1+" (sonraki herhangi bir gün) |
| `v_level_funnel` | bölüm başına: ulaşan oyuncu, orada bırakan, kayıptan sonra bırakan, ilk deneme kazanma, kazanana düşen deneme, kayıp türleri, "duvar" işareti (bırakma oranı ≥ %10 ve kazanma < %50) |
| `v_first_session` | oyuncunun ilk oturumu: dakika, bölüm, bitirdiği son bölüm |
| `v_sessions` | oyuncu-gün başına oturum sayısı ve uzunluğu |
| `v_ads_daily` | gün başına reklam teklifi, gösterim, ödül, hata, gelir (sl_events) |
| `v_boosters` | bölüm başına booster kullanımı (ilk deneme ve sonrası) |
| `v_guided_share` | bölüm başına rehberli / serbest hamle oranı (`g`) |

- **Okuma rehberi:** `docs/veri/PANO.md`. Her görünüm için 2–3 cümle: ne ölçer, nasıl yorumlanır, sektör kıyası. Kıyas için kaynak: GameAnalytics 2026 raporu (D1 ortanca ~%22, en iyi %10 ~%40; D7 ortanca ~%4, en iyi %10 ~%12; D30 ortanca ~%0,7). Zeyd'in öğrenmesi için yazılıyor: sade Türkçe, örnekli.
- **pt1 sağlama:** pt1 cohort'u için çıktılar PM'in elle hesapladığıyla tutmalı:
  - 53 oyuncu, D1 7, D3 4, D7 0;
  - 8. bölüme 34 kişi ulaştı, 8–10'da 13 kişi bıraktı.
  - Tutmazsa nedenini yaz.

## 5. Gizlilik
- **Kayıtlar anonim:** Kişisel veri yok. Yalnız rastgele oyuncu ve cihaz kimliği; IDFA ve isim yok.
- **Kontrol et:**
  - `docs/privacy/` gizlilik metni oyun içi kullanım verisini (hamleler, dokunmalar, süreler) anlatıyor mu?
  - `docs/MAGAZA.md`'deki App Store gizlilik etiketi "Usage Data → Product Interaction, kimliğe bağlı değil, takip için değil" kapsıyor mu?
- **Değişiklik gerekiyorsa:** Metni güncelle. Etiket değişikliğini rapora "Zeyd App Store Connect'te şunu işaretlemeli" diye adım adım yaz. Claude Code ASC'ye dokunmaz.

## 6. Kontrol
- **Gerçek uçtan uca deneme:** Yerel web build'de 1. bölüm (ders + destek + ipucu), 7 (zincir), 13 (çekiç reddi) ve 25 (değnek) oynansın.
- **Doğrula:**
  - `attempt_logs`'a beklenen olaylar doğru `g` bayraklarıyla düştü mü (tablo).
  - `v_moves` ile `moves` aynı mı.
  - Kuyruk çalışıyor mu (ağ kapalıyken oynayıp açınca gönderim).
  - Bir denemenin kayıt boyutu (bayt), `moves`'a göre kaç kat küçük.
- **Model hattı:** `build_dataset.py` `v_moves`'tan pt1'i yeniden kurabiliyor mu? Satır sayısı aynı mı?
- **Boyut tahmini:** 5.000 kurulum için rapora yaz.

## 7. Teslim
- **Rapor:** `docs/veri/RAPOR_135.md`. Kısa: neler eklendi, doğrulama tabloları, boyut hesabı, gizlilik durumu, Zeyd'e ASC adımları (gerekirse).
- **Belgeler:** `docs/veri/OLAY_SOZLUGU.md` ve `docs/veri/PANO.md`.
- **Web:** `magaza/`'ya yayın yok; önizleme gerekirse `p135/`.
- **Bitiş:** Commit + push, `PROJE_DURUMU`'na tek satır.
- **Özet:** Mesajının en altına kısa özet.
