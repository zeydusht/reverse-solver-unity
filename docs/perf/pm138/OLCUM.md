# PM_138 §1 ölçümü: bölüme giriş ve sonraki bölüme geçiş

Araç: `node Tools/perf/gecis136.js <klasör> --local Builds/publish/br --cpu 1 --reps 5 --sessions S1,S5,S6 --sonrakilv 2,4,8,9,12 --ilerle 2,4,8,9,12`.

- Başsız Chrome, gerçek GPU, 1× işlemci, fişte.
- **S1** (`a_menu_bolum`): aynı oturumda bölümden çık, menüden yeniden gir; 5 kez.
- **S5** (`a_menu_yeni_bolum`): her koşu yeni oturum; bölümü kazan, menüye dön, yeni bölüme gir. Oturumun **ilk** dalışı.
- **S6** (`b_kazan_sonraki`): kazan → "Devam" → sonraki bölüm.

Klasörler:
- önce: `once/`, `once_b/`;
- sonra: `son/` (son build);
- ara: `sonra/`, `sonra2/`, `tani*/` (ince ölçüm noktalarıyla tanı).

`tani2/` (9 Aralık 19:00) bilgisayar pildeyken alındı: her akış 2–3 kat yavaş, kullanılmadı.

## Önce / sonra (en uzun kare, ms)

| akış | önce: sayfa / oyun | sonra: sayfa / oyun | en uzun karedeki iş (sonra) |
|---|---|---|---|
| `a_menu_bolum` (S1, aynı oturum) | 17–18 / 29–31 | **17–19 / 29–31** | dokunma karesi: önce 16 ms (`dive.start` 13), sonra **7,5 ms** (`dive.prep` 6) |
| `a_menu_yeni_bolum` (S5, oturumun ilk dalışı) | 37–39 / 30–31 | 20–48 / 29–34 | dokunma karesi: önce 12–19 ms, sonra **10–11 ms**. Ders bölümünde (3. bölüm) ilk ders adımı 11–12 ms |
| `b_kazan_sonraki` (S6) | 37–41 / 18–35 | 17–40 / **17–18 (4/5)**, 35 (1/5) | önce: `dive.build`/`level.start` **17–27 ms tek karede**. Sonra: bölüm kurulumu hiçbir uzun karede yok; tek kodlu uzun kare ders bölümünün (13) ilk ders adımı 12 ms |

**Sayfanın oyun kodu olmayan 33–40 ms kareleri** (S6'da `oyun` 17–18 iken `sayfa` 38–40):
- PM_137'nin Chrome izindeki "Swap throttled" ile aynı sınıf.
- Önceki ölçümde de vardı.
- Son söz iPhone'da.

## Ne değişti
1. **Bölüm kurulumu dalışın içinde, adım adım** (`GameRoot.Stage138`, `Dive75.Prebuild138`).
   - Dalışın örtüsü kapalıyken başlıyor: resim ekranı doldurmadan 0,35 sn önce.
   - Karede en çok 4 ms.
   - Kalan kısım eski anında bitiyor.
   - `dive.build` / `level.start` / `level.layout` artık hiçbir >20 ms karenin listesinde yok. Önce 17–27 ms (WebGL), iPhone'da 42 ms idi.
2. **prefs.set geçişte yok.** Kayıtlar bekletiliyor, geçiş bitince boş bir karede tek seferde yazılıyor (`PlayerPrefsStore.HoldOn138`). Kapanma ve arka planda hemen yazılıyor.
3. **Oturumun ilk dalışı ısıtılıyor** (`GameRoot.Warm138`, `Dive75.Warm138`).
   - Menünün Oyna düğmesinin dalışı, bölüm içinde parmak yokken bir kez ekran dışında hazırlanıyor.
   - Aynı karede siliniyor.
   - Bedeli bu sessiz karede 11–12 ms.
   - `&dalisisinma138=0` ile kapanıyor.
4. **Basılı düğme resimleri ısınma listesinde:** `level-button-pressed`, `win-next-pressed`, `win-menu-pressed`. Önce dokunma karesinde 1,1–1,7 ms yükleniyordu.
5. **Ders kutusu:**
   - Ölçüm tek, kalıcı bir yazıyla yapılıyor (önce her ölçümde yeni nesne).
   - Yer arama her satırda yalnız o satıra dokunan alanlarla deniyor. Aynı adaylar, aynı seçim.
   - Ders adımının ilk karesi 12 → 9–12 ms.

## Kalan
- **Ders bölümlerinde ilk ders adımının kurulumu:** 9–12 ms tek karede (`les.spot`: kutu 4–7, plan 2–3, karartma 1).
  - Geçiş penceresinin son saniyesine denk gelince ölçüme giriyor.
  - Bu bölüm kurulumu değil, dersin kendisi.
  - Bölmek için ders ışığının karelere dağıtılması gerekir. Bu görünüşü değiştirmeden yapılabilir ama büyük iş → PM'e soru.
- **Oturumun ilk dalışı:** dokunma karesi 10–11 ms; ısınmış dalış 7 ms.
- **İlk sonuç:** iPhone'da TestFlight 14 `perf` satırları.
