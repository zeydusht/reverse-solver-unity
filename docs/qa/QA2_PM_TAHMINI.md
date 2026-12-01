# QA turu 2: PM'in video tahmini (Zeyd'in diktesinden ÖNCE yazıldı, 1 Aralık 22:20)

Amaç: Zeyd'in gözünü öğrenmek. Önce PM ne gördü, sonra Zeyd ne dedi, sonra fark.

Videolar: `ScreenRecording_12-01-2026_22-02-48_1.mov` (3:00) ve `_1_1.mov` (3:34). 1.0.0 (11), telefon İngilizce.

## Zeyd'in şikâyet edeceğini tahmin ettiklerim
- **T1. Sessiz mod ve ses (p1 0:12–0:27):** Ayarlar açıkken sessiz modu birkaç kez açıp kapattı. Oyun sesinin sessiz moda uymaması ya da müziğin Ayarlar'da kısılma biçimi.
- **T2. Kilit kartı yeniden çıkıyor (p1 2:27):** 5. bölümün başında kilit kartı yine geldi ("A locked piece can't move for 5 moves"). Kilit 3. bölümde öğretilmişti. Kartta 15 sn bekledi; kartın görseli (Kont) konuyla zayıf bağlı.
- **T3. Sandık ekranı uzun (p2 0:28–0:42):** Kazanınca sandığa dokunmak, altın sayılması, sonra düğmeler ~14 sn sürüyor. Bölüm 6'da kazanma ekranı farklı (Jigo zıplıyor). İki farklı kazanma ekranı.
- **T4. Boş tahta parlaması (p2 0:43):** "Level 6"ya basınca bitmiş, boş tahta (0 parça, 0:36) bir an görünüyor, sonra dalış başlıyor.
- **T5. Zincir dersi (p2 1:34–1:51):** Kart, sonra karanlık ekranda yalnız zincir aydınlık ve küçük bir yazı var, el ve ok yok. 18 sn ne yapacağını bekledi. Makas dersindeki dil (el, ok, halka) burada yok.
- **T6. 7. bölüm çok uzun ve takılınca çıkış (p2 1:52–2:39):**
  - Ders bölümü 41 parça, süresiz.
  - 24 parçada 15 sn takıldı, Durdur → Quit dedi.
  - Quit onay sormadan menüye attı; bölüm ilerlemesi gitti.
- **T7. Koleksiyon:**
  - Kaydırınca kartlar "4/100" hapının altına giriyor.
  - Kilitli kartların köşesindeki kırmızı üçgenler (zor bölüm işareti) ne anlama geldiği belli değil, ileriyi de açık ediyor.
  - 100. bölüm satırda tek başına kalıyor.
  - Ekranın çoğu boş, koyu kilitli kartlar.
- **T8. Profil:**
  - "0 min Total time" yanlış; birkaç bölüm oynandı.
  - İsim düzenlerken klavyenin üstünde ayrı bir giriş satırı açılıyor ve profil paneli kapanıyor (p1 1:15–1:21). Ham ve kopuk duruyor.
- **T9. Akıcılık:** "Kasıyor" hissi.

## Benim rahatsız olduğum, Zeyd'in belki fark etmediği
- **B1. Sürüm yazısı:** Ayarlar'ın altında `p23-2026-11-16j` yazıyor. Mağaza build'inde "1.0.0 (11)" olmalı. Apple da görür, eski ve test sürümü gibi duruyor.
- **B2. Profil istatistiği:** "Total time 0 min" (T8 ile aynı ama veri hatası olarak).
- **B3. Onaysız çıkış:** Quit onaysız (T6).
- **B4. Kare hızı ölçümüm (p2 0:15–0:28, parça kayarken 13 sn):**
  - Kayıt 60 Hz.
  - Hareket sırasında karelerin ~%94'ü yeni kare, yani oyun çoğu zaman 60 FPS çiziyor.
  - Ama 2–3 karelik (33–50 ms) donmalar var.
  - Yani "sabit 30" değil; düzenli aralıklarla tekleme. Bu, parmak sürüklemede "kasıyor" diye hissedilir.
  - Ölçüm iPhone ekran kaydıyla yapıldı, kayıt da yük bindirir. Kesin sonucu performans telemetrisi verecek (QA_TURU_2 madde 2).

## Benim iyi bulduklarım (Zeyd kötü bulabilir)
- **Makas dersi:** Karartma + el + ok + halka (PM_124) iyi çalışıyor.
- **Dil:** Bütün metinler İngilizce, karışma yok.
- **Koridor geçişi:** Bölüm 6→7 iki tablo arasında kayış ve dalış akıcı görünüyor.

## Zeyd'in diktesi
(Gelince buraya; sonra "tuttu / kaçırdım / fazla gördüm" tablosu.)
