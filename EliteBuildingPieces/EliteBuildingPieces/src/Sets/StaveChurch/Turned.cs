using System;
using System.Collections.Generic;
using System.Linq;
using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.StaveChurch
{
    /// <summary>
    /// A column turned on the lathe, whole or a half that stands against a flat side: two halves of neighbouring pieces make a
    /// whole one, and a free end shows its flat side. Its outline is given as radius and height, from its foot up.
    /// </summary>
    public static class Turned
    {
        /// <summary>The church's column, so high and this thick by half: a round foot, a shaft that swells a little, a ring, a cushion for a head.</summary>
        public static Vector2[] Column(float high, float thick) => Array.ConvertAll(new[]
        {
            new Vector2(1.5f, 0f), new Vector2(1.5f, 0.06f), new Vector2(1.12f, 0.11f), new Vector2(1f, 0.15f), new Vector2(1.08f, 0.42f), new Vector2(0.94f, 0.74f),
            new Vector2(1.24f, 0.765f), new Vector2(1.24f, 0.81f), new Vector2(0.98f, 0.835f), new Vector2(1.72f, 0.95f), new Vector2(1.72f, 1f),
        }, p => new Vector2(p.x * thick, p.y * high));

        public static void Whole(Shape s, Frame foot, IReadOnlyList<Vector2> outline, Swatch swatch, int sides) => Turn(s, foot, outline, swatch, sides, 0f, 360f);

        /// <summary>The half on the frame's -x side, its flat side in the plane x = 0.</summary>
        public static void Half(Shape s, Frame foot, IReadOnlyList<Vector2> outline, Swatch swatch, int sides)
        {
            Turn(s, foot, outline, swatch, sides / 2, 90f, 270f);
            float high = outline[outline.Count - 1].y, wide = outline.Max(p => p.x);
            Vector2 size = new Vector2(high, wide * 2f);
            for (int i = 0; i + 1 < outline.Count; i++)
            {
                Vector2 a = outline[i], b = outline[i + 1];
                if (b.y - a.y < 1e-4f)
                    continue;
                Vector3[] corners = { new Vector3(0f, a.y, -a.x), new Vector3(0f, a.y, a.x), new Vector3(0f, b.y, b.x), new Vector3(0f, b.y, -b.x) };
                s.Part(swatch.Look).Polygon(Array.ConvertAll(corners, foot.Point), Array.ConvertAll(corners, c => swatch.At(c.y, c.z + wide, size, Vector2.zero)), foot.X);
            }
        }

        // From one bearing to the other: 0 toward +x, 90 toward +z.
        private static void Turn(Shape s, Frame foot, IReadOnlyList<Vector2> outline, Swatch swatch, int parts, float from, float to)
        {
            MeshPart part = s.Part(swatch.Look);
            float high = outline[outline.Count - 1].y, wide = outline.Max(p => p.x);
            Vector2 place = swatch.Place(high, 0f, s.Random);
            for (int i = 0; i + 1 < outline.Count; i++)
            {
                Vector2 way = (outline[i + 1] - outline[i]).normalized;
                int first = part.Points.Count;
                foreach (Vector2 at in new[] { outline[i], outline[i + 1] })
                {
                    for (int k = 0; k <= parts; k++)
                    {
                        float degrees = Mathf.Lerp(from, to, (float)k / parts), x = Mathf.Cos(degrees * Mathf.Deg2Rad), z = Mathf.Sin(degrees * Mathf.Deg2Rad);
                        part.Vertex(foot.Point(new Vector3(x * at.x, at.y, z * at.x)), foot.Way(new Vector3(x * way.y, -way.x, z * way.y)), swatch.Round(at.y, degrees / 360f, high, wide, place));
                    }
                }
                Join(part, first, parts);
            }
            Lid(s, foot.Move(0f, high, 0f), outline[outline.Count - 1].x, swatch, parts, from, to);
        }

        // Its head's flat top.
        private static void Lid(Shape s, Frame at, float radius, Swatch swatch, int parts, float from, float to)
        {
            int count = to - from > 359f ? parts : parts + 1;
            Vector3[] rim = Enumerable.Range(0, count).Select(k => Mathf.Lerp(from, to, (float)k / parts) * Mathf.Deg2Rad).Select(a => new Vector3(Mathf.Cos(a) * radius, 0f, Mathf.Sin(a) * radius)).ToArray();
            Vector2 size = new Vector2(radius * 2f, radius * 2f);
            s.Part(swatch.Look).Polygon(Array.ConvertAll(rim, at.Point), Array.ConvertAll(rim, p => swatch.At(p.x + radius, p.z + radius, size, Vector2.zero)), at.Y);
        }

        private static void Join(MeshPart part, int first, int parts)
        {
            for (int k = 0; k < parts; k++)
            {
                int a = first + k, c = a + parts + 1;
                part.Triangle(a, a + 1, c + 1);
                part.Triangle(a, c + 1, c);
            }
        }
    }
}
