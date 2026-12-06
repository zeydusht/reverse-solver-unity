using System.Collections.Generic;

namespace ReverseSolver.Core
{
    /* PM_133 §3.4: a booster lesson's "now use what it opened" step: one of the pieces the booster freed (it could
       not leave before the booster, it can now) leaves; the preferred ones first (the wand's freed, the booster's
       target), then any newly free one, then any free one. */
    public static partial class LessonPick
    {
        /* The pieces that can leave now (no lock, a real exit). */
        public static HashSet<int> Leavers133(GameSession s)
        {
            var set = new HashSet<int>();
            foreach (int p in s.Board.PresentPieces()) if (LeaveDir133(s, p, out _)) set.Add(p);
            return set;
        }

        public static bool LeaveDir133(GameSession s, int p, out Dir dir)
        {
            dir = Dir.U;
            if (!s.Board.IsPresent(p) || s.NailAt(p) > 0) return false;
            foreach (var d in TravelRule.ExitDirs(s.Board, p))
                if (s.Probe(p, d).Exit) { dir = d; return true; }
            return false;
        }

        public static bool FreedMove133(GameSession s, ICollection<int> before, IEnumerable<int> prefer, out Move move)
        {
            move = default;
            var order = new List<int>();
            if (prefer != null) order.AddRange(prefer);
            foreach (int p in s.Board.PresentPieces()) order.Add(p);
            foreach (int p in order)
            {
                if (before != null && before.Contains(p)) continue;
                if (LeaveDir133(s, p, out var d)) { move = new Move(p, d); return true; }
            }
            return Free(s, out move);
        }
    }
}
