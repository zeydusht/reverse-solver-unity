using ReverseSolver.Core;
using UnityEngine;

namespace ReverseSolver.Presentation
{
    public sealed partial class GameRoot
    {
        bool P21Boosters => Art.P21Gameplay || Art.T54 && _testMode;
        P21BoosterView _boosterView21;
        Booster? _selected21, _effect21;
        int _region21 = -1, _piece21, _cell21 = -1;
        (int x, int y, bool vertical) _joint21;
        readonly bool[] _regions21 = new bool[4];
        Vector2 _target21;
        float _effectAge21, _clockAge21 = -1;
        bool _effectApplied21;
        bool BoosterBusy21 => P21Boosters && _effect21.HasValue;
        bool BoosterSelection21 => P21Boosters && _selected21.HasValue;

        void ResetBoosters21()
        {
            _selected21 = _effect21 = null; _region21 = -1; _clockAge21 = -1;
            _boosterView21 = null;
        }

        void BuildBoosters21()
        {
            _boosterView21 = P21Boosters ? new P21BoosterView(_world, _screen, _safe.y, _board, _bar) : null;
            if (_boosterView21 != null) _boosterView21.Fx.Sound = (key, volume) => PlaySound(key, volume);
            _boosterView21?.Selection(_selected21, _region21, _regions21);
            if (_boosterView21 == null) return;
            if (_effect21 == Booster.Hammer) _target21 = PieceCenter21(_piece21);
            if (_effect21 == Booster.Wand) _target21 = _boosterView21.ZoneRect(_region21).center;
            if (_effect21 == Booster.Scissors) _target21 = JointCenter21();
        }

        Vector2 JointCenter21() => _board.Origin + new Vector2(_joint21.x + (_joint21.vertical ? 0 : .5f), _joint21.y + (_joint21.vertical ? .5f : 0)) * _board.Cell;
        Vector2 PieceCenter21(int piece)
        {
            // PM_132 §2: on a chained piece the hammer lands on the end it hits
            var cells = _session.Board.CellsOf(piece);
            if (cells.Length > 1 && _cell21 >= 0 && !_session.HammerOldRule)
                foreach (var c in cells) if (c.Y * _session.Level.Width + c.X == _cell21) return _board.Origin + new Vector2(c.X + .5f, c.Y + .5f) * _board.Cell;
            var center = Vector2.zero;
            foreach (var c in cells) center += new Vector2(c.X + .5f, c.Y + .5f);
            return _board.Origin + center / cells.Length * _board.Cell;
        }

        /* The cell index (y * width + x) under a point, -1 off the board. */
        int CellIndexAt132(Vector2 point)
        {
            var p = (point - _board.Origin) / _board.Cell;
            int x = Mathf.FloorToInt(p.x), y = Mathf.FloorToInt(p.y);
            var l = _session.Level;
            return x >= 0 && y >= 0 && x < l.Width && y < l.Height ? y * l.Width + x : -1;
        }

        void TestBooster21()
        {
            if (!P21Boosters) return;
            string flag = Host.Current.Query("booster");
            Booster? b = flag == "cekic" ? Booster.Hammer : flag == "makas" ? Booster.Scissors
                : flag == "degnek" ? Booster.Wand : flag == "saat" ? Booster.Clock : (Booster?)null;
            if (!b.HasValue) return;
            _session.TestBoosterUnlock = b;
            _session.SetStock(b.Value, System.Math.Max(1, _session.Stock(b.Value)));
            _introOpen = false; _tutorialSteps.Clear(); if (_spotlight != null) Destroy(_spotlight.gameObject); _spotlight = null;
            CloseCard(); _bar.ShowTutorial(false);
            SelectBooster21(b.Value);
        }

        void SelectBooster21(Booster b)
        {
            if (!_session.IsUnlocked(b)) { _bar.LockedNotice(b, _session); return; }
            if (b == Booster.Clock && P21ClockPaused)
            {
                _bar.Notice(Lang.T("This lesson has no timer.", "Bu derste süre sınırı yok."), 1.5f);
                return;
            }
            if (_selected21 == b)
            {
                _selected21 = null; _region21 = -1; _boosters.Disarm();
                if (_trainingUse == b) { _trainingUse = null; _session.FreeUse = null; }
            }
            else
            {
                bool training = TutorialActive && TutorialScript.BoosterOf(_tutorialSteps[_tutorialAt].booster, out var taught) && taught == b;
                if (!_session.IsUnlocked(b) || (_session.Stock(b) == 0 && _session.FreeUse != b && !training))
                {
                    if (!training && PressBoosterAd82(b)) return;   // PM_82 R3: +1 for a rewarded ad
                    _boosters.Tap(b); return;
                }
                if (_selected21.HasValue && _trainingUse == _selected21)
                { _trainingUse = null; _session.FreeUse = null; }
                if (training) _session.FreeUse = b;
                if (training) { _trainingUse = b; if (_spotlight != null) Destroy(_spotlight.gameObject); _spotlight = null; }
                _drag.Cancel(); _boosters.Disarm(); _selected21 = null; _region21 = -1;
                if (b == Booster.Clock)
                {
                    if (_session.FreezeLeft > 0) { _boosterView21?.Selection(null, -1, _regions21); RefreshPlaying(); return; }
                    _clockAge21 = 0; StartEffect21(b, Vector2.zero); return;
                }
                _selected21 = b;
                Haptics.Play(Haptics.Kind.Select);   // PM_86 §4: a booster chosen
                if (b == Booster.Scissors || b == Booster.Hammer)
                {
                    int stock = _session.Stock(b);
                    _session.SetStock(b, System.Math.Max(1, stock)); _boosters.Tap(b); _session.SetStock(b, stock);
                }
                if (b == Booster.Wand)
                {
                    bool any = false;
                    for (int i = 0; i < 4; i++) any |= _regions21[i] = _session.CanWandRegion(i);
                    // PM_67 (b): no quadrant frees a piece -> the whole board is the one option (preselected).
                    if (!any && _session.CanWandRegion(WandRegion.WholeBoard)) { _region21 = WandRegion.WholeBoard; any = true; }
                    // PM_66: nothing anywhere frees a piece: say so and spend nothing.
                    if (!any)
                    {
                        _selected21 = null;
                        if (_trainingUse == b) { _trainingUse = null; _session.FreeUse = null; }
                        _bar.Explain(Booster.Wand, WandWhy());
                        _boosterView21?.Selection(null, -1, _regions21); RefreshPlaying(); return;
                    }
                }
                // PM_131 §4.9: one line at a time: the hammer's lesson box speaks, the selection's title keeps quiet
                P21BoosterView.QuietTitle131 = training && (b == Booster.Hammer || b == Booster.Scissors);   // tur 1: the scissors' line met the title's hint
                if (training) { _boosterView21?.Selection(_selected21, _region21, _regions21); if (!HammerBombNext132(b)) BoosterTarget130(b); }   // PM_130 §2.6: its target, lit, with the hand
            }
            _boosterView21?.Selection(_selected21, _region21, _regions21);
            RefreshPlaying();
        }

        /* PM_75: the wand dims while no tab change can free a piece (pieces still packed, or every piece already
           free); recomputed after each change on the board (~.5 ms). */
        bool _wandIdleDirty = true;
        int _wandIdleKey = -1;
        void RefreshWandIdle()
        {
            if (_bar == null || _session == null) return;
            int key = (TutorialActive ? 1 : 0) + (_session.FreeUse == Booster.Wand ? 2 : 0) + (_session.IsOver ? 4 : 0);
            if (!_wandIdleDirty && key == _wandIdleKey) return;
            // PM_126 §18: not while a piece is held or still flying: the test's garbage and its collection would land
            // on the slide's frames (the stutter); a moment later, when the board is still
            if (_wandIdleDirty && key == _wandIdleKey && (_drag != null && _drag.Active || _board != null && Time.unscaledTime < _board.FlyingUntil + .15f)) return;
            _wandIdleDirty = false; _wandIdleKey = key;
            bool idle = P21Boosters && !TutorialActive && _session.FreeUse != Booster.Wand && _session.IsUnlocked(Booster.Wand) &&
                        !_session.IsOver && !_session.WandCanHelp();
            _bar.Idle = idle ? Booster.Wand : (Booster?)null;
        }
        string WandWhy() =>
            _session.WandCanHelp() ? Texts.WandNothing
            : TravelRule.FreePieces(_session.Board).Count >= _session.Board.PresentCount ? Texts.WandAllFree : Texts.WandPacked;

        bool PressBooster21(Vector2 point)
        {
            if (!P21Boosters || _session.IsOver) return false;
            if (BoosterBusy21) return true;
            if (GuardBoosterPress130(point)) return true;   // PM_130 §2.6: in its lesson only the target goes
            var b = _bar.Hit(point);
            if (TutorialActive && !_selected21.HasValue &&
                (_tutorialSteps[_tutorialAt].tur != "booster" ||
                 !TutorialScript.BoosterOf(_tutorialSteps[_tutorialAt].booster, out var taught) || b != taught)) return false;
            if (b.HasValue) { SelectBooster21(b.Value); return true; }
            if (!_selected21.HasValue) return false;
            // PM_74: one tap off the board (the dimmed area, the HUD, the pause button) cancels the selection;
            // a booster lesson keeps its guided selection
            if (_trainingUse != _selected21 && !new Rect(_board.Origin, _board.Size).Contains(point) &&
                !(_selected21 == Booster.Wand && _boosterView21 != null && _boosterView21.ConfirmRect.Contains(point)))
            { SelectBooster21(_selected21.Value); return true; }
            if (_selected21 == Booster.Wand)
            {
                if (_region21 >= 0 && _boosterView21.ConfirmRect.Contains(point))
                { StartEffect21(Booster.Wand, _boosterView21.ZoneRect(_region21).center); return true; }
                bool chose = false;
                for (int i = 0; i < 4; i++)
                    if (_regions21[i] && _boosterView21.ZoneRect(i).Contains(point))
                    { _region21 = i; _boosterView21.Selection(_selected21, _region21, _regions21); WandZoneChosen130(); chose = true; break; }
                if (!chose) WandNotJammed133(point);   // PM_133 §3 (25): nothing spent
            }
            else if (_selected21 == Booster.Scissors)
            {
                var j = _board.JointAt(point);
                if (j.HasValue)
                {
                    _joint21 = j.Value;
                    StartEffect21(Booster.Scissors, JointCenter21());
                }
            }
            else
            {
                int piece = _board.PieceAt(point);
                if (piece >= 0 && _session.HammerRefusal(piece) > 0) HammerRefused132(piece);   // PM_132 §2: stays armed
                else if (piece >= 0)
                {
                    _piece21 = piece; _cell21 = CellIndexAt132(point); StartEffect21(Booster.Hammer, PieceCenter21(piece));
                }
            }
            return true;
        }

        void StartEffect21(Booster booster, Vector2 target)
        {
            EffectStarts130(booster);   // PM_130 §2.6
            _selected21 = null; _boosters.Disarm();
            _effect21 = booster; _effectAge21 = 0; _effectApplied21 = false; _target21 = target;
            _boosterView21?.Selection(null, -1, _regions21); RefreshPlaying();
        }

        void TickBoosters21()
        {
            if (!P21Boosters || _boosterView21 == null) return;
            P21BoosterView.WandAutoHint138 = WandAuto138 && TutorialActive && _trainingUse == Booster.Wand;
            bool active = !_pageHidden && _card == null && _list == null && _continuePanel == null && _celebration == null;
            if (active && _clockAge21 >= 0) _clockAge21 += Time.unscaledDeltaTime;
            if (active && _effect21.HasValue)
            {
                _effectAge21 += Time.unscaledDeltaTime;
                var b = _effect21.Value;
                float hit = P21BoosterView.HitSeconds(b);
                if (!_effectApplied21 && _effectAge21 >= hit)
                {
                    _effectApplied21 = true;
                    bool skipTarget = _trainingUse == b && TutorialActive && _tutorialSteps[_tutorialAt].tur == "booster" &&
                        _tutorialAt + 1 < _tutorialSteps.Count && _tutorialSteps[_tutorialAt + 1].tur == "booster_hedef";
                    if (skipTarget) _tutorialAt++;
                    BeforeBooster131(b);
                    var result = b == Booster.Hammer ? _session.UseHammer(_piece21, _cell21)
                        : b == Booster.Scissors ? _session.UseScissors(_joint21.x, _joint21.y, _joint21.vertical)
                        : b == Booster.Clock ? _session.UseClock() : _session.UseWandRegion(_region21);
                    if (result == CommandResult.Ok)
                    {
                        if (b == Booster.Hammer) _board.BoosterShake();
                        if (b == Booster.Wand)
                        {
                            // PM_76: a flattening melts its tabs (BoardView.MeltTabs); the freed pieces still glow
                            if (_session.WandFlattened.Count > 0) _board.GlowFreed(_session.WandFreed);
                            else _board.RegionDance(_region21, _session.WandFreed);
                            if (_session.WandFreed.Count > 0) _bar.Notice(Texts.WandFreed(_session.WandFreed.Count), 1.8f);
                        }
                        if (_session.Outcome == Outcome.Win) _endAt = Mathf.Max(_endAt, Time.unscaledTime + P21BoosterView.DurationSeconds(b) - _effectAge21 + .03f);
                    }
                    else
                    {
                        if (skipTarget) _tutorialAt--;
                        if (b == Booster.Clock) _clockAge21 = -1;
                        _trainingUse = null; _session.FreeUse = null;
                        _bar.Notice(result == CommandResult.NoArrangement ? Texts.WandFailed : Texts.BoosterPrompt(_boosters), 1.6f);
                    }
                }
                float duration = P21BoosterView.DurationSeconds(b);
                if (_effectAge21 >= duration) _effect21 = null;
            }
            _boosterView21.Selection(_selected21, _region21, _regions21);
            _boosterView21.TickSelection();
            _bar.ShowScissorsInSlot(_effect21 != Booster.Scissors);
            // PM_75: the slow hammer leaves its slot and comes home at the end
            _bar.ShowInSlot(Booster.Hammer, !(_effect21 == Booster.Hammer && P21BoosterView.Fx74 && BoosterFx74.HammerIdea == BoosterFx74.Idea.A));
            _bar.ShowInSlot(Booster.Wand, !(_effect21 == Booster.Wand && P21BoosterView.Fx74 && BoosterFx74.WandIdea == BoosterFx74.Idea.A));
            _boosterView21.Effect(_effect21 == Booster.Clock ? null : _effect21, _effectAge21, _target21, _joint21.vertical);
            if (P21BoosterView.Fx74)
            {
                _boosterView21.Clock74(_clockAge21, _session.FreezeLeft, active, _session.IsOver);
                _hud.ShowClockShield(false);
            }
            else if (P21BoosterView.ShieldClock)
            {
                bool shieldAway = _boosterView21.Clock(_clockAge21, _session.FreezeLeft, active, _session.IsOver);
                _hud.ShowClockShield(shieldAway);
            }
            else _hud.ShowClockPortrait(_boosterView21.BrushClock(_clockAge21, _session.FreezeLeft, _session.IsOver));
            _hud.SetFrozen(_session.FreezeLeft > 0 && !_session.IsOver);
            _boosterView21.Fx.Tick();
        }
    }
}
