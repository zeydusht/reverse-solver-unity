# PM_136 uygulama planı (taslak, 8 Aralık 00:50)

1. **Ölçüm aracı (oyunun içinde, build 1):** `TransitionMeter` (Presentation): her geçiş dokunuşta başlar, geçiş bitince +1 sn kapanır; her karenin `unscaledDeltaTime`'ı, en uzun kare, >20 / >33 ms sayısı. Ağır yerlere (PlayerPrefs.Save, kuyruk Persist, telemetri JSON, Layout/Build, menü sayfaları, resim çözme, GC sayısı) Stopwatch bölümleri: en uzun karede hangi bölümlerin ne kadar sürdüğü kaydedilir. `&perf=1` ile konsola `[gecis] {json}`. Davranış değişmez.
2. **Tarayıcı ölçümü:** `Tools/perf/gecis136.js`: yerel build, 390×844, gerçek GPU, CPU 1× ve 4× (CDP `Emulation.setCPUThrottlingRate`), rAF aralıkları (sayfanın gördüğü kare) + oyunun `[gecis]` satırları. `&test=1` YOK (test bağlantısında Save ve gönderim kapalı, asıl iş gizlenir); Supabase istekleri CDP Fetch ile tarayıcıda yakalanıp 201 cevaplanır (sunucuya hiçbir şey gitmez). Her akış (a–g) taze profille 5 kez, ilk açılış dahil.
3. **Editor Profiler:** `Pm126SlideCosts` kalıbıyla PlayMode testi `Pm136TransitionCosts`: (a) ve (b)/(c) akışlarında kare başı en ağır Profiler örneği. Sonuç `docs/perf/pm136/OLCUM_ONCE.md`.
4. **Düzeltme (ölçüm ne derse):** şüpheliler: bölüm sonunda 4 kuyruğun (plays, moves, attempt_logs, sl_events) her eklemede bütün JSON'u yazıp `PlayerPrefs.Save` çağırması; gönderim cevabında tekrar Persist; menüye dönüşte `Build()` dünyayı silip 4 sayfayı sıfırdan kurması; ilk kullanımda font/shader/ses.
   - Kuyruk: Persist "kirli" işaretlenir, Save geçiş bitince tek kez ve boş karede (`DeferredSave`); arka plana geçişte/kapanışta hemen yazılır (PM_135 testleri).
   - Gönderim (Flush) geçiş sırasında bekler, geçiş bitince başlar; sıra ve içerik aynı.
   - Menü: dönüş anındaki kurulum ölçülüp gerekiyorsa sayfalar ilk karede tek, kalanı sonraki boş karelerde kurulur ya da menü dünyası bölüm sırasında saklanır (ölçüme göre karar).
   - Isıtma: açılışta Türkçe glifler, geçiş shader'ları, ilk sesler.
   - Ayar denetimi: artımlı GC, iOS `targetFrameRate=60`/vSync 0 her sahnede, 30'a düşüren yer yok.
5. **Gizli FPS göstergesi:** Ayarlar'da sürüm yazısına 5 dokunuş aç/kapa (kayıtlı); `&fps=1` aynı gösterge. FPS + son 2 sn en uzun kare (ms).
6. **`perf` olayı:** her geçiş sonunda sl_events `perf_gecis` (akış, en uzun kare, >20, >33, kare sayısı); test/hidden'da gönderilmez.
7. **EK2:** değnek 25: takılan çıkıntının kırmızısı +1 sn, değişen çıkıntılar 1 sn %115 büyüyüp iner. Zincir (c): zincir üstte, zincirsiz parçanın çıkıntısı üstünden geçen halka kısmı yarı saydam + ince; `&zinciralt` kaldırılır; 7/12/30 önce/sonra karesi.
8. **Testler:** EditMode tümü (PM_135 testleri dahil) + yeni testler (ertelenen Save'in kapanışta yazılması, kuyruk sırası). Build 2 → ölçüm sonrası `OLCUM_SONRA.md`; hedef: 1×'te 0 kare >20 ms, 4×'te 0 kare >33 ms.
9. **Kalite ekibi son tur:** 1, 7, 12, 25, 30 + sandık; 390×844 ve 390×664; düz + sabırsız; kör izleyici 7 ve 25; Codex sonuç eleştirisi.
10. **Yayın (§3 temizse):** p136, verify yerel + `--send` + canlı; `live/` uyum kontrolü; `magaza/`; iOS 1.0.0 (13) → TestFlight internal.

## Ölçümden sonra güncelleme (01:30, build 1 önce ölçümü)
- Ölçü: oyunun kare süresi (`unscaledDeltaTime`) ve sayfanın kare çağrı zamanı; WebGL'de motorun saati bir karede geç, sonrakinde erken okunuyor (30 ms + 3 ms, ikisi de zamanında gösterilmiş): bu çift iki kare sayılır (`TransitionMeter136.Fold`, sayfada aynı kural). rAF zaman damgası gecikmeyi gizliyor (49 ms'lik kare rAF'ta 33 görünüyor): yalnız yan bilgi.
- Bulunanlar (1×): menüye dönüşte Koleksiyon sayfası tek karede kuruluyor (+GC) 33–64 ms; ilk menü kurulumu 47 ms (sonra 5 ms); sandık ödülünde 319/243 ms'lik iki kare (Update dışında: kaynak build 2'de); yeni bölümde sonraki tablonun çözülmesi 40–55 ms (dalış bitince); bölüm sonu kaydı/gönderimi 1×'te takılma yapmıyor (commit 3–4 ms).
- Düzeltmeler (build 2): Koleksiyon kartları karede 3 ms'lik dilimlerle; tablo çözme geçiş bitince ve parmak ekranda değilken (en çok 6 sn bekler); eski dünya gizlenip geçişten sonra karede 60 nesne siliniyor; PlayerPrefs yazımı kare sonunda tek, geçiş sürerken geçiş bitince (gizlenince/kapanışta hemen); bölüm sonu gönderimleri geçiş bitince (kuyruk aynı, sıra aynı); 15 sn'lik toplu gönderim geçişte beklemez; ölçüm bölümleri Update'in içine ve LateUpdate'e.
- f (ders bölümü → menü): derste Durdur kapalı (adımlar dokunuşu alıyor); ders sonu b ile aynı yoldan menüye döner. Ölçümde ders sonu ayrı adla (`f_ders_menu`) kaydedilir.

## Build 2 ekleri (01:50)
- Sayfaların önceden kurulumu (Koleksiyon dilimleri dahil) geçiş penceresi kapanana kadar bekler (dokunuştan geçiş bitişi +1 sn); o sürede kaydırma başlarsa komşu sayfa o anda kurulur (boş sayfa görünmez), sekmeye basılırsa sayfa o anda kurulur.
- Web build'de düz `Debug.Log` yığın izi toplamaz (`StackTraceLogType.None`; uyarı, hata, istisna izleri kalır): build'de her günlük satırı birkaç ms'ydi.
- Ölçüm: kazanma ekranının (`win.glow`, `win.chest`, `win.say`), ilk görsel yüklemelerinin (`art.load`, `&perf=1` ile `[art] anahtar ms`) ve dalış hazırlığının (`dive.prep/dio/grid/step`) parçaları; kazanma ve ödül görselleri bunlara göre bölüm sırasında boş karelerde önceden yüklenecek.
- Araç: kazanma/kaybetme akışında sayfa penceresi oyunun kendi penceresine kırpılır (önce-ölçümünde kazandıran hamleler de sayılmıştı); profil klasörü silinene kadar tekrar denenir.
- Gizlenmede, geçiş için bekletilen gönderimler hemen yollanır.

## Build 3 ekleri (build 2 ölçümünden sonra)
- Build 2'de menüye dönüşler sonraki dönüşlerde 17–18 ms; en uzunlar (50–67 ms) oturumun **ilk** menü kurulumunda (bölümde açılan oturum): `WarmMenuOnce136` menüyü açılışta (bölümde başlayan oturumda) ya da hikâye filminin 1.5. saniyesinde gizli kurar.
- İlk kazanma ekranı 30–47 ms (12 görselin ilk yüklenmesi 17–20 ms): bölüm oynanırken, hiçbir şey kıpırdamadan 1.5 sn geçince kazanma ekranının görselleri karede bir tane önceden yükleniyor (`TickWarmWin136`, `&isinma=0` kapatır).
- İlk dokunuştaki ses bağlamı: açılışta kuruluyor (`&sesonce=0` eski davranış, karşılaştırma için).
- "Sonraki" yolu (b_kazan_sonraki / e_sandik_sonraki) ölçülüyor; sabırsız oyuncu oturumu S7 eklendi; kazandıran hamleler ayrı "hamle" sütununda.
