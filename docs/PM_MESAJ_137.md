# PM_MESAJ_137: PM_136 cevapları, önce internal TestFlight, sonra kalan takılmalar

**Dal:** `magaza-1.0`.

**PM kararı:**
- Chrome'daki WebGL ölçümü iPhone'daki gerçek uygulamayı temsil etmiyor. iPhone'da çalışan, bilgisayarda değil telefonda derlenmiş yerel bir program; çok daha hızlı olabilir.
- Büyük takılmalar zaten düzeldi (çıkış→menü 217→47 ms, sandık 365→124 ms).
- Kalan 1–2 karelik takılmaların gerçek boyunu ancak iPhone gösterir.
- **Sıra:** önce internal TestFlight, Zeyd telefonda ölçsün; aynı oturumda kalan takılmalar.

## 0. PM_136 sorularının cevapları
1. **Menüyü canlı tutmak:** Evet, bu görevde (§2).
2. **4× ölçütü kalkıyor.** Yeni ölçüt:
   - WebGL 1×: en sık yollarda 0 kare > 20 ms.
     - Yeni bölüm kazanıp menüye dönüş;
     - oturumun ilk menüsü;
     - çıkış/kaybet → menü.
   - **Son söz iPhone'un.** Hedef: geçişlerde 0 kare > 20 ms. Ölçen: TestFlight'taki `perf` satırları ve FPS göstergesi.
3. **Internal TestFlight:** Evet, hemen (§1). Zeyd bu oturumdaki mesajında izin veriyor.
4. **Codex'in kapsam dışı maddeleri:**
   - 664'teki "Durdur" yazısı ve ders kutusu: bu görevde (§3).
   - Zincir dersinin ilk itişi ve "Parça" sayacı: bu görevde (§3).
   - "Harika!" zamanı: bu görevde (§3).
   - Şerit soluk (2), yardımsız ikinci zincir (5), metin tekrarı (9), 1. bölümdeki el (10): şimdilik yok.
5. **Ölçüm aracının düzeltilmesi:** Teşekkürler. Eski "KALDI" sonuçları için ayrıca tur yok.

## 1. Önce: internal TestFlight 1.0.0 (13)
- **İçerik:** PM_136'nın build 5 hâli, değişiklik yok. Gömülü içerik okuyan iOS kodu dahil.
- **Önce Supabase'i dene:**
  - 022/023/024 PM tarafından **uygulandı** (8 Aralık 00:32).
  - PM_136 §4.4'teki uçtan uca kontrolü yap: test adıyla 1 gerçek deneme gönder, `excluded_players` kapsamında kalsın.
  - Kontrol: `attempt_logs` satırı geldi mi, `v_moves` ile `moves` eşleşiyor mu, `perf` satırı `sl_events`'e geldi mi?
  - Sorun varsa build'den önce düzelt.
- **Build:** Her zamanki iş akışıyla yükle. Yalnız iç grup "Ekip".
- **Yasak:**
  - External grup yok.
  - `magaza/` ve `live/` yok.
  - App Store Connect'e dokunma yok.
- **Yükleme bitince Zeyd'e kısa mesaj:**
  - "TestFlight 1.0.0 (13) yüklendi";
  - koşu numarası;
  - iPhone'da güncelleme için 10–30 dk işlenme notu.
- **Sonra durmadan §2'ye geç.**

## 2. Kalan takılmalar (p137 önizlemesi)
- **Menü canlı kalsın:**
  - Ana menü bölüm sırasında gizli ama kurulu dursun.
  - Dönüşte yalnız değişen parçalar güncellensin: bölüm numarası, tablo, ilerleme, hediye kutusu.
  - Bellek artışını ölç ve raporla. iPhone için sınır: +40 MB'tan fazlaysa söyle.
- **Oturumun ilk menüsü:** Aynı yöntemle bir kez kurulsun, sonra hep canlı kalsın.
- **Hızlı Koleksiyon dokunuşu:** Menüye gelir gelmez Koleksiyon'a basmak takılmasın (34–61 ms).
- **İlk kazanma ve sandık ekranı:** Oturumun ilk kazanma ekranı (123 ms) ve sandık ekranı (124 ms) için ısınma bölüm sırasında kesin bitmiş olsun.
- **Yeni bölüm kurulumu (27–30 ms, StartLevel'ı yeniden yazmak):**
  - Bu görevde **yapma**.
  - Önce iPhone'daki `perf` satırına bakacağız. iPhone'da 20 ms altındaysa gerek yok.
- **Kabul:** §0.2'deki WebGL 1× ölçütü. Önce/sonra tablosu: `docs/perf/pm137/OLCUM.md`.

## 3. Küçük düzeltmeler
- **390×664 yerleşimi:**
  - Alt çubuktaki "Durdur" yazısı kesilmesin.
  - Ders kutuları tahtanın çerçevesine binmesin (7 ve 25).
  - Kontrol: 664 ve 844 kareleri.
- **Zincir dersi (7):**
  - İlk sağa itiş takıldığında, takılan çıkıntı diğer takılmalardaki gibi **kırmızı** yansın.
  - **"Parça" sayacı her an tahtadaki parça sayısına eşit olmalı.** Zincirli iki parça birlikte çıkınca sayaç 2 azalır.
  - Bu kural bütün bölümlerde geçerli. Test ekle.
- **"Harika!" zamanı:** Parçanın çıkış animasyonu **bittikten sonra** gelsin; parça hâlâ hareket ederken değil. Zeyd'in kuralı: önce göster, sonra anlat.
- **Değnek ve zincir netliği (küçük):**
  - Değnekte takılma kırmızısı biraz daha kalın ve parlak olsun. Kör izleyici "yakından bakınca" demeden görmeli.
  - Zincirin altında kalan tokmak çizgisi biraz daha belirgin olsun.
  - Tek tur; olmazsa raporla.

## 4. Kontrol
- EditMode testleri;
- verify yerel ve canlı p137;
- yeni oyuncu testçisi: 1, 5, 7, 12, 25, 30 × düz ve sabırsız, 844 ve 664;
- kör izleyici: 7 ve 25;
- Codex sonuç eleştirisi.

**Kurallar:**
- KRİTİK/ÖNEMLİ kalırsa raporla. Kapsam dışı yeni bulgular "PM'e sorular"a yazılır.
- **Yeni build yok:** 1.0.0 (14) ve `magaza/` yayını Zeyd 13'ü telefonda test edip onay verince ayrı mesajla.

## 5. Teslim
**Rapor:** `docs/art/pm137/RAPOR.md`.

**Mesajın en altına kısa özet:**
- TestFlight 13 durumu.
- p137 linki: https://zeydusht.github.io/reverse-solver-unity/p137/?lang=tr
- Önce/sonra tek satır.
- Zeyd'in telefonda bakacağı 3 madde:
  - yeni bölüm kazanıp menüye dönüş;
  - zincir 7;
  - 664 boyunda Durdur yazısı.
