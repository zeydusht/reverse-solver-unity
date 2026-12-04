using System.Collections.Generic;
using ReverseSolver.Core;
using UnityEngine;

namespace ReverseSolver.Presentation
{
    /* PM_127 §2.3, the path strip (Unpuzzle's): a flat white band, 35 % opaque, as wide as the piece's cell lane and
       running from the piece's leading edge to the board's edge, never off the board. It lies over the other pieces
       in the way (they show through it a little), so who blocks the way shows by itself.
         normal play   born when the finger has pulled >= 6 pt with a direction, grows to the edge in .15 s
                       (ease-out); a turn fades the old one (.15 s) while the new one grows; an exit fades it with the
                       piece (.15 s); a stuck release turns it red (#E0525A, 40 %) and fades it in .4 s; a flick it had
                       no time to show stays unshown.
         lessons       drawn already, over the dark, beating 25 % <-> 40 % over 1.2 s (BoardView.Guide127).
         hint          the hint's piece shows its strip beating instead of the cream arrow (&ipucuok=1: the arrow).
       &yol=0: off (the old way); &yol=ders: only in lessons and hints. A piece on the edge it leaves by has no strip
       (nothing of the board lies that way): the hint then keeps its cream arrow. One strip per lane of the piece (a chained pair
       pulled across: both ends; along one lane: the front one). Layout points, board-local, y down. */
    public sealed class PathStrip127 : MonoBehaviour
    {
        public enum Mode { All, LessonOnly, Off }
        public static Mode Strips = Mode.All;
        public static bool HintArrow;   // &ipucuok=1: the hint keeps the old cream arrow
        /* &yoltasma=1 (only to compare, PM to decide): the strip goes on ~0.9 cell past the board's edge, over the
           frame, so a piece on the edge it leaves by shows one too (inside the board it has nothing to show). */
        public static float Overhang;

        public const float Alpha = .35f, RedAlpha = .40f, GrowSeconds = .15f, FadeSeconds = .15f, RedSeconds = .4f,
                           PulseLow = .25f, PulseHigh = .40f, PulseSeconds = 1.2f, Radius = 2.5f, BornPull = 6f, EdgeInset = .5f;
        public static readonly Vector4 White = Draw.Rgba(255, 255, 255, 1), Red = Draw.Hex("#E0525A");

        public static void ReadFlags(string yol, string ipucuok, string tasma = null)
        {
            Overhang = tasma == "1" ? .9f : 0;
            Strips = yol == "0" ? Mode.Off : yol == "ders" ? Mode.LessonOnly : Mode.All;
            HintArrow = ipucuok == "1";
        }

        ShapeView _shape;
        Vector2 _start, _axis;      // the leading edge's middle (board layout) and the way
        float _length, _width, _born, _shown = -1, _fadeAt = -1, _fadeFor;
        bool _pulse, _red;
        public Dir Way { get; private set; }
        public Cell From { get; private set; }
        public bool Fading => _fadeAt >= 0;
        /* Its rectangle now, board layout points (the editor's checks). */
        public Rect Rect { get; private set; }
        public float Opacity { get; private set; }
        public bool IsRed => _red;
        public float Age => Time.unscaledTime - _born;

        /* The lanes a pull of `piece` towards `dir` shows: per lane the front cell. */
        public static List<Cell> Fronts(LevelData level, int piece, Dir dir)
        {
            var best = new Dictionary<int, Cell>();
            bool horizontal = dir == Dir.L || dir == Dir.R;
            foreach (var c in level.Pieces[piece])
            {
                int lane = horizontal ? c.Y : c.X;
                float along = horizontal ? c.X * dir.Dx() : c.Y * dir.Dy();
                if (!best.TryGetValue(lane, out var b) || along > (horizontal ? b.X * dir.Dx() : b.Y * dir.Dy())) best[lane] = c;
            }
            return new List<Cell>(best.Values);
        }

        /* The strip's full rectangle (board layout): from the cell's edge towards dir to the board's edge. */
        public static Rect Band(LevelData level, float cell, Cell c, Dir dir)
        {
            float W = level.Width * cell, H = level.Height * cell, o = Overhang * cell;
            return dir switch
            {
                Dir.R => Rect.MinMaxRect((c.X + 1) * cell, c.Y * cell, W + o, (c.Y + 1) * cell),
                Dir.L => Rect.MinMaxRect(-o, c.Y * cell, c.X * cell, (c.Y + 1) * cell),
                Dir.D => Rect.MinMaxRect(c.X * cell, (c.Y + 1) * cell, (c.X + 1) * cell, H + o),
                _ => Rect.MinMaxRect(c.X * cell, -o, (c.X + 1) * cell, c.Y * cell),
            };
        }

        public static PathStrip127 Create(Transform board, LevelData level, float cell, Cell c, Dir dir, int order, bool pulse)
        {
            var band = Band(level, cell, c, dir);
            // its far end half a point inside the frame's inner line: the soft edge stays on the board too
            float length = (dir == Dir.L || dir == Dir.R ? band.width : band.height) - (Overhang > 0 ? 0 : EdgeInset);
            if (length < 1) return null;   // the piece is on that edge already
            var s = new GameObject("PM127 path strip").AddComponent<PathStrip127>();
            s.transform.SetParent(board, false);
            s.Way = dir; s.From = c;
            s._axis = new Vector2(dir.Dx(), dir.Dy());
            s._start = dir switch
            {
                Dir.R => new Vector2(band.xMin, band.center.y),
                Dir.L => new Vector2(band.xMax, band.center.y),
                Dir.D => new Vector2(band.center.x, band.yMin),
                _ => new Vector2(band.center.x, band.yMax),
            };
            s._length = length; s._width = cell;
            s._born = Time.unscaledTime;
            s._pulse = pulse;
            s._shape = ShapeView.Create(s.transform, "band", Vector2.one, 1, order).Radius(Radius).Fill(White);
            s.Update();
            return s;
        }

        public int Order { set { if (_shape != null) _shape.SortingOrder = value; } }

        /* Fade out (an exit, a turn, a release): .15 s; red: the way was shut, .4 s in red. */
        public void FadeOut(bool red = false)
        {
            if (_fadeAt >= 0 && !(red && !_red)) return;
            _red = red;
            _fadeAt = Time.unscaledTime;
            _fadeFor = red ? RedSeconds : FadeSeconds;
            if (red && _shape != null) _shape.Fill(Red);
        }

        void Update()
        {
            if (_shape == null) return;
            float now = Time.unscaledTime;
            float k = Mathf.Clamp01((now - _born) / GrowSeconds);
            k = 1 - (1 - k) * (1 - k);   // ease-out
            float shown = _length * k;
            if (!Mathf.Approximately(shown, _shown))
            {
                _shown = shown;
                bool horizontal = Way == Dir.L || Way == Dir.R;
                var size = horizontal ? new Vector2(Mathf.Max(shown, .01f), _width) : new Vector2(_width, Mathf.Max(shown, .01f));
                _shape.Resize(size, 1);
                var centre = _start + _axis * shown / 2;
                _shape.transform.localPosition = Draw.W(centre);
                Rect = new Rect(centre - size / 2, size);
            }
            float a = _red ? RedAlpha : Alpha;
            if (_pulse && !_red) a = Mathf.Lerp(PulseLow, PulseHigh, .5f - .5f * Mathf.Cos((now - _born) / PulseSeconds * 2 * Mathf.PI));
            if (_fadeAt >= 0)
            {
                float f = Mathf.Clamp01((now - _fadeAt) / _fadeFor);
                a *= 1 - f;
                if (f >= 1) { Opacity = 0; Destroy(gameObject); return; }
            }
            Opacity = a;
            _shape.Alpha(a);
        }
    }
}
