using EliteBuildingPieces.Kit;
using EliteBuildingPieces.Sets.Furnishing;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Metalwork
{
    /// <summary>
    /// What each metal puts on a fire bowl's rim, where the game's brazier has three wolf claws: a riveted copper collar, cast
    /// bronze knobs, iron hooks, silver leaves, a ring of black metal spikes, twisted flametal horns, bloodgold curls. All of
    /// it leaves the middle of the bowl free for the fire.
    /// </summary>
    public static class Crown
    {
        /// <summary>Round the frame's origin (y up) at this radius, of bars about this thick.</summary>
        public static void Lay(Shape s, Metal m, Frame rim, float radius, float thick)
        {
            if (m == Metal.Copper)
                Collar(s, m, rim, radius, thick);
            else if (m == Metal.Iron)
                Each(3, i => Horn(s, m, Out(rim, i, 3, radius), thick * 0.62f, thick * 3.2f, 0.5f, m.Swatch));
            else if (m == Metal.Flametal)
                Each(3, i => Smith.Twist(s, Out(rim, i, 3, radius).Move(0f, thick * 2.1f, 0f), thick * 4.6f, t => thick * Mathf.Lerp(1f, 0.08f, t), 1f, Smith.Fine(m)));
            else if (m == Metal.Bloodgold)
                Each(3, i => Curl(s, m, Out(rim, i, 3, radius), thick));
            else
            {
                int count = m == Metal.BlackMetal ? 9 : m == Metal.Bronze ? 6 : 3;
                float size = thick * (m == Metal.Silver ? 1.2f : m == Metal.Bronze ? 0.95f : 0.7f);
                Each(count, i => Smith.Tip(s, m, Out(rim, i, count, radius).TurnY(90f), size));
            }
        }

        private static void Each(int count, System.Action<int> lay)
        {
            for (int i = 0; i < count; i++)
                lay(i);
        }

        // A place on the rim, its x pointing out from the middle.
        private static Frame Out(Frame rim, int i, int count, float radius) => rim.TurnY(i * 360f / count).Move(radius, 0f, 0f);

        // A standing band of sheet, its seams riveted.
        private static void Collar(Shape s, Metal m, Frame rim, float radius, float thick)
        {
            float high = thick * 1.5f, wide = thick * 0.35f;
            Vector2[] band = { new Vector2(radius, 0f), new Vector2(radius + wide, high), new Vector2(radius + wide * 0.4f, high), new Vector2(radius - wide * 0.6f, 0f) };
            s.Lathe(rim, band, Smith.Sheet(m), 12);
            for (int i = 0; i < 6; i++)
                Smith.Boss(s, m, Out(rim, i, 6, radius + wide * 0.35f).Move(0f, high * 0.5f, 0f).TurnZ(-90f), thick * 0.3f);
        }

        // A plain tapering hook bent in over the fire.
        private static void Horn(Shape s, Metal m, Frame at, float thick, float high, float bend, Swatch swatch)
        {
            Vector3[] path =
            {
                at.Origin, at.Point(new Vector3(high * 0.18f, high * 0.4f, 0f)), at.Point(new Vector3(high * 0.1f, high * 0.8f, 0f)), at.Point(new Vector3(-high * bend * 0.5f, high * 1.05f, 0f)),
            };
            s.Sweep(path, t => thick * Mathf.Lerp(0.8f, 0.05f, t), swatch, 5);
        }

        // Two volutes that run out along the rim and roll back over themselves, a leaf between them.
        private static void Curl(Shape s, Metal m, Frame at, float thick)
        {
            Frame across = at.TurnY(90f);
            foreach (float side in new[] { 1f, -1f })
            {
                Vector3[] path = new Vector3[11];
                path[0] = across.Point(new Vector3(0f, thick * 0.25f, 0f));
                for (int i = 1; i < path.Length; i++)
                {
                    float share = (i - 1) / (path.Length - 2f), turn = (share * 1.75f - 0.5f) * Mathf.PI, r = thick * Mathf.Lerp(1.45f, 0.45f, share);
                    path[i] = across.Point(new Vector3(side * (thick * 1.5f + Mathf.Cos(turn) * r), thick * 1.7f + Mathf.Sin(turn) * r, 0f));
                }
                s.Sweep(path, t => thick * Smith.Curling(t, 0.36f, 0.22f), m.Swatch, 5);
            }
            Smith.Boss(s, m, across, thick * 0.6f);
        }
    }
}