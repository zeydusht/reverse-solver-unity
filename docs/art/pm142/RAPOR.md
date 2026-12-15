# PM_142 raporu: web'de iOS 15'in aynısı + kalıcı link `/oyna/`

**Link:** https://zeydusht.github.io/reverse-solver-unity/oyna/ (sürüm p142, gh-pages `f4d3f90a`, yalnız `oyna/` eklendi)

## §0 Sebep (tek cümle)
iOS kohortu `sl1` olarak sabit yazıyor; bayraksız web linkinde kohort boş kaldı, bu yüzden web uygulamanın yolunu atladı (uygulama bölüm seti, rehberli bölüm 1, dersler, `sl_events`, filmsiz açılış) ve sayfa filminden sonra yeniden tasarım setini oynattı. Zeyd'in 12 Aralık satırları da kohortu boş, S41'i rehbersiz gösteriyor.

## §1 Web = iOS 15

### Yapılan
- **`/oyna/` kipi:** `Tools/oyna_yayin.js --surum p142` sayfaya `window.rsApp = {mode:'oyna'}` koyar ve `intro/` klasörünü almaz. WebHost bu kipte:
  - kohortu `sl1w` yazar (iOS'un yolu, ayrı etiket);
  - linkten hiçbir bayrak okumaz; araçlar yalnız sayfa açılmadan konan `window.rsTest`'i kullanır;
  - filmi oynatmaz (`ShowStory=false`, sayfanın film betiği de çalışmaz);
  - dili telefondan alır;
  - uygulama bölüm setini ve `live/` ayarlarını kullanır;
  - gizli 8 dokunuş menüsünü kapatır (build "store").
- **Sayfa bayrakları:** ilk yerel koşuda bayraklı linkte debug süre paneli çıktı; sayfa kendi `?debug=1`'ini okuyordu. Sayfanın bütün bayrakları (debug, set, limiter, sestest) artık `window.rsQuery`'den okunuyor; oyna'da bu boş.
- **Reklam:** web'de reklam ağı yok, `Ads.CanOffer` false. +30 sn, 2× altın, Hediye ve boş güçlendirici ▶ hiç kurulmuyor; çalışmayan düğme yok.
- **Ders, süre, ipucu, menü, ses, metin:** iOS 15 ile aynı kod ve aynı `live/` ayarı; dokunulmadı.
- **Yükleme ekranı dili:** `?lang=` düzenli ifadelerindeki iki bozuk karakter (0x08) düzeltildi. Oyna'da yükleme yazısı telefonun dilinde.

### Web ↔ iOS 15 farkları

| Yol | iOS 15 | /oyna/ | Durum |
|---|---|---|---|
| Kohort | sl1 | sl1w | aynı yol, veri ayrı (istenen) |
| Link ve sayfa bayrakları | yok | okunmuyor | eşit |
| Film | yok | yok | **düzeldi** |
| Bölüm 1 | rehberli | rehberli | **düzeldi** |
| Bölüm seti, ayarlar | uygulama seti, `live/` | aynı | **düzeldi** (p140: yeniden tasarım seti) |
| Dil | telefonun dili | tarayıcının dili | eşit |
| Gizli menü | kapalı | kapalı | eşit |
| Reklam düğmeleri | AdMob | hiç çıkmıyor | PM_142'nin izin verdiği yol |
| İsim girişi | sistem klavyesi | sayfanın kutusu | görünüş farkı (aynı akış) |
| Titreşim | var | yok | Safari sınırı |
| Ses | hemen | ilk dokunuştan sonra | tarayıcı kuralı |
| Sürüm yazısı / telemetri | 1.0.0 (15), ios | web p142, mobile-web, web-oyna-p142 | bilinçli |

Düzeltilebilen bütün farklar düzeldi. Kalanlar tarayıcı sınırı ya da bilinçli.

### Ekran karşılaştırması
`docs/art/pm142/ios_web_karsilastirma.png`: 6 ekran (menü, Koleksiyon, Jiggles, Başarılar, bölüm içi, kazanma), 390×844, iki web sütunu bölüm 1'den sonraki aynı anda.
- Menü ekranları aynı.
- Fark yalnız bölüm sayısında (p140 1/40 ↔ oyna 1/100) ve bölüm 1'deki rehberde.
- **iOS sütunu boş:** burada iPhone ve Mac yok. Zeyd'in TestFlight 15'ten 6 ekran görüntüsü gerekiyor.

### Koyu üst bant: **kod hatası**, sanat değil (düzeldi)
- **Ne oluyordu:** `MenuUi.SceneRegion` sahne resminin üst dilimini `rect.height*(1-to/H)` ile kesiyordu. Ekran boyu ve üst kenarın yaklaşık %10'unda yuvarlama dilimi resmin dışına (1844 px'in üstüne) taşırıyordu. `Sprite.Create` hata verince yerinde yedek düz renk kalıyordu: Jiggles #302D26, Zeyd'in karesindeki renk birebir; Başarılar #381B15.
- **Nerede:** Jiggles, Koleksiyon, Başarılar ve bölüm haritası, belli boylarda. Safari'nin çubuklu görünümü (Zeyd'in 13 Pro'sunda ~664 pt) bunlardan biri.
- **Düzeltme:** `SliceCrop`, kenarlar yuvarlanıp resmin içine sıkıştırılıyor.
- **Test:** `TheMenuSlicesStayInsideTheScenePicture` (500–1000 boy × 0–60 üst kenar; eski formülün taştığı durumlar dahil).
- **Ölçüm:** 844 ve 664'te dört sekmenin üst bandında yedek renk 0–1 piksel. 676'da resim 8 sn geç gelince önce düz sahne rengi (tasarlanmış bekleme hali), resim gelince tam.
- **iOS:** aynı kod, bazı ekran boylarında iOS'ta da çıkabilirdi. Düzeltme bir sonraki iOS build'ine girer (bu görevde iOS build yok).

## §2 Kalıcı link ve veri
- **Klasör:** gh-pages `oyna/` (46,4 MB, Brotli). Kök, `br/`, `demo/`, `live/`, `magaza/` değişmedi; commit yalnız `oyna/` altında 38 dosya.
- **Sonraki sürümler:** `node Tools/oyna_yayin.js --surum pNNN` → `oyna/` (CLAUDE.md'ye yazıldı).
- **Veri ayrımı:** iki bölüm oynanıp yazımlar sunucuya gitmeden yakalandı (`yeni_oyuncu.js --yakala`). Yakalanan yazımlar:
  - sl_events 2
  - plays 2
  - attempt_logs 2
  - moves 6
  - tutorial_events 3

  Hepsinde kohort `sl1w`, app_version `web-oyna-p142`, platform `mobile-web`, client `unity-web`. p140'ta hiç olmayan `sl_events` artık geliyor.
- **Görünümler** (repodaki SQL'e göre: `docs/sql/019`, `022`, `024`):
  - `v_level_facts`, `v_sl_attempts`, `v_sl_events` ve onlardan okuyan `v_sl_*` `cohort='sl1'` süzüyor; web kendiliğinden dışarıda kalıyor.
  - `v_attempts`, `v_abandoned`, `v_activity`'de `cohort` ve `platform` sütunu var; iOS'u web'den bunlarla ayırmak mümkün (`where cohort='sl1'` ya da `'sl1w'`).
  - Hiçbir görünüm değişmedi, **migration yok**.
  - `excluded_players` / `excluded_devices` süzgeci `v_sl_events`, `v_level_facts`, `v_attempts` ve `v_activity`'de kohorttan bağımsız; web satırlarına da uygulanıyor.
  - Canlı veritabanında görünüm sayımı Supabase bağlantısının yeniden yetkilendirilmesini bekliyor (Claude'un `/mcp`'si).

## §3 Kontroller

| Kontrol | Sonuç |
|---|---|
| EditMode testleri | 1015 geçti, 0 kaldı (2 atlandı) |
| `verify_build --local Builds/publish/br` | 4/4 (açılış 40/40, K1 12/12, FPS 59,9, kart) |
| `--send --player TEST_P142` (A6b, M5) | 7/7 |
| Yerel `/oyna/`, temiz tarayıcı, 664 tr-TR ve 844 en-US, bayraklarla dolu link | 2/2: film yok, isim → bölüm 1 S41 rehberli, sl1w, web-oyna-p142, dil telefonunki, debug paneli yok, hata 0 |
| Eski kayıt (aynı adreste önce p140 oynandı, sonra p142 oyna) | geçti: açıldı, dalış → bölüm 1, sl1w, hata 0 |
| Düz testçi, akış kipi (oyunun kendi açtığı bölüm), 844 | S41 30,6 sn (5 ders adımı), S42 23,5 sn, L130K 35,4 sn (kilit dersi 6 adım); menüye dokunuş 0 |
| Düz testçi, 664 | S41 30,5 sn, S42 23,5 sn, L130K 35,2 sn; menüye dokunuş 0 |
| Dokunma, yerleşim, font, tempo | 0 / 0 / 0; yeni metin ≤ 0,3 sn |
| Menü bandı (844, 664, 676 + resim 8 sn geç) | dört sekmede de dolu |
| **Canlı** `verify_build …/oyna --only oyna` | 2/2 (664 TR, 844 EN), hata 0 |
| **Canlı** bir bölüm gönderildi (TEST_O142) | `plays` satırı geldi: S41, sl1w, web-oyna-p142, mobile-web, unity-web |
| **Canlı** kökte `?demo=1` | `demo/`'ya gidiyor: 3 bölüm, kohort demo (değişmedi) |
| gh-pages değişikliği | yalnız `oyna/` (kök, br, demo, live, magaza: 0 dosya) |

Kareler `docs/qa/ekip/PM_142/`'de:
- `oyna_844`, `oyna_664`, `oyna_844_b1`: akış koşuları;
- `oyna_verify`: yerel doğrulama;
- `canli`, `canli_oyuncu`: canlı koşular;
- `p140`: Zeyd'in gördüğü sürüm;
- `oyna_676_gec`: resmin geç geldiği koşu.

## Ekip ne buldu?

| Madde | Sonuç |
|---|---|
| Codex plan eleştirisi (10 madde) | hepsi cevaplandı (`docs/tartisma/PM_142_plan.md`) |
| Codex sonuç eleştirisi (10 madde) | 2 KABUL, 8 RET (`docs/tartisma/PM_142_sonuc1.md`) |
| 1 KRİTİK: 664'te el kutuya biniyor | RET: kutunun kendi "dokun" işareti (PM_130/138), iOS'ta aynı |
| 2 KRİTİK: iOS sütunu boş, web sütunları farklı anda | KABUL (kısmen): web sütunları aynı ana alındı; **iOS kareleri Zeyd'de** |
| 3 ÖNEMLİ: Jiggles ödül kartı 664'te kesik | RET: ekran kaydırılıyor; kısa ekrana sığdırmak PM'e soru |
| 4, 5, 6, 9, 10: ders içeriği | RET: dersler iOS 15'le aynı kalmalı, PM_142'de değişmedi |
| 7 ÖNEMLİ: canlı doğrulama ve sunucu kontrolü | KABUL: yayından sonra yapıldı (§3) |
| 8 ÖNEMLİ: resim geç gelince koyu zemin | RET: 8 sn yapay en kötü durum; resimler menüden 2 sn sonra önceden yükleniyor |
| Yeni oyuncu testi (düz, 844 ve 664) | bölüm 1–3 kazanıldı; menüye dokunuş 0; dokunma/yerleşim/font 0 |
| Kör izleyici | atlandı: dersler değişmedi |

Testçide bulunan ve düzeltilen araç hataları:
- Koleksiyon sekmesine dokunuş Ev'in geniş sekmesine düşüyordu; artık oyunun sekme düzenine göre hesaplanıyor.
- Akış kipinde bölüm öncesi kart kapatılmıyordu.
- Ölçüm başlığı her boyda 844 yazıyordu.

**Codex çağrıları:** 2 (plan 78 sn, sonuç 139 sn; toplam 217 sn, 64 bin token).

## Ek (Zeyd'in istediği notlar)
1. **"Arkadaslar" dış grubu onaylandı**, public link çalışıyor (Zeyd, 14 Aralık 23:15). PROJE_DURUMU'na işlendi.
2. **"iOS TestFlight, Attempt #3" (main, ca5a1ff):**
   - 10 Aralık 23:06 UTC'de "App Store profili" adımında düştü: Apple API zaman aşımı (`TimeoutError: The read operation timed out`). 1. ve 2. deneme de aynı adımda düştü.
   - 4. deneme (23:22–23:36 UTC) 1.0.0 (15)'i yükledi: "UPLOAD SUCCEEDED".
   - **15'i etkilemiyor.**
3. **ITMS-90725:** 15, Xcode 26.6 / iOS 26 SDK ile yapıldı. Nisan 2027'den itibaren Xcode 27 / iOS 27 SDK gerekiyor; CI'daki Xcode yükseltilmeli. Açık iş olarak yazıldı.

## Teknik notlar
- **Bellek ve disk:** ilk iki WebGL build bellek yetmediği için düştü (UnityLinker ve wasm-ld LTO). Daha sonra disk 11 GB boşa çıktı; standart (LTO) build 504 sn'de başarılı oldu. wasm 5.837.832 B, p140 ile aynı düzey. LTO'suz yedek kullanılmadı.
- **Build bayrağı:** `-rsNoLto` (yalnız komut satırı) bir sonraki bellek sıkışması için duruyor; varsayılan değişmedi.
- **Testler:** EditMode 1015/1015 geçti (2 atlandı). Eski "14" beklentileri "15" yapıldı.

## PM'e sorular
1. **İsim kapısı:** iOS 15 de bölüm 1'den önce isim soruyor. Web bunu aynen yapıyor. İki platformda da kaldırılsın mı?
2. **Jiggles ödül kartı:** 664 ve daha kısa ekranda kartın altı ilk görünümde kesik (kaydırınca tam). Kısa ekrana sığdıralım mı? iOS'u da değiştirir.
3. **Koyu bant düzeltmesi** iOS'a bir sonraki iOS build'iyle girer. Ne zaman?

## Yayın sonrası düzeltme: ikon (Zeyd, 15 Aralık)
Zeyd linkte eski görseli gördü. Sayfanın sabit etiketleri, manifest ve dört ikon dosyası eski gri parçaydı; yeni ikonu yalnız sayfanın betiği takıyordu, mesaj önizlemesi betik çalıştırmaz. `Tools/oyna_yayin.js` artık uygulamanın ikonunu sabit etiketlere, manifeste ve `og:image`'a (`paylasim.jpg`, 600×600) yazıyor. PM_142 karşılaştırması ikonu ve önizlemeyi kapsamıyordu. Yalnız `oyna/` değişti.
