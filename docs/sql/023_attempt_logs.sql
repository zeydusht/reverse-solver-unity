-- 023: PM_135 §1-2: one row per attempt with its events packed (attempt_logs), the moves-shaped view (v_moves) and the
-- session id on plays. NOT APPLIED: applied with Zeyd's "çalıştır" (memory rule: DDL only with his OK).
-- Order: after 022. Safe to run twice.
--
-- The game (Core/Telemetry/EventLog.cs, GameRoot.Log135.cs) posts to attempt_logs?on_conflict=row_id with
-- Prefer: resolution=ignore-duplicates. row_id is the attempt's plays.row_id (one row per attempt; a resend is
-- ignored). An attempt left in the background is queued on the device as an "open" row (open = true, result 'quit')
-- and goes only if the app never comes back to it (as plays does), so a provisional row never beats the real one.
-- events: [t_ms, kind, piece, dir, x, y, a, b, g, think_ms, time_left, fuses, hold_ms, input] per event, trailing nulls
-- dropped (docs/veri/OLAY_SOZLUGU.md). null: the player is outside the detailed sample (log_detail_rate).

create table if not exists public.attempt_logs (
  row_id text primary key,
  created_at timestamptz not null default now(),
  player text,
  device_id text,
  session_id text,
  cohort text,
  platform text,
  app_version text,
  content_version text,
  level_id text,
  level_version integer,
  lv integer,
  attempt integer,
  result text,
  dur integer,
  screen_w integer,
  screen_h integer,
  cell_pt numeric,
  n_events integer,
  open boolean,
  events jsonb
);

-- anon: insert only (plus the row_id column for ON CONFLICT, as 020b); no reading of the rows
alter table public.attempt_logs enable row level security;
revoke all on public.attempt_logs from anon, authenticated;
grant insert on public.attempt_logs to anon;
grant select (row_id) on public.attempt_logs to anon;
drop policy if exists attempt_logs_anon_insert on public.attempt_logs;
create policy attempt_logs_anon_insert on public.attempt_logs for insert to anon with check (true);
drop policy if exists attempt_logs_anon_select_row_id on public.attempt_logs;
create policy attempt_logs_anon_select_row_id on public.attempt_logs for select to anon using (true);

create index if not exists attempt_logs_created_idx on public.attempt_logs (created_at);
create index if not exists attempt_logs_player_idx on public.attempt_logs (player, created_at);
create index if not exists attempt_logs_level_idx on public.attempt_logs (level_id, level_version);

-- PM_135 §2: plays.session is the app session (a new id each launch and after 30 min away); before 135 it was the
-- install id (one value per player). The column stays; sl_events.session carries the same id.
comment on column public.plays.session is 'PM_135: app session id (new per launch and after 30 min in background); before app 1.0.x (PM_135) the install id';

-- v_moves: attempt_logs opened back into moves' columns (the legacy kinds only, in order; move_no counts them from 0
-- at "start"). Tools that read moves read this with only the table's name changed.
create or replace view public.v_moves with (security_invoker = true) as
select null::bigint as id,
       a.created_at,
       a.row_id,
       a.player,
       a.level_id,
       a.level_version,
       a.attempt,
       (row_number() over (partition by a.row_id order by e.idx) - 1)::integer as move_no,
       e.ev ->> 1 as kind,
       (e.ev ->> 2)::integer as piece,
       e.ev ->> 3 as dir,
       (e.ev ->> 0)::integer as t_ms,
       (e.ev ->> 9)::integer as think_ms,
       (e.ev ->> 10)::integer as time_left,
       coalesce(e.ev ->> 11, '') as fuses,
       (e.ev ->> 12)::integer as hold_ms,
       a.cohort,
       a.device_id,
       e.ev ->> 13 as input
from public.attempt_logs a
cross join lateral jsonb_array_elements(a.events) with ordinality as e(ev, idx)
where a.events is not null
  and (e.ev ->> 1) in ('start','touch','exit','jam','tut','hammer','scissors','wand','clock','pause','resume','hide','show','quit');

-- every event with its guide flag and the new fields (for the model: g = 0 only is the player's own choice)
create or replace view public.v_attempt_events with (security_invoker = true) as
select a.row_id, a.player, a.device_id, a.session_id, a.cohort, a.level_id, a.level_version, a.lv, a.attempt, a.result,
       a.cell_pt, e.idx::integer as event_no,
       (e.ev ->> 0)::integer as t_ms, e.ev ->> 1 as kind, (e.ev ->> 2)::integer as piece, e.ev ->> 3 as dir,
       (e.ev ->> 4)::numeric as x, (e.ev ->> 5)::numeric as y, (e.ev ->> 6)::numeric as a, (e.ev ->> 7)::numeric as b,
       (e.ev ->> 8)::integer as g
from public.attempt_logs a
cross join lateral jsonb_array_elements(a.events) with ordinality as e(ev, idx)
where a.events is not null;

revoke all on public.v_moves from anon, authenticated;
revoke all on public.v_attempt_events from anon, authenticated;
