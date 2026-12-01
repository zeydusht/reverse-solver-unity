# QA turu 2: 1.0.0 (11) iPhone (toplanıyor, henüz Claude Code'a verilmedi)

Kural (Zeyd): her küçük şey için build yok. Liste dolunca tek görev (PM_126) + tek build (12).

## 1. Reklam hiç gelmiyor (Zeyd, 1 Aralık 18:51)
**Telemetri (PM, Supabase):**
- `att_status = denied` (2 kez).
- `ad_skipped_not_ready`: r4_hediye 12, r2_altin 5.
- `ad_shown`, `ad_failed` yok.

**Yorum:**
- Reklamlar hiç yüklenmiyor; düğmeler bu yüzden gizli kalıyor.
- Geçiş reklamı zaten 12. bölümden önce yok (kural).
- Büyük ihtimalle AdMob uygulaması mağazaya bağlanmadığı için gerçek reklam doldurmuyor (yeni uygulamada sınırlı reklam). Ama yükleme hatasının kodu kayıtta olmadığı için kesin değil.

**İstenen:**
- **Yükleme hatası kaydı:** Her reklam yükleme hatasında `ad_failed` satırı gitsin: `placement`, AdMob hata kodu, alan adı, mesaj (kısa).
  - Yükleme denemesi başına bir kez. Yeniden deneme aralığı mevcut kural.
- **TestFlight'ta test reklamı:** Build TestFlight'tan kurulmuşsa (sandbox makbuzu: `appStoreReceiptURL` son parçası `sandboxReceipt`) Google'ın **test kimliklerini** kullan.
  - App Store'dan kurulunca gerçek kimlikler kullanılsın. Aynı binary iki yerde de doğru davranmalı.
  - Telemetride `ad_mode = test|live` olsun.
  - Böylece Zeyd TestFlight'ta reklam akışını (ATT → reklam → ödül) güvenle dener; gerçek reklama tıklama riski kalmaz.
- **Mağaza build'i kuralı:** "Test kimliği varsa build durur" kuralı **mağaza dalında** kalsın, ama TestFlight dalını ayıran bu çalışma anı seçimine izin verecek şekilde güncellensin.

## 2. Oyun takılıyor, 30 FPS gibi (Zeyd, 1 Aralık 18:51)
**Bilinmeyenler:**
- Nerede takılıyor (menü, dalış, oyun içi)?
- Telefonda Düşük Güç Modu açık mıydı? Pil düşüktü.

**İstenen:**
- **iOS kare hızı:** `Application.targetFrameRate = 60` (PM_45) ve `QualitySettings.vSyncCount = 0` build 11'de gerçekten etkin mi, doğrula. ProMotion iPhone'da 60 sabit kalsın.
- **Performans telemetrisi:** Bölüm başına bir satır, yeni olay `perf`:
  - ortalama FPS;
  - 20 ms'yi aşan kare yüzdesi;
  - en uzun kare;
  - `ProcessInfo.isLowPowerModeEnabled`;
  - termal durum (`thermalState`);
  - cihaz modeli.

  Olay adı SQL kontrolüne eklenecek; PM `021b` yazar.
- **Profil:** Unity Profiler ya da Xcode Instruments olmadan, editörde iPhone çözünürlüğünde (1179×2556, 3x) bölüm içinde kare süresini ölç.
  - En pahalı 5 şeyi listele: parça shader'ı, gölge, Verlet zincir, parçacık, UI yeniden çizim.
  - PM_115'in dalış dışı için de geçerli bir hafifletme var mı?

## (Zeyd'in yeni bulguları buraya eklenecek)
