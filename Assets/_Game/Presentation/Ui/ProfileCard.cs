using UnityEngine;

namespace ReverseSolver.Presentation
{
    public sealed class ProfileCard
    {
        public readonly Transform Root;
        readonly Rect _close, _name, _avatar;
        /* PM_126 §4: two trial layouts of the numbers as pictures (&profil=a | b); the default stays the six tiles. */
        public static char Variant;
        public sealed class Stats
        {
            public int Level, Levels, Jiggles, Seconds, FirstPct = -1, Achieved, Achievements = 9, AvgLeft = -1;
        }
        readonly Stats _stats;

        public ProfileCard(Transform parent, Vector2 screen, string name, string[] values, int order, Stats stats = null)
        {
            _stats = stats;
            Root = new GameObject("player-profile").transform; Root.SetParent(parent, false);
            var c = screen / 2;
            ShapeView.Create(Root, "veil", screen, 0, order).Fill(Draw.Rgba(0, 0, 0, .65f)).transform.localPosition = Draw.W(c);
            float w = Mathf.Min(330, screen.x - 30), h = Mathf.Min(560, screen.y - 60), top = c.y - h / 2;
            if (MenuSettings.T48 && Art.Get("T48/profile/stat-tile") != null)
            {
                (_close, _name, _avatar) = BuildT48(c, w, h, top, name, values, order);
                return;
            }
            MenuUi.Sprite(Root, "modal-panel", c, new Vector2(w, h), order + 1, true);
            MenuUi.Sprite(Root, "title-plaque", new Vector2(c.x, top + 32), new Vector2(w - 40, 55), order + 2, true);
            MenuUi.Banner(Root, Texts.ProfileTitle, new Vector2(c.x, top + 32), 28, order + 3);
            _close = MenuUi.Button(Root, "button-close", null, new Vector2(c.x + w / 2 - 21, top + 22), Vector2.one * 36, order + 5);
            _close = new Rect(_close.center - Vector2.one * 22, Vector2.one * 44);
            float avSize = Mathf.Min(94, h * .17f), avY = top + 66 + avSize / 2;
            JigglesScreen.Avatar(Root, Art.AvatarIndex, new Vector2(c.x, avY), avSize, order + 2, true);
            float ny = avY + avSize / 2 + 28;
            _name = MenuUi.Button(Root, "name-band", null, new Vector2(c.x, ny), new Vector2(w - 42, 45), order + 2);
            var playerName = MenuUi.Label(Root, name, new Vector2(c.x - 14, ny), 23, order + 3, true, w - 100);
            playerName.GetComponent<TMPro.TextMeshPro>().richText = false;
            MenuUi.Sprite(Root, "icon-pencil", new Vector2(c.x + w / 2 - 43, ny), Vector2.one * 26, order + 4);
            float gridTop = ny + 34, gridBottom = top + h - 91, pitch = (gridBottom - gridTop) / 3, tileW = (w - 48) / 2;
            for (int i = 0; i < 6; i++)
            {
                float x = c.x + (i % 2 == 0 ? -1 : 1) * (tileW / 2 + 4), y = gridTop + (i / 2 + .5f) * pitch;
                MenuUi.Sprite(Root, "stat-tile", new Vector2(x, y), new Vector2(tileW, pitch - 6), order + 2, true);
                MenuUi.Label(Root, values[i], new Vector2(x, y - 12), 23, order + 3, true, tileW - 12);
                MenuUi.Label(Root, Texts.ProfileStat(i), new Vector2(x, y + 16), 13, order + 3, true, tileW - 10);
            }
            _avatar = MenuUi.Button(Root, "button-secondary", Texts.ChangeAvatar, new Vector2(c.x, top + h - 49), new Vector2(w - 62, 57), order + 3);
        }
        /* PM_67: TASK48 profile (cream panel, blue frame, 3D title, cream-over-light-blue tiles, green button, red X). */
        (Rect close, Rect name, Rect avatar) BuildT48(Vector2 c, float w, float h, float top, string name, string[] values, int order)
        {
            const string P = "T48/profile/";
            SpriteRenderer Put(string key, Vector2 at, Vector2 size, int o, bool sliced = false)
            {
                var r = Art.Place(Root, key, size, o, sliced);
                if (r != null) r.transform.localPosition = Draw.W(at);
                return r;
            }
            Put("devam_v2/panel", c, new Vector2(w, h), order + 1, true);
            var title = TextView.Create(Root, "title", Texts.ProfileTitle, 32, Palette.Cream, false, order: order + 3).Title3D().FitWidth(w - 90, 20);
            title.transform.localPosition = Draw.W(c.x, top + 40);
            var x = new Vector2(c.x + w / 2 - 6, top + 6);
            Put(P + "close-button", x, new Vector2(41, 43), order + 5);
            Put(P + "icon-close", x, Vector2.one * 19, order + 6);
            float avSize = Mathf.Min(90, h * .16f), avY = top + 74 + avSize / 2;
            // PM_126 §1: no second, smaller disc under the avatar (JigglesScreen.Avatar fills the ring's opening)
            JigglesScreen.Avatar(Root, Art.AvatarIndex, new Vector2(c.x, avY), avSize, order + 3, true);
            float ny = avY + avSize / 2 + 26;
            Put(P + "name-field", new Vector2(c.x, ny), new Vector2(w - 54, 40), order + 2, true);
            var playerName = MenuUi.Label(Root, name, new Vector2(c.x - 12, ny), 21, order + 3, true, w - 110);
            playerName.GetComponent<TMPro.TextMeshPro>().richText = false;
            var edit = new Vector2(c.x + w / 2 - 50, ny);
            Put(P + "edit-button", edit, Vector2.one * 30, order + 3);
            Put(P + "icon-edit", edit, Vector2.one * 18, order + 4);
            float gridTop = ny + 30, gridBottom = top + h - 86, pitch = (gridBottom - gridTop) / 3, tileW = (w - 52) / 2;
            if (_stats != null && (Variant == 'a' || Variant == 'b'))
            {
                var area = new Rect(c.x - (w - 52) / 2, gridTop, w - 52, gridBottom - gridTop);
                if (Variant == 'a') StatsA(area, order + 2); else StatsB(area, order + 2);
            }
            else
            for (int i = 0; i < 6; i++)
            {
                float tx = c.x + (i % 2 == 0 ? -1 : 1) * (tileW / 2 + 4), ty = gridTop + (i / 2 + .5f) * pitch;
                Put(P + "stat-tile", new Vector2(tx, ty), new Vector2(tileW, pitch - 7), order + 2, true);
                MenuUi.Label(Root, values[i], new Vector2(tx, ty - 11), 22, order + 3, true, tileW - 12);
                MenuUi.Label(Root, Texts.ProfileStat(i), new Vector2(tx, ty + 15), 12, order + 3, true, tileW - 10);
            }
            var buttonC = new Vector2(c.x, top + h - 46);
            Put(P + "avatar-button", buttonC, new Vector2(w - 70, 51), order + 3, true);
            var label = TextView.Create(Root, "avatar label", Texts.ChangeAvatar, 19, Palette.Cream, false, order: order + 4).Heading(TextView.RimGreen).FitWidth(w - 110, 13);
            label.transform.localPosition = Draw.W(buttonC);
            return (new Rect(x - Vector2.one * 24, Vector2.one * 48), new Rect(c.x - (w - 54) / 2, ny - 22, w - 54, 44),
                    new Rect(buttonC - new Vector2(w - 70, 51) / 2, new Vector2(w - 70, 51)));
        }

        // ---- PM_126 §4: the numbers told by pictures ----

        static readonly Vector4 Groove = Draw.Hex("#D9CBA8"), Gold = Draw.Hex("#F2B630"), GoldDark = Draw.Hex("#B9811C"),
            Navy = Draw.Hex("#1B3769"), Dim = Draw.Hex("#C9BFA8"), Grey = Draw.Hex("#5B6B86");

        ShapeView Shape(string name, Vector2 c, Vector2 size, float radius, Vector4 fill, int order, Vector4? stroke = null, float strokeW = 0)
        {
            var sv = ShapeView.Create(Root, name, size, stroke.HasValue ? 3 : 2, order).Radius(radius).Fill(fill);
            if (stroke.HasValue) sv.Stroke(stroke.Value, strokeW);
            sv.transform.localPosition = Draw.W(c);
            return sv;
        }

        TextView Text(string text, Vector2 c, float size, int order, Vector4 color, float width, bool heading = true)
        {
            var t = TextView.Create(Root, "stat", text, size, color, false, order: order);
            if (heading) t.Font(TextView.HeadingFont);
            t.Color = color;
            t.FitWidth(width, 9);
            t.transform.localPosition = Draw.W(c);
            return t;
        }

        /* A bar: the cream groove, the gold fill (share 0..1). */
        void Bar(Vector2 c, float w, float h, float share, int order)
        {
            Shape("groove", c, new Vector2(w, h), h / 2, Groove, order, Draw.Hex("#BCA77A"), 1.5f);
            float f = Mathf.Clamp01(share) * (w - 4);
            if (f <= 0) return;
            f = Mathf.Max(f, h - 4);
            Shape("fill", new Vector2(c.x - (w - 4) / 2 + f / 2, c.y), new Vector2(f, h - 4), (h - 4) / 2, Gold, order + 1);
        }

        /* A ring of 24 beads, gold up to the share, the number in the middle. */
        void Ring(Vector2 c, float d, float share, string label, int order)
        {
            const int n = 24;
            int lit = Mathf.RoundToInt(Mathf.Clamp01(share) * n);
            float bead = d * .16f;
            for (int i = 0; i < n; i++)
            {
                float a = Mathf.PI / 2 - i * Mathf.PI * 2 / n;
                var p = c + new Vector2(Mathf.Cos(a), -Mathf.Sin(a)) * (d / 2 - bead / 2);
                Shape("bead", p, Vector2.one * bead, bead / 2, i < lit ? Gold : Dim, order);
            }
            Text(label, c, d * .26f, order + 1, Navy, d * .62f);
        }

        /* The achievement badges: n small medals, the earned ones gold with a star. */
        void Badges(Vector2 c, float w, int earned, int n, int order, int perRow = 9)
        {
            int rows = (n + perRow - 1) / perRow;
            float step = Mathf.Min(30, w / perRow), d = step * .8f;
            for (int i = 0; i < n; i++)
            {
                int row = i / perRow, col = i % perRow, inRow = Mathf.Min(perRow, n - row * perRow);
                var p = c + new Vector2((col - (inRow - 1) / 2f) * step, (row - (rows - 1) / 2f) * step);
                bool on = i < earned;
                Shape("badge", p, Vector2.one * d, d / 2, on ? Gold : Dim, order, on ? GoldDark : Draw.Hex("#AFA48C"), 2);
                if (on) Shape("badge-shine", p, Vector2.one * d * .42f, d * .21f, Draw.Hex("#FFF4CC"), order + 1);   // the font has no star
            }
        }

        void JiggleIcon(Vector2 c, float size, int order)
        {
            var r = Art.Place(Root, "jiggle-counter", Vector2.one * size, order) ?? Art.Avatar(Root, Art.AvatarIndex, Vector2.one * size, order);
            if (r != null) r.transform.localPosition = Draw.W(c);
        }

        void ClockIcon(Vector2 c, float size, int order)
        {
            var t = new GameObject("clock").transform;
            t.SetParent(Root, false);
            t.localPosition = Draw.W(c);
            Icons.Draw("clock", t, size, order);
        }

        static string FirstLabel(int pct) => pct < 0 ? "–" : pct + "%";

        /* A: the level as a long bar; three pictures under it (the first-try ring, the Jiggles saved, the time); the
           achievements as a row of nine medals. */
        void StatsA(Rect a, int order)
        {
            var s = _stats;
            float y = a.yMin + 16;
            Text(string.Format(Lang.T("Level {0} of {1}", "Bölüm {0} / {1}"), s.Level, s.Levels), new Vector2(a.center.x, y), 19, order, Navy, a.width);
            Bar(new Vector2(a.center.x, y + 24), a.width, 18, s.Levels > 0 ? (s.Level - 1f) / s.Levels : 0, order);
            float col = a.width / 3, cy = y + 82;
            for (int i = 0; i < 3; i++)
            {
                var p = new Vector2(a.xMin + col * (i + .5f), cy);
                if (i == 0) Ring(p, 56, s.FirstPct < 0 ? 0 : s.FirstPct / 100f, FirstLabel(s.FirstPct), order);
                else if (i == 1) JiggleIcon(p + new Vector2(0, -6), 42, order);
                else ClockIcon(p + new Vector2(0, -6), 30, order);
                if (i > 0) Text(i == 1 ? Texts.Count(s.Jiggles) : Texts.PlayTime(s.Seconds), p + new Vector2(0, 26), 18, order, Navy, col - 6);
                Text(i == 0 ? Lang.T("First try", "İlk denemede") : i == 1 ? Lang.T("Saved", "Kurtarılan") : Lang.T("Played", "Oynanan"),
                    p + new Vector2(0, 46), 12, order, Grey, col - 6, false);
            }
            float by = a.yMax - 22;
            Text(string.Format(Lang.T("Achievements {0}/{1}", "Başarılar {0}/{1}"), s.Achieved, s.Achievements), new Vector2(a.center.x, by - 26), 14, order, Navy, a.width);
            Badges(new Vector2(a.center.x, by), a.width, s.Achieved, s.Achievements, order);
        }

        /* B: four cream tiles, each a picture with its number: the level with its bar, the first-try ring, the
           Jiggles saved, the achievements as a 3 x 3 of medals; the time in one quiet line under them. */
        void StatsB(Rect a, int order)
        {
            var s = _stats;
            float tw = (a.width - 8) / 2, th = (a.height - 30 - 8) / 2;
            for (int i = 0; i < 4; i++)
            {
                var tc = new Vector2(a.xMin + tw / 2 + (i % 2) * (tw + 8), a.yMin + th / 2 + (i / 2) * (th + 8));
                var tile = Art.Place(Root, "T48/profile/stat-tile", new Vector2(tw, th), order, true);
                if (tile != null) tile.transform.localPosition = Draw.W(tc);
                else Shape("tile", tc, new Vector2(tw, th), 12, Draw.Hex("#FFF6E0"), order, Draw.Hex("#BCA77A"), 1.5f);
                var pic = tc + new Vector2(0, -th * .12f);
                var cap = tc + new Vector2(0, th / 2 - 14);
                switch (i)
                {
                    case 0:
                        Text($"{s.Level}/{s.Levels}", pic + new Vector2(0, -8), 22, order + 1, Navy, tw - 16);
                        Bar(pic + new Vector2(0, 17), tw - 30, 12, s.Levels > 0 ? (s.Level - 1f) / s.Levels : 0, order + 1);
                        Text(Lang.T("Level", "Bölüm"), cap, 12, order + 1, Grey, tw - 10, false);
                        break;
                    case 1:
                        Ring(pic + new Vector2(0, 2), Mathf.Min(56, th - 34), s.FirstPct < 0 ? 0 : s.FirstPct / 100f, FirstLabel(s.FirstPct), order + 1);
                        Text(Lang.T("First try", "İlk denemede"), cap, 12, order + 1, Grey, tw - 10, false);
                        break;
                    case 2:
                        JiggleIcon(pic + new Vector2(-tw * .2f, 2), 40, order + 1);
                        Text(Texts.Count(s.Jiggles), pic + new Vector2(tw * .14f, 2), 24, order + 1, Navy, tw * .5f);
                        Text(Lang.T("Jiggles saved", "Kurtarılan"), cap, 12, order + 1, Grey, tw - 10, false);
                        break;
                    default:
                        Badges(pic + new Vector2(0, 2), tw - 30, s.Achieved, s.Achievements, order + 1, 3);
                        Text(string.Format(Lang.T("Achievements {0}/{1}", "Başarılar {0}/{1}"), s.Achieved, s.Achievements), cap, 12, order + 1, Grey, tw - 10, false);
                        break;
                }
            }
            string line = Lang.T("Played ", "Oynanan ") + Texts.PlayTime(s.Seconds) +
                (s.AvgLeft >= 0 ? " · " + string.Format(Lang.T("{0} left on average", "ortalama {0} artan"), Texts.Seconds(s.AvgLeft)) : "");
            Text(line, new Vector2(a.center.x, a.yMax - 12), 13, order, Grey, a.width, false);
        }

        public string Hit(Vector2 pt) => _close.Contains(pt) ? "close" : _name.Contains(pt) ? "name" : _avatar.Contains(pt) ? "avatar" : null;
        public void Destroy() { if (Root != null) Object.Destroy(Root.gameObject); }
    }
}
