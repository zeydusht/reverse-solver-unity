using ReverseSolver.Core;
using UnityEngine;

namespace ReverseSolver.Presentation
{
    /* PM_136 §1: the transitions measured where they run. Each flow starts at its tap (or the level's end) and ends
       1 s after its screen has settled (TransitionMeter136); its result is a `perf` row in sl_events (value has
       "flow") and, with &perf=1, a "[gecis]" console line with what ran in the frames over 20 ms. The corner readout
       (FpsOverlay136) opens with 5 taps on the version line in Settings or &fps=1. */
    public sealed partial class GameRoot
    {
        readonly TransitionMeter136 _meter136 = new TransitionMeter136();
        FpsOverlay136 _fps136;
        static bool? _fpsOn136;
        bool _meterHooked136;

        public static bool FpsOn136
        {
            get => _fpsOn136 ??= FpsOverlay136.Saved;
            set { _fpsOn136 = value; FpsOverlay136.Saved = value; Host.Current?.Store.Save(); }
        }

        public TransitionMeter136 Meter136 => _meter136;

        /* The top of Update: the last frame into the open transition; the corner readout. */
        void TickPerf136()
        {
            if (!_meterHooked136)
            {
                _meterHooked136 = true; _meter136.Finished = PerfRow136;
                if (PerfOn) TransitionMeter136.SlowMs = 50;
                PlayerPrefsStore.HoldOn138 = Host.Current == null || Host.Current.Query("prefs138") != "0";   // PM_138 §1
                // build 4: and no finger for .8 s (a decode on the frame before a drag began was the first move's long frame)
                LevelImages.Quiet136 = () => this != null && !Busy136 && !_meter136.Open && !(_drag != null && _drag.Active) &&
                    Time.unscaledTime - _lastPress136 > .8f;
            }
            if (UnityEngine.InputSystem.Pointer.current != null && UnityEngine.InputSystem.Pointer.current.press.isPressed) _lastPress136 = Time.unscaledTime;
            _meter136.Tick();
            if (_meter136.Open && !_meter136.Ending && _meter136.Flow == "g_sekme" && !PagesMoving && !MenuTabs.Sliding) _meter136.Done();
            if (_meter136.Flow == "b_kazanma" && _win21 != null && _win21.HasChest83) _meter136.Rename("e_kazanma_sandik");
            bool want = FpsOn136 || Host.Current != null && Host.Current.Query("fps") == "1";
            if (want && _fps136 == null) _fps136 = new FpsOverlay136(transform, DebugOrder + 10);
            else if (!want && _fps136 != null) { _fps136.Destroy(); _fps136 = null; }
            _fps136?.Tick(_screen, _safe);
            TickWarmMenu136();
            TickWarmWin136();
            TickWarmDive138();   // PM_138 §1
            TickKeep137();
            TickMem137();
            _perfUi136 ??= Host.Current != null && Host.Current.Query("perf") == "1";
            if (_perfUi136 == true) UiLine136();
        }

        /* &perf=1: where the transition tester taps (Tools/perf/gecis136.js), written when it changes (checked every
           .25 s): the screen, the menu's buttons and tabs, the pause, a card's buttons, the win and loss screens'
           buttons, the settings panel's, the board. */
        bool? _perfUi136;
        string _uiLast136;
        float _uiNext136;
        void UiLine136()
        {
            if (Time.unscaledTime < _uiNext136) return;
            _uiNext136 = Time.unscaledTime + .25f;
            var inv = System.Globalization.CultureInfo.InvariantCulture;
            string R(Rect r) => "[" + r.x.ToString("0", inv) + "," + r.y.ToString("0", inv) + "," + r.width.ToString("0", inv) + "," + r.height.ToString("0", inv) + "]";
            var sb = new System.Text.StringBuilder(512);
            string mode = _mode == Mode.Menu ? "menu" : _win21 != null ? "win" : _loss74 != null ? "loss" : _continuePanel != null ? "continue"
                : _diving ? "dive" : _corridor != null ? "corridor" : _card != null ? "card" : _session != null && _session.IsOver ? "over" : "play";
            sb.Append("{\"mode\":\"").Append(mode).Append("\",\"busy\":").Append(_diving || _corridor != null || PagesMoving ? 1 : 0);
            if (_menu != null && _mode == Mode.Menu) sb.Append(",\"play\":").Append(R(_menu.Play)).Append(",\"set\":").Append(R(_menu.Settings));
            if (_tabs != null) sb.Append(",\"tabs\":").Append(R(_tabs.StripRect131)).Append(",\"tab\":").Append((int)_tab);
            if (_menuSettings != null)
            {
                sb.Append(",\"panel\":[");
                bool first = true;
                foreach (var (r, id) in _menuSettings.Buttons136) { if (!first) sb.Append(','); first = false; sb.Append("[\"").Append(id).Append("\",").Append(R(r).Substring(1)); }
                sb.Append(']');
            }
            if (_mode == Mode.Playing && _bar != null && UseHud54) sb.Append(",\"pause\":").Append(R(_bar.PauseRect));
            if (_card != null)
            {
                sb.Append(",\"card\":\"").Append(_cardKind).Append("\",\"cbtn\":[");
                for (int i = 0; i < _card.Buttons.Count; i++) { var (r, id) = _card.Buttons[i]; if (i > 0) sb.Append(','); sb.Append("[\"").Append(id).Append("\",").Append(R(r).Substring(1)); }
                sb.Append(']');
            }
            if (_win21 != null)
            {
                sb.Append(",\"next\":").Append(R(_win21.NextRect130)).Append(",\"menuBtn\":").Append(R(_win21.MenuRect130));
                if (_win21.HasChest83) sb.Append(",\"chest\":").Append(R(_win21.ChestRect133)).Append(",\"taps\":").Append(_win21.ChestTaps133).Append(",\"reward\":").Append(_win21.RewardMoment133 ? 1 : 0);
            }
            if (_loss74 != null)
                sb.Append(",\"lossOffer\":").Append(_loss74.Offer136 ? 1 : 0).Append(",\"primary\":").Append(R(_loss74.PrimaryRect136))
                  .Append(",\"secondary\":").Append(R(_loss74.SecondaryRect136)).Append(",\"close\":").Append(R(_loss74.CloseRect136));
            if (_mode == Mode.Playing && _session != null && _board != null)
                sb.Append(",\"lv\":").Append(_session.Level.Number).Append(",\"left\":").Append(_session.Board.PresentCount)
                  .Append(",\"board\":[").Append(_board.Origin.x.ToString("0.##", inv)).Append(',').Append(_board.Origin.y.ToString("0.##", inv)).Append(',').Append(_board.Cell.ToString("0.##", inv)).Append(']')
                  .Append(",\"lesson\":").Append(TutorialActive ? 1 : 0);
            sb.Append('}');
            string line = sb.ToString();
            if (line == _uiLast136) return;
            _uiLast136 = line;
            Debug.Log("[ui] " + line);
        }

        /* PM_136 §1.3: a visit that reaches a level before its menu (a new player's first level after the story, a link
           to a level) built the menu's Home page for the first time on its first return: its pictures' first load and
           its code's first run were that return's long frame (36-57 ms). The page is built once out of sight while the
           story plays or in the visit's first layout (both frames no one sees move), and dropped. */
        bool _menuWarm136, _laidOut136;
        float _introSince136 = -1;

        /* PM_136: the win screen's pictures (12 first loads, 17-20 ms in the frame it opens in a session's first win),
           loaded one a frame while a level is played and nothing moves (1.5 s of quiet after the level's start). */
        static readonly string[] WinArt136 =
        {
            "T50/win/win_bg_glow", "T50/win/win_jigo_jump", "T50/win/coin", "T50/win/chest_bar_bg", "T50/win/btn_green_big",
            "T50/win/btn_blue_small", "win-next", "win-menu", "jigo/mutlu/01", "jiggle-counter", "yeni/T50/win/coin", "board-frame",
            // PM_137 §2: what the first win and chest screens still loaded in their own frame (the pm136 logs)
            "T50/win/win_title", "level-button-blue", "yeni/win21/Reward/Reveal/Glow/01",
            "T50/win/chest_brush", "T50/win/chest_brush_empty", "jigo/sevinc/fx/confetti-coral", "jigo/sevinc/fx/confetti-gold",
            "jigo/sevinc/fx/confetti-purple", "jigo/sevinc/fx/confetti-teal",
            // PM_137 §2 (build 4's traces): the Jiggles and Trophies pages, built after a return's window, were 23-28 ms
            // frames each, nearly all their pictures' first loads
            "yeni/pm89/jiggles/shelf", "t20-jiggle-blue-standing", "t20-jiggle-pink-standing", "t20-jiggle-red-standing",
            "t20-jiggle-green-standing", "t20-jiggle-purple-standing", "yeni/pm89/jiggles/avatar_ring_gold", "t20-avatar-disc",
            "t21-check-badge", "t21-avatar-pink-round", "t21-avatar-red-round", "t21-avatar-green-round", "t21-avatar-purple-round",
            "yeni/pm89/jiggles/reward_chest", "yeni/pm89/jiggles/lock_small", "yeni/pm89/jiggles/reward_gift", "yeni/pm89/jiggles/reward_medal",
            "yeni/pm86/basari/pm86-ach-tile", "yeni/pm86/basari/pm86-ach-track", "yeni/pm86/basari/pm86-ach-fill",
            "yeni/pm86/basari/pm86-ach-check", "yeni/pm86/basari/pm86-ach-lock", "yeni/pm86/basari/pm86-ach-badge-first-picture",
            "yeni/pm86/basari/pm86-ach-badge-collector", "yeni/pm86/basari/pm86-ach-badge-chain", "yeni/pm86/basari/pm86-ach-badge-bomb",
            "yeni/pm86/basari/pm86-ach-badge-speed", "yeni/pm86/basari/pm86-ach-badge-museum", "yeni/pm86/basari/pm86-ach-badge-hourglass",
            "yeni/pm86/basari/pm86-ach-badge-flawless", "yeni/pm86/basari/pm86-ach-badge-baron-hat",
            // PM_138 §1: the pressed buttons the taps into the next level loaded in their own frame (1.1-1.7 ms)
            "level-button-pressed", "win-next-pressed", "win-menu-pressed",
        };
        int _winWarm136; float _quietSince136 = -1, _lastPress136 = -10;

        /* PM_137 §2: the warm-up's frames. PM_136 waited for 1.5 s of quiet 0.8 s after a press: a quick player (and the
           tester's player, a move every 0.67 s) never gave it, and the first win and chest screens loaded their pictures
           in their own frame (124 ms). Now any frame of the level with no finger down (0.25 s after it lifts) and no
           transition on screen, 0.1 s into such a stretch: one picture or one 3 ms slice a frame. */
        const float WarmHold137 = .1f;
        bool WarmFrame137(ref float quietSince, float hold)
        {
            bool quiet = _mode == Mode.Playing && !Busy136 && !_meter136.Open && !(_drag != null && _drag.Active) &&
                Time.unscaledTime - _lastPress136 > (Warm137Old ? .8f : .25f);
            if (!quiet) { quietSince = -1; return false; }
            if (quietSince < 0) { quietSince = Time.unscaledTime; return false; }
            return Time.unscaledTime - quietSince >= (Warm137Old ? 1.5f : hold);
        }
        static bool Warm137Old => Host.Current != null && Host.Current.Query("isinma137") == "0";   // PM_136's gate
        void TickWarmWin136()
        {
            if (_winWarm136 >= WinArt136.Length || !Art.On) return;
            if (!WarmFrame137(ref _quietSince136, WarmHold137)) return;
            if (Host.Current != null && Host.Current.Query("isinma") == "0") { _winWarm136 = WinArt136.Length; return; }
            string key = WinArt136[_winWarm136++];
            if (key == "T50/win/win_title") key = "T50/win/" + Lang.T("win_title_en", "win_title_tr");   // the language shown
            using (Cost136.Of("warm.win")) Art.Warm(key);
        }
        void WarmMenuOnce136()
        {
            bool log = Host.Current != null && Host.Current.Query("perf") == "1";
            if (_menuWarm136 || !Art.On || _set == null || _progress == null || _save == null ||
                Host.Current.Query("isinma") == "0")
            {
                if (log) Debug.Log($"[warm136] menu skipped: built {_menuWarm136}, art {Art.On}, set {_set != null}, progress {_progress != null}, save {_save != null}");
                return;
            }
            // PM_137: the real menu, built out of sight and kept for the first return (the throwaway below when it cannot be)
            if (PrebuildMenu137()) return;
            double t0 = Cost136.Ms;
            _menuWarm136 = true;
            var px = ForcedScreen127 ?? new Vector2Int(Screen.width, Screen.height);
            float dpr = ForcedScreen127.HasValue ? ForcedDpr127 : Mathf.Max(1f, Host.Current.PixelRatio);
            var screen = new Vector2(px.x, px.y) / dpr;
            var safe = Host.Current.SafeInsets / (Application.isEditor ? dpr : 1f);
            if (screen.x < 10 || screen.y < 10) return;
            var root = new GameObject("PM136 menu warm-up").transform; root.SetParent(transform, false);
            root.gameObject.AddComponent<UnityEngine.Rendering.SortingGroup>().sortingOrder = -32000;   // never seen
            try
            {
                using (Cost136.Of("warm.menu"))
                {
                    var tabs = new MenuTabs(root, screen, safe, MenuTab.Home, BarOrder + 100, 0);
                    var menuSafe = safe; menuSafe.y += 4; menuSafe.w = screen.y - tabs.Top;
                    int next = MenuNext82();
                    new Screens.Menu(root, screen, menuSafe, _p21Flow ? _progress.Next() + 1 : _set.Levels[next].Number, HudOrder, _newArt, _save.Player,
                        SavedJiggles(), TotalStars(), _showSet ? "Demo" : null, _set.Levels[next].Hard, levelsButton: _testMode || !_p21Lessons,
                        coins: _save.Coins, veryHard: _set.Levels[next].Role == "veryhard");
                    // HomeExtras' first run (13-14 ms in build 4): the gift's pictures and labels (not BuildGift82: it
                    // writes an ad offer), the menu's painting asked for (its decode waits for a quiet frame)
                    var gift = new GameObject("gift").transform; gift.SetParent(root, false);
                    Art.Place(gift, "yeni/win21/Reward/Chest/closed", new Vector2(64, 55), HudOrder + 20);
                    Art.Place(gift, P21WinView.CoinKey, new Vector2(28, 28), HudOrder + 22);
                    MenuUi.Label(gift, "+0", new Vector2(0, -40), 14, HudOrder + 21, width: 80);
                    MenuUi.Label(gift, Lang.T("Watch an ad", "Reklam izle"), new Vector2(0, 38), 13, HudOrder + 21, width: 80);
                    if (_paintSet && _newArt) _images.Get(ImageOf(next));
                }
            }
            catch (System.Exception e) { Debug.LogWarning("[warm136] " + e.Message); }
            if (log) Debug.Log($"[warm136] menu built out of sight: {Cost136.Ms - t0:0.0} ms");
            StartCoroutine(DropWarm(root.gameObject));
        }
        void TickWarmMenu136()
        {
            if (_menuWarm136) return;
            if (!_introPlaying) { _introSince136 = -1; return; }
            if (_introSince136 < 0) _introSince136 = Time.unscaledTime;
            else if (Time.unscaledTime - _introSince136 > 1.5f) WarmMenuOnce136();   // the story's film covers the game
        }

        void Gecis136(string flow) => _meter136.Begin(flow);

        /* PM_136 §1.3: the old world (the menu under a dive, the level under the menu) is hidden at once and taken
           apart after the transition, a few pieces a frame (Destroy of hundreds of objects was one frame's end). */
        readonly System.Collections.Generic.List<GameObject> _trash136 = new System.Collections.Generic.List<GameObject>();
        void DestroySoon136(GameObject old)
        {
            if (old == null) return;
            old.SetActive(false);
            old.transform.SetParent(null, false);
            _trash136.Add(old);
        }
        void TickTrash136()
        {
            if (_trash136.Count == 0 || Busy136 || _meter136.Open) return;
            using (Cost136.Of("trash"))
                for (int n = 0; n < TrashPerFrame136 && _trash136.Count > 0; n++)
                {
                    var g = _trash136[_trash136.Count - 1];
                    if (g == null) { _trash136.RemoveAt(_trash136.Count - 1); continue; }
                    // a leaf at a time (Destroy's work is at the frame's end: so many objects a frame, never a subtree)
                    var t = g.transform;
                    while (t.childCount > 0) t = t.GetChild(t.childCount - 1);
                    if (t == g.transform) { Destroy(g); _trash136.RemoveAt(_trash136.Count - 1); continue; }
                    t.gameObject.SetActive(false);
                    t.SetParent(null, false);
                    Destroy(t.gameObject);
                }
        }
        public const int TrashPerFrame136 = 60;

        /* PM_136 §1.3: a transition is on screen (its tap to its end; the dive, the corridor, the pages' slide). */
        bool Busy136 => _meter136.Open && !_meter136.Ending || _diving || _corridor != null || PagesMoving;

        /* A send asked for while a transition is on screen goes when it is over (the rows wait in their queue, saved:
           same rows, same order). Hidden: the queue is saved and goes on the next visit, as before. */
        readonly System.Collections.Generic.List<TelemetrySender> _sendAfter136 = new System.Collections.Generic.List<TelemetrySender>();
        void SendSoon136(TelemetrySender sender)
        {
            if (sender == null) return;
            if (!Busy136) { sender.Flush(); return; }
            if (!_sendAfter136.Contains(sender)) _sendAfter136.Add(sender);
        }
        void SendsAfter136()
        {
            if (_sendAfter136.Count == 0 || Busy136 || _pageHidden) return;
            using (Cost136.Of("tel.after"))
                foreach (var s in _sendAfter136) s.Flush();
            _sendAfter136.Clear();
        }

        /* The win screen opens: its entrance (stars, gold) is part of the level's end. */
        void ShownWin136(bool preview)
        {
            if (preview || _meter136.Flow != "b_kazanma") return;
            _meter136.Done(1.5f);
        }
        void GecisDone136(float delay = 0) => _meter136.Done(delay);

        /* The level's own lesson (a lesson, level 1's guide, a lesson level): flow f instead of c. */
        bool LessonFlow136 => TutorialActive || Guide82Level || LessonLevel130;

        /* PM_136 §1.5: one perf row per transition (the per-attempt row of PM_126 has no "flow"). */
        void PerfRow136(TransitionMeter136.Result r)
        {
            if (_testMode || _previewWins) return;
            SlTelemetry.Emit("perf", value: r.Json(), level: _session?.Level.Number, levelId: _session?.Level.Id);
        }
    }
}
