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
        public const float TapGate130 = .6f, SceneGate130 = BombMini130.Loop, LockGate130 = 1.6f;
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
        bool LessonLevel130 => _slSet && _session?.Level != null && (_session.Level.Lesson != null || _session.Level.BoosterIntro != null);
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
                    if (b1 >= 0) { _bombMini130 = BombMini130.Show(_world, _screen, Hud54.TopBottom(_screen, _safe.y) + 4, _board, b1); _bombMiniNew130 = true; }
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
            if (_bombMiniNew130 || step.mini > 0 && newMini) _stepGate130 = SceneGate130;   // one whole loop of the scene
            if (step.sahne == "kilit") { _stepGate130 = LockGate130; _lockShakeAt130 = now + .35f; }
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
            if (_retryAt130 >= 0 && now >= _retryAt130)
            {
                _retryAt130 = -1;
                var at = _board != null ? _board.Origin + _board.Size / 2 : _screen / 2;
                LessonNote130.Retry(_world, at, _screen, 1.2f);
            }
            if (_rewindAt130 >= 0 && now >= _rewindAt130) { _rewindAt130 = -1; RewindNow130(); return; }
            if (_session.IsOver) return;
            if (StepShown130)
            {
                var step = _tutorialSteps[_tutorialAt];
                // the tap cue, once a tap goes on
                if (TapStep130(step) && step.sure <= 0 && _cue130 == null && TapOpen130 && _spotlight.ButtonRect.width > 0)
                    _cue130 = TapCue130.Show(_spotlight.transform, _spotlight.ButtonRect.center + new Vector2(0, 4), Lesson127.BoxOrder + 6);
                // the lock tries to slide and rattles, again and again
                if (step.sahne == "kilit" && _lockShakeAt130 >= 0 && now >= _lockShakeAt130)
                {
                    _lockShakeAt130 = now + LockGate130;
                    int k = K1_130;
                    if (k >= 0 && _session.Board.IsPresent(k) && _board != null) { _board.LockTry130(k, LockDir130()); PlaySfx105(Sfx105.Kind.KilitDokun, .6f); }
                }
                // the clock lesson's free part ends with the freeze
                if (step.tur == "serbest" && step.booster == "clock" && _tutorialUntil < 0 && now > _stepShownAt130 + .5f &&
                    _session.FreezeLeft <= 0 && !BoosterBusy21)
                    _tutorialUntil = now + .2f;
            }
            if (LessonLevel130 && _mark130 == null && !TutorialActive && !_diving && _board != null && !_introOpen) BeginPractice130();
            if (_taskAt130 >= 0 && now >= _taskAt130) { _taskAt130 = -1; ShowTask130(); }
        }

        /* PM_130 §2.1: the clock stands still while the lesson shows (the clock lesson: its freeze runs, and after it
           the clock runs too, as its line says). */
        bool LessonClockHeld130 => LessonLevel130 && TutorialActive && _session.FreezeLeft <= 0 && !ClockLessonRuns130(_tutorialSteps[_tutorialAt]);
        /* The clock lesson's clock runs in the player's own play and on "Time runs again."; the "when to use it" box
           holds it like every other line (tur 1: a slow reader lost ~2 s there and came to the practice with 20 s). */
        static bool ClockLessonRuns130(TutorialStep st) => st.booster == "clock" && (st.tur == "serbest" || st.metinAnahtari == "lesson_clock_again");

        // ---- presses ----

        /* A press anywhere on a level: the practice's box goes. */
        void PressLesson130() => DismissTask130();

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
            if (piece >= 0 && _session.NailAt(piece) > 0) { _board.Clang(piece); PlaySfx105(Sfx105.Kind.KilitDokun, 1f); }
            if (piece >= 0 && _drag.Press(piece, pt.x, pt.y, Time.unscaledTimeAsDouble, outside)) BeginGesture(pt);
        }

        /* A guided try of a locked piece: the lock's rattle and sound (the press itself records the jam). */
        void PressLocked130(int piece)
        {
            if (piece < 0 || _session.NailAt(piece) <= 0) return;
            _board.Clang(piece);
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
            }
            _practicePiece130 = piece;
            _practiceKey130 = taught && piece >= 0 ? key : null;
            if (_practiceKey130 != null) _taskAt130 = Time.unscaledTime + .9f;   // after "Great!"
            if (Host.Debug) Debug.Log($"[ders] uygulama bolum {_session.Level.Number} parca {piece} kutu {_practiceKey130 ?? "-"}");
        }

        void ShowTask130()
        {
            DismissTask130();
            if (_practiceKey130 == null || _board == null || _session.IsOver || _practicePiece130 < 0 || !_session.Board.IsPresent(_practicePiece130)) return;
            string text = Texts.TutorialCopy(_practiceKey130);
            if (text.Contains("{0}")) text = string.Format(text, _session.FuseAt(_practicePiece130));
            var rect = PieceRect130(_practicePiece130);
            float top = Hud54.TopBottom(_screen, _safe.y) + 6, bottom = _screen.y - _safe.w - 6;
            if (_bar != null) bottom = Mathf.Min(bottom, Hud54.ButtonsTop(_screen, _safe.w) - 6);
            var l = _session.Level;
            var boardRect = new Rect(_board.Origin - Vector2.one * 6, new Vector2(l.Width, l.Height) * _board.Cell + Vector2.one * 12);
            _task130 = LessonNote130.Task(_world, _screen, text, rect, top, bottom, boardRect);
            _board.GlowFreed(new[] { _practicePiece130 });
        }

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
            if (e.Outcome == Outcome.Bomb) { Flash(Draw.Hex("#e8674c"), .45f); Haptics.Play(Haptics.Kind.Heavy); }
            else Haptics.Play(Haptics.Kind.Error);
            _retryAt130 = Time.unscaledTime + 1f;
            _rewindAt130 = Time.unscaledTime + 2.2f;
            Debug.Log($"[ders] geri sarma {e.Outcome} bolum {_session.Level.Number}");
            return true;
        }

        void RewindNow130()
        {
            if (_mark130 == null || _session == null) return;
            _session.Rewind(_mark130);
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
                int q = LessonPick.WandQuadrant(_session, out _);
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
                _spotlight?.Restart(); return true;
            }
            if (b == Booster.Scissors && _boosterTarget >= 0)
            {
                var j = _board.JointAt(point);
                if (j.HasValue && j.Value.x == _boosterJoint.x && j.Value.y == _boosterJoint.y && j.Value.vertical == _boosterJoint.vertical) return false;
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
            if (TutorialActive && _trainingUse == Booster.Wand && _region21 == _wandZone130) WandSpot130(true);
        }

        /* The effect starts: the lesson's spotlight goes (the effect plays in the open) and what was free is kept for
           the "what happened" step. */
        void EffectStarts130(Booster b)
        {
            BoardView.MeltLinger130 = LessonLevel130 && TutorialActive && (b == Booster.Scissors || b == Booster.Wand) ? 4f : 0f;
            _freeBefore130 = new HashSet<int>(TravelRule.FreePieces(_session.Board));
            if (_trainingUse == b && _spotlight != null) { Destroy(_spotlight.gameObject); _spotlight = null; }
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
                case "bomba_hepsi": foreach (var kv in _session.Bombs) Lit(kv.Key); break;
                case "kesilen": foreach (int p in CutPieces130()) Lit(p); foreach (int p in Freed130()) { Lit(p); Way(p); } break;
                case "acilan":
                    var freed = booster == Booster.Wand && _session.WandFreed.Count > 0 ? new List<int>(_session.WandFreed) : Freed130();
                    foreach (int p in freed) { Lit(p); Way(p); }
                    break;
                case "saat": plan.Holes.Add(Hud54.TimeRect(_screen, _safe.y)); break;
                case "slot": if (_bar != null) plan.Holes.Add(_bar.RectOf(booster)); break;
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
        }
    }
}
