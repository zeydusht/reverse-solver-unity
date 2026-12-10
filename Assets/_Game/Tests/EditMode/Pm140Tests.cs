using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using ReverseSolver.Presentation;
using UnityEngine;

namespace ReverseSolver.Core.Tests
{
    /* PM_140 §1b (the lessons keep no one waiting) and §2.5 (the strip ends at the wall). The waits themselves are
       measured in the build by the tester (the dead-time meter, &qa=1); here: the rules' numbers, at most two forced
       steps per lesson, and that a free board (any piece the player picks in a suggestion step) still teaches and ends. */
    public sealed class Pm140Tests
    {
        static LevelSet Sl100 => LevelParser.Parse(File.ReadAllText("Assets/_Game/Levels/sl100.json"));
        static readonly int[] LessonSlots = { 3, 6, 10, 14, 5, 9, 15, 23 };

        static GameSession Lesson(LevelData level) =>
            new GameSession(level, 1, "lesson", new Mulberry32(1)) { ClockFreezesTime = true, TutorialMove = true };

        static List<int> Free(GameSession s) =>
            Enumerable.Range(0, s.Level.Pieces.Count).Where(p => s.Board.IsPresent(p) && s.NailAt(p) == 0 && TravelRule.CanExit(s.Board, p)).ToList();   // a locked piece only rattles

        static bool ExitAny(GameSession s, int p) => s.TryExit(p, TravelRule.ExitDirs(s.Board, p)[0]) == CommandResult.Ok;

        static void Wins(GameSession s, string what)
        {
            var bot = SmartPlayer.PlayFrom(s);
            Assert.AreEqual(SmartVerdict.Won, bot.Verdict, $"{what}: {bot}");
            Assert.LessOrEqual(bot.Valves, s.ValveCount, $"{what}: no valve needed");
        }

        // ---- §1b.1-3: the numbers ------------------------------------------------------------------------------------

        [Test]
        public void NoQuietAndEveryGateIsAThirdOfASecond()
        {
            Assert.AreEqual(0f, GameRoot.Quiet133, "PM_133's 1.0 s with no words is gone");
            Assert.AreEqual(.3f, GameRoot.Gate140, 1e-4f);
            Assert.AreEqual(GameRoot.Gate140, GameRoot.TapGate130, 1e-4f);
            Assert.LessOrEqual(GameRoot.JamSeconds140, .4f, "the jam's bounce (.18 + .18 s)");
            Assert.LessOrEqual(GameRoot.StuckAfter140, GameRoot.Gate140 + 1e-4f, "the stuck line right after the bounce");
            Assert.LessOrEqual(GameRoot.LockOpenSeconds140, .5f + 1e-4f, "the lock's break, not a 1 s pause");
            string root = "Assets/_Game/Presentation/";
            string tempo = File.ReadAllText(root + "GameRoot.Tempo133.cs");
            StringAssert.Contains("bool SoftScope133 => _slSet && !_gen1Set && !LessonsOff132 && _index < 3;", tempo);
            StringAssert.Contains("if (!SoftScope133 || !Guide82Level) return;", tempo);
            StringAssert.DoesNotContain("Result133(\"red\"", File.ReadAllText(root + "GameRoot.Lesson131.cs"));
            string lesson = File.ReadAllText(root + "GameRoot.Lesson127.cs");
            StringAssert.DoesNotContain("_tutorialUntil = 1e9f;   // the next step after the praise", lesson);
            StringAssert.Contains("PraiseToast140(text);", File.ReadAllText(root + "GameRoot.Fix137.cs"));
            string main = File.ReadAllText(root + "GameRoot.cs");
            StringAssert.Contains("if (TapStep130(step) && PressThrough140(pt)) return;", main);
            StringAssert.Contains("PressThrough140(pt)) return;", main);
        }

        // ---- §1b.4: at most two forced steps, the rest is a suggestion -------------------------------------------------

        /* Forced: a "try it" (hata), a "surukle" that is not a suggestion, a booster refused on purpose (booster_ret), and
           one booster use (its slot and its target are one forced step). */
        [Test]
        public void EveryLessonHasAtMostTwoForcedSteps()
        {
            var script = TutorialScript.Load();
            var lines = new List<string>();
            foreach (int slot in LessonSlots)
            {
                var steps = script.ForSlot(slot, true);
                Assert.IsNotEmpty(steps, $"slot {slot}");
                int forced = steps.Count(s => s.tur == "hata" || s.tur == "booster_ret" || s.tur == "surukle" && !s.oneri)
                    + (steps.Any(s => s.tur == "booster" || s.tur == "booster_hedef") ? 1 : 0);
                Assert.LessOrEqual(forced, 2, $"slot {slot}");
                foreach (var s in steps.Where(s => s.oneri))
                {
                    Assert.AreEqual("surukle", s.tur, $"slot {slot} step {s.adim}: a suggestion is a move step");
                    Assert.IsTrue(s.acik, $"slot {slot} step {s.adim}: a suggestion has no dark");
                }
                lines.Add($"slot {slot}: {forced} zorunlu, {steps.Count(s => s.oneri)} öneri");
            }
            TestContext.WriteLine(string.Join("\n", lines));
            var chain = script.ForSlot(10, true).Single(s => s.metinAnahtari == "chain_open");
            Assert.IsTrue(chain.oneri); Assert.AreEqual("zincir_acik", chain.bitis);
        }

        /* The lock lesson's three counting moves are the player's: any three free pieces, in any order, take K1 to 0
           with no valve; K1 then leaves (lock_go) and the practice ends. */
        [Test]
        public void TheLockLessonHoldsForAnyThreeMoves()
        {
            var level = Sl100.Levels[2];
            var start = Lesson(level);
            int k1 = LessonPick.Lock1(start);
            Assert.AreEqual(CommandResult.Pinned, start.TryExit(k1, Dir.U), "lock_try: it does not move");
            start.RecordJam(k1);
            int runs = 0;
            foreach (int a in Free(start))
            {
                var s1 = start.Clone(); Assert.IsTrue(ExitAny(s1, a));
                foreach (int b in Free(s1))
                {
                    var s2 = s1.Clone(); Assert.IsTrue(ExitAny(s2, b));
                    foreach (int c in Free(s2).Take(4))
                    {
                        var s3 = s2.Clone(); Assert.IsTrue(ExitAny(s3, c));
                        string what = $"picks {a},{b},{c}";
                        Assert.AreEqual(0, s3.NailAt(k1), what + ": K1 open");
                        Assert.AreEqual(0, s3.ValveCount, what + ": no valve");
                        Assert.IsNotEmpty(TravelRule.ExitDirs(s3.Board, k1), what + ": K1 can leave");
                        Assert.IsTrue(ExitAny(s3, k1), what + ": lock_go");
                        Wins(s3, what);
                        runs++;
                    }
                }
            }
            TestContext.WriteLine($"{runs} sıra denendi");
            Assert.Greater(runs, 10);
        }

        /* The chain lesson's "open its way" is a suggestion: whatever pieces the player takes out first, the pair's way
           opens (the step ends, bitis zincir_acik), the pair leaves (chain_go) and the practice ends. */
        [Test]
        public void TheChainLessonOpensWhateverThePlayerTakesFirst()
        {
            var level = Sl100.Levels[6];
            var start = Lesson(level);
            Assert.IsTrue(LessonPick.Chain(start, out var jam, out int opener));
            Assert.AreEqual(CommandResult.Blocked, start.TryExit(jam.Piece, jam.Dir), "chain_try");
            start.RecordJam(jam.Piece);
            var rng = new Mulberry32(140);
            int most = 0;
            for (int run = 0; run < 60; run++)
            {
                var s = start.Clone();
                int moves = 0;
                while (TravelRule.ExitDirs(s.Board, jam.Piece).Count == 0)
                {
                    var free = Free(s);
                    Assert.IsNotEmpty(free, $"run {run}: stuck before the pair opened");
                    int p = run == 0 ? opener : free[(int)(rng.NextDouble() * free.Count)];
                    Assert.IsTrue(ExitAny(s, p), $"run {run}");
                    moves++;
                    Assert.IsFalse(s.IsOver && s.Board.PresentCount > 0, $"run {run}: lost while opening");
                }
                most = Mathf.Max(most, moves);
                Assert.IsTrue(ExitAny(s, jam.Piece), $"run {run}: chain_go");
                Wins(s, $"run {run}");
            }
            TestContext.WriteLine($"en çok {most} hamlede açıldı");
        }

        /* A booster lesson's "now take it out" is a suggestion: after the booster, any free piece first, the rest ends. */
        [Test]
        public void ABoosterLessonsFreedStepTakesAnyPiece()
        {
            var set = Sl100;
            foreach (var (lv, kind) in new[] { (6, "scissors"), (13, "hammer"), (25, "wand") })
            {
                var r = LessonCheck130.Run(set.Levels[lv - 1], kind);
                Assert.IsTrue(r.Ok, $"{lv} {kind}: {r.Why}");
                var after = r.Practice;
                var free = Free(after);
                Assert.IsNotEmpty(free, $"{lv}: something to take out");
                foreach (int p in free)
                {
                    var s = after.Clone();
                    Assert.IsTrue(ExitAny(s, p), $"{lv} {kind}: {p}");
                    Wins(s, $"{lv} {kind} first {p}");
                }
            }
        }

        // ---- §2.5: the strip ends at the wall, at every size ----------------------------------------------------------

        [Test]
        public void AStripIntoAWallEndsAtTheWall()
        {
            var level = Sl100.Levels[20];
            Assert.IsNotNull(level.Sealed); Assert.IsNotEmpty(level.Sealed);
            float was = PathStrip127.Overhang;
            try
            {
                PathStrip127.Overhang = .9f;
                int walled = 0, open = 0;
                foreach (float cell in new[] { 54f, 47f, 40f, 31f })   // 844, 664, the narrowest boards
                {
                    float W = level.Width * cell, H = level.Height * cell;
                    for (int x = 0; x < level.Width; x++)
                    for (int y = 0; y < level.Height; y++)
                        foreach (var d in new[] { Dir.U, Dir.D, Dir.L, Dir.R })
                        {
                            var c = new Cell(x, y);
                            var band = PathStrip127.Band(level, cell, c, d);
                            bool inside = band.xMin >= -1e-3f && band.yMin >= -1e-3f && band.xMax <= W + 1e-3f && band.yMax <= H + 1e-3f;
                            if (PathStrip127.Walled(level, c, d)) { Assert.IsTrue(inside, $"cell {cell} ({x},{y}) {d}: {band}"); walled++; }
                            else { Assert.IsFalse(inside, $"cell {cell} ({x},{y}) {d}: an open way goes past the edge"); open++; }
                        }
                }
                Assert.Greater(walled, 0);
                Assert.Greater(open, 0);
            }
            finally { PathStrip127.Overhang = was; }
        }

        // ---- PM_140 tur 1: the wand's hand hid its work -----------------------------------------------------------

        [Test]
        public void TheWandsHandWaitsForItsWork()
        {
            string root = "Assets/_Game/Presentation/";
            string main = File.ReadAllText(root + "GameRoot.cs");
            StringAssert.Contains("HandAfterMelt140();", main);
            StringAssert.Contains("TickHand140();", main);
            string l130 = File.ReadAllText(root + "GameRoot.Lesson130.cs");
            StringAssert.Contains("_meltEndsAt140 = BoardView.MeltLinger130 > 0", l130);
            StringAssert.Contains("_handHidden140 = null; }", l130);
        }

        /* Tur 1 (blind viewer on 25): the wand's freed step says what it did, and the praise never lands on a box
           (the tester's audit sees it as "paud"). */
        [Test]
        public void TheWandSaysWhatItDidAndThePraiseKeepsOffTheBoxes()
        {
            var freed = TutorialScript.Load().ForSlot(9, true).First(s => s.tur == "surukle");
            Assert.AreEqual("lesson_wand_freed", freed.metinAnahtari);
            bool was = Lang.Tr;
            try
            {
                Lang.Tr = true;
                StringAssert.Contains("düzelt", Texts.TutorialCopy("lesson_wand_freed"));
                StringAssert.Contains("düzel", Texts.TutorialCopy("lesson_wand_freed_short"));
            }
            finally { Lang.Tr = was; }
            string root = "Assets/_Game/Presentation/";
            StringAssert.Contains("PlacePraise140();   // PM_140 tur 1: after this frame's new boxes", File.ReadAllText(root + "GameRoot.cs"));
            StringAssert.Contains("QaPraise140(sb);", File.ReadAllText(root + "GameRoot.Lesson131.cs"));
            StringAssert.Contains("p.state.paud", File.ReadAllText("Tools/ekip/yeni_oyuncu.js"));
        }

        /* Tur 1 (Codex 8, blind viewer on 11): the bomb scene keeps off every bomb's whole ball (inside the frame, or
           lower down to the bar), and the tester audits it ("baud"). */
        [Test]
        public void TheBombSceneKeepsOffTheBombs()
        {
            string root = "Assets/_Game/Presentation/";
            StringAssert.Contains("keep140.AddRange(BombBalls140());", File.ReadAllText(root + "GameRoot.Lesson130.cs"));
            StringAssert.Contains("out var frame, out _, 0, true);", File.ReadAllText(root + "GameRoot.Lesson130.cs"));
            StringAssert.Contains("if (down140)", File.ReadAllText(root + "Board/Layout131.cs"));
            StringAssert.Contains("QaBombScene140(sb);", File.ReadAllText(root + "GameRoot.Lesson131.cs"));
            string yo = File.ReadAllText("Tools/ekip/yeni_oyuncu.js");
            StringAssert.Contains("p.state.baud", yo);
            StringAssert.Contains("x(lit|path|hand|box|task|bomb)", yo);
        }
    }
}
