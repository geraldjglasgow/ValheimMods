using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.RibArches
{
    /// <summary>
    /// A giant's lower jaw stood on its joints as a gateway, 4 m wide and high: its two branches rise from the ground and
    /// meet in the broad chin, teeth hanging along the inner edge above head height. The pivot is high up, from where the
    /// game measures the wall built on the chin.
    /// </summary>
    public static class JawGate
    {
        /// <summary>The middle line of the bone: half its width and its height over the feet; how square its shoulders are.</summary>
        private const float Wide = 1.72f, High = 3.6f, Square = 2.9f, Thick = 0.35f;

        /// <summary>The feet and the top, seen from the pivot.</summary>
        public const float FootY = -3f, TopY = 1f;

        private const int Rings = 40;

        public static void Build(Shape s)
        {
            Bone(s);
            Teeth(s);
            JawAngle.Build(s, -1f);
            JawAngle.Build(s, 1f);
            Colliders(s);
            foreach (float x in new[] { -2f, 0f, 2f })
            {
                s.Snap("bottom", x, FootY, 0f);
                s.Snap("top", x, TopY, 0f);
            }
        }

        // A point of the jaw's middle line: 0 the left foot, 1 the right one.
        public static Vector3 At(float share)
        {
            float a = Mathf.PI * (1f - share), cos = Mathf.Cos(a), sin = Mathf.Max(0f, Mathf.Sin(a));
            float x = Mathf.Sign(cos) * Mathf.Pow(Mathf.Abs(cos), 2f / Square) * Wide;
            return new Vector3(x, FootY + Mathf.Pow(sin, 2f / Square) * High, 0f);
        }

        // The way out of the gate there, in the jaw's plane.
        private static Vector3 Out(float share)
        {
            Vector3 way = At(Mathf.Min(1f, share + 0.004f)) - At(Mathf.Max(0f, share - 0.004f));
            return new Vector3(-way.y, way.x, 0f).normalized;
        }

        private static void Bone(Shape s)
        {
            BoneRing[] rings = new BoneRing[Rings + 1];
            float[] lumps = new float[Rings / 2 + 1];
            for (int i = 0; i < lumps.Length; i++)
                lumps[i] = i == 0 ? 1f : s.Vary(0.94f, 1.07f);
            for (int i = 0; i <= Rings; i++)
            {
                // The same lumps on both branches.
                float share = (float)i / Rings, wide = Girth(share) * lumps[Mathf.Min(i, Rings - i)];
                bool foot = i == 0 || i == Rings;
                Vector3 across = foot ? new Vector3(i == 0 ? -1f : 1f, 0f, 0f) : Out(share);
                rings[i] = new BoneRing(At(share), across, wide, Mathf.Min(wide * 0.78f, 0.31f));
            }
            BoneTube.Lay(s, rings, BoneLooks.Bone);
        }

        // Knuckled at the feet, broad at the shoulders where the jaw's angle is, a ridge at the chin.
        private static float Girth(float share)
        {
            float side = Mathf.Min(share, 1f - share);
            float foot = Mathf.Max(0f, 1f - Mathf.Abs(side - 0.035f) / 0.07f), angle = Mathf.Max(0f, 1f - Mathf.Abs(side - 0.3f) / 0.11f);
            float chin = Mathf.Max(0f, 1f - (0.5f - side) / 0.07f);
            return Thick * (1f + 0.32f * foot + 0.22f * angle + 0.12f * chin);
        }

        // Pairs from the chin outwards: how far along from the middle, how long and how thick.
        private static readonly (float Off, float Long, float Thick)[] Row =
        {
            (0.022f, 0.3f, 0.085f), (0.072f, 0.34f, 0.095f), (0.122f, 0.38f, 0.105f), (0.182f, 0.64f, 0.15f), (0.245f, 0.34f, 0.095f),
            (0.29f, 0.24f, 0.075f),
        };

        private static void Teeth(Shape s)
        {
            foreach ((float off, float long_, float thick) in Row)
            {
                float length = long_ * s.Vary(0.92f, 1.08f);
                Tooth(s, 0.5f - off, length, thick);
                Tooth(s, 0.5f + off, length, thick);
            }
        }

        // A blunt-rooted fang pointing into the gate and a little down, bent towards its tip.
        private static void Tooth(Shape s, float share, float length, float thick)
        {
            Vector3 out_ = Out(share), into = (-out_ + Vector3.down * 0.7f).normalized;
            Vector3 root = At(share) - out_ * (Girth(share) * 0.6f), along = new Vector3(-out_.y, out_.x, 0f);
            Vector3 gum = root + into * (Girth(share) * 0.55f), mid = gum + into * (length * 0.55f);
            BoneTube.Lay(s, new[]
            {
                new BoneRing(root, along, thick * 1.1f, thick),
                new BoneRing(gum, along, thick, thick * 0.9f),
                new BoneRing(mid, along, thick * 0.68f, thick * 0.6f),
                new BoneRing(mid + (into + Vector3.down * 0.45f).normalized * (length * 0.45f), along, 0.008f, 0.008f),
            }, BoneLooks.Tooth);
        }

        // Each branch: the upright, the shoulder, and half the chin.
        private static void Colliders(Shape s)
        {
            float[] ends = { 0f, 0.2f, 0.3f, 0.39f, 0.5f, 0.61f, 0.7f, 0.8f, 1f };
            for (int i = 0; i + 1 < ends.Length; i++)
            {
                Vector3 a = At(ends[i]), b = At(ends[i + 1]);
                float wide = Girth((ends[i] + ends[i + 1]) * 0.5f) * 1.85f;
                s.Collider(Frame.Between(a, b, Vector3.forward), new Vector3(wide, Vector3.Distance(a, b) + 0.06f, 0.52f));
            }
        }
    }
}
