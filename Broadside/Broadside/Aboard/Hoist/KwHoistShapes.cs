using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// The deck hoist's meshes, in kit axes (x along the jib, y left, z up, metres; the origin on the deck under the mast),
    /// each moving part's about its own axle: the step the mast turns in; the mast with its jib, strut and stay, and the
    /// console the operator stands at behind it; the windlass ahead of the mast, driven by the crank's wheel on its left; the
    /// traveller on the jib; the block and hook hanging from it. The jib is high enough for a slung crate to pass over a
    /// ship's railing.
    /// </summary>
    public static class KwHoistShapes
    {
        public const float Drum = 0.15f, RestDrop = 1.2f, HookDepth = 0.36f;
        private const float Jib = 3.85f, JibEnd = 4.95f;

        public static readonly Vector3 Operator = new Vector3(-0.78f, 0f, 0.02f), Pulley = new Vector3(0.2f, 0f, Jib - 0.17f);
        public static readonly Vector3 DrumAt = new Vector3(0.27f, 0f, 1.1f), CrankAt = new Vector3(-0.01f, 0f, 1.1f), CrankGrip = new Vector3(0f, 0.41f, -0.17f);
        public static readonly Vector3 TravellerAt = new Vector3(1.5f, 0f, Jib);

        // The plane the two gears run in, left of the mast.
        private const float GearIn = 0.2f, GearOut = 0.24f;

        private static readonly float[] Sides = { 1f, -1f };

        /// <summary>The step: a bevelled bed and four chocks round the mast's foot.</summary>
        public static void Step(MeshBuilder b)
        {
            const float foot = 0.36f, top = 0.31f;
            Solid.Hexa(b, new[]
            {
                new Vector3(-foot, -foot, 0f), new Vector3(foot, -foot, 0f), new Vector3(foot, foot, 0f), new Vector3(-foot, foot, 0f),
                new Vector3(-top, -top, 0.12f), new Vector3(top, -top, 0.12f), new Vector3(top, top, 0.12f), new Vector3(-top, top, 0.12f),
            });
            foreach (float s in Sides)
            {
                Solid.Box(b, new Vector3(-0.1f, Mathf.Min(s * 0.13f, s * 0.26f), 0.12f), new Vector3(0.1f, Mathf.Max(s * 0.13f, s * 0.26f), 0.24f));
                Solid.Box(b, new Vector3(Mathf.Min(s * 0.13f, s * 0.26f), -0.1f, 0.12f), new Vector3(Mathf.Max(s * 0.13f, s * 0.26f), 0.1f, 0.24f));
            }
        }

        public static void StepIrons(MeshBuilder b)
        {
            KwRound.Ring(b, new Vector3(0f, 0f, 0.25f), Vector3.forward, 0.135f, 0.018f, 16, 5);
            foreach (float x in Sides)
            {
                foreach (float y in Sides)
                    KwRound.Taper(b, new Vector3(x * 0.25f, y * 0.25f, 0.12f), new Vector3(x * 0.25f, y * 0.25f, 0.145f), 0.026f, 0.016f, 6);
            }
        }

        /// <summary>The mast, the jib on its strut, and the console: a shelf behind the mast on two brackets, the windlass's cheeks ahead of it.</summary>
        public static void Spars(MeshBuilder b)
        {
            KwRound.Taper(b, new Vector3(0f, 0f, 0.13f), new Vector3(0f, 0f, 4.35f), 0.115f, 0.08f, 12);
            Solid.Box(b, new Vector3(-0.3f, -0.05f, Jib - 0.075f), new Vector3(JibEnd, 0.05f, Jib + 0.065f));
            Solid.Log(b, new Vector3(0.06f, 0f, 2.75f), new Vector3(1.15f, 0f, Jib - 0.09f), 0.05f, 8);
            Solid.Box(b, new Vector3(-0.33f, -0.34f, 0.94f), new Vector3(-0.08f, 0.24f, 0.985f));
            foreach (float s in Sides)
            {
                Solid.Log(b, new Vector3(-0.09f, s * 0.08f, 0.66f), new Vector3(-0.28f, s * 0.14f, 0.94f), 0.025f, 6);
                Solid.Box(b, new Vector3(0f, Mathf.Min(s * 0.15f, s * 0.185f), 1.02f), new Vector3(0.35f, Mathf.Max(s * 0.15f, s * 0.185f), 1.18f));
            }
        }

        /// <summary>The bands on the mast and jib, the stay from the masthead to the jib's end, and the stop there.</summary>
        public static void Bands(MeshBuilder b)
        {
            foreach (float z in new[] { 1.24f, 2.7f, Jib - 0.13f, Jib + 0.07f, 4.24f })
                Solid.Log(b, new Vector3(0f, 0f, z), new Vector3(0f, 0f, z + 0.06f), Mathf.Lerp(0.125f, 0.092f, z / 4.35f), 14);
            Solid.Log(b, new Vector3(0.06f, 0f, 4.27f), new Vector3(JibEnd - 0.25f, 0f, Jib + 0.07f), 0.014f, 6);
            foreach (float x in new[] { 1.1f, JibEnd - 0.29f, JibEnd - 0.05f })
                Solid.Box(b, new Vector3(x, -0.058f, Jib - 0.083f), new Vector3(x + 0.05f, 0.058f, Jib + 0.073f));
            KwRound.Ring(b, Pulley, new Vector3(0f, 1f, 0f), 0.06f, 0.016f, 12, 5);
            Solid.Log(b, Pulley + new Vector3(0f, -0.03f, 0f), Pulley + new Vector3(0f, 0.03f, 0f), 0.055f, 12);
        }

        /// <summary>The windlass about its axle: the barrel, wound with its rope, two flanges and the axle out to the gears.</summary>
        public static void DrumShape(MeshBuilder b)
        {
            Solid.Log(b, new Vector3(0f, -0.12f, 0f), new Vector3(0f, 0.12f, 0f), Drum - 0.03f, 12);
            for (int i = 0; i < 6; i++)
                KwRound.Ring(b, new Vector3(0f, -0.09f + i * 0.036f, 0f), new Vector3(0f, 1f, 0f), Drum - 0.022f, 0.018f, 14, 5);
            foreach (float s in Sides)
                Solid.Log(b, new Vector3(0f, s * 0.12f, 0f), new Vector3(0f, s * 0.142f, 0f), Drum + 0.05f, 14);
            Solid.Log(b, new Vector3(0f, -0.2f, 0f), new Vector3(0f, GearOut + 0.02f, 0f), 0.022f, 8);
        }

        /// <summary>A toothed wheel in the gears' plane, its pitch radius and its teeth.</summary>
        public static void Gear(MeshBuilder b, float radius, int teeth)
        {
            Solid.Log(b, new Vector3(0f, GearIn, 0f), new Vector3(0f, GearOut, 0f), radius - 0.016f, Mathf.Max(12, teeth));
            for (int i = 0; i < teeth; i++)
            {
                float a = (i + 0.5f) * 2f * Mathf.PI / teeth;
                Vector3 out1 = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)), along = new Vector3(-out1.z, 0f, out1.x) * 0.012f;
                Vector3 r0 = out1 * (radius - 0.02f), r1 = out1 * (radius + 0.014f), y0 = new Vector3(0f, GearIn + 0.004f, 0f), y1 = new Vector3(0f, GearOut - 0.004f, 0f);
                Solid.Hexa(b, new[]
                {
                    r0 - along + y0, r1 - along * 0.6f + y0, r1 + along * 0.6f + y0, r0 + along + y0,
                    r0 - along + y1, r1 - along * 0.6f + y1, r1 + along * 0.6f + y1, r0 + along + y1,
                });
            }
        }

        /// <summary>The crank on the wheel's axle: its shaft through the mast, its arm and its handle.</summary>
        public static void Crank(MeshBuilder b)
        {
            Solid.Log(b, new Vector3(0f, 0.1f, 0f), new Vector3(0f, 0.31f, 0f), 0.02f, 8);
            Solid.Box(b, new Vector3(-0.018f, 0.29f, -0.19f), new Vector3(0.018f, 0.315f, 0.03f));
            Solid.Log(b, new Vector3(0f, 0.31f, -0.17f), new Vector3(0f, 0.48f, -0.17f), 0.017f, 8);
        }

        /// <summary>The slewing pinion against the step's hoop, turning about its upright.</summary>
        public static void Pinion(MeshBuilder b)
        {
            for (int i = 0; i < 8; i++)
            {
                float a = i * Mathf.PI / 4f;
                Vector3 at = new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f) * 0.045f;
                Solid.Log(b, at + new Vector3(0f, 0f, 0.05f), at + new Vector3(0f, 0f, 0.1f), 0.012f, 5);
            }
            Solid.Log(b, new Vector3(0f, 0f, 0.05f), new Vector3(0f, 0f, 0.1f), 0.042f, 10);
        }

        /// <summary>A lever about its foot in the console, a knob at its top.</summary>
        public static void Lever(MeshBuilder b)
        {
            KwRound.Taper(b, new Vector3(0f, 0f, -0.04f), new Vector3(0f, 0f, 0.25f), 0.016f, 0.011f, 8);
            KwCannonParts.Ball(b, new Vector3(0f, 0f, 0.27f), 0.028f, 5, 8);
        }

        public static void Latch(MeshBuilder b)
        {
            KwRound.Taper(b, new Vector3(0f, 0f, -0.04f), new Vector3(0f, 0f, 0.12f), 0.014f, 0.01f, 8);
            Solid.Log(b, new Vector3(0f, -0.035f, 0.13f), new Vector3(0f, 0.035f, 0.13f), 0.014f, 8);
        }

        /// <summary>The traveller about the jib's middle: a cheek each side, and the eye under it the rope's block hangs in.</summary>
        public static void Traveller(MeshBuilder b)
        {
            foreach (float s in Sides)
                Solid.Box(b, new Vector3(-0.1f, Mathf.Min(s * 0.06f, s * 0.08f), -0.13f), new Vector3(0.1f, Mathf.Max(s * 0.06f, s * 0.08f), 0.14f));
            Solid.Log(b, new Vector3(0f, -0.08f, -0.11f), new Vector3(0f, 0.08f, -0.11f), 0.018f, 8);
            KwRound.Ring(b, new Vector3(0f, 0f, -0.135f), new Vector3(0f, 1f, 0f), 0.03f, 0.009f, 10, 5);
        }

        /// <summary>The roller it runs on, over the jib.</summary>
        public static void Roller(MeshBuilder b) => Solid.Log(b, new Vector3(0f, -0.055f, 0f), new Vector3(0f, 0.055f, 0f), 0.034f, 12);

        /// <summary>The block the hook hangs in, from its top.</summary>
        public static void Block(MeshBuilder b)
        {
            Solid.Box(b, new Vector3(-0.06f, -0.045f, -0.17f), new Vector3(0.06f, 0.045f, -0.01f));
            Solid.Log(b, new Vector3(0f, -0.055f, -0.09f), new Vector3(0f, 0.055f, -0.09f), 0.04f, 10);
        }

        /// <summary>The hook: its shank under the block and its bowl, a rope resting at <see cref="HookDepth"/>.</summary>
        public static void Hook(MeshBuilder b)
        {
            const float round = 0.07f, thick = 0.016f;
            Vector3 centre = new Vector3(0f, 0f, -HookDepth + round - thick);
            Vector3 last = centre + new Vector3(0f, 0f, round);
            Solid.Log(b, new Vector3(0f, 0f, -0.16f), last, thick, 8);
            for (int i = 1; i <= 9; i++)
            {
                float a = Mathf.PI / 2f - i * (Mathf.PI * 1.35f / 9f);
                Vector3 next = centre + new Vector3(Mathf.Cos(a) * round, 0f, Mathf.Sin(a) * round);
                Solid.Log(b, last, next, thick, 8);
                last = next;
            }
        }
    }
}
