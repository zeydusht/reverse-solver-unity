using UnityEngine;

namespace ReverseSolver.Presentation
{
    /* PM_126 §1 (Zeyd: the avatar does not sit in its frame): one rule for every Jiggle avatar in a ring (the menu's
       name plate, the Profile, Jiggles -> My avatar). The ring's opening is the measure:
         the disc     the opening's diameter, plus a little that tucks under the ring (no gap, no light rim);
         the Jiggle   74 % of the opening wide, its mass on the opening's centre (PM_124's measured nudge);
         the ring     the gold ring scaled so its opening is that diameter, moved so the opening is centred.
       Measured on the art: avatar_ring_gold's opening is 147 of 220 px, its centre at (.4886, .509) of the picture;
       t20-avatar-disc's disc is 166 of 176 px; a round Jiggle (t21-avatar-*-round) is 103 of 180 px wide. */
    public static class AvatarBadge
    {
        public const string GoldRing = "yeni/pm89/jiggles/avatar_ring_gold";
        public const float RingHole = 147f / 220f;
        public static readonly Vector2 RingHoleCentre = new Vector2(107.5f / 220f, 112f / 220f);
        const float DiscShare = 166f / 176f, FigureBox = 103f / 180f;
        public const float FigureShare = .74f, Tuck = 3f;

        /* The ring's picture size for an opening of `hole` points. */
        public static float RingSize(float hole) => hole / RingHole;
        /* The Jiggle's picture size for an opening of `hole` points. */
        public static float FigureSize(float hole) => FigureShare * hole / FigureBox;

        /* The blue disc (t20-avatar-disc) filling an opening of `hole` points. */
        public static SpriteRenderer Disc(Transform root, Vector2 c, float hole, int order)
        {
            var r = Art.Place(root, "t20-avatar-disc", Vector2.one * ((hole + Tuck) / DiscShare), order);
            if (r != null) r.transform.localPosition = Draw.W(c);
            return r;
        }

        /* The round Jiggle of colour `index`, its mass on c. */
        public static SpriteRenderer Figure(Transform root, int index, Vector2 c, float hole, int order)
        {
            float size = FigureSize(hole);
            var r = Art.Place(root, "t21-avatar-" + JigglesScreen.Colors[Mathf.Clamp(index, 0, 4)] + "-round", Vector2.one * size, order)
                    ?? Art.Avatar(root, index, Vector2.one * size, order);
            if (r != null) r.transform.localPosition = Draw.W(c + Art.RoundAvatarMassNudge * size);
            return r;
        }

        /* The gold ring whose opening (`hole` points) is centred on c. */
        public static SpriteRenderer Ring(Transform root, Vector2 c, float hole, int order)
        {
            float size = RingSize(hole);
            var r = Art.Place(root, GoldRing, Vector2.one * size, order);
            if (r != null) r.transform.localPosition = Draw.W(c - (RingHoleCentre - new Vector2(.5f, .5f)) * size);
            return r;
        }

        /* Disc, Jiggle and gold ring for an opening of `hole` points. */
        public static void Full(Transform root, int index, Vector2 c, float hole, int order)
        {
            Disc(root, c, hole, order);
            Figure(root, index, c, hole, order + 1);
            Ring(root, c, hole, order + 2);
        }
    }
}
