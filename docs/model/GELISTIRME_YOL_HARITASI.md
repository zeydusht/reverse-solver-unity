# Zorluk modeli: yol haritası (model yöneticisi gözüyle, 28 Kasım 2026)

## Model ne yapıyor, ne kadar iyi
- **Ne yapıyor:** pt1 oyuncularının 29.989 hamlesinden "insan hangi parçayı seçer" öğrenildi. Bu botlar bir bölümü yüzlerce kez oynar, sonuç gerçek oranlara kalibre edilir. Çıktısı her bölüm için ilk denemede kazanma oranı, aralığı ve kayıp türü.
- **Karne** (görülmemiş bölümler, 5 kat):

| Ölçü | Değer | Not |
|---|---|---|
| Ortalama hata | 14,9 puan | şans tabanı 7,9; hep-ortalama 30,6 |
| Sıra uyumu | 0,85 | |
| %80 aralık kapsaması | %87,5 | eski kayıtlarda %26–32 |
| Hata büyüklüğü (logit) | tau 0,75 | %50 tahmin ≈ gerçek %32–76 |

- **v4 denemeleri** (oyuncuya göre bot, keskinlik, istif): hiçbiri v3'ten anlamlı iyi değil. Darboğaz model değil, veri: geç bölümlerde 6–8 oyuncu.

## Eksikler ve sıra

### Önce: soft launch başlamadan
1. **Ayar kararları** (`AYAR_ONERILERI_sl100.md`): rolüyle çelişen 7 bölüm. Karar Zeyd'de. Uygulanırsa Claude Code sürümleri artırır.
2. **Ön-kayıt** (`docs/sql/021_model_v31_onkayit.sql`): 100 bölümün tahmini kilitlenir, hedefler girer, zorluk ölçer kurulur. Geri alınamaz, Zeyd'in açık onayıyla. Ayar yapılacaksa ondan sonra.
3. **Veri yolu kontrolü:** 020b ile olay ve devam tablolarının izinleri düzeldi; canlıda denendi. Mağaza sürümü hamle (`moves`) de göndermeli; tf2 gönderiyordu. PM_118'deki canlı yazma sınaması bunu da kapsasın.

### Soft launch'ın ilk 2 haftası
4. **Günlük izleme:** `v_sl_zorluk_olcer` (karar sütunu), `v_pred_vs_actual`, `v_model_score` (Brier, sıra uyumu).
5. **İlk 20 bölüm:** birkaç yüz kurulumda ±5–8 puanla ölçülür. "KOLAY: ayarla" / "ZOR: ayarla" diyenler ayarlanır.
6. **Normal bölümlerin kolaylığı:** v3.1 orta oyunu kolay görüyor (%88; hedef %65–80). Bölümleri ayarlayan v2 modeli aynı fikirde değil. Hangisinin haklı olduğunu soft launch verisi söyler; bu, modelin en önemli sınavı.
7. **Güçlendirici payı:** zorluk ölçer ilk denemedeki güçlendirici payını da gösteriyor. Zor bölümlerde yüksekse oyuncu zorluğu güçlendiriciyle aşıyor demektir.

### 4. hafta: yeniden eğitim
8. **Seçim beyni sl1 hamleleriyle yeniden eğitilir** (`build_dataset.py` → … → `sim_cv.py`). Tahmini veri ~20 kat (1.000 kurulum × ~15 bölüm × ~30 karar). v4 adayları (beta 0,8, oyuncuya göre bot) yeniden sınanır; büyük veride küçük farklar görünür hale gelir.
9. **Mağaza oyuncusu ayarı:** pt1 arkadaş grubuydu. sl1 oyuncularının beceri dağılımı (oyuncu modeli Elo'su) botlara aktarılır.
10. **Tekrar denemeleri ve güçlendirici:** simülatör şimdilik ilk denemeyi ve güçlendiricisiz oyunu modelliyor. Kaç denemede geçildiği ve hangi bölümde güçlendirici alındığı eklenecek.
11. **Keyif ödülü:** ödül v4.1 yapıldı (28 Kasım): zorluk kapısı + evin kitabının kuralları (açılış, boğaz, çığ, az kala kayıp) + son saniye / az kalmıştı. Ağırlıklar hâlâ elle; "devam etti mi" (oyuncu modeli bırakma tehlikesi) gelince ayarlanacak. Keyif sorusu kapalı olduğu için tek doğrudan keyif ölçüsü bu.

### gen3 (30 Kasım, Zeyd'in gen2 geri bildirimi)
- Usta oyuncu ve usta payı modele girdi (`rsmodel/usta.py`): Zeyd'in istediği zorluğun ölçüsü. Kapılar ve ödül-ceza: EGITIM_GUNLUGU §11.
- Sıradaki: Zeyd 41–50'yi oynar → etiketler `ZEYD_ETIKETLERI.csv`'ye → kapılar yeniden sınanır → kalan 51–100. 20–30 etiketten sonra tercih modeli.
- Açık: normal bölümde ortada boğaz (R04/R05) danışmada; yeni mekanik (kitap §E) gelirse kapı olur.

### Sonra
12. **Üretici gen2:** 41–100 için yapıldı (28 Kasım, `TASARIM_KITABI_41_100.md`, EGITIM_GUNLUGU §10). Oyunda değil: önizleme (PM_120), Zeyd'in denemesi, sonra sl100'e alınıp 021 yeniden üretilecek. Açık: yeni tahta şekilleri (üretici şimdilik mevcut tahtaları kullanıyor); zor bölümlerde "az kala kayıp" (K7) bomba kurallarıyla çatışıyor (EGITIM_GUNLUGU §10.5).
13. **Seviye bazlı canlı ayar döngüsü:** zorluk ölçer → ayarlayıcı → yeni sürüm → yeni ön-kayıt → ölç.

## Karar kuralları (ne zaman neyi değiştiririz)
- **Model tek başına** (veri yokken): yalnız aralığın tamamı hedefin dışındaysa ayarla (öncelik 1).
- **Veri gelince:** zorluk ölçerin %80 bandı hedefin tamamen dışındaysa ayarla, değilse bekle.
- **Ayar biçimi:** en küçük değişiklik; tasarım niyeti korunur (zor bölüm bombadan kaybettirir); tek bomba ayarı tüm fitillerden önce gelir; çözüm yeniden oynatılarak doğrulanır.
- **Her ayardan sonra** yeni sürümün tahmini kilitlenir: model, kendi tahminiyle sınanmaya devam eder.

## Veri: ne var, ne eksik
- **Var:** her deneme (`plays`); her hamle, dokunma, takılma, güçlendirici, duraklatma (`moves`); oturum, reklam, çökme (`sl_events`); devam (`continue_events`); cihaz düzeyinde dışlama.
- **Eksik / zayıf:**
  - keyif puanı: soru kapalı, pt1'de yalnız 22 cevap;
  - mağaza oyuncusunun beceri dağılımı: soft launch'la gelecek;
  - booster'ın hangi durumda alındığının nedeni: hamle satırında anı var, nedeni yok; yeterli.
- **Bilerek eklenmeyenler:** yeni sütun gerekmiyor. Eksik olan veri değil, oyuncu sayısı.
