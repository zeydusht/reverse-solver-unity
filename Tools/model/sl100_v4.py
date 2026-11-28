"""sl100 (soft launch'in 100 bolumu): on-kayit kalitesinde tahmin, iki model.

  v3      : uretimdeki model (policy_aug_final + time_params, simulate() varsayilanlari, kalibrasyon = sim_cv katlarinin ortalamasi)
  v4aday  : ayni secim agirliklari, beta 0.8, nufus = butun pt1 oyunculari kendi hizlariyla; kalibrasyon pt1'in 40 bolumunde
Her iki modelde nokta tahmin ve aralik, sinavdan bulunan kayma (mu) ve hata (tau) ile (belirsizlik.py).
40. bolumden sonrasi pt1 verisinin disinda: tau 1,25 ile buyutulur (disdegerleme payi).

Kullanim: python sl100_v4.py v3 | v4aday | birlestir
"""
import json, math, sys
import numpy as np, pandas as pd
from scipy.special import expit, logit
from rsmodel.engine import load_set
from rsmodel.sim import Bot, play, simulate, summarize
from rsmodel.hedef import bant
from belirsizlik import gercek_araligi, onsel_m

OUT = 'out/v4'
SL = load_set('../../Assets/_Game/Levels/sl100.json')
PT = load_set('../../Assets/_Game/Levels/redesign.json')
W = np.array(json.load(open('out/policy_aug_final.json'))['w'])
tp = json.load(open('out/time_params.json'))
B = json.load(open(f'{OUT}/belirsizlik.json'))
lg = lambda p: np.log((p + 0.02) / (1.02 - p))
sg = lambda z: 1 / (1 + np.exp(-z))


def nufus_oyna(L, hiz, beta, k, seed):
    rng = np.random.default_rng(seed)
    games = []
    for p, sp in hiz.items():
        b = Bot(W, tp, beta=beta, speed=sp, rng=rng)
        for _ in range(k):
            games.append(play(L, b, record=True, slot=L.lv))
    return summarize(games, L)


def calis_v3():
    sv = pd.read_csv('out/sim_cv_levels.csv'); sv = sv[sv.model == 'aug']
    a, b = float(sv.a.mean()), float(sv.b.mean())
    rows = []
    for i, L in enumerate(SL):
        st = simulate(L, W, tp, n_games=400, seed=1000 + i, slot=L.lv)
        rows.append(dict(id=L.id, version=L.version, slot=L.lv, sim=st['win'], calib=float(sg(a + b * lg(st['win']))), **{f'st_{k}': v for k, v in st.items()}))
        if i % 20 == 0: print('v3', i, flush=True)
    pd.DataFrame(rows).assign(kal_a=a, kal_b=b).to_csv(f'{OUT}/sl100_v3_ham.csv', index=False)


def calis_v4():
    import v4_oyuncu_bot as M
    hiz, _ = M.hizlar(M.levels)
    hiz = {p: hiz.get(p, 0.0) for p in M.OYUNCULAR}
    # kalibrasyon: pt1'in 40 bolumu, ayni nufus ve beta ile
    x, y, wt = [], [], []
    for i, L in enumerate(PT):
        st = nufus_oyna(L, hiz, 0.8, 8, seed=500 + i)
        x.append(lg(st['win'])); y.append(lg(M.real[L.id])); wt.append(M.nreal[L.id])
    x, y, wt = np.array(x), np.array(y), np.array(wt, float)
    ab = np.linalg.lstsq(np.column_stack([np.ones(len(x)), x]) * np.sqrt(wt)[:, None], y * np.sqrt(wt), rcond=None)[0]
    print('v4 kalibrasyon', ab, flush=True)
    rows = []
    for i, L in enumerate(SL):
        st = nufus_oyna(L, hiz, 0.8, 8, seed=2000 + i)
        rows.append(dict(id=L.id, version=L.version, slot=L.lv, sim=st['win'], calib=float(sg(ab[0] + ab[1] * lg(st['win']))), **{f'st_{k}': v for k, v in st.items()}))
        if i % 20 == 0: print('v4', i, flush=True)
    pd.DataFrame(rows).assign(kal_a=ab[0], kal_b=ab[1]).to_csv(f'{OUT}/sl100_v4aday_ham.csv', index=False)


def durum(p_alt, p_ust):
    """Gercek oranin banda gore yeri, model belirsizligiyle."""
    if p_ust >= 0.8: return 'kesin kolay'
    if p_alt >= 0.8: return 'kesin zor'
    if p_ust >= 0.5: return 'olasi kolay'
    if p_alt >= 0.5: return 'olasi zor'
    return 'bantta ya da belirsiz'


def birlestir():
    info = {L.id: L for L in SL}
    out = []
    for m, dosya, anahtar in [('v3', 'sl100_v3_ham.csv', 'v3_aug'), ('v4aday', 'sl100_v4aday_ham.csv', 'beta_0.8')]:
        d = pd.read_csv(f'{OUT}/{dosya}')
        mu, tau0 = B[anahtar]['mu'], B[anahtar]['tau']
        for _, r in d.iterrows():
            L = info[r.id]
            tau = tau0 * (1.25 if r.slot > 40 else 1.0)
            lo80, mid, hi80 = gercek_araligi(r.calib, mu, tau, 0.8)
            lo90, _, hi90 = gercek_araligi(r.calib, mu, tau, 0.9)
            alt, ust, ana, acik = bant(L.role, r.slot)
            c = logit(np.clip(r.calib, 0.01, 0.99)) + mu
            from scipy.stats import norm
            p_ust = float(1 - norm.cdf((logit(min(ust, 0.995)) - c) / tau)) if ust < 1 else 0.0   # gercek oran bandin ustunde
            p_alt = float(norm.cdf((logit(alt) - c) / tau))                                        # bandin altinda
            kay = max(r.st_bomb + r.st_time, 1e-9)
            out.append(dict(model=m, slot=int(r.slot), level_id=r.id, level_version=int(r.version), role=L.role,
                            hedef_alt=alt, hedef_ust=ust, ana_kayip=ana,
                            p_win1=round(mid, 4), p_win1_lo=round(lo80, 4), p_win1_hi=round(hi80, 4),
                            p_win1_lo90=round(lo90, 4), p_win1_hi90=round(hi90, 4),
                            p_fail_bomb=round((1 - mid) * r.st_bomb / kay, 4), p_fail_time=round((1 - mid) * r.st_time / kay, 4),
                            mean_left_frac=round(r.st_left_win, 3), sim_ham=round(r.sim, 4), calib=round(r.calib, 4),
                            yakin_kacis=round(r.st_near_win, 3), az_kalmisti=round(r.st_near_loss, 3), aha=round(r.st_aha, 2),
                            ezber=round(r.st_death_conc, 3), erken_olum=round(r.st_early_loss, 3), n_sims=int(r.st_n_games),
                            mu=mu, tau=round(tau, 3), onsel_m=round(onsel_m(mid, tau), 1),
                            p_bant_ustu=round(p_ust, 3), p_bant_alti=round(p_alt, 3), durum=durum(p_alt, p_ust),
                            pieces=L.n, timer=L.timer, bombs=len(L.bombs), fuse_min=min(L.bombs.values()) if L.bombs else None))
    df = pd.DataFrame(out)
    df.to_csv(f'{OUT}/sl100_tahmin.csv', index=False)
    for m, g in df.groupby('model'):
        print(m); print(g.groupby(['role', 'durum']).size().unstack(fill_value=0).to_string()); print()


if __name__ == '__main__':
    {'v3': calis_v3, 'v4aday': calis_v4, 'birlestir': birlestir}[sys.argv[1]]()
