using System.Collections.Generic;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// What hangs on a cabin's walls and lies on its floor (kit axes, metres; the origin on the wall, x out from it;
    /// <see cref="KwDecoCabin"/>): the shelf, the coat hooks, the weapon pegs, the wall map, and the carpet.
    /// </summary>
    public static class KwDecoWallShapes
    {
        private const KwDecoLook Fine = KwDecoLook.FineWood, Dark = KwDecoLook.DarkWood, Brass = KwDecoLook.Bronze;
        private static readonly float[] Sides = { -1f, 1f };
        private static readonly Vector3 Fore = new Vector3(1f, 0f, 0f), Up = new Vector3(0f, 0f, 1f);

        private static Vector2 P(float radius, float height) => new Vector2(radius, height);

        /// <summary>A shelf 0.95 m long on two brackets, a rail along its front so nothing slides off, books, bottles and a bowl on one half of it.</summary>
        public static void Shelf(KwDecoDraft d)
        {
            d[Fine].Box(new Vector3(0f, -0.475f, -0.016f), new Vector3(0.235f, 0.475f, 0.016f), 0.006f);
            d[Fine].Box(new Vector3(0f, -0.44f, 0.016f), new Vector3(0.018f, 0.44f, 0.15f), 0.006f);
            d[Brass].Rod(new Vector3(0.22f, -0.45f, 0.062f), new Vector3(0.22f, 0.45f, 0.062f), 0.006f, 6);
            foreach (float s in new[] { -1f, 0f, 1f })
                d[Brass].Turned(new Vector3(0.22f, s * 0.45f, 0.014f), new[] { P(0.012f, 0f), P(0.007f, 0.012f), P(0.007f, 0.04f), P(0.012f, 0.05f), P(0.004f, 0.066f) }, 7);
            foreach (float s in Sides)
                Bracket(d, s * 0.34f);
            KwDecoSmallShapes.Book(d, new Vector3(0.1f, -0.415f, 0.016f), 0.045f, 0.2f, 0f, KwDecoLook.Cloth);
            KwDecoSmallShapes.Book(d, new Vector3(0.1f, -0.362f, 0.016f), 0.05f, 0.225f, 0f, KwDecoLook.Hide);
            KwDecoSmallShapes.Book(d, new Vector3(0.1f, -0.3f, 0.016f), 0.04f, 0.19f, 0f, Dark);
            KwDecoSmallShapes.Book(d, new Vector3(0.1f, -0.235f, 0.016f), 0.036f, 0.2f, -0.24f, KwDecoLook.Cloth);
            KwDecoSmallShapes.Bottle(d, new Vector3(0.11f, -0.1f, 0.016f), 1.05f, KwDecoLook.Copper);
            KwDecoSmallShapes.Bottle(d, new Vector3(0.09f, 0f, 0.016f), 0.85f, Brass);
            d.Soft(new Vector3(0f, -0.475f, -0.16f), new Vector3(0.235f, 0.475f, 0.016f));
        }

        // A sawn bracket under the shelf, its front edge hollowed.
        private static void Bracket(KwDecoDraft d, float y)
        {
            List<Vector3> side = new List<Vector3> { new Vector3(0f, 0f, -0.2f), new Vector3(0.03f, 0f, -0.2f), new Vector3(0.045f, 0f, -0.13f), new Vector3(0.09f, 0f, -0.075f), new Vector3(0.18f, 0f, -0.05f), new Vector3(0.2f, 0f, -0.016f), new Vector3(0f, 0f, -0.016f) };
            // seen from the right (-y) the outline runs anticlockwise
            d[Dark].Plate(side.ConvertAll(p => p + new Vector3(0f, y + 0.014f, 0f)), new Vector3(0f, -0.028f, 0f), Up);
        }

        /// <summary>A board of four iron hooks, a hide cloak hung on one and a coil of line on another.</summary>
        public static void Hooks(KwDecoDraft d)
        {
            d[Fine].Box(new Vector3(0f, -0.48f, -0.065f), new Vector3(0.026f, 0.48f, 0.065f), 0.012f);
            for (int i = 0; i < 4; i++)
            {
                Vector3 at = new Vector3(0.026f, -0.36f + i * 0.24f, 0.012f);
                d[KwDecoLook.Iron].Turned(at - Fore * 0.004f, Fore, new[] { P(0.022f, 0f), P(0.022f, 0.006f), P(0.012f, 0.01f) }, 8, true);
                d[KwDecoLook.Iron].Tube(new List<Vector3> { at, at + new Vector3(0.05f, 0f, -0.006f), at + new Vector3(0.078f, 0f, 0f), at + new Vector3(0.09f, 0f, 0.025f), at + new Vector3(0.09f, 0f, 0.045f) }, 0.0075f, 6);
            }
            Cloak(d, new Vector3(0.07f, -0.12f, 0.02f));
            for (int i = 0; i < 4; i++)
                d[KwDecoLook.Rope].Tube(Loop(new Vector3(0.05f + i * 0.013f, 0.36f + (i % 2) * 0.008f, 0.012f), 0.075f + i * 0.004f, 0.2f + i * 0.012f), 0.009f, 5, true);
            d.Soft(new Vector3(0f, -0.48f, -0.6f), new Vector3(0.12f, 0.48f, 0.07f));
        }

        // A long loop hanging from a point.
        private static List<Vector3> Loop(Vector3 top, float half, float drop)
        {
            List<Vector3> path = new List<Vector3>();
            for (int i = 0; i < 14; i++)
            {
                float a = i / 14f * 2f * Mathf.PI;
                path.Add(top + new Vector3(0f, Mathf.Sin(a) * half * (0.45f + 0.55f * (1f - Mathf.Cos(a)) / 2f), -drop * (1f - Mathf.Cos(a)) / 2f * 1.4f));
            }
            return path;
        }

        // A cloak gathered at its hook and falling in folds, its front and back drawn as one closed skin.
        private static void Cloak(KwDecoDraft d, Vector3 hook)
        {
            float[] down = { 0f, 0.05f, 0.18f, 0.4f, 0.62f }, wide = { 0.02f, 0.07f, 0.125f, 0.15f, 0.17f };
            Vector2[] folds = new Vector2[12];
            for (int i = 0; i < folds.Length; i++)
            {
                float a = i * 2f * Mathf.PI / folds.Length;
                folds[i] = new Vector2(0.1f + Mathf.Cos(a) * (i % 2 == 0 ? 0.36f : 0.22f), Mathf.Sin(a));
            }
            Vector3 At(int row, int i) => hook + new Vector3((folds[i % 12].x - 0.05f) * wide[row], folds[i % 12].y * wide[row], -down[row] - (row == 4 && i % 2 == 0 ? 0.015f : 0f));
            for (int row = 0; row + 1 < down.Length; row++)
            {
                for (int i = 0; i < 12; i++)
                    d[KwDecoLook.Cloth].Face(new List<Vector3> { At(row + 1, i), At(row + 1, i + 1), At(row, i + 1), At(row, i) }, Up);
            }
            List<Vector3> hem = new List<Vector3>();
            for (int i = 11; i >= 0; i--)
                hem.Add(At(4, i));
            d[KwDecoLook.Cloth].Face(hem, Fore);
        }

        /// <summary>A carved board with two padded iron-tipped pegs for one weapon or shield.</summary>
        public static void Pegs(KwDecoDraft d)
        {
            List<Vector3> outline = new List<Vector3>();
            foreach (Vector2 p in new[] { P(-0.42f, 0f), P(-0.38f, -0.055f), P(-0.2f, -0.06f), P(-0.12f, -0.085f), P(0.12f, -0.085f), P(0.2f, -0.06f), P(0.38f, -0.055f), P(0.42f, 0f), P(0.38f, 0.055f), P(0.2f, 0.06f), P(0.12f, 0.085f), P(-0.12f, 0.085f), P(-0.2f, 0.06f), P(-0.38f, 0.055f) })
                outline.Add(new Vector3(0f, p.x, p.y));
            d[Dark].Plate(outline, Fore * 0.03f, new Vector3(0f, 1f, 0f));
            foreach (float s in Sides)
            {
                d[Fine].Rod(new Vector3(0.025f, s * 0.15f, -0.02f), new Vector3(0.15f, s * 0.15f, 0.005f), 0.018f, 8, 0.015f);
                d[KwDecoLook.Iron].Turned(new Vector3(0.028f, s * 0.15f, -0.02f), Fore, new[] { P(0.034f, 0f), P(0.034f, 0.005f), P(0.022f, 0.012f) }, 10, true);
                d[KwDecoLook.Iron].Rod(new Vector3(0.146f, s * 0.15f, 0.0f), new Vector3(0.163f, s * 0.15f, 0.028f), 0.017f, 7, 0.012f);
                d[Brass].Rod(new Vector3(0.028f, s * 0.36f, 0f), new Vector3(0.036f, s * 0.36f, 0f), 0.014f, 7, 0.008f);
            }
            d.Soft(new Vector3(0f, -0.4f, -0.2f), new Vector3(0.1f, 0.4f, 0.2f));
        }

        /// <summary>A great chart 1.3 m wide on two turned rollers, hung by a cord from a nail.</summary>
        public static void Map(KwDecoDraft d)
        {
            const float half = 0.6f, high = 0.82f, nail = 0.62f;
            List<Vector3[]> rows = new List<Vector3[]>();
            for (int r = 0; r <= 4; r++)
            {
                float z = Mathf.Lerp(-high / 2f, high / 2f, r / 4f), x = 0.024f + (r > 0 && r < 4 ? 0.006f * (r % 2) : 0f);
                // seen from the room its left is at +y's other side: the picture's left edge toward -y
                rows.Add(new[] { new Vector3(x, -half, z), new Vector3(x + 0.004f, 0f, z), new Vector3(x, half, z) });
            }
            d[KwDecoLook.Chart].Sheet(rows);
            foreach (float s in Sides)
            {
                d[Dark].Rod(new Vector3(0.026f, -half - 0.03f, s * high / 2f), new Vector3(0.026f, half + 0.03f, s * high / 2f), 0.019f, 8);
                foreach (float y in Sides)
                    d[Brass].Turned(new Vector3(0.026f, y * (half + 0.028f), s * high / 2f), new Vector3(0f, y, 0f), new[] { P(0.022f, 0f), P(0.024f, 0.01f), P(0.012f, 0.02f), P(0.024f, 0.036f), P(0.006f, 0.052f) }, 8, true);
                d[KwDecoLook.Rope].Rod(new Vector3(0.03f, s * 0.42f, high / 2f + 0.01f), new Vector3(0.024f, 0f, nail), 0.006f, 5);
                d[KwDecoLook.Rope].Ring(new Vector3(0.026f, s * 0.42f, high / 2f), new Vector3(0f, 1f, 0f), 0.022f, 0.006f, 8, 4);
            }
            d[KwDecoLook.Iron].Rod(new Vector3(-0.005f, 0f, nail), new Vector3(0.045f, 0f, nail + 0.008f), 0.008f, 6, 0.012f);
            d.Soft(new Vector3(0f, -half, -high / 2f), new Vector3(0.05f, half, nail));
        }

        /// <summary>A carpet 2.1 by 1.25 m, a little uneven, thin enough to walk over.</summary>
        public static void Carpet(KwDecoDraft d)
        {
            const float half = 1.05f, side = 0.625f;
            List<Vector3[]> rows = new List<Vector3[]>();
            for (int r = 0; r <= 6; r++)
            {
                Vector3[] row = new Vector3[5];
                for (int i = 0; i < row.Length; i++)
                {
                    bool edge = r == 0 || r == 6 || i == 0 || i == 4;
                    row[i] = new Vector3(Mathf.Lerp(-side, side, r / 6f), Mathf.Lerp(half, -half, i / 4f), edge ? 0.006f : 0.014f + 0.005f * ((r * 3 + i * 5) % 4) / 3f);
                }
                rows.Add(row);
            }
            d[KwDecoLook.Carpet].Sheet(rows);
            d.Soft(new Vector3(-side, -half, 0f), new Vector3(side, half, 0.02f));
        }
    }
}
