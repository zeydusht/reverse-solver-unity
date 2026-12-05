using ReverseSolver.Core;
using UnityEngine;

namespace ReverseSolver.Presentation
{
    /* PM_130 §2.1 (Zeyd: "no Got-it button; tap anywhere, like Toon Blast"): a step with nothing to play goes on from a
       tap anywhere, once its box has been up 0.6 s (a step with a little scene: one whole loop). Then a small, faint,
       beating finger appears under the box: the game's glove, pressing. No words. */
    public sealed class TapCue130 : MonoBehaviour
    {
        SpriteRenderer _r;
        float _born;
        Vector2 _at;

        public static TapCue130 Show(Transform parent, Vector2 at, int order)
        {
            var c = new GameObject("PM130 tap cue").AddComponent<TapCue130>();
            c.transform.SetParent(parent, false);
            c._born = Time.unscaledTime; c._at = at;
            var sprite = Resources.Load<Sprite>("Art/hand-glove-back");
            if (sprite != null)
            {
                c._r = Draw.Child<SpriteRenderer>(c.transform, "glove");
                c._r.sprite = sprite; c._r.sortingOrder = order;
                float k = 30f / sprite.bounds.size.y;   // ~30 pt tall
                c._r.transform.localScale = new Vector3(k, k, 1);
                c._r.transform.localPosition = new Vector3(0, -sprite.bounds.size.y * k * .38f, 0);   // the fingertip on the spot
            }
            c.Tick();
            return c;
        }

        void Update() => Tick();

        void Tick()
        {
            float t = Time.unscaledTime - _born;
            float fadeIn = Mathf.Clamp01(t / .25f);
            float beat = (t % 1.1f) / 1.1f;
            float press = beat < .25f ? Mathf.SmoothStep(0, 1, beat / .25f) : beat < .45f ? 1 - Mathf.SmoothStep(0, 1, (beat - .25f) / .2f) : 0;
            transform.localPosition = Draw.W(_at + new Vector2(0, 3 * press));
            transform.localScale = Vector3.one * (1 - .1f * press);
            if (_r != null) _r.color = new Color(1, 1, 1, fadeIn * (.42f + .16f * press));
        }
    }

    /* PM_130 §2.4: the bomb lesson's little scene, in the chain scene's cream box under the HUD: the left bomb's own
       piece and the game's bomb counting 2 -> 1 -> 0, the bang, "Level over!"; a 2.4 s loop. */
    public sealed class BombMini130 : MonoBehaviour
    {
        public const float Loop = 2.4f;
        Rect _frame;
        public Rect Frame => _frame;
        PieceView _piece;
        BombBadge _badge;
        ShapeView _flash;
        TextView _caption, _rule;
        float _born;
        int _shown = -1;
        BoardView _board;
        bool _imaged;

        public static BombMini130 Show(Transform parent, Vector2 screen, float top, BoardView board, int bombPiece)
        {
            var v = new GameObject("PM130 bomb scene").AddComponent<BombMini130>();
            v.transform.SetParent(parent, false);
            v._born = Time.unscaledTime; v._board = board;
            var size = new Vector2(Mathf.Min(220, screen.x * .58f), 146);
            v._frame = new Rect(new Vector2(screen.x / 2 - size.x / 2, top), size);
            Lesson127.Panel(v.transform, v._frame, Lesson127.MiniOrder);
            var group = new GameObject("scene").transform;
            group.SetParent(v.transform, false);
            var sg = group.gameObject.AddComponent<UnityEngine.Rendering.SortingGroup>();
            sg.sortingOrder = Lesson127.MiniOrder + 3;
            float cell = 58;
            var level = board.Session.Level;
            var home = level.Pieces[bombPiece][0];
            var middle = v._frame.center - new Vector2(0, 14);
            group.localPosition = Draw.W(middle - new Vector2(home.X + .5f, home.Y + .5f) * cell);
            v._piece = PieceView.Create(group, new Board(level), bombPiece, cell, 10);
            if (board.Image != null) { v._piece.SetImage(board.Image, 1); v._imaged = true; }
            v._piece.SetHalo(1);
            var badgeRoot = new GameObject("badge").transform;
            badgeRoot.SetParent(v.transform, false);
            var bsg = badgeRoot.gameObject.AddComponent<UnityEngine.Rendering.SortingGroup>();
            bsg.sortingOrder = Lesson127.MiniOrder + 5;
            v._badge = new BombBadge(badgeRoot, middle, cell, 10) { Fuse = 2 };
            v._flash = ShapeView.Create(v.transform, "bang", Vector2.one * cell * 1.6f, 3, Lesson127.MiniOrder + 8).Radius(cell * .8f)
                .Fill(Draw.Rgba(255, 170, 60, .9f));
            v._flash.transform.localPosition = Draw.W(middle);
            v._flash.Alpha(0);
            v._caption = TextView.Create(v.transform, "scene line", Lang.T("Level over!", "Bölüm biter!"), 16, Draw.Hex("#C0392B"), order: Lesson127.MiniOrder + 9)
                .Heading(TextView.RimTeal);
            // PM_130 tur 1 (Codex 3, blind watcher on 11: the loop's frames showed an empty box and a line stuck to its
            // edge): "Level over!" comes up where the piece blew, and the rule stays written under the scene
            v._caption.transform.localPosition = Draw.W(middle);
            v._caption.Alpha = 0;
            v._rule = TextView.Create(v.transform, "scene rule", Lesson127.Mark(Lang.T("At **0** it blows up!", "**0** olunca patlar!")), 15, Lesson127.Ink,
                order: Lesson127.MiniOrder + 9);
            v._rule.transform.localPosition = Draw.W(v._frame.center.x, v._frame.yMax - 21);
            v.Tick();
            return v;
        }

        void Update()
        {
            if (!_imaged && _board != null && _board.Image != null && _piece != null) { _imaged = true; _piece.SetImage(_board.Image, 1); }
            Tick();
        }

        void Tick()
        {
            float t = (Time.unscaledTime - _born) % Loop;
            int fuse = t < .55f ? 2 : t < 1.1f ? 1 : 0;
            if (fuse != _shown)
            {
                if (fuse == 2) { _badge.Revive(2); }
                else { _badge.Fuse = fuse; _badge.Tick(); }
                if (fuse == 0) _badge.Explode();
                _shown = fuse;
            }
            float bang = t < 1.1f ? 0 : Mathf.Clamp01((t - 1.1f) / .35f);
            _flash.transform.localScale = Vector3.one * Mathf.Lerp(.4f, 1.3f, bang);
            _flash.Alpha(t < 1.1f ? 0 : 1 - bang);
            float gone = t < 1.2f ? 1 : t > 2.1f ? Mathf.Clamp01((t - 2.1f) / .3f) : 0;
            _piece.SetAlpha(gone);
            _badge.Root.gameObject.SetActive(t < 1.3f || t > 2.1f);
            _caption.Alpha = t < 1.3f ? 0 : t < 1.45f ? (t - 1.3f) / .15f : t < 2.15f ? 1 : Mathf.Clamp01(1 - (t - 2.15f) / .2f);
        }
    }

    /* PM_130 §2.1: the practice's task, once, with no dark: a cream box that does not stop the game and goes at the
       first touch or move; and "Try again!" over the board before a practice is rewound. */
    public static class LessonNote130
    {
        /* `board` (PM_130 tur 1, blind watchers on 3 and 21: the task box lay on the top row while the player played):
           the box goes off the board where there is room, else the side with more room as before. */
        public static LessonBox127 Task(Transform parent, Vector2 screen, string text, Rect target, float top, float bottom, Rect board = default)
        {
            var size = LessonBox127.Measure(screen, text, out _);
            var keep = new System.Collections.Generic.List<Rect> { target };
            if (board.width > 0) keep.Add(board);
            var center = TutorialSpotlight.PlaceBox(screen, target, keep, size, false, top, bottom);
            var box = LessonBox127.Make(parent, screen, text, center, false);
            var root = box.Root;
            Tweens.Run(root, .25f, k => { if (root != null) root.localScale = Vector3.one * Mathf.LerpUnclamped(.85f, 1, BoosterFx74.OutCubic(k)); });
            return box;
        }

        public static void Dismiss(LessonBox127 box)
        {
            var root = box?.Root;
            if (root == null) return;
            Tweens.Kill(root);
            var sprites = root.GetComponentsInChildren<SpriteRenderer>();
            var texts = root.GetComponentsInChildren<TextView>();
            Tweens.Run(root, .2f, k =>
            {
                foreach (var s in sprites) if (s != null) { var c = s.color; c.a = 1 - k; s.color = c; }
                foreach (var t in texts) if (t != null) t.Alpha = 1 - k;
            }, () => { if (root != null) Object.Destroy(root.gameObject); });
        }

        public static void Retry(Transform parent, Vector2 at, Vector2 screen, float seconds)
        {
            var root = new GameObject("PM130 try again").transform;
            root.SetParent(parent, false);
            root.localPosition = Draw.W(at);
            var label = TextView.Create(root, "retry", Lang.T("Try again!", "Tekrar dene!"), 40, Draw.Hex("#FFE27A"), order: Lesson127.PraiseOrder + 2)
                .Heading(TextView.RimTeal);
            label.FitWidth(screen.x - 40, 24);
            UiSounds.Request(UiSounds.Kind.Tick);
            Tweens.Run(root, seconds, t =>
            {
                if (root == null) return;
                float k = t * seconds;
                float pop = k < .18f ? Mathf.Lerp(.5f, 1.12f, k / .18f) : k < .3f ? Mathf.Lerp(1.12f, 1, (k - .18f) / .12f) : 1;
                label.transform.localScale = Vector3.one * pop;
                label.Alpha = k < seconds - .25f ? 1 : (seconds - k) / .25f;
            }, () => { if (root != null) Object.Destroy(root.gameObject); });
        }
    }
}
