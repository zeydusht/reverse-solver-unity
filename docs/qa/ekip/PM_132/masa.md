# PM_132 masa başı kontrolü (build'den önce)

`Pm132DeskTests` yazar; KALDI varsa build yok.

| bölüm | kontrol | sonuç | ayrıntı |
|---|---|---|---|
| 1 | takılma: parça yalnız çıkıntıya takılıyor (çıkıntı olmasa geçer) | geçti | 8 L: stop at 0 (piece 5, catch) |
| 3 | lock: ders denetimi (gösterme ≤ 15 sn, bölüm ≤ 60 sn, bot bitirir) | geçti | K1 7, K2 11 (arkasında 10), seçim 2 (5 seçenek) |
| 6 | scissors: ders denetimi (gösterme ≤ 15 sn, bölüm ≤ 60 sn, bot bitirir) | geçti | eklem (2,4,dikey) 2 parça açıyor |
| 6 | makas: uygulamada ikinci kesilecek yer var ("Şimdi sen kes!") | geçti | parça 3, eklem (3,0) |
| 6 | makas: dersten sonra bölüm sürüyor | geçti | 25 parça, engel var, 14 sıkışık |
| 7 | chain: ders denetimi (gösterme ≤ 15 sn, bölüm ≤ 60 sn, bot bitirir) | geçti | 1. çift 11 (R, açıcı 13); çift 5 R: 6 kapatıyor, önce 7 |
| 7 | zincir: denenen yönde A tek başına çıkar, B'yi yalnız açıcı tutar (zincirsiz tahtada geçerli) | geçti | çift 11 R, açıcı 13 |
| 11 | bomb: ders denetimi (gösterme ≤ 15 sn, bölüm ≤ 60 sn, bot bitirir) | geçti | B1 5 ((1,1)), açıcı 1, B2 10 ((2,2)) 5 hamle, önce 3 parça |
| 11 | bomba: gösterilen açıcı hamlesi gerçek tahtada çıkıyor | geçti | B1 5, açıcı 1 U |
| 13 | hammer: ders denetimi (gösterme ≤ 15 sn, bölüm ≤ 60 sn, bot bitirir) | geçti | bomba 20 (7), kapatan 21, normalde >= 4 hamle; uygulama 23 parça, 1 kilit, ikinci bomba 9 (7) 3 hamle ya da çekiç |
| 13 | çekiç: bomba reddediliyor, kapatan kırılınca bomba çıkıyor | geçti | bomba 20, kapatan 21 |
| 13 | çekiç: dersten sonra bölüm sürüyor (≥ 8 parça, engel, ≥ 2 sıkışık) | geçti | 23 parça, engel var, 19 sıkışık |
| 13 | çekiç: uygulamada ikinci bomba çekiçle 2 hamle, çekiçsiz 3-4 hamle (zorlama yok) | geçti | ikinci bomba 9: çekiçsiz 3 parça açılmalı; bot çekiçsiz 23 hamlede bitiriyor (Won) |
| 18 | clock: ders denetimi (gösterme ≤ 15 sn, bölüm ≤ 60 sn, bot bitirir) | geçti | süre 20 sn (bot 16 hamle × 1,6 × 0,8); uygulamada 16 sn iş, 15,1 sn var: saatsiz yetmez, saatle 9,1 sn artar |
| 18 | saat: dersten sonra bölüm sürüyor | geçti | 10 parça, engel var, 8 sıkışık |
| 18 | saat: bot uygulamada saatsiz yetişemez, ikinci saatle yetişir | geçti | iş 16 sn (1,6 sn/hamle), kalan 15,1 sn; saatle 25,1 sn |
| 21 | wall: ders denetimi (gösterme ≤ 15 sn, bölüm ≤ 60 sn, bot bitirir) | geçti | 1. duvar 19 (D); 2. duvar R: önce 3, sonra 7 U yönünden |
| 25 | wand: ders denetimi (gösterme ≤ 15 sn, bölüm ≤ 60 sn, bot bitirir) | geçti | bölge 1: 3 parça açıldı (3 tanesi değneksiz >= 2 hamle) |
| 25 | değnek: uygulamada ikinci sıkışık bölge var ("Şimdi sen kullan!") | geçti | bölge 3, 2 parça açılır |
| 25 | değnek: dersten sonra bölüm sürüyor | geçti | 16 parça, engel var, 8 sıkışık |
