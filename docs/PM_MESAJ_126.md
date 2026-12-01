# PM_MESAJ_126: iPhone QA turu 2 (1.0.0 (11)) → tek build 1.0.0 (12)

Dal: `magaza-1.0`. Kaynaklar:
- Zeyd'in iki ekran kaydı (1 Aralık 22:02, PM izledi);
- Zeyd'in diktesi (22:27);
- PM notları `docs/qa/QA2_PM_TAHMINI.md`;
- telemetri.

**Kural (Zeyd):** Hepsi tek görevde, sonunda **tek build**. Her madde için önce/sonra görüntüsü (gerekirse GIF). Kapsam dar: listede olmayan hiçbir şeye dokunma. Dalış U1, renkler ve sesin seçimleri aynı kalsın; yalnız aşağıdaki düzey ve zamanlama değişir.

---

## A. Görsel oturma ("tam oturmalı")
1. **Avatarlar çerçeveye oturmuyor:**
   - Avatar resmi ve arkasındaki mavi daire altın halkayı tam doldurmuyor; aralarda boşluk ve kayma var.
   - Her yerde düzelt: menüdeki isim kutusu, Profil, Jiggles → My avatar seçicisi.
   - Aynı oran kuralı her yerde geçsin: mavi daire halkanın iç çapına birebir, karakter dairenin ortasında.
   - PM_124'te düzeldi denmişti ama Zeyd hâlâ görüyor. 3x iPhone ekranında büyütülmüş görüntüyle doğrula.
2. **Koleksiyon kartları:**
   - Kilitli kart "yüklenmemiş" gibi duruyor: arkada düz mavi var, kartla altın çerçeve arasında boşluk görünüyor.
   - Kart görseli çerçeveyle aynı boyda olsun, boşluk kalmasın.
   - Kilitli kart **açıkça kapalı** görünsün: koyu, dokulu bir kapak, ortada büyük kilit, istersen tablonun silueti. "Yükleniyor" hissi vermesin.
   - **Kırmızı köşe üçgenleri:** Zor bölüm işareti, anlamı belli değil. Kaldır ya da yalnız açılmış kartlarda göster; PM kararı: **kaldır**.
3. **Ana menü arka planı:**
   - Zeyd'e göre resim eskisinden daha yakın ve sola kaymış; eskiden etraf daha çok görünüyordu.
   - PM_115/116 öncesi p23 menüsüyle (kendi ilk karesiyle) karşılaştır. Fark varsa eski kadraja döndür; dalışın başlangıç karesi de ona göre.
   - **Kanıt:** iki görüntü yan yana.

## B. Profil
4. **İstatistikler:**
   - Kutular sayı yığını gibi duruyor (5/100, 4 min, 20%, 1/9, 46 sec). Anlamı görselle anlat. Örnekler:
     - bölüm ilerlemesi bir ilerleme çubuğu;
     - ilk deneme oranı küçük bir halka;
     - Jiggle sayısı Jiggle simgesiyle;
     - başarılar rozet sırası.
   - Az ve okunur yazı. İki seçenek hazırla, ekran görüntüsüyle (390×844); Zeyd seçecek. İkisi de build'e girmesin, bayrakla `&profil=a|b`; varsayılan şimdiki.
   - **"Total time" hatası:** "0 min" gösteriyor ama birkaç bölüm oynanmış. Toplam süre gerçekten toplansın.

## C. Öğretme: "okutma, oynatarak göster" (Toon Blast gibi)
5. **Engel tanıtımında kart yok:**
   - Bölüm başındaki okuma kartları kalksın: kilit, zincir, bomba, duvar ("A locked piece can't move for 5 moves… Start").
   - Yerine oyun içinde, makas dersindeki dil (PM_124: karartma + halka + el + ok + kısa yazı) kullanılsın. **Kilit örneği:**
     1. Bölüm açılır, kilitli parça aydınlık, gerisi karanlık. Yazı: "Bu parça kilitli. Her hamlede sayı 1 azalır."
     2. El serbest bir parçayı gösterir. Oyuncu oynatır, kilit 5 → 4 olur. Yazı: "Gördün mü? 4 hamle daha."
     3. Karartma kalkar, oyuncu oynar. Kilit 0'a inince kısa bir vurgu (parlama + ses) ve "Kilit açıldı!".
   - **Zincir:** Kısa ve basit olsun.
     - Zincirli iki parçadan biri serbest, öbürü kapalı. Oyuncuya serbest olanı oynatmayı dene dedir.
     - Çıkamadığında nedenini göster: öbür ucun yolu kapalı, ikisi birlikte gider.
     - Sonra öbürünün yolunu açtır.
     - Aydınlatma zincirin gerçek yoluyla birebir eşleşsin; şu an eski bir resimden kalmış, zincirle uyuşmuyor.
   - **Bomba ve duvar:** Aynı yapıda.
   - **Kapsam:**
     - Ders, bölümün ilk birkaç hamlesinde biter, oyun durmaz.
     - Sonra oyuncu normal oynar. Süre ders bitince başlasın.
     - Rehberde yanlış dokunuşta küçük sallanma kalsın.
6. **Ders bölümleri kısa:**
   - 7. bölüm (zincir dersi) 41 parça; Zeyd "çok uzun, kullanıcı anlamayacak" dedi. Ders bölümleri küçük olsun (en çok ~16–20 parça), dersin konusu dışında zorluk olmasın.
   - **Uygulama:** sl100'deki ders slotlarını (kilit, zincir, bomba, duvar) PM_82 modeliyle küçült. GreedySolver çözsün.
   - **Yayın:** Yalnız `live/`'daki ilgili bölümler değişir (yeni içerik sürümü) ve gömülü yedek güncellenir.
   - **Onay:** Yayın için PM onayı verildi: `--onay "PM_126 ders slotları"`.
7. **Yeni booster duyurusu:**
   - Bölüm başındaki "New booster: Scissors / Got it" kartı kalksın.
   - Yerine, booster'ın açılacağı bölümden **bir önceki bölümün kazanma ekranında** "Booster açıldı: Makas!" gösterilsin: ikon büyüyüp booster çubuğuna uçar.
   - Sonraki bölümde makas dersi (karartma + el) aynen kalsın. Zeyd: "tam istediğimiz gibi, aferin".
8. **"No limit" hiçbir bölümde olmasın:**
   - Her bölümün süresi olsun, 1. bölüm ve dersler dahil.
   - Ders bölümlerinde süre cömert olsun (sn/parça ≥ 3), ders sırasında süre durur.
   - Hangi bölümlerde "No limit" var, listele.

## D. Akış ve ekonomi
9. **Sandık geç geliyor:**
   - Kazanma → sandık → altın → düğmeler şu an ~14 sn sürüyor.
   - Sandık kazanma ekranıyla birlikte hemen gelsin. Açılması tek dokunuş, ödül hemen sayaca uçsun, düğmeler en geç 1,5 sn'de görünsün. Toplam ≤ 4 sn.
   - Dokunuş hepsini anında bitirebilsin.
10. **Başlangıç altını:**
    - 5000 çok. Başlangıç **500** (`live/config.json` + gömülü varsayılan).
    - **Ekonomi tablosu `docs/EKONOMI_v2.md`:** 1–30. bölümde kazanılan altın (bölüm +50, sandıklar, 2× reklam) ve devam fiyatları (900 / 1900 / 2900). Oyuncu ilk devamı kaçıncı bölümde altınla alabiliyor? Hedef: ~10.–12. bölüm. Tutmuyorsa en küçük ayarı öner, uygulama; PM karar verir.
    - Mağaza kurulumunda temiz kayıt 500 ile başlasın.
11. **Bölüm bitince boş tahta parlıyor:** "Level 6"ya basınca bitmiş, boş tahta (0 parça) bir an görünüyor, sonra koridor/dalış başlıyor. Görünmesin.
12. **Quit onayı:** Durdur → Quit onay sormadan çıkıyor, ilerleme gidiyor. Kısa onay olsun: "Çıkarsan bu bölüm baştan başlar" / "Çık" / "Devam".

## E. Ses
13. **Sessiz mod:**
    - iPhone sessiz moddayken müzik ve efektler susmalı (iOS `AVAudioSession` kategorisi `Ambient`). Titreşim devam etsin.
    - Kullanıcı başka müzik dinliyorsa (Spotify) onu kesmesin; oyun müziği o sırada çalmasın.
    - Şu an nasıl davrandığını raporda yaz.
14. **Kaydırma sesi yüksek:** Kaydırma ve çıkış sesi müziğe ve duvar sesine göre ~%20 (≈ −2 dB) kısılsın.
15. **Kaydırma sesi gecikiyor (~0,3 sn):** Zeyd "parmakla ittiğim an gelsin" diyor.
    - Ses, parçanın hareketi başladığı karede çalsın (fiske ya da sürükleme bırakıldığı an), çıkışta değil.
    - iOS ses gecikmesi için Unity DSP buffer "Best latency" olsun. Ses dosyasının başında sessizlik varsa kırp.
    - Gecikmeyi ölç: dokunuştan sesin ilk örneğine kadar ms; önce/sonra.
16. **Lastik eksik:** Zincirli parçalardan biri takılınca diğerleri gibi lastik (basılma/sekme) yapmıyor (Zeyd, 7. bölüm, alttaki parça). Bütün takılma türlerinde lastik çalışsın.

## F. QA_TURU_2 (`docs/QA_TURU_2.md`) maddeleri
17. **Reklam:**
    - `ad_failed` satırına yükleme hata kodu yazılsın (`value` alanında kısa JSON: `{"code":..,"domain":"..","msg":".."}`).
    - TestFlight kurulumunda (sandbox makbuzu) Google test kimlikleri, App Store'da gerçek kimlikler kullanılsın.
    - `ad_mode` `network` alanına yazılsın: `admob_test` / `admob`.
18. **Kare hızı ve performans:**
    - iOS'ta 60 FPS her geçişte korunsun, build kontrolü olsun (QA_TURU_2 §2).
    - Yeni olay `perf`: bölüm başına bir satır, `value`'da kısa JSON: `fps_avg`, `pct_over20ms`, `max_ms`, `low_power`, `thermal`, `model`.
      - **SQL:** `perf` olay adı canlıya eklendi (PM, migration `021b`).
    - **PM ölçümü (video):** Kaydırırken karelerin ~%94'ü yeni kare, ama 2–3 karelik (33–50 ms) teklemeler var.
      - Editörde 3x çözünürlükte, kaydırma sırasında en pahalı 5 şeyi bul.
      - Teklemenin sebebi bulunursa düzelt: GC tahsisi, ses başlatma, ilk kullanımda shader derleme.
19. **Sürüm yazısı:** Ayarlar'ın altında `p23-2026-11-16j` yazıyor. Mağaza ve TestFlight build'inde `1.0.0 (12)` yazsın; web'de kendi etiketi kalabilir.

## Bitiş
- **Testler:** EditMode testlerinin hepsi geçmeli; verify 4/4.
- **QA sürümü:** `magaza/` güncellensin (web QA).
- **Yeni build:** iOS dışa aktarımı **1.0.0 (12)**, release `ios-1.0.0-12`, TestFlight'a iş akışıyla yükle ve izle.
- **Rapor:** `docs/art/pm126/RAPOR.md`. İçinde:
  - madde başına sebep, düzeltme ve önce/sonra;
  - profil seçenekleri A/B;
  - ekonomi tablosu;
  - ses gecikmesi ölçümü.
- **Kayıt:** `PROJE_DURUMU`'na tek satır. Commit + push.
- **Özet mesaj:** Mesajının en altına çok kısa özet. Sonunda "TestFlight'ta 1.0.0 (12) var mı" ve profil seçenekleri için Zeyd'e soru olsun.
