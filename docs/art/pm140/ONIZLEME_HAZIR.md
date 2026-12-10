# PM_140 önizleme hazır (11 Aralık 2026)

**Durum: TAMAM.** KRİTİK/ÖNEMLİ açık madde yok.

**Önizleme:** https://zeydusht.github.io/reverse-solver-unity/p140/?lang=tr
- Ders bölümleri doğrudan: `&c=ic&test=1&intro=0&set=sl100&lv=3` (3 kilit, 6 makas, 7 zincir, 11 bomba, 13 çekiç, 18 saat, 21 duvar, 25 değnek).

**Panolar:** `dersler.png` (390 × 844) ve `dersler_664.png`.
- Her ders bir satır: adımların kareleri, en sağda Toon Blast'ın karşılığı.
- Altında zaman çizgisi: yeşil = yazı, turuncu = sonuç oynuyor.

## Neler var
- **Bekletme yok:**
  - Hamleden sonraki yazı en geç 0,26 sn sonra geliyor.
  - Açıklama 0,3 sn sonra her dokunuşla geçiyor; bir parçaya basmak açıklamayı kapatıp hamleyi oynuyor.
  - Ölü süre (9 ders) toplam 52,7 → 3,8 sn.
- **Zorunlu adım ≤ 2:** geri kalan adımlarda el yalnız öneriyor, her parça oynuyor.
- **"Harika!"** artık kutu değil; parçanın yerinde kısa bir yazı, hiçbir kutuya binmiyor.
- **Değnek:** el, altın kenarlar görünene kadar bekliyor. Sonraki yazı "Değnek çıkıntıları düzeltti! Şimdi bunu kaydır."
- **Bomba:** mini sahne bombaların üstüne binmiyor.
- **Süreler:** 4 → 80, 5 → 65, 6 → 85, 8 → 120, 9 → 80, 10 → 110 sn (yavaş testçiye ≥ %15 kalıyor).
- **Uygulamanın seviyeleri:** cihazdaki eski canlı kopyayı artık kullanmıyor (TestFlight 15'ten itibaren).

## Doğrulama
- EditMode 1014 test, 0 hata.
- Yerel 4/4 ve gönderimli 7/7 (A6b, M5).
- Testçi: dersler 36/36 + hızlı 9/9, yavaş 1–13 13/13, 10 × 2/2.
  - Dokunma, yerleşim, font, tempo: 0.
- Kör izleyiciler 3, 7, 11, 25, 21 (844 ve 664) kuralı doğru söyledi.

Ayrıntı: `RAPOR.md`.
