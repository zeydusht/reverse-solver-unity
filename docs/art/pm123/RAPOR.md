# PM_123 raporu: GitHub Actions ile TestFlight

Tarih: 30 Kasım 2026. Dal: `magaza-1.0`.

## Sonuç: 1.0.0 (10) TestFlight'a yüklendi

- **Koşu:** [46479793251](https://github.com/zeydusht/reverse-solver-unity/actions/runs/46479793251), Zeyd 6 secret'ı ekledikten sonra ilk denemede başarılı. **Toplam 11,5 dk** (18:01–18:13 UTC).
  - Arşiv 5 dk 50 sn, dışa aktarma 24 sn, Apple doğrulaması 1 dk 56 sn, yükleme 52 sn.
- **Bulut Mac'i:** Xcode 26.6 (en az 26: tamam).
- **İ harfi:** Kendi dağıtım sertifikamızla (`.p12`) imza kuralı doğru çıktı ("satisfies its Designated Requirement"), düzeltme gerekmedi. Villa'da da aynı olmuştu.
- **Apple doğrulaması:** `VERIFY SUCCEEDED with no errors, 1 warning`. Uyarı metni günlükte boş. Villa'da aynı uyarı 90725'ti: Nisan 2027'den sonra iOS 27 SDK gerekecek.
- **Yükleme:** `UPLOAD SUCCEEDED with no errors, 1 warning`, Delivery UUID `f5645115-ed5f-4257-9924-8679336e6775`.
  - Apple işliyor; 10–30 dk içinde App Store Connect → TestFlight'ta 1.0.0 (10) görünür.
  - Build numarası 10 kabul edildi, çakışma yok.
- **Dokunulmayanlar:** App Store Connect'te başka hiçbir şeye dokunulmadı (inceleme, metin, fiyat yok).

## Önceki durum (ilk koşudan önce)

İş akışı ve release hazırdı; secret'lar eksikti. Apple anahtarını, sertifikayı ve şifreyi Claude giremiyor; Villa'nın secret'ları da GitHub'dan okunamıyor. Zeyd 6 secret'ı ekledi.

## Hazır olanlar

- **Release** `ios-1.0.0-10` (ön sürüm): `ReverseSolver-iOS-1.0.0.zip`, 348 MB. https://github.com/zeydusht/reverse-solver-unity/releases/tag/ios-1.0.0-10
  - Yüklemeden önce zip tarandı. Anahtar, parola, `.p8`, `.p12` ya da profil yok. İçinde yalnız AdMob kimlikleri ve Supabase anon anahtarı var; ikisi de gizli değil.
- **İş akışı** `.github/workflows/ios_testflight.yml`:
  - **Dallar:** `magaza-1.0`'da; `main`'de de bir kopyası var, çünkü GitHub elle tetiklenen iş akışını yalnız varsayılan dalda görüyor. `main`'e oyun kodu gitmedi. GitHub iş akışını tanıdı: "iOS TestFlight (Reverse Solver)", 0 koşu.
  - **Adımlar:**
    1. secret kontrolü;
    2. Xcode (en son kararlı sürüm, en az 26);
    3. zip'i release'ten indir ve aç;
    4. `pod install`;
    5. sertifika (.p12) ve API anahtarı geçici anahtar zincirine;
    6. `.xcworkspace` arşivi;
    7. `.ipa` dışa aktarma;
    8. İ harfi kontrolü ve düzeltmesi (Villa'nın `imza-duzelt.sh`'i, `Tools/ios/ci/`);
    9. `codesign --verify`;
    10. `altool --validate-app`;
    11. `altool --upload-app`;
    12. temizlik.
  - Her adım Türkçe bir satır yazıyor; hata adımın sonunda görünüyor.
  - İsteğe bağlı `build_no` girdisi: Apple 10'u reddederse 11 verilir.
- **Villa'dan alınan ders:** Yalnız API anahtarıyla imzalayınca Apple bulutta imzalıyor ve "İ" harfi imzayı bozuyor. Bunu düzeltmek için kendi "Apple Distribution" sertifikamız (`.p12`) gerekiyor. Bu yüzden iş akışı PM'in saydığı 4 secret'a ek olarak `.p12` ve şifresini de istiyor.

## Sonraki build'ler

1. Unity'de yeni iOS build'i ve zip: `IosBuild.Build`, sonra `python Tools/zip_ios.py <sürüm>`. Build numarası `IosBuild.BuildNumber`'dan gelir.
2. Release: `gh release create ios-<sürüm>-<build> Builds/ReverseSolver-iOS-<sürüm>.zip --prerelease`.
3. Çalıştır: `gh workflow run ios_testflight.yml --ref magaza-1.0 -f etiket=ios-<sürüm>-<build>`. Apple bir numarayı reddederse `-f build_no=<yeni>` ekle.

`rs-yukle.sh` yedek yol olarak duruyor.
