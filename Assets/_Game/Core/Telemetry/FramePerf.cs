using System;
using ReverseSolver.Core.Json;

namespace ReverseSolver.Core
{
    /* PM_126 §18 (QA_TURU_2 §2): one `perf` row per level attempt: the frames while the level was on the screen.
         fps_avg       frames / seconds
         pct_over20ms  the share of frames longer than 20 ms (a 60 Hz frame is 16.7 ms), in percent
         max_ms        the longest frame
         low_power     Low Power Mode on at the end (iOS; false elsewhere)
         thermal       ProcessInfo.thermalState at the end: 0 nominal .. 3 critical (-1: not known)
         model         the device model (SystemInfo.deviceModel)
       Frames over a second (the app in the background, a breakpoint) are not counted. */
    public sealed class FramePerf
    {
        public int Frames { get; private set; }
        public int Over20 { get; private set; }
        public double Seconds { get; private set; }
        public double MaxMs { get; private set; }

        public void Reset() { Frames = Over20 = 0; Seconds = MaxMs = 0; }

        public void Add(double dt)
        {
            if (dt <= 0 || dt > 1) return;
            Frames++; Seconds += dt;
            double ms = dt * 1000;
            if (ms > 20) Over20++;
            if (ms > MaxMs) MaxMs = ms;
        }

        public bool Enough => Frames >= 30;
        public double FpsAvg => Seconds > 0 ? Frames / Seconds : 0;
        public double PctOver20 => Frames > 0 ? 100.0 * Over20 / Frames : 0;

        public string Json(bool lowPower, int thermal, string model) => new JsonWriter().BeginObject()
            .Field("fps_avg", Math.Round(FpsAvg, 1)).Field("pct_over20ms", Math.Round(PctOver20, 1)).Field("max_ms", (int)Math.Round(MaxMs))
            .Field("low_power", lowPower).Field("thermal", thermal).Field("model", model ?? "").EndObject().ToString();
    }
}
