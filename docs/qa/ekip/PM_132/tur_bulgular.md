# PM_132 tur bulguları (madde → sonuç)

## Tur 1 (build 1, 390×844, düz + sabırsız, 9 ders)

İlk deneme 18/18 takıldı: test aracının `&ders=0` kıyas sekmesi ders sayfasını arka plana itiyordu (oyunun hatası değil). Kıyas ders sayfası açılmadan önce yapılacak şekilde düzeltildi, tur yeniden koşuldu.

| Madde | Önem | Sonuç |
|---|---|---|
| Çekiç dersi (13) adım 2'de takılıyor: çekiç seçilince eski akış hedefi (kapatanı) hemen gösterdi; kapatan "Bombaya vur"dan önce kırıldı, 4. adımda el bayat hedefe bakıyordu | KRİTİK | Düzeltildi: çekiç seçilince doğrudan "Bombaya vur." adımına geçiliyor; bomba adımında yalnız bomba, hedef adımında yalnız yeni hedef kabul ediliyor. Tur 2: 4 tarzda kazandı, çekiç reddi 1, kendi çekiç kullanımı var |
| Değnek dersi (25): dersten sonra tahtada engel yok (masa başı "not") | KRİTİK (§3 genel ilke) | Düzeltildi: yeni tahta L132G (aynı diziliş + kilit 7). Masa başı satırı zorunlu yapıldı, geçti: 16 parça, engel var, 8 sıkışık |
| Zincir dersi (7) ilk adım: mini sahne zincirli iki parçadan birinin üstünde | KRİTİK | Düzeltildi: tahtadaki sahne aydınlık şeyleri hiç örtmeyen en büyük yere oturuyor (gerekirse küçülüyor) |
| Değnek açıklama sahnesi serbest kalan aydınlık parçaların üstünde | ÖNEMLİ | Düzeltildi (tur 2 ile birlikte, aşağıda) |
| Turuncu çerçeve bazı karelerde neredeyse görünmüyor (nabız %10'a iniyordu) | ÖNEMLİ | Düzeltildi: nabız %50–100, çizgi 4 px |
| Saat dersi "SAATİ seç!" adımında süre duruyor (§3.2 "ders duruşu kapalı") | ÖNEMLİ | Düzeltildi: seçim adımında da süre akıyor |
| Tahta kayması (`&ders=0` ile) | — | 18/18 koşuda 0 pt |
| Kendi booster kullanımı (makas, saat, değnek) | — | Var |

## Tur 2 (build 2, son tur biçiminde: 4 tarz × 9 ders 844 + 664 + GIF + 30. bölüm çekiç)

6 Chrome aynı anda koştu; makine yükü yüzünden bazı koşular yavaşladı (süre dolması, yutulan dokunuş kaydı boş). Bunlar tur 3'te daha az paralel koşuyla yeniden ölçülüyor.

| Madde | Önem | Sonuç |
|---|---|---|
| Saat dersi (18) 664: yavaş okuyan oyuncu ders adımlarında süreyi bitirdi, "Süre doldu" ekranı çıktı (kaybetme yok kuralı yalnız uygulamada geçerliydi) | KRİTİK | Düzeltildi: ders adımları süreyi masa başı hesabının verdiğinden (süre − 4,9 sn) aşağı indiremez; uygulama tasarlanan süreyle başlıyor, uygulamada süre biterse geri sarma |
| Zincir dersi 664: kutu alttaki aydınlık parçanın üstünde (sahne + kutu sığmıyor) | KRİTİK | Düzeltildi: sahneyle kutuya temiz yer yoksa sahne o adımda gösterilmiyor, kutu temiz yere oturuyor (Karar verdim, rapor) |
| Zincir dersi 844: sahne karanlıktaki öbür zincirin rozetine biniyor (42×42) | ÖNEMLİ | Karar verdim: karartılmış, dokunup geçilen adımda sahne karanlıktaki (aydınlık olmayan) rozetlerin üstünde durabilir; aydınlık parçaya ve rozetine asla. Denetim bunu "darkbadge" diye ayırıyor |
| Değnek açıklaması 664: kutu sahneye 9 px, kilit rozetine biniyor; sahne aydınlık parçaların üstünde | KRİTİK | Düzeltildi: sahne serbest kalan parçaları da örtmüyor ve kutuya temiz bir şerit bırakıyor |
| Değnek seçimi 664: ok kilit rozetine 7 px | ÖNEMLİ | Düzeltildi: ok rozete değerse 30 pt'ye kadar kısalıyor |
| Makas seçimi 664: talimat satırı HUD'a 2 px | ÖNEMLİ | Düzeltildi: satır HUD'un 6 px altında kalıyor |
| Takılma ipucu (1) 664: kutu sahneye 1 px | ÖNEMLİ | Düzeltildi: kutu sahneden 3 px uzak |
| Yutulan dokunuş (1, 3, 7, 21; kayıtta "üstteki öğe" boş) | ? | Yük altında ölçüm cevapsız kaldı; tur 1'de 0. Tur 3'te yeniden ölçülüyor |
| Tahta kayması | — | 844 ve 664'te 45 koşuda 0 pt |
| Çekiç kuralı (13 ve 30) | — | 13: bomba reddi 1 (4 tarz), kapatan kırıldı, bomba çıktı, uygulamada kendi çekiç kullanımı. 30: bomba ve kilit reddedildi (çekiç seçili kaldı), zincirin vurulan ucu kırıldı, öbürü serbest kaldı, "Zincir koptu! Öbür parça artık serbest." çıktı |
| Kendi booster kullanımı | — | 6 makas, 13 çekiç, 18 saat, 25 değnek: 4 tarzda da var |
| Sandık (10, 15) | — | Girişte üste dokunuş sandığı açmıyor; "Sandığa dokun!" bekliyor; dokununca ödüller uçuyor, düğmeler sonra geliyor |

## Tur 3 (build 3, son tur: 36 koşu 844 + 9 koşu 664 + 2 GIF + 30. bölüm çekiç; 3 Chrome paralel)

| Madde | Önem | Sonuç |
|---|---|---|
| Tahta kayması | — | 844 ve 664'te 45 koşuda 0 pt |
| Kazanma | — | 844: 34/36; 664: 9/9; GIF: 2/2 |
| Saat dersi (18) yavaş çeken oyuncu 844: uygulamada 5 kez "Tekrar dene" (tur 2'de 7), 150 sn sınırında bitmedi; öbür 3 tarz 32–47 sn'de kazandı | ÖNEMLİ | AÇIK. 20 sn'lik uygulama süresi yavaş çekene dar. Tur sınırı (3) doldu, düzeltilmedi (rapor, Karar verdim 11) |
| Makas dersi (6) yavaş çeken 844: 1 "Tekrar dene", 150 sn sınırı doldu | — | 69 sn'lik 5×5 bölüm; öbür tarzlar 53–60 sn. Tester sınırı, ders sorunu değil |
| Yutulan dokunuş 664: 3 (kilit, ilk adım) ve 21 (duvar, ilk adım) | — | Yanlış alarm: iki adım da dokunuştan hemen sonra bir sonraki adıma geçti (k04/k05 kareleri). Oyunun günlüğünde dokunuş satırı yok (`üstte: –`). 844'te 0/36 |
| Rehber (1) 664: Jigo kutusu, altındaki küçük ele 1–4 px değiyor | ÖNEMLİ | AÇIK. Tahta tamamen karanlık, aydınlık parça yok, kutu el simgesinin ucuna değiyor |
| Değnek açıklaması (25) 664: kutu karanlıktaki çivi rozetinin üstünde (47×47) | ÖNEMLİ | AÇIK. Aydınlık parçaya değmiyor; rozet bu adımda karanlıkta. 844'te yok |
| Font, istisna, aydınlık parçaya binme | — | 0 |
| Çekiç kuralı | — | 13: 4 tarzda bomba reddi 1, uygulamada kendi çekiç kullanımı. 30: bomba ve kilit reddi 2, zincirin vurulan ucu kırıldı |
| Kendi booster kullanımı | — | 6 makas, 13 çekiç, 18 saat, 25 değnek: 844 ve 664'te her tarzda var |
