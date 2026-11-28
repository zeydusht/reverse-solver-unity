"""Elestirmen (psikoloji ajani) kurallarinin cevrimdisi surumu + her bolum icin otomatik hikaye karti.

Kurallar: docs/BOLUM_TASARIM_KITABI.md §C (K1-K7) ve Tools/ajan/ELESTIRMEN.md (R03-R09, R14, R17, R20);
esikler Tools/ajan/tip_varsayilan.json. Resmi olcer Unity'deki HikayeEgrisi + dongu.py'dir; bu dosya onun vekili.

Olcum iki parca:
 1) Cozum yolu boyunca secenekler: her adimda cikarilabilir parcalar ve bunlardan hangilerinin kazanmayi acik
    biraktigi (bombaya oncelik veren oyuncuyla 6 deneme). Oyunumuzda yanlis hamle yalniz bombadan dogar
    (kitap D2.1): bomba yokken her cikarilabilir parca "secenek"tir, deneme gerekmez.
 2) Oyuncu botlari (v3, bolumun kendi slotu, 200 oyun): kazananlarin kalan suresi (K6), kaybedenlerin kalan
    parcasi (K7), sureden kayip (R20) ve rastgele oyuncunun kazanma orani (beceri payi).
Kullanim: python elestirmen_lite.py   -> out/gen2/elestirmen.csv, docs/denemeler/gen2_kartlar.md
"""
import json, math
import numpy as np
import pandas as pd
from rsmodel.engine import Level, Session
from rsmodel.sim import Bot, play
from rsmodel.egri import kazanma_sirasi, adimlar, kosular

TIP = {'breather': 'nefes', 'normal': 'normal', 'combo': 'normal', 'hard': 'zor', 'veryhard': 'super-zor',
       'guide': 'tanitim', 'learn': 'tanitim', 'lesson': 'tanitim'}
ESIK = json.load(open('../ajan/tip_varsayilan.json'))['tipler']
W = np.array(json.load(open('out/policy_aug_final.json'))['w'])
TP = json.load(open('out/time_params.json'))


def bolge(L, p):
    x, y = L.pieces[p][0]
    fx, fy = x / max(1, L.w - 1), y / max(1, L.h - 1)
    if 0.3 <= fx <= 0.7 and 0.3 <= fy <= 0.7:
        return 'orta'
    v = 'üst' if fy < 0.34 else ('alt' if fy > 0.66 else '')
    h = 'sol' if fx < 0.34 else ('sağ' if fx > 0.66 else '')
    return (v + ' ' + h).strip() or 'orta'


def olc(d, slot=None, n_games=200, seed=5):
    L = Level(d)
    slot = slot or d['lv']
    yol, kural = kazanma_sirasi(L, seed=slot)
    st = adimlar(L, yol, seed=slot)
    n = len(st)
    ch = [x['ok'] for x in st]
    tz = [x['rem'] - x['ok'] for x in st]
    k = max(1, math.ceil(n * 0.30))
    runs = kosular(ch[:n - k])                                  # dugum cigdan once; sondaki zorunlu sira sayilmaz
    runs_tum = kosular(ch)
    key = max(range(n - 1), key=lambda i: ch[i + 1] - ch[i]) if n > 1 else 0
    tail = st[-k:]
    cig_goreli = float(np.mean([x['ok'] / max(1, x['kalan']) for x in tail]))
    cikis = {x['move']: i + 1 for i, x in enumerate(st)}
    ilk_b = st[0]['bombs'] if n else {}
    bomba_D = any(b in cikis and 0 <= f - cikis[b] <= 2 for b, f in ilk_b.items()) if ilk_b else None
    tehdit = next((i + 1 for i, x in enumerate(st) if x['bombs'] and min(x['bombs'].values()) <= 2), None)
    pay = min((f - cikis[b] for b, f in ilk_b.items() if b in cikis), default=None)
    # botlar
    rng = np.random.default_rng(seed)
    games = [play(L, Bot(W, TP, beta=math.exp(0.1 * rng.standard_normal()), speed=0.23 * rng.standard_normal(), rng=rng),
                  record=False, slot=slot) for _ in range(n_games)]
    rng2 = np.random.default_rng(seed + 1)
    W0 = np.zeros_like(W)
    rnd = [play(L, Bot(W0, TP, beta=1.0, speed=0.0, rng=rng2), record=False, slot=slot) for _ in range(100)]
    wins = [g for g in games if g['outcome'] == 'win']
    loss = [g for g in games if g['outcome'] != 'win']
    return dict(
        id=d['id'], lv=d['lv'], rol=d.get('role'), tip=TIP.get(d.get('role'), 'normal'), parca=L.n, timer=L.timer,
        bomba=len(L.bombs), kilit=len(L.nails), duvar=sum(len(v) for v in L.sealed.values()),
        adim_sayisi=n, ilk3_min_secenek=min(ch[:3]) if n else 0,
        ilk_hamle_tuzak_orani=round(tz[0] / st[0]['rem'], 3) if n and st[0]['rem'] else 0.0,
        bogaz_sayisi=sum(r >= 2 for r in runs), en_uzun_bogaz=max(runs, default=0),
        bogaz_sayisi_tum=sum(r >= 2 for r in runs_tum), en_uzun_bogaz_tum=max(runs_tum, default=0),
        bogaz_bas=next((i + 1 for i in range(n - k) if ch[i] == 1 and (i + 1 < n - k and ch[i + 1] == 1)), None),
        anahtar_adim=round(100 * key / n) if n else None, sicrama_kat=round(ch[key + 1] / max(1, ch[key]), 2) if n > 1 else None,
        cig_goreli=round(cig_goreli, 3), cig_mutlak=round(float(np.mean([x['ok'] for x in tail])), 2),
        tuzak_adim=sum(t > 0 for t in tz), bomba_D=bomba_D, tehdit_adimi=tehdit, bomba_min_pay=pay,
        fitil_min=min(L.bombs.values()) if L.bombs else None,
        bomba_yer=', '.join(f"{bolge(L, b)} ({f})" for b, f in sorted(L.bombs.items(), key=lambda t: t[1])),
        kilit_yer=', '.join(f"{bolge(L, p)} ({c})" for p, c in L.nails.items()),
        kazanma=round(len(wins) / n_games, 3),
        bomba_kaybi=round(sum(g['outcome'] == 'bomb' for g in games) / n_games, 3),
        sure_kaybi=round(sum(g['outcome'] == 'time' for g in games) / n_games, 3),
        kalan_sure_medyan=round(float(np.median([g['left_frac'] for g in wins])), 3) if wins else None,
        kayip_kalan_parca_medyan=round(float(np.median([(g['n'] - g['moves']) / g['n'] for g in loss])), 3) if loss else None,
        rastgele_kazanma=round(sum(g['outcome'] == 'win' for g in rnd) / len(rnd), 3),
        kural_cozum=kural, egri=';'.join(str(c) for c in ch))


def denetle(m):
    t = ESIK[m['tip']]
    r = []
    def k(kural, ok, olcu, hedef, uyari=False):
        r.append((kural, 'UYARI' if uyari else ('GEÇTİ' if ok else 'KALDI'), olcu, hedef))
    k('R03 açılış (K4)', m['ilk3_min_secenek'] >= t['ilk3_min_secenek'], m['ilk3_min_secenek'], f">={t['ilk3_min_secenek']}")
    lo, hi = t['en_uzun_bogaz_min'], min(t['en_uzun_bogaz_max'], 10)
    k('R04 boğaz uzunluğu (K3)', lo <= m['en_uzun_bogaz'] <= hi, m['en_uzun_bogaz'], f'{lo}-{hi}')
    k('R05 boğaz sayısı (K2)', m['bogaz_sayisi'] >= t['bogaz_sayisi_min'], m['bogaz_sayisi'], f">={t['bogaz_sayisi_min']}")
    if t['cig_orani_min'] is not None:
        k('R06 göreli çığ (K2)', m['cig_goreli'] >= t['cig_orani_min'], m['cig_goreli'], f">={t['cig_orani_min']}")
    k('R07 ilk hamle tuzağı (K4)', m['ilk_hamle_tuzak_orani'] <= 0.30, m['ilk_hamle_tuzak_orani'], '<=0.30')
    if m['bomba']:
        k('R09 fitil < adım', m['fitil_min'] is not None and max(Level_fuses(m)) < m['adim_sayisi'], max(Level_fuses(m)), f"<{m['adim_sayisi']}")
    lo, hi = t['kalan_sure_orani']
    zorlu = m['tip'] in ('zor', 'super-zor')
    # R14 danisma: botlarin sure modeli kazanma oranina kalibre, kalan sureye degil (ELESTIRMEN.md: kalibre olmayan
    # model UYARI). Korunan 1-40'ta da normal bolumlerin %40'i bu esigi tutmuyor (medyan kalan sure %52).
    k('R14 kalan süre (K6)', m['kalan_sure_medyan'] is not None and lo <= m['kalan_sure_medyan'] <= hi,
      m['kalan_sure_medyan'], f'{lo}-{hi}', uyari=True)
    if zorlu:
        v = m['kayip_kalan_parca_medyan']
        k('R17 az kala kayıp (K7)', v is not None and v <= 0.20, v, '<=0.20')
    lim = 0.05 if m['tip'] in ('tanitim', 'nefes') else 0.15
    k('R20 süreden kayıp', m['sure_kaybi'] <= lim, m['sure_kaybi'], f'<={lim}', uyari=m['lv'] > 10)
    k('K1 tek anahtar', m['anahtar_adim'] is not None and 30 <= m['anahtar_adim'] <= 70 and (m['sicrama_kat'] or 0) >= 2,
      f"%{m['anahtar_adim']} ×{m['sicrama_kat']}", '%30-70, ×2', uyari=True)
    return r


FUSES = {}


def Level_fuses(m):
    return FUSES[m['id']]


def karar(r):
    return 'RED' if any(x[1] == 'KALDI' for x in r) else 'GEÇTİ'


SALON_OYUNCAK = ['kilitli parçalar', 'kapalı kenarlar (duvar)', 'birden çok bombanın yarışı', 'süre baskısı',
                 'bomba ve kilit birlikte', 'hepsi birden (final)']
ROL_TR = {'combo': 'kombo', 'normal': 'normal', 'hard': 'zor', 'veryhard': 'çok zor', 'breather': 'nefes'}


def kart(m, r, row):
    g = (m['lv'] - 41) // 10
    adim = m['adim_sayisi']
    fikir = []
    if m['bomba']:
        fikir.append(f"{m['bomba']} bomba: {m['bomba_yer']}")
    if m['kilit']:
        fikir.append(f"{m['kilit']} kilit: {m['kilit_yer']}")
    if m['duvar']:
        fikir.append(f"{m['duvar']} kapalı kenar")
    if not fikir:
        fikir.append('engelsiz, akış bölümü')
    t = ESIK[m['tip']]['kalan_sure_orani']
    sur = (f"botların medyan kalan süresi %{m['kalan_sure_medyan'] * 100:.0f}" if m['kalan_sure_medyan'] is not None else 'kazanan yok')
    tehdit = f"bomba tehdidi {m['tehdit_adimi']}. adımda (fitil ≤ 2)" if m['tehdit_adimi'] else 'bomba tehdidi yok'
    bogaz = (f"en uzun boğaz {m['en_uzun_bogaz']} adım ({m['bogaz_bas']}. adımda başlıyor), {m['bogaz_sayisi']} boğaz"
             if m['bogaz_sayisi'] else f"boğaz yok (en uzun tek seçenek {m['en_uzun_bogaz']})")
    kaybi = []
    if m['bomba_kaybi']:
        kaybi.append(f"bombadan %{m['bomba_kaybi'] * 100:.0f}")
    if m['sure_kaybi']:
        kaybi.append(f"süreden %{m['sure_kaybi'] * 100:.0f}")
    az = (f"; kaybedenlerin yarısı %{m['kayip_kalan_parca_medyan'] * 100:.0f} parça kala kaybediyor"
          if m['kayip_kalan_parca_medyan'] is not None else '')
    kal = [x for x in r if x[1] == 'KALDI']
    return '\n'.join([
        f"### {m['lv']} · {ROL_TR.get(m['rol'], m['rol'])} · {'; '.join(fikir)}",
        f"- **SÜRE:** {m['timer']} sn · hedef bitiş payı %{t[0] * 100:.0f}–{t[1] * 100:.0f} · {sur}",
        f"- **ANAHTAR:** {m['anahtar_adim']}. yüzdede seçenek ×{m['sicrama_kat']} (adım {adim} içinde)",
        f"- **PERDE 1, açılış:** ilk 3 adımda en az {m['ilk3_min_secenek']} seçenek; ilk hamlede tuzak %{m['ilk_hamle_tuzak_orani'] * 100:.0f}",
        f"- **PERDE 2, düğüm:** {bogaz}; {tehdit}",
        f"- **FİNAL, çığ:** son %30'da seçenek / kalan parça {m['cig_goreli']:.2f} (ortalama {m['cig_mutlak']} seçenek)",
        f"- **SALONUN OYUNCAĞI:** {SALON_OYUNCAK[g] if 0 <= g < 6 else '-'}",
        f"- **BEKLENEN OYUNCU:** ilk denemede %{row['tahmin'] * 100:.0f} kazanır (aralık %{row['alt80'] * 100:.0f}–{row['ust80'] * 100:.0f}); "
        f"botlarda kayıp: {', '.join(kaybi) or 'yok'}{az}; rastgele oynayan %{m['rastgele_kazanma'] * 100:.0f} kazanır",
        f"- **ELEŞTİRMEN:** {karar(r)}" + (f" ({'; '.join(f'{x[0]}: {x[2]}, hedef {x[3]}' for x in kal)})" if kal else ''),
        f"- Seçenek eğrisi: `{m['egri']}`",
        ''])


def olc_set(set_ad):
    sl = json.load(open('../../Assets/_Game/Levels/sl100.json'))['levels']
    if set_ad == 'gen2':
        levels = json.load(open('docs/denemeler/gen2.json'))['levels']
    else:
        levels = [d for d in sl if (d['lv'] >= 41) == (set_ad == 'eski')]
    rows = []
    for d in levels:
        FUSES[d['id']] = list(d['bombs'].values()) or [0]
        m = olc(d)
        r = denetle(m)
        m['set'] = set_ad
        m['karar'] = karar(r)
        m['kalan'] = '; '.join(x[0] for x in r if x[1] == 'KALDI')
        m['kurallar'] = json.dumps(r, ensure_ascii=False, default=str)
        for x in r:
            m[x[0].split()[0]] = x[1]
        rows.append(m)
    pd.DataFrame(rows).to_csv(f'out/gen2/elestirmen_{set_ad}.csv', index=False)
    print(set_ad, 'bitti', len(rows), flush=True)


def main():
    import os
    T = pd.read_csv('out/gen2/gen2_tablo.csv'); T = T[T.aday == 'ana'].set_index('slot')
    E = pd.concat([pd.read_csv(f'out/gen2/elestirmen_{s}.csv') for s in ('1-40', 'eski', 'gen2')], ignore_index=True)
    for d in json.load(open('../../Assets/_Game/Levels/sl100.json'))['levels'] + json.load(open('docs/denemeler/gen2.json'))['levels']:
        FUSES[d['id']] = list(d['bombs'].values()) or [0]
    kar, kal, kur = [], [], []
    for _, m in E.iterrows():                                   # kararlar guncel kurallarla yeniden (olcumler degismez)
        m = {k: (None if (not isinstance(v, str) and pd.isna(v)) else v) for k, v in m.to_dict().items()}
        r = denetle(m)
        kar.append(karar(r)); kal.append('; '.join(x[0] for x in r if x[1] == 'KALDI'))
        kur.append(json.dumps(r, ensure_ascii=False, default=str))
        for x in r:
            E.loc[_, x[0].split()[0]] = x[1]
    E['karar'], E['kalan'], E['kurallar'] = kar, kal, kur
    E.to_csv('out/gen2/elestirmen.csv', index=False)
    kartlar = []
    for _, m in E[E.set == 'gen2'].sort_values('lv').iterrows():
        m = m.to_dict()
        for k in ('kalan_sure_medyan', 'kayip_kalan_parca_medyan', 'tehdit_adimi', 'bogaz_bas', 'anahtar_adim', 'sicrama_kat'):
            if pd.isna(m.get(k)):
                m[k] = None
        for k in ('bomba_yer', 'kilit_yer'):
            if not isinstance(m.get(k), str):
                m[k] = ''
        r = [tuple(x) for x in json.loads(m['kurallar'])]
        kartlar.append(kart(m, r, T.loc[m['lv']]))
    with open('docs/denemeler/gen2_kartlar.md', 'w') as f:
        f.write('# gen2 hikâye kartları (41–100)\n\n'
                'Her bölümün kartı, kitaptaki şablonla (BOLUM_TASARIM_KITABI §0) **ölçümden** yazıldı: '
                'seçenek eğrisi çözüm yolu boyunca, oyuncu bilgisi model v3 botlarından. Eleştirmen kuralları ELESTIRMEN.md, '
                'eşikler tip_varsayilan.json. Resmi ölçer (Unity HikayeEgrisi) PM_120 ile çalıştırılacak; bu kartlar onun vekili.\n\n')
        for g in range(6):
            f.write(f"## {41 + 10 * g}–{50 + 10 * g}\n\n")
            f.write('\n'.join(kartlar[10 * g:10 * g + 10]) + '\n')
    for s in ('1-40', 'eski', 'gen2'):
        e = E[E.set == s]
        print(s, 'GEÇTİ', int((e.karar == 'GEÇTİ').sum()), '/', len(e), '|',
              {c: int((e[c] == 'KALDI').sum()) for c in ('R03', 'R04', 'R05', 'R06', 'R07', 'R09', 'R17') if c in e})
    return E


if __name__ == '__main__':
    import sys
    if len(sys.argv) > 1:
        for s in sys.argv[1:]:
            olc_set(s)
    else:
        main()
