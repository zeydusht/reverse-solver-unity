# PM_126 raporu: iPhone QA turu 2 ve 1.0.0 (12)

Tarih: 1–2 Aralık 2026. Dal: `magaza-1.0`.

- **Ekran görüntüleri:** 390×844 nokta, 3× (1170×2532).
- **Önce:** 1.0.0 (11)'in web build'i (`magaza/` ile aynı kod).
- **Sonra:** yeni build.
- **Kayıtlar:** Akış kayıtları (sandık, boş tahta, ses) `Tools/pm126_akis.js` ile, başsız Chrome'da, gerçek GPU ve sessiz alındı.
- **Aynı kalanlar:** dalış U1, renkler ve sesin seçimleri. Değişen yalnız düzey ve zamanlama.

## A. Görsel oturma

### 1. Avatar çerçeveye oturmuyor
![avatar](avatar_once_sonra_3x.png)

**Sebep**
- **Menü:** İsim levhası 9 dilimli çiziliyor. Halka sol kenar diliminde ve bu dilim kendi boyunda (64 pt) kalıyor, levha ise 60 pt yüksekliğinde. Halka 65×60 pt'lik bir elips oldu; deliği, dairenin konduğu yerden 2 pt sağdaydı. Solda koyu bir hilal kalıyordu.
- **Profil ve Jiggles:** Altın halka "delik 140/220" varsayımıyla ölçeklenmişti. Ölçülen delik 147/220; delik daireden %5 büyük kalıyor, arada krem bir boşluk görünüyordu.
- **Profil (T48):** Avatarın arkasında %70 boyunda ikinci bir mavi disk vardı.

**Düzeltme: tek kural (`AvatarBadge`)**
- **Daire:** halkanın iç çapı kadar, artı 3 pt halkanın altına giriyor. Boşluk ya da açık kenar kalmıyor.
- **Karakter:** iç çapın %74'ü genişliğinde; kütle merkezi dairenin ortasında (PM_124'ün ölçümü).
- **Altın halka:** deliği tam bu çapta ve merkezde (ölçüm: delik 147/220 px, merkezi (0,4886; 0,509)).
- **Menü levhası:** kendi boyunda çizilip bütün olarak ölçekleniyor; halka yuvarlak kalıyor.

**Nerede:** menü isim kutusu, Profil, Jiggles → My avatar. 3× görüntüyle kontrol edildi (yukarıda).

### 2. Koleksiyon kartları
![koleksiyon](koleksiyon_once_sonra.png)

**Sebep**
- Tablo resmi 69×92 pt, çerçeve 79×106 pt'ydi. Aradaki düz mavi zemin görünüyordu.
- Kilitli kartta yalnız bu mavi zemin ve küçük bir kilit vardı; kart "yüklenmemiş" gibi duruyordu.

**Düzeltme**
- Resim çerçevenin içini dolduruyor (78×105 pt); zemin koyu lacivert.
- **Kilitli kart:**
  - kendi tablosu çok koyu lacivert bir siluet olarak (doku);
  - ortada lacivert, altın kenarlı bir madalyon ve büyük altın kilit.
- Kırmızı köşe üçgenleri (zor bölüm işareti) kaldırıldı (PM kararı).

### 3. Ana menü arka planı
![menü](menu_once_sonra.png)

**Ölçüm**
- Kod ve resim PM_115/116'dan beri değişmedi. Canlı p23 ile 1.0.0 (11), aynı 390×844 ekranda aynı kadrajı veriyor.
- **Farkın sebebi ekranın şekli:** Resim ekranı örtecek kadar büyütülüyor ("cover"). Safari'de pencere tarayıcı çubukları yüzünden kısa (~390×660), büyütmeyi genişlik belirliyordu. Uygulama tam ekran (852 pt), büyütmeyi yükseklik belirliyor. Sonuç: resim %27 daha yakın, yanlar kırpılıyor. Çerçeve sol yarıda olduğu için daha da sola kayıyor.

**Düzeltme**
- Menünün 3B odasının levhası resmin 128 px üstüne ve 64 px altına taşıyor. Ölçek, ekranı bu levhayla örtecek kadar küçültüldü: iPhone'da %11 daha uzak, çevre daha çok görünüyor. Resmin merkezi levha iki ucu örtecek kadar aşağıda.
- Dalışın başlangıç karesi aynı haritadan geliyor (`ImageMap`), ona göre başlıyor.
- **Bayrak:** `&menukadraj=0` eskisi.
- **Not:** Safari'nin kısa penceresindeki kadraja birebir dönmek için resmin üstte ve altta ~90 pt daha uzaması gerekirdi. Bunun çizimi yok (levha o kadar uzun değil).

## B. Profil

### 4. İstatistikler ve "Total time"
![profil](profil_secenekler.png)

**Seçenekler** (build'de değil, bayrakla; varsayılan şimdiki):
- **A, `&profil=a`:**
  - üstte "Bölüm 5 / 100" ve uzun ilerleme çubuğu;
  - altında üç resim: ilk deneme halkası (%), Jiggle simgesi + sayı, saat + süre;
  - en altta 9 rozetlik başarı sırası.
- **B, `&profil=b`:** Dört kart:
  - bölüm (sayı ve küçük çubuk);
  - ilk deneme halkası;
  - Jiggle;
  - 3×3 rozet.

  Süre ve "ortalama artan" altta tek sessiz satırda.
- 390×844 görüntüler: `profil_a_390x844.png`, `profil_b_390x844.png`.

**"Total time 0 min"**
- **Sebep:** Toplam, yalnız saatin saydığı saniyelerdi. Saat 1. bölümde, derslerde ve ilk hamleden önce çalışmıyor. 15–20 sn'lik birkaç bölüm 1 dakikayı geçmiyordu; tam dakikaya aşağı yuvarlanınca "0 min" görünüyordu.
- **Düzeltme:** Her denemenin gerçek oyun süresi sayılıyor: bölüm ekranda, kart, panel ya da reklam yok, sayfa gizli değil. Toplama saatinkiyle bundan büyüğü ekleniyor.
- **Gösterim:** 1 dakikanın altı saniye ("45 sec"), sonra dakika, 1 saatten sonra "1 h 5 min".

## C. Öğretme: okutma, oynatarak göster

### 5. Engel tanıtımında kart yok
![dersler](ders_once_sonra.png)

**Yapılan**
- sl100'de bölüm başı kartı hiç yok: engel kartları, genel "Level N" kartları ve booster kartları. Zor bölümlerin kurdelesi kalıyor. `&kartlar=1` eskisini getirir.
- Dersler oyunun içinde, makas dersinin dilinde (karartma + aydınlık + el + kısa yazı).
- **Kilit (3):**
  1. Kilitli parça aydınlık, gerisi karanlık: "Bu parça kilitli. Her hamlede sayı 1 azalır." Dokununca geçer.
  2. El serbest bir parçayı gösterir. Oyuncu oynatır, kilit 5 → 4.
  3. "Gördün mü? 4 hamle daha." Dokununca karartma kalkar, oyun serbest.

  Kilit 0'a inince parçanın üstünde altın bir parlama ve "Kilit açıldı!" çıkar; kilidin açılma sesi de çalar.
- **Bomba (11):** Aynı yapı:
  1. "Bomba! Sayısı her hamlede 1 azalır…"
  2. Serbest parça oynatılır.
  3. "Şimdi 15. Bombalı parçayı sayı bitmeden çıkar!"

  Bomba çıkınca "Bomba söndü!".
- **Zincir (7):**
  1. Zincirli çift aydınlık: iki ucu, iki ucun yolu ve aradaki zincir. El yolu açık uçta. "Bu ikisi zincirli. Kaydırmayı dene." Oyuncu dener, takılır: "Öbür ucun yolu kapalı: ikisi birlikte gider."
  2. "Önce öbür ucun yolunu aç." Engelleyen parça çıkarılır.
  3. "Şimdi zinciri çıkar!"
- **Zincirin ışığı:** Eskiden çiftin çevresine tek dikdörtgen ve uçları birleştiren bir şerit çiziliyordu. Bu, zincirin gerçek yolu değildi. Şimdi her ucun kendi yolu ve uçlar arasındaki zincir.
- **Duvar (21):**
  1. Duvar aydınlık: "Kırmızı-beyaz kenar duvardır. Oradan parça çıkmaz."
  2. "Bu parçayı duvara doğru it." Oyuncu iter, takılır: "Duvar durdurdu!"
  3. "Başka yönden çıkar."
- **Süre:** Ders adımları sürerken saat durur, ders bitince başlar. Ders ilk 1–2 hamlede biter, oyun durmaz.
- **Yanlış dokunuş:** Rehberdeki küçük sallanma kaldı.
- **5 sn ipucu oku:** Ders adımı açıkken çıkmıyor (dersin üstüne biniyordu).
- **Tekrar:** Bölüm tekrar oynanınca ders yok.

### 6. Ders bölümleri küçük

| Slot | Önce | Sonra |
|---|---|---|
| 3 kilit | S43, 20 parça (sınırda) | aynı |
| 7 zincir | Z24, 41 parça | **L126C**, 4×4, 15 parça (1 zincirli çift), 90 sn |
| 11 bomba | S46, 16 parça | aynı |
| 21 duvar | Z21, 42 parça | **L126W**, 4×4, 16 parça (üst kenarda 2 şerit duvar), 90 sn |

- **Üretim:** `LessonSlots126` (editör), tohumlu arama. Kontroller:
  - GreedySolver çözüyor;
  - ilk hamlede 3–6 serbest parça;
  - dersin hamleleri var: zincirde tek engelleyici; duvarda yalnız duvarın durdurduğu ve başka yönden çıkabilen parça;
  - ders hamlelerinden sonra tahta yine çözülüyor.
- Dersin konusu dışında engel yok. Süre parça başına ≥3 sn.
- **Kimlik:** Yeni ve kalıcı (L126C, L126W).
- **İçerik:** sl100 `sl100-20261201-2006-7946c0` olarak dışa aktarıldı. Gömülü yedek (`Assets/Resources/Live`) güncellendi.
- **`live/` yayını:** İlk deneme Claude Code'un otomatik izin denetimine takıldı. Zeyd 2 Aralık'ta izin verdi ve yayınlandı (gh-pages `315b0cfd`, `sl100-20261201-2006-7946c0`). Canlıda 7 = L126C, 21 = L126W, `baslangic_altin` 500; `magaza/`'da resimleriyle açıldığı görüldü.

### 7. Yeni booster duyurusu
![booster](booster_karti_once_sonra.png)

- "New booster: Scissors / Got it" kartı kalktı. 6. bölüm doğrudan makas dersiyle açılıyor (karartma + el, aynen).
- **Duyuru:** Bir önceki bölümün (5, 12, 17, 24) kazanma ekranında "Booster unlocked: Scissors!" çıkıyor. Makasın resmi büyüyor, sonra booster çubuğundaki yerine uçuyor. Görüntü `sandik_sonra_seridi.png`'de (2,2 sn).

### 8. "No limit" hiçbir bölümde yok
![süre](sure_once_sonra.png)

- **"No limit" olan bölümler:** **1** (rehberli bölüm), **3, 7, 11, 21** (dersler).
- **Şimdi:**
  - Hepsinde süre görünüyor.
  - 1. bölümde rehber adımları sürerken saat durur; serbest oyunda işler (120 sn, 9 parça).
  - Derslerde yalnız ders adımlarında durur.
- Ders bölümlerinde parça başına süre: 4,5 / 6 / 7,5 / 5,6 sn.

## D. Akış ve ekonomi

### 9. Sandık geç geliyor

**Önce** (`sandik_once_seridi.png`)
- Sandık fanfardan sonra geliyordu (~2,4 sn).
- Açmak için 3 dokunuş gerekiyordu.
- Altın 0,62 sn sonra kalkıyordu.
- Düğmeler sandık bitene kadar çıkmıyordu: 6,5 sn'de hâlâ düğme yok.

**Sonra**
- Sandık ekranla birlikte, ilk vuruşta geliyor.
- **Tek dokunuş açıyor.** Altın kapakla birlikte (0,12 sn) uçmaya başlıyor; coin'ler 0,06 sn arayla, 0,4 sn'de sayaçta.
- Düğmeler sandığı beklemiyor: Next 0,9 sn'de, Menu 1,45 sn'de.
- **Bir dokunuş her şeyi bitirir:** giriş, sandığın açılması ve uçuşlar.
- Sandık açılmadan düğmeye basılırsa ödül yine verilir, kaybolmaz.

**Ölçüm** (`sandik_tek_dokunus_seridi.png`): Ekranın gelişinden 1,3 sn sonra dokunuldu. Altınlar ~0,7 sn'de indi. Toplam ≈ 2,1 sn (hedef ≤ 4).

### 10. Başlangıç altını 500
- **Değişen yerler:**
  - `ContinueRules.DefaultStartCoins`;
  - `LiveConfig` varsayılanı;
  - gömülü `config.json`;
  - `Builds/live/config.json`.
- **Mağaza temiz kaydı:** Eski "5000'e tamamla" kuralı (PM_MESAJ_57) yeni bir kaydı da 5000'e çıkarıyordu. Artık yalnız zaten altını olan eski kayıtlara uygulanıyor. Mağazanın temiz kaydı 500 ile başlıyor.
- **Ekonomi tablosu `docs/EKONOMI_v2.md`:**
  - 500 ile ilk devam (900) reklamsız 7. bölümde, her bölüm 2× reklamla 5. bölümde alınabiliyor. Hedef 10–12 tutmuyor.
  - **Önerim (uygulanmadı):** ilk devam fiyatı 900 → 1200 → 11. bölüm (reklamla 7). Bu `live/config.json`'da tek sayı, build gerekmez. PM karar verir.

### 11. Bölüm bitince boş tahta parlaması

**Sebep**
- "Level N"e basınca kazanma ekranı hemen siliniyordu.
- Koridor ancak reklam kuralı karar verince kuruluyordu, sonra 0,12 sn'de beliriyordu.
- Arada bitmiş, boş tahta görünüyordu: 0,28 sn'lik kare `bos_tahta_once_seridi.png`'de. Koridor yarı saydamken de tahta altında görünüyordu.

**Düzeltme**
- Kazanma ekranı koridor kurulana kadar kalıyor.
- Koridorun belirmesi bitene kadar (0,2 sn) onun üstünde duruyor, sonra koridora geçiliyor.
- Sonraki kayıtta boş tahta yok (`bos_tahta_sonra_seridi.png`).

### 12. Quit onayı
![quit](quit_once_sonra.png)
- Durdur → Quit artık sorar: "Bölümden çık? / Çıkarsan bu bölüm baştan başlar." Seçenekler "Devam" (yeşil, oyuna döner) ve "Çık".
- Kart açıkken saat durur.

## E. Ses

### 13. Sessiz mod

**Şu anki davranış (1.0.0 (11))**
- Unity'nin "Mute Other Audio Sources" ayarı kapalı. Unity bu durumda oturumu Ambient açar; Ambient sessiz anahtarına uyar.
- **Zeyd'in gördüğünün en olası sebebi:** Google Mobile Ads SDK'sı. SDK ses oturumunu kendi yönetir (`audioSessionIsApplicationManaged` = NO) ve reklam ya da önyükleme sırasında Playback'e çevirebilir. Playback sessiz anahtarını dinlemez; sonra geri çevrilmiyordu.
- Spotify çalarken oyunun müziği de üstüne çalıyordu (Ambient karıştırır).

**Düzeltme** (`Plugins/iOS/RSApp.mm`, `NativeApp`)
- Açılışta, uygulamaya her dönüşte ve her reklamdan sonra oturum açıkça **Ambient** yapılıyor:
  - sessiz anahtar oyunu susturur;
  - Spotify kesilmez;
  - titreşim (Taptic) ses değil, devam eder.
- Başka bir uygulama ses çalarken (`secondaryAudioShouldBeSilencedHint`, saniyede 2 kez bakılıyor) oyunun **müziği** 0,25 sn'de susar, o bitince geri gelir. Efektler karışarak çalar.

**Doğrulanmadı:** Gerçek iPhone'da sessiz anahtar ve Spotify ile denenmedi.

### 14. Kaydırma sesi yüksek
- Kaydırma (çıkış) sesi ve takılan kaydırmaların kalkış sesleri 2 dB kısıldı (×0,794). Çıkış toplamda −1 → −3 dB.
- Müzik ve duvar (çarpma) sesi aynı.

### 15. Kaydırma sesi gecikiyor

**Sebep**
- Ses, parça tahtanın kenarını geçtiği anda çalıyordu (PM_73 kararı: kıvılcımla birlikte), parça bırakıldığında değil.
- iOS ses tamponu da 1024 örnekti ("Best performance").
- Dosyanın başında sessizlik yok: ilk örnek 0,1 ms, %50'ye 0,7 ms.

**Düzeltme**
- Ses, parçanın hareketinin başladığı karede (fiske ya da bırakma) çalıyor.
- Kenarda kıvılcım kalıyor. Hamlenin açtığı kilidin sesi de orada çalıyor.
- DSP tamponu 256 ("Best latency").
- `&sesan=0` eskisi.

**Ölçüm** (web build, oyunun kendi saati, 16 kaydırma, bölüm 2): bırakma karesinden sesin çalındığı ana.

| | Ortalama | En az | En çok |
|---|---|---|---|
| Önce (kenarda) | **145 ms** | 82 ms | 267 ms |
| Sonra (bırakmada) | **0–1 ms** | 0 | 1 |

Bunlara iOS'ta ses tamponu eklenir:
- **Önce:** 1024 örnek / 48 kHz ≈ 21 ms; çift tampon ≈ 43 ms.
- **Sonra:** 256 örnek ≈ 5 ms; çift tampon ≈ 11 ms.

**Dokunuştan sese tahmin:** önce ≈ 190 ms (125–310), sonra ≈ 12 ms. Dokunuşun kareye ulaşması (~16 ms) ikisinde aynı.

**Doğrulanmadı:** Telefonda mikrofonla ölçülmedi.

### 16. Zincirli parçada lastik eksik
- **Sebep:** Yeri olmayan (takılan) tek parça lastikte %8 içeri itilip sekiyordu. Zincirli çift ise PM_105'te bilinçli olarak yalnız %1 itiliyordu: "uzak uç fırlamasın". Sadece hücre basılması kalıyordu, lastik görünmüyordu.
- **Düzeltme:** Zincirli çift de tek parça gibi %8 itiliyor. Her hücre kendi kenarında basılıyor (`ChainPerCell`), uzak uç fırlamıyor.
- **Doğrulanmadı:** Bu tur yalnız birim testi (ChainNudge) ile kontrol edildi, görüntü yok.

## F. QA_TURU_2 maddeleri

### 17. Reklam
- **Yükleme hatası:** Her yükleme denemesinin hatası `ad_failed` satırına yazılıyor:
  - `placement`: `load_rewarded` ya da `load_interstitial`;
  - `value`: `{"code":3,"domain":"com.google.admob","msg":"No fill."}` biçiminde.
- Yeniden deneme aralığı aynı (2–64 sn).
- **TestFlight'ta test reklamı:** TestFlight kurulumu (makbuz dosyası `sandboxReceipt`) Google'ın test birimlerini kullanıyor. App Store kurulumu gerçek birimleri kullanıyor. Aynı binary.
- **Mağaza kuralı:** "ads.json'da test kimliği varsa mağaza build'i durur" kuralı yerinde. Test birimleri çalışma anında Google'ın sabitlerinden seçiliyor.
- **`network` sütunu:** `admob_test` / `admob`.

### 18. Kare hızı ve performans
- **60 FPS:** `targetFrameRate = 60`, `vSyncCount = 0` (iOS açılışı ve uygulamaya dönüş).
  - Yeni: bir bekçi saniyede bir kontrol ediyor. Reklam ya da SDK değiştirirse 60'a geri alıp `[fps]` satırı yazıyor.
  - Build kontrolü: EditMode testi `PerfRowsAndSixtyFps`.
- **`perf` olayı:** Bölüm denemesi başına bir satır. `value`:
  ```json
  {"fps_avg":59.8,"pct_over20ms":3.3,"max_ms":50,"low_power":false,"thermal":0,"model":"iPhone15,2"}
  ```
  1 saniyeden uzun kareler (arka plan) sayılmıyor.
- **Editör ölçümü** (`perf_editor.txt`): 3× hedefe çizim, bölüm 8, 24 hamle + takılmalar, profil hiyerarşisi kare kare okundu.
  - **En pahalı 5 iş** (her kare):
    1. Çizim (`Render.Mesh`, ~25 çağrı): 0,17–0,22 ms.
    2. Zincir ipi Verlet (`ChainRope.LateUpdate`): 0,16 ms.
    3. Dokunma ve sürükleme (`RS.Pointer`): 0,04–0,15 ms.
    4. HUD (`RS.Hud`): 0,04 ms.
    5. Değneğin "işe yarar mı" testi (`RS.WandIdle`): ortalama 0,04 ms ama **kare başına 5,3 KB çöp bellek**.
  - **Tekleme sebebi:**
    - **Bulunan:** Oturum her saniye bir saat olayı (`TimeTick`) atıyor. Bu olay değneğin bütün testini (`WandCanHelp`: tahta kopyaları ve denemeler, yüzlerce KB) her saniye yeniden çalıştırıyordu. Değneğin açık olduğu her bölümde (25'ten sonra) bu böyleydi. Biriken çöpün toplanması (GC) kaydırma karelerine düşüyordu.
    - **Düzeltme:**
      - Saat tikinde yeniden hesap yok (tahta değişmedi).
      - Hesap parça tutulurken ya da uçarken değil, tahta durunca yapılıyor.
    - **Sonuç** (aynı senaryo):

      | | Önce | Sonra |
      |---|---|---|
      | `GameRoot` çöp bellek, kare başına | 10,6 KB | 6,3 KB |
      | `RefreshPlaying` çöp bellek, kare başına | 5,3 KB | 1,1 KB |
      | En uzun kare | 96,9 ms | 51,8 ms |
      | Bırakma karesindeki sıçrama | 25 ms + 14 ms | 16,5 ms + 6,4 ms |

    - **Kalan:** Bırakma karesinde ~16 ms'lik bir iş daha var (olaylar, telemetri satırı, ses, efekt nesneleri). Telemetri satırları (`WriteMove`, `OnEvent`) kare başına ~1,4 KB çöp üretiyor.
    - **Ses başlatma:** pahalı değil (`RS.Sfx` listede yok denecek kadar küçük).
    - **İlk kullanımda shader:** Bir ölçümde tek seferlik 38 ms'lik `Render.Mesh` sıçraması görüldü. İlk kullanımda shader ya da doku yüklemesi olabilir. PM_74'ün bölüm ısınması bunu bölüm başında yapıyor; efektler (patlama, iz) için ayrı ısınma yok. **Açık iş.**
  - **PM_115'in hafifletmesi** (dalışın düz resminde görünmeyen şeyi atlamak): Oyun içinde karşılığı yok, çünkü parçalar hep görünüyor. Oyun içinde en büyük kalem çizim çağrısı sayısı (~25) ve zincir ipi; ikisi de küçük.
- **Doğrulanmadı:** iPhone'da ölçülmedi. Gerçek sonucu `perf` satırları verecek (021b).

### 19. Sürüm yazısı
- Mağaza ve TestFlight build'inde Ayarlar'ın altında `1.0.0 (12)` yazıyor:
  - sürüm `Application.version`'dan;
  - build numarası `IosBuild`'in `ads.json`'a yazdığı `build_no`'dan.
- Web kendi etiketini (`p23-2026-11-16j`) gösteriyor.
- Gizli test menüsü (yazıya 5 dokunuş) mağaza dışında aynı.

## Testler ve build
- **EditMode:** 910 geçti, 0 kaldı, 2 atlandı.
  - Yeni `Pm126Tests`: 13 test.
  - Eski testler yeni kurallara göre güncellendi: slide düzeyi, 500 altın, ders adımları, avatar halkası, 28 ortak kimlik, `perf` olay adı.
- **PlayMode Perf:** `OpeningFlowTests.Pm126SlideCosts`; yalnız "Perf" kategorisiyle çalışıyor.
- Diğer sonuçlar (web build, verify, `magaza/`, iOS 1.0.0 (12), TestFlight) özet mesajda ve `PROJE_DURUMU`'nda.
