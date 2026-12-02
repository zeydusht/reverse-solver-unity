# PM_127 raporu: Öğretim dili v2 + zincir dersi baştan

Dal `magaza-1.0`. iOS build yok. Web `magaza/` güncellendi. Adım görselleri `dersler_adim_adim.png`'de (her satırın sağında Toon Blast'ın benzer karesi). GIF'ler `zincir_ders.gif` (13,8 sn) ve `duvar_ders.gif` (9,7 sn); ikisi de 390×844, editörde gerçek dokunuşlarla (fare) baştan sona çekildi.

## Ne değişti

**Ortak dil (bütün dersler, 1. bölüm dahil)**
- **Karartma:** %78 siyah. Ekranın tamamını kaplıyor: HUD ve alt çubuk dahil. Alt çubuk artık gizlenmiyor, karanlıkta kalıyor.
- **Aydınlatma:** Yalnız öğretilen parçalar, kendi şekilleriyle karanlığın üstüne çıkıyor (zinciri, kilidi, bombası dahil). Dikdörtgen ışık, yol ışığı ve tahtanın dışına taşan ışık yok. Kenarda 2–3 pt altın parıltı var.
  - "Yarı aydınlık" (zincirde A, bombada 2. adımdaki bomba): üstüne %50 koyu yama konuyor.
- **El:** Onaylı eldiven, ~0,8 parça boyunda. Kaydırma adımında bir parça boyu kayıp geri geliyor (1,2 sn).
  - Kilit rozetinden, bomba sayısından, zincir halkasından ve duvardan kaçınıyor. Duvar dersinde kayma, duvara değmeyecek kadar kısalıyor.
  - Sağ kenara yakın parçada aynalanıyor, ekrandan taşmıyor.
- **Ok:** Yalnız booster yuvasında. Yuvanın 10 pt üstünde duruyor, hafif yaylanıyor; yuvada "Ücretsiz" etiketi var. Tahtanın içinde hiçbir adımda ok yok (1. bölümdeki kurdele ok da kalktı).
- **Ders kutusu:** Krem #F6EBD3, kalın lacivert kenar #1F3F8F, içte ince altın çizgi, gölge. Lacivert yazı; konunun adı BÜYÜK HARF ve kraliyet mavisi. Ekran genişliğinin en fazla %86'sı.
  - Aydınlık alanın 14 pt üstünde ya da altında duruyor. Aydınlık parçalarla ve elle hiç kesişmiyor (aşağıda §4 tablosu).
- **Devam:** Oyunun yeşil düğmesi, kutunun altına yarı taşıyor. Yalnız açıklama adımında var; başka yere dokunulursa kutu sallanıyor.
- **Övgü:** "Harika!" aydınlık parçaların üstünde 0,8 sn görünüyor; küçük kıvılcım ve tık sesiyle.
- **Zamanlama:**
  - Ders, tahta oturduktan 0,3 sn sonra başlıyor (dalış bitince; doğrudan açılışta dağıtımdan sonra).
  - "Gördün mü?" ve "Duvar durdurdu!" adımları 1,2 sn sonra kendiliğinden geçiyor.
  - Takılma adımı 1,2 sn sonra sıradaki adıma geçiyor.

**Ders senaryoları (§3)**

| Ders | Adımlar |
|---|---|
| Zincir (7) | 1 Tanıtım + Devam (mini sahne 1) · 2 "Bunu kaydırmayı dene" → takılır · 3 "Çıkamadı! Önce alttakinin YOLUNU AÇ" (B + C aydınlık, A yarı; mini sahne 2) → Harika · 4 "Şimdi ikisi BİRLİKTE çıkar!" → Harika, karartma kalkar |
| Kilit (3) | 1 "KİLİTLİ parça…" (kilit + serbest parça, el serbest parçada) · 2 "Gördün mü? N hamle kaldı" (1,2 sn) · kilit açılınca "Kilit açıldı!" (mevcut) |
| Bomba (11) | 1 "BOMBA! … Sıfır olmadan çıkar!" + Devam · 2 "Bir parça kaydır, SAYIYI izle" (bombanın yolunu açan parça seçiliyor, bomba yarı aydınlık) · 3 "Sayı azaldı. Şimdi BOMBAYI çıkar!" → "Bomba söndü!" (mevcut) |
| Duvar (21) | 1 "Bu parçayı DUVARA doğru kaydır" → takılır · 2 "DUVAR durdurdu! Duvarlı kenardan çıkış yok." (1,2 sn) · 3 "Başka yönden çıkar." → Harika |
| Makas (6) | "MAKASI seç!" (yuva + ok + Ücretsiz). Seçimden sonrası Zeyd'in onayladığı akışın aynısı. |
| Çekiç (13) | 1 "ÇEKİCİ seç!" · 2 seçince hedef parça aydınlık + el: "Bir parçaya vur, KIRILSIN!" · sonuçta Harika |
| Saat (18) | "SAAT süreyi 10 sn dondurur!" (yuva + ok + Ücretsiz) → Harika |
| Değnek (25) | "DEĞNEK bir bölgenin bağlantılarını değiştirir!" (yuva + ok + Ücretsiz); seçimden sonrası oyunun bölge seçimi (makastaki gibi) |
| 1. bölüm | Akış aynı. Jigo kutusu yeni kutu stilinde ve aydınlık parçanın hemen üstünde. Karartma %78, yalnız parça aydınlık, yeni el, tahtada ok yok. |

**Zincir bölümü (7) yeniden üretildi:** `L126C` sürüm 2, 4×4, 15 parça.
- **Yerleşim:** A (3,2) sağ kenarda, yalnız sağa açık. B (2,3) altta; sağ yolunu tek parça C (3,3) kapatıyor. C serbest çıkıyor; C çıkınca çift sağa çıkıyor.
- Üçü de alt yarıda olduğu için ders kutusu üstte rahat sığıyor.
- **Sayılar:** Başta 5 serbest parça var, ders bittikten sonra 4. GreedySolver çözüyor.

**Mini canlandırma kutusu:** Üst ortada 240×150, ders kutusu stilinde. İçinde gerçek parça resimleri ve gerçek zincir var (çift, sahne için iki ayrı parça olarak çiziliyor). Döngü 2,4 sn.
- **Sahne 1:** A %40 kayıyor, zincir geriliyor, A lastik gibi geri dönüyor; bu sırada B, C'ye dayanıp titriyor.
- **Sahne 2:** C kayıp çıkıyor, ardından A ile B birlikte çıkıyor.
- Altındaki tek satır yazı kutunun içinde.

## Metin notları (PM'in onayına)
- Zincir 2. adım: Spec'teki "A'yı kaydırmayı dene" yerine **"Bunu kaydırmayı dene."** yazdım. Oyuncu "A"yı bilmiyor; İngilizcesi zaten "Try sliding this one."
- Bomba 2. adım: Spec bu adımın kutusuna "Sayı azaldı…" diyor, ama bu cümle hamleden sonra anlam kazanıyor. Bu yüzden:
  - 2. adım: "Bir parça kaydır, **SAYIYI** izle."
  - 3. adım: "Sayı azaldı. Şimdi **BOMBAYI** çıkar!"
- Çekiç: "ÇEKİÇ'i" yazım hatası olacağı için **"ÇEKİCİ seç!"** yazdım.

## §4 Otomatik kontroller (editör, 390×844 nokta, 3x = 1170×2532 piksel)

Her adımın karesi dört kez çizildi: olduğu gibi, kutusuz, kutusuz ve karartmasız, kutusuz ve elsiz. El, kaymanın başında ve sonunda ayrı ayrı ölçüldü.

**Ölçütler:**
- **Taşma:** Tahtanın dışındaki aydınlık piksel sayısı. Dersin kendi kutusu, sahnesi ve yuvası sayılmıyor.
- **Başka parça:** Tahtanın içinde, adımın parçaları dışında kalan aydınlık piksel sayısı.
- **Kapatma:** El ya da okun önemli simgeyi örttüğü en büyük pay.
- **Kesişme:** Kutu ile el ya da aydınlık parça arasında.
- **Karartma:** Karanlık alanın parlaklığının karartmasız hâline oranı.

Test `Pm127LessonTests.Pm127EveryLessonStep` (PlayMode, Perf kategorisi); sonuçlar `checks.json`'da.

| Ders | Adım | Tür | Taşma px | Başka parça px | Kapatma | Kutu ∩ el/parça | Karartma | Sonuç |
|---|---|---|---|---|---|---|---|---|
| zincir | 1 | açıklama + Devam | 0 | 0 | 0,0 % | yok | 22 % | geçti |
| zincir | 2 | dene (takılır) | 0 | 0 | 0,0 % | yok | 22 % | geçti |
| zincir | 3 | önce yolu aç | 0 | 0 | 0,0 % | yok | 22 % | geçti |
| zincir | 4 | birlikte çıkış | 0 | 0 | 0,0 % | yok | 22 % | geçti |
| kilit | 1 | göster ve oynat | 0 | 0 | 0,0 % | yok | 22 % | geçti |
| kilit | 2 | gördün mü (1,2 sn) | 0 | 0 | 0,0 % | yok | 22 % | geçti |
| bomba | 1 | açıklama + Devam | 0 | 0 | 0,0 % | yok | 22 % | geçti |
| bomba | 2 | bir parça oynat | 0 | 0 | 0,0 % | yok | 22 % | geçti |
| bomba | 3 | bombayı çıkar | 0 | 0 | 0,0 % | yok | 22 % | geçti |
| duvar | 1 | duvara dene | 0 | 0 | 0,9 % | yok | 22 % | geçti |
| duvar | 2 | neden (1,2 sn) | 0 | 0 | 0,0 % | yok | 22 % | geçti |
| duvar | 3 | başka yönden | 0 | 0 | 0,0 % | yok | 22 % | geçti |
| makas | 1 | yuvayı seç | 0 | 0 | 0,0 % | yok | 22 % | geçti |
| çekiç | 1 | yuvayı seç | 0 | 0 | 0,0 % | yok | 22 % | geçti |
| çekiç | 2 | hedef + el | 0 | 0 | 0,0 % | yok | 22 % | geçti |
| saat | 1 | yuvayı seç | 0 | 0 | 0,0 % | yok | 22 % | geçti |
| değnek | 1 | yuvayı seç | 0 | 0 | 0,0 % | yok | 22 % | geçti |

**Kontrollerin kendisi nasıl düzeltti:**
- **Duvar 1. adım:** İlk koşuda el, kayarken duvar şeridinin %10,3'ünü örtüyordu ve kontrol kaldı. Kayma kısaldı; şimdi %0,9.
- **Zincir 3. adım:** Kutu elin yolunu kesiyordu (1 820 px). Mini sahnenin yazısı kutunun içine alındı; kutu artık aydınlık alanın üstüne sığıyor.
- **Sağ kenar:** El ekranın sağ kenarından taşıyordu; o kenarda aynalanıyor.

## Doğrulama
- EditMode: 919 test, 917 geçti, 2 atlandı. Yeni `Pm127Tests`: zincir bölümünün kuralları, bomba dersinin hamlesi, adım ve Devam sınırları, kutu ve el yerleşimi, tahtada ok olmaması.
- PlayMode: `Pm127EveryLessonStep` 17/17 adım geçti. `GuidedLevelOneWalksTheSevenSteps` (1. bölüm) geçti; bu test artık tahtada ok olmadığını ve kutunun parçanın üstünde durduğunu da denetliyor.
- Web: `verify_build.js` yerel `magaza/` kopyası 4/4, canlı `magaza/` 4/4 (gh-pages `76647ddb`). Web build'inde zincir dersinin ilk adımı ekran görüntüsüyle de kontrol edildi (WebGL'de parıltı, mini sahne ve kutu çiziliyor).

**Doğrulanmayanlar:**
- iPhone Safari'de denenmedi (iOS build yok).
- `live/` henüz eski 7. bölümü veriyor. `magaza/` canlı içerik okuduğu için yeni zincir dizilişi orada ancak `live/` yayınlanınca görünür; ders adımları her iki dizilişte de çalışıyor. Yayın Zeyd'in iznine bağlı.

## Değişen dosyalar
- **Yeni:** `Presentation/Board/Lesson127.cs` (dil sabitleri, ders kutusu, el, övgü, zincir mini sahnesi) · `Presentation/GameRoot.Lesson127.cs` (adım planı, 0,3 sn bekleme, Devam ve süreli adımlar, çekiç hedefi) · `Tests/EditMode/Pm127Tests.cs` · `Tests/PlayMode/Pm127LessonTests.cs`
- **Görünüm:** `Board/TutorialSpotlight.cs` (v2: `Lesson`, `PlaceBox`, `ChooseTip`) · `Board/BoardView.cs` (`Light127`: parçalar ve duvarlar karanlığın üstünde) · `Board/PieceView.cs` ve `Shaders/Piece.shader` (`_Halo`: altın parıltı) · `Board/ChainRope.cs` (`Follow`) · `Board/GuideSpot83.cs` ve `Board/P21TutorialView.cs` (1. bölüm) · `GameRoot.Guide82.cs`
- **Akış:** `GameRoot.cs` · `GameRoot.Boosters21.cs` · `TutorialScript.cs` (yeni alanlar: `isik`, `yari`, `mini`, `sure`, `devam`, `ovgu`; `LessonFreeForBomb`) · `Resources/tutorial.json` · `Ui/Texts.cs`
- **Veri:** `Core/Model/LevelData.cs` (`SplitForScene`) · `Editor/LessonSlots126.cs` (`MakeChain127`) · `Levels/sl100.json` (L126C v2) · `Assets/Resources/Live` (gömülü yedek)
- **Testler:** `Pm124Tests`, `Pm126Tests`, `TutorialScriptTests`, `OpeningFlowTests` güncellendi (eski halka ve ok yerine PM_127 kuralları).
