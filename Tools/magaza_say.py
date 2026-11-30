"""PM_121: counts the App Store fields in docs/MAGAZA.md (each "### <alan> (<sınır>)" heading with a ```text block) and
writes the table at the end of the file. Fails if a field is over its limit, a keyword list repeats the app's name, or
a keyword field has spaces after commas. Run: python Tools/magaza_say.py"""
import re, sys
from pathlib import Path

P = Path(__file__).resolve().parents[1] / 'docs/MAGAZA.md'
MARK = '## Karakter sayımı'
text = P.read_text(encoding='utf-8')
body = text.split(MARK)[0].rstrip() + '\n'
rows, bad = [], []
for name, limit, value in re.findall(r'^### (\S+) \((\d+)\)\n```text\n(.*?)\n```', body, re.S | re.M):
    n, limit = len(value), int(limit)
    note = ''
    if n > limit: bad.append(f'{name} {n}/{limit}'); note = 'SINIRI AŞIYOR'
    if name.endswith('.anahtar'):
        words = value.split(',')
        if any(w != w.strip() for w in words): bad.append(f'{name}: virgülden sonra boşluk'); note = 'boşluk'
        if any(w.strip().lower() in ('reverse', 'solver', 'reverse solver') for w in words): bad.append(f'{name}: ad tekrarı')
        if len(set(words)) != len(words): bad.append(f'{name}: tekrar eden kelime')
    rows.append(f'| `{name}` | {n} | {limit} | {note or "tamam"} |')
table = [MARK, '', '`python Tools/magaza_say.py` yazdı. Sayı Python karakter sayısı (Apple da karakter sayar; Türkçe harfler ve "•" birer karakter).', '',
         '| alan | karakter | sınır | durum |', '|---|---|---|---|'] + rows
P.write_text(body + '\n' + '\n'.join(table) + '\n', encoding='utf-8', newline='\n')
print(f'[magaza] {len(rows)} alan, sorun {len(bad)}' + ('' if not bad else ': ' + '; '.join(bad)))
sys.exit(1 if bad else 0)
