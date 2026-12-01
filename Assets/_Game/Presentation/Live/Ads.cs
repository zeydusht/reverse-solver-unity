using System;
using System.Collections;
using System.Collections.Generic;
using ReverseSolver.Core;
using UnityEngine;

namespace ReverseSolver.Presentation
{
    public enum AdResult { Rewarded, Closed, Failed, NotReady }

    /* An ad network as the game sees it; the game knows no provider. iOS: Google AdMob (ReverseSolver.Platform.AdMob,
       PM_101; AppLovin MAX before it). Web: none (no ads, no buttons); &reklam=sahte: a fake one that is always ready,
       to try the placements in a browser. */
    public interface IAdNetwork
    {
        string Name { get; }
        bool Initialized { get; }
        /* Starts the SDK: the consent form where the law asks for one (Google UMP), then the ATT question, then the ads
           (status: "authorized", "denied", ...). */
        void Init(Action<string> attStatus);
        bool IsReady(bool rewarded);
        /* error: why it failed (Failed), else null. */
        void Show(bool rewarded, string placement, Action<AdResult, string> done);
        /* placement, network, revenue in USD (AdMob OnAdPaid: micros / 1e6), its precision (PM_118: Precise, Estimated,
           PublisherProvided or Unknown). */
        event Action<string, string, double, string> Revenue;
        /* PM_126 §17: an ad could not load (placement load_rewarded / load_interstitial, the error as short JSON). */
        event Action<string, string> LoadFailed;
        /* The hidden test menu: the network's inspector (AdMob's Ad Inspector), its privacy choices, a line about it. */
        void ShowDebugger();
        void ShowPrivacyOptions();
        string Describe();
    }

    /* PM_81 §3: the game's one way to an ad. Every rule is in Core.AdRules and live/config.json; this keeps the device's
       counters, stops the game's clock and sound while an ad is up, and reports every outcome to the soft launch's
       events (SlTelemetry). A reward is only given from the network's "reward earned" callback; any failure leaves
       the game exactly as it was. */
    /* PM_118: the level an ad event belongs to (sl_events.lv / level_id); empty: none. */
    public readonly struct AdWhere
    {
        public readonly int? Lv;
        public readonly string LevelId;
        public AdWhere(int? lv, string levelId) { Lv = lv; LevelId = levelId; }
    }

    public static class Ads
    {
        public static IAdNetwork Network;             // null: no ads here
        public static bool Showing { get; private set; }
        public static Action<string, string, string, double?, string, AdWhere> Event;   // event, placement, network, revenue, value, level
        /* PM_118: the level the player is on (playing, or the win screen), or the menu's next level (GameRoot). */
        public static Func<AdWhere> Where;
        static AdWhere Here => Where != null ? Where() : default;
        static void Fire(string evt, string placement, string network = null, double? revenue = null, string value = null, AdWhere? at = null) =>
            Event?.Invoke(evt, placement, network, revenue, value, at ?? Here);
        const string StateKey = "rs_ads";
        static AdState _state;

        public static AdState State
        {
            get
            {
                if (_state == null) _state = AdState.Parse(Host.Current?.Store.Get(StateKey));
                return _state;
            }
        }

        public static void Save()
        {
            if (Host.Current == null) return;
            Host.Current.Store.Set(StateKey, State.ToJson());
            Host.Current.Store.Save();
        }

        public static string Today => DateTime.Now.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
        public static double Now => DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() / 1000.0;

        public static bool Available => Network != null && Network.Initialized && Live.Config.AdsOn;

        /* Whether a rewarded button shows now (never a dead one). With report, a button the rules allow but whose ad
           is not loaded yet is reported once (ad_skipped_not_ready). */
        public static bool CanOffer(AdPlacement p, bool report = false)
        {
            if (Network == null || !Network.Initialized) return false;
            bool allowed = AdRules.ShowRewardButton(Live.Config, State, p, Today, true);
            if (!allowed) return false;
            bool ready = Network.IsReady(true);
            if (!ready && report) Fire("ad_skipped_not_ready", AdPlacements.Name(p), Network.Name);
            return ready;
        }

        /* PM_118 §1: a rewarded button is on the screen: one ad_offer per appearance. appearance is what the button
           belongs to (the time-up offer, the attempt, the menu visit); the same one drawn again writes nothing.
           slot tells apart the buttons of one placement on one screen (R3: the booster). */
        static readonly Dictionary<string, object> _offered = new Dictionary<string, object>();
        public static void Offered(AdPlacement p, object appearance, string slot = null)
        {
            string key = AdPlacements.Name(p) + "/" + slot;
            if (appearance == null || _offered.TryGetValue(key, out var last) && ReferenceEquals(last, appearance)) return;
            _offered[key] = appearance;
            Fire("ad_offer", AdPlacements.Name(p), Network?.Name);
        }

        /* The button went away (R3: the slot is no longer empty); its next appearance is a new offer. */
        public static void Withdrawn(AdPlacement p, string slot = null) => _offered.Remove(AdPlacements.Name(p) + "/" + slot);

        public static void ForgetOffers() => _offered.Clear();

        public static void ShowReward(AdPlacement p, Action<bool> rewarded)
        {
            if (Showing) return;   // PM_86 §6: a quick second tap does not start a second ad
            if (!CanOffer(p)) { Fire("ad_skipped_not_ready", AdPlacements.Name(p), Network?.Name); rewarded(false); return; }
            Show(true, p, r =>
            {
                if (r == AdResult.Rewarded)
                {
                    AdRules.Rewarded(State, p, Today);
                    Save();
                    Fire("ad_reward", AdPlacements.Name(p), Network.Name);
                    Haptics.Play(Haptics.Kind.Success);   // PM_86 §4: the reward
                }
                rewarded(r == AdResult.Rewarded);
            });
        }

        /* Every win counts towards the next interstitial (kept on the device). */
        public static void CountWin()
        {
            AdRules.Won(State);
            Save();
        }

        /* I1: after a win, on Next, before the corridor; `then` always runs (shown, skipped or failed). */
        public static void AfterWin(int wonLevel, bool firstSession, double sessionStart, Action then)
        {
            bool due = Network != null && Network.Initialized &&
                       AdRules.InterstitialDue(Live.Config, State, wonLevel, false, Now, firstSession, sessionStart);
            if (!due) { then(); return; }
            if (!Network.IsReady(false))
            {
                Fire("ad_skipped_not_ready", AdPlacements.Name(AdPlacement.I1Interstitial), Network.Name);
                then();
                return;
            }
            Show(false, AdPlacement.I1Interstitial, r =>
            {
                if (r != AdResult.Failed) { AdRules.InterstitialShown(State, Now); Save(); }
                then();
            });
        }

        /* PM_118 §2: ad_shown when the ad was on the screen (closed or rewarded), without revenue; the revenue comes in
           its own ad_paid row when AdMob's OnAdPaid arrives (before or after the close, sometimes much later), with the
           level of the show it belongs to. One row per callback: nothing waits for the other, nothing is merged. */
        static readonly Dictionary<string, AdWhere> _shownAt = new Dictionary<string, AdWhere>();

        static void Show(bool rewarded, AdPlacement p, Action<AdResult> done)
        {
            HookRevenue();
            Showing = true;
            AudioListener.pause = true;
            var at = Here;
            _shownAt[AdPlacements.Name(p)] = at;
            try
            {
                Network.Show(rewarded, AdPlacements.Name(p), (r, error) =>
                {
                    Showing = false;
                    AudioListener.pause = false;
                    DeviceInfo.AudioAmbient();   // PM_126 §13: the ad may have left the session in Playback
                    if (r == AdResult.Failed) Fire("ad_failed", AdPlacements.Name(p), Network.Name, value: error, at: at);
                    else if (r == AdResult.Rewarded || r == AdResult.Closed) Fire("ad_shown", AdPlacements.Name(p), Network.Name, at: at);
                    done(r);
                });
            }
            catch (Exception e)
            {
                Showing = false;
                AudioListener.pause = false;
                Fire("ad_failed", AdPlacements.Name(p), Network?.Name, value: e.Message, at: at);
                done(AdResult.Failed);
            }
        }

        static IAdNetwork _hooked;
        static void HookRevenue()
        {
            if (Network == null || ReferenceEquals(_hooked, Network)) return;
            _hooked = Network;
            Network.Revenue += Paid;
            Network.LoadFailed += (placement, error) => Fire("ad_failed", placement, Network?.Name, value: error);   // PM_126 §17
        }

        /* PM_126 §17: hooked as soon as the network starts (load failures come before any show). */
        public static void Hook() => HookRevenue();

        static void Paid(string placement, string network, double revenue, string precision) =>
            Fire("ad_paid", placement, network, revenue, string.IsNullOrEmpty(precision) ? "Unknown" : precision,
                 placement != null && _shownAt.TryGetValue(placement, out var at) ? at : Here);

        /* Settings: the version line tapped 5 times (the hidden test menu, GameRoot.OpenAdTest101). */
        public static void Debugger() => Network?.ShowDebugger();
    }

    /* &reklam=sahte (web, testing): always ready; an ad is a dark screen for 1.5 s, then the reward. */
    public sealed class FakeAdNetwork : IAdNetwork
    {
        readonly MonoBehaviour _host;
        readonly Vector2 _screen;
        public FakeAdNetwork(MonoBehaviour host, Vector2 screen) { _host = host; _screen = screen; }
        public string Name => "fake";
        public bool Initialized { get; private set; }
        public event Action<string, string, double, string> Revenue;
#pragma warning disable CS0067   // the fake network never fails to load
        public event Action<string, string> LoadFailed;
#pragma warning restore CS0067
        public void Init(Action<string> attStatus) { Initialized = true; attStatus?.Invoke("not_applicable"); }
        public bool IsReady(bool rewarded) => true;
        public void ShowDebugger() => Debug.Log("[ads] fake network: no debugger");
        public void ShowPrivacyOptions() => Debug.Log("[ads] fake network: no privacy options");
        public string Describe() => "sahte ağ (web testi)";

        public void Show(bool rewarded, string placement, Action<AdResult, string> done) => _host.StartCoroutine(Run(rewarded, placement, done));

        IEnumerator Run(bool rewarded, string placement, Action<AdResult, string> done)
        {
            var root = new GameObject("fake ad").transform;
            var cam = Camera.main;
            if (cam != null)
            {
                root.SetParent(cam.transform, false);
                float k = cam.orthographicSize / (_screen.y / 2);
                root.localScale = new Vector3(k, k, 1);
                root.localPosition = new Vector3(-_screen.x / 2 * k, _screen.y / 2 * k, 5);
            }
            ShapeView.Create(root, "shade", _screen * 1.2f, 0, 9000).Radius(0).Fill(Draw.Rgba(10, 10, 14, .96f)).transform.localPosition = Draw.W(_screen / 2);
            var t = TextView.Create(root, "label", (rewarded ? "Ödüllü reklam" : "Geçiş reklamı") + "\n(test)\n" + placement, 26, Vector4.one, true, order: 9001);
            t.transform.localPosition = Draw.W(_screen / 2);
            yield return new WaitForSecondsRealtime(1.5f);
            UnityEngine.Object.Destroy(root.gameObject);
            Revenue?.Invoke(placement, "fake", 0, "Unknown");
            done(rewarded ? AdResult.Rewarded : AdResult.Closed, null);
        }
    }
}
