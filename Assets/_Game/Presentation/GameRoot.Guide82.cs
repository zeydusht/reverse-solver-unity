using System.Collections.Generic;
using ReverseSolver.Core;
using UnityEngine;

namespace ReverseSolver.Presentation
{
    /* PM_82 §3: the guided level 1 of sl100 (p20's 3x3, S41): the gloved hand (big, looping, a short gold trail the
       way it moves), Jigo talking in the cream chat box (the text types out; a tap completes it), no darkening, the
       next piece glowing gold, no clock and no loss.
         1  "Hi, I'm Jigo! …"                       a tap goes on
         2  slide the lower left piece down          (piece 6, down)
         3  try pushing the lower right one right    (piece 8, right: it runs into its neighbour on purpose)
         4  "Oops! It bumped into its neighbour …"   a short red glow where they touch
         5  push it down, where nothing blocks it    (piece 8, down)
         6  "Awesome! Now save the rest yourself!"   the hand goes; free play (PM_84: at once a piece glows with the
                                                     arrow, "You can move this one!"; then the 5 s idle hint)
         7  the last piece out (its flight over): "You saved all the Jiggles!", then the win screen
       A wrong piece shakes and Jigo says "Try this one first!"; 4 s without a move brings the hand back. The same
       step machine as the p21 guided opening (GameRoot.P21: PressP21Tutorial, RejectP21Direction, FinishP21Jam). */
    public sealed partial class GameRoot
    {
        bool _guideIntro82, _guideFree82, _guideLast82;
        float _guideIntroAt130 = -1;   // PM_130 §2.7: the intro's box up since (a tap goes on 0.6 s later, then the cue)
        TapCue130 _guideCue130;
        float _guideIdleAt82, _guideHintAt82;
        Component _guideHand82;      // PM_85: p20's glove with TASK41's move (e, the default); PM_83: a, d; none for b and c
        GuideSpot83 _guideSpot83;    // PM_83: the dark with the lit way (steps 2–5)
        float GuideChatTop83 => Hud54.TopBottom(_screen, _safe.y);

        bool Guide82Level => _slSet && !_gen1Set && _index == 0 && !LessonsOff132;
        bool Guide82 => Guide82Level && !_guideFree82;

        (int Step, int Piece, Dir? Direction, bool Blocked) Guide82Slide => _p21Action switch
        {
            0 => (2, 6, Dir.D, false),
            1 => (3, 8, Dir.R, true),
            _ => (5, 8, Dir.D, false),
        };

        // PM_131 §4.1: the texts (no place words: the glove, the strip and the light show which piece)
        string Guide82Text => GuideLine131(_guideIntro82, _guideStuck131, _p21Action);
        public static string GuideLine131(bool intro, bool stuck, int action) => intro
            ? Lang.T("Hi, I'm Jigo! The Count trapped\nmy friends in this painting.", "Selam, ben Jigo! Kont arkadaşlarımı\nbu tabloya hapsetti.")
            : stuck ? Lang.T("Stuck! The **TAB** hits its neighbour.", "Takıldı! **ÇIKINTI** komşuya çarpıyor.")
            : action switch
            {
                0 => Lang.T("Slide this piece down\nto save a Jiggle!", "Bu parçayı aşağı kaydır,\nbir Jiggle'ı kurtar!"),
                1 => Lang.T("Try sliding this one right.", "Bunu sağa kaydırmayı dene."),
                _ => Lang.T("Now slide it **down**: no tab gets caught.", "Şimdi **aşağı** kaydır, çıkıntı takılmaz."),
            };

        void ResetGuide82()
        {
            _guideIntro82 = Guide82Level; _guideFree82 = _guideLast82 = false;
            _guideIntroAt130 = -1;
            _guideStuck131 = false; _guideStuckAt131 = _guideFreeAt131 = -1;
            _guideIdleAt82 = Time.unscaledTime; _guideHintAt82 = -1; _guideLastAt82 = -1;
            ResetHint84();
            GuideSpot83.ReadFlag(Host.Current.Query("el"));
            if (!Guide82Level) return;
            _session.PreventTimeout = true; _session.ClockOnFirstMove = false;   // no clock, no loss
            _session.TutorialMove = true;
        }

        /* The view for the current step (GameRoot.BuildP21Tutorial calls this on level 1 of sl100). PM_131 §4.1: the
           lessons' own language from the first tap: the dark (78 %) at once, Jigo in the lesson box, the lit piece,
           its strip and the glove; the stuck step with the red contact and its little scene. */
        void BuildGuide82()
        {
            RemoveGuideHand82();
            RemoveSpot83();
            RemoveGuideLesson131();
            if (_board == null || _session.IsOver && !_guideLast82) return;
            if (_guideIntro82)
            {
                ShowGuideLesson131();
                if (_guideIntroAt130 < 0) _guideIntroAt130 = Time.unscaledTime;
                return;
            }
            if (_guideFree82 && !_guideLast82 && SoftScope133) return;   // PM_133 §2: the soft cue speaks (ShowSoft133)
            if (_guideFree82)
            {
                _p21View = P21TutorialView.Story(_world, _screen, _safe.w, _board, -1,
                    _guideLast82 ? Lang.T("You saved all the Jiggles!", "Bütün Jiggle'lar kurtuldu!") : Lang.T("Awesome! Now save the rest yourself!", "Süpersin! Kalan Jiggle'ları sen kurtar!"), true, GuideChatTop83);
                return;
            }
            ShowGuideLesson131();
            _hud?.PauseTutorialTime();
        }

        // ---- PM_131 §4.1 ----
        TutorialSpotlight _guideLesson131;
        StuckMini131 _stuckMini131;
        /* PM_133_EK §2: what level 1's stuck card must leave clear (the tester's check). */
        public List<Rect> StuckKeep133 { get; private set; }
        public Rect StuckFrame133 => _stuckMini131 != null ? _stuckMini131.Frame : default;
        bool _guideStuck131;
        float _guideStuckAt131 = -1, _guideFreeAt131 = -1;

        /* The step in the lessons' language (TutorialSpotlight.Lesson): Jigo's box, the dark, what it lights. */
        void ShowGuideLesson131()
        {
            RemoveGuideLesson131();
            var plan = new TutorialSpotlight.Plan { Text = Guide82Text, Jigo = true };
            plan.Avoid = Important127();
            if (_guideIntro82) plan.Button = true;
            else if (_guideStuck131)
            {
                // the jammed piece and the neighbour it hit lit; the red at the contact (Contact131); the scene in band 1
                var slide = Guide82Slide;
                plan.Button = true;
                plan.Lit.Add(slide.Piece);
                var limit = TravelRule.Limit(_session.Board, slide.Piece, Dir.R);
                if (limit.Blocker >= 0) plan.Lit.Add(limit.Blocker);
                var b = Bands131();
                // PM_133_EK §2 (Codex: the card covered the lit piece; a push on it was the card's tap): the scene keeps off
                // the two lit pieces and the way the piece leaves next (down)
                var keep = new List<Rect>();
                keep.AddRange(LitRects131(slide.Piece));
                if (limit.Blocker >= 0) keep.AddRange(LitRects131(limit.Blocker));
                foreach (var lane in _board.StripLanes127(slide.Piece, Dir.D)) keep.Add(Path131(lane.Key, lane.Value));
                StuckKeep133 = keep;
                bool placed = Layout131.PlaceScene(b, StuckMini131.Size(_screen), ChainMini127.MinHeight, keep, out var frame, out _);
                if (Layout131.Hits(frame, keep))
                {   // no clean place on the board: band 1 or 3 (off the board)
                    var off = new Bands131 { Band1 = b.Band1, Band3 = b.Band3, HudBottom = b.HudBottom, BarTop = b.BarTop, Screen = b.Screen, Safe = b.Safe };
                    if (Layout131.PlaceScene(off, StuckMini131.Size(_screen), ChainMini127.MinHeight, keep, out var f2, out _) && !Layout131.Hits(f2, keep)) frame = f2;
                }
                if (placed)
                {
                    _stuckMini131 = StuckMini131.Show(_world, frame, _board, slide.Piece, Dir.R, Dir.D);
                    plan.Scene = frame;
                }
            }
            else
            {
                var slide = Guide82Slide;
                if (slide.Direction.HasValue && _session.Board.IsPresent(slide.Piece))
                {
                    var move = new Move(slide.Piece, slide.Direction.Value);
                    plan.Lit.Add(move.Piece);
                    plan.Strips = _board.StripLanes127(move.Piece, move.Dir);
                    plan.HandOn = true; plan.HandDir = move.Dir; plan.HandPiece = move.Piece;
                    plan.HandCell = CellCenter127(_session.Level.Pieces[move.Piece][0]);
                }
            }
            Protect131(plan);
            if (_stuckMini131 != null) plan.Scene = _stuckMini131.Frame;
            // PM_132 tur 2 (664: the box met the scene by 1 px): the box keeps 3 px off it
            if (plan.Scene.width > 0) plan.Avoid.Add(new Rect(plan.Scene.x - 3, plan.Scene.y - 3, plan.Scene.width + 6, plan.Scene.height + 6));
            _guideLesson131 = TutorialSpotlight.Lesson(_world, _screen, _board, plan);
            _guideHandShown131 = plan.HandOn;
            if (!_guideStuck131) Text133(_guideIntro82 ? "intro" : "guide" + _p21Action);   // PM_133 §1
        }

        void RemoveGuideLesson131()
        {
            if (_guideLesson131 != null) Destroy(_guideLesson131.gameObject);
            _guideLesson131 = null;
            if (_stuckMini131 != null) Destroy(_stuckMini131.gameObject);
            _stuckMini131 = null;
            if (_guideCue130 != null) Destroy(_guideCue130.gameObject);
            _guideCue130 = null;
        }

        bool _guideHandShown131;
        public TutorialSpotlight GuideLesson131 => _guideLesson131;
        public bool GuideStuck131 => _guideStuck131;
        public Rect StuckMiniRect131 => _stuckMini131 != null ? _stuckMini131.Frame : Rect.zero;

        void ShowGuideHand82(float delay = 0)
        {
            RemoveGuideHand82();
            if (!Guide82 || _guideIntro82 || _board == null) return;
            var slide = Guide82Slide;
            if (!slide.Direction.HasValue || !_session.Board.IsPresent(slide.Piece)) return;
            var move = new Move(slide.Piece, slide.Direction.Value);
            switch (GuideSpot83.Variant)
            {
                case "e":   // PM_131: the lesson's own glove (TutorialSpotlight), back on
                    if (_guideLesson131 != null) { _guideLesson131.ShowHand(true); _guideLesson131.Hand?.Restart(); }
                    break;
                case "a":   // TASK41's white glove
                    _guideHand82 = Task41Hand.Show(_world, _board, _screen, move, 3345);
                    break;
                case "d":   // p20's gloved hand (PM_82)
                    var visible = new Rect(-_board.Origin, _screen);
                    var hand = TutorialHand.Show(_board, _board.PieceViewOf(slide.Piece), move, 3320, visible);
                    hand.transform.localScale = Vector3.one;
                    _guideHand82 = hand;
                    break;
            }
        }

        void RemoveGuideHand82()
        {
            _guideLesson131?.ShowHand(false);
            if (_guideHand82 is TutorialHand t) t.Remove();
            else if (_guideHand82 != null) Destroy(_guideHand82.gameObject);
            _guideHand82 = null;
        }

        /* The dark goes with the step (a new one comes with the next step); in free play it lifts. */
        void RemoveSpot83()
        {
            if (_guideSpot83 != null) _guideSpot83.FadeOut();
            _guideSpot83 = null;
        }

        /* PM_83 test: the guide's dark is on (steps 2–5) / which hand shows. */
        public bool GuideDark83 => _guideLesson131 != null && _guideLesson131.VeilObject != null || _guideSpot83 != null && _guideSpot83.Darkened;
        public string GuideHand83 => _guideLesson131 != null && _guideLesson131.Hand != null && _guideLesson131.Hand.gameObject.activeSelf ? "e"
            : _guideHand82 == null ? "none" : _guideHand82 is TutorialHand ? "d" : _guideHand82 is Hand127 ? "e" : "a";

        /* A press on level 1: the intro goes on with a tap; while a step waits, the hand rests and comes back after 4 s. */
        bool PressGuide82(Vector2 pt)
        {
            if (!Guide82Level) return false;
            _guideIdleAt82 = Time.unscaledTime;
            // PM_140 §1b.3: a press on a piece closes the line at once; the step then takes it (its piece moves)
            bool onPiece = _board != null && _board.GrabAt(pt, out _) >= 0;
            if (_guideIntro82)
            {
                if (!GuideTapOpen130 && !onPiece) return true;   // PM_130 §2.7: read first
                Haptics.Button(); UiSounds.Request(UiSounds.Kind.Tick);
                _guideIntro82 = false;
                _p21View?.Remove();
                BuildGuide82();
                return !onPiece;
            }
            if (_guideFreeAt131 >= 0) return true;   // "Great!" in the box, then free play
            // PM_133 §1: the red plays, the line comes; a push again on the piece meanwhile is a push (tur 1: swallowed,
            // KRİTİK), any other touch waits for the line
            if (_guideStuckDue133)
            {
                bool mine = _board.GrabAt(pt, out _) == Guide82Slide.Piece;
                if (mine) _guideRepushing133 = true;   // its jam: a bounce, no red (GuideRepush133)
                return !mine;
            }
            if (_guideStuck131)
            {
                // PM_131 §4.1: the stuck step goes on with a tap once its scene has played once
                // PM_133 tur 2: a touch before that is kept, not lost (KRİTİK): the step goes on when the scene has played
                if (Time.unscaledTime < _guideStuckAt131 + Gate140 && !onPiece)   // PM_140 §1b.3 (was the scene's loop)
                {
                    if (!_guideStuckTap133) { _guideStuckTap133 = true; if (_qa130) Debug.Log("[qa-ev] tapq"); }
                    return true;
                }
                GoOnStuck133();
                if (!onPiece) return true;
                TickP21Tutorial();               // the next step now, so this press is its drag
                return _p21AdvanceAt >= 0;
            }
            RemoveGuideHand82();
            if (!Guide82) return false;
            int target = _board.GrabAt(pt, out _);
            if (target >= 0 && target != Guide82Slide.Piece)
            {
                _guideLesson131?.Say131(Lang.T("Try this one first!", "Önce bunu dene!"));
                _guideHintAt82 = Time.unscaledTime + 1.4f;   // the step's own line comes back
            }
            return false;   // the step machine handles the drag (PressP21Tutorial)
        }

        bool GuideTapOpen130 => _guideIntroAt130 >= 0 && Time.unscaledTime >= _guideIntroAt130 + TapGate130;
        public float GuideGateLeft130 => _guideIntro82 && _guideIntroAt130 >= 0 ? Mathf.Max(0, _guideIntroAt130 + TapGate130 - Time.unscaledTime)
            : _guideStuck131 ? Mathf.Max(0, _guideStuckAt131 + Gate140 - Time.unscaledTime) : 0;

        void TickGuide82()
        {
            TickGuideLast82();
            if (!Guide82Level || _session == null || _session.IsOver || _board == null) return;
            // PM_130 §2.7, PM_131 §4.1: once a tap goes on (the intro, the stuck step), the beating finger under the box
            bool tapStep = _guideIntro82 && GuideTapOpen130 || _guideStuck131 && Time.unscaledTime >= _guideStuckAt131 + Gate140;
            if (tapStep && _guideCue130 == null && _guideLesson131 != null && _guideLesson131.ButtonRect.width > 0)
            {
                _guideCue130 = TapCue130.Show(_guideLesson131.transform, _guideLesson131.ButtonRect.center + new Vector2(0, -12), Lesson127.BoxOrder + 6);
                if (_guideLesson131.Line138) _guideCue130.Solid140();   // PM_140 §2.4: 70 % in the slim line
            }
            if (_guideHintAt82 >= 0 && Time.unscaledTime >= _guideHintAt82 && Guide82 && !_guideIntro82)
            {
                _guideHintAt82 = -1;
                _guideLesson131?.Say131(Guide82Text);
            }
            // "Great!" over: free play
            if (_guideFreeAt131 >= 0 && Time.unscaledTime >= _guideFreeAt131 && Tempo133Ready)
            {
                _guideFreeAt131 = -1;
                _guideFree82 = true;
                _hint84At = Time.unscaledTime + 1.6f;   // PM_84: the first free move shows a piece at once
                RemoveGuideHand82();
                BuildGuide82();
                SoftFirst133();   // PM_133 §2: at once, "Save the rest yourself. For example, slide this."
                return;
            }
            bool dragging = _drag != null && _drag.Active;
            if (dragging) _guideIdleAt82 = Time.unscaledTime;
            // PM_131 §2: the glove is always there, off only while a finger holds a piece
            if (_guideLesson131 != null && _guideHandShown131 && Guide82 && !_guideIntro82 && !_guideStuck131 && !_guideStuckDue133 && _p21AdvanceAt < 0)
            {
                bool on = !dragging;
                if (_guideLesson131.Hand != null && _guideLesson131.Hand.gameObject.activeSelf != on) { _guideLesson131.ShowHand(on); if (on) _guideLesson131.Hand.Restart(); }
            }
        }

        /* PM_84 §1: the hint (levels 1..ipucu_son_bolum of sl100; none after, hard and very hard included): 5 s
           without a move, the next piece that leaves (HintPicker) glows and beats, the arrow runs out of it; a touch
           takes it away, the next 5 s bring it back. The first time on a level Jigo says "You can move this one!"
           in the box (on level 1 in free play: at once, on its first free move). */
        HintCue84 _hint84;
        float _hint84At = -1, _hint84LineUntil = -1;
        bool _hint84Said;
        P21TutorialView _hint84Line;
        public int Hint84Piece => _hint84 != null ? _hint84.Piece : -1;
        static string HintLine84 => Lang.T("You can move this one!", "Bu parçayı oynatabilirsin!");

        bool HintLevel84 => _slSet && !_gen1Set && (_index < Live.Config.HintLastLevel || SoftScope133) && (!Guide82Level || _guideFree82 && !_guideLast82);

        void ResetHint84()
        {
            ClearHint84();
            _hint84At = -1; _hint84Said = false;
            RemoveHintLine84();
        }

        void TickHint84()
        {
            if (_hint84LineUntil >= 0 && Time.unscaledTime >= _hint84LineUntil) RemoveHintLine84();
            // PM_126 §5: no idle hint while a lesson step shows its own hand (its arrow lay over the lesson)
            if (!HintLevel84 || _session == null || _session.IsOver || _board == null || _diving || TutorialActive) { ClearHint84(); _guideIdleAt82 = Time.unscaledTime; return; }
            bool dragging = _drag != null && _drag.Active;
            if (dragging) { _guideIdleAt82 = Time.unscaledTime; ClearHint84(); return; }
            if (_hint84 != null && !_session.Board.IsPresent(_hint84.Piece)) ClearHint84();
            bool due = _hint84At >= 0 ? Time.unscaledTime >= _hint84At : Time.unscaledTime - _guideIdleAt82 > 5;
            if (_hint84 != null || !due || BoosterBusy21) return;
            if (SoftScope133 && (!Tempo133Ready || _selected21.HasValue || _task130 != null)) return;   // PM_133 §1: after the result and 1.0 s; not over a task box or a chosen booster
            // PM_138 (25, the blind viewer: the wand's "when" line and "For example, slide this." up together): not while
            // a task box is still coming either; the support comes after the line has gone
            if (SoftScope133 && _taskAt130 >= 0) return;
            _hint84At = -1;
            var move = HintPicker.Next(_session);
            if (!move.HasValue) { _guideIdleAt82 = Time.unscaledTime; return; }
            _hint84 = HintCue84.Show(_world, _board, _screen, move.Value, 3330);
            _hintDir135 = move.Value.Dir.ToString();   // PM_135: hint_on's direction
            if (SoftScope133) { ShowSoft133(move.Value); return; }   // PM_133 §2: the glove and the box, every time
            if (_hint84Said) return;
            _hint84Said = true;
            if (Guide82Level && _p21View != null) { _p21View.StoryText(HintLine84); return; }
            RemoveHintLine84();
            _hint84Line = P21TutorialView.Story(_world, _screen, _safe.w, _board, -1, HintLine84, true, GuideChatTop83);
            _hint84LineUntil = Time.unscaledTime + 2.6f;
        }

        void ClearHint84()
        {
            if (_hint84 != null) _hint84.Remove();
            _hint84 = null;
            RemoveSoft133();
        }

        void RemoveHintLine84()
        {
            _hint84Line?.Remove(); _hint84Line = null; _hint84LineUntil = -1;
        }

        /* A touch on the board: the hint goes at once; the idle clock starts again. */
        void PressHint84()
        {
            if (_hint84 == null && _hint84Line == null) return;
            _guideIdleAt82 = Time.unscaledTime;
            ClearHint84();
            RemoveHintLine84();
        }

        /* A move happened (a piece left or jammed): the idle clock restarts; level 1 in free play: after the second
           to last piece the box goes, and once the last piece is out (its flight over) "You saved all the Jiggles!"
           comes, then the win screen (PM_84 §2). */
        void MovedGuide82(GameEvent e)
        {
            _guideIdleAt82 = Time.unscaledTime;
            ClearHint84();
            if (!Guide82Level || !_guideFree82 || e.Kind != EventKind.PieceRemoved) return;
            if (_session.Board.PresentCount == 0 && !_guideLast82)
            {
                _guideLast82 = true;
                _guideLastAt82 = -1;   // shown when the piece's flight ends (TickGuideLast82)
                _p21View?.Remove(); _p21View = null;
            }
            else if (_session.Board.PresentCount > 0 && _p21View != null) { _p21View.Remove(); _p21View = null; }
        }

        float _guideLastAt82 = -1;
        const float GuideLastHold82 = 1.5f;

        /* The win screen waits for the last line (GameRoot's end tick asks this). */
        bool GuideLastHolds82 => Guide82Level && _guideLast82 && (_guideLastAt82 < 0 || Time.unscaledTime - _guideLastAt82 < GuideLastHold82);

        void TickGuideLast82()
        {
            if (!Guide82Level || !_guideLast82 || _guideLastAt82 >= 0 || _board == null) return;
            if (Time.unscaledTime < _board.FlyingUntil || _pendingExits.Count > 0) return;
            _guideLastAt82 = Time.unscaledTime;
            BuildGuide82();   // the box again, with the last line
        }

        /* Step 4: a short red glow where the pushed piece meets the one it ran into. */
        void JamGlow82(int piece, Dir dir)
        {
            if (_board == null) return;
            var c = _session.Level.Pieces[piece][0];
            var at = _board.Origin + new Vector2(c.X + .5f + dir.Dx() * .5f, c.Y + .5f + dir.Dy() * .5f) * _board.Cell;
            // the neighbour it hit: across the tab above (S41's piece 8 is held by piece 5's tab)
            if (dir == Dir.R || dir == Dir.L) at = _board.Origin + new Vector2(c.X + .5f, c.Y) * _board.Cell;
            var glow = ShapeView.Create(_world, "jam glow", Vector2.one * _board.Cell * .55f, 24, 3340).Radius(_board.Cell * .27f)
                .Fill(Draw.Rgba(255, 70, 60, .55f)).Glow(Draw.Rgba(255, 60, 50, 1f), 18);
            glow.transform.localPosition = Draw.W(at);
            Tweens.Run(glow.transform, .9f, t => { if (glow != null) glow.Alpha(.9f * (1 - t) * (1 - t)); });
            Destroy(glow.gameObject, 1f);
        }
    }
}
