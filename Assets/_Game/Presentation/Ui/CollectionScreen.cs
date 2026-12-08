using System;
using System.Collections.Generic;
using ReverseSolver.Core;
using UnityEngine;

namespace ReverseSolver.Presentation
{
    public sealed class CollectionScreen
    {
        public readonly MenuScroll Scroll;
        readonly List<(Rect rect, int index)> _cells = new List<(Rect, int)>();
        // PM_136 §1.3: built ahead (sliced), the cards come a few per frame (BuildSome) instead of all in one frame
        readonly Vector2 _screen; readonly IReadOnlyList<LevelData> _levels; readonly Progress _progress; readonly LevelImages _images;
        readonly int _order; int _next; readonly float _start, _pitch, _gap, _offset;
        // PM_137 §2: each built card's state, so the kept menu redraws only the cards a won level changed
        readonly Dictionary<int, (Transform cell, bool current, bool unlocked)> _state137 = new Dictionary<int, (Transform, bool, bool)>();
        readonly TextView _counter137;
        int _built;
        public bool Complete => _built >= _levels.Count;

        public CollectionScreen(Transform root, Vector2 screen, float top, float bottom, IReadOnlyList<LevelData> levels, Progress progress, LevelImages images, int order, float offset, bool sliced = false)
        {
            MenuUi.Scene(root, "collection", screen, order - 10);
            MenuUi.Title(root, screen, top, Texts.Tab(1), order + 30);
            int won = 0;
            for (int i = 0; i < levels.Count; i++) if (progress.Won(i)) won++;
            MenuUi.Sprite(root, "counter-pill", new Vector2(screen.x / 2, top + 88), new Vector2(96, 36), order + 30, true);
            _counter137 = MenuUi.Banner(root, $"{won} / {levels.Count}", new Vector2(screen.x / 2, top + 88), 19, order + 31);
            float start = top + 120, pitch = 142;
            Scroll = new MenuScroll(root, start, bottom, Mathf.CeilToInt(levels.Count / 3f) * pitch);
            MenuUi.Viewport(root, "collection", screen, start, bottom, order + 20);
            float gap = Mathf.Min(112, (screen.x - 24) / 3);
            int next = progress.Next();
            _screen = screen; _levels = levels; _progress = progress; _images = images; _order = order; _next = next;
            _start = start; _pitch = pitch; _gap = gap; _offset = offset;
            if (!sliced) BuildSome(double.MaxValue);
        }

        /* The next cards until `budgetMs` has gone (at least one); true when all are built. */
        public bool BuildSome(double budgetMs)
        {
            if (Complete) return true;
            var clock = System.Diagnostics.Stopwatch.StartNew();
            do BuildCell(_built++); while (!Complete && clock.Elapsed.TotalMilliseconds < budgetMs);
            Scroll.Set(_offset);   // the new cards shown or hidden by the scroll (and their paintings when shown)
            return Complete;
        }

        void BuildCell(int i)
        {
            var screen = _screen; var levels = _levels; var progress = _progress; var images = _images;
            int order = _order, next = _next; float start = _start, pitch = _pitch, gap = _gap;
            {
                float x = screen.x / 2 + (i % 3 - 1) * gap, y = start + 61 + i / 3 * pitch;
                int index = i;
                bool current = !progress.Won(i) && i == next;
                bool unlocked = progress.UnlockAll || progress.Won(i) || current;
                // PM_126 §2 (Zeyd: a locked card looked "not loaded yet": flat blue behind, a gap to the gold frame):
                // the picture fills the frame's opening (no gap); a locked card is a dark cover (its painting as a
                // navy silhouette, the texture) with a big gold lock on a navy medallion: plainly shut. The red
                // corner flag of the hard levels is gone (PM: its meaning was not clear and it told the future).
                bool t48 = MenuUi.T48;
                var picSize = t48 ? new Vector2(78, 105) : new Vector2(69, 92);
                var cover = new Color(.17f, .2f, .3f);
                var cell = Scroll.Cell(x, y, 67, unlocked
                    ? t => MenuUi.Painting(t, images, index, new Vector2(0, -5), picSize, order + 1, thumb: true)
                    : t48 ? t => MenuUi.Painting(t, images, index, new Vector2(0, -5), picSize, order + 1, thumb: true, tint: cover)
                    : (Action<Transform>)null);
                if (t48)
                    ShapeView.Create(cell, "card-ground", new Vector2(79, 106), 2, order).Radius(5).Fill(Draw.Hex("#0B1A33")).transform.localPosition = Draw.W(0, -5);
                else MenuUi.Sprite(cell, "portrait-placeholder", new Vector2(0, -5), new Vector2(81, 108), order);
                if (!unlocked && t48)
                {
                    ShapeView.Create(cell, "lock-medallion", Vector2.one * 50, 3, order + 2).Radius(25)
                        .Fill(Draw.Rgba(14 / 255f, 34 / 255f, 68 / 255f, .92f)).Stroke(Draw.Hex("#E3B54E"), 2.5f).transform.localPosition = Draw.W(0, -7);
                    var lockArt = Art.Place(cell, "yeni/pm89/jiggles/lock_small", Vector2.one * 30, order + 3);
                    if (lockArt != null) lockArt.transform.localPosition = Draw.W(0, -8);
                    else MenuUi.Sprite(cell, "icon-lock", new Vector2(0, -7), Vector2.one * 30, order + 3);
                }
                else if (!unlocked) MenuUi.Sprite(cell, "icon-lock", new Vector2(0, -5), Vector2.one * 28, order + 2);
                if (current)
                    ShapeView.Create(cell, "next-highlight", new Vector2(85, 112), 3, order + 2).Radius(8)
                        .Fill(Vector4.zero).Stroke(Draw.Hex("#ffe47e"), 2).transform.localPosition = Draw.W(0, -5);
                // PM_107 §D2: the frame in gold, not the old turquoise
                SpriteRenderer frame = null;
                if (MenuUi.T48)
                    ShapeView.Create(cell, "frame", new Vector2(79, 106), 3, order + 3).Radius(5).Fill(Vector4.zero)
                        .Stroke(current ? Draw.Hex("#FFE47E") : Draw.Hex("#E3B54E"), 3.5f).transform.localPosition = Draw.W(0, -5);
                else frame = MenuUi.Sprite(cell, "portrait-frame", new Vector2(0, -5), new Vector2(81, 108), order + 3);
                if (current && frame != null) frame.color = new Color(1, 1, .6f);
                if (current)
                {
                    float ribbonWidth = Mathf.Min(78, gap - 4);
                    var ribbonAt = new Vector2(0, -49);
                    ShapeView.Create(cell, "next-ribbon", new Vector2(ribbonWidth, 20), 2, order + 6).Radius(4)
                        .Fill(MenuUi.T48 ? Draw.Hex("#0E2244") : Draw.Hex("#0B3A44")).Stroke(Draw.Hex("#ffe47e"), 1).transform.localPosition = Draw.W(ribbonAt);
                    MenuUi.Banner(cell, Texts.CollectionNext, ribbonAt, 12, order + 7, ribbonWidth - 8);
                }
                // PM_107 §D2: "Bölüm N" was thin cream on the bright gallery: a navy plate under it, the bold 3D letters
                if (MenuUi.T48)
                {
                    ShapeView.Create(cell, "level-plate", new Vector2(Mathf.Min(80, gap - 10), 24), 2, order + 4).Radius(10)
                        .Fill(Draw.Rgba(14 / 255f, 34 / 255f, 68 / 255f, .88f)).Stroke(Draw.Hex("#E3B54E"), 1.2f).transform.localPosition = Draw.W(0, 60);
                    var name = TextView.Create(cell, "level", string.Format(Texts.CollectionLevel, i + 1), 15, Palette.Cream, false, order: order + 5);
                    name.Heading(Draw.Hex("#0E2244")).FitWidth(Mathf.Min(74, gap - 16), 9);
                    name.transform.localPosition = Draw.W(0, 60);
                }
                else MenuUi.Label(cell, string.Format(Texts.CollectionLevel, i + 1), new Vector2(0, 59), 14, order + 5, width: gap - 4);
                if (unlocked) _cells.Add((new Rect(x - 41, y - 59, 82, 126), i));
                _state137[i] = (cell, current, unlocked);
            }
        }

        /* PM_137 §2: the menu kept while a level was played: the counter, the cards whose state changed (a level won:
           its card opens, the next one gets the ribbon) built again, the pictures that were let go shown again when in
           view. Returns how many cards were built again. */
        public int Refresh137()
        {
            int won = 0;
            for (int i = 0; i < _levels.Count; i++) if (_progress.Won(i)) won++;
            if (_counter137 != null) _counter137.Text = $"{won} / {_levels.Count}";
            _next = _progress.Next();
            int changed = 0;
            for (int i = 0; i < _built; i++)
            {
                bool current = !_progress.Won(i) && i == _next;
                bool unlocked = _progress.UnlockAll || _progress.Won(i) || current;
                if (!_state137.TryGetValue(i, out var st) || st.cell != null && st.current == current && st.unlocked == unlocked) continue;
                Scroll.Drop137(st.cell);
                int index = i;
                _cells.RemoveAll(c => c.index == index);
                BuildCell(i);
                changed++;
            }
            ReshowSome137(double.MaxValue);   // what the level's quiet frames did not reach
            Scroll.Set(Scroll.Resting);
            return changed;
        }

        /* The pictures the level let go, looked for a slice at a time (from where the last slice stopped; 0 again each
           time the menu is put aside). True when all cards were looked at. */
        public int ReshowFrom137;
        public bool ReshowSome137(double budgetMs)
        {
            if (ReshowFrom137 < 0) return true;
            ReshowFrom137 = Scroll.Reshow137(LostPicture137, ReshowFrom137, budgetMs);
            return ReshowFrom137 < 0;
        }

        /* A card's picture whose texture was let go: taken off (it comes again when the card is in view). */
        static bool LostPicture137(Transform cell)
        {
            bool lost = false;
            foreach (var p in cell.GetComponentsInChildren<MenuPainting>(true))
            {
                var r = p.GetComponent<SpriteRenderer>();
                if (r != null && r.sprite != null && r.sprite.texture != null) continue;
                UnityEngine.Object.Destroy(p.gameObject);
                lost = true;
            }
            return lost;
        }
        public int Hit(Vector2 pt)
        {
            if (!Scroll.Contains(pt)) return -1;
            foreach (var c in _cells)
                if (c.rect.Contains(pt + new Vector2(0, Scroll.Offset))) return c.index;
            return -1;
        }
    }

    public sealed class PaintingDetail
    {
        [Serializable] sealed class Names { public Name[] paintings; }
        [Serializable] sealed class Name { public int level; public string tr, en; }
        public readonly Transform Root;
        public readonly int Index;
        Rect _close, _replay;
        public PaintingDetail(Transform parent, Vector2 screen, int index, LevelImages images, int order, Func<int, int?> bestSeconds = null)
        {
            Index = index; Root = new GameObject("painting-detail").transform; Root.SetParent(parent, false);
            var c = screen / 2;
            ShapeView.Create(Root, "veil", screen, 0, order).Fill(Draw.Rgba(0, 0, 0, .65f)).transform.localPosition = Draw.W(c);
            float h = Mathf.Min(560, screen.y - 70), w = Mathf.Min(330, screen.x - 30);
            if (MenuUi.T48) { BuildT48(screen, c, w, h, index, images, order, bestSeconds); return; }
            MenuUi.Sprite(Root, "modal-panel", c, new Vector2(w, h), order + 1, true);
            float top = c.y - h / 2;
            MenuUi.Sprite(Root, "title-plaque", new Vector2(c.x, top + 42), new Vector2(w - 68, 55), order + 3, true);
            MenuUi.Banner(Root, Texts.CollectionDetail, new Vector2(c.x, top + 42), 25, order + 4, w - 92);
            _close = MenuUi.Button(Root, "button-close", null, new Vector2(c.x + w / 2 - 23, top + 24), Vector2.one * 36, order + 10);
            _close = new Rect(_close.center - Vector2.one * 22, Vector2.one * 44);
            float ph = Mathf.Min(260, h - 280), py = top + 88 + ph / 2;
            MenuUi.Sprite(Root, "portrait-placeholder", new Vector2(c.x, py), new Vector2(ph * .75f, ph), order + 2);
            MenuUi.Painting(Root, images, index, new Vector2(c.x, py), new Vector2(ph * .7f, ph * .9333f), order + 3);
            MenuUi.Sprite(Root, "portrait-frame-large", new Vector2(c.x, py), new Vector2(ph * .75f, ph), order + 4);
            string title = string.Format(Texts.CollectionLevel, index + 1);
            var asset = Resources.Load<TextAsset>("painting_names");
            if (asset != null)
                foreach (var name in JsonUtility.FromJson<Names>(asset.text).paintings)
                    if (name.level == index + 1) { title = Lang.Tr ? name.tr : name.en; break; }
            MenuUi.Sprite(Root, "name-band", new Vector2(c.x, py + ph / 2 + 43), new Vector2(w - 42, 72), order + 4, true);
            MenuUi.Label(Root, title, new Vector2(c.x, py + ph / 2 + 28), 21, order + 5, true, w - 54);
            int? seconds = bestSeconds?.Invoke(index);
            string earned = string.Format(Texts.CollectionEarned, index + 1);
            if (seconds.HasValue) earned += $" · {seconds.Value / 60}:{seconds.Value % 60:00}";
            MenuUi.Label(Root, earned, new Vector2(c.x, py + ph / 2 + 61), 14, order + 5, true, w - 30);
            _replay = MenuUi.Button(Root, "button-secondary", Texts.CollectionReplay, new Vector2(c.x, top + h - 57), new Vector2(w - 60, 59), order + 6);
        }
        /* PM_107 §D2 (Zeyd: "the old blue is left in the collection's detail"): the detail in the new palette, as Ayarlar:
           the cream panel, the 3D title, the red close, the painting in a gold frame on a navy mat, its name in navy, the
           green "play again" button. No turquoise. */
        void BuildT48(Vector2 screen, Vector2 c, float w, float h, int index, LevelImages images, int order, Func<int, int?> bestSeconds)
        {
            float top = c.y - h / 2;
            Place(Root, "devam_v2/panel", c, new Vector2(w, h), order + 1, true);
            var title = TextView.Create(Root, "title", Texts.CollectionDetail, 32, Palette.Cream, false, order: order + 3).Title3D().FitWidth(w - 90, 20);
            title.transform.localPosition = Draw.W(c.x, top + 42);
            var close = new Vector2(c.x + w / 2 - 6, top + 6);
            Place(Root, "T48/settings/close-button", close, new Vector2(41, 43), order + 5);
            Place(Root, "T48/settings/icon-close", close, Vector2.one * 19, order + 6);
            _close = new Rect(close - Vector2.one * 24, Vector2.one * 48);
            float ph = Mathf.Min(270, h - 270), pw = ph * .75f, py = top + 84 + ph / 2;
            // the mat, the painting, the gold frame (two strokes: a dark line inside the gold reads as a moulding)
            ShapeView.Create(Root, "mat", new Vector2(pw + 10, ph + 10), 2, order + 2).Radius(6).Fill(Draw.Hex("#0E2244")).transform.localPosition = Draw.W(c.x, py);
            MenuUi.Painting(Root, images, index, new Vector2(c.x, py), new Vector2(pw - 8, ph - 8), order + 3);
            ShapeView.Create(Root, "frame", new Vector2(pw + 12, ph + 12), 3, order + 4).Radius(7).Fill(Vector4.zero).Stroke(Draw.Hex("#E3B54E"), 5).transform.localPosition = Draw.W(c.x, py);
            ShapeView.Create(Root, "frame-line", new Vector2(pw - 2, ph - 2), 3, order + 4).Radius(4).Fill(Vector4.zero).Stroke(Draw.Hex("#8A6420"), 1.2f).transform.localPosition = Draw.W(c.x, py);
            string name = string.Format(Texts.CollectionLevel, index + 1);
            var asset = Resources.Load<TextAsset>("painting_names");
            if (asset != null)
                foreach (var n in JsonUtility.FromJson<Names>(asset.text).paintings)
                    if (n.level == index + 1) { name = Lang.Tr ? n.tr : n.en; break; }
            float ny = py + ph / 2 + 34;
            Place(Root, "T48/settings/row", new Vector2(c.x, ny + 12), new Vector2(w - 40, 70), order + 2, true);
            MenuUi.Label(Root, name, new Vector2(c.x, ny), 21, order + 5, true, w - 64, true);
            int? seconds = bestSeconds?.Invoke(index);
            string earned = string.Format(Texts.CollectionEarned, index + 1);
            if (seconds.HasValue) earned += $" · {seconds.Value / 60}:{seconds.Value % 60:00}";
            MenuUi.Label(Root, earned, new Vector2(c.x, ny + 27), 14, order + 5, true, w - 64, true);
            var by = new Vector2(c.x, top + h - 52);
            Place(Root, "T48/settings/primary", by, new Vector2(w * .74f, 60), order + 3, true);   // sliced: as wide as its word
            var label = TextView.Create(Root, "replay", Texts.CollectionReplay, 25, Palette.Cream, false, order: order + 4);
            label.Heading(TextView.RimGreen).FitWidth(w * .74f - 40, 14);
            label.transform.localPosition = Draw.W(by + new Vector2(0, -2));
            _replay = new Rect(by - new Vector2(w * .37f, 30), new Vector2(w * .74f, 60));
        }
        static SpriteRenderer Place(Transform root, string key, Vector2 c, Vector2 size, int order, bool sliced = false)
        {
            var r = Art.Place(root, key, size, order, sliced);
            if (r != null) r.transform.localPosition = Draw.W(c);
            return r;
        }

        public string Hit(Vector2 pt) => _close.Contains(pt) ? "close" : _replay.Contains(pt) ? "replay" : null;
        public void Destroy() { if (Root != null) UnityEngine.Object.Destroy(Root.gameObject); }
    }
}
