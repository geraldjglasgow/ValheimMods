using System.Collections.Generic;
using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Darkwood
{
    /// <summary>
    /// The door's and the shutters' ironwork, after the darkwood gate's: pointed strap hinges with a studded plate, and a
    /// ring to pull. Each is laid on one side of a leaf: its side is the way it faces along z.
    /// </summary>
    public static class DarkwoodIron
    {
        /// <summary>A strap from the hinge (x 0) toward -x along this height, on a leaf's side at this depth.</summary>
        public static void Strap(Shape s, Timber t, float y, float length, float height, float depth, int side)
        {
            const float thick = 0.022f;
            Vector3 size = new Vector3(length, height, thick);
            Solid strap = Solid.Box(size);
            foreach (float way in new[] { 1f, -1f })
                strap.Cut(new Vector3(-length * 0.5f + height * 0.6f, way * height * 0.5f, 0f), new Vector3(-0.64f, way * 0.77f, 0f));
            s.Add(strap, Frame.At(-length * 0.5f, y, side * (depth + thick * 0.5f - 0.004f)), t.Iron, 0);
            foreach (float share in new[] { 0.45f, 0.8f })
                Stud(s, t, -length * share, y, side * (depth + thick - 0.004f), height * 0.3f, side);
        }

        /// <summary>The hinge's upright plate with a stud at each end, its middle at x, y.</summary>
        public static void Plate(Shape s, Timber t, float x, float y, Vector2 size, float depth, int side)
        {
            const float thick = 0.036f;
            s.Box(Frame.At(x, y, side * (depth + thick * 0.5f - 0.004f)), new Vector3(size.x, size.y, thick), t.Iron, 1, 0.008f);
            foreach (float way in new[] { 0.3f, -0.3f })
                Stud(s, t, x, y + size.y * way, side * (depth + thick - 0.004f), size.x * 0.2f, side);
        }

        /// <summary>A ring hanging from an iron plate.</summary>
        public static void Ring(Shape s, Timber t, float x, float y, float radius, float depth, int side)
        {
            float bar = radius * 0.2f;
            s.Box(Frame.At(x, y + radius * 0.9f, side * (depth + 0.008f)), new Vector3(radius * 1.1f, radius * 1.5f, 0.024f), t.Iron, 1, 0.006f);
            s.Box(Frame.At(x, y + radius, side * (depth + 0.03f)), new Vector3(bar * 2.4f, bar * 2.4f, 0.05f), t.Iron, 1, 0.005f);
            List<Vector3> round = new List<Vector3>();
            for (int i = 0; i < 8; i++)
            {
                float a = Mathf.PI * (i + 0.5f) / 4f;
                round.Add(new Vector3(x + Mathf.Cos(a) * radius, y + Mathf.Sin(a) * radius, side * (depth + 0.034f)));
            }
            s.Sweep(round, _ => bar, t.Iron, 5, true);
        }

        // A four-sided nail head.
        private static void Stud(Shape s, Timber t, float x, float y, float z, float radius, int side)
        {
            Frame at = Frame.At(x, y, z).TurnX(side * 90f);
            s.Lathe(at, new[] { new Vector2(radius, 0f), new Vector2(0f, radius * 0.7f) }, t.Iron, 4);
        }
    }
}
