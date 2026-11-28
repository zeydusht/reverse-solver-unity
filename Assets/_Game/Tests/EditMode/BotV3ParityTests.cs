using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using ReverseSolver.Core.Json;
using ReverseSolver.Generation;

namespace ReverseSolver.Core.Tests
{
    /* PM_117 §2: BotV3 (C#) against Model v3's Python (Tools/model). Golden values from Tools/model/make_botv3_golden.py:
         features  5 pt1 levels x the first 20 decisions of a seeded Python bot; C# replays the same moves and must give
                   the same open pieces, the 12 candidate features and the 5 context values within 1e-6
         plans     every bomb's dig plan (beam search) on the 40 pt1 levels: the same pieces and exit count
         winrate   40 pt1 levels x 400 games: C#'s first-try win rate beside Python's (different random streams) */
    public class BotV3ParityTests
    {
        const string GoldenPath = "Assets/_Game/Tests/EditMode/Golden/botv3_golden.json";
        static JsonNode Golden => JsonReader.Parse(File.ReadAllText(GoldenPath));
        static Dictionary<string, LevelData> Pt1 => LevelParser.Parse(File.ReadAllText("Assets/_Game/Levels/redesign.json")).Levels.ToDictionary(l => l.Id);

        static JsonNode Get(JsonNode n, string k) { n.TryGet(k, out var v); return v; }

        [Test]
        public void FeaturesMatchPythonStepByStep()
        {
            var levels = Pt1;
            int states = 0;
            foreach (var lvNode in Get(Golden, "features").Items)
            {
                string id = Get(lvNode, "level").AsString;
                var lv = new BotV3Level(levels[id]);
                var s = new FastState(lv.O);
                ulong present = lv.Full;
                int last = -1;
                foreach (var stNode in Get(lvNode, "steps").Items)
                {
                    string at = $"{id} step {s.Exits}";
                    var wantPresent = Get(stNode, "present").Items.Select(x => (int)x.AsNumber).ToArray();
                    CollectionAssert.AreEqual(wantPresent, Enumerable.Range(0, lv.N).Where(p => ((present >> p) & 1) != 0).ToArray(), at + " present");
                    var st = BotV3.Features(lv, s, present, last);
                    CollectionAssert.AreEqual(Get(stNode, "opens").Items.Select(x => (int)x.AsNumber).ToArray(), st.Opens.ToArray(), at + " opens");
                    var feats = Get(stNode, "feats").Items;
                    for (int i = 0; i < st.Opens.Count; i++)
                        for (int k = 0; k < BotV3.CandFeats; k++)
                            Assert.AreEqual(feats[i][k].AsNumber, st.Feats[i][k], 1e-6, $"{at} piece {st.Opens[i]} feature {k}");
                    var ctx = Get(stNode, "ctx").Items;
                    for (int k = 0; k < 5; k++) Assert.AreEqual(ctx[k].AsNumber, st.Ctx[k], 1e-6, $"{at} {BotV3Params.CtxNames[k]}");
                    int pick = (int)Get(stNode, "pick").AsNumber;
                    s.Remove(pick); present &= ~(1UL << pick); last = pick;
                    states++;
                }
            }
            Assert.That(states, Is.GreaterThanOrEqualTo(80), "5 levels x up to 20 states");
        }

        [Test]
        public void BombPlansMatchPython()
        {
            var levels = Pt1;
            var cache = new Dictionary<string, BotV3Level>();
            int n = 0;
            foreach (var p in Get(Golden, "plans").Items)
            {
                string id = Get(p, "level").AsString;
                if (!cache.TryGetValue(id, out var lv)) cache[id] = lv = new BotV3Level(levels[id]);
                int bomb = (int)Get(p, "bomb").AsNumber;
                var want = Get(p, "plan").Items.Select(x => (int)x.AsNumber).ToArray();
                CollectionAssert.AreEqual(want, Enumerable.Range(0, lv.N).Where(q => ((lv.Plan[bomb] >> q) & 1) != 0).ToArray(), $"{id} bomb {bomb}");
                Assert.AreEqual((int)Get(p, "exits").AsNumber, lv.PlanExits[bomb], $"{id} bomb {bomb} exits");
                n++;
            }
            Assert.That(n, Is.GreaterThan(20));
        }

        /* Per level the two runs differ by chance (400 games each: ~3.5 points standard error of the difference), so a
           level may stray past 5 points by luck alone; the checks are on what a wrong port would move: the mean gap,
           the mean absolute gap and no level beyond 4 standard errors. */
        [Test]
        public void WinRatesMatchPythonOn40Levels()
        {
            var par = BotV3Params.Load();
            var levels = Pt1;
            var gaps = new List<double>();
            var lines = new List<string>();
            int games = (int)Get(Golden, "games").AsNumber;
            foreach (var w in Get(Golden, "winrate").Items)
            {
                string id = Get(w, "level").AsString;
                double py = Get(w, "win").AsNumber;
                var r = BotV3.Simulate(new BotV3Level(levels[id]), par, games, seed: 1);
                double gap = r.Win - py;
                double se = Math.Sqrt(Math.Max(py * (1 - py), 0.01) * 2.0 / games);
                lines.Add($"{id} python {py * 100:0.0} csharp {r.Win * 100:0.0} gap {gap * 100:+0.0;-0.0}");
                Assert.That(Math.Abs(gap), Is.LessThanOrEqualTo(4 * se + 1e-9), $"{id}: python {py:0.000} c# {r.Win:0.000}");
                gaps.Add(gap);
            }
            File.WriteAllLines("Logs/botv3_parity.txt", lines);
            Assert.AreEqual(40, gaps.Count);
            Assert.That(Math.Abs(gaps.Average()), Is.LessThanOrEqualTo(0.02), "mean gap");
            Assert.That(gaps.Average(Math.Abs), Is.LessThanOrEqualTo(0.05), "mean absolute gap");
        }
    }
}
