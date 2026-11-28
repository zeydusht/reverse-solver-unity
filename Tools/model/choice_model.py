"""Hamle secim modeli: "Oyuncu bu anda hangi parcayi cikarir?"

Bu, oyuncu botunun BEYNI. Her karar aninda acik parcalar var; her birine bir
puan verilir, puanlar softmax ile olasiliga cevrilir:
    P(parca c) = e^puan(c) / SUM_j e^puan(j)

Modeller:
  M0 rastgele      : her acik parca esit (eski "rand" botu)
  M1 dogrusal      : puan = w . ozellikler        (kosullu logit, 12 sayi)
  M2 sinir agi     : puan = MLP(ozellikler, baglam), dropout YOK
  M3 sinir agi     : ayni ag + dropout + agirlik cezasi + erken durdurma

Sinav: bolumlere gore ayrilmis katlar. Model sinav bolumlerini HIC gormez.
"""
import json, pickle, sys, time
import numpy as np
import torch
import torch.nn as nn

torch.manual_seed(116)
np.random.seed(116)
torch.set_num_threads(2)

C = pickle.load(open('data/choices.pkl', 'rb'))
KMAX = max(len(c['opens']) for c in C)
NF = len(C[0]['feats'][0])
NC = len(C[0]['ctx'])
N = len(C)
X = np.zeros((N, KMAX, NF), np.float32)
CTX = np.zeros((N, NC), np.float32)
MASK = np.zeros((N, KMAX), bool)
Y = np.zeros(N, np.int64)
LEV = np.array([c['level'] for c in C])
for i, c in enumerate(C):
    k = len(c['opens'])
    X[i, :k] = c['feats']
    MASK[i, :k] = True
    CTX[i] = c['ctx']
    Y[i] = c['chosen']
levels = sorted(set(LEV))
rs = np.random.RandomState(7)
perm = rs.permutation(levels)
FOLDS = [set(perm[i::5]) for i in range(5)]


class Linear(nn.Module):
    def __init__(self):
        super().__init__()
        self.w = nn.Linear(NF, 1, bias=False)

    def forward(self, x, ctx, mask):
        s = self.w(x).squeeze(-1)
        return s.masked_fill(~mask, -1e9)


class MLP(nn.Module):
    def __init__(self, hidden=128, layers=2, dropout=0.0):
        super().__init__()
        mods, d = [], NF + NC
        for _ in range(layers):
            mods += [nn.Linear(d, hidden), nn.ReLU()]
            if dropout > 0:
                mods.append(nn.Dropout(dropout))
            d = hidden
        mods.append(nn.Linear(d, 1))
        self.net = nn.Sequential(*mods)

    def forward(self, x, ctx, mask):
        c = ctx.unsqueeze(1).expand(-1, x.shape[1], -1)
        s = self.net(torch.cat([x, c], -1)).squeeze(-1)
        return s.masked_fill(~mask, -1e9)


def tensors(idx):
    return (torch.from_numpy(X[idx]), torch.from_numpy(CTX[idx]), torch.from_numpy(MASK[idx]), torch.from_numpy(Y[idx]))


def evaluate(model, idx):
    model.eval()
    with torch.no_grad():
        x, c, m, y = tensors(idx)
        s = model(x, c, m)
        lp = torch.log_softmax(s, -1)
        nll = -lp[torch.arange(len(y)), y].mean().item()
        acc = (s.argmax(-1) == y).float().mean().item()
    return nll, acc


def train(model, tr, va, epochs=60, lr=3e-3, wd=0.0, patience=None, bs=512, log_curve=False):
    opt = torch.optim.Adam(model.parameters(), lr=lr, weight_decay=wd)
    xt, ct, mt, yt = tensors(tr)
    best, best_state, bad = 1e9, None, 0
    curve = []
    for ep in range(epochs):
        model.train()
        order = torch.randperm(len(tr))
        for b in range(0, len(tr), bs):
            j = order[b:b + bs]
            s = model(xt[j], ct[j], mt[j])
            loss = nn.functional.cross_entropy(s, yt[j])   # = -log P(secilen parca)
            opt.zero_grad()
            loss.backward()                                 # turevler (gradyan) burada hesaplanir
            opt.step()                                      # agirliklar gradyanin tersine kucuk bir adim
        trl, _ = evaluate(model, tr)
        val, _ = evaluate(model, va)
        curve.append((ep + 1, round(trl, 4), round(val, 4)))
        if val < best - 1e-4:
            best, bad = val, 0
            best_state = {k: v.clone() for k, v in model.state_dict().items()}
        else:
            bad += 1
            if patience and bad >= patience:
                break
    if patience and best_state is not None:
        model.load_state_dict(best_state)   # erken durdurma: en iyi dogrulama anina geri don
    return curve


def uniform_nll(idx):
    k = MASK[idx].sum(1)
    return float(np.mean(np.log(k))), float(np.mean(1 / k))


SPECS = {
    'M1_dogrusal': dict(make=lambda: Linear(), epochs=40, lr=2e-2, wd=0.0, patience=None),
    'M2_ag_dropoutsuz': dict(make=lambda: MLP(256, 3, 0.0), epochs=80, lr=3e-3, wd=0.0, patience=None),
    'M3_ag_dropout': dict(make=lambda: MLP(256, 3, 0.3), epochs=80, lr=3e-3, wd=1e-4, patience=8),
}

if __name__ == '__main__':
    mode = sys.argv[1] if len(sys.argv) > 1 else 'cv'
    out = {}
    if mode == 'cv':
        res = {k: [] for k in ['M0_rastgele'] + list(SPECS)}
        curves = {}
        for fi, test_lv in enumerate(FOLDS):
            val_lv = FOLDS[(fi + 1) % 5]
            te = np.where(np.isin(LEV, list(test_lv)))[0]
            va = np.where(np.isin(LEV, list(val_lv)))[0]
            tr = np.where(~np.isin(LEV, list(test_lv | val_lv)))[0]
            n0, a0 = uniform_nll(te)
            res['M0_rastgele'].append((n0, a0, len(te)))
            for name, sp in SPECS.items():
                t = time.time()
                m = sp['make']()
                cur = train(m, tr, va, sp['epochs'], sp['lr'], sp['wd'], sp['patience'])
                nll, acc = evaluate(m, te)
                res[name].append((nll, acc, len(te)))
                if fi == 0:
                    curves[name] = cur
                if name == 'M1_dogrusal':
                    torch.save(m.state_dict(), f'out/choice_linear_fold{fi}.pt')
                print(fi, name, 'sinav nll', round(nll, 4), 'isabet', round(acc, 3), round(time.time() - t), 's', flush=True)
        summ = {}
        for k, v in res.items():
            w = np.array([x[2] for x in v])
            summ[k] = dict(nll=float(np.average([x[0] for x in v], weights=w)),
                           acc=float(np.average([x[1] for x in v], weights=w)))
        print(json.dumps(summ, indent=1))
        json.dump(dict(summary=summ, folds=res, curves=curves), open('out/choice_cv.json', 'w'), indent=1)
    elif mode == 'small':
        # Az veri deneyi: overfitting'i gormek icin egitimi 4 bolume indir
        te = np.where(np.isin(LEV, list(FOLDS[0])))[0]
        va = np.where(np.isin(LEV, list(FOLDS[1])))[0]
        train_lv = sorted(set(levels) - FOLDS[0] - FOLDS[1])[:4]
        tr = np.where(np.isin(LEV, train_lv))[0]
        print('kucuk egitim', len(tr), 'karar', train_lv)
        curves = {}
        for name, mk, wd, pat in [('dropoutsuz', lambda: MLP(256, 3, 0.0), 0.0, None),
                                  ('dropout_0.3', lambda: MLP(256, 3, 0.3), 0.0, None),
                                  ('dropout_0.5+ceza', lambda: MLP(256, 3, 0.5), 1e-3, None)]:
            m = mk()
            cur = train(m, tr, va, 150, 3e-3, wd, pat, bs=256)
            nll, acc = evaluate(m, te)
            curves[name] = dict(curve=cur, test_nll=nll, test_acc=acc)
            print(name, 'son egitim', cur[-1], 'en iyi dogrulama', min(c[2] for c in cur), 'sinav', round(nll, 4), flush=True)
        n0, a0 = uniform_nll(te)
        json.dump(dict(curves=curves, uniform=n0, n_train=int(len(tr)), train_levels=train_lv), open('out/choice_small.json', 'w'), indent=1)
    elif mode == 'final':
        # Butun veriyle son dogrusal model (simulator bunu kullanir) + agirliklar
        idx = np.arange(N)
        m = Linear()
        train(m, idx, idx[:100], 60, 2e-2, 0.0, None)
        w = m.w.weight.detach().numpy().ravel().tolist()
        from rsmodel.features import CAND_FEATS
        json.dump(dict(feats=CAND_FEATS, w=w), open('out/choice_linear_final.json', 'w'), indent=1)
        print(dict(zip(CAND_FEATS, np.round(w, 3))))
