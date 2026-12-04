using System.Collections.Generic;
using ReverseSolver.Core;
using UnityEngine;

namespace ReverseSolver.Presentation
{
    /* PM_127: the lessons' language v2 (Lesson127, TutorialSpotlight.Lesson): what each step lights, where the hand
       goes, the box's line, the chain's little scene; the lesson starts 0.3 s after the board has settled (the dive
       over); a "Devam" step goes on only from its button, a short word goes on by itself (sure), a step with a move
       ends with "Harika!" (ovgu). */
    public sealed partial class GameRoot
    {
        float _lessonReadyAt127 = -1, _lessonAutoAt127 = -1;
        bool _lessonWaiting127;
        ChainMini127 _keepMini127;

        bool LastLessonStep127 => _tutorialAt + 1 >= _tutorialSteps.Count;
        TutorialSpotlight.Plan _plan127;

        /* For the editor's lesson checks (PM_127 §4, PlayMode): the screen as an iPhone's (pixels, scale), and what the
           lesson shows now. */
        public static Vector2Int? ForcedScreen127;
        public static float ForcedDpr127 = 3;
        public bool LessonOn127 => TutorialActive && _spotlight != null && !_lessonWaiting127;
        public TutorialStep LessonStep127 => TutorialActive ? _tutorialSteps[_tutorialAt] : null;
        public TutorialSpotlight.Plan LessonPlan127 => _plan127;
        public TutorialSpotlight LessonSpotlight127 => _spotlight;
        public Move LessonMove127 => _tutorialMove;
        public Vector2 ScreenPt127 => _screen;
        public BoardView Board127 => _board;
        public (int target, int jx, int jy, bool vertical) LessonBoosterTarget127 => (_boosterTarget, _boosterJoint.x, _boosterJoint.y, _boosterJoint.vertical);

        void ResetLesson127()
        {
            _lessonOpener126 = _lessonPiece126 = -1;
            _lessonReadyAt127 = Time.unscaledTime + .8f;   // the deal (~0.5 s), then 0.3 s
            _lessonAutoAt127 = -1;
            _lessonWaiting127 = false;
            if (_keepMini127 != null) Destroy(_keepMini127.gameObject);
            _keepMini127 = null;
        }

        /* Called every frame while playing. */
        void TickLesson127()
        {
            if (_diving) _lessonReadyAt127 = Time.unscaledTime + .3f;
            if (_lessonWaiting127 && !_diving && Time.unscaledTime >= _lessonReadyAt127)
            {
                _lessonWaiting127 = false;
                if (TutorialActive) ShowScriptedTutorial();
            }
            if (TutorialActive && _lessonAutoAt127 > 0 && Time.unscaledTime >= _lessonAutoAt127 && _tutorialUntil < 0)
            {
                _lessonAutoAt127 = -1;
                NextScriptedTutorial();
            }
        }

        /* The step's spotlight waits for the board (true: not yet). */
        bool HoldLesson127()
        {
            if (!_diving && Time.unscaledTime >= _lessonReadyAt127) return false;
            _lessonWaiting127 = true;
            return true;
        }

        /* A step's move was made (or its booster used). */
        void LessonDone127(TutorialStep step)
        {
            bool last = LastLessonStep127;
            var at = _spotlight != null ? _spotlight.LitBounds : new Rect(_board.Origin, _board.Size);
            _spotlight?.Success(last);
            if (step.ovgu || step.tur == "booster" || step.tur == "booster_hedef")
                Praise127.Show(_world, at.center, _screen);   // over the lit things (the box sits right above them)
        }

        /* PM_127 §3.5: the hammer chosen in its lesson: one piece lit with the hand tapping it and one line ("Bir parçaya
           vur, KIRILSIN!") over the selection; the tap itself goes through the booster's own selection. */
        void HammerTarget127()
        {
            if (_board == null || !TutorialScript.BoosterTarget(_session, Booster.Hammer, out _boosterTarget, out _boosterJoint)) return;
            var step = new TutorialStep { tur = "booster_hedef", booster = "hammer", metinAnahtari = "lesson_hammer_target" };
            _plan127 = Plan127(step, Booster.Hammer);
            if (_spotlight != null) Destroy(_spotlight.gameObject);
            _spotlight = TutorialSpotlight.Lesson(_world, _screen, _board, _plan127);
        }

        /* The lesson's counter: the lock's moves left, or the bomb's. */
        int Counter127(TutorialStep step)
        {
            var s = _session;
            for (int p = 0; p < s.Level.Pieces.Count; p++)
            {
                if (!s.Board.IsPresent(p)) continue;
                if (step.engel == "bomb" && s.FuseAt(p) > 0) return s.FuseAt(p);
                if (step.engel != "bomb" && s.NailAt(p) > 0) return s.NailAt(p);
            }
            return 0;
        }

        int ChainPair127()
        {
            if (_lessonPiece126 >= 0 && _lessonPiece126 < _session.Level.Pieces.Count && _session.Level.Pieces[_lessonPiece126].Length > 1) return _lessonPiece126;
            for (int p = 0; p < _session.Level.Pieces.Count; p++) if (_session.Level.Pieces[p].Length > 1 && _session.Board.IsPresent(p)) return p;
            return -1;
        }

        /* The chain lesson's pair, its stopping piece and the way (found once, kept for the steps after). */
        bool ChainLesson127(out int pair, out int opener, out Dir dir, out Cell endA)
        {
            pair = opener = -1; dir = Dir.R; endA = default;
            if (_lessonOpener126 < 0 || _lessonPiece126 < 0)
            {
                if (!TutorialScript.LessonChain(_session, out var jam, out var op)) return false;
                _lessonPiece126 = jam.Piece; _lessonDir126 = jam.Dir; _lessonOpener126 = op;
            }
            pair = _lessonPiece126; opener = _lessonOpener126; dir = _lessonDir126;
            var cells = _session.Level.Pieces[pair];
            endA = cells[0];
            // B is the end whose way out runs into the opener; A the other
            foreach (var c in cells)
            {
                bool meets = false;
                for (var n = c.Step(dir); _session.Level.OnBoard(n); n = n.Step(dir))
                    if (System.Array.IndexOf(_session.Level.Pieces[opener], n) >= 0) { meets = true; break; }
                if (!meets) { endA = c; break; }
            }
            return true;
        }

        Rect CellRect127(Cell c, float grow = 0) =>
            new Rect(_board.Origin + new Vector2(c.X - grow / 2, c.Y - grow / 2) * _board.Cell, Vector2.one * _board.Cell * (1 + grow));
        Vector2 CellCenter127(Cell c) => _board.Origin + new Vector2(c.X + .5f, c.Y + .5f) * _board.Cell;

        /* The things the hand must not cover (and the editor's check measures): a lock's badge, a bomb's number, a chain's
           rings, the walls. */
        public List<Rect> Important127()
        {
            var list = new List<Rect>();
            if (_board == null) return list;
            var l = _session.Level; float s = _board.Cell;
            for (int p = 0; p < l.Pieces.Count; p++)
            {
                if (!_session.Board.IsPresent(p)) continue;
                var c0 = CellCenter127(l.Pieces[p][0]);
                if (_session.NailAt(p) > 0) list.Add(new Rect(c0 - Vector2.one * s * .3f, Vector2.one * s * .6f));
                if (_session.FuseAt(p) > 0) list.Add(new Rect(c0 - Vector2.one * s * .25f, Vector2.one * s * .5f));
                if (l.Pieces[p].Length > 1)
                    foreach (var c in l.Pieces[p]) list.Add(new Rect(CellCenter127(c) - Vector2.one * s * .27f, Vector2.one * s * .54f));
            }
            list.AddRange(_board.WallRects127());
            return list;
        }

        TutorialSpotlight.Plan Plan127(TutorialStep step, Booster booster)
        {
            var plan = new TutorialSpotlight.Plan();
            var l = _session.Level; float s = _board.Cell;
            string text = Texts.TutorialCopy(step.metinAnahtari);
            if (string.IsNullOrEmpty(step.secim) && step.tur == "hata") text = Texts.TutorialErrorDrag(_tutorialMove.Dir);
            else if (string.IsNullOrEmpty(step.secim) && step.tur == "surukle") text = Texts.TutorialDrag(_tutorialMove.Dir);
            if (text.Contains("{0}")) text = string.Format(text, Counter127(step));
            plan.Text = text;
            plan.StuckText = Texts.TutorialCopy(step.metinAnahtari + "_stuck");
            plan.Button = step.devam;
            plan.Top = Hud54.TopBottom(_screen, _safe.y) + 6;
            plan.Bottom = _screen.y - _safe.w - 6;
            plan.Avoid = Important127();
            bool move = step.tur == "surukle" || step.tur == "hata";
            string isik = step.isik;
            if (string.IsNullOrEmpty(isik))
                isik = move ? "hedef" : step.engel == "chain" ? "zincir" : step.engel == "nail" ? "kilit" : step.engel == "bomb" ? "bomba" : step.engel == "wall" ? "duvar" : "";
            foreach (var token in isik.Split(','))
            {
                switch (token.Trim())
                {
                    case "hedef": if (move) plan.Lit.Add(_tutorialMove.Piece); break;
                    case "zincir": { int p = ChainPair127(); if (p >= 0) plan.Lit.Add(p); break; }
                    case "acici": if (_lessonOpener126 >= 0) plan.Lit.Add(_lessonOpener126); break;
                    case "duvar": plan.Walls = true; break;
                    case "duvar_parca": if (_lessonPiece126 >= 0) plan.Lit.Add(_lessonPiece126); break;
                    case "kilit": for (int p = 0; p < l.Pieces.Count; p++) if (_session.Board.IsPresent(p) && _session.NailAt(p) > 0) { plan.Lit.Add(p); break; } break;
                    case "bomba": for (int p = 0; p < l.Pieces.Count; p++) if (_session.Board.IsPresent(p) && _session.FuseAt(p) > 0) { plan.Lit.Add(p); break; } break;
                }
            }
            foreach (var token in (step.yari ?? "").Split(','))
            {
                switch (token.Trim())
                {
                    case "zincir_a": if (ChainLesson127(out _, out _, out _, out var a)) plan.Half.Add(CellRect127(a, .06f)); break;
                    case "bomba":
                        for (int p = 0; p < l.Pieces.Count; p++)
                            if (_session.Board.IsPresent(p) && _session.FuseAt(p) > 0) { foreach (var c in l.Pieces[p]) plan.Half.Add(CellRect127(c, .06f)); break; }
                        break;
                }
            }
            if (step.mini > 0 && ChainLesson127(out int pair, out int opener, out var dir, out var endA))
            {
                plan.Mini = step.mini; plan.MiniPair = pair; plan.MiniOpener = opener; plan.MiniDir = dir; plan.MiniEndA = endA;
            }
            if (move && _session.Board.IsPresent(_tutorialMove.Piece))
            {
                var cells = l.Pieces[_tutorialMove.Piece];
                plan.HandOn = true; plan.HandDir = _tutorialMove.Dir;
                plan.HandCell = CellCenter127(cells[0]);
                if (cells.Length > 1)
                {
                    // a chained pair: the end whose way is open (A)
                    if (step.secim == "zincir" && ChainLesson127(out _, out _, out _, out var a)) plan.HandCell = CellCenter127(a);
                    else
                        foreach (var c in cells) { var n = c.Step(_tutorialMove.Dir); if (!l.OnBoard(n) || _session.Board.PieceAt(n) < 0) { plan.HandCell = CellCenter127(c); break; } }
                }
                else
                {
                    float x0 = float.MaxValue, y0 = float.MaxValue, x1 = float.MinValue, y1 = float.MinValue;
                    foreach (var c in cells) { x0 = Mathf.Min(x0, c.X); y0 = Mathf.Min(y0, c.Y); x1 = Mathf.Max(x1, c.X + 1); y1 = Mathf.Max(y1, c.Y + 1); }
                    plan.HandCell = _board.Origin + new Vector2(x0 + x1, y0 + y1) / 2 * s;
                }
                // PM_127 §2.3: the piece's path strip the way out, drawn already; a chained pair's "try it" step shows
                // only the end under the hand (A), its leaving step both ends
                plan.Strips = _board.StripLanes127(_tutorialMove.Piece, _tutorialMove.Dir);
                if (cells.Length > 1 && step.tur == "hata")
                {
                    var hand = new Cell(Mathf.FloorToInt((plan.HandCell.x - _board.Origin.x) / s), Mathf.FloorToInt((plan.HandCell.y - _board.Origin.y) / s));
                    plan.Strips = new List<KeyValuePair<Cell, Dir>> { new KeyValuePair<Cell, Dir>(hand, _tutorialMove.Dir) };
                }
            }
            if (step.tur == "booster")
                plan.Slot = _bar.RectOf(booster);
            if (step.tur == "booster_hedef")
            {
                plan.HandOn = true; plan.HandTap = true;
                if (booster == Booster.Scissors)
                {
                    var a = new Cell(_boosterJoint.x, _boosterJoint.y);
                    var b = new Cell(_boosterJoint.x - (_boosterJoint.vertical ? 1 : 0), _boosterJoint.y - (_boosterJoint.vertical ? 0 : 1));
                    int pa = _session.Board.PieceAt(a), pb = _session.Board.PieceAt(b);
                    if (pa >= 0) plan.Lit.Add(pa);
                    if (pb >= 0 && pb != pa) plan.Lit.Add(pb);
                    plan.HandCell = _board.Origin + new Vector2((_boosterJoint.x + (_boosterJoint.vertical ? 0 : .5f)) * s,
                        (_boosterJoint.y + (_boosterJoint.vertical ? .5f : 0)) * s);
                }
                else if (_boosterTarget >= 0)
                {
                    plan.Lit.Add(_boosterTarget);
                    plan.HandCell = CellCenter127(l.Pieces[_boosterTarget][0]);
                }
            }
            return plan;
        }
    }
}
