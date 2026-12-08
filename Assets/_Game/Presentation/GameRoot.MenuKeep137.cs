using System.Collections.Generic;
using ReverseSolver.Core;
using UnityEngine;

namespace ReverseSolver.Presentation
{
    /* PM_137 §2 (the criterion: 0 frames over 20 ms at 1x on win a new level -> menu, the session's first menu,
       quit/lose -> menu): the menu is no longer built again on each return. Left for a level, its world stays as it
       is, out of the camera's sight (moved far off, still active: re-enabling hundreds of objects and their texts would
       cost what building them did); back in it, only what changed is redrawn in place: the Play button, the gold, the
       name, the painting, the gift, the Collection's changed cards, the Jiggles and Trophies pages when their numbers
       changed (built again after the transition, as before). A visit that starts in a level builds its first menu the
       same way, out of sight, in the level's first layout, and its other pages a slice at a time in the level's quiet
       frames. &menucanli=0: the menu built anew on each return (PM_136). */
    public sealed partial class GameRoot
    {
        public static bool Keep137 = true;
        static readonly Vector3 KeptAt137 = new Vector3(-100000, 0, 0);
        bool Keep137On => Keep137 && Art.On && (Host.Current == null || Host.Current.Query("menucanli") != "0");

        sealed class MenuKeep137
        {
            public Transform World;
            public Screens.Menu Menu;
            public MenuTabs Tabs;
            public Transform Pages;
            public readonly Transform[] Page = new Transform[4];
            public readonly bool[] Built = new bool[4];
            public CollectionScreen Collection;
            public JigglesScreen Jiggles;
            public AchievementsScreen Achievements;
            public Vector4 PageSafe, HomeSafe;
            public float PageBottom;
            public Transform GiftView;
            public Rect Gift;
            public int GiftCoins, Badge, Lang;
            public MenuTab Tab;
            public MenuFade137 Fade;
            public Vector2 Screen;
            public Vector4 Safe;
            public LevelSet Set;
            public string Home, Jiggled, Trophies;
            public bool Prebuilt;
        }
        MenuKeep137 _keep137;
        MenuFade137 _menuFade137;   // the dive's fade of the menu's controls (DiveFromMenu75)
        int _badge137;
        bool _prebuild137;

        /* The dive's fade (MenuFader): the menu's sprites, texts and shapes at their own alpha times a. Kept with the
           menu, its texts come back a few at a time in the level's quiet frames (each one is drawn again when its alpha
           changes); what is left comes back on the return. */
        sealed class MenuFade137
        {
            readonly List<(SpriteRenderer r, float a)> _sprites = new List<(SpriteRenderer, float)>();
            readonly List<(TMPro.TMP_Text t, float a)> _texts = new List<(TMPro.TMP_Text, float)>();
            readonly List<ShapeView> _shapes = new List<ShapeView>();
            float _last = -1;
            int _back = -1;   // how many texts are back at 1 (-1: the fade is not being undone)
            public MenuFade137(Transform world, SpriteRenderer bg, SpriteRenderer painting)
            {
                foreach (var r in world.GetComponentsInChildren<SpriteRenderer>())
                    if (r != bg && r != painting) _sprites.Add((r, r.color.a));
                foreach (var t in world.GetComponentsInChildren<TMPro.TMP_Text>()) _texts.Add((t, t.alpha));
                foreach (var s in world.GetComponentsInChildren<ShapeView>()) _shapes.Add(s);
            }
            public void Set(float a)
            {
                if (Mathf.Approximately(a, _last)) return;
                _last = a; _back = -1;
                foreach (var (r, a0) in _sprites) if (r != null) { var c = r.color; c.a = a0 * a; r.color = c; }
                foreach (var (t, a0) in _texts) if (t != null) t.alpha = a0 * a;
                foreach (var s in _shapes) if (s != null) s.Alpha(a);
            }
            public bool Back => _last >= 1 || _back >= _texts.Count;
            /* Back to 1 within about ms (the sprites and shapes at once: cheap; then the texts in order). */
            public void BackSome(double ms)
            {
                if (Back) return;
                var clock = System.Diagnostics.Stopwatch.StartNew();
                if (_back < 0)
                {
                    foreach (var (r, a0) in _sprites) if (r != null) { var c = r.color; c.a = a0; r.color = c; }
                    foreach (var s in _shapes) if (s != null) s.Alpha(1);
                    _back = 0;
                }
                while (_back < _texts.Count && clock.Elapsed.TotalMilliseconds < ms)
                {
                    var (t, a0) = _texts[_back++];
                    if (t != null) { t.alpha = a0; if (t.gameObject.activeInHierarchy) t.ForceMeshUpdate(); }
                }
                if (_back >= _texts.Count) _last = 1;
            }
            public void BackAll() { BackSome(double.MaxValue); _last = 1; }
        }

        /* The menu now on screen can be kept (from Build, leaving it for a level). */
        bool CanKeep137() => Keep137On && _world != null && _menu != null && _menu.Keeps137 && _pages != null && _tabs != null &&
                             !_levelsMapOpen && _levelsMap == null && _card == null && _menuSettings == null && _paintingDetail == null &&
                             _profileCard == null && _continuePanel == null && _pageBuilt[0];

        string HomeSig137() => Art.AvatarIndex + "|" + _newArt + "|" + (_testMode || !_p21Lessons) + "|" + _showSet + "|" + _paintSet + "|" + Dive75.Orbit;
        string JiggledSig137() => SavedJiggles().ToString();
        string TrophiesSig137()
        {
            var sb = new System.Text.StringBuilder();
            foreach (var a in CurrentAchievements()) sb.Append(a.Value).Append('/').Append(a.Target).Append(',');
            return sb.ToString();
        }

        /* The menu's world out of sight and its parts put aside (the fields empty: a level is played). */
        void Stash137(bool prebuilt = false)
        {
            if (_keep137 != null && _keep137.World != _world) Drop137();
            var k = new MenuKeep137
            {
                World = _world, Menu = _menu, Tabs = _tabs, Pages = _pages, Collection = _collection, Jiggles = _jiggles, Achievements = _achievements,
                PageSafe = _pageSafe, HomeSafe = _homeSafe88, PageBottom = _pageBottom, GiftView = _giftView82, Gift = _gift82,
                GiftCoins = Live.Config != null ? Live.Config.R4Coins : 0, Badge = _badge137, Lang = Lang.Revision, Tab = _tab,
                Fade = _menuFade137, Screen = _screen, Safe = _safe, Set = _set, Home = HomeSig137(), Prebuilt = prebuilt,
            };
            for (int i = 0; i < 4; i++) { k.Page[i] = _page[i]; k.Built[i] = _pageBuilt[i]; _page[i] = null; _pageBuilt[i] = false; }
            k.Jiggled = k.Built[2] ? JiggledSig137() : null;
            k.Trophies = k.Built[3] ? TrophiesSig137() : null;
            _world.localPosition = KeptAt137;
            _world.name = "World (menu kept)";
            if (_menu.Root != null) _menu.Root.name = "Menu (kept)";
            if (_collection != null) { _collection.Scroll.Hold137 = true; _collection.ReshowFrom137 = 0; }
            _giftView82 = null; _gift82 = default; _menuFade137 = null; _cardsHurry136 = false;
            _keep137 = k;
            Mem137(prebuilt ? "prebuilt" : "kept");
        }

        bool Fits137(MenuKeep137 k) => k != null && k.World != null && k.Menu != null && k.Menu.Root != null && k.Tabs != null && k.Pages != null &&
                                       Keep137On && !_levelsMapOpen && k.Screen == _screen && k.Safe == _safe && k.Lang == Lang.Revision &&
                                       ReferenceEquals(k.Set, _set) && k.Built[0];

        void Drop137()
        {
            var k = _keep137;
            _keep137 = null;
            if (k?.World != null && k.World != _world) DestroySoon136(k.World.gameObject);
        }

        /* From Build (menu mode, the stash fits): the kept world is the menu again; what changed is redrawn. */
        void Restore137(int badge)
        {
            var clock = System.Diagnostics.Stopwatch.StartNew();
            var k = _keep137;
            _keep137 = null;
            _menu = k.Menu; _tabs = k.Tabs; _pages = k.Pages;
            _collection = k.Collection; _jiggles = k.Jiggles; _achievements = k.Achievements;
            for (int i = 0; i < 4; i++) { _page[i] = k.Page[i]; _pageBuilt[i] = k.Built[i]; }
            _pageSafe = k.PageSafe; _homeSafe88 = k.HomeSafe; _pageBottom = k.PageBottom;
            _giftView82 = k.GiftView; _gift82 = k.Gift;
            _world.localPosition = Vector3.zero;
            _world.name = "World";
            _menu.Root.name = "Menu";
            k.Fade?.BackAll();
            _menu.ShowRoom137();
            _menu.Unpress137();
            // the bar: its trophies' badge (it only hides; a new badge needs the bar again)
            if (badge > 0 && badge != k.Badge)
            {
                Destroy(_tabs.Root.gameObject);
                _tabs = new MenuTabs(_world, _screen, _safe, _tab, BarOrder + 100, badge);
            }
            else
            {
                if (badge <= 0) _tabs.SetBadge(0);
                if (k.Tab != _tab) _tabs.Select((int)_tab);
            }
            _badge137 = badge;
            _pageAnim = _swipe = false; MenuTabs.Sliding = false;
            _pagePos = (int)_tab; PlacePages();
            double ms0 = clock.Elapsed.TotalMilliseconds;
            RefreshHome137(k);
            double ms1 = clock.Elapsed.TotalMilliseconds;
            // the Collection's cards (their state, their pictures: 4-5 ms) when it is shown or the return's window is over
            // (TickCards137), not in the return's frame
            int cards = 0;
            if (_collection != null && _tab == MenuTab.Collection) { _collection.Scroll.Hold137 = false; cards = _collection.Refresh137(); }
            else _cardsLater137 = _collection != null;
            double ms2 = clock.Elapsed.TotalMilliseconds;
            RefreshPage137(2, k.Jiggled, JiggledSig137());
            RefreshPage137(3, k.Trophies, TrophiesSig137());
            if (!_pageBuilt[(int)_tab]) BuildPage88((int)_tab, true);
            _pageBuildAt = Time.unscaledTime + .6f;
            _menuWarm136 = true;
            if (PerfOn || PageLog || QaLog135)
                Debug.Log($"[keep137] menu back ({(k.Prebuilt ? "built ahead" : "kept")}): {clock.Elapsed.TotalMilliseconds:0.0} ms (world {ms0:0.0}, home {ms1 - ms0:0.0}, cards {ms2 - ms1:0.0}: {cards} built again)");
        }

        /* The Home page: its Play button, gold, name, painting and gift as the menu would build them now. */
        void RefreshHome137(MenuKeep137 k)
        {
            if (k.Home != HomeSig137() || !_menu.Keeps137)
            {
                // something the page is built from changed (the avatar ...): the page again, as before
                Destroy(_menu.Root.gameObject);
                _menu = null; _giftView82 = null; _gift82 = default;
                _pageBuilt[0] = false;
                BuildPage88(0, true);
                return;
            }
            int next = MenuNext82();
            var lv = _set.Levels[next];
            _menu.SetPlay137(_p21Flow ? _progress.Next() + 1 : lv.Number, lv.Hard, lv.Role == "veryhard", _showSet ? "Demo" : null);
            _menu.SetCoins137(_save.Coins);
            _menu.SetPlayer(_save.Player);
            if (_paintSet && _newArt)
            {
                var menu = _menu;
                var pic = _images.Get(ImageOf(next), t => { if (_menu == menu && t != null && t != menu.PaintingTexture) menu.SetPainting(t); });
                if (pic != null && pic != _menu.PaintingTexture) _menu.SetPainting(pic);
            }
            // the gift (PM_82 R4): kept while it is still offered (the visit's offer written, as a new menu would)
            bool can = Ads.CanOffer(AdPlacement.R4Gift, true);
            int coins = Live.Config != null ? Live.Config.R4Coins : 0;
            if (_giftView82 != null && (!can || coins != k.GiftCoins)) { Destroy(_giftView82.gameObject); _giftView82 = null; _gift82 = default; }
            if (_giftView82 != null) Ads.Offered(AdPlacement.R4Gift, _menuVisit118);
            else if (can) BuildGift82();
        }

        /* A page whose numbers changed (a Jiggle saved, a trophy's progress): built again; the one shown now at once,
           the others after the transition (TickPages88). */
        void RefreshPage137(int i, string was, string now)
        {
            if (!_pageBuilt[i] || was == now || _page[i] == null) return;
            for (int c = _page[i].childCount - 1; c >= 0; c--) Destroy(_page[i].GetChild(c).gameObject);
            _pageBuilt[i] = false;
            if (i == 2) _jiggles = null; else _achievements = null;
            if ((int)_tab == i) BuildPage88(i, true);
        }

        /* A visit that starts in a level (a link, a new player after the story): its first menu built now, out of sight
           (the level's first layout, a frame no one sees move), Home only; the other pages in the level's quiet frames. */
        bool PrebuildMenu137()
        {
            // (build 1 also refused Dive75.Orbit, on by default: the menu's room is built by HomeExtras like any menu's)
            if (!Keep137On || _keep137 != null || _menu != null || _pages != null || _mode != Mode.Playing || _world == null ||
                _set == null || _progress == null || _save == null || _levelsMapOpen)
            {
                if (PerfOn) Debug.Log($"[keep137] no first menu out of sight: on {Keep137On}, kept {_keep137 != null}, menu {_menu != null}, pages {_pages != null}, mode {_mode}, map {_levelsMapOpen}");
                return false;
            }
            var clock = System.Diagnostics.Stopwatch.StartNew();
            var level = _world;
            bool ok = false;
            _world = new GameObject("World").transform;
            _world.localPosition = KeptAt137;
            try
            {
                using (Cost136.Of("keep.prebuild"))
                {
                    Background();
                    var menuSafe = _safe; menuSafe.y += 4;
                    int completed = Achievements.Completed(CurrentAchievements());
                    int.TryParse(Host.Current.Store.Get("rs_ach_seen"), out int seen);
                    int badge = _tab == MenuTab.Trophies ? 0 : Mathf.Max(0, completed - seen);
                    _tabs = new MenuTabs(_world, _screen, _safe, _tab, BarOrder + 100, badge);
                    _badge137 = badge;
                    float bottom = _tabs.Top - 28;
                    var pageSafe = menuSafe;
                    menuSafe.w = _screen.y - _tabs.Top;
                    _prebuild137 = true;
                    BuildPages88(pageSafe, menuSafe, bottom, build: false);
                    BuildPage88(0, true);
                    ok = _menu != null && _menu.Keeps137;
                    if (ok) Stash137(prebuilt: true);
                }
            }
            catch (System.Exception e) { Debug.LogWarning("[keep137] " + e.Message); ok = false; }
            finally
            {
                _prebuild137 = false;
                if (!ok && _world != null) DestroySoon136(_world.gameObject);
                _world = level;
                _menu = null; _tabs = null; _pages = null; _collection = null; _jiggles = null; _achievements = null;
                _giftView82 = null; _gift82 = default; _menuFade137 = null;
                for (int i = 0; i < 4; i++) { _page[i] = null; _pageBuilt[i] = false; }
            }
            if (ok) _menuWarm136 = true;
            if (PerfOn || PageLog || QaLog135) Debug.Log($"[keep137] first menu built out of sight: {clock.Elapsed.TotalMilliseconds:0.0} ms ({(ok ? "kept" : "not kept")})");
            return ok;
        }

        /* Each frame (a level being played): the kept menu's unfinished work in the level's quiet frames, after the win
           screen's pictures: its texts back from the dive's fade, then its pages not built yet (the Collection a slice
           of 3 ms a frame, the others one a frame). */
        float _keepQuiet137 = -1;
        void TickKeep137()
        {
            var k = _keep137;
            if (k == null || k.World == null || _mode != Mode.Playing) { _keepQuiet137 = -1; return; }
            // the light parts (3 ms slices, the Collection's frame) in any warm-up frame (WarmFrame137); the other pages
            // (one build each, 10-20 ms) only after 1.5 s of quiet: a tab seldom opened at once
            if (!WarmFrame137(ref _keepQuiet137, WarmHold137)) return;
            if (_winWarm136 < WinArt136.Length) return;   // the win screen's pictures first (TickWarmWin136)
            // (build 2: a page built on the win screen was a 98-109 ms frame there): the board's play only
            if (_session == null || _session.IsOver) return;
            using var cost = Cost136.Of("keep.tick");
            if (k.Fade != null && !k.Fade.Back) { k.Fade.BackSome(SliceMs136); return; }
            if (!Fits137(k)) return;
            // the Collection's page (its first build 9-20 ms in one frame): in a long quiet only (a player thinking);
            // else the menu builds it 0.6 s after it comes (PM_136)
            if (!k.Built[1]) { if (Time.unscaledTime - _keepQuiet137 >= 1.5f) WithKept137(k, () => BuildPage88(1, false)); return; }
            if (k.Collection != null && !k.Collection.Complete) { k.Collection.BuildSome(SliceMs136); return; }
            // the cards whose picture the level let go: found now, a slice a frame (it was 4-20 ms in the return's frame)
            if (k.Collection != null) k.Collection.ReshowSome137(SliceMs136);
            // (the other pages are not built here: a won level changes their counts, they were built again anyway)
        }

        /* Each menu frame (TickPages88): the kept Collection's cards brought up to date once it is shown, the pages move
           or the return's window has closed. */
        bool _cardsLater137;
        void TickCards137()
        {
            if (!_cardsLater137) return;
            if (_collection == null || _mode != Mode.Menu) { _cardsLater137 = false; return; }
            if (_tab != MenuTab.Collection && !PagesMoving && (_meter136.Open || Busy136)) return;
            _cardsLater137 = false;
            using (Cost136.Of("menu.cards137"))
            {
                _collection.Scroll.Hold137 = false;
                _collection.Refresh137();
            }
        }

        /* The kept menu's parts in the fields BuildPage88 builds into, for one call (a level is played: they are empty). */
        void WithKept137(MenuKeep137 k, System.Action build)
        {
            if (_pages != null || _menu != null) return;
            _pages = k.Pages; _pageSafe = k.PageSafe; _homeSafe88 = k.HomeSafe; _pageBottom = k.PageBottom;
            _collection = k.Collection; _jiggles = k.Jiggles; _achievements = k.Achievements;
            for (int i = 0; i < 4; i++) { _page[i] = k.Page[i]; _pageBuilt[i] = k.Built[i]; }
            try { build(); }
            catch (System.Exception e) { Debug.LogWarning("[keep137] " + e.Message); }
            finally
            {
                k.Collection = _collection; k.Jiggles = _jiggles; k.Achievements = _achievements;
                if (k.Collection != null) k.Collection.Scroll.Hold137 = true;
                for (int i = 0; i < 4; i++) { k.Built[i] = _pageBuilt[i]; _page[i] = null; _pageBuilt[i] = false; }
                if (k.Built[2] && k.Jiggled == null) k.Jiggled = JiggledSig137();
                if (k.Built[3] && k.Trophies == null) k.Trophies = TrophiesSig137();
                _pages = null; _collection = null; _jiggles = null; _achievements = null;
            }
        }

        /* &perf=1 / &bellek=1: the memory 4 s into each level, with the menu kept or not (&menucanli=0): the report's
           comparison at the same moment. */
        float _memAt137 = -1;
        void TickMem137()
        {
            if (_mode != Mode.Playing) { _memAt137 = -1; return; }
            if (_memAt137 < 0) { _memAt137 = Time.unscaledTime + 4f; return; }
            if (_memAt137 == 0 || Time.unscaledTime < _memAt137) return;
            _memAt137 = 0;
            Mem137("level " + (_session != null ? _session.Level.Id : "?") + (_keep137 != null ? " (menu kept)" : " (no menu kept)"));
        }

        /* &perf=1: the memory the kept menu holds (the report compares a level with and without it, &menucanli=0). */
        void Mem137(string when)
        {
            if (!PerfOn && !QaLog135 && (Host.Current == null || Host.Current.Query("bellek") != "1")) return;
            long total = UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong(), mono = UnityEngine.Profiling.Profiler.GetMonoUsedSizeLong();
            long gc = System.GC.GetTotalMemory(false);
            Debug.Log($"[keep137] mem {when}: total {total / 1048576f:0.0} MB, mono {mono / 1048576f:0.0} MB, gc {gc / 1048576f:0.0} MB, objects {Object.FindObjectsByType<Transform>(FindObjectsSortMode.None).Length}");
        }
    }
}
