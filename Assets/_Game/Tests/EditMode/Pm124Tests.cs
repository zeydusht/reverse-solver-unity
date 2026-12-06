using System.Collections.Generic;
using System.IO;
using NUnit.Framework;
using ReverseSolver.Presentation;

namespace ReverseSolver.Core.Tests
{
    /* PM_124: iPhone QA round 1 (TestFlight 1.0.0 (10)). */
    public class Pm124Tests
    {
        /* Item 8: the store app starts clean once (TestFlight 0.x saves showed as wins in sl100), then keeps its save. */
        [Test]
        public void TheStoreAppStartsCleanOnce()
        {
            var store = new Dictionary<string, string> { ["rs_best"] = "{\"S08\":3}", ["rs_lang"] = "tr", ["rs_player"] = "Zeyd" };
            int wipes = 0, saves = 0;
            bool Run() => StoreSave.Begin(k => store.TryGetValue(k, out var v) ? v : null, () => { store.Clear(); wipes++; },
                                          (k, v) => store[k] = v, () => saves++);
            Assert.IsTrue(Run(), "the first start wipes");
            Assert.AreEqual(1, wipes);
            Assert.IsFalse(store.ContainsKey("rs_best"), "the old wins are gone");
            Assert.AreEqual(StoreSave.Version, store[StoreSave.Key]);
            store["rs_best"] = "{\"S41\":3}";
            Assert.IsFalse(Run(), "a later start keeps the save");
            Assert.AreEqual(1, wipes);
            Assert.AreEqual("{\"S41\":3}", store["rs_best"]);
            StringAssert.Contains("StoreSave.Begin(", File.ReadAllText("Assets/_Game/Platform/Native/NativeHost.cs"));
        }

        /* Item 8's cause: 30 of sl100's ids are the old 40-level set's. */
        [Test]
        public void ThirtySl100IdsAreTheOldSetsIds()
        {
            var sl = LevelParser.Parse(File.ReadAllText("Assets/_Game/Levels/sl100.json"));
            var old = new HashSet<string>();
            foreach (var l in LevelParser.Parse(File.ReadAllText("Assets/_Game/Levels/redesign.json")).Levels) old.Add(l.Id);
            int shared = 0;
            foreach (var l in sl.Levels) if (old.Contains(l.Id)) shared++;
            Assert.AreEqual(24, shared);   // PM_126 §6: the chain and wall lessons new; PM_130 §5: the lock, bomb, hammer, clock and wand lessons too
        }

        /* Item 7: the phone's language (Turkish: TR, any other: EN) until the player picks one. */
        [Test]
        public void TheFirstLanguageIsThePhones()
        {
            Assert.AreEqual("tr", LangDefault.ForDevice(UnityEngine.SystemLanguage.Turkish));
            Assert.AreEqual("en", LangDefault.ForDevice(UnityEngine.SystemLanguage.English));
            Assert.AreEqual("en", LangDefault.ForDevice(UnityEngine.SystemLanguage.German));
            StringAssert.Contains("if (!PlayerPrefs.HasKey(\"rs_lang\"))", File.ReadAllText("Assets/_Game/Platform/Native/NativeHost.cs"));
        }

        /* Items 2 and 3: the Jiggle's mass on the ring's centre, the gold ring's hole round the disc, the tick on the band. */
        [Test]
        public void TheAvatarSitsInTheMiddleOfItsRing()
        {
            Assert.AreEqual(.5f - .458f, Art.AvatarMassNudge.x, .002f);
            Assert.AreEqual(-(.56f - .5f), Art.AvatarMassNudge.y, .002f);
            Assert.AreEqual(.5f - .471f, Art.RoundAvatarMassNudge.x, .002f);
            Assert.AreEqual(-(.537f - .5f), Art.RoundAvatarMassNudge.y, .002f);
            string j = File.ReadAllText("Assets/_Game/Presentation/Ui/JigglesScreen.cs");
            // PM_126 §1: the ring, the disc and the Jiggle by one rule (AvatarBadge: the ring's opening centred on c)
            StringAssert.Contains("AvatarBadge.Full(root, index, c, size, order)", j);
            StringAssert.Contains("c + Vector2.one * (size * .45f)", j);
        }

        /* Item 1: the Home page's room (its planes reach far past the page) sits under every page's own scene. */
        [Test]
        public void TheMenuRoomIsUnderTheOtherPagesScenes()
        {
            const int hud = 3000;
            int room = hud - 2 - Screens.Menu.RoomBelowPages, pageScene = hud - 10;
            Assert.Less(room, pageScene);
            StringAssert.Contains("group.sortingOrder = _bg.sortingOrder - RoomBelowPages;", File.ReadAllText("Assets/_Game/Presentation/Ui/Screens.cs"));
        }

        /* Item 4: the lessons dark, level 1's glove and arrow, a ring round the asked-for button, a shake on a wrong tap. */
        [Test]
        public void LessonsSpeakLevelOnesLanguage()
        {
            Assert.IsTrue(TutorialSpotlight.Darken);
            Assert.IsTrue(TutorialSpotlight.Glove);
            // PM_127 replaced the ring and the board arrow (Pm127Tests): the slot's own hole, the arrow only off the board
            string s = File.ReadAllText("Assets/_Game/Presentation/Board/TutorialSpotlight.cs");
            StringAssert.Contains("GuideArrow85.Show(v.transform, start, end", s);
            StringAssert.Contains("public void Restart() { if (_hand != null) _hand.Restart(); _phase = 0; Animate131(0); _nudge = 0; Haptics.Button(); }", s);
        }

        /* Item 6: the corridor's dive takes the menu's U. */
        [Test]
        public void TheCorridorsDiveIsTheMenus()
        {
            Assert.IsTrue(Dive75.CorridorU124);
            string d = File.ReadAllText("Assets/_Game/Presentation/Ui/Dive75.cs");
            StringAssert.Contains("bool corridorU = CorridorU124 && _new91 && !Legacy && _s.Diorama == null && U > 0;", d);
            StringAssert.Contains("if (corridorU) { _p.Hold = MenuHold112;", d);
            StringAssert.Contains("Plan92(FaceQuad92, _p.Approach, false);\n                PlanU113();", d.Replace("\r\n", "\n"));
        }
    }
}
