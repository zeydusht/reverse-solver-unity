# PM_136 §1 — geçişler, ÖNCE ölçümü (build 1, `p136-1`, 8 Aralık 00:57)

## Nasıl ölçüldü
- **Araç:** `node Tools/perf/gecis136.js <klasör> --local <build> --cpu 1|4` — yerel build, gerçek GPU'lu Chrome (`--use-angle=d3d11`), 390×844, dokunmatik, iPhone tarayıcı kimliği; CPU 4× için CDP `Emulation.setCPUThrottlingRate`.
- **Pencere:** dokunuştan (kazanma/kaybetmede bölümün bittiği andan) geçişin bitmesinden **1 sn sonrasına** kadar (`TransitionMeter136`, oyunun içinde).
- **İki saat:**
  - **sayfa** = tarayıcının her kare çağrısının zamanı (`performance.now()`); oyuncunun gördüğü gecikmenin asıl ölçüsü. Unity'nin saati WebGL'de bir karede geç, sonrakinde erken okunuyor (30 + 3 ms; ikisi de zamanında gösterilmiş): böyle çift iki ortalama kare sayılıyor (`Fold`, sayfada da aynı kural).
  - **oyun** = `Time.unscaledDeltaTime` ve o karede çalışan adlı parçalar (`Cost136`: kayıt, telemetri, menü kurulumu, dalış …). "En uzun karede" sütunu buradan.
- **Oturumlar** (her biri temiz profil):
  - **S0** — ilk açılış (5 ayrı temiz profil): a, c, a, b.
  - **S1** — bölüm 2'den c / a / b / g / a × 5.
  - **S2** — süre bitince kayıp (`&perfsure=3`) → d, a × 5.
  - **S3** — ders (f). Otomatik yapılamadı: derste Durdur kapalı, 1. bölüm rehberinin sırası çözümle aynı değil. Bkz. "Ölçülemeyen".
  - **S4** — sandıklı bölümler 5, 15, 20, 30 (e). 35 otomatik çözülemedi.
- Bağlantı: `&test=1&perfkayit=1&yakala=1`. Kayıt gerçek PlayerPrefs'e yazılıyor; gönderimler tarayıcıda yakalanıp 201 dönülüyor (Supabase'e gitmiyor). İş canlıdaki kadar.
- Ham veri: `docs/perf/pm136/once/` (`run_cpu1.txt`, `ozet_cpu1.md`, `gecis_cpu1.json`, oturum günlükleri).

## Sonuç — normal hız (CPU 1×), 103 geçiş
| akış | koşu | sayfa en uzun | sayfa >20 / >33 | en uzun karede ne çalıştı (oyun) |
|---|---|---|---|---|
| a menü → bölüm (ilk açılış, S0) | 5 | **54 ms** | 41 / 15 (toplam) | dalışta bölüm kurulumu 27 ms (yerleşim 13, telemetri+kayıt 7), dalış hazırlığı 20 ms; ardından 6–8 kare 26–29 ms (Update dışında) |
| a menü → bölüm (sonraki) | 20 | 19.6 | 0 / 0 | dalış başlangıcı 7 ms |
| b kazanma → kazanma ekranı | 10 | 20.6 | 1 / 0 | — |
| b kazanma ekranı → menü | 10 | **48 ms** | 10 / 10 | Koleksiyon sayfası (≈100 kart) tek karede kuruluyor: Update 35–40 ms + GC |
| c çıkış (onay) → menü | 10 | **217 ms** (1 kez; diğerleri 39–84) | 15 / 14 | Koleksiyon 31–77 ms + GC; 217 ms'lik kare oyunun Update'i dışında (kaynağı bulunamadı) |
| d kayıp → menü | 5 | **79 ms** | 10 / 7 | ilk menü kurulumu 64 ms (ana sayfa 33, giriş 9) + Koleksiyon 40–72 ms |
| d kaybetme ekranı | 4 | 0 kare >20 | 0 / 0 | — |
| e kazanma → sandıklı ekran | 4 | 27–43 ms (oyun) | — | kazanma ekranının kurulumu (`win.show`) 27–43 ms. Sayfa ölçüsü bu akışta kazandıran hamleleri de içerdi (araç hatası, build 2'de düzeltildi) |
| e sandık → ödül | 4 | 17 | 0 / 0 | — |
| e ödül → menü | 4 | **67 ms** | 22 / 14 | ilk menü kurulumu 39–49 ms + Koleksiyon 51–60 ms |
| g sekmeler | 15 | 19 | 0 / 0 | — |
| g pencere aç / kapat | 10 | 18 | 0 / 0 | — |

**Özet:** menüye her dönüş (b, c, d, e) 1–2 karede 39–84 ms. İlk açılışta menü → bölüm 42–54 ms ve 5–10 kare >20 ms. Kazanma ekranı (sandıklı) 27–43 ms. Sekmeler ve pencereler temiz.

## En uzun karelerin kaynağı
1. **Koleksiyon sayfası** menüye dönüşten 0.6 sn sonra (giriş animasyonu sürerken) ≈100 kartıyla tek karede kuruluyor: 30–60 ms + çoğunda GC. b, c, d, e'nin hepsinde en uzun kare bu.
2. **Diğer sayfalar** (Jigolar, Başarılar) sonraki karelerde birer birer: 19–28 ms.
3. **Bölüme ilk giriş:**
   - dalış hazırlığı 20 ms (sonra 7);
   - bölüm kurulumu 27 ms, içinde yerleşim 13, hamle satırı + PlayerPrefs.Save 7;
   - menü dünyasının silinmesi kare sonunda.
4. **Kazanma ekranının kurulumu** 27–43 ms: sandık çubuğu, ödül görselleri ilk kez yükleniyor.
5. **Bağlantı bölümde açıldığında ilk menü** 39–64 ms. Gerçek oyunda menü açılışta kurulduğu için bu bir test bağlantısı durumu, ama dönüşte de görüldü.
6. **GC:** uzun karelerin hemen hepsinde bir toplama var. WebGL'de artımlı GC yok; tahsisler azaldıkça seyreliyor.
7. **Update dışı tek tük uzun kareler** (217 ms c'de, ilk dalıştan sonra 26–29 ms'lik 6–8 kare):
   - oyunun kendi parçalarında görünmüyor;
   - adaylar: ilk dokunuşta ses bağlamının açılması (`&intro=0` ile ilk dokunuş Oyna'ya denk geliyor), tarayıcı tarafı, ölçüm aracının konsol trafiği;
   - kesin değil.
8. **Günlük satırları:** build'de her `Debug.Log` yığın izi topluyor (Log türü "ScriptOnly"). Geçişlerde birkaç satır yazılıyor ve her biri birkaç ms.

## Ölçülemeyen
- **f (ders → menü):**
  - derste Durdur kapalı: ders adımları dokunuşu alıyor, yarıda çıkış yok;
  - ders bölümü bitince menüye b ile aynı yoldan dönüyor. Build 2'de o dönüş `f_ders_menu` adıyla kaydedilir;
  - otomatik ölçüm yapılamadı (1. bölüm rehberinin parça sırası çözümle aynı değil). Telefon testine kaldı.
- **CPU 4×** (build 1, 2 tekrar, S0/S1/S2/S5; sonradan, 8 Aralık 05:00): en uzun kare menü → bölüm 591 ms, kazanma → menü 600, çıkış → menü 1150, kaybet → menü 914, sekmeler 66. Chrome 4×'te boşta bile 20–30 FPS çiziyor. Tablo: `once/ozet_cpu4.md`; önce/sonra `OLCUM_SONRA.md`.
- **Unity Profiler (Editor):** PlayMode testi `Pm136TransitionCosts` build 2 koduyla koşuldu. Önce/sonra karşılaştırmasının asıl kaynağı tarayıcı ölçümü.
