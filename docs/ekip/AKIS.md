# Kalite ekibi: her görevde akış (PM_130 §A, PM_131 §1, PM_132 §6)

Amaç: Zeyd'den önce işe başka gözler baksın. Kontroller pikseli ölçer; ekip **deneyimi** ölçer.

## Roller
- **Yapımcı (Claude Code):** işi yapar, ekibi çalıştırır, her eleştiri maddesine cevap yazar.
- **Eleştirmen (Codex, salt okunur):** `Tools/ekip/elestir.ps1 -Gorev PM_MESAJ_N -Tur plan|sonuc`. Çıktı `docs/tartisma/PM_N_plan.md` / `PM_N_sonucK.md`. En fazla 10 madde, `KRİTİK | ÖNEMLİ | KÜÇÜK`.
- **Yeni oyuncu testçisi:**
  - Oynatıcı `Tools/ekip/yeni_oyuncu.js`: yerel web build'i 390×844, dokunmatik, iPhone ajanıyla açar; değişen her bölümü 4 tarzda oynar (fiske, düz itiş, yavaş çekme, sabırsız). Kareler ve GIF'ler `docs/qa/ekip/PM_N/`.
  - **Dokunma testi (PM_131):** her rehberli adımda testçi istenen hamleyi gerçek oyuncu gibi yapar: parçanın ortasına basar, istenen yöne iter. Her adımda kaydeder: o noktada en üstte çizilen şey ne, dokunmayı oyunda ne aldı, hamle oldu mu. Bir ders öğesi (kutu, mini sahne, el, "Harika!", görev kutusu) parçanın ortasını örtüyor ya da dokunmayı yutuyorsa **KRİTİK**.
  - Kör izleyici `.claude/agents/yeni-oyuncu.md`: PM dosyasını okumaz; yalnız kareleri (2x çözünürlük, yanında dokunma kaydı: nereye bastı, ne oldu) ve bölümün tek cümlelik amacını görür; 6 soruyu cevaplar (5.: "Hangi yazıyı okuyamadım ya da hangi harf garip?"). 1. cevap engelin kuralını doğru söylemiyorsa ders **kaldı**.
- **Yerleşim denetimi (otomatik, sıfır tolerans, PM_131):** her ders adımında kutu, mini sahne, "Harika!", el ve görev kutusunun dikdörtgenleri; aydınlık parçalar, şerit, hedefin yolu, zincir, kilit/bomba rozetleri, booster çubuğu, HUD sayıları ve ekran kenarıyla **kesişme 0 px**. Tek istisna: eldivenin parmak ucu hedef parçanın üstüne basar. Bütün metinler kendi kutusunda, kırpılmadan.
- **Font testi (PM_131):** `Texts.cs`'teki bütün TR ve EN metinler ve bütün ders metinleri, kullanılan font varlığında eksik ya da yedek fontla çizilen glif içermez (oyun da `&qa=1` ile her yazıda kontrol eder: `[qa-font]`). "ÇçĞğİıÖöŞşÜü Ücretsiz Değnek Çıkamadı İkisi" satırı 3x'te çizilip rapora konur. Eksik/yedek glif **KRİTİK**.
- **Toon Blast kıyası (PM_131):** eleştirmen her ders adımının karesini `docs/qa/pm127/toonblast/`'taki en yakın kareyle yan yana görür ve her adıma tek satır yazar: "Toon Blast kadar net mi? Değilse fark: konum, boyut, okunurluk, aydınlık olan." 
- **PM ve Zeyd:** PM öncelik ve kabul ölçütünü yazar; Zeyd son zevk kararını verir.

## Akış
1. PM dosyasını oku, 10–20 satırlık uygulama planı yaz: `docs/tartisma/PM_N_plan_taslak.md`.
2. **Plan eleştirisi** (Codex) → her maddeye `KABUL (ne yapıldı)` ya da `RET (neden)` → planı güncelle.
3. Yapım + kendi testlerin.
   - **Masa başı mantık kontrolü (PM_132, build'den önce):** her ders için tablo: gösterilen her hamle engel olmasa geçerli mi; dersten sonra kalan tahtada ≥ 8 parça, ≥ 1 engel ve en az 2 çıkamayan parça var mı; booster'sız ve booster'lı bot süresi; tahta ölçeği normal mi (ders dışıyla aynı). Hepsi geçmeden build yok. (`Pm132Desk.Table`, EditMode testi aynı şartları korur.)
4. **Yeni oyuncu testi:** 4 tarz + dokunma testi + yerleşim denetimi + font testi + tahta dikdörtgeni kıyası (her adımda `&ders=0` açılışıyla piksel piksel; fark KRİTİK) + kör izleyici (her ders bölümü için ayrı koşu).
   - **Tur içinde yalnız değişen dersler** test edilir; değişmeyenlerin önceki sonucu geçerli.
   - **Ara turlar:** yalnız 390×844, iki tarz (düz itiş, sabırsız). **Son tur:** 4 tarz + 390×664.
   - **GIF yalnız son turda**, 2 ders (zincir, çekiç); gerisi kare panosu.
   - Kör izleyici ve eleştirmen her ders bölümünün ilk karesini aynı bölümün **mağaza ve ders dışı hâliyle** (NORMAL kareler) yan yana görür ve şunları da sorar: gösterilen hamle engel olmasa çalışır mıydı, dersten sonra gerçek iş kalıyor mu, booster'ı kendin kullandın mı.
5. **Sonuç eleştirisi** (Codex), kareler `-i` ile, Toon Blast kareleriyle yan yana.
6. KRİTİK ve ÖNEMLİ maddeleri düzelt, 4–5'i tekrarla. **Tur sınırı 3** (PM_132): 3. turdan sonra KRİTİK kalırsa durum "BİTMEDİ" ve nedeni; ÖNEMLİ kalırsa listelenir.
   - **PM sorusu yerine karar (PM_132):** kapsam içi belirsizlikte durma; `ZEYDIN_GOZU.md` ve Toon Blast referansına göre en mantıklısını yap, raporda "Karar verdim: … çünkü …". Yalnız oyun kuralını, ekonomiyi ya da Zeyd'in açıkça onayladığı bir şeyi değiştirecek konuda dur ve sor. PM'in metni Zeyd'in açık isteğiyle çelişirse Zeyd'in isteği geçerli.
   - **Süre raporu (PM_132):** aşama aşama süre tablosu (masa başı, her build dakikası, test, kör izleyici, Codex, GIF); **hedef toplam ≤ 3 saat**.
7. **PM bakışı (PM_131):** `dersler.png` (her adım + yanında Toon Blast karesi) hazır olunca önce `docs/art/pmN/ONIZLEME_HAZIR.md` (link + kısa not) yazılır ve **durulur**. Yayın (`magaza/`) ancak PM onaylayınca; onay Zeyd'in yapıştırdığı bir mesajla gelir.
8. **Rapor:** "Ekip ne buldu?" bölümü: her eleştiri maddesi ve sonucu tablo hâlinde, kör izleyicinin cevapları, dokunma/yerleşim/font tabloları, "PM'e sorular", Codex çağrı sayısı ve süresi.

- Kapsamı ya da Zeyd'in bir kararını değiştiren öneri uygulanmaz; "PM'e sorular"a taşınır.
- **Atlanabilir:** yalnız belge, veri sorgusu ya da tek satırlık düzeltme görevleri. Raporda "ekip atlandı: neden".
- **Tamamlandı tanımı:** `docs/ZEYDIN_GOZU.md`. Her yeni Zeyd geri bildirimi oraya bir satır.

## Kotalar
- Eleştirmen Codex'te (Zeyd'in ChatGPT planı) çalışır, Claude kotasını yemez.
- Kör izleyiciye yalnız kareler ve kısa amaç gider (ders başına ≤ 12 kare).
- Codex her zaman `< /dev/null`, zaman sınırıyla; Codex'e CLAUDE.md'yi uygulamaması ve kendini çağırmaması söylenir.
