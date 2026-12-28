using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// The name board's ironwork by its tier (<see cref="KwFittedKit"/>), in kit axes, over <see cref="KwNameBoard"/>'s own
    /// timber, the same on both its faces: a metal cap over each pointed end and nails along the frame from the Black Forest
    /// on, more of them from the Swamp; from the Mountains the frame itself is of metal (<see cref="KwFittedLooks"/>), with
    /// corner plates from the Plains, an inlaid line over and under the name from the Mistlands and a boss on each end from
    /// the Ashlands. All of it keeps out of the space the name is written in (<see cref="KwNameBoard.TextWide"/>,
    /// <see cref="KwNameBoard.TextHigh"/>).
    /// </summary>
    public static class KwBoardIrons
    {
        private const float Front = KwNameBoard.Face + KwNameBoard.Raised, Back = -KwNameBoard.Raised, Proud = 0.004f, Out = 0.004f;
        private static readonly float[] Sides = { -1f, 1f };

        public static void Board(KwFittedKit k)
        {
            foreach (float s in Sides)
            {
                Tip(k, s);
                foreach (bool front in new[] { true, false })
                    Face(k, s, front ? Front : Back, front ? 1f : -1f);
            }
        }

        // The cap over a pointed end, right round it.
        private static void Tip(KwFittedKit k, float s)
        {
            float wide = KwNameBoard.HalfWide, high = KwNameBoard.HalfHigh + Out, tip = wide + KwNameBoard.Point + Out * 2f, foot = wide - 0.03f;
            Vector2[] outline = { new Vector2(s * foot, -high), new Vector2(s * (wide + Out), -high), new Vector2(s * tip, 0f), new Vector2(s * (wide + Out), high), new Vector2(s * foot, high) };
            Solid.Prism(k.Metal, outline, Back - Proud, Front + Proud);
        }

        // One end of one face: nails along the frame's rails, corner plates, the lines by the name (drawn once) and the boss.
        private static void Face(KwFittedKit k, float s, float x, float way)
        {
            Vector3 toward = new Vector3(way, 0f, 0f);
            float rail = KwNameBoard.HalfHigh - KwNameBoard.Rim / 2f;
            k.Studs(new Vector3(x, -0.56f, s * rail), new Vector3(x, 0.56f, s * rail), toward, k.Rank >= 2 ? 7 : 3, 0.012f);
            if (k.Rank >= 4)
            {
                foreach (float up in Sides)
                    Corner(k, s, up, x, way);
            }
            if (k.Rank >= 5)
                k.Inlay(new Vector3(x - way * KwNameBoard.Raised, -0.6f, s * 0.122f), new Vector3(x - way * (KwNameBoard.Raised - 0.005f), 0.6f, s * 0.132f));
            if (k.Rank >= 6)
                k.Boss(new Vector3(x + way * Proud, s * (KwNameBoard.HalfWide + 0.03f), 0f), toward, 0.04f);
            else
                k.Stud(new Vector3(x + way * Proud, s * (KwNameBoard.HalfWide + 0.04f), 0f), toward, 0.016f);
        }

        // A plate along the frame from the cap, over its rail, a nail in it.
        private static void Corner(KwFittedKit k, float s, float up, float x, float way)
        {
            float high = KwNameBoard.HalfHigh + Out, from = KwNameBoard.HalfWide - 0.03f;
            k.Plate(new Vector3(x, s * from, up * high), new Vector3(x + way * Proud, s * (from - 0.09f), up * (KwNameBoard.HalfHigh - KwNameBoard.Rim)));
            k.Stud(new Vector3(x + way * Proud, s * (from - 0.055f), up * (KwNameBoard.HalfHigh - KwNameBoard.Rim / 2f)), new Vector3(way, 0f, 0f), 0.012f);
        }
    }
}
