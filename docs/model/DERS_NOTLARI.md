# Ders notları: kitaptaki konu, bizim oyundaki karşılığı

Kaynaklar (Zeyd'in klasörü `RS Model geliştirme`):
- TU/e 1BM110 *Data-driven AI* slaytları: SL1–SL2 (gözetimli öğrenme, overfitting, çapraz doğrulama), L3 (sinir ağları, geri yayılım), L4 (deep learning, regularization, dropout), L5–L7 (pekiştirmeli öğrenme), L8 (açıklanabilir yapay zekâ).
- Sutton & Barto, *Reinforcement Learning*: ödül hipotezi, keşif–sömürü.
- Eiben & Smith, *Introduction to Evolutionary Computing*: erken yakınsama, çeşitliliği koruma (fitness sharing, crowding, ada modeli).
- Han, Kamber & Pei, *Data Mining*: model değerlendirme, sınıflandırma.
- Molnar, *Interpretable ML*: katsayı yorumu, permütasyon önemi.

Her ders aynı düzende: **Fikir → Bizde ne oldu (sayı) → Mülakatta tek cümle.**

---

## Ders 1. Model nedir?

**Fikir.** Model bir fonksiyon: girdi alır, tahmin verir. İçinde ayarlanabilir sayılar (ağırlıklar) var. "Eğitim", bu sayıları veriye en iyi uyacak şekilde bulmak (SL1: girdiden çıktıyı tahmin eden fonksiyonu öğrenmek).

**Bizde.** Üç modelimiz var:
1. **Seçim beyni:** girdi = o anki tahta + açık parçalar, çıktı = her parçanın seçilme olasılığı. 17 sayı.
2. **Süre modeli:** girdi = o anki durum, çıktı = bu çıkış kaç ms sürer. 6 sayı + yayılım.
3. **Zorluk formülü:** girdi = pay, fitil, süre, kilit…, çıktı = ilk denemede kazanma şansı. 4–10 sayı.

Bunları birleştiren **simülatör** bir model değil, bir **deney düzeneği**: modelleri kullanıp bölümü yüzlerce kez oynatıyor.

**Mülakatta.** "Oyuncuların 30 bin hamlesinden 'insan bu anda hangi parçayı seçer' modelini öğrendim. Bu modelle botlar yeni bölümleri oynuyor, böylece bölümü yayınlamadan zorluğunu ölçüyoruz."

---

## Ders 2. Eğitim = kaybı küçültmek (türev burada)

**Fikir.** Her tahminin bir **kaybı** var. Bizde kayıp: oyuncunun gerçekten seçtiği parçaya verdiğimiz olasılığın eksi logaritması. Model "%90 bu parça" deyip doğruysa kayıp küçük; "%5" deyip yanılırsa büyük.

Eğitim döngüsü (L3, geri yayılım):
1. Tahmin yap (ileri geçiş).
2. Kaybı hesapla.
3. Her ağırlık için **türev** al: "bu ağırlığı biraz artırırsam kayıp artar mı, azalır mı?" Buna gradyan denir.
4. Ağırlığı gradyanın tersine küçük bir adım oynat (öğrenme hızı).
5. Tekrarla.

Sinir ağında türevleri `loss.backward()` otomatik hesaplıyor (`choice_model.py`). Doğrusal modelde türevi kendimiz yazdık (`rsmodel/policy.py`, `fit_linear`).

**Bizde.** Rastgele seçim yapan botun kaybı 1,31. Öğrenilmiş doğrusal beynin kaybı, görmediği bölümlerde 0,71–0,73. İsabet: rastgele %34, öğrenilmiş %71,7. Yani insanların seçtiği parçayı çoğu hamlede ilk tahminde buluyor.

---

## Ders 3. Overfitting (aşırı uyum), bias ve varyans

**Fikir (SL2).** Model eğitim verisine fazla sıkı uyarsa yeni veride kötüleşir. Basit model "bias" (önyargı) taşır, her yerde biraz yanılır. Karmaşık model "varyans" taşır: veriye göre çok oynar, ezberler.

**Bizde, sayılarla** (`level_model.py`, hata = bölüm başına ilk deneme kazanma oranında ortalama mutlak sapma, puan):

| Model | Eğitimde hata | Görmediği bölümde hata |
|---|---|---|
| Hep ortalamayı söyle | — | 30,6 |
| 3 özellik | 16,2 | **17,5** |
| 12 özellik | 15,2 | 20,9 |
| 17 özellik | 13,8 | 25,2 |
| 91 özellik (kareler + çarpımlar), cezasız | **5,8** | 35,9 |

Son satır tam overfitting: eğitimde neredeyse kusursuz, yeni bölümde "hep ortalamayı söyle"den bile kötü. Model 40 bölümü ezberledi.

**Senin "hep ortada 3 bomba" gözlemin** de bunun bir türü. Model "iyi" dediğin tek örneğe aşırı uydu ve onu her yere kopyaladı. Bu gece üreticide aynısını gördük (Ders 8).

**Mülakatta.** "Eğitim hatası düşerken sınav hatası yükseliyorsa model ezberliyordur. 91 özellikli modelde eğitim hatası 5,8'e indi ama görülmemiş bölümde 35,9'a çıktı."

---

## Ders 4. Doğru sınav: çapraz doğrulama, grupla, iç içe

**Fikir (SL2).** Modeli, eğitimde görmediği veriyle sına. Az veri varsa k-katlı çapraz doğrulama yap: veriyi k parçaya böl, her seferinde biri sınav olsun.

**Bizdeki iki inceltme:**
1. **Bölüme göre gruplu katlar.** Aynı bölümün hamlelerini hem eğitime hem sınava koyarsak model o bölümü "tanır". Biz yeni bölüm üreteceğiz, o yüzden sınav bölümleri eğitimde hiç yok.
2. **İç içe (nested) çapraz doğrulama (L4).** Ceza gücü λ'yı sınav bölümüne bakarak seçersek sınav puanı iyimser çıkar. Bu yüzden λ her dış katta yalnız eğitim bölümleriyle seçildi (`formula.py`).

**Gürültü tabanı.** Bir bölümü 6–50 kişi oynadı. Tahmin kusursuz olsa bile gerçek oranda şans payı var. Bu taban yaklaşık **7,9 puan**. Hiçbir model bunun altına inemez.

---

## Ders 5. Regularization (ceza): L2, ağırlık azaltma

**Fikir (L4).** Kayba "büyük ağırlık cezası" eklenir: kayıp + λ/2 · Σ ağırlık². Model ancak gerçekten gerekliyse büyük katsayı kullanır. Sinir ağında adı "weight decay".

**Bizde.** 17 özellikli modelde λ büyüdükçe:

| λ | eğitim hatası | sınav hatası |
|---|---|---|
| 0,001 | 13,8 | 25,2 |
| 1 | 14,2 | 20,7 |
| 30 | 16,0 | **19,1** |
| 100 | 17,3 | 19,5 |

Ceza arttıkça eğitim hatası yükseliyor, sınav hatası düşüyor. Sonra fazla ceza modeli körleştiriyor. Bu U şeklinin dibi aradığımız yer.

Oyuncu becerisi için de aynı cezayı kullandık. Her oyuncunun bir beceri sayısı var ve 0'a çekiliyor. İstatistikte buna "rastgele etki" deniyor: az oynamış oyuncu hakkında aşırı emin olma.

---

## Ders 6. Dropout ve erken durdurma

**Fikir (L4, Srivastava 2014).** Eğitimde her adımda ağın nöronlarının bir kısmı (ör. %30) rastgele kapatılır. Ağ tek bir nörona ya da ezber yoluna güvenemez. Her adımda verinin "farklı bir görünüşüyle" öğrenir. Sınavda dropout kapalı, bütün ağ çalışır.

**Erken durdurma.** Her turda doğrulama kaybı ölçülür. İyileşme durunca eğitim kesilir ve en iyi ana geri dönülür.

**Bizde** (`choice_model.py`, 3 katman × 256 nöron, görmediği bölümler):

| Model | Sınav kaybı (düşük iyi) | İsabet |
|---|---|---|
| Rastgele | 1,31 | %34 |
| Doğrusal (12 sayı) | 0,731 | %71,7 |
| Sinir ağı, dropout yok | 0,825 | %69,8 |
| Sinir ağı + dropout 0,3 + ağırlık cezası + erken durdurma | **0,696** | %73,4 |

Dropout'suz ağ, 12 sayılık doğrusal modelden bile kötü: eğitim bölümlerini ezberledi. Dropout + erken durdurma ekleyince en iyi model oldu. Fark büyük değil; asıl sıçramayı rastgeleden doğrusala geçerken yaptık. Bu da derste söylenen "önce basit model" kuralını doğruluyor.

Az veri deneyi (yalnız 4 bölümle eğitim): eğitim 4 bölüm, 2.433 karar; 150 tur.

| Model | Son turda eğitim kaybı | Son turda doğrulama kaybı | Sınav kaybı |
|---|---|---|---|
| Ağ, dropout yok | **0,43** | 2,93 | 2,54 (rastgeleden bile kötü: 1,31) |
| Ağ + dropout 0,3 | 0,46 | 1,48 | 1,39 |
| Ağ + dropout 0,5 + ağırlık cezası | 0,59 | **0,73** | **0,73** |

Dropout'suz ağ eğitim verisini ezberledi: eğitim kaybı en düşük, sınav kaybı en yüksek. Doğrulama kaybı en iyi noktasına (0,67) çok erken turlarda inmişti, sonra yükseldi. Erken durdurma tam bu noktada keser. Excel'deki "Bot beyni" sayfasında bu eğriler grafik olarak var.

---

## Ders 7. Ödül ve ceza (pekiştirmeli öğrenmenin dili)

**Fikir (L5, Sutton & Barto bölüm 3).** Ajan bir ortamda eylem yapar, ödül alır. Amacı toplam ödülü büyütmek. Sutton'un satranç örneği tam senin dediğin şey: satranç ajanına taş almak için ödül verirsen, oyunu kaybetme pahasına taş toplamayı öğrenir. Ödül **ne istediğini** söylemeli, **nasıl yapılacağını** değil.

Senin örneğin: "Sadece şahı korursan mükemmel fedayı yapamazsın." Yani ara hedefi ödüllendirirsen asıl hedefi kaçırırsın.

**Bizde ödül-ceza fonksiyonu** (`rsmodel/generator.py`, `reward`):

| Terim | Ödül / ceza | Neden |
|---|---|---|
| hedef | +3 × [kazanma oranı hedefe ne kadar yakın] | istenen zorluk |
| yakın kaçış | +2 × [son saniyelerde kazanma payı] | heyecan |
| az kalmıştı | +1 × [çok az parça kala kaybetme payı] | tekrar denetir |
| aha | +1,5 × [çok parça varken tek doğru parça anları] | senin en sevdiğin an |
| erken ölüm | −2 × [ilk çeyrekte ölme payı] | hüsran |
| ezber | −1,5 × [hep aynı hamlede ölme yoğunluğu] | ezber merdiveni (S35, S28 gibi) |
| sıkıcı | −1 × [hiç dar an yok, hep çok seçenek] | düşündürmüyor |
| çeşitlilik | −λ × [başka bölümlere benzerlik] | tekrar |

**Ödülü kandırma (reward hacking): bu gece ilk denemede oldu.** Ödül v1'de "hedef" terimi diğerleriyle toplanıyordu. Üretici şunu buldu: zorluğu boş ver, kolay bölümde "son saniye" ve "aha" puanlarını topla. Çeşitlilikli deneyin en iyi 8 bölümünün kazanma oranı %61–96 çıktı; hedef %40'tı.

**Düzeltme (v3):** hedef artık bir **kapı**. Keyif terimleri zorlukla çarpılıyor: bölüm hedef zorlukta değilse heyecan puanı da yok. Sonuç: en iyi adaylar %35–42'ye oturdu.

**Mülakatta.** "İlk ödül fonksiyonumda model zorluğu bırakıp kolay ama heyecanlı görünen bölümler üretti. Zorluğu çarpan olarak koyunca düzeldi. Ödülü tasarlamak modeli eğitmekten zor."

---

## Ders 8. Evrimsel arama, erken yakınsama, çeşitlilik

**Fikir (Eiben & Smith bölüm 3–5).** Nüfus → değerlendir → en iyileri seç → küçük değişikliklerle (mutasyon) çoğalt → tekrar. Tehlike **erken yakınsama**: bütün nüfus tek bir iyi çözümün kopyası olur, başka iyi çözümler kaybolur. Çözümler: **fitness sharing** (kalabalık bölgedeki aday cezalanır), **crowding**, **ada modeli** (ayrı nüfuslar).

**Bizde.**
- Deney A (çeşitlilik cezası yok): 20 nesil sonra en iyi 8 adayın **8'i de aynı tahtadan** (S08) ve neredeyse aynı yerleşim. İkisi birebir aynı. Bu, senin "hep ortada 3 bomba" anının birebir aynısı: tek bir iyi tarifin her yere kopyalanması.
- Deney B (benzerlik cezası): çeşitlilik 0,98 → 1,42 arttı ama yine tek tahtaya çöktü ve kalite düştü.
- Ada modeli: 6 ayrı ada (her tahta kendi nüfusunda), 18 nesil. 6 bölümün 6'sı farklı tahtada ve hepsi hedefte: kazanma %38–44. Çeşitlilik 2,29 (tek nüfusta 0,98). Bedeli: ortalama ödül 3,15; tek nüfusun en iyisi 4,4'tü. Resim: `out/denemeler.png`. İki uyarı:
  - GEN04'te oyun başına 11,5 "aha" anı çıktı. Bu büyük ihtimalle aha teriminin kandırılması: tahta sürekli tek seçenekli bir koridor. Ödül v4'te art arda tek seçenekli adımlar sınırlanmalı.
  - GEN01'de ezber yoğunluğu 0,99: ölümler hep aynı hamlede.
  Yani ödül-ceza tasarımı hiç bitmeyen bir döngü: her düzeltme yeni bir açık gösteriyor. Son karar senin oynayıp bakman.

**Keşif–sömürü (Sutton & Barto).** Mutasyon keşif, seçim sömürü. Hep sömürürsen tek tarife çökersin; hep keşfedersen hiçbir şey iyileşmez.

---

## Ders 9. Şanslı kazanan (winner's curse)

**Fikir.** Her bölümü 60 oyunla ölçüyoruz, ölçüm gürültülü. En yüksek puanlı aday çoğu zaman gerçekten en iyi değil, en şanslı olan.

**Bizde.** v1'de en iyi aday 60 oyunla 4,35 puan almıştı; 300 oyunla yeniden ölçünce 1,36 çıktı. Düzeltme: elitler her nesilde yeni zarlarla yeniden ölçülüp ortalaması alınıyor. v3'te en iyi aday 60 oyunda 4,38, 300 oyunda 4,40. Artık şans değil.

Bu da bir overfitting türü: modeli değil, **seçimi** ölçüm gürültüsüne uydurmak.

---

## Ders 10. Açıklanabilirlik (XAI)

**Fikir (L8, Molnar).** Doğrusal modelde katsayı doğrudan okunur: "özellik 1 birim artarsa, diğerleri sabitken sonuç b kadar değişir." Az parametreli, açıklanabilir model (parsimony) karmaşığına eşitse onu seç.

**Bizim seçim beyninin katsayıları** (insanlar nasıl oynuyor):

| Özellik | Ağırlık | Anlamı |
|---|---|---|
| önceki parçaya yakınlık | +8,3 | En güçlü etki. İnsanlar "az önce oynadığı yerin yanından" devam ediyor |
| etrafı dolu | −4,4 | Görsel olarak sıkışık görünen parçayı seçmiyor |
| çıkınca yeni parça açar | +1,6 | Kapı açan parçayı seviyor |
| bomba aciliyeti | +1,2 | Fitili dar bombanın yoluna gidiyor |
| zincirli | −0,8 | Zincirden kaçınıyor |
| kilidi yeni açılmış | +1,0 | Kilidi açılan parçayı hemen alıyor |

Tasarımda bunun anlamı: bombayı oyuncunun **o an oynadığı bölgenin uzağına** koyarsan, doğal akışı bombadan uzaklaştırırsın ve bölüm çok zorlaşır. PT1'de S47 ve S08 böyleydi.

**Korelasyon ≠ nedensellik.** Engelli formülde "kilit" kazanmayı kolaylaştırıyor gibi görünüyor (+1,35). Kilit yüzünden değil: pt1'de kilitli bölümlerin süresi bol ve çeldiricisi az. Bu yüzden Excel'deki önerilen formül yalnız 3 özellikli olan.

---

## Ders 11. Topluluk (ensemble)

**Fikir (SL2: bagging, random forest, boosting).** Farklı hatalar yapan modellerin ortalaması tek tek hepsinden iyi olabilir.

**Bizde.** Formül 16,6 hata, simülatör 14,8; ortalamaları 14,7–14,9. Küçük bir kazanç: iki model aynı bölümlerde yanılıyor. Topluluk ancak hatalar birbirinden bağımsızsa çok işe yarar.

---

## Bu gece öğrendiğimiz en önemli 5 şey

1. **İnsan davranışı öğrenilebilir.** Hamle verisinden öğrenen botlar, kazanma oranlarını hiç görmeden 40 bölümün zorluk sırasını 0,85 korelasyonla tuttu.
2. **Az veride basit model kazanır.** 3 özellikli formül 9 özelliklisinden iyi. Sinir ağı ancak dropout'la doğrusal modeli geçti.
3. **Ödül tasarımı her şey.** İlk ödülde model zorluğu bıraktı. Hedefi çarpan yapınca düzeldi.
4. **Çeşitlilik kendiliğinden korunmaz.** Tek nüfus tek tarife çöktü.
5. **Ölçüm gürültüsü de overfitting yaratır.** Şanslı adaylar yeniden ölçülmeli.

---

# İkinci gün: oyuncuyu tahmin etmek (27 Kasım akşamı)

Ayrıntılar ve sayılar: `OYUNCU_MODELI.md`.

## Ders 12. Gözetimsiz öğrenme: kümeleme

**Fikir (Lecture 2).** Hedef değişken yok; veride kendiliğinden oluşan grupları ararız.
- Derste açık artırma örneği var: teklif kayıtlarından "erken değerlendiren", "fırsatçı", "katılımcı" grupları çıkıyor. Bizdeki karşılığı hamle kayıtlarından oyuncu tipleri.
- **k-means:** k merkez seç, herkesi en yakın merkeze ata, merkezleri güncelle, tekrarla.
- **Dikkat 1:** önce standartlaştır. Saniye ile oran aynı ölçekte değil (data preprocessing: z-skor, log).
- **Dikkat 2:** küme sayısı tartışmalı. Dirsek yöntemi, silhouette ve en önemlisi alan bilgisiyle yorum.

**Bizde.**
- **Önce "küme var mı" diye sorduk** (Han, bölüm 10, Hopkins istatistiği): 0,735. Rastgele veride 0,49. Yapı var.
- **k = 2 seçildi:** silhouette 0,40, kararlılık 0,95. Oyuncuların %80'iyle tekrar kümeleyince hep aynı gruplar çıktı. k = 4 daha yüksek silhouette verdi ama 3 kişilik kümeler ve düşük kararlılık. Ezberin kümeleme hâli.
- **İki küme:** "Akıcılar" (22) ve "Deneyerek ilerleyenler" (13).

**Mülakatta.** "Kümelemeden önce verinin kümelenmeye uygun olup olmadığını test ettim, sonra kümelerin alt örneklemelerde değişmediğini gösterdim."

## Ders 13. Sansürlü veri ve hayatta kalma analizi

**Fikir.** "Kaç bölüm oynadı" sorusunda bazı oyuncuların sonunu göremeyiz:
- 40'ı bitiren, içerik bittiği için durdu;
- test bitince hâlâ oynayan biri vardı.

Bunları "bıraktı" saymak yanlıştır; bunlara sansürlü veri denir. Hayatta kalma analizi bunu hesaba katar. Kullandığımız araçlar:
- bölüm bölüm tehlike: o bölüme ulaşanların kaçı orada bıraktı;
- C-index: iki oyuncudan hangisinin daha uzun kalacağını doğru sıralama oranı.

**Bizde.**
- Hiç geçemediği bölümde bırakma %61, geçtiği bölümde %4, kaybedip sonra geçtiği bölümde %1,5.
- Oyuncuyu kayıp değil duvar kaçırıyor.

## Ders 14. p-değeri ve çoklu test tuzağı

**Fikir.** p = "gerçekte ilişki yokken bu kadar güçlü bir ilişkiyi şans eseri görme olasılığı". Biz bunu permütasyonla hesapladık: sonuçları 4.000 kez karıştırıp ne sıklıkla bu kadar güçlü ilişki çıktığına baktık.

**Tuzak.** 14 test yaparsan, hiçbir ilişki olmasa bile birinin p < 0,05 çıkması beklenir.

**Bizde.** "Erken takılan daha uzun oynuyor" (p = 0,035) 14 testten biriydi. İnanmadık, soft launch'ta yeniden bakılacak.

## Ders 15. Teorin tutmazsa bırak: iki eksen

**Bizde.**
- Mantıklı bir yapısal model kurduk: düşük beceri → daha çok takılma → erken bırakma.
- Bir-oyuncu-dışarıda sınavda C-index 0,35 çıktı, rastgeleden kötü.
  - **Düzeltme (27 Kasım gecesi):** bu sınav yapay olarak düşük skor veriyor; hiçbir şey bilmeyen model bile 0,02 aldı (Ders 21).
  - Doğru sınavla sonuç ~0,5: model işe yaramıyor, ama ters de çalışmıyor.
- Veri başka bir şey söyledi:
  - **beceri kalıcı ve ölçülebilir** (erken hız → sonraki başarı rho −0,56);
  - ama **ne kadar kalacağını söylemiyor.**
- Düşük becerili oyuncu bırakmıyor, daha çok deniyor. Bırakmayı sabır ve motivasyon belirliyor.
- Bu yüzden segmentler tek eksenli olmaz: **beceri × bağlılık**.
- "Bulmaca oynar mısın?" anketi hiçbir şeyi tahmin etmedi (rho −0,15). Ankete değil davranışa bak.

## Ders 16. LTV: çarpık dağılım, zaman bölmesi, tahmin döngüsü

- **Çarpıklık.** En iyi %20 oyuncu reklam gelirinin %63'ünü getiriyor. Satın alma gelirinde bu çok daha uçta: çoğu oyuncu 0, birkaç kişi çok yüksek.
  - Ortalama kare hatası bu durumda kötü çalışır.
  - Google'ın ZILN modeli bunu "sıfır mı?" ve "sıfır değilse ne kadar?" diye ikiye ayırır.
  - Az veride nadir sınıfı çoğaltma (SMOTE) ve eşik kaydırma (Han, 8.6.5) kullanılır.
- **Zaman bölmesi (Lecture 4).** Gelecek geçmişten tahmin edilir. Eski haftaların oyuncularıyla eğit, yeni haftanınkilerle sına. Rastgele bölme geleceği sızdırır.
- **Tahmin döngüsü (guest lecture).**
  - Riskli oyuncuya ipucu verirsen davranışı değişir; model bunu bilmez, yeniden eğitilmelidir.
  - Uyarı sistemi için kesinlik ile duyarlılık arasında seçim yapılır: az ama isabetli uyarı mı, çok ama gürültülü uyarı mı?
- **Kohort ve segment.**
  - Kohort ne zaman / nereden geldiğidir; sabittir.
  - Segment nasıl davrandığıdır; öğrenilir, değişir.
  - Rapor ikisinin çarpımıdır.

**Mülakatta.** "pt1'de oyuncunun ne kadar kalacağını erken davranıştan tahmin edemedim. Ama neden bıraktığını buldum: geçilemeyen bölüm. Bu yüzden önce içeriği düzelttik, kişi bazında LTV modelini yeterli veri gelene kadar erteledik."

---

# Üçüncü bölüm: oyuncu tahmin modeli (27 Kasım gecesi)

Ayrıntılar ve sayılar: `TAHMIN_MODELI.md`. Kod: `Tools/model/oyuncu/tahmin/`.

## Ders 17. Elo: oyuncu ve bölüm aynı cetvelde

**Fikir.**
- Satrançta iki oyuncunun puan farkı kazanma şansını verir: 400 puan fark → güçlü taraf ~%91 kazanır.
- Aynısı oyuncu ve bölüm için kurulabilir. Bölüm "rakip" olur. Eğitim sınavlarında adı IRT (Rasch modeli).
- Formül: P(ilk denemede geçer) = 1 / (1 + 10^((bölüm Elo − oyuncu Elo) / 400)).
- Az veride puan 1500'e çekilir (önsel). 3 bölüm oynayana "dahi" denmez.

**Bizde.**
- pt1'in 1.262 denemesinden 40 bölüme ve 51 oyuncuya puan.
- En zor 38. bölüm S38 (2.019), en kolay 1. bölüm S41 (~810).
- Model v3'ün bölüm tasarımından yaptığı tahminle sıra uyumu 0,92.
- **Ham "ilk denemede geçen %" yanıltır:** geç bölümlere yalnız iyi oyuncular ulaşır. Elo kimin oynadığını hesaba katar.
- Her yeni denemede bölüm ~70 Elo kolaylaşıyor (öğrenme).

**Mülakatta.** "Oyunculara ve bölümlere satrançtaki gibi Elo verdim. Aynı cetvelde oldukları için 'bu oyuncu bu bölümü ilk denemede %24 geçer' diyebiliyorum. Bu, zorluğu kişiye göre ayarlamanın temeli."

## Ders 18. Ölçmek: bilgi ve belirsizlik

**Fikir.**
- Bir bölüm beceriyi en iyi, ortalama oyuncunun %50 geçtiği yerde ölçer. Herkesin geçtiği bölüm bilgi vermez.
- İki ölçü birleşince belirsizlik azalır: kazandı mı + ne kadar hızlı.

**Bizde.**
- pt1'de 7. bölümde beceri hâlâ ±122 Elo belirsiz; hiç oynamadan ±133. İlk 7 bölüm kolay.
- Hız katınca ±95'e indi.
- Yine de ölçülen beceri kalıcı: 1–7. bölümden ölçülen puan 8. bölüm sonrasını tahmin ediyor (Spearman 0,56, p = 0,006).
- **Ürün kararı:** beceriyi ölçmek için erken zor bölüm koymuyoruz (pt1'de duvar = bırakma). Hız telemetrisi bedava.

**Mülakatta.** "Erken bölümler kolay olduğu için kazandı/kaybetti beceri hakkında neredeyse bilgi vermiyordu. Hızı ikinci ölçü olarak ekleyip belirsizliği %22 azalttım, oyuncuyu zorlamadan."

## Ders 19. Sahte dünya: cevabı bilinen yerde sına

**Fikir.**
- Az veride bir modelin gerçeği bulup bulamadığını göremezsin. Cevabı bildiğin bir dünya kur, model orada gerçeği buluyor mu bak (simülasyonla doğrulama).
- **Kalibrasyon:** sahte dünyanın ayarlarını, gerçek veriyle aynı ölçüler çıkacak şekilde ara.
- **Kâhin:** gizli gerçeği bilen model. Tavanı gösterir; tavanın altındaki boşluk veri değil, bilgi eksikliği.

**Bizde.**
- 9 davranış ayarı pt1'in 12 ölçüsüne uyduruldu.
- Nelder–Mead gürültülü hedefte takıldı (73 adım); diferansiyel evrim (Ders 8'deki evrimsel aramanın akrabası) kaybı ~10 kat düşürdü.
- İki dünya: "pt1 gibi" ve "iyi bulmaca" (sektörün üst çeyreği civarı tutma).
- Kâhin bile kalan ömrü 0,72–0,77 sıralayabiliyor. Oyuncunun ne zaman sıkılacağının bir kısmı şans (Ders 4'teki gürültü tabanı gibi).
- **Tanımlanabilirlik:** gerçeğini bildiğim 150 sahte kuruluma yeniden uydurunca 16 ölçünün hepsi tuttu. Ama bazı ayarlar geri bulunamadı ("takılınca geri gelmeme" −1,4 yerine −3,0). Aynı sonucu veren farklı ayar birleşimleri var. Ayarların kendisine değil, verdikleri sonuçlara güvenilir.

**Mülakatta.** "51 oyuncuyla kişi bazında model sınanmaz. Gerçek veriye kalibre ettiğim sahte bir oyuncu dünyası kurdum, cevabı bildiğim yerde modelin gerçeği bulduğunu gösterdim, sonra gerçek veriye geçtim."

## Ders 20. Öğrenme eğrisi: kaç veri lazım?

**Fikir.**
- Eğitim verisini 150'den 5.000'e büyüt, aynı sınavda başarıyı çiz.
- Eğri düzleşince daha çok veri işe yaramaz; daha çok bilgi (yeni sinyal) lazım.
- Karmaşık model az veride ezberler, çok veride yetişir (Ders 3'ün veri boyutu ekseni).

**Bizde.**
- Tam model 300–600 kurulumda tavanına yaklaşıyor: pt1 gibi dünyada 0,57–0,58, iyi dünyada 0,67.
- "Çok özellikli" model iyi dünyada 150 kurulumda 0,59; ancak 2.500 kurulumda tam modele yetişiyor.
- **Veri süresi kurulum sayısından önemli.** 14 günlük veriyle kohort gelir tahmini %17–31 fazla, 28 günle %3 içinde.
- **Karar:** soft launch'ta (150 kurulum, ~2 hafta) kohort raporu; kişi bazında tahmin 4+ hafta ve ~600+ kurulumla.

**Mülakatta.** "Kaç veri lazım sorusunu tahminle değil öğrenme eğrisiyle cevapladım. Kurulum sayısından çok verinin kaç haftalık olduğu önemliymiş: 2 haftalık veriyle ömür boyu gelir tahmini şişiyordu."

## Ders 21. Sınavı da sına: iki tuzak

**Tuzak 1: sansür.**
- "Bugün oynamıyor" görünen oyuncu bırakmış mı, ara mı vermiş? Bilemezsin.
- Hepsini "sansürlü" sayıp son bölüm kaydını atınca, yeni bırakanların bırakma kayıtları siliniyor. Model bölüm sayısını %9–11 fazla tahmin etti.
- **Çözüm:** satırları 7 gün öncesine kadar kur, son bölümün etiketini son 7 gün belirlesin (ileri bakış penceresi). Hata %0–2'ye indi.

**Tuzak 2: havuzlanmış bir-oyuncu-dışarıda sınavı.**
- Her oyuncunun tahmini başka bir modelden gelir. Uzun oynayan oyuncu dışarıda kalınca model kötümser olur, kısa oynayan dışarıda kalınca iyimser. Tahmin ile gerçek ters ilişkili çıkar.
- Hiçbir şey bilmeyen taban model bu sınavda 0,02 aldı (olması gereken 0,5).
- **Çözüm:** katlı sınav; sıralama yalnız aynı modelin tahmin ettiği oyuncular içinde.
- Ders 15'teki "0,35, rastgeleden kötü" büyük olasılıkla bu tuzaktı.

**Bir küçük tuzak daha: cezanın yönü.**
- L2 cezası katsayıyı 0'a çeker. Sabitsiz modelde bu, bölüm etkilerini "%50 bırakır"a çekmek demekti. Az veride bölüm sayısı %11 az çıktı.
- Sabit terim cezasız olunca ceza ortalamaya çekiyor (Ders 5).

**Mülakatta.** "Hiçbir şey bilmeyen bir modelin 0,02 aldığı bir sınav bozuktur. Kendi önceki sonucumu bu yüzden geri çektim. Modeli sınadığım kadar sınavı da sınıyorum."

## Ders 22. Modeli canlıya almak: iki hesap aynı mı, tahmin kilitli mi?

**Fikir.**
- **Aynı tanım iki yerde yaşar:** veritabanı görünümü (günlük rapor) ve Python (model). İkisi ayrışırsa rapor ile model farklı şeyler söyler.
  - Çözüm: aynı sahte veriyi ikisine ver, sonuçların birebir aynı olduğunu göster (eşdeğerlik testi).
- **Tahmin yazılınca kilitlenir (ön-kayıt).** Sonradan bakıp düzeltmek modeli olduğundan iyi gösterir.
- **Veri taşınırken sağlama toplamı** kopyanın aslıyla aynı olduğunu kanıtlar.
- **Kimi dışarıda bıraktığın da bir modeldir.** Yanlış süzgeç örneklemi bozar (seçilim yanlılığı).

**Bizde.**
- 152 sahte oyuncu: `v_sl_oyuncu`'nun 8 sütunu Python'la 152/152 aynı; kohort LTV'nin 186 hücresi aynı. Tek fark yuvarlama kuralı (SQL 6,25'i 6,3 yapıyor, Python 6,2).
- `player_predictions` değiştirilemiyor ve silinemiyor; aynı tahmin iki kez yazılamıyor.
- pt1 aktarımında sağlama toplamı 2 elle yazım hatasını yakaladı.
- **Eski süzgeç** "a", "aa" adlı oyuncuları siliyordu. Mağazada bunlar çoğu zaman sabırsız oyuncular; silmek tutmayı olduğundan yüksek gösterirdi. Dışlamayı cihaz düzeyine taşıdık.

**Mülakatta.** "Raporu veritabanında, modeli Python'da hesaplıyorum. İkisinin aynı sonucu verdiğini sahte veriyle 152/152 gösterdim. Tahminleri değiştirilemez bir tabloya yazıyorum ki haftalar sonra gerçekle dürüstçe kıyaslanabilsin."

## Ders 23. Sessiz veri kaybı: yazma yolunu uçtan uca sına

Kurulumdan sonra tabloya oyunun yazdığı yoldan bir satır yazmayı denedim. Reddedildi.
- Oyun satırı "aynısı varsa atla" diye gönderiyor. Böylece internet kopup yeniden gönderdiğinde aynı olay iki kez sayılmıyor.
- Veritabanı bu "aynısı var mı" sorusu için satır kimliğini okuma izni istiyor. Dışarıya yalnız "yaz" izni vermiştik, "oku" yoktu.
- **Neden sessiz:** oyun reddedilen satırı bozuk sanıp kenara koyuyor ki sıradaki satırlar takılmasın. Soft launch boyunca hiç veri gelmeyecek, kimse de nedenini bilmeyecekti.
- Aynı hata eski "devam" tablosunda da çıktı. 10 Kasım'da yarım düzeltilmiş ve o günden beri tabloya tek satır yazılmamış.
- 28 Kasım'da düzeltme canlıya kuruldu. Canlıda oyunun yöntemiyle bir deneme satırı yazdım, geldiğini gördüm ve geri aldım.
- **Ben de bir kez kandım.** İlk denemede hata satırını ekranda süzdüğüm kelimeler gizledi. "Çalıştı" sandım. Süzmeden tekrar bakınca ikinci engeli gördüm.

**Ders:**
- Hesabı sınamak (Ders 22) yetmez, verinin gerçekten gelip gelmediğini de sınamak gerekir.
- En iyi sınama, gerçek yoldan gerçek bir satır göndermek ve geldiğini görmek.
- Satranç benzetmesi: hamleyi düşünmek yetmez. Taşı tahtada gerçekten oynatıp kuralların izin verip vermediğine bakarsın.

**Mülakatta.** "Soft launch'tan önce veri hattını uçtan uca sınadım. Oyunun yeniden gönderme yöntemi veritabanı izinleriyle uyuşmuyordu; bütün olaylar sessizce kaybolacaktı. Yayından önce yakalayıp düzelttim."

## Ders 24. Ön-kayıt sınavı: "birincil" model yanlış seçilmişti

pt1'den önce üç model tahminlerini kilitledi. Veri gelince açtık:
- "Birincil" seçilen formül modeli 20 puan yanıldı ve bölümleri olduğundan kolay sandı.
- "Fazla kötümser" diye ikinciliğe düşürülen bot modeli 15 puanda kaldı.
- Üçünün de aralıkları dardı: gerçeği bölümlerin yalnız üçte birinde yakaladı.

**Ders:** Hangi modelin iyi olduğuna veri gelmeden karar verirsen yanılabilirsin. Tahmini önceden kilitlemek, sonradan "aslında şunu demek istemiştim" demeyi engeller. Satrançta hamleni yazıp öyle oynamak gibi.

## Ders 25. Herkese kendi ayarı, ama ortalamaya çekerek (hiyerarşik model)

Fikir: her oyuncunun botu biraz farklı olsun. Ama bir oyuncunun 500 hamlesinden 17 ağırlık ayrı ayrı öğrenilirse ezber olur.
- Çözüm: her oyuncuya küçük bir sapma ver ve cezayla ortalamaya çek. Az oynayan ortalamaya yakın kalır, çok oynayan kendine benzer. Buna "kısmi havuzlama" denir.
- Bizde çıkan: oyuncular hangi parçayı seçtiklerinde birbirine çok benziyor. Kişisel ayar hamle tahminini yalnız %0,1 iyileştirdi.
- Asıl fark hızda. Kendi hızıyla oynayan botlar biraz daha iyi tahmin etti, ama şans payının içinde.

**Ders:** "Herkes farklıdır" sezgisi doğru gibi gelir; veriye sorunca bu oyunda seçim farkı küçük. Varsayımı test et.

## Ders 26. Bu fark gerçek mi, şans mı? (eşleştirilmiş önyükleme)

Geç bölümleri yalnız 6–8 kişi oynadı. Bir modelin hatası 14,9'dan 14,3'e inince "kazandık" demek kolay.
- Sınama: 40 bölümden rastgele, yerine koyarak 40 bölüm seç, iki modelin farkını hesapla. Bunu 4.000 kez yap.
- Farkların çoğu sıfırın iki yanına dağılıyorsa iyileşme şans olabilir.
- Bizde: en iyi aday (beta 0,8) %93 ihtimalle daha iyi görünüyor, ama aralık sıfırı içeriyor. Eğitim bölümlerinde dürüstçe seçince de kötüleşti.
- Olasılık puanı (log kayıp) da kullanıldı: az oyunculu bölüm az, çok oyunculu bölüm çok sayılır.

**Ders:** Küçük veride en iyi görünen sayıyı seçmek, ayrı bir ezber türü. Karar daha çok veri gelince (soft launch) verilir.

## Ders 27. Dürüst belirsizlik: model ne kadar bilmiyor?

Gözlenen orandaki oynaklığın iki kaynağı var:
1. **Şans payı:** 7 kişiden 6'sı kazandıysa gerçek oran %42 de olabilir, %99 da.
2. **Modelin kendi hatası:** bölümün botların görmediği bir yanı.

İkisini ayırdık. Modelin kendi hatası logit ölçeğinde 0,75 çıktı. %50 tahmin edilen bir bölüm, %80 ihtimalle gerçekte %32–76 arasında. Kontrol: bu aralıklar, görmediği bölümlerin %87'sini yakaladı (eskiler %30).

**Ders:** "%52" demek yerine "%30–74, en olası %52" demek daha az etkileyici ama doğru. Ayar kararları aralığa göre verilir: aralığın tamamı hedefin dışındaysa düzelt, değilse ölç.

## Ders 28. Tahmin + veri = zorluk ölçer (Bayes)

Soft launch'ta 40. bölüme ilk gün 5 kişi gelir. 5 kişinin sonucuna bakıp bölüm değiştirmek kumar; modele bakıp değiştirmek de ±20 puanlık tahmin.
- Zorluk ölçer ikisini tartıyor. Tahmin "6 oyuncu değerinde" sayılır (önsel). 6 gerçek oyuncu gelince ağırlık yarı yarıya, 60 gelince veri %90.
- Örnek (yerel deneme): S10 için model %53 diyordu; 40 oyuncu %25 kazandı; ölçer %29 diyor ve "hedefte".

**Ders:** İyi tasarımcı ne yalnız sezgiye ne yalnız ilk günün sayılarına güvenir. İkisini oyuncu sayısına göre tartar.

## Ders 29. En küçük düzeltme ve uçurumlar

Ayarlayıcı rolüyle çelişen bölüme en küçük değişikliği arıyor. Öğrendiklerimiz:
- **Uçurum:** S35'te bütün fitiller −1 → %76, −2 → %13. Bir hamle pay, bölümü "kolay"dan "imkânsız"a atıyor. Bombaları tek tek ayarlamak gerekiyor: yalnız 19 numara −3 → %50.
- **Tasarım niyetini koru:** zor bölüm bombadan kaybettirmeli. Süreyi yarıya indirmek oranı tutturur ama kaybı süreye kaydırır; bu, bölümün karakterini değiştirir.
- **Sınır:** bazı bölümler (S10, S32) fitille "çok zor"a inmiyor, çünkü daha kısa fitilde bölüm çözülemiyor. O zaman bölümü değil rolünü değiştirmek daha doğal.

**Ders:** Ayar bir sayı tutturma işi değil, oyuncunun yaşayacağı deneyimi koruma işi. Model "ne kadar" der, tasarımcı "nasıl" der.

## Ders 30. Kaç oyuncu lazım? (ölçüm gücü)

Bir bölümün ilk deneme oranını ±5 puanla ölçmek için yaklaşık 270 ilk deneme gerekir. Bölümlere ulaşan oyuncu azaldığı için:
- 10. bölüm için ~470 kurulum;
- 40. bölüm için ~1.600 kurulum;
- 100. bölüm için ~3.400 kurulum.

**Ders:** Soft launch'ın ilk haftası ilk 20 bölümü ayarlar. Geç bölümler için ya daha çok oyuncu ya daha iyi model gerekir. "Kaç kurulum yeter?" sorusunun cevabı "hangi bölümü ne kadar hassas bilmek istiyorsun?"tur.

**Mülakatta (24–30).** "Soft launch'tan önce tahminleri belirsizlik aralıklarıyla kilitledim. Aralıkların sınavda %87 tuttuğunu gösterdim. Tahmini gelen veriyle oyuncu sayısına göre birleştiren bir zorluk ölçer kurdum. Rolüyle çelişen 7 bölüm için tasarım niyetini koruyan en küçük düzeltmeleri çıkardım. Normal bölümleri ise önce ölçmeye karar verdim, çünkü 54 kişilik test grubu mağaza oyuncusunu temsil etmiyor."


## Ders 31. Kazananın laneti, bu kez ölçerek

gen1'in "%38–44" tahmini 400 oyunda tutmadı. Sebep: 60 oyunla ölçülen yüzlerce aday arasından en iyisini seçince, şansı yaver gitmiş adayı seçersin.

gen2'de üç ayrı ölçüm var:
1. **Evrim:** her aday 60 oyunla ölçülür; elitler her nesil yeniden ölçülüp ortalaması alınır.
2. **Seçim:** son neslin en iyi 3 adayı 400 oyunla.
3. **Rapor:** seçilen aday, seçimde hiç kullanılmamış bir tohumla 400 oyun daha.

Sayılar: evrimin gözünde 60 bölümün 59'u hedef bandındaydı, hedefin ortasına ortalama 1,6 puan uzaktaydı. Ayrı ölçümde 55'i bantta, uzaklık 2,6 puan. Arada kalan fark şans. Bandı tutmayan 5 slot ve eğrisi kötü 1 slot, daha uzun ikinci bir evrimle banda girdi.

**Ders:** Seçerken kullandığın sayıyı rapor etme. Seçimden bağımsız yeni bir ölçümle raporla. Sınav setini eğitimde kullanmamakla (Ders 3) aynı fikir.

## Ders 32. Kimin için zor? (deneyim ayarı)

gen1'in botları 30. bölümdeki bir oyuncu gibi oynadı, üstelik eski 12 özellikli beyinle. Bölümler ise 1–6. sıraya konacaktı; orada oyuncu deneyimsiz. Gerçek tahmin bu yüzden %0–6 çıktı.

gen2'de her bölüm kendi slotunda ölçüldü (41 ve sonrası için deneyim tavanı 40), üretimdeki 17 özellikli beyinle.

**Ders:** Model doğru olsa bile yanlış oyuncuyu taklit ediyorsa cevap yanlış olur. "Zor mu?" sorusu aslında "kimin için, ne zaman?" sorusudur.

## Ders 33. Kapı kuralı: keyif zorluğun yerine geçmez

Ödül v1 kolay bölümleri "heyecanlı" diye ödüllendirmişti (kazanma %61–96). v4'te keyif terimleri zorluğun tutmasıyla çarpılıyor. Hedef dışındaki bir bölüm keyif puanı toplayamıyor.

**Ders:** Bir hedefi kapı yap, gerisini kapının arkasına koy. Yoksa optimizasyon kolay puanı toplar.

## Ders 34. Vekil ile kural çelişirse kural kazanır

v4 ödülü, ekibin kitabındaki kuralların benim uydurduğum vekillerini kullandı ("tek başına aha", "koridor sınırı"). Kitapta Zeyd'in sevdiği an tek bir an değil, **kısa bir boğaz**: 2–4 adım art arda tek seçenek (K3). Ben GEN04'teki uzun koridor kandırmasından korkup tek adımlık anları ödüllendirmiştim. Bu, kitabın istediğinin tersiydi.

Eleştirmen ajanı v4'ün 60 bölümünden 39'unu reddetti. v4.1 kitabın kendi ölçüsünü kullandı; reddedilenler kendi adaylarından başlayarak yeniden evrildi.

**Ders:** Bir şeyi dolaylı yoldan ölçmeden önce ekibin o şeyi nasıl tanımladığına bak. Vekil, asıl tanımı unutturabilir.

## Ders 35. İkinci göz: eleştirmen

Üretici kendi ödülünü en iyiler. Onu aynı ölçüyle sınamak, kendi ödevini kendin notlamak olur. Eleştirmen başka kurallarla baktı ve v4'ün açığını buldu.

Kitabın kuralları artık ödülün içinde. Bu yüzden eleştirmen bağımsız sınav olmaktan çıktı. Yeni bağımsız gözler:
- Unity'nin resmi ölçeri (PM_120): başka bir çözüm yolu, kesin hesap;
- Zeyd'in denemesi;
- soft launch.

**Ders:** Bir ölçüyü optimize ettiğin an o ölçü bağımsız sınav olmaktan çıkar (Goodhart). Her optimizasyonun dışında, onun görmediği bir sınav bırak.

## Ders 36. Her bölüm bir hikâye; kart ölçümden yazılır

Kitabın §0 kuralı: her bölümün bir kartı olur (açılış, düğüm, kırılma, final, beklenen oyuncu). gen2'nin 60 kartının hepsi ölçümden yazıldı (`denemeler/gen2_kartlar.md`). Kimse elle doldurmadı; kartla bölüm arasında çelişki olamaz.

Oyuncunun hikâyesi üç katmanda:
- **Bölüm (dakikalar):** açılış hediyesi → düğüm (boğaz) → çığ.
- **Salon (10 bölüm):** tanıt → geliştir → bük → kasa → nefes.
- **Oyun (haftalar):** Jiggle'ları Kont'un şatosundan kurtarmak.

## Ders 37. Ölçü anlamını yitirince kaldır (ezber)

"Kayıplar hep aynı hamlede mi?" ölçüsü ezber merdivenini yakalamak içindi. Ama bombalı bölümde bomba her zaman fitilin bittiği hamlede patlar. Tek bombalı her bölüm bu yüzden "ezber" görünür. Ölçü yanlış şeyi cezalandırıyordu ve üreticiyi çok bombalı tasarımlara itiyordu. v4.1'de kaldırıldı.

**Ders:** Bir ölçünün oyunun kurallarıyla nasıl etkileştiğini kontrol et. Anlamsız bir ceza, üreticiyi anlamsız bir yöne iter.

## Ders 38. Süre gerilim yaratıyor mu? (veriyle kontrol)

Kitabın K6 kuralına göre normal bir bölümde kazanan, sürenin %15–30'u kalmışken bitirmeli. pt1'de ilk denemede kazananlar 35 bölümün medyanında sürenin %42'si kalmışken bitirdi; yalnız 4 bölüm bu banttaydı. Botlar da aynı yerde (%45–54).

Yani süre çoğu bölümde gerilim yaratmıyor; gerilim bombadan geliyor. Süreyi kısaltmak zorluğu değiştirir ve kaybı bombadan süreye kaydırır. Karar soft launch'ın gerçek kalan süre verisiyle verilecek.

**Ders:** Bir kuralı uygulamadan önce verinin o kuralın ölçtüğü şeyi söyleyip söylemediğine bak. Burada kural doğru, ama süreler bugünkü oyuna göre değil.

## Ders 39. Kuralın lafzı ve ruhu (sondaki boğaz)

v4.1 "en az bir boğaz" kuralını 42 normal bölümün 42'sinde sağladı. Ama 38'inde boğaz bölümün **sonundaydı**: son 2–4 parça tırnakla birbirine kilitli, zorunlu sırayla çıkıyordu. Üretici bunu ucuzca yaptı (birkaç tırnağı çevirmek yetti).

Kitap ise düğümü ortada istiyor: dar → genişle → dar (düğüm) → çığ. Sondaki zorunlu sıra düğüm değil. Üstelik sona konunca çığı bozuyor.

Aynı açık evin ölçüsünde de vardı: korunan 1–40'ta boğazı olan 7 normal bölümün 5'inde ve eski 41–100'de 16 bölümün 11'inde boğaz yalnız sondaydı. Düzeltme: boğaz yalnız son %30'dan (çığ bölgesinden) önce sayılıyor. Hem eleştirmende hem üreticide.

**Ders:** Optimizasyon kuralın lafzını yerine getirir, ruhunu değil. Kural yazarken "bu ölçüyü en ucuz nasıl tuttururum?" diye sor ve o kapıyı kapat.

## Ders 40. Kapı sızdırınca (ceza toplamı hedefi geçerse)

Düzeltilmiş ölçüyle onarım turu başladığında, çok zor bir bölüm (59) %74 kazanmalı bir bölüme dönüştü. Sebep: her kalan kural 1,2–2 puan ceza, zorluk hedefi ise en çok 4 puan. Üç kuralı tutturamayan bandın içindeki aday (−2 civarı), kuralları tutturup zorluğu tamamen bırakan adaydan (−0,9) kötü göründü. Üretici zorluğu feda etti.

Düzeltme: zorluk gerçek bir kapı oldu. Bandın dışındaki aday (bant yarımının ~1,3 katından uzak) her zaman banttaki her adaydan 8 puan geride. Önce bant, sonra kurallar, sonra keyif.

**Ders:** Ağırlıklı toplamda "en önemli" terim, diğerlerinin toplamından büyük değilse en önemli değildir. Vazgeçilmez bir şart varsa onu ağırlıkla değil sırayla (önce şart, sonra puan) koru.

**Mülakatta (31–40).** "Bir bölüm üreticisi kurdum: zorluk hedefi kapı, ekibin tasarım kuralları ve keyif ödülün içinde, kazananın lanetine karşı üç ayrı ölçüm. Ekibin eleştirmen ajanı ilk sürümün 60 bölümünden 39'unu reddetti. Gece üreticiyi üç kez kendi ölçüsünü kandırırken yakaladım: vekil kuralla çelişiyordu; boğazı bölümün sonuna saklıyordu; ceza toplamı büyüyünce zorluğu feda ediyordu. Her birini ölçüyü değil kuralı düzelterek kapattım. Son karar insan denemesinde ve soft launch'ta."

## Ders 41. Kime göre zor? (usta ve acemi)

gen2'nin zorluğu pt1 oyuncularına (çoğu acemi arkadaş) kalibre botlarla ölçüldü. Botların takıldığı yerler (süre, bombayı unutmak) usta bir oyuncuya engel değil. Zeyd ustaca oynadı: 41'de en doğru oyunda 20 hamle, "çok zor" 49'da 10 hamle boş pay vardı. Zorluk, parça başına 1,19 saniyelik süreden geliyordu.

gen3'te iki ölçü var:
- **Usta payı:** tasarım kapısı.
- **Ortalama oyuncu tahmini:** ikinci ölçü.

**Ders:** Zorluk bir sayı değil, bir oyuncu tipine göre bir sayı. Tasarımcı (Zeyd) usta; mağaza oyuncusu çoğunlukla değil. İkisini ayrı ölç.

## Ders 42. Kesin hesap ile benzetim

Usta payı bir benzetim değil, hesap: her bombanın en kısa kazısı dal-sınır aramasıyla bulunuyor, kilitler bekletiyor, bombaların her sırası deneniyor. Eski analizin (PM_69) 117 bombasıyla 117'si birebir aynı çıktı.

**Ders:** Gürültüsüz bir ölçü kapı olmaya uygundur. Gürültülü ölçü (bot oyunları) ödüle konur ve çok oyunla ortalanır.

## Ders 43. Ablasyon: bir engel işe yarıyor mu?

Bir engelin işe yarayıp yaramadığını anlamanın en dürüst yolu onu kaldırıp bakmak. Makine öğrenmesinde buna özellik önemi denir.
- gen2 41'in kilidi bu testte işe yaramıyor çıktı: kilitli parça ancak 25. adımda serbest kalıyor, sayaç 5 çoktan bitmiş.
- gen2 49'da da tablo aynıydı: kilitler ve duvarlar kalksa usta için hiçbir şey değişmiyor.

gen3'te her kilit ve duvar için soru şu: "Bunu kaldırsam usta payı artar ya da dar anlar azalır mı?" Artmıyorsa engel söküldü.

**Ders:** Kural "her engelin amacı olsun" ise ölçüsü "engel olmasa ne değişirdi" olmalı.

## Ders 44. Kuralları etiketli örneklerle sına

Kurallar (kapılar) Zeyd'in sözünden yazıldı, sonra Zeyd'in bölümleriyle sınandı:
- **Sevmediği:** gen2'nin 41 ve 49'u. Doğru sebeple (fazla pay) reddediliyor.
- **Sevdiği:** eski 24 ve 34. Pay kuralı onları reddetmiyor (ikisinde de pay 1). Ama süre kuralı (en az 1,7 sn / parça) 1,61–1,66 ile reddediyordu.

Sevilen bir bölümü reddeden kural yanlış yazılmıştır. Süre sınırı 1,6'ya indi.

Aşırı uyuma karşı:
- Kuralların sayıları tek bir bölümden değil, Zeyd'in sözünden ve pt1 verisinden alındı.
- Tahtalar kopyalanmadı.
- Eski bölümlerin süs duvarları (24 ve 34'te 13'er duvar, usta için hiçbiri bir şey değiştirmiyor) örnek alınmadı; Zeyd'in yeni kuralı (her duvar işe yarasın) korundu.

**Ders:** Bir kuralı yazınca hem "iyi" hem "kötü" bilinen örneklerle dene. Etiketli birkaç örnek, kuralın nerede yanlış olduğunu hemen gösterir.

## Ders 45. Yeni ölçü bilgi katıyor mu? (çapraz doğrulama)

pt1'in 30 bombalı bölümünde usta payı gerçek ilk deneme oranıyla güçlü ilişkili (sıra korelasyonu 0,61). Pay 1 → %32, pay 2 → %42, pay 5 → %59 (parça başına 2 sn).

Ama birini dışarıda bırakan sınavda:

| Model | Hata |
|---|---|
| Yalnız pay + süre | 21,5 puan |
| Botlar (v3) | 16,4 puan |
| Botlar + pay | 15,8 puan (fark anlamlı değil) |

Karar: pay tasarım kapısı olarak kullanıldı, tahmin modeline konmadı. 30 bölümle küçük bir fark ezber olabilir.

**Ders:** "İlişkili" ile "tahmini iyileştiriyor" ayrı şeyler. Yeni bir özelliği modele, görmediği verideki iyileşme kanıtlanınca koy.

## Ders 46. Tasarımcı operatörleri ve onarım

gen2 rastgele değişikliklerle arıyordu: bombayı rastgele bir yere taşı, fitili ±4 oynat. gen3'ün değişiklikleri bir tasarımcının hamleleri:
- bombayı derine koy, fitili istenen paya göre ayarla;
- kilidi bombanın kazı yoluna, parçanın serbest kaldığı andan biraz sonrasına koy;
- duvarı ustanın kullandığı çıkışa koy.

Bir de onarım adımı var: ablasyonda işe yaramadığı görülen engel hemen sökülüp aday yeniden ölçülüyor (Lamarck tarzı öğrenme).

**Ders:** Arama uzayını bilgiyle daralt. Rastgele arama, iyi tasarımı samanlıkta iğne gibi arar.

## Ders 47. Ödül-ceza sırası: önce ana kapı

İlk gen3 koşusunda ceza her ihlal için aynıydı. Normal bölüm 48'de üretici, "pay doğru ama iki küçük ihlal" olan adayı (tahmin %76–80) bırakıp "tek ihlal ama pay 0" olan adayı (tahmin %43) seçti. Ceza ihlal sayıyordu, önem değil.

Düzeltme: ana kapılar (usta payı, adillik) diğerlerinden iki kat ağır. Bundan sonra normal bölümlerin hepsi bantta ve kapılardan geçerek çıktı.

**Ders:** Cezalar eşit değildir. En önemli kuralın ihlali, küçük kuralların toplamından her zaman pahalı olmalı (Ders 40'ın kardeşi).

## Ders 48. Kuralın lafzı, yine (süs bomba)

"Süs bomba yok" kuralını "her bombanın payı küçük olsun" diye yazmıştım. Üretici kuralı tuttu: ilk hamlede serbest duran bir bombaya kısa fitil koydu. Pay küçük, ama bomba 2. hamlede alınıyor; düşünmek gerekmiyor. Bu tam olarak Zeyd'in 41 şikâyetiydi.

Normal bölümlerin hepsinde bomba anı bölümün ilk %6–29'undaydı: başta kısa bir gerilim, sonra 30 hamle boş.

Düzeltmeler:
- Kapı: hiçbir bomba en az 4 çıkış kazmadan alınamaz.
- Ödül: normal bölümde bomba anı bölümün ortasına (%30–75) gelir.

**Ders:** Kullanıcının şikâyetini kendi sözcükleriyle kurala çevir ("ilk hamlelerde serbestçe çıkan bomba"). Kendi özetinle ("payı küçük olsun") çevirirsen, optimizasyon aradaki boşluğu bulur. Teslimden önce çıktıyı şikâyet listesine karşı tek tek oku.

## Ders 49. Büyük aramanın bulamadığını küçük hedefli adım bulur

49 (62 parça, çok zor) iki evrim koşusunda (30 ve 21 dakika) tek bir kuralda takıldı: ortada en az 5 adımlık tek seçenek. Evrim aynı anda çok şeyi en iyiliyordu: ceza, ortalama oyuncu, kilitlerin ve duvarların ablasyonu.

Hedefli tırmanma başka türlü çalıştı:
- yalnız kalan kuralın ucuz ölçüsüne baktı (seçenek eğrisi, saniyeden kısa);
- tek değişiklikler denedi: kazı yoluna kilit, şerit duvarı, tırnak;
- iyileşeni tam hakemden geçirdi.

17 saniyede buldu: bombanın kazı yoluna konan bir kilit, bir süre yalnız tek parçanın ilerleyebildiği 8 adımlık bir koridor kurdu. Bu Zeyd'in sevdiği an: çok parça görünür ama ilerleten tek parça.

**Ders:** Genel arama "neredeyse olan" aday bulur. Son kuralı geçmek için o kurala özel, ucuz ölçülü, küçük adımlı bir arama yap. Ama kazanan her zaman tam hakemden geçmeli.

## Ders 50. Tasarımcının elindeki değişkene değil, oyuncunun gördüğüne bak

Kör testte Zeyd'in en çok tekrarladığı şikâyet zincirli parçalardı: yan yana, aynı hizada, tek itişte çıkıyor. Bu, tahtanın özelliği. Turda tahta sabitti, yani üç modelin de elinde değildi.

Bu yüzden aynı slotun üç sürümü neredeyse aynı puanı aldı. 49 (uzak, çapraz zincirler, 62 parça) her sürümde beğenildi; 52 ve 54 hiçbirinde.

**Ders:** Deneyi kurarken oyuncunun ilk bakışta gördüğü şeyleri (parça kesimi, zincir yeri, bombanın konumu) sabitlersen, ölçtüğün fark küçük kalır. Asıl zevk orada olabilir. Değişmeyen bir şeyi değişken gibi yorumlama: bu turun kazananı modelden çok tahta.

## Ders 51. Sıkı fitil, belli yol: kolay

Zeyd zor bölümlerde bombayı 1–3 hamle kala çıkardı. Usta payı doğru ölçmüştü. Yine de "korkutmadı, çünkü bir tane var ve belli" dedi.

Usta payı, en doğru oyunda kalan boşluğu ölçer. Yol ilk bakışta görünüyorsa oyuncu zaten en doğru oyunu oynar, boşluk küçük olsa da gerilim yoktur.

Zorluk hissi şuradan geliyor:
- **Tuzak:** doğal görünen ama yanlış bir sıra kaybettiriyor (K059B ve K059C'nin sonu; testin tek kaybı burada).
- **Tıkanma:** ilerleten parçayı bulamamak (K049C).

**Ders:** Usta payı gerekli, yeterli değil. Bir de "yanlışa ne kadar kolay düşülür" ölçülmeli. Usta yolundaki her durumda, bombayı kurtarılamaz yapan hamleleri say; bunların doğal görünenleri tuzaktır.

## Ders 52. Kalibrasyon hedefi kimin için?

Hakemin ortalama oyuncu tahmini pt1'deki yeni oyunculara ayarlı. İki rakip model bu banda oturmak için süreyi açtı ve tahtayı başka yerden sıktı. Tahmin %22–27'ye indi, ama Zeyd bölümleri ilk denemede rahat geçti. En beğendiği iki bölümün tahmini %49 ve %25'ti.

**Ders:** Ölçünün hedefi ile insanın hedefi farklı kişiler için olabilir. Bir sayıyı tutturmak (bant) onu üreten şeyi (gerilim, tuzak) üretmez. Bandı sınır olarak kullan, hedef olarak değil. Asıl hedefi doğrudan ölç (usta payı, tuzak, boğaz) ve insanla doğrula.
