using EliteBuildingPieces.Kit;
using EliteBuildingPieces.Sets.Castle;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Metalwork
{
    /// <summary>
    /// A portcullis' grate without its gateway: 3 m by 3 m, for any opening of that size. Its pivot is where the released
    /// portcullis has its own, in the middle of a gateway 4 m by 4 m, and its three bands have the same names and rises, so
    /// the same <see cref="Portcullis"/> hauls it. Two rails stay standing at the sides: they hold it up while it is raised,
    /// and it runs between them.
    /// </summary>
    public static class GrateShape
    {
        private const float Foot = -2f, Head = 1f, Half = 1.5f, Edge = 1.4f, Bar = 0.12f, Strap = 0.13f, StrapThick = 0.05f;
        private const int Bars = 8;

        public static void Grate(Shape s, Metal m)
        {
            foreach (float side in new[] { 1f, -1f })
                Rail(s, m, side);
            for (int i = 0; i < CastleGate.Bands.Length; i++)
                Band(s, m, i);
        }

        // A channel open to the middle, let a little into the jamb.
        private static void Rail(Shape s, Metal m, float side)
        {
            const float wide = 0.11f, thick = 0.045f, inside = 0.075f;
            float middle = (Foot + Head) * 0.5f, high = Head - Foot + 0.03f;
            foreach (float z in new[] { 1f, -1f })
                s.Box(Frame.At(side * (Half - wide * 0.5f + 0.01f), middle, z * (inside + thick * 0.5f)), new Vector3(wide, high, thick), m.Swatch);
            s.Box(Frame.At(side * (Half + 0.005f), middle, 0f), new Vector3(0.03f, high - 0.01f, inside * 2f + 0.02f), m.Swatch);
            s.Collider(Frame.At(side * (Half - wide * 0.5f), middle, 0f), new Vector3(wide, Head - Foot, (inside + thick) * 2f), true);
            s.Snap("bottom", side * Half, Foot, 0f);
            s.Snap("top", side * Half, Head, 0f);
        }

        private static void Band(Shape gate, Metal m, int index)
        {
            (string name, float bottom, float high, float _) = CastleGate.Bands[index];
            Shape s = gate.Node(name, Frame.At(0f, bottom, 0f));
            for (int i = 0; i < Bars; i++)
                Upright(s, m, X(i), high, index == 0);
            for (float y = Mathf.Ceil((bottom - 0.35f) / 0.5f) * 0.5f + 0.35f; y < bottom + high - 0.05f; y += 0.5f)
                Across(s, m, y - bottom);
            s.Collider(Frame.At(0f, high * 0.5f, 0f), new Vector3((Edge + Bar * 0.5f) * 2f, high, 0.14f), true);
        }

        private static float X(int bar) => -Edge + bar * Edge * 2f / (Bars - 1);

        // The lowest band's uprights end in points, which stay above the ground's own.
        private static void Upright(Shape s, Metal m, float x, float high, bool pointed)
        {
            const float point = 0.26f;
            float foot = pointed ? point : 0f;
            Smith.Bar(s, m, new Vector3(x, foot, 0f), new Vector3(x, high, 0f), Bar);
            if (pointed)
                Smith.Point(s, m, Frame.At(x, foot, 0f).TurnX(180f), Bar, point);
        }

        // A flat strap across the uprights, on the side one stands on, with the metal's mark on each but the outermost.
        private static void Across(Shape s, Metal m, float y)
        {
            float back = Bar * -0.5f + 0.005f, front = back - StrapThick;
            s.Box(Frame.At(0f, y, (back + front) * 0.5f), new Vector3((Edge - 0.02f) * 2f, Strap, StrapThick), m.Swatch, 0);
            for (int i = 1; i < Bars - 1; i++)
                Smith.Boss(s, m, Smith.Facing(X(i), y, front + 0.002f, -1f), m == Metal.BlackMetal ? 0.037f : 0.042f);
        }
    }
}