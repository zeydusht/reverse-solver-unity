using TMPro;
using UnityEngine;

namespace ReverseSolver.Presentation
{
    /* World-space TextMeshPro sized in points, matching the web game's CSS
       font sizes. Text is centred on the transform unless aligned otherwise. */
    [RequireComponent(typeof(TextMeshPro))]
    public sealed class TextView : MonoBehaviour
    {
        /* TextMeshPro (3D) draws fontSize 10 one world unit tall; our unit is a point. */
        public const float PointToFontSize = 10f;

        TextMeshPro _t;

        /* Another font (counter digits, PM_MESAJ_12); the weight is in the font itself. */
        public TextView Font(TMP_FontAsset font)
        {
            if (font == null) return this;
            _t.font = font;
            _t.fontStyle = FontStyles.Normal;
            Cover131();
            return this;
        }

        /* PM_131 §3 (Zeyd: "Türkçe harfler garip, Ücretsiz'in Ü'sü bozuk"; "bütün harfler aynı fontta"): Fredoka has no
           Ğ ğ İ Ş ş and Lilita/Counter no Turkish letter at all, so TMP drew those few letters from its default font
           (Liberation Sans) in the middle of a word. Body text is Baloo 2 ExtraBold now (its atlas has every Turkish
           letter); a text whose letters its own font lacks goes over to Baloo whole: one text, one font. With &qa=1 a
           letter missing even there is logged ("[qa-font]"). */
        public static TMP_FontAsset BodyFont => HeadingFont;
        /* PM_131 §1's font test: whether the body font draws every letter of text itself (no fallback); missing: the rest. */
        public static bool Covers131(string text, out string missing)
        {
            missing = "";
            if (BodyFont == null) { missing = "(no font)"; return false; }
            if (BodyFont.HasCharacters(text, out uint[] miss, false, false)) return true;
            var sb = new System.Text.StringBuilder();
            if (miss != null) foreach (uint u in miss) sb.Append(char.ConvertFromUtf32((int)u));
            missing = sb.ToString();
            return false;
        }
        public static bool SameBodyFont131 => BodyFont != null && BodyFont == HeadingFont;
        public static bool QaFont;
        static readonly System.Collections.Generic.HashSet<string> _fontSaid = new System.Collections.Generic.HashSet<string>();
        static uint[] _missing;

        static string Letters(string text)
        {
            if (string.IsNullOrEmpty(text)) return "";
            var sb = new System.Text.StringBuilder(text.Length);
            bool tag = false;
            foreach (char ch in text)
            {
                if (ch == '<') { tag = true; continue; }
                if (tag) { if (ch == '>') tag = false; continue; }
                if (char.IsWhiteSpace(ch) || ch == (char)0x200B) continue;
                sb.Append(ch);
            }
            return sb.ToString();
        }

        void Cover131()
        {
            if (_t == null || _t.font == null || !Art.On) return;
            string letters = Letters(_t.text);
            if (letters.Length == 0) return;
            var body = BodyFont;
            bool hasLetter = false;
            foreach (char ch in letters) if (char.IsLetter(ch)) { hasLetter = true; break; }
            // one font for every letter (Codex plan 6): only digit-only counters keep Lilita's look
            if ((body == null || _t.font == body || !hasLetter) && _t.font.HasCharacters(letters, out _missing, false, false)) return;
            if (body != null && _t.font != body)
            {
                var outline = (_outlineW, _outlineC);
                _t.font = body;
                _t.fontStyle = FontStyles.Normal;
                if (outline._outlineW > 0) { _t.outlineWidth = outline._outlineW; _t.outlineColor = outline._outlineC; }
                if (_t.font.HasCharacters(letters, out _missing, false, false)) return;
            }
            if (!QaFont) return;
            var miss = new System.Text.StringBuilder(); if (_missing != null) foreach (uint u in _missing) miss.Append(char.ConvertFromUtf32((int)u));
            if (_fontSaid.Add(_t.font.name + "|" + miss)) Debug.Log($"[qa-font] {_t.font.name} \"{miss}\" in \"{_t.text}\"");
        }

        /* A soft drop shadow under the glyphs (TMP underlay), offset in points downwards. */
        public TextView Shadow(Vector4 color, float down)
        {
            var m = _t.fontMaterial;
            m.EnableKeyword("UNDERLAY_ON");
            m.SetColor("_UnderlayColor", new Color(color.x, color.y, color.z, color.w));
            m.SetFloat("_UnderlayOffsetY", -down * .4f);
            m.SetFloat("_UnderlaySoftness", .15f);
            return this;
        }

        /* A dark outline around the glyphs (counters on obstacle art, PM_MESAJ_11). */
        public TextView Outline(Vector4 color, float width)
        {
            _t.outlineWidth = width;
            _t.outlineColor = new Color(color.x, color.y, color.z, color.w);
            _outlineW = width; _outlineC = _t.outlineColor;
            return this;
        }
        float _outlineW; Color32 _outlineC;
        Vector4 _color;

        public static readonly Vector4 OnGreen = Draw.Hex("#1E4D05"), OnTeal = Draw.Hex("#0B2A36");
        static TMP_FontAsset _title;
        /* PM_131 §3: menu banners in the one body font too (Nunito Black before; "bütün harfler aynı fontta"). */
        public static TMP_FontAsset TitleFont => _title != null ? _title : (_title = HeadingFont ?? Resources.Load<TMP_FontAsset>("Fonts/Title"));

        static TMP_FontAsset _heading;
        public static TMP_FontAsset HeadingFont => _heading != null ? _heading : (_heading = Resources.Load<TMP_FontAsset>("Fonts/Baloo"));
        public static readonly Vector4 RimGreen = Draw.Hex("#385018"), RimTeal = Draw.Hex("#0B3E47"), RimRed = Draw.Hex("#5A1414");

        /* PM_MESAJ_42: card titles and buttons, one style everywhere (font_demo_PM.png, row 3): Baloo 2 ExtraBold,
           #FCFADE -> #F0E6A6 down the glyphs, a thin rim in the button's dark tone (~6 % of the height) and a hard
           shadow of the same colour ~9 % below. */
        public TextView Heading(Vector4 rim)
        {
            if (HeadingFont == null) return Banner(rim);
            Font(HeadingFont);
            Color = Vector4.one;
            _t.enableVertexGradient = true;
            Color32 top = new Color32(0xFC, 0xFA, 0xDE, 255), bottom = new Color32(0xF0, 0xE6, 0xA6, 255);
            _t.colorGradient = new VertexGradient(top, top, bottom, bottom);
            // PM_76: one shared material per look (a material per text made each panel's first frame slow)
            Shared("heading", rim, .24f, rim, -.55f);
            return this;
        }

        /* PM_76: the heading looks as shared materials, keyed by font and the look's values. */
        static readonly System.Collections.Generic.Dictionary<string, Material> _looks = new System.Collections.Generic.Dictionary<string, Material>();
        void Shared(string look, Vector4 rim, float outline, Vector4 under, float underY)
        {
            string C(Vector4 c) => $"{Mathf.RoundToInt(c.x * 255)},{Mathf.RoundToInt(c.y * 255)},{Mathf.RoundToInt(c.z * 255)},{Mathf.RoundToInt(c.w * 255)}";
            string key = $"{look}|{_t.font.name}|{C(rim)}|{outline}|{C(under)}|{underY}";
            if (!_looks.TryGetValue(key, out var m) || m == null)
            {
                m = new Material(_t.font.material) { name = "TMP " + look };
                m.SetFloat(ShaderUtilities.ID_FaceDilate, .2f);   // the rim straddles the edge: keep the face full
                m.SetFloat(ShaderUtilities.ID_OutlineWidth, outline);
                m.SetColor(ShaderUtilities.ID_OutlineColor, new Color(rim.x, rim.y, rim.z, rim.w));
                m.EnableKeyword("UNDERLAY_ON");
                m.SetColor("_UnderlayColor", new Color(under.x, under.y, under.z, 1));
                m.SetFloat("_UnderlayOffsetY", underY);
                m.SetFloat("_UnderlayDilate", .44f);
                m.SetFloat("_UnderlaySoftness", 0f);
                _looks[key] = m;
            }
            _t.fontSharedMaterial = m;
            _t.UpdateMeshPadding();
        }

        /* Tutorial instruction over the veil: Baloo heading in the p21/p22 game (PM_65), the old banner elsewhere. */
        public TextView Instruction() => Art.P21Gameplay ? Heading(RimTeal) : Banner(OnTeal);

        /* PM_65: approved title style without a ribbon: cream fill, blue rim, a gold "thickness" below. */
        public TextView Title3D()
        {
            Heading(Draw.Hex("#234670"));
            if (HeadingFont == null) return this;
            // on a cream panel the blue rim carries the letters; a gold "thickness" below (shared, PM_76)
            Shared("title3d", Draw.Hex("#234670"), .34f, new Vector4(.78f, .55f, .16f, 1), -.7f);
            return this;
        }

        /* PM_MESAJ_27 A3: menu banners in Nunito Black, cream-to-yellow fill, thick dark outline, soft shadow below. */
        public TextView Banner(Vector4 outline)
        {
            Font(TitleFont);
            Color = Vector4.one;
            _t.enableVertexGradient = true;
            Color32 top = new Color32(255, 255, 255, 255), bottom = new Color32(255, 241, 176, 255);
            _t.colorGradient = new VertexGradient(top, top, bottom, bottom);
            Outline(outline, .3f);
            var m = _t.fontMaterial;
            m.SetFloat(ShaderUtilities.ID_FaceDilate, .28f);   // the outline straddles the edge: grow the face so it stays full
            m.EnableKeyword("UNDERLAY_ON");
            m.SetColor("_UnderlayColor", new Color(0, 0, 0, .5f));
            m.SetFloat("_UnderlayOffsetY", -.6f);
            m.SetFloat("_UnderlayDilate", .3f);
            m.SetFloat("_UnderlaySoftness", .1f);
            _t.UpdateMeshPadding();
            return this;
        }

        public static TextView Create(Transform parent, string name, string text, float sizePt, Vector4 color,
                                      bool bold = true, TextAlignmentOptions align = TextAlignmentOptions.Center, int order = 0)
        {
            var v = Draw.Child<TextView>(parent, name);
            v._t = v.GetComponent<TextMeshPro>();
            // PM_131 §3: body text in Baloo 2 ExtraBold (every Turkish letter in its own atlas; Fredoka lacked Ğ ğ İ Ş ş);
            // digits / English labels set Lilita themselves. The weight is the font's own: no faux bold over it.
            bool body = Art.On && BodyFont != null;
            if (body) v._t.font = BodyFont;
            v._t.textWrappingMode = TextWrappingModes.NoWrap;
            v._t.overflowMode = TextOverflowModes.Overflow;
            v._t.alignment = align;
            v._t.fontStyle = bold && !body ? FontStyles.Bold : FontStyles.Normal;
            v._t.fontSize = sizePt * PointToFontSize;
            v._t.rectTransform.sizeDelta = new Vector2(10, 2);
            v.SortingOrder = order;
            v._color = color;
            v.Alpha = 1;
            v.Text = text;
            return v;
        }

        public string Text { get => _t.text; set { if (_t.text != value) { _t.text = value; Cover131(); } } }

        public Vector4 Color { get => _color; set { _color = value; Alpha = _alphaMul; } }

        float _alphaMul = 1;
        public float Alpha
        {
            get => _alphaMul;
            set
            {
                _alphaMul = value;
                // TMP colours are sRGB-authored like everything else here
                _t.color = new Color(_color.x, _color.y, _color.z, _color.w * value);
            }
        }

        public float SizePt { set => _t.fontSize = value * PointToFontSize; }

        public int SortingOrder
        {
            get => _t.sortingOrder;
            set => _t.sortingOrder = value;
        }

        /* Width of the laid-out text in points. */
        public float Width => _t.GetPreferredValues().x;
        /* Height of the laid-out text in points (PM_130: the two-line balloon). */
        public float Height => _t.GetPreferredValues().y;

        /* Fit profile names without wrapping, then shorten at the minimum size. */
        public TextView FitWidth(float widthPt, float minSizePt)
        {
            // PM_76: one proportional step first (width follows the size), then the 1 pt steps only for the last bit
            float w0 = Width;
            if (w0 > widthPt && w0 > 0)
                _t.fontSize = Mathf.Max(minSizePt * PointToFontSize, Mathf.Floor(_t.fontSize * widthPt / w0 / PointToFontSize) * PointToFontSize);
            while (Width > widthPt && _t.fontSize > minSizePt * PointToFontSize)
                _t.fontSize = Mathf.Max(minSizePt * PointToFontSize, _t.fontSize - PointToFontSize);
            if (Width <= widthPt) return this;
            string full = Text;
            var starts = System.Globalization.StringInfo.ParseCombiningCharacters(full);
            for (int i = starts.Length - 1; i >= 0; i--)
            {
                Text = full.Substring(0, starts[i]) + "…";
                if (Width <= widthPt) break;
            }
            return this;
        }
    }
}
