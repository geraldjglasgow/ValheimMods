using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.RibArches
{
    /// <summary>
    /// 2 m of a giant's backbone lying under the ridge, from one arch's crown to the next: a vertebra each half metre, their
    /// wings out to the sides and their thorns hanging, since a roof lies on top. Its ends are halves that the next piece,
    /// or the arch's head, makes whole. Its snap points are at the ridge's height, over the bone.
    /// </summary>
    public static class RibSpine
    {
        /// <summary>How far under the ridge the middle of the backbone lies: as the bone of an arch at its crown.</summary>
        public const float Under = RibCurve.Sunk;

        private const float Half = 1f, Centrum = 0.21f, Disc = 0.13f;

        // Along the bone from one end to the middle, and how thick it is there; the other half mirrors it.
        private static readonly Vector2[] Profile =
        {
            new Vector2(1f, Centrum), new Vector2(0.88f, Centrum), new Vector2(0.75f, Disc), new Vector2(0.62f, Centrum),
            new Vector2(0.5f, Centrum * 0.93f), new Vector2(0.38f, Centrum), new Vector2(0.25f, Disc), new Vector2(0.12f, Centrum),
        };

        public static void Build(Shape s)
        {
            Cord(s);
            foreach (float z in new[] { -0.5f, 0f, 0.5f })
                Processes(s, z);
            s.Collider(Frame.At(0f, -Under, 0f), new Vector3(0.42f, 0.38f, Half * 2f), true);
            s.Snap("end", 0f, 0f, -Half);
            s.Snap("end", 0f, 0f, Half);
            s.Snap("center", 0f, 0f, 0f);
            s.Snap("bottom", 0f, -Under - Centrum, 0f);
        }

        private static void Cord(Shape s)
        {
            BoneRing[] rings = new BoneRing[Profile.Length * 2 + 1];
            for (int i = 0; i < rings.Length; i++)
            {
                bool first = i < Profile.Length, middle = i == Profile.Length;
                Vector2 p = middle ? new Vector2(0f, Centrum * 0.93f) : Profile[first ? i : rings.Length - 1 - i];
                float? cut = i == 0 ? -Half : i == rings.Length - 1 ? Half : (float?)null;
                rings[i] = new BoneRing(new Vector3(0f, -Under, first ? -p.x : p.x), Vector3.right, p.y, p.y * 0.95f, null, cut);
            }
            BoneTube.Lay(s, rings, BoneLooks.Bone, Vector3.up);
        }

        private static void Processes(Shape s, float z)
        {
            Vector3 middle = new Vector3(0f, -Under, z);
            foreach (float side in new[] { -1f, 1f })
                Spur(s, middle, middle + new Vector3(0.46f * side, -0.13f, 0f), Vector3.forward);
            Spur(s, middle, middle + new Vector3(0f, -0.42f, 0.06f), Vector3.right);
        }

        private static void Spur(Shape s, Vector3 from, Vector3 to, Vector3 flat)
        {
            Vector3 way = (to - from).normalized, across = Vector3.Cross(way, flat).normalized;
            BoneTube.Lay(s, new[]
            {
                new BoneRing(from + way * 0.08f, across, 0.095f, 0.105f),
                new BoneRing(Vector3.Lerp(from, to, 0.7f), across, 0.048f, 0.08f),
                new BoneRing(to, across, 0.042f, 0.05f),
            }, BoneLooks.Bone, flat);
        }
    }
}
