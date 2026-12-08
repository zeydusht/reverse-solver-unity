# PM_136 sonuç eleştirisi: ölçümler (son tur, build 5 `p136-5`)

## 1. Geçişler (§1.4 hedefi: 1×'te 0 kare > 20 ms, 4×'te 0 kare > 33 ms; ilk açılış dahil)
Ölçüm: `Tools/perf/gecis136.js`, 390×844, gerçek GPU'lu Chrome, dokunmatik, sayfa saati (oyuncunun gördüğü kare). Akış başına en uzun kare (ms) ve >20 / >33 kare sayısı (tüm tekrarlar). Önce = build 1, sonra = build 5.

| akış | önce en uzun | önce >20/>33 | sonra en uzun | sonra >20/>33 | sonraki en uzun karede ne var |
|---|---|---|---|---|---|
| a menü → bölüm | 54 | 41 / 15 | 210 (1 kez, Update dışında) · diğerleri ≤ 43 | 38 / 4 | ilk açılışın ilk bölümü: dive.start 16–20 ms + GPU; sonraki girişler ≤ 20 |
| a menü → yeni bölüm (ilerleme) | – | – | 44 | 7 / 7 | dive.build / level.layout 27–30 ms (yeni bölüm kurulumu) |
| b kazan → kazanma ekranı | 30 | 2 / 0 | 123 (oturumun ilk kazanması, 1 kez) | 1 / 1 | ilk kazanma ekranı görselleri |
| b kazanma → menü | 48 | 10 / 10 | 41 | 15 / 9 | menü kurulumu (menu.home + extras ≈ 30 ms) |
| b kazanma → sonraki bölüm | – | – | 46 | 5 / 4 | yeni bölüm kurulumu |
| c çık → menü | 217 | 15 / 14 | 47 | 5 / 2 | menü kurulumu |
| d kaybet → menü | 79 | 10 / 7 | 50 | 3 / 2 | menü kurulumu |
| e sandık → ödül | 365 | 19 / 16 | 124 (1 kez) | 3 / 1 | – |
| e ödül → menü | 67 | 22 / 14 | 43 | 10 / 4 | menü kurulumu |
| g sekme | 19 | 0 / 0 | 61 (yeni sabırsız oturum: menüye gelir gelmez Koleksiyon) | 8 / 6 | kartların acele kurulumu |
| g pencere aç/kapat | 18 | 0 / 0 | 17 | 0 / 0 | – |

- **Hedef tutmadı.** Çıkış/kaybetme/sandık dönüşlerinde en uzun kare 2–5 kat kısaldı; ama menüye her dönüşte ve yeni bölüm kurulurken 30–50 ms'lik kareler kaldı. Seyrek 120–380 ms'lik takılmalar (oyun kodunun dışında, Update'te değil) build 1'den beri var, sebebi bulunamadı.
- 4× ölçümü sürüyor (rapora girecek); 1×'te 30–45 ms olan kareler 4×'te 33 ms'yi kesin aşar.
- Tam tablo: `docs/perf/pm136/sonra5/ozet_cpu1.md`, önce: `docs/perf/pm136/once/ozet_cpu1.md`.

## 2. Yeni oyuncu testi (1, 5 sandık, 7, 12, 25, 30 × düz itiş + sabırsız; 390×844 ve 390×664)
- 24 koşunun hepsi kazandı. Hata 0, yutulan dokunuş 0, yerleşim çakışması 0, eksik harf 0, erken geçen 0, tempo KRİTİK 0, metin aralığı en az 1,08 sn.
- 1. bölüm düz itiş (844): 7 hareketin 1'inde şerit 250 ms içinde çizilmedi (664'te 0).
- 25: takılan çıkıntının kırmızısı ekranda 1,3–1,7 sn (ölçülen).
- Sandık 5: ödül anı ve menüye dönüş çalıştı.

## 3. Kör izleyici
- **7 (zincir): GEÇTİ.** A) iki çifti doğru gösterdi. B) zincirin altındaki tokmağı "kısmen, dikkatle bakınca" gördü.
- **25 (değnek), ilk kareler: KALDI.** Testçinin karesi kırmızıdan önce (bırakıştan 0,22 sn sonra), sonraki kare 8,5 sn'de: kırmızıyı hiç görmedi. A) "nedenini görmedim". B) "komşu parçaların konumunu" (yanlış).
- 25 düzeltilmiş karelerle (takılmadan 0,8 sn sonra `L25_k04`, değnekten 1–2 sn sonra `L25_k11–k13`) yeniden soruldu; sonuç rapora girecek.

## 4. Değnek ve zincir değişikliği (PM_133_EK2)
- Değnek: takılan çıkıntının kırmızısı 1 sn daha uzun; değişen çıkıntılar 1 sn %115 büyüyüp iniyor (parıltıyla).
- Zincir: her zaman üstte; zincirsiz bir parçanın çıkıntısının üstünden geçen halkalar ince ve yarı saydam (`Z_zincir_once_sonra.png`). `&zinciralt=1` kaldırıldı.
