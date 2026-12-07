# Olay sözlüğü: `attempt_logs.events` (PM_135)

Her deneme **tek satır**. `events` sütunu olayların dizisi. Her olay kısa bir dizi:

```
[t_ms, tür, parça, yön, x, y, a, b, g, think_ms, time_left, fuses, hold_ms, input]
  0     1    2      3   4  5  6  7  8     9         10        11      12      13
```

Sondaki boş (`null`) alanlar yazılmaz; okurken olmayan alan `null` sayılır.

| # | Alan | Anlamı |
|---|---|---|
| 0 | `t_ms` | Denemenin başından (start) bu olaya kadar geçen ms |
| 1 | `tür` | Olayın adı (aşağıdaki tablo) |
| 2 | `parça` | Parça numarası (seviyedeki sıra). -1: parça yok |
| 3 | `yön` | `L` sol, `R` sağ, `U` yukarı, `D` aşağı; `null` yok. `lesson_step`'te adımın metin anahtarı |
| 4–5 | `x`, `y` | Dokunulan nokta, **tahtaya göre 0–1** (sol üst 0,0; sağ alt 1,1), iki ondalık. Tahta dışına basılırsa 0'dan küçük ya da 1'den büyük olabilir. `null`: dokunma yok |
| 6–7 | `a`, `b` | Türe göre ek sayılar (aşağıda) |
| 8 | `g` | **Rehber bayrağı:** 0 serbest, 1 ders rehberi, 2 ipucu ekrandayken, 3 "mesela bunu kaydır" desteği ekrandayken, 4 dersin uygulama kısmı (serbest ama dersin içinde) |
| 9 | `think_ms` | `moves.think_ms` ile aynı: son gerçek hamleden (dokunma, gizlenme, başlama ve çıkış hariç) bu olaya kadar ms |
| 10 | `time_left` | O anda kalan süre (sn) |
| 11 | `fuses` | Bombalar: `parça:sayı;parça:sayı` (`moves.fuses`); bomba yoksa yazılmaz |
| 12 | `hold_ms` | `touch`: parçanın ne kadar tutulduğu |
| 13 | `input` | `exit`/`jam`/`tut`: `flick` (fiske) ya da `drag` (çekme) |

## Türler

`moves` tablosunda da olanlar (v_moves bunları açar; `move_no` bunları 0'dan sayar):

| Tür | Ne zaman | a | b |
|---|---|---|---|
| `start` | Deneme başladı | – | – |
| `touch` | Parçaya dokunuldu, hamle olmadan bırakıldı (ya da takıldı) | – | – |
| `exit` | Parça çıktı | sürükleme mesafesi (hücre) | sürükleme süresi (ms) |
| `jam` | Parça takıldı | sürükleme mesafesi (hücre) | sürükleme süresi (ms) |
| `tut` | Dersin istediği takılma (ZeydBot'un eski adı) | sürükleme mesafesi | süre |
| `scissors`, `wand`, `hammer`, `clock` | Booster kullanıldı | – | – |
| `pause`, `resume` | Duraklat / devam | – | – |
| `hide`, `show` | Uygulama arka plana gitti / geri geldi | – | – |
| `quit` | Bölümden çıkıldı | – | – |

Yeni (yalnız `attempt_logs`'ta):

| Tür | Ne zaman | parça / yön | a | b |
|---|---|---|---|---|
| `cancel` | Parça sürüklendi ama hamle olmadan bırakıldı (en az 0,15 hücre çekildi) | parça | sürükleme mesafesi (hücre) | süre (ms) |
| `hint_on` / `hint_off` | İpucu (ışıklı parça + şerit) göründü / kalktı | ipucunun parçası, yönü | – | – |
| `assist_on` / `assist_off` | "Mesela **bunu** kaydır" desteği (PM_133) göründü / kalktı | parça, yön | – | – |
| `lesson_step` | Ders adımı başladı / bitti | başlarken -1, biterken adımın parçası (sürükle/hata adımları); yön alanında adımın metin anahtarı (ör. `lesson_wand_try`) | 1 başladı, 0 bitti | adım sırası |
| `hammer_reject` | Çekiç reddetti | parça | 1 bomba, 2 kilit | – |
| `wand_region` | Değnek bölgesi seçildi | – | bölge (0 sol üst, 1 sağ üst, 2 sol alt, 3 sağ alt, 4 tüm tahta) | – |
| `chain_break` | Çekiç zinciri kopardı | zincirli parça | – | – |

## Satırın öbür sütunları

`row_id` (denemenin `plays.row_id`'si; tekrar gönderilirse yok sayılır), `player`, `device_id`, `session_id` (uygulama oturumu), `cohort`, `platform`, `app_version`, `content_version`, `level_id`, `level_version`, `lv`, `attempt`, `result` (`win`, `bomb`, `time`, `quit`; uygulama kapanırken açık kalan deneme `quit` ve `open = true`), `dur` (sn), `screen_w`, `screen_h` (pt), `cell_pt` (tahtada bir hücrenin pt boyu), `n_events`, `events`.

`events` boşsa (`null`) oyuncu ayrıntılı örneklemde değil (`log_detail_rate`).

## Örnek

```
[[0,"start",-1,null,null,null,null,null,0,0,38],
 [1830,"touch",5,null,0.62,0.41,null,null,0,1830,37,null,140],
 [1830,"jam",5,"R",0.62,0.41,0.84,190,1,1830,37,null,null,"flick"],
 [4100,"exit",5,"D",0.61,0.43,1.92,260,0,2270,35,null,null,"drag"]]
```

Okunuşu: başladı (38 sn); 1,8 sn sonra 5. parçaya tahtanın sağ ortasından dokundu; ders rehberi altında sağa fiskeyle itti, 0,84 hücre çekti, takıldı; 2,3 sn düşündü, aşağı 1,92 hücre çekerek çıkardı (serbest).

## Kod
- Biçim: `Assets/_Game/Core/Telemetry/EventLog.cs`
- Yazan: `Assets/_Game/Presentation/GameRoot.Log135.cs`
- Tablo ve görünümler: `docs/sql/023_attempt_logs.sql` (`v_moves`, `v_attempt_events`)
