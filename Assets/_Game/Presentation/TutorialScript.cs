using System;
using System.Collections.Generic;
using ReverseSolver.Core;
using UnityEngine;

namespace ReverseSolver.Presentation
{
    [Serializable]
    public sealed class TutorialStep
    {
        public int slot, adim, parca;
        public string tur, engel, booster, metinAnahtari;
        /* PM_126 §5: a lesson step's piece chosen on the board, not by number: "serbest" (a free piece that is not the
           obstacle), "zincir" (the chained pair; on a "hata" step: the way one end is stopped), "acici" (the piece
           that stops the pair), "duvar" (a piece only the wall stops; "hata": into the wall), "duvar_kacis" (that
           piece out another way). */
        public string secim;
        /* PM_127 §2-3: what the step lights ("hedef" the step's piece, "zincir" the chained pair, "acici" the piece in
           its way, "kilit", "bomba", "duvar" the wall strips, "duvar_parca" the wall lesson's piece; comma separated;
           empty: by the step's kind), what it lights only by half ("zincir_a" the pair's free end, "bomba"), the chain's
           little scene (1 stuck, 2 the other first), a short word's seconds before it goes on by itself (sure), the
           "Devam" button (devam), "Harika!" when its move is made (ovgu). */
        public string isik, yari;
        public int mini;
        public float sure;
        public bool devam, ovgu;
    }

    [Serializable]
    public sealed class TutorialScript
    {
        public TutorialStep[] steps;

        public static TutorialScript Parse(string json) => JsonUtility.FromJson<TutorialScript>(json);
        public static TutorialScript Load()
        {
            var asset = Resources.Load<TextAsset>("tutorial");
            return asset == null ? new TutorialScript() : Parse(asset.text);
        }

        public List<TutorialStep> ForSlot(int slot, bool firstVisit)
        {
            var result = new List<TutorialStep>();
            foreach (var step in steps ?? Array.Empty<TutorialStep>())
                // PM_126 §5: a lesson (its show and its chosen moves) only on the level's first start
                if (step.slot == slot && (step.tur != "goster" && string.IsNullOrEmpty(step.secim) || firstVisit)) result.Add(step);
            result.Sort((a, b) => a.adim.CompareTo(b.adim));
            return result;
        }

        // Direction has a single source: the authored solution, never the script.
        public static bool MoveOf(LevelData level, TutorialStep step, out Move move)
        {
            foreach (var candidate in level.Solution)
                if (candidate.Piece == step.parca) { move = candidate; return true; }
            move = default;
            return false;
        }

        // Try the requested solution piece first, then the later solution pieces.
        public static bool ErrorMove(GameSession session, TutorialStep step, out Move move)
        {
            bool reached = false;
            foreach (var correct in session.Level.Solution)
            {
                if (correct.Piece == step.parca) reached = true;
                if (!reached || !session.Board.IsPresent(correct.Piece) || session.NailAt(correct.Piece) > 0) continue;
                foreach (var dir in new[] { Dir.R, Dir.L, Dir.U, Dir.D })
                    if (dir != correct.Dir && !session.Probe(correct.Piece, dir).Exit)
                    { move = new Move(correct.Piece, dir); return true; }
            }
            move = default;
            return false;
        }

        // ---- PM_126 §5: the lessons' moves, found on the board ----

        /* A free piece that is not the lesson's obstacle (no lock, no bomb, one cell) and can leave now: the
           solution's order first. */
        public static bool LessonFree(GameSession s, out Move move)
        {
            var b = s.Board; var l = s.Level;
            bool Plain(int p) => b.IsPresent(p) && s.NailAt(p) == 0 && !l.Bombs.ContainsKey(p) && l.Pieces[p].Length == 1;
            foreach (var m in l.Solution)
                if (Plain(m.Piece) && s.Probe(m.Piece, m.Dir).Exit) { move = m; return true; }
            for (int p = 0; p < l.Pieces.Count; p++)
                if (Plain(p)) { var ways = TravelRule.ExitDirs(b, p); if (ways.Count > 0) { move = new Move(p, ways[0]); return true; } }
            move = default;
            return false;
        }

        /* PM_127 §3.3: the bomb lesson's free move: a plain piece that can leave now and after which the bomb's piece
           can leave (the step after takes it out); else any free one. */
        public static bool LessonFreeForBomb(GameSession s, out Move move)
        {
            var b = s.Board; var l = s.Level;
            int bomb = -1;
            for (int p = 0; p < l.Pieces.Count; p++) if (b.IsPresent(p) && s.FuseAt(p) > 0) { bomb = p; break; }
            bool Plain(int p) => b.IsPresent(p) && s.NailAt(p) == 0 && !l.Bombs.ContainsKey(p) && l.Pieces[p].Length == 1;
            if (bomb >= 0)
            {
                var order = new List<int>();
                foreach (var m in l.Solution) if (!order.Contains(m.Piece)) order.Add(m.Piece);
                for (int p = 0; p < l.Pieces.Count; p++) if (!order.Contains(p)) order.Add(p);
                foreach (int p in order)
                {
                    if (!Plain(p)) continue;
                    var ways = TravelRule.ExitDirs(b, p);
                    if (ways.Count == 0) continue;
                    var after = b.Clone(); after.Remove(p);
                    if (TravelRule.ExitDirs(after, bomb).Count > 0 && s.NailAt(bomb) == 0) { move = new Move(p, ways[0]); return true; }
                }
            }
            return LessonFree(s, out move);
        }

        /* The chained pair and the way where one end is free and the other is stopped by a single piece that can
           leave now (opener); with that piece gone the pair leaves that way. */
        public static bool LessonChain(GameSession s, out Move jam, out int opener)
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
                    jam = new Move(pair, d); opener = lim.Blocker;
                    return true;
                }
            }
            return false;
        }

        /* A piece on a sealed lane that only the wall stops (it would leave that way) and that can leave another
           way now. */
        public static bool LessonWall(GameSession s, out Move jam, out Move escape)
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

        public static bool BoosterOf(string id, out Booster booster)
        {
            foreach (var b in BoosterExt.All) if (b.Id() == id) { booster = b; return true; }
            booster = default;
            return false;
        }

        // Authored solution order, then stable board order for candidates absent from the solution.
        public static bool BoosterTarget(GameSession session, Booster booster, out int piece,
            out (int x, int y, bool vertical) joint)
        {
            piece = -1; joint = default;
            var order = new List<int>();
            foreach (var m in session.Level.Solution)
                if (session.Board.IsPresent(m.Piece) && !order.Contains(m.Piece)) order.Add(m.Piece);
            for (int p = 0; p < session.Level.Pieces.Count; p++)
                if (session.Board.IsPresent(p) && !order.Contains(p)) order.Add(p);
            if (booster == Booster.Hammer)
            {
                foreach (int p in order) if (session.NailAt(p) > 0) { piece = p; return true; }
                if (order.Count > 0) { piece = order[0]; return true; }
            }
            if (booster == Booster.Scissors)
                foreach (int p in order)
                    for (int y = 0; y < session.Level.Height; y++)
                        for (int x = 0; x < session.Level.Width; x++)
                            foreach (bool vertical in new[] { true, false })
                            {
                                if (!session.IsCuttable(x, y, vertical)) continue;
                                var a = new Cell(x, y);
                                var b = new Cell(x - (vertical ? 1 : 0), y - (vertical ? 0 : 1));
                                if (session.Board.PieceAt(a) != p && session.Board.PieceAt(b) != p) continue;
                                piece = p; joint = (x, y, vertical); return true;
                            }
            return false;
        }

        public static bool WrongDirection(Dir required, Dir? locked, float dx, float dy, out Dir attempted)
        {
            attempted = required;
            if (!locked.HasValue && dx * dx + dy * dy < DragModel.MinSwipe * DragModel.MinSwipe) return false;
            bool horizontal = locked.HasValue ? !locked.Value.IsVertical() : Math.Abs(dx) > Math.Abs(dy);
            attempted = horizontal ? (dx < 0 ? Dir.L : Dir.R) : (dy < 0 ? Dir.U : Dir.D);
            return attempted != required;
        }

        // Stable first cell in board order. Walls are represented by their boundary cell + side.
        public static bool ObstacleOf(LevelData level, string kind, out Cell cell, out Dir? side)
        {
            side = null;
            for (int y = 0; y < level.Height; y++)
                for (int x = 0; x < level.Width; x++)
                {
                    cell = new Cell(x, y);
                    if (kind == "wall")
                    {
                        foreach (var d in DirExt.All)
                        {
                            bool edge = d == Dir.U ? y == 0 : d == Dir.D ? y == level.Height - 1 : d == Dir.L ? x == 0 : x == level.Width - 1;
                            if (edge && level.Sealed.TryGetValue(d, out var lanes) && Array.IndexOf(lanes, d.IsVertical() ? x : y) >= 0)
                            { side = d; return true; }
                        }
                    }
                    else
                        for (int p = 0; p < level.Pieces.Count; p++)
                        {
                            bool matches = kind == "nail" ? level.Nails.ContainsKey(p) : kind == "bomb" ? level.Bombs.ContainsKey(p) : kind == "chain" && level.Pieces[p].Length > 1;
                            if (matches && Array.IndexOf(level.Pieces[p], cell) >= 0) return true;
                        }
                }
            cell = default;
            return false;
        }
    }
}
