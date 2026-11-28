# Oyuncu tahmin modeli (27 Kasım 2026 gecesi)

**Zeyd'in isteği:**
- Oyuncunun ilk 7 bölümünden (ya da ilk günlerinden) üç şeyi tahmin et:
  - ne kadar becerikli;
  - kaç bölüm oynayacak;
  - kaç TL getirecek.
- Python'la yap, hazırla.

**Kısa cevap:**
- **Model hazır ve çalışıyor.** Yeri `Tools/model/oyuncu/tahmin/`. Soft launch verisi gelince tek komutla çalışır (bölüm 7). Veritabanına kendisi yazmaz.
- **Beceri: Elo puanı, satrançtaki gibi.** Oyuncuya ve bölüme aynı cetvelde puan veriyor.
  - pt1'de oyunculardan ölçülen bölüm zorluğu, model v3'ün bölüm tasarımından yaptığı tahminle aynı sırada: sıra uyumu 0,92.
  - Ama ilk 7 bölüm kolay olduğu için becerinin belirsizliği 7. bölümde hâlâ yüksek: ±95 Elo.
- **Kaç bölüm / kaç TL: 7. bölümden tahmin orta güçte.** Cevabı bilinen sahte oyuncu dünyasında:
  - "kalan bölüm sıralaması" (0,5 = yazı-tura): pt1 gibi oyuncularda 0,58, iyi bir bulmaca oyununda 0,67;
  - oyuncunun gizli özelliklerini bilen "kâhin" bile 0,72–0,77'yi geçemiyor, çünkü oyuncunun ne zaman sıkılacağının bir kısmı şans.
- **Kaç kurulum lazım:** model 300–600 kurulumda tavanına yaklaşıyor.
  - Ama **en az 4 haftalık veri** lazım.
  - 2 haftalık veriyle kohortun toplam gelir tahmini %17–31 fazla çıktı.
  - Soft launch (150 kurulum, ~2 hafta) için kişi bazında tahmin değil, kohort raporu.
- **Daha çok veri değil, daha çok bilgi.**
  - Veri arttıkça model kendi tavanında duruyor.
  - Tavanı yükselten şey: daha geç tahmin (1.–3. gün) ve yeni sinyaller (ödüllü reklam kabulü, ertesi gün dönüş).
- **pt1'de (33 oyuncu) kişi bazında ömür tahmini tutmadı.** Doğru sınavla sıralama gücü 0,42–0,51, yani yazı-tura.
- **Veritabanı tarafı da hazır (ikinci tur, bölüm 8).**
  - 020'yi Claude Code'a bırakmadan ben yazdım.
  - Görünümlerin hesabının Python'la birebir aynı olduğunu sahte veriyle kanıtladım.
  - Tahminler değiştirilemez bir tabloya yazılıyor, sonra gerçekle kıyaslanacak.
  - Kurulum Zeyd'in "kur" onayını bekliyor.
- **Eski bir hatayı düzelttim.** Dün "yapısal model 0,35 aldı, rastgeleden kötü" demiştim. Bu kısmen **sınav hatasıymış**: aynı sınavda hiçbir şey bilmeyen model 0,02 alıyor (bölüm 5).

Kod `Tools/model/oyuncu/tahmin/`, sayılar `Tools/model/out/tahmin/`, Excel `docs/model/RS_Tahmin_Modeli.xlsx`, grafikler `docs/model/tahmin/`.

## 1. Model ne yapıyor? Üç parça

### 1a. Beceri puanı (Elo)
- **Satranç gibi.** Oyuncunun bir puanı var, bölümün de bir puanı var. İlk denemede geçme şansı:
  - P(geçer) = 1 / (1 + 10^((bölüm Elo − oyuncu Elo) / 400));
  - eşit puanda %50; bölüm 400 puan daha zorsa %9.
- **Her yeni denemede şans artıyor (öğrenme).** pt1'de 2. denemede, 1. denemeye göre yaklaşık 70 Elo kolaylaşıyor.
- **İkinci ölçü, hız.** Kolay bölümü herkes geçer ama becerikli daha çabuk geçer.
  - pt1'de 1 birim beceri farkı (~174 Elo) kazanma süresini %12 kısaltıyor.
  - Hızı katınca 7. bölümdeki belirsizlik ±122'den ±95 Elo'ya iniyor.
- **Az veride ortalamaya çekme.** 3 bölüm oynamış oyuncuya "dahi" demiyoruz; puanı 1500'e yakın tutulur, oynadıkça açılır (belirsizlik sütunu bunu gösterir).
- **Bilinen yöntem:** IRT (Rasch modeli), eğitim sınavlarında kullanılan. chess.com bulmacaları da oyuncuya ve bulmacaya puan veriyor.

### 1b. Kaç bölüm oynar? (tehlike modeli)
- **Her bölümde tek soru:** "Bu oyuncu bu bölümden sonra bırakır mı?"
- **Bırakma olasılığını belirleyenler:**
  - bölümün yeri;
  - zorluğu (Elo);
  - oyuncunun becerisi ile bölüm zorluğu farkı;
  - erken davranışı. Erken davranış 13 özellik: ilk denemede geçme, deneme sayısı, hız, kayıptan sonra tekrar deneme hızı, oturum sayısı, oynanan dakika, sessizlik süresi …
- **Beklenen bölüm** = her bölüme ulaşma olasılıklarının toplamı.
- **Neden düz regresyon değil:** hâlâ oynayan oyuncunun "kaç bölüm oynadığı" henüz bitmedi (sansürlü veri, Ders 13). Düz regresyon onu "az oynadı" sayar. Tehlike modeli her oyuncuyu yalnız gördüğü bölümler kadar kullanır.

### 1c. Kaç TL getirir?
- **Gelir** = şu ana kadar gelen + Σ (bölüme ulaşma olasılığı × o bölümde beklenen reklam geliri).
- **Bölüm başına gelir oyunun kurallarından** (`AdRules.cs`):
  - geçiş reklamı 12. bölümden sonra, 3 kazançta bir, 120 sn arayla;
  - R1 süre bitince +30 sn;
  - R2 2× altın;
  - R4 menü hediyesi.
- **Oyuncu çarpanı:** ödüllü reklamı ne sıklıkla kabul ettiği. Az veride 1'e çekilir.
- **Soft launch'ta** gerçek gelir ve kabul oranları `ad_shown` / `ad_offer` olaylarından gelir (PM_118). pt1'de kurallardan tahmin.

### 1d. Segment = beceri × değer
- 3 beceri grubu (Usta / Orta / Çırak) × 3 değer grubu (Yüksek / Orta / Düşük) = 9 grup.
- Kesim noktaları eğitim verisinden. Böylece "Mayıs kohortu × Usta beceri / Yüksek değer" gibi tablolar her ay aynı cetvelle kurulur.

## 2. Nasıl sınadım? Sahte dünya

**Neden:**
- 51 oyuncuyla kişi bazında model sınanamaz.
- Önce cevabını bildiğim bir dünyada sınadım: model gerçeği bulabiliyor mu, kaç oyuncuyla?

**Sahte oyuncular:**
- Her sahte oyuncunun gizli özellikleri var. Model bunları görmez:
  - beceri;
  - bağlılık (geri gelme isteği);
  - sabır (kayıptan sonra vazgeçmeme);
  - reklam eğilimi.
- Oyun kuralları gerçek: 100 bölüm (sl100, zorluklar model v3'ten), reklam kuralları, +30 sn devam.

**pt1'e benzetme (kalibrasyon):**
- Aynı 40 bölüm ve aynı tarih aralığında sahte bir pt1 oynatıldım.
- 9 davranış ayarı, pt1'in 12 ölçüsüne uyacak şekilde arandı.

| Ölçü | pt1 (51 kişi) | Sahte pt1 |
|---|---|---|
| 3. / 7. / 10. bölümü geçen | %90 / %65 / %45 | %82 / %65 / %52 |
| 20. bölümü geçen / 40'ı bitiren | %24 / %14 | %26 / %12 |
| Ertesi gün dönen (D1) | %14 | %13 |
| Oyuncu başına oturum | 1,67 | 1,66 |

**Arama yöntemi:**
- İlk denediğim yöntem (Nelder–Mead) gürültülü hedefte takıldı.
- Diferansiyel evrim (popülasyonlu arama) çözdü; kayıp 0,107'den 0,011'e indi.

**İki dünya:**
- **pt1 gibi:** arkadaş testi davranışı; çoğu oyuncunun ömrü ilk oturumda bitiyor, D1 %15.
- **İyi bulmaca:**
  - geri gelme ayarları sektörün üst çeyreğine göre ayarlandı (GameAnalytics 2025–26: üst %25 oyunlar D1 ~%30, D7 %6–7);
  - elde edilen D1 %31, D7 %10.

**Zaman bölmeli sınav:**
- Model 56. güne kadarki veriyle eğitilir, sonrasını görmez.
- Sonraki 4 haftada gelen 4.000 yeni oyuncu tahmin edilir, 204. güne kadar izlenir.
- Eğitimdeki kurulum sayısı 150 ile 5.000 arasında değiştirildi. Her ayar 2 tohumla.

**Karşılaştırılan modeller:**
- Taban: herkese aynı tahmin.
- Yalnız beceri puanı.
- Tam model: bütün erken davranış.
- Çok özellikli: özellik çiftleri, zayıf ceza; ezber riski.
- Kâhin: tam modele gizli gerçek özellikler eklenmiş; bu model ailesinin tavanı.

## 3. Sonuçlar (sahte dünya)

![öğrenme eğrisi](tahmin/ogrenme_egrisi.png)

**7. bölümden "kaç bölüm daha oynar" sıralaması** (C-index: rastgele iki oyuncudan daha uzun oynayacağını söylediğimiz gerçekten daha uzun mu oynadı; 0,5 = yazı-tura):

| Eğitimdeki kurulum | 150 | 300 | 600 | 1.200 | 5.000 | Kâhin |
|---|---|---|---|---|---|---|
| pt1 gibi dünya, tam model | 0,54 | 0,56 | 0,57 | 0,57 | 0,58 | 0,72 |
| İyi bulmaca, tam model | 0,65 | 0,66 | 0,67 | 0,67 | 0,67 | 0,77 |
| İyi bulmaca, çok özellikli | 0,59 | 0,59 | 0,62 | 0,65 | 0,67 | |

- **Beceri ömrü söylemiyor (0,52–0,53).** pt1'deki "iki eksen" bulgusu sahte dünyada da çıktı:
  - beceri grupları gerçek beceriyi iyi ayırıyor (Usta ile Çırak arası ~190 Elo);
  - ama üçünün getirdiği gelir neredeyse aynı.
- **Tam model 300–600 kurulumda tavanına yaklaşıyor.** Sonra veri eklemek bir şey katmıyor. Kâhinle arasındaki fark, ilk 7 bölümde görünmeyen bilgi.
- **Çok özellikli model az veride ezberliyor** (Ders 3). Ancak 2.500–5.000 kurulumda tam modele yetişiyor, geçemiyor.
- **Sinyal senaryosu.** "İlk oturum davranışı gerçek bağlılığı ne kadar ele veriyor" ayarını 0 / 0,3 / 0,6 yaptım. Sonuç pek değişmedi: pt1 gibi dünyada 0,59 / 0,58 / 0,59, iyi dünyada 0,67 / 0,66 / 0,67. Çünkü ömrün çoğu ilk oturumun ne kadar uzun sürdüğünde.

![gelir](tahmin/ogrenme_gelir.png)

**Gelir.** Tam modelin "en değerli %20" dediği oyuncular gerçek gelirin ne kadarını getirdi (5.000 kurulum):

| Dünya | Rastgele seçim | Taban | Tam model | Kâhin | Kusursuz sıralama |
|---|---|---|---|---|---|
| pt1 gibi | %20 | %30 | %33 | %43 | %59 |
| İyi bulmaca | %20 | %26 | %32 | %39 | %48 |

- Taban da %20'den yüksek, çünkü ilk 7 bölümde kazanılan gelir zaten biliniyor.
- **Segmentler gerçekte ayrışıyor mu?** İyi dünyada, 2.500 kurulumla eğitilip 4.000 yeni oyuncuda:

| Kontrol noktası | Düşük değer grubu | Orta | Yüksek | Yüksek / düşük |
|---|---|---|---|---|
| 7. bölüm | 0,046 $ | 0,073 $ | 0,109 $ | 2,4 kat |
| 3. gün | 0,024 $ | 0,047 $ | 0,122 $ | 5 kat |

- Tahmin edilen grup ortalamaları gerçeğe yakın: 7. bölümde Yüksek grup için tahmin 0,111 $, gerçek 0,109 $.

**Kohort toplam gelir hatası** (tahmin toplamı / gerçek toplam − 1, 7. bölüm, tam model):
- 56 günlük veriyle:
  - pt1 gibi dünyada 150 kurulumda +%8, 300 ve üstünde ±%1,5 içinde;
  - iyi dünyada −%3 ile −%6 arası.
- **Veri süresi kritik.** İyi dünya, tam model:

| Eğitim verisi | 150 kurulum | 600 kurulum | Sıralama (C-index) |
|---|---|---|---|
| 14 gün | +%31 | +%17 | 0,61 |
| 28 gün | −%3 | +%1 | 0,64–0,66 |
| 56 gün | −%14 | −%4 | 0,66 |

  - 2 haftalık veride model yüksek bölümlerde oyuncunun nasıl davrandığını hiç görmemiş oluyor, tahmin şişiyor. Bu yüzden: **en az 4 hafta.**
  - 56 günde 150 kurulumla −%14, tohumlar arası oynaklık.

![kontrol noktaları](tahmin/kontrol_noktalari.png)

**Ne zaman tahmin etmeli?**
- 3. günde "toplam değer" sıralaması çok daha iyi (pt1 gibi dünyada en değerli %20, gelirin %66'sı). Çünkü değerin çoğu o güne kadar zaten yaşanmış.
- Geleceği sıralamak her noktada orta güçte: kalan bölüm C-index'i 1. günde 0,56–0,61, 3. günde 0,61–0,65.
- **Kullanım:**
  - 7. bölüm tahmini kişiye özel deneyim için (ipucu, +30 sn, teklif zamanlaması);
  - 3. gün tahmini reklam kanalı ve teklif kararları için (iOS'ta SKAN pencereleri de 0–2. ve 3–7. gün).
- **Bilinen sapma ve düzeltmesi:** 1. ve 3. gün tahmini iyi dünyada geliri %8–12 eksik tahmin ediyordu.
  - Sebep: "7 gün sessiz = bıraktı" kuralı, uzun ara verip geri gelenleri bırakmış sayıyor.
  - **Düzeltme (ikinci tur):** pencere artık veriden seçiliyor. Geri dönen oyuncuların iki oynama günü arasındaki boşlukların %95'i kaç günse o; 7–21 gün arası ve verinin üçte birini geçmez.

| 5.000 kurulum, 56 gün veri | 7 gün pencere | Veriden seçilen pencere |
|---|---|---|
| İyi dünya, 1. gün gelir hatası | −%8,5 | −%2,6 (pencere ~18 gün) |
| İyi dünya, 3. gün | −%8,8 | −%3,5 |
| İyi dünya, 7. bölüm | −%3,3 | +%2,6 |
| pt1 gibi dünya, 3. gün | −%0,8 | −%0,9 (pencere ~9 gün) |

  - 600 kurulumda da aynı yön: 1. gün −%10,7 → −%6,4. Sıralama gücü değişmedi. Kısa veride (3–4 hafta) pencere zaten ~7–9 günde kalıyor, fark tohumlar arası oynaklık içinde.

## 4. pt1 gerçek verisi

Veri: Supabase `v_attempts`, 51 oyuncu, 1.262 deneme, zamanlarıyla. Aktarımdan sonra 51 oyuncunun 9 toplamı (deneme sayısı, süreler, hamleler …) veritabanıyla karşılaştırıldı, hepsi tuttu. Bu kontrol 2 elle yazım hatasını yakaladı.

### 4a. Bölüm Elo'su

![bölüm elo](tahmin/bolum_elo.png)

- **Model v3 ile karşılaştırma:** en az 10 oyuncunun ulaştığı 25 bölümde sıra uyumu 0,92 (Pearson 0,94), ortalama fark 112 Elo.
- **Neden ham "ilk denemede geçen %" yetmez:** geç bölümlere yalnız iyi oyuncular ulaşıyor (hayatta kalan yanılgısı). Elo, kimin oynadığını hesaba katarak bunu düzeltir.
- **En zorlar:** 38. S38 (2.019 Elo), 25. S35 (1.933), 19. S28 (1.896), 34. S32 (1.833), 40. S33 (1.817).
- **Beceriyi en iyi ölçen bölümler:** ortalama oyuncunun ~%50 geçtikleri. 9. S20, 8. S47, 16. Z04, 23. S27, 35. S36.

### 4b. Beceri ne zaman belli oluyor?

![beceri ölçümü](tahmin/beceri_olcumu.png)

| Oynanan bölüm | 3 | 5 | 7 | 10 | 20 | 40 |
|---|---|---|---|---|---|---|
| Belirsizlik, yalnız kazandı / kaybetti (± Elo) | 130 | 123 | 122 | 106 | 83 | 63 |
| Hız da dahil (± Elo) | 113 | 102 | 95 | 83 | 66 | 50 |

- Hiç oynamadan herkes 1500 ± 133.
- İlk 7 bölümün çoğunu herkes ilk denemede geçtiği için kazan / kaybet neredeyse hiç bilgi vermiyor. Hız veriyor.
- **Beceri kalıcı.** 1–7. bölümden ölçülen puan, 8. bölüm sonrası ölçülen puanla aynı sırada: Spearman 0,56, p = 0,006, 24 oyuncu.

### 4c. Kaç bölüm oynar? pt1'de tutmadı

7. bölümü geçen 33 oyuncu, 5 katlı sınav × 25 tekrar. Her katta tek model; sıralama yalnız o katın içinde.

| Model | Kalan bölüm C-index | %10–%90 aralığı |
|---|---|---|
| Taban (herkese aynı) | 0,48 | 0,38–0,50 |
| Yalnız beceri | 0,51 | 0,30–0,71 |
| Tam model (13 özellik) | 0,42 | 0,19–0,64 |

- 33 oyuncuda 13 özellikli model ezberliyor ve yazı-turadan kötü.
- Sahte dünyada da 150 kurulumda tam model ancak 0,54 (pt1 gibi) veriyordu; pt1 bununla tutarlı.

## 5. Yol boyunca bulduğum hatalar

Bunlar mülakat için en değerli kısım: model kadar sınavı da sınadım.

1. **Sansür tuzağı. Bölüm sayısı %9–11 fazla çıkıyordu.**
   - "Bugün oynamıyor" görünen herkesi sansürlü sayınca, yakında bırakanların bırakma kaydı siliniyordu.
   - Çözüm: satırları 7 gün öncesine kadar kur; son bölümün etiketini son 7 gün belirlesin.
   - Sonra hata %0–2'ye indi.
2. **Ceza yanlış yere çekiyordu.** Az veride bölüm sayısı %11 az çıkıyordu.
   - Sabitsiz modelde ceza, bölüm etkilerini %50 bırakma ihtimaline çekiyordu.
   - Sabit terim cezasız olunca ortalamaya çekiyor. İyi dünyada 150 kurulumda hata −%11'den ~%0'a indi.
3. **Bir-oyuncu-dışarıda sınavın yapaylığı.**
   - Her oyuncunun tahmini başka bir modelden gelince ve hepsi tek havuzda sıralanınca, uzun oynayan dışarıda kalan model kötümser oluyor.
   - Sonuç: tahmin ile gerçek ters ilişkili çıkıyor. Hiçbir şey bilmeyen taban model bu sınavda 0,02 aldı.
   - Dünkü "yapısal model 0,35" büyük olasılıkla bundan. "İşe yaramıyor" doğru, "ters çalışıyor" yanlış.
   - Doğrusu: katlı sınav, sıralama kat içinde.
4. **Gürültülü hedefte takılan arama.** Nelder–Mead 73 adımda durdu, uyum kötüydü. Diferansiyel evrimle kayıp ~10 kat düştü.
5. **Veri aktarımı.** pt1 verisini aktarırken iki sayı yanlış yazıldı. Sağlama toplamları yakaladı.

## 6. Ürün için öneriler
- **Beceriyi ölçmek için zor bölüm koyma; hızı kullan.**
  - Beceriyi en iyi %50 geçilen bölüm ölçer, ama pt1'de erken duvarlar oyuncu kaybettirdi.
  - Hız telemetrisi zaten var (`dur`), bedava.
- **Ölçülecek sinyaller** (tavanı yükselten bilgi):
  - ödüllü reklam teklifi ve kabulü (`ad_offer`, PM_118);
  - ertesi gün dönüş;
  - oturum uzunluğu (019'da var).
- **Soft launch'ta** (150 kurulum, ~2 hafta) kişi bazında karar yok: kohort LTV eğrisi, bölüm hunisi, segment payları (`rapor_sl1.py`).
- **4+ hafta ve ~600+ kurulum olunca** kişi bazında tahmin açılır. 3. gün tahmini reklam kararları için, 7. bölüm tahmini oyun içi kişiselleştirme için. Her müdahale önce A/B testi (tahmin döngüsü, Ders 16).
- **Churn penceresi:** artık veriden seçiliyor (bölüm 3). Soft launch'ta kaç gün seçildiğini tahmin raporu yazıyor.

## 7. Nasıl çalıştırılır
Komutlar `Tools/model/oyuncu` klasöründe çalışır. Veritabanına yazan bir adım yok.

1. **Veriyi çek** (019 uygulandıktan sonra, salt okuma): `tahmin/sql/cekim.sql`, iki CSV: `sl1/denemeler.csv`, `sl1/olaylar.csv`.
2. **Soft launch raporu:**
   `python -m tahmin.rapor_sl1 --denemeler sl1/denemeler.csv --olaylar sl1/olaylar.csv --cikti ../../docs/model/sl1`
3. **Oyuncu tahmini:**
   `python -m tahmin.calistir --denemeler sl1/denemeler.csv --olaylar sl1/olaylar.csv --cikti ../out/tahmin/sl1 --kontrol bolum7`
   - `tahminler.csv` 020'deki `player_predictions` sütunlarıyla aynı.
   - Veri azsa uyarı yazar.
4. **pt1 ile deneme:** `python -m tahmin.calistir --pt1 --cikti ../out/tahmin/pt1_calistir`
5. **Supabase'ten çekilmiş veriyle (PM):** `python -m tahmin.rapor_sl1 --kompakt sl1/denemeler.txt sl1/olaylar.txt --cikti ../../docs/model/sl1` ve `python -m tahmin.calistir --kompakt sl1/denemeler.txt sl1/olaylar.txt --cikti ../out/tahmin/sl1 --sql`. Veri `tahmin/sql/cekim_kompakt.sql` ile çekilir; `sema.saglama()` toplamları kontrol eder.
6. **Uçtan uca prova:** `python -m tahmin.rapor_sl1 --sahte --cikti ../out/tahmin/sl1_sahte` (150 sahte kurulum, CSV'ler veritabanı sütun adlarıyla). Örnek çıktı `Tools/model/out/tahmin/sl1_sahte/`.
7. **Deneyleri yeniden üret:**
   - `python -m tahmin.kalibre` (pt1'e kalibrasyon); `python -m tahmin.kalibre --kompakt sl1/denemeler.txt sl1/olaylar.txt` (soft launch verisine);
   - `python -m tahmin.deney ana pt1` ve `ana iyi`;
   - `senaryo pt1|iyi`;
   - `python -m tahmin.ek_deney sure segment`;
   - `python -m tahmin.pt1_analiz`;
   - `python -m tahmin.grafikler pt1 ogrenme`;
   - `python -m tahmin.excel`.

## 8. Veritabanında: ölçüm görünümleri ve tahmin kaydı (ikinci tur)

**019 + 020 + 020b.**
- 019 soft launch tablolarını kurar (Claude Code yazmıştı). 020'yi ben yazdım (`docs/sql/020_oyuncu_modeli.sql`).
- **27 Kasım'da canlıya kuruldu** (Zeyd'in onayıyla). Canlıdaki 42 parça (görünüm tanımları, kurallar, tetikleyici, indeksler, sütun listeleri) yereldeki sınanmış kopyayla birebir aynı (md5 ile karşılaştırıldı).
- **020b (oyunun gönderim izni) 28 Kasım'da kuruldu.** Kurulumdan önce bulduğum hata:
  - Oyun satırları "aynı row_id varsa atla" diye gönderiyor (`on_conflict=row_id` + `resolution=ignore-duplicates`).
  - PostgreSQL bunun için iki şey istiyor: row_id'yi okuma izni ve yeni satırın bir okuma kuralından geçmesi. 019'da ikisi de yoktu.
  - Sonuç: soft launch'ta olayların hiçbiri yazılmazdı. Oyun reddedilen satırları kenara ayırdığı için (4xx → Parked) kimse fark etmezdi.
  - Aynı hata `continue_events`'te de var: 10 Kasım'daki düzeltme (016) yalnız ilk yarıyı yapmış, tabloda hâlâ 0 satır.
  - 020b ikisini de düzeltiyor. Dışarıdan yalnız rastgele 32 haneli row_id'ler ve satır sayısı görünür; cihaz, oyuncu ve gelir görünmez.
  - Yerelde canlının kopyasında önce hata, sonra düzeltme gösterildi (`sqltest/test_yetki.sql`).
  - Kurulumdan sonra canlıda da oyunun yöntemiyle deneme satırı yazıldı ve geri alındı: iki tabloda ekleme ve tekrar çalıştı, dışarıdan satır okunamıyor.

**Nasıl sınadım.** Bilgisayarımda üretimdeki tabloların kopyasıyla bir PostgreSQL 16 kurdum, 019 ve 020'yi uyguladım, 152 sahte oyuncu yükledim.
- **Görünümlerin hesabı Python'la birebir:**
  - `v_sl_oyuncu` 8 sütunda 152 oyuncunun hepsinde Python'la aynı (gelir farkı < 0,000001 $);
  - kohort LTV'nin 186 hücresinin hepsi aynı (yalnız yuvarlama farkı: SQL 6,25'i 6,3 yapıyor, Python 6,2);
  - test dosyaları `Tools/model/oyuncu/tahmin/sqltest/`.
- **Tahmin tablosu değişmez:** sonradan değiştirme ve silme engellendi; aynı tahmin iki kez yazılamıyor.

**Görünümler:**
- `v_sl_oyuncu`: cihaz başına bir satır:
  - kurulum günü, 0. gündeki oturum ve bölüm sayısı, D1 / D3 / D7 dönüşü (gün geçmediyse boş);
  - en yüksek bölüm, takıldığı bölüm, kayıp türleri, ilk 5 bölümdeki beceri ölçüleri;
  - segment (akıcı / deneyerek / erken);
  - yerleşim başına teklif ve izleme, gelir.
- `v_sl_kohort_ltv`: kurulum günü × kurulumdan bu yana gün (0–30): o gün aktif olanların yüzdesi ve kurulum başına birikimli gelir.
- `v_sl_reklam`: 019'daki günlük tabloya teklif sayısı ve ödüllü kabul oranı eklendi; gelir `ad_paid` satırlarından da gelir.
- `player_predictions` + `v_sl_tahmin_karsilastir`: her cihazın en son tahmini bugünkü gerçeğin yanında.
  - **Neden değişmez kayıt:** tahmin yazıldıktan sonra "düzeltme" cazibesi olmasın, model sürümleri adil kıyaslansın. Bölüm tahminlerindeki ön-kayıtla aynı mantık (`level_predictions`).
- Bütün `v_sl_*` görünümleri (019'unkiler dahil) dışarıya kapalı: oyun yalnız `sl_events`'e ve `plays`'e yazar, hiçbir görünümü okumaz. Görünümleri PM (servis rolü) ve SQL editörü okur.

**Dışlama değişikliği.** Önceki kural "a", "aa", "xxx" gibi tek harf tekrarı adları siliyordu.
- Mağazadan gelen sabırsız oyuncu tam böyle ad yazar. Onları silmek tutmayı olduğundan yüksek gösterir.
- Artık dışlama cihaz düzeyinde: Zeyd'in cihazları ve bir kez bile Zeyd / test adıyla oynamış cihazların bütün satırları dışarıda.
- Zeyd'in iPhone'u, mağaza sürümünde "Zeyd" adıyla ilk oynadığında kendiliğinden dışarıda kalır.
- Bedeli: Zeyd'in eski test adlarını ("aaa", "zz", "k" …) seçen bir yabancı da dışarıda kalır. Bu adlar nadir.

**Akış:**
1. Oyun → `plays` + `sl_events` tabloları → görünümler.
2. PM veriyi çeker (`tahmin/sql/cekim_kompakt.sql`): sıkıştırılmış satırlar + cihaz başına sağlama toplamları.
   - 150 kurulum, 3 hafta ≈ 225 KB.
   - Büyüyünce parça parça çekilir.
3. Raporlar ve tahmin:
   - `python -m tahmin.rapor_sl1 --kompakt denemeler.txt olaylar.txt --cikti …` (rapor);
   - `python -m tahmin.calistir --kompakt … --sql` (tahmin + `tahminler.sql`).
4. PM `tahminler.sql`'i Zeyd'in onayıyla `player_predictions`'a yazar.
5. Haftalar sonra `v_sl_tahmin_karsilastir` ile tahmin gerçekle kıyaslanır (modelin gerçek sınavı).

Bu yolun tamamı yerelde uçtan uca denendi: 152 cihazın sağlama toplamlarının hepsi tuttu, 101 tahmin yazıldı ve okundu.

**Sahte dünyayı gerçek veriye yeniden uydurmak** (`python -m tahmin.kalibre --kompakt denemeler.txt olaylar.txt`):
- Soft launch verisi gelince sahte dünya pt1 yerine sl1'e uydurulur, öğrenme eğrisi yeniden çizilir (`deney.dunya_kur('sl1')`).
- 100 bölümün zorluğu oyunculardan ölçülür; görülmemiş bölümlerde model v3 tahmini kullanılır.
- D3 ve D7 de hedefe katılır, iki ayar daha aranır: yenilik etkisinin bitmesi, ara süresinin bağlılıkla değişmesi.
- **Prova:** gerçeğini bildiğim 150 sahte sl1 kurulumuna uydurdum.
  - 16 ölçünün hepsi tuttu (kayıp 0,005). Örnek: 7. bölümü geçen %65,3 / %65,5, D1 %16,0 / %16,4.
  - Ama bazı ayarlar tek başına geri bulunamadı. Örneğin "takılınca geri gelmeme" −1,4 yerine −3,0 çıktı.
  - Aynı sonuçları veren farklı ayar birleşimleri var (tanımlanabilirlik, Ders 19). Bu yüzden kalibre edilmiş dünya "tek doğru dünya" değil, "veriyle uyumlu bir dünya" olarak okunur.
  - Kararlar ayarlara değil, öğrenme eğrisi gibi sonuçlara dayanmalı.

## 9. Sınırlar
- **Sahte dünyanın sayıları kendi varsayımlarına bağlı.** Kesin olan, modelin ve sınavın doğru çalıştığı (cevabı bilinen dünyada gerçeği buluyor). Gerçek sinyal gücü soft launch'ta ölçülecek; o zaman sahte dünya yeniden kalibre edilir.
- **pt1 arkadaş testi (web).** Mağazadan reklamla gelen oyuncu farklı olabilir.
- **eCPM varsayım:** geçiş 2,5 $, ödüllü 5 $. AdMob'un gerçek değerleri gelince değişir.
- **Uygulama içi satın alma yok.** Gelince gelir iki parçalı modellenir: "öder mi?" × "ne kadar?" (ZILN, Ders 16).

## Kaynaklar
- **TU/e 1BM110:**
  - Lecture 4: zaman serisinde rastgele bölme yok;
  - SL1–SL2: çapraz doğrulama, overfitting.
- **Han, Kamber, Pei:** model değerlendirme. **Eiben & Smith:** evrimsel arama (diferansiyel evrim).
- **Elo / Rasch (IRT):** oyuncu ve görev aynı ölçekte.
- **Periáñez vd. 2016:** mobil oyunlarda churn, sansür ve hayatta kalma. **Harrell:** C-index.
- **GameAnalytics mobil karşılaştırmaları 2025–2026:**
  - medyan D1 ~%22, D7 ~%4;
  - üst %25 D1 ~%30, D7 %6–7;
  - üst %10 D1 ~%40, D7 ~%12.
