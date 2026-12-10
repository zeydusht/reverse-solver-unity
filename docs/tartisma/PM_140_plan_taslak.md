# PM_140 uygulama planı (taslak, Claude Code)

0. **p139 yayını:** gh-pages c7b64c68 gönderildi (52008166..c7b64c68). Canlı verify ve `web-p139` satırı arka planda.

1. **Ölçer (önce):** Oyunun kendisine bir "girdi kilidi" sayacı (`&qa=1`) ekle.
   - Her karede ders gösterimi (adımlar, 1. bölümün rehberi) sürerken hiçbir dokunuş işe yaramıyorsa ve parça hareket etmiyorsa (kayma, takılma sekmesi, çıkış uçuşu) ölü süre birikir.
   - Neden etiketleri: `bekle` (adım arası sessizlik), `kapi` (açıklama kapısı), `takildi` (hata adımının beklemesi), `ovgu`, `sahne`, `kurulus`.
   - Adım başına ve toplam olarak tester durumunda: `dead`.
   - Önce bu sayaçla bugünkü davranışı build A olarak ölç (düz ve sabırsız, 844). Sonuç `ders_denetim.md`'nin "önce" sütunu.
   - Denetim tablosu: adım, tür, kilit süresi ve nedeni, hamleden sonraki yönergeye kadar geçen süre, başka parça oynanabiliyor mu. Kod + ölçüm.

2. **Tempo:**
   - PM_133'ün 1,0 sn sessizliği (`Quiet133`) derslerde ve 1. bölümde 0'a iner. Sıradaki yönerge, hareket bitince (çıkış uçuşu, takılma sekmesi) ≤ 0,1 sn sonra gelir.
   - Kilit açılma, makas erimesi, patlama gibi sonuçlar ekranda oynamaya devam eder ama yönergeyi ve girdiyi tutmaz.
   - Dersin başı: dağıtım bitince hemen (0,3 sn ek yok).

3. **Açıklama:**
   - Bütün kapılar 0,3 sn: `TapGate130`, sahne kapıları 2,4 ve 3,0 sn, kilit 1,6 sn, zincir sahnesi.
   - Kendi kendine geçen kısa söz (`sure`) dokunuşla da geçer.
   - Tahtada bir parçaya basmak açıklamayı kapatır. Yeni adım o parçaya izin veriyorsa (serbest ya da adımın parçası) aynı basış sürüklemeye devam eder.

4. **Hata adımı** ("it, takıldığını gör"):
   - Takılma sekmesi biter bitmez nedeni söyleyen satır gelir. Bugün kırmızı 1,2 sn + 1,0 sn + `bekle` 2,2 / 0,9 sn.
   - Satır bir açıklama gibi geçer: 0,3 sn sonra dokunuş ya da tahtada basış.
   - Kırmızı yanıp sönme arkada sürer, girdiyi tutmaz.

5. **Övgü** ("Harika!"):
   - Adımı ve girdiyi durdurmaz. Sıradaki yönerge hemen gelir.
   - "Harika!" çıkan parçanın yanında yükselip sönen kısa söz olur (ders kutusunda 0,8 sn bekleme yok).

6. **Zorunlu adım ≤ 2** (tutorial.json):
   - **Sayım:** Güçlendiricinin kullanımı (düğme + hedef + onay) tek adım sayılır.
   - **Kilit (3):** lock_try (zorunlu 1) → "Her hamlede sayı 1 azalır" serbest (kilit açılana kadar, her parça). Ara adımlar lock_again ve lock_last kalkar. → lock_go (zorunlu 2).
   - **Zincir (7):** chain_try (1) → chain_open serbest (el öneri; çift kurtulana kadar) → chain_go (2).
   - **Bomba (11):** bomb_try (1) ve bomb_go (2) zaten 2. bomb_both bir açıklama değil, bomb_go'nun başında kısa sarsıntı.
   - **Duvar (21):** wall_try (1), wall_why takılma satırı olur, wall_go (2).
   - **Makas (6):** kullanım (1) → lesson_freed serbest → when.
   - **Değnek (25):** wand_try (1) → kullanım (2) → freed serbest → when.
   - **Saat (18):** kullanım (1).
   - **Çekiç (13):** kullanım (1) → bombaya vur (ret; kural, zorunlu 2) → freed. Freed zorunlu kalırsa 3 olur; gerekçe raporda (bomba patlar).
   - **Bölüm 1:** adımlar aynen, yalnız beklemeler kısalır.

7. **Sorulmadan ipucu:**
   - "İlk destek" (`SoftFirst133`) yalnız 1. bölüm.
   - 5 sn ipucu (`SoftScope133`) yalnız bölüm 1–3; ders bölümlerinin serbest kısmı dahil, 4+ yok.
   - 6'nın başındaki "Bak, bunu çıkarabilirsin." bu. Önce kareyle doğrula.

8. **§2:**
   - 664 satır eli %70.
   - Yol şeridi duvarlı kenarda duvarda biter, her boyda: taşma yok, şerit duvar çizgisinde durur.
   - PRODUCT.md kayıtları.

9. **Süre:**
   - Yavaş testçi 1–13 (844), §1'den sonra.
   - Biten ya da kalan süre < %15 ise yeni süre = süre × 1,2, 5'e yukarı yuvarla.
   - `version` +1. Tablo raporda.

10. **Testçi:**
    - Sabırsız tarz her ders adımında önce başka bir parçayı da iter. Takıldığı her anı ve süresini yazar.
    - Ölü süre oyunun sayacından.
    - "Bölüm başından serbest oyuna" = `showSec`.

11. **Kontrol:**
    - EditMode testleri; yerel verify ve p140.
    - Testçi:
      - 9 ders × düz/sabırsız × 844/664;
      - 1–13 yavaş;
      - 10 düz × 2 boy.
    - Kör izleyici: 3, 7, 11, 25 ve 21 (664).
    - Codex sonuç 1 tur.
    - Temizse TestFlight 15 yalnız Ekip, `ios-1.0.0(15)`.

## Cevaplar (Codex eleştirisine)
