# PM_133_EK kör izleyici (her bölüm ayrı ajan; yalnız kareler + tek cümlelik amaç)

Tur 1 (build 1, `tur1/<lv>/ozet`).

| Bölüm | KURAL (izleyicinin cümlesi) | Sonuç | Not |
|---|---|---|---|
| 25 değnek | "Değnek, seçtiğim bölgedeki parçaları karıştırıp sıkışmış parçayı çıkarabilir hale getirir, sıkışınca kullanılır." | **GEÇTİ (sınırda)** | İlk parçanın neden çıkamadığını: "k03: sol çıkıntısı pembe yandı ve geri döndü". Değneğin ne yaptığını: "k08–k09: parça düz kenarlı hale geldi, k10'da yukarı çıktı". "Bu bölge sıkışık!" yazısını görmedi: ekranda 1,2 sn kalıyordu, kareye girmedi. |
| 7 zincir | "Zincirli iki parça birbirine bağlıdır ve ancak yolları açıkken birlikte çıkar; bunu yalnız mavi çift için kısmen gördüm, yıldızlı çift için görmedim." | **KALDI** | "Yıldızlı çiftin zinciri çok kısa ve soluk … **zinciri göremedim**" (k04–k10). Mavi zincir k02–k03'te "kesik". PM kuralı: "zinciri göremedim" denirse dur, rapor et. Durdum. |

## 7: neden kaldı
- Zincir artık zincirsiz parçaların **altından** geçiyor (PM_133_EK §5). Uçlarda ve aralıklarda görünüyor. Ama iki ucu arasında 1–2 parça olan zincirlerin çoğu bu parçaların altında kalıyor.
- Önce/sonra: `ekran/zincir_once_sonra.png`.
  - 7/1 ve 30/1: zincirin ortası tamamen gizli; yalnız iki diskin yanında kısa birer parça kalıyor.
  - 12/2: dikey zincir ortada kesiliyor.
- "Önce" (zincir üstte) halinde zincir her karede tam görünüyordu. Yalnız komşu parçanın çıkıntısının üstünden geçiyordu (PM_133 kör izleyicisinin "disk girintiyi örtüyor" notu).
- Karar PM'de. Seçenekler (öneri, uygulanmadı):
  - (a) Eski hal (`&zincirust=1` bunu gösteriyor).
  - (b) Zincir altta, ama üstteki parçalarda zincirin **gölgesi/izi** yarı saydam.
  - (c) Zincir üstte, ama komşu çıkıntının olduğu yerde halkalar inceliyor.

## Son tur (build 2, `son/25/ozet`, 4 tarz)

| Bölüm | KURAL (izleyicinin cümlesi) | Sonuç | Not |
|---|---|---|---|
| 25 değnek | "Değnek, tahtada seçtiğim bir bölgedeki parçaların yerini karıştırıp (Değiştir!) sıkışmış parçayı kurtarıyor; sonra o parça normal kaydırmayla çıkıyor." | **GEÇTİ** | Denenen parçanın gitmediğini gördü (k01–k03), "Bu bölge sıkışık!" yazısını gördü (k16), değnekten sonra "Şimdi çıktı!" ve 16 → 15'i gördü (k08–k09). Göremedikleri: neden takıldığı (kırmızı çıkıntı yalnız k17'de karede) ve değneğin neyi değiştirdiği ("sadece sonucu gördüm"). Diğer notlar: k05'teki küçük alt yazı soluk; k07'de değnek düğmesinin ikonu boş görünüyor; k14'te "Harika!" üst HUD'un üstünde (kazanma ekranı, değişmedi). |

"Şimdi çıktı!" anı: `son/25_simdi_cikti.png` (25 düz GIF'i, kare 180, ~21,6 sn).
