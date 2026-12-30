using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.RibArches
{
    /// <summary>
    /// 2 m more of an arch's leg for a higher wall: its back against the wall as the leg's, a knuckle at each end that the
    /// leg's foot, or the next post, fits onto. Its pivot and its snap points are on the wall line, as a wall's.
    /// </summary>
    public static class RibPost
    {
        public const float Half = 1f;

        // Where the cuts lie, from the middle to an end.
        private static readonly float[] Cuts = { 0.17f, 0.4f, 0.62f, 0.77f, 0.9f, 1f };

        public static void Build(Shape s)
        {
            BoneRing[] rings = new BoneRing[Cuts.Length * 2];
            for (int i = 0; i < rings.Length; i++)
            {
                int cut = i < Cuts.Length ? Cuts.Length - 1 - i : i - Cuts.Length;
                bool end = cut == Cuts.Length - 1;
                Vector2 size = new Vector2(RibBone.Thick, RibBone.Deep) + RibBone.Joint(Half - Cuts[cut]);
                float y = i < Cuts.Length ? -Cuts[cut] : Cuts[cut], lump = end ? 0f : s.Vary(-0.022f, 0.022f);
                rings[i] = RibBone.Ring(new Vector2(RibLine.In, y), Vector2.right, size.x + lump, size.y + lump * 0.5f);
            }
            BoneTube.Lay(s, rings, BoneLooks.Bone, null, RibBone.Cut);
            float thick = RibBone.Thick + 0.05f;
            s.Collider(Frame.At(RibLine.In + thick * 0.5f, 0f, 0f), new Vector3(thick, Half * 2f, RibBone.Deep * 2.3f));
            s.Snap("bottom", 0f, -Half, 0f);
            s.Snap("top", 0f, Half, 0f);
        }
    }
}
