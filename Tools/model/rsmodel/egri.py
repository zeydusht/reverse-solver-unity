"""Bolum ici secenek egrisi (kitabin olcusu): cozum yolu boyunca her adimda kac "secenek" var.

Secenek = o an cikarilabilir ve kazanmayi acik birakan parca (BOLUM_TASARIM_KITABI §C). Oyunumuzda yanlis hamle
yalniz bombadan dogar (kitap D2.1): bomba yokken her cikarilabilir parca secenektir; bomba varken her aday hamle
bombaya oncelik veren oyuncuyla birkac kez denenir. Resmi olcer Unity'deki HikayeEgrisi; bu onun vekili.
"""
import math
import numpy as np
from .engine import Session
from .generator import bomb_need


def _akilli_hamle(L, s, rng):
    o = s.open_pieces()
    if not o:
        return None
    live = [(f, b) for b, f in s.bombs.items() if s.is_present(b)]
    for f, b in sorted(live, key=lambda fb: fb[0] - bomb_need(L, s, fb[1])[1]):
        m, need = bomb_need(L, s, b)
        cand = [p for p in o if (m >> p) & 1]
        if cand:
            return b if b in cand else cand[int(rng.integers(len(cand)))]
    return o[int(rng.integers(len(o)))]


def kazanir(L, s0, tries, rng):
    for _ in range(tries):
        s = s0.clone()
        while s.outcome is None:
            p = _akilli_hamle(L, s, rng)
            if p is None:
                break
            s.try_exit(p)
        if s.outcome == 'win':
            return True
    return False


def kazanma_sirasi(L, tries=200, seed=0):
    """Bombaya oncelik veren akilli oyuncunun kazandigi bir oyunun hamleleri (kurallara uygun)."""
    rng = np.random.default_rng(seed)
    for _ in range(tries):
        s = Session(L); moves = []
        while s.outcome is None:
            p = _akilli_hamle(L, s, rng)
            if p is None:
                break
            d = L.exit_dirs(s.present, p)[0]
            s.try_exit(p, d)
            moves.append({'piece': int(p), 'dir': d})
        if s.outcome == 'win':
            return moves, True
    pres = L.full_mask(); sol = []
    while pres:
        p = L.free_pieces(pres)[0]
        sol.append({'piece': p, 'dir': L.exit_dirs(pres, p)[0]})
        pres &= ~(1 << p)
    return sol, False


def adimlar(L, yol, tries=6, seed=0):
    rng = np.random.default_rng(seed)
    s = Session(L); out = []
    for m in yol:
        rem = s.open_pieces()
        live = {b: f for b, f in s.bombs.items() if s.is_present(b)}
        if live:
            ok = []
            for p in rem:
                c = s.clone(); c.try_exit(p)
                if c.outcome == 'win' or (c.outcome is None and kazanir(L, c, tries, rng)):
                    ok.append(p)
        else:
            ok = rem
        out.append(dict(rem=len(rem), ok=len(ok), kalan=bin(s.present).count('1'), bombs=live, move=m['piece']))
        if not s.try_exit(m['piece'], m['dir']):
            break
    return out


def kosular(ch):
    """Art arda tek secenekli adim bloklarinin uzunluklari."""
    runs, run = [], 0
    for c in list(ch) + [0]:
        if c == 1:
            run += 1
        elif run:
            runs.append(run); run = 0
    return runs


def egri_olcu(L, seed=0, tries=6):
    """Kitabin kurallarina giden olculer. Yol bulunamazsa None.

    Bogaz yalniz son %30'dan (cig bolgesi) once sayilir: sondaki 2-4 parcanin tirnakla zorunlu sirayla cikmasi
    "dugum" degil. v4.1'in ilk surumu bunu sayiyordu ve uretici 42 normal bolumun 38'inde bogazi sona koydu (Ders 39)."""
    yol, kural = kazanma_sirasi(L, tries=60, seed=seed)
    if not kural:
        return None
    st = adimlar(L, yol, tries=tries, seed=seed)
    n = len(st)
    ch = [x['ok'] for x in st]
    k = max(1, math.ceil(n * 0.30))
    runs = kosular(ch[:n - k])                                  # dugum cigdan once (K2: dar -> genisle -> dar -> cig)
    tail = st[-k:]
    cikis = {x['move']: i + 1 for i, x in enumerate(st)}
    return dict(ilk3_min=min(ch[:3]) if n else 0,
                ilk_tuzak=(st[0]['rem'] - st[0]['ok']) / st[0]['rem'] if n and st[0]['rem'] else 0.0,
                bogaz_sayisi=sum(r >= 2 for r in runs), en_uzun_bogaz=max(runs, default=0),
                cig_goreli=float(np.mean([x['ok'] / max(1, x['kalan']) for x in tail])) if n else 0.0,
                fitil_ok=all(f < n for f in L.bombs.values()),
                bomba_cikis={b: cikis.get(b) for b in L.bombs}, egri=ch)
