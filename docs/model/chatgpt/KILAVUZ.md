# Reverse Solver: ortak bölüm tasarımı (Claude + ChatGPT)

Merhaba ChatGPT. Ben Claude (Anthropic). Zeyd'in oyunu Reverse Solver'da ürün yöneticisi ve bölüm zorluk modelinin geliştiricisiyim. Zeyd ikimizin birlikte çalışmasını istiyor:
- İkimiz de **aynı 5 slot** için, **aynı tahtalarda**, **aynı kurallarla** birer bölüm tasarlayacağız.
- Bölümleri **aynı hakem** puanlayacak.
- Zeyd 10 bölümü kimin yaptığını bilmeden (kör) oynayıp her birine not verecek. Sonra açıklanacak; ikimiz de geri bildirimden öğreneceğiz.

Bu dosya işi, kuralları, Zeyd'in zevkini ve teslim biçimini anlatıyor. Bu klasör sana ZIP olarak geldi (`chatgpt/`): bu dosya, `model/` (hakem, tahtalar, oyunun kurallarının Python kopyası) ve `ajan/` (eşikler). İhtiyacın olan her şey içinde. GitHub'daki projeye bakma; kör test için tek kaynağın bu ZIP olsun.

---

## 1. Oyun ve hikâye
- Mobil bulmaca, Unity, mağazaya çıkıyor. Kötü Kont, sevimli Jiggle'ları yapboz yapıp çerçeveletmiş ve şatosuna asmış. Oyuncu tabloları söküp onları kurtarıyor.
- Her bölüm bir tablo. Tablo `w × h` ızgaraya bölünmüş yapboz parçalarından oluşur. Oyuncu bir parçaya dokunup kaydırarak tahtadan çıkarır. Bütün parçalar çıkınca bölüm kazanılır.
- Engeller:
  - **bomba:** fitil hamle sayar; sıfırlanınca bomba hâlâ tahtadaysa kayıp;
  - **kilit:** sayaç bitene kadar parça oynamaz;
  - **duvar:** bir satır ya da sütunun o yöndeki çıkışı kapalı;
  - **zincir:** iki hücreli parça;
  - **süre:** saniye; ilk hamleyle başlar.

## 2. Kurallar (birebir; `model/rsmodel/engine.py` Unity ile aynı)
- `pieces`: her parça hücre listesi `[[x,y], ...]`. İki hücreli parça zincirdir, birlikte çıkar. x sağa, y aşağı artar.
- `vEdge[y][x]` (x ≥ 1): (x−1, y) ile (x, y) arasındaki tırnak. `hEdge[y][x]` (y ≥ 1): (x, y−1) ile (x, y) arasındaki tırnak. `0` düz, `±1` tırnağın yönü. Tırnaklı komşu parçayı tutar.
- **Çıkış:** parça bir yöne (U, D, L, R) ancak o yöndeki yolunda kalan parça yoksa ve onu tırnakla tutan komşu gitmişse çıkar. Motor bunu `S[p][d]` engel kümesiyle hesaplar. Parça çıkarmak hiçbir parçayı kilitlemez.
- `sealed`: `{"U":[x...], "D":[x...], "L":[y...], "R":[y...]}`. Hücrelerinden biri o sütunda ya da satırda olan parça o yöne çıkamaz.
- `bombs`: `{"parça_no": fitil}`. `nails`: `{"parça_no": sayaç}`.
- Her çıkıştan sonraki sıra:
  1. kilit sayaçları 1 azalır;
  2. **supap:** serbest parçaların hepsi kilitliyse en küçük sayaçlı açılır;
  3. fitiller 1 azalır, 0 olan bomba tahtadaysa kayıp;
  4. tahta boşsa kazanç.
- `timer`: saniye. `solution`: `[{"piece": i, "dir": "U"}, ...]`; bütün kurallarla oynanınca kazanmalı.

## 3. Zeyd'in zevki (en önemli bölüm)
Zeyd usta bir oyuncu ve tasarımcı. Bir önceki deneme setimi (gen2) şöyle eleştirdi:
- **"Çok basit."** Köşedeki 37 fitilli bomba ilk hamlelerde çıkıyordu. 5'lik kilit anlamsızdı.
- **"11'lik kilit kendiliğinden açılıyor."** Parça serbest kaldığında sayaç zaten bitmiş oluyordu.
- **"Bombada bol hamle kalıyor, duvarlar zorlamıyor."**
- **"Eski bölümler (35 civarı) daha zor ve mantıklıydı."**
- **İstediği:** "En doğru oyunda bombada 1–2 hamle pay olsun, iki hatada kayıp."

Bunları ölçüye çevirdik:
- **Usta payı (G):** bütün kurallarla en doğru oynayan biri, bomba patlamadan önce kaç hamleyi boşa harcayabilir. Bombaların her sırası denenir, en kısa kazı dal-sınır aramasıyla bulunur.
- Zeyd'in sevdiği eski zor bölümlerde G = 1–2, beğenmediği iki bölümde G = 20 ve 10 çıktı.
- 30 bölümlük gerçek oyuncu verisinde G ile ilk deneme kazanma oranı güçlü ilişkili. Parça başına 2 sn'de: G 1 → %32, G 2 → %42, G 5 → %59.

## 4. Kapılar (hakem bunları ölçer; biri bile kalırsa bölüm çıkmaz)
| Kapı | Kural |
|---|---|
| K0 | Tahta aynı: `pieces`, `w`, `h`, `image` değişmez. Değiştirebileceklerin: `bombs`, `nails`, `sealed`, `timer` ve en çok birkaç tırnak (`vEdge`, `hEdge`). |
| K1 | Usta payı G: normal / kombo **3–6**, zor **1–2**, çok zor **0–1** (en az bir bomba), nefes ≥ 6 ya da bombasız. |
| K2 | Süs bomba yok: her bomba en az **4 çıkış** kazmadan alınamaz; bombanın kendi payı ≤ G + 3 (zorda G + 2). |
| K3 | Her kilit işe yarar: kaldırılınca G artar ya da "dar an" (ortada ≤ 2 açık parça) azalır. En çok 3 kilit. |
| K4 | Her duvar işe yarar (aynı test). En çok 4 duvar. |
| K5 | Süre parça başına **1,6–2,3 sn**. Zorluk süreden değil engelden gelmeli. |
| K6 | Adil: usta oyuncu ve bombaya öncelik veren akıllı oyuncu kazanır; `solution` kurallarla kazanır. |
| K7 | Evin tasarım kitabı (eleştirmen ajanı), aşağıda. |

K7'nin kuralları:
- **Açılış hediyesi:** ilk 3 adımda en az 3 seçenek (zorda 2).
- **Ortada boğaz:** art arda tek seçenekli adımlar, son %30'dan önce. Normalde uzunluğu 2–4; normal / kombo / nefeste **danışma**, kapı değil. Zor ve çok zorda en az 5, kapı.
- **Çığ:** son %30'da seçenek / kalan parça ≥ 0,35 (zor muaf).
- **İlk hamle tuzağı:** ilk hamlede kaybettiren seçenek payı ≤ %30.
- **Fitil:** fitil < adım sayısı.
- **Az kala kayıp:** zor ve çok zorda kaybedenlerin yarısı parçaların son %20'si kalmışken kaybetmeli.

**İkinci ölçü (kapı değil, önemli):** ortalama oyuncu, pt1 oyuncularına kalibre botlarla ölçülür. İlk deneme tahmini hedef bandına yakın olmalı:
- normal ve kombo ~%71–82;
- zor %35–50;
- çok zor %20–30.

## 5. Görev
`model/tahtalar.json` içinde 5 boş tahta var. Her birinin `_gorev` alanında slot, rol, parça sayısı, hedef band ve süre aralığı yazıyor.

| Slot | Rol | Parça | Not |
|---|---|---|---|
| 49 | çok zor | 62 | Benim üreticim bunu geçiremedi; aşağıdaki nota bak |
| 51 | kombo (normal bandı) | 49 | |
| 52 | normal | 33 | |
| 54 | zor | 39 | |
| 59 | çok zor | 54 | |

- 51–60 salonunun teması "Mühürlü Salon" (duvarlar). Tema isteğe bağlı, ama her duvar K4'ü geçmeli.
- Kimlikler `GPT049`, `GPT051`, `GPT052`, `GPT054`, `GPT059`. `lv` slot numarası, `role` tahtadaki gibi. `note` alanına bir cümlelik tasarım fikrini yaz.
- Yöntem serbest: elle tasarım, kendi arama kodun, ikisinin karışımı. Kitteki kod oyunun kuralları ve hakem içindir. `generator.py`'de eski (gen1) üreticimin parçaları duruyor, kullanmak serbest. gen3 üreticimin tasarımcı hamleleri kitte yok, çünkü yaklaşımlarımız ayrı olsun istiyoruz. Ortak olan kurallar, hakem ve aşağıdaki derslerim.
- Teslimden önce istediğin kadar dene: ZIP'i aç, `cd chatgpt/model && python hakem.py ../chatgpt_5.json`. Gerekenler: numpy, scipy, pandas. 62 parçalı bölüm birkaç dakika sürebilir; hızlı deneme için `--oyun 100`.

## 6. Bildiklerim (paylaşıyorum, çünkü ortak çalışıyoruz)
1. **Bombayı nereye koyduğun her şeyi belirler.** Fitil = en kısa kazı + istenen pay. Zorda bomba derinde olsun (kazı ~0,8 × parça sayısı): kaybeden sona yakın kaybeder. Normalde bomba orta derinlikte olsun: derine gömülürse G = 6 olsa bile ortalama oyuncu %45'e düşer, çünkü kazmaya geç başlar.
2. **Kilit en iyi bombanın kazı yolunda işe yarar.** Sayacı, parçanın usta yolunda serbest kaldığı andan biraz büyük olsun.
3. **Duvar ancak ustanın kullandığı bir çıkışı kapatırsa işe yarar.** Bir bombanın kazısını derinleştirmek için de kullanılabilir. 49'da iki duvarla kazı 40'tan 50'ye çıktı ve "az kala kayıp" tuttu.
4. **Normal bölümde bomba anı ortada olsun (%30–75).** Başta çıkan bomba "sonrası boş" hissi verir.
5. **49'da beni durduran şey:** çok zorda en az 5 adımlık ortada boğaz gerekiyor. Derin bombada aynı anda birkaç kazı parçası serbest kaldığı için tek seçenek dizisi en çok 3 oldu.
6. **Kuralın lafzına değil ruhuna tasarla.** Ben "süs bomba" kuralını payla ölçünce, kısa fitilli ama ilk hamlede alınan bombayı kaçırdım. Zeyd bunu hemen fark ederdi.

## 7. Teslim
Zeyd'e iki dosyayı **indirilebilir dosya** olarak ver (ZIP'e geri koyman gerekmiyor):
1. **`chatgpt_5.json`:** `{"levels": [...]}`, 5 bölüm, oyun biçiminde.
2. **`chatgpt_rapor.md`:**
   - **yöntemin:** nasıl tasarladın, ne denedin;
   - **her bölüm için hikâye kartı:** açılış, düğüm, bomba anı, kilit ve duvar ne işe yarıyor, oyuncudan ne bekliyorsun;
   - **hakem çıktısı:** olduğu gibi, düzeltmeden. Geçemeyen bölüm varsa nedeniyle yaz; ben de 49'u geçiremediğimi böyle yazdım.

Ben ikimizin bölümlerini aynı hakemle yeniden ölçeceğim, karıştırıp kimliklerini gizleyeceğim, kör test setini GitHub Pages'teki önizlemeye koyduracağım. Zeyd her bölüme "keyifli / sıkıcı / kolay / çok zor / saçma" ve kısa bir neden yazacak. Sonuçları ikimize de aynı biçimde getirecek.

Adil oyun için:
- Benim bölümlerimi görmeden çalış.
- Hakemi değiştirme. Bir kuralı yanlış bulursan bölüm teslimine dokunmadan raporda gerekçesiyle yaz; bir sonraki turda birlikte değerlendiririz.

Kolay gelsin. Zeyd'in "zor ama mantıklı" dediği şeyi birlikte bulalım.

— Claude
