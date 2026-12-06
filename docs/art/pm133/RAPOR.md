# PM_133 raporu (kısa)

**Durum: BİTMEDİ.** Değnek dersi (25) kör izleyiciden 2 turda da geçmedi, tur sınırı (3) doldu. Öbür 6 ders geçti.

Önizleme: https://zeydusht.github.io/reverse-solver-unity/p133/?lang=tr · `live/` ve iOS'a dokunulmadı.

## İstenenler, ölçülen
| İstek | Ölçülen |
|---|---|
| §1 Sonuç bitmeden yeni yazı yok, sonra ≥ 1,0 sn sessizlik (altı KRİTİK) | Tur 2'de 28 koşu (390) ve 4 koşu (664): en kısa aralık **1,06 sn**, Tempo KRİTİK **0**. Tur 1'de 0,96–0,99 sn idi (0,1 sn kare payı eklendi) |
| §1 Takılma kırmızısı 2 kez, ≥ 1,2 sn | Ölçülen 1,3–1,7 sn (1, 7, 11). Tekrar itişte (1. bölüm) kırmızısız kısa sekme, tur 3'te 1. bölüm 4 tarzda da kazanıldı (28–44 sn), döngü yok |
| §1 Kutu sonuçtan uzaklaşır | Sonuç sırasında **yeni açılan** yazı 0 (kararlar 1–2) |
| §2 Yumuşak geçiş | 1. bölüm: el + şerit, karartma yok, "Kalanları sen kurtar. Mesela **bunu** kaydır."; 5 sn ipucu "Bak, **bunu** çıkarabilirsin." Engel derslerinde (7, 11) yalnız 5 sn ipucu |
| §3 Booster dersi 6 adım, kullanım zorunlu değil | 6, 13, 18, 25: ok → hedef + el → sonuç + 1,0 sn → "Şimdi **bunu** kaydır!" → "ne zaman" → serbest kısım. Kör izleyici 4/4 "zorunlu değildi" |
| §3 Serbest kısım ≥ 8 parça + engel | Masa başı: makas 24, çekiç 23, saat 10, değnek 15 parça; hepsinde engel var |
| §3 Çekiç reddi ≥ 1,2 sn | 13'te 4/4 tarzda ret göründü; kör izleyici: "Çekiç bombayı kıramaz" |
| §3 Saat | Buz sayacı süre panelinin altında büyük (izleyici: "okunuyor, beyaz, kalın"). Uygulama süresi yavaş bottan (22 sn). Yavaş çekme 1 "Tekrar dene" (≤ 2). Öbür 3 tarz 0 |
| §3 Değnek: "Burası **sıkışık değil**.", değnek harcanmaz | Kod yolu var. Turda tetiklenmedi: oyuncular doğru bölgeye dokundu |
| §4 Bomba patlaması | 3 kırmızı çakma (0,45 sn) → 6–10 parça + duman (0,5 sn) → ses → "Bölüm biter!". `bomba_patlama.gif` (gerçek oyun, build 1). Turuncu daire yok |
| §5.1 Zincir diski | Disk 0,513 → 0,436 hücre (%15 küçük, ≥ %36). Merkezden üst/alt 0,302, yan 0,218 hücre; girinti 0,10, güvenli. `zincir_disk.png` (7, 30, 12 önce/sonra) |
| §5.2 Zincir sesi | Dokunuşta ve çiftin çıkışında şıngırtı; 7'de koşu başına 3–5 ses |
| §6.1 Duyuru kalkar | "Booster açıldı" ve uçan ikon yok. 5'te sandıktan "+3 MAKAS" |
| §6.2 Sandık 3 dokunuş | 5 ve 10, düz ve sabırsız: 1 → 2 → 3, sonra ödül anı; hızlı 3 dokunuş sıraya alınıyor |
| §6.3 Ödül anı | Perde %70 (başlık parlaklığı 172 → 72). Ödüller sırayla zıplıyor; dokunuş ya da 2 sn sonra jetonlar sayaca, sonra düğmeler (`sandik_odul.gif`) |
| §6.4 Çubuk ikonu | Fırça (varsayılan) ve yıldız (`&sandikikon=yildiz`), bölmenin ~%99 yüksekliği, ~%89 genişliği. 0,3 sn pop + parıltı (`sandik_cubuk.png`, 3x) |
| §7 664'te sıfır tolerans | Tur 2 664 (1, 6, 13, 25): yerleşim çakışması **0** (Jigo kutusu–el, değnek kutusu–rozet) |

## Booster sayıları (ders bitince stok)
| Booster | Ders | Önce (p132) | Sonra (p133) |
|---|---|---|---|
| Makas | 6 | rehberli kullanım (ücretsiz) + "Şimdi sen kullan!" zorunlu adımı + ders sonu +1 → **4** | rehberli kullanım (ücretsiz); zorunlu adım ve +1 yok → **3** |
| Çekiç | 13 | aynı → **4** | aynı → **3** |
| Saat | 18 | aynı → **4** | aynı → **3** |
| Değnek | 25 | aynı → **4** | aynı → **3** |

Ölçüm: `Pm133DeskTests` (masa başı, build'den önce): dört booster'da ders bitince stok 3, kodda ders sonu `+1` yok. Test oyununda (`test=1`) stok 999 olduğu için sayı yeni oyuncu testinden okunmadı.

## Süreler
Hedef 3 saat (16:50–19:50). Bitiş ~20:45: **~3 sa 55 dk, hedef aşıldı.** Ayrıntı `docs/qa/ekip/PM_133/sureler.md`.

| Aşama | Süre |
|---|---|
| Plan + plan eleştirisi | 3 dk |
| Yapım + derleme + testler + masa başı | 39 dk |
| 3 build + yerel doğrulama | ~36 dk |
| Tur 1 test + düzeltme | ~65 dk |
| Tur 2 test + düzeltme + kör izleyici | ~77 dk |
| Tur 3 + kör izleyici + pano + Codex + canlı doğrulama | ~35 dk |

Aşan yer: yeni oyuncu testi turu 50 dk (7 bölüm × 4 tarz, bölüm başına ~7 dk). Codex: plan 92 sn, sonuç 157 sn (28 kare), sanat ~5 dk (fırça + yıldız).

## Ekip ne buldu?
| Bulgu | Kim | Sonuç |
|---|---|---|
| Tur 1: yazılar sonuçtan 0,96–0,99 sn sonra (≥ 1,0 değil) | Ölçer | Düzeldi: 0,1 sn kare payı, en kısa 1,06–1,10 sn |
| Tur 1: geciken adımın karesi alınmıyordu | Ölçer | Test aracı düzeldi (adım imzasına "göründü" eklendi) |
| Tur 2: 1. bölümde tekrar itiş, her itişte yeni kırmızı + bekleme, döngü (KRİTİK) | Ölçer (yavaş çekme) | Düzeldi: tekrar itiş kırmızısız kısa sekme. Tur 3'te 4/4 kazandı |
| Tur 2: takılma kartı açıkken dokunuş kayboluyordu (KRİTİK) | Dokunma testi | Düzeldi: dokunuş sıraya alınıyor ya da adımı ilerletiyor. Tur 3'te yutulan 0 |
| Tur 2: değnek sonucu görünmüyor (KRİTİK) | Kör izleyici | Kısmen: altın kenar çizgisi + sonuç karesi. **Tur 3'te yine KALDI** (açık) |
| Tur 2: 11 hızlı "açılmadı", 7 hızlı yutulan dokunuş | Ölçer | Yük kaynaklı. Tur 3'te tekrar koşuldu, temiz |
| 664'te çakışma | Yerleşim denetimi | Tur 2 ve 3: 0 |
| Font (eksik glif) | Font testi | 0 |
| Codex 1: değnek dersi anlaşılmıyor | Codex | Açık (KRİTİK), PM'e soru |
| Codex 2: kart tahtayı örtüyor | Codex | Açık, PM'e soru |
| Codex 4: mini sahne patlama anı karede yok | Codex | Açık (test aracı) |
| Codex 5: saat süresi 0:15→0:21 | Codex | Açık, PM'e soru |
| Codex 7: "+3 MAKAS" çubuğun üstünde | Codex | Açık (karar 20) |
| Codex 9: stok 3 build'de ölçülmedi | Codex | Masa başı testi ölçtü; build ölçümü açık |
| Codex 10: fırça bölmeyi dolduramıyor (KÜÇÜK) | Codex | Açık, yıldız seçeneği var |
| Codex 3, 6, 8 | Codex | RET (gerekçe `docs/tartisma/PM_133_sonuc.md`) |

Son tur sayıları: bütün koşular kazanıldı. Yutulan dokunuş 0, yerleşim 0, font 0, Tempo KRİTİK 0. En kısa yazı aralığı 1,07–1,10 sn, ilk takılma kırmızısı 1,6–1,7 sn.

## Kör izleyici (son tur)
Her bölüm ayrı ajan, yalnız 2x kareler + tek cümlelik amaç. Tablo ve 4 cevap: `docs/qa/ekip/PM_133/kor_izleyici.md`.

| Bölüm | Sonuç | Kural (izleyicinin cümlesi, kısa) |
|---|---|---|
| 1 (tur 3) | GEÇTİ | Boş tarafa kaydır, çıkıntı çarparsa başka yöne |
| 6 makas | GEÇTİ | Altın halkaya dokun, bağ kesilir |
| 7 zincir | GEÇTİ | Bağlı ikisi birlikte; takılanın yolunu aç |
| 11 bomba | GEÇTİ | Sayı her hamlede azalır, 0'dan önce çıkar |
| 13 çekiç | GEÇTİ | Yolu kapatanı kırar, bombayı kıramaz |
| 18 saat | GEÇTİ | Süre birkaç saniye donar |
| 25 değnek (tur 2 ve 3) | **KALDI** | "Ne değiştirdiğini anlayamadım" |

Önce göster, sonra anlat: 6 bölümde "yazı olaydan sonra geldi". Zorunlu kullanım: 4 booster dersinde de "hayır"

## Karar verdim
Ayrıntı `docs/qa/ekip/PM_133/kararlar.md` (20 madde). Öne çıkanlar:
- Sonuç sırasında kutudaki "Harika!" yeni metin sayılmadı; sonuç sırasında **yeni açılan** her yazı KRİTİK.
- 1,0 sn kapısına 0,1 sn kare payı eklendi (tur 1'de aralık 0,96–0,99 sn ölçüldü).
- 1. bölümün ilk desteği "Kalanları sen kurtar. Mesela **bunu** kaydır." oldu; 2. bölümde rehber olmadığı için yalnız 5 sn ipucu var.
- Booster dersinin 5. adımı ("ne zaman") düğmeyi gösteren dokunma adımı oldu; değneğin mini sahnesi kaldırıldı (664'te sığmıyordu).
- Saat uygulamasının süresi yavaş bottan: kalan hamle × 2,6 sn − 4 sn. Yavaş oyuncu saatle ya da bir "Tekrar dene"nin +10 sn'siyle yetişiyor; normal oyuncu saatsiz yetişiyor.
- Booster açılış duyurusu kalktı; 5. bölümde booster sandıktan "+3 Makas" olarak çıkıyor.
- Sandığın 3 dokunuşu ekranın her yerinden sayılıyor; ödüller sandığın yerinde beliriyor.
- Çubuk ikonları bölmenin ~%99 yüksekliği, ~%89 genişliği (ikon kare, bölme 25,3 × 22,7 pt).
- 664'te kutu çevresine 1–10 px değiyorsa o kadar kaydırılıyor.

## PM'e sorular
1. **Değnek dersi (KRİTİK, açık).** Oyuncu parçanın önce neden çıkamadığını görmüyor. Öneri: değnekten önce "dene, takılsın" adımı (kırmızı + sekme), sonra değnek. Ya da 664'e sığan küçük bir önce/sonra. Hangisi?
2. **Takılma kartı ışıklı parçayı örtüyor.** Kart başka yere mi alınsın, yoksa karta dokunuş "devam" mı sayılsın (şimdiki gibi)?
3. **Saat uygulamasının süresi 0:15 → 0:21 zıplıyor.** Sayaç dersten önce uygulama süresinden mi başlasın, yoksa artış "+6 sn" olarak mı uçsun?
4. **Bomba dersinin mini sahnesi** döngü sonunda boş tahta ve "Bölüm biter!" ile duruyor. Son kare patlama anında mı donsun?
5. **Zincir halkaları komşunun çıkıntısının üstünden geçiyor** (disk değil). Halkalar parçaların altına mı çizilsin?
6. **"+3 Makas" ödül anında çubuğun hizasında.** Çubuk ödül anında gizlensin mi?
7. **Çubuk ikonu:** fırça mı, yıldız mı (`&sandikikon=yildiz`)?
8. **Süre:** bu PM ~3 sa 55 dk sürdü; turun yarısı yeni oyuncu testi. Sonraki PM'de test edilecek bölüm sayısı mı azalsın, yoksa hedef süre mi uzasın?
