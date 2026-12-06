# PM_131 tur 2: bulgular ve düzeltmeler

Build #2 (tur 1 düzeltmeleri), 390×844, 9 bölüm × 4 tarz = 36 koşu, 2 paralel tarayıcı. Hepsi kazandı.

Sıfır tolerans ölçümü: yutulan dokunuş **0** (tur 1'deki hızlı fiske kaybı 2 paralelde yok), eksik/yedek harf **0**, yerleşim çakışması **2** (ikisi de 3. bölüm).

| # | Bölüm | Ağırlık | Bulgu | Düzeltme |
|---|---|---|---|---|
| 1 | Kilit (3) | KRİTİK | "Bir hamle daha!" ve "Bunu çıkarınca…" adımlarında elin bileği kilitli aydınlık parçaya biniyor (52×7 ve 9×29 pt) | Elin yer seçimi artık başka aydınlık parçaları ve yollarını da yasak alan sayıyor. Ara koşu (build #3): çakışma 0 |
| 2 | Zincir (7) | ÖNEMLİ | İki satırlı kutu ("Bu ikisi ZİNCİRLİ…") alt banda sığmıyor (kutu 120 pt, bant 118): çerçevenin üstüne ve alt sıraya biniyor | Sahneli derslerde alt bant 124 pt; tahta biraz küçülüyor |
| 3 | Zincir (7) | ÖNEMLİ | "dene" adımında el aşağı iterken alt bandın tepesini alıyor; kutu tahtanın üst sıralarına çıkıyor (PM §4.4: kutu alt bantta) | Kutunun alt banttaki yeri elden önce ayrılıyor (bandın dibi); el oraya girmeden itiyor. Kutu alt bandın tamamında aranıyor (yalnız tepesinde değil) |
| 4 | Bomba (11) | ÖNEMLİ | "Bunlar BOMBA…" ve "0 olunca patlar" adımlarında kutu tahtanın alt sırasına biniyor (aynı neden: #2) | #2 ile |
| 5 | Makas (6), Çekiç (13) | ÖNEMLİ | Başlık kaldırılınca sol üstte yalnız kalan booster simgesi tahtanın üstünde süzülüyor | Başlık yoksa simge de yok |
| 6 | Değnek (25) | izlenecek | "Şimdi onayla." kutusu tahtanın alt sırasında (alt bantta Değiştir! ve el var, karartma yok) | Kural 2 (tahtanın boş kısmı) içinde; kör izleyiciye soruluyor |
| 7 | Çekiç (13) | izlenecek | Çekiç uçarken "Harika!" kutusunun kenarından geçiyor (anlık) | Kör izleyiciye soruluyor |
| 8 | Testçi | — | Kutunun nereye konduğu kayda geçmiyordu | `run.json`'da her adımın kutu, el, sahne dikdörtgenleri ve yeri (1/2/3) |

Ekranlar (`docs/art/pm131/ekranlar/`): alt gezinme çubuğu 390×844 ve 430×932'de kenarları ve altı kaplıyor; çıkış onayı %72 genişlik, Hayır/Evet, dışarı dokununca kapanıyor, Evet menüye dönüyor; font karesi (3x) temiz.
