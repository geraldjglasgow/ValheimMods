using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Timberwood
{
    /// <summary>
    /// The shuttered window: a 2 m stave wall with two slimmer posts and, between them, an opening on a heavy sill that a
    /// pair of boarded shutters closes. The game's window shutter does the work (use, ward, sounds, the state everyone
    /// sees), the two leaves follow it (<see cref="Leaves"/>).
    /// </summary>
    public static class TimberWindow
    {
        private const float Inside = 0.42f, Post = 0.3f, Low = -0.28f, High = 0.64f, Beam = 0.13f;

        public static void Window(Shape s)
        {
            const float outer = Inside + Post;
            foreach (float side in new[] { -1f, 1f })
            {
                Staves.Board(s, Mathf.Min(side, side * (outer - 0.03f)), Mathf.Max(side, side * (outer - 0.03f)), -1f, 1f);
                foreach (float y in new[] { -0.635f, 0.635f })
                    Staves.Rail(s, Mathf.Min(side, side * (outer - 0.03f)), Mathf.Max(side, side * (outer - 0.03f)), y);
                Staves.Post(s, side * (Inside + Post * 0.5f), -0.985f, Post, 2f, 0.46f);
                s.Collider(Frame.At(side * (1f + Inside) * 0.5f, 0f, 0f), new Vector3(1f - Inside, 2f, 0.3f), true);
                Leaf(s.Node(side < 0f ? "door_left" : "door_right", Frame.At(side * (Inside - 0.005f), 0f, 0f)), -side);
            }
            Filling(s, -1f, Low - Beam + 0.03f);
            Filling(s, High + Beam - 0.03f, 1f);
            Across(s, Low - Beam * 0.5f, 0.52f);
            Across(s, High + Beam * 0.5f, 0.36f);
            s.Collider(Frame.At(0f, (Low - 1f) * 0.5f, 0f), new Vector3(Inside * 2f, Low + 1f, 0.3f), true);
            s.Collider(Frame.At(0f, (High + 1f) * 0.5f, 0f), new Vector3(Inside * 2f, 1f - High, 0.3f), true);
            Staves.Corners(s, 1f, -1f, 1f);
        }

        // Three boards between the posts, below the sill or above the head.
        private static void Filling(Shape s, float bottom, float top)
        {
            const float wide = (Inside + 0.02f) * 2f / 3f;
            for (int i = 0; i < 3; i++)
                Staves.Board(s, -Inside - 0.027f + wide * i, -Inside - 0.013f + wide * (i + 1), bottom, top);
        }

        private static void Across(Shape s, float y, float deep) =>
            s.Box(Frame.At(0f, y, 0f), new Vector3(Inside * 2f + 0.04f, Beam, deep), Swatches.TimberBoard, 0, 0.025f);

        // In its hinge's frame: the leaf hangs toward the window's middle (way: +x or -x).
        private static void Leaf(Shape s, float way)
        {
            const float wide = Inside - 0.015f, bottom = Low + 0.01f, top = High - 0.01f, half = wide * 0.5f;
            for (int i = 0; i < 2; i++)
                Staves.Board(s, Mathf.Min(way * half * i, way * half * (i + 1)), Mathf.Max(way * half * i, way * half * (i + 1)), bottom, top, 0.08f);
            foreach (float y in new[] { bottom + 0.16f, top - 0.16f })
                s.Box(Frame.At(way * half, y, -0.06f), new Vector3(wide - 0.04f, 0.11f, 0.06f), Swatches.TimberBoard, 0, 0.022f);
            Lozenge(s, way * half, (bottom + top) * 0.5f);
            s.Collider(Frame.At(way * half, (bottom + top) * 0.5f, 0f), new Vector3(wide, top - bottom, 0.1f), true);
        }

        // A carved lozenge on either side, after the Scalewood walls' scales.
        private static void Lozenge(Shape s, float x, float y)
        {
            foreach (float z in new[] { -0.048f, 0.048f })
            {
                Vector3 size = new Vector3(0.2f, 0.32f, 0.04f);
                Solid solid = Solid.Box(size);
                for (int i = 0; i < 4; i++)
                    solid.Cut(new Vector3(0f, (i < 2 ? 0.5f : -0.5f) * size.y, 0f), new Vector3((i % 2 == 0 ? 1f : -1f) * size.y, (i < 2 ? 1f : -1f) * size.x, 0f));
                s.Add(solid, Frame.At(x, y, z), Swatches.DarkTimber);
            }
        }
    }
}