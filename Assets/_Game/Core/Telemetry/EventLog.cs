using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using ReverseSolver.Core.Json;

namespace ReverseSolver.Core
{
    /* PM_135 §1: one attempt, one row of `attempt_logs` (docs/sql/023): the attempt's events in one compact array
       instead of one `moves` row each (~290 bytes). An event is a short array (docs/veri/OLAY_SOZLUGU.md):

         [t_ms, kind, piece, dir, x, y, a, b, g, think_ms, time_left, fuses, hold_ms, input]

       t_ms from the attempt's start; kind as in `moves` plus the new ones (cancel, hint_on/off, assist_on/off,
       lesson_step, hammer_reject, wand_region, chain_break); piece (-1: none); dir L/R/U/D or null; x, y the press on
       the board, 0-1 with two decimals (null: no press); a, b by kind; g the guide flag (Guide); then the `moves`
       columns kept as they were (think_ms, time_left, fuses "piece:n;…", hold_ms of a touch, input flick/drag).
       Trailing nulls are dropped. The view v_moves opens the legacy kinds back into `moves`' columns. */
    public sealed class EventLog
    {
        /* g: who led the move. */
        public enum Guide { Free = 0, Lesson = 1, Hint = 2, Assist = 3, Practice = 4 }

        public const int MaxEvents = 3000;
        /* The kinds that are `moves` rows too (v_moves); move_no counts these. */
        public static readonly HashSet<string> Legacy = new HashSet<string>
            { "start", "touch", "exit", "jam", "tut", "hammer", "scissors", "wand", "clock", "pause", "resume", "hide", "show", "quit" };

        readonly StringBuilder _sb = new StringBuilder(2048);
        public int Count { get; private set; }
        public int Dropped { get; private set; }

        public void Clear() { _sb.Length = 0; Count = 0; Dropped = 0; }

        public void Add(int tMs, string kind, int piece, string dir, float? x, float? y, double? a, double? b, Guide g,
                        int? thinkMs = null, int? timeLeft = null, string fuses = null, int? holdMs = null, string input = null)
        {
            if (Count >= MaxEvents) { Dropped++; return; }
            var items = new List<string>(14)
            {
                tMs.ToString(CultureInfo.InvariantCulture), Str(kind), piece.ToString(CultureInfo.InvariantCulture), Str(dir),
                Num(x), Num(y), Num(a), Num(b), ((int)g).ToString(CultureInfo.InvariantCulture),
                Int(thinkMs), Int(timeLeft), Str(string.IsNullOrEmpty(fuses) ? null : fuses), Int(holdMs), Str(input)
            };
            int n = items.Count;
            while (n > 9 && items[n - 1] == "null") n--;
            if (Count > 0) _sb.Append(',');
            _sb.Append('[');
            for (int i = 0; i < n; i++) { if (i > 0) _sb.Append(','); _sb.Append(items[i]); }
            _sb.Append(']');
            Count++;
        }

        /* The events as a JSON array. */
        public string Json() => "[" + _sb + "]";

        static string Int(int? v) => v.HasValue ? v.Value.ToString(CultureInfo.InvariantCulture) : "null";
        static string Num(double? v)
        {
            if (!v.HasValue || double.IsNaN(v.Value) || double.IsInfinity(v.Value)) return "null";
            double r = Math.Round(v.Value, 2);
            return r.ToString("0.##", CultureInfo.InvariantCulture);
        }
        static string Num(float? v) => v.HasValue ? Num((double)v.Value) : "null";
        static string Str(string s)
        {
            if (s == null) return "null";
            var w = new JsonWriter().BeginArray().Value(s).EndArray().ToString();   // the writer's own escaping
            return w.Substring(1, w.Length - 2);
        }
    }

    /* PM_135 §1: the `attempt_logs` row. Every column every time (PostgREST batches rows with the same keys); events
       null when the player is not in the detailed sample (log_detail_rate, §3). */
    public static class AttemptLogRow
    {
        public static string Json(string rowId, string player, string sessionId, string contentVersion, string levelId, int levelVersion,
                                  int lv, int attempt, string result, int dur, int screenW, int screenH, double cellPt, string eventsJson,
                                  int events, bool open)
        {
            var m = TelemetryMeta.Current;
            var w = new JsonWriter().BeginObject()
                .Field("row_id", rowId).Field("player", player).Field("device_id", m?.DeviceId).Field("session_id", sessionId)
                .Field("cohort", m?.Cohort).Field("platform", m?.Platform).Field("app_version", m?.AppVersion)
                .Field("content_version", contentVersion ?? "").Field("level_id", levelId).Field("level_version", levelVersion)
                .Field("lv", lv).Field("attempt", attempt).Field("result", result).Field("dur", dur)
                .Field("screen_w", screenW).Field("screen_h", screenH).Field("cell_pt", Math.Round(cellPt, 1))
                .Field("n_events", events).Field("open", open);
            w.Key("events");
            if (eventsJson != null) w.Raw(eventsJson); else w.Null();
            return w.EndObject().ToString();
        }
    }

    /* PM_135 §3: the detailed sample. One draw per player (kept on the device): the player always or never sends the
       events, for any rate. */
    public static class DetailSample
    {
        public const string Key = "rs_detail_draw";
        public static double Draw(IKeyValueStore store, Func<double> random)
        {
            string raw = store.Get(Key);
            if (raw != null && double.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture, out double d)) return d;
            d = random();
            store.Set(Key, d.ToString("R", CultureInfo.InvariantCulture));
            store.Save();
            return d;
        }
        public static bool In(double draw, double rate) => rate >= 1 || draw < rate;
    }

    /* PM_135 §2: the app session: a new id on every launch and after 30 minutes in the background. */
    public sealed class AppSession
    {
        public const double GapSeconds = 30 * 60;
        readonly Func<string> _newId;
        double _hiddenAt = -1;
        public string Id { get; private set; }
        public int Count { get; private set; }
        public AppSession(Func<string> newId) { _newId = newId; Renew(); }
        void Renew() { Id = _newId(); Count++; }
        /* now in seconds (any clock that runs in the background); true: a new session began. */
        public bool Visibility(bool visible, double now)
        {
            if (!visible) { _hiddenAt = now; return false; }
            bool renew = _hiddenAt >= 0 && now - _hiddenAt > GapSeconds;
            _hiddenAt = -1;
            if (renew) Renew();
            return renew;
        }
    }
}
