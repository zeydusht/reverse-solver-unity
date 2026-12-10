# PM_140 §1a: ders denetimi (önce / sonra)

**Nasıl ölçüldü:** oyunun kendi ölçeri (`GameRoot.Tempo140`, yalnız `&qa=1`). Her karede ders adımının durumunu yazar ve süreleri toplar. Yeni oyuncu testçisi bu sayıları okur (390×844, düz tarz; sabırsız tarzın denemeleri ayrı tabloda).
- **Önce:** p139 kodu + ölçer (build A, TestFlight 14 ile aynı ders davranışı).
- **Sonra:** PM_140 kodu (son build).

**Durumlar:**

| Durum | Anlamı | Ölü mü? |
|---|---|---|
| `anim` | Hamle animasyonu: kayma, çarpıp geri sekme, çıkış uçuşu, booster etkisi. Kilit kırılması, kesilme ve patlama da hamlenin sonucu olarak buraya sayılır. | Hayır (PM: sayılmaz) |
| `zorunlu` | Adım yalnız kendi parçasını oynatıyor. Başka parça itilirse olmaz. | Hayır, ama zorunlu adım olarak sayılır |
| `open` | Tahta serbest: her parça oynar. | Hayır |
| `tap` | Açıklama ya da "takıldı" yazısı her dokunuşla geçiyor. | Hayır |
| `kapi_tahta` | Açıklama ilk 0,3 sn'sinde. Dokunuş henüz geçmez, ama bir parçayı sürüklemek yazıyı kapatır ve hamleyi yaptırır. | Hayır (yalnız "sonra"da var) |
| `kapi` | Açıklamanın okuma kapısı: dokunuş da, parça da işe yaramıyor. | **Evet** |
| `kurulus` | Bölüm açılışı, ilk yazıdan önce. | **Evet** |
| `sonuc` | Engelin cevabı: kilidin kırılması, kesilme/patlama, çekicin reddi, takılmanın sekmesi. Parça durdu ama engel hâlâ "konuşuyor" (en çok 0,35 sn). "Tepki" sütununda ayrı sayılır. | Hayır, ayrı sayılır (Claude Code yorumu: hamle animasyonunun parçası; planda Codex #2 KABUL) |
| `bekle` | Hiçbir şey oynamıyor, yazı gelmedi; dokunuş yutuluyor (eski "≥ 1 sn yazısız"). | **Evet** |
| `takildi` | Takılmanın kırmızısı ile "takıldı" yazısı arası; dokunuş yutuluyor. | **Evet** |
| `ovgu` | "Harika!" kutuda (0,8 sn); dokunuş yutuluyor. | **Evet** |
| `geri` | Uygulamada kaybedince "tekrar dene" geri sarması. | **Evet** |
| `donma` | Bir kare 0,25 sn'den uzun sürdü (yalnız son build'in ölçerinde). Testte tek bir tane var: bölüm açıldıktan ~0,6 sn sonra 1,2–1,4 sn. Ders kapalıyken (`&ders=0`) de aynı ve oyunun kendi işi 15 ms; taze sayfada doğrudan bağlantıyla açılan ilk bölümün ilk çizimi. Gerçek oyunda bölüme menüden girilir ve menü o bölümü önceden çiziyor. | Ayrı gösterilir, ders ölüsüne katılmaz |

"Aralık": hamle animasyonunun bittiği andan sıradaki yazının çıktığı ana kadar geçen süre.

## Özet (390 × 844, düz itiş)

| Bölüm | Zorunlu adım önce → sonra | Ölü sn önce → sonra | Tepki sn sonra | En uzun aralık sn önce → sonra | Serbest oyuna kadar sn önce → sonra |
|---|---|---|---|---|---|
| 1 (Jigo) | rehber (değişmedi, §1b.6) | 5,93 → **0,62** | 0,15 | 1,28 → 0,26 | – |
| 3 (kilit) | 5 → **2** | 11,66 → **0,90** | 0,46 | 1,68 → 0,08 | 30,4 → 25,5 |
| 6 (makas) | 2 → **1** | 3,17 → **0,33** | 0,52 | 5,47 → 0,08 | 25,7 → 21,9 |
| 7 (zincir) | 3 → **2** | 6,15 → **0,26** | 0,15 | 1,29 → 0,10 | 14,1 → 11,2 |
| 11 (bomba) | 2 → 2 | 8,97 → **0,15** | 0,15 | 1,25 → 0,08 | 12,9 → 10,6 |
| 13 (çekiç) | 3 → **2** | 8,00 → **0,78** | 0,50 | 1,16 → 0,10 | 24,6 → 21,3 |
| 18 (saat) | 1 → 1 | 4,51 → **0,36** | 0 | 1,28 → 0,20 | 19,4 → 18,3 |
| 21 (duvar) | 2 → 2 | 1,74 → **0,18** | 0 | 1,11 → 0,00 | 11,8 → 9,3 |
| 25 (değnek) | 3 → **2** | 2,54 → **0,22** | 0,12 | 2,52 → 0,08 | 16,1 → 14,8 |

- **Hedef (§1c):** her derste ölü ≤ 1 sn ve 0,3 sn'den uzun aralık yok. **Tuttu:** en çok 0,90 sn (3), en uzun aralık 0,26 sn (1). 664 ve hızlı fiskede de aynı (aşağıda).
- **"Önce" sütunundaki ölü süre** sayfa açılışının donmasını da içeriyor; o build'in ölçeri bunu ayıramıyordu. Adım tabloları ve en uzun aralık karşılaştırma için daha doğru.
- **Tepki ile birlikte** 3 (1,36 sn) ve 13 (1,28 sn) 1 sn'yi geçiyor. Tepki kilidin kırılması, çekicin reddi ve takılmanın sekmesi; hamlenin parçası sayıldı (Claude Code yorumu, planda Codex #2 KABUL). PM aksini derse, ikisi de 0,35 sn'lik sonuçlardan oluşuyor.
- **Serbest oyuna kadar geçen süre** her derste 1–5 sn kısaldı. Düz testçi her yeni yazıyı ~2 sn okuyor; bu yüzden fark küçük. Kazanılan süre bekleme kapılarından geliyor ve "ölü" sütununda görünüyor.

## Sabırsız tarz: başka parça denemeleri (390 × 844)

| Bölüm | 3 | 6 | 7 | 11 | 13 | 18 | 21 | 25 |
|---|---|---|---|---|---|---|---|---|
| Önce (çıktı / olmadı) | 0 / 6 | 0 / 3 | 0 / 4 | 0 / 5 | 0 / 5 | 1 / 2 | 0 / 3 | 0 / 3 |
| **Sonra** | **3 / 3** | **1 / 1** | **1 / 2** | 0 / 4 | **1 / 4** | 1 / 2 | 0 / 3 | **1 / 2** |

"Olmadı"ların hepsi zorunlu adımlarda: sabırsız testçi bir açıklamayı dokunarak geçip hemen sıradaki zorunlu adımda başka parçayı deniyor. 11 ve 21 iki zorunlu adımla bitiyor; aşağıdaki gerekçelere bakın.

## 390 × 664 ve hızlı fiske

| Bölüm | 664 düz: ölü / aralık | 664 sabırsız: ölü | 844 hızlı: ölü / aralık |
|---|---|---|---|
| 1 | 0,62 / 0,23 | 0,64 | 0,61 / 0,24 |
| 3 | 0,85 / 0,10 | 0,89 | 0,89 / 0,10 |
| 6 | 0,35 / 0,10 | 0,40 | 0,33 / 0,09 |
| 7 | 0,21 / 0,08 | 0,29 | 0,30 / 0,10 |
| 11 | 0,22 / 0,10 | 0,15 | 0,24 / 0,08 (build J) |
| 13 | 0,74 / 0,10 | 0,71 | 0,78 / 0,10 |
| 18 | 0,33 / 0,22 | 0,37 | 0,34 / 0,20 |
| 21 | 0,26 / 0,09 | 0,24 | 0,30 / 0,09 |
| 25 | 0,26 / 0,10 | 0,20 | 0,33 / 0,08 |

Bütün koşular kazandı: 844'te 18/18, 664'te 18/18, hızlıda 9/9. Uygulamada ipucu hiçbirinde çıkmadı. Dokunma, yerleşim (övgü yazısı dahil, tur 1'den beri), font ve tempo KRİTİK/ÖNEMLİ: 0. Rakamlar 11 Aralık 00:47–00:57 koşularından; 11 (bomba sahnesi değişti) son build'in 01:2x koşularından.

## Zorunlu adımlar ve neden zorunlu kaldıkları (§1b.4)

En çok 2 zorunlu adım kuralı her derste tutuyor (`Pm140Tests.EveryLessonHasAtMostTwoForcedSteps`). Kalan zorunlu adımlar ve neden kaldıkları:

| Bölüm | Zorunlu adım | Neden zorunlu |
|---|---|---|
| 1 | Jigo'nun rehber adımları | §1b.6: elin ve Jigo'nun adımları olduğu gibi kalıyor; yalnız bekleme kısaldı. |
| 3 (kilit) | `lock_try` ("kilitli parçayı itmeyi dene") | Kural, kilidin "hayır" demesini görmekle öğreniliyor. Başka parça itilirse bu an hiç olmaz. |
| 3 | `lock_go` (kilit açılınca o parçayı çıkar) | Dersin kanıtı: sayı 0 olunca aynı parça çıkıyor. Başka parça çıkarsa açılan kilit gösterilmeden kalır. Sayaç adımları (`lock_count`, `lock_again`, `lock_last`) artık öneri: her parça oynar, her hamle sayacı düşürür (`TheLockLessonHoldsForAnyThreeMoves`, 128 sıra). |
| 6 (makas) | makas + hedefi (tek adım sayıldı) | Araç dersi: aracı kullanmadan ders olmaz. Açılan parçayı çıkarma (`lesson_freed`) artık öneri. |
| 7 (zincir) | `chain_try` ("zincirli parçayı kaydır") | Kural, takılan çifti görmekle öğreniliyor. |
| 7 | `chain_go` (çifti birlikte çıkar) | Dersin kanıtı: yol açılınca çift birlikte çıkıyor. Yol açma (`chain_open`) artık öneri: oyuncu hangi parçayı alırsa alsın çift en çok 11 hamlede açılıyor (`TheChainLessonOpensWhateverThePlayerTakesFirst`, 60 rastgele koşu). |
| 11 (bomba) | `bomb_try` (bombanın yolunu aç) | Serbest bırakılırsa bomba patlayabilir: ilk bombanın sayısı 4, başka dört hamlede sıfır olur. Ders "patlatma" değil "kurtarma" öğretiyor. |
| 11 | `bomb_go` (bombayı çıkar) | Aynı neden: bomba hâlâ sayıyor. |
| 13 (çekiç) | çekiç + hedefi (tek adım sayıldı) | Araç dersi. |
| 13 | `booster_ret` (çekiç bombayı kırmaz) | Kuralın yarısı bu "hayır": çekiç bombaya vurulamaz. Oyuncu kendisi denemezse görülmez. Açılan parçayı çıkarma artık öneri. |
| 18 (saat) | saat düğmesi | Araç dersi. Donan süre (`lesson_clock_free`) zaten serbestti. |
| 21 (duvar) | `wall_try` (parçayı duvara kaydır) | Kural, duvarın parçayı durdurmasını görmekle öğreniliyor. |
| 21 | `wall_go` (duvarsız yönden çıkar) | Dersin kanıtı: aynı parça duvarsız yönden çıkıyor. Bu adımdan sonra tahta serbest. |
| 25 (değnek) | `wand_try` ("bunu kaydırmayı dene") | Sıkışık bölgeyi görmek için. |
| 25 | değnek + hedefi (tek adım sayıldı) | Araç dersi. Açılan parçayı çıkarma artık öneri. |

**Claude Code yorumu:** bir araç dersinde "düğmeye bas" ile "tahtada hedefi seç" tek zorunlu adım sayıldı. Oyuncu için ikisi tek bir hareket: aracı kullanmak.

## Adım adım (390 × 844, düz itiş)

### 1. bölüm

**Önce** (ölü 5.93 sn, tepki 0.00 sn):

| Adım | Tür | Ölü: süre ve neden | Tepki sn | Aralık sn | Başka parça oynar mı |
|---|---|---|---|---|---|
| rehber_giris | açıklama | 0.16 okuma kapısı (zamanlayıcı) | 0 | – | hayır |
| rehber | zorunlu hamle (rehber) | 1.27 yazısız bekleme (zamanlayıcı); 3.21 kırmızı + sessizlik, yazı yok | 0 | 1.27 | hayır |
| rehber_takildi | açıklama | 0 | 0 | – | hayır |
| rehber | zorunlu hamle (rehber) | 1.28 "Harika!" kutuda (zamanlayıcı) | 0 | 1.28 | hayır |

**Sonra** (ölü 0.62 sn, tepki 0.15 sn; açılış donması 2.49 sn ayrı):

| Adım | Tür | Ölü: süre ve neden | Tepki sn | Aralık sn | Başka parça oynar mı |
|---|---|---|---|---|---|
| rehber_giris | açıklama | 0 | 0 | – | parçaya basmak yazıyı kapatır, sıradaki adım izin veriyorsa hamle olur |
| rehber | zorunlu hamle (rehber) | 0.27 yazısız bekleme (zamanlayıcı); 0.28 kırmızı + sessizlik, yazı yok | 0 | 0.26 | hayır |
| rehber_takildi | açıklama | 0 | 0 | – | parçaya basmak yazıyı kapatır, sıradaki adım izin veriyorsa hamle olur |
| rehber | zorunlu hamle (rehber) | 0.08 yazısız bekleme (zamanlayıcı) | 0.15 | 0.08 | hayır |

### 3. bölüm

**Önce** (ölü 11.66 sn, tepki 0.92 sn):

| Adım | Tür | Ölü: süre ve neden | Tepki sn | Aralık sn | Başka parça oynar mı |
|---|---|---|---|---|---|
| lock_intro | açıklama | 0.17 bölüm açılışı; 4.63 okuma kapısı (zamanlayıcı) | 0 | – | hayır |
| lock_try | zorunlu hamle | 2.29 kırmızı + sessizlik, yazı yok | 0 | – | hayır |
| lock_count | zorunlu hamle | 0 | 0 | – | hayır |
| lock_again | zorunlu hamle | 1.10 yazısız bekleme (zamanlayıcı) | 0.15 | 1.25 | hayır |
| lock_last | zorunlu hamle | 1.09 yazısız bekleme (zamanlayıcı) | 0.17 | 1.24 | hayır |
| lock_go | zorunlu hamle | 1.09 yazısız bekleme (zamanlayıcı); 1.30 "Harika!" kutuda (zamanlayıcı) | 0.60 | 1.68 | hayır |

**Sonra** (ölü 0.90 sn, tepki 0.46 sn; açılış donması 2.46 sn ayrı):

| Adım | Tür | Ölü: süre ve neden | Tepki sn | Aralık sn | Başka parça oynar mı |
|---|---|---|---|---|---|
| lock_intro | açıklama | 0.17 bölüm açılışı | 0 | – | parçaya basmak yazıyı kapatır, sıradaki adım izin veriyorsa hamle olur |
| lock_try | zorunlu hamle | 0.46 kırmızı + sessizlik, yazı yok | 0 | – | hayır |
| lock_count | serbest (el öneri gösterir) | 0 | 0 | – | evet |
| lock_again | serbest (el öneri gösterir) | 0.08 yazısız bekleme (zamanlayıcı) | 0.17 | 0.08 | evet |
| lock_last | serbest (el öneri gösterir) | 0.10 yazısız bekleme (zamanlayıcı) | 0.16 | 0.08 | evet |
| lock_go | zorunlu hamle | 0.09 yazısız bekleme (zamanlayıcı) | 0.13 | 0.08 | hayır |

### 6. bölüm

**Önce** (ölü 3.17 sn, tepki 4.38 sn):

| Adım | Tür | Ölü: süre ve neden | Tepki sn | Aralık sn | Başka parça oynar mı |
|---|---|---|---|---|---|
| lesson_scissors | zorunlu hamle (booster) | 0.19 bölüm açılışı | 0 | – | hayır |
| lesson_scissors_target | zorunlu hamle (booster) | 0 | 0 | – | hayır |
| lesson_freed | zorunlu hamle | 1.09 yazısız bekleme (zamanlayıcı); 1.28 "Harika!" kutuda (zamanlayıcı) | 4.38 | 5.47 | hayır |
| lesson_scissors_when | açıklama | 0.61 okuma kapısı (zamanlayıcı) | 0 | – | hayır |

**Sonra** (ölü 0.33 sn, tepki 0.52 sn; açılış donması 2.44 sn ayrı):

| Adım | Tür | Ölü: süre ve neden | Tepki sn | Aralık sn | Başka parça oynar mı |
|---|---|---|---|---|---|
| lesson_scissors | zorunlu hamle (booster) | 0.15 bölüm açılışı | 0 | – | hayır |
| lesson_scissors_target | zorunlu hamle (booster) | 0 | 0 | – | hayır |
| lesson_freed | serbest (el öneri gösterir) | 0.10 yazısız bekleme (zamanlayıcı) | 0.39 | 0.08 | evet |
| lesson_scissors_when | açıklama | 0.08 yazısız bekleme (zamanlayıcı) | 0.13 | 0.07 | parçaya basmak yazıyı kapatır, sıradaki adım izin veriyorsa hamle olur |

### 7. bölüm

**Önce** (ölü 6.15 sn, tepki 0.00 sn):

| Adım | Tür | Ölü: süre ve neden | Tepki sn | Aralık sn | Başka parça oynar mı |
|---|---|---|---|---|---|
| chain_intro | açıklama | 0.15 bölüm açılışı; 3.51 okuma kapısı (zamanlayıcı) | 0 | – | hayır |
| chain_try | zorunlu hamle | 0 | 0 | – | hayır |
| chain_open | zorunlu hamle | 1.28 "Harika!" kutuda (zamanlayıcı) | 0 | 1.29 | hayır |
| chain_go | zorunlu hamle | 1.22 "Harika!" kutuda (zamanlayıcı) | 0 | – | hayır |

**Sonra** (ölü 0.26 sn, tepki 0.15 sn; açılış donması 2.59 sn ayrı):

| Adım | Tür | Ölü: süre ve neden | Tepki sn | Aralık sn | Başka parça oynar mı |
|---|---|---|---|---|---|
| chain_intro | açıklama | 0.16 bölüm açılışı | 0 | – | parçaya basmak yazıyı kapatır, sıradaki adım izin veriyorsa hamle olur |
| chain_try | zorunlu hamle | 0 | 0 | – | hayır |
| chain_open | serbest (el öneri gösterir) | 0 | 0 | – | evet |
| chain_go | zorunlu hamle | 0.10 yazısız bekleme (zamanlayıcı) | 0.15 | 0.1 | hayır |

### 11. bölüm

**Önce** (ölü 8.97 sn, tepki 0.15 sn):

| Adım | Tür | Ölü: süre ve neden | Tepki sn | Aralık sn | Başka parça oynar mı |
|---|---|---|---|---|---|
| bomb_lesson | açıklama | 0.17 bölüm açılışı; 5.23 okuma kapısı (zamanlayıcı) | 0 | – | hayır |
| bomb_rule | açıklama | 0.63 okuma kapısı (zamanlayıcı) | 0 | – | hayır |
| bomb_try | zorunlu hamle | 0 | 0 | – | hayır |
| bomb_both | açıklama | 1.10 yazısız bekleme (zamanlayıcı); 0.61 okuma kapısı (zamanlayıcı) | 0.15 | 1.25 | hayır |
| bomb_go | zorunlu hamle | 1.22 "Harika!" kutuda (zamanlayıcı) | 0 | – | hayır |

**Sonra** (ölü 0.30 sn, tepki 0.15 sn; açılış donması 3.05 sn ayrı):

| Adım | Tür | Ölü: süre ve neden | Tepki sn | Aralık sn | Başka parça oynar mı |
|---|---|---|---|---|---|
| bomb_lesson | açıklama | 0.22 bölüm açılışı | 0 | – | parçaya basmak yazıyı kapatır, sıradaki adım izin veriyorsa hamle olur |
| bomb_rule | açıklama | 0 | 0 | – | parçaya basmak yazıyı kapatır, sıradaki adım izin veriyorsa hamle olur |
| bomb_try | zorunlu hamle | 0 | 0 | – | hayır |
| bomb_both | açıklama | 0.08 yazısız bekleme (zamanlayıcı) | 0.15 | 0.08 | parçaya basmak yazıyı kapatır, sıradaki adım izin veriyorsa hamle olur |
| bomb_go | zorunlu hamle | 0 | 0 | – | hayır |

### 13. bölüm

**Önce** (ölü 8.00 sn, tepki 1.27 sn):

| Adım | Tür | Ölü: süre ve neden | Tepki sn | Aralık sn | Başka parça oynar mı |
|---|---|---|---|---|---|
| lesson_hammer_intro | açıklama | 0.17 bölüm açılışı; 2.15 okuma kapısı (zamanlayıcı) | 0 | – | hayır |
| lesson_hammer | zorunlu hamle (booster) | 0 | 0 | – | hayır |
| lesson_hammer_bomb | zorunlu hamle (booster) | 2.70 yazısız bekleme (zamanlayıcı) | 0.70 | – | hayır |
| lesson_hammer_target | zorunlu hamle (booster) | 0 | 0 | – | hayır |
| lesson_freed | zorunlu hamle | 1.10 yazısız bekleme (zamanlayıcı); 0.78 "Harika!" kutuda (zamanlayıcı) | 0.57 | 1.16 | hayır |
| lesson_hammer_when | açıklama | 1.10 okuma kapısı (zamanlayıcı) | 0 | – | hayır |

**Sonra** (ölü 0.78 sn, tepki 0.50 sn; açılış donması 4.46 sn ayrı):

| Adım | Tür | Ölü: süre ve neden | Tepki sn | Aralık sn | Başka parça oynar mı |
|---|---|---|---|---|---|
| lesson_hammer_intro | açıklama | 0.19 bölüm açılışı | 0 | – | parçaya basmak yazıyı kapatır, sıradaki adım izin veriyorsa hamle olur |
| lesson_hammer | zorunlu hamle (booster) | 0 | 0 | – | hayır |
| lesson_hammer_bomb | zorunlu hamle (booster) | 0.10 yazısız bekleme (zamanlayıcı); 0.30 okuma kapısı (zamanlayıcı) | 0.35 | 0.1 | hayır |
| lesson_hammer_target | zorunlu hamle (booster) | 0 | 0 | – | hayır |
| lesson_freed | serbest (el öneri gösterir) | 0.10 yazısız bekleme (zamanlayıcı) | 0.07 | 0.1 | evet |
| lesson_hammer_when | açıklama | 0.10 yazısız bekleme (zamanlayıcı) | 0.08 | 0.09 | parçaya basmak yazıyı kapatır, sıradaki adım izin veriyorsa hamle olur |

### 18. bölüm

**Önce** (ölü 4.51 sn, tepki 0.00 sn):

| Adım | Tür | Ölü: süre ve neden | Tepki sn | Aralık sn | Başka parça oynar mı |
|---|---|---|---|---|---|
| lesson_clock_intro | açıklama | 0.13 bölüm açılışı; 2.98 okuma kapısı (zamanlayıcı) | 0 | – | hayır |
| lesson_clock | zorunlu hamle (booster) | 0.21 yazısız bekleme (zamanlayıcı) | 0 | – | hayır |
| lesson_clock_free | serbest | 0.88 yazısız bekleme (zamanlayıcı) | 0 | 1.1 | evet |
| lesson_clock_when | açıklama | 0.30 okuma kapısı (zamanlayıcı) | 0 | 1.28 | hayır |

**Sonra** (ölü 0.36 sn, tepki 0.00 sn; açılış donması 2.41 sn ayrı):

| Adım | Tür | Ölü: süre ve neden | Tepki sn | Aralık sn | Başka parça oynar mı |
|---|---|---|---|---|---|
| lesson_clock_intro | açıklama | 0.16 bölüm açılışı | 0 | – | parçaya basmak yazıyı kapatır, sıradaki adım izin veriyorsa hamle olur |
| lesson_clock | zorunlu hamle (booster) | 0.20 yazısız bekleme (zamanlayıcı) | 0 | 0.2 | hayır |
| lesson_clock_free | serbest | 0 | 0 | – | evet |
| lesson_clock_when | açıklama | 0 | 0 | – | parçaya basmak yazıyı kapatır, sıradaki adım izin veriyorsa hamle olur |

### 21. bölüm

**Önce** (ölü 1.74 sn, tepki 0.00 sn):

| Adım | Tür | Ölü: süre ve neden | Tepki sn | Aralık sn | Başka parça oynar mı |
|---|---|---|---|---|---|
| wall_try | zorunlu hamle | 0.19 bölüm açılışı | 0 | – | hayır |
| wall_why | açıklama | 0.30 okuma kapısı (zamanlayıcı) | 0 | 1.11 | hayır |
| wall_go | zorunlu hamle | 1.25 "Harika!" kutuda (zamanlayıcı) | 0 | – | hayır |

**Sonra** (ölü 0.18 sn, tepki 0.00 sn; açılış donması 3.26 sn ayrı):

| Adım | Tür | Ölü: süre ve neden | Tepki sn | Aralık sn | Başka parça oynar mı |
|---|---|---|---|---|---|
| wall_try | zorunlu hamle | 0.18 bölüm açılışı | 0 | – | hayır |
| wall_why | açıklama | 0 | 0 | – | parçaya basmak yazıyı kapatır, sıradaki adım izin veriyorsa hamle olur |
| wall_go | zorunlu hamle | 0 | 0 | – | hayır |

### 25. bölüm

**Önce** (ölü 2.54 sn, tepki 1.42 sn):

| Adım | Tür | Ölü: süre ve neden | Tepki sn | Aralık sn | Başka parça oynar mı |
|---|---|---|---|---|---|
| lesson_wand_try | zorunlu hamle | 0.16 bölüm açılışı | 0 | – | hayır |
| lesson_wand_jam | zorunlu hamle (booster) | 0 | 0 | – | hayır |
| lesson_wand_target | zorunlu hamle (booster) | 0 | 0 | – | hayır |
| lesson_freed | ? | 1.10 yazısız bekleme (zamanlayıcı); 1.28 "Harika!" kutuda (zamanlayıcı) | 1.42 | 2.52 | hayır |

**Sonra** (ölü 0.22 sn, tepki 0.12 sn; açılış donması 2.45 sn ayrı):

| Adım | Tür | Ölü: süre ve neden | Tepki sn | Aralık sn | Başka parça oynar mı |
|---|---|---|---|---|---|
| lesson_wand_try | zorunlu hamle | 0.14 bölüm açılışı | 0 | – | hayır |
| lesson_wand_jam | zorunlu hamle (booster) | 0 | 0 | – | hayır |
| lesson_wand_target | zorunlu hamle (booster) | 0 | 0 | – | hayır |
| lesson_wand_freed | serbest (el öneri gösterir) | 0.08 yazısız bekleme (zamanlayıcı) | 0.12 | 0.08 | evet |

