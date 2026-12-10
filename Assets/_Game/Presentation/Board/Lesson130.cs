using System.Collections.Generic;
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
        float _base = .42f, _swing = .16f;
        /* PM_140 §2.4: the slim line's cue (390 x 664) at 70 %. */
        public void Solid140() { _base = .70f; _swing = 0; Tick(); }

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
            if (_r != null) _r.color = new Color(1, 1, 1, fadeIn * (_base + _swing * press));
        }
    }

    /* PM_130 §2.4: the bomb lesson's little scene, in the chain scene's cream box under the HUD: the left bomb's own
       piece and the game's bomb counting 2 -> 1 -> 0, the bang, "Level over!"; PM_131 §4.5: a 3.0 s loop, the bang
       on the screen 0.9 s; in band 1 or 3 (Layout131), never on the board. */
    public sealed class BombMini130 : MonoBehaviour
    {
        /* PM_133 §4: at 0 the piece flashes red three times, cracks and flies apart in shards with smoke (Blast133);
           "Level over!" on the bang's frame (PM_133_EK §4). */
        /* PM_133_EK §4: the loop's last frame is the bang itself: the shards thrown, the smoke, "Level over!" on
           them for 0.8 s (the blast holds still), then the loop starts again (no empty box). */
        public const float BangAt = 1.2f, FreezeB = .22f, Hold = .8f;
        public const float CaptionAt = BangAt + Blast133.FlashFor + FreezeB, Loop = CaptionAt + Hold;
        public const float BangFor = Blast133.FlashFor + FreezeB;
        Blast133 _blast;
        Rect _frame;
        public Rect Frame => _frame;
        PieceView _piece;
        BombBadge _badge;
        TextView _caption, _rule;
        float _born;
        int _shown = -1;
        BoardView _board;
        bool _imaged;

        public static Vector2 Size(Vector2 screen) => new Vector2(Mathf.Clamp(screen.x * .58f, 180, 220), 146);

        public static BombMini130 Show(Transform parent, Rect frame, BoardView board, int bombPiece)
        {
            var v = new GameObject("PM130 bomb scene").AddComponent<BombMini130>();
            v.transform.SetParent(parent, false);
            v._born = Time.unscaledTime; v._board = board;
            v._frame = frame;
            Lesson127.Panel(v.transform, v._frame, Lesson127.MiniOrder);
            var group = new GameObject("scene").transform;
            group.SetParent(v.transform, false);
            var sg = group.gameObject.AddComponent<UnityEngine.Rendering.SortingGroup>();
            sg.sortingOrder = Lesson127.MiniOrder + 3;
            float cell = Mathf.Min(72, frame.height - 60);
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
            v._blast = Blast133.Create(v.transform, v._piece, badgeRoot, middle, cell, Lesson127.MiniOrder + 6);
            // PM_131 tur 5 (blind viewer on 11: "Bölüm biter!" unreadable under the orange bang): cream on a dark red rim
            v._caption = TextView.Create(v.transform, "scene line", Lang.T("Level over!", "Bölüm biter!"), 18, Palette.Cream, order: Lesson127.MiniOrder + 9)
                .Heading(TextView.RimRed);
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
            int fuse = t < .6f ? 2 : t < BangAt ? 1 : 0;
            if (fuse != _shown)
            {
                if (fuse == 2) { _badge.Revive(2); }
                else { _badge.Fuse = fuse; _badge.Tick(); }
                _shown = fuse;
            }
            // the blast (flashes, shards, smoke) up to the frame where the shards fly and the smoke rises; it holds
            // there under "Level over!" and the next loop starts with the piece and its bomb back
            _blast.Show(t < BangAt ? -1 : Mathf.Min(t - BangAt, BangFor));
            if (t < BangAt) _badge.Root.gameObject.SetActive(true);
            _caption.Alpha = t < CaptionAt ? 0 : t < CaptionAt + .08f ? (t - CaptionAt) / .08f : 1;
        }
    }

    /* PM_130 §2.1: the practice's task, once, with no dark: a cream box that does not stop the game and goes at the
       first touch or move; and "Try again!" over the board before a practice is rewound. */
    public static class LessonNote130
    {
        /* PM_131 §2: the task's box goes where a lesson's box goes (band 1, the board's dark part, band 3), clear of
           the practice piece, its way out and the badges. */
        public static int LastWhere139;   // the last practice box: 1, 2, 3 or 0 as Layout131.PlaceBox; -1 its one line (PM_139)
        public static LessonBox127 Task(Transform parent, Vector2 screen, string text, Rect target, Bands131 bands, List<Rect> keep, string line = null)
        {
            var size = LessonBox127.Measure(screen, text, out _);
            var c = Layout131.PlaceBox(bands, size, keep, target.center, out int where);
            // PM_139 §5 (6) (390 x 664, 25's practice line on the board's last row and its frame): on a short screen a box
            // that would lie on the board is one line over it (else under it), sliding off the slot's way
            bool asLine = false;
            if (!string.IsNullOrEmpty(line) && (where == 2 || where == 0) && TutorialSpotlight.ShortScreen139(screen))
            {
                var sizeL = LessonBox127.Measure(screen, line, out _, out bool fitsL, false, 0, true, true);
                var cL = Layout131.PlaceBox(Layout131.HudSnug137(bands), sizeL, keep, target.center, out int whereL, true, false, false, true);
                if (fitsL && (whereL == 1 || whereL == 3)) { c = cL; text = line; asLine = true; }
            }
            LastWhere139 = asLine ? -1 : where;
            var box = asLine ? LessonBox127.Make(parent, screen, text, c, false, false, null, false, 0, true, false, true) : LessonBox127.Make(parent, screen, text, c, false);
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
