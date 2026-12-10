# PM_139 ölçümler (son build, sonuç eleştirisi 1)

## §1–2 Zincir
**EditMode `Pm139Tests`:** 73 zincirli bölüm, 160 zincir, 6646 ölçüm.
- Durumlar: ilk kare, sürüklerken, takılırken, bırakınca, çıkarken, bomba sayısı değişirken.
- Görünür halka kapsamı en düşük %98,5; en uzun boşluk 0,038 hücre.
- İşaret üstüne çizilen halka 0. Sayılanlar: rozet, kilit, bomba ve sayıları, duvar.
- Sürüklerken her zincirin sırası sabit.

**Katman sırası** (sortingOrder):
- parçalar ≤ 1500+12;
- zincir 1520–1530, krem kenar bir altında;
- duvar 1600;
- rozet 1796;
- bomba ve kilit rozeti 1800+;
- ders 4000+. Derste ışıklı zincirli parçanın grubu 4003, öbür ışıklı parçalar 4002.

**Kesişme:**
- Zincirleri kesişen bölümler: 13 bölüm, 14 kesişim.
- Zincirin kilit ya da bomba üstünden geçtiği yerler: 29 bölümde 45 yer. Liste `docs/art/pm139/zincir_denetim.md`.

**Kör izleyici, 10. bölüm** (yalnız ilk kare):
- Turuncu zinciri doğru buldu: 2. satır 1. sütun ↔ 4. satır 6. sütun.
- Mavi zinciri doğru buldu: 2. satır 3. sütun ↔ 6. satır 6. sütun.
- "Bağların hiçbirinin yarım kaldığını görmedim." dedi.
- Kesişimde turuncunun üstte olduğunu gördü.
- Kilitleri zincir örtmüyor.

**Kör izleyici, 7. bölüm:**
- Kuralı söyledi: "Zincirle bağlı iki parça birlikte hareket eder; biri takılırsa ikisi de kalır."
- k06'da zincirin ışıklı öbür parçanın altında kaybolduğunu buldu. Düzeltildi (kare 05 → 06).

## Testçi (son build)
- **Zincir:** 7, 10 ve 39 × düz ve sabırsız × 844 ve 664. 12/12 kazandı, KRİTİK/ÖNEMLİ 0.
- **Ders:** 1, 3, 6, 11, 13, 18, 21 ve 25 × düz × 844 ve 664. 16/16 kazandı, KRİTİK/ÖNEMLİ 0.
  - Yerleşim, dokunma ve font denetimleri bunlara dahil.
- **844 ders yerleşimi:** p138 build'iyle aynı ölçülerde birebir aynı (8 bölüm, bütün adımlar).
- **664:**
  - Bütün adımlar tahtanın üstünde tek satır: 3, 6, 11, 13, 18 ve 25.
  - 21'de yer yok: üstte 6,5 pt, altta 0 pt. Kutular tahtanın karanlık kısmında, eskisi gibi.
  - 25'in "Şimdi onayla." adımında kutu yok; PM_131'den beri böyle.

## §3 app_version
- iOS: `ios-1.0.0(15)` (CFBundleVersion).
- Web: `web-p139` (klasör adı).
- Yerel doğrulama 4/4. `--send --player TEST_P139C` 7/7.
- SQL: yalnız `024_pano` okuyor, etiket olarak. Migration yok.

## §4 İlk sekme (WebGL 1×, gerçek GPU)
- **Önce (p138):**
  - 2 sn'de: 50, 17, 17 ms.
  - 0,3 sn'de: 42, 43, 51 ms.
  - `top` boştu.
- **Sonra, ısınma açık:** 2 sn'de 12/12 koşu ≤ 20 ms, en çok 19,3 ms.
- **Isınma kapalı (aynı build):** 4/6 koşu ≤ 20 ms. Uzun kareler 38,3 ve 254,5 ms.
- **Sonra, 0,3 sn'de:** 85, 63, 37 ms. Sayfalar 0,6 sn'den önce kurulmuyor. PM'e soru.
