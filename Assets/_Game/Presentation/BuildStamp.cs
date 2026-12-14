namespace ReverseSolver.Presentation
{
    /* plays.app_version after "web-" / "ios-" (PM_MESAJ_25): where the build is published and when. Change it with
       every published build. */
    public static class BuildStamp
    {
        public const string Value = "p23-2026-11-16j";

        /* PM_139 §3 (TestFlight 13 and 14 could not be told apart: every row said ios-p23-2026-11-16j): the app's own
           version and build on iOS ("ios-1.0.0(15)": CFBundleShortVersionString and CFBundleVersion, the CI's build_no
           included); on the web the folder the page is served from ("web-p139", "web-br", "web-live"); the stamp above
           only where there is no folder (a local server's root). content_version is untouched. */
        public static string AppVersion139(bool ios, string version, string build, string url)
        {
            if (ios) return "ios-" + (string.IsNullOrEmpty(version) ? Value : version) + (string.IsNullOrEmpty(build) ? "" : "(" + build + ")");
            return "web-" + (WebFolder139(url) ?? Value);
        }

        /* The last folder of the page's address ("https://x.github.io/reverse-solver-unity/p139/?lang=tr" -> "p139"),
           letters, digits, '-', '_' and '.' only; null for none. */
        public static string WebFolder139(string url)
        {
            if (string.IsNullOrEmpty(url)) return null;
            int cut = url.IndexOfAny(new[] { '?', '#' });
            if (cut >= 0) url = url.Substring(0, cut);
            int scheme = url.IndexOf("://", System.StringComparison.Ordinal);
            if (scheme < 0) return null;
            int path = url.IndexOf('/', scheme + 3);
            if (path < 0) return null;
            string last = null;
            foreach (var part in url.Substring(path + 1).Split('/'))
                if (part.Length > 0 && !part.EndsWith(".html", System.StringComparison.OrdinalIgnoreCase)) last = part;
            if (last == null) return null;
            var sb = new System.Text.StringBuilder(last.Length);
            foreach (char c in last) if (char.IsLetterOrDigit(c) && c < 128 || c == '-' || c == '_' || c == '.') sb.Append(c);
            return sb.Length == 0 ? null : sb.Length > 40 ? sb.ToString(0, 40) : sb.ToString();
        }

        /* PM_142: oyna/ (the app on the web, WebStore142) is one fixed folder whose build changes: its rows say which build
           ("web-oyna-p142"; the page's window.rsApp.surum), letters, digits, '-', '_' and '.' only, at most 24. */
        public static string OynaVersion(string surum) => "web-oyna-" + (Clean142(surum) ?? Value);
        /* The settings' version line in oyna/ ("web p142"), where the app shows "1.0.0 (15)". */
        public static string OynaLabel(string surum) => "web " + (Clean142(surum) ?? Value);

        static string Clean142(string s)
        {
            if (string.IsNullOrEmpty(s)) return null;
            var sb = new System.Text.StringBuilder();
            foreach (char c in s) if (char.IsLetterOrDigit(c) && c < 128 || c == '-' || c == '_' || c == '.') sb.Append(c);
            return sb.Length == 0 ? null : sb.Length > 24 ? sb.ToString(0, 24) : sb.ToString();
        }
    }

    /* PM_142: the page is oyna/, the iOS store app on the web (Platform.WebHost sets it before the first scene): the
       store build's rules (AdKeys "store": no hidden test menu; the app's own levels), live/'s settings and paintings
       read as on iOS (GameRoot.Start), app_version web-oyna-<Surum>. */
    public static class WebStore142
    {
        public static bool On;
        public static string Surum = "";
    }
}
