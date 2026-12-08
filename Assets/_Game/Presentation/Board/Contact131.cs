using System.Collections.Generic;
using ReverseSolver.Core;
using UnityEngine;

namespace ReverseSolver.Presentation
{
    /* PM_131 §4.2 (level 1: "nobody understands why it is stuck"): a pull that cannot leave shows what really stopped
       it, red (#E0525A) for 0.5 s, from TravelRule.Limit's own stop:
         a tab catch        the tab's outline (a ring on its circle: r .18 cell, .08 past the edge) and the edge it meets
         a piece in the way the blocking piece's near edge (and its tab, if one meets the piece)
         a wall             the wall strip of the piece's lane
         a lock             a ring round the lock's badge (the badge shakes as before: BoardView.Clang)
       The path strip's red (PM_127) stays as it is. &carpma=0: off. Level 1 (PM_131 §4.1) holds it 0.8 s and blinks
       twice. Only graphics. */
    public static class Contact131
    {
        public static readonly Vector4 Red = Draw.Hex("#E0525A");
        /* PM_137 §3 (the wand lesson's try, 25: the blind viewer saw it only "looking closely"): brighter and thicker */
        public static readonly Vector4 Bright137 = Draw.Hex("#FF2E3C");
        public static bool On = true;
        public const int Order = Lesson127.PatchOrder + 2;

        public struct Shape
        {
            public bool Ring;
            public Vector2 Center;     // layout points
            public float Radius;
            public Rect Line;          // layout points (a red bar)
        }

        public static void ReadFlag(string value) => On = value != "0";

        /* What stops `piece` towards `dir` (empty: it leaves, or nothing found). */
        public static List<Shape> Find(BoardView view, int piece, Dir dir)
        {
            var list = new List<Shape>();
            var b = view.Session.Board;
            var l = b.Level;
            if (piece < 0 || piece >= l.Pieces.Count || !b.IsPresent(piece)) return list;
            var limit = TravelRule.Limit(b, piece, dir);
            if (limit.Exit) return list;
            float s = view.Cell;
            var cells = l.Pieces[piece];
            Vector2 Mid(Cell c, Dir side) => view.Origin + (new Vector2(c.X + .5f, c.Y + .5f) + new Vector2(side.Dx(), side.Dy()) * .5f) * s;
            Rect Edge(Cell c, Dir side)
            {
                var m = Mid(c, side);
                float t = Mathf.Max(5, s * .07f), len = s * .86f;
                return side.IsVertical() ? new Rect(m.x - len / 2, m.y - t / 2, len, t) : new Rect(m.x - t / 2, m.y - len / 2, t, len);
            }
            void Tab(Cell owner, Dir side)
            {
                if (TravelRule.EdgeOf(b, owner.X, owner.Y, side) <= 0) return;
                list.Add(new Shape { Ring = true, Center = Mid(owner, side) + new Vector2(side.Dx(), side.Dy()) * s * .08f, Radius = s * .18f + 3 });
            }
            if (limit.Hard && limit.Blocker < 0)
            {
                // a wall: the strip in front of each walled lane
                var walls = view.WallRects127();
                foreach (var c in cells)
                {
                    int lane = dir.IsVertical() ? c.X : c.Y;
                    if (!l.Sealed.TryGetValue(dir, out var lanes) || System.Array.IndexOf(lanes, lane) < 0) continue;
                    var at = c; while (l.OnBoard(at.Step(dir))) at = at.Step(dir);
                    var m = Mid(at, dir);
                    var probe = dir.IsVertical() ? new Rect(m.x - s * .4f, m.y - s * .6f, s * .8f, s * 1.2f) : new Rect(m.x - s * .6f, m.y - s * .4f, s * 1.2f, s * .8f);
                    foreach (var w in walls)
                    {
                        var x = Rect.MinMaxRect(Mathf.Max(w.xMin, probe.xMin), Mathf.Max(w.yMin, probe.yMin), Mathf.Min(w.xMax, probe.xMax), Mathf.Min(w.yMax, probe.yMax));
                        if (x.width > 0 && x.height > 0) list.Add(new Shape { Line = x });
                    }
                }
                return list;
            }
            if (limit.Hard)
            {
                // a piece in the way: its near edge (and the tabs that meet there)
                int k = limit.Cells + 1;
                foreach (var c in cells)
                {
                    var at = c.Step(dir, k);
                    if (!l.OnBoard(at) || b.PieceAt(at) != limit.Blocker) continue;
                    list.Add(new Shape { Line = Edge(at, dir.Opposite()) });
                    Tab(at, dir.Opposite());
                }
                return list;
            }
            // a catch beside the way: at home (k = 0) or where the lane meets it
            Dir perpA = dir.IsVertical() ? Dir.L : Dir.U, perpB = dir.IsVertical() ? Dir.R : Dir.D;
            foreach (int k in limit.Cells == 0 ? new[] { 0, 1 } : new[] { limit.Cells + 1 })
            {
                foreach (var c in cells)
                    foreach (var side in new[] { perpA, perpB })
                    {
                        var at = c.Step(dir, k);
                        var n = at.Step(side);
                        if (!l.OnBoard(at) || !l.OnBoard(n) || System.Array.IndexOf(cells, n) >= 0 || b.PieceAt(n) != limit.Blocker) continue;
                        bool mine = TravelRule.EdgeOf(b, c.X, c.Y, side) > 0, theirs = TravelRule.EdgeOf(b, n.X, n.Y, side.Opposite()) > 0;
                        if (!mine && !theirs) continue;
                        // the edge it meets (the blocker's side), the tab that catches (drawn where it is now: at home)
                        list.Add(new Shape { Line = Edge(n, side.Opposite()) });
                        if (theirs) Tab(n, side.Opposite());
                        if (mine) Tab(c, side);
                    }
                if (list.Count > 0) break;
            }
            return list;
        }

        /* The red, over the board (and over a lesson's lit things): `seconds`, `blinks` times; PM_136 §2 (the wand lesson's
           try, 25): `hold` more seconds of steady red after the blinks (the last blink stays up), out in its last .3 s. */
        public static GameObject Flash(Transform parent, List<Shape> shapes, float cell, float seconds = .5f, int blinks = 1, int order = Order, float hold = 0)
        {
            if (!On || shapes == null || shapes.Count == 0) return null;
            var root = new GameObject("PM131 contact").transform;
            root.SetParent(parent, false);
            var views = new List<ShapeView>();
            bool strong = hold > 0;   // PM_137 §3: the wand lesson's try
            var red = strong ? Bright137 : Red;
            foreach (var sh in shapes)
            {
                ShapeView v;
                if (sh.Ring)
                {
                    float d = sh.Radius * 2 * (strong ? 1.12f : 1);
                    v = ShapeView.Create(root, "tab ring", Vector2.one * d, 8, order).Radius(d / 2).Fill(strong ? Draw.Rgba(255, 46, 60, .38f) : Draw.Rgba(224, 82, 90, .25f))
                        .Stroke(red, strong ? Mathf.Max(5.5f, cell * .085f) : Mathf.Max(3.5f, cell * .05f)).Glow(red, strong ? 13 : 8);
                    v.transform.localPosition = Draw.W(sh.Center);
                }
                else
                {
                    var size = sh.Line.size;
                    if (strong) { if (size.x < size.y) size.x *= 1.7f; else size.y *= 1.7f; }
                    v = ShapeView.Create(root, "edge", size, 8, order).Radius(Mathf.Min(size.x, size.y) / 2).Fill(red).Glow(red, strong ? 12 : 7);
                    v.transform.localPosition = Draw.W(sh.Line.center);
                }
                views.Add(v);
            }
            float total = seconds + Mathf.Max(0, hold);
            Tweens.Run(root, total, t =>
            {
                if (root == null) return;
                float sec = t * total, u = Mathf.Clamp01(sec / seconds);
                float a;
                if (hold <= 0) a = blinks <= 1 ? Mathf.Clamp01(Mathf.Min(u / .12f, (1 - u) / .3f)) : Mathf.Pow(Mathf.Abs(Mathf.Sin(u * Mathf.PI * blinks)), .5f);
                else if (u * blinks < blinks - .5f) a = blinks <= 1 ? Mathf.Clamp01(u / .12f) : Mathf.Pow(Mathf.Abs(Mathf.Sin(u * Mathf.PI * blinks)), .5f);
                else a = Mathf.Clamp01((total - sec) / .3f);   // the last blink's top, held, then out
                foreach (var v in views) if (v != null) v.Alpha(a);
            }, () => { if (root != null) Object.Destroy(root.gameObject); });
            return root.gameObject;
        }

        /* A lock refused a pull: a red ring round its badge. */
        public static void LockRing(Transform parent, BoardView view, int piece, int order = Order)
        {
            if (!On || view == null || piece < 0 || piece >= view.Session.Level.Pieces.Count) return;
            var c = view.Session.Level.Pieces[piece][0];
            float s = view.Cell;
            var center = view.Origin + new Vector2(c.X + .5f, c.Y + .5f) * s;
            Flash(parent, new List<Shape> { new Shape { Ring = true, Center = center, Radius = s * .36f } }, s, .5f, 1, order);
        }
    }
}
