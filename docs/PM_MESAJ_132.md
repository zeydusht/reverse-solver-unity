# PM_MESAJ_132: Tahta boyu geri, çekiç kuralı, anlamlı booster dersleri, sandık + ekibi hızlandır

Dal: `magaza-1.0`. **iOS build yok.** **`live/` ve `magaza/`'ya yayın yok.** Önizleme `p132/`'ye. PM_131'in üstüne gelir; `p131/` `magaza/`'ya taşınmayacak, düzeltmeler bu görevle gelecek.

## 0. Zeyd'in geri bildirimi (6 Aralık 12:40, `p131/`'i telefonda oynadı)
> "Dediklerimi az çok yapmışlar, daha iyi."

1. **Tahta boyu:**
   - "Level boyutlarını niye küçültmüşler? 1. bölümde parçalar kocamandı, şimdi minimal. Diğer bölümlerde de öyle."
   - PM `dersler.png`'de doğruladı: rehberli adımlarda tahta küçülüyor (bombada %60 civarı), uygulamaya geçince büyüyor.
2. **Çekiç dersi:** "Çekiç kırdıktan sonra ekranda hiçbir şey yok, hiç engel yok, bomboş bölüm. Öyle olmasın."
3. **Saat dersi:** "Süre ekletiyor, bırakıyor. Hiçbir zorluk yok, ekranda engel yok."
4. **Zincir mini canlandırması:**
   - "Videoda parçayı aşağı kaydırmaya çalışıyor. Sağa kayması gerekmiyor mu? Aşağı zaten çıkmıyor, zincir olsa da olmasa da."
   - Video, zincir olmasa çıkabilecek bir hamleyi göstermeli.
5. **Çekiç kuralı (oyun kuralı değişikliği):**
   - Çekiç **bombalı parçayı ve kilitli parçayı kıramaz**. Bombanın yolundaki bir parçayı kırabilir (sayı düşmeden yol açar).
   - Zincirli parçada yalnız vurulan parça kırılır, zincir kopar, diğer parça yerinde kalır.
   - "Oyunu en zor yapan şeyden direkt kurtulmak haksızlık."
6. **Sandık:** "Artık sandık tak diye açılıyor mu? Bana tıklatmadı gibi geldi."
7. **Süre:**
   - "Bu işler niye bu kadar uzun sürüyor? 7 saat."
   - PM ölçtü: PM_130 ~8,5 saat (ekip kurulumu dahil), PM_131 ~6,5 saat (22:42 → 05:12, 8 build, 5 tur).
8. **Eleştirmen:** "Bunlar eleştirmenden nasıl geçiyor?"

---

## 1. Tahta boyu: derslerde asla değişmez
- **Kural:** Ders bölümlerinde tahta, oyunun normal düzeninde o tahta boyutu için ne kadarsa **aynı ölçek ve konumda** durur. Rehberli adımda, uygulamada, ekran boyutundan bağımsız. PM_131 §2'deki "tahtayı %85'e kadar küçült" kuralı **kalkıyor** (PM'in hatası).
- **Ders kutusu (Toon Blast'taki gibi):**
  - Tahtanın **karartılmış ve boş** bir yerinin üstüne konabilir; Toon Blast'ın kutuları da karartılmış tahtanın üstünde duruyor.
  - **Şart:** Altında aydınlık parça, el, şerit, hedefin yolu ya da zincir olmayacak.
  - **Sıra:**
    1. HUD ile tahta arasındaki bant.
    2. Karartılmış tahtanın boş kısmı.
    3. Tahtanın altı.
  - Kutu dokunma almaz (PM_131, aynen).
- **Mini canlandırma:**
  - **Yalnız açıklama adımında** gösterilir (dokunarak geçilen adım, oyuncunun hamle yapmadığı an). O adımda tahtanın ortasında, karartmanın üstünde büyük ve net durabilir; altındaki tahta zaten karanlık ve dokunulmuyor.
  - Hamle adımlarında mini canlandırma **yok**; yalnız kısa kutu + el + şerit.
  - Bu, 664 boyunda da yer kavgasını bitirir.
- **Kontrol:**
  - Her ders bölümünde, her adımda tahtanın ekran dikdörtgeni, aynı bölümün ders dışı (`&ders=0`) açılışıyla **piksel piksel aynı** olmalı. Fark → KRİTİK.
  - 390×844 ve 390×664'te.

## 2. Çekiç kuralı (oyun kuralı)
- **Kıramadıkları:**
  - **Bombalı parça:** çekiçle hedeflenemez.
  - **Kilidi açılmamış kilitli parça:** hedeflenemez. Kilit açıldıktan sonra normal parçadır.
- **Kıramadığı parçaya dokununca:**
  - Parça hafif sallanır, rozetinin etrafında kırmızı halka çıkar (PM_131 §4.2 dili).
  - Tahtanın üstünde 1,2 sn küçük kutu: "Çekiç **bombayı** kıramaz." / "Çekiç **kilidi** kıramaz." (EN: "The hammer can't break **bombs**." / "… **locks**.")
  - Çekiç seçili kalır; sayısı düşmez.
- **Zincirli parça:**
  - Vurulan parça kırılır (mevcut kırılma efekti).
  - Zincir kopma efektiyle (halkalar dağılır, kısa metal sesi) yok olur.
  - Diğer uç **zincirsiz normal parça** olarak yerinde kalır.
- **Kural değişikliğinin yayıldığı yerler:**
  - **Çözücü ve botlar:** Booster kullanıyorlarsa yeni kuralı bilsinler.
  - **Seviye kontrolleri:** Çekiçle bombadan kurtulmaya dayanan bir "kurtarma" hesabı varsa güncelle.
  - **Metinler:** Booster açıklama metinleri.
  - **Testler:** EditMode'da üç test: bomba vuruşu reddedilir, kilit vuruşu reddedilir, zincirde tek parça kırılıp öbürü zincirsiz kalır.
- **Bayrak:** `&cekiceski=1` eski kural (karşılaştırma için).

## 3. Booster dersleri anlamlı olsun

**Genel ilke:** Booster dersinden sonra bölüm **bitmiş gibi** olmamalı.
- Booster bir sıkışıklığı açar, ardından oyuncunun düşünmesi gereken gerçek bir kısım kalır: en az 8 parça ve en az bir engel.
- **Kendi başına:** Oyuncu booster'ı bir kez de **kendi başına** kullanır (Codex sonuç 5. tur, madde 1: KABUL). Booster sayısına +1 zaten veriliyor.
- **Zorlama yok:** Booster'ı kullanmak uygulamada zorunlu değil, ama kullanmak açıkça kolaylaştırır.
- **Görev kutusu:** "Şimdi **sen** kullan!" görev kutusu bir kez çıkar; booster yuvası 2 sn hafifçe nabız atar, sonra normal.

### 3.1 Çekiç (13)
- **Diziliş (5×5 civarı, normal ölçek):** Bir **bomba** (sayı 6–8). Yolunu tek bir sıkışık parça kapatıyor; o parçayı normal yoldan çıkarmak ≥ 4 hamle.
- **Adımlar:**
  1. Açıklama (dokun): bomba ve sıkışık parça aydınlık. "Bu bombanın yolu **kapalı**, açması uzun sürer."
  2. "**ÇEKİCİ** seç!"
  3. **Dene:**
     - Bomba aydınlık, el bombanın üstünde. "Bombaya vur."
     - Reddedilir (§2): kırmızı halka, "Çekiç **bombayı** kıramaz."
  4. Sıkışık parça aydınlık, el: "**Yolunu kapatanı** kır!" Kırılır, bombanın şeridi açılır.
  5. "Şimdi **bombayı** çıkar!" Çıkar, Harika.
- **Uygulama:**
  - Kalan tahtada bir **kilit** ve ikinci bir bomba. İkinci bombanın yolunda yine sıkışık bir parça; çekiçle ya da 3–4 hamleyle açılır.
  - Görev kutusu: "Şimdi **sen** kullan!"
- **Zincir:** Bu derste yok, zincirli kırılma 2. bölümde (bkz. §3.5).

### 3.2 Saat (18)
- **Diziliş:** Normal ölçekte **en az 12 parça**, bir kilit ya da bomba. Süre sıkı başlar: bot süresi × 0,8, ders duruşu kapalı.
- **Adımlar:**
  1. Açıklama (dokun): süre paneli kırmızı nabız. "Süre **azalıyor**! Bu tahtayı bitiremezsin."
  2. "**SAATİ** seç!" Süre donar.
  3. **Donma görünümü (Codex madde 6, şimdi KABUL):**
     - Süre paneli buz mavisi olur, üstünde kırağı.
     - Panelin altında büyük geri sayım "❄ 10", her saniye azalır.
     - Bitişte buz çatlar (0,4 sn) + "Süre yeniden **akıyor**" (2,4 sn).
     - Uçan saat ikonu "Süre" yazısını örtmez.
  4. Donma sırasında karartma yok. Oyuncu kendisi oynar. Görev kutusu: "Hızlı ol, süre **durdu**!"
- **Uygulama:**
  - Donma bitince de tahtada iş kalır. Süre yine sıkı.
  - Oyuncu saati bir kez daha kullanabilir (+1). "Süren azalınca **sen** kullan!"
  - Botun saati kullanmadan kazanması zor, kullanınca rahat olmalı. `LessonCheck`'e bu kontrolü ekle.
- **Kaybetme yok** kuralı aynen (geri sarma).

### 3.3 Makas (6)
- Onaylı akış aynen.
- Sonuna uygulama: ikinci bir çıkıntıya takılmış parça. Görev kutusu: "Şimdi **sen** kes!"

### 3.4 Değnek (25)
- **Önce/sonra (Codex madde 2):**
  - Değişen çıkıntılar önce ve sonra resminde **turuncu çerçeveyle** işaretlensin.
  - Resimler açıklama adımında tahtanın ortasında büyük gösterilsin (§1: açıklama adımında yer var).
- **Uygulama:** İkinci sıkışık bölge. "Şimdi **sen** kullan!"

### 3.5 Zincirli kırılma nerede öğretilir
- Zincirli parçaya çekiç vurulması ayrı bir ders değil.
- İlk kez olduğunda (oyunun herhangi bir bölümünde) 1,5 sn'lik bilgi kutusu: "Zincir **koptu**! Öbür parça artık serbest." Bir kez gösterilir.

## 4. Mini canlandırmalar mantıklı olsun
- **Kural:** Mini canlandırmanın gösterdiği hamle, **öğretilen engel olmasa çalışacak** bir hamle olmalı. Başarısızlığın tek sebebi öğretilen engel.
- **Zincir (7):**
  - Mini sahnede A, kendi **serbest yönünde** kayar; zincir gerilir, B sıkışık olduğu için ikisi geri döner.
  - Sonra B'nin önü açılır, ikisi aynı yönde birlikte çıkar.
  - Dersin "dene" adımında da oyuncuya **aynı serbest yön** gösterilsin (el + şerit). PM_131'deki "Bunu aşağı kaydırmayı dene" yanlıştı.
  - Kontrol: A'nın gösterilen yönü, zincir kaldırılmış tahtada geçerli bir hamle mi? Değilse KRİTİK.
- **Bomba, 1. bölüm, değnek:** Aynı kontrol. Gösterilen her hamle, öğretilen şey dışında geçerli olmalı.

## 5. Sandık
- **İstenen:**
  - Sandık kazanma ekranıyla birlikte gelir ve **bir dokunuş bekler**: "Sandığa dokun!" yazısı ve sandığın hafif sallanması.
  - Dokununca açılır: kapak açılır, ödüller tek tek uçar.
  - Kendi kendine açılmaz; iki dokunuş da gerekmez.
- **Önce kontrol et:** Şu an nasıl davranıyor? 390×844'te 10., 15. ve 20. bölüm kazanmalarında kaydet. Raporda önce/sonra yaz.

## 6. Ekip: hız ve kör noktalar

### 6.1 Neden uzun sürüyor (PM'in teşhisi)
PM_131'de 8 build ve 5 tur yapıldı. Her turda:
- WebGL build,
- 10 ders × 4 tarz × 2 ekran boyu testi,
- kör izleyici,
- GIF kodlama.

Ayrıca PM'in yazdığı iki kısıt (§4.7 "makasta yalnız 4 değişiklik", §2 "tahtayı küçült") ekibi ya kötü çözüme ya da "PM sorusu" diye bekletmeye itti.

### 6.2 Yeni çalışma düzeni (`docs/ekip/AKIS.md`'ye işle)
1. **Masa başı mantık kontrolü (build'den önce):** Her ders için tablo:
   - gösterilen her hamle engel olmasa geçerli mi,
   - dersten sonra kalan tahtada en az 8 parça ve bir engel var mı,
   - booster'sız ve booster'lı bot süreleri,
   - tahta ölçeği normal mi.

   Hepsi geçmeden build yok.
2. **Tur içinde yalnız değişen dersler test edilir.** Değişmeyen derslerin önceki sonuçları geçerli.
3. **Ekran boyu:**
   - Ara turlarda yalnız **390×844**, iki tarz: düz itiş ve sabırsız.
   - **Son turda** 4 tarz + 390×664.
4. **GIF'ler yalnız son turda,** 2 ders için (zincir, çekiç). Gerisi kare panosu.
5. **Tur sınırı 3.**
   - **Masa başı mantık kontrolü:** Sorunların çoğunu build öncesinde yakalamalı.
   - **3. turdan sonra:** KRİTİK kalırsa "BİTMEDİ", ÖNEMLİ kalırsa listele.
6. **PM sorusu yerine karar:**
   - Kapsam içi bir belirsizlikte durma. `ZEYDIN_GOZU.md` ve Toon Blast referansına göre en mantıklı olanı yap, raporda "Karar verdim: … çünkü …" diye yaz.
   - Yalnız oyun kuralını, ekonomiyi ya da Zeyd'in açıkça onayladığı bir şeyi değiştirecek konularda dur ve sor.
   - **PM'in metni ile Zeyd'in açık isteği çelişirse Zeyd'in isteği geçerli.**
7. **Süre raporu:** Rapora aşama aşama süre tablosu: masa başı, her build (dakika), test, kör izleyici, Codex, GIF. **Hedef toplam ≤ 3 saat.**

### 6.3 Eleştirmen ve kör izleyici neden kaçırdı, ne değişiyor
Kaçırma sebepleri:
- **Normali hiç görmüyorlar:** Yalnız yeni kareleri görüyorlar. Tahtanın eskiden büyük olduğunu bilemezler.
- **Yanlış soruyu soruyorlar:** "Bu ders kuralı öğretiyor mu?" soruluyor, ama "bu sahne mantıklı mı, bölüm hâlâ oyun mu?" sorulmuyor.
- **Doğru buldukları bekletildi:** Eleştirmen tahtanın %60'a indiğini (madde 7) ve booster derslerinde oyuncunun hiç kendisi kullanmadığını (madde 1) **buldu**. Ama bunlar "PM sorusu" diye bekletildi.

Değişiklikler:
1. **Önce/sonra kıyası:**
   - Eleştirmen her ders bölümünün ilk karesini, aynı bölümün **mevcut `magaza/` hâli** ve **ders dışı açılışıyla** yan yana görür.
   - Soru: "İstenmeyen bir değişiklik var mı (boyut, konum, renk, yazı)?"
   - Ayrıca otomatik piksel kıyası: §1'deki tahta dikdörtgeni kontrolü.
2. **Yeni sorular (eleştirmen ve kör izleyici):**
   - "Gösterilen hamle, öğretilen engel olmasa çalışır mıydı?"
   - "Dersten sonra bölümde gerçek bir iş kalıyor mu, yoksa tahta bomboş mu?"
   - "Booster'ı kendin kullandın mı?"
3. **Zeyd'in son 3 geri bildirimi ile kalibrasyon:**
   - Ekip `p131/` önizlemesine geriye dönük bakar. Zeyd'in §0'daki 1–4. maddelerinden kaçını kendi bulur?
   - Hedef ≥ 3/4. Bulamazsa yönergeleri düzelt, **bir kez**. Sonucu rapora yaz.
   - (Kalibrasyonun aşırı uymaması için düzeltmeler soru tipini değiştirsin, cevabı ezberletmesin.)

`docs/ZEYDIN_GOZU.md`'ye §0'daki her maddeyi ekle. Özellikle:
- "İstenmeden boyut/konum değiştirme."
- "Dersten sonra bölüm boş kalmasın."
- "Gösterilen hamle mantıklı olsun."

## 7. Codex'in 5. tur açık maddeleri: PM kararları
- **1 (booster dersinde oyuncu kendisi kullanmıyor):** KABUL, §3.
- **2 (değnek):** §3.4.
- **3 (bomba patlaması):** PM_131'de düzeldi; kör izleyici son turda patlama karesini görsün.
- **5 (şerit soluk, 664'te 1/13 eksik):** Saat dersinde donma anındaki eksik hamle **hata**, düzelt. Opaklık aynen kalsın, Zeyd bu konuda şikâyet etmedi.
- **6 (saat donması):** §3.2.
- **7 (tahta %60):** §1, küçültme yok.
- **8 (geçme ölçütü):** PM_131 planındaki sıkı ölçüt aynen ("sonucu karede gördü mü").
- **9 (kazanma ekranı):** Kapsam dışı, aynen.

## 8. Teslim
1. **Önizleme:**
   - Masa başı tablosu ve tur sonuçları hazır olunca `p132/`'ye yayınla.
   - `docs/art/pm132/ONIZLEME_HAZIR.md` yaz ve **dur**: link, süre tablosu, açık kalanlar.
2. **Pano `docs/art/pm132/dersler.png`:** Her ders adımı. Solda **aynı bölümün `magaza/` hâli** (ders dışı, boyut kıyası için), sağda Toon Blast karesi.
3. **Rapor `docs/art/pm132/RAPOR.md`:** Kısa:
   - Masa başı tablosu.
   - Çekiç kural testleri.
   - Tahta dikdörtgeni kıyası.
   - Sandık önce/sonra.
   - Kalibrasyon (§6.3).
   - Süre tablosu.
   - "Karar verdim" listesi.
4. **Kayıt:** `PROJE_DURUMU`'na tek satır. Commit + push (10 MB üstü GIF'ler hariç).
5. **Özet:** En altta kısa özet ve oynama linkleri (`p132/`, `&icerik=gomulu`): 1, 3, 6, 7, 11, 13, 18, 21, 25. Çekiç kuralını normal oyunda denemek için ayrıca: bombalı ve zincirli normal bir bölüm, ör. 30.
