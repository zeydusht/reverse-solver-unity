# Kalite ekibi: her görevde akış (PM_130 §A)

Amaç: Zeyd'den önce işe başka gözler baksın. Kontroller pikseli ölçer; ekip **deneyimi** ölçer.

## Roller
- **Yapımcı (Claude Code):** işi yapar, ekibi çalıştırır, her eleştiri maddesine cevap yazar.
- **Eleştirmen (Codex, salt okunur):** `Tools/ekip/elestir.ps1 -Gorev PM_MESAJ_N -Tur plan|sonuc`. Çıktı `docs/tartisma/PM_N_plan.md` / `PM_N_sonucK.md`. En fazla 10 madde, `KRİTİK | ÖNEMLİ | KÜÇÜK`.
- **Yeni oyuncu testçisi:**
  - Oynatıcı `Tools/ekip/yeni_oyuncu.js`: yerel web build'i 390×844, dokunmatik, iPhone ajanıyla açar; değişen her bölümü 4 tarzda oynar (fiske, düz itiş, yavaş çekme, sabırsız). Kareler ve GIF'ler `docs/qa/ekip/PM_N/`.
  - Kör izleyici `.claude/agents/yeni-oyuncu.md`: PM dosyasını okumaz; yalnız kareleri ve bölümün tek cümlelik amacını görür; 4 soruyu cevaplar. 1. cevap engelin kuralını doğru söylemiyorsa ders **kaldı**.
- **PM ve Zeyd:** PM öncelik ve kabul ölçütünü yazar; Zeyd son zevk kararını verir.

## Akış
1. PM dosyasını oku, 10–20 satırlık uygulama planı yaz: `docs/tartisma/PM_N_plan_taslak.md`.
2. **Plan eleştirisi** (Codex) → her maddeye `KABUL (ne yapıldı)` ya da `RET (neden)` → planı güncelle.
3. Yapım + kendi testlerin.
4. **Yeni oyuncu testi:** 4 tarz + kör izleyici (her ders bölümü için ayrı koşu).
5. **Sonuç eleştirisi** (Codex), kareler `-i` ile.
6. KRİTİK ve ÖNEMLİ maddeleri düzelt, 4–5'i tekrarla. **En fazla 2 tur.** Kalanlar rapora.
7. **Rapor:** "Ekip ne buldu?" bölümü: her eleştiri maddesi ve sonucu tablo hâlinde, kör izleyicinin 4 cevabı, "PM'e sorular", Codex çağrı sayısı ve süresi.

- Kapsamı ya da Zeyd'in bir kararını değiştiren öneri uygulanmaz; "PM'e sorular"a taşınır.
- **Atlanabilir:** yalnız belge, veri sorgusu ya da tek satırlık düzeltme görevleri. Raporda "ekip atlandı: neden".
- **Tamamlandı tanımı:** `docs/ZEYDIN_GOZU.md`. Her yeni Zeyd geri bildirimi oraya bir satır.

## Kotalar
- Eleştirmen Codex'te (Zeyd'in ChatGPT planı) çalışır, Claude kotasını yemez.
- Kör izleyiciye yalnız kareler ve kısa amaç gider (ders başına ≤ 12 kare).
- Codex her zaman `< /dev/null`, zaman sınırıyla; Codex'e CLAUDE.md'yi uygulamaması ve kendini çağırmaması söylenir.
