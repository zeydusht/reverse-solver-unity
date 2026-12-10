# PM_138_sonuc1: Codex eleştirisi (sonuc)

- Tarih: 2026-12-10 02:50 · süre 170 sn · Codex çıkışı 0 · token 90.065
- Girdiler: docs/PM_MESAJ_138.md, docs/ZEYDIN_GOZU.md, docs/qa/ekip/PM_138/codex_ek.md,docs/qa/ekip/PM_138/kor_izleyici.md,docs/perf/pm138/OLCUM.md, 40 kare (docs/qa/ekip/PM_138/elestiri)

## Eleştiri (Codex, değiştirilmeden)

1. [KRİTİK] Menüden bölüme giriş ve zaferden sonraki bölüme geçiş, 20 ms kare hedefini karşılamıyor. — Gerekçe: Dokunma anındaki kod hızlansa da WebGL’de oyun kareleri menüden girişte 29–34 ms’ye, zaferden sonraki geçişte beş koşunun birinde 35 ms’ye ulaşıyor ve TestFlight 14 için iPhone ölçümü sunulmuyor (Kanıt: OLCUM.md, PM_MESAJ_138.md §1)
2. [KRİTİK] Değnek dersi her ölçülen oynama tarzında 15 saniyeyi aşıyor, zincir dersi de yavaş oyuncuda bu sınırı geçiyor. — Gerekçe: Değnek gösterimi 15,3–18,0 sn, yavaş oyuncunun toplam bölüm süresi 64,3–65,3 sn ve yavaş zincir gösterimi 18,3–18,5 sn sürüyor (Kanıt: codex_ek.md §2.3 ve §2.5)
3. [ÖNEMLİ] Değnek dersi oyuncuya ayrı bir onay adımı bekletiyor ve değneği kendi başına uyguladığını doğrulamıyor. — Gerekçe: Ekranda “Bir bölge seç, sonra onayla” yazarken rehberli dokunuş etkiyi otomatik başlatıyor, kör izleyici bir “Değiştir!” onayı tarif ediyor ve bağımsız denemede yalnız değneğin seçildiği görülüyor (Kanıt: B_L25_k06–k07, B_L25_k11–k12, codex_ek.md §2.5, kor_izleyici.md §25)
4. [ÖNEMLİ] Zincir ve değnek derslerinde kırmızı geri bildirim, hamlenin neden takıldığını tek başına anlatmıyor. — Gerekçe: Zincirde kırmızı parlama birleşim yerinin üstünü kaplıyor ve kör izleyici takılan yeri yazı gelince anlıyor, değnekte ise takılmanın nedenini tam söyleyemiyor ve düzleşen kenarları ancak iki kareyi karşılaştırınca fark ediyor (Kanıt: A_L07_k04–k05, C_L07_k04, B_L25_k03–k04, B_L25_k07–k10, kor_izleyici.md)
5. [ÖNEMLİ] İlk bölümde Jigo’nun girişini ilerletmek için ekrana dokunmak gerektiği kolayca gözden kaçıyor. — Gerekçe: Giriş kutusunda yalnız hikâye yazıyor ve tek dokunma işareti kutunun hemen altında, karartılmış zemindeki küçük ve soluk el (Kanıt: A_L01_k01–k02, ZEYDIN_GOZU.md §3)
6. [ÖNEMLİ] Yardımların hızlı fiske, düz itiş, yavaş çekme ve sabırsız dokunuşta fark edildiği doğrulanamıyor. — Gerekçe: Kareler yalnız düz itişten örnekler veriyor ve ölçüm, hareket tarzı başına yardımın kaç hamlede hiç görünmediğini, bırakıştan sonra kaç ms kaldığını ve hangi opaklıkta çizildiğini içermiyor (Kanıt: KARELER.md, codex_ek.md, ZEYDIN_GOZU.md §2)
7. [ÖNEMLİ] 664’te zincirin kaydırma yönergesi dolu tahta sıralarına, değneğin ilk yönergesi de yukarı çıkış şeridine biniyor. — Gerekçe: Zincir kutusu üstteki parçaların bir bölümünü kapatıyor ve değnek kutusunun sağ ucu, elin gösterdiği açık renkli yolun içine giriyor (Kanıt: C_L07_k03, D_L25_k01–k02)
8. [ÖNEMLİ] Kazanma ekranındaki boşluk ölçümü, 664’te sandık başlığıyla Jigo balonunun çakışmasını ve altın efektlerin sayaçları örtmesini yakalamıyor. — Gerekçe: 25. bölümde “Sandık!” balonun üst kenarına biniyor, 7 ve 25’te altın parçalar sayaçların önüne geliyor ve 30’da soluk “Dokun!” sandığın yanındaki çağrıyı tekrarlıyor (Kanıt: C_L07_k13, D_L25_k15, A_L30_k04, codex_ek.md §2.4)
9. [ÖNEMLİ] Ders tahtasının NORMAL hâliyle aynı kaldığı ve ikinci zincirin yardımsız çıkarıldığı karelerle doğrulanamıyor. — Gerekçe: Kare dizininde aynı bölüme ait NORMAL eşleri bulunmuyor ve 7’de 13 parça ile altın zincir hâlâ tahtadayken gösterilen sonraki hamle üst sıradan tek bir parça çıkarıyor (Kanıt: KARELER.md, A_L07_k10–k11, ZEYDIN_GOZU.md §9)
10. [KÜÇÜK] Tekrarlanan “Harika!” övgüsü, özellikle değnek dersinde oyuncunun neyi başardığını açıklamıyor. — Gerekçe: Aynı övgü 1, 7, 25 ve 30’un zafer ekranında görülüyor, 25’in dersinde kenarlar düzleşmeden çıkıyor ve karelerdeki bölüme özgü karakter sözü “25 tablo kurtuldu!” bilgisini veriyor (Kanıt: A_L01_k15, A_L07_k13, A_L30_k04, B_L25_k07–k10, B_L25_k15)

## Cevaplar (yapımcı: Claude Code)

1. — RET (kısmen): "oyun max" Unity'nin kare süresi (deltaTime). Aynı koşularda tarayıcının en uzun karesi 17–19 ms (S1); dokunma karesindeki oyun kodu 7,5 ms. 29–31 ms önceki ölçümde de vardı (bir vsync atlaması). S5/S6'daki 33–48 ms sayfa karelerinde oyun kodu yok (Chrome sunum kısması, PM_137 izi). Bölüm kurulumu (17–27 ms) hiçbir uzun karede yok. Kodlu tek uzun kare, ders bölümünün ilk ders adımı (9–12 ms). PM_138 §1'e göre son söz TestFlight 14 perf satırlarında; RAPOR'da PM'e soru.
2. — KABUL (kısmen) + RET (yavaş oyuncu):
   - Değnek denemesinden sonraki açıklama 0,3 sn erken geliyor: kırmızının iki yanıp sönmesi bitince 1,0 sn sessizlik, sonra yazı; bu sırada kırmızı yerinde duruyor (#4 ile birlikte). İlk denemede 0,6 sn kısaltılmıştı, ama yanıp sönme bittikten 0,7 sn sonra yazı geldiği için ZEYDIN_GOZU §3 kuralına aykırıydı; geri alındı. Build 10 ölçümü RAPOR'da.
   - 7'nin gösterimi hızlı, düz ve sabırsız oyuncuda ≤ 15 sn.
   - Yavaş oyuncu, okumada 1,2 sn bekleyen ve her hamlesi 2,6 sn süren testçi tarzı. 7'de gösterimi PM_137'de 19,9 sn idi, şimdi 18,3 sn.
   - 25'te yavaş oyuncunun bölümü 68,7 sn'den 64 sn'ye indi. Kalan süre bu tarzın serbest hamleleri (~36 sn) ve uygulamada kendi seçtiği değnek (~7 sn).
   - Bölümün parça sayısını değiştirmek bu görevin kapsamı dışında → PM'e soru.
3. — KABUL: Derste değnek seçilen bölgede hemen çalışıyor. Bu yüzden ders sırasında başlığın alt yazısı "Bir bölge seç" oldu, "sonra onayla" kalktı. Uygulamadaki onay düğmesi aynen duruyor; kör izleyici onu uygulama karelerinden doğru okudu.
4. — KABUL (25) / RET (7):
   - 25: Açıklama yazısı kırmızı hâlâ ekrandayken geliyor (yanıp sönme 0,9 sn, ardından 1,0 sn sessizlik; kırmızı 2,2 sn ekranda). Takılma ve nedeni aynı karede görünüyor.
   - 7: Zincir dersindeki kırmızı, PM_137'de kör izleyicinin "ilk bakışta fark ediliyor" dediği görünüş. Kural iki derste de geçti.
   - Kırmızının nedeni kendisinin göstermesi yeni bir tasarım işi → PM'e soru.
5. — RET: 1. bölümün girişi bu görevde değişmedi. "Selam ben Jigo" adımı ZEYDIN_GOZU §3'teki karartma ve dokunma işaretiyle aynı (PM_131'de onaylandı). Testçinin tarzlarının hepsi bu adımı geçti; yutulan dokunma 0.
6. — RET: Testçi 7 ve 25'i 4 tarzla (hızlı, düz, yavaş, sabırsız), 1, 5, 12 ve 30'u düz ve sabırsız tarzla, iki boyda oynadı. Hepsi kazandı; yutulan dokunma 0, istisna 0, yerleşim denetimi 0 (run.json). Eleştiri karelerinde yalnız düz itiş var, çünkü kare sınırı 40.
7. — KABUL:
   - Kutunun kaçındığı yol alanı çerçevede bitiyordu; ekranın kenarına kadar uzatıldı, aydınlık şerit gibi.
   - 7'nin "Bunu sağa kaydırmayı dene" adımına 664'te tahtanın üstünde tek satır seçeneği eklendi.
   - Kontrol build 10 karelerinde, RAPOR'da.
8. — RET: Kazanma ekranındaki sandık balonu, altın parçacıklar ve "Dokun!" PM_137'den beri aynı. Bu görevde kazanma ekranı için PM'in istediği iki ölçü vardı, ikisi de geçti:
   - başlık ile kutular arası ≥ 8 pt: 165 / 157;
   - Menü ile çubuk arası ≥ 16 pt: 664'te 575,4 / 591,4.
9. — RET:
   - 7'nin uygulamasında ikinci (turuncu) zincirli çift oyuncunun kendi hamlesiyle çıkıyor (k11–k12; kör izleyici de böyle anlattı).
   - Ders tahtası seviye verisi; bu görev seviye dosyasına dokunmadı.
10. — RET (KÜÇÜK): Zafer başlığı ve "25 tablo kurtuldu!" PM'in önceki kararları. Dersin içindeki "Harika!" PM_138 §2.3'te zamanı istenen övgü.
