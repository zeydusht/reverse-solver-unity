"""gen3: Zeyd'in gen2 geri bildirimi (30 Kasim) KAPI olarak + odul-ceza (odul v5).

Zeyd: "41 ve 49 cok basit; eski 35 civari daha zor ve mantikliydi. En dogru oyunda bombada 1-2 hamle pay,
iki hatada kayip." gen2'nin hatasi: zorluk sureden ve pt1'e (acemi) kalibre botlarin bombaya takilmasindan
geliyordu; usta oyuncu icin engellerin anlami yoktu.

KAPILAR (gecmeyen bolum cikmaz; uretim sirasinda her ihlal agir ceza):
  K1 usta payi G (en dogru oyunda bosa yapilabilecek hamle) rol bandinda
  K2 sus bomba yok: her bombanin kendi payi <= G + tolerans (ilk hamlelerde serbestce cikan uzun fitil yok)
  K3 her kilit ise yarar: cikarinca bolum kolaylasir (G artar ya da dar an azalir)
  K4 her duvar ise yarar: ayni ablasyon testi
  K5 sure 1,7-2,3 sn/parca: zorluk sureyle degil engelle
  K6 adil: usta kazaniyor, akilli oyuncu kazaniyor
  K7 elestirmen (psikoloji ajani): kitabin kurallari R03-R09, zorda R17
ODUL (kapilarin icinde): v3 botlarinin ilk deneme tahmini PM_82 bandina yakin (ikinci olcu), zor bolumde usta da
zorlanir, son saniye / az kalmisti, erken olum ve merkez cezasi.
"""
import copy, math
import numpy as np
from .engine import Level, Session, DIRS
from .usta import usta_plan, tam_yol, en_kisa_kazi, usta_kazanma, _bits
from .hedef import bant

ROL_PAY = {'normal': (3, 6), 'combo': (3, 6), 'hard': (1, 2), 'veryhard': (0, 1), 'breather': (6, 10 ** 6)}
SUS_TOL = {'normal': 3, 'combo': 3, 'hard': 2, 'veryhard': 2, 'breather': 10 ** 6}
SN_P = (1.6, 2.3)        # Zeyd 1,7 dedi; sevdigi zor bolumler (24, 34) 1,61-1,66: sinir 1,6 (dogrulama, EGITIM §11)
EN_AZ_BOMBA = {'hard': 1, 'veryhard': 1}
EN_COK = {'duvar': 4, 'kilit': 3}
EN_AZ_KAZI = 4   # bomba en erken 4. cikista alinabilir (ilk 3 hamlede serbest bomba yok)


def _acik(L, pres, nl):
    return [p for p in L.free_pieces(pres) if nl.get(p, 0) <= 0]


def secenek_yolu(L, sira):
    """Usta yolu: bombalar en iyi sirayla; bombalar bitince 'secenekleri acik tut' (bir sonraki adimda en cok acik
    parca birakan hamle). Donus: yol, her adimdan onceki (tahta, kilitler), acik parca sayilari, kazandi mi."""
    r = tam_yol(L, sira)
    # bombalar bittikten sonraki kismi 'acik tut' politikasiyla yeniden kur
    s = Session(L)
    yol, durum, acik = [], [], []
    bomba_son = max([i for i, (p, d) in enumerate(r['yol']) if p in L.bombs], default=-1)
    for i, (p, d) in enumerate(r['yol'][:bomba_son + 1]):
        durum.append((s.present, dict(s.nails)))
        acik.append(len(s.open_pieces()))
        if not s.try_exit(p, d):
            return dict(yol=yol, durum=durum, acik=acik, kazandi=False)
        yol.append((p, d))
    while s.outcome is None:
        o = s.open_pieces()
        if not o:
            fr = L.free_pieces(s.present)
            if not fr:
                break
            o = fr
        durum.append((s.present, dict(s.nails)))
        acik.append(len(s.open_pieces()))
        if len(o) == 1:
            p = o[0]
        else:
            def sonra(q):
                c = s.clone(); c.try_exit(q)
                return len(c.open_pieces())
            p = max(o, key=lambda q: (sonra(q), -q))
        d = L.exit_dirs(s.present, p)[0]
        s.try_exit(p, d)
        yol.append((p, d))
    return dict(yol=yol, durum=durum, acik=acik, kazandi=s.outcome == 'win')


def cekirdek(L):
    """Kapilarin ucuz cekirdegi: usta payi, bomba paylari, dar anlar."""
    u = usta_plan(L)
    y = secenek_yolu(L, u['sira'] or [])
    n = len(y['acik'])
    k = max(1, math.ceil(0.3 * n))
    dar = sum(1 for a in y['acik'][:max(0, n - k)] if a <= 2)      # cigdan once, 2 ya da daha az acik parca
    return dict(G=u['G'], pay=u['pay'], T=u['T'], sira=u['sira'], yol=y['yol'], durum=y['durum'],
                acik=y['acik'], dar=dar, kazandi=y['kazandi'] and (u['G'] is None or u['G'] >= 0))


def _ham(L):
    return copy.deepcopy(L.raw)


def ablasyon(L, c0):
    """Her kilit ve duvar icin: o engel olmasa bolum usta icin kolaylasir mi?"""
    out = {'kilit': {}, 'duvar': {}}
    for q in list(L.nails):
        raw = _ham(L); raw['nails'] = {k: v for k, v in raw['nails'].items() if int(k) != q}
        c1 = cekirdek(Level(raw))
        kolay = (c0['G'] is not None and c1['G'] is not None and c1['G'] > c0['G']) or c1['dar'] < c0['dar']
        out['kilit'][q] = dict(etkili=bool(kolay), G0=c0['G'], G1=c1['G'], dar0=c0['dar'], dar1=c1['dar'])
    for side, lanes in L.sealed.items():
        for ln in lanes:
            raw = _ham(L)
            raw['sealed'] = {k: [x for x in v if not (k == side and x == ln)] for k, v in raw['sealed'].items()}
            raw['sealed'] = {k: v for k, v in raw['sealed'].items() if v}
            c1 = cekirdek(Level(raw))
            kolay = (c0['G'] is not None and c1['G'] is not None and c1['G'] > c0['G']) or c1['dar'] < c0['dar']
            out['duvar'][(side, ln)] = dict(etkili=bool(kolay), G0=c0['G'], G1=c1['G'], dar0=c0['dar'], dar1=c1['dar'])
    return out


def kapilar(L, role, ablasyon_yap=True):
    """Kapi ihlalleri: {ad: derece} (0 = gecti). Pahali olcumler, ucuzlar gectiyse yapilir."""
    v = {}
    c0 = cekirdek(L)
    lo, hi = ROL_PAY[role]
    G = c0['G']
    nb = len(L.bombs)
    if nb < EN_AZ_BOMBA.get(role, 0):
        v['K1_bomba_yok'] = 1.0
    elif G is not None:
        if G < lo:
            v['K1_pay'] = (lo - G) / max(1, lo)
        elif G > hi:
            v['K1_pay'] = (G - hi) / max(1, hi)
    if G is not None and G >= 0:
        tol = SUS_TOL[role]
        for b, pb in c0['pay'].items():
            if pb > G + tol:
                v[f'K2_sus_bomba_{b}'] = (pb - G - tol) / 5.0
    for b in L.bombs:                                           # Zeyd: "ilk hamlelerde serbestce cikan sus bomba yok"
        need = en_kisa_kazi(L, b, L.full_mask(), 20000, L.nails)[1]
        if need < EN_AZ_KAZI:
            v[f'K2_ilk_hamle_bomba_{b}'] = (EN_AZ_KAZI - need) / EN_AZ_KAZI
    spp = L.timer / L.n
    if spp < SN_P[0] - 1e-9:
        v['K5_sure'] = (SN_P[0] - spp) / 0.3
    elif spp > SN_P[1] + 1e-9:
        v['K5_sure'] = (spp - SN_P[1]) / 0.3
    if not c0['kazandi']:
        v['K6_usta_kazanamiyor'] = 1.0
    nd = sum(len(x) for x in L.sealed.values())
    if nd > EN_COK['duvar']:                                    # amacli az engel; fazlasi zaten ihlal (ablasyon pahali)
        v['K4_fazla_duvar'] = (nd - EN_COK['duvar']) / 3.0
    if len(L.nails) > EN_COK['kilit']:
        v['K3_fazla_kilit'] = (len(L.nails) - EN_COK['kilit']) / 2.0
    ab = None
    if ablasyon_yap and not any(k.startswith('K1') or k.startswith('K6') or 'fazla' in k for k in v):
        ab = ablasyon(L, c0)
        for q, a in ab['kilit'].items():
            if not a['etkili']:
                v[f'K3_kilit_{q}'] = 0.5
        for w, a in ab['duvar'].items():
            if not a['etkili']:
                v[f'K4_duvar_{w[0]}{w[1]}'] = 0.5
    return v, c0, ab


def ihlal_cezasi(v):
    """Her ihlal 6 puan + dereceye gore en cok 4 puan; ana kapilar (K1 usta payi, K6 adillik) 12 + 6.
    Boylece 'tek ihlal ama pay yanlis' aday, 'pay dogru ama iki kucuk ihlal' adayin onune gecemez (48'de oldu)."""
    t = 0.0
    for k, d in v.items():
        t += (12.0 + 6.0 * min(1.0, d)) if (k.startswith('K1') or k.startswith('K6')) else (6.0 + 4.0 * min(1.0, d))
    return t


# (gen3 tasarimci operatorleri bu kitte yok: iki modelin yaklasimi ayri kalsin)
