"""Soft launch zorluk egrisi (PM_82): rol -> ilk deneme kazanma hedef bandi (ortalama oyuncu)."""

OGRENME = {'guide', 'learn', 'lesson'}


def bant(role, slot):
    """(alt, ust, ana_kayip, aciklama). Normal bant 20. bolumden 100'e dogru yavasca iner."""
    if role in OGRENME:
        return 0.90, 1.00, 'sure', 'ogrenme: >= %90, kayip yalniz yeni ogeden'
    if role == 'hard':
        return 0.35, 0.50, 'bomba', 'zor: %35-50'
    if role == 'veryhard':
        return 0.20, 0.30, 'bomba', 'cok zor: %20-30, hicbiri %15 altinda degil'
    if role == 'breather':
        return 0.85, 1.00, 'sure', 'nefes: >= %85, kisa ve keyifli'
    # normal ve combo
    t = min(max((slot - 20) / 80.0, 0.0), 1.0)
    return round(0.75 - 0.10 * t, 3), round(0.85 - 0.10 * t, 3), 'bomba,sure', 'normal: 20ye kadar %75-85, 100e dogru %65-75'
