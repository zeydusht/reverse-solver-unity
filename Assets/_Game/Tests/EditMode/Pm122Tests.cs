using System;
using System.Collections.Generic;
using System.IO;
using NUnit.Framework;
using ReverseSolver.Presentation;

namespace ReverseSolver.Core.Tests
{
    /* PM_122: the Apple review check. No hidden menu in the store build (2.3.1); the magaza/ QA copy plays the store
       game with its own cohort; ads that fail, are not ready, or never start (ATT denied, no consent, offline) leave the
       game going; the ad content is rated G; the pause switches change in place. */
    public class Pm122Tests
    {
        sealed class Net : IAdNetwork
        {
            public AdResult Result = AdResult.Failed;
            public bool Ready = true, Init = true, Throws;
            public string Name => "t";
            public bool Initialized => Init;
            public event Action<string, string, double, string> Revenue { add { } remove { } }
            public event Action<string, string> LoadFailed { add { } remove { } }
            void IAdNetwork.Init(Action<string> attStatus) => attStatus?.Invoke("denied");
            public bool IsReady(bool rewarded) => Ready;
            public void Show(bool rewarded, string placement, Action<AdResult, string> done)
            {
                if (Throws) throw new InvalidOperationException("network down");
                done(Result, Result == AdResult.Failed ? "no fill" : null);
            }
            public void ShowDebugger() { }
            public void ShowPrivacyOptions() { }
            public string Describe() => "t";
        }

        IHost _host;
        Net _net;

        [SetUp]
        public void SetUp()
        {
            _host = Host.Current;
            Host.Current = new TestHost(_host);
            typeof(Ads).GetField("_state", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static).SetValue(null, AdState.Parse(null));
            Ads.ForgetOffers();
            Ads.Network = _net = new Net();
            Ads.Where = () => new AdWhere(20, "S20");
        }

        [TearDown]
        public void TearDown()
        {
            Ads.Network = null; Ads.Where = null; Ads.Event = null;
            Ads.ForgetOffers();
            typeof(Ads).GetField("_state", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static).SetValue(null, null);
            UnityEngine.AudioListener.pause = false;
            Host.Current = _host;
        }

        [Test]
        public void TheHiddenTestMenuIsNotInTheStoreBuild()
        {
            Assert.IsFalse(AdKeys.HiddenMenuAllowed("store"), "store build: no hidden menu");
            Assert.IsTrue(AdKeys.HiddenMenuAllowed("test"), "test build keeps it");
            Assert.IsTrue(AdKeys.HiddenMenuAllowed(""), "web and editor keep it");
            string root = File.ReadAllText("Assets/_Game/Presentation/GameRoot.cs");
            // PM_136 §1.5: 5 taps toggle the FPS readout in every build; the ad test card (8 taps) stays out of the store build
            StringAssert.Contains("if (_versionTaps >= 8 && AdKeys.HiddenMenuAllowed(AdKeys.CurrentBuild)) { _versionTaps = 0; FpsOn136 = !FpsOn136; OpenAdTest101(); }", root);
            // IosBuild writes "build": "store" only for the store build
            StringAssert.Contains("\"\\n  \\\"build\\\": \\\"\" + (store ? \"store\" : \"test\")", File.ReadAllText("Assets/_Game/Editor/IosBuild.cs"));
        }

        [Test]
        public void TheQaCopyPlaysTheStoreGameWithItsOwnCohort()
        {
            Assert.IsTrue(TelemetryMeta.P21Line("qa"));
            Assert.IsTrue(TelemetryMeta.P21Line("sl1"));
            Assert.AreEqual("qa", TelemetryMeta.CleanCohort("qa"));
            StringAssert.Contains("window.rsDefaults", File.ReadAllText("Assets/_Game/Platform/Web/WebBridge.jslib"));
            // the soft launch's own events stay the store's (qa sends no sl_events); PM_142: the app's sl1 and oyna/'s sl1w
            StringAssert.Contains("if (TelemetryMeta.SoftLaunch(Cohort))", File.ReadAllText("Assets/_Game/Presentation/GameRoot.Live81.cs"));
            Assert.IsFalse(TelemetryMeta.SoftLaunch("qa"));
        }

        [Test]
        public void AFailedOrMissingAdLeavesTheGameGoing()
        {
            foreach (var (ready, init, result) in new[] { (true, true, AdResult.Failed), (false, true, AdResult.Failed), (true, false, AdResult.Failed), (true, true, AdResult.Closed) })
            {
                _net.Ready = ready; _net.Init = init; _net.Result = result;
                bool? got = null;
                Ads.ShowReward(AdPlacement.R1Continue, r => got = r);
                Assert.AreEqual(false, got, $"no reward without the reward callback (ready {ready}, init {init}, {result})");
                Assert.IsFalse(Ads.Showing);
                Assert.IsFalse(UnityEngine.AudioListener.pause, "the sound comes back");
                bool next = false;
                Ads.AfterWin(40, false, 0, () => next = true);
                Assert.IsTrue(next, $"Next goes on (ready {ready}, init {init}, {result})");
                Ads.ForgetOffers();
            }
            Ads.Network = null;   // no network at all (the web, or UMP said no / never started)
            bool? none = null; Ads.ShowReward(AdPlacement.R2DoubleGold, r => none = r);
            Assert.AreEqual(false, none);
            bool after = false; Ads.AfterWin(40, false, 0, () => after = true);
            Assert.IsTrue(after);
        }

        [Test]
        public void ANetworkThatThrowsDoesNotStopTheGame()
        {
            _net.Throws = true;
            bool? got = null;
            Assert.DoesNotThrow(() => Ads.ShowReward(AdPlacement.R1Continue, r => got = r));
            Assert.AreEqual(false, got);
            Assert.IsFalse(Ads.Showing);
            Assert.IsFalse(UnityEngine.AudioListener.pause);
        }

        [Test]
        public void AdsAreRatedGAndNotTaggedForChildren()
        {
            string admob = File.ReadAllText("Assets/_Game/Platform/AdMob/AdMobAdNetwork.cs");
            StringAssert.Contains("MaxAdContentRating = MaxAdContentRating.G", admob);
            Assert.IsFalse(admob.Contains("TagForChildDirectedTreatment"), "child-directed tag left unspecified");
            Assert.IsFalse(admob.Contains("RequestConfiguration { TagForUnderAgeOfConsent"), "under-age tag left unspecified");
        }

        /* 2.1: the app has no story film (NativeHost.PlayIntro ends at once), so no "Replay the story" button there. */
        [Test]
        public void NoReplayStoryButtonWhereThereIsNoFilm()
        {
            StringAssert.Contains("MenuSettings.ShowStory = false;", File.ReadAllText("Assets/_Game/Platform/Native/NativeHost.cs"));
            string s = File.ReadAllText("Assets/_Game/Presentation/Ui/MenuSettings.cs");
            StringAssert.Contains("if (ShowStory) IconButton(\"story\"", s);
            StringAssert.Contains("if (ShowStory) IconButtonT48(\"story\"", s);
            Assert.IsTrue(MenuSettings.ShowStory, "the web keeps it");
        }

        /* Rewarded ads say they are ads and what they give (R4 said "Gift"; R3 was a play sign alone). */
        [Test]
        public void RewardedButtonsSayWhatTheyGive()
        {
            string s = File.ReadAllText("Assets/_Game/Presentation/GameRoot.Sl82.cs");
            StringAssert.Contains("\"+\" + Live.Config.R4Coins", s);
            StringAssert.Contains("Lang.T(\"Watch an ad\", \"Reklam izle\")", s);
            StringAssert.Contains("\"plus\", \"+1\"", s);
            Assert.IsFalse(s.Contains("Lang.T(\"Gift\", \"Hediye\")"));
        }

        [Test]
        public void ThePauseSwitchesChangeInPlace()
        {
            string root = File.ReadAllText("Assets/_Game/Presentation/GameRoot.cs");
            StringAssert.Contains("if (!SwapPauseToggle(id, !Art.Muted)) { CloseCard(); OpenPause54(); }", root);
            StringAssert.Contains("if (!SwapPauseToggle(id, Music.On)) { CloseCard(); OpenPause54(); }", root);
            StringAssert.Contains("if (!SwapPauseToggle(id, Haptics.On)) { CloseCard(); OpenPause54(); }", root);
            StringAssert.Contains("if (id == \"sound\" || id == \"music\" || id == \"haptics\") { RebuildSettingsInPlace(); return; }", root);
        }
    }
}
