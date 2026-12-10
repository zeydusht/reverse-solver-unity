# PM_140 kör izleyiciler

Her ders için ayrı bir yeni-oyuncu ajanı izledi. Ajan yalnız 2x kareleri, dokunma kaydını (`KARELER.md`) ve tek cümlelik amacı gördü; PM dosyasını görmedi. Amaç: "Bu bölüm yeni bir engel (ya da araç) tanıtıyor; tahtadaki bütün parçaları çıkar."

| Ders | Koşu | Sonuç | Kendi cümlesiyle kural |
|---|---|---|---|
| 3 (kilit) | 844 düz | GEÇTİ | "Kilitli parçanın üstündeki sayı başka parçalar çıktıkça azalır ve 0 olunca kilit açılır." |
| 7 (zincir) | 844 düz | GEÇTİ | "Zincirle bağlı iki parça birlikte hareket eder; bir ucu takılırsa ikisi de kalır." |
| 11 (bomba) | 844 düz, build I | GEÇTİ | "Bombalı parçanın sayısı her hamlede 1 azalır; 0 olmadan çıkarmazsan patlar." Not: mini sahne 7'li bombayı kesiyor → düzeltildi. |
| 11 (bomba) | 844 düz, build J | GEÇTİ | "Bombalı parçanın sayısı her hamlede 1 azalır; 0 olmadan o parçayı tahtadan çıkarmalısın." Not: kart 7'li bombanın hücresinin alt kenarına biniyor → sahne bütün hücreyi koruyor (build K, kare `son11_844/11/ozet/k02`). |
| 21 (duvar) | 844 düz | GEÇTİ | "Duvarlı kenardan parça çıkamaz, duvarsız yöne itince çıkar." Parça duvarda duruyor (k03–k04). |
| 21 (duvar) | 664 düz | GEÇTİ | Aynı. Şerit duvarda bitiyor; çıkış şeridi ekranın kenarına kadar (önceki tasarım). |
| 25 (değnek) | 844 düz, 1. tur | KALDI | "Tam etkisini göremedim" (el altın kenarları kapatıyordu) → el kenarlar görünene kadar bekliyor. |
| 25 (değnek) | 844 düz, 2. tur | KALDI | "Değnek parçaları toplu çıkarır" → değnekten sonraki yazı ne olduğunu söylüyor. "Şimdi çıktı!" kutu köşesine biniyordu → övgünün yeri her karede seçiliyor. |
| 25 (değnek) | 844 düz, 3. tur | GEÇTİ | "Değneği seçip bir bölgeye dokununca o bölgedeki parçaların çıkıntıları düzleşir, takılan parçalar kayabilir." |

## 25, son turun 4 cevabı
1. **Öğrendiği:** değnek seçilen bölgedeki çıkıntıları düzeltiyor. Öncesi kırmızı takılma (k03–k05), sonrası düz kenar ve parçanın çıkışı (k08–k10).
2. **Bilemediği:** k06'da el sağ ortadaki parçayı gösteriyor, yıldızlar üst sırada çıkıyor. Değnek dörtte birlik bir bölge seçiyor; el o bölgenin içine basıyor.
3. **Göremediği:** altın parıltı kısa, tek karede.
4. **Üst üste binen:** yok. "Şimdi çıktı!" boş hücrenin üstünde; "okunuyor ama sıkışık".
