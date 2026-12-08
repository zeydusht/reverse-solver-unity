# PM_137 §2 — ölçüm (önce / sonra)

**Ölçüt (§0.2):** WebGL 1×, şu yollarda 20 ms'yi geçen kare 0:
- yeni bölüm kazan → menü;
- oturumun ilk menüsü;
- çık / kaybet → menü.

iPhone son sözü söyler.

**Araç:**
- `node Tools/perf/gecis136.js <klasör> --local Builds/publish/br --cpu 1 --reps 5 --sessions S0,S1,S2,S4,S5,S6,S7 --sandik 5,15,20,30`;
- gerçek GPU'lu başsız Chrome;
- ölçü "sayfa" saatidir (rAF aralığı). Oyun saati geç/erken çiftlerini katlar, kareyi gizleyebilir.

**Hangi build:** ölçüm build 5'te. Build 6–11 yalnız ders kodunu değiştirdi (zincir kırmızısı, ders kutusunun yeri, "Harika!" zamanı); geçiş koduna dokunulmadı. p137'ye giden son build'de kısa bir kontrol koşusu yapıldı (aşağıda "Son build kontrolü").

**Veriler:**
- **Önce:** `docs/perf/pm136/sonra5/` (PM_136 son build).
- **Sonra:** `docs/perf/pm137/sonra/` + `sonra_run.txt` (PM_137 build 5, p137'ye giden build).

## Tablo (sayfa saati, tüm koşular)

| akış | önce en uzun (ms) | önce >20 / >33 | sonra en uzun (ms) | sonra >20 / >33 | not |
|---|---|---|---|---|---|
| **b_kazan_menu** (kazan → menü) | 41 | 15 / 9 | 23 | 2 / 0 | kalan 2 karede oyun kodu yok (aşağı bak) |
| **c_cik_menu** (çık → menü; S1'in ilki oturumun ilk menüsü) | 47 | 5 / 2 | 18 | 0 / 0 | menü dönüş işi 35 → 5–8 ms |
| **d_kaybet_menu** (kaybet → menü; S2'nin ilki oturumun ilk menüsü) | 50 | 3 / 2 | 20 | 0 / 0 | |
| **e_sandik_menu** (sandık → menü) | 43 | 10 / 4 | 33 | 2 / 1 | 1 karede kod yok, 1 karede `menu.cards` 5.4 ms |
| b_kazanma (ilk kazanma ekranı) | 123 | 1 / 1 | 18 | 0 / 0 | ısınma bölüm içinde bitiyor |
| e_kazanma_sandik (ilk sandık ekranı) | 124 | 3 / 1 | 18 | 0 / 0 | |
| g_sekme (sekme dokunuşu; S7 = bölümden hemen sonra Koleksiyon) | 61 | 8 / 6 | 40 | 1 / 1 | S7'de 34–61 → 17 / 40 / 18 |
| **g_sekme, S7** (bölümü kazan → menü görünür görünmez Koleksiyon; plan maddesi 6) | 37.8 / 60.9 / 33.3 | 1 / 4 / 3 (toplam 8) | 18.1 / 40.1 / 17.7 | 0 / 1 / 0 (toplam 1) | 3 tekrar; hedef 0 kare > 20 ms, 1 kare kaldı |
| e_sandik_odul | 39 | 1 / 1 | 17 | 0 / 0 | |
| g_pencere / g_pencere_kapat | 17 / 17 | 0 / 0 | 17 / 17 | 0 / 0 | |
| a_menu_bolum (menü → bölüm, ölçüt dışı) | 210 | 38 / 4 | 81 | 37 / 9 | StartLevel'a dokunulmadı (§2) |

**Oturumun ilk menüsü:**

| yol | önce | sonra |
|---|---|---|
| S1 1, çık → menü | 46.5 ms (>20: 5) | 17.8 ms (0) |
| S2 1, kaybet → menü | 49.5 ms (>20: 3) | 20.0 ms (0) |

## Kalan >20 ms kareler

| koşu | sayfa | oyun kodu o karede | yorum |
|---|---|---|---|
| S5 2 b_kazan_menu | 20.2 | yok | |
| S5 3 b_kazan_menu | 22.5 | yok | |
| S4 1 e_sandik_menu | 33.3 | yok (oyun saati 18) | |
| S4 2 e_sandik_menu | 32.5 | `menu.cards` 5.4 | sandıktan gelen resmin Koleksiyon kartı |
| S7 2 g_sekme | 40.1 | `menu.cards137` 7.3, toplam update 10.6 | bölüm kısa olduğu için resimler bölüm içinde geri yüklenemedi, dokunuşta yüklendi |

**Kodsuz karelerin nedeni:**
- Chrome izi alındı (`--iz`, `Tools/perf/iz_oku.js`).
- Bu karelerde hiçbir iş parçacığı meşgul değildi; GPU işleminde "Swap throttled" görüldü.
- Yani başsız Chrome'un sunum kısması bunlar, oyunun işi değil.
- Aynı tür kareler önceki ölçümde de vardı.
- Bunu ancak iPhone kesinleştirir.

## Bellek (§2.1: +40 MB'ı geçerse raporla)

Ölçüm: Unity Profiler toplam ayrılmış bellek, bölüme girdikten 4 sn sonra.

| durum | toplam | nesne |
|---|---|---|
| menü saklı (`sonra`) | 49.4–51.7 MB | 339–408 |
| menü saklı değil (`&menucanli=0`, `bellek_kapali`) | 48.0–51.7 MB | 163–179 |

- **Fark:** en çok +1.5 MB ve ~+230 nesne. Sınır olan 40 MB'ın çok altında.
- Resimler menü saklıyken yeniden yüklenmez (`Hold137`), bu yüzden doku belleği de artmaz.

## Ne yapıldı (§2)

- **Menü bölüm sırasında saklanıyor:** ekran dışına alınıyor; dönüşte yalnız değişen parçalar güncelleniyor (ilerleme, yıldız, kartlar).
- **Oturumun ilk menüsü bölüm içinde, sessiz karelerde dilim dilim kuruluyor.** Gerekçe: oturum bir bölümle açıldığında menü yoktu.
- **Koleksiyon sekmesi:**
  - Resimler bölüm içinde dilim dilim geri yükleniyor.
  - Sekmeye dokunulmadıysa kart yenilemesi menüde sakin bir kareye erteleniyor.
- **İlk kazanma ve sandık ekranı:** gereken bütün resimler bölüm içinde ısıtılıyor (kazanma başlığı, ödül parıltısı, konfeti, sandık fırçası, Jiggles/Kupa resimleri).
  - Isınma, oyuncu 0.25 sn dokunmayınca ve 0.1 sn sakin kalınca kare başına bir resimle ilerliyor.
  - Böylece kısa bölümlerde de bitiyor.
- **Kazanma ekranındayken menü işi yapılmıyor** (önceden sayfa kurulumu 98–109 ms kare yapıyordu).
- **StartLevel yeniden yazılmadı.** Saklama, dünyayı yeniden kuran `Build` adımında yapılıyor: eskiden yok edilen menü dünyası artık ekran dışına taşınıyor.

## Bilinen

- S4 (bölüm 25) ve S6 (bölüm 6) bazı tekrarlarda zaman aşımına düştü.
  - Bunlar ders bölümleri; ölçüm botu dersi oynayamıyor.
  - PM_136'da da aynıydı; gerileme değil.
- S7'deki 268–311 ms "hamle" kareleri botun kendi bekleme anları: oyun kodu 0–3.6 ms. Önceki ölçümde de 130–260 ms vardı.
- Bölüm içinde sessiz karelerde 50–78 ms'lik kareler var: ısınma (`warm.win` 3–5 ms) ya da resim çözme ile birlikte gelen GC. Oyuncu dokunmuyorken oluyor; ölçüt yolu değil.

## Son build kontrolü (build 12, p137'ye giden)

**Koşu:**
- `gecis136.js docs/perf/pm137/son12 --cpu 1 --reps 3 --sessions S0,S1,S2,S4,S5,S7 --sandik 5,15,20,30`, 83 ölçüm, 14 dk.
- Günlük: `son12_run.txt`.

| akış | build 5 en uzun / >20 | build 12 en uzun / >20 | o karede oyun kodu |
|---|---|---|---|
| b_kazan_menu (kazan → menü) | 23 / 2 | 38.6 / 1 (9 koşunun 8'i 0) | yok: oyun saati 19, rAF bir vsync atladı |
| c_cik_menu (çık → menü, S1'in ilki oturumun ilk menüsü) | 18 / 0 | 19.3 / 0 | |
| d_kaybet_menu (S2'nin ilki oturumun ilk menüsü) | 20 / 0 | 20.4 / 1 | menü dönüşü 8.2 ms (oturumun ilk menüsü) |
| e_sandik_menu | 33 / 2 | 37.5 / 2 | 1'inde yok (oyun 18), 1'inde `menu.cards` 5.2 |
| g_sekme (S7: kazan → menü görünür görünmez Koleksiyon) | 40 / 1 | 19 / 0 (15/15) | |
| b_kazanma / e_kazanma_sandik (ilk ekranlar) | 18 / 0 | 17 / 0 ve 20 / 1 | |

**Sonuç:**
- Build 12 geçişlerde build 5 ile aynı sınıfta. Koleksiyon dokunuşu daha iyi.
- Kalan >20 ms karelerin çoğunda oyun kodu yok: başsız Chrome'un sunum kısması (bkz. "Kodsuz karelerin nedeni").
- Kodu olan iki kare var:
  - kaybet → menü 20.4 ms;
  - sandık → menü 27.6 ms.
- Ölçütün son sözü iPhone'daki `perf` satırları.
