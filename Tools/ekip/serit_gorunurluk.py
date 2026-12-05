# PM_130 §1: how much the path strip lifts the painting under it. The strip is white at alpha a over the board's
# painting (centre-cropped to the board, as LevelImages.Crop does); on a cell of mean display brightness L the step is
# a * (1 - L). Every cell lies on some piece's path, so the worst cell is the brightest one; the average is over all.
# The rule: the worst cell >= 12 % at 35 %; where it is not, the strip goes to 45 % with a 1 pt black 15 % edge (the
# edge's own step on a light cell is 0.15 * L', L' the cell under the white).
#   python -I Tools/ekip/serit_gorunurluk.py [levels, default 2,3,6,7,8,11,13,15,18,21,25] > docs/art/pm130/serit_gorunurluk.md
import json, sys, os, io
sys.stdout = io.TextIOWrapper(sys.stdout.buffer, encoding="utf-8")
from PIL import Image

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), '..', '..'))
levels = [int(x) for x in (sys.argv[1] if len(sys.argv) > 1 else '2,3,6,7,8,11,13,15,18,21,25').split(',')]
data = json.load(open(os.path.join(ROOT, 'Assets/_Game/Levels/sl100.json'), encoding='utf-8'))['levels']
LESSON = {3: 'kilit', 6: 'makas', 7: 'zincir', 11: 'bomba', 13: 'çekiç', 18: 'saat', 21: 'duvar', 25: 'değnek'}


def cells(level):
    w, h = level['w'], level['h']
    img = level.get('image') or 'painting-%02d' % level['lv']
    im = Image.open(os.path.join(ROOT, 'Assets/Art/Paintings_v2', img + '.jpg')).convert('RGB')
    tw, th = im.size
    ta, a = tw / th, w / h
    if ta > a:
        cw = th * a; box = ((tw - cw) / 2, 0, (tw + cw) / 2, th)
    else:
        ch = tw / a; box = (0, (th - ch) / 2, tw, (th + ch) / 2)
    im = im.crop(tuple(int(round(v)) for v in box)).resize((w * 32, h * 32), Image.BILINEAR)
    px = im.load()
    out = []
    for cy in range(h):
        for cx in range(w):
            s = 0.0
            for y in range(cy * 32, cy * 32 + 32):
                for x in range(cx * 32, cx * 32 + 32):
                    r, g, b = px[x, y]
                    s += (0.2126 * r + 0.7152 * g + 0.0722 * b) / 255
            out.append(s / 1024)
    return img, out


rows, fails = [], []
for n in levels:
    lv = data[n - 1]
    img, ls = cells(lv)
    worst_l = max(ls)
    d35 = [0.35 * (1 - l) for l in ls]
    d45 = [0.45 * (1 - l) for l in ls]
    edge = 0.15 * (worst_l + 0.45 * (1 - worst_l))
    ok = min(d35) >= 0.12
    if not ok: fails.append(n)
    rows.append(f"| {n} | {LESSON.get(n, '')} | {img} | {lv['w']}×{lv['h']} | {worst_l:.2f} | %{100 * min(d35):.1f} | %{100 * sum(d35) / len(d35):.1f} | %{100 * min(d45):.1f} | %{100 * sum(d45) / len(d45):.1f} | %{100 * edge:.1f} | {'tutuyor' if ok else 'TUTMUYOR'} |")

print('# Şerit görünürlüğü (PM_130 §1)\n')
print('Şerit, tahtadaki resmin üstüne beyaz α saydamlıkla çizilir; ortalama parlaklığı L olan bir hücrede şeridin getirdiği parlaklık farkı α·(1−L). '
      'Her hücre bir parçanın yolunda olduğundan en kötü hücre tahtanın en açık hücresidir. Ölçüt: en kötü hücrede ≥ %12.\n')
print('| Bölüm | Ders | Resim | Tahta | En açık hücre L | %35: en kötü | %35: ortalama | %45: en kötü | %45: ortalama | Siyah %15 kenarın farkı (en açık hücrede) | %35 ile |')
print('|---|---|---|---|---|---|---|---|---|---|---|')
print('\n'.join(rows))
print()
if fails:
    print(f"**Sonuç:** {len(fails)}/{len(levels)} bölümde (" + ', '.join(map(str, fails)) + ") en kötü hücre %35 ile %12'nin altında. "
          "PM'in kuralıyla şerit %45 opaklık + 1 pt siyah %15 kenarla çizilir (`PathStrip127.Strong`, her bölümde). "
          "%45'te de %12'yi tutmayan çok açık hücrelerde şeridi kenar çizgisi ayırır.")
else:
    print('**Sonuç:** bütün bölümlerde %35 yetiyor; şerit %35, kenarsız kalır.')
