# PM_142 §1: six screens side by side at iPhone size (390 x 844): the menu, Collection, Jiggles, Achievements, a level,
# the win screen. Columns: the web as Zeyd saw it (p140), oyna/ (the app's path on the web) and iOS 15 (Zeyd's iPhone
# screenshots, when there are any: <ios>/0_ev.png, 1_koleksiyon.png, 2_jiggles.png, 3_basarilar.png, bolum.png,
# kazanma.png; any image type). The web columns come from Tools/ekip/yeni_oyuncu.js --akis --menu runs:
# <run>/menu/*.jpg and <run>/1/duz/k*.jpg (the level's first frame and its "Bölüm bitti" frame).
# usage: py -I Tools/ekip/ios_web_pano.py --p140 <run> --oyna <run> [--ios <folder>] --out docs/art/pm142/ios_web_karsilastirma.png
import argparse, glob, os, re, sys
from PIL import Image, ImageDraw, ImageFont

ap = argparse.ArgumentParser()
ap.add_argument('--p140'); ap.add_argument('--oyna'); ap.add_argument('--ios'); ap.add_argument('--out', required=True)
ap.add_argument('--w', type=int, default=300)
a = ap.parse_args()

ROWS = [('0_ev', 'Menü (ev)'), ('1_koleksiyon', 'Koleksiyon'), ('2_jiggles', 'Jiggles'), ('3_basarilar', 'Başarılar'),
        ('bolum', 'Bölüm 1 (içi)'), ('kazanma', 'Kazanma')]

def level_frame(run, which):
    d = os.path.join(run, '1', 'duz')
    md = os.path.join(d, 'KARELER.md')
    if not os.path.exists(md): return None
    notes = re.findall(r'- (k\d+\.jpg) \([\d.]+ sn\): (.*)', open(md, encoding='utf-8').read())
    if not notes: return None
    if which == 'bolum': pick = next((k for k, n in notes if 'Bölüm açıldı' in n), notes[0][0])
    else: pick = next((k for k, n in reversed(notes) if 'Bölüm bitti' in n), None)
    return os.path.join(d, pick) if pick else None

def find(col, key):
    if not col: return None
    if key in ('bolum', 'kazanma'):
        if os.path.isdir(os.path.join(col, '1')): return level_frame(col, key)
    for base in (os.path.join(col, 'menu'), col):
        for f in sorted(glob.glob(os.path.join(base, key + '.*'))): return f
    return None

cols = [('Web p140 (Zeyd\'in gördüğü)', a.p140), ('Web /oyna/ (yeni, iOS yolu)', a.oyna), ('iOS 15 (TestFlight)', a.ios)]
W = a.w; H = int(W * 844 / 390); pad = 14; head = 46; side = 120
def font(size):
    for f in ('C:/Windows/Fonts/segoeuib.ttf', 'C:/Windows/Fonts/arialbd.ttf'):
        if os.path.exists(f): return ImageFont.truetype(f, size)
    return ImageFont.load_default()
F, f2 = font(17), font(14)
img = Image.new('RGB', (side + len(cols) * (W + pad) + pad, head + len(ROWS) * (H + pad) + pad), (24, 26, 32))
d = ImageDraw.Draw(img)
for c, (title, _) in enumerate(cols): d.text((side + pad + c * (W + pad), 14), title, fill=(240, 236, 220), font=F)
missing = []
for r, (key, label) in enumerate(ROWS):
    y = head + r * (H + pad)
    d.text((10, y + H // 2 - 10), label, fill=(240, 236, 220), font=f2)
    for c, (title, col) in enumerate(cols):
        x = side + pad + c * (W + pad)
        f = find(col, key)
        if f and os.path.exists(f):
            im = Image.open(f).convert('RGB'); im = im.resize((W, int(im.height * W / im.width)))
            img.paste(im.crop((0, 0, W, min(H, im.height))), (x, y))
        else:
            d.rectangle([x, y, x + W, y + H], outline=(90, 90, 100), width=2)
            d.text((x + 16, y + H // 2 - 20), 'kare yok' if col else 'kare yok\n(iPhone gerekir)', fill=(150, 150, 160), font=f2)
            missing.append(f'{title} / {label}')
os.makedirs(os.path.dirname(os.path.abspath(a.out)), exist_ok=True)
img.save(a.out)
print(f'[pano] {a.out} {img.size[0]}x{img.size[1]}, eksik {len(missing)}' + (': ' + '; '.join(missing[:8]) if missing else ''))
