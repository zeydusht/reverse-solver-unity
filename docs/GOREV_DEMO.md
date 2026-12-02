# GÖREV: CV demo modu (`?demo=1`)

Tarih: 2 Aralık 2026. Dal: `demo-cv` (`magaza-1.0`'dan). PM_MESAJ'ı yok; görev Zeyd'in isteği.

## İstek (Zeyd)

Reverse Solver'ın Unity web build'inin CV için bir "demo modu" olsun.

- URL'ye `?demo=1` eklenince demo modu açılsın.
- Akış: açılış → ana menü → Play → level 1 (rehberli tutorial) → kazanma ekranı → Devam → level 2 → level 3.
- Yalnız ilk 3 level oynanabilsin; level 3'ten sonra kapanış kartı: "Thanks for playing! Reverse Solver by Zeyd Tekin" + LinkedIn butonu.
- Demo modunda reklam, mağaza ve satın alma kapalı; coin harcanmaz; telemetride bu oturumlar `demo` etiketiyle ayrı kaydedilir.
- Telefonda ve bilgisayar tarayıcısında açılış sorunsuz olmalı.

## Ne yapıldı (tasarım)

- **Oyun:** mağaza oyunu (sl100, uygulamanın içindeki kopya) ilk 3 bölüme kırpılmış hali (`DemoPlan.Trim`). 1. bölüm mağazadakiyle aynı rehberli ders (eldiven, ok).
- **Açılış:** yükleme ekranı → ana menü. Hikâye filmi yok (sayfa da oynatmaz: `pm88-film.js`), isim sorulmaz (oyuncu adı `DEMO`), "bulmaca oynar mısın" profil sorusu yok. Dil İngilizce (`&lang=tr` ile Türkçe).
- **Kayıt:** her ziyaret sıfırdan başlar; kayıt bellekte tutulur (`DemoHost.FreshStore`). Cihazdaki asıl oyunun kaydı (altın, ilerleme, kohort) ne okunur ne yazılır. Yalnız kurulum kimliği `demo.` önekiyle kalır, aynı cihaz tek oyuncu sayılsın.
- **Reklam / mağaza / altın:** reklam ağı kapalı (`&reklam=sahte` de çalışmaz), ödüllü reklam düğmeleri çıkmaz. Web'de mağaza sayfası yok. Süre bitince ya da bomba patlayınca "altınla devam" teklifi çıkmaz, kayıp ekranı "Tekrar dene" der: altın hiç harcanmaz (kazanınca gelen altın sayılır ama hiçbir yere gitmez).
- **Telemetri:** satırlar her zamanki tablolara `cohort = demo` ile gider (bölüm denemeleri, hamleler, ders olayları). Linkteki `c=`, `test=1`, `kaynak=`, `set=`, `lv=`, `unlock=`, `coin=` vb. demoda yok sayılır (`DemoPlan.Query`).
- **Kapanış kartı:** 3. bölümün kazanma ekranında "Devam" → kart: "Thanks for playing!", Jigo, "Reverse Solver", "by Zeyd Tekin", **LinkedIn** (yeni sekmede açılır; Safari engellemesin diye parmak kalkınca açılır, `DemoLink.jslib`), **Menu**. Menüde Play'e basınca kart yeniden çıkar.
- **LinkedIn adresi:** build'in içinde değil, `demo/index.html`'deki `window.rsDefaults.linkedin` ayarında. Yalnız `https://www.linkedin.com/...` ya da `https://linkedin.com/...` kabul edilir; değilse LinkedIn ana sayfası açılır. Adres değişince build gerekmez, yalnız bu satır değişir.
- **Yayın:** gh-pages `demo/` klasörü (`window.rsDefaults = { demo: "1", linkedin: "https://www.linkedin.com/in/zeydtekin/" }`), yani `…/demo/` linki `?demo=1` gerektirmeden demo açar. Kök `index.html` (Zeyd onayladı, 3 Aralık): `?demo=1` varsa `demo/`'ya, yoksa eskisi gibi `br/`'ye yönlendirir; sayfa yenileme satırı yalnız JavaScript'siz tarayıcılar için (`<noscript>`), betikle yarışmasın.

## Kabul ölçütleri

1. `?demo=1` (ya da `demo/` klasörü) açılınca: film yok, isim kutusu yok, ana menü gelir.
2. Play → 1. bölüm rehberli ders → kazanma ekranı → Devam → 2. bölüm → 3. bölüm.
3. 3. bölümden sonra kapanış kartı: "Thanks for playing!", "Reverse Solver", "by Zeyd Tekin", LinkedIn, Menu. 4. bölüm hiçbir yoldan açılmaz.
4. Reklam, ödüllü reklam düğmesi, "altınla devam" teklifi görünmez; altın harcanmaz.
5. Telemetri satırları `cohort = demo`; asıl oyunun kaydı ve kohortu değişmez; `test=1` demoda test oyunu açmaz.
6. EditMode testleri yeşil (`DemoTests` dahil).
7. Başsız Chrome'da iki koşu, açılıştan kapanış kartına kadar ekran görüntüsü: telefon (390×844, 3x, dokunma) ve masaüstü (1280×800). Supabase istekleri engellenir, `cohort = demo` satırı yakalanır.
8. Demo gh-pages'te `demo/` altında yayında; diğer klasörlere dokunulmaz.

## Dosyalar

- `Assets/_Game/Core/Session/DemoPlan.cs` — kurallar (saf C#).
- `Assets/_Game/Presentation/DemoHost.cs` — demo sayfası ve bellekteki kayıt.
- `Assets/_Game/Presentation/GameRoot.Demo.cs` — giriş ve kapanış kartı; `GameRoot.cs` / `GameRoot.Live81.cs` içinde küçük bağlantılar.
- `Assets/_Game/Platform/Web/DemoLink.jslib` — LinkedIn'i parmak kalkınca açan köprü.
- `Assets/WebGLTemplates/ReverseSolver/TemplateData/pm88-film.js` — demoda film yok.
- `Assets/_Game/Tests/EditMode/DemoTests.cs` — testler.
- `Tools/demo_shots.js` — başsız Chrome koşusu (telefon + masaüstü), ekran görüntüleri `docs/qa/demo/`.

## Sonuç (3 Aralık 2026)

- EditMode: 931 test, 929 geçti, 0 kaldı, 2 atlandı (`DemoTests` 12/12).
- Web build (Brotli, etiket `demo-cv`), sonuç Success.
- Başsız Chrome, gerçek GPU, Supabase engelli:
  - **Telefon** (390×844, 3x, dokunma), `demo/` klasörü (sorgusuz, `rsDefaults`): 14/14. Menü 3,9 sn'de açıldı.
  - **Masaüstü** (1280×800, fare), `br/?demo=1` (sorgu yolu): 14/14. Menü 14,6 sn'de açıldı (iki koşu aynı anda çalıştı).
  - İki koşuda da şunlar doğrulandı: film ve isim kutusu yok → menü ("DEMO", 500 altın) → Level 1 rehberli ders (giriş balonu, 6 aşağı, 8 sağa duvara, 8 aşağı) → kazanma → Next → Level 2 → Level 3 (kilit dersi) → "Next Level" → kapanış kartı → LinkedIn yeni sekmede açıldı → Menu → Play yine kapanış kartı (4. bölüm açılmıyor). Sayfada istisna yok.
  - Telemetri: engellenen bütün istekler (`plays`, `moves`, `tutorial_events`) yalnız `cohort = demo`, oyuncu `DEMO`; S41, S42, S43 `win` satırları yakalandı. Oyun günlüğü: `set 3 levels, config embedded, ads none, cohort demo`.
- **Yayın:** gh-pages `e5b27a0c` (`demo/`), `5b899f47` (kök yönlendirme + LinkedIn adresi). Canlı `…/demo/` telefon koşusu 14/14 (menü 11,3 sn); canlı kök `…/?demo=1` telefon koşusu 14/14 (menü 8,8 sn), LinkedIn butonu yeni sekmede `linkedin.com/in/zeydtekin` açtı. Canlı yönlendirme: `/` → `br/`, `?timing=0` → `br/?timing=0`, `?demo=1` (başka parametrelerle de) → `demo/`, `?demo=10` → `br/`. Supabase engelli.
- Ekran görüntüleri: `docs/qa/demo/` (`phone_*.jpg`, `desktop_*.jpg`), koşu özetleri `kosu_telefon.txt`, `kosu_masaustu.txt`.
- Doğrulanmadı: gerçek iPhone Safari (bu yalnız başsız Chrome'un telefon taklidi).

### Bilinen küçük not

- Telemetri satırlarında `platform` başsız Chrome'da `desktop` görünüyor (telefon taklidi kullanıcı ajanını değiştirmiyor); gerçek telefonda `mobile-web` olur.
