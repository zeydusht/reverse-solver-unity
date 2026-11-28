"""Butun zincirin durust sinavi: botlar hic gormedikleri bolumlerin zorlugunu tahmin edebiliyor mu?

Her katta (8 bolum disarida):
  1) secim beyni yalnizca diger 32 bolumun hamleleriyle egitilir
  2) botlar 40 bolumu de oynar (Monte Carlo)
  3) kalibrasyon (2 sayi) yalnizca egitim bolumlerinde ayarlanir: logit(gercek) = a + b*logit(sim)
  4) disaridaki 8 bolum icin tahmin -> gercekle karsilastirma
"""
import json, pickle, sys, time
import numpy as np, pandas as pd
from rsmodel.engine import load_set
from rsmodel.policy import augment, fit_linear, nll_linear
from rsmodel.sim import simulate

NG = int(sys.argv[1]) if len(sys.argv) > 1 else 150
tp = json.load(open('out/time_params.json'))
Ls = {L.id: L for L in load_set('../../Assets/_Game/Levels/redesign.json')}
slot = {L.id: L.lv for L in Ls.values()}
C = pickle.load(open('data/choices.pkl', 'rb'))
LEV = np.array([c['level'] for c in C])
dec_plain = [(np.asarray(c['feats'], float), c['chosen']) for c in C]
dec_aug = [(augment(c['feats'], slot[c['level']], c['attempt']), c['chosen']) for c in C]

A = pd.read_csv('../../docs/analiz/v2/replay_pt1.csv')
boost = set(open('data/booster_rows.txt').read().strip().split(','))
A1 = A[(A.result != 'quit') & (~A.row_id.isin(boost)) & (A.attempt == 1)]
real = A1.groupby('level_id').result.agg(lambda r: (r == 'win').mean())
nreal = A1.groupby('level_id').size()

levels = sorted(set(LEV))
perm = np.random.RandomState(7).permutation(levels)
FOLDS = [set(perm[i::5]) for i in range(5)]
lg = lambda p: np.log((p + 0.02) / (1.02 - p))
sg = lambda z: 1 / (1 + np.exp(-z))

rows = []
nll = {'plain': [], 'aug': [], 'uniform': []}
t0 = time.time()
for fi, te in enumerate(FOLDS):
    tr_idx = [i for i in range(len(C)) if LEV[i] not in te]
    te_idx = [i for i in range(len(C)) if LEV[i] in te]
    W = {}
    for name, dec in [('plain', dec_plain), ('aug', dec_aug)]:
        W[name] = fit_linear([dec[i] for i in tr_idx])
        nll[name].append((nll_linear(W[name], [dec[i] for i in te_idx]), len(te_idx)))
    nll['uniform'].append((float(np.mean([np.log(len(dec_plain[i][0])) for i in te_idx])), len(te_idx)))
    sims = {}
    for name in W:
        sims[name] = {lid: simulate(Ls[lid], W[name], tp, n_games=NG, seed=fi * 100 + 1, slot=slot[lid])['win']
                      for lid in levels}
    for name in W:
        trl = [l for l in levels if l not in te]
        x = np.array([lg(sims[name][l]) for l in trl]); y = np.array([lg(real[l]) for l in trl])
        wts = np.array([nreal[l] for l in trl])
        Xm = np.column_stack([np.ones(len(x)), x])
        ab = np.linalg.lstsq(Xm * np.sqrt(wts)[:, None], y * np.sqrt(wts), rcond=None)[0]
        for l in te:
            rows.append(dict(fold=fi, level=l, slot=slot[l], model=name, real=real[l], n=nreal[l],
                             sim=sims[name][l], calib=float(sg(ab[0] + ab[1] * lg(sims[name][l]))), a=ab[0], b=ab[1]))
    print('kat', fi, 'bitti', round(time.time() - t0), 's', flush=True)

df = pd.DataFrame(rows)
df.to_csv('out/sim_cv_levels.csv', index=False)
summ = {}
for name, g in df.groupby('model'):
    summ[name] = dict(sim_mae=round((g.real - g.sim).abs().mean() * 100, 2),
                      calib_mae=round((g.real - g.calib).abs().mean() * 100, 2),
                      corr=round(g.real.corr(g.sim), 3), spearman=round(g.real.corr(g.sim, method='spearman'), 3))
for k, v in nll.items():
    summ['nll_' + k] = round(sum(a * n for a, n in v) / sum(n for _, n in v), 4)
# ornekleme gurultusu tabani: tahmin kusursuz olsa bile gercek orandaki sans payi
p = df.drop_duplicates('level').real.clip(0.02, 0.98); n = df.drop_duplicates('level').n
summ['noise_floor_mae'] = round(float(np.mean(np.sqrt(2 / np.pi) * np.sqrt(p * (1 - p) / n))) * 100, 2)
print(json.dumps(summ, indent=1))
json.dump(summ, open('out/sim_cv_summary.json', 'w'), indent=1)
