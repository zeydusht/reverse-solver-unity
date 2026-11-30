# PM_120 raporu: gen2 önizlemesi + resmi hikâye ölçümü (28 Kasım)

**Link:** https://zeydusht.github.io/reverse-solver-unity/gen2/?set=gen2&c=gen2&lang=tr (doğrudan bölüm: `&lv=64` ya da `&lv=G2S064`)

## Oyun
- `Assets/_Game/Levels/gen2.json` = `docs/model/denemeler/gen2.json` (60 bölüm, dosya sırası). Yalnız `&set=gen2` açar; varsayılan set, `live/`, p23, gen1 değişmedi.
- p23 oyunu; rehber bölüm, ipucu, ders, güçlendirici tanıtımı yok. Güçlendiriciler açık, yeni gen2 kaydı 3'er tane ve eğitilmiş başlar.
- İlerleme ayrı: gen2 kaydı `gen2.` önekli anahtarlarda (ilerleme, altın, güçlendirici, sandık, gönderim kuyruğu). Oyuncu adı, cihaz kimliği ve ayarlar ortak. sl100 kaydı okunmaz/yazılmaz (test: `Gen2Tests.PrefixStoreKeepsTheSl100SaveApart`).
- HUD/Durdur menüsü bölüm numarasını `lv`'den gösterir (41–100). "Sonraki" setin sıradakine geçer; 100'den sonra final.
- Telemetri kohortu `gen2` (P21 hattı, `ic` değil). Yerel ve canlı denemede gönderilmeye çalışılan bütün satırlar `gen2` (supabase engelliydi, yazılmadı).
- Parser `note` alanını yok sayar.

## Kontrol (§2)
- 60/60 `GreedySolver` ile çözülebilir; 60/60 `solution` oyunun kurallarıyla baştan sona oynanınca kazanıyor (reddedilen hamle 0). Tutmayan yok.
- SmartPlayer G2S079 ve G2S099'da varsayılan bütçeyle "doğrulanamadı" der; 10 kat bütçeyle ikisini de kazanır.

## Resmi hikâye ölçümü (§4)
- `python Tools/hikaye_egrisi.py --set gen2` (41..100 / 60 bölüm). Çıktılar: `Logs/hikaye/steps_gen2.json`, `docs/analiz/hikaye_egrisi_gen2.csv` (+ `.html`), `docs/analiz/hikaye_kontrol_gen2.csv`. SET40 dosyalarına dokunulmadı.
- G2S079 ve G2S099'da yol 10 kat bütçeli SmartPlayer (steps_gen2.json `path`: `smart10x`); geri kalan 58'i varsayılan SmartPlayer yolu.
- Sonuç: K2 5 geçti / 55 kaldı; K4 59 / 1; K5_vekil 11 / 49; bomba_D 7 / 51 (2 uygulanmaz); K3 sayısal.
- Vekille karşılaştırma `docs/analiz/HIKAYE_GEN2_KARSILASTIRMA.md` (`python Tools/hikaye_gen2_karsilastir.py`): adım sayısı 60/60 aynı. 58 ölçümde fark > 1 (37 bölüm): ilk3 2, en uzun boğaz 32, boğaz sayısı 19, çığ 5. Boğaz farklarının çoğu tanımdan: vekilin `en_uzun_bogaz` 36/60 bölümde 0; vekilin kendi `_tum` sütunlarıyla ortalama fark +0,27 ve +0,13.

## Doğrulama
- EditMode 882 geçti / 0 kaldı (2 atlandı). PM_118'in `EachPlacementOffersOnceThenShowsPaysAndRewards` testi aynı gün ikinci koşuda kalıyordu (reklam sayaçlarını editörün gerçek kaydına yazıyordu, R4 günlük sınırı doluyordu); sayaçlar artık bellekte.
- `verify_build.js --local Builds/publish/br` 4/4, canlı `gen2/` 4/4.
- Telefon (390×844, 3x, gerçek GPU): 41, 50, 64, 79, 99 açıldı (`gen2_<lv>.png`, beşi bir arada `gen2_5bolum.png`): bombalar, kilitler, duvarlar, zincirler görünüyor; parça ve süre dosyayla aynı (41: 49 parça, 1:44). Canlı linkte 64 de açıldı (60 bölüm, kohort gen2).
- Doğrulanmadı: gerçek iPhone Safari; Durdur menüsündeki numara ekran görüntüsünde açılmadı (kod `Level.Number`).
- `--send` koşusu yapılmadı (önizleme; canlı tabloya satır yazılmadı).

## Dal
`gen2-onizleme`, `model-v3`'ten (PM_117A + PM_118 + PM_117 içinde; web'de reklam ağı yok, PM_118 web'de etkisiz). Push: yalnız gh-pages `gen2/`.
