using ReverseSolver.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace ReverseSolver.Presentation
{
    /* PM_135 §1–3: the attempt log (attempt_logs, docs/sql/023; fields in docs/veri/OLAY_SOZLUGU.md). Every `moves` row
       is an event here too (same values: v_moves opens them back), plus where the finger was, how far and how long it
       pulled, who led the move (g) and the new kinds (cancel, hint/assist on/off, lesson steps, hammer refusals, the
       wand's region, chain breaks). One row per attempt, queued when it ends; a provisional open row while the app is in
       the background (as plays: not sent while hidden, taken back on return). The app session (30 min) goes into
       plays.session, sl_events and attempt_logs. */
    public partial class GameRoot
    {
        readonly EventLog _alog135 = new EventLog();
        TelemetryQueue _aQueue135;
        TelemetrySender _aSender135;
        AppSession _app135;
        bool _detail135 = true;
        EventLog.Guide _gNow135, _gPress135;
        bool _gestureLive135;
        int _stepLogged135 = -1, _hintPiece135 = -1, _softPiece135 = -1;
        string _hintDir135;
        /* PM_135: ≤ 2 MB on the device. The web keeps PlayerPrefs in IndexedDB with a 1 MB cap for everything (the save
           included), so there the queue stays at 256 KB (karar: about 50 long attempts). */
        public static int AttemptQueueBytes135 => Application.platform == RuntimePlatform.WebGLPlayer ? 256 * 1024 : 2 * 1024 * 1024;

        public AppSession App135 => _app135;
        public TelemetryQueue AttemptQueue135 => _aQueue135;
        public bool Detail135 => _detail135;

        /* Before SlTelemetry.Start: it takes the same session. */
        void Init135(IHost host, bool send)
        {
            _app135 = new AppSession(() => System.Guid.NewGuid().ToString("N"));
            _telemetry.SessionId = () => _app135.Id;
            SlTelemetry.App = _app135;
            if (!_zeydbotSet) return;
            _aQueue135 = new TelemetryQueue(host.Store, "attempts") { MaxBytes = AttemptQueueBytes135 };
            _aSender135 = new TelemetrySender(_aQueue135, send ? host.Transport : null, host.SupabaseUrl, host.AnonKey, send, "attempt_logs?on_conflict=row_id");
            double draw = DetailSample.Draw(host.Store, () => new System.Random().NextDouble());
            _detail135 = DetailSample.In(draw, Live.Config.LogDetailRate);
            if (Host.Debug) Debug.Log($"[log135] session {_app135.Id} detail {_detail135} (draw {draw:0.000}, rate {Live.Config.LogDetailRate}) queue {_aQueue135.Rows.Count}");
            _aSender135.Flush();   // what the last launch left (a closed app's open attempt, a failed send)
        }

        EventLog.Guide Guide135()
        {
            if (TutorialActive || Guide82 || _guideLesson131 != null) return EventLog.Guide.Lesson;
            if (_soft133 != null) return EventLog.Guide.Assist;
            if (_hint84 != null) return EventLog.Guide.Hint;
            if (_practice130) return EventLog.Guide.Practice;
            return EventLog.Guide.Free;
        }

        static bool GestureKind135(string kind) => kind == "touch" || kind == "exit" || kind == "jam" || kind == "tut" || kind == "cancel";

        /* A `moves` event (from WriteMove, with its own values) or a new one. */
        void Event135(string kind, int piece, string dir, int tMs, int? thinkMs, int? timeLeft, string fuses, int? holdMs, string input,
                      double? a = null, double? b = null)
        {
            if (_aQueue135 == null || _session == null) return;
            if (kind == "start") { _alog135.Clear(); _stepLogged135 = _hintPiece135 = _softPiece135 = -1; _gestureLive135 = false; }
            float? x = null, y = null;
            var g = _gestureLive135 && GestureKind135(kind) ? _gPress135 : Guide135();
            if (_gestureLive135 && GestureKind135(kind) && _board != null && _board.Cell > 0)
            {
                var rel = BoardRel135(_gestureStart);
                x = rel.x; y = rel.y;
                if (kind != "touch" && a == null)
                {
                    a = Vector2.Distance(_gestureLast, _gestureStart) / _board.Cell;
                    b = (Time.unscaledTime - _pressAt) * 1000.0;
                }
            }
            _alog135.Add(tMs, kind, piece, dir, x, y, a, b, g, thinkMs, timeLeft, fuses, holdMs, input);
        }

        /* A new kind (not a `moves` row): t from the attempt's start; the moves columns empty. */
        void Extra135(string kind, int piece, string dir, double? a = null, double? b = null)
        {
            if (_aQueue135 == null || _session == null || _session.IsOver && kind != "lesson_step") return;
            Event135(kind, piece, dir, (int)((Time.unscaledTime - _moveT0) * 1000), null, null, null, null, null, a, b);
        }

        Vector2 BoardRel135(Vector2 pt)
        {
            var size = new Vector2(_session.Level.Width, _session.Level.Height) * _board.Cell;
            return new Vector2((pt.x - _board.Origin.x) / size.x, (pt.y - _board.Origin.y) / size.y);
        }

        void BeginGesture135()
        {
            _gPress135 = _gNow135;
            _gestureLive135 = true;
        }

        /* A pull let go with no move tried: a cancel when it went at least 0.15 cell. */
        void Cancel135(int piece, Vector2 at)
        {
            if (_aQueue135 == null || _board == null || !_gestureLive135 || piece < 0) return;
            float cells = Vector2.Distance(at, _gestureStart) / _board.Cell;
            if (cells < .15f) return;
            Extra135("cancel", piece, null, cells, (Time.unscaledTime - _pressAt) * 1000.0);
        }

        /* Every frame while a level is open (before the input): the guide flag, lesson steps, hint and assist. */
        void Tick135()
        {
            if (_aQueue135 == null || _session == null || _mode != Mode.Playing || _session.IsOver) return;
            _gNow135 = Guide135();
            int step = TutorialActive ? _tutorialAt : -1;
            if (step != _stepLogged135)
            {
                if (_stepLogged135 >= 0 && _stepLogged135 < _tutorialSteps.Count)
                {
                    var was = _tutorialSteps[_stepLogged135];
                    int piece = was.tur == "surukle" || was.tur == "hata" ? _tutorialMove.Piece : -1;
                    Extra135("lesson_step", piece, was.metinAnahtari, 0, _stepLogged135);
                }
                if (step >= 0) Extra135("lesson_step", -1, _tutorialSteps[step].metinAnahtari, 1, step);
                _stepLogged135 = step;
            }
            int hint = _hint84 != null ? _hint84.Piece : -1;
            if (hint != _hintPiece135)
            {
                if (_hintPiece135 >= 0) Extra135("hint_off", _hintPiece135, null);
                if (hint >= 0) Extra135("hint_on", hint, _hintDir135);
                _hintPiece135 = hint;
            }
            int soft = _soft133 != null ? hint : -1;
            if (soft != _softPiece135)
            {
                if (_softPiece135 >= 0) Extra135("assist_off", _softPiece135, null);
                if (soft >= 0) Extra135("assist_on", soft, _hintDir135);
                _softPiece135 = soft;
            }
            var p = Pointer.current;
            if (_gestureLive135 && (_drag == null || !_drag.Active) && (p == null || !p.press.isPressed)) _gestureLive135 = false;
        }

        void OnEvent135(GameEvent e)
        {
            if (_aQueue135 == null) return;
            // hammer_reject: in HammerRefused132 (every refusal passes there; the session's event not on every path)
            if (e.Kind == EventKind.ChainBroken) Extra135("chain_break", e.Piece, null);
            else if (e.Kind == EventKind.BoosterUsed && e.Booster == Booster.Wand) Extra135("wand_region", -1, null, _region21 >= 0 ? _region21 : (double?)null);
        }

        string Result135(AttemptRecord r) => r.Result == "win" && r.Continues > 0 ? "won_after_continue" : r.Result;

        string Row135(AttemptRecord r, bool open) =>
            AttemptLogRow.Json(_rowId, _save.Player, _app135?.Id, Live.Content?.Version, r.LevelId, r.LevelVersion, r.LevelNumber, r.Attempt,
                Result135(r), r.DurationSeconds, (int)_screen.x, (int)_screen.y, _board != null ? _board.Cell : 0,
                _detail135 ? _alog135.Json() : null, _alog135.Count, open);

        /* The attempt ended (with the plays row): its row goes now. */
        void Finished135()
        {
            if (_aQueue135 == null || _session == null || !_telemetry.Enabled && !QaLog135) return;
            _aQueue135.Remove(_rowId);
            _aQueue135.Add(_rowId, Row135(_session.Record, false));
            if (QaLog135) Debug.Log($"[log135] row {_rowId} {_alog135.Count} events {_aQueue135.Rows[_aQueue135.Rows.Count - 1].Row.Length} B");
            if (!_pageHidden) SendSoon136(_aSender135);   // PM_136: after the level's end transition
        }

        /* &log135=1: rows are queued in the editor and with ?debug=1 too (not sent: the sender is off there). */
        bool QaLog135 => Host.Current != null && Host.Current.Query("log135") == "1";

        void Visibility135(bool visible)
        {
            if (_aQueue135 == null) return;
            bool open = _mode == Mode.Playing && _session != null && !_session.IsOver;
            if (!visible)
            {
                // PM_137: a second hide before a show (a hidden tab then closed) replaces the first snapshot: Add keeps
                // an id it already holds, so the last events would stay out of the row while moves has them
                if (open && (_telemetry.Enabled || QaLog135)) { _aQueue135.Remove(_rowId); _aQueue135.Add(_rowId, Row135(_session.PreviewQuit(), true)); }
                return;
            }
            if (open) _aQueue135.Remove(_rowId);
            _aSender135.Flush();
        }

        /* First in OnVisibility: back after more than 30 minutes, a new session (sl_events' session_start takes it). */
        void AppVisibility135(bool visible) => _app135?.Visibility(visible, System.DateTime.UtcNow.Ticks / 1e7);

        void Flush135() { if (!_pageHidden) _aSender135?.Flush(); }
    }
}
