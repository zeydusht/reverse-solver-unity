using System;
using System.Collections.Generic;

namespace ReverseSolver.Core
{
    /* What each lesson step works on, found on the board, not by number (PM_126 §5, PM_127, PM_130 §2). One place for
       the game's lessons (Presentation's TutorialScript), the lesson boards' generator (Editor LessonSlots130) and the
       lesson checks (LessonCheck130, EditMode tests), so the three never disagree about which piece a step means.
       Everything here only reads the session. */
    public static partial class LessonPick
    {
        /* A plain piece: present, one cell, no lock, no bomb. */
        public static bool Plain(GameSession s, int p) =>
            s.Board.IsPresent(p) && s.NailAt(p) == 0 && !s.Level.Bombs.ContainsKey(p) && s.Level.Pieces[p].Length == 1;

        /* Present pieces, the authored solution's order first, then the board's. */
        public static List<int> Order(GameSession s)
        {
            var order = new List<int>();
            foreach (var m in s.Level.Solution) if (s.Board.IsPresent(m.Piece) && !order.Contains(m.Piece)) order.Add(m.Piece);
            for (int p = 0; p < s.Level.Pieces.Count; p++) if (s.Board.IsPresent(p) && !order.Contains(p)) order.Add(p);
            return order;
        }

        // ---- PM_126 / PM_127 (moved from TutorialScript) ----

        /* A free piece that is not the lesson's obstacle and can leave now: the solution's order first. */
        public static bool Free(GameSession s, out Move move)
        {
            var b = s.Board; var l = s.Level;
            foreach (var m in l.Solution)
                if (Plain(s, m.Piece) && s.Probe(m.Piece, m.Dir).Exit) { move = m; return true; }
            for (int p = 0; p < l.Pieces.Count; p++)
                if (Plain(s, p)) { var ways = TravelRule.ExitDirs(b, p); if (ways.Count > 0) { move = new Move(p, ways[0]); return true; } }
            move = default;
            return false;
        }

        /* PM_127 §3.3: a plain piece that can leave now and after which the (first) bomb's piece can leave. */
        public static bool FreeForBomb(GameSession s, out Move move)
        {
            int bomb = Bomb1(s);
            if (bomb >= 0 && BombOpener(s, bomb, out move)) return true;
            return Free(s, out move);
        }

        /* The chained pair and the way where one end is free and the other is stopped by a single piece that can
           leave now (opener); with that piece gone the pair leaves that way. */
        public static bool Chain(GameSession s, out Move jam, out int opener)
        {
            var b = s.Board; var l = s.Level;
            jam = default; opener = -1;
            for (int pair = 0; pair < l.Pieces.Count; pair++)
            {
                if (l.Pieces[pair].Length < 2 || !b.IsPresent(pair)) continue;
                foreach (var d in DirExt.All)
                {
                    var lim = TravelRule.Limit(b, pair, d);
                    if (lim.Exit || lim.Blocker < 0 || l.Pieces[lim.Blocker].Length > 1 || !TravelRule.CanExit(b, lim.Blocker)) continue;
                    var after = b.Clone(); after.Remove(lim.Blocker);
                    if (!TravelRule.Limit(after, pair, d).Exit) continue;
                    if (!ChainOnlyReason(s, pair, d, lim.Blocker)) continue;
                    jam = new Move(pair, d); opener = lim.Blocker;
                    return true;
                }
            }
            return false;
        }

        /* PM_132 §4 (Zeyd: "it tries to slide it down; down it never goes, chain or no chain"): the move the lesson shows
           fails for the chain alone. With the chain cut, one end (A) leaves `d` by itself and the other (B) is stopped
           by the opener. */
        public static bool ChainOnlyReason(GameSession s, int pair, Dir d, int opener)
        {
            var cells = s.Board.CellsOf(pair);
            if (cells.Length != 2) return false;
            var split = s.Level.SplitForScene(pair);
            var sb = new Board(split);
            for (int p = 0; p < s.Level.Pieces.Count; p++) if (!s.Board.IsPresent(p)) sb.Remove(p);
            int a = pair, b2 = split.Pieces.Count - 1;   // cells[0] keeps the pair's index, cells[1] is appended
            bool AFree(int x, int y) => TravelRule.Limit(sb, x, d).Exit && TravelRule.Limit(sb, y, d).Blocker == opener;
            return AFree(a, b2) || AFree(b2, a);
        }

        /* A piece on a sealed lane that only the wall stops (it would leave that way) and that can leave another
           way now. */
        public static bool Wall(GameSession s, out Move jam, out Move escape)
        {
            var b = s.Board; var l = s.Level;
            jam = escape = default;
            foreach (var kv in l.Sealed)
                for (int p = 0; p < l.Pieces.Count; p++)
                {
                    if (!b.IsPresent(p) || s.NailAt(p) > 0) continue;
                    var lim = TravelRule.Limit(b, p, kv.Key);
                    if (lim.Exit || !lim.Hard || lim.Blocker >= 0) continue;
                    var ways = TravelRule.ExitDirs(b, p);
                    if (ways.Count == 0) continue;
                    jam = new Move(p, kv.Key); escape = new Move(p, ways[0]);
                    return true;
                }
            return false;
        }

        // ---- PM_130 ----

        /* The lock lesson: K1 the lock with the smaller number (the one the show opens), K2 the other (practice). */
        public static int Lock1(GameSession s)
        {
            int best = -1, low = int.MaxValue;
            foreach (var kv in s.Nails)
                if (kv.Value > 0 && s.Board.IsPresent(kv.Key) && (kv.Value < low || kv.Value == low && kv.Key < best)) { low = kv.Value; best = kv.Key; }
            return best;
        }

        public static int Lock2(GameSession s)
        {
            int k1 = Lock1(s), best = -1, high = int.MinValue;
            foreach (var kv in s.Nails)
                if (kv.Key != k1 && kv.Value > 0 && s.Board.IsPresent(kv.Key) && (kv.Value > high || kv.Value == high && kv.Key < best)) { high = kv.Value; best = kv.Key; }
            return best;
        }

        /* The bomb lesson: B1 the bomb with the shorter fuse (the show's), B2 the other (practice). */
        public static int Bomb1(GameSession s)
        {
            int best = -1, low = int.MaxValue;
            foreach (var kv in s.Bombs)
                if (s.Board.IsPresent(kv.Key) && (kv.Value < low || kv.Value == low && kv.Key < best)) { low = kv.Value; best = kv.Key; }
            return best;
        }

        public static int Bomb2(GameSession s)
        {
            int b1 = Bomb1(s), best = -1, high = int.MinValue;
            foreach (var kv in s.Bombs)
                if (kv.Key != b1 && s.Board.IsPresent(kv.Key) && (kv.Value > high || kv.Value == high && kv.Key < best)) { high = kv.Value; best = kv.Key; }
            return best;
        }

        /* The one plain piece in the bomb's way: it can leave now and then the bomb's piece can leave. The pieces in
           the bomb's lanes first (nearest first), then the solution's order. */
        public static bool BombOpener(GameSession s, int bomb, out Move move)
        {
            move = default;
            if (bomb < 0 || !s.Board.IsPresent(bomb)) return false;
            var b = s.Board; var l = s.Level;
            var order = new List<int>();
            foreach (var d in DirExt.All)
            {
                var lim = TravelRule.Limit(b, bomb, d);
                if (lim.Blocker >= 0 && !order.Contains(lim.Blocker)) order.Add(lim.Blocker);
            }
            foreach (int p in Order(s)) if (!order.Contains(p)) order.Add(p);
            foreach (int p in order)
            {
                if (p == bomb || !Plain(s, p)) continue;
                var ways = TravelRule.ExitDirs(b, p);
                if (ways.Count == 0) continue;
                var after = b.Clone(); after.Remove(p);
                if (TravelRule.CanExit(after, bomb) && s.NailAt(bomb) == 0) { move = new Move(p, ways[0]); return true; }
            }
            return false;
        }

        /* The other chained pair (the practice's), or -1. */
        public static int OtherPair(GameSession s, int pair)
        {
            for (int p = 0; p < s.Level.Pieces.Count; p++)
                if (p != pair && s.Level.Pieces[p].Length > 1 && s.Board.IsPresent(p)) return p;
            return -1;
        }

        /* The wall lesson's practice piece: on a sealed lane, only the wall stops it that way (nothing of another
           piece between it and the wall), and no way out now. */
        public static int WallPiece2(GameSession s, out Dir side)
        {
            var b = s.Board; var l = s.Level;
            side = Dir.U;
            foreach (var kv in l.Sealed)
                for (int p = 0; p < l.Pieces.Count; p++)
                {
                    if (!b.IsPresent(p) || s.NailAt(p) > 0 || TravelRule.CanExit(b, p)) continue;
                    var lim = TravelRule.Limit(b, p, kv.Key);
                    if (lim.Exit || !lim.Hard || lim.Blocker >= 0) continue;
                    side = kv.Key;
                    return p;
                }
            return -1;
        }

        /* The hammer lesson's piece: the one whose breaking frees the most pieces that could not leave (ties: the
           solution's order); a piece that cannot leave itself first. */
        public static int HammerTarget(GameSession s)
        {
            // PM_132 §3.1: the hammer lesson's board: the piece that closes the (first) bomb's way
            if (HammerBomb(s, out _, out int closer)) return closer;
            var b = s.Board;
            var before = new HashSet<int>(TravelRule.FreePieces(b));
            int best = -1, bestScore = int.MinValue;
            foreach (int p in Order(s))
            {
                if (s.HammerRefusal(p) > 0) continue;   // PM_132 §2: not a bomb, not a lock
                var after = b.Clone(); after.Remove(p);
                int freed = 0;
                foreach (int q in TravelRule.FreePieces(after)) if (!before.Contains(q) && s.NailAt(q) == 0) freed++;
                int score = freed * 10 + (before.Contains(p) ? 0 : 5);
                if (score > bestScore) { bestScore = score; best = p; }
            }
            return best;
        }

        /* PM_132 §3.1: a bomb that cannot leave, its way closed by one piece the hammer may break (no bomb, no lock):
           gone, the bomb leaves that way. Of several, the one with the fewest moves left (the lesson's; the practice's
           second bomb starts higher), then the board's order. */
        public static bool HammerBomb(GameSession s, out int bomb, out int closer)
        {
            bomb = closer = -1;
            var b = s.Board;
            int bestFuse = int.MaxValue;
            foreach (int p in b.PresentPieces())
            {
                int fuse = s.FuseAt(p);
                if (fuse <= 0 || fuse >= bestFuse || TravelRule.CanExit(b, p)) continue;
                foreach (var d in DirExt.All)
                {
                    int q = TravelRule.Limit(b, p, d).Blocker;
                    if (q < 0 || !b.IsPresent(q) || s.HammerRefusal(q) > 0) continue;
                    var after = b.Clone(); after.Remove(q);
                    if (!TravelRule.Limit(after, p, d).Exit) continue;
                    bomb = p; closer = q; bestFuse = fuse;
                    break;
                }
            }
            return bomb >= 0;
        }

        public static int FreedBy(GameSession s, int removed)
        {
            var b = s.Board;
            var before = new HashSet<int>(TravelRule.FreePieces(b));
            var after = b.Clone(); after.Remove(removed);
            int freed = 0;
            foreach (int q in TravelRule.FreePieces(after)) if (!before.Contains(q) && s.NailAt(q) == 0) freed++;
            return freed;
        }

        /* The scissors lesson's joint: a cut that frees the most pieces (at least one when any does); ties: the
           solution's order of the pieces it touches, then the board's. */
        public static bool ScissorsJoint(GameSession s, out int piece, out (int x, int y, bool vertical) joint)
        {
            piece = -1; joint = default;
            var l = s.Level; var b = s.Board;
            var before = new HashSet<int>(TravelRule.FreePieces(b));
            int bestFreed = -1;
            foreach (int p in Order(s))
                for (int y = 0; y < l.Height; y++)
                    for (int x = 0; x < l.Width; x++)
                        foreach (bool vertical in new[] { true, false })
                        {
                            if (!s.IsCuttable(x, y, vertical)) continue;
                            var a = new Cell(x, y);
                            var c = new Cell(x - (vertical ? 1 : 0), y - (vertical ? 0 : 1));
                            if (b.PieceAt(a) != p && b.PieceAt(c) != p) continue;
                            var after = b.Clone();
                            if (vertical) after.SetVJoint(x, y, 0); else after.SetHJoint(x, y, 0);
                            int freed = 0;
                            foreach (int q in TravelRule.FreePieces(after)) if (!before.Contains(q) && s.NailAt(q) == 0) freed++;
                            if (freed > bestFreed) { bestFreed = freed; piece = p; joint = (x, y, vertical); }
                        }
            return piece >= 0;
        }

        /* The wand lesson's quadrant: the one where a use frees the most pieces now (ties: the lower index). */
        public static int WandQuadrant(GameSession s, out int freed)
        {
            int best = -1; freed = 0;
            for (int q = 0; q < 4; q++)
            {
                int n = s.WandFreesIn(q);
                if (n > freed) { freed = n; best = q; }
            }
            return best;
        }

        /* The fewest removals of other pieces (free, not locked) after which `piece` can leave; maxDepth + 1 when it
           takes more. Breadth first over the boards, cheap on lesson boards (16-25 pieces, depth <= 3). */
        public static int Dig(GameSession s, int piece, int maxDepth)
        {
            if (TravelRule.CanExit(s.Board, piece)) return 0;
            var frontier = new List<Board> { s.Board.Clone() };
            for (int depth = 1; depth <= maxDepth; depth++)
            {
                var next = new List<Board>();
                var seen = new HashSet<string>();
                foreach (var b in frontier)
                    foreach (int p in TravelRule.FreePieces(b))
                    {
                        if (p == piece || s.NailAt(p) > 0) continue;
                        var c = b.Clone(); c.Remove(p);
                        if (TravelRule.CanExit(c, piece)) return depth;
                        string key = Key(c);
                        if (seen.Add(key)) next.Add(c);
                    }
                frontier = next;
            }
            return maxDepth + 1;
        }

        static string Key(Board b)
        {
            var sb = new System.Text.StringBuilder();
            for (int p = 0; p < b.Level.Pieces.Count; p++) sb.Append(b.IsPresent(p) ? '1' : '0');
            return sb.ToString();
        }
    }
}
