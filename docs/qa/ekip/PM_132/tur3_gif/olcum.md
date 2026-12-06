# Yeni oyuncu testi: ölçümler

Build: Builds/publish/br  · 2026-12-06T12:55 · 390×844, 3x, dokunmatik, iPhone ajanı

| Bölüm | Tarz | Sonuç | Gösterme sn | Bölüm sn | Ders adımı | Erken geçen | Tekrar dene | Hareket | Şerit çıkan | Şerit HİÇ çıkmayan | Şerit doğuş ms (ort.) | Bırakınca kalma ms (ort. / en az) | Bırakınca tam opak ms (en az) | En uzun hareket sn | Hata | Yutulan dokunuş | Yerleşim çakışması | Font | Tahta kayması pt (ders=0 ile) | Kendi booster | Çekiç reddi |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 7 | düz itiş | kazandi | 13.1 | 28.6 | 4 | 0 | 0 | 15 | 12/12 | 0 (%0) | 32 | 305 / 293 | 308 | 0.2 | 0 | 0/3 | 0 | 0 | 0 | – | 0 |
| 13 | düz itiş | kazandi | 16.9 | 47.2 | 5 | 0 | 0 | 23 | 22/22 | 0 (%0) | 31 | 305 / 295 | 316 | 0.2 | 0 | 0/1 | 0 | 0 | 0 | hammer @18.9 sn | 1 |

"Şerit çıkan": önceden çizili şerit olmayan hareketlerde, parmak inip kalktıktan 250 ms sonrasına kadar ekranda bir şerit (opaklık > %2) çizildi mi. Çizilmesi gözle görüldüğü anlamına gelmez (kısa, soluk olabilir); "HİÇ çıkmayan" o hareketlerde hiç şerit yok demek.
Kalma: parmak kalktıktan ekrandaki son şerit kaybolana kadar; sıradaki hareket 1 sn içinde başlarsa onun şeridiyle birleşir (üst sınır, şeridin kendi süresi değil).
Gösterme: bölüm açılışından uygulamanın başına (karartma kalktı); bölüm: açılıştan kazanmaya, oyuncunun okuma beklemeleri dahil. Erken geçen: 0,6 sn dolmadan bir dokunuşla geçen açıklama adımı (0 olmalı). Tekrar dene: uygulamada kaybedip başa dönme. En uzun hareket: parmak inişinden kalkışına (yavaş çekme ~1,3 sn; 3 sn üstü takılma).

## Ders adımları ve yazılar

**7. bölüm:**
- 1.5 sn · goster (dokun, 2.63 sn sınır): "Bu ikisi **ZİNCİRLİ**. Birlikte hareket ederler."
- 4.81 sn · hata: "Bunu **sağa** kaydırmayı dene."
- 7.64 sn · surukle: "Önce **bunun** yolunu aç."
- 10.44 sn · surukle: "Şimdi ikisi **BİRLİKTE** çıkar!"

**13. bölüm:**
- 1.54 sn · kural (dokun, 0 sn sınır): "Bu bombanın yolu **kapalı**, açması uzun sürer."
- 3.82 sn · booster: "**ÇEKİCİ** seç!"
- 6.98 sn · booster_ret: "Bombaya vur."
- 10.89 sn · booster_hedef: "**Yolunu kapatanı** kır!"
- 14.5 sn · surukle: "Şimdi **bombayı** çıkar!"

## PM_131 sıfır tolerans: dokunma, yerleşim, font

- Bulgu yok (yutulan dokunuş 0, yerleşim çakışması 0, eksik harf 0).

## Kazanma ekranı (Jigo'nun sözü)

- 7. bölüm: balon yok
- 13. bölüm: balon yok
