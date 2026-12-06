# Yeni oyuncu testi: ölçümler

Build: C:/Users/zeydt/AppData/Local/Temp/claude/s/895003324429/scratchpad/ghp131 magaza/ · 2026-12-06T10:36 · 390×844, 3x, dokunmatik, iPhone ajanı

| Bölüm | Tarz | Sonuç | Gösterme sn | Bölüm sn | Ders adımı | Erken geçen | Tekrar dene | Hareket | Şerit çıkan | Şerit HİÇ çıkmayan | Şerit doğuş ms (ort.) | Bırakınca kalma ms (ort. / en az) | Bırakınca tam opak ms (en az) | En uzun hareket sn | Hata | Yutulan dokunuş | Yerleşim çakışması | Font | Tahta kayması pt (ders=0 ile) | Kendi booster | Çekiç reddi |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | düz itiş | sure_doldu | – | 4.4 | 1 | 0 | 0 | 0 | 0/0 | 0 (%0) | – | – / – | – | – | 0 | 0/0 | 0 | 0 | – | – | 0 |
| 3 | düz itiş | sure_doldu | – | 5.4 | 1 | 0 | 0 | 0 | 0/0 | 0 (%0) | – | – / – | – | – | 0 | 0/0 | 0 | 0 | – | – | 0 |
| 6 | düz itiş | sure_doldu | – | 4.7 | 1 | 0 | 0 | 0 | 0/0 | 0 (%0) | – | – / – | – | – | 0 | 0/0 | 0 | 0 | – | – | 0 |
| 7 | düz itiş | sure_doldu | – | 4.5 | 2 | 0 | 0 | 0 | 0/0 | 0 (%0) | – | – / – | – | – | 0 | 0/0 | 0 | 0 | – | – | 0 |
| 11 | düz itiş | sure_doldu | – | 4.8 | 2 | 0 | 0 | 0 | 0/0 | 0 (%0) | – | – / – | – | – | 0 | 0/0 | 0 | 0 | – | – | 0 |
| 13 | düz itiş | sure_doldu | – | 5.1 | 1 | 0 | 0 | 0 | 0/0 | 0 (%0) | – | – / – | – | – | 0 | 0/0 | 0 | 0 | – | – | 0 |
| 18 | düz itiş | sure_doldu | – | 4.8 | 1 | 0 | 0 | 0 | 0/0 | 0 (%0) | – | – / – | – | – | 0 | 0/0 | 0 | 0 | – | – | 0 |
| 21 | düz itiş | sure_doldu | – | 4.3 | 1 | 0 | 0 | 1 | 0/0 | 0 (%0) | – | – / – | – | 0.2 | 0 | 1/1 | 0 | 0 | – | – | 0 |
| 25 | düz itiş | sure_doldu | – | 6.5 | 1 | 0 | 0 | 0 | 0/0 | 0 (%0) | – | – / – | – | – | 0 | 0/0 | 0 | 0 | – | – | 0 |

"Şerit çıkan": önceden çizili şerit olmayan hareketlerde, parmak inip kalktıktan 250 ms sonrasına kadar ekranda bir şerit (opaklık > %2) çizildi mi. Çizilmesi gözle görüldüğü anlamına gelmez (kısa, soluk olabilir); "HİÇ çıkmayan" o hareketlerde hiç şerit yok demek.
Kalma: parmak kalktıktan ekrandaki son şerit kaybolana kadar; sıradaki hareket 1 sn içinde başlarsa onun şeridiyle birleşir (üst sınır, şeridin kendi süresi değil).
Gösterme: bölüm açılışından uygulamanın başına (karartma kalktı); bölüm: açılıştan kazanmaya, oyuncunun okuma beklemeleri dahil. Erken geçen: 0,6 sn dolmadan bir dokunuşla geçen açıklama adımı (0 olmalı). Tekrar dene: uygulamada kaybedip başa dönme. En uzun hareket: parmak inişinden kalkışına (yavaş çekme ~1,3 sn; 3 sn üstü takılma).

## Ders adımları ve yazılar

**1. bölüm:**
- 1.64 sn · rehber: ""

**3. bölüm:**
- 2.46 sn · goster (dokun, 0 sn sınır) · sahne kilit: "Bu parça **KİLİTLİ**. Kilit açılmadan çıkamaz."

**6. bölüm:**
- 1.65 sn · booster: "**MAKASI** seç!"

**7. bölüm:**
- 1.4 sn · goster (dokun, 0.94 sn sınır): "Bu ikisi **ZİNCİRLİ**. Birlikte hareket ederler."
- 3.46 sn · hata: "Bunu kaydırmayı dene."

**11. bölüm:**
- 1.54 sn · goster (dokun, 0.92 sn sınır) · sahne bomba: "Bunlar **BOMBA**. Her hamlede sayıları **1 azalır**."
- 3.85 sn · goster (dokun, 0 sn sınır) · sahne bomba: "**0** olmadan bombalı parçayı tahtadan çıkarmalısın!"

**13. bölüm:**
- 1.59 sn · booster: "**ÇEKİCİ** seç!"

**18. bölüm:**
- 1.37 sn · booster: "**SAATİ** seç!"

**21. bölüm:**
- 1.37 sn · hata: "Bu parçayı **DUVARA** doğru kaydır."

**25. bölüm:**
- 1.32 sn · booster: "**DEĞNEĞİ** seç!"

## PM_131 sıfır tolerans: dokunma, yerleşim, font

- KRİTİK dokunma: 21. bölüm düz itiş, adım wall_try: parça 19 basıldı, sürükleme başlamadı (üstte: –; tutulan yok)

## Kazanma ekranı (Jigo'nun sözü)

- 1. bölüm: sure_doldu
- 3. bölüm: sure_doldu
- 6. bölüm: sure_doldu
- 7. bölüm: sure_doldu
- 11. bölüm: sure_doldu
- 13. bölüm: sure_doldu
- 18. bölüm: sure_doldu
- 21. bölüm: sure_doldu
- 25. bölüm: sure_doldu
