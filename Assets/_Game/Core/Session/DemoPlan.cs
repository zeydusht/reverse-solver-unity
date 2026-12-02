using System.Collections.Generic;

namespace ReverseSolver.Core
{
    /* GOREV_DEMO (docs/GOREV_DEMO.md): the CV demo, ?demo=1 (or the demo/ folder's window.rsDefaults).
       The store game (sl100, the app's own copy) cut to its first three levels: no story film, no name gate, no
       profile question, no ads, no continue offer (no gold is spent; a loss is a retry), English unless &lang=tr.
       Every visit starts fresh (the save lives in memory; only the install id stays on the device, under "demo.").
       Rows carry cohort "demo". After level 3 the closing card: "Thanks for playing!", "Reverse Solver by Zeyd Tekin",
       LinkedIn, Play again. */
    public static class DemoPlan
    {
        public const string Cohort = "demo";
        public const int LevelCount = 3;
        public const string StorePrefix = "demo.";
        public const string DefaultLinkedIn = "https://www.linkedin.com/";

        public static bool On(string flag) => flag == "1";

        /* The link's switches the demo never takes (test play, ads, a live download, unlocks, gold, a level jump …). */
        static readonly HashSet<string> Ignored = new HashSet<string>
        {
            "c", "test", "reklam", "kaynak", "set", "lv", "unlock", "coin", "devam", "devamhayir", "bitis", "reset",
            "won", "sonraki", "intro", "dersler", "player",
        };

        /* What the game reads for a link parameter under the demo. */
        public static string Query(string name, string linkValue)
        {
            if (name == "c") return Cohort;
            if (name == "intro") return "0";   // no story film: the menu first
            if (name == "lang") return linkValue == "tr" ? "tr" : "en";
            if (Ignored.Contains(name)) return null;
            return linkValue;
        }

        /* The first three levels of the set (the whole set when it is shorter). */
        public static LevelSet Trim(LevelSet set)
        {
            if (set == null || set.Levels.Count <= LevelCount) return set;
            var first = new List<LevelData>(LevelCount);
            for (int i = 0; i < LevelCount; i++) first.Add(set.Levels[i]);
            return new LevelSet(set.Format, first);
        }

        /* The LinkedIn button's address: the page's (demo/index.html: window.rsDefaults.linkedin), only when it is a
           linkedin.com https address; otherwise LinkedIn's home. */
        public static string LinkedIn(string fromPage)
        {
            if (string.IsNullOrEmpty(fromPage) || fromPage.Length > 200) return DefaultLinkedIn;
            foreach (char ch in fromPage) if (ch <= ' ' || ch == '"' || ch == '\'' || ch == '<' || ch == '>' || ch == '\\') return DefaultLinkedIn;
            string lower = fromPage.ToLowerInvariant();
            return lower.StartsWith("https://www.linkedin.com/") || lower.StartsWith("https://linkedin.com/") ? fromPage : DefaultLinkedIn;
        }

        /* Keys that stay on the device between demo visits (under StorePrefix); everything else lives in memory. */
        public static bool Persists(string key) => key == SaveData.Key("install");
    }
}
