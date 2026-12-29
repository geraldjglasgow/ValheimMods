using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Timberwood
{
    /// <summary>
    /// The everyday Timberwood door, 2 m by 2 m on the wood door's snap points: a leaf of thick boards between two hewn
    /// posts, railed like the stave wall on one side and scaled like the big Timberwood gate on the other. The game's
    /// Door does the work, the leaf follows it (<see cref="Leaves"/>).
    /// </summary>
    public static class TimberDoor
    {
        private const float Inside = 0.7f, Sill = -0.94f, Head = 0.93f;
        private const float Wide = Inside * 2f - 0.03f, Low = Sill + 0.01f, High = Head - 0.01f;
        private const float Across = Wide / 3f, Course = 0.41f;

        public static void Door(Shape s)
        {
            foreach (float side in new[] { -1f, 1f })
            {
                Staves.Post(s, side * 0.85f, -0.985f, 0.3f, 2f, 0.46f);
                s.Collider(Frame.At(side * 0.85f, 0f, 0f), new Vector3(0.3f, 2f, 0.44f), true);
            }
            s.Box(Frame.At(0f, (Sill - 1f) * 0.5f, 0f), new Vector3(Inside * 2f + 0.04f, Sill + 1f, 0.4f), Swatches.TimberBoard, 0, 0.012f);
            s.Collider(Frame.At(0f, (Sill - 1f) * 0.5f, 0f), new Vector3(Inside * 2f, Sill + 1f, 0.4f), true);
            // The head has no collider: a player is 1.85 m tall and would catch on it.
            s.Box(Frame.At(0f, (Head + 1f) * 0.5f, 0f), new Vector3(Inside * 2f + 0.04f, 1f - Head, 0.36f), Swatches.TimberBoard, 0, 0.012f);
            Leaf(s.Node("door_right", Frame.At(Wide * 0.5f, 0f, 0f)));
            Staves.Corners(s, 1f, -1f, 1f);
        }

        // In the hinge's frame: the leaf hangs toward -x.
        private static void Leaf(Shape s)
        {
            const int boards = 4;
            for (int i = 0; i < boards; i++)
                Staves.Board(s, -Wide * (i + 1) / boards, -Wide * i / boards, Low, High, 0.1f);
            foreach (float y in new[] { -0.62f, 0.02f, 0.62f })
                s.Box(Frame.At(-Wide * 0.5f, y, -0.085f), new Vector3(Wide - 0.05f, 0.16f, 0.09f), Swatches.TimberBoard, 0, 0.03f);
            Scales(s);
            Rim(s);
            foreach (float side in new[] { -1f, 1f })
                Ring(s, side);
            s.Collider(Frame.At(-Wide * 0.5f, (Low + High) * 0.5f, 0f), new Vector3(Wide, High - Low, 0.14f), true);
        }

        // Courses of pointed scales, each lapping over the one below and set half a scale aside from it.
        private static void Scales(Shape s)
        {
            for (int row = 0; row < 5; row++)
            {
                float point = High - Course * (row + 1), shift = row % 2 == 0 ? 0f : 0.5f;
                for (int i = 0; i < (row % 2 == 0 ? 3 : 4); i++)
                    Scale(s, -Wide + Across * (i + 0.5f - shift), point);
            }
        }

        private static void Scale(Shape s, float x, float point)
        {
            const float half = Course, thick = 0.05f, lift = 0.072f;
            Solid solid = Solid.Box(new Vector3(Across, half * 2f, thick));
            foreach (float side in new[] { -1f, 1f })
            {
                Vector3 edge = new Vector3(side * Course, -Across * 0.5f, 0f).normalized;
                solid.Cut(new Vector3(0f, -half, 0f), edge);
                solid.Cut(new Vector3(0f, -half, thick * 0.5f) - edge * 0.022f, edge + new Vector3(0f, 0f, 1f));
                solid.Cut(new Vector3((side < 0f ? -Wide : 0f) - x - side * 0.02f, 0f, 0f), new Vector3(side, 0f, 0f));
            }
            solid.Cut(new Vector3(0f, High - 0.02f - point - half, 0f), new Vector3(0f, 1f, 0f));
            solid.Cut(new Vector3(0f, Low + 0.02f - point - half, 0f), new Vector3(0f, -1f, 0f));
            s.Add(solid, Frame.At(x, point + half, lift + s.Vary(-0.002f, 0.002f)).TurnX(-4.2f), Swatches.TimberBoard);
        }

        // The dark frame round the scales.
        private static void Rim(Shape s)
        {
            const float width = 0.11f, deep = 0.11f, z = 0.1f;
            foreach (float x in new[] { -width * 0.5f - 0.004f, -Wide + width * 0.5f + 0.004f })
                s.Box(Frame.At(x, (Low + High) * 0.5f, z), new Vector3(width, High - Low - 0.01f, deep), Swatches.DarkTimber, 1, 0.018f);
            foreach (float y in new[] { Low + width * 0.5f + 0.006f, High - width * 0.5f - 0.006f })
                s.Box(Frame.At(-Wide * 0.5f, y, z), new Vector3(Wide - width * 2f + 0.02f, width, deep - 0.012f), Swatches.DarkTimber, 0, 0.018f);
        }

        // An iron ring to pull by, hanging from a staple on either side.
        private static void Ring(Shape s, float side)
        {
            const float radius = 0.075f;
            float x = -Wide + 0.2f, z = side < 0f ? -0.16f : 0.165f, y = side < 0f ? 0.02f : 0f;
            Vector3[] ring = new Vector3[10];
            for (int i = 0; i < ring.Length; i++)
            {
                float a = 2f * Mathf.PI * i / ring.Length;
                ring[i] = new Vector3(x + Mathf.Sin(a) * radius, y - radius + Mathf.Cos(a) * radius, z);
            }
            s.Sweep(ring, _ => 0.014f, Swatches.Iron, 6, true);
            s.Box(Frame.At(x, y + 0.005f, z - side * 0.03f), new Vector3(0.05f, 0.06f, 0.1f), Swatches.Iron, 1, 0.01f);
        }
    }
}