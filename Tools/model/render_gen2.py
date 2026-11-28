"""gen2 resimleri: her salon icin 10 bolumluk tahta resmi + eski / yeni tahmin grafigi.
docs/denemeler/gen2_salon{1-6}.png, docs/denemeler/gen2_tahmin.png
"""
import json
import matplotlib
matplotlib.use('Agg')
import matplotlib.pyplot as plt
from matplotlib.patches import Rectangle
import pandas as pd
from render import draw

T = pd.read_csv('out/gen2/gen2_tablo.csv')
A = T[T.aday == 'ana'].set_index('slot')
G = {d['lv']: d for d in json.load(open('docs/denemeler/gen2.json'))['levels']}
_E = pd.read_csv('out/gen2/elestirmen.csv')
EL = {int(r.lv): ('geçti' if r.karar == 'GEÇTİ' else 'kaldı: ' + ', '.join(x.split()[0] for x in str(r.kalan).split('; ')))
      for r in _E[_E.set == 'gen2'].itertuples()}
ROL = {'combo': 'kombo', 'normal': 'normal', 'hard': 'zor', 'veryhard': 'çok zor', 'breather': 'nefes'}
INK, INK2, GRID = '#191919', '#666666', '#e6e6e6'
YENI, ESKI = '#257de0', '#f47230'

for g in range(6):
    slots = list(range(41 + 10 * g, 51 + 10 * g))
    fig, axes = plt.subplots(2, 5, figsize=(19, 9.4))
    for ax, s in zip(axes.ravel(), slots):
        if s not in G:
            ax.axis('off'); ax.set_title(f'{s}: üretilmedi', fontsize=9); continue
        r = A.loc[s]
        draw(G[s], ax, f"{s} · {ROL[r.rol]} · hedef %{r.hedef_alt * 100:.0f}–{r.hedef_ust * 100:.0f}\n"
                       f"tahmin %{r.tahmin * 100:.0f} (eski %{r.eski_tahmin * 100:.0f}) · {int(r.sure)} sn\n"
                       f"bomba {int(r.bomba)}, kilit {int(r.kilit)}, duvar {int(r.duvar)} · eleştirmen {EL.get(s, '-')}")
    salon = A.loc[slots[0]].salon if slots[0] in A.index else ''
    plt.suptitle(f'gen2 · {slots[0]}–{slots[-1]} · {salon}   (kırmızı = bomba ve fitili, gri = kilit ve sayacı, kalın çizgi = duvar, mavi = zincir)',
                 fontsize=11, color=INK)
    plt.tight_layout(rect=[0, 0, 1, 0.95]); plt.savefig(f'docs/denemeler/gen2_salon{g + 1}.png', dpi=80); plt.close(fig)

fig, ax = plt.subplots(figsize=(13, 4.6))
for s, r in A.iterrows():
    ax.add_patch(Rectangle((s - 0.42, r.hedef_alt * 100), 0.84, (r.hedef_ust - r.hedef_alt) * 100, fc='#d9d9d9', ec='none', zorder=1))
    if pd.notna(r.eski_tahmin):
        ax.plot([s, s], [r.eski_tahmin * 100, r.tahmin * 100], color='#b3b3b3', lw=1, zorder=2)
ax.scatter(A.index, A.eski_tahmin * 100, s=26, color=ESKI, zorder=3, label='şimdiki 41–100 (model v3.1 tahmini)', edgecolors='white', linewidths=1)
ax.scatter(A.index, A.tahmin * 100, s=26, color=YENI, zorder=4, label='gen2 (yeni tasarım, ayrı 400 oyunluk tahmin)', edgecolors='white', linewidths=1)
ax.add_patch(Rectangle((0, 0), 0, 0, fc='#d9d9d9', label='hedef bandı (PM_82)'))
for x in range(50, 100, 10):
    ax.axvline(x + 0.5, color=GRID, lw=1, zorder=0)
ax.set_xlim(40.3, 100.7); ax.set_ylim(0, 100)
ax.set_xticks(range(41, 101, 3))
ax.set_ylabel('ilk denemede kazanma (%)', color=INK2); ax.set_xlabel('bölüm', color=INK2)
ax.tick_params(colors=INK2, labelsize=8)
for sp in ('top', 'right'):
    ax.spines[sp].set_visible(False)
for sp in ('left', 'bottom'):
    ax.spines[sp].set_color('#bdbdbd')
ax.grid(axis='y', color=GRID, lw=0.8, zorder=0); ax.set_axisbelow(True)
ax.legend(loc='lower left', fontsize=8.5, frameon=False, ncol=3, labelcolor=INK)
ax.set_title('41–100: tahmin edilen ilk deneme kazanma oranı ve hedef bandı (tahmin aralığı ±20 puan, soft launch ölçecek)', fontsize=10, color=INK, loc='left')
plt.tight_layout(); plt.savefig('docs/denemeler/gen2_tahmin.png', dpi=110)
print('resimler hazir')
