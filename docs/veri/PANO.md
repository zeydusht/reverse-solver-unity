# Pano: nasıl okunur (PM_135 §4)

Görünümler `docs/sql/024_pano.sql`'de (hamle kaydı `023`). İkisi de **henüz uygulanmadı**: Zeyd "çalıştır" deyince uygulanır. Yalnız service role (Supabase'in SQL editörü, PM, Claude) okuyabilir; oyuncuların anahtarı (anon) okuyamaz. Hepsi Zeyd'in cihazlarını ve test adlarını (`excluded_players`, `excluded_devices`) dışarıda bırakır. Bir grubu seçmek için sorguya `where cohort = 'sl1'` ekle. Günler İstanbul saatiyle.

**Oyuncu** = bir cihaz (`device_id`). Eski web satırlarında cihaz kimliği yoksa oyuncu adı.

Kıyas kaynağı: GameAnalytics 2026 raporu (mobil oyunlar). D1 ortanca ~%22, en iyi %10 ~%40; D7 ortanca ~%4, en iyi %10 ~%12; D30 ortanca ~%0,7.

---

## `v_installs`: kurulumlar
Her oyuncu bir satır: kurulum günü, cohort, platform, sürüm. Kurulum günü iOS'ta `first_open` olayından, web'de ilk ziyaretten (ilk oyun satırı) gelir.
**Nasıl okunur:** "Pazartesi 40 kurulum" demek 40 yeni cihaz oyunu ilk kez açtı demek. Reklam ya da mağaza öne çıkarması olan günler burada sıçrar.
```sql
select install_day, count(*) from v_installs where cohort = 'sl1' group by 1 order by 1;
```

## `v_retention`: geri gelme (D1, D3, D7, D14, D30)
Her kurulum günü için: kaç kurulum, kaçı **tam** 1., 3., 7., 14., 30. gün geri geldi (klasik Dn), kaçı sonraki **herhangi bir** gün geldi (D1+).
**Nasıl okunur:** 100 kurulumdan 25'i ertesi gün açtıysa D1 = %25. Sektör ortancası ~%22, iyi oyunlar ~%40. D7 ortanca ~%4, iyi ~%12. `d7_open = false` olan günler henüz 7 gün dolmamış günlerdir, D7'leri eksik görünür: onları ortalamaya katma. Az kurulumlu günler çok oynar (10 kurulumda 1 kişi %10 eder); en az 100 kurulum biriktir, sonra yorumla.
```sql
select sum(installs) n, round(100.0*sum(d1)/sum(installs),1) d1, round(100.0*sum(d7) filter (where d7_open)/nullif(sum(installs) filter (where d7_open),0),1) d7
from v_retention where cohort = 'sl1';
```
**Hedef (PM önerisi):** D1 ≥ %30, D7 ≥ %8.

## `v_level_funnel`: bölüm bölüm bırakma
Her bölüm için: ulaşan oyuncu, **orada bırakan** (oynadığı son bölüm bu), kayıptan sonra bırakan, ilk denemede kazanma %, kazanana düşen deneme, kayıp türleri (bomba, süre, çıkış) ve **duvar** işareti (bırakma ≥ %10 ve ilk deneme kazanma < %50).
**Nasıl okunur:** Ulaşan sayısı bölüm bölüm azalır; bir yerde sert düşüyorsa orada bir sorun var. "Kayıptan sonra bırakan" yüksekse bölüm haksız ya da çok zor geliyor; "kazandıktan sonra bırakan" yüksekse oyuncu sıkılmış ya da bağlanmamış (pt1'de bırakan 46'nın 25'i buydu). `wall = true` olan bölüm ilk bakılacak yer. Not: yeni oyuncu hâlâ oynuyorsa "son bölümü" henüz son değildir; birkaç gün bekle.
```sql
select lv, level_id, reached, stopped_here, stopped_after_loss, first_try_win_pct, wall from v_level_funnel where cohort = 'sl1' order by lv;
```
**Hedef:** 10. bölüme ulaşan ≥ %60.

## `v_first_session`: ilk oturum
Her oyuncunun ilk oturumu: kaç dakika, kaç bölüm denedi, kazandığı son bölüm. Oturum = 30 dakikadan uzun ara verilmeden oynanan kısım.
**Nasıl okunur:** İlk oturum uzun olan oyuncular daha çok geri gelir (pt1'de D1 dönenler ilk gün 18,6 bölüme, dönmeyenler 12,7'ye gitmişti). Ortanca dakikaya bak, ortalamaya değil (bir kişi 2 saat oynarsa ortalamayı bozar).
```sql
select percentile_cont(.5) within group (order by minutes) as ortanca_dk, percentile_cont(.5) within group (order by last_won) as ortanca_bolum
from v_first_session where cohort = 'sl1';
```
**Hedef:** ilk oturum ≥ 10 dk (pt1'de toplam oyun ortancası 3,7 dk idi).

## `v_sessions`: günlük oturumlar
Oyuncu-gün başına oturum sayısı, toplam ve ortalama dakika.
**Nasıl okunur:** Bağlanan oyuncu günde 2–3 kez kısa kısa açar. Günde 1 oturum ve hep aynı uzunluk, oyunun "bir kere bakılıp bırakılan" bir şey olduğunu gösterir. Bulmaca oyunlarında oturum genelde 5–10 dk.
```sql
select gun, round(avg(sessions),2) oturum, round(avg(minutes),1) dk from v_sessions where cohort = 'sl1' group by 1 order by 1;
```

## `v_ads_daily`: reklamlar
Gün başına: reklam teklifi (gösterilen + hata + hazır değil), gösterilen, ödül verilen, hata, hazır değil, gelir (USD), reklam gören oyuncu.
**Nasıl okunur:** "Hazır değil" çoksa oyuncu reklam istediği anda reklam yok demek: kayıp gelir ve kötü deneyim. Gelir / gösterilen = gösterim başı gelir (eCPM / 1000). Günlük gelir / o günün oyuncusu = ARPDAU.
```sql
select gun, shown, rewarded, not_ready, revenue_usd from v_ads_daily where cohort = 'sl1' order by gun;
```

## `v_boosters`: booster kullanımı
Bölüm başına: deneme, ilk denemede booster kullanan, sonraki denemelerde kullanan, her booster'ın toplamı.
**Nasıl okunur:** Bir bölümde booster'ın çoğu ilk denemede kullanılıyorsa oyuncu bölümü zor görüyor; kayıptan sonraki denemelerde kullanılıyorsa booster "kurtarıcı" olarak çalışıyor (iyi). Hiç kullanılmıyorsa ya stok yok ya oyuncu booster'ı bilmiyor.

## `v_guided_share`: rehberli hamle payı
Bölüm başına hamlelerin (çıkış + takılma) rehber bayrağına göre dağılımı: serbest (0), ders (1), ipucu ekrandayken (2), "mesela bunu kaydır" ekrandayken (3), dersin uygulama kısmı (4).
**Nasıl okunur:** Model "insanın kendi seçimini" yalnız `g = 0` (ve 4) hamlelerinden öğrenir. Ders dışı bir bölümde `guided_pct` %20'yi geçiyorsa oyuncular ipucuna yaslanıyor: bölüm zor ya da ipucu çok erken geliyor. (Bu görünüm `attempt_logs` dolmaya başlayınca anlam kazanır.)

---

## pt1 sağlaması (PM'in elle hesabı ile)
`024`'teki tanımlar pt1 üzerinde salt okunur sorgu olarak koşuldu (7 Aralık 2026):

| Ölçü | PM | Görünüm | Fark |
|---|---|---|---|
| Oyuncu | 53 | 51 | 2 oyuncu `v_attempts`'ın filtresinde (test adı / dışlanan cihaz) |
| D1 / D3 / D7 | 7 / 4 / 0 | 7 / 4 / 0 | yok |
| 8. bölüme ulaşan | 34 | 33 | aynı 2 oyuncudan biri 8'e ulaşmış |
| 8–10'da bırakan | 13 | 12 | aynı oyuncu |

8. bölüm (S47, ilk bomba): ilk deneme kazanma %60,6, orada bırakan 4'ün 4'ü kayıptan sonra. 9. bölüm (S20) `wall = true` (bırakma %13,8, ilk deneme %37,9).
