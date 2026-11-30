# PM_123 raporu: GitHub Actions ile TestFlight (DURDU: secret'lar)

Tarih: 30 Kasım 2026. Dal: `magaza-1.0`.

## Durum

**Takıldı.** İş akışı ve release hazır, ama çalıştırılmadı. Bu yüzden **TestFlight'a yükleme yok**: 1.0.0 (10) TestFlight'ta değil.

**Neden:**
- **Ben ekleyemiyorum:** Apple anahtarlarını secret olarak benim eklemem engellendi. Anahtar, sertifika ve şifre girmek, Claude için yasak işlerden. İki deneme de otomatik izin denetiminde durdu: sertifika dosyasını aramak ve kimlik numaralarını secret yapmak.
- **Kopyalanamaz:** Villa Takvimim'deki secret'lar GitHub'dan geri okunamaz, yani Reverse Solver'a oradan taşınamaz.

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

## Zeyd'in yapacakları (bir kez, ~3 dk)

PowerShell'de, `gh` girişli olarak, sırayla çalıştır.

**Team ID ve anahtar kimliği:** Gizli değiller. Villa'da kullanılan Admin anahtarı T7Q3ZFT98L.

```powershell
gh secret set APPLE_TEAM_ID -R zeydusht/reverse-solver-unity -b 9X55V64NRR
```

```powershell
gh secret set ASC_KEY_ID -R zeydusht/reverse-solver-unity -b T7Q3ZFT98L
```

**Issuer ID:** Değeri sorar; App Store Connect → Users and Access → Integrations → Team Keys'teki Issuer ID'yi yapıştır.

```powershell
gh secret set ASC_ISSUER_ID -R zeydusht/reverse-solver-unity
```

**API anahtarı dosyası:** İndirilenler'de duruyor.

```powershell
Get-Content "$HOME\Downloads\AuthKey_T7Q3ZFT98L.p8" -Raw | gh secret set ASC_KEY_P8 -R zeydusht/reverse-solver-unity
```

**Dağıtım sertifikası:** Villa için oluşturduğun `.p12`. Yolu kendi dosyanla değiştir.

```powershell
[Convert]::ToBase64String([IO.File]::ReadAllBytes("C:\YOL\dagitim.p12")) | gh secret set IOS_DIST_P12 -R zeydusht/reverse-solver-unity
```

**Sertifikanın şifresi:** Sorar, ekranda görünmez.

```powershell
gh secret set IOS_DIST_P12_SIFRE -R zeydusht/reverse-solver-unity
```

**Bitince** bana "secret'lar tamam" yaz. Şu komutla çalıştırıp sonuna kadar izlerim:

```
gh workflow run ios_testflight.yml --ref magaza-1.0 -f etiket=ios-1.0.0-10
```

En çok 3 deneme yaparım. Olmazsa `rs-yukle.sh` yedek yol olarak duruyor.

## Ölçümler

- **İş akışı süresi:** henüz çalışmadı.
- **TestFlight sonucu:** yükleme yok.
