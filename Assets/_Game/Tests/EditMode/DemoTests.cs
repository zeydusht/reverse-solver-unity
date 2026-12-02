using System;
using System.Collections.Generic;
using System.IO;
using NUnit.Framework;
using ReverseSolver.Presentation;
using UnityEngine;

namespace ReverseSolver.Core.Tests
{
    /* GOREV_DEMO (docs/GOREV_DEMO.md): ?demo=1, the CV demo. The store game's first three levels, cohort demo, a fresh
       save in memory, no test play, no ads, no story film, no continue offer, the closing card's LinkedIn address. */
    public class DemoTests
    {
        sealed class PageHost : IHost
        {
            public readonly Dictionary<string, string> Link = new Dictionary<string, string>();
            public readonly MemoryStore Device = new MemoryStore();
            public string Query(string name) => Link.TryGetValue(name, out var v) ? v : null;
            public float PixelRatio => 1;
            public Vector4 SafeInsets => Vector4.zero;
            public void ReportBoot(string message) { }
            public IKeyValueStore Store => Device;
            public ITelemetryTransport Transport => null;
            public string SupabaseUrl => "https://example.supabase.co/rest/v1";
            public string AnonKey => "anon";
            public bool SendEnabled => true;
            public void AskName(Action<string> done) => done("asked");
            public void PlayIntro(string parts, string wake, string skip, string ending, bool sound, Action<string> events) => events("done");
            public event Action<bool> VisibilityChanged { add { } remove { } }
        }

        static PageHost Page(params string[] pairs)
        {
            var p = new PageHost();
            for (int i = 0; i + 1 < pairs.Length; i += 2) p.Link[pairs[i]] = pairs[i + 1];
            return p;
        }

        [Test]
        public void OnlyDemo1OpensTheDemo()
        {
            Assert.IsTrue(DemoHost.Requested(Page("demo", "1")));
            Assert.IsFalse(DemoHost.Requested(Page()));
            Assert.IsFalse(DemoHost.Requested(Page("demo", "0")));
            Assert.IsFalse(DemoHost.Requested(Page("demo", "yes")));
            Assert.IsFalse(DemoHost.Requested(new DemoHost(Page("demo", "1"))), "never wrapped twice");
        }

        [Test]
        public void TheDemoIsCohortDemoAndNeverTestPlay()
        {
            var demo = new DemoHost(Page("demo", "1", "c", "ic", "test", "1", "reklam", "sahte", "kaynak", "live", "set", "gen1",
                "lv", "40", "unlock", "1", "coin", "9999", "devam", "1", "bitis", "1"));
            Assert.AreEqual("demo", demo.Query("c"));
            Assert.AreEqual(DemoPlan.Cohort, TelemetryMeta.CleanCohort(demo.Query("c")));
            Assert.IsFalse(LaunchPlan.TestMode(demo.Query("c"), demo.Query("test")), "test=1 does not make it test play");
            foreach (var off in new[] { "test", "reklam", "kaynak", "set", "lv", "unlock", "coin", "devam", "bitis" })
                Assert.IsNull(demo.Query(off), off);
            Assert.AreEqual("0", demo.Query("intro"), "no story film: the menu first");
            Assert.AreEqual("1", demo.Query("demo"));
        }

        [Test]
        public void EnglishUnlessTheLinkSaysTurkish()
        {
            Assert.AreEqual("en", new DemoHost(Page("demo", "1")).Query("lang"));
            Assert.AreEqual("en", new DemoHost(Page("demo", "1", "lang", "de")).Query("lang"));
            Assert.AreEqual("tr", new DemoHost(Page("demo", "1", "lang", "tr")).Query("lang"));
        }

        [Test]
        public void OtherSwitchesPassThrough()
        {
            var demo = new DemoHost(Page("demo", "1", "debug", "1", "linkedin", "https://www.linkedin.com/in/x"));
            Assert.AreEqual("1", demo.Query("debug"));
            Assert.AreEqual("https://www.linkedin.com/in/x", demo.Query("linkedin"));
        }

        [Test]
        public void TheDemoPlaysTheStoreGame()
        {
            Assert.IsTrue(TelemetryMeta.P21Line(DemoPlan.Cohort));
            Assert.IsTrue(P21Onboarding.UseLessons(DemoPlan.Cohort, true, false, true, null), "level 1's guided lesson");
        }

        [Test]
        public void TheSaveIsFreshAndStaysOffTheDevice()
        {
            var page = Page("demo", "1");
            page.Device.Set("rs_cohort", "qa");
            page.Device.Set(SaveData.Key("coins"), "5000");
            var demo = new DemoHost(page);
            Assert.IsNull(demo.Store.Get("rs_cohort"), "the store game's save is not read");
            Assert.IsNull(demo.Store.Get(SaveData.Key("coins")));
            demo.Store.Set("rs_cohort", "demo");
            demo.Store.Set(SaveData.Key("best"), "{}");
            demo.Store.Save();
            Assert.AreEqual("demo", demo.Store.Get("rs_cohort"));
            Assert.AreEqual("qa", page.Device.Get("rs_cohort"), "the device keeps its own cohort");
            Assert.IsNull(page.Device.Get(SaveData.Key("best")));
            Assert.IsNull(new DemoHost(page).Store.Get("rs_cohort"), "the next visit starts fresh");
        }

        [Test]
        public void TheInstallIdStaysBetweenVisits()
        {
            var page = Page("demo", "1");
            var first = new SaveData(new DemoHost(page).Store, () => "id-1");
            var second = new SaveData(new DemoHost(page).Store, () => "id-2");
            Assert.AreEqual("id-1", first.Install);
            Assert.AreEqual("id-1", second.Install, "one device, one install id");
            Assert.AreEqual("id-1", page.Device.Get(DemoPlan.StorePrefix + SaveData.Key("install")));
            Assert.IsNull(page.Device.Get(SaveData.Key("install")), "not the store game's own install id");
        }

        [Test]
        public void NoNameIsAsked()
        {
            string name = null;
            new DemoHost(Page("demo", "1")).AskName(n => name = n);
            Assert.AreEqual("DEMO", name);
        }

        [Test]
        public void OnlyTheFirstThreeLevels()
        {
            var store = LevelParser.Parse(File.ReadAllText("Assets/Resources/Live/levels.json"));
            Assert.Greater(store.Levels.Count, 3);
            var demo = DemoPlan.Trim(store);
            Assert.AreEqual(3, demo.Levels.Count);
            for (int i = 0; i < 3; i++) Assert.AreSame(store.Levels[i], demo.Levels[i]);
            Assert.Greater(demo.Levels[0].Tutorial, 0, "level 1 is the guided one");
            Assert.AreSame(demo, DemoPlan.Trim(demo), "a short set stays as it is");
            Assert.IsNull(DemoPlan.Trim(null));
        }

        [Test]
        public void TheFirstThreeLevelsAreSolvable()
        {
            var demo = DemoPlan.Trim(LevelParser.Parse(File.ReadAllText("Assets/Resources/Live/levels.json")));
            foreach (var l in demo.Levels) Assert.IsTrue(GreedySolver.Solve(l).Solved, l.Id);
        }

        [Test]
        public void LinkedInOnlyToLinkedIn()
        {
            Assert.AreEqual("https://www.linkedin.com/in/someone/", DemoPlan.LinkedIn("https://www.linkedin.com/in/someone/"));
            Assert.AreEqual("https://linkedin.com/in/someone", DemoPlan.LinkedIn("https://linkedin.com/in/someone"));
            foreach (var bad in new[] { null, "", "http://www.linkedin.com/in/x", "https://www.linkedin.com.evil.io/x",
                         "https://evil.io/?https://www.linkedin.com/", "javascript:alert(1)", "https://www.linkedin.com/in/a b",
                         "https://www.linkedin.com/in/\"x" })
                Assert.AreEqual(DemoPlan.DefaultLinkedIn, DemoPlan.LinkedIn(bad), bad ?? "null");
        }

        [Test]
        public void ThePageSkipsTheFilmAndOpensLinkedInOnRelease()
        {
            StringAssert.Contains("GOREV_DEMO", File.ReadAllText("Assets/WebGLTemplates/ReverseSolver/TemplateData/pm88-film.js"));
            string jslib = File.ReadAllText("Assets/_Game/Platform/Web/DemoLink.jslib");
            StringAssert.Contains("RsDemoOpenOnRelease", jslib);
            StringAssert.Contains("pointerup", jslib);
            StringAssert.Contains("RsDemoOpenOnRelease", File.ReadAllText("Assets/_Game/Presentation/GameRoot.Demo.cs"));
        }
    }
}
