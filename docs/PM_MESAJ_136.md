# PM_MESAJ_136: Akıcı geçişler + 133_EK2 + TestFlight internal (gece işi)

**Dal:** `magaza-1.0`.

**Zeyd (8 Aralık 00:26):**
- "Bu hâlini tamamlayalım, canlıya alalım."
- "Bölümü başlatıp ana menüye geri gelirken hafif kasma oluyor: 60 FPS'den 30'a takılıyor, sonra devam ediyor. O geçiş baştan sona kusursuz ve smooth olsun, FPS hep 60 olsun."
- "Önce internal TestFlight, ben test ederim. External'ı sonra onaylarım."

**Bu görevde YOK:**
- PM_134 B (yeni menü çizimleri hâlâ Codex'te; sonra ayrı görev).
- External TestFlight.
- App Store Connect'e dokunmak.

**`PM_MESAJ_133_EK2.md`:** Ayrı yapılmaz, §2'ye taşındı. Oradaki "p134 build'ine girer, sonra 134 B'ye geç" cümlesi geçersiz.

**Süre hedefi:** ≤ 4 saat. Zeyd sabah uyandığında §5'teki teslim hazır olsun.

## 1. Geçişler: her karede 60 FPS (en önemli iş)

### 1.1 Ölç (önce ölç, sonra düzelt)
**Akışlar** (hepsi ölçülür):
- (a) Ana menü → bölüm (Bölüm düğmesi);
- (b) bölüm kazan → kazanma ekranı → ana menü;
- (c) bölümden çık (onay) → ana menü;
- (d) kaybet → ana menü;
- (e) sandık bölümü → ödül anı → ana menü;
- (f) ders bölümü → ana menü;
- (g) alt çubukta sekme geçişleri ve açılır pencereler.

**Ölçüm penceresi:** Dokunuştan geçiş bittikten 1 sn sonrasına kadar her karenin süresi (ms).

**Nerede ölçülür:**
- Unity Profiler (Editor).
- WebGL'de Chrome, 390×844.
  - Normal hızda ve **CPU 4× yavaşlatılmış** (telefon benzeri).
  - Her akış 5 kez, **ilk açılış dahil** (ilk geçişteki gecikmeler önemli).

**Rapor:** `docs/perf/pm136/OLCUM_ONCE.md`. Her akış için:
- en uzun kare;
- 20 ms ve 33 ms üstü kare sayısı;
- en uzun karede ne çalıştığı (Profiler'dan).

### 1.2 Bak (olası sebepler)
Sebebi ölçüm söyler; tahminle düzeltme yapma.
- **PM_135'in deneme kaydı:** Bölüm biterken `attempt_logs` olaylarının paketlenmesi/JSON'a çevrilmesi ve gönderimi tam bu anda ana iş parçacığında olabilir. Ana şüpheli.
- **Diske yazma:** Bölüm sonunda `PlayerPrefs.Save` / kayıt dosyası (iOS'ta yavaş).
- **Ana menünün yeniden kurulması:** Instantiate, büyük Canvas/Layout yeniden hesaplama, resim çözme.
- **İlk kez kullanılanlar:** Shader derlemesi, TMP font atlası (Türkçe harfler), ses dosyası açma.
- **Bellek temizliği:** GC, `Resources.UnloadUnusedAssets`, `GC.Collect`.

### 1.3 Düzelt (ilkeler)
- **Ağır işi geçişten kaçır:** Geçiş animasyonu sürerken ağır iş yok. Kayıt, gönderim ve temizlik geçiş bittikten sonra boş karelere bölünür.
- **Telemetriyi kaybetme:** Geç gönderilse de sıra ve içerik aynı kalır. Arka plana geçiş ve kapanış kuyruğu bozulmaz (PM_135 testleri yeniden geçmeli).
- **Menüyü hazır tut:** Ana menü önceden hazır ya da canlı tutulur; her dönüşte sıfırdan kurulmaz.
- **İlk kez yükleneni ısıt:** Shader/font/ses ilk kullanılmadan önce, açılış yükleme ekranında ısıtılır.
- **Ayarları denetle:**
  - Artımlı GC açık mı?
  - `Application.targetFrameRate = 60` iOS'ta ve her sahnede gerçekten 60 mı?
  - Hiçbir yer 30'a düşürüyor mu?

### 1.4 Hedef (kabul ölçütü)
- **Geçişlerde:**
  - WebGL normal hızda 0 kare > 20 ms.
  - 4× yavaşlatmada 0 kare > 33 ms.
  - Her akış, ilk açılış dahil.
- **Oyun içinde ve menüde:** Aynı hedefler korunur, gerileme yok.
- **Son ölçüm:** `docs/perf/pm136/OLCUM_SONRA.md`. Önce/sonra tablosu ve neyin düzeltildiği.

### 1.5 iPhone'da Zeyd'in görebileceği ölçüm
- **Gizli FPS göstergesi:** Ayarlar'da sürüm yazısına **5 kez dokununca** köşede küçük bir FPS ve "en uzun kare (ms)" göstergesi açılıp kapansın. Web'deki `&fps=1` aynı göstergeyi kullanabilir.
- **`perf` olayı (sl_events):** Her geçişte gönderilir. İçeriği: akış adı, en uzun kare, 20 ms ve 33 ms üstü kare sayısı. Böylece TestFlight'tan gerçek iPhone verisi gelir.

## 2. PM_133_EK2'nin iki maddesi
Ayrıntı `docs/PM_MESAJ_133_EK2.md` §1–2'de. Test ve kör izleyici soruları aynı.

**Değnek (25):**
- Takılan çıkıntının kırmızısı 1 sn daha kalır.
- Değişen çıkıntılar 1 sn %115 büyüyüp geri iner.
- Kör izleyici sorar: "Parça neden takıldı?" ve "Değnek neyi değiştirdi?"

**Zincir (c):**
- Zincir üstte kalır.
- Zincirde olmayan bir parçanın çıkıntısının üstünden geçen kısımda halkalar incelir ya da yarı saydam olur; çıkıntının çizgisi görünür kalır.
- 7, 12 ve 30 için önce/sonra karesi.
- Kör izleyici 7'de sorar: "Zinciri gördün mü, hangi parçalar bağlı?"
- `&zinciralt=1` bayrağı kaldırılır.

**Kural:** Bir turda olmazsa raporla, tur ekleme.

## 3. Önizleme ve kontrol
- **Önizleme:** Her şey `p136/` önizlemesinde (gh-pages).
- **Kontroller:** Tümü geçmeli.
  - EditMode testleri;
  - verify yerel + canlı;
  - kalite ekibi son turu (Codex eleştirmen + yeni oyuncu testçisi, düz ve sabırsız);
  - bölümler 1, 7, 12, 25, 30 ve bir sandık bölümü; 390×844 ve 390×664.
- **Kör izleyici:** 7 ve 25.
- **KRİTİK/ÖNEMLİ kalırsa:** Yayın ve TestFlight yapılmaz. Ne kaldığını yaz, DUR.

## 4. Yayın: yalnız §3 temizse
**Zeyd bu oturumdaki mesajında izin veriyor:**
- `magaza/` yayını;
- gerekiyorsa `live/` içerik güncellemesi;
- internal TestFlight yüklemesi.

### 4.1 İçerik uyumu
- **Kaynak:** Bölümler çalışma zamanında `live/`'dan iniyor. TestFlight ve `magaza/`, `p136/?icerik=gomulu` ile **aynı bölümleri ve dersleri** göstermeli.
- **`live/` eskiyse:**
  - Önce eski sürümleri bozup bozmadığını kontrol et: TestFlight 1.0.0 (12) ve şimdiki `magaza/`.
  - Bozmuyorsa `live/`'ı güncelle.
  - Bozuyorsa güncelleme. Yeni build'i gömülü içerikle çalışacak şekilde ayarla. Raporda yaz.

### 4.2 `magaza/`
- **Yayın:** p136 ile aynı build. verify canlı 4/4.

### 4.3 TestFlight internal
- **Sürüm:** 1.0.0, yapı numarası bir artar (13).
- **Yükleme:** Her zamanki iş akışıyla TestFlight'a yüklenir. Koşu numarası ve Delivery kimliği raporda.
- **Dağıtım:**
  - Yalnız iç grup "Ekip".
  - External grup "Arkadaslar"a **ekleme yok** (Zeyd sonra onaylayacak).

### 4.4 Supabase
- **SQL'ler:**
  - 022/023/024'ü sen uygulama.
  - `attempt_logs` tablosu varsa (PM uygulamış olabilir): uçtan uca 1 gerçek deneme gönder. Test adıyla gönder, `excluded_players` kapsamında kalsın. `v_moves` ile `moves` eşleşmesine bak.
  - Tablo yoksa build yine yapılır. Raporun en başına "023 uygulanmadı, deneme kayıtları gitmiyor" yaz.
- **`log_moves_legacy`:** Açık kalır. Kapatma kararı 1 hafta gerçek veriden sonra.

## 5. Teslim (`docs/art/pm136/RAPOR.md`)
Mesajın en altında kısa özet. İçinde şunlar olsun:
- **Bağlantılar:** `p136/` ve `magaza/` bağlantıları, tıklanabilir.
- **TestFlight:** sürüm ve yapı numarası; "iPhone'da TestFlight uygulamasından güncelle" notu.
- **Geçiş ölçümü:** önce/sonra tek satır (en uzun kare, ms).
- **Değnek ve zincir:** sonuç ve kör izleyici cevabı.
- **Zeyd'in sabah iPhone'da deneyeceği 5 madde:**
  - Geçişler;
  - FPS göstergesi nasıl açılır;
  - değnek 25;
  - zincir 7;
  - bir sandık bölümü.
- **Düşük Güç Modu notu:** iPhone'da Düşük Güç Modu açıkken iOS oyunu 30 FPS'e kilitler. Test ederken kapalı olmalı.
