# PM_132 §8: PM_131's sheet with, at each row's start, the same level's first frame in magaza/ and opened with no lesson
# (&ders=0, this build), then every lesson step and the practice's first frame, the Toon Blast frame at the end.
#   python -I Tools/ekip/dersler_pano132.py <tour> <out.png> <satir_klasoru|-> <magaza_kareleri> <dersdisi_kareleri>
#   (the two frame folders: the tester's short runs, <lv>/duz/k01.jpg)
#   (satir_klasoru: each lesson's row also as its own jpg, for the critic: 01.jpg, 03.jpg ...)
import json, os, sys
from PIL import Image, ImageDraw, ImageFont

src, out = sys.argv[1], sys.argv[2]
rowdir = sys.argv[3] if len(sys.argv) > 3 and sys.argv[3] != '-' else None
REFS = [('magaza/', sys.argv[4] if len(sys.argv) > 4 else None), ('ders dışı (ders=0)', sys.argv[5] if len(sys.argv) > 5 else None)]
ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
TB = os.path.join(ROOT, 'docs', 'qa', 'pm127', 'toonblast')
LESSONS = [(1, '1. bölüm (rehber)', '01_L1_balon_el.jpg'), (3, 'Kilit (3)', '02_L1_hamle_ok.jpg'),
           (7, 'Zincir (7)', '06_L11_baloncuk_el.jpg'), (11, 'Bomba (11)', '07_L11_baloncuk_sonra.jpg'),
           (21, 'Duvar (21)', '08_L13_eldiven_ok.jpg'), (6, 'Makas (6)', '04_L10_cekic_sec_ok.jpg'),
           (13, 'Çekiç (13)', '05_L10_cekic_hedef_el.jpg'), (18, 'Saat (18)', '10_L21_sapka_devam.jpg'),
           (25, 'Değnek (25)', '09_L17_ors_ok.jpg')]
TW, TH, PAD, LABEL, HEAD = 234, 506, 10, 34, 210
font = ImageFont.truetype('C:/Windows/Fonts/segoeui.ttf', 17)
bold = ImageFont.truetype('C:/Windows/Fonts/segoeuib.ttf', 21)

rows = []
for lv, name, tb in LESSONS:
    f = os.path.join(src, str(lv), 'duz', 'run.json')
    if not os.path.exists(f): continue
    run = json.load(open(f, encoding='utf-8'))
    picks, seen = [], set()
    for n in run['notes']:
        if n.get('noShot'): continue
        if n.get('step') and n['note'].startswith('Yeni bir şey') and n['step'] not in seen:
            seen.add(n['step']); picks.append((n['k'], n['step']))
    if lv == 1:
        picks = [(n['k'], 'rehber') for n in run['notes'] if n['note'].startswith('Yeni bir şey')][:5]
    if run.get('practiceKey'): picks.append((run['practiceKey'], 'uygulama'))
    refs = [(os.path.join(d, str(lv), 'duz', 'k01.jpg'), lab) for lab, d in REFS if d]
    picks = [(p, lab) for p, lab in refs if os.path.exists(p)] + picks
    rows.append((lv, name, run, picks, tb))

cols = max(len(p) for _, _, _, p, _ in rows) + 1
sheet = Image.new('RGB', (HEAD + cols * (TW + PAD) + PAD, len(rows) * (TH + LABEL + PAD) + PAD), (24, 28, 36))
d = ImageDraw.Draw(sheet)
y = PAD
for lv, name, run, picks, tb in rows:
    d.text((PAD, y + 8), name, font=bold, fill=(255, 226, 122))
    d.text((PAD, y + 40), f"gösterme {run.get('showSec', '–')} sn", font=font, fill=(220, 220, 220))
    d.text((PAD, y + 62), f"bölüm {run.get('levelSec', '–')} sn", font=font, fill=(220, 220, 220))
    d.text((PAD, y + 84), f"sonuç: {run['outcome']}", font=font, fill=(220, 220, 220))
    x = HEAD
    for k, label in picks:
        ref = os.path.isabs(k) or os.sep in k or '/' in k
        im = Image.open(k if ref else os.path.join(src, str(lv), 'duz', k)).convert('RGB').resize((TW, TH), Image.LANCZOS)
        sheet.paste(im, (x, y))
        if ref: d.rectangle([x - 2, y - 2, x + TW + 1, y + TH + 1], outline=(255, 170, 90), width=2)
        d.text((x + 4, y + TH + 6), label[:26], font=font, fill=(255, 190, 120) if ref else (200, 210, 230))
        x += TW + PAD
    # the Toon Blast frame, at the row's end (fitted, letterboxed)
    x = HEAD + (cols - 1) * (TW + PAD)
    p = os.path.join(TB, tb)
    if os.path.exists(p):
        im = Image.open(p).convert('RGB')
        k = min(TW / im.width, TH / im.height)
        im = im.resize((max(1, int(im.width * k)), max(1, int(im.height * k))), Image.LANCZOS)
        sheet.paste(im, (x + (TW - im.width) // 2, y + (TH - im.height) // 2))
        d.rectangle([x - 2, y - 2, x + TW + 1, y + TH + 1], outline=(120, 200, 255), width=2)
        d.text((x + 4, y + TH + 6), 'Toon Blast: ' + tb[3:-4][:16], font=font, fill=(120, 200, 255))
    if rowdir:
        os.makedirs(rowdir, exist_ok=True)
        sheet.crop((0, y - PAD // 2, sheet.width, y + TH + LABEL + PAD // 2)).save(os.path.join(rowdir, f'{lv:02d}.jpg'), quality=88)
    y += TH + LABEL + PAD
sheet.save(out, optimize=True)
print(f'[pano] {len(rows)} ders, {sum(len(r[3]) for r in rows)} kare -> {out} {sheet.size}')
