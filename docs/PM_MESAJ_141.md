# PM_MESAJ_141: TestFlight 15'i dış gruba (Arkadaslar) aç + herkese açık link

**Dal:** `magaza-1.0`. **Kod değişikliği yok, yeni build yok.**

## 0. Zeyd'in onayı
Zeyd 11 Aralık 12:27'de sohbette kendisi yazdı: "TestFlight'a girdim, oynadım, sıkıntı yok gibi. Artık external açabiliriz bu linki."
Bu görev yalnız bunu kapsar: **build 1.0.0 (15) → dış grup "Arkadaslar"**.

## 1. PM kontrolü (yapıldı)
- **iPhone, 15, 11 Aralık 12:16–12:18:**
  - `app_version` = `ios-1.0.0(15)` ✓; fps 60.
  - Menü → bölüm 19 ms, kazan → sonraki 19–20 ms, sekmeler 18–20 ms ✓.
- **Açık, blok değil (sonraki build'e, PM_142):**
  - Oturumun ilk bölümden menüye dönüşü 158 ms (`menu.layout 152.8 ×3`, cpu 157).
  - 2. bölümün kazanma ekranı 63 ms (`image.decode 44.5`).
  - Menü → bölüm ikinci girişte 48 ms.

## 2. Önce Apple denetimini 15 için yeniden geç (Zeyd sorusu 12:32)
`docs/APPLE_KONTROL.md` (PM_122, 30 Kasım) 25 maddelik denetim. O tarihten beri dersler, menü, zincir, telemetri ve bölüm süreleri değişti. Dış test Apple'ın Beta App Review'ından geçiyor; aynı kurallar geçerli.
- **Her maddeyi build 15 için yeniden kontrol et.** "tamam / düzeltildi" olanlar hâlâ tutuyor mu; yeni bir risk var mı.
- **Özellikle bak:**
  - **2.3.1 gizli özellik:** PM_137/138'de Ayarlar'daki sürüm yazısına 5 dokunuşla açılan FPS + en uzun kare göstergesi eklendi. 15'te açılıyor mu? 15 hangi tür build (`IosBuild.Build` mağaza mı, `IosBuild.BuildTest` test mi)? Gizli "Reklam testi" menüsü 15'te var mı?
  - **2.1:** Yeni ders yazılarında yer tutucu, İngilizce/Türkçe eksik, çalışmayan düğme var mı.
  - **2.1 çökme:** 15'in iPhone verisinde (Supabase) çökme ya da hata satırı var mı.
  - **Reklam:** Kimlikler gerçek mi, test mi; Zeyd'in iPhone'u test cihazı mı (PM_122'de "PM kararı" diye açık kalmıştı).
- `docs/APPLE_KONTROL.md`'yi 15 için güncelle (tarih, build, her maddenin durumu).
- **Bir madde dış testte reddedilme riski taşıyorsa:** DUR, Beta App Review'a gönderme, raporla. Düzeltmek yeni build demek; karar PM'in.

## 3. Yapılacak (App Store Connect, yalnız TestFlight kısmı)
1. **Build 15'i "Arkadaslar" grubuna ekle.**
2. **Beta App Review bilgileri:**
   - Önce App Store Connect'te mevcut değerleri oku (Test Information, Beta App Review iletişim bilgisi). Mağaza paketinde (PM_104) olanları kullan.
   - Giriş gerekmez (oyunda hesap yok).
   - **"What to Test" (Türkçe):** "Reverse Solver'ın bölümlerini oyna. Özellikle ilk 15 bölümdeki dersler anlaşılır mı, seni sıkıyor mu? Takıldığın, sıkıldığın ya da hata gördüğün yerde ekran görüntüsü alıp TestFlight'tan geri bildirim gönder."
   - **Uydurma yok:** Zorunlu bir bilgi eksikse (ör. iletişim telefonu) DUR. Zeyd'e tek satırda neyin eksik olduğunu sor.
3. **Beta App Review'a gönder.** Apple'ın onayı genelde 1 gün içinde gelir.
4. **Herkese açık link (public link):**
   - "Arkadaslar" grubunda şimdi aç, test kişi sınırı 100.
   - Apple onaylayınca çalışır.
5. **Yasaklar:**
   - App Store sürümü ya da App Store incelemesi yok.
   - `magaza/` ve `live/` yok.
   - "Ekip" grubuna dokunma.
   - Yeni build ve kod değişikliği yok.

## 4. PM_140 sorularının cevapları (uygulama PM_142'de)
1. **Gösterme ölçütü:** Yalnız zorunlu ve açıklama adımları sayılır (Claude Code önerisi kabul).
   - 3'te `lock_again` + `lock_last` tek yazı, 13'te ret yazısı kısa: PM_142'de.
2. **`live/`:** Şimdilik dokunma. 15 eski `live/` kopyasını zaten kullanmıyor. App Store çıkışında birlikte ele alınacak.
3. **Açılış donması:** iPhone'da menüden girişte görülmedi (3'e kazan → sonraki 20 ms). **Kapandı.**
4. **Tepki** (kilidin kırılması 0,35 sn, çekicin reddi): Ölü süre sayılmaz. **Kapandı.**
- **PRODUCT.md:** Bu 4 kararı "chat PM, 11 Aralık" diye işle.

## 5. Teslim
**Rapor:** `docs/art/pm141/RAPOR.md`.

**Mesajın en altına kısa özet:**
- Apple denetimi (15): kaç madde tamam, yeni risk var mı.
- Beta App Review durumu (gönderildi / onaylandı).
- Herkese açık TestFlight linki. Zeyd arkadaşlarına bunu gönderecek.
- Reklam kimliği durumu (gerçek / test; Zeyd'in cihazı test cihazı mı).
- Onay henüz gelmediyse Zeyd'e kısa ve basit not: onay gelince ne olacak, ne yapacak.
