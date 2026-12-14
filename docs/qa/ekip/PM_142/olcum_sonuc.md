# PM_142 ölçümler (sonuç eleştirisi için)

Build: p142, Brotli, standart ayar (LTO), 15 Aralık 2026. `/oyna/` = `Tools/oyna_yayin.js --surum p142` (`intro/` yok, sayfada `window.rsApp = {mode:'oyna'}`). Boyut: wasm 5.837.832 B (Brotli), toplam 43,9 MB (p140 ile aynı düzey).

## Neden (§0)
iOS kohortu `sl1` sabit yazıyor; bayraksız web linkinde kohort boş kaldı. Web bu yüzden uygulamanın yolunu (uygulama bölüm seti, rehberli bölüm 1, dersler, `sl_events`, film yok) atlayıp sayfa filminden sonra yeniden tasarım setini oynattı. Zeyd'in 12 Aralık satırları: kohort boş, S41 rehbersiz.

## Koyu bant
- Kod hatası, sanat değil. `MenuUi.SceneRegion` dilimi `rect.height*(1-to/H)` ile kesiyordu. Ekran boyu ve üst kenarın bazı birleşimlerinde (yaklaşık %10) yuvarlama dilimi resmin dışına (1844 px'in üstüne) taşırıyordu. `Sprite.Create` hata verince yedek düz renk kalıyordu: Jiggles #302D26, Başarılar #381B15. Zeyd'in karesindeki renk birebir #302D26.
- Düzeltme: `SliceCrop`, kenarlar yuvarlanıp resmin içine sıkıştırılıyor.
- Test `TheMenuSlicesStayInsideTheScenePicture`: 500–1000 boy, 0–60 üst kenar; eski formülün taştığı durumlar da içinde.
- Ölçüm (yeni build): 844 ve 664'te dört sekmenin üst 120 pt'sinde yedek renk pikseli 0–1. 664, p140'ta Başarılar'da bandın çıktığı boy. 676'da resim 8 sn geç gelince ekran önce tümüyle koyu (bekleme hali), resim gelince tam.
- iOS: aynı kod, aynı hata bazı boylarda iOS'ta da çıkabilirdi; düzeltme bir sonraki iOS build'ine girer.

## verify_build
- `--local Builds/publish/br`: 4/4.
- `--send --player TEST_P142`: 7/7 (A6b, M5).
- `--local Builds/publish/oyna --only oyna --oyna-eski <p140>`: 3/3.
  - 664 tr-TR ve 844 en-US, bayraklarla dolu link (`?debug=1&lv=5&test=1&intro=1&set=classic&unlock=1&c=pt1&reklam=sahte&kaynak=&icerik=gomulu&lang=<öbür dil>`).
  - Sonuç: film yok, isim kapısı 3–5 sn, set 100 levels, config remote, ads none, kohort sl1w, sürüm web-oyna-p142, dil telefonunki, bölüm 1 S41 rehberli, debug paneli yok, hata 0.
  - İlk koşuda debug paneli VAR çıktı: sayfa kendi `?debug=1`'ini okuyordu. Düzeltme: sayfa bayrakları (limiter, sestest, set, debug) `window.rsQuery`'den okunuyor, oyna'da boş.
- Eski kayıt: önce aynı adreste p140 açılıp bölüm 1'e girildi, sonra aynı adreste p142 oyna açıldı. Sonuç: açıldı (dalış, bölüm 1), kohort sl1w, hata 0.

## Yeni oyuncu ("düz" tarz, akış kipi: tek sayfa, oyunun kendi açtığı bölüm)

| Koşu | Bölüm 1 | Bölüm 2 | Bölüm 3 | Menüye dokunuş | Dokunma / yerleşim / font |
|---|---|---|---|---|---|
| oyna 844 | S41 kazandı 30,6 sn, 5 ders adımı | S42 23,5 sn | L130K 35,4 sn, kilit dersi 6 adım | 0 | 0 / 0 / 0 |
| oyna 664 | S41 30,5 sn, 5 adım | S42 23,5 sn | L130K 35,2 sn, 6 adım | 0 | 0 / 0 / 0 |
| p140 844 (Zeyd'in gördüğü) | S41 15,7 sn, 0 ders adımı | – | – | 1 (isimden sonra menü açıldı) | – |

- Tempo: her yeni metin sonuç bittikten sonra ≤ 0,3 sn.
- Reklam düğmesi: web'de reklam ağı yok, `Ads.CanOffer` false. +30 sn, 2× altın, Hediye ve boş booster ▶ hiç kurulmuyor. Boş booster'a dokunuş: kodda `PressBoosterAd82` false döner, `_boosters.Tap` olağan boş yuva tepkisini verir (ekranda ayrıca denenmedi).

## Veri ayrımı (yakalama kipi, sunucuya gitmeden)
`yeni_oyuncu.js --yakala` ile 2 bölüm oynandı. Yakalanan yazımlar:
- sl_events 2
- plays 2
- attempt_logs 2
- moves 6
- tutorial_events 3

Hepsinde kohort `sl1w`, app_version `web-oyna-p142`, platform `mobile-web`, client `unity-web`. `v_level_facts`, `v_sl_attempts`, `v_sl_events` ve `v_sl_dislanan_cihaz` `cohort='sl1'` süzüyor; web oradan kendiliğinden düşüyor. Diğer görünümlerde `cohort`/`platform` sütunu var. Göç gerekmedi.

## Web ↔ iOS 15 farkları (kod yolları)

| Yol | iOS 15 | /oyna/ | Fark |
|---|---|---|---|
| Kohort | sl1 | sl1w | aynı yol, veri ayrı |
| Link bayrakları | yok | okunmuyor (oyun da sayfa da) | yok |
| Film | yok | yok (`intro/` de yok) | yok |
| Dil | telefonun dili | tarayıcının dili | yok |
| Bölüm seti / ayarlar | uygulama seti, `live/` | aynı | yok |
| Gizli menü | kapalı | kapalı | yok |
| İsim | sistem klavyesi | sayfanın kutusu | görünüş farkı |
| Reklam | AdMob | düğme yok | PM_142'nin izin verdiği yol |
| Titreşim | var | yok (Safari sınırı) | tarayıcı sınırı |
| Ses | hemen | ilk dokunuştan sonra (tarayıcı kuralı) | tarayıcı sınırı |
| Sürüm yazısı | 1.0.0 (15) | web p142 | bilinçli |
| Telemetri | ios / unity-ios / 1.0.0-15 | mobile-web / unity-web / web-oyna-p142 | bilinçli |

Görsel karşılaştırma `docs/art/pm142/ios_web_karsilastirma.png`: 6 ekran, p140 ↔ oyna. iOS sütunu boş, iPhone karesi gerekiyor.

## Kareler (kareler/)
- 00: Zeyd'in p140 Jiggles karesi (koyu bant).
- 01: p140 bölüm 1, rehbersiz.
- 02–05: oyna isim ve bölüm 1 rehberli (664 TR, 844 EN).
- 06–07: eski kayıt (önce/sonra).
- 1xx: oyna 844 bölüm 1 ders adımları.
- 2xx: bölüm 3 kilit dersi.
- 3a/3b: menü dört sekme 844/664.
- 40–41: 676'da resim geç gelince Jiggles.
