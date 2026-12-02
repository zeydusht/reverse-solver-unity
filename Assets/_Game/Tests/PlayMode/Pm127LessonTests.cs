using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using NUnit.Framework;
using ReverseSolver.Core;
using ReverseSolver.Presentation;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace ReverseSolver.PlayMode.Tests
{
    /* PM_127 §4: every lesson, every step, in the editor at 390 x 844 points and 3x (1170 x 2532 pixels), played with
       real touches (the mouse). Each step's frame is drawn four times (as is; box off; box and dark off; box and hand
       off) and checked:
         1 spill     no lit pixel off the board (or off the slot for a booster), the lesson's own UI aside
         2 cover     the hand (and the arrow) cover at most 10 % of a lock, a bomb's number, a chain's ring, a wall
         3 cross     the box touches no lit piece and no hand
         4 dark      the dark parts at most 25 % of their brightness without the dark
         5 only      on the board only the step's pieces are lit (the chain lesson: A, B, the chain, C)
       Out: docs/art/pm127/steps/<lesson>_<n>.png (390 x 844), docs/art/pm127/checks.json, and for the chain and
       the wall lessons every 4th frame for the GIFs (scratch folder given by -rsFrames, else docs/art/pm127/frames).
       Category Visual: not in the ordinary runs. */
    public sealed class Pm127LessonTests
    {
        const int Px = 1170, Py = 2532, Dpr = 3;
        IHost _previousHost;
        LocalHost _host;
        Mouse _mouse;
        InputSettings.UpdateMode _previousUpdateMode;
        InputSettings.BackgroundBehavior _previousBackground;
#if UNITY_EDITOR
        InputSettings.EditorInputBehaviorInPlayMode _previousEditorInput;
#endif
        RenderTexture _target, _small;
        readonly List<string> _results = new List<string>();
        string _framesDir;
        int _frameNo;
        bool _recording;

        [SetUp]
        public void Setup()
        {
            _previousHost = Host.Current;
            Host.Current = _host = new LocalHost();
            var input = InputSystem.settings;
            _previousUpdateMode = input.updateMode;
            _previousBackground = input.backgroundBehavior;
#if UNITY_EDITOR
            _previousEditorInput = input.editorInputBehaviorInPlayMode;
            input.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
#endif
            input.updateMode = InputSettings.UpdateMode.ProcessEventsInDynamicUpdate;
            input.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            _mouse = InputSystem.AddDevice<Mouse>("Pm127Mouse");
            GameRoot.ForcedScreen127 = new Vector2Int(Px, Py);
            GameRoot.ForcedDpr127 = Dpr;
            AudioListener.volume = 0;
            System.Threading.Thread.CurrentThread.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;
        }

        [UnityTearDown]
        public IEnumerator Teardown()
        {
            GameRoot.ForcedScreen127 = null;
            Hand127.Freeze127 = null;
            if (_mouse != null && _mouse.added) InputSystem.RemoveDevice(_mouse);
            var input = InputSystem.settings;
            input.updateMode = _previousUpdateMode;
            input.backgroundBehavior = _previousBackground;
#if UNITY_EDITOR
            input.editorInputBehaviorInPlayMode = _previousEditorInput;
#endif
            foreach (var cam in Camera.allCameras) if (cam.targetTexture == _target) cam.targetTexture = null;
            if (_target != null) _target.Release();
            if (_small != null) _small.Release();
            var game = UnityEngine.Object.FindAnyObjectByType<GameRoot>();
            if (game != null) UnityEngine.Object.Destroy(game.gameObject);
            yield return null;
            Host.Current = _previousHost;
        }

        static string Arg(string name)
        {
            var a = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(a, name);
            return i >= 0 && i + 1 < a.Length ? a[i + 1] : null;
        }

        static readonly (string name, int level, bool gif)[] Lessons =
        {
            ("zincir", 7, true), ("kilit", 3, false), ("bomba", 11, false), ("duvar", 21, true),
            ("makas", 6, false), ("cekic", 13, false), ("saat", 18, false), ("degnek", 25, false), ("bolum1", 1, false),
        };

        [UnityTest, Category("Perf"), Timeout(1800000)]
        public IEnumerator Pm127EveryLessonStep()
        {
#if UNITY_EDITOR
            Directory.CreateDirectory("docs/art/pm127/steps");
            _framesDir = Environment.GetEnvironmentVariable("RS_FRAMES") ?? "docs/art/pm127/frames";
            string only = Environment.GetEnvironmentVariable("RS_LESSON");
            _target = new RenderTexture(Px, Py, 24);
            _small = new RenderTexture(Px / Dpr, Py / Dpr, 0);
            foreach (var lesson in Lessons)
            {
                if (only != null && !only.Split(',').Contains(lesson.name)) continue;
                yield return RunLesson(lesson.name, lesson.level, lesson.gif);
            }
            File.WriteAllText("docs/art/pm127/checks" + (only != null ? "_" + only.Replace(",", "_") : "") + ".json", "[\n" + string.Join(",\n", _results) + "\n]\n");
            Debug.Log("[ders127] " + _results.Count + " adım; KALAN: " + _results.Count(r => r.Contains("\"ok\":false")));
            Assert.That(_results.Count(r => r.Contains("\"ok\":false")), Is.Zero, "every step passes the checks (checks.json)");
#else
            yield break;
#endif
        }

        GameRoot Root => UnityEngine.Object.FindAnyObjectByType<GameRoot>();

        IEnumerator RunLesson(string name, int level, bool gif)
        {
            var old = Root;
            if (old != null) { UnityEngine.Object.Destroy(old.gameObject); yield return null; }
            _host.Links = $"c=qa&set=sl100&test=1&lang=tr&intro=0&lv={level}";
            _host.Store = new MemoryStore();
            new SaveData(_host.Store, () => "seed").SetPlayer("QA");
            yield return SceneManager.LoadSceneAsync("Game", LoadSceneMode.Single);
            float deadline = Time.realtimeSinceStartup + 20;
            while ((Root == null || Root.Board127 == null || Root.Board127.Session.Level.Number != level) && Time.realtimeSinceStartup < deadline) yield return null;
            Assert.That(Root != null && Root.Board127 != null, $"level {level} opened");
            foreach (var cam in Camera.allCameras) cam.targetTexture = _target;
            deadline = Time.realtimeSinceStartup + 6;
            while (Root.Board127.Image == null && Time.realtimeSinceStartup < deadline) yield return null;   // the painting
            _recording = gif; _frameNo = 0;
            if (gif) { Directory.CreateDirectory(Path.Combine(_framesDir, name)); foreach (var f in Directory.GetFiles(Path.Combine(_framesDir, name))) File.Delete(f); }
            var recorder = gif ? Root.StartCoroutine(Record(name)) : null;
            if (level == 1)
            {
                // level 1's guide: Jigo's hello, a tap, the first guided slide (the dark, the lit piece, the hand, the box)
                yield return Wait(2.5f); yield return Capture(name, 1, null);
                yield return Click(Root.ScreenPt127 / 2); yield return Wait(1.6f);
                Hand127.Freeze127 = 0; yield return null;
                yield return Capture(name, 2, null);
                Hand127.Freeze127 = null; _recording = false; yield break;
            }
            // the lesson starts by itself (0.3 s after the board settles)
            deadline = Time.realtimeSinceStartup + 6;
            while (!Root.LessonOn127 && Time.realtimeSinceStartup < deadline) yield return null;
            Assert.That(Root.LessonOn127, $"{name}: the lesson started");
            int steps = 0; TutorialStep last = null;
            deadline = Time.realtimeSinceStartup + 60;
            while (Time.realtimeSinceStartup < deadline)
            {
                var step = Root.LessonStep127;
                if (step == null) break;
                if (!Root.LessonOn127 || step == last) { yield return null; continue; }
                last = step;
                yield return Wait(.95f);   // the praise of the step before gone, the step settled
                if (Root.LessonStep127 != step) continue;
                steps++;
                yield return Capture(name, steps, step);
                if (step.tur == "booster")
                {
                    // the booster's own selection comes next (the scissors' approved flow); the hammer's lesson lights its
                    // target with the hand over it
                    yield return Click(Root.LessonPlan127.Slot.Value.center);
                    yield return Wait(.95f);
                    var spot = Root.LessonSpotlight127;
                    steps++;
                    if (spot != null && spot.Hand != null)
                    {
                        yield return Capture(name, steps, new TutorialStep { tur = "booster_hedef", metinAnahtari = "lesson_hammer_target" });
                        yield return Click(Root.LessonPlan127.HandCell);
                        yield return Wait(2f);
                    }
                    else { yield return Capture(name, steps, null); yield return Wait(.3f); _recording = false; yield break; }
                    continue;
                }
                yield return Act(step);
            }
            yield return Wait(1.2f);
            yield return Capture(name, steps + 1, null);   // free play after the lesson
            _recording = false;
            yield return null;
        }

        IEnumerator Wait(float s) { float end = Time.realtimeSinceStartup + s; while (Time.realtimeSinceStartup < end) yield return null; }

        IEnumerator Act(TutorialStep step)
        {
            var root = Root; var plan = root.LessonPlan127; var board = root.Board127;
            switch (step.tur)
            {
                case "goster":
                    if (step.devam) yield return Click(root.LessonSpotlight127.ButtonRect.center);
                    else { float end = Time.realtimeSinceStartup + 4; while (root.LessonStep127 == step && Time.realtimeSinceStartup < end) yield return null; }
                    break;
                case "surukle":
                case "hata":
                {
                    var m = root.LessonMove127;
                    yield return Drag(plan.HandCell, m.Dir, board.Cell);
                    float end = Time.realtimeSinceStartup + 5;
                    while (root.LessonStep127 == step && Time.realtimeSinceStartup < end) yield return null;
                    break;
                }
                case "booster":
                    yield return Click(plan.Slot.Value.center);
                    yield return Wait(.6f);
                    break;
                case "booster_hedef":
                    yield return Click(plan.HandCell);
                    yield return Wait(1.5f);
                    break;
            }
        }

        IEnumerator Click(Vector2 pt) { yield return Point(pt, true); yield return Wait(.08f); yield return Point(pt, false); }

        /* A finger's drag: down on the piece, a cell's length the way out in ~0.25 s, up. */
        IEnumerator Drag(Vector2 from, Dir dir, float cell)
        {
            var d = new Vector2(dir.Dx(), dir.Dy());
            yield return Point(from, true);
            for (int i = 1; i <= 8; i++) { yield return Point(from + d * cell * .9f * i / 8f, true); yield return Wait(.025f); }
            yield return Point(from + d * cell * .9f, false);
        }

        IEnumerator Point(Vector2 pt, bool down)
        {
            _mouse.MakeCurrent();
            InputSystem.QueueStateEvent(_mouse, new MouseState { position = new Vector2(pt.x * Dpr, Py - pt.y * Dpr) }.WithButton(MouseButton.Left, down));
            yield return null;
        }

        IEnumerator Record(string name)
        {
            int n = 0;
            while (_recording)
            {
                yield return null;
                if (++n % 4 != 0) continue;   // every 4th frame
                var tex = Read(true);
                File.AppendAllText(Path.Combine(_framesDir, name, "times.txt"), $"{_frameNo} {Time.realtimeSinceStartup:0.000}\n");
                File.WriteAllBytes(Path.Combine(_framesDir, name, $"f{_frameNo++:0000}.png"), tex.EncodeToPNG());
                UnityEngine.Object.Destroy(tex);
            }
        }

        void RenderAll()
        {
            foreach (var cam in Camera.allCameras.OrderBy(c => c.depth)) { cam.targetTexture = _target; cam.Render(); }
        }

        Texture2D Read(bool small)
        {
            var prev = RenderTexture.active;
            var rt = _target;
            if (small) { Graphics.Blit(_target, _small); rt = _small; }
            RenderTexture.active = rt;
            var tex = new Texture2D(rt.width, rt.height, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0);
            tex.Apply();
            RenderTexture.active = prev;
            return tex;
        }

        float[] Lum(Texture2D t)
        {
            var c = t.GetPixels32();
            var l = new float[c.Length];
            for (int i = 0; i < c.Length; i++) l[i] = (.2126f * c[i].r + .7152f * c[i].g + .0722f * c[i].b) / 255f;
            return l;
        }

        IEnumerator Capture(string lesson, int n, TutorialStep step)
        {
            yield return null;
            var root = Root;
            var spot = root.LessonSpotlight127;
            bool stepOn = step != null && spot != null;
            Hand127.Freeze127 = stepOn && spot.Hand != null ? 0f : (float?)null;
            if (spot != null && spot.Hand != null) spot.Hand.TickNow();
            RenderAll();
            var normal = Read(false);
            var small = Read(true);
            File.WriteAllBytes($"docs/art/pm127/steps/{lesson}_{n}.png", small.EncodeToPNG());
            UnityEngine.Object.Destroy(small);
            if (!stepOn) { UnityEngine.Object.Destroy(normal); Hand127.Freeze127 = null; yield break; }
            // the four drawings of the same frame
            spot.ShowBox(false);
            RenderAll(); var rb = Read(false);
            spot.ShowVeil(false); RenderAll(); var rbv = Read(false); spot.ShowVeil(true);
            spot.ShowHand(false); spot.ShowArrow(false); RenderAll(); var rbh = Read(false);
            // the hand at the far end of its slide too
            float[] handFar = null;
            if (spot.Hand != null)
            {
                spot.ShowHand(true); Hand127.Freeze127 = .7f; spot.Hand.TickNow(); RenderAll(); var far = Read(false);
                handFar = Lum(far); UnityEngine.Object.Destroy(far);
                Hand127.Freeze127 = 0; spot.Hand.TickNow();
            }
            spot.ShowHand(true); spot.ShowArrow(true); spot.ShowBox(true);
            Hand127.Freeze127 = null;
            _results.Add(Check(lesson, n, step, root, spot, Lum(rb), Lum(rbv), Lum(rbh), handFar));
            foreach (var t in new[] { normal, rb, rbv, rbh }) UnityEngine.Object.Destroy(t);
        }

        // layout point (y down) -> pixel index (ReadPixels: y up)
        static int Index(int x, int y) => (Py - 1 - y) * Px + x;

        static Rect Grow(Rect r, float by) => Rect.MinMaxRect(r.xMin - by, r.yMin - by, r.xMax + by, r.yMax + by);

        string Check(string lesson, int n, TutorialStep step, GameRoot root, TutorialSpotlight spot, float[] rb, float[] rbv, float[] rbh, float[] handFar)
        {
            var board = root.Board127; float s = board.Cell;
            var boardRect = new Rect(board.Origin, board.Size);
            var level = board.Session.Level;
            // the step's lit pieces (their cells, with the tabs and the halo) and walls
            var litRects = new List<Rect>();
            foreach (int p in spot.LitPieces)
                if (p >= 0 && board.Session.Board.IsPresent(p))
                    foreach (var c in level.Pieces[p]) litRects.Add(new Rect(board.Origin + new Vector2(c.X - .34f, c.Y - .34f) * s, Vector2.one * s * 1.68f));
            if (spot.LitWalls) foreach (var w in board.WallRects127()) litRects.Add(Grow(w, 6));
            // the lesson's own things over the dark (box, scene, arrow, slot, button)
            var ui = new List<Rect> { Grow(spot.BoxRect, 4) };
            if (spot.Mini != null) ui.Add(Grow(spot.Mini.Frame, 6));
            if (spot.SlotRect.HasValue) { var sl = spot.SlotRect.Value; ui.Add(Rect.MinMaxRect(sl.xMin - 30, sl.yMin - 90, sl.xMax + 30, sl.yMax + 14)); }
            bool In(List<Rect> rs, float x, float y) { foreach (var r in rs) if (r.Contains(new Vector2(x, y))) return true; return false; }
            long spill = 0, others = 0, darkN = 0, handInBox = 0, litInBox = 0, litOn = 0;
            double darkA = 0, darkB = 0;
            var boxRect = spot.BoxRect;
            var important = root.Important127();
            var impCovered = new long[important.Count]; var impTotal = new long[important.Count];
            for (int y = 0; y < Py; y += 2)
                for (int x = 0; x < Px; x += 2)
                {
                    int i = Index(x, y);
                    float px = x / (float)Dpr, py = y / (float)Dpr;
                    bool hand = Mathf.Abs(rb[i] - rbh[i]) > .04f || handFar != null && Mathf.Abs(handFar[i] - rbh[i]) > .04f;
                    bool lit = rbv[i] > .07f && rb[i] >= .8f * rbv[i];
                    bool dark = rbv[i] > .07f && !hand && !In(ui, px, py) && !In(litRects, px, py);
                    if (dark) { darkA += rb[i]; darkB += rbv[i]; darkN++; }
                    if (lit && !hand && !In(ui, px, py))
                    {
                        bool onBoardLit = In(litRects, px, py);
                        if (onBoardLit) litOn++;
                        if (!onBoardLit && !Grow(boardRect, s * .34f).Contains(new Vector2(px, py))) spill++;
                        else if (!onBoardLit) others++;
                    }
                    if (boxRect.Contains(new Vector2(px, py)))
                    {
                        if (Mathf.Abs(rb[i] - rbh[i]) > .04f) handInBox++;
                        if (In(litRects, px, py) && lit) litInBox++;
                    }
                    for (int k = 0; k < important.Count; k++)
                        if (important[k].Contains(new Vector2(px, py)))
                        {
                            impTotal[k]++;
                            bool covered = Mathf.Abs(rb[i] - rbh[i]) > .06f || handFar != null && Mathf.Abs(handFar[i] - rbh[i]) > .06f;
                            if (covered) impCovered[k]++;
                        }
                }
            double darkRatio = darkB > 0 ? darkA / darkB : 0;
            double worstCover = 0;
            for (int k = 0; k < important.Count; k++) if (impTotal[k] > 0) worstCover = Math.Max(worstCover, impCovered[k] / (double)impTotal[k]);
            // the lit rects on the board inside the box (geometry, not pixels: the box hides them)
            bool boxOverLit = litRects.Any(r => r.Overlaps(Grow(boxRect, -2)) && boardRect.Overlaps(r)) && spot.LitPieces.Count > 0
                && spot.LitPieces.Any(p => board.Session.Board.IsPresent(p) && level.Pieces[p].Any(c => new Rect(board.Origin + new Vector2(c.X - .2f, c.Y - .2f) * s, Vector2.one * s * 1.4f).Overlaps(boxRect)));
            // sampled every 2nd pixel each way: x4 for the counts
            spill *= 4; others *= 4; handInBox *= 4; litOn *= 4;
            bool ok = spill < 400 && others < 1500 && worstCover <= .10 && handInBox == 0 && !boxOverLit && darkRatio <= .25;
            var sb = new StringBuilder();
            sb.Append($"{{\"ders\":\"{lesson}\",\"adim\":{n},\"tur\":\"{step.tur}\",\"metin\":\"{step.metinAnahtari}\",");
            sb.Append($"\"tasma_px\":{spill},\"baska_parca_px\":{others},\"kapatma\":{worstCover:0.000},\"kutu_el_px\":{handInBox},\"kutu_parca\":{(boxOverLit ? "true" : "false")},\"aydinlik_px\":{litOn},");
            sb.Append($"\"karartma\":{darkRatio:0.000},\"ok\":{(ok ? "true" : "false")}}}");
            Debug.Log("[ders127] " + sb);
            return sb.ToString();
        }

        sealed class LocalHost : IHost
        {
            public string Booster;
            public string Links;   // a link's query ("c=p22&test=1"); null: the debug QA host
            public string Query(string name) => Links != null ? Link(name) : name switch
            {
                "debug" => "1",
                "lv" when Booster != null => "S10",
                "booster" => Booster,
                _ => null
            };
            public float PixelRatio => 1;
            public Vector4 SafeInsets => Vector4.zero;
            string Link(string name)
            {
                if (name == "intro") return "0";
                foreach (string pair in Links.Split('&'))
                {
                    int eq = pair.IndexOf('=');
                    if (eq > 0 && pair.Substring(0, eq) == name) return pair.Substring(eq + 1);
                }
                return null;
            }
            public IKeyValueStore Store { get; set; } = new MemoryStore();
            public ITelemetryTransport Transport => null;
            public string SupabaseUrl => null;
            public string AnonKey => null;
            public bool SendEnabled => false;
            public event Action<bool> VisibilityChanged { add { } remove { } }
            public void ReportBoot(string message) { }
            public void AskName(Action<string> done) => done("Local QA");
            public void PlayIntro(string parts, string wake, string skip, string ending, bool sound, Action<string> events) => events("done");
        }
    }
}
