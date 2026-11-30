"""PM_124: the App Store provisioning profile for the cloud build (GitHub Actions), from App Store Connect's API.

The archive is signed by hand with the Apple Distribution certificate from the secrets (IOS_DIST_P12): an automatic
(development) signature made a new development certificate on every fresh runner until the account's limit was
reached. A manual signature needs the app's App Store profile that holds that certificate: this finds it (Xcode made
one in build 10's export) or, if there is none, makes one with that certificate. It writes the profile where Xcode
looks for it and prints its UUID and name (GITHUB_ENV: PROFILE_UUID, PROFILE_NAME).

Reads ASC_KEY_ID, ASC_ISSUER_ID, the key from ~/private_keys/AuthKey_<id>.p8, BUNDLE_ID and CERT_SERIAL (the
distribution certificate's serial, hex). Never prints the key or the profile's contents.
usage: python3 Tools/ios/ci/asc_profile.py"""
import base64, json, os, sys, time, urllib.error, urllib.request
import jwt   # PyJWT with cryptography (ES256)

API = 'https://api.appstoreconnect.apple.com/v1'
kid, iss, bundle = os.environ['ASC_KEY_ID'], os.environ['ASC_ISSUER_ID'], os.environ['BUNDLE_ID']
serial = int(os.environ['CERT_SERIAL'], 16)
key = open(os.path.expanduser(f'~/private_keys/AuthKey_{kid}.p8')).read()
token = jwt.encode({'iss': iss, 'iat': int(time.time()), 'exp': int(time.time()) + 1100, 'aud': 'appstoreconnect-v1'},
                   key, algorithm='ES256', headers={'kid': kid, 'typ': 'JWT'})


def call(path, body=None):
    req = urllib.request.Request(API + path, data=json.dumps(body).encode() if body else None,
                                 headers={'Authorization': 'Bearer ' + token, 'Content-Type': 'application/json'},
                                 method='POST' if body else 'GET')
    try:
        with urllib.request.urlopen(req, timeout=60) as r:
            return json.load(r)
    except urllib.error.HTTPError as e:
        detail = e.read().decode(errors='replace')[:600]
        sys.exit(f'::error::App Store Connect API {e.code} ({path.split("?")[0]}): {detail}')


bids = [b for b in call(f'/bundleIds?filter[identifier]={bundle}&limit=20')['data'] if b['attributes']['identifier'] == bundle]
if not bids: sys.exit(f'::error::{bundle} App Store Connect\'te kayıtlı değil.')
bid = bids[0]['id']

certs = call('/certificates?limit=200')['data']
mine = [c for c in certs if c['attributes'].get('serialNumber') and int(c['attributes']['serialNumber'], 16) == serial]
if not mine: sys.exit('::error::Secret\'taki dağıtım sertifikası bu hesapta yok (seri numarası eşleşmedi).')
cid = mine[0]['id']
print(f'Dağıtım sertifikası hesapta: {mine[0]["attributes"].get("certificateType")} {mine[0]["attributes"].get("name", "")}')

profile = None
res = call('/profiles?filter[profileType]=IOS_APP_STORE&filter[profileState]=ACTIVE&include=bundleId,certificates&limit=200')
for p in res['data']:
    rel = p.get('relationships', {})
    if (rel.get('bundleId', {}).get('data') or {}).get('id') != bid: continue
    if not any(c['id'] == cid for c in rel.get('certificates', {}).get('data') or []): continue
    profile = p
    break
if profile is None:
    print('Uygun App Store profili yok, bu sertifikayla bir tane oluşturuluyor.')
    profile = call('/profiles', {'data': {'type': 'profiles',
        'attributes': {'name': f'Reverse Solver App Store CI {time.strftime("%Y%m%d%H%M")}', 'profileType': 'IOS_APP_STORE'},
        'relationships': {'bundleId': {'data': {'type': 'bundleIds', 'id': bid}},
                          'certificates': {'data': [{'type': 'certificates', 'id': cid}]}}}})['data']
a = profile['attributes']
folder = os.path.expanduser('~/Library/MobileDevice/Provisioning Profiles')
os.makedirs(folder, exist_ok=True)
with open(os.path.join(folder, a['uuid'] + '.mobileprovision'), 'wb') as f:
    f.write(base64.b64decode(a['profileContent']))
with open(os.environ.get('GITHUB_ENV', os.devnull), 'a') as f:
    f.write(f'PROFILE_UUID={a["uuid"]}\nPROFILE_NAME={a["name"]}\n')
print(f'App Store profili: {a["name"]} ({a["uuid"]}), {a.get("expirationDate", "")[:10]} tarihine kadar.')
