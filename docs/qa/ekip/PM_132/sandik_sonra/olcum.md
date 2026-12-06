# Yeni oyuncu testi: ölçümler

Build: Builds/publish/br  · 2026-12-06T10:53 · 390×844, 3x, dokunmatik, iPhone ajanı

| Bölüm | Tarz | Sonuç | Gösterme sn | Bölüm sn | Ders adımı | Erken geçen | Tekrar dene | Hareket | Şerit çıkan | Şerit HİÇ çıkmayan | Şerit doğuş ms (ort.) | Bırakınca kalma ms (ort. / en az) | Bırakınca tam opak ms (en az) | En uzun hareket sn | Hata | Yutulan dokunuş | Yerleşim çakışması | Font | Tahta kayması pt (ders=0 ile) | Kendi booster | Çekiç reddi |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 10 | düz itiş | kazandi | – | 41.2 | 0 | 0 | 0 | 34 | 34/34 | 0 (%0) | 68 | 339 / 277 | 304 | 0.2 | 0 | 0/0 | 0 | 0 | – | – | 0 |
| 15 | düz itiş | kazandi | – | 30.5 | 0 | 0 | 0 | 25 | 25/25 | 0 (%0) | 58 | 331 / 261 | 308 | 0.2 | 0 | 0/0 | 0 | 0 | – | – | 0 |
| 20 | düz itiş | sure_doldu | – | 150.8 | 0 | 0 | 0 | 104 | 17/104 | 87 (%84) | 61 | 325 / 277 | 309 | 0.2 | 0 | 0/0 | 0 | 0 | – | – | 0 |

"Şerit çıkan": önceden çizili şerit olmayan hareketlerde, parmak inip kalktıktan 250 ms sonrasına kadar ekranda bir şerit (opaklık > %2) çizildi mi. Çizilmesi gözle görüldüğü anlamına gelmez (kısa, soluk olabilir); "HİÇ çıkmayan" o hareketlerde hiç şerit yok demek.
Kalma: parmak kalktıktan ekrandaki son şerit kaybolana kadar; sıradaki hareket 1 sn içinde başlarsa onun şeridiyle birleşir (üst sınır, şeridin kendi süresi değil).
Gösterme: bölüm açılışından uygulamanın başına (karartma kalktı); bölüm: açılıştan kazanmaya, oyuncunun okuma beklemeleri dahil. Erken geçen: 0,6 sn dolmadan bir dokunuşla geçen açıklama adımı (0 olmalı). Tekrar dene: uygulamada kaybedip başa dönme. En uzun hareket: parmak inişinden kalkışına (yavaş çekme ~1,3 sn; 3 sn üstü takılma).

## Ders adımları ve yazılar

## PM_131 sıfır tolerans: dokunma, yerleşim, font

- Bulgu yok (yutulan dokunuş 0, yerleşim çakışması 0, eksik harf 0).

## Kazanma ekranı (Jigo'nun sözü)

- 10. bölüm: kazandi
- 15. bölüm: kazandi
- 20. bölüm: sure_doldu
