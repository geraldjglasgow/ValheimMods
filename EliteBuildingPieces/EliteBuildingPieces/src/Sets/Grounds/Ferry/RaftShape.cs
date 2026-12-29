using EliteBuildingPieces.Kit;
using EliteBuildingPieces.Sets.Crossings;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Grounds
{
    /// <summary>
    /// The ferry's raft: five logs under a deck of planks, and on its right side two stanchions with an iron ring each that
    /// the ferry's rope runs through (<see cref="RopeSide"/>, <see cref="RopeHigh"/>). It goes along its z; its origin is in
    /// its middle at the waterline.
    /// </summary>
    public static class RaftShape
    {
        /// <summary>Half its length and width, and its deck's height over the water.</summary>
        public const float HalfLong = 2.15f, HalfWide = 1.45f, Deck = 0.34f;

        /// <summary>Where the rope runs: beside the raft's middle, over the waterline, and through the rings at each end.</summary>
        public const float RopeSide = 1.33f, RopeHigh = 1.36f, RingZ = 1.72f;

        private const float LogThick = 0.24f, Plank = 0.075f;


        public static void Build(Shape s)
        {
            for (int i = 0; i < 5; i++)
            {
                float x = -1.16f + 0.58f * i, end = HalfLong + s.Vary(-0.1f, 0.06f);
                BridgePostShape.Timber(s, new Vector3(x, 0.01f, -end), new Vector3(x + s.Vary(-0.02f, 0.02f), 0.01f, end), LogThick);
            }
            Planks(s);
            foreach (float z in new[] { -RingZ, RingZ })
                Stanchion(s, z);
            Lashings(s);
            s.Collider(Frame.At(0f, Deck - 0.2f, 0f), new Vector3(HalfWide * 2f, 0.4f, HalfLong * 2f), true);
            foreach (float z in new[] { -RingZ, RingZ })
                s.Collider(Frame.At(RopeSide, 0.86f, z), new Vector3(0.15f, 1.1f, 0.15f), true);
            s.Collider(Frame.At(RopeSide, RopeHigh, 0f), new Vector3(0.1f, 0.1f, RingZ * 2f), true);
        }

        private static void Planks(Shape s)
        {
            const int count = 13;
            float deep = HalfLong * 2f / count;
            for (int i = 0; i < count; i++)
            {
                Frame at = Frame.At(s.Vary(-0.03f, 0.03f), Deck - Plank * 0.5f + s.Vary(-0.006f, 0.006f), -HalfLong + deep * (i + 0.5f)).TurnY(s.Vary(-0.25f, 0.25f));
                s.Box(at, new Vector3(HalfWide * 2f + s.Vary(-0.1f, 0.04f), Plank, deep + 0.012f), Swatches.Plank, 0, 0.012f);
            }
        }

        // A post through the deck with a ring on top the rope runs through, stayed by a short brace.
        private static void Stanchion(Shape s, float z)
        {
            BridgePostShape.Timber(s, new Vector3(RopeSide, 0.05f, z), new Vector3(RopeSide, RopeHigh - 0.04f, z), 0.08f);
            float inward = -Mathf.Sign(z);
            BridgePostShape.Timber(s, new Vector3(RopeSide, Deck - 0.03f, z + inward * 0.5f), new Vector3(RopeSide, 0.92f, z + inward * 0.03f), 0.05f);
            Vector3[] ring = new Vector3[10];
            for (int i = 0; i < ring.Length; i++)
            {
                float a = i * 2f * Mathf.PI / ring.Length;
                ring[i] = new Vector3(RopeSide + Mathf.Cos(a) * 0.1f, RopeHigh + Mathf.Sin(a) * 0.1f, z);
            }
            s.Sweep(ring, _ => 0.022f, Swatches.Iron, 6, true);
            Ropes.Wind(s, Frame.At(RopeSide, RopeHigh - 0.24f, z), 0.09f, 0.022f, 3);
        }

        // Rope over the outer logs' ends, where the deck is tied down.
        private static void Lashings(Shape s)
        {
            foreach (float x in new[] { -1.16f, 1.16f })
            {
                foreach (float z in new[] { -1.5f, 0f, 1.5f })
                {
                    Vector3[] loop = new Vector3[8];
                    for (int i = 0; i < loop.Length; i++)
                    {
                        float a = i * 2f * Mathf.PI / loop.Length;
                        loop[i] = new Vector3(x + Mathf.Cos(a) * 0.262f, 0.055f + Mathf.Sin(a) * 0.312f, z + Mathf.Cos(a) * 0.05f);
                    }
                    Ropes.Lay(s, loop, 0.028f, 5, true);
                }
            }
        }
    }
}
