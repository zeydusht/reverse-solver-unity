# Yeni oyuncu testi: ölçümler

Build: Builds/publish/br  · 2026-12-10T21:57 · 390×844, 3x, dokunmatik, iPhone ajanı

| Bölüm | Tarz | Sonuç | Gösterme sn | Bölüm sn | Ders adımı | Erken geçen | Tekrar dene | Hareket | Şerit çıkan | Şerit HİÇ çıkmayan | Şerit doğuş ms (ort.) | Bırakınca kalma ms (ort. / en az) | Bırakınca tam opak ms (en az) | En uzun hareket sn | Hata | Yutulan dokunuş | Yerleşim çakışması | Font | Tahta kayması pt (ders=0 ile) | Kendi booster | Çekiç reddi | Metin aralığı en az sn | Tempo KRİTİK | İpucu | Kırmızı sn | Stok |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | hızlı fiske | kazandi | – | 32.4 | 5 | 0 | 0 | 10 | 7/7 | 0 (%0) | 73 | 400 / 335 | 304 | 0.1 | 0 | 0/3 | 0 | 0 | 0 | – | 0 | 0.06 | 0 | 1 | – | s999 w999 h999 c999 |
| 3 | hızlı fiske | kazandi | 23.4 | 36.1 | 6 | 0 | 0 | 17 | 12/12 | 0 (%0) | 71 | 411 / 352 | 304 | 0.2 | 0 | 0/5 | 0 | 0 | 0 | – | 0 | 0.08 | 0 | 0 | – | s999 w999 h999 c999 |
| 6 | hızlı fiske | kazandi | 19 | 43.5 | 3 | 0 | 0 | 25 | 24/24 | 0 (%0) | 57 | 395 / 342 | 312 | 0.1 | 0 | 0/1 | 0 | 0 | 0 | – | 0 | 0.09 | 0 | 0 | – | s999 w999 h999 c999 |
| 7 | hızlı fiske | kazandi | 11.3 | 23.9 | 4 | 0 | 0 | 15 | 12/12 | 0 (%0) | 65 | 404 / 358 | 309 | 0.1 | 0 | 0/3 | 0 | 0 | 0 | – | 0 | 0.10 | 0 | 0 | – | s999 w999 h999 c999 |
| 11 | hızlı fiske | kazandi | 11.1 | 27.1 | 5 | 0 | 0 | 16 | 14/14 | 0 (%0) | 60 | 389 / 344 | 312 | 0.1 | 0 | 0/2 | 0 | 0 | 0 | – | 0 | 0.08 | 0 | 0 | – | s999 w999 h999 c999 |
| 13 | hızlı fiske | kazandi | 21.1 | 42.7 | 6 | 0 | 0 | 24 | 23/23 | 0 (%0) | 52 | 391 / 358 | 315 | 0.1 | 0 | 0/1 | 0 | 0 | 0 | – | 1 | 0.08 | 0 | 0 | – | s999 w999 h999 c999 |
| 18 | hızlı fiske | kazandi | 18 | 30 | 4 | 0 | 0 | 16 | 16/16 | 0 (%0) | 52 | 382 / 342 | 314 | 0.1 | 0 | 0/4 | 0 | 0 | 0 | – | 0 | 0.08 | 0 | 0 | – | s999 w999 h999 c999 |
| 21 | hızlı fiske | kazandi | 11.8 | 30 | 3 | 0 | 0 | 21 | 19/20 | 1 (%5) | 42 | 381 / 343 | 304 | 0.1 | 0 | 0/2 | 0 | 0 | 0 | – | 0 | 0.09 | 0 | 0 | – | s999 w999 h999 c999 |
| 25 | hızlı fiske | kazandi | 12.1 | 32.7 | 3 | 0 | 0 | 17 | 15/15 | 0 (%0) | 33 | 375 / 364 | 316 | 0.1 | 0 | 0/2 | 0 | 0 | 0 | wand @14.2 sn | 0 | 0.08 | 0 | 0 | – | s999 w999 h999 c999 |

"Şerit çıkan": önceden çizili şerit olmayan hareketlerde, parmak inip kalktıktan 250 ms sonrasına kadar ekranda bir şerit (opaklık > %2) çizildi mi. Çizilmesi gözle görüldüğü anlamına gelmez (kısa, soluk olabilir); "HİÇ çıkmayan" o hareketlerde hiç şerit yok demek.
Kalma: parmak kalktıktan ekrandaki son şerit kaybolana kadar; sıradaki hareket 1 sn içinde başlarsa onun şeridiyle birleşir (üst sınır, şeridin kendi süresi değil).
Gösterme: bölüm açılışından uygulamanın başına (karartma kalktı); bölüm: açılıştan kazanmaya, oyuncunun okuma beklemeleri dahil. Erken geçen: 0,6 sn dolmadan bir dokunuşla geçen açıklama adımı (0 olmalı). Tekrar dene: uygulamada kaybedip başa dönme. En uzun hareket: parmak inişinden kalkışına (yavaş çekme ~1,3 sn; 3 sn üstü takılma).

## Ders adımları ve yazılar

## PM_131 sıfır tolerans: dokunma, yerleşim, font

- Bulgu yok (yutulan dokunuş 0, yerleşim çakışması 0, eksik harf 0).

## PM_140 tempo: sonuç bitti → yeni metin (≤ 0,3 sn; üstü ya da sonuç sırasında KRİTİK)

- Bulgu yok: her yeni metin sonuç bittikten sonra, ≤ 0,3 sn içinde.
- Listedeki sayı son sonucun bitişinden bu yana. Hamlenin getirmediği yazılarda (saat dersinde donmanın bitişi, değneğin reddi) yalnız bilgi; ölçüt oyunun ölçerindeki aralık (Ders temposu tablosu).

## PM_133 sandık (3 dokunuş, ödül anı)


## Kazanma ekranı (Jigo'nun sözü)


## Ders temposu (PM_140, oyunun ölçeri, &qa=1)

| Bölüm | Tarz | Ölü sn | Neden (sn) | Tepki sn | Ölü + tepki | Açılış donması sn | Zorunlu sn | Dokun sn | Serbest sn | En uzun aralık sn | Başka parça: çıktı / olmadı | Gösterim sn | Kalan süre | Uygulamada ipucu |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | hızlı fiske | 0.61 | bekle 0.33, takildi 0.28 | 0.17 | 0.78 | 3.55 | 10.6 | 9.5 | 0.0 | 0.24 | – | – | 114 | yok |
| 3 | hızlı fiske | 0.89 | kurulus 0.17, takildi 0.45, bekle 0.27 | 0.43 | 1.32 | 3.82 | 5.2 | 6.0 | 6.9 | 0.10 | – | 23.4 | 37 | yok |
| 6 | hızlı fiske | 0.33 | kurulus 0.14, bekle 0.19 | 0.57 | 0.90 | 3.80 | 7.8 | 2.3 | 3.4 | 0.09 | – | 19 | 61 | yok |
| 7 | hızlı fiske | 0.30 | kurulus 0.11, takildi 0.10, bekle 0.10 | 0.17 | 0.47 | 0.96 | 3.8 | 3.9 | 1.5 | 0.10 | – | 11.3 | 33 | yok |
| 11 | hızlı fiske | 0.24 | kurulus 0.16, bekle 0.08 | 0.17 | 0.41 | 3.21 | 3.4 | 6.2 | 0.0 | 0.08 | – | 11.1 | 41 | yok |
| 13 | hızlı fiske | 0.78 | kurulus 0.20, bekle 0.27, kapi 0.32 | 0.53 | 1.31 | 2.95 | 7.5 | 6.3 | 3.2 | 0.10 | – | 21.1 | 64 | yok |
| 18 | hızlı fiske | 0.34 | kurulus 0.13, bekle 0.20 | 0.00 | 0.34 | 2.17 | 2.0 | 4.1 | 9.0 | 0.20 | – | 18 | 19 | yok |
| 21 | hızlı fiske | 0.30 | kurulus 0.21, takildi 0.10 | 0.00 | 0.30 | 1.55 | 7.2 | 3.2 | 0.0 | 0.09 | – | 11.8 | 53 | yok |
| 25 | hızlı fiske | 0.33 | kurulus 0.16, takildi 0.08, bekle 0.08 | 0.12 | 0.45 | 1.21 | 7.0 | 0.0 | 1.8 | 0.08 | – | 12.1 | 40 | yok |

- **Ölü:** dokunuşların hiçbiri işe yaramıyor ve oyuncunun hamlesi oynamıyor.
- **Açılış donması:** 0,25 sn’den uzun kareler. Hepsi ilk adımda, sayfa yeni açılmışken: taze sayfada doğrudan bağlantıyla açılan bölümün ilk çizimi (ders kapalıyken de aynı, oyunun kendi işi 15 ms) ve testçinin ilk ekran görüntüleri. Ders ölüsüne katılmaz.
- **Tepki:** engelin hamleye cevabı (kilidin kırılması, çıkıntının erimesi, patlama, reddin sarsılması). Hamle animasyonunun parçası sayılır (plan, Codex 2), ölüye katılmaz; "Ölü + tepki" ikisinin toplamı.
- **Zorunlu:** yalnız adımın parçası.
- **Dokun:** dokunuş geçiriyor.
- **Aralık:** hamlenin animasyonu bittikten sonra yeni yazıya kadar.
- **Başka parça:** sabırsız tarz her ders adımında önce başka bir parçayı itti.
