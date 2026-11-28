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

