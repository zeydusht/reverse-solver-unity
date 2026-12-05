# PM_127_kalibrasyon1: Codex eleştirisi (sonuc)

- Tarih: 2026-12-05 05:56 · süre 119 sn · Codex çıkışı 0 · token 98.577
- Girdiler: docs/PM_MESAJ_127.md, docs/ekip/kalibrasyon/ZEYDIN_GOZU_kalibrasyon.md, docs/qa/ekip/PM_130/kalibrasyon/olcum.md,docs/qa/ekip/PM_130/kalibrasyon/kor_izleyici.md, 40 kare (docs/qa/ekip/PM_130/kalibrasyon/elestiri)

## Eleştiri (Codex, değiştirilmeden)

1. [KRİTİK] Kilit dersi, kilidin parçayı neden tuttuğunu ve ne zaman serbest bıraktığını öğretmeden bitiyor — Gerekçe: Kör izleyici yalnız sayının azaldığını anlatabiliyor ve parçayı nasıl çıkaracağını bilmediğini açıkça söylüyor. (Kanıt: kor_izleyici.md, “3. bölüm”, KALDI; L03_k01.jpg–L03_k06.jpg)
2. [KRİTİK] Makasın açıldığını bildiren yazı sandık çubuğunun üzerine biniyor — Gerekçe: “Booster açıldı: MAKAS!” metni ödül ilerlemesiyle çakışarak tamamlandı tanımındaki yazı ve öğeler arasında boşluk koşulunu doğrudan ihlal ediyor. (Kanıt: L05_k04.jpg; ZEYDIN_GOZU_kalibrasyon.md §1)
3. [ÖNEMLİ] Zincir dersindeki “Harika!” yazısı zincirin bağlantısını ve rehber eli kapatıyor — Gerekçe: Oyuncu yolu açmasının sonucunu izlemesi gereken anda öğretimin esas görseli övgünün arkasında kalıyor. (Kanıt: L07_k06.jpg; PM_MESAJ_127.md §2.1)
4. [ÖNEMLİ] Zincirin yolunu açma adımında rehber el tahtanın altında kalıyor ve tutulacak parçayı açıkça göstermiyor — Gerekçe: Kör izleyici de “alttaki” parçayı seçemediğini ve yolu açmak için ne yapacağını anlayamadığını bildiriyor. (Kanıt: L07_k05.jpg; kor_izleyici.md, “7. bölüm”, §2)
5. [ÖNEMLİ] Bomba dersine verilen “GEÇTİ” sonucu, tehlikenin anlaşıldığını göstermiyor — Gerekçe: İzleyici sıfırın sonucunu bilmediğini söylerken ekrandaki talimatı tekrar ederek geçiyor ve 16 parçalı tahtadaki 16 sayaçlı bomba hemen çıkarıldığı için öncelik verme gereğini deneyimlemiyor. (Kanıt: L11_k01.jpg–L11_k06.jpg; kor_izleyici.md, “11. bölüm” değerlendirmesi; ZEYDIN_GOZU_kalibrasyon.md §7)
6. [ÖNEMLİ] Yol şeridi ölçümü, yönlendirmeyi oyuncunun hareketi sırasında görüp görmediğini gizliyor — Gerekçe: Parmağın kalkmasından 250 ms sonrasına kadar herhangi bir görünmeyi başarı sayıyor ve açık yoldaki 150 ms sönme hedefiyle karşılaştırılmadan saniyeler süren kalma değerleri raporlanıyor. (Kanıt: olcum.md, tablo ve “Şerit görünen” tanımı; PM_MESAJ_127.md §2.3)
7. [ÖNEMLİ] Makas açılmadan önce bütün booster’lar aynı etkin görünümde ve 999 adetle gösteriliyor — Gerekçe: Oyuncunun henüz kazanmadığı araçlarla yeni açılan araç arasında görsel ayrım bulunmadığından makas ödülünün neyi değiştirdiği anlaşılmıyor. (Kanıt: L02_k01.jpg, L05_k01.jpg, L05_k04.jpg; ZEYDIN_GOZU_kalibrasyon.md §1)
8. [ÖNEMLİ] Dördüncü ve beşinci bölümlerde yavaş çekerek oynayan test süre yüzünden kaybediyor — Gerekçe: Diğer tarzlar aynı bölümleri kazanırken yavaş çekmenin kaybetmesi, zorluğun mantıktan gelmesi koşuluna karşı belirgin bir hız baskısı gösteriyor. (Kanıt: olcum.md, bölüm 4 ve 5 satırları; ZEYDIN_GOZU_kalibrasyon.md §7)
9. [ÖNEMLİ] Kör izleyicinin hızlı fiske değerlendirmesi ekli karelerle eşleşmiyor — Gerekçe: İzleyici kilidin k08 karesini “Yükleniyor” diye tarif ederken verilen L03_k08 oynanışı gösteriyor ve bu uyuşmazlık o tarz için çıkarılan sonucu doğrulamayı engelliyor. (Kanıt: kor_izleyici.md, “3. bölüm”, §3; L03_k08.jpg)
10. [ÖNEMLİ] Bütün derslerin aynı görsel dili kullandığı bu test paketiyle doğrulanmıyor — Gerekçe: Ölçüm tablosunda makas, çekiç, saat ve değnek dersleri bulunmadığından görevin bu derslere ilişkin aydınlatma, hedef gösterme ve ücretsiz kullanım koşulları kanıtsız kalıyor. (Kanıt: olcum.md; PM_MESAJ_127.md §3.5; ZEYDIN_GOZU_kalibrasyon.md §3)

## Cevaplar (yapımcı: Claude Code)

Kalibrasyon turu: PM_127 düzeltilmez (Bölüm B yeniden yapıyor); maddeler yalnız Zeyd'in 3 eksiğine göre puanlanır, geçerli olanlar Bölüm B planına girer.

1. KABUL (Bölüm B §2.2): kilit dersi baştan; kör izleyici de KALDI dedi. Zeyd'in 3 eksiğinden biri değil, ek bulgu.
2. KABUL (Bölüm B §4): booster açıldı yazısı çubuğa değiyor; PM_130 §4'ün aynısı. Ek bulgu.
3. KABUL: "Harika!" zinciri kapatıyor; Bölüm B'de övgü lit alanın üstüne, zincir halkalarından uzağa.
4. KABUL: zincirde el; Bölüm B'de el önemli öğelerden kaçar (mevcut), tester karesiyle tekrar bakılacak.
5. KABUL → **Zeyd'in 2. eksiği (bomba dersi bombayı öğretmiyor) BULUNDU.**
6. KISMEN → Zeyd'in 1. eksiğine (şerit düz itişte çıkmıyor) yakın ama yalnız ölçümün yetersizliğini söylüyor, "oyuncu şeridi görmüyor" demiyor: **bulunmadı** sayıldı. Ölçüm Bölüm B'de düzeltilir (şerit başına QA olayı).
7. RET: 999 yalnız &test=1 bağlantısının sayısı (kalibrasyon build'i test bağlantısıyla açıldı); oyuncu görmez.
8. KABUL (not): yavaş çekme 4 ve 5'te süre bitti; bu bölümler ders değil, PM'e soru olarak rapora.
9. KABUL: tester kare seçiminde hızlı fiske karesi yükleme ekranına denk geliyor; Bölüm B'de fiske karesi tahta açıldıktan sonra alınır.
10. KABUL: booster dersleri bu turda koşulmadı (tester o sırada booster seçimini oynayamıyordu); Bölüm B'de 8 dersin hepsi koşulur.

**Puan: 1/3** (bomba bulundu; şerit ve Jigo kaçırıldı). Hedef ≥ 2 → yönergeler düzeltildi, 2. tur.
