using System;
using System.Collections.Generic;
using System.IO;
using NUnit.Framework;
using ReverseSolver.Presentation;
using UnityEngine;

namespace ReverseSolver.Core.Tests
{
    /* PM_126: iPhone QA round 2 (TestFlight 1.0.0 (11)) -> 1.0.0 (12). */
    public class Pm126Tests
    {
        static LevelSet Sl100 => LevelParser.Parse(File.ReadAllText("Assets/_Game/Levels/sl100.json"));

        /* §1: one rule for every avatar: the disc fills the ring's opening, the Jiggle a fixed share of it. */
        [Test]
        public void TheAvatarFillsItsRingsOpening()
        {
            foreach (float hole in new[] { 51f, 54f, 90f })
            {
                Assert.That(AvatarBadge.RingSize(hole) * AvatarBadge.RingHole, Is.EqualTo(hole).Within(.01f), "the ring's opening is the hole");
                Assert.That(AvatarBadge.FigureSize(hole) * 103f / 180f, Is.EqualTo(hole * AvatarBadge.FigureShare).Within(.01f), "the Jiggle's share");
            }
            Assert.That(AvatarBadge.Tuck, Is.GreaterThan(0), "the disc goes a little under the ring: no light rim");
            StringAssert.Contains("plate.transform.localScale = Vector3.one * (plateH / native)", File.ReadAllText("Assets/_Game/Presentation/Ui/Screens.cs"),
                "the menu's plate is scaled whole: its ring stays round, its opening where RingOf says");
            StringAssert.DoesNotContain("avatar-disc\", new Vector2(c.x, avY), Vector2.one * avSize * .7f", File.ReadAllText("Assets/_Game/Presentation/Ui/ProfileCard.cs"));
        }

        /* §4: the profile's total counts the real play time (the clock does not run on level 1, in a lesson or before
           the first move). */
        [Test]
        public void TheTotalTimeCountsRealPlay()
        {
            var stats = new PlayStats();
            stats.Add(new AttemptRecord { LevelId = "S41", Result = "win", Attempt = 1, DurationSeconds = 0 }, 120, 38);
            stats.Add(new AttemptRecord { LevelId = "S42", Result = "win", Attempt = 1, DurationSeconds = 20 }, 72, 15);
            Assert.AreEqual(38 + 20, stats.TotalSeconds);
            Assert.AreEqual(Lang.T("58 sec", "58 sn"), Texts.PlayTime(58));
            Assert.AreEqual(Lang.T("4 min", "4 dk"), Texts.PlayTime(4 * 60 + 30));
        }

        /* §5, §7: no card at a level's start on sl100 (lessons play on the board; a new booster is announced on the win
           screen before its level). */
        [Test]
        public void NoStartCardsAndTheLessonsArePlayed()
        {
            Assert.IsFalse(GameRoot.StartCards126, "the cards are off by default");
            var script = TutorialScript.Load();
            foreach (int slot in new[] { 3, 6, 10, 14 })
            {
                var first = script.ForSlot(slot, true);
                Assert.That(first.Count, Is.GreaterThanOrEqualTo(2), $"slot {slot}: the lesson is played in steps");   // PM_127: the lock in two
                Assert.IsTrue(first.Exists(s => s.tur == "surukle"), $"slot {slot}: the player moves a piece");
                Assert.AreEqual(0, script.ForSlot(slot, false).Count, $"slot {slot}: a retry has no lesson");
                foreach (var s in first) Assert.IsNotEmpty(Texts.TutorialCopy(s.metinAnahtari), $"slot {slot}: {s.metinAnahtari}");
            }
            // PM_127: the jam's "why" is the next step's own line (chain_open, wall_why), not a second line on the same step
            Assert.IsNotEmpty(Texts.TutorialCopy("chain_open"));
            Assert.IsNotEmpty(Texts.TutorialCopy("wall_why"));
        }

        /* §6: the lesson levels small (<= 20 pieces), solvable, with the moves their lessons need. */
        [Test]
        public void TheLessonLevelsAreSmallAndTeachable()
        {
            var set = Sl100;
            var lessons = new Dictionary<string, LevelData>();
            foreach (var l in set.Levels) if (l.Lesson != null) lessons[l.Lesson] = l;
            CollectionAssert.AreEquivalent(new[] { "lock", "chain", "bomb", "wall" }, lessons.Keys);
            foreach (var l in lessons.Values)
            {
                Assert.That(l.Pieces.Count, Is.LessThanOrEqualTo(l.Lesson == "bomb" ? 25 : 20), $"{l.Id}: small");   // PM_130 §2.4: the bomb lesson 5×5
                Assert.IsTrue(GreedySolver.Solve(l).Solved, $"{l.Id}: GreedySolver solves it");
                Assert.That(l.TimerSeconds, Is.GreaterThanOrEqualTo(3 * l.Pieces.Count), $"{l.Id}: generous time (3 s a piece)");
            }
            Assert.AreEqual(7, lessons["chain"].Number); Assert.AreEqual(21, lessons["wall"].Number);
            var chain = new GameSession(lessons["chain"], 1, "t", new Mulberry32(1));
            Assert.IsTrue(TutorialScript.LessonChain(chain, out var jam, out int opener), "the chain lesson's jam and its opener");
            Assert.IsFalse(chain.Probe(jam.Piece, jam.Dir).Exit);
            Assert.IsTrue(TravelRule.CanExit(chain.Board, opener));
            var wall = new GameSession(lessons["wall"], 1, "t", new Mulberry32(1));
            Assert.IsTrue(TutorialScript.LessonWall(wall, out var into, out var escape), "the wall lesson's piece");
            Assert.IsTrue(wall.Probe(escape.Piece, escape.Dir).Exit);
            foreach (var key in new[] { "lock", "bomb" })
            {
                var s = new GameSession(lessons[key], 1, "t", new Mulberry32(1));
                Assert.IsTrue(TutorialScript.LessonFree(s, out var free), $"{key}: a free piece to play");
                Assert.IsFalse(lessons[key].Bombs.ContainsKey(free.Piece));
                Assert.AreEqual(0, s.NailAt(free.Piece));
            }
        }

        /* §7: the boosters announced on the win screens before 6, 13, 18, 25. */
        [Test]
        public void ABoosterIsAnnouncedTheLevelBefore()
        {
            var set = Sl100;
            var announced = new List<int>();
            for (int i = 0; i + 1 < set.Levels.Count; i++)
            {
                var next = set.Levels[i + 1];
                foreach (var b in BoosterExt.All)
                    if (next.Unlock != null && next.Unlock.TryGetValue(b.Id(), out int at) && at == next.Number) announced.Add(set.Levels[i].Number);
            }
            CollectionAssert.AreEqual(new[] { 5, 12, 17, 24 }, announced);
        }

        /* §8: every level has a time; level 1 and the lessons show it (no "No limit"). */
        [Test]
        public void EveryLevelHasATime()
        {
            foreach (var l in Sl100.Levels) Assert.That(l.TimerSeconds, Is.GreaterThan(0), l.Id);
            StringAssert.Contains("public static bool NoLimitText = false;", File.ReadAllText("Assets/_Game/Presentation/Ui/Hud54.cs"), "no \"No limit\" text by default");
        }

        /* §9: the chest with the screen, one tap, the buttons on their beats by 1.5 s. */
        [Test]
        public void TheWinScreenIsQuick()
        {
            var fan = BeatMap.Of("g");
            var plan = P21WinView.Plan(fan.beats.Length);
            Assert.That(fan.beats[plan[5]], Is.LessThanOrEqualTo(1.5f), "Menu (the later button) by 1.5 s");
            Assert.That(P21WinView.CoinStart83, Is.LessThan(.2f), "the gold leaves as the lid opens");
            string src = File.ReadAllText("Assets/_Game/Presentation/Ui/P21WinView.cs");
            // PM_132 §5 (Zeyd: "it didn't make me tap"): with a chest the buttons wait for its one tap; without, on their beats
            StringAssert.Contains("bool chestWait = _c83 != null;", src, "the buttons wait for the chest's tap");
            StringAssert.Contains("_c83Rect.Contains(point)) PressChest83(point)", src, "the entrance's skip opens it only on the chest");
            // PM_133 §6.2: three taps open it (tick, tick, the lid); fast taps wait their turn
            Assert.That(P21WinView.TapGap133, Is.GreaterThanOrEqualTo(.15f));
            StringAssert.Contains("if (_c83Taps >= 3) { Collect133(now); return; }", src, "the fourth tap collects");
            StringAssert.Contains("Open133(now);", src, "the third tap opens it");
        }

        /* §10: 500 gold to start (the live default and a new save), no top-up to 5000 for a new save. */
        [Test]
        public void TheStartIsFiveHundredGold()
        {
            Assert.AreEqual(500, new LiveConfig().StartCoins);
            Assert.AreEqual(500, LiveConfig.Parse(File.ReadAllText("Assets/Resources/Live/config.json")).StartCoins);
            int keep = ContinueRules.DefaultStartCoins;
            try
            {
                ContinueRules.DefaultStartCoins = 500;
                Assert.AreEqual(500, new SaveData(new MemoryStore(), () => "d").Coins);
            }
            finally { ContinueRules.DefaultStartCoins = keep; }
        }

        /* §14, §15: the slide 2 dB lower and on the release; the DSP buffer at "Best latency". */
        [Test]
        public void TheSlideIsQuieterAndOnTime()
        {
            Assert.That(20 * Mathf.Log10(GameRoot.SlideCut126), Is.EqualTo(-2f).Within(.05f));
            Assert.IsTrue(GameRoot.ExitAtRelease126);
            string audio = File.ReadAllText("ProjectSettings/AudioManager.asset");
            StringAssert.Contains("m_DSPBufferSize: 256", audio);
        }

        /* §16: a chained pair with no room nudges in like a single piece. */
        [Test]
        public void AChainedPairNudgesLikeAPiece() => Assert.That(BoardView.ChainNudge, Is.EqualTo(.08f).Within(1e-4f));

        /* §17: a load failure goes to ad_failed with its code as short JSON; the network column says the units. */
        [Test]
        public void ALoadFailureIsReported()
        {
            var keepNet = Ads.Network; var keepEvent = Ads.Event;
            var rows = new List<(string evt, string placement, string network, string value)>();
            try
            {
                var net = new FailNet();
                Ads.Network = net;
                Ads.Event = (e, p, n, r, v, w) => rows.Add((e, p, n, v));
                Ads.Hook();
                net.Fail("load_rewarded", "{\"code\":3,\"domain\":\"com.google.admob\",\"msg\":\"No fill.\"}");
                Assert.AreEqual(1, rows.Count);
                Assert.AreEqual("ad_failed", rows[0].evt);
                Assert.AreEqual("load_rewarded", rows[0].placement);
                Assert.AreEqual("admob_test", rows[0].network);
                StringAssert.Contains("\"code\":3", rows[0].value);
            }
            finally { Ads.Network = keepNet; Ads.Event = keepEvent; }
            StringAssert.Contains("AdKeys.TestDevice || RS_IsSandbox() == 1", File.ReadAllText("Assets/_Game/Platform/AdMob/AdMobAdNetwork.cs"), "TestFlight takes the test units");
            StringAssert.Contains("sandboxReceipt", File.ReadAllText("Assets/Plugins/iOS/RSApp.mm"));
        }

        sealed class FailNet : IAdNetwork
        {
            public string Name => "admob_test";
            public bool Initialized => true;
            public event Action<string, string, double, string> Revenue { add { } remove { } }
            public event Action<string, string> LoadFailed;
            public void Fail(string placement, string json) => LoadFailed?.Invoke(placement, json);
            public void Init(Action<string> attStatus) { }
            public bool IsReady(bool rewarded) => false;
            public void Show(bool rewarded, string placement, Action<AdResult, string> done) => done(AdResult.NotReady, null);
            public void ShowDebugger() { }
            public void ShowPrivacyOptions() { }
            public string Describe() => "";
        }

        /* §18: one perf row per level: the frames' numbers as short JSON; the app keeps 60 FPS. */
        [Test]
        public void PerfRowsAndSixtyFps()
        {
            var p = new FramePerf();
            for (int i = 0; i < 57; i++) p.Add(1 / 60.0);
            p.Add(.035); p.Add(.05); p.Add(.02);
            p.Add(5);   // the app in the background: not a frame
            Assert.AreEqual(60, p.Frames);
            Assert.AreEqual(2, p.Over20);
            string json = p.Json(true, 1, "iPhone15,2");
            foreach (var k in new[] { "\"fps_avg\":", "\"pct_over20ms\":3.3", "\"max_ms\":50", "\"low_power\":true", "\"thermal\":1", "\"model\":\"iPhone15,2\"" })
                StringAssert.Contains(k, json);
            string host = File.ReadAllText("Assets/_Game/Platform/Native/NativeHost.cs");
            StringAssert.Contains("TargetFps = 60", host);
            StringAssert.Contains("Application.targetFrameRate = TargetFps", host);
            StringAssert.Contains("if (!FrameRateKept())", host, "set again whenever something moved it");
        }

        /* §19: the app's version line is "1.0.0 (12)". */
        [Test]
        public void TheVersionLineIsTheAppsVersion()
        {
            Assert.AreEqual("15", ReverseSolver.EditorTools.IosBuild.BuildNumber);   // PM_140: TestFlight 15
            StringAssert.Contains("\\\"build_no\\\": \\\"\" + BuildNumber", File.ReadAllText("Assets/_Game/Editor/IosBuild.cs"));
            StringAssert.Contains("DeviceInfo.VersionLabel", File.ReadAllText("Assets/_Game/Presentation/Ui/MenuSettings.cs"));
        }
    }
}
