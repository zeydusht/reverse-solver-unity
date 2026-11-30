# PM_MESAJ_120: gen2 önizlemesi (41–100 yeni tasarım) + resmi hikâye ölçümü

**Ne:** Model v3 ile 41–100 baştan tasarlandı (60 bölüm). Bu görev bölümleri **yalnız önizlemede** oynanabilir yapar ve Unity'nin resmi hikâye ölçerini bu bölümlerde çalıştırır. Oyunun varsayılan seti (sl100), `live/`, p23, gen1 değişmez.

## Ne var
- `docs/model/denemeler/gen2.json`: 60 bölüm, kimlikler `G2S041`–`G2S100`, `lv` = gerçek slot (41–100), `role` PM_82 deseni (x1 kombo, x4 zor, x9 çok zor, x0 nefes). Biçim `sl100.json` ile aynı. `solution`, kilit ve bomba kurallarına uyan bir kazanma sırası (Python'da 60/60 baştan sona oynatıldı, hepsi kazandı).
- Her bölüm sl100'deki aynı slotun tahtasında: ızgara, zincirler ve `image` aynı. Değişenler bomba, fitil, kilit, duvar, süre ve 43 bölümde ortalama 1–2 tırnak (parça kesiminin girinti / çıkıntı yönü).
- `gen2_yedek.json`: her slotun ikinci adayı (`G2S0xxB`). Oyuna girmez; Zeyd bir bölümü beğenmezse yer değiştirmek için.
- Tasarım: `docs/model/TASARIM_KITABI_41_100.md`. Bölüm kartları: `docs/model/denemeler/gen2_kartlar.md`. Resimler: `gen2_salon1.png`–`gen2_salon6.png`, `gen2_tahmin.png`.

## Yapılacak
1. `gen2.json`'ı `Assets/_Game/Levels/gen2.json` olarak ekle. Yalnız `&set=gen2` ile açılsın (gen1'in yolu).
   - Set 60 bölüm, sıra dosyadaki sıra. Durdur menüsündeki bölüm numarası `lv`'den gelsin (41–100).
   - Güçlendiriciler 41. bölümdeki gibi açık olsun; tanıtım ve ders çıkmasın.
   - İlerleme kaydı gen2'ye özel olsun (sl100 ilerlemesine dokunmasın).
   - `&set=gen2&lv=G2S064` gibi bir kimlikle doğrudan o bölüm açılsın; "Sonraki" setin sıradakine geçsin. Zeyd her salondan birkaç bölüm oynayacak.
   - Parser bilinmeyen alanı (`note`) yok saysın.
2. **Kontrol:** her bölüm `GreedySolver` ile çözülebilir; `solution` oyunun kurallarıyla baştan sona oynanınca kazanıyor. Tutmayan olursa listele, bölümü değiştirme.
3. **Telemetri:** sonuçlar `c=gen2` kohortuyla gitsin. Zeyd'in oyunları "ic" sayılmasın (gen1 gibi).
4. **Resmi hikâye ölçümü:** `HikayeEgrisi` aracını gen2'nin 60 bölümüyle çalıştır.
   - Kaynak SET40 dosyalarına dokunma.
   - SET40'a özel "1..40, tam 40 bölüm" kontrolü gen2 için 41..100 / 60 bölüm kabul etsin; `hikaye_egrisi.py`'ye `--set gen2` seçeneği ekle.
   - Çıktılar: `Logs/hikaye/steps_gen2.json`, `docs/analiz/hikaye_egrisi_gen2.csv`, `docs/analiz/hikaye_kontrol_gen2.csv` (K2, K3, K4, K5_vekil, bomba_D).
   - PM'in Python vekil ölçümüyle karşılaştır (`Tools/model/out/gen2/elestirmen.csv`; sütunlar `ilk3_min_secenek`, `en_uzun_bogaz`, `bogaz_sayisi`, `cig_mutlak`). Farkı 1'den büyük olanları `docs/analiz/HIKAYE_GEN2_KARSILASTIRMA.md`'de listele.
5. **Web build:** GitHub Pages'te ayrı önizleme klasörü `gen2/`.
   - Ana sayfaya, `live/`'a, p23'e ve `gen1/`'e dokunma.
   - Zeyd bu mesajı yapıştırarak yalnız `gen2/` klasörüne yayını onaylıyor.
   - Link: `https://zeydusht.github.io/reverse-solver-unity/gen2/?set=gen2&c=gen2&lang=tr`
6. Telefonda (390×844) 41, 50, 64, 79 ve 99 açılsın, ekran görüntüsüyle doğrula. Bombalar, kilitler ve duvarlar görünsün.
7. Commit (yeni dal `gen2-onizleme`). `Tools/model/` içindeki bu gecenin dosyalarını da ekle: `rsmodel/odul_v4.py`, `run_gen2.py`, `export_gen2.py`, `render_gen2.py`, `elestirmen_lite.py`, `make_excel_gen2.py`. `Tools/model/out/` commit edilmesin.

## Bitiş
- Mesajının en altında çok kısa özet ve oynama linki olsun.
