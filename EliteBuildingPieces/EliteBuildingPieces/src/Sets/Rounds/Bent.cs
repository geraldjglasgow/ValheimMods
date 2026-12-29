using System;
using System.Collections.Generic;
using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Rounds
{
    /// <summary>
    /// Straight timbers, boards and tiles put on something round: a cut block is measured out flat, where its grain and its
    /// chamfers are easy, and each corner is then moved to its place on the ring or the roof. Every side stays flat, as a
    /// real board's would, and two blocks that share an edge flat share it bent, so no light comes through.
    /// </summary>
    public static class Bent
    {
        /// <summary>
        /// A timber between two corners, the four edges along its grain (0 x, 1 y, 2 z) taken off; only the two at the
        /// front (+z) when nobody sees its back.
        /// </summary>
        public static Solid Timber(Vector3 min, Vector3 max, int grain, float chamfer, bool frontOnly = false)
        {
            Solid timber = Solid.Box(min, max);
            int u = (grain + 1) % 3, v = (grain + 2) % 3;
            Vector3 middle = (min + max) * 0.5f, half = (max - min) * 0.5f;
            for (int i = 0; chamfer > 0f && i < 4; i++)
            {
                Vector3 way = default, at = middle;
                (way[u], way[v]) = (i % 2 == 0 ? 1f : -1f, i < 2 ? 1f : -1f);
                if (frontOnly && way.z < 0f)
                    continue;
                (at[u], at[v]) = (middle[u] + way[u] * (half[u] - chamfer), middle[v] + way[v] * half[v]);
                timber.Cut(at, way);
            }
            return timber;
        }

        /// <summary>
        /// Lays a block with its corners moved by the map, the swatch as it lay flat. Sides nobody can see (asked by the way
        /// they face, flat) are left out. Each side takes its own place in the swatch, unless one is given: then the picture
        /// runs on from there, over the joints between the parts of one long block (for a tiling swatch).
        /// </summary>
        public static void Lay(Shape s, Solid block, Func<Vector3, Vector3> to, Swatch swatch, int grain, Func<Vector3, bool> hidden = null, Vector2? picture = null)
        {
            Vector3 along = default;
            along[grain] = 1f;
            foreach (Solid.Side side in block.Sides)
            {
                if (hidden != null && hidden(side.Normal))
                    continue;
                bool end = Mathf.Abs(side.Normal[grain]) > 0.8f;
                LaySide(s, side, to, end ? swatch.End : swatch, end ? Across(side.Normal) : along, picture);
            }
        }

        private static Vector3 Across(Vector3 normal) =>
            Vector3.Cross(normal, Mathf.Abs(normal.y) < 0.9f ? new Vector3(0f, 1f, 0f) : new Vector3(1f, 0f, 0f)).normalized;

        private static void LaySide(Shape s, Solid.Side side, Func<Vector3, Vector3> to, Swatch swatch, Vector3 along, Vector2? picture)
        {
            List<Vector3> corners = side.Corners.ConvertAll(c => to(c));
            Vector3 facing = Facing(side, corners, to);
            if (facing == Vector3.zero)
                return;
            Vector3 u = (along - side.Normal * Vector3.Dot(along, side.Normal)).normalized, v = Vector3.Cross(side.Normal, u);
            Vector2 min = new Vector2(float.MaxValue, float.MaxValue), max = -min;
            foreach (Vector3 c in side.Corners)
            {
                Vector2 p = new Vector2(Vector3.Dot(c, u), Vector3.Dot(c, v));
                (min, max) = (Vector2.Min(min, p), Vector2.Max(max, p));
            }
            Vector2 size = max - min, place = picture ?? swatch.Place(size.x, size.y, s.Random), start = picture.HasValue ? Vector2.zero : min;
            List<Vector2> map = side.Corners.ConvertAll(c => swatch.At(Vector3.Dot(c, u) - start.x, Vector3.Dot(c, v) - start.y, size, place));
            s.Part(swatch.Look).Polygon(corners, map, facing);
        }

        // The way the side faces once bent; zero for one that shrank to nothing (at a roof's point).
        private static Vector3 Facing(Solid.Side side, List<Vector3> corners, Func<Vector3, Vector3> to)
        {
            Vector3 turn = Vector3.zero, flat = Vector3.zero;
            for (int i = 0; i < corners.Count; i++)
            {
                turn += Vector3.Cross(corners[i] - corners[0], corners[(i + 1) % corners.Count] - corners[0]);
                flat += side.Corners[i] / corners.Count;
            }
            if (turn.sqrMagnitude < 1e-10f)
                return Vector3.zero;
            Vector3 out_ = to(flat + side.Normal * 0.01f) - to(flat);
            return (Vector3.Dot(turn, out_) < 0f ? turn * -1f : turn).normalized;
        }
    }
}
