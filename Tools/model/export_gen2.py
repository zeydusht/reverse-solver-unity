"""gen2'yi oyun bicimine cevir: docs/model/denemeler/gen2.json (60 bolum) + gen2_yedek.json + out/gen2/gen2_tablo.csv

- Her slotun secim asamasindaki en iyi adayi (secim 400 oyun) alinir; ayri tohumlu 400 oyunluk tahmin rapor edilir.
  Rapor tahminine gore yeniden secmek secim yanliligini geri getirirdi; yapilmaz.
- solution: kurallara uyan (kilit, bomba) gercek bir kazanma sirasi. Bulunamazsa geometrik cozum.
- Bicim sl100.json ile ayni (solution liste). lv = gercek slot (41-100), rol slotun rolu.
"""
import copy, json, math, os
import numpy as np
import pandas as pd
from scipy.special import expit, logit
from rsmodel.engine import Level, Session
from rsmodel.generator import geometric_ok, smart_win
from rsmodel.egri import kazanma_sirasi
from rsmodel.hedef import bant

SL = json.load(open('../../Assets/_Game/Levels/sl100.json'))
BYSLOT = {d['lv']: d for d in SL['levels']}
B = json.load(open('out/v4/belirsizlik.json'))['v3_aug']
TAU = B['tau']
ESKI = pd.read_csv('out/v4/sl100_tahmin.csv')
ESKI = ESKI[ESKI.model == 'v3'].set_index('slot')
SALON = ['Kilitli Salon', 'Mühürlü Salon', 'Bomba Atölyesi', 'Saat Kulesi', 'Aynalı Galeri', "Kont'un Kasası"]


def aralik(p, z):
    c = logit(np.clip(p, 1e-4, 1 - 1e-4))
    return float(expit(c - z * TAU)), float(expit(c + z * TAU))


def bolum(r, a, kimlik):
    d = copy.deepcopy(a['raw'])
    d.pop('base_id', None)
    s = r['slot']
    d['id'] = kimlik
    d['version'] = 1
    d['lv'] = s
    d['role'] = r['role']
    d['hard'] = r['role'] in ('hard', 'veryhard')
    d['tutorial'] = 0
    d['intro'] = None
    d['bintro'] = None
    d['lesson'] = None
    L = Level(d)
    assert geometric_ok(L), kimlik
    assert (not L.bombs) or smart_win(L, tries=8), kimlik
    sol, kural = kazanma_sirasi(L, seed=s)
    d['solution'] = sol
    alt, ust, _, _ = bant(r['role'], s)
    d['note'] = (f"gen2 (odul {a.get('surum', 'v4').replace('v41', 'v4.1')}), salon {SALON[r['grup']]}, rol {r['role']}, taban {r['base_id']} v{r['base_version']}, "
                 f"hedef ilk deneme %{alt * 100:.0f}-{ust * 100:.0f}, tahmin %{a['p'] * 100:.0f}")
    return d, kural


def main():
    levels, yedek, rows = [], [], []
    for s in range(41, 101):
        f = f'out/gen2/slot{s:03d}.json'
        if not os.path.exists(f):
            print('EKSIK', s); continue
        r = json.load(open(f))
        fb = f'out/gen2/slot{s:03d}_b.json'                 # ikinci tur varsa: secim asamasi odulu (400 oyun) yuksek olan
        if os.path.exists(fb):
            rb = json.load(open(fb))
            ra = r['adaylar'][0]['R_secim'] if r['adaylar'] else -1e9
            if rb['adaylar'] and rb['adaylar'][0]['R_secim'] > ra:
                r = rb
        for ek in ('_c', '_d', '_e', '_f', '_g'):                               # onarim turlari (odul v4.1): onceki adaylar nufusundaydi
            fc = f'out/gen2/slot{s:03d}{ek}.json'
            if os.path.exists(fc):
                rc = json.load(open(fc))
                if rc['adaylar']:
                    r = rc
        if not r['adaylar']:
            print('ADAY YOK', s); continue
        for i, a in enumerate(r['adaylar'][:2]):
            d, kural = bolum(r, a, f'G2S{s:03d}' if i == 0 else f'G2S{s:03d}B')
            (levels if i == 0 else yedek).append(d)
            alt, ust, _, _ = bant(r['role'], s)
            lo80, hi80 = aralik(a['p'], 1.2816)
            lo90, hi90 = aralik(a['p'], 1.6449)
            e = ESKI.loc[s] if s in ESKI.index else None
            rows.append(dict(slot=s, aday='ana' if i == 0 else 'yedek', id=d['id'], salon=SALON[r['grup']], rol=r['role'],
                             odul=a.get('surum', 'v4'),
                             taban=r['base_id'], parca=r['n'], hedef_alt=alt, hedef_ust=ust,
                             tahmin=a['p'], alt80=round(lo80, 3), ust80=round(hi80, 3), alt90=round(lo90, 3), ust90=round(hi90, 3),
                             tahmin_secim=a['p_secim'], sim_ham=a['ham'],
                             eski_tahmin=float(e.p_win1) if e is not None else np.nan,
                             bomba=a['bombs'], kilit=a['nails'], duvar=a['walls'], sure=a['timer'],
                             eski_bomba=len(BYSLOT[s]['bombs']), eski_kilit=len(BYSLOT[s]['nails']),
                             eski_duvar=sum(len(v) for v in BYSLOT[s]['sealed'].values()), eski_sure=BYSLOT[s]['timer'],
                             bomba_kaybi=a['stats']['bomb'], sure_kaybi=a['stats']['time'],
                             son_saniye=a['stats']['near_win'], az_kalmisti=a['stats']['near_loss'],
                             aha_tek=a['hikaye']['aha_tek'], acilis=a['hikaye']['acilis'], koridor_p90=a['hikaye']['koridor_p90'],
                             darbogaz=a['hikaye']['darbogaz'], cig=a['hikaye']['cig'], ezber=a['stats']['death_conc'],
                             erken_olum=a['stats']['early_loss'], R=a['R'], kural_cozum=kural, n_sims=a['stats']['n_games']))
    os.makedirs('docs/denemeler', exist_ok=True)
    fmt = SL['format']
    json.dump({'format': fmt, 'levels': levels}, open('docs/denemeler/gen2.json', 'w'), ensure_ascii=False)
    json.dump({'format': fmt, 'levels': yedek}, open('docs/denemeler/gen2_yedek.json', 'w'), ensure_ascii=False)
    t = pd.DataFrame(rows)
    t['bantta'] = (t.tahmin >= t.hedef_alt) & (t.tahmin <= t.hedef_ust)
    t.to_csv('out/gen2/gen2_tablo.csv', index=False)
    a = t[t.aday == 'ana']
    print(len(levels), 'ana,', len(yedek), 'yedek | bantta', int(a.bantta.sum()), '/', len(a),
          '| kurallara uyan cozum', int(a.kural_cozum.sum()))
    return t


if __name__ == '__main__':
    main()
