using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using ReverseSolver.Presentation;
using UnityEngine;

namespace ReverseSolver.Core.Tests
{
    /* PM_127: the lessons' language v2 (Toon Blast's way): the rules the editor's PlayMode check (Pm127LessonTests)
       does not already measure. */
    public sealed class Pm127Tests
    {
        static LevelSet Sl100 => LevelParser.Parse(File.ReadAllText("Assets/_Game/Levels/sl100.json"));

        /* §2.1: 78 % black; the subject in royal blue. */
        [Test]
        public void TheDarkAndTheBoxSpeakOneLanguage()
        {
            Assert.AreEqual(.78f, Lesson127.VeilAlpha, 1e-4f);
            Assert.AreEqual("Bu ikisi <color=#2456D6>ZİNCİRLİ</color>.", Lesson127.Mark("Bu ikisi **ZİNCİRLİ**."));
            Assert.AreEqual("Bu ikisi ZİNCİRLİ.", Lesson127.Plain("Bu ikisi **ZİNCİRLİ**."));
            Assert.That(Lesson127.VeilOrder, Is.LessThan(Lesson127.LitOrder));
            Assert.That(Lesson127.LitOrder, Is.LessThan(Lesson127.HandOrder));
            Assert.That(Lesson127.HandOrder, Is.LessThan(Lesson127.BoxOrder));
            Assert.That(Lesson127.PraiseOrder, Is.LessThan(5000), "under the cards (pause, quit)");
        }

        /* §2.2: at most 4 steps a lesson, at most one with "Devam"; every line short with its subject marked. */
        [Test]
        public void EveryLessonIsShort()
        {
            var script = TutorialScript.Load();
            foreach (int slot in new[] { 3, 6, 10, 14, 5, 9, 15, 23 })
            {
                var steps = script.ForSlot(slot, true);
                Assert.That(steps.Count, Is.InRange(1, 4), $"slot {slot}");
                Assert.That(steps.Count(s => s.devam), Is.LessThanOrEqualTo(1), $"slot {slot}: one Devam at most");
                foreach (var s in steps)
                {
                    string line = Texts.TutorialCopy(s.metinAnahtari);
                    Assert.IsNotEmpty(line, s.metinAnahtari);
                    Assert.That(Lesson127.Plain(line).Replace("{0}", "9").Split(' ', '\n').Length, Is.LessThanOrEqualTo(10), s.metinAnahtari);
                    Assert.IsFalse(s.devam && (s.tur == "surukle" || s.tur == "hata"), "a step with a move has no button");
                }
                Assert.That(steps.Any(s => Texts.TutorialCopy(s.metinAnahtari).Contains("**")), $"slot {slot}: the subject in capitals");
            }
            var chain = script.ForSlot(10, true);
            Assert.AreEqual(new[] { "goster", "hata", "surukle", "surukle" }, chain.Select(s => s.tur).ToArray());
            Assert.AreEqual(new[] { 1, 1, 2, 0 }, chain.Select(s => s.mini).ToArray(), "the little scene: stuck, stuck, the other first");
            Assert.AreEqual("zincir_a", chain[2].yari, "step 3: A only half lit");
        }

        /* §3.1: the chain lesson's board. */
        [Test]
        public void TheChainLessonBoardFollowsItsRules()
        {
            var level = Sl100.Levels.First(l => l.Lesson == "chain");
            Assert.AreEqual("L126C", level.Id); Assert.AreEqual(2, level.Version); Assert.AreEqual(7, level.Number);
            Assert.AreEqual(4, level.Width); Assert.AreEqual(4, level.Height);
            var board = new Board(level);
            var session = new GameSession(level, 1, "t", new Mulberry32(1));
            Assert.IsTrue(TutorialScript.LessonChain(session, out var jam, out int c));
            int pair = jam.Piece; var d = jam.Dir;
            Assert.That(d == Dir.R || d == Dir.L, "the way out sideways (the box above)");
            var cells = level.Pieces[pair];
            Cell a = cells[0].Y < cells[1].Y ? cells[0] : cells[1], b = cells[0].Y < cells[1].Y ? cells[1] : cells[0];
            Assert.That(a.Y >= 2 && b.Y >= 2 && level.Pieces[c][0].Y >= 2, "A, B and C in the lower half");
            Assert.That(b.Y > a.Y, "B is the lower end");
            bool Clear(Cell from, Dir dir)
            {
                for (var n = from.Step(dir); level.OnBoard(n); n = n.Step(dir)) { int q = board.PieceAt(n); if (q >= 0 && q != pair) return false; }
                return true;
            }
            Assert.IsTrue(Clear(a, d)); Assert.AreEqual(1, DirExt.All.Count(x => Clear(a, x)), "A: a free way in exactly one direction");
            Assert.IsFalse(Clear(b, d)); Assert.IsTrue(TravelRule.CanExit(board, c), "C can leave");
            var after = board.Clone(); after.Remove(c);
            Assert.IsTrue(TravelRule.Limit(after, pair, d).Exit, "C gone, the pair leaves");
            after.Remove(pair);
            Assert.That(TravelRule.FreePieces(after).Count, Is.GreaterThanOrEqualTo(3));
            Assert.IsTrue(GreedySolver.Solve(level).Solved);
        }

        /* §3.3: the bomb lesson's free move leaves the bomb's way open for the next step. */
        [Test]
        public void TheBombLessonFreesTheBomb()
        {
            var level = Sl100.Levels.First(l => l.Lesson == "bomb");
            var session = new GameSession(level, 1, "t", new Mulberry32(1));
            Assert.IsTrue(TutorialScript.LessonFreeForBomb(session, out var m));
            Assert.That(session.TryExit(m.Piece, m.Dir), Is.EqualTo(CommandResult.Ok));
            int bomb = level.Bombs.Keys.First();
            Assert.That(TravelRule.ExitDirs(session.Board, bomb).Count, Is.GreaterThan(0), "the bomb can leave now");
            Assert.That(session.FuseAt(bomb), Is.GreaterThan(1), "and it has time");
        }

        /* The little scene's copy: the pair split, nothing else changed. */
        [Test]
        public void TheSceneSplitsThePair()
        {
            var level = Sl100.Levels.First(l => l.Lesson == "chain");
            int pair = Enumerable.Range(0, level.Pieces.Count).First(p => level.Pieces[p].Length > 1);
            var copy = level.SplitForScene(pair);
            Assert.AreEqual(level.Pieces.Count + 1, copy.Pieces.Count);
            Assert.AreEqual(1, copy.Pieces[pair].Length);
            Assert.AreEqual(level.Pieces[pair][1], copy.Pieces[copy.Pieces.Count - 1][0]);
            Assert.AreEqual(2, level.Pieces[pair].Length, "the level itself untouched");
        }

        /* §2.1: the box right above or below the lit things and clear of the hand; the hand off the badges. */
        [Test]
        public void TheBoxAndTheHandKeepClear()
        {
            var screen = new Vector2(390, 844);
            var lit = new Rect(250, 450, 100, 100);
            var hand = new Rect(300, 540, 60, 120);
            var c = TutorialSpotlight.PlaceBox(screen, lit, new List<Rect> { lit, hand }, new Vector2(300, 70), false, 180, 838);
            var box = new Rect(c - new Vector2(150, 35), new Vector2(300, 70));
            Assert.IsFalse(box.Overlaps(lit)); Assert.IsFalse(box.Overlaps(hand));
            Assert.That(lit.yMin - box.yMax, Is.InRange(12f, 16f), "right above, 12-16 pt");
            var plan = new TutorialSpotlight.Plan { HandOn = true, HandDir = Dir.R, HandCell = new Vector2(150, 400) };
            plan.Avoid.Add(new Rect(150 - 21, 400 - 21, 42, 42));   // a lock badge in the middle of the piece
            var tip = TutorialSpotlight.ChooseTip(screen, plan, 78, 62, out var travel, out bool mirror);
            float covered = 0;
            foreach (var r in Hand127.Covered(tip, travel, 62, mirror))
            {
                var a = plan.Avoid[0];
                var x = Rect.MinMaxRect(Mathf.Max(r.xMin, a.xMin), Mathf.Max(r.yMin, a.yMin), Mathf.Min(r.xMax, a.xMax), Mathf.Min(r.yMax, a.yMax));
                if (x.width > 0 && x.height > 0) covered = Mathf.Max(covered, x.width * x.height / (a.width * a.height));
            }
            Assert.That(covered, Is.LessThanOrEqualTo(.1f), "the glove leaves the badge");
            Assert.That(travel.x, Is.GreaterThan(0), "it slides the way out");
        }

        /* §2.1: no arrow on the board, the bar under the dark, not hidden. */
        [Test]
        public void NoArrowOnTheBoard()
        {
            string g = File.ReadAllText("Assets/_Game/Presentation/Board/GuideSpot83.cs");
            StringAssert.DoesNotContain("GuideArrow85.ForMove(", g);
            string t = File.ReadAllText("Assets/_Game/Presentation/Board/TutorialSpotlight.cs");
            StringAssert.DoesNotContain("GuideArrow85.ForMove(", t);
            string r = File.ReadAllText("Assets/_Game/Presentation/GameRoot.cs");
            StringAssert.Contains("_bar?.ShowTutorial(false);   // PM_127", r);
        }
    }
}
