using System.Collections.Generic;
using System.Globalization;
using System.Text;
using UnityEngine;

namespace ReverseSolver.Presentation
{
    /* PM_140 §1a, the lessons' dead time (&qa=1 only; changes nothing): every frame of a lesson's show (its steps;
       level 1's guide before its free play) is one of
         open      any piece can be played (a free step)
         zorunlu   only the step's piece (or its booster's target) does anything
         tap       a tap goes on (an explanation, a stuck line)
         anim      the player's own move still plays (the drag, the slide, the bounce, the exit's flight, a booster's
                   effect): not dead
         else      dead: nothing the player does counts. Its reason: kurulus (before the first step), bekle (between
                   steps), sonuc (a result plays: a lock opening, a cut...), kapi (an explanation's gate), takildi (a
                   "try it" step after its jam), ovgu ("Great!"), geri (the practice going back).
       Per step: the seconds in each, and the gap from the end of the player's move to the next line. The tester
       reads it from its state ("dead"). */
    public sealed partial class GameRoot
    {
        sealed class Step140
        {
            public string Key;
            public readonly Dictionary<string, float> By = new Dictionary<string, float>();
            public float Gap = -1;
        }

        readonly List<Step140> _steps140 = new List<Step140>();
        string _stepKey140;
        bool _shownAny140;
        int _moved140 = -1;
        bool _animWas140;
        float _animEnd140 = -1;
        public string Lock140 { get; private set; } = "";

        void ResetDead140()
        {
            _steps140.Clear(); _stepKey140 = null; _shownAny140 = false;
            _moved140 = -1; _animWas140 = false; _animEnd140 = -1; Lock140 = "";
        }

        /* The player let go of a piece (its spring, its slide or its flight is the move's own animation). */
        void Moved140(int piece) { if (piece >= 0) _moved140 = piece; }

        bool MoveAnim140
        {
            get
            {
                if (_drag != null && _drag.Active) return true;
                if (_pendingExits.Count > 0 || BoosterBusy21) return true;
                if (_board == null) return false;
                if (Time.unscaledTime < _board.FlyingUntil) return true;
                return _moved140 >= 0 && _board.Settling140(_moved140);
            }
        }

        /* null: no lesson shows now (no meter). */
        string LockNow140(out string key)
        {
            key = null;
            if (_mode != Mode.Playing || _session == null || _session.IsOver) return null;
            if (Guide82Level && !_guideFree82)
            {
                key = "rehber";
                if (MoveAnim140) return "anim";
                if (_p21AdvanceAt >= 0) return "bekle";
                if (_guideIntro82) { key = "rehber_giris"; return GuideTapOpen130 ? "tap" : "kapi_tahta"; }   // PM_140: a press on a piece goes through
                if (_guideFreeAt131 >= 0 || _guidePraiseDue137.HasValue) return Busy133 ? "sonuc" : "bekle";
                if (_guideStuckDue133) return "takildi";
                if (_guideStuck131) { key = "rehber_takildi"; return "tap"; }
                return "zorunlu";
            }
            if (_rewindAt130 >= 0 && _mark130 != null) { key = "uygulama"; return "geri"; }
            if (!TutorialActive) return null;
            var step = _tutorialSteps[_tutorialAt];
            key = step.metinAnahtari;
            if (MoveAnim140) return "anim";
            if (FreeGrace131) return "open";
            if (_lessonWaiting127 || _spotlight == null && !_introOpen)
                return !_shownAny140 ? "kurulus" : Busy133 ? "sonuc" : "bekle";
            if (_tutorialUntil >= 0)
            {
                // the stuck line up: a press on a piece goes through at once (PressThrough140), a tap after 0.3 s
                if (step.tur == "hata") return _jamAt130 < 1e8f ? (PressAfterJam130() ? "tap" : "kapi_tahta") : "takildi";
                if (step.tur == "booster_ret" && _jamAt130 >= 0 && _jamAt130 < 1e8f) return PressAfterJam130() ? "tap" : "kapi";
                return Busy133 ? "sonuc" : "bekle";
            }
            if (step.tur == "serbest" || step.oneri) return "open";
            // an explanation: a tap after 0.3 s; a press on a piece at once (PressThrough140): the board works
            if (step.tur == "goster" || step.tur == "kural") return TapOpen130 ? "tap" : "kapi_tahta";
            return "zorunlu";   // surukle, hata, booster, booster_hedef, booster_ret
        }

        /* Every frame while playing (after the lesson's own tick). */
        void TickDead140()
        {
            if (!_qa130) return;
            string state = LockNow140(out string key);
            bool anim = state == "anim" || state == "sonuc";   // the gap counts from the end of the move and its answer
            if (_animWas140 && !anim) _animEnd140 = Time.unscaledTime;
            if (state != null && !anim && !Dead140(state)) _animEnd140 = -1;   // the player could act: no waiting gap
            _animWas140 = anim;
            Lock140 = state ?? "";
            if (state == null) return;
            if (state != "kurulus") _shownAny140 = true;
            if (key != _stepKey140 || _steps140.Count == 0)
            {
                _stepKey140 = key;
                _steps140.Add(new Step140 { Key = key });
            }
            var st = _steps140[_steps140.Count - 1];
            // a frame over 0.25 s: the game stood still whatever the step allowed ("donma", dead)
            string as140 = Time.unscaledDeltaTime > .25f && state != "anim" ? "donma" : state;
            st.By.TryGetValue(as140, out float s);
            st.By[as140] = s + Time.unscaledDeltaTime;
        }

        /* A new line showed (Text133): the gap from the end of the player's last move to it. */
        void LineShown140(string key)
        {
            if (!_qa130 || _animEnd140 < 0 || _steps140.Count == 0) return;
            float gap = Time.unscaledTime - _animEnd140;
            _animEnd140 = -1;
            var st = _steps140[_steps140.Count - 1];
            if (st.Gap < 0) st.Gap = gap;
            Debug.Log($"[qa-ev] gap140 {key} {gap.ToString("0.00", CultureInfo.InvariantCulture)}");
        }

        /* "sonuc": the obstacle's own answer to the move (a lock breaking, a tab melting, a blast, the clang of a refusal):
           part of the move's animation (plan, Codex #2), counted in its own column, not as dead. */
        static bool Dead140(string state) => state != "open" && state != "zorunlu" && state != "tap" && state != "anim" && state != "kapi_tahta" && state != "sonuc";

        void QaDead140(StringBuilder sb)
        {
            if (_steps140.Count == 0) return;
            float total = 0;
            var by = new Dictionary<string, float>();
            sb.Append(",\"dead\":{\"lock\":\"").Append(Lock140).Append("\",\"steps\":[");
            for (int i = 0; i < _steps140.Count; i++)
            {
                var st = _steps140[i];
                if (i > 0) sb.Append(',');
                sb.Append("{\"k\":\"").Append(st.Key).Append('"');
                foreach (var kv in st.By)
                {
                    sb.Append(",\"").Append(kv.Key).Append("\":").Append(kv.Value.ToString("0.00", CultureInfo.InvariantCulture));
                    if (!Dead140(kv.Key)) continue;
                    total += kv.Value;
                    by.TryGetValue(kv.Key, out float s); by[kv.Key] = s + kv.Value;
                }
                if (st.Gap >= 0) sb.Append(",\"gap\":").Append(st.Gap.ToString("0.00", CultureInfo.InvariantCulture));
                sb.Append('}');
            }
            sb.Append("],\"t\":").Append(total.ToString("0.00", CultureInfo.InvariantCulture)).Append(",\"by\":{");
            bool first = true;
            foreach (var kv in by)
            {
                if (!first) sb.Append(','); first = false;
                sb.Append('"').Append(kv.Key).Append("\":").Append(kv.Value.ToString("0.00", CultureInfo.InvariantCulture));
            }
            sb.Append("}}");
        }
    }
}
