# 41–100 Tasarım Kitabı (28 Kasım 2026)

Bu kitap, soft launch'ın 41–100. bölümlerinin yeniden tasarımında kullanılan kuralları anlatır. Kurallar araştırmaya ve kendi ölçümlerimize (PM_47 hikâye eğrisi, model v3.1) dayanıyor. Üretici bu kurallarla çalışır (`Tools/model/rsmodel/odul_v4.py`, `run_gen2.py`). Son karar oyuncunun elinde: her aday insan denemesinden ve soft launch ölçümünden geçer.

## 1. Neden 41–100, neden 1–40 değil
- **41–100 aceleyle yapıldı.** Model v3.1'e göre çoğu rolüne uymuyor: normal bölümlerin tahmini %88, hedef %65–80. Ayrıca 7 rol çelişkisi var.
- **Zaman var.** Oyuncular bu bölümlere birkaç gün sonra geliyor: pt1'de 40. bölüme ulaşan %12, sahte sl1 hunisinde %17.
- **1–40 korunur.** İlk günün deneyimi ve öğrenme dönemi bunlar. En çok oyuncuyu bunlar alır, veriyle birkaç günde ölçülür; tahminle değil veriyle ayarlanır.

## 2. Oyuncu ne hisseder: üç katman

### 2.1 Bölümün içinde (birkaç dakika)
İyi bir bölüm kısa bir hikâyedir:
1. **Açılış:** seçenek bol, oyuncu rahat; "nereden başlasam?"
2. **Gelişme:** bomba yaklaşır, tahta daralır.
3. **Darboğaz:** tek doğru yol kalır; "aha, şu parça!"
4. **Doruk:** son saniye ya da son pay.
5. **Çözülme (çığ):** son parçalar hızla akar, rahatlama.

Dayanaklar:
- **İlgi eğrisi** (Jesse Schell): bir kanca, dinlenmelerle kesilen artan ilgi, en ilginç anı sonda büyük final. Eğri fraktal: oyunun bütünü de, tek bir bölüm de aynı biçimi taşır ([Lens of the Interest Curve](https://gamefroot-developer.gitbooks.io/jesse-schell-the-art-of-game-design-lenses-1-to-1/content/061.html)). Mobil bulmacada her bölüm benzer bir ilgi yayı taşımalı ([Karrs, Storm8](https://gamedeveloper.com/design/the-player-s-progress-designing-levels-for-mobile-puzzle-games)).
- **Zirve-son kuralı:** oyuncunun bir oyunun zorluğunu nasıl hatırladığı, en yoğun an ve son anlardan güçlü etkileniyor. Keyif ve tekrar oynama isteği üzerindeki etki ise karışık ([Gutwin vd., CHI 2016](https://dx.doi.org/10.1145/2858036.2858419)). Bizde: bölüm sıkıcı bir son parçayla değil, akışla bitmeli.
- **Neredeyse kazanma:** Candy Crush deneyinde kıl payı kaybetmek düz kayıptan daha uyarıcı ve en sinir bozucu sonuçtu; ama devam isteğini en çok artıran da oydu ([Larche, Musielak, Dixon 2016](https://www.ncbi.nlm.nih.gov/pmc/articles/PMC5445157/)). **Sorumluluk:** bunu ölçülü kullanırız. "Az kalmıştı" anları gerçek olmalı; oyuncuyu kandıran sahte yakınlık yok. Aynı çalışma bu anların oyuncuyu niyetinden uzun oynatabileceğini de söylüyor.
- **"Aha":** iyi bulmaca zor ama adildir. Çözüm deneme yanılmayla değil, akıl yürütmeyle bulunur ve sonradan "baştan beri oradaydı" hissi verir ([bugnet](https://bugnet.io/blog/how-to-design-puzzles-players-feel-smart-solving)). "O anı yakaladığımızda kendimizi zeki hissederiz, bu da eğlencelidir" ([Fernández-Vara, MIT](https://cms.mit.edu/clara-fernandez-vara-gamasutra)).

### 2.2 On bölümlük grupta (bir oturum, bir gün)
- **Testere dişi:** zorluk rampa gibi değil, dişli çıkar. Artan zorluk nefeslerle kesilir; yeni mekanik ustalık seviyesinin altında tanıtılır, sonra tırmanışa katılır ([bugnet](https://bugnet.io/blog/difficulty-curves-how-to-get-them-right)).
- **Akış:** beceri ile zorluk eşleşince oyuncu zamanı unutur. Düz eğri sıkar, dik eğri bunaltır ([Abratabia](https://www.abratabia.com/game-design/difficulty-curves.php)).
- **Dört adım (kishōtenketsu):** Nintendo'nun bölüm tasarımı: tanıt, geliştir, ters köşe, sonuç ([MCV](https://www.mcvuk.com/development/video-nintendos-level-design-secrets-in-four-steps)). Önce güvenli bir yerde tanıtılır, sonra farklı biçimlerde geliştirilir ([Kitsune](https://kitsunethegame.blogspot.com/2016/03/kishotenketsu-nintendo-formula-for.html)).
- **Royal Match:** her 10 bölümden sonra bonus bölüm ya da mini oyunla rahatlama ([vaka çalışması](https://medium.com/@abhisekh.nath11/case-study-on-royal-match-by-dream-games-80ebc8b8d877)); ilk zor bölüm 39'a kadar bekletiliyor ([Gamigion](https://www.gamigion.com/why-does-royal-match-wait-22-levels-to-introduce-their-first-live-op/)).

### 2.3 Oyunun tamamında (haftalar)
- **Hafif meta hikâye:** Royal Match yıldızlarla oda süslemeye dayanan sade bir metayla oyunun özüne odaklanıyor ([Naavik](https://naavik.co/digest/why-dream-games-success-is-a-challenge-to-replicate/)). Bizde hikâye var (`docs/HIKAYE.md`): Kont, Jiggle'ları yapboz yapıp çerçeveletiyor ve şatosunun koridoruna asıyor; oyuncu uyanan Jiggle olarak tabloları söküp hepsini kurtarıyor. Her bölüm bir tablo, her kurtarma sürüye katılan Jiggle'lar, profilde kurtarılan parça sayacı (100 / 500 / 1000 kilometre taşları).
- **Yetkinlik:** oyunların çekiciliği yetkinlik, özerklik ve ilişki ihtiyaçlarını karşılamalarından geliyor ([Ryan, Rigby, Przybylski 2006](https://link.springer.com/content/pdf/10.1007%2Fs11031-006-9051-8.pdf)). Yetkinliği engelleyen oyunlar sinir ve saldırganlığı artırıyor ([Przybylski vd. 2014](https://acuresearchbank.acu.edu.au/item/883v3/competence-impeding-electronic-games-and-players-aggressive-feelings-thoughts-and-behaviors)). Bizde: kayıp "şans" değil, "benim hatam, bir daha" hissi vermeli.

## 3. Plan: Kont'un şatosunda 6 salon
Koridor (menü) bölüm haritasıdır; 41–100 koridorun altı salonu olur. Her salon 10 bölüm. Rol deseni PM_82'den, adımlar dört adımlı yapıdan:

| Slot | Rol | Adım | Ne hissettirir |
|---|---|---|---|
| x1 | kombo | **tanıt** | salonun yeni oyuncağı, düşük riskle |
| x2–x3 | normal | **geliştir** | oyuncak farklı biçimlerde |
| x4 | zor | **ilk sınav** | salonun ilk gerilimi |
| x5–x8 | normal | **ters köşe** | yeni oyuncak + eski engeller birlikte |
| x9 | çok zor | **doruk (kasa)** | salonun kasası, en büyük gerilim |
| x0 | nefes | **sonuç** | kurtarma kutlaması, kısa ve keyifli |

| Grup | Salon (isim önerisi) | Yeni oyuncak | Üretici kartı |
|---|---|---|---|
| 41–50 | Kilitli Salon | kilitli parçalar | kilit en az 1 |
| 51–60 | Mühürlü Salon | kapalı kenarlar (duvar) | duvar en az 2 |
| 61–70 | Bomba Atölyesi | birden çok bomba yarışı | bomba +1 |
| 71–80 | Saat Kulesi | süre baskısı | saniye / hamle −0,2…−0,3, bomba −1 |
| 81–90 | Aynalı Galeri | bomba + kilit birlikte | kilit ve bomba en az 1 |
| 91–100 | Kont'un Kasası | hepsi birden, final | bomba +1, duvar en az 1 |

Salon isimleri öneri; Zeyd ve sanat ekibi değiştirebilir. Sanatla bağ: her slot **kendi tablosunda** (resmi, parça şekli) yeniden tasarlanır. Resimler, ızgara, zincirler ve oyundaki yer değişmez. Değişenler engeller (bomba ve fitili, kilit ve sayacı, duvar), süre ve bölüm başına ortalama 1–2 tırnak (parça kesiminin girinti / çıkıntı yönü).

## 4. Bölüm içi eğri: evin kuralları ödülün içinde
Bu kitap, evin kitabının üstüne kurulu: `docs/BOLUM_TASARIM_KITABI.md` §0 (hikâye kartı), §C (K1–K12), §D (dört adım) ve eleştirmen ajanının kuralları (`Tools/ajan/ELESTIRMEN.md`, eşikler `tip_varsayilan.json`). Zeyd'in sorduğu "psikoloji ajanı" bu eleştirmen.

**Seçenek** = o an çıkarılabilen ve kazanmayı açık bırakan parça. Çözüm yolu boyunca her adımda sayılır (`rsmodel/egri.py`). Oyunumuzda yanlış hamle yalnız bombadan doğar (kitap D2.1): bomba yokken her çıkarılabilen parça seçenektir.

| Kural | Ölçü | Hedef (nefes / normal, kombo / zor / çok zor) | Kaynak |
|---|---|---|---|
| R03 açılış hediyesi | ilk 3 adımdaki en az seçenek | ≥ 3 / ≥ 3 / ≥ 2 / ≥ 2 | K4 |
| R04 boğaz uzunluğu | en uzun art arda tek seçenek | ≤ 1 / 2–4 / 5–10 / 5–10 | K3, Zeyd'in en sevdiği an ("çok parça görünür, ilerleten tek parça, birkaç kez arka arkaya") |
| R05 boğaz sayısı | en az 2 adımlık tek seçenek blokları | 0 / ≥ 1 / ≥ 1 / ≥ 1 | K2 |
| R06 göreli çığ | son %30 adımda seçenek / kalan parça | ≥ 0,35 / ≥ 0,35 / muaf / muaf | K2, SET40 medyanı 0,42 |
| R07 ilk hamle tuzağı | ilk hamlede kaybettiren seçenek payı | ≤ %30 | K4 |
| R09 fitil | her fitil < adım sayısı | hepsi | bomba sert kuralı |
| R17 az kala kayıp | zor bölümde kaybedenlerin kalan parça medyanı | — / — / ≤ %20 / ≤ %20 | K7 (BO-278), yakın kaçış araştırması |
| R14 kalan süre | kazananların kalan süre medyanı | %30–45 / %15–30 / %0–10 / %0–5 | K6; **danışma** (aşağıda §7) |

Bunlara ek olarak ödülde:
- **Zorluk kapısı:** tahmin slotun PM_82 bandına ne kadar yakınsa o kadar puan (§5).
- **Son saniye ve az kalmıştı:** kazanırken sürenin son %15'i, kaybederken parçaların son %10'u. Tavanlı ve kapıya bağlı: kolay bölüm "heyecanlı" diye puan almaz (ödül v1'in kandırılma dersi).
- **Cezalar:** erken ölüm (ilk çeyrekte); zor / çok zorda kaybın %40'tan fazlası süreden (bomba bölümü bombadan kaybettirir); bombaların ortadaki 3×3'te toplanması; 1–40'a ve diğer adaylara benzerlik.

**v4'ten v4.1'e (aynı gece).** v4 ödülü bu kuralların bot izlerinden yapılmış vekillerini kullanıyordu ve "aha"yı tek başına duran dar an saydı. Eleştirmen v4'ün 60 bölümünden 39'unu reddetti: normal bölümlerin çoğunda boğaz yoktu, zor bölümlerde kayıp erkendi. Kitapta Zeyd'in sevdiği an tek başına bir an değil, **kısa bir boğaz** (2–4 adım). v4.1 kitabın ölçüsünü doğrudan kullanır. Her kural kalınca 1,2–2 puan ceza. Zorluk bandı kesin kapı: bandın dışındaki aday banttaki her adaydan geride (önce bant, sonra kurallar, sonra keyif). Boğaz yalnız son %30'dan (çığ bölgesinden) önce sayılır; sondaki zorunlu sıra düğüm değil (DERS_NOTLARI 39–40).

## 5. Zorluk hedefleri (PM_82, ilk denemede kazanma)
- Nefes ≥ %85; kombo ve normal: 20'den 100'e %75–85'ten %65–75'e iner; zor %35–50; çok zor %20–30.
- Tahmin, üretimdeki v3 botunun **bölümün kendi slotundaki** deneyimiyle ve v3.1 kalibrasyonuyla yapılır (gen1'in hatası burada düzeltildi).

## 6. Kabul testleri: bir aday ne zaman geçer
1. **Çözülebilir:** geometrik çözüm var; bombalıysa bombaya öncelik veren akıllı oyuncu kazanıyor.
2. **Zorluk:** seçimden bağımsız 400 oyunluk ölçümde tahmin bandın içinde (dışındaysa "sınırda" diye işaretlenir).
3. **Eleştirmen (psikoloji ajanı):** bölüm 4'teki kurallardan hiçbiri KALDI değil (R14 ve K1 danışma). Vekil ölçer `elestirmen_lite.py`; resmi ölçer Unity'deki `HikayeEgrisi` (PM_120).
4. **Hikâye kartı:** her bölümün kartı ölçümden yazılır (`denemeler/gen2_kartlar.md`, kitap §0 şablonu). Kart elle doldurulmaz; kartla bölüm arasında çelişki olamaz.
5. **İnsan denemesi:** Zeyd, mümkünse 2–3 kişi daha, her salondan en az 3 bölüm oynar ve "keyifli / sıkıcı / sinir bozucu" notu düşer. Model keyfi ölçemiyor; bu adım atlanmaz.
6. **Kilit:** seçilen bölümlerin tahmini ön-kayda girer (021'in yeni sürümü). Soft launch zorluk ölçeri sonucu söyler.

## 7. Sınırlar
- **Botlar pt1'e göre:** pt1 54 arkadaştı. Modelin bölüm hatası ±20 puan (tau 0,75).
- **Goodhart:** üretici modele göre en iyi bölümü arar. Modelin zaaflarını sömüren bölümler çıkabilir (botlar için zor ama insan için kolay, ya da tersi). İnsan denemesi bu yüzden şart.
- **Keyif:** doğrudan ölçülmüyor, vekiller kullanılıyor. Soft launch'ta "devam etti mi" ile ayarlanacak.
- **Tahta:** üretici yeni tahta şekli üretmiyor; tahtalar mevcut tablolardan.
- **Süre gerilim yaratmıyor (R14 / K6):** pt1'de ilk denemede kazananlar 35 bölümün medyanında sürenin %42'si kalmışken bitirdi; yalnız 4 bölüm kitabın %15–30 bandında. Botlar da aynı yerde (%45–54). Korunan 1–40, eski ve yeni 41–100'ün hepsinde böyle. Süreyi kısaltmak zorluğu artırır, bölüm bomba yerine süreden kaybettirmeye başlar. Bu yüzden R14 şimdilik danışma; soft launch'ın gerçek kalan süresiyle (`plays`) karar verilecek. Saat Kulesi salonu (71–80) bilinçli olarak süre baskılı.
- **Ezber ölçüsü kaldırıldı:** "kayıplar hep aynı hamlede mi" ölçüsü bombalı bölümde anlamsız: bomba her zaman fitilin bittiği hamlede patlar, tek bombalı bölüm hep "ezber" görünür. v4.1'de yok.
- **Yol tohumu:** seçenek eğrisi tek bir kazanma yolu üzerinde ölçülüyor. Unity'nin ölçeri başka bir yol seçebilir; PM_120'de iki ölçüm karşılaştırılacak.

## 8. Sonuç (28 Kasım sabahı)

| Ölçü | Eski 41–100 | gen2 41–100 | Not |
|---|---|---|---|
| Hedef zorluk bandında | 10/60 | 57/60 | 3'ü sınırda (en çok 1,2 puan dışarıda) |
| Normal / kombo tahmini ortalaması | %87 | %74 | hedef %65–80 |
| Eleştirmen geçti | 6/60 | 22/60 | korunan 1–40: 14/40 |
| Normal bölümde ortada düğüm | 3/42 | 15/42 | korunan 1–40: 1/17 |
| Zor bölümde az kala kayıp | 1/12 | 5/12 | |
| Rastgele oynayanın kazanması | %45 | %27 | kazanmak düşünmeye daha bağlı |
| Kazananın kalan süresi (medyan) | %50 | %39 | kitap K6: normalde %15–30 |

**Açık karar (Zeyd):** "Normal bölümde ortada düğüm" kuralı evin kendi bölümlerinde de neredeyse yok. Mevcut engellerle (bomba, kilit, duvar) bandı bozmadan kurmak zor. İki yol var:
1. Yeni mekanik (kitap §E): oyuncuya sıra seçtiren engeller.
2. Kural normal bölümde danışmaya iner, zor bölümde kalır.

Önce insan denemesi: düğümlü bölümlerle (47, 52, 62, 73, 82) düğümsüzler (41, 45, 56) arasında fark hissediliyor mu?
