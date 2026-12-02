# PM_MODEL_1 raporu: `kor/` ve `gen3/` önizlemeleri

**Dal ve yayın:** `model-onizleme-1`, `gen2-onizleme`'den açıldı. İş ayrı bir worktree'de yapıldı (`../ReverseSolver-model1`). Ana klasördeki commit edilmemiş işlere dokunulmadı; o klasör `magaza-1.0`'da kaldı.

Yayın gh-pages `bb50445d`; iki klasör aynı build'den çıktı. Ana sayfa, `live/`, p23, `gen1/`, `gen2/` ve `magaza/` değişmedi.

**Linkler:**
- kör test: https://zeydusht.github.io/reverse-solver-unity/kor/?set=kor&c=kor&lang=tr
- gen3: https://zeydusht.github.io/reverse-solver-unity/gen3/?set=gen3&c=gen3&lang=tr

## `kor/` (kör test, 15 bölüm)
- **Set:** `Assets/_Game/Levels/kor.json` (docs/model/ortak/kor.json'ın aynısı), yalnız `&set=kor` ile açılıyor. Sıra dosyadaki gibi: A'lar, B'ler, C'ler.
- **Kimlik:** Bölüm numarası yerine kimlik görünüyor (`K049A`).
  - Bölüm boyunca HUD'un altında lacivert bir etikette. Bu etiket durdur panelinin ve sonuç ekranlarının üstünde de kalıyor.
  - Durdur panelinin başlığında.
  - Menüdeki oyna düğmesinde ve kazanınca "sonraki" düğmesinde.
- **Kapalı olanlar:**
  - Güçlendiriciler: sıfır adet, dört yuva gizli; durdur düğmesi kalıyor.
  - Tanıtım kartı ve "zor bölüm" şeridi.
  - Rehberli bölüm ve ipucu (gen1 gibi).
  - Devam teklifi: kaybedince doğrudan "Tekrar dene".
  - Kayıp ekranındaki güçlendirici ipucu.
- **İlerleme:** Kayıt `kor.` önekli; sl100'ün kaydına dokunmuyor.
- **Bağlantılar:** `&set=kor&lv=K054B` doğrudan o bölümü açıyor. "Sonraki" setteki sıradakine geçiyor.
- **Telemetri:** Kohort `kor`; `test=1` olmadan oynanınca "ic" sayılmıyor.
  - Her denemede `plays` satırı `level_id` (K052B), `result` ve süre alanlarıyla (`dur`, `left_s`) gidiyor.
  - Canlıda kaybedilen K052B'nin satırı yakalandı (Supabase engelliyken): `level_id K052B, result time, cohort kor`.
- **Cevap anahtarı:** `ANAHTAR.json` ve `hakem_karsilastirma.md` ne commit'te ne build'de var. `kor.json`'da yazar bilgisi yok ("art": "Fabrika"); test bunu da denetliyor.

## `gen3/` (41–50, 9 bölüm)
- **Set:** `Assets/_Game/Levels/gen3.json`, yalnız `&set=gen3` ile açılıyor. Parser `note` alanını yok sayıyor.
- **Bağlantılar:** `&lv=44` slotla, `&lv=G3S044` kimlikle açılıyor. 48'den sonra 50 geliyor.
- **Numara:** Durdur panelinde `lv`'den (41–50).
- **Güçlendiriciler:** 41'deki gibi hepsi açık, eğitimli, 3'er adet. Kayıt `gen3.` önekli.
- **Telemetri:** Kohort `gen3`.

## Kontrol (her bölüm, oyunun kurallarıyla)

| Set | GreedySolver | `solution` baştan sona | Not |
|---|---|---|---|
| kor (15) | 15/15 çözüyor | 15/15 kazanıyor, reddedilen hamle 0 | `Logs/model1_check.txt` |
| gen3 (9) | 9/9 çözüyor | 9/9 kazanıyor, reddedilen hamle 0 | |

Tutmayan bölüm yok; hiçbir bölüm değiştirilmedi.

EditMode testleri: 888 test, 886 geçti, 0 kaldı, 2 atlandı. Yeni testler `ModelPreview1Tests`:
- kor'un sırası ve tahta eşliği,
- 24 bölümün kontrolü,
- sahne bağlantıları,
- kayıt önekleri,
- anahtarın oyunda olmaması.

Not: Worktree'de, ana klasörde git dışında duran kazanma sesleri (`Assets/Audio/Fanfare96`) yoktu ve 3 ses testi bu yüzden kalıyordu. Sesler build için kopyalandı ama commit edilmedi.

## Telefon (390×844, 3x, canlı adres)
`telefon_kor_gen3.png`, soldan sağa:
- K049A, K052B, K059C: kimlik görünüyor, güçlendirici yok.
- K052B'de süre dolunca: "Tekrar dene", kimlik görünüyor.
- gen3 41, 44, 50: güçlendiriciler açık.

Bombalar, kilitler, duvarlar ve zincirler görünüyor.
