# PM_140 (from PM_133 §8): level 1 and the eight lessons, each step's frame (the tester's "düz" run) and under each row its
# event timeline: the results (a bar from start to end) and every new text (a tick with its gap after the result).
#   python -I Tools/ekip/dersler_pano140.py <tour> <out.png> [satir_klasoru|-]
import json, os, sys
from PIL import Image, ImageDraw, ImageFont

src, out = sys.argv[1], sys.argv[2]
rowdir = sys.argv[3] if len(sys.argv) > 3 and sys.argv[3] != '-' else None
ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
TB = os.path.join(ROOT, 'docs', 'qa', 'pm127', 'toonblast')
LESSONS = [(1, '1. bölüm (rehber)', '01_L1_balon_el.jpg'), (3, 'Kilit (3)', '06_L11_baloncuk_el.jpg'),
           (6, 'Makas (6)', '04_L10_cekic_sec_ok.jpg'), (7, 'Zincir (7)', '07_L11_baloncuk_sonra.jpg'),
           (11, 'Bomba (11)', '08_L13_eldiven_ok.jpg'), (13, 'Çekiç (13)', '05_L10_cekic_hedef_el.jpg'),
           (18, 'Saat (18)', '10_L21_sapka_devam.jpg'), (21, 'Duvar (21)', '11_L41_ordek_devam.jpg'),
           (25, 'Değnek (25)', '09_L17_ors_ok.jpg')]
TW, TH, PAD, LABEL, HEAD, LINE = 234, 506, 10, 34, 210, 96
font = ImageFont.truetype('C:/Windows/Fonts/segoeui.ttf', 17)
small = ImageFont.truetype('C:/Windows/Fonts/segoeui.ttf', 14)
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
        picks = [(n['k'], 'rehber') for n in run['notes'] if n['note'].startswith('Yeni bir şey')][:6]
    if run.get('practiceKey'): picks.append((run['practiceKey'], 'uygulama'))
    rows.append((lv, name, run, picks, tb))

cols = max(len(p) for _, _, _, p, _ in rows) + 1
RH = TH + LABEL + LINE + PAD
sheet = Image.new('RGB', (HEAD + cols * (TW + PAD) + PAD, len(rows) * RH + PAD), (24, 28, 36))
d = ImageDraw.Draw(sheet)
y = PAD
for lv, name, run, picks, tb in rows:
    d.text((PAD, y + 8), name, font=bold, fill=(255, 226, 122))
    d.text((PAD, y + 40), f"gösterme {run.get('showSec') or '–'} sn", font=font, fill=(220, 220, 220))
    d.text((PAD, y + 62), f"bölüm {run.get('levelSec', '–')} sn", font=font, fill=(220, 220, 220))
    d.text((PAD, y + 84), f"sonuç: {run['outcome']}", font=font, fill=(220, 220, 220))
    gaps = [t['gap'] for t in run.get('tempo', []) if t.get('gap') is not None and t['gap'] >= 0]
    crit = sum(1 for t in run.get('tempo', []) if t.get('crit'))
    d.text((PAD, y + 112), f"metin aralığı en az {min(gaps):.2f} sn" if gaps else "metin aralığı –", font=font, fill=(160, 230, 160) if not crit else (255, 120, 120))
    d.text((PAD, y + 134), f"tempo KRİTİK {crit}", font=font, fill=(160, 230, 160) if not crit else (255, 120, 120))
    x = HEAD
    for k, label in picks:
        im = Image.open(os.path.join(src, str(lv), 'duz', k)).convert('RGB').resize((TW, TH), Image.LANCZOS)
        sheet.paste(im, (x, y))
        d.text((x + 4, y + TH + 6), label[:26], font=font, fill=(200, 210, 230))
        x += TW + PAD
    xt = HEAD + (cols - 1) * (TW + PAD)
    p = os.path.join(TB, tb)
    if os.path.exists(p):
        im = Image.open(p).convert('RGB')
        k = min(TW / im.width, TH / im.height)
        im = im.resize((max(1, int(im.width * k)), max(1, int(im.height * k))), Image.LANCZOS)
        sheet.paste(im, (xt + (TW - im.width) // 2, y + (TH - im.height) // 2))
        d.rectangle([xt - 2, y - 2, xt + TW + 1, y + TH + 1], outline=(120, 200, 255), width=2)
        d.text((xt + 4, y + TH + 6), 'Toon Blast: ' + tb[3:-4][:16], font=font, fill=(120, 200, 255))
    # the timeline: the run's seconds across the row; results as orange bars, texts as ticks (green >= 1.0 s, red under)
    ty = y + TH + LABEL + 8
    x0, x1 = HEAD, HEAD + (cols - 1) * (TW + PAD) - PAD
    end = max([run.get('levelSec') or run.get('seconds') or 1] + [t['t'] for t in run.get('tempo', [])]) + .5
    sx = lambda t: x0 + (x1 - x0) * max(0, t) / end
    d.line([x0, ty + 40, x1, ty + 40], fill=(90, 100, 120), width=2)
    for s in range(0, int(end) + 1, 5):
        d.line([sx(s), ty + 36, sx(s), ty + 44], fill=(90, 100, 120), width=1)
        d.text((sx(s) - 6, ty + 46), str(s), font=small, fill=(130, 140, 160))
    for r in run.get('results', []):
        d.rectangle([sx(r[0]), ty + 30, max(sx(r[0]) + 2, sx(r[1])), ty + 40], fill=(255, 160, 60))
    last = -99
    for t in run.get('tempo', []):
        c = (255, 110, 110) if t.get('crit') else (140, 230, 140)
        X = sx(t['t'])
        d.line([X, ty + 6, X, ty + 40], fill=c, width=2)
        lab = t['key'].replace('lesson_', '')[:14] + ('' if t.get('gap') is None else f" {t['gap']:.1f}")
        yy = ty + (0 if X - last > 90 else 16)
        d.text((X + 3, yy), lab, font=small, fill=c)
        last = X if yy == ty else last
    d.text((PAD, ty + 30), 'turuncu: sonuç oynuyor', font=small, fill=(255, 160, 60))
    d.text((PAD, ty + 48), 'yeşil: yeni yazı (sn sonra)', font=small, fill=(140, 230, 140))
    if rowdir:
        os.makedirs(rowdir, exist_ok=True)
        sheet.crop((0, y - PAD // 2, sheet.width, y + RH - PAD // 2)).save(os.path.join(rowdir, f'{lv:02d}.jpg'), quality=88)
    y += RH
sheet.save(out, optimize=True)
print(f'[pano] {len(rows)} ders, {sum(len(r[3]) for r in rows)} kare -> {out} {sheet.size}')
