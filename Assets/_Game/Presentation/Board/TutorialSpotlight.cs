using System.Collections.Generic;
using ReverseSolver.Core;
using UnityEngine;

namespace ReverseSolver.Presentation
{
    // Screen coordinates (points, y down). Above board and HUD, below instruction/cards.
    public sealed class TutorialSpotlight : MonoBehaviour
    {
        const int Order = Lesson127.VeilOrder;

        // Layout points, y down; Angle is in radians in that same coordinate system.
        public readonly struct Hole
        {
            public readonly Vector2 Center, Size;
            public readonly float Radius, Angle;
            public Hole(Rect rect, float radius = 0, float angle = 0)
            { Center = rect.center; Size = rect.size; Radius = radius; Angle = angle; }
        }

        const int MaxHoles = 16;
        Material _veilMaterial;
        Mesh _veilMesh;
        float _veilAlpha;

        // PM_72 (PM_60 decision, any cohort or flag): the screen was never darkened and had no hand.
        // PM_124: the lessons dark with level 1's glove; PM_127: the language v2 (Lesson127).
        public static readonly bool Darken = true, Glove = true;

        void Veil(Vector2 screen, List<Hole> holes, float alpha = .6f)
        {
            if (!Darken) return;
            if (holes.Count > MaxHoles) throw new System.ArgumentException("Tutorial veil supports at most 16 holes.");
            var shader = Resources.Load<Shader>("Shaders/Veil");
            if (shader == null) throw new System.InvalidOperationException("Missing Shaders/Veil resource.");
            _veilMaterial = new Material(shader) { name = "TutorialVeil" };
            _veilAlpha = alpha;
            var shapes = new Vector4[MaxHoles];
            var parameters = new Vector4[MaxHoles];
            for (int i = 0; i < holes.Count; i++)
            {
                var h = holes[i];
                // Both fragment position and holes use world coordinates, including parent transforms.
                var center = transform.TransformPoint(Draw.W(h.Center));
                var axis = transform.TransformVector(Draw.W(Mathf.Cos(h.Angle), Mathf.Sin(h.Angle)));
                shapes[i] = new Vector4(center.x, center.y, h.Size.x / 2, h.Size.y / 2);
                parameters[i] = new Vector4(h.Radius, axis.x, axis.y, 0);
            }
            _veilMaterial.SetVectorArray("_Shape", shapes);
            _veilMaterial.SetVectorArray("_ShapeP", parameters);
            _veilMaterial.SetInt("_Count", holes.Count);
            _veilMaterial.SetVector("_Color", new Vector4(0, 0, 0, alpha));
            _veilMaterial.SetFloat("_Feather", 7);
            var quad = new GameObject("Veil", typeof(MeshFilter), typeof(MeshRenderer));
            quad.transform.SetParent(transform, false);
            quad.transform.localPosition = Draw.W(screen / 2);
            _veilMesh = Draw.CenteredQuad(screen, 1); // Overdraw screen edges to avoid raster seams.
            quad.GetComponent<MeshFilter>().sharedMesh = _veilMesh;
            var renderer = quad.GetComponent<MeshRenderer>();
            renderer.sharedMaterial = _veilMaterial;
            renderer.sortingOrder = Order;
            VeilObject = quad;
        }


        static Rect CellRect(BoardView board, Cell c) => CellRect(board.Origin, board.Cell, c);
        static Rect CellRect(Vector2 origin, float size, Cell c) => new Rect(
            origin + new Vector2(c.X * size, c.Y * size), Vector2.one * size);
        static Hole Circle(Vector2 center, float diameter) => new Hole(
            new Rect(center - Vector2.one * diameter / 2, Vector2.one * diameter), diameter / 2);
        static void PieceHoles(List<Hole> holes, Vector2 origin, float size, Cell[] cells)
        {
            foreach (var c in cells) holes.Add(new Hole(CellRect(origin, size, c), size * .18f));
        }

        public static List<Hole> DragHoles(Vector2 origin, float size, Cell[] cells, Dir direction, Vector2 end)
        {
            var holes = new List<Hole>();
            PieceHoles(holes, origin, size, cells);
            if (cells.Length == 2)
            {
                // PM_126 §5 (the chain lesson's light did not match the chain): a chained pair lights each end's own
                // way out and the chain between the two ends, not the rectangle round both
                foreach (var c in cells)
                {
                    var r = CellRect(origin, size, c);
                    holes.Add(new Hole(direction switch
                    {
                        Dir.L => Rect.MinMaxRect(end.x, r.yMin, r.xMin, r.yMax),
                        Dir.R => Rect.MinMaxRect(r.xMax, r.yMin, end.x, r.yMax),
                        Dir.U => Rect.MinMaxRect(r.xMin, end.y, r.xMax, r.yMin),
                        _ => Rect.MinMaxRect(r.xMin, r.yMax, r.xMax, end.y)
                    }));
                }
                var a = CellRect(origin, size, cells[0]).center; var b = CellRect(origin, size, cells[1]).center;
                var strip = new Vector2((b - a).magnitude, 14);
                holes.Add(new Hole(new Rect((a + b) / 2 - strip / 2, strip), 0, Mathf.Atan2((b - a).y, (b - a).x)));
                return holes;
            }
            var bounds = CellRect(origin, size, cells[0]);
            foreach (var c in cells)
            {
                var r = CellRect(origin, size, c);
                bounds = Rect.MinMaxRect(Mathf.Min(bounds.xMin, r.xMin), Mathf.Min(bounds.yMin, r.yMin),
                    Mathf.Max(bounds.xMax, r.xMax), Mathf.Max(bounds.yMax, r.yMax));
            }
            // Begin at the outgoing edge: the piece itself remains cell-shaped.
            var path = direction switch
            {
                Dir.L => Rect.MinMaxRect(end.x, bounds.yMin, bounds.xMin, bounds.yMax),
                Dir.R => Rect.MinMaxRect(bounds.xMax, bounds.yMin, end.x, bounds.yMax),
                Dir.U => Rect.MinMaxRect(bounds.xMin, end.y, bounds.xMax, bounds.yMin),
                _ => Rect.MinMaxRect(bounds.xMin, bounds.yMax, bounds.xMax, end.y)
            };
            holes.Add(new Hole(path));
            return holes;
        }

        static float Cross(Vector2 a, Vector2 b) => a.x * b.y - a.y * b.x;
        static bool Intersects(Cell[] a, Cell[] b)
        {
            Vector2 p = new Vector2(a[0].X, a[0].Y), q = new Vector2(b[0].X, b[0].Y);
            var r = new Vector2(a[1].X, a[1].Y) - p;
            var t = new Vector2(b[1].X, b[1].Y) - q;
            float denominator = Cross(r, t);
            if (Mathf.Abs(denominator) < .0001f)
            {
                if (Mathf.Abs(Cross(q - p, r)) > .0001f) return false;
                float rr = Vector2.Dot(r, r);
                float u = Vector2.Dot(q - p, r) / rr, v = u + Vector2.Dot(t, r) / rr;
                return Mathf.Max(Mathf.Min(u, v), 0) <= Mathf.Min(Mathf.Max(u, v), 1);
            }
            float alongA = Cross(q - p, t) / denominator, alongB = Cross(q - p, r) / denominator;
            return alongA >= 0 && alongA <= 1 && alongB >= 0 && alongB <= 1;
        }

        public static int ChainPiece(LevelData level)
        {
            int best = -1, least = int.MaxValue;
            for (int i = 0; i < level.Pieces.Count; i++)
            {
                if (level.Pieces[i].Length < 2) continue;
                int crossings = 0;
                for (int j = 0; j < level.Pieces.Count; j++)
                    if (i != j && level.Pieces[j].Length > 1 && Intersects(level.Pieces[i], level.Pieces[j])) crossings++;
                if (crossings < least) { best = i; least = crossings; }
            }
            return best;
        }

        public static List<Hole> ChainHoles(Vector2 origin, float size, LevelData level)
        {
            var holes = new List<Hole>();
            int piece = ChainPiece(level);
            if (piece < 0) return holes;
            var cells = level.Pieces[piece];
            PieceHoles(holes, origin, size, cells);
            var a = CellRect(origin, size, cells[0]).center;
            var b = CellRect(origin, size, cells[1]).center;
            var delta = b - a;
            var strip = new Vector2(delta.magnitude, 14);
            holes.Add(new Hole(new Rect((a + b) / 2 - strip / 2, strip), 0, Mathf.Atan2(delta.y, delta.x)));
            return holes;
        }

        public static List<Hole> ObstacleHoles(BoardView board, TutorialStep step)
        {
            var holes = new List<Hole>();
            var level = board.Session.Level;
            float s = board.Cell;
            if (step.engel == "chain") return ChainHoles(board.Origin, s, level);
            TutorialScript.ObstacleOf(level, step.engel, out var cell, out _);
            if (step.engel == "wall")
            {
                // Match BoardView's contiguous wall strips, including corner extensions.
                bool art = Art.On;
                float rim = Art.Get("board-frame") != null ? (Art.T14 ? 26 : 20) * .7f : 0;
                float thickness = art ? Mathf.Max(s * .25f, rim, 8) : Mathf.Max(7, s * .16f);
                float gap = art ? 0 : thickness * .5f, overlap = art ? 0 : s * .06f;
                bool Sealed(Dir d, int lane) => level.Sealed.TryGetValue(d, out var lanes) && System.Array.IndexOf(lanes, lane) >= 0;
                foreach (var side in level.Sealed)
                {
                    var lanes = new List<int>(side.Value); lanes.Sort();
                    for (int k = 0; k < lanes.Count; k++)
                    {
                        int a = lanes[k], b = a;
                        if (art) while (k + 1 < lanes.Count && lanes[k + 1] == b + 1) b = lanes[++k];
                        float from = a * s - overlap, to = (b + 1) * s + overlap;
                        if (art && side.Key.IsVertical())
                        {
                            int row = side.Key == Dir.U ? 0 : level.Height - 1;
                            if (a == 0 && Sealed(Dir.L, row)) from = -thickness - gap;
                            if (b == level.Width - 1 && Sealed(Dir.R, row)) to = board.Size.x + thickness + gap;
                        }
                        var r = side.Key switch
                        {
                            Dir.U => new Rect(from, -thickness - gap, to - from, thickness),
                            Dir.D => new Rect(from, board.Size.y + gap, to - from, thickness),
                            Dir.L => new Rect(-thickness - gap, from, thickness, to - from),
                            _ => new Rect(board.Size.x + gap, from, thickness, to - from)
                        };
                        r.position += board.Origin;
                        holes.Add(new Hole(r, 4));
                    }
                }
                return holes;
            }
            int piece = board.Session.Board.PieceAt(cell);
            if (piece < 0) return holes;
            var cells = level.Pieces[piece];
            PieceHoles(holes, board.Origin, s, cells);
            var center = CellRect(board, cells[0]).center;
            if (step.engel == "nail")
            {
                float diameter = Art.Get("board-nail") != null ? s * (Art.T14 ? .86f : .8f)
                    : Art.Get("icon-nail") != null ? s * .8f : Mathf.Max(22, s * .46f);
                holes.Add(Circle(center, diameter + 4));
            }
            if (step.engel == "bomb")
            {
                bool modern = Art.Get("bomb-v2") != null || Art.Get("board-bomb") != null;
                float diameter = modern ? s * (Art.T14 ? 1 : 1.06f)
                    : Art.Get("icon-bomb") != null ? s * .8f : Mathf.Max(24, s * .52f) * 1.5f;
                if (modern && Art.Get("bomb-v2") == null) center.y -= diameter * .1f;
                holes.Add(Circle(center, diameter));
            }
            return holes;
        }

        // ---- PM_127: the lessons' language v2 (Lesson127) ----

        Hand127 _hand;
        LessonBox127 _box;
        ChainMini127 _mini;
        BoardView _board;
        readonly List<ShapeView> _patches = new List<ShapeView>();
        Rect _litBounds;
        float _success = -1, _nudge = -1;
        Vector3 _boxHome;
        string _stuckText;
        bool _last;

        /* Everything a lesson step shows, worked out by GameRoot (Plan127). */
        public sealed class Plan
        {
            public string Text, StuckText;
            public List<int> Lit = new List<int>();
            public bool Walls, Button;
            public List<Rect> Half = new List<Rect>();      // the "a little lit" ones: a half dark patch over them
            public List<Rect> Avoid = new List<Rect>();     // the hand keeps off these (locks, bomb numbers, chain rings, walls)
            public bool HandOn, HandTap;
            public Vector2 HandCell; public Dir HandDir;
            public Rect? Slot;                                // a booster's slot (off the board): its hole, the arrow, "Free"
            public float Top, Bottom;                         // the box between these (under the HUD, over the bar)
            public int Mini;                                  // the chain's little scene (1, 2) or none
            public int MiniPair = -1, MiniOpener = -1; public Cell MiniEndA; public Dir MiniDir;
            public List<KeyValuePair<Cell, Dir>> Strips = new List<KeyValuePair<Cell, Dir>>();   // PM_127 §2.3: the step's path strips
            // PM_130 §2: holes in the dark off the board (the clock's panel, a slot without its arrow, a wand's area),
            // the dark's strength (a light dark: .35), no dark at all
            public List<Rect> Holes = new List<Rect>();
            public float VeilAlpha = Lesson127.VeilAlpha;
            public bool NoVeil;
        }

        public Rect ButtonRect => _box != null && _box.HasButton ? _box.Button : Rect.zero;
        public Rect BoxRect => _box != null ? _box.Footprint : Rect.zero;
        public Rect LitBounds => _litBounds;
        public Hand127 Hand => _hand;
        public ChainMini127 Mini => _mini;
        public GameObject VeilObject { get; private set; }
        public List<int> LitPieces { get; private set; } = new List<int>();
        public bool LitWalls { get; private set; }
        public Rect? SlotRect { get; private set; }
        public void ShowBox(bool on) { if (_box != null && _box.Root != null) _box.Root.gameObject.SetActive(on); }
        public void ShowHand(bool on) { if (_hand != null) _hand.gameObject.SetActive(on); }
        public void ShowArrow(bool on) { foreach (var a in GetComponentsInChildren<GuideArrow85>(true)) a.gameObject.SetActive(on); }

        public static TutorialSpotlight Lesson(Transform parent, Vector2 screen, BoardView board, Plan plan, ChainMini127 keepMini = null)
        {
            var v = new GameObject("TutorialSpotlight").AddComponent<TutorialSpotlight>();
            v.transform.SetParent(parent, false);
            v._board = board;
            v.LitPieces = new List<int>(plan.Lit); v.LitWalls = plan.Walls; v.SlotRect = plan.Slot;
            float s = board.Cell;
            // 1. the dark (a hole only for a slot off the board) and the lit things over it
            var holes = new List<Hole>();
            if (plan.Slot.HasValue) holes.Add(new Hole(plan.Slot.Value, 14));
            foreach (var r in plan.Holes) holes.Add(new Hole(r, 12));
            if (!plan.NoVeil) v.Veil(screen, holes, plan.VeilAlpha);
            board.Light127(v, plan.Lit, plan.Walls, Lesson127.LitOrder);
            board.Guide127(v, plan.Strips, Lesson127.LitOrder - 1);   // PM_127 §2.3: over the dark, under the lit pieces
            foreach (var r in plan.Half)
            {
                var patch = ShapeView.Create(v.transform, "half lit", r.size, 3, Lesson127.PatchOrder).Radius(s * .2f).Fill(Draw.Rgba(0, 0, 0, .5f));
                patch.transform.localPosition = Draw.W(r.center);
                v._patches.Add(patch);
            }
            // what is lit, for the box and the praise
            var lit = new List<Rect>();
            foreach (int p in plan.Lit)
            {
                if (p < 0 || p >= board.Session.Level.Pieces.Count || !board.Session.Board.IsPresent(p)) continue;
                foreach (var c in board.Session.Level.Pieces[p])
                    lit.Add(new Rect(board.Origin + new Vector2(c.X - .2f, c.Y - .2f) * s, Vector2.one * s * 1.4f));
            }
            if (plan.Walls) lit.AddRange(board.WallRects127());
            if (plan.Slot.HasValue) lit.Add(plan.Slot.Value);
            lit.AddRange(plan.Holes);
            v._litBounds = Bounds(lit, board);
            // 2. the hand (on the board) or the arrow (to a slot off it)
            var keepOff = new List<Rect>(lit);
            if (plan.HandOn)
            {
                float height = s * .8f;
                var tip = ChooseTip(screen, plan, s, height, out var travel, out bool mirror);
                v._hand = Hand127.Show(v.transform, tip, travel, height, Lesson127.HandOrder, mirror);
                keepOff.AddRange(Hand127.Covered(tip, travel, height, mirror));
            }
            if (plan.Slot.HasValue)
            {
                var slot = plan.Slot.Value;
                var end = new Vector2(slot.center.x, slot.yMin - 10);
                var start = end - new Vector2(0, Mathf.Max(48, slot.height));
                GuideArrow85.Show(v.transform, start, end, Mathf.Min(20, slot.width * .3f), Lesson127.ArrowOrder, GuideArrow85.Mode.Nudge);
                keepOff.Add(Rect.MinMaxRect(slot.center.x - 24, start.y - 6, slot.center.x + 24, end.y));
                var tagAt = new Vector2(slot.center.x, slot.yMax - 4);
                var tag = ShapeView.Create(v.transform, "free tag", new Vector2(64, 20), 2, Lesson127.ArrowOrder + 1).Radius(10)
                    .Fill(Draw.Hex("#3FA34D")).Stroke(Draw.Hex("#FFF6D8"), 1.5f);
                tag.transform.localPosition = Draw.W(tagAt);
                var tagText = TextView.Create(v.transform, "free", Lang.T("Free", "Ücretsiz"), 12, Palette.Cream, order: Lesson127.ArrowOrder + 2);
                tagText.transform.localPosition = Draw.W(tagAt);
            }
            // 3. the chain's little scene under the HUD
            float top = plan.Top;
            if (plan.Mini > 0 && plan.MiniPair >= 0 && plan.MiniOpener >= 0)
            {
                if (keepMini != null) { keepMini.transform.SetParent(v.transform, false); keepMini.SetScene(plan.Mini); v._mini = keepMini; }
                else v._mini = ChainMini127.Show(v.transform, screen, plan.Top + 4, board, plan.MiniPair, plan.MiniEndA, plan.MiniOpener, plan.MiniDir, plan.Mini);
                top = v._mini.Frame.yMax + 10;
                keepOff.Add(v._mini.Frame);
            }
            else if (keepMini != null) Destroy(keepMini.gameObject);
            // 4. the box, right above or below the lit things, never over them or the hand; nor (PM_130 tur 1, blind
            // watchers on 11 and 25) over the numbers the step is about (bombs, locks, rings, walls) or the booster's title
            keepOff.AddRange(plan.Avoid);
            var size = LessonBox127.Measure(screen, plan.Text, out _);
            var center = PlaceBox(screen, v._litBounds, keepOff, size, plan.Button, top, plan.Bottom);
            v._box = LessonBox127.Make(v.transform, screen, plan.Text, center, plan.Button);
            v._boxHome = v._box.Root.localPosition;
            v._stuckText = plan.StuckText;
            return v;
        }

        static Rect Bounds(List<Rect> rects, BoardView board)
        {
            if (rects.Count == 0) return new Rect(board.Origin, board.Size);
            var b = rects[0];
            foreach (var r in rects) b = Rect.MinMaxRect(Mathf.Min(b.xMin, r.xMin), Mathf.Min(b.yMin, r.yMin), Mathf.Max(b.xMax, r.xMax), Mathf.Max(b.yMax, r.yMax));
            return b;
        }

        /* Above the lit things if it fits under `top`, else below (over `bottom`); 14 pt from them; the first place
           that touches nothing lit, the hand or the little scene. */
        public static Vector2 PlaceBox(Vector2 screen, Rect lit, List<Rect> keepOff, Vector2 size, bool button, float top, float bottom)
        {
            float foot = LessonBox127.FootHeight(size, button);
            const float gap = 14;
            float above = lit.yMin - gap - foot, below = lit.yMax + gap;
            float reachTop = lit.yMin, reachBottom = lit.yMax;
            foreach (var r in keepOff) { reachTop = Mathf.Min(reachTop, r.yMin); reachBottom = Mathf.Max(reachBottom, r.yMax); }
            foreach (float y in new[] { above, below, reachTop - gap - foot, reachBottom + gap })
            {
                if (y < top || y + foot > bottom) continue;
                var r = new Rect(screen.x / 2 - size.x / 2, y, size.x, foot);
                if (!Lesson127.Overlaps(r, keepOff)) return new Vector2(screen.x / 2, y + size.y / 2);
            }
            // nothing clean: the side with more room
            float yy = lit.yMin - top > bottom - lit.yMax ? Mathf.Max(top, above) : Mathf.Min(bottom - foot, below);
            return new Vector2(screen.x / 2, yy + size.y / 2);
        }

        /* The fingertip: the piece's leading edge (its middle, or a third to either side) or its middle, the one that
           keeps the glove off the locks, bomb numbers, chain rings and walls; it slides one piece's length the way out,
           kept on the screen. */
        public static Vector2 ChooseTip(Vector2 screen, Plan plan, float s, float height, out Vector2 travel, out bool mirror)
        {
            var p = plan.HandCell;
            var d = new Vector2(plan.HandDir.Dx(), plan.HandDir.Dy());
            var n = new Vector2(-d.y, d.x);
            var candidates = plan.HandTap
                ? new[] { p, p + new Vector2(s * .22f, s * .22f), p + new Vector2(-s * .22f, s * .22f) }
                : new[] { p + d * s * .36f, p + d * s * .36f + n * s * .28f, p + d * s * .36f - n * s * .28f, p, p + n * s * .28f, p - n * s * .28f };
            Vector2 best = candidates[0], bestTravel = Vector2.zero; float bestScore = float.MaxValue; bool bestMirror = false;
            foreach (bool mir in new[] { false, true })
            foreach (var tip in candidates)
            foreach (float reach in plan.HandTap ? new[] { 0f } : new[] { 1f, .7f, .45f })   // shorter when the full slide runs onto a wall or a lock
            {
                var t = Vector2.zero;
                if (!plan.HandTap)
                {
                    float room = plan.HandDir switch
                    {
                        Dir.L => tip.x - 14, Dir.R => screen.x - 14 - tip.x, Dir.U => tip.y - 14, _ => screen.y - 14 - tip.y
                    };
                    t = d * Mathf.Clamp(room, s * .35f, s) * reach;
                }
                float score = (1 - reach) * .03f;
                foreach (var c in Hand127.Covered(tip, t, height, mir))
                    foreach (var a in plan.Avoid)
                    {
                        var x = Rect.MinMaxRect(Mathf.Max(c.xMin, a.xMin), Mathf.Max(c.yMin, a.yMin), Mathf.Min(c.xMax, a.xMax), Mathf.Min(c.yMax, a.yMax));
                        if (x.width > 0 && x.height > 0) score += x.width * x.height / Mathf.Max(1, a.width * a.height);
                    }
                // the glove off the screen (at the start or the slide's end): what is cut off, as a share of its width
                var f0 = Hand127.Footprint(tip, Vector2.zero, height, mir);
                float cut = Mathf.Max(0, f0.xMax - screen.x) + Mathf.Max(0, -f0.xMin);
                score += cut / Mathf.Max(1, f0.width) * 2;
                var f = Hand127.Footprint(tip, t, height, mir);
                if (f.xMax > screen.x || f.xMin < 0 || f.yMax > screen.y) score += .05f;
                if (mir) score += .01f;   // the usual lean when it makes no difference
                if (score < bestScore - 1e-4f) { bestScore = score; best = tip; bestTravel = t; bestMirror = mir; }
            }
            travel = bestTravel; mirror = bestMirror;
            return best;
        }

        /* The step's move was made: the hand goes; on the lesson's last step the dark lifts (0.25 s) and the lit things
           go back under it. */
        public void Success(bool last = true)
        {
            _last = last;
            _success = 0;
            if (_hand != null) _hand.gameObject.SetActive(false);
            if (last && _mini != null) _mini.gameObject.SetActive(false);
        }

        /* A jam the step asked for: the hand goes, the box says why (or stays). */
        public void Stuck()
        {
            if (_hand != null) _hand.gameObject.SetActive(false);
            if (!string.IsNullOrEmpty(_stuckText)) _box?.SetText(_stuckText);
        }

        /* A tap where the lesson does not want one: the hand starts over and the box shakes. */
        public void Restart() { if (_hand != null) _hand.Restart(); _nudge = 0; Haptics.Button(); }

        /* The little scene goes on with the next step (it is not built again). */
        public ChainMini127 TakeMini()
        {
            var m = _mini; _mini = null;
            if (m != null) m.transform.SetParent(transform.parent, false);
            return m;
        }

        /* For the editor's checks (PM_127 §4): the dark off and on again, the same frame. */
        public void ShowVeil(bool on) { if (VeilObject != null) VeilObject.SetActive(on); }

        void OnDestroy()
        {
            if (_veilMaterial != null) Destroy(_veilMaterial);
            if (_veilMesh != null) Destroy(_veilMesh);
            if (_board != null) _board.ClearLight127(this);
        }

        void Update()
        {
            if (_nudge >= 0 && _box != null)
            {
                _nudge += Time.unscaledDeltaTime;
                float k = Mathf.Clamp01(_nudge / .35f);
                float dx = Mathf.Sin(k * Mathf.PI * 8) * 7 * (1 - k);
                _box.Root.localPosition = _boxHome + new Vector3(dx, 0, 0);
                if (k >= 1) _nudge = -1;
            }
            if (_success < 0 || !_last) return;
            _success += Time.unscaledDeltaTime;
            float fade = 1 - Mathf.Clamp01(_success / .25f);
            if (_veilMaterial != null) _veilMaterial.SetVector("_Color", new Vector4(0, 0, 0, _veilAlpha * fade));
            foreach (var p in _patches) if (p != null) p.Alpha(fade);
            if (_box != null && _box.Root != null) _box.Root.gameObject.SetActive(fade > 0);
            if (fade <= 0 && _board != null) { _board.ClearLight127(this); _board = null; }
        }
    }
}
