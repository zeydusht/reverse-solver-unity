using System;

namespace ReverseSolver.Presentation
{
    /* PM_124 (QA 1, item 8): the store app starts clean. The same bundle id carried TestFlight 0.5/0.6's saves (the
       40-level set) into 1.0: 30 of sl100's levels share an id with that set, so its old wins showed as scattered open
       cards and a different count in the Collection (9/100) than on the Play button (level 5). The first start of a
       store build without the marker wipes the device's saved data once (progress, coins, boosters, name, settings)
       and writes the marker; every later start keeps everything. Bump Version only to force another clean start. */
    public static class StoreSave
    {
        public const string Key = "rs_store_save", Version = "1";

        /* true: this start wiped the old data (it was not marked). */
        public static bool Begin(Func<string, string> get, Action wipe, Action<string, string> set, Action save)
        {
            if (get(Key) == Version) return false;
            wipe();
            set(Key, Version);
            save();
            return true;
        }
    }

    /* PM_124: the first language: the phone's (Turkish: "tr", any other: "en"). */
    public static class LangDefault
    {
        public static string ForDevice(UnityEngine.SystemLanguage l) => l == UnityEngine.SystemLanguage.Turkish ? "tr" : "en";
    }
}
