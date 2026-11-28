"""Ada modeli (Eiben & Smith 5.5.6): her taban tahta kendi adasinda evrilir.

Tek nufusta (deney A) butun adaylar tek bir tahtaya cokuyordu (erken yakinsama).
Burada 6 ayri ada var; her adanin en iyisi alinir. Ada icinde de benzerlik cezasi var
(ayni yerlesimin kopyalari cogalmasin). Odul: v3 (hedef bir kapi).
"""
import json, sys, time
import numpy as np
from rsmodel.generator import REWARD_V3, evolve, evaluate, signature
from rsmodel.engine import Level

TARGET = 0.40
POP = int(sys.argv[1]) if len(sys.argv) > 1 else 12
GENS = int(sys.argv[2]) if len(sys.argv) > 2 else 12
raw = json.load(open('../../Assets/_Game/Levels/sl100.json'))
byid = {d['id']: d for d in raw['levels']}
W = json.load(open('out/choice_linear_final.json'))['w']
tp = json.load(open('out/time_params.json'))
card = dict(bombs=(1, 3), nails=(0, 3), walls=(0, 4), spm=(1.2, 2.6))
# farkli boy ve sekilde 6 tahta
ISLANDS = ['S08', 'SL053', 'SL031', 'S38', 'SL027', 'Z04']
w = dict(REWARD_V3, cesitlilik=0.5)
res = []
for k, bid in enumerate(ISLANDS):
    t0 = time.time()
    final, hist = evolve([byid[bid]], card, W, tp, TARGET, w, pop=POP, gens=GENS, n_games=60, seed=200 + k,
                         log=None, reeval=True)
    best = None
    for R, g, e in final[:3]:
        e300 = evaluate(g, W, tp, TARGET, w, n_games=300, seed=999, base_ids=ISLANDS)
        if e300 and (best is None or e300['R'] > best[0]):
            best = (e300['R'], g, e300)
    R, g, e = best
    raw_lv = g.to_raw(f'GEN{k + 1:02d}')
    res.append(dict(island=bid, R300=round(R, 3), win300=round(e['stats']['win'], 3), bombs=len(g.bombs),
                    nails=len(g.nails), walls=sum(len(v) for v in g.sealed.values()), timer=g.timer,
                    terms={a: round(b, 3) for a, b in e['terms'].items()},
                    stats={a: round(b, 3) for a, b in e['stats'].items()},
                    history=hist, raw=raw_lv, minutes=round((time.time() - t0) / 60, 1)))
    print(bid, 'R300', round(R, 2), 'kazanma', round(e['stats']['win'], 2), res[-1]['minutes'], 'dk', flush=True)
sigs = [signature(Level(r['raw']), ISLANDS) for r in res]
div = float(np.mean([np.linalg.norm(a - b) for i, a in enumerate(sigs) for b in sigs[i + 1:]]))
json.dump(dict(islands=res, diversity=round(div, 3)), open('out/gen_islands.json', 'w'), indent=1, default=str)
print('cesitlilik', round(div, 3), 'ortalama R300', round(float(np.mean([r['R300'] for r in res])), 3))
