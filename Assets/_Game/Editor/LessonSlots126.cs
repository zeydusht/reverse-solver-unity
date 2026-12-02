using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using ReverseSolver.Core;
using UnityEngine;

namespace ReverseSolver.EditorTools
{
    /* PM_126 §6 (Zeyd on level 7: "41 pieces, far too long, a player will not get it"): the lesson slots small, with
       no difficulty beyond the lesson. sl100's lock (3, S43: 20 pieces) and bomb (11, S46: 16) are already small; the
       chain (7, Z24: 41) and the wall (21, Z21: 42) become 4 x 4 boards (16 cells) found by a seeded search over the
       joints, each checked by GreedySolver and by what its lesson needs (GameRoot.Lesson126):
         chain   one chained pair (two cells apart); in some direction one end is free and the other is stopped by a
                 single piece that can leave at once; that piece gone, the pair leaves the same way
         wall    one sealed side (two lanes); a piece on it that the wall alone stops, and that can leave another way
       Both: 3-6 pieces free on the first move, and the board still solves after the lesson's moves.
         bash Tools/unity_batch.sh method ReverseSolver.EditorTools.LessonSlots126.Make -rsOut <file>
       writes the two level lines (sl100.json's one-level-a-line form) to <file>; Tools/pm126_ders_slotlari.py puts
       them into sl100.json. */
    public static class LessonSlots126
    {
        const int W = 4, H = 4;

        public static void Make()
        {
            string outPath = Arg("-rsOut") ?? "Builds/pm126_lessons.txt";
            var lines = new List<string>();
            lines.Add(Search("chain", 7, "L126C", "painting-07", new[] { "#4fd0b0", "#4a5f8a" }));
            lines.Add(Search("wall", 21, "L126W", "painting-21", new[] { "#e34a3c", "#42607a" }));
            File.WriteAllText(outPath, string.Join("\n", lines) + "\n");
            Debug.Log($"[ders126] {lines.Count} bölüm -> {outPath}");
        }

        /* PM_127 §3.1: the chain lesson again, by its new rules:
             A  one end of the pair, with a free way out in exactly one direction d (right, else left)
             B  the other end, lower; its way out in d is stopped by exactly one piece C, and C can leave now
             C  gone, the pair leaves the way d
             A, B and C in the lower half, near each other (the box fits above them); the greedy solver solves it;
             after the lesson (C and the pair out) at least 3 pieces are free.
           bash Tools/unity_batch.sh method ReverseSolver.EditorTools.LessonSlots126.MakeChain127 -rsOut <file> */
        public static void MakeChain127()
        {
            string outPath = Arg("-rsOut") ?? "Builds/pm127_chain.txt";
            foreach (var want in new[] { Dir.R, Dir.L })
                for (uint seed = 1; seed < 400000; seed++)
                {
                    var rng = new System.Random((int)seed * 7919 + 127);
                    var (json, why) = Chain127(rng, want);
                    if (json == null) continue;
                    Debug.Log($"[ders127] zincir: tohum {seed}, {why}");
                    File.WriteAllText(outPath, json + "\n");
                    return;
                }
            throw new Exception("[ders127] zincir: aday bulunamadı");
        }

        static (string json, string why) Chain127(System.Random rng, Dir d)
        {
            var v = new int[H, W + 1];
            var h = new int[H + 1, W];
            for (int y = 0; y < H; y++) for (int x = 1; x < W; x++) v[y, x] = rng.NextDouble() < .5 ? 0 : rng.Next(2) * 2 - 1;
            for (int y = 1; y < H; y++) for (int x = 0; x < W; x++) h[y, x] = rng.NextDouble() < .5 ? 0 : rng.Next(2) * 2 - 1;
            var cells = new List<List<(int x, int y)>>();
            for (int y = 0; y < H; y++) for (int x = 0; x < W; x++) cells.Add(new List<(int, int)> { (x, y) });
            int ax = rng.Next(W), bx = rng.Next(W);
            if (ax == bx) return (null, null);
            int a = 2 * W + ax, b = 3 * W + bx;          // A on row 2, B under it on row 3
            cells[a].Add(cells[b][0]);
            cells.RemoveAt(b);
            string json = Json("L126C", 7, cells, v, h, "{}", new[] { "#4fd0b0", "#4a5f8a" }, "painting-07", "chain", null);
            var level = LevelParser.Parse("{\"format\":1,\"levels\":[" + json + "]}").Levels[0];
            var board = new Board(level);
            int pair = Enumerable.Range(0, level.Pieces.Count).First(p => level.Pieces[p].Length > 1);
            var A = new Cell(ax, 2); var B = new Cell(bx, 3);
            // A alone: a free way to the edge in d only
            bool Clear(Cell from, Dir dir)
            {
                for (var n = from.Step(dir); level.OnBoard(n); n = n.Step(dir)) { int q = board.PieceAt(n); if (q >= 0 && q != pair) return false; }
                return true;
            }
            if (!Clear(A, d) || DirExt.All.Count(dir => Clear(A, dir)) != 1) return (null, null);
            // B's way in d: exactly one piece, C, which can leave now
            var inLane = new List<int>();
            for (var n = B.Step(d); level.OnBoard(n); n = n.Step(d)) { int q = board.PieceAt(n); if (q >= 0 && q != pair && !inLane.Contains(q)) inLane.Add(q); }
            if (inLane.Count != 1) return (null, null);
            int c = inLane[0];
            if (level.Pieces[c].Length > 1 || !TravelRule.CanExit(board, c)) return (null, null);
            var lim = TravelRule.Limit(board, pair, d);
            if (lim.Exit || lim.Blocker != c) return (null, null);
            var after = board.Clone(); after.Remove(c);
            if (!TravelRule.Limit(after, pair, d).Exit) return (null, null);
            after.Remove(pair);
            if (!GreedySolver.Solve(after).Solved || TravelRule.FreePieces(after).Count < 3) return (null, null);
            var solve = GreedySolver.Solve(board);
            if (!solve.Solved) return (null, null);
            int free = TravelRule.FreePieces(board).Count;
            if (free < 3 || free > 6) return (null, null);
            var b2 = new Board(level);
            var moves = new List<string>();
            foreach (int p in solve.Order) { moves.Add($"{{\"piece\":{p},\"dir\":\"{TravelRule.ExitDirs(b2, p)[0]}\"}}"); b2.Remove(p); }
            json = Json("L126C", 7, cells, v, h, "{}", new[] { "#4fd0b0", "#4a5f8a" }, "painting-07", "chain", "[" + string.Join(",", moves) + "]")
                .Replace("\"version\":1,", "\"version\":2,");
            return (json, $"A {A}, B {B}, C {c} ({level.Pieces[c][0]}), yön {d}, {free} serbest, dersten sonra {TravelRule.FreePieces(after).Count} serbest");
        }

        static string Search(string lesson, int slot, string id, string image, string[] palette)
        {
            for (uint seed = 1; seed < 200000; seed++)
            {
                var rng = new System.Random((int)seed * 7919 + slot);
                var (json, why) = Candidate(lesson, slot, id, image, palette, rng);
                if (json == null) continue;
                Debug.Log($"[ders126] {lesson}: tohum {seed}, {why}");
                return json;
            }
            throw new Exception("[ders126] " + lesson + ": aday bulunamadı");
        }

        static (string json, string why) Candidate(string lesson, int slot, string id, string image, string[] palette, System.Random rng)
        {
            // joints: about half the inner seams interlocked, the rest flat
            var v = new int[H, W + 1];
            var h = new int[H + 1, W];
            for (int y = 0; y < H; y++) for (int x = 1; x < W; x++) v[y, x] = rng.NextDouble() < .5 ? 0 : rng.Next(2) * 2 - 1;
            for (int y = 1; y < H; y++) for (int x = 0; x < W; x++) h[y, x] = rng.NextDouble() < .5 ? 0 : rng.Next(2) * 2 - 1;
            var cells = new List<List<(int x, int y)>>();
            for (int y = 0; y < H; y++) for (int x = 0; x < W; x++) cells.Add(new List<(int, int)> { (x, y) });
            string sealedJson = "{}";
            if (lesson == "chain")
            {
                // a pair two or more cells apart, in another row
                int a = rng.Next(16), b = rng.Next(16);
                var (ax, ay) = cells[a][0]; var (bx, by) = cells[b][0];
                if (a == b || Math.Abs(ax - bx) + Math.Abs(ay - by) < 2 || ay == by) return (null, null);
                cells[Math.Min(a, b)].Add(cells[Math.Max(a, b)][0]);
                cells.RemoveAt(Math.Max(a, b));
            }
            else
            {
                string side = new[] { "U", "D", "L", "R" }[rng.Next(4)];
                int lane = rng.Next(W - 1);
                sealedJson = $"{{\"{side}\":[{lane},{lane + 1}]}}";
            }
            string json = Json(id, slot, cells, v, h, sealedJson, palette, image, lesson, null);
            var level = LevelParser.Parse("{\"format\":1,\"levels\":[" + json + "]}").Levels[0];
            var board = new Board(level);
            var solve = GreedySolver.Solve(board);
            if (!solve.Solved) return (null, null);
            int free = TravelRule.FreePieces(board).Count;
            if (free < 3 || free > 6) return (null, null);
            string why;
            if (lesson == "chain")
            {
                int pair = Enumerable.Range(0, level.Pieces.Count).First(p => level.Pieces[p].Length > 1);
                bool found = false; why = null;
                foreach (var d in DirExt.All)
                {
                    var lim = TravelRule.Limit(board, pair, d);
                    if (lim.Exit || lim.Hard || lim.Blocker < 0 || lim.Cells != 0) continue;
                    int x = lim.Blocker;
                    if (level.Pieces[x].Length > 1 || !TravelRule.CanExit(board, x)) continue;
                    // the other end is free that way: nothing of another piece in its lane
                    var cellsP = level.Pieces[pair];
                    bool oneFree = cellsP.Any(c => { var n = c.Step(d); return !level.OnBoard(n) || board.PieceAt(n) == pair; });
                    if (!oneFree) continue;
                    var after = board.Clone(); after.Remove(x);
                    if (!TravelRule.Limit(after, pair, d).Exit) continue;
                    after.Remove(pair);
                    if (!GreedySolver.Solve(after).Solved) continue;
                    found = true; why = $"çift {pair} {d} yönünde {x} engelliyor, {free} serbest parça";
                    break;
                }
                if (!found) return (null, null);
            }
            else
            {
                bool found = false; why = null;
                foreach (var kv in level.Sealed)
                {
                    var d = kv.Key;
                    for (int p = 0; p < level.Pieces.Count && !found; p++)
                    {
                        var c = level.Pieces[p][0];
                        bool onSide = d == Dir.U ? c.Y == 0 : d == Dir.D ? c.Y == H - 1 : d == Dir.L ? c.X == 0 : c.X == W - 1;
                        int lane = d.IsVertical() ? c.X : c.Y;
                        if (!onSide || Array.IndexOf(kv.Value, lane) < 0) continue;
                        var lim = TravelRule.Limit(board, p, d);
                        if (lim.Exit || !lim.Hard || lim.Blocker >= 0) continue;
                        var other = TravelRule.ExitDirs(board, p);
                        if (other.Count == 0) continue;
                        var after = board.Clone(); after.Remove(p);
                        if (!GreedySolver.Solve(after).Solved) continue;
                        found = true; why = $"parça {p} {d} duvarına takılıyor, {other[0]} yönünden çıkıyor; {free} serbest parça";
                    }
                }
                if (!found) return (null, null);
            }
            // the solution: the greedy order, each piece its first way out at that point
            var b2 = new Board(level);
            var moves = new List<string>();
            foreach (int p in solve.Order) { moves.Add($"{{\"piece\":{p},\"dir\":\"{TravelRule.ExitDirs(b2, p)[0]}\"}}"); b2.Remove(p); }
            return (Json(id, slot, cells, v, h, sealedJson, palette, image, lesson, "[" + string.Join(",", moves) + "]"), why);
        }

        static string Json(string id, int slot, List<List<(int x, int y)>> cells, int[,] v, int[,] h, string sealedJson,
                           string[] palette, string image, string lesson, string solution)
        {
            var sb = new StringBuilder();
            sb.Append($"{{\"id\":\"{id}\",\"version\":1,\"lv\":{slot},\"w\":{W},\"h\":{H},\"timer\":90,");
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
            sb.Append($"],\"sealed\":{sealedJson},\"nails\":{{}},\"bombs\":{{}},");
            // colours per cell (row by row): the chained pair's cells in the second colour
            var chainCells = cells.Where(p => p.Count > 1).SelectMany(p => p).ToList();
            var colours = new List<string>();
            for (int y = 0; y < H; y++) for (int x = 0; x < W; x++) colours.Add(chainCells.Contains((x, y)) ? "1" : "0");
            sb.Append("\"colors\":[" + string.Join(",", colours) + "],");
            sb.Append($"\"palette\":[\"{palette[0]}\",\"{palette[1]}\"],");
            sb.Append("\"solution\":" + (solution ?? "[]") + ",");
            sb.Append($"\"load\":0,\"open\":50,\"art\":\"PM_126\",\"intro\":null,\"image\":\"{image}\",\"role\":\"lesson\",\"hard\":false,\"lesson\":\"{lesson}\",\"tutorial\":0}}");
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
