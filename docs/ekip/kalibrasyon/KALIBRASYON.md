# Kalite ekibi kalibrasyonu (PM_130 §A5): PM_127 üzerinde

Ekip PM_127'nin teslimine geriye dönük uygulandı: PM_127 build'i (sl100, 390×844, 3x, dokunmatik) yeni oyuncu testçisiyle 7 bölümde (2, 3, 4, 5, 7, 11, 21) dört tarzda (28 koşu), her ders için ayrı kör izleyici (4), sonra Codex sonuç eleştirisi. Eleştirmen ve kör izleyici, Zeyd'in 5 Aralık satırları çıkarılmış Gözü kopyasını (`ZEYDIN_GOZU_kalibrasyon.md`) gördü; PM dosyası ve Zeyd'in notları kör izleyiciye verilmedi.

| Zeyd'in eksiği | 1. tur (ilk yönerge) | 2. tur (düzeltilmiş yönerge) |
|---|---|---|
| 1. Şerit düz itişte çıkmıyor | **kaçırdı** (Codex yalnız ölçümün yetersizliğini söyledi; kör izleyiciler şeritten hiç söz etmedi) | **buldu**: Codex KRİTİK 1 (fiske ve düz itişte %35–53 harekette hiç şerit yok, görünenler soluk); 4 kör izleyicinin 4'ü de "yol işareti yok ya da soluk" dedi |
| 2. Bomba dersi bombayı öğretmiyor | **buldu**: Codex ÖNEMLİ 5 (izleyici sıfırın sonucunu bilmiyor, 16'lık sayı tehlike hissettirmiyor) | **buldu**: Codex KRİTİK 3; kör izleyici KALDI (sonucu görmedi, yardımsız çözmedi) |
| 3. Jigo her bölümde boş övgü | **kaçırdı** | **buldu**: Codex ÖNEMLİ 9; 4 kör izleyicinin 4'ü de bölüm sonu sözünü "boş övgü" dedi |
| **Toplam** | **1/3** (hedef ≥ 2: kaldı) | **3/3** (geçti) |

**Yönerge düzeltmeleri (1 kez, sınır 2):**
- Kör izleyici (`.claude/agents/yeni-oyuncu.md`): §1'e "kurala uymazsan ne olduğunu gördün mü, yoksa yalnız okudun mu; yardımsız kendin çözdün mü"; §3'e "iterken parçanın yolunu gösteren işaret gördün mü, hangi hareketlerde yoktu"; yeni §5 "bölüm sonu ekranındaki söz bu bölüme özgü bilgi mi, boş övgü mü".
- Eleştirmen (`Tools/ekip/elestir.ps1`, sonuç ve plan soruları): yardımlar her tarzda gözle görülüyor mu ("çıktı" ≠ "görüldü"); sözler o ana özgü bilgi mi (metin listelerini bölümler arasında karşılaştır); ders engelin sonucunu gösteriyor ve yardımsız bir kez çözdürüyor mu.
- Testçinin tablosu: "Şerit HİÇ çıkmayan" sütunu ve "çıktı ≠ görüldü" uyarısı.

**Dürüst not:** 2. turdaki üç ek soru, kaçırılan iki eksiğin türüne göre yazıldı; genel kalite soruları olarak kalıcıdır ama "sınava göre çalışma" riski taşır. Gerçek ölçü, ekibin Bölüm B'de Zeyd'den önce yeni eksik bulmasıdır (RAPOR §3).

**Testçi açıkları (kalibrasyonda bulundu, düzeltildi):** 1. bölümün rehberi ve booster seçimi oynanamıyordu (QA köprüsüne rehber ve seçim alanları, testçiye ikisinin oynanışı); sayfa kapanırken sonsuz bekleme (CDP çağrılarına 15 sn sınır); yarım kalan koşu için `--ekle`/`--tablo`.

Dosyalar: `docs/qa/ekip/PM_130/kalibrasyon/` (olcum.md, kor_izleyici.md, kor_izleyici_2.md, elestiri/ 40 kare), `docs/tartisma/PM_127_kalibrasyon1.md`, `PM_127_kalibrasyon2.md`.
