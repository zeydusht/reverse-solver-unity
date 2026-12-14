# PM_142 uygulama planı (taslak)

**Sorunun sebebi (koddan ve Supabase'den doğrulandı):**
- iOS'ta `NativeHost.Query` yalnız `c` için `sl1` döndürür. Web bunu linkten okur.
- Bayraksız p140'ta kohort boş kalır, bu yüzden şunlar olmaz: canlı set (sl100), rehberli dersler (`P21Line`), `sl_events` (`Cohort == "sl1"`), filmi kapatma (`ShowStory=false`, `PlayIntro`'nun anında "done" demesi).
- Sonuç: oyun bölüm 1 = S41 (redesign seti) ile, filmle açılır. Zeyd'in satırı: cohort `null`, S41, platform `mobile-web`.

1. **`/oyna/` modu = NativeHost'un web karşılığı.**
   - Sayfa `window.rsApp = {mode:'oyna', surum:'p142'}` taşır; yayın betiği `br/index.html`'e ekler.
   - jslib'e `RS_App()`, `RS_DeviceLang()` ve `RS_TestQuery(name)` eklenir. `RS_TestQuery` yalnız `window.rsTest`'i okur, linki asla okumaz.
2. **`WebHost` oyna modunda:**
   - `Query("c")` = `sl1w`. Diğer adlar null; yalnız test aracının CDP ile koyduğu `window.rsTest` okunur. Böylece `test`, `debug`, `lv`, `unlock`, `muzik`, `set`, `intro`, `lang` kapalı.
   - `PlayIntro` anında "done" der. `MenuSettings.ShowStory = false`.
   - `rs_lang` kaydı yoksa telefonun dili (`navigator.language`: tr* → TR, diğerleri EN).
3. **Presentation'da `WebStore142`** (Platform onu açar):
   - `AdKeys.CurrentBuild` = "store" (8 dokunuşluk test menüsü kapalı); `AdKeys.OwnLevels` = true (uygulamanın kendi `Live/levels`'ı).
   - `Start`'ta `live/` iOS gibi açılır: `Live.Open` (bellek, 8 sn).
   - `AppVersion` = `web-oyna-p142`; sürüm yazısı "web p142".
4. **Core:**
   - `TelemetryMeta.SoftLaunch(c)` = `sl1` ya da `sl1w`; `P21Line` `sl1w`'yi de kapsar.
   - GameRoot'taki iki `Cohort == "sl1"` (`SlTelemetry.Start` ve `continue_type`) `SoftLaunch`'a geçer.
   - Görünümler `cohort='sl1'` ile süzdüğü için iOS verisi ayrı kalır; migration yok. `v_attempts`/`v_activity`/`v_abandoned` `cohort` sütunuyla ayrılır.
5. **Şablon:**
   - `pm88-film.js` oyna'da hiç başlamaz.
   - Sayfa dili oyna'da `?lang`'ı yok sayar; dil önce `localStorage`'dan, o da yoksa telefonun dilinden gelir. Oyun dili değiştirince sayfa güncellenir (`RS_SetLang`).
6. **Reklam:** web'de reklam ağı yok, `Ads.CanOffer` false. +30 sn, 2× altın, Hediye ve ▶ düğmeleri çıkmaz.
   - Doğrulama: süre bitti, kazanma, menü ve boş güçlendirici ekranlarında düğme yok; boş güçlendiriciye dokunmak ölü kalmaz.
7. **Yayın betiği `Tools/oyna_yayin.js`:** `Builds/publish/br` → `Builds/publish/oyna` (işaret eklenmiş `index.html`).
8. **Testler:** EditMode'a `SoftLaunch`, `P21Line(sl1w)`, oyna `AppVersion` testleri. Bütün EditMode testleri yeşil.
9. **Build ve yerel doğrulama:**
   - WebGL build → `verify_build --local Builds/publish/br` 4/4 → `--send --player TEST_…` ile A6b ve M5.
   - Yeni `--only oyna` kontrolü, temiz profil, 390×664 ve 390×844, iPhone UA: film yok; isim kapısı; bölüm 1 rehberli ders (`[qa]`); kohort `sl1w`; linkteki bayraklar etkisiz.
   - Aynı kontrol eski kayıtla da koşar: bölüm 1 kazanıldıktan sonra yeniden açılınca menü bozulmadan gelir.
10. **Düz testçi:** `yeni_oyuncu.js --tarz duz`, bölüm 1–3, `/oyna/` üzerinde, 664 ve 844. `--path oyna/` için `window.rsTest` ile `qa` ve `lv` verilir.
11. **Ekranlar (`docs/art/pm142/ios_web_karsilastirma.png`), 390×844:**
    - 6 ekran yan yana: koridor/menü, Koleksiyon, Jiggles, Başarılar, bölüm içi, kazanma.
    - Sütunlar: p140 (Zeyd'in gördüğü) ve `/oyna/` (iOS yolu).
    - iOS 15 karesini ben çekemiyorum (iPhone yok). Kodda platforma bağlı farklar raporda tek tek sayılır; Zeyd'den TF15'in 6 karesi istenir.
12. **Koyu üst bant:** Jiggles'ın üst dilimi sahne resminden (`t20-scene-jiggles.jpg`) kesilir; resim gelene kadar koyu yedek renk (#302D26) görünür.
    - Build'de bekleyip bakılacak: resim gelince bant düzeliyorsa yükleme sırası sorunu (kod, web'e özgü olabilir) ve düzeltilir. Hep koyuysa tasarım/sanat (PM_134 B).
13. **Codex:** sonuç eleştirisi (1 tur). KRİTİK/ÖNEMLİ kalırsa dur.
    - Kör izleyici atlanır: dersler değişmedi, aynı kod (PM_140 kareleri). Raporda neden yazılır.
14. **Yayın:** `gh-pages`'e yalnız `oyna/` eklenir; kök, `br/`, `live/`, `magaza/` değişmez. İzin penceresi çıkarsa karar Zeyd'in.
    - Sonra canlı `/oyna/`'da `verify --only oyna` ve kökte `?demo=1` 3 bölüm kontrolü.
