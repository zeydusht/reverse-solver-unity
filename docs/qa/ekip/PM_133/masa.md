# PM_133 masa başı kontrolü (build'den önce)

`Pm133DeskTests` yazar; KALDI varsa build yok.

| bölüm | kontrol | sonuç | ayrıntı |
|---|---|---|---|
| 6/13/18/25 | booster sayısı: dersten sonra 3 (önce 4: ders sonu +1 kaldırıldı) | geçti | scissors 3, wand 3, hammer 3, clock 3; +1 yok |
| 6 | scissors: ders denetimi | geçti | eklem (2,4,dikey) 2 parça açıyor |
| 6 | scissors: 4. adım "Şimdi bunu kaydır" açılan bir parça çıkıyor | geçti | parça 21 D (booster açtı) |
| 6 | scissors: 4. adımdan sonra bölüm sürüyor (≥ 8 parça + engel) | geçti | 24 parça, engel var |
| 13 | hammer: ders denetimi | geçti | bomba 20 (7), kapatan 21, normalde >= 4 hamle; uygulama 23 parça, 1 kilit, ikinci bomba 9 (7) 3 hamle ya da çekiç |
| 13 | hammer: 4. adımdan (bomba çıktı) sonra bölüm sürüyor (≥ 8 parça + engel) | geçti | 23 parça, engel var |
| 18 | clock: ders denetimi | geçti | süre 20 sn (bot 16 hamle × 1,6 × 0,8); uygulamada 16 sn iş, 15,1 sn var: saatsiz yetmez, saatle 9,1 sn artar |
| 18 | clock: uygulama süresi yavaş bottan (2,6 sn/hamle): saatsiz yetmez, saatle ya da +10 sn'lik tekrarla yeter | geçti | 10 hamle; süre 22 sn; yavaş 26 sn, saatle 32 sn, tekrarla 32 sn |
| 18 | clock: normal oyuncu (1,6 sn/hamle) saatsiz yetişir | geçti | 16 sn / 22 sn |
| 18 | clock: uygulamada bölüm sürüyor (≥ 8 parça + engel) | geçti | 10 parça, engel var |
| 25 | wand: ders denetimi | geçti | bölge 1: 3 parça açıldı (3 tanesi değneksiz >= 2 hamle) |
| 25 | wand: 4. adım "Şimdi bunu kaydır" açılan bir parça çıkıyor | geçti | parça 1 U (booster açtı) |
| 25 | wand: 4. adımdan sonra bölüm sürüyor (≥ 8 parça + engel) | geçti | 15 parça, engel var |
| 7/30 | zincir diski güvenli alanda (merkezden ±0,37 hücre; girinti 0,10) | geçti | üst 0,302, alt 0,302, yan 0,218 hücre |
| 7/30 | zincir diski %10-20 küçük, ≥ %36 hücre | geçti | disk 0,436 hücre (önce 0,513), %15 küçük |
