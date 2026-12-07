-- 024: PM_135 §4: the soft launch dashboard as views (read guide: docs/veri/PANO.md). NOT APPLIED: with Zeyd's
-- "çalıştır". After 023. Safe to run twice.
-- Every view: security_invoker = on, no rights for anon / authenticated (only the service role reads, as 021-022);
-- Zeyd's devices and test names out (v_attempts already drops excluded_players / excluded_devices; sl_events the same
-- here); filter by cohort with "where cohort = 'sl1'". Days are Istanbul days.
-- A player is a device (device_id), or the player name where a row has no device id (old web rows).

-- ---- the activity: every day a player played (plays) or opened the app (sl_events) ----
create or replace view public.v_activity with (security_invoker = true) as
select a.player_key, a.cohort, a.platform, (a.created_at at time zone 'Europe/Istanbul')::date as gun, a.created_at, 'play'::text as src
from public.v_attempts a
union all
select coalesce(e.device_id, e.player) as player_key, e.cohort, e.platform, (e.created_at at time zone 'Europe/Istanbul')::date,
       e.created_at, e.event
from public.sl_events e
where e.event in ('first_open', 'session_start')
  and coalesce(e.device_id, e.player) is not null
  and coalesce(e.player, '') !~* '^(test|ic_)' and coalesce(e.player, '') !~* 'zeyd'
  and not exists (select 1 from public.excluded_players x where lower(x.player) = lower(btrim(coalesce(e.player, ''))))
  and not exists (select 1 from public.excluded_devices d where d.device_id = e.device_id);

-- ---- v_installs: one row per player: the install day (first_open; on the web the first visit), cohort, platform, version
create or replace view public.v_installs with (security_invoker = true) as
with firsts as (
  select player_key, min(created_at) as first_at
  from public.v_activity group by player_key
)
select f.player_key,
       (f.first_at at time zone 'Europe/Istanbul')::date as install_day,
       f.first_at,
       (select a.cohort from public.v_activity a where a.player_key = f.player_key and a.cohort is not null order by a.created_at limit 1) as cohort,
       (select a.platform from public.v_activity a where a.player_key = f.player_key and a.platform is not null order by a.created_at limit 1) as platform,
       (select e.app_version from public.sl_events e where coalesce(e.device_id, e.player) = f.player_key and e.app_version is not null order by e.created_at limit 1) as app_version,
       exists (select 1 from public.sl_events e where e.event = 'first_open' and coalesce(e.device_id, e.player) = f.player_key) as has_first_open
from firsts f;

-- ---- v_retention: per install day (and cohort): installs, classic Dn (came back exactly on day n), D1+ (any later day).
-- dN_open: how many of the day's installs are old enough to have a day n (today in Istanbul counts as not yet over).
create or replace view public.v_retention with (security_invoker = true) as
with back as (
  select i.player_key, i.install_day, i.cohort,
         bool_or(a.gun = i.install_day + 1) as d1, bool_or(a.gun = i.install_day + 3) as d3, bool_or(a.gun = i.install_day + 7) as d7,
         bool_or(a.gun = i.install_day + 14) as d14, bool_or(a.gun = i.install_day + 30) as d30, bool_or(a.gun > i.install_day) as d1_plus
  from public.v_installs i join public.v_activity a using (player_key)
  group by i.player_key, i.install_day, i.cohort
), today as (select (now() at time zone 'Europe/Istanbul')::date as d)
select b.install_day, b.cohort, count(*) as installs,
       count(*) filter (where b.d1) as d1, count(*) filter (where b.d3) as d3, count(*) filter (where b.d7) as d7,
       count(*) filter (where b.d14) as d14, count(*) filter (where b.d30) as d30, count(*) filter (where b.d1_plus) as d1_plus,
       round(100.0 * count(*) filter (where b.d1) / count(*), 1) as d1_pct,
       round(100.0 * count(*) filter (where b.d7) / count(*), 1) as d7_pct,
       round(100.0 * count(*) filter (where b.d30) / count(*), 1) as d30_pct,
       (b.install_day + 1 < t.d) as d1_open, (b.install_day + 7 < t.d) as d7_open, (b.install_day + 30 < t.d) as d30_open
from back b cross join today t
group by b.install_day, b.cohort, t.d;

-- ---- v_level_funnel: per cohort and level slot (lv): who reached it, who stopped there (their last level), who
-- stopped there after a loss, the first try's win share, tries per winner, the losses by kind and a "wall" mark
-- (stop share >= 10 % and first-try win < 50 %).
create or replace view public.v_level_funnel with (security_invoker = true) as
with a as (select * from public.v_attempts),
last_play as (
  select distinct on (player_key, cohort) player_key, cohort, slot, result
  from a order by player_key, cohort, created_at desc
),
lvl as (
  select cohort, slot, min(level_id) as level_id,
         count(distinct player_key) as reached,
         count(*) filter (where attempt = 1) as first_tries,
         count(*) filter (where attempt = 1 and result in ('win', 'won_after_continue')) as first_wins,
         count(distinct player_key) filter (where result in ('win', 'won_after_continue')) as winners,
         count(*) as tries,
         count(*) filter (where result = 'bomb') as lost_bomb,
         count(*) filter (where result = 'time') as lost_time,
         count(*) filter (where result = 'quit') as quit
  from a group by cohort, slot
),
winners_tries as (
  select cohort, slot, count(*) as tries_to_win
  from a w
  where exists (select 1 from a x where x.player_key = w.player_key and x.cohort is not distinct from w.cohort and x.slot = w.slot
                  and x.result in ('win', 'won_after_continue') and x.created_at >= w.created_at)
  group by cohort, slot
)
select l.cohort, l.slot as lv, l.level_id, l.reached,
       count(lp.player_key) as stopped_here,
       count(lp.player_key) filter (where lp.result not in ('win', 'won_after_continue')) as stopped_after_loss,
       round(100.0 * count(lp.player_key) / nullif(l.reached, 0), 1) as stop_pct,
       round(100.0 * l.first_wins / nullif(l.first_tries, 0), 1) as first_try_win_pct,
       round(wt.tries_to_win::numeric / nullif(l.winners, 0), 2) as tries_per_winner,
       l.lost_bomb, l.lost_time, l.quit, l.tries,
       (100.0 * count(lp.player_key) / nullif(l.reached, 0) >= 10 and 100.0 * l.first_wins / nullif(l.first_tries, 0) < 50) as wall
from lvl l
left join last_play lp on lp.cohort is not distinct from l.cohort and lp.slot = l.slot
left join winners_tries wt on wt.cohort is not distinct from l.cohort and wt.slot = l.slot
group by l.cohort, l.slot, l.level_id, l.reached, l.first_wins, l.first_tries, l.winners, wt.tries_to_win, l.lost_bomb, l.lost_time, l.quit, l.tries;

-- ---- sessions: plays split where 30 minutes pass without a row (works for old rows too; from PM_135 on the app's
-- session_id is the same rule). A row is written when its attempt ends: its start is created_at - dur.
create or replace view public.v_play_sessions with (security_invoker = true) as
with p as (
  select player_key, cohort, created_at, created_at - make_interval(secs => greatest(coalesce(dur, 0), 0)) as started, slot, result,
         case when lag(created_at) over (partition by player_key order by created_at) is null
                or created_at - make_interval(secs => greatest(coalesce(dur, 0), 0))
                   - lag(created_at) over (partition by player_key order by created_at) > interval '30 minutes'
              then 1 else 0 end as new_session
  from public.v_attempts
), n as (
  select *, sum(new_session) over (partition by player_key order by created_at) as session_no from p
)
select player_key, min(cohort) as cohort, session_no,
       min(started) as started, max(created_at) as ended,
       (min(started) at time zone 'Europe/Istanbul')::date as gun,
       round(extract(epoch from max(created_at) - min(started)) / 60.0, 1) as minutes,
       count(*) as tries, count(distinct slot) as levels,
       max(slot) filter (where result in ('win', 'won_after_continue')) as last_won
from n group by player_key, session_no;

-- v_first_session: each player's first session: minutes, levels tried, the last level won
create or replace view public.v_first_session with (security_invoker = true) as
select player_key, cohort, gun, started, minutes, tries, levels, last_won
from public.v_play_sessions where session_no = 1;

-- v_sessions: per player and day: sessions and their length
create or replace view public.v_sessions with (security_invoker = true) as
select player_key, cohort, gun, count(*) as sessions, round(sum(minutes), 1) as minutes,
       round(avg(minutes), 1) as avg_minutes, sum(tries) as tries
from public.v_play_sessions group by player_key, cohort, gun;

-- ---- v_ads_daily: per day and cohort: offers (shown + failed + not ready), shown, rewarded, failed, revenue (USD)
create or replace view public.v_ads_daily with (security_invoker = true) as
select (e.created_at at time zone 'Europe/Istanbul')::date as gun, e.cohort,
       count(*) filter (where e.event in ('ad_shown', 'ad_failed', 'ad_skipped_not_ready')) as offers,
       count(*) filter (where e.event = 'ad_shown') as shown,
       count(*) filter (where e.event = 'ad_reward') as rewarded,
       count(*) filter (where e.event = 'ad_failed') as failed,
       count(*) filter (where e.event = 'ad_skipped_not_ready') as not_ready,
       round(coalesce(sum(e.revenue) filter (where e.event = 'ad_shown'), 0), 4) as revenue_usd,
       count(distinct coalesce(e.device_id, e.player)) filter (where e.event = 'ad_shown') as viewers
from public.sl_events e
where e.event like 'ad_%'
  and coalesce(e.player, '') !~* '^(test|ic_)' and coalesce(e.player, '') !~* 'zeyd'
  and not exists (select 1 from public.excluded_players x where lower(x.player) = lower(btrim(coalesce(e.player, ''))))
  and not exists (select 1 from public.excluded_devices d where d.device_id = e.device_id)
group by 1, 2;

-- ---- v_boosters: per cohort and level: tries with each booster, on the first try and after it
create or replace view public.v_boosters with (security_invoker = true) as
select p.cohort, p.lv, min(p.level_id) as level_id, count(*) as tries,
       count(*) filter (where p.attempt = 1) as first_tries,
       count(*) filter (where p.attempt = 1 and coalesce(p.b_scissors, 0) + coalesce(p.b_wand, 0) + coalesce(p.b_hammer, 0) + coalesce(p.b_clock, 0) > 0) as first_with_booster,
       count(*) filter (where p.attempt > 1 and coalesce(p.b_scissors, 0) + coalesce(p.b_wand, 0) + coalesce(p.b_hammer, 0) + coalesce(p.b_clock, 0) > 0) as later_with_booster,
       sum(coalesce(p.b_scissors, 0)) as scissors, sum(coalesce(p.b_wand, 0)) as wand,
       sum(coalesce(p.b_hammer, 0)) as hammer, sum(coalesce(p.b_clock, 0)) as clock
from public.plays p
where exists (select 1 from public.v_attempts a where a.row_id = p.row_id)
group by p.cohort, p.lv;

-- ---- v_guided_share: per level: the moves (exit, jam) by guide flag g (0 free, 1 lesson, 2 hint on screen,
-- 3 "for example slide this" on screen, 4 the lesson's practice); the model learns only from g = 0 (and 4)
create or replace view public.v_guided_share with (security_invoker = true) as
select e.cohort, e.lv, e.level_id,
       count(*) as moves,
       count(*) filter (where e.g = 0) as free_moves,
       count(*) filter (where e.g = 1) as lesson_moves,
       count(*) filter (where e.g = 2) as hint_moves,
       count(*) filter (where e.g = 3) as assist_moves,
       count(*) filter (where e.g = 4) as practice_moves,
       round(100.0 * count(*) filter (where e.g in (1, 2, 3)) / nullif(count(*), 0), 1) as guided_pct
from public.v_attempt_events e
where e.kind in ('exit', 'jam')
  and not exists (select 1 from public.excluded_players x where lower(x.player) = lower(btrim(coalesce(e.player, ''))))
  and not exists (select 1 from public.excluded_devices d where d.device_id = e.device_id)
group by e.cohort, e.lv, e.level_id;

revoke all on public.v_activity, public.v_installs, public.v_retention, public.v_level_funnel, public.v_play_sessions,
  public.v_first_session, public.v_sessions, public.v_ads_daily, public.v_boosters, public.v_guided_share from anon, authenticated;
