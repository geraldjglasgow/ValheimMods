using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.LogHouse
{
    /// <summary>
    /// Floors of split logs laid side by side, flat side up, at the height of the game's wood floors; from below, the
    /// round sides of the logs. One flat collider, so nothing trips over the joints.
    /// </summary>
    public static class LogFloors
    {
        private const float Top = 0.08f, Deep = 0.24f;

        public static void Large(Shape s) => Floor(s, 1f, new[] { 0.52f, 0.47f, 0.54f, 0.47f });

        public static void Small(Shape s) => Floor(s, 0.5f, new[] { 0.48f, 0.52f });

        private static void Floor(Shape s, float half, float[] widths)
        {
            float x = -half;
            foreach (float wide in widths)
            {
                SplitLogs.Lay(s, Frame.At(x + wide * 0.5f, Top, 0f).TurnY(-90f), -half, half, wide, Deep + s.Vary(-0.02f, 0.02f));
                x += wide;
            }
            s.Collider(Frame.At(0f, 0f, 0f), new Vector3(half * 2f, Top * 2f, half * 2f), true);
            foreach (float z in new[] { -half, half })
            {
                s.Snap("corner", half, 0f, z);
                s.Snap("corner", -half, 0f, z);
            }
        }
    }
}
