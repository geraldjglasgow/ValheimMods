using System.Collections.Generic;
using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Foundations
{
    /// <summary>
    /// The single stones of the game's dry stone fence (<c>stone_fence</c>), cut out of its mesh: each turned so its
    /// length lies along x and its thinnest way along y, and measured to fit a box one metre each way, so it can be laid
    /// at any size. They keep the fence's own places in its picture, so they look as its stones do. None when the game
    /// no longer has the mesh.
    /// </summary>
    public static class Fieldstones
    {
        /// <summary>Listed here so the fence's mesh, once read, finds the worn material too.</summary>
        public static readonly Look Fence = Look.Of("stone_fence", "stonefence_mat", "stonefence_worn_mat");

        /// <summary>One stone: corners in a unit box round the origin, normals, texture places, triangles.</summary>
        public sealed class Stone
        {
            public Vector3[] Points, Normals;
            public Vector2[] Uvs;
            public int[] Triangles;
        }

        public static List<Stone> Read()
        {
            List<Stone> stones = new List<Stone>();
            foreach (GameMesh mesh in GameMeshes.Find("stone_fence", "new/stone_hgih"))
            {
                int[] of = Joined(mesh);
                Dictionary<int, List<int>> parts = new Dictionary<int, List<int>>();
                for (int i = 0; i + 2 < mesh.Triangles.Length; i += 3)
                {
                    int root = Root(of, mesh.Triangles[i]);
                    if (!parts.TryGetValue(root, out List<int> list))
                        parts[root] = list = new List<int>();
                    list.AddRange(new[] { mesh.Triangles[i], mesh.Triangles[i + 1], mesh.Triangles[i + 2] });
                }
                foreach (List<int> triangles in parts.Values)
                    stones.Add(Normalised(mesh, triangles));
            }
            return stones;
        }

        // Which corners hang together: by shared triangles and by shared places.
        private static int[] Joined(GameMesh mesh)
        {
            int[] of = new int[mesh.Points.Length];
            Dictionary<Vector3Int, int> places = new Dictionary<Vector3Int, int>();
            for (int i = 0; i < of.Length; i++)
            {
                of[i] = i;
                Vector3 p = mesh.Points[i] * 1000f;
                Vector3Int key = new Vector3Int(Mathf.RoundToInt(p.x), Mathf.RoundToInt(p.y), Mathf.RoundToInt(p.z));
                if (places.TryGetValue(key, out int first))
                    of[Root(of, i)] = Root(of, first);
                else
                    places[key] = i;
            }
            for (int i = 0; i + 2 < mesh.Triangles.Length; i += 3)
            {
                of[Root(of, mesh.Triangles[i + 1])] = Root(of, mesh.Triangles[i]);
                of[Root(of, mesh.Triangles[i + 2])] = Root(of, mesh.Triangles[i]);
            }
            return of;
        }

        private static int Root(int[] of, int i)
        {
            while (of[i] != i)
                i = of[i] = of[of[i]];
            return i;
        }

        private static Stone Normalised(GameMesh mesh, List<int> triangles)
        {
            List<int> used = new List<int>();
            Dictionary<int, int> at = new Dictionary<int, int>();
            int[] laid = new int[triangles.Count];
            for (int i = 0; i < triangles.Count; i++)
            {
                if (!at.TryGetValue(triangles[i], out laid[i]))
                {
                    laid[i] = at[triangles[i]] = used.Count;
                    used.Add(triangles[i]);
                }
            }
            Vector3[] axes = Axes(mesh, used);
            Measure(mesh, used, axes, out Vector3 min, out Vector3 size);
            Stone stone = new Stone { Points = new Vector3[used.Count], Normals = new Vector3[used.Count], Uvs = new Vector2[used.Count], Triangles = laid };
            for (int i = 0; i < used.Count; i++)
            {
                Vector3 p = Along(mesh.Points[used[i]], axes) - min, n = Along(mesh.Normals[used[i]], axes);
                stone.Points[i] = new Vector3(p.x / size.x, p.y / size.y, p.z / size.z) - Vector3.one * 0.5f;
                stone.Normals[i] = Vector3.Scale(n, size);
                stone.Uvs[i] = mesh.Uvs[used[i]];
            }
            return stone;
        }

        // Its length (the two corners farthest apart), its breadth (the corner farthest from that line) and the third way,
        // the thinner of the last two as y. A right handed frame, so the winding holds.
        private static Vector3[] Axes(GameMesh mesh, List<int> used)
        {
            Vector3 a = Vector3.right, b = Vector3.up;
            float far = 0f, off = 0f;
            foreach (int i in used)
                foreach (int j in used)
                    if ((mesh.Points[j] - mesh.Points[i]).sqrMagnitude > far)
                        (far, a) = ((mesh.Points[j] - mesh.Points[i]).sqrMagnitude, mesh.Points[j] - mesh.Points[i]);
            a = a.normalized;
            foreach (int i in used)
            {
                Vector3 side = mesh.Points[i] - mesh.Points[used[0]];
                side -= a * Vector3.Dot(side, a);
                if (side.sqrMagnitude > off)
                    (off, b) = (side.sqrMagnitude, side);
            }
            b = b.normalized;
            Vector3[] axes = { a, b, Vector3.Cross(a, b) };
            Measure(mesh, used, axes, out _, out Vector3 size);
            return size.y <= size.z ? axes : new[] { a, axes[2], -b };
        }

        private static void Measure(GameMesh mesh, List<int> used, Vector3[] axes, out Vector3 min, out Vector3 size)
        {
            min = Vector3.one * float.MaxValue;
            Vector3 max = -min;
            foreach (int i in used)
            {
                Vector3 p = Along(mesh.Points[i], axes);
                (min, max) = (Vector3.Min(min, p), Vector3.Max(max, p));
            }
            size = max - min;
        }

        private static Vector3 Along(Vector3 v, Vector3[] axes) => new Vector3(Vector3.Dot(v, axes[0]), Vector3.Dot(v, axes[1]), Vector3.Dot(v, axes[2]));
    }
}
