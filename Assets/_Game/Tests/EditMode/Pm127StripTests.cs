using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using ReverseSolver.Presentation;
using UnityEngine;

namespace ReverseSolver.Core.Tests
{
    /* PM_127 §2.3 (the path strip) and §3.7 (Jigo's line on the win screen): the rules; the editor's PlayMode check
       (Pm127LessonTests.Pm127PathStrips, Pm127WinScreens) measures them drawn. */
    public sealed class Pm127StripTests
    {
        static LevelSet Sl100 => LevelParser.Parse(File.ReadAllText("Assets/_Game/Levels/sl100.json"));

        [TearDown]
        public void Reset()
        {
            PathStrip127.ReadFlags(null, null);
            JigoSay127.ForcedRule = 0; JigoSay127.On = true; JigoSay127.ResetPool();
        }

        /* The band: the cell's lane, from its leading edge to the board's edge, never past it. */
        [Test]
        public void TheStripRunsFromTheEdgeToTheBoardsEdgeInTheCellsLane()
        {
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

        /* &yol=0 off, &yol=ders lessons and hints only, default on; &ipucuok=1 the hint's old arrow. */
        [Test]
        public void TheFlagsChooseWhereStripsShow()
        {
            PathStrip127.ReadFlags(null, null);
            Assert.AreEqual(PathStrip127.Mode.All, PathStrip127.Strips); Assert.IsFalse(PathStrip127.HintArrow);
            PathStrip127.ReadFlags("0", null); Assert.AreEqual(PathStrip127.Mode.Off, PathStrip127.Strips);
            PathStrip127.ReadFlags("ders", "1"); Assert.AreEqual(PathStrip127.Mode.LessonOnly, PathStrip127.Strips); Assert.IsTrue(PathStrip127.HintArrow);
            Assert.AreEqual(0, PathStrip127.Overhang, "never off the board unless asked");
            PathStrip127.ReadFlags(null, null, "1"); Assert.AreEqual(.9f, PathStrip127.Overhang, 1e-4f);
            var lv = Sl100.Levels[1];
            Assert.AreEqual(.9f * 80, PathStrip127.Band(lv, 80, new Cell(lv.Width - 1, 0), Dir.R).width, 1e-3, "&yoltasma=1: an edge piece shows one too");
            PathStrip127.ReadFlags(null, null);
            Assert.AreEqual(.35f, PathStrip127.Alpha, 1e-4f); Assert.AreEqual(.40f, PathStrip127.RedAlpha, 1e-4f);
            Assert.AreEqual(.15f, PathStrip127.GrowSeconds, 1e-4f); Assert.AreEqual(.4f, PathStrip127.RedSeconds, 1e-4f);
            Assert.AreEqual(new Vector4(0xE0 / 255f, 0x52 / 255f, 0x5A / 255f, 1), PathStrip127.Red);
            Assert.That(BoardView.StripOrder, Is.GreaterThan(1292).And.LessThan(1300), "over the chains, under the walls");
            Assert.That(Lesson127.LitOrder - 1, Is.GreaterThan(Lesson127.VeilOrder), "a lesson's strips over the dark");
        }

        /* §3.7: the first rule that holds; the lessons and level 1 take the pool; the pool never twice running. */
        [Test]
        public void JigosLineFollowsHowTheLevelWasPlayed()
        {
            Assert.AreEqual(1, JigoSay127.Rule(false, true, 1, 3, 5, 60, 0), "hard, first try");
            Assert.AreEqual(2, JigoSay127.Rule(false, true, 2, 0, 5, 60, 0), "hard but a second try, no jam");
            Assert.AreEqual(2, JigoSay127.Rule(false, false, 1, 0, 50, 60, 0));
            Assert.AreEqual(3, JigoSay127.Rule(false, false, 1, 2, 31, 60, 0), "more than half left");
            Assert.AreEqual(5, JigoSay127.Rule(false, false, 1, 2, 30, 60, 0), "half exactly: no");
            Assert.AreEqual(4, JigoSay127.Rule(false, true, 1, 0, 50, 60, 1), "a continue says rule 4, not 1-3");
            Assert.AreEqual(5, JigoSay127.Rule(true, true, 1, 0, 50, 60, 0), "a lesson: the pool");
            int last = -1;
            for (int i = 0; i < 200; i++)
            {
                int p = JigoSay127.PickPool(Random.value);
                Assert.That(p, Is.InRange(0, JigoSay127.PoolSize - 1));
                Assert.AreNotEqual(last, p, "never the same line twice running");
                last = p;
            }
            var seen = new HashSet<string>();
            for (int rule = 1; rule <= 5; rule++)
                for (int k = 0; k < JigoSay127.PoolSize; k++) seen.Add(JigoSay127.Text(rule, k));
            Assert.AreEqual(4 + JigoSay127.PoolSize, seen.Count);
            foreach (var t in seen) Assert.That(t.Length, Is.LessThan(32), t + ": one short line");
        }

        /* &jigosoz=0 and the rules' wiring in the game. */
        [Test]
        public void TheGameWiresTheLineAndTheStrips()
        {
            string root = File.ReadAllText("Assets/_Game/Presentation/GameRoot.cs");
            StringAssert.Contains("JigoSay127.On = Host.Current.Query(\"jigosoz\") != \"0\";", root);
            StringAssert.Contains("PathStrip127.ReadFlags(Host.Current.Query(\"yol\"), Host.Current.Query(\"ipucuok\"), Host.Current.Query(\"yoltasma\"));", root);
            StringAssert.Contains("_board.StripsOff = BoosterSelection21 || BoosterBusy21;", root);
            string win = File.ReadAllText("Assets/_Game/Presentation/GameRoot.Win21.cs");
            StringAssert.Contains("JigoSay127.Rule(lesson, lv.Hard, _session.Attempt, _session.Jams, _session.TimeLeft, lv.TimerSeconds, _session.Continues)", win);
            string view = File.ReadAllText("Assets/_Game/Presentation/Ui/P21WinView.cs");
            StringAssert.Contains("TickSay127(uTitle < 0 ? -1 : uTitle - .3f);", view);
        }
    }
}
