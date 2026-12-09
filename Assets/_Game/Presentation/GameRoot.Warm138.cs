using UnityEngine;

namespace ReverseSolver.Presentation
{
    /* PM_138 §1 (WebGL 1x, a fresh session: the first dive's tap frame 16 ms of the game's work, a later dive's 6.5 ms;
       the difference was the first run of the dive's preparation and the pressed button's first picture): the dive the
       menu's Play button would start is prepared once out of sight in a quiet frame (a level's, .1 s into a stretch with no finger,
       or the menu's .2 s into one) and thrown away in that frame. Nothing is shown, moved or heard.
       &dalisisinma138=0 (or &isinma=0): off. */
    public sealed partial class GameRoot
    {
        bool _diveWarm138;
        float _diveQuiet138 = -1;

        void TickWarmDive138()
        {
            if (_diveWarm138 || !Art.On || !Dive75.On) return;
            if (Host.Current != null && (Host.Current.Query("dalisisinma138") == "0" || Host.Current.Query("isinma") == "0")) { _diveWarm138 = true; return; }
            bool quiet;
            Screens.Menu menu = null; float shift = 0;
            if (_mode == Mode.Playing)
            {
                // the menu kept out of sight (PM_137): its world moved off, the dive's numbers taken back to its place
                var kept = _keep137;
                if (kept == null || kept.Menu == null || kept.World == null) return;
                menu = kept.Menu;
                shift = kept.World.position.x - (kept.World.parent != null ? kept.World.parent.position.x : 0);
                quiet = !Staging138 && WarmFrame137(ref _diveQuiet138, WarmHold137);   // a quick player leaves no .5 s (PM_137)
            }
            else if (_mode == Mode.Menu)
            {
                if (_menu == null) return;
                bool still = !Busy136 && !_meter136.Open && !_diving && Time.unscaledTime - _lastPress136 > .25f;
                if (!still) _diveQuiet138 = -1;
                else if (_diveQuiet138 < 0) _diveQuiet138 = Time.unscaledTime;
                quiet = still && Time.unscaledTime - _diveQuiet138 >= .2f;
            }
            else { _diveQuiet138 = -1; return; }
            if (!quiet) return;
            _diveWarm138 = true;
            using (Cost136.Of("warm.dive"))
            {
                double t0 = Cost136.Ms;
                Dive75.Setup setup = null; string error = null;
                try { setup = MenuDiveSetup138(MenuNext82(), false, menu, shift); if (setup != null) Dive75.Warm138(setup); }
                catch (System.Exception e) { error = e.GetType().Name; }   // a warm-up never stops the frame
                if (PerfOn) Debug.Log($"[warm138] dive {(error != null ? "failed " + error : setup != null ? "prepared" : $"no menu dive (bg {menu?.Background != null}, picture {menu?.PaintingTexture != null}, board {_board?.Image != null}, lessons {_p21Lessons})")} in {Cost136.Ms - t0:0.0} ms ({_mode}, shift {shift:0})");
            }
        }
    }
}
