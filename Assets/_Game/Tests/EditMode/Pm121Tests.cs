using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using NUnit.Framework;

namespace ReverseSolver.Core.Tests
{
    /* PM_121: the store's content. live/ and the app's own copy (Resources/Live) are PM_82's sl100: 100 levels, every
       one solvable, every one with its own painting; a painting live/ lacks falls back to one of 1-40. */
    public class Pm121Tests
    {
        const string Sl100 = "Assets/_Game/Levels/sl100.json", Res = "Assets/Resources/Live";

        [Test]
        public void EverySl100LevelIsSolvable()
        {
            var bad = new List<string>();
            var lines = new List<string>();
            foreach (var l in LevelParser.Parse(File.ReadAllText(Sl100)).Levels)
            {
                bool ok = GreedySolver.Solve(l).Solved;
                lines.Add($"{l.Number:000} {l.Id} v{l.Version} greedy {ok}");
                if (!ok) bad.Add(l.Id);
            }
            Directory.CreateDirectory("Logs");
            File.WriteAllLines("Logs/sl100_check.txt", lines);
            Assert.AreEqual(100, lines.Count);
            Assert.IsEmpty(bad, "çözülemeyen: " + string.Join(", ", bad));
        }

        [Test]
        public void HundredPaintingsAndTheEmbeddedCopyIsWhole()
        {
            var missing = Enumerable.Range(1, 100).Where(n => !File.Exists($"Assets/Art/Paintings_v2/painting-{n:00}.jpg")).ToList();
            Assert.IsEmpty(missing, "eksik tablo: " + string.Join(", ", missing));
            // the embedded copy: its manifest's hashes are its own files
            var m = ContentManifest.Parse(File.ReadAllText($"{Res}/manifest.json"));
            StringAssert.StartsWith("sl100-", m.Version);
            foreach (var f in new[] { "levels.json", "config.json" })
                Assert.AreEqual(m.Find(f).Hash, ContentManifest.Sha256(File.ReadAllBytes($"{Res}/{f}")), f);
            Assert.AreEqual(100, m.Files.Count(f => f.Path.StartsWith("paintings/")), "the manifest names 100 paintings");
        }

        /* The English "New booster" card named the booster in Turkish (the level file's bintro title). */
        [Test]
        public void TheNewBoosterCardNamesTheBoosterInTheGamesLanguage()
        {
            bool original = ReverseSolver.Presentation.Lang.Tr;
            try
            {
                ReverseSolver.Presentation.Lang.Tr = false;
                Assert.AreEqual("New booster: Hammer", string.Format(ReverseSolver.Presentation.Texts.NewBooster, ReverseSolver.Presentation.Texts.BoosterName("hammer", "Çekiç")));
                Assert.AreEqual("Scissors", ReverseSolver.Presentation.Texts.BoosterName("scissors", "Makas"));
                ReverseSolver.Presentation.Lang.Tr = true;
                Assert.AreEqual("Yeni booster: Değnek", string.Format(ReverseSolver.Presentation.Texts.NewBooster, ReverseSolver.Presentation.Texts.BoosterName("wand", "x")));
                Assert.AreEqual("Saat", ReverseSolver.Presentation.Texts.BoosterName("clock", "x"));
            }
            finally { ReverseSolver.Presentation.Lang.Tr = original; }
        }

        [Test]
        public void AMissingPaintingFallsBackToOneOfTheFirstForty()
        {
            var m = new ContentManifest();
            for (int n = 1; n <= 40; n++) m.Files.Add(new ContentManifest.Entry { Path = $"paintings/painting-{n:00}.jpg", Hash = "x" });
            Assert.AreEqual("painting-07", ContentLoader.FallbackImage("painting-87", m));
            Assert.AreEqual("painting-40", ContentLoader.FallbackImage("painting-80", m));
            Assert.AreEqual("painting-12", ContentLoader.FallbackImage("painting-12", m));
            m.Files.Add(new ContentManifest.Entry { Path = "paintings/painting-87.jpg", Hash = "y" });
            Assert.AreEqual("painting-87", ContentLoader.FallbackImage("painting-87", m), "its own painting once published");
        }
    }
}
