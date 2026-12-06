# PM_131 uygulama planı (taslak)

Dal `magaza-1.0`; iOS build yok, `live/` ve `magaza/`'ya önizleme öncesi dokunulmaz. Önizleme gh-pages `p131/`.

1. **Ekip araçları (§1).** Oyun `&qa=1` ile her durumda ders öğelerinin dikdörtgenlerini (kutu, mini sahne, el, "Harika!", görev kutusu, dokun parmağı) ve korunan alanları (aydınlık parçalar ve haleleri, şerit + hedefin yolu tahta kenarına kadar, zincir, kilit/bomba rozetleri, duvar, booster çubuğu, HUD sayıları, ekran kenarı) yazar; ayrıca `[qa-font]` (bir yazıda o fontta olmayan harf) ve `[qa-touch]` (basılan nokta, oradaki en üst öğe, dokunmayı ne aldı).
   - `yeni_oyuncu.js`: dokunma testi (rehberli her adımda parçanın ortasına basıp iter; kayıt: nokta, üstteki öğe, hamle oldu mu), yerleşim denetimi (0 px, istisna yalnız eldivenin parmak ucu), kareler 2x ve KARELER.md'de dokunma kaydı. İki ekran: 390×844 ve Safari'nin çubuklu görünümü 390×664 (Zeyd'in ekran görüntüsünde oyun alanı ~668 pt).
   - Font testi: EditMode (Texts TR+EN, ders metinleri, mini sahne yazıları ⊂ kullanılan fontun atlası; yedek font yok) + "ÇçĞğİıÖöŞşÜü Ücretsiz Değnek Çıkamadı İkisi" 3x kare.
   - `dersler.png`: her ders adımı + yanında en yakın Toon Blast karesi; Codex'e aynı yan yana kareler.
   - Kör izleyici: 2x kareler, dokunma kaydı, 5. soru (okunamayan yazı / garip harf).
2. **Font (§3).** Fredoka'da Ğ ğ İ Ş ş yok (TTF'de de yok), Lilita'da hiç Türkçe yok; ikisi de RS Sans'a (Liberation) düşüyor. Gövde yazısı Baloo 2 ExtraBold'a geçer (atlası tam Türkçe, başlık ve düğmelerde zaten o); Lilita/Counter'ın atlasında olmayan harfi taşıyan yazı bütünüyle Baloo'ya geçer (bir yazı = tek font). Önce/sonra: menü, ayarlar, kazanma, kayıp, ders kutusu.
3. **Ders yerleşimi (§2).** Ders bölümünde (gösterme + uygulama aynı, zıplama yok) tahta gerekirse %85'e kadar küçülür ve üstte/altta bant açılır. Kutu yeri sırası: HUD–tahta bandı → tahtanın karanlık boş alanı (altında aydınlık şey, yol, el yok) → tahta altı (booster çubuğuyla ≥ 8 pt). Kesişme 0 px: kutu ↔ aydınlık parça, şerit/yol, zincir, rozet, el, booster çubuğu, HUD, ekran kenarı. Mini sahne yalnız bantlarda (gerekirse 180×110'a iner). Kutuda ≤ 2 satır, ≥ 17 pt. "Harika!" ayrı uçan yazı değil, kutunun içinde 0,8 sn. El hiçbir kutunun altında değil, çubuğa girmez, parçanın ortasından itme yönüne gider.
4. **Dokunma.** Ders öğeleri dokunma almaz (oyunun girişi noktadan parçaya gider; öğelerde collider/raycast yok, testle kanıt); dokunarak geçme ekranın tamamından.
5. **Spot ve hap.** Booster yuvasında ışık yuvarlak (düğmenin dış çizgisine oturur); "Ücretsiz" düğmenin altında ortalı yeşil hap, ≥ 11 pt, aynı font.
6. **1. bölüm (§4.1).** Açılışta %78 karartma, 0,6 sn'de dokun parmağı; yeni takılma dersi: sağa dene → çıkıntı + komşu kenar kırmızı (2 kez, 0,8 sn) + üst bantta 2,4 sn'lik mini canlandırma (gerçek parça resimleri: sağa kayar, çarpar, kırmızı, döner; sonra aşağı çıkar) + "Takıldı! **ÇIKINTI** komşuya çarpıyor." (dokun) → "Şimdi **aşağı** kaydır, çıkıntı takılmaz."
7. **Kırmızı temas her bölümde (§4.2).** Kapalı yolda bırakılan hamlede asıl temas 0,5 sn kırmızı: çıkıntının çizgisi / yoldaki parçanın yakın kenarı / duvar şeridi / kilit rozeti + kırmızı halka (`TravelRule.Limit`'in durma nedeninden). `&carpma=0` kapatır.
8. **Dersler (§4.3–4.11).** Kilit: K1=3, 6 rehberli adım, karartma kalkmaz, kilit açılma anı; K2 3–4 yardımsız; sınır 25 sn. Zincir: mini sahne üst bantta, kutu alt bantta, yeni metinler, C–B teması kırmızı. Bomba: ≤ 16 parça, yer kelimesi yok, "Bu bomba **5 hamle** sonra patlar. Çıkar!" (canlı), mini 3,0 sn. Duvar: el şeridi örtmez, çubuğa girmez. Makas: PM_124'teki görünüş (altın halka + şerit ok + yazı yeri) + yuvarlak spot, hap, dokunarak geçme, eriyen çıkıntı, yeni cümle. Değnek: 0,6 sn soluk gölge + üst bantta önce/sonra. Çekiç: aynı anda tek yazı. Saat: donma çubuğu panel genişliğinde ~10 pt, bitişte parıltı + "Süre yeniden akıyor", ikon "Süre"yi örtmez, donma bitişinde yutulan itiş düzeltilir. Şerit: ders/ipucu şeridinde akan parıltı. Üçüncü geri sarmadan sonra +10 sn.
9. **Çıkış onayı (§5)** küçük kutu (%72, yeni pencere ailesi, Hayır yeşil solda / Evet mavi sağda, dışına dokunma = Hayır, 0,15 sn); eski pencere stilindeki ekranların listesi.
10. **Alt gezinme çubuğu (§6)** sol/sağ/alt kenara ve safe area'nın altına tam; 390×844 ve 430×932 kareleri.
11. **Test ve turlar.** EditMode (ders tahtaları `LessonCheck`, font, yerleşim kuralları), PlayMode adım kontrolü (sıfır tolerans), yeni oyuncu 4 tarz × (1, 3, 6, 7, 11, 13, 18, 21, 25), kör izleyici, Codex sonuç + Toon Blast; KRİTİK/ÖNEMLİ sıfıra inene kadar (≤ 5 tur).
12. **Önizleme:** `p131/` + `dersler.png` → `docs/art/pm131/ONIZLEME_HAZIR.md` → dur. PM onayından sonra `magaza/` + verify 4/4, `RAPOR.md`.

## Eleştiriden sonra (PM_131_plan.md, 6 madde: 5 KABUL, 1 KISMEN)
- Kör izleyici: sonuç (takılma/patlama) karelerde görülmediyse ders kaldı; uygulamanın baştan sona kareleri (≤ 8).
- Şerit: parmak kalkışından ≥ 300 ms tam opak, her tarz.
- Bomba: patlama ≥ 0,8 sn, testçi patlama anının karesini alır.
- Yerleşim denetimine piksel ölçüleri: aydınlık = parçanın şekli, el görünür (elli/elsiz fark).
- Font: harf taşıyan bütün yazılar Baloo (TitleFont dahil); yalnız rakam sayaçlar Lilita'da (PM'e soru).
