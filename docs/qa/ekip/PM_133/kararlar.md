# PM_133 kararlar ("Karar verdim: … çünkü …")

1. **Sonuç sırasında kutudaki "Harika!" sonucun parçası sayıldı, yeni metin sayılmadı.** Çünkü övgü sonucu anlatıyor, yeni bir kural söylemiyor; PM'in "önce göster" isteği yeni bilgiyi hedefliyor.
2. **Adımın kendi kutusu sonuç başlarken birkaç kare görünür kalabiliyor; bu "yeni metin" sayılmadı** (tur 1'de ölçer bunu yanlış alarm olarak yakaladı, düzeltildi). Çünkü kutu sonuçtan önce zaten ekrandaydı. Sonuç sırasında **yeni açılan** her yazı hâlâ KRİTİK.
3. **1,0 sn kapısına bir kare payı (0,1 sn) eklendi.** Çünkü tur 1'de kapı son meşgul kareden sayıyordu; ilk sessiz kareden ölçülen aralık 0,96–0,99 sn çıktı.
4. **1. bölümün ilk desteği "Kalanları sen kurtar. Mesela bunu kaydır." oldu.** Çünkü rehber orada bitiyor; tek başına "Mesela bunu kaydır" serbest oyuna geçildiğini söylemiyordu.
5. **2. bölüme ilk destek gelmedi, yalnız 5 sn ipucu var.** Çünkü 2. bölümün rehberi yok; PM'in "ilk destek" tanımı rehberin bittiği an.
6. **Engel derslerinin uygulamasında görev kutusu kaldı, ilk destek yok, 5 sn ipucu var** (PM §2).
7. **Booster dersinde 5. adım ("ne zaman kullanılır") düğmeyi gösteren dokunma adımı oldu.** Değneğin mini sahnesi kaldırıldı. Çünkü 6 adımlı akışta sahne, kutu ve düğme 664'te sığmıyordu (PM_132'de çakışmanın kaynağı).
8. **Saat dersinin "ne zaman" adımı saat dururken gösteriliyor.** Çünkü süre akarken okumak yavaş oyuncuyu kaybettirirdi.
9. **Saat uygulamasının süresi yavaş bottan hesaplanıyor: kalan hamle × 2,6 sn − 4 sn** (en az 8 sn). Çünkü yavaş oyuncu saatsiz yetişemesin, saatle (+10 sn) ya da bir "Tekrar dene"nin +10 sn'siyle yetişsin. Normal oyuncu (1,6 sn/hamle) saatsiz yetişir.
10. **Booster açılış duyurusu ve uçan ikon kapatıldı;** yalnız sandık bölümünde (5) booster sandığın ödülü olarak "+3 Makas" görünüyor. Diğer açılışlar (12, 17, 24) sessiz; booster dersin kendisinde tanıtılıyor.
11. **Sandığın 3 dokunuşu ekranın her yerinden sayılıyor,** yalnız sandığın üstünden değil. Çünkü PM_132'de "dokunmadım ama açıldı" ve "dokundum açılmadı" iki şikâyeti de oldu; sandık zaten ekranın ortasında.
12. **Sandık ödülleri sandığın yerinde (ekranın %42'si) beliriyor,** tam ortada değil. Çünkü ödüller sandıktan çıkıyormuş gibi okunuyor; gri perde ekranın tamamını kaplıyor.
13. **"Sandığa dokun!" yazısı sandıkla bölümün "+50"si arasına taşındı.** Çünkü tur 1 karesinde "+50"nin üstüne biniyordu.
14. **Çubuk ikonları bölme yüksekliğinin ~%99'u (22,4 pt), genişliğinin ~%89'u.** İkonlar kare; bölme 25,3 × 22,7 pt. İlk denemede (21,3 pt) fırça çapraz durduğu için küçük görünüyordu.
15. **Fırça ve yıldız Codex görsel üretimiyle çizildi;** boş bölmedeki gri silüetleri aynı resimden kodla (renk düz gri, saydamlık %55) üretildi.
16. **Kutu yapıldıktan sonra çevresine 1–10 px değiyorsa o kadar kaydırılıyor** (664, 1. bölüm: duvara 4 px, sahneye 1 px). Çünkü yerleştirme kutunun düğmesiyle birlikte gerçek boyutunu bir piksel farklı hesaplıyordu.
17. **1. bölümde parça takıldıktan sonra "Takıldı" yazısı beklerken aynı parçaya yeniden itiş, itiş olarak çalışıyor** (tur 1'de yutuluyordu, KRİTİK). Başka parçaya dokunuş yazıyı bekliyor.
18. **1. bölümde takıldıktan sonra yazı beklenirken aynı parçaya yeniden itiş, kırmızısız kısa bir sekme (0,3 sn).** Çünkü tur 2'de 2 sn'de bir iten oyuncu her itişte yeni bir 1,7 sn'lik kırmızı başlatıyor, "Takıldı" yazısı hiç gelmiyordu (düz itiş 73 itiş, süre doldu; sabırsız 32 itiş). İlk takılmanın kırmızısı (2 yanıp sönme) aynen.
19. **Takılma kartı açıkken (sahnesi bir kez oynamadan) yapılan dokunuş kaybolmuyor, sıraya alınıyor;** sahne bitince adım kendiliğinden ilerliyor. Çünkü tur 2'de kart parçanın üstündeyken itme dokunuşu yutuluyordu (KRİTİK, 2 tarzda). Test aracı bu dokunuşu "yutuldu" değil "kartın dokunuşu" sayıyor (oyunun `tapq`/`tapgo` kaydı).
20. **Sandık ödül anında "+3 Makas" yazısı perdenin altındaki sandık çubuğunun hizasında kalabiliyor.** Çünkü perde %70 (ölçüldü: başlık parlaklığı 172 → 72), çubuk o anda arka plan; ödülleri yukarı almak altın yığınının yazısıyla çakıştırıyordu.
