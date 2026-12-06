using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using ReverseSolver.Core;
using ReverseSolver.Presentation;
using UnityEngine;

namespace ReverseSolver.Core.Tests
{
    /* PM_131: the lessons in Toon Blast's clarity, the team's blind spots closed (fonts, boxes, layout), the small
       "Are you sure?" and the menu's bar. */
    public sealed class Pm131Tests
    {
        static LevelSet Sl100 => LevelParser.Parse(File.ReadAllText("Assets/_Game/Levels/sl100.json"));
        const string Sample = "ÇçĞğİıÖöŞşÜü Ücretsiz Değnek Çıkamadı İkisi";

        /* Every line a lesson shows, in one language (the steps, their "stuck" lines, the practice's tasks, level 1's
           guide, the small question, the wand's before/after). */
        static List<(string text, bool jigo)> LessonLines()
        {
            var list = new List<(string, bool)>();
            var script = TutorialScript.Load();
            foreach (var s in script.steps)
            {
                if (string.IsNullOrEmpty(s.metinAnahtari)) continue;
                foreach (var key in new[] { s.metinAnahtari, s.metinAnahtari + "_stuck" })
                {
                    string t = Texts.TutorialCopy(key);
                    if (string.IsNullOrEmpty(t)) continue;
                    t = t.Replace("{0}", "5").Replace("{dir}", Texts.Toward131(Dir.R));
                    list.Add((t, false));
                }
            }
            foreach (var key in new[] { "practice_lock", "practice_bomb", "practice_chain", "practice_wall", "lesson_wand_what_flat" })
                list.Add((Texts.TutorialCopy(key).Replace("{0}", "5"), false));
            list.Add((GameRoot.GuideLine131(true, false, 0), true));
            list.Add((GameRoot.GuideLine131(false, true, 1), false));
            for (int a = 0; a < 3; a++) list.Add((GameRoot.GuideLine131(false, false, a), false));
            return list;
        }

        static void InBoth(System.Action body)
        {
            bool was = Lang.Tr, art = Art.On;
            try
            {
                Art.On = true;
                foreach (bool tr in new[] { true, false }) { Lang.Tr = tr; body(); }
            }
            finally { Lang.Tr = was; Art.On = art; }
        }

        static string Letters(string text)
        {
            var sb = new System.Text.StringBuilder();
            bool tag = false;
            foreach (char ch in Lesson127.Mark(text))
            {
                if (ch == '<') { tag = true; continue; }
                if (tag) { if (ch == '>') tag = false; continue; }
                if (char.IsWhiteSpace(ch) || ch == '*') continue;
                sb.Append(ch);
            }
            return sb.ToString();
        }

        /* §3: one font for every letter, no fallback (a missing letter is KRİTİK). */
        [Test]
        public void OneFontHasEveryLetter()
        {
            Assert.IsTrue(TextView.SameBodyFont131, "Resources/Fonts/Baloo, the body text too");
            Assert.IsTrue(TextView.Covers131(Letters(Sample), out string missing), "Baloo lacks: " + missing);
            InBoth(() =>
            {
                var extra = new[] { "Emin misin?", "Are you sure?", "Bölüm baştan başlar.", "The level will restart.", "Hayır", "Evet", "Önce", "Sonra", "Ücretsiz", "Harika!" };
                foreach (var (text, _) in LessonLines().Concat(extra.Select(e => (e, false))))
                {
                    Assert.IsTrue(TextView.Covers131(Letters(text), out string miss), $"\"{text}\" lacks " + miss);
                }
            });
        }

        /* §2: a box is at most two lines at 17 pt or more, on a 375 pt phone too. */
        [Test]
        public void EveryBoxIsTwoLinesAt17()
        {
            var bad = new List<string>();
            InBoth(() =>
            {
                foreach (var screen in new[] { new Vector2(390, 844), new Vector2(375, 667) })
                    foreach (var (text, jigo) in LessonLines())
                    {
                        var (pt, lines, fits) = LessonBox127.Check131(screen, text, jigo);
                        if (lines > 2 || pt < LessonBox127.MinPt || !fits) bad.Add($"{screen.x}: \"{text}\" {lines} lines, {pt} pt, fits {fits}");
                    }
            });
            Assert.IsEmpty(bad, string.Join(" | ", bad.Distinct()));
        }

        /* §2: no place word on its own ("sağdaki", "soldaki", "alttaki", "diğerini"): the hand, the strip and the light show which. */
        [Test]
        public void NoPlaceWords()
        {
            bool was = Lang.Tr;
            try
            {
                Lang.Tr = true;
                foreach (var (text, _) in LessonLines())
                {
                    string low = text.ToLowerInvariant();
                    foreach (var w in new[] { "sağdaki", "soldaki", "alttaki", "üstteki", "diğerini", "öbürünü" })
                        Assert.That(low, Does.Not.Contain(w), $"\"{text}\"");
                }
            }
            finally { Lang.Tr = was; }
        }

        /* §4.3: K1 = 3, every removal of the show guided (the third too), the dark never light. */
        [Test]
        public void TheLockShowIsGuided()
        {
            var level = Sl100.Levels.First(l => l.Lesson == "lock");
            Assert.That(level.Nails.Values.Min(), Is.EqualTo(3), "K1 = 3");
            var steps = TutorialScript.Load().ForSlot(3, true);
            Assert.That(steps.Count(s => s.tur == "surukle" && s.secim == "serbest"), Is.EqualTo(3), "three guided removals");
            Assert.That(steps.Count(s => s.tur == "serbest"), Is.Zero, "no unguided move in the show");
            Assert.That(steps.Count(s => s.hafif), Is.Zero, "the dark never lifts in the show");
        }

        /* §4.5: the bomb lesson's board has at most 16 pieces (a new id). */
        [Test]
        public void TheBombBoardIsSmall()
        {
            var level = Sl100.Levels.First(l => l.Lesson == "bomb");
            Assert.That(level.Pieces.Count, Is.LessThanOrEqualTo(16));
            Assert.AreEqual("L131B", level.Id);
            Assert.AreEqual(2, level.Bombs.Count);
            string embedded = File.ReadAllText("Assets/Resources/Live/levels.json");
            StringAssert.Contains("\"L131B\"", embedded, "the app's own copy has it too");
        }

        /* §4.4 (tur 1): the chain board is 4 x 4 and its chains two cells long, so the scene sits over it, the box
           under it, and the chain's links are kept clear like its rings. */
        [Test]
        public void TheChainBoardIsShort()
        {
            var level = Sl100.Levels.First(l => l.Lesson == "chain");
            Assert.AreEqual("L131Z", level.Id);
            Assert.AreEqual(4, level.Height);
            foreach (var p in level.Pieces.Where(p => p.Length > 1))
                Assert.That(System.Math.Abs(p[0].X - p[1].X) + System.Math.Abs(p[0].Y - p[1].Y), Is.LessThanOrEqualTo(2));
            StringAssert.Contains("\"L131Z\"", File.ReadAllText("Assets/Resources/Live/levels.json"));
            var needs = GameRoot.LessonNeeds131(level, false);
            Assert.GreaterOrEqual(needs.bottom, 120 + Layout131.Gap + Layout131.BarGap, "two lines and the tap cue under the board");
            StringAssert.Contains("the links between the two cells too", File.ReadAllText("Assets/_Game/Presentation/GameRoot.Lesson127.cs"));
        }

        /* §4.6 (tur 1, the wall): a push down onto a wall just over the bar: the glove keeps out of the bar and off
           the wall (it comes from above). */
        [Test]
        public void TheWallHandKeepsOutOfTheBar()
        {
            var screen = new Vector2(390, 844);
            var bands = new Bands131 { Screen = screen, Safe = new Vector4(0, 47, 0, 34), HudBottom = 165, BarTop = 770, Frame = new Rect(22, 300, 346, 425) };
            var plan = new TutorialSpotlight.Plan { HandOn = true, HandDir = Dir.D, HandCell = new Vector2(312, 670), Bands = bands };
            plan.Forbid = Rect.MinMaxRect(0, bands.BarTop, screen.x, screen.y);
            plan.Avoid.Add(Rect.MinMaxRect(195, 711, 351, 729));   // the wall under the piece
            var tip = TutorialSpotlight.ChooseTip(screen, plan, 78, 62, out var travel, out bool mirror, out bool flip);
            foreach (var r in Hand127.Covered(tip, travel, 62, mirror, flip))
            {
                Assert.That(r.yMax, Is.LessThanOrEqualTo(bands.BarTop), "out of the bar");
                Assert.IsFalse(r.Overlaps(plan.Avoid[0]), "off the wall");
            }
            Assert.That(travel.y, Is.GreaterThan(0), "it still pushes down");
        }

        /* Tur 2 (lock, "Bunu çıkarınca…"): the glove pushes its piece right over the lit lock piece; its cuff keeps off it. */
        [Test]
        public void TheLockHandKeepsOffTheLitLock()
        {
            var screen = new Vector2(390, 844);
            var bands = new Bands131 { Screen = screen, Safe = new Vector4(0, 47, 0, 34), HudBottom = 165, BarTop = 770, Frame = new Rect(22, 345, 346, 345) };
            var plan = new TutorialSpotlight.Plan { HandOn = true, HandDir = Dir.R, HandCell = new Vector2(232, 397), HandPiece = 1, Bands = bands };
            plan.Forbid = Rect.MinMaxRect(0, bands.BarTop, screen.x, screen.y);
            var lockLit = Rect.MinMaxRect(269, 432, 353, 516);
            plan.Protect.Add(new Layout131.Item("lit1", Rect.MinMaxRect(191, 356, 275, 440)));   // its own piece: allowed
            plan.Protect.Add(new Layout131.Item("lit7", lockLit));
            var tip = TutorialSpotlight.ChooseTip(screen, plan, 78, 62, out var travel, out bool mirror, out bool flip);
            foreach (var r in Hand127.Covered(tip, travel, 62, mirror, flip)) Assert.IsFalse(r.Overlaps(lockLit), "off the lock's piece");
            Assert.That(travel.x, Is.GreaterThan(0), "it still pushes right");
        }

        /* Tur 2 (chain, wand): the hand or a button under the board takes band 3's top; the box goes lower in band 3,
           not onto the board. */
        [Test]
        public void TheBoxUsesAllOfBand3()
        {
            var screen = new Vector2(390, 844);
            var bands = new Bands131 { Screen = screen, Safe = new Vector4(0, 47, 0, 34), HudBottom = 165, BarTop = 770 };
            bands.Frame = new Rect(50, 330, 290, 292);
            bands.Band1 = Rect.MinMaxRect(Layout131.Edge, bands.HudBottom + Layout131.Gap, screen.x - Layout131.Edge, bands.Frame.yMin - Layout131.Gap);
            bands.Band3 = Rect.MinMaxRect(Layout131.Edge, bands.Frame.yMax + Layout131.Gap, screen.x - Layout131.Edge, bands.BarTop - Layout131.BarGap);
            var hand = new Rect(180, bands.Band3.yMin, 50, 60);   // the glove under the board
            var c = Layout131.PlaceBox(bands, new Vector2(300, 57), new List<Rect> { hand }, new Vector2(195, 500), out int where, band1: false, band3First: true);
            var box = new Rect(c - new Vector2(150, 28.5f), new Vector2(300, 57));
            Assert.AreEqual(3, where, "band 3");
            Assert.IsFalse(box.Overlaps(hand), "off the hand");
            Assert.That(box.yMax, Is.LessThanOrEqualTo(bands.BarTop - Layout131.BarGap + .01f), "off the bar");
        }

        /* Tur 2 (chain "dene"): the glove pushes down into band 3, where the box goes (the scene took band 1); it
           keeps off the box's kept place and still pushes down. */
        [Test]
        public void TheChainHandLeavesTheBoxItsPlace()
        {
            var screen = new Vector2(390, 844);
            var bands = new Bands131 { Screen = screen, Safe = new Vector4(0, 47, 0, 34), HudBottom = 165, BarTop = 770, Frame = new Rect(50, 330, 290, 289) };
            bands.Band3 = Rect.MinMaxRect(8, 625, 382, 762);
            var plan = new TutorialSpotlight.Plan { HandOn = true, HandDir = Dir.D, HandCell = new Vector2(226, 569), HandPiece = 3, Bands = bands };
            plan.Forbid = Rect.MinMaxRect(0, bands.BarTop, screen.x, screen.y);
            plan.Reserve = Rect.MinMaxRect(44, 704, 345, 762);
            var tip = TutorialSpotlight.ChooseTip(screen, plan, 62, 50, out var travel, out bool mirror, out bool flip);
            foreach (var r in Hand127.Covered(tip, travel, 50, mirror, flip)) Assert.IsFalse(r.Overlaps(plan.Reserve), "off the box's place");
            Assert.That(travel.y, Is.GreaterThan(0), "it still pushes down");
        }

        /* §4.10 (tur 3, impatient: a push 0.7 s after the freeze went to "Time runs again."'s tap): that step keeps the
           board lit, goes by itself, and a press on a piece is a move. */
        [Test]
        public void TheClockAgainStepLetsThePlayerPlay()
        {
            // PM_133 §3: the "again" step is gone; the frozen time is the player's own play (no dark over the board)
            var steps = TutorialScript.Load().steps;
            Assert.IsNull(System.Array.Find(steps, st => st.metinAnahtari == "lesson_clock_again"));
            var free = System.Array.Find(steps, st => st.metinAnahtari == "lesson_clock_free");
            Assert.IsNotNull(free);
            Assert.IsTrue(free.acik, "no dark over the board");
            string root = File.ReadAllText("Assets/_Game/Presentation/GameRoot.cs");
            StringAssert.Contains("if (FreeGrace131 || ClockAgainPiece131(pt)) { PressFree130(pt); return; }", root);
            StringAssert.Contains("(FreeGrace131 || ClockAgainPiece131(pt))) gated = false;", root);
        }

        /* §4.10 (tur 1: still swallowed): the push made as the freeze ends is a move, not the next box's tap. */
        [Test]
        public void TheFreezeEndKeepsThePush()
        {
            Assert.That(GameRoot.FreeGrace131Seconds, Is.GreaterThanOrEqualTo(.4f));
            string root = File.ReadAllText("Assets/_Game/Presentation/GameRoot.cs");
            StringAssert.Contains("if (FreeGrace131 || ClockAgainPiece131(pt)) { PressFree130(pt); return; }", root);
            StringAssert.Contains("if (gated && _cardTap == null && (FreeGrace131 || ClockAgainPiece131(pt))) gated = false;", root);
            StringAssert.Contains("_graceUntil131 = now + .2f + FreeGrace131Seconds;", File.ReadAllText("Assets/_Game/Presentation/GameRoot.Lesson130.cs"));
        }

        /* §4.11: the lesson's strip has its flowing light (.9 s, 30 %); normal play's has none. */
        [Test]
        public void TheLessonStripShines()
        {
            Assert.AreEqual(.9f, PathStrip127.ShineSeconds, 1e-4);
            Assert.AreEqual(.3f, PathStrip127.ShineLength, 1e-4);
            string s = File.ReadAllText("Assets/_Game/Presentation/Board/PathStrip127.cs");
            StringAssert.Contains("if (pulse)", s);
        }

        /* §4.12: from the third rewind on the practice starts with 10 s more. */
        [Test]
        public void TheThirdRewindGivesTenSeconds()
        {
            var level = Sl100.Levels.First(l => l.Lesson == "lock");
            var session = new GameSession(level, 1, "test", new Mulberry32(1));
            var mark = session.MarkNow();
            int start = session.TimeLeft;
            session.Rewind(mark, 0);
            Assert.AreEqual(start, session.TimeLeft);
            session.Rewind(mark, GameRoot.ExtraSeconds131);
            Assert.AreEqual(start + 10, session.TimeLeft);
            string g = File.ReadAllText("Assets/_Game/Presentation/GameRoot.Lesson130.cs");
            StringAssert.Contains("_session.Rewinds >= 2 || ClockLesson133 ? ExtraSeconds131 : 0", g);   // PM_133 §3: the clock lesson's from the first
        }

        /* §5: the small question. */
        [Test]
        public void TheQuitQuestionIsSmall()
        {
            Assert.AreEqual(.72f, GameRoot.QuitWidth131, 1e-4);
            Assert.AreEqual(.6f, GameRoot.QuitVeil131, 1e-4);
            Assert.AreEqual(.15f, GameRoot.QuitOpen131, 1e-4);
            string g = File.ReadAllText("Assets/_Game/Presentation/GameRoot.cs");
            StringAssert.Contains("Lang.T(\"Are you sure?\", \"Emin misin?\")", g);
            StringAssert.Contains("_cardKind == \"quit126\" && !_card.PanelRect.Contains(pt)", g);
        }

        /* §1: the zero-tolerance audit finds every overlap and lets the glove's tip on its own piece go. */
        [Test]
        public void TheAuditFindsEveryOverlap()
        {
            var screen = new Vector2(390, 844); var safe = new Vector4(0, 47, 0, 34);
            var mine = new List<Layout131.Item> { new Layout131.Item("box", new Rect(20, 200, 300, 60)), new Layout131.Item("hand", new Rect(100, 400, 40, 60)) };
            var theirs = new List<Layout131.Item> { new Layout131.Item("lit3", new Rect(300, 250, 50, 50)), new Layout131.Item("lit4", new Rect(90, 390, 40, 40)) };
            var audit = Layout131.Audit(mine, theirs, screen, safe);
            Assert.AreEqual(2, audit.Count, string.Join("; ", audit));
            audit = Layout131.Audit(mine, theirs, screen, safe, new HashSet<string> { "hand|lit4" });
            Assert.AreEqual(1, audit.Count);
            StringAssert.StartsWith("boxxlit3", audit[0]);
            // the screen's edge
            audit = Layout131.Audit(new List<Layout131.Item> { new Layout131.Item("box", new Rect(-4, 300, 100, 40)) }, new List<Layout131.Item>(), screen, safe);
            Assert.AreEqual(1, audit.Count);
        }

        /* §6: the menu's bar runs past the screen's sides and bottom. */
        [Test]
        public void TheMenuBarBleeds()
        {
            Assert.That(MenuTabs.Bleed131, Is.GreaterThanOrEqualTo(20));
            string s = File.ReadAllText("Assets/_Game/Presentation/Ui/MenuTabs.cs");
            StringAssert.Contains("screen.x + 2 + 2 * Bleed131", s);
        }

        /* Tur 4 (390 x 664, Safari's real height): every lesson keeps its bands over and under the board; a scene's
           band gives to its least and its cells to 40 pt, so the box's two lines (the cue beside them) fit band 3. */
        [Test]
        public void TheLessonsFitAShortScreen()
        {
            var set = Sl100;
            var lessons = set.Levels.Select((l, i) => (l, i)).Where(t => t.i == 0 || t.l.Lesson != null || t.l.BoosterIntro != null).ToList();
            foreach (var h in new[] { 664f, 844f })
            {
                var screen = new Vector2(390, h);
                var (top, bottom) = GameRoot.PlayRoom131(screen, Vector4.zero);
                foreach (var (l, i) in lessons)
                {
                    bool level1 = i == 0;
                    var needs = GameRoot.LessonNeeds131(l, level1);
                    var shortOf = GameRoot.LessonShort131(l, level1);
                    var o = GameRoot.Hud54BoardPlacement(screen, Vector4.zero, l, out float cell, false, false, needs.top, needs.bottom, needs.minScale, shortOf.topMin, shortOf.bottomMin, shortOf.minCell);
                    float band = Mathf.Max(GameRoot.FrameBand, cell * .25f);
                    float b1 = o.y - band - top, b3 = bottom - (o.y + l.Height * cell + band);
                    Debug.Log($"[pm131-short] {h} lv{i + 1} {l.Lesson ?? l.BoosterIntro?.Id ?? "-"} {l.Width}x{l.Height} cell {cell} band1 {b1:0} band3 {b3:0} (need {needs.top:0}/{needs.bottom:0})");
                    Assert.GreaterOrEqual(cell, shortOf.minCell - .01f, $"lv{i + 1} at {h}");
                    Assert.GreaterOrEqual(b1, shortOf.topMin - 1, $"lv{i + 1} at {h}: band 1");
                    if (needs.bottom > 0) Assert.GreaterOrEqual(b3, shortOf.bottomMin - 2, $"lv{i + 1} at {h}: band 3");
                    if (level1) Assert.GreaterOrEqual(cell, 50, "level 1's board stays big");
                }
            }
        }

        /* Tur 4: no room under a box for its tap cue: the cue goes beside it, level with the words. */
        [Test]
        public void TheTapCueGoesBesideWhenThereIsNoRoomUnder()
        {
            var bands = new Bands131 { Screen = new Vector2(390, 664), HudBottom = 168, BarTop = 591, Frame = new Rect(30, 300, 330, 190) };
            bands.Band1 = Rect.MinMaxRect(0, bands.HudBottom + Layout131.Gap, 390, bands.Frame.yMin - Layout131.Gap);
            bands.Band3 = Rect.MinMaxRect(0, bands.Frame.yMax + Layout131.Gap, 390, bands.BarTop - Layout131.BarGap);
            var keep = new List<Rect> { new Rect(75, 174, 240, 120), bands.Frame };
            var c = TutorialSpotlight.PlaceFoot131(bands, new Vector2(300, 80), true, keep, new Vector2(195, 400), out int where, out bool side, out var foot, false, true);
            Assert.AreEqual(3, where);
            Assert.IsTrue(side, "80 + 30 does not fit 87 pt; 80 does");
            Assert.AreEqual(300 + LessonBox127.SideCue, foot.x, .01f);
            var room = TutorialSpotlight.PlaceFoot131(bands, new Vector2(300, 50), true, keep, new Vector2(195, 400), out _, out bool side2, out _, false, true);
            Assert.IsFalse(side2, "a one-line box keeps its cue under it");
            StringAssert.Contains("b.Rect.xMax + 1, b.Rect.center.y - 16", File.ReadAllText("Assets/_Game/Presentation/Board/Lesson127.cs"));
        }

        /* Tur 4 (chain at 390 x 664): a push down from the board's last row, no wall: the glove keeps out of the bar. */
        [Test]
        public void TheHandNeverGoesIntoTheBar()
        {
            var screen = new Vector2(390, 664);
            var bands = new Bands131 { Screen = screen, HudBottom = 168, BarTop = 591, Frame = new Rect(97, 290, 196, 196) };
            var plan = new TutorialSpotlight.Plan { HandOn = true, HandDir = Dir.D, HandCell = new Vector2(235, 448), HandPiece = 3, Bands = bands };
            var tip = TutorialSpotlight.ChooseTip(screen, plan, 40, 40 * .8f, out var travel, out bool mirror, out bool flip);
            foreach (var r in Hand127.Covered(tip, travel, 40 * .8f, mirror, flip))
                Assert.That(r.yMax, Is.LessThanOrEqualTo(bands.BarTop), "out of the bar");
            Assert.That(travel.y, Is.GreaterThan(0), "it still pushes down");
        }

        /* Tur 4 (wand at 390 x 664): the glove taps "Change!" off its word, on the button, with small cells too. */
        [Test]
        public void TheWandHandTapsBesideTheWord()
        {
            var screen = new Vector2(390, 664);
            var bands = new Bands131 { Screen = screen, HudBottom = 168, BarTop = 591, Frame = new Rect(97, 290, 196, 196) };
            var button = new Rect(118, 482, 154, 36);
            var plan = new TutorialSpotlight.Plan { HandOn = true, HandTap = true, HandCell = button.center, Bands = bands };
            plan.Holes.Add(button);
            var word = new Rect(button.center - new Vector2(button.width * .42f, button.height * .3f), new Vector2(button.width * .84f, button.height * .6f));
            plan.Avoid.Add(word);
            var tip = TutorialSpotlight.ChooseTip(screen, plan, 40, 40 * .8f, out var travel, out bool mirror, out bool flip);
            Assert.IsTrue(button.Contains(tip), "the tap is on the button");
            foreach (var r in Hand127.Covered(tip, travel, 40 * .8f, mirror, flip))
                Assert.IsFalse(r.Overlaps(word), "off the word");
        }

        /* Tur 5 (blind viewer on 25): with no dark the box never sits on the board; the wand's confirm has no box
           when nothing is clean (the glove on "Change!" says it). */
        [Test]
        public void WithNoDarkTheBoxKeepsOffTheBoard()
        {
            var bands = new Bands131 { Screen = new Vector2(390, 664), HudBottom = 168, BarTop = 591, Frame = new Rect(97, 290, 196, 196) };
            bands.Band1 = Rect.MinMaxRect(8, 174, 382, 284);
            bands.Band3 = Rect.MinMaxRect(8, 492, 382, 583);
            var keep = new List<Rect> { Rect.MinMaxRect(0, 174, 390, 284), Rect.MinMaxRect(0, 492, 390, 583) };   // the title, the button and its glove
            Layout131.PlaceBox(bands, new Vector2(190, 58), keep, new Vector2(195, 400), out int on, true, true);
            Assert.AreEqual(2, on, "with the dark: the board's dark part");
            Layout131.PlaceBox(bands, new Vector2(190, 58), keep, new Vector2(195, 400), out int off, true, true, false);
            Assert.AreEqual(0, off, "with no dark: never the board");
            StringAssert.Contains("if (!(plan.NoVeil && plan.HandTap && where == 0))", File.ReadAllText("Assets/_Game/Presentation/Board/TutorialSpotlight.cs"));
        }

        /* Tur 5 (blind viewers on 7, 11, 3): the chain scene's pair and rope go out inside the scene; the bomb scene's
           "Level over!" reads on its bang; no lock bubble over a lesson's own box. */
        [Test]
        public void TheScenesKeepTheirWordsReadable()
        {
            string chain = File.ReadAllText("Assets/_Game/Presentation/Board/Lesson127.cs");
            StringAssert.Contains("if (_rope != null) _rope.Fade = fadeAB;", chain);
            StringAssert.Contains("ab = _roomAB * Mathf.SmoothStep", chain);
            StringAssert.Contains("public float Fade = 1;", File.ReadAllText("Assets/_Game/Presentation/Board/ChainRope.cs"));
            string bomb = File.ReadAllText("Assets/_Game/Presentation/Board/Lesson130.cs");
            StringAssert.Contains("18, Palette.Cream, order: Lesson127.MiniOrder + 9)", bomb);
            StringAssert.Contains(".Heading(TextView.RimRed);", bomb);
            StringAssert.Contains("if (TutorialActive) return;   // PM_131 tur 5", File.ReadAllText("Assets/_Game/Presentation/GameRoot.P21.cs"));
        }
    }
}
