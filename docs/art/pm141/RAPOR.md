# PM_141 raporu (11 Aralık 2026)

**Durum: TAMAM.**
- Build 1.0.0 (15), dış grup "Arkadaslar"a eklendi ve Beta App Review'a gönderildi. Durum: **Waiting for Review**.
- Herkese açık link açıldı: **https://testflight.apple.com/join/2Ea11xBr** (Open to Anyone, sınır 100). Apple onaylayana kadar katılım kapalı ("Testers cannot join public link until this group has an approved build").
- Kod değişikliği yok, yeni build yok. "Ekip", `magaza/`, `live/` ve App Store sürümüne dokunulmadı.
- **Kalite ekibi atlandı:** görevde kod yok; yalnız App Store Connect işlemleri ve belge.

## §2 Apple denetimi (build 15)
Ayrıntı: `docs/APPLE_KONTROL.md`, 30 madde.
- **25 tamam.**
- **1 düşük risk: FPS göstergesi.**
  - Ayarlar'daki sürüm yazısına 5 dokunuşla açılıyor ve 15'te de açılıyor (PM_136'dan beri her build'de).
  - Yalnız bir sayı gösteriyor; içerik açmıyor, oyunu değiştirmiyor. Bu yüzden dış testi durdurmadım.
  - Belgelenmemiş bir özellik olduğu için mağaza gönderiminden önce kapatılmalı.
- **2 mağaza öncesi:**
  - Ekran görüntüleri 30 Kasım'dan.
  - App Privacy'de "Performans Verileri" yok. PM_136'dan beri `perf` satırları gidiyor: geçiş süreleri, FPS, cihaz modeli, düşük güç, ısı.
- **2 PM kararı:** test cihazı ve AB gizlilik seçenekleri.
- **Gizli "Reklam testi" menüsü:** 15'te yok. 15 mağaza build'i (`IosBuild.Build`, `"build": "store"`); menü yalnız mağaza dışı build'de 8 dokunuşla açılır.
- **Ders yazıları:**
  - tutorial.json'daki 38 anahtar ve 96 `Lang.T` metni tarandı.
  - Her metinde İngilizce ve Türkçe var.
  - Boş metin, TODO ya da "yakında" yok.
- **Çökme:**
  - 15'in iPhone verisinde (11 Aralık 12:16–12:18) `crash` satırı 0. Oyun yakalanan her istisnayı bu satırla gönderir; hiçbir sürümde yok.
  - Oturum `session_end` ile düzgün kapandı.
  - App Store Connect'te 15'in çökme sütunu boş.
- **ATT:** Zeyd'in iPhone'unda `att_status` = `denied`. Oyun aynen sürdü.
- **Reklam:**
  - 15'te **gerçek** AdMob kimlikleri var (`ca-app-pub-4171…`); Info.plist'teki uygulama kimliği de aynı.
  - `test_devices` **boş**, yani Zeyd'in iPhone'u test cihazı değil ve orada da gerçek reklam çıkar.
  - AdMob panelindeki test cihazı listesine bakılmadı.

## §3 App Store Connect (yalnız TestFlight)
1. **Test Information** okundu. Zorunlu bilgilerin hepsi zaten doluydu; hiçbir şey girilmedi, uydurulmadı:
   - Beta App Description (İngilizce);
   - Feedback Email;
   - Privacy Policy URL (`…/reverse-solver-unity/privacy/`);
   - Beta App Review iletişim bilgisi: ad, soyad, telefon, e-posta;
   - "Sign-in required": kapalı.
2. **Build 15 → "Arkadaslar":** Add Builds → 15 → What to Test → Submit for Review.
3. **What to Test:** PM'in Türkçe metni aynen girildi. Testçiler aynı metni görür.
   - Uygulamanın beta bilgisinde yalnız "English (U.S.)" dili var, metin o kutuya yazıldı.
   - Türkçe dil eklemek, bir Türkçe açıklama yazmayı gerektirirdi; eklenmedi.
   - "Automatically notify testers" açık.
4. **Beta App Review:** gönderildi. Grupta 1.0.0 (15) "Waiting for Review".
5. **Public Link:** Open to Anyone, Set Limit 100.
   - Link: https://testflight.apple.com/join/2Ea11xBr
   - Gruptaki testçi 0/100.

## §4 PM_140 sorularının cevapları
Chat PM'in 11 Aralık kararları `docs/PRODUCT.md`'ye işlendi (product-manager):
- gösterme ölçütü yalnız zorunlu ve açıklama adımlarını sayar (PM_142);
- `live/`'a şimdilik dokunulmaz;
- açılış donması kapandı;
- tepki ölü süre sayılmaz.

## PM'e sorular
1. **FPS göstergesi:**
   - Mağaza build'inde 5 dokunuşla açılan FPS göstergesi App Store gönderiminden önce kapansın mı?
   - **Claude Code önerisi:** PM_142'deki bir sonraki build'de yalnız mağaza dışı build'de açılsın (Reklam testi menüsü gibi). Telefon ölçümü zaten `perf` satırlarından geliyor.
2. **App Privacy:** "Tanılama → Performans Verileri" (kimliğe bağlı değil, izleme yok, amaç Analiz) hem `PrivacyInfo.xcprivacy`'ye hem `docs/MAGAZA.md`'ye eklensin mi? Mağaza öncesi gerekli.
3. **Test cihazı:**
   - Zeyd'in iPhone'u test cihazı değil, 15'te gerçek reklam görüyor.
   - **Claude Code önerisi:** Zeyd AdMob panelinde (Ayarlar → Test cihazları) iPhone'unu eklesin; kod değişmez.
4. **Ekran görüntüleri:** mağaza öncesi yeniden çekilmeli; 30 Kasım'dan beri dersler, zincir ve süreler değişti.

## Codex
- 0 çağrı (görevde kod yok).
