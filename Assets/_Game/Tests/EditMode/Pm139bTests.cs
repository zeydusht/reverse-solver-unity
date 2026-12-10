using System.Collections.Generic;
using System.Text.RegularExpressions;
using NUnit.Framework;
using ReverseSolver.Core;
using ReverseSolver.Presentation;
using UnityEngine;

namespace ReverseSolver.Tests
{
    /* PM_139 §3 (app_version), §4 (the perf row's "top" never empty), §5 (the lesson steps' one line on 390 x 664). */
    public sealed class Pm139bTests
    {
        [Test]
        public void AppVersionSaysTheBuildAndTheFolder()
        {
            Assert.AreEqual("ios-1.0.0(15)", BuildStamp.AppVersion139(true, "1.0.0", "15", null));
            Assert.AreEqual("ios-1.0.0", BuildStamp.AppVersion139(true, "1.0.0", null, null), "no build number: the version alone");
            Assert.AreEqual("web-p139", BuildStamp.AppVersion139(false, "1.0.0", null, "https://zeydusht.github.io/reverse-solver-unity/p139/?lang=tr"));
            Assert.AreEqual("web-p139", BuildStamp.AppVersion139(false, "1.0.0", null, "https://zeydusht.github.io/reverse-solver-unity/p139/index.html?c=qa#x"));
            Assert.AreEqual("web-br", BuildStamp.AppVersion139(false, "1.0.0", null, "https://zeydusht.github.io/reverse-solver-unity/br/"));
            Assert.AreEqual("web-" + BuildStamp.Value, BuildStamp.AppVersion139(false, "1.0.0", null, "http://127.0.0.1:8080/?lang=tr"), "a local root: the stamp");
            Assert.AreEqual("web-" + BuildStamp.Value, BuildStamp.AppVersion139(false, "1.0.0", null, ""), "the editor");
            Assert.AreEqual("web-p139", BuildStamp.AppVersion139(false, "", null, "https://a.b/p1!3&9/"), "only letters, digits, - _ .");
        }

        [Test]
        public void ALongFrameAlwaysSaysWhatItWas()
        {
            var m = new TransitionMeter136();
            TransitionMeter136.Result got = null;
            m.Finished = r => got = r;
            float now = 10;
            Cost136.TakeFrame(out _);
            m.Begin("g_sekme", now);
            m.DoneAt(now);
            for (int i = 0; i < 5; i++) { now += .0167f; m.Tick(16.7f, now); }
            // the first switch's frame: no part of the game's own over half a millisecond, a page drawn for the first time
            Cost136.Add("update", .3); Cost136.Add("late", .1); Cost136.Mark("ilk:sayfa2");
            now += .043f; m.Tick(43, now);
            for (int i = 0; i < 70; i++) { now += .0167f; m.Tick(16.7f, now); }
            m.Finish(now);
            Assert.IsNotNull(got);
            Assert.AreEqual(43, got.MaxMs, .01);
            StringAssert.StartsWith("kod 0.4 ms", got.MaxTop);
            StringAssert.Contains("ilk:sayfa2", got.MaxTop);
            StringAssert.Contains("\"top\":\"kod 0.4 ms, ilk:sayfa2", got.Json());

            // a frame with a named part keeps the part first
            got = null;
            m.Begin("g_sekme", now); m.DoneAt(now);
            now += .0167f; m.Tick(16.7f, now);
            Cost136.Add("update", 30); Cost136.Add("save", 28);
            now += .045f; m.Tick(45, now);
            for (int i = 0; i < 70; i++) { now += .0167f; m.Tick(16.7f, now); }
            m.Finish(now);
            StringAssert.StartsWith("update 30.0, save 28.0", got.MaxTop);
            StringAssert.DoesNotContain("kod", got.MaxTop);
        }

        /* Every lesson step that has no PM_138 "_short" words has a line that fits one row on 390 x 664 in both
           languages (with the tap cue's room where the step is tapped), its stuck words too. Jigo's guide keeps his box. */
        [Test]
        public void EveryLessonStepHasItsOneLine()
        {
            var json = Resources.Load<TextAsset>("tutorial").text;
            var steps = new List<(string key, string tur)>();
            foreach (Match mt in Regex.Matches(json, "\\{[^{}]*\"metinAnahtari\"\\s*:\\s*\"([^\"]+)\"[^{}]*\\}"))
            {
                var tur = Regex.Match(mt.Value, "\"tur\"\\s*:\\s*\"([^\"]+)\"");
                steps.Add((mt.Groups[1].Value, tur.Success ? tur.Groups[1].Value : ""));
            }
            Assert.Greater(steps.Count, 30, "the lessons' steps");
            bool was = Lang.Tr, art = Art.On;
            var bad = new List<string>();
            int checkedLines = 0;
            try
            {
                Art.On = true;
                foreach (bool tr in new[] { true, false })
                {
                    Lang.Tr = tr;
                    foreach (var (key, tur) in steps)
                    {
                        if (key == "drag" || key == "error_drag") continue;   // Jigo's
                        if (!string.IsNullOrEmpty(Texts.TutorialCopy(key + "_short"))) continue;   // PM_138's (Pm138Tests)
                        string full = Texts.TutorialCopy(key).Replace("{0}", "3").Replace("{dir}", Texts.Toward131(Dir.U));
                        string line = GameRoot.Line139(key, full);
                        bool cue = tur == "goster" || tur == "kural";
                        string stuck = Texts.TutorialCopy(key + "_stuck");
                        LessonBox127.MeasureBoth(new Vector2(390, 664), line, stuck, out float pt, out bool fits, false, cue ? LessonBox127.LineCue138 : 0, true, true);
                        checkedLines++;
                        if (!fits || line.Contains("\n")) bad.Add($"{key} ({(tr ? "tr" : "en")}): \"{line}\"");
                        Assert.AreEqual(LessonBox127.MinPt, pt, key);
                    }
                }
            }
            finally { Lang.Tr = was; Art.On = art; }
            Debug.Log($"[pm139] ders satırı: {checkedLines} satır, sığmayan {bad.Count}" + (bad.Count > 0 ? ": " + string.Join("; ", bad) : ""));
            Assert.IsEmpty(bad, "one line on 390 x 664");
        }

        [Test]
        public void OnlyAShortScreenTakesTheNewLines()
        {
            Assert.IsTrue(TutorialSpotlight.ShortScreen139(new Vector2(390, 664)), "Safari with its bars");
            Assert.IsTrue(TutorialSpotlight.ShortScreen139(new Vector2(375, 667)), "an iPhone SE");
            Assert.IsFalse(TutorialSpotlight.ShortScreen139(new Vector2(390, 844)), "844 aynen");
            Assert.IsFalse(TutorialSpotlight.ShortScreen139(new Vector2(375, 812)));
            Assert.IsFalse(TutorialSpotlight.ShortScreen139(new Vector2(430, 932)));
        }

        /* 664, 6 and 13: the strip over the board 26.5 pt, the line 27: a strip at most 2 pt short takes it at its height. */
        [Test]
        public void ALineTakesAStripAFewPointsShort()
        {
            Assert.AreEqual(26.5f, LessonBox127.LineFor139(26.5f), 1e-4f);
            Assert.AreEqual(25f, LessonBox127.LineFor139(25.2f), 1e-4f);
            Assert.AreEqual(LessonBox127.LineH138, LessonBox127.LineFor139(29.2f), 1e-4f, "room enough: as before");
            Assert.AreEqual(LessonBox127.LineH138, LessonBox127.LineFor139(27f), 1e-4f);
            Assert.AreEqual(LessonBox127.LineH138, LessonBox127.LineFor139(6.5f), 1e-4f, "no room (21): as before");
            foreach (var k in new[] { "bomb_try_tiny", "bomb_go_tiny" })
            {
                Assert.IsFalse(string.IsNullOrEmpty(Texts.TutorialCopy(k)), k);
                Assert.IsFalse(Texts.TutorialCopy(k).Contains('\n'), k);
            }
        }

        [Test]
        public void TheLineIsTheStepsOwnWhenItHasNone()
        {
            bool was = Lang.Tr;
            try
            {
                Lang.Tr = true;
                Assert.AreEqual("Bir bölge sıkışınca **değneği** kullan.", GameRoot.Line139("lesson_wand_when", Texts.TutorialCopy("lesson_wand_when")));
                Assert.AreEqual("Önce **bunun** yolunu aç.", GameRoot.Line139("chain_open", Texts.TutorialCopy("chain_open")));
                Assert.AreEqual("Yolu açık! **BOMBAYI** çıkar!", GameRoot.Line139("bomb_go", Texts.TutorialCopy("bomb_go")));
            }
            finally { Lang.Tr = was; }
        }
    }
}
