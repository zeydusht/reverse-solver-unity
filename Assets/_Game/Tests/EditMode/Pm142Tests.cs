using NUnit.Framework;
using ReverseSolver.Presentation;

namespace ReverseSolver.Core.Tests
{
    /* PM_142: oyna/, the iOS store app on the web (Platform.WebHost, WebStore142): cohort sl1w plays the app's game
       and sends its rows, kept apart from the app's sl1 in the data; app_version says which build. */
    public class Pm142Tests
    {
        [Test]
        public void TheWebAppCohortPlaysTheAppsGame()
        {
            Assert.IsTrue(TelemetryMeta.SoftLaunch("sl1"));
            Assert.IsTrue(TelemetryMeta.SoftLaunch("sl1w"));
            Assert.IsFalse(TelemetryMeta.SoftLaunch(null));
            Assert.IsFalse(TelemetryMeta.SoftLaunch("sl100"));
            Assert.IsFalse(TelemetryMeta.SoftLaunch("p23"));
            Assert.IsTrue(TelemetryMeta.P21Line("sl1w"), "the lessons, the hints and the continue screens of the app");
            Assert.IsTrue(TelemetryMeta.P21Line("sl1"));
            Assert.AreEqual("sl1w", TelemetryMeta.CleanCohort("sl1w"), "kept on the device like any cohort");
            Assert.IsTrue(P21Onboarding.UseLessons("sl1w", true, false, true, null));
            Assert.IsFalse(LaunchPlan.TestMode("sl1w", null), "no test play without the flag (oyna/ reads no flags anyway)");
        }

        [Test]
        public void TheWebAppRowsSayWhichBuild()
        {
            Assert.AreEqual("web-oyna-p142", BuildStamp.OynaVersion("p142"));
            Assert.AreEqual("web p142", BuildStamp.OynaLabel("p142"));
            Assert.AreEqual("web-oyna-" + BuildStamp.Value, BuildStamp.OynaVersion(""), "no surum: the stamp");
            Assert.AreEqual("web-oyna-p142x", BuildStamp.OynaVersion("p142<x>"), "only safe letters");
            Assert.AreEqual(24, BuildStamp.OynaVersion(new string('a', 40)).Length - "web-oyna-".Length);
            // the folder rule of the other web builds is unchanged
            Assert.AreEqual("web-p140", BuildStamp.AppVersion139(false, "1.0.0", null, "https://x.github.io/reverse-solver-unity/p140/?lang=tr"));
        }

        /* PM_142 §0 (Zeyd's dark band over Jiggles): the menu screens' top slice is a crop of the scene picture
           (856 x 1844). The old sum ran past the picture's top edge at some screen heights (664: Achievements'
           top + 120; Zeyd's 676: Jiggles' top + 116), Sprite.Create refused and the slice stayed dark. */
        [Test]
        public void TheMenuSlicesStayInsideTheScenePicture()
        {
            var pic = new UnityEngine.Rect(0, 0, 856, 1844);
            int oldOver = 0;
            for (int h10 = 5000; h10 <= 10000; h10 += 5)
            {
                float screenH = h10 / 10f;
                for (int top = 0; top <= 60; top += 2)
                    foreach (int add in new[] { 90, 116, 120 })
                    {
                        float to = top + add;
                        var c = MenuUi.SliceCrop(pic, 0, to, screenH);
                        Assert.GreaterOrEqual(c.y, 0f);
                        Assert.LessOrEqual(c.yMax, 1844f, $"top slice at {screenH} pt, band 0..{to}");
                        Assert.AreEqual(1844f, c.yMax, "the band starts at the picture's top edge");
                        Assert.AreEqual(1844f * to / screenH, c.height, 1f);
                        var b = MenuUi.SliceCrop(pic, screenH - 60, screenH, screenH);   // the bottom slice
                        Assert.AreEqual(0f, b.y); Assert.LessOrEqual(b.yMax, 1844f);
                        float y = pic.y + pic.height * (1 - to / screenH), hh = pic.height * (to - 0) / screenH;
                        if (y + hh > pic.height) oldOver++;
                    }
            }
            Assert.Greater(oldOver, 0, "the old sum did run past the edge (the bug this guards)");
            var whole = MenuUi.SliceCrop(pic, 0, 844, 844);
            Assert.AreEqual(pic, whole, "the full scene is the whole picture");
        }
    }
}
