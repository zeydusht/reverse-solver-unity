"""Iki uretim deneyi: odul fonksiyonunda cesitlilik cezasi KAPALI vs ACIK.

A: odul_v1 (cesitlilik yok)  -> model odulu en kolay yoldan toplar mi? (reward hacking)
B: odul_v2 (cesitlilik var)  -> fitness sharing ile farkli tarzlar korunur mu?
Sonra en iyi adaylar 300 oyunla yeniden olculur ("sansli kazanan" kontrolu).
"""
import json, sys, time
import numpy as np
from rsmodel.generator import REWARD_V1, REWARD_V3, evolve, evaluate, signature, Genome
from rsmodel.engine import Level

POP = int(sys.argv[1]) if len(sys.argv) > 1 else 20
GENS = int(sys.argv[2]) if len(sys.argv) > 2 else 14
TARGET = 0.40
raw = json.load(open('../../Assets/_Game/Levels/sl100.json'))
seeds = [d for d in raw['levels'] if 36 <= len(json.loads(d['pieces']) if isinstance(d['pieces'], str) else d['pieces']) <= 49
         and d['w'] * d['h'] <= 49]
W = json.load(open('out/choice_linear_final.json'))['w']
tp = json.load(open('out/time_params.json'))
card = dict(bombs=(1, 3), nails=(0, 3), walls=(0, 4), spm=(1.2, 2.6))
base_ids = [b['id'] for b in seeds]
archive = [signature(Level(d), base_ids) for d in raw['levels']]
VER = sys.argv[3] if len(sys.argv) > 3 else 'v3'

runs = {}
for name, cw, arch in [('A_cesitliliksiz', 0.0, None), ('B_cesitlilikli', 1.0, archive)]:
    w = dict(REWARD_V3 if VER == 'v3' else REWARD_V1, cesitlilik=cw)
    t0 = time.time()
    final, hist = evolve(seeds, card, W, tp, TARGET, w, pop=POP, gens=GENS, n_games=60, seed=116,
                         log=lambda r: print(name, r, flush=True), archive_sigs=arch, reeval=(VER == 'v3'))
    # sansli kazanan kontrolu: en iyi 8 aday 300 oyunla yeniden
    top = []
    for R60, g, e in final[:8]:
        e300 = evaluate(g, W, tp, TARGET, w, n_games=300, seed=999, base_ids=base_ids)
        top.append(dict(R60=round(R60, 3), R300=round(e300['R'], 3) if e300 else None,
                        win60=round(e['stats']['win'], 3), win300=round(e300['stats']['win'], 3) if e300 else None,
                        center=e['center'], bombs=len(g.bombs), nails=len(g.nails),
                        walls=sum(len(v) for v in g.sealed.values()), timer=g.timer, base=g.base['id'],
                        terms={k: round(v, 3) for k, v in (e300 or e)['terms'].items()},
                        stats={k: round(v, 3) for k, v in (e300 or e)['stats'].items()},
                        raw=g.to_raw()))
    sigs = [signature(Level(t['raw']), base_ids) for t in top]
    div = float(np.mean([np.linalg.norm(a - b) for i, a in enumerate(sigs) for b in sigs[i + 1:]]))
    runs[name] = dict(history=hist, top=top, diversity_top8=round(div, 3), minutes=round((time.time() - t0) / 60, 1))
    print(name, 'bitti', runs[name]['minutes'], 'dk, cesitlilik', round(div, 3), flush=True)
json.dump(runs, open(f'out/gen_runs_{VER}.json', 'w'), indent=1, default=str)
print('TAMAM')
