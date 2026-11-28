# PM_117A: gen1 önizlemesi

- Link: https://zeydusht.github.io/reverse-solver-unity/gen1/?set=gen1&c=gen1&lang=tr
- `Assets/_Game/Levels/gen1.json` (GEN01–06), yalnız `?set=gen1` ile; p23 oyunu gibi oynanıyor (sl100 yolu), rehberli 1. bölüm ve ipucu kapalı. Varsayılan set, p23 ve live/ değişmedi.
- Dosyadaki `solution` alanı metin olarak yazılmıştı (oyun dizi bekliyor); Unity kopyasında diziye çevrildi. Bu sıralama Python'un geometrik çözümü, GEN01'de bombaya yeniliyor; oyun onu yalnız derslerde kullanıyor, gen1'de etkisi yok.
- Kontrol (EditMode `Gen1Tests`): 6/6 `GreedySolver` çözüyor, 6/6 `SmartPlayer` (bomba önce) kazanıyor ve hamleleri oyunda kazanıyor. `note` alanı yok sayılıyor.
- Kohort: `c=gen1` → satırlar `gen1` (günlük: "cohort gen1"); `gen1` p23 akışında (`P21Line`), `ic` değil. Kayıp satırı başsız koşuda üretilemedi (saat ilk hamleyle başlıyor), gönderilen satırlardaki kohort gen1.
- Telefon 390×844 (2x): `menu.png`, `gen01–06.png`, `gen05_tahta.png` (kart kapanınca tahta) (her bölüm açıldı; ilk görülen engelde tanıtım kartı çıkıyor, örn. GEN03 kilit). Betik `Tools/pm117a_shots.js`.
- EditMode 869/0, verify yerel 4/4, canlı gen1 aşağıda.
- Not: booster'lar 6/13/18/25'te açılıyor, gen1'de yalnız 6. bölümde makas açık (sl100 kuralları).
