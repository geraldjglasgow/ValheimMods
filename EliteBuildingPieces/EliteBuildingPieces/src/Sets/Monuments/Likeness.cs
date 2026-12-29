using System;
using System.Collections.Generic;
using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Monuments
{
    /// <summary>
    /// A creature's or a standing stone's own game mesh cut in stone, part by part: a game head is one mesh of many loose
    /// parts (the skull, each tooth, the crown's swords), and each can be cut in its own stuff or left out. The kit's
    /// <see cref="Shape.Carve"/> takes the whole mesh in one.
    /// </summary>
    public static class Likeness
    {
        /// <summary>The swatch a part is cut in, by its game material and its bounds in the mesh's own axes; null leaves it out.</summary>
        public delegate Swatch Choice(string material, Vector3 min, Vector3 max);

        /// <summary>
        /// Lays the mesh at the frame, scaled; <paramref name="dress"/> may then move its points (in metres, before the
        /// frame), as a mason flattens a face.
        /// </summary>
        public static void Carve(Shape s, string prefab, string child, Frame at, Vector3 scale, Choice choose, Func<Vector3, Vector3> dress = null)
        {
            foreach (GameMesh mesh in GameMeshes.Find(prefab, child))
            {
                foreach (List<int> part in Parts(mesh))
                {
                    (Vector3 min, Vector3 max) = Bounds(mesh, part);
                    Swatch swatch = choose(mesh.Look.Material, min, max);
                    if (swatch != null)
                        Lay(s.Part(swatch.Look), mesh, part, at, scale, swatch, dress ?? (p => p));
                }
            }
        }

        // The mesh's triangles (their first corners' numbers) in groups that share points: corners split for the texture
        // or the shading still lie on the same point.
        private static IEnumerable<List<int>> Parts(GameMesh mesh)
        {
            Dictionary<Vector3, int> first = new Dictionary<Vector3, int>();
            int[] parent = new int[mesh.Points.Length];
            for (int i = 0; i < parent.Length; i++)
            {
                if (!first.TryGetValue(mesh.Points[i], out parent[i]))
                    first[mesh.Points[i]] = parent[i] = i;
            }
            for (int i = 0; i + 2 < mesh.Triangles.Length; i += 3)
            {
                Join(parent, mesh.Triangles[i], mesh.Triangles[i + 1]);
                Join(parent, mesh.Triangles[i], mesh.Triangles[i + 2]);
            }
            SortedDictionary<int, List<int>> parts = new SortedDictionary<int, List<int>>();
            for (int i = 0; i + 2 < mesh.Triangles.Length; i += 3)
            {
                int root = Root(parent, mesh.Triangles[i]);
                if (!parts.TryGetValue(root, out List<int> part))
                    parts[root] = part = new List<int>();
                part.Add(i);
            }
            return parts.Values;
        }

        private static void Join(int[] parent, int a, int b) => parent[Root(parent, a)] = Root(parent, b);

        private static int Root(int[] parent, int i)
        {
            while (parent[i] != i)
                i = parent[i] = parent[parent[i]];
            return i;
        }

        private static (Vector3 Min, Vector3 Max) Bounds(GameMesh mesh, List<int> part)
        {
            Vector3 min = mesh.Points[mesh.Triangles[part[0]]], max = min;
            foreach (int i in part)
            {
                for (int k = 0; k < 3; k++)
                {
                    Vector3 p = mesh.Points[mesh.Triangles[i + k]];
                    (min, max) = (Vector3.Min(min, p), Vector3.Max(max, p));
                }
            }
            return (min, max);
        }

        // Each triangle takes the swatch from the side it faces most, as the kit's Carve does, in metres as laid.
        private static void Lay(MeshPart part, GameMesh mesh, List<int> triangles, Frame at, Vector3 scale, Swatch swatch, Func<Vector3, Vector3> dress)
        {
            (Vector3 min, Vector3 max) = Bounds(mesh, triangles);
            Vector3 low = Vector3.Scale(min, scale), size = Vector3.Scale(max - min, scale);
            size = new Vector3(Mathf.Abs(size.x), Mathf.Abs(size.y), Mathf.Abs(size.z));
            low = new Vector3(Mathf.Min(low.x, max.x * scale.x), low.y, low.z);
            Dictionary<int, int> laid = new Dictionary<int, int>();
            int[] corner = new int[3];
            // A tooth or an eye is too small to show how its picture lies: from the front only, with fewer corners.
            bool small = size.sqrMagnitude < 0.06f;
            foreach (int i in triangles)
            {
                int axis = small ? 2 : Facing(mesh, i, scale);
                for (int k = 0; k < 3; k++)
                {
                    int v = mesh.Triangles[i + k];
                    if (laid.TryGetValue(v * 3 + axis, out corner[k]))
                        continue;
                    Vector3 p = dress(Vector3.Scale(mesh.Points[v], scale));
                    laid[v * 3 + axis] = corner[k] = part.Vertex(at.Point(p), at.Way(Unscale(mesh.Normals[v], scale)), Map(p - low, size, axis, swatch));
                }
                part.Triangle(corner[0], corner[1], corner[2]);
            }
        }

        private static int Facing(GameMesh mesh, int i, Vector3 scale)
        {
            Vector3 n = Unscale(mesh.Normals[mesh.Triangles[i]] + mesh.Normals[mesh.Triangles[i + 1]] + mesh.Normals[mesh.Triangles[i + 2]], scale);
            (float x, float y, float z) = (Mathf.Abs(n.x), Mathf.Abs(n.y), Mathf.Abs(n.z));
            return x >= y && x >= z ? 0 : y >= z ? 1 : 2;
        }

        private static Vector2 Map(Vector3 p, Vector3 size, int axis, Swatch swatch)
        {
            int along = axis == 1 ? 2 : 1, across = 3 - axis - along;
            return swatch.At(p[along], p[across], new Vector2(size[along], size[across]), Vector2.zero);
        }

        private static Vector3 Unscale(Vector3 n, Vector3 scale) => new Vector3(n.x / scale.x, n.y / scale.y, n.z / scale.z).normalized;
    }
}
