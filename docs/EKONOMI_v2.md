# EKONOMİ v2 (PM_126 §10) — 1.0.0 (12)

**Kaynak:** `Assets/_Game/Levels/sl100.json` (rolleri) ve `live/config.json`. Kurallar `ChestEconomy` ve `ContinueRules` içinde.

- **Başlangıç:** 500 altın (5000'den indirildi).
- **Bölüm kazancı:** +50.
- **R2 (kazanma ekranında 2× altın):** +50 daha.
- **Sandık:** her 5. bölüm; 1–20. bölümde 100, 21–50'de 150 altın.
- **Kont'un sandığı:** çok zor bölümler (19, 29). Normal sandığın 2 katı.
- **Zor bölüm bonusu:** 14 ve 24'te +100.
- **Devam fiyatları:** 900 / 1900 / 2900.
- **Tabloda olmayanlar:**
  - R4 menü hediyesi: +100, günde 3.
  - Sandıktaki booster'lar.

**Okuma:** "Bakiye" bölüm kazanıldıktan sonraki altındır. Hiç kaybetmeyen ve devam almayan oyuncu varsayılmıştır.

| Bölüm | Rol | Bölüm altını | 2× reklam | Sandık | Zor bonus | Bakiye (reklamsız) | Bakiye (her bölüm 2×) |
|---|---|---|---|---|---|---|---|
| 1 | guide | +50 | +50 | – | – | 550 | 600 |
| 2 | learn | +50 | +50 | – | – | 600 | 700 |
| 3 | lesson | +50 | +50 | – | – | 650 | 800 |
| 4 | learn | +50 | +50 | – | – | 700 | 900 |
| 5 | learn | +50 | +50 | +100 | – | 850 | 1100 |
| 6 | learn | +50 | +50 | – | – | 900 | 1200 |
| 7 | lesson | +50 | +50 | – | – | 950 | 1300 |
| 8 | learn | +50 | +50 | – | – | 1000 | 1400 |
| 9 | learn | +50 | +50 | – | – | 1050 | 1500 |
| 10 | learn | +50 | +50 | +100 | – | 1200 | 1700 |
| 11 | lesson | +50 | +50 | – | – | 1250 | 1800 |
| 12 | learn | +50 | +50 | – | – | 1300 | 1900 |
| 13 | learn | +50 | +50 | – | – | 1350 | 2000 |
| 14 | hard | +50 | +50 | – | +100 | 1500 | 2200 |
| 15 | normal | +50 | +50 | +100 | – | 1650 | 2400 |
| 16 | normal | +50 | +50 | – | – | 1700 | 2500 |
| 17 | normal | +50 | +50 | – | – | 1750 | 2600 |
| 18 | normal | +50 | +50 | – | – | 1800 | 2700 |
| 19 | veryhard | +50 | +50 | +200 | – | 2050 | 3000 |
| 20 | breather | +50 | +50 | +100 | – | 2200 | 3200 |
| 21 | lesson | +50 | +50 | – | – | 2250 | 3300 |
| 22 | normal | +50 | +50 | – | – | 2300 | 3400 |
| 23 | normal | +50 | +50 | – | – | 2350 | 3500 |
| 24 | hard | +50 | +50 | – | +100 | 2500 | 3700 |
| 25 | normal | +50 | +50 | +150 | – | 2700 | 3950 |
| 26 | normal | +50 | +50 | – | – | 2750 | 4050 |
| 27 | normal | +50 | +50 | – | – | 2800 | 4150 |
| 28 | normal | +50 | +50 | – | – | 2850 | 4250 |
| 29 | veryhard | +50 | +50 | +300 | – | 3200 | 4650 |
| 30 | breather | +50 | +50 | +150 | – | 3400 | 4900 |

## İlk devam (900) altınla kaçıncı bölümde alınabiliyor?

| Durum | İlk devam bölümü |
|---|---|
| 500 başlangıç, reklam izlemiyor | **7. bölüm** |
| 500 başlangıç, her bölümde 2× reklam | **5. bölüm** |
| Hedef (PM) | ~10.–12. bölüm |

**Sonuç:** 500 ile hedef tutmuyor. İlk devam, hedeften 3–5 bölüm önce alınabiliyor.

## En küçük ayar önerileri (uygulanmadı; PM karar verir)

| Ayar (`live/config.json`) | Reklamsız | Her bölüm 2× | Not |
|---|---|---|---|
| **İlk devam fiyatı 900 → 1200** (`devam_fiyatlari` [1200, 1900, 2900]) | 11 | 7 | Tek sayı; build gerekmez, `live/`'dan değişir. **Önerim bu.** |
| Bölüm kazancı 50 → 25 | 11 | 7 | Sandık ve R2 oranları değişir. Bölüm kazancı `config.json`'da değil, kodda (`ContinueRules.WinCoins`): build ister. |
| Başlangıç 500 → 200 | 11 | 7 | PM 500'ü seçti. |
| İlk devam 1400 | 15 | 9 | Hedefi aşıyor. |

**Reklam notu:** 2× reklamı her bölümde izleyen oyuncu, her ayarda ilk devamı yaklaşık 4 bölüm erken alır. Bu, reklamın ödülü olarak beklenir.
