using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Garden
{
    /// <summary>
    /// A flowering vine on timber: bare stems from the ground up, clumps of leaves that grow thicker the higher they climb, and
    /// single flowers on top of them.
    /// </summary>
    internal static class Vines
    {
        // How far apart the clumps sit on a stem, and how far the lowest one is from the ground (a share of the climb).
        private const float Step = 0.16f, Bare = 0.08f;

        /// <summary>
        /// One vine along a path, its leaves facing a way: they stand off its stem by as much as the spread, more so toward the top,
        /// where they are also biggest. So many of its clumps (a share of 1) carry a flower.
        /// </summary>
        public static void Climb(Shape s, Vector3 way, float spread, float size, float blooming, params Vector3[] path)
        {
            float length = 0f, run = 0f;
            for (int i = 1; i < path.Length; i++)
                length += Vector3.Distance(path[i - 1], path[i]);
            for (int i = 1; i < path.Length; i++)
            {
                Vector3 from = path[i - 1], along = path[i] - from;
                float stretch = along.magnitude;
                // Each stem a little before the last, so that where they cross at a bend no two lie in one plane.
                Stem(s, from + way * (0.004f * i), path[i] + way * (0.004f * i), way);
                for (float at = s.Vary(0f, Step); at < stretch; at += Step * s.Vary(0.8f, 1.2f))
                {
                    float share = (run + at) / length;
                    if (share >= Bare)
                        Leaf(s, from + along * (at / stretch), way, Vector3.Cross(way, along).normalized, spread * (0.35f + 0.65f * share), size * (0.55f + 0.45f * share), blooming);
                }
                run += stretch;
            }
        }

        // A clump somewhere beside its place on the stem, perhaps with a flower.
        private static void Leaf(Shape s, Vector3 stem, Vector3 way, Vector3 side, float spread, float size, float blooming)
        {
            Vector3 at = stem + side * (s.Vary(-1f, 1f) * spread);
            Clump(s, at, way, size);
            if (s.Vary(0f, 1f) < blooming)
                Flower(s, at + way * (0.03f + size * 0.12f) + side * s.Vary(-0.1f, 0.1f), way + new Vector3(0f, 0.3f, 0f));
        }

        /// <summary>A clump of leaves at a place, turned any way round and leaning a little.</summary>
        public static void Clump(Shape s, Vector3 at, Vector3 way, float size)
        {
            Frame frame = Leafage.Facing(at + way * s.Vary(0f, 0.05f), way).TurnZ(s.Vary(0f, 360f)).TurnX(s.Vary(-22f, 22f)).TurnY(s.Vary(-22f, 22f));
            Leafage.Card(s, Sprig.Clump, frame, size * s.Vary(0.72f, 1.22f));
        }

        /// <summary>One flower at a place, yellow or, more often, white.</summary>
        public static void Flower(Shape s, Vector3 at, Vector3 way)
        {
            Frame frame = Leafage.Facing(at, way).TurnZ(s.Vary(0f, 360f)).TurnX(s.Vary(-25f, 25f)).TurnY(s.Vary(-25f, 25f));
            Leafage.Card(s, s.Random.Next(3) == 0 ? Sprig.Yellow : Sprig.White, frame, s.Vary(0.85f, 1.15f));
        }

        // Bare stems from a to b, facing the way.
        private static void Stem(Shape s, Vector3 a, Vector3 b, Vector3 way)
        {
            Vector3 along = (b - a).normalized, across = Vector3.Cross(way, along).normalized;
            Frame frame = new Frame((a + b) * 0.5f, along, across, Vector3.Cross(along, across));
            Leafage.Strip(s, Sprig.Stems, frame, new Vector2(Vector3.Distance(a, b) + 0.06f, s.Vary(0.13f, 0.18f)));
        }
    }
}
