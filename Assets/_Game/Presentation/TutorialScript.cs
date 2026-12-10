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
        /* PM_130 §2: a lesson's little scene or on-board loop ("bomba" the bomb's box, "kilit" the locked piece trying
           to slide, "titre" the bomb badges' shake), a "hata" step's wait after the jam (bekle, s), the light dark of a
           move the player picks alone (hafif) or no dark (acik). Tur "serbest": the player plays alone (the step ends on
           a removal, or on the clock lesson when the freeze is over); "kural": a line to tap away (booster lessons). */
        public string sahne;
        public float bekle;
        public bool hafif, acik;
        /* PM_138 §2.5: a "hata" step with no stuck line (the next step's box says it, at once: birlestir); a step whose
           line is the practice's first, not a lesson step (uygulamada) */
        public bool birlestir, uygulamada;
        /* PM_140 §1b.4: a "surukle" step whose piece is only a suggestion (the hand and its strip show it, no dark):
           any piece plays and the step ends on any piece out (oneri); or only once the lesson's thing is open (bitis:
           "zincir_acik", the chained pair can leave). */
        public bool oneri;
        public string bitis;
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
                // PM_130: the player's own move of a lesson (serbest, no booster) is part of the show too
                if (step.slot == slot && (step.tur != "goster" && string.IsNullOrEmpty(step.secim) && !(step.tur == "serbest" && string.IsNullOrEmpty(step.booster)) || firstVisit)) result.Add(step);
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

        // ---- PM_126 §5 / PM_130: the lessons' moves, found on the board (Core LessonPick: the same picks as the
        // lesson boards' generator and checks) ----

        public static bool LessonFree(GameSession s, out Move move) => LessonPick.Free(s, out move);
        public static bool LessonFreeForBomb(GameSession s, out Move move) => LessonPick.FreeForBomb(s, out move);
        public static bool LessonChain(GameSession s, out Move jam, out int opener) => LessonPick.Chain(s, out jam, out opener);
        public static bool LessonWall(GameSession s, out Move jam, out Move escape) => LessonPick.Wall(s, out jam, out escape);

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
            // PM_130 §2.6: the lesson's target is the one the board was built for: the hammer's piece whose breaking
            // frees the most, the scissors' cut that frees a piece
            if (booster == Booster.Hammer)
            {
                piece = LessonPick.HammerTarget(session);
                if (piece >= 0) return true;
                // PM_132 §2: never a piece the hammer refuses (a bomb, a lock)
                foreach (int p in order) if (session.NailAt(p) > 0 && session.HammerRefusal(p) == 0) { piece = p; return true; }
                foreach (int p in order) if (session.HammerRefusal(p) == 0) { piece = p; return true; }
            }
            if (booster == Booster.Scissors && LessonPick.ScissorsJoint(session, out piece, out joint)) return true;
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
