# PM_118 raporu: soft launch oyuncu modeli ölçümü

Dal `olcum-oyuncu` (PM_117A'nın üstünde). Push ve yayın yok. Oyun davranışı değişmedi, yalnız telemetri eklendi.

## 1. `ad_offer`
- Ödüllü düğme ekranda göründüğünde bir satır: `event = ad_offer`, `placement`, `lv`, `level_id`, `network`.
- Görünüm başına bir kez (`Ads.Offered(yerleşim, görünüm)`). Aynı ekran yeniden çizilirse yazılmaz:
  - **R1** (`r1_sure`): süre bitti teklifi başına bir kez. Panel yeniden kurulsa da aynı teklif.
  - **R2** (`r2_altin`): kazanılan deneme başına bir kez (kazanma ekranı).
  - **R3** (`r3_booster`): denemede boş kalan her booster yuvası için bir kez. Yuva dolup yeniden boşalırsa yeni teklif.
  - **R4** (`r4_hediye`): menü ziyareti başına bir kez. Menü aynı ziyarette yeniden kurulursa yazılmaz.
- Reklam hazır değilken düğme gizli. O zaman `ad_offer` yazılmıyor, `ad_skipped_not_ready` eskisi gibi.
- Sıra: `ad_offer` → (`ad_paid`) → `ad_shown` → `ad_reward`.

## 2. AdMob geliri: ayrı `ad_paid` satırı
- `OnAdPaid` → `ad_paid`. `revenue = AdValue.Value / 1.000.000` (USD), `value` = kesinlik (`Precise`, `Estimated`, `PublisherProvided`, `Unknown`; test reklamında `Unknown`).
- `ad_shown` artık reklam ekrandayken yazılıyor (kapandı ya da ödül verildi), gelirsiz (`revenue` boş). Önceden `ad_shown` yalnız `OnAdPaid` gelirse yazılıyordu: ödeme gelmeyen gösterim hiç görünmüyordu.
- **Neden ayrı satır:** `OnAdPaid` kapanıştan önce de sonra da, bazen çok geç gelebiliyor. Tek satırda toplamak için ya beklemek ya da sonradan güncellemek gerekirdi. Satırlar değişmez (`row_id` çakışmada atlanır), güncelleme yok. Ayrı satırda hiçbir şey beklemiyor; gelir yalnız `ad_paid`'de, iki yerde birden değil.
- `ad_paid` satırında da `placement` ve `lv` var. Seviye, ödemenin geldiği an değil, gösterimin başladığı an (geç gelen ödeme doğru bölüme yazılıyor).
- Her reklam satırında `lv` ve `level_id`: oynanan bölüm (kazanma ekranı dahil), menüde sıradaki bölüm.

## 3. Olay adları
- Kodda yazılan adlar: `first_open, session_start, session_end, att_status, ad_offer, ad_shown, ad_paid, ad_reward, ad_failed, ad_skipped_not_ready, crash, audio_decode_fail`. Hepsi 020'nin listesinde. Test, kaynak koddaki bütün olay adlarını bu listeyle karşılaştırıyor.
- Oyun `v_sl_*` görünümlerini okumuyor; yalnız `sl_events`'e ve `plays`'e yazıyor.

## 4. Betikler
- `pip install` ile eksik paketler kuruldu (numpy, pandas, scipy, openpyxl, matplotlib, scikit-learn; torch kurulmadı, bunun için gerekmiyor).
- `python -m tahmin.rapor_sl1 --sahte --cikti ../out/tahmin/sl1_sahte`: **hatasız bitti** (150 kurulum, rapor + huni/ltv/reklam/segment CSV ve grafikleri).
- `python -m tahmin.calistir` (sahte CSV, `--sql`): hatasız. `tahminler.csv` sütunları `player_predictions` ile birebir: `device_id, model_version, made_at, horizon_days, pred_levels, pred_revenue_usd, segment, risk, detail`.

## 5. Canlı yazma sınaması (anon anahtarı, oyunun başlıkları)
| İstek | 1. | 2. |
|---|---|---|
| `POST sl_events?on_conflict=row_id` (ad_offer, cohort test) | 201 | 201 |
| `POST continue_events?on_conflict=row_id` (cohort test) | 201 | 201 |

İkinci gönderimler atlandı (201). Anahtar hiçbir dosyaya yazılmadı.

## Testler
- `Pm118Tests`: her yerleşim için teklif tek satır, sonra `ad_paid` (5.000 mikro → 0,005, `Unknown`), `ad_shown`, `ad_reward`; yeniden çizimde teklif yok, yuva yeniden boşalınca var; geçiş reklamında ödeme satırı gösterimin bölümüyle; satır JSON'unda `placement`, `lv`, `level_id`; olay adı listesi.
- EditMode 875/0 (2 atlanan, eskiden de).

## Doğrulanmadı
- Gerçek AdMob'la iPhone'da (`ad_paid` kesinlik değeri, geç gelen ödeme). Mac/Xcode derlemesi gerekiyor.
