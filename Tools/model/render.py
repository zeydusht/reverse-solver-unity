"""Deneme bolumlerinin resmi: parcalar, bombalar (kirmizi, fitil), kilitler (gri, sayac), duvarlar (kalin cizgi)."""
import json, sys
import matplotlib
matplotlib.use('Agg')
import matplotlib.pyplot as plt
from matplotlib.patches import Rectangle, Circle
from rsmodel.engine import Level


def draw(raw, ax, title=''):
    L = Level(raw)
    ax.set_xlim(-0.6, L.w + 0.6); ax.set_ylim(L.h + 0.6, -0.6); ax.set_aspect('equal'); ax.axis('off')
    pal = ['#e8dcc0', '#cfc2a3']
    for p, cells in enumerate(L.pieces):
        for (x, y) in cells:
            ax.add_patch(Rectangle((x + 0.04, y + 0.04), 0.92, 0.92, fc=pal[(x + y) % 2], ec='#8a7a5a', lw=0.6))
        if len(cells) > 1:
            (x1, y1), (x2, y2) = cells[0], cells[1]
            ax.plot([x1 + .5, x2 + .5], [y1 + .5, y2 + .5], color='#3a6ea5', lw=3, alpha=.8)
    for p, f in L.bombs.items():
        x, y = L.pieces[p][0]
        ax.add_patch(Circle((x + .5, y + .5), .36, fc='#d9443a', ec='#7a1d16'))
        ax.text(x + .5, y + .52, str(f), ha='center', va='center', color='white', fontsize=9, weight='bold')
    for p, k in L.nails.items():
        x, y = L.pieces[p][0]
        ax.add_patch(Rectangle((x + .2, y + .2), .6, .6, fc='#7d7d7d', ec='#333'))
        ax.text(x + .5, y + .52, str(k), ha='center', va='center', color='white', fontsize=9, weight='bold')
    for side, lanes in L.sealed.items():
        for ln in lanes:
            if side == 'U': ax.plot([ln, ln + 1], [-0.1, -0.1], color='#222', lw=5)
            if side == 'D': ax.plot([ln, ln + 1], [L.h + .1, L.h + .1], color='#222', lw=5)
            if side == 'L': ax.plot([-0.1, -0.1], [ln, ln + 1], color='#222', lw=5)
            if side == 'R': ax.plot([L.w + .1, L.w + .1], [ln, ln + 1], color='#222', lw=5)
    ax.set_title(title, fontsize=9)


if __name__ == '__main__':
    GI = json.load(open('out/gen_islands.json'))
    n = len(GI['islands'])
    fig, axes = plt.subplots(2, (n + 1) // 2, figsize=(4.2 * ((n + 1) // 2), 9))
    for ax, x in zip(axes.ravel(), GI['islands']):
        st = x['stats']
        draw(x['raw'], ax, f"{x['raw']['id']} (taban {x['island']})\nkazanma %{st['win'] * 100:.0f}, süre {x['timer']} sn, "
                           f"yakın kaçış %{st['near_win'] * 100:.0f}, aha {st['aha']:.1f}")
    for ax in axes.ravel()[n:]:
        ax.axis('off')
    plt.suptitle('Üreticinin deneme bölümleri (kırmızı = bomba ve fitili, gri = kilit ve sayacı, kalın çizgi = duvar, mavi = zincir)', fontsize=10)
    plt.tight_layout(); plt.savefig('out/denemeler.png', dpi=110)
    # A deneyi: tek tarife cokus
    G3 = json.load(open('out/gen_runs_v3.json'))
    top = G3['A_cesitliliksiz']['top'][:6]
    fig, axes = plt.subplots(2, 3, figsize=(12, 9))
    for ax, t in zip(axes.ravel(), top):
        draw(t['raw'], ax, f"taban {t['base']}, kazanma %{t['win300'] * 100:.0f}, ödül {t['R300']}")
    plt.suptitle('Çeşitlilik cezası yokken en iyi 6 aday: hepsi aynı tahta, neredeyse aynı yerleşim (erken yakınsama)', fontsize=10)
    plt.tight_layout(); plt.savefig('out/cokus_A.png', dpi=100)
    print('resimler hazir')
