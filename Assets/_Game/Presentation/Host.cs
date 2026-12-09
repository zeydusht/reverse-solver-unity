using System;
using System.Collections.Generic;
using ReverseSolver.Core;
using UnityEngine;

namespace ReverseSolver.Presentation
{
    /* What the page around the game provides. The web platform layer replaces
       the editor defaults at startup (Platform.WebHost); Presentation never
       depends on Platform directly. */
    public interface IHost
    {
        /* URL query parameter, or null. */
        string Query(string name);
        /* Device pixels per point the canvas renders at (capped at 2 by the template). */
        float PixelRatio { get; }
        /* Safe-area insets in points: x left, y top, z right, w bottom. */
        Vector4 SafeInsets { get; }
        /* Load-time panel (?debug=1). */
        void ReportBoot(string message);

        /* Saved data between visits. */
        IKeyValueStore Store { get; }

        /* Telemetry: transport (null = no network at all), endpoint and the
           build's send switch. */
        ITelemetryTransport Transport { get; }
        string SupabaseUrl { get; }
        string AnonKey { get; }
        bool SendEnabled { get; }

        /* Asks the player's name (web name gate); answer arrives through done. */
        void AskName(Action<string> done);
        /* The story's film (parts "AB": the opening, "C": the ending); its events through `events`, "done" last.
           PM_88 §2: parts "" says this visit has no opening (the page's own film, if it started one, ends). */
        void PlayIntro(string parts, string wake, string skip, string ending, bool sound, Action<string> events);

        /* Page hidden / shown (tab switch, app switch, closing). */
        event Action<bool> VisibilityChanged;
    }

    /* PM_72: the &test=1 link. Reads the device's save (name, settings) but keeps every write in memory, so test
       progress never reaches the normal save, and sends nothing (no telemetry rows from test play). */
    public sealed class TestHost : IHost
    {
        public readonly IHost Inner;
        /* PM_136 §1.1: &perfkayit=1 keeps the device's own store (Save really writes), so the transition measurement on a
           test link pays what a player pays; with &yakala=1 the sends run too, caught by the tester in the browser. */
        public TestHost(IHost inner) { Inner = inner; Store = inner.Query("perfkayit") == "1" ? inner.Store : new OverlayStore(inner.Store); }
        public string Query(string name) => Inner.Query(name);
        public float PixelRatio => Inner.PixelRatio;
        public Vector4 SafeInsets => Inner.SafeInsets;
        public void ReportBoot(string message) => Inner.ReportBoot(message);
        public IKeyValueStore Store { get; }
        /* PM_135 §6: &yakala=1 lets the test link send, for the local end-to-end check only, where the tester catches
           every Supabase request in the browser and answers it itself (nothing reaches the server). */
        bool Catch135 => Inner.Query("yakala") == "1";
        public ITelemetryTransport Transport => Catch135 ? Inner.Transport : null;
        public string SupabaseUrl => Catch135 ? Inner.SupabaseUrl : null;
        public string AnonKey => Catch135 ? Inner.AnonKey : null;
        public bool SendEnabled => Catch135 && Inner.SendEnabled;
        public void AskName(Action<string> done) => Inner.AskName(done);
        public void PlayIntro(string parts, string wake, string skip, string ending, bool sound, Action<string> events) =>
            Inner.PlayIntro(parts, wake, skip, ending, sound, events);
        public event Action<bool> VisibilityChanged { add => Inner.VisibilityChanged += value; remove => Inner.VisibilityChanged -= value; }

        public sealed class OverlayStore : IKeyValueStore
        {
            readonly IKeyValueStore _base;
            readonly System.Collections.Generic.Dictionary<string, string> _own = new System.Collections.Generic.Dictionary<string, string>();
            public OverlayStore(IKeyValueStore inner) { _base = inner; }
            public string Get(string key) => _own.TryGetValue(key, out var v) ? v : _base.Get(key);
            public void Set(string key, string value) => _own[key] = value;
            public void Delete(string key) => _own[key] = null;
            public void Save() { }
        }
    }

    public static class Host
    {
        public static IHost Current { get; set; } = new EditorHost();

        public static bool Debug => Current.Query("debug") == "1";

        /* Editor and standalone: no page and no network. Debug is on so the
           overlay shows while developing. */
        sealed class EditorHost : IHost
        {
            readonly IKeyValueStore _store = new PlayerPrefsStore();
            public string Query(string name) => name == "debug" ? "1" : null;
            public float PixelRatio => 1f;
            public Vector4 SafeInsets
            {
                get
                {
                    var s = Screen.safeArea;
                    return new Vector4(s.xMin, Screen.height - s.yMax, Screen.width - s.xMax, s.yMin);
                }
            }
            public void ReportBoot(string message) => UnityEngine.Debug.Log("[boot] " + message);
            public IKeyValueStore Store => _store;
            public ITelemetryTransport Transport => null;
            public string SupabaseUrl => null;
            public string AnonKey => null;
            public bool SendEnabled => false;
            public void AskName(Action<string> done) => done("editor");
            public void PlayIntro(string parts, string wake, string skip, string ending, bool sound, Action<string> events) => events("done");
            public event Action<bool> VisibilityChanged { add { } remove { } }
        }
    }

    /* PlayerPrefs as the key-value store; on the web Unity keeps it in
       IndexedDB, and Save() flushes it there. */
    public sealed class PlayerPrefsStore : IKeyValueStore
    {
        public string Get(string key) => Held.TryGetValue(key, out var v) ? v : PlayerPrefs.HasKey(key) ? PlayerPrefs.GetString(key) : null;
        public void Set(string key, string value)
        {
            if (!HoldOn138) { using (Cost136.Of("prefs.set")) PlayerPrefs.SetString(key, value); return; }
            if (!Held.ContainsKey(key)) HeldOrder.Add(key);
            Held[key] = value;
        }
        public void Delete(string key) { if (Held.Remove(key)) HeldOrder.Remove(key); PlayerPrefs.DeleteKey(key); }

        /* PM_138 §1 (iPhone: "prefs.set x5" in the level's start frame): a value set is kept here (every Get sees it at
           once) and goes into PlayerPrefs with the write below: the last value of each key, in the order they were first
           set, at the end of a frame with no transition on screen (at most MaxWait s later), or at once when hidden,
           paused or quitting. &prefs138=0: into PlayerPrefs at once, as before. */
        public static bool HoldOn138 = true;
        static readonly System.Collections.Generic.Dictionary<string, string> Held = new System.Collections.Generic.Dictionary<string, string>();
        static readonly System.Collections.Generic.List<string> HeldOrder = new System.Collections.Generic.List<string>();
        public static int HeldCount => Held.Count;
        public static int SetsWritten { get; private set; }   // PlayerPrefs.SetString calls made by the write (tests)
        /* PM_136 §1.3: the values are in PlayerPrefs at once (every Get sees them); the write to disk (iOS: the
           plist, web: IndexedDB) is one per frame at its end, and while a transition is on screen it waits for its
           end (at most MaxWait s). Hidden, paused or quitting: written at once (GameRoot.OnVisibility/OnApplicationQuit). */
        public void Save() { Pending = true; Asked++; }

        public const float MaxWait = 4f;
        public static bool Pending { get; private set; }
        public static int Asked { get; private set; }   // Save calls (tests, the [gecis] line)
        public static int Written { get; private set; }
        static float _pendingSince = -1;

        /* The end of every frame: `busy` while a transition is on screen. */
        public static void EndOfFrame(bool busy, float now)
        {
            if (!Pending && Held.Count == 0) { _pendingSince = -1; return; }
            if (_pendingSince < 0) _pendingSince = now;
            if (busy && now - _pendingSince < MaxWait) return;
            Flush();
        }

        public static void Flush()
        {
            if (Held.Count > 0)
                using (Cost136.Of("prefs.set"))
                {
                    foreach (var key in HeldOrder) { PlayerPrefs.SetString(key, Held[key]); SetsWritten++; }
                    Held.Clear(); HeldOrder.Clear();
                }
            if (!Pending) { _pendingSince = -1; return; }
            Pending = false; _pendingSince = -1; Written++;
            using (Cost136.Of("prefs.save")) PlayerPrefs.Save();
        }
    }
}
