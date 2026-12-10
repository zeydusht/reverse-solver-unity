# PM_139 §2: the chained levels' first frames (Tools/ekip/zincir_pano139.js) in one PNG, the level's number under each.
#   py -I Tools/ekip/zincir_pano139.py <kare klasoru> <out.png> [baslik]
import json, os, sys
from PIL import Image, ImageDraw, ImageFont
src, out = sys.argv[1], sys.argv[2]
title = sys.argv[3] if len(sys.argv) > 3 else ''
items = [d for d in json.load(open(os.path.join(src, 'kareler.json'), encoding='utf-8')) if d.get('file')]
T, cols, pad, lab = 300, 8, 10, 30
try:
    font = ImageFont.truetype('C:/Windows/Fonts/segoeuib.ttf', 22); big = ImageFont.truetype('C:/Windows/Fonts/segoeuib.ttf', 26)
except Exception:
    font = big = ImageFont.load_default()
rows = (len(items) + cols - 1) // cols
head = 44 if title else 0
img = Image.new('RGB', (pad + cols * (T + pad), head + pad + rows * (T + lab + pad)), (24, 26, 34))
dr = ImageDraw.Draw(img)
if title: dr.text((pad, 8), title, fill=(240, 240, 240), font=big)
for k, d in enumerate(items):
    path = os.path.join(src, os.path.basename(d['file']))
    im = Image.open(path).convert('RGB')
    s = T / max(im.width, im.height)
    im = im.resize((max(1, int(im.width * s)), max(1, int(im.height * s))), Image.LANCZOS)
    x = pad + (k % cols) * (T + pad); y = head + pad + (k // cols) * (T + lab + pad)
    img.paste(im, (x + (T - im.width) // 2, y + (T - im.height) // 2))
    dr.text((x + T // 2 - 30, y + T + 2), f"Bölüm {d['lv']}", fill=(255, 214, 120), font=font)
img.save(out, optimize=True)
print(out, img.size, len(items))
