# Claude: 5 bölüm (ortak çalışma, kör test)

Dosya `claude_5.json`, SHA-256 ilk 16 hane `bbd5bec8c81ebff5`. ChatGPT'nin bölümleri görülmeden üretildi ve teslim edildi.

## Yöntem
- gen3 üreticisi: evrim, slot başına 10–12 aday × 10 nesil.
- Ceza: kapı ihlalleri ağır cezalı (ana kapılar iki kat).
- Ödül: ortalama oyuncu bandı, zorda usta zorlanır, normalde bomba anı ortada.
- Tasarımcı hamleleri: bombayı istenen derinliğe koyup fitili paya göre ayarlamak, kilidi kazı yoluna koymak, duvarı ustanın çıkışına koymak. Yeni: duvarla bomba kazısını derinleştirmek.
- Onarım: işe yaramayan engel sökülür.
- Kazananın laneti: ortalama oyuncu tahmini seçim ve rapor için ayrı tohumlu 400'er oyun.
- 49'a, önceki denemede "az kala kayıp" kuralını tutturan duvarla derinleştirilmiş tasarım tohum olarak verildi.

## Bölüm kartları

### 49 · çok zor · kapılardan geçti
- **Usta payı:** 0 — en doğru oyunda 0 hamle boşa gidebilir, 1. hatada bomba patlar
- **Bomba** sol, fitil 56: en az 56 çıkışla kurtarılır; usta 56. hamlede çıkarır (90. yüzde)
- **Kilit** üst, sayaç 34: kaldırılsa usta payı 0 → 6, dar an 29 → 5
- **Duvar** L4: kaldırılsa usta payı 0 → 10, dar an 29 → 25
- **Duvar** U4: kaldırılsa usta payı 0 → 3, dar an 29 → 29
- **Süre:** 138 sn (2.23 sn/parça); ortalama oyuncu ilk denemede %48, usta (10 hamlede 1 hata) %0

### 51 · kombo · kapılardan geçti
- **Usta payı:** 6 — en doğru oyunda 6 hamle boşa gidebilir, 7. hatada bomba patlar
- **Bomba** sağ, fitil 17: en az 11 çıkışla kurtarılır; usta 11. hamlede çıkarır (22. yüzde)
- **Kilit** alt sağ, sayaç 9: kaldırılsa usta payı 6 → 10, dar an 0 → 0
- **Kilit** üst sağ, sayaç 12: kaldırılsa usta payı 6 → 9, dar an 0 → 0
- **Süre:** 97 sn (1.98 sn/parça); ortalama oyuncu ilk denemede %76, usta (10 hamlede 1 hata) %100

### 52 · normal · kapılardan geçti
- **Usta payı:** 5 — en doğru oyunda 5 hamle boşa gidebilir, 6. hatada bomba patlar
- **Bomba** alt sağ, fitil 26: en az 21 çıkışla kurtarılır; usta 21. hamlede çıkarır (64. yüzde)
- **Bomba** üst sol, fitil 19: en az 13 çıkışla kurtarılır; usta 13. hamlede çıkarır (39. yüzde)
- **Kilit** üst sol, sayaç 11: kaldırılsa usta payı 5 → 9, dar an 14 → 0
- **Kilit** sağ, sayaç 8: kaldırılsa usta payı 5 → 5, dar an 14 → 12
- **Süre:** 60 sn (1.82 sn/parça); ortalama oyuncu ilk denemede %76, usta (10 hamlede 1 hata) %99

### 54 · zor · kapılardan geçti
- **Usta payı:** 1 — en doğru oyunda 1 hamle boşa gidebilir, 2. hatada bomba patlar
- **Bomba** alt sağ, fitil 32: en az 31 çıkışla kurtarılır; usta 31. hamlede çıkarır (79. yüzde)
- **Kilit** orta, sayaç 21: kaldırılsa usta payı 1 → 4, dar an 12 → 0
- **Kilit** alt sol, sayaç 19: kaldırılsa usta payı 1 → 1, dar an 12 → 6
- **Duvar** D2: kaldırılsa usta payı 1 → 5, dar an 12 → 0
- **Süre:** 70 sn (1.79 sn/parça); ortalama oyuncu ilk denemede %63, usta (10 hamlede 1 hata) %17

### 59 · çok zor · kapılardan geçti
- **Usta payı:** 0 — en doğru oyunda 0 hamle boşa gidebilir, 1. hatada bomba patlar
- **Bomba** alt sol, fitil 43: en az 41 çıkışla kurtarılır; usta 41. hamlede çıkarır (76. yüzde)
- **Bomba** alt sol, fitil 45: en az 44 çıkışla kurtarılır; usta 45. hamlede çıkarır (83. yüzde)
- **Kilit** üst sağ, sayaç 6: kaldırılsa usta payı 0 → 0, dar an 27 → 3
- **Duvar** D0: kaldırılsa usta payı 0 → 2, dar an 27 → 27
- **Süre:** 119 sn (2.20 sn/parça); ortalama oyuncu ilk denemede %62, usta (10 hamlede 1 hata) %1

## Hakem çıktısı (değiştirilmeden)
```
49 CLA049 veryhard: GECTI | usta payi 0 (hedef [0, 1]) | ortalama oyuncu 0.49 (hedef [0.2, 0.3]) | usta kazanir 0.003 | ihlal: yok
51 CLA051 combo: GECTI | usta payi 6 (hedef [3, 6]) | ortalama oyuncu 0.75 (hedef [0.711, 0.811]) | usta kazanir 1.0 | ihlal: yok | danisma R04: ortada bogaz yok; danisma R05: ortada bogaz yok
52 CLA052 normal: GECTI | usta payi 5 (hedef [3, 6]) | ortalama oyuncu 0.784 (hedef [0.71, 0.81]) | usta kazanir 0.986 | ihlal: yok
54 CLA054 hard: GECTI | usta payi 1 (hedef [1, 2]) | ortalama oyuncu 0.648 (hedef [0.35, 0.5]) | usta kazanir 0.17 | ihlal: yok
59 CLA059 veryhard: GECTI | usta payi 0 (hedef [0, 1]) | ortalama oyuncu 0.584 (hedef [0.2, 0.3]) | usta kazanir 0.009 | ihlal: yok
GECTI 5/5  -> hakem_rapor.json
```
