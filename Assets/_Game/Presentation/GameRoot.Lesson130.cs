using System.Collections.Generic;
using System.Text;
using ReverseSolver.Core;
using UnityEngine;

namespace ReverseSolver.Presentation
{
    /* PM_130 §2, the lessons' rules (on PM_127's language, GameRoot.Lesson127):
         tap          no "Devam" button: a step with nothing to play goes on from a tap anywhere once its box has been up
                      0.6 s (a step with a little scene: one whole loop, 2.4 s; the lock's try: 1.6 s); then a faint
                      beating finger shows under the box (TapCue130). A tap before that does nothing.
         show         the clock stands still (the clock lesson's frozen part runs its freeze).
         practice     when the show is over: the lesson's second instance, unaided, no dark; the task's box once
                      ("Now open the other lock yourself!"), the target glowing; strips and the hint as in play; the
                      clock runs. A bomb or the time ends it: "Try again!" and the board goes back to where the
                      practice began (GameSession.Rewind); no loss, no row, no continue.
         boosters     the target step lit with the hand (scissors' joint, hammer's piece, the wand's area and its OK);
                      after the effect "what happened" with what it opened lit (tap), then "when to use it" (tap);
                      the first use free and one more in stock.
       Scenes: the lock's piece trying to slide and rattling (BoardView.LockTry130), the bomb's little scene
       (BombMini130), "both dropped" (BoardView.ShakeBombs130). */
    public sealed partial class GameRoot
    {
        public const float TapGate130 = Gate140, SceneGate130 = 2.4f, LockGate130 = 1.6f;   // PM_140 §1b.3: every gate 0.3 s
        float _stepShownAt130 = -1, _stepGate130 = TapGate130, _jamAt130 = -1, _lockShakeAt130 = -1;
        TapCue130 _cue130;
        BombMini130 _bombMini130;
        bool _bombMiniNew130;
        int _k1_130 = -1, _b1_130 = -1;

        GameSession.Mark _mark130;
        bool _practice130;
        LessonBox127 _task130;
        float _taskAt130 = -1, _retryAt130 = -1, _rewindAt130 = -1;
        int _practicePiece130 = -1;
        string _practiceKey130;

        HashSet<int> _freeBefore130 = new HashSet<int>();
        int _wandZone130 = -1;

        /* A level that teaches (an obstacle or a booster) on sl100. */
        bool LessonLevel130 => _slSet && !LessonsOff132 && _session?.Level != null && (_session.Level.Lesson != null || _session.Level.BoosterIntro != null);
        /* PM_132 §1: &ders=0 opens a lesson level as plain play (the board's size and place to compare with). */
        static bool LessonsOff132 => Host.Current.Query("ders") == "0";
        public bool Practice130 => _practice130;
        public bool Rewinding130 => _rewindAt130 >= 0;

        static bool TapStep130(TutorialStep step) => step.tur == "goster" || step.tur == "kural";
        bool StepShown130 => TutorialActive && _spotlight != null && !_lessonWaiting127;
        bool TapOpen130 => StepShown130 && Time.unscaledTime >= _stepShownAt130 + _stepGate130;
        /* For the tester (&qa=1): seconds until a tap goes on (0: now). */
        public float TapGateLeft130 => StepShown130 ? Mathf.Max(0, _stepShownAt130 + _stepGate130 - Time.unscaledTime) : 0;

        int K1_130
        {
            get
            {
                if (_k1_130 < 0) _k1_130 = LessonPick.Lock1(_session);
                return _k1_130;
            }
        }
        int B1_130
        {
            get
            {
                if (_b1_130 < 0) _b1_130 = LessonPick.Bomb1(_session);
                return _b1_130;
            }
        }

        void ResetLesson130()
        {
            _stepShownAt130 = _jamAt130 = _lockShakeAt130 = -1; _stepGate130 = TapGate130;
            if (_bombMini130 != null) Destroy(_bombMini130.gameObject);
            _bombMini130 = null;
            _k1_130 = _b1_130 = -1;
            _mark130 = null; _practice130 = false;
            DismissTask130();
            _taskAt130 = _retryAt130 = _rewindAt130 = -1;
            _practicePiece130 = -1; _practiceKey130 = null;
            _practiceBooster132 = null; _boosterTaskShown132 = false;
            _freeBefore130.Clear(); _wandZone130 = -1;
        }

        // ---- the step's scene and its tap gate ----

        /* Before the step's spotlight: the bomb's little scene (kept over the steps that show it). */
        void SceneBefore130(TutorialStep step)
        {
            _bombMiniNew130 = false;
            if (step.sahne == "bomba" && _board != null)
            {
                if (_bombMini130 == null)
                {
                    int b1 = B1_130;
                    if (b1 >= 0)
                    {
                        // PM_131 §2: in band 1 (or 3), never on the board
                        var keep140 = Important127(); keep140.AddRange(BombBalls140());   // PM_140 tur 1: the whole ball, not its middle
                        Layout131.PlaceScene(Bands131(), BombMini130.Size(_screen), ChainMini127.MinHeight, keep140, out var frame, out _, 0, true);
                        _bombMini130 = BombMini130.Show(_world, frame, _board, b1); _bombMiniNew130 = true;
                    }
                }
            }
            else EndBombMini130();
        }

        void EndBombMini130()
        {
            if (_bombMini130 != null) Destroy(_bombMini130.gameObject);
            _bombMini130 = null;
        }

        /* After it: how long a tap waits, the scene's start. */
        void SceneAfter130(TutorialStep step, bool newMini)
        {
            float now = Time.unscaledTime;
            _stepShownAt130 = now;
            _jamAt130 = -1;
            _stepGate130 = TapGate130;
            if (_bombMiniNew130) _stepGate130 = BombMini130.Loop;   // one whole loop of the scene (PM_131: 3.0 s)
            else if (step.mini > 0 && newMini) _stepGate130 = step.mini == 3 ? (ChainGate138 > 0 ? ChainGate138 : ChainMini127.Loop3) : SceneGate130;   // PM_138 §2.3
            if (step.sahne == "kilit") { _stepGate130 = LockGate130; _lockShakeAt130 = now + .35f; }
            _stepGate130 = Gate140;   // PM_140 §1b.3: a scene plays on, a tap goes on after 0.3 s (the lock's shake keeps its 1.6 s round)
            if (step.sahne == "titre" && _board != null) _board.ShakeBombs130();
            if (Host.Debug) Debug.Log($"[ders] adim {step.slot}.{step.adim} {step.tur} {step.metinAnahtari} kapi {_stepGate130:0.0}");
        }

        Dir LockDir130()
        {
            int k = K1_130;
            if (k < 0 || !_session.Board.IsPresent(k)) return Dir.U;
            var ways = TravelRule.ExitDirs(_session.Board, k);
            return ways.Count > 0 ? ways[0] : Dir.U;
        }

        /* Every frame while playing (from TickLesson127). */
        void TickLesson130()
        {
            if (_session == null || _mode != Mode.Playing) return;
            float now = Time.unscaledTime;
            if (_retryAt130 >= 0 && now >= _retryAt130 && Tempo133Ready)   // PM_133 §1 (tur 1: 0.6 s after an exit)
            {
                _retryAt130 = -1;
                var at = _board != null ? _board.Origin + _board.Size / 2 : _screen / 2;
                LessonNote130.Retry(_world, at, _screen, 1.2f);
                Text133("retry");
            }
            if (_rewindAt130 >= 0 && now >= _rewindAt130) { _rewindAt130 = -1; RewindNow130(); return; }
            if (_session.IsOver) return;
            if (StepShown130)
            {
                var step = _tutorialSteps[_tutorialAt];
                // the tap cue, once a tap goes on
                if (TapStep130(step) && step.sure <= 0 && _cue130 == null && TapOpen130 && _spotlight.ButtonRect.width > 0)
                {
                    _cue130 = TapCue130.Show(_spotlight.transform, _spotlight.CueAt, Lesson127.BoxOrder + 6);   // PM_138: the slim line's cue in its end
                    if (_spotlight.Line138) _cue130.Solid140();   // PM_140 §2.4: 70 % in the line
                }
                // the lock tries to slide and rattles, again and again
                if (step.sahne == "kilit" && _lockShakeAt130 >= 0 && now >= _lockShakeAt130)
                {
                    _lockShakeAt130 = now + LockGate130;
                    int k = K1_130;
                    if (k >= 0 && _session.Board.IsPresent(k) && _board != null) { _board.LockTry130(k, LockDir130()); PlaySfx105(Sfx105.Kind.KilitDokun, .6f); }
                }
                // the clock lesson's free part ends with the freeze
                // PM_131 §4.10: a push begun in the freeze finishes as a push (it was swallowed by the next step's tap)
                if (step.tur == "serbest" && step.booster == "clock" && _tutorialUntil < 0 && now > _stepShownAt130 + .5f &&
                    _session.FreezeLeft <= 0 && !BoosterBusy21 && !(_drag != null && _drag.Active) && _pendingExits.Count == 0)
                { _tutorialUntil = now + .2f; _graceUntil131 = now + .2f + FreeGrace131Seconds; }
            }
            if (LessonLevel130 && _mark130 == null && !TutorialActive && !_diving && _board != null && !_introOpen) BeginPractice130();
            if (_taskAt130 >= 0 && now >= _taskAt130) { _taskAt130 = -1; ShowTask130(); }
            TickPracticeLine138();
        }

        /* PM_130 §2.1: the clock stands still while the lesson shows (the clock lesson: its freeze runs, and after it
           the clock runs too, as its line says). */
        bool LessonClockHeld130 => LessonLevel130 && TutorialActive && _session.FreezeLeft <= 0 && !ClockLessonRuns130(_tutorialSteps[_tutorialAt]);
        /* The clock lesson's clock runs in the player's own play and on "Time runs again."; the "when to use it" box
           holds it like every other line (tur 1: a slow reader lost ~2 s there and came to the practice with 20 s). */
        static bool ClockLessonRuns130(TutorialStep st) => st.booster == "clock" && (st.tur == "serbest" || st.metinAnahtari == "lesson_clock_again" || st.metinAnahtari == "lesson_clock_intro" ||
            st.metinAnahtari == "lesson_clock");   // PM_132 §3.2 (tur 1): "Choose the CLOCK!" ran stopped; no lesson pause in this lesson

        // ---- presses ----

        /* PM_131 §4.10 (tur 1: the push right at the freeze's end was still swallowed: the next step's box came up under
           the finger, its gate and its tap took the press): a press up to 0.45 s after the free part ends is a move. */
        public const float FreeGrace131Seconds = .45f;
        float _graceUntil131 = -1;
        bool FreeGrace131 => TutorialActive && (_graceUntil131 > Time.unscaledTime || _tutorialUntil >= 0 && _tutorialSteps[_tutorialAt].tur == "serbest");
        /* Tur 3 (impatient: a push 0.7 s after the freeze was the box's tap): "Time runs again." lights the clock, not the
           board (no dark), goes by itself, and a press on a piece while it shows is a move. */
        bool ClockAgainPiece131(Vector2 pt) => TutorialActive && _tutorialUntil < 0 && _board != null &&
            _tutorialSteps[_tutorialAt].metinAnahtari == "lesson_clock_again" && _board.GrabAt(pt, out _) >= 0;

        /* A press anywhere on a level: the practice's box goes. */
        void PressLesson130() { DismissTask130(); _handHidden140 = null; }   // PM_140: a press: the hidden hand stays hidden

        /* A tap step: early taps do nothing. */
        bool PressTapStep130()
        {
            if (!TapOpen130) return false;
            Haptics.Button(); UiSounds.Request(UiSounds.Kind.Tick);
            NextScriptedTutorial();
            return true;
        }

        /* A free step (the lock's last move, the clock's frozen time): a normal move. */
        void PressFree130(Vector2 pt)
        {
            if (_session.IsOver || _boosters.BlocksDrag) return;
            int piece = _board.GrabAt(pt, out bool outside);
            if (piece >= 0 && _session.NailAt(piece) > 0) { _board.Clang(piece); QaGrab131(piece); Contact131.LockRing(_world, _board, piece); PlaySfx105(Sfx105.Kind.KilitDokun, 1f); }
            if (piece >= 0 && _drag.Press(piece, pt.x, pt.y, Time.unscaledTimeAsDouble, outside)) BeginGesture(pt);
        }

        /* A guided try of a locked piece: the lock's rattle and sound (the press itself records the jam). */
        void PressLocked130(int piece)
        {
            if (piece < 0 || _session.NailAt(piece) <= 0) return;
            _board.Clang(piece); QaGrab131(piece);   // the touch reached the locked piece: it rattles
            Contact131.LockRing(_world, _board, piece);   // PM_131 §4.3: the lock shakes with a red ring
            PlaySfx105(Sfx105.Kind.KilitDokun, 1f);
        }

        /* After a "try it" jam the box says why; a tap goes on 0.6 s later (or it goes by itself). */
        bool PressAfterJam130() => _jamAt130 < 0 || Time.unscaledTime >= _jamAt130 + TapGate130;

        void JammedStep130(TutorialStep step)
        {
            _jamAt130 = Time.unscaledTime;
            _tutorialUntil = Time.unscaledTime + (step.bekle > 0 ? step.bekle : 1.2f);
        }

        // ---- the practice ----

        void BeginPractice130()
        {
            // PM_133 §3 (clock 18): the practice's time from a slow player (2.6 s a move), set before its mark.
            // PM_133_EK §3: the timer started with it (ClockStart133) and runs on: raised only if a slow player would
            // come short (no visible jump otherwise)
            ClockJump133 = 0;
            if (ClockLesson133 && _tutorialSteps.Count > 0 && !_session.IsOver)
            {
                var rest = SmartPlayer.PlayFrom(_session, 20000);
                int need = rest.Moves.Count > 0 ? LessonCheck130.ClockPractice133(rest.Moves.Count) : 0;
                double was = _session.TimeLeft;
                // only a floor (a player who read very slowly): the practice's clock and its "Try again" +10 s cover the rest
                if (was < ClockFloor133) { _session.SetTimeLeft(ClockFloor133); ClockJump133 = ClockFloor133 - was; }
                if (Host.Debug || _qa130) Debug.Log($"[ders] saat uygulamasi {rest.Moves.Count} hamle, gereken {need} sn, sayac {was:0.0} -> {_session.TimeLeft:0.0} sn");
            }
            _mark130 = _session.MarkNow();
            _practice130 = true;
            bool taught = _tutorialSteps.Count > 0;   // the show ran on this visit
            string key = null; int piece = -1;
            switch (_session.Level.Lesson)
            {
                case "lock": key = "practice_lock"; piece = LessonPick.Lock1(_session); break;
                case "bomb": key = "practice_bomb"; piece = LessonPick.Bomb1(_session); break;
                case "chain": key = "practice_chain"; piece = LessonPick.OtherPair(_session, -1); break;
                case "wall": key = "practice_wall"; piece = LessonPick.WallPiece2(_session, out _); break;
                default:
                    // PM_133 §3.6: after a booster lesson no "Now you use it!" box and no pulse (using it is not forced);
                    // the soft way into free play instead: "For example, slide this." (§2)
                    // PM_138 §2.5: the lesson's "when" line first, by the slot (no pulse), then that support
                    if (taught && PracticeLine138(out var line138)) key = line138;
                    if (taught) SoftFirst133();
                    break;
            }
            if (_boosterTaskShown132) key = null;
            _practicePiece130 = piece;
            _practiceKey130 = taught && (piece >= 0 || _practiceBooster132.HasValue) ? key : null;
            if (_practiceKey130 != null) _taskAt130 = Time.unscaledTime + .5f;   // after "Great!" (in the box, PM_131)
            if (Host.Debug) Debug.Log($"[ders] uygulama bolum {_session.Level.Number} parca {piece} kutu {_practiceKey130 ?? "-"}");
        }

        void ShowTask130()
        {
            DismissTask130();
            if (_practiceKey130 == null || _board == null || _session.IsOver) return;
            bool onSlot = _practiceBooster132.HasValue && (_practicePiece130 < 0 || !_session.Board.IsPresent(_practicePiece130));
            if (!onSlot && (_practicePiece130 < 0 || !_session.Board.IsPresent(_practicePiece130))) return;
            string text = Texts.TutorialCopy(_practiceKey130);
            if (text.Contains("{0}")) text = string.Format(text, _session.FuseAt(_practicePiece130));
            var rect = onSlot ? _bar.RectOf(_practiceBooster132.Value) : PieceRect130(_practicePiece130);
            _task130 = LessonNote130.Task(_world, _screen, text, rect, Bands131(), TaskKeep131(onSlot ? -1 : _practicePiece130), Line139(_practiceKey130, text));   // PM_131 §2, PM_139 §5 (6)
            if (!onSlot) _board.GlowFreed(new[] { _practicePiece130 });
            if (_practiceQuiet138) _taskUntil138 = Time.unscaledTime + PracticeLineSeconds138;   // PM_138: goes by itself
            if (_practiceBooster132.HasValue)
            {
                if (!_practiceQuiet138) _bar.Pulse(_practiceBooster132.Value, PracticePulse132);
                _boosterTaskShown132 = true; _practiceKey130 = null;   // once (a rewind does not bring it back)
            }
        }

        /* PM_133_EK §3: the clock lesson's timer from the start: the slow player's time for the whole board (the practice
           comes with what is left of it, no jump); ClockJump133: seconds the practice still had to add (the tester). */
        public double ClockJump133 { get; private set; }
        public int ClockStartSeconds133 { get; private set; }
        /* Karar: the practice's time (the slow bot's, PM_133 §3) for what the lesson leaves (the bot's lesson,
           LessonCheck130), plus what the lesson's own clock runs (its intro, "Choose the CLOCK!", "Time runs again."):
           the practice starts with about its time and nothing is added. The whole board with this time is still too
           short for a slow player (the intro's "you can't finish") and the freeze gives the lesson's moves. */
        public const int ClockRun133 = 6, ClockFloor133 = 8;
        void ClockStart133()
        {
            ClockStartSeconds133 = 0;
            if (_session == null || !LessonLevel130 || !ClockLesson133 || _tutorialSteps.Count == 0 || _session.IsOver) return;
            int rest = ClockRest133(_session.Level);
            if (rest <= 0) return;
            ClockStartSeconds133 = LessonCheck130.ClockPractice133(rest) + ClockRun133;
            _session.SetTimeLeft(ClockStartSeconds133);
            if (Host.Debug || _qa130) Debug.Log($"[ders] saat baslangic: uygulama {rest} hamle, {ClockStartSeconds133} sn");
        }
        /* The moves a SLOW player has left for the practice: the whole board's moves minus what he does in
           the 10 frozen seconds at 2.6 s a move (LessonCheck130's own rule). The fast bot's lesson empties
           far more of the board while frozen, which left the slow player too little time (PM_133_EK final round). */
        public static int ClockRest133(LevelData level)
        {
            int all = SmartPlayer.PlayFrom(new GameSession(level, 1, "lesson", new Mulberry32(1)), 20000).Moves.Count;
            return System.Math.Max(0, all - (int)(GameSession.FreezeSeconds / LessonCheck130.SlowPace133));
        }
        bool ClockLesson133 => _session?.Level?.BoosterIntro != null && TutorialScript.BoosterOf(_session.Level.BoosterIntro.Id, out var cb) && cb == Booster.Clock;

        /* PM_132 §3: the booster lessons' practice */
        public const float PracticePulse132 = 2f;
        Booster? _practiceBooster132;
        bool _boosterTaskShown132;
        public Booster? PracticeBooster132 => _practiceBooster132;

        void DismissTask130()
        {
            if (_task130 != null) LessonNote130.Dismiss(_task130);
            _task130 = null;
        }

        public Rect TaskRect130 => _task130 != null && _task130.Root != null ? _task130.Rect : Rect.zero;
        public int PracticePiece130 => _practicePiece130;
        // the editor's step checks (PM_127 §4 on PM_130's lessons): the lesson's own things over the dark
        public Rect BombMiniRect130 => _bombMini130 != null ? _bombMini130.Frame : Rect.zero;
        public Rect BoosterTitle130 => _boosterView21 != null ? _boosterView21.TitleArea : Rect.zero;

        Rect PieceRect130(int piece)
        {
            var cells = _session.Level.Pieces[piece];
            float x0 = float.MaxValue, y0 = float.MaxValue, x1 = float.MinValue, y1 = float.MinValue;
            foreach (var c in cells) { x0 = Mathf.Min(x0, c.X); y0 = Mathf.Min(y0, c.Y); x1 = Mathf.Max(x1, c.X + 1); y1 = Mathf.Max(y1, c.Y + 1); }
            return Rect.MinMaxRect(_board.Origin.x + x0 * _board.Cell, _board.Origin.y + y0 * _board.Cell, _board.Origin.x + x1 * _board.Cell, _board.Origin.y + y1 * _board.Cell);
        }

        /* OnEvent's Finished: a practice's bomb or time: "Try again!" and back to the practice's start; nothing is
           recorded (true: handled). */
        bool LossRewinds130(GameEvent e)
        {
            if (_mark130 == null || !(e.Outcome == Outcome.Bomb || e.Outcome == Outcome.Time)) return false;
            _drag?.Cancel();
            _boosters?.Disarm();
            _selected21 = null;
            if (P21Boosters)
            {
                _effect21 = null; _clockAge21 = -1;
                if (_trainingUse.HasValue) { _trainingUse = null; _session.FreeUse = null; }
            }
            DismissTask130();
            ClearHint84();
            if (e.Outcome != Outcome.Bomb) Haptics.Play(Haptics.Kind.Error);   // the bomb's at its blast (PM_133 §4)
            // PM_133 §1: "Try again!" after the blast and 1.0 s
            float after = e.Outcome == Outcome.Bomb ? BombMotion.BlastSeconds133 + Quiet133 : 1f;
            _retryAt130 = Time.unscaledTime + after;
            _rewindAt130 = Time.unscaledTime + after + 1.2f;
            Debug.Log($"[ders] geri sarma {e.Outcome} bolum {_session.Level.Number}");
            return true;
        }

        public const int ExtraSeconds131 = 10;
        void RewindNow130()
        {
            if (_mark130 == null || _session == null) return;
            // PM_131 §4.12: from the third rewind on the practice starts with 10 s more
            // PM_133 §3: the clock lesson's practice from the first "Try again" on
            _session.Rewind(_mark130, _session.Rewinds >= 2 || ClockLesson133 ? ExtraSeconds131 : 0);
            _inventory?.Apply(_session);   // what is in stock now (a booster spent in the try stays spent)
            Music.Duck(false);
            _pendingExits.Clear();
            Layout();
            _board?.Deal();
            _guideIdleAt82 = Time.unscaledTime;
            if (_practiceKey130 != null) _taskAt130 = Time.unscaledTime + .6f;
        }

        // ---- boosters (the P21 flow on sl100) ----

        /* The chosen booster's target in its lesson: the scissors' joint or the hammer's piece lit with the tapping
           hand; the wand's area (no dark: its own selection shows) with the hand. */
        void BoosterTarget130(Booster b)
        {
            if (_board == null) return;
            if (_spotlight != null) Destroy(_spotlight.gameObject);
            _spotlight = null;
            if (b == Booster.Wand)
            {
                int q = WandLessonQuadrant133(LessonPick.WandQuadrant(_session, out _));
                if (q < 0 || !_regions21[q]) { q = -1; for (int i = 0; i < 4; i++) if (_regions21[i]) { q = i; break; } }
                _wandZone130 = q;
                if (q >= 0) WandSpot130(false);
                return;
            }
            if (b == Booster.Clock || !TutorialScript.BoosterTarget(_session, b, out _boosterTarget, out _boosterJoint)) return;
            var step = new TutorialStep { tur = "booster_hedef", booster = b.Id(), metinAnahtari = b == Booster.Hammer ? "lesson_hammer_target" : "lesson_scissors_target" };
            _plan127 = Plan127(step, b);
            _spotlight = TutorialSpotlight.Lesson(_world, _screen, _board, _plan127);
            _stepShownAt130 = Time.unscaledTime;
        }

        /* The wand's area, then its OK, with the hand and one line; the selection's own dim shows (no dark). */
        void WandSpot130(bool confirm)
        {
            if (_boosterView21 == null || _wandZone130 < 0) return;
            if (_spotlight != null) Destroy(_spotlight.gameObject);
            var target = confirm ? _boosterView21.ConfirmRect : _boosterView21.ZoneRect(_wandZone130);
            if (target.width <= 0) return;
            var plan = new TutorialSpotlight.Plan
            {
                Text = Texts.TutorialCopy(confirm ? "lesson_wand_confirm" : "lesson_wand_target"),
                NoVeil = true, HandOn = true, HandTap = true, HandCell = target.center,
                Top = Hud54.TopBottom(_screen, _safe.y) + 6, Bottom = _screen.y - _safe.w - 6,
            };
            plan.Holes.Add(target);
            // PM_131 §4.8: the box off the "Magic Wand!" title, the glove off the "Change!" word
            if (_boosterView21.TitleArea.width > 0) plan.Avoid.Add(_boosterView21.TitleArea);
            if (confirm)
            {
                var c = _boosterView21.ConfirmRect;
                plan.Avoid.Add(new Rect(c.center - new Vector2(c.width * .42f, c.height * .3f), new Vector2(c.width * .84f, c.height * .6f)));
            }
            Protect131(plan);
            _plan127 = plan;
            _spotlight = TutorialSpotlight.Lesson(_world, _screen, _board, plan);
            _stepShownAt130 = Time.unscaledTime;
        }

        /* In a booster's lesson only its target goes (true: the press was the lesson's, handled or refused). */
        bool GuardBoosterPress130(Vector2 point)
        {
            if (!TutorialActive || !_selected21.HasValue || _trainingUse != _selected21) return false;
            var b = _selected21.Value;
            if (_bar.Hit(point) == b) { _spotlight?.Restart(); return true; }   // the slot again: the lesson keeps it chosen
            if (b == Booster.Wand && _wandZone130 >= 0 && _boosterView21 != null)
            {
                if (_region21 == _wandZone130 && _boosterView21.ConfirmRect.Contains(point)) return false;
                if (_boosterView21.ZoneRect(_wandZone130).Contains(point)) return false;
                if (WandNotJammed133(point)) return true;   // PM_133 §3 (25): "This area isn't jammed."
                _spotlight?.Restart(); return true;
            }
            if (b == Booster.Scissors && _boosterTarget >= 0)
            {
                var j = _board.JointAt(point);
                if (j.HasValue && j.Value.x == _boosterJoint.x && j.Value.y == _boosterJoint.y && j.Value.vertical == _boosterJoint.vertical) return false;
                _spotlight?.Restart(); return true;
            }
            if (b == Booster.Hammer && _tutorialSteps[_tutorialAt].tur == "booster_ret")
            {   // PM_132 §3.1 "Hit the bomb.": only the bomb (PressBooster21 refuses it), once
                if (_tutorialUntil < 0 && _board.PieceAt(point) == _hammerBomb132) return false;
                _spotlight?.Restart(); return true;
            }
            if (b == Booster.Hammer && _boosterTarget >= 0)
            {
                if (_board.PieceAt(point) == _boosterTarget) return false;
                _spotlight?.Restart(); return true;
            }
            return false;
        }

        /* The wand's area was chosen in its lesson: the hand goes to the OK. */
        void WandZoneChosen130()
        {
            if (TutorialActive && _trainingUse == Booster.Wand && _region21 == _wandZone130 && !WandAutoUse138()) WandSpot130(true);   // PM_138 §2.5
        }

        /* The effect starts: the lesson's spotlight goes (the effect plays in the open) and what was free is kept for
           the "what happened" step. */
        void EffectStarts130(Booster b)
        {
            // PM_138 §2.5: the wand's changed tabs 0.3 s after their grow (was 4 s); the scissors' as they were
            BoardView.MeltLinger130 = LessonLevel130 && TutorialActive && (b == Booster.Scissors || b == Booster.Wand) ? (b == Booster.Wand ? WandLinger138 : 4f) : 0f;
            // PM_140: the next line comes at once, its hand only once the changed tabs have shown (HandAfterMelt140)
            _meltEndsAt140 = BoardView.MeltLinger130 > 0 ? Time.unscaledTime + BoardView.MeltSeconds + Mathf.Min(BoardView.MeltLinger130, WandLinger138) : -1f;
            _freeBefore130 = new HashSet<int>(TravelRule.FreePieces(_session.Board));
            if (_trainingUse == b && _spotlight != null) { _spotlight.EffectPraise131(); _spotlight = null; }   // PM_131 §2: "Great!" in its box
            // the clock lesson: the freeze takes over from the lesson's pause, and the timer runs when it ends (it
            // does not wait for a first move; "Time runs again." is true at that moment)
            if (b == Booster.Clock && LessonLevel130) _session.ClockOnFirstMove = false;
        }

        /* The pieces the booster freed (present, free now, not before). */
        List<int> Freed130()
        {
            var list = new List<int>();
            foreach (int p in TravelRule.FreePieces(_session.Board))
                if (!_freeBefore130.Contains(p) && _session.NailAt(p) == 0) list.Add(p);
            return list;
        }

        /* The scissors' cut: the pieces on both sides of the joint. */
        List<int> CutPieces130()
        {
            var list = new List<int>();
            var a = new Cell(_joint21.x, _joint21.y);
            var c = new Cell(_joint21.x - (_joint21.vertical ? 1 : 0), _joint21.y - (_joint21.vertical ? 0 : 1));
            foreach (var cell in new[] { a, c })
            {
                if (!_session.Level.OnBoard(cell)) continue;
                int p = _session.Board.PieceAt(cell);
                if (p >= 0 && !list.Contains(p)) list.Add(p);
            }
            return list;
        }

        /* Plan127's PM_130 tokens: what a step lights. */
        void Light130(TutorialSpotlight.Plan plan, string token, Booster booster)
        {
            var l = _session.Level;
            void Lit(int p) { if (p >= 0 && p < l.Pieces.Count && _session.Board.IsPresent(p) && !plan.Lit.Contains(p)) plan.Lit.Add(p); }
            void Way(int p)
            {
                if (p < 0 || !_session.Board.IsPresent(p)) return;
                var ways = TravelRule.ExitDirs(_session.Board, p);
                if (ways.Count > 0) plan.Strips.AddRange(_board.StripLanes127(p, ways[0]));
            }
            switch (token)
            {
                case "kilit1": Lit(K1_130); break;
                case "cekic_bomba":   // PM_132 §3.1: the bomb and the one piece that closes its way
                    if (LessonPick.HammerBomb(_session, out int hb, out int hc)) { Lit(hb); Lit(hc); }
                    break;
                case "saat_kirmizi":   // PM_132 §3.2: the time panel, red and pulsing (Hud.SetAlarm)
                {
                    var tr = Hud54.TimeRect(_screen, _safe.y); float tsc = Hud54.Scale(_screen.x);
                    plan.Holes.Add(Rect.MinMaxRect(tr.xMin, tr.yMin, tr.xMax, tr.yMax + 14 * tsc));
                    break;
                }
                case "bomba_hepsi": foreach (var kv in _session.Bombs) Lit(kv.Key); break;
                case "kesilen": foreach (int p in CutPieces130()) Lit(p); foreach (int p in Freed130()) { Lit(p); Way(p); } break;
                case "acilan":
                    var freed = booster == Booster.Wand && _session.WandFreed.Count > 0 ? new List<int>(_session.WandFreed) : Freed130();
                    foreach (int p in freed) { Lit(p); Way(p); }
                    break;
                case "saat":
                {
                    // PM_131 §4.10: the box and the ice bar under it
                    var t = Hud54.TimeRect(_screen, _safe.y); float sc = Hud54.Scale(_screen.x);
                    plan.Holes.Add(Rect.MinMaxRect(t.xMin, t.yMin, t.xMax, t.yMax + 14 * sc));
                    break;
                }
                case "slot": if (_bar != null) { plan.Holes.Add(_bar.RectOf(booster)); plan.Rounds.Add(_bar.RectOf(booster)); } break;   // a round light on the round button
            }
        }

        /* Plan127's PM_130 "half lit" tokens. */
        void Half130(TutorialSpotlight.Plan plan, string token)
        {
            if (token != "bomba_hepsi") return;
            foreach (var kv in _session.Bombs)
            {
                if (!_session.Board.IsPresent(kv.Key)) continue;
                if (!plan.Lit.Contains(kv.Key)) plan.Lit.Add(kv.Key);
                foreach (var c in _session.Level.Pieces[kv.Key]) plan.Half.Add(CellRect127(c, .06f));
            }
        }

        // ---- the tester's fields (&qa=1) ----

        partial void QaLesson130(StringBuilder sb)
        {
            var inv = System.Globalization.CultureInfo.InvariantCulture;
            sb.Append(",\"gate\":").Append(TapGateLeft130.ToString("0.00", inv))
              .Append(",\"cue\":").Append(_cue130 != null ? 1 : 0);
            var step = _tutorialSteps[_tutorialAt];
            if (!string.IsNullOrEmpty(step.sahne)) sb.Append(",\"scene\":\"").Append(step.sahne).Append('"');
            if (_wandZone130 >= 0 && _trainingUse == Booster.Wand) sb.Append(",\"zone\":").Append(_wandZone130);
        }

        partial void QaGuide130(StringBuilder sb)
        {
            sb.Append(",\"gate\":").Append(GuideGateLeft130.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture))
              .Append(",\"cue\":").Append(_guideCue130 != null ? 1 : 0);
        }

        void QaPractice130(StringBuilder sb)
        {
            if (!LessonLevel130) return;
            sb.Append(",\"part\":\"").Append(TutorialActive ? "show" : _practice130 ? "practice" : "start").Append('"')
              .Append(",\"rewinds\":").Append(_session.Rewinds);
            if (_practicePiece130 >= 0) sb.Append(",\"ppiece\":").Append(_practicePiece130);
            if (_task130 != null) sb.Append(",\"task\":1");
            if (_rewindAt130 >= 0) sb.Append(",\"rewinding\":1");
            // PM_132 §3: the booster lesson's practice: which booster, its slot, how many the player has
            if (_practiceBooster132.HasValue && _bar != null)
            {
                var r = _bar.RectOf(_practiceBooster132.Value);
                sb.Append(",\"pb\":\"").Append(_practiceBooster132.Value.Id()).Append("\",\"pslot\":[").Append(r.center.x.ToString("0.#", System.Globalization.CultureInfo.InvariantCulture)).Append(',').Append(r.center.y.ToString("0.#", System.Globalization.CultureInfo.InvariantCulture))
                  .Append("],\"pstock\":").Append(_session.Stock(_practiceBooster132.Value));
            }
        }
    }
}
