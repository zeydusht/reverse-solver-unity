using System.Collections.Generic;
using System.Text;
using ReverseSolver.Core;
using UnityEngine;

namespace ReverseSolver.Presentation
{
    /* PM_140 §1b, the lessons keep no one waiting:
         1. the next line comes as the move's animation ends (the piece's slide, bounce or flight and the obstacle's own
            answer: a lock breaking, a cut, a blast); PM_133's 1.0 s with no words is gone, the red holds nothing;
         2. only that animation holds the input: no timer, line or "Great!" does ("Great!" is a short word where the
            piece was, TickPraise137, while the next step comes);
         3. an explanation (and a "try it" step's stuck line) goes on a tap 0.3 s after it shows, or at once on a press
            on a piece, which the next step then takes if it lets that piece move (PressThrough140);
         4. after a lesson shows its rule the board is free: a "surukle" step's piece is a suggestion (TutorialStep.oneri,
            the hand and its strip, no dark), any piece plays;
         5. the unasked first support only on level 1, the 5 s hint only on levels 1-3 (SoftScope133). */
    public sealed partial class GameRoot
    {
        public const float Gate140 = .3f;
        /* A jam's bounce (the slide into the neighbour and back, .18 + .18 s): the stuck line right after it. */
        public const float JamSeconds140 = .35f, StuckAfter140 = .3f;
        /* The lock breaking (its burst .35 s). */
        public const float LockOpenSeconds140 = .35f;
        int _praisePiece140 = -1;

        /* The deal's own length on this board (BoardView.Deal: .34 s, the far corner .022 s a step later). */
        float DealSeconds140
        {
            get
            {
                var l = _session?.Level;
                return l == null ? .3f : Mathf.Min(.3f, .34f + (l.Width - 1 + l.Height - 1) * .022f);   // the box shows as the deal lands
            }
        }

        /* A suggestion step: over after this exit? (bitis "zincir_acik": once the chained pair can leave) */
        bool OneriDone140(TutorialStep step)
        {
            if (step.bitis == "zincir_acik")
                return _lessonPiece126 < 0 || !_session.Board.IsPresent(_lessonPiece126) || TravelRule.ExitDirs(_session.Board, _lessonPiece126).Count > 0;
            return true;
        }

        /* A line (an explanation, a stuck line) and a press on a piece: the line goes at once; the next step takes the
           press if it lets that piece move (true: handled). */
        bool PressThrough140(Vector2 pt)
        {
            if (_board == null || _board.GrabAt(pt, out _) < 0) return false;
            Haptics.Button();
            NextScriptedTutorial();
            if (!TutorialActive) { Press(pt); return true; }   // the show is over: an ordinary press
            if (_lessonWaiting127 || _spotlight == null) return true;
            PressStep140(pt, _tutorialSteps[_tutorialAt]);
            return true;
        }

        /* A press in a step with a piece to play: the step's piece (surukle, hata), or any (serbest, a suggestion). */
        void PressStep140(Vector2 pt, TutorialStep step)
        {
            if (step.tur == "serbest" || step.tur == "surukle" && step.oneri) { PressFree130(pt); return; }
            if (step.tur != "surukle" && step.tur != "hata") return;
            int target = _board.GrabAt(pt, out bool outside);
            if (target != _tutorialMove.Piece) { _spotlight?.Restart(); return; }
            if (step.tur == "hata") PressLocked130(target);   // PM_130 §2.2: the lock's rattle as it refuses
            _tutorialPress = pt;
            if (_drag.Press(target, pt.x, pt.y, Time.unscaledTimeAsDouble, outside)) BeginGesture(pt);
        }

        /* PM_140 (blind viewer on 25: "değneğin tam etkisini göremedim"): the line after the wand (or the scissors)
           comes at once, but its hand sat on the gold edges the wand had just flattened and hid them. The hand waits
           until those have shown (the board is free meanwhile: no one waits for it). */
        float _meltEndsAt140 = -1f;
        TutorialSpotlight _handHidden140;
        void HandAfterMelt140()
        {
            _handHidden140 = null;
            if (_spotlight == null || _spotlight.Hand == null || Time.unscaledTime >= _meltEndsAt140) return;
            _spotlight.ShowHand(false);
            _handHidden140 = _spotlight;
        }
        void TickHand140()
        {
            if (_handHidden140 == null || Time.unscaledTime < _meltEndsAt140) return;
            if (_spotlight == _handHidden140) _spotlight.ShowHand(true);
            _handHidden140 = null;
        }

        /* PM_140 tur 1 (blind viewer on 25, k12: "Şimdi çıktı!" over the task box's corner): the praise's place is
           above the cell, else on it (the piece has left), else under it: the first that meets no box, the HUD or the
           bar. The rect counts its 24 pt rise. */
        TextView _praiseLabel140;
        Vector2 _praiseAt140, _praiseLast140;
        float _praiseRise140, _praiseFade140;
        bool _praiseRoom140;

        /* The praise's place and alpha for this frame: the tween sets its rise and fade, this keeps it off every box. */
        void PlacePraise140()
        {
            if (_praiseLabel140 == null || _board == null) return;
            var s = PraiseSpot140(_praiseAt140, _praiseLabel140.Width, _praiseLabel140.Height, _praiseRoom140 ? _praiseLast140 : (Vector2?)null);
            _praiseRoom140 = s.HasValue;
            if (s.HasValue) _praiseLast140 = s.Value;
            _praiseLabel140.transform.localPosition = Draw.W(_praiseAt140 + _praiseLast140 + new Vector2(0, -_praiseRise140));
            _praiseLabel140.Alpha = _praiseRoom140 ? _praiseFade140 : 0;   // no room: no words, the glow and the tick say it
        }
        static readonly float[] PraiseRows140 = { -.8f, 0f, .8f, -1.6f, 1.6f };
        /* null: no room anywhere near (a box over the board at that place): no words then, the glow and the tick say it. */
        Vector2? PraiseSpot140(Vector2 at, float w, float h, Vector2? now = null)
        {
            var keep = PraiseKeep140();
            if (now.HasValue && Free140(PraiseRect140(at + now.Value, w, h), keep)) return now;
            foreach (float row in PraiseRows140)
            {
                var o = new Vector2(0, row * _board.Cell);
                if (Free140(PraiseRect140(at + o, w, h), keep)) return o;
            }
            return null;
        }
        static Rect PraiseRect140(Vector2 c, float w, float h) => Rect.MinMaxRect(c.x - w / 2 - 4, c.y - h / 2 - 28, c.x + w / 2 + 4, c.y + h / 2 + 4);
        bool Free140(Rect r, List<Rect> keep)
        {
            if (r.xMin < 0 || r.xMax > _screen.x || r.yMin < 0 || r.yMax > _screen.y) return false;
            foreach (var k in keep) if (k.Overlaps(r)) return false;
            return true;
        }
        List<Rect> PraiseKeep140()
        {
            var keep = new List<Rect>();
            if (_task130 != null && _task130.Root != null) keep.Add(_task130.Rect);
            var spot = _spotlight != null ? _spotlight : _guideLesson131;
            if (spot != null && spot.BoxRect.width > 0) keep.Add(spot.BoxRect);
            var b = Bands131();
            keep.Add(new Rect(0, 0, _screen.x, b.HudBottom));
            keep.Add(Rect.MinMaxRect(0, b.BarTop, _screen.x, _screen.y));
            return keep;
        }
        /* The tester's audit of the praise (&qa=1): "praisextask", "praisexbox", ... as the step's own things. */
        void QaPraise140(StringBuilder sb)
        {
            if (_praiseLabel140 == null || _praiseLabel140.Alpha < .05f) return;
            var p = _praiseLabel140.transform.localPosition;   // under the toast root, at the world's origin: screen points
            var c = new Vector2(p.x, -p.y);
            var r = Rect.MinMaxRect(c.x - _praiseLabel140.Width / 2, c.y - _praiseLabel140.Height / 2, c.x + _praiseLabel140.Width / 2, c.y + _praiseLabel140.Height / 2);
            var mine = new List<Layout131.Item> { new Layout131.Item("praise", r) };
            var theirs = new List<Layout131.Item>();
            if (_task130 != null && _task130.Root != null) theirs.Add(new Layout131.Item("task", _task130.Rect));
            var spot = _spotlight != null ? _spotlight : _guideLesson131;
            if (spot != null && spot.BoxRect.width > 0) theirs.Add(new Layout131.Item("box", spot.BoxRect));
            var b = Bands131();
            theirs.Add(new Layout131.Item("hud", new Rect(0, 0, _screen.x, b.HudBottom)));
            theirs.Add(new Layout131.Item("bar", Rect.MinMaxRect(0, b.BarTop, _screen.x, _screen.y)));
            sb.Append(",\"paud\":").Append(Layout131.Json(Layout131.Audit(mine, theirs, _screen, _safe)));
        }

        /* PM_140 tur 1 (Codex 8; blind viewer on 11 twice: the scene cut the lit 7 bomb): every bomb's whole cell, the
           lit piece as the player sees it (Important127 keeps only the middle half, which the boxes use). The bomb
           lesson's scene keeps off these, and the tester audits it. */
        List<Rect> BombBalls140()
        {
            var list = new List<Rect>();
            if (_board == null || _session == null) return list;
            var l = _session.Level; float s = _board.Cell;
            for (int p = 0; p < l.Pieces.Count; p++)
                if (_session.Board.IsPresent(p) && _session.FuseAt(p) > 0)
                    list.Add(new Rect(CellCenter127(l.Pieces[p][0]) - Vector2.one * s * .5f, Vector2.one * s));
            return list;
        }
        void QaBombScene140(StringBuilder sb)
        {
            if (_bombMini130 == null || _board == null) return;
            var mine = new List<Layout131.Item> { new Layout131.Item("scene", _bombMini130.Frame) };
            var theirs = new List<Layout131.Item>();
            foreach (var r in BombBalls140()) theirs.Add(new Layout131.Item("bomb", r));
            var b = Bands131();
            theirs.Add(new Layout131.Item("hud", new Rect(0, 0, _screen.x, b.HudBottom)));
            theirs.Add(new Layout131.Item("bar", Rect.MinMaxRect(0, b.BarTop, _screen.x, _screen.y)));
            var spot = _spotlight != null ? _spotlight : _guideLesson131;
            if (spot != null && spot.BoxRect.width > 0) theirs.Add(new Layout131.Item("box", spot.BoxRect));
            sb.Append(",\"baud\":").Append(Layout131.Json(Layout131.Audit(mine, theirs, _screen, _safe)));
        }

        /* "Great!" (or the step's own praise) rising where the piece was. */
        void PraiseToast140(string text)
        {
            string word = Lesson127.Plain(text ?? Lang.T("Great!", "Harika!"));
            if (_board != null && _session != null && _praisePiece140 >= 0 && _praisePiece140 < _session.Level.Pieces.Count)
                LessonToast126(_praisePiece140, word);
            UiSounds.Request(UiSounds.Kind.Tick);
        }
    }
}
