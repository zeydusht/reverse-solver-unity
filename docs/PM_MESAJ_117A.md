# PM_MESAJ_117A: Model v3'ün 6 deneme bölümünü oynanabilir yap (yalnız önizleme)

**Kısa iş.** PM_117'nin geri kalanı (C# bot, editör penceresi) sonra.

## Ne var
- Dosya: `docs/model/denemeler/gen1.json`. Oyunun bölüm biçiminde 6 bölüm: GEN01–GEN06.
- Model v3'ün ödül-ceza üreticisi yaptı. Hedef: ilk denemede kazanma %40.
- Bot tahminleri: %38–44.
- Ayrıntı: `docs/model/EGITIM_GUNLUGU.md` §6, resim `docs/model/denemeler.png`.

## Yapılacak
1. `gen1.json`'ı `Assets/_Game/Levels/gen1.json` olarak ekle.
   - Yalnız `&set=gen1` ile açılsın.
   - Varsayılan set (sl100), `live/` ve p23 değişmesin.
   - Mevcut set yükleme yolunu kullan (`&set=redesign` nasıl çalışıyorsa).
2. **Kontrol:** her bölüm `GreedySolver` ile çözülebilir olmalı. En az bir oyunda kazanılabilir olmalı (bomba önce stratejisi; Python'da kontrol edildi).
   - Parser bilinmeyen alanları (`note`) yok saymalı.
   - Resim alanı taban bölümden geliyor. Hata verirse düz renk kullan.
3. Bölüm sonunda kazandı / kaybetti kaydı normal telemetriye `c=gen1` ile gitsin. Zeyd'in oyunu "ic" sayılmasın, `gen1` kohortu olsun.
4. **Web build:** GitHub Pages'te ayrı bir önizleme klasörüne koy: `gen1/`.
   - p23'e, live/'a ve ana sayfaya dokunma.
   - Bu klasöre yayın için Zeyd onay verdi.
   - Link: `https://zeydusht.github.io/reverse-solver-unity/gen1/?set=gen1&c=gen1&lang=tr`
5. Telefonda (390×844) 6 bölümün açıldığını ekran görüntüsüyle doğrula.

## Bitiş
- Mesajının en altında çok kısa özet ve oynama linki olsun.
