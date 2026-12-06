using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using ReverseSolver.Core;
using ReverseSolver.Presentation;

namespace ReverseSolver.Core.Tests
{
    /* PM_133: the desk check before a build. The booster counts (the lesson's use is free, 3 after it, no +1), the
       booster lessons' "now slide this" step (a piece the booster freed leaves; >= 8 pieces and an obstacle remain),
       the clock practice's time (from the slow bot, 2.6 s a move: the slow player needs the clock or one retry's +10 s),
       the chain disk inside the socket's safe area. Writes docs/qa/ekip/PM_133/masa.md; any KALDI fails the test. */
    public sealed class Pm133DeskTests
    {
        static LevelSet Sl100 => LevelParser.Parse(File.ReadAllText("Assets/_Game/Levels/sl100.json"));
        const string Table = "docs/qa/ekip/PM_133/masa.md";
        const float Safe = .37f;   // a cell's half minus the socket's 0.10 intrusion, minus a hair

        static bool Obstacle(GameSession s) => s.Board.PresentPieces().Any(p => s.NailAt(p) > 0 || s.FuseAt(p) > 0);
        static string Left(GameSession s) => $"{s.Board.PresentCount} parça, engel {(Obstacle(s) ? "var" : "YOK")}";

        [Test]
        public void TheLessonsPassTheDeskCheck()
        {
            var set = Sl100;
            var rows = new List<string>();
            var fails = new List<string>();
            void Row(string lv, string what, bool ok, string detail, bool must = true)
            {
                rows.Add($"| {lv} | {what} | {(ok ? "geçti" : must ? "**KALDI**" : "not")} | {detail} |");
                if (!ok && must) fails.Add($"{lv} {what}: {detail}");
            }

            // §3: the booster counts. Before (PM_132): the lesson's use free, then 3 + 1 = 4. Now: 3.
            {
                var inv = new BoosterInventory(new MemoryStore(), set.Levels[0], _ => false);
                var after = new List<string>();
                bool all3 = true;
                foreach (var b in BoosterExt.All) { inv.Complete(b); after.Add($"{b.Id()} {inv.Stock(b)}"); all3 &= inv.Stock(b) == 3; }
                string root = File.ReadAllText("Assets/_Game/Presentation/GameRoot.cs");
                bool noPlus = !root.Contains("_inventory.Grant(e.Booster, 1)") && !root.Contains("_inventory?.Grant(e.Booster, 1)");
                Row("6/13/18/25", "booster sayısı: dersten sonra 3 (önce 4: ders sonu +1 kaldırıldı)", all3 && noPlus,
                    string.Join(", ", after) + (noPlus ? "; +1 yok" : "; +1 HÂLÂ VAR"));
            }

            foreach (var (lv, kind) in new[] { (6, "scissors"), (13, "hammer"), (18, "clock"), (25, "wand") })
            {
                var level = set.Levels[lv - 1];
                var r = LessonCheck130.Run(level, kind);
                Row(lv.ToString(), $"{kind}: ders denetimi", r.Ok, r.Ok ? r.Note : r.Why);
                if (!r.Ok) continue;
                var p = r.Practice.Clone();
                switch (kind)
                {
                    case "scissors":
                    case "wand":
                    {
                        // step 4: a piece the booster freed leaves (the lesson snaps the leavers at the booster step)
                        var start = new GameSession(level, 1, "lesson", new Mulberry32(1));
                        var before = LessonPick.Leavers133(start);
                        bool found = LessonPick.FreedMove133(p, before, kind == "wand" ? p.WandFreed : null, out var m);
                        bool fresh = found && !before.Contains(m.Piece);
                        bool gone = found && p.TryExit(m.Piece, m.Dir) == CommandResult.Ok;
                        Row(lv.ToString(), $"{kind}: 4. adım \"Şimdi bunu kaydır\" açılan bir parça çıkıyor", gone && fresh,
                            found ? $"parça {m.Piece} {m.Dir} ({(fresh ? "booster açtı" : "zaten serbestti")})" : "hamle yok");
                        Row(lv.ToString(), $"{kind}: 4. adımdan sonra bölüm sürüyor (≥ 8 parça + engel)", p.Board.PresentCount >= 8 && Obstacle(p), Left(p));
                        break;
                    }
                    case "hammer":
                        // the hammer's step 4 is the bomb leaving (r.Practice is after it)
                        Row(lv.ToString(), "hammer: 4. adımdan (bomba çıktı) sonra bölüm sürüyor (≥ 8 parça + engel)", p.Board.PresentCount >= 8 && Obstacle(p), Left(p));
                        break;
                    case "clock":
                    {
                        int rest = SmartPlayer.PlayFrom(p.Clone(), 20000).Moves.Count;
                        int t = LessonCheck130.ClockPractice133(rest);
                        double slow = rest * LessonCheck130.SlowPace133, quick = rest * 1.6;
                        Row(lv.ToString(), "clock: uygulama süresi yavaş bottan (2,6 sn/hamle): saatsiz yetmez, saatle ya da +10 sn'lik tekrarla yeter",
                            slow > t && slow <= t + LessonCheck130.RetryExtra133 && slow <= t + GameSession.FreezeSeconds,
                            $"{rest} hamle; süre {t} sn; yavaş {slow:0.#} sn, saatle {t + GameSession.FreezeSeconds:0.#} sn, tekrarla {t + LessonCheck130.RetryExtra133} sn");
                        Row(lv.ToString(), "clock: normal oyuncu (1,6 sn/hamle) saatsiz yetişir", quick <= t, $"{quick:0.#} sn / {t} sn", must: false);
                        Row(lv.ToString(), "clock: uygulamada bölüm sürüyor (≥ 8 parça + engel)", p.Board.PresentCount >= 8 && Obstacle(p), Left(p));
                        break;
                    }
                }
            }

            // §5.1: the chain disk inside the socket's safe area, 10-20 % smaller, >= 36 % of the cell
            {
                float size = ChainRope.AnchorSize133, scale = size / ChainRope.AnchorArt133;
                float halfH = ChainRope.AnchorDrawnH133 * .5f * scale, halfW = ChainRope.AnchorDrawnW133 * .5f * scale;
                float mid = ChainRope.AnchorDrawnMid133 * scale - ChainRope.AnchorDrop133;   // the drawn middle above the cell's centre
                float top = halfH + mid, bottom = halfH - mid;
                float disk = ChainRope.AnchorDrawnW133 * scale, old = ChainRope.AnchorDrawnW133 / ChainRope.AnchorArt133 * .63f * 1.6f;
                Row("7/30", "zincir diski güvenli alanda (merkezden ±0,37 hücre; girinti 0,10)", top <= Safe && bottom <= Safe && halfW <= Safe,
                    $"üst {top:0.000}, alt {bottom:0.000}, yan {halfW:0.000} hücre");
                float smaller = 1 - disk / old;
                Row("7/30", "zincir diski %10-20 küçük, ≥ %36 hücre", smaller >= .10f && smaller <= .20f && disk >= .36f,
                    $"disk {disk:0.000} hücre (önce {old:0.000}), %{smaller * 100:0} küçük");
            }

            Directory.CreateDirectory(Path.GetDirectoryName(Table));
            File.WriteAllText(Table, "# PM_133 masa başı kontrolü (build'den önce)\n\n`Pm133DeskTests` yazar; KALDI varsa build yok.\n\n" +
                "| bölüm | kontrol | sonuç | ayrıntı |\n|---|---|---|---|\n" + string.Join("\n", rows) + "\n");
            Assert.IsEmpty(fails, string.Join("\n", fails));
        }
    }
}
