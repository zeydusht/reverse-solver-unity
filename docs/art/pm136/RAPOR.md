# PM_136 raporu (8 Aralık 2026, gece)

**Durum: BİTMEDİ: mağaza yayını ve TestFlight YAPILMADI.** Geçiş hedefi (§1.4) tutmadı. Son kalite turunda Codex 1 KRİTİK + 3 kabul edilen ÖNEMLİ buldu. PM_136 §3'e göre durdum.

## Linkler
- **Önizleme (bu gecenin build'i):** https://zeydusht.github.io/reverse-solver-unity/p136/?lang=tr (build 5; canlı doğrulama 4/4)
- **Mağaza (değişmedi, PM_130 hâli):** https://zeydusht.github.io/reverse-solver-unity/magaza/
- **TestFlight:** yüklenmedi. iPhone'daki 1.0.0 (12) olduğu gibi duruyor. Güncelleme yok.
- `live/` içeriğine dokunulmadı.

## Önce / sonra (tek satır)
**1×:** en uzun kareler build 1 → 5: çıkış→menü 217→47 ms, kaybet→menü 79→50, sandık 365→124, ödül→menü 67→43; aynı bölümden menüye dönüş 48→17 (hedefte). **4×:** 591–1150 → 150–330 ms. **Hedef tutmadı:** yeni bölümden menüye dönüşte her seferinde 34–41 ms, oturumun ilk menüsü 43–50, yeni bölüm kurulumu 27–30 ms.

Ayrıntı: `docs/perf/pm136/OLCUM_ONCE.md`, `docs/perf/pm136/OLCUM_SONRA.md`.

## Ne yapıldı
- **Geçişler:**
  - Koleksiyon kartları karelere bölündü.
  - Sayfalar geçişten sonra kuruluyor.
  - Kayıt ve gönderimler geçişten sonra yapılıyor (sıra ve içerik aynı).
  - Eski dünya karelere bölünerek siliniyor.
  - Tablo çözme sessiz kareyi bekliyor.
  - Menü, kazanma ekranı ve ses önceden ısıtılıyor.
  - Web'de günlük satırları yığın izi toplamıyor.
  - Tam liste: OLCUM_SONRA "Ne düzeltildi".
- **Gizli FPS göstergesi:** Ayarlar'da sürüm yazısına **5 kez** dokun, köşede FPS, en uzun kare ve son geçiş çıkar. Web'de linke `&fps=1` eklemek de açar.
- **`perf` olayı:** her geçişte sl_events'e akış adı, en uzun kare, >20 ve >33 ms kare sayısı gidiyor.
- **iOS ayarları:**
  - 60 FPS her saniye yeniden isteniyor.
  - Artımlı GC açık.
  - 30'a düşüren ayar yok.
  - iOS 1.0.0 (13) için kod hazır: uygulama kendi gömülü bölümlerini okur, böylece `live/` güncellenmeden yeni dersler gelir (`live/` güncellense 1.0.0 (12)'nin dersleri bozulurdu). iOS build'i alınmadı.
- **Değnek (25):** Takılan çıkıntının kırmızısı ekranda 1,3–1,7 sn kalıyor. Değişen çıkıntılar 1 sn %115 büyüyüp iniyor.
- **Zincir:** Her zaman üstte. Zincirsiz bir parçanın çıkıntısının üstünden geçen halkalar ince ve yarı saydam. `&zinciralt=1` kaldırıldı. Önce/sonra: `docs/qa/ekip/PM_136/ekran/zincir_once_sonra.png` (7, 12, 30).

## Neden durdum (kalanlar)
1. **Yeni bölümü kazanıp menüye dönünce her seferinde 1–2 kare 34–41 ms.** Oyuncunun en sık yolu bu. Menü her dönüşte yeniden kuruluyor: aynı bölümden dönünce 5–6 ms, yeni bölümden sonra ≈ 30 ms. Çözüm: menüyü bölüm sırasında gizli ve canlı tutmak (PM §1.3 "menüyü hazır tut"). Bu gece kapanmadı.
2. **Oturumun ilk menüsü** 43–50 ms. **Yeni bölümün kurulumu** 27–30 ms. **İlk açılışta ilk bölüm girişi:** 7–8 kare 21–43 ms.
3. **Seyrek 120–380 ms'lik tek kareler** build 1'den beri var. Oyun kodunun dışında, kaynağı bulunamadı.
4. **4× yavaşlatmada** Chrome boşta bile 20–30 FPS veriyor. Hedef (0 kare >33 ms) bu ölçümle ulaşılamaz. Sayılar OLCUM_SONRA'da.
5. **Codex ÖNEMLİ (kabul):**
   - Değnekte kırmızı ve şekil değişimi "yakından bakınca" seçiliyor.
   - Zincirin altındaki tokmak "dikkatle bakınca" görünüyor.
   - 390×664'te "Durdur" yazısı alttan birkaç px kesik; ders kutusu tahtanın alt çerçevesine biniyor. İkisi PM_136'dan önce de vardı.

## Değnek ve zincir: kör izleyici
- **7 (zincir): GEÇTİ.**
  - "Zinciri gördün mü, hangi parçalar bağlı?" → "Evet": iki çifti doğru gösterdi.
  - Tokmak: "kısmen, dikkatle bakmazsan fark edilmiyor."
  - Kural: "Zincirle bağlı iki parça birlikte hareket eder; biri takılırsa ikisi de kalır, önce takılanın yolunu açmak gerekir."
- **25 (değnek): ilk karelerle KALDI, düzeltilmiş karelerle GEÇTİ (sınırda).**
  - Testçi kırmızıdan önce kare almıştı, izleyici kırmızıyı hiç görmedi. Araç düzeltildi (takılmadan 0,8 sn sonra ve değnekten 1–2 sn sonra kare). EK2 kuralı gereği oyunda ek tur yapılmadı.
  - "Parça neden takıldı?" → "kırmızı parlama tam sol çıkıntının üstünde; yan komşularla kenar şekilleri kilitlendiği için çıkamadı" (doğru, "yazı söylemedi, ben çıkardım").
  - "Değnek neyi değiştirdi?" → "seçilen bölgedeki parçaların çıkıntı/oyuk şeklini" (doğru, önceki kareyle karşılaştırarak).
- Ayrıntı: `docs/qa/ekip/PM_136/kor_izleyici.md`.

## Ekip ne buldu?
| madde | sonuç |
|---|---|
| Yeni oyuncu testi: 1, 5 (sandık), 7, 12, 25, 30 × düz + sabırsız, 390×844 ve 390×664 | 24/24 kazandı. Hata, yutulan dokunuş, yerleşim çakışması, eksik harf, erken geçen ve tempo KRİTİK: 0. Metin aralığı en az 1,08 sn. |
| Codex plan eleştirisi (9 madde) | `docs/tartisma/PM_136_plan.md` |
| Codex sonuç eleştirisi (10 madde) | 1 KRİTİK (geçiş hedefi), 8 ÖNEMLİ (3'ü kabul, 5'i kapsam dışı ret), 1 KÜÇÜK. `docs/tartisma/PM_136_sonuc1.md` |
| Kör izleyici 7 / 25 | GEÇTİ / ilk karelerle KALDI, düzeltilmiş karelerle GEÇTİ |
| EditMode testleri | 981 test: 979 geçti, 2 atlandı. Tek kırmızı eski bir kontroldü (iOS build numarası 12 bekliyordu, 13 yapıldı); düzeltildi, ilgili 36 test yeniden geçti. |
| verify yerel / canlı p136 | yerel 4/4, canlı p136 4/4 (açılış 40/40, K1 12/12, PC FPS 59.9, kart). `--send` ve §4.4 uçtan uca veri kontrolü §4 kapsamında olduğu için yapılmadı. |

## Zeyd'in sabah iPhone testleri (Safari, p136 linki)
TestFlight yüklenmediği için testler Safari'de, p136 linkiyle yapılır.
1. **Geçişler:**
   - Linki aç, bir bölüm oyna ve kazan, menüye dön. 3 kez, hep yeni bölümle.
   - Sonra bir bölümden Durdur → Menü ile çık.
   - Takılma hissediyor musun?
2. **FPS göstergesi:**
   - Ayarlar'da en alttaki sürüm yazısına 5 kez dokun. Köşede FPS ve "en uzun kare" çıkar.
   - Ya da linkin sonuna `&fps=1` ekle.
   - Bir geçişten sonra üçüncü satırdaki sayıyı not et.
3. **Değnek:** https://zeydusht.github.io/reverse-solver-unity/p136/?lang=tr&icerik=gomulu&lv=25 → İtince takılan çıkıntı kırmızı mı, değnekten sonra değişen çıkıntılar büyüyüp iniyor mu?
4. **Zincir:** https://zeydusht.github.io/reverse-solver-unity/p136/?lang=tr&icerik=gomulu&lv=7 → Zincir ve altındaki parçanın tokmağı görünüyor mu?
5. **Sandık:** https://zeydusht.github.io/reverse-solver-unity/p136/?lang=tr&icerik=gomulu&lv=5 → Kazan, sandığa dokun, ödülden menüye dön.

**Düşük Güç Modu:** iPhone'da açıksa iOS oyunu 30 FPS'e kilitler. Teste başlamadan Ayarlar → Pil'den kapat.

## PM'e sorular
1. **Menüyü bölüm sırasında canlı tutmak:** Kalan en büyük takılmanın çözümü bu. Ayrı görev mi?
   - Tahmin: 1 gece.
   - Risk: bellek, menünün güncel kalması.
2. **4× ölçüt:** Chrome 4× boşta bile 33 ms'yi aşıyor. Hedef yerine gerçek iPhone'dan gelen `perf` satırları mı kullanılsın?
3. **Yayın:** Geçiş hedefi tutmadan internal TestFlight'a izin verilsin mi?
   - Zeyd'in kendi iPhone'unda denemesi için.
   - Kod hazır (1.0.0 (13)); onay gelince build ve yükleme ≈ 30 dk.
4. **Kapsam dışı Codex maddeleri:**
   - Zincir dersinde ilk itişin işareti ve "Parça" sayacı.
   - "Harika!"nın zamanı.
   - 664'te "Durdur" yazısı.
   - Ayrı iş mi?
5. **Ölçüm aracı:**
   - Yeni oyuncu testçisi artık takılmadan ve değnekten sonra da kare alıyor.
   - Kör izleyicinin önceki "KALDI" sonuçlarından bazıları bu yüzden olabilir (PM_133_EK 25).

## Codex
- 2 çağrı: plan 99 sn, sonuç 228 sn.
- Kayıt: `docs/tartisma/codex_cagrilar.csv`.

## Süre
- Hedef ≤ 4 saat. 00:35'ten 05:23'e kadar sürdü.
- Uzamasının nedenleri:
  - 5 build;
  - her ölçüm ≈ 25 dk;
  - paralel GPU testlerinin takılması.
