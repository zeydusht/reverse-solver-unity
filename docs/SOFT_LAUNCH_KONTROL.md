# Mağaza (1.0.0) kontrol listesi

Son güncelleme: 30 Kasım 2026 (PM_121, mağaza dalı `magaza-1.0`).

İşaretler:
- ✅ yapıldı ve doğrulandı;
- 🟡 yapıldı, iPhone'da ya da Mac'te henüz doğrulanmadı;
- ❌ Zeyd'in ya da Mac'in yapacağı iş.

## 1. İçerik: `live/`
- ✅ **`live/` gerçek sl100.** Sürüm `sl100-20261130-1453-f3fe54` (PM_121, gh-pages `51400c26`).
  - 100 bölüm ve 100 tablo var.
  - PM_81'in yer tutucusu (`sl100-ph`) kalktı.
- ✅ **Kontrol:** 100/100 bölüm çözülebilir (GreedySolver). 100 tablonun hepsi `live/`'da. Eksik tablo olursa yedek kural 1–40'tan birini gösterir; bu kural birim testle kontrol ediliyor (`Pm121Tests`).
- ✅ **Gömülü yedek:** `Assets/Resources/Live` `live/` ile aynı (manifest birebir). İnternetsiz ilk açılışta aynı oyun gelir. iOS build'inde 1–20 tabloları da gömülü.
- ✅ **Yayın tek komut:** `python Tools/yayin/live_yayinla.py --onay "<PM onayı>"`. Onay yazılmazsa çalışmaz; p23'e ve köke dokunmaz.
- ✅ **Güncelleme:** 41–100 ileride `live/` üzerinden değişebilir, uygulama güncellemesi gerekmez (gen2 böyle gelecekse yine PM onayıyla).
- 🟡 **iPhone'da çevrimdışı 3 durum** (uçak modunda ilk açılış, internetli açılış, tekrar uçak modu) henüz denenmedi; birim testte geçiyor.

## 2. Uzaktan ayar `live/config.json`
- ✅ Bu dosyadan ayarlananlar:
  - reklam sıklıkları ve R1–R4 aç/kapa;
  - devam fiyatları (900 / 1900 / 2900);
  - başlangıç altını (5000) ve +30 sn;
  - sandık ekonomisi;
  - ipucu yalnız 1–3. bölümde.
- ✅ Dosya inmezse gömülü varsayılanlar kullanılır.

## 3. Google AdMob
- ✅ **Gerçek kimlikler** `Assets/Config/ads.json`'da (App ID, Rewarded, Interstitial; `docs/ADMOB_KIMLIKLER.md`). Mağaza build'inde test ya da yer tutucu kimlik varsa build durur.
- ✅ **Zeyd'in iPhone'u** gizli test menüsünden test cihazı yapılabiliyor (Ayarlar'da sürüm yazısına 5 dokunuş).
- ✅ **Yerleşimler:**
  - R1: +30 sn;
  - R2: 2× altın;
  - R3: güçlendirici;
  - R4: menü hediyesi;
  - I1: geçiş reklamı. 12. bölümden sonra, 3 bölümde bir, en az 120 sn arayla; ilk oturumun ilk 10 dakikasında ve kayıptan sonra yok.
- ✅ **PM_118 olayları:**
  - `ad_offer`: her görünümde bir kez;
  - `ad_paid`: gelir, USD ve kesinlik;
  - her reklam satırında `lv`.
- 🟡 Gerçek reklam iPhone'da henüz görülmedi; TestFlight'ta denenecek.
- ✅ **`app-ads.txt`** yayında: `https://zeydusht.github.io/app-ads.txt` (`zeydusht/zeydusht.github.io` deposu, 30 Kasım). `curl` doğru satırı dönüyor; proje siteleri çalışıyor.
- ❌ AdMob → app-ads.txt → "Güncellemeleri kontrol et" (doğrulama 24 saate kadar sürer).
- ❌ **AdMob paneli:**
  - GDPR mesajı oluşturulacak (yoksa AB'de onay formu çıkmaz);
  - uygulama yayınlanınca mağaza linki AdMob'daki uygulamaya bağlanacak.

## 4. İzin, gizlilik, Apple kuralları
- ✅ **İzin sırası:** UMP formu → ATT → reklam SDK'sı. Hepsi 2. bölüm kazanıldıktan ve profil sorusu kapandıktan sonra gelir; 1. ve 2. bölümde reklam ya da izin sorusu yok.
- ✅ **Info.plist:**
  - `NSUserTrackingUsageDescription` İngilizce ve Türkçe;
  - `CFBundleLocalizations` tr ve en;
  - `ITSAppUsesNonExemptEncryption = false`;
  - `GADApplicationIdentifier` ve `SKAdNetworkItems` (build kontrol ediyor).
- ✅ **`PrivacyInfo.xcprivacy`** PM_121'de güncellendi:
  - Reklam Verileri (PM_118 satırları, analiz);
  - Diğer Kullanıcı İçeriği (isteğe bağlı oyuncu adı).

  App Store Connect cevapları bununla birebir aynı (`docs/MAGAZA.md` § App Privacy).
- ✅ **Gizlilik sayfası:** TR + EN, `https://zeydusht.github.io/reverse-solver-unity/privacy/`.

## 5. Telemetri `sl1`
- ✅ Mağaza build'inin kimliği:
  - `cohort = sl1`;
  - `platform = ios`;
  - `app_version`, `content_version`;
  - cihaz kimliği IDFV.
- ✅ Kuyruk çevrimdışı bekler, kapanışta kaybolmaz.
- ❌ SQL `docs/sql/019_soft_launch.sql` (ve PM_118'in tabloları): PM, Zeyd'in "çalıştır" onayıyla uygulayacak. Uygulanana kadar satırlar cihazda bekler.

## 6. iOS build
- ✅ **Sürüm 1.0.0 (10).** Ayarlar:
  - yalnız iPhone, yalnız dikey, iOS 15+;
  - 60 fps;
  - onaylı ikon ve açılış ekranı;
  - Unity logosu kapalı;
  - yalnız seçili sesler gömülü.
- ✅ **Dosyalar:**
  - Xcode projesi ve `Builds/ReverseSolver-iOS-1.0.0.zip` (çalıştırma izinleri zip'te; `iOS/`, `rs-yukle.sh`, `MAC_ADIMLAR_1.0.0.txt`);
  - `Builds/rs-yukle.sh`.
- 🟡 **`rs-yukle.sh` henüz Mac'te çalışmadı.** 8 adımı:
  1. zip;
  2. `pod install`;
  3. `.xcworkspace` ile arşiv;
  4. export;
  5. "TEKİN"deki İ;
  6. `codesign --verify`;
  7. `altool --validate-app`;
  8. `altool --upload-app`.

  Başta Xcode ≥ 26 kontrolü var (Apple 28 Nisan 2026'dan beri istiyor).
- ❌ Mac'te `bash ~/Downloads/rs-yukle.sh` çalıştırılacak (`MAC_ADIMLAR_1.0.0.txt`).

## 7. App Store Connect (Zeyd)
- ❌ **Sürüm 1.0.0:** metinler (TR + EN) `docs/MAGAZA.md`'den kopyalanır. Ad, alt başlık, tanıtım, açıklama, anahtar kelimeler ve "Bu sürümde yenilikler" sınırların içinde (`python Tools/magaza_say.py`).
- ❌ **Ekran görüntüleri:** 6,9" için `docs/magaza-ekranlar/` (TR 5, EN 5; 1320 × 2868).
- ❌ **İnceleme Notu:** `docs/MAGAZA.md` (hesap gerekmez; reklam ve ATT 2. bölümden sonra; Ayarlar → Gizlilik).
- ❌ **Uygulama Gizliliği:** `docs/MAGAZA.md` § App Privacy tablosu.
- ❌ **Yaş derecelendirmesi:** bütün içerik soruları "Yok", reklam "Evet"; sonuç 4+.
- ❌ **Fiyat ve ülke:** ücretsiz; ülke ve "Elle yayınla" PM kararına göre.
- ❌ **Linkler:**
  - geliştirici sitesi / pazarlama adresi: `https://zeydusht.github.io`;
  - gizlilik: `https://zeydusht.github.io/reverse-solver-unity/privacy/`.
- ❌ Build 1.0.0 (10) TestFlight'ta görününce sürüme eklenir, sonra incelemeye gönderilir.
