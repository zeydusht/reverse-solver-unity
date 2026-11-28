"""gen2: soft launch'in 41-100. bolumlerini odul v4 ile yeniden tasarla (oyuna yazmaz).

Her slot kendi tahtasinda (resmi, yerlesimi ve parca sekli ayni kalir) yeniden tasarlanir:
bomba, fitil, kilit, duvar, sure ve tirnaklar. Rol PM_82 desenine gore (x1 kombo, x4 zor, x9 cok zor, x0 nefes).
Her 10'lu grubun bir temasi var (TASARIM_KITABI_41_100.md): kart kurallari temaya gore degisir.

Kazananin lanetine karsi uc kat olcum: evrim 60 oyunla (elitler her nesil yeniden), finalde en iyi 3 aday
400 oyunla (secim), rapor edilen tahmin AYRI tohumla 400 oyundan.
Kullanim: python run_gen2.py 41 100 [pop] [nesil]   (biten slot atlanir; out/gen2/slotNNN.json)
          python run_gen2.py ozet
"""
import copy, json, math, os, sys, time
import numpy as np
from multiprocessing import Pool
from rsmodel.engine import Level
from rsmodel.generator import Genome, Mutator, strip, geometric_ok, smart_win, signature, bomb_center_share, crowding
from rsmodel import odul_v4 as O
from rsmodel.egri import egri_olcu

OUT = 'out/gen2'
os.makedirs(OUT, exist_ok=True)
RAW = json.load(open('../../Assets/_Game/Levels/sl100.json'))
BYSLOT = {d['lv']: d for d in RAW['levels']}
W = np.array(json.load(open('out/policy_aug_final.json'))['w'])
tp = json.load(open('out/time_params.json'))

TEMA = {0: ('Kilitli Salon', 'kilit'), 1: ('Mühürlü Salon', 'duvar'), 2: ('Bomba Atölyesi', 'bomba'),
        3: ('Saat Kulesi', 'sure'), 4: ('Aynalı Galeri', 'karisik'), 5: ("Kont'un Kasası", 'final')}
KART = {'breather': dict(bombs=(0, 1), nails=(0, 1), walls=(0, 2), spm=(1.8, 3.0)),
        'normal': dict(bombs=(0, 2), nails=(0, 2), walls=(0, 3), spm=(1.4, 2.6)),
        'combo': dict(bombs=(1, 2), nails=(1, 2), walls=(1, 3), spm=(1.4, 2.4)),
        'hard': dict(bombs=(2, 3), nails=(0, 2), walls=(0, 4), spm=(1.3, 2.4)),
        'veryhard': dict(bombs=(2, 4), nails=(0, 3), walls=(0, 4), spm=(1.2, 2.2))}


def kart(role, grup):
    c = {k: list(v) for k, v in KART[role].items()}
    if role != 'breather':
        tema = TEMA[grup][1]
        if tema == 'kilit':
            c['nails'] = [max(1, c['nails'][0]), c['nails'][1] + 1]
        elif tema == 'duvar':
            c['walls'] = [max(2, c['walls'][0]), 5]
        elif tema == 'bomba':
            c['bombs'] = [min(c['bombs'][0] + 1, c['bombs'][1]), c['bombs'][1] + (1 if role != 'normal' else 0)]
        elif tema == 'sure':
            c['spm'] = [round(c['spm'][0] - 0.2, 2), round(c['spm'][1] - 0.3, 2)]
            c['bombs'] = [c['bombs'][0], max(c['bombs'][0], c['bombs'][1] - 1)]
        elif tema == 'karisik':
            c['nails'] = [max(1, c['nails'][0]), c['nails'][1]]
            c['bombs'] = [max(1, c['bombs'][0]), c['bombs'][1]]
        elif tema == 'final':
            c['bombs'] = [min(c['bombs'][0] + 1, c['bombs'][1] + 1), c['bombs'][1] + 1]
            c['walls'] = [max(1, c['walls'][0]), c['walls'][1]]
    return {k: tuple(v) for k, v in c.items()}


ARSIV = None


def arsiv():
    """1-40'in imzalari: yeni bolumler onlara (ve birbirine) benzemesin."""
    global ARSIV
    if ARSIV is None:
        ARSIV = [signature(Level(d)) for d in RAW['levels'] if d['lv'] <= 40]
    return ARSIV


SURUM = 'v4'


def degerlendir(g, slot, role, n, seed):
    L = g.level(f'G2S{slot:03d}')
    if not geometric_ok(L):
        return None
    if g.bombs and not smart_win(L, seed=seed):
        return None
    eg = None
    if SURUM == 'v41':
        eg = egri_olcu(L, seed=slot)                            # elestirmenle ayni yol tohumu
        if eg is None:
            return None
    st, hk = O.oyna(L, W, tp, n, seed, slot)
    p = O.tahmin(st['win'])
    if SURUM == 'v41':
        R, terms, hit, kc = O.odul_v41(st, hk, eg, p, role, slot, merkez_payi=bomb_center_share(L))
        return dict(R=R, R_hist=[R], terms=terms, stats=st, hikaye=hk, p=p, hit=hit, sig=signature(L),
                    kurallar=kc, egri={k: v for k, v in eg.items() if k not in ('bomba_cikis',)})
    R, terms, hit = O.odul(st, hk, p, role, slot, merkez_payi=bomb_center_share(L))
    return dict(R=R, R_hist=[R], terms=terms, stats=st, hikaye=hk, p=p, hit=hit, sig=signature(L))


def genom(raw, base):
    """Oyun bicimindeki bir adaydan genom (taban: slotun sl100 tahtasi)."""
    vf = {(y, x): v for y, row in enumerate(raw['vEdge']) for x, v in enumerate(row) if v != base['vEdge'][y][x]}
    hf = {(y, x): v for y, row in enumerate(raw['hEdge']) for x, v in enumerate(row) if v != base['hEdge'][y][x]}
    return Genome(strip(base), nails={int(k): v for k, v in raw['nails'].items()},
                  bombs={int(k): v for k, v in raw['bombs'].items()}, sealed=raw['sealed'], timer=int(raw['timer']),
                  vflip=vf, hflip=hf)


def evrim(slot, pop, gens, tohum=1000, baslangic=None):
    base = BYSLOT[slot]
    role = base.get('role') or 'normal'
    grup = (slot - 41) // 10
    card = kart(role, grup)
    rng = np.random.default_rng(tohum + slot)
    mut = Mutator(card, rng)
    L0 = Level(strip(base))
    P, tries = [], 0
    tohumlar = [genom(r, base) for r in (baslangic or [])]
    for g in tohumlar:                                          # onceki turun adaylari aynen nufusta
        e = degerlendir(g, slot, role, 60, int(rng.integers(1e9)))
        if e:
            P.append((g, e))
    while len(P) < pop and tries < pop * 40:
        tries += 1
        if tohumlar:
            g = tohumlar[int(rng.integers(len(tohumlar)))]
            for _ in range(int(rng.integers(1, 4))):
                g = mut.mutate(g, L0)
        else:
            g = Genome(strip(base), timer=int(base['timer']))
            for _ in range(int(rng.integers(3, 8))):
                g = mut.mutate(g, L0)
        guard = 0
        while len(g.bombs) < card['bombs'][0] and guard < 20:
            g = mut.mutate(g, L0); guard += 1
        e = degerlendir(g, slot, role, 60, int(rng.integers(1e9)))
        if e:
            P.append((g, e))
    hist = []
    for gen in range(gens):
        sigs = [e['sig'] for _, e in P]
        scored = sorted(((e['R'] - 0.5 * crowding(sigs, i, archive=arsiv()), g, e) for i, (g, e) in enumerate(P)), key=lambda t: -t[0])
        hist.append(dict(gen=gen, best=round(scored[0][0], 3), p_best=round(scored[0][2]['p'], 3),
                         p_ort=round(float(np.mean([t[2]['p'] for t in scored])), 3)))
        elite = scored[:max(2, pop // 4)]
        for _, g, e in elite:                                   # sansli kazanan korumasi
            e2 = degerlendir(g, slot, role, 60, int(rng.integers(1e9)))
            if e2:
                e['R_hist'].append(e2['R']); e['R'] = float(np.mean(e['R_hist']))
        children = []
        while len(children) < pop - len(elite):
            k = rng.choice(len(scored), size=3, replace=False)
            parent = scored[int(min(k))][1]
            child = mut.mutate(parent, parent.level())
            while len(child.bombs) < card['bombs'][0]:
                child = mut.mutate(child, parent.level())
            e = degerlendir(child, slot, role, 60, int(rng.integers(1e9)))
            if e:
                children.append((child, e))
        P = [(g, e) for _, g, e in elite] + children
    sigs = [e['sig'] for _, e in P]
    son = sorted(((e['R'] - 0.5 * crowding(sigs, i, archive=arsiv()), g, e) for i, (g, e) in enumerate(P)), key=lambda t: -t[0])
    adaylar = []
    for R, g, e in son[:3]:                                     # secim: 400 oyun
        e4 = degerlendir(g, slot, role, 400, (77_000 if tohum < 3000 else 177_000) + slot)
        if e4:
            adaylar.append((e4['R'], g, e4))
    adaylar.sort(key=lambda t: -t[0])
    out = []
    for R4, g, e4 in adaylar[:2]:                               # rapor: AYRI 400 oyun
        eb = degerlendir(g, slot, role, 400, (99_000 if tohum < 3000 else 199_000) + slot)
        if eb is None:
            continue
        raw = g.to_raw(f'G2S{slot:03d}')
        out.append(dict(surum=SURUM, kurallar=eb.get('kurallar'), egri=eb.get('egri'),
                        R_secim=round(R4, 3), p_secim=round(e4['p'], 3), R=round(eb['R'], 3), p=round(eb['p'], 3),
                        ham=round(eb['stats']['win'], 3), hit=round(eb['hit'], 3),
                        terms={k: round(v, 3) for k, v in eb['terms'].items()},
                        stats={k: round(v, 3) for k, v in eb['stats'].items()},
                        hikaye={k: round(v, 3) for k, v in eb['hikaye'].items()},
                        bombs=len(g.bombs), nails=len(g.nails), walls=sum(len(v) for v in g.sealed.values()),
                        timer=int(g.timer), raw=raw))
    return dict(slot=slot, role=role, grup=grup, tema=TEMA[grup][0], kart=card, base_id=base['id'], base_version=base.get('version', 1),
                n=Level(base).n, history=hist, adaylar=out)


def derin_tohumlar(raw, slot, rng, k=10):
    """Zor bolumde 'az kala kayip' (K7) icin: en kisa fitilli bombayi derindeki bir parcaya tasi, fitili ihtiyacinin
    biraz ustune koy; diger kisa fitilleri uzat ya da kaldir. Gecen zor bolumlerin (44, 84, 89) yapisi: derin bomba
    (ihtiyac ~0,8n) + uzun fitil (~0,9n); kaybedenler sona yakin patliyor."""
    from rsmodel.features import plan_dig
    base = BYSLOT[slot]
    card = kart(base.get('role') or 'normal', (slot - 41) // 10)
    out = []
    for _ in range(k * 4):
        if len(out) >= k:
            break
        g = genom(raw, base)
        L = g.level()
        n = L.n
        dolu = set(g.bombs) | set(g.nails)
        aday = [(bin(plan_dig(L, p)[0]).count('1'), p) for p in range(n) if len(L.pieces[p]) == 1 and p not in dolu]
        aday = [t for t in aday if t[0] >= 0.55 * n]
        if not aday or not g.bombs:
            break
        aday.sort(reverse=True)
        need, p = aday[int(rng.integers(min(8, len(aday))))]
        kisa = min(g.bombs, key=g.bombs.get)
        del g.bombs[kisa]
        g.bombs[p] = int(min(n - 1, need + int(rng.integers(1, 6))))
        for b in list(g.bombs):
            if b != p and g.bombs[b] < 0.7 * n:
                if len(g.bombs) > card['bombs'][0] and rng.random() < 0.5:
                    del g.bombs[b]
                else:
                    g.bombs[b] = int(rng.integers(int(0.72 * n), int(0.9 * n) + 1))
        out.append(g.to_raw(f'G2S{slot:03d}'))
    return out


ONARIM = ('_c', '_d', '_e', '_f', '_g')                       # onarim turlarinin sirasi (sonraki oncekini ezer)


def onceki(slot):
    """Disa aktarilan aday dosyasi (ana tur ya da ikinci tur; export_gen2 ile ayni secim)."""
    r = json.load(open(f'{OUT}/slot{slot:03d}.json'))
    fb = f'{OUT}/slot{slot:03d}_b.json'
    if os.path.exists(fb):
        rb = json.load(open(fb))
        if rb['adaylar'] and (not r['adaylar'] or rb['adaylar'][0]['R_secim'] > r['adaylar'][0]['R_secim']):
            r = rb
    return r


def is_(args):
    global SURUM
    slot, pop, gens = args[:3]
    tohum, ek = (args[3], args[4]) if len(args) > 3 else (1000, '')
    f = f'{OUT}/slot{slot:03d}{ek}.json'
    if os.path.exists(f):
        return slot, 'vardi'
    t0 = time.time()
    bas = None
    if ek in ONARIM:                                            # onarim turlari: odul v4.1, onceki adaylardan basla
        SURUM = 'v41'
        kaynak = onceki(slot)
        for e2 in ONARIM:
            if e2 < ek and os.path.exists(f'{OUT}/slot{slot:03d}{e2}.json'):
                kaynak = json.load(open(f'{OUT}/slot{slot:03d}{e2}.json'))
        bas = [a['raw'] for a in kaynak['adaylar']]
        if ek == '_e':                                          # K7 turu: derin bomba tohumlari
            bas += derin_tohumlar(bas[0], slot, np.random.default_rng(5000 + slot), k=10)
    r = evrim(slot, pop, gens, tohum, bas)
    r['surum'] = SURUM
    r['tohum'], r['pop'], r['nesil'] = tohum, pop, gens
    r['dakika'] = round((time.time() - t0) / 60, 2)
    json.dump(r, open(f, 'w'), default=float)
    a = r['adaylar'][0] if r['adaylar'] else None
    return slot, f"{r['role']:8s} {r['dakika']} dk " + (f"p={a['p']} R={a['R']}" if a else 'ADAY YOK')


def ozet():
    import pandas as pd
    from rsmodel.hedef import bant
    rows = []
    for s in range(41, 101):
        f = f'{OUT}/slot{s:03d}.json'
        if not os.path.exists(f):
            continue
        r = json.load(open(f))
        for i, a in enumerate(r['adaylar']):
            alt, ust, _, _ = bant(r['role'], s)
            rows.append(dict(slot=s, aday=i, rol=r['role'], tema=r['tema'], taban=r['base_id'], hedef_alt=alt, hedef_ust=ust,
                             tahmin=a['p'], tahmin_secim=a['p_secim'], bantta=alt <= a['p'] <= ust, R=a['R'],
                             bomba=a['bombs'], kilit=a['nails'], duvar=a['walls'], sure=a['timer'],
                             bomba_kaybi=a['stats']['bomb'], sure_kaybi=a['stats']['time'], yakin_kacis=a['stats']['near_win'],
                             az_kalmisti=a['stats']['near_loss'], aha_tek=a['hikaye']['aha_tek'], koridor_p90=a['hikaye']['koridor_p90'],
                             acilis=a['hikaye']['acilis'], cig=a['hikaye']['cig'], ezber=a['stats']['death_conc'], dakika=r['dakika']))
    d = pd.DataFrame(rows)
    d.to_csv(f'{OUT}/ozet.csv', index=False)
    b = d[d.aday == 0]
    print('slot', len(b), '| bantta', int(b.bantta.sum()), '| secim-rapor farki (puan) ort', round(((b.tahmin_secim - b.tahmin) * 100).mean(), 1),
          'mutlak', round(((b.tahmin_secim - b.tahmin) * 100).abs().mean(), 1))
    print(b.groupby('rol').agg(n=('slot', 'size'), bantta=('bantta', 'sum'), tahmin=('tahmin', 'mean')).round(2).to_string())
    return d


if __name__ == '__main__':
    if sys.argv[1] == 'ozet':
        ozet()
    elif sys.argv[1] == 'onar':                                  # elestirmenin reddettigi slotlar, odul v4.1
        import pandas as pd
        E = pd.read_csv('out/gen2/elestirmen.csv')
        slots = sorted(E[(E.set == 'gen2') & (E.karar == 'RED')].lv.astype(int).tolist()) if len(sys.argv) < 3 or sys.argv[2] == 'red' \
            else [int(x) for x in sys.argv[2].split(',')]
        pop = int(sys.argv[3]) if len(sys.argv) > 3 else 12
        gens = int(sys.argv[4]) if len(sys.argv) > 4 else 10
        slots.sort(key=lambda s: -Level(BYSLOT[s]).n)
        print('onarim:', len(slots), 'slot', flush=True)
        with Pool(2) as pool:
            ek, toh = (sys.argv[5], int(sys.argv[6])) if len(sys.argv) > 6 else \
                (('_d', 4000) if os.path.exists(f'{OUT}/slot{slots[0]:03d}_c.json') else ('_c', 3000))
            for s, msg in pool.imap_unordered(is_, [(s, pop, gens, toh, ek) for s in slots]):
                print(s, msg, flush=True)
    elif sys.argv[1] == 'k7':                                    # zor bolumlerde az kala kayip turu
        slots = [int(x) for x in sys.argv[2].split(',')]
        pop = int(sys.argv[3]) if len(sys.argv) > 3 else 14
        gens = int(sys.argv[4]) if len(sys.argv) > 4 else 12
        slots.sort(key=lambda s: -Level(BYSLOT[s]).n)
        with Pool(2) as pool:
            for s, msg in pool.imap_unordered(is_, [(s, pop, gens, 5000, '_e') for s in slots]):
                print(s, msg, flush=True)
    elif sys.argv[1] == 'ikinci':                                # ikinci tur: bandi tutmayan slotlar, daha uzun evrim, yeni tohum
        slots = [int(x) for x in sys.argv[2].split(',')]
        pop = int(sys.argv[3]) if len(sys.argv) > 3 else 16
        gens = int(sys.argv[4]) if len(sys.argv) > 4 else 16
        slots.sort(key=lambda s: -Level(BYSLOT[s]).n)
        with Pool(2) as pool:
            for s, msg in pool.imap_unordered(is_, [(s, pop, gens, 2000, '_b') for s in slots]):
                print(s, msg, flush=True)
    else:
        a, b = int(sys.argv[1]), int(sys.argv[2])
        pop = int(sys.argv[3]) if len(sys.argv) > 3 else 12
        gens = int(sys.argv[4]) if len(sys.argv) > 4 else 10
        slots = list(range(a, b + 1))
        slots.sort(key=lambda s: -Level(BYSLOT[s]).n)            # buyuk tahtalar once (yuk dengesi)
        with Pool(2) as pool:
            for s, msg in pool.imap_unordered(is_, [(s, pop, gens) for s in slots]):
                print(s, msg, flush=True)
