# PM_MESAJ_129: Kalite ekibi: eleştirmen (Codex/GPT) + yeni oyuncu testçisi + "Zeyd'in gözü" kontrol listesi

> **Gönderilmedi. Bu görev `docs/PM_MESAJ_130.md` içinde birleşti; onu uygula.**

**Ne zaman:** PM_128 bittikten sonra. **iOS build yok.** Oyun koduna dokunma (yalnız araç, belge ve ajan dosyaları).

## 0. Neden
Son turlarda aynı şey oluyor: Claude Code'un bütün testleri geçiyor, Zeyd telefonu eline alınca 2 dakikada temel bir eksik buluyor.
- **PM_127:**
  - Yol şeridi yalnız yavaş çekmede çıkıyordu; Zeyd hiç göremedi. Test yavaş çekmeyi ölçmüştü.
  - Bomba dersi bombayı öğretmiyordu; test "adımlar çalışıyor mu"ya bakmıştı.
  - Jigo her bölümde boş övgü söylüyordu.
- **Daha önce:**
  - Avatar çerçeveye oturmuyordu; iki kez kaçtı.
  - Zincir dersinde dev ok parçaları kapatıyordu.
  - Booster yazısı çubuğa biniyordu.

**Sorun işçi sayısı değil.** Kontroller piksel ölçüyor, **deneyimi** ölçmüyor. Ve işi yapan ile kontrol eden aynı göz. Bu görev, Zeyd'den önce işe başka gözlerin bakmasını kuruyor.

---

## 1. Roller

### 1.1 Yapımcı: Claude Code (sen)
Değişmiyor. İşi yapar, ekibi çalıştırır, eleştirilere tek tek cevap verir.

### 1.2 Eleştirmen: Codex (ChatGPT modeli)
Farklı model, farklı kör noktalar.
- **Çalıştırma:** `codex exec` ile, **salt okunur** (`--sandbox read-only`). Dosya değiştiremez, yalnız MD yazısı döndürür.
- **Sarmalayıcı:** `Tools/ekip/elestir.ps1 -Gorev PM_MESAJ_N -Tur plan|sonuc`
  - Çıktıyı `docs/tartisma/PM_N_plan.md` ya da `docs/tartisma/PM_N_sonucK.md` olarak kaydeder.
- **Plan eleştirisi (kod yazmadan önce):**
  - **Girdi:** PM dosyası, `docs/ZEYDIN_GOZU.md`, ilgili referans notları (`docs/referans/`), Claude Code'un kısa uygulama planı.
  - **Soru:** "İlk kez oynayan sıradan bir oyuncu burada neyi anlamaz, neyi görmez? Görevin amacına göre ne eksik? Hangi kabul kontrolü yanlış şeyi ölçüyor?"
  - **Çıktı:** En fazla 10 madde. Her biri `KRİTİK | ÖNEMLİ | KÜÇÜK` etiketli ve tek cümle gerekçeli.
- **Sonuç eleştirisi (yapımdan sonra):**
  - **Girdi:** Yeni oyuncu testinin kareleri ve GIF kareleri, ölçüm tabloları, PM dosyası, `ZEYDIN_GOZU.md`.
  - Görsel ekleme destekleniyorsa (`-i`) kareler doğrudan verilsin. Desteklenmiyorsa her kare için kısa betimleme ve ölçüm.
  - Aynı biçimde en fazla 10 madde.
- **Cevap kuralı:** Claude Code her maddeye aynı MD dosyasında cevap yazar: `KABUL (ne yapıldı)` ya da `RET (neden)`. Sessizce geçilen madde olmaz.
- **Kapsam dışı öneri:** Kapsamı ya da Zeyd'in bir kararını değiştiren öneri uygulanmaz. Raporda "PM'e sorular" başlığına taşınır.

### 1.3 Yeni oyuncu testçisi
İki parça.
- **a) Oynatıcı:** `Tools/ekip/yeni_oyuncu.js`, Playwright ile.
  - Yerel web build'i açar: 390×844, dokunmatik öykünme, iPhone kullanıcı ajanı.
  - Değişen her bölümü **4 tarzda** oynar:
    - **Hızlı fiske:** < 0,08 sn.
    - **Düz itiş:** ~0,15 sn, basılı tutmadan.
    - **Yavaş çekme.**
    - **Sabırsız:** açıklamalara hemen dokunur, rastgele yerlere basar.
  - Her tarz için GIF ve anahtar kareleri `docs/qa/ekip/PM_N/` klasörüne kaydeder.
- **b) Kör izleyici:** `.claude/agents/yeni-oyuncu.md` alt ajanı. Taze bağlamla çalışır; **PM dosyasını okumaz**.
  - Yalnız kareleri ve bölümün tek cümlelik amacını görür (ör. "bu bölüm bombayı öğretiyor").
  - Şunları yazar:
    1. Bu bölümde ne öğrendim, kendi cümlemle?
    2. Nerede ne yapacağımı bilemedim?
    3. Neyi fark etmedim ya da göremedim?
    4. Bir şey bir şeyin üstüne biniyor mu, taşıyor mu, kayıyor mu?
  - **Geçme ölçütü:** 1. cevabın engelin kuralını doğru söylemesi. Söyleyemiyorsa ders **kaldı**.

### 1.4 PM (claude.ai) ve Zeyd
Değişmiyor. PM öncelik ve kabul ölçütünü yazar, Zeyd son zevk kararını verir. Ekip, Zeyd'e gitmeden önce bariz eksikleri yakalamak için var.

---

## 2. Her görevde akış (CLAUDE.md'ye kural olarak ekle)
1. PM dosyasını oku, 10–20 satırlık uygulama planı yaz: `docs/tartisma/PM_N_plan.md`.
2. **Plan eleştirisi** (Codex) → maddelere cevap → planı güncelle.
3. Yapım + kendi testlerin (mevcut).
4. **Yeni oyuncu testi:** 4 tarz + kör izleyici.
5. **Sonuç eleştirisi** (Codex).
6. KRİTİK ve ÖNEMLİ maddeleri düzelt, 4–5'i tekrarla. **En fazla 2 tur.** Sonra kalanları rapora yaz, bitir.
7. **Rapor:** Yeni bölüm "Ekip ne buldu?". Her eleştiri maddesi ve sonucu tablo hâlinde, kör izleyicinin 4 cevabı, "PM'e sorular".

**Ne zaman atlanabilir:** Yalnız belge, veri sorgusu ya da tek satırlık düzeltme görevlerinde; o zaman raporda "ekip atlandı: neden" yaz.

---

## 3. `docs/ZEYDIN_GOZU.md`: tamamlandı tanımı
Bu dosyayı oluştur. Kaynaklar: `docs/qa/QA2_PM_TAHMINI.md` ("Zeyd'in gözü" dersleri), PM_122–128'deki Zeyd geri bildirimleri, `PROJE_DURUMU`. En azından şunlar olsun:
- **Telefon boyutu:**
  - Her ekran 390×844'te ve 3x'te **yakından** kontrol edilir: çerçeveye oturma, boşluk, taşma, üst üste binme, kesik yazı.
- **Doğal oynayış:**
  - Her etkileşim hızlı fiske, düz itiş, yavaş çekme ve sabırsız dokunuşla denenir.
  - Yalnız yavaş oynayınca görünen şey "yok" sayılır.
- **Öğretim:**
  - Okutarak değil, yaptırarak öğretilir.
  - İlk kez gören biri kuralı kendi cümlesiyle söyleyebilmeli.
  - Her engel bir kez de yardımsız uygulatılır.
  - Düğme yok; ekrana dokununca geçilir.
- **Işık ve dikkat:**
  - Yalnız ilgili şey aydınlık; ilgisiz yer, zemin, tahta dışı karanlık.
  - El, ok ve kutu önemli şeyi kapatmaz.
- **Metin:**
  - Kısa, doğal Türkçe.
  - Boş övgü yok, tekrar eden yazı yok. Bilgi veren cümle.
  - Gereksiz etiket yok ("No limit" gibi).
- **His:**
  - Ses görüntüyle eş zamanlı (≤ 0,1 sn) ve seviyesi dengeli.
  - Animasyonda ani kayma veya sıçrama yok.
  - Zeyd'in onayladığı süreler değişmez.
- **Zorluk:**
  - Süreyle değil mantıkla zor.
  - Her kilit, bomba, duvar ve zincir gerçekten önemli; süs engel yok.
- **Ekonomi:** Ödüller hesaplı (ör. 5000 altın fazla, ~500).
- **Kapsam:**
  - İstenmeyen şey değişmez.
  - Değişiklikler bayrakla geri alınabilir (`&x=0`).

Her yeni Zeyd geri bildirimi bu dosyaya bir satır olarak eklenir. PM de ekler.

---

## 4. Kurulum
1. **Codex'i kontrol et:**
   - `codex --version` ve `codex login status`.
   - Küçük bir deneme: `codex exec --sandbox read-only "Merhaba, tek satır cevap ver"`.
   - Çalışmazsa dur ve raporda tam hata metnini yaz. Zeyd'in ChatGPT girişi gerekebilir.
2. **Dosyaları oluştur:**
   - `Tools/ekip/elestir.ps1`
   - `Tools/ekip/yeni_oyuncu.js`
   - `.claude/agents/yeni-oyuncu.md`
   - `.claude/agents/elestirmen.md` (Codex'i çağıran ince ajan)
   - `docs/ekip/AKIS.md` (§2'nin kısa hali)
   - `docs/ZEYDIN_GOZU.md`
   - `docs/tartisma/` ve `docs/qa/ekip/` klasörleri
3. **CLAUDE.md'ye §2 kuralını ekle.**
   - CLAUDE.md'deki "Codex'e devret" kuralı Codex'in kendini çağırmasına yol açmıştı (Ekim). Eleştirmen çağrısında Codex'e CLAUDE.md'yi uygulamamasını açıkça söyle.
4. **Kotalar:**
   - Eleştirmen Codex'te (Zeyd'in ChatGPT planı) çalışır, Claude kotasını yemez.
   - Kör izleyiciye yalnız kareler ve kısa amaç gider, uzun bağlam gitmez.
   - Her görevde Codex çağrı sayısını ve süresini raporla.

---

## 5. Kalibrasyon: ekip gerçekten işe yarıyor mu?
Ekibi **PM_127'nin teslimine** geriye dönük uygula. Eski hali `magaza/` geçmişinden ya da PM_127 GIF ve karelerinden al.

Zeyd'in PM_127'de bulduğu 3 eksik:
1. Şerit düz itişte çıkmıyor.
2. Bomba dersi bombayı öğretmiyor.
3. Jigo her bölümde boş övgü söylüyor.

- **Hedef:** Ekip bu 3 eksikten **en az 2'sini** Zeyd'e sormadan bulmalı.
- **Bulamazsa:** Eleştirmen ve kör izleyici yönergelerini düzelt, en fazla 2 kez tekrar dene.
- **Sonuç:** Hangisini buldu, hangisini kaçırdı. Rapora yaz.

Sonra ekibi **PM_128'in teslimine** de uygula. Bulduğu KRİTİK ve ÖNEMLİ maddeleri düzelt; bu, PM_128'in ikinci turu sayılır.

---

## 6. Teslim
- **`docs/ekip/RAPOR_129.md`:**
  - Kurulum durumu.
  - Kalibrasyon tablosu (PM_127: 3 eksikten kaçını buldu).
  - PM_128 için bulunanlar ve düzeltilenler.
  - Codex çağrı ve süre özeti.
- **Kayıt:** `PROJE_DURUMU`'na tek satır. Commit + push.
- **Web:** PM_128 düzeltmesi yapıldıysa `magaza/` güncellensin; verify 4/4. `live/`'a yayın yok.
- **Özet:** Mesajının en altına kısa özet ve oynama linkleri.
