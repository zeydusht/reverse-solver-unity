using UnityEngine;

namespace ReverseSolver.Presentation
{
    /* PM_139 §4 (TestFlight 14: the session's first tab switch 43 ms, the next ones 17-22 ms, with no code of the game's
       in the frame): the pages are built ahead, out of the screen, so the first switch was each page's first draw (its
       pictures to the GPU, its shaders' first use). Each page built ahead is now drawn once in a quiet menu frame, out
       of sight: at its place on the screen inside a sorting group at -32000, under the menu's painting; the next frame
       it goes back. One page every other frame, never in a transition's window, a press or the .5 s after one.
       &sekmeisinma=0: off (the before measurement). The frame where a page shows for the first time is marked in the
       perf row's "top" ("ilk:sayfaN"), the warm-up's too ("isinma:sayfaN"). */
    public sealed partial class GameRoot
    {
        readonly Transform[] _pageDrawn139 = new Transform[4];   // the page drawn once (a page built again is a new one)
        int _warmPage139 = -1;
        UnityEngine.Rendering.SortingGroup _warmGroup139;
        public const float WarmQuiet139 = .5f;
        public int PagesWarmed139 { get; private set; }

        static bool TabWarmOn139 => Host.Current == null || Host.Current.Query("sekmeisinma") != "0";

        /* A new set of pages (BuildPages88): none drawn yet. */
        void ResetPages139()
        {
            for (int i = 0; i < 4; i++) _pageDrawn139[i] = null;
            _warmPage139 = -1; _warmGroup139 = null;
        }

        void TickWarmPages139()
        {
            if (!PagesOn) return;
            if (_warmPage139 >= 0)
            {
                // last frame's page back where it lives
                int i = _warmPage139; _warmPage139 = -1;
                if (_page[i] != null) _page[i].localPosition = Draw.W(i * _screen.x, 0);
                if (_warmGroup139 != null) { Destroy(_warmGroup139); _warmGroup139 = null; }
                return;
            }
            // the page on the screen now was drawn with the menu (or by its slide)
            for (int i = 0; i < 4; i++) if (_pageBuilt[i] && Mathf.Abs(i - _pagePos) < .001f) _pageDrawn139[i] = _page[i];
            if (!TabWarmOn139 || _mode != Mode.Menu || PagesMoving || Busy136 || _meter136.Open || _levelsMapOpen || _diving) return;
            var pointer = UnityEngine.InputSystem.Pointer.current;
            if (pointer != null && pointer.press.isPressed || Time.unscaledTime - _lastPress136 < WarmQuiet139) return;
            for (int i = 0; i < 4; i++)
            {
                if (_page[i] == null || _pageDrawn139[i] == _page[i] || !_pageBuilt[i]) continue;
                if (i == 1 && _collection != null && !_collection.Complete) continue;   // the Collection once its cards are all there
                using (Cost136.Of("u.warmtab"))
                {
                    _pageDrawn139[i] = _page[i];
                    _warmGroup139 = _page[i].gameObject.GetComponent<UnityEngine.Rendering.SortingGroup>() == null
                        ? _page[i].gameObject.AddComponent<UnityEngine.Rendering.SortingGroup>() : null;
                    if (_warmGroup139 == null) return;   // a page with its own group: left to its first switch
                    _warmGroup139.sortingOrder = -32000;   // never seen
                    _page[i].localPosition = Draw.W(_pagePos * _screen.x, 0);   // on the screen (the pages' parent is at -_pagePos)
                    _warmPage139 = i;
                    PagesWarmed139++;
                    Cost136.Mark("isinma:sayfa" + i);
                    if (Host.Current != null && Host.Current.Query("perf") == "1") Debug.Log($"[warm139] page {i} drawn out of sight");
                }
                return;
            }
        }

        /* PlacePages: a page seen for the first time in this menu (the frame marked for the perf row). */
        void MarkSeen139()
        {
            if (!PagesOn) return;
            for (int i = 0; i < 4; i++)
            {
                if (_page[i] == null || _pageDrawn139[i] == _page[i] || !_pageBuilt[i]) continue;
                if (Mathf.Abs(i - _pagePos) < .999f) { _pageDrawn139[i] = _page[i]; Cost136.Mark("ilk:sayfa" + i); }
            }
        }
    }
}
