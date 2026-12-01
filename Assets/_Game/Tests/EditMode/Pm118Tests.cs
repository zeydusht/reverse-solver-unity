using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using ReverseSolver.Presentation;

namespace ReverseSolver.Core.Tests
{
    /* PM_118: the ad offer (ad_offer), the revenue in its own row (ad_paid, with its precision) and the level on every
       ad row, for the soft launch's acceptance rate and LTV. */
    public class Pm118Tests
    {
        /* Always ready; a show pays 5000 micros (Unknown, like a test ad) and then closes with the reward. */
        sealed class TestNet : IAdNetwork
        {
            public string Name => "test";
            public bool Initialized => true;
            public event Action<string, string, double, string> Revenue;
            public event Action<string, string> LoadFailed { add { } remove { } }
            public void Init(Action<string> attStatus) { }
            public bool IsReady(bool rewarded) => true;
            public void Show(bool rewarded, string placement, Action<AdResult, string> done)
            {
                Revenue?.Invoke(placement, "test", AdRules.Usd(5000), "Unknown");
                done(rewarded ? AdResult.Rewarded : AdResult.Closed, null);
            }
            public void ShowDebugger() { }
            public void ShowPrivacyOptions() { }
            public string Describe() => "test";
        }

        List<string> _rows;
        IHost _host;

        /* The ad counters (daily limits) start fresh and are written to memory only: Ads.Save() goes to Host.Current's
           store, which in the editor is the real PlayerPrefs (a second run the same day met R4's used daily limit). */
        [SetUp]
        public void SetUp()
        {
            _host = Host.Current;
            Host.Current = new TestHost(_host);
            typeof(Ads).GetField("_state", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static).SetValue(null, AdState.Parse(null));
            Ads.ForgetOffers();
            Ads.Network = new TestNet();
            _rows = new List<string>();
            Ads.Event = (evt, placement, network, revenue, value, at) =>
                _rows.Add($"{evt} {placement} {at.Lv} {at.LevelId} {revenue?.ToString(System.Globalization.CultureInfo.InvariantCulture)} {value}".TrimEnd());
            Ads.Where = () => new AdWhere(7, "S07");
        }

        [TearDown]
        public void TearDown()
        {
            Ads.Network = null; Ads.Event = null; Ads.Where = null;
            Ads.ForgetOffers();
            typeof(Ads).GetField("_state", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static).SetValue(null, null);
            Host.Current = _host;
        }

        [Test]
        public void EachPlacementOffersOnceThenShowsPaysAndRewards()
        {
            foreach (var p in new[] { AdPlacement.R1Continue, AdPlacement.R2DoubleGold, AdPlacement.R3Booster, AdPlacement.R4Gift })
            {
                _rows.Clear();
                var screen = new object();
                Assert.IsTrue(Ads.CanOffer(p, true), AdPlacements.Name(p));
                Ads.Offered(p, screen);
                Ads.Offered(p, screen);                 // the same screen drawn again
                bool got = false;
                Ads.ShowReward(p, ok => got = ok);
                Assert.IsTrue(got, AdPlacements.Name(p));
                string n = AdPlacements.Name(p);
                CollectionAssert.AreEqual(new[]
                {
                    $"ad_offer {n} 7 S07",
                    $"ad_paid {n} 7 S07 0.005 Unknown",   // OnAdPaid may come before or after the close: its own row
                    $"ad_shown {n} 7 S07",
                    $"ad_reward {n} 7 S07",
                }, _rows, n);
            }
        }

        [Test]
        public void ANewAppearanceIsANewOffer()
        {
            var attempt = new object();
            Ads.Offered(AdPlacement.R3Booster, attempt, "Scissors");
            Ads.Offered(AdPlacement.R3Booster, attempt, "Hammer");      // another empty slot on the same screen
            Ads.Offered(AdPlacement.R3Booster, attempt, "Scissors");    // redrawn
            Ads.Withdrawn(AdPlacement.R3Booster, "Scissors");           // the slot got a booster, then is empty again
            Ads.Offered(AdPlacement.R3Booster, attempt, "Scissors");
            Ads.Offered(AdPlacement.R4Gift, new object());              // a new menu visit each time
            Ads.Offered(AdPlacement.R4Gift, new object());
            Assert.AreEqual(5, _rows.Count(r => r.StartsWith("ad_offer")));
        }

        [Test]
        public void TheLevelOfThePaidRowIsTheShowsLevel()
        {
            Ads.Where = () => new AdWhere(3, "S03");
            bool done = false;
            for (int i = 0; i < 5; i++) Ads.CountWin();
            Ads.AfterWin(30, false, 0, () => done = true);   // a level past the interstitial's start, enough wins
            Assert.IsTrue(done);
            Assert.That(_rows, Has.Some.EqualTo("ad_paid i1_gecis 3 S03 0.005 Unknown"));
            Assert.That(_rows, Has.Some.EqualTo("ad_shown i1_gecis 3 S03"));
        }

        [Test]
        public void MicrosAreUsd()
        {
            Assert.AreEqual(0.005, AdRules.Usd(5000), 1e-12);
            Assert.AreEqual(1.25, AdRules.Usd(1_250_000), 1e-12);
        }

        [Test]
        public void OfferAndPaidRowsCarryPlacementAndLevel()
        {
            string offer = SlEventRow.Json("e1", "ad_offer", "p", "s", "r1_sure", "AdMob", level: 7, levelId: "S07");
            StringAssert.Contains("\"event\":\"ad_offer\"", offer);
            StringAssert.Contains("\"placement\":\"r1_sure\"", offer);
            StringAssert.Contains("\"lv\":7", offer);
            StringAssert.Contains("\"level_id\":\"S07\"", offer);
            StringAssert.Contains("\"revenue\":null", offer);
            string paid = SlEventRow.Json("e2", "ad_paid", "p", "s", "r2_altin", "AdMob", AdRules.Usd(5000), "Unknown", level: 4, levelId: "S04");
            StringAssert.Contains("\"revenue\":0.005", paid);
            StringAssert.Contains("\"value\":\"Unknown\"", paid);
            StringAssert.Contains("\"lv\":4", paid);
        }

        /* sl_events rejects any other event name (docs/sql/020_oyuncu_modeli.sql). */
        [Test]
        public void OnlyTheAllowedEventNamesAreWritten()
        {
            var allowed = new HashSet<string> { "first_open", "session_start", "session_end", "att_status", "ad_offer", "ad_shown", "ad_paid",
                                                 "ad_reward", "ad_failed", "ad_skipped_not_ready", "crash", "audio_decode_fail",
                                                 "perf" };   // PM_126 §18: the PM's migration 021b
            var used = new HashSet<string>();
            foreach (var f in Directory.GetFiles("Assets/_Game", "*.cs", SearchOption.AllDirectories).Where(f => !f.Replace('\\', '/').Contains("/Tests/")))
                foreach (Match m in Regex.Matches(File.ReadAllText(f), @"\b(?:SlTelemetry\.Emit|Emit|Fire)\(""([a-z_]+)"""))
                    used.Add(m.Groups[1].Value);
            Assert.That(used, Is.Not.Empty);
            CollectionAssert.IsSubsetOf(used, allowed, string.Join(",", used));
            Assert.That(used, Does.Contain("ad_offer").And.Contain("ad_paid").And.Contain("ad_shown"));
        }
    }
}
