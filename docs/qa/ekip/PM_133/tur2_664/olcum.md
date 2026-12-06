# Yeni oyuncu testi: ölçümler

Build: Builds/publish/br  · 2026-12-06T16:49 · 390×844, 3x, dokunmatik, iPhone ajanı

| Bölüm | Tarz | Sonuç | Gösterme sn | Bölüm sn | Ders adımı | Erken geçen | Tekrar dene | Hareket | Şerit çıkan | Şerit HİÇ çıkmayan | Şerit doğuş ms (ort.) | Bırakınca kalma ms (ort. / en az) | Bırakınca tam opak ms (en az) | En uzun hareket sn | Hata | Yutulan dokunuş | Yerleşim çakışması | Font | Tahta kayması pt (ders=0 ile) | Kendi booster | Çekiç reddi | Metin aralığı en az sn | Tempo KRİTİK | İpucu | Kırmızı sn | Stok |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | düz itiş | sure_doldu | – | 150 | 3 | 0 | 0 | 66 | 0/0 | 0 (%0) | – | – / – | – | 0.3 | 0 | 0/66 | 0 | 0 | – | – | 0 | 1.12 | 0 | 0 | 1.7 1.7 1.7 1.7 1.7 1.7 1.7 1.6 1.7 1.7 1.7 1.7 1.6 1.7 1.7 1.7 1.7 1.7 1.7 1.7 1.7 1.7 1.7 1.7 1.6 1.6 1.7 1.6 1.7 1.7 1.7 1.7 1.6 1.7 1.7 1.7 1.7 1.6 1.6 1.7 1.6 1.7 1.6 1.7 1.7 1.7 1.7 1.7 1.7 1.7 1.7 1.7 1.7 1.7 1.7 1.7 1.7 1.7 1.7 1.7 1.7 1.7 1.7 1.7 | s999 w999 h999 c999 |
| 6 | düz itiş | kazandi | 28.8 | 63.9 | 3 | 0 | 0 | 25 | 24/24 | 0 (%0) | 118 | 359 / 291 | 304 | 0.9 | 0 | 0/1 | 0 | 0 | – | – | 0 | 1.10 | 0 | 1 | – | s999 w999 h999 c999 |
| 13 | düz itiş | kazandi | 38.8 | 71 | 6 | 0 | 0 | 24 | 23/23 | 0 (%0) | 66 | 383 / 226 | 308 | 0.9 | 0 | 0/1 | 0 | 0 | – | – | 1 | 1.08 | 0 | 1 | – | s999 w999 h999 c999 |
| 25 | düz itiş | kazandi | 36.1 | 58.8 | 3 | 0 | 0 | 16 | 15/15 | 0 (%0) | 74 | 331 / 48 | 304 | 0.4 | 0 | 0/1 | 0 | 0 | – | – | 0 | 1.09 | 0 | 1 | – | s999 w999 h999 c999 |

"Şerit çıkan": önceden çizili şerit olmayan hareketlerde, parmak inip kalktıktan 250 ms sonrasına kadar ekranda bir şerit (opaklık > %2) çizildi mi. Çizilmesi gözle görüldüğü anlamına gelmez (kısa, soluk olabilir); "HİÇ çıkmayan" o hareketlerde hiç şerit yok demek.
Kalma: parmak kalktıktan ekrandaki son şerit kaybolana kadar; sıradaki hareket 1 sn içinde başlarsa onun şeridiyle birleşir (üst sınır, şeridin kendi süresi değil).
Gösterme: bölüm açılışından uygulamanın başına (karartma kalktı); bölüm: açılıştan kazanmaya, oyuncunun okuma beklemeleri dahil. Erken geçen: 0,6 sn dolmadan bir dokunuşla geçen açıklama adımı (0 olmalı). Tekrar dene: uygulamada kaybedip başa dönme. En uzun hareket: parmak inişinden kalkışına (yavaş çekme ~1,3 sn; 3 sn üstü takılma).

## Ders adımları ve yazılar

**1. bölüm:**
- 4.1 sn · rehber: ""
- 12.78 sn · rehber: ""
- 18.88 sn · rehber: ""

**6. bölüm:**
- 4.13 sn · booster: "**MAKASI** seç!"
- 23.2 sn · surukle: "Şimdi **bunu** kaydır!"
- 26.72 sn · kural (dokun, 0.32 sn sınır): "Takılan parçaları açmak için **makası** kullan."

**13. bölüm:**
- 2.32 sn · kural (dokun, 0 sn sınır): "Bu bombanın yolu **kapalı**, açması uzun sürer."
- 10.17 sn · booster: "**ÇEKİCİ** seç!"
- 19.73 sn · booster_ret: "Bombaya vur."
- 27.64 sn · booster_hedef: "**Yolunu kapatanı** kır!"
- 33.07 sn · surukle: "Şimdi **bunu** kaydır!"
- 36.69 sn · kural (dokun, 0.5 sn sınır): "Yolu kapatan parçayı kırmak için **çekici** kullan."

**25. bölüm:**
- 1.85 sn · booster: "**DEĞNEĞİ** seç!"
- 30.91 sn · surukle: "Şimdi **bunu** kaydır!"
- 34.15 sn · kural (dokun, 0.55 sn sınır): "Bir bölge sıkışınca **değneği** kullan."

## PM_131 sıfır tolerans: dokunma, yerleşim, font

- Bulgu yok (yutulan dokunuş 0, yerleşim çakışması 0, eksik harf 0).

## PM_133 tempo: sonuç bitti → yeni metin (≥ 1,0 sn; altı KRİTİK)

- Bulgu yok: her yeni metin sonuç bittikten ≥ 1,0 sn sonra.
- 1. bölüm (düz): -3.66 intro · 7.34 guide0 · 17.92 guide1 (1.12 sn)
- 6. bölüm (düz): -1.61 lesson_scissors · 22.83 lesson_freed (1.10 sn) · 26.37 lesson_scissors_when (1.10 sn) · 28.07 soft_first
- 13. bölüm (düz): -0.08 lesson_hammer_intro · 5.85 lesson_hammer · 15.79 lesson_hammer_bomb · 23.63 refuse (1.08 sn) · 25.29 lesson_hammer_target · 32.93 lesson_freed (1.12 sn) · 36.2 lesson_hammer_when (1.08 sn) · 38.06 soft_first
- 25. bölüm (düz): -0.99 lesson_wand · 30.6 lesson_freed (1.11 sn) · 33.98 lesson_wand_when (1.09 sn) · 35.45 soft_first

## PM_133 sandık (3 dokunuş, ödül anı)


## Kazanma ekranı (Jigo'nun sözü)

- 1. bölüm: sure_doldu
- 6. bölüm: balon yok
- 13. bölüm: balon yok
- 25. bölüm: "**25** tablo kurtuldu!" (kural 6)
