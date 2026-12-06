# PM_133_plan: Codex eleştirisi (plan)

- Tarih: 2026-12-06 16:53 · süre 92 sn · Codex çıkışı 0 · token 24.797
- Girdiler: docs/PM_MESAJ_133.md, docs/ZEYDIN_GOZU.md, docs/tartisma/PM_133_plan_taslak.md

## Eleştiri (Codex, değiştirilmeden)

1. [KRİTİK] Tempo kontrolü yalnız yeni yazının zamanını ölçüyor, önceki kutunun sonuç boyunca kaldırıldığını doğrulamıyor — Gerekçe: Zaman farkı testi geçerken oyuncu kesilmeyi veya takılmayı hâlâ yazının arkasında görebilir. (Kanıt: PM_133_plan_taslak.md, madde 1; PM_MESAJ_133.md, §1)

2. [KRİTİK] Dört hareket tarzı sayılmış ancak hızlı fiske ve düz itişte şeridin bırakıştan sonra en az 0,3 saniye görünmesi kabul koşuluna bağlanmamış — Gerekçe: “Dört tarz denendi” kaydı, oyuncunun yön yardımını gözle seçebildiğini kanıtlamaz. (Kanıt: PM_133_plan_taslak.md, maddeler 4 ve 12; ZEYDIN_GOZU.md, §2)

3. [KRİTİK] Yardımsız uygulamanın başarısı tanımlanmamış; uygulama kısmında yalnız beş saniyelik ipucundan söz ediliyor — Gerekçe: Oyuncunun aynı engeli yardım almadan çözmesi ve kuralını kendi cümlesiyle açıklaması doğrulanmadan rehberli hareketi taklit etmesi öğrenme sayılabilir. (Kanıt: PM_133_plan_taslak.md, maddeler 2, 3 ve 12; ZEYDIN_GOZU.md, §3)

4. [ÖNEMLİ] Booster sonrasında eklenen parça çıkarma adımının ardından en az sekiz parça ve anlamlı bir engel kalması plana ve kabul kontrollerine alınmamış — Gerekçe: Oyuncu yeni öğrendiği etkiyi gördükten sonra düşünmesini gerektiren bir tahta bulamayabilir. (Kanıt: PM_133_plan_taslak.md, maddeler 3 ve 11; PM_MESAJ_133.md, §3)

5. [ÖNEMLİ] Saat dersi de diğer booster’larla aynı “kurtulan parçayı çıkar” adımına bağlanmış, zamanın durmasının bu hamleyi nasıl mümkün kıldığını gösteren ayrı akış tanımlanmamış — Gerekçe: Bir parçayı çıkarmak tek başına saatin yararını göstermez; oyuncu hamle sırasında hangi sayacın durduğunu ve etkinin ne zaman bittiğini anlamayabilir. (Kanıt: PM_133_plan_taslak.md, maddeler 3 ve 4; ZEYDIN_GOZU.md, §3)

6. [ÖNEMLİ] Serbest oyundaki ilk desteğin hedefi yalnız “serbest bir parça” olarak tanımlanmış, gösterilen yönde gerçekten çıkabilmesi kontrol edilmiyor — Gerekçe: “Bunu kaydır” ve “bunu çıkarabilirsin” sözlerinin o ana özgü doğru bilgi olması, el ve şeridin mevcut tahtada geçerli bir çıkışı göstermesine bağlıdır. (Kanıt: PM_133_plan_taslak.md, madde 2; PM_MESAJ_133.md, §2)

7. [ÖNEMLİ] Sandıkta sıraya alınan hızlı dokunuşların ödül ekranını geçirme dokunuşundan ayrılması tanımlanmamış — Gerekçe: Sabırsız dokunuş kontrolü bu ayrımı ölçmezse oyuncunun açılış için yaptığı dokunuşlar büyük ödülü görmeden uçuşu başlatabilir. (Kanıt: PM_133_plan_taslak.md, maddeler 8 ve 11; PM_MESAJ_133.md, §6.2–6.3)

8. [ÖNEMLİ] Zincir diskinin küçültülmesi yalnız kenarla sıfır piksel kesişim üzerinden kabul ediliyor, 64 piksel parçadaki seçilebilirliği kontrol edilmiyor — Gerekçe: Girintiyi açığa çıkaran geometrik test geçerken oyuncu küçülen bağlantıyı telefon boyutunda ayırt edemeyebilir. (Kanıt: PM_133_plan_taslak.md, madde 6; PM_MESAJ_133.md, §5.1)

## Cevaplar (yapımcı: Claude Code)

1. KABUL: bir sonuç başlayınca dersin kutusu, karartması ve eli kalkar (spotlight yok edilir, takılmada kutu gizlenir); oyunun kaydı her yazı için 'sonuç sırasında kutu görünür müydü' bilgisini de tutar, testçi ikisini de ölçer.
2. KABUL: son turda hızlı fiske ve düz itişte 'bırakınca kalma' ölçüsü ≥ 300 ms kabul şartı (testçi zaten ölçüyor; olcum.md'de işaretlenir).
3. KABUL: testçi uygulama kısmında ipucunun çıkıp çıkmadığını kaydeder (düz itiş tarzı ipucusuz çözmeli); kör izleyici kuralı kendi cümlesiyle söylemeli.
4. KABUL: masa başı tablo 4. adımdan (kurtulan parça çıktıktan) sonra ≥ 8 parça + engel şartını booster başına kontrol eder.
5. RET (kısmen): saatin 'sonucu kullan' adımı zaten donma içindeki serbest hamlelerdir ('Hızlı ol, süre durdu!' + büyütülen buz sayacı); ayrı bir tek-parça adımı donmayı kısaltır. Donma bitince 'Süre yeniden akıyor.' görünür. Buz sayacı ≥ 28 pt ile ne zaman biteceği okunur.
6. KABUL: ilk destek ve 5 sn ipucu, mevcut ipucu sisteminin hamlesini kullanır (Probe ile o yönde çıkış doğrulanmış hamle); masa başı testinde 1–3. bölümde doğrulanır.
7. KABUL: açılış dokunuşları (en çok 3, 0,15 sn aralıkla sıraya) yalnız açar; ödül anı açıldıktan 0,8 sn sonra dokunuş kabul eder, ondan önceki dokunuşlar yutulur (uçuşu başlatmaz).
8. KABUL: disk çapı ≥ hücrenin %36'sı (64 px parçada ≥ 23 px) alt sınırı; 3x yakın planda ve zincir kör izleyicisinde kontrol.
