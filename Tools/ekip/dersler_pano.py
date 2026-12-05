# PM_130: one sheet of every lesson's steps and its practice's first frame, from the new player's tester (the
# straight-push run): docs/art/pm130/dersler.png.
#   python -I Tools/ekip/dersler_pano.py docs/qa/ekip/PM_130/tur1 docs/art/pm130/dersler.png
import json, os, sys
from PIL import Image, ImageDraw, ImageFont

src, out = sys.argv[1], sys.argv[2]
LESSONS = [(1, '1. bölüm (rehber)'), (3, 'Kilit (3)'), (7, 'Zincir (7)'), (11, 'Bomba (11)'), (21, 'Duvar (21)'),
           (6, 'Makas (6)'), (13, 'Çekiç (13)'), (18, 'Saat (18)'), (25, 'Değnek (25)')]
TW, TH, PAD, LABEL, HEAD = 234, 506, 10, 34, 210
font = ImageFont.truetype('C:/Windows/Fonts/segoeui.ttf', 17)
bold = ImageFont.truetype('C:/Windows/Fonts/segoeuib.ttf', 21)

rows = []
for lv, name in LESSONS:
    f = os.path.join(src, str(lv), 'duz', 'run.json')
    if not os.path.exists(f): continue
    run = json.load(open(f, encoding='utf-8'))
    picks, seen = [], set()
    for n in run['notes']:
        if n.get('step') and n['note'].startswith('Yeni bir şey') and n['step'] not in seen:
            seen.add(n['step']); picks.append((n['k'], n['step']))
    if lv == 1:
        picks = [(n['k'], 'rehber') for n in run['notes'] if n['note'].startswith('Yeni bir şey')][:4]
    if run.get('practiceKey'): picks.append((run['practiceKey'], 'uygulama'))
    rows.append((lv, name, run, picks))

cols = max(len(p) for _, _, _, p in rows)
sheet = Image.new('RGB', (HEAD + cols * (TW + PAD) + PAD, len(rows) * (TH + LABEL + PAD) + PAD), (24, 28, 36))
d = ImageDraw.Draw(sheet)
y = PAD
for lv, name, run, picks in rows:
    d.text((PAD, y + 8), name, font=bold, fill=(255, 226, 122))
    d.text((PAD, y + 40), f"gösterme {run.get('showSec', '–')} sn", font=font, fill=(220, 220, 220))
    d.text((PAD, y + 62), f"bölüm {run.get('levelSec', '–')} sn", font=font, fill=(220, 220, 220))
    d.text((PAD, y + 84), f"sonuç: {run['outcome']}", font=font, fill=(220, 220, 220))
    x = HEAD
    for k, label in picks:
        im = Image.open(os.path.join(src, str(lv), 'duz', k)).convert('RGB').resize((TW, TH), Image.LANCZOS)
        sheet.paste(im, (x, y))
        d.text((x + 4, y + TH + 6), label[:26], font=font, fill=(200, 210, 230))
        x += TW + PAD
    y += TH + LABEL + PAD
sheet.save(out, optimize=True)
print(f'[pano] {len(rows)} ders, {sum(len(p) for *_, p in rows)} kare -> {out} {sheet.size}')
