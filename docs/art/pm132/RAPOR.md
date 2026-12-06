# PM_132 raporu: durum BİTMEDİ (3 KRİTİK açık, tur sınırı 3 doldu)

Önizleme: https://zeydusht.github.io/reverse-solver-unity/p132/?lang=tr (canlı doğrulama 4/4). `live/`, `magaza/` ve iOS'a dokunulmadı.
Pano: `dersler.png`. Her satırda soldan `magaza/`, ders dışı hâl (`&ders=0`), ders adımları ve uygulama, sağda Toon Blast.

## Ne yapıldı (§1–§5)
- **Tahta boyu (§1):** ders bölümü, dersi kapalı hâliyle aynı yerleşimi alıyor. Kutu, sahne ve el tahtanın boş yerine ya da HUD–tahta bandına yerleşiyor, tahta küçülmüyor.
- **Çekiç kuralı (§2, oyun kuralı):**
  - Çekiç bombalı ve kilitli parçayı kıramaz. Parça sallanır, kutu çıkar, çekiç seçili kalır, sayı düşmez.
  - Zincirde yalnız vurulan uç kırılır; öbür parça serbest kalır.
  - Geri sarma kırılan zinciri geri getirir.
- **Booster dersleri (§3):**
  - Çekiç, saat ve değnek için yeni tahtalar (L132C, L132S, L132G). Dersten sonra ≥ 8 parça ve ≥ 1 engel kalıyor.
  - "Şimdi sen kullan!" görevi var, yuva 2 sn nabız atıyor.
  - Oyuncu booster'ı uygulamada kendisi kullanıyor: 4 derste 4 tarzın hepsinde.
- **Mini sahneler (§4):**
  - Zincirde A serbest yönüne kayar, zincir gerilir, B geri döner; "dene" adımı aynı yönde.
  - Bomba, zincir, 1. bölüm ve değnekte gösterilen hamle, engel kaldırılmış tahtada da geçerli (masa başı tablo).
- **Sandık (§5):** üste dokunuş artık sandığı açmıyor. "Sandığa dokun!" bekliyor; dokununca kapak açılıyor, ödüller tek tek uçuyor, düğmeler sonra geliyor.

## Masa başı tablo (build'den önce, `docs/qa/ekip/PM_132/masa.md`)
- **Sonuç:** 20/20 satır geçti; KALDI varken build alınmadı.
- **Örnek satırlar:**
  - 13: çekiç bombayı reddediyor; kapatan kırılınca bomba çıkıyor. Dersten sonra 23 parça, engel var, 19 sıkışık.
  - 18: uygulamada iş 16 sn, kalan süre 15,1 sn. Saatsiz yetmiyor, saatle 25,1 sn oluyor.
  - 25: dersten sonra 16 parça, 7'lik kilit, 8 sıkışık. Uygulamada ikinci sıkışık bölge var.
- **Eksik:** tablo gösterme süresini modelle hesapladı (≤ 15 sn). Gerçek oynayışta gösterme süresi kilitte 25,3, zincirde 23,1, çekiçte 24,8 sn (Codex 7, açık).

## Çekiç kuralı testleri (`Pm132Tests`, EditMode, hepsi yeşil; toplam 962 geçti, 2 atlandı)
| Test | Ne korur |
|---|---|
| TheHammerCantBreakABomb | Bombalı parça kırılmaz, sayı düşmez, çekiç seçili kalır |
| TheHammerCantBreakALock | Kilidi açılmamış parça kırılmaz |
| OnAChainOnlyTheHitEndBreaksAndTheOtherIsPlain | Zincirde vurulan uç kırılır, öbürü sıradan parça olur |
| TheOldRuleBreaksAnyPieceWhole | Eski kural bayrağı (HammerOldRule) açıkken her parça ve bütün zincir kırılır |
| ARewindBringsTheBrokenChainBack | Geri sarma kırılan zinciri ve parçayı geri getirir |

Oyunda (tur 3):
- **13. bölüm:** bomba reddi 4 tarzda 1'er kez; kapatan kırıldı, bomba çıktı; uygulamada kendi çekiç kullanımı.
- **30. bölüm:** bomba ve kilit reddedildi (2); zincirin vurulan ucu kırıldı.
- **30. bölümün kör izleyicisi:** "Çekiç dokunulan parçayı kırar; bombayı ve kilitli parçayı kıramaz, zincirli parçanın bir ucunu kırarsa zincir kopar ve öbür parça serbest kalır."

## Tahta ölçüsü karşılaştırması (ders ↔ aynı bölüm `&ders=0`)
Test aracı her koşuda önce `&ders=0` tahtasını ölçer, sonra dersin her karesinde tahtayı karşılaştırır.

| Ekran | Koşu | Kayma |
|---|---|---|
| 390×844 | 36 (9 ders × 4 tarz) | 0 pt |
| 390×664 | 9 | 0 pt |

Tahta yerleri (x, y, hücre pt), ders ve ders dışında aynı:

| Bölüm | 844 | 664 |
|---|---|---|
| 1 | 78, 345,6, 78 | 78, 262,7, 78 |
| 3, 7, 11, 18, 25 | 39, 306,6, 78 | 39, 223,7, 78 |
| 6, 13 | 35, 302,6, 64 | 35, 219,7, 64 |
| 21 | 39, 267,6, 78 | 51, 199,7, 72 |

- **Kör izleyici:** 6/6 derste dersin ilk karesinde ve NORMAL'de aynı parça genişliğini ve üst kenarı ölçtü.
- **13 k13:** çekiç vuruşunun sarsıntısı (126 px, 615), geçici.

## Sandık önce/sonra (`sandik_once_sonra.jpg`)
| | Üste dokunuş | 3 sn bekleme | Sandığa dokunuş |
|---|---|---|---|
| Önce | Sandığı açtı, ödül hemen uçtu, düğmeler baştan vardı | Açık sandık | — |
| Sonra | Hiçbir şey açılmadı | "Sandığa dokun!" + "Dokun!", düğme yok | Kapak açıldı, ödüller uçtu, düğmeler geldi |

Kayıtlar: 10 ve 15 (öncesi ve sonrası), 20 (öncesi; sonrası koşuda test aracının 150 sn sınırı doldu, bölüm 20'nin kendi süresi).

## Kalibrasyon (§6.3, `docs/qa/ekip/PM_132/kalibrasyon/sonuc.md`)
- **Ölçüm:** `p131` karelerinde Zeyd'in bulduğu 4 sorun arandı.
  - Ekip: 2/4 tam + 2/4 kısmi (hedef ≥ 3/4 tutmadı).
  - Kör izleyici: 1 tam + 2 kısmi.
  - Eleştirmen: 2 tam + 1 kısmi.
- **Düzeltme:** yönergeler bir kez düzeltildi; soru tipi ölç / say / karşılaştır.
- **Kalan iki kör nokta** ("booster'dan sonra iş kalıyor mu", "booster gerekli mi") masa başı tabloyla kapatıldı (Karar verdim 5).
- **Son turda:** kör izleyici tahta ölçüsünü 6/6 karşılaştırdı. Değnekte "bu bölümde değneğe ihtiyaç yoktu" diyerek bir kör noktayı kendisi buldu.

## Süre tablosu (`docs/qa/ekip/PM_132/sureler.md`)
| Aşama | Süre |
|---|---|
| Okuma, plan, Codex plan eleştirisi, kalibrasyon (paralel) | 9 dk |
| Yapım (çekiç kuralı, ders tahtaları, saat, değnek, sandık) | 38 dk |
| Masa başı mantık kontrolü | 7 dk (yapım içinde) |
| EditMode testleri | 3 × 4–5 dk |
| Build 1 / 2 / 3 | 10 / 9 / 11 dk |
| Tur 1 (test aracı hatası yüzünden 17 dk boşa) | 29 dk |
| Tur 2 | 32 dk |
| Tur 3 (son tur) | 22 dk |
| Tur düzeltmeleri | 17 + 7 dk |
| Kör izleyici (son tur, 7 ajan paralel) | 2 dk |
| GIF (zincir + çekiç, son tur) | tur içinde; 13'ün GIF'i yeniden kodlandı (6,1 MB) |
| Codex (3 çağrı) | 427 sn ≈ 7 dk |
| Yayın + canlı doğrulama | 9 dk |
| Rapor | 16 dk |
| **Toplam** | **3 sa 44 dk (12:46–16:30), hedef 3 sa aşıldı** |

## Ekip ne buldu? (madde → sonuç)
| Tur | Madde | Önem | Sonuç |
|---|---|---|---|
| 1 | Test aracı: ders dışı ölçüm sekmesi ders sayfasını arka plana itti, bütün koşular takıldı | — | Araç düzeltildi (ölçüm önce, ayrı sayfada) |
| 1 | Çekiç dersi 4. adımda takılıyor | KRİTİK | Düzeltildi (seçim adımı reddi bekliyor) |
| 1 | Değnek dersinden sonra engel kalmıyor | KRİTİK | Düzeltildi: yeni tahta L132G (7'lik kilit), masa başı şartı zorunlu |
| 1 | Mini sahne aydınlık zincir parçalarının üstünde | KRİTİK | Düzeltildi: sıfır örtüşme araması |
| 2 | Saat dersi 664: yavaş okuyan ders adımlarında süreyi bitirdi | KRİTİK | Düzeltildi: ders adımları süreden en çok 4,9 sn yer |
| 2 | Zincir dersi 664: kutu aydınlık parçada | KRİTİK | Düzeltildi: yer yoksa sahne o adımda yok (Karar verdim 8) |
| 2 | Değnek açıklaması 664: kutu ve sahne çakışıyor | KRİTİK | Düzeltildi |
| 2 | Ok rozete, satır HUD'a, kutu sahneye 1–7 px | ÖNEMLİ | Düzeltildi |
| 3 | Bomba patlaması patlama olarak okunmuyor (Codex 1) | KRİTİK | **Açık** |
| 3 | Değnekte sıkışanın kurtulması görülmüyor (Codex 2) | KRİTİK | **Açık** |
| 3 | Saat uygulaması yavaş çekene dar: 5 tekrar (Codex 3) | KRİTİK | **Açık** |
| 3 | Şerit: 18'de fiske 1/17, yavaş 1/45 eksik (§7.5 yapılmadı) | ÖNEMLİ | **Açık** |
| 3 | 13'te "çekiç bombayı kıramaz" söylenmedi (30'da söylendi) | ÖNEMLİ | **Açık** |
| 3 | Gösterme süreleri 23–25 sn (masa başı ≤ 15 sn modeli tutmadı) | ÖNEMLİ | **Açık** |
| 3 | Buz sayacı küçük; saat efekti "+… sn" yazısını örtüyor | ÖNEMLİ | **Açık** |
| 3 | 664: Jigo kutusu ele 1–4 px; değnek kutusu karanlık rozette | ÖNEMLİ | **Açık** |
| 3 | 664'te 3 ve 21'in ilk dokunuşu "yutuldu" | — | Yanlış alarm: adım hemen ilerledi, oyunun günlüğünde satır yok; 844'te 0/36 |
| 3 | Tahta mağazadakinden farklı (Codex 6) | — | RET: ölçüt dersli ↔ dersi kapalı aynı bölüm; 7 ve 11'in tahtaları §3–4 ile yenilendi |
| 3 | "Şimdi sen kullan"da yuvada ışık yok (Codex 10) | — | RET: yuva 2 sn hafif nabız atıyor, kareler dokunuş anında; görünürlük kanıtlanmadı |

Codex cevapları: `docs/tartisma/PM_132_sonuc3.md`. Tur ayrıntısı: `docs/qa/ekip/PM_132/tur_bulgular.md`.

## Kör izleyicinin cevapları (son tur, `docs/qa/ekip/PM_132/kor_izleyici.md`)
**7/7 kural doğru.** Bomba klasörüne patlama karesi eklendi (§7).

| Bölüm | Ne öğrendim (KURAL) | Nerede bilemedim | Neyi göremedim | Üst üste binme |
|---|---|---|---|---|
| 6 makas | Takılı iki parçanın bağlantısını keser | "Şimdi sen kes!"te düğmede ok yok | Kesimden sonra hangi parçanın çıktığı | Kazanma paneli HUD rakamlarının üstünde |
| 7 zincir | Birlikte hareket ederler; biri takılırsa ikisi de kalır; önce takılanın yolunu aç | Önce itilen parçanın neden gitmediği (yazıdan anladı) | Serbest oyunda şerit | Kutu zincirli çifte neredeyse değiyor |
| 11 bomba | Sayı her hamlede 1 azalır, 0 olmadan çıkar, yoksa patlar | Alt kutuda bomba "Bölüm biter!"e dönüşünce şaşırdı | **Patlamayı patlama olarak görmedi** ("turuncu daire") | Alt kutu 7'li bombayı yarı örtüyor (karartılmış adım) |
| 13 çekiç | Bombanın önünü kapatanı kırarsın | "Bombaya vur." ile el bombada, sonra komşu kırılıyor | Ret yazısı (geçiş anı) | İki yazı geçişte üst üste |
| 18 saat | Saat süreyi birkaç saniye dondurur, bu sürede parça çıkar | Açılışta 2 kare okuma | Buz sayacı küçük | Saat simgesi "+… sn" yazısının üstünde |
| 25 değnek | Bölgedeki çıkıntıları düzleştirir, sıkışan kurtulur ("ama bunu görmedim") | "Şimdi sen kullan!"da düğmede ok yok | **Sıkışanın kurtulması** | "999" rozeti parıltı altında |
| 30 çekiç | Bombayı ve kilidi kıramaz, zincirde vurulan uç kırılır | — | Çekicin hangi parçaya indiği (uçuş kısa) | — |

## Karar verdim (`docs/qa/ekip/PM_132/kararlar.md`, 13 madde)
1. **Saat dersinin süresi:** bot hamlesi 1,6 sn sayıldı; süre = bot süresi × 0,8 (18. bölüm 20 sn).
2. **Ders adımları süreden en çok 4,9 sn yer**, çünkü derste kaybetme yok.
3. **Sandıkta düğmeler sandık açılınca gelir**, çünkü sandık tek dokunuşu bekliyor.
4. **FunSim zincirli parçaya çekiç vurmuyor**, çünkü önbellek anahtarı değişmiyor.
5. **Kalibrasyonun iki kör noktası masa başı tabloyla kapatıldı.**
6. **Değnek dersine yeni tahta (L132G):** aynı diziliş + 7'lik kilit.
7. **Karartılmış adımda sahne karanlıktaki rozetin üstünde durabilir**; aydınlık parçanın üstünde asla.
8. **664'te sahneyle kutuya temiz yer yoksa sahne o adımda gösterilmez.**
9. **Değnek sahnesi serbest kalan parçaları örtmez** ve kutuya yer bırakır.
10. **Tur 2'yi son tur biçiminde koştum.**
11. **Tur 3'ten sonra açık KRİTİK'leri düzeltmedim, durum BİTMEDİ**, çünkü tur sınırı 3.
12. **Bomba patlama karesini aynı build'den ayrıca kaydettim** (yeni tur değil).
13. **13'ün tur 2 GIF'ini sildim**, tur 3 GIF'ini 6,1 MB'a indirdim.

## PM'e sorular / öneriler (uygulanmadı)
- **Bomba:** minide bomba parçası kırmızı çakıp parçalara ayrılsın, ardından "Bölüm biter!" çıksın. Şimdiki turuncu daire patlama olarak okunmuyor.
- **Değnek uygulaması:**
  - Sıkışık olmayan bölgeye dokunuş "Burası sıkışık değil" desin.
  - Değnekten sonra kurtulan parça el ile bir kez çıkarılsın.
- **Saat uygulaması:** süre yavaş bota göre hesaplansın, ya da ilk "Tekrar dene"den sonra +10 sn verilsin.
- **§7.5 şerit:** saat dersinde donma anındaki eksik şerit bu görevde ele alınmadı.

## Codex
3 çağrı, toplam 427 sn:
- plan: 88 sn;
- kalibrasyon: 162 sn;
- sonuç: 177 sn.

Ayrıntı: `docs/tartisma/codex_cagrilar.csv`.
