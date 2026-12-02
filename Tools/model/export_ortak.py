"""Claude'un 5 bolumunu teslim bicimine cevir: docs/ortak/claude_5.json + claude_rapor.md
Ayni hakemle (kit/RS_ortak_calisma/model/hakem.py) olculur; hakem ciktisi rapora degistirilmeden konur."""
import copy, json, os, subprocess, hashlib
from rsmodel.engine import Level, Session
from rsmodel.usta import usta_plan, en_kisa_kazi
from rsmodel.gen3 import secenek_yolu
from elestirmen_lite import bolge

SL = json.load(open('../../Assets/_Game/Levels/sl100.json'))
ROL_TR = {'combo': 'kombo', 'normal': 'normal', 'hard': 'zor', 'veryhard': 'çok zor', 'breather': 'nefes'}
KIT = os.environ.get('RS_HAKEM', '/home/claude/kit/RS_ortak_calisma/model')
os.makedirs('../../docs/model/ortak', exist_ok=True)

levels, kartlar, cikmayan = [], [], []
for s in (49, 51, 52, 54, 59):
    f = f'out/ortak/slot{s:03d}.json'
    if not os.path.exists(f):
        cikmayan.append((s, 'üretilmedi')); continue
    r = json.load(open(f))
    tum = list(r['adaylar'])
    fb = f'out/ortak/slot{s:03d}_b.json'
    if os.path.exists(fb):                                      # ikinci tur adaylari da yarisir
        tum += json.load(open(fb))['adaylar']
    import glob
    for fc in sorted(glob.glob(f'out/ortak/slot{s:03d}_c*.json')):  # hedefli tirmanma (49)
        tum += json.load(open(fc))['adaylar']
    from rsmodel.hedef import bant
    alt, ust, _, _ = bant(r['role'], s)
    uygun = sorted([a for a in tum if not a['ihlal']], key=lambda a: abs(a['p'] - (alt + ust) / 2))
    a = uygun[0] if uygun else (r['adaylar'][0] if r['adaylar'] else None)
    if a is None:
        cikmayan.append((s, 'aday yok')); continue
    if not uygun:
        cikmayan.append((s, ', '.join(a['ihlal'])))
    d = copy.deepcopy(a['raw']); d.pop('base_id', None)
    d.update(id=f'CLA{s:03d}', version=1, lv=s, role=r['role'], hard=r['role'] in ('hard', 'veryhard'),
             tutorial=0, intro=None, bintro=None, lesson=None)
    L = Level(d); u = usta_plan(L); y = secenek_yolu(L, u['sira'] or [])
    d['solution'] = [{'piece': int(p), 'dir': dd} for p, dd in y['yol']]
    b_txt = '; '.join(f"{bolge(L, b)} bomba fitil {L.bombs[b]} (kazı {en_kisa_kazi(L, b, L.full_mask(), 40000, L.nails)[1]})" for b in u['sira'])
    d['note'] = (f"Claude gen3: usta payı {u['G']}; {b_txt}; kilit {len(L.nails)}, duvar {sum(len(v) for v in L.sealed.values())}, "
                 f"{L.timer} sn")
    levels.append(d)
    satir = [f"### {s} · {ROL_TR[r['role']]} · {'kapılardan geçti' if uygun else 'GEÇEMEDİ: ' + ', '.join(a['ihlal'])}"]
    satir.append(f"- **Usta payı:** {u['G']}" + ('' if u['G'] is None else f" — en doğru oyunda {u['G']} hamle boşa gidebilir, {u['G'] + 1}. hatada bomba patlar"))
    for b in u['sira']:
        satir.append(f"- **Bomba** {bolge(L, b)}, fitil {L.bombs[b]}: en az {en_kisa_kazi(L, b, L.full_mask(), 40000, L.nails)[1]} çıkışla kurtarılır; "
                     f"usta {u['T'][b]}. hamlede çıkarır ({100 * u['T'][b] / L.n:.0f}. yüzde)")
    ab = a.get('ablasyon') or {'kilit': {}, 'duvar': {}}
    for q, c in L.nails.items():
        e = ab['kilit'].get(str(q), {})
        satir.append(f"- **Kilit** {bolge(L, q)}, sayaç {c}: kaldırılsa usta payı {e.get('G0')} → {e.get('G1')}, dar an {e.get('dar0')} → {e.get('dar1')}")
    for k, e in ab['duvar'].items():
        satir.append(f"- **Duvar** {k}: kaldırılsa usta payı {e.get('G0')} → {e.get('G1')}, dar an {e.get('dar0')} → {e.get('dar1')}")
    satir.append(f"- **Süre:** {L.timer} sn ({L.timer / L.n:.2f} sn/parça); ortalama oyuncu ilk denemede %{a['p'] * 100:.0f}, usta (10 hamlede 1 hata) %{a['usta_kz'] * 100:.0f}")
    kartlar.append('\n'.join(satir) + '\n')

json.dump({'format': SL['format'], 'levels': levels}, open('../../docs/model/ortak/claude_5.json', 'w'), ensure_ascii=False)
hk = subprocess.run(['python3', 'hakem.py', os.path.abspath('../../docs/model/ortak/claude_5.json')], cwd=KIT, capture_output=True, text=True, timeout=3000).stdout
ozet = hashlib.sha256(open('../../docs/model/ortak/claude_5.json', 'rb').read()).hexdigest()[:16]
with open('../../docs/model/ortak/claude_rapor.md', 'w') as f:
    f.write('# Claude: 5 bölüm (ortak çalışma, kör test)\n\n')
    f.write(f'Dosya `claude_5.json`, SHA-256 ilk 16 hane `{ozet}`. ChatGPT\'nin bölümleri görülmeden üretildi ve teslim edildi.\n\n')
    f.write('## Yöntem\n'
            '- gen3 üreticisi: evrim, slot başına 10–12 aday × 10 nesil.\n'
            '- Ceza: kapı ihlalleri ağır cezalı (ana kapılar iki kat).\n'
            '- Ödül: ortalama oyuncu bandı, zorda usta zorlanır, normalde bomba anı ortada.\n'
            '- Tasarımcı hamleleri: bombayı istenen derinliğe koyup fitili paya göre ayarlamak, kilidi kazı yoluna koymak, duvarı ustanın çıkışına koymak. Yeni: duvarla bomba kazısını derinleştirmek.\n'
            '- Onarım: işe yaramayan engel sökülür.\n'
            '- Kazananın laneti: ortalama oyuncu tahmini seçim ve rapor için ayrı tohumlu 400\'er oyun.\n'
            '- 49\'a, önceki denemede "az kala kayıp" kuralını tutturan duvarla derinleştirilmiş tasarım tohum olarak verildi.\n\n')
    f.write('## Bölüm kartları\n\n' + '\n'.join(kartlar))
    if cikmayan:
        f.write('\n## Kapılardan geçemeyenler\n' + '\n'.join(f'- {s}: {n}' for s, n in cikmayan) + '\n')
    f.write('\n## Hakem çıktısı (değiştirilmeden)\n```\n' + hk + '```\n')
print(hk); print('cikmayan', cikmayan, 'sha', ozet)
