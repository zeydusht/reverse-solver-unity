# PM_MESAJ_133_EK: PM_133 açıklarını kapat (PM kararları)

Dal: `magaza-1.0`. **iOS build yok, `live/` ve `magaza/`'ya yayın yok.** Önizleme `p133/` güncellenir. PM_132 §6 düzeni.

**Test kapsamı:**
- Yalnız bu dosyada değişen bölümler test edilir: 1, 7, 11, 18, 25 ve sandık 5.
- Ara turlarda 2 tarz (düz itiş, sabırsız). Son turda değişen bölümlerde 4 tarz.
- Hedef ≤ 2 saat.

## PM'in cevapları (`docs/art/pm133/RAPOR.md` "PM'e sorular")
1. **Değnek dersi (25):** "Dene, takılsın" adımı eklenir. Diğer derslerle aynı dil: önce göster, sonra anlat.
   1. Sıkışık bölgedeki parça aydınlık, el + şerit. Kutu: "Bunu kaydırmayı dene."
   2. Oyuncu iter; parça takılır, takılan çıkıntılar kırmızı, sekme.
   3. 1,0 sn sonra kutu: "Bu bölge **sıkışık**!"
   4. Değnek seçilir, bölge seçilir.
   5. Değişen çıkıntılar altın kenarla parlar (mevcut).
   6. **Aynı parça** el + şeritle bu kez çıkar. Kutu: "Şimdi **çıktı**!"
   7. "Bir bölge sıkışınca **değneği** kullan." (dokun)

   Kör izleyici bu kez geçmeli.
2. **Takılma kartı ışıklı parçayı örtüyor:** Kart başka yere alınır (sıfır tolerans, PM_131 §2). Dokunuşla ilerleme şimdiki gibi kalır.
3. **Saat (18):** Sayaç baştan uygulama süresiyle başlasın. Ders bitince görünür bir sıçrama olmasın.
4. **Bomba mini sahnesi:** Döngünün son karesi patlama anı olsun: parçalar savrulmuş, duman, üstünde "Bölüm biter!" (0,8 sn). Sonra döngü baştan. Boş tahtada durmasın.
5. **Zincir halkaları komşu parçanın çıkıntısını örtüyor:**
   - Halkalar, zincirde olmayan parçaların **altından** geçsin; çıkıntı çizgisi hep görünsün.
   - Zincirin iki ucu ve parçaların arasındaki boşlukta halkalar görünür kalır.
   - 7, 12 ve 30 için önce/sonra karesi.
   - Zincir okunmaz hale gelirse (kör izleyici "zinciri göremedim" derse) dur, raporla.
6. **"+3 Makas" ödül anında çubuğun hizasında:** Ödül anında sandık çubuğu gizlenir, düğmelerle birlikte geri gelir.
7. **Çubuk ikonu (fırça/yıldız):** Zeyd seçecek. İkisi de bayrakla kalsın, değişiklik yok.
8. **Süre:** Yukarıdaki test kapsamı geçerli. Bundan sonra her PM'de ara turlarda yalnız değişen bölümler × 2 tarz, son turda 4 tarz.

## Teslim
- **Önizleme ve rapor:** `p133/` güncellensin. `docs/art/pm133/RAPOR_EK.md` kısa olsun: 8 maddenin durumu, kör izleyici 25 sonucu, süre.
- **Kayıt:** `PROJE_DURUMU`'na tek satır. Commit + push.
- **Sonra:** Bitince durmadan `docs/PM_MESAJ_135.md`'ye geç (aynı oturumda).
