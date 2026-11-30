# PM_MESAJ_116: Dalışın sonundaki ani solma: teşhis + iki seçenek (önizleme)

Önizleme. **Push yok, yayın yok.** `pm108-onizleme` dalında, PM_115'in üstüne devam et.

## Zeyd'in geri bildirimi (PM_114 videosu)
- Çizim artık çok iyi.
- **Sorun:** Geri çekilmenin son ~0,2 saniyesinde resmin renkleri bir anda soluyor. PM_114 raporunda "parça görünümü 1,42–1,59 sn" olarak geçen kısım bu.
- **Zeyd'in kuralı:**
  - Solmayacaksa: renkler sonuna kadar, oyun ekranında da, resmin kendi renkleriyle kalsın.
  - Solacaksa: geri çekilme boyunca (~0,85 sn) baştan sona yavaş yavaş solsun. Sonda tak diye olmasın.

## 1. Teşhis (önce bunu yap)
- **Ne değişiyor:** Oyun ekranındaki parçalar resme göre neden soluk? Hangi katman ya da shader ayarı bunu yapıyor (renk karışımı, açıklık, doygunluk düşürme, krem örtü, gölge…)?
- **Ne kadar:** Ortalama değişimi sayıyla yaz. Örnek: doygunluk %X düşüyor, parlaklık +Y.
- **Neden eklenmiş:** Hangi PM ya da Codex işinde eklendiğini bul. Bilerek mi yapılmış (örneğin rozetlerin, kilitlerin, kenarların okunması için)?
- **Uyarı:** Raporda bunu iki cümleyle açıkla. Tasarım gerekçesi bulamazsan "bulunamadı" yaz, tahmin etme.

## 2. İki seçenek (bayrakla)
### `&renk=canli`: solma yok
- Parçalar oyun içinde de resmin kendi renkleriyle çizilsin.
- Kabartma, kenar, gölge ve rozetler kalsın; yalnız renkleri soldurma kaldırılsın.
- Dalışın sonunda renk hiç değişmesin. Gelen tek şey parça görünümü (kabartma/gölge) olsun, o da yavaşça.
- **Okunurluk kontrolü:** Bu seçenek oyunun tamamını etkiliyor. Şu bölümlerde 390×844 ekran görüntüsü al, şimdiki | canlı yan yana:
  - 1, 7 (bomba), 14, 19, 39
  - kilitli, zincirli, duvarlı birer bölüm
- **Kontrol et:** Kilit sayısı, zincir, bomba sayısı, Jiggle'lar, parça kenarları ve seçili parça vurgusu canlı renklerin üstünde de net okunuyor mu? Sorunlu olanları raporda listele.
  - Gerekirse yalnız o öğeye küçük bir kontur ya da gölge ekle; renkleri yeniden soldurma.

### `&renk=yavas`: solma var ama yavaş
- Oyun içi görünüm şimdiki gibi kalsın.
- Dalışta solma **dipten** başlasın ve geri çekilme boyunca yumuşak bir eğriyle (başta ve sonda yavaş) **oyunun ilk karesinde** tamamlansın. Yaklaşık 0,85 sn.
- **Kabartma ve gölge:** Bunlar da aynı süreye yayılsın.
- **Ölçüt:** Hiçbir karede renk ya da parlaklık değişimi, komşu karelerin 2 katını geçmesin.

### Ortak kurallar
- U1, 1,60 sn, kenarların çizilmesi, PM_115 düzeltmeleri, sesler, çerçeve değişmesin.
- Oyunun ilk karesine geçişte piksel farkı sıfıra yakın olsun.

## Çıktılar: `docs/art/pm116/`
- **`renk_yan_yana.mp4`:** şimdiki | canlı | yavaş. Panel başına 390×844, 60 fps, sesli.
- **`renk_yan_yana_yarim.mp4`:** Yarım hızda, dip → oyunun başı bölgesi.
- **`oyun_ici_karsilastirma.png`:** Yukarıdaki bölümler, şimdiki | canlı.
- **`renk.png`:** Geri çekilme boyunca kare kare ortalama doygunluk ve parlaklık. Üç hal üst üste.
- **`RAPOR.md`:** Kısa:
  - teşhis
  - okunurluk sorunları ve düzeltmeleri
  - ölçütler

## Bitiş
- Push ve yayın yok. Mesajının en altına kısa özet yaz.
