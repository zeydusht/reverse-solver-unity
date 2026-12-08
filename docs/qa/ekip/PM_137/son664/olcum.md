# Yeni oyuncu testi: ölçümler

Build: Builds/publish/br  · 2026-12-08T13:55 · 390×844, 3x, dokunmatik, iPhone ajanı

| Bölüm | Tarz | Sonuç | Gösterme sn | Bölüm sn | Ders adımı | Erken geçen | Tekrar dene | Hareket | Şerit çıkan | Şerit HİÇ çıkmayan | Şerit doğuş ms (ort.) | Bırakınca kalma ms (ort. / en az) | Bırakınca tam opak ms (en az) | En uzun hareket sn | Hata | Yutulan dokunuş | Yerleşim çakışması | Font | Tahta kayması pt (ders=0 ile) | Kendi booster | Çekiç reddi | Metin aralığı en az sn | Tempo KRİTİK | İpucu | Kırmızı sn | Stok |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 7 | hızlı fiske | kazandi | 15.3 | 27 | 4 | 0 | 0 | 15 | 12/12 | 0 (%0) | 33 | 374 / 359 | 316 | 0.1 | 0 | 0/3 | 0 | 0 | 0 | – | 0 | 1.08 | 0 | 0 | 1.2 | s999 w999 h999 c999 |
| 7 | yavaş çekme | kazandi | 19.9 | 52.7 | 4 | 0 | 0 | 15 | 12/12 | 0 (%0) | 186 | 631 / 413 | 312 | 1.3 | 0 | 0/3 | 0 | 0 | 0 | – | 0 | 1.10 | 0 | 0 | 1.2 | s999 w999 h999 c999 |
| 25 | hızlı fiske | kazandi | 26.6 | 40.8 | 4 | 0 | 0 | 17 | 15/15 | 0 (%0) | 39 | 380 / 362 | 316 | 0.1 | 0 | 0/2 | 0 | 0 | 0 | – | 0 | 1.08 | 0 | 1 | 1.2 | s999 w999 h999 c999 |
| 25 | yavaş çekme | kazandi | 28.3 | 68.4 | 4 | 0 | 0 | 17 | 15/15 | 0 (%0) | 188 | 413 / 412 | 311 | 1.4 | 0 | 0/2 | 0 | 0 | 0 | – | 0 | 1.10 | 0 | 1 | 1.2 | s999 w999 h999 c999 |

"Şerit çıkan": önceden çizili şerit olmayan hareketlerde, parmak inip kalktıktan 250 ms sonrasına kadar ekranda bir şerit (opaklık > %2) çizildi mi. Çizilmesi gözle görüldüğü anlamına gelmez (kısa, soluk olabilir); "HİÇ çıkmayan" o hareketlerde hiç şerit yok demek.
Kalma: parmak kalktıktan ekrandaki son şerit kaybolana kadar; sıradaki hareket 1 sn içinde başlarsa onun şeridiyle birleşir (üst sınır, şeridin kendi süresi değil).
Gösterme: bölüm açılışından uygulamanın başına (karartma kalktı); bölüm: açılıştan kazanmaya, oyuncunun okuma beklemeleri dahil. Erken geçen: 0,6 sn dolmadan bir dokunuşla geçen açıklama adımı (0 olmalı). Tekrar dene: uygulamada kaybedip başa dönme. En uzun hareket: parmak inişinden kalkışına (yavaş çekme ~1,3 sn; 3 sn üstü takılma).

## Ders adımları ve yazılar

## PM_131 sıfır tolerans: dokunma, yerleşim, font

- Bulgu yok (yutulan dokunuş 0, yerleşim çakışması 0, eksik harf 0).

## PM_133 tempo: sonuç bitti → yeni metin (≥ 1,0 sn; altı KRİTİK)

- Bulgu yok: her yeni metin sonuç bittikten ≥ 1,0 sn sonra.

## PM_133 sandık (3 dokunuş, ödül anı)


## Kazanma ekranı (Jigo'nun sözü)

