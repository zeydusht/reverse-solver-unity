using System.Collections.Generic;
using ReverseSolver.Core;
using UnityEngine;

namespace ReverseSolver.Presentation
{
    /* The board as the web game draws it: tray, slots, sealed-edge walls and
       the pieces with their chains, nails and bombs. It only reads the session
       and follows its events; moves happen through DragModel -> GameSession.

       Layout is in points with (0, 0) at the board's top-left corner. */
    public sealed class BoardView : MonoBehaviour
    {
        // sorting: tray < slots < pieces < chained pieces < walls < lifted piece
        public const int TrayOrder = 0, SlotOrder = 5, PieceOrder = 100, PieceStride = 12, ChainedBoost = 600,
                  WallOrder = 1600, LiftOrder = 1500, BadgeOrder = 1800,   // PM_139 §1: the red wall is a mark, over every piece (a lifted one too) and every chain (a flying pair's rope crosses a walled lane between its two)
                  ChainOrder = 1292;   // PM_MESAJ_20: piece < chain < obstacle (walls, badges) < counter; above every piece (max ~1288)
        /* PM_133_EK §5 (the rings covered a neighbour's tab): a chained piece rests under every other piece (ChainedHome133
           + its rank among the chained), its links over it and under the rest (ChainLink133), so a piece not in the chain
           covers them and its tab line always shows; the links show in the gaps and the two anchors stay on top
           (ChainOrder + 2). The blind viewer could not see the chain this way ("zinciri göremedim", PM's stop rule); PM_136
           §2 chose to keep the links over every piece, thinner and see-through over the others' tabs (ChainRope.Thin136),
           and the &zinciralt=1 switch is gone. */
        public const int ChainedHome133 = 20, ChainLink133 = 98;
        public const bool ChainUnder133 = false;   // PM_136 §2: the PM chose (c): the chain stays over the pieces
        /* PM_139 §1 (the layers, bottom to top: the pieces and their tabs; the chains; every mark the player reads: walls,
           anchors (any chain's), locks and bombs with their numbers; the lesson): chain k's links at ChainOrder - 2k (its
           light rim one under), so where two chains cross the first one is always on top and the other runs whole under
           it; every anchor in the marks' layer, over all links. Its place never changes: over every piece, a lifted or a
           flying one too (blind viewer, 7: a piece over the chain hid its links), under the walls. */
        public const int ChainBase139 = LiftOrder + PieceStride + 18;
        public static int ChainLinkRest139(int chain) => ChainBase139 - 2 * Mathf.Clamp(chain, 0, 5);
        public const int ChainAnchor139 = BadgeOrder - 4;
        void RopeHome(ChainRope rope) { if (rope != null) rope.SetOrder(rope.RestLink139, rope.RestAnchor139); }
        public int ChainLinkOrder(int piece) => _ropes.TryGetValue(piece, out var r) && r != null ? r.LinkOrder : -1;
        /* PM_139 tests: the ropes, the badges and the walls on the board now. */
        public IReadOnlyDictionary<int, ChainRope> Ropes139 => _ropes;
        public IReadOnlyDictionary<int, NailBadge> Nails139 => _nails;
        public IReadOnlyDictionary<int, BombBadge> Bombs139 => _bombs;
        public IReadOnlyList<GameObject> Walls139 => _walls;
        public int ChainAnchorOrder(int piece) => _ropes.TryGetValue(piece, out var r) && r != null ? r.AnchorOrder : -1;

        public GameSession Session { get; private set; }
        public float Cell { get; private set; }
        public Vector2 Origin { get; private set; }
        public Vector2 Size => new Vector2(Session.Level.Width * Cell, Session.Level.Height * Cell);

        readonly Dictionary<int, PieceView> _pieces = new Dictionary<int, PieceView>();
        readonly Dictionary<int, NailBadge> _nails = new Dictionary<int, NailBadge>();
        readonly Dictionary<int, BombBadge> _bombs = new Dictionary<int, BombBadge>();
        readonly Dictionary<int, ChainRope> _ropes = new Dictionary<int, ChainRope>();
        int _blocker = -1, _dragged = -1;
        P21JuiceView _juice;
        ExitTrail _trail;
        bool _animatedBoosters;

        /* PM_73 "nefes": at an important exit (a bomb piece, the exit that frees a lock, a chained piece, the last
           piece) the piece's own flight slows to 20 % for ~90 ms as it crosses the edge (160 ms for the last piece),
           with the spark, sound and tap at that moment; the game clock, input and other pieces go on.
           &nefes=onemli (default), &nefes=hep (every exit 50 ms, important ones as above), &nefes=yok. */
        public enum BreathMode { Important, Always, None }
        public static BreathMode Breath = BreathMode.Important;
        public const float BreathSpeed = .2f, BreathSeconds = .09f, LastBreathSeconds = .16f, LightBreathSeconds = .05f;
        public const float FlySeconds = .34f;
        /* The moment a dragged piece crosses the board edge: piece, bomb piece, last piece, freed a lock. */
        public System.Action<int, bool, bool, bool> ExitBurst;
        /* PM_104 §2: the speed (cells/s, the finger's at release) of the piece whose ExitBurst is being raised. */
        public float ExitSpeedCells { get; private set; }
        public float FlyingUntil { get; private set; } = -1;
        int _freedFrame = -1;
        float _dragSpeed, _dragAt = -1;
        Vector2 _dragOffset;

        public static BoardView Create(Transform parent, GameSession session, float cell, Vector2 origin, bool animatedBoosters = false)
        {
            var v = Begin(parent, session, cell, origin, animatedBoosters);
            var steps = v.BuildSteps();
            while (steps.MoveNext()) { }
            return Finish(v);
        }

        /* PM_138 §1: Create in three parts (the level's build in steps): Begin, every step of BuildSteps, Finish. */
        public static BoardView Begin(Transform parent, GameSession session, float cell, Vector2 origin, bool animatedBoosters = false)
        {
            var v = new GameObject("Board").AddComponent<BoardView>();
            v.transform.SetParent(parent, false);
            v.Session = session;
            v.Cell = cell;
            v.Origin = origin;
            v._animatedBoosters = animatedBoosters;
            v.transform.localPosition = Draw.W(origin);
            return v;
        }

        public static BoardView Finish(BoardView v)
        {
            if (P21JuiceView.Enabled) { v._juice = P21JuiceView.Create(v); v._trail = ExitTrail.Create(v.transform, v.Cell); }
            v.Session.EventRaised += v.OnEvent;
            return v;
        }

        /* The pieces built between two yields (the dive's steps): about this many ms of them. */
        public static float StepMs138 = 3f;

        void OnDestroy()
        {
            if (Session != null) Session.EventRaised -= OnEvent;
            foreach (var p in _pieces.Values) if (p != null) Tweens.Kill(p);
        }

        public IEnumerator<int> BuildSteps()
        {
            var l = Session.Level;
            float S = Cell, W = l.Width * S, H = l.Height * S;

            // .tray: padding 18, radius 20, gradient #0f3339 -> #0a262b, inset highlights, 0 22px 44px rgba(3,14,16,.6)
            var tray = ShapeView.Create(transform, "Tray", new Vector2(W + 36, H + 36), 60, TrayOrder)
                .Radius(20).Gradient(Draw.Hex("#0f3339"), Draw.Hex("#0a262b"))
                .Inner(Draw.Rgba(0, 0, 0, .55f), 8, 22)
                .Stroke(Draw.Rgba(255, 255, 255, .06f), 1)
                .Shadow(Draw.Rgba(3, 14, 16, .6f), 0, 22, 44);
            tray.transform.localPosition = Draw.W(W / 2, H / 2);
            // preview art (#13): wooden board base, gold on hard levels; stretched to the tray with a frame margin
            // Codex tray; the corridor's picture-frame gold until board-frame-gold arrives (PM_MESAJ_12: tint for now)
            // Codex Task 7 gold picture frame around the board; the dark Task 5 tray stays underneath
            tray.Skin("board-tray");
            // 9-sliced on its ~200 px band (67 pt at @3x), scaled so the band is 20 pt and the frame fits the screen
            float band = Art.T14 ? 26f : 20f, fk = band / ((Art.T14 ? 300f : 200f) / 3f);   // Task 14 frame: 300 px slice
            var frameArt = Art.Place(transform, "board-frame", new Vector2((W + band * 1.4f) / fk, (H + band * 1.4f) / fk), TrayOrder + 1, sliced: true);
            if (frameArt != null)
            {
                frameArt.transform.localScale = new Vector3(fk, fk, 1);
                frameArt.transform.localPosition = Draw.W(W / 2, H / 2);
            }
            else tray.Tint(new Color(1f, .82f, .52f));
            var baseArt = l.Hard && frameArt == null ? Art.Place(transform, "board-hard", Vector2.one, TrayOrder + 1) : null;
            if (baseArt != null)
            {
                var sz = baseArt.sprite.bounds.size;
                baseArt.transform.localScale = new Vector3((W + 56) / sz.x, (H + 56) / sz.y, 1);
                baseArt.transform.localPosition = Draw.W(W / 2, H / 2);
            }

            // .slot: radius 4, rgba(4,20,23,.42), inset 0 2px 3px rgba(0,0,0,.5)
            for (int y = 0; y < l.Height; y++)
                for (int x = 0; x < l.Width; x++)
                {
                    var slot = ShapeView.Create(transform, "Slot", new Vector2(S, S), 2, SlotOrder).Skin("cell-slot", false)
                        .Radius(4).Fill(Draw.Rgba(4, 20, 23, .42f)).Inner(Draw.Rgba(0, 0, 0, .5f), 2, 3);
                    slot.transform.localPosition = Draw.W((x + .5f) * S, (y + .5f) * S);
                }

            yield return 0;   // PM_138: the tray, the frame and the slots; then the walls, then the pieces

            // .wall: repeating-linear-gradient(45deg, #d9412f 0 9px, #f6efe6 9px 18px), ring 2px #7d1f16
            // PM_MESAJ_13 (preview): ~20 % of the cell, thick sparse #D9332B / white bands, thin dark rim; consecutive
            // lanes are one strip and top/bottom strips run over the corner when the side next to it is sealed there
            bool v3 = Art.On;
            _walls.Clear(); _wallRects139.Clear();
            // PM_MESAJ_19 §5: on the new look a wall takes the place of the gold frame on its lanes: ~25 % of a cell
            // thick, at least the frame's outer band, laid over that band (the gold no longer shows under it)
            float rim = frameArt != null ? band * .7f : 0f;
            float t = v3 ? Mathf.Max(S * .25f, rim, 8f) : Mathf.Max(7f, S * .16f), ov = v3 ? 0 : S * .06f;
            float gap = v3 ? 0f : t * .5f;          // v3 strips sit right on the board edge
            bool Sealed(Dir d, int lane) => l.Sealed.TryGetValue(d, out var ls) && System.Array.IndexOf(ls, lane) >= 0;
            foreach (var side in l.Sealed)
            {
                var lanes = new List<int>(side.Value); lanes.Sort();
                for (int k = 0; k < lanes.Count; k++)
                {
                    int a = lanes[k], b = a;
                    if (v3) while (k + 1 < lanes.Count && lanes[k + 1] == b + 1) b = lanes[++k];
                    float from = a * S - ov, to = (b + 1) * S + ov;
                    bool horizontal = side.Key == Dir.U || side.Key == Dir.D;
                    if (v3 && horizontal)
                    {
                        int edgeRow = side.Key == Dir.U ? 0 : l.Height - 1;
                        // Zeyd 2026-10-28: no corner piece; the top / bottom strip runs over the corner and the side strip meets it
                        if (a == 0 && Sealed(Dir.L, edgeRow)) from = -t - gap;
                        if (b == l.Width - 1 && Sealed(Dir.R, edgeRow)) to = W + t + gap;
                    }
                    Rect r = side.Key switch
                    {
                        Dir.U => new Rect(from, -t - gap, to - from, t),
                        Dir.D => new Rect(from, H + gap, to - from, t),
                        Dir.L => new Rect(-t - gap, from, t, to - from),
                        _ => new Rect(W + gap, from, t, to - from)
                    };
                    _wallRects139.Add(r);
                    // a soft dark shadow under the strip so it stands apart from the painting and the blue pieces
                    if (v3)
                    {
                        var sh = ShapeView.Create(transform, "WallShadow", r.size + new Vector2(2, 2), 8, WallOrder - 1)
                            .Radius(3).Fill(Draw.Rgba(3, 14, 16, .5f)).Shadow(Draw.Rgba(0, 0, 0, .45f), 0, 2, 6);
                        sh.transform.localPosition = Draw.W(r.center + new Vector2(0, 2));
                        _walls.Add(sh.gameObject);
                    }
                    // Task 14 red-white strip: 96x48 tile (band 90 % of its height) repeated along the lane
                    var ws = v3 && Art.T14 ? Art.Get("wall-stripe") : null;
                    if (ws != null)
                    {
                        bool vert = side.Key == Dir.L || side.Key == Dir.R;
                        float tileH = ws.bounds.size.y, kk = t / (tileH * .9f), len = vert ? r.height : r.width;
                        var strip = Art.Place(transform, "wall-stripe", new Vector2(len / kk, tileH), WallOrder, tiled: true);
                        strip.transform.localScale = new Vector3(kk, kk, 1);
                        strip.transform.localPosition = Draw.W(r.center);
                        if (vert) strip.transform.localRotation = Quaternion.Euler(0, 0, 90);
                        _walls.Add(strip.gameObject);
                        continue;
                    }
                    var wall = ShapeView.Create(transform, "Wall", r.size, 10, WallOrder)
                        .Radius(3).Stripes(v3 ? Palette.Red : Draw.Hex("#d9412f"), v3 ? Palette.WarnWhite : Draw.Hex("#f6efe6"), v3 ? Mathf.Max(18f, t * 2.2f) : 18f)
                        .Stroke(v3 ? Palette.Navy : Draw.Hex("#7d1f16"), v3 ? 1.2f : 2).Shadow(Draw.Rgba(0, 0, 0, .55f), 0, 3, 8);
                    wall.transform.localPosition = Draw.W(r.center);
                    _walls.Add(wall.gameObject);
                }
            }

            yield return 0;
            var clock138 = System.Diagnostics.Stopwatch.StartNew();
            int chainNo = 0;
            for (int i = 0; i < l.Pieces.Count; i++)
            {
                if (clock138.Elapsed.TotalMilliseconds > StepMs138) { yield return 0; clock138.Restart(); }
                var cells = Session.Board.CellsOf(i);   // PM_132: a chain the hammer broke is a plain piece now
                if (!Session.Board.IsPresent(i) || cells.Length < l.Pieces[i].Length) { if (l.Pieces[i].Length > 1) chainNo++; if (!Session.Board.IsPresent(i)) continue; }
                bool chained = cells.Length > 1;
                var pv = PieceView.Create(transform, Session.Board, i, S, HomeOrder(i));
                _pieces[i] = pv;
                if (chained)
                {
                    if (Art.T28 && Art.On)
                    {
                        // World bounds inset by half the link thickness keep the art inside the frame.
                        float inset = S * ChainTuning.BoundsInset;
                        Vector2 min = transform.TransformPoint(Draw.W(inset, H - inset));
                        Vector2 max = transform.TransformPoint(Draw.W(W - inset, inset));
                        // Above every resting piece, below walls and the tutorial hand (PM_MESAJ_20); lifted only while its piece is dragged.
                        _ropes[i] = ChainView.BuildT28(pv.transform, Center(cells[0]), Center(cells[1]), S, chainNo, ChainLinkRest139(chainNo), min, max, ChainAnchor139);
                        chainNo++;
                        if (_ropes[i] != null) { _ropes[i].Piece136 = i; _ropes[i].Tabs136 = TabCircles136; }   // PM_136 §2
                    }
                    else ChainView.Build(pv.transform, Center(cells[0]), Center(cells[1]), S,
                                         ChainView.Tints[chainNo++ % ChainView.Tints.Length], ChainOrder);
                }
                if (Session.NailAt(i) > 0)
                {
                    var n = new NailBadge(pv.transform, pv.FirstCellCenter, S, BadgeOrder + i * 4) { Count = Session.NailAt(i) };
                    _nails[i] = n;
                    pv.SetPinned(true);
                }
                if (Session.FuseAt(i) > 0)
                    _bombs[i] = new BombBadge(pv.transform, pv.FirstCellCenter, S, BadgeOrder + i * 4) { Fuse = Session.FuseAt(i) };
            }
        }

        /* Clamp a press within 12 CSS points of the board to its edge cell. */
        public int GrabAt(Vector2 screenPt, out bool outside)
        {
            var p = screenPt - Origin;
            outside = p.x < 0 || p.y < 0 || p.x >= Size.x || p.y >= Size.y;
            var clamped = new Vector2(Mathf.Clamp(p.x, 0, Size.x), Mathf.Clamp(p.y, 0, Size.y));
            if (Vector2.Distance(p, clamped) > 12f) return -1;
            int x = Mathf.Clamp(Mathf.FloorToInt(p.x / Cell), 0, Session.Level.Width - 1);
            int y = Mathf.Clamp(Mathf.FloorToInt(p.y / Cell), 0, Session.Level.Height - 1);
            return Session.Board.PieceAt(new Cell(x, y));
        }

        /* G1: show the level's picture on every piece; fades in over `fade` seconds. */
        public void SetImage(Texture image, float fade = 0)
        {
            _image = image;
            if (fade <= 0 || image == null) { foreach (var p in _pieces.Values) if (p != null) p.SetImage(image, 1); _imageMix = 1; return; }
            Tweens.Run(this, fade, t => { t = t * t * (3 - 2 * t); _imageMix = t; foreach (var p in _pieces.Values) if (p != null) p.SetImage(_image, t); }, null);   // PM_86: no linear fade
        }

        Texture _image;
        float _imageMix;
        public bool HasImage => _image != null;
        public Texture Image => _image;

        public PieceView PieceViewOf(int piece) => _pieces.TryGetValue(piece, out var p) ? p : null;

        /* PM_127 §2.1: a lesson lights things by their own shapes: each lit piece (with its chain, lock and bomb, all its
           children) and the wall strips are drawn as one group over the lesson's dark (order), the pieces with a gold
           halo. Clear puts them back under it. */
        readonly List<GameObject> _walls = new List<GameObject>();
        readonly List<Rect> _wallRects139 = new List<Rect>();   // PM_139 §2: each strip's own rectangle (board px, y down), its shadow's blur not counted
        public IReadOnlyList<Rect> WallRects139 => _wallRects139;
        readonly List<UnityEngine.Rendering.SortingGroup> _lit127 = new List<UnityEngine.Rendering.SortingGroup>();
        readonly List<PieceView> _halo127 = new List<PieceView>();
        object _litOwner127;
        public void Light127(object owner, IEnumerable<int> pieces, bool walls, int order)
        {
            ClearLight127(_litOwner127);
            _litOwner127 = owner;
            if (pieces != null)
                foreach (int p in pieces)
                    if (_pieces.TryGetValue(p, out var pv) && pv != null && !_halo127.Contains(pv))
                    { Group127(pv.gameObject, _ropes.ContainsKey(p) ? order + 1 : order); pv.SetHalo(1); _halo127.Add(pv); }   // PM_139 §1 (blind viewer, 7 k06: the chain under the lit piece it crosses): a chained piece's group, its rope in it, over the other lit pieces
            if (walls) foreach (var w in _walls) if (w != null) Group127(w, order);
        }
        void Group127(GameObject go, int order)
        {
            var g = go.GetComponent<UnityEngine.Rendering.SortingGroup>();
            if (g == null) g = go.AddComponent<UnityEngine.Rendering.SortingGroup>();
            g.sortingOrder = order; g.enabled = true;
            _lit127.Add(g);
        }
        /* Only the owner's light: a step's spotlight goes (Destroy, at the frame's end) after the next one lit its own. */
        public void ClearLight127(object owner)
        {
            ClearGuide127(owner);
            if (owner != _litOwner127) return;
            _litOwner127 = null;
            foreach (var g in _lit127) if (g != null) g.enabled = false;
            _lit127.Clear();
            foreach (var pv in _halo127) if (pv != null) pv.SetHalo(0);
            _halo127.Clear();
        }
        // ---- PM_127 §2.3: the path strips (PathStrip127) ------------------------------------------
        public const int StripOrder = ChainOrder + 3;   // over resting pieces, under the chains (PM_139: over every piece), the walls and the lifted piece
        /* Set by GameRoot: no strips while a booster is chosen or at work. */
        public bool StripsOff;
        readonly List<PathStrip127> _dragStrips = new List<PathStrip127>(), _guideStrips = new List<PathStrip127>();
        int _stripPiece = -1;
        Dir? _stripDir;
        DragModel _dragModel;
        object _guideOwner127;
        bool _guideHidden;
        public IReadOnlyList<PathStrip127> DragStripsNow => _dragStrips;
        public IReadOnlyList<PathStrip127> GuideStripsNow => _guideStrips;
        int StripOrderNow => _litOwner127 != null ? Lesson127.LitOrder - 1 : StripOrder;
        bool DragStripsOn => !StripsOff && (PathStrip127.Strips == PathStrip127.Mode.All ||
                                            PathStrip127.Strips == PathStrip127.Mode.LessonOnly && _litOwner127 != null);

        /* PM_140 §1a: the piece the player let go of still springs, slides or is lifted (its move's own animation). */
        public bool Settling140(int piece) => _pieces.TryGetValue(piece, out var pv) && pv != null && pv.gameObject.activeInHierarchy &&
            (pv.Offset.sqrMagnitude > .25f || pv.Lifted > .01f);

        /* The lanes a move of `piece` shows (per lane its front cell). */
        public List<KeyValuePair<Cell, Dir>> StripLanes127(int piece, Dir dir)
        {
            var list = new List<KeyValuePair<Cell, Dir>>();
            if (piece < 0 || piece >= Session.Level.Pieces.Count) return list;
            foreach (var c in PathStrip127.Fronts(Session.Level, piece, dir)) list.Add(new KeyValuePair<Cell, Dir>(c, dir));
            return list;
        }

        bool _releaseArmed;   // PM_130 §1: this drag was a real try (not too short a pull, not a cancel)
        public float LastStripRelease130 { get; private set; } = -1;   // the tester's moment (&qa=1)

        void DragStrips127(DragModel drag)
        {
            _dragModel = drag;
            if (drag.Active) _releaseArmed = true;
            Dir? d = drag.Direction.HasValue && drag.Pull >= PathStrip127.BornPull ? drag.Direction : null;
            if (drag.Piece == _stripPiece && d == _stripDir) return;
            FadeDragStrips127();
            // PM_133 §3 (clock 18: a push begun as the clock froze had no strip): strips off for a moment (a booster
            // chosen) do not settle the drag; it tries again the next frame
            if (d.HasValue && !DragStripsOn) return;
            _stripPiece = drag.Piece; _stripDir = d;
            if (!d.HasValue || !Session.Board.IsPresent(drag.Piece)) return;
            // PM_130 §1: the piece already well on its way (a fast push): the whole strip at once
            bool instant = drag.Pull >= 12;
            foreach (var lane in StripLanes127(drag.Piece, d.Value))
            {
                var s = PathStrip127.Create(transform, Session.Level, Cell, lane.Key, lane.Value, StripOrderNow, false, instant);
                if (s != null) _dragStrips.Add(s);
            }
        }

        /* A turn: the strips fade (.15 s); red: the way was shut (.4 s). */
        public void FadeDragStrips127(bool red = false)
        {
            foreach (var s in _dragStrips) if (s != null) s.FadeOut(red);
            _dragStrips.Clear();
            _stripPiece = -1; _stripDir = null;
        }

        /* Too short a pull, a cancel: no try, so no strip at the release (PM_130 §1). */
        public void CancelStrips127()
        {
            _releaseArmed = false;
            FadeDragStrips127();
        }

        /* PM_130 §1: the release: the strips stay .30 s and fade in .20 s (red when the way was shut); a flick or a
           fast push that never showed one shows it now, whole. */
        void EndStrips127(int piece, DragRelease result, Dir dir)
        {
            bool armed = _releaseArmed;
            _releaseArmed = false;
            var report = _dragModel?.Last;
            if (_dragStrips.Count == 0 && armed && DragStripsOn && piece >= 0 && piece < Session.Level.Pieces.Count &&
                (result == DragRelease.Exited || report != null && report.Direction.HasValue && report.Direction.Value == dir))
            {
                foreach (var lane in StripLanes127(piece, dir))
                {
                    var s = PathStrip127.Create(transform, Session.Level, Cell, lane.Key, lane.Value, StripOrderNow, false, true);
                    if (s != null) _dragStrips.Add(s);
                }
                _stripPiece = piece; _stripDir = dir;
            }
            if (_dragStrips.Count == 0) { _stripPiece = -1; _stripDir = null; return; }
            bool shut = result != DragRelease.Exited && _stripPiece == piece && _stripDir == dir &&
                        Session.Board.IsPresent(piece) && !TravelRule.Limit(Session.Board, piece, dir).Exit;
            foreach (var s in _dragStrips) if (s != null) s.Release(shut);
            _dragStrips.Clear();
            _stripPiece = -1; _stripDir = null;
            LastStripRelease130 = Time.unscaledTime;
        }

        /* A lesson step's (or the hint's) strips: drawn already, beating; the owner's alone (a new owner's replace
           them). While the player holds a piece they step aside for the normal strips. */
        public void Guide127(object owner, IEnumerable<KeyValuePair<Cell, Dir>> lanes, int order)
        {
            ClearGuide127(_guideOwner127);
            _guideOwner127 = owner;
            if (PathStrip127.Strips == PathStrip127.Mode.Off || lanes == null) return;
            foreach (var lane in lanes)
            {
                var s = PathStrip127.Create(transform, Session.Level, Cell, lane.Key, lane.Value, order, true);
                if (s != null) _guideStrips.Add(s);
            }
            _guideHidden = false;
        }

        public void ClearGuide127(object owner)
        {
            if (owner == null || owner != _guideOwner127) return;
            _guideOwner127 = null;
            foreach (var s in _guideStrips) if (s != null) { s.gameObject.SetActive(true); s.FadeOut(); }
            _guideStrips.Clear();
        }

        void LateUpdate()
        {
            bool dragging = _dragModel != null && _dragModel.Active;
            if (!dragging && _dragStrips.Count > 0) FadeDragStrips127();
            if (!dragging) _releaseArmed = false;   // a drag dropped without a release (a booster chosen, a card)
            if (dragging != _guideHidden)
            {
                _guideHidden = dragging;
                foreach (var s in _guideStrips) if (s != null) s.gameObject.SetActive(!dragging);
            }
        }

        /* The wall strips' rectangles in layout points (the lesson box keeps clear of them). */
        public List<Rect> WallRects127()
        {
            var list = new List<Rect>();
            foreach (var w in _walls)
            {
                if (w == null) continue;
                var r = w.GetComponent<Renderer>();
                if (r == null) continue;
                var b = r.bounds;
                list.Add(Rect.MinMaxRect(b.min.x, -b.max.y, b.max.x, -b.min.y));
            }
            return list;
        }

        // ---- web effects (M6) ----------------------------------------------------------

        /* .pc.deal on a level's first draw: from scale .72, 8 pt up and transparent,
           .34s cubic-bezier(.2,.9,.3,1.15), each piece (x + y) * 22 ms later. */
        public void Deal()
        {
            foreach (var pv in _pieces.Values)
            {
                var p = pv;
                var c = p.Cells[0];
                float delay = (c.X + c.Y) * .022f, total = delay + .34f;
                p.SetDeal(.72f, -8f);
                p.SetAlpha(0);
                Tweens.Run((p, "deal"), total, t =>
                {
                    if (p == null) return;
                    float k = Mathf.Clamp01((t * total - delay) / .34f);
                    float e = Tweens.Deal(k);
                    p.SetDeal(Mathf.LerpUnclamped(.72f, 1f, e), Mathf.LerpUnclamped(-8f, 0f, e));
                    p.SetAlpha(Mathf.Clamp01(e));
                }, () => { if (p != null) { p.SetDeal(1, 0); p.SetAlpha(1); } });
            }
        }

        /* PM_74: the dive comes out of the whole picture: the pieces are already in place (no deal). */
        public void SkipDeal()
        {
            foreach (var pv in _pieces.Values)
            {
                if (pv == null) continue;
                Tweens.Kill((pv, "deal"));
                pv.SetDeal(1, 0); pv.SetAlpha(1);
            }
        }

        /* .pc.clang: a pinned piece pressed shakes -3, +3 pt over .3s. */
        public void Clang(int piece)
        {
            if (_ropes.TryGetValue(piece, out var rope) && rope != null) rope.Kick();
            if (!_pieces.TryGetValue(piece, out var pv)) return;
            Tweens.Run((pv, "clang"), .3f, t =>
            {
                float x = t < .25f ? Mathf.SmoothStep(0, -3f, t / .25f) : t < .6f ? Mathf.SmoothStep(-3f, 3f, (t - .25f) / .35f) : Mathf.SmoothStep(3f, 0f, (t - .6f) / .4f);   // PM_86: each swing eased
                if (pv != null) pv.SetOffset(new Vector2(x, 0));
            }, () => { if (pv != null) pv.SetOffset(Vector2.zero); });
        }

        // Presentation-only rejection: no session command, sound, haptic or jam.
        public void TutorialShake(int piece, Dir direction)
        {
            if (_ropes.TryGetValue(piece, out var rope) && rope != null) rope.Kick();
            SetBlocker(-1);
            _dragged = -1;
            CancelStrips127();
            if (!_pieces.TryGetValue(piece, out var pv)) return;
            Tweens.Kill(pv);
            pv.SetLift(0);
            pv.SortingOrder = HomeOrder(piece);
            RopeHome(rope);   // PM_139: the piece's order moved its rope too
            var axis = new Vector2(direction.Dx(), direction.Dy());
            Tweens.Run(pv, .25f, t =>
            {
                if (pv != null) pv.SetOffset(axis * (Mathf.Sin(t * Mathf.PI * 6) * 3 * (1 - t)));
            }, () => { if (pv != null) pv.SetOffset(Vector2.zero); });
        }

        /* PM_130 §2.2: the lock lesson's first box: the locked piece tries to slide (a fifth of a cell), the lock rattles
           against it, it comes back. Only graphics (0.9 s). */
        public void LockTry130(int piece, Dir direction)
        {
            if (!_pieces.TryGetValue(piece, out var pv) || pv == null) return;
            if (_nails.TryGetValue(piece, out var badge)) badge.Warn();
            var axis = new Vector2(direction.Dx(), direction.Dy()) * Cell;
            Tweens.Run((pv, "locktry"), .9f, t =>
            {
                if (pv == null) return;
                float k = t * .9f, off;
                if (k < .22f) off = .2f * Mathf.SmoothStep(0, 1, k / .22f);
                else if (k < .5f) off = .2f - .03f * Mathf.Abs(Mathf.Sin((k - .22f) * 34));
                else off = .2f * (1 - Mathf.SmoothStep(0, 1, (k - .5f) / .4f));
                pv.SetOffset(axis * off);
            }, () => { if (pv != null) pv.SetOffset(Vector2.zero); });
        }

        /* PM_130 §2.4: "See? Both dropped.": every bomb's badge pops and shakes. */
        public void ShakeBombs130()
        {
            foreach (var kv in _bombs)
            {
                var badge = kv.Value;
                if (badge?.Root == null) continue;
                badge.Tick();
                var root = badge.Root; var home = root.localPosition;
                Tweens.Run((root, "shake130"), .55f, t =>
                {
                    if (root == null) return;
                    root.localPosition = home + new Vector3(Mathf.Sin(t * Mathf.PI * 9) * 3.5f * (1 - t), 0, 0);
                }, () => { if (root != null) root.localPosition = home; });
            }
        }

        /* .pc.popped: a freed piece flashes bright with an amber glow, .5s ease. */
        void Popped(int piece)
        {
            if (!_pieces.TryGetValue(piece, out var pv)) return;
            var amber = Draw.Hex("#f0a742");
            Tweens.Run((pv, "pop"), .5f, t =>
            {
                if (pv == null) return;
                float k = 1 - Tweens.Ease(t);
                pv.SetFlash(.55f * k);
                pv.SetGlow(amber, k);
            }, () => { if (pv != null) { pv.SetFlash(0); pv.SetGlow(Vector4.zero, 0); } });
        }

        Vector2 Center(Cell c) => new Vector2((c.X + .5f) * Cell, (c.Y + .5f) * Cell);

        // ---- hit testing ------------------------------------------------------------

        /* The present piece under a screen point (points, y down), or -1. */
        public int PieceAt(Vector2 screenPt)
        {
            var p = screenPt - Origin;
            int x = Mathf.FloorToInt(p.x / Cell), y = Mathf.FloorToInt(p.y / Cell);
            return Session.Board.PieceAt(new Cell(x, y));
        }

        public bool Contains(Vector2 screenPt)
        {
            var p = screenPt - Origin;
            return p.x >= -18 && p.y >= -18 && p.x <= Size.x + 18 && p.y <= Size.y + 18;
        }

        // ---- drag ---------------------------------------------------------------------

        /* Called every frame while a drag is active: the piece sits exactly at
           the finger (no smoothing), lifted, with the blocking piece glowing. */
        static readonly Unity.Profiling.ProfilerMarker MShow126 = new Unity.Profiling.ProfilerMarker("RS.ShowDrag"), MEnd126 = new Unity.Profiling.ProfilerMarker("RS.EndDrag"), MBoardEvent126 = new Unity.Profiling.ProfilerMarker("RS.BoardEvent");   // PM_126 §18
        /* The piece taken by the finger: over every piece, its chain with it (the chain's anchors stay in the marks'
           layer, PM_139). Settle139: back home (the end of a snap back). */
        void Lift139(PieceView pv)
        {
            Tweens.Kill(pv);
            Tweens.Kill((pv, "deal"));
            pv.transform.localScale = Vector3.one; pv.ResetShape();
            pv.SetAlpha(1);
            pv.SortingOrder = LiftOrder;   // moves every sprite under the piece by as much (the rope's too): the rope after it
            pv.SetLift(1);
            if (_ropes.TryGetValue(pv.Index, out var rope) && rope != null) { rope.Kick(); RopeHome(rope); }
        }
        public void Lift139(int piece) { if (_pieces.TryGetValue(piece, out var pv)) Lift139(pv); }
        public void Settle139(int piece)
        {
            if (!_pieces.TryGetValue(piece, out var pv)) return;
            pv.SetOffset(Vector2.zero); pv.SortingOrder = HomeOrder(piece); pv.SetLift(0);
            RopeHome(_ropes.TryGetValue(piece, out var rope) ? rope : null);
        }

        public void ShowDrag(DragModel drag)
        {
            using var _m126 = MShow126.Auto();
            if (!drag.Active || !_pieces.TryGetValue(drag.Piece, out var pv)) return;
            if (_dragged != drag.Piece)
            {
                _dragged = drag.Piece;
                _dragSpeed = 0; _dragAt = -1;
                Lift139(pv);
            }
            var d = drag.Direction;
            float shown = drag.Offset;
            if (d.HasValue && !drag.Limit.Exit)
            {
                // PM_75: a stuck piece follows the finger up to where it really touches, knocks once there
                if (_contactPiece != drag.Piece || _contactDir != d.Value)
                {
                    _contactPiece = drag.Piece; _contactDir = d.Value; _contactKnocked = false;
                    _contactCells = Contact.Distance(Session.Board, drag.Piece, d.Value, drag.Limit);
                }
                if (_contactCells >= SlamMin)
                {
                    float reach = _contactCells * Cell;
                    shown = Mathf.Min(drag.Pull, reach);
                    if (drag.Pull >= reach && !_contactKnocked) { _contactKnocked = true; Knock(drag.Piece, d.Value, drag.Limit.Blocker); }
                }
                // PM_137 §3 (the chain lesson's first push, 7: no red): a piece already touching what stops it shows the
                // red contact too (the release's knock is skipped once the drag has knocked)
                else if (drag.Blocker >= 0 && !_contactKnocked) { _contactKnocked = true; FlashBlocker(drag.Blocker); Touched131?.Invoke(drag.Piece, d.Value); }
            }
            else _contactPiece = -1;
            pv.SetOffset(d.HasValue ? new Vector2(d.Value.Dx(), d.Value.Dy()) * shown : Vector2.zero);
            DragStrips127(drag);
            // release speed for the exit trail: smoothed over the last frames of the drag
            float now = Time.unscaledTime;
            if (_dragAt >= 0 && now > _dragAt)
            {
                float v = (pv.Offset - _dragOffset).magnitude / (now - _dragAt);
                _dragSpeed = Mathf.Lerp(_dragSpeed, v, Mathf.Clamp01((now - _dragAt) / .05f));
            }
            _dragAt = now; _dragOffset = pv.Offset;
            SetBlocker(-1);   // PM_75: no lasting red; the piece in the way flashes once at the contact
        }

        // ---- PM_75: a stuck piece slides to where it touches ------------------------------
        public const float SlamMin = .06f;                 // less room than this (interlocked): the short jiggle
        public const float Squash = .06f, HoldSeconds = .08f, SquashSeconds = .05f, SpringSeconds = .34f;
        /* The moment a stuck piece touches what stops it (the knock sound and the haptic). */
        public System.Action<int> ContactHit;
        /* PM_100 §2: a stuck piece with room sets off towards its contact: (piece, the slide's seconds to the contact). */
        public System.Action<int, float> SlideStart;
        int _contactPiece = -1;
        Dir _contactDir;
        float _contactCells;
        bool _contactKnocked;

        /* True when a pull of `piece` towards `dir` will slide visibly before it stops (the jam's sound then waits
           for the contact). */
        public bool WillSlide(int piece, Dir? dir) =>
            dir.HasValue && Session.Board.IsPresent(piece) && Session.NailAt(piece) <= 0 &&
            !TravelRule.Limit(Session.Board, piece, dir.Value).Exit && Contact.Distance(Session.Board, piece, dir.Value) >= SlamMin;

        /* PM_105: the knock being raised (ContactHit) is against a red wall / is a chained pair's. */
        public bool LastContactWall { get; private set; }
        public bool LastContactChained { get; private set; }
        /* PM_105: what stops `piece` towards `dir` is a red wall (a sealed lane), not a piece. */
        public bool StopsAtWall(int piece, Dir dir)
        {
            if (!Session.Board.IsPresent(piece)) return false;
            var l = TravelRule.Limit(Session.Board, piece, dir);
            return !l.Exit && l.Hard && l.Blocker < 0;
        }

        /* PM_131 §4.2: the moment a stuck piece touches what stops it (the red contact, GameRoot.Contact131). */
        public System.Action<int, Dir> Touched131;

        void Knock(int piece, Dir dir, int blocker)
        {
            Touched131?.Invoke(piece, dir);
            LastContactWall = blocker < 0 && StopsAtWall(piece, dir);
            LastContactChained = IsChained(piece);
            if (blocker >= 0) FlashBlocker(blocker);
            // PM_105: a chained pair's knock pulls its chain taut: it shakes
            if (_ropes.TryGetValue(piece, out var rope) && rope != null) rope.Kick();
            ContactHit?.Invoke(piece);
        }

        void FlashBlocker(int piece)
        {
            if (!_pieces.TryGetValue(piece, out var pv)) return;
            var coral = Draw.Hex("#e8674c");
            Tweens.Run((pv, "contact"), .32f, t => { if (pv != null) pv.SetGlow(coral, (1 - t) * (1 - t)); },
                () => { if (pv != null) pv.SetGlow(Vector4.zero, 0); });
        }

        /* The edge of the piece that leads towards dir, at home, in board layout points: the squash keeps it on
           the contact. */
        Vector2 LeadingEdge(int piece, Dir dir)
        {
            var cells = Session.Level.Pieces[piece];
            int x0 = int.MaxValue, y0 = int.MaxValue, x1 = int.MinValue, y1 = int.MinValue;
            foreach (var c in cells) { x0 = Mathf.Min(x0, c.X); y0 = Mathf.Min(y0, c.Y); x1 = Mathf.Max(x1, c.X + 1); y1 = Mathf.Max(y1, c.Y + 1); }
            var center = new Vector2(x0 + x1, y0 + y1) * .5f * Cell;
            var half = new Vector2(x1 - x0, y1 - y0) * .5f * Cell;
            return center + Vector2.Scale(new Vector2(dir.Dx(), dir.Dy()), half);
        }

        void SetSquash(PieceView pv, Vector2 offset, Vector2 axis, Vector2 anchor, float amount)
        {
            var scale = axis.x != 0 ? new Vector2(1 - amount, 1 + amount * .5f) : new Vector2(1 + amount * .5f, 1 - amount);
            pv.transform.localScale = new Vector3(scale.x, scale.y, 1);
            pv.transform.localPosition = Draw.W(offset + Vector2.Scale(anchor + offset, Vector2.one - scale));
        }

        /* Slide to the contact (a light acceleration, like a thrown piece), squash 6 % against it, knock, hold,
           then spring back home. slideIn false: it is already there (the finger took it). */
        void Slam(PieceView pv, int piece, Dir dir, float contactCells, bool slideIn, float releaseSpeed = 0)
        {
            if (Rubber > 0) { RubberKnock(pv, piece, dir, contactCells * Cell, slideIn, true, releaseSpeed); return; }
            var axis = new Vector2(dir.Dx(), dir.Dy());
            float from = Mathf.Max(0, Vector2.Dot(pv.Offset, axis)), reach = contactCells * Cell;
            int blocker = TravelRule.Limit(Session.Board, piece, dir).Blocker;
            var anchor = LeadingEdge(piece, dir);
            int home = HomeOrder(piece);
            _ropes.TryGetValue(piece, out var rope);
            Tweens.Kill(pv);
            int oldFrames = 0, oldSlow = 0, oldStart = Time.frameCount; float oldMax = 0;
            void Count() { if (!RubberLog || Time.frameCount == oldStart) return; float dt = Time.unscaledDeltaTime * 1000; oldFrames++; if (dt > 20) oldSlow++; oldMax = Mathf.Max(oldMax, dt); }
            void Bounce()
            {
                if (pv == null) return;
                if (slideIn) Knock(piece, dir, blocker);
                float total = SquashSeconds + HoldSeconds + SpringSeconds;
                Tweens.Run(pv, total, k =>
                {
                    if (pv == null) return;
                    Count();
                    float s = k * total;
                    if (s < SquashSeconds + HoldSeconds)
                        SetSquash(pv, axis * reach, axis, anchor, Squash * Mathf.Clamp01(s / SquashSeconds));
                    else
                    {
                        float u = (s - SquashSeconds - HoldSeconds) / SpringSeconds;
                        var at = Vector2.LerpUnclamped(axis * reach, Vector2.zero, Tweens.Settle(u));
                        SetSquash(pv, at, axis, anchor, Squash * Mathf.Clamp01(1 - u / .35f));
                        pv.SetLift(1 - u);
                    }
                }, () =>
                {
                    if (RubberLog) Debug.Log($"[lastik] piece {piece} PM_75 slam, frames {oldFrames}, over 20 ms {oldSlow}, longest {oldMax:0.0} ms");
                    if (pv == null) return;
                    pv.transform.localScale = Vector3.one; pv.ResetShape(); pv.SetOffset(Vector2.zero);
                    pv.SortingOrder = home; pv.SetLift(0);
                    RopeHome(rope);
                });
            }
            if (!slideIn) { pv.SetOffset(axis * reach); Bounce(); return; }
            float seconds = Mathf.Clamp(.07f + .15f * Mathf.Max(0, reach - from) / Cell, .08f, .28f);
            Tweens.Run(pv, seconds, t => { Count(); if (pv != null) pv.SetOffset(axis * Mathf.Lerp(from, reach, t * (.55f + .45f * t))); }, Bounce);
        }

        // ---- PM_93: the rubber knock --------------------------------------------------
        /* Zeyd: "Like rubber: it goes, hits the wall, squashes right down, then opens and springs back into its place.
           A toy." The piece stretches a little as it slides (with its speed), squashes against what stops it (about
           the touching edge: that side stays, the far side comes in, the other way it widens: the area kept), opens
           and springs back past its place once (~4 % of a cell) and settles. With no room it nudges in 8 % of a
           cell, squashes less and springs back, shorter. The picture, the tabs, the nail and the bomb badges scale
           with the piece (one transform). A new touch stops it at once (ShowDrag). */
        public static float Rubber = 2;          // &lastik= (the level: 1 PM_93, 1.5 deeper, 2 most, with two swings, PM_95: the default; 0: PM_75's knock)
        public static float RubberSeconds = -1;  // &lastiksure= (s): from the contact on (the squash and the way back)
        public static bool RubberLog;            // &lastiklog=1: one [lastik] line a knock, at its end (a log a frame would itself make long frames)
        const float RubberStretch = .07f, RubberSquash = .20f, RubberOver = .04f, RubberNudge = .08f;
        const float SquashIn = .055f, SquashHold = .02f, SpringBack = .28f, NudgeIn = .06f, NudgeSquashIn = .045f, NudgeBack = .2f;
        /* PM_94: the levels (&lastik=1, 1.5, 2; between them straight, below 1 down to nothing, above 2 on):
           the squash on the axis, the widening the other way, the pass of home (cells), the second swing (0..1). */
        static float RubberLevel(float r, float at1, float at15, float at2) =>
            r <= 1 ? at1 * r : r <= 1.5f ? Mathf.Lerp(at1, at15, (r - 1) / .5f) : Mathf.LerpUnclamped(at15, at2, (r - 1.5f) / .5f);
        public static float RubberSquashAt(float r) => RubberLevel(r, RubberSquash, .29f, .38f);
        static float RubberWidenAt(float r) => RubberLevel(r, .118f, .15f, .19f);
        static float RubberOverAt(float r) => RubberLevel(r, RubberOver, .06f, .08f);
        static float RubberWobbleAt(float r) => r <= 1.5f ? 0 : Mathf.Clamp01((r - 1.5f) / .5f);
        float _rubberWiden = .5f;   // across = along^-this when squashed (PM_93: .5, the area kept)
        /* PM_94 §1: the way to the contact: at once at speed (the finger's, at least what crosses a cell in .07 s
           and two in .11 s), a little faster on to the contact (no ease in, none out). */
        const float RubberRise = 1.3f;   // the speed at the contact / at the start

        /* The piece's shape: its leading edge `lead` points along the axis from home, `along` its length on the axis
           (1 at rest) about that edge, the other way 1 / sqrt(along). */
        void SetRubber(PieceView pv, Vector2 axis, Vector2 anchor, float lead, float along, float[] cellWeights = null)
        {
            along = Mathf.Max(.3f, along);
            float across = Mathf.Pow(along, along < 1 ? -_rubberWiden : -.5f);
            var scale = axis.x != 0 ? new Vector2(along, across) : new Vector2(across, along);
            if (pv.Cells.Length > 1 && ChainPerCell)
            {
                // PM_105: a chained pair slides as one; each cell squashes and stretches about its own leading edge
                pv.transform.localScale = Vector3.one;
                pv.SetCellScale(scale, axis * (Cell * .5f), cellWeights);
                pv.transform.localPosition = Draw.W(axis * lead);
                return;
            }
            pv.transform.localScale = new Vector3(scale.x, scale.y, 1);
            pv.transform.localPosition = Draw.W(axis * lead + Vector2.Scale(anchor, Vector2.one - scale));
        }

        /* PM_105: a chained pair deforms cell by cell (false: PM_93's whole-piece scale, the bug: the far end flew). */
        public static bool ChainPerCell = true;
        /* PM_105: the cell of a chained pair that does not touch squashes this share of the one that does. */
        public const float ChainFarShare = .3f;
        /* PM_105: a chained pair passes home on the way back by at most this (cells; PM_94's lastik 2 rule). */
        public const float ChainOver = .06f;
        /* PM_105: a chained pair with no room squashed where it stood (.01 of a cell in); PM_126 §16 (Zeyd: "a chained
           piece that sticks does no rubber like the others"): it is nudged in like a single piece (8 %), each cell
           squashing about its own edge (ChainPerCell keeps the far end from flying). */
        public const float ChainNudge = .08f;

        /* PM_105: per cell of a chained pair, how much of the knock's squash it takes: 1 for the cell that touches
           (the blocker's, else the one furthest along dir), ChainFarShare for the other. Null for a single cell. */
        float[] ContactWeights(int piece, Dir dir, TravelLimit limit)
        {
            var cells = Session.Level.Pieces[piece];
            if (cells.Length < 2) return null;
            int best = -1;
            if (!limit.Exit && limit.Blocker >= 0)
                for (int i = 0; i < cells.Length; i++)
                    if (Session.Board.PieceAt(cells[i].Step(dir, limit.Cells + 1)) == limit.Blocker) { best = i; break; }
            if (best < 0)
            {
                float far = float.MinValue;
                for (int i = 0; i < cells.Length; i++)
                {
                    float d = cells[i].X * dir.Dx() + cells[i].Y * dir.Dy();
                    if (d > far) { far = d; best = i; }
                }
            }
            var w = new float[cells.Length];
            for (int i = 0; i < w.Length; i++) w[i] = i == best ? 1 : ChainFarShare;
            return w;
        }

        /* reach: where the leading edge touches (points from home); slideIn: it slides there first (else the finger
           took it there); gap: a piece with room (else the short nudge). */
        void RubberKnock(PieceView pv, int piece, Dir dir, float reach, bool slideIn, bool gap, float releaseSpeed = 0)
        {
            var axis = new Vector2(dir.Dx(), dir.Dy());
            float from = Mathf.Clamp(Vector2.Dot(pv.Offset, axis), 0, reach);
            var limit = TravelRule.Limit(Session.Board, piece, dir);
            int blocker = limit.Exit ? -1 : limit.Blocker;
            var anchor = LeadingEdge(piece, dir);
            int home = HomeOrder(piece);
            _ropes.TryGetValue(piece, out var rope);
            Tweens.Kill(pv);
            Tweens.Kill((pv, "clang"));   // PM_106 §4: a locked piece's press jiggle gives way to the rubber
            bool chained = pv.Cells.Length > 1 && ChainPerCell;
            var weights = chained ? ContactWeights(piece, dir, limit) : null;
            float wobble = RubberWobbleAt(Rubber);
            float backX = 1 + .1f * wobble;   // PM_94: room for the second swing (the whole knock still <= .5 s)
            float k = RubberSeconds > 0 ? RubberSeconds / (gap ? SquashIn + SquashHold + SpringBack * backX : NudgeSquashIn + SquashHold + NudgeBack * backX) : 1;
            float dist = Mathf.Max(0, reach - from), slide;
            if (!slideIn) slide = 0;
            else if (!gap) slide = NudgeIn;
            else
            {
                // PM_94 §1: the speed it starts with (the finger's when faster), a third more by the contact
                float plan = Mathf.Clamp(.03f + .04f * dist / Cell, .035f, Mathf.Max(.035f, Mathf.Min(.145f, .5f - (SquashIn + SquashHold + SpringBack * backX) * k)));   // the whole knock <= .5 s
                float v0 = Mathf.Max(2 * dist / (plan * (1 + RubberRise)), releaseSpeed);
                slide = Mathf.Max(.03f, 2 * dist / (v0 * (1 + RubberRise)));
            }
            float squashIn = (gap ? SquashIn : NudgeSquashIn) * k, hold = SquashHold * k, back = (gap ? SpringBack : NudgeBack) * backX * k;
            // PM_106 §4: every jam squashes alike, with room or none (the nudge squashed 55 % of it: "no rubber at the wall")
            float squash1 = RubberSquashAt(Rubber), squash = squash1;
            _rubberWiden = squash1 > 1e-3f ? Mathf.Log(1 + RubberWidenAt(Rubber)) / -Mathf.Log(1 - Mathf.Min(.9f, squash1)) : .5f;
            float stretchMax = RubberStretch * Rubber;
            float vRef = 6 * Cell;   // pt/s at which the stretch is full
            // the way back: a spring from the contact, damped so it passes home by ~4 % of a cell once (PM_94: 6 % at
            // 1.5, 8 % at 2); at 2 from that pass on a looser, quicker one: a second swing (below 1.5 the same spring)
            float over = Mathf.Clamp((chained ? Mathf.Min(ChainOver, RubberOverAt(Rubber)) : RubberOverAt(Rubber)) * Cell / Mathf.Max(1e-3f, reach), .005f, .3f);
            float Zeta(float o) { float ln = Mathf.Log(o); return -ln / Mathf.Sqrt(Mathf.PI * Mathf.PI + ln * ln); }
            float zeta = Zeta(over);
            float omega = 4.2f / (zeta * Mathf.Max(.05f, back)) * (1 + .25f * wobble), wd = omega * Mathf.Sqrt(1 - zeta * zeta);
            float t1 = Mathf.PI / wd;                                   // the pass of home: the spring at rest there
            float zeta2 = Zeta(Mathf.Lerp(over, .4f, wobble));
            float wd2 = wd * (1 + 1.2f * wobble), omega2 = wd2 / Mathf.Sqrt(1 - zeta2 * zeta2);
            float Osc(float a, float z, float w, float t) => a * Mathf.Exp(-z * w * t) * (Mathf.Cos(w * Mathf.Sqrt(1 - z * z) * t) + z / Mathf.Sqrt(1 - z * z) * Mathf.Sin(w * Mathf.Sqrt(1 - z * z) * t));
            float OscV(float a, float z, float w, float t) => -a * w / Mathf.Sqrt(1 - z * z) * Mathf.Exp(-z * w * t) * Mathf.Sin(w * Mathf.Sqrt(1 - z * z) * t);
            float pass = Osc(reach, zeta, omega, t1);
            float Spring(float t) => wobble <= 0 || t < t1 ? Osc(reach, zeta, omega, t) : Osc(pass, zeta2, omega2, t - t1);
            float SpringV(float t) => wobble <= 0 || t < t1 ? OscV(reach, zeta, omega, t) : OscV(pass, zeta2, omega2, t - t1);
            // the slide's speed at the contact
            float speed0 = slide <= 0 ? 0 : gap ? dist / slide * 2 * RubberRise / (1 + RubberRise) : 1.45f * dist / slide;
            float impact = Mathf.Min(1, speed0 / vRef) * stretchMax;
            float total = slide + squashIn + hold + back;
            bool knocked = !slideIn;
            if (slideIn && gap && slide > 0) SlideStart?.Invoke(piece, slide);
            System.Text.StringBuilder log = RubberLog ? new System.Text.StringBuilder() : null;
            int frames = 0, slow = 0, startFrame = Time.frameCount; float maxDt = 0, releaseDt = -1;
            float before = (Time.realtimeSinceStartup - Time.unscaledTime) * 1000;   // of the release's frame, before the knock began
            var dts = log != null ? new System.Text.StringBuilder() : null;
            if (!slideIn && gap) Knock(piece, dir, blocker);
            else if (!slideIn && blocker >= 0) FlashBlocker(blocker);
            Tweens.Run(pv, total, u =>
            {
                if (pv == null) return;
                float t = u * total, lead, along;
                if (t < slide && gap)
                {
                    // PM_94 §1: at speed from the first frame (the speed rising a little), stretched at once
                    float x = t / slide;
                    lead = from + dist * (2 * x + (RubberRise - 1) * x * x) / (1 + RubberRise);
                    float v = dist / slide * 2 * (1 + (RubberRise - 1) * x) / (1 + RubberRise);
                    along = 1 + Mathf.Min(1, v / vRef) * stretchMax * SmoothStep01(t / .025f);
                }
                else if (t < slide)
                {
                    float x = t / slide;
                    lead = Mathf.Lerp(from, reach, x * (.55f + .45f * x));
                    float v = (reach - from) * (.55f + .9f * x) / slide;
                    along = 1 + Mathf.Min(1, v / vRef) * stretchMax;
                }
                else
                {
                    if (!knocked) { knocked = true; if (gap) Knock(piece, dir, blocker); else { if (blocker >= 0) FlashBlocker(blocker); Touched131?.Invoke(piece, dir); } }
                    float c = t - slide;
                    if (c < squashIn + hold)
                    {
                        float x = Mathf.Clamp01(c / Mathf.Max(1e-3f, squashIn));
                        lead = reach;
                        along = Mathf.Lerp(1 + impact, 1 - squash, 1 - (1 - x) * (1 - x));
                    }
                    else
                    {
                        float b = c - squashIn - hold, x = b / Mathf.Max(1e-3f, back);
                        float fade = x < .85f ? 1 : 1 - SmoothStep01((x - .85f) / .15f);   // exactly home at the end
                        lead = Spring(b) * fade;
                        float open = Mathf.Max(.05f, .09f * k);
                        float sq = -squash * (1 - SmoothStep01(b / open));
                        along = 1 + sq + Mathf.Min(1, Mathf.Abs(SpringV(b)) / vRef) * stretchMax * fade;
                        pv.SetLift(1 - x);
                    }
                }
                SetRubber(pv, axis, anchor, lead, along, weights);
                if (log != null)
                {
                    // the knock's own frames; the release's frame (the touch, the jam's sound, its row) is the one before
                    float dt = Time.unscaledDeltaTime * 1000;
                    if (Time.frameCount == startFrame) releaseDt = Mathf.Max(releaseDt, dt);
                    else { frames++; if (dt > 20) slow++; maxDt = Mathf.Max(maxDt, dt); dts.Append(' ').Append(dt.ToString("0")); }
                    log.Append(' ').Append(t.ToString("0.000")).Append(':').Append((lead / Cell).ToString("0.000")).Append('/').Append(along.ToString("0.000"));
                }
            }, () =>
            {
                if (log != null) Debug.Log($"[lastik] piece {piece} {(gap ? "gap" : "nudge")} level {Rubber:0.##} {total:0.000} s (slide {slide:0.000}, release {releaseSpeed / Cell:0.0} cells/s), frames {frames}, over 20 ms {slow}, longest {maxDt:0.0} ms (the release's frame before it {releaseDt:0.0} ms; in the release's own frame {before:0.0} ms went before the knock began); frames ms{dts}; t:lead(cells)/along{log}");
                if (pv == null) return;
                pv.transform.localScale = Vector3.one; pv.ResetShape(); pv.SetOffset(Vector2.zero);
                pv.SortingOrder = home; pv.SetLift(0);
                RopeHome(rope);
            });
        }

        /* PM_105: the fastest chain on the board (cells/s), for its rattle. */
        public float ChainMotion
        {
            get
            {
                float m = 0;
                foreach (var r in _ropes.Values) if (r != null) m = Mathf.Max(m, r.Motion);
                // PM_107 §B: a chained pair sliding out: its chain still rattles until the piece is gone
                _leavingRopes.RemoveAll(r => r == null);
                foreach (var r in _leavingRopes) m = Mathf.Max(m, r.Motion);
                return m;
            }
        }
        /* PM_107 §B: the ropes of chained pairs on their way out (no longer on the board, still moving, still heard). */
        readonly List<ChainRope> _leavingRopes = new List<ChainRope>();
        /* PM_105: the piece is a chained pair. */
        public bool IsChained(int piece) => piece >= 0 && piece < Session.Level.Pieces.Count && Session.Level.Pieces[piece].Length > 1;

        static float SmoothStep01(float x) { x = Mathf.Clamp01(x); return x * x * (3 - 2 * x); }

        public void EndDrag(int piece, DragRelease result, Dir dir, int travelCells, bool autoSlide = false)
        {
            using var _m126 = MEnd126.Auto();
            EndStrips127(piece, result, dir);
            SetBlocker(-1);
            if (_ropes.TryGetValue(piece, out var rope) && rope != null) rope.Kick();
            _dragged = -1;
            float releaseSpeed = _dragAt >= 0 && Time.unscaledTime - _dragAt < .12f ? _dragSpeed : 0;
            _dragAt = -1;
            if (!_pieces.TryGetValue(piece, out var pv)) return;
            if (result == DragRelease.Exited) { FlyOut(pv, dir, travelCells, true, releaseSpeed); return; }

            if (Session.Board.IsPresent(piece) && Session.NailAt(piece) <= 0)
            {
                // PM_75: a thrown stuck piece slides to where it touches; one the finger already took there bounces
                var stop = TravelRule.Limit(Session.Board, piece, dir);
                float contact = stop.Exit ? -1 : Contact.Distance(Session.Board, piece, dir, stop);
                bool touched = _contactPiece == piece && _contactKnocked && contact >= SlamMin;
                _contactPiece = -1;
                if (contact >= SlamMin && (autoSlide || touched)) { Slam(pv, piece, dir, contact, !touched, releaseSpeed); return; }
            }
            _contactPiece = -1;
            // PM_106 §4: a locked piece flicked towards an open way out knocks too (it sprang back with no rubber)
            if (Rubber > 0 && Session.Board.IsPresent(piece) && travelCells == 0 &&
                (Session.NailAt(piece) > 0 || (!TravelRule.Limit(Session.Board, piece, dir).Exit && Contact.Distance(Session.Board, piece, dir) < SlamMin)))
            {
                // PM_93: no room (or a nail): a nudge into what stops it, a squash, a spring back (held there by the
                // finger: from where it is)
                bool thrown = autoSlide, held = result == DragRelease.SnappedBack && pv.Offset.magnitude <= DragModel.GiveHard * Cell + .5f;
                float at = thrown ? (IsChained(piece) && ChainPerCell ? ChainNudge : RubberNudge) * Cell : Mathf.Max(.02f * Cell, Vector2.Dot(pv.Offset, new Vector2(dir.Dx(), dir.Dy())));
                if (thrown || held) { RubberKnock(pv, piece, dir, at, thrown, false); return; }
            }
            if (autoSlide)
            {
                var start = pv.Offset;
                var axis = new Vector2(dir.Dx(), dir.Dy());
                var stop = axis * Mathf.Max(Vector2.Dot(start, axis), (travelCells + (travelCells == 0 ? DragModel.JamGive : DragModel.GiveHard)) * Cell);
                int jammedBy = Session.Board.IsPresent(piece) ? TravelRule.Limit(Session.Board, piece, dir).Blocker : -1;
                Tweens.Run(pv, .18f, t =>
                {
                    if (pv != null) pv.SetOffset(Vector2.Lerp(start, stop, t * t));
                }, () => { if (jammedBy >= 0) FlashBlocker(jammedBy); if (pv != null) EndDrag(piece, DragRelease.SnappedBack, dir, travelCells); });
                return;
            }

            // .pc.snap: transform .22s cubic-bezier(.34,1.4,.5,1)
            var from = pv.Offset;
            int home = HomeOrder(piece);
            // PM_63: a jam (no travel) springs back in .18 s, at most two swings; a released drag keeps the web's .22 s.
            bool jam = travelCells == 0 && result == DragRelease.SnappedBack && from.magnitude <= DragModel.GiveHard * Cell + .5f;
            Tweens.Run(pv, jam ? .18f : .22f, t =>
            {
                pv.SetOffset(Vector2.LerpUnclamped(from, Vector2.zero, Tweens.Settle(t)));
                pv.SetLift(1 - t);
            }, () => { pv.SortingOrder = home; pv.SetLift(0); RopeHome(rope); });
        }

        /* PM_136 §2 (zincir c): the tabs on the board now, world points (x, y) and radius, each with its piece: a rope
           thins its links over the tabs of pieces not in it. Rebuilt at most every .2 s (pieces leave, the wand). */
        readonly System.Collections.Generic.List<(Vector2 at, float r, int owner)> _tabs136 = new System.Collections.Generic.List<(Vector2, float, int)>();
        float _tabsAt136 = -1;
        System.Collections.Generic.List<(Vector2 at, float r, int owner)> TabCircles136()
        {
            if (_tabsAt136 >= 0 && Time.unscaledTime - _tabsAt136 < .2f) return _tabs136;
            _tabsAt136 = Time.unscaledTime;
            _tabs136.Clear();
            var b = Session.Board; var l = b.Level;
            float r = (Cell * .18f + 3) * transform.lossyScale.x;
            for (int y = 0; y < l.Height; y++)
                for (int x = 0; x < l.Width; x++)
                {
                    int owner = b.PieceAt(new Cell(x, y));
                    if (owner < 0) continue;
                    foreach (var side in new[] { Dir.L, Dir.R, Dir.U, Dir.D })
                    {
                        var n = new Cell(x, y).Step(side);
                        if (!l.OnBoard(n) || b.PieceAt(n) == owner || TravelRule.EdgeOf(b, x, y, side) <= 0) continue;
                        var local = (new Vector2(x + .5f, y + .5f) + new Vector2(side.Dx(), side.Dy()) * .58f) * Cell;
                        _tabs136.Add((transform.TransformPoint(Draw.W(local)), r, owner));
                    }
                }
            return _tabs136;
        }

        int HomeOrder(int piece)
        {
            // PM_133_EK §5: a chained piece under every other piece (its rope's links over it, under them)
            // Legacy boost put the whole chained mesh (including its shadow) over neighbours.
            // T28 ropes have their own sorting order, so only the chain needs that priority.
            return PieceOrder + piece * PieceStride + (!(Art.T28 && Art.On) && Session.Level.Pieces[piece].Length > 1 ? ChainedBoost : 0);
        }

        /* PM_137 §3 (the blind viewer: "the counter is 13 while the pair still slides out"): a piece flying out is
           still on the board for the "Pieces" counter until its flight ends. */
        readonly List<(int piece, float until)> _flying137 = new List<(int, float)>();
        public int FlyingCells137
        {
            get
            {
                float now = Time.unscaledTime; int n = 0;
                for (int i = _flying137.Count - 1; i >= 0; i--)
                {
                    if (now >= _flying137[i].until) { _flying137.RemoveAt(i); continue; }
                    n += Session.Level.Pieces[_flying137[i].piece].Length;
                }
                return n;
            }
        }

        void FlyOut(PieceView pv, Dir dir, int travelCells, bool dragged = false, float releaseSpeed = 0)
        {
            bool pop = _juice != null;
            bool bomb = Session.Level.Bombs.ContainsKey(pv.Index);
            bool last = dragged && Session.IsOver && Session.Outcome == Outcome.Win;
            bool unlocked = dragged && _freedFrame == Time.frameCount;
            bool chained = Session.Level.Pieces[pv.Index].Length > 1;
            bool important = bomb || last || unlocked || chained;
            float breath = !dragged || !pop || Breath == BreathMode.None ? 0
                : important ? (last ? LastBreathSeconds : BreathSeconds)
                : Breath == BreathMode.Always ? LightBreathSeconds : 0;
            float total = FlySeconds + breath * (1 - BreathSpeed);
            FlyingUntil = Mathf.Max(FlyingUntil, Time.unscaledTime + total);
            _flying137.Add((pv.Index, Time.unscaledTime + total));
            if (dragged && _trail != null)
            {
                // the finger's speed at release; a piece pushed to a stop still gets a short trail
                float speed = Mathf.Max(releaseSpeed, Cell * 4);
                _trail.Begin(pv, new Vector2(dir.Dx(), dir.Dy()), speed, bomb ? ExitTrail.Gold : ToneOf(pv));
            }
            float clock = 0, lastReal = 0, slowFrom = -1;
            // Move the actual piece transform so the attached rope follows the slide.
            var from = pv.Offset;
            var axis = new Vector2(dir.Dx(), dir.Dy());
            var to = axis * ((travelCells + 2.6f) * Cell);
            var center = Vector2.zero;
            foreach (var c in pv.Cells) center += Center(c);
            center /= pv.Cells.Length;
            float edgeDistance = dir switch
            {
                Dir.L => center.x,
                Dir.R => Size.x - center.x,
                Dir.U => center.y,
                _ => Size.y - center.y
            };
            float burstDistance = Mathf.Max(0, edgeDistance - .15f * Cell);
            bool burstPending = pop;
            if (_ropes.TryGetValue(pv.Index, out var leaving) && leaving != null) _leavingRopes.Add(leaving);
            _ropes.Remove(pv.Index);
            _pieces.Remove(pv.Index);
            Tweens.Run(pv, total, real01 =>
            {
                // the piece's own clock: 20 % speed for `breath` seconds from the edge, easing back over the last 30 %
                float real = real01 * total, dt = real - lastReal; lastReal = real;
                float speed = 1;
                if (slowFrom >= 0 && real - slowFrom < breath)
                {
                    float k = (real - slowFrom) / breath;
                    speed = k < .7f ? BreathSpeed : Mathf.Lerp(BreathSpeed, 1, (k - .7f) / .3f);
                }
                clock = real01 >= 1 ? FlySeconds : Mathf.Min(FlySeconds, clock + dt * speed);
                float t = clock / FlySeconds;
                float progress = t * t;
                var offset = Vector2.LerpUnclamped(from, to, progress);
                float along = Vector2.Dot(offset, axis);
                if (burstPending && along >= burstDistance)
                {
                    burstPending = false;
                    _juice.ExitAt(pv, center + axis * burstDistance);
                    if (breath > 0) slowFrom = real;
                    if (dragged) { ExitSpeedCells = releaseSpeed / Mathf.Max(1e-3f, Cell); ExitBurst?.Invoke(pv.Index, bomb, last, unlocked); }
                }
                float puff = Mathf.Clamp01((along - (travelCells + .65f) * Cell) / (1.95f * Cell));
                float stretch = .07f * Mathf.Sin(t * Mathf.PI);
                var scale = dir == Dir.L || dir == Dir.R
                    ? new Vector2(1 + stretch, 1 - stretch * .4f)
                    : new Vector2(1 - stretch * .4f, 1 + stretch);
                scale *= 1 + puff * .12f;
                if (pop) scale *= 1 + .14f * Mathf.Sin(Mathf.Min(1, t / .45f) * Mathf.PI);
                if (pv.Cells.Length > 1 && ChainPerCell)
                {
                    // PM_105: a chained pair puffs cell by cell (about the pair's middle the far cell would jump)
                    pv.SetCellScale(scale, Vector2.zero);
                    pv.SetOffset(offset);
                    pv.SetAlpha(1 - puff);
                    return;
                }
                pv.transform.localScale = new Vector3(scale.x, scale.y, 1);
                // Scale about the piece centre rather than the board origin.
                pv.SetOffset(offset + center - Vector2.Scale(center, scale));
                pv.SetAlpha(1 - puff);
            }, () => Destroy(pv.gameObject));
        }

        /* The trail colour: the picture tone under the piece (the cell colours without a picture), a little
           livelier so it reads on the board. */
        Color ToneOf(PieceView pv)
        {
            var sum = Color.clear; int n = 0;
            foreach (var c in pv.Cells)
            {
                var uv = new Vector2((c.X + .5f) / Session.Level.Width, (c.Y + .5f) / Session.Level.Height);
                var cr = LevelImages.Crop(_image, (float)Session.Level.Width / Session.Level.Height);   // PM_89
                uv = new Vector2(cr.x + uv.x * cr.width, cr.y + uv.y * cr.height);   // a centred crop: either way up
                if (_image != null && LevelImages.Tone(_image, uv, out var tone)) sum += tone;
                else sum += PieceView.CellColor(Session.Level, c);
                n++;
            }
            var avg = n > 0 ? sum / n : Color.gray;
            Color.RGBToHSV(avg, out float h, out float sat, out float val);
            return Color.HSVToRGB(h, Mathf.Clamp(sat * 1.4f, .35f, 1f), Mathf.Clamp(val * 1.15f, .65f, 1f));
        }

        void SetBlocker(int piece)
        {
            if (piece == _blocker) return;
            if (_blocker >= 0 && _pieces.TryGetValue(_blocker, out var old)) old.SetGlow(Vector4.zero, 0);
            _blocker = piece;
            // .pc.blocker: drop-shadow(0 0 7px var(--coral))
            if (piece >= 0 && _pieces.TryGetValue(piece, out var pv)) pv.SetGlow(Draw.Hex("#e8674c"), 1);
        }

        // ---- scissors joints ----------------------------------------------------------

        readonly List<(Vector2 at, int x, int y, bool vertical, ShapeView view)> _joints =
            new List<(Vector2, int, int, bool, ShapeView)>();

        /* Web .joint: amber dots on the cuttable joints, pulsing, size max(14, S*.30). */
        public void ShowJoints(List<(int x, int y, bool vertical)> joints)
        {
            HideJoints();
            float d = Mathf.Max(14f, Cell * .30f);
            foreach (var (x, y, v) in joints)
            {
                var at = v ? new Vector2(x * Cell, (y + .5f) * Cell) : new Vector2((x + .5f) * Cell, y * Cell);
                var dot = ShapeView.Create(transform, "joint", new Vector2(d, d), 6, LiftOrder + 50).Radius(d / 2)
                    .Fill(Draw.Hex("#f0a742")).Stroke(Draw.Rgba(240, 167, 66, .3f), 3).Skin("joint-target", false);
                dot.transform.localPosition = Draw.W(at);
                _joints.Add((at, x, y, v, dot));
                Pulse(dot);
            }
        }

        // @keyframes pulse { 0%,100% scale 1; 50% scale 1.3 } 1.1s
        void Pulse(ShapeView dot) =>
            Tweens.Run(dot, 1.1f, t => { if (dot != null) dot.transform.localScale = Vector3.one * (1 + .3f * Mathf.Sin(t * Mathf.PI)); },
                       () => { if (dot != null) Pulse(dot); });

        public void HideJoints()
        {
            foreach (var j in _joints) { Tweens.Kill(j.view); if (j.view != null) Destroy(j.view.gameObject); }
            _joints.Clear();
        }

        /* Nearest joint within a 44pt touch target (22pt radius), or null. */
        public (int x, int y, bool vertical)? JointAt(Vector2 screenPt)
        {
            var p = screenPt - Origin;
            float best = 22f * 22f;
            (int, int, bool)? hit = null;
            foreach (var j in _joints)
            {
                float d2 = (j.at - p).sqrMagnitude;
                if (d2 <= best) { best = d2; hit = (j.x, j.y, j.vertical); }
            }
            return hit;
        }

        // ---- session events -----------------------------------------------------------

        void OnEvent(GameEvent e)
        {
            using var _m126b = MBoardEvent126.Auto();   // PM_126 §18
            if (_juice != null)
            {
                _pieces.TryGetValue(e.Piece, out var piece);
                _juice.OnEvent(e, piece);
            }
            switch (e.Kind)
            {
                case EventKind.PieceRemoved:
                    if (e.ByHammer && _ropes.TryGetValue(e.Piece, out var rope))
                    {
                        if (rope != null) rope.Break(transform);
                        _ropes.Remove(e.Piece);
                    }
                    // a drag-out is animated by EndDrag; anything else (hammer, M4) just leaves
                    if (e.ByHammer && _pieces.TryGetValue(e.Piece, out var hv))
                    {
                        if (_animatedBoosters) { if (Shatter74) HammerPop(hv); else HammerFall(hv); }
                        else FlyOut(hv, Dir.U, 0);
                    }
                    _nails.Remove(e.Piece);
                    _bombs.Remove(e.Piece);
                    break;
                case EventKind.ChainBroken:
                    BreakChainEnd132(e.Piece, e.Value);
                    break;
                case EventKind.NailsTicked:
                    RefreshNails();
                    foreach (var n in _nails.Values) n.Tick();
                    break;
                case EventKind.NailFreed:
                    _freedFrame = Time.frameCount;
                    RefreshNails();
                    Popped(e.Piece);
                    break;
                case EventKind.ValveReleased:
                    RefreshNails();
                    Popped(e.Piece);
                    break;
                case EventKind.Continued:
                    foreach (var b in _bombs) b.Value.Revive(Session.FuseAt(b.Key));
                    break;
                case EventKind.BombsTicked:
                    foreach (var b in _bombs) { b.Value.Fuse = Session.FuseAt(b.Key); b.Value.Tick(); }
                    break;
                case EventKind.JointCut:
                case EventKind.JointsReshuffled:
                    // PM_76: tabs the wand flattened melt away in light (the old outlines fade over the new ones)
                    if (e.Kind == EventKind.JointsReshuffled && Session.WandFlattened.Count > 0) MeltTabs(Session.WandFlattened);
                    // PM_131 §4.8: tabs the wand turned (not flattened) leave a faint copy of the old outline for .6 s
                    if (e.Kind == EventKind.JointsReshuffled) OldTabs131();
                    if (e.Kind == EventKind.JointsReshuffled && MeltLinger130 > 0) PopTabs136();
                    // PM_130 tur 1 (blind watcher on 6: "kesilen bağ görünmüyor"): the cut tab melts the same way, so the
                    // scissors' work is seen, not only read
                    if (e.Kind == EventKind.JointCut) MeltTabs(new[] { (e.X, e.Y, e.Vertical) });
                    // tabs moved: every piece's outline may have changed
                    foreach (var p in _pieces.Values) p.Rebuild(Session.Board);
                    break;
                case EventKind.Finished:
                    if (e.Outcome == Outcome.Bomb)
                        foreach (var b in _bombs)
                        {
                            if (Session.FuseAt(b.Key) > 0) continue;
                            // PM_133 §4: three red flashes, then the piece flies apart in shards with smoke
                            if (_pieces.TryGetValue(b.Key, out var bpv) && bpv != null)
                            {
                                var mid = Vector2.zero;
                                foreach (var c in bpv.Cells) mid += new Vector2(c.X + .5f, c.Y + .5f) * Cell;
                                mid /= Mathf.Max(1, bpv.Cells.Length);
                                Blast133.Play(bpv.transform, bpv, b.Value.Root, mid, Cell, BadgeOrder + 300);
                            }
                            else b.Value.Explode();
                        }
                    break;
            }
        }

        /* PM_76: the wand's flattening, slow and readable: the pieces around the flattened joints keep their old
           outline as a copy over the new one; the copy warms to gold, then fades (.95 s) while a soft light swells
           and dies on each joint. What disappears is exactly the tabs (and the sockets fill). */
        public const float MeltSeconds = .95f;
        /* PM_130 tur 1 (Codex 2, blind watchers on 6 and 25: the cut and the flattening were not seen): in a booster
           lesson the light stays on each changed joint, pulsing, this long after its swell, while "what happened" is
           read. Set by GameRoot at each booster's effect (0 outside the lessons). */
        public static float MeltLinger130;
        public const float OldTabsSeconds131 = .6f, OldTabsAlpha131 = .4f;
        public float OldTabsShownAt131 { get; private set; } = -1;
        void OldTabs131()
        {
            var touched = new System.Collections.Generic.HashSet<int>();
            var flat = new System.Collections.Generic.HashSet<(int, int, bool)>(Session.WandFlattened);
            foreach (var (x, y, vertical) in Session.WandChanged)
            {
                if (flat.Contains((x, y, vertical))) continue;
                int pa = Session.Board.PieceAt(vertical ? new Cell(x - 1, y) : new Cell(x, y - 1)), pb = Session.Board.PieceAt(new Cell(x, y));
                if (pa >= 0) touched.Add(pa);
                if (pb >= 0) touched.Add(pb);
            }
            if (touched.Count == 0) return;
            OldTabsShownAt131 = Time.unscaledTime;
            foreach (int piece in touched)
            {
                if (!_pieces.TryGetValue(piece, out var pv)) continue;
                var ghost = pv.Ghost(transform, HomeOrder(piece) + 2, ownMesh: true);
                var mesh = ghost.GetComponent<MeshFilter>().sharedMesh;
                PieceView.SetGhostAlpha(ghost, OldTabsAlpha131);
                Tweens.Run(ghost, OldTabsSeconds131, t =>
                {
                    if (ghost != null) PieceView.SetGhostAlpha(ghost, OldTabsAlpha131 * (1 - Mathf.SmoothStep(0, 1, Mathf.Clamp01((t - .55f) / .45f))));
                }, () => { if (ghost != null) Destroy(ghost.gameObject); if (mesh != null) Destroy(mesh); });
            }
        }
        /* PM_136 §2 (PM_133_EK2 1, the wand lesson 25: "what did the wand change?"): each changed joint's tab (now on one
           side or the other) swells to 115 % and back in 1 s, a gold ring on its circle, as the melt's light comes up;
           a joint that went flat has no tab: its gold edge (MeltTabs) swells the same way. */
        public const float PopScale136 = 1.15f, PopSeconds136 = 1f;
        public static float Pop136(float sec) => sec <= 0 || sec >= PopSeconds136 ? 1 : 1 + (PopScale136 - 1) * Mathf.Sin(Mathf.PI * sec / PopSeconds136);
        public int TabsPopped136 { get; private set; }
        void PopTabs136()
        {
            var flat = new System.Collections.Generic.HashSet<(int, int, bool)>(Session.WandFlattened);
            var gold = Draw.Hex("#FFD27A");
            TabsPopped136 = 0;
            foreach (var (x, y, vertical) in Session.WandChanged)
            {
                if (flat.Contains((x, y, vertical))) continue;
                var a = vertical ? new Cell(x - 1, y) : new Cell(x, y - 1);
                var b = new Cell(x, y);
                Dir toB = vertical ? Dir.R : Dir.D;
                Cell owner; Dir side;
                if (TravelRule.EdgeOf(Session.Board, a.X, a.Y, toB) > 0) { owner = a; side = toB; }
                else if (TravelRule.EdgeOf(Session.Board, b.X, b.Y, toB.Opposite()) > 0) { owner = b; side = toB.Opposite(); }
                else continue;
                var centre = (new Vector2(owner.X + .5f, owner.Y + .5f) + new Vector2(side.Dx(), side.Dy()) * .58f) * Cell;
                float d = (Cell * .18f + 3) * 2;
                var ring = ShapeView.Create(transform, "tab pop", Vector2.one * d, 8, LiftOrder + 39).Radius(d / 2)
                    .Fill(Draw.Rgba(255, 210, 122, .22f)).Stroke(gold, Mathf.Max(3f, Cell * .045f)).Glow(gold, 8);
                ring.transform.localPosition = Draw.W(centre);
                ring.Alpha(0);
                TabsPopped136++;
                float from = MeltSeconds * .6f, total = from + PopSeconds136 + Mathf.Max(.3f, MeltLinger130 - PopSeconds136);
                Tweens.Run(ring, total, t =>
                {
                    if (ring == null) return;
                    float sec = t * total;
                    ring.Alpha(Mathf.Clamp01((sec - from) / .15f) * Mathf.Clamp01((total - sec) / .3f));
                    ring.transform.localScale = Vector3.one * Pop136(sec - from);
                }, () => { if (ring != null) Destroy(ring.gameObject); });
            }
        }

        void MeltTabs(System.Collections.Generic.IReadOnlyList<(int x, int y, bool vertical)> joints)
        {
            var touched = new System.Collections.Generic.HashSet<int>();
            var points = new System.Collections.Generic.List<Vector2>();
            foreach (var (x, y, vertical) in joints)
            {
                var a = vertical ? new Cell(x - 1, y) : new Cell(x, y - 1);
                var b = new Cell(x, y);
                int pa = Session.Board.PieceAt(a), pb = Session.Board.PieceAt(b);
                if (pa >= 0) touched.Add(pa);
                if (pb >= 0) touched.Add(pb);
                points.Add(vertical ? new Vector2(x * Cell, (y + .5f) * Cell) : new Vector2((x + .5f) * Cell, y * Cell));
            }
            var gold = Draw.Hex("#FFD27A");
            // PM_133 tur 2 (25, KRİTİK): in a lesson the edge that went flat lights as a gold line while the melt lingers;
            // the blind viewer saw the board unchanged and could not say what the wand does
            if (MeltLinger130 > 0)
                foreach (var (x, y, vertical) in joints)
                {
                    var size = vertical ? new Vector2(8, Cell * .84f) : new Vector2(Cell * .84f, 8);
                    var at = vertical ? new Vector2(x * Cell, (y + .5f) * Cell) : new Vector2((x + .5f) * Cell, y * Cell);
                    var edge = ShapeView.Create(transform, "flat edge", size, 2, LiftOrder + 39).Radius(4).Fill(gold);
                    edge.transform.localPosition = Draw.W(at);
                    edge.Alpha(0);
                    float total = MeltSeconds + MeltLinger130, from = MeltSeconds * .6f;
                    Tweens.Run(edge, total, t =>
                    {
                        if (edge == null) return;
                        float sec = t * total;
                        float on = Mathf.Clamp01((sec - from) / .25f) * Mathf.Clamp01((total - sec) / .3f);
                        edge.Alpha(on * (.8f + .2f * Mathf.Cos((sec - from) * 2 * Mathf.PI / 1.1f)));
                        edge.transform.localScale = Vector3.one * Pop136(sec - from);   // PM_136 §2: with the changed tabs
                    }, () => { if (edge != null) Destroy(edge.gameObject); });
                }
            foreach (int piece in touched)
            {
                if (!_pieces.TryGetValue(piece, out var pv)) continue;
                var ghost = pv.Ghost(transform, HomeOrder(piece) + 2, ownMesh: true);
                var mesh = ghost.GetComponent<MeshFilter>().sharedMesh;
                Tweens.Run(ghost, MeltSeconds, t =>
                {
                    if (ghost == null) return;
                    float warm = Mathf.Clamp01(t / .35f);
                    PieceView.SetGhostGlow(ghost, gold, warm * (1 - Mathf.Clamp01((t - .7f) / .3f)));
                    PieceView.SetGhostAlpha(ghost, 1 - Mathf.SmoothStep(0, 1, Mathf.Clamp01((t - .3f) / .65f)));
                }, () => { if (ghost != null) Destroy(ghost.gameObject); if (mesh != null) Destroy(mesh); });
            }
            var sparkle = Resources.Load<Sprite>("Art/yeni/pm74/degnek/sparkle");
            if (sparkle == null) return;
            foreach (var at in points)
            {
                var r = new GameObject("melt light").AddComponent<SpriteRenderer>();
                r.transform.SetParent(transform, false);
                r.transform.localPosition = Draw.W(at);
                r.sprite = sparkle; r.sortingOrder = LiftOrder + 40;
                float size = Cell * .55f / sparkle.bounds.size.x;
                float linger = MeltLinger130, total = MeltSeconds + linger;
                Tweens.Run(r, total, t =>
                {
                    if (r == null) return;
                    float sec = t * total, u = sec / MeltSeconds;
                    float k = Mathf.Sin(Mathf.Clamp01(u / .8f) * Mathf.PI);
                    if (linger > 0 && u >= .4f)   // from its peak: a slow pulse, out in the last .3 s
                        k = Mathf.Lerp(.65f, 1f, .5f + .5f * Mathf.Cos((sec - .4f * MeltSeconds) * 2 * Mathf.PI / 1.1f)) * Mathf.Clamp01((total - sec) / .3f);
                    r.transform.localScale = Vector3.one * size * Mathf.Lerp(.3f, 1.1f, k);
                    r.transform.localRotation = Quaternion.Euler(0, 0, 90 * u);
                    r.color = new Color(1, .95f, .8f, k);
                }, () => { if (r != null) Destroy(r.gameObject); });
            }
        }

        public void BoosterShake()
        {
            var home = transform.localPosition;
            Tweens.Run(this, .1f, t =>
            {
                if (this != null) transform.localPosition = home + new Vector3(Mathf.Sin(t * Mathf.PI * 8) * 5, Mathf.Sin(t * Mathf.PI * 6) * 4, 0) * (1 - t);
            }, () => { if (this != null) transform.localPosition = home; });
        }

        /* PM_74: the hammer's piece cracks (BoosterFx74 draws the cracks and the shards) and pops away. */
        public static bool Shatter74;
        /* PM_132 §2: the hammer on a chained piece: the hit end breaks (its own view, popped), the chain snaps (its
           links scatter), the other end stays where it is as a plain piece. */
        void BreakChainEnd132(int piece, int cellIndex)
        {
            var l = Session.Level;
            if (!_pieces.TryGetValue(piece, out var old) || old == null) return;
            var hit = new Cell(cellIndex % l.Width, cellIndex / l.Width);
            if (_ropes.TryGetValue(piece, out var rope)) { if (rope != null) rope.Break(transform); _ropes.Remove(piece); }
            var whole = l.Pieces[piece];
            if (whole.Length == 2)
            {
                var split = new Board(l.SplitForScene(piece));
                int shardIndex = whole[0].Equals(hit) ? piece : split.Level.Pieces.Count - 1;
                var shard = PieceView.Create(transform, split, shardIndex, Cell, old.SortingOrder);
                if (_image != null) shard.SetImage(_image, _imageMix);
                if (_animatedBoosters && !Shatter74) HammerFall(shard); else HammerPop(shard);
            }
            _pieces.Remove(piece);
            Destroy(old.gameObject);
            var pv = PieceView.Create(transform, Session.Board, piece, Cell, HomeOrder(piece));
            if (_image != null) pv.SetImage(_image, _imageMix);
            _pieces[piece] = pv;
        }

        void HammerPop(PieceView pv)
        {
            _ropes.TryGetValue(pv.Index, out var popRope);
            _pieces.Remove(pv.Index); _ropes.Remove(pv.Index);
            var center = Vector2.zero;
            foreach (var c in pv.Cells) center += Center(c);
            center /= pv.Cells.Length;
            pv.SortingOrder = LiftOrder;
            RopeHome(popRope);   // PM_139: the piece's order moved its rope too
            Tweens.Run(pv, .16f, t =>
            {
                if (pv == null) return;
                float k = t < .3f ? Mathf.Lerp(1, 1.08f, BoosterFx74.OutCubic(t / .3f)) : Mathf.Lerp(1.08f, .35f, Mathf.SmoothStep(0, 1, (t - .3f) / .7f));   // PM_86
                pv.transform.localScale = new Vector3(k, k, 1);
                pv.SetOffset(center - center * k);
                pv.SetAlpha(t < .3f ? 1 : 1 - Mathf.SmoothStep(0, 1, (t - .3f) / .7f));
            }, () => { if (pv != null) Destroy(pv.gameObject); });
        }

        /* The picture tone under a board point (the piece there), for effects tinted like the picture. */
        public Color ToneAt(Vector2 point)
        {
            int piece = PieceAt(point);
            return piece >= 0 && _pieces.TryGetValue(piece, out var pv) ? ToneOf(pv) : new Color(.95f, .9f, .8f);
        }

        void HammerFall(PieceView pv)
        {
            _ropes.TryGetValue(pv.Index, out var fallRope);
            _pieces.Remove(pv.Index); _ropes.Remove(pv.Index);
            var center = Vector2.zero;
            foreach (var c in pv.Cells) center += Center(c);
            center /= pv.Cells.Length;
            pv.SortingOrder = LiftOrder;
            RopeHome(fallRope);   // PM_139: the piece's order moved its rope too
            Tweens.Run(pv, .53f, t =>
            {
                if (pv == null) return;
                var rotation = Quaternion.Euler(0, 0, 340 * t);
                var offset = new Vector2(65 * t, -Cell * 1.2f * Mathf.Sin(t * Mathf.PI) + Cell * 5 * t * t);
                pv.transform.localRotation = rotation;
                pv.transform.localPosition = Draw.W(center + offset) - rotation * Draw.W(center);
                pv.SetAlpha(1 - t * t);
            }, () => { if (pv != null) Destroy(pv.gameObject); });
        }

        /* PM_66: the wand's quadrant lifts and turns once, its pieces settle with their new tabs, and the pieces it
           freed glow gold for a moment. Chained pairs only lift (their rope stays put). */
        /* PM_76: after a flattening, the freed pieces pulse gold twice (no lift, the melt is the show). */
        public void GlowFreed(System.Collections.Generic.IReadOnlyList<int> freed)
        {
            var gold = Draw.Hex("#FFC93C");
            foreach (int piece in freed)
            {
                if (!_pieces.TryGetValue(piece, out var pv)) continue;
                Tweens.Run((pv, "freed"), 1.4f, k =>
                {
                    if (pv == null) return;
                    float after = Mathf.Max(0, k * 1.4f - .55f) / .85f;
                    float glow = after <= 0 ? 0 : Mathf.Sin(Mathf.Min(1, after) * Mathf.PI * 2.5f) * .5f + .5f;
                    pv.SetGlow(gold, glow * (1 - after * after));
                }, () => { if (pv != null) pv.SetGlow(Vector4.zero, 0); });
            }
        }

        public void RegionDance(int quadrant, System.Collections.Generic.IReadOnlyList<int> freed = null)
        {
            var region = WandRegion.Quadrant(Session.Level, quadrant);
            var gold = Draw.Hex("#FFC93C");
            foreach (var pair in _pieces)
            {
                bool inside = true;
                foreach (var c in pair.Value.Cells) if (!region.Contains(c)) { inside = false; break; }
                if (!inside) continue;
                var pv = pair.Value;
                var center = Vector2.zero;
                foreach (var c in pv.Cells) center += Center(c);
                center /= pv.Cells.Length;
                bool spin = pv.Cells.Length == 1;
                bool lit = freed != null && System.Linq.Enumerable.Contains(freed, pair.Key);
                Tweens.Run(pv, lit ? 1.6f : .5f, k =>
                {
                    if (pv == null) return;
                    float t = Mathf.Clamp01(k * (lit ? 1.6f : .5f) / .5f);
                    float up = Mathf.Sin(t * Mathf.PI);
                    pv.SetLift(up);
                    var rotation = Quaternion.Euler(0, 0, spin ? 360 * Mathf.SmoothStep(0, 1, t) : 0);
                    pv.transform.localRotation = rotation;
                    pv.transform.localPosition = Draw.W(center + new Vector2(0, -up * Cell * .22f)) - rotation * Draw.W(center);
                    if (lit)
                    {
                        float after = Mathf.Max(0, k * 1.6f - .45f) / 1.15f;   // two soft pulses after landing
                        float glow = after <= 0 ? 0 : Mathf.Sin(Mathf.Min(1, after) * Mathf.PI * 2.5f) * .5f + .5f;
                        pv.SetGlow(gold, glow * (1 - after * after));
                    }
                }, () =>
                {
                    if (pv == null) return;
                    pv.SetOffset(Vector2.zero); pv.SetLift(0); pv.SetGlow(Vector4.zero, 0);
                    pv.transform.localRotation = Quaternion.identity; pv.transform.localPosition = Vector3.zero;
                });
            }
        }

        public void WarnLocked(int piece)
        {
            if (_nails.TryGetValue(piece, out var badge)) badge.Warn();
        }

        void RefreshNails()
        {
            var gone = new List<int>();
            foreach (var n in _nails)
            {
                int c = Session.NailAt(n.Key);
                if (c > 0) { n.Value.Count = c; continue; }
                if (Art.T28 && Art.On) n.Value.Release();
                else Destroy(n.Value.Root.gameObject);
                if (_pieces.TryGetValue(n.Key, out var pv)) pv.SetPinned(false);
                gone.Add(n.Key);
            }
            foreach (var k in gone) _nails.Remove(k);
        }
    }
}
