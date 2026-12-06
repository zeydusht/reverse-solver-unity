using System.Collections.Generic;
using ReverseSolver.Core;
using UnityEngine;

namespace ReverseSolver.Presentation
{
    /* PM_131 §4.1 (level 1's new "stuck" lesson): a little scene in band 1, the real pieces drawn small (the jammed
       piece and its neighbours), a 2.4 s loop: the piece slides the way it was pushed, its tab meets the neighbour
       and the tab and the edge glow red (Contact131's shapes), it springs back; then it slides the other way and
       out. Only graphics. */
    public sealed class StuckMini131 : MonoBehaviour
    {
        public const float Loop = 2.4f;
        Rect _frame;
        public Rect Frame => _frame;
        PieceView _piece;
        readonly List<ShapeView> _red = new List<ShapeView>();
        Vector2 _jam, _exit;
        float _cell, _born, _reach;
        BoardView _board;
        readonly List<PieceView> _all = new List<PieceView>();
        bool _imaged;

        public static Vector2 Size(Vector2 screen) => new Vector2(Mathf.Clamp(screen.x * .58f, 180, 230), 150);

        public static StuckMini131 Show(Transform parent, Rect frame, BoardView board, int piece, Dir jam, Dir exit)
        {
            var v = new GameObject("PM131 stuck scene").AddComponent<StuckMini131>();
            v.transform.SetParent(parent, false);
            v._born = Time.unscaledTime; v._board = board; v._frame = frame;
            v._jam = new Vector2(jam.Dx(), jam.Dy()); v._exit = new Vector2(exit.Dx(), exit.Dy());
            Lesson127.Panel(v.transform, frame, Lesson127.MiniOrder);
            var level = board.Session.Level;
            var cells = level.Pieces[piece];
            // the window: the piece and one cell round it, on the board
            int x0 = int.MaxValue, y0 = int.MaxValue, x1 = int.MinValue, y1 = int.MinValue;
            foreach (var c in cells) { x0 = Mathf.Min(x0, c.X - 1); y0 = Mathf.Min(y0, c.Y - 1); x1 = Mathf.Max(x1, c.X + 1); y1 = Mathf.Max(y1, c.Y + 1); }
            x0 = Mathf.Max(0, x0); y0 = Mathf.Max(0, y0); x1 = Mathf.Min(level.Width - 1, x1); y1 = Mathf.Min(level.Height - 1, y1);
            float cell = v._cell = Mathf.Min(60, (frame.height - 22) / (y1 - y0 + 1), (frame.width - 30) / (x1 - x0 + 1));
            var group = new GameObject("scene").transform;
            group.SetParent(v.transform, false);
            var sg = group.gameObject.AddComponent<UnityEngine.Rendering.SortingGroup>();
            sg.sortingOrder = Lesson127.MiniOrder + 3;
            var origin = frame.center - new Vector2(x0 + x1 + 1, y0 + y1 + 1) * cell / 2;
            group.localPosition = Draw.W(origin);
            var board0 = new Board(level);
            var live = board.Session.Board;
            for (int p = 0; p < level.Pieces.Count; p++)
            {
                if (!live.IsPresent(p)) continue;
                bool inside = true;
                foreach (var c in level.Pieces[p]) inside &= c.X >= x0 && c.X <= x1 && c.Y >= y0 && c.Y <= y1;
                if (!inside) continue;
                var pv = PieceView.Create(group, board0, p, cell, 10 + (p == piece ? 20 : 0));
                pv.SetHalo(p == piece ? 1 : 0);
                if (board.Image != null) pv.SetImage(board.Image, 1);
                v._all.Add(pv);
                if (p == piece) v._piece = pv;
            }
            v._imaged = board.Image != null;
            v._reach = Mathf.Max(.14f, Mathf.Min(.5f, Contact.Distance(live, piece, jam))) * cell;
            // the red: the real contact's shapes, drawn small
            foreach (var sh in Contact131.Find(board, piece, jam))
            {
                ShapeView r;
                if (sh.Ring)
                {
                    var at = origin + (sh.Center - board.Origin) / board.Cell * cell;
                    float d = sh.Radius / board.Cell * cell * 2;
                    r = ShapeView.Create(v.transform, "red tab", Vector2.one * d, 6, Lesson127.MiniOrder + 30).Radius(d / 2).Fill(Draw.Rgba(224, 82, 90, .25f))
                        .Stroke(Contact131.Red, 3).Glow(Contact131.Red, 6);
                    r.transform.localPosition = Draw.W(at);
                }
                else
                {
                    var c = origin + (sh.Line.center - board.Origin) / board.Cell * cell;
                    var size = sh.Line.size / board.Cell * cell;
                    size = new Vector2(Mathf.Max(3.5f, size.x), Mathf.Max(3.5f, size.y));
                    r = ShapeView.Create(v.transform, "red edge", size, 6, Lesson127.MiniOrder + 30).Radius(Mathf.Min(size.x, size.y) / 2).Fill(Contact131.Red).Glow(Contact131.Red, 5);
                    r.transform.localPosition = Draw.W(c);
                }
                r.Alpha(0);
                v._red.Add(r);
            }
            v.Tick();
            return v;
        }

        void Update()
        {
            if (!_imaged && _board != null && _board.Image != null)
            {
                _imaged = true;
                foreach (var pv in _all) if (pv != null) pv.SetImage(_board.Image, 1);
            }
            Tick();
        }

        void Tick()
        {
            if (_piece == null) return;
            float t = (Time.unscaledTime - _born) % Loop;
            Vector2 off = Vector2.zero; float alpha = 1, red = 0;
            if (t < .15f) { }
            else if (t < .45f) off = _jam * _reach * Mathf.SmoothStep(0, 1, (t - .15f) / .3f);                 // pushed: it slides
            else if (t < 1.0f) { off = _jam * _reach; red = Mathf.Pow(Mathf.Abs(Mathf.Sin((t - .45f) / .55f * Mathf.PI * 2)), .5f); }   // the tab hits: red, twice
            else if (t < 1.2f) off = _jam * _reach * (1 - Mathf.SmoothStep(0, 1, (t - 1f) / .2f));          // springs back
            else if (t < 1.35f) { }
            else if (t < 1.95f)
            {
                float k = Mathf.SmoothStep(0, 1, (t - 1.35f) / .6f);
                off = _exit * _cell * 1.2f * k;                                                                 // the other way: out
                alpha = 1 - Mathf.Clamp01((k - .25f) / .45f);
            }
            else alpha = Mathf.Clamp01((t - 2.05f) / .3f);
            _piece.SetOffset(off);
            _piece.SetAlpha(alpha);
            foreach (var r in _red) if (r != null) r.Alpha(red);
        }
    }
}
