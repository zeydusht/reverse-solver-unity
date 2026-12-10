# PM_138 raporu (10 Aralık 2026)

**Durum:**
- §1–§3 yapıldı.
- p138 önizlemesi build 12.
- TestFlight 1.0.0 (14): aşağıda "Linkler".
- PM kararı (10 Aralık, `docs/PRODUCT.md`): 14 gider. Değnek gösterimi için kabul bandı ≤ 16 sn. Geçişlerde son söz iPhone `perf` satırlarında.
- `magaza/` ve `live/` değişmedi. External yok, App Store Connect'e dokunulmadı.

## Linkler
- **Önizleme:** https://zeydusht.github.io/reverse-solver-unity/p138/?lang=tr (build 12)
- **TestFlight 1.0.0 (14):** _(yükleme satırı aşağıda güncellenir)_

## Önce / sonra: en uzun kare (1×, başsız Chrome, gerçek GPU)

| akış | önce: sayfa / o karedeki oyun kodu | sonra |
|---|---|---|
| menü → bölüm (`a_menu_bolum`) | 17–18 ms / 16 ms | **17–19 ms / 7,5 ms** |
| oturumun ilk dalışı (`a_menu_yeni_bolum`) | 37–39 ms / 12–19 ms | 20–48 ms / 10–11 ms (uzun karelerde kod yok) |
| kazan → Devam → sonraki bölüm (`b_kazan_sonraki`) | 37–41 ms / bölüm kurulumu 17–27 ms tek karede | 17–40 ms / bölüm kurulumu hiçbir uzun karede yok |

Ayrıntı: `docs/perf/pm138/OLCUM.md`.
- Sayfanın oyun kodu olmayan 33–48 ms kareleri başsız Chrome'un sunum kısması (PM_137 izi).
- Kodlu tek uzun kare, ders bölümünün ilk ders adımı (9–12 ms).

## Ne yapıldı
**§1 geçişler**
- Bölüm, dalışın içinde adım adım kuruluyor. Karede en çok 4 ms harcıyor ve örtü kapanmadan bitiyor.
- Kayıtlar (PlayerPrefs) geçiş sırasında bekliyor, ilk boş karede yazılıyor.
- Oturumun ilk dalışı, bölüm içinde parmak yokken bir kez ekran dışında ısıtılıyor (11–12 ms, sessiz bir karede).
- Basılı düğme resimleri ısınma listesine girdi.
- Ders kutusu tek kalıcı yazıyla ölçülüyor. Yer araması yalnız o satıra dokunan şeylerle deniyor (aynı sonuç, daha az iş).

**§2**
1. **664'te ders kutusu:**
   - Tahtanın üstünde yer yoksa kısa, tek satırlık metin çıkıyor (7 giriş, 7 deneme, 25 ilk adım, 25 "sıkışık").
   - Yolu ve el ortayı kaplıyorsa daha kısa satır yolun yanına kayıyor ("Bunu kaydır.").
   - 844'te metinler aynı.
2. **Zincir tokmağı:** Zincirde olmayan bir parçanın tokmağının üstünde halkalar görünmüyor (opaklık 0).
3. **"Harika!":** Çıkıştan 0,30–0,32 sn sonra geliyor. 7'nin gösterimi 13,2–13,8 sn.
4. **Kazanma ekranı:**
   - Başlığın harfleri kutuların 8 pt altında (165 / 157).
   - Menü, çubuğun 16 pt üstünde (844: 739,9 / 755,9; 664: 575,4 / 591,4).
5. **Değnek dersi (25):**
   - 4 metin 3'e indi; değnek, seçilen bölgede hemen çalışıyor.
   - Ders sırasında başlığın alt yazısı "Bir bölge seç" (onay adımı yok).
   - Denemeden sonraki açıklama, kırmızının iki yanıp sönmesi bitince 1,0 sn sessizlikten sonra geliyor; kırmızı bu sırada yerinde duruyor.
   - Gösterim 23,7–28,5 sn'den **15,2–15,6 sn**'ye indi (yavaş oyuncu 17,7–17,8).
   - Yavaş oyuncunun bölümü 68,7 sn'den 64,8–65,0 sn'ye indi.
   - Uygulamanın başında artık tek kutu var. Önce "ne zaman" satırı geliyor, 3 sn sonra "Mesela bunu kaydır."
6. **Ders kutularının kaçındığı yol** artık ekranın kenarına kadar uzanıyor (aydınlık şerit gibi). Kutu, tahtanın dışındaki şeride de binmiyor.

## Ekip ne buldu?
| madde | sonuç |
|---|---|
| Yeni oyuncu testi, build 12 | _(aşağıda güncellenir)_ |
| Kör izleyici 7 | **GEÇTİ.** "Zincirle bağlı iki parça birlikte hareket eder; ikisinden biri takılırsa ikisi de kalır, bu yüzden önce takılan yolu açıp sonra çifti birlikte çıkarmak gerekir." Yabancı tokmak zincirin arasından görünüyor. |
| Kör izleyici 25 | **GEÇTİ.** "Sihirli Değnek, birbirine kilitlenip parçayı sıkıştıran bir bölgenin kenarlarını düzleştirir." Uygulamadaki iki kutuyu yazdı → düzeltildi. |
| Codex plan eleştirisi (10 madde) | `docs/tartisma/PM_138_plan.md` |
| Codex sonuç eleştirisi 1 (10 madde) | 2 KRİTİK, 7 ÖNEMLİ, 1 KÜÇÜK. **Kabul:** #2 (kısmen), #3 (değnek onay yazısı), #4 (25'te kırmızı ve yazı birlikte), #7 (kutu yola biniyordu; 7 denemesi tek satır). **Ret:** #1 (son söz iPhone, PM onayladı), #2'nin yavaş oyuncu kısmı (PM onayladı), #5, #6, #8, #9 ve #10 (kapsam dışı ya da kanıt `run.json`'da). Ayrıntı: `docs/tartisma/PM_138_sonuc1.md`. |
| EditMode testleri | 995 test: 993 geçti, 0 kaldı, 2 atlandı. |
| verify | _(aşağıda güncellenir)_ |

**Kör izleyicinin 4 cevabı (25):**
1. Değnek, sıkışan bölgenin kenarlarını düzleştiriyor.
2. Parçanın takıldığını karelerden (kırmızı) anladı, nedenini tam söyleyemedi.
3. k10'da kenarların düzleştiğini k07 ile karşılaştırınca gördü.
4. Uygulamada iki kutu aynı anda çıkıyordu → düzeltildi.

## Zeyd'in telefonda bakacağı 3 madde (TestFlight 14)
1. **Menü → bölüm, 3 kez:**
   - Ayarlar'da sürüm yazısına 5 kez dokun. Köşede FPS ve "en uzun kare" çıkar.
   - Menüden 3 kez bölüme gir. Takılma var mı? En uzun kare 20 ms'nin altında mı?
2. **Kazan → "Devam" → sonraki bölüm:** Bölüm açılırken takılma ya da donma var mı?
3. **Zincir 7, tokmak:** Zincir başka parçanın tokmağının arkasından geçiyor gibi mi? Tokmak tam görünüyor mu? "Harika!" parça çıktıktan hemen sonra mı geliyor?

## PM'e sorular
1. **Değnek dersinde kalan ~0,5 sn:** ZEYDIN_GOZU §3 (≥ 1,0 sn yazısız), PM_133 (2 yanıp sönme) ve PM_136 (değnek etkisi 2,25 sn) kurallarından geliyor. PM kararı 10 Aralık: kabul bandı ≤ 16 sn. Kapandı.
2. **Ders bölümünün ilk ders adımı (9–12 ms tek karede):** 14'ün `perf` satırları gösterirse ders ışığını karelere bölmek ayrı görev olur.
3. **Zincirli parçaların kendi tokmakları:** Kör izleyici, zincirin altındaki kendi kenar tokmaklarının "pek seçilmediğini" yazdı. Karar yalnız yabancı tokmak içindi; bunlar da gizlensin mi?
4. **Codex'in kapsam dışı maddeleri (backlog):**
   - 1. bölüm girişindeki dokunma işareti soluk;
   - kazanma ekranındaki sandık balonu ve parçacıklar;
   - zincir kırmızısı takılmanın nedenini göstermiyor.
5. **664'te diğer ders adımları** ("Önce bunun yolunu aç", "Şimdi ikisi birlikte" vb.) hâlâ tahtanın karartılmış boş kısmında. Kurala göre boş ve karanlık bölge serbest; bunlar da tek satıra geçsin mi?

## Codex
- Bu görevde çağrılar: plan 90 sn, sonuç 1 170 sn. Toplam 4 dk 20 sn.
- Kayıt: `docs/tartisma/codex_cagrilar.csv`.
