# PM_137_plan: Codex eleştirisi (plan)

- Tarih: 2026-12-08 08:20 · süre 88 sn · Codex çıkışı 0 · token 22.201
- Girdiler: docs/PM_MESAJ_137.md, docs/ZEYDIN_GOZU.md, docs/tartisma/PM_137_plan_taslak.md

## Eleştiri (Codex, değiştirilmeden)

1. [KRİTİK] Oyuncu ilk bölümü hızlı bitirirse plan, kalan ısınma işini kazanma ekranından hemen önceki ölçüm dışı kareye bırakıyor — Gerekçe: Oyuncu geçişte takılmayı hissederken ölçüm tablosu 20 ms hedefini tutturabilir. (Kanıt: PM_137_plan_taslak.md §2.5, PM_MESAJ_137.md §2)
2. [ÖNEMLİ] Zincir ve değnek derslerinin kabulünde, ilk kez izleyen kişinin telefonda normal boyutta hangi çıkıntının yolu kapattığını gösterebilmesi şartı eksik — Gerekçe: Kırmızı parlamayı fark eden oyuncu, ışığın hangi çıkıntıya ait olduğunu seçemezse hamlenin neden durduğunu anlayamaz. (Kanıt: PM_137_plan_taslak.md §3.9, §3.12 ve §4, ZEYDIN_GOZU.md §2–3)
3. [ÖNEMLİ] Yeni oyuncu testi düz itişi ve sabırsız dokunuşu kapsıyor, ancak hızlı fiske ve yavaş çekme sırasında şeridin, elin ve ışığın seçilebilirliğini sınamıyor — Gerekçe: Düz itişte görülen şerit fiskede parmak kalktıktan sonra 0,3 saniye kalmayabilir ve açık renkli tahtada el ile ışığın gösterdiği hedef gözden kaçabilir. (Kanıt: PM_137_plan_taslak.md §4, ZEYDIN_GOZU.md §2 ve §4)
4. [ÖNEMLİ] Ders testinin kabulünde oyuncunun engelin kuralını kendi cümlesiyle açıklaması ve benzer bir hamleyi bir kez yardımsız yapması eksik — Gerekçe: Oyuncu elin gösterdiği hamlelerle dersi bitirip aynı engelle tek başına karşılaştığında takılabilir. (Kanıt: PM_137_plan_taslak.md §4, ZEYDIN_GOZU.md §3)
5. [ÖNEMLİ] Ölçüm planında iPhone’da hangi geçişlerin `perf` satırları ve FPS göstergesiyle 20 ms hedefine göre sınanacağı belirtilmiyor — Gerekçe: WebGL tablosu geçse bile ilk menünün, kazanıp menüye dönüşün ve çıkış ya da kayıp sonrası dönüşün telefonda akıcı olduğu doğrulanmadan kalabilir. (Kanıt: PM_137_plan_taslak.md §1 ve §2.7, PM_MESAJ_137.md §0.2)
6. [ÖNEMLİ] Hızlı Koleksiyon dokunuşu için menü görünür görünmez yapılan ilk dokunuşu kapsayan bir kabul adımı yok — Gerekçe: Menüye dönüş akıcı ölçülürken hemen sonraki dokunuş kartlar hazırlanıyorsa yine takılabilir. (Kanıt: PM_137_plan_taslak.md §2.4 ve §2.7, PM_MESAJ_137.md §2)
7. [ÖNEMLİ] «Parça» sayacı testi yalnızca çözüm hamlesinden sonraki değeri ölçüyor — Gerekçe: Zincirli çift çıkarken sayaç geçici olarak tahtadaki parça sayısından sapıp hamle sonunda doğru değere gelirse test geçer. (Kanıt: PM_137_plan_taslak.md §3.10, PM_MESAJ_137.md §3)
8. [ÖNEMLİ] «Harika!» için animasyonun bitmesi tek koşul olarak yazılmış, sonucu izlemek için gereken bir saniyelik yazısız aralık da hamleye özgü bilgi de kabulde yer almıyor — Gerekçe: Oyuncunun dikkati çıkan parçadan hemen genel övgüye kayarsa hamlenin neyi değiştirdiğini gözden kaçırabilir. (Kanıt: PM_137_plan_taslak.md §3.11, ZEYDIN_GOZU.md §3 ve §5)
9. [ÖNEMLİ] Ders kutusunun tahta çerçevesine değmemesi, 7. ve 25. bölümlerde hamle boyunca hedef parçanın, zincirin ve elin açıkta kaldığını doğrulamıyor — Gerekçe: Kutu yerleşim kontrolünü geçse bile oyuncunun bakması gereken ayrıntıyı örtebilir. (Kanıt: PM_137_plan_taslak.md §3.8 ve §4, ZEYDIN_GOZU.md §1 ve §4)
10. [ÖNEMLİ] TestFlight öncesi Supabase kabulünde test oyuncusunun `excluded_players` kapsamında kaldığını doğrulayan adım eksik — Gerekçe: Beklenen deneme, hamle ve performans kayıtları gelirken test denemesi gerçek oyuncu ölçümlerine de karışabilir. (Kanıt: PM_137_plan_taslak.md §1, PM_MESAJ_137.md §1)

## Cevaplar (yapımcı: Claude Code)

1. KABUL: ısınma bölüm sırasında, karede tek görsel (≤ 3 ms) ve ilk sessiz karede başlar (1,5 sn bekleme yok). Bölüm ısınma bitmeden biterse kalan dilimler kazanma ekranının karelerine yayılır; ölçüm penceresinin içinde kalır, gizli bir 'ölçüm dışı kare' yok.
2. KABUL (kısmen): kör izleyiciye 7 ve 25 için 'hangi çıkıntı yolu kapattı, karede göster' sorusu eklenir. Telefonda normal boy için 1x kareler de verilir.
3. KABUL (kısmen): dokunulan dersler (7 ve 25) 4 tarzla (fiske, düz, yavaş, sabırsız) koşulur, diğerleri PM'in dediği gibi düz ve sabırsız. Şerit bu görevde değişmiyor.
4. RET: PM_137 §0.4 kapsamı sınırladı ('yardımsız ikinci zincir: şimdilik yok'). Kör izleyici kuralı yine kendi cümlesiyle söyler (CLAUDE.md adım 4).
5. KABUL: raporda iPhone listesi olacak: hangi akış (perf satırındaki adıyla), hedef 0 kare > 20 ms, Zeyd'in FPS göstergesinde neye bakacağı.
6. KABUL: S7 (menü görünür görünmez Koleksiyon) kabul tablosunda ayrı satır, hedef 0 kare > 20 ms.
7. KABUL: sayaç testi her olaydan sonra bakar (çıkış başladı, zincir eşi çıktı, hamle bitti), yalnız hamle sonunda değil.
8. KABUL (kısmen): övgü, çıkış animasyonu bittikten sonra başlar; testçi parçanın kaybolduğu kare ile övgünün ilk karesi arasındaki süreyi ölçer (≥ 0). 1 sn'lik ek yazısız aralık ve hamleye özgü övgü metni PM'e soru (metin PM_133'te onaylı).
9. KABUL: 664 ve 844 yerleşim denetimine ders kutusu ile tahta çerçevesi eklenir. Ders kutusu ile aydınlık parça, zincir ve el kesişmesi zaten 0 px kuralında.
10. KABUL: test adı TEST_ ile başlıyor. 020'deki dışlama kuralı ^(test|ic_) cihazı da dışarıda tutuyor. Yayın anahtarıyla görünümler okunamıyor; doğrulama SELECT'i rapora yazılır (PM çalıştırır).
