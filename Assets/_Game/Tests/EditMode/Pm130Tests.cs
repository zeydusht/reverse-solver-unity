using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using ReverseSolver.Presentation;

namespace ReverseSolver.Core.Tests
{
    /* PM_130 §6: the lessons (show -> practice -> finish), the tap gate, Jigo's rules. The screens themselves (the strip,
       the boxes, the win screen) are measured by the PlayMode capture and the build's tester. */
    public sealed class Pm130Tests
    {
        static LevelSet Sl100 => LevelParser.Parse(File.ReadAllText("Assets/_Game/Levels/sl100.json"));

        static readonly (int lv, string kind)[] Lessons =
        {
            (3, "lock"), (6, "scissors"), (7, "chain"), (11, "bomb"), (13, "hammer"), (18, "clock"), (21, "wall"), (25, "wand"),
        };

        // ---- §2, §5: every lesson board ------------------------------------------------------------------------------

        /* (a) the show ends with its guidance, (c) a correct bot finishes, show <= 15 s and level <= 60 s at a bot's pace. */
        [Test]
        public void EveryLessonBoardPassesItsCheck()
        {
            var set = Sl100;
            var lines = new List<string>();
            foreach (var (lv, kind) in Lessons)
            {
                var level = set.Levels[lv - 1];
                if (kind == "lock" || kind == "chain" || kind == "bomb" || kind == "wall") Assert.AreEqual(kind, level.Lesson, $"level {lv}");
                else Assert.AreEqual(kind, level.BoosterIntro?.Id, $"level {lv}");
                var r = LessonCheck130.Run(level, kind);
                Assert.IsTrue(r.Ok, $"level {lv} {kind}: {r.Why}");
                Assert.That(r.ShowSeconds, Is.LessThanOrEqualTo(LessonCheck130.ShowLimit), $"level {lv} show");
                Assert.That(r.LevelSeconds, Is.LessThanOrEqualTo(LessonCheck130.LevelLimit), $"level {lv} whole");
                lines.Add($"{lv} {kind}: gösterme {r.ShowSeconds:0.0} sn, bölüm {r.LevelSeconds:0.0} sn, uygulama {r.PracticeMoves} hamle; {r.Note}");
            }
            TestContext.WriteLine(string.Join("\n", lines));
        }

        /* The lock lesson's unguided move is the player's: every free piece they may pick ends the show the same way. */
        [Test]
        public void TheLockLessonHoldsForEveryPick()
        {
            var level = Sl100.Levels[2];
            for (int choice = 0; choice < 12; choice++)
            {
                var r = LessonCheck130.Run(level, "lock", choice);
                Assert.IsTrue(r.Ok, $"pick {choice}: {r.Why}");
            }
        }

        /* (b) a player who ignores the obstacle is stuck or loses in the practice. */
        [Test]
        public void IgnoringTheObstacleFailsInThePractice()
        {
            var set = Sl100;
            foreach (var (lv, kind) in Lessons.Where(x => x.kind == "lock" || x.kind == "chain" || x.kind == "bomb" || x.kind == "wall"))
            {
                var r = LessonCheck130.Run(set.Levels[lv - 1], kind);
                Assert.IsTrue(r.Ok, r.Why);
                var s = r.Practice.Clone();
                int t = r.Target;
                Assert.That(t, Is.GreaterThanOrEqualTo(0), $"{kind}: a target");
                switch (kind)
                {
                    case "lock":
                        Assert.Greater(s.NailAt(t), 0, "the lock is shut at the practice's start");
                        foreach (var d in DirExt.All) Assert.AreNotEqual(CommandResult.Ok, s.TryExit(t, d), $"lock {d}");
                        break;
                    case "chain":
                    case "wall":
                        foreach (var d in DirExt.All) Assert.AreNotEqual(CommandResult.Ok, s.TryExit(t, d), $"{kind} {d}");
                        break;
                    case "bomb":
                        // everything but the bomb: it goes off
                        while (!s.IsOver)
                        {
                            int next = FirstFree(s, t);
                            if (next < 0) break;
                            s.TryExit(next, TravelRule.ExitDirs(s.Board, next)[0]);
                        }
                        Assert.AreEqual(Outcome.Bomb, s.Outcome, "the forgetful player loses to the bomb");
                        break;
                }
            }
        }

        /* (d) §2.1: a practice that ends in a loss goes back to its start: the same board, numbers, clock and moves; no
           record, and the rewind is counted (Jigo: not a first try, not a loss). */
        [Test]
        public void ARewoundPracticeIsItsStartAgain()
        {
            var r = LessonCheck130.Run(Sl100.Levels[10], "bomb");
            Assert.IsTrue(r.Ok, r.Why);
            var s = r.Practice.Clone();
            var before = Snapshot(s);
            var mark = s.MarkNow();
            int raised = 0;
            s.EventRaised += e => { if (e.Kind == EventKind.Rewound) raised++; };
            while (!s.IsOver)
            {
                int next = FirstFree(s, r.Target);
                if (next < 0) break;
                s.TryExit(next, TravelRule.ExitDirs(s.Board, next)[0]);
            }
            Assert.AreEqual(Outcome.Bomb, s.Outcome);
            s.Rewind(mark);
            Assert.AreEqual(before, Snapshot(s));
            Assert.AreEqual(Outcome.None, s.Outcome);
            Assert.IsNull(s.Record, "the undone end leaves no record");
            Assert.AreEqual(1, s.Rewinds);
            Assert.AreEqual(1, raised, "one Rewound event");
            // and it still plays to the end
            var bot = SmartPlayer.PlayFrom(s);
            Assert.AreEqual(SmartVerdict.Won, bot.Verdict, bot.ToString());
        }

        static int FirstFree(GameSession s, int but)
        {
            foreach (int p in s.Board.PresentPieces()) if (p != but && s.NailAt(p) == 0 && TravelRule.CanExit(s.Board, p)) return p;
            return -1;
        }

        static string Snapshot(GameSession s) =>
            string.Join(",", s.Board.PresentPieces().OrderBy(p => p)) + "|" + string.Join(",", s.Nails.OrderBy(k => k.Key).Select(k => k.Key + ":" + k.Value))
            + "|" + string.Join(",", s.Bombs.OrderBy(k => k.Key).Select(k => k.Key + ":" + k.Value)) + $"|{s.TimeLeft}|{s.ElapsedSeconds}|{s.Moves}|{s.Jams}|{s.Continues}";

        /* §5: the new boards are new ids at version 1, and the embedded copy (Resources/Live) carries them. */
        [Test]
        public void TheEmbeddedCopyCarriesTheNewBoards()
        {
            var set = Sl100;
            var embedded = LevelParser.Parse(File.ReadAllText("Assets/Resources/Live/levels.json"));
            Assert.AreEqual(set.Levels.Count, embedded.Levels.Count);
            foreach (var (lv, _) in Lessons)
            {
                var a = set.Levels[lv - 1]; var b = embedded.Levels[lv - 1];
                Assert.AreEqual(a.Id, b.Id, $"level {lv}");
                Assert.AreEqual(a.Version, b.Version, $"level {lv}");
                Assert.AreEqual(a.Pieces.Count, b.Pieces.Count, $"level {lv}");
                Assert.AreEqual(a.TimerSeconds, b.TimerSeconds, $"level {lv}");
            }
            var ids = set.Levels.Select(l => l.Id).ToList();
            Assert.AreEqual(ids.Count, ids.Distinct().Count(), "ids are not reused");
        }

        // ---- §2.1: no button; a tap after 0.6 s --------------------------------------------------------------------

        [Test]
        public void ALessonStepGoesOnFromATapNotAButton()
        {
            Assert.AreEqual(.6f, GameRoot.TapGate130, 1e-4f);
            Assert.AreEqual(2.4f, GameRoot.SceneGate130, 1e-4f, "a step with a scene: one whole loop");
            Assert.IsTrue(LessonBox127.TapCue, "the box has no Got-it button");
            var script = TutorialScript.Load();
            foreach (int slot in new[] { 1, 3, 6, 10, 14, 5, 9, 15, 23 })
                foreach (var s in script.ForSlot(slot, true))
                    Assert.IsFalse(s.devam, $"slot {slot} step {s.adim}: no Devam");
            string root = File.ReadAllText("Assets/_Game/Presentation/GameRoot.cs");
            StringAssert.Contains("PressTapStep130", root, "a tap anywhere goes on");
            string lesson = File.ReadAllText("Assets/_Game/Presentation/GameRoot.Lesson130.cs");
            StringAssert.Contains("TapOpen130", lesson);
            StringAssert.Contains("TapCue130.Show", lesson, "the faint finger under the box");
            string guide = File.ReadAllText("Assets/_Game/Presentation/GameRoot.Guide82.cs");
            StringAssert.Contains("GuideTapOpen130", guide, "level 1's guide: the same gate");
        }

        // ---- §3: Jigo ----------------------------------------------------------------------------------------------

        static LevelFacts Facts(double rate, double p10, int players = 40, int version = 1, int levels = 100)
        {
            var f = new LevelFacts();
            for (int lv = 1; lv <= levels; lv++)
                f.Add("L" + lv, new LevelFacts.Fact { Version = version, Players = players, FirstTries = players, FirstWinRate = rate, P10 = p10, P50 = p10 * 2 });
            return f;
        }

        static JigoRules.Win WinOn(int lv, int attempt = 1, bool hard = false, int jams = 0, double seconds = 10, int losses = 0, int rewinds = 0) =>
            new JigoRules.Win { Level = lv, LevelId = "L" + lv, Version = 1, Hard = hard, Attempt = attempt, Jams = jams, Seconds = seconds, Losses = losses, Rewinds = rewinds };

        [Test]
        public void JigoIsSilentOnTheFirstTenLevels()
        {
            var st = new JigoRules.State();
            var facts = Facts(.05, 60);
            for (int lv = 1; lv <= 10; lv++)
                Assert.AreEqual(JigoRules.None, JigoRules.OnWin(st, WinOn(lv, hard: true), facts, out _), $"level {lv}");
            Assert.AreEqual(10, st.Streak, "the counters still move");
        }

        /* 30 levels after the lessons, every one won first try with every rule ready to fire: at most 10 balloons
           (one win in three), never the same rule twice running. And random players the same. */
        [Test]
        public void ThirtyLevelsAtMostTenBalloonsNoRepeats()
        {
            var st = new JigoRules.State();
            var facts = Facts(.05, 60);
            var said = new List<int>();
            for (int lv = 11; lv <= 40; lv++)
            {
                int rule = JigoRules.OnWin(st, WinOn(lv, hard: lv % 2 == 0), facts, out _);
                if (rule != JigoRules.None) said.Add(rule);
            }
            Assert.That(said.Count, Is.InRange(1, 10), string.Join(",", said));
            for (int i = 1; i < said.Count; i++) Assert.AreNotEqual(said[i - 1], said[i], string.Join(",", said));

            for (uint seed = 1; seed <= 200; seed++)
            {
                var rng = new Mulberry32(seed);
                st = new JigoRules.State();
                var seq = new List<int>();
                int gap = 99;
                for (int lv = 11; lv <= 40; lv++)
                {
                    int losses = rng.NextDouble() < .2 ? (int)(rng.NextDouble() * 5) : 0;
                    var w = WinOn(lv, attempt: losses + 1, hard: rng.NextDouble() < .3, jams: rng.NextDouble() < .5 ? 0 : 1,
                        seconds: 5 + rng.NextDouble() * 100, losses: losses, rewinds: rng.NextDouble() < .05 ? 1 : 0);
                    int rule = JigoRules.OnWin(st, w, rng.NextDouble() < .5 ? facts : LevelFacts.None, out _);
                    gap++;
                    if (rule == JigoRules.None) continue;
                    Assert.That(gap, Is.GreaterThanOrEqualTo(JigoRules.Every), $"seed {seed}: one win in three");
                    gap = 0;
                    seq.Add(rule);
                }
                Assert.That(seq.Count, Is.LessThanOrEqualTo(10), $"seed {seed}");
                for (int i = 1; i < seq.Count; i++) Assert.AreNotEqual(seq[i - 1], seq[i], $"seed {seed}: {string.Join(",", seq)}");
            }
        }

        /* Rules 1 and 5 only with real numbers: no file, fewer than 30 players or another version: never. */
        [Test]
        public void NoRealNumbersNoRulesOneAndFive()
        {
            foreach (var facts in new[] { LevelFacts.None, Facts(.05, 60, players: 29), Facts(.05, 60, version: 2), LevelFacts.Parse("not json") })
            {
                var st = new JigoRules.State();
                for (int lv = 11; lv <= 100; lv++)
                {
                    int rule = JigoRules.OnWin(st, WinOn(lv, seconds: 1), facts, out _);
                    Assert.AreNotEqual(JigoRules.FirstTryRate, rule, $"level {lv}");
                    Assert.AreNotEqual(JigoRules.Fast, rule, $"level {lv}");
                }
            }
            // with them, rule 1 says the real percent
            var real = new JigoRules.State();
            Assert.AreEqual(JigoRules.FirstTryRate, JigoRules.OnWin(real, WinOn(12), Facts(.04, 60), out int n));
            Assert.AreEqual(4, n);
            var parsed = LevelFacts.Parse("{\"format\":1,\"levels\":{\"S43\":{\"v\":2,\"players\":41,\"first\":40,\"first_win\":0.33,\"p10\":14.2,\"p50\":27.0}}}");
            Assert.IsNotNull(parsed.For("S43", 2));
            Assert.IsNull(parsed.For("S43", 3), "another version");
            Assert.AreEqual(.33, parsed.For("S43", 2).FirstWinRate, 1e-9);
        }

        /* A rewound practice is not a first try and not a loss (rule 4 counts the device's real losses). */
        [Test]
        public void ARewindIsNeitherAFirstTryNorALoss()
        {
            Assert.IsTrue(JigoRules.FirstTry(WinOn(12)));
            Assert.IsFalse(JigoRules.FirstTry(WinOn(12, rewinds: 1)));
            Assert.IsFalse(JigoRules.Holds(JigoRules.LongFight, new JigoRules.State(), WinOn(12, rewinds: 3), null, out _));
            Assert.IsTrue(JigoRules.Holds(JigoRules.LongFight, new JigoRules.State(), WinOn(12, attempt: 4, losses: 3), null, out int n));
            Assert.AreEqual(4, n);
            var st = new JigoRules.State { Streak = 2 };
            JigoRules.OnWin(st, WinOn(12, rewinds: 1), LevelFacts.None, out _);
            Assert.AreEqual(0, st.Streak, "a rewound win breaks the first-try streak");
            var back = JigoRules.State.Load(new JigoRules.State { Streak = 3, WinsSinceTalk = 1, LastRule = 2, Talks = 5 }.Save());
            Assert.AreEqual("3,1,2,5", back.Save());
        }

        /* The six lines: Turkish suffixes after a number, the number bold (royal blue in the balloon). */
        [Test]
        public void JigosLinesReadRight()
        {
            var cases = new Dictionary<int, string> { { 1, "i" }, { 2, "si" }, { 3, "ü" }, { 4, "ü" }, { 6, "sı" }, { 9, "u" }, { 10, "u" }, { 20, "si" },
                { 30, "u" }, { 35, "i" }, { 40, "ı" }, { 50, "si" }, { 60, "ı" }, { 70, "i" }, { 80, "i" }, { 90, "ı" }, { 100, "ü" } };
            foreach (var kv in cases) Assert.AreEqual(kv.Value, Texts.TrOf130(kv.Key), $"%{kv.Key}");
            Assert.AreEqual("ından", Texts.TrFrom130(90));
            Assert.AreEqual("ünden", Texts.TrFrom130(4));
            Assert.AreEqual("undan", Texts.TrFrom130(10));
            Assert.AreEqual("sinden", Texts.TrFrom130(20));
            // a long line goes on two rows in the middle, never cut with "…" (the bold marks stay whole)
            Assert.AreEqual("Bu bölümü oyuncuların yalnız\n**%4**'ü ilk denemede geçiyor!", P21WinView.TwoLines130("Bu bölümü oyuncuların yalnız **%4**'ü ilk denemede geçiyor!"));
            Assert.AreEqual("kısa", P21WinView.TwoLines130("kısa"));
            bool tr = Lang.Tr;
            try
            {
                Lang.Tr = true;
                Assert.AreEqual("Bu bölümü oyuncuların yalnız **%4**'ü ilk denemede geçiyor!", Texts.JigoLine130(1, 4));
                Assert.AreEqual("Oyuncuların **%90**'ından hızlı bitirdin!", Texts.JigoLine130(5, 90));
                for (int rule = 1; rule <= 6; rule++)
                {
                    string line = Texts.JigoLine130(rule, JigoRules.Example(rule, 50));
                    Assert.IsNotEmpty(line, $"rule {rule}");
                    Assert.That(line, Does.Contain("**"), $"rule {rule}: its number or its point in bold");
                    Assert.That(Lesson127.MarkBold(line), Does.Not.Contain("**"), $"rule {rule}");
                }
            }
            finally { Lang.Tr = tr; }
        }

        [Test]
        public void JigoIsWiredToTheWinScreen()
        {
            string win = File.ReadAllText("Assets/_Game/Presentation/GameRoot.Win21.cs");
            StringAssert.Contains("Jigo130(preview);", win);
            string jigo = File.ReadAllText("Assets/_Game/Presentation/GameRoot.Jigo130.cs");
            StringAssert.Contains("\"jigosoz\"", jigo);
            StringAssert.Contains("\"jigotest\"", jigo);
            StringAssert.Contains("Rewinds = _session.Rewinds", jigo);
            Assert.IsFalse(File.Exists("Assets/_Game/Presentation/Ui/JigoSay127.cs"), "no pool of praise");
        }
    }
}
