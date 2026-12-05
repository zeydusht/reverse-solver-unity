# Zeyd'in gözü: "tamamlandı" tanımı

Bir iş, aşağıdakilerin hepsi tutunca biter. Testlerin geçmesi yetmez: Zeyd telefonu eline aldığında 2 dakikada temel bir eksik bulmamalı.

**Kural:** Her yeni Zeyd geri bildirimi buraya bir satır olarak eklenir (PM de ekler). Satırın sonunda kaynağı durur: `(kaynak)`.
Kaynak kısaltmaları: QA1 = PM_124 (iPhone QA turu 1, 30 Kas), QA2 = PM_126 (QA turu 2, 1 Ara), 127 = PM_127 (2 Ara), 5Ara = PM_127'yi telefonda oynadıktan sonra (PM_130 §B0).

## 1. Telefon boyutu
- Her ekran 390×844'te ve 3x'te **yakından** kontrol edilir: çerçeveye oturma, boşluk, taşma, üst üste binme, kesik yazı. (QA1, QA2)
- Avatar, kart, rozet: daire halkanın iç çapına birebir, karakter ortada; "düzeldi" demeden önce büyütülmüş 3x görüntüyle bakılır (iki kez kaçtı). (QA1, QA2)
- Yazı hiçbir çubuğa, düğmeye, kutuya değmez; arada en az 8 pt boşluk. (QA2, 127)
- Uçan ikon, efekt ya da el bir düğmenin üstünden geçmez. (127)
- Kilitli/boş öğe "yükleniyor" gibi değil, açıkça kapalı görünür. (QA2)

## 2. Doğal oynayış
- Her etkileşim dört tarzda denenir: **hızlı fiske** (< 0,08 sn), **düz itiş** (~0,15 sn, basılı tutmadan), **yavaş çekme**, **sabırsız dokunuş** (açıklamalara hemen dokunur, rastgele yerlere basar). (ekip)
- Yalnız yavaş oynayınca görünen şey "yok" sayılır. (ekip)
- Yol şeridi her itişte görünür: fiskede ve düz itişte de; bırakınca en az 0,3 sn kalır. (5Ara)
- Ses parmağın ittiği an gelir, çıkışta değil (≤ 0,1 sn). (QA2)
- Yanlış dokunuşta küçük sallanma ya da işaret olur; oyun dokunuşu sessizce yutmaz. (QA1)
- Bitmiş/boş tahta bir an bile görünmez. (QA2)

## 3. Öğretim
- Okutarak değil, **yaptırarak** öğretilir. Bölüm başında okuma kartı yok. (QA2)
- İlk kez gören biri engelin kuralını **kendi cümlesiyle** söyleyebilmeli. (ekip)
- Her engel ders içinde bir kez de **yardımsız** uygulatılır. (5Ara)
- Ders, engelin kendisini gösterir: önce başka bir şey yaptırıp sonra "engeli çıkar" demek öğretmek değildir; sayının azalması, patlama ya da takılma gözle görülür. (5Ara)
- Açıklamayı geçmek için düğme yok: kutu çıktıktan kısa süre sonra ekranın herhangi bir yerine dokunmak geçirir. (5Ara)
- Ders bölümü kısa: gösterme ≤ 15 sn, bölüm ≤ 60 sn; ders dışında zorluk yok, ~16–20 parça. (QA2, 5Ara)
- Ders bölümlerinde can gitmez; süre gösterme kısmında durur. (QA2, 5Ara)
- Bütün dersler aynı dili kullanır: kilit, zincir, bomba, duvar; makas, çekiç, saat, değnek. Hiçbiri yarım kalmaz. (QA1, 5Ara)

## 4. Işık ve dikkat
- Yalnız ilgili şey aydınlık; ilgisiz yer, zemin, tahta dışı karanlık. Aydınlık alan parçanın kendi şeklinde. (QA1, 127)
- El, ok ve kutu önemli şeyi (kilit rozeti, bomba sayısı, zincir halkası, duvar) kapatmaz. (127)
- Tahtanın içinde ok yok; ok yalnız booster yuvası gibi HUD öğelerinde. (127)
- Açık renkli resimde de şerit, ışık ve yazı seçilebilir. (5Ara)

## 5. Metin
- Kısa, doğal Türkçe; konu adı BÜYÜK HARF. (127)
- **Boş övgü yok**, tekrar eden yazı yok. Bilgi veren cümle ("üst üste 3 bölüm ilk denemede"). (5Ara)
- Başlığın altında aynı şeyi tekrarlayan yazı yok ("Harika!" + "Harika iş"). (5Ara)
- Gereksiz etiket yok ("No limit" gibi). (QA2)
- Uydurma sayı yok: yüzde ve oran yalnız gerçek oyuncu verisinden. (5Ara)

## 6. His
- Ses görüntüyle eş zamanlı (≤ 0,1 sn) ve seviyesi dengeli; kaydırma sesi müziği bastırmaz. (QA2)
- Animasyonda ani kayma veya sıçrama yok. (QA1)
- Ayarlar ya da Durdur açılınca müzik kesilmez, yumuşakça kısılır. (QA1)
- Zeyd'in onayladığı süreler değişmez (dalış, koridor, sandık ≤ 4 sn). (QA2)
- Sessiz modda oyun susar, titreşim kalır; başka uygulamanın müziğini kesmez. (QA2)

## 7. Zorluk
- Süreyle değil mantıkla zor. (gen3)
- Her kilit, bomba, duvar ve zincir gerçekten önemli; süs engel yok. Kilit bir şeyi tutar, erken düşmez. (gen3, kör test)
- Bomba kenarda değil; zincirli parçalar yan yana değil. (kör test)
- Bölümler birbirine benzemez; tuzak ve tıkanma anı olur. (kör test)

## 8. Ekonomi
- Ödüller hesaplı: başlangıç 500 altın (5000 fazla). (QA2)
- Sandık tek dokunuşla açılır; ödül hemen sayaca uçar. (QA2)

## 9. Kapsam
- İstenmeyen şey değişmez. (QA2)
- Değişiklikler bayrakla geri alınabilir (`&x=0`). (127)
- İlerlemeyi silen her şey onay ister ("Çıkarsan bu bölüm baştan başlar"). (QA2)
- `live/` ve iOS build'i yalnız Zeyd'in onayıyla. (PM)
