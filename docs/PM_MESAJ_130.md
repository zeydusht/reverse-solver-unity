# PM_MESAJ_130: Kalite ekibi kurulumu + dersleri tam yapma (PM_128 + PM_129 birleşik)

Dal: `magaza-1.0`. **iOS build yok.** Yalnız web (`magaza/`), görseller ve GIF'ler. **`live/`'a yayın yok.**

`docs/PM_MESAJ_128.md` ve `docs/PM_MESAJ_129.md` hiç gönderilmedi. İkisi bu dosyada birleşti, **yalnız bu dosyayı uygula.** Aşağıda Bölüm A = eski PM_129 (kalite ekibi), Bölüm B = eski PM_128 (dersler, yol şeridi, Jigo).

## 0. Sıra (bu bölüm, A ve B'deki zamanlama cümlelerinin yerine geçer)
1. **Ekibi kur (A §4).**
   - Önce Codex'in çalıştığını doğrula. Çalışmıyorsa dur ve tam hata metnini yaz.
   - Sonra `docs/ZEYDIN_GOZU.md`, araçlar, ajan dosyaları ve CLAUDE.md kuralı.
2. **Ekibi kalibre et (A §5, yalnız PM_127 kısmı).**
   - Ekip, Zeyd'in PM_127'de bulduğu 3 eksikten (şerit düz itişte çıkmıyor, bomba dersi öğretmiyor, Jigo boş övgü) en az 2'sini kendi bulmalı.
   - Bulamazsa yönergeleri düzelt, en fazla 2 kez tekrar dene.
3. **Bölüm B'yi ekip akışıyla yap (A §2):**
   - Uygulama planı → **plan eleştirisi (Codex)** → maddelere cevap.
   - Yapım + kendi testlerin.
   - **Yeni oyuncu testi** (4 tarz + kör izleyici) → **sonuç eleştirisi (Codex)** → düzelt. En fazla 2 tur.
   - **Kör izleyici her ders bölümü için ayrı koşar.** Engelin kuralını kendi cümlesiyle söyleyemediği ders "kaldı" sayılır ve düzeltilir.
4. **Tek rapor** (§Teslim aşağıda).

**Geçersiz olanlar:**
- A'daki "PM_128 bittikten sonra" ve "oyun koduna dokunma" cümleleri. Bu görevde B için oyun koduna dokunulur.
- A §5'teki "ekibi PM_128'in teslimine uygula" kısmı. Bu artık 3. adımın kendisi.

**Teslim yolları:**
- B'deki bütün `docs/art/pm128/` yolları `docs/art/pm130/` olsun.
- A'daki `docs/ekip/RAPOR_129.md` yerine her şey tek dosyada: `docs/art/pm130/RAPOR.md`. İçinde şu bölümler olsun:
  1. Ekip kurulumu ve kalibrasyon tablosu.
  2. B'nin kontrol tabloları.
  3. "Ekip ne buldu?": eleştiri maddeleri ve sonuçları, her ders için kör izleyicinin 4 cevabı.
  4. PM'e sorular.
  5. Codex çağrı ve süre özeti.
  6. Değişen dosyalar.
- Yeni oyuncu kareleri: `docs/qa/ekip/PM_130/`. Tartışmalar: `docs/tartisma/PM_130_*.md`.
- **Özet mesaj:** Mesajının en altına kısa özet ve B §7'deki oynama linkleri (`&icerik=gomulu` ile).

**Zaman:** Acele etme. Çıta, Zeyd'in telefonu eline aldığında 2 dakikada temel bir eksik bulmaması.

---

# Bölüm A: Kalite ekibi (eski PM_129)

### 0. Neden
Son turlarda aynı şey oluyor: Claude Code'un bütün testleri geçiyor, Zeyd telefonu eline alınca 2 dakikada temel bir eksik buluyor.
- **PM_127:**
  - Yol şeridi yalnız yavaş çekmede çıkıyordu; Zeyd hiç göremedi. Test yavaş çekmeyi ölçmüştü.
  - Bomba dersi bombayı öğretmiyordu; test "adımlar çalışıyor mu"ya bakmıştı.
  - Jigo her bölümde boş övgü söylüyordu.
- **Daha önce:**
  - Avatar çerçeveye oturmuyordu; iki kez kaçtı.
  - Zincir dersinde dev ok parçaları kapatıyordu.
  - Booster yazısı çubuğa biniyordu.

**Sorun işçi sayısı değil.** Kontroller piksel ölçüyor, **deneyimi** ölçmüyor. Ve işi yapan ile kontrol eden aynı göz. Bu görev, Zeyd'den önce işe başka gözlerin bakmasını kuruyor.

---

### 1. Roller

#### 1.1 Yapımcı: Claude Code (sen)
Değişmiyor. İşi yapar, ekibi çalıştırır, eleştirilere tek tek cevap verir.

#### 1.2 Eleştirmen: Codex (ChatGPT modeli)
Farklı model, farklı kör noktalar.
- **Çalıştırma:** `codex exec` ile, **salt okunur** (`--sandbox read-only`). Dosya değiştiremez, yalnız MD yazısı döndürür.
- **Sarmalayıcı:** `Tools/ekip/elestir.ps1 -Gorev PM_MESAJ_N -Tur plan|sonuc`
  - Çıktıyı `docs/tartisma/PM_N_plan.md` ya da `docs/tartisma/PM_N_sonucK.md` olarak kaydeder.
- **Plan eleştirisi (kod yazmadan önce):**
  - **Girdi:** PM dosyası, `docs/ZEYDIN_GOZU.md`, ilgili referans notları (`docs/referans/`), Claude Code'un kısa uygulama planı.
  - **Soru:** "İlk kez oynayan sıradan bir oyuncu burada neyi anlamaz, neyi görmez? Görevin amacına göre ne eksik? Hangi kabul kontrolü yanlış şeyi ölçüyor?"
  - **Çıktı:** En fazla 10 madde. Her biri `KRİTİK | ÖNEMLİ | KÜÇÜK` etiketli ve tek cümle gerekçeli.
- **Sonuç eleştirisi (yapımdan sonra):**
  - **Girdi:** Yeni oyuncu testinin kareleri ve GIF kareleri, ölçüm tabloları, PM dosyası, `ZEYDIN_GOZU.md`.
  - Görsel ekleme destekleniyorsa (`-i`) kareler doğrudan verilsin. Desteklenmiyorsa her kare için kısa betimleme ve ölçüm.
  - Aynı biçimde en fazla 10 madde.
- **Cevap kuralı:** Claude Code her maddeye aynı MD dosyasında cevap yazar: `KABUL (ne yapıldı)` ya da `RET (neden)`. Sessizce geçilen madde olmaz.
- **Kapsam dışı öneri:** Kapsamı ya da Zeyd'in bir kararını değiştiren öneri uygulanmaz. Raporda "PM'e sorular" başlığına taşınır.

#### 1.3 Yeni oyuncu testçisi
İki parça.
- **a) Oynatıcı:** `Tools/ekip/yeni_oyuncu.js`, Playwright ile.
  - Yerel web build'i açar: 390×844, dokunmatik öykünme, iPhone kullanıcı ajanı.
  - Değişen her bölümü **4 tarzda** oynar:
    - **Hızlı fiske:** < 0,08 sn.
    - **Düz itiş:** ~0,15 sn, basılı tutmadan.
    - **Yavaş çekme.**
    - **Sabırsız:** açıklamalara hemen dokunur, rastgele yerlere basar.
  - Her tarz için GIF ve anahtar kareleri `docs/qa/ekip/PM_N/` klasörüne kaydeder.
- **b) Kör izleyici:** `.claude/agents/yeni-oyuncu.md` alt ajanı. Taze bağlamla çalışır; **PM dosyasını okumaz**.
  - Yalnız kareleri ve bölümün tek cümlelik amacını görür (ör. "bu bölüm bombayı öğretiyor").
  - Şunları yazar:
    1. Bu bölümde ne öğrendim, kendi cümlemle?
    2. Nerede ne yapacağımı bilemedim?
    3. Neyi fark etmedim ya da göremedim?
    4. Bir şey bir şeyin üstüne biniyor mu, taşıyor mu, kayıyor mu?
  - **Geçme ölçütü:** 1. cevabın engelin kuralını doğru söylemesi. Söyleyemiyorsa ders **kaldı**.

#### 1.4 PM (claude.ai) ve Zeyd
Değişmiyor. PM öncelik ve kabul ölçütünü yazar, Zeyd son zevk kararını verir. Ekip, Zeyd'e gitmeden önce bariz eksikleri yakalamak için var.

---

### 2. Her görevde akış (CLAUDE.md'ye kural olarak ekle)
1. PM dosyasını oku, 10–20 satırlık uygulama planı yaz: `docs/tartisma/PM_N_plan.md`.
2. **Plan eleştirisi** (Codex) → maddelere cevap → planı güncelle.
3. Yapım + kendi testlerin (mevcut).
4. **Yeni oyuncu testi:** 4 tarz + kör izleyici.
5. **Sonuç eleştirisi** (Codex).
6. KRİTİK ve ÖNEMLİ maddeleri düzelt, 4–5'i tekrarla. **En fazla 2 tur.** Sonra kalanları rapora yaz, bitir.
7. **Rapor:** Yeni bölüm "Ekip ne buldu?". Her eleştiri maddesi ve sonucu tablo hâlinde, kör izleyicinin 4 cevabı, "PM'e sorular".

**Ne zaman atlanabilir:** Yalnız belge, veri sorgusu ya da tek satırlık düzeltme görevlerinde; o zaman raporda "ekip atlandı: neden" yaz.

---

### 3. `docs/ZEYDIN_GOZU.md`: tamamlandı tanımı
Bu dosyayı oluştur. Kaynaklar: `docs/qa/QA2_PM_TAHMINI.md` ("Zeyd'in gözü" dersleri), PM_122–128'deki Zeyd geri bildirimleri, `PROJE_DURUMU`. En azından şunlar olsun:
- **Telefon boyutu:**
  - Her ekran 390×844'te ve 3x'te **yakından** kontrol edilir: çerçeveye oturma, boşluk, taşma, üst üste binme, kesik yazı.
- **Doğal oynayış:**
  - Her etkileşim hızlı fiske, düz itiş, yavaş çekme ve sabırsız dokunuşla denenir.
  - Yalnız yavaş oynayınca görünen şey "yok" sayılır.
- **Öğretim:**
  - Okutarak değil, yaptırarak öğretilir.
  - İlk kez gören biri kuralı kendi cümlesiyle söyleyebilmeli.
  - Her engel bir kez de yardımsız uygulatılır.
  - Düğme yok; ekrana dokununca geçilir.
- **Işık ve dikkat:**
  - Yalnız ilgili şey aydınlık; ilgisiz yer, zemin, tahta dışı karanlık.
  - El, ok ve kutu önemli şeyi kapatmaz.
- **Metin:**
  - Kısa, doğal Türkçe.
  - Boş övgü yok, tekrar eden yazı yok. Bilgi veren cümle.
  - Gereksiz etiket yok ("No limit" gibi).
- **His:**
  - Ses görüntüyle eş zamanlı (≤ 0,1 sn) ve seviyesi dengeli.
  - Animasyonda ani kayma veya sıçrama yok.
  - Zeyd'in onayladığı süreler değişmez.
- **Zorluk:**
  - Süreyle değil mantıkla zor.
  - Her kilit, bomba, duvar ve zincir gerçekten önemli; süs engel yok.
- **Ekonomi:** Ödüller hesaplı (ör. 5000 altın fazla, ~500).
- **Kapsam:**
  - İstenmeyen şey değişmez.
  - Değişiklikler bayrakla geri alınabilir (`&x=0`).

Her yeni Zeyd geri bildirimi bu dosyaya bir satır olarak eklenir. PM de ekler.

---

### 4. Kurulum
1. **Codex'i kontrol et:**
   - `codex --version` ve `codex login status`.
   - Küçük bir deneme: `codex exec --sandbox read-only "Merhaba, tek satır cevap ver"`.
   - Çalışmazsa dur ve raporda tam hata metnini yaz. Zeyd'in ChatGPT girişi gerekebilir.
2. **Dosyaları oluştur:**
   - `Tools/ekip/elestir.ps1`
   - `Tools/ekip/yeni_oyuncu.js`
   - `.claude/agents/yeni-oyuncu.md`
   - `.claude/agents/elestirmen.md` (Codex'i çağıran ince ajan)
   - `docs/ekip/AKIS.md` (§2'nin kısa hali)
   - `docs/ZEYDIN_GOZU.md`
   - `docs/tartisma/` ve `docs/qa/ekip/` klasörleri
3. **CLAUDE.md'ye §2 kuralını ekle.**
   - CLAUDE.md'deki "Codex'e devret" kuralı Codex'in kendini çağırmasına yol açmıştı (Ekim). Eleştirmen çağrısında Codex'e CLAUDE.md'yi uygulamamasını açıkça söyle.
4. **Kotalar:**
   - Eleştirmen Codex'te (Zeyd'in ChatGPT planı) çalışır, Claude kotasını yemez.
   - Kör izleyiciye yalnız kareler ve kısa amaç gider, uzun bağlam gitmez.
   - Her görevde Codex çağrı sayısını ve süresini raporla.

---

### 5. Kalibrasyon: ekip gerçekten işe yarıyor mu?
Ekibi **PM_127'nin teslimine** geriye dönük uygula. Eski hali `magaza/` geçmişinden ya da PM_127 GIF ve karelerinden al.

Zeyd'in PM_127'de bulduğu 3 eksik:
1. Şerit düz itişte çıkmıyor.
2. Bomba dersi bombayı öğretmiyor.
3. Jigo her bölümde boş övgü söylüyor.

- **Hedef:** Ekip bu 3 eksikten **en az 2'sini** Zeyd'e sormadan bulmalı.
- **Bulamazsa:** Eleştirmen ve kör izleyici yönergelerini düzelt, en fazla 2 kez tekrar dene.
- **Sonuç:** Hangisini buldu, hangisini kaçırdı. Rapora yaz.

Sonra ekibi **PM_128'in teslimine** de uygula. Bulduğu KRİTİK ve ÖNEMLİ maddeleri düzelt; bu, PM_128'in ikinci turu sayılır.

---

### 6. Teslim
- **`docs/ekip/RAPOR_129.md`:**
  - Kurulum durumu.
  - Kalibrasyon tablosu (PM_127: 3 eksikten kaçını buldu).
  - PM_128 için bulunanlar ve düzeltilenler.
  - Codex çağrı ve süre özeti.
- **Kayıt:** `PROJE_DURUMU`'na tek satır. Commit + push.
- **Web:** PM_128 düzeltmesi yapıldıysa `magaza/` güncellensin; verify 4/4. `live/`'a yayın yok.
- **Özet:** Mesajının en altına kısa özet ve oynama linkleri.

---

# Bölüm B: Dersleri tam yap, yol şeridi her itişte, Jigo yalnız anlamlı anlarda (eski PM_128)

### 0. Zeyd'in geri bildirimi (5 Aralık, PM_127'yi telefonda oynadıktan sonra)
- "Şeridi neredeyse hiç görmedim. Basılı tutup bekleyince çıkıyor, dümdüz itince çıkmıyor. Dümdüz itince çıksın."
- "Şerit taşabilir." → `&yoltasma` artık varsayılan.
- "Bütün bölümleri ders olarak yapacaktık. Bomba dersi saçma: bir parça çıkarıyorsun, sonra 'bombayı çıkar' diyor. Bombayı anlamadım. Hâlâ normal bölüm gibi."
- "Anladım düğmesi olmasın. Toon Blast'taki gibi ekranın herhangi bir yerine dokununca geçsin."
- "Bütün derslerin tam olsun: zincir, makas, çekiç, saat, değnek. Eksiksiz."
- "Jigo her bölümde konuşmasın; 1. bölümde 'harika, çok iyisin' saçma. Arada bir, hafif zor bölümlerde gelsin. 'Harika!'nın altında 'Harika iş' yazması saçma. Toon Blast'taki gibi gerçek şeyler söylesin: üst üste 3 kez kazandın, bu bölümü deneyenlerin %4'ü ilk denemede geçiyor gibi."
- "Yarım yamalak iş yapıyormuşuz gibi geldi. Düzgün çalışın."

**Çıta:** Her ders, oyuncunun o engeli **gerçekten anlayıp kendi başına kullandığı** bir bölüm olacak. Ders bitince oyuncu o engeli bir kez de yardımsız çözmeli.

---

### 1. Yol şeridi: her itişte görünsün

PM_127 §2.3'ü şöyle değiştir:
- **Doğuş:** Parmak ≥ 4 pt kaydığında, yön belli olur olmaz. Hızlı itişte, fiskede ve basılı tutmadan doğrudan kaydırmada da çıkar. "Hızlı fiskede şerit doğmaz" kuralı kalkıyor.
- **Hızlı itiş:** Parça şerit büyümeden yola çıkmışsa şerit 0,15 sn'de büyümez, **tam boyuyla anında** çıkar. Parça şeridin üstünde kayar.
- **Kalma süresi:** Bırakmadan sonra şerit en az **0,30 sn** görünür kalır, sonra 0,20 sn'de söner. Açık yolda parça şeridin içinden geçip çıkarken görünür. Kapalı yolda kırmızı aynı süreyle kalır.
- **Taşma:** `&yoltasma=1` varsayılan olsun. Şerit çerçevenin dışına ~0,9 parça boyu taşar, ama **dışarıdaki kısım düzgünce solarak biter** (gradyan, %100 → %0). Kutu gibi kesik bitmesin. `&yoltasma=0` eski hâl.
- **Görünürlük:** Açık renkli resimlerde soluk. Her ders bölümünde ve 2., 8., 15. bölümde ölç: şeridin altındaki resim ile şerit arasındaki ortalama parlaklık farkı **≥ %12** olsun. Tutmazsa opaklığı en fazla %45'e çıkar ve 1 pt'lik çok ince koyu kenar (siyah %15) ekle. Sonucu rapora tablo olarak yaz.
- **Ders ve ipucu:** Önceden çizili şerit artık kenardaki parçada da görünür (taşma sayesinde). İpucunda krem ok tamamen kalksın, her durumda şerit.

**Kontrol (otomatik):** 2. bölümde üç hareketi kaydet: yavaş çekme, normal itiş (~0,15 sn), hızlı fiske (< 0,08 sn). Üçünde de şerit en az 0,30 sn görünmeli. GIF: `docs/art/pm128/yol_itis.gif`.

---

### 2. Ders bölümleri: hepsi gerçek ders bölümü

#### 2.1 Ortak kurallar (bütün dersler)
- **Açıklama adımı:**
  - Düğme yok, "Anladım" ve "Devam" yazmıyor.
  - Kutu çıktıktan **0,6 sn sonra** ekranın herhangi bir yerine dokunmak adımı geçirir. 0,6 sn'den önceki dokunuşlar sayılmaz, yanlışlıkla atlanmasın.
  - 0,6 sn'de kutunun altında küçük, soluk, nabız gibi atan "dokun" işareti belirir (yazı değil, küçük bir parmak ikonu).
  - PM_127'deki yeşil Devam düğmesi bütün derslerden kalksın.
- **Hamle adımı:** Yalnız istenen hamle çalışır (mevcut).
- **Ders bölümü yapısı:** Her ders bölümü üç kısım:
  1. **Gösterme:** Engel tanıtılır, ne yaptığı görülür. 1–2 açıklama + 1–2 rehberli hamle.
  2. **Uygulama:** Aynı engelin **ikinci bir örneği**ni oyuncu **yardımsız** çözer. Karartma kalkar, kısa görev kutusu bir kez çıkar ("Şimdi diğer bombayı sen kurtar!"). Şerit ve normal ipucu açık.
  3. **Bitiş:** Kalan birkaç kolay parça, bölüm biter.
- **Kaybetme yok:**
  - Ders bölümlerinde can gitmez.
  - Süre gösterme kısmında durur. Uygulama kısmında akar, ama bölümün süresi rahat olsun (bot süresinin ≥ 3 katı).
  - Uygulamada bomba patlar ya da süre biterse "Tekrar dene!" ile **uygulamanın başına** geri sarılır; gösterme kısmı tekrar oynatılmaz.
- **Uzunluk:** Gösterme ≤ 15 sn; bütün bölüm ≤ 60 sn.
- **Diziliş:**
  - Ders tahtaları `LessonSlots126`/`MakeChain127` gibi elle kurallı üretilsin. Her bölüm için kurallar aşağıda.
  - GreedySolver çözsün. Uygulama kısmında engel **gerçekten önemli** olsun: engelle uğraşmadan bölüm bitmesin.
- **Görsel dil:** PM_127 §2.1 aynen. Karartma, parça şekilli ışık, krem kutu, küçük el, şerit.

#### 2.2 Kilit (3. bölüm)
- **Diziliş:**
  - 4×4. İki kilitli parça var.
  - K1: sayı 3. Kilit açılmadan bölüm bitmesin; K1 başka bir parçanın yolunu kapatsın.
  - K2: sayı 4, uygulama için.
  - En az 4 serbest parça.
- **Gösterme:**
  1. Açıklama (dokun): K1 aydınlık. "Bu parça **KİLİTLİ**. Kilit açılmadan çıkamaz." Aydınlık parçanın üstünde mini animasyon: kilitli parça kaymaya çalışır, kilit sallanır, geri döner.
  2. Hamle: K1'i dene. Oyuncu K1'i iter, parça kilitle sallanıp geri döner. Kutu: "Kilitli! Sayı **0** olunca açılır."
  3. Hamle: serbest parçayı çıkar. Sayı 3→2 olur, rozet büyüyüp küçülür. Kutu: "Her hamlede sayı **1 azalır**." Ardından tek rehberli hamle daha: 2→1.
  4. Bir hamle daha (rehbersiz, karartma hafif): 1→0. Kilit açılma animasyonu. "Kilit açıldı! Şimdi çıkar." K1 çıkar, Harika.
- **Uygulama:** "Şimdi diğer kilidi sen aç!" K2: sayı 4, yardımsız.
- **EN:** "This piece is **LOCKED**. It can't move until it opens." · "Locked! It opens at **0**." · "The number drops by **1** each move." · "Unlocked! Take it out." · "Now open the other lock yourself!"

#### 2.3 Zincir (7. bölüm)
- **Gösterme:** PM_127'deki akış aynen (A dener, takılır → C'yi aç → ikisi birlikte). Yalnız Devam düğmesi kalkar, dokunarak geçilir.
- **Diziliş:** L126C v2'yi büyüt (4×4 → 4×5 ya da 5×5). İkinci bir zincirli çift ekle: bir ucu tek bir parçayla kapalı ve açması 2 hamle sürsün.
- **Uygulama:** "Şimdi diğer çifti sen çıkar!"

#### 2.4 Bomba (11. bölüm): baştan
- **Diziliş:**
  - 5×5.
  - Solda B1: sayı 4. Önünde tek bir engel parça.
  - Sağda B2: sayı 7. Çıkması için önce 2–3 parça açılmalı.
  - Sayılar öyle seçilsin ki B1 ve B2 doğru sırayla rahatça kurtulsun, ama oyuncu B2'yi unutursa patlasın.
- **Gösterme:**
  1. **Açıklama (dokun):** İki bomba aydınlık.
     - "Bunlar **BOMBA**. Her hamlede sayıları **1 azalır**." / "These are **BOMBS**. They count down by **1** each move."
     - Üst ortada mini canlandırma kutusu (zincirdekiyle aynı stil, oyunun çizimleriyle). Döngü 2,4 sn: sayı 2 → 1 → 0, bomba patlar, küçük "Bölüm biter" yazısı.
  2. **Açıklama (dokun):** "**0** olmadan bombalı parçayı tahtadan çıkarmalısın!" / "Get the bomb piece out before it hits **0**!"
  3. **Hamle:**
     - B1'in önündeki parça aydınlık, el ve şerit görünür.
     - Oyuncu çıkarır. İki bomba da 1 azalır (4→3, 7→6); rozetler büyüyüp küçülür ve titrer.
     - Kutu: "Gördün mü? **İkisi de** azaldı." / "See? **Both** dropped." 1,2 sn sonra geçer.
  4. **Hamle:** B1 aydınlık, el ve şerit görünür. "Yolu açık. **BOMBAYI** çıkar!" Oyuncu çıkarır → "Bomba söndü!" + Harika.
- **Uygulama:**
  - Karartma kalkar. B2 hafif parıldar.
  - Kutu: "Şimdi sağdakini sen kurtar! **6** hamlen var." / "Now save the right one! You have **6** moves." Sayı o anki değerden gelir.
  - Patlarsa "Tekrar dene!" ve uygulama başına geri sarılır.
- **Bitiş:** B2 çıkınca "Bomba söndü!", kalan kolay parçalar.

#### 2.5 Duvar (21. bölüm)
- **Gösterme:** PM_127 akışı aynen, dokunarak geçilir. Şerit duvara kadar gelir; çarpınca kırmızı.
- **Diziliş:** İkinci duvarlı kenar ekle. Arkasında bir parça var ve tek çıkışı diğer yönde, önce bir parça açılınca.
- **Uygulama:** "Şimdi bunu sen çıkar!"

#### 2.6 Booster dersleri: her biri baştan sona tam
Her booster dersi aynı dört adım:
1. **Seç:** Yuva aydınlık, ok, "Ücretsiz".
2. **Hedef:** Doğru hedef parça aydınlık, el.
3. **Sonuç:** Etki oynatılır. Ardından "Ne oldu?" açıklaması (dokun) gelir. Booster'ın yaptığını tek cümleyle ve **görerek** anlatır.
4. **Ne zaman kullanılır:** Tek cümle (dokun). "Takıldığında kullan" gibi.

Ders tahtası öyle dizilsin ki booster **gerçekten işe yarasın**: kullanılınca sıkışık bir durum açılsın.

- **Makas (6):** Zeyd'in onayladığı akış aynen. Yalnız Devam kalkar ve 3–4. adım yoksa eklenir:
  - "Makas iki parçanın **bağlantısını keser**."
  - "Zincirli ya da takılan parçalarda işe yarar."
  - Cümleler makasın gerçek işine uysun.
- **Çekiç (13):**
  - **Diziliş:** Bir parça yolu kapatıyor; çıkarmak ≥ 3 hamle sürüyor. Çekiç onu doğrudan kırar ve 2 parçanın yolu açılır.
  - **Adımlar:**
    1. "**ÇEKİCİ** seç!"
    2. "Bu parçaya vur!"
    3. Kırılır; açılan yollar şeritle gösterilir. "Çekiç bir parçayı **tek vuruşta kırar**."
    4. "Yolunu kapatan parça çıkmıyorsa kullan."
- **Saat (18):**
  - **Diziliş:** Ders bölümü düşük süreyle başlar (örn. 0:25); gösterme sırasında süre durur.
  - **Adımlar:**
    1. "**SAAT**i seç!"
    2. Süre sayacı buz efektiyle donar; üstünde 10 sn'lik geri sayım çubuğu. "Süre **10 sn** durdu!"
    3. Oyuncu bu sırada 2–3 parça çıkarır (yardımsız, karartma yok). Çubuk biter: "Süre yeniden akıyor."
    4. "Süren azalınca kullan."
- **Değnek (25):**
  - **Adımlar:**
    1. "**DEĞNEĞİ** seç!"
    2. Doğru bölge aydınlık, el: "Bu bölgeyi seç." Onay adımı da rehberli.
    3. Etki oynatılır; değişen bağlantılar kısa parıltıyla gösterilir. Açıklama, değneğin **gerçek** işini tek cümleyle söylesin. Koddan bak, tahmin etme.
    4. "Bölge sıkıştığında kullan."
  - **Diziliş:** Değnek kullanılmadan zor, kullanılınca rahat çözülen bir bölge.
- **İlk kullanım ücretsiz:** Booster sayısı düşmesin (mevcut).
- **Uygulama:** Booster derslerinde ayrı uygulama kısmı yok; bölüm kısa bir serbest kısımla biter. Booster sayısı 1 daha verilsin ki oyuncu isterse tekrar denesin.

#### 2.7 1. bölüm
- Akış aynı, açıklama adımları dokunarak geçilir.
- Rehberli parçanın şeridi (taşmalı) görünür.

---

### 3. Jigo'nun sözü: yalnız anlamlı anlarda, gerçek bilgiyle

PM_127 §3.7'yi baştan değiştir.

#### 3.1 Ne zaman konuşur
- **İlk 10 bölümde hiç konuşmaz**, ders bölümleri dahil.
- Konuşursa en fazla **3 kazanmada 1**. Kural tutmuyorsa balon hiç çıkmaz; boş "Harika iş" yok.
- **Genel havuz tamamen kalkar:** "Harika iş", "Ustalaşıyorsun", "Jiggle'lar sana minnettar" gibi cümleler yok.
- Aynı kural art arda iki kez gelmez.

#### 3.2 Hangi cümleler (ilk tutan kural)
1. **Gerçek ilk deneme oranı:**
   - Koşul: Bölüm ilk denemede geçildi, gerçek verideki ilk deneme oranı **≤ %35** ve o bölümde **≥ 30 oyuncu** var.
   - "Bu bölümü oyuncuların yalnız **%X**'i ilk denemede geçiyor!" / "Only **X%** of players beat this level on the first try!"
2. **Seri:**
   - Koşul: Üst üste ilk denemede kazanılan bölüm sayısı **3, 5, 10, 20** olunca (yalnız bu sayılarda).
   - "**3** bölümdür üst üste ilk denemede!" / "**3** levels in a row, first try!"
3. **Zor, ilk deneme:** Zor ya da çok zor bölüm ilk denemede ve hiç takılmadan.
   - "Zor bölümü **hiç takılmadan** geçtin!" / "Hard level, **not a single bump**!"
4. **Uzun mücadele:** Aynı bölümü ≥ 3 kez kaybettikten sonra kazanmak.
   - "**4.** denemede geldi. Pes etmedin!" / "Got it on try **4**. You never gave up!"
5. **Gerçek hız:**
   - Koşul: Verideki bitirme sürelerinin en hızlı %10'unda ve **≥ 30 oyuncu** var.
   - "Oyuncuların **%90**'ından hızlı bitirdin!" / "Faster than **90%** of players!"
6. **Kilometre taşı:** 25., 50., 75., 100. bölüm.
   - "**50** tablo kurtuldu!" / "**50** paintings saved!"

#### 3.3 Veri (kural 1 ve 5)
- **Uydurma sayı yok.** Model tahmini (`PWin1Blended` vb.) bu cümlelerde kullanılmaz. Yalnız gerçek oyuncu verisi.
- **Supabase:** `sl_events`'ten bölüm başına bir görünüm yaz (`v_level_facts`):
  - ilk deneme sayısı ve oranı;
  - kazanılan denemelerin bitirme süresi yüzdelikleri (p10, p50);
  - oyuncu sayısı.
  - Demo ve test oturumları (`cohort`/`platform` etiketleriyle), hariç tutulan oyuncular dışarıda kalsın.
  - Anon erişim kapalı; yalnız service role okusun.
- **Yayın akışı:**
  - Bir betik bu görünümden `level_facts.json` üretsin ve `live/` içine koysun. Oyun oradan okusun.
  - Dosya yoksa ya da bölümde < 30 oyuncu varsa kural 1 ve 5 hiç çalışmaz.
  - **`live/`'a yayın Zeyd'in onayıyla.** Bu görevde yalnız betik ve görünüm hazır olsun, örnek çıktıyı rapora koy.
- **Takip sayaçları:** Seri, deneme ve bölüm sayaçları cihazda tutulur (mevcut kayıt sistemiyle).

#### 3.4 Görünüm
- "Harika!" başlığı kalır. Balon yalnız kural tuttuğunda çıkar.
- Balon başlığın altında, Jigo'nun yanında, bilgi cümlesi gibi durur. Sayı ve yüzdeler kraliyet mavisi, kalın.
- `&jigosoz=0` kapalı.
- **Test için:** `&jigotest=1..6`, ilgili kuralı zorla göstersin. Yüzde yoksa örnek değerle ve görselin altına "(örnek)" yaz.

---

### 4. Küçük düzeltme
- Kazanma ekranında "Booster açıldı: ÇEKİÇ!" yazısı sandık çubuğuna değiyor, uçan booster ikonu "Menü" düğmesinin üstünden geçiyor.
- Yazıyı çubuğun 8 pt altına al. İkon uçuşu düğmelerin **arkasından** geçsin ya da yolu düğmelere değmesin.
- 12. ve 13. bölümün ekran görüntüsüyle doğrula.

---

### 5. Canlı içerik ve test
- Ders bölümlerinin yeni dizilişleri `sl100.json` ve gömülü yedeğe girsin.
- **`live/`'a yayınlama.** Zeyd önce görsün diye `magaza/`'ya `&icerik=gomulu` bayrağı ekle: canlı içerik yerine gömülü içeriği kullansın. Bayrak yoksa davranış aynı.
- Zeyd beğenince `live/` yayını ayrı bir onayla yapılacak.

---

### 6. Otomatik kontroller
- PM_127 §4'teki bütün kontroller her yeni adım için tekrar.
- **Her ders bölümü için bot koşusu:**
  1. Gösterme kısmı rehberle biter.
  2. Uygulama kısmı engelle uğraşmadan **bitmiyor** (engeli yok sayan bot takılıyor).
  3. Doğru oynayan bot ≤ 60 sn'de bitiriyor.
  4. Uygulamada kaybedince geri sarma çalışıyor.
- **Dokunarak geçme:** 0,6 sn'den önceki dokunuş geçirmiyor, sonraki geçiriyor; düğme yok.
- **Jigo:**
  - 1–10. bölümde balon yok.
  - 30 bölümlük simülasyonda balon sayısı ≤ 10, art arda aynı kural yok.
  - Veri yokken kural 1 ve 5 hiç gelmiyor.
- **Şerit:** §1'deki üç hareket ve görünürlük tablosu.

### 7. Teslim
- **Web:** `magaza/` güncellensin; verify 4/4.
- **`docs/art/pm128/dersler.png`:** her ders bölümünün her adımı + uygulama kısmının ilk karesi.
- **GIF'ler (390×844, gerçek dokunuşlarla baştan sona):** `bomba_ders.gif`, `kilit_ders.gif`, `zincir_ders.gif`, `duvar_ders.gif`, `cekic_ders.gif`, `saat_ders.gif`, `degnek_ders.gif`, `makas_ders.gif`, `yol_itis.gif`.
- **`docs/art/pm128/jigo.png`:** 6 kural + "balon yok" örneği.
- **`docs/art/pm128/RAPOR.md`:** kısa. Kontrol tabloları, değişen dosyalar, `v_level_facts` örnek çıktısı.
- **Kayıt:** `PROJE_DURUMU`'na tek satır. Commit + push.
- **Özet:** Mesajının en altına kısa özet ve oynama linkleri, hepsi `&icerik=gomulu` ile:
  - `https://zeydusht.github.io/reverse-solver-unity/magaza/?lang=tr&icerik=gomulu&lv=3` (kilit)
  - aynı link `&lv=6` (makas), `&lv=7` (zincir), `&lv=11` (bomba), `&lv=13` (çekiç), `&lv=18` (saat), `&lv=21` (duvar), `&lv=25` (değnek)
  - `&lv=2` (şerit)
- **iOS build yok.**
