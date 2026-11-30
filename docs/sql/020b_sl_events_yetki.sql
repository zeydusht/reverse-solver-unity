-- 020b: oyunun "ayni row_id varsa atla" gonderimi icin yetki duzeltmesi (PM, 27 Kasim 2026; Zeyd onayi).
-- 019 ve 020'den SONRA uygulanir.
--
-- Oyun satirlari soyle gonderir: POST <tablo>?on_conflict=row_id, Prefer: resolution=ignore-duplicates
-- (Assets/_Game/Core/Telemetry/Telemetry.cs, TelemetrySender). PostgreSQL bunu INSERT ... ON CONFLICT (row_id) DO NOTHING
-- olarak calistirir ve iki sey ister:
--   a) cakisma sutununu (row_id) okuma izni,
--   b) yeni satirin bir OKUMA (select) kuralindan gecmesi; okuma kurali yoksa "new row violates row-level security policy".
-- 019 sl_events'e yalniz ekleme verdi (ikisi de yok). 016 continue_events'e yalniz (a)'yi verdi.
-- Ikisinde de oyunun her gonderimi reddedilirdi, oyun da satirlari kenara ayirirdi (4xx -> Parked):
-- soft launch olaylari ve devam (R1) kayitlari hic kaydolmazdi. Yerelde PostgreSQL 16'da gosterildi (sqltest/test_yetki.sql).
--
-- Cozum: anon'a yalniz row_id sutununu okuma izni + okuma kurali. Disaridan okunabilen tek sey row_id (rastgele 32 haneli
-- kod) ve satir sayisi; cihaz, oyuncu, gelir okunamaz. (plays ise zaten butun sutunlariyla disariya acik.)
grant select (row_id) on public.sl_events to anon;
drop policy if exists sl_events_anon_select_row_id on public.sl_events;
create policy sl_events_anon_select_row_id on public.sl_events for select to anon using (true);

grant select (row_id) on public.continue_events to anon;
drop policy if exists continue_events_anon_select_row_id on public.continue_events;
create policy continue_events_anon_select_row_id on public.continue_events for select to anon using (true);

-- authenticated rolu oyunda kullanilmiyor (oyun yalniz anon anahtariyla yazar): Supabase'in yeni tablolara verdigi
-- varsayilan tam yetki (TRUNCATE dahil) sl_events'ten kaldirildi. Tahmin tablosunun sayaci da disariya kapali.
revoke all on public.sl_events from authenticated;
revoke all on sequence public.player_predictions_id_seq from anon, authenticated;
