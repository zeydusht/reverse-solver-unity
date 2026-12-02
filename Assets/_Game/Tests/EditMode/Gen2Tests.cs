using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;

namespace ReverseSolver.Core.Tests
{
    /* PM_120: Model v3's 41-100 (gen2.json, G2S041-G2S100), played only with ?set=gen2&c=gen2. */
    public class Gen2Tests
    {
        const string Path = "Assets/_Game/Levels/gen2.json";
        static LevelSet Set => LevelParser.Parse(File.ReadAllText(Path));   // the extra "note" field is ignored

        [Test]
        public void SixtyLevelsInFileOrderWithTheirSlots()
        {
            var set = Set;
            Assert.AreEqual(60, set.Levels.Count);
            for (int i = 0; i < 60; i++)
            {
                var l = set.Levels[i];
                Assert.AreEqual($"G2S{41 + i:000}", l.Id);
                Assert.AreEqual(41 + i, l.Number, l.Id + " lv");
                StringAssert.StartsWith("painting-", l.Image);
                Assert.IsNull(l.Lesson, l.Id + " no lesson");
                Assert.IsNull(l.BoosterIntro, l.Id + " no booster intro");
                Assert.AreEqual(0, l.Tutorial, l.Id + " no tutorial");
                // every booster is open from 41 on (the level's own unlock levels are all below 41)
                var g = new GameSession(l, 1, "gen2", new Mulberry32(1));
                foreach (var b in BoosterExt.All) Assert.IsTrue(g.IsUnlocked(b), $"{l.Id} {b}");
            }
        }

        /* PM_120 §2: every level solvable (GreedySolver) and its stored solution wins when played by the game's rules;
           the levels that fail are listed (the level is not changed). */
        [Test]
        public void EveryLevelIsSolvableAndItsSolutionWins()
        {
            var bad = new List<string>();
            var lines = new List<string>();
            foreach (var l in Set.Levels)
            {
                bool greedy = GreedySolver.Solve(l).Solved;
                var g = new GameSession(l, 1, "gen2", new Mulberry32(1));
                int refused = 0;
                foreach (var m in l.Solution) if (g.TryExit(m.Piece, m.Dir) != CommandResult.Ok) refused++;
                bool wins = g.Outcome == Outcome.Win;
                var smart = SmartPlayer.Play(l);
                lines.Add($"{l.Id} greedy {greedy} solution {(wins ? "win" : g.Outcome.ToString())} refused {refused} moves {l.Solution.Count} smart {smart.Verdict}");
                if (!greedy || !wins || refused > 0) bad.Add($"{l.Id}: greedy {greedy}, solution {g.Outcome}, refused {refused}");
            }
            Directory.CreateDirectory("Logs");
            File.WriteAllLines("Logs/gen2_check.txt", lines);
            Assert.IsEmpty(bad, string.Join("\n", bad));
        }

        [Test]
        public void OnlyTheGen2LinkOpensItOnItsOwnSave()
        {
            Assert.IsTrue(TelemetryMeta.P21Line("gen2"), "gen2 plays the p23 game");
            Assert.AreEqual("gen2", TelemetryMeta.CleanCohort("gen2"));
            string scene = File.ReadAllText("Assets/Scenes/Game.unity");
            string guid = File.ReadAllLines(Path + ".meta").First(s => s.StartsWith("guid:")).Substring(5).Trim();
            StringAssert.Contains("  gen2: {fileID: 4900000, guid: " + guid + ", type: 3}", scene);
            string live = File.ReadAllText("Assets/_Game/Presentation/GameRoot.Live81.cs");
            StringAssert.Contains("else if (Gen2Link120 && gen2 != null", live);
            StringAssert.Contains("_gen1Set = _gen2Set = true;", live);   // no guided level, no hints
            StringAssert.Contains("Host.Current = new PrefixHost(Host.Current, prefix);", live);   // PM_MODEL_1: gen2, gen3 or kor
            StringAssert.Contains("string prefix = Gen2Link120 && gen2 != null && !string.IsNullOrEmpty(gen2.text) ? \"gen2.\"", live);
        }

        /* The gen2 save: progress, coins and boosters under "gen2." keys; the name and the browser id shared. */
        [Test]
        public void PrefixStoreKeepsTheSl100SaveApart()
        {
            var mem = new MemoryStore();
            mem.Set(SaveData.Key("player"), "ZEYD");
            mem.Set(SaveData.Key("best"), "{\"SL041\":3}");
            mem.Set(SaveData.Key("coins"), "500");
            var store = new ReverseSolver.Presentation.PrefixHost.PrefixStore(mem, "gen2.");
            Assert.AreEqual("ZEYD", store.Get(SaveData.Key("player")));
            Assert.IsNull(store.Get(SaveData.Key("best")));
            Assert.IsNull(store.Get(SaveData.Key("coins")));
            store.Set(SaveData.Key("best"), "{\"G2S041\":2}");
            store.Set("rs_boosters", "x");
            Assert.AreEqual("{\"SL041\":3}", mem.Get(SaveData.Key("best")), "sl100's progress untouched");
            Assert.AreEqual("{\"G2S041\":2}", mem.Get("gen2." + SaveData.Key("best")));
            Assert.IsNull(mem.Get("rs_boosters"));
            Assert.AreEqual("500", mem.Get(SaveData.Key("coins")));
        }
    }
}
