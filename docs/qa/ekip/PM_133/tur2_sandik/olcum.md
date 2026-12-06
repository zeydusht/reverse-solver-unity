# Yeni oyuncu testi: ölçümler

Build: Builds/publish/br  · 2026-12-06T16:51 · 390×844, 3x, dokunmatik, iPhone ajanı

| Bölüm | Tarz | Sonuç | Gösterme sn | Bölüm sn | Ders adımı | Erken geçen | Tekrar dene | Hareket | Şerit çıkan | Şerit HİÇ çıkmayan | Şerit doğuş ms (ort.) | Bırakınca kalma ms (ort. / en az) | Bırakınca tam opak ms (en az) | En uzun hareket sn | Hata | Yutulan dokunuş | Yerleşim çakışması | Font | Tahta kayması pt (ders=0 ile) | Kendi booster | Çekiç reddi | Metin aralığı en az sn | Tempo KRİTİK | İpucu | Kırmızı sn | Stok |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 5 | düz itiş | kazandi | – | 24.2 | 0 | 0 | 0 | 20 | 20/20 | 0 (%0) | 55 | 317 / 246 | 315 | 0.2 | 0 | 0/0 | 0 | 0 | – | – | 0 | – | 0 | 0 | – | s999 w999 h999 c999 |
| 5 | sabırsız | kazandi | – | 25.2 | 0 | 0 | 0 | 20 | 20/20 | 0 (%0) | 56 | 319 / 279 | 316 | 0.2 | 0 | 0/0 | 0 | 0 | – | – | 0 | – | 0 | 0 | – | s999 w999 h999 c999 |
| 10 | düz itiş | kazandi | – | 40.2 | 0 | 0 | 0 | 34 | 34/34 | 0 (%0) | 59 | 327 / 275 | 314 | 0.2 | 0 | 0/0 | 0 | 0 | – | – | 0 | – | 0 | 0 | – | s999 w999 h999 c999 |
| 10 | sabırsız | kazandi | – | 42.4 | 0 | 0 | 0 | 34 | 34/34 | 0 (%0) | 43 | 312 / 197 | 316 | 0.3 | 0 | 0/0 | 0 | 0 | – | – | 0 | – | 0 | 0 | – | s999 w999 h999 c999 |

"Şerit çıkan": önceden çizili şerit olmayan hareketlerde, parmak inip kalktıktan 250 ms sonrasına kadar ekranda bir şerit (opaklık > %2) çizildi mi. Çizilmesi gözle görüldüğü anlamına gelmez (kısa, soluk olabilir); "HİÇ çıkmayan" o hareketlerde hiç şerit yok demek.
Kalma: parmak kalktıktan ekrandaki son şerit kaybolana kadar; sıradaki hareket 1 sn içinde başlarsa onun şeridiyle birleşir (üst sınır, şeridin kendi süresi değil).
Gösterme: bölüm açılışından uygulamanın başına (karartma kalktı); bölüm: açılıştan kazanmaya, oyuncunun okuma beklemeleri dahil. Erken geçen: 0,6 sn dolmadan bir dokunuşla geçen açıklama adımı (0 olmalı). Tekrar dene: uygulamada kaybedip başa dönme. En uzun hareket: parmak inişinden kalkışına (yavaş çekme ~1,3 sn; 3 sn üstü takılma).

## Ders adımları ve yazılar

## PM_131 sıfır tolerans: dokunma, yerleşim, font

- Bulgu yok (yutulan dokunuş 0, yerleşim çakışması 0, eksik harf 0).

## PM_133 tempo: sonuç bitti → yeni metin (≥ 1,0 sn; altı KRİTİK)

- Bulgu yok: her yeni metin sonuç bittikten ≥ 1,0 sn sonra.

## PM_133 sandık (3 dokunuş, ödül anı)

- 5. bölüm düz itiş: dokunuş sayısı 1→2→3→3→3→3→3→3, ödül anı –→–→açık→açık→açık→açık→–→–, sonda açıldı
- 5. bölüm sabırsız: dokunuş sayısı 3→3→3→3→3→3→3, ödül anı açık→açık→açık→açık→açık→–→–, sonda açıldı
- 10. bölüm düz itiş: dokunuş sayısı 1→2→3→3→3→3→3→3, ödül anı –→–→açık→açık→açık→açık→–→–, sonda açıldı
- 10. bölüm sabırsız: dokunuş sayısı 3→3→3→3→3→3→3, ödül anı açık→açık→açık→açık→açık→–→–, sonda açıldı

## Kazanma ekranı (Jigo'nun sözü)

- 5. bölüm: kazandi
- 10. bölüm: kazandi
