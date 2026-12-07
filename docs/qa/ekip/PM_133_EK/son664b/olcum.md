# Yeni oyuncu testi: ölçümler

Build: C:/Users/zeydt/AppData/Local/Temp/claude/s/302388474280/b4/br  · 2026-12-07T06:13 · 390×844, 3x, dokunmatik, iPhone ajanı

| Bölüm | Tarz | Sonuç | Gösterme sn | Bölüm sn | Ders adımı | Erken geçen | Tekrar dene | Hareket | Şerit çıkan | Şerit HİÇ çıkmayan | Şerit doğuş ms (ort.) | Bırakınca kalma ms (ort. / en az) | Bırakınca tam opak ms (en az) | En uzun hareket sn | Hata | Yutulan dokunuş | Yerleşim çakışması | Font | Tahta kayması pt (ders=0 ile) | Kendi booster | Çekiç reddi | Metin aralığı en az sn | Tempo KRİTİK | İpucu | Kırmızı sn | Stok |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | düz itiş | kazandi | – | 31.1 | 5 | 0 | 0 | 12 | 7/7 | 0 (%0) | 34 | 307 / 294 | 316 | 0.2 | 0 | 0/5 | 0 | 0 | 0 | – | 0 | 1.08 | 0 | 1 | 1.7 | s999 w999 h999 c999 |
| 1 | sabırsız | kazandi | – | 33 | 5 | 0 | 0 | 12 | 7/7 | 0 (%0) | 31 | 301 / 293 | 315 | 0.2 | 0 | 0/5 | 0 | 0 | 0 | – | 0 | 1.08 | 0 | 1 | 1.7 | s999 w999 h999 c999 |
| 7 | düz itiş | kazandi | 16.8 | 31.6 | 4 | 0 | 0 | 15 | 12/12 | 0 (%0) | 32 | 300 / 277 | 316 | 0.2 | 0 | 0/3 | 0 | 0 | 0 | – | 0 | 1.10 | 0 | 0 | 1.7 | s999 w999 h999 c999 |
| 7 | sabırsız | kazandi | 15.3 | 31.4 | 4 | 0 | 0 | 15 | 12/12 | 0 (%0) | 53 | 298 / 45 | 314 | 0.4 | 0 | 0/3 | 0 | 0 | 0 | – | 0 | 1.08 | 0 | 0 | 1.7 | s999 w999 h999 c999 |
| 25 | düz itiş | kazandi | 25.5 | 43.7 | 4 | 0 | 0 | 17 | 15/15 | 0 (%0) | 51 | 316 / 261 | 316 | 0.2 | 0 | 0/2 | 0 | 0 | 0 | – | 0 | 1.08 | 0 | 1 | 1.3 | s999 w999 h999 c999 |
| 25 | sabırsız | kazandi | 25.4 | 43.6 | 4 | 0 | 0 | 17 | 15/15 | 0 (%0) | 53 | 315 / 279 | 314 | 0.2 | 0 | 0/2 | 0 | 0 | 0 | – | 0 | 1.08 | 0 | 1 | 1.7 | s999 w999 h999 c999 |

"Şerit çıkan": önceden çizili şerit olmayan hareketlerde, parmak inip kalktıktan 250 ms sonrasına kadar ekranda bir şerit (opaklık > %2) çizildi mi. Çizilmesi gözle görüldüğü anlamına gelmez (kısa, soluk olabilir); "HİÇ çıkmayan" o hareketlerde hiç şerit yok demek.
Kalma: parmak kalktıktan ekrandaki son şerit kaybolana kadar; sıradaki hareket 1 sn içinde başlarsa onun şeridiyle birleşir (üst sınır, şeridin kendi süresi değil).
Gösterme: bölüm açılışından uygulamanın başına (karartma kalktı); bölüm: açılıştan kazanmaya, oyuncunun okuma beklemeleri dahil. Erken geçen: 0,6 sn dolmadan bir dokunuşla geçen açıklama adımı (0 olmalı). Tekrar dene: uygulamada kaybedip başa dönme. En uzun hareket: parmak inişinden kalkışına (yavaş çekme ~1,3 sn; 3 sn üstü takılma).

## Ders adımları ve yazılar

**1. bölüm:**
- 1.4 sn · rehber: ""
- 3.86 sn · rehber: ""
- 7.86 sn · rehber: ""
- 15.51 sn · rehber: ""
- 17.32 sn · rehber: ""

**7. bölüm:**
- 1.49 sn · goster (dokun, 2.63 sn sınır): "Bu ikisi **ZİNCİRLİ**. Birlikte hareket ederler."
- 6.04 sn · hata: "Bunu **sağa** kaydırmayı dene."
- 11.42 sn · surukle: "Önce **bunun** yolunu aç."
- 14.34 sn · surukle: "Şimdi ikisi **BİRLİKTE** çıkar!"

**25. bölüm:**
- 1.58 sn · hata: "**Bunu** kaydırmayı dene."
- 7.71 sn · booster: "**DEĞNEĞİ** seç!"
- 20.77 sn · surukle: "Şimdi **bunu** kaydır!"
- 23.66 sn · kural (dokun, 0.57 sn sınır): "Bir bölge sıkışınca **değneği** kullan."

## PM_131 sıfır tolerans: dokunma, yerleşim, font

- Bulgu yok (yutulan dokunuş 0, yerleşim çakışması 0, eksik harf 0).

## PM_133 tempo: sonuç bitti → yeni metin (≥ 1,0 sn; altı KRİTİK)

- Bulgu yok: her yeni metin sonuç bittikten ≥ 1,0 sn sonra.
- 1. bölüm (düz): -1.19 intro · 3.29 guide0 · 7.81 guide1 (1.10 sn) · 13.55 stuck (1.10 sn) · 15.96 guide2 · 21.23 soft_first (1.08 sn)
- 7. bölüm (düz): -0.14 chain_intro · 4.24 chain_try · 10.08 stuck (1.10 sn) · 11.31 chain_open · 14.3 chain_go (1.10 sn)
- 25. bölüm (düz): -0.05 lesson_wand_try · 5.27 stuck (1.10 sn) · 7.7 lesson_wand · 20.74 lesson_freed (1.10 sn) · 23.63 lesson_wand_when (1.08 sn) · 25.03 soft_first

## PM_133 sandık (3 dokunuş, ödül anı)


## Kazanma ekranı (Jigo'nun sözü)

- 1. bölüm: balon yok
- 7. bölüm: balon yok
- 25. bölüm: "**25** tablo kurtuldu!" (kural 6)
