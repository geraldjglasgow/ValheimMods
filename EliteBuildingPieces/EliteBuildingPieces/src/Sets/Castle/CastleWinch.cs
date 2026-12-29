using System.Collections.Generic;
using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Castle
{
    /// <summary>
    /// The winch's shape: a windlass on two timber trestles, a rope drum between them with a crank at each end. The drum and
    /// its cranks are one moving part, turned about x by <see cref="GateWinch"/>. It stands on the floor, its pivot at its foot.
    /// </summary>
    public static class CastleWinch
    {
        /// <summary>The moving part's name.</summary>
        public const string Drum = "drum";

        private const float Height = 0.95f, Trestle = 0.6f, RopeAt = 0.2f;

        private static readonly Swatch Rope =
            new Swatch(Look.Of("Cart", "cart_rope"), Rect.MinMaxRect(0f, 0.45f, 1f, 0.55f), false, 1.4f, 100f, true);

        public static void Winch(Shape s)
        {
            foreach (float side in new[] { 1f, -1f })
                Stand(s, side * Trestle);
            s.Beam(new Vector3(-Trestle, 0.2f, 0f), new Vector3(Trestle, 0.2f, 0f), 0.15f, 0.17f, Swatches.Plank);
            float hang = -RopeAt - 0.035f;
            s.Sweep(new[] { new Vector3(0.1f, Height, hang), new Vector3(0.1f, 0.5f, hang + 0.01f), new Vector3(0.1f, 0.21f, -0.05f) }, _ => 0.035f, Rope, 6);
            Drums(s.Node(Drum, Frame.At(0f, Height, 0f)));
            s.Collider(Frame.At(0f, Height, 0f), new Vector3(Trestle * 2f, 0.46f, 0.46f));
            s.Collider(Frame.At(0f, 0.2f, 0f), new Vector3(Trestle * 2f, 0.17f, 0.15f));
            foreach ((float x, float z) in new[] { (1f, 1f), (1f, -1f), (-1f, 1f), (-1f, -1f) })
                s.Snap("bottom", x * 0.7f, 0f, z * 0.5f);
        }

        private static void Stand(Shape s, float x)
        {
            const float thick = 0.16f;
            s.Beam(new Vector3(x, thick * 0.5f, -0.52f), new Vector3(x, thick * 0.5f, 0.52f), 0.2f, thick, Swatches.Plank, 0.025f);
            foreach (float z in new[] { 1f, -1f })
                s.Beam(new Vector3(x, 0.08f, z * 0.4f), new Vector3(x, Height + 0.1f, z * 0.07f), thick, 0.13f, Swatches.Plank, 0.02f, new Vector3(1f, 0f, 0f));
            s.Box(Frame.At(x, Height, 0f), new Vector3(0.19f, 0.34f, 0.34f), Swatches.Plank, 1, 0.03f);
            s.Box(Frame.At(x, Height + 0.13f, 0f), new Vector3(0.21f, 0.07f, 0.37f), Swatches.Iron, 2, 0.01f);
            s.Collider(Frame.At(x, 0.08f, 0f), new Vector3(0.2f, 0.16f, 1.04f));
            s.Collider(Frame.At(x, 0.6f, 0f), new Vector3(0.16f, 1.04f, 0.5f));
        }

        // In the drum's frame: the axle along x.
        private static void Drums(Shape s)
        {
            s.Log(new Vector3(-0.78f, 0f, 0f), new Vector3(0.78f, 0f, 0f), 0.075f, 0.075f, Swatches.Bark, 8);
            s.Log(new Vector3(-0.42f, 0f, 0f), new Vector3(0.42f, 0f, 0f), 0.16f, 0.16f, Swatches.Bark, 10);
            foreach (float side in new[] { 1f, -1f })
            {
                s.Log(new Vector3(side * 0.37f, 0f, 0f), new Vector3(side * 0.44f, 0f, 0f), 0.29f, 0.29f, Swatches.Bark, 10);
                Crank(s, side);
            }
            Coil(s);
        }

        private static void Crank(Shape s, float side)
        {
            const float arm = 0.36f;
            float x = side * 0.76f, end = side * arm;
            s.Box(Frame.At(x, end * 0.5f, 0f), new Vector3(0.06f, arm + 0.12f, 0.09f), Swatches.Iron, 1, 0.012f);
            s.Log(new Vector3(x, end, 0f), new Vector3(x + side * 0.3f, end, 0f), 0.04f, 0.045f, Swatches.Bark, 7);
        }

        // The rope wound on the drum, side by side from cheek to cheek.
        private static void Coil(Shape s)
        {
            const int turns = 9, steps = 9;
            const float radius = 0.036f;
            List<Vector3> path = new List<Vector3>();
            for (int i = 0; i <= turns * steps; i++)
            {
                float turn = (float)i / steps, a = turn * 2f * Mathf.PI;
                path.Add(new Vector3((turn / turns - 0.5f) * 0.66f, Mathf.Cos(a) * RopeAt, Mathf.Sin(a) * RopeAt));
            }
            s.Sweep(path, _ => radius, Rope, 5);
        }
    }
}
