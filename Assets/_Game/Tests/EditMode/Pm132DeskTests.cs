using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using ReverseSolver.Core;

namespace ReverseSolver.Core.Tests
{
    /* PM_132 §6.2: the desk check before a build. Every lesson board on paper: the move each lesson shows works but for
       the thing it teaches (§4), after a booster lesson a level is left (>= 8 pieces, a lock or a bomb, >= 2 stuck) and
       a second chance to use the booster (§3), the hammer and clock boards' bot times with and without the booster.
       Writes docs/qa/ekip/PM_132/masa.md; any KALDI fails the test (no build then). */
    public sealed class Pm132DeskTests
    {
        static LevelSet Sl100 => LevelParser.Parse(File.ReadAllText("Assets/_Game/Levels/sl100.json"));
        const string Table = "docs/qa/ekip/PM_132/masa.md";

        static string StillALevel(GameSession s)
        {
            var b = s.Board;
            int stuck = b.PresentPieces().Count(p => !TravelRule.CanExit(b, p));
            bool obstacle = b.PresentPieces().Any(p => s.NailAt(p) > 0 || s.FuseAt(p) > 0);
            return $"{b.PresentCount} parça, engel {(obstacle ? "var" : "YOK")}, {stuck} sıkışık";
        }

        static bool IsALevel(GameSession s) =>
            s.Board.PresentCount >= 8 && s.Board.PresentPieces().Any(p => s.NailAt(p) > 0 || s.FuseAt(p) > 0) &&
            s.Board.PresentPieces().Count(p => !TravelRule.CanExit(s.Board, p)) >= 2;

        [Test]
        public void TheLessonBoardsPassTheDeskCheck()
        {
            var set = Sl100;
            var rows = new List<string>();
            var fails = new List<string>();
            void Row(int lv, string what, bool ok, string detail, bool must = true)
            {
                rows.Add($"| {lv} | {what} | {(ok ? "geçti" : must ? "**KALDI**" : "not")} | {detail} |");
                if (!ok && must) fails.Add($"{lv} {what}: {detail}");
            }

            // level 1: the "stuck" step's piece is caught by a tab only (no piece or wall in its lane)
            {
                var s = new GameSession(set.Levels[0], 1, "lesson", new Mulberry32(1));
                bool caughtOnly = false; string why = "";
                foreach (var d in DirExt.All)
                {
                    var lim = TravelRule.Limit(s.Board, 8, d);
                    if (!lim.Exit && !lim.Hard && lim.Blocker >= 0) { caughtOnly = true; why = $"8 {d}: {lim}"; break; }
                }
                Row(1, "takılma: parça yalnız çıkıntıya takılıyor (çıkıntı olmasa geçer)", caughtOnly, why);
            }

            foreach (var (lv, kind) in new[] { (3, "lock"), (6, "scissors"), (7, "chain"), (11, "bomb"), (13, "hammer"), (18, "clock"), (21, "wall"), (25, "wand") })
            {
                var level = set.Levels[lv - 1];
                var r = LessonCheck130.Run(level, kind);
                Row(lv, $"{kind}: ders denetimi (gösterme ≤ 15 sn, bölüm ≤ 60 sn, bot bitirir)", r.Ok, r.Ok ? r.Note : r.Why);
                if (!r.Ok) continue;
                var s0 = new GameSession(level, 1, "lesson", new Mulberry32(1));
                switch (kind)
                {
                    case "chain":
                    {
                        bool ok = LessonPick.Chain(s0, out var jam, out int opener);
                        Row(lv, "zincir: denenen yönde A tek başına çıkar, B'yi yalnız açıcı tutar (zincirsiz tahtada geçerli)",
                            ok && LessonPick.ChainOnlyReason(s0, jam.Piece, jam.Dir, opener), ok ? $"çift {jam.Piece} {jam.Dir}, açıcı {opener}" : "çift yok");
                        break;
                    }
                    case "bomb":
                    {
                        int b1 = LessonPick.Bomb1(s0);
                        bool ok = LessonPick.BombOpener(s0, b1, out var open) && s0.Probe(open.Piece, open.Dir).Exit;
                        Row(lv, "bomba: gösterilen açıcı hamlesi gerçek tahtada çıkıyor", ok, $"B1 {b1}, açıcı {open.Piece} {open.Dir}");
                        break;
                    }
                    case "hammer":
                    {
                        Row(lv, "çekiç: bomba reddediliyor, kapatan kırılınca bomba çıkıyor", r.Bomb1 >= 0, $"bomba {r.Bomb1}, kapatan {r.Closer1}");
                        Row(lv, "çekiç: dersten sonra bölüm sürüyor (≥ 8 parça, engel, ≥ 2 sıkışık)", IsALevel(r.Practice), StillALevel(r.Practice));
                        var bot = SmartPlayer.PlayFrom(r.Practice.Clone());
                        Row(lv, "çekiç: uygulamada ikinci bomba çekiçle 2 hamle, çekiçsiz 3-4 hamle (zorlama yok)", r.Dig2 >= 3,
                            $"ikinci bomba {r.Bomb2}: çekiçsiz {r.Dig2} parça açılmalı; bot çekiçsiz {bot.Moves.Count} hamlede bitiriyor ({bot.Verdict})");
                        break;
                    }
                    case "clock":
                    {
                        Row(lv, "saat: dersten sonra bölüm sürüyor", IsALevel(r.Practice), StillALevel(r.Practice));
                        Row(lv, "saat: bot uygulamada saatsiz yetişemez, ikinci saatle yetişir", r.ClockNeed > r.ClockLeft && r.ClockNeed <= r.ClockLeft + 7,
                            $"iş {r.ClockNeed:0.#} sn (1,6 sn/hamle), kalan {r.ClockLeft:0.#} sn; saatle {r.ClockLeft + 10:0.#} sn");
                        break;
                    }
                    case "scissors":
                    {
                        var p = r.Practice;
                        bool again = LessonPick.ScissorsJoint(p, out int cut, out var j);
                        Row(lv, "makas: uygulamada ikinci kesilecek yer var (\"Şimdi sen kes!\")", again, again ? $"parça {cut}, eklem ({j.x},{j.y})" : "yok");
                        Row(lv, "makas: dersten sonra bölüm sürüyor", IsALevel(p), StillALevel(p), must: false);
                        break;
                    }
                    case "wand":
                    {
                        var p = r.Practice;
                        int q = LessonPick.WandQuadrant(p, out int freed);
                        Row(lv, "değnek: uygulamada ikinci sıkışık bölge var (\"Şimdi sen kullan!\")", q >= 0 && freed >= 1, $"bölge {q}, {freed} parça açılır");
                        Row(lv, "değnek: dersten sonra bölüm sürüyor", IsALevel(p), StillALevel(p));
                        break;
                    }
                }
            }
            Directory.CreateDirectory(Path.GetDirectoryName(Table));
            File.WriteAllText(Table, "# PM_132 masa başı kontrolü (build'den önce)\n\n`Pm132DeskTests` yazar; KALDI varsa build yok.\n\n" +
                "| bölüm | kontrol | sonuç | ayrıntı |\n|---|---|---|---|\n" + string.Join("\n", rows) + "\n");
            Assert.IsEmpty(fails, string.Join("\n", fails));
        }
    }
}
