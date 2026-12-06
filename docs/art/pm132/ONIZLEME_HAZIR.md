# PM_132 önizleme hazır: durum BİTMEDİ

**Önizleme:** https://zeydusht.github.io/reverse-solver-unity/p132/?lang=tr (ayrı klasör). `live/`, `magaza/` ve iOS'a dokunulmadı. Canlı doğrulama 4/4.

**Neden BİTMEDİ:** son tur (3) sonrası Codex 3 KRİTİK buldu. Tur sınırı doldu, düzeltilmedi (§6.2).
1. **Bomba dersi (11):** kör izleyici patlama karesini gördü, ama turuncu daireyi patlama olarak okumadı; kuralı yazıdan aldı.
2. **Değnek dersi (25):** kural doğru söylendi, ama sıkışan parçanın kurtulması karede görülmedi.
3. **Saat dersi (18):** 20 sn'lik uygulama yavaş çeken oyuncuya dar (5 kez "Tekrar dene"). Öbür 3 tarz 32–47 sn'de kazandı.

## İstenenler, ölçülen
| İstek | Sonuç |
|---|---|
| Derste tahta boyu asla değişmez | Dersli ↔ aynı bölüm `&ders=0`: 844'te 36, 664'te 9 koşu; kayma **0 pt**. Kör izleyici 6/6 derste aynı ölçtü |
| Çekiç bomba ve kilidi kıramaz (oyun kuralı) | 5 EditMode testi yeşil (962 geçti). 30. bölümde bomba ve kilit reddedildi, zincirin vurulan ucu kırıldı; kör izleyici kuralı tam söyledi |
| Booster dersleri bomboş kalmaz | Masa başı: dersten sonra çekiç 23, saat 10, değnek 16, makas 25 parça; hepsinde engel var |
| Oyuncu booster'ı kendisi kullanır | 6 makas, 13 çekiç, 18 saat, 25 değnek: 844 ve 664'te her tarzda var. Kör izleyici 5/5 "kendim kullandım" dedi |
| Mini canlandırma, engel olmasa geçerli hamleyi gösterir | Masa başı tablo yeşil (bomba, zincir, 1. bölüm, değnek). Zincir izleyicisi: "Zincir olmasa üst parça sağa çıkabilirdi" |
| Sandık tek dokunuş bekler | Önce: üste dokunuş açıyordu. Sonra: "Sandığa dokun!" bekliyor, düğmeler açılınca geliyor (`sandik_once_sonra.jpg`) |
| Masa başı kontrol build'den önce | 20/20 geçti, sonra build |
| En fazla 3 tur, hedef 3 saat | 3 tur. **3 sa 44 dk** (hedef aşıldı; tur 1'de test aracı hatası 17 dk) |

## Süre tablosu
| Aşama | Süre |
|---|---|
| Okuma, plan, Codex plan, kalibrasyon | 9 dk |
| Yapım | 38 dk |
| Masa başı kontrol | 7 dk |
| 3 build | 30 dk |
| Testler | ~13 dk |
| Tur 1 | 29 dk (17 dk boşa) |
| Tur 2 | 32 dk |
| Tur 3 | 22 dk |
| Tur düzeltmeleri | 24 dk |
| Kör izleyici | 2 dk |
| Codex (3 çağrı) | 7 dk |
| Yayın + doğrulama | 9 dk |
| Rapor | 16 dk |

Ayrıntı: `docs/qa/ekip/PM_132/sureler.md`.

## Açık kalanlar
- **KRİTİK:**
  - bomba patlamasının okunması;
  - değneğin faydasının görülmesi;
  - saat uygulamasının yavaş oyuncuya darlığı.
- **ÖNEMLİ:**
  - §7.5: saat dersinde donma anındaki eksik şerit ele alınmadı; 18'de 1/17 ve 1/45.
  - 13'te "çekiç bombayı kıramaz" söylenmedi (30'da söylendi).
  - Gösterme süreleri 23–25 sn.
  - Buz sayacı küçük.
  - 664'te iki küçük çakışma: Jigo kutusu ele 1–4 px, değnek kutusu karanlık rozette.

## Karar verdim (13 madde)
Liste `RAPOR.md`'de, ayrıntısı `docs/qa/ekip/PM_132/kararlar.md`'de. Öne çıkanlar:
- 664'te yer yoksa zincirin ilk sahnesi o adımda gösterilmiyor.
- Saat dersinde ders adımları süreden en çok 4,9 sn yiyor.
- Değnek dersi kilitli yeni tahtada.
- Bomba patlama karesi aynı build'den ayrıca kaydedildi.

## Belgeler
- `RAPOR.md`: masa başı tablo, çekiç testleri, tahta ölçüsü, sandık, kalibrasyon, süreler, ekip ne buldu, kör izleyici, Karar verdim, PM'e öneriler.
- `dersler.png`: pano. Her ders adımı soldan `magaza/` ve ders dışı hâl, sağda Toon Blast.
- `sandik_once_sonra.jpg`.
- Masa başı: `docs/qa/ekip/PM_132/masa.md`.
- Kalibrasyon: `docs/qa/ekip/PM_132/kalibrasyon/sonuc.md`.
- Codex: `docs/tartisma/PM_132_sonuc3.md`.

## Oynama linkleri (önizleme, gömülü içerik)
- 1: https://zeydusht.github.io/reverse-solver-unity/p132/?lang=tr&icerik=gomulu&lv=1
- 3 kilit: https://zeydusht.github.io/reverse-solver-unity/p132/?lang=tr&icerik=gomulu&lv=3
- 6 makas: https://zeydusht.github.io/reverse-solver-unity/p132/?lang=tr&icerik=gomulu&lv=6
- 7 zincir: https://zeydusht.github.io/reverse-solver-unity/p132/?lang=tr&icerik=gomulu&lv=7
- 11 bomba: https://zeydusht.github.io/reverse-solver-unity/p132/?lang=tr&icerik=gomulu&lv=11
- 13 çekiç: https://zeydusht.github.io/reverse-solver-unity/p132/?lang=tr&icerik=gomulu&lv=13
- 18 saat: https://zeydusht.github.io/reverse-solver-unity/p132/?lang=tr&icerik=gomulu&lv=18
- 21 duvar: https://zeydusht.github.io/reverse-solver-unity/p132/?lang=tr&icerik=gomulu&lv=21
- 25 değnek: https://zeydusht.github.io/reverse-solver-unity/p132/?lang=tr&icerik=gomulu&lv=25
- 30 çekiç kuralı: https://zeydusht.github.io/reverse-solver-unity/p132/?lang=tr&icerik=gomulu&lv=30

Yayın PM onayından sonra. Bu noktada durdum.
