"""RS_Zorluk_Modeli_v4.xlsx: model v4 gecesinin tablolari + zorluk olcer hesaplayicisi (formullu)."""
import json, re
import pandas as pd
from openpyxl import Workbook
from openpyxl.styles import Font, PatternFill, Alignment, Border, Side
from openpyxl.utils import get_column_letter

H1 = Font(name='Arial', size=14, bold=True)
B = Font(name='Arial', size=10, bold=True)
TXT = Font(name='Arial', size=10)
GRAY = Font(name='Arial', size=9, italic=True, color='666666')
BLUE = Font(name='Arial', size=10, color='0000FF')
HEAD = PatternFill('solid', fgColor='DDE4EE')
YEL = PatternFill('solid', fgColor='FFF2CC')
RENK = {'kesin kolay': 'F4CCCC', 'olasi kolay': 'FCE5CD', 'bantta ya da belirsiz': 'FFFFFF', 'olasi zor': 'D9EAF7', 'kesin zor': 'B4C7E7'}
ince = Side(style='thin', color='BBBBBB')
KENAR = Border(left=ince, right=ince, top=ince, bottom=ince)


def let(expr, names):
    out = expr
    for n in sorted(names, key=len, reverse=True):
        out = re.sub(r'(?<![A-Za-z0-9_.$!])' + n + r'(?![A-Za-z0-9_(])', '_xlpm.' + n, out)
    return out.replace('LET(', '_xlfn.LET(', 1)


def tablo(ws, df, r0, c0=1, fmt=None, renk_sutun=None):
    for j, c in enumerate(df.columns):
        x = ws.cell(r0, c0 + j, c); x.font = B; x.fill = HEAD; x.border = KENAR; x.alignment = Alignment(wrap_text=True)
    for i, row in enumerate(df.itertuples(index=False)):
        for j, v in enumerate(row):
            x = ws.cell(r0 + 1 + i, c0 + j, None if (isinstance(v, float) and pd.isna(v)) else v)
            x.font = TXT; x.border = KENAR
            if fmt and df.columns[j] in fmt: x.number_format = fmt[df.columns[j]]
            if renk_sutun is not None and isinstance(row[renk_sutun], str) and row[renk_sutun] in RENK:
                x.fill = PatternFill('solid', fgColor=RENK[row[renk_sutun]])
    return r0 + len(df) + 2


wb = Workbook()
ws = wb.active; ws.title = 'Ozet'
ws['A1'] = 'Zorluk modeli: v4 gecesi (28 Kasim 2026)'; ws['A1'].font = H1
ws['A2'] = 'Kaynak: Tools/model (EGITIM_GUNLUGU bolum 9). Butun sayilar gorulmemis bolumlerde (5 kat) olculdu.'; ws['A2'].font = GRAY
ozet = json.load(open('out/v4b/ozet.json'))['rapor']
satir = []
ad = {'v3_aug': 'v3 (uretimdeki)', 'V4_herkes': 'v4a: oyuncuya gore bot, herkes', 'beta_0.8': 'v4b: beta 0,8', 'beta_1.0': 'v4b: beta 1,0',
      'beta_1.3': 'v4b: beta 1,3', 'beta_1.7': 'v4b: beta 1,7', 'beta_2.2': 'v4b: beta 2,2', 'v4b_secilen_beta': 'v4b: beta egitimde secildi',
      'v4c_istif': 'v4c: istif (simulator + ozellik)'}
for k, v in ozet.items():
    kk = v.get('kiyas_v3_aug')
    satir.append(dict(model=ad.get(k, k), hata_puan=round(v['mae'], 2), log_kayip=round(v['logloss'], 4), brier=round(v['brier'], 4),
                      v3ten_iyi_olma=None if not kk else kk['mae']['iyi_olma_ihtimali'],
                      fark_alt90=None if not kk else kk['mae']['aralik90'][0], fark_ust90=None if not kk else kk['mae']['aralik90'][1]))
d = pd.DataFrame(satir).sort_values('hata_puan')
r = tablo(ws, d, 4)
ws.cell(r, 1, 'Okuma: fark araligi sifiri iceriyorsa iyilesme sans olabilir. Hicbir aday v3ten anlamli iyi degil.').font = GRAY
r += 2
ws.cell(r, 1, 'Eski on-kayitlarin pt1 sinavi').font = B; r += 1
eski = pd.DataFrame([dict(kayit='v0 (31 Ekim, birincil)', hata_puan=20.9, korelasyon=0.757, aralik_kapsamasi=0.26, kayma_puan=10.5),
                     dict(kayit='v0.1 (2 Kasim, pt1 birincil)', hata_puan=20.1, korelasyon=0.771, aralik_kapsamasi=0.28, kayma_puan=9.8),
                     dict(kayit='v1 (botlar, ikincil)', hata_puan=15.0, korelasyon=0.840, aralik_kapsamasi=0.32, kayma_puan=-3.5)])
r = tablo(ws, eski, r, fmt={'aralik_kapsamasi': '0%'})
B_ = json.load(open('out/v4/belirsizlik.json'))
ws.cell(r, 1, 'Durust belirsizlik (v3)').font = B; r += 1
bel = pd.DataFrame([dict(olcu='tau (model hatasi, logit)', deger=B_['v3_aug']['tau']), dict(olcu='mu (kalan kayma, logit)', deger=B_['v3_aug']['mu']),
                    dict(olcu='%80 aralik kapsamasi', deger=B_['v3_aug']['kapsama80']), dict(olcu='%90 aralik kapsamasi', deger=B_['v3_aug']['kapsama90'])])
r = tablo(ws, bel, r)
for c, w in zip('ABCDEFG', [38, 12, 12, 10, 14, 12, 12]): ws.column_dimensions[c].width = w

# sl100 tahmin
ws2 = wb.create_sheet('sl100 v3.1')
ws2['A1'] = 'sl100: model v3.1 tahmini (ilk deneme kazanma) ve PM_82 hedefi'; ws2['A1'].font = H1
ws2['A2'] = 'Renk: kirmizi = kesin kolay, turuncu = olasi kolay, mavi = zor. Aralik = gercek oranin %80 araligi.'; ws2['A2'].font = GRAY
t = pd.read_csv('out/v4/sl100_tahmin.csv'); t = t[t.model == 'v3'].sort_values('slot')
t = t[['slot', 'level_id', 'level_version', 'role', 'hedef_alt', 'hedef_ust', 'p_win1', 'p_win1_lo', 'p_win1_hi', 'p_fail_bomb', 'p_fail_time',
       'p_bant_ustu', 'p_bant_alti', 'durum', 'pieces', 'timer', 'bombs']]
t.columns = ['slot', 'bolum', 'surum', 'rol', 'hedef_alt', 'hedef_ust', 'tahmin', 'alt80', 'ust80', 'bomba_kaybi', 'sure_kaybi',
             'p_hedef_ustu', 'p_hedef_alti', 'durum', 'parca', 'sure_sn', 'bomba']
pc = {c: '0%' for c in ['hedef_alt', 'hedef_ust', 'tahmin', 'alt80', 'ust80', 'bomba_kaybi', 'sure_kaybi', 'p_hedef_ustu', 'p_hedef_alti']}
tablo(ws2, t, 4, fmt=pc, renk_sutun=13)
for j in range(1, 18): ws2.column_dimensions[get_column_letter(j)].width = 11
ws2.column_dimensions['N'].width = 20

# ayar
ws3 = wb.create_sheet('Ayar onerileri')
ws3['A1'] = 'Ayarlayici: rolune uymayan bolume en kucuk duzeltme (oyuna uygulanmadi)'; ws3['A1'].font = H1
ws3['A2'] = 'Oncelik 1 = rol celiskisi (soft launch oncesi karar). Oncelik 2 = normal / kombo kolay (once olc). Ayrinti: docs/model/AYAR_ONERILERI_sl100.md'; ws3['A2'].font = GRAY
a = pd.read_csv('out/v4/ayar_onerileri.csv')[['oncelik', 'slot', 'level_id', 'role', 'hedef', 'simdi', 'simdi_aralik', 'oneri', 'sonra', 'banda_girdi',
                                              'sonra_bomba_kaybi', 'sonra_sure_kaybi']]
a.columns = ['oncelik', 'slot', 'bolum', 'rol', 'hedef', 'simdi', 'simdi_aralik80', 'ilk_bulunan_oneri', 'sonra', 'banda_girdi', 'sonra_bomba', 'sonra_sure']
r = tablo(ws3, a, 4, fmt={'simdi': '0%', 'sonra': '0%', 'sonra_bomba': '0%', 'sonra_sure': '0%'})
ws3.cell(r, 1, 'PM onerisi (tasarim niyetini koruyan secenekler, AYAR_ONERILERI_sl100.md):').font = B; r += 1
pm = pd.DataFrame([dict(bolum='Z23', oneri='butun fitiller -1', sonra='%27-30, bomba'), dict(bolum='S35', oneri='yalniz 19 numarali bomba 36->33', sonra='%50, bomba'),
                   dict(bolum='S10', oneri='fitil 19->16', sonra='%39, bomba (cok zor bandina inmiyor)'), dict(bolum='S32', oneri='butun fitiller -5', sonra='%49, bomba (cok zor bandina inmiyor)'),
                   dict(bolum='SL084', oneri='sure 95->52 sn', sonra='%41, sure agirlikli'), dict(bolum='SL074', oneri='sure 106->58 sn', sonra='%50, sure agirlikli'),
                   dict(bolum='S28', oneri='butun fitiller +4', sonra='%70')])
tablo(ws3, pm, r)
for j, w in enumerate([8, 6, 9, 10, 9, 8, 13, 22, 8, 10, 10, 10], 1): ws3.column_dimensions[get_column_letter(j)].width = w

# guc
ws4 = wb.create_sheet('Olcum gucu')
ws4['A1'] = 'Soft launch: bolum basina kac oyuncu, olcum ne kadar hassas'; ws4['A1'].font = H1
ws4['A2'] = 'Sahte sl1 hunisi; %90 guven, en kotu durum (oran %50). "pay" = arti eksi puan.'; ws4['A2'].font = GRAY
g = pd.read_csv('out/v4/guc_analizi.csv')
tablo(ws4, g, 4)
for j in range(1, 14): ws4.column_dimensions[get_column_letter(j)].width = 12

# hesaplayici
ws5 = wb.create_sheet('Zorluk olcer')
ws5['A1'] = 'Zorluk olcer: tahmin + soft launch verisi (Beta birlesimi)'; ws5['A1'].font = H1
ws5['A2'] = 'Mavi hucreleri degistir. Ayni hesap Supabase gorunumu v_sl_zorluk_olcer icinde (021).'; ws5['A2'].font = GRAY
girdi = [('Modelin tahmini (0-1)', 0.53), ('Model hatasi tau (logit)', 0.754), ('Ilk deneme sayisi', 40), ('Kazanan', 10),
         ('Hedef alt', 0.20), ('Hedef ust', 0.30)]
for i, (k, v) in enumerate(girdi):
    ws5.cell(4 + i, 1, k).font = TXT; c = ws5.cell(4 + i, 2, v); c.font = BLUE; c.fill = YEL; c.border = KENAR
ws5['C4'] = 'Ornek: S10 (cok zor), model %53 diyor, 40 oyuncudan 10u kazandi'; ws5['C4'].font = GRAY
cikti = [('Tahmin kac deneme degerinde (m)', '=MAX(1,1/(B5^2*B4*(1-B4))-1)', '0.0'),
         ('Birlesik oran', '=(B7+B11*B4)/(B6+B11)', '0.0%'),
         ('Belirsizlik (sd)', '=SQRT(B12*(1-B12)/(B6+B11+1))', '0.0%'),
         ('Birlesik %80 alt', '=B12-1.2816*B13', '0.0%'),
         ('Birlesik %80 ust', '=B12+1.2816*B13', '0.0%'),
         ('Veri payi', '=B6/(B6+B11)', '0%'),
         ('Karar', '=IF(B6=0,"veri yok",IF(B14>B9,"KOLAY: ayarla",IF(B15<B8,"ZOR: ayarla",IF(AND(B12>=B8,B12<=B9,B6>=30),"hedefte","belirsiz: veri bekle"))))', None)]
for i, (k, f, nf) in enumerate(cikti):
    ws5.cell(11 + i, 1, k).font = B; c = ws5.cell(11 + i, 2, f); c.font = TXT; c.border = KENAR
    if nf: c.number_format = nf
ws5['A19'] = 'Birlesik oran, tek hucre LET (Excel 365; LibreOffice hesaplamaz):'; ws5['A19'].font = GRAY
ws5['B19'] = let('=LET(p,B4,tau,B5,n,B6,k,B7,m,MAX(1,1/(tau^2*p*(1-p))-1),(k+m*p)/(n+m))', ['p', 'tau', 'n', 'k', 'm'])
ws5['B19'].number_format = '0.0%'; ws5['B19'].font = TXT
ws5['C19'] = '=B12'; ws5['C19'].number_format = '0.0%'; ws5['C19'].font = GRAY
ws5['D19'] = 'kontrol (B12 ile ayni olmali)'; ws5['D19'].font = GRAY
ws5.column_dimensions['A'].width = 34; ws5.column_dimensions['B'].width = 16; ws5.column_dimensions['C'].width = 14
wb.save('out/RS_Zorluk_Modeli_v4.xlsx')
print('ok')
