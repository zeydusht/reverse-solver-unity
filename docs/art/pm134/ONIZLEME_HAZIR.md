# PM_134 A: görsel seçenekler hazır, Zeyd seçecek

**Zeyd A mı B mi seçecek?** Bir de ana ekran: **düzen 1 mi, düzen 2 mi?**

- **Pano:** `docs/art/pm134/secenekler.png`. Her satırda solda referans, ortada A, sağda B.
  - Referans: Maze Out. Başarılar satırında ise bugünkü oyunun ekranı ("önce").
  - Satırlar: ana ekran düzen 1, ana ekran düzen 2, UI kiti, isim penceresi (klavye açık), Profil, Başarılar, Takımlar, Ayarlar.
- **Tek tek ekranlar (390×844 @2x):** `docs/art/pm134/maket/A_*.png`, `B_*.png`.
- **Yeni sanat (Codex):** `docs/art/pm134/sanat/`
  - 9 komik Jiggle avatarı: `avatarlar_pano.png`. 64 px'te okunuyor.
  - Takımlar "Yakında" resmi: `takimlar_yakinda.png`.
  - Takımlar sekme ikonu: `tab-teams-v2.png`. Çapraz iki flama, kalkan, karakter yok.
- Kod değişikliği yok, build yok, yayın yok. Dal: `pm134-a`.

## Seçenekler
- **A · Müze (bizim renkler):**
  - Koyu turkuaz panel, krem iç kart, altın başlık şeridi.
  - Lacivert alt çubuk, krem seçili sekme.
  - Sıcak, müze/şato hissi; bugünkü oyuna en yakın.
- **B · Aydınlık (parlak, az renk):**
  - Beyaz panel, parlak turkuaz başlık ve alt çubuk, beyaz seçili sekme.
  - Altın yalnız para ve ödülde.
  - Daha temiz; Maze Out netliğinde ama mavi-sarı değil.
- **İkisinde ortak:**
  - Aynı yerleşim ve malzeme: kalın koyu kontur, üstte parlama, alt yarı koyu, gölge. Basılı hâl gömük ve koyu.
  - Yeşil ana düğme, kırmızı kapat, tek font (Baloo 2 ExtraBold).
  - Üst bar isimsiz: avatar + altın hapı (+) + dişli. Can yok.
  - Alt çubukta 5 sekme: Tablolar · Başarılar · **Ev** · Takımlar · Jiggle'lar. Seçili sekme 1,4× geniş, yukarı taşan ve yazılı.
- **Ana ekran düzenleri:**
  - **Düzen 1:** koridor + büyük tablo, yanda Jigo.
  - **Düzen 2:** Jigo ve iki Jiggle tablonun önünde, ortada (Maze Out gibi karakter merkezli).
- **Kör izleyicinin tercihi (yalnız bilgi):** B1. Gerekçesi: açık çubukta ikonlar daha kolay ayrılıyor, düzen 1 daha sakin. A1'i de yakın buldu.

## Ekip ne buldu?
| Tur | Kim | Madde | Sonuç |
|---|---|---|---|
| Plan | Codex | 5 ÖNEMLİ: telefon boyu testi yok, başarı kartı hâlleri, ayarlarda açık/kapalı, başarılarda ≤ 2 vurgu, "iki düzen" | Hepsi KABUL: iki ana ekran düzeni, kartın hâlleri, açık/kapalı kareler, kör izleyici |
| Sonuç 1 | Codex | Takımlar ↔ Jiggle'lar ikonu benziyor | KABUL: karaktersiz yeni Takımlar ikonu |
| Sonuç 1 | Codex | Ödüller yer tutucu ama gerçek gibi | KABUL: başarılar bugünkü içerikle (ödülsüz); ödüllü kart yalnız kitte etiketli |
| Sonuç 1 | Codex | Kör izleyici kanıtı eksik | KABUL: 2 tur kör izleyici |
| Sonuç 1 | Codex | Klavye açık isim penceresi yok | KABUL: yeni maket, pencere klavyenin 68 pt üstünde |
| Sonuç 1 | Codex | "Başlanmadı" kartı görünmüyor | KABUL: ilk ekranda görünüyor |
| Sonuç 2 | Codex | Basılı düğme ayrışmıyor | KABUL: gömük, koyu, gölgesiz |
| Sonuç 2 | Codex | Başarılar referansı mağaza | KABUL: bugünkü Başarılar ekranı "önce" olarak |
| Sonuç 3 | Codex | Kitte yazı sekme örneğine biniyor | KABUL: düzeltildi |
| Sonuç 3 | Codex | Ölçüm özeti fazla iyimser | KABUL: dürüst sayım yazıldı |
| Sonuç 3 | Codex | **Jiggle'lar sekmesi yazısız anlaşılmıyor** | **RET (açık, ÖNEMLİ):** yazısız sekme PM B1 kararı → PM'e soru 1 |
| Kör 1 (2x) | yeni-oyuncu | "+" jetonu örtüyor; "Ev" yazısı ana çizgiye yakın; Jigo'nun fırçası kenarda | Üçü de düzeltildi |
| Kör 2 (1x) | yeni-oyuncu | Başarılarda biten/bitmeyen net, ayarlarda açık/kapalı net, garip harf yok | Geçti |
| Kör 2 (1x) | yeni-oyuncu | Sekmeler yalnız ikondan: Ev emin; galeri, kupa, kalkan doğru yönde tahmin; Jiggle'lar yanlış ("sosyal") | PM'e soru 1 |

- **Kör izleyicinin 4 cevabı (tur 2):**
  - Öğrendim: "Bölüm 8" en büyük, tek yeşil düğme; üstte profil, altın, ayarlar.
  - Şaşırdım: yazısız sekmeler. Tablolar ve Jiggle'lar ne açar, bilemedim.
  - Göremedim: 4 ile 5'i yazısız ayırmak zor.
  - Binme: "+" sıkışık (düzeltildi). Liste sonu alt çubukta kesik; kayan liste, beklenen.
- **Ayrıntı:**
  - Kör izleyici: `docs/qa/pm134/kor/KOR_IZLEYICI_TUR1.md`, `docs/qa/pm134/kor2/KOR_IZLEYICI_TUR2.md`.
  - Eleştiriler: `docs/tartisma/PM_134_plan.md`, `PM_134_sonuc1..3.md`.
- **Atlanan kontroller:** yeni oyuncu oynatıcısı, dokunma testi ve oyun içi yerleşim/font denetimi. Neden: bu aşamada kod ve build yok. Font, maketlerde tek font ve Türkçe harf satırıyla bakıldı; eksik glif yok.
- **Codex:** 6 çağrı, toplam ~27 dk. Plan 72 sn, sanat 661 sn, sonuç-1 146 sn, Takımlar ikonu 377 sn, sonuç-2 215 sn, sonuç-3 123 sn. `codex_cagrilar.csv` bu dalda işlenmedi; PM_133 oturumuyla çakışmasın diye birleştirmede eklenecek.
- **Süre:** ~1 sa 10 dk.
  - Okuma ve plan: 15 dk.
  - Maket ve 3 tur düzeltme: 40 dk.
  - Bekleme (Codex ve kör izleyici, işle paralel): 15 dk.

## PM'e sorular
1. **Yazısız sekmeler.** Kör izleyici Jiggle'lar sekmesini "sosyal" sandı, Tablolar'ı tahminle buldu. Hangisi?
   - (a) PM B1 gibi, yalnız seçili sekme yazılı (Maze Out).
   - (b) Seçili olmayanların altına küçük ad (11 pt).
   - (c) Jiggle'lar ikonunu yeniden çiz: tek Jiggle + raf. Takımlar ikonundan ayrışır.
2. **Başarı ödülü.** PM B6 kartı "ödül, al düğmesi" diyor, ama bugün başarıların ödülü yok. Ödül eklensin mi?
   - Bu bir ekonomi kararı.
   - Makette başarılar ödülsüz; ödüllü kart yalnız kitte gösterildi.
3. **"Bölümler" düğmesi.** Bölüm haritası düğmesi ana ekranda küçük kare olarak kaldı (Maze Out'ta yok). Kalsın mı?
4. **Sekme adı.** Bugün "Koleksiyon", PM "Tablolar" diyor. Makette "Tablolar" yazıyor. Onay?
5. **Başarı rozetleri.** Lacivert-altın daireler aynen kullanıldı (Zeyd "resimler karmaşık" demişti). B aşamasında kitin ışığıyla kare ikon olarak yeniden çizilsin mi?
6. **Bildirim.** Web'de bildirim izni sistemi yok, ayarlara anahtar eklenmedi (B7'ye uygun). Bilgi.
