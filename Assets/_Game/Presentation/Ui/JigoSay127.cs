using UnityEngine;

namespace ReverseSolver.Presentation
{
    /* PM_127 §3.7 (Word Tiles'): Jigo says one line on the win screen, picked from how the level was played; the first
       rule that holds:
         1  a hard or very hard level won on the first try        "Hard level, first try!"
         2  not a single jam                                      "Not a single bump!"
         3  more than half the time left                          "Lightning fast!"
         4  won after a continue                                  "You never gave up!"
         5  otherwise one of the pool, never the same twice running
       1-3 need a win without a continue (a continue is a loss already: rule 4 says it). The lessons and level 1 always
       take rule 5. &jigosoz=0: no line (the old screen). */
    public static class JigoSay127
    {
        public static bool On = true;
        public static int ForcedRule;   // the editor's pictures (PM_127 §5): 1..5
        static int _lastPool = -1;

        static string[] Pool => new[]
        {
            Lang.T("Another painting saved!", "Bir tablo daha kurtuldu!"),
            Lang.T("The Jiggles thank you!", "Jiggle'lar sana minnettar!"),
            Lang.T("You're getting good!", "Ustalaşıyorsun!"),
            Lang.T("Great job!", "Harika iş!"),
        };

        public static int Rule(bool lesson, bool hard, int attempt, int jams, int timeLeft, int timer, int continues)
        {
            if (ForcedRule >= 1 && ForcedRule <= 5) return ForcedRule;
            if (lesson) return 5;
            if (continues == 0)
            {
                if (hard && attempt == 1) return 1;
                if (jams == 0) return 2;
                if (timer > 0 && timeLeft * 2 > timer) return 3;
            }
            if (continues > 0) return 4;
            return 5;
        }

        /* Rule 5's line from the pool (r in [0, 1)), never the last one again: its index. */
        public static int PickPool(float r)
        {
            int n = PoolSize, i = Mathf.Clamp((int)(r * n), 0, n - 1);
            if (i == _lastPool) i = (i + 1 + Mathf.Clamp((int)(r * 997) % (n - 1), 0, n - 2)) % n;
            _lastPool = i;
            return i;
        }
        public const int PoolSize = 4;

        /* The line itself, in the language of the moment (the screen lays itself out again when it changes). */
        public static string Text(int rule, int pool)
        {
            switch (rule)
            {
                case 1: return Lang.T("Hard level, first try!", "Zor bölüm, ilk denemede!");
                case 2: return Lang.T("Not a single bump!", "Hiç takılmadın!");
                case 3: return Lang.T("Lightning fast!", "Şimşek gibisin!");
                case 4: return Lang.T("You never gave up!", "Pes etmedin, helal!");
            }
            return Pool[Mathf.Clamp(pool, 0, PoolSize - 1)];
        }

        public static void ResetPool() => _lastPool = -1;
    }
}
