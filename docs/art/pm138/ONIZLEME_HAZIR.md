# PM_138 önizleme hazır (10 Aralık 2026, build 13)

**Önizleme:** https://zeydusht.github.io/reverse-solver-unity/p138/?lang=tr. Canlı doğrulama 4/4.

**TestFlight 1.0.0 (14):** 05:23'te yalnız iç grup Ekip'e yüklendi (koşu 48453734594). `live/` ve `magaza/` dokunulmadı; External ve App Store Connect yok.

**Neler var:**
- **Geçişler:**
  - Bölüm, dalışın içinde adım adım kuruluyor.
  - Geçiş sırasında diske yazılmıyor.
  - Oturumun ilk dalışı önceden ısıtılıyor.
  - Menü → bölüm 17–19 ms. Kazan → Devam → sonraki bölümde, bölüm kurulumu hiçbir uzun karede yok.
- **664:** Ders kutuları kararmış satırlara binmiyor. Tahtanın üstünde tek satır: 7 giriş ve deneme, 25 ilk adım ve "Sıkışık!".
- **Zincir 7:**
  - Yabancı tokmağın üstünde halka yok.
  - "Harika!" çıkıştan 0,3 sn sonra geliyor.
  - Gösterim 13–14 sn.
- **Değnek 25:**
  - Gösterim 15,2–15,7 sn (önce 24–29). PM'in kabul bandı ≤ 16 sn.
  - Kör izleyici kuralı doğru söyledi ("kenarları düzleştirir").
- **Kazanma ekranı:** Başlık kutulara binmiyor. Menü, çubuğun 16 pt üstünde.

**Son tur:**
- Testçi, iki boyda 1/5/7/12/25/30: hepsi kazandı. Yerleşim, dokunma, font ve tempo KRİTİK: 0.
- Codex 2 tur: 1 KRİTİK düzeltildi (derste değnek "sonra onayla" demiyor); kalan ÖNEMLİ'ler PM kararıyla ya da kapsam dışı olarak RET.
- EditMode testleri 995, 0 hata. Yerel 4/4, gönderimli 7/7, canlı 4/4.

Ayrıntı: `RAPOR.md`. Ders panosu: `dersler.png` (7 ve 25, iki boy).
