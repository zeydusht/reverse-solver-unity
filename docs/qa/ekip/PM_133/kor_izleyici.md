# PM_133 kör izleyici (her bölüm ayrı ajan; yalnız 2x kareler + tek cümlelik amaç)

Tur 2 (build 2): 6, 7, 11, 13, 18, 25. Tur 3 (build 3): 1 ve 25 (düzeltmeden sonra yeniden).

| Bölüm | KURAL (izleyicinin cümlesi) | Sonuç | Önce göster, sonra anlat (8) | Zorunlu kullanım (9) |
|---|---|---|---|---|
| 6 makas | "Makası seçip parçaları tutan altın bağ halkasına dokununca bağ kesilir ve parça serbest kalır." | GEÇTİ | "k07, k08: yazılar olay bittikten sonra çıktı"; kesim ve çıkış sırasında yalnız "Harika!" | "Hayır, isteğe bırakıldı." |
| 7 zincir | "Zincirle bağlı iki parça birlikte hareket eder; biri engele takılırsa ikisi de çıkamaz, önce takılanın yolunu açmak gerekir." | GEÇTİ | "Ceza anında yeni yazı çıkmadı, yalnız kırmızı çizgi"; "Önce bunun yolunu aç" olaydan önce | – |
| 11 bomba | "Bombalı parçanın sayısı her hamlede 1 azalır ve 0 olunca bomba patlar; bu yüzden onu 0 olmadan tahtadan çıkarmalısın." | GEÇTİ (kural yazıdan) | "Çoğu yerde yazı olaydan sonra geliyor" | – |
| 13 çekiç | "Çekiç, yolunu kapatan parçayı kırar ama bombayı kıramaz." | GEÇTİ | "k09: önce çekici gördüm, sonra yazıyı okudum" | "Hayır" |
| 18 saat | "Saate dokununca süre birkaç saniye donar, o sürede parçaları rahatça çıkarabilirsin." | GEÇTİ | "Parça çıkarken yazı çıkmadı" | "Hayır, saat gerekmedi" |
| 25 değnek (tur 2) | "Değneğin ne yaptığını ya da neyi çözdüğünü görmedim." | **KALDI** | – | "Hayır" |
| 25 değnek (tur 3) | "Değneği seçip bir bölge belirleyip 'Değiştir!' ile onaylıyorsun, ama ne değiştirdiğini ve ne zaman işe yaradığını karelerden anlayamadım." | **KALDI** | "Değnek etki ederken yazı yoktu, sadece animasyon" | "Değnek gerekmedi" |
| 1 (tur 3) | "Parçayı boş tarafa kaydırırsan çıkar; çıkıntısı komşuya çarparsa takılır ve başka yöne kaydırman gerekir." | GEÇTİ | "Genelde önce yazı, sonra eylem"; çıkış karesinde yalnız "Harika!" | Serbest oyun: "k13'te yazı ve el yok, orada kendi başıma oynadığımı anladım" |

## 25 neden kaldı, ne yapıldı
- Kareler: değneğin "Değiştir!" dokunuşu (k05, 8,1 sn) ile sonraki adım (k06, 15,4 sn) arasında **kare yoktu**. Sonuç 7 sn sürmüştü (erime + 4 sn parıltı + 1,0 sn sessizlik). İzleyici erimeyi hiç görmedi.
- GIF'teki o 7 sn: değnek uçuyor, iki noktada parıltı var. Ama tahtanın şekli küçük ölçekte neredeyse aynı görünüyor. Düzleşen kenar kendini belli etmiyor.
- Düzeltme (build 3):
  - Ders sırasında düzleşen her kenar, parıltı süresince **altın çizgi** olarak yanıyor (makasın kestiği eklem de).
  - Test aracı her ders sonucunun 1,5. saniyesinde ayrı bir kare alıyor ("Bir şey oldu; baktım.").
- Tur 3:
  - İzleyici altın çizgiyi ve parıltıyı gördü (k06). Ama "hangi parçalar yer değiştirdi anlamadım" dedi.
  - Gösterilen parça için: "üstünde komşu yok, değnek olmadan da çıkardı".
  - Asıl eksik: parçanın **önce neden çıkamadığı** hiç gösterilmiyor. Yandaki çıkıntı onu kancalıyordu, ama oyuncu bunu görmeden değneğin ne yaptığını anlayamıyor.
  - Tur sınırı (3) doldu. Öneri PM'e soru olarak yazıldı: değnekten önce bir "dene, takılsın" adımı ya da 664'e sığan küçük bir önce/sonra.

## Öbür bulgular (kısa)
- **7, zincir:** "Disk girintiyi örtüyor" dedi (k01, k04, k13). Karede örten, diski değil **zincirin halkaları**: alt diskle üst disk arasındaki halka çizgisi komşunun çıkıntısının üstünden geçiyor. Disk parçanın güvenli alanında, kenara ~80 px (2x). §5.1'in kuralı rozetler için; halka çizgisi iki diski bağladığı için kenar geçmek zorunda. Not edildi, değiştirilmedi.
- **11, bomba:**
  - Patlamayı karede görmedi. Mini sahnenin karesi döngünün sonuna, patlama bitmiş ve parça yok olmuşken düştü: kutuda "Bölüm biter!" ve boşluk var ("aradaki boşluk garip").
  - Gerçek patlama ayrıca kaydedildi (`docs/art/pm133/bomba_patlama.gif`): 3 kırmızı çakma, parçalar, duman, sonra "Devam" kartı.
- **13, çekiç:** "Bombaya vur" ve hemen ardından "Çekiç bombayı kıramaz" ilk okumada şaşırttı. Ama kuralı doğru söyledi; ret adımı bilinçli (PM §3).
- **18, saat:**
  - Ders bitince süre 0:15'ten 0:21'e çıktı ("anlamadım"). Uygulamanın süresi ders adımlarından sonra yeniden kuruluyor (yavaş bot hesabı).
  - Saat ikonu uçarken süre sayısını 1 kare örtüyor (k04, k15).
- **Hepsinde:** kazanma ekranında Jigo'nun sözü yok (PM_133 kapsamı dışında; 25'te "25 tablo kurtuldu!" var).
- **1, tur 3:**
  - Yumuşak geçişin ilk desteğini ("Kalanları sen kurtar. Mesela **bunu** kaydır.", el + şerit) karede görmedi.
  - Bu destek oyuncunun ilk serbest hamlesine kadar duruyor. Düz iten oyuncu 1 sn içinde hamle yaptığı için kareye girmedi. Destek bir ders adımı olmadığından test aracı ona "yeni bir şey" karesi almıyor (`t133.soft` = 1, yani gösterildi).
  - "Takılma yalnız mini sahne ve yazıyla anlatıldı": kırmızı, sonuç karesinde (k06, k10) var.
