# Apple incelemesi denetimi: Reverse Solver 1.0.0 (PM_122)

Tarih: 30 Kasım 2026. Dal: `magaza-1.0`.

**Kaynak:**
- Villa Takvimim `docs/IOS_YAYIN_DERSLERI.md` §4 (reddedilme riskleri) ve §5 (güvenlik). O dosyada §7 diye bir bölüm yok; Apple kuralları §4'te.
- PM_122'nin madde listesi.

**Durum sözlüğü:**
- **tamam:** zaten uyuyordu;
- **düzeltildi:** PM_122'de değişti;
- **PM kararı:** karar PM'de.

| # | Madde | Durum | Not |
|---|---|---|---|
| 2.3.1 | Gizli özellik | **düzeltildi** | Sürüm yazısına 5 dokunuşla açılan "Reklam testi" menüsü mağaza build'inde açılmıyor. Test build'inde (`IosBuild.BuildTest`), web'de ve editörde duruyor. Mağaza build'i, `Resources/ads.json` içinde `"build": "store"` olan build; bunu yalnız `IosBuild.Build` yazıyor. Test: `Pm122Tests`. |
| 2.3.1 | Zeyd'in iPhone'u test cihazı | **PM kararı** | Gizli menü kalkınca mağaza build'inde yol iki: AdMob paneli → Ayarlar → Test cihazları, ya da `Assets/Config/ads.json` → `test_devices`. Kodda yeni bir gizli yol açmadım. |
| 2.1 | Yer tutucu, "yakında", TEST adı, 999 sayaç | **tamam** | Arayüz metinlerinde "yakında", yer tutucu ya da TODO yok. iOS'ta kohort her zaman `sl1`, o yüzden "TEST" adı çıkmaz. Sayaçlar gerçek. Başarılar sekmesi gerçek bir özellik. |
| 2.1 | Çalışmayan düğme | **düzeltildi** | Ayarlar'daki "Hikâyeyi tekrar izle" iOS'ta hiçbir şey yapmıyordu, çünkü uygulamada hikâye filmi yok. Düğme iOS'ta artık yok; Gizlilik ve İletişim ortalandı. Web'de duruyor. |
| 2.1 | Web bayrakları iOS'ta | **tamam** | `NativeHost.Query` yalnız `c` için `sl1` döner, diğer her bayrak boş. `&test=1`, `&debug=1`, `&lv=`, `&unlock=` ve benzerlerinin iOS'ta etkisi yok. |
| 2.1 | "Yeni tablolar yolda!" | **tamam** | 100. bölümün sonunda; PM kararıyla kalıyor. |
| 2.3 | Mağaza metni = oyun | **tamam** | `docs/MAGAZA.md`'deki her özellik oyunda var: 100 bölüm ve tablo, 4 engel, 4 güçlendirici, sandıklar, koleksiyon, Jigo, TR/EN, reklam var / satın alma yok. Güçlendirici açıklamaları oyun içi metinden alındı. |
| 2.3 | Ekran görüntüleri gerçek | **tamam** | `docs/magaza-ekranlar/`: mağaza dalının kendi build'i, `live/` içeriği. Üstteki başlık dışında düzenleme yok. |
| 2.3 | Yaş derecesi | **tamam** | 4+, reklam "Evet". Reklam içeriği G ile sınırlı (aşağıda). |
| 1.3 | Çocuk kategorisi | **tamam** | Çocuklara yönelik değiliz; "Kids" kategorisine konmayacak. Reklam isteğinde çocuk etiketleri belirtilmemiş. |
| 5.1.1 | Gizlilik linki | **tamam** | Uygulamada (Ayarlar → Gizlilik) ve mağazada aynı: `https://zeydusht.github.io/reverse-solver-unity/privacy/`. |
| 5.1.1 | Silme yolu | **tamam** | Gizlilik sayfasında e-posta var (oyuncu adıyla silme isteği). Hesap sistemi yok. |
| 5.1.1 | İzin metinleri | **tamam** | `NSUserTrackingUsageDescription` İngilizce Info.plist'te, Türkçe `tr.lproj`'da. Başka izin istenmiyor (kamera, fotoğraf, konum yok). |
| 5.1.1 | ATT reddi | **tamam** | Oyun aynen çalışır; reklam IDFA'sız gelir. Test: `Pm122Tests` (ağ hazır değil, başarısız, yok, hata atıyor). |
| 5.1.2 | IDFA yalnız izinle | **tamam** | Bizim kod IDFA'yı yalnız gizli menüde okuyordu (bilgi satırı); o menü mağaza build'inde artık yok. Google SDK IDFA'yı ATT'ye göre kendisi okur. |
| 5.1.2 | App Privacy = xcprivacy | **tamam** | `docs/MAGAZA.md` § App Privacy, `PrivacyInfo.xcprivacy` ile birebir aynı (PM_121). |
| Reklam | Ödüllü düğme ne veriyor | **düzeltildi** | R1 "Reklam izle +30 sn" ve R2 "2× altın" zaten açıktı. R4 menü düğmesi yalnız "Hediye" yazıyordu; şimdi "Reklam izle" ve "+100" (`r4_altin`). R3 boş güçlendiricideki işaret yalnız ▶ idi; şimdi "▶ +1". |
| Reklam | Geçiş reklamı zamanı | **tamam** | Kazandıktan sonra "Sonraki"ye basınca, koridordan önce çıkıyor; oyun ortasında asla. 12. bölümden sonra, 3 bölümde bir, en az 120 sn arayla. İlk oturumun ilk 10 dakikasında ve kayıptan sonra yok. |
| Reklam | Reklam kapanınca | **tamam** | Oyun aynen devam eder. Ödül yalnız ödül geri çağrısında verilir. Ses geri gelir. Test: `Pm122Tests`. |
| Reklam | İçerik filtresi | **düzeltildi** | `MaxAdContentRating.G`. `TagForChildDirectedTreatment` ve `TagForUnderAgeOfConsent` belirtilmemiş. |
| Reklam | AB'de gizlilik seçenekleri | **PM kararı** | Google'ın UMP kuralı: onay formu gösterilen ülkelerde (AB, Birleşik Krallık) kullanıcı seçimini sonradan değiştirebilmeli. Bu giriş yalnız gizli menüdeydi. Yalnız Türkiye'de yayınlanırsa gerek yok. AB'ye açılacaksa Ayarlar'a "Reklam gizlilik seçenekleri" düğmesi gerekir; yalnız gerektiğinde görünür. |
| 2.1 | Çökme | **tamam** | Uçak modu, reklam yüklenemedi, ATT reddi ve arka plana alıp dönme durumları kontrol edildi. Ayrıntı tablonun altında. |
| Güvenlik | Gizli anahtar | **tamam** | `git grep` taraması: gizli servis anahtarı, `sb_secret_`, Google API anahtarı, özel anahtar ya da `sk-` yok. Yalnız anon (publishable) anahtar var. Pre-commit kancası da bunları durduruyor. |
| Güvenlik | `v_attempts` / `v_abandoned` | **tamam** | Oyun, `docs/web` ve araçlar bu görünümleri anon anahtarla **okumuyor**. Geçtikleri iki yer yalnız yorum: `Tools/verify_build.js` ve `Assets/_Game/Editor/Pm68Tune.cs` (sabit sayılar). Migration 021 hiçbir şeyi bozmaz. |
| 4.2 | Asgari işlev | **tamam** | Yerel bir oyun, web sarmalayıcı değil. |
| Ad | Ad tutarlılığı | **tamam** | Ana ekran adı `CFBundleDisplayName` "Reverse Solver", mağaza adı ile aynı. |
| Cihaz | Yalnız iPhone | **tamam** | `iOSTargetDevice.iPhoneOnly`. iPad ekran görüntüsü gerekmez. |

**Çökme kontrolünün ayrıntısı:**
- **Uçak modu:** gömülü yedek ve önbellekle açılıyor (`SoftLaunchTests.OfflineFirstThenOnlineThenOfflineAgain`).
- **Reklam yüklenemedi, ağ yok, ağ hata atıyor:** oyun sürüyor, "Sonraki" çalışıyor, ses geri geliyor (`Pm122Tests`).
- **ATT reddi:** reklam IDFA'sız geliyor.
- **Arka plana alma:** oturum kapanıp açılıyor ve satırlar kayboluyor mu bakıldı (`SoftLaunchTests.EventsWaitOfflineAndSurviveARestart`).
- **Gerçek iPhone'da denenmedi.**

## Kids kategorisi notu

Reverse Solver çocuklara yönelik bir uygulama değil. App Store Connect'te kategori **Oyunlar → Bulmaca** olmalı, "Kids" seçilmemeli. Kids kategorisinde üçüncü taraf reklam ve izleme yasak.
