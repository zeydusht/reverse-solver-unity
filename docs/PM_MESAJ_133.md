# PM_MESAJ_133: Ders temposu (önce göster, sonra anlat), booster dersleri, zincir rozeti ve sesi, sandık ödül anı

Dal: `magaza-1.0`. **iOS build yok.** **`live/`'a yayın yok.** Önizleme `p133/`. PM_132'nin üstüne gelir.

**Akış:** PM_132 §6 düzeni aynen: masa başı → build → en fazla 3 tur → hedef ≤ 3 saat → `ONIZLEME_HAZIR.md` yaz ve dur.

## 0. Zeyd'in geri bildirimi (6 Aralık 16:45, `p132/`'yi oynadı)
> "Şu an çok daha iyi olmuşlar. Kilit bölümü güzel, diğer bölümler okey."

1. **Önce göster, sonra anlat:**
   - 1. bölümde sağa itince takılmanın kırmızısını **görmeden** yazı çıkıyor: "bak bunu kaydırırsan buraya çarpar". "Önce bir göreyim, sonra bana anlat. Adım adım."
2. **Serbest oyuna geçiş:**
   - Rehber bitince "artık sen kurtar" diyor ve bırakıyor. Zeyd'in önerisi:
     - Önce bir destek: "mesela sağ ortadakini sağa kaydır".
     - Sonra 5 sn hiçbir şey yapmazsa yine "bak bunu yapabilirsin".
3. **Makas dersi:**
   - **Seçim adımı:** "Makasa dokun" adımında parmak makası kapatıyor. Ok zaten var, parmağa gerek yok.
   - **Kesim adımı:** İyi, hangi yerin kesileceği belli.
   - **Kesimden sonra:** İki parça aşağı kayacak gibi açılıyor. Zeyd tam sürükleyecekken yazı çıkıyor. "Bana birini sürükletsene. Sonra 'tıkanan parçaları açmak için kullan' de."
4. **Booster sayısı:**
   - Dersten sonra 4 hak veriyor ve "şimdi sen kullan" diyor.
   - "Kullandırtma, zaten az önce kullandım. O an 3 hakkım olsun, kullandırtma zorunluluğu yok. **Bütün booster'lar için** böyle."
5. **Zincir ucunun diski:**
   - Parçanın üstündeki yuvarlak disk biraz fazla yukarıda ya da büyük. Parçanın kenarındaki **içe doğru girintiyi** kapatıyor, girinti düz kenar gibi görünüyor.
   - "Hafif aşağı indirin, gerekirse küçültün. Girinti ve çıkıntı belli olsun."
   - Zeyd fotoğraf atacağını söyledi ama ulaşmadı; tarif açık.
6. **Zincir sesi:**
   - Zincirli iki parçadan birine **dokununca bile** zincir sesi gelsin.
   - Sallarken, iterken ve çıkarken de. "Zincir sesi onda hep olsun."
7. **Kazanma ekranındaki booster duyurusu:**
   - Bölüm bitince "makas booster'ı açıldı" diyor. "Bari sandıktan çıksın. Booster açıldı diye bilgi vermesine gerek yok."
8. **Sandık:**
   - **Açılış:** Tek dokunuşla açıldı. "3 kere tıklayınca açılmıyor muydu? Tık tık tık."
   - **Ödül anı:** Açılınca ödül ekrana gelsin (Block Out'taki gibi). Ekran grileşsin, ortada "+100 altın". Sonra (dokununca ya da 2 sn sonra) altınlar üstteki para haznesine uçup dolsun.
9. **Sandık ilerleme çubuğu:**
   - Sandığın altında dolan "yıldızımsı kare" çok kötü.
   - Her bölümde bir şey kazanalım: Jigo bize ne verse (yüksük, sulu boya fırçası…), "5 fırça = sandık" gibi.
   - İkonlar kutularına **tam oturmuyor**, kenarlarda boşluk var.
   - Royal Match'teki gibi **3D görünen** (ama 2D) güzel bir ikon olsun.

**Genel UI kuralı (Zeyd):** "Bir yere bir şey koyuyorsan tam otursun, aynı boyutta olsun, kenarda boşluk kalmasın, 3D gibi dursun." `ZEYDIN_GOZU.md`'ye ekle, bütün ekranlarda uygulanır.

---

## 1. Ders temposu: "önce göster, sonra anlat" (bütün dersler + 1. bölüm)
- **Kural:** Oyuncunun yaptığı bir hamlenin sonucu ekranda **tamamen oynanıp görülmeden** yeni yazı çıkmaz. Sonuçlar: takılma kırmızısı, kilidin açılması, kesilme, kırılma, patlama, parçanın çıkışı.
  - **Bekleme:** Sonuç animasyonu bittikten sonra en az **1,0 sn** yazısız bekleme.
  - **Kırmızı:** Takılma kırmızısı (PM_131 §4.2) bu derslerde 2 kez yanıp söner ve toplam ≥ 1,2 sn görünür.
  - **Sonra yazı:** Yazı ancak bundan sonra gelir: "Takıldı! **ÇIKINTI** komşuya çarpıyor."
- **Yazının yeri:** Takılma ya da sonuç gösteriliyorken yazı kutusu o bölgenin üstüne değil, uzağına konur.
- **Kontrol:** Testçi her "sonuç" olayında olayın bitiş zamanını ve sonraki yazının çıkış zamanını kaydeder. Fark < 1,0 sn → KRİTİK.

## 2. Serbest oyuna yumuşak geçiş (1. bölüm + ders bölümlerinin serbest kısmı)
1. **İlk destek:**
   - Rehber bittiğinde karartma kalkar. Serbest, çıkabilen bir parçanın üstünde el + şerit belirir (karartma yok).
   - Küçük kutu: "Mesela **bunu** kaydır." / "Try **this** one."
   - Oyuncu herhangi bir hamle yapınca kutu ve el kaybolur; işaretlenen parçayı yapmak zorunda değil.
2. **Bekleme ipucu:** Sonra oyuncu **5 sn** hiçbir şey yapmazsa ipucu çıkar: nabızlı şerit + el (mevcut ipucu sistemi). Kutu: "Bak, **bunu** çıkarabilirsin." Bölüm boyunca, her 5 sn hareketsizlikte tekrar.
3. **Kapsam:** 1–3. bölümler ve bütün ders bölümlerinin serbest kısmı. Diğer bölümlerde ipucu davranışı aynen.
4. **Uygulama kısmı:** Ders bölümlerinin "uygulama" kısmında ilk destek **yok**, yalnız 5 sn ipucu. Oyuncu engeli yine kendisi çözsün; ipucu yalnız takılırsa gelir.

## 3. Booster dersleri: Zeyd'in akışı (makas, çekiç, saat, değnek)
1. **Seç:**
   - Booster yuvası aydınlık, **yalnız ok**. El yok; ok yuvanın üstünde, yuvayı kapatmaz (Toon Blast: ok tahta dışı hedef için).
   - Kutu: "**MAKASI** seç!"
2. **Kullan:**
   - Hedef aydınlık, el hedefin üstünde (tahtadaki hedef = el), yön şeritle.
   - Kutu: "**Bu** bağı kes!"
3. **Sonucu görsün (§1):** Kesilme ya da kırılma ya da donma oynanır, 1,0 sn yazısız.
4. **Sonucu kullansın (yeni):**
   - Booster'ın açtığı parçalardan **biri** aydınlık, el + şerit.
   - Kutu: "Şimdi **bunu** kaydır!" Oyuncu çıkarır, kutunun içinde Harika.
   - Çıkış tamamlanıp 1,0 sn geçmeden yeni yazı yok.
5. **Ne işe yarar (dokun, geç):** "Takılan parçaları açmak için **makası** kullan." Booster'a göre tek cümle:
   - çekiç: "Yolu kapatan parçayı kırmak için";
   - saat: "Süre azalınca";
   - değnek: "Bir bölge sıkışınca".
6. **Serbest kısım:** §2'deki yumuşak geçiş.
   - "Şimdi **sen** kullan!" görev kutusu ve yuvanın nabzı **kalkar**. Booster'ı kullanmak zorunlu değil.
   - Tahtanın anlamlı kalması (PM_132 §3, ≥ 8 parça + engel) aynen.

**Booster sayısı:**
- Ders kullanımı ücretsiz.
- Dersten sonra oyuncunun elinde, o booster'ın açılışta verilen sayısı **aynen** kalır (ör. 3). PM_130'daki +1 kalkar.
- Rapora her booster için "dersten önce / dersten sonra" sayısını yaz.

**Booster'a özel:**
- **Çekiç (13):** "Bombaya vur" denemesinde ret yazısı **mutlaka** görünür: "Çekiç **bombayı** kıramaz." Ret animasyonu bittikten sonra, ≥ 1,2 sn (PM_132'de görünmedi).
- **Saat (18):**
  - **Buz sayacı:** Büyüsün, en az 28 pt rakam, panelin hemen altında. "+… sn" yazısını örtmesin.
  - **Şerit hatası:** Donma anında bir itişin şeridi çıkmıyor (PM_132 ÖNEMLİ açık); düzelt.
  - **Yavaş oyuncu:**
    - Uygulamada süre yavaş bota göre hesaplansın (hamle 2,6 sn).
    - İlk "Tekrar dene"den sonra +10 sn.
    - Yavaş çekme tarzı 2 denemeden fazla kaybetmemeli.
- **Değnek (25):**
  - Sıkışık olmayan bölgeye dokunulursa: "Burası **sıkışık değil**." Değnek harcanmaz.
  - Değnekten sonra adım 4: kurtulan parça el + şeritle bir kez çıkarılır. Kurtulma böylece görülür; PM_132 KRİTİK açığı kapanır.

## 4. Bomba patlaması okunsun (PM_132 KRİTİK açık)
- Mini sahnede ve gerçek oyunda sayı 0 olunca sırayla:
  1. Bombalı parça 3 kez kırmızı çakar (0,45 sn).
  2. Parça çatlar ve 6–10 parçaya ayrılıp savrulur (0,5 sn), kısa duman.
  3. Patlama sesi.
- "Bölüm biter!" ancak parçalar dağıldıktan sonra çıkar.
- Turuncu daire tek başına kalmasın.

## 5. Zincir: disk yeri ve ses
### 5.1 Disk (zincir ucundaki yuvarlak bağlantı)
- **Kural:** Parça üstündeki her rozet, parçanın **iç güvenli alanında** durur. Rozetler: zincir diski, kilit rozeti, bomba rozeti. Güvenli alan, her kenardan çıkıntı ve girinti derinliği kadar içeride olan dikdörtgen. Hiçbir rozet bir kenarın çıkıntı ya da girinti profilini örtmez.
- **Zincir diski:**
  - Aşağı, parçanın merkezine doğru taşınsın.
  - Gerekirse %10–20 küçülsün. Zincirin okunurluğu bozulmasın; en az 64 px parçada disk seçilsin.
  - Zincirin çizgisi (halkalar) yeni disk yerine bağlansın.
- **Kontrol:**
  - Bütün parça şekillerinde (dört kenarda çıkıntı, girinti ve düz kenarın her birleşimi) rozetli ve rozetsiz kenar çizgisi karşılaştırılsın. Rozet kenar profilinin hiçbir pikselini örtmemeli.
  - 7. bölüm, 30. bölüm ve zincirli bir normal bölümde önce/sonra yakın plan karesi.

### 5.2 Ses
| An | Ses |
|---|---|
| Zincirli iki parçadan birine **dokunma** (parmak iner) | kısa zincir şıngırtısı |
| Sürüklerken ve sallarken | hafif şıngırtı, en sık 0,25 sn'de bir |
| İtip takılınca (geri sekme) | gerilme + şıngırtı (mevcut varsa koru) |
| Çiftin birlikte çıkışı | zincir sesi + çıkış sesi |

- Ses seviyesi diğer efektlerle dengeli (kayma sesinin ~%80'i).
- Titreşim haritası aynen.

## 6. Kazanma ekranı ve sandık
### 6.1 Booster duyurusu kalkar
- Kazanma ekranındaki "Booster açıldı: …" yazısı ve uçan booster ikonu **kalkar**.
- **Sandıkla aynı bölüm:** Booster'ın açıldığı bölüm sandık bölümüyse (ör. 5. bölüm, makas), booster **sandığın ödülü olarak** çıkar: "+3 Makas", açılıştaki sayı.
- **Diğerleri (12, 17, 24):** Duyuru yok. Booster, sıradaki bölümün dersinde "Ücretsiz" etiketiyle tanıtılır (Toon Blast'taki gibi).
- **Mantık:** Booster'ın açılma mantığı (hangi bölümde açılır) değişmez; yalnız gösterim.

### 6.2 Sandık: tık tık tık
- Sandık kazanma ekranıyla gelir ve "Sandığa dokun!" bekler (PM_132).
- **Üç dokunuş:**
  1. Küçük sarsıntı + tık sesi + birkaç kıvılcım.
  2. Daha büyük sarsıntı, sandık şişer (squash), sesi bir ton tiz, kapak aralığından ışık sızar.
  3. Kapak fırlar, ışık patlaması.
- Dokunuşlar arası en az 0,15 sn; daha hızlı dokunuş sayılmaz ama kaybolmaz da (sıraya alınır).

### 6.3 Ödül anı (Block Out gibi)
- Kapak açılınca ekran %70 grileşir. Ödüller **ortada büyük** görünür:
  - altın yığını ve "+100" (gerçek miktar);
  - varsa booster'lar ("+3 Makas").
  - Hepsi hafif zıplayarak, sırayla.
- Oyuncu dokununca ya da 2 sn sonra:
  - Altınlar 8–12 jeton olarak yay çizip **üstteki altın sayacına** uçar.
  - Sayaç tık sesiyle sayarak yükselir ve hafifçe büyüyüp küçülür.
  - Booster'lar küçülüp kaybolur.
- **Altın sayacı:** Kazanma ekranında altın sayacı yoksa, ödül anında üst köşede geçici bir altın sayacı belirir ve iş bitince kaybolur. Menüdekiyle aynı görünüm.
- **Düğmeler:** Ödül anı bitince gelir.

### 6.4 Sandık ilerleme çubuğu
- 5 bölmeli çubuk kalır, ama yeni ikon.
- **İkon seçenekleri** (ikisini de yap, bayrakla seçilsin; Zeyd seçecek):
  - `&sandikikon=firca` (varsayılan): Jigo'nun **boya fırçası**. Dolu bölmede parlak, renkli; boş bölmede gri silüet.
  - `&sandikikon=yildiz`: Royal Match tarzında **şişkin, 3D görünen 2D yıldız**: kalın koyu kontur, üstte parlama, alt yarıda koyu ton, hafif gölge.
- **Ölçü:**
  - Her ikon bölmesine **tam otursun**: ikon bölmenin iç alanını %90–95 doldurur, kenarlarda boşluk yok.
  - Bölmeler arasında eşit, küçük ara.
  - 3x'te yakın plan karesi.
- **Dolma anı:** Her kazanmada yeni ikon bölmesine "pop" ile oturur (0,3 sn) + parıltı.
- **Çizim:** Mevcut sanat hattıyla (Codex sanat yönetmeni / `docs/art/ART_DIRECTOR_BRIEF.md`). Üretilemezse sebebini yaz, yıldız seçeneğini kodla çiz.

## 7. PM_132'nin diğer açıkları
- 664'te Jigo kutusunun ele 1–4 px değmesi ve değnek kutusunun karanlık rozete binmesi düzeltilsin (sıfır tolerans).
- Gösterme süreleri 23–25 sn kabul. Netlik süreden önemli; yeni adımlarla uzarsa da sorun değil.

## 8. Teslim
- **`ONIZLEME_HAZIR.md`:** p133 linki, süre tablosu, açık kalanlar. **Dur.**
- **Pano `docs/art/pm133/dersler.png`:** 1. bölüm ve 4 booster dersinin adımları, her olayın zaman çizgisiyle (sonuç biter → yazı çıkar arası).
- **Yakın planlar:** `docs/art/pm133/zincir_disk.png` (önce/sonra), `sandik_cubuk.png` (fırça ve yıldız, 3x).
- **GIF'ler (son turda):** `sandik_odul.gif` (tık tık tık + ödül + altın uçuşu) ve `makas_ders.gif`.
- **Rapor `RAPOR.md`:** Kısa: tablolar, booster sayıları, süreler, "karar verdim".
- **Kayıt:** `PROJE_DURUMU`'na tek satır. Commit + push.
- **Özet:** En altta kısa özet ve linkler (`p133/`, `&icerik=gomulu`): 1, 6, 7, 11, 13, 18, 25. Sandık için 5 ve 10.
