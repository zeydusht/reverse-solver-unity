"""Model v4b: botun karar keskinligini (beta) bolum SONUCLARINA gore ayarlamak.

Secim beyni hamle hamle egitiliyor (her karar ani ayri). Ama bir bolum 30-60 karardan olusan bir zincir;
hamle basina dogru olan bir bot, zincirde insandan daha savruk kalabilir (taklit ogrenmesinin bilinen sorunu:
kucuk hatalar birikir). Burada beta (botun ne kadar "emin" sectigi) birkac degerde denenir ve egitim
bolumlerinin gercek ilk deneme sonuclarina en iyi uyan secilir. Sonra gorulmemis bolumler tahmin edilir.

Ek olarak "istif" (stacking): kalibre simulator + tasarim ozelliklerinden biri (bomba sikiligi, erken bomba,
sure bollugu), cezali dogrusal model, ozellik ve ceza egitim bolumlerinde ic sinavla secilir.

Nufus: butun pt1 oyunculari, her biri kendi hiziyla (v4a'da en iyi log kayip buydu); secim agirliklari ortak.
Kullanim: python v4_keskinlik.py kat 0 1 2 / ozet
"""
import json, math, os, sys, time
import numpy as np, pandas as pd
import v4_oyuncu_bot as M
from rsmodel.policy import fit_linear
from rsmodel.sim import Bot, play

BETAS = [0.8, 1.0, 1.3, 1.7, 2.2]
OUT = 'out/v4b'
os.makedirs(OUT, exist_ok=True)
DF = pd.read_csv('out/pt1_design_features.csv').set_index('level_id')
OZ = ['bomba_sikiligi', 'erken_bomba', 'sure_bollugu']


def sim_beta(L, w, hiz, beta, seed, toplam=160):
    rng = np.random.default_rng(seed)
    k = max(3, int(math.ceil(toplam / len(M.OYUNCULAR))))
    oran = []
    for p in M.OYUNCULAR:
        b = Bot(w, M.tp, beta=beta, speed=hiz.get(p, 0.0), rng=rng)
        oran.append(sum(play(L, b, slot=M.slot[L.id])['outcome'] == 'win' for _ in range(k)) / k)
    return float(np.mean(oran))


def kat(fi):
    t0 = time.time()
    te = M.FOLDS[fi]
    trl = [l for l in M.levels if l not in te]
    ids = np.flatnonzero(np.isin(M.LEV, trl))
    w = fit_linear([(M.F[i], M.CHOSEN[i]) for i in ids])
    hiz, _ = M.hizlar(trl)
    sims = {}
    for beta in BETAS:
        sims[str(beta)] = {lid: sim_beta(M.Ls[lid], w, hiz, beta, seed=fi * 1000 + j) for j, lid in enumerate(M.levels)}
        print('kat', fi, 'beta', beta, round(time.time() - t0), 's', flush=True)
    json.dump(dict(kat=fi, sims=sims), open(f'{OUT}/kat{fi}.json', 'w'))


def kalibre(x, y, wt):
    Xm = np.column_stack([np.ones(len(x)), x])
    return np.linalg.lstsq(Xm * np.sqrt(wt)[:, None], y * np.sqrt(wt), rcond=None)[0]


def binom_ll(q, real, n):
    q = np.clip(q, 0.01, 0.99); wv = np.round(real * n)
    return float((wv * np.log(q) + (n - wv) * np.log(1 - q)).sum())


def istif_fit(x, Z, y, wt, lam):
    """logit(real) = a + b*logit(sim) + c*z; c ridge cezali (a, b cezasiz)."""
    X = np.column_stack([np.ones(len(x)), x, Z])
    R = np.diag([0.0, 0.0] + [lam] * Z.shape[1])
    W = np.diag(wt)
    return np.linalg.solve(X.T @ W @ X + R, X.T @ W @ y)


def ozet():
    lg, sg = M.lg, M.sg
    rows, secim = [], []
    zstd = {c: (DF[c].mean(), DF[c].std()) for c in OZ}
    for fi in range(5):
        k = json.load(open(f'{OUT}/kat{fi}.json'))
        te = M.FOLDS[fi]
        trl = [l for l in M.levels if l not in te]
        y = np.array([lg(M.real[l]) for l in trl]); wt = np.array([M.nreal[l] for l in trl], float)
        rtr = np.array([M.real[l] for l in trl])
        en_iyi, ll_tab = None, {}
        for b, sim in k['sims'].items():
            x = np.array([lg(sim[l]) for l in trl])
            ab = kalibre(x, y, wt)
            ll_tab[b] = binom_ll(sg(ab[0] + ab[1] * x), rtr, wt)
        bstar = max(ll_tab, key=ll_tab.get)
        secim.append(dict(kat=fi, beta=float(bstar), ll=ll_tab))
        for b, sim in k['sims'].items():
            x = np.array([lg(sim[l]) for l in trl]); ab = kalibre(x, y, wt)
            for l in te:
                rows.append(dict(kat=fi, level=l, slot=M.slot[l], model=f'beta_{b}', real=M.real[l], n=M.nreal[l],
                                 sim=sim[l], calib=float(sg(ab[0] + ab[1] * lg(sim[l])))))
        sim = k['sims'][bstar]
        x = np.array([lg(sim[l]) for l in trl]); ab = kalibre(x, y, wt)
        for l in te:
            rows.append(dict(kat=fi, level=l, slot=M.slot[l], model='v4b_secilen_beta', real=M.real[l], n=M.nreal[l],
                             sim=sim[l], calib=float(sg(ab[0] + ab[1] * lg(sim[l])))))
        # istif: ozellik ve ceza ic sinavla (egitim bolumlerinde birini-disarida)
        aday = [(c, lam) for c in OZ for lam in [0.3, 1.0, 3.0, 10.0]] + [('hepsi', lam) for lam in [1.0, 3.0, 10.0]]
        def Zof(ls, c):
            cols = OZ if c == 'hepsi' else [c]
            return np.column_stack([(DF.loc[ls, cc].values - zstd[cc][0]) / zstd[cc][1] for cc in cols])
        def ic_puan(c, lam):
            t = 0.0
            for i, l in enumerate(trl):
                m = np.ones(len(trl), bool); m[i] = False
                th = istif_fit(x[m], Zof([trl[j] for j in np.flatnonzero(m)], c), y[m], wt[m], lam)
                q = sg(th[0] + th[1] * x[i] + Zof([l], c)[0] @ th[2:])
                t += binom_ll(np.array([q]), np.array([rtr[i]]), np.array([wt[i]]))
            return t
        c_best, lam_best = max(aday, key=lambda a: ic_puan(*a))
        th = istif_fit(x, Zof(trl, c_best), y, wt, lam_best)
        for l in te:
            q = sg(th[0] + th[1] * lg(sim[l]) + Zof([l], c_best)[0] @ th[2:])
            rows.append(dict(kat=fi, level=l, slot=M.slot[l], model='v4c_istif', real=M.real[l], n=M.nreal[l],
                             sim=sim[l], calib=float(q)))
        secim[-1]['istif'] = dict(ozellik=c_best, lam=lam_best, katsayi=[round(float(v), 3) for v in th])
    df = pd.DataFrame(rows)
    old = pd.read_csv('out/v4/bolumler.csv')
    df = pd.concat([df, old[old.model.isin(['v3_aug', 'V4_herkes'])]], ignore_index=True)
    df.to_csv(f'{OUT}/bolumler.csv', index=False)
    import sinav
    r = sinav.rapor(df, 'v3_aug')
    json.dump(dict(rapor=r, secim=secim), open(f'{OUT}/ozet.json', 'w'), indent=1, default=float)
    for m, v in r.items():
        kk = v.get('kiyas_v3_aug')
        print(f"{m:18s} mae {v['mae']:6.2f} logloss {v['logloss']:.4f}",
              '' if not kk else f"| v3'ten iyi olma: mae {kk['mae']['iyi_olma_ihtimali']} logloss {kk['logloss']['iyi_olma_ihtimali']} | mae farki {kk['mae']['fark']} {kk['mae']['aralik90']}")
    print(json.dumps(secim, indent=1, default=float))


if __name__ == '__main__':
    if sys.argv[1] == 'kat':
        for a in sys.argv[2:]:
            kat(int(a))
    else:
        ozet()
