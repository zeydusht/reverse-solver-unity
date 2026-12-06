using System.Collections.Generic;
using UnityEngine;

namespace ReverseSolver.Presentation
{
    /* PM_133 §4: the bomb's blast, readable: at 0 the bomb's piece flashes red three times (0.45 s), then it cracks
       into 8 shards that fly off with a little gravity and spin (0.5 s), with a short puff of smoke and a small flash
       under them (never an orange disc alone). The time is given (Show): the real game plays it once (Play), the
       bomb lesson's little scene drives it in its loop. Only graphics. */
    public sealed class Blast133 : MonoBehaviour
    {
        public const float FlashFor = .45f, ShardsFor = .5f, SmokeFor = .6f, Total = FlashFor + SmokeFor;
        public const int Shards = 8;
        static readonly Vector4 Red = Draw.Hex("#ff3b30");

        PieceView _piece;
        Transform _badge;
        Vector2 _center;
        float _cell, _born = -1;
        bool _own;   // played once by itself (the real game), else driven
        readonly List<ShapeView> _shards = new List<ShapeView>(), _smoke = new List<ShapeView>();
        readonly List<Vector3> _shardKin = new List<Vector3>();   // angle, speed, spin
        ShapeView _flash;
        public static int Played { get; private set; }   // &qa=1

        /* Built once; `center` in the parent's layout points (y down), where the piece's middle is. */
        public static Blast133 Create(Transform parent, PieceView piece, Transform badge, Vector2 center, float cell, int order)
        {
            var v = new GameObject("PM133 blast").AddComponent<Blast133>();
            v.transform.SetParent(parent, false);
            v._piece = piece; v._badge = badge; v._center = center; v._cell = cell;
            var tan = Draw.Hex("#E9C98F"); var brown = Draw.Hex("#4A2C14"); var dark = Draw.Hex("#B98A4E");
            for (int i = 0; i < Shards; i++)
            {
                float k = Hash(i, 1), w = cell * Mathf.Lerp(.16f, .3f, k), h = w * Mathf.Lerp(.55f, .9f, Hash(i, 2));
                var s = ShapeView.Create(v.transform, "shard " + i, new Vector2(w, h), 2, order + 2).Radius(Mathf.Min(w, h) * .18f)
                    .Fill(i % 3 == 2 ? dark : tan).Stroke(brown, Mathf.Max(1.5f, cell * .03f));
                s.Alpha(0);
                v._shards.Add(s);
                float angle = (i + .35f * Hash(i, 3)) / Shards * 2 * Mathf.PI - Mathf.PI / 2;
                v._shardKin.Add(new Vector3(angle, cell * Mathf.Lerp(2.6f, 4.4f, Hash(i, 4)), Mathf.Lerp(-540, 540, Hash(i, 5))));
            }
            for (int i = 0; i < 4; i++)
            {
                var p = ShapeView.Create(v.transform, "smoke " + i, Vector2.one * cell * 1.3f, 2, order + 1).Radius(cell * .65f)
                    .Fill(Draw.Rgba(90, 84, 80, 1));
                p.Alpha(0);
                v._smoke.Add(p);
            }
            v._flash = ShapeView.Create(v.transform, "flash", Vector2.one * cell * 1.2f, 2, order).Radius(cell * .6f).Fill(Draw.Rgba(255, 196, 90, 1));
            v._flash.Alpha(0);
            v.Show(-1);
            return v;
        }

        /* The real game: once, from now; the piece stays gone. */
        public static Blast133 Play(Transform parent, PieceView piece, Transform badge, Vector2 center, float cell, int order)
        {
            var v = Create(parent, piece, badge, center, cell, order);
            v._own = true; v._born = Time.unscaledTime;
            Played++;
            return v;
        }

        void Update()
        {
            if (!_own) return;
            float t = Time.unscaledTime - _born;
            Show(t);
            if (t > Total + .1f) { enabled = false; Destroy(gameObject, .05f); }
        }

        /* t: seconds from the fuse's 0 (below 0: nothing yet, the piece whole). */
        public void Show(float t)
        {
            // 1. three red flashes on the piece
            if (_piece != null)
            {
                if (t < 0) { _piece.SetGlow(Vector4.zero, 0); _piece.SetAlpha(1); }
                else if (t < FlashFor) { float f = Mathf.Abs(Mathf.Sin(t / FlashFor * 3 * Mathf.PI)); _piece.SetGlow(Red, f); _piece.SetAlpha(1); }
                else { _piece.SetGlow(Vector4.zero, 0); _piece.SetAlpha(0); }
            }
            if (_badge != null) _badge.gameObject.SetActive(t < FlashFor);
            // 2. the shards, the smoke and a small flash under them
            float b = t - FlashFor;
            for (int i = 0; i < _shards.Count; i++)
            {
                var s = _shards[i];
                if (b < 0 || b > ShardsFor) { s.Alpha(0); continue; }
                var kin = _shardKin[i];
                var dir = new Vector2(Mathf.Cos(kin.x), Mathf.Sin(kin.x));
                var at = _center + dir * _cell * .3f + dir * kin.y * b + new Vector2(0, 9f * _cell * b * b);   // y down: it falls
                s.transform.localPosition = Draw.W(at);
                s.transform.localRotation = Quaternion.Euler(0, 0, kin.z * b + i * 40);
                s.Alpha(b < ShardsFor * .6f ? 1 : 1 - (b - ShardsFor * .6f) / (ShardsFor * .4f));
            }
            for (int i = 0; i < _smoke.Count; i++)
            {
                var p = _smoke[i];
                float a = b - i * .04f;
                if (a < 0 || a > SmokeFor) { p.Alpha(0); continue; }
                float k = a / SmokeFor;
                var off = new Vector2(Mathf.Cos(i * 1.9f), Mathf.Sin(i * 1.9f)) * _cell * (.15f + .35f * k) + new Vector2(0, -.3f * _cell * k);
                p.transform.localPosition = Draw.W(_center + off);
                p.transform.localScale = Vector3.one * Mathf.Lerp(.35f, 1.1f, Mathf.Sqrt(k));
                p.Alpha(.55f * (1 - k));
            }
            if (_flash != null)
            {
                bool on = b >= 0 && b < .16f;
                _flash.Alpha(on ? .9f * (1 - b / .16f) : 0);
                _flash.transform.localPosition = Draw.W(_center);
                _flash.transform.localScale = Vector3.one * (on ? Mathf.Lerp(.5f, 1.1f, b / .16f) : .5f);
            }
        }

        static float Hash(int i, int salt)
        {
            uint h = (uint)(i * 374761393 + salt * 668265263);
            h = (h ^ (h >> 13)) * 1274126177u;
            return (h & 0xffff) / 65535f;
        }
    }
}
