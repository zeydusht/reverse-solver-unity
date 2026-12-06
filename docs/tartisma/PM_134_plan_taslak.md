# PM_134 A aşaması: uygulama planı (taslak)

Kapsam: yalnız A (görsel seçenekler). Kod, build, Unity yok. Çıktılar `docs/art/pm134/`. Dal `pm134-a` (ayrı worktree).

1. **Yöntem:** Maketler HTML/CSS ile çizilir, başsız Chrome ile 390×844 @2x PNG'ye alınır (`docs/art/pm134/maket/`). Kit tek bir CSS değişken setiyle iki kez boyanır: aynı yerleşim, yalnız renk/malzeme değişir; A ile B kıyası adil olur.
2. **Malzeme:** Mevcut sanat (koridor sahnesi `corridor-v04-source`, Jigo, 5 renkli Jiggle, alt çubuk ikonları `t21-tab-icon-*`, jeton, ayar sembolleri, başarı rozetleri). Eksik üç parça Codex sanat yönetmeniyle (image_gen): 9 komik Jiggle avatarı, Takımlar "Yakında" resmi (Jigo + Jiggle'lar şatonun önünde), Takımlar sekme ikonu. Üretilemezse yer tutucu değil, mevcut sanattan kompozisyon.
3. **Font:** yalnız Baloo 2 ExtraBold (PM_131'in tek fontu). Türkçe harf satırı kitte çizilir.
4. **Kit A ("Müze"):** koyu turkuaz gövde, krem iç kart, altın başlık şeridi, yeşil eylem, kırmızı yalnız kapat/tehlike; kontur lacivert.
5. **Kit B ("Aydınlık"):** beyaz/açık gövde, parlak turkuaz başlık ve çubuk, yeşil eylem, kırmızı kapat; altın yalnız para/ödül. Mavi-sarı Maze Out kopyası değil.
6. **Ortak malzeme kuralı:** kalın koyu kontur (3 px @1x), üstte parlama şeridi, alt yarı koyu ton, 0 4 px yumuşak gölge, basılı halde 3 px aşağı + gölge yok. En fazla 4 ana renk (kontur ve krem/beyaz nötr sayılmaz).
7. **Kit sayfası (A ve B):** İsim penceresi paneli ("İsmin ne?", kutu, Devam, X) + ana/ikincil/tehlike düğmeler normal ve basılı + altın hapı (+) + kare-yuvarlak avatar çerçevesi + sekme kutusu seçili/değil + anahtar açık/kapalı + ilerleme çubuğu + rozet + liste kartı.
8. **Ana ekran:** üst bar (avatar, altın hapı, dişli; isim yok, can yok); orta koridor + tablo + Jigo, büyük "Bölüm 8" düğmesi ve küçük "Bölümler" düğmesi (mevcut özellik korunur); alt çubuk 5 sekme Tablolar · Başarılar · **Ev** · Takımlar · Jiggle'lar, seçili 1,4× geniş, yukarı taşan, yazılı; ince düz ayırıcı; safe area dahil kenarları kaplar.
9. **Ekranlar:** Profil (avatar 3×N ızgara, seçili tikli, isim "Oyuncu4821" + kalem, 3 istatistik, Kaydet), Başarılar (tek sütun, gruplu, tek kart stili, kilitli gri), Takımlar (resim + "Yakında!" + tek satır), Ayarlar (Ses/Müzik/Titreşim üç büyük kare, Dil, Gizlilik ve Destek). Hepsinde aynı üst bar ve alt çubuk.
10. **İçerik:** Başarı adları/koşulları `Texts.cs`'ten aynen (9 başarı). Bildirim izni sistemi yok → ayarlarda bildirim anahtarı yok, raporda.
11. **Teslim:** `secenekler.png` = satır başına Maze Out karesi | A | B (Ana ekran, Kit, Profil, Başarılar, Takımlar, Ayarlar); tek tek ekranlar `maket/A_*.png`, `maket/B_*.png`; `ONIZLEME_HAZIR.md`: "Zeyd A mı B mi seçecek" + PM'e sorular.
12. **Kendi kontrollerim:** her ekranı 3x büyütüp bak: yazı kutuya değmiyor (≥ 8 pt), ikon kutusuna oturuyor, kırpık yok, alt çubuk kenarları tam; Türkçe harf satırı. 64 px avatar okunurluğu.
13. **Eleştiri:** plan (bu dosya) + sonuç (`secenekler.png` ve maketler, Maze Out kareleriyle yan yana) Codex'e. Yeni oyuncu testi, dokunma ve yerleşim denetimi bu aşamada yok (kod ve build yok); raporda "ekip kısmen atlandı: neden".
14. **Dur:** commit + push `pm134-a`, `live/` ve `p134/` yayını yok.

## Eleştiriden sonra (PM_134_plan.md, 5 madde, hepsi KABUL)
15. Ana ekran iki düzen: Düzen 1 koridor + tablo + yanda Jigo; Düzen 2 Jigo ve iki Jiggle ortada, tablo arkada. Her ikisi A ve B.
16. Başarı kartının 4 hâli (tamamlandı-alınmadı / alındı / devam ediyor / başlanmadı); vurgu yalnız yeşil + altın.
17. Ayarlar: Ses açık, Müzik kapalı, Titreşim açık; kapalı = gri + kırmızı çizgi + "Kapalı".
18. Kör izleyici: ana ekran A ve B, 1x boyutta; "her simge ne açar, ne okunmuyor".
