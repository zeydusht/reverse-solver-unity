"""Son secim (elit geri donus): her slot icin onceki disa aktarilan aday + yedegi + son onarim turunun adaylari
AYNI secim tohumuyla 400 oyunda odul v4.1 (duzeltilmis olcu, zorluk kapisi) ile olculur; en iyisi secilir, tahmini
AYRI tohumla 400 oyundan raporlanir. Onarim turunun 60 oyunluk gurultusu bandin kenarinda yanlis adayi secebiliyordu
(98: secilen aday 400 oyunda bandin disinda). Cikti: out/gen2/slotNNN_g.json (export_gen2 en son bunu okur).
Kullanim: python secim_gen2.py _f
"""
import json, os, sys
from multiprocessing import Pool
import run_gen2 as G


def is_(args):
    slot, ek = args
    f = f'{G.OUT}/slot{slot:03d}{ek}.json'
    if not os.path.exists(f):
        return slot, None
    G.SURUM = 'v41'
    base = G.BYSLOT[slot]
    role = base.get('role') or 'normal'
    onceki = {d['lv']: d for d in json.load(open(f'{G.OUT}/gen2_onceki.json'))['levels']}
    yedek = {d['lv']: d for d in json.load(open(f'{G.OUT}/gen2_yedek_onceki.json'))['levels']}
    r = json.load(open(f))
    adaylar = [('onceki', onceki[slot]), ('onceki_yedek', yedek[slot])] + [(f'{ek}_{i}', a['raw']) for i, a in enumerate(r['adaylar'])]
    olc = []
    for ad, raw in adaylar:
        g = G.genom(raw, base)
        e4 = G.degerlendir(g, slot, role, 400, 177_000 + slot)
        if e4:
            olc.append((e4['R'], ad, g, e4))
    olc.sort(key=lambda t: -t[0])
    out = []
    for R4, ad, g, e4 in olc[:2]:
        eb = G.degerlendir(g, slot, role, 400, 199_000 + slot)
        if eb is None:
            continue
        out.append(dict(kaynak=ad, surum='v41', kurallar=eb.get('kurallar'), egri=eb.get('egri'),
                        R_secim=round(R4, 3), p_secim=round(e4['p'], 3), R=round(eb['R'], 3), p=round(eb['p'], 3),
                        ham=round(eb['stats']['win'], 3), hit=round(eb['hit'], 3),
                        terms={k: round(v, 3) for k, v in eb['terms'].items()},
                        stats={k: round(v, 3) for k, v in eb['stats'].items()},
                        hikaye={k: (round(v, 3) if v is not None else None) for k, v in eb['hikaye'].items()},
                        bombs=len(g.bombs), nails=len(g.nails), walls=sum(len(v) for v in g.sealed.values()),
                        timer=int(g.timer), raw=g.to_raw(f'G2S{slot:03d}')))
    r2 = dict(r, adaylar=out, secim=[(round(R, 3), ad) for R, ad, _, _ in olc])
    json.dump(r2, open(f'{G.OUT}/slot{slot:03d}_g.json', 'w'), default=float)
    return slot, f"{out[0]['kaynak']} p={out[0]['p']} R={out[0]['R']}" if out else 'yok'


if __name__ == '__main__':
    ek = sys.argv[1]
    slots = [s for s in range(41, 101) if os.path.exists(f'{G.OUT}/slot{s:03d}{ek}.json')]
    with Pool(2) as pool:
        for s, msg in pool.imap_unordered(is_, [(s, ek) for s in slots]):
            print(s, msg, flush=True)
