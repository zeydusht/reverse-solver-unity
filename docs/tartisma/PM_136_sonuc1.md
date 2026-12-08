# PM_136_sonuc1: Codex eleştirisi (sonuc)

- Tarih: 2026-12-08 04:57 · süre 228 sn · Codex çıkışı 0 · token 96.319
- Girdiler: docs/PM_MESAJ_136.md, docs/ZEYDIN_GOZU.md, docs/qa/ekip/PM_136/codex_ek.md,docs/qa/ekip/PM_136/kor_izleyici.md, 37 kare (docs/qa/ekip/PM_136/elestiri)

## Eleştiri (Codex, değiştirilmeden)

1. [KRİTİK] PM_136’nın geçiş akıcılığı yayın eşiğini geçemedi. — Gerekçe: Chrome 1× ölçümünde ilk bölüm girişi 210 ms ve ilk kazanma ekranı 123 ms sürdü, kazanıp menüye dönüşte 20 ms’yi aşan kare sayısı 10’dan 15’e çıktı ve ekte 4× ile dersten menüye dönüş sonuçları eksik. (Kanıt: codex_ek.md §1, PM_MESAJ_136.md §1 ve §3)
2. [ÖNEMLİ] Düz itişte yol şeridi her hamlede zamanında seçilemiyor. — Gerekçe: 390×844’te 1. bölümde 7 itişin 1’inde şerit ilk 250 ms’de çizilmedi ve kör izleyici 7’de şeridi soluk buldu, ölçümde ise tamamen görünmeyen hamle sayısı, bırakış sonrası 300 ms kalıcılık, opaklık ve el, ışık, ok için hareket tarzına göre sonuçlar eksik. (Kanıt: codex_ek.md §2, kor_izleyici.md §7, L05_k02–k03, L07_k03–k07)
3. [ÖNEMLİ] Değnek dersinde takılan kenarı ve değişen şekli tek bakışta seçmek zor. — Gerekçe: Kör izleyici ilk karelerde parçaların yer değiştirdiğini sandı, zamanlaması düzeltilen karelerde 1,3–1,7 sn görünen kırmızıyı ancak yakından seçti ve kenar değişimini önceki kareyle karşılaştırarak anladı. (Kanıt: L25_k03–k04, L25_k10–k13, codex_ek.md §2, kor_izleyici.md §25)
4. [ÖNEMLİ] Zincir dersi ilk sağ itişin neden durduğunu ve birlikte çıkışta iki yuva boşalırken “Parça” sayacının neden yalnız bir azaldığını belirsiz bırakıyor. — Gerekçe: Açılış kartı kuralı oyuncu denemeden veriyor, ilk başarısız itiş karesinde takılan kenar kırmızıyla işaretlenmiyor ve kör izleyicinin kural cevabı karttaki bilgiyi tekrarlıyor. (Kanıt: L07_k01–k08, kor_izleyici.md §7)
5. [ÖNEMLİ] Koşuların kazanılması, oyuncunun ikinci zinciri veya değnek seçimini yardımsız çözebildiğini göstermiyor. — Gerekçe: 7’nin kareleri rehberli çiftin çıkışında kesiliyor, 25’te el önceden seçilmiş bölgenin onayını gösteriyor ve 16 parça ile 7’lik kilit hâlâ tahtadayken kayıt efekt sonundan doğrudan zafere atlıyor. (Kanıt: L07_k07–k08, L25_k07, L25_k13, L25_k21, codex_ek.md §2)
6. [ÖNEMLİ] Zincir halkaları inceltildikten sonra da bazı parça kenarları ilk bakışta okunmuyor. — Gerekçe: 7’de kör izleyici damla zincirinin altındaki tokmağı ancak dikkatle seçebildi, 12’de ise soluk damla halkasının kalp rozetiyle kesiştiği yerde zincirin devamını izlemek zorlaşıyor. (Kanıt: Z_zincir_once_sonra.png, L12_k01–k02, kor_izleyici.md §7)
7. [ÖNEMLİ] 390×664’te ders kutuları tahtaya taşıyor ve “Durdur” yazısı alt kenardan kesiliyor. — Gerekçe: “Yerleşim çakışması 0” özeti 7’de üst sırayı ve 25’te alt çerçeveyi örten kutuları yakalamıyor, NORMAL karelerin eksikliği de tahta boyu, konumu ve rengi için ders öncesi karşılaştırmayı engelliyor. (Kanıt: M7_k02, M25_k04, L07_k02, L25_k05, KARELER.md, codex_ek.md §2)
8. [ÖNEMLİ] Başarı katmanı hamle tamamlanmadan beliriyor ve kazanma ekranında boş tahta görünür kalıyor. — Gerekçe: 1’de parça, 7’de zincir hâlâ çıkış animasyonundayken “Harika!” ekranda ve 5, 12, 25 ile 30’un zafer karelerinde boş yuvalar seçiliyor, dolayısıyla ölçülen 1,08 sn’lik metin aralığı bu çakışmayı yakalamıyor. (Kanıt: L01_k04, L07_k08, L05_k04–k06, L12_k04, L25_k21, L30_k04, codex_ek.md §2)
9. [ÖNEMLİ] Övgü ve dokunma yazıları bazı anlarda oyuncuya yeni bilgi vermeden tekrarlanıyor. — Gerekçe: 1 ve 7’deki “Harika!” hamlenin sonucunu açıklamıyor ve 5, 12, 25 ile 30’da zafer başlığı olarak dönüyor, 25’in bilgi veren “25 tablo kurtuldu!” sözüne ise hem 25’te hem 30’da birlikte görünen “Sandığa dokun!” ve “Dokun!” çağrıları eşlik ediyor. (Kanıt: L01_k04, L07_k06–k08, L05_k04–k06, L12_k04, L25_k21, L30_k04)
10. [KÜÇÜK] İlk bölümde ilerlemek için dokunmak gerektiğini gösteren el kolayca gözden kaçıyor. — Gerekçe: Küçük ve soluk el karanlık zeminde kalıyor ve ikinci karede parmak ucu ders kutusunun alt kenarına karışıyor. (Kanıt: L01_k01–k02)

## Cevaplar (yapımcı: Claude Code)

1. KABUL: hedef (1×'te 0 kare >20 ms, 4×'te 0 kare >33 ms) tutmadı. Kalanlar `docs/perf/pm136/OLCUM_SONRA.md` "Kalanlar"da (yeni bölümden menüye dönüş 34–41 ms, oturumun ilk menüsü 43–50, yeni bölüm kurulumu 27–30, ilk açılış girişi, seyrek 120–380 ms). Düzeltme: sayı 10→15 artışı yeni eklenen ilerleme oturumundan (S5); aynı bölümden dönüşte >20 kare 10→0. Bu gece kapanmıyor (menüyü bölüm sırasında canlı tutmak gerekiyor) → mağaza ve TestFlight yapılmadı, DUR.
2. RET: PM_136 şeridi değiştirmedi; 844'te 7 hamlenin 1'i (664'te 0), önceki turlarla aynı ölçü. Kapsam dışı, PM'e soru olarak rapora yazıldı.
3. KABUL (kısmen): kırmızı 1,3–1,7 sn ekranda, düzeltilmiş karelerle kör izleyici iki soruyu doğru cevapladı ama "yakından bakınca" dedi. EK2 kuralı "bir turda olmazsa raporla, tur ekleme": ek tur yok, rapora yazıldı.
4. RET: zincir dersinin akışı PM_133'te onaylandı; PM_136 yalnız zincirin çizimini değiştirdi. "Parça" sayacı ve ilk itişin işareti PM'e soru olarak rapora yazıldı.
5. RET: testçi bölüm başına yalnız ilk 2 serbest hamlenin karesini alıyor (araç sınırı); 7'de kör izleyici ikinci çifti yardımsız çıkardı (k11–k12). Değneğin yardımsız kullanımı PM_133 kararıyla derste yok.
6. KABUL (kısmen): 7'de tokmak "dikkatle bakınca" görünüyor; 12'de kalp rozeti kesişimi. EK2 tek tur: rapora yazıldı, ek tur yok.
7. KABUL (kısmen): 390×664'te alt çubuktaki "Durdur" yazısı alttan birkaç px kesik ve ders kutusu tahtanın alt çerçevesine biniyor (aydınlık parçalarla kesişme 0). İkisi de PM_136'dan önce de böyleydi; PM_136 değiştirmedi. Rapora yazıldı.
8. RET: "Harika!" parça çıkarken gelir (PM_133 tasarımı); kazanma ekranındaki boş tahta bilinen düzen. PM_136 kapsamı dışı.
9. RET: metinler PM_133'te onaylandı; PM_136 kapsamı dışı.
10. RET: KÜÇÜK, kapsam dışı (1. bölüm rehberi PM_136'da değişmedi).

## Sonuç
KRİTİK 1 (geçiş hedefi) ve ÖNEMLİ (3, 6, 7) kaldı. PM_136 §3: "KRİTİK/ÖNEMLİ kalırsa yayın ve TestFlight yapılmaz" → `magaza/` ve TestFlight yapılmadı; yalnız `p136/` önizlemesi.
