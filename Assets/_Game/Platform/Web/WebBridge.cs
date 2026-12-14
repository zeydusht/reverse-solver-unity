using System;
using System.Runtime.InteropServices;
using ReverseSolver.Core;
using ReverseSolver.Presentation;
using UnityEngine;

namespace ReverseSolver.Platform
{
    /* C# side of WebBridge.jslib. Outside a web player the calls fall back to
       harmless defaults, so callers never need their own platform checks. */
    public static class WebBridge
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        [DllImport("__Internal")] static extern void RS_BootReport(string message);
        [DllImport("__Internal")] static extern string RS_Query(string name);
        [DllImport("__Internal")] static extern float RS_PixelRatio();
        [DllImport("__Internal")] static extern float RS_SafeInset(int side);
        [DllImport("__Internal")] static extern void RS_AskName(string obj, string method);
        [DllImport("__Internal")] static extern void RS_PlayIntro(string parts, string wake, string skip, string ending, int sound, string obj, string method);
        [DllImport("__Internal")] static extern void RS_WatchVisibility(string obj, string method);
        [DllImport("__Internal")] static extern void RS_SetLang(string code);
        [DllImport("__Internal")] static extern string RS_App(string field);
        [DllImport("__Internal")] static extern string RS_TestQuery(string name);
        [DllImport("__Internal")] static extern int RS_DeviceTurkish();
        public const bool InBrowser = true;
#else
        static void RS_BootReport(string message) => Debug.Log("[boot] " + message);
        static string RS_Query(string name) => null;
        static float RS_PixelRatio() => 1f;
        static float RS_SafeInset(int side) => 0f;
        static void RS_AskName(string obj, string method) { }
        static void RS_PlayIntro(string parts, string wake, string skip, string ending, int sound, string obj, string method) { }
        static void RS_WatchVisibility(string obj, string method) { }
        static void RS_SetLang(string code) { }
        static string RS_App(string field) => "";
        static string RS_TestQuery(string name) => null;
        static int RS_DeviceTurkish() => 0;
        public const bool InBrowser = false;
#endif

        public static void BootReport(string message) => RS_BootReport(message);
        public static string Query(string name) => RS_Query(name);
        public static float PixelRatio => RS_PixelRatio();
        public static float SafeInset(int side) => RS_SafeInset(side);
        public static void AskName(string obj, string method) => RS_AskName(obj, method);
        public static void PlayIntro(string parts, string wake, string skip, string ending, bool sound, string obj, string method) =>
            RS_PlayIntro(parts, wake, skip, ending, sound ? 1 : 0, obj, method);
        public static void WatchVisibility(string obj, string method) => RS_WatchVisibility(obj, method);
        public static void SetLang(string code) => RS_SetLang(code);
        /* PM_142: the page's window.rsApp field ("mode", "surum"), "" when none. */
        public static string App(string field) => RS_App(field) ?? "";
        /* PM_142: window.rsTest's value (a test tool's, never the link's), or null. */
        public static string TestQuery(string name) => RS_TestQuery(name);
        public static bool DeviceTurkish => RS_DeviceTurkish() == 1;
    }

    /* The page as Presentation sees it, installed before the first scene loads.
       PM_142: oyna/ (window.rsApp.mode "oyna", Tools/oyna_yayin.js) is the iOS store app on the web (NativeHost's
       twin): cohort sl1w and no link flags (the link is never read; only a test tool's window.rsTest), no story film,
       the phone's language until the player picks one, the app's own levels with live/'s settings and paintings,
       app_version web-oyna-<surum>. Every other folder is the web build as before. */
    public sealed class WebHost : IHost
    {
        readonly IKeyValueStore _store = new PlayerPrefsStore();
        Action<string> _nameDone;
        Action<string> _introEvents;
        public const string OynaCohort = "sl1w";
        readonly bool _oyna;

        WebHost(bool oyna) { _oyna = oyna; }

        public string Query(string name) => !_oyna ? WebBridge.Query(name) : name == "c" ? OynaCohort : WebBridge.TestQuery(name);
        public float PixelRatio => WebBridge.PixelRatio;
        public Vector4 SafeInsets => new Vector4(WebBridge.SafeInset(0), WebBridge.SafeInset(1),
                                                 WebBridge.SafeInset(2), WebBridge.SafeInset(3));
        public void ReportBoot(string message) => WebBridge.BootReport(message);

        public IKeyValueStore Store => _store;
        public ITelemetryTransport Transport => WebTransport.Instance;
        public string SupabaseUrl => TelemetrySettings.SupabaseUrl;
        public string AnonKey => TelemetrySettings.AnonKey;
        public bool SendEnabled => TelemetrySettings.SendEnabled;

        /* Unity's WebGL player takes every key on the page by default (captureAllKeyboardInput),
           so a computer keyboard could not type into the name gate. Off while the gate is open,
           back on when the name arrives. The iPhone keyboard is the browser's own and unaffected. */
        public void AskName(Action<string> done)
        {
            _nameDone = done;
#if UNITY_WEBGL && !UNITY_EDITOR
            WebGLInput.captureAllKeyboardInput = false;
#endif
            WebBridge.AskName(Receiver.Name, nameof(Receiver.OnPlayerName));
        }

        public void PlayIntro(string parts, string wake, string skip, string ending, bool sound, Action<string> events)
        {
            if (!WebBridge.InBrowser || _oyna) { events("done"); return; }   // PM_142: oyna/ has no film, as the app
            _introEvents = events;
            WebBridge.PlayIntro(parts, wake, skip, ending, sound, Receiver.Name, nameof(Receiver.OnIntroEvent));
        }

        internal void IntroEvent(string value)
        {
            var callback = _introEvents;
            if (value == "done") _introEvents = null;
            callback?.Invoke(value);
        }

        public event Action<bool> VisibilityChanged;

        internal void NameAnswered(string name)
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            WebGLInput.captureAllKeyboardInput = true;
#endif
            var d = _nameDone; _nameDone = null; d?.Invoke(LaunchPlan.NormalizePlayerName(name));
        }
        internal void Visibility(bool visible) => VisibilityChanged?.Invoke(visible);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Install()
        {
            if (!WebBridge.InBrowser) return;
            bool oyna = WebBridge.App("mode") == "oyna";
            if (oyna) InstallOyna();
            var host = new WebHost(oyna);
            Host.Current = host;
            Receiver.Create(host);
            WebBridge.WatchVisibility(Receiver.Name, nameof(Receiver.OnVisibility));
        }

        /* PM_142: what NativeHost.Install does for the app, on the web: the phone's language until the player picks one,
           no story button, the store build's rules (WebStore142: AdKeys "store", the app's own levels, live/), the version. */
        static void InstallOyna()
        {
            if (!PlayerPrefs.HasKey("rs_lang")) { PlayerPrefs.SetString("rs_lang", WebBridge.DeviceTurkish ? "tr" : "en"); PlayerPrefs.Save(); }
            MenuSettings.ShowStory = false;
            WebStore142.On = true;
            WebStore142.Surum = WebBridge.App("surum");
            DeviceInfo.VersionLabel = BuildStamp.OynaLabel(WebStore142.Surum);
            Debug.Log($"[oyna] iOS yolu: kohort {OynaCohort}, dil {PlayerPrefs.GetString("rs_lang", "")}, sürüm {BuildStamp.OynaVersion(WebStore142.Surum)}");
        }

        /* Target of the page's SendMessage calls. */
        sealed class Receiver : MonoBehaviour
        {
            public const string Name = "RSWebHost";
            WebHost _host;

            public static void Create(WebHost host)
            {
                var go = new GameObject(Name);
                DontDestroyOnLoad(go);
                go.AddComponent<Receiver>()._host = host;
            }

#if UNITY_WEBGL && !UNITY_EDITOR
            void OnEnable() { Lang.Changed += SyncLanguage; SyncLanguage(); }
            void OnDisable() => Lang.Changed -= SyncLanguage;
            void SyncLanguage() => WebBridge.SetLang(Lang.Tr ? "tr" : "en");
#endif

            public void OnPlayerName(string name) => _host.NameAnswered(name);
            public void OnIntroEvent(string value) => _host.IntroEvent(value);
            public void OnVisibility(string state) => _host.Visibility(state != "hidden");
        }
    }
}
