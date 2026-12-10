using System.Collections.Generic;
using System.Globalization;
using System.Text;
using UnityEngine;

namespace ReverseSolver.Presentation
{
    /* PM_131 §2 (Zeyd: "in Toon Blast everything is to the millimetre"; the box sat on the chained piece, the finger
       touched the text): where a lesson's own things go, and the check that nothing of it lies on what it teaches.
         bands      1  between the HUD and the board's frame
                    3  between the board's frame and the booster bar (8 pt clear of the bar)
         the box    the first that touches nothing protected: band 1, a dark empty part of the board, band 3; PM_132 §1:
                    the board never shrinks for it (its size and place are play's, &ders=0)
         a scene    (the chain's, the bomb's, level 1's, the wand's before/after) PM_132 §1: only on a step the player
                    taps through, big, in the middle of the dark board (nothing under it can be touched then)
         protected  the lit pieces with their halo and tabs, the step's strips and the way to the board's edge, chains,
                    lock and bomb badges, walls, the hand, the booster bar, the HUD, the screen's edges (8 pt)
       Audit lists every overlap (0 px is the rule; the glove's tip on its own piece and its own way is allowed);
       &qa=1 writes it for the tester. */
    public sealed class Bands131
    {
        public Rect Band1, Band3, Frame, Inner;   // Inner (PM_137): the board itself, inside its frame
        public float HudBottom, BarTop;
        public Vector2 Screen;
        public Vector4 Safe;
    }

    public static class Layout131
    {
        public const float Edge = 8, BarGap = 8, Gap = 6;

        public static Bands131 Bands(Vector2 screen, Vector4 safe, BoardView board)
        {
            var b = new Bands131 { Screen = screen, Safe = safe };
            b.HudBottom = Hud54.TopBottom(screen, safe.y);
            b.BarTop = Hud54.ButtonsTop(screen, safe.w);
            float band = board != null ? Mathf.Max(GameRoot.FrameBand, board.Cell * .25f) : 0;
            b.Frame = board != null ? new Rect(board.Origin - Vector2.one * band, board.Size + Vector2.one * band * 2) : Rect.zero;
            b.Inner = board != null ? new Rect(board.Origin, board.Size) : Rect.zero;
            float top1 = b.HudBottom + Gap, bottom1 = board != null ? b.Frame.yMin - Gap : b.BarTop - BarGap;
            b.Band1 = Rect.MinMaxRect(Edge, top1, screen.x - Edge, Mathf.Max(top1, bottom1));
            float top3 = board != null ? b.Frame.yMax + Gap : b.BarTop - BarGap, bottom3 = b.BarTop - BarGap;
            b.Band3 = Rect.MinMaxRect(Edge, top3, screen.x - Edge, Mathf.Max(top3, bottom3));
            return b;
        }

        /* The box (its footprint `foot`: the box and the tap cue under it): band 1, then the dark part of the board
           nearest `near`, then band 3. where: 1, 2, 3; 0 nothing clean (the least overlap then). */
        static readonly List<Rect> Row138 = new List<Rect>(64);
        public static Vector2 PlaceBox(Bands131 b, Vector2 foot, List<Rect> protect, Vector2 near, out int where, bool band1 = true, bool band3First = false, bool onBoard = true, bool slide1 = false)
        {
            var screen = b.Screen;
            float cx = screen.x / 2;
            Rect At(float x, float y) => new Rect(x - foot.x / 2, y, foot.x, foot.y);
            bool Clean(Rect r) => CleanIn(r, protect);
            bool CleanIn(Rect r, List<Rect> list) => r.xMin >= Edge - .01f && r.xMax <= screen.x - Edge + .01f && r.yMin >= b.HudBottom + Gap - .01f &&
                r.yMax <= b.BarTop - BarGap + .01f && !Hits(r, list);
            // PM_138 §1 (a lesson step's first frame: the searches below were ~3 ms, every candidate against every kept-off
            // thing): a row's candidates are tried against the things that reach into that row only (one that does not
            // cannot overlap them: the same places, the same choice)
            List<Rect> Row(float y)
            {
                var a = At(cx, y);
                Row138.Clear();
                foreach (var p in protect) if (p.yMin < a.yMax && p.yMax > a.yMin) Row138.Add(p);
                return Row138;
            }
            // band 3: the whole band, not only its top (tur 2: a hand or a button under the board took the top)
            bool Band3(out Rect found)
            {
                found = default; float bestD = float.MaxValue;
                if (b.Band3.height < foot.y - .01f) return false;
                float minX = Edge + foot.x / 2, maxX = screen.x - Edge - foot.x / 2;
                for (float y = b.Band3.yMin; y <= b.Band3.yMax - foot.y + .01f; y += 2)
                {
                    var row = Row(y);
                    for (float x = minX; x <= maxX + .01f; x += 6)
                        for (int i = 0; i < 2; i++)
                        {
                            float xx = i == 0 ? x : cx;
                            var r = At(xx, y);
                            if (!CleanIn(r, row)) continue;
                            float d = (y - b.Band3.yMin) + Mathf.Abs(xx - cx) * .6f;
                            if (d < bestD) { bestD = d; found = r; }
                        }
                }
                return bestD < float.MaxValue;
            }
            // 1: band 1, as near the board as it goes (the box belongs to the board, not the HUD)
            if (band1 && b.Band1.height >= foot.y)
            {
                var r = At(cx, b.Band1.yMax - foot.y);
                if (Clean(r)) { where = 1; return r.center; }
                // PM_138 §2.1 (390 x 664, 25: the piece's way and the hand take the middle of the strip over the board): a
                // one-line box slides along it, the nearest clean place to the middle
                if (slide1)
                {
                    var row = Row(r.y);
                    for (float dx = 6; dx <= screen.x / 2; dx += 6)
                        for (int s = -1; s <= 1; s += 2)
                        {
                            var rs = At(cx + s * dx, r.y);
                            if (CleanIn(rs, row)) { where = 1; return rs.center; }
                        }
                }
            }
            // PM_131 §4.4: under a scene the box goes under the board (band 3) before the board's dark part
            if (band3First && Band3(out var r3)) { where = 3; return r3.center; }
            // 2: a dark empty part of the board (nothing lit, no way out, no hand under it), nearest the lit things;
            // with no dark (PM_131 tur 5, the wand's confirm) never on the board
            if (onBoard && b.Frame.width > 0)
            {
                Rect best = default; float bestD = float.MaxValue;
                var xs = new List<float> { cx };
                float minX = Edge + foot.x / 2, maxX = screen.x - Edge - foot.x / 2;
                for (float x = minX; x <= maxX + .01f; x += 6) xs.Add(x);
                for (float y = b.Frame.yMin - foot.y * .5f; y <= b.Frame.yMax - foot.y * .5f; y += 2)
                {
                    var row = Row(y);
                    foreach (float x in xs)
                    {
                        var r = At(x, y);
                        if (!CleanIn(r, row)) continue;
                        float d = Mathf.Abs(r.center.y - near.y) + Mathf.Abs(x - cx) * .6f;
                        if (d < bestD) { bestD = d; best = r; }
                    }
                }
                if (bestD < float.MaxValue) { where = 2; return best.center; }
            }
            // 3: under the board, over the bar
            if (Band3(out var r4)) { where = 3; return r4.center; }
            // nothing clean: the place with the least overlap (the audit reports it)
            where = 0;
            Rect least = At(cx, b.Band1.height >= foot.y ? b.Band1.yMax - foot.y : b.Band3.yMin); float leastA = float.MaxValue;
            for (float y = b.HudBottom + Gap; y <= b.BarTop - BarGap - foot.y; y += 4)
            {
                var r = At(cx, y);
                float a = 0;
                foreach (var p in protect) a += Area(r, p);
                if (a < leastA) { leastA = a; least = r; }
            }
            return least.center;
        }

        /* A little scene: band 1 (as high as the band lets it be, at most maxH, at least 110), else band 3. */
        public static bool PlaceScene(Bands131 b, Vector2 size, float minH, List<Rect> protect, out Rect frame, out int where, float reserve = 0, bool down140 = false)
        {
            var screen = b.Screen;
            if (b.Frame.width > 0)
            {
                // PM_132 §1: on the board, as big as it lets it be (its width less a little, up to 1.5 x the old box),
                // where it covers the least of the lit things (the middle first)
                var f0 = b.Frame;
                float w = Mathf.Min(Mathf.Max(size.x, Mathf.Min(size.x * 1.5f, f0.width - 12)), screen.x - 2 * Edge);
                float hMax = Mathf.Max(minH, Mathf.Min(size.y * 1.5f, f0.height - 12));
                float x0 = Mathf.Clamp(f0.center.x - w / 2, Edge, screen.x - Edge - w);
                // PM_132 tur 1 (7: the scene hid one of the two chained pieces): the biggest that covers none of the
                // lit things, the nearest the middle; only if none fits, the least covered at the smallest
                for (float hh = hMax; hh >= minH - .01f; hh -= 8)
                {
                    Rect clean = default; float near = float.MaxValue;
                    for (float y = f0.yMin + 6; y <= f0.yMax - 6 - hh + .01f; y += 4)
                    {
                        var r = new Rect(x0, y, w, hh);
                        if (Hits(r, protect)) continue;
                        // PM_132 tur 2 (664, the wand's big scene left the box no place): a clean strip for the box, under or over it
                        if (reserve > 0)
                        {
                            var under = new Rect(x0, r.yMax + Gap, w, reserve);
                            var over = new Rect(x0, r.yMin - Gap - reserve, w, reserve);
                            bool underOk = under.yMax <= b.BarTop - BarGap && !Hits(under, protect);
                            bool overOk = over.yMin >= b.HudBottom + Gap && !Hits(over, protect);
                            if (!underOk && !overOk) continue;
                        }
                        float d = Mathf.Abs(r.center.y - f0.center.y);
                        if (d < near) { near = d; clean = r; }
                    }
                    if (near < float.MaxValue) { frame = clean; where = 2; return true; }
                }
                // PM_140 tur 1 (Codex 8, blind viewer on 11: the bomb scene cut the lit 7 bomb's ball): no clean place
                // inside the frame, so one lower, over the frame's foot and down to the bar, the nearest the board's middle
                if (down140)
                {
                    float lo = b.BarTop - BarGap;
                    for (float hh = hMax; hh >= minH - .01f; hh -= 8)
                    {
                        Rect clean = default; float near = float.MaxValue;
                        for (float y = f0.yMin + 6; y <= lo - hh + .01f; y += 4)
                        {
                            var r = new Rect(x0, y, w, hh);
                            if (Hits(r, protect)) continue;
                            float d = Mathf.Abs(r.center.y - f0.center.y);
                            if (d < near) { near = d; clean = r; }
                        }
                        if (near < float.MaxValue) { frame = clean; where = 2; return true; }
                    }
                }
                float h = minH;
                Rect best = default; float least = float.MaxValue;
                for (float y = f0.yMin + 6; y <= f0.yMax - 6 - h + .01f; y += 4)
                {
                    var r = new Rect(x0, y, w, h);
                    float a = 0;
                    foreach (var p in protect) a += Area(r, p);
                    a += Mathf.Abs(r.center.y - f0.center.y) * .5f;
                    if (a < least) { least = a; best = r; }
                }
                if (least < float.MaxValue) { frame = best; where = 2; return true; }
                frame = new Rect(x0, f0.center.y - h / 2, w, h); where = 2; return true;
            }
            foreach (int band in new[] { 1, 3 })
            {
                var r = band == 1 ? b.Band1 : b.Band3;
                float h = Mathf.Min(size.y, r.height);
                if (h < minH) continue;
                var f = new Rect(screen.x / 2 - size.x / 2, band == 1 ? r.yMax - h : r.yMin, size.x, h);
                if (Hits(f, protect)) continue;
                frame = f; where = band; return true;
            }
            frame = new Rect(screen.x / 2 - size.x / 2, b.Band1.yMin, size.x, Mathf.Max(minH, b.Band1.height)); where = 0;
            return false;
        }

        /* PM_137 §3 (390 x 664: the boxes of 7 and 25 on the board's frame): the frame's four sides, kept off by the
           box (it may stand on the board's dark inside, or outside the frame, never across it). &cerceve137=0: off. */
        public static bool FrameOn137 => Host.Current == null || Host.Current.Query("cerceve137") != "0";
        public static List<Rect> FrameRing137(Bands131 b)
        {
            var list = new List<Rect>();
            if (b.Frame.width <= 0 || b.Inner.width <= 0) return list;
            Rect F = b.Frame, I = b.Inner;
            list.Add(Rect.MinMaxRect(F.xMin, F.yMin, F.xMax, I.yMin));
            list.Add(Rect.MinMaxRect(F.xMin, I.yMax, F.xMax, F.yMax));
            list.Add(Rect.MinMaxRect(F.xMin, I.yMin, I.xMin, I.yMax));
            list.Add(Rect.MinMaxRect(I.xMax, I.yMin, F.xMax, I.yMax));
            return list;
        }

        /* PM_137 §3 (390 x 664, level 1: 63 pt over the board, a two-line box 64-66): a compact box may stand 1 pt under
           the HUD, as TutorialSpotlight.Clear133 lets any box move, not the 6 pt gap */
        public static Bands131 HudSnug137(Bands131 b) => new Bands131
        {
            Band1 = Rect.MinMaxRect(b.Band1.xMin, Mathf.Min(b.Band1.yMin, b.HudBottom + 1), b.Band1.xMax, b.Band1.yMax),
            Band3 = b.Band3, Frame = b.Frame, Inner = b.Inner, HudBottom = b.HudBottom - (Gap - 1), BarTop = b.BarTop,
            Screen = b.Screen, Safe = b.Safe,
        };

        /* The box against the frame, for the audit ("boxxframe"). */
        public static void AuditFrame137(List<Item> mine, Bands131 b, List<string> into)
        {
            var inv = CultureInfo.InvariantCulture;
            foreach (var m in mine)
            {
                if (m.Name != "box" || m.Rect.width <= 0) continue;
                float worst = 0, ww = 0, hh = 0;
                foreach (var f in FrameRing137(b))
                {
                    float w = Mathf.Min(m.Rect.xMax, f.xMax) - Mathf.Max(m.Rect.xMin, f.xMin);
                    float h = Mathf.Min(m.Rect.yMax, f.yMax) - Mathf.Max(m.Rect.yMin, f.yMin);
                    if (w > .5f && h > .5f && w * h > worst) { worst = w * h; ww = w; hh = h; }
                }
                if (worst > 0) into.Add("boxxframe " + ww.ToString("0", inv) + "x" + hh.ToString("0", inv));
            }
        }

        public static bool Hits(Rect r, List<Rect> others)
        {
            foreach (var o in others) if (Area(r, o) > 0) return true;
            return false;
        }

        public static float Area(Rect a, Rect b)
        {
            float w = Mathf.Min(a.xMax, b.xMax) - Mathf.Max(a.xMin, b.xMin), h = Mathf.Min(a.yMax, b.yMax) - Mathf.Max(a.yMin, b.yMin);
            return w > 0 && h > 0 ? w * h : 0;
        }

        // ---- the audit (PM_131 §1: zero tolerance) ----

        public struct Item
        {
            public string Name; public Rect Rect;
            public Item(string name, Rect rect) { Name = name; Rect = rect; }
        }

        /* Every overlap of the lesson's own things (mine) with what they must leave clear (theirs), and with the
           screen's edges; a pair in `allow` ("hand|lit0") is the glove's tip on its own piece or way. */
        public static List<string> Audit(List<Item> mine, List<Item> theirs, Vector2 screen, Vector4 safe, HashSet<string> allow = null)
        {
            var list = new List<string>();
            var inv = CultureInfo.InvariantCulture;
            foreach (var m in mine)
            {
                if (m.Rect.width <= 0) continue;
                foreach (var t in theirs)
                {
                    if (t.Rect.width <= 0 || allow != null && allow.Contains(m.Name + "|" + t.Name)) continue;
                    if (m.Name == t.Name) continue;
                    float w = Mathf.Min(m.Rect.xMax, t.Rect.xMax) - Mathf.Max(m.Rect.xMin, t.Rect.xMin);
                    float h = Mathf.Min(m.Rect.yMax, t.Rect.yMax) - Mathf.Max(m.Rect.yMin, t.Rect.yMin);
                    if (w > .5f && h > .5f) list.Add(m.Name + "x" + t.Name + " " + w.ToString("0", inv) + "x" + h.ToString("0", inv));
                }
                // the screen's edges (the glove may reach past nothing either)
                float cut = Mathf.Max(0, -m.Rect.xMin) + Mathf.Max(0, m.Rect.xMax - screen.x) + Mathf.Max(0, safe.y - m.Rect.yMin) + Mathf.Max(0, m.Rect.yMax - (screen.y - safe.w));
                if (cut > .5f) list.Add(m.Name + "xedge " + cut.ToString("0", inv));
            }
            return list;
        }

        public static string Json(List<string> audit)
        {
            var sb = new StringBuilder("[");
            for (int i = 0; i < audit.Count; i++) { if (i > 0) sb.Append(','); sb.Append('"').Append(audit[i]).Append('"'); }
            return sb.Append(']').ToString();
        }

        public static string R(Rect r)
        {
            var inv = CultureInfo.InvariantCulture;
            return "[" + r.x.ToString("0.#", inv) + "," + r.y.ToString("0.#", inv) + "," + r.width.ToString("0.#", inv) + "," + r.height.ToString("0.#", inv) + "]";
        }
    }
}
