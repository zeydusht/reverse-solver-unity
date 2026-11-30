#!/bin/bash
# Reverse Solver 1.0.0 (10) -> App Store Connect. Tek komut:   bash ~/Downloads/rs-yukle.sh
# Bir adimda durursa duzeltip o adimdan devam:                 bash ~/Downloads/rs-yukle.sh 5
# PM_121. 0.5.1 ve 0.6.0 (7) yuklemelerinin dersleri (docs/MAC_YUKLEME.md): Windows zip'indeki izinler ve eski
# _CodeSignature, "TEKIN"deki I harfi (49cc87 -> c4b0), dogrulanmamis imzayla yukleme yok. 1.0.0'da yeni: Google
# Mobile Ads pod'lari (pod install, sonra .xcworkspace).

APPLE_ID="zeydtekin12@gmail.com"
TEAM_ID="9X55V64NRR"
BUNDLE_ID="com.zeydtekin.reversesolver"
VERSION="1.0.0"; BUILD="11"
MIN_XCODE=26                      # Apple: 28 Nisan 2026'dan beri yuklemeler Xcode 26 + iOS 26 SDK ile
ZIP="$HOME/Downloads/ReverseSolver-iOS-$VERSION-$BUILD.zip"
PROFILE="$HOME/Downloads/RS_AppStore.mobileprovision"   # istege bagli; yoksa Xcode'un sectigi profil kullanilir
WORK="$HOME/rs-$VERSION"          # zip buraya acilir
PROJ="$WORK/iOS"                  # Xcode projesi
OUT="$WORK/out"                   # arsiv, ipa, gunlukler
IPA="$OUT/ReverseSolver-$VERSION.ipa"
TOTAL=8

FROM=1
case "$1" in
  --from) FROM="${2:-1}" ;;
  [1-8]) FROM="$1" ;;
  "") ;;
  *) echo "Kullanim: bash rs-yukle.sh [adim 1-8]"; exit 1 ;;
esac

step() { echo; echo "==== ADIM $1/$TOTAL: $2 ===="; }
ok()   { echo "Tamam: $1"; }
fail() { echo; echo "!!!! DURDU (ADIM $1): $2"; echo "Duzeltince bu adimdan devam:  bash ~/Downloads/rs-yukle.sh $1"; exit 1; }
want() { [ "$FROM" -le "$1" ]; }
app_dir() { ls -d "$OUT/ipa/Payload/"*.app 2>/dev/null | head -1; }
keychain_note() { echo "Not: Anahtar Zinciri (Keychain) parola sorarsa Mac'in giris parolasini yaz ve 'Always Allow' (Her Zaman Izin Ver) de. Birkac kez sorabilir."; }

# ------------------------------------------------------------ 0: Xcode
echo "Reverse Solver $VERSION ($BUILD) yukleme betigi. Adim $FROM'dan basliyor."
command -v xcodebuild >/dev/null 2>&1 || { echo "!!!! Xcode bulunamadi. App Store'dan Xcode'u kur, bir kez ac, sonra tekrar calistir."; exit 1; }
XV=$(xcodebuild -version 2>/dev/null | awk '/^Xcode/{print $2}')
XMAJOR=${XV%%.*}
if [ -z "$XMAJOR" ] || [ "$XMAJOR" -lt "$MIN_XCODE" ] 2>/dev/null; then
  echo "!!!! Bu Mac'teki Xcode $XV. App Store en az Xcode $MIN_XCODE istiyor; bu surumle yuklenen build reddedilir."
  echo "     App Store'dan Xcode'u guncelle (ya da Xcode $MIN_XCODE+ olan bir Mac kullan), sonra tekrar calistir."
  exit 1
fi
echo "Xcode $XV: App Store'un istedigi en dusuk surum ($MIN_XCODE) karsilaniyor."

# ------------------------------------------------------------ 1
if want 1; then
  step 1 "Zip aciliyor"
  [ -f "$ZIP" ] || fail 1 "Zip yok. ReverseSolver-iOS-$VERSION-$BUILD.zip dosyasini Indirilenler (Downloads) klasorune koy. (Safari zip'i kendisi actiysa klasoru degil zip'i indir.)"
  rm -rf "$WORK" && mkdir -p "$WORK" || fail 1 "$WORK klasoru olusturulamadi."
  ditto -x -k "$ZIP" "$WORK" 2>/dev/null || unzip -q "$ZIP" -d "$WORK" || fail 1 "Zip acilamadi (yarim inmis olabilir, tekrar indir)."
  [ -d "$PROJ/Unity-iPhone.xcodeproj" ] || fail 1 "Zip'in icinde iOS/Unity-iPhone.xcodeproj yok."
  [ -f "$PROJ/Podfile" ] || fail 1 "Zip'in icinde iOS/Podfile yok (Google Mobile Ads icin gerekli). Zeyd'e haber ver."
  cd "$PROJ" || fail 1 "$PROJ acilamadi."
  xattr -cr . 2>/dev/null                                    # karantina isareti (internetten indi)
  find . -name "*.sh" -exec chmod +x {} \; 2>/dev/null       # calistirma izinleri (zip'te var, yine de)
  find . -name "usymtool*" -exec chmod +x {} \; 2>/dev/null
  find . -path "*.framework/_CodeSignature" -prune -exec rm -rf {} \; 2>/dev/null   # Windows'tan kalan eski imza
  ok "$PROJ"
fi

# ------------------------------------------------------------ 2
if want 2; then
  step 2 "Google Mobile Ads indiriliyor (pod install)"
  cd "$PROJ" || fail 2 "$PROJ yok. Bastan calistir: bash ~/Downloads/rs-yukle.sh"
  if ! command -v pod >/dev/null 2>&1; then
    if command -v brew >/dev/null 2>&1; then
      echo "CocoaPods yok, Homebrew ile kuruluyor (birkac dakika)..."
      brew install cocoapods > "$WORK/brew.log" 2>&1 || { tail -n 15 "$WORK/brew.log"; fail 2 "CocoaPods kurulamadi. Gunluk: $WORK/brew.log"; }
    else
      fail 2 "CocoaPods yok. Terminal'de bunu calistir:  sudo gem install cocoapods   (Mac giris parolasi sorulur). Sonra:  bash ~/Downloads/rs-yukle.sh 2"
    fi
  fi
  pod install --repo-update > "$WORK/pod.log" 2>&1 || { tail -n 20 "$WORK/pod.log"; fail 2 "pod install basarisiz. Internet var mi? Gunluk: $WORK/pod.log"; }
  [ -d "$PROJ/Unity-iPhone.xcworkspace" ] || fail 2 "Unity-iPhone.xcworkspace olusmadi. Gunluk: $WORK/pod.log"
  ok "$(grep -c '^  - Google-Mobile-Ads-SDK' Podfile.lock 2>/dev/null) Google pod'u kuruldu; bundan sonra hep .xcworkspace kullanilir."
fi

# ------------------------------------------------------------ 3
if want 3; then
  step 3 "Arsiv aliniyor (xcodebuild archive, 5-20 dakika)"
  cd "$PROJ" || fail 3 "$PROJ yok. Bastan calistir."
  [ -d Unity-iPhone.xcworkspace ] || fail 3 ".xcworkspace yok; once adim 2."
  keychain_note
  rm -rf "$OUT/RS.xcarchive"; mkdir -p "$OUT"
  xcodebuild archive -workspace Unity-iPhone.xcworkspace -scheme Unity-iPhone -configuration Release \
    -destination "generic/platform=iOS" -archivePath "$OUT/RS.xcarchive" -allowProvisioningUpdates \
    DEVELOPMENT_TEAM="$TEAM_ID" CODE_SIGN_STYLE=Automatic > "$OUT/archive.log" 2>&1
  [ -d "$OUT/RS.xcarchive/Products/Applications" ] || { grep -E "error:|BUILD FAILED" "$OUT/archive.log" | tail -n 15; fail 3 "Arsiv alinamadi. Xcode > Settings > Accounts'ta $APPLE_ID ekli mi? Tam gunluk: $OUT/archive.log"; }
  ok "$OUT/RS.xcarchive"
fi

# ------------------------------------------------------------ 4
if want 4; then
  step 4 "Disa aktariliyor (App Store Connect icin .ipa)"
  [ -d "$OUT/RS.xcarchive" ] || fail 4 "Arsiv yok; once adim 3."
  cat > "$OUT/ExportOptions.plist" <<PLIST
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE plist PUBLIC "-//Apple//DTD PLIST 1.0//EN" "http://www.apple.com/DTDs/PropertyList-1.0.dtd">
<plist version="1.0"><dict>
  <key>method</key><string>app-store-connect</string>
  <key>teamID</key><string>$TEAM_ID</string>
  <key>signingStyle</key><string>automatic</string>
  <key>uploadSymbols</key><false/>
  <key>destination</key><string>export</string>
</dict></plist>
PLIST
  rm -rf "$OUT/export" "$OUT/ipa"
  xcodebuild -exportArchive -archivePath "$OUT/RS.xcarchive" -exportPath "$OUT/export" \
    -exportOptionsPlist "$OUT/ExportOptions.plist" -allowProvisioningUpdates > "$OUT/export.log" 2>&1
  E=$(ls "$OUT/export/"*.ipa 2>/dev/null | head -1)
  [ -n "$E" ] || { grep -E "error" "$OUT/export.log" | tail -n 15; fail 4 "Disa aktarma basarisiz. Tam gunluk: $OUT/export.log"; }
  mkdir -p "$OUT/ipa" && unzip -q "$E" -d "$OUT/ipa" || fail 4 ".ipa acilamadi."
  APP="$(app_dir)"; [ -n "$APP" ] || fail 4 ".ipa'nin icinde .app yok."
  V=$(/usr/libexec/PlistBuddy -c "Print :CFBundleShortVersionString" "$APP/Info.plist"); B=$(/usr/libexec/PlistBuddy -c "Print :CFBundleVersion" "$APP/Info.plist")
  [ "$V" = "$VERSION" ] && [ "$B" = "$BUILD" ] || fail 4 "Surum $V ($B) cikti, $VERSION ($BUILD) bekleniyordu. Yanlis zip olabilir."
  ok "$E ($V ($B))"
fi

# ------------------------------------------------------------ 5  ("TEKIN"deki I)
if want 5; then
  step 5 "'TEKIN' adindaki I harfi kontrol ediliyor ve gerekirse duzeltiliyor"
  APP="$(app_dir)"; [ -n "$APP" ] || fail 5 ".app yok; once adim 4."
  # imza kimligi: profildeki (Indirilenler'deki RS_AppStore ya da uygulamanin kendi profili) Apple Distribution
  # sertifikalarindan bu Mac'te anahtari olan
  P="$PROFILE"; [ -f "$P" ] || P="$APP/embedded.mobileprovision"
  security cms -D -i "$P" > "$OUT/profile.plist" 2>/dev/null || fail 5 "Profil okunamadi: $P"
  /usr/libexec/PlistBuddy -x -c "Print :Entitlements" "$OUT/profile.plist" > "$OUT/entitlements.plist" || fail 5 "Profilden entitlements alinamadi."
  IDS=$(security find-identity -v -p codesigning | grep "Apple Distribution" | awk '{print $2}')
  SIGN=""
  for N in 0 1 2 3 4 5 6 7 8 9; do
    D=$(plutil -extract DeveloperCertificates.$N raw -o - "$OUT/profile.plist" 2>/dev/null) || break
    S=$(echo "$D" | base64 -D | shasum | awk '{print toupper($1)}')
    for h in $IDS; do [ "$h" = "$S" ] && SIGN="$h"; done
    [ -n "$SIGN" ] && break
  done
  [ -n "$SIGN" ] || { security find-identity -v -p codesigning; fail 5 "Profildeki Apple Distribution sertifikasinin anahtari bu Mac'te yok. developer.apple.com > Profiles > RS_AppStore'u bu Mac'in sertifikasiyla yenileyip Indirilenler'e indir."; }
  echo "$SIGN" > "$OUT/sign_id.txt"
  REQ=$(codesign -d -r- "$APP" 2>&1 | sed -n 's/^designated => //p')
  if ! printf '%s' "$REQ" | grep -qi '49cc87' && ! printf '%s' "$REQ" | LC_ALL=C grep -q $'I\xcc\x87'; then
    ok "Imza gereksiniminde ayrik I yok, duzeltme gerekmedi."
  else
    keychain_note
    fix() {   # $1 = framework ya da app, $2 = ek codesign secenekleri
      local req
      req=$(codesign -d -r- "$1" 2>&1 | sed -n 's/^designated => //p')
      [ -n "$req" ] || return 1
      # I + birlesik nokta -> tek parca I. codesign adi hex metin yazar (0.5.1: TEK...49cc87...N); ham bayt yedek.
      req=$(printf '%s' "$req" | sed 's/49cc87/c4b0/g; s/49CC87/C4B0/g' | perl -pe 's/\x49\xcc\x87/\xc4\xb0/g')
      codesign -f -s "$SIGN" $2 --requirements "=designated => $req" "$1"
    }
    for fw in "$APP/Frameworks/"*.framework "$APP/Frameworks/"*.dylib; do     # once Frameworks
      [ -e "$fw" ] || continue
      fix "$fw" "--preserve-metadata=identifier,flags" || fail 5 "Gereksinim duzeltilemedi: $fw"
    done
    [ -f "$PROFILE" ] && cp "$PROFILE" "$APP/embedded.mobileprovision"
    fix "$APP" "--entitlements $OUT/entitlements.plist" || fail 5 "Uygulamanin gereksinimi duzeltilemedi."   # sonra .app
    ok "I harfi duzeltildi (Frameworks, sonra .app)."
  fi
fi

# ------------------------------------------------------------ 6
if want 6; then
  step 6 "Imza dogrulaniyor (codesign --verify --deep --strict) ve .ipa paketleniyor"
  APP="$(app_dir)"; [ -n "$APP" ] || fail 6 ".app yok; adim 4'ten tekrar."
  codesign --verify --deep --strict --verbose=2 "$APP" > "$OUT/verify.log" 2>&1
  grep -q "satisfies its Designated Requirement" "$OUT/verify.log" || { cat "$OUT/verify.log"; fail 5 "Imza dogrulanmadi. Yukleme YAPILMADI. Adim 5'ten tekrar dene."; }
  rm -f "$IPA"
  (cd "$OUT/ipa" && zip -qry "$IPA" Payload) || fail 6 ".ipa olusturulamadi."
  ok "imza gecerli; $IPA"
fi

ask_pass() {
  [ -n "$PASS" ] && return 0
  echo "Apple ID: $APPLE_ID"
  echo "Uygulamaya ozel parola: appleid.apple.com > Sign-In and Security > App-Specific Passwords > '+' (ad: Transporter)."
  printf "Parolayi yapistir (ekranda gorunmez) ve Enter'a bas: "
  read -rs PASS; echo
  [ -n "$PASS" ] || fail "$1" "Parola bos."
}

# ------------------------------------------------------------ 7
if want 7; then
  step 7 "Apple on kontrolu (xcrun altool --validate-app)"
  [ -f "$IPA" ] || fail 6 ".ipa yok; adim 6."
  ask_pass 7
  xcrun altool --validate-app -f "$IPA" -t ios -u "$APPLE_ID" -p "$PASS" > "$OUT/validate.log" 2>&1
  if grep -qi "No errors validating\|VALIDATION SUCCEEDED\|Validation Successful" "$OUT/validate.log"; then
    ok "Apple .ipa'yi kabul etti."
  else
    tail -n 20 "$OUT/validate.log"; unset PASS
    fail 7 "Apple on kontrolu gecmedi. Gunluk: $OUT/validate.log (parola yanlissa yeni parola al)."
  fi
fi

# ------------------------------------------------------------ 8
if want 8; then
  step 8 "App Store Connect'e yukleniyor (xcrun altool --upload-app)"
  [ -f "$IPA" ] || fail 6 ".ipa yok; adim 6."
  ask_pass 8
  xcrun altool --upload-app -f "$IPA" -t ios -u "$APPLE_ID" -p "$PASS" 2>&1 | tee "$OUT/upload.log"
  unset PASS
  if grep -qi "No errors uploading\|UPLOAD SUCCEEDED" "$OUT/upload.log"; then
    echo; echo "==== BITTI: Reverse Solver $VERSION ($BUILD) yuklendi. 10-30 dakika icinde App Store Connect > TestFlight'ta gorunur. ===="
    echo "Simdi: appleid.apple.com'da 'Transporter' parolasini sil. Mac baskasininsa Xcode > Settings > Accounts'tan hesabi '-' ile kaldir."
  else
    fail 8 "Yukleme basarisiz. Gunluk: $OUT/upload.log"
  fi
fi
