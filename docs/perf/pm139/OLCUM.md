# PM_139 §4: oturumun ilk sekme geçişi (WebGL 1×, başsız Chrome, gerçek GPU, 390 × 844)

Araç: `node Tools/perf/gecis136.js <klasör> --local Builds/publish/br --sessions S8 --reps 6 [--bekle8 0.3,2 | 2] [--query "&sekmeisinma=0"]`.
S8 (PM_139'da eklendi):
- her koşu taze bir profille ilk açılış (menü);
- menünün kendi kareleri `--bekle8` süresince ölçülür (`menu_acilis`, sayfa kareleri);
- sonra Koleksiyon, ikinci sekme, üçüncü sekme, Ana sayfa (`g_sekme`).

"Sayfa" sütunu oyuncunun gördüğü karedir (tarayıcının kare zaman damgaları); hedef ≤ 20 ms.

## Önce: p138 build'i (`once/`), 0,3 ve 2 sn dönüşümlü
| koşu | bekleme | menü açılışı en uzun | ilk sekme en uzun | o karede `top` |
|---|---|---|---|---|
| 1 | 0,3 sn | 71 ms | 42 ms | (boş) |
| 2 | 2 sn | 76 ms | 50 ms | (boş) |
| 3 | 0,3 sn | 69 ms | 43 ms | (boş) |
| 4 | 2 sn | 68 ms | 17 ms | late.sound 3,7 … |
| 5 | 0,3 sn | 67 ms | 51 ms | update 0,6 |
| 6 | 2 sn | 85 ms | 17 ms | (boş) |

Sonraki sekmeler her koşuda 17–19 ms. Uzun ilk sekme karelerinde `top` boş: 14'ün iPhone satırlarındaki boş `top` bu.

## Sonra: p139 build'i, aynı build'de ısınma kapalı (`&sekmeisinma=0`) ve açık, 2 sn
| | ilk sekme en uzun (6 koşu) | ≤ 20 ms | menü açılışı en uzun |
|---|---|---|---|
| ısınma kapalı (`ab_kapali/`) | 17,0 · 17,5 · **38,3** · 17,1 · **254,5** · 17,4 | 4/6 | 60–78 ms |
| ısınma açık (`ab_acik/`) | 17,0 · 17,1 · 18,3 · 17,3 · 17,1 · 17,1 | 6/6 | 60–90 ms (1. koşu 348 ms) |
| ısınma açık, tekrar (`ab_acik2/`) | 19,3 · 17,2 · 17,1 · 17,3 · 17,1 · 17,3 | 6/6 | 64–76 ms (1. koşu 184 ms) |
| ısınma kapalı, tekrar (`ab_kapali2/`) | 17,1 · 17,0 · 17,3 · 17,0 · 17,6 · 17,4 | 6/6 | 67–80 ms |
| ısınma açık, 3. seri (`ab_acik3/`) | 17,1 · 17,5 · 17,9 · 17,1 · 17,1 · 17,4 | 6/6 | 61–80 ms |
| ısınma kapalı, 3. seri (`ab_kapali3/`) | 17,1 · 17,2 · 17,1 · 17,1 · 17,1 · 18,4 | 6/6 | 64–84 ms (6. koşu **191 ms**) |
| **toplam** | açık **18/18**, en çok 19,3 ms · kapalı **16/18** (38,3 ve 254,5 ms) | | menüde > 100 ms: açık 2/18, kapalı 1/18 |

- Isınma, kurulan her sayfayı menü sakin bir karedeyken ekranın yerinde, görünmeden (sıralama grubu −32000) bir kez çizer. Her iki karede bir sayfa; geçiş açıkken, parmak basılıyken ve basıştan sonraki 0,5 sn'de çalışmaz.
- **Menüde 100 ms'yi aşan kareler ısınmaya bağlı değil.**
  - Isınma kapalı seride de çıkıyor: `ab_kapali3` 6. koşu, 191 ms.
  - Açık serilerdekiler:
    - 185 ms: ilk ısınmadan önce, Koleksiyon kurulurken (`ab_acik2/log_S8_1_cpu1.txt` satır 227).
    - 348 ms: 3. sayfanın ısınmasından hemen sonra, kod yok (`ab_acik/log_S8_1_cpu1.txt` satır 315).
  - 18'er koşuda 2 ve 1 kare; fark gürültü içinde.
  - Menü açılışının kendisi bu görevin hedefi değil; PM'e soru.
- 2 ve 3. sayfaların kurulduğu kareler (39 ve 24 ms) PM_88'den beri böyle; bu görevde değişmedi.

## 0,3 sn'de dokunuş (`sonra/`, ısınma açık)
| koşu | ilk sekme en uzun | o karede `top` |
|---|---|---|
| 1 | 85 ms | kod 0,0 ms |
| 3 | 63 ms | kod 0,2 ms |
| 5 | 37 ms | kod 0,2 ms |

- Menüden 0,3 sn sonra sayfalar henüz kurulmamış: Koleksiyon 0,6 sn'de, diğerleri ondan sonra kuruluyor.
- Dokunuşta Koleksiyon kayarken kuruluyor (karede 8 ms) ve ilk kez çiziliyor. Uzun karelerde oyun kodu 0–0,3 ms, yani süre GPU'da ya da sayfada.
- Önce de 42–51 ms'ydi. Isınma burada çalışamıyor (ortada çizilecek sayfa yok). PM'e soru olarak raporda.

## Menüden ne kadar sonra dokunulursa (ısınma açık; `sonra/`, `zaman_06_1/`, `ab_acik*`)
| dokunuş | ilk sekme en uzun kare | o karede |
|---|---|---|
| 0,3 sn | 85 · 63 · 37 ms | kod 0,0–0,2 ms; 3 koşunun 2'sinde GC×1 |
| 0,6 sn | 36 · 78 · 17,6 ms | kod 0,0 ms, GC×1 (ilk ikisi) |
| 1 sn | 44,6 · 18,3 · 16,9 ms | kod 0,4 ms |
| 2 sn | 18 koşu, hepsi ≤ 19,3 ms | |
| önce (p138), 0,3 sn | 42 · 43 · 51 ms | |

- **İlk 1 sn içindeki dokunuş:**
  - Uzun kare sekmenin kaymasında değil. Kaymanın kendisi oyunun ölçüsüyle en çok 28 ms.
  - Uzun kare kaymadan sonra, 1,4 sn'lik ölçüm penceresinin içinde geliyor.
  - O karede oyunun kodu 0 ms. Çoğunda bir çöp toplama (GC) var. Menü hâlâ açılıyor: 1024'lük resmin çözülmesi 57 ms, küçük resimler yükleniyor.
  - Aynı koşularda menünün kendi açılış kareleri 54–100 ms.
- **Bu görev bunu düzeltmedi.**
  - Isınma o anda daha çizilecek sayfa bulamıyor.
  - İşi menü açılışına çekmek menünün kendi uzun karelerini uzatır.
  - PM'e soru.

## `top` artık hiç boş değil
- Oyun kodunun hiçbir parçası 0,5 ms'yi geçmediyse `kod X.X ms` yazılır (update + late).
- Karede olan şeyler de eklenir: `ilk:sayfaN` (sayfa ilk kez göründü), `isinma:sayfaN`.
- iOS'ta (`enableFrameTimingStats`, bir sonraki build'den) `cpu`, `gpu` ve `rt` alanları da yazılır (FrameTimingManager).
