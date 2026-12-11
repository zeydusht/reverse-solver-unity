# Apple incelemesi denetimi: Reverse Solver 1.0.0 (15) (PM_141)

**Bu sürüm:** 11 Aralık 2026, build **1.0.0 (15)**, dal `magaza-1.0` (`c4c72140`).
- Önceki denetim: PM_122, 30 Kasım, build 10.
- 15 **mağaza build'i**: `IosBuild.Build` ile yapıldı (build günlüğü "build mağaza Succeeded"). `Resources/ads.json` içinde `"build": "store"`.
- Dış test (TestFlight "Arkadaslar") Apple'ın Beta App Review'ından geçer; kurallar App Store incelemesiyle aynıdır.

**Kaynak:**
- Villa Takvimim `docs/IOS_YAYIN_DERSLERI.md` §4 (reddedilme riskleri) ve §5 (güvenlik).
- PM_122 ve PM_141'in madde listeleri.

**Durum sözlüğü:**
- **tamam:** 15'te tutuyor;
- **düşük risk:** 15'te açık, dış testi durdurmaz; mağaza gönderiminden önce kapatılmalı (PM'e soru);
- **mağaza öncesi:** TestFlight'ı etkilemez, App Store gönderiminden önce yapılmalı;
- **PM kararı:** karar PM'de.

| # | Madde | 30 Kasım | 15 (11 Aralık) | Not (15) |
|---|---|---|---|---|
| 2.3.1 | Gizli "Reklam testi" menüsü | düzeltildi | **tamam** | Sürüm yazısına 8 dokunuşla açılıyor, yalnız mağaza dışı build'de (`AdKeys.HiddenMenuAllowed`). 15 mağaza build'i: menü yok. Test: `Pm122Tests`. |
| 2.3.1 | **FPS göstergesi (yeni, PM_136)** | – | **düşük risk** | Sürüm yazısına 5 dokunuş, köşede FPS ve en uzun kare yazısını açıp kapatıyor. **15'te de açılıyor** (her build'de). Yalnız bir sayı gösteriyor; içerik açmıyor, oyunu değiştirmiyor, veri okumuyor. Beta App Review'da reddedilme riski çok düşük. Ama belgelenmemiş bir özellik; mağaza gönderiminden önce mağaza build'inde kapatılmalı ("PM'e sorular"). |
| 2.3.1 | Zeyd'in iPhone'u test cihazı | PM kararı | **PM kararı** | `Assets/Config/ads.json` → `test_devices` **boş**. 15 mağaza build'i olduğu için Zeyd'in iPhone'unda da **gerçek** reklam kimlikleri kullanılıyor. AdMob panelindeki test cihazı listesine bakılmadı (giriş yok). Zeyd kendi reklamına dokunursa AdMob bunu geçersiz tıklama sayabilir. |
| 2.1 | Yer tutucu, "yakında", TEST adı, 999 sayaç | tamam | **tamam** | Ders yazıları (tutorial.json'daki 38 anahtar) ve 96 `Lang.T` metni tarandı: her birinde İngilizce ve Türkçe var, boş yok, TODO/yakında/placeholder yok, İngilizce metinde Türkçe harf yok. 1. bölümün `drag`/`error_drag` anahtarları kullanılmıyor (1. bölümü rehber el anlatıyor). iOS'ta kohort her zaman `sl1`. |
| 2.1 | Çalışmayan düğme | düzeltildi | **tamam** | "Hikâyeyi tekrar izle" iOS'ta hâlâ gizli (`NativeHost`: `MenuSettings.ShowStory = false`, test `Pm122Tests`). Yeni düğme yok. PM_140 testçisi 36 ders koşusunda yutulan dokunuş bulmadı. |
| 2.1 | Web bayrakları iOS'ta | tamam | **tamam** | `NativeHost.Query` yalnız `c` için değer döner. Sonradan eklenen `&fps=`, `&prefs138=`, `&ders=`, `&qa=` iOS'ta etkisiz. |
| 2.1 | "Yeni tablolar yolda!" | tamam | **tamam** | Değişmedi. |
| 2.3 | Mağaza metni = oyun | tamam | **tamam** | 100 bölüm, 4 engel, 4 güçlendirici, sandık, koleksiyon, Jigo, TR/EN, reklam var / satın alma yok: hepsi 15'te var. |
| 2.3 | Ekran görüntüleri gerçek | tamam | **mağaza öncesi** | `docs/magaza-ekranlar/` 30 Kasım'dan. O günden beri ders kutuları, zincir görünümü ve süreler değişti. TestFlight ekran görüntüsü istemez; App Store gönderiminden önce yeniden çekilmeli. |
| 2.3 | Yaş derecesi | tamam | **tamam** | 4+, reklam "Evet". |
| 1.3 | Çocuk kategorisi | tamam | **tamam** | Kids değil; çocuk etiketleri yok. |
| 5.1.1 | Gizlilik linki | tamam | **tamam** | `https://zeydusht.github.io/reverse-solver-unity/privacy/` 11 Aralık'ta 200 dönüyor. Dış test için "Test Information"da da gerekli. |
| 5.1.1 | Silme yolu | tamam | **tamam** | Gizlilik sayfasında e-posta. Hesap yok. |
| 5.1.1 | İzin metinleri | tamam | **tamam** | 15'in Info.plist'inde `NSUserTrackingUsageDescription` İngilizce, `tr.lproj`'da Türkçe. Başka izin yok. |
| 5.1.1 | ATT reddi | tamam | **tamam** | 15'te iPhone verisi: `att_status` = `denied`. Oyun aynen sürdü (3 kazanma, oturum düzgün kapandı). |
| 5.1.2 | IDFA yalnız izinle | tamam | **tamam** | Bizim kod IDFA okumuyor; FPS göstergesi de okumuyor. |
| 5.1.2 | App Privacy = xcprivacy | tamam | **mağaza öncesi** | PM_136'dan beri `perf` satırları gidiyor: geçiş süreleri, FPS, en uzun kare, cihaz modeli, düşük güç, ısı. Bu Apple'ın "Tanılama → Performans Verileri" türü. `PrivacyInfo.xcprivacy`'de ve `docs/MAGAZA.md` App Privacy cevaplarında yok. TestFlight App Privacy etiketine bakmaz; App Store'dan önce ikisine de eklenmeli (kimliğe bağlı değil, izleme yok, amaç Analiz). |
| Reklam | Ödüllü düğme ne veriyor | düzeltildi | **tamam** | R1–R4 yazıları değişmedi (`Pm122Tests`). |
| Reklam | Geçiş reklamı zamanı | tamam | **tamam** | Değişmedi: 12. bölümden sonra, 3 bölümde bir, en az 120 sn; oyun ortasında asla. |
| Reklam | Reklam kapanınca | tamam | **tamam** | Değişmedi (`Pm122Tests`). |
| Reklam | İçerik filtresi | düzeltildi | **tamam** | `MaxAdContentRating.G`. |
| Reklam | Kimlikler | – | **tamam** | 15'te gerçek AdMob kimlikleri (`ca-app-pub-4171…`; Info.plist `GADApplicationIdentifier` aynı). Mağaza build'i test kimliği ya da yer tutucuyla yapılamıyor (`AdKeys.StoreProblem`). `app-ads.txt` 200. |
| Reklam | AB'de gizlilik seçenekleri | PM kararı | **PM kararı** | Değişmedi. Dış testçiler Türkiye'de; AB'ye açılınca gerekli. |
| 2.1 | Çökme | tamam | **tamam** | 15'in iPhone verisi (11 Aralık 12:16–12:18): `crash` satırı 0 (oyun yakalanan her istisnayı `crash` diye gönderir; hiçbir sürümde yok). Tek oturum `session_end` ile düzgün kapandı. Yerel çökme (oyunun yakalayamadığı) bu verilere girmez; TestFlight'ın kendi çökme raporu App Store Connect'te. |
| Güvenlik | Gizli anahtar | tamam | **tamam** | `git grep`: gizli servis anahtarı, `sb_secret_`, Google API anahtarı, özel anahtar, `sk-` yok. |
| Güvenlik | `v_attempts` / `v_abandoned` | tamam | **tamam** | Değişmedi. |
| 4.2 | Asgari işlev | tamam | **tamam** | Yerel oyun. |
| Ad | Ad tutarlılığı | tamam | **tamam** | 15'in `CFBundleDisplayName`'i "Reverse Solver". |
| Cihaz | Yalnız iPhone | tamam | **tamam** | 15'te `TARGETED_DEVICE_FAMILY = 1`. |
| Şifreleme | Export compliance | – | **tamam** | `ITSAppUsesNonExemptEncryption = false`: TestFlight şifreleme sorusu sormaz. |

**Özet (15):** 30 madde.
- 25 **tamam**.
- 1 **düşük risk:** FPS göstergesi.
- 2 **mağaza öncesi:** ekran görüntüleri, App Privacy'de performans verisi.
- 2 **PM kararı:** test cihazı, AB gizlilik seçenekleri.
- Dış testi durduran madde yok.

## Kids kategorisi notu

Reverse Solver çocuklara yönelik bir uygulama değil. App Store Connect'te kategori **Oyunlar → Bulmaca** olmalı, "Kids" seçilmemeli. Kids kategorisinde üçüncü taraf reklam ve izleme yasak.
