"""Zips Builds/iOS (the Xcode project from IosBuild.Build) for the Mac, with the upload script beside it.
Run: python Tools/zip_ios.py 1.0.0 [11]  ->  Builds/ReverseSolver-iOS-1.0.0[-11].zip  (iOS/..., rs-yukle.sh, MAC_ADIMLAR_<v>.txt)
PM_124: with the build number the zip is named ReverseSolver-iOS-<version>-<build>.zip (the release asset of ios-<version>-<build>).

Unix mode bits (create_system 3), so macOS (ditto, Archive Utility, unzip) keeps the scripts, the IL2CPP tools and
every Mach-O executable runnable: .sh/.command/.dylib, usymtool*, extensionless files under Il2CppOutputProject, and
any file that starts with a Mach-O magic. Old _CodeSignature folders are left out. The script goes in with LF endings
and also next to the zip as Builds/rs-yukle.sh (PM_121: the two files to take to the Mac)."""
import os, stat, sys, time, zipfile

version = sys.argv[1]
build = sys.argv[2] if len(sys.argv) > 2 else None
src = 'Builds/iOS'
out = f'Builds/ReverseSolver-iOS-{version}' + (f'-{build}' if build else '') + '.zip'
MACHO = {b'\xcf\xfa\xed\xfe', b'\xce\xfa\xed\xfe', b'\xca\xfe\xba\xbe', b'\xfe\xed\xfa\xcf', b'\xbe\xba\xfe\xca'}
if not os.path.isfile(os.path.join(src, 'Unity-iPhone.xcodeproj', 'project.pbxproj')):
    sys.exit('Builds/iOS/Unity-iPhone.xcodeproj yok: önce IosBuild.Build')
if not os.path.isfile(os.path.join(src, 'Podfile')):
    sys.exit('Builds/iOS/Podfile yok: Google Mobile Ads pod listesi üretilmemiş')


def executable(rel, data):
    name = rel.rsplit('/', 1)[-1].lower()
    ext = os.path.splitext(name)[1]
    return (ext in ('.sh', '.dylib', '.command') or name.startswith('usymtool')
            or ('Il2CppOutputProject/' in rel and ext == '') or data[:4] in MACHO)


def add(z, arc, data, exe, mtime):
    info = zipfile.ZipInfo(arc, time.localtime(mtime)[:6])
    info.compress_type = zipfile.ZIP_DEFLATED
    info.create_system = 3
    info.external_attr = (stat.S_IFREG | (0o755 if exe else 0o644)) << 16
    z.writestr(info, data)


script = open('Tools/ios/rs-yukle.sh', 'rb').read().replace(b'\r\n', b'\n')
steps = open(f'Tools/ios/MAC_ADIMLAR_{version}.txt', 'rb').read().replace(b'\r\n', b'\n')
n = ex = 0
with zipfile.ZipFile(out, 'w', zipfile.ZIP_DEFLATED, compresslevel=6) as z:
    for root, dirs, files in os.walk(src):
        dirs[:] = [d for d in dirs if d != '_CodeSignature']
        for f in sorted(files):
            p = os.path.join(root, f)
            rel = os.path.relpath(p, src).replace(os.sep, '/')
            with open(p, 'rb') as fh: data = fh.read()
            e = executable(rel, data)
            add(z, 'iOS/' + rel, data, e, os.stat(p).st_mtime)
            n += 1; ex += e
    add(z, 'rs-yukle.sh', script, True, time.time())
    add(z, f'MAC_ADIMLAR_{version}.txt', steps, False, time.time())
with open('Builds/rs-yukle.sh', 'wb') as fh: fh.write(script)
with open(f'Builds/MAC_ADIMLAR_{version}.txt', 'wb') as fh: fh.write(steps)
print(f'[zip] {out}: {n} dosya, {ex} çalıştırılabilir, {os.path.getsize(out) / 1e6:.0f} MB; Builds/rs-yukle.sh (LF)')
