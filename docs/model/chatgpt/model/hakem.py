"""HAKEM: Reverse Solver bolumlerini iki model (Claude ve ChatGPT) icin AYNI kurallarla puanlar.

Kullanim (bu klasorde):  python hakem.py benim_bolumlerim.json  [--oyun 400]
Girdi: {"levels": [...]} ya da [...]; her bolum tahtalar.json'daki ayni slotun tahtasindan turetilmis olmali.
Cikti: ekrana bolum bolum karar + hakem_rapor.json

Olculenler:
  K0 tahta ayni mi (pieces, w, h, image; parcalar/zincirler degismez)
  K1 usta payi G: en dogru oyunda bomba patlamadan once bosa yapilabilecek hamle (rol bandinda)
  K2 sus bomba yok (her bomba en az 4 cikisla kazilir; bombanin kendi payi <= G + 3, zorda + 2)
  K3 her kilit ise yarar (kaldirilinca usta payi artar ya da dar an azalir), en cok 3 kilit
  K4 her duvar ise yarar (ayni test), en cok 4 duvar
  K5 sure: parca basina 1,6-2,3 sn
  K6 adil: usta ve akilli oyuncu kazanir; 'solution' kurallarla oynaninca kazanir
  K7 elestirmen (evin tasarim kitabi): acilis, bogaz, cig, ilk hamle tuzagi, fitil < adim, zorda az kala kayip
     (normal / kombo / nefeste 'ortada bogaz' R04-R05 danisma, kapi degil)
  Ikinci olcu: ortalama oyuncu (pt1'e kalibre botlar) ilk deneme tahmini, hedef bandi.
"""
import json, math, sys, copy
import numpy as np
from rsmodel.engine import Level, Session
from rsmodel.generator import geometric_ok, smart_win
from rsmodel.gen3 import kapilar, ROL_PAY
from rsmodel.egri import egri_olcu
from rsmodel import odul_v4 as O
from rsmodel.usta import usta_kazanma
from rsmodel.hedef import bant

W = np.array(json.load(open('out/policy_aug_final.json'))['w'])
TP = json.load(open('out/time_params.json'))
TAHTA = {d['lv']: d for d in json.load(open('tahtalar.json'))['levels']}
DANISMA = ('R04', 'R05')


def hakem(d, n_oyun=400):
    s = d['lv']
    r = dict(id=d.get('id'), lv=s, rol=d.get('role'), ihlal={}, notlar=[])
    t = TAHTA.get(s)
    if t is None:
        r['ihlal']['K0_slot_yok'] = 1.0
        return r
    role = t['role']
    r['rol'] = role
    for k in ('w', 'h', 'pieces', 'image'):
        if json.dumps(d.get(k)) != json.dumps(t.get(k)):
            r['ihlal'][f'K0_{k}_degismis'] = 1.0
    L = Level(d)
    if not geometric_ok(L):
        r['ihlal']['K6_geometri'] = 1.0
        return r
    if L.bombs and not smart_win(L, tries=8, seed=s):
        r['ihlal']['K6_akilli_oyuncu_kazanamiyor'] = 1.0
    sol = d.get('solution') or []
    ss = Session(L)
    for m in sol:
        if not ss.try_exit(int(m['piece']), m['dir']):
            break
    if ss.outcome != 'win':
        r['ihlal']['K6_solution_kazanmiyor'] = 1.0
    v, c0, ab = kapilar(L, role)
    r['ihlal'].update(v)
    st, hk = O.oyna(L, W, TP, n_oyun, 12345 + s, s)
    p = O.tahmin(st['win'])
    eg = egri_olcu(L, seed=s)
    if eg is not None:
        for k, dd in O.kitap(eg, hk.get('kayip_kalan'), role).items():
            if dd > 0:
                if k in DANISMA and role in ('normal', 'combo', 'breather'):
                    r['notlar'].append(f'danisma {k}: ortada bogaz yok')
                else:
                    r['ihlal'][f'K7_{k}'] = round(dd, 3)
    alt, ust, _, _ = bant(role, s)
    kritik = min(c0['pay'], key=c0['pay'].get) if c0['pay'] else None
    r.update(G=c0['G'], G_hedef=list(ROL_PAY[role]), bomba_paylari={str(k): v for k, v in c0['pay'].items()},
             bomba_cikis_hamlesi={str(k): v for k, v in c0['T'].items()},
             usta_kazanir=round(usta_kazanma(c0['T'][kritik], c0['G']) if kritik is not None else 1.0, 3),
             ortalama_oyuncu=round(p, 3), hedef=[round(alt, 3), round(ust, 3)], bantta=bool(alt <= p <= ust),
             sure_kaybi=round(st['time'], 3), bomba_kaybi=round(st['bomb'], 3), sn_parca=round(L.timer / L.n, 2),
             kilit=len(L.nails), duvar=sum(len(x) for x in L.sealed.values()), bomba=len(L.bombs),
             egri=({k: eg[k] for k in ('ilk3_min', 'bogaz_sayisi', 'en_uzun_bogaz', 'cig_goreli')} if eg else None),
             ablasyon=({'kilit': {str(k): a for k, a in ab['kilit'].items()},
                        'duvar': {f'{k[0]}{k[1]}': a for k, a in ab['duvar'].items()}} if ab else None))
    r['karar'] = 'GECTI' if not r['ihlal'] else 'KALDI'
    return r


if __name__ == '__main__':
    yol = sys.argv[1]
    n = int(sys.argv[sys.argv.index('--oyun') + 1]) if '--oyun' in sys.argv else 400
    D = json.load(open(yol))
    levels = D['levels'] if isinstance(D, dict) else D
    out = []
    for d in levels:
        r = hakem(d, n)
        out.append(r)
        print(f"{r['lv']} {r['id']} {r['rol']}: {r.get('karar', 'KALDI')} | usta payi {r.get('G')} (hedef {r.get('G_hedef')}) | "
              f"ortalama oyuncu {r.get('ortalama_oyuncu')} (hedef {r.get('hedef')}) | usta kazanir {r.get('usta_kazanir')} | "
              f"ihlal: {', '.join(r['ihlal']) or 'yok'}" + (f" | {'; '.join(r['notlar'])}" if r['notlar'] else ''), flush=True)
    json.dump(out, open('hakem_rapor.json', 'w'), ensure_ascii=False, indent=1, default=str)
    print(f"GECTI {sum(r.get('karar') == 'GECTI' for r in out)}/{len(out)}  -> hakem_rapor.json")
