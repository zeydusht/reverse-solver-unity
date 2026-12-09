# PM_MESAJ_138: iPhone verisine göre son takılmalar + PM_137 soruları → TestFlight 14 (internal)

**Dal:** `magaza-1.0`.

## 0. iPhone verisi (TestFlight 13, iPhone14,2, 8 Aralık 12:56–13:00, Düşük Güç kapalı, `perf` satırları)
- **Genel:** fps_avg 57.6–60.
- **Çık → menü (`c_cik_menu`):** en uzun kare 19–20 ms. **Zeyd'in asıl şikâyeti iPhone'da çözülmüş.**
- **Kalan takılmalar** (TestFlight 13 = PM_136 build 5; PM_137'nin düzeltmeleri içinde değil):

| akış | en uzun kare | sebep (`top`) |
|---|---|---|
| `a_menu_bolum` (menü → bölüm) | **42–64 ms**, her girişte 1–2 kare | `dive.build/level.start 42`, `level.layout 32`, `prefs.set ×5` |
| `b_kazan_sonraki` (kazan → sonraki bölüm) | 30–44 ms, 2 kare | aynı sınıf (bölüm kurulumu) |
| `b_kazanma` oturumun ilki | 164 ms | `win.show 155`. PM_137'de ısınmayla düzeldi (WebGL 123 → 18); iPhone'da 14'te doğrulanacak. |
| `g_sekme` / `g_pencere` ilk açılış | 41–47 ms | `image.decode`. PM_137'de bölüm içinde yükleme var; 14'te doğrulanacak. |

- **Kayıt sistemi iPhone'da çalışıyor:**
  - 13 deneme gitti.
  - `v_moves` legacy `moves`'tan daha tam: ders bölümlerinde `tut` ve rehberli `exit` olaylarını legacy hiç yazmıyor; 5 satır fark buradan.
  - Web'deki "son gizlendi" açığı iPhone'da yok. **Web için ek iş yok.**

## 1. Bölüme giriş ve sonraki bölüme geçiş: 0 kare > 20 ms (iPhone hedefi)
Bu sefer **StartLevel'a dokunuluyor** (PM_137'de ertelenmişti, iPhone verisi gerekli olduğunu gösterdi).

- **Hazırlık animasyon sırasında yapılsın:**
  - Bölümün tahta düzeni (`level.layout` ~32 ms) dalış animasyonu (`dive`) başlamadan önce ya da sırasında birkaç kareye bölünerek hazırlansın.
  - Örnek: menüde Bölüm düğmesi görünürken, sıradaki bölüm arka planda, karelere yayılarak.
  - Kazan → sonraki: kazanma ekranı açıkken.
- **`prefs.set ×5`:** Geçişte diske yazma yok. Yazmalar birleştirilip geçiş bittikten sonra boş bir karede tek seferde yapılsın.
  - PM_136'daki "telemetri sırası ve içeriği korunur" kuralı aynen geçerli.
  - Kapanma ve arka plana geçişte kayıp yok (PM_135 testleri yeniden geçer).
- **Ölç:**
  - WebGL 1×'te `a_menu_bolum` ve `b_kazan_sonraki` için önce/sonra.
  - Profiler'da `level.start` kaç ms'ye indi.
  - **Hedef:**
    - WebGL 1× en uzun kare ≤ 20 ms;
    - Profiler'da tek karede bölüm kurulumu ≤ 8 ms.
  - Son söz yine iPhone (TestFlight 14 `perf` satırları).
- **Tasarım değişmez:** Dalış animasyonu, süreler, sesler aynı. Oyuncu farkı yalnız akıcılıkta görmeli.

## 2. PM_137 sorularının cevapları (PM kararları)
1. **664'te ders kutusu (7 giriş, 25 ilk yönerge):** Tahtanın üstünde yer yoksa **kısa tek satırlık metin**. Kutu karartılmış sıraların üstüne binmesin. 844'te metin aynen kalır.
2. **Zincir altındaki tokmak:** Halkalar, zincirde olmayan bir parçanın tokmağının üstünden geçerken **tamamen gizlensin** (opaklık 0). Zincir tokmağın "arkasından geçiyor" gibi okunsun, tokmak tam görünsün. Kör izleyici 7'de tekrar.
3. **"Harika!" zamanı:** Çıkış animasyonu bittikten **0,3 sn sonra**. ≥ 1,0 sn yazısız kuralı yalnız açıklama metinlerinde geçerli, övgüde değil. 7'nin gösterme süresi ≤ 15 sn kalmalı.
4. **Kazanma ekranı:** Bu görevde düzelt.
   - "Harika!" başlığı Parça/Süre kutularına binmesin.
   - 664'te "Menü" düğmesi alt çubuğa en az 16 pt uzak dursun.
   - 844 ve 664 kareleri.
5. **Değnek dersi (25):**
   - **Hedefler:** gösterme ≤ 15 sn, yavaş oyuncuda bölüm ≤ 60 sn.
   - **Nasıl:** Metin adımlarını birleştir ya da kısalt; bekleme sürelerini kıs.
   - **Değişmeyecek:** Dersin öğrettiği şey ("değnek seçilen bölgedeki parçaların çıkıntılarını düzeltir"). Kör izleyici 25'te bunu yine söylemeli.
6. **Web gizlenme gönderimi:** Gerek yok (iPhone tam).
7. **Geçişler:** Karar iPhone `perf` satırlarıyla. Bu görevin §1'i bunun için.

## 3. Kontrol
**Kontroller:**
- EditMode testleri;
- verify yerel ve canlı p138;
- yeni oyuncu testçisi: 1, 5, 7, 12, 25, 30 × düz ve sabırsız, 844 ve 664;
- kör izleyici: 7 (tokmak, "Harika!") ve 25 (ders ne öğretiyor);
- Codex sonuç eleştirisi.

**Kural:** KRİTİK/ÖNEMLİ kalırsa **TestFlight yok**; raporla ve DUR.

## 4. Temizse: TestFlight 1.0.0 (14), yalnız iç grup "Ekip"
- **İçerik:** PM_137 + PM_138.
- **Yasaklar:** External grup yok, `magaza/` ve `live/` yok, App Store Connect'e dokunma yok.
- **Yükleme bitince Zeyd'e:** "TestFlight 14 yüklendi", koşu numarası, 10–30 dk işlenme notu.

## 5. Teslim
**Rapor:** `docs/art/pm138/RAPOR.md`.

**Mesajın en altına kısa özet:**
- p138 linki: https://zeydusht.github.io/reverse-solver-unity/p138/?lang=tr
- TestFlight 14 durumu.
- Önce/sonra: `a_menu_bolum` ve `b_kazan_sonraki` en uzun kare.
- Zeyd'in telefonda bakacağı 3 madde:
  - menüden bölüme giriş, 3 kez;
  - kazanıp "Devam" ile sonraki bölüme geçiş;
  - zincir 7'de tokmak.
