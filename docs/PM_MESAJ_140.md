# PM_MESAJ_140: p139'u yayınla + ders temposu (bekletme yok) + PM_139 cevapları + TestFlight 15 (yalnız iç grup Ekip)

**Dal:** `magaza-1.0`.

## 0. Önce p139'u yayınla
- Yerel `gh-pages` (`c7b64c68`, yalnız `p139/` ekli) origin'e gönderilsin. Claude Code'un izin penceresi çıkarsa karar Zeyd'in: o onaylarsa gönder, onaylamazsa gönderme, raporda yaz ve kalan işe devam et (p140 için de aynı).
- Sonra canlı p139 doğrulaması (`verify_build`), canlıda `app_version` = `web-p139` satırı.
- PM zincir panosuna baktı (73 bölüm, 10 yakından): zincirler uçtan uca tek parça. PM_139 §1 onaylandı.

## 1. Ders temposu: oyuncuyu hiç bekletme (ANA İŞ)
**Zeyd (10 Aralık 18:30, TestFlight 14):** Dersler can sıkıyor. Bir hamle yaptırıyor, sonra 2–3 sn bekletiyor, sonra "şimdi bunu çıkar" diyor. Kilit dersinde açıklama ("bu yüzden çıkaramazsın") uzun süre oyunu kilitliyor. Başka parça oynamak istiyor, izin vermiyor. İstediği: "Onu çıkar diyorsan çıkarırım, ama hemen ardından anında sıradakini söyle. Biraz da oynamamıza izin versin."

### 1a. Önce denetim
Bütün ders bölümleri (1, 3, 6, 7, 11, 13, 18, 21, 25) için **adım adım tablo** (`docs/art/pm140/ders_denetim.md`):
- adım adı ve türü (açıklama / zorunlu hamle / serbest);
- girdi ne kadar süre kilitli ve neden (zamanlayıcı, animasyon, metin);
- hamle bitince bir sonraki yönergenin gelmesi kaç sn;
- o adımda başka parçalar oynanabiliyor mu.

**Ölü süre:** Oyuncunun bir şey yapmak isteyip yapamadığı her an. Hamle animasyonunun kendisi sayılmaz.

### 1b. Yeni kurallar (bütün derslerde)
1. **Sıradaki yönerge anında gelir:** Hamle animasyonu bitince en geç 0,3 sn içinde. PM_133'teki "sonuç bitince ≥ 1 sn yazısız" kuralı **kaldırıldı**. Sonucu göstermek için hamle animasyonu yeter.
2. **Girdiyi yalnız hamle animasyonu kilitler.** Hiçbir zamanlayıcı, metin ya da övgü ("Harika!") oyunu durdurmaz.
3. **Açıklama metni:** Belirdikten 0,3 sn sonra her dokunuş geçirir (5 Aralık kuralı: düğme yok, her yere dokun). Tahtada bir parçayı sürüklemeye başlamak da metni kapatır; o adımda o parça izinliyse hamle de olur.
4. **Zorunlu adım en fazla 2:** Tek parçaya izin veren adım yalnız kuralı gösteren an için (ör. kilitli parçayı it, çıkmadığını gör) ve gerekiyorsa kuralı çözen an için. Kural görüldükten sonra tahta **serbest**: oyuncu istediği parçayı oynar.
   - Oyuncunun başka hamlesi dersi bozuyorsa (öğretilecek durum ortadan kalkıyorsa) o adım zorunlu kalabilir. Gerekçesi raporda yazsın.
5. **Sorulmadan ipucu yok:**
   - Zeyd: 6'nın başında sol üstte "bunu çıkartabilirsin" gibi bir işaret çıkıyor, normal başlarken gereksiz. Kaynağını bul ve kaldır.
   - Kural: bölüm başında ya da serbest kısmın başında sorulmadan çıkan "ilk destek" ("mesela bunu kaydır" vb.) **yalnız bölüm 1'de** kalır.
   - 5 sn hareketsizlik ipucu yalnız bölüm 1–3'te (`ipucu_son_bolum=3`, değişmedi). 4 ve sonrası ders bölümlerinde, serbest kısımda da ipucu yok.
6. **Bölüm 1:** Zeyd'in onayladığı el + Jigo rehberinin adımları aynen kalır, yalnız aradaki bekleme süreleri bu kurallara iner.

### 1c. Hedefler
- Her derste ölü süre toplamı ≤ 1 sn.
- Hiçbir yönerge arası bekleme > 0,3 sn.
- **Ders yine öğretmeli:** Oyuncu kuralı anlar, sonra tek başına uygular.

## 2. PM_139 sorularının cevapları (chat PM kararları, 10 Aralık 18:30)
1. **Menü açılır açılmaz (ilk 1 sn) sekmeye dokunmak:** RET, blok değil. Ölçüt "menü göründükten 2 sn sonra ≤ 20 ms" ve o tutuyor (18/18). **KRİTİK kapandı.**
2. **Menüde ara sıra 180–350 ms kare:** Bu görevde yok. TestFlight 15'in iPhone `perf` satırları (`cpu`, `gpu`) gelince PM karar verecek.
3. **Duvar 1600 (kaldırılan parçanın da üstünde):** Onay.
4. **664'teki satır eli:** %70 opak.
5. **21'in yol şeridi:** Şerit duvarda bitsin, **her boyda**. Parça duvarda durduğu için şerit de orada durmalı.
6. **Bölüm 10, yavaş oyuncu süre bitince kaybediyor:** İlk zor bölümden (14) önce kimse süre yüzünden kaybetmemeli.
   - 1–13 arasındaki her bölümü yavaş testçiyle koş (844). §1'den sonraki hâliyle.
   - Süre bitiyorsa ya da kalan süre başlangıç süresinin %15'inden azsa: yeni süre = yavaş testçinin süresi × 1,2, 5 sn'ye yukarı yuvarla.
   - **Yalnız süre değişir.** Tahta, engeller, sayılar, ekonomi aynen.
   - Bölüm sürümü (`level_version`) sistemi varsa süresi değişen bölümde 1 artsın; veride eski ve yeni ayrılsın.
   - Raporda tablo: bölüm, eski süre, yavaş testçi süresi, yeni süre.
7. **Kısa ekran eşiği** (yükseklik < genişlik × 1,95): Onay.

**PRODUCT.md:**
- "2026-12-10 (2)" kaydını yukarıdaki kararlarla ve §1'in kurallarıyla güncelle, "chat PM onayladı, 10 Aralık" yaz.
- PM_133'ün "≥ 1 sn yazısız" kararını "kaldırıldı (PM_140)" diye işaretle.
- **Kural:** product-manager alt ajanı karar kaydına yalnız "öneri" yazar. Karar yalnız PM_MESAJ'dan ya da Zeyd'in kendi mesajından gelir.

## 3. Kontrol
- EditMode testleri.
- verify yerel ve canlı p140.
- **Yeni oyuncu testçisi:**
  - ders bölümleri (1, 3, 6, 7, 11, 13, 18, 21, 25) × düz ve **sabırsız** × 844 ve 664. Sabırsız testçi ders sırasında başka parçaları da oynamaya çalışsın; her takıldığı anı ve süresini yazsın.
  - 1–13 yavaş (süre işi, 844);
  - 10 × düz × 844 ve 664.
- **Kör izleyici 3, 7, 11, 25:** Dersin kuralını yine doğru söylemeli. 21 (664): şerit nerede bitiyor, parça nerede duruyor.
- Codex sonuç eleştirisi (1 tur).

**Kural:** KRİTİK/ÖNEMLİ kalırsa **TestFlight yok**; raporla ve DUR.

## 4. Temizse: TestFlight 1.0.0 (15), yalnız iç grup "Ekip"
- **İçerik:** PM_139 + PM_140.
- iPhone `perf` satırlarında `app_version` = `ios-1.0.0(15)` olmalı.
- **Yasaklar:** External grup yok, `magaza/` ve `live/` yok, App Store Connect'e dokunma yok.
- **Yükleme bitince Zeyd'e:** "TestFlight 15 yüklendi", koşu numarası, 10–30 dk işlenme notu.

## 5. Teslim
**Rapor:** `docs/art/pm140/RAPOR.md`.
- **Ders tablosu, önce/sonra:**
  - her ders için zorunlu adım sayısı;
  - ölü süre toplamı;
  - düz testçinin bölüm başından serbest oyuna kadar geçen süresi.

**Mesajın en altına kısa özet:**
- p140 linki: https://zeydusht.github.io/reverse-solver-unity/p140/?lang=tr
- TestFlight 15 durumu.
- Ders ölü süresi önce → sonra (toplam), süresi değişen bölümler tablosu.
- Zeyd'in telefonda bakacağı 3 madde:
  - ders bölümleri 3 (kilit) ve 6 (makas): bekletme var mı;
  - bölüm 10'da zincirler;
  - kazanıp "Devam" ile sonraki bölüme geçiş, 2–3 kez.
