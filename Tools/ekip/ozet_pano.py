# PM_130: the critic takes at most 40 pictures, so each level's summary frames (<tur>/<lv>/ozet/k*.jpg, the ones the
# blind watcher saw) go on one sheet, labelled with their frame name and what the player did (KARELER.md).
#   python -I Tools/ekip/ozet_pano.py docs/qa/ekip/PM_130/tur1 <out folder> [levels, default all in <tur>]
import os, re, sys
from PIL import Image, ImageDraw, ImageFont

src, out = sys.argv[1], sys.argv[2]
levels = sys.argv[3].split(',') if len(sys.argv) > 3 else sorted((d for d in os.listdir(src) if d.isdigit()), key=int)
os.makedirs(out, exist_ok=True)
TW, TH, COLS, PAD, LABEL = 260, 563, 5, 8, 46
font = ImageFont.truetype('C:/Windows/Fonts/segoeui.ttf', 13)
bold = ImageFont.truetype('C:/Windows/Fonts/segoeuib.ttf', 20)

for lv in levels:
    oz = os.path.join(src, lv, 'ozet')
    if not os.path.isdir(oz): continue
    notes = {}
    kf = os.path.join(oz, 'KARELER.md')
    if os.path.exists(kf):
        for line in open(kf, encoding='utf-8'):
            m = re.match(r'- (k\d+\.jpg): \[(.*?)\] (.*)', line.strip())
            if m: notes[m.group(1)] = (m.group(2), m.group(3))
    frames = sorted(f for f in os.listdir(oz) if re.match(r'k\d+\.jpg$', f))
    rows = (len(frames) + COLS - 1) // COLS
    sheet = Image.new('RGB', (COLS * (TW + PAD) + PAD, 40 + rows * (TH + LABEL + PAD) + PAD), (24, 28, 36))
    d = ImageDraw.Draw(sheet)
    d.text((PAD, 8), f'{lv}. bölüm: kör izleyicinin gördüğü kareler', font=bold, fill=(255, 226, 122))
    for i, f in enumerate(frames):
        x, y = PAD + (i % COLS) * (TW + PAD), 40 + (i // COLS) * (TH + LABEL + PAD)
        sheet.paste(Image.open(os.path.join(oz, f)).convert('RGB').resize((TW, TH), Image.LANCZOS), (x, y))
        style, note = notes.get(f, ('', ''))
        d.text((x + 2, y + TH + 3), f'{f[:-4]} · {style}'[:44], font=font, fill=(200, 210, 230))
        d.text((x + 2, y + TH + 21), note[:44], font=font, fill=(170, 180, 200))
    sheet.save(os.path.join(out, f'{int(lv):02d}.jpg'), quality=82)
    print(f'[ozet] {lv}: {len(frames)} kare')
