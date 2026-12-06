# PM_133 plan taslağı (başlangıç 16:50)

1. **Tempo kapısı (§1):**
   - Her "sonuç" olayı bir bekleme zamanı kurar: sonucun animasyonu bitince + 1,0 sn. Sonuç olayları: takılma kırmızısı, kilit açılışı, kesim, kırılma, patlama, çıkış.
   - Bu zaman geçmeden ders yazısı çıkmaz.
   - Takılma kırmızısı derste 2 kez yanıp söner, ≥ 1,2 sn görünür.
   - Yazı kutusu sonucun bölgesinden uzağa konur (o bölge korunan alan).
   - Oyun her olay için sonucun bitiş zamanını ve yazının çıkış zamanını günlüğe yazar. Testçi farkı ölçer: < 1,0 sn → KRİTİK.
2. **Serbest oyuna geçiş (§2):**
   - 1–3. bölümlerde ve ders bölümlerinin serbest kısmında, rehber bitince karartma kalkar. Serbest bir parçada el + şerit ve küçük kutu çıkar: "Mesela **bunu** kaydır." Herhangi bir hamlede kaybolur.
   - Sonra 5 sn hareketsizlikte mevcut ipucu çıkar, kutuyla: "Bak, **bunu** çıkarabilirsin." Tekrarlar.
   - Uygulama kısmında yalnız 5 sn ipucu.
3. **Booster dersleri (§3):** her booster için aynı 6 adım.
   1. Seç: yalnız ok, el yok.
   2. Kullan: el hedefte.
   3. Sonuç + 1,0 sn.
   4. Yeni adım: kurtulan parçalardan biri aydınlık, el + şerit, "Şimdi **bunu** kaydır!", Harika.
   5. "Ne işe yarar" (dokun, geç).
   6. Serbest kısım: görev kutusu ve yuva nabzı kalkar.
   - **Booster sayısı:** dersten sonra elde açılış sayısı aynen kalır (PM_130'un +1'i kalkar). Rapora önce/sonra yazılır.
4. **Booster'a özel (§3):**
   - Çekiç: ret yazısı, ret animasyonundan sonra ≥ 1,2 sn.
   - Saat:
     - buz sayacı ≥ 28 pt, panelin altında, "+… sn"yi örtmez;
     - donmadaki eksik şerit düzelir;
     - uygulama süresi yavaş bota göre (hamle 2,6 sn);
     - ilk "Tekrar dene"den sonra +10 sn.
   - Değnek:
     - sıkışık olmayan bölge: "Burası **sıkışık değil**", değnek harcanmaz;
     - 4. adım kurtulan parçayla yapılır.
5. **Bomba patlaması (§4):** gerçek oyunda ve minide aynı sıra:
   1. 3 kırmızı çakma, 0,45 sn.
   2. 6–10 kıymık savrulur, duman, 0,5 sn.
   3. Ses.
   4. "Bölüm biter!" en son çıkar.
6. **Rozet güvenli alanı (§5.1):**
   - Zincir diski parça merkezine doğru iner, %15 küçülür; zincir halkası yeni yere bağlanır.
   - Kilit ve bomba rozeti de aynı kurala uyar.
   - Kontrol: bütün kenar birleşimlerinde rozet dairesi ile kenar profili (çıkıntı/girinti bandı) kesişimi = 0 px, EditMode testi.
   - Önce/sonra yakın planları: 7, 30 ve zincirli normal bir bölüm.
7. **Zincir sesi (§5.2):**
   - dokununca şıngırtı;
   - sürükleyip sallarken en sık 0,25 sn'de bir;
   - takılınca mevcut ses korunur;
   - çıkışta zincir sesi + çıkış sesi;
   - ses kayma sesinin %80'i.
8. **Kazanma ekranı (§6):**
   - Booster duyurusu kalkar. Sandık bölümüyse booster sandığın ödülü olur ("+3 Makas").
   - Sandık 3 dokunuşta açılır:
     - her dokunuşun kendi sarsıntısı ve tonu var;
     - dokunuşlar arası en az 0,15 sn;
     - hızlı dokunuş sıraya alınır.
   - Ödül anı:
     - ekran %70 grileşir, ortada büyük ödüller zıplar;
     - dokununca ya da 2 sn sonra 8–12 jeton sayaca uçar, sayaç tık sesiyle sayar;
     - sayaç yoksa geçici sayaç çıkar;
     - düğmeler en son gelir.
9. **Sandık çubuğu (§6.4):**
   - `&sandikikon=firca` (varsayılan) ve `=yildiz` (kodla çizilmiş 3D yıldız).
   - Fırça Codex ImageGen ile üretilir; olmazsa nedeni yazılır.
   - İkon bölmenin %90–95'ini doldurur, dolarken 0,3 sn pop + parıltı. 3x yakın plan.
10. **664 (§7):** Jigo kutusu ele değmez; değnek kutusu karanlık rozete binmez (0 px).
11. **Masa başı (build'den önce):**
    - tempo süreleri;
    - booster önce/sonra sayıları;
    - saat uygulaması yavaş botla en çok 2 denemede biter;
    - değnek reddi harcamıyor;
    - rozet güvenli alanı;
    - sandık dokunuş sırası.
    Hepsi geçmeden build yok.
12. **Turlar (en çok 3):**
    - Testçi sonuç → yazı farkını ölçer.
    - Ara tur: 844, değişen dersler, düz + sabırsız.
    - Son tur: 4 tarz + 664, GIF (`sandik_odul`, `makas_ders`).
    - Kör izleyici: 1, 6, 11, 13, 18, 25.
    - Codex sonuç eleştirisi.
13. **Teslim:**
    - `p133/`;
    - `docs/art/pm133/`: pano, `zincir_disk.png`, `sandik_cubuk.png`, GIF'ler, `RAPOR.md`, `ONIZLEME_HAZIR.md`.
    - Sonra dur. `live/` ve iOS yok.
