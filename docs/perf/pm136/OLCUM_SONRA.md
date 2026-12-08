# PM_136 §1 — geçişler, SONRA ölçümü (build 5, `p136-5`, 8 Aralık)

Önce ölçümü: `OLCUM_ONCE.md` (build 1). Yöntem aynı (`Tools/perf/gecis136.js`, 390×844, gerçek GPU'lu Chrome, dokunmatik). Sayılar **sayfa** saatinden (oyuncunun gördüğü); "oyun" saati WebGL'de bir karede geç, sonrakinde erken okunduğu için 30 ms'lik çiftler veriyor, karar sayfa saatiyle.

## Tek satır
**1×:** en uzun kareler build 1 → 5: çıkış→menü 217→47 ms, kaybet→menü 79→50, sandık 365→124, ödül→menü 67→43; aynı bölümden menüye dönüş 48→17 (hedefte). **4×:** 591–1150 → 150–330 ms. **Hedef tutmadı:** yeni bölümden menüye dönüşte her seferinde 34–41 ms, oturumun ilk menüsü 43–50, yeni bölüm kurulumu 27–30 ms.

## Önce / sonra — normal hız (1×)
Sayfa saati, tüm tekrarlar. Önce = build 1 (`once/ozet_cpu1.md`), sonra = build 5 (`sonra5/ozet_cpu1.md`). "–": build 1'de bu oturum yoktu.

| akış | önce en uzun (ms) | önce >20 / >33 | sonra en uzun (ms) | sonra >20 / >33 | hedef (0 kare >20) |
|---|---|---|---|---|---|
| a menü → bölüm, ilk açılışın ilk girişi (S0, 5 profil) | 54 | 41 / 15 | 43 (bir kez 210) | 38 / 4 | **tutmadı**: girişte 7–8 kare 21–43 ms |
| a menü → bölüm, sonraki girişler | 19.6 | 0 / 0 | 20.0 | 0 / 0 | tuttu |
| a menü → yeni bölüm (ilerleme, S5) | – | – | 44 | 7 / 7 | **tutmadı**: yeni bölümün kurulumu 27–30 ms |
| b kazan → kazanma ekranı | 30 | 2 / 0 | 123 (oturumun ilk kazanması, bir kez; diğerleri ≤ 20) | 1 / 1 | **tutmadı** (bir kez) |
| b kazanma ekranı → menü, aynı bölüm (S0, S1) | 48 | 10 / 10 | 17.3 | 0 / 0 | tuttu |
| b kazanma ekranı → menü, yeni bölüm kazanılınca (S5) | – | – | 41 | 15 / 9 | **tutmadı**: her dönüşte 34–41 ms (menü ana sayfası + ekleri ≈ 30 ms) |
| b kazanma ekranı → sonraki bölüm | – | – | 46 | 5 / 4 | **tutmadı** |
| c çık → menü | 217 | 15 / 14 | 47 (oturumun ilk menüsü; sonrakiler ≤ 19.3) | 5 / 2 | **tutmadı** (ilk menü) |
| d kaybet → menü | 79 | 10 / 7 | 50 (ilk menü; sonrakiler ≤ 19.9) | 3 / 2 | **tutmadı** (ilk menü) |
| d kaybetme ekranı | 0 | 0 / 0 | 0 | 0 / 0 | tuttu |
| e kazan → sandıklı ekran | 365 | 19 / 16 | 124 (bir kez; diğerleri ≤ 20) | 3 / 1 | **tutmadı** (bir kez) |
| e sandık → ödül | 17 | 0 / 0 | 39 | 1 / 1 | **tutmadı** (bir kez) |
| e ödül → menü | 67 | 22 / 14 | 43 | 10 / 4 | **tutmadı** |
| g sekmeler (S1) | 19 | 0 / 0 | 19.2 | 0 / 0 | tuttu |
| g menüye gelir gelmez Koleksiyon (sabırsız, S7) | – | – | 61 | 8 / 6 | **tutmadı** |
| g pencere aç / kapat | 18 | 0 / 0 | 17 | 0 / 0 | tuttu |
| h dalıştan hemen sonra ilk hamle (S7) | – | – | 41 | 4 / 4 | **tutmadı** |

Seyrek 120–380 ms'lik tek kareler (build 1'den beri, oyunun Update'i dışında, sebebi bulunamadı) bu sayılara dahil.

## Önce / sonra — 4× yavaşlatma
CPU 4× (CDP `Emulation.setCPUThrottlingRate`), 2 tekrar, oturumlar S0, S1, S2, S5. Önce = `once/ozet_cpu4.md` (build 1; S0'da ikinci profil açılamadı), sonra = `sonra5/ozet_cpu4.md`.

| akış | önce en uzun (ms) | önce >20 / >33 | sonra en uzun (ms) | sonra >20 / >33 |
|---|---|---|---|---|
| a menü → bölüm | 591 | 539 / 130 (8 koşu) | 210 | 398 / 80 (10 koşu) |
| a menü → yeni bölüm | 241 | 75 / 20 | 149 | 89 / 16 |
| b kazan → kazanma ekranı | 187 | 246 / 33 | 147 | 105 / 26 |
| b kazanma ekranı → menü | 600 | 175 / 44 | 185 | 191 / 81 (6 koşu, önce 5) |
| c çık → menü | 1150 | 66 / 24 | 272 | 131 / 66 |
| d kaybet → menü | 914 | 22 / 8 | 328 | 47 / 30 |
| g sekmeler | 66 | 1279 / 59 | 64 | 66 / 14 |
| g pencere aç / kapat | 80 / 44 | 68 / 8 · 40 / 2 | 57 / 36 | 19 / 5 · 6 / 1 |

- **Hedef (0 kare >33 ms) tutmadı.** En uzun kareler 2–4 kat kısaldı ama hepsi 33 ms'nin çok üstünde.
- 4×'te Chrome bu oyunu **boşta bile** 20–30 FPS çiziyor: rAF aralığı sekmelerde 50 ms. Bu yüzden ">20 / >33" sayıları pencere uzunluğuyla büyüyor; asıl karşılaştırma "en uzun kare". Bu ölçümle 0 kare >33 ms ulaşılabilir bir hedef değil. Gerçek iPhone sayıları için `perf` satırları (TestFlight / Safari) beklenmeli.

## Ne düzeltildi
1. **Koleksiyon (≈100 kart) artık tek karede kurulmuyor.** Menüye dönüşten 0.6 sn sonra karede 3 ms'lik dilimlerle kuruluyor. Sekmesine erken dokunulursa sayfalar kayarken karede 8 ms. Eskiden dönüşlerin hepsinde en uzun kare buydu (30–77 ms). Sekmeye erken dokunuş build 3'te 60–115 ms'ydi, build 4'ten beri 2 ms.
2. **Diğer sayfalar** (Jigolar, Başarılar) geçişin penceresi kapanınca birer birer kuruluyor. Kaydırma başlarsa komşu sayfa o an kuruluyor.
3. **Kayıt ve gönderimler geçişten sonra.** Geçiş sürerken istenen gönderim, geçiş bitince gidiyor. Sıra ve içerik aynı. Sayfa arka plana geçer ya da kapanırsa hemen gidiyor. PM_135 testleri geçiyor.
4. **Eski dünyanın silinmesi** karede 60 parça, geçiş bittikten sonra.
5. **Resim çözme** (1024 px bölüm resmi, 30–55 ms) sessiz bir kareyi bekliyor: geçiş yok, parmak yok, son dokunuştan 0.8 sn geçmiş. En çok 6 sn bekliyor.
6. **Isınma:**
   - Bölümde açılan ziyarette menü bir kez görünmeden kuruluyor (açılış karesinde, ≈46 ms). Hikâye filmi oynuyorsa filmin 1.5. saniyesinde kuruluyor.
   - Kazanma ekranının 12 görseli, bölüm oynanırken hiçbir şey kıpırdamıyorsa karede bir tane önceden yükleniyor.
   - Ses bağlamı açılışta kuruluyor, ilk dokunuşta değil. `&sesonce=0` eski davranış.
7. **Günlük satırları** web build'de yığın izi toplamıyor (Log türü: None). Hatalar ve uyarılar yığın iziyle kalıyor.
8. **iOS:** NativeHost 60 FPS'i her saniye yeniden istiyor (vSync 0, `targetFrameRate` 60). Artımlı GC açık (`gcIncremental: 1`). 30'a düşüren bir ayar bulunmadı. iPhone'da Düşük Güç Modu açıkken iOS oyunu 30 FPS'e kilitler.
9. **Ölçüm:**
   - Her geçiş bir `perf` satırı gönderiyor (sl_events: akış, en uzun kare, >20 ve >33 kare sayısı).
   - Gizli FPS göstergesi: Ayarlar'da sürüm yazısına 5 dokunuş, ya da `&fps=1`. Üçüncü satırda son geçiş ve en uzun karesi görünüyor.

## Kalanlar (hedefe ulaşılmayan yerler)
1. **Yeni bölüm kazanılıp menüye dönülünce her seferinde 34–41 ms'lik 1–2 kare** (oyuncunun en sık yolu). Menü ana sayfası her dönüşte yeniden kuruluyor; aynı bölüm tekrar oynanınca 5–6 ms, yeni bölümden sonra ≈ 30 ms (ana sayfa + ekleri: hediye kutusu, sıradaki tablo, oda). Çözüm önerisi: menüyü bölüm sırasında gizli ve canlı tutmak, dönüşte yalnız değişen parçaları (bölüm no, tablo, ilerleme) güncellemek. PM §1.3 "menüyü hazır tut" maddesinin tam hâli; bu turda yapılmadı.
2. **Oturumun ilk menüsü** (bölümde açılan oturumda, çıkış/kaybetme/sandık sonrası): 43–50 ms. Açılıştaki gizli kurulum (≈ 45 ms) ilk gerçek kurulumu yalnız yarıya indirdi.
3. **Yeni bölümün kurulumu** (menü → yeni bölüm, kazanma → sonraki): 27–30 ms'lik tek kare (`dive.build` / `level.layout`). Bölüm kurulumunu karelere bölmek StartLevel'ın yeniden yazılmasını istiyor.
4. **İlk açılışın ilk bölüm girişi:** 7–8 kare 21–43 ms (dalış başlangıcı 16–20 ms + ilk kez çizilen görseller).
5. **Oturumun ilk kazanma ekranı** bir kez 123 ms; sandıklı ekran bir kez 124 ms. Kazanma görsellerinin bölüm sırasındaki ısınması diğer tekrarlarda işe yaradı (≤ 20 ms).
6. **Menüye gelir gelmez Koleksiyon'a basmak** (sabırsız): 34–61 ms (kartların acele kurulumu karede 8 ms'yi aşıyor).
7. **Dalıştan hemen sonraki ilk hamle:** 34–41 ms. Otomatik oyuncu bölüm açılır açılmaz oynuyor; sonraki bölümün tablosu (1024 px, 30–55 ms) ilk saniyelerde çözülüyor ve hamleye denk gelebiliyor. Gerçek oyuncu ilk saniyede genelde bakıyor; iPhone testinde bakılmalı.
8. **Seyrek 120–380 ms'lik tek kareler** build 1'den beri, oyunun Update'i dışında. Kaynağı (tarayıcı/GPU/GC) bulunamadı.
9. **4× hedefi:** 1×'te 27–45 ms olan kareler 4×'te 33 ms'yi aşar (tablo yukarıda).

## Ölçülemeyen
- **f (ders → menü):** derste Durdur kapalı, ders bölümü bitince menüye b ile aynı yoldan dönüyor. Otomatik ölçülmedi, telefon testine kaldı.
- **Hikâye filmi → 1. bölüm yolu:** testler `&intro=0` ile. Filmin sırasındaki menü ısınması ölçülmedi.

## Ham veri
- `once/`: build 1 (1×; 4× `once/ozet_cpu4.md`).
- `sonra/`: build 2.
- `sonra3/`, `sonra4/`: build 3 ve 4 (ara ölçümler).
- `sonra5/`: build 5 (son).
- `b2kiyas/`: build 2'nin yeni ölçüyle tekrarı (nadir takılmanın build 3'ten önce de olduğunu gösteriyor).
