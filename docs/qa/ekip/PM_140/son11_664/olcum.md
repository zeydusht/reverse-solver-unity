# Yeni oyuncu testi: ölçümler

Build: Builds/publish/br  · 2026-12-10T22:23 · 390×844, 3x, dokunmatik, iPhone ajanı

| Bölüm | Tarz | Sonuç | Gösterme sn | Bölüm sn | Ders adımı | Erken geçen | Tekrar dene | Hareket | Şerit çıkan | Şerit HİÇ çıkmayan | Şerit doğuş ms (ort.) | Bırakınca kalma ms (ort. / en az) | Bırakınca tam opak ms (en az) | En uzun hareket sn | Hata | Yutulan dokunuş | Yerleşim çakışması | Font | Tahta kayması pt (ders=0 ile) | Kendi booster | Çekiç reddi | Metin aralığı en az sn | Tempo KRİTİK | İpucu | Kırmızı sn | Stok |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 11 | düz itiş | kazandi | 10.6 | 27.6 | 5 | 0 | 0 | 16 | 14/14 | 0 (%0) | 32 | 302 / 281 | 316 | 0.2 | 0 | 0/2 | 0 | 0 | 0 | – | 0 | 0.10 | 0 | 0 | – | s999 w999 h999 c999 |
| 11 | sabırsız | kazandi | 9.1 | 27.2 | 3 | 0 | 0 | 19 | 14/17 | 3 (%18) | 32 | 308 / 281 | 316 | 0.2 | 0 | 0/2 | 0 | 0 | 0 | – | 0 | 0.08 | 0 | 0 | – | s999 w999 h999 c999 |

"Şerit çıkan": önceden çizili şerit olmayan hareketlerde, parmak inip kalktıktan 250 ms sonrasına kadar ekranda bir şerit (opaklık > %2) çizildi mi. Çizilmesi gözle görüldüğü anlamına gelmez (kısa, soluk olabilir); "HİÇ çıkmayan" o hareketlerde hiç şerit yok demek.
Kalma: parmak kalktıktan ekrandaki son şerit kaybolana kadar; sıradaki hareket 1 sn içinde başlarsa onun şeridiyle birleşir (üst sınır, şeridin kendi süresi değil).
Gösterme: bölüm açılışından uygulamanın başına (karartma kalktı); bölüm: açılıştan kazanmaya, oyuncunun okuma beklemeleri dahil. Erken geçen: 0,6 sn dolmadan bir dokunuşla geçen açıklama adımı (0 olmalı). Tekrar dene: uygulamada kaybedip başa dönme. En uzun hareket: parmak inişinden kalkışına (yavaş çekme ~1,3 sn; 3 sn üstü takılma).

## Ders adımları ve yazılar

**11. bölüm:**
- 1.31 sn · goster (dokun, 0 sn sınır) · sahne bomba: "Bunlar **BOMBA**. Her hamlede sayıları **1 azalır**."
- 3.19 sn · goster (dokun, 0 sn sınır) · sahne bomba: "**0** olmadan bombalı parçayı tahtadan çıkarmalısın!"
- 4.99 sn · surukle: "Bu bombanın **yolunu aç**."
- 7.28 sn · goster (dokun, 0 sn sınır) · sahne titre: "Gördün mü? **İkisi de** azaldı."
- 8.18 sn · surukle: "Yolu açık. **BOMBAYI** çıkar!"

## PM_131 sıfır tolerans: dokunma, yerleşim, font

- Bulgu yok (yutulan dokunuş 0, yerleşim çakışması 0, eksik harf 0).

## PM_140 tempo: sonuç bitti → yeni metin (≤ 0,3 sn; üstü ya da sonuç sırasında KRİTİK)

- Bulgu yok: her yeni metin sonuç bittikten sonra, ≤ 0,3 sn içinde.
- Listedeki sayı son sonucun bitişinden bu yana. Hamlenin getirmediği yazılarda (saat dersinde donmanın bitişi, değneğin reddi) yalnız bilgi; ölçüt oyunun ölçerindeki aralık (Ders temposu tablosu).
- 11. bölüm (düz): -0.07 bomb_lesson · 2.59 bomb_rule · 4.44 bomb_try · 6.87 bomb_both (0.10 sn) · 8.08 bomb_go

## PM_133 sandık (3 dokunuş, ödül anı)


## Kazanma ekranı (Jigo'nun sözü)

- 11. bölüm: balon yok

## Ders temposu (PM_140, oyunun ölçeri, &qa=1)

| Bölüm | Tarz | Ölü sn | Neden (sn) | Tepki sn | Ölü + tepki | Açılış donması sn | Zorunlu sn | Dokun sn | Serbest sn | En uzun aralık sn | Başka parça: çıktı / olmadı | Gösterim sn | Kalan süre | Uygulamada ipucu |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 11 | düz itiş | 0.22 | kurulus 0.13, bekle 0.10 | 0.15 | 0.37 | 1.01 | 3.2 | 5.8 | 0.0 | 0.10 | – | 10.6 | 39 | yok |
| 11 | sabırsız | 0.15 | kurulus 0.06, bekle 0.08 | 0.15 | 0.30 | 0.54 | 4.9 | 2.5 | 0.0 | 0.08 | 0 / 3 | 9.1 | 38 | yok |

- **Ölü:** dokunuşların hiçbiri işe yaramıyor ve oyuncunun hamlesi oynamıyor.
- **Açılış donması:** 0,25 sn’den uzun kareler. Hepsi ilk adımda, sayfa yeni açılmışken: taze sayfada doğrudan bağlantıyla açılan bölümün ilk çizimi (ders kapalıyken de aynı, oyunun kendi işi 15 ms) ve testçinin ilk ekran görüntüleri. Ders ölüsüne katılmaz.
- **Tepki:** engelin hamleye cevabı (kilidin kırılması, çıkıntının erimesi, patlama, reddin sarsılması). Hamle animasyonunun parçası sayılır (plan, Codex 2), ölüye katılmaz; "Ölü + tepki" ikisinin toplamı.
- **Zorunlu:** yalnız adımın parçası.
- **Dokun:** dokunuş geçiriyor.
- **Aralık:** hamlenin animasyonu bittikten sonra yeni yazıya kadar.
- **Başka parça:** sabırsız tarz her ders adımında önce başka bir parçayı itti.
  - 11 sabırsız: bomb_lesson (goster), adımın 0.71 sn'sinde, durum tap: olmadı
  - 11 sabırsız: bomb_try (surukle), adımın 0.64 sn'sinde, durum zorunlu: olmadı
  - 11 sabırsız: bomb_go (surukle), adımın 0.66 sn'sinde, durum zorunlu: olmadı
