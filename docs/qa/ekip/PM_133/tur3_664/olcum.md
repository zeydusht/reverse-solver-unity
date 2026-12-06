# Yeni oyuncu testi: ölçümler

Build: Builds/publish/br  · 2026-12-06T17:26 · 390×844, 3x, dokunmatik, iPhone ajanı

| Bölüm | Tarz | Sonuç | Gösterme sn | Bölüm sn | Ders adımı | Erken geçen | Tekrar dene | Hareket | Şerit çıkan | Şerit HİÇ çıkmayan | Şerit doğuş ms (ort.) | Bırakınca kalma ms (ort. / en az) | Bırakınca tam opak ms (en az) | En uzun hareket sn | Hata | Yutulan dokunuş | Yerleşim çakışması | Font | Tahta kayması pt (ders=0 ile) | Kendi booster | Çekiç reddi | Metin aralığı en az sn | Tempo KRİTİK | İpucu | Kırmızı sn | Stok |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | düz itiş | kazandi | – | 30.8 | 5 | 0 | 0 | 12 | 7/7 | 0 (%0) | 33 | 292 / 280 | 316 | 0.2 | 0 | 0/5 | 0 | 0 | – | – | 0 | 1.08 | 0 | 1 | 1.7 | s999 w999 h999 c999 |
| 25 | düz itiş | kazandi | 19.3 | 37.5 | 3 | 0 | 0 | 16 | 15/15 | 0 (%0) | 47 | 316 / 296 | 315 | 0.2 | 0 | 0/1 | 0 | 0 | – | – | 0 | 1.08 | 0 | 1 | – | s999 w999 h999 c999 |

"Şerit çıkan": önceden çizili şerit olmayan hareketlerde, parmak inip kalktıktan 250 ms sonrasına kadar ekranda bir şerit (opaklık > %2) çizildi mi. Çizilmesi gözle görüldüğü anlamına gelmez (kısa, soluk olabilir); "HİÇ çıkmayan" o hareketlerde hiç şerit yok demek.
Kalma: parmak kalktıktan ekrandaki son şerit kaybolana kadar; sıradaki hareket 1 sn içinde başlarsa onun şeridiyle birleşir (üst sınır, şeridin kendi süresi değil).
Gösterme: bölüm açılışından uygulamanın başına (karartma kalktı); bölüm: açılıştan kazanmaya, oyuncunun okuma beklemeleri dahil. Erken geçen: 0,6 sn dolmadan bir dokunuşla geçen açıklama adımı (0 olmalı). Tekrar dene: uygulamada kaybedip başa dönme. En uzun hareket: parmak inişinden kalkışına (yavaş çekme ~1,3 sn; 3 sn üstü takılma).

## Ders adımları ve yazılar

**1. bölüm:**
- 1.3 sn · rehber: ""
- 3.49 sn · rehber: ""
- 7.57 sn · rehber: ""
- 15.22 sn · rehber: ""
- 17.04 sn · rehber: ""

**25. bölüm:**
- 1.3 sn · booster: "**DEĞNEĞİ** seç!"
- 14.49 sn · surukle: "Şimdi **bunu** kaydır!"
- 17.4 sn · kural (dokun, 0.55 sn sınır): "Bir bölge sıkışınca **değneği** kullan."

## PM_131 sıfır tolerans: dokunma, yerleşim, font

- Bulgu yok (yutulan dokunuş 0, yerleşim çakışması 0, eksik harf 0).

## PM_133 tempo: sonuç bitti → yeni metin (≥ 1,0 sn; altı KRİTİK)

- Bulgu yok: her yeni metin sonuç bittikten ≥ 1,0 sn sonra.
- 1. bölüm (düz): -1.04 intro · 3.14 guide0 · 7.47 guide1 (1.10 sn) · 13.25 stuck (1.08 sn) · 15.66 guide2 · 20.93 soft_first (1.08 sn)
- 25. bölüm (düz): -0.04 lesson_wand · 14.46 lesson_freed (1.10 sn) · 17.35 lesson_wand_when (1.08 sn) · 18.76 soft_first

## PM_133 sandık (3 dokunuş, ödül anı)


## Kazanma ekranı (Jigo'nun sözü)

- 1. bölüm: balon yok
- 25. bölüm: "**25** tablo kurtuldu!" (kural 6)
