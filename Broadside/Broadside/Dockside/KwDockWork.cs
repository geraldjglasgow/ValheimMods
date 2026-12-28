using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// The big work pieces among the code-made decorations (<see cref="KwDockPen"/>): the pit saw (a log on two high
    /// trestles, sawn into boards half its length, the long saw standing in the cut) and the figurehead bench (a carver's
    /// bench with a dragon's head propped on it, the carved head of the ships' post caps, <see cref="KwCapHeads"/>, among
    /// chips and chisels). In the piece's frame, metres.
    /// </summary>
    public static class KwDockWork
    {
        private const float HeadSize = 0.6f;
        private static readonly float[] Sides = { -1f, 1f };

        private static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

        private static Vector2 P(float r, float y) => new Vector2(r, y);

        /// <summary>The pit saw: the log along x, the sawn end at +x.</summary>
        public static void PitSaw(KwDockPen pen)
        {
            foreach (float x in new[] { -1.35f, 1.35f })
                Trestle(pen, x);
            pen.Pole(KwDockLook.Dark, V(-1.95f, 1.53f, 0f), V(0.05f, 1.53f, 0f), 0.2f, 0.19f, 10, KwDockLook.Pale);
            foreach ((float z, float high, float end) in new[] { (-0.135f, 0.26f, 1.94f), (-0.065f, 0.35f, 1.97f), (0.005f, 0.37f, 1.93f), (0.075f, 0.35f, 1.96f), (0.14f, 0.24f, 1.95f) })
                pen.Beam(KwDockLook.Pale, V(0.04f, 1.53f, z), V(end, 1.53f, z * 1.25f), 0.045f, high, Vector3.up, 0.006f);
            foreach (float x in new[] { -1.6f, -1.1f })
                pen.Rope(new[] { V(x, 1.33f, -0.17f), V(x, 1.6f, -0.2f), V(x, 1.745f, 0f), V(x, 1.6f, 0.2f), V(x, 1.33f, 0.17f) }, 0.016f);
            Saw(pen);
            pen.Turned(KwDockLook.Pale, V(0.1f, 0f, 0.02f), Vector3.up, new[] { P(0.55f, 0f), P(0.4f, 0.05f), P(0.16f, 0.13f), P(0f, 0.16f) }, 11, 0.8f);
            pen.Beam(KwDockLook.Wood, V(-1.75f, 0.03f, 0.84f), V(1.5f, 0.03f, 0.87f), 0.2f, 0.05f, Vector3.up, 0.006f);
            pen.Beam(KwDockLook.Wood, V(-1.6f, 0.078f, 0.86f), V(1.62f, 0.078f, 0.84f), 0.2f, 0.045f, Vector3.up, 0.006f);
        }

        // A trestle across z: two splayed legs a side, a top beam and a rail, blocks holding the log.
        private static void Trestle(KwDockPen pen, float x)
        {
            pen.Beam(KwDockLook.Wood, V(x, 1.25f, -0.62f), V(x, 1.25f, 0.62f), 0.16f, 0.16f, Vector3.up, 0.02f);
            pen.Beam(KwDockLook.Wood, V(x, 0.45f, -0.61f), V(x, 0.45f, 0.61f), 0.07f, 0.07f, Vector3.up, 0.01f);
            foreach (float z in Sides)
            {
                foreach (float side in Sides)
                    pen.Beam(KwDockLook.Wood, V(x + side * 0.27f, 0f, z * 0.68f), V(x + side * 0.05f, 1.2f, z * 0.48f), 0.1f, 0.1f, Vector3.right, 0.014f);
                pen.Beam(KwDockLook.Wood, V(x - 0.2f, 0.45f, z * 0.61f), V(x + 0.2f, 0.45f, z * 0.61f), 0.05f, 0.09f, Vector3.up, 0.008f);
                pen.Box(KwDockLook.Dark, V(x - 0.07f, 1.33f, z * 0.24f - 0.05f), V(x + 0.07f, 1.45f, z * 0.24f + 0.05f), 0.015f);
            }
        }

        // The long saw upright in the cut, a handle across each end.
        private static void Saw(KwDockPen pen)
        {
            pen.In(V(0.1f, 0f, 0.035f), 0f, 0f, 4f);
            pen.Beam(KwDockLook.Iron, V(0f, 0.55f, 0f), V(0f, 2.05f, 0f), 0.012f, 0.13f, Vector3.right);
            for (int tooth = 0; tooth < 14; tooth++)
                pen.Beam(KwDockLook.Iron, V(0.06f, 0.62f + tooth * 0.1f, 0f), V(0.085f, 0.6f + tooth * 0.1f, 0f), 0.01f, 0.05f, Vector3.up);
            pen.Pole(KwDockLook.Wood, V(0f, 2.05f, -0.24f), V(0f, 2.05f, 0.24f), 0.026f, 0.022f, 7);
            pen.Pole(KwDockLook.Wood, V(0f, 0.55f, -0.2f), V(0f, 0.55f, 0.2f), 0.024f, 0.022f, 7);
            pen.Home();
        }

        /// <summary>The carver's bench, its blocks, tools and chips; the head is put on it after (<see cref="Figurehead"/>).</summary>
        public static void FigureBench(KwDockPen pen)
        {
            foreach (float z in new[] { -0.19f, 0.19f })
                pen.Beam(KwDockLook.Wood, V(-1.05f, 0.76f, z), V(1.05f, 0.76f, z), 0.36f, 0.1f, Vector3.up, 0.014f);
            foreach (float x in new[] { -0.85f, 0.85f })
            {
                foreach (float z in Sides)
                    pen.Beam(KwDockLook.Wood, V(x * 1.08f, 0f, z * 0.36f), V(x, 0.72f, z * 0.26f), 0.11f, 0.11f, Vector3.right, 0.016f);
                pen.Beam(KwDockLook.Wood, V(x, 0.62f, -0.34f), V(x, 0.62f, 0.34f), 0.09f, 0.12f, Vector3.up, 0.012f);
            }
            pen.Beam(KwDockLook.Wood, V(-0.86f, 0.24f, 0f), V(0.86f, 0.24f, 0f), 0.12f, 0.06f, Vector3.up, 0.01f);
            foreach (float x in new[] { -0.52f, 0.1f })
            {
                foreach (float z in Sides)
                    pen.Beam(KwDockLook.Dark, V(x - 0.07f, 0.855f, z * 0.13f), V(x + 0.07f, 0.855f, z * 0.13f), 0.08f, 0.1f, Vector3.up, 0.018f);
            }
            Tools(pen);
            Chips(pen);
        }

        // Chips on the bench's front edge and on the ground before it.
        private static void Chips(KwDockPen pen)
        {
            System.Random random = new System.Random(17);
            float Throw(float most) => ((float)random.NextDouble() * 2f - 1f) * most;
            for (int chip = 0; chip < 16; chip++)
            {
                bool up = chip < 6;
                pen.In(V(Throw(0.85f), up ? 0.816f : 0.008f, up ? 0.24f + Throw(0.07f) : 0.27f + Throw(0.2f)), Throw(12f), Throw(180f), Throw(12f));
                pen.Beam(KwDockLook.Pale, V(-0.035f, 0f, 0f), V(0.035f, 0f, 0f), 0.03f, 0.008f, Vector3.up);
            }
            pen.Home();
        }

        // A mallet and three chisels along the bench's front.
        private static void Tools(KwDockPen pen)
        {
            pen.In(V(0.76f, 0.86f, 0.0f), 0f, 62f);
            pen.Beam(KwDockLook.Dark, V(-0.08f, 0f, 0f), V(0.08f, 0f, 0f), 0.09f, 0.1f, Vector3.up, 0.014f);
            pen.Pole(KwDockLook.Wood, V(0f, 0f, 0.04f), V(0f, -0.03f, 0.3f), 0.016f, 0.018f, 6);
            foreach ((float x, float yaw) in new[] { (-0.98f, 80f), (-0.91f, 95f), (-0.84f, 86f) })
            {
                pen.In(V(x, 0.826f, 0.3f), 0f, yaw);
                pen.Pole(KwDockLook.Wood, V(0f, 0f, 0f), V(0.1f, 0f, 0f), 0.017f, 0.013f, 6);
                pen.Beam(KwDockLook.Iron, V(0.1f, 0f, 0f), V(0.24f, -0.006f, 0f), 0.022f, 0.007f, Vector3.up);
            }
            pen.Home();
        }

        /// <summary>
        /// The head laid along the bench on its blocks, its throat down and its snout up, the ships' carved dragon at six
        /// tenths of its size; the bench stays empty where the heads' bundle is not loaded.
        /// </summary>
        public static void Figurehead(GameObject model)
        {
            Mesh? head = KwCapMesh.Head(new KwCapSpec("dragon", KwCapForm.PostWidth, KwCapForm.PostDepth, 1f));
            Material? look = head != null ? KwHeadLooks.For(KwBiomeTiers.Meadows) : null;
            if (head == null || look == null)
                return;
            GameObject carved = new GameObject("figurehead");
            carved.transform.SetParent(model.transform, false);
            // its height along the bench to the right, the way it looks up
            carved.transform.localPosition = V(-0.66f, 1.0f, 0f);
            carved.transform.localRotation = Quaternion.LookRotation(Vector3.up, V(1f, 0f, 0f));
            carved.transform.localScale = Vector3.one * HeadSize;
            carved.AddComponent<MeshFilter>().sharedMesh = head;
            carved.AddComponent<MeshRenderer>().sharedMaterial = look;
        }
    }
}
