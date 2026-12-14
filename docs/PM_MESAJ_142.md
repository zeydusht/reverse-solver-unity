# PM_MESAJ_142: Web'de iOS 15'in aynısı + kalıcı paylaşım linki `/oyna/` (yalnız web, iOS build YOK)

**Dal:** `magaza-1.0`.

## 0. Sorun (Zeyd, 12 Aralık 11:19, iPhone Safari, p140)
Zeyd p140'ı arkadaşına göndermeden önce yeni bir tarayıcı kaydıyla açtı (oyuncu "zeyd", cihaz `9bedf026…`).
- **Oyun bir videoyla (hikâye filmi) başladı.** Zeyd istemiyor: "Video ile başlamasın, direkt 1. bölümün içinden başlasın."
- **Bölüm 1'de rehberli ders (el + Jigo) yoktu.** `plays` 11:18:20: S41, win, 9 sn, 9 hamle. iOS 15'te bölüm 1 rehberli.
- **Veri farkı:** Web satırlarında `cohort` boş (iOS'ta hep `sl1`), `sl_events` satırı hiç yok.
  - PM tahmini: Yeni ilk açılış akışı ve dersler `sl1`'e bağlı, bayraksız web `sl1` değil. Doğrula, sebebi raporda tek cümleyle yaz.
- **Zeyd:** "Yeni yaptığımız ekranlar karanlık geliyor, tam gelmemiş gibi." Ekran görüntüsü: `docs/art/pm142/zeyd_web_jiggles.png` (Jiggles sekmesi; üstteki başlık bandı koyu).

## 1. İstenen: web = iOS 15, birebir
- **Yeni oyuncu linki açınca:**
  - Film yok.
  - iOS 15'teki yeni oyuncu akışının aynısıyla doğrudan bölüm 1'in içinde, rehberli dersle başlar.
- **Bütün akış iOS 15 ile aynı:**
  - dersler (PM_140 temposu);
  - bölüm süreleri;
  - ipucu kuralları;
  - menü, ekranlar, sesler, metinler.
- **Reklam:** Web'de reklam yok. Reklam düğmeleri (+30 sn, 2× altın, Hediye, boş güçlendirici ▶) web'de ya çıkmasın ya da reklamsız çalışsın; **çalışmayan düğme kalmasın**.
- **Bayraklar:** Bu linkte web bayrakları (`test`, `debug`, `lv`, `unlock`, `muzik`, `set` vb.) kapalı, iOS'taki gibi.
- **Ekran karşılaştırması:**
  - Aynı kod, iPhone boyu (844): iOS 15 ile web'in 6 ekranını yan yana koy: koridor/menü, Koleksiyon, Jiggles, Başarılar, bölüm içi, kazanma.
  - Dosya: `docs/art/pm142/ios_web_karsilastirma.png`.
  - Fark varsa web'i iOS'a eşitle.
  - Zeyd'in gördüğü koyu üst bant iOS'ta da aynıysa düzeltme; raporda yaz (sanat işi, PM_134 B).

## 2. Kalıcı paylaşım linki: `oyna/`
- **Yeni klasör:** `https://zeydusht.github.io/reverse-solver-unity/oyna/`
  - Zeyd arkadaşlarına bunu gönderecek; link hiç değişmeyecek.
  - Bundan sonra PM'in onayladığı her sürümde burası güncellenir.
- **Dil:** iOS'taki gibi telefonun diline göre (TR/EN).
- **Veri:**
  - Bu linkteki oyuncuların verisi iOS soft launch verisine karışmasın; ayrı etiketlensin (örnek `cohort` = `sl1w`, `app_version` = `web-oyna-…`).
  - `sl1` analiz görünümleri (`v_level_facts`, `v_attempts`, `v_abandoned`, `v_activity` …) iOS'u web'den ayırabilmeli. Mevcut görünümleri bozma; değişiklik gerekiyorsa migration'ı raporda göster.
  - Bölüm ve oturum verisi gitsin.
  - `excluded_devices` / `excluded_players` kuralları burada da geçerli.
- **DOKUNMA:**
  - Kök adres, `br/` ve CV'deki demo linki `?demo=1`. Zeyd'in CV'sinde; değişmemeli.
  - `live/`, `magaza/`.
- **Gönderim:** `gh-pages` gönderiminde Claude Code'un izin penceresi çıkarsa karar Zeyd'in. O onaylarsa gönder, onaylamazsa gönderme ve raporda yaz.

## 3. Kontrol
- **Temiz tarayıcı (boş kayıt), iPhone Safari boyu, 664 ve 844:**
  - `/oyna/` açılır;
  - film yok;
  - doğrudan bölüm 1, rehberli ders;
  - 1–3 düz testçiyle.
- Eski kaydı olan tarayıcıda da `/oyna/` bozulmadan açılsın.
- verify canlı `/oyna/`.
- Kökte `?demo=1` hâlâ 3 bölümlük demo.
- Codex sonuç eleştirisi (1 tur).

**Kural:** KRİTİK/ÖNEMLİ kalırsa raporla ve DUR.

## 4. Build YOK
- iOS build yok.
- TestFlight'a dokunma; 15, dış grupta Apple incelemesinde.

## 5. Teslim
**Rapor:** `docs/art/pm142/RAPOR.md`.

**Mesajın en altına kısa özet:**
- Paylaşım linki: https://zeydusht.github.io/reverse-solver-unity/oyna/
- Sorunun sebebi (tek cümle).
- Web ile iOS arasında hangi farklar vardı, hepsi düzeldi mi.
- Koyu üst bant: kod mu, sanat mı.
