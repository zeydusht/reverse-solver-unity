# PM_MESAJ_121: Mağaza sürümü 1.0.0, hepsini birleştir ve gönderime hazırla

**Karar (Zeyd, 30 Kasım):** Artık App Store'a çıkıyoruz. Bu görev Mac'e gitmeden önceki son iş. Bitince elimizde olacaklar:
- tek bir mağaza dalı;
- `live/`'da gerçek 100 bölüm;
- ekran görüntüleri ve metinler;
- Mac'te tek komutla yüklenecek zip.

**Yasaklar:** App Store Connect'e, AdMob paneline ve Supabase'e dokunma. Apple'a yükleme yapma (Mac'te olacak). p23 ve köke dokunma; `live/` yalnız §2'deki onayla değişir.

## 1. Dalları birleştir: mağaza dalı `magaza-1.0`
Dal `pm83`'ten (PM_115/116'nın birleştiği dal) açılır.
- **`olcum-oyuncu` (PM_118):** Birleşir. Mağaza için şart: `ad_offer`, `ad_paid`, `lv`.
- **`model-v3` (PM_117):** Yalnız editör ve Generation kodu. Oyun davranışını değiştirmiyorsa birleşir; değiştiriyorsa birleşmez, raporda yaz.
- **`gen2-onizleme` (PM_120):** **Birleşmez.** gen2 yalnız önizleme. Mağaza sl100 ile çıkar.
  - Gerekçe: 41–100'ü sonra `live/` üzerinden değiştirebiliriz, uygulama güncellemesi gerekmez.
- **Çakışma olursa:** Birleştirme sonrası EditMode testlerinin hepsi geçmeli. Çakışma varsa en son onaylı davranış kazanır: dalış U1, canlı renk, sesler PM_103/107. Raporda listele.

## 2. İçerik: `live/`'a sl100
- **PM onayı burada verildi:** PM_82'nin sl100'ünü yayınla (1–100, 60 yeni tablo dahil).
  ```
  python Tools/yayin/live_yayinla.py --onay "PM_121 Zeyd 30 Kasım"
  ```
- **Önce kontrol et:**
  - 100/100 bölüm çözülebilir (GreedySolver).
  - Her bölümün tablosu var. 81–100 tabloları eksikse raporda listele; yedek kuralı (1–40'tan biri) çalışıyor mu bak.
- **Gömülü yedek:** Gömülü yedek (Resources/Live) de aynı sl100 olsun. İnternetsiz ilk açılış aynı oyunu vermeli.
- **Uygulama adresi:** Yayından sonra `&kaynak=live` ile web'de 1., 14., 19., 50. ve 100. bölümü aç, ekran görüntüsü al.

## 3. Mağaza ekran görüntüleri ve metinler: `docs/MAGAZA.md`
- **Ekran görüntüleri:** 6,9" iPhone, **1320 × 2868**, TR ve EN, 5'er tane, `docs/magaza-ekranlar/`.
  - Gerçek oyun ekranı. Üstte kısa ve büyük başlık; oyunun yazı tipi ve renkleri.
  - Önerilen sıra:
    1. Oyun anı (parçalar kayıyor, Jigo);
    2. Bomba / kilit / zincir;
    3. Tablo koleksiyonu;
    4. Kazanma ekranı;
    5. Güçlendiriciler.
  - Test menüsü, 999 sayaçlar, "TEST" adı görünmesin. Gerçek oyuncu gibi bir profil kullan (ad: "Oyuncu", altın 5000).
- **Metinler (TR + EN):** Karakter sınırlarını betikle say:
  - ad: Reverse Solver (30)
  - alt başlık (30)
  - tanıtım metni (170)
  - açıklama (4000)
  - anahtar kelimeler (100, ad tekrarı yok, marka yok)
  - "Bu sürümde yenilikler"
- **Sadece gerçek özellikler:** Açıklamada yalnız bu sürümde olan özellikler yer alsın. Reklam var, satın alma yok.
- **İnceleme Notu (TR + EN):**
  - hesap gerekmez;
  - reklam ve ATT 2. bölümden sonra gelir;
  - Ayarlar → Gizlilik linki.
- **App Privacy ve yaş derecesi cevapları:** `SOFT_LAUNCH_KONTROL.md`'deki listeyi PM_118'e göre güncelle. Örneğin reklam geliri ve teklif olayları "Reklam Verileri" ve "Ürün Etkileşimi" altında.
  - `PrivacyInfo.xcprivacy` ile birebir aynı olmalı.

## 4. `app-ads.txt`
- **Dosyanın yeri:** AdMob bu dosyayı **alan adının kökünde** arıyor: `https://zeydusht.github.io/app-ads.txt`. İçerik `docs/APP_ADS_TXT.md`'de.
- **Depo:**
  - `zeydusht/zeydusht.github.io` deposu var mı, `gh` ile bak.
  - Yoksa `gh repo create zeydusht/zeydusht.github.io --public` ile aç. Yalnız `app-ads.txt` ve boş bir `index.html` (Reverse Solver gizlilik linki) koy.
  - Varsa yalnız `app-ads.txt` ekle, başka hiçbir dosyaya dokunma.
- **Kontrol:**
  - `curl -s https://zeydusht.github.io/app-ads.txt` doğru satırı dönmeli.
  - `reverse-solver-unity` sitesi (p23, live/) bozulmamalı. Kök depo açılınca proje siteleri çalışmaya devam eder; yine de kontrol et.

## 5. iOS build ve zip
- **Sürüm:** **1.0.0**, build numarası **10**. Apple'a daha önce yüklenenlerin hepsinden büyük olmalı.
- **Mağaza build'i** (gerçek AdMob kimlikleri, `cohort = sl1`):
  - Test ya da yer tutucu kimlik varsa build durur (mevcut kural).
  - Zeyd'in iPhone'u gizli menüden test cihazı yapılabiliyor; bu kalsın.
- **Xcode projesi ve zip:** Xcode projesini dışa aktar ve `Builds/ReverseSolver-iOS-1.0.0.zip` üret.
  - Zip'i, Mac'te çalıştırma izni kaybolmayacak şekilde hazırla.
- **`Builds/rs-yukle.sh` (tek betik):** `docs/MAC_YUKLEME.md` ve eski `rs-yukle.sh` derslerini kullan.
  - **Adımlar sırayla:**
    1. zip'i aç;
    2. `pod install` (Google Mobile Ads);
    3. `.xcworkspace` ile arşiv;
    4. export;
    5. **"TEKİN"deki İ harfi kontrolü ve düzeltmesi** (`49cc87` → `c4b0`, önce `Frameworks/*`, sonra `.app`);
    6. `codesign --verify --deep --strict`;
    7. `xcrun altool --validate-app`;
    8. `xcrun altool --upload-app` (uygulamaya özel parola sorulur, ekranda görünmez).
  - **Davranış:**
    - Her adım Türkçe tek satır yazar.
    - Takılırsa nerede durduğunu söyler ve o adımdan devam edebilir (`bash rs-yukle.sh 5` gibi).
    - Anahtar zinciri kutularında "Always Allow" demeyi hatırlatır.
  - Satır sonları LF olsun.
- **Mac'te Xcode kontrolü:** Mac'teki Xcode sürümünün App Store'un istediği en düşük sürümü karşılayıp karşılamadığını betik başta kontrol etsin. Karşılamıyorsa açıkça söylesin.

## 6. Son kontrol
- **Testler ve kontrol:** EditMode testlerinin hepsi geçmeli; `verify_build` mağaza dalında 4/4.
- **`docs/SOFT_LAUNCH_KONTROL.md`:** Güncel durumla yeniden yaz. ❌ kalanlar yalnız Zeyd'in ya da Mac'in yapacakları olsun.
- **Rapor `docs/art/pm121/RAPOR.md`:**
  - birleştirme tablosu;
  - `live/` sürümü;
  - ekran görüntüsü önizlemesi (tek PNG, 10 görüntü yan yana);
  - zip boyutu;
  - Zeyd'in yapacakları.
- **Kayıt:** `PROJE_DURUMU`'na tek satır. Mağaza dalına commit ve push (GitHub'a gönderilir, yayın değildir).
- **Bitiş mesajı:** Mesajının en altına çok kısa özet. Zip'in yolu ve "Mac'e götürülecek 2 dosya" (zip + `rs-yukle.sh`) yazsın.
