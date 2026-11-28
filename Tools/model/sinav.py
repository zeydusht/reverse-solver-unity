"""Model karsilastirma sinavi: kucuk ornekte "bu fark gercek mi, sans mi?"

Bolum basina gercek oran 6-20 oyuncudan geliyor; tek sayi (MAE) yaniltabilir. Burada:
  - MAE (puan): eskisiyle ayni olcu
  - log kayip ve Brier, DENEME basina: az oyunculu bolum az, cok oyunculu cok sayilir
  - eslestirilmis onyukleme (bootstrap): bolumleri yeniden ornekleyip iki modelin farkinin dagilimi
    "v4, v3'ten iyi" ihtimali ve %90 araligi

Kullanim: python sinav.py out/v4/bolumler.csv v3_aug      (2. arguman: kiyas modeli)
"""
import json, sys
import numpy as np, pandas as pd


def olcu(g, col='calib'):
    q = g[col].clip(0.01, 0.99).values
    n = g.n.values.astype(float)
    w = np.round(g.real.values * n)
    return dict(mae=float(np.mean(np.abs(g.real.values - g[col].values)) * 100),
                logloss=float(-(w * np.log(q) + (n - w) * np.log(1 - q)).sum() / n.sum()),
                brier=float(((w * (1 - q) ** 2) + (n - w) * q ** 2).sum() / n.sum()))


def kiyasla(df, a, b, col='calib', B=4000, seed=0):
    """a'nin b'den farki (a - b; eksi = a daha iyi), bolumler yeniden orneklenerek."""
    A = df[df.model == a].set_index('level').sort_index()
    Bm = df[df.model == b].set_index('level').sort_index()
    ortak = A.index.intersection(Bm.index)
    A, Bm = A.loc[ortak], Bm.loc[ortak]
    rng = np.random.default_rng(seed)
    idx = np.arange(len(ortak))
    farklar = {k: [] for k in ['mae', 'logloss', 'brier']}
    for _ in range(B):
        s = rng.choice(idx, len(idx), replace=True)
        oa, ob = olcu(A.iloc[s], col), olcu(Bm.iloc[s], col)
        for k in farklar:
            farklar[k].append(oa[k] - ob[k])
    out = {}
    for k, v in farklar.items():
        v = np.array(v)
        out[k] = dict(fark=round(float(olcu(A, col)[k] - olcu(Bm, col)[k]), 4),
                      aralik90=[round(float(np.quantile(v, 0.05)), 4), round(float(np.quantile(v, 0.95)), 4)],
                      iyi_olma_ihtimali=round(float((v < 0).mean()), 3))
    return out


def rapor(df, taban, col='calib'):
    satir = {}
    for m, g in df.groupby('model'):
        satir[m] = {k: round(v, 4) for k, v in olcu(g, col).items()}
        if m != taban:
            satir[m]['kiyas_' + taban] = kiyasla(df, m, taban, col)
    return satir


if __name__ == '__main__':
    df = pd.read_csv(sys.argv[1])
    taban = sys.argv[2] if len(sys.argv) > 2 else 'v3_aug'
    print(json.dumps(rapor(df, taban), indent=1))
