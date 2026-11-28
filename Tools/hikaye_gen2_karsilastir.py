"""PM_120 §4: Unity's official story measure on gen2 (docs/analiz/hikaye_egrisi_gen2.csv, from
`python Tools/hikaye_egrisi.py --set gen2`) against the PM's Python stand-in (Tools/model/out/gen2/elestirmen.csv).
Writes docs/analiz/HIKAYE_GEN2_KARSILASTIRMA.md: the levels where a measure differs by more than 1."""
import csv
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
# (Unity column, Python column, label)
PAIRS = [('ilk3_min_secenek', 'ilk3_min_secenek', 'ilk 3 adımda en az seçenek'),
         ('en_uzun_bogaz', 'en_uzun_bogaz', 'en uzun boğaz'),
         ('bogaz_sayisi', 'bogaz_sayisi', 'boğaz sayısı'),
         ('cig_orani', 'cig_mutlak', 'çığ (son %30 ort. seçenek)')]


def read(path):
    with path.open(encoding='utf-8-sig', newline='') as f:
        return {r['id']: r for r in csv.DictReader(f)}


def num(x):
    try:
        return float(x)
    except (TypeError, ValueError):
        return None


def main():
    unity = read(ROOT / 'docs/analiz/hikaye_egrisi_gen2.csv')
    py = read(ROOT / 'Tools/model/out/gen2/elestirmen.csv')
    ids = [i for i in unity if i in py]
    rows, per = [], {p[2]: 0 for p in PAIRS}
    for i in ids:
        u, p = unity[i], py[i]
        for uc, pc, label in PAIRS:
            a, b = num(u[uc]), num(p[pc])
            if a is None or b is None or abs(a - b) > 1:
                rows.append((i, u['bolum'], label, u[uc], p[pc], '' if a is None or b is None else f'{a - b:+.2f}'))
                per[label] += 1
    # the stand-in's file also holds other sets (SL…, S…, Z…); only gen2's ids are compared
    missing = [i for i in unity if i not in py] + [i for i in py if i.startswith('G2S') and i not in unity]
    levels_hit = len({r[0] for r in rows})
    out = ['# gen2 hikâye ölçümü: Unity (resmi) ile Python vekili', '',
           'Kaynak: `docs/analiz/hikaye_egrisi_gen2.csv` (Unity, `python Tools/hikaye_egrisi.py --set gen2`) ve '
           '`Tools/model/out/gen2/elestirmen.csv` (PM\'in Python vekili). Üretim: `python Tools/hikaye_gen2_karsilastir.py`.', '',
           f'Karşılaştırılan bölüm: {len(ids)}. Farkı 1\'den büyük ölçüm: {len(rows)} ({levels_hit} bölümde).', '',
           '| ölçüm (Unity ↔ vekil) | farkı > 1 olan bölüm |', '|---|---|']
    out += [f'| {label} (`{uc}` ↔ `{pc}`) | {per[label]} |' for uc, pc, label in PAIRS]
    if missing:
        out += ['', 'Yalnız bir tarafta olan gen2 kimlikleri: ' + ', '.join(missing)]
    # the stand-in also has the boğaz over the whole curve (_tum); Unity's definition counts every run
    alt = []
    for uc, pc in (('en_uzun_bogaz', 'en_uzun_bogaz_tum'), ('bogaz_sayisi', 'bogaz_sayisi_tum')):
        if all(pc in py[i] for i in ids):
            d = [float(unity[i][uc]) - float(py[i][pc]) for i in ids]
            alt.append(f'| `{uc}` ↔ `{pc}` | {sum(d) / len(d):+.2f} | {sum(abs(x) > 1 for x in d)} |')
    if alt:
        same = sum(unity[i]['adim_sayisi'] == py[i]['adim_sayisi'] for i in ids)
        out += ['', '## Not: tanım farkı', '',
                f'Adım sayısı {same}/{len(ids)} bölümde aynı. Boğaz farklarının çoğu tanımdan geliyor: Unity boğazı '
                'eğrinin tamamında sayar (en uzun boğaz tek adımlık blokları da içerir), vekilin `en_uzun_bogaz` / '
                '`bogaz_sayisi` sütunları daha dar bir bölgeye bakıyor (çoğunda 0). Vekilin kendi `_tum` '
                'sütunlarıyla ortalama fark sıfıra yakın, bölüm bölüm yine fark var:', '',
                '| Unity ↔ vekil | ortalama fark | farkı > 1 olan bölüm |', '|---|---|---|'] + alt
    out += ['', '## Farkı 1\'den büyük olanlar', '']
    if rows:
        out += ['| bölüm | lv | ölçüm | Unity | Python | fark |', '|---|---|---|---|---|---|']
        out += [f'| {r[0]} | {r[1]} | {r[2]} | {r[3]} | {r[4]} | {r[5]} |' for r in rows]
    else:
        out.append('Yok.')
    dst = ROOT / 'docs/analiz/HIKAYE_GEN2_KARSILASTIRMA.md'
    dst.write_text('\n'.join(out) + '\n', encoding='utf-8')
    print(f'[karsilastir] {len(ids)} bölüm, farkı > 1: {len(rows)} ' + ' '.join(f'{uc}={per[l]}' for uc, _, l in PAIRS))


if __name__ == '__main__':
    sys.exit(main())
