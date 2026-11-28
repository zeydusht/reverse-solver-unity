# sl100 ayar önerileri (model v3.1, 28 Kasım 2026)

Kaynak: `Tools/model/ayarlayici.py`, ayrıntı tabloları `Tools/model/out/v4/ayar_*.csv`. **Hiçbiri oyuna uygulanmadı.**
Hedefler: PM_82 zorluk eğrisi (ilk denemede kazanma, ortalama oyuncu).

## Nasıl okunur
- "Tahmin" = model v3.1'in en olası değeri; parantezde gerçek oranın %80 aralığı.
- Bir bölüm yalnız aralığının neredeyse tamamı (en az %80 ihtimal) hedefin dışındaysa listeye girdi. Bandın biraz dışında kalanlar listede yok: modelin hatası ±20 puan.
- Her önerinin ardından bölümün kayıtlı çözümü yeniden oynatıldı; çözülemeyen öneri yok.
- Tahminler pt1 oyuncularına göre (54 kişi, çoğu arkadaş). Mağaza oyuncusu daha zayıfsa bölümler tahminden zor çıkar.

## Öncelik 1: rolüyle çelişen 7 bölüm (soft launch'tan önce karar)

| Slot | Bölüm | Rol (hedef) | Tahmin | Önerim | Sonra | Kayıp türü | Diğer seçenek |
|---|---|---|---|---|---|---|---|
| 69 | Z23 | çok zor (%20–30) | %59 (30–83) | **bütün fitiller −1** (10→9, 19→18) | %27–30 (iki ayrı koşu) | bomba %83–85 | — |
| 64 | S35 | zor (%35–50) | %85 (63–95) | **yalnız 19 numaralı bomba 36→33** | %50 | bomba %62 | süre 87→48 sn: %40 ama kayıp süreye kayar |
| 84 | SL084 | zor (%35–50) | %78 (51–92) | **süre 95→52 sn** | %41 | süre ağırlıklı | uzun fitiller −2: %60 (yetmiyor) |
| 74 | SL074 | zor (%35–50) | %81 (57–94) | **süre 106→58 sn** | %50 | süre ağırlıklı | uzun fitiller −2: %58 |
| 29 | S10 | çok zor (%20–30) | %53 (30–74) | **fitil 19→16** | %39 | bomba %77 | süre 60→33 sn: %31; fitille %39'un altına inmiyor |
| 59 | S32 | çok zor (%20–30) | %74 (46–90) | **bütün fitiller −5** | %49 | bomba %65 | süre 87→48 sn: %29 ama kayıp süreye kayar |
| 62 | S28 | normal (%70–80) | %51 (23–77) | **bütün fitiller +4** | %70 | bomba %30 | rolünü "zor" yap, olduğu gibi bırak (%51) |

Notlar:
- **S10 ve S32 fitille "çok zor" bandına inmiyor.** Daha kısa fitilde bölüm çözülemez hale geliyor. Önerdiğim değişiklik onları zor bandına indiriyor. Tam "çok zor" isteniyorsa ya süre kısaltılır (kayıp süreye kayar) ya da bu slotlara başka bölüm konur.
- **SL074 / SL084'te 4 fitilli küçük bir bomba var.** "Bütün fitiller −2" bölümü bozuyor. Süre önerisi oranı tutturuyor ama kaybı süreye kaydırıyor. Zor bölümün bombadan kaybettirmesi isteniyorsa önce soft launch'ta ölç.
- **S35'te uçurum var:** bütün fitiller −1 → %76, −2 → %13. Tek bomba ayarı bu yüzden seçildi.

## Öncelik 2: orta oyunun normal ve kombo bölümleri (önce ölç)
- 27–98 arasındaki 33 normal / kombo bölüm tahminen hedeften kolay: ortalama %88, hedef %65–80.
- Banda sokmak için sürelerin %30–45 kısaltılması gerekiyor. Bu büyük bir değişiklik.
- Önerim: **şimdi dokunma, soft launch'ta ölç.** 1.000 kurulumla 30. bölüm ±5, 60. bölüm ±7,5 puanla ölçülür. `v_sl_zorluk_olcer` hangisinin gerçekten kolay olduğunu söyler.
- Bölüm bölüm süre önerileri yine de hazır: `out/v4/ayar_onerileri.csv` (öncelik 2 satırları).

## Sıra önemli: ayar ve ön-kayıt
1. Önce hangi ayarların yapılacağına karar verilir.
2. Değişen bölümlerin sürümü artırılır (Claude Code).
3. PM tahminleri yeni sürümler için yeniden üretir ve öyle kilitler (`onkayit_021.py` → `docs/sql/021_model_v31_onkayit.sql`).
4. Soft launch başlar.

Ayar yapılmayacaksa 021 bugünkü haliyle hemen kilitlenebilir.
