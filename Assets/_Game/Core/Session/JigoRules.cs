using System;

namespace ReverseSolver.Core
{
    /* PM_130 §B3 (Zeyd: "Jigo should not talk every level; 'great, you're so good' on level 1 is silly; now and then, on
       a harder level, and real things like Toon Blast: 3 wins in a row, only 4 % of players beat this level first
       try"): Jigo's line on the win screen, only when it says something true.
         when    never on levels 1-10 (the lessons too); then at most one win in three; no pool of praise; never the
                 same rule twice running (the next rule that holds instead)
         rules   the first that holds:
           1 FirstTryRate  won first try, and the real first-try win rate <= 35 % with >= 30 players (LevelFacts)
           2 Streak        3, 5, 10 or 20 levels in a row won on the first try (only at those counts)
           3 HardClean     a hard / very hard level won first try with no jam
           4 LongFight     won after >= 3 losses on this level ("Got it on try 4")
           5 Fast          finished within the fastest 10 % of real wins, >= 30 players (LevelFacts)
           6 Milestone     level 25, 50, 75, 100 ("50 paintings saved")
       The counters live on the device (JigoState, a short string in the save). */
    public static class JigoRules
    {
        public const int None = 0, FirstTryRate = 1, Streak = 2, HardClean = 3, LongFight = 4, Fast = 5, Milestone = 6;
        public const int SilentUpTo = 10, Every = 3;
        public const double RateAtMost = .35;
        public static readonly int[] StreakMarks = { 3, 5, 10, 20 };
        public static readonly int[] Milestones = { 25, 50, 75, 100 };

        public struct Win
        {
            public int Level;           // the level's number (lv)
            public string LevelId;
            public int Version;
            public bool Hard;           // hard or very hard
            public int Attempt;         // this attempt's number on the level (1: first try)
            public int Continues;       // continues taken in this attempt (a continue is a loss already)
            public int Rewinds;         // a lesson's practice gone back (PM_130 §2.1): not a first try, not a loss
            public int Losses;          // the device's lost attempts on this level before this one (time, bomb)
            public int Jams;
            public double Seconds;      // the attempt's finishing time
        }

        /* The device's counters: first-try wins in a row, wins since Jigo last spoke, the rule he last said. */
        public sealed class State
        {
            public int Streak, WinsSinceTalk = 99, LastRule, Talks;
            public string Save() => $"{Streak},{WinsSinceTalk},{LastRule},{Talks}";
            public static State Load(string s)
            {
                var st = new State();
                if (string.IsNullOrEmpty(s)) return st;
                var p = s.Split(',');
                if (p.Length >= 4 && int.TryParse(p[0], out int a) && int.TryParse(p[1], out int b) && int.TryParse(p[2], out int c) && int.TryParse(p[3], out int d))
                { st.Streak = a; st.WinsSinceTalk = b; st.LastRule = c; st.Talks = d; }
                return st;
            }
        }

        public static bool FirstTry(Win w) => w.Attempt == 1 && w.Continues == 0 && w.Rewinds == 0;

        /* A win: the counters move on, and the rule Jigo says (None: no balloon) with its number (the percent, the
           streak, the try, the level). */
        public static int OnWin(State s, Win w, LevelFacts facts, out int number)
        {
            number = 0;
            s.Streak = FirstTry(w) ? s.Streak + 1 : 0;
            s.WinsSinceTalk++;
            if (w.Level <= SilentUpTo) return None;
            if (s.Talks > 0 && s.WinsSinceTalk < Every) return None;
            var fact = (facts ?? LevelFacts.None).For(w.LevelId, w.Version);
            for (int rule = FirstTryRate; rule <= Milestone; rule++)
            {
                if (rule == s.LastRule) continue;
                if (!Holds(rule, s, w, fact, out number)) continue;
                s.LastRule = rule; s.WinsSinceTalk = 0; s.Talks++;
                return rule;
            }
            number = 0;
            return None;
        }

        public static bool Holds(int rule, State s, Win w, LevelFacts.Fact fact, out int number)
        {
            number = 0;
            switch (rule)
            {
                case FirstTryRate:
                    if (fact == null || !FirstTry(w) || fact.FirstWinRate < 0 || fact.FirstWinRate > RateAtMost) return false;
                    number = Math.Max(1, (int)Math.Round(fact.FirstWinRate * 100));
                    return true;
                case Streak:
                    if (Array.IndexOf(StreakMarks, s.Streak) < 0) return false;
                    number = s.Streak; return true;
                case HardClean:
                    if (!w.Hard || !FirstTry(w) || w.Jams > 0) return false;
                    return true;
                case LongFight:
                    if (w.Losses < 3) return false;   // >= 3 losses before this win (a rewound practice is none)
                    number = Math.Max(w.Attempt, w.Losses + 1); return true;
                case Fast:
                    if (fact == null || fact.P10 <= 0 || w.Seconds <= 0 || w.Seconds > fact.P10) return false;
                    number = 90; return true;
                case Milestone:
                    if (Array.IndexOf(Milestones, w.Level) < 0) return false;
                    number = w.Level; return true;
            }
            return false;
        }

        /* &jigotest=N: the rule's example number (no real data behind it: the screen says "(example)"). */
        public static int Example(int rule, int level) =>
            rule == FirstTryRate ? 4 : rule == Streak ? 3 : rule == LongFight ? 4 : rule == Fast ? 90 : rule == Milestone ? (Array.IndexOf(Milestones, level) >= 0 ? level : 50) : 0;
    }
}
