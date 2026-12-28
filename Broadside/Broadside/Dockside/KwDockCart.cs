using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// The handcart among the code-made decorations (<see cref="KwDockPen"/>): a boarded bed with low sides on two spoked
    /// wheels and two props, its handles to the front, a keg, a coil of rope and planks on it. It only stands there: it is no
    /// cart of the game's. In the piece's frame, metres.
    /// </summary>
    public static class KwDockCart
    {
        private static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

        public static void Handcart(KwDockPen pen)
        {
            foreach (float side in new[] { -1f, 1f })
            {
                pen.Beam(KwDockLook.Wood, V(side * 0.36f, 0.52f, -0.78f), V(side * 0.36f, 0.56f, 1.28f), 0.07f, 0.09f, Vector3.up, 0.012f);
                pen.Pole(KwDockLook.Wood, V(side * 0.36f, 0.56f, 1.2f), V(side * 0.36f, 0.57f, 1.42f), 0.026f, 0.022f, 6);
                pen.Beam(KwDockLook.Wood, V(side * 0.36f, 0f, 0.62f), V(side * 0.36f, 0.5f, 0.56f), 0.06f, 0.06f, Vector3.right, 0.01f);
                pen.Beam(KwDockLook.Wood, V(side * 0.42f, 0.72f, -0.78f), V(side * 0.42f, 0.72f, 0.66f), 0.03f, 0.2f, Vector3.up, 0.005f);
                Wheel(pen, V(side * 0.53f, 0.42f, -0.12f));
            }
            for (int board = 0; board < 6; board++)
                pen.Beam(KwDockLook.Wood, V(-0.42f, 0.595f, -0.66f + board * 0.24f), V(0.42f, 0.595f, -0.66f + board * 0.24f), 0.225f, 0.035f, Vector3.up, 0.004f);
            pen.Beam(KwDockLook.Wood, V(-0.42f, 0.72f, -0.78f), V(0.42f, 0.72f, -0.78f), 0.03f, 0.2f, Vector3.up, 0.005f);
            pen.Pole(KwDockLook.Iron, V(-0.62f, 0.42f, -0.12f), V(0.62f, 0.42f, -0.12f), 0.024f, 0.024f, 6);
            pen.Beam(KwDockLook.Wood, V(-0.4f, 0.47f, -0.12f), V(0.4f, 0.47f, -0.12f), 0.1f, 0.1f, Vector3.up, 0.012f);
            Load(pen);
        }

        // A keg at the back, a coil of rope before it, planks along one side.
        private static void Load(KwDockPen pen)
        {
            pen.In(V(-0.16f, 0.615f, -0.5f), 0f, 30f);
            KwDockBarrels.Barrel(pen, 0.5f, 0.21f);
            pen.Home();
            KwDockTackle.Coil(pen, V(-0.08f, 0.615f, 0.24f), 0.27f, 0.03f, 2, 3);
            foreach ((float x, float y) in new[] { (0.31f, 0.635f), (0.31f, 0.675f), (0.29f, 0.715f) })
                pen.Beam(KwDockLook.Pale, V(x, y, -0.74f), V(x - 0.01f, y + 0.01f, 0.86f), 0.15f, 0.036f, Vector3.up, 0.005f);
        }

        // A spoked wheel about its hub, its axle along x: twelve felloes with an iron tyre, eight spokes.
        private static void Wheel(KwDockPen pen, Vector3 hub)
        {
            for (int i = 0; i < 12; i++)
            {
                Vector3 a = Way(i * Mathf.PI / 6f), b = Way((i + 1) * Mathf.PI / 6f), out1 = (a + b).normalized;
                pen.Beam(KwDockLook.Dark, hub + a * 0.375f, hub + b * 0.375f, 0.055f, 0.06f, out1);
                pen.Beam(KwDockLook.Iron, hub + a * 0.412f, hub + b * 0.412f, 0.05f, 0.012f, out1);
            }
            for (int spoke = 0; spoke < 8; spoke++)
            {
                Vector3 way = Way(spoke * Mathf.PI / 4f + 0.2f);
                pen.Beam(KwDockLook.Dark, hub + way * 0.05f, hub + way * 0.36f, 0.032f, 0.032f, Vector3.right);
            }
            pen.Pole(KwDockLook.Dark, hub - V(0.075f, 0f, 0f), hub + V(0.075f, 0f, 0f), 0.075f, 0.075f, 8);
        }

        private static Vector3 Way(float angle) => V(0f, Mathf.Sin(angle), Mathf.Cos(angle));
    }
}
