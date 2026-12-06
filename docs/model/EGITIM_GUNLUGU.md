# Eğitim günlüğü: Model v3 (27 Kasım 2026, 00:30–06:00)

Kısa sürüm: pt1 oyuncularının 29.989 hamlesinden "insan hangi parçayı seçer" modeli öğrenildi. Bu modelle oynayan botlar, hiç görmedikleri bölümlerin zorluk sırasını 0,85 korelasyonla tuttu. Excel'e girecek zorluk formülü kuruldu. Ödül-ceza fonksiyonuyla bölüm üretildi. İlk ödül kandırıldı, düzeltildi. Üretici tek tarife çöktü, ada modeliyle çeşitlendirildi.

## 0. Veri
- **pt1:** 54 oyuncu, 40 bölüm (`redesign`, p20), 1.308 deneme.
- **Eğitim dışı tutulanlar:**
  - booster kullanılan 83 deneme (tahtayı değiştiriyor);
  - motorda birebir yeniden oynatılamayan 59 deneme;
  - çıkış (quit) denemeleri, kazanma modelinden.
- **Hamle verisi:** `docs/analiz/v2/replay_pt1_steps.csv` (PM_69'un Unity replay'i). Her çıkış yeni Python motorunda yeniden oynatıldı. 20 denemede eşleşme bir noktada koptu; o denemelerin kalanı atıldı. Geriye 29.989 karar kaldı.

## 1. Motor: Unity kurallarının Python kopyası
- **Kurallar:** `TravelRule` (engel kümeleri) + `GameSession` sırası: çıkış → kilit sayaçları → supap → fitiller → kazanma.
- **Doğrulama:**
  - 40 pt1 bölümünde ilk adımdaki açık parça sayısı Unity replay'iyle 40/40 aynı.
  - Kayıtlı çözümler 199/220 bölümde kazandı. Kalan 21'de bölüm dosyasındaki çözüm alanı oyunla uyuşmuyor (ör. SL010'da kilit sayacını yok sayıyor, Z24 ve Z21'de güncel değil). Motor hatası değil.
- **Bomba payı:**
  - İlk deneme (açgözlü kazı) duvarlı bölümlerde çok yanlış çıktı: −46'ya kadar.
  - İkinci deneme (dal-sınır) bütçeyi aştı.
  - Üçüncü deneme (ışın araması) Unity'nin `slack_true` değeriyle ortalama 0,5 farkta. Kalan fark kilit bekleme kuralından.

## 2. Seçim beyni (oyuncu modeli)
- Her karar anında her açık parça için 12 özellik. Softmax ile olasılık.
- **Sınav:** bölümlere göre 5 kat. Sınav bölümleri eğitimde yok.

| Model | Sınav kaybı | İsabet |
|---|---|---|
| Rastgele | 1,314 | %34 |
| Doğrusal (12) | 0,731 | %71,7 |
| Doğrusal + deneyim (17) | 0,714 | |
| Sinir ağı, dropout yok | 0,825 | %69,8 |
| Sinir ağı + dropout + ağırlık cezası + erken durdurma | **0,696** | %73,4 |

**Öğrenilen davranış:**
- **Yerellik en güçlü etki:** önceki parçanın yanındaki parçaya +10,6.
- Etrafı dolu görünen parçaya −4,6.
- Kapı açan parçaya +1,3.
- **Deneyim etkisi veride görünüyor:**
  - Bombalı parçaya ağırlık, ilk bomba bölümlerinde eksi. 40. bölüme gelince artı: −5,6 + 8,3 × deneyim.
  - Bombanın kazı yoluna ilgi deneyimle artıyor (+1,5).
  - Yerellik azalıyor (−3,6): deneyimli oyuncu tahtaya daha geniş bakıyor.
  - Aynı bölümü tekrar denerken bomba aciliyetine ilgi artıyor (+0,7 × ln(deneme)). Ezber budur.

## 3. Süre modeli
- `log(ms/çıkış)`: açık parça çok → hızlı; ilerledikçe hızlanıyor; bomba baskısı → yavaş.
- Adım içi yayılım 0,74, oyuncular arası hız farkı 0,23 (log ölçeği).
- **Bölüm düzeyinde (kazananlar):**
  - her kilit çıkış başına süreye +%14,5 ekliyor;
  - zincir +%2,7;
  - duvar etkisiz (dar anlar zaten ölçülüyor);
  - dar an payı 0,25 artınca +%22.
- Bölüm dışarıda sınavda göreli hata %20.

## 4. Simülatör sınavı (bütün zincir, görülmemiş bölümler)
- Seçim beyni ve kalibrasyon (2 sayı) yalnız eğitim bölümleriyle kuruldu.

| | Hata (puan) | Korelasyon |
|---|---|---|
| Hep ortalama | 30,6 | — |
| Basit formül (3 özellik, iç içe sınav) | 16,6 | |
| Simülatör, ham | 15,3–15,9 | 0,82–0,84 |
| Simülatör, kalibre | **14,9** | 0,84 |
| Formül + simülatör ortalaması | 14,7–14,9 | |
| Eski model v2, eğitim içi (iyimser) | 14,4 | |
| Şans payı tabanı | 7,9 | |

**En çok yanıldığı bölümler:**
- **S31:** gerçek %86, sim %27. **S10:** %100'e %72. **S17:** %100'e %78.
- Ortak nokta: bombalı ve geç slot. Botlar insanların 30. bölümden sonra bombayı ne kadar iyi takip ettiğini hâlâ az tahmin ediyor. Deneyim etkisi bunu kısmen düzeltti, tamamen değil.
- Botlar ölüm yerini doğru buluyor: "ezber" yoğunluğu S35'te 1,0, S28'de 0,97.

## 5. Excel formülü (overfitting dersi)
- **Özellik sayısı:**
  - 3 özellik: sınav 17,5.
  - 12 özellik: 20,9.
  - 17 özellik: 25,2.
  - 91 özellik: eğitim 5,8, sınav 35,9 (ezber).
- **İç içe sınav:**
  - basit (3) 16,6;
  - engelli (6) 17,5;
  - detaylı, ikili etkiler (9) 18,3.
  - **Excel'deki önerilen formül basit olan.**
- **Detaylı formülde ilginç iki şey:**
  - Bomba × zincir ikilisi kazanmayı belirgin düşürüyor (−1,78).
  - Kilit kazanmayı artırıyor gibi görünüyor (+0,87). Bu nedensellik değil, karıştırıcı etki: pt1'de kilitli bölümlerin süresi bol, çeldiricisi azdı.

## 6. Üretici ve ödül-ceza
- Arama: evrimsel. Nüfus 20–24, 14–20 nesil, aday başına 60 bot oyunu.
- Hedef: ilk deneme %40.

**Deneme 1 (ödül v1, terimler toplanıyor):**
- **Ödül kandırıldı.** Çeşitlilik cezalı koşuda en iyi 8 bölümün kazanma oranı %61–96. Üretici zorluğu bırakıp kolay bölümde "son saniye" ve "aha" puanı topladı.
- **Şanslı kazanan.** En iyi aday 60 oyunda 4,35, 300 oyunda 1,36.

**Düzeltme (ödül v3):**
- Keyif terimleri hedef zorlukla çarpılıyor (hedef bir kapı).
- Elitler her nesil yeniden ölçülüyor.

**Deneme 2 (v3, tek nüfus):**
- Hedef tuttu: %35–42. 60 ve 300 oyun puanları artık uyuşuyor (4,38 / 4,40).
- **Ama erken yakınsama:** 8 adayın 8'i aynı tahta (S08), iki bomba hep 4. satırda (30 ve 28 fitil). Resim: `out/cokus_A.png`.
- Zeyd'in "hep ortaya 3 bomba" gözleminin tıpkısı: tek iyi tarif her yere kopyalandı.

**Deneme 2B (v3 + benzerlik cezası):** çeşitlilik 0,98 → 1,42, ama yine tek tahta ve keyif puanları düştü.

**Deneme 3 (v3 + ada modeli, 6 ada):** 6 ayrı ada (her tahta kendi nüfusunda), 18 nesil. 6 bölümün 6'sı farklı tahtada ve hepsi hedefte: kazanma %38–44. Çeşitlilik 2,29 (tek nüfusta 0,98). Bedeli: ortalama ödül 3,15; tek nüfusun en iyisi 4,4'tü. Resim: `out/denemeler.png`. İki uyarı:
  - GEN04'te oyun başına 11,5 "aha" anı çıktı. Bu büyük ihtimalle aha teriminin kandırılması: tahta sürekli tek seçenekli bir koridor. Ödül v4'te art arda tek seçenekli adımlar sınırlanmalı.
  - GEN01'de ezber yoğunluğu 0,99: ölümler hep aynı hamlede.
  Yani ödül-ceza tasarımı hiç bitmeyen bir döngü: her düzeltme yeni bir açık gösteriyor. Son karar senin oynayıp bakman.

## 7. Sınırlar (dürüst)
- Bütün öğrenme tek bir test grubundan: pt1, çoğu arkadaş, 54 kişi. Soft launch oyuncuları farklı olabilir. **sl1 verisi gelince her şey yeniden eğitilmeli** (`build_dataset.py`'den başlayarak).
- Keyif ödülü doğrudan ölçülmedi; vekil ölçüler kullanıldı (yakın kaçış, aha, erken ölüm, ezber). Supabase'te yalnız 22 başparmak cevabı var. Ödül ağırlıkları bizim varsayımımız; sl1'deki "devam etti mi" verisiyle ayarlanmalı (GELISIM_PLANI b4).
- Simülatör booster kullanmıyor ve aynı bölümü tekrar denemeyi yalnız seçim beyninde (aciliyet × tekrar) taşıyor.
- Üretici yalnız engel yerleşimi, sayaçlar, duvarlar, süre ve tırnakları değiştiriyor. Yeni tahta şekli üretmiyor.

## 8. Dosyalar
- **Kod:** `Tools/model/` (README'de sırası).
- **Çıktılar:** `Tools/model/out/`
  - `policy_aug_final.json`: seçim beyni;
  - `time_params.json`: süre modeli;
  - `formula_models.json`: Excel formülleri;
  - `sim_cv_levels.csv`, `sl100_predictions.csv`;
  - `gen_runs_v1.json`, `gen_runs_v3.json`, `gen_islands.json`;
  - resimler.
- **Excel:** `docs/model/RS_Zorluk_Modeli.xlsx`
- **Deneme bölümleri:** `docs/model/denemeler/gen1.json` (oyunda değil)

## 9. Model v4 gecesi (28 Kasım 2026, 03:00–05:00)

Kısa sürüm: v3'ü yenmeye çalışan üç fikir denendi; pt1 verisiyle hiçbiri v3'ten anlamlı iyi çıkmadı. Bunun yerine modelin belirsizliği dürüstçe ölçüldü, eski ön-kayıtlar gerçekle sınandı, soft launch'ın 100 bölümü için kilitlenecek tahmin paketi, zorluk ölçer ve ayar önerileri hazırlandı.

### 9.1 Eski ön-kayıtların gerçek sınavı (pt1, 38–40 bölüm, ~600 ilk deneme)
| Kayıt | Rolü | Hata (puan) | Korelasyon | Aralık kapsaması | Kayma |
|---|---|---|---|---|---|
| v0 (31 Ekim) | birincil | 20,9 | 0,76 | %26 | +10,5 (kolay sandı) |
| v0.1 (2 Kasım) | pt1 birincil | 20,1 | 0,77 | %28 | +9,8 |
| v1 (botlar, 1 Kasım) | ikincil ("fazla kötümser") | **15,0** | 0,84 | %32 | −3,5 |
| Hep ortalama | | 31,4 | | | |
- Birincil diye seçilen formül modeli, ikincil diye bırakılan bot modeline yenildi.
- Hepsinin aralıkları çok dardı: bölümlerin yalnız %26–32'sini kapsadı. Model kendinden fazla emindi.

### 9.2 v4a: oyuncuya göre botlar (`v4_oyuncu_bot.py`)
- Seçim beynine oyuncu başı 6 küçük sapma eklendi (bomba, yol, aciliyet, yakınlık, kalabalık, kilit açma), ortalamaya çekilerek (ceza içerde seçildi: 10–100).
- Hamle tahmini neredeyse aynı: sınav kaybı 0,7142 → 0,7133. **Oyuncular hangi parçayı seçtiklerinde birbirine çok benziyor.**
- Bölüm sınavı (aynı 5 kat): v3 14,91; kendi hızıyla 14,34; kişisel + gerçek oyuncular 14,63; kişisel + hayatta kalanlar 14,35; kişisel + herkes 14,36.
- Eşleştirilmiş önyükleme (`sinav.py`): farkların %90 aralığı sıfırı içeriyor; deneme başına olasılık puanında (log kayıp) fark yok. **Sonuç: anlamlı iyileşme yok.**

### 9.3 v4b: karar keskinliği (`v4_keskinlik.py`)
- Fikir: hamle hamle doğru olan bot, 30–60 hamlelik zincirde insandan savruk kalabilir; keskinlik (beta) sonuçlara göre ayarlanır.
- Daha keskin bot açıkça kötü: beta 1,3 → 15,9; 1,7 → 17,3; 2,2 → 18,4. Botlar insandan savruk değil.
- Beta 0,8 (biraz daha rastgele) en iyi sayı: 13,8, ama v3'ten iyi olma ihtimali %93, aralık sıfırı içeriyor.
- Betayı eğitim bölümlerinde seçen dürüst yöntem gürültüye kapıldı: 15,8 (bir katta 1,3 seçti).
- v4c (simülatör + tasarım özelliği istifi): 15,3. İşe yaramadı.

### 9.4 S31 neden bu kadar yanlış? (insan %86, bot %13–30)
- Motor doğru: insanların S31 oyunları Python motorunda da aynı sonucu veriyor (kazananlar kazanıyor, kaybedenler 32. hamlede patlıyor).
- Bomba payı 0, 1, 2 iken "acil bombanın yolundaki parçayı seçme" oranı model ve insanda aynı (pay 0: %66 / %66).
- Hamle başına "işe yarar hamle" oranı ve bomba payı eğrisi de aynı.
- Kalan açıklama: S31'de yalnız 7 ilk deneme var (gerçek oran %42–99 arasında olabilir) ve hatalar zincirde birikiyor. Tek bölüme göre model değiştirmek ezber olurdu (Ders 6); not edildi, kovalanmadı.

### 9.5 Dürüst belirsizlik (`belirsizlik.py`)
- Model hatası şans payından ayrı ölçüldü: logit ölçeğinde **tau = 0,754**, kalan kayma **mu = +0,214** (model bölümleri ortalama 4–5 puan fazla zor sanıyor).
- Bir-bölüm-dışarıda kontrolü: %80 aralıklar bölümlerin **%87,5**'ini, %90 aralıklar **%97,5**'ini kapsadı (eskiler %26–32).
- Anlamı: %50 tahmin edilen bir bölümün gerçek oranı %80 ihtimalle %32–76 arasında. Tek bir tahmin bölümü ±20 puandan iyi bilemiyor.

### 9.6 Soft launch'ın ölçüm gücü (`out/v4/guc_analizi.csv`)
- Sahte sl1 hunisiyle, %90 güvenle, en kötü durumda (oran %50):
  - 300 kurulum: 10. bölüm ±6, 40. bölüm ±11, 100. bölüm ±17 puan;
  - 1.000 kurulum: 40. bölüm ±6, 100. bölüm ±9.
- Bir bölümü ±5 puanla ölçmek için: 10. bölüm 473, 40. bölüm 1.564, 100. bölüm 3.388 kurulum.
- Sonuç: ilk bölümleri veri hemen ayarlar; geç bölümlerde uzun süre tahmin + veri birlikte karar vermeli (zorluk ölçer).

### 9.7 sl100 tahmini v3.1 (`sl100_v4.py`, bölüm başına 400 oyun)
- v3 ile v4 adayı neredeyse aynı (korelasyon 0,993, ortalama fark 1,6 puan). Ön-kayda tek model gider: **v3.1 = v3 + kayma düzeltmesi + dürüst aralık**.
- PM_82 zorluk eğrisine göre, belirsizlik hesaba katılınca:
  - kesin kolay 39, olası kolay 17, bantta ya da belirsiz 35, olası zor 8, kesin zor 1;
  - **rol çelişkisi 7 bölüm:** çok zor ama kolay S10 (%53), S32 (%74), Z23 (%59); zor ama kolay S35 (%85), SL074 (%81), SL084 (%78); normal ama zor S28 (%51);
  - 27–98 arasındaki 33 yeni normal / kombo bölüm hedeften kolay (ortalama tahmin %88; hedef %65–80).
- Uyarı: tahminler pt1 arkadaş grubuna göre. Mağaza oyuncusu daha zayıfsa normal bölümler hedefe yaklaşabilir. Bu yüzden normaller önce ölçülmeli.

### 9.8 Ayarlayıcı (`ayarlayici.py`)
- Rolüyle çelişen bölüm için en küçük süre / fitil değişikliği aranıyor. Her öneride kayıtlı çözümün hâlâ kazandığı kontrol ediliyor.
- Öğrenilenler:
  - **Uçurum etkisi:** S35'te bütün fitiller −1 → %76, −2 → %13. Hepsine birden dokunmak kaba; tek bomba −3 (19 numara) → %50, kayıp yine bombadan.
  - **Fitil sınırı:** S10 ve S32 fitille "çok zor"a inmiyor (daha fazlası çözümü bozuyor). Zor bandına iniyorlar: S10 fitil −3 → %39, S32 fitil −5 → %49. Rol değişikliği daha doğal.
  - **Küçük bomba tuzağı:** SL074 ve SL084'te 4 fitilli bomba var; "hepsi −2" bölümü bozuyor. Yalnız uzun fitiller −2: %58 / %60. Süre kısaltma (106→58, 95→52) %50 / %41 veriyor ama kaybı süreye kaydırıyor.
  - **Z23:** bütün fitiller −1 yeter (%27, kayıp bombadan).
  - **S28:** normal ama zor; bütün fitiller +4 → %70.
- Öneri tablosu: `out/v4/ayar_onerileri.csv`, ayrıntı: `ayar_fitil_detay.csv`, `ayar_tek_bomba.csv`. Hiçbiri oyuna uygulanmadı.

### 9.9 Ön-kayıt paketi ve zorluk ölçer (`docs/sql/021_model_v31_onkayit.sql`)
- İçerik: model kaydı v3.1-2026-11-28 (sınav sayılarıyla), 100 bölüm tahmini (%80 ve %90 aralık, bomba / süre kaybı, önsel güç), PM_82 hedefleri (`level_targets`, set sl100), yeni görünüm `v_sl_zorluk_olcer`.
- Zorluk ölçer: kilitli tahmin + soft launch oyuncuları, Beta birleşimi. Az oyuncuda tahmin, çok oyuncuda veri ağır basar. Karar: "KOLAY: ayarla", "ZOR: ayarla", "hedefte", "belirsiz: veri bekle", "veri yok".
- Yerelde sınandı (`sqltest/test_021.py`): kayıt donuyor, değiştirme ve silme reddediliyor, ikinci uygulama bir şey değiştirmiyor, birleşik oran Python'la aynı.
- **Henüz canlıda değil.** Geri alınamaz olduğu için Zeyd'in açık onayını bekliyor. Önce ayar kararları verilirse tahmin yeni bölüm sürümleri için yeniden üretilip öyle kilitlenmeli.

### 9.10 Veri tarafında bulunanlar
- Telemetri zorluk modeli için yeterince zengin: hamle, dokunma, takılma, güçlendirici ve duraklatma ayrı satırlarda; iOS test sürümü (tf2) de hamle gönderiyor.
- Asıl eksik buydu (27–28 Kasım'da düzeltildi): `sl_events` ve `continue_events` izinleri yüzünden soft launch olayları ve devam kayıtları hiç yazılamayacaktı (020b).
- pt1 dışında kullanılabilir ek veri yok denecek kadar az (çoğu eski L bölümleri, hamlesiz).
- Soft launch'ta keyif sorusu kapalı (AskFun). Keyif yalnız "devam etti mi"den ölçülecek.


## 10. 41–100 yeniden tasarım: gen2 (28 Kasım 2026, 05:00–07:45)

Kısa sürüm: araştırma → tasarım kitabı → üretici v4 → 60 bölüm → eleştirmen 39'unu reddetti → ödül v4.1 (evin kuralları ödülde) → üretici kuralın lafzını tutturdu (sondaki boğaz) → ölçü düzeltildi → 22/60 geçti (aynı kurallarla eski 41–100 6/60, korunan 1–40 14/40), 57/60 bantta (3'ü sınırda, en çok 1,2 puan dışarıda). Oyunda değil: önizleme (PM_120) ve Zeyd'in denemesi bekleniyor.

### 10.1 Neden ve plan
- 41–100 aceleyle yapılmıştı. v3.1'e göre normal bölümler hedeften kolay (%88; hedef %65–80), 7 rol çelişkisi var. 1–40 korunur: öğrenme dönemi, veriyle hızlı ölçülür.
- Plan (`TASARIM_KITABI_41_100.md`): Kont'un şatosunda 6 salon × 10 bölüm; salon içinde dört adım (kitap §D). Her slot kendi tahtasında: resim, ızgara, zincirler aynı.

### 10.2 Üretici v4 (`rsmodel/odul_v4.py`, `run_gen2.py`)
- **Bot:** üretimdeki v3 beyni (17 özellik), bölümün kendi slotunda. gen1'in iki hatası böyle düzeldi.
- **Tahmin:** v3.1 kalibrasyonu + kayma (mu 0,214).
- **Ödül:** zorluk kapısı (PM_82 bandı) + son saniye + az kalmıştı + hikâye eğrisi vekilleri − cezalar. Keyif terimleri kapıya bağlı.
- **Evrim:** slot başına 12 aday × 10 nesil, 6 tema kartı (kilit / duvar / bomba / süre / karışık / final), 1–40'a karşı çeşitlilik cezası.
- **Kazananın laneti:** elitler her nesil yeniden ölçülür; seçim 400 oyunla; rapor ayrı tohumla 400 oyun.
- **Süre:** 60 slot ~32 dakika (2 çekirdek).

### 10.3 Sonuçlar (v4)
- **İlk tur:** ayrı ölçümde 55/60 bantta. Evrimin gözünde (60 oyun) 59/60. Hedef ortasına uzaklık: 60 oyunla 1,6 puan, seçimde (400) 1,7, raporda (ayrı 400) 2,6 (Ders 31).
- **İkinci tur** (16 aday × 16 nesil, yeni tohum), 6 slot (42, 49, 59, 66, 79, 99): hepsi banda girdi → 60/60.

### 10.4 Eleştirmen (psikoloji ajanı) ve v4.1 (`elestirmen_lite.py`, `rsmodel/egri.py`)
- **Eleştirmen:** R03–R09, R14, R17, R20 ve K1 (`Tools/ajan/ELESTIRMEN.md`, eşikler `tip_varsayilan.json`).
  - Seçenek eğrisi çözüm yolu boyunca ölçülür; bomba varken her hamle 6 akıllı denemeyle sınanır. Botlar 200 oyun.
  - R14 (kalan süre) danışma: bot zaman modeli kalan süreye kalibre değil. pt1'de ilk denemede kazananlar 35 bölümün medyanında sürenin %42'si kalmışken bitirdi, yalnız 4 bölüm kitabın bandında (Ders 38).
- **v4 bölümleri:** korunan 1–40 15/40, eski 41–100 12/60, gen2 21/60 geçti. Retlerin çoğu R04/R05 (normal bölümde boğaz yok) ve R17 (zor bölümde kayıp erken). Sebep: v4'ün vekilleri kitapla çelişiyordu (Ders 34).
- **v4.1:** kitabın ölçüsü ödülde; her kalan kural 1,2–2 puan ceza. Ezber kaldırıldı (Ders 37). Reddedilen 39 slot kendi adaylarından başlayarak yeniden evrildi (12 × 10, sonra kalan 10 slot 16 × 16) → 51/60 geçti.
- **Kuralın lafzı (Ders 39):** 42 normal bölümün 42'sinde boğaz vardı, ama 38'inde yalnız sonda: son 2–4 parça tırnakla kilitli. Aynı açık evin ölçüsünde de var (korunan 1–40'ta 7 boğazın 5'i, eski 41–100'de 16'nın 11'i sonda). Düzeltme: boğaz yalnız son %30'dan önce sayılır (eleştirmen ve üretici). Bu ölçüyle sonuçlar: v4.1 bölümlerinin geçen sayısı 51'den 13'e düştü; korunan 1–40 14/40, eski 41–100 6/60. Onarım turu (47 slot, 12 × 10) ilk denemede zorluğu feda etti (çok zor 59 → %74; Ders 40). Zorluk kesin kapı yapıldı, tur yeniden koştu. Son seçim `secim_gen2.py` ile: önceki ve yeni adaylar aynı tohumla 400 oyunda kıyaslandı (38 slotta yeni, 9 slotta önceki aday), tahmin ayrı tohumla. Sonuç: **22/60 geçti, 57/60 bantta**. Kalan retlerin çoğu normal bölümde ortada düğüm yok (29/42). Bu, evin kendi bölümlerinde de yok denecek kadar az (korunan 1–40'ta 1/17, eski 41–100'de 3/42; gen2'de 15/42). Mevcut engellerle bandı bozmadan ortada düğüm kurmak zor: karar Zeyd'in (kitap §E'deki yeni mekanikler ya da kuralın normal bölümde danışmaya inmesi).

### 10.5 Zor bölümde "az kala kayıp" (K7 / R17)
- Kural: zor bölümde kaybedenlerin yarısı parçaların son %20'si kalmışken kaybetmeli (BO-278; yakın kaçış araştırması).
- Bombalı bölümde kayıp anı fitille belli olur: bomba fitilin bittiği hamlede patlar. 133 bombalı bölümde en kısa fitilin payı ile kaybedenlerin kalan parçası arasında korelasyon −0,78.
- Bütün setlerdeki 30 zor / çok zor bölümün yalnız 4'ü kuralı tutuyordu: 1'i eski 41–100'den (botlar için kolay), 3'ü gen2'den (44, 84, 89).
- Tutanların yapısı "derin bomba yarışı": bir bomba derinde (çıkması için ~0,8n parça gerekiyor), fitili ~0,9n. Oyuncu yolu verimli kazarsa kurtarıyor, savurursa bomba sona yakın patlıyor.
- Bu yapıyla tohumlanan bir tur yapıldı (`run_gen2.py k7`, 9 slot, 14 × 12): kuralı tutan zor / çok zor bölüm 3'ten 5'e çıktı (44, 64, 69, 84, 89; eski 41–100'de 1). Kalan 7'de bandı korurken geç patlayan derin bomba bulunamadı.

### 10.6 Çıktılar
- `docs/model/denemeler/gen2.json` (60 bölüm, `G2S041`–`G2S100`), `gen2_yedek.json` (ikinci adaylar), `gen2_kartlar.md` (60 hikâye kartı, kitap §0 şablonu, ölçümden).
- Resimler `gen2_salon1-6.png`, `gen2_tahmin.png`; Excel `RS_Gen2_41_100.xlsx` (Zeyd'in not sütunu).
- Tablolar `Tools/model/out/gen2/gen2_tablo.csv`, `elestirmen.csv`.
- Her çözüm kilit ve bomba kurallarıyla baştan sona oynatıldı: 120/120 kazandı.

### 10.7 Sınırlar ve sıradaki
- Tahmin ±20 puan (tau 0,75): insan denemesi ve soft launch şart.
- Kitabın kuralları artık ödülde; bağımsız sınavlar Unity'nin resmi ölçeri (PM_120), Zeyd ve soft launch (Ders 35).
- Rastgele oynayan bot eski 41–100'de ortalama %45 kazanıyordu, gen2'de %27. Kazanmak artık düşünmeye daha çok bağlı (yetkinlik hissi); aşırısı sinir bozabilir, Zeyd'in denemesi söyleyecek.
- **Sıradaki:** PM_120 → Zeyd'in notları → beğenilen bölümler sl100'e (yeni sürüm) → 021 yeni bölümlerle yeniden üretilir → Zeyd'in onayıyla kilitlenir.

## 11. gen3: Zeyd'in geri bildirimi ödül-cezaya (30 Kasım 2026)

**Zeyd (gen2 41 ve 49):** "Çok basit; eski 35 civarı daha zor ve mantıklıydı. En doğru oyunda bombada 1–2 hamle pay, iki hatada kayıp." Ayrıca: süs bomba, kendiliğinden açılan kilit, zorlamayan duvar.

### 11.1 Usta oyuncu (`rsmodel/usta.py`)
- **En kısa kazı:** bir parçayı çıkarmak için gereken en az çıkış. Dal-sınır araması kullanılıyor, ışın aramasının planı başlangıç sınırı; kilitler bekletiyor. PM_69'un `slack_true` değerleriyle 117 bombanın 117'si birebir aynı.
- **Usta payı (G):** bombaların her sırası deneniyor. G = en iyi sırada min(fitil − çıkış hamlesi). Anlamı: en doğru oyunda bomba patlamadan önce kaç hamle boşa yapılabilir.
- **Zeyd'in şikâyetleri sayıyla:**
  - gen2 41: G = 20; bombalar 2. ve 3. hamlede çıkıyor; kilitli parça 25. adımda serbest kalıyor, sayaç 5.
  - gen2 49: G = 10 ("çok zor"), parça başına 1,19 sn.
  - Eski 24 ve 34: G = 1; 39: G = 2.

### 11.2 Gerçek oyuncu verisiyle (pt1, 30 bombalı bölüm; `out/gen2/pt1_usta.csv`)
- Gerçek ilk deneme oranı ile G sıra korelasyonu 0,61 (p < 0,001).
- Parça başına 2 sn'de beklenen ilk deneme: G 1 → %32, G 2 → %42, G 3 → %49, G 5 → %59, G 8 → %69.
- Zeyd'in "zor 1–2, çok zor 0–1" isteği PM_82 bantlarıyla (zor %35–50, çok zor %20–30) aynı yere düşüyor.
- **Çapraz doğrulama** (birini dışarıda bırakarak): v3 botları 16,4 puan, yalnız G + süre 21,5, v3 + G 15,8 (anlamlı değil). G tahmin modeline konmadı, tasarım kapısı oldu (Ders 45).

### 11.3 Kapılar (`rsmodel/gen3.py`)
| Kapı | Kural | Neden |
|---|---|---|
| K1 | G: normal / kombo 3–6, zor 1–2, çok zor 0–1 (en az bir bomba), nefes ≥ 6 | Zeyd; pt1 verisi |
| K2 | Bombanın kendi payı ≤ G + 3 (zorda + 2); hiçbir bomba 4 çıkıştan az kazıyla alınamaz | süs bomba yok (Ders 48) |
| K3 | Her kilit ablasyon testinden geçer: kaldırılınca G artar ya da dar an azalır; en çok 3 kilit | kendiliğinden açılan kilit yok |
| K4 | Her duvar aynı testten geçer; en çok 4 duvar | zorlamayan duvar yok |
| K5 | Parça başına 1,6–2,3 sn | zorluk süreden değil; sevilen 24 ve 34 1,61–1,66 (Ders 44) |
| K6 | Usta ve akıllı oyuncu kazanır | adillik |
| K7 | Eleştirmen: R03, R06, R07, R09; zorda R04, R05, R17 | kitap; normalde ortada boğaz (R04/R05) danışma, çünkü eski bölümlerde de yok (1–40: 1/17) |

**Doğrulama** (Ders 44):
- Sevilmeyen gen2 41 ve 49 K1'den (fazla pay) reddediliyor.
- Sevilen 24 ve 34 K1'i geçiyor. Yalnız süs kilit ve duvarları yüzünden kalıyorlar; bu Zeyd'in yeni kuralı.

### 11.4 Ödül-ceza (ödül v5)
- **Ceza:** her ihlal 6 + 4 × derece; ana kapılar (K1, K6) 12 + 6 (Ders 47). İhlalsiz aday her zaman önde.
- **Ödül:**
  - ortalama oyuncunun (v3) ilk deneme tahmini PM_82 bandına yakın (normalde ağırlık 6, zorda 3);
  - zor bölümde usta da zorlanır (10 hamlede 1 hata yapan usta);
  - normalde ortada düğüm ve bomba anı bölümün ortasında (%30–75);
  - son saniye, az kalmıştı.
- **Ceza ödülleri:** erken ölüm, bombaların ortada toplanması.
- **Arama:**
  - tasarımcı operatörleri (Ders 46);
  - onarım: işe yaramayan engel sökülür;
  - tohumlar: eski bölüm, gen2 adayı, kurucu tasarımlar.
- **Kazananın laneti:** kapılar kesin hesap (gürültüsüz). v3 kısmı için seçim ve rapor ayrı tohumlu 400'er oyun.

### 11.5 Koşular ve düzeltmeler
1. **İlk koşu:** 44 geçti (G 2, usta %20, ortalama %38). 41 ve 48 eşit ceza yüzünden pay 0'a kaydı (Ders 47).
2. **Ceza sırası düzeltildi:** 9/10 geçti; normaller G 4–6, tahmin %75–79 (bantta).
3. **Teslim öncesi kontrol (Ders 48):**
   - 45 ve 48'de bomba 2.–3. hamlede çıkıyordu.
   - Normallerin hepsinde bomba anı bölümün ilk %6–29'undaydı.
   - Kapı ve ödül eklendi, 10 slot yeniden üretildi.
   - Sonuç: 9/10 bölüm bütün kapılardan geçti; 49 (çok zor, 62 parça) çıkmadı. 49'un en yakın adayında bomba duvarla derinleştirildi (kazı 40 → 50) ve az kala kayıp tuttu, ama en uzun karar boğazı 3 (çok zorda en az 5). Normaller: G 4–6, ortalama oyuncu tahmini %73–79 (bantta), süreden kayıp %0–4; zorluk bombadan. Zor 44: G 2, usta %17 kazanıyor, ortalama oyuncu %42, bomba anı bölümün %81'inde. Her bölümde 1 kilit var, hepsi ablasyondan geçti. İşe yarar duvar bulunamadığı için duvar yok. İzlenecek: 41, 43, 46 ve 48'de bomba anı bölümün ilk beşte birinde (ödül var, kapı değil). Bombalar çoğunlukla alt sırada (çeşitlilik).

### 11.6 Etiket defteri (`docs/model/ZEYD_ETIKETLERI.csv`)
Zeyd'in her yorumu (bölüm, etiket, sözü, PM ölçümü) buraya yazılıyor. Kapılar her yeni etiketle yeniden sınanır. 20–30 etiket olunca bir tercih modeli (Zeyd hangisini daha çok sever) eğitilip ödüle eklenebilir. O zamana kadar etiketler sınav verisi.

## 12. Ortak çalışma: Claude + ChatGPT kör test (2 Aralık 2026)

- **Zeyd'in isteği:** ChatGPT ile ortak çalışılsın. İkisi de 5'er bölüm yapsın; Zeyd kimin yaptığını bilmeden oynayıp geri bildirim versin.
- **Kurulum:**
  - Aynı 5 slot (49 ve 59 çok zor, 51 kombo, 52 normal, 54 zor), aynı boş tahtalar, aynı kapılar.
  - Aynı hakem: `docs/model/ortak/RS_ortak_calisma.zip` içinde `model/hakem.py`.
  - ChatGPT'ye kılavuz (`CHATGPT_KILAVUZ.md`): oyunun kuralları birebir, Zeyd'in zevki, kapılar, derslerim.
  - Üretici kodum paylaşılmadı: yaklaşımlar ayrı kalsın.
- **Claude'un 5 bölümü** (`docs/model/ortak/claude_5.json`, SHA-256 `bbd5bec8c81ebff5…`, ChatGPT'ninkiler görülmeden): hakemden 5/5 geçti.

  | Slot | Rol | Usta payı | Ortalama oyuncu | Hedef |
  |---|---|---|---|---|
  | 49 | çok zor | 0 | %49 | %20–30 |
  | 51 | kombo | 6 | %75 | normal bandı |
  | 52 | normal | 5 | %78 | normal bandı |
  | 54 | zor | 1 | %65 | %35–50 |
  | 59 | çok zor | 0 | %58 | %20–30 |

- **49 nasıl geçti (Ders 49):**
  - Evrim iki kez "ortada en az 5 adım tek seçenek" kuralında takıldı (en uzun 3).
  - Hedefli tırmanma ucuz ölçüyle tek değişiklikleri denedi. Bombanın kazı yoluna konan bir kilit 8 adımlık bir boğaz kurdu ve 17 saniyede bütün kapılar geçti.
- **Gerilim (açık):** zor ve çok zor bölümlerde usta payı 0–1 iken pt1 botları %49–65 kazanıyor. Zeyd için zor, ortalama oyuncu için zor bölüm bandından kolay.
  - Usta için 0–1 pay, bombanın kazısını "doğal" sırayla yapan acemi için de çoğu zaman yetiyor.
  - Zorda ortalama oyuncu bandına ağırlık veren ikinci tur 59'u %76'dan %58'e indirdi, 54'ü değiştiremedi.
  - Kör testte Zeyd'in hissi ve soft launch karar verecek.
- **Sıradaki:** ChatGPT'nin dosyası gelince `kor_test.py`: aynı hakemle ölçüm, karıştırma, yazar gizleme (`ANAHTAR.json`), önizleme görevi. Zeyd'in notları `ZEYD_ETIKETLERI.csv`'ye.

## 13. Kör test 1 sonucu (2 Aralık 2026 akşamı)
- **Kurulum:** Codex de katıldı (Zeyd işi ChatGPT web'e ve Codex'e verdi). 15 bölüm, hakemden 15/15 geçti. Zeyd güçlendiricisiz, tur tur (A'lar, B'ler, C'ler) oynadı, sesli yorum yaptı. Sonuç ve geri bildirim: `docs/model/ortak/SONUC_1.md`. Etiketler: `ZEYD_ETIKETLERI.csv` (15 satır, set `kor`).
- **Puan** (Zeyd'in sözlerinden; +2 keyifli … −2 çok basit): Claude −3, ChatGPT −2, Codex −5. Zayıf sinyal. Asıl fark slotlar arasında: 49'da üç sürüm de beğenildi (+1,7), 51, 52 ve 54'te üçü de beğenilmedi (−1,3 ile −1,7 arası).
- **Zeyd 15'in 14'ünü ilk denemede kazandı.** Tek kayıp K059C (Codex): bombaya yakın 3 parçayı yanlış sırayla oynadı. Zeyd bunu övdü ("sondaki nüansa aferin").
- **Usta payı tuttu:** gerçek oyunda en sıkı bomba zor ve çok zorlarda 1–3, kombo ve normallerde 6–7 hamle kala çıktı (G 0–2 ve 5–6). Ama yol baştan belli olunca sıkı fitil zor hissettirmedi.
- **Hakemin ortalama oyuncu tahmini Zeyd'in hissini ayırmadı.** Çok zorlarda %22–27 tahmin edilen bölümler rahat geçildi. En beğenilen iki bölümün tahmini %49 ve %25'ti.
- **Zeyd'in yeni kuralları:**
  - Zincirli parçalar yan yana ya da aynı hizada olmasın: uzak, çapraz olsun, tek itişte çıkmasın. Bu tahta özelliği, turda sabitti.
  - Bomba kenarda olmasın. Kenarda olan 5 bölümün ortalaması −1,2, içeride olan 10'unun −0,4.
  - Kilit bir şeyi tutmalı, erken düşmemeli.
  - Tuzak (doğal görünen yanlış sıra kaybettirsin) ve tıkanma ("hangi parçayı çıkaracağımı bulamadım") istiyor.
  - Bölümler birbirine benzemesin.
- **Sıradaki (öneri, Zeyd onayı bekliyor):** 2. tur.
  - Tahta da tasarlansın: kesim ve zincir yeri değişebilsin.
  - Yeni kapılar: zincir yerleşimi, bomba kenar halkasında değil, kilit bombanın kazısını tutuyor, en az bir tuzak (usta çözücüyle sayılır).
  - Ortada boğaz kombo ve normalde de kapı olsun.
  - Ortalama oyuncu bandı yalnız sınır olsun.
