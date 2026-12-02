# PM_MESAJ_127: Öğretim dili v2 (Toon Blast'a göre) + zincir dersi baştan

Dal: `magaza-1.0`. **iOS build yok.** Yalnız web QA (`magaza/`), ekran görüntüleri ve GIF. iOS build, QA turu 3'ün diğer maddeleriyle birlikte tek seferde atılacak.

Bu dosya, aynı numaralı önceki PM_127 taslağının yerine geçer.

---

## 0. Neden

**Zeyd (2 Aralık, 1.0.0 (12)), zincir dersi için:** "İnanılmaz kötü görünüyor, kullanıcı hiçbir şey anlamaz." Ekran görüntüsü: `docs/qa/pm127/zincir_ders_kotu.png`.
- Dev beyaz ok ve el, zincirli parçaların üstünü kapatıyor.
- Sağ alttaki ilgisiz parça ve **tahtanın altındaki zemin** de aydınlık. "Uçların yolu" ışığı tahtanın dışına taşıyor.
- Karartma zayıf.
- "Bunlar birbirine bağlı" diye anlatılmıyor, oyuncuya denetilmiyor.

**Zeyd'in kararı:** Öğretim, Toon Blast'ın ilk 60 bölümündeki gibi olacak. PM, Zeyd'in kaydettiği Toon Blast videosunu (60 bölüm, telefon kaydı) kare kare inceledi. Bulgular §1'de, kareler `docs/qa/pm127/toonblast/`'ta.

---

## 1. Toon Blast nasıl öğretiyor (videodan, kanıtlı)

Özet görsel: `docs/qa/pm127/toonblast/00_toonblast_ogretim_ozet.jpg`.

| # | Bölüm / an | Ne görülüyor | Kare |
|---|---|---|---|
| 1 | L1, ilk hamle | Tahta karartılmış, **yalnız oynanacak küp grubu** aydınlık. Krem kutu, kalın kenarlı: "Tap cubes next to **BALLOONS** to pop them!". Küçük beyaz eldiven gruptaki bir küpün üstünde. Kutu aydınlık alanın **hemen üstünde**, onu kapatmıyor. | 01 |
| 2 | L1, hedef sayacı | Tahta karartılmış, HUD'daki hamle sayacı aydınlık. **Büyük ok** sayacı gösteriyor. Kutu: "Clear all the balloons before you run out of moves!" + yeşil **Continue**. | 02 |
| 3 | L1, roket | "**Great!** Now tap the **ROCKET** to see what it does!". Adım geçince önce övgü. El roketin üstünde. | 03 |
| 4 | L10, çekiç | Booster **kartla değil, bölümün içinde** öğretiliyor. Tahta karanlık, booster yuvası aydınlık, üzerinde "Free". Büyük ok **booster'ın üstünde**, onu kapatmıyor. Kutu: "Tap to select the **HAMMER** Booster!" | 04 |
| 5 | L10, çekiç hedefi | Seçince yalnız hedef balon aydınlık + el: "Tap to balloon to remove it!". Kutu bu kez aydınlık alanın **altında**. | 05 |
| 6 | L11, yeni engel (baloncuk) | **Kart yok.** Bölüm açılır açılmaz tek adım: baloncuklu küp grubu aydınlık + el + "Tap cubes in a **BUBBLE** to collect it!". Oyuncu dokunur, baloncuklar patlar, hedef sayacı düşer, oyun serbest. Toplam ~2 sn. | 06, 07 |
| 7 | L13 / L17, eldiven / örs | Booster tanıtımı aynı kalıpta: ok + aydınlık yuva + tek cümle ("**BOXING GLOVE** removes everything in a row!"). | 08, 09 |
| 8 | L21 / L41 / L51, anlatılması zor engeller (şapka, ördek, ampul) | **Kart yok.** Tahtadaki engellerin kendisi aydınlık, gerisi karanlık. Tek cümle + **Continue** ("Bring a **RUBBER DUCK** to the bottom to collect it!"). Sonra oyun serbest; bölümün dizilişi engeli ilk hamlelerde kendiliğinden çalıştırıyor. | 10, 11, 12 |

**Çıkardığımız kurallar:**
1. **Bölüm başında okuma kartı yok.** Öğretim oyunun içinde, bölüm açılır açılmaz başlar.
2. **Bir adım = bir cümle = bir hareket.** Cümle kısa (≤ 10 kelime), konunun adı **BÜYÜK HARF**.
3. **Aydınlatma:** Yalnız öğretilen şey aydınlık (parçanın kendi şekli). Gerisi, HUD ve alt çubuk dahil, karanlık.
4. **El tahtadaki hedefe, ok tahtanın dışındaki hedefe** (HUD sayacı, booster yuvası). Ok hedefin **yanında** durur, asla üstüne binmez. Tahtadaki parçaya ok çizilmez.
5. **Kutu:** Aydınlık alanın hemen üstünde ya da altında. Aydınlık alanı kapatmaz.
6. **Continue yalnız açıklama adımında:** Oyuncunun yapacağı bir hamle yoksa düğme olur. Hamle varsa düğme yok, yalnız o hamle çalışır.
7. **Övgü:** Adım bitince kısa övgü ("Great!" → bizde "Harika!"), sonra sıradaki adım.
8. **Kısa:** Ders birkaç saniye sürer, sonra oyun serbest. Bölümün dizilişi dersi destekler.

---

## 2. Bizim öğretim dilimiz v2 (bütün dersler)

### 2.1 Görsel ölçüler
- **Karartma:** Siyah, **%78 opak** (Zeyd daha koyu istedi; Toon Blast ~%55). Tahta, arka plan, HUD ve alt çubuk dahil.
- **Aydınlatma:**
  - Yalnız istenen parçalar ve öğeler, **parçanın kendi şekliyle** (maske). Dikdörtgen yok, yol ışığı yok.
  - Tahtanın dışına ışık taşmaz; zemin, halı ve süslemeler hep karanlık.
  - Aydınlık parçanın kenarında 2–3 pt yumuşak altın parıltı. Parça kendi renginde, soluk değil.
  - Zincir aydınlıksa zincirin kendisi de (halkalar ve iki uçtaki yıldızlı kilitler) aydınlık.
- **El:** Onaylı rehber eli (PM_85: p20 eldiveni + TASK41 hareketi).
  - Boyu ~0,8 parça. İşaret parmağının ucu hedef parçanın ortasında ya da kayma yönündeki kenarında.
  - Kaydırma adımında el, kayma yönünde **bir parça boyu** kayar ve geri gelir (1,2 sn döngü).
  - El şunları **asla kapatmaz**: kilit rozeti, bomba sayısı, zincirin yıldızlı halkası, duvar şeridi. Gerekirse parçanın yanından gelsin.
- **Ok:** Onaylı krem/altın kenarlı şerit ok (PM_85, Codex B). Yalnız tahta dışındaki hedefler için: booster yuvası, HUD.
  - Boyu ~1 booster yuvası. Hedefe 8–12 pt mesafede, hafif yaylanır.
  - **Tahtanın içinde ok yok.** PM_126'daki dev beyaz kaydırma oku kalkıyor.
- **Ders kutusu:**
  - **Zemin ve kenar:** Krem zemin (#F6EBD3), kalın lacivert kenar (#1F3F8F), içte ince altın çizgi, hafif gölge.
  - **Yazı:** Oyunun yazı tipi, lacivert, 1–2 satır, konunun adı BÜYÜK HARF ve kraliyet mavisi.
  - **Konum:** Aydınlık alanın hemen üstünde ya da altında, 12–16 pt boşlukla. Ekranın yatay ortasında, en fazla ekran genişliğinin %86'sı.
  - **Kural:** Hiçbir zaman aydınlık bir parçayla ya da elle kesişmez.
- **Devam düğmesi:** Oyunun yeşil düğmesi, kutunun altına yarı taşar ("Devam" / "Continue").
- **Övgü:** Adım bitince aydınlık alanın üstünde 0,8 sn "Harika!" ("Great!"), küçük parıltı ve tık sesi.

### 2.2 Davranış
- **Bölüm başı:** Ders bölüm açılır açılmaz başlar. Dalış bitip tahta oturduktan 0,3 sn sonra.
- **İzin verilen hamle:** Hamle adımında yalnız o hamle çalışır. Başka yere dokunulursa el küçük bir sallanmayla işaret eder (mevcut davranış).
- **Saat:** Ders boyunca saat durur, ders bitince başlar (mevcut).
- **Ders kaç kez gelir:** Yalnız ilk oynayışta. Kaybedip tekrar oynayınca gelmez.
- **5 sn ipucu oku:** Ders sırasında çıkmaz (mevcut).
- **Süre sınırı:** Bir derste en fazla 4 adım, toplam ~10 sn. Devam düğmeli adım en fazla 1 tane.

---

## 3. Ders senaryoları

Metinler TR / EN. Büyük harfli kelimeler oyunda da büyük ve mavi.

### 3.1 Zincir (7. bölüm): baştan
**Bölümün dizilişi:** `LessonSlots126` ile yeniden üret. 4×4, ~15 parça, tek zincirli çift. Kurallar:
- **A:** Zincirin bir ucu. **Tam bir yönde** serbest çıkış yolu var (tercihen sağa ya da yukarı).
- **B:** Zincirin öbür ucu. Çıkış yolunu **tek bir parça (C)** kapatıyor. C'nin kendisi serbest çıkabiliyor.
- **C çıkınca:** A ve B birlikte çıkabiliyor.
- **Yerleşim:** A, B ve C tahtanın aynı yarısında, birbirine yakın. Ders kutusu üstte rahat sığsın.
- **Çözüm:** GreedySolver çözer. Ders bittikten sonra en az 3 serbest parça olur.

**Mini canlandırma kutusu** (Zeyd'in özel isteği, yalnız bu derste):
- **Konum:** Üst ortada, HUD ile tahta arasında, ders kutusuyla aynı stil. ~240×150 pt; altında 1 satır yazı.
- **İçerik:** Gerçek oyun çizimleriyle küçük bir sahne: A, B, zincir ve C, gerçek parça ve zincir resimleri. **Döngü 2,4 sn.** Video dosyası değil, oyunun içinde çizilir.
  - **Sahne 1, "takılıyor":** A kayar, zincir gerilir, A lastik gibi geri sıçrar. B, C'ye dayanıp titrer.
  - **Sahne 2, "önce alttaki":** C kayıp çıkar, sonra A ve B birlikte kayıp çıkar.

**Adımlar:**
1. **Tanıtım (Devam düğmeli):**
   - Aydınlık: A + B + zincir.
   - Mini kutuda sahne 1 dönüyor.
   - Kutu: "Bu ikisi **ZİNCİRLİ**. Birlikte hareket ederler." / "These two are **CHAINED**. They move together."
   - Devam'a basılır.
2. **Dene:**
   - Aydınlık: A + B + zincir. El A'nın yanında, çıkış yönünde bir parça kayıp geri gelir.
   - Kutu: "A'yı kaydırmayı dene." / "Try sliding this one."
   - Oyuncu A'yı kaydırır. A ~%40 ilerler, zincir gerilir, A lastikle geri döner. B, C'ye dayanıp sallanır. Zincir sesi + gerilme sesi + hafif titreşim.
3. **Neden olmadı:**
   - Aydınlık: B + C, A hafif aydınlık (%50).
   - Mini kutuda sahne 2.
   - Kutu: "Çıkamadı! Önce alttakinin **YOLUNU AÇ**." / "Stuck! **CLEAR THE WAY** for the other end first."
   - El C'nin yanında, kayma yönünde. Oyuncu C'yi çıkarır, övgü "Harika!"
4. **Birlikte çıkış:**
   - Aydınlık: A + B + zincir. El A'nın yanında.
   - Kutu: "Şimdi ikisi **BİRLİKTE** çıkar!" / "Now they leave **TOGETHER**!"
   - Oyuncu kaydırır, ikisi birlikte uçar, kutlama parıltısı + "Harika!"
   - Karartma kalkar, mini kutu kapanır, saat başlar.

### 3.2 Kilit (3. bölüm)
1. **Göster ve oynat (tek adım):**
   - Aydınlık: kilitli parça + yanındaki serbest bir parça.
   - Kutu: "**KİLİTLİ** parça: her hamlede sayı 1 azalır." / "**LOCKED** piece: the number drops by 1 each move."
   - El serbest parçanın yanında. Oyuncu oynatır; kilidin sayısı 1 azalır, rozet büyüyüp küçülür (0,3 sn).
2. **Kısa övgü:** "Gördün mü? **N** hamle kaldı." / "See? **N** moves to go." (N = kilidin o anki sayısı.) 1,2 sn sonra kendiliğinden kalkar, oyun serbest.
3. **Kilit açılınca:** Parçanın üstünde altın parlama + "Kilit açıldı!" + kilidin açılma sesi (mevcut).

### 3.3 Bomba (11. bölüm)
1. **Açıklama (Devam düğmeli):**
   - Aydınlık: bombalı parça.
   - Kutu: "**BOMBA**! Her hamlede sayısı 1 azalır. Sıfır olmadan çıkar!" / "**BOMB**! It counts down each move. Get it out before zero!"
2. **Göster:**
   - Aydınlık: bir serbest parça, bomba hafif aydınlık. El serbest parçanın yanında, oyuncu oynatır.
   - Bomba sayısı 1 azalır, rozet titrer.
   - Kutu: "Sayı azaldı. Şimdi **BOMBAYI** çıkar!" / "It dropped. Now take the **BOMB** out!"
3. **Çıkar:**
   - Aydınlık: bombalı parça, el yanında. Bombalı parça bu anda serbest olmalı (dizilişi buna göre üret).
   - Oyuncu çıkarır: "Bomba söndü!" Oyun serbest.

### 3.4 Duvar (21. bölüm)
1. **Dene:**
   - Aydınlık: duvar şeridi + duvara bakan parça P.
   - Kutu: "Bu parçayı **DUVARA** doğru kaydır." / "Slide this one toward the **WALL**."
   - El P'nin yanında, duvara doğru. Oyuncu kaydırır, P duvara çarpıp lastikle geri döner (duvar sesi).
2. **Neden:**
   - Kutu: "**DUVAR** durdurdu! Duvarlı kenardan çıkış yok." / "The **WALL** stopped it! No exit through a walled edge."
   - 1,2 sn sonra kendiliğinden geçer.
3. **Çöz:**
   - El P'nin yanında, öbür yönde. Kutu: "Başka yönden çıkar." / "Take it out another way."
   - Oyuncu çıkarır, "Harika!" Oyun serbest.

### 3.5 Booster'lar: makas (6), çekiç (13), saat (18), değnek (25)
- **Makas dersi:** Zeyd onayladı ("aferin"), akış aynen kalıyor. Yalnız §2.1'e uydur: karartma %78, kutu stili, krem ok, el ölçüsü.
- **Diğer üç booster:** Aynı kalıp. Booster'ı kazanma ekranında duyurma (PM_126) aynen kalıyor.
  1. Aydınlık: booster yuvası, üzerinde "Ücretsiz" etiketi. Krem ok yuvanın üstünde.
     - Kutu: "**ÇEKİÇ**'i seç!" / "Tap the **HAMMER**!"
     - Saatin ve değneğin cümlesi de aynı biçimde. Booster'ın ne yaptığını tek cümleyle söylesin; eski booster kartındaki açıklamadan kısalt. Örnek: "**SAAT** süreyi 10 sn dondurur!"
  2. Seçince hedef (parça ya da tahta çeyreği) aydınlık + el + tek cümle.
     - Örnek (çekiç): "Bir parçaya vur, **KIRILSIN**!" / "Tap a piece to **SMASH** it!". Cümle booster'ın gerçek işine uysun.
  3. Sonuç gelince "Harika!", oyun serbest.
- **İlk kullanım ücretsiz:** Booster sayısı düşmesin.

### 3.6 1. bölüm (rehberli)
Akış aynı kalsın. Yalnız görsel ölçüler §2.1'e uysun: karartma, kutu, el. Hiçbir adımda tahtanın içinde ok olmasın.

---

## 4. Otomatik kontroller (her ders, her adım)

Editörde 390×844 ve 3x çözünürlükte her adımın karesini al ve şunları kontrol et:
1. **Taşma:** Aydınlık piksellerin hepsi tahtanın içinde, ya da adımın hedefi HUD/booster ise orada. Tahtanın dışında aydınlık piksel yok.
2. **Kapatma:** El ve ok, hedefin önemli simgesini (kilit rozeti, bomba sayısı, zincir halkası, duvar şeridi) %10'dan fazla kapatmıyor.
3. **Kesişme:** Ders kutusu aydınlık bir alanla ya da elle kesişmiyor.
4. **Karartma:** Karanlık alanların ortalama parlaklığı, aynı karenin karartmasız halinin ≤ %25'i.
5. **Zincir dersi:** Yalnız A, B, zincir ve (3. adımda) C aydınlık. Başka parça aydınlık değil.

Bir kontrol geçmezse düzelt. Rapora tablo olarak yaz.

---

## 5. Teslim

- **Web:** `magaza/` güncellensin; verify 4/4.
- **Adım görselleri `docs/art/pm127/dersler_adim_adim.png`:** Her dersin her adımı. Satırlar: zincir, kilit, bomba, duvar, makas, çekiç, saat, değnek. Yanında Toon Blast'ın benzer karesi (`docs/qa/pm127/toonblast/`) küçük olarak.
- **GIF'ler:** `docs/art/pm127/zincir_ders.gif` ve `duvar_ders.gif`. 390×844, gerçek dokunuşlarla baştan sona; mini canlandırma kutusu görünsün.
- **Rapor `docs/art/pm127/RAPOR.md`:** Kısa. §4 kontrol tablosu ve değişen dosyalar.
- **Kayıt:** `PROJE_DURUMU`'na tek satır. Commit + push.
- **Özet mesaj:** Mesajının en altına kısa özet ve oynama linkleri:
  - zincir: `https://zeydusht.github.io/reverse-solver-unity/magaza/?lang=tr&lv=7`
  - kilit: `&lv=3`
  - bomba: `&lv=11`
  - duvar: `&lv=21`
  - makas: `&lv=6`
- **iOS build yok.**
