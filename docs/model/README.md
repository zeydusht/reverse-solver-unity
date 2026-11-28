# Reverse Solver: Model v3 (27 Kasım 2026 gecesi)

Bu klasör yeni zorluk ve bölüm üretim sisteminin belgeleri. Kodun kendisi `Tools/model/` içinde.

## "Model" tam olarak ne?

Model bir uygulama ya da Unity'de bir düğme değil. İki şeyin birleşimi:

1. **Sayılar (ağırlıklar):** Eğitim sonunda bulunan katsayılar. JSON dosyalarında duruyor.
   Örnek: `Tools/model/out/choice_linear_final.json`. "Oyuncu bir önceki parçanın yanındaki parçayı 8,3 puan daha çok seçer" gibi.
2. **Bu sayıları kullanan kod:** Python dosyaları (`Tools/model/rsmodel/`). Sayıları alıp bir bölümü yüzlerce kez oynatır ve sonucu söyler.

Eğitim, kodun sayıları **veriden bulması** demek. Veri, pt1'deki 54 oyuncunun 29.989 hamlesi.

## Parçalar

| Parça | Ne yapar | Dosya |
|---|---|---|
| Oyun motoru (Python kopyası) | Unity'deki kuralların aynısı. 40 bölümde açık parça sayısı Unity ile birebir tuttu | `rsmodel/engine.py` |
| Hamle özellikleri | Her hamlede her aday parça için 12 özellik: bombanın yolunda mı, önceki parçaya yakın mı, etrafı dolu mu… | `rsmodel/features.py` |
| **Seçim beyni** (oyuncu botu) | "İnsan bu anda hangi parçayı seçer?" Veriden öğrenildi | `choice_model.py`, `rsmodel/policy.py` |
| Süre modeli | Bir çıkış kaç milisaniye sürer, oyuncular ne kadar farklı hızda | `fit_time.py` |
| Monte Carlo simülatörü | Öğrenilmiş botlar bir bölümü yüzlerce kez oynar: kazanma, bomba, süre, yakın kaçış, "aha" anları | `rsmodel/sim.py` |
| Zorluk formülü (Excel) | Tasarımcının bildiği sayılarla (pay, fitil, süre, kilit…) kazanma şansı | `formula.py`, `docs/model/RS_Zorluk_Modeli.xlsx` |
| Ödül-ceza fonksiyonu + üretici | Evrimsel arama: adaylar üretilir, botlar oynar, ödüle göre seçilir | `rsmodel/generator.py`, `run_generator.py` |

## Yeniden çalıştırmak (Claude Code için)

```
cd Tools/model
python build_dataset.py          # hamle verisini motorda yeniden oynatir (data/choices.pkl, steps.csv)
python choice_model.py final     # basit secim beyni (12 agirlik)
python fit_policy_final.py       # deneyimli secim beyni (17 agirlik) -> simulator bunu kullanir
python fit_time.py               # sure modeli + oyuncu farki
python sim_cv.py 150             # durust sinav: gorulmemis bolumler
python choice_model.py cv        # dropout deneyi (5 kat, ~30 dk)
python choice_model.py small     # az veriyle dropout deneyi
python level_model.py            # overfitting deneyleri (ozellik sayisi, lambda, polinom)
python formula.py                # Excel formulu (ic ice sinav)
python time_formula.py           # sure formulu
python predict_sl100.py          # canli 100 bolumu puanlar
python run_generator.py 24 20 v3 # odul-ceza ile uretim, tek nufus (v1 icin son arguman v1)
python run_islands.py 16 18      # ada modeli ile uretim
python export_gen1.py            # deneme bolumlerini oyun bicimine yazar
python render.py                 # resimler
python make_excel.py             # Excel
python sim_check.py 60           # 40 pt1 bolumunu botlarla hizli kontrol
```

Gerekenler: Python 3, numpy, pandas, scipy, torch, openpyxl.

## Belgeler

- `EGITIM_GUNLUGU.md`: ne yaptık, ne bulduk, nerede yanıldık (sayılarla).
- `DERS_NOTLARI.md`: kitaplardaki konular ve bizim oyundaki karşılıkları.
- `RS_Zorluk_Modeli.xlsx`: formüller, hesaplayıcılar, deney tabloları.
- `denemeler/`: üreticinin çıkardığı deneme bölümleri (oyuna eklenmedi).

## Oyuncu modeli (27 Kasım akşamı)

Belge: `OYUNCU_MODELI.md`. Excel: `RS_Oyuncu_Modeli.xlsx`. Kod: `Tools/model/oyuncu/`.

```
cd Tools/model/oyuncu
python build_players.py       # oyuncu tablolari (ilk 3/5/7/10 bolum)
python analiz.py              # huni, birakma, beceri kaliciligi, kumeler, anlik risk, reklam LTV
python make_oyuncu_excel.py   # Excel
```

Supabase sorgulari: `sql_oyuncu.sql` (salt okuma).

## Oyuncu tahmin modeli (27 Kasım gecesi)

Belge: `TAHMIN_MODELI.md`. Excel: `RS_Tahmin_Modeli.xlsx`. Grafikler: `tahmin/`. Kod: `Tools/model/oyuncu/tahmin/`.

```
cd Tools/model/oyuncu
python -m tahmin.rapor_sl1 --denemeler sl1/denemeler.csv --olaylar sl1/olaylar.csv --cikti ../../docs/model/sl1   # soft launch raporu
python -m tahmin.calistir --denemeler sl1/denemeler.csv --olaylar sl1/olaylar.csv --cikti ../out/tahmin/sl1      # oyuncu basi tahmin (CSV)
python -m tahmin.rapor_sl1 --sahte --cikti ../out/tahmin/sl1_sahte     # sahte sl1 ile uctan uca prova
python -m tahmin.calistir --pt1 --cikti ../out/tahmin/pt1_calistir     # pt1 ile
python -m tahmin.pt1_analiz        # bolum Elo, olcum, pt1 sinavi
python -m tahmin.deney ana pt1     # ogrenme egrisi (ayrica: ana iyi, senaryo pt1, senaryo iyi; ~25 dk)
python -m tahmin.ek_deney sure segment
python -m tahmin.grafikler pt1 ogrenme
python -m tahmin.excel
```

Supabase cekimi: `tahmin/sql/cekim.sql` (CSV, salt okuma) ya da PM icin `tahmin/sql/cekim_kompakt.sql` (MCP ile sikistirilmis + saglama):

```
python -m tahmin.rapor_sl1 --kompakt sl1/denemeler.txt sl1/olaylar.txt --cikti ../../docs/model/sl1
python -m tahmin.calistir --kompakt sl1/denemeler.txt sl1/olaylar.txt --cikti ../out/tahmin/sl1 --sql   # + tahminler.sql (player_predictions)
```

Veritabani: `docs/sql/019_soft_launch.sql` + `docs/sql/020_oyuncu_modeli.sql` (PM yazdi, yerel PostgreSQL'de `tahmin/sqltest/` ile sinandi).
Gerekenler: numpy, pandas, scipy, scikit-learn, matplotlib, openpyxl.

## Model v4 gecesi (28 Kasım)

Belgeler: `EGITIM_GUNLUGU.md` bölüm 9, `DERS_NOTLARI.md` Ders 24–30, `GELISTIRME_YOL_HARITASI.md`, `AYAR_ONERILERI_sl100.md`. Excel: `RS_Zorluk_Modeli_v4.xlsx`.

```
cd Tools/model
python v4_oyuncu_bot.py kat 0 1 2 ; python v4_oyuncu_bot.py kat 3 4 ; python v4_oyuncu_bot.py ozet   # oyuncuya gore botlar (~4 dk)
python v4_keskinlik.py kat 0 1 2 ; python v4_keskinlik.py kat 3 4 ; python v4_keskinlik.py ozet       # keskinlik + istif (~4 dk)
python sinav.py out/v4b/bolumler.csv v3_aug          # model karsilastirma: log kayip, Brier, eslestirilmis onyukleme
python belirsizlik.py out/v4b/bolumler.csv v3_aug beta_0.8 V4_herkes   # mu, tau, aralik kapsamasi
python sl100_v4.py v3 ; python sl100_v4.py v4aday ; python sl100_v4.py birlestir   # sl100 tahmini + aralik + durum
python ayarlayici.py                                 # rolune uymayan bolumlere en kucuk duzeltme
python onkayit_021.py                                # docs/sql/021_model_v31_onkayit.sql (on-kayit + hedefler + zorluk olcer)
```
Hedefler: `rsmodel/hedef.py` (PM_82 zorluk eğrisi). SQL sınaması: `oyuncu/tahmin/sqltest/test_021.py`.

