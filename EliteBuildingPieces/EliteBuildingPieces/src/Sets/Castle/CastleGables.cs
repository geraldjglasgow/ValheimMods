using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Castle
{
    /// <summary>
    /// The stone gables: a right-angled triangle on the wood gables' frame (the pivot at the middle of the foot, the tall
    /// side at x +1, so a half turn gives the other hand) and 1 m thick like a stone wall. A rough coping lies on the slope
    /// and stands out a little on both faces; its ends are cut upright, so gables up a slope, and two at a ridge, meet.
    /// </summary>
    public static class CastleGables
    {
        private const float Cope = 0.3f, Above = 0.17f, Out = 0.08f;

        /// <summary>26 degrees: 2 m wide, 1 m high.</summary>
        public static void Low(Shape s)
        {
            Body(Hewn.Long().Move(0f, 0.5f, 0f), 1f).Lay(s);
            Slope(s, 1f);
            s.Collider(Frame.At(0.5f, 0.25f, 0f), new Vector3(1f, 0.5f, 1f));
            s.Collider(Frame.At(0.75f, 0.6f, 0f), new Vector3(0.5f, 0.3f, 1f));
        }

        /// <summary>45 degrees: 2 m wide, 2 m high.</summary>
        public static void Steep(Shape s)
        {
            Body(Hewn.Slab().Move(-1f, 1f, 0f), 2f).Lay(s);
            Slope(s, 2f);
            s.Collider(Frame.At(0.5f, 0.5f, 0f), new Vector3(1f, 1f, 1f));
            s.Collider(Frame.At(0.75f, 1.2f, 0f), new Vector3(0.5f, 0.6f, 1f));
            s.Collider(Frame.At(-0.25f, 0.25f, 0f), new Vector3(0.5f, 0.5f, 1f));
        }

        // What lies under the slope; the coping hides the cut.
        private static Hewn Body(Hewn block, float rise) =>
            block.Cut(new Vector3(-1f, -0.06f, 0f), new Vector3(-rise, 2f, 0f));

        private static void Slope(Shape s, float rise)
        {
            float length = Mathf.Sqrt(4f + rise * rise), turn = Mathf.Atan2(rise, 2f) * Mathf.Rad2Deg;
            Frame slope = Frame.At(0f, rise * 0.5f, 0f).TurnZ(turn);
            Vector3 across = new Vector3(Mathf.Cos(turn * Mathf.Deg2Rad), -Mathf.Sin(turn * Mathf.Deg2Rad), 0f), end = across * (1f / across.x);
            Hewn stone = (length > 2.5f ? Hewn.Slab().Between(1, 1f - Cope, 3f, CastleStone.Face).Move(0f, Above - 1f, 0f)
                : Hewn.Long().Between(1, 0.5f - Cope, 2f, CastleStone.Face).Scale(1.3f, 1f, 1f).Move(0f, Above - 0.5f, 0f));
            stone.Scale(1f, 1f, 1f + Out * 2f).Cut(new Vector3(length * 0.5f, 0f, 0f), across, CastleStone.Face)
                .Cut(new Vector3(length * -0.5f, 0f, 0f), across * -1f, CastleStone.Face).Lay(s, slope);
            s.Collider(slope.Move(0f, Above - Cope * 0.5f, 0f), new Vector3(length, Cope, 1f));
            foreach (float y in new[] { 0f, rise })
                CastleStone.Snaps(s, y > 0f ? "top" : "bottom", 1f, y);
            CastleStone.Snaps(s, "bottom", -1f, 0f);
        }
    }
}