using System.Collections.Generic;
using UnityEngine;

namespace ReverseSolver.Presentation
{
    public sealed class ChainRope : MonoBehaviour
    {
        readonly List<SpriteRenderer> _links = new List<SpriteRenderer>();
        readonly Transform[] _anchors = new Transform[2];
        Transform _piece;
        Vector3 _a, _b;
        RopeSim _sim;
        float _cell, _brokenAt = -1;
        int _order, _anchorOrder;
        readonly List<SpriteRenderer> _rims = new List<SpriteRenderer>();
        readonly List<SpriteRenderer> _anchorRims = new List<SpriteRenderer>();

        /* PM_116 (Zeyd: the teal chain fades into a dark picture now that the pieces keep the picture's own colours,
           the default): the teal chain's links and anchors each get a thin light rim, their own shape in one light
           colour (Resources/Shaders/ChainRim) a little larger behind them: RimLink116 a link (its 53 px of 64 tall:
           about 1 pt a side on a 48 pt cell), RimAnchor116 an anchor. The sprites and their colours as they are; the
           rims follow their link (child), its order and its fade. &renk=0 / yavas: none, as before. */
        public const float RimLink116 = 1.23f, RimAnchor116 = 1.11f;
        static Material _rimMaterial;
        static Material RimMaterial()
        {
            if (_rimMaterial != null) return _rimMaterial;
            var shader = Resources.Load<Shader>("Shaders/ChainRim");
            return shader == null ? null : _rimMaterial = new Material(shader) { hideFlags = HideFlags.HideAndDontSave };
        }

        void AddRim(SpriteRenderer of, float grow, int order, bool anchor = false)
        {
            var m = RimMaterial();
            if (m == null || of == null) return;
            var r = new GameObject("rim").AddComponent<SpriteRenderer>();
            r.transform.SetParent(of.transform, false);
            r.transform.localScale = new Vector3(grow, grow, 1);
            r.sprite = of.sprite;
            r.sharedMaterial = m;
            r.sortingOrder = order;
            (anchor ? _anchorRims : _rims).Add(r);
        }

        /* PM_133 §5.1 (Zeyd: the disk covered the socket above it): the anchor's art (224 px: the shackle on top, the
           disk under it, the drawn part's middle 30.5 px over the canvas's) sits with its drawn part on the cell's
           centre, 15 % smaller (ChainTuning.AnchorScale 1.6 -> 1.36); the rope's ends move with it. Drawn part:
           0.60 x 0.44 of a cell, inside the cell's safe area (+-0.37: a socket reaches 0.10 in from each edge); the
           disk 0.43 of a cell (>= 0.36). */
        public const float AnchorArt133 = 224, AnchorDrawnMid133 = 30.5f, AnchorDrawnH133 = 158, AnchorDrawnW133 = 114;
        public static float AnchorSize133 => .63f * ChainTuning.AnchorScale;   // of a cell, the canvas
        public static float AnchorDrop133 => AnchorDrawnMid133 / AnchorArt133 * AnchorSize133;   // of a cell, down

        /* PM_133_EK §5: the links' order and the anchors' own (the board: the links under every piece not in the chain,
           the anchors over them all); -1: the anchors just over the links, as before. */
        public void Init(Vector2 a, Vector2 b, float cell, int colour, int order, Vector2 min, Vector2 max, int anchorOrder = -1)
        {
            if (anchorOrder < 0) anchorOrder = order + 2;
            _anchorOrder = anchorOrder;
            RestLink139 = order; RestAnchor139 = anchorOrder;   // PM_139: where the rope goes back after a lift
            var drop = new Vector2(0, AnchorDrop133 * cell);   // layout is y-down
            a += drop; b += drop;
            _piece = transform.parent; _a = Draw.W(a); _b = Draw.W(b);
            _cell = cell; _order = order;
            Vector2 start = _piece.TransformPoint(_a), end = _piece.TransformPoint(_b);
            _sim = new RopeSim(start, end, cell, min, max);
            string[] names = { "altin", "turkuaz", "mor", "mercan", "yesil" };
            var tint = Palette.C(Draw.Hex(colour == 4 ? "#7fd67a" : ChainView.Tints[colour]));
            bool rim = Art.T54 && colour == 1 && Dive75.Color116 == 'c';   // PM_116: the teal chain
            for (int i = 0; i < 2; i++)
            {
                var anchor = Art.Place(transform, (Art.T54 ? "obstacles_v3/chain/" : "") + "chain-anchor-" + names[colour],
                    Vector2.one * cell * .63f * ChainTuning.AnchorScale, anchorOrder);
                if (anchor != null) _anchors[i] = anchor.transform;
                if (rim) AddRim(anchor, RimAnchor116, anchorOrder - 1, true);   // over the links, under the anchor
            }
            float spacing = Art.T54 ? (Vector2.Distance(a, b) <= 2 * cell ? .30f : .434f * .86f)
                : (Vector2.Distance(a, b) <= 2 * cell ? .28f : .22f * 1.6f);
            int count = Mathf.Max(4, Mathf.RoundToInt(_sim.Length / (cell * spacing)));
            for (int i = 0; i < count; i++)
            {
                float height = cell * .217f * (Art.T54 ? 1 : 1.6f) * ChainTuning.LinkScale;
                var link = Art.Place(transform, Art.T54 ? "obstacles_v3/chain/chain-link-" + names[colour] : "chain-link",
                    new Vector2(height * 128 / (Art.T54 ? 64 : 96), height), order);
                if (link == null) continue;
                if (!Art.T54) link.color = tint;
                _links.Add(link);
                if (rim) AddRim(link, RimLink116, order - 1);   // under every link
            }
            Layout();
        }

        void LateUpdate() => Advance139(Time.unscaledDeltaTime);

        /* One frame of the rope (LateUpdate; the tests step it by hand). */
        public void Advance139(float dt)
        {
            if (_sim == null) return;
            bool broken = _brokenAt >= 0;
            float age = broken ? Time.unscaledTime - _brokenAt : 0;
            if (age >= ChainTuning.BreakLife) { Destroy(gameObject); return; }
            if (broken && age >= ChainTuning.Hang) _sim.Release();
            Vector2 a = broken ? _sim[0] : _endA != null ? (Vector2)_endA.position : (Vector2)_piece.TransformPoint(_a);
            Vector2 b = broken ? _sim[_sim.Count - 1] : _endB != null ? (Vector2)_endB.position : (Vector2)_piece.TransformPoint(_b);
            _sim.Advance(dt, a, b);
            Measure(dt);
            Layout();
            if (!broken)
            {
                if (Fade != _tinted) { _tinted = Fade; Tint(Fade); }
                Thin136();   // PM_136 §2
                return;
            }
            Tint(1 - Mathf.InverseLerp(ChainTuning.Hang, ChainTuning.BreakLife, age));
        }

        /* PM_131 tur 5 (the chain's little scene: its pieces faded, the rope stayed whole under the caption): the
           rope's alpha while it holds. */
        public float Fade = 1;
        float _tinted = 1;

        void Tint(float alpha)
        {
            for (int i = 0; i < _links.Count; i++)
            {
                var c = _links[i].color; c.a = alpha; _links[i].color = c;
            }
            for (int i = 0; i < _rims.Count; i++) { var c = _rims[i].color; c.a = alpha; _rims[i].color = c; }
            for (int i = 0; i < 2; i++)
                if (_anchors[i] != null)
                {
                    var r = _anchors[i].GetComponent<SpriteRenderer>();
                    var c = r.color; c.a = alpha; r.color = c;
                }
        }

        /* PM_105: how fast the chain moves (cells/s, the mean of its links' speeds this frame): the rattle follows it. */
        public float Motion { get; private set; }
        Vector2[] _was;
        void Measure(float dt)
        {
            if (_was == null || _was.Length != _sim.Count) { _was = new Vector2[_sim.Count]; for (int i = 0; i < _was.Length; i++) _was[i] = _sim[i]; Motion = 0; return; }
            float sum = 0;
            for (int i = 0; i < _was.Length; i++) { sum += Vector2.Distance(_sim[i], _was[i]); _was[i] = _sim[i]; }
            Motion = dt > 1e-4f && _cell > 0 && _brokenAt < 0 ? sum / _was.Length / dt / _cell : 0;
        }

        void Layout()
        {
            bool broken = _brokenAt >= 0;
            for (int i = 0; i < _links.Count; i++)
            {
                float node;
                if (broken)
                {
                    int half = _links.Count / 2, cut = (_sim.Count - 1) / 2;
                    node = i < half ? (i + .5f) / half * cut
                        : cut + 1 + (i - half + .5f) / (_links.Count - half) * (_sim.Count - cut - 2);
                }
                else node = (i + .5f) / _links.Count * (_sim.Count - 1);
                int index = Mathf.Min(_sim.Count - 2, Mathf.FloorToInt(node));
                Vector2 direction = _sim[index + 1] - _sim[index];
                var link = _links[i].transform;
                link.position = Vector2.Lerp(_sim[index], _sim[index + 1], node - index);
                link.rotation = Quaternion.Euler(0, 0, Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg);
            }
            for (int i = 0; i < 2; i++)
                if (_anchors[i] != null)
                {
                    _anchors[i].position = _sim[i == 0 ? 0 : _sim.Count - 1];
                    _anchors[i].rotation = Quaternion.identity;
                }
        }

        /* PM_127 §3.1 (the chain lesson's little scene): the two ends follow two transforms of their own (the scene's two
           separate pieces) instead of one piece: the chain stretches when one end pulls away. */
        Transform _endA, _endB;
        public void Follow(Transform a, Transform b) { _endA = a; _endB = b; }

        /* PM_136 §2 (PM_133_EK2 2, the PM's (c)): the rope stays over the pieces, but where a link lies over the tab of a
           piece not in this chain it thins (55 % of its height) and goes half see-through, so that tab's outline stays in
           sight; the links near either end stay whole (the ends and the chained pieces' stretch fully seen). &zincirince=0:
           off. */
        public int Piece136 = -1;
        public System.Func<List<(Vector2 at, float r, int owner)>> Tabs136;
        // PM_137 §3 (the tab under the chain a little clearer): 42 % of its height, 30 % seen (was 55 % / 45 %), from a
        // little further off the tab (6 % of a cell -> 10 %)
        public const float ThinHeight136 = .42f, ThinAlpha136 = .3f, ThinReach137 = .1f;
        /* PM_139 §1 (Zeyd, level 10: the long chain was cut wherever it crossed a tab): the chain is one unbroken line from
           anchor to anchor again; no link thins, fades or hides. PM_136/137's thin links only with &zincirince=1, PM_138's
           hidden ones with &zincirince=1&tokmak138=1 (the report's before frames). */
        public static bool ThinOn136 => Host.Current != null && Host.Current.Query("zincirince") == "1";
        public static bool Behind138 => Host.Current != null && Host.Current.Query("tokmak138") == "1";
        float[] _thin136;
        Vector3[] _linkScale136;
        public int ThinLinks136 { get; private set; }

        void Thin136()
        {
            if (Tabs136 == null || _brokenAt >= 0 || !ThinOn136) return;
            if (_thin136 == null || _thin136.Length != _links.Count)
            {
                _thin136 = new float[_links.Count]; _linkScale136 = new Vector3[_links.Count];
                for (int i = 0; i < _links.Count; i++) _linkScale136[i] = _links[i].transform.localScale;
            }
            var tabs = Tabs136();
            Vector2 a = _sim[0], b = _sim[_sim.Count - 1];
            float keep = _cell * .45f * _piece.lossyScale.x, half = _cell * ThinReach137 * _piece.lossyScale.x;
            float step = Mathf.Min(1, Time.unscaledDeltaTime * 8);
            int thin = 0;
            bool behind = Behind138;
            for (int i = 0; i < _links.Count; i++)
            {
                Vector2 at = _links[i].transform.position;
                bool over = false;
                if (Vector2.Distance(at, a) > keep && Vector2.Distance(at, b) > keep)
                    foreach (var t in tabs)
                        if (t.owner != Piece136 && (at - t.at).sqrMagnitude < (t.r + half) * (t.r + half)) { over = true; break; }
                _thin136[i] = Mathf.MoveTowards(_thin136[i], over ? 1 : 0, step);
                if (_thin136[i] > .5f) thin++;
                var s = _linkScale136[i];
                _links[i].transform.localScale = behind ? s : new Vector3(s.x, s.y * Mathf.Lerp(1, ThinHeight136, _thin136[i]), s.z);
                float alpha = _tinted * Mathf.Lerp(1, behind ? 0 : ThinAlpha136, _thin136[i]);
                var c = _links[i].color; c.a = alpha; _links[i].color = c;
                foreach (Transform child in _links[i].transform)
                    if (child.TryGetComponent<SpriteRenderer>(out var rim)) { var rc = rim.color; rc.a = alpha; rim.color = rc; }
            }
            ThinLinks136 = thin;
        }

        public int LinkOrder => _order;
        public int AnchorOrder => _anchorOrder;
        public int RestLink139 { get; private set; }
        public int RestAnchor139 { get; private set; }
        /* PM_139 tests: the rope's links, anchors and its path now. */
        public IReadOnlyList<SpriteRenderer> Links139 => _links;
        public IReadOnlyList<SpriteRenderer> Rims139 => _rims;
        public Transform Anchor139(int i) => _anchors[i];
        public int Nodes139 => _sim == null ? 0 : _sim.Count;
        public Vector2 Node139(int i) => _sim[i];

        /* The links' order and the anchors' (-1: just over the links). */
        public void SetOrder(int order, int anchorOrder = -1)
        {
            if (anchorOrder < 0) anchorOrder = order + 2;
            // PM_139: where they belong, not by a difference (a piece's SortingOrder moves every sprite under it, the
            // rope's too, so a difference from the last call put a lifted rope over every mark)
            for (int i = 0; i < _links.Count; i++) _links[i].sortingOrder = order;
            for (int i = 0; i < _rims.Count; i++) _rims[i].sortingOrder = order - 1;
            for (int i = 0; i < 2; i++)
                if (_anchors[i] != null) _anchors[i].GetComponent<SpriteRenderer>().sortingOrder = anchorOrder;
            for (int i = 0; i < _anchorRims.Count; i++) _anchorRims[i].sortingOrder = anchorOrder - 1;
            _order = order; _anchorOrder = anchorOrder;
        }

        public void Kick()
        {
            if (_brokenAt >= 0) return;
            Vector2 d = _sim[_sim.Count - 1] - _sim[0];
            _sim.Kick(new Vector2(-d.y, d.x).normalized * (_cell * ChainTuning.Kick));
        }

        public void Break(Transform board)
        {
            if (_brokenAt >= 0) return;
            transform.SetParent(board, true);
            _brokenAt = Time.unscaledTime;
            _sim.Split();
            _sim.Kick(Vector2.down * (_cell * ChainTuning.Kick));
        }
    }
}
