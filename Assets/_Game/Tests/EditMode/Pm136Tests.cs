using System.Collections.Generic;
using NUnit.Framework;
using ReverseSolver.Presentation;

namespace ReverseSolver.Core.Tests
{
    /* PM_136 §1: the transition meter (its window, its counts, the WebGL frame-clock fold). */
    public sealed class Pm136Tests
    {
        static TransitionMeter136.Result Run(string flow, IEnumerable<float> frames, float doneAfter = 0)
        {
            var m = new TransitionMeter136();
            TransitionMeter136.Result got = null;
            m.Finished = r => got = r;
            float now = 10;
            m.Begin(flow, now);
            m.DoneAt(now + doneAfter);
            foreach (var ms in frames) { now += ms / 1000f; m.Tick(ms, now); }
            m.Finish(now);
            return got;
        }

        [Test]
        public void SlowFramesAreCounted()
        {
            var frames = new List<float>();
            for (int i = 0; i < 30; i++) frames.Add(16.7f);
            frames.Add(45); frames.Add(25); frames.Add(16.7f);
            var r = Run("a_menu_bolum", frames, 5);
            Assert.AreEqual("a_menu_bolum", r.Flow);
            Assert.AreEqual(2, r.Over20, "45 and 25 ms");
            Assert.AreEqual(1, r.Over33, "45 ms");
            Assert.AreEqual(45, r.MaxMs, .01);
        }

        [Test]
        public void LateThenEarlyCallbackIsTwoFramesOnTime()
        {
            var ms = new List<float> { 16.7f, 30f, 3.4f, 16.7f, 33.4f, 16.7f };
            TransitionMeter136.Fold(ms);
            Assert.AreEqual(16.7f, ms[1], .01, "30 + 3.4: two frames on time");
            Assert.AreEqual(16.7f, ms[2], .01);
            Assert.AreEqual(33.4f, ms[4], .01, "a real slow frame (no short one after it) stays");
        }

        [Test]
        public void WindowEndsOneSecondAfterDone()
        {
            var m = new TransitionMeter136();
            TransitionMeter136.Result got = null;
            m.Finished = r => got = r;
            m.Begin("g_sekme", 0);
            m.DoneAt(.5f);
            m.DoneAt(.2f);   // an earlier end does not pull the window in
            float t = 0;
            while (got == null && t < 5) { t += 1 / 60f; m.Tick(16.7f, t); }
            Assert.IsNotNull(got);
            Assert.AreEqual(1.5f, got.Seconds, .05f, "done at .5 s, then 1 s");
        }

        [Test]
        public void NewTapFinishesTheOpenTransition()
        {
            var m = new TransitionMeter136();
            var got = new List<string>();
            m.Finished = r => got.Add(r.Flow);
            m.Begin("g_pencere", 0);
            m.Tick(16.7f, .02f);
            m.Begin("g_pencere_kapat", .1f);
            CollectionAssert.AreEqual(new[] { "g_pencere" }, got);
            Assert.AreEqual("g_pencere_kapat", m.Flow);
        }

        [Test]
        public void SaveWaitsForTheTransitionHiddenWritesAtOnce()
        {
            PlayerPrefsStore.Flush();
            int w0 = PlayerPrefsStore.Written;
            var s = new PlayerPrefsStore();
            s.Set("rs_t136", "a"); s.Save(); s.Save();
            Assert.IsTrue(PlayerPrefsStore.Pending);
            Assert.AreEqual("a", s.Get("rs_t136"), "the value reads at once");
            PlayerPrefsStore.EndOfFrame(true, 0); PlayerPrefsStore.EndOfFrame(true, 1);
            Assert.AreEqual(w0, PlayerPrefsStore.Written, "a transition on screen: the write waits");
            PlayerPrefsStore.EndOfFrame(false, 1.1f);
            Assert.AreEqual(w0 + 1, PlayerPrefsStore.Written, "two saves, one write, after the transition");
            Assert.IsFalse(PlayerPrefsStore.Pending);
            s.Save(); PlayerPrefsStore.EndOfFrame(true, 10); PlayerPrefsStore.EndOfFrame(true, 10 + PlayerPrefsStore.MaxWait + .1f);
            Assert.AreEqual(w0 + 2, PlayerPrefsStore.Written, "never more than MaxWait");
            s.Save(); PlayerPrefsStore.Flush();
            Assert.AreEqual(w0 + 3, PlayerPrefsStore.Written, "hidden / quit: at once");
            UnityEngine.PlayerPrefs.DeleteKey("rs_t136");
        }

        [Test]
        public void PerfRowCarriesTheFlowAndCounts()
        {
            var r = Run("c_cik_menu", new float[] { 16.7f, 40f, 16.7f }, 0);
            string json = r.Json();
            StringAssert.Contains("\"flow\":\"c_cik_menu\"", json);
            StringAssert.Contains("\"max_ms\":40", json);
            StringAssert.Contains("\"over20\":1", json);
            StringAssert.Contains("\"over33\":1", json);
        }

        /* §4.1: live/ still serves 1.0.0 (12); the next app reads its own levels (paintings and settings from live/). */
        [Test]
        public void TheAppBuildReadsItsOwnLevels()
        {
            Assert.IsTrue(ReverseSolver.EditorTools.IosBuild.OwnLevels136);
            Assert.AreEqual("15", ReverseSolver.EditorTools.IosBuild.BuildNumber);   // PM_140: TestFlight 15
            StringAssert.Contains("else if (Live.Active && !AdKeys.OwnLevels) json = Live.Content?.LevelsJson;",
                System.IO.File.ReadAllText("Assets/_Game/Presentation/GameRoot.Live81.cs"));
            Assert.IsFalse(AdKeys.OwnLevels, "no Resources/ads.json outside the iOS build: the web reads its own copy anyway");
        }
    }
}
