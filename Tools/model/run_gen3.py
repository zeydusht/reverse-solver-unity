"""gen3: Zeyd'in gen2 geri bildirimiyle 41-50 deneme seti (oyuna yazmaz).
Kapilar + odul v5 (rsmodel/gen3.py). Tasarimci operatorleri. Kazananin lanetine karsi: secim ve rapor ayri tohumlu
400'er oyun (yalniz v3 botlari; kapilar ustanin kesin hesabi, gurultusuz).
Kullanim: python run_gen3.py 41 50 [pop] [nesil]  -> out/gen3/slotNNN.json
"""
import json, math, os, sys, time
import numpy as np
from multiprocessing import Pool
from rsmodel.engine import Level
from rsmodel.generator import Genome, strip, geometric_ok, smart_win, signature, bomb_center_share, crowding
from rsmodel import odul_v4 as O
from rsmodel.egri import egri_olcu
from rsmodel.gen3 import kapilar, ihlal_cezasi, Tasarimci, ROL_PAY, SN_P
from rsmodel.usta import usta_kazanma
from rsmodel.hedef import bant
from run_gen2 import BYSLOT, genom, arsiv

OUT = 'out/gen3'
DUGUM_DANISMA = ('R04', 'R05')
ZOR_BANT_AGIR = False   # ortak calisma 2. tur: zor bolum ortalama oyuncuya da zor olsun (54: %64, 59: %76 cikti)   # normal bolumde ortada bogaz: eski bolumlerde de yok denecek kadar az (1-40: 1/17); danisma
os.makedirs(OUT, exist_ok=True)
W = np.array(json.load(open('out/policy_aug_final.json'))['w'])
tp = json.load(open('out/time_params.json'))
G2 = {d['lv']: d for d in json.load(open('docs/denemeler/gen2.json'))['levels']}
KART = {'breather': dict(bombs=(0, 1), nails=(0, 1), walls=(0, 2)),
        'normal': dict(bombs=(1, 2), nails=(1, 3), walls=(0, 3)),
        'combo': dict(bombs=(1, 2), nails=(1, 3), walls=(0, 3)),
        'hard': dict(bombs=(1, 3), nails=(1, 3), walls=(0, 3)),
        'veryhard': dict(bombs=(2, 3), nails=(1, 3), walls=(0, 3))}   # 41-50 Kilitli Salon: kilit en az 1


def degerlendir(g, slot, role, n, seed, tam=True):
    L = g.level(f'G3S{slot:03d}')
    if not geometric_ok(L):
        return None
    if g.bombs and not smart_win(L, seed=seed):
        return None
    v, c0, ab = kapilar(L, role, ablasyon_yap=tam)
    st, hk = O.oyna(L, W, tp, n, seed, slot)
    p = O.tahmin(st['win'])
    eg = egri_olcu(L, seed=slot)
    if eg is None:
        v['K6_yol_yok'] = 1.0
    else:
        kit = O.kitap(eg, hk.get('kayip_kalan'), role)
        for k, d in kit.items():                                    # K7: elestirmen kapi
            if d > 0 and not (k in DUGUM_DANISMA and role in ('normal', 'combo', 'breather')):
                v[f'K7_{k}'] = d
    dugum = 0.0
    if eg is not None and role in ('normal', 'combo'):           # ortada dugum: normalde odul (kapi degil, Zeyd'in karari bekliyor)
        dugum = 1.5 if all(kit.get(k, 0) == 0 for k in DUGUM_DANISMA) else 0.0
    kritik_an = 0.0                                             # normalde bombanin dugumu ortada (kitap K2: dar -> genisle -> dugum -> cig)
    if c0['T'] and role in ('normal', 'combo'):
        konum = max(c0['T'].values()) / L.n
        kritik_an = 2.0 if 0.3 <= konum <= 0.75 else -1.0 * min(abs(konum - 0.3), abs(konum - 0.75)) / 0.3
    alt, ust, _, _ = bant(role, slot)
    orta, yari = (alt + ust) / 2, max((ust - alt) / 2, 0.04)
    hit = math.exp(-((p - orta) / (1.6 * yari)) ** 2)
    kritik = min(c0['pay'], key=c0['pay'].get) if c0['pay'] else None
    ukz = usta_kazanma(c0['T'][kritik], c0['G']) if kritik is not None else 1.0
    t = dict(
        ceza=-ihlal_cezasi(v),
        hedef=(6.0 if (role in ('normal', 'combo', 'breather') or ZOR_BANT_AGIR) else 3.0) * hit,   # normalde ortalama oyuncu bandi daha agir
        cok_kolay=(-4.0 * max(0.0, p - (ust + 0.10)) / 0.2) if (ZOR_BANT_AGIR and role in ('hard', 'veryhard')) else 0.0,
        usta_zorlanir=2.0 * (1 - ukz) if role in ('hard', 'veryhard') else 0.0,
        yakin_kacis=1.0 * min(st['near_win'] / 0.15, 1.0) * hit,
        az_kalmisti=1.0 * min(st['near_loss'] / 0.15, 1.0) * hit,
        dugum=dugum,
        kritik_an=kritik_an,
        erken_olum=-2.0 * st['early_loss'] * (1 - st['win']),
        merkez=-0.5 * bomb_center_share(L),
    )
    R = sum(t.values())
    return dict(R=R, R_hist=[R], terms=t, ihlal=v, stats=st, hikaye=hk, p=p, hit=hit, G=c0['G'], pay=c0['pay'],
                dar=c0['dar'], usta_kz=ukz, egri=({k: eg[k] for k in ('ilk3_min', 'bogaz_sayisi', 'en_uzun_bogaz', 'cig_goreli')} if eg else None),
                ablasyon=({'kilit': {str(k): a for k, a in ab['kilit'].items()}, 'duvar': {f'{k[0]}{k[1]}': a for k, a in ab['duvar'].items()}} if ab else None),
                sig=signature(L))


def onar(g, e, slot, role, rng):
    """Lamarck onarimi: ablasyonda ise yaramadigi gorulen kilit ve duvarlari sok, yeniden olc; iyiyse onu tut."""
    sok_k = [int(k.split('_')[-1]) for k in e['ihlal'] if k.startswith('K3_kilit_')]
    sok_d = [(k.split('_')[-1][0], int(k.split('_')[-1][1:])) for k in e['ihlal'] if k.startswith('K4_duvar_')]
    if not sok_k and not sok_d:
        return g, e
    g2 = g.copy()
    for q in sok_k:
        g2.nails.pop(q, None)
    for side, ln in sok_d:
        if ln in g2.sealed.get(side, []):
            g2.sealed[side].remove(ln)
    e2 = degerlendir(g2, slot, role, 60, int(rng.integers(1e9)))
    return (g2, e2) if e2 and e2['R'] > e['R'] else (g, e)


def kurucu(slot, role, card, rng, T):
    base = BYSLOT[slot]
    n = Level(base).n
    g = Genome(strip(base), timer=int(round(n * rng.uniform(SN_P[0] + 0.1, SN_P[1] - 0.1))))
    for _ in range(int(rng.integers(card['bombs'][0], card['bombs'][1] + 1))):
        g = T.uygula(g, 'bomba_derin' if rng.random() < 0.6 else 'bomba_ekle_cikar')
    for _ in range(int(rng.integers(card['nails'][0], min(card['nails'][1], 2) + 1))):
        g = T.uygula(g, 'kilit_kritik')
    if rng.random() < 0.5:
        g = T.uygula(g, 'duvar_yol')
    for b in list(g.bombs):                                        # fitilleri ortak plana gore sik
        g = T.uygula(g, 'bomba_sik')
    return g


def evrim(slot, pop, gens, tohum=7000, onceki=None):
    base = BYSLOT[slot]
    role = base.get('role') or 'normal'
    card = KART[role]
    rng = np.random.default_rng(tohum + slot)
    T = Tasarimci(role, card, rng)
    P = []
    # tohumlar: kurucu tasarimlar + eski bolum + gen2 adayi (Zeyd'in begenmedigi; tasarimci onu da duzeltebilir)
    tohumlar = [genom(base, base), genom(G2[slot], base)] if slot in G2 else [genom(base, base)]
    if onceki:                                                  # ikinci tur: ilk turun adaylarindan da basla
        tohumlar += [genom(a['raw'], base) for a in onceki]
    for g in tohumlar:
        g.timer = int(np.clip(g.timer, SN_P[0] * Level(base).n, SN_P[1] * Level(base).n))
        e = degerlendir(g, slot, role, 60, int(rng.integers(1e9)))
        if e:
            P.append((g, e))
    tries = 0
    while len(P) < pop and tries < pop * 20:
        tries += 1
        g = kurucu(slot, role, card, rng, T)
        e = degerlendir(g, slot, role, 60, int(rng.integers(1e9)))
        if e:
            g, e = onar(g, e, slot, role, rng)
            P.append((g, e))
    hist = []
    for gen in range(gens):
        sigs = [e['sig'] for _, e in P]
        sc = sorted(((e['R'] - 0.5 * crowding(sigs, i, archive=arsiv()), g, e) for i, (g, e) in enumerate(P)), key=lambda t: -t[0])
        best = sc[0][2]
        hist.append(dict(gen=gen, best=round(sc[0][0], 2), ihlal=len(best['ihlal']), G=best['G'], p=round(best['p'], 3),
                         uygun=sum(1 for _, _, e in sc if not e['ihlal'])))
        elite = sc[:max(2, pop // 4)]
        for _, g, e in elite:                                       # v3 gurultusu: elitler yeniden olculur
            e2 = degerlendir(g, slot, role, 60, int(rng.integers(1e9)), tam=False)
            if e2:
                e['R_hist'].append(e2['R'] - e2['terms']['ceza'] + e['terms']['ceza'])
                e['R'] = float(np.mean(e['R_hist']))
        children = []
        while len(children) < pop - len(elite):
            k = rng.choice(len(sc), size=3, replace=False)
            parent = sc[int(min(k))][1]
            child = T.mutate(parent)
            if rng.random() < 0.5:
                child = T.mutate(child)
            e = degerlendir(child, slot, role, 60, int(rng.integers(1e9)))
            if e:
                child, e = onar(child, e, slot, role, rng)
                children.append((child, e))
        P = [(g, e) for _, g, e in elite] + children
    sigs = [e['sig'] for _, e in P]
    son = sorted(((e['R'] - 0.5 * crowding(sigs, i, archive=arsiv()), g, e) for i, (g, e) in enumerate(P)), key=lambda t: -t[0])
    adaylar = []
    for R, g, e in son[:4]:
        e4 = degerlendir(g, slot, role, 400, 177_700 + slot)
        if e4:
            adaylar.append((e4['R'], g, e4))
    adaylar.sort(key=lambda t: -t[0])
    out = []
    for R4, g, e4 in adaylar[:2]:
        eb = degerlendir(g, slot, role, 400, 199_700 + slot)
        if eb is None:
            continue
        out.append(dict(R_secim=round(R4, 3), p_secim=round(e4['p'], 3), R=round(eb['R'], 3), p=round(eb['p'], 3),
                        ihlal=eb['ihlal'], G=eb['G'], pay={str(k): v for k, v in eb['pay'].items()}, dar=eb['dar'],
                        usta_kz=round(eb['usta_kz'], 3), egri=eb['egri'], ablasyon=eb['ablasyon'],
                        terms={k: round(v, 3) for k, v in eb['terms'].items()},
                        stats={k: round(v, 3) for k, v in eb['stats'].items()},
                        bombs=len(g.bombs), nails=len(g.nails), walls=sum(len(v) for v in g.sealed.values()),
                        timer=int(g.timer), raw=g.to_raw(f'G3S{slot:03d}')))
    return dict(slot=slot, role=role, kart=card, base_id=base['id'], base_version=base.get('version', 1),
                n=Level(base).n, history=hist, adaylar=out)


def is_(args):
    slot, pop, gens = args[:3]
    ek = args[3] if len(args) > 3 else ''
    f = f'{OUT}/slot{slot:03d}{ek}.json'
    if os.path.exists(f):
        return slot, 'vardi'
    t0 = time.time()
    onceki = None
    if ek:
        onceki = []
        for f0 in (f'{OUT}/slot{slot:03d}.json', f'{OUT}/slot{slot:03d}_t8100.json', f'{OUT}/slot{slot:03d}_t9100.json'):
            if os.path.exists(f0):
                onceki += json.load(open(f0))['adaylar']
    r = evrim(slot, pop, gens, {'_b': 8000, '_c': 9000}.get(ek, 7000), onceki)
    r['dakika'] = round((time.time() - t0) / 60, 2)
    json.dump(r, open(f, 'w'), default=lambda o: o.item() if hasattr(o, 'item') else str(o))
    a = r['adaylar'][0] if r['adaylar'] else None
    return slot, f"{r['role']:8s} {r['dakika']} dk " + (f"G={a['G']} p={a['p']} ihlal={list(a['ihlal'])} R={a['R']}" if a else 'ADAY YOK')


if __name__ == '__main__':
    if sys.argv[1] == 'tekrar':                                 # kural degisince hepsi: onceki adaylardan basla
        slots = sorted(range(int(sys.argv[2]), int(sys.argv[3]) + 1), key=lambda s: -Level(BYSLOT[s]).n)
        pop = int(sys.argv[4]) if len(sys.argv) > 4 else 12
        gens = int(sys.argv[5]) if len(sys.argv) > 5 else 10
        with Pool(2) as pool:
            for s, msg in pool.imap_unordered(is_, [(s, pop, gens, '_c') for s in slots]):
                print(s, msg, flush=True)
        sys.exit(0)
    if sys.argv[1] == 'ikinci':                                 # kapidan gecemeyen slotlar: daha uzun evrim, yeni tohum
        slots = [int(x) for x in sys.argv[2].split(',')]
        pop = int(sys.argv[3]) if len(sys.argv) > 3 else 16
        gens = int(sys.argv[4]) if len(sys.argv) > 4 else 16
        with Pool(2) as pool:
            for s, msg in pool.imap_unordered(is_, [(s, pop, gens, '_b') for s in slots]):
                print(s, msg, flush=True)
        sys.exit(0)
    a, b = int(sys.argv[1]), int(sys.argv[2])
    pop = int(sys.argv[3]) if len(sys.argv) > 3 else 12
    gens = int(sys.argv[4]) if len(sys.argv) > 4 else 12
    slots = sorted(range(a, b + 1), key=lambda s: -Level(BYSLOT[s]).n)
    with Pool(2) as pool:
        for s, msg in pool.imap_unordered(is_, [(s, pop, gens) for s in slots]):
            print(s, msg, flush=True)
