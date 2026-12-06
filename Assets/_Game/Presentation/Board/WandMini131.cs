using System.Collections.Generic;
using ReverseSolver.Core;
using UnityEngine;

namespace ReverseSolver.Presentation
{
    /* PM_131 §4.8 (the wand lesson's "what happened" step): a little before/after panel in band 1. Left the wand's
       area as it was ("Önce"), right as it is now ("Sonra"), an arrow between; on the right the joints the wand
       changed glow gold and the pieces it freed wear their halo. Only graphics; the real pieces' images. */
    public sealed class WandMini131 : MonoBehaviour
    {
        Rect _frame;
        public Rect Frame => _frame;
        BoardView _board;
        readonly List<PieceView> _all = new List<PieceView>();
        readonly List<ShapeView> _gold = new List<ShapeView>();
        bool _imaged;
        float _born;

        // PM_132 §3.4: big, in the middle of the board (the explanation step has the room)
        public static Vector2 Size(Vector2 screen) => new Vector2(Mathf.Clamp(screen.x * .84f, 250, 336), 190);

        public static WandMini131 Show(Transform parent, Rect frame, BoardView board, Board before, int quadrant,
                                       IReadOnlyList<(int x, int y, bool vertical)> changed, IReadOnlyList<int> freed)
        {
            var v = new GameObject("PM131 wand before-after").AddComponent<WandMini131>();
            v.transform.SetParent(parent, false);
            v._board = board; v._frame = frame; v._born = Time.unscaledTime;
            Lesson127.Panel(v.transform, frame, Lesson127.MiniOrder);
            var level = board.Session.Level;
            var region = WandRegion.Quadrant(level, quadrant);
            var after = board.Session.Board.Clone();
            float half = frame.width / 2;
            float cell = Mathf.Min(64, (frame.height - 44) / region.Height, (half - 30) / region.Width);
            var freeSet = new HashSet<int>(freed ?? new List<int>());
            for (int side = 0; side < 2; side++)
            {
                var b = side == 0 ? before : after;
                var centre = new Vector2(frame.xMin + half * (side + .5f) + (side == 0 ? -6 : 6), frame.yMin + 30 + (frame.height - 36) / 2);
                var label = TextView.Create(v.transform, side == 0 ? "before" : "after", side == 0 ? Lang.T("Before", "Önce") : Lang.T("After", "Sonra"),
                    15, Lesson127.Ink, order: Lesson127.MiniOrder + 2);
                label.transform.localPosition = Draw.W(new Vector2(centre.x, frame.yMin + 15));
                var group = new GameObject(side == 0 ? "before pieces" : "after pieces").transform;
                group.SetParent(v.transform, false);
                var sg = group.gameObject.AddComponent<UnityEngine.Rendering.SortingGroup>();
                sg.sortingOrder = Lesson127.MiniOrder + 3;
                var origin = centre - new Vector2(region.X * 2 + region.Width, region.Y * 2 + region.Height) * cell / 2;
                group.localPosition = Draw.W(origin);
                for (int p = 0; p < level.Pieces.Count; p++)
                {
                    if (!b.IsPresent(p)) continue;
                    bool inside = true;
                    foreach (var c in level.Pieces[p]) inside &= region.Contains(c);
                    if (!inside) continue;
                    var pv = PieceView.Create(group, b, p, cell, 10);
                    pv.SetHalo(side == 1 && freeSet.Contains(p) ? 1 : 0);
                    if (board.Image != null) pv.SetImage(board.Image, 1);
                    v._all.Add(pv);
                }
                // PM_132 §3.4: the tabs the wand changed in an orange frame, before and after alike
                if (changed != null)
                    foreach (var (x, y, vertical) in changed)
                    {
                        var at = origin + (vertical ? new Vector2(x, y + .5f) : new Vector2(x + .5f, y)) * cell;
                        var g = ShapeView.Create(v.transform, "changed tab", Vector2.one * cell * .56f, 6, Lesson127.MiniOrder + 30)
                            .Radius(cell * .2f).Fill(Draw.Rgba(255, 138, 30, .16f)).Stroke(Draw.Hex("#FF8A1E"), 4f).Glow(Draw.Hex("#FF8A1E"), 4);
                        g.transform.localPosition = Draw.W(at);
                        v._gold.Add(g);
                    }
            }
            // the arrow between: a bar and its head
            var mid = new Vector2(frame.center.x, frame.yMin + 30 + (frame.height - 36) / 2);
            var navy = Draw.Hex("#2456D6");
            var bar = ShapeView.Create(v.transform, "arrow bar", new Vector2(16, 4), 2, Lesson127.MiniOrder + 2).Radius(2).Fill(navy);
            bar.transform.localPosition = Draw.W(mid + new Vector2(-3, 0));
            foreach (float turn in new[] { 40f, -40f })
            {
                var head = ShapeView.Create(v.transform, "arrow head", new Vector2(10, 4), 2, Lesson127.MiniOrder + 2).Radius(2).Fill(navy);
                head.transform.localPosition = Draw.W(mid + new Vector2(4, turn > 0 ? 3 : -3));
                head.transform.localRotation = Quaternion.Euler(0, 0, turn);
            }
            v._imaged = board.Image != null;
            return v;
        }

        void Update()
        {
            if (!_imaged && _board != null && _board.Image != null)
            {
                _imaged = true;
                foreach (var pv in _all) if (pv != null) pv.SetImage(_board.Image, 1);
            }
            float k = .75f + .25f * Mathf.Sin((Time.unscaledTime - _born) * Mathf.PI * 2 / 1.2f);   // tur 1: never below half (a frame caught it faint)
            foreach (var g in _gold) if (g != null) g.Alpha(k);
        }
    }
}
