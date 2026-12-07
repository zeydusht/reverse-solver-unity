# PM_133 + PM_133_EK önizleme hazır (7 Aralık 2026, build 4)

**Önizleme:** https://zeydusht.github.io/reverse-solver-unity/p133/?lang=tr. `live/`, `magaza/`, iOS'a dokunulmadı.

- **Değnek dersi (25)** "dene, takılsın" ile yeniden yapıldı; kör izleyici 2 turda da geçti.
- **Takılma kartı, saat, bomba mini sahnesi, sandık çubuğu:** bitti.
- **Zincir altta:** kör izleyici "zinciri göremedim" dedi → durdum. Önizlemede zincir eski haliyle; yeni hal `&zinciralt=1` ile görülür. Karar PM'de.
- **Son tur** (390 ve 664, 4 tarz): KRİTİK/ÖNEMLİ 0.

Ayrıntı: `RAPOR_EK.md`. Aşağısı PM_133'ün ilk önizleme notu (geçmiş).

---

# PM_133 önizleme hazır: durum BİTMEDİ

**Önizleme:** https://zeydusht.github.io/reverse-solver-unity/p133/?lang=tr (ayrı klasör, build 3). `live/`, `magaza/` ve iOS'a dokunulmadı. Yerel ve canlı doğrulama 4/4.

**Neden BİTMEDİ:** değnek dersi (25) kör izleyiciden 2 turda da geçmedi, tur sınırı (3) doldu. Altın kenar çizgisi eklendi; izleyici değişen kenarı gördü ama "ne değiştirdiğini anlayamadım" dedi. Eksik olan, parçanın önce neden çıkamadığının gösterilmemesi. Öneri PM'e soru 1'de.

Öbür 6 ders (1, 6, 7, 11, 13, 18) kör izleyiciden geçti. Son turda yutulan dokunuş 0, yerleşim çakışması 0 (390 ve 664), font 0, Tempo KRİTİK 0. Yazılar sonuçtan en az 1,07 sn sonra açılıyor.

## Süre tablosu (hedef 3 sa, **~3 sa 55 dk, aşıldı**)
| Aşama | Süre |
|---|---|
| Plan + plan eleştirisi | 3 dk |
| Yapım + derleme + testler + masa başı (15/15) | 39 dk |
| 3 build + yerel doğrulama | ~36 dk |
| Tur 1 (test 50 dk + düzeltme) | ~65 dk |
| Tur 2 (test 49 dk + 2 KRİTİK düzeltme + kör izleyici) | ~77 dk |
| Tur 3 + kör izleyici + pano + Codex + canlı doğrulama | ~35 dk |
| Rapor | ~8 dk |

Ayrıntı: `docs/qa/ekip/PM_133/sureler.md`. Codex: plan 92 sn, sonuç 157 sn, sanat ~5 dk.

## Açık kalanlar
1. **Değnek dersi (KRİTİK):** "dene, takılsın" adımı mı, küçük önce/sonra mı? (PM'e soru 1)
2. **Takılma kartı ışıklı parçayı örtüyor** (Codex ÖNEMLİ). Dokunuş artık kaybolmuyor, adımı ilerletiyor.
3. **Saat dersi:** süre ders bitince 0:15 → 0:21 zıplıyor (Codex ÖNEMLİ).
4. Bomba mini sahnesinin patlama anı karede yok, test aracı sorunu (gerçek patlama `bomba_patlama.gif`'te).
5. "+3 Makas" ödül anında çubuğun hizasında. Zincir halkaları komşu çıkıntının üstünden geçiyor (disk değil).
6. Fırça mı yıldız mı (çubuk ikonu)?

## Dosyalar (`docs/art/pm133/`)
- `dersler.png`: her ders bölümü için olay zaman çizelgesi ve kareler.
- `zincir_disk.png`, `sandik_cubuk.png` (fırça + yıldız, 3x).
- `sandik_odul.gif` (tık tık tık + ödül + altın), `makas_ders.gif`, `bomba_patlama.gif`.
- `RAPOR.md`: istenenler/ölçülen, booster sayıları (4 → 3), süreler, ekip ne buldu, kör izleyici, Karar verdim, PM'e sorular.

## Linkler
- 1 (yumuşak geçiş): https://zeydusht.github.io/reverse-solver-unity/p133/?lang=tr&icerik=gomulu&lv=1
- 6 makas: https://zeydusht.github.io/reverse-solver-unity/p133/?lang=tr&icerik=gomulu&lv=6
- 7 zincir: https://zeydusht.github.io/reverse-solver-unity/p133/?lang=tr&icerik=gomulu&lv=7
- 11 bomba: https://zeydusht.github.io/reverse-solver-unity/p133/?lang=tr&icerik=gomulu&lv=11
- 13 çekiç: https://zeydusht.github.io/reverse-solver-unity/p133/?lang=tr&icerik=gomulu&lv=13
- 18 saat: https://zeydusht.github.io/reverse-solver-unity/p133/?lang=tr&icerik=gomulu&lv=18
- 25 değnek: https://zeydusht.github.io/reverse-solver-unity/p133/?lang=tr&icerik=gomulu&lv=25
- Sandık (5'i bitir): https://zeydusht.github.io/reverse-solver-unity/p133/?lang=tr&icerik=gomulu&lv=5
- Sandık (10'u bitir): https://zeydusht.github.io/reverse-solver-unity/p133/?lang=tr&icerik=gomulu&lv=10
- Yıldız ikonuyla sandık: https://zeydusht.github.io/reverse-solver-unity/p133/?lang=tr&icerik=gomulu&lv=5&sandikikon=yildiz

Yayın PM onayından sonra. **Duruyorum.**
