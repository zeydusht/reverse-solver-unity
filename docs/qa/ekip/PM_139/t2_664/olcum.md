# Yeni oyuncu testi: ölçümler

Build: Builds/publish/br  · 2026-12-10T10:37 · 390×844, 3x, dokunmatik, iPhone ajanı

| Bölüm | Tarz | Sonuç | Gösterme sn | Bölüm sn | Ders adımı | Erken geçen | Tekrar dene | Hareket | Şerit çıkan | Şerit HİÇ çıkmayan | Şerit doğuş ms (ort.) | Bırakınca kalma ms (ort. / en az) | Bırakınca tam opak ms (en az) | En uzun hareket sn | Hata | Yutulan dokunuş | Yerleşim çakışması | Font | Tahta kayması pt (ders=0 ile) | Kendi booster | Çekiç reddi | Metin aralığı en az sn | Tempo KRİTİK | İpucu | Kırmızı sn | Stok |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 7 | düz itiş | kazandi | 13.5 | 28.3 | 4 | 0 | 0 | 15 | 12/12 | 0 (%0) | 33 | 304 / 296 | 316 | 0.2 | 0 | 0/3 | 0 | 0 | 0 | – | 0 | 1.10 | 0 | 0 | 0.9 | s999 w999 h999 c999 |
| 7 | sabırsız | kazandi | 13.5 | 28.6 | 4 | 0 | 0 | 15 | 12/12 | 0 (%0) | 32 | 300 / 263 | 316 | 0.2 | 0 | 0/3 | 0 | 0 | 0 | – | 0 | 1.08 | 0 | 0 | 0.9 | s999 w999 h999 c999 |
| 10 | düz itiş | kazandi | – | 40.1 | 0 | 0 | 0 | 34 | 34/34 | 0 (%0) | 57 | 329 / 281 | 309 | 0.2 | 0 | 0/0 | 0 | 0 | 0 | – | 0 | – | 0 | 0 | – | s999 w999 h999 c999 |
| 10 | sabırsız | kazandi | – | 40.3 | 0 | 0 | 0 | 34 | 34/34 | 0 (%0) | 48 | 321 / 294 | 316 | 0.2 | 0 | 0/0 | 0 | 0 | 0 | – | 0 | – | 0 | 0 | – | s999 w999 h999 c999 |
| 39 | düz itiş | kazandi | – | 70.9 | 0 | 0 | 0 | 62 | 62/62 | 0 (%0) | 59 | 382 / 297 | 308 | 0.2 | 0 | 0/0 | 0 | 0 | 0 | – | 0 | – | 0 | 0 | – | s999 w999 h999 c999 |
| 39 | sabırsız | kazandi | – | 72.3 | 0 | 0 | 0 | 62 | 62/62 | 0 (%0) | 32 | 360 / 297 | 311 | 0.2 | 0 | 0/0 | 0 | 0 | 0 | – | 0 | – | 0 | 0 | – | s999 w999 h999 c999 |

"Şerit çıkan": önceden çizili şerit olmayan hareketlerde, parmak inip kalktıktan 250 ms sonrasına kadar ekranda bir şerit (opaklık > %2) çizildi mi. Çizilmesi gözle görüldüğü anlamına gelmez (kısa, soluk olabilir); "HİÇ çıkmayan" o hareketlerde hiç şerit yok demek.
Kalma: parmak kalktıktan ekrandaki son şerit kaybolana kadar; sıradaki hareket 1 sn içinde başlarsa onun şeridiyle birleşir (üst sınır, şeridin kendi süresi değil).
Gösterme: bölüm açılışından uygulamanın başına (karartma kalktı); bölüm: açılıştan kazanmaya, oyuncunun okuma beklemeleri dahil. Erken geçen: 0,6 sn dolmadan bir dokunuşla geçen açıklama adımı (0 olmalı). Tekrar dene: uygulamada kaybedip başa dönme. En uzun hareket: parmak inişinden kalkışına (yavaş çekme ~1,3 sn; 3 sn üstü takılma).

## Ders adımları ve yazılar

**7. bölüm:**
- 1.38 sn · goster (dokun, 0.86 sn sınır): "Bu ikisi **ZİNCİRLİ**. Birlikte hareket ederler."
- 3.32 sn · hata: "Bunu **sağa** kaydırmayı dene."
- 7.56 sn · surukle: "Önce **bunun** yolunu aç."
- 10.46 sn · surukle: "Şimdi ikisi **BİRLİKTE** çıkar!"

## PM_131 sıfır tolerans: dokunma, yerleşim, font

- Bulgu yok (yutulan dokunuş 0, yerleşim çakışması 0, eksik harf 0).

## PM_133 tempo: sonuç bitti → yeni metin (≥ 1,0 sn; altı KRİTİK)

- Bulgu yok: her yeni metin sonuç bittikten ≥ 1,0 sn sonra.
- 7. bölüm (düz): -0.13 chain_intro · 2.73 chain_try · 6.63 stuck (1.10 sn) · 7.55 chain_open · 10.45 chain_go (1.10 sn)

## PM_133 sandık (3 dokunuş, ödül anı)


## Kazanma ekranı (Jigo'nun sözü)

- 7. bölüm: balon yok
- 10. bölüm: balon yok
- 39. bölüm: "Zor bölümü **hiç takılmadan** geçtin!" (kural 3)
