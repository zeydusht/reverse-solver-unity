# PM_MESAJ_119: sl100 zorluk düzeltmeleri (model v3.1), yalnız 5 bölüm

**Zeyd onayladıysa uygula.** Ayrı dal `zorluk-v31`. Birleştirme ve yayın Zeyd'in kararı; push yok.

## Neden
Model v3.1 soft launch'ın 100 bölümünü PM_82 zorluk eğrisiyle karşılaştırdı (`docs/model/AYAR_ONERILERI_sl100.md`, `docs/model/EGITIM_GUNLUGU.md` bölüm 9).
- 5 bölüm rolüyle açıkça çelişiyor.
- Aşağıdaki değerler PM'in Python motorunda sınandı: kayıtlı çözüm hâlâ kazanıyor, tahmin hedefe yaklaşıyor ya da hedefe giriyor.
- **Yalnız fitil değişiyor.** Süre, tahta, çözüm ve diğer alanlar aynı kalır.

## Değişiklikler
Bölümler sl100'ün canlı içeriğinde. `bombs` anahtarı parça numarası, değeri fitil.

| Slot | Bölüm | Rol | Şimdiki sürüm → yeni | `bombs` şimdi | `bombs` yeni | Tahmin önce → sonra |
|---|---|---|---|---|---|---|
| 29 | S10 | veryhard | 5 → 6 | {15: 19} | {15: 16} | %53 → %39 |
| 59 | S32 | veryhard | 4 → 5 | {26: 26, 31: 32, 36: 25, 37: 24} | {26: 21, 31: 27, 36: 20, 37: 19} | %74 → %49 |
| 62 | S28 | normal | 4 → 5 | {18: 38, 24: 39, 30: 24} | {18: 42, 24: 43, 30: 28} | %51 → %70 |
| 64 | S35 | hard | 3 → 4 | {18: 36, 19: 36, 24: 35, 25: 32} | {18: 36, 19: 33, 24: 35, 25: 32} | %85 → %50 |
| 69 | Z23 | veryhard | 3 → 4 | {19: 10, 31: 19} | {19: 9, 31: 18} | %59 → %27–30 |

- Başka bölüme dokunma. SL074 ve SL084 bilerek yok: soft launch'ta ölçülecek.
- Her değişen bölümün `version` alanını bir artır. Ön-kayıt ve analiz (`level_id`, `level_version`) ile eşleşiyor.

## Sınama
1. Oyunun bölüm denetimi (açılış kontrolü / çözücü) bu 5 bölümde hatasız geçsin.
2. Her bölümün kayıtlı çözümü Unity'de oynatılınca kazansın.
3. Mevcut EditMode testleri yeşil kalsın.

## Bitiş
- Rapor: `docs/model/PM119_RAPOR.md`. Her bölüm için eski ve yeni `bombs`, yeni sürüm, çözüm sınaması sonucu.
- Mesajının en altında çok kısa özet. Önizleme linki varsa ekle.
- Sonra PM: tahminleri yeni sürümlerle yeniden üretir ve ön-kaydı (021) kilitler.
