using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Timberwood
{
    /// <summary>
    /// The Timberwood floors: broad thick boards on round-edged bearers, held by wooden pegs, on the wood floor's height
    /// and snap points.
    /// </summary>
    public static class TimberFloors
    {
        private const float Bottom = -0.035f, Top = 0.085f;

        public static void Large(Shape s) => Floor(s, 1f, new[] { -1f, -0.58f, -0.21f, 0.2f, 0.6f, 1f }, new[] { -0.6f, 0.6f });

        public static void Small(Shape s) => Floor(s, 0.5f, new[] { -0.5f, -0.13f, 0.21f, 0.5f }, new[] { 0f });

        // The joints between the boards, and where along them the bearers lie.
        private static void Floor(Shape s, float half, float[] joints, float[] bearers)
        {
            for (int i = 0; i + 1 < joints.Length; i++)
            {
                float middle = (joints[i] + joints[i + 1]) * 0.5f, lift = s.Vary(-0.006f, 0.004f);
                s.Box(Frame.At(middle, (Bottom + Top) * 0.5f + lift, 0f), new Vector3(joints[i + 1] - joints[i], Top - Bottom, half * 2f), Swatches.TimberBoard, 2, 0.018f);
                foreach (float z in bearers)
                    Peg(s, middle + s.Vary(-0.04f, 0.04f), Top + lift, z + s.Vary(-0.03f, 0.03f));
            }
            foreach (float z in bearers)
                s.Box(Frame.At(0f, Bottom - 0.05f, z), new Vector3(half * 2f - 0.02f, 0.13f, 0.2f), Swatches.TimberBoard, 0, 0.035f);
            s.Collider(Frame.At(0f, (Bottom + Top) * 0.5f, 0f), new Vector3(half * 2f, Top - Bottom, half * 2f), true);
            foreach (float x in new[] { half, -half })
            {
                s.Snap("corner", x, 0f, half);
                s.Snap("corner", x, 0f, -half);
            }
        }

        // The end of a peg, just proud of the board.
        private static void Peg(Shape s, float x, float top, float z) =>
            s.Box(Frame.At(x, top - 0.01f, z).TurnY(s.Vary(20f, 70f)), new Vector3(0.055f, 0.034f, 0.055f), Swatches.DarkTrim, 1);
    }
}