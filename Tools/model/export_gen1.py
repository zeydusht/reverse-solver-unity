"""Ada modelinin en iyi bolumlerini oyun bicimine cevir: docs/model/denemeler/gen1.json"""
import json, copy
from rsmodel.engine import Level, Session, DIRS
from rsmodel.generator import geometric_ok, smart_win

GI = json.load(open('out/gen_islands.json'))
fmt = json.load(open('../../Assets/_Game/Levels/sl100.json'))['format']
levels = []
for i, x in enumerate(GI['islands']):
    d = copy.deepcopy(x['raw'])
    base = d.pop('base_id', None)
    L = Level(d)
    assert geometric_ok(L), d['id']
    assert (not L.bombs) or smart_win(L, tries=8), d['id']
    # geometrik cozum (kilit/bomba gozetmeksizin, oyundaki solution alaniyla ayni anlam)
    pres = L.full_mask(); sol = []
    while pres:
        p = L.free_pieces(pres)[0]
        sol.append({'piece': p, 'dir': L.exit_dirs(pres, p)[0]})
        pres &= ~(1 << p)
    d['solution'] = json.dumps(sol)
    d['lv'] = i + 1
    d['role'] = 'normal'
    d['hard'] = False
    d['tutorial'] = 0
    d['intro'] = None
    d['bintro'] = None
    d['lesson'] = None
    d['note'] = f'Model v3 uretimi, taban {base}, hedef ilk deneme %40, bot tahmini %{x["win300"] * 100:.0f}'
    levels.append(d)
import os
os.makedirs('docs/denemeler', exist_ok=True)
json.dump({'format': fmt, 'levels': levels}, open('docs/denemeler/gen1.json', 'w'), ensure_ascii=False)
print(len(levels), 'bolum yazildi', [l['id'] for l in levels])
