using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.RibArches
{
    /// <summary>
    /// A giant's long bone set upright, 2 m: a knuckle at each end, flat where it stands and where it bears, waisted between.
    /// </summary>
    public static class RibPost
    {
        public const float Half = 1f;

        // Height over the middle and half width; the other half of the bone mirrors it.
        private static readonly Vector2[] Profile =
        {
            new Vector2(1f, 0.34f), new Vector2(0.92f, 0.43f), new Vector2(0.79f, 0.4f), new Vector2(0.65f, 0.3f),
            new Vector2(0.45f, 0.26f), new Vector2(0.2f, 0.245f),
        };

        public static void Build(Shape s)
        {
            BoneRing[] rings = new BoneRing[Profile.Length * 2];
            for (int i = 0; i < rings.Length; i++)
            {
                bool low = i < Profile.Length;
                Vector2 p = Profile[low ? i : rings.Length - 1 - i];
                float lumps = i == 0 || i == rings.Length - 1 ? 1f : s.Vary(0.95f, 1.06f);
                rings[i] = new BoneRing(new Vector3(0f, low ? -p.x : p.x, 0f), Vector3.right, p.y * lumps, p.y * lumps * 0.82f);
            }
            BoneTube.Lay(s, rings, BoneLooks.Bone);
            s.Collider(Frame.Identity, new Vector3(0.6f, Half * 2f, 0.48f));
            s.Snap("bottom", 0f, -Half, 0f);
            s.Snap("top", 0f, Half, 0f);
        }
    }
}
