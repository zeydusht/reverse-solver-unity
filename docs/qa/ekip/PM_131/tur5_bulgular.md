# PM_131 tur 5 (son tur): bulgular

Build #7. Yeni oyuncu testi 390×844 (`tur5/`) ve 390×664 (`tur5_664/`, Zeyd'in Safari'deki boyu), 4 tarz × 9 ders.

| Ölçü | 390×844 | 390×664 |
|---|---|---|
| Kazanılan | 36/36 | 36/36 |
| Yerleşim çakışması (denetim) | 0 | 0 |
| Yutulan dokunuş | 0 | 0 |
| Eksik/yedek harf | 0 | 0 |
| Hata (istisna) | 0 | 0 |

## Kör izleyici (664 kareleri): 9/9 kuralı doğru söyledi

| Ders | Kural | Sonucu karede gördü mü |
|---|---|---|
| 1 | doğru | mini sahneden ve yazıdan |
| Kilit (3) | doğru | **gördü** (kilit kırmızı, parça kıpırdamıyor) |
| Makas (6) | doğru | yazıdan |
| Zincir (7) | doğru | **gördü** (takılma) |
| Bomba (11) | doğru | yazıdan (patlamayı görmedi) |
| Çekiç (13) | doğru | kırılmayı gördü, gerekliliği yazıdan |
| Saat (18) | doğru | **gördü** (0:30'da donmuş süre) |
| Duvar (21) | doğru | yazıdan (çarpmayı hareket olarak görmedi) |
| Değnek (25) | doğru | yazıdan (düzleşmeyi görmedi) |

## Kör izleyicinin ve eleştirmenin bulduğu, denetimin kaçırdığı

| # | Ders | Ağırlık | Bulgu | Sonuç |
|---|---|---|---|---|
| 1 | Zincir (7) | ÖNEMLİ | Mini sahnede çift dışarı kayarken zincir solmuyor, altyazının ("so●a") ve çerçevenin dışına iniyor (844'te de) | Düzeltildi (build #8): kayış sahnenin alanında biter, ip parçalarla solar |
| 2 | Bomba (11) | ÖNEMLİ | Patlama parlaması "Bölüm biter!" yazısını okunmaz yapıyor (kırmızı yazı turuncu üstünde) | Düzeltildi: krem yazı, koyu kırmızı kenar, patlamayla hemen görünür |
| 3 | Kilit (3) | ÖNEMLİ | Ders kutusu açıkken eski "Kilit 3 hamle sonra açılacak." balonu da çıkıyor, tahtanın alt sıralarını ve ikinci kilidi örtüyor | Düzeltildi: ders adımında balon yok (tek yazı) |
| 4 | Değnek (25) | ÖNEMLİ | Onay adımında "Şimdi onayla." kutusu karartmasız tahtanın alt sırasına biniyor (844'te de) | Düzeltildi: karartma yokken kutu tahtaya konmaz; onay adımında temiz yer yoksa kutu yok, eldiven "Değiştir!"de, başlığın altında "Bir bölge seç, sonra onayla" |
| 5 | Saat (18) | ÖNEMLİ | "Süre yeniden akıyor" kutusu kısa kalıyor, karelere girmedi | 2,4 sn'ye uzadı |
| 6 | Makas, Çekiç | KRİTİK (Codex) | Oyuncu aracı yardımsız kullanmıyor | **Açık**, kapsam: PM'e soru |
| 7 | Değnek (25) | KRİTİK (Codex) | Önce/sonra resimleri 664'te küçük, farkı görülmüyor | **Açık** |
| 8 | Hepsi | ÖNEMLİ (Codex) | Şerit soluk; 664 saatte 13 hareketin 1'inde şerit yok | **Açık** |
| 9 | Zincir, Bomba, Değnek | ÖNEMLİ (Codex) | 664'te tahta %60'a iniyor (§2 sınırı %85) | **Açık**, PM'e soru |

Yanlış alarm: "Sandıga dokun!" (karede "Sandığa", doğru); 1. bölüm açılışında Jigo kutusu karanlık tahtada (kural 2, iki satır + dokun işareti 664'te üst banda sığmıyor).

## Durum: BİTMEDİ

Tur sınırı 5 doldu. 1–5 düzeltildi ve kendi kontrolümle doğrulanacak (build #8; 6. tur yok). 6–9 açık: ikisi PM kararı (booster derslerinde yardımsız kullanım, kısa ekranda tahtanın %85 altı), ikisi tasarım işi (değneğin önce/sonrası, şeridin görünürlüğü).
