using System;

namespace ReverseSolver.Presentation
{
    /* PM_126: what the phone tells the game (the iOS app sets these in NativeHost; the web and the editor keep the
       defaults). Presentation cannot see the Platform assembly, so the platform fills these in. */
    public static class DeviceInfo
    {
        public static Func<bool> Sandbox = () => false;        // TestFlight install (QA_TURU_2 §1)
        public static Func<bool> LowPower = () => false;       // Low Power Mode (perf rows)
        public static Func<int> Thermal = () => -1;            // 0 nominal .. 3 critical; -1 unknown (perf rows)
        public static Func<bool> OtherAudio = () => false;     // another app is playing (PM_126 §13: no game music then)
        /* The audio session back to Ambient (after an ad: the ad SDK may switch it to Playback, which ignores the
           silent switch). */
        public static Action AudioAmbient = () => { };
        /* The version line under Settings: the web's build stamp; the app's "1.0.0 (12)" (PM_126 §19). */
        public static string VersionLabel = BuildStamp.Value;
        /* PM_139 §3: the app's build number (CFBundleVersion, NativeApp), for app_version; null on the web. */
        public static string Build139;
    }
}
