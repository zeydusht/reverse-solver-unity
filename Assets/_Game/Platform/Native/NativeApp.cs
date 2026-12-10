using ReverseSolver.Presentation;
using UnityEngine;
#if UNITY_IOS && !UNITY_EDITOR
using System.Runtime.InteropServices;
#endif

namespace ReverseSolver.Platform
{
    /* PM_126: Plugins/iOS/RSApp.mm for the game (DeviceInfo): TestFlight or App Store, Low Power Mode, the thermal
       state, the audio session (Ambient: the silent switch silences the game, other apps' audio goes on) and whether
       another app is playing. */
    public static class NativeApp
    {
#if UNITY_IOS && !UNITY_EDITOR
        [DllImport("__Internal")] static extern int RS_IsSandbox();
        [DllImport("__Internal")] static extern int RS_LowPower();
        [DllImport("__Internal")] static extern int RS_Thermal();
        [DllImport("__Internal")] static extern int RS_AudioAmbient();
        [DllImport("__Internal")] static extern int RS_OtherAudio();
        [DllImport("__Internal")] static extern int RS_BuildNumber();   // PM_139 §3

        static int _sandbox = -1;
        public static bool Sandbox { get { if (_sandbox < 0) _sandbox = RS_IsSandbox(); return _sandbox == 1; } }

        public static void Install(string buildNo)
        {
            DeviceInfo.Sandbox = () => Sandbox;
            DeviceInfo.LowPower = () => RS_LowPower() == 1;
            DeviceInfo.Thermal = RS_Thermal;
            DeviceInfo.OtherAudio = () => RS_OtherAudio() == 1;
            DeviceInfo.AudioAmbient = () => RS_AudioAmbient();
            // PM_139 §3: the build iOS itself says (CFBundleVersion: the CI's build_no too), else ads.json's
            int native = RS_BuildNumber();
            if (native > 0) buildNo = native.ToString();
            DeviceInfo.Build139 = string.IsNullOrEmpty(buildNo) ? null : buildNo;
            DeviceInfo.VersionLabel = string.IsNullOrEmpty(buildNo) ? Application.version : $"{Application.version} ({buildNo})";
            Debug.Log($"[app] ses oturumu Ambient: {(RS_AudioAmbient() == 1 ? "tamam" : "olmadı")}; TestFlight {Sandbox}; sürüm {DeviceInfo.VersionLabel}");
        }

        /* Back from the background: iOS may have changed the session (a call, another app); set Ambient again. */
        public static void Resume() => RS_AudioAmbient();
#else
        public static bool Sandbox => false;
        public static void Install(string buildNo) { }
        public static void Resume() { }
#endif

        /* "build_no" from Resources/ads.json (IosBuild writes it), or null. */
        public static string BuildNo()
        {
            var t = Resources.Load<TextAsset>("ads");
            if (t == null) return null;
            try
            {
                var o = ReverseSolver.Core.Json.JsonReader.Parse(t.text);
                return o.TryGet("build_no", out var n) && n.Kind == ReverseSolver.Core.Json.JsonKind.String ? n.AsString : null;
            }
            catch (ReverseSolver.Core.Json.JsonException) { return null; }
        }
    }
}
