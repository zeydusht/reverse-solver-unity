# Yeni oyuncu testi: ölçümler

Build: Builds/publish/br  · 2026-12-06T15:38 · 390×844, 3x, dokunmatik, iPhone ajanı

| Bölüm | Tarz | Sonuç | Gösterme sn | Bölüm sn | Ders adımı | Erken geçen | Tekrar dene | Hareket | Şerit çıkan | Şerit HİÇ çıkmayan | Şerit doğuş ms (ort.) | Bırakınca kalma ms (ort. / en az) | Bırakınca tam opak ms (en az) | En uzun hareket sn | Hata | Yutulan dokunuş | Yerleşim çakışması | Font | Tahta kayması pt (ders=0 ile) | Kendi booster | Çekiç reddi | Metin aralığı en az sn | Tempo KRİTİK | İpucu | Kırmızı sn | Stok |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | düz itiş | kazandi | – | 32.3 | 5 | 0 | 0 | 11 | 7/7 | 0 (%0) | 35 | 309 / 295 | 316 | 0.2 | 0 | 1/4 | 2 | 0 | – | – | 0 | 1.00 | 0 | 1 | 1.6 | s999 w999 h999 c999 |
| 25 | düz itiş | kazandi | 17.6 | 35.9 | 3 | 0 | 0 | 16 | 15/15 | 0 (%0) | 48 | 312 / 280 | 311 | 0.2 | 0 | 0/1 | 0 | 0 | – | – | 0 | 0.98 | 1 | 1 | – | s999 w999 h999 c999 |

"Şerit çıkan": önceden çizili şerit olmayan hareketlerde, parmak inip kalktıktan 250 ms sonrasına kadar ekranda bir şerit (opaklık > %2) çizildi mi. Çizilmesi gözle görüldüğü anlamına gelmez (kısa, soluk olabilir); "HİÇ çıkmayan" o hareketlerde hiç şerit yok demek.
Kalma: parmak kalktıktan ekrandaki son şerit kaybolana kadar; sıradaki hareket 1 sn içinde başlarsa onun şeridiyle birleşir (üst sınır, şeridin kendi süresi değil).
Gösterme: bölüm açılışından uygulamanın başına (karartma kalktı); bölüm: açılıştan kazanmaya, oyuncunun okuma beklemeleri dahil. Erken geçen: 0,6 sn dolmadan bir dokunuşla geçen açıklama adımı (0 olmalı). Tekrar dene: uygulamada kaybedip başa dönme. En uzun hareket: parmak inişinden kalkışına (yavaş çekme ~1,3 sn; 3 sn üstü takılma).

## Ders adımları ve yazılar

**1. bölüm:**
- 1.3 sn · rehber: ""
- 3.44 sn · rehber: ""
- 7.45 sn · rehber: ""
- 12.96 sn · rehber: ""
- 18.41 sn · rehber: ""

**25. bölüm:**
- 1.3 sn · booster: "**DEĞNEĞİ** seç!"
- 9.1 sn · surukle: "Şimdi **onayla**."
- 15.81 sn · kural: "Şimdi **bunu** kaydır!"

## PM_131 sıfır tolerans: dokunma, yerleşim, font

- KRİTİK dokunma: 1. bölüm düz itiş, adım guide-8-R: parça 8 basıldı, sürükleme başlamadı (üstte: hand; tutulan yok)
- ÖNEMLİ yerleşim: 1. bölüm, adım rehber: boxxbadge 267x4
- ÖNEMLİ yerleşim: 1. bölüm, adım rehber: boxxscene 261x1

## PM_133 tempo: sonuç bitti → yeni metin (≥ 1,0 sn; altı KRİTİK)

- KRİTİK tempo: 25. bölüm düz itiş, 16.3 sn: "lesson_wand_when" sonuçtan (exit) 0.98 sn sonra çıktı
- 1. bölüm (düz): -0.98 intro · 3.13 guide0 · 7.28 guide1 (1.00 sn) · 12.41 stuck (1.02 sn) · 18.11 guide2 · 22.24 soft_first (1.00 sn)
- 25. bölüm (düz): -0.06 lesson_wand · 14.2 lesson_freed (1.00 sn) · 16.3 lesson_wand_when (0.98 sn) · 17.11 soft_first

## PM_133 sandık (3 dokunuş, ödül anı)


## Kazanma ekranı (Jigo'nun sözü)

- 1. bölüm: balon yok
- 25. bölüm: "**25** tablo kurtuldu!" (kural 6)
