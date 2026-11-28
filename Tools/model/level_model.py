"""Bolum duzeyi zorluk regresyonu (Excel formulunun kaynagi).

Soru: "Bomba, zincir, kilit, duvar, secenek sayisi, sure... bir bolumu ne kadar zorlastiriyor?"

Veri: pt1, her deneme bir satir (kazandi = 1, kaybetti = 0). Booster ve cikis (quit) disarida.
Model: lojistik regresyon
    P(kazanma) = 1 / (1 + e^-(b0 + oyuncu_becerisi + ogrenme*ln(deneme) + SUM b_i * ozellik_i))
Oyuncu becerisi her oyuncu icin bir sayi; L2 cezasi ile 0'a cekilir (= "rastgele etki").

Overfitting kontrolu: BIR BOLUMU TAMAMEN DISARIDA BIRAK (leave-one-level-out).
Model o bolumu hic gormeden tahmin eder. Yeni bolum uretecegimiz icin dogru sinav bu.
"""
import json, sys
import numpy as np
import pandas as pd
from scipy.optimize import minimize

rng = np.random.default_rng(116)

F = pd.read_csv('../../docs/analiz/v2/level_features_v2.csv')
F = F[F.set_name == 'redesign-v4'].copy()
A = pd.read_csv('../../docs/analiz/v2/replay_pt1.csv')
boost = set(open('data/booster_rows.txt').read().strip().split(','))
A = A[(A.result != 'quit') & (~A.row_id.isin(boost))].copy()
A['y'] = (A.result == 'win').astype(float)


def first_num(s, f=min):
    if not isinstance(s, str) or s == '':
        return np.nan
    v = [float(x) for x in str(s).split(';') if x != '']
    return f(v) if v else np.nan


F['fuse_min'] = F.fuse.map(first_num)
F['dps_mean'] = F.distract_per_step.map(lambda s: first_num(s, np.mean))
hb = F.bombs > 0
F['bomba_var'] = hb.astype(float)
F['bomba_sikiligi'] = np.where(hb, np.exp(-F.slack_true_min.fillna(99).clip(lower=0) / 2), 0.0)
F['erken_bomba'] = np.where(hb, 1 - F.fuse_min.fillna(F.pieces) / F.pieces, 0.0)
F['bomba_sayisi'] = F.bombs / 4
F['celdirici'] = np.where(hb, F.dps_mean.fillna(0) / 10, 0.0)
F['kilit'] = F.locks / 4
F['zincir'] = F.chains / 4
F['duvar'] = F.walls / 4
F['parca_log'] = np.log(F.pieces)
F['sure_bollugu'] = np.log(F.sec_per_move)
F['dar_an'] = F.narrow_n / F.pieces
F['tek_secenek'] = F.bottleneck_n / F.pieces
F['acik_ort'] = np.log(F.open_mean)
# ikili etkiler (Zeyd'in istedigi: "bomba ve zincir ayni anda")
F['bomba_x_celdirici'] = F.bomba_sikiligi * F.celdirici
F['bomba_x_zincir'] = F.bomba_sikiligi * (F.chains > 0)
F['bomba_x_kilit'] = F.bomba_sikiligi * (F.locks > 0)
F['dar_x_sure'] = F.dar_an * (-F.sure_bollugu)

MAIN = ['bomba_var', 'bomba_sikiligi', 'erken_bomba', 'bomba_sayisi', 'celdirici', 'kilit', 'zincir',
        'duvar', 'parca_log', 'sure_bollugu', 'dar_an', 'tek_secenek', 'acik_ort']
INTER = ['bomba_x_celdirici', 'bomba_x_zincir', 'bomba_x_kilit', 'dar_x_sure']
V2 = ['bomba_sikiligi', 'erken_bomba', 'sure_bollugu']  # eski model v2'ye benzer cekirdek

D = A.merge(F, on=['level_id', 'level_version'])
D['ln_att'] = np.log(D.attempt)
players = sorted(D.player.unique())
pidx = {p: i for i, p in enumerate(players)}
D['pi'] = D.player.map(pidx)
levels = sorted(D.level_id.unique())


def poly2(df, cols):
    """Overfitting deneyi: butun ozelliklerin kareleri ve ikili carpimlari."""
    out = df[cols].copy()
    for i, a in enumerate(cols):
        for b in cols[i:]:
            out[f'{a}*{b}'] = df[a] * df[b]
    return out


class PenLogit:
    """Cezali lojistik regresyon. lam_f: ozellik cezasi, lam_p: oyuncu becerisi cezasi."""

    def __init__(self, lam_f=1.0, lam_p=3.0):
        self.lam_f, self.lam_p = lam_f, lam_p

    def fit(self, X, ln_att, pi, y, n_players):
        n, k = X.shape
        self.mu = X.mean(0)
        self.sd = X.std(0) + 1e-9
        Z = (X - self.mu) / self.sd
        P = np.zeros((n, n_players))
        P[np.arange(n), pi] = 1
        M = np.column_stack([np.ones(n), ln_att, Z, P])
        pen = np.r_[0, 0, np.full(k, self.lam_f), np.full(n_players, self.lam_p)]

        def f(w):
            z = M @ w
            ll = np.sum(np.logaddexp(0, z) - y * z)
            return ll + 0.5 * np.sum(pen * w * w)

        def g(w):
            z = M @ w
            p = 1 / (1 + np.exp(-z))
            return M.T @ (p - y) + pen * w

        w0 = np.zeros(M.shape[1])
        r = minimize(f, w0, jac=g, method='L-BFGS-B', options={'maxiter': 2000})
        self.w = r.x
        self.k = k
        return self

    def predict(self, X, ln_att, pi=None):
        Z = (X - self.mu) / self.sd
        z = self.w[0] + self.w[1] * ln_att + Z @ self.w[2:2 + self.k]
        if pi is not None:
            z = z + self.w[2 + self.k + pi]
        return 1 / (1 + np.exp(-z))

    def raw_coefs(self, names):
        """Standartlastirmayi geri cevir: Excel'de ham degerlerle kullanilacak katsayilar."""
        b = self.w[2:2 + self.k] / self.sd
        b0 = self.w[0] - np.sum(self.w[2:2 + self.k] * self.mu / self.sd)
        return b0, dict(zip(names, b)), self.w[1]


def level_cv(cols, lam_f, lam_p=3.0, Xdf=None, return_pred=False):
    """Bir-bolum-disarida sinavi. Donus: bolum basina ilk deneme kazanma: gercek ve tahmin."""
    X_all = (Xdf if Xdf is not None else D[cols]).values.astype(float)
    preds = np.zeros(len(D))
    for lv in levels:
        te = (D.level_id == lv).values
        tr = ~te
        m = PenLogit(lam_f, lam_p).fit(X_all[tr], D.ln_att.values[tr], D.pi.values[tr], D.y.values[tr], len(players))
        # yeni bolumde oyuncu becerisi bilinir (baska bolumlerden), bolum bilinmez
        preds[te] = m.predict(X_all[te], D.ln_att.values[te], D.pi.values[te])
    return summarize(preds, return_pred)


def train_fit(cols, lam_f, lam_p=3.0, Xdf=None):
    X_all = (Xdf if Xdf is not None else D[cols]).values.astype(float)
    m = PenLogit(lam_f, lam_p).fit(X_all, D.ln_att.values, D.pi.values, D.y.values, len(players))
    preds = m.predict(X_all, D.ln_att.values, D.pi.values)
    return m, summarize(preds)


def summarize(preds, return_pred=False):
    d = D.assign(p=preds)
    f = d[d.attempt == 1].groupby('level_id').agg(real=('y', 'mean'), pred=('p', 'mean'), n=('y', 'size'))
    mae = (f.real - f.pred).abs().mean() * 100
    eps = 1e-6
    ll = -np.mean(d.y * np.log(d.p + eps) + (1 - d.y) * np.log(1 - d.p + eps))
    brier = np.mean((d.y - d.p) ** 2)
    out = dict(mae=round(mae, 2), logloss=round(ll, 4), brier=round(brier, 4))
    if return_pred:
        return out, f
    return out


if __name__ == '__main__':
    res = {}
    base = D.y.mean()
    f1 = D[D.attempt == 1].groupby('level_id').y.mean()
    res['sabit_taban_mae'] = round((f1 - D[D.attempt == 1].y.mean()).abs().mean() * 100, 2)
    print('Sabit tahmin (hep ortalama) MAE:', res['sabit_taban_mae'])

    # 1) Lambda yolu: ana + ikili ozellikler
    lams = [1e-3, 1e-2, 0.1, 0.3, 1, 3, 10, 30, 100]
    path = []
    for lam in lams:
        tr = train_fit(MAIN + INTER, lam)[1]
        cv = level_cv(MAIN + INTER, lam)
        path.append(dict(lam=lam, train_mae=tr['mae'], cv_mae=cv['mae'], train_ll=tr['logloss'], cv_ll=cv['logloss']))
        print('ana+ikili lam', lam, 'egitim', tr['mae'], 'sinav', cv['mae'], flush=True)
    res['path_main'] = path

    # 2) Overfitting deneyi: ikinci derece polinom (cok ozellik)
    P2 = poly2(D, MAIN)
    path2 = []
    for lam in [1e-4, 1e-2, 1, 10, 100, 1000]:
        tr = train_fit(None, lam, Xdf=P2)[1]
        cv = level_cv(None, lam, Xdf=P2)
        path2.append(dict(lam=lam, n_feat=P2.shape[1], train_mae=tr['mae'], cv_mae=cv['mae']))
        print('polinom lam', lam, 'egitim', tr['mae'], 'sinav', cv['mae'], flush=True)
    res['path_poly'] = path2

    # 3) Ozellik sayisi yolu (lam sabit kucuk): az ozellik -> cok ozellik
    order = ['bomba_sikiligi', 'erken_bomba', 'sure_bollugu', 'celdirici', 'dar_an', 'kilit', 'zincir', 'duvar',
             'tek_secenek', 'bomba_sayisi', 'parca_log', 'acik_ort', 'bomba_var'] + INTER
    fpath = []
    for k in [1, 2, 3, 5, 8, 12, 17]:
        cols = order[:k]
        tr = train_fit(cols, 1e-3)[1]
        cv = level_cv(cols, 1e-3)
        fpath.append(dict(k=k, train_mae=tr['mae'], cv_mae=cv['mae']))
        print('ozellik', k, 'egitim', tr['mae'], 'sinav', cv['mae'], flush=True)
    res['path_k'] = fpath

    # 4) Eski cekirdek (v2 benzeri) karsilastirma
    best_v2 = min(([lam, level_cv(V2, lam)['mae']] for lam in [0.1, 1, 3, 10]), key=lambda t: t[1])
    res['v2_core'] = best_v2
    print('v2 cekirdek', best_v2)
    json.dump(res, open('out/level_paths.json', 'w'), indent=1)
