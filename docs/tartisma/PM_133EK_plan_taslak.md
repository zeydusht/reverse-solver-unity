# PM_133_EK uygulama planı (taslak, 7 Aralık 00:30)

1. **Değnek dersi (25), 7 adım.** `tutorial.json` slot 9'un başına `hata` adımı (`secim: degnek_dene`): değneğin bölgesinde, şimdi takılan ama değnekten sonra çıkabilen tek parça (Core `LessonPick.WandTry`, bölgenin ortasına en yakın). Kutu "**Bunu** kaydırmayı dene.", parça aydınlık, el + şerit (değnekten sonra çıkacağı yöne). İtiş takılır (kırmızı + sekme, PM_133 tempo), 1,0 sn sonra kutu "Bu bölge **sıkışık**!" (adımın `_stuck` metni), dokununca değnek adımı.
2. **Aynı parça çıksın.** `GameSession.WandWantPiece/Dir`: değnek düzenlemeleri arasında o parçayı o yöne çıkaranı öne alır (yalnız derste ayarlanır). Masa başı: 20 tohumda 20/20 aynı parça, aynı yön.
3. "Şimdi **bunu** kaydır" adımı önce bu parçayı seçer; çıkınca kutudaki övgü "Harika!" yerine "Şimdi **çıktı**!". Sonra "ne zaman" adımı (değişmedi).
4. **Takılma kartı (1. bölüm):** sahne yerleşimine koruma listesi: takılan parça, çarptığı komşu, parçanın aşağı yolu. Tahtada temiz yer yoksa 1./3. bant. Yerleşim denetiminde kart ↔ aydınlık parça 0 px.
5. **Saat (18):** sayaç baştan = uygulama süresi (yavaş bot, dersin bıraktığı hamleler) + dersin akan kısmı (~6 sn). Uygulama başında süre değişmez (yalnız 8 sn taban). Karar: tüm tahta bu süreyle yavaş oyuncuya yetmez (giriş cümlesi doğru kalır).
6. **Bomba mini sahnesi:** döngü 2,67 sn: 2→1→0, kırmızı çakma, parçalar savrulur + duman; o karede durur, üstünde "Bölüm biter!" 0,8 sn; sonra baştan. Boş kutu karesi yok.
7. **Zincir halkaları:** zincirli parça diğer parçaların altında (sıra 20+), halkalar onun üstünde ama zincirsiz parçaların altında (98), iki uç (kilit diski) hepsinin üstünde (1294). Boşlukta halkalar görünür. `&zincirust=1` eski hâl. 7, 12, 30 önce/sonra karesi.
8. **Ödül anı:** sandık çubuğu ödül anı başlarken 0,15 sn'de kaybolur, düğmelerle (0,35 sn) geri gelir.
9. **Test:** EditMode (+ `Pm133EkDeskTests`), build, yerel doğrulama. Ara tur: değişen bölümler 1, 7, 11, 18, 25 + sandık 5, 2 tarz (düz, sabırsız), 390×844. Son tur: 4 tarz + 664. Kör izleyici: 25 (ve zincir okunurluğu için 7). Hedef ≤ 2 sa.
