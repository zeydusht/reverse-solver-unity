# PM_140 sonuç eleştirisi: ek (11 Aralık 2026, son build)

## Ne yapıldı (§1b)
- Yazı, hamle animasyonu bittikten en çok 0,3 sn sonra geliyor (PM_133'ün ≥ 1 sn bekleyişi kalktı). Girdiyi yalnız hamle animasyonu kilitliyor.
- Açıklama: ilk 0,3 sn'den sonra her dokunuşla geçiyor. Bir parçaya basmak açıklamayı kapatıyor; hamleye izin varsa hamle oynuyor.
- Zorunlu adım her derste en çok 2. "Öneri" adımlarında her parça oynuyor; el yalnız bir öneri. Zorunlu kalan adımların gerekçesi ders_denetim.md'de.
- "Harika!" kutuyu durdurmuyor; parçanın yerinde yükselen kısa bir yazı. Tur 1'den beri hiçbir kutuya, HUD'a ya da alt çubuğa binmiyor; yer yoksa yazı çıkmıyor, parıltı ve ses kalıyor. Testçinin yerleşim denetimi bunu ölçüyor (`paud`).
- Sorulmadan ipucu yok: 6'daki işaret kalktı, ilk destek yalnız 1. bölümde, 5 sn ipucu yalnız 1–3'te.
- 1. bölümün eli ve Jigo adımları aynı; yalnız beklemeler kısaldı.
- Kilit kırılması 0,35 sn. Çekicin reddi bir dokunuşla geçiyor.
- 21: şerit duvarda bitiyor.
- 25: değneğin eli, altın kenarlar görünene kadar bekliyor. Değnekten sonraki adımın yazısı "Değnek çıkıntıları düzeltti! Şimdi bunu kaydır." (kör izleyici iki kez "değnek parçaları çıkarır" dediği için).
- Uygulama, cihazdaki eski bir canlı kopyayı (live/) kendi gömülü kopyasının yerine artık hiç almıyor (TestFlight ≤ 14 internetli telefonda 1 Aralık seviyelerini oynatıyordu).

## Ölçüm özeti (390 × 844, düz itiş; ayrıntı ders_denetim.md)
| Bölüm | Ölü sn önce → sonra | En uzun aralık sn önce → sonra |
|---|---|---|
| 1 | 5,93 → 0,65 | 1,28 → 0,24 |
| 3 | 11,66 → 0,89 | 1,68 → 0,10 |
| 6 | 3,17 → 0,36 | 5,47 → 0,08 |
| 7 | 6,15 → 0,23 | 1,29 → 0,10 |
| 11 | 8,97 → 0,25 | 1,25 → 0,08 |
| 13 | 8,00 → 0,69 | 1,16 → 0,09 |
| 18 | 4,51 → 0,36 | 1,28 → 0,22 |
| 21 | 1,74 → 0,18 | 1,11 → 0,00 |
| 25 | 2,54 → 0,26 | 2,52 → 0,10 |

- Koşular: 844 18/18, 664 18/18, hızlı 9/9 kazandı.
- Dokunma, yerleşim (övgü dahil), font ve tempo bulgusu: 0.
- Açılış donması (doğrudan linkle açılan taze sayfada 1–3 sn) ayrı sayıldı. Ders kapalıyken de aynı; menüden girişte bölüm önceden çiziliyor. iPhone'da doğrulanmadı.

## Kör izleyici (son build, kuralı kendi cümlesiyle)
- 3: "Kilitli parçanın üstündeki sayı başka parçalar çıktıkça azalır, 0 olunca kilit açılır."
- 7: "Zincirle bağlı iki parça birlikte hareket eder; bir ucu takılırsa ikisi de kalır."
- 11: "Bombalı parçanın sayısı her hamlede 1 azalır; 0 olmadan çıkarmazsan patlar."
- 21 (844 ve 664): "Duvarlı kenara kaydırılan parça çıkamaz; duvarsız yönden çıkar." Parça duvarda duruyor.
- 25: "Değneği seçip bir bölgeye dokununca o bölgedeki parçaların çıkıntıları düzleşir, takılan parçalar kayabilir."

## §2.6 Süre: yavaş testçi, 1–13, 390 × 844 (§1'den sonraki hâl)

Ölçüm: yavaş testçi her bölümü oyunun test süresi 600 sn'ye çekilmiş hâlde oynadı (`&perfsure=600`). Böylece süre bitse de bölüm sonuna kadar gitti ve gerçekten ne kadar süre harcadığı görüldü. Harcanan = 600 − kalan. 13/13 kazandı.

| Bölüm | Eski süre | Yavaşın harcadığı | Eski süreyle kalan | Yeni süre (× 1,2, 5'e yukarı) |
|---|---|---|---|---|
| 4 | 69 | 65 | 4 sn (%6) | **80** |
| 5 | 55 | 53 | 2 sn (%4) | **65** |
| 6 | 69 | 69 | 0 sn (%0) | **85** |
| 8 | 89 | 99 | süre biterdi | **120** |
| 9 | 62 | 66 | süre biterdi | **80** |
| 10 | 70 | 90 | süre biterdi | **110** |

Değişmeyenler (kalan ≥ %15): 1 (120, harcanan 16, %87), 2 (72 / 39, %46), 3 (50 / 32, %36), 7 (45 / 36, %20), 11 (55 / 40, %27), 12 (73 / 55, %25), 13 (85 / 58, %32).

Değişen 6 bölümde yalnız `timer` değişti, `version` +1 (SL004–SL006, SL008–SL010 → v2). Uygulamanın kendi seviye kopyası da yenilendi (`Resources/Live`).
