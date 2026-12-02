# PM_MODEL_1: kör test önizlemesi (`kor/`) + gen3 önizlemesi (`gen3/`)

**Ne:** İki ayrı önizleme kurulacak. Oyunun varsayılan seti (sl100), `live/`, p23, `gen1/` ve `gen2/` değişmez. Mağaza dalı `magaza-1.0`'a hiçbir şey girmez.
1. **`kor/`:** Claude, ChatGPT ve Codex aynı 5 slot (49, 51, 52, 54, 59) için aynı tahtalarda, aynı kurallarla birer bölüm tasarladı. Toplam 15 bölüm. Kimin yaptığı gizli; Zeyd kör oynayıp not verecek.
2. **`gen3/`:** 41–50'nin gen3 tasarımı (9 bölüm). Bu görev daha önce PM_MESAJ_122 olarak yazılmıştı. O numara mağaza sohbetinde başka iş için kullanılıp dosyanın üstüne yazıldığı için kayboldu, burada yeniden veriliyor.

Model görevleri artık `PM_MODEL_N` adıyla gelir (mağaza/QA sohbeti `PM_MESAJ_N` kullanıyor).

## Başlamadan önce
- `git status` çalıştır. Commit edilmemiş dosya varsa dal değiştirmeden önce dur ve listele; başka sohbetin işini kaybetme. (Daha önce bir dal değişiminde `Tools/model/` dosyaları kayboldu.)
- Set yükleme kodu (`&set=gen1`, `&set=gen2`) `gen2-onizleme` dalında. Yeni dal `model-onizleme-1` o daldan açılsın.

## 1. `kor/`: kör test seti
**Dosya:** `docs/model/ortak/kor.json`. 15 bölüm, biçim `sl100.json` ile aynı.
- Kimlikler `K049A`…`K059C`. Harf her slotta rastgele dağıtıldı; hangi harfin kime ait olduğu dosyada yok.
- Sıra tur tur: önce beş A, sonra beş B, sonra beş C. Böylece aynı tahta arka arkaya gelmez. Sırayı değiştirme.
- Üç sürüm aynı slotun tahtasını kullanır: ızgara, parçalar ve `image` aynı. Farklı olanlar bomba, fitil, kilit, duvar, süre ve birkaç tırnak.
- Her bölümün `solution` alanı kurallara uyan bir kazanma sırası. Python'da 15/15 baştan sona oynatıldı, hepsi kazandı.

**Yapılacak:**
1. `kor.json`'ı `Assets/_Game/Levels/kor.json` olarak ekle. Yalnız `&set=kor` ile açılsın (gen1/gen2'nin yolu).
   - Bölüm numarası yerine **kimlik** görünsün (`K049A`): bölüm başında, durdur menüsünde ve bölüm sonu ekranında. Zeyd notunu bu kimlikle yazacak.
   - **Güçlendiriciler kapalı** olsun (sıfır adet, düğmeler görünmesin). Tasarımlar güçlendiricisiz karşılaştırılacak.
   - Tanıtım, ders ve ipucu çıkmasın.
   - İlerleme kaydı `kor`'a özel olsun; sl100'e dokunmasın.
   - `&set=kor&lv=K054B` doğrudan o bölümü açsın. "Sonraki" setteki sıradakine geçsin.
   - Kaybedince "tekrar dene" olsun.
2. **Telemetri:** sonuçlar `c=kor` kohortuyla gitsin. Her denemede bölüm kimliği (`K049A`) gitsin, sonuç ve süre de dahil. Zeyd'in oyunları "ic" sayılmasın (gen1 gibi).
3. **Web build:** GitHub Pages'te ayrı önizleme klasörü `kor/`.
   - Link: `https://zeydusht.github.io/reverse-solver-unity/kor/?set=kor&c=kor&lang=tr`

## 2. `gen3/`: gen3 önizlemesi
**Dosya:** `docs/model/denemeler/gen3.json`. 9 bölüm; kimlikler `G3S041`–`G3S048` ve `G3S050`.
- `lv` gerçek slot. Roller sl100'deki gibi: 41 kombo, 44 zor, 50 nefes.
- 49 kapılardan geçemedi, sette yok; 48'den sonra 50 gelsin.
- Kurallar ve ölçümler: `docs/model/EGITIM_GUNLUGU.md` §11. Kartlar: `docs/model/denemeler/gen3_kartlar.md`.

**Yapılacak:**
1. `gen3.json`'ı `Assets/_Game/Levels/gen3.json` olarak ekle. Yalnız `&set=gen3` ile açılsın.
   - Durdur menüsündeki numara `lv`'den gelsin (41–50).
   - Güçlendiriciler 41. bölümdeki gibi açık olsun.
   - İlerleme kaydı gen3'e özel olsun.
   - `&set=gen3&lv=G3S044` doğrudan o bölümü açsın.
   - Parser `note` alanını yok saysın.
2. **Telemetri:** `c=gen3`.
3. **Web build:** ayrı önizleme klasörü `gen3/`.
   - Link: `https://zeydusht.github.io/reverse-solver-unity/gen3/?set=gen3&c=gen3&lang=tr`

## 3. İkisi için ortak
- **Kontrol:** her bölüm `GreedySolver` ile çözülebilir olmalı. `solution` oyunun kurallarıyla baştan sona oynanınca kazanmalı. Tutmayanı listele, **bölümü değiştirme**.
- **Yayın:** iki klasör aynı build'den çıkabilir; set URL'den seçiliyor. Ana sayfaya, `live/`'a, p23'e, `gen1/` ve `gen2/` klasörlerine dokunma. Zeyd bu mesajı yapıştırarak yalnız `kor/` ve `gen3/` klasörlerine yayını onaylıyor.
- **Telefon (390×844):** ekran görüntüsüyle doğrula.
  - `kor`: K049A, K052B, K059C. Kimlik ekranda görünsün; güçlendirici düğmesi görünmesin.
  - `gen3`: 41, 44 ve 50.
  - Bombalar, kilitler ve duvarlar görünsün.
- **Commit** (dal `model-onizleme-1`):
  - `Tools/model/`: `kor_test.py`, `run_ortak.py`, `export_ortak.py`, `tirman_49.py`, `kur_49b.py`, `rsmodel/usta.py`, `rsmodel/gen3.py`, `run_gen3.py`, `export_gen3.py`.
  - `docs/model/ortak/` ve `docs/model/chatgpt/`.
  - **`docs/model/ortak/ANAHTAR.json` ve `docs/model/ortak/hakem_karsilastirma.md` commit edilmesin, web build'e de girmesin.** Bunlar kör testin cevap anahtarı; Zeyd not verene kadar gizli kalacak.
  - `Tools/model/out/` commit edilmesin.

## Bitiş
- Mesajının en altında çok kısa özet ve iki oynama linki olsun.
