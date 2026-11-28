# PM_117 raporu: Model v3 Unity editörüne bağlandı

Dal `model-v3`. Push yok, yayın yok, live/ yok, Supabase'e yazma yok.
**Not:** dal `main`'den değil, `olcum-oyuncu`'dan (PM_116 + PM_117A + PM_118'in üstü) açıldı. `main` 285 commit geride; `pm108-onizleme` oraya değil p23'ün dalı `pm83`'e birleşti. BotV3'ün kullandığı `FastState` ve gen1 seti yalnız bu çizgide var.

## 1. Python tarafı
- `Tools/model/requirements.txt` vardı (numpy, pandas, scipy, openpyxl, matplotlib, torch, scikit-learn); torch dışındakiler kuruldu.
- Seviye dosyaları artık asıl yerlerinden okunuyor: `Assets/_Game/Levels/` (redesign, sl100) ve `docs/analiz/v2/` (replay_pt1, replay_pt1_steps, level_features_v2). 19 betikte yol değişti, `data/` altındaki 5 kopya silindi (kopyalar asıllarıyla bayt bayt aynıydı). `data/booster_rows.txt` kaldı (aslı yok, burada). `load_set` UTF-8 ile açıyor (Windows'ta Türkçe harfler).
- `python sim_check.py 60`: hatasız, 14 sn, pt1'e MAE 14,2, korelasyon 0,858.
- `python predict_sl100.py`: hatasız. `out/sl100_predictions.csv` önceki çıktıyla **birebir aynı** (20 sayısal sütunun hepsinde en büyük fark 0).

## 2. C# bot: `Assets/_Game/Generation/BotV3.cs`
- `step_features` birebir taşındı: 12 aday özelliği, 5 bağlam değeri, bomba planı (`plan_dig` ışın araması, genişlik 120, bölüm başına bir kez). 5 deneyim etkileşimi `augment` (slot en çok 40).
- Kurallar `FastState`'ten (yeni motor yok). "Ya bu parça çıksa" soruları (`unlock`, plan) koridor kümelerinin bit maskeleriyle.
- Ağırlıklar JSON'dan: `Generation/Data/policy_v3.json`, `time_v3.json`, `formula_v3.json` (Tools/model/out kopyaları).
- Seçim softmax(β·w·f), süre log-normal, oyuncu hızı sd 0,23, β sd 0,1 (sim_check'in ayarı).

### Eşleşme (`Tests/EditMode/BotV3ParityTests.cs`, altın dosya `Tools/model/make_botv3_golden.py`)
1. **Özellikler:** 5 bölüm (S21, S34, Z04, S45, S46) × 20 durum = 96 durum. Açık parçalar, 12 özellik, 5 bağlam: hepsi 1e-6 içinde aynı.
2. **Bomba planları:** 40 pt1 bölümündeki 69 bombanın planı (parçalar ve çıkış sayısı) aynı.
3. **Kazanma oranı:** 40 pt1 bölümü × 400 oyun. Ortalama fark −0,3 puan, ortalama mutlak fark 1,9, korelasyon 0,998. 39/40 bölüm ±5 içinde, biri (S40) −5,5. İki koşu farklı rastgele sayı kullandığı için bölüm başına farkın standart hatası ~3,5 puan; tek tek ±5 şansla aşılabilir. Test bu yüzden ortalama farkı (≤2), ortalama mutlak farkı (≤5) ve her bölümde 4 standart hatayı denetliyor.

| Bölüm | Python % | C# % | Fark |
|---|---|---|---|
| S41 | 100.0 | 100.0 | +0.0 |
| S42 | 100.0 | 100.0 | +0.0 |
| S43 | 99.8 | 100.0 | +0.2 |
| S06 | 94.5 | 97.3 | +2.8 |
| S44 | 99.5 | 99.5 | +0.0 |
| S45 | 99.8 | 100.0 | +0.2 |
| S46 | 100.0 | 99.5 | -0.5 |
| S47 | 26.0 | 28.8 | +2.8 |
| S20 | 11.8 | 11.3 | -0.5 |
| Z24 | 97.3 | 97.0 | -0.3 |
| S21 | 32.8 | 36.5 | +3.8 |
| S51 | 43.5 | 38.5 | -5.0 |
| S34 | 29.3 | 30.5 | +1.3 |
| Z21 | 97.3 | 98.0 | +0.7 |
| S13 | 77.3 | 73.5 | -3.8 |
| Z04 | 35.0 | 36.0 | +1.0 |
| S18 | 14.8 | 12.0 | -2.8 |
| S22 | 65.3 | 64.0 | -1.3 |
| S28 | 0.0 | 0.0 | +0.0 |
| S24 | 10.8 | 10.3 | -0.5 |
| Z23 | 6.8 | 5.8 | -1.0 |
| S19 | 86.3 | 85.3 | -1.0 |
| S27 | 14.5 | 10.0 | -4.5 |
| S14 | 78.0 | 73.3 | -4.8 |
| S35 | 0.0 | 0.0 | +0.0 |
| S17 | 85.0 | 83.8 | -1.3 |
| S10 | 79.0 | 81.5 | +2.5 |
| S50 | 95.3 | 96.8 | +1.5 |
| S52 | 81.5 | 77.0 | -4.5 |
| S37 | 31.3 | 35.0 | +3.8 |
| S08 | 79.5 | 78.0 | -1.5 |
| S31 | 17.0 | 15.0 | -2.0 |
| S39 | 21.5 | 21.8 | +0.3 |
| S32 | 2.3 | 2.5 | +0.3 |
| S36 | 57.3 | 54.0 | -3.3 |
| S29 | 2.0 | 3.8 | +1.8 |
| Z25 | 39.5 | 42.3 | +2.8 |
| S38 | 7.3 | 9.3 | +2.0 |
| S40 | 32.3 | 26.8 | -5.5 |
| S33 | 1.3 | 4.0 | +2.8 |

## 3. Editör penceresi: Reverse Solver → Model v3
- Set (sl100, redesign, gen1, levels) ve bölüm seçilir, "Ölç":
  - basit formül ve detaylı formül (`formula_v3.json`),
  - BotV3 ile 400 oyun: kazanma, bomba / süre kaybı, yakın kaçış, az kalmıştı, aha / oyun, ezber, erken ölüm,
  - kalibre bot ve topluluk (predict_sl100'deki gibi),
  - ödül terimleri (generator.py `reward`, v3: hedef bir kapı),
  - hedef kazanma oranı girilince basit formülden gereken süre (Excel'deki ters formül).
- **Deneyim (slot)** alanı eklendi: bot kaçıncı bölümdeki oyuncu gibi oynasın (0 = bölümün kendi numarası). Üretici gen1'i 30 ile ölçmüştü.
- Ekran görüntüsü: `docs/model/pm117_model_v3_pencere.png` (gen1, GEN04, deneyim 4). Sol kenarı kırpık çıktı. Deneyim alanı eklendikten sonraki çekimde Unity ekranlı açılışta bir pencerede bekledi (iki deneme, kapatıldı), yeni görüntü alınamadı. Aynı değerler aşağıda batch'ten.

## 4. gen1 (PM_117A'da yapıldı)
- `?set=gen1`, canlı: https://zeydusht.github.io/reverse-solver-unity/gen1/?set=gen1&c=gen1&lang=tr
- `Gen1Tests`: 6/6 `GreedySolver`, 6/6 `SmartPlayer` (bomba önce) kazanıyor.

### PM için bulgu: gen1'in bot tahmini
Not dosyasındaki "bot tahmini %38–44", 400 oyunla yeniden ölçünce tutmuyor. Python ve C# aynı sonucu veriyor:

| Bölüm | Not | Python 400 oyun, deneyim 30 | C# 400 oyun, deneyim 30 | C#, bölümün kendi deneyimi (1–6) | Basit formül |
|---|---|---|---|---|---|
| GEN01 | 44 | 63 | 68 | 0 | 62 |
| GEN02 | 39 | 77 | 78 | 0 | 62 |
| GEN03 | 43 | 38 | 40 | 2 | 40 |
| GEN04 | 41 | 35 | 33 | 1 | 78 |
| GEN05 | 38 | 58 | 51 | 6 | 35 |
| GEN06 | 41 | 61 | 62 | 4 | 59 |

- Olası neden: üretici 60 oyunla ölçüp en iyileri seçiyor; seçilenlerin tahmini şansla hedefe yakın görünüyor (kazananın laneti).
- Deneyim 1–6'da bot bombaya neredeyse hiç bakmıyor (öğrenilen "deneyim × bomba" ağırlığı büyük), bu yüzden %0–6. Zeyd deneyimli oynadığı için 30 daha yakın olabilir. Karar PM'in.

## Testler
- EditMode 878/0 (2 atlanan, eskiden de). Yeni: BotV3ParityTests 3/3.

## Commit
- `Tools/model` kodu, girdileri ve model çıktıları commit edildi. `Tools/model/oyuncu/` (oyuncu verisi CSV, SQL testleri) ve `out/tahmin/` commit edilmedi: oyuncu verisi içeriyor, ön-commit kancası da test SQL'indeki bir Supabase rol adına takıldı (gizli anahtar değil). Diskte duruyorlar.
