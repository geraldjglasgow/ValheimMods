using System.Collections.Generic;
using UnityEngine;

namespace EliteBuildingPieces.Sets.CarvedWood.Runes
{
    /// <summary>Plain geometry of a convex polygon given by its corners in order: its area, and what is left of it on
    /// one side of a line.</summary>
    internal static class Convex
    {
        /// <summary>The area of the polygon, its corners in order round it either way.</summary>
        public static float Area(IReadOnlyList<Vector2> poly)
        {
            float sum = 0f;
            for (int i = 0; i < poly.Count; i++)
            {
                Vector2 a = poly[i], b = poly[(i + 1) % poly.Count];
                sum += a.x * b.y - b.x * a.y;
            }
            return Mathf.Abs(sum) * 0.5f;
        }

        /// <summary>What is left of the polygon on the side of the line the normal points to, or against it; the corners
        /// stay in order round what is left.</summary>
        public static List<Vector2> Keep(List<Vector2> poly, Vector2 point, Vector2 normal, bool toward)
        {
            List<Vector2> kept = new List<Vector2>(poly.Count + 1);
            for (int i = 0; i < poly.Count; i++)
            {
                Vector2 a = poly[i], b = poly[(i + 1) % poly.Count];
                float da = Vector2.Dot(a - point, normal), db = Vector2.Dot(b - point, normal);
                bool inA = toward ? da >= 0f : da <= 0f, inB = toward ? db >= 0f : db <= 0f;
                if (inA)
                    kept.Add(a);
                if (inA != inB) kept.Add(a + (b - a) * (da / (da - db)));
            }
            return Tidy(kept);
        }

        // The same corners without repeats one after another, where a cut leaves a corner standing on the line.
        private static List<Vector2> Tidy(List<Vector2> poly)
        {
            List<Vector2> kept = new List<Vector2>(poly.Count);
            foreach (Vector2 p in poly)
                if (kept.Count == 0 || (p - kept[kept.Count - 1]).sqrMagnitude > 1e-18f)
                    kept.Add(p);
            if (kept.Count > 0 && (kept[0] - kept[kept.Count - 1]).sqrMagnitude <= 1e-18f) kept.RemoveAt(kept.Count - 1);
            return kept;
        }
    }

    /// <summary>A stroke's rectangle: its corners in order round it, and each edge's outward normal.</summary>
    internal sealed class Box
    {
        public Box(Vector2[] corners, Vector2[] normals)
        {
            (Corners, Normals) = (corners, normals);
        }

        public Vector2[] Corners { get; }
        public Vector2[] Normals { get; }

        // The rectangle round the stroke: half its width to each side of the line, and half that longer at both ends,
        // so strokes that meet at a point join without a notch.
        public static Box Of(Stroke stroke, float wide)
        {
            Vector2 way = stroke.B - stroke.A;
            float reach = way.magnitude;
            Vector2 d = reach > 1e-9f ? way / reach : new Vector2(1f, 0f);
            Vector2 n = new Vector2(-d.y, d.x);
            float h = wide * 0.5f;
            Vector2[] corners =
            {
                stroke.A - d * h - n * h,
                stroke.B + d * h - n * h,
                stroke.B + d * h + n * h,
                stroke.A - d * h + n * h,
            };
            Vector2[] normals = new Vector2[4];
            for (int e = 0; e < 4; e++)
            {
                Vector2 edge = corners[(e + 1) % 4] - corners[e];
                normals[e] = new Vector2(edge.y, -edge.x).normalized;
            }
            return new Box(corners, normals);
        }
    }
}
