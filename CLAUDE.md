# Reverse Solver (Unity)

Web bulmaca oyunu Reverse Solver'ın Unity 6.6 (URP 2D) sürümü. Hedef: iPhone Safari'de dikey oynanan Web build, GitHub Pages'te yayın. Web sürümü referans olarak `../web-reference` klasöründe (Unity projesinin dışında; Assets'e kopyalanmaz).

## Çalışma akışı

- **Ürün kararlarının tek kaynağı `docs/PRODUCT.md`.** Hedefler, başarı ölçütleri, karar kaydı, ölçümler ve açık işler orada. Ona aykırı iş yapma; bir iş bir kararla çelişiyorsa önce PM'e sor.
- **`product-manager` subagent'ını çağır** ve raporunu ona ver:
  - bir milestone ya da önemli bir iş bittiğinde,
  - ürün kararı gereken bir soru çıktığında (kapsam, öncelik, görsel yön, hedef değerler),
  - Zeyd bir ölçüm veya test sonucu getirdiğinde.
  Rapor somut olsun: ne yapıldı, ölçülen sayılar, neyin doğrulandığı ve neyin doğrulanmadığı.
- **Ürün sorularını Zeyd'e sormadan önce PM'e sor.** Zeyd'e sadece PM'in Zeyd'e bıraktığı kararları sor. Teknik uygulama kararları mühendisliğindir (ana Claude).
- **Her mesajın sonunda** son PM çıktısındaki **"Zeyd'in yapacakları"** ve **"Açık işler"** bölümlerini göster.
- PM yalnızca `docs/PRODUCT.md`'yi düzenler; kod ve ayar değişiklikleri ana Claude'dadır.

## Mimari

Bağımlılık tek yönlü: **Core ← Presentation ← Platform**.

| Assembly | Klasör | Not |
|---|---|---|
| `ReverseSolver.Core` | `Assets/_Game/Core` | Saf C#, `noEngineReferences: true`. Oyun kuralları, seviye modeli, oturum, telemetri modeli. Unity API'si, `UnityEngine.Random` ya da motor saati kullanılmaz; zaman ve rastgelelik dışarıdan verilir. Editörde ekransız çözücü ve Monte Carlo bunun üzerinde çalışır. |
| `ReverseSolver.Presentation` | `Assets/_Game/Presentation` | Görsel katman ve girdi (Input System, uGUI + TextMeshPro). Oyun durumunu yalnızca Core'un olaylarıyla izler, doğrudan değiştirmez. |
| `ReverseSolver.Platform` | `Assets/_Game/Platform` | Web'e özgü: Supabase gönderimi, PlayerPrefs, jslib köprüleri. |
| `ReverseSolver.Editor` | `Assets/_Game/Editor` | Build ve editör araçları. |
| `ReverseSolver.Editing` | `Assets/_Game/Editing` | Seviye editörünün modeli (`LevelDraft`, `DesignStore`, `DesignCheck`). Saf C#, yalnızca editörde derlenir; Core `link.xml` ile tamamen korunduğu için bu kod Core'a konmaz (build'e girerdi). |
| `ReverseSolver.LevelEditor` | `Assets/_Game/LevelEditor` | Seviye editörü (menü **Reverse Solver → Seviye Editörü**, `docs/LEVEL_EDITOR.md`). Yalnızca editör. Play modunda Game sahnesinde çalışır: GameRoot kapatılır, tahta oyunun `BoardView`'iyle çizilir; "Oyna" `PlayOverride` ile gerçek oyunu açar. Editör assembly'sindeki MonoBehaviour sahneye eklenemediği için görünüm `Presentation/Dev/EditorHook`'a (`#if UNITY_EDITOR`) bağlanır. |
| `ReverseSolver.Core.Tests` | `Assets/_Game/Tests/EditMode` | EditMode testleri. `CoreIsolationTests` Core'un Unity'ye bağlanmadığını korur. |

- Seviye verisi `Assets/_Game/Levels/levels.json` (`format` 1). Her seviyede kalıcı `id` (yeniden kullanılmaz, sıra değişince değişmez) ve `version` var; oynanışı etkileyen her değişiklikte `version` artar. Engel sayıları `LevelStats` ile seviyeden hesaplanır, dosyada tutulmaz.
- Tasarımlar `Assets/_Game/Levels/designs.json` (D01, D02 …; `nextId` ile silinen id tekrar verilmez). Web build'ine girer ama yalnızca `?debug=1&set=designs[&lv=D01]` ile açılır.
- Proje "Enter Play Mode Options"ta domain reload kapalı: statik alanlar Play oturumları arasında kalır, Play bitince elle sıfırlanmalı (bkz. `LevelEditorLauncher`).
- Kural motoru (`TravelRule`, `GreedySolver`) web oyununun kodunun birebir portu. Değiştirirsen `Tools/make_travel_golden.js` ile web kodundan üretilen altın değer testleri (`Golden/travel_golden.json`) bunu yakalar; web kuralı bilinçli olarak değişmedikçe altın dosyayı yeniden üretme.

## Araçlar (`Tools/`, Unity dışında)

- `python Tools/extract_levels.py` — `../web-reference/index.html`'deki seviyeleri `levels.json`'a çıkarır. Yalnızca seviyeler hâlâ web'deki haliyken anlamlı; yeniden tasarım başladıktan sonra `levels.json` doğrudan düzenlenir.
- `node Tools/make_travel_golden.js` — web kural kodunu Node'da çalıştırıp altın değerleri üretir.
- `Tools/web_harness.js` — web oyununun tüm betiğini sahte DOM ile Node'da çalıştırır (oturum kuralları, booster'lar, saat); `Math.random` tohumlu Mulberry32'dir (C# `Mulberry32` ile aynı). Web davranışı hakkında bir soru varsa tahmin etmek yerine bununla ölç.
- `node Tools/make_session_golden.js` — GameSession altın senaryolarını (`Golden/session_golden.json`) ve web build'indeki açılış kontrolünün kompakt kopyasını (`Platform/BootCheck/`) üretir.
- `node Tools/verify_build.js <build adresi>` ya da `--local Builds/publish/br` — telefonsuz build doğrulaması (açılış 40/40, K1 12 kenar çekişi, PC FPS, D01 kartı 375×667); gerçek GPU'lu başsız Chrome'u kendisi açar. Bayraksız Supabase'e yazmaz; `--send --player TEST_…` ile A6b ve M5 kontrollerini de yapar (canlı tabloya satır yazar).
- `SmartPlayer` (Core) — çivilere uyan, bombaya en kısa yoldan giden oynayıcı; README garantisinin (40/40, bomba/donma/supap 0) kontrolü ve Faz 2 çözücüsünün temeli.
- Managed stripping High: `Assets/_Game/link.xml` Core ve Platform'u tamamen korur. EditMode testleri stripping'siz çalışır, stripping hatasını ancak web build yakalar.

## Build

- Unity menüsü **Reverse Solver → Build WebGL** → `Builds/WebGL` (Brotli, sevk edilen) ve **Build WebGL (gzip backup)** → `Builds/WebGL-gz` (git dışında). Web ayarlarını `WebBuild.ApplySettings` uygular: Brotli + decompression fallback (GitHub Pages `Content-Encoding` göndermez), özel şablon `Assets/WebGLTemplates/ReverseSolver`, High stripping, IL2CPP Optimize Size, wasm DiskSizeLTO.
- Her build boyutları `Builds/size-log.csv`'ye ekler ve `Builds/WebGL-report.txt`'ye wasm/data dökümünü yazar. Boyut değişikliklerini bununla ölç.
- Sayfa arka planı build sırasında `Game` sahnesindeki kameranın rengine eşitlenir (iOS ana ekran modundaki alt şerit için).
- Bu makinede tam IL2CPP build'i ~5–10 dakika sürer; yalnızca data değişen build'ler saniyeler sürer.
- Build'i telefonsuz doğrulamak için: `Builds/WebGL`'i `127.0.0.1`'de yayınla, Chrome'u `--headless=new --remote-debugging-port=9222 --use-angle=swiftshader --enable-unsafe-swiftshader` ve geçici `--user-data-dir` ile aç, sayfanın süre panelini CDP üzerinden oku. (`--virtual-time-budget`/`--dump-dom` işe yaramaz: indirmeler bitmeden döner.) iPhone Safari doğrulamasının yerini tutmaz. Swiftshader ~3 FPS verir; bir bölümü sürükleyerek kazanmak ya da FPS ölçmek için ayrı portta `--use-angle=d3d11 --enable-gpu --ignore-gpu-blocklist` ile aç (gerçek GPU, 60 FPS).
- **gh-pages'e `Builds/publish/br` ve `Builds/publish/gz`'den yayınla**, `Builds/WebGL*`'den değil: Unity'nin artımlı build'i sonraki build başka klasöre gidince öncekinin `Build/` dosyalarını siliyor; `WebBuild` her başarılı build'i `Builds/publish`'e kopyalıyor.
- Gerçek editör günlüğü `Logs/Editor.log` (proje içinde); `%LOCALAPPDATA%` altındaki Editor.log bu kurulumda güncellenmiyor.
- **Yayın sırası (PM 2026-10-13):** Unity'de tüm EditMode testleri yeşil → build → `verify_build.js --local Builds/publish/br` (4/4) → `--send --player TEST_…` ile A6b ve M5 → gh-pages → canlı adreste bayraksız koşu (4/4). Yerel koşulardan biri KALDI ise yayın yok, PM'e git.
- Yayın: `gh-pages` dalı. `/br/` Brotli (varsayılan), `/gz/` gzip (yedek); kök `index.html` `/br/`'ye yönlendirir (playtest linki). Her yeni build ikisine de konur. Büyük push'ta `git -c http.postBuffer=524288000 push` gerekir.
- **Kalıcı paylaşım linki `oyna/` (PM_142):** iOS uygulamasının web hali (kohort `sl1w`, bayrak yok, film yok, telefonun dili). PM'in onayladığı her sürümde `node Tools/oyna_yayin.js --surum pNNN` → `Builds/publish/oyna` → gh-pages `oyna/`. Kontrol `node Tools/verify_build.js --local Builds/publish/oyna --only oyna` (yayından sonra canlı adresle). Kök, `br/`, `demo/` (CV, `?demo=1`), `live/`, `magaza/` bununla değişmez.

## Kurallar

- **Komut çıktısını kısa tut (token):** build, test, fabrika ve doğrulama komutlarında yalnızca özet satırlarını ve hataları ekrana al; uzun günlük dosyaya gider. Unity batchmode için `bash Tools/unity_batch.sh tests [filtre]` ya da `bash Tools/unity_batch.sh method <Sınıf.Metot> [argümanlar]` (tam günlük `Logs/batch/`, ekranda sayılar, başarısız testler, `error CS`, istisnalar ve `[etiket]` satırları). Diğer uzun komutlarda `> <dosya> 2>&1; tail -n 20 <dosya>` ya da `grep` ile özet. Günlüğün tamamını okumak gerekirse önce `grep`, sonra yalnızca ilgili satır aralığı.
- **Belgeleri bölüm bölüm oku:** `docs/PRODUCT.md` ve uzun belgelerde önce `grep -n '^##'` ile başlığı bul, yalnızca o bölümü oku. Kapanmış milestone'lar, 2026-10-14 öncesi kararlar, ölçümler ve eski gece raporları `docs/arsiv/` altında; yalnızca gerekirse aç. `OVERNIGHT.md`'de yalnızca son gecenin raporu durur, yenisi yazılınca eskisi `docs/arsiv/OVERNIGHT_ARSIV.md`'nin başına taşınır.
- Supabase'in yalnızca publishable/anon anahtarı repoya girebilir; `service_role` ya da başka gizli anahtar asla. Push'tan önce kontrol et.
- Commit mesajları İngilizce.

## Çalışma kuralları (14 Kasım'dan beri, Zeyd Max planda)
- **Kodu ve ağır işleri kendin yap.** `codex exec`'i yalnız görsel üretimi ve eleştirmen (`Tools/ekip/elestir.ps1`) için kullan: her zaman `< /dev/null` ile ve `timeout 1800` altında çalıştır, çıktı kısa olsun.

## Kalite ekibi (PM_130 + PM_131, her görevde; ayrıntı `docs/ekip/AKIS.md`)
1. PM dosyasını oku, 10–20 satırlık uygulama planı yaz: `docs/tartisma/PM_N_plan_taslak.md`.
2. **Plan eleştirisi:** `powershell -NoProfile -ExecutionPolicy Bypass -File Tools/ekip/elestir.ps1 -Gorev PM_MESAJ_N -Tur plan -Plan <taslak>` (Codex, salt okunur). Her maddeye aynı dosyada `KABUL (ne yapıldı)` ya da `RET (neden)`; sessiz geçilen madde olmaz. Planı güncelle.
3. Yapım + kendi testlerin.
4. **Yeni oyuncu testi:** `node Tools/ekip/yeni_oyuncu.js` (4 tarz: hızlı fiske, düz itiş, yavaş çekme, sabırsız) + **dokunma testi** (her rehberli adımda parçanın ortasına basıp iter; üstteki ders öğesi dokunmayı yutarsa KRİTİK) + **yerleşim denetimi** (kutu, mini sahne, Harika, el, görev kutusu; aydınlık parça, şerit, yol, zincir, rozet, booster çubuğu, HUD, ekran kenarıyla kesişme **0 px**) + **font testi** (eksik/yedek glif KRİTİK) + kör izleyici (`.claude/agents/yeni-oyuncu.md`, her ders bölümü için ayrı; yalnız 2x kareler, dokunma kaydı ve tek cümlelik amaç, PM dosyası yok). Kuralı kendi cümlesiyle söyleyemediği ders **kaldı**.
5. **Sonuç eleştirisi:** `elestir.ps1 -Tur sonuc -Kareler <klasör> -Ek <ölçümler>`; her ders adımı Toon Blast karesiyle yan yana (`docs/qa/pm127/toonblast/`), adım başına tek satır.
6. KRİTİK ve ÖNEMLİ maddeleri düzelt, 4–5'i tekrarla. **KRİTİK/ÖNEMLİ kalmadan teslim yok**; tur sınırı **5**, 5. turda kalan varsa durum "BİTMEDİ" ve nedeni. "Kalan" listesiyle teslim yok.
7. **PM bakışı:** `dersler.png` hazır olunca `docs/art/pmN/ONIZLEME_HAZIR.md` yaz ve **dur**; yayın PM onayından sonra (onay Zeyd'in yapıştırdığı mesajla gelir).
8. **Rapor:** "Ekip ne buldu?" (madde → sonuç tablosu, kör izleyicinin 4 cevabı), "PM'e sorular" (kapsamı ya da Zeyd'in kararını değiştiren öneriler buraya, uygulanmaz), Codex çağrı sayısı ve süresi (`docs/tartisma/codex_cagrilar.csv`).
- **Tamamlandı tanımı `docs/ZEYDIN_GOZU.md`.** Her yeni Zeyd geri bildirimi oraya bir satır olarak eklenir.
- Atlanabilir yalnız belge, veri sorgusu ya da tek satırlık düzeltme görevlerinde; raporda "ekip atlandı: neden".
- Bu kural için alt ajan (kör izleyici) açmak serbesttir; "Subagent açma" kuralı onu kapsamaz.
- Görevler PM'den gelir: `docs/PM_MESAJ_NN.md`. Önce `docs/PROJE_DURUMU.md`'ye bak, bütün projeyi tarama.
- Dal değiştirmeden önce `docs/`'u commit et (dal değişimi docs'u geri almasın).
- `Library/`, `Logs/`, `Builds/`, `*.csproj` dosyalarını okuma/tarama. Subagent açma.
- Kullanıcı yazılımcı değil: bug'ı davranışla anlatır ("şuna tıklıyorum gitmiyor"), dosyayı sen bul. Cevaplar kısa ve Türkçe.

## İş bitince son mesaj (ZORUNLU biçim)
Bir iş bitince BACKLOG.md'yi ve PROJE_DURUMU'nu güncelle, sonra Zeyd'e **kısa** özet yaz. Uzun rapor dosyada kalsın, mesaja koyma:

```
✅ PM_NN bitti
Sorun → yaptığım:
- <Zeyd'in dediği / PM'in dediği sorun, tek satır> → <ne yaptım, tek satır>
- …
Senin bakman gereken: <link ya da seçim, yoksa "yok">
Açık kalan: <en çok 3 madde, yoksa "yok">
Şimdi /clear yaz.
```
Madde başına bir satır, en çok 8 madde. Teknik ayrıntı (commit, test sayısı, dosya yolu) yazma; yalnız "testler geçti" de.
