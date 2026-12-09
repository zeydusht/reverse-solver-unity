using UnityEngine;

namespace ReverseSolver.Presentation
{
    /* PM_137 §3, the lessons' small fixes. "Great!" (a move's praise) comes when the move's result is over (the piece
       out of the board, its flight and its trail done): show first, then tell. &ovgu137=0: at once, as before. */
    public sealed partial class GameRoot
    {
        (bool last, string text)? _praiseDue137;
        float _praiseAt137 = -1;
        bool Praise137On => Host.Current == null || Host.Current.Query("ovgu137") != "0";
        bool? _counter137;   // read once: RefreshPlaying runs every frame
        bool Counter137On => _counter137 ??= Host.Current == null || Host.Current.Query("sayac137") != "0";

        /* Level 1's guide (P21's PieceRemoved): its "Great!" waits too; the next step or free play counts from it.
           true: the praise waits (the caller returns). */
        bool? _guidePraiseDue137;
        int _guidePraiseFrame137;
        bool GuidePraiseLater137(bool last)
        {
            if (!Praise137On || _guideLesson131 == null) return false;
            _guideLesson131.HideGuide137();
            _guidePraiseDue137 = last; _guidePraiseFrame137 = Time.frameCount;
            if (last) _guideFreeAt131 = 1e9f; else _p21AdvanceAt = 1e9f;   // no step, no free play, no press before it
            return true;
        }

        /* PM_138 §2.3: "Great!" 0.3 s after the move's result is over (the piece out, its trail done); the >= 1.0 s with no
           words is for the explaining lines only. &ovgu138=0: at once (PM_137). */
        public const float PraiseDelay138 = .3f;
        bool? _praiseLate138;
        bool PraiseQuiet138 => Time.unscaledTime - _lastResEnd133 >= ((_praiseLate138 ??= Host.Current == null || Host.Current.Query("ovgu138") != "0") ? PraiseDelay138 : 0);

        /* Each frame while playing (after TickTempo133): the praise once nothing plays. */
        void TickPraise137()
        {
            if (_guidePraiseDue137.HasValue && !Busy133 && PraiseQuiet138 && Time.frameCount > _guidePraiseFrame137)
            {
                bool lastG = _guidePraiseDue137.Value;
                _guidePraiseDue137 = null;
                float nowG = Time.unscaledTime;
                _guideLesson131?.Success(lastG, true);
                if (lastG) _guideFreeAt131 = nowG + TutorialSpotlight.PraiseSeconds131; else _p21AdvanceAt = nowG + TutorialSpotlight.PraiseSeconds131;
                if (_qa130) Debug.Log($"[qa-ev] praise gap={(nowG - _lastResEnd133).ToString("0.00", System.Globalization.CultureInfo.InvariantCulture)}");
            }
            if (_praiseDue137 == null || Busy133 || !PraiseQuiet138) return;
            var (last, text) = _praiseDue137.Value;
            _praiseDue137 = null;
            if (_spotlight == null || _session == null) return;
            float now = Time.unscaledTime;
            if (_session.IsOver) { _spotlight.Success(last); return; }
            _spotlight.Success(last, true, text);
            _praiseAt137 = now;
            if (_tutorialUntil >= 0) _tutorialUntil = now + TutorialSpotlight.PraiseSeconds131;
            if (_qa130) Debug.Log($"[qa-ev] praise gap={(now - _lastResEnd133).ToString("0.00", System.Globalization.CultureInfo.InvariantCulture)}");
        }
    }
}
