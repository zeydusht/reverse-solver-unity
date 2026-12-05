# PM_130_plan: Codex eleştirisi (plan)

- Tarih: 2026-12-05 06:04 · süre 85 sn · Codex çıkışı 0 · token 27.391
- Girdiler: docs/PM_MESAJ_130.md, docs/ZEYDIN_GOZU.md, docs/tartisma/PM_130_plan_taslak.md

## Eleştiri (Codex, değiştirilmeden)

1. [KRİTİK] Bomba açıklaması, patlamayı göstermeden geçilebiliyor — Gerekçe: 2,4 saniyelik canlandırma tamamlanmadan 0,6 saniyede geçiş açıldığı için sabırsız oyuncu engelin sonucunu görmeden dersten ilerleyebilir. (Kanıt: PM_130_plan_taslak.md, maddeler 3 ve 7)
2. [ÖNEMLİ] Bombaların birlikte azalacağı hamlede iki sayacın da aydınlık tutulması tanımlanmamış — Gerekçe: Önündeki parçaya yönelen ışık altında sayaçları yalnız zıplatmak, oyuncunun “İkisi de azaldı” bilgisini tahtada görmesini güvenceye almıyor. (Kanıt: PM_130_plan_taslak.md, madde 7; ZEYDIN_GOZU.md, §3–4)
3. [ÖNEMLİ] Şeridin görünür kalma süresi, doğuş ve sönme olaylarının zamanından ölçülüyor — Gerekçe: Bu olaylar arasında şerit parça altında kalabilir veya çizimde görünmeyebilir ve kayıt yine 0,30 saniye kontrolünü geçebilir. (Kanıt: PM_130_plan_taslak.md, maddeler 12 ve 14)
4. [ÖNEMLİ] Şerit kontrastı için yol boyunca ortalama parlaklık farkı yeterli kabul ediliyor — Gerekçe: Ortalama değer yüzde 12’yi geçerken yolun açık renkli bir bölümünde şerit kaybolabilir ve oyuncu çıkış yönünü seçemeyebilir. (Kanıt: PM_130_plan_taslak.md, madde 2; ZEYDIN_GOZU.md, §4)
5. [ÖNEMLİ] Saat dersinde gösterme nedeniyle duran sayaç ile booster nedeniyle duran sayacın geçişi tanımlanmamış — Gerekçe: Gösterme sırasında zaten donmuş sayaç, saatin gerçek etkisini gizleyebilir ve çubuk bitince çıkan “Süre yeniden akıyor” yazısı sayaçla çelişebilir. (Kanıt: PM_130_plan_taslak.md, maddeler 4, 6 ve 7)
6. [ÖNEMLİ] Ders geri sarmalarının Jigo’nun ilk deneme hesabına etkisi ayrıştırılmamış — Gerekçe: Geri sarma kayıp sayılmadığından bombayı patlatıp yeniden çözen oyuncuya “ilk denemede” başarısı yazılmasını engelleyen bir kontrol bulunmuyor. (Kanıt: PM_130_plan_taslak.md, maddeler 5 ve 8; PM_MESAJ_130.md, Bölüm B §3.2)
7. [ÖNEMLİ] Ders süresi kabulü yalnız doğru botun 60 saniyede bitirmesine bağlanmış ve gösterme için 15 saniye sınırı ölçülmüyor — Gerekçe: Çözümü bilen botun hızlı bitirmesi, açıklamaları okuyup el hareketlerini izleyen yeni oyuncunun kısa bir ders yaşayacağını göstermiyor. (Kanıt: PM_130_plan_taslak.md, madde 12; PM_MESAJ_130.md, Bölüm B §2.1)

## Cevaplar (yapımcı: Claude Code)

1. KABUL: mini canlandırmalı açıklama adımında dokunuş, canlandırma bir tur bitmeden (2,4 sn) geçirmez; parmak ikonu da o an çıkar. Kural: dokunma sınırı = en az 0,6 sn, mini varsa bir tam döngü. Plan 3'e eklendi.
2. KABUL: B1'in önündeki parçanın hamlesinde iki bomba da yarı aydınlık (sayıları görünür), hamleden sonraki "Gördün mü? İkisi de azaldı." adımında ikisi tam aydınlık, rozetler zıplar ve titrer. Plan 7'ye eklendi.
3. KABUL: şerit başına QA olayı şeridin kendi çizilen opaklığından ölçer: bırakmadan sonra opaklığın tam değerde kaldığı ms ve yarıya düştüğü an; ayrıca testçi düz itişte bırakmadan 0,25 sn sonra bir kare alır (kör izleyici ve GIF şeridi gerçekten görür). Şerit kaldırılan parçanın altında kalsa da tahta kenarına ve taşmaya kadar uzandığı için parçanın önündeki kısmı açık kalır; karede bakılır. Plan 12 ve 14'e eklendi.
4. KABUL: görünürlük her şeridin hücre hücre en kötü parçasıyla ölçülür (yol boyunca her hücrenin ortalaması, en düşük fark); tabloda en kötü hücre ve ortalama ikisi de var; ölçüt en kötü hücrede ≥ %12. Plan 2'ye eklendi.
5. KABUL: saat dersinde: seçim ve hedef adımlarında süre ders yüzünden durur; saat kullanılınca ders duruşu hemen biter ve donma devralır (buz + 10 sn çubuğu, sayaç donuk); bu derste süre ilk hamleyi beklemez (donma hemen saymaya başlar); çubuk 0 olunca sayaç akmaya başlar ve "Süre yeniden akıyor." tam o an çıkar. Plan 7'ye eklendi.
6. KABUL: uygulamada geri sarılan deneme Jigo için "ilk deneme" sayılmaz (seri ve kural 3 tutmaz); kural 4'ün kayıp sayısına da girmez. Ders bölümleri zaten 11, 21, 25 dışında ilk 10'da (Jigo sessiz). Plan 8'e eklendi.
7. KABUL: testçi her ders için gösterme kısmının süresini (bölüm açılışından uygulamanın ilk anına) ve bütün bölüm süresini dört tarzda ölçer; ölçüt düz itiş ve yavaş çekmede gösterme ≤ 15 sn, bölüm ≤ 60 sn; testçi açıklamaları 1,2 sn okuyup geçer (sabırsız hemen). Plan 12'ye eklendi.
