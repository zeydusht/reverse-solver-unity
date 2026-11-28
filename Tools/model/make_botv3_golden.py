"""PM_117: BotV3 (C#) icin altin degerler.

  features : 5 pt1 bolumu x ilk 20 karar ani: acik parcalar, 12 aday ozelligi, 5 baglam ozelligi, secilen parca
             (tohumlu bot oynar; C# ayni hamleleri tekrar oynayip her anda ozellikleri karsilastirir).
  plans    : 40 pt1 bolumunun her bombasi icin plan_dig maskesi (parca listesi) ve cikis sayisi.
  winrate  : 40 pt1 bolumu x N oyun (sim_check ile ayni ayar: tohum 1, beta_sd 0.1, hiz sd time_params).

Cikti: Assets/_Game/Tests/EditMode/Golden/botv3_golden.json
Kullanim: python make_botv3_golden.py [N=400]
"""
import json, sys, math, time
import numpy as np
from rsmodel.engine import load_set, Session
from rsmodel.features import step_features, plan_dig
from rsmodel.sim import Bot, simulate

N = int(sys.argv[1]) if len(sys.argv) > 1 else 400
W = json.load(open('out/policy_aug_final.json'))['w']
tp = json.load(open('out/time_params.json'))
Ls = load_set('../../Assets/_Game/Levels/redesign.json')
from rsmodel.policy import augment


def bits(m):
    return [i for i in range(m.bit_length()) if (m >> i) & 1]


# 5 bolum: bombali + kilitli olanlar once, sonra bombali
pick = [L for L in Ls if L.bombs and L.nails][:3] + [L for L in Ls if L.bombs and not L.nails][:2]
features = []
for k, L in enumerate(pick):
    rng = np.random.default_rng(100 + k)
    bot = Bot(W, tp, beta=1.0, speed=0.0, rng=rng)
    s = Session(L)
    last, steps = None, []
    while s.outcome is None and len(steps) < 20:
        opens, feats, ctx = step_features(s, last, L.n)
        if not opens:
            break
        i = bot.choose(augment(feats, L.lv or 1, 1))
        steps.append(dict(present=bits(s.present), opens=opens, feats=feats, ctx=[ctx[c] for c in
                     ['open_n_log', 'progress', 'bomb_pressure', 'n_bombs_left', 'nails_left']], pick=opens[i]))
        s.try_exit(opens[i])
        last = opens[i]
    features.append(dict(level=L.id, steps=steps))

plans = []
for L in Ls:
    for b in L.bombs:
        m, n = plan_dig(L, b)
        plans.append(dict(level=L.id, bomb=b, plan=bits(m), exits=n))

t0 = time.time()
winrate = []
for L in Ls:
    r = simulate(L, W, tp, n_games=N, seed=1, speed_sd=tp['speed_sd'], slot=L.lv)
    winrate.append(dict(level=L.id, win=r['win'], bomb=r['bomb'], time=r['time'], near_win=r['near_win'], aha=r['aha']))
print('winrate', N, 'games', round(time.time() - t0), 's')

out = dict(source='Tools/model/make_botv3_golden.py', games=N, features=features, plans=plans, winrate=winrate)
json.dump(out, open('../../Assets/_Game/Tests/EditMode/Golden/botv3_golden.json', 'w', encoding='utf-8'), separators=(',', ':'))
print('levels', [f['level'] for f in features], 'steps', sum(len(f['steps']) for f in features), 'plans', len(plans))
