using System.IO;
using System.Linq;
using NUnit.Framework;
using ReverseSolver.Core;
using ReverseSolver.Presentation;
using UnityEngine;

namespace ReverseSolver.Core.Tests
{
    /* PM_138 §1: no write to disk in a transition (the values set wait in memory, every Get sees them, they go into
       PlayerPrefs at the end of a quiet frame or at once when hidden / quitting), and the level's build in steps gives
       the same board as the build in one go. */
    public sealed class Pm138Tests
    {
        [Test]
        public void SetsWaitForAQuietFrameAndReadAtOnce()
        {
            PlayerPrefsStore.Flush();
            bool was = PlayerPrefsStore.HoldOn138;
            PlayerPrefsStore.HoldOn138 = true;
            try
            {
                PlayerPrefs.DeleteKey("rs_t138a"); PlayerPrefs.DeleteKey("rs_t138b");
                var s = new PlayerPrefsStore();
                int w0 = PlayerPrefsStore.SetsWritten;
                s.Set("rs_t138a", "1"); s.Set("rs_t138b", "x"); s.Set("rs_t138a", "2"); s.Save();
                Assert.AreEqual("2", s.Get("rs_t138a"), "the last value reads at once");
                Assert.AreEqual("x", s.Get("rs_t138b"));
                Assert.IsFalse(PlayerPrefs.HasKey("rs_t138a"), "nothing in PlayerPrefs yet");
                PlayerPrefsStore.EndOfFrame(true, 0); PlayerPrefsStore.EndOfFrame(true, 1);
                Assert.IsFalse(PlayerPrefs.HasKey("rs_t138a"), "a transition on screen: still waiting");
                Assert.AreEqual(w0, PlayerPrefsStore.SetsWritten);
                PlayerPrefsStore.EndOfFrame(false, 1.1f);
                Assert.AreEqual(w0 + 2, PlayerPrefsStore.SetsWritten, "three sets of two keys: two writes, after the transition");
                Assert.AreEqual("2", PlayerPrefs.GetString("rs_t138a"));
                Assert.AreEqual(0, PlayerPrefsStore.HeldCount);
                Assert.IsFalse(PlayerPrefsStore.Pending, "the save went with them");

                s.Set("rs_t138a", "3"); s.Delete("rs_t138b");
                Assert.IsNull(s.Get("rs_t138b"), "a delete takes the waiting value too");
                PlayerPrefsStore.EndOfFrame(true, 10); PlayerPrefsStore.EndOfFrame(true, 10 + PlayerPrefsStore.MaxWait + .1f);
                Assert.AreEqual("3", PlayerPrefs.GetString("rs_t138a"), "never more than MaxWait");

                s.Set("rs_t138a", "4"); s.Save(); PlayerPrefsStore.Flush();
                Assert.AreEqual("4", PlayerPrefs.GetString("rs_t138a"), "hidden / paused / quit: at once");
                Assert.IsFalse(PlayerPrefsStore.Pending);
            }
            finally
            {
                PlayerPrefsStore.HoldOn138 = was;
                PlayerPrefs.DeleteKey("rs_t138a"); PlayerPrefs.DeleteKey("rs_t138b");
            }
        }

        [Test]
        public void TheHiddenPageWritesWhatWaits()
        {
            // GameRoot.OnVisibility(false) and OnApplicationQuit flush the store (the PM_135 / PM_136 rule): checked in the source
            string root = File.ReadAllText("Assets/_Game/Presentation/GameRoot.cs");
            StringAssert.Contains("if (!visible) PlayerPrefsStore.Flush();   // PM_136: hidden: no frame may come to write it", root);
            StringAssert.Contains("void OnApplicationQuit() => PlayerPrefsStore.Flush();", root);
            StringAssert.Contains("PlayerPrefsStore.EndOfFrame(Busy136, Time.unscaledTime);", root);
            string native = File.ReadAllText("Assets/_Game/Platform/Native/NativeHost.cs");
            StringAssert.Contains("OnApplicationPause", native);
        }

        [Test]
        public void TheBoardBuiltInStepsIsTheBoardBuiltAtOnce()
        {
            var set = LevelParser.Parse(File.ReadAllText("Assets/_Game/Levels/sl100.json"));
            float was = BoardView.StepMs138;
            int checkedLevels = 0;
            try
            {
                foreach (var level in set.Levels.Where(l => l.Number == 7 || l.Number == 12 || l.Number == 25 || l.Number == 30))
                {
                    var root = new GameObject("pm138 test").transform;
                    try
                    {
                        var a = BoardView.Create(root, new GameSession(level, 1, "test", new Mulberry32(1)), 40, Vector2.zero);
                        BoardView.StepMs138 = -1;   // a step after every piece
                        var b = BoardView.Begin(root, new GameSession(level, 1, "test", new Mulberry32(1)), 40, Vector2.zero);
                        var steps = b.BuildSteps();
                        int n = 0;
                        while (steps.MoveNext()) n++;
                        BoardView.Finish(b);
                        Assert.That(n, Is.GreaterThanOrEqualTo(2 + level.Pieces.Count - 1), $"level {level.Number}: frame, walls, then a piece a step");
                        Assert.AreEqual(Names(a.transform), Names(b.transform), $"level {level.Number}: the same objects");
                        Assert.AreEqual(a.GetComponentsInChildren<Renderer>(true).Length, b.GetComponentsInChildren<Renderer>(true).Length, $"level {level.Number}");
                        checkedLevels++;
                    }
                    finally { Object.DestroyImmediate(root.gameObject); BoardView.StepMs138 = was; }
                }
            }
            finally { BoardView.StepMs138 = was; }
            Assert.AreEqual(4, checkedLevels);
        }

        static string Names(Transform t) => string.Join("|", t.GetComponentsInChildren<Transform>(true).Select(x => x.name));

        [Test]
        public void TheLevelStartIsInStepsAndTheMusicWaitsForTheLast()
        {
            string root = File.ReadAllText("Assets/_Game/Presentation/GameRoot.cs");
            int begin = root.IndexOf("LevelData StartLevelBegin138(", System.StringComparison.Ordinal);
            int end = root.IndexOf("void StartLevelEnd138(", System.StringComparison.Ordinal);
            Assert.That(begin, Is.GreaterThan(0)); Assert.That(end, Is.GreaterThan(begin));
            StringAssert.DoesNotContain("Music.Play(", root.Substring(begin, end - begin), "the music starts where the level shows");
            StringAssert.Contains("Music.Play(Music.Scene.Level)", root.Substring(end, 600));
            StringAssert.Contains("if (_mode == Mode.Playing && !Staging138)", root);
            string dive = File.ReadAllText("Assets/_Game/Presentation/GameRoot.Dive75.cs");
            StringAssert.Contains("FinishLevel138(index)", dive);
            StringAssert.Contains("setup.Prebuild = () => PrebuildLevel138(index);", dive);
        }
        /* PM_138 §2.1: 390 x 664's one line fits one line at 17 pt (with the tap cue's room when the step is tapped). */
        [Test]
        public void TheShortLinesFitOneLineAt664()
        {
            bool was = Lang.Tr, art = Art.On;
            try
            {
                Art.On = true;
                foreach (bool tr in new[] { true, false })
                {
                    Lang.Tr = tr;
                    foreach (var (key, cue) in new[] { ("chain_intro_short", true), ("lesson_wand_try_short", false), ("lesson_wand_jam_short", false) })
                    {
                        string text = Texts.TutorialCopy(key);
                        Assert.IsNotEmpty(text, key);
                        StringAssert.DoesNotContain("\n", text, key);
                        var size = LessonBox127.MeasureBoth(new Vector2(390, 664), text, Texts.TutorialCopy(key.Replace("_short", "_stuck")), out float pt, out bool fits, false, cue ? LessonBox127.LineCue138 : 0, true, true);
                        Assert.IsTrue(fits, $"{key} ({(tr ? "tr" : "en")}) on one line");
                        Assert.AreEqual(LessonBox127.MinPt, pt, key);
                        Assert.AreEqual(LessonBox127.LineH138, size.y, key);
                    }
                }
            }
            finally { Lang.Tr = was; Art.On = art; }
        }

        /* PM_138 §2.3 + §2.5: the wand lesson's steps (try and jam, then its box with the wand's choice; area; the freed
           piece; its "when" line as the practice's) and the chain's shorter waits. */
        [Test]
        public void TheWandLessonIsShorterAndTeachesTheSame()
        {
            var script = TutorialScript.Parse(File.ReadAllText("Assets/_Game/Presentation/Resources/tutorial.json"));
            var wand = script.ForSlot(9, true);
            Assert.AreEqual(new[] { "hata", "booster", "booster_hedef", "surukle", "kural" }, wand.Select(s => s.tur).ToArray());
            Assert.IsTrue(wand[0].birlestir, "no stuck line after the jam");
            Assert.AreEqual("lesson_wand_jam", wand[1].metinAnahtari);
            Assert.IsTrue(wand[4].uygulamada, "the when line is the practice's");
            Assert.AreEqual(1, wand.Count(s => s.uygulamada));
            Assert.IsTrue(wand[3].ovgu && wand[3].secim == "acilan", "the player takes the freed piece out");
            bool was = Lang.Tr;
            try { Lang.Tr = true; StringAssert.Contains("sıkışık", Texts.TutorialCopy("lesson_wand_jam")); StringAssert.Contains("DEĞNEĞİ", Texts.TutorialCopy("lesson_wand_jam")); }
            finally { Lang.Tr = was; }
            Assert.AreEqual(1.3f, GameRoot.WandLinger138, 1e-4, "the tabs' grow (1 s) and 0.3 s");
            Assert.That(GameRoot.WandLinger138, Is.GreaterThanOrEqualTo(BoardView.PopSeconds136 + .3f - 1e-4));
            var chain = script.ForSlot(10, true);
            Assert.AreEqual(.9f, chain.First(s => s.tur == "hata").bekle, 1e-4);
            Assert.AreEqual(2.4f, GameRoot.ChainGate138, 1e-4);
            Assert.That(GameRoot.ChainGate138, Is.GreaterThan(ChainMini127.Part1), "the scene's jam part is seen whole");
            Assert.AreEqual(.3f, GameRoot.PraiseDelay138, 1e-4);
        }

        /* PM_138 §2.4: the win screen's title under the boxes (8 pt) and Menu over the bar (16 pt). */
        [Test]
        public void TheWinScreenFitsBetweenTheHudAndTheBar()
        {
            string win = File.ReadAllText("Assets/_Game/Presentation/Ui/P21WinView.cs");
            StringAssert.Contains("Vector2 AtB(float x, float y) => new Vector2(_screen.x * .5f + (x - 195) * _bScale, MapY138(y));", win);
            StringAssert.Contains("TitleGap138 = 8, MenuGap138 = 16", win);
            StringAssert.Contains("262 * _k138, 294 * _k138", win);
            string root = File.ReadAllText("Assets/_Game/Presentation/GameRoot.Win21.cs");
            StringAssert.Contains("P21WinView.PanelsBottom138 = fit138 ? Hud54.PanelsBottom(_screen, _safe.y) : -1;", root);
            StringAssert.Contains("P21WinView.BarTop138 = fit138 ? Hud54.ButtonsTop(_screen, _safe.w) : -1;", root);
            // the boxes' edge: the Pieces panel's centre and half its body (Hud54.Panel)
            StringAssert.Contains("PanelsBottom(Vector2 screen, float safeTop) => ((181 + 145) / 3f + 290f / 6) * Scale(screen.x)", File.ReadAllText("Assets/_Game/Presentation/Ui/Hud54.cs"));
        }

        /* §1 (the lesson step's first frame): the box's words are measured on one kept text in Play; outside Play nothing
           is left behind, and the same words give the same size twice (the kept text keeps no old size). */
        [Test]
        public void TheLessonBoxMeasuresOnOneTextAndLeavesNothing()
        {
            var screen = new Vector2(390, 664);
            string text = Texts.TutorialCopy("chain_intro");
            var a = LessonBox127.Measure(screen, text, out float ptA, out bool fitsA, false, 0);
            var line = LessonBox127.Measure(screen, Texts.TutorialCopy("chain_intro_short"), out _, out _, false, 0, false, true);
            var b = LessonBox127.Measure(screen, text, out float ptB, out bool fitsB, false, 0);
            Assert.AreEqual(a, b); Assert.AreEqual(ptA, ptB); Assert.AreEqual(fitsA, fitsB);
            Assert.AreEqual(LessonBox127.LineH138, line.y);
            Assert.IsNull(GameObject.Find("lesson box probe 138"), "the probe is not kept outside Play");
            Assert.IsNull(GameObject.Find("lesson box probe"), "no old probe either");
        }

        /* §1 (a session's first dive): the warm-up prepares the menu's dive and throws it away (no hide, no step, the
           shared lines' share kept); it waits for a quiet frame and can be turned off. */
        [Test]
        public void TheFirstDiveIsWarmedOutOfSight()
        {
            string dive = File.ReadAllText("Assets/_Game/Presentation/Ui/Dive75.cs");
            StringAssert.Contains("public static void Warm138(Setup s)", dive);
            StringAssert.Contains("finally { LinesEnd = lines; Destroy(d.gameObject); }", dive);
            string warm = File.ReadAllText("Assets/_Game/Presentation/GameRoot.Warm138.cs");
            StringAssert.Contains("MenuDiveSetup138(MenuNext82(), false, menu, shift)", warm);
            StringAssert.Contains("catch (System.Exception e) { error = e.GetType().Name; }", warm);
            StringAssert.Contains("\"dalisisinma138\") == \"0\"", warm);
            StringAssert.Contains("WarmFrame137(ref _diveQuiet138", warm);
            string setup = File.ReadAllText("Assets/_Game/Presentation/GameRoot.Dive75.cs");
            StringAssert.Contains("if (ui) setup.Hide =", setup);
            StringAssert.Contains("var fade = ui ? MenuFader() : null;", setup);
            StringAssert.Contains("m?.PaintingTexture ?? (ui ? null : _board?.Image as Texture2D ?? Texture2D.whiteTexture)", setup);
        }

        [Test]
        public void AOneLineBoxSlidesBesideAWayOverTheBoard()
        {
            // 390 x 664, 25's first step: the piece's way (and the hand) in the middle of the strip over the board
            var bands = new Bands131 { Screen = new Vector2(390, 664), HudBottom = 160, BarTop = 600,
                Band1 = new Rect(8, 169, 374, 29.2f), Band3 = new Rect(8, 561.2f, 374, 22.2f), Frame = new Rect(22, 207, 346, 340) };
            var way = new Rect(195, 150, 78, 60);
            var keep = new System.Collections.Generic.List<Rect> { way };
            var foot = new Vector2(131, 27);
            var c = Layout131.PlaceBox(bands, foot, keep, new Vector2(234, 250), out int where, true, false, false, true);
            Assert.AreEqual(1, where);
            var r = new Rect(c - foot / 2, foot);
            Assert.IsFalse(r.Overlaps(way), $"{r}");
            Assert.That(r.xMin, Is.GreaterThanOrEqualTo(Layout131.Edge - .01f));
            Layout131.PlaceBox(bands, foot, keep, new Vector2(234, 250), out int old, true, false, false);
            Assert.AreNotEqual(1, old, "without the slide: as before");
            // 390 x 844 keeps its words: the short line first as it is, the tiny one only to slide
            Assert.Less(Texts.TutorialCopy("lesson_wand_try_tiny").Length, Texts.TutorialCopy("lesson_wand_try_short").Length);
            string spot = File.ReadAllText("Assets/_Game/Presentation/Board/TutorialSpotlight.cs");
            StringAssert.Contains("string lineText = slide ? plan.TinyText ?? plan.ShortText : plan.ShortText;", spot);
            StringAssert.Contains("foreach (bool slide in new[] { false, true })", spot);
        }

        [Test]
        public void CodexSonuc1Fixes()
        {
            // #7: the chain's try has a one line at 664, its way named; the way a box keeps off runs to the screen's edge
            bool was = Lang.Tr, art = Art.On;
            try
            {
                Art.On = true;
                foreach (bool tr in new[] { true, false })
                {
                    Lang.Tr = tr;
                    foreach (var d in new[] { Dir.U, Dir.D, Dir.L, Dir.R })
                    {
                        string text = Texts.TutorialCopy("chain_try_short").Replace("{dir}", Texts.Toward131(d));
                        LessonBox127.MeasureBoth(new Vector2(390, 664), text, Texts.TutorialCopy("chain_try_stuck"), out _, out bool fits, false, 0, true, true);
                        Assert.IsTrue(fits, $"{text} on one line");
                    }
                }
            }
            finally { Lang.Tr = was; Art.On = art; }
            string lesson = File.ReadAllText("Assets/_Game/Presentation/GameRoot.Lesson131.cs");
            StringAssert.Contains("Dir.U => Rect.MinMaxRect(r.xMin, Mathf.Min(b.yMin, 0), r.xMax, r.yMax),", lesson);
            StringAssert.Contains("_ => Rect.MinMaxRect(r.xMin, r.yMin, r.xMax, Mathf.Max(b.yMax, _screen.y))", lesson);
            // #4 and 25's show: a held red's line comes while the red still shows
            // PM_140 §1b.1: the red holds no line at all now (it was HeldRedResult138 for the held red)
            StringAssert.DoesNotContain("Result133(\"red\"", lesson);
            Assert.Less(GameRoot.HeldRedResult138, GameRoot.RedSeconds133);
            Assert.AreEqual(GameRoot.RedSeconds133 * .75f, GameRoot.HeldRedResult138, 1e-4, "the two blinks end (Contact131.Flash with a hold)");
            // #3: the lesson's wand (it works on the area at once) does not say "then confirm"
            Assert.IsFalse(Texts.WandPickHint138.Contains(","));
            StringAssert.Contains("bool WandHint138() => WandAuto138 && TutorialActive && _trainingUse == Booster.Wand;", File.ReadAllText("Assets/_Game/Presentation/GameRoot.Lesson138.cs"));
            StringAssert.Contains("P21BoosterView.WandAutoHint138 = WandHint138;",
                File.ReadAllText("Assets/_Game/Presentation/GameRoot.Boosters21.cs"));
        }

        [Test]
        public void TheFreePlaySupportWaitsForTheLessonsLine()
        {
            string guide = File.ReadAllText("Assets/_Game/Presentation/GameRoot.Guide82.cs");
            StringAssert.Contains("if (SoftScope133 && _taskAt130 >= 0) return;", guide);
            Assert.Less(guide.IndexOf("if (SoftScope133 && _taskAt130 >= 0) return;"), guide.IndexOf("var move = HintPicker.Next(_session);"));
        }
    }
}
