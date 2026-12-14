# Reverse Solver — BACKLOG

Son güncelleme: 15 Aralık 2026 (Claude Code, PM_142; önceki: PM_141, PM_140, PM_139, PM_138, PM_137, PM_136, PM_133_EK + PM_135, PM_133, PM_132, PM_131, önceki: PM_130, PM_127 v2, PM_126, PM_121, PM_115/116 yayını, PM_117A, PM_118, PM_117, PM_120)

Kurallar:
- PM yalnız "PM" bölümünü, Claude Code yalnız "Mühendislik" bölümünü günceller.
- Her güncellemede en üstteki "Son güncelleme" satırı da değişir.
- Durum etiketleri: ⏳ sürüyor · 🔜 sırada · ✅ bitti · ⛔ beklemede

---

## ŞİMDİ

| İş | Kim | Durum | Tahmini süre |
|---|---|---|---|
| SET40 v3 (öğretici eğri + tutorial + Build 5 hazırlığı) — PM_MESAJ_6 | Claude Code | 🔜 gece | ~1 gece |

## Codex devir sırası

| İş | Branch | Durum ve kontrol |
|---|---|---|
| 1 · Onboarding | `codex/01-onboarding` | ✅ 2×2 rehber, engelsiz 3×3 ve ilk 10’a süre payı. EditMode 699 geçti. Play Mode’da Seviye 1’in iki takılmasını ve Seviye 2’nin serbest sırasını dene. Telefon turu açık. |
| 2 · Fiske ve güvenli kenar | `codex/02-controls` | ✅ Yön kilidi çapraz kaymada korunuyor, yatay cihaz girintileri hesaba katılıyor. Unity 18/18. Telefonda kısa fiske ve Safari kenar hareketi kontrolü açık. |
| 3 · Engel tanıtımı | `codex/03-obstacle-lessons` | ✅ 3/10/14/20 tek engelli, kayıpsız dersler. Gerçek sayaç metinleri. Unity 22/22. FunSim 3–10, 96 sanal oyuncuda %100 ilk deneme. Telefon turu açık. |
| 4 · Çıkış hissi | `codex/04-piece-feedback` | ✅ Kenarda pop, yarı yol övgüsü ve mevcut özgün «weee». Derleme ve 18 hareket testi geçti. Play Mode’da 3×3’ü yarıla, sesli ve sessiz dene. Telefon miksajı açık. |
| 5 · Booster gösterimleri | `codex/05-booster-animations` | ✅ Yerel Redesign’da dört booster, açık değnek bölgeleri, Jigo’da fiziksel saat ve 10 sn bar. Unity 17/17. 5/9/15/23 cihaz turu açık. |
| 6 · HUD | `codex/06-hud` | ✅ Task40 ölçüleri ve katmanları, beş yuva, Kont mührü, Jigo zaferi, 5000 ve devam fiyatları. Birleşik EditMode 707 geçti, 2 atlandı. Telefon turu açık. |
| 7 · Jigo çizimi | `codex/07-jigo-art` | ✅ Şeffaf ön/profil/arka föy ve üç onaylı HUD ifadesi. `docs/art/devir/JIGO.md`. Kıyafet onayı açık. |
| 8 · Kont çizimi | `codex/08-kont-art` | ✅ Şeffaf koleksiyoncu pozu ve açı/ifade referansı. `docs/art/devir/KONT.md`. |
| 9 · Açılış storyboard’u | `codex/09-opening-storyboard` | ✅ Yedi dikey kare ve çekim açıklamaları. `docs/art/devir/ACILIS_STORYBOARD.md`. Kurgu onayı açık. |
| 10 · HUD ve booster çizimleri | `codex/10-hud-booster-assets` | ✅ Onaylı renk seti, 5 ikon ve HUD katmanları `docs/art/devir/HUD_BOOSTER.md` içinde. RGBA/boyut kontrolü geçti. |
| 11 · İlk oyundan sonraki seviyeye geçiş | `codex/11-opening-playmode` | ✅ PlayMode 1/1. Menü → iki takılma ve 2×2 zaferi → Sonraki Seviye → 3×3 zaferi. İki sonuç geçici kayıtta. |
| 12 · Yerel Jiggle sayacı | `codex/12-rescue-count` | ✅ Eski sayı ve ilk kazanım korunuyor. Profil/Jiggles ortak toplam. Unity 8/8 ve PlayMode 1/1. |
| 13 · iPhone/Safari turu | | 🔜 İlk 10, fiske ve güvenli kenar, ödüller ve yeni sanat. Fiziksel cihaz doğrulaması bekliyor. |
| 14 · Jigo portresi, saat ve makas | `codex/14-hud-booster-polish` | ✅ Sabit portre ve tam göz kırpma, 10 sn düğme kalkanı, yavaş gidiş/kesiş/yuva dönüşü. Hedef seçerken sayaç akıyor. EditMode 30/30, PlayMode 4/4, yerel WebGL ve Chrome açılışı başarılı. Süreli S10 tahtasında bir hamleden sonra booster’ları dene. Fiziksel iPhone/Safari turu açık. |

## ZEYD — senin işlerin

| İş | Ne zaman | Süre |
|---|---|---|
| 40'lık setten 5 zirve + 5 rastgele bölümü oyna; her bölüm için 1–10 puan + "aynı bölüm gibi mi?" | Set hazır olunca | ~25 dk |
| 40'lık seti onay kuyruğunda onayla | Yukarıdaki maddeden sonra | ~1 sa |
| CSV Excel kontrolü (36 sütun) | Boş vaktinde | 5 dk |
| iPhone telefon testi (docs/TELEFON_TESTI.md) | Build 5'ten önce | ~25 dk |
| Seviye editörü kabul turu + Zorluk paneli turu | Boş vaktinde | ~30 dk |
| GitHub Actions'taki eski re-run'ı iptal et (0552040) | Boş vaktinde | 2 dk |
| Desktop'taki saatlik gece görevini durdur | Boş vaktinde | 1 dk |
| Playtest daveti: her davetli 1–2 kişiye iletsin mi, ek bir grup var mı? (cevap bekliyor) | Playtest'ten önce | 1 dk |
| 4G kontrolü | Playtest'ten önce | 10 dk |
| PM_107: telefonda dinle: 18. bölümde saat + kayma (tik-tak duyuluyor mu), 31. bölümde zincir, menüden Oyna'da dalış sesi; menüde yeni alt çubuk, altın ve koleksiyon | Boş vaktinde | ~10 dk |
| PM_130: telefonda 9 ders linkini oyna (`magaza/?lang=tr&icerik=gomulu&lv=3|6|7|11|13|18|21|25|2`) ve PM'in 21 sorusuna bak (`docs/art/pm130/RAPOR.md` §4) | Boş vaktinde | ~20 dk |
| PM_130: `docs/sql/022_v_level_facts.sql` için "çalıştır" (Jigo'nun gerçek veri kuralları bunu bekliyor) | Karar verince | 1 dk |
| PM_116: renk önizlemesini izle (`docs/art/pm116/renk_yan_yana.mp4`, şimdiki \| canlı \| yavaş) ve `oyun_ici_karsilastirma.png`; birini seç (PM_115 düzeltmeleriyle birlikte yayınlanır) | Boş vaktinde | ~5 dk |

## PM

| İş | Durum |
|---|---|
| Oturum 5 kararı: yöntem kabul, 40'lık set onaylandı (M16 çeşitlilik eklendi) | ✅ |
| SET40 v1 → v2: zirveler yenilendi; v2 ONAYLANDI (zirveler 8–10, "en keyifli tur"); SET40 v3 öğretici eğri (Zeyd'in slot planı) + tutorial/uyarı ekranları + Build 5 hazırlığı (PM_MESAJ_6) | ✅ 21 Ekim 23:00 |
| Build 5 yayını: Zeyd'in "Build 5'i yayınla" komutunu bekliyor; sonra playtest (~20 kişi) | 🔜 |
| Görsel/ses üretimi Art Director'e (ChatGPT/Codex) devredildi: ART_DIRECTOR_BRIEF.md | ✅ 23 Ekim |
| App Store / iOS | ⛔ ertelendi |

## Mühendislik (Claude Code doldurur)

| İş | Durum | Tahmini süre |
|---|---|---|
| PM_139: zincir bir uçtan öbür uca tek parça (sıra her parçanın üstünde, işaretlerin altında; kayarken, takılırken ve uçarken sabit). Pano 73 bölüm; test 6646 ölçüm, kapsam en az %98,5, işaret üstüne binen halka 0. app_version `ios-1.0.0(15)` / `web-p139`. İlk sekme ısınması: 2 sn'de 18/18 ≤ 19,3 ms. 664 ders satırları. Yerel 4/4, gönderimli 7/7. p139 yayında (PM_140 §0). | ✅ (ilk 1 sn dokunuşu PM'de) | – |
| PM_141: TestFlight 1.0.0 (15) dış grup "Arkadaslar"a eklendi, Beta App Review'a gönderildi (Waiting for Review). Herkese açık link https://testflight.apple.com/join/2Ea11xBr (sınır 100, onaydan sonra çalışır). Apple denetimi 15 için yenilendi (`docs/APPLE_KONTROL.md`): 30 maddede 25 tamam, 1 düşük risk (FPS göstergesi), 2 mağaza öncesi, 2 PM kararı. Kod ve build yok. Rapor `docs/art/pm141/RAPOR.md` | ✅ (Apple onayı bekleniyor) | – |
| PM_142: /oyna/ yayında (p142). Açık: iOS/web panosunun iOS sütunu için Zeyd'in TF15'ten 6 ekran görüntüsü; bant düzeltmesi sonraki iOS build'ine girecek; ITMS-90725: Nisan 2027'den önce CI Xcode 27 | ⛔ Zeyd / PM | – |
| PM_141 PM'e sorular: FPS göstergesi mağaza build'inde kapansın mı, App Privacy'ye performans verisi, Zeyd'in iPhone'u AdMob test cihazı, mağaza ekran görüntüleri | ⛔ PM | – |
| PM_140: ders temposu. Ölü süre (9 ders) 52,7 → 3,8 sn, her derste ≤ 0,90; hamleden sonraki yazı ≤ 0,26 sn; zorunlu adım 21 → 14 (her derste ≤ 2), kalanı öneri adımı (her parça oynar); açıklama 0,3 sn sonra her dokunuşla geçer, parçaya basmak kapatıp hamleyi oynar; "Harika!" parçanın yerinde kısa yazı; ipucu yalnız 1–3. Süreler 4/5/6/8/9/10 → 80/65/85/120/80/110 (v2). Uygulama cihazdaki eski canlı kopyayı kullanmıyor. Testçi 36/36 + 9/9 + 13/13 + 2/2 + 4/4, bulgu 0; kör izleyici 3/7/11/21/25 GEÇTİ; Codex 2 çağrı. `p140/` canlı 4/4. TestFlight 1.0.0 (15): iç grup Ekip, 11 Aralık 02:36, koşu 48665599382. Rapor `docs/art/pm140/RAPOR.md` | ✅ | – |
| PM_140 PM'e sorular (`docs/art/pm140/RAPOR.md`): gösterme ≤ 15 sn (3, 6, 13, 18'de 18–26 sn), `live/` 1 Aralık'tan (TestFlight ≤ 14 eski seviyeler), taze sayfada 1–3 sn açılış donması, tepki (kilit 0,35, çekiç reddi) ölüye sayılsın mı | ⛔ PM | – |
| PM_139 PM'e sorular: PM_140 §2'de cevaplandı (kısa ekran eşiği, 664 eli, 21 şeridi duvarda biter, 10'un süresi uygulandı); menü açılışı ve menüde ara sıra uzun kare açık | ⛔ PM | – |
| PM_138: `p138/` önizleme (build 13, canlı 4/4). TestFlight 1.0.0 (14) iç grup Ekip, 10 Aralık 05:23, koşu 48453734594. Geçişler: bölüm dalışta adım adım, prefs geçişte yazılmıyor, ilk dalış ısıtılıyor. 664'te tek satır ders kutuları; yabancı tokmak üstünde zincir gizli; "Harika!" +0,3 sn; kazanma ekranı 8/16 pt; değnek dersi 15,2–15,7 sn (PM bandı ≤ 16). Rapor `docs/art/pm138/RAPOR.md` | ✅ | |
| PM_138 PM'e sorular (`docs/art/pm138/RAPOR.md`): zincirli parçaların kendi tokmakları, 664'te diğer ders adımları ve 25'in uygulama kutusu tek satır mı, verify `--send` 12 karakter adı, ilk ders adımı 9–12 ms (14 perf verisiyle) | 🔜 | |
| PM_137: `p137/` önizleme (build 12, canlı 4/4); menü canlı, ilk kazanma/sandık ısınması, Koleksiyon 61→19 ms; 664 Durdur + ders kutusu, zincir 7 kırmızısı, sayaç = tahtadaki parça, "Harika!" çıkıştan sonra. Sıradaki: Zeyd TestFlight 13'ü telefonda dener → iOS 1.0.0 (14) + `magaza/` (PM_137 §4) | ⛔ Zeyd onayı | ~1 sa |
| PM_137 PM'e sorular (`docs/art/pm137/RAPOR.md`): 664'te karartılmış sıra üstündeki ders kutusu, zincir altı tokmak (tek tur yetmedi), "Harika!" öncesi 1 sn, kazanma ekranı başlığı, 25'in uzunluğu, web'de deneme kaydının son gizlenmesi, iPhone perf | 🔜 PM kararı | |
| ~~PM_136 geçişler: `p136/` önizleme (build 5, canlı 4/4); hedef tutmadı (yeni bölümden menüye dönüş 34–41 ms, oturumun ilk menüsü 43–50, yeni bölüm kurulumu 27–30; 4× 150–330 ms) → mağaza ve TestFlight yapılmadı. Sıradaki: menüyü bölüm sırasında canlı tutmak (`docs/art/pm136/RAPOR.md`, PM'e 5 soru)~~ PM_137'de menü canlı tutuldu (RAPOR pm137) | ✅ | |
| ~~PM_136 iOS 1.0.0 (13)~~ PM_137 §1: 8 Aralık 08:49 iç grup Ekip'e yüklendi (koşu 47994751149) | ✅ | |
| PM_133 + PM_133_EK: önizleme `p133/` (build 4) hazır; son tur KRİTİK/ÖNEMLİ 0, değnek kör izleyiciden geçti; yayın PM onayından sonra (`docs/art/pm133/RAPOR_EK.md`) | ⛔ PM onayı | |
| PM_133_EK zincir altta: kör izleyici "zinciri göremedim" → durdu; önizlemede eski hal, yeni hal `&zinciralt=1`; seçenek a/b/c PM'de | 🔜 PM kararı | ~1 sa |
| PM_135 veri v3: kod oyunda (attempt_logs, g, oturum, örnekleme); SQL 023/024 Zeyd "çalıştır" deyince; `log_moves_legacy` kapatma ve Supabase planı PM kararı (`docs/veri/RAPOR_135.md`) | ⛔ Zeyd + PM | |
| ~~PM_133 açık KRİTİK: değnek dersi~~ PM_133_EK'te "dene, takılsın" ile kapandı | ✅ | |
| ~~PM_133 açık ÖNEMLİ (kart, saat, bomba sahnesi, +3 Makas)~~ PM_133_EK'te kapandı; zincir ayrı satırda | ✅ | |
| ~~PM_132: önizleme `p132/`~~ PM_133 ile geçildi (bomba patlaması, saat yavaş oyuncu düzeldi; değnek hâlâ açık) | ✅ | |
| ~~PM_132 açık KRİTİK~~ PM_133'e devredildi (bomba ve saat düzeldi, değnek PM_133 KRİTİK satırında) | ✅ | |
| PM_132 açık ÖNEMLİ: §7.5 saat donmasında eksik şerit (18'de 1/17, 1/45); 13'te ret cümlesi yerleşmiyor; gösterme 23–25 sn; buz sayacı küçük; 664'te 2 küçük çakışma | 🔜 | ~2 sa |
| ~~PM_131: önizleme `p131/`~~ PM_132 ile geçildi (p131 `magaza/`'ya taşınmayacak) | ✅ | |
| PM_131 açık (tasarım): değneğin önce/sonra resmi 664'te seçilmiyor; şerit soluk, kısa harekette bazen yok | 🔜 | ~2 sa |
| PM_131 açık (PM sorusu): makas/çekiç derslerinde yardımsız kullanım adımı; 664'te mini sahneli derslerde tahta %60 (sınır %85) | ⛔ PM | |
| PM_130 kalan: 18'de donma bittiği an bir itiş yutuluyor (testçi 13 hareket, 12 çıkış) | 🔜 | ~1 sa |
| PM_130 kalan: duvar dersi 1. adımda el duvarı %11,3 örtüyor (sınır %10); el booster çubuğunda (21), "Harika!" kenarda kırpık | 🔜 | ~1 sa |
| PM_130 kalan (ekip aracı): kör izleyici seti uygulamanın ortasını atlıyor; her hedef değişimini alsın | 🔜 | ~30 dk |
| Codex yorumları kontrol + commit (e640763; kod aynı, yalnızca yorum + yeni testler) | ✅ | |
| SET40 v3: 12 yeni bölüm + v2 havuzu yeni eğriye dizildi (574a9ce) | ✅ | |
| Tutorial eli (1–2), tanıtım kartında N, zor bölüm uyarısı, metinler Texts.cs | ✅ kod, build bekliyor | |
| İkon + menü koridor arka planı | ✅ kod, görünüm doğrulanacak | |
| Önizleme ?set=redesign yayında (gh-pages dd11b14, canlı verify 7/7); Build 5 bayrakları kapalı, kök yayını Zeyd komutuyla | ✅ | |
| ASSET_IHTIYAC doğrulandı; CODEX_GOREV.md (3 görev) | ✅ | |
| HardestLevelStillUnderTwoSeconds: 3,4 sn (sınır 2) — makine yükü, kodla ilgisiz; izlenecek | ⛔ | |
| Önizleme 2 yayında (gh-pages 76ae1dc). Codex asset'leri bağlandı (yalnızca ?set=redesign): #10 engel + #11 booster ikonları, A seçenekleri #3 #4 #5 #6 #7 #8 #9 #13 #14; seçim tek yerden `Tools/art_choice.py` | ✅ | |
| Kayıp "kilit" görseli bağlanmadı: oyunda bu kayıp türü yok (yalnızca bomba / süre) | ⛔ | |
| Zincir ve duvar tahtada hâlâ çizim (ikonlar kartlarda); #12, #15–19 playtest sonrası | ⛔ | |
| verify fps: makinede 30 FPS sınırı (24 Ekim akşam, build bağımsız) — tekrar ölçülecek | ⛔ | |
| Önizleme 4 (ecc6541): Codex Görev 4–5 bağlandı; profil, ayarlar, başlangıç kartı, yıldız/konfeti (PM_MESAJ_8–9) | ✅ | |
| Kalan Claude çizimi ~8 (zincir, duvar, booster halleri, bölüm listesi, parça dokusu) → sıradaki Codex/bağlama turu | 🔜 | ~2 sa |
| Codex CLI çalışıyor (`codex exec -s workspace-write`); görevleri ben veriyorum | ✅ | |
| Önizleme 5 düzeltme: parçalar hâlâ prosedürel; zincir/duvar beklenen gibi değil → Codex parça seti (81, `piece_O-F-I-F`) ve yeni engel/pause görselleri gelince bağlanacak | 🔜 | |
| Önizleme 6: engeller hücrenin %80'i, sayaç görselin üstünde (büyük, kalın, dış çizgili), katman parça < zincir < engel < sayaç, pause kartı (Devam / Yeniden başla / Ana menü → quit), duvar geçici kırmızı-beyaz | ✅ | |
| PM_22: zincir kilidi hücre ortasında (%45), p19 yayında; iOS 0.5.1 (4) zip 31 Ekim 19:30 | ✅ | |
| Codex dosya adları bekleniyor: `pause-normal`, `wall-stripe`, `piece_*` (HANDOFF'a düşünce art_choice.py + bağlama) | 🔜 | |
| Önizleme 7: parçalar Kit81 ile (KitAtlas → 3 atlas, Piece.shader kit dalı; resimli bölümde mask+overlay, resimsizde flat) | ✅ | |
| Önizleme 8: Task6 tahta görselleri bağlandı (çivi/bomba %80 + sayaç ortada, zincir şeridi + uç kilidi, duvar şeridi + köşe); HANDOFF'a oyun adlarıyla eklendi. Pause görseli yok, çizim tuş kaldı | ✅ | |
| Önizleme 9: bomba gövdesi ortada %85, sayaçlar Fredoka SemiBold (OFL) lacivert, çift basamak küçülür; zincir kilidi %45, duvar %18, çerçeve altın tint | ✅ | |
| Önizleme 10: Codex Task7 bağlandı (bomba/çivi v2, duvar v2 + köşe, altın tahta çerçevesi, HUD rozet/kutu/urgent/ikonlar/pause); geçici tint ve ofset kalktı | ✅ | |
| Gece QA (PM_MESAJ_14): 40/40 çözüm, slotlar, 3 boyut ekran, telemetri uçtan uca ✓; 6/7 sorun düzeldi; Önizleme 11 yayında | ✅ | |
| Build 5 adayı (bayraklar açık) Builds/build5-candidate; yayın Zeyd komutuyla; iPhone FPS ölçülmedi | 🔜 | |
| Önizleme 12: PALETTE.md zorunlu palet (Ui/Palette.cs: rakam, kontur, urgent, tint, rozet, duvar), booster ikonu iç dairenin ~%75'i; önizlemeler `Tools/preview_mode.sh on/off` ile kök değişmeden; Build 5 şablonundaki ikon kontrolü düzeltildi. Task12 bekleniyor | ✅ | |
| Ana menü Task13: profil kutusu (avatar, ad, Jiggles), yıldız sayacı, ayarlar, "Jiggles rescued X / 100·500·1000", Level tuşu v2 (LilitaOne) + Levels; basılı hâller; alt gezinme gizli | ✅ | |
| Menü QA 3 boyut (docs/qa/2026-10-26-menu): taşma yok; profil yazısı krem kutuda okunmuyordu → lacivert | ✅ | |
| Önizleme 12 (PM_MESAJ_15): Task13 menü + Task14 oyun içi (HUD, birleşik booster tuşları, çerçeve, bomba/çivi/zincir/duvar, kartlar); Lilita rakam/İngilizce, Fredoka Türkçe (ğ/ş/İ RS Sans yedeği) | ✅ | |
| QA 3 boyut (docs/qa/2026-10-26-t14) 8/8; düzeltilen: çift kilit, 4'e bölünmeyen dokular (kart 3,4 MB → 167 KB), kullanılmayan görseller; build 10,9 MB | ✅ | |
| Önizleme 13 (PM_MESAJ_16 A): sürüklerken zincir kilidi kayboluyordu (sprite'lar parçayla yükselmiyordu) + engelleyen parçanın parlaması girintileri boyuyordu ("kırmızı 7") → düzeldi; LV rozeti ortalandı | ✅ | |
| Menü: "Jiggles rescued" çubuğu kalktı, yıldız sayacı → Jiggles sayacı, profilde yalnız ad (ortalı), avatar seçimi (5 Jiggle, cihazda); B kısmı Task15 bekliyor | ✅ | |
| Önizleme 14 (PM_MESAJ_16 B): Task15 bağlandı (rozet v2, duvar v3, HUD hap v2 + ikonlar, kart tuşları v2 ≤ %65, avatarlar, Jiggles sayacı); kilitliyken boş rozet gizlendi | ✅ | |
| Resimli test: ?set=redesign&painting=1, Level 7'de painting-test-01 Kit81 maskesiyle; normal set düz mavi | ✅ | |
| Önizleme 15: resimli level kenarları (lacivert kontur, krem şerit, bevel, sürükleme gölgesi), yalnız painting=1 | ✅ | |
| Önizleme 17: resimli level kenarı = kalın koyu lacivert (#06161D, 1,5×, krem şerit %80, dış gölge); karşılaştırma parametresi kaldırıldı | ✅ | |
| Menü: Levels kısayolu kalktı, Level tuşu ortada; avatar kutusu turkuaz radyal zemin, Jiggle %85 ortalı (seçim kartında da) | ✅ | |
| Kart tuşları: Task15 v2 tuşları 684×336 oranında (9-slice germe yok), basılı hâl, yazı krem 22 pt + koyu kontur + gölge; başlangıç kartında engel ikonları 80 pt, zor uyarısı mercan | ✅ | |
| Web Build 5 kökte yayında (5fc3142); gizlilik sayfası + levels/redesign.json gh-pages'te | ✅ | |
| iOS TestFlight 0.5.0: Xcode projesi + Builds/ReverseSolver-iOS-0.5.0.zip hazır; Mac'te yükleme Zeyd'de (docs/MAC_YUKLEME.md) | ✅ | |
| SHOW1 vitrin bölümü yayında (lv=SHOW1): resimli 6×6, 4 engel, ilk deneme %89; demo kartları, isim girişi yok, SHOW etiketi | ✅ | |
| SHOW1 v2: menü önce + "Demo" tuşu, 4 booster ×1, kazanma kartında Tekrar oyna + Ana menü | ✅ yayında | |
| Sesler: C seçildi → parça başına kısa C, son parça uzun C, kazanınca dı-dı-dııı fanfarı (/sounds/) | ✅ yayında | |
| PM_MESAJ_18: 40 tablo her bölümde (Pages'ten, önbellek, menü tablosu, kazanınca 1 sn resim) — önizleme /p18/ | ✅ önizleme · ⏳ kök için Zeyd onayı · ⏳ iOS 0.5.1 | |
| Kazanma anındaki tam resmin sağ/alt kenar çizgilenmesi | 🔜 | |
| PM_MESAJ_19: sesler, ayarlar (ses/titreşim/dil), English varsayılan, kısa kartlar, isim girişi, duvar=çerçeve, titreşim — önizleme /p19/ | ✅ | |
| iOS 0.5.1 (2) zip: Builds/ReverseSolver-iOS-0.5.1.zip | ✅ · ⏳ Mac'ten TestFlight (Zeyd) | |
| Arka plan müziği (music-c, akışla, Ayarlar → Müzik) | ✅ önizleme · iOS zip bekliyor | |
| Dil ayarını telemetride not etme | 🔜 | |
| PM_MESAJ_20 zincir görünürlüğü (geçici, kodla): 2x kalın, lacivert, krem kenar, gölge; katman parça < zincir < engel < sayaç | ✅ yayında | |
| Veri sistemi Faz 1 (kohort, cihaz, start/hide/quit, 1–10, profil) yayında /p19/; Faz 2 (yeniden oynatıcı, botlar, Monte Carlo, geri test, dongu.py) hazır (PM_MESAJ_25) | ✅ | v1 tabanları geçemedi; PM yükleyip dondurur |
| Yeni eğitim (PM_MESAJ_28 A) /p20/ + FTUE/performans raporu (B, docs/FTUE_PERF_RAPOR.md) | ✅ yayında | veri sorunu PM_MESAJ_29 ile çözüldü |
| Davet öncesi düzeltmeler (PM_MESAJ_29: veri set_rating, Ev halı, FTUE kararları, ilk indirme 13,8 MB) /p20/ | ✅ yayında | canlı (a)(b)(c) geçti |
| Booster eğitimi 5/9/15/23 + envanter (BoosterStart 3) + çoklu spotlight (PM_MESAJ_30) /p20/ | ✅ yayında | PM kararı bekleyenler OVERNIGHT'ta |
| Eğitim karartması tek maske (shader, yumuşak yuvarlak delikler) + bölüm 10 tek zincir çifti (PM_MESAJ_31) /p20/ | ✅ yayında | QA docs/qa/2026-11-02-spot |
| Tanıtım 10 (Z24) ve 14 (Z21) sadeleştirme v2 (PM_MESAJ_32) + bölüm 1 hatalı adım, dik el, unlock=1, koleksiyon sıradaki, Jiggles çubuğu, harita işaretleri (PM_MESAJ_33) /p20/ | ✅ yayında | QA docs/qa/2026-11-02-son |
| Bölüm 1 eğitimi: elin sırtı (Codex hand-back-v1 + basılı kare) + adım 2–3 sağ alt parça (PM_MESAJ_34) /p20/ | ✅ yayında | QA docs/qa/2026-11-03-el |
| Eldivenli el (sırt, ~1,3 hücre), zor bölümde tek kart, Ev profil hizası, harita düğüm hazırlığı (PM_MESAJ_36) /p20/ | ✅ yayında (Task23 düğümleri bekleniyor) | QA docs/qa/2026-11-03-dort |
| Task23 harita düğümleri + zor kartı bombasız (PM_MESAJ_37) | ✅ yayında 848fa47 | QA docs/qa/2026-11-03-sabah |
| Kart tıklama kilidi, LevelList sığıyor, avatar Baron'a binmiyor (PM_MESAJ_38) | ✅ yayında 8ad50da | davet testi GEÇTİ; (b) tanıtım ayrı ölçülemedi; S45'te tanıtım yerine profil sorusu (açık) |
| p20 menü revizyonu A+B (PM_MESAJ_27): alt çubuk v3, üst bar, Nunito Black banner stili, ataletli kaydırma, Task21 parçaları /p20/ | ✅ yayında | Ayarlar anahtar zemini + fırlatma mesafesi düzeltildi, sonraki build'de yayına girecek |
| Koridor Ana menü yolu (PM_MESAJ_24B) /p19/ + menü ekranları A+B (PM_MESAJ_26) /p20/ | ✅ | iPhone'da bakılmadı; süre istatistikleri bu sürümden itibaren |
| Koridor geçişi (PM_MESAJ_24): kazan → 1–10/👍👎 → Devam → N'nin tablosundan N+1'inkine kayma (tek şerit, video yok, +242 KB), dokununca atla; /p19/ | ✅ | iPhone'da bakılmadı; 15→16 betikte kararsız (oyun değil) |
| SET40 v4 (docs/SET40_V4.md): 9 bölüm ayarlandı, /p19/?set=redesign önizlemede (PM_MESAJ_23) | ✅ önizlemede | kök ve /levels/redesign.json (iOS) Zeyd'in "kökü güncelle"siyle |
| PM_MESAJ_20: Codex Task17 renkli zincirler | ✅ yayında | |
| Önizleme geri bildirimi: tek tutorial eli, duvar köşe dirseği, ilerleme yedeği (plays'ten geri getirme) — /p19/ | ✅ | |
| iOS 0.5.1 (3) zip, 29 Ekim 15:31 | ✅ · ⏳ Zeyd Mac'ten TestFlight | |
| ZeydBot v2 | ⛔ setten sonra | |

## Art (ChatGPT / Codex — Art Director doldurur)

Koridor zafer geçişi V2 süreklilik düzeltmesi (2026-10-30): dış cephe kaldırıldı, tek kapalı duvar + derinlikli sütun/kaide yüzeyleri; halı/bordür/mermer tek ortonormal zemin düzleminde, fotoğraf/atlas üçgen sınırı yok. Aynı kamera yolu ve 3 sn süre; orta hız tepesi %32 azaltıldı. Statik kare aynı sahneden; tablo kırpması statik/hareketli aynı shader yolunda (oyun içi OverrideGeometry hatası giderildi). 181 kare/43 kritik ardışık kare + Unity GPU + gerçek Core kazanımı/normal menü dönüşü/tek oynatım/durma: 6/6 test. MP4 aynı klasörde 1080p60 güncellendi, önceki sürüm/video tam yedeklendi. Rapor: `docs/art/corridor-victory/CONTINUITY.md`. Cihaz/yayımlanmış player manuel kontrolü yapılmadı.

| İş | Durum | Tahmini süre |
|---|---|---|
| App ikonu: onaylı mavi sürüm, PWA/favicon/Apple touch dışa aktarımları (1024/512/256/192/180/32) | ✅ | |
| Ana menü koridoru v04: kaynak korunuyor; iki güvenli LEVEL X yerleşimi hazır (`Menu/safe-area-options-v01.html`) | ✅ | |
| LEVEL X düğmesi: turkuaz/turuncu iki @3x 9-slice adayı (`Menu/Buttons/review-options-v01.html`) | 🔜 Zeyd seçimi | |
| Tutorial eli: dokun/kaydır için eldivenli ve çıplak A/B setleri (`TutorialHand/Options/review-options-v01.html`) | 🔜 Zeyd seçimi | |
| Engel tanıtımları: çivi, bomba, zincir, duvar için A/B kadrajları (`ObstacleIntros/review-options-v01.html`) | 🔜 Zeyd seçimi | |
| Zor bölüm uyarısı: Baron/Jiggle odaklı A/B (`HardWarning/review-options-v01.html`) | 🔜 Zeyd seçimi | |
| Popup çerçevesi: turkuaz-altın / krem-teal 9-slice A/B (`UI/PopupFrame/review-options-v01.html`) | 🔜 Zeyd seçimi | |
| Zafer görseli: tek Jiggle / üç Jiggle A/B (`Victory/review-options-v01.html`) | 🔜 Zeyd seçimi | |
| Kaybetme görseli: bomba/süre/hamlesiz sebepleri için A/B (`Defeat/review-options-v01.html`) | 🔜 Zeyd seçimi | |
| P1 #10: oyun içi engel ikonları, şeffaf 128 px exportlar (`Gameplay/ObstacleIcons/index.html`) | ✅ | |
| P1 #11: booster ikonları, şeffaf 128 px exportlar (`Gameplay/BoosterIcons/index.html`) | ✅ | |
| P1 #12: tablo yönü A/B örnekleri (`Paintings/review-directions-v01.html`) | 🔜 Zeyd yön seçimi; seri bekliyor | |
| P1 #13: tahta altlığı A/B, şeffaf merkezli kare çerçeve (`Gameplay/BoardBase/review-options-v01.html`) | 🔜 Zeyd seçimi | |
| P1 #14: dört oyun sesi için iki özgün WAV tını yönü (`Audio/review-options-v01.html`) | 🔜 Zeyd dinleme/seçimi | |
| #20: Bölüm listesi, 5×8 LevelList SVG @3x (`MissingScreens/review-v01.html`) | 🔜 Zeyd incelemesi | |
| #21: Duraklatma/çıkış onayı SVG @3x | 🔜 Zeyd incelemesi | |
| #22: Booster onay kartı SVG @3x | 🔜 Zeyd incelemesi | |
| #23: 5/9/15/23 booster tanıtımı için ortak SVG @3x | 🔜 Zeyd incelemesi | |
| #24: İsim sorma ekranı SVG @3x | 🔜 Zeyd incelemesi | |
| #25: WebGL yükleme ekranı SVG @3x | 🔜 Zeyd incelemesi | |
| 4c jigsaw tek onay parçası O-I-F-F: üst çıkıntı + sağ girinti, iki kenarda da merkezli (`PieceSkin/Task6/piece_O-I-F-F-review.html`) | 🔜 Zeyd incelemesi; 81 kombinasyon örnek onayından sonra | |
| Oyun içi v2: bomba, çivi, duvar, altın tahta çerçevesi ve HUD 12 PNG (Gameplay/Task7/); HANDOFF tamam | ✅ | |
| Booster çubuğu ve üst bar v3: koridor stilinde buton, 4 ikon, sayı rozeti, sade level rozeti ve simetrik hap (Gameplay/Task8/); önizleme HANDOFF'ta | 🔜 Zeyd değerlendirmesi | |
| Booster çubuğu ve ikonları Task10: referansın parlak oyuncak stilinde, 4 şeffaf ikon ve yan yana önizleme; Task9 iptal edilip kaldırıldı | 🔜 Zeyd değerlendirmesi | |
| Task11: oyun içi HUD, menü başlat tuşu, kart tuşları/paneli ve kazanma yıldızları; 5 grup önizlemesi hazır, HANDOFF'a işlendi | ✅ | |
| Task12: koridor ana menüsü için Level X tuşu, profil/avatar, sayaçlar, ayarlar ve alt gezinme; 390×844 önizleme hazır, HANDOFF eklendi | 🔜 Zeyd değerlendirmesi | |
| Task12 Gameplay: booster seti, HUD, menü/kart UI ve tahta çerçevesi PALETTE.md zorunlu tonlarına eşlendi; preview ve HANDOFF hazır | 🔜 Zeyd değerlendirmesi | |
| PlayButton v2 REV: referans restorasyonu ve krem yazı Zeyd tarafından onaylandı; Task13 ana sanat dayanağı olarak korundu | ✅ | |
| Task13 ana menü: 28 şeffaf PNG; profil/sayaç/ayarlar/ilerleme/gezinme, normal-basılı durumlar, koridor üstünde menü ve tek sayfa inceleme hazır; HANDOFF/manifest tamam | 🔜 Zeyd değerlendirmesi | |
| Task14 revizyon 2: beğenilen panel/çerçeve korundu; yeni 4 booster, güçlü bariyer, bomba/çivi/zincir, iki haneli sayaç ve 64 px testleri hazır; ayrı sprite/kartlar onaydan sonra | 🔜 Zeyd revizyon onayı | |
| Tüm A/B seçimlerini tek yerde göster (`docs/art/SECIM.html`) | ✅ | |

## Bitenler (son 3 gün)
- ✅ PM_142 kalıcı link /oyna/ yayında (web = iOS 15 yolu: kohort sl1w, filmsiz, rehberli bölüm 1, reklam düğmesi yok); menü koyu bandı kod hatasıydı, düzeldi — 15 Aralık
- ✅ PM_141 TestFlight 15 dış grup Arkadaslar + Beta App Review + herkese açık link (onay bekleniyor), Apple denetimi 15 için — 11 Aralık
- ✅ PM_140 ders temposu (ölü 52,7 → 3,8 sn, zorunlu adım ≤ 2), PM_139 cevapları, yavaş testçi süreleri; `p140/` canlı 4/4; TestFlight 1.0.0 (15) iç grup Ekip, koşu 48665599382 — 11 Aralık
- ✅ PM_130 (PM_128 + PM_129): kalite ekibi (Codex eleştirmen, yeni oyuncu testçisi 4 tarz, kör izleyici; kalibrasyon 3/3) + Bölüm B ekip akışıyla 2 turda (8 ders tahtası yeni, dokunarak geçme, uygulama/geri sarma, şerit güçlü uç, Jigo 6 kural, kazanma ekranı); kör izleyici 9/10 ders geçti; `magaza/` güncel; rapor `docs/art/pm130/RAPOR.md`; açık: değnek dersi, şeridin anlamı, ders süreleri, 18'de yutulan itiş — 5 Aralık
- ✅ PM_115 + PM_116 p23'te (pm108-onizleme → pm83), canlı verify 4/4 — 28 Kasım
- ✅ PM_117A gen1 önizlemesi `gen1/?set=gen1&c=gen1`, canlı verify 4/4 (dal pm117a) — 28 Kasım
- ✅ PM_118 ad_offer + ad_paid + reklam satırlarında bölüm, canlı yazma 4/4 201 (dal olcum-oyuncu, push yok; iPhone doğrulaması açık) — 28 Kasım
- ✅ PM_117 BotV3 + Model v3 penceresi, Python ile eşleşme (dal model-v3, push yok); gen1 tahmin farkı PM'e — 28 Kasım
- ✅ PM_127 v2: yol şeridi (Unpuzzle; normal oyun, ders, ipucu; `&yol=0|ders`, `&ipucuok=1`, `&yoltasma=1`) + kazanma ekranında Jigo'nun sözü (5 kural, `&jigosoz=0`); sandık çubuğu zaten vardı; `magaza/` güncel; açık: dolu tahtada kenardaki parçanın şeridi yok (PM kararı: kural aynen / `&yoltasma` / ders tahtalarını yeniden dizmek), iPhone denemesi — 4 Aralık
- ✅ PM_127 öğretim dili v2 (Toon Blast kalıbı) + zincir dersi baştan; `magaza/` güncel, rapor `docs/art/pm127/RAPOR.md`; açık: `live/` yayını (yeni 7. bölüm, Zeyd izni), iPhone denemesi (iOS build QA turu 3 ile) — 2 Aralık
- ✅ PM_126 iPhone QA turu 2 (19 madde) + 1.0.0 (12) TestFlight'a yüklendi (koşu 46749017005, 19 dk); rapor `docs/art/pm126/RAPOR.md`, ekonomi `docs/EKONOMI_v2.md`; `live/` yayınlandı (Zeyd izni); açık: ilk devam fiyatı kararı, efekt shader ısınması — 2 Aralık
- ✅ PM_124 iPhone QA turu 1 (8 madde) + 1.0.0 (11) TestFlight'a yüklendi — 1 Aralık
- ✅ PM_123 GitHub Actions ile TestFlight: 1.0.0 (10) yüklendi (koşu 46479793251, 11,5 dk) — 30 Kasım
- ✅ PM_122 Apple denetimi (`docs/APPLE_KONTROL.md`), ses düğmesi hatası, QA `magaza/` (cohort qa) — 30 Kasım
- ✅ PM_121 mağaza 1.0.0 (10): dal `magaza-1.0`, `live/` sl100, ekranlar + metinler (`docs/MAGAZA.md`), iOS zip + `rs-yukle.sh`; app-ads.txt yayında; açık: Mac yüklemesi — 30 Kasım
- ✅ PM_120 gen2 önizlemesi (41–100, 60 bölüm) `gen2/?set=gen2&c=gen2`, ayrı kayıt, canlı verify 4/4; resmi hikâye ölçümü gen2'de + vekil karşılaştırması (dal gen2-onizleme) — 28 Kasım
- ✅ PM_45 videolar → `Level Design/kareler/` · PM_47 hikâye eğrisi (`docs/analiz/HIKAYE_EGRISI_RAPOR.md`) · PM_48/48B ajan döngüsü + p21 `?set=ajan1` (bomba yayı 6–7, `docs/analiz/AJAN_DILIM1_RAPOR.md`) — 8 Kasım
- ✅ PM_49 ajan2: kare tahta, cömert süre, R20/R21; p21 `?set=ajan2` (06 GEÇTİ, 07 aday — PM kararı) — 8 Kasım
- ✅ PM_50 açılış hikâye videosu: kurgu + ses + oyuna bağlama, p21 `?intro=1` (`docs/art/task26/video/KURGU_RAPOR.md`); `intro_events` SQL'i onay bekliyor — 9 Kasım
- ✅ PM_51 açılış videosu düzeltmeleri: CC0 ses + Kling ses seçenekleri, 1→2 geçişi, eski 1. bölüm resmi; ses seçimi Zeyd'de — 9 Kasım
- ✅ PM_52 kit envanteri: 13 sistem, arayüz taslağı, eski dosya listesi, ilk 5 parça (`docs/kit/KIT_ENVANTER.md`); yalnız rapor, kod değişmedi — 9 Kasım
- ✅ PM_52/53 yeni UI ve engel görselleri p21'de: vitrin `?lv=SHOW_ART`, `&art=eski`, `&fps=1`; canlı verify 4/4 (`docs/art/task28/ENTEGRASYON_RAPOR.md`); telefonda FPS Zeyd'de — 9 Kasım
- ✅ PM_55 vitrin geri bildirimi p21'de: bomba nabzı ve ateş, zincir sarkması ve kalınlığı, zincirli parçaların düzlemi; canlı verify 4/4 — 9 Kasım
- ✅ PM_54 p21'de: HUD şeritleri, Jigo, kilit, kazanma, devam + altın; canlı verify 4/4 (`docs/art/task29/ENTEGRASYON_RAPOR.md`); 015 SQL PM'de — 10 Kasım
- ✅ PM_56/57 p21'de: Verlet zincir, kilit düşüşü, bağlantı noktaları, bomba nabzı, 5000 altın, intro ses C; canlı verify 4/4 — 10 Kasım
- ✅ PM_58 p21'de: fiske ile hamle, kenar payı 24 pt, tarayıcı kenar hareketi engeli; canlı verify 4/4 — 10 Kasım
- ✅ PM_59 p21'de: 2×2 tutorial + kolay 3×3 (yalnız yeni p21 oyuncusu), hedef bandı, kartlar, kilit uyarısı, `&reset=1`; canlı verify 4/4 — 10 Kasım
- ✅ PM_60 p21'de: tutorial geri alındı + hikâye kutusu, booster gösterimleri, haz, kazanma + sandık; canlı verify 4/4 — 11 Kasım
- ✅ PM_62 p21'de: test modu `&test=1`, yeni saat, makas yavaş, değnekte süre akar, kilit okunur, kombo takılmada sıfır, sade kazanma, Jigo geçişleri, harita hapı; canlı verify 4/4 — 11 Kasım
- ✅ PM_64 p22'de: Codex devri birleşti (PM_62 varsayılan, bayraklı seçenekler), PM_63 zincirli takılma, T47 kombo merdiveni; canlı verify 4/4 — 14 Kasım
- ✅ PM_65 p22'de: stil denetimi, eski el/ok kaldırıldı, kurdelesiz krem kartlar; Codex TASK48 ve 4 "Zeyd'e sor" bekliyor — 14 Kasım
- ✅ PM_66 p22'de: takılma bütün parçalar, değnek parça açar + altın parlama, saat kalkan varsayılan, Durdur T45, makas ipucu tekrarı kalktı — 14 Kasım
- ✅ PM_67 p22'de: TASK48 ekranları, değnek bütün tahta seçeneği, bomba dersi 7 + yumuşak 8–9 — 14 Kasım
- ✅ PM_68 p22'de: pt1 kalibrasyonu, 11–20 duvarı kırıldı, sandık ekranı yeni dilde — 14 Kasım
- ✅ PM_69 ölçüm: level_features_v2 (CSV) + pt1 replay (%97,7 uyum) — 14 Kasım. Kalan: Supabase'e yükleme (Zeyd onayı)
- ✅ PM_70 p22'de: model v2 üreticide, 11–40 eğrisi ve kurallar — 14 Kasım. Açık: üreticinin kolay/orta/zor bantlarını model v2 ölçeğine taşımak
- ✅ PM_72 p22'de: tutorial yalnız PM_60 (el/ok/kararma yok, PlayMode testi), menü krem hap, kombo yerine kıvılcım+tık+titreşim, test linki 999/999 999/ücretsiz devam/kayıt yok — 15 Kasım. Açık: T50 seçimi (Zeyd), iPhone/Android hissi
- ✅ PM_73 p22'de: T50 kazanma B + harita C, kayma izi, nefes anı, bomba kartı sayacı, Süre doldu kurdelesiz — 16 Kasım. Açık: iPhone'da his, iz/nefes seçeneklerini Zeyd karşılaştıracak
- ✅ PM_71 p22'de: `PWin1Blended` (pt1, kohort parametreli), 8 bölüm birleşik tahmine göre ayarlandı — 16 Kasım. Açık: p22 verisi gelince `irt_level_d_p22.csv`
- ✅ PM_74 p23'te (gece cilası): booster dersi donması (test linki), tek dokunuşla iptal, tahta payı, Jigo kemerde + seyrek göz kırpma, Parça kutusu sayı, tek Oyna düğmesi, 4 booster × 3 fikir (Codex), resme dalış geçişi, kayıp/devam/isim ekranları yeni dilde, kurdelesiz HUD başlığı — 16 Kasım. Açık: Zeyd booster fikirlerini, HUD başlığını ve saat kuralını seçecek; iPhone hissi
- ✅ PM_75 p23'te: değnek soluk + açıklama (hedefli arama), takılmada temasa kadar kayış (+ "tok", %6 sıkışma), koridor + yavaş açılı dalış (çizgi çizimi), yavaş makas/çekiç/değnek (yuvaya dönüş), süre çubuğu, menü üstü (Codex B; A/C `&ust=`), "Bölüm N" düğme ailesi — 16 Kasım. Açık: değnek kuralı kararı (PM/Zeyd); iPhone hissi.
- ✅ PM_76 p23'te: yay çizen kamera (Codex 4 açı, katmanlı, kenar boşluğu 0), koridor 1 sn + parallax + iz, paneller/seçim/menü giriş-çıkış animasyonu, ön yükleme (açılış 217→17 ms), değnek düzleştirme (`&degnek=eski` eski hâl) — 16 Kasım. Açık: panelleri önceden kurmak (tek 33 ms kare), iPhone hissi.
- ✅ PM_77 p23'te: eski koridor (3 sn) + doğrudan dalış, dalış adım adım (3,4 sn, nefesli; dokunuş 2×), tek karelik dalış sıçraması düzeldi, 3D diorama yayı `&gecis=yay` ile (kenar boşluğu 0) — 17 Kasım. Açık: yay için Zeyd onayı (ret → Codex ara açıları), iPhone hissi.
- ✅ PM_78 p23'te: yay orijinal menü resminin içinde (kamera resimden çözüldü, 1. kare menüyle birebir, Codex yalnız tamamladı), Zeyd'in 4 karesi durmadan (3,6 sn), yaklaşma yaya biniyor, kenar boşluğu 0 — `&gecis=yay` ile, 17 Kasım. Açık: Zeyd onayı (onay → varsayılan), iPhone hissi.
- ✅ PM_79 p23'te: yay varsayılan, 2× hızlı tek akış (≈ 2,85 sn, resimde 0,12 sn), `&yayhiz=` / `&resimbekle=` / `&gecis=eski` — 17 Kasım. Açık: iPhone hissi, plaka belleği.
- ✅ PM_80 p23'te: dalış tek zaman çizelgesi (yay → yaklaşma → bekleyişte çizgiler → geri çekilme, ≈ 4,4 sn), varyant `&dalis=b|c`, `&cizgihiz=` — 17 Kasım. Açık: Zeyd'in A/B/C seçimi, iPhone hissi.
- ✅ PM_81 + PM_82 p23'te (18 Kasım): live/ yolu, AppLovin MAX (anahtar bekliyor), sl1 telemetri (SQL 019 bekliyor), sl100 (100 bölüm, model v2), harita kapalı, rehberli 1. bölüm, R1–R4, yeni kazanma düğmeleri, 41–100 tabloları. Açık: sl100'ü live/'a yayın (PM onayı), Xcode + Mac, iPhone duman testi.
- ✅ PM_83 p23'te (18 Kasım): rehber eli seçenekleri `&el=a–d` + karartma + Jigo kutusu üstte, sandık ekonomisi (kazanma ekranında, Kont sandığı, zor bonusu, config'te), yeni altın para, Oyna düğmesi eski boyut, 41–100 Jiggle + adlar. Açık: Zeyd'in el seçimi, sl100 + yeni tablolar live/'a (PM onayı).
- ✅ PM_84 + PM_85 p23'te (18 Kasım): ipucu bölüm 1–3 (5 sn, ok + nabız parlama), son parça mesajı hatası düzeltildi, dalışta çizgiler = tahtanın kenarları, yeni rehber eli (p20 eldiveni + TASK41 hareketi + krem şerit ok), geçiş 3,3 sn. Açık: iPhone hissi, live/ paketi (PM_86).
- ✅ PM_86 p23'te (18 Kasım): çan eğrisi geçişler, çizgi→tahta tek nesne, tablo çerçeveye sabit, sandık her yere dokun, titreşim haritası, müzik adayları a–e, alt çubuk + Başarılar yeni çizim, sekme arka planı hatası. Açık: müzik seçimi (Zeyd), koridor parallax (ayrı katmanlı çizim gerekir), iPhone testi.
- ✅ PM_87 p23'te (18 Kasım): menü sekmeleri yan yana kayıyor (basma + parmakla kaydırma, referans oyunun hızı), dalışta resim basışta kaymıyor ve kamera hemen kalkıyor, kazan→sonraki devrinde resim titremesi düzeltildi
- ✅ PM_88 p23'te (19 Kasım): dalış sonundaki büyüme/dönme giderildi, açılış videosu sayfada (yükleme ekranı yerine), oyun stilinde yükleyici, sekmeler anında ve kesilebilir, koridor duruşları
- ✅ PM_89 p23'te (19 Kasım): çerçeve = tahta oranı, resim eşit ölçekli kırpım, dalış tahtaya iner (geri çekilme yok), buzlu saat barı (yeşil bar kalktı), Jiggles rafı + ödüllü bar. Açık: iPhone hissi, 6×7 kazan→sonraki ölçümü (sandık ekranı), avatar kilidi kararı.
- ✅ PM_90 p23'te (19 Kasım): PM_89 çerçevesi geri alındı (PM_88'e dönüş), buzlu bar sağdan sola, dalış sonu dalgalanması geri çekilmeye eşit yayıldı. Açık: iPhone hissi, menü uçuşu başında sağ alt köşe açığı (0,18 sn, PM_88'den beri).
- ✅ PM_91 (19 Kasım): dalış sonda yavaşlamıyor, resimde kalış yarıya (PM_92 ile p23'te).
- ✅ PM_92 p23'te (20 Kasım): dalışta hız kalkıştan varışa sürekli artıyor; `verify_build --send` kontrolleri sl100'e göre güncel.
- ✅ PM_93 p23'te (20 Kasım): takılmada lastik animasyonu (`&lastik=`), Koleksiyon'dan tekrar oynamada menü bozulması düzeltildi ve dalışla giriş. Açık: boşluklu takılmada temastaki tek 30 ms kare (PM_75'te de var), bölüm 1–3 ipucu sisteminin tek uzun karesi, iPhone hissi.
- ✅ PM_94 p23'te (20 Kasım): lastik takılmada hızlı çıkış, seviyeler `&lastik=1/1.5/2` (varsayılan 1.5). Bekleyen: Zeyd'in seviye seçimi (sonra kalıcı).
- ✅ PM_95 p23'te (20 Kasım): lastik 2 varsayılan; ses/müzik adayları + dinleme sayfası `p23/onizleme/sesler.html`. Bekleyen: Zeyd'in ses seçimi (sonra kalıcı + iOS müziği).
- ✅ PM_96 p23'te (23 Kasım): ses seçimleri kalıcı; lobi ve bölüm müziği ayrı (çapraz geçiş); yeni adaylar lobi n–q, bölüm r–w, fanfar d–g; kazanma ekranı fanfar vuruşlarına senkron. Bekleyen: Zeyd'in lobi/bölüm/fanfar seçimi, iOS'a iki müzik.
- ✅ PM_98 p23'te (23 Kasım): seçimler varsayılan; yeni bölüm müziği adayları A–G (A–D bizim beste); duraklatmada müzik %35; UI sesleri duyulur + panel/anahtar/pasif sesleri; dokunuş taraması 0 eksik. Bekleyen: Zeyd'in bölüm müziği seçimi; iOS'a iki müzik.
- ✅ PM_102 p23'te (23 Kasım): fanfar g + tınıları, lastik sesi sabit (20 takılmada 0,87 dB), kayma −1 dB, booster sesleri (3'er aday), koridor whoosh duyulur. Bekleyen: Zeyd'in seçimleri.
- ✅ PM_103 (24 Kasım): sesler kesinleşti, seçimler `ses.json`'da; iOS'a üç müzik gömülü (çevrimdışı), adaylar iOS dışında; `docs/SES_LISANSLARI.md`. Açık: iPhone'da dinleme.
- ✅ PM_104_EK (24 Kasım): iPhone Safari'de "Decoding failed" uyarısı; seçili sesler web'de ham örnek, her çözme hatası yakalanıyor (`audio_decode_fail`). Açık: iPhone'da deneme.
- ✅ PM_104 (24 Kasım): sayfa = oyun (uyuşmayan 0, Bugünkü seçim); booster olaylarında tek ses (makas, çekiç); kaydırma swoosh k–p; düğme toku a–g. Açık: Zeyd'in swoosh ve tok seçimi, telefonda dinleme.
- ✅ PM_106 (24 Kasım): Block Out sesi analiz edildi (`docs/art/pm106/BLOCKOUT_SES_ANALIZ.md`: sürüklerken ses yok, bırakmada tek tok, çıkışta ufalanma, perde artmıyor); çıkış sesi Block Out tarzı q (5 aday q–u, tek kayıt, sabit perde, kalkış sesi yok; `&cikisperde=1` deneme); zincir gerçek zincir kaydı (d–f, kesintisiz, hıza göre); lastik bütün takılmalarda tam (boşluksuzda %55'ti, kilitli parçada eksikti; 32 takılma ölçüldü); Ayarlar ve sekmelerde tek ses; dalış sonu ting kalktı. Açık: Zeyd'in seçimleri, telefonda deneme.
- ✅ PM_106_EK2 (24 Kasım): dinleme sayfası her yerde boştu (PM_105'te bir ipucundaki kesme işareti, "Durdur'daki", sayfanın tek betiğini durduruyordu). Artık her bölüm ayrı kuruluyor; biri bozulursa yalnız o "yüklenemedi" der. `Tools/webkit_sesler.js`: WebKit 390×844'te 25 bölüm kuruldu, sayfa hatası 0; Chrome'da ses çalan 24 bölümün 24'ü çaldı, çözme hatası 0 (Playwright WebKit'te Windows'ta Web Audio yok). Canlı p23'te.
- ✅ PM_106_EK (24 Kasım): testlerin Zeyd'in Chrome'unda gizlilik sekmesi ve mailto açması. Sebep: PlayMode'daki "her düğmeye bas" taraması Ayarlar'da Gizlilik ve e-posta düğmelerine basıyordu; editörde `Application.OpenURL` gerçek tarayıcıyı açıyor. Bütün dış bağlantılar `LinkAcici.Ac`'tan geçiyor: editörde ve `&test=1`'de açılmıyor, günlüğe "açılacaktı" yazıyor; gerçek oyunda açılıyor.
- ✅ PM_116 önizleme (27 Kasım): ani solmanın teşhisi (G1'in %12 gri + ışık geçişi + parlama, PM_86/111 ile son 0,17 sn'ye sıkışmış); `&renk=canli` (oyunda resmin kendi renkleri) ve `&renk=yavas` (solma bütün geri çekilmeye yayılıyor). Yayın yok (`docs/art/pm116/`).
- ✅ PM_115 önizleme (27 Kasım): 0,27 sn'deki dönme sıçraması giderildi (son 0,11 sn'de yumuşak duruş); dipte 30 FPS düşüşü yok (dalışta shader'ın görünmeyen hesapları atlanıyor). Yayın yok (`docs/art/pm115/`, `&pm115=0` eski hâl).
- ✅ PM_114 önizleme (26 Kasım): U1 varsayılan (`&u=0` vol 2). Tahtanın dış kenarı artık dipten sonra iki kalemle üst ortadan çevre boyunca çiziliyor ve iç çizgilerle geri çekilmenin %80'inde bitiyor (önce tek karede %87 geliyordu: çizim saati çizgiler bitince atlıyordu). Kalem uçları yumuşak açılıp kapanıyor; basış ve çizgi devri karelerindeki saat atlaması (sıçrama) giderildi. Toplam 1,60 sn. Bulundu, düzeltilmedi (PM kararı): 0,27 sn'de uçuştan yaklaşmaya geçişte dönmenin tek karede durması; dipte ekran kartı kaynaklı 5 kare 25–30 ms. Yayın yok (`docs/art/pm114/`, `&kenar=0` eski hâl).
- ✅ PM_113 önizleme (25 Kasım): `&u=1 / 2 / 3` ile resimde durma yerine geniş, yuvarlak U. Süre birebir vol 2 (1,60 sn), dip vol 2'nin bekleme ortasında (0,75 sn), %4 içeride. Hız dipte sıfırdan düz bir çizgiyle geçiyor: +0,3 → −0,3 0,20 / 0,31 / 0,41 sn, iki yan eşit. Gidiş B'nin şekliyle biraz hızlanıyor (×1,005 / 1,10 / 1,29); geri çekilmedeki kayma için çıkış ivmesi düzeltildi. Kenar boşluğu 0, ses boşluksuz; yayın yok (`docs/art/pm113/`).
- ✅ PM_112 önizleme (25 Kasım): vol 2 varsayılan; `&bungee=2 / 4 / 6` ile resimde durma yerine bungee dönüşü (durma yok, hız dipte bir kez sıfırdan geçiyor, ivme kesintisiz). B tabloya neredeyse durarak vardığı için frenleme tablonun içine taşındı (B tepesine kadar aynı); dönüş 0,09 / 0,13 / 0,16 sn, toplam 1,60 sn; kenar boşluğu 0, ses boşluksuz ve üst üste binmeden; yayın yok (`docs/art/pm112/`).
- ✅ PM_111 önizleme (25 Kasım): B varsayılan; resimde kalış 3 varyant (`&resimbekle=0 / 0.07 / 0.145`), toplam 1,81 → 1,52 / 1,60 / 1,67 sn; dönüşte köşe yok (kısa kalışta yumuşak kalkışlı geri çekilme), çizgiler varışta başlayıp geri çekilmenin %80'inde bitiyor, sesler üst üste binmiyor; yayın yok (`docs/art/pm111/`).
- ✅ PM_110 asıl amaç (25 Kasım): geri çekilmenin ekran hızı ölçüldü (ortalama 0,56 ekran boyu/sn); gidiş en az onun kadar hızlı: yay + yaklaşma 1,07 → 0,71 sn, toplam 2,18 → 1,81 sn. A = Zeyd'in 3. çizimi, B = geri çekilmenin tersi; kenar boşluğu 0; yayın yok (`docs/art/pm110/`).
- ✅ PM_110 ilk hâli (25 Kasım): dalış hızı 3. çizim (neredeyse tepe hızında kalkış, %8–%55 düz plato, %62 tepe, %82'ye dik iniş, %50 → %55 hafif artan son); yay + yaklaşma 1,07 sn (PM_109'la aynı çıktı); kenar boşluğu 0; yayın yok, yerel dal `pm108-onizleme` (`docs/art/pm110/`).
- ✅ PM_109 önizleme (25 Kasım): dalış hızı 2. çizim (düşük kalkış + dik tırmanış, %10–%72 uzun yüksek plato, geç iniş, PM_108'in son hızı); yay + yaklaşma 1,19 → 1,07 sn; kenar boşluğu 0; yayın yok, yerel dal `pm108-onizleme` (`docs/art/pm109/`).
- ✅ PM_108 önizleme (25 Kasım): menü → bölüm dalışı Zeyd'in hız çizimiyle (yay + yaklaşma 1,5 → 1,2 sn; başta orta hız, ortada tepe, sonda sabit), uçuş başındaki sağ alt köşe boşluğu 0; yayın yok, yerel dal `pm108-onizleme` (`docs/art/pm108/`).
- ✅ PM_107 (25 Kasım gece): ses tablosu varsayılan; zincir kayarken de; tam miksaj (kanallar, kısma, miksaj kopyaları, sınırlayıcı, dalış havası; 7 senaryo kaydı `docs/art/pm107/miks/`); görsel denetim ve düzeltmeler (koleksiyon detayı, kartlar, kaydırma donması, alt çubuk, altın, rozet, küçük yazılar).
- ✅ PM_105 (24 Kasım): zincirli parçada lastik düzeldi (uçlar arası fark 0,76 → 0 hücre, GIF `docs/art/pm105/zincir_once_sonra.gif`); zincir, zincir gerilme, kilit dokunma, kilit açılma, patlama, kırmızı duvar sesleri (3'er aday, varsayılan a); bütün düğmeler Durdur'un toku (tek kayıt), eski "çıt" silindi. Açık: Zeyd'in ses seçimleri, telefonda deneme.
- ✅ PM_101 (23 Kasım): AppLovin MAX → Google AdMob (UMP + ATT, test/gerçek kimlik ayrımı, test cihazı, Ad Inspector, gizlilik sayfası, app-ads.txt adımları). Bekleyen: app-ads.txt kök deposu, AdMob GDPR mesajı, Mac'te pod install.
- ✅ PM_100 p23'te (23 Kasım): kazanma tınıları (aynı ritim, 5 çalgı); takılma/kayma ayrıldı (kalkış + bonk); efektler yükseldi, müzik −3 dB, `&sfx` `&muzikses`; geçiş sesleri 3'er aday. Bekleyen: Zeyd'in seçimleri; elle temasta çift takılma sesi (PM kararı).
- ✅ PM_99 p23'te (23 Kasım): bölüm müziği E (A/B 64 sn); yumuşak çıkış adayları f–j; çarpma duyulur; son parça sesi yok; kazanma ekranı her vuruş bir öğe, 7/5 vuruş A/B. Bekleyen: Zeyd'in çıkış ve 7/5 seçimi.
- ⏳ Build +6,9 MB (efekt kareleri sıkıştırılmamış) — doku sıkıştırma kararı PM
- ⏳ PM_60 doğrulanmadı: kombo rozeti, `drag` telemetrisi, sesler, iPhone
- ⏳ `017_tutorial_events.sql` — PM uygular
- ⏳ Tutorial adım 3'te yanlış yön yok (A her yönden çıkıyor) — PM kararı
- ✅ `HardestLevelStillUnderTwoSeconds` → Perf; normal batch dışında, sınır aynı
- ⏳ Fiske/sürükleme telemetrisi `MoveRow.INPUT_COL=false`; sütun hazır olunca açılacak. `017_tutorial_events.sql` hazır, uygulanmadı
- ⏳ `docs/sql/016_continue_select.sql` (continue_events 401) — Zeyd "çalıştır" deyince

- ✅ ZeydBot v1: 30 bölümle kuruldu, oturum 3 sınavını geçti (sıra 0,99)
- ✅ Tasarımcı ajan yöntemi: Z31–Z40, 10 bölümün 8'i 8+ puan
- ✅ Yeni metrikler: M13 anahtar parça anı, M14 bomba çeşitliliği, M15 süre gerilimi
- ✅ Supabase: moves tablosu, 007 (touch/pause/puan); kayıptan sonra puan sorusu düzeltildi
- ✅ Telefondan Claude Code'a mesaj (Remote Control) çalışıyor
