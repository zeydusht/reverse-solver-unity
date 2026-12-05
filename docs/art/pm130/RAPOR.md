# PM_130 raporu (eski PM_128 + PM_129)

## 1. Kalite ekibi ve kalibrasyon

**Kurulum (Bölüm A):**

| Rol | Dosya | Durum |
|---|---|---|
| Eleştirmen (Codex, salt okunur) | `Tools/ekip/elestir.ps1`, `.claude/agents/elestirmen.md` | çalışıyor; stdin dosyadan, `--sandbox read-only`, zaman sınırlı; her çağrı `docs/tartisma/codex_cagrilar.csv`'ye |
| Yeni oyuncu testçisi (oynatıcı) | `Tools/ekip/yeni_oyuncu.js` | 390×844, 3x, dokunmatik, iPhone ajanı; 4 tarz; şerit olayları (`[qa-ev] strip+/-`), ders adımları, geri sarma, kareler + GIF |
| Kör izleyici | `.claude/agents/yeni-oyuncu.md` | yalnız kareler + tek cümlelik amaç; 5 soru + `KURAL:` satırı |
| Tamamlandı tanımı | `docs/ZEYDIN_GOZU.md` | Zeyd'in bütün geri bildirimleri, madde madde |
| Akış | `docs/ekip/AKIS.md`, CLAUDE.md "Kalite ekibi" | plan → eleştiri → yapım → yeni oyuncu → sonuç eleştirisi → en fazla 2 tur |

**Kalibrasyon (PM_127 üzerinde; ekip Zeyd'in telefonda bulduğu 3 eksikten kaçını bulur?):**

| Tur | Zeyd'in eksiği: şerit düz itişte görünmüyor | Bomba dersi bombayı öğretmiyor | Jigo her bölümde boş övgü | Puan |
|---|---|---|---|---|
| 1 (`PM_127_kalibrasyon1.md`) | bulunmadı (yalnız ölçümün yetersizliği) | **bulundu** | bulunmadı | 1/3 |
| 2 (`PM_127_kalibrasyon2.md`), yönergeler düzeltildikten sonra | **bulundu** | **bulundu** | **bulundu** | 3/3 |

Hedef ≥ 2/3: geçti. **Uyarı:** 2. tur yönergeleri (kör izleyicinin şerit ve bölüm sonu soruları, tester'ın şerit ölçümü) cevabı bilerek düzeltildi; 3/3 kısmen bu yüzden. Ekibin gerçek değeri ilk kez Bölüm B'de, cevabını bilmediğimiz işte ölçülüyor (aşağıda).


## 2. Bölüm B'nin kontrol tabloları

### 2.1 Ders tahtaları (EditMode, `LessonCheck130`; `docs/art/pm130/ders_kontrol.txt`)
Her ders bölümü için bot koşusu: (a) gösterme kısmı rehberle biter, (b) engeli yok sayan bot uygulamada takılır ya da patlar, (c) doğru oynayan bot gösterme ≤ 15 sn, bölüm ≤ 60 sn, (d) uygulamada kaybedince geri sarma aynı başı verir.

| Bölüm | Ders | Gösterme | Bölüm (bot) | Uygulama | Not | a | b | c |
|---|---|---|---|---|---|---|---|---|
| 3 | kilit | 13,5 sn | 27,9 sn | 12 hamle | K1 7, K2 11 (arkasında 10); son hamlede 5 seçeneğin hepsi dersi aynı bitirir | ✓ | ✓ çıkamıyor | ✓ |
| 6 | makas | 7,7 sn | 37,7 sn | 25 hamle | kesilen eklem 2 parçanın yolunu açıyor | ✓ | – | ✓ |
| 7 | zincir | 9,5 sn | 28,7 sn | 16 hamle | 1. çift 6 (açıcı 3); 2. çift: önce 0 | ✓ | ✓ çıkamıyor | ✓ |
| 11 | bomba | 9,6 sn | 37,2 sn | 23 hamle | B1 21, B2 18 (5 hamle) | ✓ | ✓ patlıyor | ✓ |
| 13 | çekiç | 7,7 sn | 25,7 sn | 15 hamle | hedef normalde ≥ 3 hamle; çekiçle 2 parça açılıyor | ✓ | – | ✓ |
| 18 | saat | 6,2 sn | 20,6 sn | 12 hamle | süre 30 sn; yavaş oyuncu (2,6 sn/hamle) donmadan sonra 23,4 sn ister, 28 sn var | ✓ | – | ✓ |
| 21 | duvar | 6,3 sn | 29,1 sn | 19 hamle | 1. duvar 19; 2. duvar: önce 3, sonra 7 | ✓ | ✓ çıkamıyor | ✓ |
| 25 | değnek | 9,2 sn | 28,4 sn | 16 hamle | bölge 3 parçanın yolunu açıyor (değneksiz ≥ 2'şer hamle) | ✓ | – | ✓ |

(d) geri sarma tek kod yolu; EditMode'da bomba uygulamasıyla denendi: patlama → aynı tahta, sayılar, süre ve hamle; kayıt yok; ardından bot kazanıyor. (b) yalnız engel dersleri için anlamlı; booster derslerinde ayrı uygulama yok (PM §2.6). Yeni tahtalar yeni kimlikle, sürüm 1; gömülü kopya (`Resources/Live`) aynısını taşıyor (test).

### 2.2 Dokunarak geçme (§2.1)
| Kontrol | Sonuç |
|---|---|
| Hiçbir ders adımında "Devam" düğmesi yok (9 slot) | ✓ (EditMode) |
| Kapı 0,6 sn; mini canlandırmalı adımda bir tam döngü (2,4 sn) | ✓ (EditMode) |
| 1. bölümün rehberi aynı kapıyla | ✓ (EditMode) |
| Sabırsız oyuncu kutu çıkar çıkmaz iki kez dokunuyor: kapı açılmadan geçen adım | ✓ tur 2: 0 adım (40 koşu; tur 1'deki 2 "erken" testçinin kendi saatiydi, düzeltildi) |

### 2.3 Jigo (§3; EditMode `Pm130Tests`)
| Kontrol | Sonuç |
|---|---|
| 1–10. bölümde balon yok (sayaçlar yine yürür) | ✓ |
| 30 bölüm (11–40), her kural hazır: balon ≤ 10, art arda aynı kural yok; 200 rastgele oyuncuda da (≥ 3 kazanmada bir) | ✓ |
| Veri yokken, < 30 oyuncuda, başka sürümde ya da bozuk dosyada kural 1 ve 5 hiç gelmiyor | ✓ |
| Geri sarılan deneme ilk deneme değil, kayıp da değil (seri kırılır) | ✓ |
| Türkçe ekler (%4'ü, %90'ından …), uzun cümle iki satır, sayı kalın | ✓ |
| `&jigosoz=0` kapalı, `&jigotest=1..6` zorla gösterir | ✓ (`jigo.png`) |

### 2.4 Kazanma ekranı (§4; `docs/art/pm130/kazanma.json`, 12 ve 13)
| Kontrol | Sonuç |
|---|---|
| "Booster açıldı: ÇEKİÇ!" sandık çubuğunun altında | ✓ çubuğun 8 pt altında (12 ve 13) |
| Yazı "Sonraki" düğmesine değmiyor | ✓ "Sonraki"den 9,6 pt uzakta |
| Uçan booster ikonu düğmelerin arkasından geçiyor | ✓ (sıra; 1,5 / 2,1 / 3,4 sn kareleri) |
| Jigo balonu (12) kazanma yazısı ve çubukla çakışmıyor | ✓ (`kazanma/12_jigo*.png`) |

### 2.5 Yol şeridi (§1; tur 2 testçisi, 10 bölüm × 4 tarz, 705 hareket)
| Kontrol | Sonuç |
|---|---|
| Önceden çizili şerit olmayan her harekette şerit çıktı | ✓ 1 hareket hariç: 18'de düz itişte donma bittiği an bir itiş yutuldu (13 hareket, 12 çıkış; **kalan hata**, §3) |
| Bırakınca şerit tam opak ≥ 0,30 sn (şeridin kendi opaklığından) | ✓ en az 304 ms (tarzlara göre 304–316) |
| "Kalma" (parmak kalkışından şeridin sönüşüne) | ort. 295–575 ms, en az 278 ms. Düz itişte parça parmak kalkmadan yola çıkıyor; şeridin kendi bırakılışı daha erken, ölçüt yukarıdaki satır |
| Hızlı fiske: şerit anında tam boy | ✓ doğuş ort. 33–57 ms (yavaş çekmede 170–218 ms: parmak ilk hücreyi geçince) |
| Kapalı yolda kırmızı | ✓ yalnız "dene" adımlarında (705 hareketin 5'i) |
| Tahta dışındaki uç (`Strong`, %45 + 1 pt siyah %15 kenar) | ✓ her bölümde; parlak resimlerde en kötü hücre hesabı `serit_gorunurluk.md` |
| Kör izleyici şeridi gördü mü, anladı mı | 2'de üç karede gördü, **anlamını çıkaramadı** ("çok soluk, kendi başına 'buradan çıkacak' diye anlaşılmıyor") → PM sorusu 18 |

### 2.6 PM_127 §4 kare kontrolü PM_130 derslerinde (PlayMode `Pm127EveryLessonStep`, `adim_kontrol/checks.json`)
Her ders adımı dört kez çizilir (olduğu gibi, kutusuz, karartmasız, elsiz) ve piksel piksel karşılaştırılır. PM_130'un değiştirdiği üç kural kontrole işlendi: şerit tahta dışına taşabilir (§1), oyuncunun kendi hamlesi olan adımda karartma hafif (%35) ya da yok (saatin serbest oyunu, değneğin bölge seçimi).

| Ders | Adım | Geçti | Kalan |
|---|---|---|---|
| zincir (7) | 4 | 4 | – |
| kilit (3) | 6 | 6 | – |
| bomba (11) | 5 | 5 | – |
| duvar (21) | 3 | 2 | **1. adım "dene": el duvarın %11,3'ünü örtüyor** (sınır %10) |
| makas (6) | 4 | 4 | – |
| çekiç (13) | 4 | 4 | – |
| saat (18) | 4 | 4 | – |
| değnek (25) | 5 | 5 | – |
| **Toplam** | **35** | **34** | 1 |

İlk koşuda (25 adım; booster dersleri testin eski akışında takılıyordu) 17 adım kalmıştı: çoğu PM_130'un bilerek değiştirdiği kurallardı (taşan şerit, hafif karartma, saatin süre paneli). Kalanlar kontrolün kendi eksikleriydi: zincirli ikili tek parça (iki uzak hücre), kontrol zinciri parçalar arasında arıyordu; duvar 2'de dokunma işareti kutunun dışında sayılıyordu. İkisi düzeltildi. Gerçek bulgu yalnız duvar 1. Kontrolün "önemli simge" listesi makas kutusunun eklemleri, zincir mini sahnesinin örttüğü üst sıra ve değneğin "Değiştir!" yazısını kapsamıyor; bunları kör izleyici buldu (§3).

### 2.7 Yeni oyuncu testçisi: tur 1 (build 1) → tur 2 (build 2)
| Bölüm | Kazandı | Gösterme sn (tur 1 → 2) | Bölüm sn, en uzun (tur 1 → 2) | Tekrar dene | Not |
|---|---|---|---|---|---|
| 1 rehber | 4/4 → 4/4 | – | 36,2 → 40 | 0 → 0 | |
| 2 şerit | 4/4 → 4/4 | – | 42,7 → 43 | 0 → 0 | |
| 3 kilit | 4/4 → 4/4 | 14–23 → 14,8–22,8 | 55,5 → 55,2 | 0 → 0 | gösterme > 15 sn (3 tarzda) |
| 6 makas | 4/4 → 4/4 | 9–10,4 → 8,6–10,4 | 76,6 → 76,4 | 0 → 0 | yavaş çekmede > 60 sn |
| 7 zincir | 4/4 → 4/4 | 10,3–15 → 10,4–16,8 | 59,1 → 57,8 | 0 → 0 | hızlı fiskede gösterme 16,8 |
| 11 bomba | 4/4 → 4/4 | 9,2–13,6 → 9,4–13,8 | 74,2 → 74,5 | 0 → 0 | yavaş çekmede > 60 sn |
| 13 çekiç | 4/4 → 4/4 | 9,5–11 → 8,5–10 | 54,1 → 50,2 | 0 → 0 | |
| 18 saat | **3/4** → 4/4 | 15,6–18,1 → 15,9–18,2 | **151,3** → 42 | **5** → 0 | tur 1: yavaş oyuncu süreyi bitirdi; build 2: 30 sn + okurken saat durur |
| 21 duvar | 4/4 → 4/4 | 7,2–11,3 → 7,4–11 | 61,7 → 61,4 | 0 → 0 | yavaş çekmede > 60 sn |
| 25 değnek | 4/4 → 4/4 | 11,3–14,7 → 11–12,9 | 56 → 55,5 | 0 → 0 | |

Ölçümler `docs/qa/ekip/PM_130/tur1|tur2/olcum.md`. Bölüm süresi testçinin okuma beklemelerini içerir; yavaş çekme hamle başına ~2,6 sn harcar. Botun (beklemesiz) süreleri §2.1'de, hepsi ≤ 60 sn.

## 3. Ekip ne buldu?

### 3.1 Madde → sonuç
| Kaynak | Bulgu | Sonuç |
|---|---|---|
| Codex plan 1 | Bomba açıklaması patlamayı göstermeden geçilebiliyor | KABUL: mini canlandırmalı adımda kapı bir tam döngü (2,4 sn) → build 1 |
| Codex plan 2 | İki bomba birlikte azalırken sayaçlar karanlıkta | KABUL: o hamlede ikisi yarı, "Gördün mü?"de tam aydınlık → build 1 |
| Codex plan 3 | Şeridin kalması olay zamanından ölçülüyor | KABUL: şeridin kendi opaklığından `strip-hold` → build 2; tur 2'de ≥ 304 ms |
| Codex plan 4 | Kontrast ortalamayla ölçülüyor | KABUL: en kötü hücre; 7/11 bölümde %35 yetmiyor → `Strong` her bölümde (`serit_gorunurluk.md`) |
| Codex plan 5 | Saat dersinde ders duruşu ile donmanın geçişi tanımsız | KABUL: saat kullanılınca ders duruşu biter, donma devralır → build 1 |
| Codex plan 6 | Geri sarma Jigo'nun ilk deneme hesabını bozar | KABUL: geri sarılan deneme ilk deneme ve kayıp sayılmaz (EditMode) |
| Codex plan 7 | 15 sn gösterme sınırı ölçülmüyor | KABUL: testçi gösterme ve bölüm süresini 4 tarzda ölçüyor (§2.7) |
| Kör izleyici tur 1 (6) | Makas **kaldı**: kesilen bağ görünmüyor | build 2: kesilen çıkıntı eriyerek gider, ışık 4 sn kalır → tur 2 **geçti** |
| Kör izleyici tur 1 (13) | "Ücretsiz" etiketi 999'u örtüyor | build 2: ücretsizken rozet gizli → tur 2'de yok |
| Kör izleyici tur 1 (2) + Codex sonuç 1/1 | Şerit tahta dışında "fark edilmesi zor" | build 2: dış uç %40 daha opak + siyah kenar → tur 2 görüldü, **anlamı okunmadı** (kalan, PM 18) |
| Kör izleyici tur 1 (13) | Çekiçten sonraki nabız şeritleri soluk | build 2: %35–55 → tur 2'de söylenmedi |
| Testçi tur 1 (18) + Codex sonuç 1/4 | Yavaş oyuncu saat dersinde 5 kez kaybetti, süre doldu (151 sn) | build 2: süre 30 sn, okurken saat durur, `LessonCheck130`'a yavaş oyuncu kontrolü → tur 2 **4/4 kazandı, 0 tekrar** |
| Codex sonuç 1/2 | Makas ve değnek değişikliği göstermiyor | makas düzeldi (yukarıda); değnek tur 2'de **kaldı** (kalan, PM 19) |
| Codex sonuç 1/3 | Bomba patlaması aktarılmıyor | build 2: kural hep yazılı, "Bölüm biter!" parçanın yerinde → tur 2 kural doğru, patlama yine görülmedi (kalan, PM 20) |
| Codex sonuç 1/5 | Şerit ölçümü 300 ms'yi doğrulamıyor | build 2 `strip-hold` → tur 2 ≥ 304 ms ✓ |
| Codex sonuç 1/6 | Kare seti yardımsız uygulamanın sonunu göstermiyor | testçi seti değişti, tur 2'de yine ortası eksik (kalan, ekibin aracı; bir sonraki görev) |
| Codex sonuç 1/7 | Kutular sayıları ve booster başlığını örtüyor | build 2: kutu adımın sayılarından ve başlıktan kaçar, görev kutusu tahta dışına → tur 2 bomba sayısı ve görev kutusu ✓; kalanlar aşağıda |
| Codex sonuç 1/8 | Saat göstergeleri okunmuyor | RET kısmen (PM 8); tur 2'de donmanın bitişi görüldü ✓; ikonun "Süre"yi örtmesi kalan |
| Codex sonuç 1/9 | Sabırsız oyuncuda 2 erken geçiş | RET: testçinin saati; oyunun kendi kapısıyla tur 2: 0 ✓ |
| Codex sonuç 1/10 | Ders içi "Harika!" bilgi taşımıyor | RET (PM_127'de istendi, PM 9); tur 2'de zincirin üstünde ve kenarda kırpık (kalan) |
| Testçi tur 1 | Kendi hataları: "serbest" adımını açıklama sanma, paralel GIF kodlamasının parmağı basılı tutması, ortak kare kancası, "erken" sayımı, karesiz not | hepsi testçide düzeltildi (`tur1/duzeltmeler.md`) |
| Adım kare kontrolü | Duvar 1 "dene": el duvarın %11,3'ünü örtüyor | **kalan** (sınır %10) |
| Testçi tur 2 (18) | Donma bittiği an bir düz itiş yutuluyor (13 hareket, 12 çıkış) | **kalan hata** |
| Kör izleyici tur 2 (25) | Değnek: "yalnız yazıdan okudum, sonucunu görmedim" | **kaldı** (PM 19) |
| Kör izleyici tur 2 (3, 7, 18) | Gösterme 15 sn'yi aşıyor; yavaş çekmede 6, 11, 21 > 60 sn | **kalan** (PM 21) |
| Kör izleyici tur 2 | Zincir mini sahnesi üst sırayı örtüyor (7 k01–k02) | **kalan** (PM 7) |
| Kör izleyici tur 2 | "Bu EKLEMİ kes!" kutusu eklemlerin üstünde (6 k03); "Bu bölgeyi seç." kutusu "Sihirli Değnek!" şeridine değiyor (25 k03); değnek onay eli "Değiştir!" yazısında (25 k04) | **kalan** |
| Kör izleyici tur 2 | El booster çubuğunun arasında (21 k04); "Harika!" sağ kenarda kırpık (21 k06) ve zincirin üstünde (7 k06/k08) | **kalan** |
| Kör izleyici tur 2 | Saat ikonu süre kutusuna uçarken "Süre"yi örtüyor (18 k03) | **kalan** (kısa an, kasıtlı uçuş) |
| Kör izleyici tur 2 | Çekiçte üç yazı aynı anda (şerit, balon, el; 13 k03) | **kalan** |
| Kör izleyici tur 2 | "Soldaki bombanın yolunu aç" hangi bomba belli değil (11) | **kalan** (PM 6'ya ek) |
| Kör izleyici tur 2 | 1. bölümde "Süpersin! Kalan" yarım | RET: yazı harf harf açılıyor (40 harf/sn), kare açılırken çekilmiş |

### 3.2 Kör izleyicinin cevapları (tur 2; tamamı `docs/qa/ekip/PM_130/tur2/kor_izleyici.md`)
Dört soru: (1) ne öğrendim, (2) nerede ne yapacağımı bilemedim, (3) neyi fark etmedim, (4) üst üste binme. "KURAL" izleyicinin kendi cümlesi.

| Bölüm | (1) KURAL | (2) Bilemedim | (3) Görmedim | (4) Üst üste | Sonuç (tur 1 → 2) |
|---|---|---|---|---|---|
| 1 rehber | "Parçayı hiçbir parçaya çarpmayacak şekilde dışarı kaydırırsan çıkar" | ilk iki karede ne yapacağımı yazmıyor | şerit yalnız rehberli adımlarda | "Süpersin! Kalan" yarım (harf harf açılış) | geçti → geçti |
| 2 şerit | "Yukarı itince çıkıyor, hepsi çıkınca bölüm biter" | hangi parçaya dokunacağım | şerit "çok soluk, anlamı anlaşılmıyor" | şerit çerçevenin üstüne taşıyor (tasarım) | geçti → geçti, şerit bulgusu kalan |
| 3 kilit | "Sayı her hamlede 1 azalır, 0 olunca kilit açılır" | dört kare yazı üstüne yazı | kilitliyken itmenin sonucu | kutu üst satırı örtüyor | geçti → geçti |
| 6 makas | "Bağlantı kesilir, çıkıntı kaybolur, parça kurtulur" | k01–k02 aynı | k08'de şerit yok | kutu eklemlerin üstünde | **kaldı → geçti** |
| 7 zincir | "Birlikte hareket eder; biri tıkalıysa ikisi de kalır" | iki kutu aynı anda | mini şema küçük | şerit ekran kenarına taşıyor | geçti → geçti |
| 11 bomba | "Sayı 0 olmadan çıkarmalıyım (patlar, ama görmedim)" | üç kutu arka arkaya | sayının azaldığı an küçük | "Bölüm biter!" yarı saydam | geçti → geçti |
| 13 çekiç | "Çıkamayan parçayı tek vuruşta kırar" | k01–k02 aynı | şerit mi kayma izi mi | üç yazı üst üste | geçti → geçti |
| 18 saat | "Süreyi 10 sn dondurur, bu sırada parça çıkarmalıyım" | seçmeden başka şey yapamıyorum | yol işareti soluk | ikon "Süre"yi örtüyor | geçti → geçti |
| 21 duvar | "Duvara doğru kaydırılan durur, duvarsız yöne çıkar" | "doğru kaydır" duvara gidiyor (bilerek: "dene") | şerit soluk | çıkan parça duvarın üstüne biniyor (hareket anı) | geçti → geçti |
| 25 değnek | "Çıkıntıları düzleştirir (yalnız yazıdan okudum)" | k01–k02 aynı | **tahtada değişiklik göremedim** | kutu şeridin altını örtüyor | geçti (sınırda) → **kaldı** |

**Özet:** 10 dersin 9'u geçti (tur 1'de 9/10, makas kalmıştı; tur 2'de değnek kaldı, ölçüt sıkı uygulandı).


## 4. PM'e sorular (uygulanmadı; kapsamı ya da Zeyd'in kararını değiştirir)

**Ders içeriği ve akışı**
1. **Makas cümlesi:** PM "Zincirli ya da takılan parçalarda işe yarar" dedi, ama oyunda makas zinciri kesmiyor, yalnız iki parça arasındaki çıkıntılı eklemi kesiyor (`GameSession` / `BoosterControls`). Bu yüzden "Bir parça çıkıntıya **takılınca** kullan." yazıldı. Kör izleyici tur 1'de "takılınca" karesinde takılan bir şey göremedi. Cümle kalsın mı, yoksa "Bir parça **çıkamıyorsa** bağını kes" gibi daha düz bir cümle mi?
2. **Booster dersinden sonra +1:** PM'in istediği gibi verildi. Ders booster'ı ücretsiz kullanıldığı için oyuncunun sayısı 1 artmış oluyor (3 ise 4). Bilgi için.
3. **Ders tahtaları yeni kimlikle:** 6 dışındaki 7 ders bölümünün tahtası değişti (S43→L130K, L126C→L130Z, S46→L130B, S47→L130C, SL018→L130S, L126W→L130D, S13→L130G; hepsi sürüm 1). Eski kimliklerin oyuncu verisi (örn. `v_level_facts` örneğindeki S43 ve L126C) yeni tahtalara geçmez; Jigo'nun kural 1 ve 5'i bu bölümlerde sıfırdan 30 oyuncu bekler. Onay?
4. **Değnek dersi:** seçilen bölge 3 parçanın yolunu açıyor; bu 3 parça değneksiz en az 2'şer hamle istiyor. Yani değnek "zorunlu" değil, "kısa yol". PM "değneksiz zor" dedi; bu yeterli mi?
5. **Bomba dersinde 25 parça:** uygulama 23 hamle, en uzun ders bu (bölüm 37 sn). Kısaltalım mı?
6. **İki cümle:** kör izleyici tur 1'de "Son hamle: kilidi sen aç!" (3) için "ne yapılacağını söylemiyor", bomba dersindeki "5 hamlen var" (11) için "hamle mi süre mi belirsiz" dedi. İkisi de kuralı bozmuyor (iki ders de geçti). Yeniden yazılsın mı?
7. **Zincir dersi:** mini canlandırma kutusu (150 pt) tahtanın üst sırasını örtüyor (7, 1. adım). Düzeltmek kutunun yeniden tasarımını istiyor (yan yana iki küçük kare ya da tahtanın altına).
8. **Saat dersi:** donma çubuğu (100×14 pt, PM_89/90'da onaylandı) küçük. Codex "donma bitti" anının kaçtığını söyledi. Büyütmek görsel yön kararı.
9. **Ders içi "Harika!":** Codex fazla buldu (madde 10). PM_127'de istenmişti. Kalsın mı?
10. **Çok yavaş oyuncu:** uygulamada kaybedince "Tekrar dene" aynı başa döner. Üçüncü geri sarmadan sonra süre biraz uzasın mı?

**Jigo ve veri**
11. **Kural 4 (uzun uğraş)** cihazdaki gerçek kayıpları sayıyor, geri sarmaları saymıyor. Doğru mu?
12. **Veri kaynağı:** PM "`sl_events`'ten" dedi, ama orada bölüm sonucu yok. Görünüm `plays`'ten okuyor (`docs/sql/022`, **uygulanmadı**, Zeyd'in "çalıştır"ını bekliyor). Bugün hiçbir bölümde ≥ 30 oyuncu yok, yani kural 1 ve 5 canlıda henüz hiç çıkmaz.

**Görünüm**
13. **Şerit:** tahta dışındaki uç güçlendirildi (`Strong`), bu bütün bölümlerde açık (yalnız derslerde değil). Doğru mu?
14. **Kazanma ekranı:** HUD ve booster çubuğu kazanma ekranının üst kısmında hâlâ görünüyor (PM_130'dan önce de böyleydi).

**Ekip**
15. **Kalibrasyon aşırı uyumu:** kalibrasyonun 2. turundaki 3/3, cevabı bilinen yönergelerle alındı. Gerçek ölçüt Bölüm B'deki buluşlar (§3).
16. **Testçi aracı:** Playwright yerine doğrudan CDP (Chrome DevTools) kullanıldı. Kurulum gerekmiyor, aynı dokunuşları veriyor.
17. **Yavaş çekmede zaman aşımı:** yavaş tarz 2,6 sn/hamle. Saat dersi bu hızda 30 sn ile yetiyor, başka bir süreli ders gelirse aynı kontrol (`LessonCheck130`) ona da uygulanmalı.

**Tur 2'nin bulgularından (iki tur sınırı doldu, uygulanmadı)**

18. **Şeridin anlamı:** build 2'de tahta dışındaki uç güçlendirildi; kör izleyici şeridi gördü ama "buradan çıkacak" diye okumadı. Sonraki adım görsel yön kararı: uçta küçük bir yön oku, daha sıcak bir renk ya da parçanın şeridin içinden bir an "kayıp gitmesi". Hangisi?
19. **Değnek dersi kaldı (25):** "Ne oldu?" adımında düzleşen çıkıntılar karartmada seçilmiyor; izleyici kuralı yalnız yazıdan okudu. Öneri: eski çıkıntılar bir an soluk gölge olarak kalsın ya da küçük bir önce/sonra kutusu. Hangisi, ya da ikisi de mi?
20. **Bomba patlaması görülmedi (11):** izleyici kuralı doğru söyledi (geçti), ama patlamayı hiç görmedi; mini sahnenin patlama anı kısa, seçilen kare döngünün ortasına düştü. Patlama anı daha uzun tutulsun mu (döngü 2,4 sn → ~3 sn, kapı da uzar)?
21. **Ders uzunluğu:** gösterme 15 sn'yi 3'te (15,9–22,8 sn, 3 tarzda), 7'de (hızlı fiskede 16,8) ve 18'de (4 tarzda 15,9–18,2) aşıyor; bölüm 60 sn'yi yalnız yavaş çekmede 6, 11, 21'de aşıyor (76,4 / 74,5 / 61,4; tarz hamle başına ~2,6 sn harcıyor). Bot sınırların içinde. Hangi oyuncuya göre ölçelim? Kısaltma için: kilitte bir açıklama adımı az, bomba ve makas uygulamasında daha az parça. Çekiçte Codex "neden gerekli" için bir "dene" adımı istiyor; bu, süreyi uzatır.


## 5. Codex çağrıları ve süreleri

`docs/tartisma/codex_cagrilar.csv`:

| Ne | Tür | Süre | Madde | Kare | Token |
|---|---|---|---|---|---|
| PM_127 kalibrasyon 1 | sonuç | 119 sn | 10 | 40 | 98,6 bin |
| PM_127 kalibrasyon 2 | sonuç | 126 sn | 10 | 40 | 99,1 bin |
| PM_130 plan | plan | 85 sn | 7 | 0 | 27,4 bin |
| PM_130 sonuç 1 | sonuç | 126 sn | 10 | 10 | 81,1 bin |
| PM_130 sonuç 2 | sonuç | 172 sn | 10 | 10 | 83,7 bin |
| **Toplam (PM_130 için 3, kalibrasyonla 5 çağrı)** | | **628 sn (~10,5 dk)** | 47 | 100 | **389,8 bin** |

Her maddeye `KABUL`/`RET` cevabı ilgili dosyada: `docs/tartisma/PM_130_plan.md` (7/7 KABUL), `PM_130_sonuc1.md` (7 KABUL, 3 RET), `PM_130_sonuc2.md` (tur sınırı doldu; 6 KABUL, 4 KISMEN, hepsi rapora). Codex hiç çökmedi; hepsi `--sandbox read-only`, `timeout 1800`, stdin dosyadan.


## 6. Değişen dosyalar

**Ekip (Bölüm A):** `Tools/ekip/` (`elestir.ps1`, `yeni_oyuncu.js`, `kareler_sec.js`, `ozet_pano.py`, `dersler_pano.py`, `kazanma_kareler.js`, `serit_gorunurluk.py`, `jigo_pano.py`), `.claude/agents/elestirmen.md`, `.claude/agents/yeni-oyuncu.md`, `docs/ZEYDIN_GOZU.md`, `docs/ekip/` (`AKIS.md`, `KOR_IZLEYICI_ISTEM.md`, `kalibrasyon/`), CLAUDE.md "Kalite ekibi" kuralı, `docs/tartisma/` (kalibrasyon 1–2, plan, sonuç eleştirileri, `codex_cagrilar.csv`).

**Core:** `Session/LessonCheck130.cs` (ders tahtası kontrolü, yavaş oyuncu hesabı), `Session/LessonPick.cs` (dersin hedef parçaları), `Session/JigoRules.cs` (6 kural, sayaçlar), `Live/LevelFacts.cs` (gerçek oyuncu verisi), `Session/GameSession.cs` + `GameEvent.cs` + `Rules/Board.cs` (uygulamanın geri sarması: `MarkNow`/`Rewind`, `Rewound` olayı, `Board.CopyFrom`), `GameSession.RegionWand.cs` (değnek dersinde normal kural: bölge parça açmalı; bölgenin kaç parça açacağı).

**Oyun (Presentation):** `GameRoot.Lesson130.cs` (dokunarak geçme, uygulama ve geri sarma, saat dersi, görev kutusu), `GameRoot.Jigo130.cs`, `GameRoot.Qa130.cs` (testçinin `[qa]` durumu), `Board/Lesson130.cs` (dokunma parmağı, bomba mini sahnesi, görev kutusu), `Board/PathStrip127.cs` (şeridin tahta dışındaki ucu, nabız), `Board/BoardView.cs` (makas ve değnekte eriyen çıkıntı), `Board/TutorialSpotlight.cs` (kutu önemli simgelerden ve booster başlığından uzak), `GameRoot.Lesson127.cs`, `GameRoot.Guide82.cs` (1. bölüm aynı kapı), `GameRoot.Win21.cs` + `Ui/P21WinView.cs` (Jigo balonu, booster yazısı ve ikon uçuşu), `GameRoot.Live81.cs` (`&icerik=gomulu`), `Ui/BoosterBar54.cs` ("Ücretsiz" iken rozet gizli), `Ui/P21BoosterView.cs`, `Ui/Texts.cs`, `TutorialScript.cs` + `Resources/tutorial.json` (yeni adımlar), `Board/Lesson127.cs`, `Board/HintCue84.cs` (ipucu her zaman nabız şeridi), `Board/P21TutorialView.cs` (1. bölümün kutu alanı), `Draw/TextView.cs` (iki satırlık balonun yüksekliği), `Ui/Hud54.cs` (saat dersinde süre panelinin aydınlık alanı); `Ui/JigoSay127.cs` silindi (yerini `JigoRules` aldı).

**İçerik:** `Levels/sl100.json` ve gömülü kopya `Resources/Live/levels.json` + `manifest.json` (yeni ders tahtaları, yeni kimlik ve sürüm 1: 3 L130K, 7 L130Z, 11 L130B, 13 L130C, 18 L130S, 21 L130D, 25 L130G; makas 6 Zeyd'in onayladığı SL006 olarak kaldı), `Editor/LessonSlots130.cs`, `Tools/pm130_ders_tahtalari.py`.

**Veri:** `docs/sql/022_v_level_facts.sql` (**uygulanmadı**), `Tools/veri/level_facts.js`.

**Testler:** `EditMode/Pm130Tests.cs` (yeni), `Pm124Tests`, `Pm126Tests`, `Pm127Tests`, `Pm127StripTests`, `TutorialScriptTests` (yeni akışa göre), `PlayMode/Pm127LessonTests.cs` (PM_127 §4 kare kontrolü PM_130 derslerinde).

**GIF'ler commit'te yok:** 9 ders GIF'i (390×844, dersin başından sonuna, 13–24 MB) `docs/art/pm130/` altında yerelde duruyor. Pre-commit kancası 10 MB üstü dosyayı Zeyd'in onayı olmadan almıyor. Ortak palet ve değişmeyen pikseli saydam yapan kodlama denendi, 10 MB'ın altına inmedi (16 MB). Sığdırmak için kare düşürmek ya da bölmek gerekiyor. Zeyd'e soruldu: kanca izni ya da yerelde kalsın.

**Bu turda (build 3):** `GameRoot.Lesson130.cs`'e iki salt okunur test erişimcisi (`BombMiniRect130`, `BoosterTitle130`; oyunu değiştirmez) ve `Pm127LessonTests` kare kontrolünün PM_130'a uyarlanması. Yayınlanan `magaza/` bu build.

**`v_level_facts` örneği** (`level_facts_ornek.json`; bugünkü `plays`, 36 satır, publishable anahtarla okundu; hiçbir bölümde 30 oyuncu yok, bu yüzden Jigo'nun 1. ve 5. kuralı susuyor):

```json
{"format": 1, "source": "plays (publishable key, 36 rows)", "min_players": 30,
 "levels": {"L126C": {"v": 1, "players": 1, "first": 1, "first_win": 1, "p10": 12, "p50": 12},
            "S41":   {"v": 1, "players": 1, "first": 1, "first_win": 0, "p10": 7,  "p50": 7}, "...": "..."}}
```
