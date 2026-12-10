# PM_140 raporu (11 Aralık 2026)

**Durum: TAMAM.**
- Dersler artık oyuncuyu bekletmiyor:
  - her derste ölü süre ≤ 0,90 sn;
  - hamleden sonraki yazı en geç 0,26 sn sonra geliyor;
  - dokunma, yerleşim, font ve tempo KRİTİK/ÖNEMLİ 0.
- Kör izleyiciler (3, 7, 11, 25, 21/844, 21/664) kuralı doğru söyledi (`docs/qa/ekip/PM_140/kor_izleyici.md`).
- Codex sonuç turu: 1 madde kabul edilip düzeltildi, kalanlar gerekçeli RET.
- TestFlight 1.0.0 (15) iç grup Ekip'e yüklendi (11 Aralık 02:36, koşu 48665599382).

## Linkler
- Önizleme: https://zeydusht.github.io/reverse-solver-unity/p140/?lang=tr
- Ders denetimi (§1a): `ders_denetim.md`.
- Ders panoları: `dersler.png` (390 × 844), `dersler_664.png`.
- Codex: `docs/tartisma/PM_140_plan.md`, `docs/tartisma/PM_140_sonuc1.md`.

## §1 Ders temposu: önce / sonra (390 × 844, düz itiş)

| Ders | Zorunlu adım önce → sonra | Ölü sn önce → sonra | Hamleden sonra en uzun aralık sn | Serbest oyuna kadar sn önce → sonra |
|---|---|---|---|---|
| 1 (Jigo) | rehber, değişmedi (§1b.6) | 5,93 → **0,62** | 1,28 → 0,26 | – |
| 3 (kilit) | 5 → **2** | 11,66 → **0,90** | 1,68 → 0,08 | 30,4 → 25,5 |
| 6 (makas) | 2 → **1** | 3,17 → **0,33** | 5,47 → 0,08 | 25,7 → 21,9 |
| 7 (zincir) | 3 → **2** | 6,15 → **0,26** | 1,29 → 0,10 | 14,1 → 11,2 |
| 11 (bomba) | 2 → 2 | 8,97 → **0,15** | 1,25 → 0,08 | 12,9 → 10,6 |
| 13 (çekiç) | 3 → **2** | 8,00 → **0,78** | 1,16 → 0,10 | 24,6 → 21,3 |
| 18 (saat) | 1 → 1 | 4,51 → **0,36** | 1,28 → 0,20 | 19,4 → 18,3 |
| 21 (duvar) | 2 → 2 | 1,74 → **0,18** | 1,11 → 0,00 | 11,8 → 9,3 |
| 25 (değnek) | 3 → **2** | 2,54 → **0,22** | 2,52 → 0,08 | 16,1 → 14,8 |
| **Toplam** | 21 → **14** | **52,7 → 3,8** | | |

- **Ölü süre:** oyuncunun hiçbir şey yapamadığı zaman. Bunlar okuma kapısı, yazısız bekleme, kutudaki "Harika!" ve takılma ile yazı arasındaki sessizlik. Hamle animasyonu ve engelin cevabı (kilidin kırılması, kesilme, çekicin reddi) bunun dışında; ayrı "tepki" sütununda sayıldı (`ders_denetim.md`).
- **664 ve hızlı fiske:** aynı şekilde, ölü ≤ 0,89 sn ve en uzun aralık ≤ 0,26 sn.
- **Sabırsız testçi:** ders sırasında başka parçaları denedi. Öneri adımlarında artık çıkıyorlar: 3'te 3/3, 6'da 1/1, 7'de 1, 13'te 1, 18'de 1, 25'te 1; önce hiçbiri çıkmıyordu. Olmayanlar yalnız zorunlu adımlarda; nedenleri `ders_denetim.md`'de.
- **Uygulamada sorulmadan ipucu:** hiçbir koşuda yok. 6'daki işaret kalktı. İlk destek yalnız 1. bölümde, 5 sn ipucu yalnız 1–3'te.
- **"Önce" sütunu:** o build'in ölçeri sayfa açılışındaki donmayı ayıramıyordu, ölü süreye karıştı. Adım adım tablolar ve "en uzun aralık" sütunu karşılaştırma için daha doğru.

**Neler değişti:**
- Yazı, hamle animasyonu bitince en çok 0,3 sn içinde geliyor. Girdiyi yalnız hamle animasyonu kilitliyor.
- Açıklama 0,3 sn sonra her dokunuşla geçiyor. Bir parçaya basmak açıklamayı kapatıyor; hamleye izin varsa hamle oynuyor.
- Zorunlu adım her derste en çok 2. Geri kalanlar "öneri" adımı: el yalnız öneriyor, her parça oynuyor.
- "Harika!" kutuyu durdurmuyor; parçanın yerinde kısa bir yazı. Hiçbir kutuya, HUD'a ya da alt çubuğa binmiyor; yer yoksa yazı çıkmıyor, parıltı ve ses kalıyor.
- Kilidin kırılması 0,35 sn. Çekicin reddi bir dokunuşla geçiyor.
- 25: değneğin eli, altın kenarlar görünene kadar bekliyor. Değnekten sonraki yazı "Değnek çıkıntıları **düzeltti**! Şimdi **bunu** kaydır."
- 11: bomba dersinin mini sahnesi artık bombalara binmiyor (Codex 8).

**Açılış donması (ayrı tutuldu):** doğrudan linkle açılan taze sayfada, bölüm açıldıktan ~0,6 sn sonra 1–3 sn'lik tek bir kare.
- Ders kapalıyken (`&ders=0`) de aynı. Oyunun o karedeki işi ~15 ms; donma ilk çizimden.
- Menüden girişte bölüm önceden çiziliyor (`WarmLevelOnce`).
- iPhone'da doğrulanmadı. "PM'e sorular" 3.

## §2 PM_139 cevapları
- Kısa ekran eşiği, 664 satır eli (%70), 21'in duvarda biten şeridi: uygulandı.
- 21'i iki kör izleyici izledi (844 ve 664): "duvarlı kenara itilen parça çıkamaz, duvarsız yönden çıkar". Parça duvara dayalı kalıyor (k03–k04), sağdan çıkıyor (k07).
- **§2.6 süreler:** yavaş testçi 1–13'ü oynadı (390 × 844). Ölçüm, süre 600 sn'ye açılmış hâlde yapıldı; harcanan = 600 − kalan.

| Bölüm | Eski süre | Yavaşın harcadığı | Yeni süre (× 1,2, 5'e yukarı) | Son build'de yavaşa kalan |
|---|---|---|---|---|
| 4 | 69 | 65 | **80** | 12 sn (%15) |
| 5 | 55 | 53 | **65** | 12 sn (%18) |
| 6 | 69 | 69 | **85** | 18 sn (%21) |
| 8 | 89 | 99 (süre biterdi) | **120** | 27 sn (%23) |
| 9 | 62 | 66 (süre biterdi) | **80** | 18 sn (%23) |
| 10 | 70 | 90 (süre biterdi) | **110** | 17 sn (%15) |

- Değişenlerde yalnız `timer` değişti, `version` +1 (SL004–SL006, SL008–SL010 → v2). Uygulamanın kendi seviye kopyası da yenilendi.
- Değişmeyenlerde kalan ≥ %15: 1 %83, 2 %32, 3 %28, 7 %27, 11 %31, 12 %25, 13 %32.
- 10 × düz: 844 ve 664'te 110 sn'nin 74'ü kaldı.

## §3 Uygulamanın eski canlı kopyası (yan bulgu, düzeltildi)
- iOS build, GitHub Pages'teki `live/`'u okuyor. Yayındaki `live/` 1 Aralık'tan (`sl100-20261201-2006`): eski ders tahtaları ve eski süreler.
- **TestFlight ≤ 14:** internetli telefonda, bir kez indirildikten sonra bu eski kopya oynanıyordu.
- **Düzeltme:** uygulama cihazdaki kopyayı, kendi gömülü kopyasından eskiyse artık hiç kullanmıyor (sürüm damgası karşılaştırması). Test: `AnOlderRemoteCopyNeverReplacesTheAppsOwn`.
- TestFlight 15 bu yüzden kendi seviyelerini oynar. `live/`'u yayınlamak bu görevde yasak, Zeyd'in kararı ("PM'e sorular" 2).

## §4 TestFlight 1.0.0 (15)
- **Yüklendi:** 11 Aralık 02:36, yalnız iç grup **Ekip**. Koşu 48665599382, sürüm etiketi `ios-1.0.0-15`, dal `magaza-1.0` (`c4c72140`).
- Apple'ın işlemesi 10–30 dk sürer; sonra TestFlight'ta görünür.
- **İçerik:** PM_139 + PM_140. Seviyeler uygulamanın kendi kopyası (yeni süreler dahil); cihazdaki eski `live/` kopyası kullanılmaz.
- **`app_version`:** `ios-1.0.0(15)` (Info.plist CFBundleVersion 15; test `Pm139bTests`).
- **İlk üç deneme:** "App Store profili" adımında Apple API'sinin ilk çağrısı 60 sn'de yanıt vermedi. Adım yalnız okur, profil varsa onu kullanır. Apple'ın durum sayfasında açık arıza yoktu; 14'te aynı adım 5 sn sürmüştü. Dördüncü deneme (15 dk sonra) geçti.
- External grup, `magaza/`, `live/`, App Store Connect: dokunulmadı.

## Ekip ne buldu?

| Madde | Sonuç |
|---|---|
| EditMode testleri | Tam takım, son kodla: **1014 test, 0 hata** (2 atlanan, önceden de). |
| Yerel doğrulama, son build | **4/4.** `--send --player TEST_P140K` **7/7** (A6b, M5). |
| Canlı p140 (bayraksız) | **4/4.** gh-pages `0d20c940` (yalnız `p140/` ekli, gizli anahtar taraması 0); adres son build'i veriyor. |
| Testçi, dersler × düz ve sabırsız × 844 ve 664 | **36/36 kazandı.** Dokunma, yerleşim (övgü ve bomba sahnesi dahil), font, tempo KRİTİK/ÖNEMLİ: 0. |
| Testçi, dersler × hızlı fiske × 844 | **9/9 kazandı.** Bulgu 0. |
| Testçi, 1–13 yavaş × 844 (yeni süreler) | **13/13 kazandı.** Kalan süre her bölümde ≥ %15. |
| Testçi, 10 × düz × 844 ve 664 | **2/2 kazandı.** 110 sn'nin 74'ü kaldı. Bulgu 0. |
| Kör izleyici 25, 1. tur | **KALDI:** "tam etkisini göremedim" (el, altın kenarları kapatıyordu) → el, kenarlar görünene kadar bekliyor. |
| Kör izleyici 25, 2. tur | **KALDI:** "değnek parçaları toplu çıkarır" → değnekten sonraki yazı ne olduğunu söylüyor. Aynı turda "Şimdi çıktı!" kutunun köşesine biniyordu → övgünün yeri her karede kutulara karşı seçiliyor; testçi bunu ölçüyor (`paud`). |
| Kör izleyici 25, 3. tur | **GEÇTİ:** "Değneği seçip bir bölgeye dokununca o bölgedeki parçaların çıkıntıları düzleşir, takılan parçalar kayabilir." |
| Kör izleyici 3 | **GEÇTİ:** "Kilitli parçanın üstündeki sayı başka parçalar çıktıkça azalır, 0 olunca kilit açılır." |
| Kör izleyici 7 | **GEÇTİ:** "Zincirle bağlı iki parça birlikte hareket eder; bir ucu takılırsa ikisi de kalır." |
| Kör izleyici 11 (iki kez) | **GEÇTİ:** "Bombalı parçanın sayısı her hamlede 1 azalır; 0 olmadan çıkarmalısın." İkinci koşu, mini sahnenin 7'li bombanın hücresine bindiğini gördü → sahne bütün bomba hücresini koruyor. |
| Kör izleyici 21 (844 ve 664) | **GEÇTİ:** "Duvarlı kenara itilen parça çıkamaz, duvarsız yönden çıkar." Parça duvarda duruyor. Çıkış şeridi ekranın kenarına kadar uzanıyor (önceki tasarım). |
| Testçi 1. tur: övgü yazısı | Yeni denetim 6, 13 ve 25'te kutuya binen "Harika!" buldu (tek kare: kutu, övgü yer değiştirmeden çıkıyordu) → övgünün yeri karenin sonunda, testçi okumadan önce seçiliyor. Sonra 0. |
| Codex plan eleştirisi (9 madde) | `docs/tartisma/PM_140_plan.md` |
| Codex sonuç (3 KRİTİK, 7 ÖNEMLİ) | **KABUL:** 8 (bomba sahnesi). **Kısmen KABUL:** 3 (testçinin tempo sütunu). **RET (ölçümle ya da ZEYDİN_GÖZÜ ile gerekçeli):** 1, 2, 4–7, 9, 10. 4. madde PM'e soru. Ayrıntı: `docs/tartisma/PM_140_sonuc1.md`. |

**Kör izleyicinin 4 cevabı (25, son tur):**
1. Öğrendiği: değnek seçilen bölgedeki çıkıntıları düzeltiyor; öncesi kırmızı takılma (k03–k05), sonrası düz kenar ve parçanın çıkışı (k08–k10).
2. Bilemediği: k06'da el sağ ortadaki parçayı gösteriyor, yıldızlar üst sırada çıkıyor. Değnek dörtte birlik bir bölgeyi seçiyor; el o bölgenin içine basıyor.
3. Göremediği: altın parıltı kısa, tek karede.
4. Üst üste binen: yok. "Şimdi çıktı!" boş hücrenin üstünde, "okunuyor ama sıkışık".

## PM'e sorular
1. **Gösterme ≤ 15 sn (ZEYDİN_GÖZÜ §3, Codex 4):**
   - 3, 6, 13 ve 18'de düz testçinin serbest oyuna kadar süresi 18–26 sn. Kısaldı ama 15'in üstünde.
   - Kalan süre testçinin her yazıyı ~2 sn okumasından ve hamlelerden geliyor. 3'ün öneri adımları ve 18'in 10 sn'lik donması açık tahta, oyuncu zaten oynuyor.
   - **Claude Code önerisi:** ölçüte yalnız zorunlu ve açıklama adımları sayılsın. Ya da 3'te "lock_again" ile "lock_last" tek yazıda birleşsin (~3 sn) ve 13'te ret yazısı kısalsın. Uygulanmadı.
2. **`live/` (TestFlight ≤ 14 ve web `&kaynak=live`):**
   - Yayındaki `live/` 1 Aralık'tan. TestFlight 15 bundan etkilenmiyor.
   - TestFlight 14 ve öncesi internetli telefonda eski seviyeleri oynuyor.
   - **Claude Code önerisi:** gömülü kopyayla aynı `live/` (`sl100-20261210-1804`) bir sonraki görevde yayınlansın. `Builds/live` hazır.
3. **Açılış donması:**
   - Yalnız doğrudan linkle açılan taze sayfada, 1–3 sn'lik tek bir kare. Ders kapalıyken de aynı.
   - **Claude Code önerisi:** Zeyd telefonda 3'e menüden girip ilk saniyelere baksın. Donma varsa ayrı bir iş olarak ölçülsün.
4. **Tepki yorumu:**
   - Engelin cevabı (kilidin kırılması 0,35 sn, çekicin reddi, takılmanın sekmesi) ölüden ayrı sayıldı.
   - Tepki eklenince 3: 0,90 + 0,46 = 1,36 sn, 13: 0,78 + 0,50 = 1,28 sn.
   - PM bunları da ölü sayarsa iki derste 1 sn'yi geçiyor; o zaman kilit ve ret 0,2 sn'ye inebilir. Uygulanmadı.

## Codex
- 2 çağrı, toplam 378 sn (6,3 dk): plan 103 sn, sonuç 275 sn.
- Kayıt: `docs/tartisma/codex_cagrilar.csv`.
