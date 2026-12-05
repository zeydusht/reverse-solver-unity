# PM_130 §3, §7: jigo.png, Jigo's six rules and a win without a balloon on one sheet (the frames from kazanma_kareler.js).
#   python -I Tools/ekip/jigo_pano.py docs/art/pm130
import os, sys
from PIL import Image, ImageDraw, ImageFont

root = sys.argv[1]
src = os.path.join(root, 'jigo')
cells = [('kural1.png', '1. İlk deneme oranı (gerçek veri; örnek)'), ('kural2.png', '2. Üst üste ilk denemede'),
         ('kural3.png', '3. Zor bölüm, hiç takılmadan'), ('kural4.png', '4. Uzun uğraş, pes etmedin'),
         ('kural5.png', '5. Hızlı bitirdin (gerçek veri; örnek)'), ('kural6.png', '6. Kilometre taşı'),
         ('balonsuz.png', 'Balon yok (kural tutmadı)')]
TW, TH, COLS, PAD, LABEL = 390, 844, 4, 12, 30
rows = (len(cells) + COLS - 1) // COLS
font = ImageFont.truetype('C:/Windows/Fonts/segoeuib.ttf', 17)
title = ImageFont.truetype('C:/Windows/Fonts/segoeuib.ttf', 24)
sheet = Image.new('RGB', (COLS * (TW + PAD) + PAD, 48 + rows * (TH + LABEL + PAD) + PAD), (24, 28, 36))
d = ImageDraw.Draw(sheet)
d.text((PAD, 10), 'Jigo: altı kural ve balonsuz kazanma (12. bölüm, &jigotest=1..6; balonsuz: 14. bölüm)', font=title, fill=(255, 226, 122))
for i, (f, label) in enumerate(cells):
    x, y = PAD + (i % COLS) * (TW + PAD), 48 + (i // COLS) * (TH + LABEL + PAD)
    d.text((x + 2, y + 3), label, font=font, fill=(220, 228, 240))
    sheet.paste(Image.open(os.path.join(src, f)).convert('RGB').resize((TW, TH), Image.LANCZOS), (x, y + LABEL))
out = os.path.join(root, 'jigo.png')
sheet.save(out, optimize=True)
print(f'[jigo] {len(cells)} kare -> {out}')
