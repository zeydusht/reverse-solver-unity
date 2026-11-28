"""pt1 oyuncularinin her hamlesini motorda yeniden oynatip egitim verisi uretir.

Cikti: data/choices.pkl  (her satir = bir karar ani: adaylar + secilen)
       data/steps.csv    (her satir = bir cikis: takilma, sure, baglam)
"""
import sys, pickle, time
import pandas as pd
sys.path.insert(0, '.')
from rsmodel.engine import load_set, Session
from rsmodel.features import step_features, CTX_FEATS

levels = {(L.id, L.version): L for L in load_set('../../Assets/_Game/Levels/redesign.json')}
st = pd.read_csv('../../docs/analiz/v2/replay_pt1_steps.csv')
at = pd.read_csv('../../docs/analiz/v2/replay_pt1.csv')
boost = set(open('data/booster_rows.txt').read().strip().split(','))
ok_rows = set(at[(at.replay_ok == 't')].row_id) - boost
meta = at.set_index('row_id')

# oyuncunun o ana kadar oynadigi deneme sayisi (deneyim)
at = at.sort_values(['player', 'row_id'])
choices, steps = [], []
t0 = time.time()
bad = 0
groups = st[st.row_id.isin(ok_rows)].sort_values(['row_id', 'step']).groupby('row_id')
for gi, (rid, g) in enumerate(groups):
    m = meta.loc[rid]
    L = levels.get((m.level_id, int(m.level_version)))
    if L is None:
        continue
    s = Session(L)
    last = None
    for _, r in g.iterrows():
        p = int(r.piece)
        opens, feats, ctx = step_features(s, last, L.n)
        if p not in opens:
            bad += 1
            break
        choices.append(dict(row_id=rid, player=m.player, level=L.id, attempt=int(m.attempt),
                            step=int(r.step), opens=opens, feats=feats,
                            ctx=[ctx[k] for k in CTX_FEATS], chosen=opens.index(p)))
        steps.append(dict(row_id=rid, player=m.player, level=L.id, attempt=int(m.attempt),
                          step=int(r.step), open_n=len(opens), jams=int(r.jams),
                          think_ms=r.think_ms, dt_ms=r.dt_ms, narrow=r.narrow == 't',
                          hidden=r.hidden == 't', limiters=r.limiters if isinstance(r.limiters, str) else '',
                          chosen_on_path=feats[opens.index(p)][1], chosen_bomb=feats[opens.index(p)][0],
                          **ctx))
        s.try_exit(p)
        last = p
        if s.outcome is not None:
            break
    if gi % 200 == 0:
        print(gi, len(choices), 'bad', bad, round(time.time() - t0), 's', flush=True)

pickle.dump(choices, open('data/choices.pkl', 'wb'))
pd.DataFrame(steps).to_csv('data/steps.csv', index=False)
print('done', len(choices), 'decisions, bad', bad, round(time.time() - t0), 's')
