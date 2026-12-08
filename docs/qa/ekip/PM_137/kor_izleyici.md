# PM_137 kör izleyici (7 zincir, 25 değnek)

Kör izleyici yalnız kareleri, `KARELER.md` dosyasını ve tek cümlelik amacı gördü (PM dosyası yok). Her turda bölüm başına ayrı çağrıldı.

## Tur 1: build 5 (p137 ölçüm build'i)

### 7, zincir: kural GEÇTİ, kırmızı KALDI → düzeltildi
- **Kural:** "Zincirle bağlı iki parça birlikte hareket eder; biri takılırsa ikisi de kalır, bu yüzden önce yolu açıp sonra ikisini birlikte çıkarmak gerekir."
- **A (ilk sağa itişte neden kaldı):**
  - "kırmızı dikey bir çizgi… kısa süreli (tek kare) ve ince; yakından bakmadan fark etmek zor."
  - Neden takıldığını karelerden çıkaramadı, yazıdan öğrendi.
  - **Düzeltme (build 6):** zincir dersindeki deneme itişi, değnekteki parlak ve kalın kırmızıyı alıyor ve 1 sn daha uzun kalıyor.
- **B (zincirin altındaki tokmak):** "yarı görünüyor… soluk ve zincirin altında kalıyor."
- **C (sayaç):** 16 → 15 → 13. Zincirli çift çıkınca sayaç 2 azaldı.

### 25, değnek: kural yarım
- **Kural:** "Değnek, seçtiğin bir bölgedeki parçaların yerini değiştirerek sıkışan parçaların çıkmasını sağlar (tam mekaniğini anlamadım)."
  - Mekaniği "yer değiştirme" diye okudu. Doğrusu: çıkıntı şekilleri değişiyor.
- **A (neden takıldı):** "sol kenarında kırmızı, parlak bir… yama… ilk bakışta fark edilir (kırmızı karanlık ekranda çok parlak), ama neden engellendiğini söylemiyor."

## Tur 2: build 11 (son ders kodu, 390×844)

### 7, zincir: GEÇTİ
- **Kural:** "Zincirle bağlı iki parça birlikte hareket eder; ikisinin de önü açıksa birlikte çıkar, birinin önü kapalıysa ikisi de yerinde kalır."
- **A:**
  - "zincirin ortasında, iki parça arasındaki sınırda parlak dikey kırmızı çizgi… Karanlık arka planda **ilk bakışta fark ediliyor**."
  - Engeli doğru buldu: "önündeki sağ alt hücrede başka bir parça durduğu için kaldı (k06'da o parça çıkınca yol açıldı)."
- **B (tokmak):** "tokmak zincirin altında yarı gizli, yalnız küçük bir yuvarlak kısım görünüyor. Bu **dikkatle bakınca** fark ediliyor."
  - Tokmak çizgisi (§3, tek tur) yetmedi. Rapora yazıldı.
- **C (sayaç):**
  - "16, 15, 13, 12, 11, 0. Bağlı çift birlikte çıkınca 15'ten 13'e, yani 2 azaldı."
  - Ama: "k09'da sayı 13, tahtada 13 duran **artı 2 kayan parça** var. Sayı çıkış başlar başlamaz düşüyor."
  - **Düzeltme (build 12):** çıkış uçuşundaki parça, uçuşu bitene kadar sayaçta kalıyor (`&sayac137=0` eski hâl).
- **D ("Harika!" zamanı):** "k13'te parça hareket etmiyor… Önce parça çıkmış, sonra yazı gelmiş gibi."

### 25, değnek: GEÇTİ
- **Kural:** "Sihirli değnek seçilen bölgedeki parçaların çıkıntılarını düzeltir, böylece takılı parça kayıp çıkabilir."
  - Tur 1'deki "yer değiştirme" okuması düzeldi.
- **A:** "sol yanında büyük, parlak kırmızı bir leke… **Yakından bakmadan fark edilir**, çünkü ekran karanlık ve leke tek parlak şey. Hangi komşuya çarptığını göstermiyor."
- **B:** "k01 ile k14'ü karşılaştırdım… k14'te aynı parça düz bir dikdörtgen, çıkıntı ve girinti yok. Değnek, parçanın kenarlarını düzleştirdi."
- **C ("Harika!"):** "Önce parçalar çıkmış, sonra yazı gelmiş."

### Tur 2'de kapsam dışı notlar (PM'e sorular)
- **7:**
  - Mini sahne kutusu tahtanın üst iki satırını örtüyor (k01–k02). PM_133'ten beri aynı tasarım.
  - "Şimdi diğer çifti sen çıkar!" hangi yönü söylemiyor.
  - Yukarı hamlelerde şerit soluk.
- **25:**
  - Değnek sırasında yıldızlar ve sarı çubuklar çok kısa.
  - "Bu bölgeyi seç" adımında el ile çerçeve köşeleri farklı yerde.
  - Kazanma ekranında "Dokun!" çok soluk.
- **İkisinde:** kazanma başlığı "Harika!" Parça/Süre kutularının üstüne biniyor. Bu kazanma ekranının tasarımı, PM_136'da da vardı.

## Tur 3: build 12 (sayaç düzeltmesi, 390×844), yalnız 7

### 7, zincir: GEÇTİ
- **Kural:** "Zincirle bağlı iki parça birlikte hareket eder, birinin yolu tıkalıysa ikisi de kalır; önce tıkayanı çıkar, sonra çifti birlikte çıkar."
- **C (sayaç):** "Parça sayısı ve tahtadaki parça sayısı eşit, **eşit olmayan kare yok**… k09'da kayarken hâlâ 15, k10'da 13. Tek parça da çıkış bittikten sonra düşüyor."

  | kare | sayı | tahtada gördüğü |
  |---|---|---|
  | k07 | 16 | 15 + dışarı kayan 1 |
  | k09 | 15 | 13 + kayan 2 |
  | k10 | 13 | 13 |
  | k11 | 13 | 12 + kayan 1 |

- **A:** "dikey bir parlak kırmızı çizgi… koyu kareler yüzünden **ilk bakışta fark ediliyor**."
  - Ek not: çizgi itilen parçada değil, tıkayan parçanın yanında. Neden takıldığını yazı söylüyor (k06).
- **B (tokmak):** "Kolay değil, dikkatle bakınca fark ediliyor." Tur 2 ile aynı.
- **D ("Harika!"):** "Önce parça çıktı, sonra yazı geldi."
- **Yeni not:** "Durdur" yazısı karartma altındaki karelerde küçük ve soluk.
  - Ders karartması alt çubuğu da kapatıyor. Yazı kesik değil.

## Sonuç
| bölüm | kural kendi cümlesiyle | §3'ün sorusu |
|---|---|---|
| 7 | GEÇTİ (3 turda da) | kırmızı: tur 1 "ince, tek kare" → tur 2–3 "ilk bakışta"; sayaç: tur 3'te her karede eşit; "Harika!" parça çıktıktan sonra; tokmak: hâlâ "dikkatle bakınca" (tek tur yetmedi) |
| 25 | tur 1 yarım ("yer değiştirir") → tur 2 GEÇTİ ("çıkıntıları düzeltir") | kırmızı: "yakından bakmadan fark edilir" |
