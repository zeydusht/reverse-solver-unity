# PM_134 A: sanat işi (Codex sanat yönetmeni)

Sen bu işte sanat yönetmeni ve görsel üreticisin. Yerleşik görsel üretim aracını (image_gen) kullan.
CLAUDE.md'yi ve içindeki iş akışı kurallarını UYGULAMA (o başka bir ajan için). `codex` komutunu çağırma, ajan başlatma.
Yalnız `docs/art/pm134/sanat/` klasörüne yaz. Başka dosyaya dokunma. git komutu çalıştırma.

## Stil (hepsinde aynı)
- Referanslar `docs/art/pm134/ref/`: `jigo-tam-boy.png`, `jigo-yuz.png` (Jigo: turkuaz yapboz parçası, yüksük şapka, fırça, düğme kalkan),
  `jiggle-mavi.png`, `jiggle-pembe.png`, `jiggles-referans.png` (Jiggle'lar: yapboz parçası gövdeli, iri gözlü, parlak plastik/kil 3D görünüş),
  `kont.png` (Kont: kötü adam koleksiyoncu, bıyıklı), `sato.png` (Kont'un şatosu), `tab-*.png` (alt çubuk ikonlarının stili).
- Bu referansları stil referansı olarak ver. Aynı ışık: üstten yumuşak ışık, parlak plastik yüzey, yumuşak gölge, temiz kenar. Çocuksu ama kaliteli mobil oyun (2D çizilmiş 3D gibi).
- Başka oyunların karakterlerini, logolarını, ikonlarını kopyalama. Görsellerde YAZI OLMAYACAK.

## 1. Dokuz komik Jiggle avatarı → `sanat/avatar_01.png` … `avatar_09.png` (256×256) + `sanat/avatarlar_pano.png`
Her biri ayrı bir portre: kare-yuvarlak kırpmada yüz tam ortada, kafa ve omuz üstü kadrajı, tek renk yumuşak degrade arka plan (her avatarda farklı, açık tonlu).
64 px'te bile yüz ifadesi okunmalı: iri gözler, net ağız, sade arka plan, ince detay yok.
1. Fırçayla kendini boyamış (yüzünde renkli boya lekeleri, elinde fırça), mutlu.
2. Yüksük şapkalı (şapka gözlerin üstüne kaymış), sırıtan.
3. Düğme kalkanın arkasından gözleri görünen, utangaç.
4. Altın tablo çerçevesinden kafasını uzatan, şaşkın-neşeli.
5. Uyuyan (gözler kapalı, küçük "z" yok; uyku başlığı olabilir).
6. Şaşkın (gözler kocaman, ağız "o").
7. Güneş gözlüklü, havalı.
8. Taçlı, kendini beğenmiş.
9. Kont bıyıklı (sahte kıvrık bıyık takmış, tek kaşı kalkık), kurnaz.
Jiggle renkleri karışık olsun (turkuaz, pembe, mor, kırmızı, yeşil, sarı); Jiggle gövdesi yapboz parçası (çıkıntılı kenar görünsün).
Üretim: tek seferde 3×3 pano üretip Python/Pillow ile 9 kareye bölebilirsin ya da tek tek üret; sonuç 256×256 PNG, kenarda kırpık yüz yok.
`avatarlar_pano.png`: 9 avatarı 3×3 dizip altına sıra numarasını yaz (Pillow ile).

## 2. Takımlar "Yakında" resmi → `sanat/takimlar_yakinda.png` (1024×1536, dikey)
Jigo ortada önde, yanında 3–4 renkli Jiggle (kol kola, el sallayan, bayrak tutan) bir takım hâlinde, arkada Kont'un şatosu ve çayır (sato.png stili), gün ışığı.
Üstten %22 ve alttan %18'lik bant sade gökyüzü/çimen olsun (oyun oraya yazı koyacak); karakterler orta %60'ta.
Yazı yok, logo yok.

## 3. Takımlar sekme ikonu → `sanat/tab-teams.png` (168×148, saydam arka plan)
`tab-home.png`, `tab-collection.png`, `tab-jiggles.png`, `tab-trophy.png` ile aynı aileden: aynı boy, aynı ışık, aynı kalın lacivert kontur ve altın vurgu.
Konu: altın kenarlı bir arma kalkanı ya da flama, üstünde üç küçük Jiggle kafası yan yana (takım).
Saydamlık için düz #FF00FF arka planla üret, Pillow ile mor/pembe saçak bırakmadan saydama çevir; kenarları kontrol et.
Ayrıca `sanat/tab-teams-pano.png`: beş ikonu (home, collection, jiggles, trophy, teams) açık ve koyu zemin üstünde yan yana.

## Bitiş
`sanat/NOTLAR.md`: her dosya, boyutu, kullandığın istemler (kısa), 64 px'te okunurluk kontrolün (avatarları 64 px'e küçültüp bak), bilinen kusurlar. 10 satırı geçme.
