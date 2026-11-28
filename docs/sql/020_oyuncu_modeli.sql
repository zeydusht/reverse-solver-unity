-- 020: oyuncu modeli olcumu ve tahmin kaydi (PM, 27 Kasim 2026; Zeyd onayi). 019'dan SONRA uygulanir.
-- Tasarim: docs/PM_MESAJ_118.md bolum 3, docs/model/TAHMIN_MODELI.md. Python tarafi: Tools/model/oyuncu/tahmin/.
-- Yerelde PostgreSQL 16 ile uretim semasinin kopyasinda ve sahte sl1 verisiyle sinandi (Tools/model/oyuncu/tahmin/sqltest).

-- 1) Yeni olaylar. ad_offer: odullu dugme ekranda gorundu (kabul orani = izleme / teklif).
--    ad_paid: AdMob OnAdPaid geliri ayri satirda gelirse. Gelir ya ad_shown'da ya ad_paid'de; ikisinde birden degil.
alter table public.sl_events drop constraint if exists sl_events_event_check;
alter table public.sl_events add constraint sl_events_event_check check (event in (
  'first_open', 'session_start', 'session_end', 'att_status', 'ad_offer', 'ad_shown', 'ad_paid', 'ad_reward',
  'ad_failed', 'ad_skipped_not_ready', 'crash', 'audio_decode_fail'));

-- 2) Disarida tutulan cihazlar (cihaz duzeyinde). Zeyd'in cihazlari + bir kez bile Zeyd / test adiyla oynamis cihazlar.
--    Neden cihaz duzeyi: IDFV cihazi tanir; ad sorulmadan once gelen olaylar (first_open) da boylece disarida kalir.
--    019'daki v_attempts kuralindaki "tek harf tekrari" (a, aa, xxx) suzgeci sl1'de YOK: magazadan gelen sabirsiz
--    oyuncular boyle ad yazar; onlari silmek tutmayi oldugundan yuksek gosterirdi.
create or replace view public.v_sl_dislanan_cihaz with (security_invoker = true) as
select d.device_id, 'excluded_devices'::text as neden
from public.excluded_devices d
union
select distinct p.device_id, 'oyunda Zeyd / test adi'
from public.plays p
where p.cohort = 'sl1' and p.device_id is not null
  and (coalesce(p.player, '') ~* '^(test|ic_)' or coalesce(p.player, '') ~* 'zeyd'
       or exists (select 1 from public.excluded_players x where lower(x.player) = lower(btrim(coalesce(p.player, '')))))
union
select distinct e.device_id, 'olayda Zeyd / test adi'
from public.sl_events e
where e.cohort = 'sl1' and e.device_id is not null
  and (coalesce(e.player, '') ~* '^(test|ic_)' or coalesce(e.player, '') ~* 'zeyd'
       or exists (select 1 from public.excluded_players x where lower(x.player) = lower(btrim(coalesce(e.player, '')))));

-- 3) 019 gorunumleri cihaz duzeyinde dislamayla (sutunlar ayni kalir).
create or replace view public.v_sl_events with (security_invoker = true) as
select e.*, (e.created_at at time zone 'Europe/Istanbul')::date as gun
from public.sl_events e
where e.cohort = 'sl1'
  and coalesce(e.player, '') !~* '^(test|ic_)' and coalesce(e.player, '') !~* 'zeyd'
  and not exists (select 1 from public.v_sl_dislanan_cihaz x where x.device_id = e.device_id);

create or replace view public.v_sl_attempts with (security_invoker = true) as
select p.id, p.created_at, p.cohort, p.player, coalesce(p.device_id, p.player) as player_key, p.platform, p.level_id,
  p.level_version, p.lv as slot, p.attempt, p.result, p.dur, p.left_s, p.moves, p.jams, p.stars,
  (coalesce(p.b_scissors, 0) + coalesce(p.b_wand, 0) + coalesce(p.b_hammer, 0) + coalesce(p.b_clock, 0)) > 0 as used_booster,
  p.zorluk_puani, p.keyif, p.row_id, (p.created_at at time zone 'Europe/Istanbul')::date as gun
from public.plays p
where p.cohort = 'sl1' and p.level_id is not null
  and coalesce(p.player, '') !~* '^(test|ic_)' and coalesce(p.player, '') !~* 'zeyd'
  and not exists (select 1 from public.v_sl_dislanan_cihaz x where x.device_id = p.device_id);

-- Kurulum: ilk first_open; o olay kuyrukta kaybolduysa cihazin ilk olayi ya da ilk denemesi.
create or replace view public.v_sl_kurulum with (security_invoker = true) as
with ilk as (
  select device_id, min(created_at) filter (where event = 'first_open') as fo, min(created_at) as herhangi
  from public.v_sl_events where device_id is not null group by device_id
  union all
  select player_key, null, min(created_at) from public.v_sl_attempts group by player_key
), k as (
  select device_id, coalesce(min(fo), min(herhangi)) as kurulum from ilk group by device_id
)
select device_id, (kurulum at time zone 'Europe/Istanbul')::date as kurulum_gunu, kurulum from k;

-- Gunluk reklam gorunumu: gelir ad_paid satirlarindan da gelir; sona teklif ve kabul orani eklendi.
create or replace view public.v_sl_reklam with (security_invoker = true) as
with dau as (select gun, count(distinct device_id) as dau from public.v_sl_aktif group by gun)
select d.gun,
  d.dau,
  count(e.*) filter (where e.event = 'ad_shown') as gosterim,
  count(e.*) filter (where e.event = 'ad_shown' and e.placement = 'i1_gecis') as gecis_gosterim,
  count(e.*) filter (where e.event = 'ad_reward') as odul,
  round(1.0 * count(e.*) filter (where e.event = 'ad_shown') / nullif(d.dau, 0), 2) as dau_basina_gosterim,
  round(100.0 * count(distinct e.device_id) filter (where e.event = 'ad_reward') / nullif(d.dau, 0), 1) as odullu_izleme_yuzde,
  count(e.*) filter (where e.event = 'ad_skipped_not_ready') as hazir_degil,
  count(e.*) filter (where e.event = 'ad_failed') as hata,
  round(coalesce(sum(e.revenue) filter (where e.event in ('ad_shown', 'ad_paid')), 0), 4) as gelir_usd,
  count(e.*) filter (where e.event = 'ad_offer') as teklif,
  round(100.0 * count(e.*) filter (where e.event = 'ad_reward') / nullif(count(e.*) filter (where e.event = 'ad_offer'), 0), 1)
    as odullu_kabul_yuzde
from dau d left join public.v_sl_events e on e.gun = d.gun
group by d.gun, d.dau
order by d.gun;

-- 4) Oyuncu basina bir satir (cihaz). Tanimlar Python raporuyla ayni (rapor_sl1.py, analiz.py).
--    d1/d3/d7: o gun tamamen gecmediyse bos (null). segment: 1-5'i hic kaybetmeden gecen 'akici', 5'i gecip arada
--    kaybeden 'deneyerek', 5'i gecemeyen 'erken'. Gelir USD (AdMob gosterim duzeyi gelir).
create or replace view public.v_sl_oyuncu with (security_invoker = true) as
with bugun as (select (now() at time zone 'Europe/Istanbul')::date as d),
k as (select device_id, kurulum_gunu, kurulum from public.v_sl_kurulum),
a as (
  select player_key as device_id,
    count(*) as deneme,
    count(*) filter (where result in ('win', 'won_after_continue')) as kazanc,
    count(*) filter (where result = 'time') as sure_kaybi,
    count(*) filter (where result = 'bomb') as bomba_kaybi,
    count(*) filter (where result = 'quit') as cikis,
    max(slot) as en_yuksek_bolum,
    max(slot) filter (where result in ('win', 'won_after_continue')) as en_yuksek_gecilen,
    count(*) filter (where slot <= 5) as ilk5_deneme,
    count(distinct slot) filter (where slot <= 5) as ilk5_bolum,
    count(*) filter (where slot <= 5 and attempt = 1) as ilk5_ilk,
    count(*) filter (where slot <= 5 and attempt = 1 and result = 'win') as ilk5_ilk_kazanc,
    count(*) filter (where slot <= 5 and result not in ('win', 'won_after_continue')) as ilk5_kayip,
    coalesce(bool_or(slot = 5 and result in ('win', 'won_after_continue')), false) as gecti5,
    max(created_at) as son_deneme,
    min(player) as ad
  from public.v_sl_attempts group by player_key
),
a0 as (
  select t.player_key as device_id, count(distinct t.slot) as d0_bolum
  from public.v_sl_attempts t join k on k.device_id = t.player_key and t.gun = k.kurulum_gunu
  group by t.player_key
),
e as (
  select device_id,
    count(*) filter (where event = 'session_start') as oturum,
    max(created_at) as son_olay,
    count(*) filter (where event = 'ad_offer' and placement = 'r1_sure') as r1_teklif,
    count(*) filter (where event = 'ad_shown' and placement = 'r1_sure') as r1_izleme,
    count(*) filter (where event = 'ad_offer' and placement = 'r2_altin') as r2_teklif,
    count(*) filter (where event = 'ad_shown' and placement = 'r2_altin') as r2_izleme,
    count(*) filter (where event = 'ad_offer' and placement = 'r3_booster') as r3_teklif,
    count(*) filter (where event = 'ad_shown' and placement = 'r3_booster') as r3_izleme,
    count(*) filter (where event = 'ad_offer' and placement = 'r4_hediye') as r4_teklif,
    count(*) filter (where event = 'ad_shown' and placement = 'r4_hediye') as r4_izleme,
    count(*) filter (where event = 'ad_shown' and placement = 'i1_gecis') as gecis_gosterim,
    coalesce(sum(revenue) filter (where event in ('ad_shown', 'ad_paid')), 0) as gelir_usd,
    coalesce(sum(revenue) filter (where event in ('ad_shown', 'ad_paid') and placement = 'i1_gecis'), 0) as gelir_gecis_usd
  from public.v_sl_events where device_id is not null group by device_id
),
e0 as (
  select t.device_id, count(*) filter (where t.event = 'session_start') as d0_oturum
  from public.v_sl_events t join k on k.device_id = t.device_id and t.gun = k.kurulum_gunu
  group by t.device_id
)
select k.device_id, k.kurulum_gunu, k.kurulum, a.ad,
  coalesce(e0.d0_oturum, 0) as d0_oturum,
  coalesce(a0.d0_bolum, 0) as d0_bolum,
  coalesce(e.oturum, 0) as oturum,
  case when b.d > k.kurulum_gunu + 1 then exists (select 1 from public.v_sl_aktif x
       where x.device_id = k.device_id and x.gun = k.kurulum_gunu + 1) end as d1,
  case when b.d > k.kurulum_gunu + 3 then exists (select 1 from public.v_sl_aktif x
       where x.device_id = k.device_id and x.gun = k.kurulum_gunu + 3) end as d3,
  case when b.d > k.kurulum_gunu + 7 then exists (select 1 from public.v_sl_aktif x
       where x.device_id = k.device_id and x.gun = k.kurulum_gunu + 7) end as d7,
  coalesce(a.en_yuksek_bolum, 0) as en_yuksek_bolum,
  coalesce(a.en_yuksek_gecilen, 0) as en_yuksek_gecilen,
  case when a.en_yuksek_bolum > coalesce(a.en_yuksek_gecilen, 0) then a.en_yuksek_bolum end as takildigi_bolum,
  coalesce(a.deneme, 0) as deneme,
  coalesce(a.kazanc, 0) as kazanc,
  coalesce(a.sure_kaybi, 0) as sure_kaybi,
  coalesce(a.bomba_kaybi, 0) as bomba_kaybi,
  coalesce(a.cikis, 0) as cikis,
  greatest(a.son_deneme, e.son_olay) as son_etkinlik,
  round(a.ilk5_ilk_kazanc::numeric / nullif(a.ilk5_ilk, 0), 3) as ilk5_ilk_deneme_kazanma,
  round(a.ilk5_deneme::numeric / nullif(a.ilk5_bolum, 0), 3) as ilk5_deneme_bolum,
  case when a.gecti5 and a.ilk5_kayip = 0 then 'akici' when a.gecti5 then 'deneyerek' else 'erken' end as segment,
  coalesce(e.r1_teklif, 0) as r1_teklif, coalesce(e.r1_izleme, 0) as r1_izleme,
  coalesce(e.r2_teklif, 0) as r2_teklif, coalesce(e.r2_izleme, 0) as r2_izleme,
  coalesce(e.r3_teklif, 0) as r3_teklif, coalesce(e.r3_izleme, 0) as r3_izleme,
  coalesce(e.r4_teklif, 0) as r4_teklif, coalesce(e.r4_izleme, 0) as r4_izleme,
  coalesce(e.gecis_gosterim, 0) as gecis_gosterim,
  round(coalesce(e.gelir_usd, 0), 6) as gelir_usd,
  round(coalesce(e.gelir_gecis_usd, 0), 6) as gelir_gecis_usd,
  round(coalesce(e.gelir_usd, 0) - coalesce(e.gelir_gecis_usd, 0), 6) as gelir_odullu_usd
from k cross join bugun b
left join a on a.device_id = k.device_id
left join a0 on a0.device_id = k.device_id
left join e on e.device_id = k.device_id
left join e0 on e0.device_id = k.device_id;

-- 5) Kohort LTV egrisi: kurulum gunu x kurulumdan bu yana gun (0-30). Yalniz tamamen gecmis gunler.
create or replace view public.v_sl_kohort_ltv with (security_invoker = true) as
with bugun as (select (now() at time zone 'Europe/Istanbul')::date as d),
k as (select device_id, kurulum_gunu from public.v_sl_kurulum),
g as (select generate_series(0, 30) as gun_no),
r as (
  select device_id, gun, sum(revenue) as usd
  from public.v_sl_events where event in ('ad_shown', 'ad_paid') and revenue is not null group by device_id, gun
)
select k.kurulum_gunu, g.gun_no,
  count(*) as kurulum,
  round(100.0 * count(*) filter (where exists (select 1 from public.v_sl_aktif x
        where x.device_id = k.device_id and x.gun = k.kurulum_gunu + g.gun_no)) / count(*), 1) as aktif_yuzde,
  round(coalesce(sum((select sum(r.usd) from r where r.device_id = k.device_id and r.gun <= k.kurulum_gunu + g.gun_no)), 0)
        / count(*), 6) as kumulatif_gelir_usd_kurulum
from k cross join g cross join bugun b
where k.kurulum_gunu + g.gun_no < b.d
group by k.kurulum_gunu, g.gun_no;

-- 6) Oyuncu tahminleri: yalniz PM (servis rolu) yazar, kimse degistiremez ve silemez (on-kayit, level_predictions gibi).
--    Sonradan gercekle karsilastirilir: v_sl_tahmin_karsilastir. Satirlari Tools/model/oyuncu/tahmin/calistir.py uretir.
create table if not exists public.player_predictions (
  id bigint generated always as identity primary key,
  device_id text not null,
  model_version text not null,
  made_at timestamptz not null default now(),
  horizon_days integer,
  pred_levels numeric,
  pred_revenue_usd numeric,
  segment text,
  risk numeric,
  detail jsonb,
  unique (device_id, model_version, made_at)
);
alter table public.player_predictions enable row level security;
revoke all on public.player_predictions from anon, authenticated;
create index if not exists player_predictions_device_idx on public.player_predictions (device_id, made_at);

create or replace function public.block_player_prediction_change()
returns trigger language plpgsql set search_path = public as $$
begin
  raise exception 'player_predictions degismez (on-kayit): yeni tahmin yeni made_at ile yeni satir olarak yazilir.';
end $$;
drop trigger if exists player_predictions_frozen on public.player_predictions;
create trigger player_predictions_frozen before update or delete on public.player_predictions
  for each row execute function public.block_player_prediction_change();

-- Her cihazin her model surumundeki EN SON tahmini, bugunku gercekle yan yana.
create or replace view public.v_sl_tahmin_karsilastir with (security_invoker = true) as
with son as (
  select distinct on (device_id, model_version) *
  from public.player_predictions order by device_id, model_version, made_at desc
)
select s.device_id, s.model_version, s.made_at, s.segment as tahmin_segment, s.pred_levels, o.en_yuksek_bolum,
  s.pred_revenue_usd, o.gelir_usd, s.risk, o.son_etkinlik,
  round(extract(epoch from (now() - s.made_at)) / 86400.0, 1) as tahminden_bu_yana_gun
from son s left join public.v_sl_oyuncu o using (device_id);

-- 7) Analiz gorunumleri disariya kapali (anon / authenticated okumaz; PM servis rolu ve SQL editor okur).
--    019'un gorunumleri de: oyun yalniz sl_events'e ve plays'e yazar, hicbir gorunumu okumaz.
revoke all on public.v_sl_dislanan_cihaz, public.v_sl_oyuncu, public.v_sl_kohort_ltv, public.v_sl_tahmin_karsilastir
  from anon, authenticated;
revoke all on public.v_sl_events, public.v_sl_attempts, public.v_sl_kurulum, public.v_sl_aktif, public.v_sl_tutma,
  public.v_sl_huni, public.v_sl_reklam, public.v_sl_gunluk
  from anon, authenticated;
