# PM_138_sonuc2: Codex eleştirisi (sonuc)

- Tarih: 2026-12-10 04:16 · süre 180 sn · Codex çıkışı 0 · token 100.400
- Girdiler: docs/PM_MESAJ_138.md, docs/ZEYDIN_GOZU.md, docs/qa/ekip/PM_138/codex_ek.md,docs/tartisma/PM_138_sonuc1.md,docs/qa/ekip/PM_138/kor_izleyici.md, 40 kare (docs/qa/ekip/PM_138/elestiri2)

## Eleştiri (Codex, değiştirilmeden)

1. [KRİTİK] 25. bölümün ücretsiz değnek dersi, oyuncuya gelmeyecek bir onay adımı söylüyor. — Gerekçe: Build 12 özeti metnin düzeltildiğini bildiriyor ama iki ekran boyunda da “Bir bölge seç, sonra onayla” yazıyor ve dokunuş değneği hemen çalıştırıyor, “Değiştir!” düğmesi ise serbest oyunda çıkıyor (Kanıt: A_L25_k06–k07 ve k12–k13, C_L25_k06–k07, codex_ek.md §48)

2. [ÖNEMLİ] İki ders de hamlenin durduğunu gösteriyor ama hangi temasın onu durdurduğunu ilk bakışta anlatamıyor. — Gerekçe: Kırmızı parlama 7’de zincirle birleşim yerini, 25’te sol çıkıntının çevresini örtüyor ve build 7’nin kör izleyicisi 7’de yeri yazı gelince anlamış, 25’te sebebi tam söyleyememiş (Kanıt: A/C_L07_k04–k05, A/C_L25_k03–k04, kor_izleyici.md)

3. [ÖNEMLİ] Kazanılan koşular ve sıfır yutulan dokunuş, şerit, el, ışık ve okun her oynama tarzında fark edildiğini göstermiyor. — Gerekçe: İki boydaki dört engelli düz itiş örneğinde şerit bırakıştan yaklaşık 700 ms sonraki karede seçiliyor, ancak tarz başına kaç hamlede yardımın hiç görünmediği, görünür kalma süresi, opaklığı ve kör izleyicinin bunları fark edip etmediği ölçülmemiş (Kanıt: KARELER.md, codex_ek.md, kor_izleyici.md, ZEYDIN_GOZU.md §2)

4. [ÖNEMLİ] Bölüme giriş ve sonraki bölüme geçiş için kare süresi hedefi doğrulanmadı. — Gerekçe: Dokunma karesindeki 7,5 ms yalnız kod süresini ölçüyor, sunulan WebGL tablosunda ilk dalış 48 ms’ye ve kazanma sonrası geçiş 40 ms’ye çıkıyor, ayrıca tek karede kurulumun 8 ms sınırını karşıladığına veya TestFlight 14’ün iPhone sonucuna ilişkin ölçüm yok (Kanıt: codex_ek.md §1, PM_MESAJ_138.md §1)

5. [ÖNEMLİ] Değnek dersi yavaş oyuncuda hem gösterim hem bölüm süresi hedefini aşıyor. — Gerekçe: Build 12’de hızlı, düz ve sabırsız koşular bildirilen 16 sn kabul sınırına sığıyor, yavaş koşuda ise gösterim 17,7–17,8 sn ve bölüm 64,8–65,0 sn sürüyor (Kanıt: codex_ek.md §48, PM_MESAJ_138.md §2.5)

6. [ÖNEMLİ] Ders sonrası kareler oyuncunun ikinci zinciri yardımsız çıkardığını veya değneği kendi başına uyguladığını doğrulamıyor. — Gerekçe: Tahtada 7’de 13 parça ve altın zincir, 25’te 15 parça ve kilit kalıyor, ancak 7’de kayda giren ilk serbest hamle tek bir üst parçayı çıkarıyor ve 25’te son uygulama karesi “Değiştir!” düğmesi görünürken bitiyor (Kanıt: A_L07_k10–k11, A_L25_k11–k13 ve k15)

7. [ÖNEMLİ] 664’te değnek başlığı sayaç kutularına taşıyor ve kısa ders yazıları çerçeveye dayanıyor. — Gerekçe: Değnek bandının uçları Parça ve Süre kutularının önüne geliyor, zincir girişinde ve “Sıkışık!” adımında ise harflerle iç çerçeve arasında çok az boşluk kalıyor (Kanıt: C_L25_k06, C_L07_k01–k03, C_L25_k05)

8. [ÖNEMLİ] Değnek animasyonu hangi kenarların değiştiğini ve hangi parçanın yolunun açıldığını kolayca kaçırılabilir bırakıyor. — Gerekçe: El sağ üstteki dört kareyi işaretlerken altın parlama komşu sütuna uzanıyor, etki sürerken çıkan “Harika!” değişikliği adlandırmıyor ve kör izleyici düzleşmeyi ancak iki kareyi karşılaştırınca görmüş (Kanıt: A_L25_k06–k11, kor_izleyici.md §25)

9. [ÖNEMLİ] Zafer ekranındaki boşluk ölçümü, kısa ekranda sandık çağrısının çevresindeki çakışmaları yakalamıyor. — Gerekçe: “Sandık!” Jigo’nun bilgi veren “25 tablo kurtuldu!” balonuna biniyor, altın efektleri sayaçların önünden geçiyor ve alttaki soluk “Dokun!” sandığın yanındaki çağrıyı tekrarlıyor (Kanıt: C_L25_k15, C_L07_k13, A_L25_k15, codex_ek.md §2.4)

10. [ÖNEMLİ] Derslerde tahta boyunun, konumunun, renginin ve yazıların NORMAL hâle göre korunduğu doğrulanamıyor. — Gerekçe: İki bölüm için de NORMAL başlangıç karesi bulunmuyor ve serbest oyun başladığında tahtadan parçalar çoktan çıkmış durumda (Kanıt: KARELER.md, A_L07_k10, A_L25_k11, ZEYDIN_GOZU.md §9)

## Cevaplar (yapımcı: Claude Code)

1. — KABUL: Doğru, build 12'de düzeltme çalışmıyordu. Başlık, değneğe dokunulduğu anda kuruluyor; ayar ise bir sonraki karede geliyordu. Ayar artık başlık kurulurken okunuyor (build 13). 25'in karelerinde kontrol edildi: RAPOR.
2. — RET: 25'te açıklama, kırmızı ekrandayken geliyor (sonuc1 #4). Kör izleyici iki derste de kuralı doğru söyledi. "Kırmızının takılmanın nedenini göstermesi" PM'in 10 Aralık kararıyla backlog'da.
3. — RET: Testçinin `run.json` dosyasında her hamle için şeridin doğuşu, görünme ve tutma süreleri var (`gestures`: bornMs, shownMs, holdMs). 4 tarzda yutulan dokunma 0, şerit hiç çıkmayan hamle 0 (`olcum.md`). Kör izleyiciye opaklık ölçümü yaptırmak bu görevin kapsamı dışında.
4. — RET: PM kararı 10 Aralık (`docs/PRODUCT.md`): §1'de son söz TestFlight 14'ün iPhone `perf` satırlarında. Kalan 33–48 ms sayfa karelerinde oyun kodu yok. Bölüm kurulumu karede ≤ 4 ms, ölçümü OLCUM.md'de.
5. — RET: PM kararı 10 Aralık: yavaş oyuncunun gösterim ve bölüm süresi KRİTİK/ÖNEMLİ sayılmaz; gerçek süreyi iPhone 14 verecek.
6. — RET:
   - 7: Turuncu zincirli çift oyuncunun kendi hamlesiyle çıkıyor (kör izleyici k11–k12).
   - 25: Uygulamada testçi değneği kendisi seçip "Değiştir!"e basıyor; sonra parça sayısı 15 → 14 → 13 iniyor (kör izleyici k14–k18).
   - Eleştiri karelerinde 40 kare sınırı yüzünden bu kısım kesik.
7. — RET: 664'te değnek seçim başlığı PM_137'den beri aynı; bu görevde değişmedi → PM'e soru. Kısa satırların harfleri kutunun 15 pt içinde (LinePad 30); çerçeveye değmiyor.
8. — RET: Değnek animasyonu PM_136'nın tasarımı; PM 10 Aralık'ta (c) maddesinin gevşetilmemesine karar verdi. Kör izleyici 25'te kuralı ("kenarları düzleştirir") doğru söyledi.
9. — RET: Kazanma ekranındaki sandık balonu ve parçacıklar PM'in 10 Aralık kararıyla backlog'da. Bu görevin iki ölçüsü (başlık ile kutular arası 8 pt, Menü ile çubuk arası 16 pt) geçti.
10. — RET: Bu görev seviye verisine ve tahtanın yerleşimine dokunmadı (değişen yalnız ders kutuları ve tempo). NORMAL karşılaştırması PM_137'de 0 fark idi.
