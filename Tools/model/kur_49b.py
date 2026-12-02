"""49: duvarla derinlestirme. En derin parcanin kazisini artiran seritleri acgozlu sec (en cok 4 duvar), sonra fitil = kazi + G."""
import json, time, copy
import numpy as np
from rsmodel.engine import Level
from rsmodel.generator import Genome, strip, geometric_ok
from rsmodel.usta import en_kisa_kazi
import run_gen3 as G

slot = 49
base = G.BYSLOT[slot]; role = base['role']
rng = np.random.default_rng(491)
L0 = Level(strip(base))
adaylar = sorted(((en_kisa_kazi(L0, p, L0.full_mask(), 20000)[1], p) for p in range(L0.n) if len(L0.pieces[p]) == 1), reverse=True)[:5]
t0 = time.time()
en_iyi = []
for need0, p in adaylar:
    g = Genome(strip(base), timer=int(round(L0.n * 1.95)))
    need = need0
    for adim in range(4):
        L = g.level()
        best = None
        for side in 'UDLR':
            nmax = L.w if side in 'UD' else L.h
            for ln in range(nmax):
                if ln in g.sealed.get(side, []):
                    continue
                g2 = g.copy(); g2.sealed.setdefault(side, []).append(ln)
                L2 = g2.level()
                if not geometric_ok(L2):
                    continue
                n2 = en_kisa_kazi(L2, p, L2.full_mask(), 8000)[1]
                if n2 < 10 ** 6 and n2 > need and (best is None or n2 > best[0]):
                    best = (n2, side, ln)
        if best is None:
            break
        need = best[0]; g.sealed.setdefault(best[1], []).append(best[2])
    for pay in (0, 1):
        g3 = g.copy(); g3.bombs = {p: need + pay}
        e = G.degerlendir(g3, slot, role, 120, int(rng.integers(1e9)))
        if e is None:
            continue
        g4, e4 = G.onar(g3, e, slot, role, rng)
        print(p, 'kazi', need0, '->', need, 'duvar', {k: v for k, v in g4.sealed.items() if v}, 'pay', pay, '| G', e4['G'], 'p %.3f' % e4['p'],
              'ihlal', list(e4['ihlal']), 'kayip_kalan', e4['hikaye'].get('kayip_kalan'), '%.0fs' % (time.time() - t0), flush=True)
        en_iyi.append((len(e4['ihlal']), -abs(e4['p'] - 0.25), g4, e4))
uygun = sorted([s for s in en_iyi if s[0] == 0], key=lambda t: t[1], reverse=True)
if uygun:
    g = uygun[0][2]
    e4 = G.degerlendir(g, slot, role, 400, 177_700 + slot)
    eb = G.degerlendir(g, slot, role, 400, 199_700 + slot)
    if not eb['ihlal']:
        r = json.load(open(f'{G.OUT}/slot049_c.json'))
        r['adaylar'] = [dict(R_secim=round(e4['R'], 3), p_secim=round(e4['p'], 3), R=round(eb['R'], 3), p=round(eb['p'], 3), ihlal=eb['ihlal'],
                             G=eb['G'], pay={str(k): v for k, v in eb['pay'].items()}, dar=eb['dar'], usta_kz=round(eb['usta_kz'], 3),
                             egri=eb['egri'], ablasyon=eb['ablasyon'], terms={k: round(v, 3) for k, v in eb['terms'].items()},
                             stats={k: round(v, 3) for k, v in eb['stats'].items()}, bombs=len(g.bombs), nails=len(g.nails),
                             walls=sum(len(v) for v in g.sealed.values()), timer=int(g.timer), raw=g.to_raw('G3S049'), kurucu='duvarla_derin')] + r['adaylar']
        json.dump(r, open(f'{G.OUT}/slot049_c.json', 'w'), default=lambda o: o.item() if hasattr(o, 'item') else str(o))
    print('SECIM: G', eb['G'], 'p', eb['p'], 'ihlal', eb['ihlal'])
else:
    print('uygun yok')
