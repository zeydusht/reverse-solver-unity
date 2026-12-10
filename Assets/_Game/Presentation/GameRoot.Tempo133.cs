using ReverseSolver.Core;
using UnityEngine;

namespace ReverseSolver.Presentation
{
    /* PM_133 §1, "show first, then tell": in the lessons and on level 1 no new line comes while the result of the
       player's move still plays (the stuck red, a lock opening, a cut, a break, a blast, a piece leaving) and for
       1.0 s after it. A result marks itself here (Result133) with how long it plays; a booster's effect and a piece
       on its way out count while they last. A lesson step's line waits (HoldLesson127 reads _lessonReadyAt127);
       level 1's next step and its free play wait (Tempo133Ready). A jam the step asked for hides the box; the
       stuck line comes 1.0 s after the red (2 blinks, 1.2 s). With &qa=1 every result and line goes to the console
       ("[qa-ev] res+ kind", "[qa-ev] res- s", "[qa-ev] txt key gap=s") for the tester's timeline. */
    public sealed partial class GameRoot
    {
        public const float RedSeconds133 = 1.2f;
        /* PM_140 §1b.1: the next line comes as the move's animation ends (no 1.0 s with no words, PM_133's rule is gone). */
        public const float Quiet133 = 0f;
        public const int RedBlinks133 = 2;
        float _resEnd133 = -1, _busySince133 = -1, _lastResEnd133 = -1, _lastText133 = -1, _tempoReadyAt133 = -1;
        string _resKind133 = "";
        bool _boxSeen133;
        /* A jam the step asked for: the stuck line is due (lessons: _spotlight, level 1: the guide's step). */
        bool _stuckDue133, _guideStuckDue133, _guideStuckTap133, _guideRepushing133;
        float _jamAt133 = -1, _blastAt133 = -1;
        bool _lineAtStart133;
        public const float QuietPad133 = .1f;

        /* For the editor's checks and the tester: when the next line may come. */
        public bool Tempo133Ready => !Busy133 && Time.unscaledTime >= _tempoReadyAt133;
        public float TempoReadyAt133 => _tempoReadyAt133;

        bool Busy133 => Time.unscaledTime < _resEnd133 || BoosterBusy21 || _pendingExits.Count > 0 || _contactDue131 >= 0 ||
            _board != null && Time.unscaledTime < _board.FlyingUntil;

        bool Tempo133On => _slSet && !LessonsOff132 && (TutorialActive || Guide82Level || LessonLevel130);

        void ResetTempo133()
        {
            _resEnd133 = _busySince133 = _lastResEnd133 = _lastText133 = _tempoReadyAt133 = -1;
            _resKind133 = ""; _boxSeen133 = false;
            _stuckDue133 = _guideStuckDue133 = _guideStuckTap133 = _guideRepushing133 = false; _jamAt133 = -1;
            _exitBefore133 = null; _blastAt133 = -1;
            _praiseDue137 = null; _praiseAt137 = -1; _guidePraiseDue137 = null;   // PM_137 §3
        }

        /* A result starts and plays this long. */
        void Result133(string kind, float seconds)
        {
            float now = Time.unscaledTime;
            if (!Busy133) { _busySince133 = now; _boxSeen133 = false; _lineAtStart133 = LineShown133(); if (_qa130) Debug.Log("[qa-ev] res+ " + kind); }
            _resKind133 = kind;
            _resEnd133 = Mathf.Max(_resEnd133, now + seconds);
            _tempoReadyAt133 = Mathf.Max(_tempoReadyAt133, _resEnd133 + Quiet133);
        }

        /* A new line shows (a step's, the stuck line, a refusal, the free play's cue): the tester's gap. */
        void Text133(string key)
        {
            if (!_qa130) return;
            float now = Time.unscaledTime;
            string gap = Busy133 ? "-1" : _lastResEnd133 > _lastText133 ? (now - _lastResEnd133).ToString("0.00", System.Globalization.CultureInfo.InvariantCulture) : "n";
            _lastText133 = now;
            Debug.Log($"[qa-ev] txt {key} gap={gap}");
            LineShown140(key);   // PM_140 §1a
        }

        /* Called every frame while playing (before the steps): the gate, the stuck line, the tester's marks. */
        void TickTempo133()
        {
            float now = Time.unscaledTime;
            bool busy = Busy133;
            if (busy)
            {
                if (_busySince133 < 0 || _lastResEnd133 >= _busySince133) { _busySince133 = now; _boxSeen133 = false; _lineAtStart133 = LineShown133(); if (_qa130 && _resKind133 == "") Debug.Log("[qa-ev] res+ fx"); }
                // (tur 1: the gate from the last busy frame measured 0.96-0.99 s from the first quiet one: a frame's pad)
                _tempoReadyAt133 = Mathf.Max(_tempoReadyAt133, now + Quiet133 + QuietPad133);
                if (Tempo133On) _lessonReadyAt127 = Mathf.Max(_lessonReadyAt127, now + Quiet133 + QuietPad133);
                // the tester: a line (not "Great!") that comes up during a result (tur 1: the step's own box, up before
                // the result began and going with it, is no new text)
                bool line = LineShown133();
                if (!line) _lineAtStart133 = false;
                else if (_qa130 && !_boxSeen133 && !_lineAtStart133) { _boxSeen133 = true; Debug.Log("[qa-ev] boxres " + _resKind133); }
            }
            else if (_busySince133 >= 0 && _lastResEnd133 < _busySince133)
            {
                _lastResEnd133 = now;
                if (_qa130) Debug.Log($"[qa-ev] res- {_resKind133} {(now - _busySince133).ToString("0.00", System.Globalization.CultureInfo.InvariantCulture)}");
                _resKind133 = "";
            }
            // PM_133 §4: the bang with the shards: the sound, the red screen flash, the heavy tap
            if (_blastAt133 >= 0 && now >= _blastAt133)
            {
                _blastAt133 = -1;
                if (PlaySfx105(Sfx105.Kind.Patlama, 1f)) { PlaySoundLater("loss", PatlamaLead105); Mix107.Bang(); }
                else PlaySound("loss");
                Flash(Draw.Hex("#e8674c"), .45f); Haptics.Play(Haptics.Kind.Heavy);
            }
            // the stuck line: the red over, then 1.0 s
            if (_stuckDue133 && !busy && now >= _jamAt133 + StuckAfter140 && now >= _tempoReadyAt133)
            {
                _stuckDue133 = false;
                if (TutorialActive && _tutorialSteps[_tutorialAt].tur == "hata" && _spotlight != null)
                {
                    var step = _tutorialSteps[_tutorialAt];
                    _jamAt130 = now;   // a tap goes on TapGate130 after the line
                    // PM_138 §2.5: no stuck line; the next step's box says it ("This area is jammed! Tap the WAND!")
                    if (step.birlestir) _tutorialUntil = now;
                    else
                    {
                        _spotlight.Stuck();
                        _tutorialUntil = now + (step.bekle > 0 ? step.bekle : 1.2f);
                        Text133("stuck");
                    }
                }
                else if (TutorialActive && _tutorialSteps[_tutorialAt].tur == "booster_ret" && _spotlight != null)
                {
                    _spotlight.Stuck();
                    _tutorialUntil = now + RefuseShow133;
                    _jamAt130 = now;   // PM_140 §1b.3: a tap goes on 0.3 s after the line
                    Text133("refuse");
                }
            }
            if (_guideStuckDue133 && !busy && now >= _jamAt133 + StuckAfter140 && now >= _tempoReadyAt133)
            {
                _guideStuckDue133 = _guideRepushing133 = false;
                if (Guide82 && !_session.IsOver)
                {
                    _guideStuck131 = true; _guideStuckAt131 = now; _guideStuckTap133 = false;
                    BuildGuide82();
                    Text133("stuck");
                }
            }
            if (_guideStuck131 && _guideStuckTap133 && now >= _guideStuckAt131 + Gate140) GoOnStuck133();   // PM_140 §1b.3
        }

        /* Level 1's stuck card goes on (a tap once its scene has played, or a tap kept from before). */
        void GoOnStuck133()
        {
            Haptics.Button(); UiSounds.Request(UiSounds.Kind.Tick);
            if (_qa130 && !_guideStuckTap133) Debug.Log("[qa-ev] tapgo");
            _guideStuck131 = false; _guideStuckTap133 = false;
            _p21AdvanceAt = Time.unscaledTime;   // TickP21Tutorial: the next step (down)
        }

        /* PM_133 tur 2: a push again on level 1's stuck piece while its line waits (the red played once): a bounce, no
           red; else a player who pushes every 2 s never gets the line (73 pushes, KRİTİK). */
        bool GuideRepush133 => _guideStuckDue133 && _guideRepushing133;

        /* A line that is not praise shows now (the lesson's box, level 1's box, a task box, the free play's cue). */
        bool LineShown133()
        {
            if (_spotlight != null && !_lessonWaiting127 && _spotlight.LineShown133) return true;
            if (_guideLesson131 != null && _guideLesson131.LineShown133) return true;
            if (_soft133 != null && _soft133.LineShown133) return true;
            return _task130 != null;
        }

        /* A jam the lesson's "try it" step asked for: the box goes; the line comes after the red (TickTempo133). */
        void JamStep133()
        {
            _spotlight?.HideBox133();
            _stuckDue133 = true;
            _jamAt133 = Time.unscaledTime;
            _jamAt130 = 1e9f;              // no tap goes on before the line
            _tutorialUntil = 1e9f;         // done (no drag), the step goes on after the line
            Result133("jam", JamSeconds140);
        }

        /* Level 1's stuck step: the same (its box goes, the hand rests). */
        void GuideJam133()
        {
            if (GuideRepush133) { _jamAt133 = Time.unscaledTime; Result133("jam", .3f); return; }
            _guideLesson131?.HideBox133();
            RemoveGuideHand82();
            _guideStuckDue133 = true;
            _jamAt133 = Time.unscaledTime;
            Result133("jam", JamSeconds140);
        }

        /* PM_133 §3.4: who could leave before the booster; the step after it moves one it freed. */
        System.Collections.Generic.HashSet<int> _exitBefore133;
        void SnapExits133() { if (_exitBefore133 == null) _exitBefore133 = LessonPick.Leavers133(_session); }
        bool FreedMove133(out Move move)
        {
            var prefer = new System.Collections.Generic.List<int>(_session.WandFreed);
            if (_boosterTarget >= 0) prefer.Add(_boosterTarget);
            if (_boosterJoint.x >= 0)
            {
                var a = new Cell(_boosterJoint.x, _boosterJoint.y);
                var b = new Cell(_boosterJoint.x - (_boosterJoint.vertical ? 1 : 0), _boosterJoint.y - (_boosterJoint.vertical ? 0 : 1));
                if (_session.Level.OnBoard(a)) prefer.Add(_session.Board.PieceAt(a));
                if (_session.Level.OnBoard(b)) prefer.Add(_session.Board.PieceAt(b));
            }
            prefer.RemoveAll(p => p < 0);
            return LessonPick.FreedMove133(_session, _exitBefore133, prefer, out move);
        }

        /* PM_133 §3 (hammer 13): the lesson's "hit the bomb": the refusal plays (rattle, red ring), then 1.0 s, then
           the step's own box says "The hammer can't break bombs." (its stuck line) for 1.6 s. */
        void RefuseStep133()
        {
            _spotlight?.HideBox133();
            _stuckDue133 = true;
            _jamAt133 = Time.unscaledTime;
            _tutorialUntil = 1e9f;
            Result133("refuse", .35f);   // PM_140: the clang (.3 s), then the line (was .7 s)
        }
        public const float RefuseShow133 = 1.6f;

        /* PM_133 §3 (wand 25): a tap on an area the wand can't help: "This area isn't jammed." (nothing spent). */
        public int WandRefusals133 { get; private set; }
        bool WandNotJammed133(Vector2 point)
        {
            if (_boosterView21 == null || _selected21 != Booster.Wand) return false;
            for (int i = 0; i < 4; i++)
            {
                if (_regions21[i] || !_boosterView21.ZoneRect(i).Contains(point)) continue;
                WandRefusals133++;
                Haptics.Play(Haptics.Kind.Error);
                ShowHammerNote132(Lang.T("This area **isn't jammed**.", "Burası **sıkışık değil**."), _boosterView21.ZoneRect(i), 1.6f);
                Text133("wand_no");
                return true;
            }
            return false;
        }

        /* PM_133 §5.2: the chain's own short rattle (a touch, the pair's exit), ~80 % of the slide's level, at most
           every 0.25 s; the drag's rattle is the chain's bed (Rattle105), the knock's ZincirGer stays. */
        public const float ChainGap133 = .25f, ChainLevel133 = .8f;
        float _chainAt133 = -1;
        public static int ChainSounds133;
        void ChainSound133(string why)
        {
            if (_chainAt133 >= 0 && Time.unscaledTime - _chainAt133 < ChainGap133) return;
            if (!PlaySfx105(Sfx105.Kind.Zincir, ChainLevel133 * ExitLevel)) return;
            _chainAt133 = Time.unscaledTime;
            ChainSounds133++;
            if (_qa130) Debug.Log("[qa-ev] chain " + why);
        }

        /* The red contact's length and blinks: in a lesson's steps and level 1's guide 1.2 s, twice. */
        bool LongRed133 => Guide82Level && !_guideFree82 || TutorialActive;
    }

    /* PM_133 §2: the soft way into free play (levels 1-3, the lesson levels after their steps): the first support,
       "For example, slide **this**." (level 1 after its guide, a booster lesson after its steps), then after every
       5 s without a move "Look, **this** one can leave." The hint's piece glows and beats with its strip
       (HintCue84), the glove on it and the small box (no dark). Any touch takes it away (PressHint84). An obstacle
       lesson's practice gets no first support, only the 5 s hint. */
    public sealed partial class GameRoot
    {
        TutorialSpotlight _soft133;
        bool _softFirst133;
        public int SoftShown133 { get; private set; }    // the tester: how many cues showed on this level
        public TutorialSpotlight Soft133 => _soft133;

        /* The levels where the cue speaks (others keep PM_84's hint as it was). */
        bool SoftScope133 => _slSet && !_gen1Set && !LessonsOff132 && _index < 3;   // PM_140 §1b.5: no cue on the lesson levels after 3 (6's "Bak, bunu çıkarabilirsin.")

        static string SoftFirstLine133(bool level1) => level1
            ? Lang.T("Save the rest yourself.\nFor example, slide **this**.", "Kalanları sen kurtar.\nMesela **bunu** kaydır.")
            : Lang.T("For example, slide **this**.", "Mesela **bunu** kaydır.");
        static string SoftHintLine133 => Lang.T("Look, **this** one can leave.", "Bak, **bunu** çıkarabilirsin.");

        /* Free play begins now (level 1's guide over, a booster lesson's steps over): the first support at once. */
        void SoftFirst133()
        {
            if (!SoftScope133 || !Guide82Level) return;   // PM_140 §1b.5: the unasked first support on level 1 only
            _softFirst133 = true;
            _hint84At = Time.unscaledTime;
        }

        void ShowSoft133(Move move)
        {
            RemoveSoft133();
            if (_board == null || !_session.Board.IsPresent(move.Piece)) return;
            bool level1 = Guide82Level;
            string text = _softFirst133 ? SoftFirstLine133(level1) : SoftHintLine133;
            _softFirst133 = false;
            var plan = new TutorialSpotlight.Plan { Text = text, Jigo = true, NoVeil = true };
            plan.Avoid = Important127();
            plan.HandOn = true; plan.HandDir = move.Dir; plan.HandPiece = move.Piece;
            plan.HandCell = CellCenter127(_session.Level.Pieces[move.Piece][0]);
            Protect131(plan);
            // the piece and its way stay clear of the box (the strip itself is the hint's, HintCue84)
            foreach (var r in LitRects131(move.Piece)) plan.Protect.Add(new Layout131.Item("lit" + move.Piece, r));
            foreach (var lane in _board.StripLanes127(move.Piece, move.Dir)) plan.Protect.Add(new Layout131.Item("path" + move.Piece, Path131(lane.Key, lane.Value)));
            _soft133 = TutorialSpotlight.Lesson(_world, _screen, _board, plan);
            SoftShown133++;
            Text133(text == SoftHintLine133 ? "soft_hint" : "soft_first");
        }

        void RemoveSoft133()
        {
            if (_soft133 != null) Destroy(_soft133.gameObject);
            _soft133 = null;
        }
    }
}
