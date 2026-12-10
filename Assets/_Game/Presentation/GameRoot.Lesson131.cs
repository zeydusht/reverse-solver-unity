using System.Collections.Generic;
using System.Text;
using ReverseSolver.Core;
using UnityEngine;

namespace ReverseSolver.Presentation
{
    /* PM_131 §2: the lessons' places. A lesson level (its show and its practice alike, so nothing jumps) keeps bands
       open over and under the board (Hud54BoardPlacement, the board down to 85 %; for a scene down to 72 %, never
       under 44 pt cells); each step names what its own things must leave clear (Layout131), and &qa=1 writes the
       audit and the rectangles for the tester. */
    public sealed partial class GameRoot
    {
        public const float LessonScale131 = .85f, SceneScale131 = .72f;
        public const float BoxBand131 = 104, SceneBand131 = 150 + 2 * Layout131.Gap, SceneMinBand131 = 110 + 2 * Layout131.Gap;
        /* tur 1 (chain, 390 x 844): under a scene the box has band 3 alone: two lines and the tap cue and the gaps;
           tur 2: the two lines' box is 90 (and 30 for the cue): 124 with a little to spare */
        public const float SceneBoxBand131 = 124 + Layout131.Gap + Layout131.BarGap;

        /* What a lesson level needs over and under its board (points), and how small the board may get. */
        public static (float top, float bottom, float minScale) LessonNeeds131(LevelData l, bool level1)
        {
            if (level1) return (SceneBand131, SceneBoxBand131, SceneScale131);
            if (l == null) return (0, 0, 1);
            bool scene = l.Lesson == "chain" || l.Lesson == "bomb" || l.BoosterIntro?.Id == "wand";
            if (scene) return (SceneBand131, SceneBoxBand131, SceneScale131);
            if (l.Lesson != null || l.BoosterIntro != null) return (BoxBand131, l.BoosterIntro != null ? 64 : 0, LessonScale131);
            return (0, 0, 1);
        }

        /* PM_131 tur 4 (390 x 664): short of room, how far a lesson's bands and cells may give: a scene's band to its
           least (110 pt and the gaps); under it the box's two lines with the tap cue beside them (level 1: Jigo's one
           line, the cue under it); a scene lesson's cells to 40 pt. The others keep their bands and 44 pt. */
        public const float SceneMinCell131 = 40, SceneMinBox131 = 90 + Layout131.Gap + Layout131.BarGap, JigoMinBox131 = 62 + 30 + Layout131.Gap + Layout131.BarGap;
        public static (float topMin, float bottomMin, float minCell) LessonShort131(LevelData l, bool level1)
        {
            var needs = LessonNeeds131(l, level1);
            if (level1) return (SceneMinBand131, JigoMinBox131, SceneMinCell131);
            bool scene = l != null && (l.Lesson == "chain" || l.Lesson == "bomb" || l.BoosterIntro?.Id == "wand");
            return scene ? (SceneMinBand131, SceneMinBox131, SceneMinCell131) : (needs.top, needs.bottom, 44f);
        }

        /* The room between the HUD and the bar (for the tests). */
        public static (float top, float bottom) PlayRoom131(Vector2 screen, Vector4 safe) => (Hud54.TopBottom(screen, safe.y), Hud54.ButtonsTop(screen, safe.w));

        Bands131 Bands131() => Layout131.Bands(_screen, _safe, _board);

        /* A lane's way: its front cell to the frame's edge the way it goes. */
        Rect Path131(Cell front, Dir dir)
        {
            float s = _board.Cell, band = Mathf.Max(FrameBand, s * .25f);
            var r = new Rect(_board.Origin + new Vector2(front.X, front.Y) * s, Vector2.one * s);
            var b = new Rect(_board.Origin - Vector2.one * band, _board.Size + Vector2.one * band * 2);
            return dir switch
            {
                // PM_138 (Codex sonuc1 #7, 664: the one-line box over the board ran into the lit way): the way's strip goes
                // on past the frame to the screen's edge, and so does what a box keeps off
                Dir.L => Rect.MinMaxRect(Mathf.Min(b.xMin, 0), r.yMin, r.xMax, r.yMax),
                Dir.R => Rect.MinMaxRect(r.xMin, r.yMin, Mathf.Max(b.xMax, _screen.x), r.yMax),
                Dir.U => Rect.MinMaxRect(r.xMin, Mathf.Min(b.yMin, 0), r.xMax, r.yMax),
                _ => Rect.MinMaxRect(r.xMin, r.yMin, r.xMax, Mathf.Max(b.yMax, _screen.y))
            };
        }

        /* A lit piece as it is drawn (PM_131: "aydınlık = parçanın şekli"): each cell with its rim (3 pt) and each tab
           that sticks out of it (0.44 of a cell wide, 0.26 deep); not a square halo, which took in the neighbours. */
        public const float TabWide131 = .44f, TabDeep131 = .26f, Rim131 = 3;
        List<Rect> LitRects131(int p)
        {
            var list = new List<Rect>();
            if (p < 0 || p >= _session.Level.Pieces.Count || !_session.Board.IsPresent(p)) return list;
            float s = _board.Cell;
            foreach (var c in _session.Level.Pieces[p])
            {
                var r = CellRect127(c);
                list.Add(new Rect(r.x - Rim131, r.y - Rim131, r.width + 2 * Rim131, r.height + 2 * Rim131));
                foreach (Dir d in new[] { Dir.L, Dir.R, Dir.U, Dir.D })
                {
                    if (TravelRule.EdgeOf(_session.Board, c.X, c.Y, d) <= 0) continue;
                    var n = new Cell(c.X + d.Dx(), c.Y + d.Dy());
                    if (_session.Board.PieceAt(n) == p) continue;
                    float w = TabWide131 * s, h = TabDeep131 * s;
                    list.Add(d switch
                    {
                        Dir.L => new Rect(r.xMin - h, r.center.y - w / 2, h, w),
                        Dir.R => new Rect(r.xMax, r.center.y - w / 2, h, w),
                        Dir.U => new Rect(r.center.x - w / 2, r.yMin - h, w, h),
                        _ => new Rect(r.center.x - w / 2, r.yMax, w, h)
                    });
                }
            }
            return list;
        }

        /* The step's protected things (named for the audit): its lit pieces, its strips' ways, the chain rings,
           the walls; the bands; the bar the glove keeps out of. */
        void Protect131(TutorialSpotlight.Plan plan)
        {
            plan.Bands = Bands131();
            plan.Forbid = Rect.MinMaxRect(0, plan.Bands.BarTop, _screen.x, _screen.y);
            foreach (int p in plan.Lit) foreach (var r in LitRects131(p)) plan.Protect.Add(new Layout131.Item("lit" + p, r));
            int stripPiece = plan.HandPiece;
            foreach (var lane in plan.Strips)
            {
                int owner = _session.Board.PieceAt(lane.Key);
                plan.Protect.Add(new Layout131.Item("path" + (owner >= 0 ? owner : stripPiece), Path131(lane.Key, lane.Value)));
            }
            if (plan.Walls) foreach (var r in _board.WallRects127()) plan.Protect.Add(new Layout131.Item("wall", r));
            if (_bombMini130 != null) plan.Scene = _bombMini130.Frame;
            if (_wandMini131 != null) plan.Scene = _wandMini131.Frame;
        }

        // ---- PM_131 §4.8: the wand lesson's before/after ----

        WandMini131 _wandMini131;
        Board _wandBefore131;
        int _wandQuad131 = -1;
        public Rect WandMiniRect131 => _wandMini131 != null ? _wandMini131.Frame : Rect.zero;

        /* Called before a booster's use: the board as it was (only the wand's is kept). */
        void BeforeBooster131(Booster b)
        {
            if (b != Booster.Wand || _session == null) return;
            _wandBefore131 = _session.Board.Clone(); _wandQuad131 = _region21;
        }

        /* The "what happened" step of the wand lesson shows it; every other step takes it away. */
        void WandScene131(TutorialStep step)
        {
            bool want = step != null && step.metinAnahtari == "lesson_wand_what" && _wandBefore131 != null && _wandQuad131 >= 0 && _board != null;
            if (!want) { EndWandScene131(); return; }
            if (_wandMini131 != null) return;
            // PM_132 tur 2 (664): off the freed (lit) pieces too, and a place kept for the step's box
            var keep = Important127();
            foreach (int p in _session.WandFreed) if (_session.Board.IsPresent(p)) keep.Add(PieceRect130(p));
            float reserve = Mathf.Max(120f, LessonBox127.MeasureBoth(_screen, Texts.TutorialCopy("lesson_wand_what"), null, out _, false).y) + 8;
            Layout131.PlaceScene(Bands131(), WandMini131.Size(_screen), ChainMini127.MinHeight, keep, out var frame, out _, reserve);
            _wandMini131 = WandMini131.Show(_world, frame, _board, _wandBefore131, _wandQuad131, _session.WandChanged, _session.WandFreed);
        }

        void EndWandScene131()
        {
            if (_wandMini131 != null) Destroy(_wandMini131.gameObject);
            _wandMini131 = null;
        }

        /* The practice's task box keeps off: the practice piece and its ways out, the badges, the bar. */
        List<Rect> TaskKeep131(int piece)
        {
            var keep = new List<Rect>();
            foreach (var r in LitRects131(piece)) keep.Add(r);
            if (piece >= 0 && _session.Board.IsPresent(piece))
                foreach (var d in TravelRule.ExitDirs(_session.Board, piece))
                    foreach (var lane in _board.StripLanes127(piece, d)) keep.Add(Path131(lane.Key, d));
            keep.AddRange(Important127());
            return keep;
        }

        // ---- PM_131 §4.2: the red contact ----

        int _contactPiece131 = -1;
        Dir _contactDir131;
        float _contactDue131 = -1, _contactAt131 = -1;

        public const float WandRedHold136 = 1f;
        int _contactLast137 = -1;
        Dir _contactLastDir137;
        GameObject _contactRed137;   // the red now up (one per push)

        /* BoardView's touch moment (Knock): the red at once (level 1: 0.8 s, blinking twice). */
        void ContactFlash131(int piece, Dir dir)
        {
            if (_board == null || _session == null) return;
            // PM_137 §3: one red per push (a piece touching at once shows it on the press; its release's knock not again)
            if (piece == _contactLast137 && dir == _contactLastDir137 && _contactRed137 != null) { _contactAt131 = Time.unscaledTime; _contactDue131 = -1; return; }
            _contactLast137 = piece; _contactLastDir137 = dir;
            _contactAt131 = Time.unscaledTime; _contactDue131 = -1;
            if (_session.NailAt(piece) > 0) return;   // a lock: its ring came with the press
            if (GuideRepush133) return;                // PM_133 tur 2: level 1's push again before the stuck line
            var shapes = Contact131.Find(_board, piece, dir);
            // PM_133 §1: in a lesson's steps and level 1's guide the red blinks twice, 1.2 s, before any line
            bool slow = LongRed133;
            // PM_136 §2 (25): the wand lesson's tried piece: its red stays 1 s more (why it is stuck, while the line reads)
            float hold136 = _wandTry133 >= 0 && piece == _wandTry133 && TutorialActive ? WandRedHold136 : 0;
            // PM_137 §3 (7, the blind viewer: the first push's red "thin, one frame"): the chain lesson's try has the
            // wand's red (brighter, thicker, 1 s more). &zincirkirmizi137=0: as before
            if (hold136 == 0 && ChainTry137) hold136 = WandRedHold136;
            _contactRed137 = Contact131.Flash(_world, shapes, _board.Cell, slow ? RedSeconds133 : .5f, slow ? RedBlinks133 : 1, hold: hold136);
            // PM_138 (25's show ≤ 15 s; Codex sonuc1 #4: the red alone did not say why): a held red's line comes while the
            // red still shows (the tempo's result is its blinks, 0.9 s; the red stays 2.2 s)
            // PM_140 §1b.1: the red blinks on, the line does not wait for it (no "red" result any more)
            QaContact131 = shapes.Count;
        }

        bool ChainTry137 => TutorialActive && LessonStep127 is { tur: "hata", secim: "zincir" } &&
            (Host.Current == null || Host.Current.Query("zincirkirmizi137") != "0");

        /* A jam with no touch drawn (no room to slide): the red a moment after the event. */
        void Jammed131(int piece)
        {
            if (_drag == null || !_drag.Direction.HasValue) return;
            if (GuideRepush133) return;                // PM_133 tur 2: no red for a push again before the stuck line
            _contactPiece131 = piece; _contactDir131 = _drag.Direction.Value;
            _contactDue131 = Time.unscaledTime + .45f;
            _contactJam131 = Time.unscaledTime;
        }

        float _contactJam131 = -1;
        public static int QaContact131 = -1;

        void TickContact131()
        {
            if (_contactDue131 < 0 || Time.unscaledTime < _contactDue131) return;
            _contactDue131 = -1;
            if (_contactAt131 >= _contactJam131 - .05f) return;   // the touch already showed it
            if (_session != null && _session.Board.IsPresent(_contactPiece131)) ContactFlash131(_contactPiece131, _contactDir131);
        }

        // ---- the tester's view (&qa=1) ----

        /* The audit of the step on the screen (and the practice's task box): "[...]" and its rectangles. */
        void QaLayout131(StringBuilder sb)
        {
            var spot = _spotlight != null ? _spotlight : _guideLesson131;
            if (spot != null)
            {
                sb.Append(",\"aud\":").Append(Layout131.Json(spot.Audit131)).Append(",\"where\":").Append(spot.BoxWhere131);
                sb.Append(",\"mine\":[");
                bool first = true;
                foreach (var m in spot.Mine131)
                {
                    if (!first) sb.Append(','); first = false;
                    sb.Append("[\"").Append(m.Name).Append("\",").Append(Layout131.R(m.Rect).Substring(1));
                }
                sb.Append(']');
                if (spot.Praising131) sb.Append(",\"praise\":1");
                if (_stuckMini131 != null) sb.Append(",\"scene131\":").Append(Layout131.R(_stuckMini131.Frame));
            }
            if (_wandMini131 != null) sb.Append(",\"wand131\":").Append(Layout131.R(_wandMini131.Frame));
            if (_task130 != null && _task130.Root != null && _board != null)
            {
                var mine = new List<Layout131.Item> { new Layout131.Item("task", _task130.Rect) };
                var theirs = new List<Layout131.Item>();
                foreach (var r in TaskKeep131(_practicePiece130)) theirs.Add(new Layout131.Item("practice", r));
                var b = Bands131();
                theirs.Add(new Layout131.Item("hud", new Rect(0, 0, _screen.x, b.HudBottom)));
                theirs.Add(new Layout131.Item("bar", Rect.MinMaxRect(0, b.BarTop, _screen.x, _screen.y)));
                sb.Append(",\"taud\":").Append(Layout131.Json(Layout131.Audit(mine, theirs, _screen, _safe))).Append(",\"trect\":").Append(Layout131.R(_task130.Rect));
            }
            QaPraise140(sb);   // PM_140 tur 1
            QaBombScene140(sb);
        }

        // ---- PM_131 §1: the touch test's log (&qa=1) ----

        /* Every press on a level: where, the lesson's own things under it, the piece under it and the piece the step
           wants; "[qa-dokun-grab] n" follows when a drag really began. A lesson thing that swallows the press shows
           as a touch with things under it and no grab. */
        void QaTouch131(Vector2 pt)
        {
            if (!_qa130 || _board == null || _session == null) return;
            var inv = System.Globalization.CultureInfo.InvariantCulture;
            var sb = new StringBuilder("[qa-dokun] {\"x\":").Append(pt.x.ToString("0.#", inv)).Append(",\"y\":").Append(pt.y.ToString("0.#", inv));
            string key = TutorialActive ? _tutorialSteps[_tutorialAt].metinAnahtari : _guideLesson131 != null ? "guide" : _practice130 ? "practice" : "-";
            sb.Append(",\"step\":\"").Append(key).Append('"');
            sb.Append(",\"over\":[");
            var spot = _spotlight != null ? _spotlight : _guideLesson131;
            bool first = true;
            void Add(string n) { if (!first) sb.Append(','); first = false; sb.Append('"').Append(n).Append('"'); }
            if (spot != null) foreach (var m in spot.Mine131) if (m.Rect.Contains(pt)) Add(m.Name);
            if (_task130 != null && _task130.Root != null && _task130.Rect.Contains(pt)) Add("task");
            if (_stuckMini131 != null && _stuckMini131.Frame.Contains(pt)) Add("mini");
            if (_wandMini131 != null && _wandMini131.Frame.Contains(pt)) Add("wandmini");
            sb.Append(']');
            int piece = _board.GrabAt(pt, out _);
            int want = TutorialActive && (_tutorialSteps[_tutorialAt].tur == "surukle" || _tutorialSteps[_tutorialAt].tur == "hata") ? _tutorialMove.Piece : -1;
            sb.Append(",\"piece\":").Append(piece).Append(",\"want\":").Append(want).Append('}');
            Debug.Log(sb.ToString());
        }

        void QaGrab131(int piece)
        {
            if (_qa130) Debug.Log("[qa-dokun-grab] " + piece);
        }

        // ---- PM_131 §1: the font test's frame (&fonttest=1): every Turkish letter in the game's own font ----

        Transform _fontTest131;
        bool? _fontTestOn131;
        void FontTest131()
        {
            if (_fontTestOn131 == null) _fontTestOn131 = Host.Current.Query("fonttest") == "1";
            if (!_fontTestOn131.Value || _world == null || _fontTest131 != null) return;
            _fontTest131 = new GameObject("PM131 font test").transform;
            _fontTest131.SetParent(_world, false);
            var lines = new[] { (17f, "ÇçĞğİıÖöŞşÜü"), (17f, "Ücretsiz Değnek Çıkamadı İkisi"), (24f, "ÇçĞğİıÖöŞşÜü"),
                                (24f, "Ücretsiz Değnek Çıkamadı İkisi"), (34f, "Ücretsiz İkisi Ğğ") };
            float h = 40; foreach (var (pt, _) in lines) h += pt * 1.5f + 8;
            var panel = ShapeView.Create(_fontTest131, "panel", new Vector2(_screen.x - 16, h), 2, DebugOrder).Radius(16)
                .Fill(Draw.Hex("#FFF6E0")).Stroke(Draw.Hex("#2456D6"), 3);
            panel.transform.localPosition = Draw.W(_screen.x / 2, _screen.y / 2);
            float y = _screen.y / 2 - h / 2 + 24;
            foreach (var (pt, text) in lines)
            {
                var t = TextView.Create(_fontTest131, "sample", text, pt, Lesson127.Ink, order: DebugOrder + 2);
                t.transform.localPosition = Draw.W(_screen.x / 2, y + pt * .75f);
                y += pt * 1.5f + 8;
            }
        }
    }
}
