# PM_138_plan: Codex eleştirisi (plan)

- Tarih: 2026-12-09 08:09 · süre 90 sn · Codex çıkışı 0 · token 21.326
- Girdiler: docs/PM_MESAJ_138.md, docs/ZEYDIN_GOZU.md, docs/tartisma/PM_138_plan_taslak.md

## Eleştiri (Codex, değiştirilmeden)

1. [KRİTİK] Kurulum, kare başına süre sınırı olmadan beş aşamaya ayrılıyor ve yetişmeyen işler dalışın tek karesine yığılıyor. — Gerekçe: iPhone’da 32 ms ölçülen tahta düzeninin alt işleri yine aynı kareye sığdırılırsa oyuncu ilk girişte aynı takılmayı görebilir. (Kanıt: PM_138_plan_taslak.md §1, md. 1 ve 6; PM_MESAJ_138.md §0–1)
2. [KRİTİK] Test matrisi hızlı fiskeyi atlıyor ve düz itişte şeridin bırakıştan sonra en az 0,3 sn görünür kaldığını ölçmüyor. — Gerekçe: Düz ve sabırsız koşular geçse bile oyuncu hızlı hamlede yolu kaçırabilir veya açık renkli bir tahtada şeridi, eli ve ışığı seçemeyebilir. (Kanıt: PM_138_plan_taslak.md §3, md. 12; ZEYDIN_GOZU.md §2 ve §4)
3. [KRİTİK] Plan, 7 ve 25. bölümlerde oyuncunun öğretilen hamleyi yardım olmadan bir kez yapmasını kabul koşulu saymıyor. — Gerekçe: Kör izleyici kuralı doğru anlatabilirken ilk kez oynayan kişi el, şerit ve ışık kalkınca hangi hamleyi yapacağını hâlâ bilemeyebilir. (Kanıt: PM_138_plan_taslak.md §2–3, md. 8, 11–12; ZEYDIN_GOZU.md §3)
4. [ÖNEMLİ] Plan TestFlight 14 yüklemesinde bitiyor ve sonrasında iki geçişin iPhone `perf` kayıtlarıyla doğrulanmasını içermiyor. — Gerekçe: WebGL ve kurulum ölçümleri hedefi tuttururken menüden girişte veya kazanıp devam ederken iPhone’da hâlâ 20 ms’yi aşan kare çıkabilir. (Kanıt: PM_138_plan_taslak.md §1 ve §3, md. 6 ve 13; PM_MESAJ_138.md §1 ve §2, karar 7)
5. [ÖNEMLİ] Değişen çıkıntılara ayrılan bir saniyenin tamamı animasyona gidiyor ve kabul kontrolü oyuncunun açılan parçayı kendisinin çıkardığını aramıyor. — Gerekçe: İzleyici değneğin kuralını doğru söyleyebilirken oyuncu hangi çıkıntının düzeldiğini ve bunun hangi parçanın yolunu açtığını kaçırabilir. (Kanıt: PM_138_plan_taslak.md §2, md. 11; ZEYDIN_GOZU.md §3)
6. [ÖNEMLİ] Değnek derste bölge seçildiği anda uygulanıyor, ancak kabul kontrolü oyuncunun normal oyundaki ayrı onay adımını anlayıp tamamladığını sınamıyor. — Gerekçe: İlk kez oynayan kişi bölgeye dokunduktan sonra derste gördüğü değişikliği bekleyip bir dokunuş daha gerektiğini anlamayabilir. (Kanıt: PM_138_plan_taslak.md §2, md. 11; ZEYDIN_GOZU.md §3)
7. [ÖNEMLİ] Zincir gösterimi sürerken dokunma kapısı 2,4 sn’de açılıyor ve kontrol sabırsız oyuncunun takılma anını görüp görmediğini aramıyor. — Gerekçe: İzleyici tokmağı doğru tanısa bile ilk kez oynayan kişi erken dokunup zincirin hangi parçayı nasıl durdurduğunu kaçırabilir. (Kanıt: PM_138_plan_taslak.md §2–3, md. 8–9 ve 12; ZEYDIN_GOZU.md §2–3)
8. [ÖNEMLİ] 664’te ders kutusu için eklenen ölçüt yalnız karartılmış parçalarla çakışmayı arıyor. — Gerekçe: Kutu aydınlatılmış hedefi, eli, dokunma işaretini veya zinciri kapatırken bu ölçütü geçebilir. (Kanıt: PM_138_plan_taslak.md §2, md. 7; ZEYDIN_GOZU.md §1 ve §4)
9. [ÖNEMLİ] Kazanma ekranının kabulü yerleşimi ölçüyor, övgü metninin o galibiyete özgü gerçek bilgi taşıyıp taşımadığını sınamıyor. — Gerekçe: Her galibiyette aynı cümle gösterilse veya alt yazı başlığı tekrarlasa bile iki ekran boyutundaki yerleşim kontrolü geçebilir. (Kanıt: PM_138_plan_taslak.md §2–3, md. 10 ve 12; ZEYDIN_GOZU.md §5)
10. [KÜÇÜK] Kazanma başlığı Parça ve Süre kutularının 4 pt altına yerleştiriliyor, oysa tamamlandı tanımı yazıyla kutu arasında en az 8 pt istiyor. — Gerekçe: Başlık kutulara değmeden de telefonda sıkışık görünebilir ve üst üste binme kontrolünü geçebilir. (Kanıt: PM_138_plan_taslak.md §2, md. 10; ZEYDIN_GOZU.md §1)

## Cevaplar (yapımcı: Claude Code)

1. KABUL: kurulum zaten kare başına 4 ms bütçeyle bölünüyor (aşama sayısı değil süre sınırı); yetişmeyen kalan, eski kurulum anında biter. Ölçütler: Cost136 'level.*' tek karede ≤ 8 ms ve [dalis] satırı 'önceden N kare, bitti'; bitmiyorsa yalnız görünmeyen hazırlığın öne alınma payı büyür (dalış süreleri aynı).
2. KABUL: 7 ve 25'e hızlı fiske de eklenir (PM_137'deki gibi); bırakınca şeridin kalma süresi (ort./en az) testçi tablosunda zaten ölçülüyor, raporda verilir (≥ 300 ms).
3. KABUL (7): uygulamada oyuncunun ikinci zincirli çifti yardımsız çıkardığı (zincirli hamle, el/ışık yok) testçi kaydından okunup raporlanır. RET (25): booster derslerinde 'şimdi sen kullan' zorunluluğu yok (ZEYDIN_GOZU §3, 133); kabul ölçütü açılan parçayı oyuncunun kendisinin çıkarması.
4. KABUL (sonraya): iPhone perf satırları Zeyd'in TestFlight 14 ile yapacağı 3 telefon kontrolünden gelir; raporda 'Zeyd'in yapacakları'na yazılır, satırlar sonraki görevde SELECT ile okunur. Bu görev WebGL + Cost136 ölçümüyle biter.
5. KABUL: değişen çıkıntılar büyüme animasyonundan (1 sn) sonra 0,3 sn daha tutulur (linger 1,3); açılan parça parlıyor ve sonraki adım oyuncunun o parçayı kendisinin kaydırmasını istiyor (testçi kaydında 'surukle acilan' hareketi oyuncunun).
6. RET (PM'e soru): ayrı 'Şimdi onayla.' adımıyla 25 en az ~19 sn (testçi ölçümü: bölge→onay 3,4 sn); ≤ 15 sn için derste bölgeye dokunmak değneği uygular. Normal oyunda onay düğmesi 'Değiştir!' yazısıyla aynen. PM'e soru olarak raporda.
7. KABUL: kapı 2,4 sn = sahnenin takılma kısmı (1,7 sn) + 0,7 sn; sahne dönmeye devam eder ve tahtadaki gerçek ders aynı sırayı (takıldı → önce bunu aç → birlikte) adım adım yaptırır. Sabırsız koşuda geçiş anındaki kare raporda.
8. KABUL: ince satır, normal kutunun bütün kaçınma listesiyle (aydınlık parça, el, dokunma işareti, zincir, şerit/yol, rozet, çerçeve) yerleşir; denetime ek olarak karartılmış parçalarla kesişme 0.
9. RET: bu görevde kazanma ekranının metni değişmiyor (PM §2.4 yalnız yerleşim); Jigo satırının kuralı PM_130'daki gibi.
10. KABUL: başlık harfleri kutuların 8 pt altında.
