using UnityEngine;

namespace EliteBuildingPieces.Sets.RibArches
{
    /// <summary>
    /// What the bones of the arches have in common, so a leg on a post is one bone after another: the cut through them (a flat
    /// back that lies against wall and roof, a keel toward the hall), how slim they are, and how they swell at a joint, always
    /// away from the back.
    /// </summary>
    public static class RibBone
    {
        /// <summary>The shaft: its thickness from back to keel, and half of it through the arch's plane.</summary>
        public const float Thick = 0.42f, Deep = 0.19f;

        // How far from its end a joint is thickest: its edge is worn round. How much of the swelling is left at the end.
        private const float Most = 0.1f, AtEnd = 0.5f;

        /// <summary>The cut through a rib, its back at x 1; the same left and right of the arch's plane.</summary>
        public static readonly Vector2[] Cut =
        {
            new Vector2(1f, 0f), new Vector2(1f, 0.46f), new Vector2(0.8f, 0.86f), new Vector2(0.3f, 1f), new Vector2(-0.34f, 0.92f),
            new Vector2(-0.8f, 0.52f), new Vector2(-1f, 0f), new Vector2(-0.8f, -0.52f), new Vector2(-0.34f, -0.92f),
            new Vector2(0.3f, -1f), new Vector2(0.8f, -0.86f), new Vector2(1f, -0.46f),
        };

        /// <summary>A cut through the bone from a point of its back, so thick that way and half as deep as given.</summary>
        public static BoneRing Ring(Vector2 back, Vector2 inward, float thick, float deep, float? cutX = null) =>
            new BoneRing(back + inward * (thick * 0.5f), -inward, thick * 0.5f, deep, cutX);

        /// <summary>The knuckle a leg or a post stands on, so far from its end: how much thicker and deeper than the shaft.</summary>
        public static Vector2 Joint(float from) => new Vector2(0.17f, 0.095f) * Swelling(from, 0.5f);

        /// <summary>The same for the head at the ridge, and for the knee, so far from its middle.</summary>
        public static Vector2 Head(float from) => new Vector2(0.09f, 0.07f) * Swelling(from, 0.55f);

        public static Vector2 Knee(float from) => new Vector2(0.13f, 0.08f) * Mathf.SmoothStep(1f, 0f, Mathf.Abs(from) / 0.85f);

        private static float Swelling(float from, float gone) =>
            from < Most ? Mathf.Lerp(AtEnd, 1f, from / Most) : Mathf.SmoothStep(1f, 0f, (from - Most) / (gone - Most));
    }
}
