using System;
using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Garden
{
    /// <summary>
    /// The trellises, 2 m square, in every wood: slats crossed on the slant in a frame, with a vine grown up them. One hangs in
    /// front of a wall (snapped to a wood wall it clears its boards; its own pivot lies in the wall), one stands on two posts and
    /// has leaves on both sides.
    /// </summary>
    internal static class Trellis
    {
        /// <summary>The wall trellis's lattice stands this far before the middle of the wall.</summary>
        private const float Before = -0.33f;

        private const float Edge = 0.996f, Rail = 0.11f, Pitch = 0.465f, Reach = 0.93f, Slat = 0.07f;
        private static readonly Vector3 into = new Vector3(0f, 0f, 1f);

        public static void OnWall(Shape s, Timber t)
        {
            Lattice(s, t, Before);
            foreach (float x in new[] { -1f, 1f })
            {
                t.Post(s, new Vector3(x * (Edge - Rail * 0.5f), 0.004f, Before), new Vector3(x * (Edge - Rail * 0.5f), 1.996f, Before), Rail, 0.1f, 0.014f);
                foreach (float y in new[] { 0.35f, 1.65f })
                    s.Box(Frame.At(x * 0.9f, y, -0.21f), new Vector3(0.1f, 0.13f, 0.16f), t.Frame);
            }
            Rails(s, t, Before, 0.004f + Rail * 0.5f, 1.996f - Rail * 0.5f, 0.092f);
            Grown(s, -into, Before - 0.07f, 1f);
            s.Collider(Frame.At(0f, 1f, -0.27f), new Vector3(2f, 2f, 0.24f), true);
            Corners(s);
        }

        public static void Free(Shape s, Timber t)
        {
            Lattice(s, t, 0f);
            foreach (float x in new[] { -1f, 1f })
            {
                float at = x * (Edge - 0.075f);
                t.Post(s, new Vector3(at, -0.3f, 0f), new Vector3(at, 2.1f, 0f), 0.15f, 0.15f, 0.02f);
            }
            Rails(s, t, 0f, 0.12f, 1.94f, 0.1f);
            Grown(s, -into, -0.07f, 0.85f);
            Grown(s, into, 0.07f, 0.85f);
            s.Collider(Frame.At(0f, 1f, 0f), new Vector3(2f, 2f, 0.2f), true);
            Corners(s);
        }

        private static void Corners(Shape s)
        {
            foreach (float x in new[] { -1f, 1f })
            {
                s.Snap("bottom", x, 0f, 0f);
                s.Snap("top", x, 2f, 0f);
            }
        }

        private static void Rails(Shape s, Timber t, float z, float low, float high, float deep)
        {
            foreach (float y in new[] { low, high })
                t.Post(s, new Vector3(-0.93f, y, z), new Vector3(0.93f, y, z), Rail, deep, 0.012f);
        }

        // Two layers of slats, one each way, let a little into each other.
        private static void Lattice(Shape s, Timber t, float z)
        {
            foreach (float way in new[] { -1f, 1f })
            {
                for (int i = -3; i <= 3; i++)
                {
                    float across = i * Pitch + s.Vary(-0.02f, 0.02f), from = Mathf.Max(-Reach, across - Reach), to = Mathf.Min(Reach, across + Reach);
                    float lean = s.Vary(-0.015f, 0.015f);
                    Vector3 a = new Vector3(from * way, 1f + from - across - lean, z + way * 0.015f), b = new Vector3(to * way, 1f + to - across + lean, z + way * 0.015f);
                    if (t.Round)
                        s.Sweep(new[] { a, b }, _ => Slat * 0.42f, t.Frame, 5);
                    else
                        s.Beam(a, b, Slat * s.Vary(0.9f, 1.1f), 0.034f, t.Board, 0f);
                }
            }
        }

        // Two vines from the foot of the lattice; the slats stay to be seen between them and at the outer edges.
        private static void Grown(Shape s, Vector3 way, float z, float size)
        {
            float side = way.z < 0f ? 1f : -1f;
            Vector3 At(float x, float y) => new Vector3(x * side, y, z);
            Vines.Climb(s, way, 0.3f, 0.62f * size, At(-0.62f, -0.05f), At(-0.5f, 0.55f), At(-0.68f, 1.15f), At(-0.32f, 1.72f), At(0.2f, 1.88f));
            Vines.Climb(s, way, 0.24f, 0.56f * size, At(0.7f, -0.05f), At(0.55f, 0.5f), At(0.74f, 1f), At(0.58f, 1.6f));
            Vines.Flowers(s, 11, () =>
            {
                float high = s.Vary(0.45f, 1.9f), x = s.Random.Next(2) == 0 ? s.Vary(-0.85f, -0.3f) : s.Vary(0.4f, 0.85f);
                return (At(high > 1.6f ? s.Vary(-0.8f, 0.8f) : x, high) + way * 0.1f, way + new Vector3(0f, 0.3f, 0f));
            });
        }
    }
}
