# PM_MESAJ_139: Zincir her zaman kesintisiz + telemetride build numarası + ilk sekme takılması (YALNIZ önizleme p139, build YOK)

**Dal:** `magaza-1.0`.

## 0. Sorun (Zeyd, 10 Aralık 09:06, TestFlight 14, iPhone)
- Zeyd bölüme girer girmez bunu gördü: `docs/art/pm139/zeyd_bolum10_zincir.png`.
- Büyük ihtimalle **bölüm 10 (SL010)**: 6×6, 36 parça, 2 kilit (14), 2 zincir (turuncu yıldız ↔ turuncu yıldız, mavi damla ↔ mavi damla), yalnız makas açık. Tahtayı bölüm dosyasıyla eşleştirip doğrula.
- **Görünen:** İki zincir de kopuk kopuk. Halkalar bir yerde parçanın üstünde, sonra kayboluyor, sonra tek bir halka çıkıyor. Turuncu zincir 3 yerden, mavi zincir 2 yerden kesik. Hangi rozetin hangisine bağlı olduğu ilk bakışta anlaşılmıyor; hata gibi duruyor.
- **Sebep: PM hatası.** PM_138 §2.2'de "halkalar zincirde olmayan parçanın tokmağı üstünde tamamen gizlensin" dedim. 7'nin kısa zincirinde iyi durdu. Uzun çapraz zincir birçok yabancı tokmağın üstünden geçiyor ve her birinde kesiliyor.

## 1. Zincir: tek parça, uçtan uca, her şeyin üstünde
**PM_138 §2.2 geri alınıyor.** Yeni kural:
- Zincir, iki uçtaki rozet arasında **tek, kesintisiz** bir çizgi. Hiçbir yerde halka gizlenmez, solmaz, kesilmez.
- **Katman sırası (alttan üste, Zeyd sorusu 10:34):**
  1. Parçalar ve tokmakları.
  2. Zincirler.
  3. Oyuncunun okuduğu bütün işaretler: bomba ve sayısı, kilit ve sayısı, kırmızı duvar, zincir rozetleri (başka zincirin rozeti dahil).
  4. Ders ışığı, el, ok, metin.
- Zincir bir bombanın ya da kilidin üstünden geçerse **bomba/kilit üstte kalır**, sayı tam okunur. Zincir işaretin arkasından geçip öbür tarafta devam ediyor gibi görünür; bu bir kopukluk sayılmaz, çünkü örten şey belli bir nesne.
- Zincir yalnız parçaların ve tokmakların üstünde. Hiçbir sayıyı, rozeti ya da duvarı örtmez.
- Halkalar eşit aralıklı. Uzun zincirde de ilk ve son halka rozete değer, arada boşluk yok.
- Halkaların içi boş olduğu için altındaki tokmak çizgisi halka deliğinden görünmeye devam eder. Ayrıca bir şey yapma.
- **İki zincir kesişince:** sabit sıra (biri hep üstte). Alttaki zincir de kesintisiz çizilir, yalnız kesişim noktasında üstteki örter.
- Halkaların krem kenar çizgisi kalır (resmin üstünde seçilsin).
- Zincirli parça kayarken, takılırken (lastik, PM_105 ezilmesi) ve çıkarken de zincir kesintisiz kalır.
- PM_138 sorusu 3 ("kendi tokmakları da gizlensin mi") bununla **kapandı**: hiçbir şey gizlenmiyor.

## 2. Bütün zincirli bölümlerin denetimi
- **Pano:** `sl100` içindeki zincirli **her** bölümün ilk karesi (844 boyu, oyuncunun gördüğü hâli) tek PNG'de, her karenin altında bölüm numarası: `docs/art/pm139/zincir_panosu.png`. PM bu panoya bakacak.
- **Otomatik test:** Her zincir için rozetten rozete çizgi boyunca görünür halka kapsamı ≥ %95 (görünür boşluk yok). İşaretlerin (bomba, kilit, duvar, rozet) altında kalan kısım bu hesaba girmez. Bütün `sl100` zincirli bölümlerinde ilk karede ve bir zincirli parça çıkarken.
- **İkinci test:** Zincirin örttüğü bomba/kilit sayısı ya da rozet pikseli = 0. Bomba sayısı her hamlede değişirken de.
- **Yalnız rapor (değiştirme):** Zincirleri birbirini kesen bölümlerin listesi, ayrıca zincirin bir bombanın ya da kilidin üstünden geçtiği bölümlerin listesi. PM karar verecek.

## 3. Telemetride build numarası
- **Sorun:** `sl_events.app_version` her satırda `ios-p23-2026-11-16j`. TestFlight 13 ile 14 verisi ayırt edilemiyor; soft launch'ta sürüm karşılaştırması yapılamaz.
- **İstenen:** iOS'ta gerçek sürüm + build (örnek `ios-1.0.0(15)`, Xcode/CI'daki build numarasından otomatik). Web'de önizleme klasörü (örnek `web-p139`). `content_version` aynen kalır.
- `app_version`'ı kullanan görünüm/sorgu varsa (`docs/sql/`, Supabase görünümleri) bozulmasın; kontrol et, raporda yaz. Eski satırlara dokunma, migration yok.

## 4. Oturumun ilk sekme değişimi
- **14 iPhone verisi (10 Aralık 08:54):** `g_sekme` oturumun ilkinde 43 ms (over33 = 1), sonrakiler 17–22 ms. 13'te de 41–47 ms'ydi; PM_137'nin bölüm içi yüklemesi ilk sekmeyi düzeltmemiş.
- 14'te bütün `perf` satırlarında `top` boş geliyor (13'te `image.decode` yazıyordu). Önce `top`'u düzelt, sonra ilk sekmenin ısınmasını menü açılışında karelere yay.
- **Hedef:** WebGL 1× ilk sekme ≤ 20 ms. Son söz yine iPhone.

## 5. PM_138 sorularının cevapları
- **(2) ders ilk adımı 9–12 ms:** iPhone ders verisi yok, dokunma.
- **(3):** §1 ile kapandı.
- **(4) backlog:** Bu görevde yok.
- **(5) 664'te diğer ders adımları:** Evet, tahtanın üstünde yer yoksa kısa tek satır. 844 aynen.
- **(6) 664'te 25'in uygulama kutusu:** Evet, tek satır.
- **(7) verify_build --send TEST_ adı ≤ 12 karakter:** Evet, kontrol ekle.
- **Kural:** Raporda "PM kararı" yalnız PM_MESAJ'da yazan karar için kullanılır. PM_138 raporundaki "PM kararı: 14 gider, değnek ≤ 16 sn" PM_MESAJ'da yoktu (PM_138 ≤ 15 sn demişti). Zeyd sana sohbette söylemediyse kendi kararını "Claude Code önerisi" diye yaz ve sor.

## 6. Kontrol
- EditMode testleri.
- verify yerel ve canlı p139.
- Yeni oyuncu testçisi: 7, 10 ve en uzun zincirli bir bölüm × düz ve sabırsız, 844 ve 664.
- **Kör izleyici 10:** İlk kareye bakıp "hangi parça hangisine bağlı?" sorusunu doğru cevaplamalı. Ayrıca 7'yi tekrar geçmeli.
- Codex sonuç eleştirisi.

**Kural:** KRİTİK/ÖNEMLİ kalırsa raporla ve DUR.

## 7. Build YOK
- **TestFlight 15 bu görevde yok.** Zeyd 14'ü telefonda test etmeye devam ediyor; bulgular birleşip tek build'de gidecek.
- **Yasaklar:** TestFlight yok, external grup yok, `magaza/` ve `live/` yok, App Store Connect'e dokunma yok.
- Yalnız önizleme: `p139/`.

## 8. Teslim
**Rapor:** `docs/art/pm139/RAPOR.md` (zincir önce/sonra karesi, bölüm 10 için).

**Mesajın en altına kısa özet:**
- p139 linki: https://zeydusht.github.io/reverse-solver-unity/p139/?lang=tr
- Bölüm 10'u doğrudan açan link (parametre varsa).
- Zincir panosu hazır mı, kesişen zincirli bölüm sayısı.
- Telemetride yeni `app_version` örneği.
- İlk sekme önce/sonra en uzun kare.
