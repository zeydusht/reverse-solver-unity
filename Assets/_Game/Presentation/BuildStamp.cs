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
    }
}
