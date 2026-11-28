# Oyuncu modeli: segmentler, bırakma, yaşam boyu değer (27 Kasım 2026)

**Zeyd'in sorusu:**
- Oyuncuları gruplara ayırabilir miyiz (becerikli / değil, çok harcayan / az)?
- İlk 7 bölümdeki davranıştan oyuncunun ne kadar iyi olduğunu, kaç bölüm oynayacağını, ne kadar kazandıracağını tahmin edebilir miyiz?
- Zaman kohortlarını (ör. "Mayıs kullanıcıları") davranışa göre alt gruplara bölmek mantıklı mı?

**Kısa cevap:**
- Evet, mobil oyun şirketleri bunu yapıyor (pLTV, churn tahmini, oyuncu kümeleme).
- Ama pt1 verisi iki ayrı şey gösterdi:
  1. **Beceri** erken ölçülebiliyor ve kalıcı.
  2. **Ne kadar kalacağı** ise beceriden değil, takıldığı duvarlardan ve ölçemediğimiz motivasyondan geliyor.
- Bu yüzden tek bir "oyuncu puanı" yerine iki eksen (beceri × bağlılık) ve anlık risk gerekiyor.

Kod: `Tools/model/oyuncu/` (`build_players.py`, `analiz.py`, `make_oyuncu_excel.py`). Sayılar: `Tools/model/out/oyuncu_analiz.json`. Excel: `docs/model/RS_Oyuncu_Modeli.xlsx`.

## 0. Veri
- **pt1:** 51 oyuncu (test hesapları hariç), 40 bölüm, 1.262 deneme, ~30 bin hamle. 3–17 Kasım.
- **Kim tutuldu:** 51 oyuncunun 46'sı 3. bölümü, 35'i 5.'yi, 31'i 7.'yi, 23'ü 10.'yu geçti. 7'si 40'ı bitirdi. Ertesi gün dönen (D1): 7.
- **Sansür (censoring):**
  - 40'ı bitiren "bırakmadı", içerik bitti.
  - Test bitiminde hâlâ oynayan da bırakmış sayılmadı.
  - Bırakma analizleri bunu hesaba katıyor (Periáñez vd. 2016: churn sansürlü bir veri sorunudur).
- **Uyarı:** pt1 arkadaş testi. Reklamla gelen yabancı oyuncular farklı davranabilir. Buradaki her sonuç soft launch verisiyle yeniden sınanmalı.

## 1. Oyuncu ne zaman bırakıyor? (en güçlü bulgu)

| Durum | Bölüm-oyuncu | Orada bırakan | Oran (%95 aralık) |
|---|---|---|---|
| Bölümü ilk denemede geçti | 482 | 20 | %4,1 (2,7–6,3) |
| Kaybetti ama sonra geçti | 195 | 3 | %1,5 (0,5–4,4) |
| Kaybetti ve hiç geçemedi (takıldı) | 31 | 19 | **%61 (44–76)** |

- **Kaybetmek bıraktırmıyor.** Kaybedip sonra geçenler en az bırakan grup. Bu, senin "zor ama düşündüren bölüm" fikrini destekliyor: mücadele edip kazanmak oyuncuyu tutuyor.
- **Bıraktıran şey, geçilemeyen duvar.**
- **Bölüm hunisinde duvarlar:**
  - 3–4. bölüm (S43 kilit dersi, S06'nın dar süresi);
  - 8–10 (S47 ilk çift bomba, S20 7'lik fitil, Z24 zincir dersi);
  - 13 (S34, dar bomba payı);
  - 25 (S35, ezber merdiveni).
- Bunların bir kısmı p22/sl100'de zaten değiştirildi (ör. S20, S28). Yani **"kaç bölüm oynar" sorusunun ilk kaldıracı oyuncu tahmini değil, duvarları düzeltmek.**

## 2. Beceri kalıcı mı? Evet

İlk 5 bölümdeki davranış ile 6. bölümden sonraki başarı (bölüm zorluğuna göre düzeltilmiş), n = 31:

| Erken özellik | Sonraki başarı (rho) | p |
|---|---|---|
| İlk denemede kazanma | +0,43 | 0,015 |
| Bölüm başına deneme | −0,41 | 0,020 |
| Çıkış başına süre (yavaşlık) | −0,41 | 0,023 |
| Düşünme süresi | −0,32 | 0,082 |
| **Kendi söylediği bulmaca deneyimi** | −0,15 | 0,45 |

- İlk 7 bölümle ölçünce çıkış süresi daha da güçlü: −0,56, p = 0,006.
- **"Bulmaca oynar mısın?" anketi hiçbir şeyi tahmin etmedi.** Ankete değil davranışa bak.

## 3. Beceri "kaç bölüm oynar"ı söylüyor mu? Hayır (pt1'de)
- Erken özelliklerin hiçbiri oyuncunun ulaştığı bölümü anlamlı tahmin etmedi.
  - C-index 0,50–0,60. 0,5 yazı-turaya eşit.
  - Spearman −0,18 ile +0,26 arası.
- Tek istisna, "erken takılma çok → daha uzun oynadı" (+0,35, p = 0,035). 14 testten biri olduğu için şans eseri olabilir.
- Hız, oturum düzeni ve başlama saati de ömrü söylemedi.
- **Denediğim yapısal model başarısız oldu.** Kurgu: beceri × bölüm zorluğu → takılma → bırakma. Bir-oyuncu-dışarıda sınavda C-index 0,35, rastgeleden kötü.
  - **Düzeltme (27 Kasım gecesi, `TAHMIN_MODELI.md` bölüm 5):** bu sınav türü yapay olarak düşük skor veriyor; hiçbir şey bilmeyen model 0,02 aldı. Doğru (katlı) sınavla pt1'de 7. bölümden ömür tahmini ~0,5: işe yaramıyor, ama "ters çalışıyor" değil.
  - Sebep: düşük becerili oyuncu daha çok takılmıyor, daha çok deniyor. Kimin takılıp bıraktığını beceri değil, sabır ve motivasyon belirliyor; bunları ilk 7 bölümde ölçemiyoruz.
  - Bu bir sonuç: mantıklı görünen bir teori veride tutmadıysa bırakılır.

**Sonuç: iki ayrı eksen var.**
- **Beceri:** ölçülebilir, kalıcı. Zorluk ayarı için kullanılır.
- **Bağlılık:** pt1'de erken ölçülemedi. Soft launch'ta ölçülecek sinyaller:
  - ilk gün oturum sayısı;
  - ilk gün oynanan bölüm;
  - ertesi gün dönüş;
  - ödüllü reklamı kabul edip etmemesi.

## 4. Kümeler (ders: Lecture 2 ve Han, bölüm 10)
- **Özellikler:** ilk 5 bölümde ilk denemede kazanma, bölüm başına deneme, çıkış süresi, düşünme süresi, takılma. Hepsi standartlaştırıldı.
- **Küme eğilimi (Hopkins):** 0,735. Aynı boyutta rastgele veride 0,49, %95 üst sınır 0,52. Gerçek bir yapı var.
- **k-means:** k = 2 en dengeli: silhouette 0,40, kararlılık ARI 0,95. Oyuncuların %80'iyle yeniden kümeleyince hep aynı gruplar çıktı. k = 3–4'te silhouette biraz artıyor ama kararlılık düşüyor ve 3–4 kişilik kümeler çıkıyor.

| Küme | Oyuncu | İlk deneme kazanma | Bölüm başına deneme | Takılma / çıkış | Ortanca bölüm | 40'ı bitiren |
|---|---|---|---|---|---|---|
| Akıcılar | 22 | %100 | 1,00 | 0,28 | 13 | 4 |
| Deneyerek ilerleyenler | 13 | %79 | 1,29 | 0,53 | 17 | 3 |

- Kümeler becerice ayrışıyor, ömürde ayrışmıyor. Bölüm 3'teki iki eksen bulgusunun aynısı.
- **Dürüst not:** k = 2 ayrımı büyük ölçüde "ilk 5 bölümde hiç kaybetti mi" sorusu. Bu da çoğunlukla 4. bölümün (S06) süre duvarından geliyor. Soft launch'ta bölümler değişince kümeler yeniden kurulmalı.

## 5. Anlık risk (canlı model)
- **Soru:** oyuncu bir bölümü kaybetti. Şimdi bırakır mı?
- **Model:** lojistik regresyon, 597 kayıp, 31 bırakma. Özellikler: deneme numarası, kayıp türü, bölüm zorluğu, oyundaki ilerleme.
- **Sınav AUC:**
  - oyuncu dışarıda 0,88;
  - bölüm dışarıda 0,89.
  - Yalnız "oyunun başında mı" bilgisi 0,79 veriyor. Yani riskin çoğu "erken bölümde ilk kayıp" anında.
- **Kayıp türüne göre bırakma:**
  - bölümden menüye çıkma %12;
  - süre bitmesi %4,5;
  - bomba patlaması %1,2. Bomba ölümü oyuncuyu "bir daha" dedirtiyor.
- **Kullanım:** risk yüksekken ipucu, +30 sn ya da cesaret mesajı. Önce A/B testiyle denenmeli.
- **Geri besleme uyarısı** (guest lecture: tahmin döngüsü): müdahale davranışı değiştirir, model yeniden eğitilmeli.

## 6. Para: reklam LTV'si
- **Varsayım:** pt1 oyuncuları sl100 reklam kurallarıyla oynasaydı. Kurallar:
  - geçiş reklamı 12. bölümden sonra her 3 kazançta bir;
  - R1 süre bitince;
  - R2 kazanınca;
  - R4 menü hediyesi.
- **eCPM varsayımı:** geçiş 2,5 $, ödüllü 5 $. Appodeal 4. çeyrek 2024: Orta Doğu iOS ödüllü ~8,4 $, geçiş ~3,3 $. Türkiye için daha düşük tuttum.
- **Kabul oranları:** R1 %35, R2 %10, R4 0,3/gün.
- **Sonuç:**
  - oyuncu başına ortalama ~0,017 $ (≈ 0,68 TL), ortanca 0,008 $;
  - en iyi %20 oyuncu gelirin %63'ünü getiriyor;
  - gelir ile oynanan bölüm arasında rho 0,96.
- **Anlamı:**
  - Reklamlı bulmacada LTV ≈ oynanan bölüm × bölüm başına reklam.
  - "Çok harcayan" segmenti burada "çok oynayan"dır.
  - IAP gelince ayrı bir eksen olur: harcayan azınlık. Google'ın ZILN modeli (sıfır + log-normal) tam bunun için.
- **Excel'de** varsayımları değiştirince oyuncu başı gelir ve "ödenebilecek en yüksek CPI" güncelleniyor.

## 7. Kohort mu segment mi?
- **Kohort = ne zaman / nereden geldi (sabit).** Kurulum haftası, kaynak.
  - iOS'ta kişi bazında kaynak yok. ATT izni olmadan reklam kaynağı yalnız toplu SKAN raporuyla geliyor: 0–2, 3–7, 8–35. gün pencereleri.
- **Segment = nasıl davranıyor (öğrenilir, değişebilir).** Beceri (Akıcı / Deneyerek), bağlılık (D0 oturum, D1 dönüş), reklam tavrı (ödüllü kabul eden / etmeyen).
- **Doğru tablo ikisinin çarpımı:** "Mayıs kohortu × Akıcılar" gibi. Kohort içi segment payları değişirse oyun ya da edinme kaynağı değişmiş demektir.

## 8. Yol haritası (gerçekçi)

| Aşama | Veri | Ne yapılır | Yöntem |
|---|---|---|---|
| 0, şimdi | pt1, 51 oyuncu | Duvarları düzelt, segment tanımları, ölçüm eksikleri | Bu belge |
| 1, soft launch | 100–150 kurulum | Huni, D1/D7, reklam kabul oranı, gerçek eCPM. Kohort LTV eğrisi (gün gün kümülatif gelir / kurulum). Segmentler betimsel | Elle analiz, SQL görünümleri |
| 2 | ~600+ kurulum, ≥ 4 hafta (sahte dünya öğrenme eğrisi, `TAHMIN_MODELI.md`) | Kişi bazında tahmin: beceri (Elo), kaç bölüm, kaç TL; 7. bölüm ve 3. gün noktaları | Tehlike modeli + reklam kuralları (`Tools/model/oyuncu/tahmin/`), zaman bölmeli sınav (eski haftalarla eğit, yeni haftada sına) |
| 3 | büyüyünce | Değer bazlı reklam teklifi, segmente özel teklif, dinamik zorluk | Bağlamsal haydut (Sutton & Barto 2.9), A/B |

**Neden şimdi kişi bazında pLTV yok:**
- 150 kurulumda gelir dağılımı çok çarpık. En iyi %20 gelirin %63'ü.
- Yüksek değerli oyuncu çok az. Model ezberler (Ders 3).
- Sektör de pLTV'yi binlerce oyuncuyla, haftalarca gerçek gelir biriktirdikten sonra kuruyor.

## 9. Kaynaklar
- TU/e 1BM110: Lecture 2 (kümeleme, standartlaştırma, silhouette, alan bilgisiyle doğrulama), data preprocessing (log ölçek, z-skor), Lecture 4 (zaman serisinde rastgele bölme yapılmaz), guest lecture (sınıflandırma + Shapley, kesinlik/duyarlılık eşiği, tahmin döngüsü).
- Han, Kamber, Pei, bölüm 10 (Hopkins, küme sayısı, silhouette) ve 8.6.5 (dengesiz veri).
- Sutton & Barto, 2.9 (bağlamsal haydut).
- Drachen vd. 2012, *Guns, swords and data*: oyuncu davranışı kümeleme.
- Periáñez vd. 2016: mobil oyunlarda churn, sansürlü veri ve hayatta kalma analizi.
- Wang, Liu, Miao 2019 (Google): ZILN, sıfır + ağır kuyruklu LTV.
- Sifa vd. 2018: freemium oyunlarda LTV, SMOTE.
- Pocket Gems: 7. günde 180 günlük LTV tahmini.
- Google AdMob: gösterim düzeyinde reklam geliri (OnAdPaid, USD).
- Appodeal eCPM raporu, 4. çeyrek 2024.
- SKAdNetwork 4 pencereleri (Adjust, AppsFlyer).
