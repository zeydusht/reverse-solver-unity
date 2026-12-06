# PM_131 önizleme hazır — durum: BİTMEDİ

**Önizleme (ayrı klasör, `live/` ve `magaza/`'ya dokunulmadı):** https://zeydusht.github.io/reverse-solver-unity/p131/?lang=tr
Canlı adreste bayraksız doğrulama **4/4** (açılış 40/40, K1 12/12, FPS 59.9, kart 593 pt).

**Pano:** `docs/art/pm131/dersler.png` (390×664, Zeyd'in Safari boyu; her adım + sağda Toon Blast karesi). 844 boyu: `dersler_844.png`. Karelerin kaynağı: `docs/qa/ekip/PM_131/son_664/KAYNAK.md`.

## Neden BİTMEDİ
Tur sınırı (5) doldu. 5. turda bulunan 9 maddenin 5'i düzeltildi ve build #8'de kendi kontrolümle doğrulandı (6. tur yok). 4 madde açık; ikisi PM kararı, ikisi tasarım işi:

| # | Ders | Ağırlık | Açık kalan | Ne gerekiyor |
|---|---|---|---|---|
| 6 | Makas, Çekiç | KRİTİK (Codex) | Oyuncu aracı yardımsız hiç kullanmıyor; üç adım da gösteriliyor | **PM sorusu:** derse "şimdi sen kullan" adımı eklensin mi? (§4.7 "yalnız 4 değişiklik" dediği için eklemedim) |
| 7 | Değnek (25) | KRİTİK (Codex) | Önce/sonra resimleri 664'te küçük, fark seçilmiyor; kör izleyici "düzleşmeyi görmedim" dedi | Tasarım: değişen çıkıntıları renkle işaretlemek ya da resmi büyütmek |
| 8 | Hepsi | ÖNEMLİ (Codex) | Şerit soluk; 664 saat dersinde 13 hareketin 1'inde şerit yok | Tasarım: şeridin parlaklığı ve kısa hareketteki boşluk |
| 9 | Zincir, Bomba, Değnek | ÖNEMLİ (Codex) | 664'te mini sahneli derslerde tahta %60'a iniyor (§2'deki sınır %85) | **PM sorusu:** kısa ekranda sahne mi küçülsün, tahta mı? (Sahne 40 pt kareyle sığıyor; %85'te sahne ya da kutu taşıyor) |

## Düzeltilenler (5. tur → build #8)
| Ders | Bulgu | Sonuç |
|---|---|---|
| Zincir (7) | Mini sahnede zincir çerçeveden ve yazının üstüne taşıyordu | Kayış sahnenin içinde biter, ip parçalarla solar |
| Bomba (11) | "Bölüm biter!" patlamada okunmuyordu | Krem yazı, koyu kırmızı kenar |
| Kilit (3) | Ders kutusuyla eski kilit balonu aynı anda çıkıyordu | Ders adımında tek yazı |
| Değnek (25) | "Şimdi onayla." kutusu karartmasız tahtaya biniyordu | Karartma yokken kutu tahtaya konmaz |
| Saat (18) | "Süre yeniden akıyor" çok kısa kalıyordu | 2,4 sn |

## Ölçümler
| | 5. tur 390×844 | 5. tur 390×664 | build #8 kontrol 664 / 844 |
|---|---|---|---|
| Kazanılan | 36/36 | 36/36 | 5/5 / 3/3 |
| Yerleşim çakışması | 0 | 0 | 0 / 0 |
| Yutulan dokunuş | 0 | 0 | 0 / 0 |
| Eksik/yedek harf | 0 | 0 | 0 / 0 |
| Hata | 0 | 0 | 0 / 0 |

Kör izleyici (664): 9/9 ders kuralını kendi cümlesiyle doğru söyledi; sonucu karede **gördüğü** 4 ders (1, kilit, zincir, saat), diğer 5'te yazıdan anladı (ayrıntı `docs/qa/ekip/PM_131/tur5_664/kor_izleyici.md`).

Çıkış onayı (§5) ve alt çubuk (§6): `docs/art/pm131/ekranlar/` (390×844 ve 430×932).

## Süreç notu
Codex sonuç eleştirisi bu görevde yalnız 5. turda çalıştı (1–4. turlarda denetim, dokunma, font testi ve kör izleyici vardı, Codex yoktu). Codex: 2 çağrı (plan 52 sn, sonuç 64 sn).

## Oynama linkleri (önizleme)
- 1: https://zeydusht.github.io/reverse-solver-unity/p131/?lang=tr&icerik=gomulu&lv=1
- 3 kilit: https://zeydusht.github.io/reverse-solver-unity/p131/?lang=tr&icerik=gomulu&lv=3
- 6 makas: https://zeydusht.github.io/reverse-solver-unity/p131/?lang=tr&icerik=gomulu&lv=6
- 7 zincir: https://zeydusht.github.io/reverse-solver-unity/p131/?lang=tr&icerik=gomulu&lv=7
- 11 bomba: https://zeydusht.github.io/reverse-solver-unity/p131/?lang=tr&icerik=gomulu&lv=11
- 13 çekiç: https://zeydusht.github.io/reverse-solver-unity/p131/?lang=tr&icerik=gomulu&lv=13
- 18 saat: https://zeydusht.github.io/reverse-solver-unity/p131/?lang=tr&icerik=gomulu&lv=18
- 21 duvar: https://zeydusht.github.io/reverse-solver-unity/p131/?lang=tr&icerik=gomulu&lv=21
- 25 değnek: https://zeydusht.github.io/reverse-solver-unity/p131/?lang=tr&icerik=gomulu&lv=25

**Bekliyorum:** PM onayı (Zeyd'in yapıştıracağı mesaj). Onay gelince `magaza/`, verify 4/4, `RAPOR.md`. iOS build yok.
