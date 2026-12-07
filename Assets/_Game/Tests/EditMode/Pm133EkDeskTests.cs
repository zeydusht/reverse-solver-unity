using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using ReverseSolver.Core;
using ReverseSolver.Presentation;

namespace ReverseSolver.Core.Tests
{
    /* PM_133_EK: the desk check before a build. The wand lesson's "try it, it sticks": a piece in the wand's area that
       jams now and leaves the way it was pushed after the wand (every random seed); the clock lesson's timer starts
       with the practice time and the practice needs no jump; the bomb scene's loop ends on the bang. Writes
       docs/qa/ekip/PM_133_EK/masa.md; any KALDI fails the test. */
    public sealed class Pm133EkDeskTests
    {
        static LevelSet Sl100 => LevelParser.Parse(File.ReadAllText("Assets/_Game/Levels/sl100.json"));
        const string Table = "docs/qa/ekip/PM_133_EK/masa.md";

        [Test]
        public void TheEkPassesTheDeskCheck()
        {
            var set = Sl100;
            var rows = new List<string>();
            var fails = new List<string>();
            void Row(string lv, string what, bool ok, string detail)
            {
                rows.Add($"| {lv} | {what} | {(ok ? "geçti" : "**KALDI**")} | {detail} |");
                if (!ok) fails.Add($"{lv} {what}: {detail}");
            }

            // §1: the wand lesson (25)
            {
                var level = set.Levels[24];
                int sameDir = 0, samePiece = 0, runs = 0, left = int.MaxValue;
                string first = "";
                bool obstacle = true, ownJoint = true;
                for (uint seed = 1; seed <= 20; seed++)
                {
                    var s = new GameSession(level, 1, "lesson", new Mulberry32(seed)) { WandLessonFrees = true };
                    int q = LessonPick.WandQuadrant(s, out int freed);
                    bool found = LessonPick.WandTry(s, q, out var m);
                    if (!found) { Row("25", "değnek: 'dene' parçası bulundu", false, $"tohum {seed}, bölge {q}"); break; }
                    bool jams = !s.Probe(m.Piece, m.Dir).Exit;
                    if (seed == 1) first = $"parça {m.Piece} {m.Dir}, bölge {q} ({freed} parça açılır), şimdi {(jams ? "takılıyor" : "ÇIKIYOR")}";
                    if (!jams) { Row("25", "değnek: 'dene' hamlesi şimdi takılıyor", false, first); break; }
                    s.FreeUse = Booster.Wand;
                    s.WandWantPiece = m.Piece; s.WandWantDir = m.Dir;
                    var r = s.UseWandRegion(q);
                    runs++;
                    if (r != CommandResult.Ok) continue;
                    // Codex plan 5: the jam was the wand's to fix: one of the joints it changed is the piece's own
                    var cell = s.Level.Pieces[m.Piece][0];
                    if (!s.WandChanged.Any(j => j.vertical ? j.y == cell.Y && (j.x == cell.X || j.x == cell.X + 1) : j.x == cell.X && (j.y == cell.Y || j.y == cell.Y + 1))) ownJoint = false;
                    if (LessonPick.LeaveDir133(s, m.Piece, out _)) samePiece++;
                    if (s.Probe(m.Piece, m.Dir).Exit) sameDir++;
                    if (s.Probe(m.Piece, m.Dir).Exit) s.TryExit(m.Piece, m.Dir);
                    left = System.Math.Min(left, s.Board.PresentCount);
                    obstacle &= s.Board.PresentPieces().Any(p => s.NailAt(p) > 0 || s.FuseAt(p) > 0);
                }
                Row("25", "değnek: 'dene' parçası bölgede, şimdi takılıyor", first.Length > 0 && first.Contains("takılıyor"), first);
                Row("25", "değnek: değnekten sonra AYNI parça çıkabiliyor (20 tohum)", runs == 20 && samePiece == 20, $"{samePiece}/{runs}");
                Row("25", "değnek: aynı yöne çıkıyor (el + şerit aynı)", sameDir == runs, $"{sameDir}/{runs}");
                Row("25", "değnek: takılma değneğin değiştirdiği çıkıntıdan (parçanın kendi kenarı değişti)", ownJoint, ownJoint ? "20/20" : "bir tohumda değişmedi");
                Row("25", "değnek: o parça çıkınca bölüm sürüyor (≥ 8 parça + engel)", left >= 8 && obstacle, $"en az {left} parça, engel {(obstacle ? "var" : "YOK")}");
            }

            // §3: the clock lesson (18): the timer from the start, the practice with what is left (no jump)
            {
                var level = set.Levels[17];
                var start = new GameSession(level, 1, "lesson", new Mulberry32(1));
                int all = SmartPlayer.PlayFrom(start, 20000).Moves.Count;
                int rest = GameRoot.ClockRest133(level);
                int need = LessonCheck130.ClockPractice133(rest);
                int t0 = need + GameRoot.ClockRun133;
                double slowAll = all * LessonCheck130.SlowPace133;
                Row("18", "saat: sayaç baştan uygulama süresi + dersin akan ~6 sn'si; uygulamada eklenen yok",
                    t0 >= need && t0 - GameRoot.ClockRun133 >= GameRoot.ClockFloor133,
                    $"başlangıç {t0} sn; uygulama {rest} hamle → {need} sn");
                double slowPractice = (all - (int)(GameSession.FreezeSeconds / LessonCheck130.SlowPace133)) * LessonCheck130.SlowPace133;
                Row("18", "saat: yavaş oyuncu (2,6 sn/hamle) donmadan sonra kalanları uygulamadaki saatin 10 sn'siyle yetiştirir (en çok 4 sn eksik)",
                    slowPractice <= t0 - GameRoot.ClockRun133 + 4 + 1e-6, $"{slowPractice:0} sn iş, {t0 - GameRoot.ClockRun133} sn uygulama süresi");
                Row("18", "saat: tüm tahta bu süreyle yavaş oyuncuya yetmiyor (\"bitiremezsin\" doğru)", slowAll > t0,
                    $"{all} hamle × 2,6 = {slowAll:0} sn > {t0} sn");
            }

            // §4: the bomb scene's loop ends on the bang (the caption over the shards, 0.8 s), no empty box
            Row("11", "bomba mini sahnesi: döngünün sonu patlama anı + 'Bölüm biter!' 0,8 sn",
                System.Math.Abs(BombMini130.Loop - BombMini130.CaptionAt - .8f) < .001f && BombMini130.CaptionAt > BombMini130.BangAt,
                $"döngü {BombMini130.Loop:0.00} sn, patlama {BombMini130.BangAt:0.00}, yazı {BombMini130.CaptionAt:0.00}–{BombMini130.Loop:0.00}");

            Directory.CreateDirectory(Path.GetDirectoryName(Table));
            File.WriteAllText(Table, "# PM_133_EK masa başı kontrolü\n\n| Bölüm | Kontrol | Sonuç | Ayrıntı |\n|---|---|---|---|\n" + string.Join("\n", rows) + "\n");
            foreach (var row in rows) TestContext.WriteLine(row);
            Assert.IsEmpty(fails, string.Join("\n", fails));
        }
    }
}
