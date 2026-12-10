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
