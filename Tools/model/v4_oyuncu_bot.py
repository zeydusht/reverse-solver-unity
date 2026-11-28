"""Model v4a: oyuncuya gore botlar + bolume gercekten gelen nufus.

v3'teki simulator tek bir "ortalama oyuncu" oynatiyordu (secim keskinligi farki 0,01; yalniz hiz rastgele).
Burada her oyuncunun secim agirliklarina kucuk, ortalamaya cekilmis sapmalar eklenir (hiyerarsik model,
"kismi havuzlama") ve her oyuncunun kendi hizi kullanilir. Bir bolum, o bolume gercekten gelen oyuncularin
botlariyla oynatilir.

Sinav, v3'un sim_cv.py'si ile ayni: ayni 5 kat (8 bolum disarida), secim beyni ve kalibrasyon yalniz egitim
bolumlerinden. Sapma cezasi (lambda) her katin ICINDE, egitim bolumleri uzerinde ic sinavla secilir.

Cesitler (hangi etkinin ne kadar is gordugunu ayirmak icin):
  V1_hiz      : v3 agirliklari (kat egitimi) + oyuncunun kendi hizi, bolumun gercek oyunculari
  V2_gercek   : kisisel agirlik sapmalari + kendi hizi, bolumun gercek oyunculari (ust sinir: kimin oynadigini biliyoruz)
  V3_hayatta  : V2 ama nufus = o bolume (ya da sonrasina) ulasan herkes  -> yeni bolumlerde kullanilabilir olan
  V4_herkes   : V2 ama nufus = butun oyuncular (hayatta kalma etkisi yok)

Kullanim:  python v4_oyuncu_bot.py kat 0 1 2      (katlari calistirir, out/v4/kat{i}.json)
           python v4_oyuncu_bot.py ozet           (out/v4/ozet.json, out/v4/bolumler.csv)
           python v4_oyuncu_bot.py final          (butun veriyle son model: out/v4/policy_v4.json)
"""
import json, math, os, pickle, sys, time
import numpy as np, pandas as pd
from scipy.optimize import minimize
from rsmodel.engine import load_set
from rsmodel.policy import augment, AUG_FEATS, fit_linear
from rsmodel.sim import Bot, play

ALT = ['is_bomb', 'on_path', 'urgency', 'near_last', 'crowd', 'unlock']   # kisisellesen agirliklar
IDX = [AUG_FEATS.index(k) for k in ALT]
LAMS = [1.0, 3.0, 10.0, 30.0, 100.0]
OUT = 'out/v4'
os.makedirs(OUT, exist_ok=True)

tp = json.load(open('out/time_params.json'))
Ls = {L.id: L for L in load_set('../../Assets/_Game/Levels/redesign.json')}
slot = {L.id: L.lv for L in Ls.values()}
C = pickle.load(open('data/choices.pkl', 'rb'))
OYUNCULAR = sorted({c['player'] for c in C})
PI = {p: i for i, p in enumerate(OYUNCULAR)}
P = len(OYUNCULAR)
LEV = np.array([c['level'] for c in C])
PL = np.array([PI[c['player']] for c in C])
F = [augment(c['feats'], slot[c['level']], c['attempt']) for c in C]
SIZES = np.array([len(f) for f in F])
CHOSEN = np.array([c['chosen'] for c in C])

A = pd.read_csv('../../docs/analiz/v2/replay_pt1.csv')
boost = set(open('data/booster_rows.txt').read().strip().split(','))
A1 = A[(A.result != 'quit') & (~A.row_id.isin(boost)) & (A.attempt == 1)]
real = A1.groupby('level_id').result.agg(lambda r: (r == 'win').mean())
nreal = A1.groupby('level_id').size()
GERCEK_OYUNCU = A1.groupby('level_id').player.apply(lambda s: sorted(set(s))).to_dict()
A['slot'] = A.level_id.map(slot)
en_ileri = A.groupby('player').slot.max()
levels = sorted(set(LEV))
perm = np.random.RandomState(7).permutation(levels)          # v3 ile ayni katlar
FOLDS = [set(perm[i::5]) for i in range(5)]

S = pd.read_csv('data/steps.csv')
S = S[S.step > 1].copy()
S['ldt'] = np.log(S.dt_ms.clip(100, 20000))
S['r'] = S.ldt - (tp['b0'] + sum(tp['b'][k] * S[k] for k in tp['b']))

lg = lambda p: np.log((p + 0.02) / (1.02 - p))
sg = lambda z: 1 / (1 + np.exp(-z))


class Veri:
    def __init__(self, mask):
        ids = np.flatnonzero(mask)
        self.Fall = np.vstack([F[i] for i in ids])
        self.sizes = SIZES[ids]
        self.starts = np.r_[0, np.cumsum(self.sizes)[:-1]]
        self.ch = self.starts + CHOSEN[ids]
        self.pl = PL[ids]
        self.nd = len(ids)
        self.seg = np.repeat(np.arange(self.nd), self.sizes)
        self.rp = self.pl[self.seg]
        self.FS = self.Fall[:, IDX]


def skor(V, w, D):
    return V.Fall @ w + (V.FS * D[V.rp]).sum(1)


def fit_hier(V, lam, l2=0.5, x0=None):
    d, k = V.Fall.shape[1], len(IDX)

    def f(theta):
        w = theta[:d]; D = theta[d:].reshape(P, k)
        s = skor(V, w, D)
        m = np.maximum.reduceat(s, V.starts)
        e = np.exp(s - m[V.seg]); z = np.add.reduceat(e, V.starts)
        ll = s[V.ch] - m - np.log(z)
        p = e / z[V.seg]
        gw = V.Fall[V.ch].sum(0) - (p[:, None] * V.Fall).sum(0)
        gD = np.zeros((P, k))
        for j in range(k):
            gD[:, j] = (np.bincount(V.pl, weights=V.FS[V.ch, j], minlength=P)
                        - np.bincount(V.rp, weights=p * V.FS[:, j], minlength=P))
        obj = -ll.sum() + 0.5 * l2 * w @ w + 0.5 * lam * (D * D).sum()
        return obj, np.r_[-gw + l2 * w, (-gD + lam * D).ravel()]

    r = minimize(f, np.zeros(d + P * k) if x0 is None else x0, jac=True, method='L-BFGS-B',
                 options=dict(maxiter=3000))
    return r.x[:d], r.x[d:].reshape(P, k), r.x


def nll(V, w, D):
    s = skor(V, w, D)
    m = np.maximum.reduceat(s, V.starts)
    z = np.add.reduceat(np.exp(s - m[V.seg]), V.starts)
    return float(-(s[V.ch] - m - np.log(z)).mean())


def lam_sec(tr_levels):
    """Egitim bolumlerinde ic sinav (4 kat, bolume gore) ile sapma cezasi."""
    tr_levels = sorted(tr_levels)
    ip = np.random.RandomState(11).permutation(tr_levels)
    inner = [set(ip[i::4]) for i in range(4)]
    sonuc = {}
    for lam in LAMS:
        t = []
        for iv in inner:
            Vtr = Veri(np.isin(LEV, [l for l in tr_levels if l not in iv]))
            Vte = Veri(np.isin(LEV, list(iv)))
            w, D, _ = fit_hier(Vtr, lam)
            t.append((nll(Vte, w, D), Vte.nd))
        sonuc[lam] = sum(a * n for a, n in t) / sum(n for _, n in t)
    return min(sonuc, key=sonuc.get), sonuc


def hizlar(tr_levels):
    s = S[S.level.isin(tr_levels)]
    g = s.groupby('player').r.agg(['mean', 'size'])
    within = s.r - s.player.map(g['mean'])
    sw2 = within.var()
    vb = max(g['mean'].var() - (sw2 / g['size']).mean(), 1e-4)
    shr = g['size'] / (g['size'] + sw2 / vb)
    return (g['mean'] * shr).to_dict(), float(math.sqrt(vb))


def tam_w(w, D, pi):
    v = np.array(w, float).copy()
    if pi is not None:
        v[IDX] += D[pi]
    return v


def sim_seviye(L, botlar, toplam=150, seed=0):
    """botlar: [(w, hiz)]; her bota esit pay. Doner: oyuncu basina kazanma oranlarinin ortalamasi."""
    rng = np.random.default_rng(seed)
    k = max(3, int(math.ceil(toplam / max(len(botlar), 1))))
    oran = []
    for w, sp in botlar:
        b = Bot(w, tp, beta=1.0, speed=sp, rng=rng)
        oran.append(sum(play(L, b, slot=slot[L.id])['outcome'] == 'win' for _ in range(k)) / k)
    return float(np.mean(oran))


def nufus(lid, cesit):
    if cesit in ('V1_hiz', 'V2_gercek'):
        return GERCEK_OYUNCU.get(lid, [])
    if cesit == 'V3_hayatta':
        return sorted(en_ileri[en_ileri >= slot[lid]].index)
    return OYUNCULAR


def kat(fi):
    t0 = time.time()
    te = FOLDS[fi]
    trl = [l for l in levels if l not in te]
    lam, lam_tablo = lam_sec(trl)
    Vtr = Veri(np.isin(LEV, trl)); Vte = Veri(np.isin(LEV, list(te)))
    w, D, _ = fit_hier(Vtr, lam)
    tr_ids = np.flatnonzero(np.isin(LEV, trl))
    wg = fit_linear([(F[i], CHOSEN[i]) for i in tr_ids])  # kisisel sapma yok = v3 secim beyni (ayni yontem)
    Dg = np.zeros((P, len(IDX)))
    hiz, hiz_sd = hizlar(trl)
    out = dict(kat=fi, lam=lam, lam_tablo=lam_tablo, nll_test_hier=nll(Vte, w, D), nll_test_global=nll(Vte, wg, Dg),
               nd_test=Vte.nd, hiz_sd=hiz_sd, D=D.tolist(), w=w.tolist(), sim={})
    for cesit in ['V1_hiz', 'V2_gercek', 'V3_hayatta', 'V4_herkes']:
        sim = {}
        for j, lid in enumerate(levels):
            ps = nufus(lid, cesit)
            if cesit == 'V1_hiz':
                botlar = [(tam_w(wg, Dg, None), hiz.get(p, 0.0)) for p in ps]
            else:
                botlar = [(tam_w(w, D, PI.get(p)), hiz.get(p, 0.0)) for p in ps]
            sim[lid] = sim_seviye(Ls[lid], botlar, seed=fi * 1000 + j)
        out['sim'][cesit] = sim
        print('kat', fi, cesit, 'bitti', round(time.time() - t0), 's', flush=True)
    json.dump(out, open(f'{OUT}/kat{fi}.json', 'w'))
    print('kat', fi, 'lam', lam, 'nll hier', round(out['nll_test_hier'], 4), 'global', round(out['nll_test_global'], 4),
          round(time.time() - t0), 's', flush=True)


def ozet():
    v3 = pd.read_csv('out/sim_cv_levels.csv')
    v3 = v3[v3.model == 'aug'].set_index('level')
    rows, nlls = [], []
    for fi in range(5):
        k = json.load(open(f'{OUT}/kat{fi}.json'))
        te = FOLDS[fi]
        trl = [l for l in levels if l not in te]
        nlls.append((k['nll_test_hier'], k['nll_test_global'], k['nd_test'], k['lam']))
        for cesit, sim in k['sim'].items():
            x = np.array([lg(sim[l]) for l in trl]); y = np.array([lg(real[l]) for l in trl])
            wt = np.sqrt(np.array([nreal[l] for l in trl]))
            ab = np.linalg.lstsq(np.column_stack([np.ones(len(x)), x]) * wt[:, None], y * wt, rcond=None)[0]
            for l in te:
                rows.append(dict(kat=fi, level=l, slot=slot[l], model=cesit, real=real[l], n=nreal[l], sim=sim[l],
                                 calib=float(sg(ab[0] + ab[1] * lg(sim[l])))))
        for l in te:
            rows.append(dict(kat=fi, level=l, slot=slot[l], model='v3_aug', real=real[l], n=nreal[l],
                             sim=v3.loc[l, 'sim'], calib=v3.loc[l, 'calib']))
    df = pd.DataFrame(rows)
    df.to_csv(f'{OUT}/bolumler.csv', index=False)
    s = {}
    for m, g in df.groupby('model'):
        s[m] = dict(calib_mae=round((g.real - g.calib).abs().mean() * 100, 2),
                    sim_mae=round((g.real - g.sim).abs().mean() * 100, 2),
                    corr=round(g.real.corr(g.calib), 3), spearman=round(g.real.corr(g.calib, method='spearman'), 3),
                    mae_slot21_40=round((g[g.slot > 20].real - g[g.slot > 20].calib).abs().mean() * 100, 2),
                    mae_slot1_20=round((g[g.slot <= 20].real - g[g.slot <= 20].calib).abs().mean() * 100, 2),
                    sapma=round((g.calib - g.real).mean() * 100, 2))
    nh = sum(a * n for a, _, n, _ in nlls) / sum(n for *_, n, _ in nlls)
    ng = sum(b * n for _, b, n, _ in nlls) / sum(n for *_, n, _ in nlls)
    s['secim_nll_test'] = dict(hiyerarsik=round(nh, 4), ortak=round(ng, 4), lamlar=[x[3] for x in nlls])
    # en buyuk uc hata, v3 ile
    big = df[df.model.isin(['v3_aug', 'V3_hayatta'])].pivot_table(index='level', columns='model', values='calib')
    big['real'] = df.drop_duplicates('level').set_index('level').real
    big['slot'] = df.drop_duplicates('level').set_index('level').slot
    s['v3_en_kotu'] = big.assign(h=(big.v3_aug - big.real).abs()).sort_values('h', ascending=False).head(6).round(3).reset_index().to_dict('records')
    json.dump(s, open(f'{OUT}/ozet.json', 'w'), indent=1, default=float)
    print(json.dumps(s, indent=1, default=float))


def final():
    trl = levels
    lam, tab = lam_sec(trl)
    V = Veri(np.ones(len(C), bool))
    w, D, _ = fit_hier(V, lam)
    hiz, hiz_sd = hizlar(trl)
    json.dump(dict(feats=AUG_FEATS, kisisel=ALT, w=w.tolist(), lam=lam, lam_tablo=tab,
                   oyuncular={p: dict(sapma=D[PI[p]].tolist(), hiz=float(hiz.get(p, 0.0)), en_ileri=int(en_ileri.get(p, 0)))
                              for p in OYUNCULAR},
                   hiz_sd=hiz_sd, n_karar=len(C)), open(f'{OUT}/policy_v4.json', 'w'), indent=1)
    print('final lam', lam, tab)
    print('sapma sd (oyuncular arasi):', dict(zip(ALT, np.round(D.std(0), 2))))


if __name__ == '__main__':
    if sys.argv[1] == 'kat':
        for a in sys.argv[2:]:
            kat(int(a))
    elif sys.argv[1] == 'ozet':
        ozet()
    elif sys.argv[1] == 'final':
        final()
