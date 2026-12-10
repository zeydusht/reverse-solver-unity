# PM_139 raporu (10 Aralık 2026)

**Durum: BİTMEDİ, 1 KRİTİK açık.** PM_139 §6 gereği raporlayıp durdum.

**Açık madde:** Menü açılır açılmaz (ilk 1 sn içinde) sekmeye dokunulursa ilk sekmede hâlâ uzun kare var.
- 2 sn sonra dokununca hedef tutuyor: 18/18 koşu ≤ 20 ms.
- Ayrıntı §4'te, soru "PM'e sorular"da.

**Geri kalanı tamam:** Zincir, pano, testler, app_version, 664 satırları, 844 aynen.

**Yayın durumu:** `p139/` gh-pages commit'i hazır (`c7b64c68`, yerel `gh-pages` dalı) ama gönderilemedi.
- Önce github.com'a bağlantı yoktu ("Could not resolve host").
- Bağlantı gelince göndermeyi Claude Code'un izin sistemi durdurdu; Zeyd'in onayı gerekiyor. Komut en altta.
- Bu yüzden canlı p139 doğrulaması yapılmadı.

## Linkler
- **Önizleme** (gönderilince): https://zeydusht.github.io/reverse-solver-unity/p139/?lang=tr
- **10. bölüm doğrudan:** https://zeydusht.github.io/reverse-solver-unity/p139/?lang=tr&c=ic&test=1&intro=0&set=sl100&lv=10
  - Test bağlantısı: kilitler açık, kayıt yalnız bellekte.

## §1 Zincir: önce / sonra (10. bölüm, 390 × 844)
| önce (p138, PM_138 §2.2: yabancı tokmak üstündeki halkalar gizli) | sonra (p139) |
|---|---|
| ![önce](once/lv10.png) | ![sonra](sonra/lv10.png) |

- **Zeyd'in ekran görüntüsü** (TestFlight 14): `zeyd_bolum10_zincir.png`.
  - Tahta bölüm dosyasıyla eşleşti: SL010, 6×6, 36 parça, iki kilit (14), turuncu yıldız ve mavi damla zinciri.
- **PM_138 §2.2 geri alındı.** Hiçbir halka gizlenmiyor ya da solmuyor; krem kenar duruyor.
- **Katman sırası** (alttan üste):
  1. Parçalar ve tokmaklar.
  2. Zincirler.
  3. İşaretler: kırmızı duvar, bütün zincir rozetleri, kilit ve bomba ile sayıları.
  4. Ders.
- **Zincirin yeri hiç değişmiyor:**
  - Her parçanın üstünde: kayan, takılan, uçan zincirli parçanın da, uçan çiftin geçtiği başka parçanın da.
  - Kesişen zincirler sabit sırada; bölümdeki ilk zincir üstte. Alttaki baştan sona çizili.
- **Kırmızı duvar artık kaldırılan parçanın da üstünde** (önce altındaydı).
  - Uçan zincirli çiftin ipi iki çıkış şeridinin arasındaki duvarlı şeridi kesebiliyor.
  - Denetim bunu 175 ölçümde buldu, hepsi çıkış sırasında. "Zincir duvarı örtmez" kuralı böyle sağlandı.
- **Ders içinde** (kör izleyici, 7 k06): Işıklı zincirli parçanın zinciri, ışıklı öbür parçanın altında kayboluyordu.
  - Artık zincirli parça ışıkta da üstte. Son build'de aynı kare tek parça.

## §2 Denetim
**Pano:** `zincir_panosu.png`.
- `sl100`'deki 73 zincirli bölümün ilk karesi, 844 boyunda, resmiyle. Her karenin altında bölüm numarası var.
- Boyut 1991 × 2727 px, 8,6 MB.
- İlk panoda 13 bölümün resmi yüklenmeden çekilmişti (Codex buldu). 73'ü de yeniden çekildi.
  - Oyunda bu olmuyor: resim dalışta yükleniyor. Yalnız doğrudan bağlantıyla soğuk açılışta oluyordu.

**Otomatik test** (`Pm139Tests`, gerçek tahta ve ip). Ayrıntı: `zincir_denetim.md`.
- Kapsam: 73 bölüm, 160 zincir, 6646 ölçüm.
  - Durumlar: ilk kare, sürüklerken, takılırken, bırakınca, çıkarken, bomba sayısı değişirken.
- Görünür halka kapsamı en düşük %98,5 (86, ilk kare); ölçüt ≥ %95. En uzun boşluk 0,038 hücre.
- **İşaret üstüne çizilen halka: 0.** Sayılan işaretler: rozet, kilit, bomba, sayı, duvar. Bomba sayısı değişirken de 0.
- Sürüklerken her zincirin sırası sabit ve kaldırılan parçanın üstünde.

**Yalnız rapor (değiştirilmedi):**
- **Zincirleri kesişen bölümler: 13 bölüm, 14 kesişim.**
  - Bölümler: 10, 12, 19, 39, 42, 49, 62, 66, 68, 69, 86, 88 (iki kesişim), 89.
- **Zincirin kilit ya da bomba üstünden geçtiği yerler: 29 bölümde 45 yer.**
  - 2 yerde kendi bombası.
  - Liste `zincir_denetim.md`'de. İşaret üstte, sayı tam okunuyor.

## §3 Telemetride sürüm
- **iOS:** `ios-1.0.0(15)`.
  - Sürüm ve build numarası uygulamanın kendisinden (`CFBundleVersion`) okunuyor; elle girilen bir şey yok.
- **Web:** Klasör adı: `web-p139`, `web-br`. Klasörsüz kök adreste eskisi gibi `web-<damga>`.
- `content_version` aynen kalıyor.
- **SQL taraması** (`docs/sql/`, `Tools/`):
  - `app_version`'ı okuyan tek yer `024_pano`, etiket olarak.
  - Kalıp ya da filtre yok; bozulan bir şey yok.
  - Migration yok, eski satırlara dokunulmadı.
- **Doğrulama:**
  - Birim testi: adres → `web-p139`, `ios-1.0.0(15)`.
  - Yerel `--send` 7/7. Yerel kök adreste satır `web-<damga>`, tasarım böyle.
  - Canlı p139 satırı yayından sonra okunacak.

## §4 İlk sekme
WebGL 1×, gerçek GPU, 390 × 844. Ayrıntı: `docs/perf/pm139/OLCUM.md`.

**`top` düzeldi:**
- Hiçbir kod parçası 0,5 ms'yi geçmezse `kod X.X ms` yazılıyor.
- Karede olanlar da yazılıyor: `ilk:sayfaN`, `isinma:sayfaN`, `GC×1`.
- iOS'ta bir sonraki build'den `cpu` ve `gpu` süreleri de geliyor.

**Isınma:** Kurulan her sayfa menü sakinken bir kez, görünmeden çiziliyor.
- İki karede bir sayfa.
- Parmak basılıyken ve basıştan sonraki 0,5 sn'de çalışmıyor.
- `&sekmeisinma=0` ile kapanıyor.

| ilk sekmenin en uzun karesi | |
|---|---|
| önce (p138), menüden 2 sn sonra | 50 · 17 · 17 ms (`top` boş) |
| önce (p138), 0,3 sn | 42 · 43 · 51 ms (`top` boş) |
| **sonra, 2 sn, ısınma açık (3 seri, 18 koşu)** | **18/18 ≤ 20 ms**, en çok 19,3 ms |
| sonra, 2 sn, ısınma kapalı (aynı build, 18 koşu) | 16/18 ≤ 20 ms (38,3 ve 254,5 ms) |
| sonra, 1 sn | 44,6 · 18,3 · 16,9 ms |
| sonra, 0,6 sn | 36 · 78 · 17,6 ms |
| sonra, 0,3 sn | 85 · 63 · 37 ms |

- **İlk 1 sn içindeki dokunuş (açık KRİTİK):**
  - Kaymanın kendisi en çok 28 ms. Uzun kare kaymadan sonra geliyor.
  - O karede oyunun kodu 0 ms, çoğunda GC×1.
  - O sırada menü hâlâ açılıyor: kendi kareleri 54–100 ms, 1024'lük resim çözülmesi 57 ms. Isınma o anda çizecek sayfa bulamıyor.
- **Menüde 100 ms'yi aşan kare:** ısınma açıkken 2/18 (348 ve 184 ms), kapalıyken 1/18 (191 ms). Isınmaya bağlı değil, menü açılışının kendisi.

## §5 PM_138 cevapları
**(5) 664'te diğer ders adımları:** Kısa ekranda (yükseklik < genişlik × 1,95) adım tahtanın üstüne yer varsa tek satır olur.
- 664'te 3, 6, 11, 13, 18 ve 25'in **bütün** adımları tahtanın üstünde tek satır.
- Tahtanın üstündeki şerit birkaç nokta kısaysa satır o yüksekliğe iniyor (6 ve 13: 26,5 pt).
- 11'de yol şeridi şeridi bölüyor. Orada daha kısa metin yolun yanında: "**Yolunu** aç.", "**BOMBAYI** çıkar!".
- 6'nın "MAKASI seç!" satırı artık çerçeveye binmiyor (önce 18 px biniyordu, PM_137'den beri).
- 21'de yer yok: üstte 6,5 pt, altta 0 pt. Kutular eskisi gibi tahtanın karanlık kısmında.
- **844 aynen:** 8 ders bölümünün bütün adımları p138 build'iyle ölçüldü; yer ve boy birebir aynı.

**(6) 25'in uygulama kutusu** 664'te tek satır.

**(7) `verify_build --send`:** `TEST_` adı 12 karakteri aşarsa koşu başlamadan duruyor.

Ders panoları: `dersler_664.png`, `dersler_844.png`.

| adım | uzun (844) | tek satır (664) |
|---|---|---|
| lock_intro | Bu parça **KİLİTLİ**. / Kilit açılmadan çıkamaz. | **KİLİTLİ**: açılmadan çıkamaz. |
| bomb_lesson | Bunlar **BOMBA**. Her hamlede / sayıları **1 azalır**. | **BOMBA**: her hamlede **1 azalır**. |
| bomb_rule | **0** olmadan bombalı parçayı / tahtadan çıkarmalısın! | **0** olmadan **bombayı** çıkar! |
| bomb_try | Bu bombanın **yolunu aç**. | (aynı; yolun yanında: **Yolunu** aç.) |
| bomb_go | Yolu açık. / **BOMBAYI** çıkar! | Yolu açık! **BOMBAYI** çıkar! (yolun yanında: **BOMBAYI** çıkar!) |
| wall_try | Bu parçayı **DUVARA** / doğru kaydır. | Bunu **DUVARA** doğru kaydır. (21'de yer yok) |
| wall_why | **DUVAR** durdurdu! / Duvarlı kenardan çıkış yok. | **DUVAR** durdurdu! Çıkış yok. (21'de yer yok) |
| lesson_scissors_when | Takılan parçaları açmak / için **makası** kullan. | Takılanı **makasla** aç. |
| lesson_wand_when | Bir bölge sıkışınca / **değneği** kullan. | Bir bölge sıkışınca **değneği** kullan. |
| lesson_clock_intro | Süre **azalıyor**! Bu / tahtayı bitiremezsin. | Süre **azalıyor**! Bitiremezsin. |
| lesson_hammer_intro | Bu bombanın yolu **kapalı**, / açması uzun sürer. | Bu bombanın yolu **kapalı**. |
| lesson_hammer_when | Yolu kapatan parçayı / kırmak için **çekici** kullan. | Yolu kapatanı **çekiçle** kır. |

## Ekip ne buldu?
| madde | sonuç |
|---|---|
| EditMode testleri | Tam takım, yayınlanan kodla: **1004 test, 0 hata** (2 atlanan, önceden de). |
| Yerel doğrulama, son build | 4/4. `--send --player TEST_P139C` 7/7 (A6b, M5). |
| Testçi, zincir: 7, 10, 39 × düz ve sabırsız × 844 ve 664 | **12/12 kazandı.** KRİTİK/ÖNEMLİ 0. Şeritsiz hareket 0. |
| Testçi, ders: 1, 3, 6, 11, 13, 18, 21, 25 × düz × 844 ve 664 | **16/16 kazandı.** Yerleşim, dokunma ve font KRİTİK/ÖNEMLİ 0. Tahta kayması (ders=0 ile) 0 pt. 25'te değneği oyuncu kendi kullandı. |
| Testçi 1. tur bulguları | 844'te bazı adımlar satıra dönmüştü ("844 aynen"e aykırı) → düzeltildi. 664'te 6, 11, 13 ve 21 tahtanın üstündeydi → 21 hariç düzeltildi (21'de yer yok). 6'nın makas satırı çerçeveye biniyordu (ÖNEMLİ) → düzeltildi. |
| Kör izleyici 10: "hangi parça hangisine bağlı?" | **GEÇTİ.** İkisi de doğru. "Bağların hiçbirinin yarım kaldığını görmedim." Kesişimde turuncuyu üstte gördü; kilitler açık. |
| Kör izleyici 7 (iki kez) | **GEÇTİ.** "Zincirle bağlı iki parça birlikte hareket eder; biri takılırsa ikisi de kalır." 1. seferde k06'da kaybolan zincir buldu → düzeltildi; son build'de tek parça. |
| Codex plan eleştirisi (10 madde) | `docs/tartisma/PM_139_plan.md` |
| Codex sonuç 1 (1 KRİTİK, 8 ÖNEMLİ, 1 KÜÇÜK) | **Kabul:** #9 (pano yeniden çekildi). **Ölçüldü, açık:** #1. **RET (gerekçeli):** #2–8, #10. Ayrıntı: `docs/tartisma/PM_139_sonuc1.md`. |
| Codex sonuç 2 (1 KRİTİK, 8 ÖNEMLİ, 1 KÜÇÜK) | **Kabul:** #7 (kör izleyici son build ile, GEÇTİ), #8 (tahta ders dışı hâliyle 14/14 aynı). **Açık:** #1. **RET:** #2–6, #9, #10. Ayrıntı: `docs/tartisma/PM_139_sonuc2.md`. |

**Kör izleyicinin cevapları (10):**
1. Turuncu: 2. satır 1. sütun ↔ 4. satır 6. sütun. Mavi: 2. satır 3. sütun ↔ 6. satır 6. sütun.
2. Yarım bağ yok. Turuncu üstte.
3. Kilit örtülmüyor.
4. Kural: bilmiyor. 10 ders bölümü değil; zinciri 7 öğretiyor.

Ayrıntı: `docs/qa/ekip/PM_139/kor_izleyici.md`.

## PM'e sorular
1. **Menü açılır açılmaz sekmeye dokunmak (Codex KRİTİK, açık).**
   - İlk 1 sn içinde ilk sekme 17–85 ms; 2 sn sonra 18/18 ≤ 20 ms.
   - Uzun kare kaymadan sonra geliyor ve menünün kendi açılış yükü (resimler, GC).
   - **Claude Code önerisi:** Bunu ayrı bir "menü açılışı" işine ayırmak. Menünün kendi açılış kareleri de 54–100 ms; ikisi aynı kaynaktan geliyor. Ölçüt "menü göründükten 1 sn sonra dokunuş ≤ 20 ms" olsun.
   - iPhone'da bir sonraki build'de `cpu` ve `gpu` alanları hangisinin baskın olduğunu gösterecek. Karar PM'in.
2. **Menüde ara sıra 180–350 ms kare** (18 koşuda 1–2). Isınma açık ya da kapalı fark etmiyor.
   - **Claude Code önerisi:** 1 ile aynı iş.
3. **Duvar şimdi kaldırılan parçanın da üstünde (1600).**
   - Zincir duvarı örtmesin diye gerekti. Sürüklenen parça duvar şeridinin altından geçiyor.
   - Görsel olarak sorun görmedim. PM onayı?
4. **664'teki dokunma eli** (satırın sağ ucu, %42–58 opak; PM_138'de kabul).
   - Codex iki turda da "soluk, kaçabilir" dedi.
   - **Claude Code önerisi:** Satırdaki eli biraz daha belirgin yapmak (%60–75). Karar PM'in.
5. **21 (duvar dersi) 664'te:** Yol şeridi duvarın ötesinde butonlara iniyor (PM_132'den beri).
   - Tahtanın üstünde de altında da satır için yer yok; kutu tahtanın karanlık kısmında.
   - **Claude Code önerisi:** Bu adımın şeridi duvarda dursun. Karar PM'in.
6. **10'u "yavaş" oynayan testçi süre bitince kaybediyor** (75 sn, süre 70 sn, 34 hamle; 1. turda iki boyda).
   - Bölüm bu görevde değişmedi. Bilgi için.
7. **Kısa ekran eşiği:** yükseklik < genişlik × 1,95 (390 × 760'a kadar kısa sayılır).
   - 844 (×2,16) ve 812 (×2,08) dışarıda.

## PM ajanının değerlendirmesi (product-manager alt ajanı, 10 Aralık)
Bunlar PM_MESAJ'da yazan kararlar değil. PM_139 §5 kuralı gereği "PM kararı" diye yazılmadı.
Ajan PRODUCT.md karar kaydına "2026-12-10 (2)" olarak işledi. Chat PM'in onayı bekleniyor; Claude Code bunlardan hiçbirini uygulamadı (§6: dur).

1. **Onay önerisi:**
   - Zincir tek parça, sıra kuralı, duvarın 1600'e çıkması.
   - Kısa ekran eşiği (yükseklik < genişlik × 1,95).
2. **İlk 1 sn dokunuşu (Codex KRİTİK):** "RET, blok değil". Gerekçe:
   - Gerçek oyuncu menü göründükten 1 sn dolmadan sekmeye dokunmaz.
   - 2 sn'de 18/18 tutuyor.
   - Son söz iPhone `perf` satırında.
3. **Menüdeki 180–350 ms kareler:** Ayrı, en çok 2 saatlik iş önerisi.
   - Hedef: 18 koşuda 0 kare > 100 ms; 1 sn'de dokunuş ≤ 20 ms.
   - TestFlight 15'i bloklamaz.
4. **664 satır eli** %60–75: onay önerisi.
5. **21'in yol şeridi** 664'te duvarda dursun: onay önerisi.
6. **10, yavaş oyuncu:** Bölüm değişmesin. Gerçek süreyi Zeyd iPhone'da ölçsün.

## Codex
- 3 çağrı, toplam 439 sn (7,3 dk): plan 81 sn, sonuç 1 170 sn, sonuç 2 188 sn.
- Kayıt: `docs/tartisma/codex_cagrilar.csv`.

## Yayın komutu (Zeyd çalıştırır, proje klasöründe)
```
git -c http.postBuffer=524288000 push origin gh-pages:gh-pages
```
- Yerel `gh-pages` dalı `c7b64c68`'de: `origin/gh-pages`'in (`52008166`) üstünde, yalnız `p139/` ekli (44 dosya). gizli anahtar taraması 0.
- Sonra canlı doğrulama:
  ```
  node Tools/verify_build.js https://zeydusht.github.io/reverse-solver-unity/p139
  ```
