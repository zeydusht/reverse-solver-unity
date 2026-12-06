using System.IO;
using System.Linq;
using NUnit.Framework;

namespace ReverseSolver.Core.Tests
{
    /* PM_117A: Model v3's six trial levels (gen1.json), played only with ?set=gen1&c=gen1. */
    public class Gen1Tests
    {
        const string Path = "Assets/_Game/Levels/gen1.json";

        [Test]
        public void SixLevelsParseWithTheirIds()
        {
            var set = LevelParser.Parse(File.ReadAllText(Path));   // the extra "note" field is ignored
            CollectionAssert.AreEqual(new[] { "GEN01", "GEN02", "GEN03", "GEN04", "GEN05", "GEN06" }, set.Levels.Select(l => l.Id).ToArray());
            for (int i = 0; i < 6; i++)
            {
                Assert.AreEqual(i + 1, set.Levels[i].Number);
                StringAssert.StartsWith("painting-", set.Levels[i].Image);
            }
        }

        [Test]
        public void EveryLevelIsSolvableAndWinnable()
        {
            foreach (var l in LevelParser.Parse(File.ReadAllText(Path)).Levels)
            {
                Assert.IsTrue(GreedySolver.Solve(l).Solved, $"{l.Id}: greedy");
                var smart = SmartPlayer.Play(l);
                Assert.That(smart.Verdict, Is.EqualTo(SmartVerdict.Won), $"{l.Id}: smart {smart}");
                // the bomb-first player's moves win in the game session (the file's stored "solution" is the Python
                // generator's geometric order and may lose to a bomb; the game does not use it outside tutorials)
                var g = new GameSession(l, 1, "gen1", new Mulberry32(1));
                foreach (var m in smart.Moves) g.TryExit(m.Piece, m.Dir);
                Assert.That(g.Outcome, Is.EqualTo(Outcome.Win), $"{l.Id}: the smart moves win");
            }
        }

        [Test]
        public void OnlyTheGen1LinkOpensItAsItsOwnCohort()
        {
            Assert.IsTrue(TelemetryMeta.P21Line("gen1"), "gen1 plays the p23 game");
            Assert.AreEqual("gen1", TelemetryMeta.CleanCohort("gen1"));
            string scene = File.ReadAllText("Assets/Scenes/Game.unity");
            string guid = File.ReadAllLines(Path + ".meta").First(s => s.StartsWith("guid:")).Substring(5).Trim();
            StringAssert.Contains("  gen1: {fileID: 4900000, guid: " + guid + ", type: 3}", scene);
            string live = File.ReadAllText("Assets/_Game/Presentation/GameRoot.Live81.cs");
            StringAssert.Contains("if (Host.Current.Query(\"set\") == \"gen1\" && gen1 != null", live);
            string guide = File.ReadAllText("Assets/_Game/Presentation/GameRoot.Guide82.cs");
            StringAssert.Contains("bool Guide82Level => _slSet && !_gen1Set && _index == 0 && !LessonsOff132;", guide);
            StringAssert.Contains("bool HintLevel84 => _slSet && !_gen1Set &&", guide);
        }
    }
}
