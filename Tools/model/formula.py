"""Zeyd'in Excel formulu: tasarimcinin bildigi sayilarla zorluk tahmini.

Girdiler (tasarimci bilir): en dar bomba payi, en kisa fitil, parca sayisi, sure,
kilit / zincir / duvar sayisi. Hepsi motordan da hesaplanir.
Sinav: ic ice (nested) bir-bolum-disarida. Lambda (ceza gucu) her dis katta
YALNIZCA egitim bolumleriyle secilir. Boylece sinav puani iyimser olmaz.
"""
import json
import numpy as np
import pandas as pd
from level_model import PenLogit
from rsmodel.engine import load_set
from rsmodel.levelfeat import design_features, formula_inputs, FORMULA_FEATS

Ls = load_set('../../Assets/_Game/Levels/redesign.json')
rows = []
for L in Ls:
    d = design_features(L, n_rand=60)
    rows.append(dict(level_id=L.id, level_version=L.version, slot=L.lv, **d, **formula_inputs(d)))
LF = pd.DataFrame(rows)
LF.to_csv('out/pt1_design_features.csv', index=False)

A = pd.read_csv('../../docs/analiz/v2/replay_pt1.csv')
boost = set(open('data/booster_rows.txt').read().strip().split(','))
A = A[(A.result != 'quit') & (~A.row_id.isin(boost))].copy()
A['y'] = (A.result == 'win').astype(float)
D = A.merge(LF, on=['level_id', 'level_version'])
D['ln_att'] = np.log(D.attempt)
players = sorted(D.player.unique())
D['pi'] = D.player.map({p: i for i, p in enumerate(players)})
levels = sorted(D.level_id.unique())
NP = len(players)
LAMS = [0.3, 1, 3, 10, 30]


def fit(Dx, cols, lam):
    return PenLogit(lam, 3.0).fit(Dx[cols].values, Dx.ln_att.values, Dx.pi.values, Dx.y.values, NP)


def lolo_pred(Dx, cols, lam):
    pred = np.zeros(len(Dx))
    for lv in Dx.level_id.unique():
        te = (Dx.level_id == lv).values
        m = fit(Dx[~te], cols, lam)
        pred[te] = m.predict(Dx[te][cols].values, Dx[te].ln_att.values, Dx[te].pi.values)
    return pred


def level_mae(Dx, pred):
    d = Dx.assign(p=pred)
    f = d[d.attempt == 1].groupby('level_id').agg(real=('y', 'mean'), pred=('p', 'mean'))
    return (f.real - f.pred).abs().mean() * 100, f


def nested(cols):
    pred = np.zeros(len(D))
    chosen = []
    for lv in levels:
        te = (D.level_id == lv).values
        Dtr = D[~te]
        best = min(LAMS, key=lambda lam: level_mae(Dtr, lolo_pred(Dtr, cols, lam))[0])
        chosen.append(best)
        m = fit(Dtr, cols, best)
        pred[te] = m.predict(D[te][cols].values, D[te].ln_att.values, D[te].pi.values)
    mae, f = level_mae(D, pred)
    return mae, f, chosen


if __name__ == '__main__':
    out = {}
    sets = {
        'cekirdek_3': ['bomba_sikiligi', 'erken_bomba', 'sure_bollugu'],
        'engeller_dahil_6': ['bomba_sikiligi', 'erken_bomba', 'sure_bollugu', 'kilit', 'zincir', 'duvar'],
        'tam_formul_9': FORMULA_FEATS,
    }
    for name, cols in sets.items():
        mae, f, chosen = nested(cols)
        out[name] = dict(nested_mae=round(mae, 2), lam_secimleri=chosen)
        print(name, 'ic ice sinav MAE', round(mae, 2), 'lambda', pd.Series(chosen).value_counts().to_dict(), flush=True)
        f.to_csv(f'out/formula_pred_{name}.csv')
    # son model: tam formul, en sik secilen lambda
    lam = pd.Series(out['tam_formul_9']['lam_secimleri']).mode()[0]
    m = fit(D, FORMULA_FEATS, lam)
    b0, b, learn = m.raw_coefs(FORMULA_FEATS)
    out['final'] = dict(lam=float(lam), b0=float(b0), b={k: float(v) for k, v in b.items()}, ogrenme_ln_deneme=float(learn),
                        oyuncu_beceri_sapmasi=float(np.std(m.w[2 + m.k:])))
    # sabit taban
    f1 = D[D.attempt == 1].groupby('level_id').y.mean()
    out['sabit_taban_mae'] = round(float((f1 - D[D.attempt == 1].y.mean()).abs().mean() * 100), 2)
    print(json.dumps(out['final'], indent=1))
    json.dump(out, open('out/formula.json', 'w'), indent=1)
