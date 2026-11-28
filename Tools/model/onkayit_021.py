"""docs/sql/021_model_v31_onkayit.sql uretir: sl100 icin model v3.1 on-kaydi + hedefler + zorluk olcer.

Veri, satir basina tek metin (| ile ayrilmis) olarak gomulur ve SQL'de ayristirilir: dosya kisa kalir,
sutun adlari 100 kez tekrar etmez. Tahminler out/v4/sl100_tahmin.csv'nin v3 satirlarindan.
Kullanim: python onkayit_021.py
"""
import json
import pandas as pd

RUN = 'v3.1-2026-11-28'
T = pd.read_csv('out/v4/sl100_tahmin.csv')
T = T[T.model == 'v3'].sort_values('slot')
B = json.load(open('out/v4/belirsizlik.json'))
CV = json.load(open('out/v4b/ozet.json'))['rapor']['v3_aug']
KOD = {'kesin kolay': 'K', 'olasi kolay': 'k', 'bantta ya da belirsiz': 'b', 'olasi zor': 'z', 'kesin zor': 'Z'}

satirlar = []
for _, r in T.iterrows():
    satirlar.append('|'.join(str(x) for x in [
        r.level_id, int(r.level_version), int(r.slot), r.role, r.p_win1, r.p_win1_lo, r.p_win1_hi, r.p_win1_lo90, r.p_win1_hi90,
        r.p_fail_bomb, r.p_fail_time, r.mean_left_frac, r.sim_ham, r.calib, r.onsel_m, r.tau, r.p_bant_ustu, r.p_bant_alti,
        KOD[r.durum], r.hedef_alt, r.hedef_ust, int(r.n_sims)]))
veri = ';\n'.join(satirlar)

assumptions = {
    'nufus': 'pt1 oyunculari (54 kisi, cogu arkadas). Magaza oyuncusu daha zayif olabilir: tahminler kolay tarafta yanilabilir.',
    'deneme': 'ilk deneme, booster yok, cikis (quit) sayilmaz; devamla kazanma kazanma sayilmaz',
    'kayma_duzeltmesi': f"mu = {B['v3_aug']['mu']} (logit), sinav tahminlerinden",
    'hata': f"tau = {B['v3_aug']['tau']} (logit), 40. bolumden sonra x1.25 (pt1 verisinin disi)",
    'aralik': 'p_win1_lo / hi = gercek oranin %80 araligi; %90 araligi detail.lo90 / hi90',
    'onsel_m': 'zorluk olcerde tahminin kac deneme degerinde sayilacagi: 1/(tau^2 p(1-p)) - 1',
    'deneyim': 'secim beyninin deneyim terimi 40. bolumde sabitlenir (disdegerleme yok)',
    'hedefler': 'PM_82 zorluk egrisi (rsmodel/hedef.py)',
}
backtest = {
    'sinav': '5 kat, 8 bolum disarida, secim beyni ve kalibrasyon yalniz egitim bolumlerinden (sim_cv.py)',
    'mae_puan': CV['mae'], 'logloss_deneme': CV['logloss'], 'brier_deneme': CV['brier'],
    'korelasyon': 0.843, 'spearman': 0.849, 'sans_tabani_mae': 7.86, 'hep_ortalama_mae': 30.6,
    'aralik_kapsama_80': B['v3_aug']['kapsama80'], 'aralik_kapsama_90': B['v3_aug']['kapsama90'],
    'eski_onkayitlar_pt1': {'v0.1_mae': 20.1, 'v1_mae': 15.0, 'aralik_kapsama': '%26-32'},
    'v4_adaylari': 'oyuncuya gore bot / keskinlik / istif: hicbiri v3ten anlamli iyi degil (out/v4b/ozet.json)',
}

sql = f"""-- 021: model v3.1 on-kaydi (soft launch'in 100 bolumu, set sl100) + PM_82 hedefleri + zorluk olcer.
-- PM, 28 Kasim 2026. ZEYD ONAYIYLA uygulanir. 019, 020 ve 020b'den SONRA.
-- GERI ALINAMAZ: run dondurulunca (frozen_at) tahminler degistirilemez ve silinemez (009: block_frozen_predictions).
-- Neden: soft launch verisi gelmeden once tahmini kilitlemek modelin TEK durust sinavi. pt1'de eski kayitlar boyle sinandi
-- (v0.1 20,1 puan yanildi, v1 15,0; araliklar bolumlerin yalniz %26-32'sini kapsadi). v3.1'in araliklari sinavda %87,5 / %97,5.
-- Uretici: Tools/model/onkayit_021.py (tahminler out/v4/sl100_tahmin.csv). Yerelde sinandi: Tools/model/oyuncu/tahmin/sqltest/test_021.py.
-- Dosya ikinci kez uygulanirsa hicbir sey degismez (kosu donmussa tahmin eklenmez, hedef ve kosu varsa atlanir).

insert into public.model_runs (run_id, model, set_name, git_commit, description, assumptions, backtest)
values ('{RUN}',
        'v3.1: pt1 hamlelerinden ogrenilmis insan botlari (29.989 karar) + Monte Carlo + kalibrasyon + kayma duzeltmesi + durust aralik',
        'sl100', null,
        'Tools/model: sl100_v4.py (tahmin), belirsizlik.py (mu, tau), v4_oyuncu_bot.py + v4_keskinlik.py (v4 adaylari), sinav.py. Belge: docs/model/EGITIM_GUNLUGU.md bolum 9.',
        '{json.dumps(assumptions, ensure_ascii=True).replace(chr(39), chr(39)*2)}'::jsonb,
        '{json.dumps(backtest, ensure_ascii=True).replace(chr(39), chr(39)*2)}'::jsonb)
on conflict (run_id) do nothing;

-- satir: level_id|surum|slot|rol|p|alt80|ust80|alt90|ust90|bomba|sure|kalan_sure|sim_ham|kalibre|onsel_m|tau|p_ust|p_alt|durum|hedef_alt|hedef_ust|oyun
with v as (
  select string_to_array(btrim(x, E' \\n'), '|') as a
  from unnest(string_to_array('{veri}', ';')) as x
)
insert into public.level_predictions (run_id, level_id, level_version, slot, n_sims, p_win1, p_win1_lo, p_win1_hi,
                                      p_fail_bomb, p_fail_time, mean_left_frac, detail)
select '{RUN}', a[1], a[2]::int, a[3]::int, a[22]::int, a[5]::numeric, a[6]::numeric, a[7]::numeric,
       a[10]::numeric, a[11]::numeric, a[12]::numeric,
       jsonb_build_object('rol', a[4], 'lo90', a[8]::numeric, 'hi90', a[9]::numeric, 'sim_ham', a[13]::numeric,
                          'kalibre', a[14]::numeric, 'onsel_m', a[15]::numeric, 'tau', a[16]::numeric,
                          'p_bant_ustu', a[17]::numeric, 'p_bant_alti', a[18]::numeric,
                          'durum', case a[19] when 'K' then 'kesin kolay' when 'k' then 'olasi kolay' when 'b' then 'bantta ya da belirsiz'
                                              when 'z' then 'olasi zor' else 'kesin zor' end,
                          'hedef_alt', a[20]::numeric, 'hedef_ust', a[21]::numeric)
from v
where exists (select 1 from public.model_runs r where r.run_id = '{RUN}' and r.frozen_at is null)
on conflict (run_id, level_id, level_version) do nothing;

update public.model_runs set frozen_at = now() where run_id = '{RUN}' and frozen_at is null;

-- PM_82 hedefleri (rsmodel/hedef.py ile ayni). main_fail: zor / cok zor bombadan, nefes kaybettirmez, digerleri serbest.
insert into public.level_targets (set_name, slot, level_id, level_version, target_win1_lo, target_win1_hi, main_fail, role, note)
select 'sl100', p.slot, p.level_id, p.level_version, (p.detail->>'hedef_alt')::numeric, (p.detail->>'hedef_ust')::numeric,
       case when p.detail->>'rol' in ('hard', 'veryhard') then 'bomba' when p.detail->>'rol' = 'breather' then 'yok' end,
       p.detail->>'rol', 'PM_82 zorluk egrisi (ortalama oyuncu, ilk deneme)'
from public.level_predictions p
where p.run_id = '{RUN}'
on conflict (set_name, slot) do nothing;

-- Zorluk olcer: kilitli tahmin (onsel) + soft launch oyunculari (veri) -> bolumun birlesik zorlugu.
-- Beta birlesimi: birlesik = (kazanan + m * tahmin) / (deneme + m); m = tahminin kac deneme degerinde oldugu (onsel_m).
-- Az oyunculu bolumde tahmin agir basar, oyuncu geldikce veri. Karar: %80 belirsizlik bandi tamamen hedefin disindaysa "ayarla".
create or replace view public.v_sl_zorluk_olcer with (security_invoker = true) as
with kosu as (
  select run_id from public.model_runs where set_name = 'sl100' and frozen_at is not null order by frozen_at desc limit 1),
tahmin as (
  select p.level_id, p.level_version, p.slot, p.p_win1, p.p_win1_lo, p.p_win1_hi,
         coalesce((p.detail->>'onsel_m')::numeric, 6) as m, p.detail->>'durum' as tahmin_durumu
  from public.level_predictions p join kosu using (run_id)),
gozlem as (
  select level_id, level_version,
         count(*) filter (where not used_booster) as n,
         count(*) filter (where not used_booster and result = 'win') as k,
         count(*) filter (where result = 'won_after_continue') as devamla,
         count(*) filter (where used_booster) as boosterli,
         count(*) as tum_ilk_deneme
  from public.v_sl_attempts where attempt = 1 and result <> 'quit'
  group by 1, 2),
b as (
  select t.*, h.role, h.target_win1_lo as hedef_alt, h.target_win1_hi as hedef_ust,
         coalesce(g.n, 0) as n, coalesce(g.k, 0) as k, coalesce(g.devamla, 0) as devamla,
         coalesce(g.boosterli, 0) as boosterli, coalesce(g.tum_ilk_deneme, 0) as tum_ilk_deneme,
         (coalesce(g.k, 0) + t.m * t.p_win1) / (coalesce(g.n, 0) + t.m) as bir
  from tahmin t
  left join gozlem g using (level_id, level_version)
  left join public.level_targets h on h.set_name = 'sl100' and h.slot = t.slot)
select slot, level_id, level_version, role, hedef_alt, hedef_ust,
       round(p_win1, 3) as tahmin, round(p_win1_lo, 3) as tahmin_alt, round(p_win1_hi, 3) as tahmin_ust, tahmin_durumu,
       n as ilk_deneme, k as kazanan, round(k::numeric / nullif(n, 0), 3) as gozlenen,
       devamla as devamla_kazanan, round(boosterli::numeric / nullif(tum_ilk_deneme, 0), 3) as booster_payi,
       round(bir, 3) as birlesik,
       round(bir - 1.2816 * sqrt(bir * (1 - bir) / (n + m + 1)), 3) as birlesik_alt,
       round(bir + 1.2816 * sqrt(bir * (1 - bir) / (n + m + 1)), 3) as birlesik_ust,
       round(n / (n + m), 2) as veri_payi,
       case when n = 0 then 'veri yok (tahmin: ' || coalesce(tahmin_durumu, '-') || ')'
            when bir - 1.2816 * sqrt(bir * (1 - bir) / (n + m + 1)) > hedef_ust then 'KOLAY: ayarla'
            when bir + 1.2816 * sqrt(bir * (1 - bir) / (n + m + 1)) < hedef_alt then 'ZOR: ayarla'
            when bir between hedef_alt and hedef_ust and n >= 30 then 'hedefte'
            else 'belirsiz: veri bekle' end as karar
from b;

revoke all on public.v_sl_zorluk_olcer from anon, authenticated;
"""
open('docs/021_model_v31_onkayit.sql', 'w', encoding='utf-8').write(sql)
open('sqltest/021_model_v31_onkayit.sql', 'w', encoding='utf-8').write(sql)
print('yazildi', len(sql), 'karakter,', len(satirlar), 'bolum')
