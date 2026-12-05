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
            // RS_EXTRA (e.g. "&yoltasma=1"): a comparison run, its steps and checks apart
            _extra = Environment.GetEnvironmentVariable("RS_EXTRA") ?? "";
            // PM_130 §6: the same checks on the new lessons (RS_OUT=docs/art/pm130/adim_kontrol, the frames in RS_STEPS)
            string outDir = Environment.GetEnvironmentVariable("RS_OUT") ?? "docs/art/pm127";
            Directory.CreateDirectory(outDir);
            _steps = Environment.GetEnvironmentVariable("RS_STEPS") ?? outDir + "/steps" + (_extra != "" ? "_" + _extra.Trim('&').Replace("=", "") : "");
            Directory.CreateDirectory(_steps);
            _framesDir = Environment.GetEnvironmentVariable("RS_FRAMES") ?? "docs/art/pm127/frames";
            string only = Environment.GetEnvironmentVariable("RS_LESSON");
            _target = new RenderTexture(Px, Py, 24);
            _small = new RenderTexture(Px / Dpr, Py / Dpr, 0);
            foreach (var lesson in Lessons)
            {
                if (only != null && !only.Split(',').Contains(lesson.name)) continue;
                yield return RunLesson(lesson.name, lesson.level, lesson.gif);
            }
            File.WriteAllText(outDir + "/checks" + (only != null ? "_" + only.Replace(",", "_") : "") + (_extra != "" ? "_" + _extra.Trim('&').Replace("=", "") : "") + ".json", "[\n" + string.Join(",\n", _results) + "\n]\n");
            Debug.Log("[ders127] " + _results.Count + " adım; KALAN: " + _results.Count(r => r.Contains("\"ok\":false")));
            Assert.That(_results.Count(r => r.Contains("\"ok\":false")), Is.Zero, "every step passes the checks (checks.json)");
#else
            yield break;
#endif
        }

        string _extra = "", _steps = "docs/art/pm127/steps";

        GameRoot Root => UnityEngine.Object.FindAnyObjectByType<GameRoot>();

        IEnumerator RunLesson(string name, int level, bool gif)
        {
            var old = Root;
            if (old != null) { UnityEngine.Object.Destroy(old.gameObject); yield return null; }
            _host.Links = $"c=qa&set=sl100&test=1&lang=tr&intro=0&lv={level}{_extra}";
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
                if (step.tur == "booster" && Pm130Script)
                {
                    // PM_130: the slot; the "booster" step stays while its target shows (the scissors' joint, the hammer's
                    // piece; the wand's area, then its OK), each lit with the tapping hand; the clock goes on at once
                    yield return Click(Root.LessonPlan127.Slot.Value.center);
                    yield return Wait(.95f);
                    for (int k = 0; k < 3 && Root.LessonStep127 == step; k++)
                    {
                        var spot = Root.LessonSpotlight127;
                        if (spot == null || !Root.LessonPlan127.HandOn) { yield return Wait(.3f); continue; }
                        steps++;
                        yield return Capture(name, steps, new TutorialStep { tur = "booster_hedef", metinAnahtari = $"lesson_{step.booster}_target{(k > 0 ? "_ok" : "")}" });
                        yield return Click(Root.LessonPlan127.HandCell);
                        yield return Wait(1.3f);
                    }
                    continue;
                }
                if (step.tur == "booster" && !Pm130Script)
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
                case "kural":
                    if (step.devam) yield return Click(root.LessonSpotlight127.ButtonRect.center);
                    else
                    {
                        // PM_130 §2.1: no button, a tap anywhere once the gate is open (the box: never a piece)
                        float end = Time.realtimeSinceStartup + 4;
                        while (root.TapGateLeft130 > 0 && Time.realtimeSinceStartup < end) yield return null;
                        yield return Wait(.2f);
                        var box = root.LessonSpotlight127 != null ? root.LessonSpotlight127.BoxRect : Rect.zero;
                        if (root.LessonStep127 == step) yield return Click(box.width > 0 ? box.center : new Vector2(root.ScreenPt127.x / 2, root.ScreenPt127.y * .9f));
                        end = Time.realtimeSinceStartup + 4;
                        while (root.LessonStep127 == step && Time.realtimeSinceStartup < end) yield return null;
                    }
                    break;
                case "serbest":
                {
                    // the player's own move (the lock's last one; the clock's pieces while it is frozen): any piece that gets out
                    float end = Time.realtimeSinceStartup + 14;
                    int moves = 0;
                    while (root.LessonStep127 == step && Time.realtimeSinceStartup < end)
                    {
                        // the clock's step lasts while it is frozen: two or three pieces out (PM §2.6), then wait
                        if (moves >= 3 || !FreeMove(root, out var at, out var dir)) { yield return null; continue; }
                        moves++;
                        yield return Drag(at, dir, board.Cell);
                        yield return Wait(.9f);
                    }
                    break;
                }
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
                    // the target; the wand's hand moves on to its OK, tapped as well
                    for (int k = 0; k < 4 && root.LessonStep127 == step; k++)
                    {
                        var pl = root.LessonPlan127;
                        if (pl.HandOn) yield return Click(pl.HandCell);
                        yield return Wait(1.3f);
                    }
                    break;
            }
        }

        static bool Pm130Script => TutorialScript.Load().ForSlot(5, true).Any(s => s.tur == "booster_hedef");

        static bool FreeMove(GameRoot root, out Vector2 at, out Dir dir)
        {
            var board = root.Board127; var s = board.Session; var level = s.Level;
            at = default; dir = default;
            var m = root.LessonMove127;
            int piece = -1;
            if (m.Piece >= 0 && s.Board.IsPresent(m.Piece) && s.NailAt(m.Piece) == 0 && TravelRule.CanExit(s.Board, m.Piece)) { piece = m.Piece; dir = m.Dir; }
            else
                foreach (int p in s.Board.PresentPieces())
                    if (s.NailAt(p) == 0 && TravelRule.CanExit(s.Board, p)) { piece = p; dir = TravelRule.ExitDirs(s.Board, p)[0]; break; }
            if (piece < 0) return false;
            var c = level.Pieces[piece][0];
            at = board.Origin + new Vector2(c.X + .5f, c.Y + .5f) * board.Cell;
            return true;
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
            File.WriteAllBytes($"{_steps}/{lesson}_{n}.png", small.EncodeToPNG());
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
            // PM_127 §2.3: the step's path strips (over the dark by design, on the board only)
            var stripRects = new List<Rect>();
            long stripOff = 0;   // strips reaching off the board (by their rectangles)
            foreach (var st in board.GuideStripsNow)
            {
                if (st == null) continue;
                var sr = new Rect(board.Origin + st.Rect.position, st.Rect.size);
                if (sr.xMin < boardRect.xMin - .5f || sr.yMin < boardRect.yMin - .5f || sr.xMax > boardRect.xMax + .5f || sr.yMax > boardRect.yMax + .5f) stripOff++;
                stripRects.Add(Grow(sr, 2));
            }
            // the lesson's own things over the dark (box, scene, arrow, slot, button)
            var ui = new List<Rect> { Grow(spot.BoxRect, 4) };
            if (spot.Mini != null) ui.Add(Grow(spot.Mini.Frame, 6));
            if (root.BombMiniRect130.width > 0) ui.Add(Grow(root.BombMiniRect130, 6));
            if (root.BoosterTitle130.width > 0) ui.Add(Grow(root.BoosterTitle130, 6));
            if (spot.SlotRect.HasValue) { var sl = spot.SlotRect.Value; ui.Add(Rect.MinMaxRect(sl.xMin - 30, sl.yMin - 90, sl.xMax + 30, sl.yMax + 14)); }
            // PM_130: the step's own lit holes (the clock's time panel, the wand's area), the tap cue under the box, and
            // in the chain lesson the chain between its two lit pieces (PM_127 §4.5: A, B and the chain lit)
            var plan = root.LessonPlan127;
            if (plan != null) foreach (var h in plan.Holes) ui.Add(Grow(h, 4));
            if (spot.ButtonRect.width > 0) ui.Add(Grow(spot.ButtonRect, 14));
            if (lesson == "zincir")
            {
                // a chained pair is one piece of two far cells: its chain runs between them
                foreach (int p in spot.LitPieces)
                {
                    if (p < 0 || !board.Session.Board.IsPresent(p)) continue;
                    var cells = level.Pieces[p];
                    for (int a = 0; a < cells.Length; a++)
                        for (int b = a + 1; b < cells.Length; b++)
                        {
                            var p1 = board.Origin + new Vector2(cells[a].X + .5f, cells[a].Y + .5f) * s;
                            var p2 = board.Origin + new Vector2(cells[b].X + .5f, cells[b].Y + .5f) * s;
                            litRects.Add(Grow(Rect.MinMaxRect(Mathf.Min(p1.x, p2.x), Mathf.Min(p1.y, p2.y), Mathf.Max(p1.x, p2.x), Mathf.Max(p1.y, p2.y)), s * .32f));   // the links swing a little while the pair moves
                        }
                }
            }
            bool In(List<Rect> rs, float x, float y) { foreach (var r in rs) if (r.Contains(new Vector2(x, y))) return true; return false; }
            long spill = 0, others = 0, darkN = 0, handInBox = 0, litInBox = 0, litOn = 0;
            float oxMin = 9999, oyMin = 9999, oxMax = -1, oyMax = -1;   // where the "other" lit pixels are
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
                    bool onStrip = In(stripRects, px, py);
                    bool dark = rbv[i] > .07f && !hand && !In(ui, px, py) && !In(litRects, px, py) && !onStrip;
                    if (dark) { darkA += rb[i]; darkB += rbv[i]; darkN++; }
                    if (lit && !hand && !In(ui, px, py))
                    {
                        bool onBoardLit = In(litRects, px, py);
                        if (onBoardLit) litOn++;
                        if (onStrip && !onBoardLit) continue;
                        if (!onBoardLit && !Grow(boardRect, s * .34f).Contains(new Vector2(px, py))) spill++;
                        else if (!onBoardLit) { others++; oxMin = Mathf.Min(oxMin, px); oyMin = Mathf.Min(oyMin, py); oxMax = Mathf.Max(oxMax, px); oyMax = Mathf.Max(oyMax, py); }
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
            // PM_130 changed three of PM_127's rules: the strip overflows the frame on purpose (§1, &yoltasma by default);
            // a step with the player's own move has a light dark (VeilAlpha .35) or none (the clock's free play)
            bool pm130 = Pm130Script;
            bool noVeil = plan != null && plan.NoVeil;
            float veil = noVeil ? 0 : plan != null ? plan.VeilAlpha : Lesson127.VeilAlpha;
            double darkLimit = veil < Lesson127.VeilAlpha - .01f ? 1 - veil + .05 : .25;
            bool ok = (noVeil || spill < 400 && others < 1500 && darkRatio <= darkLimit) && worstCover <= .10 && handInBox == 0 && !boxOverLit
                && (pm130 || stripOff == 0);
            var sb = new StringBuilder();
            sb.Append($"{{\"ders\":\"{lesson}\",\"adim\":{n},\"tur\":\"{step.tur}\",\"metin\":\"{step.metinAnahtari}\",");
            sb.Append($"\"tasma_px\":{spill},\"baska_parca_px\":{others},\"kapatma\":{worstCover:0.000},\"kutu_el_px\":{handInBox},\"kutu_parca\":{(boxOverLit ? "true" : "false")},\"aydinlik_px\":{litOn},");
            sb.Append($"\"karartma\":{darkRatio:0.000},\"serit\":{stripRects.Count},\"serit_disari\":{stripOff},\"karartma_alfa\":{veil:0.00},\"baska_kutu\":[{oxMin:0},{oyMin:0},{oxMax:0},{oyMax:0}],\"ok\":{(ok ? "true" : "false")}}}");
            Debug.Log("[ders127] " + sb);
            return sb.ToString();
        }

        // ---- PM_127 §4.6: the path strip in normal play ----------------------------------------------------------

        readonly List<string> _strip = new List<string>();
        bool _sawRedOpen;

        /* Level 2 (no lesson): an open way pulled slowly (the strip's birth timed, its width and its pixels off the
           board measured against the same frame without it), the finger turned back the other way (the old one
           fades, the new one grows), let go (the piece leaves: never red); a shut way let go (red, gone in 0.4 s);
           5 s idle (the hint's beating strip); a chained pair pulled across (both ends). Frames for yol_seridi.gif.
           Out: docs/art/pm127/yol_seridi.json, docs/art/pm127/yol/*.png. */
        [UnityTest, Category("Perf"), Timeout(600000)]
        public IEnumerator Pm127PathStrips()
        {
#if UNITY_EDITOR
            Directory.CreateDirectory("docs/art/pm127/yol");
            _framesDir = Environment.GetEnvironmentVariable("RS_FRAMES") ?? "docs/art/pm127/frames";
            _target = new RenderTexture(Px, Py, 24);
            _small = new RenderTexture(Px / Dpr, Py / Dpr, 0);
            yield return OpenLevel(2, "");
            var board = Root.Board127; float s = board.Cell;
            Directory.CreateDirectory(Path.Combine(_framesDir, "yol"));
            foreach (var f in Directory.GetFiles(Path.Combine(_framesDir, "yol"))) File.Delete(f);
            _recording = true; _frameNo = 0;
            Root.StartCoroutine(Record("yol"));
            yield return Wait(.6f);

            // 1. an open way with a strip to show (a full board's free pieces sit on the edge they leave by: the
            // solution's first moves are played until a piece has board in front of it)
            bool HasOpenStrip()
            {
                for (int p = 0; p < board.Session.Level.Pieces.Count; p++)
                    foreach (var d in new[] { Dir.R, Dir.L, Dir.U, Dir.D })
                        if (board.Session.Board.IsPresent(p) && board.Session.Level.Pieces[p].Length == 1 && board.Session.NailAt(p) <= 0 &&
                            TravelRule.Limit(board.Session.Board, p, d).Exit && PathStrip127.Band(board.Session.Level, s, board.Session.Level.Pieces[p][0], d).width >= 1 &&
                            PathStrip127.Band(board.Session.Level, s, board.Session.Level.Pieces[p][0], d).height >= 1) return true;
                return false;
            }
            int played = 0;
            foreach (var m in board.Session.Level.Solution)
            {
                if (HasOpenStrip()) break;
                board.Session.TryExit(m.Piece, m.Dir); played++;
                yield return Wait(.5f);
            }
            int open = -1; Dir way = Dir.R; float best = 0;
            foreach (var d in new[] { Dir.R, Dir.L, Dir.U, Dir.D })
                for (int p = 0; p < board.Session.Level.Pieces.Count; p++)
                {
                    if (!board.Session.Board.IsPresent(p) || board.Session.Level.Pieces[p].Length != 1 || board.Session.NailAt(p) > 0 ||
                        !TravelRule.Limit(board.Session.Board, p, d).Exit) continue;
                    var band = PathStrip127.Band(board.Session.Level, s, board.Session.Level.Pieces[p][0], d);
                    float len = Mathf.Max(band.width, band.height) * (d == Dir.L || d == Dir.R ? 1.01f : 1f);   // the longest, sideways first
                    if (band.width >= 1 && band.height >= 1 && len > best) { best = len; open = p; way = d; }
                }
            Assert.That(open >= 0, $"an open way with board in front on level 2 (after {played} moves)");
            var at = PieceCentre(board, open);
            var axis = new Vector2(way.Dx(), way.Dy());
            yield return Point(at, true);
            float born = -1, full = -1, bornFrame = 0;
            var frames = new List<float>();
            for (int i = 1; i <= 14; i++)
            {
                yield return Point(at + axis * s * .5f * i / 14f, true);
                Watch(board, ref born, ref full, ref bornFrame, frames);
                yield return Wait(.02f);
                Watch(board, ref born, ref full, ref bornFrame, frames);
            }
            float end = Time.realtimeSinceStartup + .5f;
            while (Time.realtimeSinceStartup < end) { yield return null; Watch(board, ref born, ref full, ref bornFrame, frames); }
            Assert.That(board.DragStripsNow.Count > 0, "the strip is up while the piece is held towards an open way");
            yield return MeasureStrip("acik", board, s * .85f);   // held half a cell on, its knob ~.3 cell further
            float grow = full - born, frame = frames.Count > 1 ? frames.Average() : 0;
            _strip.Add($"{{\"ne\":\"dogus\",\"sure_s\":{grow:0.000},\"kare_s\":{frame:0.000},\"ok\":{(Mathf.Abs(grow - .15f) <= .03f + frame ? "true" : "false")}}}");
            // 2. the finger turns back past the start: the old strip fades while the new one grows
            for (int i = 1; i <= 12; i++)
            {
                yield return Point(at + axis * s * (.5f - 1f * i / 12f), true);
                yield return Wait(.02f);
                if (i == 9) { RenderAll(); var t = Read(true); File.WriteAllBytes("docs/art/pm127/yol/donus.png", t.EncodeToPNG()); UnityEngine.Object.Destroy(t); }
            }
            yield return Wait(.3f);
            bool turned = board.DragStripsNow.Count > 0 && board.DragStripsNow.All(x => x != null && x.Way == way.Opposite());
            _strip.Add($"{{\"ne\":\"donus\",\"yeni_yon\":\"{way.Opposite()}\",\"ok\":{(turned ? "true" : "false")}}}");
            // back the first way and let go far: it leaves, the strip fades with it, never red
            for (int i = 1; i <= 12; i++) { yield return Point(at + axis * s * (-.5f + 1.7f * i / 12f), true); yield return Wait(.02f); WatchRed(board); }
            yield return Point(at + axis * s * 1.2f, false);
            end = Time.realtimeSinceStartup + .6f;
            while (Time.realtimeSinceStartup < end) { yield return null; WatchRed(board); }
            _strip.Add($"{{\"ne\":\"acik_birakma\",\"cikti\":{(!board.Session.Board.IsPresent(open) ? "true" : "false")},\"kirmizi_goruldu\":{(_sawRedOpen ? "true" : "false")},\"ok\":{(!board.Session.Board.IsPresent(open) && !_sawRedOpen ? "true" : "false")}}}");
            yield return Wait(.6f);

            // 3. a shut way let go: red, gone in 0.4 s
            int shut = -1; Dir shutWay = Dir.R;
            for (int p = 0; p < board.Session.Level.Pieces.Count && shut < 0; p++)
            {
                if (!board.Session.Board.IsPresent(p) || board.Session.NailAt(p) > 0) continue;
                foreach (var d in new[] { Dir.R, Dir.L, Dir.U, Dir.D })
                    if (!TravelRule.Limit(board.Session.Board, p, d).Exit && PathStrip127.Band(board.Session.Level, s, board.Session.Level.Pieces[p][0], d).width >= 1 &&
                        PathStrip127.Band(board.Session.Level, s, board.Session.Level.Pieces[p][0], d).height >= 1) { shut = p; shutWay = d; break; }
            }
            Assert.That(shut >= 0, "a shut way on level 2");
            at = PieceCentre(board, shut); axis = new Vector2(shutWay.Dx(), shutWay.Dy());
            yield return Point(at, true);
            for (int i = 1; i <= 10; i++) { yield return Point(at + axis * s * .45f * i / 10f, true); yield return Wait(.02f); }
            yield return Wait(.4f);
            var held = board.DragStripsNow.FirstOrDefault(x => x != null);
            bool whiteWhileHeld = held != null && !held.IsRed;
            yield return Point(at + axis * s * .45f, false);
            float releasedAt = Time.realtimeSinceStartup;
            yield return Wait(.05f);
            bool red = held != null && held.IsRed;
            float redPixel = 0;
            if (held != null)
            {
                // the red against the same frame without it, at the strip's middle
                var c = board.Origin + held.Rect.center;
                RenderAll(); var with = Read(false); held.gameObject.SetActive(false); RenderAll(); var without = Read(false); held.gameObject.SetActive(true);
                // the mean over the strip's inner part: red rises more than green
                var inner = new Rect(board.Origin + held.Rect.position + held.Rect.size * .2f, held.Rect.size * .6f);
                double sum = 0; int count = 0;
                for (int y = (int)(inner.yMin * Dpr); y < (int)(inner.yMax * Dpr); y += 2)
                    for (int x = (int)(inner.xMin * Dpr); x < (int)(inner.xMax * Dpr); x += 2)
                    {
                        var a = with.GetPixel(x, Py - 1 - y); var b = without.GetPixel(x, Py - 1 - y);
                        sum += (a.r - b.r) - (a.g - b.g); count++;
                    }
                redPixel = count > 0 ? (float)(sum / count) : 0;
                var shot = Read(true); File.WriteAllBytes("docs/art/pm127/yol/kirmizi.png", shot.EncodeToPNG());
                foreach (var t in new[] { with, without, shot }) UnityEngine.Object.Destroy(t);
            }
            // from the release (the frames read above take their time too)
            while (held != null && Time.realtimeSinceStartup - releasedAt < 1.5f) yield return null;
            float gone = Time.realtimeSinceStartup - releasedAt;
            _strip.Add($"{{\"ne\":\"kapali_birakma\",\"tutarken_beyaz\":{(whiteWhileHeld ? "true" : "false")},\"kirmizi\":{(red ? "true" : "false")},\"kirmizi_piksel\":{redPixel:0.000},\"sonme_s\":{gone:0.00},\"ok\":{(whiteWhileHeld && red && redPixel > .03f && Mathf.Abs(gone - (PathStrip127.HoldSeconds + PathStrip127.ReleaseFadeSeconds)) <= .1f ? "true" : "false")}}}");

            // 4. 5 s idle: the hint's beating strip instead of the cream arrow
            end = Time.realtimeSinceStartup + 7;
            while (Root.Hint84Piece < 0 && Time.realtimeSinceStartup < end) yield return null;
            yield return Wait(.7f);
            // the hint's move: a strip when it has board in front of it, else the cream arrow as before
            var hm = HintPicker.Next(board.Session);
            bool hintRoom = hm.HasValue && board.StripLanes127(hm.Value.Piece, hm.Value.Dir).Any(l => { var b = PathStrip127.Band(board.Session.Level, s, l.Key, l.Value); return b.width >= 1 && b.height >= 1; });
            bool hint = Root.Hint84Piece >= 0 && (board.GuideStripsNow.Count > 0) == hintRoom;
            RenderAll(); var hs = Read(true); File.WriteAllBytes("docs/art/pm127/yol/ipucu.png", hs.EncodeToPNG()); UnityEngine.Object.Destroy(hs);
            _strip.Add($"{{\"ne\":\"ipucu\",\"yolu_var\":{(hintRoom ? "true" : "false")},\"serit\":{board.GuideStripsNow.Count},\"ok\":{(hint ? "true" : "false")}}}");
            yield return Wait(.6f);
            _recording = false; yield return null;

            // 5. a chained pair pulled across its own line: both ends show their strips
            var set = LevelParser.Parse(File.ReadAllText("Assets/_Game/Levels/sl100.json"));
            var chainLevel = set.Levels.FirstOrDefault(l => l.Number > 7 && l.Lesson == null && l.BoosterIntro == null && l.Tutorial == 0 && l.Pieces.Any(c => c.Length > 1));
            Assert.That(chainLevel != null, "a level with a chained pair and no lesson");
            yield return OpenLevel(chainLevel.Number, "");
            board = Root.Board127; s = board.Cell;
            _recording = true;
            Root.StartCoroutine(Record("yol"));
            yield return Wait(.6f);
            int pair = Enumerable.Range(0, board.Session.Level.Pieces.Count).First(p => board.Session.Level.Pieces[p].Length > 1 && board.Session.Board.IsPresent(p));
            var cells = board.Session.Level.Pieces[pair];
            bool sameRow = cells.All(c => c.Y == cells[0].Y);
            var across = sameRow ? new[] { Dir.U, Dir.D } : new[] { Dir.L, Dir.R };
            var pull = across.OrderByDescending(d => TravelRule.Limit(board.Session.Board, pair, d).Exit ? 1 : 0).First();
            at = board.Origin + new Vector2(cells[0].X + .5f, cells[0].Y + .5f) * s; axis = new Vector2(pull.Dx(), pull.Dy());
            yield return Point(at, true);
            for (int i = 1; i <= 10; i++) { yield return Point(at + axis * s * .45f * i / 10f, true); yield return Wait(.02f); }
            yield return Wait(.45f);
            int ends = board.DragStripsNow.Count(x => x != null);
            int lanes = cells.Select(c => sameRow ? c.X : c.Y).Distinct().Count();
            RenderAll(); var cs = Read(true); File.WriteAllBytes("docs/art/pm127/yol/zincir.png", cs.EncodeToPNG()); UnityEngine.Object.Destroy(cs);
            yield return Point(at + axis * s * .45f, false);
            yield return Wait(.8f);
            _recording = false; yield return null;
            _strip.Add($"{{\"ne\":\"zincir\",\"bolum\":{chainLevel.Number},\"serit\":{ends},\"beklenen\":{lanes},\"ok\":{(ends == lanes && lanes == 2 ? "true" : "false")}}}");

            File.WriteAllText("docs/art/pm127/yol_seridi.json", "[\n" + string.Join(",\n", _strip) + "\n]\n");
            Debug.Log("[yol127] " + string.Join(" | ", _strip));
            Assert.That(_strip.Count(r => r.Contains("\"ok\":false")), Is.Zero, "every strip check passes (yol_seridi.json)");
#else
            yield break;
#endif
        }

        IEnumerator OpenLevel(int level, string extra)
        {
            var old = Root;
            if (old != null) { UnityEngine.Object.Destroy(old.gameObject); yield return null; }
            _host.Links = $"c=qa&set=sl100&test=1&lang=tr&intro=0&lv={level}{extra}";
            _host.Store = new MemoryStore();
            new SaveData(_host.Store, () => "seed").SetPlayer("QA");
            yield return SceneManager.LoadSceneAsync("Game", LoadSceneMode.Single);
            float deadline = Time.realtimeSinceStartup + 20;
            while ((Root == null || Root.Board127 == null || Root.Board127.Session.Level.Number != level) && Time.realtimeSinceStartup < deadline) yield return null;
            Assert.That(Root != null && Root.Board127 != null, $"level {level} opened");
            foreach (var cam in Camera.allCameras) cam.targetTexture = _target;
            deadline = Time.realtimeSinceStartup + 6;
            while (Root.Board127.Image == null && Time.realtimeSinceStartup < deadline) yield return null;
            yield return Wait(1.2f);
        }

        static Vector2 PieceCentre(BoardView board, int piece)
        {
            var c = board.Session.Level.Pieces[piece][0];
            return board.Origin + new Vector2(c.X + .5f, c.Y + .5f) * board.Cell;
        }

        float _lastWatch = -1;
        void Watch(BoardView board, ref float born, ref float full, ref float bornFrame, List<float> frames)
        {
            float now = Time.realtimeSinceStartup;
            if (_lastWatch > 0 && now > _lastWatch && born >= 0 && full < 0) frames.Add(now - _lastWatch);
            _lastWatch = now;
            var st = board.DragStripsNow.FirstOrDefault(x => x != null);
            if (st == null) return;
            // the strip's own age at the first sight: its birth went that far back
            if (born < 0) { born = now - st.Age; bornFrame = Time.frameCount; }
            var band = PathStrip127.Band(board.Session.Level, board.Cell, st.From, st.Way);
            float fullLen = st.Way == Dir.L || st.Way == Dir.R ? band.width : band.height;
            float len = st.Way == Dir.L || st.Way == Dir.R ? st.Rect.width : st.Rect.height;
            if (full < 0 && len >= fullLen * .99f) full = now;
        }

        void WatchRed(BoardView board) { foreach (var x in board.DragStripsNow) if (x != null && x.IsRed) _sawRedOpen = true; }

        /* The held strip against the same frame without it: no changed pixel off the board, its width the cell's lane. */
        IEnumerator MeasureStrip(string name, BoardView board, float covered)
        {
            yield return null;
            var st = board.DragStripsNow.First(x => x != null);
            RenderAll(); var with = Read(false);
            foreach (var x in board.DragStripsNow) if (x != null) x.gameObject.SetActive(false);
            RenderAll(); var without = Read(false);
            foreach (var x in board.DragStripsNow) if (x != null) x.gameObject.SetActive(true);
            var shot = Read(true);
            RenderAll(); var shot2 = Read(true); File.WriteAllBytes($"docs/art/pm127/yol/{name}.png", shot2.EncodeToPNG());
            var a = Lum(with); var b = Lum(without);
            var boardRect = new Rect(board.Origin, board.Size);
            long off = 0;
            for (int y = 0; y < Py; y++)
                for (int x = 0; x < Px; x++)
                {
                    int i = Index(x, y);
                    if (Mathf.Abs(a[i] - b[i]) <= .02f) continue;
                    if (!boardRect.Contains(new Vector2((x + .5f) / Dpr, (y + .5f) / Dpr))) off++;
                }
            // the width: across the lane, at each line along the strip's middle half, the pixels at least half as
            // changed as that line's most changed one (50 % cover); the median of those lines
            bool horizontal = st.Way == Dir.L || st.Way == Dir.R;
            var sr = new Rect(board.Origin + st.Rect.position, st.Rect.size);
            // along: past the held piece and its knob (lifted over the strip's first `covered` points), clear of both ends
            float lo = horizontal ? sr.xMin : sr.yMin, hi = horizontal ? sr.xMax : sr.yMax, edge = PathStrip127.Radius + 1.5f;
            if (st.Way == Dir.R || st.Way == Dir.D) lo += covered; else hi -= covered;
            int a0 = Mathf.RoundToInt((lo + edge) * Dpr), a1 = Mathf.RoundToInt((hi - edge) * Dpr);
            int c0 = Mathf.Max(0, Mathf.FloorToInt((horizontal ? sr.yMin : sr.xMin) * Dpr) - 4);
            int c1 = Mathf.Min(horizontal ? Py - 1 : Px - 1, Mathf.CeilToInt((horizontal ? sr.yMax : sr.xMax) * Dpr) + 4);
            var widths = new List<int>();
            for (int along = a0; along <= a1; along++)
            {
                // a white veil of opacity q over L gives L + q (1 - L): the cover is the change over the room to white
                int n = 0, bright = 0;
                for (int k = c0; k <= c1; k++)
                {
                    int i = horizontal ? Index(along, k) : Index(k, along);
                    float room = 1 - b[i];
                    if (room < .06f) { bright++; continue; }
                    if ((a[i] - b[i]) / room >= PathStrip127.Alpha * .5f) n++;
                }
                if (bright > 2 || n == 0) continue;   // a nearly white line says nothing; nor one the piece covers
                widths.Add(n);
            }
            widths.Sort();
            float widthPx = widths.Count > 0 ? widths[widths.Count / 2] : 0, cellPx = board.Cell * Dpr;
            bool ok = off == 0 && Mathf.Abs(widthPx - cellPx) <= 1.01f;
            _strip.Add($"{{\"ne\":\"{name}\",\"satir\":{widths.Count},\"tahta_disi_px\":{off},\"genislik_px\":{widthPx:0},\"hucre_px\":{cellPx:0.0},\"ok\":{(ok ? "true" : "false")}}}");
            foreach (var t in new[] { with, without, shot, shot2 }) UnityEngine.Object.Destroy(t);
        }

        // ---- PM_127 §3.7, §3.8: the win screen's line and the chest bar --------------------------------------------

        /* The five rules' lines (level 12's preview), the chest bar at 1/5 (level 16) and 5/5 (level 10, the chest in
           Jigo's place: his small portrait with the line). Out: docs/art/pm127/kazanma/*.png, kazanma.json. */
        [UnityTest, Category("Perf"), Timeout(600000)]
        public IEnumerator Pm127WinScreens()
        {
#if UNITY_EDITOR
            Directory.CreateDirectory("docs/art/pm127/kazanma");
            _target = new RenderTexture(Px, Py, 24);
            _small = new RenderTexture(Px / Dpr, Py / Dpr, 0);
            var rows = new List<string>();
            var shots = new List<(int level, int rule, string name)>
            {
                (12, 1, "kural1"), (12, 2, "kural2"), (12, 3, "kural3"), (12, 4, "kural4"), (12, 5, "kural5"),
                (16, 5, "sandik_1_5"), (10, 5, "sandik_5_5"),
            };
            try
            {
                foreach (var (level, rule, name) in shots)
                {
                    yield return OpenLevel(level, "&kazan=1&jigotest=" + rule);   // PM_130: the forced rule is a link flag
                    yield return Wait(3.2f);
                    var say = GameObject.Find("jigo line");
                    var bar = GameObject.Find("chest bar");
                    string text = say != null && say.GetComponent<TextView>() != null ? say.GetComponent<TextView>().Text : null;
                    RenderAll(); var t = Read(true); File.WriteAllBytes($"docs/art/pm127/kazanma/{name}.png", t.EncodeToPNG()); UnityEngine.Object.Destroy(t);
                    int filled = bar != null ? bar.GetComponentsInChildren<SpriteRenderer>().Count(r => r.sprite != null && r.sprite.name.Contains("fill")) : -1;
                    rows.Add($"{{\"ad\":\"{name}\",\"bolum\":{level},\"kural\":{rule},\"soz\":\"{text}\",\"cubuk\":{(bar != null ? "true" : "false")},\"dolu\":{filled}}}");
                }
            }
            finally { }
            File.WriteAllText("docs/art/pm127/kazanma.json", "[\n" + string.Join(",\n", rows) + "\n]\n");
            Debug.Log("[kazanma127] " + string.Join(" | ", rows));
            Assert.That(rows.All(r => !r.Contains("\"soz\":\"\"") && r.Contains("\"cubuk\":true")), "every win screen has Jigo's line and the chest bar");
#else
            yield break;
#endif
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
