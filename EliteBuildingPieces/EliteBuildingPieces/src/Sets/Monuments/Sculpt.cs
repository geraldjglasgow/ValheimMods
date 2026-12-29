using System;
using System.Collections.Generic;
using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Monuments
{
    /// <summary>The mason's hand tools for what no game mesh gives: hewn blocks, rounded lumps, horns, hanging plates.</summary>
    public static class Sculpt
    {
        /// <summary>
        /// A block hewn square by hand: its sides a little off true, its edges and corners struck off unevenly (about
        /// <paramref name="chip"/> metres). The top stays level and at its height.
        /// </summary>
        public static void Hewn(Shape s, Frame middle, Vector3 size, Swatch rock, float chip)
        {
            Solid block = Solid.Box(size);
            Vector3 half = size * 0.5f;
            foreach (int axis in new[] { 0, 2 })
            {
                foreach (float side in new[] { -1f, 1f })
                {
                    Vector3 way = new Vector3(s.Vary(-0.03f, 0.03f), s.Vary(-0.05f, 0.05f), s.Vary(-0.03f, 0.03f)), at = default;
                    way[axis] = side;
                    at[axis] = side * (half[axis] - chip * 0.3f);
                    block.Cut(at, way);
                }
            }
            for (int axis = 0; axis < 3; axis++)
                Edges(s, block, half, axis, chip);
            for (int i = 0; i < 8; i++)
            {
                Vector3 way = new Vector3(i % 2 * 2 - 1, i / 2 % 2 * 2 - 1, i / 4 * 2 - 1);
                block.Cut(Vector3.Scale(way, half) - way * (chip * s.Vary(0.7f, 1.6f)), way + new Vector3(s.Vary(-0.3f, 0.3f), s.Vary(-0.3f, 0.3f), s.Vary(-0.3f, 0.3f)));
            }
            s.Add(block, middle, rock);
        }

        // The four edges along one axis, each struck off at its own slant.
        private static void Edges(Shape s, Solid block, Vector3 half, int axis, float chip)
        {
            int u = (axis + 1) % 3, v = (axis + 2) % 3;
            for (int i = 0; i < 4; i++)
            {
                Vector3 way = default, at = default;
                (way[u], way[v], way[axis]) = ((i % 2 * 2 - 1) * s.Vary(0.7f, 1.4f), i / 2 * 2 - 1, s.Vary(-0.06f, 0.06f));
                (at[u], at[v]) = (Mathf.Sign(way[u]) * (half[u] - chip * s.Vary(0.5f, 1.1f)), way[v] * half[v]);
                block.Cut(at, way);
            }
        }

        /// <summary>A rounded lump: an egg with these half sizes along the frame's axes.</summary>
        public static void Lump(Shape s, Frame at, Vector3 half, Swatch rock, int sides = 10)
        {
            const int rings = 6;
            Vector2[] profile = new Vector2[rings + 1];
            for (int i = 0; i <= rings; i++)
            {
                float a = i * Mathf.PI / rings;
                profile[i] = new Vector2(Mathf.Sin(a), -Mathf.Cos(a));
            }
            s.Lathe(new Frame(at.Origin, at.X * half.x, at.Y * half.y, at.Z * half.z), profile, rock, sides);
        }

        /// <summary>
        /// A horn, a claw or a feeler through these points, narrowing to its tip; ridges ring it when it has any.
        /// </summary>
        public static void Horn(Shape s, float thick, Swatch rock, int ridges, int sides, params Vector3[] points)
        {
            List<Vector3> path = Through(points, 4);
            s.Sweep(path, t => Mathf.Max(0.001f, thick * (1f - t * t * 0.6f - t * 0.4f) * (1f + (ridges > 0 ? 0.1f * Mathf.Cos(t * ridges * 2f * Mathf.PI) : 0f))), rock, sides);
        }

        /// <summary>A hanging plate or tuft: its top edge at the frame, pointed below, its flat side toward the frame's -z.</summary>
        public static void Plate(Shape s, Frame top, float wide, float tall, float thick, Swatch rock)
        {
            Solid plate = Solid.Box(new Vector3(wide * -0.5f, -tall, thick * -0.5f), new Vector3(wide * 0.5f, 0f, thick * 0.5f));
            foreach (float side in new[] { -1f, 1f })
            {
                plate.Cut(new Vector3(side * wide * 0.5f, tall * -0.45f, 0f), new Vector3(side, -0.75f * wide / tall, 0f));
                plate.Cut(new Vector3(side * wide * 0.28f, 0f, thick * -0.5f), new Vector3(side * 0.6f, 0f, -1f));
            }
            plate.Cut(new Vector3(0f, tall * -0.7f, thick * -0.5f), new Vector3(0f, -0.35f, -1f));
            s.Add(plate, top, rock);
        }

        /// <summary>A line through these points, bending evenly (Catmull-Rom), with this many steps between two.</summary>
        public static List<Vector3> Through(IReadOnlyList<Vector3> p, int steps)
        {
            List<Vector3> line = new List<Vector3>();
            for (int i = 0; i + 1 < p.Count; i++)
            {
                Vector3 a = p[Math.Max(0, i - 1)], b = p[i], c = p[i + 1], d = p[Math.Min(p.Count - 1, i + 2)];
                for (int k = 0; k < steps; k++)
                {
                    float t = (float)k / steps;
                    line.Add((b * 2f + (c - a) * t + (a * 2f - b * 5f + c * 4f - d) * (t * t) + (b * 3f - a - c * 3f + d) * (t * t * t)) * 0.5f);
                }
            }
            line.Add(p[p.Count - 1]);
            return line;
        }
    }
}
