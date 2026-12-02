using UnityEngine;

namespace ReverseSolver.Presentation
{
    /* GOREV_DEMO: in the demo, a button that appears writes where it is to the console ("[demo] tap <name> x y w h",
       points from the top left), so Tools/demo_shots.js can press it on any screen size. Nothing else uses it. */
    static class DemoTaps
    {
        public static bool On;

        public static void Mark(string what, Rect r)
        {
            if (!On) return;
            Debug.Log(System.FormattableString.Invariant($"[demo] tap {what} {r.x:0.#} {r.y:0.#} {r.width:0.#} {r.height:0.#}"));
        }
    }
}
