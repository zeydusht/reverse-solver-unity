"""Bolum uretici: evrimsel arama + odul-ceza fonksiyonu.

Dongu (Eiben & Smith'in evrimsel algoritmasi):
  1) Nufus: N aday bolum
  2) Her adayi botlar oynar (Monte Carlo) -> odul hesaplanir
  3) En iyiler secilir, kucuk degisikliklerle (mutasyon) cocuklar uretilir
  4) Tekrar. Her nesilde ortalama odul artar.

ODUL = bolumun "iyi" sayilmasi icin ne istedigimiz. Sutton & Barto'nun uyarisi:
odul NE istedigini soyler, NASIL yapilacagini degil. Yanlis odul -> model
odulu kandirir (reward hacking). Ornek: Zeyd'in gordugu "hep ortaya 3 bomba".
"""
import copy, json, math
import numpy as np
from .engine import Level, Session, DIRS
from .features import bomb_plans, bomb_need, popcount
from .sim import simulate

# ---------------------------------------------------------------- odul agirliklari
REWARD_V1 = dict(
    hedef=3.0,        # hedef zorlukta olmak (kazanma orani hedefe yakin)
    yakin_kacis=2.0,  # son saniyelerde kazanmak (heyecan)
    az_kalmisti=1.0,  # bitirmeye cok yakin kaybetmek (tekrar denetir)
    aha=1.5,          # cok parca varken tek dogru parca anlari (Zeyd'in en sevdigi an)
    erken_olum=2.0,   # CEZA: ilk ceyrekte olmek (husran)
    ezber=1.5,        # CEZA: hep ayni hamlede olmek (ezber merdiveni)
    sikici=1.0,       # CEZA: hic dar an yok, hep cok secenek (dusundurmuyor)
    cesitlilik=0.0,   # CEZA: diger bolumlere benzemek (0 = kapali)
)


def reward(stats, design, target, w, crowd=0.0):
    hit = math.exp(-((stats['win'] - target) / 0.08) ** 2)
    aha = min(stats['aha'] / 3.0, 1.0)
    bored = max(0.0, 1 - design['narrow_frac'] * 4) * (1.0 if design['open_mean'] > 6 else 0.5)
    terms = dict(
        hedef=w['hedef'] * hit,
        yakin_kacis=w['yakin_kacis'] * min(stats['near_win'] / 0.15, 1.0),
        az_kalmisti=w['az_kalmisti'] * min(stats['near_loss'] / 0.15, 1.0),
        aha=w['aha'] * aha,
        erken_olum=-w['erken_olum'] * stats['early_loss'] * (1 - stats['win']),
        ezber=-w['ezber'] * stats['death_conc'] * (1 - stats['win']),
        sikici=-w['sikici'] * bored,
        cesitlilik=-w['cesitlilik'] * crowd,
    )
    if w.get('kapi'):
        # v3: keyif terimleri ancak zorluk hedefteyse sayilir (hedef bir KAPI)
        fun = terms['yakin_kacis'] + terms['az_kalmisti'] + terms['aha']
        terms['yakin_kacis'] *= hit; terms['az_kalmisti'] *= hit; terms['aha'] *= hit
    return sum(terms.values()), terms


REWARD_V3 = dict(REWARD_V1, kapi=True)


# ---------------------------------------------------------------- genom
class Genome:
    """Tahta geometrisi (parcalar + tirnaklar) + engel yerlesimi + sure."""

    def __init__(self, base_raw, nails=None, bombs=None, sealed=None, timer=None, vflip=None, hflip=None):
        self.base = base_raw
        self.nails = dict(nails or {})
        self.bombs = dict(bombs or {})
        self.sealed = {k: list(v) for k, v in (sealed or {}).items()}
        self.timer = timer or base_raw['timer']
        self.vflip = dict(vflip or {})
        self.hflip = dict(hflip or {})

    def copy(self):
        return Genome(self.base, self.nails, self.bombs, self.sealed, self.timer, self.vflip, self.hflip)

    def to_raw(self, gid='GEN'):
        d = copy.deepcopy(self.base)
        d['id'] = gid
        d['version'] = 1
        d['nails'] = {str(k): v for k, v in self.nails.items()}
        d['bombs'] = {str(k): v for k, v in self.bombs.items()}
        d['sealed'] = {k: sorted(v) for k, v in self.sealed.items() if v}
        d['timer'] = int(self.timer)
        V = json.loads(json.dumps(d['vEdge']))
        H = json.loads(json.dumps(d['hEdge']))
        for (y, x), v in self.vflip.items():
            V[y][x] = v
        for (y, x), v in self.hflip.items():
            H[y][x] = v
        d['vEdge'], d['hEdge'] = V, H
        d['intro'] = None
        d['lesson'] = None
        d['role'] = 'generated'
        d['base_id'] = self.base.get('base_id', self.base['id'])
        return d

    def level(self, gid='GEN'):
        return Level(self.to_raw(gid))


def strip(raw):
    d = copy.deepcopy(raw)
    d['nails'], d['bombs'], d['sealed'] = {}, {}, {}
    return d


def geometric_ok(L):
    """Parca cikarmak hic kimseyi kilitlemez -> acgozlu cozum yeterli."""
    pres = L.full_mask()
    while pres:
        f = L.free_pieces(pres)
        if not f:
            return False
        pres &= ~(1 << f[0])
    return True


def smart_win(L, tries=4, seed=0):
    """Bombaya oncelik veren akilli oyuncu kazanabiliyor mu? (bolum adil mi)"""
    rng = np.random.default_rng(seed)
    for t in range(tries):
        s = Session(L)
        while s.outcome is None:
            o = s.open_pieces()
            if not o:
                break
            live = [(f, b) for b, f in s.bombs.items() if s.is_present(b)]
            pick = None
            if live:
                urg = sorted(live, key=lambda fb: fb[0] - bomb_need(L, s, fb[1])[1])
                for f, b in urg:
                    m, need = bomb_need(L, s, b)
                    cand = [p for p in o if (m >> p) & 1]
                    if cand:
                        pick = b if b in cand else cand[int(rng.integers(len(cand)))]
                        break
            if pick is None:
                pick = o[int(rng.integers(len(o)))]
            s.try_exit(pick)
        if s.outcome == 'win':
            return True
    return False


# ---------------------------------------------------------------- mutasyon
class Mutator:
    def __init__(self, card, rng):
        self.c = card
        self.rng = rng

    def random_piece(self, L, exclude=()):
        cand = [p for p in range(L.n) if p not in exclude and len(L.pieces[p]) == 1]
        return int(self.rng.choice(cand)) if cand else None

    def mutate(self, g, L):
        g = g.copy()
        c, r = self.c, self.rng
        ops = ['bomb_move', 'fuse', 'nail_move', 'nail_count', 'wall', 'timer', 'joint', 'bomb_addrem', 'nail_addrem']
        for _ in range(int(r.integers(1, 4))):
            op = ops[int(r.integers(len(ops)))]
            if op == 'bomb_addrem':
                if len(g.bombs) < c['bombs'][1] and (r.random() < 0.5 or len(g.bombs) <= c['bombs'][0]):
                    p = self.random_piece(L, set(g.bombs) | set(g.nails))
                    if p is not None:
                        g.bombs[p] = int(r.integers(int(0.3 * L.n), int(0.9 * L.n) + 1))
                elif len(g.bombs) > c['bombs'][0]:
                    del g.bombs[list(g.bombs)[int(r.integers(len(g.bombs)))]]
            elif op == 'bomb_move' and g.bombs:
                k = list(g.bombs)[int(r.integers(len(g.bombs)))]
                p = self.random_piece(L, set(g.bombs) | set(g.nails))
                if p is not None:
                    g.bombs[p] = g.bombs.pop(k)
            elif op == 'fuse' and g.bombs:
                k = list(g.bombs)[int(r.integers(len(g.bombs)))]
                g.bombs[k] = int(np.clip(g.bombs[k] + r.integers(-4, 5), 3, L.n))
            elif op == 'nail_addrem':
                if len(g.nails) < c['nails'][1] and (r.random() < 0.5 or len(g.nails) <= c['nails'][0]):
                    p = self.random_piece(L, set(g.bombs) | set(g.nails))
                    if p is not None:
                        g.nails[p] = int(r.integers(3, 16))
                elif len(g.nails) > c['nails'][0]:
                    del g.nails[list(g.nails)[int(r.integers(len(g.nails)))]]
            elif op == 'nail_move' and g.nails:
                k = list(g.nails)[int(r.integers(len(g.nails)))]
                p = self.random_piece(L, set(g.bombs) | set(g.nails))
                if p is not None:
                    g.nails[p] = g.nails.pop(k)
            elif op == 'nail_count' and g.nails:
                k = list(g.nails)[int(r.integers(len(g.nails)))]
                g.nails[k] = int(np.clip(g.nails[k] + r.integers(-3, 4), 2, 20))
            elif op == 'wall':
                side = DIRS[int(r.integers(4))]
                lanes = g.sealed.setdefault(side, [])
                nmax = L.w if side in ('U', 'D') else L.h
                total = sum(len(v) for v in g.sealed.values())
                lane = int(r.integers(nmax))
                if lane in lanes:
                    lanes.remove(lane)
                elif total < c['walls'][1]:
                    lanes.append(lane)
            elif op == 'timer':
                lo, hi = c['spm']
                g.timer = int(np.clip(g.timer + r.integers(-8, 9), lo * L.n, hi * L.n))
            elif op == 'joint':
                if r.random() < 0.5:
                    y, x = int(r.integers(L.h)), int(r.integers(1, L.w))
                    g.vflip[(y, x)] = int(r.choice([-1, 0, 1]))
                else:
                    y, x = int(r.integers(1, L.h)), int(r.integers(L.w))
                    g.hflip[(y, x)] = int(r.choice([-1, 0, 1]))
        return g


# ---------------------------------------------------------------- imza ve benzerlik
def signature(L, base_ids=None):
    """Bolumun 'tarzi': taban tahta + bombalarin/kilitlerin yeri (3x3 isi haritasi), duvarlar, sure."""
    def heat(ps):
        h = np.zeros(9)
        for p in ps:
            x, y = L.cell_center(p)
            gx = min(int(3 * x / L.w), 2); gy = min(int(3 * y / L.h), 2)
            h[gy * 3 + gx] += 1
        return h / max(len(ps), 1)
    walls = np.array([len(L.sealed.get(d, [])) for d in DIRS]) / 4.0
    fz = np.mean([f / L.n for f in L.bombs.values()]) if L.bombs else 0
    base = np.zeros(len(base_ids or []))
    bid = L.raw.get('base_id', L.id)
    if base_ids and bid in base_ids:
        base[base_ids.index(bid)] = 1.0
    return np.r_[heat(L.bombs) * 1.5, heat(L.nails), walls * 0.5, fz, L.timer / L.n / 3, base]


def bomb_center_share(L):
    """Bombalarin ortadaki 3x3 bolgede olma payi (Zeyd'in 'hep ortada' gozlemi)."""
    if not L.bombs:
        return 0.0
    k = 0
    for p in L.bombs:
        x, y = L.cell_center(p)
        if abs(x - (L.w - 1) / 2) <= 1.0 and abs(y - (L.h - 1) / 2) <= 1.0:
            k += 1
    return k / len(L.bombs)


# ---------------------------------------------------------------- degerlendirme
def evaluate(g, W, tp, target, weights, n_games=60, seed=0, slot=30, base_ids=None):
    from .levelfeat import design_features
    L = g.level()
    if not geometric_ok(L):
        return None
    if g.bombs and not smart_win(L, seed=seed):
        return None
    st = simulate(L, W, tp, n_games=n_games, seed=seed, slot=slot)
    des = design_features(L, n_rand=20, seed=seed)
    R, terms = reward(st, des, target, weights)
    return dict(R=R, R_hist=[R], terms=terms, stats=st, design=des, sig=signature(L, base_ids), center=bomb_center_share(L))


def crowding(sigs, i, sigma=0.6, archive=None, sigma_arch=0.3):
    """Fitness sharing (Eiben & Smith 5.5.3): kalabalik bolgedeki aday cezalandirilir."""
    s = 0.0
    for j, sj in enumerate(sigs):
        if j == i:
            continue
        d = np.linalg.norm(sigs[i] - sj)
        s += max(0.0, 1 - d / sigma)
    for sj in (archive or []):
        n = min(len(sj), len(sigs[i]))
        d = np.linalg.norm(sigs[i][:n] - sj[:n])
        s += max(0.0, 1 - d / sigma_arch)
    return s


def evolve(seeds, card, W, tp, target, weights, pop=20, gens=14, n_games=60, seed=0, log=None, archive_sigs=None,
           reeval=False):
    rng = np.random.default_rng(seed)
    base_ids = [b['id'] for b in seeds]
    mut = Mutator(card, rng)
    P = []
    tries = 0
    while len(P) < pop and tries < pop * 30:
        tries += 1
        base = seeds[int(rng.integers(len(seeds)))]
        g = Genome(strip(base), timer=int(base['timer']))
        L0 = g.level()
        for _ in range(int(rng.integers(3, 7))):
            g = mut.mutate(g, L0)
        while len(g.bombs) < card['bombs'][0]:
            g = mut.mutate(g, L0)
        e = evaluate(g, W, tp, target, weights, n_games, int(rng.integers(1e9)), base_ids=base_ids)
        if e:
            P.append((g, e))
    history = []
    for gen in range(gens):
        sigs = [e['sig'] for _, e in P]
        scored = []
        for i, (g, e) in enumerate(P):
            cr = crowding(sigs, i, archive=archive_sigs)
            Rtot = e['R'] - weights['cesitlilik'] * cr
            scored.append((Rtot, cr, g, e))
        scored.sort(key=lambda t: -t[0])
        Rs = [t[0] for t in scored]
        rec = dict(gen=gen, best=round(Rs[0], 3), mean=round(float(np.mean(Rs)), 3),
                   win_mean=round(float(np.mean([t[3]['stats']['win'] for t in scored])), 3),
                   center=round(float(np.mean([t[3]['center'] for t in scored])), 3),
                   diversity=round(float(np.mean([np.linalg.norm(a - b) for i, a in enumerate(sigs) for b in sigs[i + 1:]])), 3))
        history.append(rec)
        if log:
            log(rec)
        elite = scored[:max(2, pop // 5)]
        if reeval:
            # sansli kazanan korumasi: elitler her nesilde yeni zarlarla yeniden olculur, ortalama alinir
            for t in elite:
                e = t[3]
                e2 = evaluate(t[2], W, tp, target, weights, n_games, int(rng.integers(1e9)), base_ids=base_ids)
                if e2:
                    e['R_hist'].append(e2['R'])
                    e['R'] = float(np.mean(e['R_hist']))
                    e['stats']['win'] = (e['stats']['win'] * (len(e['R_hist']) - 1) + e2['stats']['win']) / len(e['R_hist'])
        children = []
        while len(children) < pop - len(elite):
            # turnuva secimi: rastgele 3 aday, en iyisi ebeveyn
            k = rng.choice(len(scored), size=3, replace=False)
            parent = scored[int(min(k))][2]
            child = mut.mutate(parent, parent.level())
            e = evaluate(child, W, tp, target, weights, n_games, int(rng.integers(1e9)), base_ids=base_ids)
            if e:
                children.append((child, e))
        P = [(g, e) for _, _, g, e in elite] + children
    sigs = [e['sig'] for _, e in P]
    final = sorted(((e['R'] - weights['cesitlilik'] * crowding(sigs, i, archive=archive_sigs), g, e) for i, (g, e) in enumerate(P)), key=lambda t: -t[0])
    return final, history
