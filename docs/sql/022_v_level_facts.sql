-- 022: PM_130 §B3.3, Jigo'nun gerçek bilgisi: bölüm başına gerçek oyuncu verisi (v_level_facts).
-- UYGULANMADI: Zeyd "çalıştır" deyince PM (ya da Claude Code) uygular. Yalnız okuma görünümü; tablo değişmez.
--
-- Not: PM "sl_events'ten" dedi, ama sl_events'te bölüm sonucu yok (yalnız first_open, oturum, reklam, ATT, perf...).
-- Bölüm denemeleri plays tablosunda (soft launch: cohort 'sl1'), bu yüzden görünüm plays'ten okur.
-- Dışarıda kalanlar: demo/test/qa kohortları (yalnız cohort = 'sl1'), test adları (test*, ic_*, zeyd*),
-- excluded_players ve excluded_devices (019'daki gibi).
--
-- Sütunlar (level_id, level_version başına):
--   players        bölümü oynayan farklı oyuncu (cihaz, yoksa ad)
--   first_tries    ilk denemeler (attempt = 1) ve first_wins: bunların kazanılanları; first_win_rate = oran
--   win_p10_s, win_p50_s   kazanılan denemelerin bitirme süresi yüzdelikleri (sn, dur)
-- Tools/veri/level_facts.js bunu service role anahtarıyla okur ve level_facts.json yazar (live/'a Zeyd'in onayıyla).

create or replace view public.v_level_facts with (security_invoker = true) as
with a as (
  select p.level_id, p.level_version, coalesce(p.device_id, p.player) as player_key, p.attempt, p.result, p.dur
  from public.plays p
  where p.cohort = 'sl1'
    and p.level_id is not null
    and p.player is not null
    and p.player !~* '^(test|ic_)' and p.player !~* 'zeyd'
    and not exists (select 1 from public.excluded_players x where lower(x.player) = lower(btrim(p.player)))
    and not exists (select 1 from public.excluded_devices d where d.device_id = p.device_id)
)
select level_id,
       level_version,
       count(distinct player_key)                                              as players,
       count(*) filter (where attempt = 1)                                     as first_tries,
       count(*) filter (where attempt = 1 and result = 'win')                  as first_wins,
       round((count(*) filter (where attempt = 1 and result = 'win'))::numeric
             / nullif(count(*) filter (where attempt = 1), 0), 4)             as first_win_rate,
       percentile_cont(0.1) within group (order by dur) filter (where result = 'win' and dur > 0) as win_p10_s,
       percentile_cont(0.5) within group (order by dur) filter (where result = 'win' and dur > 0) as win_p50_s
from a
group by level_id, level_version;

-- Yalnız sunucu anahtarı okur (Supabase yeni görünümlere o role okuma iznini varsayılan olarak verir); anon ve authenticated kapalı.
revoke all on public.v_level_facts from anon, authenticated;
