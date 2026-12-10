using System.Collections.Generic;
using System.Globalization;
using System.Text;
using UnityEngine;

namespace ReverseSolver.Presentation
{
    /* PM_136 §1: where a frame's time goes. Named parts of the game's own work (the save, the telemetry, the menu's
       build, the corridor, ...) add their milliseconds to the frame they run in; the transition meter takes them with
       each frame's length, so the longest frame of a transition says what ran in it. Always on: a Stopwatch read is
       nanoseconds and the table is reused. */
    public static class Cost136
    {
        static readonly System.Diagnostics.Stopwatch Clock = System.Diagnostics.Stopwatch.StartNew();
        static Dictionary<string, double> _now = new Dictionary<string, double>(32), _last = new Dictionary<string, double>(32);
        static readonly Dictionary<string, int> _calls = new Dictionary<string, int>(32);
        static readonly Dictionary<string, int> _lastCalls = new Dictionary<string, int>(32);
        public static double Ms => Clock.Elapsed.TotalMilliseconds;

        public struct Scope : System.IDisposable
        {
            internal string Name; internal double T0; internal int G0;
            public void Dispose()
            {
                if (Name == null) return;
                Add(Name, Ms - T0);
                if (System.GC.CollectionCount(0) != G0) Add("gc@" + Name, 0);   // a collection ran inside this part
            }
        }

        /* using (Cost136.Of("save")) { ... } */
        public static Scope Of(string name) => new Scope { Name = name, T0 = Ms, G0 = System.GC.CollectionCount(0) };

        /* PM_139 §4: something that happened in this frame (a page's first draw, a warm-up), shown in the frame's "top"
           whatever it cost. */
        public static void Mark(string name) => Add("!" + name, 0);

        public static void Add(string name, double ms)
        {
            _now[name] = (_now.TryGetValue(name, out var t) ? t : 0) + ms;
            _calls[name] = (_calls.TryGetValue(name, out var n) ? n : 0) + 1;
        }

        /* The parts since the last call (the frame just measured): kept until the next call. */
        public static IReadOnlyDictionary<string, double> TakeFrame(out IReadOnlyDictionary<string, int> calls)
        {
            var t = _last; _last = _now; _now = t; _now.Clear();
            _lastCalls.Clear();
            foreach (var kv in _calls) _lastCalls[kv.Key] = kv.Value;
            _calls.Clear();
            calls = _lastCalls;
            return _last;
        }
    }

    /* PM_136 §1.1, §1.5: one transition's frames, from the tap to 1 s after the transition is over (a 12 s cap). The
       frame's length is Time.unscaledDeltaTime read at the top of the next Update, with the parts that ran between
       the two reads (Cost136). At the end: "[gecis] {json}" in the console with &perf=1, and the result for the perf
       event (flow, longest frame, frames over 20 and 33 ms). */
    public sealed class TransitionMeter136
    {
        public const float After = 1f, Cap = 12f;
        public static float SlowMs;   // PM_137: &perf=1 sets 50
        public struct Frame { public float Ms; public string Top; public int Gc; public float Cpu, Gpu, Rt; }
        public sealed class Result
        {
            public string Flow; public int Frames; public float MaxMs; public int Over20, Over33, Gc; public string MaxTop; public float Seconds;
            public float Cpu = -1, Gpu = -1, Rt = -1;   // PM_139 §4: the engine's own longest (FrameTimingManager, iOS), -1: none
            public string Json()
            {
                var inv = CultureInfo.InvariantCulture;
                return new StringBuilder(160).Append("{\"flow\":\"").Append(Flow).Append("\",\"frames\":").Append(Frames)
                    .Append(",\"max_ms\":").Append(Mathf.RoundToInt(MaxMs)).Append(",\"over20\":").Append(Over20).Append(",\"over33\":").Append(Over33)
                    .Append(",\"gc\":").Append(Gc).Append(",\"s\":").Append(Seconds.ToString("0.0", inv))
                    .Append(",\"top\":\"").Append((MaxTop ?? "").Replace("\"", "'")).Append('"')
                    .Append(Cpu >= 0 ? ",\"cpu\":" + Mathf.RoundToInt(Cpu) + ",\"gpu\":" + Mathf.RoundToInt(Gpu) + ",\"rt\":" + Mathf.RoundToInt(Rt) : "")
                    .Append('}').ToString();
            }
        }

        string _flow;
        float _start, _doneAt = -1;
        readonly List<Frame> _frames = new List<Frame>(256);
        readonly List<float> _ms = new List<float>(256);
        int _gcLast = System.GC.CollectionCount(0);
        bool _skipFirst;
        static readonly FrameTiming[] _timing = new FrameTiming[1];
        public bool Open => _flow != null;
        public string Flow => _flow;
        public System.Action<Result> Finished;
        public static readonly List<Result> Recent = new List<Result>();   // tests and the overlay

        /* A tap starts a transition; an open one ends first (its own result). */
        public void Begin(string flow) => Begin(flow, Time.unscaledTime);
        public void Begin(string flow, float now)
        {
            if (_flow != null) Finish(now);
            _flow = flow; _start = now; _doneAt = -1; _frames.Clear();
            _skipFirst = false;
        }

        public void Rename(string flow) { if (_flow != null) _flow = flow; }
        public bool Ending => _flow != null && _doneAt >= 0;

        /* WebGL: the engine's frame clock is read when its frame callback runs, and that can be late in one display
           frame and early in the next: a 30 ms frame then a 3 ms one, both shown on time (the page's own frame
           timestamps say 16.7 + 16.7). Such a pair counts as two frames of their mean. A real slow frame is not
           followed by a short one, so it stays. */
        public static void Fold(List<float> ms)
        {
            for (int i = 0; i + 1 < ms.Count; i++)
                if (ms[i] > 20 && ms[i + 1] < 13 && ms[i] + ms[i + 1] < 38) { float m = (ms[i] + ms[i + 1]) / 2; ms[i] = ms[i + 1] = m; i++; }
        }

        /* The transition is over on screen; the frames go on for 1 s more. */
        public void Done(float delay = 0) => DoneAt(Time.unscaledTime + delay);
        public void DoneAt(float at)
        {
            if (_flow == null) return;
            if (_doneAt < 0 || at > _doneAt) _doneAt = at;
        }

        /* The top of every Update: the last frame's length and its parts. */
        public void Tick() => Tick(Time.unscaledDeltaTime * 1000f, Time.unscaledTime);
        public void Tick(float ms, float now)
        {
            var parts = Cost136.TakeFrame(out var calls);
            int gc = System.GC.CollectionCount(0); int gcNew = gc - _gcLast; _gcLast = gc;
            // PM_137: a long frame with no transition (a level's play): its parts in the log (&perf=1), so a frame the
            // page saw long can be told from one the game spent (the tester's "hamle" frames)
            if (_flow == null)
            {
                if (SlowMs > 0 && ms > SlowMs && !_skipFirst)
                {
                    var sb = new StringBuilder(96);
                    var list = new List<KeyValuePair<string, double>>(parts);
                    list.Sort((a, b) => b.Value.CompareTo(a.Value));
                    for (int i = 0; i < list.Count && i < 5 && list[i].Value >= .5; i++)
                        sb.Append(i > 0 ? ", " : "").Append(list[i].Key).Append(' ').Append(list[i].Value.ToString("0.0", CultureInfo.InvariantCulture));
                    if (gcNew > 0) sb.Append(sb.Length > 0 ? ", " : "").Append("GC×").Append(gcNew);
                    Debug.Log($"[perf] slow frame {ms.ToString("0", CultureInfo.InvariantCulture)} ms: {sb}");
                }
                return;
            }
            if (_skipFirst) { _skipFirst = false; return; }
            string top = null;
            // PM_139 §4: the engine's own times (iOS with frame timing stats on: the CPU's main and render threads, the
            // GPU), a frame or two behind; the transition keeps their longest
            float cpu = -1, gpu = -1, rt = -1;
            if (FrameTimingManager.IsFeatureEnabled())
            {
                FrameTimingManager.CaptureFrameTimings();
                if (FrameTimingManager.GetLatestTimings(1, _timing) > 0)
                { cpu = (float)_timing[0].cpuMainThreadFrameTime; gpu = (float)_timing[0].gpuFrameTime; rt = (float)_timing[0].cpuRenderThreadFrameTime; }
            }
            if (ms > 20 || gcNew > 0)
            {
                var sb = new StringBuilder(96);
                var list = new List<KeyValuePair<string, double>>(parts);
                list.Sort((a, b) => b.Value.CompareTo(a.Value));
                int named = 0;
                for (int i = 0; i < list.Count && i < (SlowMs > 0 ? 10 : 5); i++)   // PM_138: the parts of a part with &perf=1
                {
                    if (list[i].Value < .5) break;
                    if (sb.Length > 0) sb.Append(", ");
                    sb.Append(list[i].Key).Append(' ').Append(list[i].Value.ToString("0.0", CultureInfo.InvariantCulture));
                    if (calls.TryGetValue(list[i].Key, out int n) && n > 1) sb.Append('×').Append(n);
                    named++;
                }
                // PM_139 §4 (14's perf rows: every "top" empty): no part of the game's own took half a millisecond in this
                // frame: say so with its code's whole time ("kod 0.4 ms": the frame went to the engine, the GPU or the page)
                if (named == 0)
                {
                    double code = (parts.TryGetValue("update", out var u) ? u : 0) + (parts.TryGetValue("late", out var lt) ? lt : 0);
                    sb.Append("kod ").Append(code.ToString("0.0", CultureInfo.InvariantCulture)).Append(" ms");
                }
                // and what happened in it (a page's first draw, a warm-up)
                foreach (var kv in parts) if (kv.Key.Length > 1 && kv.Key[0] == '!') sb.Append(", ").Append(kv.Key, 1, kv.Key.Length - 1);
                if (cpu >= 0) sb.Append(", cpu ").Append(cpu.ToString("0", CultureInfo.InvariantCulture)).Append(" gpu ").Append(gpu.ToString("0", CultureInfo.InvariantCulture));
                if (gcNew > 0) sb.Append(sb.Length > 0 ? ", " : "").Append("GC×").Append(gcNew);
                string inner = null;   // the innermost part the collection ran in (the shortest of them)
                foreach (var kv in list)
                    if (kv.Key.StartsWith("gc@") && (inner == null || parts.TryGetValue(kv.Key.Substring(3), out var a) && parts.TryGetValue(inner, out var b) && a < b)) inner = kv.Key.Substring(3);
                if (inner != null) sb.Append(" in ").Append(inner);
                top = sb.ToString();
            }
            _frames.Add(new Frame { Ms = ms, Top = top, Gc = gcNew, Cpu = cpu, Gpu = gpu, Rt = rt });
            if (_doneAt >= 0 && now >= _doneAt + After || now - _start >= Cap) Finish(now);
        }

        public void Finish() => Finish(Time.unscaledTime);
        public void Finish(float now)
        {
            if (_flow == null) return;
            var r = new Result { Flow = _flow, Frames = _frames.Count, Seconds = now - _start };
            _ms.Clear(); foreach (var f in _frames) _ms.Add(f.Ms);
            Fold(_ms);
            for (int i = 0; i < _frames.Count; i++)
            {
                var f = _frames[i]; f.Ms = _ms[i]; _frames[i] = f;
                if (f.Ms > 20) r.Over20++;
                if (f.Ms > 33) r.Over33++;
                r.Gc += f.Gc;
                if (f.Ms > r.MaxMs) { r.MaxMs = f.Ms; r.MaxTop = f.Top; }
                if (f.Cpu >= 0) { r.Cpu = Mathf.Max(r.Cpu, f.Cpu); r.Gpu = Mathf.Max(r.Gpu, f.Gpu); r.Rt = Mathf.Max(r.Rt, f.Rt); }
            }
            _flow = null; _doneAt = -1;
            Recent.Add(r); if (Recent.Count > 40) Recent.RemoveAt(0);
            if (Host.Current != null && Host.Current.Query("perf") == "1")
            {
                var sb = new StringBuilder(512).Append("[gecis] ").Append(r.Json());
                // the frames over 20 ms with their parts (the report's "what ran")
                int k = 0;
                foreach (var f in _frames) if (f.Ms > 20 && k++ < 8) sb.Append(" | ").Append(f.Ms.ToString("0", CultureInfo.InvariantCulture)).Append(" ms: ").Append(f.Top);
                Debug.Log(sb.ToString());
            }
            Finished?.Invoke(r);
        }
    }

    /* PM_136 §1.5: the small corner readout (the version line tapped 5 times in Settings, or &fps=1): the frames per
       second and the longest frame of the last 2 s. Lives outside the world (no rebuild touches it). */
    public sealed class FpsOverlay136
    {
        public const string Key = "rs_fps136";
        readonly TextView _text;
        readonly float[] _ms = new float[240];
        readonly float[] _at = new float[240];
        readonly List<float> _last = new List<float>(240);
        int _n, _head;
        float _shownAt;

        public FpsOverlay136(Transform parent, int order)
        {
            _text = TextView.Create(parent, "fps136", "-- FPS", 12, Palette.Cream, true, TMPro.TextAlignmentOptions.Right, order).Outline(Palette.Navy, .3f);
        }

        public static bool Saved { get => PlayerPrefs.GetInt(Key, 0) == 1; set { PlayerPrefs.SetInt(Key, value ? 1 : 0); } }

        public void Tick(Vector2 screen, Vector4 safe)
        {
            float now = Time.unscaledTime, dt = Time.unscaledDeltaTime;
            _ms[_head] = dt * 1000f; _at[_head] = now; _head = (_head + 1) % _ms.Length; if (_n < _ms.Length) _n++;
            _text.transform.localPosition = Draw.W(screen.x - 8, safe.y + 6);
            if (now - _shownAt < .25f) return;
            _shownAt = now;
            int frames = 0; float worst = 0, sum = 0;
            _last.Clear();
            for (int i = 0; i < _n; i++)
            {
                int j = (_head - 1 - i + _ms.Length) % _ms.Length;
                if (now - _at[j] > 2f) break;
                frames++; sum += _ms[j]; _last.Add(_ms[j]);
            }
            _last.Reverse(); TransitionMeter136.Fold(_last);
            foreach (var m in _last) worst = Mathf.Max(worst, m);
            float fps = sum > 0 ? frames * 1000f / sum : 0;
            // the last transition's longest frame stays until the next one (the 2 s line has moved on by the time it is read)
            var recent = TransitionMeter136.Recent;
            var last = recent.Count > 0 ? recent[recent.Count - 1] : null;
            _text.Text = last == null ? $"{fps:0} FPS\n{worst:0} ms" : $"{fps:0} FPS\n{worst:0} ms\n{last.Flow} {last.MaxMs:0} ms";
        }

        public void Destroy() { if (_text != null) Object.Destroy(_text.gameObject); }
    }
}
