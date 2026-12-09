using System;
using ReverseSolver.Core;
using UnityEngine;

namespace ReverseSolver.Presentation
{
    // The same short result surface owns the chest; no intermediate celebration.
    public sealed class P21WinView
    {
        const int Order = 5600;
        readonly Transform _root;
        readonly SaveData _save;
        readonly int _rescued;
        int _winCoins;
        readonly Action _next, _refresh, _menu;
        Transform _content;
        Vector2 _screen;
        Rect[] _targets;
        float _scale, _top, _started, _tapAt = -10;
        int _chest, _taps, _language = -1, _shownReward = -1;
        Booster _booster;
        bool _chestMode, _done;
        SpriteRenderer _case, _light, _hand, _item, _glow, _trail, _arrival;
        TextView _rescuedLabel;
        TextView _hint, _amount, _coins;
        Rect _nextRect, _menuRect, _chestRect, _doubleRect;
        /* PM_81 R2: "Watch an ad, 2x gold" beside +50 when an ad is ready (GameRoot sets these before the view). */
        public static Func<bool> DoubleOffer;
        public static Action<Action<bool>> DoubleWatch;
        bool _double, _doubled, _doubleBusy;
        Transform _doubleButton;

        /* PM_83: the sl100 economy (GameRoot sets these before the view): the chest of this level (null: none), opened
           in this screen, the hard level bonus, the level's number (the chest bar); Sl83 keeps the old chest away. */
        public static ChestReward Chest83;
        public static int HardBonus83, Level83;
        public static bool Sl83;
        readonly ChestReward _c83;
        readonly int _hardBonus, _level83;
        readonly bool _sl83;

        /* PM_130 §3: Jigo's line (GameRoot.Jigo130 sets it before the view; null: no balloon) and whether it is an
           example (&jigotest: "(example)" under it). A small cream balloon under the title, Jigo's own (a small
           portrait with it on a chest level, where the chest stands in his place); 0.3 s after the title. */
        public static string SayText130;
        public static bool SayExample130;
        readonly string _sayText = TakeSay130();
        readonly bool _sayExample = SayExample130Taken;   // after _sayText (field order)
        static bool SayExample130Taken;
        static string TakeSay130()
        {
            string t = SayText130; SayExample130Taken = SayExample130;
            SayText130 = null; SayExample130 = false;
            return t;
        }
        Transform _bSay;
        Vector2 _bSayAt;
        readonly System.Collections.Generic.List<ShapeView> _bSayShapes = new System.Collections.Generic.List<ShapeView>();
        public string SayText127 => _sayText;
        public Rect SayRect127 { get; private set; }

        void LayoutSay127()
        {
            _bSay = null; _bSayShapes.Clear(); SayRect127 = Rect.zero;
            if (string.IsNullOrEmpty(_sayText)) return;
            _bSay = Group("jigo says");
            bool portrait = _c83 != null;
            float y = _c83 == null ? (_hardBonus > 0 ? 266 : 238) : (_hardBonus > 0 ? 262 : 240) + 46;
            var text = TextView.Create(_bSay, "jigo line", Lesson127.MarkBold(_sayText), 16 * _bScale, Lesson127.Navy, order: Order + 12);
            // PM_130: a line too long for one row goes on two (never cut short with "…"), its foot where one row's is
            if (text.Width > 300 * _bScale) { text.Text = Lesson127.MarkBold(TwoLines130(_sayText)); text.SizePt = 15 * _bScale; }
            text.FitWidth(300 * _bScale, 11 * _bScale);
            float w = text.Width + 30 * _bScale, h = Mathf.Max(38 * _bScale, text.Height + 16 * _bScale), face = portrait ? 44 * _bScale : 0, gap = portrait ? 8 * _bScale : 0;
            _bSayAt = AtB(195, y);
            float left = _bSayAt.x - (w + face + gap) / 2;
            var body = new Vector2(left + face + gap + w / 2, _bSayAt.y - (h - 38 * _bScale) / 2);
            // the tail: a little diamond under the box, its top half hidden by the box (towards Jigo below / the face at the left)
            var tail = ShapeView.Create(_bSay, "tail", Vector2.one * 14 * _bScale, 2, Order + 7).Radius(2 * _bScale)
                .Fill(Draw.Hex("#F6EBD3")).Stroke(Draw.Hex("#1F3F8F"), 2.5f * _bScale);
            tail.transform.localRotation = Quaternion.Euler(0, 0, 45);
            tail.transform.localPosition = Draw.W(portrait ? body + new Vector2(-w / 2, 0) : body + new Vector2(0, h / 2));
            var box = ShapeView.Create(_bSay, "balloon", new Vector2(w, h), 8, Order + 8).Radius(Mathf.Min(h / 2, 19 * _bScale))
                .Fill(Draw.Hex("#F6EBD3")).Stroke(Draw.Hex("#1F3F8F"), 2.5f * _bScale).Shadow(Draw.Rgba(0, 0, 0, .3f), 0, 3, 6);
            box.transform.localPosition = Draw.W(body);
            text.transform.localPosition = Draw.W(body + new Vector2(0, -1 * _bScale));
            _bSayShapes.Add(tail); _bSayShapes.Add(box);
            if (portrait)
            {
                var jigo = Art.Place(_bSay, "jigo/mutlu/01", Vector2.one * face, Order + 9);
                if (jigo != null) jigo.transform.localPosition = Draw.W(new Vector2(left + face / 2, _bSayAt.y));
            }
            SayRect127 = new Rect(left, body.y - h / 2, w + face + gap, h);
            if (_sayExample)
            {
                // PM_130: under the balloon's right end, clear of the tail and of Jigo's head
                var note = TextView.Create(_bSay, "example", Lang.T("(example)", "(örnek)"), 12 * _bScale, Draw.Hex("#F6EBD3"), order: Order + 12);
                note.transform.localPosition = Draw.W(new Vector2(body.x + w / 2 - note.Width / 2 - 14 * _bScale, body.y + h / 2 + 10 * _bScale));
            }
        }

        /* The space nearest the middle of the seen text (the ** marks are not seen) becomes a line break. */
        public static string TwoLines130(string raw)
        {
            int visible = 0;
            foreach (char ch in raw) if (ch != '*') visible++;
            int best = -1, seen = 0; float bestD = float.MaxValue;
            for (int i = 0; i < raw.Length; i++)
            {
                if (raw[i] == '*') continue;
                if (raw[i] == ' ') { float d = Mathf.Abs(seen - visible / 2f); if (d < bestD) { bestD = d; best = i; } }
                seen++;
            }
            return best < 0 ? raw : raw.Substring(0, best) + "\n" + raw.Substring(best + 1);
        }

        void TickSay127(float u)
        {
            if (_bSay == null) return;
            float a = u < 0 ? 0 : Mathf.Clamp01(u / .15f);
            foreach (var r in _bSay.GetComponentsInChildren<SpriteRenderer>(true)) { var c = r.color; c.a = a; r.color = c; }
            foreach (var t in _bSay.GetComponentsInChildren<TextView>(true)) t.Alpha = a;
            foreach (var sv in _bSayShapes) if (sv != null) sv.Alpha(a);
            float k = Tak(u);
            _bSay.localScale = Vector3.one * k;
            _bSay.localPosition = Draw.W(_bSayAt) * (1 - k);
        }

        public P21WinView(Transform parent, Vector2 screen, Rect[] targets, SaveData save, int rescued, int winCoins,
            bool chest, Action next, Action refresh, Action menu)
        {
            _root = new GameObject("P21 win and chest").transform; _root.SetParent(parent, false);
            _save = save; _rescued = rescued; _winCoins = winCoins; _next = next; _refresh = refresh; _menu = menu;
            _started = Time.unscaledTime;
            _sl83 = Sl83; _c83 = Sl83 && B ? Chest83 : null; _hardBonus = Sl83 ? HardBonus83 : 0; _level83 = Level83;
            if (_c83 != null && _c83.Kind == ChestKind.None) _c83 = null;
            Chest83 = null; HardBonus83 = 0; Sl83 = false;
            if (_sl83) chest = false;
            if (chest) BeginChest();
            Layout(screen, targets);
        }
        Vector2 At(float x, float y) => new Vector2(_screen.x * .5f + (x - 195) * _scale, _top + y * _scale);
        bool BChest => _chestMode && B;
        float CoinX => BChest ? 195 : 290;
        float CoinY => BChest ? 168 : 52;
        SpriteRenderer Layer(string name, int order) { var r = Draw.Child<SpriteRenderer>(_content, name); r.sortingOrder = order; return r; }
        void Paint(SpriteRenderer r, string key, Vector2 point, Vector2 size, float alpha = 1)
        {
            r.sprite = key == null ? null : Art.Get("win21/" + key);
            r.enabled = r.sprite != null && alpha > 0;
            if (!r.enabled) return;
            r.transform.localPosition = Draw.W(point);
            float k = Mathf.Min(size.x / r.sprite.bounds.size.x, size.y / r.sprite.bounds.size.y);
            r.transform.localScale = Vector3.one * k; r.color = new Color(1, 1, 1, alpha);
        }
        SpriteRenderer Image(string key, float x, float y, float w, float h, int layer = 1)
        {
            var r = Layer(key, Order + layer); Paint(r, key, At(x, y), new Vector2(w, h) * _scale); return r;
        }
        TextView Label(string text, float x, float y, float size, int layer = 10)
        {
            var t = TextView.Create(_content, "label", text, size * _scale, Palette.Cream, order: Order + layer);
            t.transform.localPosition = Draw.W(At(x, y)); return t;
        }
        public void Layout(Vector2 screen, Rect[] targets)
        {
            _screen = screen; _targets = targets; _scale = Mathf.Min(screen.x / 390, screen.y / 780);
            _top = (screen.y - 760 * _scale) * .5f;
            if (_content != null) UnityEngine.Object.Destroy(_content.gameObject);
            _content = new GameObject("surface").transform; _content.SetParent(_root, false);
            _bases.Clear(); _bSay = null; _bGlow = _bTitle = _bJigo = _bCoin = _bNewSlot = null; _bPlus = null; _bBar = _bButtons = null; _bSettled = false;
            ShapeView.Create(_content, "shade", screen, 0, Order).Fill(B ? Draw.Rgba(8, 14, 40, .72f) : Draw.Rgba(10, 18, 46, .88f)).transform.localPosition = Draw.W(screen * .5f);
            if (!_chestMode && B) { LayoutB(); _language = Lang.Revision; Tick(); return; }
            if (_chestMode && B)
            {
                // PM_73: the chest in the T50 B language: no card, the blue light, a 3D title, cream text on blue.
                Glow();
                Label(Texts.Chest21, 195, 105, 52, 4).Title3D();
                _hint = Label("", 195, 560, 22).Heading(Draw.Hex("#153E75"));
                _amount = Label("", 195, 458, 32, 16).Title3D();
            }
            else
            {
            Image("Victory/panel", 195, 380, 370, 740);
            Image("Titles/light", 195, 105, 340, 125, 2);
            // Live Baloo lettering: gold extrusion behind the blue rim and cream face.
            Label(_chestMode ? Texts.Chest21 : Texts.Win21, 195, 112, 48, 3).Heading(Draw.Hex("#D79A26"));
            Label(_chestMode ? Texts.Chest21 : Texts.Win21, 195, 105, 48, 4).Heading(Draw.Hex("#153E75"));
            _hint = Label("", 195, 575, 22);
            _amount = Label("", 195, 458, 30, 16).Heading(TextView.RimTeal);
            }
            _case = Layer("chest", Order + 5); _light = Layer("light", Order + 6); _hand = Layer("hand", Order + 7);
            _glow = Layer("reward glow", Order + 12); _item = Layer("reward", Order + 14);
            _trail = Layer("flight trail", Order + 13); _arrival = Layer("arrival", Order + 15);
            _nextRect = new Rect(At(75, 595), new Vector2(240, 70) * _scale);
            _menuRect = new Rect(At(120, 680), new Vector2(150, 44) * _scale);
            _chestRect = new Rect(At(40, 205), new Vector2(310, 340) * _scale);
            if (!_chestMode)
            {
                Image("Victory/portrait-glow", 195, 285, 260, 250, 2);
                Image("Jigo/mutlu/03", 195, 280, 235, 235, 3);
                Image("Victory/Progress/panel", 195, 455, 325, 110, 2);
                int progress = _save.ChestProgress21, pending = _save.PendingChest21;
                int next = pending > 0 ? pending : P21ChestRules.Next(progress), previous = P21ChestRules.Previous(next - 1);
                int slots = next - previous;
                for (int i = 0; i < slots; i++) Image("Victory/Progress/slot-" + (previous + i < progress ? "complete" : "empty"), 72 + i * 43, 435, 39, 39, 3);
                Image("Victory/Progress/chest", 315, 435, 58, 55, 3);
                Label(pending > 0 ? Texts.Chest21 : Texts.ChestIn21(next - progress), 195, 481, 18);
                var icon = Art.Place(_content, "jiggle-counter", Vector2.one * (42 * _scale), Order + 5)
                    ?? Art.Place(_content, "avatar-blue", Vector2.one * (42 * _scale), Order + 5);
                if (icon != null) icon.transform.localPosition = Draw.W(At(195, 522));
                _rescuedLabel = Label(Texts.Rescued21(0), 195, 562, 24).Heading(TextView.RimTeal);
                NextButton();
            }
            else
            {
                _rescuedLabel = null;
                // PM_74: the coin counter under the title, clear of the HUD's Time box (it sat on it at y 52)
                // PM_107 §D4: the coin and its count, no box
                Image("Reward/Flight/coin", CoinX - 39, CoinY, 30, 30, 9);
                _coins = Label(_save.Coins.ToString(), CoinX + 9, CoinY, 19).Heading(Draw.Hex("#0E2244"));
                if (_done) NextButton();
                foreach (var b in BoosterExt.All)
                {
                    var r = Layer("destination", Order + 8);
                    Paint(r, "Reward/Reveal/Items/" + b.Id(), _targets[(int)b].center, _targets[(int)b].size * .8f);
                }
            }
            _language = Lang.Revision; Tick();
        }
        /* PM_73: the T50 win screen, option B (docs/art/task50/SECENEKLER.md; 390x844 mock-up coordinates). No card:
           the blue light with gold rays and confetti over the shaded board, the 3D "Great!" lettering, Jigo jumping,
           +50 in the game's font (cream, blue rim) with a coin, the five-slot chest bar, a green Next Level and a small
           blue Menu (labels in the game's font on blank faces, so English works). Entrance: the light opens, the title
           settles from 1.3x, Jigo jumps, the gold counts, the buttons come; a tap finishes it. PM_96: on the fanfare's
           beats (TickB), the rescued Jiggles too. */
        public static bool B => Art.Get(WinArt + "btn_green_big") != null;
        const string WinArt = "T50/win/";
        float _bScale, _bTop;
        SpriteRenderer _bGlow, _bTitle, _bJigo, _bCoin, _bNewSlot;
        TextView _bPlus;
        Transform _bBar, _bButtons;
        Vector2 _bJigoAt;
        bool _bSettled;
        Vector2 AtB(float x, float y) => new Vector2(_screen.x * .5f + (x - 195) * _bScale, MapY138(y));

        /* PM_138 §2.4: "Great!" never on the Pieces/Time boxes (its letters 8 pt under them) and Menu 16 pt over the
           bottom bar (390 x 664, and the iPhone's safe area): the title and what is under it move down, the gold row,
           the chest bar and the buttons move up, and Jigo (or the chest) between them takes the room that is left.
           GameRoot sets the HUD's two edges; -1: as before (&kazan138=0). */
        public static float PanelsBottom138 = -1, BarTop138 = -1;
        public const float TitleGap138 = 8, MenuGap138 = 16, MidTop138 = 200;
        const float LettersTop138 = 120;   // the title art's letters (its centre 158, 102 tall, 13 of air over them)
        float _shiftTop138, _shiftBot138, _k138 = 1;
        public float JigoScale138 => _k138;
        float MidBottom138 => RowY - 32;
        float MapY138(float y)
        {
            float yy = _bTop + y * _bScale;
            if (_shiftTop138 == 0 && _shiftBot138 == 0) return yy;
            float a = MidTop138, b = MidBottom138;
            if (y <= a) return yy + _shiftTop138;
            if (y >= b) return yy + _shiftBot138;
            return yy + Mathf.Lerp(_shiftTop138, _shiftBot138, (y - a) / (b - a));
        }
        void Fit138()
        {
            _shiftTop138 = _shiftBot138 = 0; _k138 = 1;
            if (PanelsBottom138 > 0) _shiftTop138 = Mathf.Max(0, PanelsBottom138 + TitleGap138 - (_bTop + LettersTop138 * _bScale));
            if (BarTop138 > 0) _shiftBot138 = Mathf.Min(0, BarTop138 - MenuGap138 - (_bTop + (MenuY + 30) * _bScale));
            float span = (MidBottom138 - MidTop138) * _bScale;
            if (span > 0) _k138 = Mathf.Clamp((span + _shiftBot138 - _shiftTop138) / span, .4f, 1);
        }
        SpriteRenderer PlaceB(Transform parent, string key, Vector2 at, float w, float h, int layer)
        {
            var r = Art.Place(parent, WinArt + key, new Vector2(w, h) * _bScale, Order + layer);
            if (r != null) r.transform.localPosition = Draw.W(at);
            return r;
        }
        Transform Group(string name)
        {
            var t = new GameObject(name).transform; t.SetParent(_content, false); return t;
        }
        void Glow()
        {
            _bScale = Mathf.Min(_screen.x / 390, _screen.y / 844); _bTop = (_screen.y - 844 * _bScale) * .5f;
            Fit138();
            // the light covers the screen (its own rays fade to the edges)
            float cover = Mathf.Max(_screen.x / 390, _screen.y / 844);
            _bGlow = PlaceB(_content, "win_bg_glow", _screen * .5f, 390 * cover / _bScale, 844 * cover / _bScale, 1);
        }
        /* PM_82: with the bigger buttons the coin row, the chest bar and the buttons sit a little higher. */
        static bool BigButtons => Art.Get("win-next") != null;
        /* PM_130 §4: with a booster to announce, its line goes 8 pt under the chest bar: the gold row and the bar rise
           14 pt, Jigo 8 pt, Next drops 4 pt (Menu stays: the screen's foot). */
        float Lift130 => _unlock126 != null ? 20 : 0;   // PM_130 §4: the unlock line >= 8 pt from the bar and from Next
        float RowY => (BigButtons ? 560 : 578) - Lift130;
        float BarY => (BigButtons ? 622 : 646) - Lift130;
        float NextY => (BigButtons ? 700 : 724) + (_unlock126 != null ? 4 : 0);
        const float BarHalf130 = 26, UnlockGap130 = 8, UnlockPt130 = 17;
        static float MenuY => BigButtons ? 778 : 792;
        void LayoutB()
        {
            using (Cost136.Of("win.glow")) Glow();
            _bTitle = PlaceB(_content, Lang.T("win_title_en", "win_title_tr"), AtB(195, 158), 320, 102, 4);
            _bJigoAt = AtB(195, 388 - (_unlock126 != null ? 8 : 0));
            _bJigo = _c83 == null ? PlaceB(_content, "win_jigo_jump", _bJigoAt, 262 * _k138, 294 * _k138, 3) : null;   // PM_83: the chest in Jigo's place
            if (_c83 != null) using (Cost136.Of("win.chest")) LayoutChest83();
            _beats = null;   // PM_99: no extra Jiggles; one element per beat
            _bHard = null;
            if (_hardBonus > 0)
            {
                // PM_83: a hard level won: +100 more gold under the title
                _bHard = Group("hard bonus");
                var t = TextView.Create(_bHard, "hard bonus", Lang.T("Hard level bonus", "Zor bölüm bonusu") + "  +" + _hardBonus, 20 * _bScale, Palette.Cream, order: Order + 10)
                    .Heading(Draw.Hex("#7A1418"));
                float half83 = (t.Width + 30 * _bScale) * .5f;
                t.transform.localPosition = Draw.W(AtB(195, 232) + new Vector2(-half83 + t.Width * .5f, 0));
                PlaceB(_bHard, "coin", AtB(195, 232) + new Vector2(half83 - 12 * _bScale, 0), 26, 26, 10);
            }
            using (Cost136.Of("win.say")) LayoutSay127();
            // +50: the game's font, not baked art (PM_73: the plus sign must read as a plus)
            _bPlus = TextView.Create(_content, "win coins", "+" + _winCoins, 36 * _bScale, Palette.Cream, order: Order + 10).Heading(Draw.Hex("#153E75"));
            _double = !_doubled && _winCoins > 0 && Button75.Available && DoubleOffer != null && DoubleOffer();
            float plusX = _double ? 118 : 195;
            float half = (_bPlus.Width + (6 + 36) * _bScale) * .5f;
            _bPlus.transform.localPosition = Draw.W(AtB(plusX, RowY) + new Vector2(-half + _bPlus.Width * .5f, 0));
            _bCoin = PlaceB(_content, "coin", AtB(plusX, RowY) + new Vector2(half - 18 * _bScale, 0), 36, 36, 9);
            _doubleButton = null;
            if (_double)
            {
                // PM_81 R2: the gold doubled with an ad; Next stays one tap below
                _doubleButton = Group("double gold");
                var b = Button75.Small(_doubleButton, AtB(282, RowY), new Vector2(170, 58) * _bScale, "", Order + 9);
                _doubleRect = b.Rect;
                TextView.Create(_doubleButton, "ad", Lang.T("Watch an ad", "Reklam izle"), 14 * _bScale, Palette.Cream, order: Order + 11)
                    .Heading(Draw.Hex("#0E2244")).FitWidth(140 * _bScale, 9 * _bScale).transform.localPosition = Draw.W(AtB(282, RowY - 11));
                TextView.Create(_doubleButton, "x2", Lang.T("2x gold", "2× altın"), 21 * _bScale, Palette.Cream, order: Order + 11)
                    .Heading(Draw.Hex("#0E2244")).FitWidth(140 * _bScale, 12 * _bScale).transform.localPosition = Draw.W(AtB(282, RowY + 10));
            }
            if (_winCoins <= 0) { _bPlus.gameObject.SetActive(false); if (_bCoin != null) _bCoin.gameObject.SetActive(false); }
            // chest bar: five slots; between two chests (3, 5, 10, 15 ...) the share of the levels won fills them
            _bBar = Group("chest bar");
            var barAt = AtB(195, BarY);
            PlaceB(_bBar, "chest_bar_bg", barAt, 240, 52, 3);
            int progress = _save.ChestProgress21, pending = _save.PendingChest21;
            int next = pending > 0 ? pending : P21ChestRules.Next(progress), previous = P21ChestRules.Previous(next - 1);
            int filled = pending > 0 ? 5 : Mathf.Clamp(Mathf.RoundToInt(5f * (progress - previous) / Mathf.Max(1, next - previous)), 0, 5);
            if (_sl83)
            {
                // PM_83: a chest every 5th level; the bar counts towards it
                int every = Mathf.Max(1, Live.Config.ChestEvery);
                filled = Mathf.Clamp(_level83 % every == 0 ? 5 : _level83 % every * 5 / every, 0, 5);
            }
            _bNewSlot = null; _bSpark133 = null;
            // PM_133 §6.4: each slot holds an icon (Jigo's brush, or a puffy star with &sandikikon=yildiz): bright when
            // won, a grey silhouette when not; it fills the slot's hole (25.3 x 22.7 pt) to ~94 % of its height
            string icon = ChestIcon133;
            for (int i = 0; i < 5; i++)
            {
                var at = barAt + new Vector2((-91.7f + i * 33.3f) * _bScale, .7f * _bScale);
                var slot = PlaceB(_bBar, icon + (i < filled ? "" : "_empty"), at, SlotIcon133, SlotIcon133, 4);
                if (i == filled - 1) { _bNewSlot = slot; _bSparkAt133 = at; }
            }
            _bButtons = Group("next button"); _bMenuGroup = Group("menu button");   // PM_99: each on its own beat
            Buttons(AtB(195, NextY), AtB(195, MenuY), Texts.NextLevel21, _bButtons, _bMenuGroup);
            _bSettled = false;
            if (PathStrip127.QaLog)   // PM_138 §2.4: the tester's numbers (pt)
                UnityEngine.Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture,
                    "[kazan138] ekran {0:0}x{1:0} kutular_alt {2:0.0} baslik_harf_ust {3:0.0} menu_alt {4:0.0} cubuk_ust {5:0.0} jigo {6:0.00}",
                    _screen.x, _screen.y, PanelsBottom138, MapY138(LettersTop138), MapY138(MenuY) + 30 * _bScale, BarTop138, _k138));
        }
        /* Green Next Level (300x72) and blue Menu (136x48) with their labels in the game's font. */
        /* PM_75: "Level N+1" on the Next button (GameRoot sets it before the view is built); null: "Next Level". */
        public static string NextTitle;
        Button75.View _pressNext, _pressMenu;   // PM_82: the faces that sink when pressed

        void Buttons(Vector2 next, Vector2 menu, string nextText, Transform parent = null, Transform menuParent = null)
        {
            parent = parent != null ? parent : _content;
            var mp = menuParent != null ? menuParent : parent;
            if (_bScale <= 0) _bScale = _scale;
            if (Art.Get("win-next") != null && Art.Get("win-menu") != null)
            {
                // PM_82 (Zeyd: small and dull): Codex's option A: a thick green Next ~70 % of the width, 76 pt tall, and a
                // blue Menu 196 x 60, both with a deep bottom edge that sinks when pressed; labels in the game's 3D font
                if (nextText == Texts.NextLevel21 && !string.IsNullOrEmpty(NextTitle)) nextText = NextTitle;
                var mainB = Button75.Custom(parent, next, new Vector2(272, 76) * _bScale, nextText, Order + 9, "win-next", "win-next-pressed", TextView.RimGreen, .40f);
                var smallB = Button75.Custom(mp, menu, new Vector2(196, 60) * _bScale, Lang.T("Menu", "Menü"), Order + 9, "win-menu", "win-menu-pressed", Draw.Hex("#0E2244"), .42f);
                _nextRect = mainB.Rect;
                float menuTop = Mathf.Max(smallB.Rect.yMin, _nextRect.yMax + 2);
                _menuRect = new Rect(smallB.Rect.xMin, menuTop, smallB.Rect.width, Mathf.Max(48f, smallB.Rect.yMax - menuTop));
                _pressNext = mainB; _pressMenu = smallB;
                return;
            }
            if (Button75.Available)
            {
                // PM_75: the same buttons as the menu's "Level N": green for Next, its navy twin for Menu
                if (nextText == Texts.NextLevel21 && !string.IsNullOrEmpty(NextTitle)) nextText = NextTitle;
                next += new Vector2(0, -4 * _bScale);
                var main = Button75.Main(parent, next, new Vector2(262, 92) * _bScale, nextText, Order + 9);
                var small = Button75.Small(mp, menu, new Vector2(150, 50) * _bScale, Lang.T("Menu", "Menü"), Order + 9);
                _nextRect = main.Rect;
                float h = Mathf.Max(small.Rect.height, 48f), w = Mathf.Max(small.Rect.width, 150f);
                float y0 = Mathf.Max(menu.y - h / 2, _nextRect.yMax + 2);
                _menuRect = new Rect(menu.x - w / 2, y0, w, Mathf.Max(44f, menu.y + h / 2 - y0));
                return;
            }
            PlaceB(parent, "btn_green_big", next, 300, 72, 6);
            var n = TextView.Create(parent, "next label", nextText, 28 * _bScale, Palette.Cream, order: Order + 11).Heading(TextView.RimGreen).FitWidth(250 * _bScale, 16 * _bScale);
            n.transform.localPosition = Draw.W(next + new Vector2(0, -2 * _bScale));
            PlaceB(mp, "btn_blue_small", menu, 136, 48, 6);
            var m = TextView.Create(mp, "menu label", Lang.T("Menu", "Menü"), 21 * _bScale, Palette.Cream, order: Order + 11).Heading(Draw.Hex("#153E75"));
            m.transform.localPosition = Draw.W(menu + new Vector2(0, -2 * _bScale));
            _nextRect = new Rect(next - new Vector2(150, 36) * _bScale, new Vector2(300, 72) * _bScale);
            _menuRect = new Rect(menu - new Vector2(68, 24) * _bScale, new Vector2(136, 48) * _bScale);
            // PM_74: the touch area is at least 44 pt tall (and 150 wide), never over the Next button
            float hh = Mathf.Max(_menuRect.height, 48f), ww = Mathf.Max(_menuRect.width, 150f);
            float top = Mathf.Max(menu.y - hh / 2, _nextRect.yMax + 2);
            _menuRect = new Rect(menu.x - ww / 2, top, ww, Mathf.Max(44f, menu.y + hh / 2 - top));
        }
        static float Ease(float t) => 1 - (1 - t) * (1 - t) * (1 - t);
        static float Span(float t, float a, float b) => Mathf.Clamp01((t - a) / (b - a));
        static void Fade(Transform root, float alpha)
        {
            foreach (var r in root.GetComponentsInChildren<SpriteRenderer>(true)) { var c = r.color; c.a = alpha; r.color = c; }
            foreach (var t in root.GetComponentsInChildren<TextView>(true)) t.Alpha = alpha;
        }
        static void Alpha(SpriteRenderer r, float a) { if (r == null) return; var c = r.color; c.a = a; r.color = c; }
        public bool Entering => B && !_chestMode && !_bSettled && !_bSkip;

        // ---- PM_96 §5: the entrance on the fanfare's beats ------------------------------------------------------

        /* GameRoot asks for the fanfare (PlayFanfare); the view starts it (Music.Fanfare) on its second frame, once the
           first one (the heavy one: the screen built, its pictures sent to the GPU) is drawn, so no hitch falls on a beat.
           The screen's clock is then the fanfare's position at the speaker (Music.FanfareTime); without one (no fanfare,
           the audio stopped) the wall clock goes on from where it was. Each event starts Lead before its beat, and a frame more
           (the one still to be shown), so the eye and the ear take them as one:
           PM_99: one element per beat (Plan, below; the chest, every 5th level, after the fanfare). A tap finishes it
           all (a button already shown acts at once); the fanfare plays on. */
        public static bool PlayFanfare;
        public const float Lead = .015f;
        readonly bool _fanWanted = TakeFanfare();
        readonly int _builtFrame = Time.frameCount;
        static bool TakeFanfare() { bool on = PlayFanfare; PlayFanfare = false; return on; }
        bool _fanOn, _fanAsked, _bSkip, _wallOnly;
        float _audioLast = -100, _audioLastWall, _wallOffset = -.03f, _settledAt;
        float[] _beats;
        float _fanLength;
        Transform _bMenuGroup;
        Confetti96 _confetti;
        /* The PM_96 measurement: each event's name, the fanfare clock it was first shown at and its beat. */
        public static Action<string, float, float> EventShown;
        readonly System.Collections.Generic.HashSet<string> _shown = new System.Collections.Generic.HashSet<string>();

        float FanfareClock(float now)
        {
            if (_fanWanted && !_fanAsked) return -1;   // the first frame: nothing yet
            float wall = now - _started;
            if (_fanOn && !_wallOnly)
            {
                float a = Music.FanfareTime;
                if (a > -10)
                {
                    if (a != _audioLast || _audioLast < -10) { _audioLast = a; _audioLastWall = wall; return a; }
                    if (wall - _audioLastWall < .25f) return a + (wall - _audioLastWall);   // a coarse clock, carried on
                }
                _wallOnly = true;   // the audio stopped or stands (the page hidden, no audio device): the wall clock from here
                if (_audioLast > -10) _wallOffset = _audioLast - _audioLastWall;
            }
            return wall + _wallOffset;
        }

        /* PM_99 §5: one screen element per beat, no extra Jiggles.
             7 beats (&kazanmavurus=7): light · "Great!" · Jigo jumps · +50 · Next · Menu · (the last chord) confetti
             5 beats (the default):      light + "Great!" · Jigo jumps · +50 · Next · (the last chord) Menu + confetti
           6 beats (other fanfares, the fallback): as 7 with Menu and the confetti on the last. Each element lands on its
           beat with a "tak": 1.15x to 1x in 0.12 s. */
        enum Ev { Light, Title, Jigo, Gold, Next, Menu, Confetti }
        int[] _ev;
        public static int[] Plan(int beats)
        {
            if (beats >= 7) return new[] { 0, 1, 2, 3, 4, 5, beats - 1 };
            if (beats == 6) return new[] { 0, 1, 2, 3, 4, 5, 5 };
            if (beats == 5) return new[] { 0, 0, 1, 2, 3, 4, 4 };
            int l = beats - 1;
            return new[] { 0, 0, Mathf.Min(1, l), Mathf.Min(2, l), Mathf.Min(3, l), l, l };
        }
        void PlanBeats()
        {
            var map = _fanOn || _fanWanted && !_fanAsked ? BeatMap.Of(Music.FanfareKey) : BeatMap.Fallback;
            _beats = map.beats; _fanLength = map.length;
            _ev = Plan(_beats.Length);
        }

        /* Time since an event started (< 0: not yet). */
        float Since(float clock, Ev e) => _beats == null ? -1 : clock - (_beats[_ev[(int)e]] - Lead - Time.smoothDeltaTime);
        void Shown(Ev e, float u, float clock)
        {
            if (u < 0 || _bSkip || !_shown.Add(e.ToString())) return;
            EventShown?.Invoke(e.ToString().ToLowerInvariant(), clock, _beats[_ev[(int)e]]);
        }
        /* The "tak": 1.15x to 1x in 0.12 s from the event's start. */
        static float Tak(float u) => u < 0 ? 1 : Mathf.Lerp(1.15f, 1f, Ease(Mathf.Clamp01(u / .12f)));
        /* A group of a button popping about its own centre. */
        static void Pop(Transform group, Vector2 centre, float u)
        {
            if (group == null) return;
            float s = Tak(u);
            Fade(group, u < 0 ? 0 : 1);
            group.localScale = Vector3.one * s;
            group.localPosition = Draw.W(centre) * (1 - s);
        }
        bool _nextShown, _menuShown;
        bool _buttonsUp126 => _c83 == null;   // PM_126 §9: no wait without a chest; PM_132 §5: with one they come once it is open

        void TickB(float now)
        {
            if (_c83 != null) TickChest83(now, _bSettled);
            TickUnlock126(now);
            if (_confetti != null && !_confetti.Tick(now)) { _confetti.Destroy(); _confetti = null; }
            if (_bSettled)
            {
                TickSay127(1);
                // idle: Jigo bobs softly
                float idle = now - _settledAt;
                if (_bJigo != null) _bJigo.transform.localPosition = Draw.W(_bJigoAt + new Vector2(0, -4 * _bScale * Mathf.Sin(idle * Mathf.PI * 2 / 1.6f)));
                return;
            }
            if (_beats == null) PlanBeats();
            float clock = _bSkip ? 1000 : FanfareClock(now);
            // the light opens
            float uLight = Since(clock, Ev.Light), g = Ease(Mathf.Clamp01(uLight / .3f));
            if (_bGlow != null) { Alpha(_bGlow, uLight < 0 ? 0 : Mathf.Max(.25f, g)); _bGlow.transform.localScale = Vector3.Scale(Base(_bGlow), new Vector3(.9f + .1f * g, .35f + .65f * g, 1)); }
            Shown(Ev.Light, uLight, clock);
            // "Great!"
            float uTitle = Since(clock, Ev.Title);
            if (_bTitle != null) { Alpha(_bTitle, uTitle < 0 ? 0 : 1); _bTitle.transform.localScale = Base(_bTitle) * Tak(uTitle); }
            if (_bHard != null) Fade(_bHard, uTitle < 0 ? 0 : 1);
            Shown(Ev.Title, uTitle, clock);
            TickSay127(uTitle < 0 ? -1 : uTitle - .3f);   // PM_127 §3.7: 0.3 s after the title
            // Jigo lands with a tak and jumps (happy)
            float uJigo = Since(clock, Ev.Jigo);
            if (_bJigo != null)
            {
                float y = 0, sx = 1, sy = 1;
                if (uJigo >= 0)
                {
                    float j = Mathf.Clamp01((uJigo - .06f) / .46f);
                    if (uJigo < .06f) { sx = 1.1f; sy = .86f; }                       // the push off, on the beat
                    else y = -70 * Mathf.Sin(Mathf.PI * j);
                    if (j > .88f && j < 1) { float q = Mathf.Sin((j - .88f) / .12f * Mathf.PI) * .07f; sx = 1 + q; sy = 1 - q; }
                }
                _bJigo.transform.localPosition = Draw.W(_bJigoAt + new Vector2(0, y * _bScale));
                _bJigo.transform.localScale = Vector3.Scale(Base(_bJigo) * Tak(uJigo), new Vector3(sx, sy, 1));
                Alpha(_bJigo, uJigo < 0 ? 0 : 1);
            }
            Shown(Ev.Jigo, uJigo, clock);
            // +50: lands, counts up; the chest bar and its newest slot with it
            float uGold = Since(clock, Ev.Gold), c = Mathf.Clamp01(uGold / .3f);
            if (_bPlus != null)
            {
                _bPlus.Alpha = uGold < 0 ? 0 : 1; _bPlus.Text = "+" + Mathf.RoundToInt(_winCoins * Ease(c));
                _bPlus.transform.localScale = Vector3.one * Tak(uGold);
            }
            if (_bCoin != null) { Alpha(_bCoin, uGold < 0 ? 0 : 1); _bCoin.transform.localScale = Base(_bCoin) * Tak(uGold); }
            if (_doubleButton != null && _doubleButton.gameObject.activeSelf) Fade(_doubleButton, uGold < 0 ? 0 : 1);
            if (_bBar != null) Fade(_bBar, (uGold < 0 ? 0 : Mathf.Clamp01(uGold / .12f)) * ChestBarShow133(now));
            if (_bNewSlot != null)
            {
                float p = Mathf.Clamp01((uGold - .12f) / .15f);
                // PM_133 §6.4: the newest icon pops into its slot in 0.3 s, with a sparkle
                float q = Mathf.Clamp01((uGold - .12f) / SlotPop133);
                _bNewSlot.transform.localScale = Base(_bNewSlot) * (q <= 0 ? 0 : Ease(q) + .3f * Mathf.Sin(q * Mathf.PI));
                SlotSpark133(uGold - .12f - SlotPop133 * .6f);
            }
            Shown(Ev.Gold, uGold, clock);
            // Next, then Menu (PM_83: they waited for the chest; PM_126 §9: on their own beats, by 1.45 s, chest or not)
            // PM_132 §5: the chest waits for one tap ("Tap the chest!", a gentle wobble); the buttons come once its rewards
            // have landed (a button pressed first opened it unseen)
            bool chestWait = _c83 != null;   // TickChest83 brings them in once the chest is done
            float uNext = chestWait ? -1 : Since(clock, Ev.Next), uMenu = chestWait ? -1 : Since(clock, Ev.Menu);
            Pop(_bButtons, AtB(195, NextY), uNext);
            Pop(_bMenuGroup, AtB(195, MenuY), uMenu);
            _nextShown = uNext >= 0; _menuShown = uMenu >= 0;
            if (!chestWait) { Shown(Ev.Next, uNext, clock); Shown(Ev.Menu, uMenu, clock); }
            // the last chord: confetti
            float uConf = Since(clock, Ev.Confetti);
            if (uConf >= 0 && !_bSkip && !_shown.Contains(Ev.Confetti.ToString()))
                _confetti = new Confetti96(_content, _bJigo != null ? _bJigoAt + new Vector2(0, -70 * _bScale) : AtB(195, 330), _bScale, Order + 2, now);
            Shown(Ev.Confetti, uConf, clock);
            // PM_83: the chest came after the fanfare (~2.4 s); PM_126 §9 (Zeyd: win -> chest -> gold -> buttons took
            // ~14 s): it comes with the screen, on the first beat
            float lastBeat = _beats[_beats.Length - 1];
            float uChest = _bSkip ? 1 : clock - _beats[0];
            if (_c83Case != null) _c83Case.transform.localScale = Base(_c83Case) * Mathf.Max(0, PanelMotion76.OutBack(Mathf.Clamp01(uChest / .4f), 1.4f));
            float uEnd = clock - (lastBeat - Lead);
            if (uEnd >= .4f && (_c83Case == null || uChest >= .4f))
            {
                _bSettled = true; _settledAt = now;
                if (_bJigo != null) { _bJigo.transform.localScale = Base(_bJigo); Alpha(_bJigo, 1); }
                if (_bTitle != null) { _bTitle.transform.localScale = Base(_bTitle); Alpha(_bTitle, 1); }
                if (_c83Case != null) _c83Case.transform.localScale = Base(_c83Case);
                if (_bPlus != null) _bPlus.transform.localScale = Vector3.one;
                if (!chestWait) { Pop(_bButtons, AtB(195, NextY), 1); Pop(_bMenuGroup, AtB(195, MenuY), 1); }
            }
        }
        Transform _bHard;
        readonly System.Collections.Generic.Dictionary<SpriteRenderer, Vector3> _bases = new System.Collections.Generic.Dictionary<SpriteRenderer, Vector3>();
        Vector3 Base(SpriteRenderer r)
        {
            if (!_bases.TryGetValue(r, out var v)) _bases[r] = v = r.transform.localScale;
            return v;
        }

        void NextButton()
        {
            if (B)
            {
                Buttons(At(195, 609), At(195, 684), _chestMode ? Texts.Collect21 : Texts.NextLevel21);
                return;
            }
            ShapeView.Create(_content, "next green", new Vector2(250, 70) * _scale, 0, Order + 3).Radius(18 * _scale).Fill(Draw.Hex("#398A49")).transform.localPosition = Draw.W(At(195, 630));
            Label(Texts.NextLevel21, 195, 630, 25).Heading(TextView.RimGreen);
            ShapeView.Create(_content, "menu secondary", new Vector2(150, 44) * _scale, 0, Order + 3).Radius(14 * _scale).Fill(Draw.Hex("#274B68")).transform.localPosition = Draw.W(At(195, 702));
            Label(Lang.T("Menu", "Menü"), 195, 702, 20);
        }
        void BeginChest()
        {
            _chestMode = true; _chest = _save.PendingChest21; _taps = 0; _done = false;
            _booster = (Booster)UnityEngine.Random.Range(0, 4); _shownReward = -1;
        }
        public void Press(Vector2 point)
        {
            if (Entering)
            {
                // PM_73: a tap finishes the entrance (PM_96: the fanfare plays on); PM_99: a button already shown acts at once
                bool shownButton = _nextShown && _nextRect.Contains(point) || _menuShown && _menuRect.Contains(point);
                _bSkip = true;
                // PM_132 §5 (Zeyd: "it didn't make me tap"): the tap that skips the entrance opens the chest only on it
                if (!shownButton) { if (_c83 != null && !_c83Done && _c83Taps < 3 && _c83Rect.Contains(point)) PressChest83(point); return; }
                _started = Time.unscaledTime - 1;
            }
            if (Time.unscaledTime - _started < .25f) return;
            if (_double && !_doubled && !_doubleBusy && !_chestMode && _doubleRect.Contains(point) && DoubleWatch != null)
            {
                Haptics.Button();   // PM_98 §4: the ad button ticks
                _doubleBusy = true;
                DoubleWatch(ok =>
                {
                    _doubleBusy = false;
                    if (!ok || _root == null) return;
                    _doubled = true;
                    _winCoins *= 2;
                    if (_doubleButton != null) _doubleButton.gameObject.SetActive(false);
                    if (_bPlus != null) _bPlus.Text = "+" + _winCoins;
                    if (_coins != null) _coins.Text = _save.Coins.ToString();
                });
                return;
            }
            if (_pendingAt >= 0) return;
            if (_c83 != null && !_c83Done)
            {
                // PM_126 §9: a button already up acts at once (the chest opens and its reward lands first, nothing lost);
                // any other tap opens the chest, a second one lands the flights at once
                bool onButton = _nextShown && _nextRect.Contains(point) || _menuShown && _menuRect.Contains(point);
                if (!onButton) { PressChest83(point); return; }
                FinishChest83();
            }
            if ((!_chestMode || _done) && _menuRect.Contains(point)) { Sink(_pressMenu, _menu); return; }
            if (!_chestMode)
            {
                if (!_nextRect.Contains(point)) return;
                if (!_sl83 && _save.PendingChest21 > 0) { BeginChest(); Layout(_screen, _targets); }
                else Sink(_pressNext, _next);
                return;
            }
            if (_done) { if (_nextRect.Contains(point)) Sink(_pressNext, _next); return; }
            if (_taps >= 3 || !_chestRect.Contains(point) || Time.unscaledTime - _tapAt < 4f / 14) return;
            _taps++; _tapAt = Time.unscaledTime;
            if (_taps == 3)
            {
                if (_chest > 0 && _save.ClaimChest21(_chest, _booster)) _refresh();
            }
        }
        static string Frame(string path, int frame) => path + "/" + frame.ToString("00");
        /* PM_82: the pressed face shows for a moment, then the action. */
        Action _pending;
        float _pendingAt = -1;
        void Sink(Button75.View b, Action then)
        {
            Haptics.Button();   // PM_86 §4: every button
            if (b == null || b.Body == null) { then(); return; }
            b.Press();
            _pending = then; _pendingAt = Time.unscaledTime + .12f;
        }

        public void Tick()
        {
            if (_fanWanted && !_fanAsked && Time.frameCount > _builtFrame)
            {
                _fanAsked = true; _fanOn = Music.Fanfare(); _started = Time.unscaledTime; _beats = null;
            }
            if (_pendingAt >= 0 && Time.unscaledTime >= _pendingAt)
            {
                _pendingAt = -1;
                var a = _pending; _pending = null;
                a?.Invoke();
                return;
            }
            if (_language != Lang.Revision) { Layout(_screen, _targets); return; }
            float now = Time.unscaledTime, age = now - _tapAt;
            if (!_chestMode && B) { TickB(now); return; }
            if (!_chestMode)
            {
                float countProgress = Mathf.Clamp01((now - _started) / 1.1f);
                _rescuedLabel.Text = Texts.Rescued21(Mathf.RoundToInt(_rescued * countProgress));
                float countPop = countProgress < 1 ? 1 : 1 + .1f * Mathf.Sin(Mathf.Clamp01((now - _started - 1.1f) / .25f) * Mathf.PI);
                _rescuedLabel.transform.localScale = Vector3.one * countPop;
                return;
            }
            string key = "Reward/Chest/closed", light = null;
            if (_taps > 0 && _taps < 3)
            {
                int frame = Mathf.Min(4, 1 + (int)(age * 14));
                key = age < 4f / 14 ? Frame("Reward/Chest/Shake" + _taps, frame) : "Reward/Chest/closed";
                if (_taps == 2) light = Frame("Reward/Chest/Leak", frame);
            }
            if (_taps == 3)
            {
                int frame = Mathf.Min(8, 1 + (int)(age * 12)); key = Frame("Reward/Chest/Open", frame);
                if (frame >= 3) light = Frame("Reward/Chest/OpenLight", frame);
            }
            Paint(_case, key, At(195, 350), new Vector2(310, 268) * _scale);
            Paint(_light, light, At(195, 350), new Vector2(310, 268) * _scale);
            // PM_65: no gloved hand anywhere (PM_60); the wobbling chest and "Tap the chest!" carry the hint.
            Paint(_hand, null, At(252, 460), new Vector2(85, 100) * _scale);
            _hint.Text = _taps < 3 ? Texts.TapChest21 : "";
            _hint.Alpha = .8f + .2f * Mathf.Sin(now * 4);
            if (_taps < 3 || age < .67f || _done) return;
            const float pop = .34f, hold = .55f, fly = .45f, arrival = .34f;
            const float cycle = pop + hold + fly + arrival;
            float rewardAge = age - .67f;
            int reward = (int)(rewardAge / cycle);
            if (reward >= 2)
            {
                Paint(_item, null, default, default); Paint(_glow, null, default, default); Paint(_trail, null, default, default); Paint(_arrival, null, default, default);
                _amount.Text = ""; _done = true;
                NextButton(); return;
            }
            float t = rewardAge - reward * cycle;
            string item = reward == 0 ? "gold" : _booster.Id();
            Vector2 center = At(195, 375), target = reward == 0 ? At(CoinX, CoinY) : _targets[(int)_booster].center;
            Vector2 position = t < pop ? Vector2.Lerp(At(195, 350), center, t / pop) : t < pop + hold ? center : Vector2.Lerp(center, target, Mathf.Clamp01((t - pop - hold) / fly));
            float size = t < pop + hold ? 135 : Mathf.Lerp(135, 32, Mathf.Clamp01((t - pop - hold) / fly));
            Paint(_item, t >= pop + hold + fly ? null : t < pop ? Frame("Reward/Reveal/Pop/" + item, Mathf.Min(4, 1 + (int)(t * 12))) : "Reward/Reveal/Items/" + item, position, Vector2.one * size * _scale);
            Paint(_glow, t < pop + hold ? Frame("Reward/Reveal/Glow", 1 + (int)(t * 8) % 4) : null, center, Vector2.one * 195 * _scale);
            _amount.Text = t < pop + hold ? (reward == 0 ? "+" + P21ChestRules.Coins : "x" + P21ChestRules.BoosterCount) : "";
            Paint(_trail, t >= pop + hold && t < pop + hold + fly ? "Reward/Flight/trail" : null, position, new Vector2(90, 28) * _scale);
            _trail.transform.localRotation = Quaternion.Euler(0, 0, -Mathf.Atan2(target.y - center.y, target.x - center.x) * Mathf.Rad2Deg);
            Paint(_arrival, t >= pop + hold + fly ? Frame("Reward/Flight/arrival", Mathf.Min(4, 1 + (int)((t - pop - hold - fly) * 12))) : null, target, Vector2.one * 80 * _scale);
            if (_shownReward != reward && t >= pop + hold + fly)
            {
                _shownReward = reward; if (reward == 0) _coins.Text = _save.Coins.ToString();
            }
        }
        public void Destroy() { if (_root != null) UnityEngine.Object.Destroy(_root.gameObject); }

        // ---- PM_126 §7: the next level's new booster, announced here ----------------------------------------------

        /* PM_126 §7 (Zeyd: the "New booster: Scissors / Got it" card at a level's start goes): the level before the one
           that brings a booster says so on its win screen: "Booster unlocked: Scissors!", the booster's picture grows
           in, then flies down into its slot on the booster bar. The next level's scissors lesson stays as it is. A tap
           that finishes the entrance puts it in its slot at once. */
        public static Booster? Unlock126;
        readonly Booster? _unlock126 = TakeUnlock126();
        static Booster? TakeUnlock126() { var b = Unlock126; Unlock126 = null; return b; }
        SpriteRenderer _u126Icon, _u126Pop;
        TextView _u126Text;
        bool _u126Landed;
        public const float U126Start = .95f, U126Grow = .35f, U126Hold = .55f, U126Fly = .45f;
        public bool UnlockShown126 => _u126Text != null;
        /* PM_130 §4's checks: the line's rectangle, the bar's, the buttons'. */
        public Rect UnlockTextRect130 { get; private set; }
        public Rect ChestBarRect130 => new Rect(AtB(195, BarY) - new Vector2(120, BarHalf130) * _bScale, new Vector2(240, BarHalf130 * 2) * _bScale);
        public Rect NextRect130 => _nextRect;
        public Rect MenuRect130 => _menuRect;

        /* PM_133 §6.1: no announcement (the booster comes out of the chest on a chest level, else its lesson's "Free"
           introduces it); &duyuru=1 brings PM_126's back. */
        public const float SlotIcon133 = 22.4f, SlotPop133 = .3f;
        /* PM_133 §6.4: the chest bar's icon, chosen with &sandikikon= (firca, the default, or yildiz). */
        public static string ChestIcon133 => Host.Current != null && Host.Current.Query("sandikikon") == "yildiz" ? "chest_star" : "chest_brush";
        public static int SlotSparks133;
        Transform _bSpark133;
        Vector2 _bSparkAt133;
        void SlotSpark133(float u)
        {
            if (u < 0 || _bBar == null) return;
            const float life = .45f;
            if (_bSpark133 == null)
            {
                _bSpark133 = new GameObject("slot sparkle").transform; _bSpark133.SetParent(_bBar, false);
                for (int i = 0; i < 6; i++)
                {
                    var sp = Art.Place(_bSpark133, "yeni/win21/Reward/Reveal/Glow/01", Vector2.one * 9 * _bScale, Order + 6);
                    if (sp != null) sp.color = new Color(1, .95f, .6f, 0);
                }
                SlotSparks133++;
            }
            float k = Mathf.Clamp01(u / life);
            for (int i = 0; i < _bSpark133.childCount; i++)
            {
                var sp = _bSpark133.GetChild(i).GetComponent<SpriteRenderer>();
                if (sp == null) continue;
                float ang = i * Mathf.PI * 2 / 6 + .4f, r = (8 + 14 * Ease(k)) * _bScale;
                sp.transform.localPosition = Draw.W(_bSparkAt133 + new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * r);
                sp.transform.localScale = Vector3.one * (1 - .6f * k);
                var c = sp.color; c.a = k >= 1 ? 0 : Mathf.Sin(k * Mathf.PI); sp.color = c;
            }
        }
        public static bool UnlockAnnounce133;
        void TickUnlock126(float now)
        {
            if (!UnlockAnnounce133 || _unlock126 == null || _targets == null || !B) return;
            var b = _unlock126.Value;
            float u = _bSkip ? 99 : now - _started - U126Start;
            if (u < 0) return;
            var from = AtB(195, 590);
            var to = _targets[(int)b].center;
            if (_u126Text == null)
            {
                string name = Texts.BoosterName(b);
                _u126Text = TextView.Create(_content, "unlock126", string.Format(Lang.T("Booster unlocked: {0}!", "Booster açıldı: {0}!"), name),
                    UnlockPt130 * _bScale, Palette.Cream, order: Order + 16).Title3D();
                _u126Text.FitWidth(_screen.x - 40, 12);
                // PM_130 §4: its top 8 pt under the chest bar
                _u126Text.transform.localPosition = Draw.W(AtB(195, BarY + BarHalf130 + UnlockGap130) + new Vector2(0, UnlockPt130 * .6f * _bScale));
                UnlockTextRect130 = new Rect(AtB(195, BarY + BarHalf130 + UnlockGap130) - new Vector2(_u126Text.Width / 2, 0), new Vector2(_u126Text.Width, UnlockPt130 * 1.2f * _bScale));
                // PM_130 §4: it flies behind the buttons (Next, Menu: Order + 9 .. 11)
                _u126Icon = Art.Place(_content, "yeni/win21/Reward/Reveal/Items/" + b.Id(), Vector2.one * 84 * _bScale, Order + 8);
                if (_u126Icon != null) _u126Icon.transform.localPosition = Draw.W(from);
                UiSounds.Request(UiSounds.Kind.Open);
                Haptics.Play(Haptics.Kind.Medium);
            }
            _u126Text.Alpha = Mathf.Clamp01(u / .2f);
            _u126Text.transform.localScale = Vector3.one * Tak(u);
            if (_u126Icon != null)
            {
                float flyAt = U126Grow + U126Hold;
                if (u < flyAt)
                {
                    float g = Mathf.Clamp01(u / U126Grow);
                    _u126Icon.transform.localScale = Base(_u126Icon) * PanelMotion76.OutBack(g, 1.6f);
                    _u126Icon.transform.localPosition = Draw.W(from);
                }
                else if (u < flyAt + U126Fly)
                {
                    float f = (u - flyAt) / U126Fly, e = f * f * (3 - 2 * f);
                    var mid = (from + to) * .5f + new Vector2(60 * _bScale, -40 * _bScale);
                    _u126Icon.transform.localPosition = Draw.W(Vector2.Lerp(Vector2.Lerp(from, mid, e), Vector2.Lerp(mid, to, e), e));
                    _u126Icon.transform.localScale = Base(_u126Icon) * Mathf.Lerp(1, _targets[(int)b].height * .8f / (84 * _bScale), e);
                }
                else if (!_u126Landed)
                {
                    _u126Landed = true;
                    UnityEngine.Object.Destroy(_u126Icon.gameObject); _u126Icon = null;
                    _u126Pop = Art.Place(_content, "yeni/win21/Reward/Reveal/Items/" + b.Id(), _targets[(int)b].size * .8f, Order + 8);
                    if (_u126Pop != null) _u126Pop.transform.localPosition = Draw.W(to);
                    Haptics.Play(Haptics.Kind.Light);
                }
            }
            if (_u126Pop != null)
            {
                float q = Mathf.Clamp01((u - U126Grow - U126Hold - U126Fly) / .35f);
                _u126Pop.transform.localScale = Base(_u126Pop) * (1 + .3f * Mathf.Sin(q * Mathf.PI));
            }
        }

        // ---- PM_83: the chest inside the win screen ---------------------------------------------------------------

        /* Tap it three times (it shakes, light leaks, it opens); the gold flies coin by coin to the counter at the top,
           which ticks up, and the boosters to their slots; then Next and Menu come up and the player goes on. */
        SpriteRenderer _c83Case, _c83Light, _c83Seal;
        TextView _c83Hint, _c83Amount, _c83Counter;
        Vector2 _c83At, _c83Size, _c83CounterAt;
        Rect _c83Rect;
        int _c83Taps, _c83Shown;
        float _c83TapAt = -10, _c83OpenAt = -1, _c83DoneAt = -1;
        bool _c83Done, _c83Claimed;
        float _c83Speed = 1, _c83Clock, _c83Last = -1;   // PM_86 §3: a tap while the rewards fly speeds them up
        TextView _c83Tap;                                 // PM_86 §3: "Tap!" at the bottom, on the first chest
        readonly System.Collections.Generic.List<Flight83> _c83Flights = new System.Collections.Generic.List<Flight83>();
        sealed class Flight83 { public SpriteRenderer R, Pop; public Vector2 To; public Vector2? From; public float At, Fly, Size; public int Coins; public bool Arrived, Tick; public string Key; }
        string ChestArt => _c83.Kind == ChestKind.Count ? "Reward/ChestKont" : "Reward/Chest";
        public bool ChestOpen83 => _c83 == null || _c83Done;
        public bool HasChest83 => _c83 != null;
        public const string CoinKey = "yeni/T50/win/coin";

        void LayoutChest83()
        {
            _c83At = AtB(195, 384); _c83Size = new Vector2(280, 242) * _bScale * _k138;
            _c83Rect = new Rect(_c83At - _c83Size * .62f, _c83Size * 1.24f);
            _c83Case = Layer("chest83", Order + 5); _c83Light = Layer("chest83 light", Order + 6);
            Paint(_c83Case, _c83Taps >= 3 ? ChestArt + "/Open/08" : ChestArt + "/closed", _c83At, _c83Size);
            _c83Seal = null;
            if (_c83.Kind == ChestKind.Count)
            {
                // the Count's seal over the lock
                _c83Seal = Art.Place(_content, "yeni/T50/map/badge_kont", Vector2.one * 66 * _bScale, Order + 7);
                if (_c83Seal != null) _c83Seal.transform.localPosition = Draw.W(_c83At + new Vector2(0, _c83Size.y * .05f));
            }
            string title = _c83.Kind == ChestKind.Count ? Lang.T("The Count's chest!", "Kont'un sandığı!") : Lang.T("A chest!", "Sandık!");
            var name = TextView.Create(_content, "chest name", title, 22 * _bScale, Palette.Cream, order: Order + 10)
                .Heading(_c83.Kind == ChestKind.Count ? Draw.Hex("#7A1418") : Draw.Hex("#153E75"));
            name.transform.localPosition = Draw.W(AtB(195, _hardBonus > 0 ? 262 : 240));
            _c83Hint = TextView.Create(_content, "chest hint", "", 22 * _bScale, Palette.Cream, order: Order + 10).Heading(Draw.Hex("#153E75"));
            _c83Hint.transform.localPosition = Draw.W(AtB(195, RowY - 32));   // PM_133: between the chest and the level's +50 (was on it)
            if (PlayerPrefs.GetInt("rs_c86_tap", 0) == 0)
            {
                _c83Tap = TextView.Create(_content, "chest tap", Lang.T("Tap!", "Dokun!"), 18 * _bScale, Palette.Cream, order: Order + 10).Heading(Draw.Hex("#153E75"));
                _c83Tap.transform.localPosition = Draw.W(_screen.x / 2, BarTop138 > 0 ? Mathf.Min(_screen.y - 128 * _bScale, BarTop138 - MenuGap138 - 12 * _bScale) : _screen.y - 128 * _bScale);   // above the booster bar
            }
            _c83Amount = TextView.Create(_content, "chest amount", "", 26 * _bScale, Palette.Cream, order: Order + 16).Title3D();
            _c83Amount.transform.localPosition = Draw.W(AtB(195, 524));   // where "Tap the chest!" was, clear of the title
            // the gold counter at the top: the coins fly here
            _c83CounterAt = AtB(195, 64);
            // PM_107 §D4: the coin and its count, no box (as the menu's)
            var coin = Art.Place(_content, CoinKey, Vector2.one * 40 * _bScale, Order + 9);
            if (coin != null) coin.transform.localPosition = Draw.W(_c83CounterAt + new Vector2(-54 * _bScale, 0));
            _c83Counter = TextView.Create(_content, "chest counter", Shown83().ToString(), 22 * _bScale, Palette.Cream, order: Order + 10).Heading(Draw.Hex("#0E2244"));
            _c83Counter.transform.localPosition = Draw.W(_c83CounterAt + new Vector2(10 * _bScale, 0));
        }

        int Shown83() => _c83Claimed && !_c83Done ? _save.Coins - _c83.Coins + _c83Shown : _save.Coins;

        void PressChest83(Vector2 point)
        {
            // PM_133 §6.2 (Zeyd: "tık tık tık"): three taps open it: a small shake and sparks, a bigger shake that swells
            // with light leaking, then the lid flies; taps closer than 0.15 s wait their turn (none is lost).
            // PM_133 §6.3: the reward moment's tap (from 0.8 s after the opening) sends the gold to the counter.
            float now = Time.unscaledTime;
            if (_c83Taps >= 3) { Collect133(now); return; }
            if (now - _c83TapAt < TapGap133) { if (_c83Taps + _c83Queue133 < 3) _c83Queue133++; return; }
            Tap133(now);
        }

        public const float TapGap133 = .15f, RewardTapAfter133 = .8f, RewardAuto133 = 2f, RevealAt133 = .4f, RevealGap133 = .22f, VeilAlpha133 = .7f;
        int _c83Queue133;
        public int ChestTaps133 => _c83Taps;
        public Rect ChestRect133 => _c83Rect;

        void Tap133(float now)
        {
            _c83Taps++; _c83TapAt = now;
            PlayerPrefs.SetInt("rs_c86_tap", 1);
            switch (_c83Taps)
            {
                case 1: UiSounds.Request(UiSounds.Kind.Tick); Haptics.Play(Haptics.Kind.Light); Sparks133(4, .6f); break;
                case 2: UiSounds.Request(UiSounds.Kind.Toggle); Haptics.Play(Haptics.Kind.Medium); Sparks133(7, 1f); break;
                default:
                    UiSounds.Request(UiSounds.Kind.Open);
                    Haptics.Play(Haptics.Kind.Heavy); Haptics.PlayLater(Haptics.Kind.Success, .1f);
                    Open133(now);
                    break;
            }
        }

        /* The lid flies: the reward moment (the screen greys, the rewards big in the middle, one by one). */
        void Open133(float now)
        {
            _rmOpenAt133 = now;
            _c83Claimed = _save.ClaimChest83(_level83, _c83);
            if (!_c83Claimed) { _c83Done = true; _c83DoneAt = now; return; }
            _rmItems133.Clear();
            _rmItems133.Add(("yeni/win21/Reward/Reveal/Items/gold", "+" + _c83.Coins, true));
            foreach (var b in _c83.Boosters) _rmItems133.Add(("yeni/win21/Reward/Reveal/Items/" + b.Id(), "+1 " + Texts.BoosterName(b), false));
            // PM_133 §6.1: the booster that opens with the next level comes out of this chest, its opening count
            if (_unlock126.HasValue) _rmItems133.Add(("yeni/win21/Reward/Reveal/Items/" + _unlock126.Value.Id(), "+" + BoosterInventory.BoosterStart + " " + Texts.BoosterName(_unlock126.Value), false));
            BuildReward133();
        }

        /* A tap in the reward moment (or 2 s): 8-12 coins arc to the counter, the boosters shrink away. */
        void Collect133(float now)
        {
            if (_rmOpenAt133 < 0 || _c83Done) return;
            if (_c83OpenAt >= 0) { _c83Clock = Mathf.Max(_c83Clock, LandAll83); UiSounds.Request(UiSounds.Kind.Tick); return; }   // flying: land them all
            if (now - _rmOpenAt133 < RewardTapAfter133) return;   // swallowed: the rewards are still coming in
            _c83OpenAt = now; _c83Clock = 0; _c83Last = now; _rmCollectAt133 = now;
            int n = Mathf.Clamp(_c83.Coins / 10, 8, 12), left = _c83.Coins;
            var from = _rmPileAt133;
            for (int i = 0; i < n; i++)
            {
                int share = i == n - 1 ? left : _c83.Coins / n; left -= share;
                _c83Flights.Add(new Flight83 { Key = CoinKey, From = from, To = _c83CounterAt + new Vector2(-54 * _bScale, 0), At = .05f + i * .07f, Fly = .5f, Coins = share, Size = 46, Tick = true });
            }
            _refresh?.Invoke();   // the bar shows the boosters' new counts
        }

        // ---- PM_133 §6.3: the reward moment ----
        float _rmOpenAt133 = -1, _rmCollectAt133 = -1;
        Vector2 _rmPileAt133;
        ShapeView _rmVeil133;
        readonly System.Collections.Generic.List<(string key, string label, bool gold)> _rmItems133 = new System.Collections.Generic.List<(string, string, bool)>();
        readonly System.Collections.Generic.List<(SpriteRenderer icon, SpriteRenderer glow, TextView label, Vector2 at)> _rmShown133 =
            new System.Collections.Generic.List<(SpriteRenderer, SpriteRenderer, TextView, Vector2)>();
        public bool RewardMoment133 => _rmOpenAt133 >= 0 && !_c83Done;
        /* PM_133_EK §6: the chest bar's share of its alpha: 1, 0 in the reward moment, back with the buttons. */
        float ChestBarShow133(float now) => _rmOpenAt133 < 0 ? 1 : !_c83Done ? 1 - Span(now - _rmOpenAt133, 0, .15f) : Span(now - _c83DoneAt, 0, .35f);
        public float ChestBarAlpha133 { get { var r = _bBar != null ? _bBar.GetComponentInChildren<SpriteRenderer>() : null; return r != null ? r.color.a : -1; } }
        public int RewardItems133 => _rmItems133.Count;

        void BuildReward133()
        {
            _rmVeil133 = ShapeView.Create(_content, "reward veil", _screen + Vector2.one * 40, 0, Order + 14).Fill(Draw.Rgba(28, 30, 40, 1));
            _rmVeil133.transform.localPosition = Draw.W(_screen / 2);
            _rmVeil133.Alpha(0);
            int boosters = _rmItems133.Count - 1;
            _rmPileAt133 = AtB(195, boosters > 0 ? 360 : 410);
            for (int i = 0; i < _rmItems133.Count; i++)
            {
                var (key, label, gold) = _rmItems133[i];
                Vector2 at = gold ? _rmPileAt133 : AtB(195 + (i - 1 - (boosters - 1) * .5f) * 118, 540);
                float size = gold ? 190 : 104;
                var glow = Art.Place(_content, "yeni/win21/Reward/Reveal/Glow/01", Vector2.one * size * 1.5f * _bScale, Order + 15);
                if (glow != null) { glow.transform.localPosition = Draw.W(at); Base(glow); glow.transform.localScale = Vector3.zero; }
                var icon = Art.Place(_content, key, Vector2.one * size * _bScale, Order + 16);
                if (icon != null) { icon.transform.localPosition = Draw.W(at); Base(icon); icon.transform.localScale = Vector3.zero; }
                var text = TextView.Create(_content, "reward " + i, label, (gold ? 40 : 24) * _bScale, Palette.Cream, order: Order + 17).Title3D();
                text.transform.localPosition = Draw.W(at + new Vector2(0, (gold ? 104 : 66) * _bScale));
                text.Alpha = 0;
                _rmShown133.Add((icon, glow, text, at));
            }
        }

        void TickReward133(float now)
        {
            if (_rmOpenAt133 < 0 || _rmVeil133 == null) return;
            float t = now - _rmOpenAt133;
            float veil = _c83Done ? VeilAlpha133 * (1 - Span(now - _c83DoneAt, 0, .3f)) : VeilAlpha133 * Span(t, .15f, .4f);
            _rmVeil133.Alpha(veil);
            // PM_133_EK §6: the chest bar goes as the reward moment starts ("+3 Scissors" stood level with it) and comes
            // back with the buttons
            if (_bBar != null && (!_c83Done || now - _c83DoneAt < .5f)) Fade(_bBar, ChestBarShow133(now));
            float collect = _rmCollectAt133 < 0 ? -1 : now - _rmCollectAt133;
            for (int i = 0; i < _rmShown133.Count; i++)
            {
                var (icon, glow, label, at) = _rmShown133[i];
                float u = t - RevealAt133 - i * RevealGap133;
                float k = u < 0 ? 0 : PanelMotion76.OutBack(Mathf.Clamp01(u / .35f), 1.7f);
                float bob = u > .35f ? .03f * Mathf.Sin((u - .35f) * 5) : 0;
                bool gold = _rmItems133[i].gold;
                // the gold pile stays while its coins leave, then goes; a booster shrinks away
                float away = collect < 0 ? 1 : gold ? 1 - Span(collect, .35f, .7f) : 1 - Span(collect, 0, .3f);
                if (_c83Done) away = 0;
                if (icon != null) icon.transform.localScale = Base(icon) * (k + bob) * away;
                if (glow != null)
                {
                    glow.transform.localScale = Base(glow) * k * away;
                    glow.transform.localRotation = Quaternion.Euler(0, 0, now * 30);
                    glow.color = new Color(1, 1, 1, .8f * away);
                }
                if (label != null) { label.Alpha = Mathf.Clamp01(u / .2f) * away; label.transform.localScale = Vector3.one * Mathf.Max(.01f, k); }
                if (u >= 0 && u < Time.unscaledDeltaTime + .001f) { UiSounds.Request(UiSounds.Kind.Tick); Haptics.Play(Haptics.Kind.Light); }
            }
            float allIn = RevealAt133 + (_rmShown133.Count - 1) * RevealGap133 + .35f;
            if (_rmCollectAt133 < 0 && !_c83Done && t >= allIn + RewardAuto133) Collect133(now);
        }

        // ---- PM_133 §6.2: a few sparks off the chest on a tap ----
        readonly System.Collections.Generic.List<(ShapeView v, Vector2 vel, float born)> _sparks133 = new System.Collections.Generic.List<(ShapeView, Vector2, float)>();
        void Sparks133(int n, float power)
        {
            for (int i = 0; i < n; i++)
            {
                float a = Mathf.Lerp(200, 340, (i + .5f) / n) * Mathf.Deg2Rad;
                var v = ShapeView.Create(_content, "spark", Vector2.one * 9 * _bScale, 1, Order + 8).Radius(4.5f * _bScale).Fill(Draw.Hex("#FFE27A"));
                v.transform.localPosition = Draw.W(_c83At + new Vector2(0, -_c83Size.y * .1f));
                _sparks133.Add((v, new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * Mathf.Lerp(160, 260, (i * 37 % 10) / 10f) * power * _bScale, Time.unscaledTime));
            }
        }
        void TickSparks133(float now)
        {
            for (int i = _sparks133.Count - 1; i >= 0; i--)
            {
                var (v, vel, born) = _sparks133[i];
                float t = now - born;
                if (v == null || t > .5f) { if (v != null) UnityEngine.Object.Destroy(v.gameObject); _sparks133.RemoveAt(i); continue; }
                var at = _c83At + new Vector2(0, -_c83Size.y * .1f) + vel * t + new Vector2(0, 420 * _bScale * t * t);
                v.transform.localPosition = Draw.W(at);
                v.Alpha(1 - t / .5f);
            }
        }

        /* PM_126 §9: the gold's flights (s after the opening tap), and the time that lands every flight. */
        public const float CoinStart83 = .12f, CoinGap83 = .06f, LandAll83 = 30;

        /* PM_126 §9: a button pressed before the chest was opened or its flights landed: open it (the reward is the
           player's), land every flight on the next frame. */
        void FinishChest83()
        {
            if (_c83 == null || _c83Done) return;
            while (_c83Taps < 3) Tap133(Time.unscaledTime);
            if (_c83Done) return;
            if (_c83OpenAt < 0) { _rmOpenAt133 -= RewardTapAfter133; Collect133(Time.unscaledTime); }
            _c83Clock = Mathf.Max(_c83Clock, LandAll83);
        }

        void TickChest83(float now, bool settled)
        {
            if (_c83Case == null) return;
            if (_c83Queue133 > 0 && _c83Taps < 3 && now - _c83TapAt >= TapGap133) { _c83Queue133--; Tap133(now); }
            TickSparks133(now);
            TickReward133(now);
            float age = now - _c83TapAt;
            string key = ChestArt + "/closed", light = null;
            if (_c83Taps > 0 && _c83Taps < 3)
            {
                int frame = Mathf.Min(4, 1 + (int)(age * 14));
                key = age < 4f / 14 ? Frame(ChestArt + "/Shake" + _c83Taps, frame) : ChestArt + "/closed";
                if (_c83Taps == 2) light = Frame(ChestArt + "/Leak", frame);
            }
            else if (_c83Taps >= 3)
            {
                int frame = Mathf.Min(8, 1 + (int)(age * 12)); key = Frame(ChestArt + "/Open", frame);
                if (frame >= 3) light = Frame(ChestArt + "/OpenLight", frame);
            }
            // PM_133 §6.2: the second tap swells the chest (squash and back)
            var size = _c83Size;
            if (_c83Taps == 2 && age < .35f) { float q = Mathf.Sin(age / .35f * Mathf.PI); size = new Vector2(_c83Size.x * (1 + .1f * q), _c83Size.y * (1 - .08f * q)); }
            Paint(_c83Case, key, _c83At, size);
            Paint(_c83Light, light, _c83At, size);
            if (_c83Seal != null) _c83Seal.gameObject.SetActive(_c83Taps < 3);
            if (_c83Hint != null)
            {
                _c83Hint.Text = _c83Taps < 3 ? Lang.T("Tap the chest!", "Sandığa dokun!") : "";
                _c83Hint.Alpha = .75f + .25f * Mathf.Sin(now * 4);
            }
            // idle: the closed chest wobbles a little every 1.6 s
            float w = Mathf.Repeat(now, 1.6f);
            _c83Case.transform.localRotation = _c83Taps == 0 && settled && w < .3f ? Quaternion.Euler(0, 0, 4 * Mathf.Sin(w / .3f * Mathf.PI * 2)) : Quaternion.identity;
            if (_c83Counter != null) _c83Counter.transform.localScale = Vector3.Lerp(_c83Counter.transform.localScale, Vector3.one, .2f);
            if (_c83Tap != null)
            {
                _c83Tap.Alpha = _c83Taps < 3 && !_nextShown ? .6f + .4f * Mathf.Sin(now * 5) : 0;   // PM_126 §9: not under the buttons
                _c83Tap.transform.localScale = Vector3.one * (1 + .06f * Mathf.Sin(now * 5));
            }
            if (_c83OpenAt < 0) return;
            _c83Clock += (now - _c83Last) * _c83Speed; _c83Last = now;
            float t = _c83Clock;
            if (_c83Amount != null)
            {
                string amount = "+" + _c83.Coins;
                if (_c83.Boosters.Length > 0) amount += "  +" + _c83.Boosters.Length + " booster";
                _c83Amount.Text = "";   // PM_133 §6.3: the reward moment shows it, big
                _c83Amount.transform.localScale = Vector3.one * Mathf.Lerp(.6f, 1f, Span(t, .05f, .22f));
            }
            bool all = true;
            foreach (var f in _c83Flights)
            {
                float u = (t - f.At) / f.Fly;
                if (u < 0) { all = false; continue; }
                if (f.R == null && !f.Arrived)
                {
                    f.R = Art.Place(_content, f.Key, Vector2.one * f.Size * _bScale, Order + 18);
                    if (f.R == null) { f.Arrived = true; _c83Shown += f.Coins; continue; }
                }
                if (u < 1)
                {
                    all = false;
                    var from = f.From ?? _c83At + new Vector2(0, -_c83Size.y * .15f);
                    float e = u * u * (3 - 2 * u);
                    var mid = (from + f.To) * .5f + new Vector2((f.Coins > 0 ? -1 : 1) * 70 * _bScale, -60 * _bScale);
                    var p = Vector2.Lerp(Vector2.Lerp(from, mid, e), Vector2.Lerp(mid, f.To, e), e);
                    f.R.transform.localPosition = Draw.W(p);
                    float pop = u < .2f ? Mathf.Lerp(.4f, 1.15f, u / .2f) : Mathf.Lerp(1.15f, f.Coins > 0 ? .8f : .45f, (u - .2f) / .8f);
                    f.R.transform.localScale = Base(f.R) * pop;
                }
                else if (!f.Arrived)
                {
                    f.Arrived = true;
                    if (f.R != null) UnityEngine.Object.Destroy(f.R.gameObject);
                    f.R = null;
                    if (f.Coins > 0)
                    {
                        _c83Shown += f.Coins;
                        if (_c83Counter != null) { _c83Counter.Text = Shown83().ToString(); _c83Counter.transform.localScale = Vector3.one * 1.3f; }
                        Haptics.Play(Haptics.Kind.Light);
                        if (f.Tick) UiSounds.Request(UiSounds.Kind.Tick);   // PM_133 §6.3: the counter ticks up
                    }
                    else
                    {
                        f.Pop = Art.Place(_content, f.Key, Vector2.one * 70 * _bScale, Order + 18);
                        if (f.Pop != null) f.Pop.transform.localPosition = Draw.W(f.To);
                        _refresh?.Invoke();   // the bar shows the new count
                        Haptics.Play(Haptics.Kind.Medium);
                    }
                }
                if (f.Pop != null)
                {
                    float q = (t - f.At - f.Fly) / .5f;
                    if (q >= 1) { UnityEngine.Object.Destroy(f.Pop.gameObject); f.Pop = null; }
                    else f.Pop.transform.localScale = Base(f.Pop) * (1 + .3f * Mathf.Sin(Mathf.Clamp01(q) * Mathf.PI)) * (1 - .3f * Mathf.Clamp01(q));
                }
            }
            if (all && t > .3f && !_c83Done)
            {
                _c83Done = true; _c83DoneAt = now;
                if (_c83Counter != null) _c83Counter.Text = _save.Coins.ToString();
            }
            if (_c83Done && _bButtons != null && !_buttonsUp126)   // PM_126 §9: up on their beats already: no second fade
            {
                float k = Span(now - _c83DoneAt, 0, .35f);
                foreach (var g in new[] { _bButtons, _bMenuGroup })
                {
                    if (g == null) continue;
                    Fade(g, Ease(k)); g.localScale = Vector3.one;
                    g.localPosition = Draw.W(0, 36 * _bScale * (1 - PanelMotion76.OutBack(k, 1.25f)));
                }
                _nextShown = _menuShown = k > 0;
            }
        }

    }
}
