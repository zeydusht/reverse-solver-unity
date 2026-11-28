"""Sure modeli + oyuncu farki (beta = dikkat/keskinlik, speed = hiz)."""
import json, pickle
import numpy as np, pandas as pd
from rsmodel.features import CTX_FEATS
s = pd.read_csv('data/steps.csv')
s = s[s.step > 1].copy()
s['ldt'] = np.log(s.dt_ms.clip(100, 20000))
cols = CTX_FEATS
Xm = np.column_stack([np.ones(len(s))] + [s[c].values for c in cols])
b = np.linalg.lstsq(Xm, s.ldt.values, rcond=None)[0]
r = s.ldt.values - Xm @ b
s['r'] = r
g = s.groupby('player').r.agg(['mean', 'size'])
within = s.r - s.player.map(g['mean'])
sig_w = within.std()
# kismi havuzlama (empirical Bayes): az hamlesi olan oyuncunun farki 0'a cekilir
var_b = max(g['mean'].var() - (sig_w ** 2 / g['size']).mean(), 1e-4)
speed_sd = float(np.sqrt(var_b))
tp = dict(b0=float(b[0]), b={c: float(v) for c, v in zip(cols, b[1:])}, sigma=float(sig_w), speed_sd=speed_sd)
print(json.dumps(tp, indent=1))
# oyuncu basina beta (secim keskinligi): softmax(beta * w.f) icin en iyi beta
W = np.array(json.load(open('out/choice_linear_final.json'))['w'])
C = pickle.load(open('data/choices.pkl', 'rb'))
by = {}
for c in C:
    sc = np.array(c['feats']) @ W
    by.setdefault(c['player'], []).append((sc, c['chosen']))
betas, ns = [], []
grid = np.exp(np.linspace(-1.5, 1.5, 61))
for p, L in by.items():
    ll = []
    for bt in grid:
        t = 0
        for sc, ch in L:
            z = bt * sc; z = z - z.max()
            t += z[ch] - np.log(np.exp(z).sum())
        ll.append(t)
    betas.append(np.log(grid[int(np.argmax(ll))])); ns.append(len(L))
betas = np.array(betas); ns = np.array(ns)
beta_mu = float(np.average(betas, weights=ns))
beta_sd = float(np.sqrt(max(np.average((betas - beta_mu) ** 2, weights=ns) - 0.01, 1e-4)))
tp['beta_mu'] = beta_mu; tp['beta_sd'] = beta_sd
tp['player_betas'] = {p: float(b) for p, b in zip(by, betas)}
print('beta log ort', round(beta_mu, 3), 'sapma', round(beta_sd, 3), 'oyuncu', len(betas))
json.dump(tp, open('out/time_params.json', 'w'), indent=1)
