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
        /// <summary>How far under the ridge the middle of the backbone lies: in the head of an arch, and clear of a 45 degree roof.</summary>
        public const float Under = 0.34f;

        private const float Half = 1f, Rim = 0.2f, Waist = 0.145f, Disc = 0.09f;

        // Along the bone from one end to the middle, and how thick it is there; the other half mirrors it. A vertebra is
        // waisted between two flaring rims, and a narrow disc lies between it and the next.
        private static readonly Vector2[] Profile =
        {
            new Vector2(1f, Waist), new Vector2(0.86f, Rim), new Vector2(0.79f, Rim), new Vector2(0.75f, Disc),
            new Vector2(0.71f, Rim), new Vector2(0.64f, Rim), new Vector2(0.5f, Waist), new Vector2(0.36f, Rim),
            new Vector2(0.29f, Rim), new Vector2(0.25f, Disc), new Vector2(0.21f, Rim), new Vector2(0.14f, Rim),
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
        }

        private static void Cord(Shape s)
        {
            BoneRing[] rings = new BoneRing[Profile.Length * 2 + 1];
            for (int i = 0; i < rings.Length; i++)
            {
                bool first = i < Profile.Length, middle = i == Profile.Length;
                Vector2 p = middle ? new Vector2(0f, Waist) : Profile[first ? i : rings.Length - 1 - i];
                float? cut = i == 0 ? -Half : i == rings.Length - 1 ? Half : (float?)null;
                rings[i] = new BoneRing(new Vector3(0f, -Under, first ? -p.x : p.x), Vector3.right, p.y, p.y * 0.95f, null, cut);
            }
            BoneTube.Lay(s, rings, BoneLooks.Bone, Vector3.up);
        }

        private static void Processes(Shape s, float z)
        {
            Vector3 middle = new Vector3(0f, -Under, z);
            // Flat wings out to the sides, thin from above and below, and a flat thorn under the middle.
            foreach (float side in new[] { -1f, 1f })
                Blade(s, middle, middle + new Vector3(0.43f * side, -0.29f, 0f), Vector3.forward, 0.05f, 0.11f);
            Blade(s, middle, middle + new Vector3(0f, -0.46f, 0.07f), Vector3.right, 0.11f, 0.05f);
        }

        // Narrowest half way and a little broader again at its blunt tip.
        private static void Blade(Shape s, Vector3 from, Vector3 to, Vector3 second, float wide, float deep)
        {
            Vector3 way = (to - from).normalized, across = Vector3.Cross(way, second).normalized;
            BoneTube.Lay(s, new[]
            {
                new BoneRing(from + way * 0.08f, across, wide * 1.2f, deep * 1.2f),
                new BoneRing(Vector3.Lerp(from, to, 0.62f), across, wide * 0.72f, deep * 0.72f),
                new BoneRing(Vector3.Lerp(from, to, 0.9f), across, wide * 0.9f, deep * 0.9f),
                new BoneRing(to, across, wide * 0.45f, deep * 0.45f),
            }, BoneLooks.Bone, second);
        }
    }
}
