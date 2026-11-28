"""RS_Zorluk_Modeli.xlsx: formuller, hesaplayicilar ve deney tablolari.

Hesaplayicilar =LET ile tek satir (Zeyd'in tercihi). LibreOffice LET'i hesaplayamadigi icin
her LET hucresinin yaninda ayni hesabi LET'siz yapan gri bir 'kontrol' hucresi var.
"""
import json, re
import numpy as np, pandas as pd
from openpyxl import Workbook
from openpyxl.styles import Font, PatternFill, Alignment, Border, Side
from openpyxl.chart import LineChart, BarChart, ScatterChart, Reference, Series
from openpyxl.comments import Comment
from openpyxl.utils import get_column_letter

FM = json.load(open('out/formula_models.json'))
TF = json.load(open('out/time_formula.json'))
LP = json.load(open('out/level_paths.json'))
FN = json.load(open('out/formula.json'))
SC = json.load(open('out/sim_cv_summary.json'))
CH = json.load(open('out/choice_linear_final.json'))
CCV = json.load(open('out/choice_cv.json')) if __import__('os').path.exists('out/choice_cv.json') else None
CSM = json.load(open('out/choice_small.json')) if __import__('os').path.exists('out/choice_small.json') else None
G1 = json.load(open('out/gen_runs_v1.json'))
G3 = json.load(open('out/gen_runs_v3.json'))
GI = json.load(open('out/gen_islands.json')) if __import__('os').path.exists('out/gen_islands.json') else None
PT = pd.read_csv('out/pt1_level_predictions.csv')
PT = PT.rename(columns={PT.columns[0]: 'bolum'})
SL = pd.read_csv('out/sl100_predictions.csv')

F = 'Arial'
H1 = Font(name=F, size=14, bold=True)
H2 = Font(name=F, size=11, bold=True)
TXT = Font(name=F, size=10)
INP = Font(name=F, size=10, color='0000FF')
LINK = Font(name=F, size=10, color='008000')
GRAY = Font(name=F, size=9, color='808080', italic=True)
YEL = PatternFill('solid', fgColor='FFFF00')
HEAD = PatternFill('solid', fgColor='DDE4EE')
OUT = PatternFill('solid', fgColor='E8F4E8')
thin = Side(style='thin', color='BBBBBB')
BOX = Border(left=thin, right=thin, top=thin, bottom=thin)
WRAP = Alignment(wrap_text=True, vertical='top')

wb = Workbook()


def let(expr, names):
    """LET formulunu Excel'in dosya bicimine cevir: _xlfn.LET ve degisken adlarina _xlpm."""
    out = expr
    for n in sorted(names, key=len, reverse=True):
        out = re.sub(r'(?<![A-Za-z0-9_.$!])' + n + r'(?![A-Za-z0-9_(])', '_xlpm.' + n, out)
    return out.replace('LET(', '_xlfn.LET(', 1)


def style_range(ws, rng, font=TXT, fill=None, border=True):
    for row in ws[rng]:
        for c in row:
            c.font = font
            if fill: c.fill = fill
            if border: c.border = BOX


def table(ws, r0, c0, headers, rows, fmt=None, widths=None):
    for j, h in enumerate(headers):
        c = ws.cell(r0, c0 + j, h); c.font = H2; c.fill = HEAD; c.border = BOX; c.alignment = WRAP
    for i, row in enumerate(rows):
        for j, v in enumerate(row):
            c = ws.cell(r0 + 1 + i, c0 + j, v); c.font = TXT; c.border = BOX
            if fmt and j < len(fmt) and fmt[j]: c.number_format = fmt[j]
    return r0 + 1 + len(rows)


def chart_style(ch, title, xt, yt):
    ch.title = title; ch.x_axis.title = xt; ch.y_axis.title = yt
    ch.roundedCorners = False
    ch.x_axis.delete = False; ch.y_axis.delete = False
    if ch.legend is not None: ch.legend.overlay = False
    ch.height, ch.width = 8, 16


# ===================================================================== 1. Oku beni
ws = wb.active
ws.title = 'Oku beni'
ws.column_dimensions['A'].width = 4; ws.column_dimensions['B'].width = 110
lines = [
    ('Reverse Solver zorluk modeli v3 (27 Kasım 2026)', H1),
    ('', TXT),
    ('Bu dosyada ne var?', H2),
    ('• Zorluk hesaplayıcı: bir bölümün sayılarını gir, ortalama oyuncunun ilk denemede kazanma şansını ve gereken süreyi gör.', TXT),
    ('• Katsayılar: her özelliğin zorluğa etkisi (bomba, fitil, süre, kilit, zincir, duvar ve ikili etkileri).', TXT),
    ('• Süre modeli: kilit, zincir, duvar ve dar anlar çıkış başına kaç saniye ekliyor.', TXT),
    ('• Overfitting deneyi: özellik ve ceza arttıkça eğitim ve sınav hatası (ezberleme burada görünüyor).', TXT),
    ('• Bot beyni: oyuncuların hangi parçayı seçtiğini anlatan öğrenilmiş ağırlıklar + dropout deneyi.', TXT),
    ('• 40 bölüm: pt1 gerçek sonuçları ve modellerin görmeden yaptığı tahminler.', TXT),
    ('• sl100 tahmini: canlı oyundaki 100 bölüm yeni sistemle puanlandı (oyuna bir şey yazılmadı).', TXT),
    ('• Üretici deneyi: ödül-ceza fonksiyonu ile bölüm üretimi; ödülün kandırıldığı ilk deneme ve düzeltmesi.', TXT),
    ('', TXT),
    ('Nasıl kullanılır?', H2),
    ('1) "Zorluk hesaplayıcı" sayfasına git. 2) Sarı hücreleri bölümünün sayılarıyla değiştir. 3) Yeşil hücreler kendiliğinden hesaplanır.', TXT),
    ('Mavi yazı = senin değiştirebileceğin sayı. Yeşil yazı = başka sayfadan gelen katsayı. Siyah = formül. Gri "kontrol" sütunu: aynı hesabın LET\'siz hâli.', TXT),
    ('', TXT),
    ('Ne kadar güvenilir?', H2),
    (f'Görmediği bölümlerde ortalama hata: basit formül {FN["cekirdek_3"]["nested_mae"]:.1f} puan, simülatör {SC["aug"]["calib_mae"]:.1f} puan. '
     f'"Hep ortalamayı söyle" {FN["sabit_taban_mae"]:.1f} puan. Şans payı tabanı {SC["noise_floor_mae"]:.1f} puan (kusursuz model bile bunun altına inemez).', TXT),
    ('Veri tek bir test grubundan (pt1, 54 oyuncu, 40 bölüm). Soft launch verisiyle yeniden eğitilmeli.', TXT),
]
for i, (t, f) in enumerate(lines):
    c = ws.cell(2 + i, 2, t); c.font = f; c.alignment = Alignment(wrap_text=True)

# ===================================================================== 2. Katsayılar
wk = wb.create_sheet('Katsayılar')
for col, w in zip('ABCDEFG', [30, 44, 12, 14, 52, 12, 12]):
    wk.column_dimensions[col].width = w
wk['A1'] = 'Zorluk formülü katsayıları'; wk['A1'].font = H1
wk['A2'] = ('P(kazanma) = 1 / (1 + e^-(sabit + Σ katsayı × özellik)). Katsayı eksi = zorlaştırır, artı = kolaylaştırır. '
            '"Şans çarpanı" = e^katsayı: özellik 1 birim artınca kazanma oranı (odds) kaç katına çıkar.')
wk['A2'].font = TXT; wk['A2'].alignment = WRAP; wk.merge_cells('A2:G2'); wk.row_dimensions[2].height = 42
MEAN = {
    'bomba_sikiligi': ('Bomba sıkılığı = e^(−pay/2)', 'pay 0 → 1,0; pay 2 → 0,37; pay 6 → 0,05. Bomba yoksa 0.'),
    'erken_bomba': ('Erken bomba = 1 − fitil/parça', 'Fitil kısa, tahta büyükse bomba erken gitmeli.'),
    'sure_bollugu': ('Süre bolluğu = ln(süre/parça)', 'Parça başına saniye. 2 sn → 0,69; 1,5 sn → 0,41.'),
    'kilit': ('Kilit = kilit sayısı / 4', ''),
    'zincir': ('Zincir = zincir sayısı / 4', ''),
    'duvar': ('Duvar = kapalı şerit sayısı / 4', ''),
    'bomba_x_kilit': ('Bomba × kilit', 'Bomba sıkılığı, bölümde kilit varsa.'),
    'bomba_x_zincir': ('Bomba × zincir', 'Bomba sıkılığı, bölümde zincir varsa.'),
    'engel_x_sure': ('Engeller × süre darlığı', '(kilit+zincir+duvar)/4 × max(0, −ln(sn/parça/2,5)).'),
}
r = 4
anchors = {}
for name, title, note in [('basit', 'A) BASİT FORMÜL (önerilen: görülmemiş bölümde en iyisi)', f'İç içe sınav hatası {FN["cekirdek_3"]["nested_mae"]:.1f} puan'),
                          ('detayli', 'B) DETAYLI FORMÜL (her engelin etkisini görmek için)', f'İç içe sınav hatası {FN["tam_formul_9"]["nested_mae"]:.1f} puan; daha çok özellik, biraz daha kötü sınav')]:
    m = FM[name]
    wk.cell(r, 1, title).font = H2
    wk.cell(r, 5, note).font = GRAY
    r += 1
    hdr = ['Özellik', 'Ne demek', 'Katsayı', 'Şans çarpanı', 'Yorum']
    for j, h in enumerate(hdr):
        c = wk.cell(r, 1 + j, h); c.font = H2; c.fill = HEAD; c.border = BOX
    r += 1
    anchors[name] = {'sabit': r}
    wk.cell(r, 1, 'sabit'); wk.cell(r, 2, 'Bütün özellikler 0 iken'); wk.cell(r, 3, round(m['b0'], 4))
    wk.cell(r, 4, f'=EXP(C{r})'); wk.cell(r, 5, 'Bombasız, engelsiz, parça başına 1 sn olan bölüm için başlangıç.')
    style_range(wk, f'A{r}:E{r}'); wk.cell(r, 3).font = INP; wk.cell(r, 4).number_format = '0.00"x"'
    r += 1
    for k in m['cols']:
        b = m['b'][k]
        anchors[name][k] = r
        t, note2 = MEAN[k]
        if b < -0.05: yorum = 'zorlaştırır'
        elif b > 0.05: yorum = 'kolaylaştırır'
        else: yorum = 'etkisi yok denecek kadar az'
        if k == 'kilit' and b > 0:
            yorum += ' (dikkat: nedensellik değil; pt1\'de kilitli bölümlerin süresi bol, çeldiricisi azdı)'
        wk.cell(r, 1, k); wk.cell(r, 2, t + (('. ' + note2) if note2 else '')); wk.cell(r, 3, round(b, 4))
        wk.cell(r, 4, f'=EXP(C{r})'); wk.cell(r, 5, yorum)
        style_range(wk, f'A{r}:E{r}'); wk.cell(r, 3).font = INP; wk.cell(r, 4).number_format = '0.00"x"'
        wk.cell(r, 2).alignment = WRAP; wk.cell(r, 5).alignment = WRAP
        r += 1
    r += 1
wk.cell(r, 1, 'Kaynak').font = H2
wk.cell(r, 2, 'pt1 oyun testi, 54 oyuncu, 40 bölüm, booster ve çıkış hariç denemeler. Lojistik regresyon + oyuncu becerisi (L2 ile 0\'a çekilmiş). Kod: Tools/model/formula.py, predict_sl100.py').font = TXT
wk.cell(r, 2).alignment = WRAP
r += 2
# Süre formülü katsayıları
wk.cell(r, 1, 'C) SÜRE FORMÜLÜ: çıkış başına saniye').font = H2
wk.cell(r, 5, f'Bölüm dışarıda sınavda ortalama göreli hata %{TF["loo_rel_err"] * 100:.0f}').font = GRAY
r += 1
for j, h in enumerate(['Özellik', 'Ne demek', 'Katsayı', 'Etki', 'Yorum']):
    c = wk.cell(r, 1 + j, h); c.font = H2; c.fill = HEAD; c.border = BOX
r += 1
tanchor = {'c0': r}
wk.cell(r, 1, 'sabit'); wk.cell(r, 2, 'ln(sn/çıkış) başlangıcı'); wk.cell(r, 3, round(TF['c0'], 4)); wk.cell(r, 4, f'=EXP(C{r})')
wk.cell(r, 5, 'saniye'); style_range(wk, f'A{r}:E{r}'); wk.cell(r, 3).font = INP; wk.cell(r, 4).number_format = '0.00'
r += 1
TMEAN = {'kilit': 'kilit sayısı / 4', 'zincir': 'zincir sayısı / 4', 'duvar': 'kapalı şerit / 4',
         'dar_an': 'dar an payı (≤ 2 seçenekli adımların parçaya oranı, editörden)', 'parca_log': 'ln(parça)',
         'ln_att': 'ln(deneme no)'}
for k, b in TF['b'].items():
    tanchor[k] = r
    wk.cell(r, 1, k); wk.cell(r, 2, TMEAN[k]); wk.cell(r, 3, round(b, 4))
    if k in ('kilit', 'zincir', 'duvar'):
        wk.cell(r, 4, f'=EXP(C{r}/4)-1'); y = 'her bir tane, çıkış başına süreye bu kadar ekler'
    elif k == 'dar_an':
        wk.cell(r, 4, f'=EXP(C{r}*0.25)-1'); y = 'dar an payı 0,25 artınca'
    elif k == 'parca_log':
        wk.cell(r, 4, f'=EXP(C{r}*LN(2))-1'); y = 'parça sayısı 2 katına çıkınca (büyük tahtada çıkış başı daha hızlı)'
    else:
        wk.cell(r, 4, f'=EXP(C{r}*LN(2))-1'); y = '2. denemede'
    wk.cell(r, 4).number_format = '+0.0%;-0.0%'; wk.cell(r, 5, y)
    style_range(wk, f'A{r}:E{r}'); wk.cell(r, 3).font = INP; wk.cell(r, 5).alignment = WRAP
    r += 1
tanchor['sd'] = r
wk.cell(r, 1, 'yayılım (sd)'); wk.cell(r, 2, 'oyuncular ve denemeler arası, log ölçeğinde'); wk.cell(r, 3, round(TF['sd_total'], 4))
style_range(wk, f'A{r}:E{r}'); wk.cell(r, 3).font = INP
r += 1

KS = "'Katsayılar'!"
A_ = anchors['basit']; D_ = anchors['detayli']

# ===================================================================== 3. Zorluk hesaplayıcı
wh = wb.create_sheet('Zorluk hesaplayıcı', 1)
for col, w in zip('ABCDE', [44, 14, 16, 58, 14]):
    wh.column_dimensions[col].width = w
wh['A1'] = 'Zorluk hesaplayıcı'; wh['A1'].font = H1
wh['A2'] = 'Sarı hücreleri değiştir. Örnek değerler pt1\'deki S21 bölümüne yakın (S21\'in gerçek ilk deneme kazanma oranı %29).'; wh['A2'].font = TXT
inputs = [('Parça sayısı', 40, '0', 'Tahtadaki parça (zincirli çift 1 parça)'),
          ('Süre (saniye)', 60, '0', ''),
          ('Bomba sayısı', 1, '0', '0 ise aşağıdaki iki satır kullanılmaz'),
          ('En dar bomba payı', 3, '0', 'Unity editörü: slack_true_min (fitil − bombaya giden en kısa kazı)'),
          ('En kısa fitil', 16, '0', 'En küçük bomba sayacı'),
          ('Kilit sayısı', 2, '0', ''),
          ('Zincir sayısı', 2, '0', ''),
          ('Duvar (kapalı şerit) sayısı', 0, '0', ''),
          ('Dar an payı', 0.3, '0.00', 'İsteğe bağlı. Rastgele oyunda ≤ 2 seçenekli adımların parçaya oranı (editör: narrow_n / parça). Bilmiyorsan 0,2'),
          ('Hedef ilk deneme kazanma', 0.4, '0%', 'Gereken süre hesabı için')]
for j, h in enumerate(['Girdi', 'Değer', '', 'Açıklama']):
    c = wh.cell(4, 1 + j, h); c.font = H2; c.fill = HEAD; c.border = BOX
IR = {}
for i, (lab, v, fmt, note) in enumerate(inputs):
    rr = 5 + i
    IR[lab] = f'$B${rr}'
    wh.cell(rr, 1, lab).font = TXT
    c = wh.cell(rr, 2, v); c.font = INP; c.fill = YEL; c.number_format = fmt; c.border = BOX
    wh.cell(rr, 4, note).font = GRAY; wh.cell(rr, 4).alignment = Alignment(wrap_text=True)
n, t, bo, pay, fit, ki, zi, du, dar, hed = (IR[k] for k, *_ in inputs)

for j, h in enumerate(['Sonuç', 'Değer (LET)', 'Kontrol (LET\'siz)', 'Ne demek']):
    c = wh.cell(16, 1 + j, h); c.font = H2; c.fill = HEAD; c.border = BOX


def kc(anch, key):
    return f"{KS}$C${anch[key]}"


# basit formül
names_b = ['parca', 'sure', 'bomba', 'pay', 'fitil', 'sik', 'erken', 'z']
let_b = (f"=LET(parca,{n},sure,{t},bomba,{bo},pay,{pay},fitil,{fit},"
         f"sik,IF(bomba>0,EXP(-MAX(pay,0)/2),0),erken,IF(bomba>0,1-fitil/parca,0),"
         f"z,{kc(A_, 'sabit')}+{kc(A_, 'bomba_sikiligi')}*sik+{kc(A_, 'erken_bomba')}*erken+{kc(A_, 'sure_bollugu')}*LN(sure/parca),"
         f"1/(1+EXP(-z)))")
plain_sik = f"IF({bo}>0,EXP(-MAX({pay},0)/2),0)"
plain_erk = f"IF({bo}>0,1-{fit}/{n},0)"
plain_b = (f"=1/(1+EXP(-({kc(A_, 'sabit')}+{kc(A_, 'bomba_sikiligi')}*{plain_sik}+{kc(A_, 'erken_bomba')}*{plain_erk}"
           f"+{kc(A_, 'sure_bollugu')}*LN({t}/{n}))))")
# detaylı formül
names_d = ['parca', 'sure', 'bomba', 'pay', 'fitil', 'kilit', 'zincir', 'duvar', 'sik', 'erken', 'spm', 'z']
let_d = (f"=LET(parca,{n},sure,{t},bomba,{bo},pay,{pay},fitil,{fit},kilit,{ki},zincir,{zi},duvar,{du},"
         f"sik,IF(bomba>0,EXP(-MAX(pay,0)/2),0),erken,IF(bomba>0,1-fitil/parca,0),spm,sure/parca,"
         f"z,{kc(D_, 'sabit')}+{kc(D_, 'bomba_sikiligi')}*sik+{kc(D_, 'erken_bomba')}*erken+{kc(D_, 'sure_bollugu')}*LN(spm)"
         f"+{kc(D_, 'kilit')}*kilit/4+{kc(D_, 'zincir')}*zincir/4+{kc(D_, 'duvar')}*duvar/4"
         f"+{kc(D_, 'bomba_x_kilit')}*sik*(kilit>0)+{kc(D_, 'bomba_x_zincir')}*sik*(zincir>0)"
         f"+{kc(D_, 'engel_x_sure')}*(kilit+zincir+duvar)/4*MAX(0,-LN(spm/2.5)),"
         f"1/(1+EXP(-z)))")
plain_d = (f"=1/(1+EXP(-({kc(D_, 'sabit')}+{kc(D_, 'bomba_sikiligi')}*{plain_sik}+{kc(D_, 'erken_bomba')}*{plain_erk}"
           f"+{kc(D_, 'sure_bollugu')}*LN({t}/{n})+{kc(D_, 'kilit')}*{ki}/4+{kc(D_, 'zincir')}*{zi}/4+{kc(D_, 'duvar')}*{du}/4"
           f"+{kc(D_, 'bomba_x_kilit')}*{plain_sik}*({ki}>0)+{kc(D_, 'bomba_x_zincir')}*{plain_sik}*({zi}>0)"
           f"+{kc(D_, 'engel_x_sure')}*({ki}+{zi}+{du})/4*MAX(0,-LN({t}/{n}/2.5)))))")
# gereken süre (basit formülü ters çevir)
names_s = ['parca', 'hedef', 'bomba', 'pay', 'fitil', 'sik', 'erken', 'geri']
let_s = (f"=LET(parca,{n},hedef,{hed},bomba,{bo},pay,{pay},fitil,{fit},"
         f"sik,IF(bomba>0,EXP(-MAX(pay,0)/2),0),erken,IF(bomba>0,1-fitil/parca,0),"
         f"geri,LN(hedef/(1-hedef))-{kc(A_, 'sabit')}-{kc(A_, 'bomba_sikiligi')}*sik-{kc(A_, 'erken_bomba')}*erken,"
         f"parca*EXP(geri/{kc(A_, 'sure_bollugu')}))")
plain_s = (f"={n}*EXP((LN({hed}/(1-{hed}))-{kc(A_, 'sabit')}-{kc(A_, 'bomba_sikiligi')}*{plain_sik}-{kc(A_, 'erken_bomba')}*{plain_erk})"
           f"/{kc(A_, 'sure_bollugu')})")
# süre formülü
TK = lambda k: f"{KS}$C${tanchor[k]}"
names_t = ['parca', 'kilit', 'zincir', 'duvar', 'dar', 'spe']
let_t = (f"=LET(parca,{n},kilit,{ki},zincir,{zi},duvar,{du},dar,{dar},"
         f"spe,EXP({TK('c0')}+{TK('kilit')}*kilit/4+{TK('zincir')}*zincir/4+{TK('duvar')}*duvar/4+{TK('dar_an')}*dar+{TK('parca_log')}*LN(parca)),"
         f"(parca-1)*spe)")
plain_t = (f"=({n}-1)*EXP({TK('c0')}+{TK('kilit')}*{ki}/4+{TK('zincir')}*{zi}/4+{TK('duvar')}*{du}/4+{TK('dar_an')}*{dar}+{TK('parca_log')}*LN({n}))")
names_t80 = ['ort', 'sd']
results = [
    ('İlk deneme kazanma: BASİT formül', let(let_b, names_b), plain_b, '0%', 'Ortalama oyuncu, ilk deneme. Önerilen tahmin.'),
    ('İlk deneme kazanma: DETAYLI formül', let(let_d, names_d), plain_d, '0%', 'Engellerin ve ikili etkilerin dahil olduğu hâl.'),
    ('Hedef kazanma için gereken süre (sn)', let(let_s, names_s), plain_s, '0', 'Basit formülü süre için tersine çözer: bu süreyle ortalama oyuncu hedef oranda kazanır.'),
    ('Ortanca oyuncunun bitirme süresi (sn)', let(let_t, names_t), plain_t, '0', 'Süre formülü: kazanan ortanca oyuncu bu kadar saniye harcar (saat ilk hamlede başlar).'),
    ('Oyuncuların %80\'inin bitirdiği süre (sn)', None, None, '0', 'Ortanca × e^(0,84 × yayılım). Süreyi bunun altına çekersen süreden kaybedenler artar.'),
    ('Süre sıkılığı (verilen / %80 süresi)', None, None, '0.00', '< 1 ise birçok oyuncu süreden kaybeder; 1,2–1,5 rahat.'),
]
for i, (lab, f_let, f_plain, fmt, note) in enumerate(results):
    rr = 17 + i
    wh.cell(rr, 1, lab).font = H2 if i < 2 else TXT
    if f_let is None:
        if i == 4:
            f_let = let(f"=LET(ort,B20,sd,{KS}$C${tanchor['sd']},ort*EXP(0.8416*sd))", names_t80)
            f_plain = f"=C20*EXP(0.8416*{KS}$C${tanchor['sd']})"
        else:
            f_let = f"={t}/C21"
            f_plain = f"={t}/C21"
    c = wh.cell(rr, 2, f_let); c.number_format = fmt; c.fill = OUT; c.border = BOX; c.font = Font(name=F, size=11, bold=True)
    c2 = wh.cell(rr, 3, f_plain); c2.number_format = fmt; c2.font = GRAY; c2.border = BOX
    wh.cell(rr, 4, note).font = GRAY; wh.cell(rr, 4).alignment = Alignment(wrap_text=True)
wh['A25'] = 'Simülatör (botlar) bu dosyada çalışmaz. Bir bölümü botlarla ölçmek için: Tools/model içinde python sim_check.py (Claude Code çalıştırır).'
wh['A25'].font = GRAY
wh['A26'] = 'Not: "Değer (LET)" sütunu Excel açılınca hesaplanır. Gri "Kontrol" sütunu aynı hesabı LET\'siz yapar; ikisi aynı olmalı.'
wh['A26'].font = GRAY

# ===================================================================== 4. Overfitting deneyi
wo = wb.create_sheet('Overfitting deneyi')
for col, w in zip('ABCDEFGH', [26, 14, 14, 14, 4, 26, 14, 14]):
    wo.column_dimensions[col].width = w
wo['A1'] = 'Overfitting deneyi: eğitim hatası düşerken sınav hatası yükselirse model ezberliyor'; wo['A1'].font = H1
wo['A2'] = ('Hata = bölüm başına ilk deneme kazanma oranında ortalama sapma (puan). Sınav = model o bölümü hiç görmeden. '
            f'"Hep ortalamayı söyle" hatası {LP["sabit_taban_mae"]}.'); wo['A2'].font = TXT
wo['A4'] = '1) Özellik sayısı arttıkça (ceza yok denecek kadar az)'; wo['A4'].font = H2
end1 = table(wo, 5, 1, ['Özellik sayısı', 'Eğitim hatası', 'Sınav hatası'],
             [[x['k'], x['train_mae'], x['cv_mae']] for x in LP['path_k']], ['0', '0.0', '0.0'])
ch = LineChart(); chart_style(ch, 'Özellik sayısı ↑: eğitim ↓, sınav ↑', 'özellik sayısı', 'hata (puan)')
ch.add_data(Reference(wo, min_col=2, max_col=3, min_row=5, max_row=end1 - 1), titles_from_data=True)
ch.set_categories(Reference(wo, min_col=1, min_row=6, max_row=end1 - 1)); wo.add_chart(ch, 'J4')
r = end1 + 2
wo.cell(r, 1, '2) Ceza gücü λ (L2 / ridge): 17 özellik').font = H2
end2 = table(wo, r + 1, 1, ['λ', 'Eğitim hatası', 'Sınav hatası'],
             [[x['lam'], x['train_mae'], x['cv_mae']] for x in LP['path_main']], ['0.000', '0.0', '0.0'])
ch2 = LineChart(); chart_style(ch2, 'Ceza ↑: önce sınav iyileşir, sonra model körleşir', 'λ', 'hata (puan)')
ch2.add_data(Reference(wo, min_col=2, max_col=3, min_row=r + 1, max_row=end2 - 1), titles_from_data=True)
ch2.set_categories(Reference(wo, min_col=1, min_row=r + 2, max_row=end2 - 1)); wo.add_chart(ch2, 'J21')
r = end2 + 2
wo.cell(r, 1, '3) Aşırı karmaşık model: 91 özellik (bütün kareler ve çarpımlar)').font = H2
end3 = table(wo, r + 1, 1, ['λ', 'Eğitim hatası', 'Sınav hatası'],
             [[x['lam'], x['train_mae'], x['cv_mae']] for x in LP['path_poly']], ['0.0000', '0.0', '0.0'])
wo.cell(end3, 1, 'λ çok küçükken eğitim hatası 5,8 ama sınav 35,9: "hep ortalamayı söyle"den bile kötü. Klasik ezber.').font = GRAY
r = end3 + 2
wo.cell(r, 1, '4) İç içe sınav (λ yalnız eğitim bölümlerinde seçildi)').font = H2
end4 = table(wo, r + 1, 1, ['Formül', 'Özellik', 'Sınav hatası'],
             [['basit', 3, FN['cekirdek_3']['nested_mae']], ['engeller dahil', 6, FN['engeller_dahil_6']['nested_mae']],
              ['detaylı (ikili etkiler)', 9, FN['tam_formul_9']['nested_mae']],
              ['simülatör (botlar)', '—', SC['aug']['calib_mae']], ['eski model v2 (eğitim içi, iyimser)', 3, 14.37],
              ['şans payı tabanı', '—', SC['noise_floor_mae']]], ['', '', '0.0'])

# ===================================================================== 5. Süre modeli (tablo zaten katsayılarda) -> Bot beyni
wbb = wb.create_sheet('Bot beyni')
for col, w in zip('ABCDE', [30, 12, 60, 4, 30]):
    wbb.column_dimensions[col].width = w
wbb['A1'] = 'Bot beyni: oyuncu hangi parçayı seçer? (29.989 gerçek karardan öğrenildi)'; wbb['A1'].font = H1
wbb['A2'] = 'P(parça) = e^puan / Σ e^puan, puan = Σ ağırlık × özellik. Büyük artı = insanlar bu tür parçayı çok seçiyor.'; wbb['A2'].font = TXT
CM = {'is_bomb': 'parçanın kendisi bombalı', 'on_path': 'en acil bombanın kazı yolunda', 'urgency': 'yolunda olduğu bombanın aciliyeti 1/(pay+1)',
      'near_last': 'bir önceki çıkan parçaya yakınlık', 'edge_dist': 'kenara uzaklık (kayacağı yol)', 'n_dirs': 'kaç yönden çıkabiliyor',
      'crowd': 'etrafı dolu (görsel sıkışıklık)', 'unlock': 'çıkınca kaç yeni parça açılır', 'is_chain': 'zincirli çift',
      'y_pos': 'tahtada aşağıda olması', 'center': 'merkeze yakınlık', 'was_nailed': 'kilidi yeni açılmış'}
rows = sorted(zip(CH['feats'], CH['w']), key=lambda t: -abs(t[1]))
endb = table(wbb, 4, 1, ['Özellik', 'Ağırlık', 'Anlamı'], [[k, round(w, 3), CM[k]] for k, w in rows], ['', '0.00', ''])
r = endb + 2
wbb.cell(r, 1, 'Dropout deneyi: görmediği bölümlerde').font = H2
if CCV:
    s = CCV['summary']
    nm = {'M0_rastgele': 'rastgele (eski "rand" botu)', 'M1_dogrusal': 'doğrusal (12 ağırlık)',
          'M2_ag_dropoutsuz': 'sinir ağı 3×256, dropout yok', 'M3_ag_dropout': 'sinir ağı 3×256 + dropout 0,3 + ağırlık cezası + erken durdurma'}
    endn = table(wbb, r + 1, 1, ['Model', 'Kayıp (düşük iyi)', 'İsabet (doğru parçayı ilk tahmin)'],
                 [[nm[k], round(v['nll'], 4), v['acc']] for k, v in s.items()], ['', '0.000', '0.0%'])
    r = endn + 1
if CSM:
    r += 1
    wbb.cell(r, 1, f'Az veri deneyi: yalnız {len(CSM["train_levels"])} bölümle eğitim ({CSM["n_train"]} karar), her tur sonunda kayıp').font = H2
    names = list(CSM['curves'])
    hdr = ['Tur'] + [f'{nme} eğitim' for nme in names] + [f'{nme} doğrulama' for nme in names]
    L_ = max(len(CSM['curves'][k]['curve']) for k in names)
    data = []
    for e in range(L_):
        row = [e + 1]
        for k in names:
            cu = CSM['curves'][k]['curve']; row.append(cu[e][1] if e < len(cu) else None)
        for k in names:
            cu = CSM['curves'][k]['curve']; row.append(cu[e][2] if e < len(cu) else None)
        data.append(row)
    top = r + 1
    ende = table(wbb, top, 6, hdr, data, ['0'] + ['0.000'] * (len(hdr) - 1))
    for j in range(len(hdr)):
        wbb.column_dimensions[get_column_letter(6 + j)].width = 16
    ch3 = LineChart(); chart_style(ch3, 'Dropout\'suz ağ: eğitim kaybı düşer, doğrulama kaybı yükselir', 'tur', 'kayıp')
    ch3.add_data(Reference(wbb, min_col=7, max_col=6 + len(hdr) - 1, min_row=top, max_row=ende - 1), titles_from_data=True)
    ch3.set_categories(Reference(wbb, min_col=6, min_row=top + 1, max_row=ende - 1))
    ch3.width = 22; wbb.add_chart(ch3, f'A{r + 2}')
    rr = r + 20
    wbb.cell(rr, 1, 'Sınav sonucu (az veri)').font = H2
    table(wbb, rr + 1, 1, ['Model', 'Sınav kaybı', 'İsabet'],
          [[k, round(v['test_nll'], 4), v['test_acc']] for k, v in CSM['curves'].items()] + [['rastgele', round(CSM['uniform'], 4), None]],
          ['', '0.000', '0.0%'])

# ===================================================================== 6. 40 bölüm
wp = wb.create_sheet('40 bölüm')
for col, w in zip('ABCDEFGHI', [10, 12, 14, 14, 14, 14, 14, 10, 14]):
    wp.column_dimensions[col].width = w
wp['A1'] = 'pt1: gerçek ilk deneme kazanma ve görmeden yapılan tahminler'; wp['A1'].font = H1
PT = PT.sort_values('real')
endp = table(wp, 3, 1, ['Bölüm', 'Oyuncu', 'Gerçek', 'Basit formül', 'Simülatör', 'Simülatör (kalibre)', 'Topluluk', 'Hata (puan)'],
             [[r_.bolum, int(r_.n), r_.real, r_.formul3, r_.sim, r_.sim_kal, r_.topluluk, None] for r_ in PT.itertuples()],
             ['', '0', '0%', '0%', '0%', '0%', '0%', '0.0'])
for rr in range(4, endp):
    wp.cell(rr, 8, f'=ABS(G{rr}-C{rr})*100').number_format = '0.0'
wp.cell(endp, 7, 'Ortalama').font = H2
wp.cell(endp, 8, f'=AVERAGE(H4:H{endp - 1})').number_format = '0.0'
sc = ScatterChart(); chart_style(sc, 'Gerçek vs simülatör (her nokta bir bölüm)', 'simülatör tahmini', 'gerçek')
s1 = Series(Reference(wp, min_col=3, min_row=4, max_row=endp - 1), Reference(wp, min_col=6, min_row=4, max_row=endp - 1), title='bölümler')
s1.marker.symbol = 'circle'; s1.graphicalProperties.line.noFill = True
sc.series.append(s1); sc.x_axis.scaling.min = 0; sc.x_axis.scaling.max = 1; sc.y_axis.scaling.min = 0; sc.y_axis.scaling.max = 1
sc.legend = None
wp.add_chart(sc, 'K3')

# ===================================================================== 7. sl100 tahmini
wsl = wb.create_sheet('sl100 tahmini')
wsl['A1'] = 'Canlı 100 bölüm: yeni sistemin tahmini (oyuna bir şey yazılmadı)'; wsl['A1'].font = H1
wsl['A2'] = ('Rol hedefleri (PM_82): hard ve veryhard düşük, breather yüksek olmalı. Kırmızı = rolüyle çelişen bölüm. '
             'Kontrol et: veryhard ama tahmin ≥ %45, normal ama ≤ %30, breather ama ≤ %60.'); wsl['A2'].font = TXT
cols = ['slot', 'id', 'role', 'pieces', 'timer', 'bombs', 'slack_min', 'fuse_min', 'locks', 'chains', 'walls',
        'formul_basit', 'formul_detayli', 'sim', 'sim_kal', 'topluluk', 'bomba_kayip', 'sure_kayip', 'yakin_kacis', 'aha', 'ezber']
hdr = ['Slot', 'Bölüm', 'Rol', 'Parça', 'Süre', 'Bomba', 'En dar pay', 'En kısa fitil', 'Kilit', 'Zincir', 'Duvar',
       'Basit formül', 'Detaylı formül', 'Simülatör', 'Sim. kalibre', 'Topluluk', 'Bombadan kayıp', 'Süreden kayıp', 'Yakın kaçış', 'Aha/oyun', 'Ezber']
fmt = ['0', '', '', '0', '0', '0', '0', '0', '0', '0', '0', '0%', '0%', '0%', '0%', '0%', '0%', '0%', '0%', '0.0', '0.00']
SL2 = SL[cols].copy()
endsl = table(wsl, 4, 1, hdr, [[None if (isinstance(v, float) and np.isnan(v)) else v for v in row] for row in SL2.values.tolist()], fmt)
for j in range(len(hdr)):
    wsl.column_dimensions[get_column_letter(1 + j)].width = 11
RED = PatternFill('solid', fgColor='F4C7C3')
for i, row in enumerate(SL2.itertuples()):
    p = row.topluluk
    bad = (row.role == 'veryhard' and p >= 0.45) or (row.role == 'hard' and p >= 0.6) or \
          (row.role == 'normal' and p <= 0.3) or (row.role == 'breather' and p <= 0.6)
    if bad:
        for j in range(len(hdr)):
            wsl.cell(5 + i, 1 + j).fill = RED
wsl.freeze_panes = 'D5'

# ===================================================================== 8. Üretici deneyi
wg = wb.create_sheet('Üretici deneyi')
wg['A1'] = 'Ödül-ceza ile bölüm üretimi (hedef: ilk deneme kazanma %40)'; wg['A1'].font = H1
for col, w in zip('ABCDEFGHIJKL', [26, 12, 12, 12, 12, 12, 12, 12, 12, 12, 12, 40]):
    wg.column_dimensions[col].width = w
r = 3
wg.cell(r, 1, 'Ödül terimleri (ağırlık)').font = H2
from rsmodel.generator import REWARD_V1
TERM = {'hedef': 'zorluk hedefe yakın (+)', 'yakin_kacis': 'son saniyede kazanma (+)', 'az_kalmisti': 'az kala kaybetme (+)',
        'aha': 'çok parça varken tek doğru parça (+)', 'erken_olum': 'ilk çeyrekte ölüm (−)', 'ezber': 'hep aynı yerde ölüm (−)',
        'sikici': 'hiç dar an yok (−)', 'cesitlilik': 'başka bölümlere benzerlik (−)'}
r = table(wg, r + 1, 1, ['Terim', 'Ağırlık', 'Anlamı'], [[k, v, TERM[k]] for k, v in REWARD_V1.items()], ['', '0.0', ''])
wg.cell(r, 1, 'v1: terimler toplanır. v3: keyif terimleri "hedef" ile çarpılır (zorluk tutmuyorsa heyecan puanı da yok).').font = GRAY
r += 2


def gen_table(title, run, r):
    wg.cell(r, 1, title).font = H2
    rows_ = [[t['base'], t['R60'], t['R300'], t['win60'], t['win300'], t['bombs'], t['nails'], t['walls'], t['timer']] for t in run['top']]
    r = table(wg, r + 1, 1, ['Taban tahta', 'Ödül (60 oyun)', 'Ödül (300 oyun)', 'Kazanma (60)', 'Kazanma (300)', 'Bomba', 'Kilit', 'Duvar', 'Süre'],
              rows_, ['', '0.00', '0.00', '0%', '0%', '0', '0', '0', '0'])
    wg.cell(r, 1, f'En iyi 8 adayın çeşitliliği: {run["diversity_top8"]}').font = GRAY
    return r + 2


r = gen_table('Deneme 1 (ödül v1, çeşitlilik cezası var): ÖDÜL KANDIRILDI, kazanma %61–96, hedef %40', G1['B_cesitlilikli'], r)
r = gen_table('Deneme 1 (ödül v1, çeşitlilik yok): şanslı kazanan, 60 oyunda 4,35 → 300 oyunda 1,36', G1['A_cesitliliksiz'], r)
r = gen_table('Deneme 2 (ödül v3, çeşitlilik yok): hedef tuttu ama 8 adayın 8\'i aynı tahta (erken yakınsama)', G3['A_cesitliliksiz'], r)
r = gen_table('Deneme 2 (ödül v3, benzerlik cezası): biraz daha çeşitli, ama yine tek tahta ve kalite düştü', G3['B_cesitlilikli'], r)
if GI:
    wg.cell(r, 1, f'Deneme 3 (ödül v3 + ada modeli): her tahta kendi adasında; çeşitlilik {GI["diversity"]}').font = H2
    rows_ = [[x['raw']['id'], x['island'], x['R300'], x['win300'], x['bombs'], x['nails'], x['walls'], x['timer'],
              x['stats'].get('near_win'), x['stats'].get('aha')] for x in GI['islands']]
    r = table(wg, r + 1, 1, ['Deneme bölümü', 'Taban tahta', 'Ödül (300)', 'Kazanma (300)', 'Bomba', 'Kilit', 'Duvar', 'Süre', 'Yakın kaçış', 'Aha/oyun'],
              rows_, ['', '', '0.00', '0%', '0', '0', '0', '0', '0%', '0.0']) + 1
# nesil geçmişi grafiği (v3 A)
h = G3['A_cesitliliksiz']['history']
top = r + 1
wg.cell(r, 1, 'Deneme 2 (çeşitlilik yok): nesil nesil').font = H2
endh = table(wg, top, 1, ['Nesil', 'En iyi ödül', 'Ortalama ödül', 'Ort. kazanma', 'Çeşitlilik'],
             [[x['gen'], x['best'], x['mean'], x['win_mean'], x['diversity']] for x in h], ['0', '0.00', '0.00', '0%', '0.00'])
ch4 = LineChart(); chart_style(ch4, 'Ödül artarken çeşitlilik düşüyor (tek tarife çöküş)', 'nesil', 'değer')
ch4.add_data(Reference(wg, min_col=2, max_col=3, min_row=top, max_row=endh - 1), titles_from_data=True)
ch4.add_data(Reference(wg, min_col=5, max_col=5, min_row=top, max_row=endh - 1), titles_from_data=True)
ch4.set_categories(Reference(wg, min_col=1, min_row=top + 1, max_row=endh - 1))
wg.add_chart(ch4, f'G{top}')

for wsx in wb.worksheets:
    wsx.sheet_view.showGridLines = False
wb.calculation.fullCalcOnLoad = True
wb.save('out/RS_Zorluk_Modeli.xlsx')
print('kaydedildi')
