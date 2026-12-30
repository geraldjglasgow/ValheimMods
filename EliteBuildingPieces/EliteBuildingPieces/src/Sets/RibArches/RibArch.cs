using System.Collections.Generic;
using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.RibArches
{
    /// <summary>
    /// Half an arch of one giant rib: a knuckle on the floor, the leg up the wall, the thick knee, the rafter under the roof and
    /// the head that meets the other half at the ridge. Its back keeps to its line; all that is uneven or swollen goes into the
    /// hall. The same on both sides of its plane, so turned round it is the other half, mirrored.
    /// </summary>
    public static class RibArch
    {
        private const float Step = 0.24f;

        // Where the cuts lie closer, at either end.
        private static readonly float[] Ends = { 0f, 0.1f, 0.23f, 0.38f };

        public static void Build(Shape s, RibLine line)
        {
            Bone(s, line);
            Colliders(s, line);
            Vector2 foot = line.Foot;
            s.Snap("bottom", foot.x, foot.y, 0f);
            s.Snap("mid", foot.x, foot.y + 2f, 0f);
            s.Snap("top", foot.x + line.Reach, foot.y + line.Height, 0f);
        }

        private static void Bone(Shape s, RibLine line)
        {
            List<BoneRing> rings = new List<BoneRing>();
            foreach (float way in Places(line.Length))
            {
                // Even at the very ends, for the next bone fits onto them, and nearly so in the knee, where the cuts lie close.
                float left = line.Length - way, rough = 0.024f * Mathf.Clamp01(Mathf.Min(way * 5f, left * 2f, 0.2f + Mathf.Abs(way - line.Knee)));
                Vector2 size = Size(line, way);
                float thick = size.x + s.Vary(-rough, rough), deep = size.y + s.Vary(-rough, rough) * 0.5f;
                (Vector2 inward, float slant) = line.Cut(way);
                rings.Add(RibBone.Ring(line.Foot + line.At(way), inward, thick * slant, deep, left <= 0f ? line.Foot.x + line.Reach : (float?)null));
            }
            BoneTube.Lay(s, rings, BoneLooks.Bone, null, RibBone.Cut);
        }

        private static IEnumerable<float> Places(float length)
        {
            float from = Ends[Ends.Length - 1], over = length - 2f * from;
            int count = Mathf.RoundToInt(over / Step);
            foreach (float end in Ends)
                yield return end;
            for (int i = 1; i < count; i++)
                yield return from + over * i / count;
            for (int i = Ends.Length - 1; i >= 0; i--)
                yield return length - Ends[i];
        }

        // The rafter is a little slimmer than the leg, and slimmest near the ridge.
        private static Vector2 Size(RibLine line, float way)
        {
            float slim = Mathf.Lerp(1f, 0.86f, (way - line.Knee) / (line.Length - line.Knee));
            return new Vector2(RibBone.Thick, RibBone.Deep) * slim + RibBone.Joint(way) + RibBone.Knee(way - line.Knee) + RibBone.Head(line.Length - way);
        }

        // The leg, the knee and two stretches of the rafter, each along the bone's back.
        private static void Colliders(Shape s, RibLine line)
        {
            float knee = line.Knee, half = (line.Length + knee) * 0.5f;
            Box(s, line, 0f, knee - 0.25f, RibBone.Thick + 0.05f, false);
            Box(s, line, knee - 0.3f, knee + 0.3f, RibBone.Thick + 0.1f, false);
            Box(s, line, knee + 0.25f, half, RibBone.Thick, true);
            Box(s, line, half, line.Length - 0.25f, RibBone.Thick, true);
        }

        private static void Box(Shape s, RibLine line, float from, float to, float thick, bool leaky)
        {
            Vector2 a = line.Foot + line.At(from), b = line.Foot + line.At(to), way = (b - a).normalized;
            Vector3 inward = new Vector3(way.y, -way.x, 0f) * (thick * 0.5f);
            Vector3 size = new Vector3(thick, Vector2.Distance(a, b), RibBone.Deep * 2.3f);
            s.Collider(Frame.Between((Vector3)a + inward, (Vector3)b + inward, Vector3.forward), size, leaky);
        }
    }
}
