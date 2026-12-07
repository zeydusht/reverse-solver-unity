using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using ReverseSolver.Core;
using ReverseSolver.Core.Json;

namespace ReverseSolver.Core.Tests
{
    /* PM_135: the attempt log's format, its legacy view (v_moves) against MoveRow, the sample draw, the app session,
       the queue's size bound and the live keys. */
    public class Pm135LogTests
    {
        [Test]
        public void Event_drops_trailing_nulls_and_rounds()
        {
            var log = new EventLog();
            log.Add(0, "start", -1, null, null, null, null, null, EventLog.Guide.Free, 0, 38);
            log.Add(1830, "jam", 5, "R", 0.6249f, 0.405f, 0.8449, 190.4, EventLog.Guide.Lesson, 1830, 37, null, null, "flick");
            log.Add(2000, "hint_on", 3, "U", null, null, null, null, EventLog.Guide.Hint);
            Assert.AreEqual("[[0,\"start\",-1,null,null,null,null,null,0,0,38],[1830,\"jam\",5,\"R\",0.62,0.41,0.84,190.4,1,1830,37,null,null,\"flick\"],[2000,\"hint_on\",3,\"U\",null,null,null,null,2]]", log.Json());
            Assert.AreEqual(3, log.Count);
            Assert.AreEqual(JsonKind.Array, JsonReader.Parse(log.Json()).Kind);
        }

        [Test]
        public void Escapes_and_caps()
        {
            var log = new EventLog();
            log.Add(1, "lesson_step", -1, "a\"b", null, null, 1, 0, EventLog.Guide.Lesson);
            Assert.AreEqual("a\"b", JsonReader.Parse(log.Json()).Items.First().Items.ElementAt(3).AsString);
            log.Clear();
            for (int i = 0; i < EventLog.MaxEvents + 5; i++) log.Add(i, "touch", 1, null, null, null, null, null, EventLog.Guide.Free);
            Assert.AreEqual(EventLog.MaxEvents, log.Count);
            Assert.AreEqual(5, log.Dropped);
        }

        /* v_moves (docs/sql/023) in C#: the legacy kinds in order, move_no from 0, the columns from their places. */
        static List<Dictionary<string, string>> VMoves(string events)
        {
            var list = new List<Dictionary<string, string>>();
            int no = 0;
            foreach (var e in JsonReader.Parse(events).Items)
            {
                var a = e.Items.ToList();
                string At(int i) => i < a.Count && a[i].Kind != JsonKind.Null ? (a[i].Kind == JsonKind.String ? a[i].AsString : ((long)a[i].AsNumber).ToString()) : null;
                if (!EventLog.Legacy.Contains(At(1))) continue;
                list.Add(new Dictionary<string, string>
                {
                    ["move_no"] = (no++).ToString(), ["kind"] = At(1), ["piece"] = At(2), ["dir"] = At(3), ["t_ms"] = At(0),
                    ["think_ms"] = At(9), ["time_left"] = At(10), ["fuses"] = At(11) ?? "", ["hold_ms"] = At(12), ["input"] = At(13)
                });
            }
            return list;
        }

        static Dictionary<string, string> Row(string json)
        {
            var d = new Dictionary<string, string>();
            foreach (var m in JsonReader.Parse(json).Members)
                d[m.Key] = m.Value.Kind == JsonKind.Null ? null : m.Value.Kind == JsonKind.String ? m.Value.AsString : ((long)m.Value.AsNumber).ToString();
            return d;
        }

        [Test]
        public void Legacy_view_equals_moves_rows()
        {
            var log = new EventLog();
            var rows = new List<string>();
            var rng = new Mulberry32(135);
            string[] kinds = { "touch", "exit", "jam", "tut", "scissors", "wand", "hammer", "clock", "pause", "resume", "hide", "show" };
            string[] extra = { "cancel", "hint_on", "hint_off", "assist_on", "assist_off", "lesson_step", "hammer_reject", "wand_region", "chain_break" };
            int no = 0, t = 0;
            void Both(string kind, int piece, string dir, int think, int left, string fuses, int? hold, string input)
            {
                int n = kind == "start" ? 0 : ++no;
                rows.Add(MoveRow.Json("r1", "P", "S01", 3, 2, n, kind, piece, dir, t, think, left, fuses, hold, input));
                log.Add(t, kind, piece, dir, .5f, .5f, 1.2, 300, EventLog.Guide.Free, think, left, fuses, hold, input);
            }
            Both("start", -1, null, 0, 60, "", null, null);
            for (int i = 0; i < 200; i++)
            {
                t += 100 + (int)(rng.NextDouble() * 900);
                if (rng.NextDouble() < .3) { log.Add(t, extra[i % extra.Length], 2, null, null, null, 1, null, EventLog.Guide.Hint); continue; }
                string k = kinds[(int)(rng.NextDouble() * kinds.Length)];
                Both(k, k == "pause" || k == "hide" ? -1 : (int)(rng.NextDouble() * 12), k == "exit" || k == "jam" ? "L" : null,
                     (int)(rng.NextDouble() * 5000), 60 - t / 1000, i % 3 == 0 ? "4:2;7:1" : "", k == "touch" ? 140 : (int?)null, k == "exit" ? "flick" : null);
            }
            Both("quit", -1, null, 10, 1, "", null, null);
            var view = VMoves(log.Json());
            Assert.AreEqual(rows.Count, view.Count);
            for (int i = 0; i < rows.Count; i++)
            {
                var m = Row(rows[i]);
                foreach (var col in view[i].Keys)
                    Assert.AreEqual(m.TryGetValue(col, out var v) ? v : null, view[i][col], $"row {i} {col}");
            }
        }

        [Test]
        public void Attempt_row_has_every_column_and_null_events_outside_the_sample()
        {
            TelemetryMeta.Current = new TelemetryMeta { Cohort = "sl1", DeviceId = "D", Platform = "ios", AppVersion = "1.0" };
            string with = AttemptLogRow.Json("r", "P", "s", "v1", "S01", 2, 1, 1, "win", 30, 390, 844, 61.25, "[[0,\"start\",-1]]", 1, false);
            string without = AttemptLogRow.Json("r", "P", "s", "v1", "S01", 2, 1, 1, "win", 30, 390, 844, 61.25, null, 1, false);
            var a = JsonReader.Parse(with); var b = JsonReader.Parse(without);
            CollectionAssert.AreEqual(a.Members.Select(m => m.Key).ToList(), b.Members.Select(m => m.Key).ToList());
            JsonNode Get(JsonNode o, string k) { o.TryGet(k, out var v); return v; }
            Assert.AreEqual(JsonKind.Array, Get(a, "events").Kind);
            Assert.AreEqual(JsonKind.Null, Get(b, "events").Kind);
            Assert.AreEqual("D", Get(a, "device_id").AsString);
            TelemetryMeta.Current = null;
        }

        [Test]
        public void Sample_draw_is_once_per_player()
        {
            var store = new MemoryStore();
            int calls = 0;
            double d1 = DetailSample.Draw(store, () => { calls++; return .42; });
            double d2 = DetailSample.Draw(store, () => { calls++; return .99; });
            Assert.AreEqual(.42, d1); Assert.AreEqual(.42, d2); Assert.AreEqual(1, calls);
            Assert.IsTrue(DetailSample.In(.42, 1.0));
            Assert.IsTrue(DetailSample.In(.42, .5));
            Assert.IsFalse(DetailSample.In(.42, .4));
            Assert.IsFalse(DetailSample.In(0, 0));
        }

        [Test]
        public void App_session_renews_only_after_30_minutes_away()
        {
            int n = 0;
            var s = new AppSession(() => "s" + (++n));
            Assert.AreEqual("s1", s.Id);
            s.Visibility(false, 100); Assert.IsFalse(s.Visibility(true, 100 + 29 * 60)); Assert.AreEqual("s1", s.Id);
            s.Visibility(false, 5000); Assert.IsTrue(s.Visibility(true, 5000 + 30 * 60 + 1)); Assert.AreEqual("s2", s.Id);
            Assert.IsFalse(s.Visibility(true, 99999)); Assert.AreEqual(2, s.Count);
        }

        [Test]
        public void Queue_size_bound_drops_the_oldest_and_survives_a_relaunch()
        {
            var store = new MemoryStore();
            var q = new TelemetryQueue(store, "attempts") { MaxBytes = 1000 };
            for (int i = 0; i < 10; i++) q.Add("r" + i, new string('x', 300));
            Assert.LessOrEqual(q.Bytes, 1000);
            Assert.AreEqual("r9", q.Rows.Last().Id);
            Assert.AreEqual(3, q.Rows.Count);
            var again = new TelemetryQueue(store, "attempts");
            CollectionAssert.AreEqual(q.Rows.Select(r => r.Id).ToList(), again.Rows.Select(r => r.Id).ToList());
            q.Add("r9", "dup");
            Assert.AreEqual(3, q.Rows.Count);   // a row_id goes once
        }

        [Test]
        public void Live_keys_default_and_parse()
        {
            var d = LiveConfig.Default;
            Assert.AreEqual(1.0, d.LogDetailRate); Assert.IsTrue(d.LogMovesLegacy);
            var c = LiveConfig.Parse("{\"log_detail_rate\":0.25,\"log_moves_legacy\":false}");
            Assert.AreEqual(.25, c.LogDetailRate); Assert.IsFalse(c.LogMovesLegacy);
            Assert.AreEqual(1.0, LiveConfig.Parse("{\"log_detail_rate\":1.5}").LogDetailRate);
            var round = LiveConfig.Parse(c.ToJson());
            Assert.AreEqual(.25, round.LogDetailRate); Assert.IsFalse(round.LogMovesLegacy);
        }
    }
}
