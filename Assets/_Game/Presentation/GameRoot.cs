using System.Collections.Generic;
using ReverseSolver.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace ReverseSolver.Presentation
{
    /* Boots the game and owns the screen: menu, level list, the board with its
       strip and booster bar, and the cards (intro, booster question, result).
       It runs one GameSession at a time; leaving a level unfinished (restart,
       menu, another level) ends the attempt as a quit row.

       Screen layout (points, y down), the web game's flex column:
         safe top + 4 | strip (10 + 46 + 6) | stage: tray centred |
         prompt 17 + booster bar 97 | 4 + safe bottom
       Cell size: Presentation BoardSizing (Core's vertical reserve, at least
       24 CSS points of horizontal clearance).
       Nothing is drawn below the safe bottom inset (iOS home indicator).

       URL: ?lv=N opens level N directly; ?debug=1 shows the load panel, the FPS
       line and unlocks every level. ?debug=1&set=designs plays the level
       editor's designs instead (designs.json), and lv may then be an id
       (?debug=1&set=designs&lv=D03). Without debug the set parameter is
       ignored; debug sessions never send telemetry. */
    public sealed partial class GameRoot : MonoBehaviour
    {
        // plays.client: the web build or the iOS app (TestFlight)
        public static readonly string Client = Application.platform == RuntimePlatform.IPhonePlayer ? "unity-ios" : "unity-web";
        const float BodyPad = 4f, StripBottom = 6f, BottomReserve = BoosterBar.PromptH + BoosterBar.Height, MaxCell = 78f;
        const int HudOrder = 3000, BarOrder = 3200, CardOrder = 5000, FlashOrder = 4500, CorridorOrder = 5600, DebugOrder = 6000;

        [SerializeField] TextAsset levels;
        [SerializeField] TextAsset designs;          // level editor output; only with ?debug=1&set=designs
        [SerializeField] TextAsset zeydbot;          // ZeydBot sessions (?set=zeydbot&lv=Z01), moves sent too
        [SerializeField] TextAsset redesign;         // Faz 4 set (R..); ?debug=1&set=redesign, default only with SetFlags.RedesignDefault
        [SerializeField] TextAsset gen1;             // PM_117A: Model v3's six trial levels (GEN01-06), only with ?set=gen1, played as the p23 game
        [SerializeField] Material pieceMaterial, shapeMaterial, solidMaterial, backgroundMaterial;

        enum Mode { Menu, Playing }

        LevelSet _set;
        AttemptLog _log;
        SaveData _save;
        PlayStats _stats;
        bool _previewWins;
        bool _testMode;
        TelemetryLog _telemetry;
        string _rowId;                 // row_id of the attempt in play
        bool _awaitingName;
        bool _introPlaying, _endingEligible, _endingPlayed;
        TelemetryQueue _introQueue;
        TelemetrySender _introSender;
        ContinueRules _continueRules = new ContinueRules();
        TelemetryQueue _continueQueue;
        TelemetrySender _continueSender;
        ContinuePanel _continuePanel;
        ContinueOffer _continueOffer;
        AttemptRecord _deferredLoss;
        bool _continuePreview, _pageHidden, _continueResultOnReturn;
        bool ContinueEnabled => Art.T54 && TelemetryMeta.Current?.Cohort != "pt1" && !PlayOverride.Active;
        float _nextFlush;
        Progress _progress;
        Mode _mode = Mode.Menu;
        int _index;
        GameSession _session;
        DragModel _drag;
        FlickGesture _flick;
        Vector2 _gestureStart, _gestureLast;
        double _gestureTime;
        int _flickInputs, _dragInputs;
        bool _committedTouch;
        BoosterControls _boosters;
        BoosterInventory _inventory;
        Booster? _trainingUse;
        int _boosterTarget = -1;
        (int x, int y, bool vertical) _boosterJoint;
        bool _tutorialClockHold;

        /* PM_79: a number from the address (&yayhiz=1.2), clamped; the default when missing or not a number. */
        static float QueryFloat(string key, float fallback, float min, float max) =>
            float.TryParse(Host.Current.Query(key), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float v)
                ? Mathf.Clamp(v, min, max) : fallback;
        bool _introOpen;
        bool _designSet;              // playing designs.json (?debug=1&set=designs)
        bool _redesignSet;            // SET40 (redesign.json): 1-10 only with a cohort (PM_MESAJ_25)
        bool _zeydbotSet;             // playing zeydbot.json (?set=zeydbot): every move is recorded and sent
        bool _paintSet;               // PM_MESAJ_18: SET40 v3 shows painting-NN on level N (fetched from Pages)
        bool _showSet;                // lv=SHOW1 (PM_MESAJ_17): the investor demo level alone, no menu, no name gate
        TelemetryQueue _moveQueue;
        TelemetrySender _moveSender;
        float _moveT0, _moveLast;
        int _moveNo;
        float _pressAt;
        bool _newArt;                 // SET40 v3 preview: the corridor menu art (live set keeps the old menu)
        TutorialScript _tutorialScript;
        List<TutorialStep> _tutorialSteps = new List<TutorialStep>();
        int _tutorialAt;
        TutorialSpotlight _spotlight;
        Move _tutorialMove;
        float _tutorialUntil = -1;
        Vector2 _tutorialPress;
        bool TutorialActive => _mode == Mode.Playing && _session != null && !_session.IsOver && _tutorialAt < _tutorialSteps.Count;
        LevelImages _images;          // G1: level pictures, fetched when a level opens
        readonly HashSet<string> _introSeen = new HashSet<string>();

        Camera _cam;
        Transform _world;
        BoardView _board;
        Hud _hud;
        bool UseHud54 => Art.T54 && TelemetryMeta.Current?.Cohort != "pt1";
        BoosterBar _bar;
        Card _card;                  // the one open card: result, intro or question
        string _cardKind;
        Screens.Menu _menu;
        MenuTab _tab = MenuTab.Home;
        bool _levelsMapOpen;
        MenuTabs _tabs;
        CollectionScreen _collection;
        LevelsMap _levelsMap;
        PaintingDetail _paintingDetail;
        MenuSettings _menuSettings;
        JigglesScreen _jiggles;
        AchievementsScreen _achievements;
        ProfileCard _profileCard;
        float _jigglesOffset, _achievementsOffset;
        float _collectionOffset;
        float? _mapOffset;
        bool _menuPointer, _menuDragging, _menuStopTap, _tabAnimating;
        Vector2 _menuPointerStart, _menuPointerLast;
        MenuScroll ActiveMenuScroll => _menuSettings != null || _paintingDetail != null || _profileCard != null || _card != null ? null : _levelsMap?.Scroll ?? (_tab == MenuTab.Collection ? _collection?.Scroll : _tab == MenuTab.Jiggles ? _jiggles?.Scroll : _tab == MenuTab.Trophies ? _achievements?.Scroll : null);
        CorridorTransition _corridor;  // PM_MESAJ_24: the slide to the next level's painting, over everything
        Screens.LevelList _list;
        TextView _debug;
        TextView _fpsLabel;           // PM_MESAJ_53: ?fps=1, a phone FPS readout independent of debug
        float _fpsLabelAcc, _fpsLabelWorst; int _fpsLabelFrames;
        Vector2Int _screenPx;
        Vector2 _screen;            // points
        Vector4 _safe;              // points: left, top, right, bottom
        float _dpr = 1;
        float _endAt = -1;
        WinCelebration54 _celebration;
        bool _celebrationResult;
        bool _jointsShown;

        readonly List<float> _dragFps = new List<float>();
        float _fpsAcc; int _fpsFrames; float _fpsShown;

        void StartGame()
        {
            Art.T28 = Host.Current.Query("art") != "eski";
            Music.Start(this);                                 // PM_96: the lobby's loop in the menu, the level's in play
            if (Host.Current.Query("vuruslog") == "1")         // PM_96 §5: the win screen's events against the fanfare's beats
                P21WinView.EventShown = (what, clock, beat) => Debug.Log($"[vurus] {what} saat {clock:0.000} vurus {beat:0.000} fark {(clock - beat) * 1000:0} ms");
            Sfx95.Load();                                      // PM_95: the chosen recorded sounds, loaded now
            Gecis100.Load();                                   // PM_100 §4: the transitions' sounds
            BoosterSounds102.Load();                           // PM_102 §4: the boosters' own sounds
            Haptics.Click = () => UiSounds.Request(UiSounds.Kind.Tick);   // PM_86: every button's click; PM_98 §4: loud enough (UiSounds)
            UiSounds.Preload();
            Materials.Init(pieceMaterial, shapeMaterial, solidMaterial, backgroundMaterial);
            _images = LevelImages.Create();
            _cam = Camera.main;
            _set = PlayOverride.Active ? PlayOverride.Set : ChooseSet();
            var authoredSet = _set;
            string launchCohort = TelemetryMeta.CleanCohort(Host.Current.Query("c")) ?? TelemetryMeta.CleanCohort(Host.Current.Store.Get("rs_cohort"));
            Art.CohortOverride = launchCohort;
            if (Host.Current is TestHost wrapped) Host.Current = wrapped.Inner;   // static: no domain reload between Play sessions
            _testMode = LaunchPlan.TestMode(Host.Current.Query("c"), Host.Current.Query("test"));
            LinkAcici.TestPlay = _testMode;   // PM_106_EK: no real tab or mail app opens in test play
            ReadQa130();   // PM_130: &qa=1, the new player's tester reads the screen from the console
            // PM_72: test play keeps its writes in memory and sends nothing; free continues
            if (_testMode) { Host.Current = new TestHost(Host.Current); _continueRules = new ContinueRules(new[] { 0, 0, 0 }); }
            string jamTap = Host.Current.Query("takilmatitresim");   // PM_72: Zeyd's switch for the jam tap (default on)
            if (jamTap == "0" || jamTap == "1") Haptics.JamOn = jamTap == "1";
            // PM_73: exit trail style (&iz=serit default, &iz=hayalet) and the breath (&nefes=onemli default, hep, yok)
            ExitTrail.Style = Host.Current.Query("iz") == "hayalet" ? ExitTrail.Kind.Ghost : ExitTrail.Kind.Strip;
            string breath = Host.Current.Query("nefes");
            BoardView.Breath = breath == "hep" ? BoardView.BreathMode.Always : breath == "yok" ? BoardView.BreathMode.None : BoardView.BreathMode.Important;
            // PM_64/66 options: the clock is Codex's left-hand shield by default (&saat=firca: the PM_62 brush),
            // the portrait stays live (&portre=sabit: Codex's fixed one), scissors PM_62 (&makas=yavas: Codex's).
            P21BoosterView.ShieldClock = Host.Current.Query("saat") != "firca";
            P21BoosterView.SlowScissors = Host.Current.Query("makas") == "yavas";
            P21BoosterView.Fx74 = Host.Current.Query("fx") != "eski";   // PM_74 booster moments; &fx=eski: the old ones
            P21BoosterView.OldSelection = Host.Current.Query("secim") == "eski";
            Dive74.On = Dive75.On = Host.Current.Query("gecis") != "yok";
            // PM_79 (Zeyd approved): Zeyd's path through the menu picture is the default; &gecis=eski: PM_77's dive
            Dive75.Legacy = Host.Current.Query("gecis") == "eski";
            Dive75.Orbit = Dive75.On && !Dive75.Legacy;
            Dive75.SpeedK = QueryFloat("yayhiz", 1, .25f, 4);
            Dive75.HoldSec = QueryFloat("resimbekle", -1, 0, 3);   // PM_80: none: the variant's hold (PM_85: A's .4 s)
            Dive75.Bungee = QueryFloat("bungee", 0, 0, 20);   // PM_112: the bungee turn instead of the hold (per cent in)
            // PM_113: the U instead of the hold (1 / 2 / 3: .2 / .3 / .4 s wide); PM_114: U1 the default (&u=0 vol 2;
            // &resimbekle= or &bungee= their own, as before)
            Dive75.U = QueryFloat("u", Dive75.HoldSec >= 0 || Dive75.Bungee > 0 ? 0 : 1, 0, 5);
            { string pv = Host.Current.Query("profil"); ProfileCard.Variant = pv == "a" || pv == "b" ? pv[0] : '\0'; }   // PM_126 §4
            ExitAtRelease126 = Host.Current.Query("sesan") != "0";   // PM_126 §15
            StartCards126 = Host.Current.Query("kartlar") == "1";   // PM_126 §5, §7
            Hud54.NoLimitText = Host.Current.Query("sinirsiz") == "1";   // PM_126 §8
            Screens.Menu.Frame126 = Host.Current.Query("menukadraj") != "0";   // PM_126 §3
            Dive75.CorridorU124 = Host.Current.Query("koridoru") != "0";   // PM_124: the corridor's dive with the menu's U
            Dive75.Fix114 = Host.Current.Query("kenar") != "0";   // PM_114: &kenar=0 the rim with the last cuts, as in PM_113
            Dive75.Fix115 = Host.Current.Query("pm115") != "0";   // PM_115: &pm115=0 the turn stopping in a frame and the bottom's full shading, as in PM_114
            string renk = Host.Current.Query("renk");   // PM_116: the picture's own colours on the pieces the default (Zeyd chose canli); &renk=0 the faded look as before, &renk=yavas that fade over the pull back
            Dive75.Color116 = renk == "yavas" ? 'y' : renk == "0" || renk == "simdiki" ? '0' : 'c';
            Shader.SetGlobalFloat("_PieceVivid", Dive75.Color116 == 'c' ? 1 : 0);
            CorridorTransition.Seconds = QueryFloat("koridor", 1.5f, .5f, 5);   // PM_85: the corridor's slide (s)
            CorridorTransition.StartBeat = QueryFloat("koridorbas", .2f, 0, 2);   // PM_88 §4: the beat before the slide (s)
            CorridorTransition.EndBeat = QueryFloat("koridorson", .2f, 0, 2);     // and before the dive
            Dive75.LineK = QueryFloat("cizgihiz", 1, .25f, 4);
            Dive75.DiveSpeed = QueryFloat("dalishiz", 1, .25f, 4);   // PM_86 §10
            Dive75.Dive108 = Host.Current.Query("dalis108") != "0";       // PM_108: the menu dive's speed shape (&dalis108=0 PM_92's)
            Dive75.Peak108 = QueryFloat("dalistepe", 1.65f, 1.05f, 3);    // PM_108: the peak over the even approach speed
            Dive75.Dive109 = Host.Current.Query("dalis109") != "0";       // PM_109: the second drawing (&dalis109=0 PM_108's)
            Dive75.Dive110 = Host.Current.Query("dalis110") != "0";       // PM_110: the third drawing (&dalis110=0 PM_109's)
            { string v110 = Host.Current.Query("dalis110"); Dive75.Variant110 = v110 == "a" || v110 == "c" ? v110[0] : 'b'; }   // PM_110: a | b (PM_111: the default, Zeyd's pick) | c
            Dive75.BackSpeed = QueryFloat("dalisgeri", .56f, .2f, 2);    // PM_110: the pull back's mean screen speed, the dive's at least
            Dive75.Peak110 = QueryFloat("dalistepe", 2f, 1.05f, 3);       // PM_110: the peak over the low speed (50 %)
            BoardView.Rubber = QueryFloat("lastik", 2, 0, 3);                 // PM_93 §1, PM_94 §2: 1, 1.5, 2 (0: PM_75's knock); PM_95: Zeyd chose 2
            BoardView.RubberSeconds = QueryFloat("lastiksure", -1, .1f, 3);
            BoardView.RubberLog = Host.Current.Query("lastiklog") == "1";
            PathStrip127.ReadFlags(Host.Current.Query("yol"), Host.Current.Query("yoltasma"));   // PM_127 §2.3: &yol=0 / ders; PM_130 §1: &yoltasma=0
            Dive75.Arrive91 = Host.Current.Query("dalis91") != "0";      // PM_91: &dalis91=0 the PM_90 timing
            Dive75.TouchMax = QueryFloat("degme", .025f, 0, .1f);         // PM_91 §2: the touch on arrival (share of the size)
            Hud54.TimeBarOn = Host.Current.Query("surebar") == "1";            // PM_89 §2
            BoosterFx74.Frost89Allowed = Host.Current.Query("buzbar") != "0";   // PM_89 §2
            PageSeconds = QueryFloat("sekmesure", .35f, .1f, 3);   // PM_88 §3
            PageLog = Host.Current.Query("sekmelog") == "1";
            var dalis = Host.Current.Query("dalis");
            Dive75.Variant = dalis == "b" || dalis == "c" ? dalis[0] : 'a';
            Dive75.Log = Host.Current.Query("dalislog") == "1";
            Dive75.Gap = Host.Current.Query("dalisbosluk") == "1";   // PM_76: magenta backdrop for the edge-gap count
            // PM_75: the menu top's three options (Codex); B by default, &ust=a / &ust=c show the other two
            var top = (Host.Current.Query("ust") ?? "").ToUpperInvariant();
            if (top == "A" || top == "B" || top == "C") Screens.TopOption = top;           // PM_74 dive into the painting; &gecis=yok: off
            BoosterFx74.HammerIdea = BoosterFx74.ParseIdea(Host.Current.Query("cekicfx"));      // PM_74 ideas: a (default), b, c
            BoosterFx74.ScissorsIdea = BoosterFx74.ParseIdea(Host.Current.Query("makasfx"));
            BoosterFx74.WandIdea = BoosterFx74.ParseIdea(Host.Current.Query("degnekfx"));
            string clockIdea = Host.Current.Query("saatfx");             // PM_74 clock ideas: a (default), b, c
            BoosterFx74.ClockStyle = clockIdea == "b" ? BoosterFx74.ClockIdea.B : clockIdea == "c" ? BoosterFx74.ClockIdea.C : BoosterFx74.ClockIdea.A;
            BoardView.Shatter74 = P21BoosterView.Fx74;
            Hud54.FixedPortrait = Host.Current.Query("portre") == "sabit";
            Hud54.Ribbons = Host.Current.Query("hud") == "kurdele";
            Hud54.NavyTitles = Host.Current.Query("hud") == "lacivert";
            string reset = Host.Current.Query("reset");
            if (reset == "1" && TelemetryMeta.P21Line(launchCohort))
                _resetVisit = SaveData.ResetForQuery(Host.Current.Store, reset, launchCohort, P21Onboarding.Prepend(_set).Levels);

            // saved counters and the send queue (M5-pre). Sending is off in the
            // editor, with ?debug=1, and in builds until the switch is turned on.
            System.Func<string> newId = () => System.Guid.NewGuid().ToString("N");
            var host = Host.Current;
            _save = new SaveData(host.Store, newId);
            // PM_72: p22 opens only with the PM_60 story level. The old prelude (kept alive by a saved P21_T01 from an
            // earlier &tut=2x2 visit) and Codex's guided 2x2 opening (&tut=2x2) are gone, whatever the save or the link.
            _p21Flow = false;
            _p21Revised = false;
            _p21Lessons = P21Onboarding.UseLessons(launchCohort, _redesignSet, PlayOverride.Active, Art.T54, Host.Current.Query("dersler"));
            if (_p21Lessons && !_slSet) _set = P21Onboarding.P22(_set);   // PM_81: a live set comes resolved
            Debug.Log($"[p21] flow={_p21Flow} levels={_set.Levels.Count}");
            _stats = PlayStats.Load(host.Store);
            _stats.ImportLegacy(_save, _p21Revised || _p21Lessons ? authoredSet : null);
            _log = _save.Restore();
            var queue = new TelemetryQueue(host.Store);
            bool send = host.SendEnabled && !Host.Debug && !Application.isEditor;
            var sender = new TelemetrySender(queue, send ? host.Transport : null, host.SupabaseUrl, host.AnonKey, send);
            var ratingQueue = new TelemetryQueue(host.Store, "ratings");
            var ratings = new TelemetrySender(ratingQueue, send ? host.Transport : null, host.SupabaseUrl, host.AnonKey, send, "rpc/set_rating");
            _telemetry = new TelemetryLog(_save, queue, sender, newId, ratingQueue, ratings);
            // PM_MESAJ_25: cohort from the link (?c=pt1), kept on the device for the next visit without it
            string cohort = TelemetryMeta.CleanCohort(host.Query("c"));
            if (cohort != null) { host.Store.Set("rs_cohort", cohort); host.Store.Save(); }
            else cohort = TelemetryMeta.CleanCohort(host.Store.Get("rs_cohort"));
            TelemetryMeta.Current = new TelemetryMeta { Cohort = _testMode ? "ic" : cohort, DeviceId = DeviceId81(), Platform = PlatformName(), AppVersion = AppVersion() };
            _profileQueue = new TelemetryQueue(host.Store, "profiles");
            _profileSender = new TelemetrySender(_profileQueue, send ? host.Transport : null, host.SupabaseUrl, host.AnonKey, send, "player_profiles?on_conflict=cohort,player,device_id");
            if (_zeydbotSet)
            {
                _moveQueue = new TelemetryQueue(host.Store, "moves");
                _moveSender = new TelemetrySender(_moveQueue, send ? host.Transport : null, host.SupabaseUrl, host.AnonKey, send, "moves?on_conflict=row_id,move_no");
            }
            Init135(host, send);   // PM_135: attempt_logs, the app session
            _introQueue = new TelemetryQueue(host.Store, "intro");
            _introSender = new TelemetrySender(_introQueue, send ? host.Transport : null, host.SupabaseUrl, host.AnonKey, send, "intro_events?on_conflict=row_id");
            _continueQueue = new TelemetryQueue(host.Store, "continue");
            _continueSender = new TelemetrySender(_continueQueue, send ? host.Transport : null, host.SupabaseUrl, host.AnonKey, send, "continue_events?on_conflict=row_id");
            _continueSender.Flush();
            if (TelemetryMeta.P21Line(cohort))
            {
                _tutorialQueue = new TelemetryQueue(host.Store, "tutorial");
                _tutorialSender = new TelemetrySender(_tutorialQueue, send ? host.Transport : null, host.SupabaseUrl, host.AnonKey, send, "tutorial_events?on_conflict=row_id");
                _tutorialSender.Flush();
            }
            if (ContinueEnabled && !_resetVisit)
                _save.SetCoins(int.TryParse(host.Query("coin"), out int coins) && coins >= 0 ? coins : _save.Coins);
            _save.TestMode = _testMode;
            string introParam = host.Query("intro");
            bool hasLv = host.Query("lv") != null, hasSet = host.Query("set") != null;
            bool opening = IntroPlan.ShowOpening(introParam, Host.Debug, _showSet, PlayOverride.Active, hasLv, hasSet,
                cohort == "pt1", _redesignSet, host.Store.Get("rs_intro_shown") != null, _save.Best.Count > 0);
            _endingEligible = IntroPlan.EndingEligible(introParam, Host.Debug, _showSet, PlayOverride.Active, hasLv, hasSet,
                cohort == "pt1", _redesignSet, host.Store.Get("rs_intro_end_shown") != null, _save.Best.ContainsKey(_set.Levels[0].Id));
            _introSender.Flush();
            host.VisibilityChanged += OnVisibility;
            _telemetry.Flush();                               // rows left from an earlier visit

            // Explicit unlock links are for internal testing or debug only; pt1 always keeps progression locks.
            bool unlock = host.Query("unlock") == "1" && cohort != "pt1" && (cohort == "ic" || Host.Debug);
            _progress = new Progress(_log, _set.Levels) { UnlockAll = _testMode || cohort != "pt1" && (unlock || Host.Debug || (_zeydbotSet && !string.IsNullOrEmpty(host.Query("set")))) };
            // PM_MESAJ_26 QA (debug only): ?won=N shows the menus as if the first N levels were won (memory only, never saved)
            if (Host.Debug && int.TryParse(host.Query("won"), out int won))
            {
                _previewWins = true;
                var best = new System.Collections.Generic.Dictionary<string, int>();
                for (int w = 0; w < won && w < _set.Levels.Count; w++) best[_set.Levels[w].Id] = 3;
                _log = new AttemptLog();
                _log.Restore(new System.Collections.Generic.Dictionary<string, int>(), best);
                _progress = new Progress(_log, _set.Levels) { UnlockAll = _testMode || unlock };
            }
            // web name gate: once per browser; the HTML input sits over the canvas
            if (_showSet && string.IsNullOrEmpty(_save.Player)) _save.SetPlayer("SHOW");   // demo visitors are tagged SHOW
            if (_testMode && string.IsNullOrEmpty(_save.Player)) _save.SetPlayer("TEST");   // PM_72: no name gate on the test link (memory only)
            _debugCorridor = Host.Debug && host.Query("corridor") == "1";   // PM_MESAJ_28 B2: the corridor once over the menu, for FPS
            if (Host.Debug && !string.IsNullOrEmpty(host.Query("player"))) _save.SetPlayer(host.Query("player"));   // PM_MESAJ_26 QA: a long name
            bool askName = string.IsNullOrEmpty(_save.Player) && !Host.Debug && !_showSet;
            int requested = PlayOverride.Active ? PlayOverride.Index
                          : !_showSet && TryLevelIndex(host.Query("lv"), out int index) ? index : -1;   // SHOW1: the menu first, its Demo button starts the level
            _awaitingName = askName;
            System.Action<string> nameGiven = name =>
            {
                bool fresh = _save.Best.Count == 0;
                _save.SetPlayer(name); _awaitingName = false;
                // PM_76: only the name changes (a full rebuild cost a 200 ms frame); the menu arrives as the gate goes
                if (_mode == Mode.Menu)
                {
                    if (_menu != null && _menu.SetPlayer(_save.Player)) MenuEnter76.Run(_menu.Root, _tabs?.Root, _screen, false, Vector4.zero, 0);
                    else Layout();
                }
                if (fresh) StartCoroutine(RecoverProgress(name));
            };
            if (opening)
            {
                // PM_74: the story ends on a framed painting; level 1 comes out of it (DiveOut).
                // PM_88 §2: the film first (the page has been playing it since the link was opened), then the name
                PlayStory("AB", false, () =>
                {
                    MarkIntro("rs_intro_shown");
                    if (!askName) { StartLevel(0); DiveOutOfStory(); return; }
                    ShowMenu();
                    host.AskName(name => { nameGiven(LaunchPlan.NormalizePlayerName(name)); StartLevel(0); DiveOutOfStory(); });
                });
            }
            else
            {
                host.PlayIntro("", "", "", "", false, _ => { });   // PM_88 §2: no story on this visit: the page's film (if any) goes
                LaunchPlan.Run(requested, askName, StartLevel, ShowMenu, host.AskName, nameGiven);
            }
            // PM_MESAJ_43: the profile question waits for the first win of level 2 or later (NavigateResult)
            _profileSender.Flush();
        }

        // ---- PM_MESAJ_25: who plays (cohort, device, platform, version; one profile question) --------

        TelemetryQueue _profileQueue;
        TelemetrySender _profileSender;

        void MarkIntro(string key)
        {
            Host.Current.Store.Set(key, "1");
            Host.Current.Store.Save();
        }

        void PlayStory(string parts, bool replay, System.Action done)
        {
            if (_introPlaying) return;
            _introPlaying = true;
            _drag?.Cancel();
            Host.Current.PlayIntro(parts, Texts.IntroWake, Texts.IntroSkip, Texts.IntroEnding, !Art.Muted, value =>
            {
                if (value == "done") { _introPlaying = false; done(); }
                else RecordIntro(value, replay);
            });
        }

        void RecordIntro(string value, bool replay)
        {
            string[] fields = value.Split('|');
            if (fields.Length < 3) return;
            string ev = fields[0] == "shown" ? "intro_shown" : fields[0] == "skip" ? "intro_skipped"
                : fields[0] == "wake" ? "intro_wake_tap" : fields[0] == "fail" ? "intro_failed" : null;
            if (ev == null || !_introSender.Enabled) return;
            if (!double.TryParse(fields[2], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out double sec)
                || double.IsNaN(sec) || double.IsInfinity(sec)) sec = 0;
            string id = System.Guid.NewGuid().ToString("N");
            var m = TelemetryMeta.Current;
            var row = new Core.Json.JsonWriter().BeginObject().Field("row_id", id).Field("player", _save.Player)
                .Field("device_id", m.DeviceId).Field("cohort", m.Cohort).Field("app_version", m.AppVersion)
                .Field("event", ev).Field("part", fields[1]).Key("sec").Raw(sec.ToString(System.Globalization.CultureInfo.InvariantCulture))
                .Key("tapped").Value(fields[0] == "wake" && fields.Length > 3 && fields[3] == "1")
                .Key("replay").Value(replay).EndObject().ToString();
            _introQueue.Add(id, row);
            _introSender.Flush();
        }

        static string PlatformName() =>
            Application.platform == RuntimePlatform.IPhonePlayer ? "ios"
            : Application.platform == RuntimePlatform.Android ? "android"
            : Application.platform == RuntimePlatform.WebGLPlayer && Application.isMobilePlatform ? "mobile-web" : "desktop";

        static string AppVersion() => WebStore142.On ? BuildStamp.OynaVersion(WebStore142.Surum) : BuildStamp.AppVersion139(Application.platform == RuntimePlatform.IPhonePlayer, Application.version, DeviceInfo.Build139, Application.absoluteURL);

        string Cohort => TelemetryMeta.Current?.Cohort;
        string ProfileKey => "rs_profile_" + Cohort;

        /* Once per cohort on this device, right after the name: "Do you play puzzle games like this?" */
        void AskProfile()
        {
            if (Cohort == null || _showSet || string.IsNullOrEmpty(_save.Player) || Host.Current.Store.Get(ProfileKey) != null) return;
            OpenCard("profile", new Card(_world, _screen, CardOrder, "Profile") { Compact = true }.Title(Texts.AskProfileTitle)
                .Body(Texts.AskProfile, sizePt: 14, gapAfter: 8)
                .Button("exp_0", Texts.ProfileNever, false)
                .Button("exp_1", Texts.ProfileSometimes, false)
                .Button("exp_2", Texts.ProfileOften, false).Finish());
        }

        void AnswerProfile(int exp)
        {
            Host.Current.Store.Set(ProfileKey, exp.ToString());
            Host.Current.Store.Save();
            var m = TelemetryMeta.Current;
            if (_telemetry.Enabled) _profileQueue.Add(m.Cohort + "|" + _save.Player + "|" + m.DeviceId, ProfileRow.Json(m.Cohort, _save.Player, m.DeviceId, m.Platform, exp));
            _profileSender.Flush();
            CloseCard();
            // PM_MESAJ_40: the question may have covered a level's intro card; it comes back, never swallowed
            if (_mode == Mode.Playing && _introOpen) OpenCard("intro", Screens.Intro(_world, _screen, _session.Level, CardOrder, P21ObstacleLesson));
        }

        /* 1-10 after a level: SET40 with a cohort asks once per level (win or loss, "Skip" allowed); without a cohort
           SET40 does not ask; the ZeydBot set asks after every attempt, as before. */
        bool AskHardNow(string levelId) =>
            _redesignSet ? Cohort != null && Host.Current.Store.Get("rs_hard_" + Cohort + "_" + levelId) == null : _zeydbotSet;

        void HardAsked(string levelId)
        {
            if (!_redesignSet || Cohort == null) return;
            Host.Current.Store.Set("rs_hard_" + Cohort + "_" + levelId, "1");
            Host.Current.Store.Save();
        }

        /* iOS: the levels saved from GitHub Pages at an earlier launch (Platform.RemoteLevels), when they still parse
           as a full set; otherwise the copy inside the app. */
        string RedesignJson()
        {
            string remote = Application.platform == RuntimePlatform.IPhonePlayer ? PlayerPrefs.GetString("rs_remote_redesign", null) : null;
            if (!string.IsNullOrEmpty(remote))
            {
                try { if (LevelParser.Parse(remote).Levels.Count >= 40) return remote; } catch { }
            }
            return redesign.text;
        }

        LevelSet ChooseSet()
        {
            // PM_MESAJ_17: lv=SHOW1 opens the demo level by itself, with the new look and the painting
            // PM_MESAJ_19: ?lang=en|tr sets the language (shared links, QA); otherwise the saved choice, English first
            string lang = Host.Current.Query("lang");
            if (lang == "tr" || lang == "en") Lang.Tr = lang == "tr";
            // PM_81: the live set (iOS, &kaynak=live) or ?set=sl100: resolved, played as the p23 game
            var live = LiveSet();
            if (live != null) { _zeydbotSet = !Host.Debug; _redesignSet = true; _newArt = Art.On = _paintSet = true; return live; }
            if (Host.Current.Query("lv") == "SHOW1" || Host.Current.Query("lv") == "SHOW_ART")
            {
                var show = Resources.Load<TextAsset>(Host.Current.Query("lv") == "SHOW_ART" ? "show_art" : "show");
                if (show != null) { _showSet = true; _newArt = Art.On = true; return LevelParser.Parse(show.text); }
            }
            Art.On = false;                                    // static: no domain reload between Play sessions
            _paintSet = false;
            // PM_MESAJ_48: level-agent preview sets (?set=ajan1 …) from Resources/AjanSets/<name>.json; recorded and unlocked like set=zeydbot
            string setName = Host.Current.Query("set");
            if (!string.IsNullOrEmpty(setName) && setName.StartsWith("ajan"))
            {
                var ajan = Resources.Load<TextAsset>("AjanSets/" + setName);
                if (ajan != null) { _zeydbotSet = !Host.Debug; _newArt = Art.On = _paintSet = true; return LevelParser.Parse(ajan.text); }
            }
            switch (SetChoice.For(Host.Debug, Host.Current.Query("set"), HasLevels(designs), HasLevels(redesign), SetFlags.RedesignDefault, HasLevels(zeydbot)))
            {
                case SetChoice.Kind.Zeydbot: _zeydbotSet = true; return LevelParser.Parse(zeydbot.text);
                case SetChoice.Kind.Designs: _designSet = true; return LevelParser.Parse(designs.text);
                // SET40 (PM_MESAJ_5): recorded like the ZeydBot set (moves, 1-10), also when the flag makes it the default
                case SetChoice.Kind.Redesign: _zeydbotSet = !Host.Debug; _redesignSet = true; _newArt = Art.On = _paintSet = true; return LevelParser.Parse(RedesignJson());
                default: return LevelParser.Parse(levels.text);
            }
        }

        /* ZeydBot: every action of the attempt with its time and the time spent before it (thinking). */
        void RecordMove(GameEvent e)
        {
            string kind;
            if (e.Kind == EventKind.PieceRemoved) kind = e.ByHammer ? "hammer" : "exit";
            else if (e.Kind == EventKind.Jammed) kind = "jam";
            else if (e.Kind == EventKind.BoosterUsed && e.Booster != Booster.Hammer) kind = e.Booster.ToString().ToLowerInvariant();
            else return;
            string dir = e.Kind == EventKind.PieceRemoved && !e.ByHammer ? e.Dir.ToString()
                       : e.Kind == EventKind.Jammed ? _drag?.Direction?.ToString() : null;   // jam: the way it was pulled (null: a press on a nail)
            WriteMove(kind, e.Piece, dir);
        }

        /* One moves row; touch rows carry how long the piece was held. Pause / resume and touches do not
           reset the thinking clock: think_ms runs from the last real action. */
        void WriteMove(string kind, int piece, string dir, int? holdMs = null)
        {
            using var cost136 = Cost136.Of("tel.move");
            using var _m126 = MMove126.Auto();
            if (_moveQueue == null && _aQueue135 == null || _session == null) return;
            float now = Time.unscaledTime;
            var fuses = string.Join(";", System.Linq.Enumerable.Select(_session.Bombs, b => b.Key + ":" + b.Value));
            int no = kind == "start" ? 0 : ++_moveNo;                  // start: move_no 0 (PM_MESAJ_25)
            int tMs = (int)((now - _moveT0) * 1000), thinkMs = (int)((now - _moveLast) * 1000);
            string input = TelemetryMeta.P21Line(Cohort) && (kind == "exit" || kind == "jam" || kind == "tut") ? _moveInput : null;
            string row = MoveRow.Json(_rowId, _save.Player, _session.Level.Id, _session.Level.Version, _session.Attempt,
                no, kind, piece, dir, tMs, thinkMs, _session.TimeLeft, fuses, holdMs, input);
            if (_moveQueue != null && Live.Config.LogMovesLegacy) _moveQueue.Add(_rowId + "-" + no, row);   // PM_135: off with log_moves_legacy false
            if (QaLog135) Debug.Log("[log135move] " + row);
            Event135(kind, piece, dir, tMs, thinkMs, _session.TimeLeft, fuses, holdMs, input);
            bool action = kind != "touch" && kind != "hide" && kind != "show" && kind != "start" && kind != "quit";
            if (action) _moveLast = now;
            // sent on hide, on quit and every 10 rows, so a closed tab loses at most the last few (PM_MESAJ_25)
            if (kind == "hide") _moveSender?.Flush();
            else if (kind == "quit" || no % 10 == 0) SendSoon136(_moveSender);   // PM_136: not while a transition runs
        }

        static bool HasLevels(TextAsset file)
        {
            if (file == null) return false;
            var root = Core.Json.JsonReader.Parse(file.text);
            return root.TryGet("levels", out var list) && list.Count > 0;
        }

        /* lv as a number (1-based position) or as a level id. */
        bool TryLevelIndex(string lv, out int index)
        {
            index = 0;
            if (string.IsNullOrEmpty(lv)) return false;
            if (int.TryParse(lv, out int n)) { index = Mathf.Clamp(n, 1, _set.Levels.Count) - 1; return true; }
            for (int i = 0; i < _set.Levels.Count; i++)
                if (_set.Levels[i].Id == lv) { index = i; return true; }
            return false;
        }

        bool _pauseOnReturn;
        void OnVisibility(bool visible)
        {
            if (!visible) PlayerPrefsStore.Flush();   // PM_136 §1.3: the waiting write first (below adds more and saves again)
            if (!visible && _sendAfter136.Count > 0) { foreach (var s in _sendAfter136) s.Flush(); _sendAfter136.Clear(); }   // PM_136: sends held for a transition go now
            _pageHidden = !visible;
            AppVisibility135(visible);   // PM_135: the app session first (sl_events takes it)
            SlTelemetry.Visibility(visible);   // PM_81: session_end / session_start
            if (!visible && _deferredLoss != null)
            {
                ResolveContinue("withdrawn", false);
                _continueResultOnReturn = true;
            }
            else if (!visible && _continuePreview) CloseContinue();
            if (_session != null && _session.Continues > 0 && !_session.IsOver)
            {
                if (visible) _continueQueue.Remove(_rowId + ":final");
                else RecordContinueFinal(_session.PreviewQuit(), false);
            }
            // PM_86 §6: gone mid-level (another app, a call): the clock stops (TickPlayingClock), and the level comes
            // back with the pause panel open
            if (!visible && _mode == Mode.Playing && _session != null && !_session.IsOver && _card == null && _win21 == null &&
                _continuePanel == null && !_diving && !Ads.Showing && UseHud54)
                _pauseOnReturn = true;
            if (visible)
            {
                _continueSender?.Flush();
                if (_continueResultOnReturn) { _continueResultOnReturn = false; ShowResult(); }
                if (_pauseOnReturn)
                {
                    _pauseOnReturn = false;
                    if (_mode == Mode.Playing && _session != null && !_session.IsOver && _card == null) { _drag?.Cancel(); OpenPause54(); }
                }
            }
            if (_zeydbotSet && _mode == Mode.Playing && _session != null && !_session.IsOver) WriteMove(visible ? "show" : "hide", -1, null);
            if (visible) _telemetry.PageVisible(_mode == Mode.Playing ? _session : null, _rowId);
            else
            {
                _telemetry.PageHidden(_mode == Mode.Playing ? _session : null, _rowId);
                if (!_previewWins) _save.Store(_log);
            }
            Visibility135(visible);
            if (!visible) PlayerPrefsStore.Flush();   // PM_136: hidden: no frame may come to write it
        }

        // ---- flow -------------------------------------------------------------------------

        void LeaveLevel()
        {
            _win21?.Destroy(); _win21 = null; _winPreview21 = false;
            ResetBoosters21();
            _continueResultOnReturn = false;
            if (_deferredLoss != null) ResolveContinue("withdrawn", false);
            CloseContinue();
            _celebration?.Destroy();
            _celebration = null;
            _celebrationResult = false;
            if (_session == null) return;
            if (!_session.IsOver) { WriteMove("quit", -1, null); _session.Quit(); }   // OnEvent logs the quit row
            _session.EventRaised -= OnEvent;
        }

        /* PM_76: the next menu build arrives (MenuEnter76); from a paused level the pause's navy fades away over it. */
        bool _menuEnter = true, _menuEnterVeil, _menuEnterQuiet;
        void ShowMenu()
        {
            _menuEnter = !_menuEnterQuiet; _menuEnterQuiet = false;   // PM_77: after the old corridor, the menu as it was
            _menuEnterVeil = _cardKind == "pause" || _corridor == null && _mode == Mode.Playing && _session != null && !_session.IsOver;
            CommitPendingHard();
            _rated = null;
            LeaveLevel();
            _session = null;
            if (PlayOverride.Exit != null) { PlayOverride.Exit(); return; }   // back to the level editor
            _mode = Mode.Menu;
            _menuVisit118 = new object();   // PM_118: R4's offer counts once per menu visit
            Music.Play(Music.Scene.Lobby);   // PM_96: the level's music fades out, the lobby's comes back
            using (Cost136.Of("menu.layout")) Layout();
            AskProfileIfDue();
            GecisDone136(MenuEnter76.Seconds);   // PM_136: the menu's entrance, then 1 s
        }

        /* PM_MESAJ_43: asked once, after "Next" or "Menu" on the first won level numbered 2 or more. On the next level
           it covers the intro card, which comes back when the question is answered (AnswerProfile). */
        bool _profileDue;
        void AskProfileIfDue()
        {
            if (!_profileDue) return;
            _profileDue = false;
            AskProfile();
        }

        /* PM_74 &perf=1: where a level start spends its time ([perf] lines in the console). */
        static readonly System.Diagnostics.Stopwatch PerfClock = new System.Diagnostics.Stopwatch();
        static readonly System.Text.StringBuilder PerfLine = new System.Text.StringBuilder();
        static bool PerfOn => Host.Current != null && Host.Current.Query("perf") == "1";
        static void Perf(string what)
        {
            if (!PerfOn) return;
            PerfLine.Append(what).Append(' ').Append(PerfClock.Elapsed.TotalMilliseconds.ToString("0")).Append(" | ");
            PerfClock.Restart();
        }
        static void PerfFlush(string head) { if (!PerfOn) return; Debug.Log("[perf] " + head + " " + PerfLine); PerfLine.Clear(); }

        void StartLevel(int index)
        {
            var steps = StartLevelSteps(index);
            while (steps.MoveNext()) { }
        }

        /* PM_138 §1 (iPhone: the level's start was one 42-64 ms frame in the dive): the same start, in steps. Each yield
           is a place where a frame may end; StartLevel runs them all at once, the dive runs them a few per frame while its
           approach is still under its opaque cover (Stage138) and ends them where it built the level before. The order of
           everything is unchanged; only the music waits for the last step (it started at the build's moment). */
        IEnumerator<int> StartLevelSteps(int index)
        {
            LevelData level;
            using (Cost136.Of("level.start")) level = StartLevelBegin138(index);
            yield return 0;
            var layout = LayoutSteps();
            while (true)
            {
                bool more;
                using (Cost136.Of("level.start")) using (Cost136.Of("level.layout")) more = layout.MoveNext();
                if (!more) break;
                yield return 0;
            }
            using (Cost136.Of("level.start")) StartLevelEnd138(level);
        }

        LevelData StartLevelBegin138(int index)
        {
            PerfClock.Restart(); PerfLine.Clear();
            _r1Used = false;   // PM_81: one R1 ad continue per attempt
            ResetLadder106();   // PM_106: the exit ladder (&cikisperde=1) starts over each level
            _bedQuietUntil = Time.unscaledTime + 3f;   // PM_106: the chain's rattle waits for the board to settle
            LeaveLevel();
            Perf("leave");
            _index = Mathf.Clamp(index, 0, _set.Levels.Count - 1);
            var level = _set.Levels[_index];
            // G1: this level's picture and the next one's; let go of the rest
            string nextImage = ImageOf(_index + 1);
            _images.KeepOnly(ImageOf(_index), nextImage);
            // PM_80: built inside the dive, the next picture waits for its end (its decoding was a 140 ms frame in the hold)
            if (_deferNextImage) _deferredImage = nextImage; else _images.Get(nextImage);
            CommitPendingHard();
            _rated = null;                                     // answers come only while the result card is open
            _funAnswered = false;
            _askFun = false;
            _hardAnswered = _askHard = false;
            Perf("images");
            _session = _log.Start(level, Client, new Mulberry32((uint)System.Environment.TickCount));
            _session.HammerOldRule = HammerOldRule132;   // PM_132 §2
            _playReal126 = 0;   // PM_126 §4
            _perf126.Reset();   // PM_126 §18
            _session.TestMode = _testMode;
            if (_testMode && int.TryParse(Host.Current.Query("perfsure"), out int perfSure136) && perfSure136 > 0) _session.SetTimeLeft(perfSure136);   // PM_136: a quick loss
            _session.ClockFreezesTime = P21Boosters;
            _session.WandFlattens = Host.Current.Query("degnek") != "eski";   // PM_76: the wand flattens a piece's tabs when nothing else frees one
            _session.WandLessonFrees = _slSet;   // PM_130 §2.6: the wand's lesson frees pieces as a real use does
            _rowId = _telemetry.NewRowId();
            Perf("session");
            if (!_previewWins) _save.Store(_log);                                 // the attempt counter, before anything can go wrong
            Perf("save");
            _trainingUse = null;
            _tutorialClockHold = false;
            _inventory = _redesignSet ? new BoosterInventory(Host.Current.Store, level,
                i => i >= 0 && i + (_p21Flow ? 2 : 0) < _set.Levels.Count && _progress.Won(i + (_p21Flow ? 2 : 0))) : null;
            _inventory?.Apply(_session);
            _session.EventRaised += OnEvent;
            _boosters = new BoosterControls(_session);
            _moveT0 = _moveLast = Time.unscaledTime;
            _moveNo = 0;
            _flickInputs = _dragInputs = 0;
            WriteMove("start", -1, null);                     // PM_MESAJ_25: an attempt that never ends still shows up
            _mode = Mode.Playing;
            _endAt = -1;
            // web loadLevel(i): the intro shows on a level's first start, not on retries
            bool firstVisit = !_introSeen.Contains(level.Id);
            _introOpen = !P21Prelude && !P21OpeningLesson && (_slSet ? SlIntro82(level, true) : Screens.HasIntro(level, !_p21Lessons || _index != 5)) && firstVisit;
            QueueHardRibbon82(level, firstVisit);   // PM_82: a short ribbon instead of the hard card
            _introSeen.Add(level.Id);
            ResetScriptedTutorial(firstVisit);
            ResetP21Tutorial();
            Perf("prep");
            return level;
        }

        void StartLevelEnd138(LevelData level)
        {
            Music.Play(Music.Scene.Level);   // PM_96: as the dive pulls back from the painting; the lobby's fades out
            // PM_138: built in steps, the attempt's clock starts where the level is on screen (the "start" row is 0 ms)
            if (Time.unscaledTime > _moveT0) _moveT0 = _moveLast = Time.unscaledTime;
            Perf("layout");
            _board?.Deal();                                    // web render(true): pieces deal in on a fresh start
            PerfFlush("start " + level.Id); _perfFrames = 3;
            TestBooster21();
            TestWin21();
            if (Host.Debug) Debug.Log("[level-ready] " + level.Id);   // PM_MESAJ_28 B2: verify_build --only perf times this
            AskProfileIfDue();
            if (ContinueEnabled && Host.Current.Query("devam") == "1")
            {
                _continuePreview = true;
                _continueOffer = _continueRules.Offer(ContinueKind.Time, 0, level.TimerSeconds, _save.Coins);
                ShowContinue();
            }
            else if (Art.T54 && Host.Current.Query("jigo") == "sevinc") BeginCelebration(false);
        }

        /* Zeyd 2026-10-28: a new browser save (Safari's 7-day clean-up, Chrome or WhatsApp's own browser, another
           phone) loses the progress, but every win is already a `plays` row under the player's name. When the save is
           empty and a name is typed, those rows bring the best stars back (anon read, the schema untouched). */
        System.Collections.IEnumerator RecoverProgress(string name)
        {
            if (_resetVisit) yield break;
            var host = Host.Current;
            if (string.IsNullOrEmpty(host.SupabaseUrl) || string.IsNullOrEmpty(host.AnonKey) || string.IsNullOrEmpty(name)) yield break;
            string url = host.SupabaseUrl + "/rest/v1/plays?select=level_id,stars&result=in.(win,won_after_continue)&player=eq." + UnityEngine.Networking.UnityWebRequest.EscapeURL(name);
            using (var req = UnityEngine.Networking.UnityWebRequest.Get(url))
            {
                req.SetRequestHeader("apikey", host.AnonKey);
                req.SetRequestHeader("Authorization", "Bearer " + host.AnonKey);
                yield return req.SendWebRequest();
                if (req.result != UnityEngine.Networking.UnityWebRequest.Result.Success) { if (Host.Debug) Debug.Log("[recover] " + req.error); yield break; }
                var best = new Dictionary<string, int>();
                try
                {
                    var rows = ReverseSolver.Core.Json.JsonReader.Parse(req.downloadHandler.text);
                    if (rows.Kind == ReverseSolver.Core.Json.JsonKind.Array)
                        foreach (var row in rows.Items)
                            if (row.TryGet("level_id", out var id) && row.TryGet("stars", out var st) && st.Kind == ReverseSolver.Core.Json.JsonKind.Number)
                                best[id.AsString] = System.Math.Max((int)st.AsNumber, best.TryGetValue(id.AsString, out int b) ? b : 0);
                }
                catch (System.Exception) { yield break; }
                int n = _save.MergeBest(best);
                if (Host.Debug) Debug.Log($"[recover] {name}: {best.Count} won levels on the server, {n} restored");
                if (n == 0) yield break;
                _log = _save.Restore();
                _progress = new Progress(_log, _set.Levels) { UnlockAll = _progress.UnlockAll };
                if (_mode == Mode.Menu) Layout();
            }
        }

        void ResetScriptedTutorial(bool firstVisit)
        {
            _tutorialScript ??= TutorialScript.Load();
            int slot = _index + 1 - (_p21Flow ? 2 : 0);
            // Reuse the bomb spotlight on its new teaching board.
            if (_p21Lessons && slot == 6) slot = 0;
            else if (_p21Lessons && slot == P21Onboarding.BombLesson) slot = 6;
            if (_slSet) slot = ScriptSlot82(_session.Level);   // PM_82: by what the level teaches
            _tutorialSteps = _redesignSet && !PlayOverride.Active && !P21Prelude && !P21OpeningLesson && !P21StoryLevel && !LessonsOff132
                ? _tutorialScript.ForSlot(slot, firstVisit) : new List<TutorialStep>();
            // PM_130 §2.6: a booster's whole lesson (its "what happened" and "when" steps too) goes when it is learnt
            _tutorialSteps.RemoveAll(step => !string.IsNullOrEmpty(step.booster) &&
                (!TutorialScript.BoosterOf(step.booster, out var b) || _inventory == null || _inventory.Trained(b) || !_session.IsUnlocked(b)));
            TakePracticeLine138();   // PM_138 §2.5: the "when" line is the practice's first
            _tutorialAt = 0;
            _tutorialUntil = -1;
            _session.TutorialMove = false;
            ResetLesson127();
            ClockStart133();   // PM_133_EK §3: the clock lesson's timer starts with its practice time
        }

        /* Scripted SET40 steps, with the old hand retained for other tutorials. */
        void ShowTutorialStep()
        {
            if (P21StoryLevel || Guide82Level) return;
            if (_redesignSet && !PlayOverride.Active && _tutorialScript.ForSlot(_slSet ? ScriptSlot82(_session?.Level) : _index + 1, true).Count > 0)
            {
                ShowScriptedTutorial();
                return;
            }
            // PM_72: the old hand is gone for good (PM_60: the Jigo chat box and the gold glow teach level 1)
        }

        void ShowScriptedTutorial()
        {
            if (_spotlight != null) { _keepMini127 = _spotlight.TakeMini(); Destroy(_spotlight.gameObject); }
            _spotlight = null;
            _lessonAutoAt127 = -1;
            if (TutorialActive && !_introOpen && _board != null && HoldLesson127()) return;   // PM_127: after the board settles
            bool boosterStep = TutorialActive && (_tutorialSteps[_tutorialAt].tur == "booster" || _tutorialSteps[_tutorialAt].tur == "booster_hedef");
            _bar?.ShowTutorial(false);   // PM_127 §2.1: the bar stays, under the lesson's dark (it was hidden)
            if (_introOpen || _board == null) return;
            while (TutorialActive)
            {
                var step = _tutorialSteps[_tutorialAt];
                bool valid = step.tur == "kural" || step.tur == "serbest" || (step.tur == "goster" && TutorialScript.ObstacleOf(_session.Level, step.engel, out _, out _));
                if (step.tur == "surukle")
                    valid = (string.IsNullOrEmpty(step.secim) ? TutorialScript.MoveOf(_session.Level, step, out _tutorialMove) : LessonMove126(step.secim, false, out _tutorialMove)) &&
                        (_tutorialUntil >= 0 || (_session.Board.IsPresent(_tutorialMove.Piece) && _session.NailAt(_tutorialMove.Piece) == 0 && _session.Probe(_tutorialMove.Piece, _tutorialMove.Dir).Exit));
                if (step.tur == "hata" && !string.IsNullOrEmpty(step.secim))
                    valid = _tutorialUntil >= 0 || LessonMove126(step.secim, true, out _tutorialMove);   // PM_126 §5
                else if (step.tur == "hata")
                {
                    valid = _tutorialUntil >= 0 || TutorialScript.ErrorMove(_session, step, out _tutorialMove);
                    if (valid && _tutorialAt + 1 < _tutorialSteps.Count && _tutorialSteps[_tutorialAt + 1].tur == "surukle")
                    {
                        var next = _tutorialSteps[_tutorialAt + 1];
                        _tutorialSteps[_tutorialAt + 1] = new TutorialStep { slot = next.slot, adim = next.adim,
                            tur = next.tur, parca = _tutorialMove.Piece, metinAnahtari = next.metinAnahtari };
                    }
                }
                _session.TutorialMove = valid && step.tur == "hata";
                if (TutorialScript.BoosterOf(step.booster, out var booster))
                {
                    if (step.tur == "booster")
                    {
                        valid = true;
                        // Preview the free use at zero stock without altering persistent inventory.
                        if (_tutorialUntil < 0) _session.FreeUse = booster;
                    }
                    else if (step.tur == "booster_hedef")
                        valid = _tutorialUntil >= 0 || TutorialScript.BoosterTarget(_session, booster, out _boosterTarget, out _boosterJoint);
                    else if (step.tur == "booster_ret")   // PM_132 §3.1: "Hit the bomb." (refused)
                        valid = _tutorialUntil >= 0 || LessonPick.HammerBomb(_session, out _hammerBomb132, out _);
                }
                if (step.metinAnahtari == "lesson_clock_intro") _session.ClockOnFirstMove = false;   // PM_132 §3.2: it runs from here
                _hud.SetAlarm(step.isik == "saat_kirmizi");
                if (valid)
                {
                    // PM_127: the lessons' language v2
                    var keep = _keepMini127; _keepMini127 = null;
                    using (Cost136.Of("les.scene")) { SceneBefore130(step);   // PM_130 §2.4: the bomb's little scene
                    WandScene131(step); }    // PM_131 §4.8: the wand's before/after
                    if ((step.tur == "booster" || step.tur == "booster_hedef") && _tutorialUntil < 0 && _trainingUse.HasValue) SnapExits133();   // PM_133 §3.4
                    using (Cost136.Of("les.plan")) _plan127 = Plan127(step, booster);
                    using (Cost136.Of("les.spot")) _spotlight = TutorialSpotlight.Lesson(_world, _screen, _board, _plan127, keep);
                    using (Cost136.Of("les.after")) SceneAfter130(step, keep == null);   // PM_130 §2.1: the tap's wait, the scene's start
                    HandAfterMelt140();
                    if (_tutorialUntil >= 0)
                    {
                        if (step.tur == "hata") { if (_stuckDue133) _spotlight.HideBox133(); else _spotlight.Stuck(); }
                        else _spotlight.Success(LastLessonStep127);
                    }
                    else
                    {
                        Text133(step.metinAnahtari);   // PM_133 §1: the tester's timeline
                        if (step.sure > 0) _lessonAutoAt127 = Time.unscaledTime + step.sure;
                    }
                    return;
                }
                Debug.LogWarning($"Tutorial: skipped slot {_index + 1}, step {step.adim} (missing target or invalid move).");
                _tutorialAt++;
            }
            if (_keepMini127 != null) { Destroy(_keepMini127.gameObject); _keepMini127 = null; }
            EndBombMini130();
            EndWandScene131();
            _bar?.ShowTutorial(false);
        }

        /* PM_126 §5: a lesson's move by what it is (TutorialStep.secim); the chain's opener and the wall's piece are
           kept from the step that found them. */
        int _lessonOpener126 = -1, _lessonPiece126 = -1;
        Dir _lessonDir126;
        bool LessonMove126(string secim, bool jam, out Move move)
        {
            move = default;
            switch (secim)
            {
                case "serbest": return TutorialScript.LessonFree(_session, out move);
                case "acilan": return WandTryFirst133(out move) || FreedMove133(out move);   // PM_133 §3.4: a piece the booster freed (PM_133_EK §1: the wand's tried piece first)
                case "degnek_dene": return WandTryMove133(out move);   // PM_133_EK §1
                case "zincir":
                    if (jam)
                    {
                        if (!TutorialScript.LessonChain(_session, out move, out _lessonOpener126)) return false;
                        _lessonPiece126 = move.Piece; _lessonDir126 = move.Dir;
                        return true;
                    }
                    if (_lessonPiece126 < 0 || !_session.Board.IsPresent(_lessonPiece126)) return false;
                    if (_session.Probe(_lessonPiece126, _lessonDir126).Exit) { move = new Move(_lessonPiece126, _lessonDir126); return true; }
                    var ways = TravelRule.ExitDirs(_session.Board, _lessonPiece126);
                    if (ways.Count == 0) return false;
                    move = new Move(_lessonPiece126, ways[0]);
                    return true;
                case "acici":
                    if (_lessonOpener126 < 0 || !_session.Board.IsPresent(_lessonOpener126)) return false;
                    var open = TravelRule.ExitDirs(_session.Board, _lessonOpener126);
                    if (open.Count == 0) return false;
                    move = new Move(_lessonOpener126, open[0]);
                    return true;
                case "duvar":
                    if (!TutorialScript.LessonWall(_session, out move, out var escape)) return false;
                    _lessonPiece126 = move.Piece; _lessonDir126 = escape.Dir;
                    return true;
                case "cekic_bomba":
                {
                    // PM_132 §3.1: the hammer lesson's bomb, its way broken open
                    if (_hammerBomb132 < 0 || !_session.Board.IsPresent(_hammerBomb132)) return false;
                    var hw = TravelRule.ExitDirs(_session.Board, _hammerBomb132);
                    if (hw.Count == 0) return false;
                    move = new Move(_hammerBomb132, hw[0]); return true;
                }
                case "bomba":
                    // PM_127 §3.3: the bomb's piece out (the step before made its way free)
                    for (int p = 0; p < _session.Level.Pieces.Count; p++)
                        if (_session.Board.IsPresent(p) && _session.FuseAt(p) > 0)
                        {
                            var bw = TravelRule.ExitDirs(_session.Board, p);
                            if (bw.Count == 0 || _session.NailAt(p) > 0) return false;
                            move = new Move(p, bw[0]); return true;
                        }
                    return false;
                case "serbest_bomba": return TutorialScript.LessonFreeForBomb(_session, out move);
                case "kilit1":
                {
                    // PM_130 §2.2: the lock that the show opens (its geometric way out: tried while locked, taken after)
                    int k = K1_130;
                    if (k < 0 || !_session.Board.IsPresent(k)) return false;
                    var kw = TravelRule.ExitDirs(_session.Board, k);
                    if (jam) { move = new Move(k, kw.Count > 0 ? kw[0] : Dir.U); return true; }
                    if (_session.NailAt(k) > 0 || kw.Count == 0) return false;
                    move = new Move(k, kw[0]); return true;
                }
                case "bomba1_acici":
                {
                    int b1 = B1_130;
                    return b1 >= 0 && LessonPick.BombOpener(_session, b1, out move);
                }
                case "bomba1":
                {
                    int b1 = B1_130;
                    if (b1 < 0 || !_session.Board.IsPresent(b1) || _session.NailAt(b1) > 0) return false;
                    var bw1 = TravelRule.ExitDirs(_session.Board, b1);
                    if (bw1.Count == 0) return false;
                    move = new Move(b1, bw1[0]); return true;
                }
                case "duvar_kacis":
                    if (_lessonPiece126 < 0 || !_session.Board.IsPresent(_lessonPiece126)) return false;
                    var outWays = TravelRule.ExitDirs(_session.Board, _lessonPiece126);
                    if (outWays.Count == 0) return false;
                    move = new Move(_lessonPiece126, outWays.Contains(_lessonDir126) ? _lessonDir126 : outWays[0]);
                    return true;
            }
            return false;
        }

        /* PM_126 §5: a short word over a piece (the lock opening, the bomb cleared in its lesson): a gold flash and the
           line rising and fading. */
        void LessonToast126(int piece, string text)
        {
            if (_board == null || piece < 0 || piece >= _session.Level.Pieces.Count) return;
            var cell = _session.Level.Pieces[piece][0];
            var at = _board.Origin + new Vector2((cell.X + .5f) * _board.Cell, (cell.Y + .5f) * _board.Cell);
            var root = new GameObject("PM126 lesson toast").transform;
            root.SetParent(_world, false);
            var glow = ShapeView.Create(root, "glow", Vector2.one * _board.Cell * 1.3f, 3, CardOrder - 20).Radius(_board.Cell * .65f)
                .Fill(Vector4.zero).Stroke(Draw.Rgba(255, 220, 110, 1), 5);
            glow.transform.localPosition = Draw.W(at);
            var label = TextView.Create(root, "line", text, 26, Palette.Cream, order: CardOrder - 19).Instruction().FitWidth(_screen.x - 40, 14);
            // PM_140 tur 1: never on a box (was always 0.8 cell above); PlacePraise140 keeps it so every frame
            if (_praiseLabel140 != null) _praiseLabel140.Alpha = 0;   // one praise at a time
            label.Alpha = 0;
            _praiseLabel140 = label; _praiseAt140 = at; _praiseRise140 = 0; _praiseFade140 = 0; _praiseRoom140 = false;
            PlacePraise140();
            Tweens.Run(root, 1.3f, t =>
            {
                if (root == null) return;
                float k = Mathf.Clamp01(t / .25f);
                glow.transform.localScale = Vector3.one * Mathf.Lerp(.6f, 1.4f, t);
                glow.Alpha(1 - t);
                label.transform.localScale = Vector3.one * Mathf.Lerp(.7f, 1, BoosterFx74.OutCubic(k));
                if (_praiseLabel140 != label) { label.Alpha = 0; return; }
                _praiseRise140 = 24 * t;
                _praiseFade140 = t < .75f ? Mathf.Min(1, k * 2) : 1 - (t - .75f) / .25f;
                PlacePraise140();
            }, () => { if (root != null) Destroy(root.gameObject); if (_praiseLabel140 == label) _praiseLabel140 = null; });
        }

        void NextScriptedTutorial()
        {
            if (_drag.Active)
            {
                var limit = _drag.Limit;
                var result = _drag.Release(out int piece, out var dir);
                _board.EndDrag(piece, result, dir, limit.Cells);
            }
            _session.TutorialMove = false;
            _tutorialAt++;
            _tutorialUntil = -1;
            ShowScriptedTutorial();
        }

        // Run before DragModel.Move: even probing a wrong direction must not record a jam.
        bool RejectTutorialDirection(Vector2 pt)
        {
            if (!TutorialActive || _tutorialUntil >= 0 || _tutorialSteps[_tutorialAt].oneri ||   // PM_140: a suggestion takes any way
                (_tutorialSteps[_tutorialAt].tur != "surukle" && _tutorialSteps[_tutorialAt].tur != "hata") || !_drag.Active) return false;
            var delta = pt - _tutorialPress;
            if (!TutorialScript.WrongDirection(_tutorialMove.Dir, _drag.Direction, delta.x, delta.y, out var dir)) return false;
            int piece = _drag.Piece;
            _drag.Cancel();
            _board.TutorialShake(piece, dir);
            _spotlight?.Restart();
            return true;
        }

        void MenuAction(Vector2 pt)
        {
            if (Art.On)
            {
                if (_profileCard != null) { ProfileAction(_profileCard.Hit(pt)); return; }
                if (_menuSettings != null) { SettingsAction(_menuSettings.Hit(pt)); return; }
                if (_paintingDetail != null)
                {
                    string action = _paintingDetail.Hit(pt);
                    if (action == "replay") { int index = _paintingDetail.Index; _paintingDetail.Destroy(); _paintingDetail = null; Replay93(index); }
                    else if (action == "close") { Gecis136("g_pencere_kapat"); GecisDone136(.4f); UiSounds.Request(UiSounds.Kind.Close); _paintingDetail.Destroy(); _paintingDetail = null; }
                    return;
                }
                int tab = _tabs?.Hit(pt) ?? -1;
                if (tab >= 0)
                {
                    if (_levelsMapOpen || !PagesOn)
                    {
                        RememberMenuScroll();
                        _tabs.Press(tab, () => { if (_mode != Mode.Menu) return; _tab = (MenuTab)tab; _levelsMapOpen = false; Layout(); });
                        return;
                    }
                    PressTab88(tab);   // PM_88 §3: the pages move (they are all there)
                    return;
                }
                if (PagesMoving) return;   // a tap on a page while the pages move does nothing
                if (_tabs != null && pt.y >= _tabs.Top - 24) return;
                if (_levelsMap != null)
                {
                    int hit = _levelsMap.Hit(pt);
                    if (hit == -2) { RememberMenuScroll(); _levelsMapOpen = false; Layout(); }
                    else if (hit >= 0) StartLevel(hit);
                    return;
                }
                if (_collection != null && _tab == MenuTab.Collection)
                {
                    int hit = _collection.Hit(pt);
                    if (hit >= 0)
                    {
                        if (!_progress.Won(hit) && hit == _progress.Next()) StartLevel(hit);
                        else { Gecis136("g_pencere"); GecisDone136(.4f); UiSounds.Request(UiSounds.Kind.Open); _paintingDetail = new PaintingDetail(_world, _screen, hit, _images, CardOrder, i => _stats.Of(_set.Levels[i].Id)?.BestWinSeconds); }
                    }
                    return;
                }
                if (_jiggles != null && _tab == MenuTab.Jiggles)
                {
                    int avatar = _jiggles.Hit(pt);
                    if (avatar >= 0) { Art.AvatarIndex = avatar; RememberMenuScroll(); Layout(); }
                    return;
                }
            }
            if (_menu == null || PagesOn && _tab != MenuTab.Home) return;
            if (PressGift82(pt)) return;   // PM_82 R4
            if (_menu.Settings.Contains(pt)) OpenSettings();
            else if (_menu.Profile.Contains(pt) && Art.On) OpenPlayerProfile();
            else if (_menu.Play.Contains(pt) && AllWon81()) ShowFinale81();   // PM_81: after level 100
            else if (_menu.Play.Contains(pt))
            {
                PerfClock.Restart(); PerfLine.Clear();
                using (Cost136.Of("tap.gecis")) Gecis136("a_menu_bolum");   // PM_136 §1.1 (a)
                int play = MenuNext82();   // the button's level (a test link's &sonraki=N plays N; else the next)
                bool dove;
                using (Cost136.Of("dive.start")) dove = DiveFromMenu75(play);   // PM_75: the slow dive
                using (Cost136.Of("tap.log")) { Perf("dive"); PerfFlush("tap"); } _perfFrames = 3;
                if (!dove) { StartLevel(play); GecisDone136(.6f); }
            }
            else if (_menu.Levels.Contains(pt))
            {
                if (Art.On) { _levelsMapOpen = true; _mapOffset = null; Layout(); }
                else OpenList();
            }
        }

        void RememberMenuScroll()
        {
            if (_collection != null) _collectionOffset = _collection.Scroll.Resting;
            if (_levelsMap != null) _mapOffset = _levelsMap.Scroll.Resting;
            if (_jiggles != null) _jigglesOffset = _jiggles.Scroll.Resting;
            if (_achievements != null) _achievementsOffset = _achievements.Scroll.Resting;
        }

        AchievementProgress[] CurrentAchievements() => Achievements.Compute(_set.Levels, _progress.Won, _stats, _save);

        void OpenPlayerProfile()
        {
            int played = 0, first = 0;
            for (int i = 0; i < _set.Levels.Count; i++)
            {
                string id = _set.Levels[i].Id;
                if (_log.AttemptsOf(id) > 0) played++;
                if (_stats.FirstTry(id, _progress.Won(i), _save)) first++;
            }
            string[] values = { $"{_progress.Next() + 1}/{_set.Levels.Count}", Texts.Count(SavedJiggles()), Texts.PlayTime(_stats.TotalSeconds),
                played == 0 ? "—" : $"{first * 100 / played}%", $"{Achievements.Completed(CurrentAchievements())}/9",
                _stats.WinCount == 0 ? "—" : Texts.Seconds(_stats.SumLeftOnWins / _stats.WinCount) };
            if (_profileCard == null) UiSounds.Request(UiSounds.Kind.Open);
            _profileCard?.Destroy();
            var stats = new ProfileCard.Stats   // PM_126 §4: the same numbers for the trial layouts (&profil=a | b)
            {
                Level = _progress.Next() + 1, Levels = _set.Levels.Count, Jiggles = SavedJiggles(), Seconds = _stats.TotalSeconds,
                FirstPct = played == 0 ? -1 : first * 100 / played, Achieved = Achievements.Completed(CurrentAchievements()), Achievements = 9,
                AvgLeft = _stats.WinCount == 0 ? -1 : _stats.SumLeftOnWins / _stats.WinCount
            };
            _profileCard = new ProfileCard(_world, _screen, _save.Player, values, CardOrder, stats);
        }

        void ProfileAction(string action)
        {
            if (action == null) return;
            UiSounds.Request(UiSounds.Kind.Close);
            _profileCard.Destroy(); _profileCard = null;
            if (action == "avatar") { RememberMenuScroll(); _tab = MenuTab.Jiggles; _levelsMapOpen = false; Layout(); }
            else if (action == "name")
            {
                _awaitingName = true;
                Host.Current.AskName(name =>
                {
                    _save.SetPlayer(name); _awaitingName = false;
                    if (_mode == Mode.Menu) { Layout(); OpenPlayerProfile(); }
                });
            }
        }

        int _versionTaps; float _versionTapAt;
        void SettingsAction(string id)
        {
            if (id == null) return;
            if (id == "version")
            {
                // PM_136 §1.5: 5 taps (within 3 s, each within 3 s of the last) turn the corner FPS readout on or off,
                // in every build (a readout, nothing to play). PM_81/PM_101: the ad test card moved to 8 taps (the 5th
                // tap's toggle is undone), never in the store build (PM_122, App Review 2.3.1).
                _versionTaps = Time.unscaledTime - _versionTapAt > 3 ? 1 : _versionTaps + 1;
                _versionTapAt = Time.unscaledTime;
                if (_versionTaps == 5) { FpsOn136 = !FpsOn136; UiSounds.AsTok(); }
                if (_versionTaps >= 8 && AdKeys.HiddenMenuAllowed(AdKeys.CurrentBuild)) { _versionTaps = 0; FpsOn136 = !FpsOn136; OpenAdTest101(); }
                return;
            }
            if (id == "story")
            {
                _menuSettings?.Destroy(); _menuSettings = null;
                CloseCard();
                PlayStory("ABC", true, ShowMenu);
                return;
            }
            if (id == "privacy") { LinkAcici.Ac(MenuSettings.PrivacyUrl); return; }
            if (id == "contact") { LinkAcici.Ac(MenuSettings.ContactUrl); return; }
            if (id == "sound" || id == "music" || id == "haptics" || id == "tr" || id == "en") Toggle98();
            if (id == "sound") Art.Muted = !Art.Muted;
            else if (id == "music") Music.On = !Music.On;
            else if (id == "haptics") Haptics.On = !Haptics.On;
            else if (id == "tr" || id == "en")
            {
                Lang.Tr = id == "tr"; RememberMenuScroll(); Layout(); RebuildSettingsInPlace(); return;
            }
            // PM_122: a switch redraws the panel where it is (it used to close and open again, so it vanished a moment)
            if (id == "sound" || id == "music" || id == "haptics") { RebuildSettingsInPlace(); return; }
            _menuSettings.Destroy(); _menuSettings = null;
            if (id != "close") OpenSettings(); else { Gecis136("g_pencere_kapat"); GecisDone136(.4f); UiSounds.AsTok(); UiSounds.Request(UiSounds.Kind.Close); }
        }

        int TotalStars()
        {
            int n = 0;
            for (int i = 0; i < _set.Levels.Count; i++) n += _progress.Stars(i);
            return n;
        }

        /* PM_MESAJ_9 profile box: every piece of a won level is a rescued Jiggle. */
        int SavedJiggles()
        {
            int n = 0;
            for (int i = 0; i < _set.Levels.Count; i++)
            {
                if (!_progress.Won(i)) continue;
                var level = _set.Levels[i];
                n += _previewWins ? level.Pieces.Count : _stats.RescuedFor(level);
            }
            return n;
        }

        /* PM_122: the settings panel drawn again in the same place, with no closing or opening motion and no sound. */
        void RebuildSettingsInPlace()
        {
            if (!Art.On || _menuSettings == null) { OpenSettings(); return; }
            _menuSettings.DestroyNow();
            _menuSettings = new MenuSettings(_world, _screen, CardOrder);
        }

        void OpenSettings()
        {
            if (Art.On)
            {
                if (_menuSettings == null) { UiSounds.AsTok(); UiSounds.Request(UiSounds.Kind.Open); Gecis136("g_pencere"); GecisDone136(.4f); }   // PM_98 §4 (rebuilt in place: no swish); PM_104 §3: Ayarlar's tok
                using (Cost136.Of("panel.settings")) { _menuSettings?.Destroy(); _menuSettings = new MenuSettings(_world, _screen, CardOrder); }
                PanelMotion76.Open(_menuSettings.Root, _screen / 2 + new Vector2(0, 17));   // PM_76: a soft open
                return;
            }
            OpenCard("settings", new Card(_world, _screen, CardOrder, "Settings") { Compact = true }.Title(Texts.Settings)
            .Button("sound", Art.Muted ? Texts.SoundOff : Texts.SoundOn, false)
            .Button("music", Music.On ? Texts.MusicOn : Texts.MusicOff, false)
            .Button("haptics", Haptics.On ? Texts.HapticsOn : Texts.HapticsOff, false)
            .Button("lang", Texts.Language, false)
            .Button("close", Texts.Close, true).Finish());
        }

        AudioSource _audio;
        void PlaySound(string key, float volumeScale = 1f)
        {
            var clip = Art.Sound(key);
            if (clip == null || Art.Muted) return;
            if (_audio == null) _audio = gameObject.AddComponent<AudioSource>();
            if (!Mix107.Admit(clip)) return;
            float g = volumeScale * Mix107.Gain(Mix107.Bus.Sfx);
            Mix107.Log(Mix107.Bus.Sfx, clip.name, g);
            _audio.PlayOneShot(clip, g);
        }

        /* PM_95: a recorded candidate (Sfx95) at its own pitch, on one of a few sources (the pitch is a source's:
           overlapping sounds each keep theirs); false: none chosen (&ses...=0), the old sound plays. */
        readonly AudioSource[] _sfx = new AudioSource[6];
        AudioSource _sfxLate;
        int _sfxNext;
        bool PlaySfx(Sfx95.Kind kind, float volumeScale, float delay = 0, float pitchScale = 1)
        {
            using var _m126 = MSfx126.Auto();
            var clip = Sfx95.Pick(kind, out float pitch);
            if (clip == null) return false;
            pitch *= pitchScale;
            if (SesLog) Debug.Log($"[ses] {kind} {clip.name} {Time.unscaledTime:0.000}");
            if (Art.Muted) return true;
            // PM_100 §3: the game's effects (not the jingles) times &sfx=; over 1 a second copy on the next source, started
            // on the same frame (the same audio clock: the two add up exactly), as a source's volume stops at 1
            bool fx = kind != Sfx95.Kind.Win && kind != Sfx95.Kind.Tick && kind != Sfx95.Kind.Last;
            // PM_107 §C: the effects on their bus (ducked under the clock and the fanfare), the timer's ticks on the UI's,
            // the old win on the fanfare's; the same clip at most twice at once
            if (!Mix107.Admit(clip, pitch)) return true;
            var bus = fx ? Mix107.Bus.Sfx : kind == Sfx95.Kind.Win ? Mix107.Bus.Fanfare : Mix107.Bus.Ui;
            float v = volumeScale * (fx ? Sfx95.Gain : 1) * Mix107.Gain(bus);
            Mix107.Log(bus, clip.name, v);
            AudioSource src;
            if (delay > 0) src = _sfxLate != null ? _sfxLate : _sfxLate = gameObject.AddComponent<AudioSource>();   // its own: not cut by the ring
            else src = NextSfx();
            src.Stop();
            src.clip = clip; src.pitch = pitch; src.volume = Mathf.Min(1, v);
            if (delay > 0) src.PlayDelayed(delay); else src.Play();
            if (v > 1.001f && delay <= 0)
            {
                var twin = NextSfx();
                twin.Stop(); twin.clip = clip; twin.pitch = pitch; twin.volume = Mathf.Min(1, v - 1); twin.Play();
            }
            return true;
        }
        /* PM_102 §2-3: the knock always at one level (no random volume, the pitch +-3 %), 2.5 dB over the slide (its takes
           are made so: Tools/make_sfx102.py); not twice within KnockGap (a piece the finger took to the contact knocks
           there, and its release bounce came 50 ms later: one knock). The slide 1 dB down (Zeyd: "good, 1 dB less"). */
        /* PM_126 §14 (Zeyd: the slide is loud next to the music and the wall's knock): the slide and the exit 2 dB lower
           (x .794): -1 dB (.891) -> -3 dB (.708). The lift-offs (a jam that slides) the same 2 dB. */
        public const float SlideCut126 = .794f;
        public const float ExitLevel = .891f * SlideCut126, KnockGap = .15f;
        float _knockAt = -1;
        bool Knock102()
        {
            if (_knockAt >= 0 && Time.unscaledTime - _knockAt < KnockGap) return Sfx95.On(Sfx95.Kind.Knock);
            _knockAt = Time.unscaledTime;
            return PlaySfx(Sfx95.Kind.Knock, 1f);
        }

        /* PM_105 §2: the knock against a red wall is its own firmer bonk; a chained pair's knock adds the chain's ting and
           rattle (taut), 3 dB under the knock. */
        bool Knock105(bool wall, bool chained)
        {
            bool fresh = !(_knockAt >= 0 && Time.unscaledTime - _knockAt < KnockGap);
            bool played;
            if (wall && Sfx105.On(Sfx105.Kind.Duvar)) { if (fresh) { _knockAt = Time.unscaledTime; PlaySfx105(Sfx105.Kind.Duvar, 1f); } played = true; }
            else played = Knock102();
            if (chained && fresh) PlaySfx105(Sfx105.Kind.ZincirGer, .71f);
            return played;
        }
        bool JamAtWall105(int piece) => _board != null && _drag != null && _drag.Piece == piece && _drag.Direction.HasValue && _board.StopsAtWall(piece, _drag.Direction.Value);
        /* PM_105: a lock opening: the key and the drop (pm105), else PM_72's crack (Sfx95 kilit). */
        bool PlayUnlock105() => PlaySfx105(Sfx105.Kind.KilitAc, 1f) || PlaySfx(Sfx95.Kind.Unlock, 1f);
        /* PM_105: the bang leads the loss sound by this. */
        public const float PatlamaLead105 = .45f;

        /* PM_105 §2: one of the obstacles' sounds on the effects' sources (their own pitch); false: none chosen. */
        bool PlaySfx105(Sfx105.Kind kind, float volumeScale)
        {
            var clip = Sfx105.Pick(kind, out float pitch);
            if (clip == null) return false;
            if (SesLog) Debug.Log($"[ses] {kind} {clip.name} {Time.unscaledTime:0.000}");
            Sfx105Played?.Invoke(kind, clip.name);
            if (Art.Muted) return true;
            if (!Mix107.Admit(clip, pitch)) return true;
            float v = volumeScale * Sfx95.Gain * Mix107.Gain(Mix107.Bus.Sfx);
            Mix107.Log(Mix107.Bus.Sfx, clip.name, v);
            var src = NextSfx();
            src.Stop(); src.clip = clip; src.pitch = pitch; src.volume = Mathf.Min(1, v); src.Play();
            return true;
        }
        public static System.Action<Sfx105.Kind, string> Sfx105Played;

        /* PM_105 §2: the chain's rattle, each frame from the fastest chain on the board. */
        readonly Sfx105.Rattle _rattle105 = new Sfx105.Rattle();
        void Rattle105()
        {
            if (_board == null || _session == null) { Bed106(0); return; }   // PM_107 §B: the last chained pair leaving (the win) still rattles
            // PM_106 §3: the real chain; not while the board settles in (the chain's sag swings as the level opens)
            if (Sfx105.Continuous) { Bed106(Time.unscaledTime < _bedQuietUntil ? 0 : _board.ChainMotion); return; }
            if (_rattle105.Tick(_board.ChainMotion, Time.unscaledDeltaTime, out float level)) PlaySfx105(Sfx105.Kind.Zincir, level);
        }

        /* PM_106 §3: the real chain's bed (Sfx105.Bed): two sources, the new loop fading in over the old one. */
        readonly Sfx105.Bed _bed106 = new Sfx105.Bed();
        readonly AudioSource[] _bedSrc = new AudioSource[2];
        readonly float[] _bedFade = new float[2];
        int _bedCur;
        float _bedEnd = -1, _bedQuietUntil;   // when the playing loop ends (unscaled s; -1: none). Not the source's isPlaying/time: on
                              // WebGL a source just started still says it is not playing for a few frames (the loop
                              // changed every 0.1 s there)
        public static float BedVolume { get; private set; }
        void Bed106(float speed)
        {
            var loops = Sfx105.Continuous ? Sfx105.Takes(Sfx105.Kind.Zincir) : null;
            float left = _bedEnd < 0 ? -1 : Mathf.Max(0, _bedEnd - Time.unscaledTime);
            int start = loops == null ? -1 : _bed106.Tick(speed, Time.unscaledDeltaTime, loops.Length, left);
            BedVolume = _bed106.Volume;
            if (start >= 0)
            {
                _bedCur = 1 - _bedCur;
                var s = _bedSrc[_bedCur] != null ? _bedSrc[_bedCur] : _bedSrc[_bedCur] = gameObject.AddComponent<AudioSource>();
                s.playOnAwake = false; s.loop = false; s.Stop(); s.clip = loops[start];
                bool fresh = left < 0;   // a new movement: anywhere in the loop; at a loop's end: from its start
                s.time = fresh ? Random.Range(0, Mathf.Max(0, loops[start].length - .4f)) : 0;
                s.pitch = .96f + .08f * Mathf.Clamp01((_bed106.Volume - .25f) / .75f);
                _bedEnd = Time.unscaledTime + (loops[start].length - s.time) / s.pitch;
                _bedFade[_bedCur] = 0;
                if (!Art.Muted) s.Play();
                if (SesLog) Debug.Log($"[ses] Zincir {loops[start].name} {Time.unscaledTime:0.000}");
                Sfx105Played?.Invoke(Sfx105.Kind.Zincir, loops[start].name);
            }
            float k = Mathf.Clamp01((_bed106.Volume - .25f) / .75f);
            for (int i = 0; i < 2; i++)
            {
                var s = _bedSrc[i];
                if (s == null) continue;
                _bedFade[i] = Mathf.MoveTowards(_bedFade[i], i == _bedCur ? 1 : 0, Time.unscaledDeltaTime / Sfx105.Bed.Cross);
                if (_bed106.Volume <= 0 || (_bedFade[i] <= 0 && i != _bedCur) || Art.Muted) { if (s.isPlaying) s.Stop(); if (i == _bedCur) _bedEnd = -1; continue; }
                s.volume = Mathf.Min(1, _bed106.Volume * _bedFade[i] * Sfx95.Gain * Mix107.Gain(Mix107.Bus.Bed));
                if (i == _bedCur && s.clip != null) Mix107.LogLevel(Mix107.Bus.Bed, s.clip.name, s.volume);
                s.pitch = .96f + .08f * k;   // a little brighter the faster it goes
            }
        }

        /* The lift-off is 45 ms (the short one 25 ms): each plays when it is over at least 10 ms before the contact. */
        public const float LiftRoom = .055f, LiftShortRoom = .035f;
        AudioSource NextSfx()
        {
            var src = _sfx[_sfxNext] != null ? _sfx[_sfxNext] : _sfx[_sfxNext] = gameObject.AddComponent<AudioSource>();
            _sfxNext = (_sfxNext + 1) % _sfx.Length;
            return src;
        }
        /* PM_100 §2: &seslog=1 logs every effect played ([ses] kind take time), for the jam-and-exit recording. */
        static bool SesLog => Host.Current?.Query("seslog") == "1";

        AudioSource _late;
        void PlaySoundLater(string key, float delay)   // the win fanfare waits for the last piece's long sparkle
        {
            var clip = Art.Sound(key);
            if (clip == null || Art.Muted) return;
            if (_late == null) _late = gameObject.AddComponent<AudioSource>();
            _late.clip = clip; _late.volume = Mix107.Gain(Mix107.Bus.Sfx);
            Mix107.Log(Mix107.Bus.Sfx, clip.name, _late.volume);
            _late.PlayDelayed(delay);
        }

        // PM_73: dragged exits waiting for the edge (piece -> when removed); a lock freed by that same move
        readonly System.Collections.Generic.Dictionary<int, (float at, bool unused)> _pendingExits = new System.Collections.Generic.Dictionary<int, (float, bool)>();
        int _exitFrame = -1;
        bool _unlockPending;
        /* PM_104 §2: the slide follows the piece's speed: a fast flick a little brighter and shorter (pitch up to +4 %,
           +1 dB), a slow push a little softer (-4 %, -1 dB); speed in cells/s at release, below 0: not known (as before). */
        public const float ExitSlow = 5, ExitFast = 35;
        public static (float pitch, float volume) ExitBySpeed(float cells)
        {
            if (cells < 0) return (1, 1);
            float k = Mathf.Clamp01((cells - ExitSlow) / (ExitFast - ExitSlow));
            return (Mathf.Lerp(.96f, 1.04f, k), Mathf.Lerp(.89f, 1.12f, k));
        }
        /* PM_106 §2: Block Out's exits keep one pitch (measured: hypothesis 3 false). &cikisperde=1 tries the ladder
           anyway: each exit a semitone up, back to the start after LadderSteps, from the start again after a jam or a
           loss (and each level). */
        public const int LadderSteps = 5;
        int _ladder106;
        static bool Ladder106 => Host.Current?.Query("cikisperde") == "1";
        public static float LadderPitch(int step) => Mathf.Pow(2, (step % LadderSteps) / 12f);
        void ResetLadder106() => _ladder106 = 0;
        void ExitSound(bool bomb, bool last, bool unlocked, bool lastTap = true, float speedCells = -1)
        {
            var (exitPitch, exitVol) = Sfx95.ExitFixed ? (1f, 1f) : ExitBySpeed(speedCells);   // PM_106: q-u always the same
            if (Ladder106 && !bomb) { exitPitch *= LadderPitch(_ladder106); _ladder106 = (_ladder106 + 1) % LadderSteps; }
            // PM_99 §4: the last piece leaves with the ordinary exit sound (no sound of its own); the fanfare follows
            // PM_74: the tick (every exit) was the loudest sound (-14 dB peak window); -4 dB, the defuse -1.5 dB
            // PM_100 §3: the bomb's defuse and the lock at the effects' level (pm100), the exit as well
            if (P21JuiceView.Enabled && (bomb ? !PlaySfx(Sfx95.Kind.Bomb, 1f) : !PlaySfx(Sfx95.Kind.Exit, ExitLevel * exitVol, 0, exitPitch))) PlaySound(bomb ? "pm72-defuse" : "pm72-tick", bomb ? .85f : .62f);
            if (unlocked && !PlayUnlock105()) PlaySound("pm72-unlock");
            if (!last) Haptics.Play(bomb ? Haptics.Kind.Medium : Haptics.Kind.Light);
            else if (lastTap) Haptics.Play(Haptics.Kind.Success);   // otherwise Finished taps
        }
        public static bool ExitAtRelease126 = true;
        void OnExitBurst(int piece, bool bomb, bool last, bool unlocked)
        {
            if (!_pendingExits.TryGetValue(piece, out var pending)) return;
            _pendingExits.Remove(piece);
            Result133("exit", .35f);   // PM_133 §1: its burst at the edge
            bool freed = _unlockPending; _unlockPending = false;
            if (pending.unused) { if (freed && !PlayUnlock105()) PlaySound("pm72-unlock"); return; }   // PM_126 §15: the slide already played
            ExitSound(bomb, last && _session.Outcome == Outcome.Win, freed, speedCells: _board != null ? _board.ExitSpeedCells : -1);
        }
        /* An exit that never reached the edge on screen (the board was rebuilt) still gets its sound. */
        void FlushExits()
        {
            if (_pendingExits.Count == 0) return;
            foreach (var kv in new System.Collections.Generic.List<System.Collections.Generic.KeyValuePair<int, (float at, bool unused)>>(_pendingExits))
                if (Time.unscaledTime - kv.Value.at > .6f || _board == null)
                {
                    _pendingExits.Remove(kv.Key);
                    bool last = _session.IsOver && _session.Outcome == Outcome.Win && _pendingExits.Count == 0;
                    if (kv.Value.unused) { if (_unlockPending && !PlayUnlock105()) PlaySound("pm72-unlock"); }   // PM_126 §15
                    else ExitSound(_session.Level.Bombs.ContainsKey(kv.Key), last, _unlockPending);
                    _unlockPending = false;
                }
        }

        void OnEvent(GameEvent e)
        {
            using var _m126 = MEvent126.Auto();
            // PM_126 §18: the clock's tick (every second) left the board as it was; it re-ran the wand's whole test
            // (WandCanHelp: board copies and tries, hundreds of KB of garbage) once a second on every wand level
            if (e.Kind != EventKind.TimeTick) _wandIdleDirty = true;
            if (e.Kind == EventKind.PieceRemoved) _praisePiece140 = e.Piece;   // PM_140 §1b.2
            OnP21TutorialEvent(e);
            OnP21LockedAttempt(e);
            OnChainBroken132(e);
            _hud?.OnEvent(e, _session);
            if (_zeydbotSet && e.Kind == EventKind.Jammed && _session.TutorialMove) WriteMove("tut", e.Piece, _drag?.Direction?.ToString());
            else if (_zeydbotSet) RecordMove(e);
            OnEvent135(e);
            if (e.Kind == EventKind.Jammed || (e.Kind == EventKind.PieceRemoved && !e.ByHammer)) _tutorialClockHold = false;
            if (e.Kind == EventKind.Jammed) Jammed131(e.Piece);   // PM_131 §4.2: the red contact, if the touch did not show it
            if (e.Kind == EventKind.Jammed && TutorialActive && _tutorialSteps[_tutorialAt].tur == "hata" &&
                _tutorialUntil < 0 && e.Piece == _tutorialMove.Piece)
            {
                JammedStep130(_tutorialSteps[_tutorialAt]);   // PM_127: the next step comes by itself; PM_130: after `bekle`
                JamStep133();   // PM_133 §1: the box goes; the stuck line 1.0 s after the red (TickTempo133)
            }
            if (e.Kind == EventKind.TimeAdded) _hud?.ShowTimeBonus(e.Value);
            // PM_74: the test link keeps its 999 (no inventory write) but a booster lesson still ends on the use; it used to
            // stay on the "tap the booster" step there, and that step takes every tap (nothing else could be pressed).
            if (_inventory != null && e.Kind == EventKind.BoosterUsed)
            {
                if (_trainingUse == e.Booster)
                {
                    if (!_testMode)
                    {
                        _inventory.Complete(e.Booster);
                        // PM_133 §3: the lesson's use is free and the opening count stays (3); PM_130's +1 is gone
                        _session.SetStock(e.Booster, _inventory.Stock(e.Booster));
                    }
                    _trainingUse = null;
                    _tutorialClockHold = !P21Boosters || !_session.ClockStarted;
                    _tutorialUntil = Time.unscaledTime + .2f;
                    if (TutorialActive) LessonDone127(_tutorialSteps[_tutorialAt]); else _spotlight?.Success();
                }
                else { if (!_testMode) _inventory.Spend(e.Booster); _tutorialClockHold = false; }
            }
            if (e.Kind == EventKind.PieceRemoved && _board != null && _board.IsChained(e.Piece)) ChainSound133("exit");   // PM_133 §5.2: the pair leaves with its chain
            // PM_133 §1: the results that play before any new line
            switch (e.Kind)
            {
                case EventKind.PieceRemoved: Result133(e.ByHammer ? "break" : "exit", e.ByHammer ? .9f : .5f); break;
                case EventKind.NailFreed: case EventKind.ValveReleased: Result133("lock", LockOpenSeconds140); break;   // PM_140: the lock's break (was 1.0 s)
                case EventKind.JointCut: Result133("cut", BoardView.MeltSeconds); break;   // PM_140: the linger shows, nothing waits for it
                case EventKind.JointsReshuffled: Result133("wand", BoardView.MeltSeconds); break;
                case EventKind.Finished when e.Outcome == Outcome.Bomb: Result133("blast", BombMotion.BlastSeconds133); break;
            }
            if (e.Kind == EventKind.ValveReleased) _bar?.Notice(Texts.NailReleased, 1.6f);   // web says "söktü"; PM: grammar fix
            if (e.Kind == EventKind.PieceRemoved)
            {
                _praisePiece140 = e.Piece;   // PM_140 §1b.2: "Great!" where it was
                if (TutorialActive && _tutorialSteps[_tutorialAt].tur == "surukle" && (_tutorialSteps[_tutorialAt].oneri
                        ? _tutorialUntil < 0 && OneriDone140(_tutorialSteps[_tutorialAt])   // PM_140 §1b.4: any piece (or once open)
                        : e.Piece == _tutorialMove.Piece))
                {
                    _tutorialUntil = Time.unscaledTime + .3f;
                    LessonDone127(_tutorialSteps[_tutorialAt]);
                }
                else if (TutorialActive && _tutorialSteps[_tutorialAt].tur == "serbest" && string.IsNullOrEmpty(_tutorialSteps[_tutorialAt].booster) && _tutorialUntil < 0)
                {
                    _tutorialUntil = Time.unscaledTime + .3f;   // PM_130 §2.2: the player's own move
                    LessonDone127(_tutorialSteps[_tutorialAt]);
                }
                else if (!TutorialActive) DismissTask130();
                else if (_session.Level.Tutorial > 0) ShowTutorialStep();
            }
            // Codex sounds (preview art only; silent when Art is off)
            // PM_MESAJ_19: no sound per piece; the jam keeps its knock; the last piece gets the whole sparkle, then the fanfare
            // PM_72: every exit a short tick and a light tap; a bomb piece a defuse sound and a medium tap; a lock
            // breaking a crack and a light tap; a jam a very short weak tap; the last piece the success tap (Finished).
            // PM_73: a dragged exit plays at the moment the piece crosses the edge (BoardView.ExitBurst, with the spark
            // and the breath); a hammer or any other removal plays now.
            if (e.Kind == EventKind.Jammed || (e.Kind == EventKind.Finished && e.Outcome != Outcome.Win)) ResetLadder106();   // PM_106
            if (e.Kind == EventKind.PieceRemoved)
            {
                bool last = _session.Board.PresentCount == 0;
                bool bomb = _session.Level.Bombs.ContainsKey(e.Piece);
                // PM_126 §15 (Zeyd: "the slide's sound comes ~.3 s late; it should come the moment I push"): the slide
                // plays on the frame the piece starts to move (the release or the flick), not when it crosses the edge
                // (PM_73); the edge keeps the spark, and a lock freed by the move still opens with its sound there.
                // &sesan=0: at the edge, as before.
                if (!e.ByHammer && P21JuiceView.Enabled && _board != null)
                {
                    _pendingExits[e.Piece] = (Time.unscaledTime, ExitAtRelease126);
                    _exitFrame = Time.frameCount;
                    if (SesLog) Debug.Log($"[ses] birakma {e.Piece} {Time.unscaledTime:0.000}");
                    if (ExitAtRelease126) ExitSound(bomb, last, false);   // the chosen exit (u) is Block Out's: one pitch and level, the speed does not matter
                }
                // PM_104 §1: a piece the hammer removes has the hammer's blow and crumbs (BoosterSounds102), not the slide too
                else if (e.ByHammer && !bomb && BoosterSounds102.On(BoosterSounds102.Part.CekicVurus)) { if (!last) Haptics.Play(Haptics.Kind.Light); }
                else ExitSound(bomb, last, false, lastTap: false);
            }
            if (e.Kind == EventKind.NailFreed && _session.Level.Lesson == "lock" && !TutorialActive) LessonToast126(e.Piece, Texts.TutorialCopy("lock_open"));   // PM_126 §5 (PM_130: the show's box says it)
            if (e.Kind == EventKind.PieceRemoved && _session.Level.Lesson == "bomb" && _session.Level.Bombs.ContainsKey(e.Piece)) LessonToast126(e.Piece, Texts.TutorialCopy("bomb_clear"));
            if (P21JuiceView.Enabled && e.Kind == EventKind.NailFreed)
            {
                if (_exitFrame == Time.frameCount && _pendingExits.Count > 0) _unlockPending = true;
                else { if (!PlayUnlock105()) PlaySound("pm72-unlock"); Haptics.Play(Haptics.Kind.Light); }
            }
            // PM_104 §1: the scissors' cut has its own snip (BoosterSounds102, makas c); the old tok only without one
            else if (P21JuiceView.Enabled && e.Kind == EventKind.JointCut) { if (!BoosterSounds102.On(BoosterSounds102.Part.MakasKesim)) PlaySound("piece"); }
            // PM_75: a stuck piece that slides first knocks at the contact (BoardView.ContactHit), not here
            else if (e.Kind == EventKind.Jammed && !(_board != null && _drag != null && _drag.Piece == e.Piece && _board.WillSlide(e.Piece, _drag.Direction)))
            { if (!Knock105(JamAtWall105(e.Piece), _board != null && _board.IsChained(e.Piece))) PlaySound("piece"); Haptics.Play(Haptics.Kind.Jam); }   // PM_102 §2: no room to slide: the same knock (it was -3 dB)
            else if (e.Kind == EventKind.Finished && e.Outcome == Outcome.Win) { if (!P21WinArt) PlaySoundLater("win", .7f); }   // PM_96: the fanfare starts with the win screen
            else if (e.Kind == EventKind.Finished && e.Outcome == Outcome.Bomb) { _blastAt133 = Time.unscaledTime + Blast133.FlashFor; Music.Duck(true); }   // PM_133 §4: the bang with the shards (TickTempo133), then the loss
            else if (e.Kind == EventKind.Finished && e.Outcome != Outcome.Quit) { PlaySound("loss"); Music.Duck(true); }   // PM_96: the level's music at 40 % under the loss
            if (e.Kind != EventKind.Finished) return;
            if (LossRewinds130(e)) return;   // PM_130 §2.1: a lesson's practice is never lost
            Debug.Log($"[input] flick={_flickInputs} drag={_dragInputs}");
            if (ContinueEnabled && (e.Outcome == Outcome.Time || e.Outcome == Outcome.Bomb))
                _continueOffer = _continueRules.Offer(e.Outcome == Outcome.Time ? ContinueKind.Time : ContinueKind.Bomb,
                    _session.Continues, _session.Level.TimerSeconds, _save.Coins);
            if (_continueOffer != null) _deferredLoss = _session.Record;
            else CommitFinished();
            _drag?.Cancel();
            _boosters?.Disarm();
            _selected21 = null;
            if (P21Boosters && e.Outcome != Outcome.Win)
            {
                _effect21 = null;
                _clockAge21 = -1;
                if (_trainingUse.HasValue)
                {
                    _trainingUse = null;
                    _session.FreeUse = null;
                }
            }
            if (e.Outcome == Outcome.Quit) return;
            if (e.Outcome != Outcome.Win && e.Outcome != Outcome.Bomb) Haptics.Play(Haptics.Kind.Error);   // PM_86 §4: time up, a loss (the bomb's at its blast, PM_133 §4)
            if (e.Outcome == Outcome.Win && _pendingExits.Count == 0) Haptics.Play(Haptics.Kind.Success);   // a dragged last piece taps at the edge
            // PM_133 §4: a bomb's card after its blast (flashes .45 s, shards .5 s) and a breath
            _endAt = Time.unscaledTime + (e.Outcome == Outcome.Win ? .35f : e.Outcome == Outcome.Bomb ? BombMotion.BlastSeconds133 + .4f : .5f);
            // PM_MESAJ_18: the pieces are out, the painting is free; it stays whole for a second before the card
            if (!P21WinArt && e.Outcome == Outcome.Win && _paintSet && _board != null && _board.Image != null) { ShowFinishedPicture(true); _endAt += 1f; }
        }

        // Only this method commits an outcome; offered losses wait here until a decision.
        void CommitFinished()
        {
            // PM_136 §1.1 (b, d): the level's end is the transition's start (a quit is already measured from its tap)
            if (_session.Outcome == Outcome.Win) Gecis136("b_kazanma");
            else if (_session.Outcome == Outcome.Time || _session.Outcome == Outcome.Bomb) Gecis136("d_kaybetme");
            using var cost136 = Cost136.Of("commit");
            _log.Add(_session.Record);
            if (!_previewWins)
            {
                _stats.Add(_session.Record, _session.Level.TimerSeconds, Mathf.RoundToInt(_playReal126));
                // PM_126 §18: one perf row per attempt (the frames while the level was on the screen)
                if (_perf126.Enough)
                    SlTelemetry.Emit("perf", value: _perf126.Json(DeviceInfo.LowPower(), DeviceInfo.Thermal(), SystemInfo.deviceModel),
                        level: _session.Level.Number, levelId: _session.Level.Id);
                _perf126.Reset();
                using (Cost136.Of("save.stats")) _stats.Save(Host.Current.Store);
            }
            if (!_previewWins) using (Cost136.Of("save.log")) _save.Store(_log);
            if (!_previewWins && P21WinArt && _session.Outcome == Outcome.Win) _save.RecordChestWin21(_session.Level.Number);
            // G8: the attempt that gets the 👍/👎 question waits for the answer (or the card closing)
            // before its row goes; asked once per level, on the win or after the third loss
            string levelId = _session.Level.Id;
            // PM_MESAJ_41 (Zeyd): no end-of-level rating; the row goes with empty zorluk_puani/keyif, set_rating stays unused
            const bool askRatings = false;
            bool ask = askRatings && !_showSet && SetFlags.AskFun && FunAsk.ShouldAsk(_session.Outcome, _save.LossesOf(levelId), _save.WasFunAsked(levelId));
            if (SetFlags.AskFun && (_session.Outcome == Outcome.Time || _session.Outcome == Outcome.Bomb)) _save.RecordLoss(levelId);
            _askFun = ask;
            _askHard = askRatings && _session.Outcome != Outcome.Quit && !_showSet && AskHardNow(levelId);
            if (_askHard) HardAsked(levelId);                       // asked once per level (cohort), answered or skipped
            if (ask) _save.MarkFunAsked(levelId);
            // PM_MESAJ_29: the row goes now, empty answers; the 1-10 and 👍/👎 fill it later (rpc/set_rating)
            _rated = ask || _askHard ? (_session.Record, _rowId) : null;
            using (Cost136.Of("tel.plays")) _telemetry.Finished(_session.Record, _rowId);
            using (Cost136.Of("tel.attempt")) Finished135();
            if (Host.Debug) Debug.Log("[attempt] " + _session.Record);
            if (!_previewWins && ContinueEnabled && _session.Outcome == Outcome.Win)
                _save.SetCoins((int)System.Math.Min(int.MaxValue, (long)_save.Coins + _continueRules.WinCoins));
            if (!_previewWins && _slSet && _session.Outcome == Outcome.Win)   // PM_83: the hard level bonus
                _save.SetCoins((int)System.Math.Min(int.MaxValue, (long)_save.Coins + ChestEconomy.HardBonus(_session.Level, Live.Config)));
            if (!_previewWins && _session.Outcome == Outcome.Win) Ads.CountWin();   // PM_81: towards the next interstitial
            if (_session.Continues > 0) RecordContinueFinal(_session.Record, true);
        }

        void ShowContinue()
        {
            CancelCardTap();
            _continuePanel?.Destroy();
            bool adOffer = OfferAdContinue81();
            if (adOffer) Ads.Offered(AdPlacement.R1Continue, _continueOffer);   // PM_118: once per time-up offer, not per redraw
            _continuePanel = new ContinuePanel(_world, _screen, _safe, CardOrder + 100,
                _continueOffer, _save.Coins, Host.Current.Query("devamhayir") == "1", _continuePreview, adOffer);
        }

        void CloseContinue()
        {
            _continuePanel?.Destroy();
            _continuePanel = null;
            _continueOffer = null;
            _continuePreview = false;
        }

        void ResolveContinue(string decision, bool showResult = true)
        {
            if (_continuePreview) { CloseContinue(); return; }
            if (_deferredLoss == null || _continueOffer == null) return;
            var offer = _continueOffer;
            int before = _save.Coins;
            if (decision == "accepted" && before < offer.Price) { UiSounds.Request(UiSounds.Kind.Dull); return; }   // PM_98 §4: too little gold
            bool ad = decision == "ad";   // PM_81 R1: the same continue, paid with an ad
            if (decision == "accepted" || ad)
            {
                if (!ad) _save.SetCoins(before - offer.Price);
                if (!_session.Continue(offer.Seconds, _continueRules.BombFuse)) { _save.SetCoins(before); return; }
                RecordContinueDecision(offer, before, "accepted", ad ? "ad" : "gold");
                if (!ad) Haptics.Play(Haptics.Kind.Success);   // PM_86 §4: a continue bought (an ad's reward taps in Ads)
                _endAt = -1;
                _deferredLoss = null;
                CloseContinue();
                CloseCard();
                Music.Duck(false);   // PM_96: play goes on, so does its music
                if (P21Boosters && TutorialActive && _spotlight == null) ShowScriptedTutorial();
                RefreshPlaying();
            }
            else
            {
                RecordContinueDecision(offer, before, decision);
                _endAt = -1;
                _deferredLoss = null;
                CloseContinue();
                CommitFinished();
                if (showResult) ShowResult();
            }
        }

        void RecordContinueDecision(ContinueOffer offer, int coinsBefore, string decision, string type = "gold")
        {
            if (!_continueSender.Enabled) return;
            string id = System.Guid.NewGuid().ToString("N");
            // PM_81: continue_type (gold / ad) only in the soft launch's rows (docs/sql/019 adds the column)
            _continueQueue.Add(id, ContinueRow.Json(id, _rowId, _save.Player, _deferredLoss,
                _deferredLoss.Continues + 1, offer.Kind == ContinueKind.Time ? "time" : "bomb",
                type == "ad" ? 0 : offer.Price, offer.Seconds, coinsBefore, decision, TelemetryMeta.SoftLaunch(Cohort) ? type : null));
            if (!_pageHidden) SendSoon136(_continueSender);
        }

        void RecordContinueFinal(AttemptRecord record, bool flush)
        {
            if (!_continueSender.Enabled) return;
            string id = _rowId + ":final";
            _continueQueue.Remove(id);
            _continueQueue.Add(id, ContinueRow.Json(id, _rowId, _save.Player, record, record.Continues,
                "final", 0, 0, _save.Coins, record.Result == "win" ? "won_after_continue" : record.Result));
            if (flush && !_pageHidden) SendSoon136(_continueSender);
        }

        /* The level's picture: its own (G1) or, in SET40 v3, painting-NN for level N (manifest order). */
        string ImageOf(int index) =>
            index < 0 || index >= _set.Levels.Count || _p21Flow && index < 2 ? null : _set.Levels[index].Image ?? (_paintSet ? $"painting-{index + 1 - (_p21Flow ? 2 : 0):00}" : null);

        /* The whole picture over the emptied board, as one flat-edged piece. */
        void ShowFinishedPicture(bool pop)
        {
            var lv = _session.Level;
            float c = _board.Cell;
            var holder = new GameObject("finished").transform;
            holder.SetParent(_board.transform, false);
            holder.localPosition = Draw.W(lv.Width * c / 2, lv.Height * c / 2);
            PicturePiece.Create(holder, _board.Image, new Vector2(lv.Width * c, lv.Height * c), 1250);
            if (pop) Tweens.Run(holder, .3f, t => { if (holder != null) holder.localScale = Vector3.one * Mathf.Lerp(.9f, 1f, 1 - (1 - t) * (1 - t)); });
        }

        // ---- layout -----------------------------------------------------------------------

        void Layout()
        {
            var steps = LayoutSteps();
            while (steps.MoveNext()) { }
        }

        /* PM_138 §1: Layout in steps (the level's build yields between its parts; see StartLevelSteps). */
        IEnumerator<int> LayoutSteps()
        {
            var layoutPerf = PerfOn ? System.Diagnostics.Stopwatch.StartNew() : null;
            bool firstPlay136;
            using (Cost136.Of("layout"))
            {
                // the visit's first level layout (an early layout before the levels were in, in Menu mode, used up the old "first
                // layout" check: build 4's log had no warm-up at all)
                firstPlay136 = _mode == Mode.Playing && !_laidOut136; if (_mode == Mode.Playing) _laidOut136 = true;
                // PM_137 §2: a level laid out is the level's warm-up (WarmLevelOnce on the first menu cost 8-18 ms in the return's frame)
                if (_mode == Mode.Playing && Keep137On) _warmed = true;
                _screenPx = ForcedScreen127 ?? new Vector2Int(Screen.width, Screen.height);
                _dpr = ForcedScreen127.HasValue ? ForcedDpr127 : Mathf.Max(1f, Host.Current.PixelRatio);
                _screen = new Vector2(_screenPx.x, _screenPx.y) / _dpr;
                _safe = Host.Current.SafeInsets / (Application.isEditor ? _dpr : 1f);
            }
            var build = BuildSteps(false);
            while (true)
            {
                bool more;
                using (Cost136.Of("layout")) more = build.MoveNext();
                if (!more) break;
                yield return 0;
            }
            using (Cost136.Of("layout"))
            {
                _celebration?.Layout(_screen);
                _win21?.Layout(_screen, WinTargets21());
                if (_continuePreview || _deferredLoss != null && _endAt < 0) ShowContinue();
            }
            if (layoutPerf != null) Debug.Log($"[perf] layout {layoutPerf.Elapsed.TotalMilliseconds:0.0} ms (mode {_mode})");
            if (firstPlay136)
            {
                yield return 0;
                using (Cost136.Of("layout")) WarmMenuOnce136();   // PM_136: a visit that starts in a level (its first frame is long anyway)
            }
        }

        /* immediate: screenshots build several screens in one frame, so the
           old world must be gone before the next one is drawn. */
        void Build(bool immediate = false)
        {
            var steps = BuildSteps(immediate);
            while (steps.MoveNext()) { }
        }

        /* PM_138 §1: a level's build yields between its parts (the board's own build too); a menu's never does. */
        IEnumerator<int> BuildSteps(bool immediate)
        {
            RememberMenuScroll();
            // PM_137 §2: the menu left for a level is kept out of sight (MenuKeep137) and is the menu again on the return
            if (!immediate && _mode == Mode.Playing && CanKeep137()) Stash137();
            else if (_world != null) { if (immediate) DestroyImmediate(_world.gameObject); else DestroySoon136(_world.gameObject); }
            _menuFade137 = null;
            bool reuse = !immediate && _mode == Mode.Menu && Art.On && Fits137(_keep137);
            if (_mode == Mode.Menu && !reuse) Drop137();   // one that no longer fits (the screen, the language ...)
            _world = reuse ? _keep137.World : new GameObject("World").transform;
            CancelCardTap();
            _continuePanel = null;
            _card = null; _cardKind = null; _menu = null; _list = null; _board = null; _hud = null; _bar = null;
            _tabs = null; _collection = null; _levelsMap = null; _paintingDetail = null; _menuSettings = null;
            _jiggles = null; _achievements = null; _profileCard = null; _loss74 = null;
            _pages = null; _pageAnim = _swipe = false; MenuTabs.Sliding = false;
            _menuPointer = _menuDragging = _tabAnimating = false;
            _jointsShown = false;

            _cam.orthographic = true;
            _cam.orthographicSize = _screen.y / 2;
            _cam.transform.position = new Vector3(_screen.x / 2, -_screen.y / 2, -10);
            if (!reuse) Background();

            if (_mode == Mode.Menu)
            {
                var menuSafe = _safe;
                if (Art.On)
                {
                    menuSafe.y += 4;   // PM_MESAJ_27 A1: the header from the safe top + 8 pt (its 60 pt tiles centre 34 pt below)
                    var achievements = CurrentAchievements();
                    int completed = Achievements.Completed(achievements);
                    int.TryParse(Host.Current.Store.Get("rs_ach_seen"), out int seen);
                    if (_tab == MenuTab.Trophies && !_levelsMapOpen)
                    {
                        if (!_previewWins && completed != seen) { Host.Current.Store.Set("rs_ach_seen", completed.ToString()); Host.Current.Store.Save(); }
                        seen = completed;
                    }
                    if (reuse) using (Cost136.Of("menu.keep")) Restore137(Mathf.Max(0, completed - seen));   // PM_137 §2
                    else
                    {
                        _badge137 = Mathf.Max(0, completed - seen);
                        using (Cost136.Of("menu.tabs")) _tabs = new MenuTabs(_world, _screen, _safe, _tab, BarOrder + 100, _badge137);
                        float bottom = _tabs.Top - 28;
                        var pageSafe = menuSafe;
                        menuSafe.w = _screen.y - _tabs.Top;   // Home: the Level button sits 16 pt above the bar
                        if (_levelsMapOpen) _levelsMap = new LevelsMap(_world, _screen, menuSafe.y, bottom, _set.Levels, _progress, _images, HudOrder, _mapOffset);
                        else using (Cost136.Of("menu.pages")) BuildPages88(pageSafe, menuSafe, bottom);   // PM_88 §3: the four pages side by side
                    }
                }
                if (!Art.On)
                {
                    _menu = new Screens.Menu(_world, _screen, menuSafe, _p21Flow ? _progress.Next() + 1 : _set.Levels[MenuNext82()].Number, HudOrder, _newArt, _save.Player, SavedJiggles(), TotalStars(), _showSet ? "Demo" : null, _set.Levels[MenuNext82()].Hard, levelsButton: _testMode || !_p21Lessons, coins: _save.Coins,
                        veryHard: _set.Levels[MenuNext82()].Role == "veryhard");
                    HomeExtras();
                }
                MenuArt.Busy = () => this != null && _mode == Mode.Playing;
                using (Cost136.Of("menu.preload")) MenuArt.Instance.Preload();
                using (Cost136.Of("menu.warm")) WarmLevelOnce();
                using (Cost136.Of("menu.arc")) ArcAssets76.Preload(this, transform);   // PM_76: the dive's views and the corridor's layers, ahead of time
                if (_menuEnter && _menu != null && Art.On)
                {
                    _menuEnter = false;
                    using (Cost136.Of("menu.enter")) MenuEnter76.Run(_menu.Root, _tabs?.Root, _screen, _menuEnterVeil, Draw.Hex("#0E2244"), CardOrder + 50);
                    _menuEnterVeil = false;
                }
            }
            else
            {
                Perf("world");
                yield return 0;
                _hud = new Hud(_world, _screen.x, _safe.y + BodyPad, HudOrder, _screen, _safe.y, _session, UseHud54);
                Perf("hud");
                _hud.SetLevel(_p21Flow ? _index + 1 : _session.Level.Number);
                var origin = PlayingBoardPlacement(_screen, _safe, _session.Level, out float cell);
                yield return 0;
                // PM_138: the board's own build in steps too; _board is set once it is whole
                var board138 = BoardView.Begin(_world, _session, cell, origin, P21Boosters);
                var boardSteps = board138.BuildSteps();
                while (boardSteps.MoveNext()) yield return 0;
                _board = BoardView.Finish(board138);
                _board.ContactHit = _ => { if (!Knock105(_board.LastContactWall, _board.LastContactChained)) PlaySound(Art.Sound("pm75-tok") != null ? "pm75-tok" : "piece", .9f); Haptics.Play(Haptics.Kind.Jam); };
                _board.Touched131 = ContactFlash131;   // PM_131 §4.2
                // PM_100 §2: a jam that slides first: a short soft lift-off as it sets off, over before the knock at the
                // contact (a slide too short for both: the knock alone)
                _board.SlideStart = (_, slide) =>
                {
                    if (SesLog) Debug.Log($"[ses] kayma {slide * 1000:0} ms temasa");
                    if (slide >= LiftRoom) PlaySfx(Sfx95.Kind.Lift, SlideCut126);
                    else if (slide >= LiftShortRoom) PlaySfx(Sfx95.Kind.LiftShort, SlideCut126);
                };
                Perf("board");
                _board.ExitBurst = OnExitBurst;
                _pendingExits.Clear();
                // Zeyd 2026-10-26 chose the thick dark navy edge (#06161D, 1.5x rim, 80 % cream band, soft halo) for painted boards
                Shader.SetGlobalFloat("_RSEdge", _showSet || _paintSet ? 1 : 0);
                if (_showSet)
                {
                    var paint = Art.Texture("painting-test-01");
                    if (paint != null) _board.SetImage(paint);
                }
                // PM_MESAJ_18: SET40 v3 levels wear their own painting; until (or unless) it arrives the board is plain
                string image = _showSet ? null : ImageOf(_index);
                if (image != null)
                {
                    var board = _board;
                    var ready = _images.Get(image, t => { if (board != null && _board == board) board.SetImage(t, .25f); });
                    if (ready != null) _board.SetImage(ready);
                }
                if (_session.IsOver && _session.Outcome == Outcome.Win && _paintSet && _board.Image != null) ShowFinishedPicture(false);
                _drag = new DragModel(new SessionDragTarget(_session), cell);
                _bedQuietUntil = 0;   // PM_107 §B: the player moves a piece: the chain is heard from the first touch
                Perf("image+drag");
                yield return 0;
                _bar = new BoosterBar(_world, _screen, _safe.w, BarOrder, UseHud54);
                _wandIdleDirty = true;
                Perf("bar");
                yield return 0;
                if (_session.Level.Tutorial > 0 || TutorialActive) ShowTutorialStep();
                if (_introOpen) OpenCard("intro", Screens.Intro(_world, _screen, _session.Level, CardOrder, P21ObstacleLesson));
                else if (_session.IsOver && _endAt < 0 && _celebration == null && _deferredLoss == null) ShowResult();
                RefreshPlaying();
                Perf("refresh");
                yield return 0;
                BuildP21Tutorial();
                Perf("tutorial");
                yield return 0;
                BuildBoosters21();
                Perf("boosters");
            }

            if (Host.Debug && Host.Current.Query("hud") != "0")   // ?hud=0: clean QA shots
            {
                _debug = TextView.Create(_world, "debug", "", 11, Draw.Hex("#8fb2b3"), false,
                                         TMPro.TextAlignmentOptions.Left, DebugOrder);
                // in the gap between the strip and the tray, clear of the booster bar
                float dy = _safe.y + BodyPad + Hud.TopPad + Hud.Height + 14;
                _debug.transform.localPosition = Draw.W(Hud.Side + 5, dy);
            }
            if (Host.Current.Query("fps") == "eski")   // PM_136 §1.5: &fps=1 shows FpsOverlay136 (GameRoot.Perf136)
            {
                _fpsLabel = TextView.Create(_world, "fps", "FPS --", 13, Palette.Cream, true,
                                            TMPro.TextAlignmentOptions.Left, DebugOrder).Outline(Palette.Navy, .25f);
                _fpsLabel.transform.localPosition = Draw.W(Hud.Side + 5, _safe.y + BodyPad + Hud.TopPad + Hud.Height + 14);
            }
        }

        /* The web game's sizeCell and flex placement: the board's top-left in
           points and the cell size. Safe insets play the role of the body's
           env(safe-area-inset-*) padding. */
        Vector2 PlayingBoardPlacement(Vector2 screen, Vector4 safe, LevelData l, out float cell)
        {
            if (!UseHud54) return BoardPlacement(screen, safe, l, out cell);
            // PM_132 §1 (Zeyd: "why did they shrink the levels?"): a lesson's board stands where and as big as the
            // same board in play (&ders=0), its show and its practice alike; the boxes and the scenes find room
            // around it and on its dark (TutorialSpotlight.PlaceFoot131). PM_131's bands are gone.
            return Hud54BoardPlacement(screen, safe, l, out cell, P21OpeningLesson);
        }

        /* The p22 board placement (Hud54 layout); public for the screenshot tour (Pm72Tour). */
        /* PM_74: the gold frame reaches FrameBand past the cells; BoardAir more is kept clear on every side (screen
           edges, HUD, booster bar), so a wide board no longer touches the screen edge. */
        public const float FrameBand = 18.2f, BoardAir = 12f;
        public static Vector2 Hud54BoardPlacement(Vector2 screen, Vector4 safe, LevelData l, out float cell, bool openingLesson = false, bool chatOnTop = false,
            float bandTop = 0, float bandBottom = 0, float minScale = 1, float bandTopMin = -1, float bandBottomMin = -1, float minCell = 44)
        {
            cell = BoardSizing.CellSize(screen, safe, l);
            cell = Mathf.Min(cell, Mathf.Floor((screen.x - safe.x - safe.z - 2 * (FrameBand + BoardAir)) / l.Width));
            float top = Hud54.TopBottom(screen, safe.y), bottom = Hud54.ButtonsTop(screen, safe.w);
            if (bandTop > 0 || bandBottom > 0)
            {
                // PM_131 §2: the bands first (band 1 under the HUD, band 3 over the bar, each from the frame's edge);
                // the board as big as what is left lets it be, down to minScale of its own size, never under 44 pt
                float natural = cell;
                float Need(float c) => bandTop + bandBottom + l.Height * c + 2 * Mathf.Max(FrameBand, c * .25f);
                float avail = bottom - top;
                if (Need(cell) > avail)
                {
                    float Fit() => Mathf.Min((avail - bandTop - bandBottom - 2 * FrameBand) / l.Height, (avail - bandTop - bandBottom) / (l.Height + .5f));
                    cell = Mathf.Floor(Mathf.Max(Fit(), Mathf.Max(44, natural * minScale)));
                    cell = Mathf.Min(cell, natural);
                    // PM_131 tur 4 (390 x 664, Safari's real height; the bands were squeezed and the boxes went onto the
                    // board): short of room the bands give down to what their things need at least (a scene's band its
                    // least, the box's band its lines with the tap cue beside them), then the board goes under minScale
                    // (never under minCell)
                    if (Need(cell) > avail && bandTopMin >= 0) bandTop = Mathf.Max(bandTopMin, bandTop - (Need(cell) - avail));
                    if (Need(cell) > avail && bandBottomMin >= 0) bandBottom = Mathf.Max(bandBottomMin, bandBottom - (Need(cell) - avail));
                    if (Need(cell) > avail) cell = Mathf.Min(cell, Mathf.Floor(Mathf.Max(Fit(), minCell)));
                }
                float band = Mathf.Max(FrameBand, cell * .25f);
                float spare = avail - Need(cell);
                // what is left over goes half and half; short of room the top band keeps its share first
                float y = spare >= 0 ? top + bandTop + spare / 2 + band
                    : Mathf.Max(top + band, Mathf.Min(top + bandTop + band, bottom - band - l.Height * cell));
                return new Vector2(BoardSizing.Left(screen.x, safe, l.Width * cell), y);
            }
            if (openingLesson) bottom -= P21TutorialView.ChatClearance;
            // PM_83: level 1's chat box under the top bar; as much of its room as the screen spares (cells stay >= 44 pt)
            if (chatOnTop)
                top += Mathf.Clamp(bottom - top - 2 * (Mathf.Max(FrameBand, cell * .25f) + BoardAir) - l.Height * Mathf.Min(cell, 44f), 0, P21TutorialView.ChatClearance);
            // Include the tray and sealed-edge walls in the clearance.
            float margin = Mathf.Max(FrameBand, cell * .25f) + BoardAir;
            if (l.Height * cell + 2 * margin > bottom - top)
                cell = Mathf.Floor(Mathf.Min(cell, (bottom - top - 2 * margin) / l.Height));
            return new Vector2(BoardSizing.Left(screen.x, safe, l.Width * cell), (top + bottom - l.Height * cell) / 2);
        }

        public static Vector2 BoardPlacement(Vector2 screen, Vector4 safe, LevelData l, out float cell)
        {
            cell = BoardSizing.CellSize(screen, safe, l);
            var size = new Vector2(l.Width * cell, l.Height * cell);
            float stageTop = safe.y + BodyPad + Hud.TopPad + Hud.Height + StripBottom;
            float stageBottom = screen.y - safe.w - BodyPad - BottomReserve;
            return new Vector2(BoardSizing.Left(screen.x, safe, size.x), (stageTop + stageBottom - size.y) / 2);
        }

        /* What hangs on the Home page once it is built (with the menu, or ahead as a page, PM_88). */
        void HomeExtras()
        {
            BuildGift82();   // PM_82 R4
            // PM_MESAJ_18: the corridor's big frame shows the painting the next level frees
            if (_paintSet && _newArt && _menu != null)
            {
                var menu = _menu;
                var pic = _images.Get(ImageOf(MenuNext82()), t => { if (_menu == menu) menu.SetPainting(t); });   // (&sonraki= in a test)
                if (pic != null) _menu.SetPainting(pic);
            }
            // PM_77/78 &gecis=yay: the menu's room is the diorama's start view (loaded now if the warm-up has not yet)
            if (Dive75.Orbit && _newArt && _menu != null) _menu.UseDiorama(ArcAssets76.LoadDioramaNow(), _screen);
        }

        void Background()
        {
            var go = new GameObject("Background");
            go.transform.SetParent(_world, false);
            var mesh = new Mesh { name = "bg" };
            mesh.vertices = new[] { Draw.W(0, 0), Draw.W(_screen.x, 0), Draw.W(_screen.x, _screen.y), Draw.W(0, _screen.y) };
            mesh.uv = new[] { new Vector2(0, 1), new Vector2(1, 1), new Vector2(1, 0), new Vector2(0, 0) };
            mesh.triangles = new[] { 0, 1, 2, 0, 2, 3 };
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var r = go.AddComponent<MeshRenderer>();
            r.sharedMaterial = Materials.Background;
            r.sortingOrder = -1000;
            // Codex Task 5 game background, cover-fitted over the drawn gradient (preview art only)
            var art = Art.Place(go.transform, "game-background", Vector2.one, -999);
            if (art != null)
            {
                var sz = art.sprite.bounds.size;
                float k = Mathf.Max(_screen.x / sz.x, _screen.y / sz.y);
                art.transform.localScale = new Vector3(k, k, 1);
                art.transform.localPosition = Draw.W(_screen.x / 2, _screen.y / 2);
            }
            var b = new MaterialPropertyBlock();
            b.SetVector("_Screen", _screen);
            r.SetPropertyBlock(b);
        }

        void Flash(Vector4 color, float duration)
        {
            var f = ShapeView.Create(_world, "flash", _screen, 0, FlashOrder).Radius(0).Fill(color);
            f.transform.localPosition = Draw.W(_screen / 2);
            Tweens.Run(f, duration, t => { if (f != null) f.Alpha(.35f * (1 - t) * (1 - t)); }, () => { if (f != null) Destroy(f.gameObject); });
        }

        /* PM_98 §4: the panels a player opens swish open and closed (a card rebuilt in place: both in one frame, neither). */
        static bool Swishes98(string kind) => kind == "pause" || kind == "settings" || kind == "ask";
        /* PM_104 §3: the pause and settings cards' buttons (Devam, Menü, Ayarlar ...) sound the tok. */
        static bool TokCard104(string kind) => kind == "pause" || kind == "settings";
        void OpenCard(string kind, Card card)
        {
            CloseCard();
            if (Swishes98(kind)) UiSounds.Request(UiSounds.Kind.Open);
            _card = card;
            _cardKind = kind;
        }

        void CloseCard()
        {
            CancelCardTap();
            if (_card != null && Swishes98(_cardKind)) UiSounds.Request(UiSounds.Kind.Close);
            _card?.Destroy();
            _card = null;
            _cardKind = null;
        }

        void ShowResult()
        {
            if (P21WinArt && _session.Outcome == Outcome.Win) { ShowWin21(); return; }
            if (_deferredLoss != null) { ShowContinue(); return; }
            // PM_74: a p21 loss in the T50 B win language (LossView74)
            if (P21WinArt && _session.Outcome != Outcome.Win && LossView74.Available)
            {
                CancelCardTap(); _card?.Destroy(); _card = null; _cardKind = null;
                _loss74?.Destroy();
                using (Cost136.Of("loss.show")) _loss74 = LossView74.Loss(_world, _screen, CardOrder, _session);
                GecisDone136(.8f);
                return;
            }
            CancelCardTap();
            _card?.Destroy();
            _card = null;
            _cardKind = "result";
            _card = Screens.Result(_world, _screen, _session, _index == _set.Levels.Count - 1, CardOrder,
                PlayOverride.Active ? Texts.BackToEditor : string.Format(Texts.SetComplete, _set.Levels.Count),
                _images.Get(_session.Level.Image),          // G1-b: only a picture that really arrived
                _askFun, _funAnswered, _askHard, _hardAnswered, _showSet, _pendingHard);
        }

        /* PM_MESAJ_24: win -> (1-10, 👍/👎) -> Next -> corridor slide -> next level. Only in the painting set;
           the last level has no Next, so its end card is unchanged. The next painting was asked for at StartLevel;
           if it is still on its way the dark aperture waits and it fades in when it lands. */
        bool PlayCorridor(bool toMenu)
        {
            if (!_paintSet || !_newArt || _showSet || PlayOverride.Active || _index + 1 >= _set.Levels.Count) return false;
            if (_session == null || _session.Outcome != Outcome.Win) return false;          // a lost level goes on as before
            int next = _index + 1;
            CorridorTransition c = null;
            float startedAt = Time.unscaledTime;
            var nextPic = _images.Get(ImageOf(next), t => { if (c != null) c.SetNext(t); });
            c = CorridorTransition.Play(_screen, CorridorOrder, _images.Get(ImageOf(_index)), nextPic, () =>
            {
                if (Host.Debug) Debug.Log($"[corridor-end] {Time.unscaledTime - startedAt:0.00} s");
                _corridor = null;
                if (toMenu) ShowMenu(); else StartLevel(next);
            });
            if (c == null) return false;
            if (Host.Debug) Debug.Log($"[corridor] {ImageOf(_index)} -> {ImageOf(next)} {(nextPic != null ? "hazır" : "bekleniyor")}{(toMenu ? " menü" : "")}");
            CloseCard();
            _corridor = c;
            return true;
        }

        // ---- G8: the 👍/👎 answer (SetFlags.AskFun) -------------------------------------------

        (AttemptRecord record, string rowId)? _rated;
        bool _funAnswered, _askFun, _hardAnswered, _askHard;
        int _pendingHard = -1;
        float _hardDue;
        string _pendingResultAction;

        void NavigateResult(string id)
        {
            if (id != "retry" && _index == 0 && _session != null && _session.Outcome == Outcome.Win && _endingEligible && !_endingPlayed)
            {
                _endingPlayed = true;
                CloseCard();
                PlayStory("C", false, () => { MarkIntro("rs_intro_end_shown"); ShowMenu(); });
                return;
            }
            if (id != "retry" && _session != null && _session.Outcome == Outcome.Win && _session.Level.Number >= 2) _profileDue = true;
            if (id == "next") { if (!PlayCorridor(false)) StartLevel(_index + 1); }
            else if (id == "retry") StartLevel(_index);
            else if (!PlayCorridor(true)) ShowMenu();
        }

        void CommitPendingHard()
        {
            if (_pendingHard < 1) return;
            int answer = _pendingHard;
            _pendingHard = -1;
            Rate(answer, null);
            _hardAnswered = true;
        }

        /* An answer on the result card fills the already sent row. */
        void Rate(int? hardness, int? fun)
        {
            if (_rated == null) return;
            var (record, rowId) = _rated.Value;
            if (hardness.HasValue) record.Hardness = hardness;
            if (fun.HasValue) record.Fun = fun;
            _telemetry.Rate(rowId, hardness, fun);
        }

        /* PM_126 §12 (Zeyd: Pause -> Quit left at once and the level's progress was gone): a short question first.
           Quit: the menu (the attempt ends as a quit, as before); Keep playing: back to the level. */
        /* PM_131 §5 (Zeyd: the quit window was big and old): a small question in the new cream window, 72 % of the
           width, a 60 % veil; No (green, left, the default) and Yes (blue, right); a tap outside is No; opens in .15 s. */
        public const float QuitWidth131 = .72f, QuitVeil131 = .6f, QuitOpen131 = .15f;
        void OpenQuitConfirm126()
        {
            var card = new Card(_world, _screen, CardOrder, "Quit", Art.T23Pause).Small131(_screen.x * QuitWidth131, QuitVeil131, QuitOpen131);
            card.Compact = true;
            card.Title(Lang.T("Are you sure?", "Emin misin?"))
                .Body(Lang.T("The level will restart.", "Bölüm baştan başlar."), sizePt: 18, gapAfter: 14);
            var size = new Vector2(Mathf.Min(118, (_screen.x * QuitWidth131 - 2 * Card.Pad - 10) / 2), 58);
            card.Custom(size.y + 8, (content, y, w, order) =>
            {
                var items = new[] { ("stay", "T45/Buttons/primary-normal", Lang.T("No", "Hayır"), TextView.RimGreen, -1),
                                    ("quit", "T45/Buttons/secondary-normal", Lang.T("Yes", "Evet"), (Vector4)Draw.Hex("#14305E"), 1) };
                foreach (var (id, key, label, rim, side) in items)
                {
                    float x = side * (size.x / 2 + 5);
                    var sprite = Art.Place(content, key, size, CardOrder + 2);
                    if (sprite != null) sprite.transform.localPosition = Draw.W(x, y + size.y / 2);
                    else ShapeView.Create(content, "button " + id, size, 2, CardOrder + 2).Radius(14)
                        .Fill(side < 0 ? Draw.Hex("#4CAF50") : Draw.Hex("#2E62B8")).transform.localPosition = Draw.W(x, y + size.y / 2);
                    var text = TextView.Create(content, "label " + id, label, 21, Palette.Cream, order: CardOrder + 3).Heading(rim).FitWidth(size.x * .75f, 16);
                    text.transform.localPosition = Draw.W(x, y + size.y / 2 - 2);
                    card.Buttons.Add((new Rect(x - size.x / 2, y + size.y * .08f, size.x, size.y * .84f), id));
                }
            });
            OpenCard("quit126", card.Finish());
        }

        void OpenPause54()
        {
            if (Art.P21Gameplay && Art.Get("T45/Buttons/primary-normal") != null) { OpenPause45(); return; }
            OpenCard("pause", new Card(_world, _screen, CardOrder, "Pause")
                .Title(Lang.T("Level ", "Bölüm ") + _session.Level.Number)
                .Button("resume", Lang.T("Resume", "Devam"), true)
                .Button("sound", Lang.T("Sound: ", "Ses: ") + (Art.Muted ? Lang.T("Off", "Kapalı") : Lang.T("On", "Açık")), false)
                .Button("menu", Lang.T("Quit", "Çık"), false).Finish());
        }

        /* PM_66: the T45 pause panel. Cream panel and 3D title (PM_65), big green Resume, round Sound / Music /
           Vibration toggles, a small red Quit. The veil is opaque: the board stays hidden while paused. */
        /* PM_122: the pause panel's switches (sound, music, vibration): a tap changes the switch's own face in place;
           the panel used to close and open again, so it vanished for a moment. */
        readonly Dictionary<string, (Transform parent, Vector3 pos, string key, SpriteRenderer face)> _pauseToggles = new Dictionary<string, (Transform, Vector3, string, SpriteRenderer)>();
        const float PauseToggleSize = 66;

        bool SwapPauseToggle(string id, bool on)
        {
            if (_cardKind != "pause" || !_pauseToggles.TryGetValue(id, out var t) || t.parent == null) return false;
            var face = Art.Place(t.parent, t.key + (on ? "on" : "off"), Vector2.one * PauseToggleSize, CardOrder + 2);
            if (face == null) return false;
            face.transform.localPosition = t.pos;
            if (t.face != null) { face.color = t.face.color; Destroy(t.face.gameObject); }
            _pauseToggles[id] = (t.parent, t.pos, t.key, face);
            return true;
        }

        void OpenPause45()
        {
            _pauseToggles.Clear();
            var card = new Card(_world, _screen, CardOrder, "Pause").OpaqueVeil(Draw.Hex("#0E2244"))
                .Title(Lang.T("Level ", "Bölüm ") + _session.Level.Number);
            // PM_74: the win/loss screens' blue light behind the card (the veil stays opaque: no planning while paused)
            var veil = card.Root.Find("veil")?.GetComponent<Renderer>();
            if (veil != null)
            {
                veil.sortingOrder = CardOrder - 1;
                float cover = Mathf.Max(_screen.x / 390, _screen.y / 844);
                var glow = Art.Place(card.Root, "T50/win/win_bg_glow", new Vector2(390, 844) * cover, CardOrder);
                if (glow != null) { glow.transform.localPosition = Draw.W(_screen / 2); glow.color = new Color(.85f, .9f, 1f, .7f); }
            }
            void Face(Transform content, string id, string key, string label, Vector2 size, float y, Vector4 rim)
            {
                var sprite = Art.Place(content, key, size, CardOrder + 2);
                if (sprite != null) sprite.transform.localPosition = Draw.W(0, y + size.y / 2);
                var text = TextView.Create(content, "label " + id, label, size.y * .3f, Palette.Cream, order: CardOrder + 3).Heading(rim).FitWidth(size.x * .7f, size.y * .2f);
                text.transform.localPosition = Draw.W(0, y + size.y / 2 - 3);
                card.Buttons.Add((new Rect(-size.x / 2, y + size.y * .1f, size.x, size.y * .8f), id));
            }
            var resume = new Vector2(208, 102);
            card.Custom(resume.y + 10, (content, y, w, order) => Face(content, "resume", "T45/Buttons/primary-normal", Lang.T("Resume", "Devam"), resume, y, TextView.RimGreen));
            const float round = PauseToggleSize, gap = 22;
            var toggles = new[] { ("sound", "T45/Pause/Toggle/sound-", !Art.Muted, Lang.T("Sound", "Ses")),
                                  ("music", "T45/Pause/Toggle/music-", Music.On, Lang.T("Music", "Müzik")),
                                  ("haptics", "T45/Pause/Toggle/vibration-", Haptics.On, Lang.T("Vibration", "Titreşim")) };
            card.Custom(round + 30, (content, y, w, order) =>
            {
                for (int i = 0; i < toggles.Length; i++)
                {
                    var (id, key, on, label) = toggles[i];
                    float x = (i - 1) * (round + gap);
                    var sprite = Art.Place(content, key + (on ? "on" : "off"), Vector2.one * round, CardOrder + 2);
                    if (sprite != null) sprite.transform.localPosition = Draw.W(x, y + round / 2);
                    _pauseToggles[id] = (content, Draw.W(x, y + round / 2), key, sprite);
                    // PM_74: the labels were 9 px on the phone; 15 pt, bold
                    var text = TextView.Create(content, "toggle " + id, label, 15, Draw.Hex("#234670"), true, order: CardOrder + 3);
                    text.transform.localPosition = Draw.W(x, y + round + 13);
                    card.Buttons.Add((new Rect(x - round / 2 - 4, y - 4, round + 8, round + 24), id));
                }
            });
            if (Haptics.WebNote)   // PM_98 §5: under the vibration switch, web only
                card.Custom(16, (content, y, w, order) =>
                {
                    var note = TextView.Create(content, "haptics note", Haptics.WebNoteText, 12, Draw.Hex("#234670"), false, order: CardOrder + 3);
                    note.transform.localPosition = Draw.W(0, y + 4);   // centred under the switches (fits the panel)
                });
            var quit = new Vector2(150, 74);
            card.Custom(quit.y + 6, (content, y, w, order) => Face(content, "menu", "T45/Buttons/exit-normal", Lang.T("Quit", "Çık"), quit, y, TextView.RimRed));
            OpenCard("pause", card.Finish());
        }

        void RefreshPlaying()
        {
            if (_hud == null) return;
            // PM_137 §3: the pieces seen (a chained pair is two); a piece still flying out counts until it is gone
            // (&sayac137=0: drops as the exit starts, as before)
            int left137 = _session.Board.CellsLeft + (_board != null && Counter137On ? _board.FlyingCells137 : 0);
            using (MHud126.Auto()) { _hud.SetLeft(left137); _hud.SetTime(_session.TimeLeft); }
            // PM_66: the selection view shows its own title and hint; no second faint line above the bar.
            using (MWand126.Auto()) RefreshWandIdle();
            using (MBar126.Auto()) _bar.Refresh(_boosters, _session, TutorialActive || BoosterSelection21);
            bool wantJoints = _boosters.Armed == Booster.Scissors && !_session.IsOver;
            if (wantJoints && !_jointsShown) _board.ShowJoints(_boosters.Joints());
            if (!wantJoints && _jointsShown) _board.HideJoints();
            _jointsShown = wantJoints;
        }

        // ---- frame ------------------------------------------------------------------------

        void BeginCelebration(bool result)
        {
            _celebration?.Destroy();
            _celebrationResult = result;
            _celebration = new WinCelebration54(transform, _screen, CorridorOrder);
        }

        void EndCelebration()
        {
            bool result = _celebrationResult;
            _celebration?.Destroy();
            _celebration = null;
            _celebrationResult = false;
            if (result) ShowResult();
        }

        static int _perfFrames;
        /* PM_98 §3: a pause or settings panel over the game: the music at 35 % (back in .3 s), the game's own sounds
           stopped (AudioListener.pause; the UI's sources ignore it). Read every frame from the panels themselves, so no
           path that opens or drops a panel can leave it stuck. */
        bool _panelPaused;
        bool PanelOpen98 => _cardKind == "pause" || _cardKind == "settings" || _menuSettings != null;
        void LateUpdate()
        {
            using var late136 = Cost136.Of("late");   // PM_136: the frame's own work after Update (the UI sounds, the save)
            bool panel = _started && PanelOpen98;
            if (panel != _panelPaused)
            {
                _panelPaused = panel;
                Music.Panel(panel);
                AudioListener.pause = panel;
            }
            using (Cost136.Of("late.sound")) foreach (var kind in UiSounds.Take()) PlayUi(kind);
            PlacePraise140();   // PM_140 tur 1: a box made after the tweens ran this frame still moves the praise before the draw
            PlayerPrefsStore.EndOfFrame(Busy136, Time.unscaledTime);   // PM_136 §1.3
            SendsAfter136();
            TickTrash136();
        }

        void OnApplicationQuit() => PlayerPrefsStore.Flush();   // PM_136: the waiting write before the app goes

        /* PM_98 §4: the UI's sounds on their own few sources (a pause does not stop them; overlapping ones keep their
           pitch); the old tick when there is none. */
        readonly AudioSource[] _ui = new AudioSource[3];
        int _uiNext;
        void PlayUi(UiSounds.Kind kind)
        {
            UiSounds.Played?.Invoke(kind);
            var clip = UiSounds.Pick(kind, out float pitch);
            if (clip == null) return;   // PM_105: no old tick behind it
            UiSounds.PlayedClip?.Invoke(clip.name);
            if (SesLog) Debug.Log($"[ses] ui {kind} {clip.name} {Time.unscaledTime:0.000}");
            if (Art.Muted) return;
            var src = _ui[_uiNext] != null ? _ui[_uiNext] : _ui[_uiNext] = gameObject.AddComponent<AudioSource>();
            _uiNext = (_uiNext + 1) % _ui.Length;
            src.ignoreListenerPause = true; src.playOnAwake = false;
            // PM_104 §3: a panel's swish under a tok 9 dB down: the tok leads
            float vol = (kind == UiSounds.Kind.Open || kind == UiSounds.Kind.Close) && UiSounds.SwishUnderTok ? UiSounds.SwishUnderTokVolume : 1;
            if (!Mix107.Admit(clip, pitch)) return;
            vol *= Mix107.Gain(Mix107.Bus.Ui);
            Mix107.Log(Mix107.Bus.Ui, clip.name, vol);
            src.Stop(); src.clip = clip; src.pitch = pitch; src.volume = vol; src.Play();
        }

        /* PM_98 §4: what the player can see change after a tap (the tap-feedback test compares it before and after). */
        string UiState98() => $"{_mode}|{_cardKind}|{_tab}|{_levelsMapOpen}|{_menuSettings != null}|{_paintingDetail != null}|{_profileCard != null}|" +
            $"{_list != null}|{_win21 != null}|{_loss74 != null}|{_continuePanel != null}|{_selected21}|{Art.Muted}|{Music.On}|{Haptics.On}|{Lang.Tr}|" +
            $"{_session?.Level.Id}|{_diving}|{_corridor != null}|{_finale != null}";

        /* PM_98 §4: a switch (sound, music, vibration, language): its own click instead of the tick. */
        static void Toggle98() => UiSounds.Request(UiSounds.Kind.Toggle);

        /* PM_126 §18: the parts of Update in the profiler (the editor's slide measurement, Pm126SlideCosts). */
        static readonly Unity.Profiling.ProfilerMarker MPointer126 = new Unity.Profiling.ProfilerMarker("RS.Pointer"), MFlush126 = new Unity.Profiling.ProfilerMarker("RS.TelemetryFlush"),
            MClock126 = new Unity.Profiling.ProfilerMarker("RS.Clock"), MBoosters126 = new Unity.Profiling.ProfilerMarker("RS.Boosters"),
            MTutorial126 = new Unity.Profiling.ProfilerMarker("RS.Tutorial"), MExits126 = new Unity.Profiling.ProfilerMarker("RS.Exits"),
            MRefresh126 = new Unity.Profiling.ProfilerMarker("RS.RefreshPlaying"), MEvent126 = new Unity.Profiling.ProfilerMarker("RS.OnEvent"),
            MHud126 = new Unity.Profiling.ProfilerMarker("RS.Hud"), MBar126 = new Unity.Profiling.ProfilerMarker("RS.BoosterBar"),
            MMove126 = new Unity.Profiling.ProfilerMarker("RS.WriteMove"), MWand126 = new Unity.Profiling.ProfilerMarker("RS.WandIdle"), MSfx126 = new Unity.Profiling.ProfilerMarker("RS.Sfx");
        void Update()
        {
            Mix107.Tick(Time.unscaledDeltaTime);   // PM_107 §C3: the buses glide to their ducks
            TickPerf136();   // PM_136 §1: the last frame into the open transition (first: its length and parts)
            using var update136 = Cost136.Of("update");
            if (!_started) return;   // PM_81: the content is still being read
            FontTest131();   // PM_131 §1: &fonttest=1
            using (Cost136.Of("u.ads")) AdsTick81();
            using (Cost136.Of("u.tick82")) Tick82();
            Rattle105();
            // PM_127 §2.3: no strips while aiming a booster; PM_132 §7: the clock's flight does not stop a push (its strip shows)
            if (_board != null) _board.StripsOff = BoosterSelection21 || BoosterBusy21 && _effect21 != Booster.Clock;
            if (_perfFrames > 0 && PerfOn) { Debug.Log($"[perf] frame {Time.unscaledDeltaTime * 1000:0} ms"); _perfFrames--; }
            if (_introPlaying) return;
            _continuePanel?.Tick();
            using (Cost136.Of("u.loss")) _loss74?.Tick();
            using (Cost136.Of("u.win")) _win21?.Tick();
            using (Cost136.Of("u.map")) _levelsMap?.Tick();
            if ((ForcedScreen127 ?? new Vector2Int(Screen.width, Screen.height)) != _screenPx)
            {
                _drag?.Cancel();
                Layout();
            }

            if (PlayOverride.Exit != null && Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                ShowMenu();
                return;
            }
            // PM_MESAJ_40: before the clock runs (intro, card, spotlight, any tutorial step) a jam is a 'tut' row, never a jam
            if (_mode == Mode.Playing && _session != null)
                _session.TutorialMove = P21Guided || TutorialActive || _introOpen || _card != null || _tutorialClockHold && _session.Moves == 0;
            if (!_awaitingName) using (MPointer126.Auto()) using (Cost136.Of("u.pointer")) HandlePointer();
            using (Cost136.Of("u.pages")) TickPages88();   // PM_88 §3
            TickWarmPages139();   // PM_139 §4
            if (_celebration != null && _celebration.Tick(_screen)) EndCelebration();
            if (_pendingHard > 0 && Time.unscaledTime >= _hardDue)
            {
                CommitPendingHard();
                if (_cardKind == "result")
                {
                    string action = _pendingResultAction;
                    _pendingResultAction = null;
                    if (action == null) ShowResult(); else NavigateResult(action);
                }
            }
            if (!Staging138) using (Cost136.Of("u.tick135")) Tick135();   // PM_135: the guide flag, lesson steps, hint and assist (before this frame's input)
            if (Time.unscaledTime >= _nextFlush && !Busy136) using (MFlush126.Auto()) using (Cost136.Of("u.flush")) { _nextFlush = Time.unscaledTime + 15f; _telemetry.Flush(); _moveSender?.Flush(); Flush135(); _introSender?.Flush(); _tutorialSender?.Flush(); if (!_pageHidden) _continueSender?.Flush(); }

            if (_mode == Mode.Playing && !Staging138)   // PM_138: a level being built in steps (the dive) is not played yet
            using (Cost136.Of("u.playing"))
            {
                using (MClock126.Auto()) using (Cost136.Of("p.clock")) TickPlayingClock();
                using (MBoosters126.Auto()) using (Cost136.Of("p.boosters")) TickBoosters21();
                using (Cost136.Of("p.tempo")) TickTempo133();   // PM_133 §1
                using (Cost136.Of("p.praise")) TickPraise137();
                TickHand140();   // PM_137 §3: "Great!" after the move's result
                using (MTutorial126.Auto()) using (Cost136.Of("p.tutorial")) TickP21Tutorial();
                if (TutorialActive && _tutorialUntil >= 0 && Time.unscaledTime >= _tutorialUntil && !BoosterBusy21) using (Cost136.Of("p.next")) NextScriptedTutorial();
                using (Cost136.Of("p.lesson")) TickLesson127();
                TickDead140();   // PM_140 §1a: the lesson's dead time (&qa=1)
                using (MExits126.Auto()) using (Cost136.Of("p.exits")) FlushExits();
                if (_endAt > 0 && Time.unscaledTime >= _endAt && (_board == null || Time.unscaledTime >= _board.FlyingUntil) && !GuideLastHolds82)
                {
                    _endAt = -1;
                    if (P21WinArt && _session.Outcome == Outcome.Win) ShowWin21();
                    else if (Art.T54 && _session.Outcome == Outcome.Win) BeginCelebration(true);
                    else ShowResult();
                }
                using (MRefresh126.Auto()) using (Cost136.Of("p.refresh")) RefreshPlaying();
            }
            if (_debugCorridor && _mode == Mode.Menu && Time.unscaledTime > 2 && _corridor == null)
            {
                _debugCorridor = false;
                float at = Time.unscaledTime;
                _corridor = CorridorTransition.Play(_screen, CorridorOrder, _images.Get(ImageOf(0)), _images.Get(ImageOf(1)), () =>
                {
                    Debug.Log($"[corridor-end] {Time.unscaledTime - at:0.00} s");
                    _corridor = null;
                });
            }
            if (_debug != null) UpdateDebug();
            if (_fpsLabel != null) UpdateFpsLabel();
            PlacePraise140();   // PM_140 tur 1: after this frame's new boxes, before the tester reads the screen
            using (Cost136.Of("u.qa")) TickQa130();
        }
        bool _debugCorridor;
        LossView74 _loss74;

        /* PM_126 §4 (Total time showed "0 min" after several levels): the profile's total was the clock's seconds, and
           the clock does not run on level 1, in a lesson or before the first move; levels of 15-20 s each stayed under
           a minute. The real play time of the attempt (the level on screen, no card, panel, ad or hidden page) is
           counted here and the profile adds whichever is larger. */
        float _playReal126;
        readonly FramePerf _perf126 = new FramePerf();

        void TickPlayingClock()
        {
            if (!_session.IsOver && _card == null && _list == null && _continuePanel == null && !_pageHidden && !Ads.Showing)
                _playReal126 += Time.unscaledDeltaTime;
            if (!_session.IsOver && !_pageHidden && !Ads.Showing) _perf126.Add(Time.unscaledDeltaTime);   // PM_126 §18
            if (_session.IsOver || P21ClockPaused || LessonClockHeld130 || _rewindAt130 >= 0 || _introOpen || _card != null || _list != null ||
                _celebration != null || _win21 != null || _continuePanel != null || P21Boosters && _pageHidden || Ads.Showing) return;
            bool guidedPause = TutorialActive || _tutorialClockHold;
            bool runs132 = LessonLevel130 && TutorialActive && !_session.ClockOnFirstMove && ClockLessonRuns130(_tutorialSteps[_tutorialAt]);   // PM_132 §3.2
            if (guidedPause && !runs132 && !(P21Boosters && (_session.ClockStarted || _session.FreezeLeft > 0 ||
                !_session.ClockOnFirstMove && (BoosterSelection21 || BoosterBusy21)))) return;
            // PM_132 §3.2 (tur 2: a slow reader ran out of time in the lesson's steps, and only the practice rewinds):
            // the steps never take more than the desk check gave them; the practice starts with its designed time
            if (runs132 && _session.FreezeLeft <= 0 &&
                _session.TimeLeft <= _session.Level.TimerSeconds - LessonCheck130.ClockReadRun - LessonCheck130.ClockAgainRun) return;
            _session.Tick(Time.unscaledDeltaTime);
        }

        /* Focus lost mid-drag: the piece leaves if it was already past the exit
           point, otherwise it springs back (PRODUCT.md K1). */
        void OnApplicationFocus(bool focus)
        {
            if (focus || _drag == null || !_drag.Active) return;
            var lim = _drag.Limit;
            var result = _drag.Abort(out int piece, out var dir);
            _board?.EndDrag(piece, result, dir, lim.Cells);
        }

        void HandlePointer()
        {
            var p = Pointer.current;
            if (p == null) return;
            if (Ads.Showing) return;   // PM_81: an ad is up
            if (_finale != null) { if (p.press.wasPressedThisFrame && !InputGated(p)) FinaleTap81(ScreenToPoints(p.position.ReadValue())); return; }
            if (_diving) { if (p.press.wasPressedThisFrame) _dive75?.Tap(); return; }   // PM_75: a tap speeds the dive up, a second ends it
            if (_continuePanel != null)
            {
                Vector2 pos = p.position.ReadValue();
                Vector2 point = ScreenToPoints(pos);
                bool blocked = InputGated(p);
                if (p.press.wasPressedThisFrame && !blocked)
                {
                    string decision = _continuePanel.Hit(point);
                    if (decision != null) Haptics.Button();   // PM_86 §4
                    if (decision == "ad") WatchAdContinue81();   // PM_81 R1
                    else if (decision != null) ResolveContinue(decision);
                }
                return;
            }
            if (_celebration != null)
            {
                if (p.press.wasPressedThisFrame) _celebration.Skip();
                return;
            }
            Vector2 px = p.position.ReadValue();
            var pt = ScreenToPoints(px);
            bool gated = InputGated(p);
            if (gated && _cardTap == null && (FreeGrace131 || ClockAgainPiece131(pt))) gated = false;   // PM_131 §4.10: the step's box does not gate it

            if (_mode == Mode.Menu && Art.On)
            {
                // PM_MESAJ_27 A2: a touch on a moving list only stops it; under 10 pt of travel is a tap
                var scroll = ActiveMenuScroll;
                float now = Time.unscaledTime;
                if (p.press.wasPressedThisFrame && !gated)
                {
                    // PM_88 §3: the bar acts on the touch itself (tap tap tap), not on its release
                    double age = Time.realtimeSinceStartupAsDouble - p.lastUpdateTime;
                    if (PressBar88(pt, age)) { _menuPointer = false; scroll?.Tick(Time.unscaledDeltaTime); return; }
                    _menuPointer = true; _menuDragging = false; _menuPointerStart = _menuPointerLast = pt;
                    _menuStopTap = PagesMoving;   // a touch on a moving page only catches it
                    _swipe = _swipeDead = false;
                    if (scroll != null && scroll.Contains(pt)) { _menuStopTap |= scroll.Moving; scroll.Grab(pt.y, now); }
                }
                // PM_87 §1: whichever way the finger first goes 10 pt locks: sideways the pages, up and down the list
                if (_menuPointer && p.press.isPressed && !_menuDragging && !_swipe && !_swipeDead && SwipeAllowed && _menuPointerStart.y < _tabs.Top - 24)
                {
                    var d = pt - _menuPointerStart;
                    if (d.magnitude >= 10 && Mathf.Abs(d.x) > Mathf.Abs(d.y))
                    {
                        _menuDragging = true;
                        if (scroll != null && scroll.Held) scroll.Release(-1);
                        BeginSwipe88(_menuPointerStart, pt, now);
                        scroll = ActiveMenuScroll;
                        if (scroll != null && scroll.Held) scroll.Release(-1);
                    }
                }
                if (_swipe && _menuPointer && p.press.isPressed) DragSwipe88(_menuPointerStart, pt, now);
                bool scrolling = _menuPointer && scroll != null && scroll.Held && !_swipe;
                if (scrolling && p.press.isPressed)
                {
                    if (!_menuDragging && Mathf.Abs(pt.y - _menuPointerStart.y) >= 10) _menuDragging = true;
                    scroll.Drag(_menuDragging ? pt.y : _menuPointerStart.y, now);
                    _menuPointerLast = pt;
                }
                if (p.press.wasReleasedThisFrame && _menuPointer)
                {
                    _menuPointer = false;
                    if (_swipe) ReleaseSwipe88(now);
                    if (scrolling) scroll.Release(_menuDragging ? now : -1);
                    bool cancelled = Touchscreen.current != null && p == Touchscreen.current && Touchscreen.current.primaryTouch.phase.ReadValue() == UnityEngine.InputSystem.TouchPhase.Canceled;
                    if (!_menuDragging && !_menuStopTap && !cancelled && Vector2.Distance(pt, _menuPointerStart) < 10) { Haptics.Button(); Press(pt); }
                    RememberMenuScroll();
                }
                var mouse = Mouse.current;
                if (mouse != null && scroll != null && !_menuPointer)
                {
                    float wheel = mouse.scroll.ReadValue().y;
                    // browsers report pixels (~100 a notch) or lines (1-3); either way about 60 pt a notch
                    float a = Mathf.Abs(wheel), d = a <= 3 ? a * 40 : Mathf.Min(a, 240) * .5f;
                    if (wheel != 0) scroll.Wheel(-Mathf.Sign(wheel) * d);
                }
                scroll?.Tick(Time.unscaledDeltaTime);
                return;
            }

            if (_committedTouch)
            {
                if (!p.press.isPressed) _committedTouch = false;
                return;
            }
            if (p.press.wasPressedThisFrame && !gated)
            {
                // PM_76 &perf=1: what a tap costs in its own frame (a panel or a level built on the spot)
                var perf = PerfOn ? System.Diagnostics.Stopwatch.StartNew() : null;
                Press(pt);
                if (perf != null) Debug.Log($"[perf] press {perf.Elapsed.TotalMilliseconds:0.0} ms (card {_cardKind}, mode {_mode})");
            }
            else if (_drag != null && _drag.Active && (p.press.isPressed || p.press.wasReleasedThisFrame))
            {
                if (TutorialActive && _tutorialUntil >= 0) return;
                if (P21Guided && Time.unscaledTime < _p21AdvanceAt) return;
                if (RejectTutorialDirection(pt)) return;
                var touch = Touchscreen.current;
                bool released = p.press.wasReleasedThisFrame;
                bool cancelled = released && touch != null && p == touch &&
                    touch.primaryTouch.phase.ReadValue() == UnityEngine.InputSystem.TouchPhase.Canceled;
                double now = Time.unscaledTimeAsDouble, dt = now - _gestureTime;
                var velocity = dt > .0001 ? (pt - _gestureLast) / (float)dt : Vector2.zero;
                _gestureLast = pt; _gestureTime = now;
                var gesture = _flick.Classify(_gestureStart, pt, velocity, released, _board.Cell);
                if (MoveRow.INPUT_COL && TelemetryMeta.P21Line(Cohort) && gesture.Direction != Vector2.zero)
                {
                    var d = gesture.Direction.x > 0 ? Dir.R : gesture.Direction.x < 0 ? Dir.L : gesture.Direction.y > 0 ? Dir.D : Dir.U;
                    var lim = _session.Probe(_drag.Piece, d);
                    _moveInput = gesture.State == FlickState.Move && !(released && lim.Exit &&
                        Vector2.Distance(pt, _gestureStart) >= (lim.Cells + DragModel.ExitOvershoot) * _board.Cell * DragModel.ExitFraction) ? "flick" : "drag";
                }
                if (cancelled) { FinishPointerDrag(true); return; }
                if (P21Guided && RejectP21Direction(gesture.Direction)) return;
                if (gesture.Direction != Vector2.zero)
                {
                    // Project before the legacy model chooses its axis.
                    float along = Vector2.Dot(pt - _gestureStart, gesture.Direction);
                    var projected = _gestureStart + gesture.Direction * along;
                    _drag.Move(projected.x, projected.y, now);
                    _board.ShowDrag(_drag);
                    if (FinishP21Jam(released)) return;
                }
                if (gesture.State == FlickState.Move)
                {
                    var limit = _drag.Limit;
                    bool longDrag = released && limit.Exit &&
                        _drag.Offset >= (limit.Cells + DragModel.ExitOvershoot) * _board.Cell * DragModel.ExitFraction;
                    if (longDrag) _dragInputs++; else _flickInputs++;
                    _moveInput = longDrag ? "drag" : "flick";
                    // Advance only the model to its normal release point. The view
                    // retains the finger position and animates the remaining distance.
                    float distance = (limit.Cells + DragModel.ExitOvershoot + 1) * _board.Cell + DragModel.JamSlack;
                    var end = _gestureStart + gesture.Direction * distance;
                    _committedTouch = !released;
                    _drag.Move(end.x, end.y, now);
                    if (FinishP21Jam(released)) return;
                    if (P21JuiceView.Enabled && limit.Exit && !Sfx95.On(Sfx95.Kind.Exit)) PlaySound("weee", .35f);   // PM_95: the exit sound has its own whoosh
                    FinishPointerDrag(false, true);
                }
                else if (released)
                {
                    int piece = _drag.Piece;
                    _drag.Cancel();
                    Cancel135(piece, pt);
                    if (_zeydbotSet) WriteMove("touch", piece, null, (int)((Time.unscaledTime - _pressAt) * 1000));
                    _board.CancelStrips127();   // too short a pull: no move was tried, so no strip and no red
                    _board.EndDrag(piece, DragRelease.SnappedBack, Dir.U, 0);
                }
            }
        }

        // Host.PixelRatio also sizes the layout; these are CSS px, independent of DPR.
        Vector2 ScreenToPoints(Vector2 pixels) => new Vector2(pixels.x / _dpr, _screen.y - pixels.y / _dpr);

        void BeginGesture(Vector2 point)
        {
            QaGrab131(_drag != null ? _drag.Piece : -1);
            Moved140(_drag != null ? _drag.Piece : -1);   // PM_140 §1a
            _moveInput = "drag";
            _flick = new FlickGesture();
            _gestureStart = _gestureLast = point;
            _gestureTime = Time.unscaledTimeAsDouble;
            _board.ShowDrag(_drag); _pressAt = Time.unscaledTime;
            BeginGesture135();
            Haptics.Play(Haptics.Kind.Select);
            if (_drag != null && _board.IsChained(_drag.Piece)) ChainSound133("touch");   // PM_133 §5.2: a chained piece touched
        }

        void FinishPointerDrag(bool cancelled, bool autoSlide = false)
        {
            var limit = _drag.Limit;
            int piece; Dir dir;
            if (cancelled) _board.CancelStrips127();
            var result = cancelled ? _drag.Abort(out piece, out dir) : _drag.Release(out piece, out dir);
            if (cancelled) Cancel135(piece, _gestureLast);
            if (_zeydbotSet && result != DragRelease.Exited && piece >= 0)
                WriteMove("touch", piece, null, (int)((Time.unscaledTime - _pressAt) * 1000));
            _board.EndDrag(piece, result, dir, limit.Cells, autoSlide);
        }

        // Task 15 card buttons: the pressed sprite shows for .12 s before the action (_cardTap is the pending one)
        object _cardTap;
        bool _cardFiring;
        // PM_MESAJ_38: after a card opens, closes or changes, presses go nowhere until the finger is up and .25 s passed
        object _gateCard;
        float _gateUntil;
        bool _gateRelease;

        void CancelCardTap()
        {
            if (_cardTap != null) Tweens.Kill(_cardTap);
            _cardTap = null;
        }

        bool InputGated(Pointer p)
        {
            object cards = (object)_continuePanel ?? _card ?? (object)_list?.Card ?? _spotlight;   // PM_MESAJ_40: a spotlight closing gates too
            if (cards != _gateCard)
            {
                _gateCard = cards;
                _gateUntil = Time.unscaledTime + .25f;
                _gateRelease = p.press.isPressed;
            }
            if (_gateRelease && !p.press.isPressed) _gateRelease = false;
            return _cardTap != null || _gateRelease || Time.unscaledTime < _gateUntil;
        }

        void Press(Vector2 pt)
        {
            if (_win21 != null)
            {
                int taps136 = _win21.HasChest83 ? _win21.ChestTaps133 : 0;
                using (Cost136.Of("win.press")) _win21.Press(pt);
                if (_win21 != null && _win21.HasChest83 && _win21.ChestTaps133 != taps136) { Gecis136("e_sandik_odul"); GecisDone136(2.5f); }
                return;
            }
            if (_loss74 != null)
            {
                string lossId = _loss74.Hit(pt);
                if (lossId != null) Haptics.Button();   // PM_86 §4
                if (lossId != null) { if (lossId != "retry") Gecis136("d_kaybet_menu"); _loss74.Destroy(); _loss74 = null; NavigateResult(lossId); }
                return;
            }
            if (_corridor != null) { _corridor.Skip(); return; }   // a tap skips the slide

            // level list (over menu or game)
            if (_list != null)
            {
                int hit = _list.Hit(pt);
                if (hit == -2) { UiSounds.Request(UiSounds.Kind.Close); _list.Card.Destroy(); _list = null; }
                else if (hit >= 0) StartLevel(hit);
                return;
            }

            if (_card != null && _cardKind == "profile")            // PM_MESAJ_25: over the menu or a level
            {
                string pid = _card.HitButton(pt);
                if (pid != null && pid.StartsWith("exp_")) AnswerProfile(pid[4] - '0');
                return;
            }

            if (_mode == Mode.Menu)
            {
                if (_card != null && _cardKind == "adtest")
                {
                    string aid = _card.HitButton(pt);
                    if (aid != null) AdTestAction101(aid);
                    return;
                }
                if (_card != null && _cardKind == "settings")
                {
                    string sid = _card.HitButton(pt);
                    if (sid == "sound" || sid == "haptics" || sid == "music" || sid == "lang") Toggle98();
                    else if (sid != null) Haptics.Button();
                    if (sid == "sound") { Art.Muted = !Art.Muted; OpenSettings(); }
                    else if (sid == "haptics") { Haptics.On = !Haptics.On; OpenSettings(); }
                    else if (sid == "music") { Music.On = !Music.On; OpenSettings(); }
                    else if (sid == "lang") { Lang.Tr = !Lang.Tr; CloseCard(); Layout(); OpenSettings(); }
                    else if (sid != null) CloseCard();
                    return;
                }
                if (Art.On && _menuSettings != null && _menuSettings.Press(pt, () => { if (_mode == Mode.Menu) MenuAction(pt); })) return;
                // Task 13: the pressed look shows for a moment before the menu acts
                if (Art.On && (_menuSettings != null || _paintingDetail != null || _profileCard != null || _menu == null || PagesOn && _tab != MenuTab.Home || (_tabs?.Hit(pt) ?? -1) >= 0)) { MenuAction(pt); return; }
                if (PagesMoving) return;
                // PM_87 §2: Play dives at once (its pressed look fades with the menu's controls): no standing still first
                if (_menu != null && _menu.Play.Contains(pt) && _menu.Press(pt)) { MenuAction(pt); return; }
                if (_menu != null && _menu.Press(pt)) { var at = pt; Tweens.Run(_menu, .12f, _ => { }, () => { if (_mode == Mode.Menu) MenuAction(at); }); return; }
                MenuAction(pt);
                return;
            }

            if (_card != null)
            {
                if (!_cardFiring && _card.Press(pt))
                {
                    // PM_MESAJ_38: one action per tap; the callback does nothing if the card changed meanwhile
                    var key = _cardTap = new object();
                    var card = _card;
                    var at = pt;
                    Tweens.Run(key, .12f, _ => { }, () =>
                    {
                        if (_cardTap != key) return;
                        _cardTap = null;
                        if (_card != card) return;
                        _cardFiring = true;
                        try { Haptics.Button(); if (TokCard104(_cardKind)) UiSounds.AsTok(); Press(at); } finally { _cardFiring = false; }
                    });
                    return;
                }
                string id = _card.HitButton(pt);
                // PM_131 §5: a tap outside the small question is "No"
                if (id == null && _cardKind == "quit126" && !_card.PanelRect.Contains(pt)) { Haptics.Button(); CloseCard(); return; }
                if (id == null) return;
                if (!_cardFiring) { Haptics.Button(); if (TokCard104(_cardKind)) UiSounds.AsTok(); }   // PM_98 §4: a button without the pressed look ticks too
                switch (_cardKind)
                {
                    case "intro": _introOpen = false; CloseCard(); ShowScriptedTutorial(); break;
                    case "pause":                                   // the attempt ends as a quit when left (LeaveLevel)
                        if (UseHud54 && id == "sound") { Toggle98(); Art.Muted = !Art.Muted; if (!SwapPauseToggle(id, !Art.Muted)) { CloseCard(); OpenPause54(); } break; }
                        if (UseHud54 && id == "music") { Toggle98(); Music.On = !Music.On; if (!SwapPauseToggle(id, Music.On)) { CloseCard(); OpenPause54(); } break; }
                        if (UseHud54 && id == "haptics") { Toggle98(); Haptics.On = !Haptics.On; if (!SwapPauseToggle(id, Haptics.On)) { CloseCard(); OpenPause54(); } break; }
                        CloseCard();
                        if (id == "restart") StartLevel(_index);
                        else if (id == "menu") OpenQuitConfirm126();
                        break;
                    case "quit126":                                 // PM_126 §12: Quit asks first
                        CloseCard();
                        if (id == "quit") { Gecis136(LessonFlow136 ? "f_ders_menu" : "c_cik_menu"); ShowMenu(); }
                        break;
                    case "ask":
                        if (id == "yes") _boosters.Confirm(); else _boosters.CancelAsk();
                        CloseCard();
                        break;
                    case "result":
                        if (id == "hard_skip" || id.StartsWith("hard_") && int.TryParse(id.Substring(5), out int _))
                        {
                            if (id == "hard_skip") { _pendingHard = -1; _pendingResultAction = null; _hardAnswered = true; }
                            else
                            {
                                _pendingResultAction = null;
                                _pendingHard = int.Parse(id.Substring(5));
                                _hardDue = Time.unscaledTime + .3f;
                            }
                            ShowResult();
                            break;
                        }
                        if (id == "fun_up" || id == "fun_down")
                        {
                            // Build 5: the row also waits for the 1-10 answer (both go in one row)
                            int fun = id == "fun_up" ? 1 : -1;
                            Rate(null, fun);
                            _funAnswered = true;
                            ShowResult();
                            break;
                        }
                        if (_pendingHard > 0) _pendingResultAction = id;
                        else NavigateResult(id);
                        break;
                }
                return;
            }

            QaTouch131(pt);   // PM_131 §1: the touch test's log (&qa=1)
            PressHint84();   // PM_84: a touch takes the hint away
            PressLesson130();   // PM_130 §2.1: a touch takes the practice's box away
            if (_rewindAt130 >= 0) return;   // "Try again!": the board is going back
            DismissHardRibbon82();   // PM_86 §6: a touch closes the hard level's ribbon at once
            if (PressBooster21(pt)) return;
            if (P21StoryLevel && _p21View != null && _p21View.DismissStory(pt))
            {
                _p21StoryDismissed = true; return;
            }
            if (P21Guided)
            {
                PressP21Tutorial(pt);
                return;
            }
            if (TutorialActive)
            {
                if (FreeGrace131 || ClockAgainPiece131(pt)) { PressFree130(pt); return; }   // PM_131 §4.10: the free part's last push is a push
                if (_lessonWaiting127 || _spotlight == null && !_introOpen) return;   // PM_127: the lesson is about to start
                if (_tutorialUntil >= 0)
                {
                    // PM_140 §1b.3: the stuck line goes at once on a press on a piece, which the next step takes if it may
                    if (_tutorialSteps[_tutorialAt].tur == "hata" && _jamAt130 < 1e8f && PressThrough140(pt)) return;
                    if ((_tutorialSteps[_tutorialAt].tur == "hata" || _tutorialSteps[_tutorialAt].tur == "booster_ret" && _jamAt130 >= 0 && _jamAt130 < 1e8f) && PressAfterJam130()) NextScriptedTutorial();
                    return;
                }
                var step = _tutorialSteps[_tutorialAt];
                if (step.tur == "booster" || step.tur == "booster_hedef" || step.tur == "booster_ret")
                { TapTutorialBooster(pt, step); return; }
                if (step.tur == "serbest") { PressFree130(pt); return; }   // PM_130: the player's own move
                if (step.tur != "surukle" && step.tur != "hata")
                {
                    // PM_140 §1b.3: a press on a piece closes an explanation at once (the next step takes it if it may)
                    if (TapStep130(step) && PressThrough140(pt)) return;
                    // PM_130 §2.1: no button; a tap anywhere goes on once the box has been read (a short word also goes by itself)
                    PressTapStep130();
                    return;
                }
                PressStep140(pt, step);
                return;
            }

            if (UseHud54 && _bar.HitAction(pt) == BarAction.Pause) { Haptics.Button(); UiSounds.AsTok(); OpenPause54(); return; }   // PM_104 §3: Durdur's tok   // PM_98 §3: tick + select
            if (_hud.RestartRect.Contains(pt))
            {
                Haptics.Button();
                if (!Art.On) { StartLevel(_index); return; }
                OpenCard("pause", new Card(_world, _screen, CardOrder, "Pause").Title(Texts.Paused)
                    .Button("resume", Texts.Resume, true).Button("restart", Texts.Restart, false).Button("menu", Texts.MainMenu, false).Finish());
                return;
            }
            if (_hud.LevelRect.Contains(pt)) { Haptics.Button(); OpenList(); return; }

            var b = _bar.Hit(pt);
            if (b.HasValue)
            {
                Haptics.Button();
                if (!_session.IsUnlocked(b.Value)) { UiSounds.Request(UiSounds.Kind.Dull); _bar.LockedNotice(b.Value, _session); return; }
                _boosters.Tap(b.Value);
                if (_boosters.Asking.HasValue)
                    OpenCard("ask", Screens.Ask(_world, _screen, _boosters, _boosters.Asking.Value, CardOrder));
                return;
            }
            if (_session.IsOver) return;

            if (_boosters.Armed == Booster.Scissors)
            {
                var j = _board.JointAt(pt);
                if (j.HasValue) _boosters.TapJoint(j.Value.x, j.Value.y, j.Value.vertical);
                return;
            }
            int piece = _board.PieceAt(pt);
            if (_boosters.Armed == Booster.Hammer)
            {
                if (piece >= 0 && _boosters.TapPiece(piece) == CommandResult.Unbreakable) HammerRefused132(piece);
                return;
            }
            if (_boosters.BlocksDrag) return;
            // a press just outside the board takes the nearest edge piece (PRODUCT.md K1)
            piece = _board.GrabAt(pt, out bool outside);
            if (piece >= 0 && _session.NailAt(piece) > 0) { _board.Clang(piece); QaGrab131(piece); Contact131.LockRing(_world, _board, piece); PlaySfx105(Sfx105.Kind.KilitDokun, 1f); }     // web: pinned, refuse and say so; PM_105: its locked rattle; PM_131 §4.2: a red ring
            if (piece >= 0 && _drag.Press(piece, pt.x, pt.y, Time.unscaledTimeAsDouble, outside)) { BeginGesture(pt); }
        }

        void TapTutorialBooster(Vector2 pt, TutorialStep step)
        {
            if (!TutorialScript.BoosterOf(step.booster, out var b)) return;
            if (step.tur == "booster_ret")
            {
                // PM_132 §3.1: the hammer is refused on the bomb (shake, red ring, the box); the step goes on by itself
                if (_board.PieceAt(pt) != _hammerBomb132) { _spotlight?.Restart(); return; }
                HammerRefused132(_hammerBomb132);
                return;
            }
            if (step.tur == "booster")
            {
                if (_bar.Hit(pt) != b) { _spotlight?.Restart(); return; }
                _session.FreeUse = b;
                if (b == Booster.Scissors || b == Booster.Hammer)
                {
                    if (!TutorialScript.BoosterTarget(_session, b, out _boosterTarget, out _boosterJoint))
                    {
                        Debug.LogWarning($"Tutorial: slot {_index + 1} {b} has no target; target step skipped.");
                        _session.FreeUse = null;
                        // No effect is possible: leave training incomplete, skip this attempt's target step.
                        _tutorialAt++;
                        NextScriptedTutorial();
                        return;
                    }
                    // BoosterControls rejects zero stock before arming; lend one only during selection.
                    int stock = _session.Stock(b);
                    _session.SetStock(b, System.Math.Max(1, stock));
                    _boosters.Tap(b);
                    _session.SetStock(b, stock);
                    NextScriptedTutorial();
                }
                else
                {
                    _trainingUse = b;
                    var result = b == Booster.Wand ? _session.UseWand() : _session.UseClock();
                    if (result != CommandResult.Ok)
                    {
                        _trainingUse = null;
                        _bar.Notice(Texts.BoosterPrompt(_boosters), 1.6f);
                        _spotlight?.Restart();
                        Debug.LogWarning($"Tutorial: {b} failed ({result}); tap again to retry.");
                    }
                }
            }
            else
            {
                if (b == Booster.Scissors)
                {
                    var joint = _board.JointAt(pt);
                    if (!joint.HasValue || joint.Value != _boosterJoint) { _spotlight?.Restart(); return; }
                    _trainingUse = b;
                    _boosters.TapJoint(_boosterJoint.x, _boosterJoint.y, _boosterJoint.vertical);
                }
                else
                {
                    if (_board.PieceAt(pt) != _boosterTarget) { _spotlight?.Restart(); return; }
                    _trainingUse = b;
                    _boosters.TapPiece(_boosterTarget);
                }
            }
            RefreshPlaying();
        }

        void OpenList()
        {
            int current = _mode == Mode.Playing ? _index : _progress.Next();
            UiSounds.Request(UiSounds.Kind.Open);
            _list = new Screens.LevelList(_world, _screen, _set.Levels, _progress, current, CardOrder + 100);
        }

        void UpdateFpsLabel()
        {
            float dt = Mathf.Max(Time.unscaledDeltaTime, 1e-4f);
            _fpsLabelAcc += dt; _fpsLabelFrames++;
            _fpsLabelWorst = Mathf.Max(_fpsLabelWorst, dt);
            if (_fpsLabelAcc < 1f) return;
            _fpsLabel.Text = $"FPS {_fpsLabelFrames / _fpsLabelAcc:0}  min {1f / _fpsLabelWorst:0}";
            _fpsLabelAcc = 0; _fpsLabelFrames = 0; _fpsLabelWorst = 0;
        }

        void UpdateDebug()
        {
            float dt = Mathf.Max(Time.unscaledDeltaTime, 1e-4f);
            _fpsAcc += dt; _fpsFrames++;
            if (_fpsAcc >= .5f) { _fpsShown = _fpsFrames / _fpsAcc; _fpsAcc = 0; _fpsFrames = 0; }
            if (_drag != null && _drag.Active)
            {
                _dragFps.Add(1f / dt);
                if (_dragFps.Count > 900) _dragFps.RemoveAt(0);
            }
            string median = "-";
            if (_dragFps.Count > 0)
            {
                var sorted = new List<float>(_dragFps);
                sorted.Sort();
                median = $"{sorted[sorted.Count / 2]:0} (n={sorted.Count})";
            }
            string where = _mode == Mode.Playing ? $"{_session.Level.Id}  hücre {_board.Cell:0} pt" : "menü";
            var q = _telemetry.Queue;
            string net = _telemetry.Enabled ? "açık" : "kapalı";
            string last = _drag?.Last != null ? _drag.Last.ToString() : "-";
            _debug.Text = $"{where}  FPS {_fpsShown:0}  sürüklerken medyan {median}\n" +
                          $"gönderim {net}  kuyruk {q.Rows.Count}  gönderilen {_telemetry.Sender.Sent}  ayrılan {q.Parked}\n" +
                          $"son sürükleme: {last}";
        }

        // ---- editor screenshots -------------------------------------------------------------

        /* Renders a screen at a point size and scale into a PNG. Play mode only.
           state: "" board at start; "win" / "bomb" / "time" result card;
           "charset" a line with every Turkish letter; "menu"; "levels";
           "intro"; "ask" (wand or clock question); "scissors" (joints shown). */
        public string RenderShot(string levelId, int widthPt, int heightPt, int scale, string path, string state = "")
        {
            int idx = -1;
            for (int i = 0; i < _set.Levels.Count; i++) if (_set.Levels[i].Id == levelId) idx = i;
            if (idx < 0 && designs != null && levelId.StartsWith("D"))      // a level-editor design
            {
                _set = LevelParser.Parse(designs.text);
                _designSet = true;
                _progress = new Progress(_log, _set.Levels) { UnlockAll = true };
                for (int i = 0; i < _set.Levels.Count; i++) if (_set.Levels[i].Id == levelId) idx = i;
            }
            if (idx < 0) return "no level " + levelId;

            var rt = new RenderTexture(widthPt * scale, heightPt * scale, 24);
            var prevTarget = _cam.targetTexture;

            LeaveLevel();
            _index = idx;
            _session = _log.Start(_set.Levels[idx], Client, new Mulberry32(1));
            _session.HammerOldRule = HammerOldRule132;
            _boosters = new BoosterControls(_session);
            _mode = state == "menu" ? Mode.Menu : Mode.Playing;
            _introOpen = state == "intro";
            ResetScriptedTutorial(true);
            if (state != "" && state != "intro") _tutorialSteps.Clear();
            _endAt = -1;
            switch (state)
            {
                case "win": foreach (var m in SmartPlayer.Play(_session.Level).Moves) _session.TryExit(m.Piece, m.Dir); break;
                case "bomb": foreach (var m in _session.Level.Solution) if (!_session.IsOver) _session.TryExit(m.Piece, m.Dir); break;
                case "time": _session.Tick(_session.TimeLeft); break;
            }

            _screenPx = new Vector2Int(rt.width, rt.height);
            _dpr = scale;
            _screen = new Vector2(widthPt, heightPt);
            _safe = Vector4.zero;
            Build(immediate: true);
            if (_session.IsOver && _card == null) ShowResult();
            // G1: the picture straight from disk, since a shot cannot wait for the download
            var image = _session.Level.Image;
            if (image != null && _board != null && System.IO.File.Exists($"{Application.streamingAssetsPath}/{LevelImages.Folder}/{image}"))
            {
                var pic = new Texture2D(2, 2);
                pic.LoadImage(System.IO.File.ReadAllBytes($"{Application.streamingAssetsPath}/{LevelImages.Folder}/{image}"));
                pic.wrapMode = TextureWrapMode.Clamp;
                _board.SetImage(pic);
            }
            if (state == "levels") OpenList();
            if (state == "ask")
            {
                var b = _boosters.StateOf(Booster.Wand) == BoosterButton.Ready ? Booster.Wand : Booster.Clock;
                _boosters.Tap(b);
                if (_boosters.Asking.HasValue) OpenCard("ask", Screens.Ask(_world, _screen, _boosters, _boosters.Asking.Value, CardOrder));
            }
            if (state == "scissors") { _boosters.Tap(Booster.Scissors); RefreshPlaying(); }
            if (state == "charset")
                TextView.Create(_world, "charset", "Türkçe: ğ ü ş ı ö ç İ  Ğ Ü Ş I Ö Ç", 15, Draw.Hex("#eaf3f2"), order: DebugOrder)
                    .transform.localPosition = Draw.W(widthPt / 2f, _board.Origin.y + _board.Size.y + 40);
            _session.EventRaised += OnEvent;

            _cam.targetTexture = rt;
            _cam.Render();
            var prevActive = RenderTexture.active;
            RenderTexture.active = rt;
            var tex = new Texture2D(rt.width, rt.height, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0);
            tex.Apply();
            System.IO.File.WriteAllBytes(path, tex.EncodeToPNG());
            RenderTexture.active = prevActive;
            _cam.targetTexture = prevTarget;
            Destroy(tex);
            rt.Release();
            string info = $"{levelId} {state} {widthPt}x{heightPt}: cell {(_board != null ? _board.Cell : 0)} pt";
            _screenPx = Vector2Int.zero;      // forces a normal layout next frame
            return info;
        }
    }
}
