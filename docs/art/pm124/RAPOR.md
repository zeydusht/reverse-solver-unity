# PM_124 raporu: iPhone QA turu 1 ve 1.0.0 (11)

Tarih: 30 Kasım 2026. Dal: `magaza-1.0`.

Ekran görüntüleri 390×844 nokta, 3×: 1170×2532, iPhone oranı.
- **Önce:** canlı `magaza/`, yani 1.0.0 (10)'un kodu.
- **Sonra:** yeni build.

Karşılaştırma görüntüsü `once_sonra.png`'de.
- Üst sıra önce, alt sıra sonra.
- Sütunlar soldan sağa: menü, koleksiyon, profil, makas tanıtımı, karanlığa yanlış dokunuş.

Dokunulmayanlar: dalış U1, renkler ve sesler aynı.

![önce/sonra](once_sonra.png)

## 1. Koleksiyon arka planı bozuk

- **Sebep:** Ana menünün 3B odası (sayfa 0; zemin, duvar, sütun, flama, aplik; malzeme "oda") bir `SortingGroup` içinde çiziliyordu. Grubun sırası menü arka planının sırasıydı (2998). Odanın düzlemleri sayfanın çok dışına taşıyor, çünkü dalış o odanın içinde yürüyor.
  - Koleksiyonun kendi sahnesi 2990–2991'de, kaydırma alanının üst ve alt şeritleri 3020'de.
  - Sonuç: oda koleksiyon sahnesinin üstüne, şeritlerin altına çiziliyordu. Ortada, kartların arkasında koridor resmi büyük bir dikdörtgen gibi görünüyordu.
  - Render texture değildi. PlayMode'da ekrandaki her renderer listelendi (`Logs/pm124_collection.txt`), oda orada göründü.
- **Düzeltme:** Odanın grubu, bütün sayfa sahnelerinin altına alındı (menü arka planı −20 = 2978).
- **Kontrol:** PlayMode testi `CollectionShowsOnlyItsOwnScene`: koleksiyondayken başka bir sayfanın büyük parçası sahnenin üstünde değil. Görüntüde dikdörtgen yok.

## 2. Ana menüde isim kutusu

- **Sebep:** İsmin altına "Level N" satırı yazılıyordu, yarısı kesik. Ayrıca Oyna düğmesindeki numaraya 1 eklenerek yazılıyordu ("Level 6" / "Level 5").
- **Düzeltme:** Satır kaldırıldı; isim kutuda dikey ortalı.
- **Avatar ortalama:** Jiggle'ın kütlesi resmin ortasında değil, çünkü çıkıntıları üstte ve sağda. Ölçülen ağırlık merkezi (0,458; 0,56). Avatar bu kadar sağa ve yukarı kaydırıldı, figür halkanın ortasında duruyor.

## 3. Profil avatarı

- **Figür:** Yuvarlak figürün ağırlık merkezi (0,471; 0,537); o kadar kaydırıldı.
- **Altın halka:** Halkanın deliği resmin ortasında değil; (0,486; 0,509)'da, ölçüm x 33..181, y 38..186 / 220. Halka, deliği diskin etrafına oturacak şekilde kaydırıldı.
- **Seçim tiki:** 45°'de altın bandın üstünde (merkezden 0,47).

## 4. Tanıtımlar net değil ("Makası seç")

- **Sebep:** Senaryolu tanıtımlar (güçlendirici ve engel dersleri) ekranı karartmıyor ve el göstermiyordu. Bu, PM_60/PM_72'nin "karartma yok, eldiven yok" kararıydı (`TutorialSpotlight.Darken = false`). Oyun başka dokunuşu kabul etmiyordu ama bunu göstermiyordu.
- **Düzeltme:** Tanıtımlar 1. bölümün dilini kullanıyor:
  - ekranın geri kalanı kararıyor, yalnız istenen öğe aydınlık;
  - güçlendirici düğmesinin çevresinde parlak altın halka, yavaşça nabız gibi atıyor;
  - 1. bölümün eldiveni düğmeye basıyor, üstünden şerit ok iniyor;
  - sürükleme adımlarında 1. bölümün şerit oku;
  - kısa yazı duruyor.
- **Yanlış dokunuş:** Karanlık alana dokunulunca halka ve yazı kısa bir sallanma yapıyor (0,35 sn), telefon hafif titriyor, el baştan başlıyor.
- **Kapsam:** Makas, çekiç, saat, değnek tanıtımları ile kilit, zincir, bomba, duvar dersleri. Hepsi aynı `TutorialSpotlight`'tan geçiyor.
- **İlk deneme:** Parlama halkanın kare sınırını sarıya boyayıp düğmeyi örttü. Yerine iki ince halka kondu (biri parlak, biri yumuşak).

## 5. Ayarlar açılınca ses kesiliyor

- **Sebep:** Ayarlar ya da Durdur açılınca oyun sesleri `AudioListener.pause` ile duruyor. Web'de müzik ayrı bir WebAudio yolundan çaldığı için sadece kısılıyordu. iPhone'da ise müzik Unity'nin kendi ses kaynaklarından çalıyor; duraklatma onu da tamamen kesiyordu.
- **Düzeltme:**
  - Müzik kaynakları duraklatmanın dışında (`ignoreListenerPause`).
  - Panel açıkken müzik 0,3 sn'de −8 dB'ye (×0,40) iniyor, kapanınca 0,3 sn'de geri geliyor. Web'de de aynı.
  - Durdur menüsünde aynı kural.

## 6. Bölümden bölüme dalış

- **Sebep:** Koridordan sonraki dalış, eski düz yolu kullanıyordu: yaklaşma, tabloda ani durma (hız 1,5'ten bir karede sıfıra), düz bekleme, geri çekilme. Menünün U eğrisi (`PlanU113`) yalnız dioramalı menü yolunda kuruluyordu.
- **Düzeltme:** Koridor dalışı menünün dalışıyla aynı:
  - aynı kısa bekleme ve aynı U planı;
  - kenarların çizilmesi, canlı renk ve dönmenin yumuşatılması zaten iki yolda ortak.
  - Yaklaşma koridorun durduğu yerden (hız 0) başlıyor, yani hız kesintisiz bağlanıyor.
  - Eski hâl `&koridoru=0` ile görülebilir.
- **Ölçüm** (`dalis_hiz.png`; gerçek oyun: 2. bölüm kazanıldı, Sonraki):

  | | tabloya giriş | +0,3 → −0,3 hız | sıfırdan geçiş | toplam |
  |---|---|---|---|---|
  | **önce** | %4,8, düz duruş | 0,369 sn | 1 | 1,54 sn |
  | **sonra** | %4, U | 0,208 sn (menüdeki U1 0,2 sn) | 1 | 1,37 sn |

- **Video:** `dalis_once_sonra.gif`, solda önce, sağda sonra.

![hız](dalis_hiz.png)

## 7. Dil karışık

- **Sebep:** iOS'ta dil cihazdan hiç okunmuyordu. Yalnız kayıtlı `rs_lang` vardı; yoksa varsayılan İngilizceydi. Zeyd'in telefonundaki kayıt eski 0.6.0 (7)'den kalmıştı, ya da dil Ayarlar'dan değişmişti.
  - Oyunun bütün metinleri zaten `Lang.T` ile iki dilli. Ekranlar arasında dil karışması, kaydın değiştiği an ile ekranın yeniden çizildiği anın farklı olmasından geliyor.
- **Düzeltme:**
  - İlk açılışta dil telefonun dili: Türkçe ise TR, diğer her dilde EN.
  - Oyuncu Ayarlar'dan seçerse o kalır.
  - Mağaza ilk açılışında eski kayıt silindiği için eski dil de gider (8. madde).
- **Tarama:** `Lang.T` dışında kalan Türkçe metinler yalnız oyuncunun görmediği yerlerde:
  - hata ayıklama satırı (`?debug=1`);
  - gizli reklam test menüsü, mağaza build'inde açılmıyor;
  - web'in sahte reklam etiketi;
  - Core'daki güçlendirici mesajları ("Makası seç" vb.). Bunlar ekrana çizilirken `Texts.BoosterPrompt` / `BoosterQuestion` ile çevriliyor.

  Seviye dosyasındaki Türkçe başlık ve gövdeleri `LevelTexts` İngilizceye çeviriyor. HUD, Jigo, kazanma/kayıp, sandık ve reklam düğmeleri iki dilli.
- **Web'de doğrulandı** (`&lang=en`): oyun içi "Pieces", "Time", "Pause", "Tap the scissors". Telefonun diliyle başlama iPhone'da denenmedi.

## 8. Bölüm sayıları tutarsız

- **Sebep:** Eski kayıt. Uygulamanın kimliği TestFlight 0.5/0.6 ile aynı, bu yüzden iPhone'daki eski kayıt 1.0'a geçti. sl100'ün 30 bölümü eski 40'lık setle aynı kimliği taşıyor (S08, S13, S22, Z24, …). Eski kazanılan bölümler koleksiyonda dağınık açık kartlar ve 9/100 olarak göründü. Profil ve Oyna ise sıradaki bölümü gösteriyordu (5).
- **Düzeltme:** Mağaza uygulaması ilk açılışta temiz başlıyor. İşaret yoksa cihazdaki kayıt bir kez siliniyor (ilerleme, altın, güçlendiriciler, ad, ayarlar), sonra işaret yazılıyor; sonraki açılışlar kaydı korur.
  - Not: Zeyd'in (10)'daki ilerlemesi de (11) kurulunca bir kez silinir.
- **Sonuç:** Koleksiyon sayacı ve açık kartlar = kazanılan bölümler; Profil ve Oyna = sıradaki bölüm; isim kutusundaki ayrı satır kalktı. Temiz bir kayıtta 4 bölüm kazanıldıysa koleksiyon 4/100, Oyna "Level 5", Profil "5/100"; açık kartlar 1–4 ve sıradaki 5.

## Testler ve build

- **EditMode:** 899 test: 897 geçti, 0 kaldı, 2 atlandı (`Pm124Tests` 7 yeni test).
- **PlayMode:** 21 testin 20'si geçti.
  - `LevelOneIsTheStoryOpeningOnEveryLink` tam koşuda kaldı (1. bölümün altın parıltısı zamanında gelmedi), tek başına koşunca geçti. Kod değişmedi; zamanlama sorunu.
  - Testler artık sessiz koşuyor: dinleyici sesi 0, tarayıcılar `--mute-audio`.
- **Web QA:** `magaza/` güncellendi (gh-pages `9a9e209f`). `verify_build` yerelde 4/4, canlı `magaza/`'da 4/4.
- **iOS:** 1.0.0 (11) **TestFlight'a yüklendi.**
  - Koşu [46512177514](https://github.com/zeydusht/reverse-solver-unity/actions/runs/46512177514), Delivery UUID `01815d1c-093e-49bc-8e8d-95511cab3a9a`, yaklaşık 44 dk (arşiv 21 dk, Apple doğrulaması 10 dk).
  - Zip `Builds/ReverseSolver-iOS-1.0.0-11.zip` (348 MB) ve release `ios-1.0.0-11`. Yüklemeden önce gizli bilgi taraması yapıldı; anahtar, parola ya da sertifika yok.
  - Apple işliyor; 10–30 dk içinde TestFlight'ta görünür.

## TestFlight iş akışı: üç deneme

1. **Kaldı:** Arşivdeki otomatik imza bir geliştirme sertifikası istedi. Bulut Mac her seferinde sıfırdan başladığı için Apple hesabında yeni sertifika açmaya çalıştı. Hesap sınıra ulaşmıştı ("maximum number of certificates"). Build 10'da boş yer vardı. Arada değiştirilmemiş iş akışıyla yanlışlıkla bir koşu başladı; ben iptal ettim, deneme saymadım.
2. **Kaldı:** Otomatik imzaya dağıtım kimliği verilince Xcode "çakışan imza ayarı" dedi.
3. **Geçti:** Elle imza.
   - Arşiv secret'taki "Apple Distribution" sertifikasıyla imzalandı.
   - Uygulamanın App Store profilini iş akışı App Store Connect API'sinden alıyor (`Tools/ios/ci/asc_profile.py`). Bu sertifikayı içeren profil yoktu; "Reverse Solver App Store CI 202611302111" oluşturuldu (2027-11-27'ye kadar). Sonraki build'ler aynı profili bulup kullanır.
   - Profil yalnız uygulama hedefinde, çerçeveler profilsiz.
   - İmza kuralı doğru çıktı, İ düzeltmesi gerekmedi.

**Apple hesabında değişen tek şey:** yeni App Store profili. Yeni sertifika açılmadı.
