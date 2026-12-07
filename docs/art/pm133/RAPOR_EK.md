# PM_133_EK raporu (7 Aralık 2026)

**Önizleme:** https://zeydusht.github.io/reverse-solver-unity/p133/?lang=tr (build 3 bu gece). `live/`, `magaza/` ve iOS'a dokunulmadı. Yerel doğrulama 4/4.

## 8 maddenin durumu

| # | Madde | Durum | Kanıt |
|---|---|---|---|
| 1 | Değnek dersi "dene, takılsın" (25) | **Bitti.** Kör izleyici geçti (2 turda da) | "Şimdi çıktı!" anı: `docs/qa/ekip/PM_133_EK/son/25_simdi_cikti.png` |
| 2 | 1. bölüm takılma kartı ışıklı parçayı örtmesin | **Bitti.** Kart tahtanın üstünde, ışıklı parçalar ve yolları açık (çakışma 0 px) | tur 1 ve son tur yerleşim denetimi |
| 3 | Saat (18): sayaç baştan uygulama süresiyle, sıçrama yok | **Bitti** (son turda bir düzeltmeyle, aşağıda) | sayaç 0:36'dan iner, uygulamada eklenen yok |
| 4 | Bomba mini sahnesi patlama anında bitsin | **Bitti.** Döngü 2,67 sn; son 0,8 sn patlama + "Bölüm biter!" | masa başı testi, tur 1 kareleri |
| 5 | Zincir halkaları zincirsiz parçaların altından | **Durdum, raporladım** (PM kuralı). Kör izleyici 7'de "zinciri göremedim" dedi | `docs/qa/ekip/PM_133_EK/ekran/zincir_once_sonra.png` |
| 6 | "+3 Makas" anında sandık çubuğu gizli | **Bitti.** Ödülde gizli, düğmelerle geri geliyor | sandık 5 koşusu |
| 7 | Çubuk ikonu (fırça/yıldız) | Değişiklik yok (Zeyd seçecek), ikisi de bayrakla | — |
| 8 | Test kapsamı | Uygulandı: ara turda 1, 7, 11, 18, 25 + sandık 5 × düz, sabırsız; son turda 4 tarz + 664 | `docs/qa/ekip/PM_133_EK/` |

## Kör izleyici, 25 (değnek)
- **Tur 1: GEÇTİ (sınırda).** "Değnek, seçtiğim bölgedeki parçaları karıştırıp sıkışmış parçayı çıkarabilir hale getirir, sıkışınca kullanılır."
- **Son tur: GEÇTİ.** "Değnek, tahtada seçtiğim bir bölgedeki parçaların yerini karıştırıp sıkışmış parçayı kurtarıyor; sonra o parça normal kaydırmayla çıkıyor."
- Hâlâ zayıf: parçanın **neden** takıldığını (kırmızı çıkıntı) ve değneğin **neyi** değiştirdiğini net görmüyor; "sadece sonucu gördüm" diyor. Kural doğru ama nedeni zayıf. PM'e soru 1.

## Kör izleyici, 7 (zincir): KALDI → durdum
- "Yıldızlı çiftin zinciri çok kısa ve soluk; **zinciri göremedim**." Zincir altta olunca iki ucu arasındaki 1–2 parçanın altında kayboluyor (7/1, 30/1, 12/2).
- **Karar verdim:** önizlemede zincir **eski haliyle** (her parçanın üstünde) duruyor, çünkü yeni hali oyuncuya zinciri göstermiyor. Yeni hal `&zinciralt=1` ile görülebilir. Seçenekler PM'e soru 2'de.

## Karar verdim
1. **Değnek "takıldı" yazısı 2,4 sn kalıyor** (1,2 sn'de kör izleyici görmedi).
2. **Saat (18) başlangıcı:** ilk denemede uygulama süresini hızlı botun ders yolundan hesaplamıştım. Bot donmada çok parça çıkardığı için son turda yavaş oyuncu süreyi bitirdi (18 yavaş: süre doldu). Hesap "yavaş oyuncu donmada ~3 parça çıkarır" varsayımına çevrildi: sayaç 36 sn'den başlar, uygulamaya 30 sn kalır, 13 hamle. Yavaş oyuncu uygulamadaki saatle yetişir.
3. **Zincir:** yukarıdaki gibi, varsayılan eski hal.
4. **Codex'in 10 maddesi:** 3 KABUL, 7 RET (gerekçeleri `docs/tartisma/PM_133_sonuc1.md`).
5. **Disk doldu (0 MB), build çöktü:** yalnız kendi geçici test klasörlerimi sildim (`%TEMP%\rs-*`, 83 klasör, 3,8 GB). Başka dosyaya dokunulmadı.

## Son tur
- **390×844, 4 tarz** (1, 7, 11, 18, 25): 20 koşu (`son/`), 18 yeniden (`son2/`), 1 yeniden (`son390b/`). Yutulan dokunuş 0, yerleşim 0, font 0, tempo KRİTİK 0.
  - İlk koşuda 18 yavaş **süre doldu** → saat düzeltmesi (karar 2) → 18: 4/4 kazandı. Yavaş oyuncu bir kez "Tekrar dene" görüp ikincide kazanıyor (uygulama, saat kullanılmazsa 4 sn kısa: PM_133'teki tasarım).
- **390×664** (1, 7, 11, 18, 25 × düz; sonra 1, 7, 25 × düz, sabırsız): ilk koşuda **1 KRİTİK**: 1. bölümün takılma kutusu ışıklı parçaya 10 pt biniyordu (kart tahtanın üstüne alınınca kutuya temiz yer kalmamıştı).
  - Düzeltme: temiz yer yoksa kutu daraltılır (yazı en az 17 pt), dokunma işareti yanına alınır. Kutu tahtanın üstüne sığdı.
  - Tekrar: bulgu 0 (`son664b/`).
- **Sandık 5:** "+3 Makas" anında çubuk gizli, düğmelerle geri geliyor (tur 1).
- **Kör izleyici:** 25 geçti (2 turda da), 7 kaldı → durdum.
- **Codex:** plan 58 sn, sonuç 71 sn. 10 maddeden 3 KABUL, 7 RET.
- **Yerel doğrulama:** 4/4 (build 2, 3, 4).

## Süre (hedef ≤ 2 saat)
~3 sa 35 dk (uyku hariç), **hedef aşıldı**. Nedenleri:
- disk doldu, build çöktü (22 dk);
- son turda iki yeni sorun: 18 saat, 664 kutu. İkisi de build, test ve yeniden koşu istedi (~40 dk).

Ayrıntı: `docs/qa/ekip/PM_133_EK/sureler.md`.

## PM'e sorular
1. **Değnek (25):** Kural geçiyor ama "neden takıldı / ne değişti" zayıf. Takılan çıkıntının kırmızısını 1 sn daha tutmak ve değnekten sonra değişen çıkıntıyı 1 sn büyütmek yeterli mi, yoksa böyle mi kalsın?
2. **Zincir:** (a) eski hal kalsın (şu an önizlemede), (b) zincir altta + üstteki parçalarda yarı saydam izi, (c) zincir üstte ama komşu çıkıntının olduğu yerde halkalar incelsin. Hangisi?
