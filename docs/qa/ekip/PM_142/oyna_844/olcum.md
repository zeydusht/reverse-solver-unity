# Yeni oyuncu testi: ölçümler

Build: Builds/publish oyna/ · 2026-12-14T20:56 · 390×844, 3x, dokunmatik, iPhone ajanı

| Bölüm | Tarz | Sonuç | Gösterme sn | Bölüm sn | Ders adımı | Erken geçen | Tekrar dene | Hareket | Şerit çıkan | Şerit HİÇ çıkmayan | Şerit doğuş ms (ort.) | Bırakınca kalma ms (ort. / en az) | Bırakınca tam opak ms (en az) | En uzun hareket sn | Hata | Yutulan dokunuş | Yerleşim çakışması | Font | Tahta kayması pt (ders=0 ile) | Kendi booster | Çekiç reddi | Metin aralığı en az sn | Tempo KRİTİK | İpucu | Kırmızı sn | Stok |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | düz itiş | kazandi | – | 26.5 | 5 | 0 | 0 | 10 | 7/7 | 0 (%0) | 35 | 314 / 298 | 316 | 0.2 | 0 | 0/3 | 0 | 0 | – | – | 0 | 0.08 | 0 | 1 | – | s0 w0 h0 c0 |
| 2 | düz itiş | kazandi | – | 19.4 | 0 | 0 | 0 | 16 | 16/16 | 0 (%0) | 32 | 308 / 281 | 316 | 0.2 | 0 | 0/0 | 0 | 0 | – | – | 0 | 0.08 | 0 | 1 | – | s0 w0 h0 c0 |
| 3 | düz itiş | kazandi | 16.5 | 31.2 | 6 | 0 | 0 | 17 | 12/12 | 0 (%0) | 32 | 314 / 297 | 316 | 0.2 | 0 | 0/5 | 0 | 0 | – | – | 0 | 0.08 | 0 | 1 | – | s0 w0 h0 c0 |

"Şerit çıkan": önceden çizili şerit olmayan hareketlerde, parmak inip kalktıktan 250 ms sonrasına kadar ekranda bir şerit (opaklık > %2) çizildi mi. Çizilmesi gözle görüldüğü anlamına gelmez (kısa, soluk olabilir); "HİÇ çıkmayan" o hareketlerde hiç şerit yok demek.
Kalma: parmak kalktıktan ekrandaki son şerit kaybolana kadar; sıradaki hareket 1 sn içinde başlarsa onun şeridiyle birleşir (üst sınır, şeridin kendi süresi değil).
Gösterme: bölüm açılışından uygulamanın başına (karartma kalktı); bölüm: açılıştan kazanmaya, oyuncunun okuma beklemeleri dahil. Erken geçen: 0,6 sn dolmadan bir dokunuşla geçen açıklama adımı (0 olmalı). Tekrar dene: uygulamada kaybedip başa dönme. En uzun hareket: parmak inişinden kalkışına (yavaş çekme ~1,3 sn; 3 sn üstü takılma).

## Ders adımları ve yazılar

**1. bölüm:**
- 1.34 sn · rehber: ""
- 3.48 sn · rehber: ""
- 7.14 sn · rehber: ""
- 10.89 sn · rehber: ""
- 13.11 sn · rehber: ""

**3. bölüm:**
- 1.32 sn · goster (dokun, 0 sn sınır) · sahne kilit: "Bu parça **KİLİTLİ**. Kilit açılmadan çıkamaz."
- 3.19 sn · hata: "**KİLİTLİ** parçayı itmeyi dene."
- 7.12 sn · surukle: "Her hamlede sayı **1 azalır**."
- 9.43 sn · surukle: "Bir hamle daha!"
- 11.73 sn · surukle: "**Bunu** çıkarınca kilit açılacak!"
- 14.04 sn · surukle: "Kilit açıldı! Şimdi **kurtar**!"

## PM_131 sıfır tolerans: dokunma, yerleşim, font

- Bulgu yok (yutulan dokunuş 0, yerleşim çakışması 0, eksik harf 0).

## PM_140 tempo: sonuç bitti → yeni metin (≤ 0,3 sn; üstü ya da sonuç sırasında KRİTİK)

- Bulgu yok: her yeni metin sonuç bittikten sonra, ≤ 0,3 sn içinde.
- Listedeki sayı son sonucun bitişinden bu yana. Hamlenin getirmediği yazılarda (saat dersinde donmanın bitişi, değneğin reddi) yalnız bilgi; ölçüt oyunun ölçerindeki aralık (Ders temposu tablosu).
- 1. bölüm (düz): -1.02 intro · 3.17 guide0 · 6.41 guide1 (0.10 sn) · 9.99 stuck (0.10 sn) · 12.81 guide2 · 16.04 soft_first (0.08 sn)
- 2. bölüm (düz): -36.17 intro · -31.98 guide0 · -28.74 guide1 (0.10 sn) · -25.16 stuck (0.10 sn) · -22.34 guide2 · -19.11 soft_first (0.08 sn)
- 3. bölüm (düz): -64.12 intro · -59.93 guide0 · -56.69 guide1 (0.10 sn) · -53.11 stuck (0.10 sn) · -50.29 guide2 · -47.06 soft_first (0.08 sn) · -0.13 lock_intro · 2.55 lock_try · 4.86 stuck (0.08 sn) · 7.08 lock_count · 8.98 lock_again (0.10 sn) · 11.28 lock_last (0.08 sn) · 13.63 lock_go (0.08 sn)

## PM_133 sandık (3 dokunuş, ödül anı)


## Kazanma ekranı (Jigo'nun sözü)

- 1. bölüm: balon yok
- 2. bölüm: balon yok
- 3. bölüm: balon yok

## Ders temposu (PM_140, oyunun ölçeri, &qa=1)

| Bölüm | Tarz | Ölü sn | Neden (sn) | Tepki sn | Ölü + tepki | Açılış donması sn | Zorunlu sn | Dokun sn | Serbest sn | En uzun aralık sn | Başka parça: çıktı / olmadı | Gösterim sn | Kalan süre | Uygulamada ipucu |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | düz itiş | 0.68 | bekle 0.35, takildi 0.33 | 0.17 | 0.85 | 0.00 | 8.2 | 7.1 | 0.0 | 0.27 | – | – | 113 | yok |
| 2 | düz itiş | – | – | – | – | – | 0.0 | 0.0 | 0.0 | – | – | – | 56 | yok |
| 3 | düz itiş | 1.90 | kurulus 1.20, takildi 0.43, bekle 0.27 | 0.42 | 2.32 | 0.00 | 3.5 | 4.9 | 4.7 | 0.10 | – | 16.5 | 36 | yok |

- **Ölü:** dokunuşların hiçbiri işe yaramıyor ve oyuncunun hamlesi oynamıyor.
- **Açılış donması:** 0,25 sn’den uzun kareler. Hepsi ilk adımda, sayfa yeni açılmışken: taze sayfada doğrudan bağlantıyla açılan bölümün ilk çizimi (ders kapalıyken de aynı, oyunun kendi işi 15 ms) ve testçinin ilk ekran görüntüleri. Ders ölüsüne katılmaz.
- **Tepki:** engelin hamleye cevabı (kilidin kırılması, çıkıntının erimesi, patlama, reddin sarsılması). Hamle animasyonunun parçası sayılır (plan, Codex 2), ölüye katılmaz; "Ölü + tepki" ikisinin toplamı.
- **Zorunlu:** yalnız adımın parçası.
- **Dokun:** dokunuş geçiriyor.
- **Aralık:** hamlenin animasyonu bittikten sonra yeni yazıya kadar.
- **Başka parça:** sabırsız tarz her ders adımında önce başka bir parçayı itti.
