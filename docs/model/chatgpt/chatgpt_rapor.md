# Reverse Solver — ChatGPT bölüm teslimi

Tarih: 2 Aralık 2026. Beş slot, 400'er oyunluk değiştirilmemiş hakemle **5/5 GEÇTİ**; beşinin de kalibre ortalama oyuncu tahmini kendi hedef bandında. 51 ve 52 için orta boğaz danışma notları aynen duruyor; bu iki bölümde bu tavsiyeyi sağlayamadım. Zor ve çok zor üç bölüm gerekli boğazı sağlıyor.

## Yöntem ve sınırlar

Yalnız `docs/model/chatgpt/` içindeki kılavuzu, tahtaları, eşikleri ve verilen model kodunu kullandım. Proje kökündeki `AGENTS.md` çalışma kurallarını okudum; `docs/model/ortak/` veya diğer tasarımcının bölümlerini açmadım. Bu oturumun çalışma alanı boş olduğu için kiti izinli çalışma alanına kopyaladım, aramaları orada yaptım. Özgün klasöre teslim edilenler yalnız istenen iki dosyadır.

Önce her tek hücreli parçanın kazı derinliğini ölçtüm. Duvar ve en fazla üç tırnak değişimiyle adaylar üreten bağımsız, sabit tohumlu bir arama yazdım. İlk hızlı kazı yaklaşımının bazı 49 adaylarını olduğundan derin sıraladığını görünce son seçimi bu yaklaşıma bırakmadım; kitin dal-sınır kazısını, usta yolunu ve gerçek seçenek eğrisini kullandım. Ardından bomba hücrelerinin çıkış şeritlerini kapatan yerleşimleri sistematik denedim. Kilitleri kazı hattına koyup sayacı, fitili ve gerektiğinde ikinci bombayı birlikte ayarladım. 59'da tek bombanın G=0 ve G=1 halleri hedefin iki yanına düştüğü için iki derin bombaya geçtim. 54'te ek üst mühür ve G=2, kapıları korurken hedef tahmin bandına girdi.

Kilit ve duvarları tek tek kaldıran özgün ablasyon testini kullandım; etkisiz engelleri eledim. Şanslı kısa simülasyonlara güvenmemek için ön elemedeki 60–100 oyunluk ölçümlerden sonra teslim dosyasını standart 400 oyunla yeniden değerlendirdim. Bu son değerlendirmede hakemin tohumları değişmedi. Süreyi sıkıştırarak hedef tutturmadım; son süreler parça başına 2,27–2,30 saniye. Kaybın ana nedeni bombalar.

Tahtaların `pieces`, `w`, `h`, `image` alanları birebir korundu. Toplam **bir tırnak** değişti: yalnız GPT052'de `vEdge[1][1]`, `0 → -1`. Diğer dört tahtanın tırnakları da aynı. Her `solution` tam parça sayısı kadar çıkış içeriyor ve motorda kazanıyor. Hakem, kurallar, eşikler ve kalibrasyon dosyaları değişmedi; bu dosyaların SHA-256 değerlerini özgün klasör ile çalışma kopyası arasında karşılaştırdım.

Buradaki yüzdeler hakemin **kalibre ilk deneme tahminidir**; 400 botun ham kazanma oranı değildir. `usta_kazanir` alanı da her hamlede %10 hata varsayan ayrı bir olasılık ölçüsüdür; deterministik usta çözümünün geçerliliğiyle karıştırılmamalı. Bunlar gerçek oyuncu testi yerine geçen kesin başarı oranları değildir. Çok zor bölümlerde G=1 bir boşa çıkışa pay bırakır; ikincisi kritik bombayı kaçırır. GPT054'te G=2 olduğundan üç boşa çıkış kritik sınırı aşar.

## Son ölçüm

| Slot | Rol | G | Ortalama tahmin | Hedef | İlk 3 en az seçenek | En uzun orta boğaz | Karar |
|---|---|---:|---:|---|---:|---:|---|
| 49 | çok zor | 1 | %26.8 | %20.0–30.0 | 4 | 6 | GEÇTİ |
| 51 | kombo | 6 | %75.0 | %71.1–81.1 | 12 | 0 | GEÇTİ |
| 52 | normal | 6 | %77.4 | %71.0–81.0 | 5 | 0 | GEÇTİ |
| 54 | zor | 2 | %43.5 | %35.0–50.0 | 5 | 9 | GEÇTİ |
| 59 | çok zor | 1 | %22.1 | %20.0–30.0 | 2 | 5 | GEÇTİ |

## Hikâye kartları

Koordinatlar ve parça numaraları motor gibi **sıfırdan** başlar; x sağa, y aşağı artar. Bomba çıkış hamleleri hakemin usta planıdır; seçenek eğrisi ayrı akıllı oyuncu yolundan ölçülür.

### GPT049 — İki mühür arasındaki geçit

- **Açılış:** İlk üç adımda en az dört kazandıran seçenek. Oyuncu hemen tek sıraya zorlanmadan tahtayı okuyabilir.
- **Düğüm:** Ortada altı adımlık tek seçenek dizisi; bu çözülmeden soldaki derin bombaya erişilmez.
- **Bomba anı:** Parça 33, `(1,4)`, fitil 54. Usta 53. çıkışta alır; G=1. Kazı sayısı 53, bu ölçümde arama tamamlandı.
- **Kilit:** Parça 35, `(3,4)`, sayaç 31. Usta yolunda 23 çıkıştan sonra geometrik olarak serbestken hâlâ kilitlidir. Teslim çözümünde supap yardımıyla 30. çıkışta alınır; dolayısıyla sayaç 31 diye 31 hamle beklendiğini iddia etmiyorum. Kilidi kaldırınca G=4 ve dar an sayısı 20'den 5'e iner.
- **Duvarlar:** `D1`, alt kenarın x=1 çıkışını; `L4`, sol kenarın y=4 çıkışını mühürler. D1 kaldırılınca dar anlar 20→4; L4 kaldırılınca G 1→10 ve dar anlar 20→13 olur. İkisi de seçilen çıkış sırasını değiştirir.
- **Beklenen oyuncu kararı:** Başlangıçtaki rahatlığı sınırsız pay sanmamak, kilitli hattın ne zaman açılacağını izlemek ve son bombaya gelmeden gereksiz iki parçayı harcamamak. Tahmin %26,8; süre 142 sn.

### GPT051 — Kilit açılana kadar çevreyi düzenle

- **Açılış:** İlk üç adımda en az 12 seçenek; kombo slotunda geniş bir hazırlık alanı var.
- **Düğüm:** Sert bir tek seçenek koridoru yok; danışma R04 ve R05 karşılanmadı. Gerilim, açık görünen yan hattın kilidi ile bomba kazısını birlikte zamanlamaktan geliyor.
- **Bomba anı:** Parça 29, `(1,4)`, fitil 27. Usta 21. çıkışta alır; G=6. Bomba anı bölümün yaklaşık %43'ünde, finali boşaltacak kadar erken ama başlangıç hediyesi değil.
- **Kilit:** Parça 21, `(0,3)`, sayaç 18. Geometrik olarak baştan serbesttir, ancak açılamaz; teslim çözümünde 19. çıkışta alınır. Supap kullanılmaz. Kilit kaldırılınca G 6→17: dekor değildir.
- **Duvar:** Yok. Etkisiz tema duvarı eklemek yerine kilit–bomba birleşimini kullandım.
- **Final ve beklenen karar:** Kilit açılıncaya kadar işe yarayan çevre parçalarını seçmek, sonra bombayı kurtarıp son bölümü çok çıkışla temizlemek. Son %30 çığ oranı yaklaşık 0,490; tahmin %75,0, süre 112 sn.

### GPT052 — Orta oyunda tek öncelik

- **Açılış:** İlk üç adımda en az beş seçenek.
- **Düğüm:** Tek seçenekli orta boğaz yok; R04–R05 danışması karşılanmadı. Bu bölümü 49'dan sonraki daha okunaklı normal ritim olarak bıraktım.
- **Bomba anı:** Parça 24, `(1,4)`, fitil 18. Usta 12. çıkışta alır; G=6. Bomba bölümün yaklaşık %36'sında kurtulur.
- **Kilit ve duvar:** Yok; süs engel eklenmedi. Tek tırnak değişikliği `vEdge[1][1]: 0→-1`, üst sol komşuların yakalama ilişkisini değiştirir. Bütün parça hücreleri aynıdır.
- **Final ve beklenen karar:** Bir bombaya orta oyunda öncelik verip açılan alanı kullanmak. Son %30 çığ oranı yaklaşık 0,534; tahmin %77,4, süre 75 sn.

### GPT054 — Üstten ve alttan mühürlü dolaşım

- **Açılış:** İlk üç adımda en az beş kazandıran seçenek.
- **Düğüm:** Son %30'dan önce dokuz adımlık tek seçenek dizisi; geniş açılışın ardından belirgin bir çözüm sırası gerekir.
- **Bomba anı:** Parça 26, `(5,4)`, fitil 34. Usta 32. çıkışta alır; G=2. Patlama sınırı son beş parçaya denk gelir; kayıp sona yakındır.
- **Kilit:** Parça 15, `(0,3)`, sayaç 26. Usta yolunda yedi çıkıştan sonra geometrik olarak serbest olsa da kilitlidir. Teslim çözümü supapla bu hattı açar ve parçayı 19. çıkışta alır. Kilit kaldırılınca G 2→4, dar anlar 16→0 olur. Kilidin işlevi düz 26 hamle bekletmek değil, hattı ve supap sırasını düzenlemektir.
- **Duvarlar:** `D5`, x=5'in alt çıkışını; `U3`, x=3'ün üst çıkışını kapatır. Her birinin kaldırılması dar an sayısını 16→15 indirir; ikisi de özgün K4 testini geçer. Bu bölümde etkileri G artışından çok seçenek sırasındadır.
- **Beklenen oyuncu kararı:** Sağdaki bombaya düz bir kenar temizliğiyle gitmek yerine sol kilidin açacağı dolaşımı görmek. Tahmin %43,5; süre 89 sn. Zorluk için süreyi kısaltmadım.

### GPT059 — Bir kazıda iki fitil

- **Açılış:** İlk üç adımda en az iki kazandıran seçenek; ilk hamlede kaybettiren seçenek payı sınır içinde.
- **Düğüm:** Ortada beş adımlık tek seçenek dizisi ve toplam üç boğaz. Kilit eklemeden iki bombanın ortak kazı sırası bu baskıyı yaratır.
- **İlk bomba:** Parça 18, `(2,2)`, fitil 45; usta 42. çıkışta alır, payı 3. Tek başına kazısı 41 çıkış ve tamamlanan aramayla ölçüldü.
- **Kritik bomba:** Parça 10, `(1,1)`, fitil 51; usta 50. çıkışta alır, payı 1. Ortak G=1. Tek başına derinliği hakem bütçesinde 50 bulundu; bu arama bütçe sınırına ulaştığı için küresel en kısa yol sertifikası olarak sunmuyorum.
- **Duvar ve kilit:** `U1` üst çıkışı kapatır; kaldırılınca G 1→4. Kilit yok. İlk bombanın payı 3, izin verilen G+2 sınırının tam içinde; üçüncü/dördüncü hamlede alınabilen süs bomba yok.
- **Beklenen oyuncu kararı:** Daha uzun fitilli bombanın kazısının öteki bombayı da açtığını fark etmek; küçük bombayı kurtardıktan sonra rahatlayıp kritik kazıdan sapmamak. Patlama sınırları 45 ve 51/54 olduğundan yenilgi sona yakın. Tahmin %22,1; süre 124 sn.

## Hakemle ilgili açık notlar

Teslim edilen beş bölümde kapı ihlali yok. 51 ve 52'nin R04/R05 danışma notlarını silmedim. Aramada elenen, hedef tahminini tutturmasına rağmen süs duvarı veya süs kilidi nedeniyle kalan adaylar vardı; bunları teslim dosyasına almadım. Örneğin 59'un ikinci bombasına fitil 46 vermek hedef tahminine yaklaşsa da `K2_sus_bomba_18` ihlali doğurdu; teslimde fitil 45 kaldı.

49'un D1 duvarı ablasyonunda `G1=-999946` görülüyor. Bu, usta planlayıcının tamamlayamadığı bomba çıkışına 1.000.000 hamle atamasından doğan ceza değeridir; fiziksel bir “negatif pay” değildir. O duvarın K4 katkısını bu sayıdan çıkarmıyorum; aynı hakemin dar an ölçüsünün 20→4 azalması yeterli. Çıktıyı düzeltmeden aşağıda bıraktım. Supabın geometrik seçeneklere bağlı açılması da kilitli tahtaların ablasyonunu basit bir “duvar yoksa her şey aynen daha kolaydır” varsayımından ayırıyor.

## Değiştirilmemiş hakem çıktısı

Komut, kitin `model/` klasöründe:

```text
python hakem.py ../chatgpt_5.json --oyun 400
```

Standart çıktı, olduğu gibi:

```text
49 GPT049 veryhard: GECTI | usta payi 1 (hedef [0, 1]) | ortalama oyuncu 0.268 (hedef [0.2, 0.3]) | usta kazanir 0.026 | ihlal: yok
51 GPT051 combo: GECTI | usta payi 6 (hedef [3, 6]) | ortalama oyuncu 0.75 (hedef [0.711, 0.811]) | usta kazanir 0.997 | ihlal: yok | danisma R04: ortada bogaz yok; danisma R05: ortada bogaz yok
52 GPT052 normal: GECTI | usta payi 6 (hedef [3, 6]) | ortalama oyuncu 0.774 (hedef [0.71, 0.81]) | usta kazanir 1.0 | ihlal: yok | danisma R04: ortada bogaz yok; danisma R05: ortada bogaz yok
54 GPT054 hard: GECTI | usta payi 2 (hedef [1, 2]) | ortalama oyuncu 0.435 (hedef [0.35, 0.5]) | usta kazanir 0.367 | ihlal: yok
59 GPT059 veryhard: GECTI | usta payi 1 (hedef [0, 1]) | ortalama oyuncu 0.221 (hedef [0.2, 0.3]) | usta kazanir 0.034 | ihlal: yok
GECTI 5/5  -> hakem_rapor.json
```

`hakem_rapor.json` içeriği, olduğu gibi:

```json
[
 {
  "id": "GPT049",
  "lv": 49,
  "rol": "veryhard",
  "ihlal": {},
  "notlar": [],
  "G": 1,
  "G_hedef": [
   0,
   1
  ],
  "bomba_paylari": {
   "33": 1
  },
  "bomba_cikis_hamlesi": {
   "33": 53
  },
  "usta_kazanir": 0.026,
  "ortalama_oyuncu": 0.268,
  "hedef": [
   0.2,
   0.3
  ],
  "bantta": true,
  "sure_kaybi": 0.018,
  "bomba_kaybi": 0.89,
  "sn_parca": 2.29,
  "kilit": 1,
  "duvar": 2,
  "bomba": 1,
  "egri": {
   "ilk3_min": 4,
   "bogaz_sayisi": 2,
   "en_uzun_bogaz": 6,
   "cig_goreli": 0.47124809066515116
  },
  "ablasyon": {
   "kilit": {
    "35": {
     "etkili": true,
     "G0": 1,
     "G1": 4,
     "dar0": 20,
     "dar1": 5
    }
   },
   "duvar": {
    "D1": {
     "etkili": true,
     "G0": 1,
     "G1": -999946,
     "dar0": 20,
     "dar1": 4
    },
    "L4": {
     "etkili": true,
     "G0": 1,
     "G1": 10,
     "dar0": 20,
     "dar1": 13
    }
   }
  },
  "karar": "GECTI"
 },
 {
  "id": "GPT051",
  "lv": 51,
  "rol": "combo",
  "ihlal": {},
  "notlar": [
   "danisma R04: ortada bogaz yok",
   "danisma R05: ortada bogaz yok"
  ],
  "G": 6,
  "G_hedef": [
   3,
   6
  ],
  "bomba_paylari": {
   "29": 6
  },
  "bomba_cikis_hamlesi": {
   "29": 21
  },
  "usta_kazanir": 0.997,
  "ortalama_oyuncu": 0.75,
  "hedef": [
   0.711,
   0.811
  ],
  "bantta": true,
  "sure_kaybi": 0.0,
  "bomba_kaybi": 0.258,
  "sn_parca": 2.29,
  "kilit": 1,
  "duvar": 0,
  "bomba": 1,
  "egri": {
   "ilk3_min": 12,
   "bogaz_sayisi": 0,
   "en_uzun_bogaz": 0,
   "cig_goreli": 0.4898040848040848
  },
  "ablasyon": {
   "kilit": {
    "21": {
     "etkili": true,
     "G0": 6,
     "G1": 17,
     "dar0": 0,
     "dar1": 0
    }
   },
   "duvar": {}
  },
  "karar": "GECTI"
 },
 {
  "id": "GPT052",
  "lv": 52,
  "rol": "normal",
  "ihlal": {},
  "notlar": [
   "danisma R04: ortada bogaz yok",
   "danisma R05: ortada bogaz yok"
  ],
  "G": 6,
  "G_hedef": [
   3,
   6
  ],
  "bomba_paylari": {
   "24": 6
  },
  "bomba_cikis_hamlesi": {
   "24": 12
  },
  "usta_kazanir": 1.0,
  "ortalama_oyuncu": 0.774,
  "hedef": [
   0.71,
   0.81
  ],
  "bantta": true,
  "sure_kaybi": 0.01,
  "bomba_kaybi": 0.21,
  "sn_parca": 2.27,
  "kilit": 0,
  "duvar": 0,
  "bomba": 1,
  "egri": {
   "ilk3_min": 5,
   "bogaz_sayisi": 0,
   "en_uzun_bogaz": 0,
   "cig_goreli": 0.5336904761904762
  },
  "ablasyon": {
   "kilit": {},
   "duvar": {}
  },
  "karar": "GECTI"
 },
 {
  "id": "GPT054",
  "lv": 54,
  "rol": "hard",
  "ihlal": {},
  "notlar": [],
  "G": 2,
  "G_hedef": [
   1,
   2
  ],
  "bomba_paylari": {
   "26": 2
  },
  "bomba_cikis_hamlesi": {
   "26": 32
  },
  "usta_kazanir": 0.367,
  "ortalama_oyuncu": 0.435,
  "hedef": [
   0.35,
   0.5
  ],
  "bantta": true,
  "sure_kaybi": 0.013,
  "bomba_kaybi": 0.73,
  "sn_parca": 2.28,
  "kilit": 1,
  "duvar": 2,
  "bomba": 1,
  "egri": {
   "ilk3_min": 5,
   "bogaz_sayisi": 2,
   "en_uzun_bogaz": 9,
   "cig_goreli": 0.5784481721981722
  },
  "ablasyon": {
   "kilit": {
    "15": {
     "etkili": true,
     "G0": 2,
     "G1": 4,
     "dar0": 16,
     "dar1": 0
    }
   },
   "duvar": {
    "D5": {
     "etkili": true,
     "G0": 2,
     "G1": 2,
     "dar0": 16,
     "dar1": 15
    },
    "U3": {
     "etkili": true,
     "G0": 2,
     "G1": 0,
     "dar0": 16,
     "dar1": 15
    }
   }
  },
  "karar": "GECTI"
 },
 {
  "id": "GPT059",
  "lv": 59,
  "rol": "veryhard",
  "ihlal": {},
  "notlar": [],
  "G": 1,
  "G_hedef": [
   0,
   1
  ],
  "bomba_paylari": {
   "10": 1,
   "18": 3
  },
  "bomba_cikis_hamlesi": {
   "18": 42,
   "10": 50
  },
  "usta_kazanir": 0.034,
  "ortalama_oyuncu": 0.221,
  "hedef": [
   0.2,
   0.3
  ],
  "bantta": true,
  "sure_kaybi": 0.005,
  "bomba_kaybi": 0.935,
  "sn_parca": 2.3,
  "kilit": 0,
  "duvar": 1,
  "bomba": 2,
  "egri": {
   "ilk3_min": 2,
   "bogaz_sayisi": 3,
   "en_uzun_bogaz": 5,
   "cig_goreli": 0.4466280691626712
  },
  "ablasyon": {
   "kilit": {},
   "duvar": {
    "U1": {
     "etkili": true,
     "G0": 1,
     "G1": 4,
     "dar0": 3,
     "dar1": 3
    }
   }
  },
  "karar": "GECTI"
 }
]
```

Teslim edilen JSON SHA-256:

```text
87e13463f5a1a7ad6aac2ce373aec41698c12bf235875e1e4b98dea3defdf5ae
```
