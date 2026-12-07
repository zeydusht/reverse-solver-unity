# PM_135 raporu: Veri v3 (7 Aralık 2026 gecesi)

Dal `magaza-1.0`. iOS build yok, `live/` ve `magaza/` yayını yok. Supabase'e **hiçbir şey yazılmadı**: tablo ve görünümler SQL dosyası olarak hazır, Zeyd "çalıştır" deyince uygulanacak (bellek kuralı).

## Durum (madde madde)

| § | İş | Durum |
|---|---|---|
| 1 | `attempt_logs` (deneme başı tek satır, kompakt olay dizisi) | Kod hazır ve oyunda; tablo SQL'i `docs/sql/023_attempt_logs.sql` **uygulanmadı** |
| 1 | Yeni olaylar: cancel, dokunma x/y, sürükleme mesafe/süre, hint/assist on/off, lesson_step, hammer_reject, wand_region, chain_break, g bayrağı | Kod hazır; yerel uçtan uca ölçüm aşağıda |
| 1 | `v_moves` (moves'un sütunları) | SQL hazır; pt1 verisiyle salt okunur sağlama: **81.178 satır olay olay aynı** (62 eksik moves satırlı deneme hariç, aşağıda) |
| 1 | Çift yazma (`moves` + `attempt_logs`), `log_moves_legacy` | Kodda; varsayılan `true` (eski tablo yazılmaya devam) |
| 2 | Oturum kimliği (açılışta ve 30 dk arka plandan sonra yeni) → plays, attempt_logs, sl_events | Kodda |
| 2 | first_open | Kontrol edildi, değişiklik yok (aşağıda) |
| 3 | `log_detail_rate` (oyuncu başı tek çekiliş) | Kodda; varsayılan 1.0 |
| 4 | Pano görünümleri (8 + 2 yardımcı) `docs/sql/024_pano.sql`, okuma kılavuzu `docs/veri/PANO.md` | SQL hazır, **uygulanmadı**; pt1 sağlaması salt okunur sorguyla yapıldı |
| 5 | Gizlilik metni ve App Store etiketi | Metin repoda güncellendi (yayınlanmadı), etiket değişmiyor |
| 6 | Yerel uçtan uca | **Geçti** (aşağıda); çekiç reddi kaydındaki hata bulundu ve düzeltildi |

## Zeyd'in yapacakları
1. Supabase'de `docs/sql/023_attempt_logs.sql`, sonra `docs/sql/024_pano.sql` için **"çalıştır"** demek (Claude çalıştırır). Önce 023: oyun yeni tabloya yazmaya başlamadan tablo olmalı. Tablo yokken oyunun gönderdiği satırlar 404 alıp kenara ayrılır, sonra gönderilmez (bkz. "karar verdim" 6).
2. App Store Connect'te **değişiklik yok** (aşağıda §5).
3. Gizlilik sayfasının yeni metni bir sonraki gh-pages yayınıyla çıkacak (PM onayıyla).

## §2 Oturum ve first_open
- **Oturum kimliği** (`AppSession`): uygulama her açılışta yeni bir kimlik alır. Arka planda 30 dakikadan uzun kalıp dönünce de yeni kimlik alır. Aynı kimlik üç yere yazılır:
  - `plays.session` (eskiden kurulum kimliğiydi, her oyuncuda tek değerdi);
  - `attempt_logs.session_id`;
  - `sl_events.session`.
- **sl_events'te değişen:**
  - `session_start` yalnız yeni oturumda yazılır (eskiden 1 dk arka plandan sonra yazılıyordu).
  - `session_end` her arka plana gidişte yazılmaya devam eder, çünkü uygulama orada kapatılabilir. Bir oturumun süresi = o oturumun en büyük `session_end.seconds` değeri.
  - Reklam kuralının "ilk oturumun ilk 10 dakikası" artık 30 dk tanımıyla sayılır. **Karar verdim:** tek oturum tanımı olsun.
- **first_open:** Mevcut davranışı kontrol ettim, değiştirmedim.
  - Yalnız mağaza kohortu (`sl1`) gönderir. Kurulum başına bir kez yazılır (cihazda `rs_sl_first_open` anahtarı).
  - Satırında `device_id` var (iOS'ta IDFV, `TelemetryMeta`).
  - Web playtest kohortlarında `sl_events` yok. Orada kurulum = ilk `plays` satırı (`v_installs` böyle sayar).
  - Uygulama silinip yeniden kurulursa first_open yeniden gelir; IDFV de değişebilir. Pano kurulumu `device_id` yoksa oyuncu adıyla sayar.

## §3 Örnekleme
- `log_detail_rate` (varsayılan 1.0): her oyuncu bir kez 0–1 arası bir sayı çeker, cihazda saklanır (`rs_detail_draw`). Sayı orandan küçükse olayları gönderir.
  - Oran düşürülünce aynı oyuncular hep içeride ya da hep dışarıda kalır.
  - Dışarıda kalanın satırı yine gider ama `events = null` olur (sonuç, süre, olay sayısı kalır).
- `log_moves_legacy` (varsayılan `true`): eski `moves` tablosu yazılmaya devam eder. `false` olunca yalnız `attempt_logs` yazılır.
- İki anahtar da kodda varsayılanla duruyor. `live/config.json`'a **eklenmedi** (PM onayı gerekir). Eklenmezse varsayılanlar geçerli.

## §5 Gizlilik
- **App Store etiketi** (`docs/MAGAZA.md`): "Usage Data → Product Interaction, bağlı değil, izleme yok" zaten bunu kapsıyor. Dokunma noktası ve sürükleme de ürün içi etkileşim. ASC'de **değişiklik gerekmiyor**.
- **Gizlilik metni** (`docs/privacy/index.html`, TR ve EN): "Oyun kayıtları" bölümüne şunlar eklendi:
  - dokunulan parça, tahtadaki yeri, sürükleme mesafesi ve süresi, hamleler arası süre, ipucu ve ders sırasında olduğu;
  - "oyuncu adınıza ve rastgele bir cihaz kimliğine bağlıdır; e-posta, telefon ya da reklam kimliği eklenmez".
  - Tarih 7 Aralık 2026. **Yayınlanmadı** (gh-pages kökü; PM onayıyla bir sonraki yayına).
- **Not:** `player` sütunu oyuncunun yazdığı takma ad. Gerçek ad yazan olabilir. Etiket "bağlı değil" diyor, çünkü kimliğe bağlanmıyor.

## §4 Pano: pt1 sağlaması
`024`'teki tanımlar pt1 üzerinde salt okunur sorguyla koşuldu (görünümler kurulmadı). Ayrıntı `docs/veri/PANO.md` sonunda.

| Ölçü | PM | Görünüm | Fark |
|---|---|---|---|
| Oyuncu | 53 | 51 | 2 oyuncu dışlama filtresinde (test adı / dışlanan cihaz) |
| D1 / D3 / D7 | 7 / 4 / 0 | 7 / 4 / 0 | yok |
| 8. bölüme ulaşan | 34 | 33 | aynı 2 oyuncudan biri |
| 8–10'da bırakan | 13 | 12 | aynı oyuncu |

**Model hattı:** `build_dataset.py` replay CSV'lerini okur, onları `pm69_fetch.js` üretir. `--v_moves` ile CSV'ler `v_moves`'tan gelir. Sonraki adımlar değişmez.
- pt1'de `v_moves`'un tanımı `moves`'la karşılaştırıldı: **81.178 satır, olay olay aynı.**
- 62 denemenin `moves` satırları zaten eksikti. Onlar eski tabloda da yok, karşılaştırmaya girmedi.
- Satır sayısı aynı olduğu için veri seti de aynı kurulur.
- Uyarı: `attempt_logs` sunucuda henüz yok (SQL uygulanmadı). Bu yüzden `build_dataset.py`'yi gerçek `v_moves` görünümünden uçtan uca koşamadım.

## §6 Yerel uçtan uca
Yerel build 5'te (bu gecenin son build'i) oynandı: 1 (ders + destek + ipucu), 7 (zincir), 13 (çekiç reddi), 25 (değnek); her biri düz ve sabırsız. Ağ isteklerini test aracı tarayıcıda yakaladı ve kendisi cevapladı, **Supabase'e hiçbir şey gitmedi**. Tablo: `docs/veri/e2e_135.md`.

| Kontrol | Sonuç |
|---|---|
| `v_moves` = `moves` | **24/24 deneme olay olay aynı** (3 koşunun toplamı; pt1'de 81.178 satır; birim testte 200 rastgele olay) |
| Yeni olaylar | hint_on/off, assist_on/off, lesson_step, chain_break, **hammer_reject** (13'te bomba ve kilit), wand_region: hepsi düştü |
| `g` bayrağı | 1. bölümde ders hamleleri 1, serbest 0; destek/ipucu açılışı 3; booster derslerinin uygulaması 4 (tablo `e2e_135.md`) |
| Çevrimdışı kuyruk | ilk koşuda ağ kesikken deneme satırı ve moves satırı reddedildi; ağ gelince **1/1 gitti** |
| Oturum | 8 sayfa açılışı = 8 oturum kimliği; `plays.session` ile eşleşmeyen 0 |
| Boyut | deneme başı **2,5 KB** (gzip 0,8 KB); aynı denemenin `moves` satırları 5,3 KB → **2,1 kat küçük** (ham) |

**Notlar:**
- **g = 2 (ipucu) bu bölümlerde hiç çıkmadı.** 1–3. bölümlerde ve derslerin serbest kısmında ipucu hep destek kutusuyla birlikte geliyor. Öncelik destekte, o yüzden 3 yazılıyor. Yalın ipucu (g = 2) bu derslerin dışında, tek başına 5 sn ipucu çıkan bölümlerde görülür.
- **lesson_step'in son satırı** dersin kapandığı anda yazılıyor. O an ders bayrağı kalkmış oluyor, bu yüzden g = 0 ya da 4 görünüyor. Adımın kendisi `a = 0` ile belli.
- **`cancel`** (kısa dokunup bırakma) bu koşularda oluşmadı: test oyuncuları hep tam sürükledi. Kodda ve olay sözlüğünde var, gerçek oyuncu verisinde görülecek.
- **Hata bulundu ve düzeltildi:** çekiç reddi ilk koşuda kayda düşmüyordu. Yeni sanatlı booster yolu reddi kendisi yakalıyor, oyun kuralının olayına hiç ulaşmıyordu. Kayıt artık reddin gösterildiği tek yerden yazılıyor. İkinci koşuda 8/8 düştü.
- **Karar verdim:** test bağlantısı (`test=1`) bilerek hiçbir şey göndermiyor. Uçtan uca deneme için `&yakala=1` bayrağı ekledim; yalnız test bağlantısında gönderimi açıyor. Test aracı bu bayrakla her isteği tarayıcıda yakalıyor. Bayrak elle gerçek adrese eklenirse satırlar `ic` kohortuna, `TEST` adıyla düşer, analizden zaten dışlanıyor.

## Boyut tahmini (5.000 kurulum)
**Dayanak (pt1, gerçek oyuncu):** 51 kurulum, 1.312 deneme (kurulum başı 25,7). 82.209 `moves` satırı (deneme başı 62,7). Diskte ~14,6 MB, yani deneme başı ~11,1 KB (indeksler dahil).

**Yerel ölçüm:** aynı denemeler iki tabloda.
- `attempt_logs`: deneme başı ~2,5 KB ham JSON, olay başı ~70 B.
- `moves`: deneme başı ~5,3 KB (satır başı ~280 B).
- Yani ham veride **~2,1 kat küçük**.
- Postgres 2 KB'tan büyük `events` değerini kendisi sıkıştırır. gzip ile ölçülen ~0,8 KB/deneme bunun alt sınırı.
- Diskte `moves`'a göre **~3–4 kat küçük** bekliyorum.

**pt1 gibi oynayan bir deneme:**
- yaklaşık 62,7 × 1,3 ≈ 82 olay (yeni türler dahil);
- ham ~6 KB, diskte ~3–3,5 KB.

| 5.000 kurulum (≈ 128.500 deneme) | Disk |
|---|---|
| `moves` (eski, `log_moves_legacy = true`) | **~1,4 GB** |
| `attempt_logs` | **~0,4–0,8 GB** |
| İkisi birlikte (çift yazma sürerse) | ~1,8–2,2 GB |

**Not (karar verdim, öneri):** Supabase ücretsiz planında veritabanı sınırı 500 MB.
- Eski `moves` tek başına bu sınırı ~1.700 kurulumda doldurur. `attempt_logs` tek başına ~3.000–6.000 kurulumda.
- Önerim: çift yazma 1 hafta aynı çıkınca `log_moves_legacy = false` (live/config.json, PM onayıyla).
- 3.000 kurulumu geçince ya Pro plan ya da `log_detail_rate = 0.5`.
- Karar PM'de.

## Karar verdim
1. **Yeni sınıfın adı `EventLog`:** Core'da zaten bir `AttemptLog` vardı (deneme sayacı). Tablo yine `attempt_logs`.
2. **Arka planda gönderim:** Deneme açıkken uygulama arka plana gidince bir "açık" satır (`open = true`, `result = quit`) cihaz kuyruğuna girer, gönderilmez. Uygulama orada kapatılırsa sonraki açılışta gider. Oyuncu dönerse satır geri alınır, gerçek sonuç deneme bitince gider.
   - `plays` ile aynı düzen. Sunucu satır başına ilk geleni tutar (`ignore-duplicates`, anon yalnız ekler, güncelleyemez). Geçici satırın gerçeğin önüne geçmesini böyle önlüyorum.
3. **Cihaz kuyruğu:** iOS'ta 2 MB, web'de 256 KB. Web'de PlayerPrefs tüm kayıtla birlikte 1 MB'la sınırlı; aşılırsa oyuncunun kaydı bozulabilir. Sınır aşılınca en eski satırlar atılır. Kuyruk kalıcı; sonraki açılışta yeniden denenir.
4. **g bayrağı** hareketin başladığı anda okunur: parmak basıldığında ipucu ya da destek ekrandaysa, bırakılınca kalksa da 2/3 sayılır. Öncelik: ders/rehber 1 > destek 3 > ipucu 2 > uygulama 4 > serbest 0.
5. **lesson_step:** başlarken parça -1. Biterken adımın parçası yazılır (başlangıçta henüz seçilmemiş olabiliyor).
6. **Tablo yokken:** SQL uygulanmadan yeni build mağazaya çıkarsa `attempt_logs` gönderimleri 404 alır ve kenara ayrılır (en çok 100 satır). Bu kayıtlar sonra gönderilmez. `moves` yazılmaya devam ettiği için veri kaybolmaz. **023 bir sonraki TestFlight'tan önce uygulanmalı.**
7. **Görünümler yalnız sunucu anahtarıyla okunur:** `v_moves` dahil. Model hattı için `Tools/pm69_fetch.js --v_moves` sunucu anahtarını `SUPABASE_KEY` ortam değişkeninden alır; dosyaya yazılmaz.
8. **Oturum kimliği:** sl_events 1 dk yerine 30 dk tanımına geçti (madde §2).
