using System.Collections.Generic;

namespace ReverseSolver.Core
{
    /* PM_133 §3.4: a booster lesson's "now use what it opened" step: one of the pieces the booster freed (it could
       not leave before the booster, it can now) leaves; the preferred ones first (the wand's freed, the booster's
       target), then any newly free one, then any free one. */
    public static partial class LessonPick
    {
        /* PM_133_EK §1 (the wand lesson's "try it" step): a piece wholly in the wand's quadrant that cannot leave now and
           that the wand there would let leave: the move that jams now (the way it will leave after the wand). The one
           nearest the quadrant's middle first (it reads as "this area"). */
        public static bool WandTry(GameSession s, int quadrant, out Move jam)
        {
            jam = default;
            if (quadrant < 0) return false;
            var region = WandRegion.Quadrant(s.Level, quadrant);
            float cx = region.X + region.Width / 2f, cy = region.Y + region.Height / 2f, best = float.MaxValue;
            bool found = false;
            foreach (int p in s.Board.PresentPieces())
            {
                var cells = s.Board.CellsOf(p);
                if (cells.Length != 1) continue;   // a single piece (no chain): the try reads plainly
                if (!region.Contains(cells[0])) continue;
                if (!s.WandWouldFree(quadrant, p, out var dir)) continue;
                if (s.Probe(p, dir).Exit) continue;
                float d = (cells[0].X + .5f - cx) * (cells[0].X + .5f - cx) + (cells[0].Y + .5f - cy) * (cells[0].Y + .5f - cy);
                if (d < best) { best = d; jam = new Move(p, dir); found = true; }
            }
            return found;
        }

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
