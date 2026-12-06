# Yeni oyuncu testi: ölçümler

Build: Builds/publish/br  · 2026-12-06T17:31 · 390×844, 3x, dokunmatik, iPhone ajanı

| Bölüm | Tarz | Sonuç | Gösterme sn | Bölüm sn | Ders adımı | Erken geçen | Tekrar dene | Hareket | Şerit çıkan | Şerit HİÇ çıkmayan | Şerit doğuş ms (ort.) | Bırakınca kalma ms (ort. / en az) | Bırakınca tam opak ms (en az) | En uzun hareket sn | Hata | Yutulan dokunuş | Yerleşim çakışması | Font | Tahta kayması pt (ders=0 ile) | Kendi booster | Çekiç reddi | Metin aralığı en az sn | Tempo KRİTİK | İpucu | Kırmızı sn | Stok |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | hızlı fiske | kazandi | – | 28.6 | 5 | 0 | 0 | 12 | 7/7 | 0 (%0) | 33 | 371 / 363 | 316 | 0.1 | 0 | 0/5 | 0 | 0 | – | – | 0 | 1.10 | 0 | 1 | 1.7 | s999 w999 h999 c999 |
| 1 | düz itiş | kazandi | – | 30.6 | 5 | 0 | 0 | 12 | 7/7 | 0 (%0) | 32 | 305 / 298 | 316 | 0.2 | 0 | 0/5 | 0 | 0 | – | – | 0 | 1.08 | 0 | 1 | 1.7 | s999 w999 h999 c999 |
| 1 | yavaş çekme | kazandi | – | 43.9 | 4 | 0 | 0 | 11 | 7/7 | 0 (%0) | 187 | 414 / 413 | 312 | 1.3 | 0 | 0/4 | 0 | 0 | – | – | 0 | 1.10 | 0 | 1 | 1.7 | s999 w999 h999 c999 |
| 1 | sabırsız | kazandi | – | 31.9 | 5 | 0 | 0 | 12 | 7/7 | 0 (%0) | 35 | 304 / 281 | 316 | 0.2 | 0 | 0/5 | 0 | 0 | – | – | 0 | 1.08 | 0 | 1 | 1.7 | s999 w999 h999 c999 |
| 25 | hızlı fiske | kazandi | 19.3 | 33.5 | 3 | 0 | 0 | 16 | 15/15 | 0 (%0) | 38 | 377 / 363 | 316 | 0.1 | 0 | 0/1 | 0 | 0 | – | – | 0 | 1.08 | 0 | 1 | – | s999 w999 h999 c999 |
| 25 | düz itiş | kazandi | 19.3 | 37.4 | 3 | 0 | 0 | 16 | 15/15 | 0 (%0) | 41 | 306 / 263 | 316 | 0.2 | 0 | 0/1 | 0 | 0 | – | – | 0 | 1.08 | 0 | 1 | – | s999 w999 h999 c999 |
| 25 | yavaş çekme | kazandi | 21 | 61.2 | 3 | 0 | 0 | 16 | 15/15 | 0 (%0) | 194 | 414 / 413 | 312 | 1.4 | 0 | 0/1 | 0 | 0 | – | – | 0 | 1.10 | 0 | 1 | – | s999 w999 h999 c999 |
| 25 | sabırsız | kazandi | 19 | 37.2 | 3 | 0 | 0 | 16 | 15/15 | 0 (%0) | 43 | 302 / 263 | 316 | 0.2 | 0 | 0/1 | 0 | 0 | – | – | 0 | 1.10 | 0 | 1 | – | s999 w999 h999 c999 |

"Şerit çıkan": önceden çizili şerit olmayan hareketlerde, parmak inip kalktıktan 250 ms sonrasına kadar ekranda bir şerit (opaklık > %2) çizildi mi. Çizilmesi gözle görüldüğü anlamına gelmez (kısa, soluk olabilir); "HİÇ çıkmayan" o hareketlerde hiç şerit yok demek.
Kalma: parmak kalktıktan ekrandaki son şerit kaybolana kadar; sıradaki hareket 1 sn içinde başlarsa onun şeridiyle birleşir (üst sınır, şeridin kendi süresi değil).
Gösterme: bölüm açılışından uygulamanın başına (karartma kalktı); bölüm: açılıştan kazanmaya, oyuncunun okuma beklemeleri dahil. Erken geçen: 0,6 sn dolmadan bir dokunuşla geçen açıklama adımı (0 olmalı). Tekrar dene: uygulamada kaybedip başa dönme. En uzun hareket: parmak inişinden kalkışına (yavaş çekme ~1,3 sn; 3 sn üstü takılma).

## Ders adımları ve yazılar

**1. bölüm:**
- 1.3 sn · rehber: ""
- 3.45 sn · rehber: ""
- 7.43 sn · rehber: ""
- 15.02 sn · rehber: ""
- 16.84 sn · rehber: ""

**25. bölüm:**
- 1.32 sn · booster: "**DEĞNEĞİ** seç!"
- 14.48 sn · surukle: "Şimdi **bunu** kaydır!"
- 17.38 sn · kural (dokun, 0.6 sn sınır): "Bir bölge sıkışınca **değneği** kullan."

## PM_131 sıfır tolerans: dokunma, yerleşim, font

- Bulgu yok (yutulan dokunuş 0, yerleşim çakışması 0, eksik harf 0).

## PM_133 tempo: sonuç bitti → yeni metin (≥ 1,0 sn; altı KRİTİK)

- Bulgu yok: her yeni metin sonuç bittikten ≥ 1,0 sn sonra.
- 1. bölüm (düz): -0.19 intro · 3.14 guide0 · 7.4 guide1 (1.08 sn) · 13.09 stuck (1.10 sn) · 15.51 guide2 · 20.74 soft_first (1.08 sn)
- 25. bölüm (düz): -0.03 lesson_wand · 14.48 lesson_freed (1.10 sn) · 17.36 lesson_wand_when (1.08 sn) · 18.77 soft_first

## PM_133 sandık (3 dokunuş, ödül anı)


## Kazanma ekranı (Jigo'nun sözü)

- 1. bölüm: balon yok
- 25. bölüm: "**25** tablo kurtuldu!" (kural 6)
