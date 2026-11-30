# PM_MESAJ_117: Model v3'ü Unity editörüne bağla (oyun ve yayın değişmez)

**Ne zaman:** PM_116 onaylanıp `pm108-onizleme` dalı birleşince. `main`'den yeni dal: `model-v3`.
**Push yok, yayın yok, live/ yok, Supabase'e yazma yok.**

## Arka plan (PM, 27 Kasım gecesi)
- `Tools/model/` içinde Python'da yeni bir sistem var. Belgeler: `docs/model/README.md`, `docs/model/EGITIM_GUNLUGU.md`.
- **Motor kopyası:** `rsmodel/engine.py`. pt1'in 40 bölümünde ilk adımdaki açık parça sayısı Unity replay'iyle birebir aynı.
- **Seçim beyni:** `out/policy_aug_final.json`, 17 ağırlık. pt1'in 29.989 kararından öğrenildi. "Oyuncu hangi açık parçayı seçer?"
- **Süre modeli:** `out/time_params.json`.
- **Sınav:** botlar, görmedikleri bölümlerin ilk deneme kazanma oranını 0,84 korelasyonla tahmin ediyor. Kalibre MAE 14,9 puan, gürültü tabanı 7,9.

## 1. Python tarafını doğrula
- `Tools/model/requirements.txt` yaz: numpy, pandas, scipy, openpyxl, matplotlib, torch (yalnız `choice_model.py` için).
- `python sim_check.py 60` ve `python predict_sl100.py` çalışmalı.
- Python seviye dosyalarını `Tools/model/data/` altındaki kopyalardan okuyor. Yolları `Assets/_Game/Levels/` ve `docs/analiz/v2/` gösterecek şekilde değiştir; kopyaları sil.
- **Kontrol:** sonuçlar aynı kalmalı. `out/sl100_predictions.csv` ±1 puan (aynı tohum).

## 2. C# bot: `Assets/_Game/Generation/BotV3.cs` (yalnız editör / Generation)
- `rsmodel/features.py` → `step_features`'ı birebir taşı:
  - 12 aday özelliği;
  - 5 deneyim etkileşimi (`rsmodel/policy.py` → `augment`, slot en fazla 40);
  - bomba planı: `plan_dig` ışın araması (genişlik 120), bölüm başına bir kez.
- `DifficultyV2`'deki `FastState`'i kullan, yeni motor yazma.
- Ağırlıklar JSON'dan okunur (`Assets/_Game/Generation/Data/policy_v3.json`, `time_v3.json`). Koda gömme.
- Seçim: softmax(β · w·f). Süre: log-normal, `time_params.json`. Oyuncu hızı farkı sd 0,23.
- **Eşleşme testi** (`Tests/EditMode/BotV3ParityTests.cs`):
  1. Aynı tahta durumunda 12 özellik Python'la 1e-6 içinde aynı. 5 bölüm × 20 durum; Python'dan altın dosya üret.
  2. 40 pt1 bölümünde 400 oyunluk kazanma oranı, Python'un `out/sim_check` sonucuyla ±5 puan içinde.

## 3. Editör penceresi: `Reverse Solver/Model v3`
- Seçili bölüm için:
  - basit formül;
  - detaylı formül (`Tools/model/out/formula_models.json`);
  - BotV3 ile 400 oyun: kazanma, bomba / süre kaybı, yakın kaçış, aha / oyun, ezber;
  - ödül terimleri (`rsmodel/generator.py` → `reward`, v3: hedef bir kapı).
- Hedef kazanma oranı girilince basit formülden "gereken süre" (Excel'deki ters formül).

## 4. Deneme seti `gen1` (yalnız önizleme)
- `docs/model/denemeler/gen1.json` → `Assets/_Game/Levels/gen1.json`.
- Yalnız `&set=gen1` ile açılsın. Varsayılan set ve live/ değişmez.
- Bölümler Zeyd'in oynaması için. Resim yoksa düz renk yeterli.
- Her bölüm geometrik olarak çözülebilir ve bombaya öncelik veren oyuncu kazanabiliyor (Python'da kontrol edildi). Unity'de `GreedySolver` ve `smart` kontrolünü tekrar et.

## Bitiş
- EditMode testlerinin hepsi geçmeli.
- Rapor: `docs/model/PM117_RAPOR.md`. İçinde:
  - eşleşme tablosu (Python ve C# kazanma oranı);
  - editör penceresinin ekran görüntüsü;
  - gen1'in önizleme linki.
- Push ve yayın yok. Mesajının en altına çok kısa özet + önizleme linki.
