# PM_130 tur 1: build 1'den sonra yapılanlar (build 2'ye girecek)

Tur 1 build 1 üzerinde oynandı. Aşağıdakiler tur 1'in bulgularıyla yapıldı; build 2'de yok olan hâlleri tur 2'de ölçülecek.

## Oyunda (build 2)
| Bulgu (kaynak) | Yapılan |
|---|---|
| "Ücretsiz" etiketi booster'ın 999 rozetini örtüyor (kör izleyici, 13 k01/k02/k12) | Ders booster'ı ücretsizken (`FreeUse`) rozet ve sayı gizlenir, yerini etiket alır (`BoosterBar54`). |
| Şerit tahta dışında "fark edilmesi zor", saray duvarında eriyor; üst sıradaki parçanın yolu tamamen tahta dışında (kör izleyici, 2) | Tahtanın dışındaki uç %40 daha opak (en çok %65) ve iki uzun kenarında şeridin 1 pt siyah %15 kenarı, ucu ile birlikte solarak (`PathStrip127`). |
| Makas dersi **kaldı**: kesilen bağ görünmüyor (kör izleyici, 6 k04) | Makasla kesilen çıkıntı, değnekteki gibi eriyerek gider: eski hâli altına döner ve söner, eklemde ışık şişip söner (`BoardView.MeltTabs`, her makas kullanımında). |
| Çekiçten sonra açılan yolların nabız şeritleri "çok soluk" (kör izleyici, 13 k05) | Güçlü şeritte (`Strong`) nabız %25–40 yerine %35–55 (ortalama %45, normal şeritle aynı). |
| Saat dersi: yavaş oyuncu (2,6 sn/hamle) uygulamaya 9 parça ve 20 sn ile giriyor, 5 kez "Tekrar dene" ile aynı başa dönüp süre doldu (testçi, 18 yavaş) | Süre 25 → 30 sn (dersin üst sınırı); "Ne zaman kullanılır" kutusu okunurken saat durur (yalnız oyuncunun kendi oyununda ve "Süre yeniden akıyor"da akar). `LessonCheck130`'a yavaş oyuncu kontrolü: donmada 3 hamle, kalanı × 2,6 sn ≤ süre − 2 sn okuma − 3 sn pay (25 sn'yi yakalardı). |

## Testçide (oyun değil)
| Bulgu | Yapılan |
|---|---|
| Kilit (3) ve değnek (25) derslerinde testçi takılıyordu: "serbest" adımı açıklama sanıyordu; değnekte elin bölgesi yerine ilk bölgeye dokunuyordu | "serbest" adımında oyuncu kendi parçasını oynar; değnekte önce el. |
| Paralel koşuda 50–250 sn "donmalar" (sayfa değil): bir koşunun GIF kodlaması (eşzamanlı alt süreç) Node'u durdurup öbür koşunun parmağını hareket ortasında basılı tuttu, saati bitirdi | GIF kodlama artık eşzamansız; tabloya "en uzun hareket sn" sütunu (tur 1 yeniden koşuda en çok 2,4 sn). |
| "Parçayı itiyorum" kareleri öbür koşunun hareketleriyle çekiliyordu (ortak değişken) | Her sayfanın kendi kancası; kör izleyici setinde ancak hemen ardından gelen bırakma notu olan "itiyorum" karesi kalır. |
| "Erken geçen" 0,63 sn'lik adımları sayıyordu (testçinin kendi geç saati) | Oyunun kendi kapı değeriyle: iki dokunuş da kapı açılmadan geldiyse ve adım geçtiyse erken. |
| Ekran görüntüsü zaman aşımında kare yokken not yazılıyordu (özet kopyası çöktü) | Not "kare yok" olarak işaretlenir, özete girmez. |

## Ders kontrolü (EditMode: 935 test, 933 geçti, 2 atlandı, 0 kaldı)
`docs/art/pm130/ders_kontrol.txt`; saat satırı yeni kontrolle: "süre 30 sn, 12 parça; yavaş oyuncu donmadan sonra 23,4 sn ister, 28 sn var".
