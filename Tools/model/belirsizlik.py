"""Tahminlerin durust belirsizligi: model ne kadar yaniliyor (sans payindan ayri)?

Bolum l icin gozlenen ilk deneme kazanma: w_l ~ Binom(n_l, sg(lg(tahmin_l) + mu + e_l)), e_l ~ N(0, tau^2).
  tau : modelin bolume ozgu hatasi (logit olceginde), sans payi (az oyuncu) bundan AYRI tutulur
  mu  : kalan sistematik kayma
Iki sayi, sinav (gorulmemis bolum) tahminlerinden en cok olabilirlikle bulunur (Gauss-Hermite).

Aralik kontrolu: bir-bolum-disarida. tau ve mu 39 bolumden bulunur, 40. bolumun gozlenen orani
(kendi oyuncu sayisinin sans payiyla birlikte) %80 / %90 araligina dusuyor mu?
Eski on-kayitlarin araliklari bolumlerin yalniz %26-32'sini kapsamisti.

On-kayitta kullanilan "onsel guc" (kac deneme degerinde): m(p) = 1 / (tau^2 p (1-p)) - 1.

Kullanim: python belirsizlik.py out/v4b/bolumler.csv v3_aug beta_0.8
"""
import json, sys
import numpy as np, pandas as pd
from scipy.optimize import minimize
from scipy.special import expit, logit

GH_X, GH_W = np.polynomial.hermite_e.hermegauss(40)
GH_W = GH_W / GH_W.sum()


def _lg(p):
    return logit(np.clip(p, 0.01, 0.99))


def negll(theta, z, w, n):
    mu, ltau = theta
    tau = np.exp(ltau)
    q = expit(z[:, None] + mu + tau * GH_X[None, :])
    q = np.clip(q, 1e-9, 1 - 1e-9)
    ll = w[:, None] * np.log(q) + (n - w)[:, None] * np.log(1 - q)
    m = ll.max(1)
    return -float((m + np.log((np.exp(ll - m[:, None]) * GH_W).sum(1))).sum())


def uydur(z, w, n):
    r = minimize(negll, np.array([0.0, np.log(0.7)]), args=(z, w, n), method='Nelder-Mead',
                 options=dict(xatol=1e-4, fatol=1e-6, maxiter=2000))
    return float(r.x[0]), float(np.exp(r.x[1]))


def gozlem_araligi(z, mu, tau, n, seviye, rng, k=4000):
    """Gozlenecek oranin (n oyuncu) tahmin araligi: model hatasi + sans payi."""
    e = rng.standard_normal(k) * tau
    p = expit(z + mu + e)
    obs = rng.binomial(int(n), p) / n
    a = (1 - seviye) / 2
    return np.quantile(obs, a), np.quantile(obs, 1 - a)


def model_belirsizligi(g):
    z = _lg(g.calib.values); n = g.n.values.astype(float); w = np.round(g.real.values * n)
    mu, tau = uydur(z, w, n)
    rng = np.random.default_rng(0)
    kap = {0.8: 0, 0.9: 0}
    for i in range(len(g)):
        m = np.ones(len(g), bool); m[i] = False
        mu_i, tau_i = uydur(z[m], w[m], n[m])
        for s in kap:
            lo, hi = gozlem_araligi(z[i], mu_i, tau_i, n[i], s, rng)
            kap[s] += int(lo - 1e-9 <= g.real.values[i] <= hi + 1e-9)
    return dict(mu=round(mu, 3), tau=round(tau, 3), kapsama80=round(kap[0.8] / len(g), 3), kapsama90=round(kap[0.9] / len(g), 3),
                bolum=len(g))


def onsel_m(p, tau):
    return float(max(1.0, 1.0 / (tau ** 2 * p * (1 - p)) - 1.0))


def gercek_araligi(p, mu, tau, seviye=0.8):
    """Bolumun GERCEK (cok oyunculu) ilk deneme oraninin araligi."""
    zq = {0.8: 1.2816, 0.9: 1.6449}[seviye]
    c = _lg(np.array([p]))[0] + mu
    return float(expit(c - zq * tau)), float(expit(c)), float(expit(c + zq * tau))


if __name__ == '__main__':
    df = pd.read_csv(sys.argv[1])
    out = {}
    for m in sys.argv[2:]:
        out[m] = model_belirsizligi(df[df.model == m])
        print(m, out[m], flush=True)
    json.dump(out, open('out/v4/belirsizlik.json', 'w'), indent=1)
