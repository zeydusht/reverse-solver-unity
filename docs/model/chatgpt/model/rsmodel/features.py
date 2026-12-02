"""Hamle anindaki durum ve aday parca ozellikleri.

Her hamlede oyuncunun onunde birkac "acik" parca var. Her aday icin
ozellikler hesaplanir; oyuncu birini secer. Secim modeli (lojistik / sinir agi)
"insan hangi parcayi secer" sorusunu buradan ogrenir.
"""
import math
from .engine import DIRS

CAND_FEATS = [
    'is_bomb',        # adayin kendisi bombali parca
    'on_path',        # en acil bombanin kazi yolunda (bombaya giden yolu aciyor)
    'urgency',        # yolunda oldugu bombanin aciliyeti 1/(pay+1)
    'near_last',      # bir onceki cikan parcaya yakinlik (0..1, 1 = hemen yaninda)
    'edge_dist',      # kenara kac hucre kayacak (normalize)
    'n_dirs',         # kac yonden cikabiliyor (1..4, /4)
    'crowd',          # etrafindaki dolu komsu sayisi /4
    'unlock',         # cikarsa kac yeni parca acilir (normalize)
    'is_chain',       # zincirli cift
    'y_pos',          # ustte mi altta mi (0 ust, 1 alt)
    'center',         # merkeze yakinlik (1 = tam orta)
    'was_nailed',     # kilidi yeni acilmis parca
]

CTX_FEATS = [
    'open_n_log',     # acik parca sayisi (log)
    'progress',       # bolumde ne kadar ilerlendi (0..1)
    'bomb_pressure',  # en dar bomba payi icin baski 1/(pay+1), bomba yoksa 0
    'n_bombs_left',   # kalan bomba (normalize)
    'nails_left',     # kilitli parca var mi (pay)
]


def _greedy_dig(L, present, target, nails=None):
    """Hizli yaklasik kazi (ust sinir)."""
    best_mask, best_n = None, 10 ** 9
    tb = 1 << target
    for di in range(4):
        if L.wall[target][di]:
            continue
        cur = present
        R = L.S[target][di] & cur
        removed, order_n, ok = 0, 0, True
        for _ in range(L.n + 5):
            if R & cur == 0:
                break
            free = [p for p in L.free_pieces(cur) if p != target and (R >> p) & 1]
            if free:
                for p in free:
                    cur &= ~(1 << p); removed |= 1 << p; order_n += 1
                continue
            newR = R
            m = R & cur
            while m:
                low = m & -m; q = low.bit_length() - 1; m ^= low
                bd, bn = None, 10 ** 9
                for dd in range(4):
                    if L.wall[q][dd]: continue
                    blk = L.S[q][dd] & cur
                    if blk & tb: continue
                    c = popcount(blk & ~R)
                    if c < bn: bn, bd = c, blk
                if bd is not None: newR |= bd
            if newR == R:
                ok = False; break
            R = newR
        if ok and order_n + 1 < best_n:
            best_n, best_mask = order_n + 1, removed | tb
    return best_mask


def dig_set(L, present, target, nails=None, budget=20000):
    """Hedef parcanin cikmasi icin gitmesi gereken EN KUCUK parca kumesi (hedef dahil).

    Dal-sinir aramasi (PM_69'daki slack_true ile ayni fikir): gereken her parca
    icin bir cikis yonu secilir; o yondeki engeller de gerekli olur. Secimler
    dongu kurmamali. Kume en kucuk tutulur. Butce asilirsa acgozlu sonuc doner.
    """
    g = _greedy_dig(L, present, target, nails)
    best = [g if g is not None else present, popcount(g) if g is not None else 10 ** 9]
    nodes = [0]
    tb = 1 << target

    def dirs_of(q):
        out = []
        for dd in range(4):
            if L.wall[q][dd]:
                continue
            blk = L.S[q][dd] & present
            out.append(blk)
        out.sort(key=popcount)
        return out

    cache = {}

    def acyclic(choice):
        # her parca secilen yonundeki engellerden sonra cikar: graf dongusuz olmali
        state = {}
        def visit(q):
            st = state.get(q, 0)
            if st == 1: return False
            if st == 2: return True
            state[q] = 1
            m = choice[q]
            while m:
                low = m & -m; r = low.bit_length() - 1; m ^= low
                if not visit(r): return False
            state[q] = 2
            return True
        return all(visit(q) for q in choice)

    def rec(req, choice):
        nodes[0] += 1
        if nodes[0] > budget:
            return
        if popcount(req) >= best[1]:
            return
        pend = req
        for q in choice: pend &= ~(1 << q)
        if pend == 0:
            if acyclic(choice):
                best[0], best[1] = req, popcount(req)
            return
        low = pend & -pend
        q = low.bit_length() - 1
        if q not in cache: cache[q] = dirs_of(q)
        for blk in cache[q]:
            if q != target and blk & tb:
                continue
            choice[q] = blk
            rec(req | blk, choice)
            del choice[q]

    rec(tb, {})
    mask = best[0]
    if nails:
        wait = max((nails.get(p, 0) for p in range(L.n) if (mask >> p) & 1 and p != target), default=0)
        if wait + 1 > popcount(mask):
            pass  # bekleme payi slack hesabinda ayrica kullanilir
    return mask


def popcount(x):
    return bin(x).count('1')


def step_features(sess, last_piece, total):
    """Bir hamle anindaki aday listesi + aday ozellikleri + baglam ozellikleri."""
    L = sess.L
    present = sess.present
    opens = sess.open_pieces()
    if not opens:
        return [], [], {}
    # bomba yollari
    bomb_info = []  # (fuse_left, dig_mask, slack)
    for b, f in sess.bombs.items():
        if not sess.is_present(b):
            continue
        dm, need_n = bomb_need(L, sess, b)
        bomb_info.append((f, dm, f - need_n))
    bomb_info.sort(key=lambda t: t[2])
    urgent = bomb_info[0] if bomb_info else None
    W, H = L.w, L.h
    cx, cy = (W - 1) / 2, (H - 1) / 2
    maxd = max(W, H)
    if last_piece is not None:
        lx, ly = L.cell_center(last_piece)
    free_before = len(opens)
    feats = []
    for c in opens:
        x, y = L.cell_center(c)
        f = {}
        f['is_bomb'] = 1.0 if c in sess.bombs else 0.0
        f['on_path'] = 1.0 if (urgent and (urgent[1] >> c) & 1) else 0.0
        u = 0.0
        for fl, dm, sl in bomb_info:
            if (dm >> c) & 1:
                u = max(u, 1.0 / (max(sl, 0) + 1))
        f['urgency'] = u
        if last_piece is None:
            f['near_last'] = 0.0
        else:
            d = abs(x - lx) + abs(y - ly)
            f['near_last'] = 1.0 / (1.0 + d)
        dirs = L.exit_dirs(present, c)
        ed = 99
        for d in dirs:
            cells = L.pieces[c]
            if d == 'U': e = min(cc[1] for cc in cells) + 1
            elif d == 'D': e = H - max(cc[1] for cc in cells)
            elif d == 'L': e = min(cc[0] for cc in cells) + 1
            else: e = W - max(cc[0] for cc in cells)
            ed = min(ed, e)
        f['edge_dist'] = ed / maxd
        f['n_dirs'] = len(dirs) / 4
        nb = 0
        for cc in L.pieces[c]:
            for d in DIRS:
                n = (cc[0] + (1 if d == 'R' else -1 if d == 'L' else 0),
                     cc[1] + (1 if d == 'D' else -1 if d == 'U' else 0))
                o = L.owner.get(n, -1)
                if o >= 0 and o != c and (present >> o) & 1:
                    nb += 1
        f['crowd'] = nb / (4 * len(L.pieces[c]))
        after = present & ~(1 << c)
        newfree = len(L.free_pieces(after)) - (free_before - 1)
        f['unlock'] = max(newfree, 0) / 4
        f['is_chain'] = 1.0 if len(L.pieces[c]) > 1 else 0.0
        f['y_pos'] = y / max(H - 1, 1)
        f['center'] = 1 - (abs(x - cx) + abs(y - cy)) / (cx + cy + 1e-9)
        f['was_nailed'] = 1.0 if c in L.nails else 0.0
        feats.append([f[k] for k in CAND_FEATS])
    left = popcount(present)
    ctx = {
        'open_n_log': math.log(len(opens)),
        'progress': 1 - left / total,
        'bomb_pressure': (1.0 / (max(urgent[2], 0) + 1)) if urgent else 0.0,
        'n_bombs_left': len(bomb_info) / 4,
        'nails_left': sum(1 for k, v in sess.nails.items() if v > 0 and sess.is_present(k)) / 4,
    }
    return opens, feats, ctx


def plan_dig(L, target, width=120, present=None):
    """Isin aramasi (beam search): hedefi en az cikisla serbest birakan kazi plani.

    Her derinlikte en umut verici `width` durum tutulur. Puan = hedefin en ucuz
    yonundeki kalan engel + o engellerin kendi engelleri (yarim agirlik).
    Donus: (plan maskesi = cikarilacak parcalar + hedef, cikis sayisi).
    """
    start = present if present is not None else L.full_mask()
    tb = 1 << target

    def can_exit(cur):
        return any(not L.wall[target][d] and (L.S[target][d] & cur) == 0 for d in range(4))

    rel = 0
    frontier = [target]
    seen = {target}
    while frontier:
        q = frontier.pop()
        for d in range(4):
            if L.wall[q][d]:
                continue
            m = L.S[q][d] & start
            while m:
                low = m & -m; r = low.bit_length() - 1; m ^= low
                if r not in seen:
                    seen.add(r); frontier.append(r); rel |= 1 << r

    def score(cur):
        best = 10 ** 9
        for d in range(4):
            if L.wall[target][d]:
                continue
            blk = L.S[target][d] & cur
            h1 = popcount(blk)
            h2 = 0
            m = blk
            while m:
                low = m & -m; q = low.bit_length() - 1; m ^= low
                h2 += min((popcount(L.S[q][dd] & cur & ~blk) for dd in range(4)
                           if not L.wall[q][dd] and not (L.S[q][dd] & tb)), default=50)
            best = min(best, h1 + 0.5 * h2)
        return best

    if can_exit(start):
        return tb, 1
    beam = [(score(start), start)]
    for depth in range(1, L.n + 1):
        cand = {}
        for _, cur in beam:
            for p in L.free_pieces(cur):
                if p == target or not (rel >> p) & 1:
                    continue
                nxt = cur & ~(1 << p)
                if nxt in cand:
                    continue
                if can_exit(nxt):
                    return (start & ~nxt) | tb, depth + 1
                cand[nxt] = score(nxt)
        if not cand:
            break
        beam = sorted(((s, c) for c, s in cand.items()), key=lambda t: t[0])[:width]
    return start, popcount(start)


def bomb_plans(L):
    """Her bomba icin baslangic kazi plani (bir kez hesaplanir, Level uzerinde saklanir)."""
    if not hasattr(L, '_plans'):
        L._plans = {b: plan_dig(L, b)[0] for b in L.bombs}
    return L._plans


def bomb_need(L, sess, b):
    """Bombayi kurtarmak icin kalan gerekli cikis (plan + kilit beklemesi)."""
    m = bomb_plans(L)[b] & sess.present
    need = popcount(m)
    wait = 0
    mm = m & ~(1 << b)
    while mm:
        low = mm & -mm; q = low.bit_length() - 1; mm ^= low
        wait = max(wait, sess.nails.get(q, 0))
    return m, max(need, wait + 1)
