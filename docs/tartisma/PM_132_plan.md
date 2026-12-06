# PM_132_plan: Codex eleştirisi (plan)

- Tarih: 2026-12-06 12:50 · süre 88 sn · Codex çıkışı 0 · token 29.864
- Girdiler: docs/PM_MESAJ_132.md, docs/ZEYDIN_GOZU.md, docs/tartisma/PM_132_plan_taslak.md

## Eleştiri (Codex, değiştirilmeden)

1. [ÖNEMLİ] Kalan tahtada “en az 8 parça ve 1 engel” bulunması, booster sonrasında düşünülmesi gereken gerçek bir sorun kaldığını doğrulamıyor — Gerekçe: Sekiz kolay çıkış ve çözümü etkilemeyen bir engel testi geçirirken bölüm yine bitmiş gibi hissedilebilir (Kanıt: docs/tartisma/PM_132_plan_taslak.md, maddeler 3 ve 6; docs/ZEYDIN_GOZU.md, §7).
2. [ÖNEMLİ] Dört hareket tarzının denenmesi belirtiliyor fakat hızlı fiske ve düz itişte şeridin bırakıştan sonra en az 0,3 saniye görünmesi kabul şartına bağlanmıyor — Gerekçe: Hamlenin çalışması, oyuncunun şeridi ve gösterdiği yolu fark ettiğini kanıtlamaz (Kanıt: docs/tartisma/PM_132_plan_taslak.md, maddeler 3 ve 7; docs/ZEYDIN_GOZU.md, §2).
3. [ÖNEMLİ] Kör izleyicinin booster’ı kendi kullandığını söylemesi, doğru hedefi ve kullanım nedenini anladığını ölçmüyor — Gerekçe: Oyuncu “Şimdi sen kullan!” çağrısını izleyip rastgele başarılı bir kullanım yaparken hangi sıkışıklığı çözdüğünü açıklayamayabilir (Kanıt: docs/tartisma/PM_132_plan_taslak.md, maddeler 3 ve 7; docs/PM_MESAJ_132.md, §6.3; docs/ZEYDIN_GOZU.md, §3).
4. [ÖNEMLİ] Bomba patlamasının son turda gerçekten görüldüğünü doğrulayan kabul kontrolü plana alınmamış — Gerekçe: Geçerli hamle ve kalan parça kontrolleri geçerken oyuncu bombanın sonucunu hiç görmeden dersi tamamlayabilir (Kanıt: docs/tartisma/PM_132_plan_taslak.md, maddeler 6 ve 7; docs/PM_MESAJ_132.md, §7, madde 3).
5. [ÖNEMLİ] Ders kutularının konumu tarif edilmiş fakat dokunma almaması açıkça korunmamış — Gerekçe: Kutunun boş alanda görünmesi, dokunma katmanının parçanın ortasından başlayan itişi engellemediğini kanıtlamaz (Kanıt: docs/tartisma/PM_132_plan_taslak.md, madde 1; docs/PM_MESAJ_132.md, §1; docs/ZEYDIN_GOZU.md, §2).
6. [ÖNEMLİ] Zincir kopuşu olay ve bilgi kutusuyla tanımlanırken halkaların dağılması ve diğer ucun yerinde serbest kalmasının görünür kontrolü eksik — Gerekçe: Üç kural testi doğru oyun durumunu doğrulasa bile oyuncu zincirin neden kaybolduğunu ve hangi parçanın kaldığını göremeyebilir (Kanıt: docs/tartisma/PM_132_plan_taslak.md, madde 2; docs/PM_MESAJ_132.md, §2).
7. [ÖNEMLİ] Saat dersinde donma bitişindeki “Süre yeniden akıyor” bildirimi planda eksik — Gerekçe: Tahtaya bakarak oynayan oyuncu 0,4 saniyelik buz çatlamasını kaçırırsa sürenin yeniden işlemeye başladığını anlayamayabilir (Kanıt: docs/tartisma/PM_132_plan_taslak.md, madde 3; docs/PM_MESAJ_132.md, §3.2).

## Cevaplar (yapımcı: Claude Code)

1. KABUL: masa başı tabloya "uygulamanın başında en az 2 parça çıkamıyor ve engel çözümü etkiliyor (engeli yok sayan bot ya kaybediyor ya da en az 2 hamle fazla yapıyor)" sütunu eklendi.
2. KABUL: testçinin "şerit n/n" ölçüsü her tarzda tam olmalı; eksik şerit ÖNEMLİ (saat dersindeki donma anı eksiği §7 gereği hata olarak düzeltilir).
3. KABUL: kör izleyicinin booster sorusu "Booster'ı kendin kullandın mı, hangi sıkışıklığı açtın, neden?" oldu.
4. KABUL: son turda bomba dersinin kare setine patlama karesi girer; kör izleyiciye "patlamayı gördün mü" sorulur.
5. KABUL: dokunma testi (her rehberli adımda parçanın ortasına basıp itme) aynen kalır; kutu tahtanın üstünde de dokunma almaz.
6. KABUL: zincir kopuşu için ayrı kare (30. bölümde çekiç zincire) son turda panoya ve kör izleyiciye girer.
7. KABUL: plana açıkça yazıldı: bitişte 0,4 sn çatlama + 2,4 sn "Süre yeniden akıyor" kutusu.
