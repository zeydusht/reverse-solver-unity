using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;

namespace ReverseSolver.Core.Tests
{
    /* PM_MODEL_1: the blind test (kor.json, K049A-K059C, ?set=kor&c=kor) and gen3's 41-50 (gen3.json, ?set=gen3&c=gen3).
       Every level solvable and its stored solution winning by the game's rules; the ones that fail are listed (the
       levels are not changed): Logs/model1_check.txt. */
    public class ModelPreview1Tests
    {
        const string Kor = "Assets/_Game/Levels/kor.json", Gen3 = "Assets/_Game/Levels/gen3.json";
        static LevelSet Load(string path) => LevelParser.Parse(File.ReadAllText(path));   // gen3's "note" is ignored

        [Test]
        public void TheBlindSetIsFifteenLevelsRoundByRound()
        {
            var set = Load(Kor);
            var ids = set.Levels.Select(l => l.Id).ToArray();
            var slots = new[] { 49, 51, 52, 54, 59 };
            var expected = new List<string>();
            foreach (char round in "ABC") foreach (int s in slots) expected.Add($"K{s:000}{round}");
            CollectionAssert.AreEqual(expected, ids, "A, B, C rounds in the file's order");
            foreach (var l in set.Levels)
            {
                Assert.AreEqual(int.Parse(l.Id.Substring(1, 3)), l.Number, l.Id);
                Assert.IsNull(l.Lesson, l.Id); Assert.IsNull(l.BoosterIntro, l.Id); Assert.IsNull(l.Intro, l.Id);
                Assert.AreEqual(0, l.Tutorial, l.Id);
            }
            // the three versions of a slot share the board: grid, pieces and picture
            foreach (int s in slots)
            {
                var v = set.Levels.Where(l => l.Number == s).ToList();
                Assert.AreEqual(3, v.Count);
                foreach (var l in v)
                {
                    Assert.AreEqual(v[0].Width, l.Width); Assert.AreEqual(v[0].Height, l.Height);
                    Assert.AreEqual(v[0].Image, l.Image); Assert.AreEqual(v[0].Pieces.Count, l.Pieces.Count, l.Id);
                }
            }
            string raw = File.ReadAllText(Kor).ToLowerInvariant();
            foreach (var who in new[] { "claude", "chatgpt", "codex" }) StringAssert.DoesNotContain(who, raw, "the set says nothing of who made a level");
        }

        [Test]
        public void Gen3IsNineLevelsBySlot()
        {
            var set = Load(Gen3);
            CollectionAssert.AreEqual(new[] { 41, 42, 43, 44, 45, 46, 47, 48, 50 }, set.Levels.Select(l => l.Number).ToArray());
            foreach (var l in set.Levels) Assert.AreEqual($"G3S{l.Number:000}", l.Id);
            Assert.AreEqual("combo", set.Levels[0].Role); Assert.AreEqual("hard", set.Levels[3].Role); Assert.AreEqual("breather", set.Levels[8].Role);
            foreach (var l in set.Levels)
            {
                var g = new GameSession(l, 1, "gen3", new Mulberry32(1));
                foreach (var b in BoosterExt.All) Assert.IsTrue(g.IsUnlocked(b), $"{l.Id} {b}: open as on 41");
            }
        }

        [Test]
        public void EveryLevelIsSolvableAndItsSolutionWins()
        {
            var bad = new List<string>();
            var lines = new List<string>();
            foreach (var path in new[] { Kor, Gen3 })
                foreach (var l in Load(path).Levels)
                {
                    bool greedy = GreedySolver.Solve(l).Solved;
                    var g = new GameSession(l, 1, "model1", new Mulberry32(1));
                    int refused = 0;
                    foreach (var m in l.Solution) if (g.TryExit(m.Piece, m.Dir) != CommandResult.Ok) refused++;
                    bool wins = g.Outcome == Outcome.Win;
                    lines.Add($"{l.Id} greedy {greedy} solution {(wins ? "win" : g.Outcome.ToString())} refused {refused} moves {l.Solution.Count} pieces {l.Pieces.Count} bombs {l.Bombs.Count} locks {l.Nails.Count} walls {l.Sealed.Count}");
                    if (!greedy || !wins || refused > 0) bad.Add($"{l.Id}: greedy {greedy}, solution {g.Outcome}, refused {refused}");
                }
            Directory.CreateDirectory("Logs");
            File.WriteAllLines("Logs/model1_check.txt", lines);
            Assert.IsEmpty(bad, string.Join("\n", bad));
        }

        [Test]
        public void OnlyTheirLinksOpenThemOnTheirOwnSaves()
        {
            foreach (var c in new[] { "kor", "gen3" })
            {
                Assert.IsTrue(TelemetryMeta.P21Line(c), c + " plays the p23 game");
                Assert.AreEqual(c, TelemetryMeta.CleanCohort(c));
            }
            string scene = File.ReadAllText("Assets/Scenes/Game.unity");
            foreach (var (name, path) in new[] { ("kor", Kor), ("gen3", Gen3) })
            {
                string guid = File.ReadAllLines(path + ".meta").First(s => s.StartsWith("guid:")).Substring(5).Trim();
                StringAssert.Contains($"  {name}: {{fileID: 4900000, guid: {guid}, type: 3}}", scene);
            }
            string live = File.ReadAllText("Assets/_Game/Presentation/GameRoot.Live81.cs");
            StringAssert.Contains("json = gen3.text; _gen1Set = _gen2Set = _gen3SetM1 = true;", live);
            StringAssert.Contains("json = kor.text; _gen1Set = _korSetM1 = true;", live);
            StringAssert.Contains(": SetLinkM1 == \"kor\" && kor != null && !string.IsNullOrEmpty(kor.text) ? \"kor.\" : null;", live);
            string root = File.ReadAllText("Assets/_Game/Presentation/GameRoot.cs");
            StringAssert.Contains("&& !_korSetM1;   // PM_MODEL_1: kor: a loss is a retry", root);
            StringAssert.Contains(".Title(LevelTitleM1)", root);
            // the answer key never gets into the game
            Assert.IsFalse(File.Exists("Assets/_Game/Levels/ANAHTAR.json"));
            foreach (var f in Directory.GetFiles("Assets", "*", SearchOption.AllDirectories))
                StringAssert.DoesNotContain("ANAHTAR", Path.GetFileName(f));
        }
    }
}
