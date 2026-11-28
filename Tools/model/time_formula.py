"""Sure formulu: "Bu bolumu bitirmek kac saniye surer?"

Kazanilan denemelerde cikis basina saniye (ilk hamleden sonra saat calisir).
log(sn/cikis) = c0 + c1*kilit + c2*zincir + c3*duvar + c4*dar_an + c5*ln(parca) + oyuncu hizi
Sonra toplam sure = parca * sn/cikis; oyuncular arasi yayilim log-normal.
"""
import json
import numpy as np, pandas as pd

S = pd.read_csv('data/steps.csv')
LF = pd.read_csv('out/pt1_design_features.csv')
A = pd.read_csv('../../docs/analiz/v2/replay_pt1.csv')
win_rows = set(A[A.result == 'win'].row_id)
T = S[S.row_id.isin(win_rows) & (S.step > 1)].groupby(['row_id', 'player', 'level', 'attempt']).agg(
    ms=('dt_ms', lambda x: x.clip(upper=20000).sum()), exits=('step', 'size')).reset_index()
T = T.merge(LF.drop(columns=['level']).rename(columns={'level_id': 'level'}), on='level')
T = T[T.exits >= 3]
T['y'] = np.log(T.ms / 1000 / T.exits)
T['kilit'] = T.locks / 4
T['zincir'] = T.chains / 4
T['duvar'] = T.walls / 4
T['dar_an'] = T.narrow_frac
T['parca_log'] = np.log(T.pieces)
T['ln_att'] = np.log(T.attempt)
cols = ['kilit', 'zincir', 'duvar', 'dar_an', 'parca_log', 'ln_att']
players = sorted(T.player.unique())
P = np.zeros((len(T), len(players)))
P[np.arange(len(T)), T.player.map({p: i for i, p in enumerate(players)})] = 1
X = np.column_stack([np.ones(len(T)), T[cols].values, P])
pen = np.r_[0, np.full(len(cols), 0.1), np.full(len(players), 2.0)]
b = np.linalg.solve(X.T @ X + np.diag(pen), X.T @ T.y.values)
res = T.y.values - X @ b
coef = dict(zip(cols, b[1:1 + len(cols)]))
spread = float(np.std(res))      # ayni bolumde oyuncudan oyuncuya / denemeden denemeye yayilim
player_sd = float(np.std(b[1 + len(cols):]))
total_sd = float(np.sqrt(spread ** 2 + player_sd ** 2))
# bolum-disarida sinav
errs = []
for lv in T.level.unique():
    te = (T.level == lv).values
    bb = np.linalg.solve(X[~te].T @ X[~te] + np.diag(pen), X[~te].T @ T.y.values[~te])
    pred = (X[te][:, :1 + len(cols)] @ bb[:1 + len(cols)]).mean()
    errs.append(abs(np.exp(pred) - np.exp(T.y.values[te].mean())) / np.exp(T.y.values[te].mean()))
out = dict(c0=float(b[0]), b={k: float(v) for k, v in coef.items()}, sd_attempt=spread, sd_player=player_sd,
           sd_total=total_sd, n_attempts=int(len(T)), loo_rel_err=float(np.mean(errs)),
           yuzde_etki={k: round((np.exp(v / 4 if k in ('kilit', 'zincir', 'duvar') else v) - 1) * 100, 1) for k, v in coef.items()})
print(json.dumps(out, indent=1))
json.dump(out, open('out/time_formula.json', 'w'), indent=1)
