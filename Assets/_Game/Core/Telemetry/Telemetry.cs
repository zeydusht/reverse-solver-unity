using System;
using System.Collections.Generic;
using System.Linq;
using ReverseSolver.Core.Json;

namespace ReverseSolver.Core
{
    /* One row of the Supabase `plays` table, column for column. The web game
       wrote the first fifteen columns; client, level_version (docs/sql via
       Supabase/001), level_id and row_id (docs/sql/002) are the Unity additions. */
    public static class PlayRow
    {
        public static string Json(AttemptRecord r, string player, string session, string rowId)
        {
            var w = new JsonWriter().BeginObject()
                .Field("player", player)
                .Field("session", session)
                .Field("lv", r.LevelNumber)
                .Field("attempt", r.Attempt)
                .Field("result", r.Result == "win" && r.Continues > 0 ? "won_after_continue" : r.Result)
                .Field("dur", r.DurationSeconds)
                .Field("left_s", r.LeftSeconds)
                .Field("moves", r.Moves)
                .Field("jams", r.Jams)
                .Field("stars", r.Stars)
                .Field("load", r.Load)
                .Field("b_scissors", r.Scissors)
                .Field("b_wand", r.Wand)
                .Field("b_hammer", r.Hammer)
                .Field("b_clock", r.Clock)
                .Field("client", r.Client)
                .Field("level_version", r.LevelVersion)
                .Field("level_id", r.LevelId)
                .Field("row_id", rowId);
            if (r.Fun.HasValue) w.Field("keyif", r.Fun.Value);
            TelemetryMeta.Plays(w);                                                 // cohort, platform, device_id, app_version (docs/sql/009)
            if (r.Hardness.HasValue) w.Field("zorluk_puani", r.Hardness.Value);   // docs/sql/007; only ZeydBot sessions     // docs/sql/004_keyif.sql; absent while AskFun is off
            return w.EndObject().ToString();
        }
    }

    /* Rows waiting to be sent, kept in the store so a reload or a dropped
       connection loses nothing (as the web game's queue). Each row carries
       its row_id for life, so a retry can never become a second row.
       Bounded: past Max the oldest rows go. A row the server rejects (4xx)
       is set aside so it cannot block the rows behind it. */
    public sealed class TelemetryQueue
    {
        public const int Max = 500, MaxParked = 100;
        readonly string Key, ParkedKey;

        public sealed class Entry { public string Id; public string Row; }

        readonly IKeyValueStore _store;
        readonly List<Entry> _rows = new List<Entry>();
        readonly List<Entry> _parked = new List<Entry>();

        public IReadOnlyList<Entry> Rows => _rows;
        public int Parked => _parked.Count;
        public int Dropped { get; private set; }
        /* PM_135: a size bound too (chars of the rows; 0: none): past it the oldest rows go. */
        public int MaxBytes { get; set; }
        public int Bytes { get { int n = 0; foreach (var e in _rows) n += e.Row.Length; return n; } }

        /* name: "queue" for the plays rows; another name keeps another table's rows apart (ZeydBot moves). */
        public TelemetryQueue(IKeyValueStore store, string name = "queue")
        {
            _store = store;
            Key = SaveData.Key(name);
            ParkedKey = SaveData.Key(name + ".parked");
            Read(Key, _rows);
            Read(ParkedKey, _parked);
        }

        public void Add(string id, string rowJson)
        {
            if (_rows.Exists(e => e.Id == id)) return;
            _rows.Add(new Entry { Id = id, Row = rowJson });
            while (_rows.Count > Max) { _rows.RemoveAt(0); Dropped++; }
            if (MaxBytes > 0) { int bytes = Bytes; while (_rows.Count > 1 && bytes > MaxBytes) { bytes -= _rows[0].Row.Length; _rows.RemoveAt(0); Dropped++; } }
            Persist();
        }

        public bool Remove(string id)
        {
            int n = _rows.RemoveAll(e => e.Id == id);
            if (n > 0) Persist();
            return n > 0;
        }

        public List<Entry> Take(int count) => _rows.GetRange(0, Math.Min(count, _rows.Count));

        public void Accept(IEnumerable<Entry> sent)
        {
            foreach (var e in sent) _rows.RemoveAll(r => r.Id == e.Id);
            Persist();
        }

        public void Park(IEnumerable<Entry> rejected)
        {
            foreach (var e in rejected)
            {
                _rows.RemoveAll(r => r.Id == e.Id);
                _parked.Add(e);
            }
            while (_parked.Count > MaxParked) _parked.RemoveAt(0);
            Persist();
        }

        void Persist()
        {
            _store.Set(Key, Write(_rows));
            _store.Set(ParkedKey, Write(_parked));
            _store.Save();
        }

        static string Write(List<Entry> list)
        {
            var w = new JsonWriter().BeginArray();
            foreach (var e in list) w.BeginObject().Field("id", e.Id).Field("row", e.Row).EndObject();
            return w.EndArray().ToString();
        }

        void Read(string key, List<Entry> into)
        {
            string raw = _store.Get(key);
            if (string.IsNullOrEmpty(raw)) return;
            try
            {
                var a = JsonReader.Parse(raw);
                if (a.Kind != JsonKind.Array) return;
                foreach (var n in a.Items)
                    if (n.TryGet("id", out var id) && id.Kind == JsonKind.String &&
                        n.TryGet("row", out var row) && row.Kind == JsonKind.String)
                        into.Add(new Entry { Id = id.AsString, Row = row.AsString });
            }
            catch (JsonException) { into.Clear(); }
        }
    }

    /* HTTP as the sender sees it. Status 0 means no response (offline, CORS, timeout). */
    public interface ITelemetryTransport
    {
        void Post(string url, IReadOnlyDictionary<string, string> headers, string body, Action<int> done);
    }

    /* Sends queued rows to Supabase's REST endpoint in batches of 25, one
       request at a time, like the web game. It does nothing at all unless it
       is enabled with a transport: the build ships with sending off until the
       SQL for the new columns has been run (PRODUCT.md, M5-pre).

         2xx           rows leave the queue
         0 / 5xx / 429 rows stay, sent again later with the same row_id
         other 4xx     rows are set aside (Parked) so the queue keeps moving

       Duplicates: POST ...?on_conflict=row_id with
       Prefer: resolution=ignore-duplicates, so a row that did reach the
       server before a retry is ignored there. */
    public sealed class TelemetrySender
    {
        public const int Batch = 25;

        readonly TelemetryQueue _queue;
        readonly ITelemetryTransport _transport;
        readonly string _url;
        readonly Dictionary<string, string> _headers;

        readonly bool _single;

        public bool Enabled { get; }
        public bool Busy { get; private set; }
        /* Called when a successful send has emptied the queue (the ratings wait for their rows). */
        public Action Drained;
        public int Calls { get; private set; }
        public int Sent { get; private set; }
        public int LastStatus { get; private set; } = -1;

        public TelemetrySender(TelemetryQueue queue, ITelemetryTransport transport, string supabaseUrl, string anonKey, bool enabled,
                               string table = "plays?on_conflict=row_id")
        {
            _queue = queue;
            _transport = transport;
            Enabled = enabled && transport != null && !string.IsNullOrEmpty(supabaseUrl) && !string.IsNullOrEmpty(anonKey);
            // accept either the project URL or the full REST endpoint (web LOG.flush)
            string baseUrl = (supabaseUrl ?? "").Trim().TrimEnd('/');
            if (baseUrl.EndsWith("/rest/v1")) baseUrl = baseUrl.Substring(0, baseUrl.Length - "/rest/v1".Length);
            _url = baseUrl + "/rest/v1/" + table;
            _single = table.StartsWith("rpc/");     // a function call takes one object, not an array of rows
            _headers = new Dictionary<string, string>
            {
                ["Content-Type"] = "application/json",
                ["apikey"] = anonKey ?? "",
                ["Authorization"] = "Bearer " + anonKey,
                ["Prefer"] = _single ? "return=minimal" : "resolution=ignore-duplicates,return=minimal"
            };
        }

        public string Url => _url;

        static List<TelemetryQueue.Entry> SameKeys(List<TelemetryQueue.Entry> rows)
        {
            if (rows.Count <= 1) return rows;
            string Keys(string row) => string.Join(",", JsonReader.Parse(row).Members.Select(m => m.Key));
            string first = Keys(rows[0].Row);
            int n = 1;
            while (n < rows.Count && Keys(rows[n].Row) == first) n++;
            return rows.GetRange(0, n);
        }

        /* Sends the next batch if there is one; continues until the queue is
           empty or a request fails. Safe to call often. */
        public void Flush()
        {
            if (!Enabled || Busy || _queue.Rows.Count == 0) return;
            // PostgREST refuses a bulk insert whose rows do not share their keys (a touch row has hold_ms, a pause row
            // not; an answered row has zorluk_puani): a batch is the run of rows with the same keys as the first
            var batch = _single ? _queue.Take(1) : SameKeys(_queue.Take(Batch));
            string body;
            if (_single) body = batch[0].Row;
            else
            {
                var w = new JsonWriter().BeginArray();
                foreach (var e in batch) w.Raw(e.Row);
                body = w.EndArray().ToString();
            }
            Busy = true;
            Calls++;
            _transport.Post(_url, _headers, body, status =>
            {
                Busy = false;
                LastStatus = status;
                if (status >= 200 && status < 300)
                {
                    _queue.Accept(batch);
                    Sent += batch.Count;
                    if (_queue.Rows.Count == 0) Drained?.Invoke();
                    Flush();
                }
                else if (status >= 400 && status < 500 && status != 408 && status != 429)
                {
                    _queue.Park(batch);
                    Flush();
                }
                // 0, 408, 429, 5xx: keep the rows; the next Flush retries them
            });
        }
    }
}
