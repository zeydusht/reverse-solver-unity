"""Monte Carlo simulatoru: ogrenilmis insan botlari bir bolumu yuzlerce kez oynar.

Bot = 3 parca:
  1) Secim beyni   : hangi parcayi alir (choice_model.py'den ogrenilen agirliklar)
  2) Sure modeli   : her cikis kac ms surer (log-normal, steps.csv'den)
  3) Oyuncu farki  : her bot farkli dikkat (beta) ve hiz (speed) ile dogar
Cikti: kazanma, bombadan/sureden kaybetme, yakin kacis, takilma tuzaklari...
"""
import math
import numpy as np
from .engine import Session
from .features import step_features, CTX_FEATS
from .policy import augment, AUG_FEATS


class Bot:
    def __init__(self, w, time_p, beta=1.0, speed=0.0, rng=None):
        self.w = np.asarray(w)
        self.tp = time_p
        self.beta = beta
        self.speed = speed
        self.rng = rng or np.random.default_rng()

    def choose(self, feats):
        s = self.beta * (np.asarray(feats) @ self.w)
        s = s - s.max()
        p = np.exp(s)
        p /= p.sum()
        return int(self.rng.choice(len(p), p=p))

    def step_ms(self, ctx):
        t = self.tp
        mu = t['b0'] + sum(t['b'][k] * ctx[k] for k in t['b']) + self.speed
        return float(math.exp(mu + t['sigma'] * self.rng.standard_normal()))


def play(L, bot, timer_s=None, record=False, slot=None, attempt=1):
    s = Session(L)
    timer_ms = (timer_s or L.timer) * 1000
    used = 0.0
    last = None
    trace = []
    min_open = 99
    while s.outcome is None:
        opens, feats, ctx = step_features(s, last, L.n)
        if not opens:
            s.outcome = 'stuck'
            break
        min_open = min(min_open, len(opens))
        if len(bot.w) == len(AUG_FEATS):
            feats = augment(feats, slot or L.lv or 1, attempt)
        i = bot.choose(feats)
        if s.moves > 0:  # saat ilk hamleyle baslar
            used += bot.step_ms(ctx)
            if used > timer_ms:
                s.outcome = 'time'
                break
        if record:
            trace.append((len(opens), ctx['bomb_pressure'], opens[i], bin(s.present).count('1')))
        s.try_exit(opens[i])
        last = opens[i]
    res = dict(outcome=s.outcome, moves=s.moves, left_frac=max(0.0, 1 - used / timer_ms), n=L.n,
               min_open=min_open)
    if record:
        res['trace'] = trace
    return res


def simulate(L, w, time_p, n_games=200, seed=0, beta_sd=0.1, speed_sd=0.23, timer_s=None, beta_mu=0.0, slot=None, attempt=1):
    rng = np.random.default_rng(seed)
    out = []
    for g in range(n_games):
        bot = Bot(w, time_p, beta=math.exp(beta_mu + beta_sd * rng.standard_normal()),
                  speed=speed_sd * rng.standard_normal(), rng=rng)
        out.append(play(L, bot, timer_s, record=True, slot=slot, attempt=attempt))
    return summarize(out, L)


def summarize(games, L):
    n = len(games)
    win = sum(g['outcome'] == 'win' for g in games) / n
    bomb = sum(g['outcome'] == 'bomb' for g in games) / n
    time = sum(g['outcome'] == 'time' for g in games) / n
    wins = [g for g in games if g['outcome'] == 'win']
    losses = [g for g in games if g['outcome'] != 'win']
    # yakin kacis: kazanirken surenin son %15'i, ya da kaybederken parcalarin son %10'u kalmisken
    near_win = sum(g['left_frac'] < 0.15 for g in wins) / n
    near_loss = sum((g['n'] - g['moves']) <= max(2, 0.1 * g['n']) for g in losses) / n
    # ezber merdiveni: kayiplar hep ayni hamlede mi? (kayip yerinin yogunlugu)
    if losses:
        steps = np.array([g['moves'] for g in losses])
        vals, cnt = np.unique(steps, return_counts=True)
        p = cnt / cnt.sum()
        death_conc = float((p ** 2).sum())
        early_loss = float(np.mean(steps < 0.25 * L.n))
    else:
        death_conc, early_loss = 0.0, 0.0
    # "aha" anlari (Zeyd'in en sevdigi an): tahtada cok parca var ama ilerleten TEK parca
    aha = []
    for g in games:
        a = sum(1 for t in g['trace'] if t[0] == 1 and t[3] >= max(8, 0.25 * L.n))
        aha.append(a)
    left_w = float(np.mean([g['left_frac'] for g in wins])) if wins else 0.0
    return dict(win=win, bomb=bomb, time=time, near_win=near_win, near_loss=near_loss,
                death_conc=death_conc, early_loss=early_loss, aha=float(np.mean(aha)),
                left_win=left_w, n_games=n)
