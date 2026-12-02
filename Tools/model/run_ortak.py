"""Claude'un ortak calisma (kor test) bolumleri: 49, 51, 52, 54, 59. gen3 uretici + duvar_derin operatoru.
ChatGPT ile ayni kurallar ve ayni hakem (kit/RS_ortak_calisma/model/hakem.py). Cikti: out/ortak/slotNNN.json"""
import json, os, sys, time
import numpy as np
from multiprocessing import Pool
import run_gen3 as G
from rsmodel.engine import Level
from rsmodel.generator import Genome, strip
from rsmodel.usta import en_kisa_kazi

G.OUT = 'out/ortak'
os.makedirs(G.OUT, exist_ok=True)
for rol in ('normal', 'combo', 'hard', 'veryhard'):                 # 51-60 Muhurlu Salon: duvar serbest, kilit sart degil
    G.KART[rol] = dict(G.KART[rol], nails=(0, 2), walls=(0, 4))


def tohum49():
    base = G.BYSLOT[49]; L0 = Level(strip(base))
    g = Genome(strip(base), timer=int(round(L0.n * 1.95))); g.sealed = {'L': [4], 'U': [4]}
    L = g.level(); g.bombs = {34: en_kisa_kazi(L, 34, L.full_mask(), 20000)[1]}
    return [dict(raw=g.to_raw('G3S049'))]


def is_(args):
    slot, pop, gens = args[:3]
    ek = args[3] if len(args) > 3 else ''
    f = f'{G.OUT}/slot{slot:03d}{ek}.json'
    if os.path.exists(f):
        return slot, 'vardi'
    t0 = time.time()
    onceki = tohum49() if slot == 49 else None
    if ek:                                                      # ikinci tur: zor bolumde ortalama oyuncu bandi agir
        G.ZOR_BANT_AGIR = True
        onceki = (onceki or []) + json.load(open(f'{G.OUT}/slot{slot:03d}.json'))['adaylar']
    r = G.evrim(slot, pop, gens, 12000 if ek else 11000, onceki)
    r['dakika'] = round((time.time() - t0) / 60, 2)
    json.dump(r, open(f, 'w'), default=lambda o: o.item() if hasattr(o, 'item') else str(o))
    a = r['adaylar'][0] if r['adaylar'] else None
    return slot, f"{r['role']:8s} {r['dakika']} dk " + (f"G={a['G']} p={a['p']} ihlal={list(a['ihlal'])}" if a else 'ADAY YOK')


if __name__ == '__main__':
    if len(sys.argv) > 1 and sys.argv[1] == 'ikinci':
        isler = [(int(x), 12, 10, '_b') for x in sys.argv[2].split(',')]
        with Pool(2) as pool:
            for s, msg in pool.imap_unordered(is_, isler):
                print(s, msg, flush=True)
        sys.exit(0)
    isler = [(49, 10, 10), (59, 10, 10), (51, 12, 10), (54, 12, 10), (52, 12, 10)]
    with Pool(2) as pool:
        for s, msg in pool.imap_unordered(is_, isler):
            print(s, msg, flush=True)
