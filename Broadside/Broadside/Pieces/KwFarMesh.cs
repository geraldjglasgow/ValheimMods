using System.Collections.Generic;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// A mesh thinned out for the middle distance (<see cref="KwFarLook"/>): its corners gathered in cells of a size, each
    /// cell's corners drawn as the one of them nearest their middle, and the triangles left with no width let go, each kept
    /// once. Bevels, pegs, rope strands and board thicknesses under a cell go; a long board keeps its ends and faces. Corners
    /// of a cell that face different ways keep normals and texture places of their own, so flat faces stay flat, but share
    /// one place, so nothing opens at the seams; a triangle turned over by its corners' move is turned back. Plain lists, off
    /// the main thread. Pure.
    /// </summary>
    public static class KwFarMesh
    {
        /// <summary>The mesh thinned to a cell size (its frame's units).</summary>
        public static KwHoleMesh Of(KwHoleMesh whole, float cell)
        {
            int[] cells = Cells(whole.Points, cell, out int count);
            int[] places = Places(whole.Points, cells, count);
            KwHoleMesh far = new KwHoleMesh();
            Dictionary<(int, int), int> corners = new Dictionary<(int, int), int>();
            HashSet<(int, int, int)> kept = new HashSet<(int, int, int)>();
            foreach (List<int> sub in whole.Subs)
            {
                List<int> left = new List<int>();
                far.Subs.Add(left);
                kept.Clear();
                for (int i = 0; i + 2 < sub.Count; i += 3)
                    Triangle(whole, far, left, (sub[i], sub[i + 1], sub[i + 2]), cells, places, corners, kept);
            }
            return far;
        }

        // Which cell each corner lies in, numbered as they are met.
        private static int[] Cells(List<Vector3> points, float cell, out int count)
        {
            Dictionary<(int, int, int), int> found = new Dictionary<(int, int, int), int>();
            int[] cells = new int[points.Count];
            for (int i = 0; i < points.Count; i++)
            {
                Vector3 p = points[i] / cell;
                (int, int, int) key = (Mathf.FloorToInt(p.x), Mathf.FloorToInt(p.y), Mathf.FloorToInt(p.z));
                if (!found.TryGetValue(key, out cells[i]))
                    found[key] = cells[i] = found.Count;
            }
            count = found.Count;
            return cells;
        }

        // Each cell's place: the corner of its own nearest the middle of them all.
        private static int[] Places(List<Vector3> points, int[] cells, int count)
        {
            Vector4[] sums = new Vector4[count];
            for (int i = 0; i < cells.Length; i++)
                sums[cells[i]] += new Vector4(points[i].x, points[i].y, points[i].z, 1f);
            int[] places = new int[count];
            float[] near = new float[count];
            for (int c = 0; c < count; c++)
                (places[c], near[c]) = (-1, float.MaxValue);
            for (int i = 0; i < cells.Length; i++)
            {
                int c = cells[i];
                float away = (points[i] - (Vector3)(sums[c] / sums[c].w)).sqrMagnitude;
                if (away < near[c])
                    (places[c], near[c]) = (i, away);
            }
            return places;
        }

        // One triangle with its corners at their cells' places: left out when two share a cell or it is there already.
        private static void Triangle(KwHoleMesh whole, KwHoleMesh far, List<int> left, (int A, int B, int C) t, int[] cells, int[] places,
            Dictionary<(int, int), int> corners, HashSet<(int, int, int)> kept)
        {
            (int a, int b, int c) = (cells[t.A], cells[t.B], cells[t.C]);
            if (a == b || b == c || a == c)
                return;
            List<Vector3> p = whole.Points;
            Vector3 was = Vector3.Cross(p[t.B] - p[t.A], p[t.C] - p[t.A]);
            Vector3 now = Vector3.Cross(p[places[b]] - p[places[a]], p[places[c]] - p[places[a]]);
            if (now.sqrMagnitude < 1e-14f)
                return;
            if (Vector3.Dot(was, now) < 0f)
                (t, b, c) = ((t.A, t.C, t.B), c, b);
            if (!kept.Add(a < b && a < c ? (a, b, c) : b < c ? (b, c, a) : (c, a, b)))
                return;
            left.Add(Corner(whole, far, t.A, a, places, corners));
            left.Add(Corner(whole, far, t.B, b, places, corners));
            left.Add(Corner(whole, far, t.C, c, places, corners));
        }

        // A corner of the thinned mesh: its cell's place, the look of the first corner there facing this way.
        private static int Corner(KwHoleMesh whole, KwHoleMesh far, int i, int cell, int[] places, Dictionary<(int, int), int> corners)
        {
            KwHoleVertex v = whole.Vertex(i);
            (int, int) key = (cell, Facing(v.N));
            if (corners.TryGetValue(key, out int made))
                return made;
            return corners[key] = Add(whole, far, v.With(whole.Points[places[cell]], v.N));
        }

        // Added with the channels the whole mesh has, no others.
        private static int Add(KwHoleMesh whole, KwHoleMesh far, KwHoleVertex v)
        {
            far.Points.Add(v.P);
            if (whole.Normals.Count == whole.Count)
                far.Normals.Add(v.N);
            if (whole.Tangents.Count == whole.Count)
                far.Tangents.Add(v.T);
            if (whole.Uvs.Count == whole.Count)
                far.Uvs.Add(v.Uv);
            if (whole.Colours.Count == whole.Count)
                far.Colours.Add(v.C);
            return far.Points.Count - 1;
        }

        // Which of six ways a normal faces most.
        private static int Facing(Vector3 n)
        {
            float x = Mathf.Abs(n.x), y = Mathf.Abs(n.y), z = Mathf.Abs(n.z);
            return x >= y && x >= z ? (n.x < 0f ? 0 : 1) : y >= z ? (n.y < 0f ? 2 : 3) : n.z < 0f ? 4 : 5;
        }

        public static int Triangles(KwHoleMesh mesh)
        {
            int count = 0;
            foreach (List<int> sub in mesh.Subs)
                count += sub.Count / 3;
            return count;
        }
    }
}
