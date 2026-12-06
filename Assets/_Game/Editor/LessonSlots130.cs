using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using ReverseSolver.Core;
using UnityEngine;

namespace ReverseSolver.EditorTools
{
    /* PM_130 §2 (Zeyd: "every lesson a real lesson: the player must understand the obstacle and use it alone"): the
       lesson boards by rule, a seeded search over the joints and the obstacles' places, each kept only when
       LessonCheck130 passes (the show plays with the game's own picks, the practice needs the obstacle, a correct
       bot finishes, show <= 15 s and level <= 60 s at a bot's pace):
         lock    3  4x4, K1 = 3 holds another piece up, K2 = 8 (4 when the practice starts), >= 4 free pieces
         chain   7  4x5, pair 1 as PM_127 (one end free, the other closed by a piece that can leave now), pair 2 closed
                    by a piece that takes 2 moves to open; no chained cells side by side
         bomb   11  5x5, B1 left (4) with one piece in front, B2 right (7, 5 at the practice) after 2-3 pieces;
                    forgetting B2 makes it go off
         wall   21  4x5, two walled edges: the first as PM_127, behind the second a piece whose only way out comes
                    after one piece is opened
         hammer 13  4x4, a piece that takes >= 3 moves to clear; broken, 2 pieces are free
         clock  18  3x4, 0:25 on the clock
         wand   25  4x4, a quadrant where the taught use frees >= 2 pieces that would take >= 2 moves without it
       New ids (the old boards keep theirs), version 1. Timer: 3 x the correct bot's practice (1.2 s a move) and 3 s a piece, >= 45 s.
         bash Tools/unity_batch.sh method ReverseSolver.EditorTools.LessonSlots130.Make -rsOut <file>
       writes the level lines (sl100.json's one-level-a-line form); Tools/pm130_ders_tahtalari.py puts them in. */
    public static class LessonSlots130
    {
        sealed class Spec
        {
            public string Kind, Id, Image; public int Slot, W, H, Timer; public string Lesson;
        }

        static readonly Spec[] Specs =
        {
            new Spec { Kind = "lock", Id = "L130K", Slot = 3, W = 4, H = 4, Lesson = "lock" },
            new Spec { Kind = "chain", Id = "L130Z", Slot = 7, W = 4, H = 5, Lesson = "chain" },
            new Spec { Kind = "bomb", Id = "L130B", Slot = 11, W = 5, H = 5, Lesson = "bomb" },
            // PM_131 §4.5: the bomb lesson on at most 16 pieces (the old 5x5 is only made with -rsOnly L130B)
            new Spec { Kind = "bomb", Id = "L131B", Slot = 11, W = 4, H = 4, Lesson = "bomb" },
            new Spec { Kind = "chain", Id = "L131Z", Slot = 7, W = 4, H = 4, Lesson = "chain" },   // PM_131 tur 1: shorter, its chains two cells long (the scene and the box fit)
            new Spec { Kind = "wall", Id = "L130D", Slot = 21, W = 4, H = 5, Lesson = "wall" },
            new Spec { Kind = "hammer", Id = "L130C", Slot = 13, W = 4, H = 4 },
            new Spec { Kind = "clock", Id = "L130S", Slot = 18, W = 3, H = 4, Timer = 30 },
            new Spec { Kind = "wand", Id = "L130G", Slot = 25, W = 4, H = 4 },
            // PM_132 §3: after the booster a level is left (>= 8 pieces, a lock or a bomb); the player uses it alone too
            new Spec { Kind = "hammer", Id = "L132C", Slot = 13, W = 5, H = 5 },   // a bomb (6-8) closed by one piece; a lock and a second bomb
            new Spec { Kind = "clock", Id = "L132S", Slot = 18, W = 4, H = 4 },    // 16 pieces and a lock, the timer 0.8 of the bot
            new Spec { Kind = "wand", Id = "L132G", Slot = 25, W = 4, H = 4 },     // tur 1: the wand board with a lock (after the wand a level is left)
        };

        public static void Make()
        {
            string outPath = Arg("-rsOut") ?? "Builds/pm130_lessons.txt";
            string only = Arg("-rsOnly");
            var lines = new List<string>();
            foreach (var spec in Specs)
            {
                if (only != null ? !only.Split(',').Any(o => o == spec.Kind || o == spec.Id) : spec.Id == "L130B" || spec.Id.StartsWith("L132")) continue;
                try { lines.Add(Search(spec)); }
                catch (Exception e) { Debug.Log("[ders130] HATA " + e.Message); }
            }
            File.WriteAllText(outPath, string.Join("\n", lines) + "\n");
            Debug.Log($"[ders130] {lines.Count} bölüm -> {outPath}");
        }

        static string Search(Spec spec)
        {
            var fails = new Dictionary<string, int>();
            for (int seed = 1; seed < 300000; seed++)
            {
                var rng = new System.Random(seed * 7919 + spec.Slot * 130);
                var (json, why) = Candidate(spec, rng, fails);
                if (json == null) continue;
                Debug.Log($"[ders130] {spec.Kind}: tohum {seed}, {why}");
                return json;
            }
            string top = string.Join("; ", fails.OrderByDescending(kv => kv.Value).Take(6).Select(kv => $"{kv.Key} x{kv.Value}"));
            throw new Exception($"[ders130] {spec.Kind}: aday bulunamadı ({top})");
        }

        static (string, string) Candidate(Spec spec, System.Random rng, Dictionary<string, int> fails)
        {
            int W = spec.W, H = spec.H;
            var v = new int[H, W + 1];
            var h = new int[H + 1, W];
            for (int y = 0; y < H; y++) for (int x = 1; x < W; x++) v[y, x] = rng.NextDouble() < .5 ? 0 : rng.Next(2) * 2 - 1;
            for (int y = 1; y < H; y++) for (int x = 0; x < W; x++) h[y, x] = rng.NextDouble() < .5 ? 0 : rng.Next(2) * 2 - 1;
            var cells = new List<List<(int x, int y)>>();
            for (int y = 0; y < H; y++) for (int x = 0; x < W; x++) cells.Add(new List<(int, int)> { (x, y) });
            string nails = "{}", bombs = "{}", sealedJson = "{}";
            switch (spec.Kind)
            {
                case "lock":
                {
                    int a = rng.Next(W * H), b = rng.Next(W * H);
                    if (a == b) return (null, null);
                    nails = $"{{\"{a}\":3,\"{b}\":8}}";
                    break;
                }
                case "bomb":
                {
                    int ax = rng.Next(2), ay = rng.Next(H), bx = W - 2, by = 1 + rng.Next(H - 2);
                    nails = "{}";
                    bombs = $"{{\"{ay * W + ax}\":4,\"{by * W + bx}\":7}}";
                    break;
                }
                case "chain":
                {
                    var picks = Enumerable.Range(0, W * H).OrderBy(_ => rng.Next()).Take(4).ToArray();
                    (int x, int y) P(int i) => (picks[i] % W, picks[i] / W);
                    int Dist((int x, int y) p, (int x, int y) q) => Math.Abs(p.x - q.x) + Math.Abs(p.y - q.y);
                    int maxD = spec.Id == "L131Z" ? 2 : 3;
                    if (Dist(P(0), P(1)) < 2 || Dist(P(2), P(3)) < 2 || Dist(P(0), P(1)) > maxD || Dist(P(2), P(3)) > maxD) return (null, null);
                    // merge 1 into 0 and 3 into 2 (cells list is in board order: remove the higher index first)
                    var merges = new[] { (picks[0], picks[1]), (picks[2], picks[3]) };
                    var keep = new List<List<(int, int)>>();
                    var byIndex = new Dictionary<int, List<(int, int)>>();
                    for (int i = 0; i < W * H; i++) byIndex[i] = new List<(int, int)> { (i % W, i / W) };
                    foreach (var (p, q) in merges) { byIndex[Math.Min(p, q)].AddRange(byIndex[Math.Max(p, q)]); byIndex.Remove(Math.Max(p, q)); }
                    cells = byIndex.OrderBy(kv => kv.Key).Select(kv => kv.Value).ToList();
                    break;
                }
                case "hammer" when spec.Id == "L132C":
                {
                    var picks = Enumerable.Range(0, W * H).OrderBy(_ => rng.Next()).Take(3).ToArray();
                    int f1 = 6 + rng.Next(3), f2 = f1 + 2 + rng.Next(4);
                    bombs = $"{{\"{Math.Min(picks[0], picks[1])}\":{(picks[0] < picks[1] ? f1 : f2)},\"{Math.Max(picks[0], picks[1])}\":{(picks[0] < picks[1] ? f2 : f1)}}}";
                    nails = $"{{\"{picks[2]}\":{4 + rng.Next(4)}}}";
                    break;
                }
                case "wand" when spec.Id == "L132G":
                {
                    nails = $"{{\"{rng.Next(W * H)}\":{6 + rng.Next(5)}}}";
                    break;
                }
                case "clock" when spec.Id == "L132S":
                {
                    nails = $"{{\"{rng.Next(W * H)}\":{8 + rng.Next(5)}}}";
                    break;
                }
                case "wall":
                {
                    var sides = new[] { "U", "D", "L", "R" }.OrderBy(_ => rng.Next()).Take(2).ToArray();
                    string Lanes(string side) { int n = side == "U" || side == "D" ? W : H; int a = rng.Next(n - 1); return $"[{a},{a + 1}]"; }
                    sealedJson = $"{{\"{sides[0]}\":{Lanes(sides[0])},\"{sides[1]}\":{Lanes(sides[1])}}}";
                    break;
                }
            }
            // nails and bombs name pieces: in the chain board pieces are renumbered; the others are one cell a piece
            int timer = spec.Timer > 0 ? spec.Timer : 60;
            string json = Json(spec, cells, v, h, sealedJson, nails, bombs, timer, "[]");
            var level = Parse(json);
            if (!GreedySolver.Solve(new Board(level)).Solved) { Count(fails, "çözülmüyor"); return (null, null); }
            var play = SmartPlayer.Play(level);
            if (play.Verdict != SmartVerdict.Won || play.Valves > 0) { Count(fails, "akıllı oyuncu bitirmiyor"); return (null, null); }
            string solution = "[" + string.Join(",", play.Moves.Select(m => $"{{\"piece\":{m.Piece},\"dir\":\"{m.Dir}\"}}")) + "]";
            bool tight = spec.Id == "L132S";
            if (tight) timer = LessonCheck130.TightTimer(SmartPlayer.PlayFrom(new GameSession(level, 1, "lesson", new Mulberry32(1)) { ClockFreezesTime = true, TutorialMove = true }).Moves.Count);
            json = Json(spec, cells, v, h, sealedJson, nails, bombs, timer, solution);
            level = Parse(json);
            // the lock's unguided move: every choice the player can make must keep the practice good
            int choices = spec.Kind == "lock" ? W * H : 1;
            LessonCheck130 first = null;
            for (int c = 0; c < choices; c++)
            {
                var r = LessonCheck130.Run(level, spec.Kind, c);
                if (!r.Ok) { Count(fails, r.Why); return (null, null); }
                first ??= r;
            }
            if (spec.Timer <= 0 && !tight)
            {
                timer = Math.Max(45, (int)Math.Ceiling(Math.Max(3 * LessonCheck130.MoveSeconds * first.PracticeMoves, 3 * level.Pieces.Count) / 5.0) * 5);
                json = Json(spec, cells, v, h, sealedJson, nails, bombs, timer, solution);
                var again = LessonCheck130.Run(Parse(json), spec.Kind, 0);
                if (!again.Ok) { Count(fails, "süreyle: " + again.Why); return (null, null); }
            }
            return (json, $"{first.Note}; gösterme {first.ShowSeconds:0.0} sn, bölüm {first.LevelSeconds:0.0} sn, uygulama {first.PracticeMoves} hamle, süre {timer} sn");
        }

        static void Count(Dictionary<string, int> fails, string why)
        {
            string key = why ?? "?";
            int cut = key.IndexOfAny("0123456789(".ToCharArray());
            if (cut > 0) key = key.Substring(0, cut).Trim();
            fails[key] = fails.TryGetValue(key, out int n) ? n + 1 : 1;
        }

        static LevelData Parse(string json) => LevelParser.Parse("{\"format\":1,\"levels\":[" + json + "]}").Levels[0];

        static string Json(Spec spec, List<List<(int x, int y)>> cells, int[,] v, int[,] h, string sealedJson,
                           string nails, string bombs, int timer, string solution)
        {
            int W = spec.W, H = spec.H;
            var sb = new StringBuilder();
            sb.Append($"{{\"id\":\"{spec.Id}\",\"version\":1,\"lv\":{spec.Slot},\"w\":{W},\"h\":{H},\"timer\":{timer},");
            sb.Append("\"boosters\":{\"scissors\":1,\"wand\":1,\"clock\":0,\"hammer\":0},\"unlock\":{\"scissors\":6,\"hammer\":13,\"clock\":18,\"wand\":25},\"bintro\":null,");
            sb.Append("\"pieces\":[" + string.Join(",", cells.Select(p => "[" + string.Join(",", p.Select(c => $"[{c.x},{c.y}]")) + "]")) + "],");
            sb.Append("\"vEdge\":[");
            for (int y = 0; y < H; y++)
            {
                if (y > 0) sb.Append(',');
                sb.Append('[');
                for (int x = 0; x <= W; x++) { if (x > 0) sb.Append(','); sb.Append(x == 0 || x == W ? "null" : v[y, x].ToString()); }
                sb.Append(']');
            }
            sb.Append("],\"hEdge\":[");
            for (int y = 0; y <= H; y++)
            {
                if (y > 0) sb.Append(',');
                sb.Append('[');
                for (int x = 0; x < W; x++) { if (x > 0) sb.Append(','); sb.Append(y == 0 || y == H ? "null" : h[y, x].ToString()); }
                sb.Append(']');
            }
            sb.Append($"],\"sealed\":{sealedJson},\"nails\":{nails},\"bombs\":{bombs},");
            var chainCells = cells.Where(p => p.Count > 1).SelectMany(p => p).ToList();
            var colours = new List<string>();
            for (int y = 0; y < H; y++) for (int x = 0; x < W; x++) colours.Add(chainCells.Contains((x, y)) ? "1" : "0");
            sb.Append("\"colors\":[" + string.Join(",", colours) + "],");
            sb.Append("\"palette\":[\"#4fd0b0\",\"#4a5f8a\"],");
            sb.Append("\"solution\":" + solution + ",");
            string role = spec.Lesson != null ? "lesson" : "learn";
            string lesson = spec.Lesson != null ? $"\"{spec.Lesson}\"" : "null";
            sb.Append($"\"load\":0,\"open\":50,\"art\":\"PM_130\",\"intro\":null,\"image\":\"painting-{spec.Slot:00}\",\"role\":\"{role}\",\"hard\":false,\"lesson\":{lesson},\"tutorial\":0}}");
            return sb.ToString();
        }

        static string Arg(string name)
        {
            var a = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(a, name);
            return i >= 0 && i + 1 < a.Length ? a[i + 1] : null;
        }
    }
}
