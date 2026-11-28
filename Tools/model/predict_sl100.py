"""Canli oyundaki 100 bolumu (sl100) yeni sistemle puanla. Oyuna hicbir sey yazilmaz."""
import json
import numpy as np, pandas as pd
from rsmodel.engine import load_set
from rsmodel.levelfeat import design_features, formula_inputs
from rsmodel.sim import simulate
from formula import fit, D, LF
from rsmodel.levelfeat import FORMULA_FEATS

CORE = ['bomba_sikiligi', 'erken_bomba', 'sure_bollugu']
OBS6 = CORE + ['kilit', 'zincir', 'duvar']
models = {}
for name, cols, lam in [('basit', CORE, 0.3), ('engelli', OBS6, 0.3), ('detayli', FORMULA_FEATS, 10.0)]:
    m = fit(D, cols, lam)
    b0, b, learn = m.raw_coefs(cols)
    models[name] = dict(cols=cols, lam=lam, b0=float(b0), b={k: float(v) for k, v in b.items()}, learn=float(learn))
json.dump(models, open('out/formula_models.json', 'w'), indent=1)

W = json.load(open('out/policy_aug_final.json'))['w']
tp = json.load(open('out/time_params.json'))
sv = pd.read_csv('out/sim_cv_levels.csv')
sv = sv[sv.model == 'aug']
a, b = float(sv.a.mean()), float(sv.b.mean())   # kalibrasyon (katlarin ortalamasi)
lg = lambda p: np.log((p + 0.02) / (1.02 - p))
sg = lambda z: 1 / (1 + np.exp(-z))
rows = []
for L in load_set('../../Assets/_Game/Levels/sl100.json'):
    d = design_features(L, n_rand=40)
    fi = formula_inputs(d)
    st = simulate(L, W, tp, n_games=150, seed=7, slot=L.lv)
    r = dict(slot=L.lv, id=L.id, role=L.role, hard=L.raw.get('hard'), pieces=L.n, timer=L.timer, bombs=d['bombs'],
             slack_min=d['slack_min'] if d['bombs'] else None, fuse_min=d['fuse_min'] if d['bombs'] else None,
             locks=d['locks'], chains=d['chains'], walls=d['walls'])
    for name, m in models.items():
        z = m['b0'] + sum(m['b'][c] * fi[c] for c in m['cols'])
        r['formul_' + name] = float(sg(z))
    r['sim'] = st['win']
    r['sim_kal'] = float(sg(a + b * lg(st['win'])))
    r['topluluk'] = 0.5 * r['formul_basit'] + 0.5 * r['sim_kal']
    r.update({'bomba_kayip': st['bomb'], 'sure_kayip': st['time'], 'yakin_kacis': st['near_win'], 'aha': st['aha'],
              'ezber': st['death_conc']})
    rows.append(r)
df = pd.DataFrame(rows).sort_values('slot')
df.to_csv('out/sl100_predictions.csv', index=False)
print(df[['slot', 'id', 'role', 'formul_basit', 'sim_kal', 'topluluk']].round(2).to_string())
