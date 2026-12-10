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

        // ---- PM_127: the lessons' language v2 (Lesson127); PM_131: their places (Layout131) ----

        Hand127 _hand;
        LessonBox127 _box;
        ChainMini127 _mini;
        BoardView _board;
        readonly List<ShapeView> _patches = new List<ShapeView>();
        Rect _litBounds;
        float _success = -1, _nudge = -1, _praiseFor;
        Vector3 _boxHome;
        string _stuckText;
        bool _last;
        // PM_131 §4.7: the scissors' approved look (PM_124): the gold ring round the slot, the cream line, the old glove
        ShapeView _ring;
        Vector3 _ringHome;
        TextView _line;
        Vector3 _lineHome;
        Transform _finger;
        SpriteRenderer _glove;
        Sprite _up, _down;
        Vector2 _fingerAt;
        float _phase;

        /* Everything a lesson step shows, worked out by GameRoot (Plan127). */
        public sealed class Plan
        {
            public string Text, StuckText;
            /* PM_138 §2.1: the step's one short line, for a screen with no room over the board (null: none) */
            public string ShortText;
            public string TinyText;   // PM_138: a shorter line still, only where it slides beside a way over the board
            public bool LineNeedsRoom139;   // PM_139 §5: ShortText is the step's "_line" (or its words on one line): only on a short screen (ShortScreen139)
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
            public List<Rect> Rounds = new List<Rect>();   // PM_131 tur 1: those of the holes that are round buttons (a round light)
            public float VeilAlpha = Lesson127.VeilAlpha;
            public bool NoVeil;
            // PM_131: the bands and what the step's own things must leave clear (named for the audit); the piece the
            // glove is on (its tip may lie on it and its way); a scene already up (the bomb's) that the box keeps off;
            // the box under band 1 only (band1 false: the scene took it); the scissors' approved look; Jigo in the box
            public Bands131 Bands;
            public List<Layout131.Item> Protect = new List<Layout131.Item>();
            public int HandPiece = -1;
            public Rect Scene;
            public bool OldLook, Jigo;
            public Rect Forbid;                               // the glove never goes here (the booster bar)
            public Rect Reserve;                              // tur 2: the box's place in band 3, kept for it before the glove is placed
        }

        public Rect ButtonRect => _box != null && _box.HasButton ? _box.Button : Rect.zero;
        /* PM_138: where the tap cue's fingertip beats (the slim line: in its right end). */
        public Vector2 CueAt => _box != null && _box.HasButton ? _box.CueAt : Vector2.zero;
        public bool Line138 => _box != null && _box.Line;
        public static bool LineOn138 = true;
        /* PM_139 §5: the 390 x 664 kind (Safari with its bars, an iPhone SE): the screen under 1.95 times its width
           (664 / 390 = 1.70; the app and the home screen's 844 / 390 = 2.16 keep their boxes, "844 aynen") */
        public static bool ShortScreen139(Vector2 screen) => screen.y < screen.x * 1.95f;
        public Rect BoxRect => _box != null ? _box.Footprint : _line != null ? LineRect : Rect.zero;
        public Rect LitBounds => _litBounds;
        public Hand127 Hand => _hand;
        public ChainMini127 Mini => _mini;
        public GameObject VeilObject { get; private set; }
        public List<int> LitPieces { get; private set; } = new List<int>();
        public bool LitWalls { get; private set; }
        public Rect? SlotRect { get; private set; }
        /* PM_131 §1: the audit's findings (empty: clean) and where the box went (1 band 1, 2 the board's dark, 3 band 3). */
        public List<string> Audit131 { get; private set; } = new List<string>();
        public int BoxWhere131 { get; private set; }
        public List<Layout131.Item> Mine131 { get; private set; } = new List<Layout131.Item>();
        public bool Praising131 => _praiseFor > 0 && _success >= 0 && _success < _praiseFor;
        Rect _lineRect;
        Rect LineRect => _lineRect;
        public void ShowBox(bool on) { if (_box != null && _box.Root != null) _box.Root.gameObject.SetActive(on); }
        /* PM_133 §1: a result plays: the box, its line and the hand go (Stuck brings the box back with the stuck line). */
        public void HideBox133()
        {
            ShowBox(false);
            if (_line != null) _line.gameObject.SetActive(false);
            if (_hand != null) _hand.gameObject.SetActive(false);
            if (_finger != null) _finger.gameObject.SetActive(false);
            foreach (var c in GetComponentsInChildren<TapCue130>(true)) c.gameObject.SetActive(false);
        }
        /* A line (not "Great!") is on screen. */
        public bool LineShown133 => !Praising131 && (_box != null && _box.Root != null && _box.Root.gameObject.activeInHierarchy || _line != null && _line.gameObject.activeInHierarchy);
        public void ShowHand(bool on) { if (_hand != null) _hand.gameObject.SetActive(on); if (_finger != null) _finger.gameObject.SetActive(on); }
        public void ShowArrow(bool on) { foreach (var a in GetComponentsInChildren<GuideArrow85>(true)) a.gameObject.SetActive(on); }

        public static TutorialSpotlight Lesson(Transform parent, Vector2 screen, BoardView board, Plan plan, ChainMini127 keepMini = null)
        {
            var v = new GameObject("TutorialSpotlight").AddComponent<TutorialSpotlight>();
            v.transform.SetParent(parent, false);
            v._board = board;
            v.LitPieces = new List<int>(plan.Lit); v.LitWalls = plan.Walls; v.SlotRect = plan.Slot;
            float s = board.Cell;
            var bands = plan.Bands ?? Layout131.Bands(screen, Vector4.zero, board);
            var mine = new List<Layout131.Item>();
            var protect = new List<Layout131.Item>(plan.Protect);
            // 1. the dark (a hole only for what is off the board) and the lit things over it
            var holes = new List<Hole>();
            if (plan.Slot.HasValue)
            {
                // PM_131 §2: a round button gets a round light, its edge on the button's own outline
                var slot = plan.Slot.Value;
                holes.Add(Circle(slot.center, Mathf.Max(slot.width, slot.height) + 4));
            }
            foreach (var r in plan.Holes) holes.Add(plan.Rounds.Contains(r) ? Circle(r.center, Mathf.Max(r.width, r.height) + 4) : new Hole(r, 12));
            if (plan.OldLook && plan.HandTap && !plan.Slot.HasValue)
                foreach (int p in plan.Lit)
                    if (p >= 0 && board.Session.Board.IsPresent(p)) PieceHoles(holes, board.Origin, s, board.Session.Level.Pieces[p]);
            using (Cost136.Of("spot.veil")) if (!plan.NoVeil) v.Veil(screen, holes, plan.OldLook ? .6f : plan.VeilAlpha);
            using (Cost136.Of("spot.light")) if (!plan.OldLook) board.Light127(v, plan.Lit, plan.Walls, Lesson127.LitOrder);
            using (Cost136.Of("spot.strip")) board.Guide127(v, plan.Strips, Lesson127.LitOrder - 1);   // PM_127 §2.3: over the dark, under the lit pieces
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
            foreach (var r in plan.Holes) protect.Add(new Layout131.Item("hole", r));
            // 2. the hand (on the board) or the arrow (to a slot off it)
            var keepOff = new List<Rect>();
            foreach (var it in protect) keepOff.Add(it.Rect);
            if (plan.OldLook) { keepOff.AddRange(plan.Avoid); OldLook131(v, screen, board, plan, bands, mine, keepOff); }   // tur 1: its line keeps off a title too
            else if (plan.HandOn)
            {
                float height = s * .8f;
                // PM_131 §4.4 (tur 2, chain): when the box will go under the board (a scene over it), its
                // place in band 3 is kept first and the glove keeps off it if it can (it pushed down into it); a scene's
                // lesson only (the wand's confirm keeps its glove under Değiştir!)
                plan.Reserve = Rect.zero;
                bool sceneOver = plan.Mini > 0 && plan.MiniPair >= 0 || plan.Scene.width > 0 && plan.Scene.yMax <= bands.Band1.yMax + 1;
                if (sceneOver)
                {
                    var size0 = LessonBox127.MeasureBoth(screen, plan.Text, plan.StuckText, out _, plan.Jigo);
                    var keep0 = new List<Rect>(keepOff); keep0.AddRange(plan.Avoid);
                    if (plan.Scene.width > 0) keep0.Add(plan.Scene);
                    var c0 = PlaceFoot131(bands, size0, plan.Button, keep0, v._litBounds.center, out int where0, out _, out var foot0, false, true);
                    if (where0 == 3)
                    {
                        // the lowest clean place (over the bar's gap): the glove's slide keeps the band's top
                        var low = new Rect(c0.x - foot0.x / 2, bands.Band3.yMax - foot0.y, foot0.x, foot0.y);
                        bool clean = true; foreach (var k in keep0) if (k.Overlaps(low)) { clean = false; break; }
                        plan.Reserve = clean ? low : new Rect(c0 - foot0 / 2, foot0);
                    }
                }
                var tip = ChooseTip(screen, plan, s, height, out var travel, out bool mirror, out bool flip);
                using (Cost136.Of("spot.hand")) v._hand = Hand127.Show(v.transform, tip, travel, height, Lesson127.HandOrder, mirror, flip);
                foreach (var c in Hand127.Covered(tip, travel, height, mirror, flip)) { keepOff.Add(c); mine.Add(new Layout131.Item("hand", c)); }
            }
            if (plan.Slot.HasValue)
            {
                var slot = plan.Slot.Value;
                if (!plan.OldLook)
                {
                    var end = new Vector2(slot.center.x, slot.yMin - 10);
                    float len = Mathf.Max(48, slot.height);
                    // PM_132 tur 2 (664: the arrow met a badge in the board's last row): shorter, down to 30
                    while (len > 30 && Layout131.Hits(Rect.MinMaxRect(slot.center.x - 24, end.y - len - 6, slot.center.x + 24, end.y), plan.Avoid)) len -= 4;
                    var start = end - new Vector2(0, len);
                    GuideArrow85.Show(v.transform, start, end, Mathf.Min(20, slot.width * .3f), Lesson127.ArrowOrder, GuideArrow85.Mode.Nudge);
                    var arrow = Rect.MinMaxRect(slot.center.x - 24, start.y - 6, slot.center.x + 24, end.y);
                    keepOff.Add(arrow); mine.Add(new Layout131.Item("arrow", arrow));
                }
                var pill = FreePill131(v.transform, slot);
                keepOff.Add(pill);
                protect.Add(new Layout131.Item("pill", pill));   // the audit: nothing of the lesson's on "Free"
                protect.Add(new Layout131.Item("slot", slot));
            }
            // 3. a little scene: in band 1 (or 3), never on the board (PM_131 §2)
            bool band1 = true;
            if (plan.Mini > 0 && plan.MiniPair >= 0 && plan.MiniOpener >= 0)
            {
                Layout131.PlaceScene(bands, ChainMini127.Size(screen), ChainMini127.MinHeight, keepOff, out var frame, out int where);
                if (keepMini != null) { keepMini.transform.SetParent(v.transform, false); keepMini.SetScene(plan.Mini); v._mini = keepMini; }
                else using (Cost136.Of("spot.mini")) v._mini = ChainMini127.Show(v.transform, frame, board, plan.MiniPair, plan.MiniEndA, plan.MiniOpener, plan.MiniDir, plan.Mini);
                keepOff.Add(v._mini.Frame);
                mine.Add(new Layout131.Item("mini", v._mini.Frame));
                if (v._mini.Frame.yMax <= bands.Band1.yMax + 1) band1 = false;
            }
            else if (keepMini != null) Destroy(keepMini.gameObject);
            if (plan.Scene.width > 0) { keepOff.Add(plan.Scene); if (plan.Scene.yMax <= bands.Band1.yMax + 1) band1 = false; }
            // 4. the box: band 1, a dark empty part of the board, band 3 (PM_131 §2); never on a lit thing, the hand,
            // a scene, a badge, a strip or its way out
            keepOff.AddRange(plan.Avoid);
            if (Layout131.FrameOn137) keepOff.AddRange(Layout131.FrameRing137(bands));   // PM_137 §3: never across the frame
            void PlaceBox()
            {
            if (!plan.OldLook)
            {
                var size = LessonBox127.MeasureBoth(screen, plan.Text, plan.StuckText, out _, plan.Jigo);
                var near = v._litBounds.center;
                // a scene over the board, or no dark: the box under it
                var c = PlaceFoot131(bands, size, plan.Button, keepOff, near, out int where, out bool side, out var foot, band1, !band1 || plan.NoVeil, !plan.NoVeil);
                // PM_133_EK (390 x 664, level 1's stuck card: the box 10 pt on the lit piece, no clean place with the cue
                // under it and the full-width box too wide for the cue beside it): a box narrower by the cue (its words
                // down to 17 pt) with the cue beside it
                float less = 0;
                if (plan.Button && where == 0)
                {
                    var sizeN = LessonBox127.MeasureBoth(screen, plan.Text, plan.StuckText, out _, out bool fitsN, plan.Jigo, LessonBox127.SideCue);
                    var footN = new Vector2(sizeN.x + LessonBox127.SideCue, sizeN.y);
                    var cN = Layout131.PlaceBox(bands, footN, keepOff, near, out int whereN, band1, !band1 || plan.NoVeil, !plan.NoVeil);
                    if (fitsN && whereN != 0) { c = cN; where = whereN; side = true; foot = footN; size = sizeN; less = LessonBox127.SideCue; }
                }
                // PM_137 §3 (390 x 664, level 1: Jigo's two lines a few pt too tall for the room over the board, so the box
                // lay across the frame): still no clean place, the box tighter (17 pt, less room over and under the
                // words), its cue under it or beside it; a tap with no dark keeps its "no box" (PM_131 tur 5)
                bool compact = false, cueInside = false;
                if (PathStrip127.QaLog && where == 0)
                    Debug.Log($"[qa-box137] where0 frameOn={Layout131.FrameOn137} noVeil={plan.NoVeil} tap={plan.HandTap} hits={Layout131.Hits(new Rect(c - foot / 2, foot), keepOff)} hud={bands.HudBottom:0.0} band1={bands.Band1} frame={bands.Frame} size={size} foot={foot} c={c} band1ok={band1}");
                if (where == 0 && Layout131.FrameOn137 && !(plan.NoVeil && plan.HandTap) && Layout131.Hits(new Rect(c - foot / 2, foot), keepOff))
                {
                    var snug = Layout131.HudSnug137(bands);
                    var sizeC = LessonBox127.MeasureBoth(screen, plan.Text, plan.StuckText, out _, out bool fitsC, plan.Jigo, 0, true);
                    var cC = PlaceFoot131(snug, sizeC, plan.Button, keepOff, near, out int whereC, out bool sideC, out var footC, band1, !band1 || plan.NoVeil, !plan.NoVeil);
                    if (PathStrip127.QaLog) Debug.Log($"[qa-box137] compact fits={fitsC} where={whereC} side={sideC} size={sizeC} foot={footC} snug1={snug.Band1}");
                    if (fitsC && whereC != 0) { c = cC; where = whereC; side = sideC; foot = footC; size = sizeC; less = 0; compact = true; }
                    else if (plan.Button)
                    {
                        var sizeCN = LessonBox127.MeasureBoth(screen, plan.Text, plan.StuckText, out _, out bool fitsCN, plan.Jigo, LessonBox127.SideCue, true);
                        var footCN = new Vector2(sizeCN.x + LessonBox127.SideCue, sizeCN.y);
                        var cCN = Layout131.PlaceBox(snug, footCN, keepOff, near, out int whereCN, band1, !band1 || plan.NoVeil, !plan.NoVeil);
                        if (fitsCN && whereCN != 0) { c = cCN; where = whereCN; side = true; foot = footCN; size = sizeCN; less = LessonBox127.SideCue; compact = true; }
                        // the cue in the box's corner, when its last line leaves the room
                        else if (fitsC && LessonBox127.CueFitsInside137(plan.Text, plan.StuckText, plan.Jigo, sizeC, LessonBox127.MinPt))
                        {
                            var cI = Layout131.PlaceBox(snug, sizeC, keepOff, near, out int whereI, band1, !band1 || plan.NoVeil, !plan.NoVeil);
                            if (PathStrip127.QaLog) Debug.Log($"[qa-box137] inside where={whereI}");
                            if (whereI != 0) { c = cI; where = whereI; side = false; foot = sizeC; size = sizeC; less = 0; compact = true; cueInside = true; }
                        }
                    }
                }
                // PM_138 §2.1 (390 x 664: no room over the board, the box lay on the dark rows): the step's short line in
                // a slim strip over the board, else under it; never on the board
                bool line = false; string boxText = plan.Text;
                if (LineOn138 && !plan.OldLook && !plan.Jigo && !string.IsNullOrEmpty(plan.ShortText) && (where == 2 || where == 0) && (!plan.LineNeedsRoom139 || ShortScreen139(screen)))
                {
                    var snugL = Layout131.HudSnug137(bands);
                    int was = where;
                    // the short line where it goes as it is (390 x 844: its words as before); else beside the way over the board
                    foreach (bool slide in new[] { false, true })
                    {
                        string lineText = slide ? plan.TinyText ?? plan.ShortText : plan.ShortText;
                        var sizeL = LessonBox127.MeasureBoth(screen, lineText, plan.StuckText, out _, out bool fitsL, false, plan.Button ? LessonBox127.LineCue138 : 0, true, true);
                        if (plan.Button) sizeL.x += LessonBox127.LineCue138;
                        sizeL.y = LessonBox127.LineFor139(snugL.Band1.height);   // PM_139 §5: 6 and 13 at 664, 0.5 pt short
                        var cL = Layout131.PlaceBox(snugL, sizeL, keepOff, near, out int whereL, true, false, false, slide);
                        if (PathStrip127.QaLog) Debug.Log($"[qa-box138] line fits={fitsL} where={whereL} slide={slide} size={sizeL} band1={snugL.Band1} band3={snugL.Band3} was={was}");
                        if (fitsL && (whereL == 1 || whereL == 3)) { c = cL; where = whereL; side = false; foot = sizeL; size = sizeL; less = 0; compact = true; cueInside = false; line = true; boxText = lineText; break; }
                    }
                }
                v.BoxWhere131 = where;
                // PM_131 tur 5 (blind viewer on 25: "Şimdi onayla." on the lit board's last row): a tap with no dark and
                // no clean place keeps no box; the glove on its button and the title's line say it
                if (!(plan.NoVeil && plan.HandTap && where == 0))
                {
                    var center = side ? new Vector2(c.x - LessonBox127.SideCue / 2, c.y) : new Vector2(c.x, c.y - foot.y / 2 + size.y / 2);
                    v._box = LessonBox127.Make(v.transform, screen, boxText, center, plan.Button, plan.Jigo, plan.StuckText, side, less, compact, cueInside, line, line ? size.y : 0);
                    // PM_133 §7 (390 x 664, level 1: the made box 4 px on the board's wall, 1 px on the scene): the box
                    // as made, against what it keeps off; a touch of up to 10 px moves it clear (never into the HUD or the bar)
                    float shift = Clear133(v._box.Footprint, keepOff, bands);
                    if (shift != 0)
                    {
                        Destroy(v._box.Root.gameObject);
                        v._box = LessonBox127.Make(v.transform, screen, boxText, center + new Vector2(0, shift), plan.Button, plan.Jigo, plan.StuckText, side, less, compact, cueInside, line, line ? size.y : 0);
                    }
                    v._boxHome = v._box.Root.localPosition;
                    mine.Add(new Layout131.Item("box", v._box.Footprint));
                }
            }
            }
            using (Cost136.Of("spot.box")) PlaceBox();
            v._stuckText = plan.StuckText;
            // 5. the audit (PM_131 §1): mine against theirs, the HUD, the bar and the screen's edges
            // PM_132 tur 2: a scene on the dark board of a tapped step may stand on the badges under the dark (not on
            // a lit piece's): those are "darkbadge"
            var theirs = new List<Layout131.Item>(protect);
            foreach (var r in plan.Avoid)
            {
                bool litBadge = false;
                foreach (var l in lit) if (l.Overlaps(r)) { litBadge = true; break; }
                theirs.Add(new Layout131.Item(litBadge || plan.NoVeil ? "badge" : "darkbadge", r));
            }
            theirs.Add(new Layout131.Item("hud", new Rect(0, 0, screen.x, bands.HudBottom)));
            theirs.Add(new Layout131.Item("bar", Rect.MinMaxRect(0, bands.BarTop, screen.x, screen.y)));
            if (plan.Scene.width > 0) theirs.Add(new Layout131.Item("scene", plan.Scene));
            var everything = new List<Layout131.Item>(theirs);
            foreach (var m in mine) if (m.Name != "hand") theirs.Add(m);   // the box against the hand, the scene...
            var allow = new HashSet<string> { "hand|lit" + plan.HandPiece, "hand|path" + plan.HandPiece, "arrow|slot", "hand|slot", "box|box", "mini|mini" };
            if (plan.HandTap) { foreach (int p in plan.Lit) allow.Add("hand|lit" + p); allow.Add("hand|hole"); }
            if (plan.HandTap && plan.Slot.HasValue) allow.Add("hand|bar");   // a slot's tap: the glove on the button in the bar
            if (plan.Slot.HasValue) { allow.Add("arrow|bar"); allow.Add("hole|bar"); }
            // PM_132 §1: a scene stands on the dark board of a step tapped through (nothing under it is touched)
            if (v._mini != null) foreach (var it in protect) allow.Add("mini|" + it.Name);
            allow.Add("mini|darkbadge");
            v.Mine131 = mine;
            v.Audit131 = Layout131.Audit(mine, theirs, screen, bands.Safe, allow);
            Layout131.AuditFrame137(mine, bands, v.Audit131);
            // PM_132 tur 2 (664, the chain's first step: the box over a lit piece beside the scene): no clean place for
            // both, the scene goes (its moves are shown by the next steps' hand) and the box takes the place
            if (v._mini != null && keepMini == null && v.Audit131.Exists(a => a.StartsWith("box") || a.StartsWith("mini")))
            {
                var sceneFrame = v._mini.Frame;
                Destroy(v._mini.gameObject); v._mini = null;
                if (v._box != null) { Destroy(v._box.Root.gameObject); v._box = null; }
                mine.RemoveAll(m => m.Name == "mini" || m.Name == "box");
                theirs.RemoveAll(m => m.Name == "mini" || m.Name == "box");
                keepOff.Remove(sceneFrame);
                band1 = !(plan.Scene.width > 0 && plan.Scene.yMax <= bands.Band1.yMax + 1);
                PlaceBox();
                foreach (var m in mine) if (m.Name == "box") theirs.Add(m);
                v.Mine131 = mine;
                v.Audit131 = Layout131.Audit(mine, theirs, screen, bands.Safe, allow);
                Layout131.AuditFrame137(mine, bands, v.Audit131);
            }
            return v;
        }

        /* PM_131 §3: "Free" under a round booster button, a small green pill centred on it (its own font, 12 pt). */
        const float PillH131 = 19;
        static float PillTop131(Rect slot) => slot.yMax - 1 - PillH131 / 2;
        static Rect FreePill131(Transform parent, Rect slot)
        {
            string text = Lang.T("Free", "Ücretsiz");
            var label = TextView.Create(parent, "free", text, 12, Palette.Cream, order: Lesson127.ArrowOrder + 2);
            float w = Mathf.Max(52, label.Width + 16), h = PillH131;
            var at = new Vector2(slot.center.x, slot.yMax - 1);
            var pill = ShapeView.Create(parent, "free pill", new Vector2(w, h), 2, Lesson127.ArrowOrder + 1).Radius(h / 2)
                .Fill(Draw.Hex("#3FA34D")).Stroke(Draw.Hex("#FFF6D8"), 1.5f);
            pill.transform.localPosition = Draw.W(at);
            label.transform.localPosition = Draw.W(at + new Vector2(0, -.5f));
            return new Rect(at - new Vector2(w, h) / 2, new Vector2(w, h));
        }

        /* PM_131 §4.7: the scissors' lesson as Zeyd approved it (PM_124/126): a bright gold ring round the slot and
           the cream ribbon coming down onto it, the glove pressing, the cream line over the bar (or under the board);
           on its joint: the two cells lit, the glove on the joint. New only: the round light, the "Free" pill. */
        /* PM_131 tur 4 (390 x 664): the box's place with its tap cue under it; when that fits nowhere clean (or a
           scene wants the box under the board and only the cue keeps it out), with the cue beside it. */
        /* PM_133 §7: the least move (up or down, at most 10 px) that clears `box` of every rect in `keep`, staying under
           the HUD and over the bar; 0 if it is clear or no such move. */
        public static float Clear133(Rect box, List<Rect> keep, Bands131 bands)
        {
            bool Ok(Rect r) => r.yMin >= bands.HudBottom + 1 && r.yMax <= bands.BarTop - 1 && !Layout131.Hits(r, keep);
            if (!Layout131.Hits(box, keep)) return 0;
            for (float d = 1; d <= 10; d += 1)
            {
                if (Ok(new Rect(box.x, box.y - d, box.width, box.height))) return -d;
                if (Ok(new Rect(box.x, box.y + d, box.width, box.height))) return d;
            }
            return 0;
        }

        public static Vector2 PlaceFoot131(Bands131 bands, Vector2 size, bool button, List<Rect> keep, Vector2 near, out int where, out bool side,
            out Vector2 foot, bool band1, bool band3First, bool onBoard = true)
        {
            side = false;
            foot = new Vector2(size.x, LessonBox127.FootHeight(size, button));
            var c = Layout131.PlaceBox(bands, foot, keep, near, out where, band1, band3First, onBoard);
            if (!button || where != 0 && !(band3First && where != 3)) return c;
            var footS = new Vector2(size.x + LessonBox127.SideCue, size.y);
            var cS = Layout131.PlaceBox(bands, footS, keep, near, out int whereS, band1, band3First, onBoard);
            if (whereS == 0 || where != 0 && whereS != 3) return c;
            side = true; foot = footS; where = whereS;
            return cS;
        }

        const float OldLineMin139 = 22;   // the scissors' line at 18 pt at least (17 is the boxes' least)
        static void OldLook131(TutorialSpotlight v, Vector2 screen, BoardView board, Plan plan, Bands131 bands, List<Layout131.Item> mine, List<Rect> keepOff)
        {
            float s = board.Cell;
            Vector2 at;
            Rect button = plan.Slot ?? new Rect(plan.HandCell - Vector2.one * s * .5f, Vector2.one * s);
            if (plan.Slot.HasValue)
            {
                float d = Mathf.Max(button.width, button.height) + 8;
                v._ring = ShapeView.Create(v.transform, "Ring", Vector2.one * (d + 22), 3, Lesson127.ArrowOrder - 2).Radius((d + 22) / 2)
                    .Fill(Vector4.zero).Stroke(Draw.Rgba(255, 214, 90, .4f), 7);
                var inner = ShapeView.Create(v._ring.transform, "RingInner", Vector2.one * (d + 6), 3, Lesson127.ArrowOrder - 2).Radius((d + 6) / 2)
                    .Fill(Vector4.zero).Stroke(Draw.Rgba(255, 232, 130, 1), 4);
                inner.transform.localPosition = Vector3.zero;
                v._ring.transform.localPosition = Draw.W(button.center);
                v._ringHome = v._ring.transform.localPosition;
                var from = button.center - new Vector2(0, d / 2 + 78);
                var to = button.center - new Vector2(0, d / 2 + 10);
                GuideArrow85.Show(v.transform, from, to, Mathf.Min(22, d * .3f), Lesson127.ArrowOrder, GuideArrow85.Mode.Nudge);
                var arrow = Rect.MinMaxRect(button.center.x - 26, from.y - 6, button.center.x + 26, to.y);
                keepOff.Add(arrow); mine.Add(new Layout131.Item("arrow", arrow));
                at = button.center - new Vector2(0, button.height * .17f);
            }
            else at = plan.HandCell;
            // PM_133 §3.1 (Zeyd: the finger hid the scissors): a slot's step shows the arrow only, no glove
            if (!plan.Slot.HasValue || plan.HandOn)
            {
                // the old glove (1.85 cells, its tip on the spot), as small as the screen's bottom asks; on a slot it stays
                // on the button, over the "Free" pill (PM_131 tur 1: the glove hid "Ücretsiz")
                // PM_131 tur 4 (390 x 664): on a joint in the board's last row the glove stops over the bar's gap
                float size = s * 1.85f, room = Mathf.Min(screen.y - bands.Safe.w - 4, bands.BarTop - Layout131.BarGap) - at.y;
                size = Mathf.Max(40, Mathf.Min(size, room * 360f / 356f));
                if (plan.Slot.HasValue) size = Mathf.Max(30, PillTop131(button) - 2 - at.y);
                v._finger = new GameObject("FingerPivot").transform;
                v._finger.SetParent(v.transform, false);
                v._up = Resources.Load<Sprite>("Art/hand-glove-back");
                v._down = Resources.Load<Sprite>("Art/hand-glove-back-press") ?? v._up;
                if (v._up != null)
                {
                    v._glove = Draw.Child<SpriteRenderer>(v._finger, "glove");
                    v._glove.sprite = v._up; v._glove.sortingOrder = Lesson127.HandOrder;
                    float k = size / v._up.bounds.size.y;
                    v._glove.transform.localScale = new Vector3(k, k, 1);
                    v._glove.transform.localPosition = Draw.W(0, size * 176 / 360) - Draw.W(0, 0);
                }
                v._fingerAt = at;
                var glove = new Rect(at.x - size * 128f / 360, at.y - 10, size * 256f / 360, size + 10);
                mine.Add(new Layout131.Item("hand", glove));
                keepOff.Add(glove);
                v.Animate131(0);
            }
            // the line: over the bar or under the board, cream (the step's words)
            string text = Lesson127.Plain(plan.Text);
            v._line = TextView.Create(v.transform, "Instruction", text, 24, Palette.Cream, order: Lesson127.BoxOrder).Instruction().FitWidth(screen.x - 32, 17);
            float y = Mathf.Min(button.yMin - 38, board.Origin.y + board.Size.y + 38);
            if (!plan.Slot.HasValue) y = board.Origin.y + board.Size.y + 38;
            var lineSize = new Vector2(Mathf.Min(screen.x - 32, v._line.Width), 32);
            v._lineRect = new Rect(new Vector2(screen.x / 2, y) - lineSize / 2, lineSize);
            if (Layout131.Hits(v._lineRect, keepOff))
            {
                // on the joint's own row: under the board, else over it
                foreach (float yy in new[] { board.Origin.y + board.Size.y + 38, Mathf.Max(board.Origin.y - 38, bands.HudBottom + Layout131.Gap + lineSize.y / 2) })   // PM_132 tur 2 (664): not into the HUD
                {
                    var r = new Rect(new Vector2(screen.x / 2, yy) - lineSize / 2, lineSize);
                    if (!Layout131.Hits(r, keepOff)) { y = yy; v._lineRect = r; break; }
                }
            }
            float x = screen.x / 2;
            // PM_139 (390 x 664, level 6: "MAKASI seç!" 18 px across the board's frame, the room over the board 11 px): a line
            // on the frame or on a kept-off thing goes where the boxes go (over the board, else under it, along the band)
            if (Layout131.FrameOn137)
            {
                var ring = Layout131.FrameRing137(bands);
                if (Layout131.Hits(v._lineRect, ring) || Layout131.Hits(v._lineRect, keepOff))
                {
                    var keep = new List<Rect>(keepOff); keep.AddRange(ring);
                    var snug = Layout131.HudSnug137(bands);
                    var c = Layout131.PlaceBox(snug, lineSize, keep, button.center, out int w, true, false, false, true);
                    // tur 2 (664, 6: the strip over the board 26.5 pt, the line 32): the words smaller by as much, at the strip's height
                    if (w != 1 && w != 3 && snug.Band1.height >= OldLineMin139 && snug.Band1.height < lineSize.y)
                    {
                        float h = Mathf.Floor(snug.Band1.height * 2) / 2;
                        v._line.SizePt = 24 * h / 32;
                        lineSize = new Vector2(Mathf.Min(screen.x - 32, v._line.Width), h);
                        c = Layout131.PlaceBox(snug, lineSize, keep, button.center, out w, true, false, false, true);
                    }
                    if (w == 1 || w == 3) { x = c.x; y = c.y; v._lineRect = new Rect(c - lineSize / 2, lineSize); }
                }
            }
            v._line.transform.localPosition = Draw.W(x, y);
            v._lineHome = v._line.transform.localPosition;
            mine.Add(new Layout131.Item("box", v._lineRect));
            v.BoxWhere131 = y > board.Origin.y + board.Size.y ? 3 : 1;
        }

        void Animate131(float phase)
        {
            if (_finger == null) return;
            float lift = Mathf.Clamp01((phase - .8f) / .2f);
            _finger.localPosition = Draw.W(_fingerAt + new Vector2(0, -10 * (1 - Mathf.Clamp01(phase / .15f)) - 10 * lift));
            _finger.localScale = Vector3.one * (phase < .2f ? Mathf.Lerp(1, .9f, phase / .2f) : Mathf.Lerp(.9f, 1, lift));
            if (_glove == null) return;
            _glove.color = new Color(1, 1, 1, 1 - Mathf.Clamp01((phase - .8f) / .2f));
            _glove.sprite = phase >= .1f && phase < .8f ? _down : _up;
        }

        static Rect Bounds(List<Rect> rects, BoardView board)
        {
            if (rects.Count == 0) return new Rect(board.Origin, board.Size);
            var b = rects[0];
            foreach (var r in rects) b = Rect.MinMaxRect(Mathf.Min(b.xMin, r.xMin), Mathf.Min(b.yMin, r.yMin), Mathf.Max(b.xMax, r.xMax), Mathf.Max(b.yMax, r.yMax));
            return b;
        }

        /* PM_131 §2: the glove starts on the piece's middle and slides the way out (one piece's length, shorter where
           the slide would run onto a wall, a lock or a bomb's number); never into the booster bar, the HUD or off the
           screen. The candidates off the middle (a third to either side, the leading edge) only when the middle
           cannot keep clear. */
        public static Vector2 ChooseTip(Vector2 screen, Plan plan, float s, float height, out Vector2 travel, out bool mirror, out bool flip)
        {
            var p = plan.HandCell;
            var d = new Vector2(plan.HandDir.Dx(), plan.HandDir.Dy());
            var n = new Vector2(-d.y, d.x);
            var candidates = plan.HandTap
                ? new[] { p, p + new Vector2(s * .22f, s * .22f), p + new Vector2(-s * .22f, s * .22f), p + new Vector2(0, s * .32f), p + new Vector2(s * .3f, s * .32f), p + new Vector2(-s * .3f, s * .32f) }
                : new[] { p, p + n * s * .28f, p - n * s * .28f, p + d * s * .36f, p + d * s * .36f + n * s * .28f, p + d * s * .36f - n * s * .28f,
                    p + n * s * .4f, p - n * s * .4f, p + d * s * .2f + n * s * .4f, p + d * s * .2f - n * s * .4f };   // PM_131: still on the piece, off its badge and its neighbours
            // PM_131 tur 4 (wand's "Change!" at 390 x 664, small cells): a tap's spots by its own button too, still on it
            if (plan.HandTap && plan.Holes.Count > 0)
            {
                var h = plan.Holes[0];
                var more = new List<Vector2>(candidates)
                {
                    p + new Vector2(h.width * .42f, h.height * .22f), p + new Vector2(-h.width * .42f, h.height * .22f), p + new Vector2(0, h.height * .38f)
                };
                candidates = more.ToArray();
            }
            Vector2 best = candidates[0], bestTravel = Vector2.zero; float bestScore = float.MaxValue; bool bestMirror = false, bestFlip = false;
            var hard = new List<Rect>(plan.Avoid);
            if (plan.Forbid.width > 0) hard.Add(plan.Forbid);
            if (plan.Bands != null) hard.Add(new Rect(0, 0, screen.x, plan.Bands.HudBottom));
            // PM_131 §2 (tur 4, chain at 390 x 664): the glove never goes into the booster bar, but to tap a slot
            if (plan.Bands != null && !(plan.HandTap && plan.Slot.HasValue))
                hard.Add(Rect.MinMaxRect(0, plan.Bands.BarTop, screen.x, Mathf.Max(screen.y, plan.Bands.BarTop + 1)));
            // PM_131 tur 1 (chain): a scene goes in band 1 after the hand; the hand keeps out of it (it went under the scene)
            if (plan.Bands != null && (plan.Mini > 0 && plan.MiniPair >= 0 || plan.Scene.width > 0))
                hard.Add(plan.Scene.width > 0 ? plan.Scene : plan.Bands.Band1);
            if (plan.Reserve.width > 0) hard.Add(plan.Reserve);
            // PM_131 tur 2 (lock): the other lit pieces and their ways too (the cuff sat on the lock's piece)
            foreach (var it in plan.Protect)
            {
                if (it.Name == "lit" + plan.HandPiece || it.Name == "path" + plan.HandPiece) continue;
                if (plan.HandTap && it.Name.StartsWith("lit")) continue;
                hard.Add(it.Rect);
            }
            float bottom = screen.y - (plan.Bands != null ? plan.Bands.Safe.w : 0);
            for (int ci = 0; ci < candidates.Length; ci++)
            foreach (bool fl in new[] { false, true })
            foreach (bool mir in new[] { false, true })
            foreach (float reach in plan.HandTap ? new[] { 0f } : new[] { 1f, .7f, .45f, .3f })   // shorter when the full slide runs onto a wall or a lock
            {
                var tip = candidates[ci];
                var t = Vector2.zero;
                if (!plan.HandTap)
                {
                    float room = plan.HandDir switch
                    {
                        Dir.L => tip.x - 14, Dir.R => screen.x - 14 - tip.x, Dir.U => tip.y - 14, _ => screen.y - 14 - tip.y
                    };
                    t = d * Mathf.Min(Mathf.Max(room, s * .2f), s) * reach;   // PM_131: at the screen's edge a shorter slide, not past it
                }
                float score = (1 - reach) * .03f + ci * .02f;
                foreach (var c in Hand127.Covered(tip, t, height, mir, fl))
                    foreach (var a in hard)
                    {
                        float area = Layout131.Area(c, a);
                        if (area > 0) score += 10 + area / Mathf.Max(1, a.width * a.height);   // PM_131: zero tolerance
                    }
                var f = Hand127.Footprint(tip, t, height, mir, fl);
                float cut = Mathf.Max(0, f.xMax - screen.x) + Mathf.Max(0, -f.xMin) + Mathf.Max(0, f.yMax - bottom);
                if (cut > 0) score += 10 + cut / Mathf.Max(1, f.width);
                if (mir) score += .01f;   // the usual lean when it makes no difference
                if (fl) score += .05f;   // from above only when the usual way covers something
                if (score < bestScore - 1e-4f) { bestScore = score; best = tip; bestTravel = t; bestMirror = mir; bestFlip = fl; }
            }
            travel = bestTravel; mirror = bestMirror; flip = bestFlip;
            return best;
        }

        /* The step's move was made: the hand goes; on the lesson's last step the dark lifts (0.25 s) and the lit things
           go back under it. PM_131 §2: praise: "Great!" in the step's own box for 0.8 s first (no flying word). */
        public void Success(bool last = true, bool praise = false, string praiseText = null)
        {
            _last = last;
            _success = 0;
            _praiseFor = praise && (_box != null || _line != null) ? PraiseSeconds131 : 0;
            if (_hand != null) _hand.gameObject.SetActive(false);
            if (_finger != null) _finger.gameObject.SetActive(false);
            foreach (var a in GetComponentsInChildren<GuideArrow85>(true)) a.FadeOut();
            if (_ring != null) _ring.gameObject.SetActive(false);
            if (_praiseFor > 0)
            {
                _box?.Praise(praiseText);
                if (_line != null) { _line.Text = praiseText != null ? Lesson127.Plain(praiseText) : Lang.T("Great!", "Harika!"); _line.FitWidth(_lineRect.width + 40, 17); }
                PraiseShown133 = praiseText ?? "Great!";
                UiSounds.Request(UiSounds.Kind.Tick);
            }
            if (last && _mini != null && _praiseFor <= 0) _mini.gameObject.SetActive(false);
        }

        /* PM_137 §3 (show first, then tell): the step is done, its "Great!" waits for the move's result (the piece on
           its way out): the hand, the finger, the arrow and the ring go now; the box stays as it is until Success. */
        public void HideGuide137()
        {
            if (_hand != null) _hand.gameObject.SetActive(false);
            if (_finger != null) _finger.gameObject.SetActive(false);
            foreach (var a in GetComponentsInChildren<GuideArrow85>(true)) a.FadeOut();
            if (_ring != null) _ring.gameObject.SetActive(false);
        }

        public const float PraiseSeconds131 = .8f;
        public static string PraiseShown133;

        /* A booster's effect starts: the dark, the hand and the arrow go at once, the box says "Great!" for 0.8 s and
           goes (PM_131 §2); the effect plays in the open. */
        public void EffectPraise131()
        {
            if (VeilObject != null) VeilObject.SetActive(false);
            if (_board != null) { _board.ClearLight127(this); _board = null; }
            foreach (var p in _patches) if (p != null) p.gameObject.SetActive(false);
            Success(true, true);
            _veilAlpha = 0;
            Destroy(gameObject, PraiseSeconds131 + .3f);
        }

        /* PM_131 §4.1: another line in the same box (a wrong piece: "Try this one first!", then the step's own again). */
        public void Say131(string text)
        {
            _box?.SetText(text);
            if (_line != null) _line.Text = Lesson127.Plain(text);
            _nudge = 0;
        }

        /* A jam the step asked for: the hand goes, the box says why (or stays). */
        public void Stuck()
        {
            ShowBox(true);   // PM_133 §1: back after the red
            if (_line != null) _line.gameObject.SetActive(true);
            if (_hand != null) _hand.gameObject.SetActive(false);
            if (_finger != null) _finger.gameObject.SetActive(false);
            if (!string.IsNullOrEmpty(_stuckText)) { _box?.SetText(_stuckText); if (_line != null) _line.Text = Lesson127.Plain(_stuckText); }
        }

        /* A tap where the lesson does not want one: the hand starts over and the box shakes. */
        public void Restart() { if (_hand != null) _hand.Restart(); _phase = 0; Animate131(0); _nudge = 0; Haptics.Button(); }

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
            if (_nudge >= 0)
            {
                _nudge += Time.unscaledDeltaTime;
                float k = Mathf.Clamp01(_nudge / .35f);
                float dx = Mathf.Sin(k * Mathf.PI * 8) * 7 * (1 - k);
                var off = Draw.W(dx, 0) - Draw.W(0, 0);
                if (_box != null) _box.Root.localPosition = _boxHome + off;
                if (_ring != null) _ring.transform.localPosition = _ringHome + off;
                if (_line != null) _line.transform.localPosition = _lineHome + off;
                if (k >= 1) _nudge = -1;
            }
            if (_ring != null && _success < 0) _ring.transform.localScale = Vector3.one * (1 + .06f * Mathf.Sin(Time.unscaledTime * Mathf.PI * 2 / 1.2f));
            if (_finger != null && _success < 0) { _phase = (_phase + Time.unscaledDeltaTime) % 1.6f; Animate131(_phase / 1.6f); }
            if (_success < 0) return;
            _success += Time.unscaledDeltaTime;
            if (_praiseFor > 0) _box?.TickPraise(_success / _praiseFor);
            if (!_last) return;
            float fade = 1 - Mathf.Clamp01((_success - _praiseFor) / .25f);
            if (_veilMaterial != null) _veilMaterial.SetVector("_Color", new Vector4(0, 0, 0, _veilAlpha * fade));
            foreach (var p in _patches) if (p != null) p.Alpha(fade);
            if (_box != null && _box.Root != null) _box.Root.gameObject.SetActive(fade > 0);
            if (_line != null) _line.Alpha = fade;
            if (_mini != null && fade <= 0) _mini.gameObject.SetActive(false);
            if (fade <= 0 && _board != null) { _board.ClearLight127(this); _board = null; }
        }
    }
}
