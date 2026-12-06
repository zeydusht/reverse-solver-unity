# PM_MESAJ_131: Dersleri Toon Blast netliğine çıkar + ekibin kör noktalarını kapat + çıkış onayı + alt menü

Dal: `magaza-1.0`. **iOS build yok.** Yalnız web (`magaza/`). **`live/`'a yayın yok.** Kalite ekibi akışı (CLAUDE.md) bu görevde de geçerli, ama §1'deki yeni kurallarla.

## 0. Zeyd'in geri bildirimi (5 Aralık 22:20, PM_130'u telefonda oynadı)
Ekran görüntüleri: `docs/qa/pm131/` (zincir dersi, çıkış penceresi, ana menü).

> "Biraz daha iyiyiz ama tutorial'lar adam akıllı değil. Hiç bilmeyen biri tam olarak anlıyor mu, test edin."

**Zincir dersi (7):**
- Yazı zincirli parçanın üstüne konmuş, zincirli parça görünmüyor.
- "Bunu kaydır" diyor ama el görünmüyor.
- Kaydırmaya çalışınca parmağı yazıya değiyor ve **kaydıramıyor**.
- "Diğerini yukarı kaydır" yazısından neyi kastettiği anlaşılmıyor.

**Yazı ve font:**
- Türkçe harfler (ğ, ü, İ…) garip görünüyor, "Ücretsiz"in Ü'sü bozuk.
- "Bütün harfler aynı fontta, okunabilir olsun."

**Kilit dersi (3):**
- Başlangıç çok iyi.
- Ama iki parçayı rehberle çıkardıktan sonra "bir tane de sen çıkar" diyor ve ekran hâlâ karanlık. Zeyd kilitli parçayı itti, açılmadı.
- **Zeyd'in istediği:** Üçüncüyü de rehberle çıkarttır. "Bunu çıkarırsan kilit açılacak" de, çıkarınca kilit açılsın. "Şimdi kurtar" de. Sonra "diğerini sen kurtar".

**1. bölüm:**
- "Selam ben Jigo" çıkıyor ve dokunana kadar hiçbir şey olmuyor. Ekran kararmadığı için dokunması gerektiğini anlamıyor.
- Sağ alttaki parça sağa itilince **neden takıldığını kimse anlamıyor**. Takılan çıkıntı kırmızıyla gösterilsin, üstte küçük bir canlandırma olsun: "bu yöne gider, ama şu çıkıntı takılıyor".

**Makas dersi (6):**
- "Geçenki hali daha iyiydi."
- Yuvarlak düğmenin etrafına kare ışık konmuş, kenarları açık kalmış.
- "Ücretsiz" etiketi kötü görünüyor.

**Yerleşim:**
- Yazılar okunabilir, **boş bir yerde** dursun (üstte ya da ortada boşluk).
- Eldivene, görülmesi gereken parçaya ve zincire asla binmesin.
- "Toon Blast'ta her şey milimetrik. Toon Blast'ı örnek alıyor musunuz?"

**Çıkış penceresi:**
- Eski tasarımda kalmış ve kocaman.
- Yerine küçük bir "Emin misin? Evet / Hayır" yeter.

**Ana menü:**
- Alttaki gezinme çubuğunun altından ve kenarlarından arka plan görünüyor.
- Çubuk alt kenarı tamamen kaplasın, boşluk kalmasın.

---

## 1. Ekip: neden kaçırdı, yeni kurallar
PM_130'da ekip gerçek şeyler buldu (makas, saat, bomba sayaçları), ama Zeyd'in 2 dakikada bulduklarını kaçırdı. Ayrıca bildiği ~20 sorunu "2 tur doldu" diye bıraktı.

**Kör noktalar:**
- **Dokunma engeli:** Kör izleyici sabit kare görüyor. "Parmak yazıya değiyor, parça kaymıyor" bir karede görünmez.
- **Font:** Kareler küçük, glif hatası seçilmiyor.
- **Çakışma eşiği:** Çakışma kontrolü %10 eşikle çalışıyor ve kutu, mini sahne, Harika yazısı için hiç yok.
- **Toon Blast kıyası:** Ölçü olarak hiç kullanılmadı.

**Yeni kurallar (`docs/ekip/AKIS.md` ve CLAUDE.md'ye işle):**
1. **Tur sınırı:** KRİTİK ve ÖNEMLİ madde **kalmadan teslim yok.** Tur sınırı 2 değil 5. 5. turda hâlâ kalan varsa durumu "BİTMEDİ" yaz, nedenini açıkla. "Kalan" listesi ile teslim yapılmaz.
2. **Dokunma testi (yeni oyuncu testçisi):**
   - Her rehberli adımda testçi, ekranda istenen hamleyi **gerçek oyuncu gibi** yapar: parçanın ortasına basıp istenen yöne iter.
   - Her adımda kaydeder: o noktada en üstteki ve dokunmayı alan nesne ne, hamle oldu mu.
   - Herhangi bir ders öğesi (kutu, mini sahne, el, Harika, görev kutusu) dokunmayı yutuyorsa **KRİTİK**.
3. **Yerleşim denetimi (otomatik, sıfır tolerans):**
   - **Kontrol edilenler:** Her adımda kutu, mini sahne, "Harika!", el ve görev kutusunun dikdörtgenleri.
   - **Çakışmaması gerekenler:** aydınlık parçalar, şerit, hedef parçanın gideceği yol, zincir, kilit/bomba rozetleri, booster çubuğu, HUD sayıları, ekran kenarı.
   - **Kesişme 0 px olmalı.** Eldivenin parçanın üstüne basması tek istisna.
   - Bütün metinler kendi kutusunun içinde, kırpılmadan.
4. **Font testi:**
   - **Glifler:** `Texts.cs`'teki bütün TR ve EN metinler ile bütün ders metinleri, kullanılan font varlığında **eksik ya da yedek fontla çizilen glif** var mı? TMP'nin eksik glif raporu, yedek font kullanımı → KRİTİK.
   - **Görsel kontrol:** "ÇçĞğİıÖöŞşÜü Ücretsiz Değnek Çıkamadı İkisi" satırını 3x'te çiz, kareyi rapora koy. Bütün harfler aynı kalınlık, aynı taban çizgisi ve aynı stilde olmalı.
5. **Toon Blast kıyası:**
   - Eleştirmen (Codex) her ders adımının karesini `docs/qa/pm127/toonblast/`'taki en yakın Toon Blast karesiyle **yan yana** görür.
   - Cevaplayacağı soru: "Bu adım Toon Blast kadar net mi? Değilse fark ne: konum, boyut, okunurluk, neyin aydınlık olduğu?"
   - Her adım için tek satır not düşer.
6. **Kör izleyici:**
   - Kareler 2x çözünürlükte gider.
   - Her karenin yanında dokunma kaydı olur: nereye bastı, ne oldu.
   - Yeni 5. soru: "Hangi yazıyı okuyamadım ya da hangi harf garip?"
7. **Teslim öncesi PM bakışı:**
   - `dersler.png` (her adım + yanında Toon Blast karesi) hazır olunca **önce `docs/art/pm131/ONIZLEME_HAZIR.md` yaz ve dur**. İçinde link ve kısa not olsun.
   - PM bakıp onaylayınca `magaza/`'ya yayınla.
   - PM'in onayı ancak Zeyd'in yapıştırdığı bir mesajla gelir. O gelmeden yayın yapma.

`docs/ZEYDIN_GOZU.md`'ye §0'daki her maddeyi bir satır olarak ekle.

---

## 2. Ders yerleşim kuralları (bütün dersler + 1. bölüm)
Toon Blast'taki gibi: kutu hedefin **yanında** ama asla **üstünde** değil. Hedefi, eli ve yolu hiç kapatmaz.

**Kutu yeri seçimi (sırayla dene, ilk uyan):**
1. HUD ile tahta arasındaki bant.
2. Tahtanın üstündeki **karanlık ve boş** bir alan. Altında aydınlık şey yoksa ve yol geçmiyorsa.
3. Tahtanın altı, booster çubuğunun üstü. Çubukla en az 8 pt boşluk.

Hiçbiri uymuyorsa **ders tahtasını küçült** (tahtanın ölçeği, ders bölümünde %85'e kadar). Böylece üstte ya da altta bant açılır. Kutuyu sıkıştırma.

**Dokunma:**
- Ders öğelerinin hiçbiri dokunmayı almaz (`raycastTarget = false`, oyunun kendi giriş sisteminde de).
- Dokunarak geçme ekranın tamamını dinleyen görünmez bir katmanla yapılır, kutunun kendisiyle değil.
- Hamle adımında dokunma yalnız oyuna gider.

**Mini canlandırma kutusu (zincir, bomba, 1. bölüm, değnek):**
- Yalnız 1. ya da 3. konuma konur, tahtanın üstüne hiç konmaz.
- Gerekirse küçülür (en az 180×110 pt). Yer yoksa tahta küçülür.

**Yazı:**
- Kutuda en fazla 2 satır, en az 17 pt.
- Konunun adı BÜYÜK HARF ve mavi (mevcut).
- Yön ve yer kelimeleri **tek başına** kullanılmaz ("alttaki", "diğerini", "sağdaki"). Neyin kastedildiğini hep el + şerit + ışık gösterir; yazı yalnız ne olacağını söyler.

**"Harika!":**
- Ders içinde ayrı bir uçan yazı olarak değil, **kutunun içinde** 0,8 sn "Harika!" olarak görünür.
- Parçaların ve zincirin üstünde ya da ekran kenarında kırpık bir "Harika!" kalmaz.

**El:**
- Her zaman görünür, hiçbir kutunun altında kalmaz.
- Hedef parçanın ortasından itme yönüne doğru hareket eder.
- Booster çubuğunun içine ya da arasına girmez (duvar 21'deki bulgu).

**Spot ışığı:** Aydınlık alan hedefin **gerçek şekli**. Yuvarlak düğmede yuvarlak, kenarı düğmenin dış çizgisine oturur; köşelerde açık alan kalmaz (makas bulgusu).

---

## 3. Font ve "Ücretsiz" etiketi
1. **Font:**
   - Bütün oyun yazıları için Türkçe harfleri **kendi içinde** bulunduran tek bir font varlığı kullan. Ç, Ğ, İ, Ö, Ş, Ü, ı ve küçük hallerinin hepsi aynı fonttan çizilsin, yedek font olmasın.
   - Mevcut font bu harfleri içermiyorsa:
     - Atlası bu harflerle yeniden üret, ya da
     - Aynı görünüşte Türkçe destekli bir font seç (önce mevcut fontun Latin Extended-A kapsamına bak).
   - Değişiklik görüntüyü değiştirecekse önce/sonra karesini rapora koy.
2. **"Ücretsiz" etiketi:**
   - Yuvarlak booster düğmesinin altında, düğmeye ortalanmış küçük yeşil hap şeklinde.
   - Yazı aynı fontta ve okunur, en az 11 pt.
   - Kare ya da köşeli kutu değil.

---

## 4. Ders senaryoları: değişenler

### 4.1 1. bölüm (rehberli)
1. **Açılış:**
   - Tahta oturunca ekran **hemen karanlık** (%78).
   - Jigo'nun kutusu: "Selam, ben Jigo! Kont arkadaşlarımı bu tabloya hapsetti."
   - 0,6 sn'de kutunun altında nabız gibi atan "dokun" parmağı. Ekrana dokunulunca geçer.
2. **İlk hamle:** Sol alttaki parça aydınlık, el ve şerit görünür. Kutu: "Bu parçayı aşağı kaydır, bir Jiggle'ı kurtar!" Yazıda yer kelimesi yok; parçayı el gösterir.
3. **Takılma dersi (yeni):**
   - Sağ alttaki parça aydınlık, el **sağa** itmeyi gösterir. Kutu: "Bunu sağa kaydırmayı dene."
   - Oyuncu iter, parça takılıp geri sekiyor (mevcut lastik).
   - Aynı anda **takılan çıkıntı ve çarptığı komşu kenar kırmızıyla parlar**: çıkıntının dış çizgisi kalın kırmızı (#E0525A), 0,8 sn, iki kez yanıp söner.
   - Üst bantta mini canlandırma kutusu, gerçek parça resimleriyle, döngü 2,4 sn:
     - Parça sağa kayar, çıkıntısı komşuya çarpar, çıkıntı kırmızı yanar, parça geri döner.
     - Sonra aynı parça aşağı kayıp çıkar.
   - Kutu: "Takıldı! **ÇIKINTI** komşuya çarpıyor." / "Stuck! The **TAB** hits its neighbour." Ekrana dokunulunca geçer.
4. **Doğru yön:** El aşağı itmeyi gösterir. Kutu: "Şimdi **aşağı** kaydır, çıkıntı takılmaz." Oyuncu çıkarır, Harika.
5. Kalan akış mevcut haliyle.

### 4.2 Takılmanın kırmızı gösterimi: bütün bölümlerde
- Kapalı yolda bırakılan her hamlede, hamleyi engelleyen **asıl temas** 0,5 sn kırmızı parlasın:
  - **Çıkıntı takılması:** çıkıntının çizgisi.
  - **Yolda parça var:** engelleyen parçanın yakın kenarı.
  - **Duvar:** duvar şeridi.
  - **Kilit:** kilit rozeti sallanır (mevcut) ve kırmızı halka çıkar.
- Şeridin kırmızısı (PM_127) aynen kalır.
- `&carpma=0` kapalı.

### 4.3 Kilit (3): Zeyd'in akışı
- **K1:** sayı **3**.
- **Gösterme kısmında karartma hiç kalkmaz**, bütün adımlar rehberli:
  1. Açıklama (dokun): "Bu parça **KİLİTLİ**. Kilit açılmadan çıkamaz."
  2. Dene: K1'i it. Sallanır, kırmızı halka. "Kilitli! Sayı **0** olunca açılır."
  3. Rehberli hamle: parça 1 çıkar, 3→2. "Her hamlede sayı **1 azalır**."
  4. Rehberli hamle: parça 2 çıkar, 2→1. "Bir hamle daha!"
  5. Rehberli hamle: parça 3 aydınlık. "**Bunu** çıkarınca kilit açılacak!" Çıkarınca 1→0, kilit açılma animasyonu ve sesi.
  6. Rehberli hamle: K1 aydınlık, el ve şerit. "Kilit açıldı! Şimdi **kurtar**!" Çıkar, Harika.
- **Uygulama:** Karartma kalkar. Görev kutusu: "Şimdi diğer kilidi **sen** aç!" K2: sayı 3–4, yardımsız.
- Gösterme 15 sn'yi aşabilir. Netlik süreden önemli; bu derste sınır 25 sn.

### 4.4 Zincir (7)
- **Yerleşim:**
  - Tahta küçülür ya da yeniden dizilir: mini sahne üst bantta, **hiçbir parçanın üstünde değil**.
  - A, B ve zincir her adımda tam görünür.
  - Kutu alt bantta, booster çubuğuna değmeden.
- **2. adım (dene):** El A'nın üstünde, sağa itmeyi gösterir. Kutu: "Bunu **sağa** kaydırmayı dene."
- **Takılınca:** B'nin önündeki parça (C) ile B'nin teması kırmızı parlar (4.2). Kutu: "Takıldı! Öbür ucu **sıkışık**."
- **3. adım:** C aydınlık, el C'nin üstünde, yön şeritle. Kutu: "Önce **bunun** yolunu aç."
- **4. adım:** "Şimdi ikisi **BİRLİKTE** çıkar!"
- Mini sahnenin yazısı tek satır, kısa: "Bir ucu takılırsa ikisi de kalır."

### 4.5 Bomba (11)
- **Tahta:** ≤ 16 parça (PM sorusu 5).
- **"Soldaki bombanın yolunu aç":** Yer kelimesi kalkar. Hedef ışık ve elle gösterilir, kutu: "Bu bombanın **yolunu aç**."
- **Uygulama kutusu:** "5 hamlen var" belirsizdi. Yerine: "Bu bomba **5 hamle** sonra patlar. Çıkar!" Sayı canlı.
- **Mini sahne (PM sorusu 20):** Döngü 3,0 sn, patlama anı en az 0,8 sn ekranda kalır.

### 4.6 Duvar (21)
- El duvar şeridini örtmesin, sıfır tolerans.
- Uygulamadaki el booster çubuğunun içine girmesin.

### 4.7 Makas (6)
- Zeyd'in "aferin" dediği **PM_126 öncesi onaylı makas dersinin görünüşüne dön**: el, ok, kutu yerleşimi o haliyle.
- Bu görevden yalnız şunlar uygulansın:
  - Yuvarlak spot ışığı (§2).
  - Yeni "Ücretsiz" hapı (§3).
  - Dokunarak geçme.
  - Kesilen çıkıntının eriyerek gitmesi (PM_130 build 2, kör izleyici onu anladı).
- **Cümle (PM sorusu 1):** "Bir parça **çıkıntıya takılıp** çıkamıyorsa, **bağını kes**."
- "Bu EKLEMİ kes!" kutusu eklemlerin üstünde kalmasın (§2).
- Önce ve sonra karesini yan yana koy.

### 4.8 Değnek (25): kaldı, düzelt (PM sorusu 19)
- **İkisi birden:**
  - Değişen çıkıntılar etki sırasında **0,6 sn soluk gölge** olarak kalıp sönsün.
  - "Ne oldu?" adımında üst bantta küçük **önce/sonra** kutusu: aynı bölgenin iki küçük resmi, arada ok.
- "Bu bölgeyi seç." kutusu "Sihirli Değnek!" başlığına, onay eli "Değiştir!" yazısına değmesin (§2).

### 4.9 Çekiç (13)
- Aynı anda tek yazı. Şerit ve el kalsın; balon ya da kutudan yalnız biri.

### 4.10 Saat (18)
- **Donma çubuğu (PM sorusu 8):**
  - Büyüt: süre panelinin altında, panel genişliğinde, ~10 pt yüksek.
  - Bitişte 0,5 sn parlasın + "Süre yeniden akıyor" kutusu.
- Uçan saat ikonu "Süre" yazısını örtmesin.
- **Hata:** Donma bittiği an bir düz itiş yutuluyor. Düzelt, testçi tekrar ölçsün.

### 4.11 Şeridin anlamı (PM sorusu 18)
- Derslerde ve ipucunda önceden çizili şeritte, parçadan kenara doğru **akan hafif bir parıltı** olsun. 0,9 sn döngü, şeridin %30 genişliğinde. Ok çizilmesin.
- Normal oyundaki itiş şeridi aynen kalır.

### 4.12 Diğer PM soruları
- **3:** Yeni kimlikler onaylı.
- **4:** Değnek kısa yol olarak yeter, ama etkisi görünür olmalı (4.8).
- **6:** Kilit cümlesi 4.3'te, bomba cümlesi 4.5'te yeniden yazıldı.
- **9:** "Harika!" kalsın, ama §2'deki gibi kutunun içinde.
- **10:** Üçüncü geri sarmadan sonra uygulama süresi +10 sn.
- **12:** `022_v_level_facts.sql` şimdilik bekler (veri yok).
- **13:** Güçlü şerit ucu her bölümde açık, onaylı.
- **14:** Kazanma ekranında HUD'un görünmesi şimdilik kalsın.
- **21:** Ölçüt bot ve normal oyuncu. Yavaş çekme tarzındaki aşım kabul. Kilitte sınır 25 sn (4.3).
- **GIF'ler:** 10 MB'tan büyük GIF'ler yerelde kalsın, commit'e girmesin. Kanca aynen.

---

## 5. Çıkış onayı
- Mevcut büyük "Bölümden çık?" penceresi kalkar. Yerine **küçük onay kutusu**:
  - Ekran genişliğinin %72'si.
  - Oyunun yeni pencere stili (kazanma ve ayar ekranlarıyla aynı aile), eski altın süslü çerçeve değil.
- **İçerik:**
  - Başlık: "Emin misin?" / "Are you sure?"
  - Tek satır: "Bölüm baştan başlar." / "The level will restart."
  - Yan yana iki düğme: **Hayır** (yeşil, solda, varsayılan) ve **Evet** (mavi, sağda).
- **Davranış:**
  - Arka plan %60 karartma. Kutunun dışına dokunmak = Hayır.
  - Açılış 0,15 sn ölçeklenerek.
- **Tarama:** Oyunda eski pencere stilinde kalan başka ekran var mı (duraklat, bilgi, onay)? Hepsini listele ve rapora yaz. Bu görevde yalnız çıkış onayını değiştir.

## 6. Ana menünün alt gezinme çubuğu
- Çubuğun arka planı ekranın **sol, sağ ve alt kenarına kadar** tamamen kaplasın.
  - iPhone'da ana ekran çizgisinin (safe area) altına da uzansın.
  - Köşelerde, çubuğun altında ya da kenarlarında arka plan resmi görünmesin.
- "Ev" sekmesinin yükselen krem kartı aynen kalabilir. Çubuğun gövdesi düz ve tam genişlikte.
- 390×844 ve 430×932'de (safe area'lı) ekran görüntüsüyle doğrula.

---

## 7. Teslim
- **Önizleme (önce, §1.7):** `docs/art/pm131/dersler.png`, her dersin her adımı, yanında Toon Blast karesi.
  - Sonra `ONIZLEME_HAZIR.md` yaz ve **dur**. İçinde önizleme linki olsun: yerel build ya da `magaza/` dışında ayrı bir önizleme klasörü (`p131/`), `live/` ve `magaza/`'ya dokunmadan.
- **PM onayından sonra:** `magaza/` güncellensin; verify 4/4.
- **`docs/art/pm131/RAPOR.md`:** Kısa. İçinde:
  - Ekip tabloları ve sıfır kalan KRİTİK/ÖNEMLİ (ya da "BİTMEDİ" ve neden).
  - Dokunma testi tablosu, yerleşim denetimi tablosu, font testi karesi.
  - Çıkış onayı ve alt çubuk görüntüleri, eski pencere taraması.
- **Kayıt:** `PROJE_DURUMU`'na tek satır. Commit + push (10 MB üstü GIF'ler hariç).
- **Özet:** Mesajının en altına kısa özet ve oynama linkleri (`&icerik=gomulu` ile): 1, 3, 6, 7, 11, 13, 18, 21, 25.
- **iOS build yok.**
