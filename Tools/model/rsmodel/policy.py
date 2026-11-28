"""Dogrusal secim beyni (kosullu logit) + deneyim etkisi.

Ek ozellikler: oyuncu oyunda ilerledikce (slot) ve ayni bolumu tekrar denedikce
(attempt) bombaya daha cok dikkat ediyor mu? Bunu veriden ogreniyoruz.
"""
import math
import numpy as np
from scipy.optimize import minimize
from .features import CAND_FEATS

AUG_FEATS = CAND_FEATS + ['bomba_x_deneyim', 'yol_x_deneyim', 'aciliyet_x_deneyim',
                          'yakin_x_deneyim', 'aciliyet_x_tekrar']
I_BOMB, I_PATH, I_URG, I_NEAR = (CAND_FEATS.index(k) for k in ['is_bomb', 'on_path', 'urgency', 'near_last'])


def exp_slot(slot):
    # egitim verisi 1-40. bolumlerden; 40 sonrasina tasmayalim (disdegerleme yok)
    return math.log(min(max(slot, 1), 40)) / math.log(40)


def augment(feats, slot, attempt):
    f = np.asarray(feats, dtype=float)
    ls = exp_slot(slot)
    la = math.log(max(attempt, 1))
    extra = np.column_stack([f[:, I_BOMB] * ls, f[:, I_PATH] * ls, f[:, I_URG] * ls, f[:, I_NEAR] * ls,
                             f[:, I_URG] * la])
    return np.hstack([f, extra])


def fit_linear(decisions, l2=0.5):
    """decisions: [(F (k x d), chosen)] -> w. Kayip = -SUM log P(secilen) + l2/2 |w|^2"""
    d = decisions[0][0].shape[1]
    sizes = np.array([len(F) for F, _ in decisions])
    Fall = np.vstack([F for F, _ in decisions])
    seg = np.repeat(np.arange(len(decisions)), sizes)
    starts = np.r_[0, np.cumsum(sizes)[:-1]]
    ch_idx = starts + np.array([c for _, c in decisions])

    def f(w):
        s = Fall @ w
        m = np.maximum.reduceat(s, starts)
        e = np.exp(s - m[seg])
        z = np.add.reduceat(e, starts)
        ll = s[ch_idx] - m - np.log(z)
        p = e / z[seg]
        g = Fall[ch_idx].sum(0) - (p[:, None] * Fall).sum(0)
        return -ll.sum() + 0.5 * l2 * w @ w, -g + l2 * w

    r = minimize(f, np.zeros(d), jac=True, method='L-BFGS-B')
    return r.x


def nll_linear(w, decisions):
    t = 0.0
    for F, c in decisions:
        s = F @ w
        s = s - s.max()
        t += -(s[c] - math.log(np.exp(s).sum()))
    return t / len(decisions)
