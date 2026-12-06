# Yeni oyuncu testi: ölçümler

Build: Builds/publish/br  · 2026-12-06T17:25 · 390×844, 3x, dokunmatik, iPhone ajanı

| Bölüm | Tarz | Sonuç | Gösterme sn | Bölüm sn | Ders adımı | Erken geçen | Tekrar dene | Hareket | Şerit çıkan | Şerit HİÇ çıkmayan | Şerit doğuş ms (ort.) | Bırakınca kalma ms (ort. / en az) | Bırakınca tam opak ms (en az) | En uzun hareket sn | Hata | Yutulan dokunuş | Yerleşim çakışması | Font | Tahta kayması pt (ders=0 ile) | Kendi booster | Çekiç reddi | Metin aralığı en az sn | Tempo KRİTİK | İpucu | Kırmızı sn | Stok |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 6 | düz itiş | kazandi | 24.8 | 54.7 | 3 | 0 | 0 | 25 | 24/24 | 0 (%0) | 72 | 333 / 295 | 304 | 0.2 | 0 | 0/1 | 0 | 0 | – | – | 0 | 1.07 | 0 | 1 | – | s999 w999 h999 c999 |
| 6 | hızlı fiske | kazandi | 17.3 | 39.4 | 3 | 0 | 0 | 25 | 24/24 | 0 (%0) | 45 | 384 / 360 | 314 | 0.1 | 0 | 0/1 | 0 | 0 | – | – | 0 | 1.08 | 0 | 1 | – | s999 w999 h999 c999 |
| 7 | düz itiş | kazandi | 23.9 | 40.3 | 4 | 0 | 0 | 15 | 12/12 | 0 (%0) | 52 | 315 / 245 | 313 | 0.5 | 0 | 0/3 | 0 | 0 | – | – | 0 | 1.07 | 0 | 0 | 1.3 | s999 w999 h999 c999 |
| 7 | hızlı fiske | kazandi | 16.6 | 28.9 | 4 | 0 | 0 | 15 | 12/12 | 0 (%0) | 62 | 405 / 361 | 314 | 0.1 | 0 | 0/3 | 0 | 0 | – | – | 0 | 1.08 | 0 | 0 | 1.3 | s999 w999 h999 c999 |
| 11 | düz itiş | kazandi | 23.7 | 42.2 | 5 | 0 | 0 | 16 | 14/14 | 0 (%0) | 49 | 319 / 280 | 304 | 0.2 | 0 | 0/2 | 0 | 0 | – | – | 0 | 1.10 | 0 | 0 | – | s999 w999 h999 c999 |
| 11 | hızlı fiske | kazandi | 14.1 | 28 | 5 | 0 | 0 | 16 | 14/14 | 0 (%0) | 40 | 378 / 359 | 312 | 0.1 | 0 | 0/2 | 0 | 0 | – | – | 0 | 1.08 | 0 | 0 | – | s999 w999 h999 c999 |

"Şerit çıkan": önceden çizili şerit olmayan hareketlerde, parmak inip kalktıktan 250 ms sonrasına kadar ekranda bir şerit (opaklık > %2) çizildi mi. Çizilmesi gözle görüldüğü anlamına gelmez (kısa, soluk olabilir); "HİÇ çıkmayan" o hareketlerde hiç şerit yok demek.
Kalma: parmak kalktıktan ekrandaki son şerit kaybolana kadar; sıradaki hareket 1 sn içinde başlarsa onun şeridiyle birleşir (üst sınır, şeridin kendi süresi değil).
Gösterme: bölüm açılışından uygulamanın başına (karartma kalktı); bölüm: açılıştan kazanmaya, oyuncunun okuma beklemeleri dahil. Erken geçen: 0,6 sn dolmadan bir dokunuşla geçen açıklama adımı (0 olmalı). Tekrar dene: uygulamada kaybedip başa dönme. En uzun hareket: parmak inişinden kalkışına (yavaş çekme ~1,3 sn; 3 sn üstü takılma).

## Ders adımları ve yazılar

**6. bölüm:**
- 2.57 sn · booster: "**MAKASI** seç!"
- 18.96 sn · surukle: "Şimdi **bunu** kaydır!"
- 22.43 sn · kural (dokun, 0.52 sn sınır): "Takılan parçaları açmak için **makası** kullan."

**7. bölüm:**
- 7.06 sn · goster (dokun, 2.25 sn sınır): "Bu ikisi **ZİNCİRLİ**. Birlikte hareket ederler."
- 10.75 sn · hata: "Bunu **sağa** kaydırmayı dene."
- 16.69 sn · surukle: "Önce **bunun** yolunu aç."
- 20.61 sn · surukle: "Şimdi ikisi **BİRLİKTE** çıkar!"

**11. bölüm:**
- 1.45 sn · goster (dokun, 2.51 sn sınır) · sahne bomba: "Bunlar **BOMBA**. Her hamlede sayıları **1 azalır**."
- 11.23 sn · goster (dokun, 0 sn sınır) · sahne bomba: "**0** olmadan bombalı parçayı tahtadan çıkarmalısın!"
- 14.86 sn · surukle: "Bu bombanın **yolunu aç**."
- 19.04 sn · goster (dokun, 0.37 sn sınır) · sahne titre: "Gördün mü? **İkisi de** azaldı."
- 21.09 sn · surukle: "Yolu açık. **BOMBAYI** çıkar!"

## PM_131 sıfır tolerans: dokunma, yerleşim, font

- Bulgu yok (yutulan dokunuş 0, yerleşim çakışması 0, eksik harf 0).

## PM_133 tempo: sonuç bitti → yeni metin (≥ 1,0 sn; altı KRİTİK)

- Bulgu yok: her yeni metin sonuç bittikten ≥ 1,0 sn sonra.
- 6. bölüm (düz): -0.14 lesson_scissors · 18.54 lesson_freed (1.07 sn) · 22.32 lesson_scissors_when (1.08 sn) · 24.05 soft_first
- 7. bölüm (düz): -0.36 chain_intro · 9.56 chain_try · 15.28 stuck (1.07 sn) · 16.51 chain_open · 20.5 chain_go (1.07 sn)
- 11. bölüm (düz): -0.1 bomb_lesson · 5.65 bomb_rule · 12.67 bomb_try · 18.77 bomb_both (1.10 sn) · 19.99 bomb_go

## PM_133 sandık (3 dokunuş, ödül anı)


## Kazanma ekranı (Jigo'nun sözü)

- 6. bölüm: balon yok
- 7. bölüm: balon yok
- 11. bölüm: balon yok
