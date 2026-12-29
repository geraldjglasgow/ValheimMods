using EliteBuildingPieces.Kit;
using EliteBuildingPieces.Sets.Crossings;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Grounds
{
    /// <summary>
    /// The rope ferry's post: one stout log driven deep into the bank, held at its foot by two crossed logs, the ferry's rope
    /// made fast round it at hand height (<see cref="Tie"/>) and a coil of it on a peg. The same from every side: the rope may
    /// leave any way. Its origin is on the ground at its middle.
    /// </summary>
    public static class FerryPostShape
    {
        /// <summary>How high the ferry's rope is tied.</summary>
        public const float Tie = 1.36f;

        private const float Under = -1.2f, Top = 2.02f, Thick = 0.21f, Foot = 0.13f;

        public static void Build(Shape s)
        {
            BridgePostShape.Timber(s, new Vector3(0f, Under, 0f), new Vector3(0.015f, Top, -0.01f), Thick);
            BridgePostShape.Timber(s, new Vector3(-0.95f, 0.02f, 0.27f), new Vector3(0.95f, 0.05f, 0.27f), Foot);
            BridgePostShape.Timber(s, new Vector3(-0.95f, 0.05f, -0.27f), new Vector3(0.95f, 0.02f, -0.27f), Foot);
            BridgePostShape.Timber(s, new Vector3(0.3f, 0.2f, -0.8f), new Vector3(0.3f, 0.23f, 0.8f), Foot * 0.86f);
            BridgePostShape.Timber(s, new Vector3(-0.3f, 0.23f, -0.8f), new Vector3(-0.3f, 0.2f, 0.8f), Foot * 0.86f);
            Ropes.Wind(s, Frame.At(0.008f, Tie, -0.006f), Thick + 0.026f, 0.036f, 5);
            Ropes.Wind(s, Frame.At(0.013f, Top - 0.24f, -0.008f), Thick + 0.02f, 0.028f, 2);
            foreach (float x in new[] { -0.3f, 0.3f })
            {
                foreach (float z in new[] { -0.27f, 0.27f })
                    Lash(s, new Vector3(x, 0.12f, z));
            }
            Coil(s, new Vector3(Thick + 0.02f, 0.98f, 0f));
            s.Collider(Frame.At(0f, (Under + Top) * 0.5f, 0f), new Vector3(Thick * 1.9f, Top - Under, Thick * 1.9f), true);
            s.Collider(Frame.At(0f, 0.1f, 0f), new Vector3(1.8f, 0.3f, 0.8f), true);
            s.Snap("bottom", 1f, 0f, 0f);
            s.Snap("bottom", -1f, 0f, 0f);
            s.Snap("center", 0f, 0f, 0f);
        }

        // A turn of rope slantwise over a crossing.
        private static void Lash(Shape s, Vector3 at)
        {
            const float r = 0.2f;
            Vector3[] loop = new Vector3[8];
            for (int i = 0; i < loop.Length; i++)
            {
                float a = i * 2f * Mathf.PI / loop.Length;
                loop[i] = at + new Vector3(Mathf.Cos(a) * r * 0.8f, Mathf.Sin(a) * r * 1.16f, Mathf.Cos(a) * r * 0.8f);
            }
            Ropes.Lay(s, loop, 0.028f, 5, true);
        }

        // Rope to spare, on a peg.
        private static void Coil(Shape s, Vector3 at)
        {
            s.Log(at + new Vector3(-0.08f, 0f, 0f), at + new Vector3(0.14f, 0.035f, 0f), 0.034f, 0.03f, Swatches.Bark, 6);
            for (int i = 0; i < 3; i++)
            {
                float wide = 0.14f + i * 0.02f, tall = 0.24f + i * 0.022f;
                Vector3[] loop = new Vector3[12];
                for (int k = 0; k < loop.Length; k++)
                {
                    float a = k * 2f * Mathf.PI / loop.Length;
                    loop[k] = new Vector3(at.x + 0.03f + i * 0.036f, at.y + 0.055f - tall + Mathf.Cos(a) * tall, at.z + Mathf.Sin(a) * wide * (1.15f - 0.35f * Mathf.Cos(a)));
                }
                Ropes.Lay(s, loop, 0.031f, 5, true);
            }
        }
    }
}
