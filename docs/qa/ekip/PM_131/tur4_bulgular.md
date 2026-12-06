# PM_131 tur 4: bulgular ve düzeltmeler

Build #5 (tur 3 düzeltmeleri).

- **390×844** (`tur4/`): 36 koşu, 2 paralel, hepsi kazandı. Yutulan dokunuş **0**, yerleşim çakışması **0**, eksik/yedek harf **0**. Saat (18) sabırsız oyuncu donma bitince parçayı itti, hamle oldu.
- **390×664** (`tur4_664/`, düz itiş): Zeyd'in ekran görüntüsünde oyun Safari'nin içinde ~390×670 alanda açılıyor; telefondaki gerçek boy bu. 9 koşu, hepsi kazandı, dokunuş 0, harf 0, **yerleşim 7 çakışma**.

Neden: 664'te HUD ile booster çubuğu arasında ~423 pt kalıyor. Sahneli dersler (1, zincir, bomba, değnek) üstte 162, altta 138 pt bant istiyor; tahta %72'nin altına inemediği için bantlar eziliyordu, kutu da tahtaya düşüyordu.

| # | Bölüm | Ağırlık | Bulgu (664) | Düzeltme |
|---|---|---|---|---|
| 1 | 1 | ÖNEMLİ | "Takıldı!" kutusu tahtanın üst sırasına, aydınlık parçanın üstüne bindi (62×17 px); alt bant 92 pt'lik kutu+işarete yetmiyordu | Kısa ekranda önce bantlar içeriklerinin en azına iner (sahne bandı 110 pt + boşluklar; Jigo kutusu + dokun işareti), sonra hücre. Seviye 1'in tahtası 52 pt hücrede kalıyor (önce 55) |
| 2 | Makas (6) | ÖNEMLİ | Eklemdeki eldiven booster çubuğuna girdi (71×42 px); "MAKASI seç!" tahtanın alt sırasının üstüne düştü | Eldiven çubuğun 8 pt üstünde durur; tahta 44 pt hücreye kadar küçülür, alt bant açılır |
| 3 | Zincir (7) | ÖNEMLİ | Giriş kutusu temiz yer bulamadı, rozete bindi (30×29 px); "dene" ve "kurtar" adımlarında el çubuğa 8 px girdi | Sahne bandı 110'a, alt bant 104'e iner, hücre 40 pt; iki satırlık kutunun dokun işareti sığmazsa kutunun **yanına** gelir |
| 4 | Bomba (11) | ÖNEMLİ | İki satırlı 2 adımın kutusu temiz yer bulamadı: aydınlık parçaya (62×45 px) ve rozete (28×28 px) bindi | 3 ile aynı |

Ölçüm (EditMode testi `TheLessonsFitAShortScreen`, 390×664): seviye 1 hücre 52 / üst bant 123 / alt bant 107; zincir, bomba, değnek 40 / 122 / 104; makas 44 / 104 / 63; çekiç, saat 54 / 105 / 65. 390×844'te değişen yok.

**PM'e soru:** 664'te sahneli derslerin tahtası 40 pt hücreye (doğal boyun ~%60'ı) iniyor; §2'deki "%85'e kadar" sınırının altında. Alternatif tahtayı büyük tutup kutuyu tahtanın karanlık kısmına koymak; ama 4×4 tahtada boş karanlık yer yok.

## Kendi kontrolüm (build #6, 390×664, düz itiş; tur sayılmaz)

1, makas, zincir, bomba: yerleşim **0**, dokunuş 0, harf 0. Zincir ve bombanın iki satırlı kutuları alt bantta (yer 3), sahne 110 pt.

| # | Bölüm | Ağırlık | Bulgu | Düzeltme (build #7) |
|---|---|---|---|---|
| 5 | Değnek (25) | ÖNEMLİ | "Değiştir!"e dokunan eldiven kelimenin alanına 12×3 px değdi (40 pt hücrede elin aday noktaları daraldı) | Dokunma adımında aday noktalar düğmenin kendi boyuna göre de var (kelimenin yanı, düğmenin üstünde) |
| 6 | Hepsi | ÖNEMLİ (önlem) | Elin seçiminde booster çubuğu yalnız duvar dersinde yasaktı | Çubuk her adımda yasak (çubuktaki düğmeye dokunma adımı hariç) |
