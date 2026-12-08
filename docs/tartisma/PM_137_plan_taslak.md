# PM_137 uygulama planı (taslak)

**§1 TestFlight 13 (önce):** uçtan uca Supabase denemesi mağaza kohortuyla (`verify_build --send --ek c=sl1 --kayit`, `e2e_136.js`): attempt_logs, v_moves = moves, sl_events'te perf. Bulunan fark (gizli sekme kapanınca ikinci "hide" deneme kaydına girmiyordu) düzeltildi. EditMode → `IosBuild.Build` (1.0.0 13) → zip + gizli bilgi taraması → release `ios-1.0.0-13` → `ios_testflight.yml` (yalnız iç grup Ekip) → Zeyd'e kısa haber.

**§2 kalan takılmalar (p137):**
1. **Menü canlı kalır:** menüden bölüme geçerken menünün dünyası silinmez, gizlenir. Önce dalışın değiştirdikleri geri alınır: soluklaşma, duvar, tablo, oda. Menünün alanları bir "MenuKeep137" kutusuna konur.
2. **Dönüşte aynı dünya geri gelir.** Ekran, güvenli alan, dil ve set aynı olmalı, bölüm haritası açık olmamalı. Yalnız değişenler yerinde güncellenir:
   - Home: Oyna düğmesi ve bölüm no, yıldız, jigo, altın, ad, sıradaki tablo, hediye kutusu.
   - Sekme rozeti.
   - Koleksiyon'un değişen kartları.
   - Jigolar ve Başarılar: veri değiştiyse geçiş penceresinden sonra yeniden kurulur.
   - Koşullar tutmazsa eski tam kurulum.
3. **Oturumun ilk menüsü:** `WarmMenuOnce136` gizli kurduğu menüyü atmaz. Gerçek menü dünyası olarak kurar ve kutuya koyar.
4. **Hızlı Koleksiyon dokunuşu:** canlı menüde Koleksiyon hazır durur. İlk menüde kartlar bölüm sırasında sessiz karelerde dilimlerle kurulur.
5. **İlk kazanma ve sandık ekranı:** 123/124 ms'nin kaynağı `&perf=1` ile bulunur. Isınma listesi tamamlanır (sandık görselleri, yazılar, malzemeler). Isınma bitmeden bölüm biterse kalanı kazanma ekranından önce, ölçülmeyen karede yapılır.
6. **Bellek:** Profiler toplamları menü canlıyken ve değilken. iPhone sınırı +40 MB.
7. **Ölçüm:** `gecis136.js` 1×, oturumlar S0, S1, S5, S7, önce p136-5 / sonra p137. Sonuç `docs/perf/pm137/OLCUM.md`.

**§3 küçük düzeltmeler:**
8. **664'te "Durdur" yazısı** alt çubuğa sığar. 7 ve 25'in ders kutuları tahta çerçevesine binmez.
9. **Zincir dersi (7):** ilk sağa itişte takılan çıkıntı kırmızı yanar.
10. **"Parça" sayacı** her an tahtadaki parça sayısıdır; zincirli çift çıkınca 2 azalır. Core testi: tüm setlerde her çözüm hamlesinden sonra sayaç = tahtadaki parça.
11. **"Harika!"** parçanın çıkış animasyonu bitince gelir.
12. **Değnek ve zincir netliği:** değnekte kırmızı daha kalın ve parlak olur, zincir altındaki tokmak çizgisi daha belirgin olur. Tek tur.

**§4 kontrol:**
- EditMode, verify yerel ve canlı p137.
- Yeni oyuncu testi: 1, 5, 7, 12, 25, 30 × düz ve sabırsız, 844 ve 664.
- Kör izleyici: 7 ve 25.
- Codex sonuç eleştirisi.
- Yeni build yok, `magaza/` yok.
