using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// A flag's cloth as a sheet of points, <see cref="Cols"/> along by <see cref="Rows"/> down, set each time it is drawn from
    /// the wind over it and the network's clock alone, so every player sees the same (<see cref="KwFlagPiece"/>). On a staff
    /// (<see cref="Fly"/>) its hoist stays on the staff's face, straight out from it at first, then it streams down the wind,
    /// drooping as the wind falls (its upright threads staying upright, so it narrows as it hangs, as cloth shears), its waves running out along it and a little aslant. From a bar (<see cref="Hang"/>) its head
    /// stays on the bar and it hangs plumb as the ship heels, never back through the wall, its foot lifting in the wind. The
    /// cloth's own axes: y up the staff or the wall, the origin at the hoist's head or the middle of the bar. Plain arithmetic.
    /// </summary>
    public static class KwFlagCloth
    {
        public const int Cols = 12, Rows = 4, Count = (Cols + 1) * (Rows + 1);
        public const float StaffRadius = 0.022f;
        private const float Turn = 2f * Mathf.PI;

        /// <summary>A cloth on a staff, its points into the array: the wind and the world's up in its own axes, the wind's strength 0 to 1.</summary>
        public static void Fly(Vector3[] into, float wide, float high, Vector3 wind, Vector3 up, float strength, float now)
        {
            up = up.sqrMagnitude > 1e-6f ? up.normalized : Vector3.up;
            Vector3 way = Square(wind, up, Vector3.Cross(up, Vector3.right)), off = Square(way, Vector3.up, Vector3.back), side = Vector3.Cross(up, way).normalized;
            float droop = Mathf.Lerp(0.95f, 0.06f, strength), sway = (0.02f + 0.055f * strength) * wide, beat = 0.4f + 1.2f * strength;
            Vector3 centre = off * StaffRadius - Vector3.up * (high / 2f), edge = Vector3.up;
            for (int i = 0; i <= Cols; i++)
            {
                float u = (float)i / Cols, built = Mathf.SmoothStep(0f, 1f, u / 0.35f);
                if (i > 0)
                {
                    float bend = droop * (0.6f + 0.8f * u) * built;
                    Vector3 lift = Vector3.Lerp(Vector3.up, up, built).normalized;
                    Vector3 run = Vector3.Lerp(off, way, built).normalized * Mathf.Cos(bend) - lift * Mathf.Sin(bend);
                    centre += run * (wide / Cols);
                    edge = lift;
                }
                for (int j = 0; j <= Rows; j++)
                {
                    float v = (float)j / Rows;
                    into[At(i, j)] = centre + edge * ((0.5f - v) * high) + side * (sway * u * built * Mathf.Sin(Turn * (1.25f * u + 0.14f * v - beat * now)));
                }
            }
        }

        /// <summary>A cloth from a bar along x, its points into the array; z is out of the wall.</summary>
        public static void Hang(Vector3[] into, float wide, float high, Vector3 wind, Vector3 up, float strength, float now)
        {
            Vector3 down = up.sqrMagnitude > 1e-6f ? -up.normalized : Vector3.down;
            down = new Vector3(Mathf.Clamp(down.x, -0.5f, 0.5f), Mathf.Min(down.y, -0.2f), Mathf.Max(down.z, 0f)).normalized;
            float gust = strength * (0.35f + 0.65f * Mathf.Clamp01(Mathf.Abs(wind.normalized.z))), lift = 0.02f + 0.2f * gust, beat = 0.25f + 0.6f * strength;
            for (int i = 0; i <= Cols; i++)
            {
                float u = (float)i / Cols, x = (u - 0.5f) * wide;
                for (int j = 0; j <= Rows; j++)
                {
                    float v = (float)j / Rows, wave = Mathf.Sin(Turn * (beat * now - 0.45f * v + 0.3f * u));
                    Vector3 p = new Vector3(x, 0f, 0f) + down * (v * high);
                    p.x += 0.02f * strength * v * Mathf.Sin(Turn * (0.7f * beat * now + 0.2f * v));
                    p.z = Mathf.Max(p.z, 0f) + v * v * high * lift * (0.55f + 0.45f * wave) + 0.008f * v * Mathf.Sin(Turn * 2f * u);
                    into[At(i, j)] = p;
                }
            }
        }

        private static int At(int i, int j) => i * (Rows + 1) + j;

        // A way made square to an axis, or the fallback where it lies along it.
        private static Vector3 Square(Vector3 way, Vector3 axis, Vector3 fallback)
        {
            way -= axis * Vector3.Dot(way, axis);
            return way.sqrMagnitude > 1e-6f ? way.normalized : fallback.normalized;
        }

        /// <summary>The cloth's mesh at rest in the lightest air, its texture upright on it, white as every sail's cloth.</summary>
        public static Mesh Sheet(string name)
        {
            Mesh mesh = new Mesh { name = name };
            Vector2[] uv = new Vector2[Count];
            Color[] white = new Color[Count];
            int[] triangles = new int[Cols * Rows * 6];
            for (int i = 0; i <= Cols; i++)
            {
                for (int j = 0; j <= Rows; j++)
                    (uv[At(i, j)], white[At(i, j)]) = (new Vector2((float)i / Cols, 1f - (float)j / Rows), Color.white);
            }
            for (int i = 0, t = 0; i < Cols; i++)
            {
                for (int j = 0; j < Rows; j++)
                {
                    foreach (int corner in new[] { At(i, j), At(i + 1, j), At(i, j + 1), At(i, j + 1), At(i + 1, j), At(i + 1, j + 1) })
                        triangles[t++] = corner;
                }
            }
            (mesh.vertices, mesh.uv, mesh.colors, mesh.triangles) = (new Vector3[Count], uv, white, triangles);
            return mesh;
        }

        /// <summary>The cloth's points put into its mesh, shaded smooth.</summary>
        public static void Put(Mesh mesh, Vector3[] points)
        {
            mesh.vertices = points;
            mesh.RecalculateNormals();
            mesh.RecalculateTangents();
            mesh.RecalculateBounds();
        }
    }
}
