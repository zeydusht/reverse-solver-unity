# PM_139 önizleme hazır (10 Aralık 2026)

**Durum: BİTMEDİ, 1 KRİTİK açık. PM_139 §6 gereği durdum.**
- **Açık KRİTİK:** Menü açılır açılmaz (ilk 1 sn içinde) sekmeye dokunulursa ilk sekme 17–85 ms.
- 2 sn sonra dokununca 18/18 koşu ≤ 20 ms.
- Ayrıntı ve öneri `RAPOR.md`'de, "PM'e sorular" 1.

**Önizleme:** https://zeydusht.github.io/reverse-solver-unity/p139/?lang=tr
- **Henüz gönderilmedi.** Önce github.com'a bağlantı yoktu; sonra Claude Code'un izin sistemi göndermeyi durdurdu. Zeyd'in onayı ya da komutu gerekiyor.
- Commit hazır: yerel `gh-pages` = `c7b64c68`, yalnız `p139/` ekli.
- Gönderme komutu RAPOR.md'nin sonunda. Gönderildikten sonra canlı doğrulama koşulacak.

**10. bölüm doğrudan:** https://zeydusht.github.io/reverse-solver-unity/p139/?lang=tr&c=ic&test=1&intro=0&set=sl100&lv=10

TestFlight, `live/`, `magaza/`, App Store Connect: dokunulmadı (§7).

## Neler var
- **Zincir:**
  - Bir uçtan öbür uca tek parça.
  - Sırası her parçanın üstünde; işaretlerin (rozet, kilit, bomba, sayı, duvar) altında.
  - Kayarken, takılırken ve uçarken de sabit. Kesişen zincirler sabit sırada.
  - Otomatik test: 73 bölüm, 160 zincir, 6646 ölçüm. Kapsam en az %98,5; işaret üstüne binen halka 0.
- **Zincir panosu:** `zincir_panosu.png`, 73 bölüm.
  - Kesişen: 13 bölüm, 14 yer.
  - Kilit ya da bomba üstünden geçen: 29 bölümde 45 yer.
- **app_version:** iOS'ta `ios-1.0.0(15)`, uygulamanın kendi build numarasından. Web'de `web-p139`. Migration yok.
- **İlk sekme:**
  - `top` artık hiç boş değil.
  - Sayfalar menü sakinken görünmeden ısınıyor.
  - Menüden 2 sn sonra dokununca en uzun kare: önce 17–50 ms, sonra 18/18 ≤ 19,3 ms.
- **664:**
  - 3, 6, 11, 13, 18 ve 25'in bütün ders adımları tahtanın üstünde tek satır.
  - 6'daki makas satırı artık çerçeveye binmiyor.
  - 25'in uygulama kutusu tek satır.
  - 21'de yer yok, eskisi gibi.
- **844:** Ders yerleşimi p138 ile birebir aynı.
- **`verify_build --send`:** 12 karakterden uzun `TEST_` adı reddediliyor.

## Son tur
- Testçi: 7, 10 ve 39 × düz ve sabırsız × iki boy: 12/12 kazandı. Ders bölümleri × iki boy: 16/16. KRİTİK/ÖNEMLİ 0.
- Kör izleyici:
  - 10: iki bağı da doğru buldu, yarım bağ görmedi.
  - 7: kuralı kendi cümlesiyle söyledi (iki kez).
- Codex 3 çağrı. Açık: yalnız ilk 1 sn dokunuşu (KRİTİK). Kalanlar kabul edildi ya da gerekçeyle RET.
- EditMode 1004, 0 hata. Yerel 4/4, gönderimli 7/7.

Ders panoları: `dersler_664.png`, `dersler_844.png`.
