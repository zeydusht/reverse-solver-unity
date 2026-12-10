using System.Globalization;
using ReverseSolver.Core;
using UnityEngine;

namespace ReverseSolver.Presentation
{
    /* PM_138 §2.3 + §2.5 (the lessons' show <= 15 s, a slow player's level <= 60 s; the rule they teach unchanged):
         - the wand's "try it" step: its jam is followed by the next step's box at once ("This area is jammed! Tap the
           WAND!"), no stuck line and no 2.4 s wait in between (tutorial.json: "birlestir");
         - in the lesson a tap on the area uses the wand (the game's own OK button stays in normal play);
         - the changed tabs stay 0.3 s after their 1 s grow (was 4 s);
         - the "when" line is no tapped step: it is the practice's first line, by the wand's slot, gone at the first
           press or after 3 s, with no pulse (tutorial.json: "uygulamada");
         - the chain lesson's scene opens its tap after its jam part and 0.7 s (2.4 s, as the other scenes; it goes on
           playing).
       &linger138=, &zincirkapi138= tune; &degnekonay138=1 keeps the lesson's OK step (the old flow, for a frame). */
    public sealed partial class GameRoot
    {
        string _practiceLine138;
        Booster? _practiceLineBooster138;
        bool _practiceQuiet138;
        float _taskUntil138 = -1;
        public const float PracticeLineSeconds138 = 3f;
        // a held red (25 try, 7 try): its blinks end at 0.9 s (Contact131.Flash: u = .75 of 1.2 s), then it holds still while
        // the line reads; the line comes 1.0 s after the blinks (ZEYDIN_GOZU §3: the result played, then 1.0 s quiet)
        public const float HeldRedResult138 = .9f;

        static float Query138(string key, float fallback)
        {
            string v = Host.Current != null ? Host.Current.Query(key) : null;
            return !string.IsNullOrEmpty(v) && float.TryParse(v, NumberStyles.Float, CultureInfo.InvariantCulture, out float f) ? f : fallback;
        }
        public static float WandLinger138 => Query138("linger138", 1.3f);
        public static float ChainGate138 => Query138("zincirkapi138", 2.4f);
        /* Codex sonuc1 #3 / sonuc2 #1: the lesson's wand (it works on the area at once) does not say "then confirm" */
        bool WandHint138() => WandAuto138 && TutorialActive && _trainingUse == Booster.Wand;
        static bool WandAuto138 => Host.Current == null || Host.Current.Query("degnekonay138") != "1";

        /* The lesson's steps are read: a step "uygulamada" leaves them, its line kept for the practice. */
        void TakePracticeLine138()
        {
            _practiceLine138 = null; _practiceLineBooster138 = null; _practiceQuiet138 = false; _taskUntil138 = -1;
            foreach (var step in _tutorialSteps)
                if (step.uygulamada && TutorialScript.BoosterOf(step.booster, out var b)) { _practiceLine138 = step.metinAnahtari; _practiceLineBooster138 = b; }
            _tutorialSteps.RemoveAll(step => step.uygulamada);
        }

        /* The practice begins after a booster's lesson: its "when" line by the slot (ShowTask130, no pulse). */
        bool PracticeLine138(out string key)
        {
            key = null;
            if (_practiceLine138 == null || !_practiceLineBooster138.HasValue) return false;
            key = _practiceLine138; _practiceBooster132 = _practiceLineBooster138; _practiceQuiet138 = true;
            return true;
        }

        /* The line goes by itself after a while: the free play's first support comes after it (TickHint84). */
        void TickPracticeLine138()
        {
            if (_taskUntil138 >= 0 && Time.unscaledTime >= _taskUntil138) { _taskUntil138 = -1; DismissTask130(); }
        }

        /* The wand's area chosen in its lesson: the wand works at once (true), else the hand goes to its OK. */
        bool WandAutoUse138()
        {
            if (!WandAuto138 || _boosterView21 == null || _region21 < 0) return false;
            StartEffect21(Booster.Wand, _boosterView21.ZoneRect(_region21).center);
            return true;
        }
    }
}
