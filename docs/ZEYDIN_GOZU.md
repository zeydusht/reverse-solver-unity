# Zeyd'in gözü: "tamamlandı" tanımı

Bir iş, aşağıdakilerin hepsi tutunca biter. Testlerin geçmesi yetmez: Zeyd telefonu eline aldığında 2 dakikada temel bir eksik bulmamalı.

**Kural:** Her yeni Zeyd geri bildirimi buraya bir satır olarak eklenir (PM de ekler). Satırın sonunda kaynağı durur: `(kaynak)`.
Kaynak kısaltmaları: QA1 = PM_124 (iPhone QA turu 1, 30 Kas), QA2 = PM_126 (QA turu 2, 1 Ara), 127 = PM_127 (2 Ara), 5Ara = PM_127'yi telefonda oynadıktan sonra (PM_130 §B0), 131 = PM_130'u telefonda oynadıktan sonra (5 Ara 22:20, PM_131 §0), 133 = p132'yi oynadıktan sonra (6 Ara 16:45, PM_133 §0).

## 1. Telefon boyutu
- Her ekran 390×844'te ve 3x'te **yakından** kontrol edilir: çerçeveye oturma, boşluk, taşma, üst üste binme, kesik yazı. (QA1, QA2)
- Avatar, kart, rozet: daire halkanın iç çapına birebir, karakter ortada; "düzeldi" demeden önce büyütülmüş 3x görüntüyle bakılır (iki kez kaçtı). (QA1, QA2)
- Yazı hiçbir çubuğa, düğmeye, kutuya değmez; arada en az 8 pt boşluk. (QA2, 127)
- Uçan ikon, efekt ya da el bir düğmenin üstünden geçmez. (127)
- Kilitli/boş öğe "yükleniyor" gibi değil, açıkça kapalı görünür. (QA2)
- Ders yazısı **boş bir yerde** durur (HUD ile tahta arası, tahtanın karanlık boş kısmı ya da tahtanın altı); eldivene, görülmesi gereken parçaya, zincire **asla** binmez. Ölçü Toon Blast: her şey milimetrik. (131)
- **Genel UI kuralı:** Bir yere bir şey koyuyorsan tam otursun, aynı boyutta olsun, kenarda boşluk kalmasın, 3D gibi dursun. Bütün ekranlarda. (133)
- Parça üstündeki her rozet (zincir diski, kilit, bomba) parçanın iç güvenli alanında durur; çıkıntı ve girinti hiçbir pikselde örtülmez. (133)
- Ana menünün alt gezinme çubuğu sol, sağ ve alt kenarı tamamen kaplar; altından ya da kenarından arka plan görünmez (safe area dahil). (131)
- Çıkış onayı küçük bir "Emin misin? Evet / Hayır" kutusudur; eski altın süslü büyük pencere değil. (131)

## 2. Doğal oynayış
- Her etkileşim dört tarzda denenir: **hızlı fiske** (< 0,08 sn), **düz itiş** (~0,15 sn, basılı tutmadan), **yavaş çekme**, **sabırsız dokunuş** (açıklamalara hemen dokunur, rastgele yerlere basar). (ekip)
- Yalnız yavaş oynayınca görünen şey "yok" sayılır. (ekip)
- Yol şeridi her itişte görünür: fiskede ve düz itişte de; bırakınca en az 0,3 sn kalır. (5Ara)
- Ses parmağın ittiği an gelir, çıkışta değil (≤ 0,1 sn). (QA2)
- Yanlış dokunuşta küçük sallanma ya da işaret olur; oyun dokunuşu sessizce yutmaz. (QA1)
- Bitmiş/boş tahta bir an bile görünmez. (QA2)
- Hiçbir ders öğesi (kutu, mini sahne, el, "Harika!", görev kutusu) parmağın altına girip hamleyi engellemez; parçanın ortasına basıp itince parça hareket eder. (131)
- Kapalı yolda bırakılan hamlede takılan şey (çıkıntı, yoldaki parçanın kenarı, duvar, kilit) kırmızı parlar: oyuncu **neden** takıldığını görür. (131)

## 3. Öğretim
- Okutarak değil, **yaptırarak** öğretilir. Bölüm başında okuma kartı yok. (QA2)
- İlk kez gören biri engelin kuralını **kendi cümlesiyle** söyleyebilmeli. (ekip)
- Her engel ders içinde bir kez de **yardımsız** uygulatılır. (5Ara)
- Ders, engelin kendisini gösterir: önce başka bir şey yaptırıp sonra "engeli çıkar" demek öğretmek değildir; sayının azalması, patlama ya da takılma gözle görülür. (5Ara)
- Açıklamayı geçmek için düğme yok: kutu çıktıktan kısa süre sonra ekranın herhangi bir yerine dokunmak geçirir. (5Ara)
- Ders bölümü kısa: gösterme ≤ 15 sn, bölüm ≤ 60 sn; ders dışında zorluk yok, ~16–20 parça. (QA2, 5Ara)
- Ders bölümlerinde can gitmez; süre gösterme kısmında durur. (QA2, 5Ara)
- Bütün dersler aynı dili kullanır: kilit, zincir, bomba, duvar; makas, çekiç, saat, değnek. Hiçbiri yarım kalmaz. (QA1, 5Ara)
- Ders "hiç bilmeyen biri tam olarak anlıyor mu" diye test edilir; anlamadığı tek adım bile dersi düşürür. (131)
- "Dokun" adımında ekran kararır ve dokunma işareti çıkar; oyuncu dokunması gerektiğini kendiliğinden anlar (1. bölümün "Selam ben Jigo"su). (131)
- Kilit dersinde kilidi açan hamle de rehberli: "Bunu çıkarınca kilit açılacak", kilit açılır, "Şimdi kurtar", sonra "diğerini sen kurtar". Rehberli kısımda karartma kalkmaz. (131)
- 1. bölümde sağ alttaki parça sağa itilince takılan çıkıntı kırmızıyla ve küçük bir canlandırmayla gösterilir. (131)
- **Önce göster, sonra anlat:** hamlenin sonucu (takılma kırmızısı, kilit açılması, kesilme, kırılma, patlama, çıkış) tamamen oynanmadan yazı çıkmaz. Adım adım. (133; "sonuçtan sonra ≥ 1,0 sn yazısız" **kaldırıldı (PM_140)**: sıradaki yazı hamle animasyonundan ≤ 0,3 sn sonra)
- Rehber bitince oyuncu bir başına bırakılmaz: önce "Mesela bunu kaydır" desteği, sonra 5 sn hareketsizlikte "Bak, bunu çıkarabilirsin". (133; PM_140: ilk destek yalnız 1. bölümde, 5 sn ipucu yalnız 1–3'te; 4+ ders bölümlerinde istenmeden ipucu yok)
- **Ders oyuncuyu bekletmez:** "Onu çıkar diyorsan çıkarırım, ama hemen ardından anında sıradakini söyle. Biraz da oynamamıza izin versin." Hamleden sonra 2–3 sn bekleme yok; girdiyi yalnız hamle animasyonu kilitler; açıklama 0,3 sn sonra dokunuşla ya da parçaya basınca geçer; kuralı gösterdikten sonra tahta serbest (en çok 2 zorunlu adım). (TestFlight 14, 140)
- Booster dersinde oyuncu booster'ın açtığı parçayı kendisi bir kez çıkarır, sonra "ne işe yarar" cümlesi gelir. Ders kullanımı ücretsiz, sonra açılış hakkı aynen (3); "şimdi sen kullan" zorunluluğu yok. (133)
- Seçim adımında booster yuvasının üstünde yalnız ok; el yuvayı kapatmaz. (133)
- Zeyd'in onayladığı ders görünüşü (makas, PM_126 öncesi) yeni işte bozulmaz; değişecekse önce/sonra karesiyle sorulur. (131)

## 4. Işık ve dikkat
- Yalnız ilgili şey aydınlık; ilgisiz yer, zemin, tahta dışı karanlık. Aydınlık alan parçanın kendi şeklinde. (QA1, 127)
- El, ok ve kutu önemli şeyi (kilit rozeti, bomba sayısı, zincir halkası, duvar) kapatmaz. (127)
- Tahtanın içinde ok yok; ok yalnız booster yuvası gibi HUD öğelerinde. (127)
- Açık renkli resimde de şerit, ışık ve yazı seçilebilir. (5Ara)
- El her zaman görünür, hiçbir kutunun altında kalmaz; "bunu kaydır" deyince el o parçanın üstündedir. (131)
- Yuvarlak düğmenin ışığı yuvarlak; kare ışık, açık köşe yok. (131)

## 5. Metin
- Kısa, doğal Türkçe; konu adı BÜYÜK HARF. (127)
- **Boş övgü yok**, tekrar eden yazı yok. Bilgi veren cümle ("üst üste 3 bölüm ilk denemede"). (5Ara)
- Başlığın altında aynı şeyi tekrarlayan yazı yok ("Harika!" + "Harika iş"). (5Ara)
- Gereksiz etiket yok ("No limit" gibi). (QA2)
- Uydurma sayı yok: yüzde ve oran yalnız gerçek oyuncu verisinden. (5Ara)
- Bütün harfler aynı fontta: ğ, ü, İ, ş başka fonttan çizilmez, "Ücretsiz"in Ü'sü bozuk olmaz. (131)
- "Alttaki", "diğerini", "sağdaki" gibi yer kelimesi tek başına kullanılmaz; neyin kastedildiğini el, şerit ve ışık gösterir. (131)
- "Ücretsiz" etiketi düğmenin altında, ortalanmış küçük yeşil hap; köşeli kutu değil. (131)

## 6. His
- Ses görüntüyle eş zamanlı (≤ 0,1 sn) ve seviyesi dengeli; kaydırma sesi müziği bastırmaz. (QA2)
- Animasyonda ani kayma veya sıçrama yok. (QA1)
- Ayarlar ya da Durdur açılınca müzik kesilmez, yumuşakça kısılır. (QA1)
- Zeyd'in onayladığı süreler değişmez (dalış, koridor, sandık ≤ 4 sn). (QA2)
- Zincirli parçada zincir sesi hep var: dokununca, sürüklerken, takılınca, çıkarken. (133)
- Sessiz modda oyun susar, titreşim kalır; başka uygulamanın müziğini kesmez. (QA2)

## 7. Zorluk
- Süreyle değil mantıkla zor. (gen3)
- Her kilit, bomba, duvar ve zincir gerçekten önemli; süs engel yok. Kilit bir şeyi tutar, erken düşmez. (gen3, kör test)
- Bomba kenarda değil; zincirli parçalar yan yana değil. (kör test)
- Bölümler birbirine benzemez; tuzak ve tıkanma anı olur. (kör test)

## 8. Ekonomi
- Ödüller hesaplı: başlangıç 500 altın (5000 fazla). (QA2)
- Sandık üç dokunuşla açılır (tık tık tık); ödül ortada büyük görünür, sonra altınlar sayaca uçar. Kazanma ekranında "booster açıldı" duyurusu yok; booster sandıktan çıkar. (133, QA2'nin "tek dokunuş"unu değiştirir)
- Sandık çubuğunda her bölüm Jigo'dan bir şey kazanılır (5 fırça = sandık); ikon bölmesine tam oturur. (133)

## 9. Kapsam
- İstenmeyen şey değişmez. (QA2)
- İstenmeden boyut/konum değiştirme: derste tahta, aynı bölümün ders dışı hâliyle aynı boyda ve yerde. (132)
- Dersten sonra bölüm boş kalmasın: booster dersinden sonra düşünmeyi gerektiren iş (≥ 8 parça, bir engel) kalır ve oyuncu booster'ı bir kez kendisi kullanır. (132)
- Gösterilen hamle mantıklı olsun: el, şerit ya da mini sahnenin gösterdiği hamle, öğretilen engel olmasa çalışmalı. (132)
- Çekiç bombayı ve kilidi kıramaz; zincirde yalnız vurulan parça kırılır. Oyunu en zor yapan şeyden doğrudan kurtulmak haksızlık. (132)
- Saat dersinde gerçek bir zorluk olsun: süre sıkı, tahtada engel; saatsiz bitirmek zor. (132)
- Sandık bir dokunuş bekler ("Sandığa dokun!"), dokununca açılır. (132)
- İş kısa sürsün: masa başı mantık kontrolü build'den önce, en çok 3 tur, hedef 3 saat. (132)
- Değişiklikler bayrakla geri alınabilir (`&x=0`). (127)
- İlerlemeyi silen her şey onay ister ("Çıkarsan bu bölüm baştan başlar"). (QA2)
- `live/` ve iOS build'i yalnız Zeyd'in onayıyla. (PM)
- Geçişler her karede 60 FPS: menü ↔ bölüm, kazan/kaybet/sandık → menü; ilk açılış dahil ("60'tan 30'a takılıyor, kusursuz olsun"). (136)
