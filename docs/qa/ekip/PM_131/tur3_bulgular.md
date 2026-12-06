# PM_131 tur 3: bulgular ve düzeltmeler

Build #4 (tur 2 düzeltmeleri), 390×844, 36 koşu, 2 paralel. Hepsi kazandı.

Sıfır tolerans: yerleşim çakışması **0**, eksik/yedek harf **0**, yutulan dokunuş **1**.

Kutunun yeri (düz itiş koşusu, `run.json` → `layout`): zincirin 3 adımı ve bombanın iki satırlı 2 adımı artık alt bantta (yer 3); zincirin "dene" adımında el kutunun yerine girmeden aşağı itiyor (kare k03).

| # | Bölüm | Ağırlık | Bulgu | Düzeltme |
|---|---|---|---|---|
| 1 | Saat (18) | KRİTİK | Sabırsız oyuncu donma bittikten ~0,7 sn sonra parçaya bastı; "Süre yeniden akıyor." kutusu çıkmıştı, basış kutunun dokunuşu oldu, parça kıpırdamadı | Bu adım tahtayı karartmıyor (yalnız süre paneli parlar), 1,6 sn sonra kendiliğinden geçiyor; açıkken parçaya basmak hamle. Kendiliğinden geçiş, kayan parça varken beklemiyor |
| 2 | Değnek (25) | izlenecek | "Şimdi onayla." tahtanın alt sırasında (alt bantta Değiştir! ve el) | Kural 2 içinde; kör izleyiciye soruluyor |
