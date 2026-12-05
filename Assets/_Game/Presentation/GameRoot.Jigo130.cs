using System.Collections;
using ReverseSolver.Core;
using UnityEngine;
using UnityEngine.Networking;

namespace ReverseSolver.Presentation
{
    /* PM_130 §3: Jigo's line on the win screen only when it says something true (Core.JigoRules): never on levels 1-10,
       at most one win in three, no pool of praise, never the same rule twice running. Rules 1 and 5 use real players'
       numbers only (live/level_facts.json, LevelFacts; no file or < 30 players: never). The counters (first-try streak,
       wins since Jigo spoke, his last rule) stay on the device. "Great!" stays the title; the balloon comes only with a
       rule, its numbers bold royal blue.
         &jigosoz=0      no balloon (the counters still move)
         &jigotest=1..6  that rule's balloon with an example number and "(example)" under it */
    public sealed partial class GameRoot
    {
        const string JigoKey130 = "rs_jigo130";
        LevelFacts _facts130 = LevelFacts.None;
        static bool JigoOn130 => Host.Current.Query("jigosoz") != "0";
        static int JigoTest130 => int.TryParse(Host.Current.Query("jigotest"), out int n) && n >= 1 && n <= 6 ? n : 0;
        public LevelFacts Facts130 => _facts130;

        /* live/level_facts.json, once at start (quietly nothing when it is not there). Not in the editor unless asked
           (&jigoveri=1): the editor's checks run without the network. */
        IEnumerator LoadFacts130()
        {
            if (Application.isEditor && Host.Current.Query("jigoveri") != "1") yield break;
            using (var req = UnityWebRequest.Get(Live.BaseUrl + "level_facts.json?t=" + System.DateTime.UtcNow.Ticks / 600000000))
            {
                req.timeout = 8;
                yield return req.SendWebRequest();
                if (req.result != UnityWebRequest.Result.Success) { if (Host.Debug) Debug.Log("[jigo] level_facts yok: " + req.error); yield break; }
                _facts130 = LevelFacts.Parse(req.downloadHandler.text);
                Debug.Log($"[jigo] level_facts {_facts130.Count} bolum");
            }
        }

        /* The win screen's balloon (before the view is made). */
        void Jigo130(bool preview)
        {
            P21WinView.SayText130 = null; P21WinView.SayExample130 = false;
            QaRule130 = 0; QaSay130 = "";
            if (!P21WinArt || _session == null) return;
            var lv = _session.Level;
            int rule, number;
            bool example = false;
            int forced = JigoTest130;
            if (forced > 0) { rule = forced; number = JigoRules.Example(rule, lv.Number); example = true; }
            else
            {
                if (preview) return;
                var store = Host.Current.Store;
                var state = JigoRules.State.Load(store.Get(JigoKey130));
                var win = new JigoRules.Win
                {
                    Level = lv.Number, LevelId = lv.Id, Version = lv.Version, Hard = lv.Hard,
                    Attempt = _session.Attempt, Continues = _session.Continues, Rewinds = _session.Rewinds,
                    Jams = _session.Jams, Seconds = _session.ElapsedSeconds, Losses = _save.LossesOf(lv.Id),
                };
                rule = JigoRules.OnWin(state, win, _facts130, out number);
                store.Set(JigoKey130, state.Save());
                store.Save();
                if (Host.Debug) Debug.Log($"[jigo] bolum {lv.Number} kural {rule} sayi {number} seri {state.Streak}");
                if (!JigoOn130) rule = JigoRules.None;
            }
            if (rule == JigoRules.None) return;
            P21WinView.SayText130 = Texts.JigoLine130(rule, number);
            P21WinView.SayExample130 = example;
            QaRule130 = rule; QaSay130 = P21WinView.SayText130;
        }
    }
}
