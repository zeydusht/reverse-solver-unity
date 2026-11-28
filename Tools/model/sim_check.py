import json, sys, time
import numpy as np, pandas as pd
from rsmodel.engine import load_set
from rsmodel.sim import simulate
W = json.load(open('out/policy_aug_final.json'))['w']
tp = json.load(open('out/time_params.json'))
Ls = {L.id: L for L in load_set('../../Assets/_Game/Levels/redesign.json')}
A = pd.read_csv('../../docs/analiz/v2/replay_pt1.csv')
boost = set(open('data/booster_rows.txt').read().strip().split(','))
A = A[(A.result != 'quit') & (~A.row_id.isin(boost)) & (A.attempt == 1)]
real = A.groupby('level_id').result.agg(lambda r: (r == 'win').mean())
n = int(sys.argv[1]) if len(sys.argv) > 1 else 100
rows = []
t0 = time.time()
for lid, L in Ls.items():
    r = simulate(L, W, tp, n_games=n, seed=1, speed_sd=tp['speed_sd'], slot=L.lv)
    rows.append(dict(level=lid, real=real.get(lid), **r))
df = pd.DataFrame(rows)
print(df[['level', 'real', 'win', 'bomb', 'time', 'near_win', 'aha', 'death_conc']].round(2).to_string())
print('MAE', round((df.real - df.win).abs().mean() * 100, 1), 'corr', round(df.real.corr(df.win), 3), round(time.time() - t0), 's')
df.to_csv('out/sim_check_insample.csv', index=False)
