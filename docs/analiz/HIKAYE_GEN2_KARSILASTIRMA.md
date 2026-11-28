# gen2 hikâye ölçümü: Unity (resmi) ile Python vekili

Kaynak: `docs/analiz/hikaye_egrisi_gen2.csv` (Unity, `python Tools/hikaye_egrisi.py --set gen2`) ve `Tools/model/out/gen2/elestirmen.csv` (PM'in Python vekili). Üretim: `python Tools/hikaye_gen2_karsilastir.py`.

Karşılaştırılan bölüm: 60. Farkı 1'den büyük ölçüm: 58 (37 bölümde).

| ölçüm (Unity ↔ vekil) | farkı > 1 olan bölüm |
|---|---|
| ilk 3 adımda en az seçenek (`ilk3_min_secenek` ↔ `ilk3_min_secenek`) | 2 |
| en uzun boğaz (`en_uzun_bogaz` ↔ `en_uzun_bogaz`) | 32 |
| boğaz sayısı (`bogaz_sayisi` ↔ `bogaz_sayisi`) | 19 |
| çığ (son %30 ort. seçenek) (`cig_orani` ↔ `cig_mutlak`) | 5 |

## Not: tanım farkı

Adım sayısı 60/60 bölümde aynı. Boğaz farklarının çoğu tanımdan geliyor: Unity boğazı eğrinin tamamında sayar (en uzun boğaz tek adımlık blokları da içerir), vekilin `en_uzun_bogaz` / `bogaz_sayisi` sütunları daha dar bir bölgeye bakıyor (çoğunda 0). Vekilin kendi `_tum` sütunlarıyla ortalama fark sıfıra yakın, bölüm bölüm yine fark var:

| Unity ↔ vekil | ortalama fark | farkı > 1 olan bölüm |
|---|---|---|
| `en_uzun_bogaz` ↔ `en_uzun_bogaz_tum` | +0.27 | 20 |
| `bogaz_sayisi` ↔ `bogaz_sayisi_tum` | +0.13 | 14 |

## Farkı 1'den büyük olanlar

| bölüm | lv | ölçüm | Unity | Python | fark |
|---|---|---|---|---|---|
| G2S041 | 41 | en uzun boğaz | 5 | 0 | +5.00 |
| G2S042 | 42 | en uzun boğaz | 4 | 0 | +4.00 |
| G2S042 | 42 | boğaz sayısı | 2 | 0 | +2.00 |
| G2S042 | 42 | çığ (son %30 ort. seçenek) | 1.36 | 2.45 | -1.09 |
| G2S043 | 43 | en uzun boğaz | 7 | 2 | +5.00 |
| G2S045 | 45 | en uzun boğaz | 4 | 0 | +4.00 |
| G2S045 | 45 | boğaz sayısı | 2 | 0 | +2.00 |
| G2S048 | 48 | en uzun boğaz | 3 | 0 | +3.00 |
| G2S048 | 48 | boğaz sayısı | 2 | 0 | +2.00 |
| G2S049 | 49 | en uzun boğaz | 5 | 0 | +5.00 |
| G2S051 | 51 | en uzun boğaz | 2 | 0 | +2.00 |
| G2S054 | 54 | en uzun boğaz | 1 | 5 | -4.00 |
| G2S055 | 55 | en uzun boğaz | 6 | 0 | +6.00 |
| G2S055 | 55 | boğaz sayısı | 2 | 0 | +2.00 |
| G2S056 | 56 | en uzun boğaz | 3 | 1 | +2.00 |
| G2S056 | 56 | boğaz sayısı | 2 | 0 | +2.00 |
| G2S058 | 58 | en uzun boğaz | 3 | 0 | +3.00 |
| G2S058 | 58 | boğaz sayısı | 3 | 0 | +3.00 |
| G2S061 | 61 | en uzun boğaz | 4 | 0 | +4.00 |
| G2S061 | 61 | boğaz sayısı | 3 | 0 | +3.00 |
| G2S062 | 62 | boğaz sayısı | 4 | 1 | +3.00 |
| G2S063 | 63 | en uzun boğaz | 5 | 2 | +3.00 |
| G2S064 | 64 | boğaz sayısı | 3 | 1 | +2.00 |
| G2S065 | 65 | en uzun boğaz | 4 | 2 | +2.00 |
| G2S065 | 65 | boğaz sayısı | 4 | 1 | +3.00 |
| G2S067 | 67 | en uzun boğaz | 6 | 0 | +6.00 |
| G2S068 | 68 | en uzun boğaz | 2 | 0 | +2.00 |
| G2S068 | 68 | boğaz sayısı | 2 | 0 | +2.00 |
| G2S071 | 71 | çığ (son %30 ort. seçenek) | 2.80 | 1.5 | +1.30 |
| G2S072 | 72 | en uzun boğaz | 4 | 1 | +3.00 |
| G2S072 | 72 | boğaz sayısı | 3 | 0 | +3.00 |
| G2S073 | 73 | en uzun boğaz | 4 | 2 | +2.00 |
| G2S075 | 75 | en uzun boğaz | 5 | 2 | +3.00 |
| G2S075 | 75 | boğaz sayısı | 3 | 1 | +2.00 |
| G2S076 | 76 | ilk 3 adımda en az seçenek | 11 | 9 | +2.00 |
| G2S076 | 76 | en uzun boğaz | 5 | 0 | +5.00 |
| G2S077 | 77 | çığ (son %30 ort. seçenek) | 3.80 | 1.8 | +2.00 |
| G2S078 | 78 | en uzun boğaz | 3 | 0 | +3.00 |
| G2S078 | 78 | boğaz sayısı | 3 | 0 | +3.00 |
| G2S079 | 79 | en uzun boğaz | 7 | 0 | +7.00 |
| G2S079 | 79 | boğaz sayısı | 2 | 0 | +2.00 |
| G2S080 | 80 | en uzun boğaz | 2 | 0 | +2.00 |
| G2S080 | 80 | boğaz sayısı | 2 | 0 | +2.00 |
| G2S081 | 81 | en uzun boğaz | 11 | 2 | +9.00 |
| G2S083 | 83 | en uzun boğaz | 4 | 2 | +2.00 |
| G2S083 | 83 | boğaz sayısı | 3 | 1 | +2.00 |
| G2S084 | 84 | en uzun boğaz | 4 | 0 | +4.00 |
| G2S084 | 84 | boğaz sayısı | 2 | 0 | +2.00 |
| G2S088 | 88 | en uzun boğaz | 4 | 0 | +4.00 |
| G2S088 | 88 | boğaz sayısı | 2 | 0 | +2.00 |
| G2S090 | 90 | en uzun boğaz | 2 | 0 | +2.00 |
| G2S092 | 92 | en uzun boğaz | 2 | 0 | +2.00 |
| G2S092 | 92 | çığ (son %30 ort. seçenek) | 3.33 | 2.2 | +1.13 |
| G2S093 | 93 | en uzun boğaz | 9 | 0 | +9.00 |
| G2S095 | 95 | en uzun boğaz | 6 | 0 | +6.00 |
| G2S096 | 96 | çığ (son %30 ort. seçenek) | 3.93 | 2.33 | +1.60 |
| G2S099 | 99 | ilk 3 adımda en az seçenek | 4 | 6 | -2.00 |
| G2S099 | 99 | en uzun boğaz | 12 | 0 | +12.00 |
