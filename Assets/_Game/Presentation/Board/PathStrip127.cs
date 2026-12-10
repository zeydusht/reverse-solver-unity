using System.Collections.Generic;
using ReverseSolver.Core;
using UnityEngine;

namespace ReverseSolver.Presentation
{
    /* PM_127 §2.3, the path strip (Unpuzzle's): a flat white band, 35 % opaque, as wide as the piece's cell lane and
       running from the piece's leading edge to the board's edge. It lies over the other pieces in the way (they show
       through it a little), so who blocks the way shows by itself.
         normal play   PM_130 §1: born when the finger has pulled >= 4 pt with a direction (a flick or a fast push too:
                       a release that never showed one shows it then); it grows to the edge in .15 s (ease-out), or is
                       there at once when the piece is already on its way; a turn fades the old one (.15 s) while the
                       new one grows; after the release (an exit, a stuck piece) it stays .30 s, then fades in .20 s;
                       a stuck release turns it red (#E0525A, 40 %) with the same timing.
         lessons       drawn already, over the dark, beating 25 % <-> 40 % over 1.2 s (BoardView.Guide127).
         hint          the hint's piece shows its strip beating (PM_130 §1: never the cream arrow; &yol=0: the arrow).
       PM_130 §1, &yoltasma=1 the default: the band goes on ~0.9 cell past the board's edge (over the frame), fading
       100 % -> 0 % there, so a piece on the edge it leaves by shows one too; &yoltasma=0 stops it at the edge.
       Strong (PM_130 §1, where the pictures are too light for a 12 % step): 45 % and a 1 pt black 15 % edge.
       &yol=0: off (the old way); &yol=ders: only in lessons and hints. One strip per lane of the piece (a chained pair
       pulled across: both ends; along one lane: the front one). Layout points, board-local, y down. */
    public sealed class PathStrip127 : MonoBehaviour
    {
        public enum Mode { All, LessonOnly, Off }
        public static Mode Strips = Mode.All;
        /* PM_130 §1: ~0.9 cell past the board's edge (&yoltasma=0: none). */
        public static float Overhang = .9f;
        /* PM_130 §1: 45 % and a 1 pt black 15 % edge. On by default: at 35 % the lightest cell of 7 of the 11 measured
           levels' pictures gets < 12 % (docs/art/pm130/serit_gorunurluk.md, Tools/ekip/serit_gorunurluk.py). */
        public static bool Strong = true;

        public const float Alpha = .35f, StrongAlpha = .45f, RedAlpha = .40f, GrowSeconds = .15f, FadeSeconds = .15f, RedSeconds = .4f,
                           HoldSeconds = .30f, ReleaseFadeSeconds = .20f, EdgeAlpha = .15f,
                           PulseLow = .25f, PulseHigh = .40f, StrongPulseLow = .35f, StrongPulseHigh = .55f, PulseSeconds = 1.2f, Radius = 2.5f, BornPull = 4f, EdgeInset = .5f;
        public static float WhiteAlpha => Strong ? StrongAlpha : Alpha;
        public static readonly Vector4 White = Draw.Rgba(255, 255, 255, 1), Red = Draw.Hex("#E0525A");

        public static void ReadFlags(string yol, string tasma = null)
        {
            Overhang = tasma == "0" ? 0 : .9f;
            Strips = yol == "0" ? Mode.Off : yol == "ders" ? Mode.LessonOnly : Mode.All;
        }

        ShapeView _shape, _tail;
        /* PM_130 tur 1 (blind watcher on level 2: "fark edilmesi zor", the part past the board melts into the light
           palace wall; a top-row piece shows only that part): past the board the strip is a third stronger and has
           the band's black edge on its long sides, fading with it. */
        ShapeView _tailEdgeA, _tailEdgeB;
        public const float TailBoost = 1.4f, TailMax = .65f;
        /* PM_131 §4.11 (Zeyd: the lesson's way should feel like a way, not a lamp): in lessons and hints a soft light
           flows over the strip from the piece to the edge, .9 s a round, 30 % of its length, no arrow. Normal play's
           strip has none. */
        public const float ShineSeconds = .9f, ShineLength = .3f, ShineAlpha = .5f;
        Transform _shine;
        ShapeView _shineBack, _shineFront;
        public bool Shines => _shine != null && _shine.gameObject.activeSelf;
        Vector2 _start, _axis;      // the leading edge's middle (board layout) and the way
        float _length, _inside, _width, _born, _shown = -1, _fadeAt = -1, _fadeFor;
        bool _pulse, _red;
        public Dir Way { get; private set; }
        public Cell From { get; private set; }
        public bool Fading => _fadeAt >= 0;
        /* Its rectangle now, board layout points (the editor's checks). */
        public Rect Rect { get; private set; }
        public float Opacity { get; private set; }
        public bool IsRed => _red;
        public float Age => Time.unscaledTime - _born;
        /* PM_130 §1: released (the hold, then the fade). */
        public bool Released { get; private set; }
        public float ReleasedAt { get; private set; } = -1;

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

        /* PM_140 §2.5: the lane's way out is a wall: the piece stops there, so does its strip (no part past the edge). */
        public static bool Walled(LevelData level, Cell c, Dir dir)
        {
            if (level?.Sealed == null || !level.Sealed.TryGetValue(dir, out var lanes) || lanes == null) return false;
            return System.Array.IndexOf(lanes, dir == Dir.L || dir == Dir.R ? c.Y : c.X) >= 0;
        }

        static float OverhangAt(LevelData level, Cell c, Dir dir) => Walled(level, c, dir) ? 0 : Overhang;

        /* The strip's full rectangle (board layout): from the cell's edge towards dir to the board's edge. */
        public static Rect Band(LevelData level, float cell, Cell c, Dir dir)
        {
            float W = level.Width * cell, H = level.Height * cell, o = OverhangAt(level, c, dir) * cell;
            return dir switch
            {
                Dir.R => Rect.MinMaxRect((c.X + 1) * cell, c.Y * cell, W + o, (c.Y + 1) * cell),
                Dir.L => Rect.MinMaxRect(-o, c.Y * cell, c.X * cell, (c.Y + 1) * cell),
                Dir.D => Rect.MinMaxRect(c.X * cell, (c.Y + 1) * cell, (c.X + 1) * cell, H + o),
                _ => Rect.MinMaxRect(c.X * cell, -o, (c.X + 1) * cell, c.Y * cell),
            };
        }

        public static PathStrip127 Create(Transform board, LevelData level, float cell, Cell c, Dir dir, int order, bool pulse, bool instant = false)
        {
            var band = Band(level, cell, c, dir);
            // its far end half a point inside the frame's inner line: the soft edge stays on the board too
            float over = OverhangAt(level, c, dir);   // PM_140 §2.5
            float length = (dir == Dir.L || dir == Dir.R ? band.width : band.height) - (over > 0 ? 0 : EdgeInset);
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
            s._inside = over > 0 ? Mathf.Max(0, length - over * cell) : length;
            s._born = Time.unscaledTime - (instant ? GrowSeconds : 0);
            s._pulse = pulse;
            s._shape = ShapeView.Create(s.transform, "band", Vector2.one, 1, order).Radius(over > 0 ? 0 : Radius).Fill(White);
            if (Strong) s._shape.Stroke(Draw.Rgba(0, 0, 0, EdgeAlpha / StrongAlpha), 1);
            if (over > 0)
            {
                // the part past the edge: top (towards the board) white, bottom clear, turned to the way out
                s._tail = ShapeView.Create(s.transform, "tail", Vector2.one, 1, order).Radius(0).Gradient(White, Draw.Rgba(255, 255, 255, 0));
                s._tail.transform.localRotation = Quaternion.Euler(0, 0, dir switch { Dir.R => 90, Dir.L => -90, Dir.U => 180, _ => 0 });
                if (Strong)
                {
                    var edge = Draw.Rgba(0, 0, 0, EdgeAlpha / StrongAlpha);
                    s._tailEdgeA = ShapeView.Create(s._tail.transform, "tail edge", Vector2.one, 1, order).Radius(0).Gradient(edge, Draw.Rgba(0, 0, 0, 0));
                    s._tailEdgeB = ShapeView.Create(s._tail.transform, "tail edge", Vector2.one, 1, order).Radius(0).Gradient(edge, Draw.Rgba(0, 0, 0, 0));
                    s._tailEdgeA.transform.localPosition = Draw.W(new Vector2(-(cell / 2 - .5f), 0));
                    s._tailEdgeB.transform.localPosition = Draw.W(new Vector2(cell / 2 - .5f, 0));
                }
            }
            if (pulse)
            {
                s._shine = new GameObject("shine").transform;
                s._shine.SetParent(s.transform, false);
                s._shine.localRotation = Quaternion.Euler(0, 0, dir switch { Dir.R => 90, Dir.L => -90, Dir.U => 180, _ => 0 });
                var clear = Draw.Rgba(255, 255, 255, 0);
                s._shineBack = ShapeView.Create(s._shine, "shine back", Vector2.one, 1, order).Radius(0).Gradient(clear, White);
                s._shineFront = ShapeView.Create(s._shine, "shine front", Vector2.one, 1, order).Radius(0).Gradient(White, clear);
            }
            s.Update();
            return s;
        }

        /* PM_130 §1's check (&qa=1): from the strip's own drawn opacity, after the release: how long it stayed full and
           when it was down to half. "[qa-ev] strip-hold <full ms> <half ms> <white|red>". */
        public static bool QaLog;
        float _fullUntil = -1;
        bool _qaDone;
        void QaReleased(float now, float top, float a)
        {
            if (!QaLog || _qaDone || ReleasedAt < 0) return;
            if (_fullUntil < 0 && a < top * .98f) _fullUntil = now;
            if (a > top * .5f) return;
            _qaDone = true;
            float full = (_fullUntil < 0 ? now : _fullUntil) - ReleasedAt;
            Debug.Log($"[qa-ev] strip-hold {Mathf.RoundToInt(full * 1000)} {Mathf.RoundToInt((now - ReleasedAt) * 1000)} {(_red ? "red" : "white")}");
        }

        public int Order
        {
            set
            {
                if (_shape != null) _shape.SortingOrder = value;
                if (_tail != null) _tail.SortingOrder = value;
                if (_shineBack != null) { _shineBack.SortingOrder = value; _shineFront.SortingOrder = value; }
            }
        }

        /* Fade out (an exit, a turn, a release): .15 s; red: the way was shut, .4 s in red. */
        public void FadeOut(bool red = false)
        {
            if (_fadeAt >= 0 && !(red && !_red)) return;
            _red = red;
            _fadeAt = Time.unscaledTime;
            _fadeFor = red ? RedSeconds : FadeSeconds;
            if (red && _shape != null) _shape.Fill(Red);
            if (red && _tail != null) _tail.Gradient(Red, new Vector4(Red.x, Red.y, Red.z, 0));
        }

        /* PM_130 §1: the finger let go: it stays .30 s (white, or red when the way was shut), then fades in .20 s. */
        public void Release(bool red)
        {
            if (Released) return;
            Released = true; ReleasedAt = Time.unscaledTime;
            _red = red;
            _fadeAt = Time.unscaledTime + HoldSeconds;
            _fadeFor = ReleaseFadeSeconds;
            if (red && _shape != null) _shape.Fill(Red);
            if (red && _tail != null) _tail.Gradient(Red, new Vector4(Red.x, Red.y, Red.z, 0));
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
                float band = Mathf.Min(shown, _inside + (_tail != null ? .5f : 0));   // .5 pt under the tail: no seam
                var size = horizontal ? new Vector2(Mathf.Max(band, .01f), _width) : new Vector2(_width, Mathf.Max(band, .01f));
                _shape.Resize(size, 1);
                var centre = _start + _axis * band / 2;
                _shape.transform.localPosition = Draw.W(centre);
                var full = _start + _axis * shown / 2;
                var fullSize = horizontal ? new Vector2(Mathf.Max(shown, .01f), _width) : new Vector2(_width, Mathf.Max(shown, .01f));
                Rect = new Rect(full - fullSize / 2, fullSize);
                if (_tail != null)
                {
                    float past = Mathf.Max(0, shown - _inside);
                    _tail.gameObject.SetActive(past > .5f);
                    if (past > .5f)
                    {
                        _tail.Resize(new Vector2(_width, past), 1);   // unturned: the width across, the length down
                        _tail.transform.localPosition = Draw.W(_start + _axis * (_inside + past / 2));
                        if (_tailEdgeA != null) { _tailEdgeA.Resize(new Vector2(1, past), 1); _tailEdgeB.Resize(new Vector2(1, past), 1); }
                    }
                }
            }
            float a = _red ? RedAlpha : WhiteAlpha;
            // (tur 1, blind watcher on 13: the hammer's opened ways "çok soluk"): with Strong the pulse goes round 45 % too
            if (_pulse && !_red) a = Mathf.Lerp(Strong ? StrongPulseLow : PulseLow, Strong ? StrongPulseHigh : PulseHigh,
                .5f - .5f * Mathf.Cos((now - _born) / PulseSeconds * 2 * Mathf.PI));
            float top = a;
            if (_fadeAt >= 0)
            {
                float f = Mathf.Clamp01((now - _fadeAt) / _fadeFor);
                a *= 1 - f;
                if (f >= 1) { QaReleased(now, top, 0); Opacity = 0; Destroy(gameObject); return; }
            }
            if (Released) QaReleased(now, top, a);
            Opacity = a;
            _shape.Alpha(a);
            Shine131(now, a);
            if (_tail != null)
            {
                float ta = _red ? a : Mathf.Min(a * TailBoost, TailMax);
                _tail.Alpha(ta);
                if (_tailEdgeA != null) { float ea = _red ? 0 : a; _tailEdgeA.Alpha(ea); _tailEdgeB.Alpha(ea); }
            }
        }

        /* The flowing light: its middle runs from the piece's edge to the strip's end, fading in and out on the way. */
        void Shine131(float now, float a)
        {
            if (_shine == null) return;
            float len = _length * ShineLength;
            bool on = !_red && _fadeAt < 0 && _shown > len && a > .01f;
            _shine.gameObject.SetActive(on);
            if (!on) return;
            float t = Mathf.Repeat(now - _born, ShineSeconds) / ShineSeconds;
            float mid = Mathf.Lerp(len / 2, _shown - len / 2, t);
            _shine.localPosition = Draw.W(_start + _axis * mid);
            _shineBack.Resize(new Vector2(_width, len / 2), 1);
            _shineFront.Resize(new Vector2(_width, len / 2), 1);
            _shineBack.transform.localPosition = Draw.W(new Vector2(0, -len / 4));
            _shineFront.transform.localPosition = Draw.W(new Vector2(0, len / 4));
            float k = ShineAlpha * Mathf.Sin(t * Mathf.PI) * Mathf.Clamp01(a / WhiteAlpha);
            _shineBack.Alpha(k); _shineFront.Alpha(k);
        }
    }
}
