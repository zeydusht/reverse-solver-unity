"""PM_130: put the lesson boards LessonSlots130 made into sl100.json (one level a line), by slot (lv).
The old level's booster table, unlock and booster intro stay (the clock's intro says what the clock does now).
    python Tools/pm130_ders_tahtalari.py <generated lines> [sl100.json]"""
import json, sys

gen_path = sys.argv[1]
set_path = sys.argv[2] if len(sys.argv) > 2 else 'Assets/_Game/Levels/sl100.json'
new = {}
for line in open(gen_path, encoding='utf-8'):
    line = line.strip()
    if line:
        lv = json.loads(line)
        new[lv['lv']] = lv
lines = open(set_path, encoding='utf-8').read().split('\n')
done = []
for i, line in enumerate(lines):
    s = line.strip()
    if not s.startswith('{"id"'):
        continue
    comma = s.endswith(',')
    old = json.loads(s[:-1] if comma else s)
    if old.get('lv') not in new:
        continue
    lv = new[old['lv']]
    for key in ('boosters', 'unlock', 'bintro', 'image'):
        lv[key] = old.get(key)
    if lv['bintro'] and lv['bintro'].get('id') == 'clock':
        lv['bintro']['body'] = 'Saat geri sayımı 10 saniye durdurur.'
    lines[i] = json.dumps(lv, ensure_ascii=False, separators=(',', ':')) + (',' if comma else '')
    done.append(f"{old['lv']}: {old['id']} -> {lv['id']}")
open(set_path, 'w', encoding='utf-8', newline='\n').write('\n'.join(lines))
print('\n'.join(done))
json.load(open(set_path, encoding='utf-8'))
print('ok', len(done))
