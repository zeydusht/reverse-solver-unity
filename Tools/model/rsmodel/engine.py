"""Reverse Solver oyun kurallarinin Python kopyasi.

Unity'deki Core/Rules/TravelRule.cs + Session/GameSession.cs ile ayni kurallar:
- Bir parca bir yone ancak yolundaki ve yanindan tirnakla tutan parcalar
  gittiyse cikabilir (ENGEL KUMESI). Parca cikarmak baska parcayi asla
  kilitlemez, bu yuzden her parca/yon icin kume bir kez hesaplanir.
- Cikistan sonra sira: kilit sayaclari azalir -> supap -> fitiller azalir -> kazanma.

Hiz icin tahta durumu bit maskesi (Python int / numpy uint64) olarak tutulur.
"""
import json
import numpy as np

DIRS = ['U', 'D', 'L', 'R']
DX = {'U': 0, 'D': 0, 'L': -1, 'R': 1}
DY = {'U': -1, 'D': 1, 'L': 0, 'R': 0}
OPP = {'U': 'D', 'D': 'U', 'L': 'R', 'R': 'L'}
VERT = {'U': True, 'D': True, 'L': False, 'R': False}


class Level:
    def __init__(self, d):
        self.raw = d
        self.id = d['id']
        self.version = d.get('version', 1)
        self.lv = d.get('lv', 0)
        self.w, self.h = d['w'], d['h']
        self.timer = d.get('timer', 60)
        p = d['pieces']
        p = json.loads(p) if isinstance(p, str) else p
        self.pieces = [[tuple(c) for c in cells] for cells in p]
        self.V = [[0 if v is None else v for v in row] for row in d['vEdge']]
        self.H = [[0 if v is None else v for v in row] for row in d['hEdge']]
        self.sealed = {k: list(v) for k, v in (d.get('sealed') or {}).items()}
        self.nails = {int(k): int(v) for k, v in (d.get('nails') or {}).items()}
        self.bombs = {int(k): int(v) for k, v in (d.get('bombs') or {}).items()}
        s = d.get('solution') or []
        s = json.loads(s) if isinstance(s, str) else s
        self.solution = [(m['piece'], m['dir']) for m in s]
        self.role = d.get('role')
        self.n = len(self.pieces)
        self.owner = {}
        for i, cells in enumerate(self.pieces):
            for c in cells:
                self.owner[c] = i
        self._compute_block_sets()

    # --- TravelRule kopyasi -------------------------------------------------
    def on_board(self, c):
        return 0 <= c[0] < self.w and 0 <= c[1] < self.h

    def edge_of(self, x, y, side):
        if side == 'L':
            if x == 0: return 0
            v = self.V[y][x]
        elif side == 'R':
            if x == self.w - 1: return 0
            v = self.V[y][x + 1]
        elif side == 'U':
            if y == 0: return 0
            v = self.H[y][x]
        else:
            if y == self.h - 1: return 0
            v = self.H[y + 1][x]
        if v == 0: return 0
        if side in ('L', 'U'):
            return 1 if v == -1 else -1
        return 1 if v == 1 else -1

    def catches(self, home, side, n):
        return not (self.edge_of(home[0], home[1], side) <= 0 and
                    self.edge_of(n[0], n[1], OPP[side]) <= 0)

    def lane_blocked(self, cells, d):
        lanes = self.sealed.get(d) or []
        if not lanes: return False
        for c in cells:
            lane = c[0] if VERT[d] else c[1]
            if lane in lanes: return True
        return False

    def _compute_block_sets(self):
        """S[p][d] = cikmak icin gitmesi gereken parcalar (bit maskesi). wall[p][d] = duvar."""
        n = self.n
        self.S = [[0] * 4 for _ in range(n)]
        self.wall = [[False] * 4 for _ in range(n)]
        for p, cells in enumerate(self.pieces):
            for di, d in enumerate(DIRS):
                if self.lane_blocked(cells, d):
                    self.wall[p][di] = True
                    continue
                perp = ('L', 'R') if VERT[d] else ('U', 'D')
                mask = 0
                k = 0
                while True:
                    at = [(c[0] + DX[d] * k, c[1] + DY[d] * k) for c in cells]
                    if all(not self.on_board(a) for a in at):
                        break
                    if k > 0:
                        for a in at:
                            if self.on_board(a):
                                o = self.owner.get(a, -1)
                                if o >= 0 and o != p: mask |= 1 << o
                    for i, a in enumerate(at):
                        if not self.on_board(a): continue
                        for side in perp:
                            nb = (a[0] + DX[side], a[1] + DY[side])
                            if nb in at: continue
                            o = self.owner.get(nb, -1)
                            if o < 0 or o == p: continue
                            if self.catches(cells[i], side, nb):
                                mask |= 1 << o
                    k += 1
                self.S[p][di] = mask
        # numpy kopyalari (hizli simulasyon icin)
        self.S_np = np.array([[np.uint64(m) for m in row] for row in self.S], dtype=np.uint64) \
            if n <= 64 else None
        self.wall_np = np.array(self.wall, dtype=np.bool_)

    # --- yardimcilar ----------------------------------------------------------
    def full_mask(self):
        return (1 << self.n) - 1

    def exit_dirs(self, present, p):
        out = []
        for di in range(4):
            if not self.wall[p][di] and (present & self.S[p][di]) == 0:
                out.append(DIRS[di])
        return out

    def free_pieces(self, present):
        """Geometrik olarak cikabilen parcalar (kilit filtresiz)."""
        out = []
        m = present
        while m:
            low = m & -m
            p = low.bit_length() - 1
            m ^= low
            for di in range(4):
                if not self.wall[p][di] and (present & self.S[p][di]) == 0:
                    out.append(p)
                    break
        return out

    def cell_center(self, p):
        cs = self.pieces[p]
        return (sum(c[0] for c in cs) / len(cs), sum(c[1] for c in cs) / len(cs))


class Session:
    """GameSession'in kurallarinin kopyasi (sure haric)."""

    def __init__(self, L):
        self.L = L
        self.present = L.full_mask()
        self.nails = dict(L.nails)
        self.bombs = dict(L.bombs)
        self.moves = 0
        self.outcome = None
        self.valves = 0

    def clone(self):
        s = Session.__new__(Session)
        s.L = self.L; s.present = self.present; s.nails = dict(self.nails)
        s.bombs = dict(self.bombs); s.moves = self.moves; s.outcome = self.outcome; s.valves = self.valves
        return s

    def is_present(self, p):
        return (self.present >> p) & 1 == 1

    def open_pieces(self):
        """Oyuncunun simdi cikarabilecegi parcalar: geometrik serbest ve kilitsiz."""
        return [p for p in self.L.free_pieces(self.present) if self.nails.get(p, 0) <= 0]

    def try_exit(self, p, d=None):
        if self.outcome is not None: return False
        if not self.is_present(p): return False
        if self.nails.get(p, 0) > 0: return False
        dirs = self.L.exit_dirs(self.present, p)
        if not dirs: return False
        if d is not None and d not in dirs: return False
        self._remove(p)
        return True

    def _remove(self, p):
        self.present &= ~(1 << p)
        self.moves += 1
        for k in sorted(self.nails):
            if self.nails[k] > 0: self.nails[k] -= 1
        free = self.L.free_pieces(self.present)
        if free:
            pick, low = -1, 10 ** 9
            allnailed = True
            for q in free:
                n = self.nails.get(q, 0)
                if n <= 0:
                    allnailed = False; break
                if n < low: low, pick = n, q
            if allnailed:
                self.nails[pick] = 0
                self.valves += 1
        blown = False
        for k in list(self.bombs):
            if not self.is_present(k):
                del self.bombs[k]; continue
            self.bombs[k] -= 1
            if self.bombs[k] <= 0: blown = True
        if blown:
            self.outcome = 'bomb'
        elif self.present == 0:
            self.outcome = 'win'


def load_set(path):
    d = json.load(open(path, encoding='utf-8'))
    L = d['levels'] if isinstance(d, dict) else d
    return [Level(x) for x in L]
