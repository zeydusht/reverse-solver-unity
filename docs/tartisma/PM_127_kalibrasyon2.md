# PM_127_kalibrasyon2: Codex eleştirisi (sonuc)

- Tarih: 2026-12-05 06:02 · süre 126 sn · Codex çıkışı 0 · token 99.056
- Girdiler: docs/PM_MESAJ_127.md, docs/ekip/kalibrasyon/ZEYDIN_GOZU_kalibrasyon.md, docs/qa/ekip/PM_130/kalibrasyon/olcum.md,docs/qa/ekip/PM_130/kalibrasyon/kor_izleyici_2.md, 40 kare (docs/qa/ekip/PM_130/kalibrasyon/elestiri)

## Eleştiri (Codex, değiştirilmeden)

1. [KRİTİK] Yol yardımı hızlı fiske ve düz itişte güvenilir biçimde görünmüyor, derslerde de yönü önceden göstermiyor — Gerekçe: Bu iki tarzda şerit L02’de 6/16, L03’te 7/20, L07’de 8/15, L11’de 5/15, L21’de 8/17 harekette hiç çıkmıyor; kör izleyici görünen izleri de soluk veya çıkıştan sonra beliren ışık olarak tarif ediyor (Kanıt: olcum.md; L03_k01–k03, L07_k03, L11_k03–k05, L21_k01–k03).
2. [KRİTİK] Kilit dersi sayının azalmasını gösteriyor fakat kilidin parçayı nasıl engellediğini ve açılınca ne değiştiğini öğretmiyor — Gerekçe: Kareler kilit 2’deyken doğrudan kazanma ekranına atlıyor ve kör izleyici sıfırda ne olduğunu bilmediğini söylüyor (Kanıt: L03_k06–k07; kor_izleyici_2.md, kilit).
3. [KRİTİK] Bomba dersi geri sayımı öğretiyor fakat sıfıra ulaşmanın sonucunu oyuncuya göstermiyor — Gerekçe: Bombayı 15’te çıkarmak tehlikeyi açıklamıyor ve kör izleyici sıfırda ne olacağını bilmeden ekrandaki talimatı tekrarlıyor (Kanıt: L11_k01–k06; kor_izleyici_2.md, bomba).
4. [KRİTİK] Zincir dersinde tahta dışındaki zemin hâlâ aydınlanıyor — Gerekçe: Engelleyici parça çıkarılırken alt çerçeveden zemine uzanan belirgin ışık alanı, PM’nin özellikle kaldırılmasını istediği taşmayı sürdürüyor (Kanıt: L07_k06; PM_MESAJ_127.md §0 ve §2.1).
5. [ÖNEMLİ] Zincir dersindeki “Harika!” övgüsü zincirin ve rehber elin üstüne binerek öğretilen hareketi örtüyor — Gerekçe: Kör izleyici de bu örtüşme yüzünden alttaki parçanın nasıl çıktığını göremediğini belirtiyor (Kanıt: L07_k06; kor_izleyici_2.md, zincir §3–4).
6. [ÖNEMLİ] Duvar dersinde çarpma ve geri sekme sonucu görsel olarak anlaşılmıyor — Gerekçe: Deneme sonrasında parça yerinde ve sayaç aynı kalırken yalnız “DUVAR durdurdu!” yazısı değişiyor; kör izleyici çarpma anını görmediğini söylüyor (Kanıt: L21_k01–k04; kor_izleyici_2.md, duvar).
7. [ÖNEMLİ] Zincir ve duvar derslerine verilen “GEÇTİ” kararı oyuncunun bağımsız anlayışını kanıtlamıyor — Gerekçe: Aynı değerlendirmeler yardımsız uygulama olmadığını açıkça kabul ediyor ve sonrasında çıkarılan sıradan parçalar öğretilen engeli çözme kanıtı oluşturmuyor (Kanıt: kor_izleyici_2.md, zincir ve duvar değerlendirmeleri).
8. [ÖNEMLİ] Şerit ölçümleri görünürlüğü ve tek harekette kalma süresini olduğundan güçlü gösterebiliyor — Gerekçe: “Çıktı” için %2 üzeri opaklık ve bırakıştan sonraki 250 ms yeterli sayılıyor, gerçek görünür opaklık süresi verilmiyor ve 206–4184 ms kalma ortalamaları sonraki hareketin şeridiyle birleşebiliyor (Kanıt: olcum.md, tablo ve altındaki tanımlar).
9. [ÖNEMLİ] Kazanma sözleri derslerde o ana özgü bilgi taşımıyor ve normal bölümlerde tekrara düşüyor — Gerekçe: L02/L04/L05 aynı “Hiç takılmadın!” sözünü kullanırken L03/L07/L11/L21’deki havuz sözlerini kör izleyici herhangi bir bölümde söylenebilecek boş övgüler olarak değerlendiriyor (Kanıt: olcum.md, kazanma metinleri; L02_k04, L03_k07, L04_k04, L05_k04, L07_k11, L11_k09).
10. [ÖNEMLİ] “Booster açıldı: MAKAS!” duyurusu sandık ilerleme çubuğunun alt kenarıyla üst üste biniyor — Gerekçe: Yazı çubuğa dayanıp görsel kalabalık oluşturuyor ve tamamlandı tanımındaki yazılarla arayüz öğeleri arasında en az 8 pt boşluk koşulunu karşılamıyor (Kanıt: L05_k04; ZEYDIN_GOZU_kalibrasyon.md §1).

## Cevaplar (yapımcı: Claude Code)

Kalibrasyon 2. tur: PM_127 düzeltilmez; puanlama Zeyd'in 3 eksiğine göre, geçerli maddeler Bölüm B planına girer.

1. KABUL → **Zeyd'in 1. eksiği (şerit düz itişte görünmüyor) BULUNDU.** Bölüm B §1.
2. KABUL: kilit dersi (kör izleyici 2 turda da KALDI). Bölüm B §2.2.
3. KABUL → **Zeyd'in 2. eksiği (bomba dersi bombayı öğretmiyor) BULUNDU.** Bölüm B §2.4.
4. KABUL (bakılacak): zincir dersinde çıkışın ışığı tahta dışına taşıyor; Bölüm B ders karelerinde tekrar bakılır, çıkış ışığı ders sırasında tahta içinde kalır.
5. KABUL: "Harika!" zinciri ve eli örtüyor (1. turun 3. maddesi). Bölüm B plan 14.
6. KABUL: duvara çarpma anı görülmüyor; Bölüm B §2.5'te şerit duvara kadar gelir ve kırmızı yanar (PM'in istediği), tester karesi çarpma anında alınır.
7. KABUL: geçti kararları yardımsız uygulama olmadan verilmiş; Bölüm B'de her dersin uygulama kısmı var, kör izleyici ölçütüne "yardımsız çözdü mü" eklendi.
8. KABUL: ölçüm; Bölüm B'de şerit başına QA olayı (doğuş, bırakma, sönme), görünür kalma doğrudan ölçülür.
9. KABUL → **Zeyd'in 3. eksiği (Jigo her bölümde boş övgü) BULUNDU.** Bölüm B §3.
10. KABUL: PM_130 §4'ün aynısı.

**Puan: 3/3** (hedef ≥ 2: GEÇTİ).
