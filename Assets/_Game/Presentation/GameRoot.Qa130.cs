using System.Globalization;
using System.Text;
using ReverseSolver.Core;
using UnityEngine;

namespace ReverseSolver.Presentation
{
    /* PM_130 §A1.3, the new player's tester (Tools/ekip/yeni_oyuncu.js): with &qa=1 the game writes what is on screen to
       the console as "[qa] {json}" whenever it changes (and every .5 s), so the tester can play by touch without
       guessing the layout: the screen (layout points = CSS px), the board's origin and cell, the pieces on it (cells,
       lock, fuse, the ways out now), the careful player's next move (SmartPlayer), the lesson's step (its kind, line,
       move, hand, slot, whether a tap goes on), the strips showing, the booster slots, the clock and the win screen's
       line. "[qa-ev] strip+" / "strip-" mark the moment the first strip shows and the last one is gone. Read only:
       nothing here changes the game. */
    public sealed partial class GameRoot
    {
        static bool _qa130;
        float _qaNext130;
        string _qaLast130;
        int _qaBestAt130 = -1;
        string _qaBest130 = "null";
        int _qaStrips130;
        /* The win screen's line as it was shown (P21WinView takes its statics at once). */
        public static string QaSay130 = "";
        public static int QaRule130;

        void ReadQa130()
        {
            PathStrip127.QaLog = TextView.QaFont = _qa130 = Host.Current.Query("qa") == "1";
            Contact131.ReadFlag(Host.Current.Query("carpma"));   // PM_131 §4.2: &carpma=0, no red contact
        }

        void TickQa130()
        {
            if (!_qa130) return;
            var inv = CultureInfo.InvariantCulture;
            string F(float v) => v.ToString("0.#", inv);
            var sb = new StringBuilder(1024);
            string mode = _mode == Mode.Menu ? "menu" : _win21 != null ? "win" : _loss74 != null ? "loss" : _continuePanel != null ? "continue"
                : _diving ? "dive" : _card != null ? "card" : _session != null && _session.IsOver ? "over" : "play";
            sb.Append("{\"mode\":\"").Append(mode).Append("\",\"scr\":[").Append(F(_screen.x)).Append(',').Append(F(_screen.y)).Append(']');
            // PM_131 §5, §6: the pause, an open card's buttons and panel, the menu's bar (the tester's screenshots)
            if (_mode == Mode.Playing && _bar != null && UseHud54) sb.Append(",\"pause\":").Append(Layout131.R(_bar.PauseRect));
            if (_card != null)
            {
                sb.Append(",\"card\":\"").Append(_cardKind).Append("\",\"panel\":").Append(Layout131.R(_card.PanelRect)).Append(",\"cbtn\":[");
                for (int i = 0; i < _card.Buttons.Count; i++)
                {
                    if (i > 0) sb.Append(',');
                    var (r, id) = _card.Buttons[i];
                    sb.Append("[\"").Append(id).Append("\",").Append(Layout131.R(r).Substring(1));
                }
                sb.Append(']');
            }
            if (_mode == Mode.Menu && _tabs != null) sb.Append(",\"strip\":").Append(Layout131.R(_tabs.StripRect131)).Append(",\"face\":").Append(Layout131.R(_tabs.FaceRect131));
            int strips = 0, guide = 0; bool red = false;
            if (_mode == Mode.Playing && _session != null)
            {
                var l = _session.Level;
                sb.Append(",\"lv\":").Append(l.Number).Append(",\"id\":\"").Append(l.Id).Append("\",\"left\":").Append(_session.Board.PresentCount)
                  .Append(",\"time\":").Append(_session.TimeLeft).Append(",\"moves\":").Append(_session.Moves);
                if (_board != null)
                {
                    sb.Append(",\"board\":[").Append(F(_board.Origin.x)).Append(',').Append(F(_board.Origin.y)).Append(',').Append(F(_board.Cell))
                      .Append(',').Append(l.Width).Append(',').Append(l.Height).Append(']');
                    sb.Append(",\"pc\":[");
                    bool first = true;
                    for (int p = 0; p < l.Pieces.Count; p++)
                    {
                        if (!_session.Board.IsPresent(p)) continue;
                        if (!first) sb.Append(','); first = false;
                        sb.Append("{\"i\":").Append(p).Append(",\"c\":[");
                        var cells = l.Pieces[p];
                        for (int k = 0; k < cells.Length; k++) { if (k > 0) sb.Append(','); sb.Append(cells[k].X).Append(',').Append(cells[k].Y); }
                        sb.Append("],\"e\":\"");
                        foreach (var d in TravelRule.ExitDirs(_session.Board, p)) sb.Append(d.ToString());
                        sb.Append('"');
                        if (_session.NailAt(p) > 0) sb.Append(",\"n\":").Append(_session.NailAt(p));
                        if (_session.FuseAt(p) > 0) sb.Append(",\"f\":").Append(_session.FuseAt(p));
                        sb.Append('}');
                    }
                    sb.Append(']');
                    foreach (var s in _board.GetComponentsInChildren<PathStrip127>())
                    {
                        if (s.Opacity <= .02f) continue;
                        bool isGuide = false;
                        foreach (var g in _board.GuideStripsNow) if (g == s) { isGuide = true; break; }
                        if (isGuide) guide++; else { strips++; if (s.IsRed) red = true; }
                    }
                    sb.Append(",\"strips\":[").Append(strips).Append(',').Append(guide).Append(',').Append(red ? 1 : 0).Append(']');
                }
                if (_session.Moves != _qaBestAt130 || _qaBestAt130 < 0)
                {
                    _qaBestAt130 = _session.Moves;
                    _qaBest130 = "null";
                    if (!_session.IsOver)
                    {
                        var r = SmartPlayer.PlayFrom(_session, 20000);
                        if (r.Moves.Count > 0) _qaBest130 = $"[{r.Moves[0].Piece},\"{r.Moves[0].Dir}\"]";
                    }
                }
                sb.Append(",\"best\":").Append(_qaBest130);
                sb.Append(",\"hammerNo\":").Append(HammerRefusals132);   // PM_132 §2
                if (_hint84 != null) sb.Append(",\"hint\":").Append(_hint84.Piece);
                // level 1's guide (GameRoot.Guide82): its intro (a tap goes on), its guided slide, or free play
                if (Guide82Level)
                {
                    var gs = Guide82Slide;
                    sb.Append(",\"guide\":{\"intro\":").Append(_guideIntro82 ? 1 : 0).Append(",\"free\":").Append(_guideFree82 ? 1 : 0)
                      .Append(",\"wait\":").Append(_p21AdvanceAt >= 0 ? 1 : 0).Append(",\"stuck\":").Append(_guideStuck131 ? 1 : 0);
                    if (!_guideIntro82 && !_guideFree82 && gs.Direction.HasValue)
                        sb.Append(",\"piece\":").Append(gs.Piece).Append(",\"dir\":\"").Append(gs.Direction.Value).Append('"');
                    QaGuide130(sb);
                    sb.Append('}');
                }
                if (TutorialActive)
                {
                    var step = _tutorialSteps[_tutorialAt];
                    sb.Append(",\"lesson\":{\"at\":").Append(_tutorialAt).Append(",\"of\":").Append(_tutorialSteps.Count)
                      .Append(",\"tur\":\"").Append(step.tur).Append("\",\"key\":\"").Append(step.metinAnahtari).Append('"')
                      .Append(",\"shown\":").Append(_spotlight != null && !_lessonWaiting127 ? 1 : 0)
                      .Append(",\"done\":").Append(_tutorialUntil >= 0 ? 1 : 0);
                    if (_plan127 != null)
                    {
                        sb.Append(",\"text\":\"").Append(Esc130(_plan127.Text)).Append('"');
                        if (_plan127.HandOn) sb.Append(",\"hand\":[").Append(F(_plan127.HandCell.x)).Append(',').Append(F(_plan127.HandCell.y)).Append(']');
                        if (_plan127.Slot.HasValue) sb.Append(",\"slot\":[").Append(F(_plan127.Slot.Value.center.x)).Append(',').Append(F(_plan127.Slot.Value.center.y)).Append(']');
                        var br = _spotlight != null ? _spotlight.ButtonRect : Rect.zero;
                        if (br.width > 0) sb.Append(LessonBox127.TapCue ? ",\"tap\":[" : ",\"button\":[").Append(F(br.center.x)).Append(',').Append(F(br.center.y)).Append(']');
                        var box = _spotlight != null ? _spotlight.BoxRect : Rect.zero;
                        if (box.width > 0) sb.Append(",\"box\":[").Append(F(box.x)).Append(',').Append(F(box.y)).Append(',').Append(F(box.width)).Append(',').Append(F(box.height)).Append(']');
                    }
                    if (step.tur == "surukle" || step.tur == "hata")
                        sb.Append(",\"move\":[").Append(_tutorialMove.Piece).Append(",\"").Append(_tutorialMove.Dir).Append("\"]");
                    QaLesson130(sb);
                    sb.Append('}');
                }
                QaPractice130(sb);
                QaDead140(sb);   // PM_140 §1a
                QaLayout131(sb);   // PM_131 §1: the zero-tolerance audit
                if (_selected21.HasValue)
                {
                    sb.Append(",\"sel\":{\"b\":\"").Append(_selected21.Value.Id()).Append('"');
                    if (_selected21 == Booster.Wand && _boosterView21 != null)
                    {
                        sb.Append(",\"zones\":[");
                        bool first = true;
                        for (int i = 0; i < 4; i++)
                        {
                            if (!_regions21[i]) continue;
                            var z = _boosterView21.ZoneRect(i);
                            if (!first) sb.Append(','); first = false;
                            sb.Append('[').Append(i).Append(',').Append(F(z.center.x)).Append(',').Append(F(z.center.y)).Append(']');
                        }
                        sb.Append("],\"region\":").Append(_region21);
                        if (_region21 >= 0) sb.Append(",\"confirm\":[").Append(F(_boosterView21.ConfirmRect.center.x)).Append(',').Append(F(_boosterView21.ConfirmRect.center.y)).Append(']');
                    }
                    // the scissors: the joints it can cut (the lesson's own first), screen points
                    if (_selected21 == Booster.Scissors && _board != null)
                    {
                        sb.Append(",\"joints\":[");
                        int n = 0; float s = _board.Cell;
                        void Joint(int x, int y, bool v)
                        {
                            if (n >= 8) return;
                            var at = _board.Origin + (v ? new Vector2(x * s, (y + .5f) * s) : new Vector2((x + .5f) * s, y * s));
                            if (n++ > 0) sb.Append(',');
                            sb.Append('[').Append(F(at.x)).Append(',').Append(F(at.y)).Append(']');
                        }
                        if (_trainingUse == Booster.Scissors && TutorialScript.BoosterTarget(_session, Booster.Scissors, out _, out var tj)) Joint(tj.x, tj.y, tj.vertical);
                        for (int y = 0; y < l.Height; y++)
                            for (int x = 0; x < l.Width; x++)
                                foreach (bool v in new[] { true, false })
                                    if (_session.IsCuttable(x, y, v)) Joint(x, y, v);
                        sb.Append(']');
                    }
                    if (_selected21 == Booster.Hammer && _trainingUse == Booster.Hammer && _boosterTarget >= 0) sb.Append(",\"target\":").Append(_boosterTarget);
                    sb.Append('}');
                }
                if (_effect21.HasValue) sb.Append(",\"fx\":\"").Append(_effect21.Value.Id()).Append('"');
                if (_bar != null)
                {
                    sb.Append(",\"bar\":{");
                    bool first = true;
                    foreach (var b in BoosterExt.All)
                    {
                        var r = _bar.RectOf(b);
                        if (r.width <= 0) continue;
                        if (!first) sb.Append(','); first = false;
                        sb.Append('"').Append(b.Id()).Append("\":[").Append(F(r.center.x)).Append(',').Append(F(r.center.y)).Append(']');
                    }
                    sb.Append('}');
                }
            }
            // PM_133: the booster stock, the wand's refusals, the soft cue, the blasts, the chain sounds
            if (_session != null)
            {
                sb.Append(",\"stock\":{");
                bool firstS = true;
                foreach (var b in BoosterExt.All)
                {
                    if (!firstS) sb.Append(','); firstS = false;
                    sb.Append('"').Append(b.Id()).Append("\":").Append(_session.Stock(b));
                }
                sb.Append('}');
            }
            sb.Append(",\"t133\":{\"wandNo\":").Append(WandRefusals133).Append(",\"soft\":").Append(SoftShown133)
              .Append(",\"blast\":").Append(Blast133.Played).Append(",\"chain\":").Append(ChainSounds133).Append('}');
            if (_win21 != null)
            {
                sb.Append(",\"win\":{\"say\":\"").Append(Esc130(QaSay130)).Append("\",\"rule\":").Append(QaRule130);
                // PM_130 §4: the unlock line, the chest bar and the buttons (layout points, y down)
                string R(Rect r) => "[" + F(r.x) + "," + F(r.y) + "," + F(r.width) + "," + F(r.height) + "]";
                if (_win21.UnlockShown126) sb.Append(",\"u\":").Append(R(_win21.UnlockTextRect130));
                sb.Append(",\"bar\":").Append(R(_win21.ChestBarRect130)).Append(",\"next\":").Append(R(_win21.NextRect130))
                  .Append(",\"menu\":").Append(R(_win21.MenuRect130));
                if (_win21.HasChest83)
                    sb.Append(",\"chest\":{\"taps\":").Append(_win21.ChestTaps133).Append(",\"reward\":").Append(_win21.RewardMoment133 ? "true" : "false")
                      .Append(",\"open\":").Append(_win21.ChestOpen83 ? "true" : "false").Append(",\"r\":").Append(R(_win21.ChestRect133)).Append('}');
                sb.Append('}');
            }
            sb.Append('}');
            string json = sb.ToString();
            if (strips > 0 && _qaStrips130 == 0) Debug.Log("[qa-ev] strip+ " + strips);
            if (strips == 0 && _qaStrips130 > 0) Debug.Log("[qa-ev] strip-");
            _qaStrips130 = strips;
            if (json == _qaLast130 && Time.unscaledTime < _qaNext130) return;
            _qaLast130 = json;
            _qaNext130 = Time.unscaledTime + .5f;
            Debug.Log("[qa] " + json);
        }

        /* Part B's lesson fields (the tap's moment, the lesson's part); filled in by GameRoot.Lesson130. */
        partial void QaLesson130(StringBuilder sb);
        partial void QaGuide130(StringBuilder sb);

        static string Esc130(string s) => string.IsNullOrEmpty(s) ? "" : s.Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\n", " ").Replace("\r", " ")
            is var t ? System.Text.RegularExpressions.Regex.Replace(t, "<[^>]+>", "") : "";
    }
}
