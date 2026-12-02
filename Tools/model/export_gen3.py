"""gen3'u oyun bicimine cevir: docs/denemeler/gen3.json + gen3_kartlar.md + out/gen3/gen3_tablo.csv

Kapilardan gecmeyen bolum cikmaz (Zeyd'in kurali). Cozum = ustanin en dogru yolu (kurallarla oynatilip dogrulanir).
"""
import copy, json, math, os
import numpy as np
import pandas as pd
from scipy.special import expit, logit
from rsmodel.engine import Level, Session
from rsmodel.generator import geometric_ok
from rsmodel.usta import usta_plan, en_kisa_kazi, usta_kazanma
from rsmodel.gen3 import secenek_yolu, ROL_PAY, SUS_TOL
from rsmodel.hedef import bant
from elestirmen_lite import bolge

SL = json.load(open('../../Assets/_Game/Levels/sl100.json'))
BYSLOT = {d['lv']: d for d in SL['levels']}
TAU = json.load(open('out/v4/belirsizlik.json'))['v3_aug']['tau']
G2 = {d['lv']: d for d in json.load(open('docs/denemeler/gen2.json'))['levels']}
ROL_TR = {'combo': 'kombo', 'normal': 'normal', 'hard': 'zor', 'veryhard': 'çok zor', 'breather': 'nefes'}


def aralik(p, z=1.2816):
    c = logit(np.clip(p, 1e-4, 1 - 1e-4))
    return float(expit(c - z * TAU)), float(expit(c + z * TAU))


def bolum(r, a):
    d = copy.deepcopy(a['raw'])
    d.pop('base_id', None)
    s = r['slot']
    d.update(id=f'G3S{s:03d}', version=1, lv=s, role=r['role'], hard=r['role'] in ('hard', 'veryhard'),
             tutorial=0, intro=None, bintro=None, lesson=None)
    L = Level(d)
    assert geometric_ok(L), d['id']
    u = usta_plan(L)
    y = secenek_yolu(L, u['sira'] or [])
    assert y['kazandi'], d['id']
    d['solution'] = [{'piece': int(p), 'dir': dd} for p, dd in y['yol']]
    alt, ust, _, _ = bant(r['role'], s)
    d['note'] = (f"gen3 (Zeyd geri bildirimi, odul v5), rol {r['role']}, taban {r['base_id']} v{r['base_version']}, "
                 f"usta payi {u['G']}, tahmin ilk deneme %{a['p'] * 100:.0f} (hedef %{alt * 100:.0f}-{ust * 100:.0f})")
    return d, u, y


def kart(r, a, d, u, y):
    L = Level(d)
    s = r['slot']
    G = u['G']
    satir = [f"### {s} · {ROL_TR[r['role']]} · taban {r['base_id']}"]
    if G is None:
        satir.append("- **USTA PAYI:** bomba yok (nefes)")
    else:
        satir.append(f"- **USTA PAYI:** en doğru oyunda **{G}** hamle boşa yapılabilir; {G + 1}. hatada bomba patlar "
                     f"(hedef {ROL_PAY[r['role']][0]}–{min(ROL_PAY[r['role']][1], 99)})")
    for b in u['sira']:
        need = en_kisa_kazi(L, b, L.full_mask(), 40000, L.nails)[1]
        satir.append(f"- **Bomba** {bolge(L, b)}, fitil {L.bombs[b]}: tek başına en az {need} çıkışla kurtarılır; "
                     f"usta planında {u['T'][b]}. hamlede çıkar, payı {u['pay'][b]}")
    ab = a.get('ablasyon') or {'kilit': {}, 'duvar': {}}
    for q, c in L.nails.items():
        ilk = next((i + 1 for i, (pres, nl) in enumerate(y['durum']) if q in L.free_pieces(pres)), None)
        e = ab['kilit'].get(str(q), {})
        etki = (f"kaldırılsa usta payı {e.get('G0')} → {e.get('G1')}, dar an {e.get('dar0')} → {e.get('dar1')}" if e else '')
        satir.append(f"- **Kilit** {bolge(L, q)}, sayaç {c}: parça ustanın yolunda {ilk}. adımda serbest kalıyor; {etki}")
    for k, e in ab['duvar'].items():
        satir.append(f"- **Duvar** {k}: kaldırılsa usta payı {e.get('G0')} → {e.get('G1')}, dar an {e.get('dar0')} → {e.get('dar1')}")
    lo, hi = aralik(a['p'])
    satir.append(f"- **SÜRE:** {L.timer} sn, parça başına {L.timer / L.n:.2f} sn")
    satir.append(f"- **Usta oyuncu** (her 10 hamlede 1 hata): %{a['usta_kz'] * 100:.0f} kazanır")
    satir.append(f"- **Ortalama oyuncu** (pt1 botları, ikinci ölçü): ilk denemede %{a['p'] * 100:.0f} (aralık %{lo * 100:.0f}–{hi * 100:.0f})")
    if a.get('egri'):
        e = a['egri']
        satir.append(f"- **Eğri:** açılışta en az {e['ilk3_min']} seçenek, ortada {e['bogaz_sayisi']} boğaz (en uzunu {e['en_uzun_bogaz']}), "
                     f"sonda çığ {e['cig_goreli']:.2f}")
    satir.append(f"- **Kapılar:** {'hepsi geçti' if not a['ihlal'] else 'KALDI: ' + ', '.join(a['ihlal'])}")
    return '\n'.join(satir) + '\n'


def main():
    levels, kartlar, rows, cikmayan = [], [], [], []
    for s in range(41, 51):
        f = f'out/gen3/slot{s:03d}.json'
        if not os.path.exists(f):
            cikmayan.append((s, 'üretilmedi')); continue
        r = json.load(open(f))
        fc = f'out/gen3/slot{s:03d}_c.json'                    # kural guncellemesinden sonraki tur: varsa yalniz o
        if os.path.exists(fc):
            r = json.load(open(fc))
        fb = f'out/gen3/slot{s:03d}_b.json'                    # ikinci tur: ihlalsiz aday varsa ve daha iyiyse
        if os.path.exists(fb) and not os.path.exists(fc):
            rb = json.load(open(fb))
            ua = [a for a in r['adaylar'] if not a['ihlal']]
            ub = [a for a in rb['adaylar'] if not a['ihlal']]
            if ub and (not ua or ub[0]['R_secim'] > ua[0]['R_secim']):
                r = rb
        uygun = [a for a in r['adaylar'] if not a['ihlal']]
        if not uygun:
            cikmayan.append((s, ', '.join(r['adaylar'][0]['ihlal']) if r['adaylar'] else 'aday yok')); continue
        a = uygun[0]
        d, u, y = bolum(r, a)
        s2 = Session(Level(d))
        for m in d['solution']:
            assert s2.try_exit(m['piece'], m['dir']), d['id']
        assert s2.outcome == 'win', d['id']
        levels.append(d)
        kartlar.append(kart(r, a, d, u, y))
        alt, ust, _, _ = bant(r['role'], s)
        lo, hi = aralik(a['p'])
        L = Level(d)
        g2 = Level(G2[s]) if s in G2 else None
        u2 = usta_plan(g2) if g2 else None
        rows.append(dict(slot=s, id=d['id'], rol=r['role'], taban=r['base_id'], parca=L.n, usta_payi=u['G'],
                         gen2_usta_payi=u2['G'] if u2 else None, bomba=len(L.bombs), kilit=len(L.nails),
                         duvar=sum(len(v) for v in L.sealed.values()), sure=L.timer, sn_parca=round(L.timer / L.n, 2),
                         gen2_sn_parca=round(g2.timer / g2.n, 2) if g2 else None, usta_kazanir=a['usta_kz'],
                         tahmin=a['p'], alt80=round(lo, 3), ust80=round(hi, 3), hedef_alt=alt, hedef_ust=ust,
                         bantta=alt <= a['p'] <= ust, dar=a['dar'], R=a['R']))
    os.makedirs('docs/denemeler', exist_ok=True)
    json.dump({'format': SL['format'], 'levels': levels}, open('docs/denemeler/gen3.json', 'w'), ensure_ascii=False)
    T = pd.DataFrame(rows); T.to_csv('out/gen3/gen3_tablo.csv', index=False)
    with open('docs/denemeler/gen3_kartlar.md', 'w') as f:
        f.write('# gen3 bölüm kartları (41–50)\n\nHer kart ölçümden: usta oyuncunun en doğru yolu, her engelin "kaldırsam kolaylaşır mı" testi, '
                'pt1 botlarının ilk deneme tahmini. Kurallar: EGITIM_GUNLUGU §11.\n\n')
        f.write('\n'.join(kartlar))
        if cikmayan:
            f.write('\n## Kapılardan geçemeyen slotlar (çıkmadı)\n' + '\n'.join(f'- {s}: {n}' for s, n in cikmayan) + '\n')
    print(len(levels), 'bolum |', 'cikmayan', cikmayan)
    print(T[['slot', 'rol', 'usta_payi', 'gen2_usta_payi', 'sn_parca', 'gen2_sn_parca', 'usta_kazanir', 'tahmin', 'hedef_alt', 'hedef_ust', 'bomba', 'kilit', 'duvar']].to_string(index=False))
    return T


if __name__ == '__main__':
    main()
