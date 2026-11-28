"""docs/model/RS_Gen2_41_100.xlsx: gen2 adaylari, elestirmen sonucu ve Zeyd'in deneme notlari icin bos sutun."""
import re
import pandas as pd
from openpyxl import Workbook
from openpyxl.styles import Font, PatternFill, Alignment
from openpyxl.worksheet.datavalidation import DataValidation
from openpyxl.utils import get_column_letter

H1 = Font(name='Arial', size=14, bold=True)
B = Font(name='Arial', size=10, bold=True)
TXT = Font(name='Arial', size=10)
GRAY = Font(name='Arial', size=9, italic=True, color='666666')
BLUE = Font(name='Arial', size=10, color='0000FF')
HEAD = PatternFill('solid', fgColor='DDE4EE')
YEL = PatternFill('solid', fgColor='FFF2CC')


def let(expr, names):
    out = expr
    for n in sorted(names, key=len, reverse=True):
        out = re.sub(r'(?<![A-Za-z0-9_.$!])' + n + r'(?![A-Za-z0-9_(])', '_xlpm.' + n, out)
    return out.replace('LET(', '_xlfn.LET(', 1)


T = pd.read_csv('out/gen2/gen2_tablo.csv')
A = T[T.aday == 'ana'].reset_index(drop=True)
E = pd.read_csv('out/gen2/elestirmen.csv')
EG = E[E.set == 'gen2'].set_index('lv')
EO = E[E.set == 'eski'].set_index('lv')
ROL = {'combo': 'kombo', 'normal': 'normal', 'hard': 'zor', 'veryhard': 'cok zor', 'breather': 'nefes'}
SALON = ['Kilitli Salon', 'Mühürlü Salon', 'Bomba Atölyesi', 'Saat Kulesi', 'Aynalı Galeri', "Kont'un Kasası"]

wb = Workbook()
ws = wb.active; ws.title = 'Bolumler'
cols = [('Slot', 'slot'), ('Kimlik', 'id'), ('Salon', 'salon'), ('Rol', None), ('Taban tahta', 'taban'), ('Parca', 'parca'),
        ('Hedef alt', 'hedef_alt'), ('Hedef ust', 'hedef_ust'), ('Tahmin', 'tahmin'), ('Aralik alt (%80)', 'alt80'),
        ('Aralik ust (%80)', 'ust80'), ('Bantta mi', None), ('Eski tahmin', 'eski_tahmin'), ('Bomba', 'bomba'), ('Kilit', 'kilit'),
        ('Duvar', 'duvar'), ('Sure (sn)', 'sure'), ('Eski bomba', 'eski_bomba'), ('Eski kilit', 'eski_kilit'),
        ('Eski duvar', 'eski_duvar'), ('Eski sure', 'eski_sure'), ('Elestirmen (gen2)', None), ('Kalan kurallar', None),
        ('Elestirmen (eski)', None), ('Zeyd: his', None), ('Zeyd: not', None)]
for j, (h, _) in enumerate(cols, 1):
    c = ws.cell(row=1, column=j, value=h); c.font = B; c.fill = HEAD; c.alignment = Alignment(wrap_text=True, vertical='top')
for i, r in A.iterrows():
    row = i + 2
    for j, (h, k) in enumerate(cols, 1):
        if k:
            v = r[k]
            ws.cell(row=row, column=j, value=(None if pd.isna(v) else (v.item() if hasattr(v, 'item') else v))).font = TXT
    ws.cell(row=row, column=4, value=ROL.get(r.rol, r.rol)).font = TXT
    ws.cell(row=row, column=12, value=f'=IF(AND(I{row}>=G{row},I{row}<=H{row}),"bantta",IF(I{row}<G{row},"zor","kolay"))').font = TXT
    g = EG.loc[r.slot] if r.slot in EG.index else None
    o = EO.loc[r.slot] if r.slot in EO.index else None
    ws.cell(row=row, column=22, value=g.karar if g is not None else None).font = TXT
    ws.cell(row=row, column=23, value=(g.kalan if g is not None and isinstance(g.kalan, str) else '')).font = TXT
    ws.cell(row=row, column=24, value=o.karar if o is not None else None).font = TXT
    for j in (25, 26):
        ws.cell(row=row, column=j).fill = YEL
    for j in (7, 8, 9, 10, 11, 13):
        ws.cell(row=row, column=j).number_format = '0%'
n = len(A) + 1
dv = DataValidation(type='list', formula1='"keyifli,sikici,sinir bozucu,kolay,cok zor"', allow_blank=True)
ws.add_data_validation(dv); dv.add(f'Y2:Y{n}')
for j, w in enumerate([6, 9, 16, 9, 11, 7, 8, 8, 8, 9, 9, 9, 9, 7, 6, 6, 8, 8, 8, 8, 8, 11, 30, 11, 13, 30], 1):
    ws.column_dimensions[get_column_letter(j)].width = w
ws.freeze_panes = 'C2'
ws.cell(row=n + 2, column=1, value='Sari sutunlar Zeyd icin: oynadigin bolume his (listeden) ve kisa not yaz. Ornek: 64 | keyifli | "son bombayi 1 hamleyle kurtardim".').font = GRAY
ws.cell(row=n + 3, column=1, value='Tahmin: model v3.1 botlari, bolumun kendi slotunda, ayri tohumlu 400 oyun + kalibrasyon. Aralik: modelin bolum hatasi (tau 0,75) ile %80. Kaynak: out/gen2/gen2_tablo.csv').font = GRAY

w2 = wb.create_sheet('Ozet')
w2['A1'] = 'gen2: 41-100 yeni tasarim (28 Kasim 2026)'; w2['A1'].font = H1
w2['A2'] = 'Her salon 10 bolum. Bantta = tahmin hedef bandinin icinde. Elestirmen = psikoloji ajaninin kurallari (ELESTIRMEN.md), KALDI yoksa GECTI.'; w2['A2'].font = GRAY
hd = ['Salon', 'Bolumler', 'Bantta (gen2)', 'Bantta orani', 'Ort. tahmin (gen2)', 'Ort. eski tahmin', 'Elestirmen GECTI (gen2)', 'Elestirmen GECTI (eski)', 'Zeyd: keyifli']
for j, h in enumerate(hd, 1):
    c = w2.cell(row=4, column=j, value=h); c.font = B; c.fill = HEAD; c.alignment = Alignment(wrap_text=True)
for g in range(6):
    r = 5 + g
    w2.cell(row=r, column=1, value=SALON[g]).font = TXT
    w2.cell(row=r, column=2, value=f'{41 + 10 * g}-{50 + 10 * g}').font = TXT
    w2.cell(row=r, column=3, value=f'=COUNTIFS(Bolumler!$C$2:$C${n},A{r},Bolumler!$L$2:$L${n},"bantta")').font = TXT
    w2.cell(row=r, column=4, value=f'=C{r}/COUNTIFS(Bolumler!$C$2:$C${n},A{r})').number_format = '0%'
    w2.cell(row=r, column=5, value=f'=AVERAGEIFS(Bolumler!$I$2:$I${n},Bolumler!$C$2:$C${n},A{r})').number_format = '0%'
    w2.cell(row=r, column=6, value=f'=AVERAGEIFS(Bolumler!$M$2:$M${n},Bolumler!$C$2:$C${n},A{r})').number_format = '0%'
    w2.cell(row=r, column=7, value=f'=COUNTIFS(Bolumler!$C$2:$C${n},A{r},Bolumler!$V$2:$V${n},"GEÇTİ")').font = TXT
    w2.cell(row=r, column=8, value=f'=COUNTIFS(Bolumler!$C$2:$C${n},A{r},Bolumler!$X$2:$X${n},"GEÇTİ")').font = TXT
    w2.cell(row=r, column=9, value=f'=COUNTIFS(Bolumler!$C$2:$C${n},A{r},Bolumler!$Y$2:$Y${n},"keyifli")').font = TXT
r = 11
w2.cell(row=r, column=1, value='Toplam').font = B
for j, col in ((3, 'C'), (7, 'G'), (8, 'H'), (9, 'I')):
    w2.cell(row=r, column=j, value=f'=SUM({col}5:{col}10)').font = B
w2.cell(row=r, column=4, value=f'=C{r}/COUNTA(Bolumler!$A$2:$A${n})').number_format = '0%'
w2['A13'] = 'Bantta orani, tek hucre LET (Excel 365; LibreOffice hesaplamaz):'; w2['A13'].font = GRAY
w2['E13'] = let(f'=LET(b,COUNTIFS(Bolumler!$L$2:$L${n},"bantta"),t,COUNTA(Bolumler!$A$2:$A${n}),b/t)', ['b', 't'])
w2['E13'].number_format = '0%'
w2['F13'] = 'kontrol (D11 ile ayni olmali)'; w2['F13'].font = GRAY
for j, w in enumerate([18, 10, 12, 12, 14, 14, 16, 16, 12], 1):
    w2.column_dimensions[get_column_letter(j)].width = w

w3 = wb.create_sheet('Kurallar')
w3['A1'] = 'Elestirmen kurallari: kac bolum KALDI (dusuk iyi)'; w3['A1'].font = H1
w3['A2'] = 'Kaynak: elestirmen_lite.py (resmi Unity olcerinin vekili). Esikler Tools/ajan/tip_varsayilan.json.'; w3['A2'].font = GRAY
kur = [('R03', 'acilis: ilk 3 adimda secenek'), ('R04', 'bogaz uzunlugu'), ('R05', 'bogaz sayisi'), ('R06', 'goreli cig'),
       ('R07', 'ilk hamle tuzagi'), ('R09', 'fitil < adim'), ('R17', 'zor bolumde az kala kayip')]
for j, h in enumerate(['Kural', 'Anlam', '1-40 (korunan)', 'Eski 41-100', 'gen2 41-100'], 1):
    c = w3.cell(row=4, column=j, value=h); c.font = B; c.fill = HEAD
D = E[['set', 'lv', 'karar'] + [k for k, _ in kur]].copy()
w4 = wb.create_sheet('Elestirmen veri')
for j, h in enumerate(D.columns, 1):
    w4.cell(row=1, column=j, value=h).font = B
for i, row in enumerate(D.itertuples(index=False), 2):
    for j, v in enumerate(row, 1):
        w4.cell(row=i, column=j, value=None if pd.isna(v) else v)
m = len(D) + 1
for i, (k, anlam) in enumerate(kur):
    r = 5 + i
    col = get_column_letter(4 + i)
    w3.cell(row=r, column=1, value=k).font = TXT
    w3.cell(row=r, column=2, value=anlam).font = TXT
    for j, s in ((3, '1-40'), (4, 'eski'), (5, 'gen2')):
        w3.cell(row=r, column=j, value=f"=COUNTIFS('Elestirmen veri'!$A$2:$A${m},\"{s}\",'Elestirmen veri'!${col}$2:${col}${m},\"KALDI\")").font = TXT
r = 5 + len(kur)
w3.cell(row=r, column=1, value='GECTI (hic KALDI yok)').font = B
for j, s in ((3, '1-40'), (4, 'eski'), (5, 'gen2')):
    w3.cell(row=r, column=j, value=f"=COUNTIFS('Elestirmen veri'!$A$2:$A${m},\"{s}\",'Elestirmen veri'!$C$2:$C${m},\"GEÇTİ\")").font = B
for j, w in enumerate([10, 30, 15, 14, 14], 1):
    w3.column_dimensions[get_column_letter(j)].width = w
wb.move_sheet('Ozet', offset=-1)
wb.save('docs/RS_Gen2_41_100.xlsx')
print('excel yazildi')
