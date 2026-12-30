using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.RibArches
{
    /// <summary>
    /// Half an arch of one giant rib: a swollen knuckle at its foot, the bone narrowing as it bends over, and the swollen
    /// head that meets the other half at the crown, with a knob hanging under it.
    /// </summary>
    public static class RibArch
    {
        private const int Rings = 22, Boxes = 6;
        private const float Deep = 0.82f;

        public static void Two(Shape s) => Half(s, RibCurve.Two);

        public static void Three(Shape s) => Half(s, RibCurve.Three);

        public static void Four(Shape s) => Half(s, RibCurve.Four);

        private static void Half(Shape s, RibCurve c)
        {
            Bone(s, c);
            Knob(s, c, 0.84f, 0.17f);
            Knob(s, c, 0.11f, 0.13f);
            Colliders(s, c);
            s.Snap("bottom", c.FootX, c.FootY, 0f);
            s.Snap("mid", c.FootX, c.FootY + 2f, 0f);
            s.Snap("top", c.CrownX, c.CrownY, 0f);
        }

        private static void Bone(Shape s, RibCurve c)
        {
            BoneRing[] rings = new BoneRing[Rings + 1];
            for (int i = 0; i <= Rings; i++)
            {
                float t = (float)i / Rings, lumps = i == 0 || i == Rings ? 1f : s.Vary(0.9f, 1.1f);
                float wide = c.Radius(t) * Swell(t) * lumps;
                Vector2 at = c.At(t), out_ = c.Out(t);
                float? cut = i == Rings ? c.CrownX : (float?)null;
                rings[i] = new BoneRing(new Vector3(at.x, at.y, 0f), new Vector3(out_.x, out_.y, 0f), wide, wide * Deep, cut);
            }
            // The foot stands flat on what carries it, the first ring lying level.
            rings[0] = new BoneRing(rings[0].Middle, Vector3.left, rings[0].Wide * 0.86f, rings[0].Deep * 0.86f);
            BoneTube.Lay(s, rings, BoneLooks.Bone);
        }

        // Thicker at both joints: the foot's knuckle and the head at the crown.
        private static float Swell(float t)
        {
            float foot = Mathf.Max(0f, 1f - Mathf.Abs(t - 0.04f) / 0.12f), head = Mathf.Max(0f, 1f - (1f - t) / 0.14f);
            return 1f + 0.34f * foot * foot * (3f - 2f * foot) + 0.2f * head * head;
        }

        // A short stubby growth out of the hall's side of the bone.
        private static void Knob(Shape s, RibCurve c, float t, float long_)
        {
            Vector2 at = c.At(t), in_ = -c.Out(t), way = c.Way(t);
            float r = c.Radius(t);
            Vector3 root = new Vector3(at.x, at.y, 0f) + (Vector3)in_ * (r * 0.4f);
            Vector3 lean = ((Vector3)in_ + (Vector3)way * -0.55f).normalized, across = new Vector3(way.x, way.y, 0f);
            BoneTube.Lay(s, new[]
            {
                new BoneRing(root, across, r * 0.8f, r * 0.6f),
                new BoneRing(root + lean * (r * 0.5f + long_ * 0.5f), across, r * 0.42f, r * 0.34f),
                new BoneRing(root + lean * (r * 0.5f + long_), across, r * 0.08f, r * 0.07f),
            }, BoneLooks.Bone);
        }

        // Boxes along the bone, each as long as its stretch and as thick as the middle of it.
        private static void Colliders(Shape s, RibCurve c)
        {
            for (int i = 0; i < Boxes; i++)
            {
                float from = (float)i / Boxes, to = (float)(i + 1) / Boxes, mid = (from + to) * 0.5f;
                Vector3 a = c.At(from), b = c.At(to);
                float wide = c.Radius(mid) * Swell(mid) * 1.8f;
                s.Collider(Frame.Between(a, b, Vector3.forward), new Vector3(wide, Vector3.Distance(a, b), wide * Deep), i > 1);
            }
        }
    }
}
