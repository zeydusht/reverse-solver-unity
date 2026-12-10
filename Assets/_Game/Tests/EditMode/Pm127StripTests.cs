using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using ReverseSolver.Presentation;
using UnityEngine;

namespace ReverseSolver.Core.Tests
{
    /* PM_127 §2.3 (the path strip; PM_130 §1's timings) and the win screen's wiring (PM_130 §3: Jigo130); the editor's PlayMode check
       (Pm127LessonTests.Pm127PathStrips, Pm127WinScreens) measures them drawn. */
    public sealed class Pm127StripTests
    {
        static LevelSet Sl100 => LevelParser.Parse(File.ReadAllText("Assets/_Game/Levels/sl100.json"));

        [TearDown]
        public void Reset()
        {
            PathStrip127.ReadFlags(null);
            PathStrip127.Strong = true;
        }

        /* The band: the cell's lane, from its leading edge to the board's edge, never past it (&yoltasma=0; PM_130's
           default goes on past the edge: ThePm130FlagsAndConstants). */
        [Test]
        public void TheStripRunsFromTheEdgeToTheBoardsEdgeInTheCellsLane()
        {
            PathStrip127.ReadFlags(null, "0");
            var level = Sl100.Levels.First(l => l.Width >= 3 && l.Height >= 3);
            float cell = 80;
            var c = new Cell(1, 1);
            var r = PathStrip127.Band(level, cell, c, Dir.R);
            Assert.AreEqual(2 * cell, r.xMin, 1e-3); Assert.AreEqual(level.Width * cell, r.xMax, 1e-3);
            Assert.AreEqual(cell, r.yMin, 1e-3); Assert.AreEqual(2 * cell, r.yMax, 1e-3);
            var u = PathStrip127.Band(level, cell, c, Dir.U);
            Assert.AreEqual(0, u.yMin, 1e-3); Assert.AreEqual(cell, u.yMax, 1e-3); Assert.AreEqual(cell, u.width, 1e-3);
            var l = PathStrip127.Band(level, cell, c, Dir.L);
            Assert.AreEqual(0, l.xMin, 1e-3); Assert.AreEqual(cell, l.xMax, 1e-3);
            var d = PathStrip127.Band(level, cell, new Cell(0, level.Height - 1), Dir.D);
            Assert.AreEqual(0, d.height, 1e-3, "a piece on the edge already: nothing to show");
            foreach (var dir in new[] { Dir.L, Dir.R, Dir.U, Dir.D })
                for (int y = 0; y < level.Height; y++)
                    for (int x = 0; x < level.Width; x++)
                    {
                        var b = PathStrip127.Band(level, cell, new Cell(x, y), dir);
                        Assert.That(b.xMin >= 0 && b.yMin >= 0 && b.xMax <= level.Width * cell && b.yMax <= level.Height * cell, $"{x},{y} {dir}: on the board");
                    }
        }

        /* A chained pair pulled across its line shows both ends; along its line only the front one. */
        [Test]
        public void AChainedPairShowsOneStripALane()
        {
            var level = Sl100.Levels.First(l => l.Pieces.Any(p => p.Length > 1));
            int pair = Enumerable.Range(0, level.Pieces.Count).First(p => level.Pieces[p].Length > 1);
            var cells = level.Pieces[pair];
            bool sameRow = cells.All(c => c.Y == cells[0].Y), sameCol = cells.All(c => c.X == cells[0].X);
            if (sameRow)
            {
                Assert.AreEqual(2, PathStrip127.Fronts(level, pair, Dir.U).Count);
                var front = PathStrip127.Fronts(level, pair, Dir.R);
                Assert.AreEqual(1, front.Count); Assert.AreEqual(cells.Max(c => c.X), front[0].X);
            }
            else if (sameCol)
            {
                Assert.AreEqual(2, PathStrip127.Fronts(level, pair, Dir.L).Count);
                var front = PathStrip127.Fronts(level, pair, Dir.U);
                Assert.AreEqual(1, front.Count); Assert.AreEqual(cells.Min(c => c.Y), front[0].Y);
            }
            else Assert.AreEqual(2, PathStrip127.Fronts(level, pair, Dir.R).Count, "ends on two rows: two lanes");
        }

        /* &yol=0 off, &yol=ders lessons and hints only, default on; PM_130 §1: past the edge by default (&yoltasma=0
           stops it there), born at 4 pt, .30 s held after the release and .20 s fading, red the same. */
        [Test]
        public void TheFlagsChooseWhereStripsShow()
        {
            PathStrip127.ReadFlags(null);
            Assert.AreEqual(PathStrip127.Mode.All, PathStrip127.Strips);
            PathStrip127.ReadFlags("0"); Assert.AreEqual(PathStrip127.Mode.Off, PathStrip127.Strips);
            PathStrip127.ReadFlags("ders"); Assert.AreEqual(PathStrip127.Mode.LessonOnly, PathStrip127.Strips);
            PathStrip127.ReadFlags(null, "0"); Assert.AreEqual(0, PathStrip127.Overhang, "&yoltasma=0: the old strip, never off the board");
            PathStrip127.ReadFlags(null); Assert.AreEqual(.9f, PathStrip127.Overhang, 1e-4f, "PM_130 §1: past the edge by default");
            var lv = Sl100.Levels[1];
            Assert.AreEqual(.9f * 80, PathStrip127.Band(lv, 80, new Cell(lv.Width - 1, 0), Dir.R).width, 1e-3, "an edge piece shows one too");
            Assert.AreEqual(.35f, PathStrip127.Alpha, 1e-4f); Assert.AreEqual(.40f, PathStrip127.RedAlpha, 1e-4f);
            Assert.AreEqual(.45f, PathStrip127.StrongAlpha, 1e-4f); Assert.AreEqual(.15f, PathStrip127.EdgeAlpha, 1e-4f);
            Assert.IsTrue(PathStrip127.Strong, "PM_130 §1: the pictures are too light for 35 % (serit_gorunurluk.md)");
            Assert.AreEqual(.45f, PathStrip127.WhiteAlpha, 1e-4f);
            Assert.AreEqual(.15f, PathStrip127.GrowSeconds, 1e-4f);
            Assert.AreEqual(4f, PathStrip127.BornPull, 1e-4f);
            Assert.AreEqual(.30f, PathStrip127.HoldSeconds, 1e-4f); Assert.AreEqual(.20f, PathStrip127.ReleaseFadeSeconds, 1e-4f);
            Assert.AreEqual(new Vector4(0xE0 / 255f, 0x52 / 255f, 0x5A / 255f, 1), PathStrip127.Red);
            // PM_139 §1: the chains over every piece (a lifted one too), so the strip (under the lifted piece) is under them
            Assert.That(BoardView.StripOrder, Is.GreaterThan(BoardView.PieceOrder + 69 * BoardView.PieceStride + 11).And.LessThan(BoardView.LiftOrder), "over the resting pieces, under the lifted one");
            Assert.That(BoardView.StripOrder, Is.LessThan(BoardView.ChainLinkRest139(5) - 1).And.LessThan(BoardView.WallOrder), "under the chains and the walls");
            Assert.That(Lesson127.LitOrder - 1, Is.GreaterThan(Lesson127.VeilOrder), "a lesson's strips over the dark");
        }

        /* &jigosoz=0 and the rules' wiring in the game. */
        [Test]
        public void TheGameWiresTheLineAndTheStrips()
        {
            string root = File.ReadAllText("Assets/_Game/Presentation/GameRoot.cs");
            StringAssert.Contains("PathStrip127.ReadFlags(Host.Current.Query(\"yol\"), Host.Current.Query(\"yoltasma\"));", root);
            StringAssert.Contains("_board.StripsOff = BoosterSelection21 || BoosterBusy21 && _effect21 != Booster.Clock;", root);
            string win = File.ReadAllText("Assets/_Game/Presentation/GameRoot.Win21.cs");
            StringAssert.Contains("Jigo130(preview);", win);
            string view = File.ReadAllText("Assets/_Game/Presentation/Ui/P21WinView.cs");
            StringAssert.Contains("TickSay127(uTitle < 0 ? -1 : uTitle - .3f);", view);
        }
    }
}
