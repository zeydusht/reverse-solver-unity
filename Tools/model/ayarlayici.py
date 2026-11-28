"""Zorluk ayarlayici: rolune uymayan bolume EN KUCUK duzeltme (oyuna uygulanmaz, oneridir).

Girdi: out/v4/sl100_tahmin.csv (v3 satirlari; 'kesin kolay' / 'kesin zor').
Denenen degisiklikler, kucukten buyuge:
  cok kolaysa: sure x0.85 / x0.7 / x0.55, butun fitiller -1 / -2 / -3 / -4
  cok zorsa  : sure x1.15 / x1.3 / x1.5,  butun fitiller +1 / +2 / +3
Her aday v3 botlariyla 240 kez oynanir, v3 kalibrasyonu + kayma (mu) ile tahmine cevrilir.
Fitil azaltilinca bolumun kayitli cozumu hala kazaniyor mu diye bakilir (cozulemez bolum onerilmez).
Bandin ORTASINA en yakin dusen en kucuk degisiklik secilir.

Oncelik:
  1 = rol celiskisi (zor / cok zor ama kolay; normal ama cok zor). Soft launch'tan once bakilmali.
  2 = normal / kombo ama kolay. Once soft launch'ta olc: pt1 arkadas grubuydu, magaza oyuncusu daha zayif olabilir.
Kullanim: python ayarlayici.py
"""
import copy, json, math
import numpy as np, pandas as pd
from scipy.special import expit, logit
from rsmodel.engine import load_set, Session
from rsmodel.sim import simulate
from rsmodel.hedef import bant

OUT = 'out/v4'
W = np.array(json.load(open('out/policy_aug_final.json'))['w'])
tp = json.load(open('out/time_params.json'))
B = json.load(open(f'{OUT}/belirsizlik.json'))['v3_aug']
T = pd.read_csv(f'{OUT}/sl100_tahmin.csv')
T = T[T.model == 'v3'].set_index('level_id')
SL = {L.id: L for L in load_set('../../Assets/_Game/Levels/sl100.json')}
ham = pd.read_csv(f'{OUT}/sl100_v3_ham.csv')
A, Bk = float(ham.kal_a.iloc[0]), float(ham.kal_b.iloc[0])
lg = lambda p: np.log((p + 0.02) / (1.02 - p))
sg = lambda z: 1 / (1 + np.exp(-z))


def tahmin(win_ham):
    c = sg(A + Bk * lg(win_ham))
    return float(expit(logit(np.clip(c, 0.01, 0.99)) + B['mu']))


def cozum_kazaniyor(L):
    s = Session(L)
    for p, d in L.solution:
        s.try_exit(p, d)
        if s.outcome: break
    return s.outcome == 'win'


def varyant(L, sure=1.0, fitil=0):
    V = copy.copy(L)
    V.timer = max(10, int(round(L.timer * sure)))
    V.bombs = {k: max(1, v + fitil) for k, v in L.bombs.items()}
    return V


def adaylar(kolay, bombali):
    if kolay:
        s = [('sure', f) for f in (0.85, 0.7, 0.55)]
        f = [('fitil', d) for d in (-1, -2, -3, -4)] if bombali else []
    else:
        s = [('sure', f) for f in (1.15, 1.3, 1.5)]
        f = [('fitil', d) for d in (1, 2, 3)] if bombali else []
    out = []
    for i in range(max(len(s), len(f))):     # kucukten buyuge, sure ve fitil sirayla
        if i < len(f): out.append(f[i])
        if i < len(s): out.append(s[i])
    return out


def main():
    hedef = T[T.durum.isin(['kesin kolay', 'kesin zor'])]
    rows = []
    for j, (lid, r) in enumerate(hedef.iterrows()):
        L = SL[lid]
        alt, ust, _, _ = bant(L.role, L.lv)
        orta = (alt + ust) / 2
        kolay = r.durum == 'kesin kolay'
        oncelik = 1 if (L.role in ('hard', 'veryhard') and kolay) or (not kolay) else 2
        en_iyi = None
        for tur, deg in adaylar(kolay, bool(L.bombs)):
            V = varyant(L, sure=deg if tur == 'sure' else 1.0, fitil=deg if tur == 'fitil' else 0)
            if tur == 'fitil' and not cozum_kazaniyor(V):
                continue
            st = simulate(V, W, tp, n_games=240, seed=7000 + j, slot=L.lv)
            p = tahmin(st['win'])
            kayit = dict(tur=tur, deger=deg, p=p, bomba=st['bomb'], sure_kaybi=st['time'],
                         yeni_sure=V.timer, yeni_fitil=dict(V.bombs) if L.bombs else None)
            if en_iyi is None or abs(p - orta) < abs(en_iyi['p'] - orta):
                en_iyi = kayit
            if alt <= p <= ust:
                en_iyi = kayit
                break
        rows.append(dict(oncelik=oncelik, slot=L.lv, level_id=lid, level_version=L.version, role=L.role,
                         hedef=f'%{alt*100:.0f}-{ust*100:.0f}', simdi=round(r.p_win1, 3),
                         simdi_aralik=f'%{r.p_win1_lo*100:.0f}-{r.p_win1_hi*100:.0f}', durum=r.durum,
                         sure_simdi=L.timer, fitil_simdi=dict(L.bombs) if L.bombs else None,
                         oneri=None if en_iyi is None else (f"sure {L.timer}->{en_iyi['yeni_sure']} sn" if en_iyi['tur'] == 'sure'
                                                            else f"butun fitiller {en_iyi['deger']:+d}"),
                         sonra=None if en_iyi is None else round(en_iyi['p'], 3),
                         banda_girdi=bool(en_iyi and alt <= en_iyi['p'] <= ust),
                         sonra_bomba_kaybi=None if en_iyi is None else round(en_iyi['bomba'], 2),
                         sonra_sure_kaybi=None if en_iyi is None else round(en_iyi['sure_kaybi'], 2)))
        print(lid, L.role, rows[-1]['simdi'], '->', rows[-1]['oneri'], rows[-1]['sonra'], flush=True)
    d = pd.DataFrame(rows).sort_values(['oncelik', 'slot'])
    d.to_csv(f'{OUT}/ayar_onerileri.csv', index=False)
    print(d[['oncelik', 'slot', 'level_id', 'role', 'hedef', 'simdi', 'oneri', 'sonra', 'banda_girdi']].to_string(index=False))


if __name__ == '__main__':
    main()
