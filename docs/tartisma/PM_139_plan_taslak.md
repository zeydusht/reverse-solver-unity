# PM_139 uygulama planı (taslak, Claude Code, 10 Aralık 2026)

Bölüm 10 = SL010 (6×6, kilit 14 ×2, zincir turuncu (0,1)–(5,3) ve mavi (2,1)–(5,5)). Yerel build 13'te ekrandaki kare birebir: `docs/art/pm139/once/lv10.png`.
Kesilmenin sebebi `ChainRope.Thin136` + `Behind138`: yabancı tokmak üstündeki halka alfa 0 (PM_138) / %30 ve ince (PM_137).

1. **Zincir kesintisiz:** `Thin136` varsayılan kapalı (eski hâller yalnız `&zincirince=1`, `&tokmak138=1` ile). Halka hiçbir yerde solmaz, incelmez, gizlenmez. Halka sayısı/aralığı aynı (halka boyu 0,50 hücre > aralık 0,37: üst üste biner, ilk/son halka rozetin altına girer).
2. **Katmanlar:**
   - Parça < zincir < işaret < ders.
   - Zincir k'nin halkaları `1292 − 2k`, krem kenarı bir alt sırada. Sıra sabit: ilk zincir hep üstte; kesişimde alttaki de kesintisiz çizilir.
   - Rozetler (her zincirin) işaret katmanına çıkar: 1796 (kenarı 1795). Kilit/bomba rozetleri 1800+ ve duvarlar 1300 değişmez.
   - Sürüklenen zincirin halkaları 1512'de (kendi parçasının üstünde, kilit/bomba/rozet altında). Rozetleri işaret katmanında kalır.
   - Bırakınca her zincir kendi sırasına döner.
3. **EditMode testleri (73 zincirli bölüm, gerçek `BoardView` + gerçek ip):**
   - **(a) Kapsam:** Rozetten rozete ip boyunca görünür halka kapsamı ≥ %95. İşaretlerin (rozet, kilit, bomba, duvar) altı paydadan çıkar. İlk karede ve zincirli parça adım adım dışarı kayarken (ip `Advance` ile ilerler).
   - **(b) Örtme:** Bir halkanın sınırı bir işaretle (rozet, kilit + sayısı, bomba + sayısı, duvar) kesişiyorsa halkanın sırası işaretinkinden küçük. Bomba sayısı değiştikten sonra ve sürüklerken de.
   - **(c) Kesişen zincirlerin sıra aralıkları ayrık.**
   - **Rapor listeleri:** Gerçek ip yolundan kesişen zincirli bölümler ve zincirin bomba/kilit üstünden geçtiği bölümler. Test bunları dosyaya yazar.
4. **Pano:** `Tools/ekip/zincir_pano139.js` (yerel build, 390×844, ilk kare, tahta kırpımı) → `docs/art/pm139/zincir_panosu.png`.
5. **app_version:**
   - **iOS:** `ios-<CFBundleShortVersionString>(<CFBundleVersion>)`. Yeni `RS_BuildNumber()` (int, RSApp.mm); yoksa ads.json `build_no`. CI'ın `build_no` girdisi de doğru yansır.
   - **Web:** `web-<klasör>` (`Application.absoluteURL` yolunun son parçası: p139, br, gz, live). Klasör yoksa eski damga.
   - `docs/sql` (024_pano yalnız etiket olarak okuyor) ve `verify_build` replay kontrolü (`^web-p20` → `^web-`) taranır. Migration yok.
6. **perf `top`:** Yerelde de boş geliyordu: en uzun karede oyunun adlı kodu yoksa `top` = "". Artık boş kalmaz:
   - Adlı parça yoksa `kod X.X ms` yazılır (update + late).
   - iOS'ta `FrameTimingManager` açıksa `cpu`/`gpu` alanları eklenir (`enableFrameTimingStats`).
7. **İlk sekme:**
   - Sayfalar önceden kuruluyor ama ekran dışında oldukları için ilk sekmeye kadar hiç çizilmiyor (ilk çizim: doku yükleme + shader/PSO).
   - Önceden kurulan her sayfa, sessiz bir karede bir kez görünmeden çizilir: ekranın içinde, `SortingGroup −32000`, arka planın altında. Her karede bir sayfa.
   - `gecis136` ile g_sekme ilk/sonraki ölçülür. Hedef WebGL 1× ≤ 20 ms.
8. **§5 (5)(6), 664 ders kutuları:**
   - Kutu tahtaya/karanlığa düşüyor ve tahtanın üstünde tam kutuya yer yoksa (`Band1.height < kutu boyu`) kısa tek satır kullanılır.
   - 844'te üstte yer olduğu için kural tetiklenmez ("844 aynen").
   - Kısa metin: `_short` anahtarı varsa o. Yoksa tam metin tek satıra (sığarsa). Sığmayanlara elle `_short` yazılır (`lesson_wand_when` vb.).
9. **§5 (7):** `verify_build --send`, 12 karakterden uzun `TEST_` adını baştan reddeder.
10. **Kontroller:**
    - EditMode; web build.
    - verify: yerel 4/4, `--send` 7/7, canlı p139 4/4.
    - Testçi:
      - 7, 10, 39 (en uzun zincir) × düz/sabırsız × 844/664.
      - 664'te 1, 3, 6, 11, 13, 18, 21, 25 (ders kutuları).
      - 844'te aynı ders bölümleri, önce/sonra kare farkı (aynen mi).
    - Kör izleyici: 10 ("hangi parça hangisine bağlı?") ve 7.
    - Codex sonuç eleştirisi.
    - iOS build yok; `p139/` dışında yayın yok.

## Codex plan eleştirisinden sonra (`PM_139_plan.md`)
- **3a:** Kapsam ≥ %95'e ek olarak en uzun görünür boşluk ≤ 0,08 hücre.
- **3a/3b:** İlk kare ve çıkışın yanında sürükleme, lastik ezilmesi ve geri sekme de denenir. Halka–duvar kesişimi her durumda 0.
- **Testçi:** 10'da 844 ve 664 için hızlı fiske ve yavaş çekme de. 664'te her ders adımı yerleşim denetiminden geçer; 25'in uygulama kutusu tek satır.
- **Kör izleyici:**
  - 7: kural kendi cümlesiyle; sonuç yazıdan önce görüldü mü?
  - 10: hangi rozet hangisine bağlı?
- **Kısa metinler:** Özne ve işaret kelimesi kalır. Raporda tam metinle yan yana.
- **İlk sekme:** Menü açılışının en uzun karesi ile 0,3 sn ve 2 sn'deki ilk sekme dokunuşu ölçülür.
- **`top`:**
  - `kod X.X ms` yazılır.
  - Karedeki olaylar eklenir (`ilk:sayfaN`, `isinma:sayfaN`).
  - iOS'ta `cpu`, `gpu` ve `render` alanları eklenir.
- **app_version:** Biçim EditMode testiyle sabitlenir. Canlı p139'a `--send` ile koşulur; `plays.app_version = web-p139` okunur.
