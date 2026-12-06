# PM_134 A: secenekler.png = per row: Maze Out reference | A | B.
# usage: python docs/art/pm134/maket/pano.py
from pathlib import Path
from PIL import Image, ImageDraw, ImageFont

HERE = Path(__file__).resolve().parent
ROOT = HERE.parents[3]
REF = ROOT / "docs/referans/mazeout"
FONT = str(ROOT / "Assets/_Game/Presentation/Resources/Fonts/Baloo2-ExtraBold.ttf")
OUT = HERE.parent / "secenekler.png"

ROWS = [
    ("Ana ekran · düzen 1: koridor + tablo, yanda Jigo", "05_ana_ekran.jpg", "ana1"),
    ("Ana ekran · düzen 2: Jigo sahnesi (Jigo + iki Jiggle ortada)", "05_ana_ekran.jpg", "ana2"),
    ("UI kiti: panel (isim penceresi), düğmeler, hap, avatar, sekme, anahtar, çubuk, kart", "10_isim_sorma.jpg", "kit"),
    ("İsim penceresi, klavye açık (10. bölümden sonra ya da profil ilk açılınca)", "11_profil_istatistik.jpg", "isim"),
    ("Profil: avatar ızgarası, isim, 3 istatistik, Kaydet", "12_avatar_secimi.jpg", "profil"),
    ("Başarılar: solda BUGÜNKÜ ekran (önce); A ve B sonra: tek kart, gruplu, içerik aynı (ödül yok)", "@once_basarilar.png", "basarilar"),
    ("Takımlar: Yakında!", "08_takimlar_yakinda.jpg", "takimlar"),
    ("Ayarlar: üç büyük kare (açık/kapalı), dil, gizlilik, destek", "13_ayarlar.jpg", "ayarlar"),
]
CW, CH = 330, 714          # cell (390x844 at 0.846)
GAP, PAD, LAB = 18, 24, 44
COLS = ["Referans: Maze Out", "A · Müze (bizim renkler)", "B · Aydınlık (parlak, az renk)"]


def fit(path):
    im = Image.open(path).convert("RGB")
    s = min(CW / im.width, CH / im.height)
    im = im.resize((round(im.width * s), round(im.height * s)), Image.LANCZOS)
    cell = Image.new("RGB", (CW, CH), (24, 28, 36))
    cell.paste(im, ((CW - im.width) // 2, (CH - im.height) // 2))
    return cell


def main():
    f_head = ImageFont.truetype(FONT, 30)
    f_col = ImageFont.truetype(FONT, 22)
    f_row = ImageFont.truetype(FONT, 21)
    W = PAD * 2 + CW * 3 + GAP * 2
    top = 112
    H = top + len(ROWS) * (LAB + CH + GAP) + PAD
    sheet = Image.new("RGB", (W, H), (14, 18, 26))
    d = ImageDraw.Draw(sheet)
    d.text((PAD, 16), "PM_134 · Menü ve UI kiti: A mı B mi?", font=f_head, fill=(255, 255, 255))
    for i, c in enumerate(COLS):
        x = PAD + i * (CW + GAP)
        col = (170, 180, 190) if i == 0 else ((255, 214, 102) if i == 1 else (110, 230, 235))
        d.text((x, 66), c, font=f_col, fill=col)
    y = top
    for title, ref, key in ROWS:
        d.text((PAD, y + 8), title, font=f_row, fill=(235, 238, 242))
        y += LAB
        cells = [HERE / ref[1:] if ref.startswith("@") else REF / ref, HERE / f"A_{key}.png", HERE / f"B_{key}.png"]
        for i, p in enumerate(cells):
            x = PAD + i * (CW + GAP)
            sheet.paste(fit(p), (x, y))
            d.rectangle([x - 1, y - 1, x + CW, y + CH], outline=(70, 78, 92), width=1)
        y += CH + GAP
    sheet.save(OUT, optimize=True)
    print(OUT.name, sheet.size, round(OUT.stat().st_size / 1e6, 2), "MB")


if __name__ == "__main__":
    main()
