using ReverseSolver.Core;
using UnityEngine;

namespace ReverseSolver.Presentation
{
    /* PM_133_EK §1 (the wand lesson, 25): "try it, it sticks" first, like the other lessons (show, then tell):
       1. a piece in the jammed area lit, the glove and its strip: "Try sliding **this**." 2. the push jams (the red at
       its tabs, the bounce) 3. 1.0 s later: "This area is **jammed**!" 4. the wand, the area 5. the changed tabs glow
       gold 6. the same piece, the glove and its strip again, leaves: "Now it **got out**!" 7. "when". The wand is
       steered (GameSession.WandWantPiece) so that the piece tried is the one it frees, the way it was pushed. */
    public sealed partial class GameRoot
    {
        int _wandTry133 = -1, _wandTryQ133 = -1;
        public int WandTryPiece133 => _wandTry133;
        public int WandTryQuadrant133 => _wandTryQ133;

        void ResetEk133()
        {
            _wandTry133 = _wandTryQ133 = -1;
            if (_session != null) _session.WandWantPiece = -1;
        }

        /* The "try it" step's move: a piece the wand will free, pushed the way it will leave (it jams now). */
        bool WandTryMove133(out Move move)
        {
            move = default;
            if (_wandTry133 >= 0 && _session.Board.IsPresent(_wandTry133))
            {   // the step shown again (after the jam): the same move
                move = new Move(_wandTry133, _session.WandWantDir);
                return true;
            }
            int q = LessonPick.WandQuadrant(_session, out _);
            if (q < 0 || !LessonPick.WandTry(_session, q, out move)) return false;
            _wandTry133 = move.Piece; _wandTryQ133 = q;
            _session.WandWantPiece = move.Piece; _session.WandWantDir = move.Dir;
            if (_qa130 || Host.Debug) Debug.Log($"[ders] degnek dene parca {move.Piece} {move.Dir} bolge {q}");
            return true;
        }

        /* The "now slide this" step after the wand: the piece tried first. */
        bool WandTryFirst133(out Move move)
        {
            move = default;
            if (_wandTry133 < 0 || !LessonPick.LeaveDir133(_session, _wandTry133, out var d)) return false;
            if (_session.WandWantPiece == _wandTry133 && TravelRule.ExitDirs(_session.Board, _wandTry133).Contains(_session.WandWantDir) &&
                _session.Probe(_wandTry133, _session.WandWantDir).Exit) d = _session.WandWantDir;
            move = new Move(_wandTry133, d);
            return true;
        }

        /* The quadrant the lesson's wand goes to: the try's own. */
        int WandLessonQuadrant133(int q) => _wandTryQ133 >= 0 && _regions21 != null && _regions21[_wandTryQ133] ? _wandTryQ133 : q;

        /* Step 6's praise: "Now it got out!" in place of "Great!" (the piece tried). */
        string PraiseText133(TutorialStep step) =>
            step.secim == "acilan" && _wandTry133 >= 0 && _tutorialMove.Piece == _wandTry133 ? Texts.TutorialCopy("lesson_wand_out") : null;
    }
}
