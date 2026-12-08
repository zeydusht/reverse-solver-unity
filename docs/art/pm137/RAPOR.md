# PM_137 raporu (8 Aralık 2026)

**Durum:**
- §1–§4 yapıldı. p137 önizleme yayında, canlı doğrulama 4/4.
- Codex son turu 9 ÖNEMLİ, 1 KÜÇÜK buldu.
  - Kabul 3: geçişler ölçüldü ve raporlandı (son söz iPhone'da); tokmak raporlandı; tahta karşılaştırması tabloya eklendi.
  - Ret 6 ÖNEMLİ: kapsam dışı (PM_137 §0.4 ya da değişmeyen ekran) → PM'e sorular.
- PM_137 §4'e göre: yeni iOS build'i yok. `magaza/` ve `live/` değişmedi.

## Linkler
- **Önizleme:** https://zeydusht.github.io/reverse-solver-unity/p137/?lang=tr (build 12)
- **TestFlight 1.0.0 (13):** 8 Aralık 08:49'da **yalnız iç grup Ekip**'e yüklendi.
  - Koşu: 47994751149, başarılı.
  - İçerik: PM_136 build 5 + §1'deki deneme kaydı düzeltmesi.
  - External yok. App Store Connect'e dokunulmadı.
- **Mağaza:** değişmedi (PM_130 hâli).

## Önce / sonra (tek satır)
**1×, en uzun kare (PM_136 → PM_137):**
- kazan → menü 41 → 23 ms;
- çık → menü 47 → 18;
- kaybet → menü 50 → 20;
- ilk kazanma ekranı 123 → 18;
- ilk sandık ekranı 124 → 18;
- hızlı Koleksiyon dokunuşu 61 → 19 ms (son build);
- oturumun ilk menüsü 47–50 → 18–20.

Ölçütün üç yolunda kalan tek tük >20 ms karelerin çoğunda oyun kodu yok (başsız Chrome). Kodu olan tek kare: kaybet → menü 20,4 ms. Ayrıntı: `docs/perf/pm137/OLCUM.md`.

## Ne yapıldı
- **§1:**
  - Supabase uçtan uca kontrolü yapıldı. İkinci gizlenmede deneme kaydının son hâli tutuluyor.
  - TestFlight 13 yüklendi.
- **§2 geçişler:**
  - Menü bölüm sırasında saklı ve kurulu duruyor. Dönüşte yalnız ilerleme, yıldız ve kartlar güncelleniyor.
  - Oturumun ilk menüsü bölüm içinde, sessiz karelerde kuruluyor.
  - İlk kazanma ve sandık ekranının resimleri bölüm içinde ısınıyor.
  - Koleksiyon resimleri bölüm içinde geri yükleniyor.
  - **Bellek:** +1.5 MB (sınır 40).
  - StartLevel yeniden yazılmadı.
- **§3:**
  - **664'te "Durdur":** yazı ekranın 8 pt içinde. Kareler: alttan 4 px pay, kesik değil.
  - **Ders kutuları ve tahta çerçevesi:** kesişme iki boyda, 32 koşunun hepsinde 0.
    - 664'te tahtanın üstünde yalnız 63 pt yer var. Kutu önce HUD'a kadar inen boşluğa, sonra 16 pt yazıyla oraya sığmaya çalışıyor.
    - 1. bölümün "Selam ben Jigo" kutusunda dokunma eli kutunun içinde.
    - Sığmayan 2 satırlık kutular karartılmış sıraların üstünde (PM'e soru 1).
  - **Zincir dersi (7):** ilk sağa itişte takılan yer değnekteki parlak kırmızıyla yanıyor: #FF2E3C, kenar 1,7 kat kalın, 1,2 sn.
  - **"Parça" sayacı:** her an tahtadaki parça sayısı.
    - Zincirli çift 2 sayılır.
    - Kayarak çıkan parça, uçuşu bitene kadar sayılır.
    - Core'da her olaydan sonra bakan test var.
  - **"Harika!":** derslerde (7, 25) ve 1. bölüm rehberinde çıkış animasyonu bitince geliyor. Sıradaki adım ve serbest oyun övgüden sonra sayılıyor.
  - **Değnek kırmızısı:** daha parlak ve kalın; halka çizgisi 5,5 pt, parıltı 13.
  - **Zincir altındaki tokmak:** halkalar başka parçanın tokmağının üstünde %42 boy ve %30 opaklık (önce %55 / %45). Tokmağa daha uzaktan başlıyor. **Tek tur yetmedi** (aşağıda).

## Ekip ne buldu?
| madde | sonuç |
|---|---|
| Yeni oyuncu testi, son build (12): 1, 5, 7, 12, 25, 30 × düz + sabırsız; 7 ve 25 ayrıca hızlı fiske + yavaş çekme; 390×844 ve 390×664 | **32/32 kazandı.** Hata, erken geçen, yutulan dokunuş, yerleşim çakışması (kutu–çerçeve dahil), eksik harf, tempo KRİTİK: 0. Şerit rehbersiz hamlelerin hepsinde çıktı. Tahta kayması 0 pt. Metin aralığı en az 1,08 sn. Çıkış → "Harika!" ≥ 0 sn (hiç önce değil). Tablo: `docs/qa/ekip/PM_137/olcum_tum.md` |
| Kör izleyici 7 (3 tur) | **GEÇTİ.** Kırmızı: tur 1 "ince, tek kare" → tur 2–3 "**ilk bakışta fark ediliyor**". Sayaç: tur 2'de kayan çift sırasında 2 eksikti → düzeltildi, tur 3'te "**eşit olmayan kare yok**". "Harika!": "önce parça çıktı, sonra yazı geldi". Tokmak: "dikkatle bakınca". |
| Kör izleyici 25 (2 tur) | **GEÇTİ.** Tur 1 "yer değiştirir" (yarım) → tur 2 "değnek seçilen bölgedeki parçaların çıkıntılarını düzeltir". Kırmızı: "yakından bakmadan fark edilir". |
| Codex plan eleştirisi (10 madde) | `docs/tartisma/PM_137_plan.md` |
| Codex sonuç eleştirisi (10 madde) | 9 ÖNEMLİ, 1 KÜÇÜK. Kabul: 1 (geçişler, ölçüldü ve raporlandı), 4 (tokmak, raporlandı), 10 (tahta karşılaştırması tabloya eklendi; zaten 0). Ret: 6 ÖNEMLİ kapsam dışı (PM_137 §0.4 ya da değişmeyen ekran) → aşağıda PM'e sorular; KÜÇÜK madde ("Dokun!" tekrarı) de kapsam dışı. `docs/tartisma/PM_137_sonuc1.md` |
| EditMode testleri | 983 test: 981 geçti, 0 kaldı, 2 atlandı. |
| verify yerel / canlı p137 | Yerel 4/4. `--send` 7/7 (A6b, M5). Canlı p137 4/4: açılış 40/40, K1 12/12, PC FPS 59.9, kart. |
| Supabase uçtan uca | **2/3 deneme aynı.** Kazanılan ikisi olay olay aynı. sl_events 11/11, perf 2/2. Bırakmada web'de sayfa kapanırken son "gizlendi" deneme kaydına girmedi (yazma tarayıcıya bağlı; iPhone'da eşzamanlı). `docs/art/pm137/e2e_supabase.md` |
| Geçiş ölçümü, son build | build 5 ile aynı sınıf; Koleksiyon dokunuşu 40 → 19 ms. OLCUM "Son build kontrolü". |

## Zeyd'in telefonda bakacağı 3 madde
1. **Yeni bölüm kazanıp menüye dönüş** (TestFlight 13 ya da p137):
   - Ayarlar'da sürüm yazısına 5 kez dokun. Köşede FPS ve "en uzun kare" çıkar.
   - 3 kez hep yeni bölüm kazanıp menüye dön.
   - Takılma hissediyor musun? Üçüncü satırdaki sayı 20 ms'nin altında mı?
2. **Zincir 7:** https://zeydusht.github.io/reverse-solver-unity/p137/?lang=tr&icerik=gomulu&lv=7
   - İlk sağa itişte takılan yer kırmızı yanıyor mu?
   - "Parça" sayısı çift kayarken düşmüyor, çıkınca 2 azalıyor mu?
   - "Harika!" parça çıktıktan sonra mı geliyor?
3. **664 boyunda "Durdur":** p137'yi Safari'de, üst ve alt çubuklar görünürken aç, bir bölüme gir. Sağ alttaki duraklat düğmesinin altındaki "Durdur" yazısı tam görünüyor mu?

## PM'e sorular
1. **664'te ders kutusu tahtanın karartılmış sıralarının üstünde** (7'nin giriş kutusu, 25'in ilk yönergesi).
   - Tahtanın üstünde 63 pt var, 2 satırlık kutu sığmıyor. Çerçeve çizgisiyle kesişme 0, aydınlık parça, şerit ve el 0 px.
   - Kabul mü? Değilse: kutu tahtanın altına mı, ya da tek satırlık kısa metin mi?
2. **Zincir altındaki tokmak:** tek tur yetmedi, kör izleyici hâlâ "dikkatle bakınca" diyor.
   - Seçenekler: halkaları tokmağın üstünde tamamen gizlemek ya da tokmağa açık renk ince kenar.
   - Hangisi, yoksa böyle mi kalsın?
3. **"Harika!" çıkış bitince hemen geliyor** (0 sn).
   - ZEYDIN_GOZU §3'teki "sonuçtan sonra ≥ 1,0 sn yazısız" övgüye de uygulansın mı?
   - Uygulanırsa 7'nin gösterme süresi uzar: şimdi 14,7–16,1 sn (yavaş tarzda 19,9), sınır 15.
4. **Kazanma ekranı:** "Harika!" başlığı Parça/Süre kutularının üstüne biniyor, 664'te "Menü" düğmesi alt çubuğa yakın.
   - Kör izleyici ve Codex ikisini de yazdı. Ekran PM_137'de değişmedi. Ayrı görev mi?
5. **Değnek dersi (25) uzun:**
   - gösterme 24–29 sn (sınır 15);
   - yavaş oynayan oyuncuda bölüm 68–69 sn (sınır 60), diğer tarzlarda 41–44 sn.
   - PM_133 tasarımı. Kısaltılsın mı?
6. **Web'de deneme kaydı:** sayfa kapanırken son "gizlendi" anı deneme kaydına girmeyebiliyor (hamleler ve sonuç tam). iPhone'da beklenmiyor.
   - TestFlight 13 verisinde `v_moves` ile `moves` karşılaştırılsın mı? Sorgu `e2e_supabase.md`'de.
   - Web için gizlenme anında gönderim istenir mi?
7. **Geçişler:** WebGL'de kalan >20 ms karelerin çoğunda oyun kodu yok (başsız Chrome). İkisinde kod var: kaybet → menü 20,4 ms, sandık → menü 27,6 ms. Karar iPhone `perf` satırlarıyla mı?

## Codex
- Bu görevde 2 çağrı: plan 88 sn, sonuç 171 sn. Toplam 4 dk 19 sn.
- Kayıt: `docs/tartisma/codex_cagrilar.csv`.
