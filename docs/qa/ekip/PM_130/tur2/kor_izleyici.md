# PM_130 tur 2: kör izleyicinin cevapları (build 2)

Her ders bölümü için ayrı bir `yeni-oyuncu` ajanı (sonnet, taze bağlam); gördüğü yalnız `tur2/<bölüm>/ozet/` kareleri, KARELER.md (yalnız ne yaptığı) ve tek cümlelik amaç ("Tahtadaki bütün parçaları çıkararak bölümü bitir."). PM dosyası, kod, belge yok. Cevaplar kısaltılmadan aşağıda; her birinin altında ana Claude'un değerlendirmesi.

## Özet (tur 2)

| Bölüm | Ders | Kural (kendi cümlesi) | Tur 1 | Tur 2 |
|---|---|---|---|---|
| 3 | kilit | doğru, sayının anlamıyla | geçti | **geçti** |
| 6 | makas | doğru, neden-sonuçla ("bağ kesilir, parça kurtulur") | **kaldı** | **geçti** |
| 7 | zincir | doğru, cezayı gördü | geçti | **geçti** |
| 11 | bomba | doğru | geçti | **geçti** |
| 13 | çekiç | doğru | geçti | **geçti** |
| 18 | saat | doğru, donmanın bitişini gördü | geçti | **geçti** |
| 21 | duvar | doğru, cezayı gördü | geçti | **geçti** |
| 25 | değnek | yalnız yazının tekrarı ("sonucunu görmedim") | geçti (sınırda) | **kaldı** |
| 1 | rehber | doğru | geçti | **geçti** |
| 2 | yol şeridi | temel kural doğru; şerit "çok soluk, anlamı anlaşılmıyor" | geçti | **geçti** (şerit bulgusu kalıyor) |

Tur 2'de ölçüt sıkı uygulandı: kör izleyici kuralı yalnız ekrandaki yazıdan okuduğunu ve sonucunu görmediğini söylüyorsa **kaldı**. 25 bu yüzden kaldı (tur 1'de aynı durum "sınırda" geçmişti). 2 tur sınırı doldu: 25 ve şerit bulgusu rapora ve PM'e.

## 3. bölüm (kilit)

### 1. Bu bölümde ne öğrendim (kendi cümlemle)
- Kilitli parçanın üstündeki sayı, kaç hamle sonra kilidin açılacağını gösteriyor. Ben başka bir parça çıkardıkça sayı 1 azalıyor, 0 olunca (kilit kalkınca) parça çıkabiliyor. k05'te 3, k06'da 2, k09'da 1, k11'de "Kilit açıldı! Şimdi çıkar." ve kilit yok.
- Kurala uymazsan ne olur: kilitliyken çıkarmayı denersem parça çıkmıyor. Bunu yalnız yazıda okudum (k01, "Bu parça KİLİTLİ. Kilit açılmadan çıkamaz."). Karelerde kilitli parçayı iten bir deneme ve ceza görmedim. k04'te yalnız el sağa itiş gösteriyor, sonuç k05'te yok.
- Kendi başıma çözdüm mü: hayır. k10'da "kendi seçtiğim parça" ile 1 hamle yaptım (13 parça, sayı 5). Ama k11'de hâlâ el ve yazı yönlendiriyordu. Kilitli parçayı elsiz ve yazısız çıkardığım kare yok. Kare k12'de (yazı: "Şimdi diğer kilidi sen aç!") ikinci kilit (4) açılmadı. Parça sayısı 12'den 10'a düşünce k14'te kilit 2 oldu. İkinci kilidi açıp çıkardığım kare yok.

### 2. Nerede ne yapacağımı bilemedim
- k01-k04: Yazı üstüne yazı geliyor ("Bu parça KİLİTLİ", "Kilitli parçayı itmeyi dene", "Kilitli! Sayı 0 olunca açılır", "Kilit 3 hamle sonra açılacak"). Dört kare boyunca beklemek zorunda kaldım. Sayının ne olduğunu ancak k05-k07'de ("Her hamlede sayı 1 azalır") öğrendim.
- k01-k03'te ilk yazı "kilitli parçayı it" diyor, ama k05'te el kilitsiz parçaya gidiyor. Hangisini itmem gerektiğini yazıdan değil elden çıkardım. k12-k14'te yazı yok, el de yok, ne yapacağım belirsiz.
- k15 bölüm sonunda geçen süre 0:36 diye görünüyor, ama "Süre" sayacının ne anlama geldiğini hiç öğrenmedim.

### 3. Neyi fark etmedim ya da göremedim
- Düz itişte parçanın gideceği yolu gösteren işaret: k03, k04, k06, k07, k10, k11, k13, k14, k16'da el + açık renkli yatay şerit (düşük görünür) var. Şerit hem solda hem sağda, hem yukarıda görünüyor. Soluk ve yarı saydam, parçanın tam hangi yönden çıkacağını netleştirmiyor. k11'de şerit sağa uzanıp kenara taşıyor, k13'te ise sadece küçük bir sütun parıltısı var. k12'de şerit yok, k15'te yok. k02'de el ile şerit yok, yalnız el.
- k10'da sol üstteki parça turuncu parlak görünüyor, k11'de sayı 5, ama "13 parça" yazısı ve kilit 5 karelerde küçük kayıyor. Sayının azaldığı ana (k08'de 1 → k10'da 5?) dikkat edemedim: k08'de kilit 1, k10'da kilit açılmış ve çıkmış parça sayısı 13. Yani sayı 0'a gidiş görünmeden geçti.
- k17 (yavaş çekme): parçayı çekerken yön işareti yok; karede yalnız el ve "KİLİTLİ" yazısı var. Çekmenin kilitliyken çalıştığı veya çalışmadığı belli değil.
- k18 (sabırsız): iki dokunuş sonrası kutu hâlâ duruyor (k01 ile aynı). Yazının hemen kapanmadığını gördüm, ama dokunmanın bir şey yaptığını göstermiyor.

### 4. Üst üste binme, taşma, kayma
- k03/k04/k05: yazı kutusu tahtanın üst satırını (en üst iki parça satırı) kapatıyor, el de yazının altında kalıyor. k07/k09/k11'de kutu, parçaların bir kısmını örtüyor ve "Parça/Süre" üstünden aşağı iniyor. Kutunun yeri sürekli değişiyor (üstte, ortada, altta), zıplıyor.
- k12: "Harika!" yazısı sağdaki parçanın üstünde, tahtanın içinde yarısı kesik ("Harika!" ile kenar). k15: dev "Harika!" yazısı üstteki "Parça" ve "Süre" etiketlerini kapatıyor, 0:36 ve 0 sayısı arkada solgun.
- k01: "Bütün parçaları tahtadan çıkar!" üst bandı ile "Parça/Süre" etiketlerinin üst kenarı birbirine çok yakın, kısmen iç içe. k04'te alttaki Jigo balonunun ok ucu butonlara değiyor.

### 5. Bölüm sonu ekranı
- k15 yazıları: "Harika!", "+50" (altın simge), 5 kutulu yıldız şeridi (3 dolu yıldız + sandık), "Bölüm 4", "Menü". Karakter sözü yok, konuşma balonu görmedim.
- "Harika!" her bölümün sonunda söylenebilecek boş bir övgü. "+50" ve 3 yıldız bu bölüme özgü bir sayı gibi görünüyor ama neye göre verildiğini anlatmıyor. Kilit hakkında hiçbir şey öğretmedi. Hangi yıldızı neden aldığımı, süreyi, hamleyi bilmiyorum.

KURAL: Kilitli parça çıkamaz; üstündeki sayı her hamlede 1 azalır, 0 olunca kilit açılır ve parça çıkarılabilir. (Kilitliyken denersem ne olacağını karelerde görmedim, yalnız yazıda okudum.)

**Değerlendirme:** kural doğru, kendi cümlesiyle ve sayının anlamıyla → **geçti**. Kalan (tur 1'den): kutu tahtanın üst satırını örtüyor (k03–k05; kutu önemli simgelerden ve aydınlık alandan uzak, ama karanlık parçaların üstüne konabiliyor); kilitli parçayı itme denemesinin ("hata") sonucu sete girmedi (set seçimi; testçide adım oynandı); "Harika!" tahtanın sağ kenarında kırpık (k12). Tur 1'deki "Son hamle: kilidi sen aç!" belirsizliği bu kez söylenmedi.

## 6. bölüm (makas)

### 1. Bu bölümde ne öğrendim (kendi cümlemle)
- Makas düğmesini seçip iki parçanın birleştiği yere dokununca o bağlantı kesiliyor. Altın düğmeli işaretler ("Kesmek istediğin birleşime dokun", k03) kesilebilecek bağlantıları gösteriyor. Kesince alt sıradaki iki parçanın arasındaki çıkıntı ve girinti kayboldu (k04'te makas, k07'de düz kenar). Yazı da "Makas iki parçanın bağlantısını keser" ve "Bir parça çıkıntıya takılınca kullan" diyor (k05, k06). Bunu gördüm ve okudum, ama bağlantı kesilince parçanın neden çıkabildiğini tam anlamadım. Kilidin üstündeki sayının (7, 6, 5) ne anlama geldiğini de anlamadım. Sayı her parça çıktıkça düştü (k07, k08, k09), ama bu bir kural olarak yazılmamıştı.
- Kurala uymazsan ne olur: ceza ya da tehlike görmedim. Yalnız yazıda okudum.
- Engeli kendi başıma çözmedim. Makası el ve karartmayla yönlendirilerek kullandım (k01–k04). Sonraki iki itişi (k08, k09) makassız yaptım ve parçalar çıktı. Ama bölümün akışı bana yol gösterdi, yardımsız çözdüm demem doğru olmaz.

### 2. Nerede ne yapacağımı bilemedim
- k01 ve k02 aynı görünüyor. İkisinde de "MAKASI seç!" yazısı ve aşağı ok var, ben bekledim. İkisi arasında fark görmedim.
- k03'te ekranda çok şey var: "Sihirli Makas!" başlığı, "Kesmek istediğin birleşime dokun", yaklaşık 20 altın düğme ve "Bu EKLEMİ kes!" kutusu. Bu kutu kesilecek yerin üstünde değil, tahtanın ortasında duruyor ve birkaç bağlantıyı kapatıyor. Elin gösterdiği yere dokundum, hangi bağlantı olduğunu en çok eli görünce anladım.
- k06'da el yazının altında yukarı bakıyor ve makas düğmesinin üstünde değil, ekranın ortasında duruyor. Beni bekletti. "Takılınca kullan" cümlesinin ne zaman kullanacağımı söylediğini anladım ama nerede takıldığını göstermedi.
- k07'den sonra tahtada hangi parçaya dokunmam gerektiğini gösteren bir işaret yok. Parmağı kaldırdığım iki karede (k08 sola, k09 yukarı) ne yaptığımı sezgiyle seçtim.

### 3. Neyi fark etmedim ya da göremedim
- İtişte parçanın gideceği yolu gösteren işaret: k08'de görmedim. k09'da parçanın üstünde, tahtanın dışında soluk yeşil bir dikdörtgen şerit var (yaklaşık x 208–316, y 405–600). Yol işareti olup olmadığını bilmiyorum, çok soluk. Hızlı fiske (k11) ve yavaş çekme (k12) karelerinde yalnız makas ekranı var, bu iki tarzın itiş yolunu göstermediğini söyleyebilirim ama karşılaştıramam.
- k05'te iki parçanın altında soluk beyaz şeritler var (y 1250–1350). Ne olduğunu anlamadım.
- k06'da tahtanın altında küçük bir parıltı var (yaklaşık x 330, y 1180), kesilen bağlantının yeri olabilir. Çok küçük ve soluk.
- k04'te makas animasyonu sırasında düğme boş yeşil görünüyor, makas ikonu kaybolmuş. Sonraki karelerde geri geliyor.
- Kilit sayısı 7'den 6'ya, 5'e düşüyor (k07→k09), bunu yalnız sayıya bakarak fark ettim. Parça sayacı 25'ten 24'e, 23'e düşüyor. İkisinin neden birlikte azaldığını anlamadım.

### 4. Üst üste binme, taşma, kayma
- k03'te "Bu EKLEMİ kes!" kutusu birkaç altın düğmenin ve bağlantının üstüne biniyor. El, çıkıntının ortasındaki düğmenin üstüne biniyor.
- k03'te "Sihirli Makas!" başlığının solundaki makas ikonu şeridin dışına taşıyor. Sağdaki × işareti çok soluk ve şeridin ucuna yapışık.
- k01'de "Ücretsiz" etiketi makas düğmesinin altına biniyor, düğmeyi kısmen örtüyor.
- k10'da "Harika!" başlığı sayaç kartlarının ("Parça 0", "0:42") üstüne biniyor ve onları kısmen kapatıyor. Alttaki "Menü" düğmesi alt çubuktaki ikonların üstüne biniyor.
- Öğelerin kareler arasında zıpladığını görmedim.

### 5. Bölüm sonu ekranı
- k10'daki yazılar: "Harika!", "+50" (altın parça), "Bölüm 7" (yeşil düğme), "Menü" (mavi düğme). Karakterin ayrı bir sözü yok, gülüyor ama konuşmuyor. Ayrıca 5 kutulu ve sandıklı bir ilerleme şeridi var, ilk kutu dolu.
- "Harika!" her bölümün sonunda söylenebilecek boş bir övgü. "+50" bu bölüme özgü bir sayı olabilir ama neden 50 olduğunu söylemiyor. Şerit ve sandığın anlamını bilmiyorum. Ekran bana makas hakkında bir şey öğretmedi.

KURAL: Makası seçip iki parçanın birleştiği yere dokunursan o bağlantı kesilir (çıkıntı kaybolur), böylece parça kurtulur; kilitteki sayının anlamını anlamadım.

**Değerlendirme:** kural doğru, neden-sonuç ile ("bağlantı kesilir, çıkıntı kaybolur, parça kurtulur"); kesilen bağı karede gördü (k04, k07 "düz kenar") → **geçti** (tur 1'de **kaldı**; düzeltme: kesilen çıkıntının eriyerek gitmesi ve derste ışığın 4 sn kalması). Kalan: "Bu EKLEMİ kes!" kutusu birkaç eklemin üstünde (k03); kilit sayısı bu bölümde açıklanmıyor (3. bölümün dersi; kör izleyici yalnız bu bölümü gördü).

## 7. bölüm (zincir)

### 1. Bu bölümde ne öğrendim (kendi cümlemle)
- Kural: Zincirle bağlı iki parça birlikte hareket eder; ikisinin de çıkış yolu açık olmalı. Biri çıkamıyorsa diğeri de çıkmaz. Yol açılınca ikisi aynı anda çıkar ve parça sayısı 2 düşer (k08'de 18'den 17'ye geçti, k07'de 16'ya geçmedi, k08 17 gösteriyor). Ben bunu şöyle okudum: k05'te sağdaki mavi çifti yukarı iterken "Çıkamadı! Önce öbür ucun YOLUNU AÇ." yazısı çıktı, parça yerinde kaldı. Üstteki parça kaldırılınca çift çıktı (k06 ve k08, "Harika!").
- Kurala uymazsan ne olduğunu karelerde gördüm mü? Yalnızca "çıkamadı" sonucunu gördüm. Parça yerinde kaldı ve yazı çıktı (k05). Süre ya da can kaybı görmedim; süre 1:00'da sabit kaldı. Cezayı yazıdan değil, parçanın kıpırdamamasından anladım.
- Engeli yardımsız çözdüm mü? Hayır. İlk çifti el, karartma ve yazıyla çözdüm (k03 ile k08 arası). İkinci, turuncu çifti (k09 "Şimdi diğer çifti sen çıkar!") yazı dışında yardımsız çıkardım (k10, k11); ekranda el ya da karartma yoktu. Yine de çözüm yolunu seçerken kendi başıma düşündüğüm bir an görmedim, çünkü kareler arası boşluk büyük (k11'den k12'ye 18 saniye).

### 2. Nerede ne yapacağımı bilemedim
- k01 ve k02: İki ipucu kutusu aynı anda üstte ve altta duruyor. Üstteki kutu "Bir ucu takılınca ikisi de kalır" diyor ve küçük bir şema gösteriyor, alttaki kutu "Bu ikisi ZİNCİRLİ. Birlikte hareket ederler." diyor. İkisini de okumak zorunda kaldım, bekledim. Hiçbir şey dokunmamı istemiyordu.
- k03: "Bunu kaydırmayı dene." yazısı ve el geldi. Elin yönü belli, ama parçanın ne yöne gideceği başta net değil; elin yanındaki soluk şerit sağa işaret ediyor. Sağa kaydırdım (k04), parça biraz sağa kaydı ama çıkamadı. Neden çıkamadığını ancak k05 yazısından anladım.
- k09: "Şimdi diğer çifti sen çıkar!" yazısı var, hangi çift olduğu işaretlenmemiş (el ya da vurgu yok). Turuncu çifti kendim buldum, ama başka parçaları (sağdaki boş kareler dışında) da deneyebilirdim.
- k12'ye kadar 18 saniyelik boşluk var; son çift çıkışı karelerde görmedim.

### 3. Neyi fark etmedim ya da göremedim
- k01 ve k02: Üst kutudaki şema çok küçük. Sol-üstteki turuncu çifte benzeyen şeyin ne olduğunu anlamadım; k13'te şemadaki parça biraz kaymış, ama bunu fark etmem zor. Şemada "bir ucu takılınca ikisi de kalır" cümlesini şemadaki hangi parçanın takıldığıyla eşleştiremedim.
- Yol işareti: k03, k04, k06, k08'de elin yanında/arkasında soluk, yarı saydam beyaz bir şerit görüyorum. Parçanın sağa gideceği yönü gösteriyor gibi, ama çok soluk ve ekranın sağ kenarına taşıyor; kolay fark edilmiyor. k10 ve k11'de (düz itiş, işaretsiz parça) böyle bir şerit yok; yalnızca k10'da sol üstte çok soluk bir parıltı var, tam emin değilim. k13 (hızlı fiske) ve k14 (yavaş çekme) karelerinde de aynı soluk şerit sağ kenarda duruyor; yani şerit hem fiskede hem yavaş çekmede aynı soluklukta, ayırt edilmiyor. Yavaş çekmede (k14) parça tam çekildiği yöne uzanıyor, şerit sağda ayrıca duruyor; hangisinin yol işareti olduğu net değil.
- k06 ve k08'de "Harika!" yazısı zincirin tam ortasına biniyor; zincir ve el gözümden kayboldu.
- k05'te "Çıkamadı!" yazısı alt kutuda; üstteki eski kutu ("Önce yolu aç, sonra ikisi çıkar") şemasında parçalar yatay değil dikey duruyor, yani asıl engelin üst parça olduğunu şema bana söylemiyor, yalnız yazı söylüyor. El sağ üstte, kutunun arkasına yarı gizlenmiş, sadece yarısı görünüyor.

### 4. Üst üste binme, taşma, kayma
- k03, k04, k06, k08, k13, k14, k15: Beyaz soluk şerit ekranın sağ kenarına taşıyor; tahta çerçevesinin dışına çıkıp ekran dışına kadar uzanıyor.
- k05: El, üstteki ipucu kutusunun sağ kenarına biniyor ve yarısı kutunun arkasında kalıyor.
- k06: "Harika!" yazısı zincirin üstüne biniyor; el de zincirin üstünde. Zincir ve yazı birbirine karışıyor.
- k01 ve k02: Üst kutu tahtanın sağ üst köşesini örtüyor; o köşedeki parça (üst sağ) kutunun altında kalıyor. Ayrıca üstteki kutunun şeması kutunun üst kenarına yapışık, parça şeması çerçeveye değiyor (k01, k02, k03: şemadaki en üst küçük parça kutunun üst kenarından taşıyor gibi).
- k04: Zincir ve parçalar sağa kaydığında zincir ucu çerçevenin sağ kenarına değiyor.
- k13 ile k03 arasında ipucu kutusundaki şemada küçük bir kayma var: k13'te şemadaki üst parça sağa kaymış, diğer karelerde yerinde.

### 5. Bölüm sonu ekranı
- k12: Başlık "Harika!". Altında "+50" ve altın puzzle parçası simgesi, ardından beşli bir ilerleme çubuğu (iki kutu dolu, 3 boş) ve sandık, yeşil düğme "Bölüm 8", mavi düğme "Menü". Karakterin ağzından bir söz görmedim; yalnızca karakter gülüyor.
- Bölüme özgü gerçek bir bilgi yok: sadece "Harika!" ve +50 var. Hangi bölümde olursam olayım aynı yazılabilir (Süre 0:41 üstte soluk, ama ekranın içinde vurgulanmıyor). Ekran zincir kuralı hakkında bana hiçbir şey öğretmedi; sadece sıradaki bölüme geçmemi ve sandık ilerlememi gösterdi. Sandığın ne olduğunu ya da neden 2/5 dolu olduğunu anlamadım.
- Üstte "Parça 0" ve "Süre 0:41" arka planda soluk kalıyor, "Harika!" başlığı bunların üstüne biniyor.

KURAL: Zincirle bağlı iki parça birlikte hareket eder ve yalnızca ikisinin de yolu açıkken birlikte çıkar; biri tıkalıysa ikisi de yerinde kalır ("Çıkamadı!").

**Değerlendirme:** kural doğru, cezayı ("Çıkamadı!", kıpırdamayan parça) karede gördü → **geçti**. Kalan (tur 1'den): mini sahne kutusu tahtanın sağ üst köşesini örtüyor (k01–k02; PM sorusu 7); "Harika!" zincirin ve elin üstünde (k06, k08; kutu önemli simgelerden uzak tutuldu, ama ders içi övgü ayrı yerleşiyor, düzeltilmedi); "diğer çifti" işaretsiz (uygulamanın kendisi, el kasıtlı olarak yok).

## 11. bölüm (bomba)

### 1. Bu bölümde ne öğrendim (kendi cümlemle)
- Bazı parçalarda bomba ve sayı var. Her hamlede (başka bir parçayı çıkarınca) sayılar 1 azalıyor; 0 olmadan bombalı parçayı tahtadan çıkarmam gerekiyor. Yoksa "patlar" yazıyor (k01-k03).
- Ceza: patlamayı karelerde HİÇ görmedim. Sayı 0'a inmedi, bölüm kaybedilmedi. Patlama yalnız yazıda: "0 olunca patlar!" (k01-k03). Sayıların azaldığını gördüm: 4→3 ve 7→6 (k05), sonra 5, 4, 3 (k08-k11).
- Yardımsız çözmedim. Bütün hamleler el, parlak yol ve yazı eşliğinde yapıldı (k04-k08). Yazısız tek hamle k10-k11 (sağa, sonra aşağı), ama sayı artık 4 ve 3'tü. Bölüm 0 olmadan bitti (k12), yani bombalar söndü, ama süreci kendim keşfetmedim.

### 2. Nerede ne yapacağımı bilemedim
- k01-k03: ekran kilitli gibi, 3 yazı kutusu arka arkaya geldi, bekledim ve okudum. Sonra ilk kutuda daire içinde "Bölüm biter!" yazısı var, tam alakasız duruyor ve ne demek istediğini anlamadım.
- k04: "Önce soldaki bombanın yolunu aç" diyor, ama bombalı parça solda değil sağda mı, hangisi? El alt solda boş kareyi gösteriyor, yoksa sol alttaki parçayı sola çekiyor. Yazı kafa karıştırıcı.
- k09-k10: k09'da el ve yazı yok, "Şimdi sağdakini sen kurtar! 5 hamlen var" yazısını okuyup parçayı seçmem gerekti. Hangi parçanın "sağdaki" olduğu yalnız sayı 5'ten çıkıyor.

### 3. Neyi fark etmedim ya da göremedim
- Bomba sayısının azaldığı an: k05'te küçücük, ikisi birden. Yazı "Gördün mü? İkisi de azaldı" demese 4→3 ve 7→6'yı fark etmezdim.
- Yol işareti: k04 (sol), k06 ve k07 (aşağı, parlak şerit) ve k08 (sarı şerit) var, çok soluk ama fark ediliyor. k10 ve k11'de (sağa/aşağı, yazısız) şerit yok, k11'de yalnız turuncu bir şerit var, bunun yolu mu bomba mı bilmiyorum. Hızlı fiske k13'te "yol" gösteren işaret yok, el ve yazı yeterli.
- k14 (yavaş çekme): hiç parça çekilmiş görüntü yok, yalnız yazı ve sol kenarda bir gölge. Parça elimle gelmiyor gibi duruyor, yol işareti görmedim.
- Parça sayısı k12'de 0 ve süre 0:58. Süre 1:25'ten 0:58'e düşmüş ama k01-k11 arasında hep 1:25 kaldı: yani tur içi süre durmuş duruyordu, sonra işliyor. Ne zaman başladığını bilemedim.

### 4. Üst üste binme, taşma, kayma
- k01: büyük kutuda daire ve "Bölüm biter!" yazısı yarı saydam, daire üstünde yazı neredeyse okunmuyor. k02-k03'te daire yok. Bu kutu ikinci kutuyla (yazı "Bunlar BOMBA...") üst üste biniyor, iki kutu aynı anda ekranda.
- k03: el parmağı, yazı kutusunun hemen altında, tahtadaki parçanın tam üstünde duruyor, bombayı kısmen örtüyor.
- k04: el sol alttaki parçanın üstünde ve parçanın kenarı ekran dışına taşıyor. k14'te parça solda ekran dışına taşıyor, hem kesik hem soluk.
- k08: "Bomba söndü! Harika!" yazısı bombalı parçanın üstüne biniyor, "Harika!" altında yuvarlak ve sarı bir dikdörtgen şerit var, bu şerit tahtanın dışına taşıyor.
- k10-k11: sağ kenarda ve alt kenarda yarı saydam bir şerit ekran kenarına taşıyor.
- k11: bomba ile altındaki boşluk karışık, sayı 4 iken 3 oluyor ama parça kare dışında.

### 5. Bölüm sonu ekranı
- k12 yazıları: "Harika!" (başlık), "+50" (altın simgesi), 5 kutulu ilerleme çubuğu + sandık (ilk kutu dolu), "Bölüm 12" (yeşil düğme), "Menü" (mavi düğme). Karakterin sözü yok.
- Bu bölüme özgü bilgi yok: "Harika!" her bölümde söylenebilir. +50 sayısı bilgi veriyor ama bu bölümün başarısı değil. Süre 0:58 ve parça 0 de ekran altında soluk.
- Bomba bilgisi öğretmedi: kaç bombayı söndürdüğüm, kalan hamle yazmıyor.

KURAL: Bombalı parçanın sayısı her hamlede 1 azalır; sayı 0 olmadan bombalı parçayı tahtadan çıkarmalıyım (aksi halde patlar, ama bunu karelerde görmedim).

**Değerlendirme:** kural doğru → **geçti**. Kalan: mini sahnenin "Bölüm biter!" anı karede yarı saydam (k01; sahne döngüsünün ortasında çekilmiş kare); "soldaki bombanın yolunu aç" cümlesi hangi bombanın sol olduğunu karıştırıyor; "Bomba söndü! Harika!" bombalı parçanın üstünde (k08; tur 1'de balon sağdaki bombanın sayısını örtüyordu, tur 2'de örtmüyor).

## 13. bölüm (çekiç)

### 1. Bu bölümde ne öğrendim (kendi cümlemle)
- Çekici (mavi düğme), yolunu kapatan ve çıkmayan parçayı dokunarak tek vuruşta kırıyor; parça sayısı 16'dan 15'e düşüyor (k03 -> k04). Yani "çıkamayan parçayı çekiçle yok et" diye anladım.
- Kurala uymazsan ne olur, karelerde görmedim. Ceza ya da tehlike yok. Yalnız k05'te "Yolunu kapatan parça çıkmıyorsa kullan." yazısını okudum.
- Çekicin ne zaman gerektiğini kendim çözmedim. Her adımda el, ok ya da yazı vardı (k01-k06). Çekici elin gösterdiği parçada kullandım (k03-k04). Sonrasında parçaları sola ittim (k08, k09, k10); itişte parça çıktı ve sayı 14, sonra 13 oldu. Bu kısım yardımsız gibi görünüyor ama itişin kuralını yine tam anlamadım (aşağıda).

### 2. Nerede ne yapacağımı bilemedim
- k01 ve k02 neredeyse aynı kare: "ÇEKİCİ seç!" yazısı ve ok var, ok k02'de biraz yukarıda. Bekledim. Okumak zorundaydım.
- k03'te üstte "Mavi Çekiç!" ve "Kırmak istediğin parçaya dokun" yazıyor, ortada ayrıca "Bu parçaya vur!" var. Üç ayrı yazı aynı anda; hangisini okuyacağımı bilemedim.
- k04'te çekici kullandıktan sonra tahta karanlık, sol tarafta soluk bantlar var ve "Çekiç bir parçayı tek vuruşta kırar." yazıyor. Sonra ne yapacağım belli değil, bekledim. k05'te yeni yazı ("Yolunu kapatan parça çıkmıyorsa kullan.") ve el yine çekici gösteriyor; bu sefer dokunmam gerekip gerekmediğini anlamadım, çünkü çekicin sayacı 999 görünüyor.
- k07'den sonra (k08-k09) parçaları sola itmem gerektiğini hiçbir yazı söylemedi. Kendi kendime denedim. Bu bölümün amacı da ("bütün parçaları çıkar") ekranda yazmıyor.

### 3. Neyi fark etmedim ya da göremedim
- Parça iterken yolu gösteren işaret: k04'te parça çıkarken sol kenarda soluk, yarı saydam açık bantlar var (satır boyunca solda). Bunun yol işareti mi, parçanın kayma izi mi olduğunu anlamadım. k08 ve k09'da (itiş sonrası) solda çok soluk, kısa bir bant ve küçük ışıltılar var; ancak dikkat edince görüyorum. Parçanın gideceği yolu önceden gösteren belirgin bir çizgi ya da ok görmedim.
- k07-k09'da parça sayısı 14, 13 oluyor ve boş yuvalar koyu kalıyor. Hangi parçanın hangi yönde çıkabildiğini kareler göstermiyor; itiş denemelerinin ara karesi yok.
- k04'te sol alttaki küçük el çok küçük ve soluk. Gri kalıyor, kolay kaçırılır.
- Süre 0:55'te sabit kalıyor (k01-k07); k09'da 0:54. Süre mi parça mı önemli, bilmiyorum. k10'da süre 0:40 görünüyor; arada ne olduğu karelerde yok.
- Hızlı fiske (k11), yavaş çekme (k12), sabırsız (k13) kareleri öğretici kare ile aynı; farklı bir görünüm fark etmedim.

### 4. Üst üste binme, taşma, kayma
- k03: "Mavi Çekiç!" şeridi ile "Bu parçaya vur!" balonu ve el, tahtanın üstünde üst üste; el parçanın üstünü kapatıyor. Balon, ilk satırdaki parçaların üstüne biniyor.
- k03'te el parçanın üstünde, parçanın şekli altında kalıyor. Hedef parça seçik ama çok karanlık ortamda küçük.
- k01/k02'de ok, çekiç düğmesinin "Ücretsiz" yazısı ve kırmızı lekeyle çok yakın; ok düğmeyi hafif kapatıyor.
- k05'te el ile çekiç düğmesi çakışıyor; elin ucu düğmenin tepesine biniyor.
- Çekiç sayacı "999" kırmızı rozet düğmenin alt köşesine biniyor (k04-k09). Okumak zor, düğme ikonunun üstüne yapışık.
- k03 ve k04 arasında tahta çerçevesi ve arka plan koyu/ışıklı arası zıplıyor (karartma açılıp kapanıyor); kaymadan çok titreme hissi veriyor. Ayrıca k07'de çekiç kafası tahtanın üst sol köşesine taşmış görünüyor, ama yalnız bir karede (k04'te çekiç animasyonu var).

### 5. Bölüm sonu ekranı
- Yazılar (k10): "Harika!", "+50" (altın para ikonuyla), "Bölüm 14" (yeşil düğme), "Menü" (mavi düğme). Karakter bir söz söylemiyor; konuşma balonu yok. Arkada "Parça 0" ve "0:40" kalıyor.
- Bölüme özgü bilgi yok: "Harika!" her bölümün sonunda söylenebilecek boş bir övgü. +50 ve yıldız çubuğu (3 dolu, 2 boş, sandık) bir ödül gösteriyor ama bu bölümde ne başardığımı, çekicin ne işe yaradığını söylemiyor.
- Ekran bana çekiçle ilgili bir şey öğretmedi.

KURAL: Çekiç, çıkamayan ya da yolu kapalı bir parçayı dokunarak tek vuruşta kırar; amaç tahtadaki bütün parçaları çıkarmaktır (itişin kuralını ise karelerden anlamadım).

**Değerlendirme:** kural doğru → **geçti**. Tur 1'deki "Ücretsiz etiketi 999'u örtüyor" bu turda yok (ücretsizken rozet gizli). Kalan: "Bu parçaya vur!" balonu ilk satırın üstünde ve booster başlığıyla aynı anda üç yazı (k03); ders bitince rozet "999" geri geliyor (k04–k09; ders sonrası normal hâl). Açılan yolların nabız şeridi "çok soluk" demedi, ama "ancak dikkat edince görüyorum" dedi.

## 18. bölüm (saat)

### 1. Bu bölümde ne öğrendim (kendi cümlemle)
- Kural: Saat düğmesine basınca süre sayacı donuyor ve parçaları çıkarırken sayaç 0:30'da kalıyor. Yazı "Süre 10 sn durdu! Hemen parça çıkar." diyor ve sayacın altındaki mavi çubuk azalıyor (k04-k10). Süre kısa bir an duruyor, sonra tekrar akıyor.
- Ceza/tehlike: Süre bitince ne olacağını karelerde görmedim. Süre 0:30'dan 0:26'ya düşüyor (k11) ama sıfıra inmiyor, yani kaybetmeyi görmedim. Donmanın 10 sn sürdüğünü yalnız yazıdan okudum. Karelerde çubuğun azaldığını gördüm (k04'te dolu, k10'da bitmeye yakın), donma bitince sayaç yeniden işliyor (k11, 0:26).
- Engeli yardımsız çözme: Hayır. Saati yazı ve ok göstererek seçtirdi (k01-k03). Parçaları çıkarmak için bu bölümde bir kural öğrenmem gerekmedi. Parçaları sağa ve yukarı iterek çıkardım (k05-k14), bunu kendim yaptım.

### 2. Nerede ne yapacağımı bilemedim
- k01-k02: Ekran karartılmış, ok ve "SAATİ seç!" yazısı var. Ne yapacağım belli, ama seçmeden başka bir şey yapamıyorum. Ok k01'den k02'ye biraz yukarı kaydı. Bu bir bekleme.
- k04: "Süre 10 sn durdu! Hemen parça çıkar." yazısını okumak zorunda kaldım. Hangi parçayı nereye iteceğimi göstermiyor. 12 parçanın hangisinin çıkabileceği belli değil. Hepsi üst üste kilitli görünüyor ve ilk hamleyi tahminle yaptım.
- k11: Parça 6 iken tahta ve süre değişti. Süre yeniden akıyor ve donma efekti kayboldu. Bunu bir yazıyla ya da efektle haber vermedi, kendim fark ettim.

### 3. Neyi fark etmedim ya da göremedim
- Parçanın gideceği yolu gösteren işaret (ok, iz) görmedim. k05-k10'da parça çıkarken yalnız soluk, yarı saydam bir dikdörtgen parlıyor (k05'te sol üstte, k07'de sağda, k10'da sağ ortada). Çok soluk ve çok kısa. Bunun yön işareti olduğunu fark etmedim. Fiske ve düz itişte ayrı bir yol işareti görmedim.
- k12'de parça tahtadan çıkarken sol üstte pembe bir dikdörtgen göründü. Bu da soluktu ve ne olduğunu anlamadım.
- Süre sayacının altındaki mavi çubuk küçük ve ince. Donmanın ne kadar kaldığını ancak dikkatle bakınca gördüm (k04-k10).
- k17 (sabırsız oyuncu): Kutu çıkar çıkmaz iki kez dokununca k17'de "Harika!" yazısıyla 12 parça tam görünüyor ve süre sayacında saat ikonu duruyor, yani donma başlamadı gibi. Dokunmanın saatin seçilmesini sağlayıp sağlamadığını göremedim.
- k15, k16: Düğmeye dokununca k15-k16 karelerinde bölüm tahtası hâlâ 12 parça ve "Harika!" yazısı var, yani tahtadan parça çıkmamış. Bu iki karede donma sonrası ne olduğunu görmedim.

### 4. Üst üste binme, taşma, kayma
- k03, k15, k16: Saat ikonu büyük bir şekilde "Süre" etiketinin ve 0:30 sayısının üstüne biniyor. "Süre" yazısı yarısı kapalı ve sayı okunmuyor. Sayacın üstündeki ikon yazıyı örtüyor.
- k01-k02: Ok, "Ücretsiz" etiketinin hemen üstünde. Ok ucu saat düğmesine biniyor ve k01-k02 arasında ok yer değiştiriyor (zıplama).
- k03, k15, k16, k17: "Harika!" yazısı tahtanın tam ortasında, parça kenarlarının üstünde. Parça çizgileri yazının arkasında kalıyor ve yazı biraz okunaksız.
- k04-k10: "Süre 10 sn durdu!" balonu tahtanın üstündeki arka planı örtüyor. Balon parça çıkarma alanına binmiyor, ama ekranın üst yarısının çoğunu kaplıyor.

### 5. Bölüm sonu ekranı
- k14 yazıları, aynen: "Harika!", "+50" (altın parça ikonuyla), "Bölüm 19" (yeşil düğme), "Menü" (mavi düğme). Karakter bir söz söylemiyor. Başka yazı yok. Arkada "Parça 0" ve "Süre 0:20" kalıyor.
- Bu bölüme özgü bilgi: "+50" bir sayı ama ne için olduğunu söylemiyor, hangi başarıdan geldiğini bilmiyorum. "0:20" sayacın arkada kalan değeri, ekranın kendisi bunu bana bir başarı olarak göstermiyor. Yıldız çubuğunda 3 dolu, 2 boş yıldız ve sandık var. Bunun ne anlama geldiğini anlamadım (3 yıldız mı, sandığa kaç kaldı mı bilmiyorum). "Harika!" her bölümde söylenebilecek boş bir övgü. Ekran bana saat ya da donma hakkında hiçbir şey öğretmedi.

KURAL: Saat düğmesi süreyi 10 saniye dondurur, bu sırada parçaları çıkarmaya çalışmalıyım; kaybetme tehlikesini karelerde görmedim.

**Değerlendirme:** kural doğru → **geçti**. Tur 1'de görülmeyen donmanın bitişi bu kez görüldü (k10 çubuk bitmek üzere, k11 sayaç yeniden akıyor). Kalan: "Süre yeniden akıyor." kutusu sete girmedi, kör izleyici bitişi "haber vermedi" sandı (set seçimi); saat ikonunun süre kutusuna uçuşu "Süre"yi kısa bir an örtüyor (k03; tur 1'de de, PM sorusu 8); donma çubuğu "küçük ve ince" (PM sorusu 8). Testçide yavaş oyuncu bu kez **kazandı, 0 geri sarma** (tur 1'de 5 kez başa dönüp süresi dolmuştu).

## 21. bölüm (duvar)

### 1. Bu bölümde ne öğrendim (kendi cümlemle)
- Kırmızı-beyaz çizgili şerit DUVAR. Parçayı duvarlı kenara doğru kaydırırsam durur, çıkmaz. Duvarsız yönden kaydırırsam parça tahtadan çıkıyor. Kuralı ilk başta yazıdan öğrendim.
- Cezayı karelerde GÖRDÜM: k03'te işaretli parça duvara doğru kaymış, duvara çarpıp durmuş, avatarın yüzü somurtkan. Altındaki yazı k04'te "DUVAR durdurdu! Duvarlı kenardan çıkış yok." oldu. Parça sayısı 20'de kaldı.
- Kendim çözdüm mü: kısmen. k05'te elin işaret ettiği yöne (sağa) kaydırdım, parça çıktı (k06, 19). Sonra "Şimdi bunu sen çık­ar!" yazısı geldi (k07). k08 ve k09'da başka parçaları çıkardım (18, 17). Bunların neden çıktığını karelerde göremedim. Duvarsız oldukları belli ama tahtada bunu gösteren bir işaret yok. Hangi parçayı kaydırdığım karelerden net değil. Yani el/yazı olmadan, kendi başıma çözdüğümü söyleyemem. k10'da bölüm bitti ama arada 32 sn'lik boşluk var, hepsini görmedim.

### 2. Nerede ne yapacağımı bilemedim
- k01-k02: Parça işaretli (parlak çerçeve), el aşağı doğru gösteriyor ve yazı "doğru kaydır" diyor. Yazıyı okumam gerekti. Ama bu yön duvara gidiyor ve kural gereği çıkmıyor. Bu bilerek yapılmış bir tuzak gibi duruyor ama bana anlatılmıyor.
- k03: Parça duvara çarptı, geri geldi. Bunu görsel olarak anlamam için yazı gerekti (k04).
- k07-k09: "Şimdi bunu sen çıkar!" dedi. Hangi parçayı çıkaracağım belli değil, işaret yok, tahta karışık. 2-3 saniye bocaladım.
- k05'te "Duvarsız yönden çıkar." yazısı tahtanın ortasında, parçaların üstünde duruyor ve tahtanın bir kısmını örtüyor.

### 3. Neyi fark etmedim ya da göremedim
- Yol işareti: k01, k02, k11, k13'te parçanın altında soluk, gri-pembe bir iz (aşağı doğru bir şerit) var. Çok soluk, ince, el ve yazının yanında ancak dikkatle görülüyor. Hızlı fiske (k11) ve sabırsız (k13) karelerinde de aynı şerit var. Yavaş çekmede (k12) parça aşağıya biraz kaymış, şerit aynı. Bunun "gideceği yol" olduğunu kendi başıma anlamazdım.
- k05'te parça sağa gidecek: sağda parçanın dışında beyazımsı bir şerit var (el yanında). Soluk.
- k04'te el küçücük ve alt şeritte, hap­ların (booster ikonları) arasında, yarı saydam. Neredeyse hiç görmedim.
- Karartma: k01-k04'te tahta ve üst panel karartılmış, yalnız işaretli parça aydınlık. k05'te karartma yok. Bu ani değişim kafa karıştırıcı.
- Altta 4 booster ikonu "999" ile var. Ne işe yaradıklarını bilmiyorum, hiç dokunulmadı.
- k08-k09'daki hamlelerde hangi parçaya dokunulduğunu ve neden o yöne gittiğini görmedim.

### 4. Üst üste binme, taşma, kayma
- k03: çıkan parça duvarın (alt şerit) üstüne biniyor, parçanın alt kenarı şeridin içine giriyor. Hareket anı olduğu için normal olabilir ama keskin duruyor.
- k05: "Duvarsız yönden çıkar." kutusu tahtanın üstüne biniyor ve alt-sol parçaları kapatıyor. El sağ kenara taşıyor, ekran dışına (sağ kenar) çıkıyor, kesilmiş.
- k06: "Harika!" yazısı tahtanın sağ kenarında, boş hücrenin ve duvarın üstünde, sağa taşmış (sağ kenar kırpılmış gibi, "!" ekran kenarına yaslı).
- k04: el ikonu "999" rozetinin üstüne biniyor (alt sol-orta).
- k01-k04: alttaki yazı kutusu booster ikonlarını yarı örtüyor. Bu kutu karartmada ikonların üstünde.
- Kareler arası zıplama: k03 ile k04 arasında yazı kutusu genişliyor (k01'de dar, k04'te geniş), bu sorun değil. Ama k05'te yazı yukarıya zıplıyor (alt yerine tahtanın içine). Sonra k07'de tahtanın üstüne gidiyor. Yazının yeri her karede değişiyor, yerini bulmak için gözüm arıyor.

### 5. Bölüm sonu ekranı
- k10 yazıları: "Harika!" (başlık), "+50" (altın simgesiyle), altta bir ilerleme çubuğu (5 kutu + sandık, ilk kutu dolu), "Bölüm 22" (yeşil düğme), "Menü" (mavi düğme). Karakterin sözü yok, sadece başlık var. Üstte "Parça 0", "Süre 0:48".
- Bu bölüme özgü bilgi: "+50" bir sayı ama ne için olduğunu bilmiyorum. "Harika!" her bölümün sonunda söylenebilecek boş bir övgü. Sandık çubuğu ilerlemeyi gösteriyor ama ne olduğunu açıklamıyor. Duvar kuralı hakkında hiçbir şey öğretmedi.
- Not: ekran bölüm bittiğinde tahtanın çoğunu örtüyor, arkada yarım kalmış parça sayacı "0" ve süre "0:48" okunuyor ama süre 1:06'dan 0:48'e düşmüş, 32 sn'lik boşlukta ne olduğunu görmedim.

KURAL: Kırmızı-beyaz çizgili duvara doğru kaydırılan parça durur, çıkmaz; duvarsız yöne kaydırılan parça tahtadan çıkar.

**Değerlendirme:** kural doğru, cezayı karede gördü → **geçti**. Kalan: el booster çubuğunun arasında (k04; tur 1'de de, düzeltilmedi); "Harika!" tahtanın sağ kenarında kırpık (k06); kutunun yeri adımdan adıma değişiyor (üst, tahta içi, alt). Görev kutusunun üst sırayı örtmesi (tur 1 k07) bu turda söylenmedi.

## 25. bölüm (değnek)

### 1. Bu bölümde ne öğrendim
- Kuralı tam anlamadım. Değnek, seçtiğim bölgedeki parçaların çıkıntılarını düzleştiriyor gibi. Düzleşince parçalar "sıkışmaktan kurtuluyor" (k05 yazısı). Bunu yalnız yazıdan okudum.
- Kurala uymazsam ne olacağını karelerde görmedim. Ceza ya da tehlike yok. Sıkışma karelerde hiç gösterilmedi.
- Engeli yardımsız çözmedim. k03 ve k04'te elin gösterdiği yere dokundum. k09 ve k10'da parça çıkardım, ama bunu da yazı ve ışık rehberliğiyle yaptım.
- Değneğin bir bölgeyi nasıl "düzelttiğini" görmedim. k04 sonrası k05'te değnek bir yıldız ve girdap olarak uçuyor, tahta ise değişmemiş. k08'de parça sayısı hâlâ 16.
- Parçanın nasıl çıktığını da net görmedim. k09'da sol üst parça kayboluyor ve sayı 15 oluyor. k10'da iki parça gitmiş, sayı 14.

### 2. Nerede ne yapacağımı bilemedim
- k01 ve k02: "DEĞNEĞİ seç!" yazısı ve ok var, anlaşılıyor. İki karede de aynı şey duruyor, beni bekletiyor.
- k03: "Bu bölgeyi seç." diyor ama el yalnız bir noktayı gösteriyor. Hangi parçalara dokunacağımı, kaç parça seçeceğimi bilemedim. Tahtada mavi köşeler var ama ne anlama geldikleri belli değil.
- k04: "Şimdi onayla." yazısı ve "Değiştir!" düğmesi net. Seçilen bölge altın köşelerle çiziliyor, bu hoş. Seçili alan tahtanın ortasında 2x2 gibi duruyor, ama 2x2 mi başka mı olduğu kesin değil.
- k06 ve k07: Uzun yazı okumam gerekti ("Değnek bölgedeki çıkıntıları düzleştirir: sıkışan kurtulur."). "Sıkışan" kelimesi benim için tanımsız. Tahtada sıkışmış bir parça göstermiyor.
- k08 ve sonrası: Ne yapmam gerektiğini hiç söylemiyor. Parmağı yukarı kaydırdım (k09 ve k10) ama hangi parçada ve neden belli değildi.

### 3. Neyi fark etmedim ya da göremedim
- k05'te değnek ve girdap animasyonu çok kısa. Tahta o karede hâlâ aynı, bir değişiklik göremedim.
- k07'de bölgeyi gösteren ışık yalnızca bir an var. Parçaların neden sıkıştığı belli değil.
- Parçanın gideceği yolu gösteren bir işaret görmedim. k09 ve k10'da sol üstte yalnızca soluk yeşil bir dikdörtgen var, o da çok silik. Yönü anlatmıyor.
- Hızlı fiske, yavaş çekme ve sabırsız oynayışlarda (k12, k13, k14) yalnızca ilk ekranlar var, sonrası yok. Farklı tarzların farkını görmedim.
- k11'de sayaç 0:43 ama bölüm süresi 1:00 olarak başlamıştı. Süre aşağı sayıyor, ama süre dolarsa ne olacağını görmedim.

### 4. Üst üste binme, taşma, kayma
- k03: "Sihirli Değnek!" şeridinin altında "Bu bölgeyi seç." kutusu şeridin alt kısmını kapatıyor. "Değnek" yazısının alt kısmı kesik duruyor, "Değnek"in ğ'si yarım görünüyor.
- k04: "Şimdi onayla." kutusu alt sıradaki parçaların üstüne biniyor. El, "Değiştir!" düğmesinin yazısının üstünde duruyor ve "ş" harfini kapatıyor.
- k06: Yazı kutusu tahtanın ortasındaki parçaları kapatıyor. Üstte sadece 3 parça parlak, altı karanlık.
- k08'de parça sayısı 16 görünüyor, ama k09'da 15'e düşüyor. Parça çıktığı anı ayrıca görmedim.
- k01'de "Ücretsiz" etiketi değnek düğmesinin altına biniyor, kısmen kapatıyor. Bu kabul edilebilir.

### 5. Bölüm sonu ekranı
- Yazılar: "Harika!", "Sandık!", "25 tablo kurtuldu!", "Sandığa dokun!", "+50", "Bölüm 26", "Menü". Üstte 999999 altın var.
- "25 tablo kurtuldu!" bu bölümü anlatmıyor, toplam ilerlemeyi söylüyor. Bölüme özgü bilgi değil. Kaç hamle, kaç saniye ya da kaç parça kurtarıldığı yok.
- "Harika!" her bölümde söylenebilecek boş bir övgü.
- Ekran bana değneğin kuralı hakkında hiçbir şey öğretmedi.
- Alt kısımda "Bölüm 26" ve "Menü" düğmeleri çakışıyor gibi: iki düğme alt alta çok yakın. Arkadaki alt çubukta 999 yazan simgeler hâlâ görünüyor.

KURAL: Değnek, seçilen bölgedeki parçaların çıkıntılarını düzleştirir; sıkışmış parçalar böylece kurtulur (yalnız yazıdan okudum, karelerde sonucunu görmedim).

**Değerlendirme:** kural ekrandaki yazının tekrarı; kendisi "yalnız yazıdan okudum, sonucunu görmedim" diyor → **kaldı** (tur 1'de aynı durum "sınırda geçti" sayılmıştı; tur 2'de ölçüt sıkı uygulandı). Kontrol ettim: GIF'te (7,0–11,5 sn) bölge parlıyor ve "Harika!" çıkıyor, ama "Ne oldu?" adımında çıkıntıların öncesi ve sonrası ayırt edilmiyor (`docs/art/pm130/degnek_ders.gif`). Makastaki erime + 4 sn ışık değnekte de var, ama değnek 4 çıkıntıyı birden düzleştiriyor ve karartma altında seçilmiyor. 2 tur sınırı doldu → **rapora, açık iş**. Öneri: "Ne oldu?" adımında bölgenin eski çıkıntılarının hayaleti karartmanın üstünde kalsın ya da önce/sonra iki küçük kare. Ayrıca: "Bu bölgeyi seç." kutusu başlığın alt kenarına hâlâ değiyor (k03; tur 1'de "kesiyor"du); el "Değiştir!" yazısının üstünde (k04).

## 1. bölüm (rehber)

### 1. Bu bölümde ne öğrendim (kendi cümlemle)
- Kural: Bir parçayı, önünde başka parça yoksa, tahtanın dışına doğru kaydırınca tahtadan çıkıyor ve "Parça" sayısı bir azalıyor. Yanındaki parçaya çarparsa çıkmıyor. Bunu yalnız yazıdan öğrendim, tam anlamadım: k06'daki "Takılan parça çıkamaz" cümlesindeki "takılan" ne demek, bilmiyorum.
- Ceza karelerde görünmedi. k06'da kırmızı çarpı ikonu ve "Olmadı!" yazısı var ama parça yerinden kımıldamadı, sayı 8 kaldı. Can, süre kaybı ya da başka bir ceza görmedim. Süre bu bölümde bir iki saniye azaldı (k09'da 1:58), ama bunun çarpmayla ilgisi olup olmadığını bilmiyorum.
- Engeli yardımsız çözmedim. k04 ve k12 gibi karelerde el, karartma ve yazıyla yönlendirildim. Yardımsız yaptığım tek şey k09-k10'daki serbest itişler (üstteki parçalar yukarı gitti, Parça 7 → 6 → 5), ama o sırada da ne yapacağıma dair bir ipucu verilmedi. Bunu kendi başıma bulduğumu söyleyemem.

### 2. Nerede ne yapacağımı bilemedim
- k01-k02: Aynı kare iki kez, 3 saniyeye yakın bekledim. "Merhaba, ben Jigo! Kont arkadaşlarımı bu tabloya hapsetti." yazısı var, ama ne yapacağım yazmıyor. Hedefi (parçaları çıkarmak) bu yazıdan çıkaramadım. Soluk bir el ikonu var ama neyi gösterdiği belli değil.
- k07: "Bunu hiçbir yere çarpmadan aşağı itmen lazım." okuyup beklemek zorunda kaldım. Parçanın tahtada neye çarpacağı gözle belli değil.
- k08 ile k09 arasında yönlendirme yok: parçalar yukarı gitti. Yukarı yönü neden seçtim, karelerden belli olmuyor.

### 3. Neyi fark etmedim ya da göremedim
- Yol işareti: Parçanın gideceği yolu gösteren işaret k03, k05, k07'de var, yani rehberli adımlarda. Parçanın altında/yanında soluk beyaz-gri dikdörtgen şerit ve el ikonu. Karartma yüzünden fark etmesi kolay. Ama k09-k11'de ve k12, k14'te (hızlı fiske, sabırsız) şeritin kendisi pek yok. Yalnız çıkış sonrası kısa süren kırmızımsı/turuncu bir iz kaldı (k08, k09 sonu, k10). Bu iz parça gittikten sonra çıkıyor, yani yol göstermiyor, sadece ardında kalan izi gösteriyor.
- k05-k06: Yanıp sönen kırmızı çarpı çok küçük ve parçanın üstünde, kolay kaçırılır. Ne işe yaradığı yazı olmadan anlaşılmaz.
- k13 (yavaş çekme): Parçayı çektim, basılı tutuyorum. Bu karede parça yerinde duruyor, hiçbir yol işareti, ok ya da şerit görmedim. Yavaş çekmede yol gösterilmiyor gibi.
- k12 ile k14 (hızlı fiske ve sabırsız): ikisi de k04 ile neredeyse aynı: kısa bir yeşil tik ve "Harika!" yazısı. Sabırsız oynayışta bekleme/ipucu farkı karelerde görünmedi.
- Jigle/Jigo kutusu içindeki küçük avatar ile üstteki büyük Jigo aynı karakter, ikisi ayrı ayrı bakınca kafa karıştırıyor.

### 4. Üst üste binme, taşma, kayma
- k09: Konuşma kutusunda "Süpersin! Kalan" yazısı yarım kalmış, kesik. Sayı yok, muhtemelen "Kalan 7" olacaktı ama yazı bitmeden kalan değer görünmüyor.
- k04, k12, k14: Yeşil tik parçanın çıktığı boş çukurun üstünde, parça yerine şeridin içinde kalıyor ve alttaki şeridin üstüne biniyor. k14'te solda alt köşede (altın düğmenin üstünde) soluk bir dikdörtgen gölge var, ne olduğu belli değil.
- k03: El ikonu parçanın altına, tahtanın dışına çıkıyor ve altındaki "Durdur"/alet çubuğuna yaklaşıyor. Binmiyor ama yakın.
- k05: El, parçanın köşesindeki çıkıntı ve desenin üstüne biniyor.
- k08, k09, k10: Parça çıktıktan sonra turuncu-kırmızı dikdörtgen izler tahtanın dışında (üstte, sol üstte, ortada) havada duruyor, kareler arasında yer değiştiriyor. Kırmızı olması "hata" gibi okunuyor, oysa başarılı çıkış.
- k11: "Harika!" başlığı üstteki Parça/Süre kutularının üstüne biniyor, Parça sayısı ve süre arkasında yarı gizli. Alt tarafta "Menü" düğmesi alttaki ikonların üstüne biniyor.

### 5. Bölüm sonu ekranı
- k11 yazıları: "Harika!" (büyük başlık), "+50" ve altın puzzle parçası ikonu, 5 kutulu ilerleme çubuğu (1. dolu, sonunda sandık, yazısız), "Bölüm 2" (yeşil düğme), "Menü" (mavi düğme). Karakterin sözü yok. Jigo gülüyor ama konuşmuyor.
- Bu ekran bölüme özgü bir bilgi vermiyor: "Harika!" her bölümün sonunda söylenebilir. +50 bir ödül sayısı ama neyin karşılığı olduğunu söylemiyor. Hangi çıkış sayısı, kaç hamle ya da süre yok. Üstte Parça 0 ve Süre 1:52 görünüyor ama ekran bunları vurgulamıyor. İlerleme çubuğu ne anlama geliyor, anlamadım. Ekran bana kural açısından bir şey öğretmedi.

KURAL: Parçayı hiçbir parçaya çarpmayacak şekilde tahtanın dışına doğru kaydırırsan çıkar; çarparsa çıkmaz (ceza görmedim).

**Değerlendirme:** kural doğru → **geçti**. Kontrol ettim: k08–k10'daki "turuncu-kırmızı izler" şerit değil, uçup giden parçanın kendisi (1. bölümün resminde kırmızı çatı ve çiçekler). Testçinin ölçümünde 705 hareketin yalnız 5'inde şerit kırmızı söndü, hepsi kapalı yolda yapılan "dene" hamlesi (duvar 21, zincir 7). k09'daki yarım "Süpersin! Kalan" yazısı, harf harf gelen sohbet kutusunun hamleden hemen sonra çekilmiş karesi (testçinin okuma beklemesi yalnız rehber adımlarında).

## 2. bölüm (yol şeridi; yeni engel yok)

### 1. Bu bölümde ne öğrendim
- Kural: Parçaya dokunup yukarı itince parça tahtadan çıkıyor, "Parça" sayısı bir azalıyor. Hedef bu sayıyı 0'a indirmek. Parçaların üstünde yön işareti görmedim. Hangi parçanın hangi yöne çıkabileceğini anlamadım. Parçanın şekli (çıkıntı/girinti) bir şey söylüyor olabilir, ama bunu karelerden çıkaramadım.
- Kurala uymazsan ne olur? Görmedim. Hiçbir karede ceza, tehlike ya da "çıkamaz" tepkisi yok.
- Kendim çözdüm mü? Evet, yardımsız. k02 ve k03'te sol üst iki parça çıkmış, k04'te bölüm bitmiş. Karede el, karartma ya da yazı yok. Üstteki "Bütün parçaları tahtadan çıkar!" yazısı yalnız k01'de var, sonra kayboluyor. 16 parçanın hepsinin çıktığı ara kareleri görmedim (k03'te 14, k04'te 0). Son 14 parçanın nasıl çıktığını göremedim.

### 2. Nerede ne yapacağımı bilemedim
- k01'de hangi parçaya dokunacağım belli değil. Yalnız üstteki yazıyı okuyunca amaç anlaşılıyor. Parmak izi ya da ok yok.
- Dokunulabilir parçalar ile dokunulamayanlar ayırt edilmiyor. Hepsi aynı görünüyor.
- k06'da parçayı yavaşça çekip basılı tutuyorum. Çekmenin bir işe yarayıp yaramadığı belli değil.

### 3. Neyi fark etmedim ya da göremedim
- Yol işareti: Parça giderken tahtanın üstünde soluk, yarı saydam mavi-gri bir dikdörtgen şerit var. Bu k02, k03 ve k05'te görünüyor. k02 ve k05'te sol üst parçanın üstünde, k03'te ikinci sütunun üstünde duruyor. Çok soluk ve yarı saydam, saray arka planına karışıyor. Kendi başına "buradan çıkacak" diye anlaşılmıyor. Şeridin dibinde birkaç küçük kıvılcım var, onlar da zor seçiliyor. k01, k04, k06 ve k07'de şerit yok (k06'da çekilen parçayı gösteriyor, şerit değil).
- k02 (düz itiş) ile k05 (hızlı fiske) neredeyse aynı görünüyor. Fiske ile düz itişin farkını karelerden ayıramadım.
- k06'da çıkan parça tahtanın üstüne, havaya çıkmış durumda. Parçanın nereye gittiği sonrasında görünmüyor.
- Üstteki karakter yüzü değişiyor: k01'de gözü açık, k02 ve k03'te kahkaha atıyor. Muhtemelen "doğru yaptın" demek, ama kesin bilmiyorum.

### 4. Üst üste binme, taşma, kayma
- k02, k03 ve k05'teki soluk şerit tahtanın çerçevesinin üstüne taşıyor. Üst altın kenarlığı ve ilk satırı kapatıyor. Parçanın kendisinin üstünde de duruyor.
- k06'daki çekilen parça, "Parça" sayısı ve Süre kutularının altından tahtanın üst kenarına taşıyor. Ekrandan kesilmiyor.
- Üstteki "Bütün parçaları tahtadan çıkar!" yazısı k02'den itibaren yok. Bu bir zıplama değil, kayboluyor.
- k04'te arkada HUD (0 ve 0:56) ile alttaki booster düğmeleri soluk şekilde görünüyor. Bölüm sonu ekranının arkasında kalmış, rahatsız etmiyor.
- Metin kesilmesi görmedim.

### 5. Bölüm sonu ekranı (k04)
- Yazılar: "Harika!", "+50" (altın para simgesiyle), "Bölüm 3" (yeşil düğme), "Menü" (mavi düğme). Karakter konuşmuyor, söz balonu yok.
- Bu bölüme özgü bir bilgi yok. "Harika!" her bölümün sonunda söylenebilir. Yıldız çubuğu var, 5 kutudan 2'si dolu, sonunda sandık. Ne anlama geldiğini anlamadım. Sandığa ulaşınca ne olacağı yazmıyor.
- "+50" bir ödül sayısı, ama süre ya da başarıya bağlı mı bilmiyorum. Parça 0 ve süre 0:56 arka planda soluk. Ekran bana yeni bir şey öğretmedi.

KURAL: Parçayı yukarı itince tahtadan çıkıyor, bütün parçalar çıkınca bölüm bitiyor; hangi parçanın hangi yöne çıkabileceğini ve yanlış yönde ne olduğunu karelerden anlamadım.

**Değerlendirme:** temel kural doğru → **geçti**. Şerit üç karede görüldü (k02, k03, k05), ama "çok soluk, saray arka planına karışıyor; kendi başına 'buradan çıkacak' diye anlaşılmıyor". Build 2'deki güçlendirme (dış uç %40 daha opak, siyah kenar) şeridi görünür yaptı, anlamını taşımaya yetmedi → **kalan bulgu** (PM'e). Set 7 kare; aradaki 14 parça kareye girmedi (2. bölümde ders adımı yok, testçinin seçimi).
