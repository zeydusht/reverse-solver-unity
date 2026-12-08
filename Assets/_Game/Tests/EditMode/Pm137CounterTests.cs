using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using ReverseSolver.Core;

namespace ReverseSolver.Core.Tests
{
    /* PM_137 §3: the HUD's "Pieces" counter (Board.CellsLeft) is always the pieces the player sees on the board: a
       chained piece counts as its cells, leaving takes the counter down by its cells (a chained pair by 2), a hammer
       breaking one end by 1. Checked after every event of every level of the game's sets, played to the end. */
    public sealed class Pm137CounterTests
    {
        static readonly string[] Sets = { "Assets/_Game/Levels/levels.json", "Assets/_Game/Levels/sl100.json" };

        static int Occupied(Board b)
        {
            int n = 0;
            for (int y = 0; y < b.Level.Height; y++)
                for (int x = 0; x < b.Level.Width; x++)
                    if (b.PieceAt(new Cell(x, y)) >= 0) n++;
            return n;
        }

        /* Hooks the session: after each event the counter equals the occupied cells, and a piece's leaving or a broken
           end takes it down by what left. */
        static void Watch(GameSession s, string at, List<string> fails, Dictionary<string, int> seen)
        {
            int last = s.Board.CellsLeft;
            Assert.That(last, Is.EqualTo(Occupied(s.Board)), at + " at the start");
            s.EventRaised += e =>
            {
                int now = s.Board.CellsLeft, occupied = Occupied(s.Board);
                if (now != occupied) fails.Add($"{at}: after {e.Kind} the counter {now}, on the board {occupied}");
                if (e.Kind == EventKind.PieceRemoved)
                {
                    int cells = s.Board.CellsOf(e.Piece).Length;
                    if (last - now != cells) fails.Add($"{at}: piece {e.Piece} ({cells} cells) left, the counter {last} -> {now}");
                    string key = "removed " + cells;
                    seen[key] = seen.TryGetValue(key, out int k) ? k + 1 : 1;
                }
                else if (e.Kind == EventKind.ChainBroken)
                {
                    if (last - now != 1) fails.Add($"{at}: a broken end, the counter {last} -> {now}");
                    seen["broken"] = seen.TryGetValue("broken", out int k) ? k + 1 : 1;
                }
                else if (now != last) fails.Add($"{at}: {e.Kind} changed the counter {last} -> {now}");
                last = now;
            };
        }

        [Test]
        public void ThePiecesCounterIsThePiecesOnTheBoard()
        {
            var fails = new List<string>();
            var seen = new Dictionary<string, int>();
            int levels = 0;
            foreach (var path in Sets)
            {
                var set = LevelParser.Parse(File.ReadAllText(path));
                foreach (var level in set.Levels)
                {
                    levels++;
                    string at = $"{Path.GetFileNameWithoutExtension(path)} {level.Number} ({level.Id})";
                    var plan = SmartPlayer.Play(level);
                    var s = new GameSession(level, 1, "test", new Mulberry32(1));
                    Watch(s, at, fails, seen);
                    foreach (var m in plan.Moves)
                    {
                        if (s.IsOver) break;
                        s.TryExit(m.Piece, m.Dir);
                    }
                    if (s.IsOver && s.Outcome == Outcome.Win && s.Board.CellsLeft != 0) fails.Add($"{at}: won with the counter at {s.Board.CellsLeft}");
                }
            }
            Assert.That(fails, Is.Empty, string.Join("\n", fails.Take(20)));
            Assert.That(levels, Is.GreaterThan(50));
            Assert.That(seen.TryGetValue("removed 2", out int pairs) ? pairs : 0, Is.GreaterThan(0), "a chained pair left in some level (the -2 case)");
        }

        [Test]
        public void TheHammerOnAChainTakesOneOff()
        {
            var set = LevelParser.Parse(File.ReadAllText("Assets/_Game/Levels/sl100.json"));
            var level = set.Levels.First(l => l.Pieces.Any(p => p.Length > 1));
            var s = new GameSession(level, 1, "test", new Mulberry32(1)) { TestMode = true };
            var fails = new List<string>();
            var seen = new Dictionary<string, int>();
            Watch(s, $"sl100 {level.Number}", fails, seen);
            int chained = Enumerable.Range(0, level.Pieces.Count).First(p => s.Board.CellsOf(p).Length > 1 && s.HammerRefusal(p) == 0);
            int before = s.Board.CellsLeft;
            Assert.That(s.UseHammer(chained), Is.EqualTo(CommandResult.Ok));
            Assert.That(s.Board.CellsLeft, Is.EqualTo(before - 1), "one end broken: one piece fewer");
            Assert.That(fails, Is.Empty, string.Join("\n", fails));
            // the rewind puts the counter back with the board
            var mark = s.MarkNow();
            int after = s.Board.CellsLeft;
            var plan = SmartPlayer.PlayFrom(s);
            foreach (var m in plan.Moves.Take(2)) if (!s.IsOver) s.TryExit(m.Piece, m.Dir);
            s.Rewind(mark);
            Assert.That(s.Board.CellsLeft, Is.EqualTo(after));
            Assert.That(s.Board.CellsLeft, Is.EqualTo(Occupied(s.Board)));
        }
    }
}
