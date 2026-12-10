using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using NUnit.Framework;
using ReverseSolver.Core;
using ReverseSolver.Presentation;
using UnityEngine;

namespace ReverseSolver.Tests
{
    /* PM_139: the chain one unbroken line from anchor to anchor, under every mark the player reads (§1, §2). */
    public class Pm139Tests
    {
        const float DrawnFrac = 101f / 128f;   // chain-link art: its ring drawn from 14 to 115 of its 128 px
        public const float MinCover = .95f, MaxGapCells = .08f;

        struct Mark { public Renderer R; public string What; }

        static List<Mark> Marks(BoardView b)
        {
            var list = new List<Mark>();
            foreach (var rope in b.Ropes139.Values)
                if (rope != null)
                    for (int i = 0; i < 2; i++)
                    {
                        var a = rope.Anchor139(i);
                        if (a != null) foreach (var r in a.GetComponentsInChildren<Renderer>(true)) list.Add(new Mark { R = r, What = "rozet" });
                    }
            foreach (var n in b.Nails139.Values) foreach (var r in n.Root.GetComponentsInChildren<Renderer>(true)) list.Add(new Mark { R = r, What = "kilit" });
            foreach (var m in b.Bombs139.Values) foreach (var r in m.Root.GetComponentsInChildren<Renderer>(true)) list.Add(new Mark { R = r, What = "bomba" });
            return list;   // the walls: by their own rectangles (WallHits), not their renderers' boxes (a shadow's blur reaches 8 px in)
        }

        /* The walls' strips in world space (each its own rectangle, no shadow). */
        static List<Rect> WallsWorld(BoardView b)
        {
            var list = new List<Rect>();
            foreach (var r in b.WallRects139)
            {
                Vector2 p = b.transform.TransformPoint(Draw.W(r.min)), q = b.transform.TransformPoint(Draw.W(r.max));
                list.Add(Rect.MinMaxRect(Mathf.Min(p.x, q.x), Mathf.Min(p.y, q.y), Mathf.Max(p.x, q.x), Mathf.Max(p.y, q.y)));
            }
            return list;
        }

        /* A link's drawn ring (its turned rectangle) against a wall's strip (separating axes), .5 px of give. */
        static bool WallHits(SpriteRenderer l, Rect wall)
        {
            var c = (Vector2)l.transform.position;
            var ax = (Vector2)l.transform.right.normalized; var ay = new Vector2(-ax.y, ax.x);
            float hx = DrawnFrac * l.sprite.bounds.size.x * Mathf.Abs(l.transform.lossyScale.x) / 2, hy = l.sprite.bounds.size.y * Mathf.Abs(l.transform.lossyScale.y) / 2;
            wall = Rect.MinMaxRect(wall.xMin + .5f, wall.yMin + .5f, wall.xMax - .5f, wall.yMax - .5f);
            var wc = wall.center; var wh = wall.size / 2;
            foreach (var axis in new[] { Vector2.right, Vector2.up, ax, ay })
            {
                float rl = hx * Mathf.Abs(Vector2.Dot(ax, axis)) + hy * Mathf.Abs(Vector2.Dot(ay, axis));
                float rw = wh.x * Mathf.Abs(axis.x) + wh.y * Mathf.Abs(axis.y);
                if (Mathf.Abs(Vector2.Dot(c - wc, axis)) > rl + rw) return false;
            }
            return true;
        }

        static bool Overlaps(Bounds a, Bounds b) =>
            a.min.x < b.max.x && b.min.x < a.max.x && a.min.y < b.max.y && b.min.y < a.max.y && a.size.x > 0 && b.size.x > 0;

        static Vector2[] Path(ChainRope rope, out float[] cum)
        {
            int n = rope.Nodes139;
            var pts = new Vector2[n]; cum = new float[n];
            for (int i = 0; i < n; i++) { pts[i] = rope.Node139(i); if (i > 0) cum[i] = cum[i - 1] + Vector2.Distance(pts[i - 1], pts[i]); }
            return pts;
        }

        static float Project(Vector2[] pts, float[] cum, Vector2 p)
        {
            float best = float.MaxValue, at = 0;
            for (int i = 0; i + 1 < pts.Length; i++)
            {
                var d = pts[i + 1] - pts[i];
                float t = d.sqrMagnitude < 1e-8f ? 0 : Mathf.Clamp01(Vector2.Dot(p - pts[i], d) / d.sqrMagnitude);
                float dist = (pts[i] + d * t - p).sqrMagnitude;
                if (dist < best) { best = dist; at = cum[i] + t * (cum[i + 1] - cum[i]); }
            }
            return at;
        }

        /* The part of segment a-b inside the box (Liang-Barsky), as 0..1 along it. */
        static bool Clip(Vector2 a, Vector2 b, Bounds box, out float t0, out float t1)
        {
            t0 = 0; t1 = 1;
            var d = b - a;
            float[] p = { -d.x, d.x, -d.y, d.y };
            float[] q = { a.x - box.min.x, box.max.x - a.x, a.y - box.min.y, box.max.y - a.y };
            for (int i = 0; i < 4; i++)
            {
                if (Mathf.Abs(p[i]) < 1e-9f) { if (q[i] < 0) return false; continue; }
                float r = q[i] / p[i];
                if (p[i] < 0) t0 = Mathf.Max(t0, r); else t1 = Mathf.Min(t1, r);
                if (t0 > t1) return false;
            }
            return true;
        }

        static bool In(List<(float a, float b)> spans, float s)
        {
            foreach (var (a, b) in spans) if (s >= a && s <= b) return true;
            return false;
        }

        /* The share of the rope's path (outside the marks) that a seen link covers, and its longest seen gap (cells). */
        public static (float cover, float gap) Coverage(ChainRope rope, IEnumerable<Renderer> marks, float cellWorld)
        {
            var pts = Path(rope, out var cum);
            float length = cum.Length > 0 ? cum[cum.Length - 1] : 0;
            if (length < 1e-4f) return (1, 0);
            float refY = 0;
            foreach (var l in rope.Links139) refY = Mathf.Max(refY, Mathf.Abs(l.transform.localScale.y));
            var covered = new List<(float, float)>();
            foreach (var l in rope.Links139)
            {
                if (l == null || !l.enabled || !l.gameObject.activeInHierarchy || l.color.a < .99f || Mathf.Abs(l.transform.localScale.y) < refY * .99f) continue;
                float s = Project(pts, cum, l.transform.position);
                float half = DrawnFrac * l.sprite.bounds.size.x * Mathf.Abs(l.transform.lossyScale.x) / 2;
                covered.Add((s - half, s + half));
            }
            var excluded = new List<(float, float)>();
            foreach (var m in marks)
            {
                var box = m.bounds;
                if (box.size.x <= 0 || box.size.y <= 0) continue;
                for (int i = 0; i + 1 < pts.Length; i++)
                    if (Clip(pts[i], pts[i + 1], box, out float t0, out float t1))
                    {
                        float d = cum[i + 1] - cum[i];
                        excluded.Add((cum[i] + t0 * d, cum[i] + t1 * d));
                    }
            }
            const int K = 2000;
            int seen = 0, hit = 0, run = 0, worst = 0;
            for (int k = 0; k < K; k++)
            {
                float s = (k + .5f) / K * length;
                if (In(excluded, s)) { run = 0; continue; }
                seen++;
                if (In(covered, s)) { hit++; run = 0; }
                else { run++; worst = Mathf.Max(worst, run); }
            }
            return (seen == 0 ? 1 : (float)hit / seen, worst * length / K / cellWorld);
        }

        static bool Cross(Vector2 p1, Vector2 p2, Vector2 p3, Vector2 p4)
        {
            float D(Vector2 a, Vector2 b, Vector2 c) => (c.x - a.x) * (b.y - a.y) - (c.y - a.y) * (b.x - a.x);
            return D(p3, p4, p1) * D(p3, p4, p2) < 0 && D(p1, p2, p3) * D(p1, p2, p4) < 0;
        }

        static bool PathHits(Vector2[] pts, Transform root)
        {
            foreach (var r in root.GetComponentsInChildren<SpriteRenderer>())
                for (int s = 0; s + 1 < pts.Length; s++) if (Clip(pts[s], pts[s + 1], r.bounds, out _, out _)) return true;
            return false;
        }

        static void Step(ChainRope rope, int frames) { for (int i = 0; i < frames; i++) rope.Advance139(1 / 60f); }

        [Test]
        public void EveryChainIsWholeAndUnderEveryMark()
        {
            var set = LevelParser.Parse(File.ReadAllText("Assets/_Game/Levels/sl100.json"));
            bool art = Art.On; char colour = Dive75.Color116;
            var fails = new List<string>();
            var crossing = new List<string>(); var overMarks = new List<string>();
            int levels = 0, ropes = 0, checks = 0, wallTouches = 0;
            float worstCover = 1, worstGap = 0; string worstAt = "";
            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true;   // the lock's number: TMP's outline asks renderer.material in edit mode
            try
            {
                Art.On = true; Dive75.Color116 = 'c';
                foreach (var level in set.Levels.Where(l => l.Pieces.Any(p => p.Length > 1)))
                {
                    var root = new GameObject("pm139 test").transform;
                    try
                    {
                        var session = new GameSession(level, 1, "test", new Mulberry32(1));
                        var b = BoardView.Create(root, session, 40, Vector2.zero);
                        float cellWorld = 40 * Mathf.Abs(root.lossyScale.x);
                        levels++;
                        void Check(string when)
                        {
                            var marks = Marks(b);
                            var walls = WallsWorld(b);
                            var markRenderers = marks.Select(m => m.R).ToList();
                            foreach (var kv in b.Ropes139)
                            {
                                var rope = kv.Value;
                                if (rope == null) continue;
                                checks++;
                                var (cover, gap) = Coverage(rope, markRenderers, cellWorld);
                                if (cover < worstCover) { worstCover = cover; worstAt = $"{level.Number} {when}"; }
                                worstGap = Mathf.Max(worstGap, gap);
                                if (cover < MinCover || gap > MaxGapCells) fails.Add($"{level.Number} parça {kv.Key} {when}: kapsam {cover:P1}, boşluk {gap:0.00} hücre");
                                foreach (var l in rope.Links139.Concat(rope.Rims139))
                                {
                                    // a flying pair's rope crosses a walled lane between its two: the wall over it
                                    if (l != null && l.enabled && l.color.a > .01f)
                                        foreach (var w in walls)
                                            if (WallHits(l, w))
                                            {
                                                wallTouches++;
                                                if (l.sortingOrder >= BoardView.WallOrder - 1) fails.Add($"{level.Number} parça {kv.Key} {when}: halka ({l.sortingOrder}) duvarın üstünde");
                                            }
                                    foreach (var m in marks)
                                    {
                                        if (!Overlaps(l.bounds, m.R.bounds)) continue;
                                        if (l.sortingLayerID != m.R.sortingLayerID || l.sortingOrder >= m.R.sortingOrder)
                                            fails.Add($"{level.Number} parça {kv.Key} {when}: halka ({l.sortingOrder}) {m.What} ({m.R.sortingOrder}) üstünde");
                                    }
                                }
                            }
                        }

                        // the first frame; the paths for the report's lists; crossing chains: their orders apart
                        Check("ilk kare");
                        var all = b.Ropes139.Where(kv => kv.Value != null).ToList();
                        ropes += all.Count;
                        for (int i = 0; i < all.Count; i++)
                        {
                            var pi = Path(all[i].Value, out _);
                            foreach (var n in b.Nails139) if (PathHits(pi, n.Value.Root)) overMarks.Add($"{level.Number}: zincir (parça {all[i].Key}) kilit (parça {n.Key}{(n.Key == all[i].Key ? ", kendi kilidi" : "")}) üstünden");
                            foreach (var n in b.Bombs139) if (PathHits(pi, n.Value.Root)) overMarks.Add($"{level.Number}: zincir (parça {all[i].Key}) bomba (parça {n.Key}{(n.Key == all[i].Key ? ", kendi bombası" : "")}) üstünden");
                            for (int j = i + 1; j < all.Count; j++)
                            {
                                var pj = Path(all[j].Value, out _);
                                bool x = false;
                                for (int s = 0; s + 1 < pi.Length && !x; s++)
                                    for (int t = 0; t + 1 < pj.Length && !x; t++) x = Cross(pi[s], pi[s + 1], pj[t], pj[t + 1]);
                                if (!x) continue;
                                crossing.Add($"{level.Number}: parça {all[i].Key} × parça {all[j].Key}");
                                var a = all[i].Value; var c = all[j].Value;
                                int aMin = a.Rims139.Concat(a.Links139).Min(r => r.sortingOrder), aMax = a.Links139.Max(r => r.sortingOrder);
                                int cMin = c.Rims139.Concat(c.Links139).Min(r => r.sortingOrder), cMax = c.Links139.Max(r => r.sortingOrder);
                                if (!(aMin > cMax || cMin > aMax)) fails.Add($"{level.Number}: kesişen zincirlerin sırası karışık ({aMin}-{aMax} / {cMin}-{cMax})");
                            }
                        }

                        // each chained pair: taken by the finger, jammed (a nudge and back), let go, flown out
                        foreach (var kv in all)
                        {
                            int p = kv.Key; var rope = kv.Value; var pv = b.PieceViewOf(p);
                            b.Lift139(p); Step(rope, 6);
                            Check("sürüklerken");
                            // every chain keeps its own place: over the lifted piece, crossing ones in their fixed order
                            foreach (var o in all)
                                if (o.Value.LinkOrder != o.Value.RestLink139 || o.Value.AnchorOrder != o.Value.RestAnchor139)
                                    fails.Add($"{level.Number} parça {p} sürüklerken: zincir {o.Key} sırası {o.Value.LinkOrder}/{o.Value.AnchorOrder}, beklenen {o.Value.RestLink139}/{o.Value.RestAnchor139}");
                            if (pv.SortingOrder + BoardView.PieceStride - 1 >= rope.LinkOrder - 1) fails.Add($"{level.Number} parça {p}: kaldırılan parça ({pv.SortingOrder}) zincirin üstünde");
                            var dir = new[] { Dir.U, Dir.R, Dir.D, Dir.L }.FirstOrDefault(d => TravelRule.Limit(session.Board, p, d).Exit);
                            var axis = new Vector2(dir.Dx(), dir.Dy());
                            for (int f = 1; f <= 12; f++)
                            {
                                pv.SetOffset(axis * (40 * .25f * (f <= 6 ? f / 6f : (12 - f) / 6f)));
                                rope.Advance139(1 / 60f);
                                if (f % 3 == 0) Check("takılırken");
                            }
                            b.Settle139(p); Step(rope, 30);
                            Check("bırakınca");
                            if (rope.LinkOrder != rope.RestLink139 || rope.AnchorOrder != rope.RestAnchor139)
                                fails.Add($"{level.Number} parça {p}: bırakınca sırası {rope.LinkOrder}/{rope.AnchorOrder}, beklenen {rope.RestLink139}/{rope.RestAnchor139}");
                            b.Lift139(p);
                            for (int f = 1; f <= 40; f++)
                            {
                                pv.SetOffset(axis * (40 * Mathf.Min(8.6f, f * .22f)));
                                rope.Advance139(1 / 60f);
                                if (f % 4 == 0) Check("çıkarken");
                            }
                            b.Settle139(p); Step(rope, 90);
                        }

                        // a bomb's number changes on a move: still over every link
                        foreach (var bomb in b.Bombs139) { bomb.Value.Fuse = Mathf.Max(0, session.FuseAt(bomb.Key) - 1); }
                        if (b.Bombs139.Count > 0) Check("bomba sayısı değişince");
                    }
                    finally { Object.DestroyImmediate(root.gameObject); }
                }
            }
            finally { Art.On = art; Dive75.Color116 = colour; }

            var sb = new StringBuilder();
            sb.AppendLine("# PM_139 §2: zincir denetimi (EditMode `Pm139Tests.EveryChainIsWholeAndUnderEveryMark`, gerçek tahta ve ip)");
            sb.AppendLine();
            sb.AppendLine($"- {levels} zincirli bölüm, {ropes} zincir, {checks} ölçüm (ilk kare, sürüklerken, takılırken, bırakınca, çıkarken, bomba sayısı değişince).");
            sb.AppendLine($"- En düşük kapsam %{worstCover * 100:0.0} ({worstAt}), en uzun görünür boşluk {worstGap:0.000} hücre (ölçüt: kapsam ≥ %{MinCover * 100:0}, boşluk ≤ {MaxGapCells} hücre).");
            sb.AppendLine($"- Halkanın bir işaretin (rozet, kilit, bomba, sayı, duvar) üstünde çizildiği yer: {fails.Count(f => f.Contains("üstünde"))}. Halkanın bir duvar şeridinin altından geçtiği ölçüm: {wallTouches} (yalnız çıkarken: zincirli çiftin ipi iki şeridi arasındaki duvarlı kenarı geçer; duvar üstte).");
            sb.AppendLine();
            sb.AppendLine($"## Zincirleri birbirini kesen bölümler ({crossing.Select(c => c.Split(':')[0]).Distinct().Count()} bölüm, {crossing.Count} kesişim)");
            foreach (var c in crossing) sb.AppendLine("- " + c);
            sb.AppendLine();
            sb.AppendLine($"## Zincirin bir kilidin ya da bombanın üstünden geçtiği bölümler ({overMarks.Select(c => c.Split(':')[0]).Distinct().Count()} bölüm)");
            foreach (var c in overMarks) sb.AppendLine("- " + c);
            Directory.CreateDirectory("docs/art/pm139");
            File.WriteAllText("docs/art/pm139/zincir_denetim.md", sb.ToString());
            Debug.Log($"[pm139] {levels} bölüm, {ropes} zincir, {checks} ölçüm, en düşük kapsam {worstCover:P1} ({worstAt}), boşluk {worstGap:0.000}, kesişen {crossing.Count}, işaret üstünden {overMarks.Count}, duvar teması {wallTouches}");
            Assert.That(levels, Is.EqualTo(73));
            Assert.IsEmpty(fails, string.Join("\n", fails.Take(25)));
        }

        /* Blind viewer, 7 k06: in a lesson the lit chained piece's group over the other lit pieces (its rope in it). */
        [Test]
        public void ALitChainIsOverTheOtherLitPieces()
        {
            var set = LevelParser.Parse(File.ReadAllText("Assets/_Game/Levels/sl100.json"));
            var level = set.Levels.First(l => l.Number == 7);
            bool art = Art.On;
            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true;
            var root = new GameObject("pm139 lit").transform;
            try
            {
                Art.On = true;
                var b = BoardView.Create(root, new GameSession(level, 1, "test", new Mulberry32(1)), 40, Vector2.zero);
                int chained = b.Ropes139.Keys.First();
                int other = Enumerable.Range(0, level.Pieces.Count).First(i => !b.Ropes139.ContainsKey(i) && b.PieceViewOf(i) != null);
                var owner = new object();
                b.Light127(owner, new[] { chained, other }, false, Lesson127.LitOrder);
                int gc = b.PieceViewOf(chained).GetComponent<UnityEngine.Rendering.SortingGroup>().sortingOrder;
                int go = b.PieceViewOf(other).GetComponent<UnityEngine.Rendering.SortingGroup>().sortingOrder;
                Assert.Greater(gc, go, "the chained piece's group over the other lit piece");
                Assert.Less(gc, Lesson127.PatchOrder, "under the lesson's own marks");
                b.ClearLight127(owner);
            }
            finally { Art.On = art; Object.DestroyImmediate(root.gameObject); }
        }

        [Test]
        public void TheChainIsNeverThinnedOrHiddenByDefault()
        {
            Assert.IsFalse(ChainRope.ThinOn136);
            Assert.IsFalse(ChainRope.Behind138);
            Assert.That(BoardView.ChainAnchor139, Is.GreaterThan(BoardView.LiftOrder + BoardView.PieceStride + 2).And.LessThan(BoardView.BadgeOrder));
            Assert.That(BoardView.ChainAnchor139 - 1, Is.GreaterThan(BoardView.WallOrder));
            for (int k = 0; k < 5; k++)
                Assert.That(BoardView.ChainLinkRest139(k) - 1, Is.GreaterThan(BoardView.PieceOrder + 69 * BoardView.PieceStride + 11), "over every resting piece (sl100: 62 pieces at most)");
            Assert.That(BoardView.ChainLinkRest139(0), Is.LessThan(BoardView.WallOrder - 1));
            for (int k = 0; k <= 5; k++)
                Assert.That(BoardView.ChainLinkRest139(k) - 1, Is.GreaterThan(BoardView.LiftOrder + BoardView.PieceStride - 1), "over a lifted or flying piece too (7 k06)");
            Assert.That(BoardView.ChainLinkRest139(0), Is.LessThan(BoardView.WallOrder - 1), "under the walls");
            Assert.That(BoardView.LiftOrder + BoardView.PieceStride, Is.LessThan(BoardView.WallOrder - 1), "a lifted piece under the walls");
        }
    }
}
