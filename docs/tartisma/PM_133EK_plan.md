# PM_133EK_plan: Codex eleştirisi (plan)

- Tarih: 2026-12-07 00:40 · süre 58 sn · Codex çıkışı 0 · token 15.610
- Girdiler: docs/PM_MESAJ_133_EK.md, docs/ZEYDIN_GOZU.md, docs/tartisma/PM_133EK_plan_taslak.md

## Eleştiri (Codex, değiştirilmeden)

1. [KRİTİK] Değnek dersinde rehber bittikten sonra oyuncunun yardımsız ne yapacağı ve tahtada yeterli iş kalıp kalmayacağı planda kontrol edilmiyor. — Gerekçe: Aynı parçayı el ve şeritle çıkarmak, oyuncunun daha sonra sıkışıklığı kendi başına tanıyıp değneği kullanabildiğini göstermez. (Kanıt: PM_133EK_plan_taslak.md, 1–3; ZEYDIN_GOZU.md, §3 ve §9)

2. [KRİTİK] Kör izleyici testi için oyuncunun engelin neden takıldığını ve değneğin neyi değiştirdiğini kendi cümlesiyle açıklaması kabul koşulu yapılmamış. — Gerekçe: Oyuncu gösterilen yere basarak dersi bitirebilir ama sıkışıklık ile çözüm arasındaki ilişkiyi anlamayabilir. (Kanıt: PM_133EK_plan_taslak.md, 9; ZEYDIN_GOZU.md, §3)

3. [ÖNEMLİ] Dört oyun tarzı denenmesine rağmen şeridin hızlı fiskede ve düz itişte görünüp bırakıldıktan sonra en az 0,3 saniye kaldığına yönelik kontrol belirtilmemiş. — Gerekçe: Hamlelerin tamamlanması, yardımın normal hızda gözle fark edildiğini kanıtlamaz. (Kanıt: PM_133EK_plan_taslak.md, 9; ZEYDIN_GOZU.md, §2)

4. [ÖNEMLİ] Değnek sonrası “Şimdi çıktı!” yazısının çıkış animasyonu tamamen bittikten en az bir saniye sonra gösterileceği belirtilmemiş. — Gerekçe: Yazı sonuçla aynı anda çıkarsa oyuncu değişen parçayı ve çıkışı izlemek yerine metne bakabilir. (Kanıt: PM_133EK_plan_taslak.md, 3; ZEYDIN_GOZU.md, §3)

5. [ÖNEMLİ] Yirmi tohumda aynı parçanın aynı yönde çıkması, ilk denemede oyuncunun gerçekten değneğin düzelttiği çıkıntı yüzünden takıldığını ölçmüyor. — Gerekçe: Parça başka bir engel yüzünden takılırsa test geçse bile gösterilen neden ile değneğin etkisi oyuncu için belirsiz kalır. (Kanıt: PM_133EK_plan_taslak.md, 1–2; ZEYDIN_GOZU.md, §3 ve §9)

6. [ÖNEMLİ] Takılma kartının yerleşim denetimi yalnız aydınlık parçayla çakışmayı sıfırlıyor; çarpılan komşunun, kırmızı çıkıntının, yolun ve elin görünürlüğünü kabul koşuluna bağlamıyor. — Gerekçe: Kart parçayı açık bırakırken takılmanın nedenini veya hamle yardımını yine örtebilir. (Kanıt: PM_133EK_plan_taslak.md, 4; ZEYDIN_GOZU.md, §1, §2 ve §4)

7. [ÖNEMLİ] Saat için yaklaşık altı saniyelik ders süresinin gerçek oynanış süreleriyle ve ders sonundaki sayaç geçişiyle doğrulanması planlanmamış. — Gerekçe: Sabırsız ve yavaş oyuncular farklı süre harcayabileceğinden hesap masa başında tutsa bile sayaç oyuncunun gördüğü süreyle uyuşmayabilir veya geçişte sıçrayabilir. (Kanıt: PM_133EK_plan_taslak.md, 5; PM_MESAJ_133_EK.md, 3. karar)

8. [ÖNEMLİ] Telefon kontrolünde 390×844 çözünürlük belirtiliyor, ancak büyütülmüş 3× inceleme ile açık renkli görsellerde el, şerit, ışık ve yazının seçilebilirliği kabul koşulu yapılmıyor. — Gerekçe: Dört tarzın oynanabilmesi, küçük veya düşük kontrastlı yardımın telefonda görüldüğünü göstermez. (Kanıt: PM_133EK_plan_taslak.md, 9; ZEYDIN_GOZU.md, §1 ve §4)

## Cevaplar (yapımcı: Claude Code)

1. KABUL: masa başı "o parça çıkınca bölüm sürüyor (≥ 8 parça + engel)" satırı eklendi (en az 15 parça, engel var); serbest kısımda PM_133'ün yumuşak geçişi ("Mesela bunu kaydır" + 5 sn ipucu) sürüyor. Kör izleyiciye "rehber bitince ne yapardın" soruluyor.
2. KABUL: kör izleyici 25 için kabul: kural cümlesinde hem "neden takıldı (sıkışık/çıkıntı)" hem "değnek ne değiştirdi" olmalı; biri yoksa KALDI.
3. RET: şeridin süresi bu EK'te değişmedi (PM test kapsamı: yalnız değişen bölümler); PM_133 son turunda ölçüldü.
4. RET: "Şimdi çıktı!" yeni bir kutu değil, adımın kendi kutusundaki övgü ("Harika!"nın yerine); PM_133 karar 1: sonuç sırasında kutudaki övgü yeni metin sayılmaz. PM adım 6'yı "Kutu: Şimdi çıktı!" diye yazdı.
5. KABUL: masa başına "takılma değneğin değiştirdiği çıkıntıdan" satırı: değneğin değiştirdiği kenarlardan biri parçanın kendi kenarı (20 tohum).
6. KABUL: kartın koruma listesi: takılan parça, çarptığı komşu (ikisinin çıkıntıları ve kırmızı temas aralarında), parçanın aşağı yolu; tahtada temiz yer yoksa 1./3. bant. El takılma adımında zaten yok. Yerleşim denetimi bunları ölçer.
7. KABUL: testçi uygulama başında `[ders] saat uygulamasi … sayac a -> b` satırını okur; her tarzda a = b olmalı (sıçrama 0). 4 tarzda ölçülür.
8. RET: renk/boyut değişmedi; 3× büyütme kabul koşulu kapsam dışı. Kör izleyici 2x karelerle bakıyor.
