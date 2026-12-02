"""Odul v4: zorluk kapisi + keyif + hikaye egrisi + koridor / ezber siniri + cesitlilik (28 Kasim 2026).

v3'ten farklar (neden):
  1) Bot: uretimdeki v3 secim beyni (17 ozellik, deneyimli) bolumun KENDI slotuyla. gen1 duz (12 ozellikli,
     deneyimsiz) beyinle olculmustu; tahmini bu yuzden tutmadi (PM117_RAPOR).
  2) Zorluk kapisi kalibre tahmin uzerinden: p = sg(lg(kalibre(ham)) + mu), hedef = slotun PM_82 bandi.
  3) Hikaye egrisi (PM_47): acilista secenek, en az bir darbogaz, rolune gore koridor siniri, sonda cig.
  4) "aha" yalniz tek basina duran dar anlar: art arda tek secenek koridoru aha sayilmaz (GEN04 kandirmasi).
  5) Zor / cok zor bolum bombadan kaybettirmeli: sure kaybi payi ceza.
Kazananin laneti uretim dongusunde (run_gen2.py): elitler her nesil yeniden olculur, son secim 400 oyun,
rapor edilen tahmin AYRI 400 oyundan.
"""
import json, math
import numpy as np
from scipy.special import expit, logit
from .sim import Bot, play, summarize
from .hedef import bant

KAL = None


def kalibrasyon():
    """v3 kalibrasyonu (sim_cv katlarinin ortalamasi) + kayma (belirsizlik.py)."""
    global KAL
    if KAL is None:
        import pandas as pd
        sv = pd.read_csv('out/sim_cv_levels.csv'); sv = sv[sv.model == 'aug']
        B = json.load(open('out/v4/belirsizlik.json'))['v3_aug']
        KAL = dict(a=float(sv.a.mean()), b=float(sv.b.mean()), mu=B['mu'], tau=B['tau'])
    return KAL


def tahmin(ham):
    k = kalibrasyon()
    lg = lambda p: np.log((p + 0.02) / (1.02 - p))
    c = 1 / (1 + np.exp(-(k['a'] + k['b'] * lg(ham))))
    return float(expit(logit(np.clip(c, 0.01, 0.99)) + k['mu']))


KORIDOR = {'breather': 1, 'normal': 4, 'combo': 5, 'hard': 8, 'veryhard': 10}   # PM_47 K3 (+ cok zor)
ACILIS = {'breather': 3, 'normal': 3, 'combo': 3, 'hard': 2, 'veryhard': 2}      # PM_47 K4: ilk 3 adimda secenek


def hikaye(games, L):
    """Botlarin gercek oyunlarindan bolum ici egri olculeri."""
    ac, kor, dar, cig, aha_tek = [], [], [], [], []
    for g in games:
        tr = g['trace']
        if not tr:
            continue
        n_open = [t[0] for t in tr]
        ac.append(min(n_open[:3]))
        en, cur = 0, 0
        for x in n_open:
            cur = cur + 1 if x == 1 else 0
            en = max(en, cur)
        kor.append(en)
        dar.append(1.0 if any(x <= 2 for x in n_open[len(n_open) // 5:]) else 0.0)
        if g['outcome'] == 'win':
            k = max(1, int(0.3 * len(tr)))
            son = tr[-k:]
            cig.append(float(np.mean([t[0] / max(t[3], 1) for t in son])))
        a = 0
        for i, t in enumerate(tr):
            tek = t[0] == 1 and t[3] >= max(8, 0.25 * L.n)
            yalniz = (i == 0 or tr[i - 1][0] > 1) and (i == len(tr) - 1 or tr[i + 1][0] > 1)
            if tek and yalniz:
                a += 1
        aha_tek.append(a)
    f = lambda v, d=0.0: float(np.mean(v)) if v else d
    return dict(acilis=f(ac), koridor=f(kor), koridor_p90=float(np.quantile(kor, 0.9)) if kor else 0.0,
                darbogaz=f(dar), cig=f(cig, 0.0), aha_tek=f(aha_tek))


def oyna(L, W, tp, n, seed, slot, beta_sd=0.1, speed_sd=0.23):
    rng = np.random.default_rng(seed)
    games = []
    for _ in range(n):
        b = Bot(W, tp, beta=math.exp(beta_sd * rng.standard_normal()), speed=speed_sd * rng.standard_normal(), rng=rng)
        games.append(play(L, b, record=True, slot=slot))
    hk = hikaye(games, L)
    kay = [(g['n'] - g['moves']) / g['n'] for g in games if g['outcome'] != 'win']
    hk['kayip_kalan'] = float(np.median(kay)) if len(kay) >= 5 else None
    return summarize(games, L), hk


AGIRLIK_V4 = dict(hedef=4.0, yakin_kacis=1.5, az_kalmisti=1.0, aha=1.5, acilis=1.0, darbogaz=1.0, cig=1.0,
                  koridor=2.0, erken_olum=2.0, ezber=1.5, sure_payi=1.5, merkez=0.5)


def odul(st, hk, p, role, slot, w=AGIRLIK_V4, merkez_payi=0.0):
    alt, ust, _, _ = bant(role, slot)
    orta, yari = (alt + ust) / 2, max((ust - alt) / 2, 0.04)
    hit = math.exp(-((p - orta) / (1.6 * yari)) ** 2)          # bant kenarinda ~0,68, bandin bir yarisi disarida ~0,2
    kayip = max(1e-9, st['bomb'] + st['time'])
    sure_payi = st['time'] / kayip if (1 - st['win']) > 0.02 else 0.0
    kor_sinir = KORIDOR.get(role, 4)
    t = dict(
        hedef=w['hedef'] * hit,
        yakin_kacis=w['yakin_kacis'] * min(st['near_win'] / 0.15, 1.0),
        az_kalmisti=w['az_kalmisti'] * min(st['near_loss'] / 0.15, 1.0),
        aha=w['aha'] * min(hk['aha_tek'] / 2.0, 1.0),
        acilis=w['acilis'] * min(hk['acilis'] / ACILIS.get(role, 3), 1.0),
        darbogaz=w['darbogaz'] * (hk['darbogaz'] if role != 'breather' else 1.0),
        cig=w['cig'] * (min(hk['cig'] / 0.35, 1.0) if role in ('normal', 'combo', 'breather') else 1.0),
        koridor=-w['koridor'] * max(0.0, hk['koridor_p90'] - kor_sinir) / kor_sinir,
        erken_olum=-w['erken_olum'] * st['early_loss'] * (1 - st['win']),
        ezber=-w['ezber'] * max(0.0, st['death_conc'] - 0.5) * (1 - st['win']),
        sure_payi=-w['sure_payi'] * max(0.0, sure_payi - 0.4) if role in ('hard', 'veryhard') else 0.0,
        merkez=-w['merkez'] * merkez_payi,
    )
    for k in ('yakin_kacis', 'az_kalmisti', 'aha', 'acilis', 'darbogaz', 'cig'):
        t[k] *= hit                                              # keyif ancak zorluk hedefteyse sayilir (kapi)
    return sum(t.values()), t, hit


# ---------------------------------------------------------------- odul v4.1: kitabin kurallari odulun icinde
# Elestirmen (psikoloji ajani) gen2'nin 60 bolumunden 39'unu reddetti: normal bolumlerde bogaz yok (K2/K3),
# zor bolumlerde kayip erken (K7). v4'teki vekiller (bot izlerinde "tek basina aha", "koridor") kitabin
# K3'uyle celisiyordu: kitapta Zeyd'in sevdigi an kisa bir BOGAZ (2-4 ardisik tek secenek), tek basina anlar degil.
# v4.1 kitabin olcusunu (rsmodel/egri.py, cozum yolu boyunca secenek) dogrudan kullanir; esikler
# Tools/ajan/tip_varsayilan.json. Ezber cezasi kaldirildi: bombali bolumde kayip hep fitil hamlesinde olur,
# olcu anlamsizdi (Ders 37).
import os as _os
_ESIK_YOL = _os.path.join(_os.path.dirname(__file__), '..', '..', 'ajan', 'tip_varsayilan.json')
ESIK = json.load(open(_ESIK_YOL))['tipler']
TIP = {'breather': 'nefes', 'normal': 'normal', 'combo': 'normal', 'hard': 'zor', 'veryhard': 'super-zor'}
AGIRLIK_V41 = dict(hedef=4.0, yakin_kacis=1.5, az_kalmisti=1.0, kural=2.0, erken_olum=2.0, sure_payi=1.5, merkez=0.5)


def kitap(eg, kayip_kalan, role):
    """Her kural icin 0 (gecti) ya da 0,6-1,0 (kaldi; uzaklikla artar). Elestirmenle ayni esikler."""
    t = ESIK[TIP[role]]
    pen = {}
    pen['R03'] = max(0, t['ilk3_min_secenek'] - eg['ilk3_min']) / t['ilk3_min_secenek']
    lo, hi = t['en_uzun_bogaz_min'], min(t['en_uzun_bogaz_max'], 10)
    pen['R04'] = (max(0, lo - eg['en_uzun_bogaz']) + max(0, eg['en_uzun_bogaz'] - hi)) / max(1, lo)
    pen['R05'] = float(max(0, t['bogaz_sayisi_min'] - eg['bogaz_sayisi']))
    if t['cig_orani_min'] is not None:
        pen['R06'] = max(0.0, t['cig_orani_min'] - eg['cig_goreli']) / t['cig_orani_min']
    pen['R07'] = max(0.0, eg['ilk_tuzak'] - 0.30) / 0.30
    pen['R09'] = 0.0 if eg['fitil_ok'] else 1.0
    if role in ('hard', 'veryhard'):
        pen['R17'] = 1.0 if kayip_kalan is None else max(0.0, kayip_kalan - 0.20) / 0.20
    return {k: (0.0 if v <= 1e-9 else 0.6 + 0.4 * min(v, 1.0)) for k, v in pen.items()}


def odul_v41(st, hk, eg, p, role, slot, w=AGIRLIK_V41, merkez_payi=0.0):
    alt, ust, _, _ = bant(role, slot)
    orta, yari = (alt + ust) / 2, max((ust - alt) / 2, 0.04)
    hit = math.exp(-((p - orta) / (1.6 * yari)) ** 2)
    kayip = max(1e-9, st['bomb'] + st['time'])
    sure_payi = st['time'] / kayip if (1 - st['win']) > 0.02 else 0.0
    kc = kitap(eg, hk.get('kayip_kalan'), role)
    t = dict(
        hedef=w['hedef'] * hit,
        yakin_kacis=w['yakin_kacis'] * min(st['near_win'] / 0.15, 1.0) * hit,
        az_kalmisti=w['az_kalmisti'] * min(st['near_loss'] / 0.15, 1.0) * hit,
        kural=-w['kural'] * sum(kc.values()),
        erken_olum=-w['erken_olum'] * st['early_loss'] * (1 - st['win']),
        sure_payi=-w['sure_payi'] * max(0.0, sure_payi - 0.4) if role in ('hard', 'veryhard') else 0.0,
        merkez=-w['merkez'] * merkez_payi,
    )
    # Zorluk kati kapi: kural cezalari toplami hedef teriminden buyuk olabildigi icin uretici zorlugu feda edip
    # kurallari tutturuyordu (59: cok zor bolum %74). Bandin disi (hit < 0,5, yaklasik bant yariminin 1,3 kati
    # disari) her zaman banttaki her adaydan kotu.
    if hit < 0.5:
        t['kapi'] = -8.0
    return sum(t.values()), t, hit, kc
