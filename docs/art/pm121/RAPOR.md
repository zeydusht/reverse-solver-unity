# PM_121 raporu: mağaza sürümü 1.0.0 (10)

Tarih: 30 Kasım 2026.

Mağaza dalı `magaza-1.0` GitHub'a gönderildi; bu bir yayın değil. Apple'a, App Store Connect'e, AdMob'a ve Supabase'e dokunulmadı. p23'e ve köke de dokunulmadı.

## 1. Birleştirme

Dal `pm83`'ten açıldı (PM_115/116). Dalların hepsi tek bir çizgi üzerindeydi, bu yüzden birleştirmeler ileri sarma oldu ve çakışma çıkmadı.

| Dal | İçerik | Karar | Neden |
|---|---|---|---|
| `olcum-oyuncu` (PM_117A + PM_118) | `ad_offer`, `ad_paid`, reklam satırlarında `lv`; `?set=gen1` önizlemesi | ✅ birleşti | Mağaza için şart. gen1 yalnız `&set=gen1` ile açılır, mağaza build'inde görünmez. |
| `model-v3` (PM_117) | BotV3, Model v3 penceresi, Generation verisi, `Tools/model` | ✅ birleşti | Yalnız editör, Generation ve testler. Oyun koduna (Core, Presentation, Platform) dokunmuyor. |
| `gen2-onizleme` (PM_120) | `?set=gen2`, gen2 kaydı, hikâye ölçümü | ❌ birleşmedi (PM kararı) | Yalnız `docs/` alındı (PM mesajları, PM_120 raporu, PROJE_DURUMU, BACKLOG). |

- **gen2'den kod olarak alınan tek şey:** PM_118 testinin düzeltmesi. Bu test aynı gün ikinci kez koşunca reklam sayacından kalıyordu.
- **PM_121'de eklenenler:**
  - 1.0.0 (10);
  - İngilizce "New booster" kartındaki Türkçe güçlendirici adı düzeltildi ("New booster: Çekiç" → "Hammer"). Hata ekran görüntülerinde fark edildi.
  - gizlilik manifestine iki veri türü eklendi: Reklam Verileri ve Diğer Kullanıcı İçeriği.
- **Davranış çakışması yok:** Dalış U1, canlı renk ve PM_103/107 sesleri pm83'te nasılsa öyle kaldı.
- **Testler:** EditMode 884 test: 882 geçti, 0 kaldı, 2 atlandı.
- **`verify_build`:** mağaza dalının build'inde yerel koşu 4/4.

## 2. `live/` sürümü

- **Yayında:** `sl100-20261130-1453-f3fe54` (gh-pages `51400c26`, onay notu "PM_121 Zeyd 30 Kasım"). İçinde 100 bölüm, `config.json` ve 100 tablo var.
- **Kontrol:** 100/100 bölüm GreedySolver ile çözülüyor. 100 tablonun hepsi var; 81–100 eksik değil.
- **Yedek tablo kuralı:** Eksik bir tablo 1–40'tan birine düşer. Testte 87 → 07, 80 → 40; tablo yayınlanınca kendi tablosu kullanılır (`Pm121Tests`).
- **Gömülü yedek:** `Assets/Resources/Live`, `live/` ile aynı; manifest birebir. Bölümler PM_82'nin sl100'ü, levels.json'ın özeti `f3fe54`.
- **Uygulama adresiyle kontrol:** Mağaza dalının yerel web build'i `&kaynak=live` ile açıldı. 1, 14, 19, 50 ve 100. bölümlerin beşi de canlı `live/`'dan `sl100-20261130-1453` içeriğiyle geldi. Görüntü: `live_1_14_19_50_100.png`.

![live](live_1_14_19_50_100.png)

## 3. Ekran görüntüleri ve metinler

- **Ekran görüntüleri** `docs/magaza-ekranlar/`: 10 dosya, TR 5 + EN 5, her biri 1320 × 2868.
  - Sıra: (1) parça kayıyor ve Jigo'nun konuşma balonu; (2) bomba, kilit, zincir ve duvar; (3) koleksiyon; (4) kazanma ekranı; (5) güçlendirici.
  - Gerçek oyun ekranı; oyuncu "Oyuncu", altın 5000. Test menüsü, 999 sayaç ya da "TEST" adı yok.
  - Başlık oyunun yazı tipiyle (Baloo 2 ExtraBold, krem-sarı ve koyu kontur) yazıldı.
  - Üretmek için: `node Tools/pm121_shots.js` (ham kare), sonra `node Tools/pm121_compose.js` (başlık ve önizleme).
- **Metinler** `docs/MAGAZA.md` (TR + EN):
  - ad, alt başlık, tanıtım, açıklama, anahtar kelimeler, yenilikler ve İnceleme Notu;
  - App Privacy tablosu ve yaş derecelendirmesi.
  - `python Tools/magaza_say.py` 14 alanın hepsini sınırın içinde buldu. Örneğin alt başlık 28/30 ve 26/30, anahtar kelimeler 93/100 ve 89/100.
- **Gizlilik:** App Privacy cevapları `PrivacyInfo.xcprivacy` ile aynı:
  - Cihaz Kimliği;
  - Ürün Etkileşimi;
  - Reklam Verileri (PM_118 satırları);
  - Diğer Kullanıcı İçeriği (isteğe bağlı oyuncu adı);
  - Çökme Verileri;
  - Google'ın IDFA'sı (izleme: evet).

![önizleme](onizleme.png)

## 4. app-ads.txt

- ✅ **Yapıldı** (Zeyd'in onayıyla, 30 Kasım).
  - `zeydusht/zeydusht.github.io` deposu açıldı. İçinde yalnız `app-ads.txt` (tek satır) ve gizlilik linkli `index.html` var.
  - GitHub Pages kendiliğinden açıldı.
- **Kontrol:**
  ```
  $ curl -s https://zeydusht.github.io/app-ads.txt
  google.com, pub-4171335473466896, DIRECT, f08c47fec0942fa0
  ```
  - Satır `docs/APP_ADS_TXT.md`'dekiyle birebir aynı; başında ve sonunda boşluk yok, LF ile bitiyor.
- **Proje siteleri bozulmadı:** kök, `reverse-solver-unity/p23/`, `live/manifest.json` (`sl100-20261130-1453-f3fe54`), `privacy/` ve `gen2/` 200 dönüyor.

## 5. iOS

- **Build:** 1.0.0 (10), `com.zeydtekin.reversesolver`.
  - Gerçek AdMob kimlikleri; App ID Info.plist'te, SKAdNetworkItems 50.
  - `cohort = sl1`; Podfile'da Google-Mobile-Ads-SDK ~> 13.12 ve UMP 3.1.0.
  - 20 tablo gömülü, yalnız seçili 46 ses.
- **Zip:** `Builds/ReverseSolver-iOS-1.0.0.zip`, **348 MB**, 4866 dosya.
  - İçinde `iOS/` (Xcode projesi), `rs-yukle.sh` ve `MAC_ADIMLAR_1.0.0.txt`.
  - Unix izinleri zip'te: 50 çalıştırılabilir dosya (betikler, usymtool, Mach-O dosyaları). Eski `_CodeSignature` klasörleri dışarıda.
- **`Builds/rs-yukle.sh`:** LF, `bash -n` temiz.
  - Başta Xcode ≥ 26 kontrolü (Apple 28 Nisan 2026'dan beri istiyor).
  - Sonra 8 adım: zip, `pod install`, `.xcworkspace` arşivi, export, İ düzeltmesi (önce Frameworks, sonra .app), `codesign --verify`, `altool --validate-app`, `altool --upload-app`.
  - Takılınca `bash ~/Downloads/rs-yukle.sh N` ile devam ediyor. Anahtar Zinciri için "Always Allow" hatırlatması var.
  - **Mac'te denenmedi.**

## Zeyd'in yapacakları

1. **AdMob:** Uygulamalar → Reverse Solver → app-ads.txt → "Güncellemeleri kontrol et". Doğrulama 24 saate kadar sürebilir.
2. **Mac'e götür:** `Builds/ReverseSolver-iOS-1.0.0.zip` ve `Builds/rs-yukle.sh`. Mac'te `bash ~/Downloads/rs-yukle.sh` çalıştır.
3. **App Store Connect:**
   - metinleri, İnceleme Notu'nu, App Privacy'yi ve yaş derecesini `docs/MAGAZA.md`'den gir;
   - ekran görüntülerini `docs/magaza-ekranlar/`'dan yükle;
   - geliştirici sitesi `https://zeydusht.github.io`.
4. **AdMob:** GDPR mesajını oluştur. Uygulama yayınlanınca mağaza linkini bağla.
5. **PM / Supabase:** `019_soft_launch.sql` ve PM_118 SQL'i "çalıştır" onayıyla uygulanacak.
