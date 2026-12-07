# PM_MESAJ_134 (v2): Menü ve UI kiti: önce görsel seçenek (dur), sonra uygulama

**Ne zaman:** PM_133_EK2'den hemen sonra, aynı oturumda (PM_133, 133_EK ve 135 bitti). Aynı dal: `magaza-1.0`.
- **Bu dosya PM_134'ün ilk hâlinin yerine geçer.** O gönderilmedi; 6 Aralık 17:12'deki Maze Out geri bildirimi eklendi.
- **iOS build yok. `live/`'a yayın yok.** Önizleme `p134/`.
- **Akış:** PM_132 §6 düzeni.

## 0. Zeyd'in geri bildirimi (6 Aralık 16:45 ve 17:12)
- **Genel:**
  - "Maze Out'un menüsü, düğmeleri, renkleri, coin kısmı çok iyi; bizde hepsi dandik."
  - "Her şey net, temiz, akıyor. Bizim başarılar kısmı karmaşık: renkler, resimler karmaşık."
  - "Birebir aynısını yap demiyorum, referans."
- **Alt çubuk:**
  - Aradığı alt çubuk Maze Out'taki.
  - Ev ortada, yanlara kayılır.
  - Takımlar eklenebilir: "Yakında" ve arkada Jigo'lu güzel bir resim.
- **Üst bar:** Profil ve altın görünümü kötü. İsim barı olmasın, Block Out / Royal Match / Maze Out gibi olsun.
- **Avatarlar:** Maze Out'taki gibi çok sayıda resim; komik Jiggle'lar.
- **İsim:** Başta sorulmasın. "Oyuncu…" olsun, ~10 bölüm sonra menüye gelince sorulsun.
- **El:**
  - "Beğendiğim eli koymamışsın, küçük olanı koymuşsun, ben büyüğünü beğenmiştim."
  - Maze Out eli büyük tutuyor, belki biz de büyütelim.
- **Can sistemi:** "Bizde cana gerek yok. Hata yapmak serbest, süreyle yarışıyoruz."

**Referanslar:**
- `docs/referans/mazeout/` (kareler + `MAZEOUT_NOTLAR.md`, önce bunu oku).
- `Level Design/kareler/rm/` ve `Level Design/kareler/blockout/`.
- **Karakter, logo ve ikonları kopyalama;** sistemi, netliği ve işçiliği referans al. Bizim kimliğimiz: Jigo, Jiggle'lar, tablolar, Kont'un şatosu, ortadaki resim.

---

## A. Görsel seçenekler (yap, sonra DUR)
Uygulamaya geçmeden önce Zeyd seçecek. Yanlış yönde 4 saat harcamayalım.

### A1. UI kiti: iki seçenek
**Seçenekler:**
- **A:** Bizim mevcut renklerimiz (turkuaz-lacivert + krem + altın).
- **B:** Daha parlak ve daha az renkli bir yorum. Maze Out'un netliğinde, ama mavi-sarı kopyası değil.

**Her seçenekte tek sayfada:**
- **Panel:** Başlık şeridi + çerçeve + kapat X.
- **Düğmeler:** Ana (yeşil), ikincil, tehlike; normal ve basılı halleri.
- **Hap sayaç:** Altın + "+".
- **Avatar çerçevesi:** Kare-yuvarlak.
- **Sekme kutuları:** Seçili / seçili değil.
- **Diğerleri:** Anahtar (açık/kapalı), ilerleme çubuğu, rozet, liste kartı.

**İlkeler:**
- En fazla 4 ana renk.
- Kalın koyu kontur, üstte parlama, alt yarı koyu, yumuşak gölge.
- Her ikon kutusuna tam oturur.
- Yazı fontu tek (PM_131), Türkçe harfler kusursuz.

**Üretim:** Sanat hattıyla (Codex sanat yönetmeni, `docs/art/ART_DIRECTOR_BRIEF.md`). Görsel üretilemezse kod/vektörle çiz.

### A2. Ana ekran maketi (A ve B için)
390×844 maket. İçinde:
- **Üst bar:** avatar + altın hapı + dişli (§B2).
- **Orta:** Jigo sahnesi ve büyük "Bölüm N" düğmesi; mevcut koridor/tablo sahnesi korunabilir, maket iki düzenle.
- **Alt çubuk:** §B1.

### A3. Ekran maketleri
Profil (avatar ızgarası), Başarılar (sadeleştirilmiş), Takımlar "Yakında", Ayarlar.

### A4. Teslim ve dur
- **Dosya:** `docs/art/pm134/secenekler.png`. Solda referans karesi, ortada A, sağda B.
- **Not:** `ONIZLEME_HAZIR.md`'ye "Zeyd A mı B mi seçecek" yaz ve **dur**. Kod değişikliği yok.

---

## B. Uygulama (Zeyd seçtikten sonra; seçim PM mesajıyla gelir)
### B0. Seçim ve sanat (7 Aralık öğle): bunlar geçerli
**Önceki B0 (konsept_A, müze odası, `ui_kit_v2/sahne/`) iptal.** Codex gece çalışmasıyla v3'ü çizdi; bu bölüm onun yerine geçer.

- **Hedef görünüş:** `docs/art/ui_kit_v3/menu_onizleme.png` (Codex, image_gen).
  - Arka plan şimdiki turkuaz galeri koridoru: **değişmez**.
  - `ui_kit_v2/konsept_A.png` ve v2 sahne katmanları geçersiz.
- **Parçalar:** `docs/art/ui_kit_v3/parcalar/` (saydam PNG, @3x).
  - Dosya adı, boyut, 9-dilim payı ve yazı/delik kutusu `docs/art/ui_kit_v3/ASSET_LISTESI.md`'de.
  - Kutular başlangıç değeri: Unity'de 390×844 ve 430×932'de doğrula. Değiştirirsen listeye yaz.
  - v3'te olmayan bir parça gerekirse önce `docs/art/ui_kit_v2/uretim/`'e bak. v3'ün çerçeve diline uymuyorsa `docs/art/ui_kit_v3/EKSIK.md`'ye yaz.
- **Kaynak klasör:** Dosyalar `../ReverseSolver-pm134` çalışma kopyasında, git'e girmemiş.
  1. `pm134-a` dalını birleştir.
  2. `docs/art/ui_kit_v3/` içinden şunları bu dala kopyala: `parcalar/`, `ref/`, `ASSET_LISTESI.md`, `NOTLAR.md`, `CODEX_UI_V3.md`, `menu_onizleme.png`, `menu_yan_yana.png`, `panel_onizleme.png`, `secim_panosu.png`.
  3. `varyant/` ve `karsilastirma/` kopyalanmaz.
  4. `docs/art/pm134/sanat/` (9 avatar, `takimlar_yakinda.png`) dalda yoksa onu da kopyala.
- **Kural:**
  - Arayüzde **hiçbir düğme, panel, hap, sekme ya da ikon kodla çizilmez**; hepsi bu PNG'lerden, 9-dilimle esnetilir.
  - Yazılar oyunun fontuyla parçanın üstüne basılır.
  - Eksik parça gerekirse `docs/art/ui_kit_v3/EKSIK.md`'ye yaz (Codex çizecek). Kendin çizme.
- **Kıyas:** Her ekranın 390×844 karesi `menu_onizleme.png` ve `ui_kit_v3/ref/blockout_ana.png` ile yan yana. Eleştirmen işçiliği bunlarla kıyaslar.
- **Nereye ne gelir:**
  - **Alt çubuk (B1 bununla okunur):** Block Out'un aynısı.
    - `alt_cubuk_zemin.png`: tam genişlik, düz üst kenar, ekranın dibine kadar (safe area dahil). Yuvarlak kutu ve altta ayrı şerit **yok**.
    - Seçili sekme `sekme_secili_plaka.png`: çubuktan ~20 pt yukarı taşar, altı ekranın dibine iner. Basılıyken `_basili`.
    - Ayırıcı `sekme_ayirici.png`.
    - İkonlar `sekme_ikon_<ad>_normal` (seçili değil) ve `_secili` (plakada); ad yalnız seçilide, plakanın yazı kutusunda.
  - **Bölüm düğmesi:** `dugme_bolum_normal` / `_basili` (yeşil gövde, saran sarı-turuncu şerit). Solunda `dugme_bolumler_*` + `ikon_bolumler.png`, altında "Bölümler" yazısı.
  - **Üst bar:**
    - `avatar_cerceve.png`: avatar resmi deliğin altına girer.
    - `altin_hapi.png` + `jeton_yapboz.png` + `arti_dugme_*`.
    - `disli_dugme_*`.
    - Üst bara ayrı zemin bandı yok.
  - **Paneller** ("Emin misin?", ayarlar, isim, profil):
    - Parçalar: `panel_cerceve.png` + `panel_baslik.png` + `kapat_dugme_*`.
    - Düğmeler: Hayır = `dugme_ikincil_*`, Evet = `dugme_tehlike_*`. Örnek `panel_onizleme.png`.
    - Panel yüksekliği içeriğe göre ayarlanır: önizlemedeki boşluk fazla, tek satırlık soruda panel kısa olsun.
  - **Ayarlar:** `ses_` / `muzik_` / `titresim_` + `acik` / `kapali`, `anahtar_*`.
  - **Başarılar:** `liste_karti.png`, `ilerleme_bos` / `_dolu`.
  - **Yazı rengi ve gölgesi:** `menu_onizleme.png`'deki gibi (krem yazı, koyu kontur).
- **PM_134 A sorularının cevapları:**
  - Yalnız seçili sekme yazılı.
  - Başarılara ödül şimdilik yok.
  - "Bölümler" düğmesi kalır.
  - Sekme adı "Tablolar".
  - Başarı rozetleri ileride Codex'le yeniden çizilir, bu görevde mevcutlar.

### B1. Alt gezinme çubuğu (Maze Out düzeni)
- **5 sekme, soldan sağa:** Tablolar (galeri) · Başarılar · **Ev (ortada)** · Takımlar · Jiggle'lar.
  - Mevcut sekmeler korunur, Takımlar eklenir.
  - Uygulama Ev sekmesiyle açılır.
- **Seçili sekme:**
  - Diğerlerinden **~1,4 kat geniş**, çubuktan yukarı taşan.
  - v3 plakasıyla (B0), ikonu büyük ve **altında adı yazılı**.
- **Diğer sekmeler:** Eşit boyda, yalnız ikon.
- **Ayırıcılar:** İnce, **düz**, üstten ve alttan boşluklu.
- **Kenarlar:** Çubuk ekranın altını ve kenarlarını tam kaplar (safe area dahil).
- **Geçiş:**
  - Sayfa içeriği yatay kayar (0,28 sn ease-out); sağdakine geçince sola kayar.
  - Seçili kutu yeni sekmeye kayarak genişler.
  - Üst bar sabit.
- **Bayrak:** `&nav=esit` bütün sekmeleri eşit boyda gösterir. Zeyd daha önce "büyümesin" demişti, şimdi Maze Out'u referans gösterdi; ikisi de dursun.

### B2. Üst bar
- **Sol:** Kare-yuvarlak avatar, kit çerçevesiyle. Dokununca profil açılır.
- **Orta:** Altın hapı: jeton ikonu, sayı, köşede yeşil "+". "+" şimdilik altın bilgi penceresi açar; mağaza yoksa öyle kalsın, raporla.
- **Sağ:** Dişli.
- **Kaldırılan:** İsim barı.
- **Can sistemi yok.**
- **Sandık uçuşu:** PM_133'teki altın uçuşu bu hapın jetonuna iner.

### B3. İsim
- **Varsayılan isim:** "Oyuncu" + 4 rakam (EN "Player1234"). İlk açılışta isim sorulmaz.
- **İsim sorma penceresi** kitle, şu iki andan ilki gelince açılır:
  1. Oyuncu profili ilk kez açtığında.
  2. 10. bölümü bitirdikten sonra ana menüye ilk geldiğinde.
- **Pencere içeriği:**
  - Başlık "İsmin ne?".
  - Kutu ve "Devam" düğmesi.
  - X ile geçilebilir; geçilirse bir daha kendiliğinden sorulmaz, profilden değiştirilebilir.
- **Mevcut isim sorma ekranı** (açılışta) kalkar. Mevcut oyuncuların ismi korunur.

### B4. Avatarlar
- **En az 9 komik Jiggle avatarı.** Fikirler PM_134 ilk hâlindeki listede:
  - fırçayla kendini boyamış;
  - yüksük şapka;
  - düğme kalkan arkasından bakan;
  - çerçeveden kafa uzatan;
  - uyuyan;
  - şaşkın;
  - güneş gözlüklü;
  - taçlı;
  - Kont bıyıklı.
- **Ek:** Mevcut 5 renkli Jiggle da kalabilir.
- **Kırpma:** Kare-yuvarlak kırpmada yüz ortada. 256 ve 64 px'te okunur.
- **Profil:**
  - Avatar ızgarası 3×N. Seçili olan çerçeveli ve tikli, "Kaydet" ile kaydedilir.
  - Altında sade istatistik: ilk denemede kazanma, en uzun seri, kurtarılan tablo.

### B5. Takımlar sekmesi
- **Sayfa:** Büyük çizim: Jigo ve birkaç Jiggle takım hâlinde, şatonun önünde. Bize ait, sanat hattıyla.
- **Yazılar:**
  - Üstte "Yakında!" / "Coming Soon!".
  - Altta tek satır: "Arkadaşlarınla takım kur, tabloları birlikte kurtar." / "Team up with friends to save the paintings together."

### B6. Başarılar: sadeleştir
- **Kart:** Tek kart stili: ikon, başlık, ilerleme çubuğu, ödül, al düğmesi.
- **Renk:**
  - En fazla 2 vurgu rengi.
  - Kilitli olanlar gri silüet; tamamlananlar parlak.
- **Düzen:** Tek sütun, gruplu (Bölümler, Engeller, Booster'lar…).
- **İçerik:** Değişmez; yalnız görünüş. Önce/sonra karesi.

### B7. Ayarlar
- Kit paneliyle yeniden.
- **Ses / Müzik / Titreşim:** Üç büyük kare düğme, açık/kapalı açıkça görünsün.
- **Bildirim:** Bildirim izni sistemi varsa anahtar; yoksa ekleme, raporla.
- **Alttakiler:** Gizlilik ve Destek bağlantıları (mevcut).

### B8. El: Zeyd'in beğendiği büyük el geri
- **Hata (PM):** PM_127'de "el ~0,8 parça" diye küçültüldü.
- **Onaylı el:** PM_85'teki el, yani p20 eldiveninin çizimi (D) ve TASK41 hareketi. Çizim ve boyut PM_85 GIF'lerinden (`docs/art/pm85/`) ölçülsün.
- **Bu el her yerde:** Bütün derslerde, 1. bölümde, ipucunda ve destekte **bu çizim ve bu boyutta**. Hiçbir derste başka el çizimi kalmasın; ekrandaki her el örneğini tara, raporla.
- **Seçenekler:**
  - `&elboy=1` PM_85 boyu (varsayılan).
  - `&elboy=1.3` Maze Out'a yakın daha büyük.
  - Zeyd telefonda bakıp seçecek.
- **Kurallar aynen:** El hedefi kapatmaz, kutuya binmez (PM_131–133). Büyüyünce bu kontroller yeniden koşulsun.

## C. Kontrol ve teslim
- **A aşaması:** `secenekler.png` + `ONIZLEME_HAZIR.md` → dur.
- **B aşaması:**
  - **Ekran görüntüleri:** 390×844 ve 430×932, safe area'lı. Ana ekran, her sekme, profil, isim penceresi, ayarlar, başarılar (önce/sonra), Takımlar.
  - **GIF'ler:** `sekme_kayma.gif` ve el karşılaştırması (`elboy` 1 ve 1,3).
  - **Denetim:**
    - Yerleşim denetimi: kırpık yok, ikonlar tam oturuyor, safe area.
    - Eleştirmen yan yana kıyas yapar (Maze Out / Royal Match ↔ bizim).
  - **Bitiş:** `ONIZLEME_HAZIR.md` yaz, dur. `PROJE_DURUMU`'na tek satır. Commit + push.
- **Özet:** En altta kısa özet ve link: `https://zeydusht.github.io/reverse-solver-unity/p134/?lang=tr`
