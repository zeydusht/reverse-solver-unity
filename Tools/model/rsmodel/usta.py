"""Usta oyuncu (gen3): bomba planli en kisa yol ve Zeyd'in istedigi olculer.

Zeyd (30 Kasim): "en dogru oyunda bombada 1-2 hamle pay, iki hatada kayip". Bu dosya o "en dogru oyunu" hesaplar.
- en_kisa_kazi: bir parcayi cikarmak icin gereken en az cikis (dal-sinir; her gereken parca icin bir cikis yonu
  secilir, dongu yaratan secim elenir). PM69'daki `slack_true` ile ayni tanim (bomba basina pay = fitil - kazi).
- usta_plan: bombalarin her sirasi denenir; her bomba icin en kisa kazi, kilitler bekletir (beklerken baska parca
  cikar). Ortak pay G = max_sira min_bomba (fitil - cikis hamlesi). Insan dilinde: en dogru oyunda bomba patlamadan
  once kac hamle bosa yapilabilir.
- olcu_gen3: hata payi, bomba basina pay (sus bomba), kilitlerin karara etkisi, duvarlarin etkisi, sn/parca,
  hatali usta botun kazanma orani.
"""
import itertools, math
import numpy as np
from .engine import Level, Session, DIRS


def _bits(m):
    while m:
        low = m & -m
        yield low.bit_length() - 1
        m ^= low


def kume_suresi(L, kume, target, present, nails, sinir=10 ** 9):
    """Kumeyi (hedef dahil) kilit sayaclariyla cikarmak kac hamle surer. Kilit beklenirken baska parca cikar
    (bosa hamle; sayilir). Supap: serbest parcalarin hepsi kilitliyse en kucuk sayacli acilir."""
    pres = present
    nl = dict(nails)
    moves = 0
    while (pres >> target) & 1:
        if moves >= sinir:
            return moves
        free = L.free_pieces(pres)
        if not free:
            return 10 ** 9
        acik = [p for p in free if nl.get(p, 0) <= 0]
        if not acik:                                            # supap
            q = min(free, key=lambda p: nl.get(p, 0))
            nl[q] = 0
            acik = [q]
        al = [p for p in acik if (kume >> p) & 1]
        p = al[0] if al else next((q for q in acik if not (kume >> q) & 1), acik[0])
        pres &= ~(1 << p)
        moves += 1
        for k in list(nl):
            if nl[k] > 0:
                nl[k] -= 1
    return moves


def en_kisa_kazi(L, target, present, butce=40000, nails=None):
    """Hedefi cikarmak icin gereken en az cikis (hedef dahil). Dal-sinir, butceli. Kilitler varsa her tam kume
    icin sure kilit beklemesiyle hesaplanir (PM69 slack_true ile ayni tanim).
    Donus (maske, sayi, kesin_mi)."""
    tb = 1 << target
    best = [None, 10 ** 9]
    dugum = [0]
    nails = {k: v for k, v in (nails or {}).items() if v > 0 and (present >> k) & 1}
    # baslangic ust siniri: isin aramasi plani (features.plan_dig); dal-sinir daha iyisini arar
    try:
        from .features import plan_dig
        pm, _ = plan_dig(L, target, present=present)
        pm &= present | tb
        if pm and (pm >> target) & 1:
            sure0 = kume_suresi(L, pm, target, present, nails) if nails else bin(pm).count('1')
            if sure0 < 10 ** 9:
                best[0], best[1] = pm, sure0
    except Exception:
        pass

    def ara(req, frontier, anc):
        # req: gereken parcalar maskesi; frontier: yon secilecek parcalar listesi; anc: parca -> ata maskesi
        dugum[0] += 1
        if dugum[0] > butce:
            return
        n_req = bin(req).count('1')
        if n_req >= best[1]:
            return
        if not frontier:
            sure = kume_suresi(L, req, target, present, nails, best[1]) if (nails and any((req >> k) & 1 for k in nails)) else n_req
            if sure < best[1]:
                best[0], best[1] = req, sure
            return
        p = frontier[0]
        rest = frontier[1:]
        secenek = []
        for di in range(4):
            if L.wall[p][di]:
                continue
            blk = L.S[p][di] & present
            if blk & anc[p]:                                       # dongu: atasi bu parcanin yolunda
                continue
            yeni = blk & ~req
            secenek.append((bin(yeni).count('1'), di, blk, yeni))
        secenek.sort()
        for k, di, blk, yeni in secenek:
            if n_req + k >= best[1]:
                break
            anc2 = dict(anc)
            for q in _bits(blk):
                anc2[q] = anc2.get(q, 0) | anc[p] | (1 << p)
            ara(req | yeni, rest + list(_bits(yeni)), anc2)

    ara(tb, [target], {target: 0})
    if best[0] is None:
        return None, 10 ** 9, False
    return best[0], best[1], dugum[0] <= butce


def _sira(L, kume, s):
    """Kumeden su an cikabilen (geometrik serbest, kilitsiz) parcalar."""
    return [p for p in s.open_pieces() if (kume >> p) & 1]


def plan_uygula(L, sira, butce=40000, kayit=False):
    """Bombalari verilen sirayla kurtaran oyun. Donus: dict(T: bomba->cikis hamlesi, yol, ok)."""
    s = Session(L)
    T = {}
    yol = []
    for b in sira:
        if b not in s.bombs or not s.is_present(b):
            continue
        kume, need, _ = en_kisa_kazi(L, b, s.present, butce, s.nails)
        if kume is None:
            return dict(T=T, yol=yol, ok=False, s=s)
        guard = 0
        while s.is_present(b) and s.outcome is None and guard < 400:
            guard += 1
            aday = _sira(L, kume, s)
            if b in aday:
                p = b
            elif aday:
                p = aday[0]
            else:                                               # kilit bekleniyor: baska bombanin kazisi ya da bosa hamle
                o = s.open_pieces()
                if not o:
                    fr = L.free_pieces(s.present)               # supap oyunda kendiliginden; burada da serbesti bekle
                    if not fr:
                        return dict(T=T, yol=yol, ok=False, s=s)
                    o = fr
                sonraki = 0
                for b2 in sira:
                    if b2 != b and b2 in s.bombs and s.is_present(b2):
                        k2, _, _ = en_kisa_kazi(L, b2, s.present, butce // 4, s.nails)
                        sonraki |= (k2 or 0)
                yararli = [q for q in o if (sonraki >> q) & 1]
                p = yararli[0] if yararli else o[0]
            d = L.exit_dirs(s.present, p)[0]
            s.try_exit(p, d)
            yol.append((p, d))
            if p in L.bombs:
                T[p] = s.moves
        if s.outcome == 'bomb':
            return dict(T=T, yol=yol, ok=False, s=s)
    return dict(T=T, yol=yol, ok=True, s=s)


def usta_plan(L, butce=40000):
    """En iyi bomba sirasi ve ortak pay. Bombasiz bolumde G = None."""
    bombs = list(L.bombs)
    if not bombs:
        return dict(G=None, sira=[], T={}, pay={}, ok=True)
    en_iyi = None
    sirlar = list(itertools.permutations(bombs)) if len(bombs) <= 4 else \
        [tuple(sorted(bombs, key=lambda b: L.bombs[b]))]
    for sira in sirlar:
        r = plan_uygula(L, sira, butce)
        if not r['ok'] or len(r['T']) < len(bombs):
            # patladiysa ya da bitmediyse: pay negatif say
            T = dict(r['T'])
            for b in bombs:
                T.setdefault(b, 10 ** 6)
        else:
            T = r['T']
        pay = {b: L.bombs[b] - T[b] for b in bombs}
        G = min(pay.values())
        if en_iyi is None or G > en_iyi['G']:
            en_iyi = dict(G=G, sira=list(sira), T=T, pay=pay, ok=r['ok'])
    return en_iyi


def tek_bomba_pay(L, butce=40000):
    """PM69 tanimi: bomba basina fitil - en kisa kazi (tek basina)."""
    out = {}
    for b, f in L.bombs.items():
        _, need, kesin = en_kisa_kazi(L, b, L.full_mask(), butce, L.nails)
        out[b] = (f - need, kesin)
    return out


def tam_yol(L, sira, butce=40000):
    """Usta yolu: bombalar verilen sirayla, sonra kalan parcalar (kazanmaya kadar). Her adimdaki tahta kaydedilir."""
    r = plan_uygula(L, sira, butce)
    s = r['s']
    while r['ok'] and s.outcome is None:
        o = s.open_pieces() or L.free_pieces(s.present)
        if not o:
            break
        p = o[0]
        d = L.exit_dirs(s.present, p)[0]
        s.try_exit(p, d)
        r['yol'].append((p, d))
    # durumlari yeniden oyna (her adimdan once tahta + kilitler)
    s2 = Session(L)
    durum = []
    for p, d in r['yol']:
        durum.append((s2.present, dict(s2.nails)))
        if not s2.try_exit(p, d):
            break
    r['durum'] = durum
    r['kazandi'] = s2.outcome == 'win'
    return r


def duvar_etkisi(L, durum):
    """Her kapali kenar (yon, serit) icin: usta yolunun bir adiminda, o duvar olmasa serbest olacak ama simdi
    serbest olmayan bir parca var mi (zorlayan duvar) ve en az bir cikisi kapatiyor mu (zayif tanim)."""
    out = {}
    for side, lanes in L.sealed.items():
        for ln in lanes:
            raw = dict(L.raw)
            sl = {k: [x for x in v if not (k == side and x == ln)] for k, v in L.sealed.items()}
            raw['sealed'] = {k: v for k, v in sl.items() if v}
            L0 = Level(raw)
            guclu = zayif = False
            di = DIRS.index(side)
            for pres, _ in durum:
                f1 = set(L.free_pieces(pres)); f0 = set(L0.free_pieces(pres))
                if f0 - f1:
                    guclu = True
                for p in _bits_list(pres):
                    if L.wall[p][di] and not L0.wall[p][di] and (L0.S[p][di] & pres) == 0:
                        zayif = True
                        break
                if guclu:
                    break
            out[(side, ln)] = dict(guclu=guclu, zayif=zayif)
    return out


def _bits_list(m):
    return list(_bits(m))


def kilit_etkisi(L, durum):
    """Her kilit icin: usta yolunda parca geometrik serbestken hala kilitli oldugu bir an var mi?
    Yoksa kilit kendiliginden aciliyor (Zeyd: 49'daki 11'lik kilit)."""
    out = {}
    for q, c in L.nails.items():
        bagli = False
        ilk_serbest = None
        for i, (pres, nl) in enumerate(durum):
            if not (pres >> q) & 1:
                break
            if q in L.free_pieces(pres):
                if ilk_serbest is None:
                    ilk_serbest = i
                if nl.get(q, 0) > 0:
                    bagli = True
                    break
        out[q] = dict(sayac=c, ilk_serbest=ilk_serbest, bagli=bagli)
    return out


def usta_kazanma(T_kritik, G, eps=0.10):
    """Her hamlede eps olasilikla bosa hamle yapan usta: kritik bombaya kadar G'den fazla hata yaparsa kaybeder."""
    if G is None:
        return 1.0
    if G < 0:
        return 0.0
    n = int(T_kritik)
    return float(sum(math.comb(n, k) * eps ** k * (1 - eps) ** (n - k) for k in range(0, min(G, n) + 1)))


def olcu_gen3(L, butce=40000, eps=0.10):
    u = usta_plan(L, butce)
    sira = u['sira'] if u['sira'] else []
    r = tam_yol(L, sira, butce)
    durum = r['durum']
    tek = tek_bomba_pay(L, butce)
    kritik = min(u['pay'], key=u['pay'].get) if u['pay'] else None
    T_kr = u['T'][kritik] if kritik is not None else 0
    duv = duvar_etkisi(L, durum) if L.sealed else {}
    kil = kilit_etkisi(L, durum) if L.nails else {}
    return dict(
        G=u['G'], sira=sira, pay=u['pay'], T=u['T'], tek_pay={b: v[0] for b, v in tek.items()},
        usta_kazandi=r['kazandi'], adim=len(r['yol']),
        sn_parca=L.timer / L.n,
        duvar_guclu=sum(v['guclu'] for v in duv.values()), duvar_zayif=sum(v['zayif'] for v in duv.values()), duvar=len(duv),
        kilit_bagli=sum(v['bagli'] for v in kil.values()), kilit=len(kil), kilit_ayrinti=kil,
        usta_kazanma=usta_kazanma(T_kr, u['G'], eps), yol=r['yol'])
