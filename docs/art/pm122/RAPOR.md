# PM_122 raporu: Apple denetimi, ses düğmesi hatası, `magaza/` QA sürümü

Tarih: 30 Kasım 2026. Dal: `magaza-1.0`.

Supabase'e, App Store Connect'e ve AdMob'a dokunulmadı; Apple'a yükleme yapılmadı. p23'e ve `live/`'a da dokunulmadı.

## 0. Supabase görünümleri (`v_attempts`, `v_abandoned`)

Oyun, `docs/web` ve araçlar bu iki görünümü anon anahtarla **okumuyor**. Geçtikleri iki yer de yorum:
- `Tools/verify_build.js`;
- `Assets/_Game/Editor/Pm68Tune.cs` (sabit sayılar).

Migration 021 bu yüzden hiçbir şeyi bozmaz.

## 1. Apple denetimi

Tablo `docs/APPLE_KONTROL.md`'de. Villa belgesinde "§7" diye bir bölüm yok; Apple kuralları §4'te, güvenlik §5'te.

**Düzeltilenler:**
- **2.3.1 Gizli menü:** Sürüm yazısına 5 dokunuşla açılan "Reklam testi" menüsü mağaza build'inde açılmıyor. Test build'inde, web'de ve editörde duruyor.
- **2.1 Çalışmayan düğme:** "Hikâyeyi tekrar izle" iOS'ta hiçbir şey yapmıyordu, çünkü uygulamada hikâye filmi yok. Düğme iOS'ta kaldırıldı; web'de duruyor.
- **Ödüllü reklam düğmeleri:** Menüdeki R4 yalnız "Hediye" yazıyordu; şimdi "Reklam izle" ve "+100". Boş güçlendiricideki R3 işareti yalnız ▶ idi; şimdi "▶ +1".
- **Reklam içeriği:** En yüksek derece G (`MaxAdContentRating.G`). Çocuk etiketleri belirtilmemiş.
- **iOS müzik düğmesi:** Müzik artık 0,25 sn'de yumuşakça kısılıp açılıyor; web'de zaten öyleydi.

**PM kararı bekleyenler:**
1. **Zeyd'in iPhone'u test cihazı:** Gizli menü kalkınca mağaza build'inde yol, AdMob paneli → Test cihazları ya da `ads.json` → `test_devices`.
2. **AB'de reklam gizlilik seçenekleri:** Bu giriş yalnız gizli menüdeydi. Yalnız Türkiye'de yayınlanırsa gerek yok. AB'ye açılacaksa Ayarlar'a bir düğme gerekir.

**Tamam olanlar:**
- **2.1 / 2.3:** Yer tutucu metin, TEST adı ve 999 sayaç yok. Web bayraklarının iOS'ta etkisi yok. Mağaza metni oyunla aynı.
- **5.1.1 / 5.1.2 gizlilik ve takip:** Gizlilik linki uygulamada ve mağazada aynı. Silme e-postası gizlilik sayfasında. ATT metni TR/EN. IDFA yalnız izinle okunuyor.
- **Çökme:** Uçak modu, reklam yüklenemedi, ağ hata atıyor, ağ yok ve ATT reddi durumları birim testlerle kontrol edildi.
- **Gizli anahtar taraması:** temiz; yalnız anon anahtar var.

## 2. Ses düğmesi hatası (Zeyd)

- **Sebep:** Durdur menüsünde ses, müzik ve titreşim düğmeleri pencereyi kapatıp yeniden açıyordu. Açılış ve kapanış hareketi pencerenin bir an kaybolmasına yol açıyordu. Ayarlar'daki aynı düğmeler de paneli kapatıp yumuşakça yeniden açıyordu.
- **Düzeltme:**
  - Durdur menüsünde yalnız düğmenin simgesi yerinde değişiyor.
  - Ayarlar paneli kapanma ve açılma hareketi olmadan aynı yerde yeniden çiziliyor. Dil değişikliğinde de böyle.
- **Kanıt:** `ses_dugmesi_once_sonra.gif`.
  - Solda (önce) pencere solup arkadaki oyun görünüyor.
  - Sağda (sonra) pencere yerinde kalıyor, yalnız ses simgesi çizgili ↔ çizgisiz değişiyor.

![önce/sonra](ses_dugmesi_once_sonra.gif)

## 3. QA sürümü `magaza/`

- **Link:** https://zeydusht.github.io/reverse-solver-unity/magaza/?lang=tr
- **Ne:** Mağaza dalının web build'i (gh-pages `ebc63e3b`). Sayfa kendi varsayılanlarını veriyor: `live/` içeriği ve `cohort = qa`. Linke yazılan parametre varsayılanı geçersiz kılar.
- **Kontrol:** Bayraksız açılışta 100 bölüm `live/`'dan geliyor (`sl100-20261130-1453`), kohort `qa`. Harita yok, rehber 1. bölümde. Web'de reklam ve ATT yok. `qa`, `sl_events` göndermiyor.
- **`verify_build`:** canlı `magaza/`'da **4/4**.
  - Doğrulamanın kendi test setleri bu sayfada `--query "&kaynak=&c="` ile açılıyor; bu seçenek `verify_build`'e eklendi.
  - Bayraksız koşuda k1 ve kart kalıyor. Sebep: sayfa her zaman `live/` setini açıyor, doğrulama ise `set=classic` ve `set=designs` istiyor.

## 4. Testler, build

- **Testler:** EditMode 892 test: 890 geçti, 0 kaldı, 2 atlandı (`Pm122Tests` 8 yeni test).
- **iOS:** Mağaza build'i ve `Builds/ReverseSolver-iOS-1.0.0.zip` bu düzeltmelerle yeniden üretildi; sürüm hâlâ 1.0.0 (10).
- **Ders:** iOS build'inden sonra Unity'nin etkin platformu iOS'ta kalıyor. Bir sonraki web build'i `WebGLInput` hatasıyla duruyor. Web build'i `-buildTarget WebGL` ile başlatılmalı.

## Zeyd'in yapacakları

1. `magaza/` linkini telefonda oyna. Ayarlar'da ve Durdur menüsünde ses, müzik ve titreşim düğmelerine bas.
2. PM'e git: test cihazı yolu ve AB gizlilik seçenekleri kararı (`docs/APPLE_KONTROL.md`).
3. App Store Connect'te kategori **Oyunlar → Bulmaca** olsun, "Kids" seçilmesin.
