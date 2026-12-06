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

        /* §2.2: short lessons (PM_130 §2: show -> practice; lock 6 steps, bomb 5), no "Devam" (PM_130 §2.1: a tap);
           every line short with its subject marked. */
        [Test]
        public void EveryLessonIsShort()
        {
            var script = TutorialScript.Load();
            foreach (int slot in new[] { 3, 6, 10, 14, 5, 9, 15, 23 })
            {
                var steps = script.ForSlot(slot, true);
                Assert.That(steps.Count, Is.InRange(1, 6), $"slot {slot}");
                Assert.That(steps.Count(s => s.devam), Is.Zero, $"slot {slot}: no Devam");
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
            Assert.AreEqual(new[] { 3, 0, 0, 0 }, chain.Select(s => s.mini).ToArray(), "PM_132 §4: one scene on the tap step (A its free way, B held, then both out); none on the move steps");
            Assert.AreEqual("zincir_a", chain[2].yari, "step 3: A only half lit");
        }

        /* §3.1: the chain lesson's board. PM_130 §2.3 replaced it (two pairs: the first shown, the second the player's;
           Pm130Tests checks its rules). Kept: the shown pair's jam and its opener. */
        [Test]
        public void TheChainLessonBoardFollowsItsRules()
        {
            var level = Sl100.Levels.First(l => l.Lesson == "chain");
            Assert.AreEqual("L131Z", level.Id); Assert.AreEqual(1, level.Version); Assert.AreEqual(7, level.Number);   // PM_131 tur 1: 4 x 4
            var s130 = new GameSession(level, 1, "t", new Mulberry32(1));
            Assert.IsTrue(LessonPick.Chain(s130, out var jam130, out int opener130), "the shown pair's jam and opener");
            Assert.AreEqual(CommandResult.Blocked, s130.TryExit(jam130.Piece, jam130.Dir));
            Assert.IsTrue(TravelRule.CanExit(s130.Board, opener130));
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
            // PM_131 §2: the box goes into band 1 (HUD to frame) when it fits there, never on the lit things
            var bands = new Bands131
            {
                Screen = screen, Safe = new Vector4(0, 47, 0, 34), HudBottom = 178, BarTop = 722,
                Frame = new Rect(20, 300, 350, 380)
            };
            bands.Band1 = Rect.MinMaxRect(8, 184, 382, 294); bands.Band3 = Rect.MinMaxRect(8, 686, 382, 714);
            var c = Layout131.PlaceBox(bands, new Vector2(300, 70), new List<Rect> { lit, hand }, lit.center, out int where);
            var box = new Rect(c - new Vector2(150, 35), new Vector2(300, 70));
            Assert.IsFalse(box.Overlaps(lit)); Assert.IsFalse(box.Overlaps(hand));
            Assert.AreEqual(1, where, "band 1 first");
            Assert.That(box.yMax, Is.LessThanOrEqualTo(bands.Frame.yMin), "above the board's frame");
            var plan = new TutorialSpotlight.Plan { HandOn = true, HandDir = Dir.R, HandCell = new Vector2(150, 400) };
            plan.Avoid.Add(new Rect(150 - 21, 400 - 21, 42, 42));   // a lock badge in the middle of the piece
            var tip = TutorialSpotlight.ChooseTip(screen, plan, 78, 62, out var travel, out bool mirror, out bool flip);
            float covered = 0;
            foreach (var r in Hand127.Covered(tip, travel, 62, mirror, flip))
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
