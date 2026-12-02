"""49 icin hedefli tirmanma: kapilardan yalniz R04 (cok zorda ortada en az 5 adimlik tek secenek) kaliyor.
Ucuz olcu (egri_olcu) ile en uzun bogazi buyuten tek degisiklikleri dener (kazi parcasina kilit, serit duvari,
tirnak); iyilesen aday tam kapidan gecerse tutulur. Cikti: out/ortak/slot049_c.json"""
import json, sys, time
import numpy as np
import run_gen3 as G
from rsmodel.engine import Level
from rsmodel.usta import en_kisa_kazi, _bits
from rsmodel.egri import egri_olcu

G.OUT = 'out/ortak'
slot = 49
base = G.BYSLOT[slot]
role = base['role']
tohum = int(sys.argv[1]) if len(sys.argv) > 1 else 1
rng = np.random.default_rng(4900 + tohum)
r0 = json.load(open('out/ortak/slot049.json'))
a0 = r0['adaylar'][0]
g = G.genom(a0['raw'], base)


def bogaz(g):
    eg = egri_olcu(g.level(), seed=slot)
    return -1 if eg is None else eg['en_uzun_bogaz']


best_b = bogaz(g)
print('baslangic bogaz', best_b, flush=True)
t0 = time.time()
kabul = None
sinir = float(sys.argv[2]) if len(sys.argv) > 2 else 900
while time.time() - t0 < sinir:
    L = g.level()
    g2 = g.copy()
    op = rng.choice(['kilit', 'duvar', 'tirnak', 'kilit_sok'])
    if op == 'kilit' and len(g2.nails) < 3 and g2.bombs:
        b = list(g2.bombs)[0]
        kume = [p for p in _bits(en_kisa_kazi(L, b, L.full_mask(), 20000, L.nails)[0] or 0)
                if p != b and len(L.pieces[p]) == 1 and p not in g2.nails]
        if not kume:
            continue
        g2.nails[int(rng.choice(kume))] = int(rng.integers(5, 45))
    elif op == 'kilit_sok' and g2.nails:
        del g2.nails[list(g2.nails)[int(rng.integers(len(g2.nails)))]]
    elif op == 'duvar' and sum(len(v) for v in g2.sealed.values()) < 4:
        side = str(rng.choice(list('UDLR')))
        ln = int(rng.integers(L.w if side in 'UD' else L.h))
        if ln in g2.sealed.get(side, []):
            continue
        g2.sealed.setdefault(side, []).append(ln)
    elif op == 'tirnak':
        if rng.random() < 0.5:
            g2.vflip[(int(rng.integers(L.h)), int(rng.integers(1, L.w)))] = int(rng.choice([-1, 0, 1]))
        else:
            g2.hflip[(int(rng.integers(1, L.h)), int(rng.integers(L.w)))] = int(rng.choice([-1, 0, 1]))
    else:
        continue
    L2 = g2.level()
    from rsmodel.generator import geometric_ok
    if not geometric_ok(L2):
        continue
    # fitili yeni kaziya gore G=0..1 tut
    for b in list(g2.bombs):
        need = en_kisa_kazi(L2, b, L2.full_mask(), 20000, L2.nails)[1]
        if need < 10 ** 6:
            g2.bombs[b] = int(min(L2.n - 1, need + int(rng.integers(0, 2))))
    bb = bogaz(g2)
    if bb < best_b or bb > 10:
        continue
    e = G.degerlendir(g2, slot, role, 120, int(rng.integers(1e9)))
    if e is None:
        continue
    ihlal = set(e['ihlal'])
    if ihlal - {'K7_R04', 'K7_R05'}:
        continue
    g, best_b = g2, bb
    print(f'{time.time() - t0:.0f}s {op} bogaz {bb} ihlal {sorted(ihlal)} p {e["p"]:.3f} G {e["G"]}', flush=True)
    if not ihlal:
        kabul = g
        break
if kabul is not None:
    e4 = G.degerlendir(kabul, slot, role, 400, 177_700 + slot)
    eb = G.degerlendir(kabul, slot, role, 400, 199_700 + slot)
    print('SON: ihlal', eb['ihlal'], 'G', eb['G'], 'p', eb['p'])
    if not eb['ihlal']:
        aday = dict(R_secim=round(e4['R'], 3), p_secim=round(e4['p'], 3), R=round(eb['R'], 3), p=round(eb['p'], 3), ihlal=eb['ihlal'],
                    G=eb['G'], pay={str(k): v for k, v in eb['pay'].items()}, dar=eb['dar'], usta_kz=round(eb['usta_kz'], 3),
                    egri=eb['egri'], ablasyon=eb['ablasyon'], terms={k: round(v, 3) for k, v in eb['terms'].items()},
                    stats={k: round(v, 3) for k, v in eb['stats'].items()}, bombs=len(kabul.bombs), nails=len(kabul.nails),
                    walls=sum(len(v) for v in kabul.sealed.values()), timer=int(kabul.timer), raw=kabul.to_raw('G3S049'), tirmanma=True)
        json.dump(dict(r0, adaylar=[aday]), open(f'out/ortak/slot049_c{tohum}.json', 'w'),
                  default=lambda o: o.item() if hasattr(o, 'item') else str(o))
else:
    print('bulunamadi; en iyi bogaz', best_b)
