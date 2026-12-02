"""Kor test: Claude ve rakip modellerin 5'er bolumunu ayni hakemle olc, karistir, yazari gizle.
Cikti: docs/ortak/kor.json (oyuna), docs/ortak/ANAHTAR.json (kim hangisi; Zeyd notlarini verene kadar acilmaz),
       docs/ortak/hakem_karsilastirma.md (aciklamadan sonra gosterilecek).
Kullanim: python kor_test.py ChatGPT=yol/chatgpt_5.json Codex=yol/codex_5.json
          (Claude her zaman dahil: docs/ortak/claude_5.json)
"""
import copy, json, os, secrets, shutil, subprocess, sys
from rsmodel.engine import Level, Session

KIT = os.environ.get('RS_HAKEM', '/home/claude/kit/RS_ortak_calisma/model')
SL = json.load(open('../../Assets/_Game/Levels/sl100.json'))
SLOTLAR = (49, 51, 52, 54, 59)
ORTAK = '../../docs/model/ortak'


def yukle(p):
    D = json.load(open(p))
    return {int(d['lv']): d for d in (D['levels'] if isinstance(D, dict) else D)}


def hakem(p, ad):
    """Ayni hakem, ayni tohumlar, 400 oyun. Hazir rapor varsa (ORTAK/hakem_<ad>.json) onu kullanir."""
    hazir = f'{ORTAK}/hakem_{ad}.json'
    if not os.path.exists(hazir):
        if os.path.exists(f'{KIT}/hakem_rapor.json'):
            os.remove(f'{KIT}/hakem_rapor.json')                     # eski rapor yanlislikla kopyalanmasin
        sonuc = subprocess.run(['python3', 'hakem.py', os.path.abspath(p)], cwd=KIT, capture_output=True, text=True, timeout=6000)
        if sonuc.returncode != 0:
            sys.exit(f'hakem {ad} icin calismadi:\n{sonuc.stderr[-2000:]}')
        shutil.copy(f'{KIT}/hakem_rapor.json', hazir)
    R = json.load(open(hazir))
    beklenen = {d.get('id') for d in yukle(p).values()}
    if {r['id'] for r in R} != beklenen:
        sys.exit(f'hakem raporu {ad} dosyasiyla eslesmiyor: {hazir}')
    return {int(r['lv']): r for r in R}


if __name__ == '__main__':
    setler = [('Claude', f'{ORTAK}/claude_5.json')] + [tuple(a.split('=', 1)) for a in sys.argv[1:]]
    B = {ad: yukle(p) for ad, p in setler}
    H = {ad: hakem(p, ad) for ad, p in setler}
    kor, anahtar = [], {}
    for s in SLOTLAR:
        grup = [(ad, B[ad].get(s)) for ad, _ in setler]
        for i in range(len(grup) - 1, 0, -1):                        # gizli, tekrar uretilemeyen sira
            j = secrets.randbelow(i + 1)
            grup[i], grup[j] = grup[j], grup[i]
        for harf, (yazar, d) in zip('ABCDE', grup):
            if d is None:
                continue
            k = copy.deepcopy(d)
            for alan in ('note', '_gorev'):
                k.pop(alan, None)
            k['id'] = f'K{s:03d}{harf}'
            k['version'] = 1
            k['lv'] = s
            ss = Session(Level(k))
            for m in k.get('solution') or []:
                if not ss.try_exit(int(m['piece']), m['dir']):
                    break
            anahtar[k['id']] = dict(yazar=yazar, orijinal_id=d.get('id'), solution_kazaniyor=ss.outcome == 'win')
            kor.append(k)
    kor.sort(key=lambda k: (k['id'][-1], k['lv']))                   # tur tur: once tum A'lar, sonra B'ler; ayni tahta arka arkaya gelmesin
    json.dump({'format': SL['format'], 'levels': kor}, open(f'{ORTAK}/kor.json', 'w'), ensure_ascii=False)
    json.dump(anahtar, open(f'{ORTAK}/ANAHTAR.json', 'w'), ensure_ascii=False, indent=1)
    with open(f'{ORTAK}/hakem_karsilastirma.md', 'w') as f:
        f.write('# Hakem karşılaştırması (Zeyd notlarını verince açılır)\n\n'
                '| Slot | Model | Karar | Usta payı | Ortalama oyuncu (hedef) | Usta kazanır | sn/parça | İhlaller | Notlar |\n'
                '|---|---|---|---|---|---|---|---|---|\n')
        for s in SLOTLAR:
            for ad, _ in setler:
                r = H[ad].get(s)
                if r:
                    hd = r.get('hedef') or ['?', '?']
                    f.write(f"| {s} | {ad} | {r.get('karar')} | {r.get('G')} | {r.get('ortalama_oyuncu')} ({hd[0]}–{hd[1]}) | "
                            f"{r.get('usta_kazanir')} | {r.get('sn_parca')} | {', '.join(r.get('ihlal') or []) or '-'} | "
                            f"{'; '.join(r.get('notlar') or []) or '-'} |\n")
    print(len(kor), 'bolum; anahtar yazildi (acma)')
