# PM_MESAJ_115: Dalışta kalan iki kusur: dönmenin ani durması + dipteki takılma (önizleme)

Önizleme. **Push yok, yayın yok.** `pm108-onizleme` dalında, PM_114'ün üstüne devam et.

## Bağlam
PM_114 raporundaki "Bulundu, düzeltilmedi" maddeleri. PM kararı: ikisi de düzeltilecek. Zeyd'in kuralı: "anlık kaçma, kayma olmasın". Her şey PM_114'teki gibi kalsın: U1, 1,60 sn, kenarların çizilmesi, sesler, çerçeve.

## 1. 0,27 sn: tablonun dönmesi tek karede duruyor
- **Sorun:** Uçuşun sonunda tablo kare başına ~1,2° dönüyor, ~0,7 pt yana kayıyor. Yaklaşma başladığı karede ikisi birden sıfıra iniyor. `sicrama.png`'de gri çizgi 12'den 0'a tek karede düşüyor.
- **İstenen:** Uçuşun **yolunu** ve **hızını** değiştirme. Yalnız dönmeyi ve yana kaymayı yumuşat:
  - Son ~0,10–0,12 sn içinde (6–7 kare) yumuşakça sıfıra insinler.
  - Bunu yaparken dönmenin ve kaymanın toplam miktarı korunsun. Kalan açı/kayma o birkaç kareye dağıtılsın; tablo yaklaşma başladığında yine tam karşıda olsun.
- Yolu geri dönen ya da yavaşlayan bir çözüm istemiyoruz (PM_114'te denenip geri alınan). Yalnız dönme ve kayma eğrisinin sonu yumuşasın.
- **Ölçüt:** Dönme ve kayma kare kare değişimi 0,27 sn civarında komşu karelerin 2 katını geçmesin.

## 2. Dip (0,72–0,85 sn): ekran kartı yüzünden 5 kare takılma
- **Sorun:** En yakın zoomda gerçek parçalar ekranın tamamını kaplıyor. Parça shader'ı ağır olduğu için 60 FPS'ten 30'a düşüyor. iPhone'da (3x) daha kötü olabilir.
- **İstenen:** Çözüm **yalnız dalış sırasında** geçerli olsun. Oyun içindeki parça çizimine dokunma.
- Bu süre boyunca tahta durağan; parçalar hareket etmiyor. Önerilen yol: çizgilerden tahtaya devirden sonra, parça görünümü gelene kadar (yaklaşık 0,67–1,42 sn) tahtayı **bir kez** bir görüntüye (render texture) çizip o görüntüyü göstermek. Ağır shader her kare çalışmaz.
  - Görüntü çözünürlüğü, dipteki en büyük boyutta bile keskin kalacak kadar olsun. Ama iPhone belleğini zorlamasın; sınırı raporda yaz.
  - Görüntüden gerçek parçalara geçiş **piksel piksel aynı** olsun. Renk çakması, keskinlik farkı ya da kayma olmasın. Geçişin olduğu karede piksel farkı sıfıra yakın olmalı.
- Daha iyi bir yol bulursan onu kullan, raporda gerekçesini yaz. Kural aynı: görüntü değişmesin, yalnız dalışı etkilesin.
- **Ölçüt:** Ekran kaydıyla ve kayıtsız, 2x yoğunlukta, 6'şar koşuda dipte 20 ms'yi aşan kare kalmasın ya da en az %80 azalsın.
  - Ayrıca iPhone'u taklit etmek için 3x yoğunlukta da 3 koşu yap ve sonucu yaz.

## Çıktılar: `docs/art/pm115/`
- **`once_sonra.mp4`:** PM_114 | PM_115. Panel başına 390×844, 60 fps, sesli.
- **`once_sonra_yarim.mp4`:** Yarım hızda, iki bölgeyle: 0,15–0,40 sn (dönme) ve 0,65–0,95 sn (dip).
- **`u1_son.mp4`:** Son hal tek başına.
- **`sicrama.png`:** PM_114'teki gibi, önce/sonra.
- **`RAPOR.md`:** Kısa. Uzun kare tablosu (2x ve 3x, önce/sonra), dönme düzeltmesi, devirde piksel farkı.

## Bitiş
- Push ve yayın yok. Mesajının en altına kısa özet yaz.
