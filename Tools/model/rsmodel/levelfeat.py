"""Bir bolumun tasarim ozellikleri (Excel formulunun girdileri), motordan hesaplanir."""
import math
import numpy as np
from .engine import Session
from .features import dig_set, popcount, bomb_need, bomb_plans


def design_features(L, timer_s=None, n_rand=120, seed=0):
    timer = timer_s or L.timer
    s = Session(L)
    bombs = len(L.bombs)
    fuse_min = min(L.bombs.values()) if bombs else None
    slacks = []
    for b, f in L.bombs.items():
        _, need = bomb_need(L, s, b)
        slacks.append(f - need)
    slack_min = min(slacks) if slacks else None
    chains = sum(1 for c in L.pieces if len(c) > 1)
    walls = sum(len(v) for v in L.sealed.values())
    # rastgele oyuncu ile ac/dar anlar ve celdirici
    rng = np.random.default_rng(seed)
    opens_all, narrow, single, distract, surv = [], [], [], [], 0
    for g in range(n_rand):
        s = Session(L)
        s.bombs = {}          # geometri olcusu: patlama oyunu durdurmasin (PM_69 ile ayni)
        bomb_fuse = dict(L.bombs)
        nar = sgl = 0
        dist = []
        while s.outcome is None:
            o = s.open_pieces()
            if not o:
                break
            opens_all.append(len(o))
            nar += len(o) <= 2
            sgl += len(o) == 1
            live = [(f - s.moves, b) for b, f in bomb_fuse.items() if s.is_present(b) and f - s.moves > 0]
            if live:
                f, b = min(live)
                dm = bomb_plans(L)[b] & s.present
                dist.append(sum(1 for p in o if not (dm >> p) & 1))
            s.try_exit(int(rng.choice(o)))
        surv += 0
        narrow.append(nar); single.append(sgl)
        if dist: distract.append(np.mean(dist))
    n = L.n
    return dict(
        level=L.id, version=L.version, pieces=n, timer=timer, bombs=bombs,
        fuse_min=fuse_min if fuse_min is not None else n,
        slack_min=slack_min if slack_min is not None else 99,
        locks=len(L.nails), chains=chains, walls=walls,
        sec_per_move=timer / n,
        open_mean=float(np.mean(opens_all)) if opens_all else 1.0,
        narrow_frac=float(np.mean(narrow)) / n, single_frac=float(np.mean(single)) / n,
        distract=float(np.mean(distract)) if distract else 0.0,
        p_rand=surv / n_rand,
    )


def formula_inputs(d):
    """Excel'deki girdilerden formul ozellikleri. Excel'de AYNI hesap LET icinde yapilir."""
    hb = d['bombs'] > 0
    return dict(
        bomba_sikiligi=math.exp(-max(d['slack_min'], 0) / 2) if hb else 0.0,
        erken_bomba=(1 - d['fuse_min'] / d['pieces']) if hb else 0.0,
        sure_bollugu=math.log(d['timer'] / d['pieces']),
        kilit=d['locks'] / 4,
        zincir=d['chains'] / 4,
        duvar=d['walls'] / 4,
        bomba_x_kilit=(math.exp(-max(d['slack_min'], 0) / 2) if hb else 0.0) * (d['locks'] > 0),
        bomba_x_zincir=(math.exp(-max(d['slack_min'], 0) / 2) if hb else 0.0) * (d['chains'] > 0),
        engel_x_sure=((d['locks'] + d['chains'] + d['walls']) / 4) * max(0.0, -math.log(d['timer'] / d['pieces'] / 2.5)),
    )


FORMULA_FEATS = ['bomba_sikiligi', 'erken_bomba', 'sure_bollugu', 'kilit', 'zincir', 'duvar',
                 'bomba_x_kilit', 'bomba_x_zincir', 'engel_x_sure']
