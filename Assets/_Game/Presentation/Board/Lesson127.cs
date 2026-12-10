using System.Collections.Generic;
using ReverseSolver.Core;
using TMPro;
using UnityEngine;

namespace ReverseSolver.Presentation
{
    /* PM_127 (Zeyd on the chain lesson: "it looks incredibly bad, a player understands nothing"; the lessons as Toon
       Blast's first 60 levels teach): the lessons' one visual language.
         dark       black 78 % over everything (board, background, HUD, the bar)
         lit        only the taught things, by their own shapes (BoardView.Light127: the piece with its chain and badges,
                    the wall strips drawn over the dark), a soft gold halo on the piece's edge; nothing spills off the board
         hand       the approved glove (p20), ~0.8 of a piece tall, fingertip on the piece's middle or its leading edge,
                    sliding one piece's length the way out and back (1.2 s); never over a lock, a bomb's number, the
                    chain's ring or a wall
         arrow      only for things off the board (a booster's slot): the cream ribbon arrow beside it
         box        cream #F6EBD3, a thick navy #1F3F8F edge, a thin gold line inside, a soft shadow; navy text, the
                    subject in CAPITALS and royal blue; right above or below the lit things (12-16 pt), centred, at most
                    86 % of the width; never over a lit thing or the hand
         Devam      the game's green button, half over the box's lower edge, only on a step with nothing to play
         praise     "Harika!" over the lit things for 0.8 s with a little sparkle and a tick */
    public static class Lesson127
    {
        public const float VeilAlpha = .78f;
        public const int VeilOrder = 4000, LitOrder = 4002, PatchOrder = 4004, ArrowOrder = 4008, HandOrder = 4010,
            BoxOrder = 4020, MiniOrder = 4030, PraiseOrder = 4045;
        public static readonly Vector4 Cream = Draw.Hex("#F6EBD3"), Navy = Draw.Hex("#1F3F8F"), Gold = Draw.Hex("#D9A83A"),
            Royal = Draw.Hex("#2456D6"), Ink = Draw.Hex("#1B2E5E");

        /* "**WORD**" -> the subject in royal blue (TextMeshPro rich text). */
        public static string Mark(string text)
        {
            var sb = new System.Text.StringBuilder();
            bool open = false;
            for (int i = 0; i < text.Length; i++)
            {
                if (i + 1 < text.Length && text[i] == '*' && text[i + 1] == '*')
                {
                    sb.Append(open ? "</color>" : "<color=#2456D6>");
                    open = !open; i++;
                    continue;
                }
                sb.Append(text[i]);
            }
            if (open) sb.Append("</color>");
            return sb.ToString();
        }

        public static string Plain(string text) => text.Replace("**", "");

        /* PM_130 §3.4: "**12**" -> bold royal blue (Jigo's numbers). */
        public static string MarkBold(string text) => Mark(text).Replace("<color=#2456D6>", "<b><color=#2456D6>").Replace("</color>", "</color></b>");

        /* A cream lesson panel (the box and the little scene's frame). */
        public static void Panel(Transform parent, Rect r, int order)
        {
            var box = ShapeView.Create(parent, "lesson box", r.size, 14, order).Radius(16).Fill(Cream)
                .Stroke(Navy, 4).Shadow(Draw.Rgba(0, 0, 0, .45f), 0, 4, 10);
            box.transform.localPosition = Draw.W(r.center);
            var line = ShapeView.Create(parent, "lesson box gold line", r.size - new Vector2(12, 12), 2, order + 1).Radius(11)
                .Fill(Vector4.zero).Stroke(Gold, 1.5f);
            line.transform.localPosition = Draw.W(r.center);
        }

        public static bool Overlaps(Rect a, IEnumerable<Rect> others)
        {
            foreach (var o in others) if (a.Overlaps(o)) return true;
            return false;
        }
    }

    /* The lesson's box: its text, and the Devam button when the step has nothing to play. Built at a centre. */
    public sealed class LessonBox127
    {
        public Transform Root;
        public Rect Rect, Button;
        public bool HasButton;
        TextView _text;

        /* PM_131 §2: at most two lines, at least 17 pt (20 pt when it fits); Jigo's face takes the box's left (level 1). */
        public const float MinPt = 17, JigoWidth = 50;
        /* The words' side room: 18 pt a side; in Jigo's box 12 (his face takes the left). */
        static float Pad131(bool jigo) => jigo ? 24 : 36;
        public static Vector2 Measure(Vector2 screen, string text, out float fontPt, bool jigo = false) => Measure(screen, text, out fontPt, out _, jigo, 0);
        /* `less`: the box that much narrower (PM_133_EK, 664: room for the tap cue beside it); fits: the words fit at >= 17 pt. */
        /* compact (PM_137 §3, 390 x 664: level 1's two lines 8 pt too tall for the room over the board): 17 pt and less
           room over and under the words, for a box with no clean place at its own size */
        /* line (PM_138 §2.1, 390 x 664: no room over the board for the box, which lay on the dark rows): the step's
           short words on one line in a slim strip, 17 pt, LineH138 tall, 15 pt a side */
        public const float LineH138 = 27, LinePad138 = 30, LineCue138 = 32;   // the cue's room in a tapped step's line
        /* PM_139 §5 (390 x 664, 6 and 13: the strip over the board 26.5 pt, the line 27): a strip at most 2 pt short takes
           the line at its own height; 17 pt words still sit in it */
        public const float LineMin139 = 25;
        public static float LineFor139(float room) => room >= LineMin139 && room < LineH138 ? Mathf.Floor(room * 2) / 2 : LineH138;
        public static Vector2 Measure(Vector2 screen, string text, out float fontPt, out bool fits, bool jigo, float less, bool compact = false, bool line = false)
        {
            float maxW = MaxWidth131(screen, jigo) - less;
            float side = jigo ? JigoWidth : 0;
            fontPt = compact || line ? MinPt : 20;
            using var cost = Cost136.Of("box.measure");
            var t = Probe138(Lesson127.Mark(text), fontPt);
            var tmp = t.GetComponent<TextMeshPro>();
            var size = tmp.GetPreferredValues(Lesson127.Mark(text));
            while (size.x > maxW - Pad131(jigo) - side && fontPt > MinPt) { fontPt -= 1; t.SizePt = fontPt; size = tmp.GetPreferredValues(Lesson127.Mark(text)); }
            fits = size.x <= maxW - Pad131(jigo) - side + .5f;
            Done138();
            if (line)
            {
                fits = !text.Contains('\n') && size.x <= maxW - LinePad138 + .5f;
                return new Vector2(Mathf.Min(maxW, Mathf.Max(120, size.x + LinePad138)), LineH138);
            }
            return new Vector2(Mathf.Min(maxW, Mathf.Max(190, size.x + Pad131(jigo) + 4 + side)), Mathf.Max(jigo ? 62 : 0, size.y + (compact ? 8 : 26)));   // the words' own line height (~1.6 em) keeps them off the edge
        }

        /* The box's widest: 86 % of the screen (330 pt at least); Jigo's box, with his face beside the words, the
           whole width but the 8 pt edges. */
        public static float MaxWidth131(Vector2 screen, bool jigo) =>
            jigo ? screen.x - 2 * Layout131.Edge : Mathf.Min(screen.x - 2 * Layout131.Edge, Mathf.Max(screen.x * .86f, 330));

        /* PM_138 §1 (WebGL 1x: a lesson step's first frame 12 ms, 5 of it the box's measuring): the words are measured
           on one text made once and kept, its renderer off, instead of a new text object each time (up to 8 a step).
           The same font, settings and numbers. */
        static TextView _probe138;
        static TextView Probe138(string text, float pt)
        {
            if (_probe138 == null)
            {
                var root = new GameObject("lesson box probe 138").transform;
                _probe138 = TextView.Create(root, "probe", text, pt, Lesson127.Ink);
                var r = _probe138.GetComponent<MeshRenderer>();
                if (r != null) r.enabled = false;
            }
            _probe138.SizePt = pt;
            _probe138.Text = text;
            return _probe138;
        }
        /* Outside Play (EditMode tests) the probe is not kept: nothing is left in the scene. */
        static void Done138()
        {
            if (Application.isPlaying || _probe138 == null) return;
            Object.DestroyImmediate(_probe138.transform.parent.gameObject);
            _probe138 = null;
        }

        /* PM_131 §2's check: the size the box gives the text, its lines, and whether it fits the box at that size. */
        public static (float pt, int lines, bool fits) Check131(Vector2 screen, string text, bool jigo = false)
        {
            Measure(screen, text, out float pt, jigo);
            float room = MaxWidth131(screen, jigo) - Pad131(jigo) - (jigo ? JigoWidth : 0);
            var t = Probe138(Lesson127.Mark(text), pt);
            var size = t.GetComponent<TextMeshPro>().GetPreferredValues(Lesson127.Mark(text));
            Done138();
            int lines = 1;
            foreach (char c in text) if (c == '\n') lines++;
            return (pt, lines, size.x <= room + .5f);
        }

        /* The box for text and, when the step changes its words later (its "stuck" line), for those too. */
        public static Vector2 MeasureBoth(Vector2 screen, string text, string alt, out float fontPt, bool jigo = false) =>
            MeasureBoth(screen, text, alt, out fontPt, out _, jigo, 0);
        public static Vector2 MeasureBoth(Vector2 screen, string text, string alt, out float fontPt, out bool fits, bool jigo, float less, bool compact = false, bool line = false)
        {
            var size = Measure(screen, text, out fontPt, out fits, jigo, less, compact, line);
            if (string.IsNullOrEmpty(alt)) return size;
            var other = Measure(screen, alt, out _, out bool fitsAlt, jigo, less, compact, line);
            fits &= fitsAlt;
            return Vector2.Max(size, other);
        }

        /* PM_137 §3 (390 x 664, level 1's "Hi, I'm Jigo!": no room for the tap cue under or beside the box): the cue in
           the box's lower right corner, when the last line (of the words and of the stuck words) leaves it 44 pt */
        public const float CueInside137 = 44;
        public static bool CueFitsInside137(string text, string alt, bool jigo, Vector2 size, float fontPt)
        {
            float room = size.x - (jigo ? JigoWidth : 0);
            foreach (var t in new[] { text, alt })
            {
                if (string.IsNullOrEmpty(t)) continue;
                var marked = Lesson127.Mark(t);
                int i = marked.LastIndexOf('\n');
                string last = i >= 0 ? marked.Substring(i + 1) : marked;
                var tv = Probe138(last, fontPt);
                float w = tv.GetComponent<TextMeshPro>().GetPreferredValues(last).x;
                Done138();
                if ((room - w) / 2 < CueInside137) return false;
            }
            return true;
        }

        public static LessonBox127 Make(Transform parent, Vector2 screen, string text, Vector2 center, bool button, bool jigo = false, string alt = null, bool sideCue = false, float less = 0, bool compact = false, bool cueInside = false, bool line = false, float lineH = 0)
        {
            var b = new LessonBox127();
            var size = MeasureBoth(screen, text, alt, out float font, out _, jigo, less, compact, line);
            if (line && button) size.x += LineCue138;
            if (line && lineH > 0) size.y = lineH;   // PM_139 §5: a strip over the board a touch under LineH138 (LineFor139)
            b._line = line;
            b.Root = new GameObject("lesson box").transform;
            b.Root.SetParent(parent, false);
            b.Rect = new Rect(center - size / 2, size);
            using (Cost136.Of("box.panel")) Lesson127.Panel(b.Root, b.Rect, Lesson127.BoxOrder);
            float side = jigo ? JigoWidth : 0;
            if (jigo)
            {
                var face = Resources.Load<Sprite>("Art/yeni/tutorial/Speech/jigo-avatar");
                if (face != null)
                {
                    var r = Draw.Child<SpriteRenderer>(b.Root, "jigo");
                    r.sprite = face; r.sortingOrder = Lesson127.BoxOrder + 3;
                    r.transform.localPosition = Draw.W(b.Rect.xMin + 6 + 21, center.y);
                    r.transform.localScale = new Vector3(42 / face.bounds.size.x, 49 / face.bounds.size.y, 1);
                }
            }
            b._center = center + new Vector2(side / 2, 0);
            b._font = font;
            using (Cost136.Of("box.text")) b._text = TextView.Create(b.Root, "lesson text", Lesson127.Mark(text), font, Lesson127.Ink, order: Lesson127.BoxOrder + 3);
            b._text.transform.localPosition = Draw.W(b._center);
            b.HasButton = button;
            // PM_130 §2.1, PM_131: no button; the spot at the box's lower edge where the tap cue (TapCue130) beats
            if (button) b.Button = new Rect(center.x - 16, b.Rect.yMax - 2, 32, 32);
            // PM_131 tur 4 (390 x 664): no room under the box: the spot at its right, the finger level with the words
            if (button && sideCue) b.Button = new Rect(b.Rect.xMax + 1, b.Rect.center.y - 16, 32, 32);
            // PM_137 §3: in the box's lower right corner (the fingertip 26 pt in, 32 pt up; the glove inside the box)
            if (button && cueInside) b.Button = new Rect(b.Rect.xMax - 42, b.Rect.yMax - 36, 32, 32);
            // PM_138 §2.1: the slim line: the spot in its right end, the fingertip on the words' level (the glove hangs
            // under the strip, over the frame's rim, never on the dark rows)
            if (button && line) { b.Button = new Rect(b.Rect.xMax - LineCue138 - 4, b.Rect.yMin, LineCue138, b.Rect.height); b.CueAt = new Vector2(b.Rect.xMax - 20, b.Rect.center.y + 2); }
            else if (button) b.CueAt = b.Button.center + new Vector2(0, -12);
            if (line) b._text.transform.localPosition = Draw.W(b.Rect.center + new Vector2(button ? -LineCue138 / 2 : 0, 0));
            return b;
        }
        /* Where the tap cue's fingertip beats (TapCue130). */
        public Vector2 CueAt;
        bool _line;
        public bool Line => _line;

        /* The whole footprint: the box and the button under it (or beside it). */
        public Rect Footprint => HasButton ? Rect.MinMaxRect(Rect.xMin, Mathf.Min(Rect.yMin, Button.yMin), Mathf.Max(Rect.xMax, Button.xMax), Mathf.Max(Rect.yMax, Button.yMax)) : Rect;

        public static float FootHeight(Vector2 size, bool button) => size.y + (button ? 30 : 0);
        /* The room a tap cue beside the box takes (the spot and a point to spare). */
        public const float SideCue = 34;

        /* PM_130 §2.1: a tap anywhere goes on; the box keeps a small spot under it for the beating finger. */
        public static bool TapCue = true;

        public void SetText(string text)
        {
            if (_text == null) return;
            _text.Text = Lesson127.Mark(text);
            _text.SizePt = _font; _text.FitWidth(Rect.width - (_line ? LinePad138 : 36), MinPt);
        }

        Vector2 _center;
        float _font = 20;

        /* PM_131 §2: "Great!" in the box itself for 0.8 s (a pop and the tick; no flying word). */
        public void Praise(string text = null)
        {
            if (_text == null) return;
            // PM_133_EK §1: the wand lesson's "Now it got out!" (marked like a step's line) in place of "Great!"
            _text.Text = text != null ? "<b>" + Lesson127.Mark(text) + "</b>" : "<b><color=#2456D6>" + Lang.T("Great!", "Harika!") + "</color></b>";
            _text.SizePt = _line ? _font : Mathf.Max(_font, 24);   // PM_138: the slim line keeps its height
            _text.FitWidth(Rect.width - (_line ? LinePad138 : 36), _line ? 14 : MinPt);
        }

        public void TickPraise(float k)
        {
            if (_text == null) return;
            float pop = k < .18f ? Mathf.Lerp(.6f, 1.12f, k / .18f) : k < .32f ? Mathf.Lerp(1.12f, 1, (k - .18f) / .14f) : 1;
            _text.transform.localScale = Vector3.one * pop;
        }

        public void Offset(Vector2 by) { if (Root != null) Root.localPosition = Draw.W(by) - Draw.W(0, 0); }
    }

    /* The approved glove (p20's hand-glove-back, TASK41's lean), PM_127's measures: ~0.8 of a piece tall; the
       fingertip on its spot; on a slide it presses, slides `travel` the way out and comes back (1.2 s); on a tap
       it presses and lifts. Only graphics. */
    public sealed class Hand127 : MonoBehaviour
    {
        const float Cycle = 1.2f, Lean = 24f;
        SpriteRenderer _r;
        Sprite _up, _down;
        Transform _pivot;
        Vector2 _tip, _travel;
        float _born;
        public float Height { get; private set; }
        public static readonly Vector2 TipInArt = new Vector2(128f / 256, 6f / 360);

        public static Hand127 Show(Transform parent, Vector2 tip, Vector2 travel, float height, int order, bool mirror = false, bool flip = false)
        {
            var up = Resources.Load<Sprite>("Art/hand-glove-back");
            var h = new GameObject("PM127 hand").AddComponent<Hand127>();
            h.transform.SetParent(parent, false);
            h._tip = tip; h._travel = travel; h.Height = height; h._born = Time.unscaledTime;
            h._pivot = new GameObject("pivot").transform; h._pivot.SetParent(h.transform, false);
            h._pivot.localRotation = Quaternion.Euler(0, 0, (mirror ? -Lean : Lean) + (flip ? 180 : 0));   // near the right edge: the wrist to the lower left; flip: from above (PM_131 tur 1: a push down onto a wall over the bar)
            if (up != null)
            {
                h._up = up; h._down = Resources.Load<Sprite>("Art/hand-glove-back-press") ?? up;
                h._r = Draw.Child<SpriteRenderer>(h._pivot, "glove");
                h._r.sprite = up; h._r.sortingOrder = order; h._r.flipX = mirror;
                float k = height / up.bounds.size.y;
                h._r.transform.localScale = new Vector3(k, k, 1);
                // the fingertip on the pivot: the sprite's centre goes down and a little across
                var size = up.bounds.size * k;
                h._r.transform.localPosition = new Vector3((.5f - TipInArt.x) * size.x, -(.5f - TipInArt.y) * size.y, 0);
            }
            h.Tick();
            return h;
        }

        /* Where the glove covers (layout points), over the whole slide: the rotated art's box at its start and end. */
        public static Rect Footprint(Vector2 tip, Vector2 travel, float height, bool mirror = false, bool flip = false)
        {
            float w = height * 256f / 360f;
            var corners = new[] { new Vector2(-w / 2, -.02f * height), new Vector2(w / 2, -.02f * height), new Vector2(-w / 2, height), new Vector2(w / 2, height) };
            float lean = (mirror ? Lean : -Lean) + (flip ? 180 : 0);
            float c = Mathf.Cos(lean * Mathf.Deg2Rad), s = Mathf.Sin(lean * Mathf.Deg2Rad);   // y down: the wrist to the lower right (mirror: left)
            float x0 = float.MaxValue, y0 = float.MaxValue, x1 = float.MinValue, y1 = float.MinValue;
            foreach (var at in new[] { tip, tip + travel })
                foreach (var p in corners)
                {
                    var q = at + new Vector2(p.x * c - p.y * s, p.x * s + p.y * c);
                    x0 = Mathf.Min(x0, q.x); y0 = Mathf.Min(y0, q.y); x1 = Mathf.Max(x1, q.x); y1 = Mathf.Max(y1, q.y);
                }
            return Rect.MinMaxRect(x0, y0, x1, y1);
        }

        /* The glove's own covered area near the fingertip, in layout points: the finger is narrow (about a third of
           the art's width for its top third), the palm wide; the drawn box is a fair upper bound for its lower part. */
        public static List<Rect> Covered(Vector2 tip, Vector2 travel, float height, bool mirror = false, bool flip = false)
        {
            var list = new List<Rect>();
            float w = height * 256f / 360f;
            float lean = (mirror ? Lean : -Lean) + (flip ? 180 : 0);
            float c = Mathf.Cos(lean * Mathf.Deg2Rad), s = Mathf.Sin(lean * Mathf.Deg2Rad);
            foreach (var at in new[] { tip, tip + travel * .5f, tip + travel })
            {
                // finger: x -w*.17..w*.17, y 0..h*.38; palm: x -w*.45..w*.45, y h*.32..h
                foreach (var (ax, ay, bx, by) in new[] { (-w * .17f, 0f, w * .17f, height * .38f), (-w * .45f, height * .32f, w * .45f, height) })
                {
                    float x0 = float.MaxValue, y0 = float.MaxValue, x1 = float.MinValue, y1 = float.MinValue;
                    foreach (var p in new[] { new Vector2(ax, ay), new Vector2(bx, ay), new Vector2(ax, by), new Vector2(bx, by) })
                    {
                        var q = at + new Vector2(p.x * c - p.y * s, p.x * s + p.y * c);
                        x0 = Mathf.Min(x0, q.x); y0 = Mathf.Min(y0, q.y); x1 = Mathf.Max(x1, q.x); y1 = Mathf.Max(y1, q.y);
                    }
                    list.Add(Rect.MinMaxRect(x0, y0, x1, y1));
                }
            }
            return list;
        }

        public void Restart() => _born = Time.unscaledTime;
        /* The editor's checks hold the hand at one point of its loop (0 the start, .7 the far end of the slide). */
        public static float? Freeze127;
        public void TickNow() => Tick();

        void Update() => Tick();

        void Tick()
        {
            if (_pivot == null) return;
            float t = Freeze127 ?? ((Time.unscaledTime - _born) % Cycle) / Cycle;
            bool slide = _travel.sqrMagnitude > 1;
            float press = Mathf.Clamp01(t / .12f), move, scale, alpha = 1;
            bool down;
            if (slide)
            {
                move = t < .12f ? 0 : t < .6f ? Mathf.SmoothStep(0, 1, (t - .12f) / .48f) : t < .78f ? 1 : 1 - Mathf.SmoothStep(0, 1, (t - .78f) / .22f);
                down = t >= .06f && t < .78f;
                scale = down ? .92f : 1;
            }
            else
            {
                move = 0;
                down = t >= .2f && t < .5f;
                scale = down ? .9f : t < .2f ? Mathf.Lerp(1.04f, 1, t / .2f) : 1;
                alpha = t > .85f ? Mathf.Lerp(1, .55f, (t - .85f) / .15f) : 1;
            }
            var at = _tip + _travel * move + new Vector2(0, down ? 0 : -4 * (1 - press));
            transform.localPosition = Draw.W(at);
            _pivot.localScale = Vector3.one * scale;
            if (_r != null) { _r.sprite = down ? _down : _up; _r.color = new Color(1, 1, 1, alpha); }
        }
    }

    /* "Harika!" over the lit things: a pop, a little sparkle, a tick; 0.8 s. */
    public static class Praise127
    {
        public static void Show(Transform parent, Vector2 at, Vector2 screen)
        {
            var root = new GameObject("PM127 praise").transform;
            root.SetParent(parent, false);
            at.x = Mathf.Clamp(at.x, 90, screen.x - 90);
            at.y = Mathf.Max(at.y, 60);
            root.localPosition = Draw.W(at);
            var label = TextView.Create(root, "praise", Lang.T("Great!", "Harika!"), 34, Draw.Hex("#FFE27A"), order: Lesson127.PraiseOrder + 2)
                .Heading(TextView.RimTeal);
            var sparks = new List<ShapeView>();
            for (int i = 0; i < 8; i++)
            {
                var sp = ShapeView.Create(root, "spark", Vector2.one * 9, 2, Lesson127.PraiseOrder).Radius(4.5f).Fill(Draw.Hex("#FFF3B0"));
                sparks.Add(sp);
            }
            UiSounds.Request(UiSounds.Kind.Tick);
            Tweens.Run(root, .8f, t =>
            {
                if (root == null) return;
                float k = t * .8f;
                float pop = k < .16f ? Mathf.Lerp(.55f, 1.12f, k / .16f) : k < .26f ? Mathf.Lerp(1.12f, 1, (k - .16f) / .1f) : 1;
                label.transform.localScale = Vector3.one * pop;
                label.Alpha = k < .6f ? 1 : 1 - (k - .6f) / .2f;
                label.transform.localPosition = Draw.W(0, -10 * t) - Draw.W(0, 0);
                for (int i = 0; i < sparks.Count; i++)
                {
                    float an = i * Mathf.PI / 4 + .3f;
                    float r = Mathf.Lerp(30, 86, Mathf.Clamp01(k / .5f));
                    sparks[i].transform.localPosition = Draw.W(Mathf.Cos(an) * r * 1.3f, Mathf.Sin(an) * r * .6f) - Draw.W(0, 0);
                    sparks[i].Alpha(Mathf.Clamp01(1 - k / .5f));
                }
            }, () => { if (root != null) Object.Destroy(root.gameObject); });
        }
    }

    /* PM_127 §3.1 (Zeyd's own wish, the chain lesson only): a little scene in a cream box under the HUD, the real
       pieces and chain drawn small, a 2.4 s loop with one line under it.
         1 "stuck"           A slides, the chain pulls tight, A springs back like rubber; B, against C, shakes
         2 "the other first"  C slides out, then A and B leave together
       A and B are the pair's two ends (a look-only copy of the level with the pair split: LevelData.SplitForScene). */
    public sealed class ChainMini127 : MonoBehaviour
    {
        const float Loop = 2.4f;
        /* PM_132 §4: scene 3 tells it whole on the step tapped through: A slides its own free way, the chain pulls
           taut, B is stuck so both come back; then B's way opens and both go out that way together. */
        public const float Part1 = 1.7f, Loop3 = Part1 + Loop;
        PieceView _a, _b, _c;
        Transform _aEnd, _bEnd;
        Vector2 _dir;
        float _cell, _born;
        int _scene;
        TextView _caption;
        Rect _frame;
        public Rect Frame => _frame;
        BoardView _board;
        bool _imaged;
        ChainRope _rope;
        float _roomAB = 2.2f, _roomC = 2.2f;

        /* PM_131 §2: the scene's box (in band 1 or 3, never on the board): at most 240 x 150, at least 180 x 110. */
        public const float MinHeight = 110;
        public static Vector2 Size(Vector2 screen) => new Vector2(Mathf.Clamp(screen.x * .62f, 180, 240), 150);

        public static ChainMini127 Show(Transform parent, Rect frame, BoardView board, int pair, Cell endA, int opener, Dir dir, int scene)
        {
            var v = new GameObject("PM127 chain scene").AddComponent<ChainMini127>();
            v.transform.SetParent(parent, false);
            v._born = Time.unscaledTime; v._scene = scene; v._dir = new Vector2(dir.Dx(), dir.Dy());
            var size = frame.size;
            v._frame = frame;
            Lesson127.Panel(v.transform, v._frame, Lesson127.MiniOrder);
            var level = board.Session.Level;
            var cells = level.Pieces[pair];
            var endB = cells[0].Equals(endA) ? cells[1] : cells[0];
            var copy = level.SplitForScene(pair);
            var miniBoard = new Board(copy);
            int idxA = cells[0].Equals(endA) ? pair : copy.Pieces.Count - 1, idxB = idxA == pair ? copy.Pieces.Count - 1 : pair;
            // the three cells' box, centred a little left of the frame's middle (room for the way out)
            var cs = new[] { endA, endB, level.Pieces[opener][0] };
            int x0 = int.MaxValue, y0 = int.MaxValue, x1 = int.MinValue, y1 = int.MinValue;
            foreach (var c in cs) { x0 = Mathf.Min(x0, c.X); y0 = Mathf.Min(y0, c.Y); x1 = Mathf.Max(x1, c.X); y1 = Mathf.Max(y1, c.Y); }
            // PM_131 tur 1: the cells (and their tabs) inside the frame, over its caption (a piece stood on the frame's rim)
            var area = Rect.MinMaxRect(frame.xMin + 8, frame.yMin + 8, frame.xMax - 8, frame.yMax - 34);
            int cols = x1 - x0 + 1, rows = y1 - y0 + 1;
            float cell = v._cell = Mathf.Min(64, area.height / (rows + .6f), (size.x - 60) / (cols + 1.2f));
            var group = new GameObject("scene").transform;
            group.SetParent(v.transform, false);
            var sg = group.gameObject.AddComponent<UnityEngine.Rendering.SortingGroup>();
            sg.sortingOrder = Lesson127.MiniOrder + 3;
            var middle = area.center - v._dir * cell * .55f;   // the line goes under, inside the frame
            float hw = cols * cell / 2 + .3f * cell, hh = rows * cell / 2 + .3f * cell;
            middle.x = Mathf.Clamp(middle.x, area.xMin + hw, Mathf.Max(area.xMin + hw, area.xMax - hw));
            middle.y = Mathf.Clamp(middle.y, area.yMin + hh, Mathf.Max(area.yMin + hh, area.yMax - hh));
            var origin = middle - new Vector2((x0 + x1 + 1) / 2f, (y0 + y1 + 1) / 2f) * cell;
            group.localPosition = Draw.W(origin);
            var image = board.Image;
            v._board = board; v._imaged = image != null;
            PieceView Make(int index)
            {
                var pv = PieceView.Create(group, miniBoard, index, cell, 10 + index);
                if (image != null) pv.SetImage(image, 1);
                pv.SetHalo(1);
                return pv;
            }
            v._a = Make(idxA); v._b = Make(idxB); v._c = Make(opener);
            v._aEnd = new GameObject("end A").transform; v._aEnd.SetParent(v._a.transform, false);
            v._aEnd.localPosition = Draw.W((endA.X + .5f) * cell, (endA.Y + .5f) * cell);
            v._bEnd = new GameObject("end B").transform; v._bEnd.SetParent(v._b.transform, false);
            v._bEnd.localPosition = Draw.W((endB.X + .5f) * cell, (endB.Y + .5f) * cell);
            int chainNo = 0;   // PM_131 tur 1: the board's own chain (its colour), not always the first one's
            for (int i = 0; i < pair; i++) if (level.Pieces[i].Length > 1) chainNo++;
            var rope = ChainView.BuildT28(group, new Vector2((endA.X + .5f) * cell, (endA.Y + .5f) * cell), new Vector2((endB.X + .5f) * cell, (endB.Y + .5f) * cell),
                cell, chainNo, 200, new Vector2(-1e4f, -1e4f), new Vector2(1e4f, 1e4f));
            rope.Follow(v._aEnd, v._bEnd);
            v._rope = rope;
            // PM_131 tur 5 (blind viewer on 7: the pair went out over the caption, "so●a"): the way out ends at the
            // scene's own area (over the caption), each piece gone by its edge
            float Room(params Cell[] cs2)
            {
                float best = float.MaxValue;
                foreach (var c in cs2)
                {
                    var lo = origin + new Vector2(c.X, c.Y) * cell - Vector2.one * cell * .2f;   // the tabs too
                    var hi = origin + new Vector2(c.X + 1, c.Y + 1) * cell + Vector2.one * cell * .2f;
                    float r = v._dir.x > 0 ? area.xMax - hi.x : v._dir.x < 0 ? lo.x - area.xMin : v._dir.y > 0 ? area.yMax - hi.y : lo.y - area.yMin;
                    best = Mathf.Min(best, r);
                }
                return Mathf.Clamp(best / cell + .55f, .6f, 2.2f);   // gone a little before its tabs reach the edge
            }
            v._roomAB = Room(endA, endB);
            v._roomC = Room(level.Pieces[opener]);
            v._caption = TextView.Create(v.transform, "scene line", "", 15, Lesson127.Ink, order: Lesson127.MiniOrder + 2);
            v._caption.transform.localPosition = Draw.W(v._frame.center.x, v._frame.yMax - 19);
            v.SetScene(scene);
            return v;
        }

        public void SetScene(int scene)
        {
            _scene = scene; _born = Time.unscaledTime;
            _captionPart = -1;
            Caption(scene == 2 ? 2 : 1);
            if (_caption != null) { _caption.SizePt = 15; _caption.FitWidth(_frame.width - 18, 12); }
            Tick();
        }

        void Update()
        {
            // the painting may arrive after the scene was drawn
            if (!_imaged && _board != null && _board.Image != null)
            {
                _imaged = true;
                foreach (var pv in new[] { _a, _b, _c }) if (pv != null) pv.SetImage(_board.Image, 1);
            }
            Tick();
        }

        int _captionPart = -1;
        void Caption(int part)
        {
            if (_caption == null || part == _captionPart) return;
            _captionPart = part;
            _caption.Text = part == 1 ? Lang.T("One end stuck: both stay.", "Bir ucu takılırsa ikisi de kalır.")
                : Lang.T("Clear the way, then both go.", "Önce yolu aç, sonra ikisi çıkar.");
            _caption.SizePt = 15; _caption.FitWidth(_frame.width - 18, 12);
        }

        static float Out(float k) => 1 - (1 - k) * (1 - k);

        void Place(PieceView pv, float along, float alpha)
        {
            if (pv == null) return;
            pv.SetOffset(_dir * along * _cell);
            pv.SetAlpha(alpha);
        }

        void Tick()
        {
            float t = (Time.unscaledTime - _born) % (_scene == 3 ? Loop3 : Loop);
            int part = _scene == 3 ? (t < Part1 ? 1 : 2) : _scene;
            if (_scene == 3) { Caption(part); if (part == 2) t -= Part1; }
            if (part == 1)
            {
                float a = 0, b = 0;
                if (t > .2f && t < .7f) a = .4f * Out((t - .2f) / .5f);                       // A slides
                else if (t >= .7f && t < 1.25f)
                {
                    float k = (t - .7f) / .55f;                                              // rubber back with a bounce
                    a = .4f * Mathf.Cos(k * Mathf.PI * 1.5f) * (1 - k);
                }
                if (t > .45f && t < 1.0f) b = .05f * Mathf.Sin((t - .45f) * 50) * (1 - (t - .45f) / .55f);   // B shakes on C
                Place(_a, a, 1); Place(_b, b, 1); Place(_c, 0, 1);
                if (_rope != null) _rope.Fade = 1;
            }
            else
            {
                float c = 0, ab = 0, fadeC = 1, fadeAB = 1;
                if (t > .2f) c = _roomC * Mathf.SmoothStep(0, 1, Mathf.Clamp01((t - .2f) / .55f));
                if (t > .95f) ab = _roomAB * Mathf.SmoothStep(0, 1, Mathf.Clamp01((t - .95f) / .6f));
                fadeC = 1 - Mathf.Clamp01((c - _roomC * .4f) / (_roomC * .6f));
                fadeAB = 1 - Mathf.Clamp01((ab - _roomAB * .4f) / (_roomAB * .6f));
                if (t > 2.0f) { c = ab = 0; fadeC = fadeAB = Mathf.Clamp01((t - 2.0f) / .3f); }
                Place(_a, ab, fadeAB); Place(_b, ab, fadeAB); Place(_c, c, fadeC);
                if (_rope != null) _rope.Fade = fadeAB;
            }
        }
    }
}
