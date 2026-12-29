using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Metalwork
{
    /// <summary>
    /// An upright pole with a knot of the metal's own in its middle: a riveted copper sleeve, a cast bronze bulb, an iron
    /// collar, a silver lozenge, black metal barbs, bloodgold rings. Flametal needs none: its bars are twisted there.
    /// </summary>
    public static class Shaft
    {
        public static void Pole(Shape s, Metal m, Vector3 foot, Vector3 head, float thick, float knot)
        {
            Smith.Bar(s, m, foot, head, thick);
            Knot(s, m, Frame.At((foot + head) * 0.5f), thick, knot);
        }

        /// <summary>Round a bar this thick that runs along the frame's y, this high each way.</summary>
        public static void Knot(Shape s, Metal m, Frame at, float thick, float high)
        {
            float r = thick * 0.5f;
            if (m == Metal.Copper)
                Sleeve(s, m, at, thick, high);
            else if (m == Metal.Bronze)
                Turn(s, m, at, 8, (r, -high), (r * 1.5f, -high * 0.8f), (r * 1.3f, -high * 0.6f), (r * 2.3f, 0f), (r * 1.3f, high * 0.6f), (r * 1.5f, high * 0.8f), (r, high));
            else if (m == Metal.Silver)
                Turn(s, m, at, 4, (r, -high), (r * 2.6f, 0f), (r, high));
            else if (m == Metal.BlackMetal)
                Barbs(s, m, at, thick);
            else if (m == Metal.Bloodgold)
            {
                foreach (float y in new[] { -0.7f, 0f, 0.7f })
                    Turn(s, m, at.Move(0f, y * high, 0f), 8, (r, -high * 0.22f), (r * (y == 0f ? 2.3f : 1.8f), 0f), (r, high * 0.22f));
            }
            else if (m == Metal.Iron)
                s.Box(at, new Vector3(thick * 1.6f, high * 0.7f, thick * 1.6f), m.Swatch, 1, thick * 0.15f);
        }

        private static void Turn(Shape s, Metal m, Frame at, int sides, params (float Radius, float Height)[] profile) =>
            s.Lathe(at, System.Array.ConvertAll(profile, p => new Vector2(p.Radius, p.Height)), Smith.Sheet(m), sides);

        private static void Sleeve(Shape s, Metal m, Frame at, float thick, float high)
        {
            float wide = thick * 1.45f;
            s.Box(at, new Vector3(wide, high * 1.8f, wide), m.Swatch);
            for (int i = 0; i < 4; i++)
            {
                foreach (float y in new[] { 0.62f, -0.62f })
                    s.Lathe(at.TurnY(i * 90f).Move(0f, y * high, wide * -0.5f + 0.001f).TurnX(-90f), new[] { new Vector2(thick * 0.24f, 0f), new Vector2(0f, thick * 0.2f) }, m.Swatch, 5);
            }
        }

        private static void Barbs(Shape s, Metal m, Frame at, float thick)
        {
            s.Box(at, new Vector3(thick * 1.4f, thick * 1.5f, thick * 1.4f), m.Swatch);
            for (int i = 0; i < 4; i++)
                Smith.Point(s, m, at.TurnY(i * 90f).Move(0f, 0f, thick * -0.68f).TurnX(-90f), thick * 0.9f, thick * 1.5f);
        }
    }
}